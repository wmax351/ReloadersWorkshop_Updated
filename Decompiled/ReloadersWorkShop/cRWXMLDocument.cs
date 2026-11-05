using System;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace ReloadersWorkShop;

public class cRWXMLDocument : cXMLDocument
{
	private string m_strFilePath;

	private cDataFiles m_DataFiles;

	private bool m_fFullDataDump = true;

	private bool m_fContainsPreferences;

	private bool m_fTrackInventory;

	private bool m_fIncludeManufacturers = true;

	private bool m_fIncludeCalibers = true;

	private bool m_fIncludeFirearms = true;

	private bool m_fIncludeAmmo = true;

	private bool m_fIncludeBullets = true;

	private bool m_fIncludeCases = true;

	private bool m_fIncludePowders = true;

	private bool m_fIncludePrimers = true;

	private bool m_fIncludeLoads = true;

	private bool m_fIncludeBatches = true;

	private bool m_fIncludeParts = true;

	private int m_nAccessoryCount;

	private int m_nAccessoryNewCount;

	private int m_nAccessoryUpdateCount;

	private int m_nAmmoCount;

	private int m_nAmmoNewCount;

	private int m_nAmmoUpdateCount;

	private int m_nAmmoTestCount;

	private int m_nAmmoTestNewCount;

	private int m_nAmmoTestUpdateCount;

	private int m_nBulletCount;

	private int m_nBulletNewCount;

	private int m_nBulletUpdateCount;

	private int m_nBulletCaliberCount;

	private int m_nBulletCaliberNewCount;

	private int m_nBulletCaliberUpdateCount;

	private int m_nCaliberCount;

	private int m_nCaliberNewCount;

	private int m_nCaliberUpdateCount;

	private int m_nCaseCount;

	private int m_nCaseNewCount;

	private int m_nCaseUpdateCount;

	private int m_nFirearmCount;

	private int m_nFirearmNewCount;

	private int m_nFirearmUpdateCount;

	private int m_nFirearmCaliberCount;

	private int m_nFirearmCaliberNewCount;

	private int m_nFirearmCaliberUpdateCount;

	private int m_nFirearmBulletCount;

	private int m_nFirearmBulletNewCount;

	private int m_nFirearmBulletUpdateCount;

	private int m_nManufacturerCount;

	private int m_nManufacturerNewCount;

	private int m_nManufacturerUpdateCount;

	private int m_nPowderCount;

	private int m_nPowderNewCount;

	private int m_nPowderUpdateCount;

	private int m_nPrimerCount;

	private int m_nPrimerNewCount;

	private int m_nPrimerUpdateCount;

	public int AccessoryCount => m_nAccessoryCount;

	public int AccessoryNewCount => m_nAccessoryNewCount;

	public int AccessoryUpdateCount => m_nAccessoryUpdateCount;

	public int AmmoCount => m_nAmmoCount;

	public int AmmoNewCount => m_nAmmoNewCount;

	public int AmmoTestCount => m_nAmmoTestCount;

	public int AmmoTestNewCount => m_nAmmoTestNewCount;

	public int AmmoTestUpdateCount => m_nAmmoTestUpdateCount;

	public int AmmoUpdateCount => m_nAmmoUpdateCount;

	public int BulletCount => m_nBulletCount;

	public int BulletNewCount => m_nBulletNewCount;

	public int BulletUpdateCount => m_nBulletUpdateCount;

	public int BulletCaliberCount => m_nBulletCaliberCount;

	public int BulletCaliberNewCount => m_nBulletCaliberNewCount;

	public int BulletCaliberUpdateCount => m_nBulletCaliberUpdateCount;

	public int CaliberCount => m_nCaliberCount;

	public int CaliberNewCount => m_nCaliberNewCount;

	public int CaliberUpdateCount => m_nCaliberUpdateCount;

	public int CaseCount => m_nCaseCount;

	public int CaseNewCount => m_nCaseNewCount;

	public int CaseUpdateCount => m_nCaseUpdateCount;

	public bool ContainsPreferences => m_fContainsPreferences;

	public string FileDescription
	{
		get
		{
			XmlNode xmlNode = FirstChild;
			string result = "";
			while (xmlNode != null)
			{
				if (xmlNode.Name == "Body")
				{
					xmlNode = xmlNode.FirstChild;
					if (xmlNode != null)
					{
						result = xmlNode.Value;
					}
					break;
				}
				xmlNode = xmlNode.NextSibling;
			}
			return result;
		}
	}

	public string FilePath => m_strFilePath;

	public int FirearmCount => m_nFirearmCount;

	public int FirearmNewCount => m_nFirearmNewCount;

	public int FirearmUpdateCount => m_nFirearmUpdateCount;

	public int FirearmBulletCount => m_nFirearmBulletCount;

	public int FirearmBulletNewCount => m_nFirearmBulletNewCount;

	public int FirearmBulletUpdateCount => m_nFirearmBulletUpdateCount;

	public int FirearmCaliberCount => m_nFirearmCaliberCount;

	public int FirearmCaliberNewCount => m_nFirearmCaliberNewCount;

	public int FirearmCaliberUpdateCount => m_nFirearmCaliberUpdateCount;

	public bool FullDataDump
	{
		get
		{
			return m_fFullDataDump;
		}
		set
		{
			m_fFullDataDump = value;
		}
	}

	public bool IncludeAmmo
	{
		get
		{
			return m_fIncludeAmmo;
		}
		set
		{
			m_fIncludeAmmo = value;
		}
	}

	public bool IncludeBatches
	{
		get
		{
			return m_fIncludeBatches;
		}
		set
		{
			m_fIncludeBatches = value;
		}
	}

	public bool IncludeBullets
	{
		get
		{
			return m_fIncludeBullets;
		}
		set
		{
			m_fIncludeBullets = value;
		}
	}

	public bool IncludeCalibers
	{
		get
		{
			return m_fIncludeCalibers;
		}
		set
		{
			m_fIncludeCalibers = value;
		}
	}

	public bool IncludeCases
	{
		get
		{
			return m_fIncludeCases;
		}
		set
		{
			m_fIncludeCases = value;
		}
	}

	public bool IncludeFirearms
	{
		get
		{
			return m_fIncludeFirearms;
		}
		set
		{
			m_fIncludeFirearms = value;
		}
	}

	public bool IncludeLoads
	{
		get
		{
			return m_fIncludeLoads;
		}
		set
		{
			m_fIncludeLoads = value;
		}
	}

	public bool IncludeManufacturers
	{
		get
		{
			return m_fIncludeManufacturers;
		}
		set
		{
			m_fIncludeManufacturers = value;
		}
	}

	public bool IncludeParts
	{
		get
		{
			return m_fIncludeParts;
		}
		set
		{
			m_fIncludeParts = value;
		}
	}

	public bool IncludePowders
	{
		get
		{
			return m_fIncludePowders;
		}
		set
		{
			m_fIncludePowders = value;
		}
	}

	public bool IncludePrimers
	{
		get
		{
			return m_fIncludePrimers;
		}
		set
		{
			m_fIncludePrimers = value;
		}
	}

	public int ManufacturerCount => m_nManufacturerCount;

	public int ManufacturerNewCount => m_nManufacturerNewCount;

	public int ManufacturerUpdateCount => m_nManufacturerUpdateCount;

	public int PowderCount => m_nPowderCount;

	public int PowderNewCount => m_nPowderNewCount;

	public int PowderUpdateCount => m_nPowderUpdateCount;

	public int PrimerCount => m_nPrimerCount;

	public int PrimerNewCount => m_nPrimerNewCount;

	public int PrimerUpdateCount => m_nPrimerUpdateCount;

	public bool TrackInventory
	{
		get
		{
			return m_fTrackInventory;
		}
		set
		{
			m_fTrackInventory = value;
		}
	}

	public cRWXMLDocument(cDataFiles DataFiles)
	{
		m_DataFiles = DataFiles;
	}

	public XmlElement CreateElement(string strName, cFirearm.eFireArmType eType, XmlNode XMLParentNode)
	{
		return CreateElement(strName, cFirearm.FirearmTypeString(eType), XMLParentNode);
	}

	public XmlElement CreateElement(string strName, cPowder.ePowderShapes eShape, XmlNode XMLParentNode)
	{
		return CreateElement(strName, cPowder.ShapeString(eShape), XMLParentNode);
	}

	public XmlElement CreateElement(string strName, cPrimer.ePrimerSize eSize, XmlNode XMLParentNode)
	{
		return CreateElement(strName, cPrimer.ToShortSizeString(eSize), XMLParentNode);
	}

	public XmlElement CreateElement(string strName, cSupply.eSupplyTypes eType, XmlNode XMLParentNode)
	{
		return CreateElement(strName, cSupply.SupplyTypeString(eType), XMLParentNode);
	}

	public XmlElement CreateElement(string strName, cTransaction.eTransactionType eType, XmlNode XMLParentNode)
	{
		return CreateElement(strName, cTransaction.TransactionTypeString(eType), XMLParentNode);
	}

	public XmlElement CreateElement(string strName, cScope.eTubeMeasurements eSize, XmlNode XMLParentNode)
	{
		return CreateElement(strName, cScope.TubeMeasurementString(eSize), XMLParentNode);
	}

	public XmlElement CreateElement(string strName, cFirearm.eTurretType eType, XmlNode XMLParentNode)
	{
		return CreateElement(strName, cFirearm.TurretTypeString(eType), XMLParentNode);
	}

	public void Export(bool fComplete = true, bool fDataUpdate = false)
	{
		CreateXMLDeclaration();
		XmlElement xmlElement = CreateElement("Body");
		AppendChild(xmlElement);
		string arg = (fComplete ? "Complete Data" : "Partial Data");
		if (fDataUpdate)
		{
			arg = "Database Update";
		}
		XmlText newChild = CreateTextNode($"{Application.ProductName} {arg} Export File");
		xmlElement.AppendChild(newChild);
		if (fComplete || m_fIncludeManufacturers)
		{
			m_DataFiles.ManufacturerList.Export(this, xmlElement);
		}
		if (fComplete || m_fIncludeCalibers)
		{
			m_DataFiles.CaliberList.Export(this, xmlElement);
		}
		if (fComplete || m_fIncludeBullets)
		{
			m_DataFiles.BulletList.Export(this, xmlElement);
		}
		if (fComplete || m_fIncludeFirearms)
		{
			m_DataFiles.FirearmList.Export(this, xmlElement);
		}
		if (fComplete || m_fIncludeParts)
		{
			m_DataFiles.GearList.Export(this, xmlElement);
		}
		if (fComplete || m_fIncludeAmmo)
		{
			m_DataFiles.AmmoList.Export(this, xmlElement);
		}
		if (fComplete || m_fIncludePowders)
		{
			m_DataFiles.PowderList.Export(this, xmlElement);
		}
		if (fComplete || m_fIncludePrimers)
		{
			m_DataFiles.PrimerList.Export(this, xmlElement);
		}
		if (fComplete || m_fIncludeCases)
		{
			m_DataFiles.CaseList.Export(this, xmlElement);
		}
		if (fComplete || m_fIncludeLoads)
		{
			m_DataFiles.LoadList.Export(this, xmlElement);
		}
		if (fComplete || m_fIncludeBatches)
		{
			m_DataFiles.BatchList.Export(this, xmlElement);
		}
		if (fComplete)
		{
			m_DataFiles.Preferences.Export(this, xmlElement);
		}
	}

	public static cAmmo GetAmmoByIdentity(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		cAmmo cAmmo2 = new cAmmo(fIdentity: true);
		if (cAmmo2.Import(XMLDocument, XMLThisNode, DataFiles))
		{
			return GetAmmoByIdentity(cAmmo2, DataFiles);
		}
		return cAmmo2;
	}

	public static cAmmo GetAmmoByIdentity(cAmmo AmmoIdentity, cDataFiles DataFiles)
	{
		if (!AmmoIdentity.Identity || !AmmoIdentity.Validate(fIdentityOK: true))
		{
			return AmmoIdentity;
		}
		foreach (cAmmo ammo in DataFiles.AmmoList)
		{
			if (AmmoIdentity.CompareTo(ammo) == 0)
			{
				return ammo;
			}
		}
		return AmmoIdentity;
	}

	public static cBullet GetBulletByIdentity(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		cBullet cBullet2 = new cBullet(fIdentity: true);
		if (cBullet2.Import(XMLDocument, XMLThisNode, DataFiles))
		{
			return GetBulletByIdentity(cBullet2, DataFiles);
		}
		return cBullet2;
	}

	public static cBullet GetBulletByIdentity(cBullet BulletIdentity, cDataFiles DataFiles)
	{
		if (!BulletIdentity.Identity || !BulletIdentity.Validate(fIdentityOK: true))
		{
			return BulletIdentity;
		}
		foreach (cBullet bullet in DataFiles.BulletList)
		{
			if (BulletIdentity.CompareTo(bullet) == 0)
			{
				return bullet;
			}
		}
		return BulletIdentity;
	}

	public static cCaliber GetCaliberByIdentity(cCaliber CaliberIdentity, cDataFiles DataFiles)
	{
		if (!CaliberIdentity.Identity || !CaliberIdentity.Validate(fIdentityOK: true))
		{
			return CaliberIdentity;
		}
		foreach (cCaliber caliber in DataFiles.CaliberList)
		{
			if (CaliberIdentity.CompareTo(caliber) == 0)
			{
				return caliber;
			}
		}
		return CaliberIdentity;
	}

	public static cCaliber GetCaliberByIdentity(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		cCaliber cCaliber2 = new cCaliber(fidentity: true);
		if (cCaliber2.Import(XMLDocument, XMLThisNode))
		{
			return GetCaliberByIdentity(cCaliber2, DataFiles);
		}
		return cCaliber2;
	}

	public static cCase GetCaseByIdentity(cCase CaseIdentity, cDataFiles DataFiles)
	{
		if (!CaseIdentity.Identity || !CaseIdentity.Validate())
		{
			return CaseIdentity;
		}
		foreach (cCase @case in DataFiles.CaseList)
		{
			if (CaseIdentity.CompareTo(@case) == 0)
			{
				return @case;
			}
		}
		return CaseIdentity;
	}

	public static cCase GetCaseByIdentity(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		cCase cCase2 = new cCase(fIdentity: true);
		if (cCase2.Import(XMLDocument, XMLThisNode, DataFiles))
		{
			return GetCaseByIdentity(cCase2, DataFiles);
		}
		return cCase2;
	}

	public static cFirearm GetFirearmByIdentity(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		cFirearm cFirearm2 = new cFirearm(fIdentity: true);
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "Manufacturer":
				cFirearm2.Manufacturer = DataFiles.GetManufacturerByName(xmlNode.FirstChild.Value);
				break;
			case "FirearmType":
				cFirearm2.FirearmType = cFirearm.FirearmTypeFromString(xmlNode.FirstChild.Value);
				break;
			case "Model":
				cFirearm2.PartNumber = xmlNode.FirstChild.Value;
				break;
			case "SerialNumber":
				cFirearm2.SerialNumber = xmlNode.FirstChild.Value;
				break;
			}
		}
		foreach (cFirearm firearm in DataFiles.FirearmList)
		{
			if (cFirearm2.CompareTo(firearm) == 0)
			{
				return firearm;
			}
		}
		return null;
	}

	public static cLoad GetLoadByIdentity(cLoad LoadIdentity, cDataFiles DataFiles)
	{
		if (!LoadIdentity.Identity || !LoadIdentity.Validate(fIdentityOK: true))
		{
			return LoadIdentity;
		}
		foreach (cLoad load in DataFiles.LoadList)
		{
			if (LoadIdentity.CompareTo(load) == 0)
			{
				return load;
			}
		}
		return LoadIdentity;
	}

	public static cLoad GetLoadByIdentity(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		cLoad cLoad2 = new cLoad(fIdentity: true);
		cLoad2.Import(XMLDocument, XMLThisNode, DataFiles);
		return GetLoadByIdentity(cLoad2, DataFiles);
	}

	public static cPowder GetPowderByIdentity(cPowder PowderIdentity, cDataFiles DataFiles)
	{
		if (!PowderIdentity.Identity || !PowderIdentity.Validate())
		{
			return PowderIdentity;
		}
		foreach (cPowder powder in DataFiles.PowderList)
		{
			if (PowderIdentity.CompareTo(powder) == 0)
			{
				return powder;
			}
		}
		return PowderIdentity;
	}

	public static cPowder GetPowderByIdentity(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		cPowder cPowder2 = new cPowder(fIdentity: true);
		cPowder2.Import(XMLDocument, XMLThisNode, DataFiles);
		return GetPowderByIdentity(cPowder2, DataFiles);
	}

	public static cPrimer GetPrimerByIdentity(cPrimer PrimerIdentity, cDataFiles DataFiles)
	{
		if (!PrimerIdentity.Identity || !PrimerIdentity.Validate(fIdentityOK: true))
		{
			return PrimerIdentity;
		}
		foreach (cPrimer primer in DataFiles.PrimerList)
		{
			if (PrimerIdentity.CompareTo(primer) == 0)
			{
				return primer;
			}
		}
		return PrimerIdentity;
	}

	public static cPrimer GetPrimerByIdentity(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		cPrimer cPrimer2 = new cPrimer(fIdentity: true);
		cPrimer2.Import(XMLDocument, XMLThisNode, DataFiles);
		return GetPrimerByIdentity(cPrimer2, DataFiles);
	}

	public static cSupply GetSupplyByIdentity(cSupply SupplyIdentity, cDataFiles DataFiles)
	{
		if (SupplyIdentity == null || !SupplyIdentity.Identity || !SupplyIdentity.Validate(fIdentityOK: true))
		{
			return SupplyIdentity;
		}
		switch (SupplyIdentity.SupplyType)
		{
		case cSupply.eSupplyTypes.Ammo:
			foreach (cSupply ammo in DataFiles.AmmoList)
			{
				if (SupplyIdentity.CompareTo(ammo) == 0)
				{
					return ammo;
				}
			}
			break;
		case cSupply.eSupplyTypes.Bullets:
			foreach (cBullet bullet in DataFiles.BulletList)
			{
				if (SupplyIdentity.CompareTo(bullet) == 0)
				{
					return bullet;
				}
			}
			break;
		case cSupply.eSupplyTypes.Cases:
			foreach (cCase @case in DataFiles.CaseList)
			{
				if (SupplyIdentity.CompareTo(@case) == 0)
				{
					return @case;
				}
			}
			break;
		case cSupply.eSupplyTypes.Powder:
			foreach (cPowder powder in DataFiles.PowderList)
			{
				if (SupplyIdentity.CompareTo(powder) == 0)
				{
					return powder;
				}
			}
			break;
		case cSupply.eSupplyTypes.Primers:
			foreach (cPrimer primer in DataFiles.PrimerList)
			{
				if (SupplyIdentity.CompareTo(primer) == 0)
				{
					return primer;
				}
			}
			break;
		}
		return SupplyIdentity;
	}

	public static cSupply GetSupplyByIdentity(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles, cSupply.eSupplyTypes eType)
	{
		switch (eType)
		{
		case cSupply.eSupplyTypes.Ammo:
		{
			cAmmo cAmmo2 = new cAmmo(fIdentity: true);
			if (cAmmo2.Import(XMLDocument, XMLThisNode, DataFiles))
			{
				return GetAmmoByIdentity(cAmmo2, DataFiles);
			}
			return cAmmo2;
		}
		case cSupply.eSupplyTypes.Bullets:
		{
			cBullet cBullet2 = new cBullet(fIdentity: true);
			if (cBullet2.Import(XMLDocument, XMLThisNode, DataFiles))
			{
				return GetBulletByIdentity(cBullet2, DataFiles);
			}
			return cBullet2;
		}
		case cSupply.eSupplyTypes.Cases:
		{
			cCase cCase2 = new cCase(fIdentity: true);
			if (cCase2.Import(XMLDocument, XMLThisNode, DataFiles))
			{
				return GetCaseByIdentity(cCase2, DataFiles);
			}
			return cCase2;
		}
		case cSupply.eSupplyTypes.Powder:
		{
			cPowder cPowder2 = new cPowder(fIdentity: true);
			if (cPowder2.Import(XMLDocument, XMLThisNode, DataFiles))
			{
				return GetPowderByIdentity(cPowder2, DataFiles);
			}
			return cPowder2;
		}
		case cSupply.eSupplyTypes.Primers:
		{
			cPrimer cPrimer2 = new cPrimer(fIdentity: true);
			if (cPrimer2.Import(XMLDocument, XMLThisNode, DataFiles))
			{
				return GetPrimerByIdentity(cPrimer2, DataFiles);
			}
			return cPrimer2;
		}
		default:
			return null;
		}
	}

	public bool Import(string strFilePath, bool fMerge = true)
	{
		if (!File.Exists(strFilePath))
		{
			return false;
		}
		if (!fMerge)
		{
			m_DataFiles.Reset();
		}
		try
		{
			Load(strFilePath);
		}
		catch
		{
			MessageBox.Show($"Unable to load {strFilePath}!\n\nThis may not be a valid XML file!", "XML Load Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return false;
		}
		bool result = true;
		try
		{
			Import();
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public bool Import(bool fMerge = true, bool fCountOnly = false)
	{
		ResetCounts();
		for (XmlNode xmlNode = DocumentElement.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "Ammunition":
			case "AmmoList":
				m_DataFiles.AmmoList.Import(this, xmlNode, m_DataFiles, fCountOnly);
				m_nAmmoCount += m_DataFiles.AmmoList.ImportCount;
				m_nAmmoNewCount += m_DataFiles.AmmoList.NewCount;
				m_nAmmoUpdateCount += m_DataFiles.AmmoList.UpdateCount;
				break;
			case "Preferences":
				if (!fMerge)
				{
					m_DataFiles.Preferences.Import(this, xmlNode, fCountOnly);
				}
				m_fContainsPreferences = true;
				break;
			case "Manufacturers":
			case "ManufacturerList":
				m_DataFiles.ManufacturerList.Import(this, xmlNode);
				m_nManufacturerCount += m_DataFiles.ManufacturerList.ImportCount;
				m_nManufacturerNewCount += m_DataFiles.ManufacturerList.NewCount;
				m_nManufacturerUpdateCount += m_DataFiles.ManufacturerList.UpdateCount;
				break;
			case "Calibers":
			case "CaliberList":
				m_DataFiles.CaliberList.Import(this, xmlNode, fCountOnly);
				m_nCaliberCount += m_DataFiles.CaliberList.ImportCount;
				m_nCaliberNewCount += m_DataFiles.CaliberList.NewCount;
				m_nCaliberUpdateCount += m_DataFiles.CaliberList.UpdateCount;
				break;
			case "Bullets":
			case "BulletList":
				m_DataFiles.BulletList.Import(this, xmlNode, m_DataFiles, fCountOnly);
				m_nBulletCount += m_DataFiles.BulletList.ImportCount;
				m_nBulletNewCount += m_DataFiles.BulletList.NewCount;
				m_nBulletUpdateCount += m_DataFiles.BulletList.UpdateCount;
				m_nBulletCaliberCount += m_DataFiles.BulletList.BulletCaliberImportCount;
				m_nBulletCaliberNewCount += m_DataFiles.BulletList.BulletCaliberNewCount;
				m_nBulletCaliberUpdateCount += m_DataFiles.BulletList.BulletCaliberUpdateCount;
				break;
			case "Firearms":
			case "FirearmList":
				m_DataFiles.FirearmList.Import(this, xmlNode, m_DataFiles, fCountOnly);
				m_nFirearmCount += m_DataFiles.FirearmList.ImportCount;
				m_nFirearmNewCount += m_DataFiles.FirearmList.NewCount;
				m_nFirearmUpdateCount += m_DataFiles.FirearmList.UpdateCount;
				m_nFirearmCaliberCount += m_DataFiles.FirearmList.FirearmCaliberImportCount;
				m_nFirearmCaliberNewCount += m_DataFiles.FirearmList.FirearmCaliberNewCount;
				m_nFirearmCaliberUpdateCount += m_DataFiles.FirearmList.FirearmCaliberUpdateCount;
				m_nFirearmBulletCount += m_DataFiles.FirearmList.FirearmBulletImportCount;
				m_nFirearmBulletNewCount += m_DataFiles.FirearmList.FirearmBulletNewCount;
				m_nFirearmBulletUpdateCount += m_DataFiles.FirearmList.FirearmBulletUpdateCount;
				break;
			case "Cases":
			case "CaseList":
				m_DataFiles.CaseList.Import(this, xmlNode, m_DataFiles, fCountOnly);
				m_nCaseCount += m_DataFiles.CaseList.ImportCount;
				m_nCaseNewCount += m_DataFiles.CaseList.NewCount;
				m_nCaseUpdateCount += m_DataFiles.CaseList.UpdateCount;
				break;
			case "Powders":
			case "PowderList":
				m_DataFiles.PowderList.Import(this, xmlNode, m_DataFiles, fCountOnly);
				m_nPowderCount += m_DataFiles.PowderList.ImportCount;
				m_nPowderNewCount += m_DataFiles.PowderList.NewCount;
				m_nPowderUpdateCount += m_DataFiles.PowderList.UpdateCount;
				break;
			case "Primers":
			case "PrimerList":
				m_DataFiles.PrimerList.Import(this, xmlNode, m_DataFiles, fCountOnly);
				m_nPrimerCount += m_DataFiles.PrimerList.ImportCount;
				m_nPrimerNewCount += m_DataFiles.PrimerList.NewCount;
				m_nPrimerUpdateCount += m_DataFiles.PrimerList.UpdateCount;
				break;
			case "Loads":
			case "LoadList":
				m_DataFiles.LoadList.Import(this, xmlNode, m_DataFiles);
				break;
			case "Batches":
			case "BatchList":
				m_DataFiles.BatchList.Import(this, xmlNode, m_DataFiles);
				break;
			case "GearList":
				m_DataFiles.GearList.Import(this, xmlNode, m_DataFiles, fCountOnly);
				m_nAccessoryCount += m_DataFiles.GearList.ImportCount;
				m_nAccessoryNewCount += m_DataFiles.GearList.NewCount;
				m_nAccessoryUpdateCount += m_DataFiles.GearList.UpdateCount;
				break;
			}
		}
		return true;
	}

	public void Import(XmlNode XMLThisNode, out cFirearm.eFireArmType eType)
	{
		eType = cFirearm.eFireArmType.None;
		if (XMLThisNode != null && XMLThisNode.FirstChild != null && XMLThisNode.FirstChild.Value != null)
		{
			eType = cFirearm.FirearmTypeFromString(XMLThisNode.FirstChild.Value);
		}
	}

	public void Import(XmlNode XMLThisNode, out cPrimer.ePrimerSize eSize)
	{
		eSize = cPrimer.ePrimerSize.Small;
		if (XMLThisNode != null && XMLThisNode.FirstChild != null && XMLThisNode.FirstChild.Value != null)
		{
			eSize = cPrimer.PrimerSizeFromString(XMLThisNode.FirstChild.Value);
		}
	}

	public void Import(XmlNode XMLThisNode, out cSupply.eSupplyTypes eType)
	{
		eType = cSupply.eSupplyTypes.Unknown;
		if (XMLThisNode != null && XMLThisNode.FirstChild != null && XMLThisNode.FirstChild.Value != null)
		{
			eType = cSupply.SupplyTypeFromString(XMLThisNode.FirstChild.Value);
		}
	}

	public void Import(XmlNode XMLThisNode, out cTransaction.eTransactionType eType)
	{
		eType = cTransaction.eTransactionType.SetStockLevel;
		if (XMLThisNode != null && XMLThisNode.FirstChild != null && XMLThisNode.FirstChild.Value != null)
		{
			eType = cTransaction.TransactionTypeFromString(XMLThisNode.FirstChild.Value);
		}
	}

	public void Import(XmlNode XMLThisNode, out cScope.eTubeMeasurements eSize)
	{
		eSize = cScope.eTubeMeasurements.Inch;
		if (XMLThisNode != null && XMLThisNode.FirstChild != null && XMLThisNode.FirstChild.Value != null)
		{
			eSize = cScope.TubeMeasurementFromString(XMLThisNode.FirstChild.Value);
		}
	}

	public void Import(XmlNode XMLThisNode, out cFirearm.eTurretType eType)
	{
		eType = cFirearm.eTurretType.MOA;
		if (XMLThisNode != null && XMLThisNode.FirstChild != null && XMLThisNode.FirstChild.Value != null)
		{
			eType = cFirearm.TurretTypeFromString(XMLThisNode.FirstChild.Value);
		}
	}

	public override void Load(string strFilePath)
	{
		m_strFilePath = strFilePath;
		base.Load(strFilePath);
		if (!Validate())
		{
			throw new Exception($"{strFilePath} is not a valid {Application.ProductName} XML Data File!");
		}
	}

	public void ResetCounts()
	{
		m_nAmmoCount = 0;
		m_nAmmoNewCount = 0;
		m_nAmmoUpdateCount = 0;
		m_nAmmoTestCount = 0;
		m_nAmmoTestNewCount = 0;
		m_nAmmoTestUpdateCount = 0;
		m_nManufacturerCount = 0;
		m_nManufacturerNewCount = 0;
		m_nManufacturerUpdateCount = 0;
		m_nCaliberCount = 0;
		m_nCaliberNewCount = 0;
		m_nCaliberUpdateCount = 0;
	}

	public bool Validate()
	{
		for (XmlNode xmlNode = FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Body")
			{
				xmlNode = xmlNode.FirstChild;
				if (xmlNode != null && xmlNode.InnerText.Contains(Application.ProductName))
				{
					return true;
				}
			}
		}
		return false;
	}
}
