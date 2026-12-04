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
		ToolbarItems.Add(new ToolbarItem("Sync", null, async () => await m_Sync()));
		Refresh();
		Content = new ScrollView
		{
			Content = new VerticalStackLayout
			{
				Padding = 20,
				Spacing = 12,
				Children =
				{
					new Label { Text = "Changes remain here until the desktop acknowledges them or you explicitly discard them.", FontSize = 15 },
					m_List
				}
			}
		};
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
						new Label { Text = $"Status: {operation.Status}", FontSize = 13 },
						new Label { Text = operation.Reason, FontSize = 13, IsVisible = !string.IsNullOrWhiteSpace(operation.Reason) },
						new Label { Text = $"Desktop: {operation.TargetDatabaseId[..Math.Min(8, operation.TargetDatabaseId.Length)]}, epoch {operation.TargetEpoch}", FontSize = 12 }
					}
				}
			};
			HorizontalStackLayout actions = new() { Spacing = 8 };
			Button retry = new() { Text = "Retry sync", HorizontalOptions = LayoutOptions.Start };
			retry.Clicked += async (_, _) => await m_Sync();
			Button discard = new() { Text = "Discard…", HorizontalOptions = LayoutOptions.Start };
			discard.Clicked += async (_, _) => await DiscardAsync(operation);
			actions.Children.Add(retry);
			actions.Children.Add(discard);
			((VerticalStackLayout)card.Content).Children.Add(actions);
			m_List.Children.Add(card);
		}
	}

	private async Task DiscardAsync(PendingOperation Operation)
	{
		bool confirmed = await DisplayAlertAsync("Discard this change?", $"{Operation.Summary}\n\nThis cannot be undone. The operation has not been removed unless you confirm.", "Discard", "Keep");
		if (!confirmed)
		{
			return;
		}
		m_State.Pending.Remove(Operation);
		await m_Store.SaveAsync(m_State);
		Refresh();
	}
}
