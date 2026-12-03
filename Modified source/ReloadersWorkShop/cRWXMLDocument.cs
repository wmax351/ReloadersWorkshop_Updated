using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

[Flags]
public enum cXMLImportSections
{
	None = 0,
	Manufacturers = 1 << 0,
	Calibers = 1 << 1,
	Bullets = 1 << 2,
	Firearms = 1 << 3,
	Gear = 1 << 4,
	Ammo = 1 << 5,
	Powders = 1 << 6,
	Primers = 1 << 7,
	Cases = 1 << 8,
	Loads = 1 << 9,
	Batches = 1 << 10,
	Tools = 1 << 11,
	Preferences = 1 << 12,
	Transactions = 1 << 13,
	AmmoTests = 1 << 14,
	BulletCalibers = 1 << 15,
	FirearmCalibers = 1 << 16,
	FirearmBullets = 1 << 17,
	All = (1 << 18) - 1
}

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

	private bool m_fIncludeTools = true;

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

	private int m_nToolCount;

	private int m_nToolNewCount;

	private int m_nToolUpdateCount;

	private int m_nLoadCount;

	private int m_nBatchCount;

	private int m_nChargeCount;

	private int m_nBatchTestCount;

	private int m_nTransactionCount;

	private bool m_fImportTransactions = true;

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

	public bool IncludeTools
	{
		get
		{
			return m_fIncludeTools;
		}
		set
		{
			m_fIncludeTools = value;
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

	public int ToolCount => m_nToolCount;

	public int ToolNewCount => m_nToolNewCount;

	public int ToolUpdateCount => m_nToolUpdateCount;

	public int LoadCount => m_nLoadCount;

	public int BatchCount => m_nBatchCount;

	public int ChargeCount => m_nChargeCount;

	public int BatchTestCount => m_nBatchTestCount;

	public int TransactionCount => m_nTransactionCount;

	public bool ImportTransactions => m_fImportTransactions && !CountOnly;

	public bool CountOnly { get; private set; }

	public bool ImportAmmoRecords { get; private set; }

	public bool ImportAmmoTests { get; private set; }

	public bool ImportBulletRecords { get; private set; }

	public bool ImportBulletCalibers { get; private set; }

	public bool ImportFirearmRecords { get; private set; }

	public bool ImportFirearmCalibers { get; private set; }

	public bool ImportFirearmBullets { get; private set; }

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
		if (fComplete || m_fIncludeTools)
		{
			m_DataFiles.ToolList.Export(this, xmlElement);
		}
		if (fComplete)
		{
			m_DataFiles.Preferences.Export(this, xmlElement);
		}
	}

	public static cAmmo GetAmmoByIdentity(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		cAmmo cAmmo2 = new cAmmo(fIdentity: true);
		cAmmo2.Import(XMLDocument, XMLThisNode, DataFiles);
		return GetAmmoByIdentity(cAmmo2, DataFiles);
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
		cBullet2.Import(XMLDocument, XMLThisNode, DataFiles);
		return GetBulletByIdentity(cBullet2, DataFiles);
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
		cCaliber2.Import(XMLDocument, XMLThisNode);
		return GetCaliberByIdentity(cCaliber2, DataFiles);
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
		cCase2.Import(XMLDocument, XMLThisNode, DataFiles);
		return GetCaseByIdentity(cCase2, DataFiles);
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
			cAmmo2.Import(XMLDocument, XMLThisNode, DataFiles);
			return GetAmmoByIdentity(cAmmo2, DataFiles);
		}
		case cSupply.eSupplyTypes.Bullets:
		{
			cBullet cBullet2 = new cBullet(fIdentity: true);
			cBullet2.Import(XMLDocument, XMLThisNode, DataFiles);
			return GetBulletByIdentity(cBullet2, DataFiles);
		}
		case cSupply.eSupplyTypes.Cases:
		{
			cCase cCase2 = new cCase(fIdentity: true);
			cCase2.Import(XMLDocument, XMLThisNode, DataFiles);
			return GetCaseByIdentity(cCase2, DataFiles);
		}
		case cSupply.eSupplyTypes.Powder:
		{
			cPowder cPowder2 = new cPowder(fIdentity: true);
			cPowder2.Import(XMLDocument, XMLThisNode, DataFiles);
			return GetPowderByIdentity(cPowder2, DataFiles);
		}
		case cSupply.eSupplyTypes.Primers:
		{
			cPrimer cPrimer2 = new cPrimer(fIdentity: true);
			cPrimer2.Import(XMLDocument, XMLThisNode, DataFiles);
			return GetPrimerByIdentity(cPrimer2, DataFiles);
		}
		default:
			return null;
		}
	}

	public bool Import(string strFilePath, bool fMerge = true)
	{
		return Import(strFilePath, fMerge, cXMLImportSections.All, null);
	}

	public bool Import(string strFilePath, bool fMerge, cXMLImportSections Sections, Func<bool?> LegacyApplyTaxPrompt, bool fResetPreferences = false)
	{
		if (!File.Exists(strFilePath))
		{
			return false;
		}
		try
		{
			Load(strFilePath);
		}
		catch (Exception ex)
		{
			MessageBox.Show($"Unable to load {strFilePath}!\n\n{ex.Message}", "XML Load Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return false;
		}
		try
		{
			return Import(fMerge, false, Sections, LegacyApplyTaxPrompt, fResetPreferences);
		}
		catch (OperationCanceledException)
		{
			return false;
		}
		catch (Exception ex)
		{
			MessageBox.Show($"Unable to import {strFilePath}!\n\n{ex.Message}", "XML Import Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return false;
		}
	}

	public bool Import(bool fMerge = true, bool fCountOnly = false)
	{
		return Import(fMerge, fCountOnly, cXMLImportSections.All, null);
	}

	public bool Import(bool fMerge, bool fCountOnly, cXMLImportSections Sections, Func<bool?> LegacyApplyTaxPrompt, bool fResetPreferences = false)
	{
		if (!Validate())
		{
			throw new InvalidDataException("The selected document is not a valid Reloader's WorkShop XML file.");
		}
		PreflightTransactions(fCountOnly, Sections.HasFlag(cXMLImportSections.Transactions), LegacyApplyTaxPrompt);
		ResetCounts();
		CountOnly = fCountOnly;
		m_fContainsPreferences = false;
		m_nToolCount = 0;
		m_nToolNewCount = 0;
		m_nToolUpdateCount = 0;
		m_nLoadCount = CountElements("Load");
		m_nBatchCount = CountElements("Batch");
		m_nChargeCount = CountElements("Charge");
		m_nBatchTestCount = CountElements("BatchTest");
		m_nTransactionCount = CountElements("Transaction");
		m_nAmmoTestCount = CountElements("AmmoTest");
		if (!fCountOnly && !fMerge)
		{
			m_DataFiles.Clear();
			cPreferences.Reset();
		}
		else if (!fCountOnly && fResetPreferences && Sections.HasFlag(cXMLImportSections.Preferences))
		{
			cPreferences.Reset();
		}
		m_fImportTransactions = Sections.HasFlag(cXMLImportSections.Transactions);
		ImportAmmoRecords = Sections.HasFlag(cXMLImportSections.Ammo);
		ImportAmmoTests = Sections.HasFlag(cXMLImportSections.AmmoTests);
		ImportBulletRecords = Sections.HasFlag(cXMLImportSections.Bullets);
		ImportBulletCalibers = Sections.HasFlag(cXMLImportSections.BulletCalibers);
		ImportFirearmRecords = Sections.HasFlag(cXMLImportSections.Firearms);
		ImportFirearmCalibers = Sections.HasFlag(cXMLImportSections.FirearmCalibers);
		ImportFirearmBullets = Sections.HasFlag(cXMLImportSections.FirearmBullets);
		for (XmlNode xmlNode = DocumentElement.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "Ammunition":
			case "AmmoList":
				if (ImportAmmoRecords)
				{
					m_DataFiles.AmmoList.Import(this, xmlNode, m_DataFiles, fCountOnly);
					m_nAmmoCount += m_DataFiles.AmmoList.ImportCount;
					m_nAmmoNewCount += m_DataFiles.AmmoList.NewCount;
					m_nAmmoUpdateCount += m_DataFiles.AmmoList.UpdateCount;
				}
				break;
			case "Preferences":
				if (!fCountOnly && Sections.HasFlag(cXMLImportSections.Preferences))
				{
					m_DataFiles.Preferences.Import(this, xmlNode, fCountOnly: false);
				}
				m_fContainsPreferences = true;
				break;
			case "Manufacturers":
			case "ManufacturerList":
				if (Sections.HasFlag(cXMLImportSections.Manufacturers))
				{
					m_DataFiles.ManufacturerList.Import(this, xmlNode, fCountOnly);
					m_nManufacturerCount += m_DataFiles.ManufacturerList.ImportCount;
					m_nManufacturerNewCount += m_DataFiles.ManufacturerList.NewCount;
					m_nManufacturerUpdateCount += m_DataFiles.ManufacturerList.UpdateCount;
				}
				break;
			case "Calibers":
			case "CaliberList":
				if (Sections.HasFlag(cXMLImportSections.Calibers))
				{
					m_DataFiles.CaliberList.Import(this, xmlNode, fCountOnly);
					m_nCaliberCount += m_DataFiles.CaliberList.ImportCount;
					m_nCaliberNewCount += m_DataFiles.CaliberList.NewCount;
					m_nCaliberUpdateCount += m_DataFiles.CaliberList.UpdateCount;
				}
				break;
			case "Bullets":
			case "BulletList":
				if (ImportBulletRecords)
				{
					m_DataFiles.BulletList.Import(this, xmlNode, m_DataFiles, fCountOnly);
					m_nBulletCount += m_DataFiles.BulletList.ImportCount;
					m_nBulletNewCount += m_DataFiles.BulletList.NewCount;
					m_nBulletUpdateCount += m_DataFiles.BulletList.UpdateCount;
					m_nBulletCaliberCount += m_DataFiles.BulletList.BulletCaliberImportCount;
					m_nBulletCaliberNewCount += m_DataFiles.BulletList.BulletCaliberNewCount;
					m_nBulletCaliberUpdateCount += m_DataFiles.BulletList.BulletCaliberUpdateCount;
				}
				break;
			case "Firearms":
			case "FirearmList":
				if (ImportFirearmRecords)
				{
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
				}
				break;
			case "Cases":
			case "CaseList":
				if (Sections.HasFlag(cXMLImportSections.Cases))
				{
					m_DataFiles.CaseList.Import(this, xmlNode, m_DataFiles, fCountOnly);
					m_nCaseCount += m_DataFiles.CaseList.ImportCount;
					m_nCaseNewCount += m_DataFiles.CaseList.NewCount;
					m_nCaseUpdateCount += m_DataFiles.CaseList.UpdateCount;
				}
				break;
			case "Powders":
			case "PowderList":
				if (Sections.HasFlag(cXMLImportSections.Powders))
				{
					m_DataFiles.PowderList.Import(this, xmlNode, m_DataFiles, fCountOnly);
					m_nPowderCount += m_DataFiles.PowderList.ImportCount;
					m_nPowderNewCount += m_DataFiles.PowderList.NewCount;
					m_nPowderUpdateCount += m_DataFiles.PowderList.UpdateCount;
				}
				break;
			case "Primers":
			case "PrimerList":
				if (Sections.HasFlag(cXMLImportSections.Primers))
				{
					m_DataFiles.PrimerList.Import(this, xmlNode, m_DataFiles, fCountOnly);
					m_nPrimerCount += m_DataFiles.PrimerList.ImportCount;
					m_nPrimerNewCount += m_DataFiles.PrimerList.NewCount;
					m_nPrimerUpdateCount += m_DataFiles.PrimerList.UpdateCount;
				}
				break;
			case "Loads":
			case "LoadList":
				if (!fCountOnly && Sections.HasFlag(cXMLImportSections.Loads))
				{
					m_DataFiles.LoadList.Import(this, xmlNode, m_DataFiles);
				}
				break;
			case "Batches":
			case "BatchList":
				if (!fCountOnly && Sections.HasFlag(cXMLImportSections.Batches))
				{
					m_DataFiles.BatchList.Import(this, xmlNode, m_DataFiles);
				}
				break;
			case "GearList":
				if (Sections.HasFlag(cXMLImportSections.Gear))
				{
					m_DataFiles.GearList.Import(this, xmlNode, m_DataFiles, fCountOnly);
					m_nAccessoryCount += m_DataFiles.GearList.ImportCount;
					m_nAccessoryNewCount += m_DataFiles.GearList.NewCount;
					m_nAccessoryUpdateCount += m_DataFiles.GearList.UpdateCount;
				}
				break;
			case "ToolList":
				if (Sections.HasFlag(cXMLImportSections.Tools))
				{
					m_DataFiles.ToolList.Import(this, xmlNode, m_DataFiles, fCountOnly);
					m_nToolCount += m_DataFiles.ToolList.ImportCount;
					m_nToolNewCount += m_DataFiles.ToolList.NewCount;
					m_nToolUpdateCount += m_DataFiles.ToolList.UpdateCount;
				}
				break;
			}
		}
		if (!fCountOnly)
		{
			ImportTransactionOnlySections(Sections);
			ImportNestedOnlySections(Sections);
		}
		return true;
	}

	internal void PreflightTransactions(bool fCountOnly, bool importTransactions, Func<bool?> LegacyApplyTaxPrompt)
	{
		if (!importTransactions)
		{
			return;
		}
		XmlNodeList transactions = GetElementsByTagName("Transaction");
		List<XmlNode> missingApplyTax = new List<XmlNode>();
		foreach (XmlNode transaction in transactions)
		{
			XmlNode typeNode = transaction.SelectSingleNode("TransactionType");
			if (typeNode == null || !cTransaction.TryTransactionTypeFromString(typeNode.InnerText, out _))
			{
				string typeName = typeNode?.InnerText ?? "(missing)";
				throw new InvalidDataException($"Unsupported transaction type '{typeName}'. No data was imported.");
			}
			XmlNode taxNode = transaction.SelectSingleNode("ApplyTax");
			if (taxNode == null)
			{
				missingApplyTax.Add(transaction);
			}
			else if (taxNode.InnerText.Trim() != "Yes" && taxNode.InnerText.Trim() != "No")
			{
				throw new InvalidDataException($"Invalid ApplyTax value '{taxNode.InnerText}'. Expected Yes or No.");
			}
		}
		if (fCountOnly || missingApplyTax.Count == 0)
		{
			return;
		}
		bool? applyTax = LegacyApplyTaxPrompt == null ? ConfirmMissingApplyTax(missingApplyTax.Count) : LegacyApplyTaxPrompt();
		if (!applyTax.HasValue)
		{
			throw new OperationCanceledException("Import cancelled because legacy transactions have no ApplyTax value.");
		}
		foreach (XmlNode transaction in missingApplyTax)
		{
			XmlElement taxNode = CreateElement("ApplyTax");
			taxNode.InnerText = applyTax.Value ? "Yes" : "No";
			transaction.AppendChild(taxNode);
		}
	}

	private static bool? ConfirmMissingApplyTax(int count)
	{
		DialogResult answer = MessageBox.Show(
			$"{count:N0} legacy transaction(s) in this file do not contain ApplyTax. Should tax be applied to those transactions?\n\nChoose Yes or No to apply that choice to every missing value, or Cancel to abort without importing.",
			"Legacy Transaction Tax",
			MessageBoxButtons.YesNoCancel,
			MessageBoxIcon.Question,
			MessageBoxDefaultButton.Button3);
		return answer switch
		{
			DialogResult.Yes => true,
			DialogResult.No => false,
			_ => null
		};
	}

	private int CountElements(string name)
	{
		return GetElementsByTagName(name).Count;
	}

	private void ImportTransactionOnlySections(cXMLImportSections Sections)
	{
		if (!Sections.HasFlag(cXMLImportSections.Transactions))
		{
			return;
		}
		bool importTransactions = m_fImportTransactions;
		m_fImportTransactions = false;
		try
		{
			if (!Sections.HasFlag(cXMLImportSections.Ammo))
			{
				ImportTransactionsFromCollections(new[] { "AmmoList", "Ammunition" }, "Ammo", node => GetAmmoByIdentity(this, node, m_DataFiles));
			}
			if (!Sections.HasFlag(cXMLImportSections.Bullets))
			{
				ImportTransactionsFromCollections(new[] { "BulletList", "Bullets" }, "Bullet", node => GetBulletByIdentity(this, node, m_DataFiles));
			}
			if (!Sections.HasFlag(cXMLImportSections.Cases))
			{
				ImportTransactionsFromCollections(new[] { "CaseList", "Cases" }, "Case", node => GetCaseByIdentity(this, node, m_DataFiles));
			}
			if (!Sections.HasFlag(cXMLImportSections.Powders))
			{
				ImportTransactionsFromCollections(new[] { "PowderList", "Powders" }, "Powder", node => GetPowderByIdentity(this, node, m_DataFiles));
			}
			if (!Sections.HasFlag(cXMLImportSections.Primers))
			{
				ImportTransactionsFromCollections(new[] { "PrimerList", "Primers" }, "Primer", node => GetPrimerByIdentity(this, node, m_DataFiles));
			}
		}
		finally
		{
			m_fImportTransactions = importTransactions;
		}
	}

	private void ImportTransactionsFromCollections(string[] CollectionNames, string ItemName, Func<XmlNode, cSupply> ResolveSupply)
	{
		foreach (string collectionName in CollectionNames)
		{
			foreach (XmlNode collection in DocumentElement.SelectNodes(collectionName))
			{
				foreach (XmlNode item in collection.ChildNodes)
				{
					if (item.Name != ItemName)
					{
						continue;
					}
					cSupply supply = ResolveSupply(item);
					if (supply == null || supply.Identity)
					{
						continue;
					}
					XmlNode transactionList = item.SelectSingleNode("TransactionList") ?? item.SelectSingleNode("Transactions");
					if (transactionList != null)
					{
						supply.TransactionList.Import(this, transactionList, m_DataFiles, supply);
					}
				}
			}
		}
	}

	private void ImportNestedOnlySections(cXMLImportSections Sections)
	{
		if (!ImportBulletRecords && ImportBulletCalibers)
		{
			foreach (XmlNode bulletNode in GetNodesFromCollections(new[] { "BulletList", "Bullets" }, "Bullet"))
			{
				cBullet bullet = GetBulletByIdentity(this, bulletNode, m_DataFiles);
				if (bullet != null && !bullet.Identity)
				{
					XmlNode caliberList = bulletNode.SelectSingleNode("BulletCaliberList")
						?? bulletNode.SelectSingleNode("BulletCalibers")
						?? bulletNode.SelectSingleNode("CaliberList")
						?? bulletNode.SelectSingleNode("Calibers");
					if (caliberList != null)
					{
						bullet.BulletCaliberList.Import(this, caliberList, m_DataFiles);
					}
				}
			}
		}
		if (!ImportFirearmRecords && (ImportFirearmCalibers || ImportFirearmBullets))
		{
			foreach (XmlNode firearmNode in GetNodesFromCollections(new[] { "FirearmList", "Firearms" }, "Firearm"))
			{
				cFirearm firearm = GetFirearmByIdentity(this, firearmNode, m_DataFiles);
				if (firearm == null)
				{
					continue;
				}
				if (ImportFirearmCalibers)
				{
					XmlNode caliberList = firearmNode.SelectSingleNode("FirearmCaliberList") ?? firearmNode.SelectSingleNode("FirearmCalibers");
					if (caliberList != null)
					{
						firearm.CaliberList.Import(this, caliberList, m_DataFiles);
					}
				}
				if (ImportFirearmBullets)
				{
					XmlNode bulletList = firearmNode.SelectSingleNode("FirearmBulletList") ?? firearmNode.SelectSingleNode("FirearmBullets");
					if (bulletList != null)
					{
						firearm.FirearmBulletList.Import(this, bulletList, m_DataFiles);
					}
				}
			}
		}
		if (!ImportAmmoRecords && ImportAmmoTests)
		{
			foreach (XmlNode ammoNode in GetNodesFromCollections(new[] { "AmmoList", "Ammunition" }, "Ammo"))
			{
				cAmmo ammo = GetAmmoByIdentity(this, ammoNode, m_DataFiles);
				if (ammo == null || ammo.Identity)
				{
					continue;
				}
				XmlNode tests = ammoNode.SelectSingleNode("AmmoTestList") ?? ammoNode.SelectSingleNode("AmmoTests");
				if (tests != null)
				{
					ammo.TestList.Import(this, tests, m_DataFiles, ammo);
				}
			}
		}
	}

	private IEnumerable<XmlNode> GetNodesFromCollections(string[] CollectionNames, string ItemName)
	{
		foreach (string collectionName in CollectionNames)
		{
			foreach (XmlNode collection in DocumentElement.SelectNodes(collectionName))
			{
				foreach (XmlNode item in collection.ChildNodes)
				{
					if (item.Name == ItemName)
					{
						yield return item;
					}
				}
			}
		}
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
		m_nAccessoryCount = 0;
		m_nAccessoryNewCount = 0;
		m_nAccessoryUpdateCount = 0;
		m_nAmmoCount = 0;
		m_nAmmoNewCount = 0;
		m_nAmmoUpdateCount = 0;
		m_nAmmoTestCount = 0;
		m_nAmmoTestNewCount = 0;
		m_nAmmoTestUpdateCount = 0;
		m_nBulletCount = 0;
		m_nBulletNewCount = 0;
		m_nBulletUpdateCount = 0;
		m_nBulletCaliberCount = 0;
		m_nBulletCaliberNewCount = 0;
		m_nBulletCaliberUpdateCount = 0;
		m_nManufacturerCount = 0;
		m_nManufacturerNewCount = 0;
		m_nManufacturerUpdateCount = 0;
		m_nCaliberCount = 0;
		m_nCaliberNewCount = 0;
		m_nCaliberUpdateCount = 0;
		m_nCaseCount = 0;
		m_nCaseNewCount = 0;
		m_nCaseUpdateCount = 0;
		m_nFirearmCount = 0;
		m_nFirearmNewCount = 0;
		m_nFirearmUpdateCount = 0;
		m_nFirearmCaliberCount = 0;
		m_nFirearmCaliberNewCount = 0;
		m_nFirearmCaliberUpdateCount = 0;
		m_nFirearmBulletCount = 0;
		m_nFirearmBulletNewCount = 0;
		m_nFirearmBulletUpdateCount = 0;
		m_nPowderCount = 0;
		m_nPowderNewCount = 0;
		m_nPowderUpdateCount = 0;
		m_nPrimerCount = 0;
		m_nPrimerNewCount = 0;
		m_nPrimerUpdateCount = 0;
		m_nToolCount = 0;
		m_nToolNewCount = 0;
		m_nToolUpdateCount = 0;
		m_nLoadCount = 0;
		m_nBatchCount = 0;
		m_nChargeCount = 0;
		m_nBatchTestCount = 0;
		m_nTransactionCount = 0;
		m_fContainsPreferences = false;
	}

	public bool Validate()
	{
		for (XmlNode xmlNode = FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Body")
			{
				xmlNode = xmlNode.FirstChild;
				if (xmlNode != null && xmlNode.InnerText.Contains("Reloader's WorkShop"))
				{
					return true;
				}
			}
		}
		return false;
	}
}
