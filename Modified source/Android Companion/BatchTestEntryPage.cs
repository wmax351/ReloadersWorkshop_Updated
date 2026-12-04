using System.Globalization;
using System.Text.Json.Nodes;

namespace ReloadersWorkShop.Companion;

internal sealed class BatchTestEntryPage : ContentPage
{
	private readonly int m_MaxRounds;

	private readonly DatePicker m_Date = new() { Date = DateTime.Today };

	private readonly Picker m_Firearm = new() { Title = "Choose desktop firearm (optional)" };

	private readonly Entry m_Location = new() { Placeholder = "Location", MaxLength = 100 };

	private readonly Entry m_Rounds = new() { Placeholder = "Rounds tested", Keyboard = Keyboard.Numeric };

	private readonly Switch m_Suppressed = new();

	private readonly Entry m_Temperature = new() { Placeholder = "Temperature °F (default 59)", Keyboard = Keyboard.Numeric };

	private readonly Entry m_Altitude = new() { Placeholder = "Altitude ft (default 0)", Keyboard = Keyboard.Numeric };

	private readonly Entry m_Pressure = new() { Placeholder = "Pressure inHg (default 29.92)", Keyboard = Keyboard.Numeric };

	private readonly Entry m_Humidity = new() { Placeholder = "Humidity 0–1 (default 0.78)", Keyboard = Keyboard.Numeric };

	private readonly Entry m_WindSpeed = new() { Placeholder = "Wind speed mph (default 0)", Keyboard = Keyboard.Numeric };

	private readonly Entry m_WindDirection = new() { Placeholder = "Wind direction ° (default 0)", Keyboard = Keyboard.Numeric };

	private readonly Entry m_BestGroup = new() { Placeholder = "Best group inches (optional)", Keyboard = Keyboard.Numeric };

	private readonly Entry m_BestGroupRange = new() { Placeholder = "Group range yards (optional)", Keyboard = Keyboard.Numeric };

	private readonly Entry m_MeanVelocity = new() { Placeholder = "Manual mean velocity fps (optional)", Keyboard = Keyboard.Numeric };

	private readonly Entry m_StdDev = new() { Placeholder = "Manual standard deviation (optional)", Keyboard = Keyboard.Numeric };

	private readonly Entry m_ExtremeSpread = new() { Placeholder = "Manual extreme spread fps (optional)", Keyboard = Keyboard.Numeric };

	private readonly Editor m_Notes = new() { Placeholder = "Test notes", AutoSize = EditorAutoSizeOption.TextChanges, MaxLength = 4000 };

	private readonly Editor m_Shots = new()
	{
		Placeholder = "One shot per line: velocity[,pressure[,misfire[,squib]]]\nExample: 2800,0,false,false",
		AutoSize = EditorAutoSizeOption.TextChanges
	};

	public JsonObject? Test { get; private set; }

	public BatchTestEntryPage(int MaxRounds, string DefaultFirearm, IEnumerable<string> Firearms)
	{
		m_MaxRounds = MaxRounds;
		Title = "Batch Test";
		m_Firearm.ItemsSource = Firearms.ToList();
		if (!string.IsNullOrWhiteSpace(DefaultFirearm) && m_Firearm.ItemsSource is IList<string> items)
		{
			int index = items.IndexOf(DefaultFirearm);
			if (index >= 0)
			{
				m_Firearm.SelectedIndex = index;
			}
		}
		ScrollView scroll = new()
		{
			Content = new VerticalStackLayout
			{
				Padding = 20,
				Spacing = 12,
				Children =
				{
					new Label { Text = $"Test data (batch has {MaxRounds} rounds)", FontAttributes = FontAttributes.Bold, FontSize = 20 },
					new Label { Text = "Test date" }, m_Date,
					m_Firearm, m_Location, m_Rounds,
					new HorizontalStackLayout { Children = { new Label { Text = "Suppressed", VerticalOptions = LayoutOptions.Center }, m_Suppressed } },
					new Label { Text = "Conditions and shot results (desktop internal units)", FontAttributes = FontAttributes.Bold },
					m_Temperature, m_Altitude, m_Pressure, m_Humidity, m_WindSpeed, m_WindDirection,
					new Label { Text = "Summary", FontAttributes = FontAttributes.Bold },
					m_BestGroup, m_BestGroupRange, m_MeanVelocity, m_StdDev, m_ExtremeSpread,
					m_Notes, m_Shots,
					new Button { Text = "Save to pending changes", Command = new Command(SaveTest) }
				}
			}
		};
		Content = scroll;
	}

	private async void SaveTest()
	{
		try
		{
			int rounds = ParseInt(m_Rounds.Text, "Rounds tested", 0, m_MaxRounds, fRequired: true);
			JsonArray shots = new();
			string[] lines = m_Shots.Text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
			if (lines.Length > 500 || lines.Length > rounds)
			{
				throw new FormatException("Shot count must be no more than 500 and no more than rounds tested.");
			}
			foreach (string line in lines)
			{
				string[] fields = line.Split(',', StringSplitOptions.TrimEntries);
				if (fields.Length is < 1 or > 4)
				{
					throw new FormatException("Each shot line must have velocity[,pressure[,misfire[,squib]]].");
				}
				JsonObject shot = new()
				{
					["muzzleVelocity"] = ParseInt(fields[0], "Shot muzzle velocity", 0, 6000, fRequired: true),
					["pressure"] = fields.Length > 1 ? ParseInt(fields[1], "Shot pressure", 0, 200000, fRequired: false) : 0,
					["misfire"] = fields.Length > 2 && ParseBool(fields[2], "Misfire"),
					["squib"] = fields.Length > 3 && ParseBool(fields[3], "Squib")
				};
				shots.Add(shot);
			}
			JsonObject test = new()
			{
				["testDate"] = Convert.ToDateTime(m_Date.Date, CultureInfo.InvariantCulture).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
				["firearm"] = m_Firearm.SelectedItem as string ?? "",
				["location"] = m_Location.Text?.Trim() ?? "",
				["numRounds"] = rounds,
				["suppressed"] = m_Suppressed.IsToggled,
				["shots"] = shots,
				["notes"] = m_Notes.Text?.Trim() ?? ""
			};
			AddInt(test, "temperature", m_Temperature.Text, 0, 150);
			AddInt(test, "altitude", m_Altitude.Text, 0, 99999);
			AddDouble(test, "pressure", m_Pressure.Text, 25, 33);
			AddDouble(test, "humidity", m_Humidity.Text, 0, 1);
			AddInt(test, "windSpeed", m_WindSpeed.Text, 0, 200);
			AddInt(test, "windDirection", m_WindDirection.Text, 0, 360);
			AddDouble(test, "bestGroup", m_BestGroup.Text, 0, 1000);
			AddDouble(test, "bestGroupRange", m_BestGroupRange.Text, 0, 10000);
			AddInt(test, "manualMeanVelocity", m_MeanVelocity.Text, 0, 6000);
			AddDouble(test, "manualStdDev", m_StdDev.Text, 0, 1000);
			AddInt(test, "manualExtremeSpread", m_ExtremeSpread.Text, 0, 6000);
			Test = test;
			await Navigation.PopModalAsync();
		}
		catch (FormatException ex)
		{
			await DisplayAlertAsync("Check test data", ex.Message, "OK");
		}
	}

	private static void AddInt(JsonObject Target, string Key, string? Value, int Min, int Max)
	{
		if (!string.IsNullOrWhiteSpace(Value))
		{
			Target[Key] = ParseInt(Value, Key, Min, Max, fRequired: true);
		}
	}

	private static void AddDouble(JsonObject Target, string Key, string? Value, double Min, double Max)
	{
		if (!string.IsNullOrWhiteSpace(Value))
		{
			Target[Key] = ParseDouble(Value, Key, Min, Max);
		}
	}

	private static int ParseInt(string? Value, string Name, int Min, int Max, bool fRequired)
	{
		if (string.IsNullOrWhiteSpace(Value))
		{
			if (!fRequired)
			{
				return 0;
			}
			throw new FormatException($"{Name} is required.");
		}
		if (!int.TryParse(Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result) || result < Min || result > Max)
		{
			throw new FormatException($"{Name} must be a whole number from {Min} to {Max}.");
		}
		return result;
	}

	private static double ParseDouble(string Value, string Name, double Min, double Max)
	{
		if (!double.TryParse(Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double result) ||
			double.IsNaN(result) || double.IsInfinity(result) || result < Min || result > Max)
		{
			throw new FormatException($"{Name} must be a number from {Min} to {Max}.");
		}
		return result;
	}

	private static bool ParseBool(string Value, string Name)
	{
		if (bool.TryParse(Value, out bool result))
		{
			return result;
		}
		throw new FormatException($"{Name} must be true or false.");
	}
}
