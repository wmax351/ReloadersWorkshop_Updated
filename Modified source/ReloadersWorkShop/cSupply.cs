using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cSupply : cPrintObject, IComparable
{
	public enum eSupplyTypes
	{
		Unknown = -1,
		Bullets,
		Cases,
		Powder,
		Primers,
		Ammo,
		NumSupplyTypes
	}

	private eSupplyTypes m_eType;

	private cFirearm.eFireArmType m_eFirearmType;

	private cManufacturer m_Manufacturer;

	[System.Runtime.Serialization.OptionalField]
	private string m_strShortName;

	public string ShortName { get => m_strShortName ?? ""; set => m_strShortName = value?.Trim() ?? ""; }

	public string DisplayShortName(string FullName)
	{
		string manufacturer = Manufacturer?.Name ?? "";
		string shortManufacturer = Manufacturer?.DisplayName(true) ?? "";
		if (!string.IsNullOrWhiteSpace(ShortName))
		{
			return string.IsNullOrWhiteSpace(shortManufacturer) ? ShortName : shortManufacturer + " " + ShortName;
		}
		if (!string.IsNullOrEmpty(manufacturer) && !string.Equals(manufacturer, shortManufacturer, StringComparison.Ordinal) &&
			FullName.StartsWith(manufacturer, StringComparison.Ordinal) &&
			(FullName.Length == manufacturer.Length || !char.IsLetterOrDigit(FullName[manufacturer.Length])))
		{
			return shortManufacturer + FullName.Substring(manufacturer.Length);
		}
		return FullName;
	}

	private double m_dQuantityOnHand;

	private double m_dQuantity;

	private DateTime m_LastPurchaseDate = new DateTime(2010, 1, 1);

	private double m_dLastPurchaseQty;

	private double m_dLastPurchaseCost;

	private double m_dTotalPurchaseQty;

	private double m_dTotalPurchaseCost;

	private double m_dTotalAdjustQty;

	private double m_dTotalUsedQty;

	private double m_dCost;

	private double m_dCostEach;

	private double m_dMinimumStockLevel;

	private bool m_fCrossUse;

	private bool m_fChecked;

	private cTransactionList m_TransactionList = new cTransactionList();

	private bool m_fIdentity;

	public virtual string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("" + SupplyTypeString(m_eType), ","), cFirearm.FirearmTypeString(m_eFirearmType)), ","), m_Manufacturer.Name), ","), m_dMinimumStockLevel.ToString()), ","), m_fCrossUse ? "Yes" : ""), ","), m_dQuantity.ToString()), ","), m_dCost.ToString()), ","), m_fChecked ? "Yes" : "");

	public static string CSVSupplyLineHeader => "Supply Type,Firearm Type,Manufacturer,Min Stock Level,Cross Use,Quantity,Cost,Checked";

	public bool Checked
	{
		get
		{
			return m_fChecked;
		}
		set
		{
			m_fChecked = value;
		}
	}

	public double Cost
	{
		get
		{
			return m_dCost;
		}
		set
		{
			m_dCost = value;
			if (m_dQuantity > 0.0)
			{
				m_dCostEach = m_dCost / m_dQuantity;
			}
		}
	}

	public double CostEach => m_dCostEach;

	public bool CrossUse
	{
		get
		{
			return m_fCrossUse;
		}
		set
		{
			m_fCrossUse = value;
		}
	}

	public cFirearm.eFireArmType FirearmType
	{
		get
		{
			return m_eFirearmType;
		}
		set
		{
			m_eFirearmType = value;
		}
	}

	public bool Identity => m_fIdentity;

	public double LastPurchaseCost
	{
		get
		{
			return m_dLastPurchaseCost;
		}
		set
		{
			m_dLastPurchaseCost = value;
		}
	}

	public DateTime LastPurchaseDate
	{
		get
		{
			return m_LastPurchaseDate;
		}
		set
		{
			m_LastPurchaseDate = value;
		}
	}

	public double LastPurchaseQty
	{
		get
		{
			return m_dLastPurchaseQty;
		}
		set
		{
			m_dLastPurchaseQty = value;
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
		}
	}

	public double MinimumStockLevel
	{
		get
		{
			return m_dMinimumStockLevel;
		}
		set
		{
			m_dMinimumStockLevel = value;
		}
	}

	public double Quantity
	{
		get
		{
			return m_dQuantity;
		}
		set
		{
			m_dQuantity = value;
			if (m_dQuantity > 0.0)
			{
				m_dCostEach = m_dCost / m_dQuantity;
			}
		}
	}

	public double QuantityOnHand
	{
		get
		{
			return m_dQuantityOnHand;
		}
		set
		{
			m_dQuantityOnHand = value;
		}
	}

	public eSupplyTypes SupplyType
	{
		get
		{
			return m_eType;
		}
		set
		{
			m_eType = value;
		}
	}

	public double TotalAdjustQty
	{
		get
		{
			return m_dTotalAdjustQty;
		}
		set
		{
			m_dTotalAdjustQty = value;
		}
	}

	public double TotalPurchaseCost
	{
		get
		{
			return m_dTotalPurchaseCost;
		}
		set
		{
			m_dTotalPurchaseCost = value;
		}
	}

	public double TotalPurchaseQty
	{
		get
		{
			return m_dTotalPurchaseQty;
		}
		set
		{
			m_dTotalPurchaseQty = value;
		}
	}

	public double TotalUsedQty
	{
		get
		{
			return m_dTotalUsedQty;
		}
		set
		{
			m_dTotalUsedQty = value;
		}
	}

	public cTransactionList TransactionList
	{
		get
		{
			return m_TransactionList;
		}
		set
		{
			m_TransactionList = value;
		}
	}

	public virtual void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIdentityOnly = false, bool fIncludeTransactions = true)
	{
		XMLDocument.CreateElement("SupplyType", m_eType, XMLParentElement);
		XMLDocument.CreateElement("FirearmType", m_eFirearmType, XMLParentElement);
		XMLDocument.CreateElement("Manufacturer", m_Manufacturer.Name, XMLParentElement);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("ShortName", ShortName, XMLParentElement);
			XMLDocument.CreateElement("CrossUse", m_fCrossUse, XMLParentElement);
			XMLDocument.CreateElement("MinStockLevel", m_dMinimumStockLevel, XMLParentElement);
			XMLDocument.CreateElement("Quantity", m_dQuantity, XMLParentElement);
			XMLDocument.CreateElement("Cost", m_dCost, XMLParentElement);
			XMLDocument.CreateElement("Checked", m_fChecked, XMLParentElement);
			if (fIncludeTransactions)
			{
				TransactionList.Export(XMLDocument, XMLParentElement);
			}
		}
	}

	public virtual bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "SupplyType":
				XMLDocument.Import(xmlNode, out m_eType);
				break;
			case "FirearmType":
				XMLDocument.Import(xmlNode, out m_eFirearmType);
				break;
			case "Manufacturer":
				m_Manufacturer = DataFiles.GetManufacturerByName(xmlNode.FirstChild.Value);
				break;
			case "ShortName":
				XMLDocument.Import(xmlNode, out m_strShortName);
				break;
			case "CrossUse":
				XMLDocument.Import(xmlNode, out m_fCrossUse);
				break;
			case "MinStockLevel":
				XMLDocument.Import(xmlNode, out m_dMinimumStockLevel);
				break;
			case "Quantity":
				XMLDocument.Import(xmlNode, out m_dQuantity);
				break;
			case "Cost":
				XMLDocument.Import(xmlNode, out m_dCost);
				break;
			case "Checked":
				XMLDocument.Import(xmlNode, out m_fChecked);
				break;
			case "Transactions":
			case "TransactionList":
				if (XMLDocument.ImportTransactions)
				{
					m_TransactionList.Import(XMLDocument, xmlNode, DataFiles, this);
				}
				break;
			}
		}
		return true;
	}

	public cSupply(eSupplyTypes eType, bool fIdentity = false)
	{
		m_eType = eType;
		m_fIdentity = fIdentity;
		m_TransactionList = new cTransactionList();
	}

	public cSupply(cSupply Supply)
	{
		Copy(Supply);
	}

	public int Append(cSupply Supply, bool fCountOnly = false)
	{
		int num = 0;
		if (string.IsNullOrWhiteSpace(ShortName) && !string.IsNullOrWhiteSpace(Supply.ShortName))
		{
			if (!fCountOnly) ShortName = Supply.ShortName;
			num++;
		}
		if (m_dQuantity == 0.0 && Supply.m_dQuantity != 0.0)
		{
			if (!fCountOnly)
			{
				m_dQuantity = Supply.m_dQuantity;
			}
			num++;
		}
		if (m_dCost == 0.0 && Supply.m_dCost != 0.0)
		{
			if (!fCountOnly)
			{
				m_dCost = Supply.m_dCost;
			}
			num++;
		}
		if (m_dQuantityOnHand == 0.0 && Supply.m_dQuantityOnHand != 0.0)
		{
			if (!fCountOnly)
			{
				m_dQuantityOnHand = Supply.m_dQuantityOnHand;
			}
			num++;
		}
		if (m_dCostEach == 0.0 && Supply.m_dCostEach != 0.0)
		{
			if (!fCountOnly)
			{
				m_dCostEach = Supply.m_dCostEach;
			}
			num++;
		}
		if (m_dTotalPurchaseQty == 0.0 && Supply.m_dTotalPurchaseQty != 0.0)
		{
			if (!fCountOnly)
			{
				m_dTotalPurchaseQty = Supply.m_dTotalPurchaseQty;
			}
			num++;
		}
		if (m_dTotalPurchaseCost == 0.0 && Supply.m_dTotalPurchaseCost != 0.0)
		{
			if (!fCountOnly)
			{
				m_dTotalPurchaseCost = Supply.m_dTotalPurchaseCost;
			}
			num++;
		}
		if (m_dTotalAdjustQty == 0.0 && Supply.m_dTotalAdjustQty != 0.0)
		{
			if (!fCountOnly)
			{
				m_dTotalAdjustQty = Supply.m_dTotalAdjustQty;
			}
			num++;
		}
		if (m_dTotalUsedQty == 0.0 && Supply.m_dTotalUsedQty != 0.0)
		{
			if (!fCountOnly)
			{
				m_dTotalUsedQty = Supply.m_dTotalUsedQty;
			}
			num++;
		}
		if (m_dLastPurchaseQty == 0.0 && Supply.m_dLastPurchaseQty != 0.0)
		{
			if (!fCountOnly)
			{
				m_dLastPurchaseQty = Supply.m_dLastPurchaseQty;
			}
			num++;
		}
		if (m_dLastPurchaseCost == 0.0 && Supply.m_dLastPurchaseCost != 0.0)
		{
			if (!fCountOnly)
			{
				m_dLastPurchaseCost = Supply.m_dLastPurchaseCost;
			}
			num++;
		}
		if (m_dMinimumStockLevel == 0.0 && Supply.m_dMinimumStockLevel != 0.0)
		{
			if (!fCountOnly)
			{
				m_dMinimumStockLevel = Supply.m_dMinimumStockLevel;
			}
			num++;
		}
		if (!m_fCrossUse && Supply.m_fCrossUse)
		{
			if (!fCountOnly)
			{
				m_fCrossUse = Supply.m_fCrossUse;
			}
			num++;
		}
		if (!m_fChecked && Supply.m_fChecked)
		{
			if (!fCountOnly)
			{
				m_fChecked = Supply.m_fChecked;
			}
			num++;
		}
		return num;
	}

	public static int Comparer(cSupply Supply1, cSupply Supply2)
	{
		if (Supply1 == null)
		{
			if (Supply2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Supply2 == null)
		{
			return 1;
		}
		return Supply1.CompareTo(Supply2);
	}

	public virtual int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		cSupply cSupply2 = (cSupply)obj;
		int num = m_eType.CompareTo(cSupply2.m_eType);
		if (num == 0)
		{
			num = ((m_Manufacturer != null) ? m_Manufacturer.CompareTo(cSupply2.m_Manufacturer) : ((cSupply2.m_Manufacturer != null) ? (-1) : 0));
			if (num == 0)
			{
				num = m_eFirearmType.CompareTo(cSupply2.m_eFirearmType);
			}
		}
		return num;
	}

	public void Copy(cSupply Supply)
	{
		m_eType = Supply.m_eType;
		m_eFirearmType = Supply.m_eFirearmType;
		m_Manufacturer = Supply.m_Manufacturer;
		m_strShortName = Supply.m_strShortName;
		m_dQuantity = Supply.m_dQuantity;
		m_dCost = Supply.m_dCost;
		m_dQuantityOnHand = Supply.m_dQuantityOnHand;
		m_dCostEach = Supply.m_dCostEach;
		m_dTotalPurchaseQty = Supply.m_dTotalPurchaseQty;
		m_dTotalPurchaseCost = Supply.m_dTotalPurchaseCost;
		m_dTotalAdjustQty = Supply.m_dTotalAdjustQty;
		m_dTotalUsedQty = Supply.m_dTotalUsedQty;
		m_dLastPurchaseQty = Supply.m_dLastPurchaseQty;
		m_dLastPurchaseCost = Supply.m_dLastPurchaseCost;
		m_LastPurchaseDate = Supply.m_LastPurchaseDate;
		m_dMinimumStockLevel = Supply.m_dMinimumStockLevel;
		m_fCrossUse = Supply.m_fCrossUse;
		m_fChecked = Supply.m_fChecked;
		if (Supply.m_TransactionList != null)
		{
			m_TransactionList = new cTransactionList(Supply.m_TransactionList);
		}
		else
		{
			m_TransactionList = new cTransactionList();
		}
		m_fIdentity = Supply.m_fIdentity;
	}

	public void Normalize()
	{
		if (m_dQuantity <= 0.0 || m_dCost <= 0.0)
		{
			m_dQuantity = 0.0;
			m_dCost = 0.0;
			return;
		}
		double num = 0.0;
		num = m_dCost / m_dQuantity;
		switch (SupplyType)
		{
		case eSupplyTypes.Bullets:
		case eSupplyTypes.Cases:
			if (m_dQuantity >= 100.0)
			{
				m_dQuantity = 100.0;
			}
			else
			{
				m_dQuantity = 50.0;
			}
			break;
		case eSupplyTypes.Primers:
			if (m_dQuantity >= 1000.0)
			{
				m_dQuantity = 1000.0;
			}
			else
			{
				m_dQuantity = 100.0;
			}
			break;
		case eSupplyTypes.Powder:
			if (m_dQuantity >= 56000.0)
			{
				m_dQuantity = 56000.0;
			}
			else
			{
				m_dQuantity = 7000.0;
			}
			break;
		case eSupplyTypes.Ammo:
			if (m_eFirearmType == cFirearm.eFireArmType.Handgun)
			{
				m_dQuantity = 50.0;
			}
			else
			{
				m_dQuantity = 20.0;
			}
			break;
		}
		m_dCost = m_dQuantity * num;
	}

	public void RecalculateInventory(cDataFiles DataFiles)
	{
		ResetInventoryTotals();
		double dLastPurchaseQty = 0.0;
		double num = 0.0;
		DateTime dateTime = new DateTime(1899, 1, 1);
		foreach (cTransaction transaction in m_TransactionList)
		{
			transaction.Cost = Math.Round(transaction.Cost, 4);
			transaction.Quantity = Math.Round(transaction.Quantity, 4);
			transaction.Shipping = Math.Round(transaction.Shipping, 4);
			transaction.Tax = Math.Round(transaction.Tax, 4);
			if (transaction.BatchID != 0)
			{
				switch (transaction.Supply.SupplyType)
				{
				case eSupplyTypes.Ammo:
					if (transaction.TransactionType == cTransaction.eTransactionType.SetStockLevel)
					{
						transaction.Cost = DataFiles.BatchCost(transaction.BatchID);
					}
					else
					{
						transaction.Cost = DataFiles.BatchCartridgeCost(transaction.BatchID) * transaction.Quantity;
					}
					break;
				case eSupplyTypes.Bullets:
					transaction.Cost = DataFiles.BatchBulletCost(transaction.BatchID);
					break;
				case eSupplyTypes.Cases:
					transaction.Cost = DataFiles.BatchCaseCost(transaction.BatchID);
					break;
				case eSupplyTypes.Powder:
					transaction.Cost = DataFiles.BatchPowderCost(transaction.BatchID);
					break;
				case eSupplyTypes.Primers:
					transaction.Cost = DataFiles.BatchPrimerCost(transaction.BatchID);
					break;
				}
			}
			switch (transaction.TransactionType)
			{
			case cTransaction.eTransactionType.AddStock:
				m_dQuantityOnHand += transaction.Quantity;
				if (transaction.Cost > 0.0)
				{
					m_dTotalPurchaseQty += transaction.Quantity;
					m_dTotalPurchaseCost += transaction.Cost;
					if (DataFiles.Preferences.IncludeTaxShipping)
					{
						m_dTotalPurchaseCost += transaction.Tax + transaction.Shipping;
					}
				}
				m_dTotalAdjustQty += transaction.Quantity;
				break;
			case cTransaction.eTransactionType.Purchase:
				m_dQuantityOnHand += transaction.Quantity;
				if (transaction.Date > dateTime)
				{
					dateTime = transaction.Date;
					dLastPurchaseQty = transaction.Quantity;
					num = transaction.Cost;
					if (DataFiles.Preferences.IncludeTaxShipping)
					{
						num += transaction.Tax + transaction.Shipping;
					}
				}
				m_dTotalPurchaseQty += transaction.Quantity;
				m_dTotalPurchaseCost += transaction.Cost;
				if (DataFiles.Preferences.IncludeTaxShipping)
				{
					m_dTotalPurchaseCost += transaction.Tax + transaction.Shipping;
				}
				break;
			case cTransaction.eTransactionType.ReduceStock:
				m_dQuantityOnHand -= transaction.Quantity;
				if (transaction.BatchID == 0)
				{
					m_dTotalAdjustQty -= transaction.Quantity;
				}
				else
				{
					m_dTotalUsedQty += transaction.Quantity;
				}
				break;
			case cTransaction.eTransactionType.SetStockLevel:
				m_dQuantityOnHand += transaction.Quantity;
				transaction.Date = new DateTime(2010, 1, 1, 0, 0, 0);
				if (transaction.Date > dateTime)
				{
					dateTime = transaction.Date;
					dLastPurchaseQty = transaction.Quantity;
					num = transaction.Cost;
					if (DataFiles.Preferences.IncludeTaxShipping)
					{
						num += transaction.Tax + transaction.Shipping;
					}
				}
				m_dTotalPurchaseQty += transaction.Quantity;
				m_dTotalPurchaseCost += transaction.Cost;
				if (DataFiles.Preferences.IncludeTaxShipping)
				{
					m_dTotalPurchaseCost += transaction.Tax + transaction.Shipping;
					m_dLastPurchaseCost += transaction.Cost;
				}
				break;
			case cTransaction.eTransactionType.Fired:
				m_dQuantityOnHand -= transaction.Quantity;
				m_dTotalUsedQty += transaction.Quantity;
				break;
			}
		}
		m_dLastPurchaseCost = num;
		m_dLastPurchaseQty = dLastPurchaseQty;
		m_LastPurchaseDate = dateTime;
		double num2 = 0.0;
		double num3 = 0.0;
		if (DataFiles.Preferences.AverageCosts)
		{
			num2 = m_dTotalPurchaseQty;
			num3 = m_dTotalPurchaseCost;
		}
		else
		{
			num2 = m_dLastPurchaseQty;
			num3 = m_dLastPurchaseCost;
		}
		if (num2 > 0.0)
		{
			m_dCostEach = num3 / num2;
		}
		else
		{
			m_dCostEach = 0.0;
		}
	}

	public void ResetAllInventoryData()
	{
		m_dQuantity = 0.0;
		m_dCost = 0.0;
		ResetInventoryData();
	}

	public void ResetInventoryData()
	{
		m_TransactionList.Clear();
		ResetInventoryTotals();
	}

	public void ResetInventoryTotals()
	{
		m_dLastPurchaseCost = 0.0;
		m_dLastPurchaseQty = 0.0;
		m_dTotalPurchaseCost = 0.0;
		m_dTotalPurchaseQty = 0.0;
		m_dQuantityOnHand = 0.0;
		m_dTotalUsedQty = 0.0;
		m_dTotalAdjustQty = 0.0;
		if (m_dQuantity > 0.0)
		{
			m_dCostEach = m_dCost / m_dQuantity;
		}
	}

	public virtual bool ResolveIdentities(cDataFiles DataFiles)
	{
		return m_TransactionList.ResolveIdentities(DataFiles);
	}

	public static string SupplyTypeString(cSupply Supply)
	{
		return SupplyTypeString(Supply.FirearmType, Supply.SupplyType);
	}

	public static eSupplyTypes SupplyTypeFromString(string strType)
	{
		return strType switch
		{
			"Bullets" => eSupplyTypes.Bullets, 
			"Cases" => eSupplyTypes.Cases, 
			"Powder" => eSupplyTypes.Powder, 
			"Primers" => eSupplyTypes.Primers, 
			"Ammo" => eSupplyTypes.Ammo, 
			_ => eSupplyTypes.Unknown, 
		};
	}

	public static string SupplyTypeString(eSupplyTypes eSupplyType, bool fPlural = true)
	{
		string text = "";
		text = eSupplyType switch
		{
			eSupplyTypes.Bullets => "Bullet", 
			eSupplyTypes.Cases => "Case", 
			eSupplyTypes.Powder => "Powder", 
			eSupplyTypes.Primers => "Primer", 
			eSupplyTypes.Ammo => "Ammo", 
			_ => "Unknown!", 
		};
		if (fPlural && (eSupplyType == eSupplyTypes.Bullets || eSupplyType == eSupplyTypes.Cases || eSupplyType == eSupplyTypes.Primers))
		{
			text += "s";
		}
		return text;
	}

	public static string SupplyTypeString(cFirearm.eFireArmType eFirearmType, eSupplyTypes eSupplyType)
	{
		return $"{cFirearm.FirearmTypeString(eFirearmType)} {SupplyTypeString(eSupplyType)}";
	}

	public static string SupplyTypeString(cTransaction Transaction)
	{
		return $"{cFirearm.FirearmTypeString(Transaction.Supply.FirearmType)} {Transaction.Supply.SupplyType}";
	}

	public virtual bool Synch(cManufacturer Manufacturer)
	{
		if (m_Manufacturer == null)
		{
			return false;
		}
		if (m_Manufacturer.CompareTo(Manufacturer) == 0)
		{
			m_Manufacturer = Manufacturer;
			return true;
		}
		return false;
	}

	public string ToCrossUseString(string strString)
	{
		if (m_fCrossUse && cCaliber.CurrentFirearmType != FirearmType)
		{
			strString += " (";
			strString += cFirearm.FirearmTypeString(FirearmType);
			strString += ")";
		}
		return strString;
	}

	public virtual bool Validate(bool fIdentityOK = false)
	{
		if (m_Manufacturer == null)
		{
			return false;
		}
		return true;
	}
}
