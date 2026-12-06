using System.Globalization;
using System.Text.Json.Nodes;

namespace ReloadersWorkShop.Companion;

internal sealed class CompanionState
{
	public string Host { get; set; } = "";

	public int Port { get; set; } = 47831;

	public string PairingSecret { get; set; } = "";

	public string DatabaseId { get; set; } = "";

	public int? Epoch { get; set; }

	public SyncSnapshot? Snapshot { get; set; }

	public List<PendingOperation> Pending { get; set; } = new();

	public string Status { get; set; } = "Enter the desktop address and pairing secret, then sync.";

	public bool IsPaused { get; set; }

	public string AutomaticSyncWifi { get; set; } = "";

	public bool AutomaticSyncBlocked { get; set; }

	public List<string> FiringLocations { get; set; } = new();

	public void RememberFiringLocation(string Location)
	{
		FiringLocations.RemoveAll(item => string.Equals(item, Location, StringComparison.OrdinalIgnoreCase));
		FiringLocations.Insert(0, Location);
	}
}

internal static class AutomaticSyncPolicy
{
	public static string? BlockReason(CompanionState State, string? CurrentWifi)
	{
		if (State.AutomaticSyncBlocked)
			return "Automatic sync paused after a failure. Use Sync now to retry.";
		if (string.IsNullOrWhiteSpace(State.AutomaticSyncWifi))
			return "Set a Wi-Fi network in Sync settings to enable automatic sync.";
		if (string.IsNullOrEmpty(CurrentWifi))
			return "Automatic sync needs the designated Wi-Fi and location permission.";
		if (!string.Equals(State.AutomaticSyncWifi, CurrentWifi, StringComparison.Ordinal))
			return "Automatic sync is waiting for the designated Wi-Fi.";
		return null;
	}
}

internal sealed class PendingOperation
{
	public string Id { get; set; } = Guid.NewGuid().ToString("N");

	public string Type { get; set; } = "";

	public int BatchId { get; set; }

	public string TargetDatabaseId { get; set; } = "";

	public int TargetEpoch { get; set; }

	public string Status { get; set; } = "queued";

	public string Reason { get; set; } = "";

	public JsonObject Payload { get; set; } = new();

	public JsonObject ToWireObject()
	{
		JsonObject operation = new()
		{
			["id"] = Id,
			["type"] = Type
		};
		foreach ((string key, JsonNode? value) in Payload)
		{
			operation[key] = value?.DeepClone();
		}
		return operation;
	}

	public string Summary => Type switch
	{
		"addBatchNote" => $"Batch #{BatchId}: note",
		"addBatchTest" => $"Batch #{BatchId}: test",
		"recordFired" => $"Ammunition: {Payload["quantity"]?.ToString() ?? "?"} fired",
		_ => Type
	};
}

internal sealed class SyncSnapshot
{
	public int Protocol { get; set; }

	public string DatabaseId { get; set; } = "";

	public int Epoch { get; set; }

	public string Generated { get; set; } = "";

	public List<BatchSnapshot> Batches { get; set; } = new();

	public List<AmmoSnapshot> Ammo { get; set; } = new();

	public List<string> Firearms { get; set; } = new();
}

internal sealed class BatchSnapshot
{
	public int Id { get; set; }

	public string UserId { get; set; } = "";

	public string DateLoaded { get; set; } = "";

	public string Load { get; set; } = "";

	public string ShortLoad { get; set; } = "";

	public string Caliber { get; set; } = "";

	public string Bullet { get; set; } = "";

	public string ShortBullet { get; set; } = "";

	public string Powder { get; set; } = "";

	public string ShortPowder { get; set; } = "";

	public string Primer { get; set; } = "";

	public string ShortPrimer { get; set; } = "";

	public string Case { get; set; } = "";

	public string ShortCase { get; set; } = "";

	[System.Text.Json.Serialization.JsonIgnore]
	public string DisplayLoad => PreferShort(ShortLoad, Load);

	[System.Text.Json.Serialization.JsonIgnore]
	public string DisplayBullet => PreferShort(ShortBullet, Bullet);

	[System.Text.Json.Serialization.JsonIgnore]
	public string DisplayPowder => PreferShort(ShortPowder, Powder);

	[System.Text.Json.Serialization.JsonIgnore]
	public string DisplayPrimer => PreferShort(ShortPrimer, Primer);

	[System.Text.Json.Serialization.JsonIgnore]
	public string DisplayCase => PreferShort(ShortCase, Case);

	private static string PreferShort(string Short, string Full) => string.IsNullOrWhiteSpace(Short) ? Full : Short;

	public string Firearm { get; set; } = "";

	public double PowderWeight { get; set; }

	public int NumRounds { get; set; }

	public int TimesFired { get; set; }

	public double Coal { get; set; }

	public double Cbto { get; set; }

	public string Notes { get; set; } = "";

	public bool Archived { get; set; }

	public List<BatchTestSnapshot> Tests { get; set; } = new();
}

internal sealed class BatchTestSnapshot
{
	public bool Primary { get; set; }

	public string TestDate { get; set; } = "";

	public string Firearm { get; set; } = "";

	public string Location { get; set; } = "";

	public int NumRounds { get; set; }

	public int Shots { get; set; }

	public int MuzzleVelocity { get; set; }

	public double BestGroup { get; set; }

	public double BestGroupRange { get; set; }

	public string Notes { get; set; } = "";
}

internal sealed class AmmoSnapshot
{
	public string Key { get; set; } = "";

	public string Description { get; set; } = "";

	public string ShortDescription { get; set; } = "";

	[System.Text.Json.Serialization.JsonIgnore]
	public string DisplayDescription => string.IsNullOrWhiteSpace(ShortDescription) ? Description : ShortDescription;

	public string Caliber { get; set; } = "";

	public string Manufacturer { get; set; } = "";

	public string PartNumber { get; set; } = "";

	public string Type { get; set; } = "";

	public int BatchId { get; set; }

	public bool Reload { get; set; }

	public bool Archived { get; set; }

	public double OnHand { get; set; }

	public bool CanRecord { get; set; }
}

internal static class FiredAmmoEntry
{
	public static JsonObject CreatePayload(AmmoSnapshot Ammo, string? QuantityText, string? Location, DateTime Date)
	{
		if (!int.TryParse(QuantityText, NumberStyles.None, CultureInfo.InvariantCulture, out int quantity) ||
			quantity < 1 || quantity > 1_000_000 || quantity > Ammo.OnHand)
		{
			double max = Math.Min(1_000_000, Math.Max(0, Math.Floor(Ammo.OnHand)));
			throw new FormatException($"Enter a whole number from 1 to {max:N0}.");
		}
		string location = Location?.Trim() ?? "";
		if (location.Length == 0 || location.Length > 100)
		{
			throw new FormatException("Enter a firing location of up to 100 characters.");
		}
		return new JsonObject
		{
			["ammoKey"] = Ammo.Key,
			["quantity"] = quantity,
			["location"] = location,
			["date"] = Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
		};
	}
}

internal sealed class AmmoCard
{
	private readonly BatchSnapshot? m_Batch;

	public AmmoSnapshot Ammo { get; }

	public string Bullet => Display(m_Batch?.DisplayBullet);

	public string Case => Display(m_Batch?.DisplayCase);

	public string Powder => Display(m_Batch?.DisplayPowder);

	private AmmoCard(AmmoSnapshot Ammo, BatchSnapshot? Batch)
	{
		this.Ammo = Ammo;
		m_Batch = Batch;
	}

	private static string Display(string? Value) => string.IsNullOrWhiteSpace(Value) ? "Unavailable" : Value;

	public static List<AmmoCard> Create(IEnumerable<AmmoSnapshot> Ammo, IEnumerable<BatchSnapshot> Batches)
	{
		Dictionary<int, BatchSnapshot> batches = Batches.GroupBy(batch => batch.Id)
			.Where(group => group.Key > 0 && group.Count() == 1)
			.ToDictionary(group => group.Key, group => group.Single());
		return Ammo.Select(ammo => new AmmoCard(ammo,
			ammo.Reload && batches.TryGetValue(ammo.BatchId, out BatchSnapshot? batch) ? batch : null)).ToList();
	}
}

internal static class SnapshotFilters
{
	public static List<string> Calibers(IEnumerable<string> Values) => Values
		.Where(value => !string.IsNullOrWhiteSpace(value))
		.Distinct(StringComparer.OrdinalIgnoreCase)
		.OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase)
		.ToList();

	public static List<BatchSnapshot> Batches(IEnumerable<BatchSnapshot> Batches, bool HideArchived, string? Caliber) => Batches
		.Where(batch => (!HideArchived || !batch.Archived) &&
			(Caliber == null || string.Equals(batch.Caliber, Caliber, StringComparison.OrdinalIgnoreCase)))
		.ToList();

	public static List<AmmoSnapshot> Ammo(IEnumerable<AmmoSnapshot> Ammo, bool HideZero, string? Caliber) => Ammo
		.Where(ammo => (!HideZero || ammo.OnHand != 0) &&
			(Caliber == null || string.Equals(ammo.Caliber, Caliber, StringComparison.OrdinalIgnoreCase)))
		.ToList();
}
