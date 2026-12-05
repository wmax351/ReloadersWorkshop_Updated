using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cManufacturer : IComparable
{
	private string m_strName = "";

	[System.Runtime.Serialization.OptionalField]
	private string m_strShortName;

	public string ShortName { get => m_strShortName ?? ""; set => m_strShortName = value?.Trim() ?? ""; }

	public string DisplayName(bool UseShortNames) => UseShortNames && !string.IsNullOrWhiteSpace(ShortName) ? ShortName : Name;

	private string m_strWebsite = "";

	private bool m_fWebsiteVisited;

	private bool m_fBullets;

	private bool m_fPrimers;

	private bool m_fCases;

	private bool m_fPowder;

	private bool m_fAmmo;

	private bool m_fBulletMolds;

	private string m_strHeadStamp = "";

	private bool m_fHandguns;

	private bool m_fRifles;

	private bool m_fShotguns;

	private bool m_fScopes;

	private bool m_fLasers;

	private bool m_fRedDots;

	private bool m_fMagnifiers;

	private bool m_fLights;

	private bool m_fTriggers;

	private bool m_fFurniture;

	private bool m_fBipods;

	private bool m_fMagazines;

	private bool m_fSuppressors;

	private bool m_fParts;

	private bool m_fMisc;

	private bool m_fTools;

	private bool m_fEquipment;

	public string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat($"{m_strName},{m_strWebsite}" + (m_fBullets ? ",Yes" : ",-"), m_fPowder ? ",Yes" : ",-"), m_fPrimers ? ",Yes" : ",-"), m_fCases ? ",Yes" : ",-"), m_fAmmo ? ",Yes" : ",-"), m_fBulletMolds ? ",Yes" : ",-"), ","), m_strHeadStamp), m_fHandguns ? ",Yes" : ",-"), m_fRifles ? ",Yes" : ",-"), m_fShotguns ? ",Yes" : ",-"), m_fTools ? ",Yes" : ",-"), m_fScopes ? ",Yes" : ",-"), m_fLasers ? ",Yes" : ",-"), m_fRedDots ? ",Yes" : ",-"), m_fMagazines ? ",Yes" : ",-"), m_fMagnifiers ? ",Yes" : ",-"), m_fLights ? ",Yes" : ",-"), m_fSuppressors ? ",Yes" : ",-"), m_fTriggers ? ",Yes" : ",-"), m_fFurniture ? ",Yes" : ",-"), m_fBipods ? ",Yes" : ",-"), m_fParts ? ",Yes" : ",-"), m_fMisc ? ",Yes" : ",-");

	public static string CSVLineHeader => "Name,Website,Bullets,Powder,Primers,Cases,Ammo,Bullet Molds,Head Stamp,Handguns,Rifles,Shotguns, Tools, Scopes,Lasers,Red Dots,Magnifiers,Lights,Triggers,Furniture,Bipods,Magazines,Suppressors,Firearm Parts,Other";

	public static string ExportName => "Manufacturer";

	public bool Ammo
	{
		get
		{
			return m_fAmmo;
		}
		set
		{
			m_fAmmo = value;
		}
	}

	public bool Parts
	{
		get
		{
			return m_fParts;
		}
		set
		{
			m_fParts = value;
		}
	}

	public bool Bipods
	{
		get
		{
			return m_fBipods;
		}
		set
		{
			m_fBipods = value;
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
		}
	}

	public bool BulletMolds
	{
		get
		{
			return m_fBulletMolds;
		}
		set
		{
			m_fBulletMolds = value;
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
		}
	}

	public bool Equipment
	{
		get
		{
			return m_fEquipment;
		}
		set
		{
			m_fEquipment = value;
		}
	}

	public bool Furniture
	{
		get
		{
			return m_fFurniture;
		}
		set
		{
			m_fFurniture = value;
		}
	}

	public bool Handguns
	{
		get
		{
			return m_fHandguns;
		}
		set
		{
			m_fHandguns = value;
		}
	}

	public string HeadStamp
	{
		get
		{
			return m_strHeadStamp;
		}
		set
		{
			m_strHeadStamp = value;
		}
	}

	public bool Lasers
	{
		get
		{
			return m_fLasers;
		}
		set
		{
			m_fLasers = value;
		}
	}

	public bool Lights
	{
		get
		{
			return m_fLights;
		}
		set
		{
			m_fLights = value;
		}
	}

	public bool Magazines
	{
		get
		{
			return m_fMagazines;
		}
		set
		{
			m_fMagazines = value;
		}
	}

	public bool Magnifiers
	{
		get
		{
			return m_fMagnifiers;
		}
		set
		{
			m_fMagnifiers = value;
		}
	}

	public bool Misc
	{
		get
		{
			return m_fMisc;
		}
		set
		{
			m_fMisc = value;
		}
	}

	public string Name
	{
		get
		{
			return m_strName;
		}
		set
		{
			m_strName = value;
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
		}
	}

	public bool RedDots
	{
		get
		{
			return m_fRedDots;
		}
		set
		{
			m_fRedDots = value;
		}
	}

	public bool Rifles
	{
		get
		{
			return m_fRifles;
		}
		set
		{
			m_fRifles = value;
		}
	}

	public bool Scopes
	{
		get
		{
			return m_fScopes;
		}
		set
		{
			m_fScopes = value;
		}
	}

	public bool Shotguns
	{
		get
		{
			return m_fShotguns;
		}
		set
		{
			m_fShotguns = value;
		}
	}

	public bool Suppressors
	{
		get
		{
			return m_fSuppressors;
		}
		set
		{
			m_fSuppressors = value;
		}
	}

	public bool Tools
	{
		get
		{
			return m_fTools;
		}
		set
		{
			m_fTools = value;
		}
	}

	public bool Triggers
	{
		get
		{
			return m_fTriggers;
		}
		set
		{
			m_fTriggers = value;
		}
	}

	public string Website
	{
		get
		{
			return m_strWebsite;
		}
		set
		{
			m_strWebsite = value;
		}
	}

	public bool WebSiteVisited
	{
		get
		{
			return m_fWebsiteVisited;
		}
		set
		{
			m_fWebsiteVisited = value;
		}
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		XmlElement xmlElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		XMLDocument.CreateElement("Name", m_strName, xmlElement);
		XMLDocument.CreateElement("ShortName", ShortName, xmlElement);
		XMLDocument.CreateElement("Website", m_strWebsite, xmlElement);
		XMLDocument.CreateElement("HeadStamp", m_strHeadStamp, xmlElement);
		XMLDocument.CreateElement("Ammo", m_fAmmo, xmlElement);
		XMLDocument.CreateElement("Bipods", m_fBipods, xmlElement);
		XMLDocument.CreateElement("Bullets", m_fBullets, xmlElement);
		XMLDocument.CreateElement("BulletMolds", m_fBulletMolds, xmlElement);
		XMLDocument.CreateElement("Cases", m_fCases, xmlElement);
		XMLDocument.CreateElement("FirearmParts", m_fParts, xmlElement);
		XMLDocument.CreateElement("Furniture", m_fFurniture, xmlElement);
		XMLDocument.CreateElement("Handguns", m_fHandguns, xmlElement);
		XMLDocument.CreateElement("Lasers", m_fLasers, xmlElement);
		XMLDocument.CreateElement("Lights", m_fLights, xmlElement);
		XMLDocument.CreateElement("Magazines", m_fMagazines, xmlElement);
		XMLDocument.CreateElement("Magnifiers", m_fMagnifiers, xmlElement);
		XMLDocument.CreateElement("Other", m_fMisc, xmlElement);
		XMLDocument.CreateElement("Powders", m_fPowder, xmlElement);
		XMLDocument.CreateElement("Primers", m_fPrimers, xmlElement);
		XMLDocument.CreateElement("RedDots", m_fRedDots, xmlElement);
		XMLDocument.CreateElement("Rifles", m_fRifles, xmlElement);
		XMLDocument.CreateElement("Scopes", m_fScopes, xmlElement);
		XMLDocument.CreateElement("Shotguns", m_fShotguns, xmlElement);
		XMLDocument.CreateElement("Suppressors", m_fSuppressors, xmlElement);
		XMLDocument.CreateElement("Tools", m_fTools, xmlElement);
		XMLDocument.CreateElement("Triggers", m_fTriggers, xmlElement);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "Name":
				XMLDocument.Import(xmlNode, out m_strName);
				break;
			case "ShortName":
				XMLDocument.Import(xmlNode, out m_strShortName);
				break;
			case "Website":
				XMLDocument.Import(xmlNode, out m_strWebsite);
				break;
			case "Bullets":
				XMLDocument.Import(xmlNode, out m_fBullets);
				break;
			case "Powders":
				XMLDocument.Import(xmlNode, out m_fPowder);
				break;
			case "Primers":
				XMLDocument.Import(xmlNode, out m_fPrimers);
				break;
			case "Cases":
				XMLDocument.Import(xmlNode, out m_fCases);
				break;
			case "BulletMolds":
				XMLDocument.Import(xmlNode, out m_fBulletMolds);
				break;
			case "HeadStamp":
				XMLDocument.Import(xmlNode, out m_strHeadStamp);
				break;
			case "Ammo":
				XMLDocument.Import(xmlNode, out m_fAmmo);
				break;
			case "Handguns":
				XMLDocument.Import(xmlNode, out m_fHandguns);
				break;
			case "Rifles":
				XMLDocument.Import(xmlNode, out m_fRifles);
				break;
			case "Shotguns":
				XMLDocument.Import(xmlNode, out m_fShotguns);
				break;
			case "Tools":
				XMLDocument.Import(xmlNode, out m_fTools);
				break;
			case "Scopes":
				XMLDocument.Import(xmlNode, out m_fScopes);
				break;
			case "Lasers":
				XMLDocument.Import(xmlNode, out m_fLasers);
				break;
			case "RedDots":
				XMLDocument.Import(xmlNode, out m_fRedDots);
				break;
			case "Magazines":
				XMLDocument.Import(xmlNode, out m_fMagazines);
				break;
			case "Magnifiers":
				XMLDocument.Import(xmlNode, out m_fMagnifiers);
				break;
			case "Lights":
				XMLDocument.Import(xmlNode, out m_fLights);
				break;
			case "Suppressors":
				XMLDocument.Import(xmlNode, out m_fSuppressors);
				break;
			case "Triggers":
				XMLDocument.Import(xmlNode, out m_fTriggers);
				break;
			case "Furniture":
			case "Stocks":
				XMLDocument.Import(xmlNode, out m_fFurniture);
				break;
			case "Bipods":
				XMLDocument.Import(xmlNode, out m_fBipods);
				break;
			case "FirearmParts":
				XMLDocument.Import(xmlNode, out m_fParts);
				break;
			case "Other":
				XMLDocument.Import(xmlNode, out m_fMisc);
				break;
			}
		}
		return Validate();
	}

	public cManufacturer()
	{
	}

	public cManufacturer(cManufacturer Manufacturer)
	{
		Copy(Manufacturer);
	}

	public int Append(cManufacturer Manufacturer, bool fCountOnly = false)
	{
		int num = 0;
		if (string.IsNullOrWhiteSpace(ShortName) && !string.IsNullOrWhiteSpace(Manufacturer.ShortName))
		{
			if (!fCountOnly) ShortName = Manufacturer.ShortName;
			num++;
		}
		if (string.IsNullOrEmpty(m_strWebsite) && !string.IsNullOrEmpty(Manufacturer.m_strWebsite))
		{
			if (!fCountOnly)
			{
				m_strWebsite = Manufacturer.m_strWebsite;
				m_fWebsiteVisited = false;
			}
			num++;
		}
		if (!m_fAmmo && Manufacturer.m_fAmmo)
		{
			if (!fCountOnly)
			{
				m_fAmmo = Manufacturer.m_fAmmo;
			}
			num++;
		}
		if (!m_fBullets && Manufacturer.m_fBullets)
		{
			if (!fCountOnly)
			{
				m_fBullets = Manufacturer.m_fBullets;
			}
			num++;
		}
		if (!m_fCases && Manufacturer.m_fCases)
		{
			if (!fCountOnly)
			{
				m_fCases = Manufacturer.m_fCases;
			}
			num++;
		}
		if (!m_fPowder && Manufacturer.m_fPowder)
		{
			if (!fCountOnly)
			{
				m_fPowder = Manufacturer.m_fPowder;
			}
			num++;
		}
		if (!m_fPrimers && Manufacturer.m_fPrimers)
		{
			if (!fCountOnly)
			{
				m_fPrimers = Manufacturer.m_fPrimers;
			}
			num++;
		}
		if (!m_fBulletMolds && Manufacturer.m_fBulletMolds)
		{
			if (!fCountOnly)
			{
				m_fBulletMolds = Manufacturer.m_fBulletMolds;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strHeadStamp) && !string.IsNullOrEmpty(Manufacturer.m_strHeadStamp))
		{
			if (!fCountOnly)
			{
				m_strHeadStamp = Manufacturer.m_strHeadStamp;
			}
			num++;
		}
		if (!m_fHandguns && Manufacturer.m_fHandguns)
		{
			if (!fCountOnly)
			{
				m_fHandguns = Manufacturer.m_fHandguns;
			}
			num++;
		}
		if (!m_fRifles && Manufacturer.m_fRifles)
		{
			if (!fCountOnly)
			{
				m_fRifles = Manufacturer.m_fRifles;
			}
			num++;
		}
		if (!m_fShotguns && Manufacturer.m_fShotguns)
		{
			if (!fCountOnly)
			{
				m_fShotguns = Manufacturer.m_fShotguns;
			}
			num++;
		}
		if (!m_fScopes && Manufacturer.m_fScopes)
		{
			if (!fCountOnly)
			{
				m_fScopes = Manufacturer.m_fScopes;
			}
			num++;
		}
		if (!m_fLasers && Manufacturer.m_fLasers)
		{
			if (!fCountOnly)
			{
				m_fLasers = Manufacturer.m_fLasers;
			}
			num++;
		}
		if (!m_fRedDots && Manufacturer.m_fRedDots)
		{
			if (!fCountOnly)
			{
				m_fRedDots = Manufacturer.m_fRedDots;
			}
			num++;
		}
		if (!m_fMagnifiers && Manufacturer.m_fMagnifiers)
		{
			if (!fCountOnly)
			{
				m_fMagnifiers = Manufacturer.m_fMagnifiers;
			}
			num++;
		}
		if (!m_fLights && Manufacturer.m_fLights)
		{
			if (!fCountOnly)
			{
				m_fLights = Manufacturer.m_fLights;
			}
			num++;
		}
		if (!m_fTriggers && Manufacturer.m_fTriggers)
		{
			if (!fCountOnly)
			{
				m_fTriggers = Manufacturer.m_fTriggers;
			}
			num++;
		}
		if (!m_fFurniture && Manufacturer.m_fFurniture)
		{
			if (!fCountOnly)
			{
				m_fFurniture = Manufacturer.m_fFurniture;
			}
			num++;
		}
		if (!m_fBipods && Manufacturer.m_fBipods)
		{
			if (!fCountOnly)
			{
				m_fBipods = Manufacturer.m_fBipods;
			}
			num++;
		}
		if (!m_fMagazines && Manufacturer.m_fMagazines)
		{
			if (!fCountOnly)
			{
				m_fMagazines = Manufacturer.m_fMagazines;
			}
			num++;
		}
		if (!m_fSuppressors && Manufacturer.m_fSuppressors)
		{
			if (!fCountOnly)
			{
				m_fSuppressors = Manufacturer.m_fSuppressors;
			}
			num++;
		}
		if (!m_fParts && Manufacturer.m_fParts)
		{
			if (!fCountOnly)
			{
				m_fParts = Manufacturer.m_fParts;
			}
			num++;
		}
		if (!m_fMisc && Manufacturer.m_fMisc)
		{
			if (!fCountOnly)
			{
				m_fMisc = Manufacturer.m_fMisc;
			}
			num++;
		}
		return num;
	}

	public static int Comparer(cManufacturer Manufacturer1, cManufacturer Manufacturer2)
	{
		if (Manufacturer1 == null)
		{
			if (Manufacturer2 != null)
			{
				return -1;
			}
			return 0;
		}
		return Manufacturer1.CompareTo(Manufacturer2);
	}

	public int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		cManufacturer cManufacturer2 = (cManufacturer)obj;
		return Name.ToUpper().CompareTo(cManufacturer2.Name.ToUpper());
	}

	public void Copy(cManufacturer Manufacturer)
	{
		m_strName = Manufacturer.m_strName;
		m_strShortName = Manufacturer.m_strShortName;
		m_strWebsite = Manufacturer.m_strWebsite;
		m_fWebsiteVisited = Manufacturer.m_fWebsiteVisited;
		m_fAmmo = Manufacturer.m_fAmmo;
		m_fBullets = Manufacturer.m_fBullets;
		m_fCases = Manufacturer.m_fCases;
		m_fPowder = Manufacturer.m_fPowder;
		m_fPrimers = Manufacturer.m_fPrimers;
		m_fBulletMolds = Manufacturer.m_fBulletMolds;
		m_strHeadStamp = Manufacturer.m_strHeadStamp;
		m_fHandguns = Manufacturer.m_fHandguns;
		m_fRifles = Manufacturer.m_fRifles;
		m_fShotguns = Manufacturer.m_fShotguns;
		m_fTools = Manufacturer.m_fTools;
		m_fScopes = Manufacturer.m_fScopes;
		m_fLasers = Manufacturer.m_fLasers;
		m_fRedDots = Manufacturer.m_fRedDots;
		m_fMagnifiers = Manufacturer.m_fMagnifiers;
		m_fLights = Manufacturer.m_fLights;
		m_fTriggers = Manufacturer.m_fTriggers;
		m_fFurniture = Manufacturer.m_fFurniture;
		m_fBipods = Manufacturer.m_fBipods;
		m_fMagazines = Manufacturer.m_fMagazines;
		m_fSuppressors = Manufacturer.m_fSuppressors;
		m_fParts = Manufacturer.m_fParts;
		m_fMisc = Manufacturer.m_fMisc;
	}

	public bool HasGear(cGear.eGearTypes eType)
	{
		return eType switch
		{
			cGear.eGearTypes.Scope => m_fScopes, 
			cGear.eGearTypes.Laser => m_fLasers, 
			cGear.eGearTypes.RedDot => m_fRedDots, 
			cGear.eGearTypes.Magnifier => m_fMagnifiers, 
			cGear.eGearTypes.Light => m_fLights, 
			cGear.eGearTypes.Trigger => m_fTriggers, 
			cGear.eGearTypes.Furniture => m_fFurniture, 
			cGear.eGearTypes.Bipod => m_fBipods, 
			cGear.eGearTypes.Magazine => m_fMagazines, 
			cGear.eGearTypes.Suppressor => m_fSuppressors, 
			cGear.eGearTypes.Parts => m_fParts, 
			_ => m_fMisc, 
		};
	}

	public override string ToString()
	{
		return m_strName;
	}

	public bool Validate()
	{
		if (string.IsNullOrEmpty(m_strName))
		{
			return false;
		}
		if (m_fCases && string.IsNullOrEmpty(m_strHeadStamp))
		{
			return false;
		}
		if (!m_fAmmo && !m_fBipods && !m_fBulletMolds && !m_fBullets && !m_fCases && !m_fFurniture && !m_fHandguns && !m_fLasers && !m_fLights && !m_fMagnifiers && !m_fMisc && !m_fParts && !m_fPowder && !m_fPrimers && !m_fRedDots && !m_fRifles && !m_fScopes && !m_fShotguns && !m_fTriggers && !m_fMagazines && !m_fSuppressors)
		{
			return false;
		}
		return true;
	}
}
