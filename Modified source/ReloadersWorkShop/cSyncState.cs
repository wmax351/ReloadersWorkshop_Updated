using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace ReloadersWorkShop;

// Companion pairing and sync receipts, kept in a sidecar file next to the database so the binary format is untouched.
// The data file's fingerprint is recorded on every app save; a different fingerprint at sync time means the file was
// restored, replaced or edited outside the app, so sync pauses until the user re-pairs.
public sealed class cSyncState
{
	private const int MaxReceipts = 10000;

	private static readonly object sm_Lock = new object();

	private static string sm_Path;

	private static cSyncState sm_Current;

	public string DatabaseId { get; set; } = Guid.NewGuid().ToString("N");

	public int Epoch { get; set; } = 1;

	public string ProtectedSecret { get; set; } = "";

	public string DeviceName { get; set; } = "";

	public string Fingerprint { get; set; } = "";

	public bool Paused { get; set; }

	public string PauseReason { get; set; } = "";

	public string PendingOperation { get; set; } = "";

	public List<string> ReceiptIds { get; set; } = new List<string>();

	public List<string> ReceiptResults { get; set; } = new List<string>();

	public bool IsPaired => !string.IsNullOrEmpty(ProtectedSecret);

	public static string SidecarPath(string DataFilePath)
	{
		return Path.Combine(Path.GetDirectoryName(DataFilePath), "ReloadersWorkShop.sync.json");
	}

	public static string Fingerprinting(string DataFilePath)
	{
		if (!File.Exists(DataFilePath))
		{
			return "";
		}
		using FileStream inputStream = new FileStream(DataFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "");
	}

	public static cSyncState Load(string DataFilePath)
	{
		lock (sm_Lock)
		{
			string text = SidecarPath(DataFilePath);
			if (sm_Current != null && sm_Path == text)
			{
				return sm_Current;
			}
			cSyncState cSyncState2 = null;
			if (File.Exists(text))
			{
				try
				{
					cSyncState2 = new JavaScriptSerializer().Deserialize<cSyncState>(File.ReadAllText(text, Encoding.UTF8));
				}
				catch
				{
					cSyncState2 = null;
				}
				if (cSyncState2 == null || cSyncState2.ReceiptIds == null || cSyncState2.ReceiptResults == null || cSyncState2.ReceiptIds.Count != cSyncState2.ReceiptResults.Count)
				{
					cSyncState2 = new cSyncState
					{
						Paused = true,
						PauseReason = "The companion sync state file could not be read. Pair the phone again."
					};
				}
				else if (!string.IsNullOrEmpty(cSyncState2.PendingOperation))
				{
					cSyncState2.Paused = true;
					cSyncState2.PauseReason = "A phone change was interrupted before it was confirmed. Review the desktop data, then pair the phone again.";
				}
			}
			else
			{
				cSyncState2 = new cSyncState();
			}
			sm_Path = text;
			sm_Current = cSyncState2;
			return cSyncState2;
		}
	}

	public static void ResetCache()
	{
		lock (sm_Lock)
		{
			sm_Current = null;
			sm_Path = null;
		}
	}

	// Called after the app commits the database. Does nothing unless the companion has been set up and is not paused.
	public static void NoteSaved(string DataFilePath)
	{
		try
		{
			if (!File.Exists(SidecarPath(DataFilePath)))
			{
				return;
			}
			cSyncState cSyncState2 = Load(DataFilePath);
			lock (sm_Lock)
			{
				if (!cSyncState2.Paused && string.IsNullOrEmpty(cSyncState2.PendingOperation))
				{
					cSyncState2.Fingerprint = Fingerprinting(DataFilePath);
					cSyncState2.Persist(DataFilePath);
				}
			}
		}
		catch
		{
		}
	}

	// Called when a backup is restored through the app.
	public static void NoteRestored(string DataFilePath)
	{
		try
		{
			if (!File.Exists(SidecarPath(DataFilePath)))
			{
				return;
			}
			cSyncState cSyncState2 = Load(DataFilePath);
			lock (sm_Lock)
			{
				cSyncState2.Paused = true;
				cSyncState2.PauseReason = "A backup was restored. Pair the phone again before syncing.";
				cSyncState2.Persist(DataFilePath);
			}
		}
		catch
		{
		}
	}

	// Pauses sync if the data file no longer matches the last file this app wrote.
	public bool VerifyDataFile(string DataFilePath)
	{
		lock (sm_Lock)
		{
			if (Paused)
			{
				return false;
			}
			if (Fingerprint.Length == 0 || Fingerprinting(DataFilePath) != Fingerprint)
			{
				Paused = true;
				PauseReason = "The database file changed outside the app (restore, copy or external edit). Pair the phone again before syncing.";
				Persist(DataFilePath);
				return false;
			}
			return true;
		}
	}

	public byte[] GetSecret()
	{
		if (!IsPaired)
		{
			return null;
		}
		return ProtectedData.Unprotect(Convert.FromBase64String(ProtectedSecret), null, DataProtectionScope.CurrentUser);
	}

	// Creates a new pairing secret, invalidating the previous phone, receipts and any pause.
	public byte[] Pair(string DataFilePath, string Device)
	{
		lock (sm_Lock)
		{
			byte[] array = cSyncCrypto.NewSecret();
			ProtectedSecret = Convert.ToBase64String(ProtectedData.Protect(array, null, DataProtectionScope.CurrentUser));
			DeviceName = Device ?? "";
			Epoch++;
			Paused = false;
			PauseReason = "";
			PendingOperation = "";
			ReceiptIds.Clear();
			ReceiptResults.Clear();
			Fingerprint = Fingerprinting(DataFilePath);
			Persist(DataFilePath);
			return array;
		}
	}

	public void Unpair(string DataFilePath)
	{
		lock (sm_Lock)
		{
			ProtectedSecret = "";
			DeviceName = "";
			Epoch++;
			Persist(DataFilePath);
		}
	}

	public string FindReceipt(string OperationId)
	{
		lock (sm_Lock)
		{
			int num = ReceiptIds.IndexOf(OperationId);
			return (num >= 0) ? ReceiptResults[num] : null;
		}
	}

	public void BeginOperation(string DataFilePath, string OperationId)
	{
		lock (sm_Lock)
		{
			PendingOperation = OperationId;
			Persist(DataFilePath);
		}
	}

	// Records the result and refreshes the fingerprint in one sidecar write.
	public void CompleteOperation(string DataFilePath, string OperationId, string Result, bool fDataSaved)
	{
		lock (sm_Lock)
		{
			PendingOperation = "";
			if (Result != null)
			{
				ReceiptIds.Add(OperationId);
				ReceiptResults.Add(Result);
				while (ReceiptIds.Count > MaxReceipts)
				{
					ReceiptIds.RemoveAt(0);
					ReceiptResults.RemoveAt(0);
				}
			}
			if (fDataSaved)
			{
				Fingerprint = Fingerprinting(DataFilePath);
			}
			Persist(DataFilePath);
		}
	}

	private void Persist(string DataFilePath)
	{
		string text = SidecarPath(DataFilePath);
		string text2 = text + ".tmp";
		File.WriteAllText(text2, new JavaScriptSerializer().Serialize(this), Encoding.UTF8);
		if (File.Exists(text))
		{
			File.Replace(text2, text, null, ignoreMetadataErrors: true);
		}
		else
		{
			File.Move(text2, text);
		}
	}
}
