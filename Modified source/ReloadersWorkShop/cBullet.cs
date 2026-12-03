using System;
using System.Xml;
using CommonLib.Conversions;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

[Serializable]
public class cBullet : cSupply
{
	private static double sm_dMinBulletWeight = MinBulletWeight;

	private static double sm_dMaxBulletWeight = MaxBulletWeight;

	private string m_strPartNumber = "";

	private string m_strType = "";

	private double m_dDiameter;

	private double m_dLength;

	private double m_dWeight;

	private double m_dBallisticCoefficient;

	private bool m_fSelfCast;

	private int m_nTopPunch;

	private cBulletCaliberList m_BulletCaliberList = new cBulletCaliberList();

	public override string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(base.CSVLine + m_strPartNumber, ","), m_strType), ","), m_fSelfCast ? "Yes" : ""), ","), m_nTopPunch.ToString()), ","), m_dDiameter.ToString()), ","), m_dLength.ToString()), ","), m_dWeight.ToString()), ","), m_dBallisticCoefficient.ToString());

	public static string CSVLineHeader => cSupply.CSVSupplyLineHeader + "Part Number,Type,Self Cast,Top Punch,Diameter,Length,Weight,Ballistic Coefficient";

	public static string ExportName => "Bullet";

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

	public cBulletCaliberList BulletCaliberList
	{
		get
		{
			return m_BulletCaliberList;
		}
		set
		{
			m_BulletCaliberList = value;
		}
	}

	public double Diameter
	{
		get
		{
			return m_dDiameter;
		}
		set
		{
			m_dDiameter = value;
		}
	}

	public double Length
	{
		get
		{
			return m_dLength;
		}
		set
		{
			m_dLength = value;
		}
	}

	public static double MaxBulletWeight => sm_dMinBulletWeight;

	public static double MinBulletWeight => sm_dMinBulletWeight;

	public string PartNumber
	{
		get
		{
			if (m_strPartNumber == null)
			{
				m_strPartNumber = "";
			}
			return m_strPartNumber;
		}
		set
		{
			m_strPartNumber = value;
		}
	}

	public double SectionalDensity => CalculateSectionalDensity(m_dDiameter, m_dWeight);

	public bool SelfCast
	{
		get
		{
			return m_fSelfCast;
		}
		set
		{
			m_fSelfCast = value;
		}
	}

	public int TopPunch
	{
		get
		{
			return m_nTopPunch;
		}
		set
		{
			m_nTopPunch = value;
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

	public double Weight
	{
		get
		{
			return m_dWeight;
		}
		set
		{
			m_dWeight = value;
		}
	}

	public override void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIdentityOnly = false, bool fIncludeTransactions = true)
	{
		string text = ExportName;
		if (fIdentityOnly)
		{
			text += "Identity";
		}
		XmlElement xmlElement = XMLDocument.CreateElement(text);
		XMLParentElement.AppendChild(xmlElement);
		base.Export(XMLDocument, xmlElement, fIdentityOnly, fIncludeTransactions);
		XMLDocument.CreateElement("PartNumber", m_strPartNumber, xmlElement);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("Type", m_strType, xmlElement);
			XMLDocument.CreateElement("SelfCast", m_fSelfCast, xmlElement);
			XMLDocument.CreateElement("TopPunch", m_nTopPunch, xmlElement);
			XMLDocument.CreateElement("Diameter", m_dDiameter, xmlElement);
			XMLDocument.CreateElement("Length", m_dLength, xmlElement);
			XMLDocument.CreateElement("Weight", m_dWeight, xmlElement);
			XMLDocument.CreateElement("BallisticCoefficient", m_dBallisticCoefficient, xmlElement);
			m_BulletCaliberList.Export(XMLDocument, xmlElement);
		}
	}

	public override bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		XmlNode xmlNode = XMLThisNode.FirstChild;
		base.Import(XMLDocument, XMLThisNode, DataFiles);
		while (xmlNode != null)
		{
			switch (xmlNode.Name)
			{
			case "PartNumber":
				XMLDocument.Import(xmlNode, out m_strPartNumber);
				break;
			case "Type":
				XMLDocument.Import(xmlNode, out m_strType);
				break;
			case "SelfCast":
				XMLDocument.Import(xmlNode, out m_fSelfCast);
				break;
			case "TopPunch":
				XMLDocument.Import(xmlNode, out m_fSelfCast);
				break;
			case "Diameter":
				XMLDocument.Import(xmlNode, out m_dDiameter);
				break;
			case "Length":
				XMLDocument.Import(xmlNode, out m_dLength);
				break;
			case "Weight":
				XMLDocument.Import(xmlNode, out m_dWeight);
				break;
			case "BallisticCoefficient":
				XMLDocument.Import(xmlNode, out m_dBallisticCoefficient);
				break;
			case "Calibers":
			case "CaliberList":
			case "BulletCalibers":
			case "BulletCaliberList":
				if (XMLDocument.ImportBulletCalibers)
				{
					m_BulletCaliberList.Import(XMLDocument, xmlNode, DataFiles);
				}
				break;
			}
			xmlNode = xmlNode.NextSibling;
		}
		return Validate(Identity);
	}

	public cBullet(bool fIdentity = false)
		: base(eSupplyTypes.Bullets, fIdentity)
	{
	}

	public cBullet(cBullet Bullet)
		: base(Bullet)
	{
		Copy(Bullet, fCopyBase: false);
	}

	public int Append(cBullet Bullet, bool fCountOnly = false)
	{
		int num = Append((cSupply)Bullet, fCountOnly);
		if (string.IsNullOrEmpty(m_strType) && !string.IsNullOrEmpty(Bullet.m_strType))
		{
			m_strType = Bullet.m_strType;
			num++;
		}
		if (m_dDiameter == 0.0 && m_dDiameter != 0.0)
		{
			m_dDiameter = Bullet.m_dDiameter;
			num++;
		}
		if (m_dLength == 0.0 && Bullet.m_dLength != 0.0)
		{
			m_dLength = Bullet.m_dLength;
			num++;
		}
		if (m_dWeight == 0.0 && Bullet.m_dWeight != 0.0)
		{
			m_dWeight = Bullet.m_dWeight;
			num++;
		}
		if (m_dBallisticCoefficient == 0.0 && Bullet.m_dBallisticCoefficient != 0.0)
		{
			m_dBallisticCoefficient = Bullet.m_dBallisticCoefficient;
			num++;
		}
		if (!m_fSelfCast && Bullet.m_fSelfCast)
		{
			m_fSelfCast = Bullet.m_fSelfCast;
			num++;
		}
		if (m_nTopPunch == 0 && Bullet.m_nTopPunch != 0)
		{
			m_nTopPunch = Bullet.m_nTopPunch;
			num++;
		}
		return num;
	}

	public cBulletCaliber BulletCaliber(cCaliber Caliber)
	{
		if (m_BulletCaliberList == null)
		{
			m_BulletCaliberList = new cBulletCaliberList();
		}
		cBulletCaliber result = null;
		foreach (cBulletCaliber bulletCaliber in m_BulletCaliberList)
		{
			if (bulletCaliber.Caliber.CompareTo(Caliber) == 0)
			{
				result = bulletCaliber;
				break;
			}
		}
		return result;
	}

	public static double CalculateSectionalDensity(double dDiameter, double dWeight)
	{
		double num = 0.0;
		try
		{
			return dWeight / (7000.0 * (dDiameter * dDiameter));
		}
		catch
		{
			return 0.0;
		}
	}

	public bool CanBeCaliber(cCaliber Caliber)
	{
		if (FirearmType == Caliber.FirearmType && m_dDiameter >= Caliber.MinBulletDiameter && m_dDiameter <= Caliber.MaxBulletDiameter)
		{
			return true;
		}
		return false;
	}

	public static int Comparer(cBullet Bullet1, cBullet Bullet2)
	{
		if (Bullet1 == null)
		{
			if (Bullet2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Bullet2 == null)
		{
			return 1;
		}
		return Bullet1.CompareTo(Bullet2);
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
			cBullet cBullet2 = (cBullet)cSupply2;
			num = (string.IsNullOrEmpty(m_strPartNumber) ? ((!string.IsNullOrEmpty(cBullet2.m_strPartNumber)) ? (-1) : 0) : (string.IsNullOrEmpty(cBullet2.m_strPartNumber) ? 1 : cDataFiles.ComparePartNumbers(m_strPartNumber, cBullet2.m_strPartNumber)));
		}
		return num;
	}

	public void Copy(cBullet Bullet, bool fCopyBase = true)
	{
		if (fCopyBase)
		{
			Copy((cSupply)Bullet);
		}
		m_strPartNumber = Bullet.m_strPartNumber;
		m_strType = Bullet.m_strType;
		m_dDiameter = Bullet.m_dDiameter;
		m_dLength = Bullet.m_dLength;
		m_dWeight = Bullet.m_dWeight;
		m_dBallisticCoefficient = Bullet.m_dBallisticCoefficient;
		m_fSelfCast = Bullet.m_fSelfCast;
		m_nTopPunch = Bullet.m_nTopPunch;
		if (Bullet.BulletCaliberList != null)
		{
			m_BulletCaliberList = new cBulletCaliberList(Bullet.BulletCaliberList);
		}
		else
		{
			m_BulletCaliberList = new cBulletCaliberList();
		}
	}

	public bool HasCaliber(cCaliber Caliber, bool fHideCalibers = false)
	{
		if (m_BulletCaliberList == null)
		{
			m_BulletCaliberList = new cBulletCaliberList();
		}
		foreach (cBulletCaliber bulletCaliber in m_BulletCaliberList)
		{
			if (bulletCaliber.CompareTo(Caliber) == 0 && (!fHideCalibers || bulletCaliber.Caliber.Checked))
			{
				return true;
			}
		}
		return false;
	}

	public override bool ResolveIdentities(cDataFiles DataFiles)
	{
		bool flag = base.ResolveIdentities(DataFiles);
		if (m_BulletCaliberList == null)
		{
			m_BulletCaliberList = new cBulletCaliberList();
		}
		return m_BulletCaliberList.ResolveIdentities(DataFiles) || flag;
	}

	public bool Synch(cCaliber Caliber)
	{
		bool result = false;
		if (m_BulletCaliberList == null)
		{
			m_BulletCaliberList = new cBulletCaliberList();
		}
		foreach (cBulletCaliber bulletCaliber in m_BulletCaliberList)
		{
			result = bulletCaliber.Synch(Caliber);
		}
		return result;
	}

	public string ToShortString()
	{
		string text = "";
		if (Manufacturer != null)
		{
			text = Manufacturer.Name;
		}
		text = (string.IsNullOrEmpty(m_strPartNumber) ? (text + $", {m_strType}") : (text + $" {m_strPartNumber}, {m_strType}"));
		return ToCrossUseString(text);
	}

	public override string ToString()
	{
		string text = "";
		if (Manufacturer != null)
		{
			text = Manufacturer.Name;
		}
		string format = cPreferences.StaticPreferences.FormatString(cDataFiles.eDataType.Dimension);
		string format2 = cPreferences.StaticPreferences.FormatString(cDataFiles.eDataType.BulletWeight);
		bool flag = false;
		if (!string.IsNullOrEmpty(m_strPartNumber))
		{
			text += $" {m_strPartNumber}, ";
		}
		else
		{
			text += $" {m_strType}, ";
			flag = true;
		}
		text += string.Format(format, cPreferences.StaticPreferences.MetricDimensions ? cConversions.InchesToMillimeters(m_dDiameter) : m_dDiameter);
		text += cDataFiles.MetricString(cDataFiles.eDataType.Dimension);
		text += " ";
		text += string.Format(format2, cPreferences.StaticPreferences.MetricBulletWeights ? cConversions.GrainsToGrams(m_dWeight) : m_dWeight);
		text += cDataFiles.MetricString(cDataFiles.eDataType.BulletWeight);
		if (!flag)
		{
			text += $" {m_strType}";
		}
		return ToCrossUseString(text);
	}

	public string ToWeightString()
	{
		string text = "";
		if (Manufacturer != null)
		{
			text = Manufacturer.Name;
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(m_strPartNumber))
		{
			text += $" {m_strPartNumber}, ";
		}
		else
		{
			text += $", {m_strType}, ";
			flag = true;
		}
		text += string.Format(cPreferences.StaticPreferences.FormatString(cDataFiles.eDataType.BulletWeight), cPreferences.StaticPreferences.MetricBulletWeights ? cConversions.GrainsToGrams(m_dWeight) : m_dWeight);
		text += (cPreferences.StaticPreferences.MetricBulletWeights ? " g" : " gr");
		if (!flag)
		{
			text += $", {m_strType}";
		}
		return ToCrossUseString(text);
	}

	public override bool Validate(bool fIdentityOK = false)
	{
		if (!base.Validate(fIdentityOK))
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
		if (m_dDiameter == 0.0 || m_dWeight == 0.0)
		{
			return false;
		}
		return true;
	}
}
