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

	public string Caliber { get; set; } = "";

	public string Bullet { get; set; } = "";

	public string Powder { get; set; } = "";

	public string Primer { get; set; } = "";

	public string Case { get; set; } = "";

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
