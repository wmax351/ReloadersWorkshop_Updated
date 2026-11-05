using System;

namespace ReloadersWorkShop;

public class cCostAnalysisParms
{
	private cDataFiles m_DataFiles;

	private cManufacturer m_Manufacturer;

	private bool m_fOverview = true;

	private bool m_fComponents = true;

	private bool m_fActivity = true;

	private bool m_fPurchases = true;

	private bool m_fInitialStock = true;

	private bool m_fAdjustments = true;

	private bool m_fFired = true;

	private string m_strLocation = "";

	private bool m_fBullets = true;

	private bool m_fCases = true;

	private bool m_fPowder = true;

	private bool m_fPrimers = true;

	private bool m_fAmmo = true;

	private bool m_fReloads = true;

	private DateTime m_StartDate = new DateTime(2010, 1, 1);

	private DateTime m_EndDate = DateTime.Now;

	public bool Activity
	{
		get
		{
			return m_fActivity;
		}
		set
		{
			m_fActivity = value;
		}
	}

	public bool Adjustments
	{
		get
		{
			return m_fAdjustments;
		}
		set
		{
			m_fAdjustments = value;
			CheckTransactions();
		}
	}

	public bool Ammo
	{
		get
		{
			return m_fAmmo;
		}
		set
		{
			m_fAmmo = value;
			if (m_fAmmo && m_Manufacturer != null && (!Manufacturer.Ammo || Manufacturer.Name == "Batch Editor"))
			{
				m_Manufacturer = null;
			}
		}
	}

	public bool Bullets
	{
		get
		{
			return m_fBullets;
		}
		set
		{
			m_fBullets = value;
			if (m_Manufacturer != null && !Manufacturer.Bullets)
			{
				m_Manufacturer = null;
			}
		}
	}

	public bool Cases
	{
		get
		{
			return m_fCases;
		}
		set
		{
			m_fCases = value;
			if (m_Manufacturer != null && !Manufacturer.Cases)
			{
				m_Manufacturer = null;
			}
		}
	}

	public bool Components
	{
		get
		{
			return m_fComponents;
		}
		set
		{
			m_fComponents = value;
			if (!m_fComponents)
			{
				m_fActivity = false;
				m_fOverview = true;
			}
		}
	}

	public DateTime EndDate
	{
		get
		{
			return m_EndDate;
		}
		set
		{
			m_EndDate = new DateTime(value.Year, value.Month, value.Day, 23, 59, 59);
			if (m_EndDate < m_StartDate)
			{
				m_EndDate = new DateTime(m_StartDate.Year, m_StartDate.Month, m_StartDate.Day, 23, 59, 59);
			}
		}
	}

	public bool Fired
	{
		get
		{
			return m_fFired;
		}
		set
		{
			m_fFired = value;
			CheckTransactions();
		}
	}

	public bool InitialStock
	{
		get
		{
			return m_fInitialStock;
		}
		set
		{
			m_fInitialStock = value;
			CheckTransactions();
		}
	}

	public string Location
	{
		get
		{
			return m_strLocation;
		}
		set
		{
			m_strLocation = value;
		}
	}

	public cManufacturer Manufacturer
	{
		get
		{
			return m_Manufacturer;
		}
		set
		{
			m_Manufacturer = value;
			if (m_Manufacturer == null)
			{
				return;
			}
			if (m_Manufacturer.Name == "Batch Editor")
			{
				m_fReloads = true;
				m_fAmmo = false;
				m_fBullets = false;
				m_fCases = false;
				m_fPowder = false;
				m_fPrimers = false;
				return;
			}
			m_fReloads = false;
			if (!Manufacturer.Ammo)
			{
				m_fReloads = false;
				m_fAmmo = false;
			}
			if (!m_Manufacturer.Bullets && !m_Manufacturer.BulletMolds)
			{
				m_fBullets = false;
			}
			if (!Manufacturer.Cases)
			{
				m_fCases = false;
			}
			if (!m_Manufacturer.Powder)
			{
				m_fPowder = false;
			}
			if (!m_Manufacturer.Primers)
			{
				m_fPrimers = false;
			}
		}
	}

	public cManufacturerList ManufacturerList
	{
		get
		{
			cManufacturerList cManufacturerList2 = new cManufacturerList();
			foreach (cManufacturer manufacturer in m_DataFiles.ManufacturerList)
			{
				bool flag = false;
				if (m_fBullets && (manufacturer.Bullets || manufacturer.BulletMolds))
				{
					foreach (cBullet bullet in m_DataFiles.BulletList)
					{
						if ((!m_DataFiles.Preferences.HideUncheckedSupplies || bullet.Checked) && bullet.Manufacturer.CompareTo(manufacturer) == 0)
						{
							flag = true;
							break;
						}
					}
				}
				if (m_fCases && manufacturer.Cases)
				{
					foreach (cCase @case in m_DataFiles.CaseList)
					{
						if ((!m_DataFiles.Preferences.HideUncheckedSupplies || @case.Checked) && @case.Manufacturer.CompareTo(manufacturer) == 0)
						{
							flag = true;
							break;
						}
					}
				}
				if (m_fPowder && manufacturer.Powder)
				{
					foreach (cPowder powder in m_DataFiles.PowderList)
					{
						if ((!m_DataFiles.Preferences.HideUncheckedSupplies || powder.Checked) && powder.Manufacturer.CompareTo(manufacturer) == 0)
						{
							flag = true;
							break;
						}
					}
				}
				if (m_fPrimers && manufacturer.Primers)
				{
					foreach (cPrimer primer in m_DataFiles.PrimerList)
					{
						if ((!m_DataFiles.Preferences.HideUncheckedSupplies || primer.Checked) && primer.Manufacturer.CompareTo(manufacturer) == 0)
						{
							flag = true;
							break;
						}
					}
				}
				if (m_fReloads && manufacturer.Name == "Batch Editor")
				{
					flag = true;
				}
				if (m_fAmmo && manufacturer.Ammo && manufacturer.Name != "Batch Editor")
				{
					flag = true;
				}
				if (flag)
				{
					cManufacturerList2.Add(manufacturer);
				}
			}
			return cManufacturerList2;
		}
	}

	public bool Overview
	{
		get
		{
			return m_fOverview;
		}
		set
		{
			m_fOverview = value;
			if (!m_fOverview)
			{
				m_fComponents = true;
			}
		}
	}

	public bool ParmsOK
	{
		get
		{
			if (!TransactionsExist())
			{
				return false;
			}
			return true;
		}
	}

	public bool Powder
	{
		get
		{
			return m_fPowder;
		}
		set
		{
			m_fPowder = value;
			if (m_Manufacturer != null && !Manufacturer.Powder)
			{
				m_Manufacturer = null;
			}
		}
	}

	public bool Primers
	{
		get
		{
			return m_fPrimers;
		}
		set
		{
			m_fPrimers = value;
			if (m_Manufacturer != null && !Manufacturer.Primers)
			{
				m_Manufacturer = null;
			}
		}
	}

	public bool Purchases
	{
		get
		{
			return m_fPurchases;
		}
		set
		{
			m_fPurchases = value;
			CheckTransactions();
		}
	}

	public bool Reloads
	{
		get
		{
			return m_fReloads;
		}
		set
		{
			m_fReloads = value;
			if (m_Manufacturer != null && (!Manufacturer.Ammo || Manufacturer.Name != "Batch Editor"))
			{
				m_Manufacturer = null;
			}
		}
	}

	public DateTime StartDate
	{
		get
		{
			return m_StartDate;
		}
		set
		{
			m_StartDate = new DateTime(value.Year, value.Month, value.Day, 0, 0, 0);
			if (m_StartDate > m_EndDate)
			{
				m_StartDate = new DateTime(m_EndDate.Year, m_EndDate.Month, m_EndDate.Day, 0, 0, 0);
			}
		}
	}

	public cCostAnalysisParms(cDataFiles Datafiles)
	{
		m_DataFiles = Datafiles;
	}

	public cCostAnalysisParms(cCostAnalysisParms Parms)
	{
		m_DataFiles = Parms.m_DataFiles;
		m_Manufacturer = Parms.m_Manufacturer;
		m_fOverview = Parms.m_fOverview;
		m_fComponents = Parms.m_fComponents;
		m_fActivity = Parms.m_fActivity;
		m_fPurchases = Parms.m_fPurchases;
		m_fInitialStock = Parms.m_fInitialStock;
		m_fAdjustments = Parms.m_fAdjustments;
		m_fFired = Parms.m_fFired;
		m_strLocation = Parms.m_strLocation;
		m_fAmmo = Parms.m_fAmmo;
		m_fBullets = Parms.m_fBullets;
		m_fCases = Parms.m_fCases;
		m_fPowder = Parms.m_fPowder;
		m_fPrimers = Parms.m_fPrimers;
		m_fReloads = Parms.m_fReloads;
		m_StartDate = Parms.StartDate;
		m_EndDate = Parms.m_EndDate;
	}

	private void CheckTransactions()
	{
		if (!m_fPurchases && !m_fInitialStock && !m_fAdjustments && !m_fFired)
		{
			m_fPurchases = true;
		}
	}

	private bool IncludeTransaction(cTransaction Transaction)
	{
		if (Transaction.Date < m_StartDate || Transaction.Date > m_EndDate)
		{
			return false;
		}
		if (m_Manufacturer != null && Transaction.Supply.Manufacturer.CompareTo(m_Manufacturer) != 0)
		{
			return false;
		}
		switch (Transaction.TransactionType)
		{
		case cTransaction.eTransactionType.SetStockLevel:
			if (!m_fInitialStock)
			{
				return false;
			}
			break;
		case cTransaction.eTransactionType.Purchase:
			if (!m_fPurchases)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(m_strLocation) && m_strLocation.ToUpper() != Transaction.Source.ToUpper())
			{
				return false;
			}
			break;
		case cTransaction.eTransactionType.AddStock:
		case cTransaction.eTransactionType.ReduceStock:
			if (!m_fAdjustments)
			{
				return false;
			}
			break;
		case cTransaction.eTransactionType.Fired:
			if (!m_fFired)
			{
				return false;
			}
			break;
		default:
			return false;
		}
		return true;
	}

	public cSupplyList SupplyList()
	{
		cSupplyList cSupplyList2 = new cSupplyList();
		if (m_fBullets)
		{
			foreach (cBullet bullet in m_DataFiles.BulletList)
			{
				if (bullet.TransactionList.Count == 0)
				{
					continue;
				}
				bool flag = false;
				foreach (cTransaction transaction in bullet.TransactionList)
				{
					if (IncludeTransaction(transaction))
					{
						flag = true;
						break;
					}
				}
				if (flag && !cSupplyList2.Contains(bullet))
				{
					cSupplyList2.AddSupply(bullet);
				}
			}
		}
		if (m_fCases)
		{
			foreach (cCase @case in m_DataFiles.CaseList)
			{
				if (@case.TransactionList.Count == 0)
				{
					continue;
				}
				bool flag2 = false;
				foreach (cTransaction transaction2 in @case.TransactionList)
				{
					if (IncludeTransaction(transaction2))
					{
						flag2 = true;
						break;
					}
				}
				if (flag2 && !cSupplyList2.Contains(@case))
				{
					cSupplyList2.AddSupply(@case);
				}
			}
		}
		if (m_fPowder)
		{
			foreach (cPowder powder in m_DataFiles.PowderList)
			{
				if (powder.TransactionList.Count == 0)
				{
					continue;
				}
				bool flag3 = false;
				foreach (cTransaction transaction3 in powder.TransactionList)
				{
					if (IncludeTransaction(transaction3))
					{
						flag3 = true;
						break;
					}
				}
				if (flag3 && !cSupplyList2.Contains(powder))
				{
					cSupplyList2.AddSupply(powder);
				}
			}
		}
		if (m_fPrimers)
		{
			foreach (cPrimer primer in m_DataFiles.PrimerList)
			{
				if (primer.TransactionList.Count == 0)
				{
					continue;
				}
				bool flag4 = false;
				foreach (cTransaction transaction4 in primer.TransactionList)
				{
					if (IncludeTransaction(transaction4))
					{
						flag4 = true;
						break;
					}
				}
				if (flag4 && !cSupplyList2.Contains(primer))
				{
					cSupplyList2.AddSupply(primer);
				}
			}
		}
		if (m_fReloads || m_fAmmo)
		{
			foreach (cSupply ammo in m_DataFiles.AmmoList)
			{
				if (ammo.TransactionList.Count == 0)
				{
					continue;
				}
				bool flag5 = false;
				foreach (cTransaction transaction5 in ammo.TransactionList)
				{
					if (IncludeTransaction(transaction5))
					{
						flag5 = true;
						break;
					}
				}
				if (flag5 && !cSupplyList2.Contains(ammo))
				{
					cSupplyList2.AddSupply(ammo);
				}
			}
		}
		return cSupplyList2;
	}

	public cCostAnalysisSupplyTotals SupplyTotals(cSupply Supply)
	{
		cCostAnalysisSupplyTotals cCostAnalysisSupplyTotals2 = new cCostAnalysisSupplyTotals();
		cCostAnalysisSupplyTotals2.InStockQty += m_DataFiles.SupplyQuantity(Supply);
		cCostAnalysisSupplyTotals2.InStockTotal += m_DataFiles.SupplyCost(Supply);
		foreach (cTransaction transaction in Supply.TransactionList)
		{
			if (!IncludeTransaction(transaction))
			{
				continue;
			}
			cCostAnalysisSupplyTotals2.NumTransactions++;
			switch (transaction.TransactionType)
			{
			case cTransaction.eTransactionType.Purchase:
				cCostAnalysisSupplyTotals2.NumPurchases++;
				cCostAnalysisSupplyTotals2.PurchaseQty += transaction.Quantity;
				cCostAnalysisSupplyTotals2.PurchaseTotal += transaction.Cost;
				if (m_DataFiles.Preferences.IncludeTaxShipping)
				{
					cCostAnalysisSupplyTotals2.PurchaseTotal += transaction.Tax + transaction.Shipping;
				}
				break;
			case cTransaction.eTransactionType.SetStockLevel:
				if (Supply.SupplyType != cSupply.eSupplyTypes.Ammo || transaction.BatchID == 0)
				{
					cCostAnalysisSupplyTotals2.NumInitialStock++;
					cCostAnalysisSupplyTotals2.InitialStockQty += transaction.Quantity;
					cCostAnalysisSupplyTotals2.InitialStockTotal += transaction.Cost;
					if (m_DataFiles.Preferences.IncludeTaxShipping)
					{
						cCostAnalysisSupplyTotals2.InitialStockTotal += transaction.Tax + transaction.Shipping;
					}
				}
				else
				{
					cCostAnalysisSupplyTotals2.NumInitialStock++;
					cCostAnalysisSupplyTotals2.InitialStockQty += transaction.Quantity;
					cCostAnalysisSupplyTotals2.InitialStockTotal += m_DataFiles.BatchCost(transaction.BatchID);
				}
				break;
			case cTransaction.eTransactionType.AddStock:
				cCostAnalysisSupplyTotals2.NumAdjustments++;
				cCostAnalysisSupplyTotals2.AdjustmentsQty += transaction.Quantity;
				cCostAnalysisSupplyTotals2.AdjustmentsTotal += transaction.Cost;
				if (m_DataFiles.Preferences.IncludeTaxShipping)
				{
					cCostAnalysisSupplyTotals2.AdjustmentsTotal += transaction.Tax + transaction.Shipping;
				}
				break;
			case cTransaction.eTransactionType.ReduceStock:
				if (Supply.SupplyType == cSupply.eSupplyTypes.Ammo)
				{
					cCostAnalysisSupplyTotals2.NumAdjustments++;
					cCostAnalysisSupplyTotals2.AdjustmentsQty -= transaction.Quantity;
					cCostAnalysisSupplyTotals2.AdjustmentsTotal -= transaction.Cost;
					break;
				}
				if (transaction.BatchID == 0)
				{
					cCostAnalysisSupplyTotals2.NumAdjustments++;
					cCostAnalysisSupplyTotals2.AdjustmentsQty -= transaction.Quantity;
					cCostAnalysisSupplyTotals2.AdjustmentsTotal -= transaction.Cost;
					break;
				}
				cCostAnalysisSupplyTotals2.NumUsed++;
				switch (Supply.SupplyType)
				{
				case cSupply.eSupplyTypes.Bullets:
					cCostAnalysisSupplyTotals2.UsedQty -= transaction.Quantity;
					cCostAnalysisSupplyTotals2.UsedTotal -= m_DataFiles.BatchBulletCost(transaction.BatchID);
					break;
				case cSupply.eSupplyTypes.Cases:
					cCostAnalysisSupplyTotals2.UsedQty -= transaction.Quantity;
					cCostAnalysisSupplyTotals2.UsedTotal -= m_DataFiles.BatchCaseCost(transaction.BatchID);
					break;
				case cSupply.eSupplyTypes.Powder:
					cCostAnalysisSupplyTotals2.UsedQty -= transaction.Quantity;
					cCostAnalysisSupplyTotals2.UsedTotal -= m_DataFiles.BatchPowderCost(transaction.BatchID);
					break;
				case cSupply.eSupplyTypes.Primers:
					cCostAnalysisSupplyTotals2.UsedQty -= transaction.Quantity;
					cCostAnalysisSupplyTotals2.UsedTotal -= m_DataFiles.BatchPrimerCost(transaction.BatchID);
					break;
				}
				break;
			case cTransaction.eTransactionType.Fired:
				cCostAnalysisSupplyTotals2.NumFired++;
				cCostAnalysisSupplyTotals2.FiredQty += transaction.Quantity;
				cCostAnalysisSupplyTotals2.FiredTotal += transaction.Cost;
				break;
			}
		}
		if (Supply.SupplyType == cSupply.eSupplyTypes.Powder)
		{
			cCostAnalysisSupplyTotals2.AdjustmentsQty /= 7000.0;
			cCostAnalysisSupplyTotals2.FiredQty /= 7000.0;
			cCostAnalysisSupplyTotals2.InitialStockQty /= 7000.0;
			cCostAnalysisSupplyTotals2.InStockQty /= 7000.0;
			cCostAnalysisSupplyTotals2.PurchaseQty /= 7000.0;
			cCostAnalysisSupplyTotals2.UsedQty /= 7000.0;
			cCostAnalysisSupplyTotals2.AdjustmentsQty = cDataFiles.StandardToMetric(cCostAnalysisSupplyTotals2.AdjustmentsQty, cDataFiles.eDataType.CanWeight);
			cCostAnalysisSupplyTotals2.FiredQty = cDataFiles.StandardToMetric(cCostAnalysisSupplyTotals2.FiredQty, cDataFiles.eDataType.CanWeight);
			cCostAnalysisSupplyTotals2.InitialStockQty = cDataFiles.StandardToMetric(cCostAnalysisSupplyTotals2.InitialStockQty, cDataFiles.eDataType.CanWeight);
			cCostAnalysisSupplyTotals2.InStockQty = cDataFiles.StandardToMetric(cCostAnalysisSupplyTotals2.InStockQty, cDataFiles.eDataType.CanWeight);
			cCostAnalysisSupplyTotals2.PurchaseQty = cDataFiles.StandardToMetric(cCostAnalysisSupplyTotals2.PurchaseQty, cDataFiles.eDataType.CanWeight);
			cCostAnalysisSupplyTotals2.UsedQty = cDataFiles.StandardToMetric(cCostAnalysisSupplyTotals2.UsedQty, cDataFiles.eDataType.CanWeight);
		}
		return cCostAnalysisSupplyTotals2;
	}

	public bool TransactionsExist()
	{
		if (m_fAmmo || m_fReloads)
		{
			foreach (cAmmo ammo in m_DataFiles.AmmoList)
			{
				foreach (cTransaction transaction in ammo.TransactionList)
				{
					if (IncludeTransaction(transaction))
					{
						return true;
					}
				}
			}
		}
		if (m_fBullets)
		{
			foreach (cBullet bullet in m_DataFiles.BulletList)
			{
				foreach (cTransaction transaction2 in bullet.TransactionList)
				{
					if (IncludeTransaction(transaction2))
					{
						return true;
					}
				}
			}
		}
		if (m_fCases)
		{
			foreach (cCase @case in m_DataFiles.CaseList)
			{
				foreach (cTransaction transaction3 in @case.TransactionList)
				{
					if (IncludeTransaction(transaction3))
					{
						return true;
					}
				}
			}
		}
		if (m_fPowder)
		{
			foreach (cPowder powder in m_DataFiles.PowderList)
			{
				foreach (cTransaction transaction4 in powder.TransactionList)
				{
					if (IncludeTransaction(transaction4))
					{
						return true;
					}
				}
			}
		}
		if (m_fPrimers)
		{
			foreach (cPrimer primer in m_DataFiles.PrimerList)
			{
				foreach (cTransaction transaction5 in primer.TransactionList)
				{
					if (IncludeTransaction(transaction5))
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
