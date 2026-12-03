using System;
using System.Collections.Generic;
using System.Linq;

namespace ReloadersWorkShop;

// Builds a new batch test from selected tests and shots without modifying the originals.
public static class cBatchTestMerger
{
	public class MergeField
	{
		public string Name;

		public List<object> Values = new List<object>();

		public Func<cBatchTest, object> Get;

		public Action<cBatchTest, object> Set;

		public Func<object, object, bool> AreEqual = (object a, object b) => object.Equals(a, b);

		public static string Display(object Value)
		{
			if (Value == null)
			{
				return "(none)";
			}
			if (Value is DateTime dateTime)
			{
				return dateTime.ToShortDateString();
			}
			string text = Value.ToString();
			return (text.Length == 0) ? "(none)" : text;
		}
	}

	private static MergeField Field<T>(string Name, Func<cBatchTest, T> Get, Action<cBatchTest, T> Set)
	{
		return new MergeField
		{
			Name = Name,
			Get = (cBatchTest t) => Get(t),
			Set = delegate(cBatchTest t, object v)
			{
				Set(t, (T)v);
			}
		};
	}

	private static List<MergeField> AllFields()
	{
		MergeField mergeField = Field("Firearm", (cBatchTest t) => t.Firearm, delegate(cBatchTest t, cFirearm v)
		{
			t.Firearm = v;
		});
		mergeField.AreEqual = (object a, object b) => (a == null || b == null) ? (a == b) : ((cFirearm)a).CompareTo((cFirearm)b) == 0;
		return new List<MergeField>
		{
			Field("Test date", (cBatchTest t) => t.TestDate, delegate(cBatchTest t, DateTime v) { t.TestDate = v; }),
			mergeField,
			Field("Location", (cBatchTest t) => t.Location ?? "", delegate(cBatchTest t, string v) { t.Location = v; }),
			Field("Suppressed", (cBatchTest t) => t.Suppressed, delegate(cBatchTest t, bool v) { t.Suppressed = v; }),
			Field("Temperature", (cBatchTest t) => t.Temperature, delegate(cBatchTest t, int v) { t.Temperature = v; }),
			Field("Altitude", (cBatchTest t) => t.Altitude, delegate(cBatchTest t, int v) { t.Altitude = v; }),
			Field("Barometric pressure", (cBatchTest t) => t.BarometricPressure, delegate(cBatchTest t, double v) { t.BarometricPressure = v; }),
			Field("Humidity", (cBatchTest t) => t.Humidity, delegate(cBatchTest t, double v) { t.Humidity = v; }),
			Field("Wind speed", (cBatchTest t) => t.WindSpeed, delegate(cBatchTest t, int v) { t.WindSpeed = v; }),
			Field("Wind direction", (cBatchTest t) => t.WindDirection, delegate(cBatchTest t, int v) { t.WindDirection = v; }),
			Field("Best group", (cBatchTest t) => t.BestGroup, delegate(cBatchTest t, double v) { t.BestGroup = v; }),
			Field("Best group range", (cBatchTest t) => t.BestGroupRange, delegate(cBatchTest t, double v) { t.BestGroupRange = v; }),
			Field("Manual mean velocity", (cBatchTest t) => t.ManualMeanVelocity, delegate(cBatchTest t, int v) { t.ManualMeanVelocity = v; }),
			Field("Manual std. dev.", (cBatchTest t) => t.ManualStdDev, delegate(cBatchTest t, double v) { t.ManualStdDev = v; }),
			Field("Manual extreme spread", (cBatchTest t) => t.ManualExtremeSpread, delegate(cBatchTest t, int v) { t.ManualExtremeSpread = v; })
		};
	}

	// Returns only the fields whose values differ between the sources; the first source's value is listed first.
	public static List<MergeField> FindConflicts(IList<cBatchTest> Sources)
	{
		List<MergeField> list = new List<MergeField>();
		foreach (MergeField item in AllFields())
		{
			foreach (cBatchTest Source in Sources)
			{
				object value = item.Get(Source);
				if (!item.Values.Any((object existing) => item.AreEqual(existing, value)))
				{
					item.Values.Add(value);
				}
			}
			if (item.Values.Count > 1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	// Choices maps a conflicting field name to the index of the chosen value; unresolved fields use the first source's value.
	public static cBatchTest Merge(IList<cBatchTest> Sources, IList<cTestShot> Shots, IList<MergeField> Conflicts, IDictionary<string, int> Choices)
	{
		if (Sources == null || Sources.Count < 2)
		{
			throw new ArgumentException("At least two tests are required to merge.");
		}
		cBatchTest cBatchTest2 = new cBatchTest(Sources[0]);
		foreach (MergeField Conflict in Conflicts)
		{
			int value;
			int index = (Choices != null && Choices.TryGetValue(Conflict.Name, out value)) ? value : 0;
			Conflict.Set(cBatchTest2, Conflict.Values[index]);
		}
		cBatchTest2.TestShotList.Clear();
		foreach (cTestShot Shot in Shots)
		{
			cBatchTest2.TestShotList.Add(new cTestShot(Shot));
		}
		string[] array = Sources.Select((cBatchTest t) => (t.Notes ?? "").Trim()).Where((string n) => n.Length > 0).Distinct().ToArray();
		cBatchTest2.Notes = string.Join("\r\n", array);
		int num = Sources.Sum((cBatchTest t) => t.NumRounds);
		if (cBatchTest2.Batch != null && cBatchTest2.Batch.NumRounds >= Shots.Count)
		{
			num = Math.Min(num, cBatchTest2.Batch.NumRounds);
		}
		cBatchTest2.NumRounds = Math.Max(num, Shots.Count);
		return cBatchTest2;
	}
}
