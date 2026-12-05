using System.Text.Json.Nodes;

namespace ReloadersWorkShop.Companion;

internal sealed class FiredAmmoEntryPage : ContentPage
{
	private readonly AmmoSnapshot m_Ammo;

	private readonly Func<JsonObject, Task> m_Queue;

	private readonly Entry m_Rounds = new() { Keyboard = Keyboard.Numeric, Placeholder = "Rounds fired" };

	private readonly Entry m_Location = new() { Placeholder = "Enter a location", MaxLength = 100 };

	private readonly DatePicker m_Date = new() { Date = DateTime.Today };

	private readonly Button m_Save = new() { Text = "Queue fired ammunition" };

	public FiredAmmoEntryPage(AmmoSnapshot Ammo, IEnumerable<string> Locations, Func<JsonObject, Task> Queue)
	{
		m_Ammo = Ammo;
		m_Queue = Queue;
		Title = "Record fired ammunition";
		List<string> locations = Locations.ToList();
		m_Location.Text = locations.FirstOrDefault() ?? "";
		Picker previous = new() { Title = "Previous locations", ItemsSource = locations, IsVisible = locations.Count > 0 };
		previous.SelectedIndexChanged += (_, _) =>
		{
			if (previous.SelectedItem is string location)
			{
				m_Location.Text = location;
				previous.SelectedIndex = -1;
			}
		};
		Button today = new() { Text = "Today" };
		Button yesterday = new() { Text = "Yesterday" };
		today.Clicked += (_, _) => m_Date.Date = DateTime.Today;
		yesterday.Clicked += (_, _) => m_Date.Date = DateTime.Today.AddDays(-1);
		m_Save.Clicked += OnSave;
		Button cancel = new() { Text = "Cancel" };
		cancel.Clicked += async (_, _) => await Navigation.PopModalAsync();
		Content = new ScrollView
		{
			Content = new VerticalStackLayout
			{
				Padding = 20,
				Spacing = 10,
				Children =
				{
					new Label { Text = Ammo.DisplayDescription, FontAttributes = FontAttributes.Bold, FontSize = 18 },
					new Label { Text = $"Rounds on hand: {Ammo.OnHand:N0}" },
					new Label { Text = "Rounds fired" }, m_Rounds,
					new Label { Text = "Location" }, m_Location, previous,
					new Label { Text = "Date" }, m_Date,
					new HorizontalStackLayout { Spacing = 8, Children = { today, yesterday } },
					m_Save, cancel
				}
			}
		};
	}

	private async void OnSave(object? Sender, EventArgs Args)
	{
		JsonObject payload;
		try
		{
			payload = FiredAmmoEntry.CreatePayload(m_Ammo, m_Rounds.Text, m_Location.Text,
				Convert.ToDateTime(m_Date.Date));
		}
		catch (FormatException ex)
		{
			await DisplayAlertAsync("Check fired ammunition", ex.Message, "OK");
			return;
		}
		m_Save.IsEnabled = false;
		await Navigation.PopModalAsync();
		await m_Queue(payload);
	}
}
