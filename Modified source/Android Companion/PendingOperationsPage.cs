using System.Text.Json.Nodes;

namespace ReloadersWorkShop.Companion;

internal sealed class PendingOperationsPage : ContentPage
{
	private readonly CompanionState m_State;

	private readonly CompanionStateStore m_Store;

	private readonly Func<Task> m_Sync;

	private readonly VerticalStackLayout m_List = new() { Spacing = 12 };

	public PendingOperationsPage(CompanionState State, CompanionStateStore Store, Func<Task> Sync)
	{
		m_State = State;
		m_Store = Store;
		m_Sync = Sync;
		Title = "Pending changes";
		ToolbarItems.Add(new ToolbarItem("Sync", null, async () =>
		{
			await m_Sync();
			Refresh();
		}));
		Refresh();
		Content = new ScrollView
		{
			Content = new VerticalStackLayout
			{
				Padding = 20,
				Spacing = 12,
				Children =
				{
					new Label { Text = "Changes remain here until the desktop acknowledges them or you explicitly discard them. Tap Edit to change a queued item before syncing.", FontSize = 15 },
					m_List
				}
			}
		};
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Refresh();
	}

	private void Refresh()
	{
		m_List.Children.Clear();
		if (m_State.Pending.Count == 0)
		{
			m_List.Children.Add(new Label { Text = "No pending changes." });
			return;
		}
		foreach (PendingOperation operation in m_State.Pending.ToList())
		{
			Border card = new()
			{
				Stroke = Colors.Gray,
				StrokeThickness = 1,
				Padding = 12,
				Content = new VerticalStackLayout
				{
					Spacing = 6,
					Children =
					{
						new Label { Text = operation.Summary, FontAttributes = FontAttributes.Bold },
						new Label { Text = operation.BatchDisplay(m_State), FontSize = 13 },
						new Label { Text = $"Status: {operation.Status}", FontSize = 13 },
						new Label { Text = operation.Reason, FontSize = 13, IsVisible = !string.IsNullOrWhiteSpace(operation.Reason) },
						new Label { Text = $"Desktop: {operation.TargetDatabaseId[..Math.Min(8, operation.TargetDatabaseId.Length)]}, epoch {operation.TargetEpoch}", FontSize = 12 }
					}
				}
			};
			HorizontalStackLayout actions = new() { Spacing = 8 };
			Button edit = new() { Text = "Edit", HorizontalOptions = LayoutOptions.Start };
			edit.Clicked += async (_, _) => await EditAsync(operation);
			Button retry = new() { Text = "Retry sync", HorizontalOptions = LayoutOptions.Start };
			retry.Clicked += async (_, _) =>
			{
				await m_Sync();
				Refresh();
			};
			Button discard = new() { Text = "Discard…", HorizontalOptions = LayoutOptions.Start };
			discard.Clicked += async (_, _) => await DiscardAsync(operation);
			actions.Children.Add(edit);
			actions.Children.Add(retry);
			actions.Children.Add(discard);
			((VerticalStackLayout)card.Content).Children.Add(actions);
			m_List.Children.Add(card);
		}
	}

	private async Task EditAsync(PendingOperation Operation)
	{
		switch (Operation.Type)
		{
			case "addBatchNote":
				await EditNoteAsync(Operation);
				break;
			case "addBatchTest":
				await EditTestAsync(Operation);
				break;
			case "recordFired":
				await EditFiredAsync(Operation);
				break;
			default:
				await DisplayAlertAsync("Cannot edit", "This queued change type cannot be edited.", "OK");
				break;
		}
	}

	private async Task EditNoteAsync(PendingOperation Operation)
	{
		string existing = Operation.Payload["text"] is JsonValue value && value.TryGetValue<string>(out string? text) ? text : "";
		string? edited = await DisplayPromptAsync($"Edit note for batch #{Operation.ResolveBatchId(m_State)}",
			"This text will be sent with the queued note.", "Save changes", "Cancel",
			maxLength: 4000, keyboard: Keyboard.Text, initialValue: existing);
		if (edited == null)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(edited))
		{
			await DisplayAlertAsync("Note not saved", "Enter note text before saving.", "OK");
			return;
		}
		JsonObject payload = (JsonObject)Operation.Payload.DeepClone();
		payload["text"] = edited.Trim();
		if (await CommitEditAsync(Operation, payload))
		{
			Refresh();
		}
	}

	private async Task EditTestAsync(PendingOperation Operation)
	{
		if (m_State.Snapshot == null)
		{
			await DisplayAlertAsync("Cannot edit", "Sync with the desktop before editing a queued test.", "OK");
			return;
		}
		if (Operation.Payload["test"] is not JsonObject test)
		{
			await DisplayAlertAsync("Cannot edit", "This queued test does not contain test data.", "OK");
			return;
		}
		int batchId = Operation.ResolveBatchId(m_State);
		BatchSnapshot? batch = m_State.Snapshot.Batches.FirstOrDefault(candidate => candidate.Id == batchId);
		int maxRounds = batch?.NumRounds ?? int.MaxValue;
		BatchTestEntryPage page = new(maxRounds, batch?.Firearm ?? "", m_State.Snapshot.Firearms, test);
		TaskCompletionSource<bool> closed = new();
		page.Disappearing += (_, _) => closed.TrySetResult(true);
		await Navigation.PushModalAsync(new NavigationPage(page));
		await closed.Task;
		if (page.Test == null)
		{
			return;
		}
		JsonObject payload = (JsonObject)Operation.Payload.DeepClone();
		payload["test"] = page.Test.DeepClone();
		if (batchId > 0)
		{
			payload["batchId"] = batchId;
		}
		if (await CommitEditAsync(Operation, payload))
		{
			Refresh();
		}
	}

	private async Task EditFiredAsync(PendingOperation Operation)
	{
		AmmoSnapshot? ammo = m_State.FindAmmo(Operation.AmmoKey);
		if (ammo == null)
		{
			await DisplayAlertAsync("Cannot edit", "The linked ammunition is not in the current snapshot. Sync with the desktop before editing.", "OK");
			return;
		}
		AmmoSnapshot editable = ammo.WithOnHand(ammo.OnHand + Operation.LocalOnHandDeduction);
		FiredAmmoEntryPage page = new(editable, m_State.FiringLocations,
			async payload =>
			{
				string location = payload["location"]!.GetValue<string>();
				m_State.RememberFiringLocation(location);
				if (await CommitEditAsync(Operation, payload))
				{
					Refresh();
				}
			}, Operation.Payload);
		await Navigation.PushModalAsync(new NavigationPage(page));
	}

	private async Task<bool> CommitEditAsync(PendingOperation Operation, JsonObject NewPayload)
	{
		JsonObject oldPayload = (JsonObject)Operation.Payload.DeepClone();
		string oldStatus = Operation.Status;
		string oldReason = Operation.Reason;
		string oldStateStatus = m_State.Status;
		int oldDeduction = Operation.LocalOnHandDeduction;
		List<(AmmoSnapshot Ammo, double OnHand)> oldInventory = m_State.Snapshot?.Ammo
			.Select(ammo => (ammo, ammo.OnHand)).ToList() ?? new();
		if (Operation.Type == "recordFired")
		{
			m_State.ReleaseLocalInventoryDeduction(Operation);
		}
		Operation.Payload = NewPayload;
		Operation.Status = "queued";
		Operation.Reason = "";
		if (Operation.Type == "recordFired")
		{
			m_State.ApplyLocalInventoryDeduction(Operation);
		}
		m_State.Status = Operation.Summary + " updated in the encrypted pending queue.";
		try
		{
			await m_Store.SaveAsync(m_State);
			return true;
		}
		catch (Exception ex)
		{
			foreach ((AmmoSnapshot ammo, double onHand) in oldInventory)
			{
				ammo.OnHand = onHand;
			}
			Operation.Payload = oldPayload;
			Operation.Status = oldStatus;
			Operation.Reason = oldReason;
			Operation.LocalOnHandDeduction = oldDeduction;
			m_State.Status = oldStateStatus;
			await DisplayAlertAsync("Change not saved", "The queued change was not modified.\n\n" + ex.Message, "OK");
			return false;
		}
	}

	private async Task DiscardAsync(PendingOperation Operation)
	{
		bool confirmed = await DisplayAlertAsync("Discard this change?", $"{Operation.Summary}\n{Operation.BatchDisplay(m_State)}\n\nThis cannot be undone. The operation has not been removed unless you confirm.", "Discard", "Keep");
		if (!confirmed)
		{
			return;
		}
		int index = m_State.Pending.IndexOf(Operation);
		AmmoSnapshot? ammo = Operation.Type == "recordFired" ? m_State.FindAmmo(Operation.AmmoKey) : null;
		double oldOnHand = ammo?.OnHand ?? 0;
		int oldDeduction = Operation.LocalOnHandDeduction;
		m_State.ReleaseLocalInventoryDeduction(Operation);
		m_State.Pending.Remove(Operation);
		try
		{
			await m_Store.SaveAsync(m_State);
		}
		catch (Exception ex)
		{
			if (ammo != null)
			{
				ammo.OnHand = oldOnHand;
			}
			Operation.LocalOnHandDeduction = oldDeduction;
			m_State.Pending.Insert(Math.Min(Math.Max(index, 0), m_State.Pending.Count), Operation);
			await DisplayAlertAsync("Change not discarded", "The queued change was kept.\n\n" + ex.Message, "OK");
		}
		Refresh();
	}
}
