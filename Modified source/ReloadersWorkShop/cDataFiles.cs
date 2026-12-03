using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using CommonLib.Controls;
using CommonLib.Conversions;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cDataFiles
{
	public enum eDataType
	{
		Altitude,
		BulletWeight,
		CanWeight,
		Dimension,
		Firearm,
		GroupSize,
		PowderWeight,
		Pressure,
		Range,
		ShotWeight,
		Speed,
		Temperature,
		Velocity,
		Quantity,
		Cost
	}

	public enum eExportType
	{
		CSV,
		XML
	}

	private Form m_MainForm;

	private bool m_fCanSave = true;

	private cBatchList m_BatchList;

	private cBulletList m_BulletList;

	private cCaliberList m_CaliberList;

	private cCaseList m_CaseList;

	private cFirearmList m_FirearmList;

	private cLoadList m_LoadList;

	private cManufacturerList m_ManufacturerList;

	private cPowderList m_PowderList;

	private cPrimerList m_PrimerList;

	private cAmmoList m_AmmoList;

	private cGearList m_GearList;

	private cToolList m_ToolList;

	private cManufacturer m_BatchManufacturer;

	public int ActivityCount
	{
		get
		{
			int num = 0;
			foreach (cSupply ammo in m_AmmoList)
			{
				num += ammo.TransactionList.Count;
			}
			foreach (cBullet bullet in m_BulletList)
			{
				num += bullet.TransactionList.Count;
			}
			foreach (cCase @case in m_CaseList)
			{
				num += @case.TransactionList.Count;
			}
			foreach (cPowder powder in m_PowderList)
			{
				num += powder.TransactionList.Count;
			}
			foreach (cPrimer primer in m_PrimerList)
			{
				num += primer.TransactionList.Count;
			}
			return num;
		}
	}

	public cAmmoList AmmoList => m_AmmoList;

	public cBatchList BatchList => m_BatchList;

	public cBulletList BulletList => m_BulletList;

	public cManufacturer BatchManufacturer => m_BatchManufacturer;

	public cCaliberList CaliberList => m_CaliberList;

	public cCaseList CaseList => m_CaseList;

	public string CostText
	{
		get
		{
			string text = "(Costs and values based on ";
			text = ((!cPreferences.StaticPreferences.AverageCosts) ? (text + "last purchase only,") : (text + "average of all purchases,"));
			if (!cPreferences.StaticPreferences.IncludeTaxShipping)
			{
				text += " not";
			}
			return text + " including tax & shipping)";
		}
	}

	public cFirearmList FirearmList => m_FirearmList;

	public DateTime FirstTransactionDate
	{
		get
		{
			DateTime dateTime = new DateTime(2098, 1, 1);
			foreach (cBullet bullet in m_BulletList)
			{
				foreach (cTransaction transaction in bullet.TransactionList)
				{
					if (transaction.Date < dateTime)
					{
						dateTime = transaction.Date;
					}
				}
			}
			foreach (cCase @case in m_CaseList)
			{
				foreach (cTransaction transaction2 in @case.TransactionList)
				{
					if (transaction2.Date < dateTime)
					{
						dateTime = transaction2.Date;
					}
				}
			}
			foreach (cPowder powder in m_PowderList)
			{
				foreach (cTransaction transaction3 in powder.TransactionList)
				{
					if (transaction3.Date < dateTime)
					{
						dateTime = transaction3.Date;
					}
				}
			}
			foreach (cPrimer primer in m_PrimerList)
			{
				foreach (cTransaction transaction4 in primer.TransactionList)
				{
					if (transaction4.Date < dateTime)
					{
						dateTime = transaction4.Date;
					}
				}
			}
			foreach (cSupply ammo in m_AmmoList)
			{
				foreach (cTransaction transaction5 in ammo.TransactionList)
				{
					if (transaction5.Date < dateTime)
					{
						dateTime = transaction5.Date;
					}
				}
			}
			return (dateTime.Year != 2098) ? new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0) : new DateTime(2010, 1, 1, 0, 0, 0);
		}
	}

	public cGearList GearList => m_GearList;

	public bool CanSave => m_fCanSave;

	public DateTime LastTransactionDate
	{
		get
		{
			DateTime dateTime = new DateTime(2010, 1, 1);
			foreach (cBullet bullet in m_BulletList)
			{
				foreach (cTransaction transaction in bullet.TransactionList)
				{
					if (transaction.Date > dateTime)
					{
						dateTime = transaction.Date;
					}
				}
			}
			foreach (cCase @case in m_CaseList)
			{
				foreach (cTransaction transaction2 in @case.TransactionList)
				{
					if (transaction2.Date > dateTime)
					{
						dateTime = transaction2.Date;
					}
				}
			}
			foreach (cPowder powder in m_PowderList)
			{
				foreach (cTransaction transaction3 in powder.TransactionList)
				{
					if (transaction3.Date > dateTime)
					{
						dateTime = transaction3.Date;
					}
				}
			}
			foreach (cPrimer primer in m_PrimerList)
			{
				foreach (cTransaction transaction4 in primer.TransactionList)
				{
					if (transaction4.Date > dateTime)
					{
						dateTime = transaction4.Date;
					}
				}
			}
			foreach (cSupply ammo in m_AmmoList)
			{
				foreach (cTransaction transaction5 in ammo.TransactionList)
				{
					if (transaction5.Date > dateTime)
					{
						dateTime = transaction5.Date;
					}
				}
			}
			return (dateTime.Year != 2010) ? new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 23, 59, 59) : DateTime.Now;
		}
	}

	public cLoadList LoadList => m_LoadList;

	public cManufacturerList ManufacturerList => m_ManufacturerList;

	public cPowderList PowderList => m_PowderList;

	public cPreferences Preferences => cPreferences.StaticPreferences;

	public cPrimerList PrimerList => m_PrimerList;

	public cToolList ToolList => m_ToolList;

	public int TransactionCount
	{
		get
		{
			int num = 0;
			foreach (cSupply ammo in m_AmmoList)
			{
				num += ammo.TransactionList.Count;
			}
			foreach (cBullet bullet in m_BulletList)
			{
				num += bullet.TransactionList.Count;
			}
			foreach (cCase @case in m_CaseList)
			{
				num += @case.TransactionList.Count;
			}
			foreach (cPowder powder in m_PowderList)
			{
				num += powder.TransactionList.Count;
			}
			foreach (cPrimer primer in m_PrimerList)
			{
				num += primer.TransactionList.Count;
			}
			return num;
		}
	}

	public cDataFiles()
	{
		m_BatchList = new cBatchList();
		m_BulletList = new cBulletList();
		m_CaliberList = new cCaliberList();
		m_CaseList = new cCaseList();
		m_FirearmList = new cFirearmList();
		m_LoadList = new cLoadList();
		m_ManufacturerList = new cManufacturerList();
		m_PowderList = new cPowderList();
		m_PrimerList = new cPrimerList();
		m_AmmoList = new cAmmoList();
		m_GearList = new cGearList();
		m_ToolList = new cToolList();
	}

	public cDataFiles(Form MainForm)
	{
		m_MainForm = MainForm;
		Load();
	}

	public double BatchBulletCost(int nBatchID)
	{
		cBatch batch = null;
		foreach (cBatch batch2 in m_BatchList)
		{
			if (batch2.BatchID == nBatchID)
			{
				batch = batch2;
				break;
			}
		}
		return BatchBulletCost(batch);
	}

	public double BatchBulletCost(cBatch Batch)
	{
		if (Batch == null)
		{
			return 0.0;
		}
		double result = 0.0;
		if (Batch.Load != null && Batch.Load.Bullet != null)
		{
			result = SupplyCostEach(Batch.Load.Bullet) * (double)Batch.NumRounds;
		}
		return result;
	}

	public double BatchCartridgeCost(int nBatchID)
	{
		cBatch batch = null;
		foreach (cBatch batch2 in m_BatchList)
		{
			if (batch2.BatchID == nBatchID)
			{
				batch = batch2;
				break;
			}
		}
		return BatchCartridgeCost(batch);
	}

	public double BatchCartridgeCost(cBatch Batch)
	{
		if (Batch == null)
		{
			return 0.0;
		}
		double num = 0.0;
		if (Batch.Load != null)
		{
			if (Batch.Load.Bullet != null)
			{
				num += SupplyCostEach(Batch.Load.Bullet);
			}
			if (Batch.Load.Powder != null)
			{
				num += SupplyCostEach(Batch.Load.Powder) * Batch.PowderWeight;
			}
			if (Batch.Load.Case != null && !Preferences.IgnoreBrassCost)
			{
				num += SupplyCostEach(Batch.Load.Case) / (double)(Batch.TimesFired + 1);
			}
			if (Batch.Load.Primer != null)
			{
				num += SupplyCostEach(Batch.Load.Primer);
			}
		}
		return num;
	}

	public double BatchCaseCost(int nBatchID)
	{
		cBatch batch = null;
		foreach (cBatch batch2 in m_BatchList)
		{
			if (batch2.BatchID == nBatchID)
			{
				batch = batch2;
				break;
			}
		}
		return BatchCaseCost(batch);
	}

	public double BatchCaseCost(cBatch Batch)
	{
		if (Batch == null)
		{
			return 0.0;
		}
		double result = 0.0;
		if (Batch.Load != null && Batch.Load.Case != null)
		{
			result = SupplyCostEach(Batch.Load.Case) * (double)Batch.NumRounds;
		}
		return result;
	}

	public double BatchCost(int nBatchID)
	{
		cBatch batchByID = GetBatchByID(nBatchID);
		return BatchCost(batchByID);
	}

	public double BatchCost(cBatch Batch)
	{
		if (Batch == null)
		{
			return 0.0;
		}
		return BatchCartridgeCost(Batch) * (double)Batch.NumRounds;
	}

	public double BatchPowderCost(int nBatchID)
	{
		cBatch batch = null;
		foreach (cBatch batch2 in m_BatchList)
		{
			if (batch2.BatchID == nBatchID)
			{
				batch = batch2;
				break;
			}
		}
		return BatchPowderCost(batch);
	}

	public double BatchPowderCost(cBatch Batch)
	{
		if (Batch == null)
		{
			return 0.0;
		}
		double result = 0.0;
		if (Batch.Load != null && Batch.Load.Powder != null)
		{
			result = SupplyCostEach(Batch.Load.Powder) * ((double)Batch.NumRounds * Batch.PowderWeight);
		}
		return result;
	}

	public double BatchPrimerCost(int nBatchID)
	{
		cBatch batch = null;
		foreach (cBatch batch2 in m_BatchList)
		{
			if (batch2.BatchID == nBatchID)
			{
				batch = batch2;
				break;
			}
		}
		return BatchPrimerCost(batch);
	}

	public double BatchPrimerCost(cBatch Batch)
	{
		if (Batch == null)
		{
			return 0.0;
		}
		double result = 0.0;
		if (Batch.Load != null && Batch.Load.Primer != null)
		{
			result = SupplyCostEach(Batch.Load.Primer) * (double)Batch.NumRounds;
		}
		return result;
	}

	public void CheckNonZero()
	{
		if (!cPreferences.StaticPreferences.AutoCheckNonZero)
		{
			return;
		}
		foreach (cBullet bullet in m_BulletList)
		{
			bullet.Checked = SupplyQuantity(bullet) != 0.0;
		}
		foreach (cCase @case in m_CaseList)
		{
			@case.Checked = SupplyQuantity(@case) != 0.0;
		}
		foreach (cPrimer primer in m_PrimerList)
		{
			primer.Checked = SupplyQuantity(primer) != 0.0;
		}
		foreach (cPowder powder in m_PowderList)
		{
			powder.Checked = SupplyQuantity(powder) != 0.0;
		}
		foreach (cSupply ammo in m_AmmoList)
		{
			ammo.Checked = SupplyQuantity(ammo) != 0.0;
		}
	}

	public void CleanBackups()
	{
		if (!Preferences.BackupOK)
		{
			return;
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(Preferences.BackupFolder);
		if (!directoryInfo.Exists)
		{
			return;
		}
		DateTime today = DateTime.Today;
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			if (!(Path.GetExtension(fileInfo.Name) != ".rwb"))
			{
				DateTime lastWriteTime = fileInfo.LastWriteTime;
				if ((today - lastWriteTime).Days > Preferences.BackupKeepDays)
				{
					fileInfo.Delete();
				}
			}
		}
	}

	public void Clear()
	{
		m_BatchList.Clear();
		m_LoadList.Clear();
		m_AmmoList.Clear();
		m_BulletList.Clear();
		m_PowderList.Clear();
		m_PrimerList.Clear();
		m_CaseList.Clear();
		m_FirearmList.Clear();
		m_CaliberList.Clear();
		m_ManufacturerList.Clear();
		m_GearList.Clear();
		m_ToolList.Clear();
	}

	public static int ComparePartNumbers(string strPart1, string strPart2)
	{
		if (strPart1 == null)
		{
			if (strPart2 == null)
			{
				return 0;
			}
			return -1;
		}
		if (strPart2 == null)
		{
			return 1;
		}
		if (strPart1.Length != strPart2.Length)
		{
			string text = "";
			if (strPart1.Length > strPart2.Length)
			{
				while (strPart1.Length > strPart2.Length + text.Length)
				{
					text += " ";
				}
				strPart2 = text + strPart2;
			}
			else
			{
				while (strPart2.Length > strPart1.Length + text.Length)
				{
					text += " ";
				}
				strPart1 = text + strPart1;
			}
		}
		return strPart1.ToUpper().CompareTo(strPart2.ToUpper());
	}

	public bool DeleteBatch(cBatch Batch)
	{
		if (Batch == null)
		{
			return false;
		}
		if (Batch.OCWBatchID != 0 && Batch.BatchID == Batch.OCWBatchID)
		{
			foreach (cBatch batch in m_BatchList)
			{
				if (batch.OCWBatchID != 0 && batch.OCWBatchID == Batch.BatchID && batch.CompareTo(Batch) != 0 && batch.OCWBatchID == Batch.BatchID)
				{
					MessageBox.Show("This is the starting batch for an OCW series.  You need to remove all of the OCW batches that refer to this one before it can be deleted.", "OCW Batch Deletion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return false;
				}
			}
		}
		m_BatchList.Remove(Batch);
		foreach (cLoad load in m_LoadList)
		{
			foreach (cCharge charge in load.ChargeList)
			{
				bool flag;
				do
				{
					flag = false;
					foreach (cChargeTest test in charge.TestList)
					{
						if (test.BatchID == Batch.BatchID)
						{
							charge.TestList.Remove(test);
							flag = true;
							break;
						}
					}
				}
				while (flag);
			}
		}
		return true;
	}

	public string DeleteBullet(cBullet Bullet, bool fCountOnly = false)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		if (fCountOnly)
		{
			foreach (cLoad load in m_LoadList)
			{
				if (load.Bullet.CompareTo(Bullet) == 0)
				{
					num++;
				}
			}
			if (num > 0)
			{
				text += string.Format("{0:N0} Load{1}\n", num, (num > 1) ? "s" : "");
			}
			foreach (cFirearm firearm in m_FirearmList)
			{
				foreach (cFirearmBullet firearmBullet in firearm.FirearmBulletList)
				{
					if (firearmBullet.Bullet.CompareTo(Bullet) == 0)
					{
						num2++;
					}
				}
			}
			if (num2 > 0)
			{
				text += string.Format("{0:N0} Firearm Bullet{1}\n", num2, (num2 > 1) ? "s" : "");
			}
			return text;
		}
		if (!fCountOnly)
		{
			m_BulletList.Remove(Bullet);
		}
		return text;
	}

	public string DeleteBulletCaliber(cBullet Bullet, cBulletCaliber BulletCaliber, bool fCountOnly = false)
	{
		string text = "";
		int num = 0;
		if (fCountOnly)
		{
			foreach (cLoad load in m_LoadList)
			{
				if (load.Bullet.CompareTo(Bullet) == 0 && load.Caliber.CompareTo(BulletCaliber.Caliber) == 0)
				{
					num++;
				}
			}
			if (num > 0)
			{
				text += string.Format("{0:N0} Load{1}\n", num, (num > 1) ? "s" : "");
			}
		}
		if (!fCountOnly)
		{
			Bullet.BulletCaliberList.Remove(BulletCaliber);
		}
		return text;
	}

	public string DeleteCaliber(cCaliber Caliber, bool fCountOnly = false)
	{
		string text = "";
		if (fCountOnly)
		{
			int num = 0;
			foreach (cFirearm firearm in m_FirearmList)
			{
				if (firearm.HasCaliber(Caliber))
				{
					num++;
				}
			}
			if (num > 0)
			{
				text += string.Format("{0:N0} Firearm{1}\n", num, (num > 1) ? "s" : "");
			}
			int num2 = 0;
			int num3 = 0;
			foreach (cBullet bullet in m_BulletList)
			{
				bool flag = false;
				foreach (cBulletCaliber bulletCaliber in bullet.BulletCaliberList)
				{
					if (bulletCaliber.Caliber.CompareTo(Caliber) == 0)
					{
						num3++;
						flag = true;
					}
				}
				if (flag)
				{
					num2++;
				}
			}
			if (num3 > 0)
			{
				text += string.Format("{0:N0} Cartridge Specific Data Record{1} for {2:N0} Bullet{3}\n", num3, (num3 > 1) ? "s" : "", num2, (num2 > 1) ? "s" : "");
			}
		}
		if (!fCountOnly)
		{
			m_CaliberList.Remove(Caliber);
		}
		return text;
	}

	public string DeleteCase(cCase Case, bool fCountOnly = false)
	{
		string text = "";
		int num = 0;
		if (fCountOnly)
		{
			foreach (cLoad load in m_LoadList)
			{
				if (load.Case.CompareTo(Case) == 0)
				{
					num++;
				}
			}
			if (num > 0)
			{
				text += string.Format("{0:N0} Load{1}\n", num, (num > 1) ? "s" : "");
			}
		}
		if (!fCountOnly)
		{
			m_CaseList.Remove(Case);
		}
		return text;
	}

	public void DeleteAmmo(cAmmo Ammo)
	{
		m_AmmoList.Remove(Ammo);
	}

	public string DeleteFirearm(cFirearm Firearm, bool fCountOnly = false)
	{
		string text = "";
		if (fCountOnly)
		{
			int num = 0;
			int num2 = 0;
			foreach (cBatch batch in m_BatchList)
			{
				if (batch.Firearm != null && batch.Firearm.CompareTo(Firearm) == 0)
				{
					num++;
				}
				if (batch.BatchTest != null && batch.BatchTest.Firearm != null && batch.BatchTest.Firearm.CompareTo(Firearm) == 0)
				{
					num2++;
				}
			}
			if (num > 0)
			{
				text += string.Format("{0:N0} Batcht{1}\n", num, (num > 1) ? "es" : "");
			}
			if (num2 > 0)
			{
				text += string.Format("{0:N0} Batch Test{1}\n", num2, (num2 > 1) ? "s" : "");
			}
		}
		if (!fCountOnly)
		{
			m_FirearmList.Remove(Firearm);
		}
		return text;
	}

	public void DeleteFirearmAccessory(cGear Gear)
	{
		if (Gear != null)
		{
			m_GearList.Remove(Gear);
		}
	}

	public string DeleteLoad(cLoad Load, bool fCountOnly = false)
	{
		string text = "";
		int num = 0;
		if (fCountOnly)
		{
			foreach (cBatch batch in m_BatchList)
			{
				if (batch.Load.CompareTo(Load) == 0)
				{
					num++;
				}
			}
			if (num > 0)
			{
				text += string.Format("{0:N0} Batch{1}\n", num, (num > 1) ? "es" : "");
			}
		}
		if (!fCountOnly)
		{
			m_LoadList.Remove(Load);
		}
		return text;
	}

	public string DeleteManufacturer(cManufacturer Manufacturer, bool fCountOnly = false)
	{
		string text = "";
		if (fCountOnly)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			foreach (cFirearm firearm in m_FirearmList)
			{
				if (firearm.Manufacturer.CompareTo(Manufacturer) == 0)
				{
					num5++;
				}
			}
			foreach (cGear gear in m_GearList)
			{
				if (gear.Manufacturer.CompareTo(Manufacturer) == 0)
				{
					num7++;
				}
			}
			foreach (cTool tool in m_ToolList)
			{
				if (tool.Manufacturer.CompareTo(Manufacturer) == 0)
				{
					num6++;
				}
			}
			foreach (cBullet bullet in m_BulletList)
			{
				if (bullet.Manufacturer.CompareTo(Manufacturer) == 0)
				{
					num++;
				}
			}
			foreach (cCase @case in m_CaseList)
			{
				if (@case.Manufacturer.CompareTo(Manufacturer) == 0)
				{
					num2++;
				}
			}
			foreach (cPowder powder in m_PowderList)
			{
				if (powder.Manufacturer.CompareTo(Manufacturer) == 0)
				{
					num3++;
				}
			}
			foreach (cPrimer primer in m_PrimerList)
			{
				if (primer.Manufacturer.CompareTo(Manufacturer) == 0)
				{
					num4++;
				}
			}
			if (num5 > 0)
			{
				text += string.Format("{0:G0} Firearm{1}\n", num5, (num5 > 1) ? "s" : "");
			}
			if (num7 > 0)
			{
				text += string.Format("{0:G0} Firearm Accessor{1}\n", num7, (num7 > 1) ? "ies" : "y");
			}
			if (num6 > 0)
			{
				text += string.Format("{0:G0} Tool{1}\n", num6, (num6 > 1) ? "s" : "");
			}
			if (num > 0)
			{
				text += string.Format("{0:G0} Bullet{1}\n", num, (num > 1) ? "s" : "");
			}
			if (num2 > 0)
			{
				text += string.Format("{0:G0} Case{1}\n", num2, (num2 > 1) ? "s" : "");
			}
			if (num3 > 0)
			{
				text += string.Format("{0:G0} Powder{1}\n", num3, (num3 > 1) ? "s" : "");
			}
			if (num4 > 0)
			{
				text += string.Format("{0:G0} Primer{1}\n", num4, (num4 > 1) ? "s" : "");
			}
			return text;
		}
		if (!fCountOnly)
		{
			m_ManufacturerList.Remove(Manufacturer);
		}
		return text;
	}

	public string DeletePowder(cPowder Powder, bool fCountOnly = false)
	{
		string text = "";
		if (fCountOnly)
		{
			int num = 0;
			foreach (cLoad load in m_LoadList)
			{
				if (load.Powder.CompareTo(Powder) == 0)
				{
					num++;
				}
			}
			if (num > 0)
			{
				text += string.Format("{0:N0} Load{1}\n", num, (num > 1) ? "s" : "");
			}
		}
		if (!fCountOnly)
		{
			m_PowderList.Remove(Powder);
		}
		return text;
	}

	public string DeletePrimer(cPrimer Primer, bool fCountOnly = false)
	{
		string text = "";
		if (fCountOnly)
		{
			int num = 0;
			foreach (cLoad load in m_LoadList)
			{
				if (load.Primer.CompareTo(Primer) == 0)
				{
					num++;
				}
			}
			if (num > 0)
			{
				text += string.Format("{0:N0} Load{1}\n", num, (num > 1) ? "s" : "");
			}
		}
		if (!fCountOnly)
		{
			m_PrimerList.Remove(Primer);
		}
		return text;
	}

	public void DeleteTool(cTool Tool)
	{
		if (Tool != null)
		{
			m_ToolList.Remove(Tool);
		}
	}

	public void ExportRecoveryFile()
	{
		if (!m_fCanSave)
		{
			return;
		}
		cRWXMLDocument cRWXMLDocument2 = new cRWXMLDocument(this);
		try
		{
			cRWXMLDocument2.Export();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(Path.Combine(GetDataPath(), "RWDataRecovery.xml"), Encoding.ASCII);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlTextWriter.Indentation = 4;
			xmlTextWriter.IndentChar = '\t';
			cRWXMLDocument2.PreserveWhitespace = true;
			cRWXMLDocument2.Save(xmlTextWriter);
			xmlTextWriter.Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Unable to export XML recovery file (RWDataRecovery.xml)!\n\nDon't worry, your data is intact.  This is just a problem with saving an emergency recovery file, but it should be reported on the support forum." + $"\n\nSystem Error Message:\n\n{ex.Message}", "XML Export Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public int FirearmAccessoryCount(cFirearm Firearm = null)
	{
		int num = 0;
		foreach (cGear gear in m_GearList)
		{
			num += ((Firearm == null) ? 1 : ((gear.Parent != null && gear.Parent.CompareTo(Firearm) == 0) ? 1 : 0));
		}
		return num;
	}

	public cGearList FirearmAccessoryList(cFirearm Firearm = null, cGear.eGearTypes eType = cGear.eGearTypes.Firearm)
	{
		cGearList cGearList2 = new cGearList();
		foreach (cGear gear in m_GearList)
		{
			if ((Firearm == null || Firearm.CompareTo(gear.Parent) == 0) && (eType == cGear.eGearTypes.Firearm || gear.GearType == eType))
			{
				cGearList2.Add(gear);
			}
		}
		return cGearList2;
	}

	public cBatch GetBatchByID(int nBatchID)
	{
		cBatch result = null;
		foreach (cBatch batch in m_BatchList)
		{
			if (batch.BatchID == nBatchID)
			{
				result = batch;
				break;
			}
		}
		return result;
	}

	public cCaliber GetCaliberByName(string strName)
	{
		foreach (cCaliber caliber in m_CaliberList)
		{
			cCaliber.CurrentFirearmType = caliber.FirearmType;
			if (caliber.ToString() == strName)
			{
				return caliber;
			}
		}
		return null;
	}

	public string GetDataPath()
	{
		string text = cPreferences.GetApplicationDataPath();
		Directory.CreateDirectory(text);
		Preferences.DataFolder = text;
		Preferences.TempDataFolder = text;
		return text;
	}

	public double GetFirearmTotalCost(cFirearm Firearm)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		if (Firearm != null)
		{
			double purchasePrice = Firearm.PurchasePrice;
			num2 = Firearm.Tax;
			num3 = Firearm.Shipping;
			num5 = Firearm.TransferFees;
			num6 = Firearm.OtherFees;
			num = purchasePrice + num5 + num6;
			foreach (cGear gear in m_GearList)
			{
				if (gear.Parent != null && gear.Parent.CompareTo(Firearm) == 0)
				{
					num4 += gear.PurchasePrice;
					num2 += gear.Tax;
					num3 += gear.Shipping;
				}
			}
			num += num4;
		}
		return num + num2 + num3 + num5 + num6;
	}

	public cManufacturer GetManufacturerByName(string strName)
	{
		foreach (cManufacturer manufacturer in m_ManufacturerList)
		{
			if (manufacturer.ToString() == strName)
			{
				return manufacturer;
			}
		}
		return null;
	}

	public string GetSAAMIPath()
	{
		return Path.Combine(GetDataPath(), "SAAMI");
	}

	public cSupplyList GetSupplyList()
	{
		cSupplyList cSupplyList2 = new cSupplyList();
		foreach (cBullet bullet in m_BulletList)
		{
			if ((cPreferences.StaticPreferences.SupplyPrintAll || (cPreferences.StaticPreferences.SupplyPrintChecked && bullet.Checked)) && (!cPreferences.StaticPreferences.SupplyPrintNonZero || SupplyQuantity(bullet) > 0.0) && (!cPreferences.StaticPreferences.SupplyPrintBelowStock || SupplyQuantity(bullet) < bullet.MinimumStockLevel) && !cSupplyList2.Contains(bullet))
			{
				cSupplyList2.AddSupply(bullet);
			}
		}
		foreach (cCase @case in m_CaseList)
		{
			if ((cPreferences.StaticPreferences.SupplyPrintAll || (cPreferences.StaticPreferences.SupplyPrintChecked && @case.Checked)) && (!cPreferences.StaticPreferences.SupplyPrintNonZero || SupplyQuantity(@case) > 0.0) && (!cPreferences.StaticPreferences.SupplyPrintBelowStock || SupplyQuantity(@case) < @case.MinimumStockLevel) && !cSupplyList2.Contains(@case))
			{
				cSupplyList2.AddSupply(@case);
			}
		}
		foreach (cPowder powder in m_PowderList)
		{
			if ((cPreferences.StaticPreferences.SupplyPrintAll || (cPreferences.StaticPreferences.SupplyPrintChecked && powder.Checked)) && (!cPreferences.StaticPreferences.SupplyPrintNonZero || SupplyQuantity(powder) > 0.0) && (!cPreferences.StaticPreferences.SupplyPrintBelowStock || SupplyQuantity(powder) < powder.MinimumStockLevel) && !cSupplyList2.Contains(powder))
			{
				cSupplyList2.AddSupply(powder);
			}
		}
		foreach (cPrimer primer in m_PrimerList)
		{
			if ((cPreferences.StaticPreferences.SupplyPrintAll || (cPreferences.StaticPreferences.SupplyPrintChecked && primer.Checked)) && (!cPreferences.StaticPreferences.SupplyPrintNonZero || SupplyQuantity(primer) > 0.0) && (!cPreferences.StaticPreferences.SupplyPrintBelowStock || SupplyQuantity(primer) < primer.MinimumStockLevel) && !cSupplyList2.Contains(primer))
			{
				cSupplyList2.AddSupply(primer);
			}
		}
		cSupplyList2.Sort();
		return cSupplyList2;
	}

	public List<string> GetTransactionSourceList(cTransaction.eTransactionType eTransactionType)
	{
		List<string> list = new List<string>();
		foreach (cAmmo ammo in m_AmmoList)
		{
			foreach (cTransaction transaction in ammo.TransactionList)
			{
				if (transaction.BatchID == 0 && transaction.TransactionType == eTransactionType && !string.IsNullOrEmpty(transaction.Source.Trim()) && list.IndexOf(transaction.Source.Trim()) < 0)
				{
					list.Add(transaction.Source.Trim());
				}
			}
		}
		foreach (cBullet bullet in m_BulletList)
		{
			foreach (cTransaction transaction2 in bullet.TransactionList)
			{
				if (transaction2.BatchID == 0 && transaction2.TransactionType == eTransactionType && !string.IsNullOrEmpty(transaction2.Source.Trim()) && list.IndexOf(transaction2.Source.Trim()) < 0)
				{
					list.Add(transaction2.Source.Trim());
				}
			}
		}
		foreach (cCase @case in m_CaseList)
		{
			foreach (cTransaction transaction3 in @case.TransactionList)
			{
				if (transaction3.BatchID == 0 && transaction3.TransactionType == eTransactionType && !string.IsNullOrEmpty(transaction3.Source.Trim()) && list.IndexOf(transaction3.Source.Trim()) < 0)
				{
					list.Add(transaction3.Source.Trim());
				}
			}
		}
		foreach (cPowder powder in m_PowderList)
		{
			foreach (cTransaction transaction4 in powder.TransactionList)
			{
				if (transaction4.BatchID == 0 && transaction4.TransactionType == eTransactionType && !string.IsNullOrEmpty(transaction4.Source.Trim()) && list.IndexOf(transaction4.Source.Trim()) < 0)
				{
					list.Add(transaction4.Source.Trim());
				}
			}
		}
		foreach (cPrimer primer in m_PrimerList)
		{
			foreach (cTransaction transaction5 in primer.TransactionList)
			{
				if (transaction5.BatchID == 0 && transaction5.TransactionType == eTransactionType && !string.IsNullOrEmpty(transaction5.Source.Trim()) && list.IndexOf(transaction5.Source.Trim()) < 0)
				{
					list.Add(transaction5.Source.Trim());
				}
			}
		}
		list.Sort();
		return list;
	}

	public string GetLastTransactionSource(cTransaction.eTransactionType eTransactionType)
	{
		return eTransactionType switch
		{
			cTransaction.eTransactionType.AddStock => cPreferences.StaticPreferences.LastAddStockReason, 
			cTransaction.eTransactionType.Fired => cPreferences.StaticPreferences.LastFiredLocation, 
			cTransaction.eTransactionType.Purchase => cPreferences.StaticPreferences.LastPurchaseSource, 
			cTransaction.eTransactionType.ReduceStock => cPreferences.StaticPreferences.LastReduceStockReason, 
			_ => "", 
		};
	}

	public bool Load(string strBackupFilePath = null, bool fRestore = false)
	{
		if (!LoadDataFile(strBackupFilePath, fRestore))
		{
			return false;
		}
		cPreferences.StaticPreferences.BallisticsData.MuzzleHeight = 60;
		if (cPreferences.StaticPreferences.TargetAimPointColor.A == 0)
		{
			cPreferences.StaticPreferences.TargetAimPointColor = cTarget.DefaultAimPointColor;
		}
		if (cPreferences.StaticPreferences.TargetOffsetColor.A == 0)
		{
			cPreferences.StaticPreferences.TargetOffsetColor = cTarget.DefaultOffsetColor;
		}
		if (cPreferences.StaticPreferences.TargetShotColor.A == 0)
		{
			cPreferences.StaticPreferences.TargetShotColor = cTarget.DefaultShotColor;
		}
		if (cPreferences.StaticPreferences.TargetShotForecolor.A == 0)
		{
			cPreferences.StaticPreferences.TargetShotForecolor = cTarget.DefaultShotForecolor;
		}
		if (cPreferences.StaticPreferences.TargetReticleColor.A == 0)
		{
			cPreferences.StaticPreferences.TargetReticleColor = cTarget.DefaultReticleColor;
		}
		if (cPreferences.StaticPreferences.TargetScaleForecolor.A == 0)
		{
			cPreferences.StaticPreferences.TargetScaleForecolor = cTarget.DefaultScaleForecolor;
		}
		if (cPreferences.StaticPreferences.TargetScaleBackcolor.A == 0)
		{
			cPreferences.StaticPreferences.TargetScaleBackcolor = cTarget.DefaultScaleBackcolor;
		}
		if (cPreferences.StaticPreferences.TargetExtremesColor.A == 0)
		{
			cPreferences.StaticPreferences.TargetExtremesColor = cTarget.DefaultExtremesColor;
		}
		if (cPreferences.StaticPreferences.TargetGroupBoxColor.A == 0)
		{
			cPreferences.StaticPreferences.TargetGroupBoxColor = cTarget.DefaultGroupBoxColor;
		}
		if (!cPreferences.StaticPreferences.TargetShowBoxesSet)
		{
			cPreferences.StaticPreferences.TargetShowAimPoint = true;
			cPreferences.StaticPreferences.TargetShowExtremes = false;
			cPreferences.StaticPreferences.TargetShowGroupBox = false;
			cPreferences.StaticPreferences.TargetShowOffset = true;
			cPreferences.StaticPreferences.TargetShowScale = true;
			cPreferences.StaticPreferences.TargetShowShotNum = false;
			cPreferences.StaticPreferences.TargetShowBoxesSet = true;
		}
		m_BatchManufacturer = new cManufacturer();
		m_BatchManufacturer.Name = "Batch Editor";
		m_BatchManufacturer.Ammo = true;
		bool flag = false;
		foreach (cManufacturer manufacturer in m_ManufacturerList)
		{
			if (manufacturer.CompareTo(m_BatchManufacturer) == 0)
			{
				m_BatchManufacturer = manufacturer;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_ManufacturerList.Add(m_BatchManufacturer);
		}
		foreach (cLoad load in m_LoadList)
		{
			foreach (cCharge charge in load.ChargeList)
			{
				charge.SetTestData();
			}
		}
		foreach (cAmmo ammo in m_AmmoList)
		{
			if (ammo.BatchID == 0 && ammo.PartNumber.IndexOf("Batch ") < 0)
			{
				continue;
			}
			foreach (cTransaction transaction in ammo.TransactionList)
			{
				if (transaction.Date.Year == 2010 && transaction.Date.Month == 1 && transaction.Date.Day == 1)
				{
					transaction.TransactionType = cTransaction.eTransactionType.SetStockLevel;
				}
				else if (transaction.TransactionType == cTransaction.eTransactionType.Purchase)
				{
					transaction.TransactionType = cTransaction.eTransactionType.Fired;
				}
			}
		}
		foreach (cBullet bullet in m_BulletList)
		{
			foreach (cTransaction transaction2 in bullet.TransactionList)
			{
				if (transaction2.BatchID != 0)
				{
					cBatch batchByID = GetBatchByID(transaction2.BatchID);
					if (batchByID != null)
					{
						batchByID.TrackInventory = true;
					}
				}
			}
		}
		foreach (cCase @case in m_CaseList)
		{
			foreach (cTransaction transaction3 in @case.TransactionList)
			{
				if (transaction3.BatchID != 0)
				{
					cBatch batchByID2 = GetBatchByID(transaction3.BatchID);
					if (batchByID2 != null)
					{
						batchByID2.TrackInventory = true;
					}
				}
			}
		}
		foreach (cPowder powder in m_PowderList)
		{
			foreach (cTransaction transaction4 in powder.TransactionList)
			{
				if (transaction4.BatchID != 0)
				{
					cBatch batchByID3 = GetBatchByID(transaction4.BatchID);
					if (batchByID3 != null)
					{
						batchByID3.TrackInventory = true;
					}
				}
			}
		}
		foreach (cPrimer primer in m_PrimerList)
		{
			foreach (cTransaction transaction5 in primer.TransactionList)
			{
				if (transaction5.BatchID != 0)
				{
					cBatch batchByID4 = GetBatchByID(transaction5.BatchID);
					if (batchByID4 != null)
					{
						batchByID4.TrackInventory = true;
					}
				}
			}
		}
		foreach (cSupply ammo2 in m_AmmoList)
		{
			foreach (cTransaction transaction6 in ammo2.TransactionList)
			{
				if (transaction6.BatchID != 0)
				{
					cBatch batchByID5 = GetBatchByID(transaction6.BatchID);
					if (batchByID5 != null)
					{
						batchByID5.TrackInventory = true;
					}
				}
			}
		}
		SortDataLists();
		SynchDataLists();
		RecalculateInventory();
		if (fRestore)
		{
			cSyncState.NoteRestored(Path.Combine(GetDataPath(), "ReloadersWorkShop.rwd"));
			MessageBox.Show("Backup restored successfully!", "Backup Restoration Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		return true;
	}

	public bool LoadDataFile(string strPath = null, bool fRestore = false)
	{
		bool flag = true;
		m_fCanSave = false;
		Stream stream = null;
		string text = "";
		string text2 = "";
		string dataPath = GetDataPath();
		m_ManufacturerList = new cManufacturerList();
		m_CaliberList = new cCaliberList();
		m_FirearmList = new cFirearmList();
		m_BulletList = new cBulletList();
		m_CaseList = new cCaseList();
		m_PowderList = new cPowderList();
		m_PrimerList = new cPrimerList();
		m_LoadList = new cLoadList();
		m_BatchList = new cBatchList();
		m_AmmoList = new cAmmoList();
		m_GearList = new cGearList();
		m_ToolList = new cToolList();
		if (fRestore)
		{
			if (string.IsNullOrEmpty(strPath))
			{
				MessageBox.Show("Error while restoring backup!!  Invalid backup path specified.", "Restore Backup Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			text = strPath;
			if (Path.GetExtension(text) != "rwb")
			{
				Path.ChangeExtension(text, "rwb");
			}
		}
		else
		{
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "ReloadersWorkShop.rwd";
			}
			text = Path.Combine(dataPath, text2);
		}
		try
		{
			stream = File.Open(text, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
			if (stream != null)
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				bool flag2 = false;
				try
				{
					m_ManufacturerList = (cManufacturerList)binaryFormatter.Deserialize(stream);
					m_CaliberList = (cCaliberList)binaryFormatter.Deserialize(stream);
					m_FirearmList = (cFirearmList)binaryFormatter.Deserialize(stream);
					m_BulletList = (cBulletList)binaryFormatter.Deserialize(stream);
					m_CaseList = (cCaseList)binaryFormatter.Deserialize(stream);
					m_PowderList = (cPowderList)binaryFormatter.Deserialize(stream);
					m_PrimerList = (cPrimerList)binaryFormatter.Deserialize(stream);
					m_LoadList = (cLoadList)binaryFormatter.Deserialize(stream);
					m_BatchList = (cBatchList)binaryFormatter.Deserialize(stream);
					m_AmmoList = (cAmmoList)binaryFormatter.Deserialize(stream);
					cPreferences.StaticPreferences.Deserialize(binaryFormatter, stream);
					flag2 = true;
					m_GearList = (cGearList)binaryFormatter.Deserialize(stream);
					m_ToolList = (cToolList)binaryFormatter.Deserialize(stream);
				}
				catch
				{
					if (fRestore)
					{
						MessageBox.Show("Error while restoring backup!!", "Restore Backup Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						flag = false;
					}
					else if (flag2)
					{
						if (m_GearList == null)
						{
							m_GearList = new cGearList();
						}
						if (m_ToolList == null)
						{
							m_ToolList = new cToolList();
						}
					}
					else if (File.Exists(Path.Combine(GetDataPath(), "RWDataRecovery.xml")))
					{
						if (stream != null)
						{
							stream.Close();
							stream = null;
						}
						MessageBox.Show(string.Concat($"An error was encountered while reading the {Application.ProductName} data file!  This can be caused by a recent update with an incompatible data format." + string.Format("\n\nFortunately, a data recovery file exists for just such an occurence.\n\nThis recovery file will now be used to restore your data.", Application.ProductName), "\n\nClick OK to continue..."), "Data File Load Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
						try
						{
							cRWXMLDocument recoveryDocument = new cRWXMLDocument(this);
							recoveryDocument.Load(Path.Combine(GetDataPath(), "RWDataRecovery.xml"));
							recoveryDocument.PreflightTransactions(fCountOnly: false, importTransactions: true, LegacyApplyTaxPrompt: null);
							Clear();
							if (!recoveryDocument.Import())
							{
								flag = false;
								MessageBox.Show("The recovery file was not imported. The existing database and recovery file have been left unchanged.", "Recovery Not Applied", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show("Error importing XML Recovery file...\n\nSystem Message:\n\n" + ex.Message, "File Import Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							flag = false;
						}
					}
					else
					{
						string text3 = $"An error was encountered while reading the file {Path.GetFileName(text)}.  This can be caused by a corrupted data file or by attempting to load an older data file from an earlier release of {Application.ProductName}.  Some or all of your data may not have loaded properly.";
						if (fRestore)
						{
							text3 += "\n\nDo you wish to continue?";
						}
						DialogResult dialogResult = MessageBox.Show(text3, "Data File Load Error", fRestore ? MessageBoxButtons.YesNo : MessageBoxButtons.OK, MessageBoxIcon.Exclamation, fRestore ? MessageBoxDefaultButton.Button2 : MessageBoxDefaultButton.Button1);
						if (fRestore && dialogResult == DialogResult.No)
						{
							flag = false;
						}
						else if (!fRestore)
						{
							flag = false;
						}
					}
				}
			}
		}
		catch
		{
			if (fRestore)
			{
				MessageBox.Show($"Error while restoring backup!!  {Path.GetFileName(text)} could not be opened.", "Restore Backup Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				flag = false;
			}
			else if (File.Exists(text))
			{
				MessageBox.Show($"The data file {Path.GetFileName(text)} could not be opened. It will not be overwritten.", "Data File Load Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				flag = false;
			}
		}
		finally
		{
			stream?.Close();
		}
		if (flag)
		{
			if (m_ManufacturerList == null)
			{
				m_ManufacturerList = new cManufacturerList();
			}
			if (m_CaliberList == null)
			{
				m_CaliberList = new cCaliberList();
			}
			if (m_FirearmList == null)
			{
				m_FirearmList = new cFirearmList();
			}
			else
			{
				m_FirearmList.Validate();
			}
			if (m_BulletList == null)
			{
				m_BulletList = new cBulletList();
			}
			if (m_CaseList == null)
			{
				m_CaseList = new cCaseList();
			}
			if (m_PowderList == null)
			{
				m_PowderList = new cPowderList();
			}
			if (m_PrimerList == null)
			{
				m_PrimerList = new cPrimerList();
			}
			if (m_LoadList == null)
			{
				m_LoadList = new cLoadList();
			}
			if (m_BatchList == null)
			{
				m_BatchList = new cBatchList();
			}
			if (m_AmmoList == null)
			{
				m_AmmoList = new cAmmoList();
			}
			if (m_GearList == null)
			{
				m_GearList = new cGearList();
			}
			if (m_ToolList == null)
			{
				m_ToolList = new cToolList();
			}
			if (!cPreferences.StaticPreferences.AmmoFactoryFilter && !cPreferences.StaticPreferences.AmmoFactoryReloadFilter && !cPreferences.StaticPreferences.AmmoMyReloadFilter)
			{
				cPreferences.StaticPreferences.AmmoFactoryFilter = true;
				cPreferences.StaticPreferences.AmmoFactoryReloadFilter = true;
				cPreferences.StaticPreferences.AmmoMyReloadFilter = true;
			}
			if (!cPreferences.StaticPreferences.FirearmAccessoryBipodFilter && !cPreferences.StaticPreferences.FirearmAccessoryFurnitureFilter && !cPreferences.StaticPreferences.FirearmAccessoryLaserFilter && !cPreferences.StaticPreferences.FirearmAccessoryLightFilter && !cPreferences.StaticPreferences.FirearmAccessoryMagnifierFilter && !cPreferences.StaticPreferences.FirearmAccessoryOtherFilter && !cPreferences.StaticPreferences.FirearmAccessoryPartsFilter && !cPreferences.StaticPreferences.FirearmAccessoryRedDotFilter && !cPreferences.StaticPreferences.FirearmAccessoryScopeFilter && !cPreferences.StaticPreferences.FirearmAccessoryTriggerFilter && !cPreferences.StaticPreferences.FirearmAccessoryMagazineFilter && !cPreferences.StaticPreferences.FirearmAccessorySuppressorFilter)
			{
				cPreferences.StaticPreferences.FirearmAccessoryBipodFilter = true;
				cPreferences.StaticPreferences.FirearmAccessoryFurnitureFilter = true;
				cPreferences.StaticPreferences.FirearmAccessoryLaserFilter = true;
				cPreferences.StaticPreferences.FirearmAccessoryLightFilter = true;
				cPreferences.StaticPreferences.FirearmAccessoryMagnifierFilter = true;
				cPreferences.StaticPreferences.FirearmAccessoryOtherFilter = true;
				cPreferences.StaticPreferences.FirearmAccessoryPartsFilter = true;
				cPreferences.StaticPreferences.FirearmAccessoryRedDotFilter = true;
				cPreferences.StaticPreferences.FirearmAccessoryScopeFilter = true;
				cPreferences.StaticPreferences.FirearmAccessoryTriggerFilter = true;
				cPreferences.StaticPreferences.FirearmAccessoryMagazineFilter = true;
				cPreferences.StaticPreferences.FirearmAccessorySuppressorFilter = true;
			}
			if (cPreferences.StaticPreferences.ReloadKeepDays == 0)
			{
				cPreferences.StaticPreferences.ReloadKeepDays = 30;
			}
			if (cPreferences.StaticPreferences.BackupKeepDays == 0)
			{
				cPreferences.StaticPreferences.BackupKeepDays = 30;
			}
			SetNextBatchID();
		}
		m_fCanSave = flag;
		return flag;
	}

	public static void MetricLabel(Label Label, eDataType eLabelType)
	{
		Label.Text = MetricString(eLabelType);
	}

	public string MetricLongString(eDataType LabelType)
	{
		switch (LabelType)
		{
		case eDataType.Altitude:
			if (!cPreferences.StaticPreferences.MetricAltitudes)
			{
				return "Feet";
			}
			return "Meters";
		case eDataType.BulletWeight:
			if (!cPreferences.StaticPreferences.MetricBulletWeights)
			{
				return "Grains";
			}
			return "Grams";
		case eDataType.CanWeight:
			if (!cPreferences.StaticPreferences.MetricCanWeights)
			{
				return "Pounds";
			}
			return "Kilos";
		case eDataType.Dimension:
			if (!cPreferences.StaticPreferences.MetricDimensions)
			{
				return "Inches";
			}
			return "Millimeters";
		case eDataType.Firearm:
			if (!cPreferences.StaticPreferences.MetricFirearms)
			{
				return "Inches";
			}
			return "Centimeters";
		case eDataType.GroupSize:
			if (!cPreferences.StaticPreferences.MetricGroups)
			{
				return "Inches";
			}
			return "Centimeters";
		case eDataType.PowderWeight:
			if (!cPreferences.StaticPreferences.MetricPowderWeights)
			{
				return "Grains";
			}
			return "Grams";
		case eDataType.Pressure:
			if (!cPreferences.StaticPreferences.MetricAltitudes)
			{
				return "Millibars";
			}
			return "Inches of Mercury";
		case eDataType.Range:
			if (!cPreferences.StaticPreferences.MetricRanges)
			{
				return "Yards";
			}
			return "Meters";
		case eDataType.ShotWeight:
			if (!cPreferences.StaticPreferences.MetricShotWeights)
			{
				return "Grains";
			}
			return "Grams";
		case eDataType.Speed:
			if (!cPreferences.StaticPreferences.MetricVelocities)
			{
				return "Mile per Hour";
			}
			return "Kilometers per Hour";
		case eDataType.Temperature:
			if (!cPreferences.StaticPreferences.MetricTemperatures)
			{
				return "Fahrenheit";
			}
			return "Celsius";
		case eDataType.Velocity:
			if (!cPreferences.StaticPreferences.MetricVelocities)
			{
				return "Feet per Second (fps)";
			}
			return "Meter per Second (m/s)";
		default:
			return "";
		}
	}

	public static string MetricString(eDataType LabelType)
	{
		switch (LabelType)
		{
		case eDataType.Altitude:
			if (!cPreferences.StaticPreferences.MetricAltitudes)
			{
				return "ft";
			}
			return "m";
		case eDataType.BulletWeight:
			if (!cPreferences.StaticPreferences.MetricBulletWeights)
			{
				return "gr";
			}
			return "g";
		case eDataType.CanWeight:
			if (!cPreferences.StaticPreferences.MetricCanWeights)
			{
				return "lb";
			}
			return "kilo";
		case eDataType.Dimension:
			if (!cPreferences.StaticPreferences.MetricDimensions)
			{
				return "in.";
			}
			return "mm";
		case eDataType.Firearm:
			if (!cPreferences.StaticPreferences.MetricFirearms)
			{
				return "in.";
			}
			return "cm";
		case eDataType.GroupSize:
			if (!cPreferences.StaticPreferences.MetricGroups)
			{
				return "in.";
			}
			return "cm";
		case eDataType.PowderWeight:
			if (!cPreferences.StaticPreferences.MetricPowderWeights)
			{
				return "gr";
			}
			return "g";
		case eDataType.Pressure:
			if (!cPreferences.StaticPreferences.MetricPressures)
			{
				return "in Hg";
			}
			return "mb";
		case eDataType.Range:
			if (!cPreferences.StaticPreferences.MetricRanges)
			{
				return "yds";
			}
			return "m";
		case eDataType.ShotWeight:
			if (!cPreferences.StaticPreferences.MetricShotWeights)
			{
				return "oz";
			}
			return "g";
		case eDataType.Speed:
			if (!cPreferences.StaticPreferences.MetricVelocities)
			{
				return "mph";
			}
			return "kph";
		case eDataType.Temperature:
			if (!cPreferences.StaticPreferences.MetricTemperatures)
			{
				return "F";
			}
			return "C";
		case eDataType.Velocity:
			if (!cPreferences.StaticPreferences.MetricVelocities)
			{
				return "fps";
			}
			return "m/s";
		default:
			return "";
		}
	}

	public static double MetricToStandard(double dValue, eDataType LabelType)
	{
		switch (LabelType)
		{
		case eDataType.Altitude:
			dValue = (cPreferences.StaticPreferences.MetricAltitudes ? cConversions.MetersToFeet(dValue) : dValue);
			break;
		case eDataType.BulletWeight:
			dValue = (cPreferences.StaticPreferences.MetricBulletWeights ? cConversions.GramsToGrains(dValue) : dValue);
			break;
		case eDataType.CanWeight:
			dValue = (cPreferences.StaticPreferences.MetricCanWeights ? cConversions.KilosToPounds(dValue) : dValue);
			break;
		case eDataType.Dimension:
			dValue = (cPreferences.StaticPreferences.MetricDimensions ? cConversions.MillimetersToInches(dValue) : dValue);
			break;
		case eDataType.Firearm:
			dValue = (cPreferences.StaticPreferences.MetricFirearms ? cConversions.CentimetersToInches(dValue) : dValue);
			break;
		case eDataType.GroupSize:
			dValue = (cPreferences.StaticPreferences.MetricGroups ? cConversions.CentimetersToInches(dValue) : dValue);
			break;
		case eDataType.PowderWeight:
			dValue = (cPreferences.StaticPreferences.MetricPowderWeights ? cConversions.GramsToGrains(dValue) : dValue);
			break;
		case eDataType.Pressure:
			dValue = (cPreferences.StaticPreferences.MetricPressures ? cConversions.MillibarsToInHg(dValue) : dValue);
			break;
		case eDataType.Range:
			dValue = (cPreferences.StaticPreferences.MetricRanges ? cConversions.MetersToYards(dValue) : dValue);
			break;
		case eDataType.ShotWeight:
			dValue = (cPreferences.StaticPreferences.MetricShotWeights ? cConversions.GramsToOunces(dValue) : dValue);
			break;
		case eDataType.Speed:
			dValue = (cPreferences.StaticPreferences.MetricVelocities ? cConversions.KPHToMPH(dValue) : dValue);
			break;
		case eDataType.Temperature:
			dValue = (cPreferences.StaticPreferences.MetricTemperatures ? cConversions.CelsiusToFahrenheit(dValue) : dValue);
			break;
		case eDataType.Velocity:
			dValue = (cPreferences.StaticPreferences.MetricVelocities ? cConversions.MSToFPS(dValue) : dValue);
			break;
		}
		return dValue;
	}

	public void RecalculateInventory()
	{
		m_BulletList.RecalulateInventory(this);
		m_PowderList.RecalulateInventory(this);
		m_PrimerList.RecalulateInventory(this);
		m_CaseList.RecalulateInventory(this);
		m_AmmoList.RecalulateInventory(this);
	}

	public void Reset(bool fSave = true)
	{
		m_BatchList.Clear();
		m_LoadList.Clear();
		m_FirearmList.Clear();
		m_AmmoList.Clear();
		foreach (cCaliber caliber in m_CaliberList)
		{
			caliber.Checked = false;
		}
		foreach (cBullet bullet in m_BulletList)
		{
			bullet.Checked = false;
			bullet.ResetAllInventoryData();
		}
		foreach (cCase @case in m_CaseList)
		{
			@case.Checked = false;
			@case.ResetAllInventoryData();
		}
		foreach (cPowder powder in m_PowderList)
		{
			powder.Checked = false;
			powder.ResetAllInventoryData();
		}
		foreach (cPrimer primer in m_PrimerList)
		{
			primer.Checked = false;
			primer.ResetAllInventoryData();
		}
		foreach (cManufacturer manufacturer in m_ManufacturerList)
		{
			manufacturer.WebSiteVisited = false;
		}
		cPreferences.Reset();
		if (fSave)
		{
			Save();
		}
	}

	public void ResetBatches()
	{
		m_BatchList.Clear();
		foreach (cLoad load in m_LoadList)
		{
			foreach (cCharge charge in load.ChargeList)
			{
				bool flag;
				do
				{
					flag = false;
					foreach (cChargeTest test in charge.TestList)
					{
						if (test.BatchTest || test.BatchID != 0)
						{
							charge.TestList.Remove(test);
							flag = true;
							break;
						}
					}
				}
				while (flag);
			}
		}
		cPreferences.StaticPreferences.NextBatchID = 1;
		Save();
	}

	public void ResetTransactions()
	{
		foreach (cBullet bullet in m_BulletList)
		{
			bullet.ResetInventoryData();
		}
		foreach (cCase @case in m_CaseList)
		{
			@case.ResetInventoryData();
		}
		foreach (cPowder powder in m_PowderList)
		{
			powder.ResetInventoryData();
		}
		foreach (cPrimer primer in m_PrimerList)
		{
			primer.ResetInventoryData();
		}
		foreach (cAmmo ammo in m_AmmoList)
		{
			ammo.ResetInventoryData();
		}
		Save();
	}

	public void Restore(string strFileName)
	{
		Load(strFileName, fRestore: true);
	}

	public bool Save(string strFilePath = null)
	{
		if (!m_fCanSave)
		{
			return false;
		}
		bool fDefaultDataFile = strFilePath == null;
		Stream stream = null;
		bool result = true;
		try
		{
			if (fDefaultDataFile)
			{
				strFilePath = Path.Combine(GetDataPath(), "ReloadersWorkShop.rwd");
			}
			string strTempPath = strFilePath + ".tmp";
			stream = new FileStream(strTempPath, FileMode.Create, FileAccess.Write, FileShare.None);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(stream, m_ManufacturerList);
			binaryFormatter.Serialize(stream, m_CaliberList);
			binaryFormatter.Serialize(stream, m_FirearmList);
			binaryFormatter.Serialize(stream, m_BulletList);
			binaryFormatter.Serialize(stream, m_CaseList);
			binaryFormatter.Serialize(stream, m_PowderList);
			binaryFormatter.Serialize(stream, m_PrimerList);
			binaryFormatter.Serialize(stream, m_LoadList);
			binaryFormatter.Serialize(stream, m_BatchList);
			binaryFormatter.Serialize(stream, m_AmmoList);
			cPreferences.StaticPreferences.Serialize(binaryFormatter, stream);
			binaryFormatter.Serialize(stream, m_GearList);
			binaryFormatter.Serialize(stream, m_ToolList);
			stream.Flush();
			((FileStream)stream).Flush(flushToDisk: true);
			stream.Close();
			stream = null;
			// The live file is only replaced after the complete temp file is written; the previous file is kept as .prev.
			if (File.Exists(strFilePath))
			{
				File.Replace(strTempPath, strFilePath, strFilePath + ".prev", ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(strTempPath, strFilePath);
			}
			if (fDefaultDataFile)
			{
				cSyncState.NoteSaved(strFilePath);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
			result = false;
		}
		finally
		{
			stream?.Close();
		}
		return result;
	}

	public static void SetInputParameters(cDoubleValueTextBox TextBox, eDataType eDataType, bool fPowder = false)
	{
		switch (eDataType)
		{
		case eDataType.Altitude:
			TextBox.NumDecimals = 0;
			TextBox.MaxLength = 5;
			break;
		case eDataType.BulletWeight:
			TextBox.NumDecimals = cPreferences.StaticPreferences.BulletWeightDecimals;
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricBulletWeights ? 3 : 4) + cPreferences.StaticPreferences.BulletWeightDecimals;
			break;
		case eDataType.CanWeight:
			if (cPreferences.StaticPreferences.TrackInventory)
			{
				TextBox.NumDecimals = 3;
			}
			else
			{
				TextBox.NumDecimals = cPreferences.StaticPreferences.CanWeightDecimals;
			}
			TextBox.MaxLength = TextBox.NumDecimals + 3;
			break;
		case eDataType.Cost:
			TextBox.NumDecimals = 2;
			TextBox.MaxLength = 7;
			break;
		case eDataType.Dimension:
			TextBox.NumDecimals = cPreferences.StaticPreferences.DimensionDecimals;
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricDimensions ? 4 : 2) + cPreferences.StaticPreferences.DimensionDecimals;
			break;
		case eDataType.Firearm:
			TextBox.NumDecimals = cPreferences.StaticPreferences.FirearmDecimals;
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricFirearms ? 5 : 4) + cPreferences.StaticPreferences.FirearmDecimals;
			break;
		case eDataType.GroupSize:
			TextBox.NumDecimals = cPreferences.StaticPreferences.GroupDecimals;
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricGroups ? 5 : 4) + cPreferences.StaticPreferences.GroupDecimals;
			break;
		case eDataType.PowderWeight:
			TextBox.NumDecimals = cPreferences.StaticPreferences.PowderWeightDecimals;
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricPowderWeights ? 3 : 4) + cPreferences.StaticPreferences.PowderWeightDecimals;
			break;
		case eDataType.Pressure:
			TextBox.NumDecimals = 2;
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricPressures ? 7 : 5);
			TextBox.MinValue = StandardToMetric(25.0, eDataType.Pressure);
			TextBox.MaxValue = StandardToMetric(33.0, eDataType.Pressure);
			break;
		case eDataType.Quantity:
			TextBox.NumDecimals = (fPowder ? cPreferences.StaticPreferences.CanWeightDecimals : 0);
			TextBox.MaxLength = (fPowder ? (3 + cPreferences.StaticPreferences.CanWeightDecimals) : 4);
			break;
		case eDataType.Range:
			TextBox.NumDecimals = 0;
			TextBox.MaxLength = 4;
			break;
		case eDataType.ShotWeight:
			TextBox.NumDecimals = cPreferences.StaticPreferences.ShotWeightDecimals;
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricShotWeights ? 4 : 3) + cPreferences.StaticPreferences.ShotWeightDecimals;
			break;
		case eDataType.Speed:
			TextBox.NumDecimals = 0;
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricVelocities ? 4 : 3);
			break;
		case eDataType.Temperature:
			TextBox.NumDecimals = 0;
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricTemperatures ? 2 : 3);
			TextBox.MinValue = 0.0;
			TextBox.MaxValue = StandardToMetric(150.0, eDataType.Temperature);
			break;
		case eDataType.Velocity:
			TextBox.NumDecimals = 0;
			TextBox.MaxLength = 4;
			break;
		}
	}

	public static void SetInputParameters(cIntegerValueTextBox TextBox, eDataType eDataType)
	{
		switch (eDataType)
		{
		case eDataType.Altitude:
			TextBox.MaxLength = 5;
			break;
		case eDataType.BulletWeight:
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricBulletWeights ? 2 : 3);
			break;
		case eDataType.CanWeight:
			TextBox.MaxLength = 3;
			break;
		case eDataType.Dimension:
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricDimensions ? 3 : 2);
			break;
		case eDataType.Firearm:
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricFirearms ? 4 : 3);
			break;
		case eDataType.GroupSize:
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricGroups ? 3 : 2);
			break;
		case eDataType.PowderWeight:
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricPowderWeights ? 1 : 2);
			break;
		case eDataType.Pressure:
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricPressures ? 4 : 2);
			break;
		case eDataType.Range:
			TextBox.MaxLength = 4;
			break;
		case eDataType.ShotWeight:
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricShotWeights ? 4 : 2);
			break;
		case eDataType.Speed:
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricVelocities ? 4 : 3);
			break;
		case eDataType.Temperature:
			TextBox.MaxLength = (cPreferences.StaticPreferences.MetricTemperatures ? 2 : 3);
			break;
		case eDataType.Velocity:
			TextBox.MaxLength = 4;
			break;
		}
	}

	public static void SetMetricLabel(Label Label, eDataType LabelType)
	{
		Label.Text = MetricString(LabelType);
	}

	public void SetNextBatchID()
	{
		int num = 0;
		foreach (cBatch batch in m_BatchList)
		{
			if (batch.BatchID > num)
			{
				num = batch.BatchID;
			}
		}
		cPreferences.StaticPreferences.NextBatchID = num + 1;
	}

	public void SortDataLists()
	{
		try
		{
			m_ManufacturerList.Sort(cManufacturer.Comparer);
		}
		catch
		{
		}
		try
		{
			m_CaliberList.Sort(cCaliber.Comparer);
		}
		catch
		{
		}
		try
		{
			m_FirearmList.Sort(cFirearm.Comparer);
		}
		catch
		{
		}
		try
		{
			m_BulletList.Sort(cBullet.Comparer);
		}
		catch
		{
		}
		try
		{
			m_CaseList.Sort(cCase.Comparer);
		}
		catch
		{
		}
		try
		{
			m_PowderList.Sort(cPowder.Comparer);
		}
		catch
		{
		}
		try
		{
			m_PrimerList.Sort(cPrimer.Comparer);
		}
		catch
		{
		}
		try
		{
			m_LoadList.Sort(cLoad.Comparer);
		}
		catch
		{
		}
		try
		{
			m_BatchList.Sort(cBatch.Comparer);
		}
		catch
		{
		}
		try
		{
			m_AmmoList.Sort(cSupply.Comparer);
		}
		catch
		{
		}
		try
		{
			m_GearList.Sort(cGear.Comparer);
		}
		catch
		{
		}
		try
		{
			m_ToolList.Sort(cTool.Comparer);
		}
		catch
		{
		}
	}

	public static double StandardToMetric(double dValue, eDataType LabelType)
	{
		switch (LabelType)
		{
		case eDataType.Altitude:
			dValue = (cPreferences.StaticPreferences.MetricAltitudes ? cConversions.FeetToMeters(dValue) : dValue);
			break;
		case eDataType.BulletWeight:
			dValue = (cPreferences.StaticPreferences.MetricBulletWeights ? cConversions.GrainsToGrams(dValue) : dValue);
			break;
		case eDataType.CanWeight:
			dValue = (cPreferences.StaticPreferences.MetricCanWeights ? cConversions.PoundsToKilos(dValue) : dValue);
			break;
		case eDataType.Dimension:
			dValue = (cPreferences.StaticPreferences.MetricDimensions ? cConversions.InchesToMillimeters(dValue) : dValue);
			break;
		case eDataType.Firearm:
			dValue = (cPreferences.StaticPreferences.MetricFirearms ? cConversions.InchesToCentimeters(dValue) : dValue);
			break;
		case eDataType.GroupSize:
			dValue = (cPreferences.StaticPreferences.MetricGroups ? cConversions.InchesToCentimeters(dValue) : dValue);
			break;
		case eDataType.PowderWeight:
			dValue = (cPreferences.StaticPreferences.MetricPowderWeights ? cConversions.GrainsToGrams(dValue) : dValue);
			break;
		case eDataType.Pressure:
			dValue = (cPreferences.StaticPreferences.MetricPressures ? cConversions.InHgToMillibars(dValue) : dValue);
			break;
		case eDataType.Range:
			dValue = (cPreferences.StaticPreferences.MetricRanges ? cConversions.YardsToMeters(dValue) : dValue);
			break;
		case eDataType.ShotWeight:
			dValue = (cPreferences.StaticPreferences.MetricShotWeights ? cConversions.OuncesToGrams(dValue) : dValue);
			break;
		case eDataType.Speed:
			dValue = (cPreferences.StaticPreferences.MetricVelocities ? cConversions.MPHToKPH(dValue) : dValue);
			break;
		case eDataType.Temperature:
			dValue = (cPreferences.StaticPreferences.MetricTemperatures ? cConversions.FahrenheitToCelsius(dValue) : dValue);
			break;
		case eDataType.Velocity:
			dValue = (cPreferences.StaticPreferences.MetricVelocities ? cConversions.FPSToMS(dValue) : dValue);
			break;
		}
		return dValue;
	}

	public double SupplyCost(cSupply Supply)
	{
		if (Supply == null)
		{
			return 0.0;
		}
		double num = SupplyQuantity(Supply);
		double num2 = SupplyCostEach(Supply);
		return num * num2;
	}

	public double SupplyCostEach(cSupply Supply)
	{
		if (Supply == null)
		{
			return 0.0;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		bool flag = false;
		if (Supply != null)
		{
			if (cPreferences.StaticPreferences.TrackInventory)
			{
				if (Supply.SupplyType == cSupply.eSupplyTypes.Bullets)
				{
					foreach (cBullet bullet in m_BulletList)
					{
						if (bullet.Manufacturer.CompareTo(Supply.Manufacturer) == 0 && bullet.PartNumber == (Supply as cBullet).PartNumber)
						{
							if (Preferences.UseLastPurchase)
							{
								num += bullet.LastPurchaseQty;
								num2 += bullet.LastPurchaseCost;
							}
							if (Preferences.AverageCosts)
							{
								num += bullet.TotalPurchaseQty;
								num2 += bullet.TotalPurchaseCost;
							}
						}
					}
				}
				else
				{
					if (Supply.SupplyType == cSupply.eSupplyTypes.Ammo && (Supply as cAmmo).BatchID != 0)
					{
						flag = true;
						foreach (cBatch batch in m_BatchList)
						{
							if (batch.BatchID == (Supply as cAmmo).BatchID)
							{
								num = batch.NumRounds;
								num3 = BatchCartridgeCost(batch);
								break;
							}
						}
					}
					if (!flag)
					{
						if (Preferences.UseLastPurchase)
						{
							num = Supply.LastPurchaseQty;
							num2 = Supply.LastPurchaseCost;
						}
						if (Preferences.AverageCosts)
						{
							num = Supply.TotalPurchaseQty;
							num2 = Supply.TotalPurchaseCost;
						}
					}
				}
			}
			else
			{
				num = Supply.Quantity;
				num2 = Supply.Cost;
			}
		}
		if (num3 == 0.0 && num > 0.0)
		{
			num3 = num2 / num;
		}
		return num3;
	}

	public double SupplyQuantity(cSupply Supply)
	{
		if (Supply == null)
		{
			return 0.0;
		}
		if (cPreferences.StaticPreferences.TrackInventory)
		{
			return Supply.QuantityOnHand;
		}
		return Supply.Quantity;
	}

	public void Synch(cBullet Bullet)
	{
		foreach (cFirearm firearm in m_FirearmList)
		{
			firearm.Synch(Bullet);
		}
		foreach (cLoad load in m_LoadList)
		{
			load.Synch(Bullet);
		}
		foreach (cTransaction transaction in Bullet.TransactionList)
		{
			transaction.Synch(Bullet);
		}
		if (cPreferences.StaticPreferences.BallisticsBullet != null && cPreferences.StaticPreferences.BallisticsBullet.CompareTo(Bullet) == 0)
		{
			cPreferences.StaticPreferences.BallisticsBullet = Bullet;
		}
		if (cPreferences.StaticPreferences.BatchEditorBullet != null && cPreferences.StaticPreferences.BatchEditorBullet.CompareTo(Bullet) == 0)
		{
			cPreferences.StaticPreferences.BatchEditorBullet = Bullet;
		}
		if (cPreferences.StaticPreferences.LastBatchBulletSelected != null && cPreferences.StaticPreferences.LastBatchBulletSelected.CompareTo(Bullet) == 0)
		{
			cPreferences.StaticPreferences.LastBatchBulletSelected = Bullet;
		}
		if (cPreferences.StaticPreferences.LastBatchLoadBulletSelected != null && cPreferences.StaticPreferences.LastBatchLoadBulletSelected.CompareTo(Bullet) == 0)
		{
			cPreferences.StaticPreferences.LastBatchLoadBulletSelected = Bullet;
		}
		if (cPreferences.StaticPreferences.LastBullet != null && cPreferences.StaticPreferences.LastBullet.CompareTo(Bullet) == 0)
		{
			cPreferences.StaticPreferences.LastBullet = Bullet;
		}
		if (cPreferences.StaticPreferences.LastBulletSelected != null && cPreferences.StaticPreferences.LastBulletSelected.CompareTo(Bullet) == 0)
		{
			cPreferences.StaticPreferences.LastBulletSelected = Bullet;
		}
		if (cPreferences.StaticPreferences.LastLoadDataBulletSelected != null && cPreferences.StaticPreferences.LastLoadDataBulletSelected.CompareTo(Bullet) == 0)
		{
			cPreferences.StaticPreferences.LastLoadDataBulletSelected = Bullet;
		}
	}

	public void Synch(cCaliber Caliber)
	{
		foreach (cFirearm firearm in m_FirearmList)
		{
			firearm.Synch(Caliber);
		}
		foreach (cBullet bullet in m_BulletList)
		{
			bullet.Synch(Caliber);
		}
		foreach (cCase @case in m_CaseList)
		{
			@case.Synch(Caliber);
		}
		foreach (cLoad load in m_LoadList)
		{
			load.Synch(Caliber);
		}
		foreach (cAmmo ammo in m_AmmoList)
		{
			ammo.Synch(Caliber);
		}
		if (cPreferences.StaticPreferences.BallisticsCaliber != null && cPreferences.StaticPreferences.BallisticsCaliber.CompareTo(Caliber) == 0)
		{
			cPreferences.StaticPreferences.BallisticsCaliber = Caliber;
		}
		if (cPreferences.StaticPreferences.BatchEditorCaliber != null && cPreferences.StaticPreferences.BatchEditorCaliber.CompareTo(Caliber) == 0)
		{
			cPreferences.StaticPreferences.BatchEditorCaliber = Caliber;
		}
		if (cPreferences.StaticPreferences.LastBatchCaliberSelected != null && cPreferences.StaticPreferences.LastBatchCaliberSelected.CompareTo(Caliber) == 0)
		{
			cPreferences.StaticPreferences.LastBatchCaliberSelected = Caliber;
		}
		if (cPreferences.StaticPreferences.LastBatchLoadCaliberSelected != null && cPreferences.StaticPreferences.LastBatchLoadCaliberSelected.CompareTo(Caliber) == 0)
		{
			cPreferences.StaticPreferences.LastBatchLoadCaliberSelected = Caliber;
		}
		if (cPreferences.StaticPreferences.LastBulletCaliber != null && cPreferences.StaticPreferences.LastBulletCaliber.CompareTo(Caliber) == 0)
		{
			cPreferences.StaticPreferences.LastBulletCaliber = Caliber;
		}
		if (cPreferences.StaticPreferences.LastCaliber != null && cPreferences.StaticPreferences.LastCaliber.CompareTo(Caliber) == 0)
		{
			cPreferences.StaticPreferences.LastCaliber = Caliber;
		}
		if (cPreferences.StaticPreferences.LastCaliberSelected != null && cPreferences.StaticPreferences.LastCaliberSelected.CompareTo(Caliber) == 0)
		{
			cPreferences.StaticPreferences.LastCaliberSelected = Caliber;
		}
		if (cPreferences.StaticPreferences.LastLoadDataCaliberSelected != null && cPreferences.StaticPreferences.LastLoadDataCaliberSelected.CompareTo(Caliber) == 0)
		{
			cPreferences.StaticPreferences.LastLoadDataCaliberSelected = Caliber;
		}
	}

	public void Synch(cCase Case)
	{
		foreach (cLoad load in m_LoadList)
		{
			load.Synch(Case);
		}
		foreach (cTransaction transaction in Case.TransactionList)
		{
			transaction.Synch(Case);
		}
		if (cPreferences.StaticPreferences.LastCase != null && cPreferences.StaticPreferences.LastCase.CompareTo(Case) == 0)
		{
			cPreferences.StaticPreferences.LastCase = Case;
		}
		if (cPreferences.StaticPreferences.LastCaseSelected != null && cPreferences.StaticPreferences.LastCaseSelected.CompareTo(Case) == 0)
		{
			cPreferences.StaticPreferences.LastCaseSelected = Case;
		}
	}

	public void Synch(cAmmo Ammo)
	{
		foreach (cAmmoTest test in Ammo.TestList)
		{
			test.Synch(Ammo);
		}
		foreach (cTransaction transaction in Ammo.TransactionList)
		{
			transaction.Synch(Ammo);
		}
	}

	public void Synch(cFirearm Firearm)
	{
		foreach (cLoad load in m_LoadList)
		{
			load.Synch(Firearm);
		}
		foreach (cAmmo ammo in m_AmmoList)
		{
			ammo.Synch(Firearm);
		}
		foreach (cGear gear in m_GearList)
		{
			gear.Synch(Firearm);
		}
		if (cPreferences.StaticPreferences.BallisticsFirearm != null && cPreferences.StaticPreferences.BallisticsFirearm.CompareTo(Firearm) == 0)
		{
			cPreferences.StaticPreferences.BallisticsFirearm = Firearm;
		}
		if (cPreferences.StaticPreferences.LastFirearm != null && cPreferences.StaticPreferences.LastFirearm.CompareTo(Firearm) == 0)
		{
			cPreferences.StaticPreferences.LastFirearm = Firearm;
		}
		if (cPreferences.StaticPreferences.LastFirearmSelected != null && cPreferences.StaticPreferences.LastFirearmSelected.CompareTo(Firearm) == 0)
		{
			cPreferences.StaticPreferences.LastFirearmSelected = Firearm;
		}
	}

	public void Synch(cGear Gear)
	{
		foreach (cGear gear in m_GearList)
		{
			gear.Synch(Gear);
		}
	}

	public void Synch(cLoad Load)
	{
		foreach (cBatch batch in m_BatchList)
		{
			batch.Synch(Load);
		}
		if (cPreferences.StaticPreferences.BallisticsLoad != null && cPreferences.StaticPreferences.BallisticsLoad.CompareTo(Load) == 0)
		{
			cPreferences.StaticPreferences.BallisticsLoad = Load;
		}
		if (cPreferences.StaticPreferences.LastBatchLoadSelected != null && cPreferences.StaticPreferences.LastBatchLoadSelected.CompareTo(Load) == 0)
		{
			cPreferences.StaticPreferences.LastBatchLoadSelected = Load;
		}
		if (cPreferences.StaticPreferences.LastCopyLoadSelected != null && cPreferences.StaticPreferences.LastCopyLoadSelected.CompareTo(Load) == 0)
		{
			cPreferences.StaticPreferences.LastCopyLoadSelected = Load;
		}
		if (cPreferences.StaticPreferences.LastLoad != null && cPreferences.StaticPreferences.LastLoad.CompareTo(Load) == 0)
		{
			cPreferences.StaticPreferences.LastLoad = Load;
		}
		if (cPreferences.StaticPreferences.LastLoadSelected != null && cPreferences.StaticPreferences.LastLoadSelected.CompareTo(Load) == 0)
		{
			cPreferences.StaticPreferences.LastLoadSelected = Load;
		}
	}

	public void Synch(cManufacturer Manufacturer)
	{
		foreach (cBullet bullet in m_BulletList)
		{
			bullet.Synch(Manufacturer);
		}
		foreach (cCase @case in m_CaseList)
		{
			@case.Synch(Manufacturer);
		}
		foreach (cAmmo ammo in m_AmmoList)
		{
			ammo.Synch(Manufacturer);
		}
		foreach (cFirearm firearm in m_FirearmList)
		{
			firearm.Synch(Manufacturer);
		}
		foreach (cPrimer primer in m_PrimerList)
		{
			primer.Synch(Manufacturer);
		}
		foreach (cPowder powder in m_PowderList)
		{
			powder.Synch(Manufacturer);
		}
		foreach (cGear gear in m_GearList)
		{
			gear.Synch(Manufacturer);
		}
		foreach (cTool tool in m_ToolList)
		{
			tool.Synch(Manufacturer);
		}
		if (cPreferences.StaticPreferences.LastManufacturerSelected != null && cPreferences.StaticPreferences.LastManufacturerSelected.CompareTo(Manufacturer) == 0)
		{
			cPreferences.StaticPreferences.LastManufacturerSelected = Manufacturer;
		}
	}

	public void Synch(cPowder Powder)
	{
		foreach (cLoad load in m_LoadList)
		{
			load.Synch(Powder);
		}
		foreach (cTransaction transaction in Powder.TransactionList)
		{
			transaction.Synch(Powder);
		}
		if (cPreferences.StaticPreferences.LastBatchLoadPowderSelected != null && cPreferences.StaticPreferences.LastBatchLoadPowderSelected.CompareTo(Powder) == 0)
		{
			cPreferences.StaticPreferences.LastBatchLoadPowderSelected = Powder;
		}
		if (cPreferences.StaticPreferences.LastBatchPowderSelected != null && cPreferences.StaticPreferences.LastBatchPowderSelected.CompareTo(Powder) == 0)
		{
			cPreferences.StaticPreferences.LastBatchPowderSelected = Powder;
		}
		if (cPreferences.StaticPreferences.LastLoadDataPowderSelected != null && cPreferences.StaticPreferences.LastLoadDataPowderSelected.CompareTo(Powder) == 0)
		{
			cPreferences.StaticPreferences.LastLoadDataPowderSelected = Powder;
		}
		if (cPreferences.StaticPreferences.LastPowder != null && cPreferences.StaticPreferences.LastPowder.CompareTo(Powder) == 0)
		{
			cPreferences.StaticPreferences.LastPowder = Powder;
		}
		if (cPreferences.StaticPreferences.LastPowderSelected != null && cPreferences.StaticPreferences.LastPowderSelected.CompareTo(Powder) == 0)
		{
			cPreferences.StaticPreferences.LastPowderSelected = Powder;
		}
	}

	public void Synch(cPrimer Primer)
	{
		foreach (cLoad load in m_LoadList)
		{
			load.Synch(Primer);
		}
		foreach (cTransaction transaction in Primer.TransactionList)
		{
			transaction.Synch(Primer);
		}
		if (cPreferences.StaticPreferences.LastPrimer != null && cPreferences.StaticPreferences.LastPrimer.CompareTo(Primer) == 0)
		{
			cPreferences.StaticPreferences.LastPrimer = Primer;
		}
		if (cPreferences.StaticPreferences.LastPrimerSelected != null && cPreferences.StaticPreferences.LastPrimerSelected.CompareTo(Primer) == 0)
		{
			cPreferences.StaticPreferences.LastPrimerSelected = Primer;
		}
	}

	public void SynchDataLists()
	{
		foreach (cManufacturer manufacturer in m_ManufacturerList)
		{
			Synch(manufacturer);
		}
		foreach (cCaliber caliber in m_CaliberList)
		{
			Synch(caliber);
		}
		foreach (cFirearm firearm in m_FirearmList)
		{
			Synch(firearm);
		}
		foreach (cBullet bullet in m_BulletList)
		{
			if (bullet.TransactionList == null)
			{
				bullet.TransactionList = new cTransactionList();
			}
			Synch(bullet);
		}
		foreach (cCase @case in m_CaseList)
		{
			if (@case.TransactionList == null)
			{
				@case.TransactionList = new cTransactionList();
			}
			Synch(@case);
		}
		foreach (cPowder powder in m_PowderList)
		{
			if (powder.TransactionList == null)
			{
				powder.TransactionList = new cTransactionList();
			}
			Synch(powder);
		}
		foreach (cPrimer primer in m_PrimerList)
		{
			if (primer.TransactionList == null)
			{
				primer.TransactionList = new cTransactionList();
			}
			Synch(primer);
		}
		foreach (cLoad load in m_LoadList)
		{
			Synch(load);
		}
		foreach (cBatch batch in m_BatchList)
		{
			batch.Synch();
		}
		foreach (cAmmo ammo in m_AmmoList)
		{
			if (ammo.TransactionList == null)
			{
				ammo.TransactionList = new cTransactionList();
			}
			Synch(ammo);
		}
	}

	public bool VerifyLoadQuantities(cLoad Load)
	{
		if (Load == null)
		{
			return false;
		}
		if (!cPreferences.StaticPreferences.TrackInventory)
		{
			return true;
		}
		if (Load.Bullet == null || SupplyQuantity(Load.Bullet) <= 0.0)
		{
			return false;
		}
		if (Load.Case == null || SupplyQuantity(Load.Case) <= 0.0)
		{
			return false;
		}
		if (Load.Powder == null || SupplyQuantity(Load.Powder) <= 0.0)
		{
			return false;
		}
		if (Load.Primer == null || SupplyQuantity(Load.Primer) <= 0.0)
		{
			return false;
		}
		return true;
	}

	public bool VerifyLoadQuantities(cBatch Batch, cLoad Load)
	{
		if (Load == null || Batch == null)
		{
			return false;
		}
		if (!cPreferences.StaticPreferences.TrackInventory || !Batch.TrackInventory)
		{
			return true;
		}
		if (Load.Bullet == null || SupplyQuantity(Load.Bullet) <= 0.0)
		{
			return false;
		}
		if (Load.Case == null || SupplyQuantity(Load.Case) <= 0.0)
		{
			return false;
		}
		if (Load.Powder == null || SupplyQuantity(Load.Powder) <= 0.0)
		{
			return false;
		}
		if (SupplyQuantity(Load.Powder) < (double)Batch.NumRounds * Batch.PowderWeight)
		{
			return false;
		}
		if (Load.Primer == null || SupplyQuantity(Load.Primer) <= 0.0)
		{
			return false;
		}
		return true;
	}
}
