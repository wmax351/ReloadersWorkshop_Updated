using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cAmmo : cSupply, IComparable
{
	private string m_strPartNumber = "";

	private string m_strType = "";

	private int m_nBatchID;

	private bool m_fReload;

	private cCaliber m_Caliber;

	private double m_dBallisticCoefficient;

	private double m_dBulletDiameter;

	private double m_dBulletWeight;

	private cAmmoTestList m_TestList = new cAmmoTestList();

	[System.Runtime.Serialization.OptionalField]
	private bool m_fArchived;

	public bool Archived { get => m_fArchived; set => m_fArchived = value; }

	public override string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(base.CSVLine + m_strPartNumber, ","), m_strType), ","), m_Caliber.Name), ","), m_nBatchID.ToString()), ","), m_fReload ? "Yes," : "-,"), m_dBulletDiameter.ToString()), ","), m_dBulletWeight.ToString()), ","), m_dBallisticCoefficient.ToString());

	public static string CSVLineHeader => "Manufacturer,Part Number,Type,Batch ID,Reload?,Caliber,Bullet Diameter,Bullet Weight,Ballistic Coefficient";

	public static string ExportName => "Ammo";

	public double BallisticCoefficient
	{
		get
		{
			return m_dBallisticCoefficient;
		}
		set
		{
			m_dBallisticCoefficient = value;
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
			m_fReload = m_nBatchID != 0;
		}
	}

	public double BulletDiameter
	{
		get
		{
			if (m_Caliber != null && (m_dBulletDiameter < Caliber.MinBulletDiameter || m_dBulletDiameter > Caliber.MaxBulletDiameter))
			{
				m_dBulletDiameter = m_Caliber.MinBulletDiameter;
			}
			return m_dBulletDiameter;
		}
		set
		{
			m_dBulletDiameter = value;
		}
	}

	public double BulletWeight
	{
		get
		{
			if (m_Caliber != null && (m_dBulletWeight < Caliber.MinBulletWeight || m_dBulletWeight > Caliber.MaxBulletWeight))
			{
				m_dBulletWeight = m_Caliber.MinBulletWeight;
			}
			return m_dBulletWeight;
		}
		set
		{
			m_dBulletWeight = value;
		}
	}

	public cCaliber Caliber
	{
		get
		{
			return m_Caliber;
		}
		set
		{
			m_Caliber = value;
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

	public bool Reload
	{
		get
		{
			return m_fReload;
		}
		set
		{
			m_fReload = value;
		}
	}

	public cAmmoTestList TestList
	{
		get
		{
			return m_TestList;
		}
		set
		{
			m_TestList = value;
		}
	}

	public string Type
	{
		get
		{
			return m_strType;
		}
		set
		{
			m_strType = value;
		}
	}

	public override void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIdentityOnly = false, bool fIncludeTransactions = true)
	{
		string text = ExportName;
		if (fIdentityOnly)
		{
			text += "Identity";
		}
		XmlElement xmlElement = XMLDocument.CreateElement(text, XMLParentElement);
		base.Export(XMLDocument, xmlElement, fIdentityOnly, fIncludeTransactions);
		if (string.IsNullOrEmpty(m_strPartNumber))
		{
			m_strPartNumber = m_strType;
		}
		XMLDocument.CreateElement("PartNumber", m_strPartNumber, xmlElement);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("Type", m_strType, xmlElement);
			m_Caliber.Export(XMLDocument, xmlElement, fIdentityOnly: true);
			XMLDocument.CreateElement("BatchID", m_nBatchID, xmlElement);
			XMLDocument.CreateElement("Reload", m_fReload, xmlElement);
			XMLDocument.CreateElement("BulletDiameter", m_dBulletDiameter, xmlElement);
			XMLDocument.CreateElement("BulletWeight", m_dBulletWeight, xmlElement);
			XMLDocument.CreateElement("BallisticCoefficient", m_dBallisticCoefficient, xmlElement);
			XMLDocument.CreateElement("Archived", m_fArchived, xmlElement);
			m_TestList.Export(XMLDocument, xmlElement);
		}
	}

	public override bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		base.Import(XMLDocument, XMLThisNode, DataFiles);
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "CaliberIdentity":
				m_Caliber = cRWXMLDocument.GetCaliberByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "PartNumber":
				XMLDocument.Import(xmlNode, out m_strPartNumber);
				break;
			case "Type":
				XMLDocument.Import(xmlNode, out m_strType);
				break;
			case "BatchID":
				XMLDocument.Import(xmlNode, out m_nBatchID);
				break;
			case "Reload":
				XMLDocument.Import(xmlNode, out m_fReload);
				break;
			case "BulletDiameter":
				XMLDocument.Import(xmlNode, out m_dBulletDiameter);
				break;
			case "BulletWeight":
				XMLDocument.Import(xmlNode, out m_dBulletWeight);
				break;
			case "BallisticCoefficient":
				XMLDocument.Import(xmlNode, out m_dBallisticCoefficient);
				break;
			case "Archived":
				XMLDocument.Import(xmlNode, out m_fArchived);
				break;
			case "AmmoTests":
			case "AmmoTestList":
				if (XMLDocument.ImportAmmoTests)
				{
					m_TestList.Import(XMLDocument, xmlNode, DataFiles, this);
				}
				break;
			}
		}
		return Validate();
	}

	public cAmmo(bool fIdentity = false)
		: base(eSupplyTypes.Ammo, fIdentity)
	{
	}

	public cAmmo(cManufacturer BatchManufacturer, cBatch Batch)
		: base(eSupplyTypes.Ammo)
	{
		FirearmType = Batch.Load.FirearmType;
		Manufacturer = BatchManufacturer;
		m_strPartNumber = $"Batch {Batch.BatchID:G0}";
		m_strType = Batch.Load.Bullet.ToShortString();
		m_nBatchID = Batch.BatchID;
		m_Caliber = Batch.Load.Caliber;
		m_dBulletDiameter = Batch.Load.Bullet.Diameter;
		m_dBulletWeight = Batch.Load.Bullet.Weight;
		m_dBallisticCoefficient = Batch.Load.Bullet.BallisticCoefficient;
		m_fReload = true;
	}

	public cAmmo(cAmmo Ammo)
		: base(Ammo)
	{
		Copy(Ammo);
	}

	public int Append(cAmmo Ammo, bool fCountOnly = false)
	{
		int num = 0;
		if (string.IsNullOrWhiteSpace(ShortName) && !string.IsNullOrWhiteSpace(Ammo.ShortName))
		{
			if (!fCountOnly) ShortName = Ammo.ShortName;
			num++;
		}
		if (m_dBallisticCoefficient == 0.0 && Ammo.m_dBallisticCoefficient != 0.0)
		{
			if (!fCountOnly)
			{
				m_dBallisticCoefficient = Ammo.m_dBallisticCoefficient;
			}
			num++;
		}
		if (m_dBulletDiameter == 0.0 && Ammo.m_dBulletDiameter != 0.0)
		{
			if (!fCountOnly)
			{
				m_dBulletDiameter = Ammo.m_dBulletDiameter;
			}
			num++;
		}
		if (m_dBulletWeight == 0.0 && Ammo.m_dBulletWeight != 0.0)
		{
			if (!fCountOnly)
			{
				m_dBulletWeight = Ammo.m_dBulletWeight;
			}
			num++;
		}
		return num;
	}

	public void Copy(cAmmo Ammo, bool fCopyBase = true)
	{
		if (fCopyBase)
		{
			Copy((cSupply)Ammo);
		}
		m_strPartNumber = Ammo.m_strPartNumber;
		m_strType = Ammo.m_strType;
		m_nBatchID = Ammo.m_nBatchID;
		m_fReload = Ammo.m_fReload;
		m_Caliber = Ammo.m_Caliber;
		m_dBallisticCoefficient = Ammo.m_dBallisticCoefficient;
		m_dBulletDiameter = Ammo.m_dBulletDiameter;
		m_dBulletWeight = Ammo.m_dBulletWeight;
		m_fArchived = Ammo.m_fArchived;
		m_TestList = new cAmmoTestList(Ammo.m_TestList);
	}

	public static int Comparer(cAmmo Ammo1, cAmmo Ammo2)
	{
		if (Ammo1 == null)
		{
			if (Ammo2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Ammo2 == null)
		{
			return 1;
		}
		return Ammo1.CompareTo(Ammo2);
	}

	public override int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		cSupply cSupply2 = (cSupply)obj;
		int num = base.CompareTo(cSupply2);
		if (num == 0)
		{
			cAmmo cAmmo2 = (cAmmo)cSupply2;
			num = cDataFiles.ComparePartNumbers(m_strPartNumber, cAmmo2.m_strPartNumber);
		}
		return num;
	}

	public override bool ResolveIdentities(cDataFiles DataFiles)
	{
		bool flag = base.ResolveIdentities(DataFiles);
		if (m_Caliber.Identity)
		{
			foreach (cCaliber caliber in DataFiles.CaliberList)
			{
				if (!caliber.Identity && caliber.CompareTo(m_Caliber) == 0)
				{
					m_Caliber = caliber;
					flag = true;
					break;
				}
			}
		}
		return m_TestList.ResolveIdentities(DataFiles) || flag;
	}

	public bool Synch(cCaliber Caliber)
	{
		if (Caliber != null && Caliber.CompareTo(m_Caliber) == 0)
		{
			m_Caliber = Caliber;
			return true;
		}
		return false;
	}

	public void Synch(cFirearm Firearm)
	{
		if (Firearm == null)
		{
			return;
		}
		foreach (cAmmoTest test in m_TestList)
		{
			if (Firearm.CompareTo(test.Firearm) == 0)
			{
				test.Firearm = Firearm;
			}
		}
	}

	public override bool Synch(cManufacturer CheckManufacturer)
	{
		if ((Manufacturer == null || BatchID != 0) && CheckManufacturer.Name == "Batch Editor")
		{
			Manufacturer = CheckManufacturer;
			return true;
		}
		if (Manufacturer.CompareTo(CheckManufacturer) == 0)
		{
			Manufacturer = CheckManufacturer;
			return true;
		}
		return false;
	}

	public string ToShortString()
	{
		if (m_nBatchID != 0)
		{
			return $"{m_strPartNumber} - {m_Caliber.HeadStamp}";
		}
		return $"{Manufacturer.Name} {m_strPartNumber}, {m_Caliber.HeadStamp}";
	}

	public override string ToString()
	{
		if (m_nBatchID != 0)
		{
			return $"{m_strPartNumber} - {m_Caliber.ToString()}";
		}
		return string.Format("{0} #{1}, {2} - {3}", (Manufacturer != null) ? Manufacturer.Name : "Batch Editor", m_strPartNumber, m_strType, m_Caliber.ToString());
	}

	public override bool Validate(bool fIdentityOK = false)
	{
		if (!base.Validate(fIdentityOK))
		{
			return false;
		}
		if (m_Caliber == null || string.IsNullOrEmpty(m_strPartNumber) || string.IsNullOrEmpty(m_strType))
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
		if (m_dBulletDiameter <= 0.0 || m_dBulletWeight <= 0.0)
		{
			return false;
		}
		return true;
	}
}
