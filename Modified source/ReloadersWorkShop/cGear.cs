using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cGear : cPrintObject, IComparable
{
	public enum eGearTypes
	{
		Scope = 0,
		Laser = 1,
		RedDot = 2,
		Magnifier = 3,
		Light = 4,
		Trigger = 5,
		Furniture = 6,
		Bipod = 7,
		Parts = 8,
		Magazine = 9,
		Suppressor = 10,
		Misc = 11,
		NumGearTypes = 12,
		Firearm = 99
	}

	private static bool sm_fSortByType = true;

	private eGearTypes m_eType;

	private cManufacturer m_Manufacturer;

	private string m_strPartNumber = "";

	private string m_strSerialNumber = "";

	private string m_strDescription = "";

	private string m_strNotes = "";

	private string m_strSource = "";

	private DateTime m_Date = DateTime.Today;

	private double m_dPrice;

	private double m_dTax;

	private double m_dShipping;

	private cGear m_Parent;

	private bool m_fIdentity;

	public string Description
	{
		get
		{
			return m_strDescription;
		}
		set
		{
			m_strDescription = value;
		}
	}

	public eGearTypes GearType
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

	public bool Identity => m_fIdentity;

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

	public string Notes
	{
		get
		{
			return m_strNotes;
		}
		set
		{
			m_strNotes = value;
		}
	}

	public cGear Parent
	{
		get
		{
			return m_Parent;
		}
		set
		{
			m_Parent = value;
		}
	}

	public string PartNumber
	{
		get
		{
			return m_strPartNumber;
		}
		set
		{
			m_strPartNumber = value;
		}
	}

	public DateTime PurchaseDate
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

	public double PurchasePrice
	{
		get
		{
			return m_dPrice;
		}
		set
		{
			m_dPrice = value;
		}
	}

	public string SerialNumber
	{
		get
		{
			return m_strSerialNumber;
		}
		set
		{
			m_strSerialNumber = value;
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

	public static bool SortByType
	{
		get
		{
			return sm_fSortByType;
		}
		set
		{
			sm_fSortByType = value;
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

	public virtual string CSVLineHeaderExtension => "";

	public virtual string CSVLine
	{
		get
		{
			string text = GearTypeString(m_eType);
			text += ",";
			text += m_Manufacturer.ToString();
			text += ",";
			text += m_strPartNumber;
			text += ",";
			text += m_strSerialNumber;
			text += ",";
			text += m_strDescription;
			text += ",";
			text += m_strSource;
			text += ",";
			text += m_Date.ToShortDateString();
			text += ",";
			text += m_dPrice;
			text += ",";
			text += m_dTax;
			text += ",";
			text += m_dShipping;
			if (m_eType == eGearTypes.Scope)
			{
				text += (this as cScope).CSVLineExtension;
			}
			text += ",";
			return text + m_strNotes;
		}
	}

	public virtual string CSVLineExtension => "";

	public virtual string CSVGearLineHeader
	{
		get
		{
			string text = "Gear Type,Manufacturer,Part Number,Serial Number,Description,Acquired From,Purchase Date,Purchase Price,Tax,Shipping";
			if (m_eType == eGearTypes.Scope)
			{
				text += (this as cScope).CSVLineHeaderExtension;
			}
			return text + ",Notes";
		}
	}

	public cGear(eGearTypes eType, bool fIdentity = false)
	{
		m_eType = eType;
		m_fIdentity = fIdentity;
		SetDefaultDescription();
	}

	public cGear(cGear Gear)
	{
		Copy(Gear);
		if (string.IsNullOrEmpty(m_strDescription))
		{
			SetDefaultDescription();
		}
	}

	public int Append(cGear Gear, bool fCountOnly = false)
	{
		int num = 0;
		if (string.IsNullOrEmpty(m_strDescription) && !string.IsNullOrEmpty(Gear.m_strDescription))
		{
			if (!fCountOnly)
			{
				m_strDescription = Gear.m_strDescription;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strNotes) && !string.IsNullOrEmpty(Gear.m_strNotes))
		{
			if (!fCountOnly)
			{
				m_strNotes = Gear.m_strNotes;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strSource) && !string.IsNullOrEmpty(Gear.m_strSource))
		{
			if (!fCountOnly)
			{
				m_strSource = Gear.m_strSource;
			}
			num++;
		}
		if (m_dPrice == 0.0 && Gear.m_dPrice != 0.0)
		{
			if (!fCountOnly)
			{
				m_dPrice = Gear.m_dPrice;
			}
			num++;
		}
		if (m_dTax == 0.0 && Gear.m_dTax != 0.0)
		{
			if (!fCountOnly)
			{
				m_dTax = Gear.m_dTax;
			}
			num++;
		}
		if (m_dShipping == 0.0 && Gear.m_dShipping != 0.0)
		{
			if (!fCountOnly)
			{
				m_dShipping = Gear.m_dShipping;
			}
			num++;
		}
		return num;
	}

	public static int Comparer(cGear Gear1, cGear Gear2)
	{
		if (Gear1 == null)
		{
			if (Gear2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Gear2 == null)
		{
			return 1;
		}
		return Gear1.CompareTo(Gear2);
	}

	public virtual int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		int num = 0;
		cGear cGear2 = (cGear)obj;
		if (sm_fSortByType)
		{
			num = m_eType.CompareTo(cGear2.m_eType);
		}
		if (num == 0)
		{
			num = ((m_Manufacturer != null) ? m_Manufacturer.CompareTo(cGear2.m_Manufacturer) : ((cGear2.m_Manufacturer != null) ? (-1) : 0));
			if (num == 0)
			{
				num = cDataFiles.ComparePartNumbers(m_strPartNumber, cGear2.PartNumber);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(m_strSerialNumber, cGear2.SerialNumber);
				}
			}
		}
		return num;
	}

	public virtual void Copy(cGear Gear)
	{
		Copy((cPrintObject)Gear);
		m_eType = Gear.m_eType;
		m_Manufacturer = Gear.m_Manufacturer;
		m_strPartNumber = Gear.m_strPartNumber;
		m_strSerialNumber = Gear.m_strSerialNumber;
		m_strDescription = Gear.m_strDescription;
		m_strNotes = Gear.m_strNotes;
		m_strSource = Gear.m_strSource;
		m_Date = Gear.PurchaseDate;
		m_dPrice = Gear.m_dPrice;
		m_dTax = Gear.m_dTax;
		m_dShipping = Gear.m_dShipping;
	}

	public static eGearTypes GearTypeFromString(string strType)
	{
		return strType switch
		{
			"Firearm" => eGearTypes.Firearm, 
			"Scope" => eGearTypes.Scope, 
			"Laser" => eGearTypes.Laser, 
			"Red Dot" => eGearTypes.RedDot, 
			"Magnifier" => eGearTypes.Magnifier, 
			"Light" => eGearTypes.Light, 
			"Trigger" => eGearTypes.Trigger, 
			"Furniture" => eGearTypes.Furniture, 
			"Bipod/Monopod" => eGearTypes.Bipod, 
			"Firearm Parts" => eGearTypes.Parts, 
			"Magazine" => eGearTypes.Magazine, 
			"Suppressor" => eGearTypes.Suppressor, 
			_ => eGearTypes.Misc, 
		};
	}

	public static string GearTypeString(cGear Gear)
	{
		return GearTypeString(Gear.GearType);
	}

	public static string GearTypeString(eGearTypes eGearType)
	{
		return eGearType switch
		{
			eGearTypes.Firearm => "Firearm", 
			eGearTypes.Scope => "Scope", 
			eGearTypes.Laser => "Laser", 
			eGearTypes.RedDot => "Red Dot", 
			eGearTypes.Magnifier => "Magnifier", 
			eGearTypes.Light => "Light", 
			eGearTypes.Trigger => "Trigger", 
			eGearTypes.Furniture => "Furniture", 
			eGearTypes.Bipod => "Bipod/Monopod", 
			eGearTypes.Parts => "Firearm Parts", 
			eGearTypes.Magazine => "Magazine", 
			eGearTypes.Suppressor => "Suppressor", 
			_ => "Other", 
		};
	}

	public static cGear CreateGearObject(eGearTypes eType)
	{
		return eType switch
		{
			eGearTypes.Light => new cLight(),
			eGearTypes.Magnifier => new cMagnifier(),
			eGearTypes.RedDot => new cRedDot(),
			eGearTypes.Scope => new cScope(),
			_ => new cGear(eType),
		};
	}

	public virtual bool ResolveIdentities(cDataFiles Datafiles)
	{
		return false;
	}

	public virtual void SetDefaultDescription()
	{
		m_strDescription = GearTypeString(m_eType);
	}

	public virtual bool Firearm(cFirearm Firearm)
	{
		if (Firearm == null || Parent == null)
		{
			return false;
		}
		if (CompareTo(Firearm) == 0)
		{
			m_Parent = Firearm;
			return true;
		}
		return false;
	}

	public virtual bool Synch(cGear Gear)
	{
		if (Gear == null || Parent == null)
		{
			return false;
		}
		if (CompareTo(Gear) == 0)
		{
			m_Parent = Gear;
			return true;
		}
		return false;
	}

	public virtual bool Synch(cManufacturer Manufacturer)
	{
		if (Manufacturer == null)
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

	public virtual bool Validate(bool fIdentityOK = false)
	{
		if (Manufacturer == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(m_strPartNumber))
		{
			return false;
		}
		if (fIdentityOK && Identity)
		{
			return true;
		}
		if (Identity)
		{
			return false;
		}
		if (m_eType == eGearTypes.Firearm && (string.IsNullOrEmpty(m_strSerialNumber) || string.IsNullOrEmpty(m_strDescription)))
		{
			return false;
		}
		return true;
	}

	public virtual void Export(cRWXMLDocument XMLDocument, XmlElement XMLThisElement, bool fIdentityOnly = false)
	{
		if (XMLDocument != null && XMLThisElement != null)
		{
			XMLDocument.CreateElement("GearType", GearTypeString(m_eType), XMLThisElement);
			XMLDocument.CreateElement("Manufacturer", m_Manufacturer.Name, XMLThisElement);
			XMLDocument.CreateElement("PartNumber", m_strPartNumber, XMLThisElement);
			XMLDocument.CreateElement("SerialNumber", m_strSerialNumber, XMLThisElement);
			if (!fIdentityOnly)
			{
				XMLDocument.CreateElement("Description", m_strDescription, XMLThisElement);
				XMLDocument.CreateElement("AcquiredFrom", m_strSource, XMLThisElement);
				XMLDocument.CreateElement("PurchaseDate", m_Date, XMLThisElement);
				XMLDocument.CreateElement("Price", m_dPrice, XMLThisElement);
				XMLDocument.CreateElement("Tax", m_dTax, XMLThisElement);
				XMLDocument.CreateElement("Shipping", m_dShipping, XMLThisElement);
				XMLDocument.CreateElement("Notes", m_strNotes, XMLThisElement);
			}
		}
	}

	public virtual bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "GearType":
				m_eType = GearTypeFromString(xmlNode.InnerText);
				break;
			case "Manufacturer":
				Manufacturer = DataFiles.GetManufacturerByName(xmlNode.FirstChild.Value);
				if (Manufacturer == null && !string.IsNullOrWhiteSpace(xmlNode.FirstChild.Value))
				{
					Manufacturer = new cManufacturer
					{
						Name = xmlNode.FirstChild.Value
					};
				}
				break;
			case "PartNumber":
			case "Model":
				m_strPartNumber = xmlNode.FirstChild.Value;
				break;
			case "SerialNumber":
				m_strSerialNumber = xmlNode.FirstChild.Value;
				break;
			case "Description":
				m_strDescription = xmlNode.FirstChild.Value;
				break;
			case "AcquiredFrom":
			case "Source":
				m_strSource = xmlNode.FirstChild.Value;
				break;
			case "PurchaseDate":
			case "DatePurchased":
				DateTime.TryParse(xmlNode.FirstChild.Value, out m_Date);
				break;
			case "PurchasePrice":
			case "Price":
			case "Cost":
				double.TryParse(xmlNode.FirstChild.Value, out m_dPrice);
				break;
			case "Tax":
				XMLDocument.Import(xmlNode, out m_dTax);
				break;
			case "Shipping":
				XMLDocument.Import(xmlNode, out m_dShipping);
				break;
			case "Notes":
				m_strNotes = xmlNode.FirstChild.Value;
				break;
			}
		}
		return Validate();
	}
}
