using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ReloadersWorkShop;

// Builds the companion snapshot and applies phone operations to the live desktop model. Every public member must be
// called on the desktop UI thread. Units are the desktop's internal units: degrees F, feet, inHg, humidity 0..1,
// mph, degrees, inches (groups), yards (range), feet per second.
public sealed class cSyncEngine
{
	public const int ProtocolVersion = 1;

	public const int MaxNoteLength = 4000;

	public const int MaxShots = 500;

	public const int MaxOperationsPerRequest = 50;

	private readonly cDataFiles m_Data;

	private readonly cSyncState m_State;

	private readonly string m_DataFilePath;

	private readonly Func<bool> m_Save;

	private readonly Func<bool> m_IsBusy;

	private readonly Action m_Changed;

	public cSyncEngine(cDataFiles DataFiles, cSyncState State, string DataFilePath, Func<bool> Save, Func<bool> IsBusy, Action Changed)
	{
		m_Data = DataFiles;
		m_State = State;
		m_DataFilePath = DataFilePath;
		m_Save = Save;
		m_IsBusy = IsBusy ?? (() => false);
		m_Changed = Changed ?? (() => { });
	}

	public static string AmmoKey(cAmmo Ammo)
	{
		return string.Join("|", Ammo.Manufacturer?.Name ?? "", Ammo.PartNumber ?? "", Ammo.Type ?? "", Ammo.Caliber?.ToString() ?? "", Ammo.BatchID.ToString(CultureInfo.InvariantCulture), Ammo.Reload ? "R" : "F");
	}

	private static string Iso(DateTime Date)
	{
		return Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
	}

	private static string Safe(Func<object> Getter)
	{
		try
		{
			return Getter()?.ToString() ?? "";
		}
		catch
		{
			return "";
		}
	}

	public Dictionary<string, object> BuildSnapshot()
	{
		Dictionary<string, int> keyCounts = new Dictionary<string, int>();
		foreach (cAmmo ammo in m_Data.AmmoList)
		{
			string key = AmmoKey(ammo);
			keyCounts[key] = (keyCounts.TryGetValue(key, out var value) ? value : 0) + 1;
		}
		List<object> ammoList = new List<object>();
		foreach (cAmmo ammo2 in m_Data.AmmoList)
		{
			string key2 = AmmoKey(ammo2);
			ammoList.Add(new Dictionary<string, object>
			{
				["key"] = key2,
				["description"] = Safe(() => ammo2.ToString()),
				["shortDescription"] = Safe(() => ammo2.DisplayShortName(ammo2.ToString())),
				["caliber"] = Safe(() => ammo2.Caliber),
				["manufacturer"] = Safe(() => ammo2.Manufacturer?.Name),
				["partNumber"] = ammo2.PartNumber ?? "",
				["type"] = ammo2.Type ?? "",
				["batchId"] = ammo2.BatchID,
				["reload"] = ammo2.Reload,
				["archived"] = ammo2.Archived,
				["onHand"] = ammo2.QuantityOnHand,
				["canRecord"] = keyCounts[key2] == 1 && !ammo2.Archived
			});
		}
		Dictionary<string, int> firearmCounts = new Dictionary<string, int>();
		foreach (cFirearm firearm in m_Data.FirearmList)
		{
			string key3 = Safe(() => firearm.ToString());
			firearmCounts[key3] = (firearmCounts.TryGetValue(key3, out var value2) ? value2 : 0) + 1;
		}
		List<object> firearmList = firearmCounts.Where((KeyValuePair<string, int> p) => p.Value == 1 && p.Key.Length > 0).Select((KeyValuePair<string, int> p) => (object)p.Key).ToList();
		List<object> batchList = new List<object>();
		foreach (cBatch batch in m_Data.BatchList)
		{
			List<object> tests = new List<object>();
			for (int i = 0; i < batch.BatchTestList.Count; i++)
			{
				cBatchTest t = batch.BatchTestList[i];
				tests.Add(new Dictionary<string, object>
				{
					["primary"] = i == 0,
					["testDate"] = Iso(t.TestDate),
					["firearm"] = Safe(() => t.Firearm),
					["location"] = t.Location ?? "",
					["numRounds"] = t.NumRounds,
					["shots"] = t.TestShotList.Count,
					["muzzleVelocity"] = t.MuzzleVelocity,
					["bestGroup"] = t.BestGroup,
					["bestGroupRange"] = t.BestGroupRange,
					["notes"] = t.Notes ?? ""
				});
			}
			batchList.Add(new Dictionary<string, object>
			{
				["id"] = batch.BatchID,
				["userId"] = batch.UserID ?? "",
				["dateLoaded"] = Iso(batch.DateLoaded),
				["load"] = Safe(() => batch.Load.ToShortString()),
				["shortLoad"] = Safe(() => batch.Load.Bullet.DisplayShortName(batch.Load.Bullet.ToShortString()) + " Bullet, " + batch.Load.Powder.DisplayShortName(batch.Load.Powder.ToString()) + " Powder"),
				["caliber"] = Safe(() => batch.Load.Caliber),
				["bullet"] = Safe(() => batch.Load.Bullet),
				["shortBullet"] = Safe(() => batch.Load.Bullet.DisplayShortName(batch.Load.Bullet.ToString())),
				["powder"] = Safe(() => batch.Load.Powder),
				["shortPowder"] = Safe(() => batch.Load.Powder.DisplayShortName(batch.Load.Powder.ToString())),
				["primer"] = Safe(() => batch.Load.Primer),
				["shortPrimer"] = Safe(() => batch.Load.Primer.DisplayShortName(batch.Load.Primer.ToString())),
				["case"] = Safe(() => batch.Load.Case),
				["shortCase"] = Safe(() => batch.Load.Case.DisplayShortName(batch.Load.Case.ToString())),
				["firearm"] = Safe(() => batch.Firearm),
				["powderWeight"] = batch.PowderWeight,
				["numRounds"] = batch.NumRounds,
				["timesFired"] = batch.TimesFired,
				["coal"] = batch.COL,
				["cbto"] = batch.CBTO,
				["notes"] = batch.Notes ?? "",
				["archived"] = batch.Archived,
				["tests"] = tests
			});
		}
		return new Dictionary<string, object>
		{
			["protocol"] = ProtocolVersion,
			["databaseId"] = m_State.DatabaseId,
			["epoch"] = m_State.Epoch,
			["generated"] = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
			["batches"] = batchList,
			["ammo"] = ammoList,
			["firearms"] = firearmList
		};
	}

	private static Dictionary<string, object> Result(string Id, string Status, string Reason = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["id"] = Id,
			["status"] = Status
		};
		if (Reason != null)
		{
			dictionary["reason"] = Reason;
		}
		return dictionary;
	}

	private sealed class Rejected : Exception
	{
		public readonly string Status;

		public Rejected(string Status, string Message)
			: base(Message)
		{
			this.Status = Status;
		}
	}

	private static object Get(IDictionary<string, object> D, string Key)
	{
		return (D != null && D.TryGetValue(Key, out var value)) ? value : null;
	}

	private static string Str(IDictionary<string, object> D, string Key, int Max, bool fRequired)
	{
		string text = Get(D, Key) as string;
		if (text == null)
		{
			if (fRequired)
			{
				throw new Rejected("rejected", $"'{Key}' is required.");
			}
			return "";
		}
		text = text.Trim();
		if (text.Length > Max)
		{
			throw new Rejected("rejected", $"'{Key}' is too long.");
		}
		if (fRequired && text.Length == 0)
		{
			throw new Rejected("rejected", $"'{Key}' is required.");
		}
		return text;
	}

	private static double Num(IDictionary<string, object> D, string Key, double Min, double Max, double? Default = null)
	{
		object obj = Get(D, Key);
		if (obj == null)
		{
			if (Default.HasValue)
			{
				return Default.Value;
			}
			throw new Rejected("rejected", $"'{Key}' is required.");
		}
		double num;
		try
		{
			num = ((obj is string s) ? double.Parse(s, CultureInfo.InvariantCulture) : Convert.ToDouble(obj, CultureInfo.InvariantCulture));
		}
		catch (Exception)
		{
			throw new Rejected("rejected", $"'{Key}' is not a number.");
		}
		if (double.IsNaN(num) || double.IsInfinity(num) || num < Min || num > Max)
		{
			throw new Rejected("rejected", $"'{Key}' must be between {Min} and {Max}.");
		}
		return num;
	}

	private static int Int(IDictionary<string, object> D, string Key, int Min, int Max, int? Default = null)
	{
		double num = Num(D, Key, Min, Max, Default);
		if (num != Math.Floor(num))
		{
			throw new Rejected("rejected", $"'{Key}' must be a whole number.");
		}
		return (int)num;
	}

	private static bool Bool(IDictionary<string, object> D, string Key)
	{
		return Get(D, Key) is bool flag && flag;
	}

	private static DateTime Date(IDictionary<string, object> D, string Key)
	{
		string s = Str(D, Key, 10, fRequired: true);
		if (!DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			throw new Rejected("rejected", $"'{Key}' must be yyyy-MM-dd.");
		}
		return result;
	}

	private cBatch FindBatch(IDictionary<string, object> Op)
	{
		int id = Int(Op, "batchId", 1, int.MaxValue);
		cBatch cBatch2 = m_Data.BatchList.Cast<cBatch>().FirstOrDefault((cBatch b) => b.BatchID == id);
		if (cBatch2 == null)
		{
			throw new Rejected("conflict", "The batch no longer exists on the desktop.");
		}
		if (cBatch2.Archived)
		{
			throw new Rejected("conflict", "The batch is archived on the desktop.");
		}
		return cBatch2;
	}

	// Mutates the model and returns an action that reverses it if the commit fails.
	private Action Mutate(string Type, IDictionary<string, object> Op)
	{
		switch (Type)
		{
		case "addBatchNote":
		{
			cBatch batch = FindBatch(Op);
			string text = Str(Op, "text", MaxNoteLength, fRequired: true);
			string text2 = Str(Op, "createdAt", 32, fRequired: false);
			DateTime dateTime;
			if (text2.Length == 0)
			{
				dateTime = DateTime.Now;
			}
			else if (DateTime.TryParse(text2, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
			{
				dateTime = result.ToLocalTime();
			}
			else
			{
				throw new Rejected("rejected", "'createdAt' must be a valid date and time.");
			}
			string text3 = dateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
			string notes = batch.Notes ?? "";
			batch.Notes = ((notes.Length > 0) ? (notes + "\r\n") : "") + $"[{text3} phone] {text}";
			return delegate
			{
				batch.Notes = notes;
			};
		}
		case "addBatchTest":
			return AddBatchTest(Op);
		case "recordFired":
			return RecordFired(Op);
		default:
			throw new Rejected("rejected", "Unknown operation type.");
		}
	}

	private Action AddBatchTest(IDictionary<string, object> Op)
	{
		cBatch batch = FindBatch(Op);
		IDictionary<string, object> dictionary = Get(Op, "test") as IDictionary<string, object>;
		if (dictionary == null)
		{
			throw new Rejected("rejected", "'test' is required.");
		}
		cFirearm cFirearm2 = batch.Firearm;
		string text = Str(dictionary, "firearm", 200, fRequired: false);
		if (text.Length > 0)
		{
			List<cFirearm> list = m_Data.FirearmList.Cast<cFirearm>().Where((cFirearm f) => Safe(() => f.ToString()) == text).ToList();
			if (list.Count != 1)
			{
				throw new Rejected("conflict", (list.Count == 0) ? "The firearm no longer exists on the desktop." : "The firearm name is ambiguous on the desktop.");
			}
			cFirearm2 = list[0];
		}
		if (cFirearm2 == null)
		{
			throw new Rejected("conflict", "The batch has no firearm and none was specified.");
		}
		cBatchTest cBatchTest2 = new cBatchTest
		{
			Batch = batch,
			Firearm = cFirearm2,
			TestDate = Date(dictionary, "testDate"),
			Location = Str(dictionary, "location", 100, fRequired: false),
			Suppressed = Bool(dictionary, "suppressed"),
			Temperature = Int(dictionary, "temperature", 0, 150, 59),
			Altitude = Int(dictionary, "altitude", 0, 99999, 0),
			BarometricPressure = Num(dictionary, "pressure", 25.0, 33.0, 29.92),
			Humidity = Num(dictionary, "humidity", 0.0, 1.0, 0.78),
			WindSpeed = Int(dictionary, "windSpeed", 0, 200, 0),
			WindDirection = Int(dictionary, "windDirection", 0, 360, 0),
			NumRounds = Int(dictionary, "numRounds", 0, batch.NumRounds),
			BestGroup = Num(dictionary, "bestGroup", 0.0, 1000.0, 0.0),
			BestGroupRange = Num(dictionary, "bestGroupRange", 0.0, 10000.0, 0.0),
			Notes = Str(dictionary, "notes", MaxNoteLength, fRequired: false),
			ManualMeanVelocity = Int(dictionary, "manualMeanVelocity", 0, 6000, 0),
			ManualStdDev = Num(dictionary, "manualStdDev", 0.0, 1000.0, 0.0),
			ManualExtremeSpread = Int(dictionary, "manualExtremeSpread", 0, 6000, 0)
		};
		if (cBatchTest2.TestDate < batch.DateLoaded)
		{
			throw new Rejected("rejected", "The test date is before the batch was loaded.");
		}
		if (Get(dictionary, "shots") is System.Collections.IList list2)
		{
			if (list2.Count > MaxShots || list2.Count > cBatchTest2.NumRounds)
			{
				throw new Rejected("rejected", "Too many shots for the number of rounds tested.");
			}
			foreach (object item in list2)
			{
				IDictionary<string, object> dictionary2 = item as IDictionary<string, object>;
				if (dictionary2 == null)
				{
					throw new Rejected("rejected", "Invalid shot.");
				}
				cBatchTest2.TestShotList.Add(new cTestShot
				{
					MuzzleVelocity = Int(dictionary2, "muzzleVelocity", 0, 6000, 0),
					Pressure = Int(dictionary2, "pressure", 0, 200000, 0),
					Misfire = Bool(dictionary2, "misfire"),
					Squib = Bool(dictionary2, "squib")
				});
			}
		}
		bool fPrimary = batch.BatchTestList.Count == 0;
		batch.BatchTestList.Add(cBatchTest2);
		if (fPrimary)
		{
			batch.SyncPrimaryChargeTest();
		}
		return delegate
		{
			batch.BatchTestList.Remove(cBatchTest2);
			if (fPrimary)
			{
				batch.SyncPrimaryChargeTest();
			}
		};
	}

	private Action RecordFired(IDictionary<string, object> Op)
	{
		string key = Str(Op, "ammoKey", 500, fRequired: true);
		List<cAmmo> list = m_Data.AmmoList.Cast<cAmmo>().Where((cAmmo a) => AmmoKey(a) == key).ToList();
		if (list.Count == 0)
		{
			throw new Rejected("conflict", "That ammunition no longer exists on the desktop.");
		}
		if (list.Count > 1)
		{
			throw new Rejected("conflict", "That ammunition is ambiguous on the desktop; record it there.");
		}
		cAmmo ammo = list[0];
		if (ammo.Archived)
		{
			throw new Rejected("conflict", "That ammunition is archived on the desktop.");
		}
		int num = Int(Op, "quantity", 1, 1000000);
		string source = Str(Op, "location", 100, fRequired: true);
		DateTime dateTime = Date(Op, "date");
		if ((double)num > ammo.QuantityOnHand)
		{
			throw new Rejected("conflict", $"Only {ammo.QuantityOnHand:G0} rounds are on hand on the desktop.");
		}
		cTransaction cTransaction2 = new cTransaction
		{
			Supply = ammo,
			TransactionType = cTransaction.eTransactionType.Fired,
			Quantity = num,
			Source = source,
			Date = ((dateTime.Date == DateTime.Today) ? DateTime.Now : dateTime.Date),
			Cost = m_Data.SupplyCostEach(ammo) * (double)num
		};
		ammo.TransactionList.Add(cTransaction2);
		ammo.TransactionList.Sort();
		ammo.RecalculateInventory(m_Data);
		return delegate
		{
			ammo.TransactionList.Remove(cTransaction2);
			ammo.RecalculateInventory(m_Data);
		};
	}

	public Dictionary<string, object> Apply(IDictionary<string, object> Op)
	{
		string text = Get(Op, "id") as string;
		if (text == null || text.Length < 8 || text.Length > 64 || !text.All((char c) => char.IsLetterOrDigit(c) || c == '-' || c == '_'))
		{
			return Result(text ?? "", "rejected", "Invalid operation id.");
		}
		string text2 = m_State.FindReceipt(text);
		if (text2 != null)
		{
			return Result(text, "duplicate", "Already applied.");
		}
		if (!m_State.VerifyDataFile(m_DataFilePath))
		{
			return Result(text, "paused", m_State.PauseReason);
		}
		if (m_IsBusy())
		{
			return Result(text, "busy", "The desktop is busy with an open dialog. Try again shortly.");
		}
		string text3 = Get(Op, "type") as string ?? "";
		Action action;
		try
		{
			action = Mutate(text3, Op);
		}
		catch (Rejected rejected)
		{
			return Result(text, rejected.Status, rejected.Message);
		}
		try
		{
			m_State.BeginOperation(m_DataFilePath, text);
		}
		catch (Exception)
		{
			action();
			return Result(text, "error", "Could not record the operation on the desktop.");
		}
		bool flag;
		try
		{
			flag = m_Save();
		}
		catch (Exception)
		{
			flag = false;
		}
		if (!flag)
		{
			action();
			try
			{
				m_State.CompleteOperation(m_DataFilePath, text, null, fDataSaved: false);
			}
			catch (Exception)
			{
				m_State.Paused = true;
				m_State.PauseReason = "The desktop could not save and could not clear an in-progress operation. Pair the phone again.";
			}
			return Result(text, "error", "The desktop could not save the change.");
		}
		try
		{
			m_State.CompleteOperation(m_DataFilePath, text, "applied", fDataSaved: true);
		}
		catch (Exception)
		{
			m_State.Paused = true;
			m_State.PauseReason = "A change was saved but its receipt could not be recorded. Pair the phone again.";
			m_Changed();
			return Result(text, "error", "The change was saved on the desktop but could not be confirmed; sync is paused.");
		}
		m_Changed();
		return Result(text, "applied");
	}

	public List<object> ApplyAll(IList<object> Operations)
	{
		List<object> list = new List<object>();
		if (Operations.Count > MaxOperationsPerRequest)
		{
			throw new ArgumentException("Too many operations.");
		}
		foreach (object Operation in Operations)
		{
			IDictionary<string, object> dictionary = Operation as IDictionary<string, object>;
			list.Add((dictionary == null) ? Result("", "rejected", "Invalid operation.") : Apply(dictionary));
		}
		return list;
	}
}
