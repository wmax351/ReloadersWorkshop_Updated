using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cFirearm : cGear, IComparable
{
	public enum eFireArmType
	{
		None = -1,
		Handgun,
		Rifle,
		Shotgun
	}

	public enum eTurretType
	{
		MOA,
		MilDot
	}

	private const string cm_strHandgun = "Handgun";

	private const string cm_strRifle = "Rifle";

	private const string cm_strShotgun = "Shotgun";

	private eFireArmType m_eFirearmType;

	private double m_dZeroRange = 25.0;

	private double m_dBarrelLength;

	private double m_dTwist = 1.0;

	private double m_dSightHeight = 0.8;

	private bool m_fScoped;

	private double m_dScopeClick = 0.25;

	private eTurretType m_eTurretType;

	private double m_dHeadSpace;

	private double m_dNeck;

	private double m_dTransferFees;

	private double m_dOtherFees;

	private cFirearmCaliberList m_FirearmCaliberList = new cFirearmCaliberList();

	private cFirearmBulletList m_FirearmBulletList = new cFirearmBulletList();

	private string m_strImageFile = "";

	private string m_strReceiverFinish = "";

	private string m_strBarrelFinish = "";

	private string m_strType = "";

	private string m_strAction = "";

	private string m_strHammer = "";

	private string m_strMagazine = "";

	private int m_nCapacity = 1;

	private bool m_fChecked;

	public override string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("" + base.CSVLine, ","), FirearmTypeString(m_eFirearmType)), ","), m_dBarrelLength.ToString()), ","), m_dTwist.ToString()), ","), m_dSightHeight.ToString()), m_fScoped ? ",Yes," : ",,"), m_dScopeClick.ToString()), ","), (m_eTurretType == eTurretType.MOA) ? "MOA," : "Mils,"), m_dZeroRange.ToString()), ","), m_dHeadSpace.ToString()), ","), m_dNeck.ToString()), ","), m_strReceiverFinish), ","), m_strBarrelFinish), ","), m_strType), ","), m_strAction), ","), m_strHammer), ","), m_strMagazine), ","), m_nCapacity.ToString()), ","), m_fChecked ? "Yes" : "");

	public static string CSVLineHeader => "Manufacturer,Model,Serial Number,Firearm Type,Barrel Length,Twist,Sight Height,Scoped,Scope Click, Turret Type,Zero Range,HeadSpace,Neck,Source,Purchase Date,Price,Receiver Finish,Barrel Finish,Type,Action,Hammer,Magazine,Capacity,Checked,Notes";

	public static string ExportName => "Firearm";

	public string Action
	{
		get
		{
			return m_strAction;
		}
		set
		{
			m_strAction = value;
		}
	}

	public string BarrelFinish
	{
		get
		{
			return m_strBarrelFinish;
		}
		set
		{
			m_strBarrelFinish = value;
		}
	}

	public double BarrelLength
	{
		get
		{
			return m_dBarrelLength;
		}
		set
		{
			m_dBarrelLength = value;
		}
	}

	public cFirearmCaliberList CaliberList
	{
		get
		{
			return m_FirearmCaliberList;
		}
		set
		{
			m_FirearmCaliberList = value;
		}
	}

	public int Capacity
	{
		get
		{
			return m_nCapacity;
		}
		set
		{
			m_nCapacity = value;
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

	public cFirearmBulletList FirearmBulletList
	{
		get
		{
			return m_FirearmBulletList;
		}
		set
		{
			m_FirearmBulletList = value;
		}
	}

	public eFireArmType FirearmType
	{
		get
		{
			return m_eFirearmType;
		}
		set
		{
			m_eFirearmType = value;
			SetDefaultDescription();
		}
	}

	public string Hammer
	{
		get
		{
			return m_strHammer;
		}
		set
		{
			m_strHammer = value;
		}
	}

	public double HeadSpace
	{
		get
		{
			return m_dHeadSpace;
		}
		set
		{
			if (value >= 0.0)
			{
				m_dHeadSpace = value;
			}
		}
	}

	public string ImageFile
	{
		get
		{
			return m_strImageFile;
		}
		set
		{
			m_strImageFile = value;
		}
	}

	public string ImageFileName
	{
		get
		{
			if (Manufacturer == null || string.IsNullOrEmpty(PartNumber) || string.IsNullOrEmpty(SerialNumber))
			{
				return "";
			}
			return $"{Manufacturer.ToString()} {PartNumber} ({SerialNumber})".Replace('/', '-').Replace('\\', '-').Replace(':', '-')
				.Replace('*', '-')
				.Replace('?', '-')
				.Replace('"', '-')
				.Replace('<', '-')
				.Replace('>', '-')
				.Replace('|', '-')
				.Replace('.', ' ');
		}
	}

	public string Magazine
	{
		get
		{
			return m_strMagazine;
		}
		set
		{
			m_strMagazine = value;
		}
	}

	public int MagazineCapacity
	{
		get
		{
			return m_nCapacity;
		}
		set
		{
			m_nCapacity = value;
		}
	}

	public double Neck
	{
		get
		{
			return m_dNeck;
		}
		set
		{
			if (value >= 0.0)
			{
				m_dNeck = value;
			}
		}
	}

	public double OtherFees
	{
		get
		{
			return m_dOtherFees;
		}
		set
		{
			m_dOtherFees = value;
		}
	}

	public cCaliber PrimaryCaliber
	{
		get
		{
			cCaliber result = null;
			if (m_FirearmCaliberList == null)
			{
				m_FirearmCaliberList = new cFirearmCaliberList();
			}
			foreach (cFirearmCaliber firearmCaliber in m_FirearmCaliberList)
			{
				if (firearmCaliber.Primary)
				{
					result = firearmCaliber.Caliber;
					break;
				}
			}
			return result;
		}
		set
		{
			foreach (cFirearmCaliber firearmCaliber in m_FirearmCaliberList)
			{
				if (firearmCaliber.Caliber.CompareTo(value) == 0)
				{
					firearmCaliber.Primary = true;
				}
				else
				{
					firearmCaliber.Primary = false;
				}
			}
		}
	}

	public string ReceiverFinish
	{
		get
		{
			return m_strReceiverFinish;
		}
		set
		{
			m_strReceiverFinish = value;
		}
	}

	public double ScopeClick
	{
		get
		{
			return m_dScopeClick;
		}
		set
		{
			m_dScopeClick = value;
		}
	}

	public bool Scoped
	{
		get
		{
			return m_fScoped;
		}
		set
		{
			m_fScoped = value;
		}
	}

	public double SightHeight
	{
		get
		{
			return m_dSightHeight;
		}
		set
		{
			m_dSightHeight = value;
		}
	}

	public double TransferFees
	{
		get
		{
			return m_dTransferFees;
		}
		set
		{
			m_dTransferFees = value;
		}
	}

	public string TurretClickString
	{
		get
		{
			if (m_fScoped)
			{
				switch (m_eTurretType)
				{
				case eTurretType.MOA:
					return $"{m_dScopeClick:F3} MOA";
				case eTurretType.MilDot:
					return $"{m_dScopeClick:F3} Mil";
				}
			}
			return "-";
		}
	}

	public eTurretType TurretType
	{
		get
		{
			return m_eTurretType;
		}
		set
		{
			m_eTurretType = value;
		}
	}

	public double Twist
	{
		get
		{
			return m_dTwist;
		}
		set
		{
			m_dTwist = value;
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

	public double ZeroRange
	{
		get
		{
			return m_dZeroRange;
		}
		set
		{
			m_dZeroRange = value;
		}
	}

	public override void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIdentityOnly = false)
	{
		if (XMLDocument != null && XMLParentElement != null && Manufacturer != null)
		{
			string text = ExportName;
			if (fIdentityOnly)
			{
				text += "Identity";
			}
			XmlElement xmlElement = XMLDocument.CreateElement(text, XMLParentElement);
			base.Export(XMLDocument, xmlElement, fIdentityOnly);
			XMLDocument.CreateElement("FirearmType", m_eFirearmType, xmlElement);
			if (!fIdentityOnly)
			{
				XMLDocument.CreateElement("BarrelLength", m_dBarrelLength, xmlElement);
				XMLDocument.CreateElement("Twist", m_dTwist, xmlElement);
				XMLDocument.CreateElement("SightHeight", m_dSightHeight, xmlElement);
				XMLDocument.CreateElement("Scoped", m_fScoped, xmlElement);
				XMLDocument.CreateElement("ScopeClick", m_dScopeClick, xmlElement);
				XMLDocument.CreateElement("TurretType", m_eTurretType, xmlElement);
				XMLDocument.CreateElement("ZeroRange", m_dZeroRange, xmlElement);
				XMLDocument.CreateElement("HeadSpace", m_dHeadSpace, xmlElement);
				XMLDocument.CreateElement("NeckSize", m_dNeck, xmlElement);
				XMLDocument.CreateElement("ReceiverFinish", m_strReceiverFinish, xmlElement);
				XMLDocument.CreateElement("BarrelFinish", m_strBarrelFinish, xmlElement);
				XMLDocument.CreateElement("Type", m_strType, xmlElement);
				XMLDocument.CreateElement("Action", m_strAction, xmlElement);
				XMLDocument.CreateElement("Hammer", m_strHammer, xmlElement);
				XMLDocument.CreateElement("Magazine", m_strMagazine, xmlElement);
				XMLDocument.CreateElement("Capacity", m_nCapacity, xmlElement);
				XMLDocument.CreateElement("TransferFees", m_dTransferFees, xmlElement);
				XMLDocument.CreateElement("OtherFees", m_dOtherFees, xmlElement);
				XMLDocument.CreateElement("Checked", m_fChecked, xmlElement);
				m_FirearmCaliberList.Export(XMLDocument, xmlElement);
				m_FirearmBulletList.Export(XMLDocument, xmlElement);
			}
		}
	}

	public override bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		base.Import(XMLDocument, XMLThisNode, DataFiles);
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "FirearmType":
				XMLDocument.Import(xmlNode, out m_eFirearmType);
				SetDefaultDescription();
				break;
			case "BarrelLength":
				XMLDocument.Import(xmlNode, out m_dBarrelLength);
				break;
			case "Twist":
				XMLDocument.Import(xmlNode, out m_dTwist);
				break;
			case "SightHeight":
				XMLDocument.Import(xmlNode, out m_dSightHeight);
				break;
			case "Scoped":
				XMLDocument.Import(xmlNode, out m_fScoped);
				break;
			case "ScopeClick":
				XMLDocument.Import(xmlNode, out m_dScopeClick);
				break;
			case "TurretType":
				XMLDocument.Import(xmlNode, out m_eTurretType);
				break;
			case "ZeroRange":
				XMLDocument.Import(xmlNode, out m_dZeroRange);
				break;
			case "HeadSpace":
			case "Headspace":
				XMLDocument.Import(xmlNode, out m_dHeadSpace);
				break;
			case "Neck":
			case "NeckSize":
				XMLDocument.Import(xmlNode, out m_dNeck);
				break;
			case "ReceiverFinish":
				XMLDocument.Import(xmlNode, out m_strReceiverFinish);
				break;
			case "BarrelFinish":
				XMLDocument.Import(xmlNode, out m_strBarrelFinish);
				break;
			case "Type":
				XMLDocument.Import(xmlNode, out m_strType);
				break;
			case "Action":
				XMLDocument.Import(xmlNode, out m_strAction);
				break;
			case "Hammer":
				XMLDocument.Import(xmlNode, out m_strHammer);
				break;
			case "Magazine":
				XMLDocument.Import(xmlNode, out m_strMagazine);
				break;
			case "Capacity":
				XMLDocument.Import(xmlNode, out m_nCapacity);
				break;
			case "TransferFees":
				XMLDocument.Import(xmlNode, out m_dTransferFees);
				break;
			case "OtherFees":
				XMLDocument.Import(xmlNode, out m_dOtherFees);
				break;
			case "Checked":
				XMLDocument.Import(xmlNode, out m_fChecked);
				break;
			case "FirearmCalibers":
			case "FirearmCaliberList":
				if (XMLDocument.ImportFirearmCalibers)
				{
					m_FirearmCaliberList.Import(XMLDocument, xmlNode, DataFiles);
					SetDefaultDescription();
				}
				break;
			case "FirearmBullets":
			case "FirearmBulletList":
				if (XMLDocument.ImportFirearmBullets)
				{
					m_FirearmBulletList.Import(XMLDocument, xmlNode, DataFiles);
				}
				break;
			}
		}
		return Validate(Identity);
	}

	public cFirearm(bool fIdentity = false)
		: base(eGearTypes.Firearm, fIdentity)
	{
	}

	public cFirearm(cFirearm Firearm)
		: base(Firearm)
	{
		Copy(Firearm);
	}

	public bool AddCaliber(cCaliber Caliber)
	{
		if (Caliber == null)
		{
			return false;
		}
		bool flag = false;
		foreach (cFirearmCaliber firearmCaliber in m_FirearmCaliberList)
		{
			if (firearmCaliber.Caliber.CompareTo(Caliber) == 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			cFirearmCaliber cFirearmCaliber2 = new cFirearmCaliber();
			cFirearmCaliber2.Caliber = Caliber;
			if (m_FirearmCaliberList.Count == 0)
			{
				cFirearmCaliber2.Primary = true;
			}
			m_FirearmCaliberList.Add(cFirearmCaliber2);
			return true;
		}
		return false;
	}

	public int Append(cFirearm Firearm, bool fCountOnly = false)
	{
		int num = Append((cGear)Firearm, false);
		if (m_dBarrelLength == 0.0 && Firearm.m_dBarrelLength != 0.0)
		{
			if (!fCountOnly)
			{
				m_dBarrelLength = Firearm.m_dBarrelLength;
			}
			num++;
		}
		if (!m_fScoped && Firearm.m_fScoped)
		{
			if (!fCountOnly)
			{
				m_fScoped = Firearm.m_fScoped;
			}
			num++;
		}
		if (m_dTwist == 0.0 && Firearm.m_dTwist != 0.0)
		{
			if (!fCountOnly)
			{
				m_dTwist = Firearm.m_dTwist;
			}
			num++;
		}
		if (m_dSightHeight == 0.0 && Firearm.m_dSightHeight != 0.0)
		{
			if (!fCountOnly)
			{
				m_dSightHeight = Firearm.m_dSightHeight;
			}
			num++;
		}
		if (m_dScopeClick == 0.0 && Firearm.m_dScopeClick != 0.0)
		{
			if (!fCountOnly)
			{
				m_dScopeClick = Firearm.m_dScopeClick;
			}
			num++;
		}
		if (m_dZeroRange == 0.0 && Firearm.m_dZeroRange != 0.0)
		{
			if (!fCountOnly)
			{
				m_dZeroRange = Firearm.m_dZeroRange;
			}
			num++;
		}
		if (m_dHeadSpace == 0.0 && Firearm.m_dHeadSpace != 0.0)
		{
			if (!fCountOnly)
			{
				m_dHeadSpace = Firearm.m_dHeadSpace;
			}
			num++;
		}
		if (m_dNeck == 0.0 && Firearm.m_dNeck != 0.0)
		{
			if (!fCountOnly)
			{
				m_dNeck = Firearm.m_dNeck;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strImageFile) && !string.IsNullOrEmpty(Firearm.m_strImageFile))
		{
			if (!fCountOnly)
			{
				m_strImageFile = Firearm.m_strImageFile;
			}
			num++;
		}
		if (m_dTransferFees == 0.0 && Firearm.m_dTransferFees != 0.0)
		{
			if (!fCountOnly)
			{
				m_dTransferFees = Firearm.m_dTransferFees;
			}
			num++;
		}
		if (m_dOtherFees == 0.0 && Firearm.m_dOtherFees != 0.0)
		{
			if (!fCountOnly)
			{
				m_dOtherFees = Firearm.m_dOtherFees;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strReceiverFinish) && !string.IsNullOrEmpty(Firearm.m_strReceiverFinish))
		{
			if (!fCountOnly)
			{
				m_strReceiverFinish = Firearm.m_strReceiverFinish;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strBarrelFinish) && !string.IsNullOrEmpty(Firearm.m_strBarrelFinish))
		{
			if (!fCountOnly)
			{
				m_strBarrelFinish = Firearm.m_strBarrelFinish;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strType) && !string.IsNullOrEmpty(Firearm.m_strType))
		{
			if (!fCountOnly)
			{
				m_strType = Firearm.m_strType;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strAction) && !string.IsNullOrEmpty(Firearm.m_strAction))
		{
			if (!fCountOnly)
			{
				m_strAction = Firearm.m_strAction;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strHammer) && !string.IsNullOrEmpty(Firearm.m_strHammer))
		{
			if (!fCountOnly)
			{
				m_strHammer = Firearm.m_strHammer;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strMagazine) && !string.IsNullOrEmpty(Firearm.m_strMagazine))
		{
			if (!fCountOnly)
			{
				m_strMagazine = Firearm.m_strMagazine;
			}
			num++;
		}
		if (m_nCapacity == 0 && Firearm.m_nCapacity != 0)
		{
			if (!fCountOnly)
			{
				m_nCapacity = Firearm.m_nCapacity;
			}
			num++;
		}
		return num;
	}

	public bool CanUseBullet(cBullet Bullet)
	{
		if (Bullet != null)
		{
			foreach (cFirearmCaliber firearmCaliber in m_FirearmCaliberList)
			{
				if (Bullet.HasCaliber(firearmCaliber.Caliber))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static int Comparer(cFirearm Firearm1, cFirearm Firearm2)
	{
		if (Firearm1 == null)
		{
			if (Firearm2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Firearm2 == null)
		{
			return 1;
		}
		return Firearm1.CompareTo(Firearm2);
	}

	public override int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		cFirearm cFirearm2 = (cFirearm)obj;
		int num = base.CompareTo(cFirearm2);
		if (num == 0)
		{
			num = m_eFirearmType.CompareTo(cFirearm2.m_eFirearmType);
		}
		return num;
	}

	public void Copy(cFirearm Firearm)
	{
		base.Copy(Firearm);
		m_eFirearmType = Firearm.m_eFirearmType;
		m_dBarrelLength = Firearm.m_dBarrelLength;
		m_fScoped = Firearm.m_fScoped;
		m_dTwist = Firearm.m_dTwist;
		m_eTurretType = Firearm.m_eTurretType;
		m_dSightHeight = Firearm.m_dSightHeight;
		m_dScopeClick = Firearm.m_dScopeClick;
		m_dZeroRange = Firearm.m_dZeroRange;
		m_dHeadSpace = Firearm.m_dHeadSpace;
		m_dNeck = Firearm.m_dNeck;
		m_FirearmCaliberList = new cFirearmCaliberList(Firearm.m_FirearmCaliberList);
		m_FirearmBulletList = new cFirearmBulletList(Firearm.m_FirearmBulletList);
		m_strImageFile = Firearm.m_strImageFile;
		m_dTransferFees = Firearm.m_dTransferFees;
		m_dOtherFees = Firearm.m_dOtherFees;
		m_strReceiverFinish = Firearm.m_strReceiverFinish;
		m_strBarrelFinish = Firearm.m_strBarrelFinish;
		m_strType = Firearm.m_strType;
		m_strAction = Firearm.m_strAction;
		m_strHammer = Firearm.m_strHammer;
		m_strMagazine = Firearm.m_strMagazine;
		m_nCapacity = Firearm.m_nCapacity;
	}

	public static eFireArmType FirearmTypeFromString(string strFirearmType)
	{
		return strFirearmType switch
		{
			"Handgun" => eFireArmType.Handgun, 
			"Rifle" => eFireArmType.Rifle, 
			"Shotgun" => eFireArmType.Shotgun, 
			_ => eFireArmType.None, 
		};
	}

	public static string FirearmTypeString(eFireArmType eFirearmType)
	{
		return eFirearmType switch
		{
			eFireArmType.Handgun => "Handgun", 
			eFireArmType.Rifle => "Rifle", 
			eFireArmType.Shotgun => "Shotgun", 
			_ => "Unknown", 
		};
	}

	public bool HasBullet(cBullet Bullet, cCaliber Caliber)
	{
		if (Bullet == null || Caliber == null)
		{
			return false;
		}
		foreach (cFirearmBullet firearmBullet in m_FirearmBulletList)
		{
			if (firearmBullet.Bullet.CompareTo(Bullet) == 0 && firearmBullet.Caliber.CompareTo(Caliber) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasCaliber(cCaliber Caliber)
	{
		if (Caliber == null)
		{
			return false;
		}
		if (m_FirearmCaliberList == null)
		{
			m_FirearmCaliberList = new cFirearmCaliberList();
		}
		foreach (cFirearmCaliber firearmCaliber in m_FirearmCaliberList)
		{
			if (firearmCaliber.Caliber.CompareTo(Caliber) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveCaliber(cFirearmCaliber FirearmCaliber)
	{
		if (FirearmCaliber == null)
		{
			return;
		}
		cCaliber caliber = FirearmCaliber.Caliber;
		m_FirearmCaliberList.Remove(FirearmCaliber);
		bool flag = false;
		foreach (cFirearmCaliber firearmCaliber in m_FirearmCaliberList)
		{
			if (firearmCaliber.Primary)
			{
				flag = true;
				break;
			}
		}
		if (!flag && m_FirearmCaliberList.Count > 0)
		{
			m_FirearmCaliberList[0].Primary = true;
		}
		bool flag2;
		do
		{
			flag2 = false;
			foreach (cFirearmBullet firearmBullet in m_FirearmBulletList)
			{
				if (firearmBullet.Caliber.CompareTo(caliber) == 0)
				{
					m_FirearmBulletList.Remove(firearmBullet);
					flag2 = true;
					break;
				}
			}
		}
		while (flag2);
	}

	public override bool ResolveIdentities(cDataFiles Datafiles)
	{
		return false;
	}

	public override void SetDefaultDescription()
	{
		if (!string.IsNullOrEmpty(Description) && Description != "Handgun" && Description != "Pistol" && Description != "Revolver" && Description != "Rifle" && Description != "Shotgun" && Description != "Other Firearm Type")
		{
			return;
		}
		switch (m_eFirearmType)
		{
		case eFireArmType.Handgun:
			Description = "Handgun";
			if (PrimaryCaliber != null)
			{
				Description = (PrimaryCaliber.Pistol ? "Pistol" : "Revolver");
			}
			break;
		case eFireArmType.Rifle:
			Description = "Rifle";
			break;
		case eFireArmType.Shotgun:
			Description = "Shotgun";
			break;
		default:
			Description = "Other Firearm Type";
			break;
		}
	}

	public bool Synch(cBullet Bullet)
	{
		bool result = false;
		foreach (cFirearmBullet firearmBullet in m_FirearmBulletList)
		{
			result = firearmBullet.Synch(Bullet);
		}
		return result;
	}

	public bool Synch(cCaliber Caliber)
	{
		if (m_FirearmCaliberList == null)
		{
			m_FirearmCaliberList = new cFirearmCaliberList();
		}
		foreach (cFirearmCaliber firearmCaliber in m_FirearmCaliberList)
		{
			if (firearmCaliber.Caliber != null && firearmCaliber.Caliber.CompareTo(Caliber) == 0)
			{
				firearmCaliber.Caliber = Caliber;
				return true;
			}
		}
		return false;
	}

	public string ToShortString()
	{
		return string.Format("{0} {1}", (Manufacturer != null) ? Manufacturer.Name : "", PartNumber);
	}

	public override string ToString()
	{
		return string.Format("{0} {1} ({2})", (Manufacturer != null) ? Manufacturer.Name : "", PartNumber, SerialNumber);
	}

	public string ToLongString()
	{
		return ToString() + $" - {PrimaryCaliber.ToString()}";
	}

	public static eTurretType TurretTypeFromString(string strType)
	{
		if (!(strType == "MOA"))
		{
			return eTurretType.MilDot;
		}
		return eTurretType.MOA;
	}

	public static string TurretTypeString(eTurretType eType)
	{
		if (eType != eTurretType.MOA)
		{
			return "Mil";
		}
		return "MOA";
	}

	public override bool Validate(bool fIdentityOK = false)
	{
		if (m_eFirearmType == eFireArmType.None)
		{
			return false;
		}
		if (!base.Validate(fIdentityOK))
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
		if (m_dBarrelLength <= 0.0)
		{
			return false;
		}
		if (m_dTwist <= 0.0 && m_eFirearmType != eFireArmType.Shotgun)
		{
			return false;
		}
		if (m_FirearmCaliberList.Count == 0)
		{
			return false;
		}
		return true;
	}
}
