using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Networking;

namespace ReloadersWorkShop.Companion;

public partial class MainPage : ContentPage
{
	private readonly CompanionStateStore m_Store = new();

	private readonly DesktopSyncClient m_SyncClient;

	private readonly Label m_StatusLabel = new() { FontSize = 12, MaxLines = 2 };

	private readonly CollectionView m_Collection = new()
	{
		ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical) { ItemSpacing = 10 },
		SelectionMode = SelectionMode.None,
		EmptyView = new Label { Text = "No records to display. Sync with the desktop or adjust the filters.", Padding = 18 }
	};

	private readonly Button m_BatchesButton = new() { Text = "Batches", FontSize = 12, Padding = new Thickness(8, 4), MinimumHeightRequest = 44 };

	private readonly Button m_AmmoButton = new() { Text = "Ammunition", FontSize = 12, Padding = new Thickness(8, 4), MinimumHeightRequest = 44 };

	private readonly Button m_SyncButton = new() { Text = "Sync now", HorizontalOptions = LayoutOptions.Fill };

	private readonly Button m_PendingButton = new() { Text = "Pending changes", HorizontalOptions = LayoutOptions.Fill };

	private readonly Picker m_CaliberPicker = new() { Title = "Caliber", HorizontalOptions = LayoutOptions.Fill };

	private readonly Switch m_HideSwitch = new();

	private readonly Label m_HideLabel = new() { VerticalOptions = LayoutOptions.Center };

	private readonly ToolbarItem m_SettingsItem = new() { Text = "Sync settings" };

	private CompanionState? m_State;

	private bool m_ShowAmmo;

	private bool m_Syncing;

	private bool m_AutoSyncStarted;

	private bool m_HideArchived = true;

	private bool m_HideZero = true;

	private string? m_BatchCaliber;

	private string? m_AmmoCaliber;

	private bool m_UpdatingFilters;

	public MainPage()
	{
		InitializeComponent();
		m_SyncClient = new DesktopSyncClient(m_Store);
		BuildLayout();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		Connectivity.Current.ConnectivityChanged -= OnConnectivityChanged;
		Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
		try
		{
			m_State ??= await m_Store.LoadAsync();
			m_StatusLabel.Text = m_State.Status;
			UpdateRows();
			if (!m_AutoSyncStarted && !string.IsNullOrWhiteSpace(m_State.Host) && !string.IsNullOrWhiteSpace(m_State.PairingSecret))
			{
				m_AutoSyncStarted = true;
				await SyncAsync(fManual: false);
			}
		}
		catch (Exception ex)
		{
			m_StatusLabel.Text = "Local data could not be opened: " + ex.Message;
			await DisplayAlertAsync("Local data unavailable", "Saved companion data was not changed.\n\n" + ex.Message, "OK");
		}
	}

	protected override void OnDisappearing()
	{
		Connectivity.Current.ConnectivityChanged -= OnConnectivityChanged;
		base.OnDisappearing();
	}

	private void BuildLayout()
	{
		Grid root = new()
		{
			Padding = new Thickness(10, 4),
			RowSpacing = 4,
			RowDefinitions =
			{
				new RowDefinition(GridLength.Auto),
				new RowDefinition(GridLength.Auto),
				new RowDefinition(GridLength.Auto),
				new RowDefinition(GridLength.Star),
				new RowDefinition(GridLength.Auto)
			}
		};

		m_SettingsItem.Clicked += OnSettingsClicked;
		ToolbarItems.Add(m_SettingsItem);

		m_StatusLabel.LineBreakMode = LineBreakMode.TailTruncation;
		root.Add(m_StatusLabel, 0, 0);

		Grid navigation = new()
		{
			ColumnSpacing = 5,
			ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) }
		};
		m_BatchesButton.Clicked += (_, _) => ShowBatches();
		m_AmmoButton.Clicked += (_, _) => ShowAmmo();
		navigation.Add(m_BatchesButton, 0);
		navigation.Add(m_AmmoButton, 1);
		navigation.Add(m_CaliberPicker, 2);
		root.Add(navigation, 0, 1);

		m_CaliberPicker.SelectedIndexChanged += (_, _) =>
		{
			if (m_UpdatingFilters) return;
			string? caliber = m_CaliberPicker.SelectedIndex > 0 ? m_CaliberPicker.SelectedItem as string : null;
			if (m_ShowAmmo) m_AmmoCaliber = caliber;
			else m_BatchCaliber = caliber;
			UpdateRows();
		};
		m_HideSwitch.Toggled += (_, args) =>
		{
			if (m_UpdatingFilters) return;
			if (m_ShowAmmo) m_HideZero = args.Value;
			else m_HideArchived = args.Value;
			UpdateRows();
		};
		root.Add(new HorizontalStackLayout { Spacing = 4, Children = { m_HideSwitch, m_HideLabel } }, 0, 2);

		m_Collection.ItemTemplate = new DataTemplate(CreateItemView);
		root.Add(m_Collection, 0, 3);

		HorizontalStackLayout footer = new() { Spacing = 8 };
		m_PendingButton.Clicked += OnPendingClicked;
		m_SyncButton.Clicked += async (_, _) => await SyncAsync(fManual: true);
		footer.Children.Add(m_PendingButton);
		footer.Children.Add(m_SyncButton);
		root.Add(footer, 0, 4);
		Content = root;
	}

	private View CreateItemView()
	{
		return m_ShowAmmo ? CreateAmmoCard() : CreateBatchCard();
	}

	private View CreateBatchCard()
	{
		VerticalStackLayout content = new() { Spacing = 5 };
		Label id = new() { FontAttributes = FontAttributes.Bold, FontSize = 17 };
		id.SetBinding(Label.TextProperty, new Binding(nameof(BatchSnapshot.Id), stringFormat: "Batch #{0}"));
		Label load = new() { FontSize = 15, LineBreakMode = LineBreakMode.WordWrap };
		load.SetBinding(Label.TextProperty, nameof(BatchSnapshot.DisplayLoad));
		Label bullet = new() { FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
		bullet.SetBinding(Label.TextProperty, new Binding(nameof(BatchSnapshot.DisplayBullet), stringFormat: "Bullet: {0}"));
		Label cartridgeCase = new() { FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
		cartridgeCase.SetBinding(Label.TextProperty, new Binding(nameof(BatchSnapshot.DisplayCase), stringFormat: "Case: {0}"));
		Label powder = new() { FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
		powder.SetBinding(Label.TextProperty, new Binding(nameof(BatchSnapshot.DisplayPowder), stringFormat: "Powder: {0}"));
		Label primer = new() { FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
		primer.SetBinding(Label.TextProperty, new Binding(nameof(BatchSnapshot.DisplayPrimer), stringFormat: "Primer: {0}"));
		Label charge = new() { FontSize = 13 };
		charge.SetBinding(Label.TextProperty, new Binding(nameof(BatchSnapshot.PowderWeight), stringFormat: "Charge: {0} gr"));
		Label coal = new() { FontSize = 13 };
		coal.SetBinding(Label.TextProperty, new Binding(nameof(BatchSnapshot.Coal), stringFormat: "COAL: {0} in"));
		Grid measurements = new()
		{
			ColumnSpacing = 8,
			ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }
		};
		measurements.Add(charge, 0, 0);
		measurements.Add(coal, 1, 0);
		Label rounds = new() { FontSize = 13 };
		rounds.SetBinding(Label.TextProperty, new Binding(nameof(BatchSnapshot.NumRounds), stringFormat: "Rounds: {0}"));
		Label notes = new() { FontSize = 13, LineBreakMode = LineBreakMode.WordWrap, MaxLines = 4 };
		notes.SetBinding(Label.TextProperty, new Binding(nameof(BatchSnapshot.Notes), stringFormat: "Notes: {0}"));
		content.Children.Add(id);
		content.Children.Add(load);
		content.Children.Add(bullet);
		content.Children.Add(cartridgeCase);
		content.Children.Add(powder);
		content.Children.Add(primer);
		content.Children.Add(measurements);
		content.Children.Add(rounds);
		content.Children.Add(notes);
		VerticalStackLayout tests = new() { Spacing = 3 };
		tests.SetBinding(BindableLayout.ItemsSourceProperty, nameof(BatchSnapshot.Tests));
		BindableLayout.SetItemTemplate(tests, new DataTemplate(() =>
		{
			VerticalStackLayout testInfo = new() { Spacing = 1, Padding = new Thickness(8, 3) };
			Label primary = new() { FontSize = 12, FontAttributes = FontAttributes.Bold };
			primary.SetBinding(Label.TextProperty, new Binding(nameof(BatchTestSnapshot.Primary), converter: new PrimaryTestConverter()));
			Label date = new() { FontSize = 12, LineBreakMode = LineBreakMode.WordWrap };
			date.SetBinding(Label.TextProperty, new Binding(nameof(BatchTestSnapshot.TestDate), stringFormat: "Date: {0}"));
			Label result = new() { FontSize = 12, LineBreakMode = LineBreakMode.WordWrap };
			result.SetBinding(Label.TextProperty, new Binding(nameof(BatchTestSnapshot.MuzzleVelocity), stringFormat: "Velocity: {0} fps"));
			Label group = new() { FontSize = 12 };
			group.SetBinding(Label.TextProperty, new Binding(nameof(BatchTestSnapshot.BestGroup), stringFormat: "Best group: {0} in"));
			testInfo.Children.Add(primary);
			testInfo.Children.Add(date);
			testInfo.Children.Add(result);
			testInfo.Children.Add(group);
			return testInfo;
		}));
		content.Children.Add(tests);

		HorizontalStackLayout actions = new() { Spacing = 8 };
		Button note = new() { Text = "Add note" };
		note.Clicked += async (sender, _) =>
		{
			if ((sender as Button)?.BindingContext is BatchSnapshot batch)
			{
				await AddNoteAsync(batch);
			}
		};
		Button addTest = new() { Text = "Add test" };
		addTest.Clicked += async (sender, _) =>
		{
			if ((sender as Button)?.BindingContext is BatchSnapshot batch)
			{
				await AddTestAsync(batch);
			}
		};
		actions.Children.Add(note);
		actions.Children.Add(addTest);
		content.Children.Add(actions);
		Border border = new() { Stroke = Colors.Gray, StrokeThickness = 1, Padding = 12, Content = content };
		border.SetBinding(BindableObject.BindingContextProperty, new Binding("."));
		note.SetBinding(BindableObject.BindingContextProperty, new Binding("."));
		addTest.SetBinding(BindableObject.BindingContextProperty, new Binding("."));
		return border;
	}

	private View CreateAmmoCard()
	{
		VerticalStackLayout content = new() { Spacing = 5 };
		Label description = new() { FontAttributes = FontAttributes.Bold, FontSize = 16, LineBreakMode = LineBreakMode.WordWrap };
		description.SetBinding(Label.TextProperty, $"{nameof(AmmoCard.Ammo)}.{nameof(AmmoSnapshot.DisplayDescription)}");
		Label details = new() { FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
		details.SetBinding(Label.TextProperty, new Binding($"{nameof(AmmoCard.Ammo)}.{nameof(AmmoSnapshot.OnHand)}", stringFormat: "On hand: {0:N0}"));
		Label identity = new() { FontSize = 12, LineBreakMode = LineBreakMode.WordWrap };
		identity.SetBinding(Label.TextProperty, new Binding($"{nameof(AmmoCard.Ammo)}.{nameof(AmmoSnapshot.PartNumber)}", stringFormat: "Part number: {0}"));
		Label bullet = new() { FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
		bullet.SetBinding(Label.TextProperty, new Binding(nameof(AmmoCard.Bullet), stringFormat: "Bullet: {0}"));
		Label cartridgeCase = new() { FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
		cartridgeCase.SetBinding(Label.TextProperty, new Binding(nameof(AmmoCard.Case), stringFormat: "Case: {0}"));
		Label powder = new() { FontSize = 13, LineBreakMode = LineBreakMode.WordWrap };
		powder.SetBinding(Label.TextProperty, new Binding(nameof(AmmoCard.Powder), stringFormat: "Powder: {0}"));
		content.Children.Add(description);
		content.Children.Add(identity);
		content.Children.Add(bullet);
		content.Children.Add(cartridgeCase);
		content.Children.Add(powder);
		Button fired = new()
		{
			Text = "Record fired",
			FontSize = 12,
			Padding = new Thickness(10, 6),
			HorizontalOptions = LayoutOptions.End
		};
		fired.SetBinding(BindableObject.BindingContextProperty, new Binding("."));
		fired.SetBinding(IsEnabledProperty, new Binding($"{nameof(AmmoCard.Ammo)}.{nameof(AmmoSnapshot.CanRecord)}", converter: new ArchivedAmmoConverter()));
		fired.Clicked += async (sender, _) =>
		{
			if ((sender as Button)?.BindingContext is AmmoCard card)
			{
				await RecordFiredAsync(card.Ammo);
			}
		};
		Grid inventory = new()
		{
			ColumnSpacing = 8,
			ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }
		};
		details.VerticalOptions = LayoutOptions.Center;
		inventory.Add(details, 0, 0);
		inventory.Add(fired, 1, 0);
		content.Children.Add(inventory);
		Border border = new() { Stroke = Colors.Gray, StrokeThickness = 1, Padding = 12, Content = content };
		border.SetBinding(BindableObject.BindingContextProperty, new Binding("."));
		return border;
	}

	private void ShowBatches()
	{
		m_ShowAmmo = false;
		UpdateRows();
	}

	private void ShowAmmo()
	{
		m_ShowAmmo = true;
		UpdateRows();
	}

	private void UpdateRows()
	{
		if (m_State == null)
		{
			return;
		}
		m_Collection.ItemTemplate = new DataTemplate(m_ShowAmmo ? CreateAmmoCard : CreateBatchCard);
		IEnumerable<string> calibers = m_ShowAmmo
			? m_State.Snapshot?.Ammo.Select(ammo => ammo.Caliber) ?? Enumerable.Empty<string>()
			: m_State.Snapshot?.Batches.Select(batch => batch.Caliber) ?? Enumerable.Empty<string>();
		List<string> options = SnapshotFilters.Calibers(calibers);
		string? selected = m_ShowAmmo ? m_AmmoCaliber : m_BatchCaliber;
		int selectedIndex = selected == null ? -1 : options.FindIndex(caliber => string.Equals(caliber, selected, StringComparison.OrdinalIgnoreCase));
		if (selectedIndex < 0)
		{
			if (m_ShowAmmo) m_AmmoCaliber = null;
			else m_BatchCaliber = null;
			selected = null;
		}
		m_UpdatingFilters = true;
		try
		{
			m_CaliberPicker.ItemsSource = new[] { "All calibers" }.Concat(options).ToList();
			m_CaliberPicker.SelectedIndex = selectedIndex + 1;
			m_HideLabel.Text = m_ShowAmmo ? "Hide zero-quantity ammo" : "Hide archived batches";
			m_HideSwitch.IsToggled = m_ShowAmmo ? m_HideZero : m_HideArchived;
		}
		finally { m_UpdatingFilters = false; }
		m_Collection.ItemsSource = m_ShowAmmo
			? m_State.Snapshot == null ? null : AmmoCard.Create(SnapshotFilters.Ammo(m_State.Snapshot.Ammo, m_HideZero, selected), m_State.Snapshot.Batches)
			: m_State.Snapshot == null ? null : (System.Collections.IEnumerable)SnapshotFilters.Batches(m_State.Snapshot.Batches, m_HideArchived, selected);
		SetNavigationButtonState(m_BatchesButton, !m_ShowAmmo);
		SetNavigationButtonState(m_AmmoButton, m_ShowAmmo);
		m_PendingButton.Text = m_State.Pending.Count == 0 ? "Pending changes" : $"Pending ({m_State.Pending.Count})";
		m_SettingsItem.IsEnabled = !m_Syncing;
		m_SyncButton.IsEnabled = !m_Syncing;
	}

	private static void SetNavigationButtonState(Button Button, bool Selected)
	{
		Button.SetAppThemeColor(BackgroundColorProperty,
			Selected ? Color.FromArgb("#512BD4") : Color.FromArgb("#E1E1E1"),
			Selected ? Color.FromArgb("#AC99EA") : Color.FromArgb("#404040"));
		Button.SetAppThemeColor(Button.TextColorProperty,
			Selected ? Colors.White : Color.FromArgb("#212121"),
			Selected ? Color.FromArgb("#242424") : Colors.White);
		Button.FontAttributes = Selected ? FontAttributes.Bold : FontAttributes.None;
	}

	private async void OnSettingsClicked(object? Sender, EventArgs Args)
	{
		if (m_State == null || m_Syncing)
		{
			return;
		}
		CompanionState state = m_State;
		Entry host = new() { Placeholder = "Desktop IPv4 address or host name", Text = state.Host, ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
		Entry port = new() { Placeholder = "47831", Text = state.Port.ToString(CultureInfo.InvariantCulture), Keyboard = Keyboard.Numeric };
		Entry secret = new() { Placeholder = "32-character pairing secret", Text = state.PairingSecret, IsPassword = true, MaxLength = 32, ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
		Entry wifi = new() { Placeholder = "Exact Wi-Fi network name", Text = state.AutomaticSyncWifi, MaxLength = 32, ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
		ContentPage page = new() { Title = "Sync settings" };
		Button save = new() { Text = "Save and close" };
		Button reset = new() { Text = "Pair another desktop" };
		Button cancel = new() { Text = "Close without saving" };
		save.Clicked += async (_, _) =>
		{
			if (!int.TryParse(port.Text, NumberStyles.None, CultureInfo.InvariantCulture, out int portNumber) || portNumber is < 1 or > 65535)
			{
				await page.DisplayAlertAsync("Pairing not saved", "Enter a desktop port from 1 to 65535.", "OK");
				return;
			}
			string newSecret = secret.Text?.Trim() ?? "";
			if (newSecret.Length != 0 && (newSecret.Length != 32 || !newSecret.All(Uri.IsHexDigit)))
			{
				await page.DisplayAlertAsync("Pairing not saved", "The pairing secret must be 32 hexadecimal characters.", "OK");
				return;
			}
			string oldHost = state.Host, oldSecret = state.PairingSecret, oldStatus = state.Status, oldWifi = state.AutomaticSyncWifi;
			int oldPort = state.Port;
			save.IsEnabled = reset.IsEnabled = cancel.IsEnabled = false;
			bool saved = false;
			bool locationDenied = false;
			try
			{
				string newWifi = wifi.Text ?? "";
				if (!string.IsNullOrWhiteSpace(newWifi))
				{
					PermissionStatus permission = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
					if (permission != PermissionStatus.Granted)
						permission = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
					locationDenied = permission != PermissionStatus.Granted;
				}
				state.Host = host.Text?.Trim() ?? "";
				state.Port = portNumber;
				state.PairingSecret = newSecret;
				state.AutomaticSyncWifi = newWifi;
				state.Status = "Pairing settings saved securely on this device.";
				await m_Store.SaveAsync(state);
				saved = true;
			}
			catch (Exception ex)
			{
				state.Host = oldHost;
				state.Port = oldPort;
				state.PairingSecret = oldSecret;
				state.AutomaticSyncWifi = oldWifi;
				state.Status = oldStatus;
				await page.DisplayAlertAsync("Pairing not saved", ex.Message, "OK");
			}
			finally { save.IsEnabled = reset.IsEnabled = cancel.IsEnabled = true; }
			if (saved)
			{
				if (locationDenied)
					await page.DisplayAlertAsync("Automatic sync unavailable", "Android needs location permission and enabled location services to identify Wi-Fi. Manual sync remains available.", "OK");
				await Navigation.PopModalAsync();
			}
		};
		reset.Clicked += async (_, _) =>
		{
			string message = "This clears the saved desktop identity and secret, but keeps all pending changes. Queued changes remain bound to their original database and epoch; review them before connecting a different desktop.";
			if (!await page.DisplayAlertAsync("Reset pairing?", message, "Reset pairing", "Cancel")) return;
			string oldSecret = state.PairingSecret, oldId = state.DatabaseId, oldStatus = state.Status;
			int? oldEpoch = state.Epoch;
			SyncSnapshot? oldSnapshot = state.Snapshot;
			bool oldPaused = state.IsPaused;
			save.IsEnabled = reset.IsEnabled = cancel.IsEnabled = false;
			try
			{
				state.PairingSecret = "";
				state.DatabaseId = "";
				state.Epoch = null;
				state.Snapshot = null;
				state.IsPaused = false;
				state.Status = "Pairing cleared. Pending changes were preserved.";
				await m_Store.SaveAsync(state);
				secret.Text = "";
			}
			catch (Exception ex)
			{
				state.PairingSecret = oldSecret;
				state.DatabaseId = oldId;
				state.Epoch = oldEpoch;
				state.Snapshot = oldSnapshot;
				state.IsPaused = oldPaused;
				state.Status = oldStatus;
				await page.DisplayAlertAsync("Pairing not reset", ex.Message, "OK");
			}
			finally { save.IsEnabled = reset.IsEnabled = cancel.IsEnabled = true; }
		};
		cancel.Clicked += async (_, _) => await Navigation.PopModalAsync();
		page.Content = new ScrollView
		{
			Content = new VerticalStackLayout
			{
				Padding = 20, Spacing = 12,
				Children = { new Label { Text = "Desktop address" }, host, new Label { Text = "TCP port" }, port,
					new Label { Text = "Pairing secret" }, secret,
					new Label { Text = "Wi-Fi name for automatic sync (optional)" }, wifi,
					new Label { Text = "Android requires location permission and location services to identify Wi-Fi. Manual sync works on any network.", FontSize = 12 },
					save, reset, cancel }
			}
		};
		await Navigation.PushModalAsync(new NavigationPage(page));
	}

	private void OnConnectivityChanged(object? Sender, ConnectivityChangedEventArgs Args)
	{
		MainThread.BeginInvokeOnMainThread(async () =>
		{
			if (m_State != null && !string.IsNullOrWhiteSpace(m_State.PairingSecret))
				await SyncAsync(fManual: false);
		});
	}

	private async Task SyncAsync(bool fManual)
	{
		if (m_State == null || m_Syncing)
		{
			return;
		}
		bool attempted = false;
		try
		{
			m_Syncing = true;
			UpdateRows();
			if (string.IsNullOrWhiteSpace(m_State.PairingSecret))
			{
				throw new InvalidOperationException("Enter the pairing secret shown by the desktop in Sync settings.");
			}
			if (!fManual)
			{
				string? reason = AutomaticSyncPolicy.BlockReason(m_State,
					m_State.AutomaticSyncBlocked || string.IsNullOrWhiteSpace(m_State.AutomaticSyncWifi)
						? null : await CurrentWifi.GetNameAsync());
				if (reason != null)
				{
					m_StatusLabel.Text = reason;
					return;
				}
			}
			m_StatusLabel.Text = "Connecting to desktop…";
			m_State.Status = m_StatusLabel.Text;
			m_State.AutomaticSyncBlocked = true;
			await m_Store.SaveAsync(m_State);
			attempted = true;
			await m_SyncClient.SyncAsync(m_State);
			m_State.AutomaticSyncBlocked = false;
			m_State.Status = BuildStatus();
			m_StatusLabel.Text = m_State.Status;
			await m_Store.SaveAsync(m_State);
			UpdateRows();
		}
		catch (Exception ex)
		{
			if (m_State != null)
			{
				if (attempted) m_State.AutomaticSyncBlocked = true;
				m_State.Status = ex.Message;
				m_StatusLabel.Text = ex.Message;
				try
				{
					await m_Store.SaveAsync(m_State);
				}
				catch (Exception saveException)
				{
					m_StatusLabel.Text += "\nCould not save local sync status: " + saveException.Message;
				}
			}
			if (fManual)
			{
				await DisplayAlertAsync("Sync did not finish", ex.Message, "OK");
			}
		}
		finally
		{
			m_Syncing = false;
			UpdateRows();
		}
	}

	private string BuildStatus()
	{
		if (m_State == null)
		{
			return "Not connected.";
		}
		int conflicts = m_State.Pending.Count(operation => operation.Status is "conflict" or "rejected");
		return conflicts > 0
			? $"Synced. {m_State.Pending.Count} pending change(s), including {conflicts} requiring review."
			: $"Synced at {DateTime.Now:HH:mm}. {m_State.Pending.Count} pending change(s).";
	}

	private async void OnPendingClicked(object? Sender, EventArgs Args)
	{
		if (m_State == null)
		{
			return;
		}
		await Navigation.PushAsync(new PendingOperationsPage(m_State, m_Store, () => SyncAsync(fManual: true)));
		UpdateRows();
	}

	private async Task AddNoteAsync(BatchSnapshot Batch)
	{
		string? text = await DisplayPromptAsync($"Note for batch #{Batch.Id}", "This appends to desktop notes.", "Queue note", "Cancel", maxLength: 4000, keyboard: Keyboard.Text);
		if (text == null)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			await DisplayAlertAsync("Note not added", "Enter note text before saving.", "OK");
			return;
		}
		JsonObject payload = new()
		{
			["batchId"] = Batch.Id,
			["text"] = text.Trim(),
			["createdAt"] = DateTimeOffset.UtcNow.ToString("o", CultureInfo.InvariantCulture)
		};
		await QueueOperationAsync("addBatchNote", Batch.Id, payload);
	}

	private async Task AddTestAsync(BatchSnapshot Batch)
	{
		if (m_State?.Snapshot == null)
		{
			return;
		}
		BatchTestEntryPage page = new(Batch.NumRounds, Batch.Firearm, m_State.Snapshot.Firearms);
		TaskCompletionSource<bool> closed = new();
		page.Disappearing += (_, _) => closed.TrySetResult(true);
		await Navigation.PushModalAsync(new NavigationPage(page));
		await closed.Task;
		if (page.Test != null)
		{
			await QueueOperationAsync("addBatchTest", Batch.Id, new JsonObject
			{
				["batchId"] = Batch.Id,
				["test"] = page.Test
			});
		}
	}

	private async Task RecordFiredAsync(AmmoSnapshot Ammo)
	{
		if (m_State?.Snapshot == null || !Ammo.CanRecord || Ammo.Archived)
		{
			await DisplayAlertAsync("Cannot record ammunition", "This ammunition entry is ambiguous or archived. Record it on the desktop instead.", "OK");
			return;
		}
		FiredAmmoEntryPage page = new(Ammo, m_State.FiringLocations,
			payload => QueueOperationAsync("recordFired", Ammo.BatchId, payload));
		await Navigation.PushModalAsync(new NavigationPage(page));
	}

	private async Task QueueOperationAsync(string Type, int BatchId, JsonObject Payload)
	{
		if (m_State == null)
		{
			return;
		}
		if (m_State.IsPaused || string.IsNullOrWhiteSpace(m_State.DatabaseId) || !m_State.Epoch.HasValue)
		{
			await DisplayAlertAsync("Sync not ready", "Sync successfully with the desktop before queueing changes. No operation was added.", "OK");
			return;
		}
		PendingOperation operation = new()
		{
			Type = Type,
			BatchId = BatchId,
			TargetDatabaseId = m_State.DatabaseId,
			TargetEpoch = m_State.Epoch.Value,
			Payload = Payload,
			Status = "queued"
		};
		m_State.Pending.Add(operation);
		m_State.Status = operation.Summary + " saved to the encrypted pending queue.";
		List<string> previousLocations = m_State.FiringLocations.ToList();
		if (Type == "recordFired")
		{
			m_State.RememberFiringLocation(Payload["location"]!.GetValue<string>());
			m_State.ApplyLocalInventoryDeduction(operation);
		}
		try
		{
			await m_Store.SaveAsync(m_State);
		}
		catch (Exception ex)
		{
			m_State.ReleaseLocalInventoryDeduction(operation);
			m_State.Pending.Remove(operation);
			m_State.FiringLocations = previousLocations;
			m_State.Status = m_StatusLabel.Text = "The change could not be saved to the encrypted queue: " + ex.Message;
			await DisplayAlertAsync("Change not queued", m_StatusLabel.Text, "OK");
			UpdateRows();
			return;
		}
		m_StatusLabel.Text = m_State.Status;
		UpdateRows();
		await SyncAsync(fManual: false);
	}

	private sealed class ArchivedAmmoConverter : IValueConverter
	{
		public object Convert(object? Value, Type TargetType, object? Parameter, CultureInfo Culture)
		{
			return Value is bool canRecord && canRecord;
		}

		public object ConvertBack(object? Value, Type TargetType, object? Parameter, CultureInfo Culture)
		{
			throw new NotSupportedException();
		}
	}

	private sealed class PrimaryTestConverter : IValueConverter
	{
		public object Convert(object? Value, Type TargetType, object? Parameter, CultureInfo Culture)
		{
			return Value is bool primary && primary ? "Primary test" : "Additional test";
		}

		public object ConvertBack(object? Value, Type TargetType, object? Parameter, CultureInfo Culture)
		{
			throw new NotSupportedException();
		}
	}
}
