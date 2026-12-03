using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cTool : cPrintObject, IComparable
{
	public enum eToolTypes
	{
		Press,
		PressAccessory,
		Die,
		DieAccessory,
		PowderTool,
		CasePrepTool,
		MeasurementTool,
		BulletCasting,
		Gunsmithing,
		Book,
		Other,
		NumToolTypes
	}

	private const string cm_strPress = "Press";

	private const string cm_strPressAccessory = "Press Accessory";

	private const string cm_strDie = "Die";

	private const string cm_strDieAccessory = "Die Accessory";

	private const string cm_strPowderTool = "Powder Tool";

	private const string cm_strCasePrepTool = "Case Prep Tool";

	private const string cm_strMeasurementTool = "Measurement Tool";

	private const string cm_strBulletCasting = "Bullet Casting";

	private const string cm_strGunsmithing = "Gunsmithing";

	private const string cm_strBook = "Book";

	private const string cm_strMisc = "Other";

	private static bool sm_fSortByType = true;

	private eToolTypes m_eType = eToolTypes.Other;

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

	public eToolTypes ToolType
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

	public virtual string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(ToolTypeString(m_eType) + ",", m_Manufacturer.ToString()), ","), m_strPartNumber), ","), m_strSerialNumber), ","), m_strDescription), ","), m_strSource), ","), m_Date.ToShortDateString()), ","), m_dPrice.ToString()), ","), m_dTax.ToString()), ","), m_dShipping.ToString()), ","), m_strNotes);

	public virtual string CSVLineExtension => "";

	public virtual string CSVToolLineHeader => "Tool Type,Manufacturer,Part Number,Serial Number,Description,Acquired From,Purchase Date,Purchase Price,Tax,Shipping" + ",Notes";

	public cTool(eToolTypes eType)
	{
		m_eType = eType;
	}

	public cTool(cTool Gear)
	{
		Copy(Gear);
	}

	public int Append(cTool Tool, bool fCountOnly = false)
	{
		int num = 0;
		if (string.IsNullOrEmpty(m_strDescription) && !string.IsNullOrEmpty(Tool.m_strDescription))
		{
			if (!fCountOnly)
			{
				m_strDescription = Tool.m_strDescription;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strSerialNumber) && !string.IsNullOrEmpty(Tool.m_strSerialNumber))
		{
			if (!fCountOnly)
			{
				m_strSerialNumber = Tool.m_strSerialNumber;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strNotes) && !string.IsNullOrEmpty(Tool.m_strNotes))
		{
			if (!fCountOnly)
			{
				m_strNotes = Tool.m_strNotes;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strSource) && !string.IsNullOrEmpty(Tool.m_strSource))
		{
			if (!fCountOnly)
			{
				m_strSource = Tool.m_strSource;
			}
			num++;
		}
		if (m_dPrice == 0.0 && Tool.m_dPrice != 0.0)
		{
			if (!fCountOnly)
			{
				m_dPrice = Tool.m_dPrice;
			}
			num++;
		}
		if (m_dTax == 0.0 && Tool.m_dTax != 0.0)
		{
			if (!fCountOnly)
			{
				m_dTax = Tool.m_dTax;
			}
			num++;
		}
		if (m_dShipping == 0.0 && Tool.m_dShipping != 0.0)
		{
			if (!fCountOnly)
			{
				m_dShipping = Tool.m_dShipping;
			}
			num++;
		}
		return num;
	}

	public static int Comparer(cTool Tool1, cTool Tool2)
	{
		if (Tool1 == null)
		{
			if (Tool2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Tool2 == null)
		{
			return 1;
		}
		return Tool1.CompareTo(Tool2);
	}

	public virtual int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		int num = 0;
		cTool cTool2 = (cTool)obj;
		if (sm_fSortByType)
		{
			num = m_eType.CompareTo(cTool2.m_eType);
		}
		if (num == 0)
		{
			num = ((m_Manufacturer != null) ? m_Manufacturer.CompareTo(cTool2.m_Manufacturer) : ((cTool2.m_Manufacturer != null) ? (-1) : 0));
			if (num == 0)
			{
				num = cDataFiles.ComparePartNumbers(m_strPartNumber, cTool2.PartNumber);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(m_strSerialNumber, cTool2.SerialNumber);
				}
			}
		}
		return num;
	}

	public virtual void Copy(cTool Tool)
	{
		m_eType = Tool.m_eType;
		m_Manufacturer = Tool.m_Manufacturer;
		m_strPartNumber = Tool.m_strPartNumber;
		m_strSerialNumber = Tool.m_strSerialNumber;
		m_strDescription = Tool.m_strDescription;
		m_strNotes = Tool.m_strNotes;
		m_strSource = Tool.m_strSource;
		m_Date = Tool.PurchaseDate;
		m_dPrice = Tool.m_dPrice;
		m_dTax = Tool.m_dTax;
		m_dShipping = Tool.m_dShipping;
	}

	public static eToolTypes ToolTypeFromString(string strType)
	{
		return strType switch
		{
			"Press" => eToolTypes.Press, 
			"Press Accessory" => eToolTypes.PressAccessory, 
			"Die" => eToolTypes.Die, 
			"Die Accessory" => eToolTypes.DieAccessory, 
			"Powder Tool" => eToolTypes.PowderTool, 
			"Case Prep Tool" => eToolTypes.CasePrepTool, 
			"Measurement Tool" => eToolTypes.MeasurementTool, 
			"Bullet Casting" => eToolTypes.BulletCasting, 
			"Gunsmithing" => eToolTypes.Gunsmithing, 
			"Book" => eToolTypes.Book, 
			_ => eToolTypes.Other, 
		};
	}

	public static string ToolTypeString(cTool Tool)
	{
		return ToolTypeString(Tool.ToolType);
	}

	public static string ToolTypeString(eToolTypes eToolType)
	{
		return eToolType switch
		{
			eToolTypes.Press => "Press", 
			eToolTypes.PressAccessory => "Press Accessory", 
			eToolTypes.Die => "Die", 
			eToolTypes.DieAccessory => "Die Accessory", 
			eToolTypes.PowderTool => "Powder Tool", 
			eToolTypes.CasePrepTool => "Case Prep Tool", 
			eToolTypes.MeasurementTool => "Measurement Tool", 
			eToolTypes.BulletCasting => "Bullet Casting", 
			eToolTypes.Gunsmithing => "Gunsmithing", 
			eToolTypes.Book => "Book", 
			_ => "Other", 
		};
	}

	public virtual bool ResolveIdentities(cDataFiles Datafiles)
	{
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
		if (string.IsNullOrEmpty(m_strDescription))
		{
			return false;
		}
		return true;
	}

	public virtual void Export(cRWXMLDocument XMLDocument, XmlElement XMLThisElement, bool fIdentityOnly = false)
	{
		if (XMLDocument != null && XMLThisElement != null)
		{
			XMLDocument.CreateElement("ToolType", ToolTypeString(m_eType), XMLThisElement);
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
			case "ToolType":
				m_eType = ToolTypeFromString(xmlNode.InnerText);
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
