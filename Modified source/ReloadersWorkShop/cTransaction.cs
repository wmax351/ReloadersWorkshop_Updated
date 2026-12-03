using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cTransaction : IComparable
{
	public enum eTransactionType
	{
		Purchase,
		SetStockLevel,
		AddStock,
		ReduceStock,
		Fired
	}

	private cSupply m_Supply;

	private eTransactionType m_eTransactionType;

	private string m_strSource = "";

	private DateTime m_Date = DateTime.Now;

	private double m_dQuantity;

	private double m_dCost;

	private double m_dTax;

	private double m_dShipping;

	private int m_nBatchID;

	private bool m_fArchived;

	private bool m_fChecked;

	private bool m_fApplyTax = true;

	private bool m_fAutoTrans;

	public bool ApplyTax
	{
		get
		{
			return m_fApplyTax;
		}
		set
		{
			m_fApplyTax = value;
		}
	}

	public bool Archived
	{
		get
		{
			return m_fArchived;
		}
		set
		{
			m_fArchived = value;
		}
	}

	public bool AutoTrans
	{
		get
		{
			return m_fAutoTrans;
		}
		set
		{
			m_fAutoTrans = value;
		}
	}

	public int BatchID
	{
		get
		{
			return m_nBatchID;
		}
		set
		{
			m_nBatchID = value;
		}
	}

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
		}
	}

	public DateTime Date
	{
		get
		{
			return m_Date;
		}
		set
		{
			m_Date = value;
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
		}
	}

	public double Shipping
	{
		get
		{
			return m_dShipping;
		}
		set
		{
			m_dShipping = value;
		}
	}

	public string Source
	{
		get
		{
			return m_strSource;
		}
		set
		{
			m_strSource = value;
		}
	}

	public cSupply Supply
	{
		get
		{
			return m_Supply;
		}
		set
		{
			m_Supply = value;
		}
	}

	public double Tax
	{
		get
		{
			return m_dTax;
		}
		set
		{
			m_dTax = value;
		}
	}

	public eTransactionType TransactionType
	{
		get
		{
			return m_eTransactionType;
		}
		set
		{
			if (m_eTransactionType != value)
			{
				m_eTransactionType = value;
				m_strSource = "";
			}
		}
	}

	public string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("" + TransactionTypeString(m_eTransactionType), m_strSource), m_Date.ToShortDateString()), m_dQuantity.ToString()), m_dCost.ToString()), m_dTax.ToString()), m_dShipping.ToString()), m_nBatchID.ToString()), m_fArchived ? "Yes" : "-"), m_fChecked ? "Yes" : "-"), m_fApplyTax ? "Yes" : "-"), m_fAutoTrans ? "Yes" : "-");

	public static string CSVLineHeader => "Transaction Type,Source,Date,Quantity,Cost,Tax,Shipping,Batch ID,Archived,Checked,Apply Tax,Auto Trans";

	public static string ExportName => "Transaction";

	public cTransaction()
	{
	}

	public cTransaction(cTransaction Transaction)
	{
		Copy(Transaction);
	}

	public void Append(cTransaction Transaction)
	{
		m_strSource = (string.IsNullOrEmpty(m_strSource) ? Transaction.m_strSource : m_strSource);
		m_Supply = ((m_Supply == null) ? Transaction.m_Supply : m_Supply);
		m_dQuantity = ((m_dQuantity == 0.0) ? Transaction.m_dQuantity : m_dQuantity);
		m_dCost = ((m_dCost == 0.0) ? Transaction.m_dCost : m_dCost);
		m_dTax = ((m_dTax == 0.0) ? Transaction.m_dTax : m_dTax);
		m_dShipping = ((m_dShipping == 0.0) ? Transaction.m_dShipping : m_dShipping);
		m_fApplyTax = !m_fApplyTax && Transaction.m_fApplyTax;
		m_fChecked = !m_fChecked && Transaction.m_fChecked;
	}

	public void Copy(cTransaction Transaction)
	{
		m_fAutoTrans = Transaction.m_fAutoTrans;
		m_Date = Transaction.m_Date;
		m_eTransactionType = Transaction.m_eTransactionType;
		m_strSource = Transaction.m_strSource;
		m_Supply = Transaction.m_Supply;
		m_nBatchID = Transaction.m_nBatchID;
		m_dQuantity = Transaction.m_dQuantity;
		m_dCost = Transaction.m_dCost;
		m_dTax = Transaction.m_dTax;
		m_dShipping = Transaction.m_dShipping;
		m_fApplyTax = Transaction.m_fApplyTax;
		m_fChecked = Transaction.m_fChecked;
	}

	public static int Comparer(cTransaction Transaction1, cTransaction Transaction2)
	{
		if (Transaction1 == null)
		{
			if (Transaction2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Transaction2 == null)
		{
			return 1;
		}
		return Transaction1.CompareTo(Transaction2);
	}

	public int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		cTransaction cTransaction2 = (cTransaction)obj;
		int num = CompareDetailsTo(cTransaction2);
		if (num == 0)
		{
			num = m_dQuantity.CompareTo(cTransaction2.m_dQuantity);
			if (num == 0)
			{
				num = m_dCost.CompareTo(cTransaction2.m_dCost);
			}
		}
		return num;
	}

	public int CompareDetailsTo(cTransaction Transaction)
	{
		if (Transaction == null)
		{
			return 1;
		}
		int num = m_Date.CompareTo(Transaction.m_Date);
		if (num == 0)
		{
			num = m_fAutoTrans.CompareTo(Transaction.m_fAutoTrans);
			if (num == 0)
			{
				num = m_eTransactionType.CompareTo(Transaction.m_eTransactionType);
				if (num == 0)
				{
					if (m_strSource != null)
					{
						num = m_strSource.CompareTo(Transaction.m_strSource);
					}
					if (num == 0)
					{
						num = m_nBatchID.CompareTo(Transaction.m_nBatchID);
						if (num == 0)
						{
							switch (m_Supply.SupplyType)
							{
							case cSupply.eSupplyTypes.Ammo:
								num = (m_Supply as cAmmo).CompareTo(Transaction.m_Supply as cAmmo);
								break;
							case cSupply.eSupplyTypes.Bullets:
								num = (m_Supply as cBullet).CompareTo(Transaction.m_Supply as cBullet);
								break;
							case cSupply.eSupplyTypes.Cases:
								num = (m_Supply as cCase).CompareTo(Transaction.m_Supply as cCase);
								break;
							case cSupply.eSupplyTypes.Powder:
								num = (m_Supply as cPowder).CompareTo(Transaction.m_Supply as cPowder);
								break;
							case cSupply.eSupplyTypes.Primers:
								num = (m_Supply as cPrimer).CompareTo(Transaction.m_Supply as cPrimer);
								break;
							}
						}
					}
				}
			}
		}
		return num;
	}

	public bool ResolveIdentities(cDataFiles Datafiles)
	{
		bool result = false;
		if (m_Supply.Identity)
		{
			switch (m_Supply.SupplyType)
			{
			case cSupply.eSupplyTypes.Ammo:
				foreach (cAmmo ammo in Datafiles.AmmoList)
				{
					if (!ammo.Identity && (m_Supply as cAmmo).CompareTo(ammo) == 0)
					{
						m_Supply = ammo;
						result = true;
						break;
					}
				}
				break;
			case cSupply.eSupplyTypes.Bullets:
				foreach (cBullet bullet in Datafiles.BulletList)
				{
					if (!bullet.Identity && (m_Supply as cBullet).CompareTo(bullet) == 0)
					{
						m_Supply = bullet;
						result = true;
						break;
					}
				}
				break;
			case cSupply.eSupplyTypes.Cases:
				foreach (cCase @case in Datafiles.CaseList)
				{
					if (!@case.Identity && (m_Supply as cCase).CompareTo(@case) == 0)
					{
						m_Supply = @case;
						result = true;
						break;
					}
				}
				break;
			case cSupply.eSupplyTypes.Primers:
				foreach (cPrimer primer in Datafiles.PrimerList)
				{
					if (!primer.Identity && (m_Supply as cPrimer).CompareTo(primer) == 0)
					{
						m_Supply = primer;
						result = true;
						break;
					}
				}
				break;
			case cSupply.eSupplyTypes.Powder:
				foreach (cPowder powder in Datafiles.PowderList)
				{
					if (!powder.Identity && (m_Supply as cPowder).CompareTo(powder) == 0)
					{
						m_Supply = powder;
						result = true;
						break;
					}
				}
				break;
			}
		}
		return result;
	}

	public bool Synch(cBullet Bullet)
	{
		if (m_Supply.SupplyType != cSupply.eSupplyTypes.Bullets)
		{
			return false;
		}
		if ((m_Supply as cBullet).CompareTo(Bullet) == 0)
		{
			m_Supply = Bullet;
			return true;
		}
		return false;
	}

	public bool Synch(cCase Case)
	{
		if (m_Supply.SupplyType != cSupply.eSupplyTypes.Cases)
		{
			return false;
		}
		if ((m_Supply as cCase).CompareTo(Case) == 0)
		{
			m_Supply = Case;
			return true;
		}
		return false;
	}

	public bool Synch(cAmmo Ammo)
	{
		if (m_Supply.SupplyType != cSupply.eSupplyTypes.Ammo)
		{
			return false;
		}
		if ((m_Supply as cAmmo).CompareTo(Ammo) == 0)
		{
			m_Supply = Ammo;
			return true;
		}
		return false;
	}

	public bool Synch(cPowder Powder)
	{
		if (m_Supply.SupplyType != cSupply.eSupplyTypes.Powder)
		{
			return false;
		}
		if ((m_Supply as cPowder).CompareTo(Powder) == 0)
		{
			m_Supply = Powder;
			return true;
		}
		return false;
	}

	public bool Synch(cPrimer Primer)
	{
		if (m_Supply.SupplyType != cSupply.eSupplyTypes.Primers)
		{
			return false;
		}
		if ((m_Supply as cPrimer).CompareTo(Primer) == 0)
		{
			m_Supply = Primer;
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return TransactionTypeString(m_eTransactionType);
	}

	public static string TransactionDescriptionString(eTransactionType eTransactionType)
	{
		return eTransactionType switch
		{
			eTransactionType.Purchase => "Purchase", 
			eTransactionType.AddStock => "Increase Stock", 
			eTransactionType.Fired => "Fired Ammo", 
			eTransactionType.ReduceStock => "Reduce Stock", 
			eTransactionType.SetStockLevel => "Initial Stock", 
			_ => "** Unknown **", 
		};
	}

	public static eTransactionType TransactionDescriptionFromString(string strString)
	{
		if (TryTransactionTypeFromString(strString, out eTransactionType eType))
		{
			return eType;
		}
		throw new ArgumentException($"Unknown transaction type '{strString}'.", nameof(strString));
	}

	public static eTransactionType TransactionTypeFromString(string strString)
	{
		return TransactionDescriptionFromString(strString);
	}

	public static bool TryTransactionTypeFromString(string strString, out eTransactionType eType)
	{
		switch (strString?.Trim())
		{
		case "Purchase":
		case "Add Purchase":
			eType = eTransactionType.Purchase;
			return true;
		case "SetStockLevel":
		case "Initial Stock":
		case "Add Initial Stock":
			eType = eTransactionType.SetStockLevel;
			return true;
		case "AddStock":
		case "Increase Stock":
			eType = eTransactionType.AddStock;
			return true;
		case "ReduceStock":
		case "Reduce Stock":
			eType = eTransactionType.ReduceStock;
			return true;
		case "Fired":
		case "Fired Ammo":
		case "Record Fired Ammo":
			eType = eTransactionType.Fired;
			return true;
		default:
			eType = default;
			return false;
		}
	}

	public static string TransactionTypeString(eTransactionType eTransactionType)
	{
		return eTransactionType switch
		{
			eTransactionType.Purchase => "Add Purchase", 
			eTransactionType.AddStock => "Increase Stock", 
			eTransactionType.Fired => "Record Fired Ammo", 
			eTransactionType.ReduceStock => "Reduce Stock", 
			eTransactionType.SetStockLevel => "Add Initial Stock", 
			_ => "** Unknown **", 
		};
	}

	public bool Validate(bool fIdentityOK = false)
	{
		if (m_Supply == null)
		{
			return false;
		}
		if (!m_Supply.Validate(fIdentityOK))
		{
			return false;
		}
		if (m_dQuantity == 0.0)
		{
			return false;
		}
		return true;
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		XmlElement xmlElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		XMLDocument.CreateElement("TransactionType", m_eTransactionType, xmlElement);
		m_Supply.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		XMLDocument.CreateElement("Source", m_strSource, xmlElement);
		XMLDocument.CreateElement("Date", m_Date, xmlElement);
		XMLDocument.CreateElement("Quantity", m_dQuantity, xmlElement);
		XMLDocument.CreateElement("Cost", m_dCost, xmlElement);
		XMLDocument.CreateElement("Tax", m_dTax, xmlElement);
		XMLDocument.CreateElement("Shipping", m_dShipping, xmlElement);
		XMLDocument.CreateElement("BatchID", m_nBatchID, xmlElement);
		XMLDocument.CreateElement("Archived", m_fArchived, xmlElement);
		XMLDocument.CreateElement("ApplyTax", m_fApplyTax ? "Yes" : "No", xmlElement);
		XMLDocument.CreateElement("AutoTrans", m_fAutoTrans, xmlElement);
		XMLDocument.CreateElement("Checked", m_fChecked, xmlElement);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "TransactionType":
				m_eTransactionType = TransactionDescriptionFromString(xmlNode.FirstChild.Value);
				break;
			case "Source":
				m_strSource = xmlNode.FirstChild.Value;
				break;
			case "Date":
				DateTime.TryParse(xmlNode.FirstChild.Value, out m_Date);
				break;
			case "Quantity":
				double.TryParse(xmlNode.FirstChild.Value, out m_dQuantity);
				break;
			case "Cost":
				double.TryParse(xmlNode.FirstChild.Value, out m_dCost);
				break;
			case "Tax":
				double.TryParse(xmlNode.FirstChild.Value, out m_dTax);
				break;
			case "Shipping":
				double.TryParse(xmlNode.FirstChild.Value, out m_dShipping);
				break;
			case "BatchID":
				int.TryParse(xmlNode.FirstChild.Value, out m_nBatchID);
				break;
			case "Archived":
				m_fArchived = xmlNode.FirstChild.Value == "Yes";
				break;
			case "ApplyTax":
				m_fApplyTax = xmlNode.InnerText.Trim() == "Yes";
				break;
			case "AutoTrans":
				m_fAutoTrans = xmlNode.FirstChild.Value == "Yes";
				break;
			case "Checked":
				m_fChecked = xmlNode.FirstChild.Value == "Yes";
				break;
			}
		}
		return Validate();
	}
}
