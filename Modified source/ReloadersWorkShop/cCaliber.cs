using System;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using ReloadersWorkShop.Properties;

namespace ReloadersWorkShop;

[Serializable]
public class cCaliber : IComparable
{
	public static cFirearm.eFireArmType sm_eCurrentFirearmType;

	private cFirearm.eFireArmType m_eFirearmType;

	private string m_strName = "";

	private string m_strHeadStamp = "";

	private bool m_fPistol = true;

	private bool m_fCrossUse;

	private bool m_fSmallPrimer;

	private bool m_fLargePrimer;

	private bool m_fMagnumPrimer;

	private bool m_fRimfire;

	private double m_dMinBulletDiameter;

	private double m_dMaxBulletDiameter;

	private double m_dMinBulletWeight;

	private double m_dMaxBulletWeight;

	private double m_dCaseTrimLength;

	private double m_dMaxCaseLength;

	private double m_dMaxCOL;

	private double m_dMaxNeckDiameter;

	private string m_strSAAMIPDF = "";

	private int m_nSAAMIPDFPage;

	private bool m_fChecked;

	private bool m_fIdentity;

	[System.Runtime.Serialization.OptionalField]
	private string m_strHiddenBatchFields = "";

	public string HiddenBatchFields
	{
		get
		{
			return m_strHiddenBatchFields ?? "";
		}
		set
		{
			m_strHiddenBatchFields = value ?? "";
		}
	}

	public string CSVLine
	{
		get
		{
			string text = "";
			text += m_strName;
			text += ",";
			text += cFirearm.FirearmTypeString(m_eFirearmType);
			text += ",";
			text += (m_fCrossUse ? ",Yes" : ",-");
			text += ",";
			text += m_strHeadStamp;
			text = ((m_eFirearmType != cFirearm.eFireArmType.Handgun) ? (text + ",N/A") : (text + (m_fPistol ? ",Pistol" : ",Revolver")));
			text += (m_fSmallPrimer ? ",Yes" : ",-");
			text += (m_fLargePrimer ? ",Yes" : ",-");
			text += (m_fMagnumPrimer ? ",Yes" : ",-");
			text += (m_fRimfire ? ",Yes" : ",-");
			text += ",";
			text += m_dMinBulletDiameter;
			text += ",";
			text += m_dMaxBulletDiameter;
			text += ",";
			text += m_dMinBulletWeight;
			text += ",";
			text += m_dMaxBulletWeight;
			text += ",";
			text += m_dCaseTrimLength;
			text += ",";
			text += m_dMaxCaseLength;
			text += ",";
			text += m_dMaxCOL;
			text += ",";
			text += m_dMaxNeckDiameter;
			text += ",";
			return text + m_nSAAMIPDFPage;
		}
	}

	public static string CSVLineHeader => "Name,Firearm Type,Cross Use,Headstamp,Handgun Type,Small Primer,Large Primer,Magnum Primer,Rimfire,Min Bullet Dia.,Max Bullet Dia.,Min Bullet Weight,Max Bullet Weight,Case Trim Length,Max Case Length,Max COAL,Max Neck Dia,PDF Page";

	public static string ExportName => "Caliber";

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

	public double CaseTrimLength
	{
		get
		{
			return m_dCaseTrimLength;
		}
		set
		{
			m_dCaseTrimLength = value;
		}
	}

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

	public static cFirearm.eFireArmType CurrentFirearmType
	{
		get
		{
			return sm_eCurrentFirearmType;
		}
		set
		{
			sm_eCurrentFirearmType = value;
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

	public bool Identity => m_fIdentity;

	public bool LargePrimer
	{
		get
		{
			return m_fLargePrimer;
		}
		set
		{
			m_fLargePrimer = value;
		}
	}

	public bool MagnumPrimer
	{
		get
		{
			return m_fMagnumPrimer;
		}
		set
		{
			m_fMagnumPrimer = value;
		}
	}

	public double MaxBulletDiameter
	{
		get
		{
			return m_dMaxBulletDiameter;
		}
		set
		{
			m_dMaxBulletDiameter = value;
		}
	}

	public double MaxBulletWeight
	{
		get
		{
			return m_dMaxBulletWeight;
		}
		set
		{
			m_dMaxBulletWeight = value;
		}
	}

	public double MaxCaseLength
	{
		get
		{
			return m_dMaxCaseLength;
		}
		set
		{
			m_dMaxCaseLength = value;
		}
	}

	public double MaxCOL
	{
		get
		{
			return m_dMaxCOL;
		}
		set
		{
			m_dMaxCOL = value;
		}
	}

	public double MaxNeckDiameter
	{
		get
		{
			return m_dMaxNeckDiameter;
		}
		set
		{
			m_dMaxNeckDiameter = value;
		}
	}

	public double MinBulletDiameter
	{
		get
		{
			return m_dMinBulletDiameter;
		}
		set
		{
			m_dMinBulletDiameter = value;
		}
	}

	public double MinBulletWeight
	{
		get
		{
			return m_dMinBulletWeight;
		}
		set
		{
			m_dMinBulletWeight = value;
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

	public bool Pistol
	{
		get
		{
			return m_fPistol;
		}
		set
		{
			m_fPistol = value;
		}
	}

	public bool Rimfire
	{
		get
		{
			return m_fRimfire;
		}
		set
		{
			m_fRimfire = value;
		}
	}

	public string SAAMIPDF
	{
		get
		{
			return m_strSAAMIPDF;
		}
		set
		{
			m_strSAAMIPDF = value;
		}
	}

	public int SAAMIPDFPage
	{
		get
		{
			return m_nSAAMIPDFPage;
		}
		set
		{
			m_nSAAMIPDFPage = value;
		}
	}

	public bool SmallPrimer
	{
		get
		{
			return m_fSmallPrimer;
		}
		set
		{
			m_fSmallPrimer = value;
		}
	}

	public void Export(cRWXMLDocument XMLDocument, XmlNode XMLParentNode, bool fIdentityOnly = false)
	{
		string text = ExportName;
		if (fIdentityOnly)
		{
			text += "Identity";
		}
		XmlElement xmlElement = XMLDocument.CreateElement(text, XMLParentNode);
		XMLDocument.CreateElement("FirearmType", m_eFirearmType, xmlElement);
		XMLDocument.CreateElement("Name", m_strName, xmlElement);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("CrossUse", m_fCrossUse, xmlElement);
			XMLDocument.CreateElement("HeadStamp", m_strHeadStamp, xmlElement);
			XMLDocument.CreateElement("Pistol", m_fPistol, xmlElement);
			XMLDocument.CreateElement("SAAMIPDF", m_strSAAMIPDF, xmlElement);
			XMLDocument.CreateElement("SmallPrimer", m_fSmallPrimer, xmlElement);
			XMLDocument.CreateElement("LargePrimer", m_fLargePrimer, xmlElement);
			XMLDocument.CreateElement("MagnumPrimer", m_fMagnumPrimer, xmlElement);
			XMLDocument.CreateElement("Rimfire", m_fRimfire, xmlElement);
			XMLDocument.CreateElement("MinBulletDiameter", m_dMinBulletDiameter, xmlElement);
			XMLDocument.CreateElement("MaxBulletDiameter", m_dMaxBulletDiameter, xmlElement);
			XMLDocument.CreateElement("MinBulletWeight", m_dMinBulletWeight, xmlElement);
			XMLDocument.CreateElement("MaxBulletWeight", m_dMaxBulletWeight, xmlElement);
			XMLDocument.CreateElement("CaseTrimLength", m_dCaseTrimLength, xmlElement);
			XMLDocument.CreateElement("MaxCaseLength", m_dMaxCaseLength, xmlElement);
			XMLDocument.CreateElement("MaxCOAL", m_dMaxCOL, xmlElement);
			XMLDocument.CreateElement("MaxNeckDiameter", m_dMaxNeckDiameter, xmlElement);
			XMLDocument.CreateElement("Checked", m_fChecked, xmlElement);
			XMLDocument.CreateElement("SAAMIPDFPage", m_nSAAMIPDFPage, xmlElement);
			if (!string.IsNullOrEmpty(m_strHiddenBatchFields))
			{
				XMLDocument.CreateElement("HiddenBatchFields", m_strHiddenBatchFields, xmlElement);
			}
		}
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "FirearmType":
				XMLDocument.Import(xmlNode, out m_eFirearmType);
				break;
			case "Name":
				XMLDocument.Import(xmlNode, out m_strName);
				break;
			case "CrossUse":
				XMLDocument.Import(xmlNode, out m_fCrossUse);
				break;
			case "HeadStamp":
				XMLDocument.Import(xmlNode, out m_strHeadStamp);
				break;
			case "HandgunType":
			{
				string strString = "Pistol";
				XMLDocument.Import(xmlNode, out strString);
				m_fPistol = strString == "Pistol";
				break;
			}
			case "SmallPrimer":
				XMLDocument.Import(xmlNode, out m_fSmallPrimer);
				break;
			case "LargePrimer":
				XMLDocument.Import(xmlNode, out m_fLargePrimer);
				break;
			case "MagnumPrimer":
				XMLDocument.Import(xmlNode, out m_fMagnumPrimer);
				break;
			case "Rimfire":
				XMLDocument.Import(xmlNode, out m_fRimfire);
				break;
			case "MinBulletDiameter":
				XMLDocument.Import(xmlNode, out m_dMinBulletDiameter);
				break;
			case "MaxBulletDiameter":
				XMLDocument.Import(xmlNode, out m_dMaxBulletDiameter);
				break;
			case "MinBulletWeight":
				XMLDocument.Import(xmlNode, out m_dMinBulletWeight);
				break;
			case "MaxBulletWeight":
				XMLDocument.Import(xmlNode, out m_dMaxBulletWeight);
				break;
			case "CaseTrimLength":
				XMLDocument.Import(xmlNode, out m_dCaseTrimLength);
				break;
			case "MaxCaseLength":
				XMLDocument.Import(xmlNode, out m_dMaxCaseLength);
				break;
			case "MaxCOAL":
			case "MaxCOL":
				XMLDocument.Import(xmlNode, out m_dMaxCOL);
				break;
			case "MaxNeckDiameter":
				XMLDocument.Import(xmlNode, out m_dMaxNeckDiameter);
				break;
			case "Pistol":
				XMLDocument.Import(xmlNode, out m_fPistol);
				break;
			case "SAAMIPDFPage":
				XMLDocument.Import(xmlNode, out m_nSAAMIPDFPage);
				break;
			case "SAAMIPDF":
				XMLDocument.Import(xmlNode, out m_strSAAMIPDF);
				break;
			case "HiddenBatchFields":
				XMLDocument.Import(xmlNode, out m_strHiddenBatchFields);
				break;
			case "Checked":
				XMLDocument.Import(xmlNode, out m_fChecked);
				break;
			}
		}
		return Validate(Identity);
	}

	public cCaliber(bool fidentity = false)
	{
		m_fIdentity = fidentity;
	}

	public cCaliber(cCaliber Caliber)
	{
		Copy(Caliber);
	}

	public int Append(cCaliber Caliber, bool fCountOnly = false)
	{
		int num = 0;
		if (string.IsNullOrEmpty(m_strHeadStamp) && !string.IsNullOrEmpty(Caliber.m_strHeadStamp))
		{
			if (!fCountOnly)
			{
				m_strHeadStamp = Caliber.m_strHeadStamp;
			}
			num++;
		}
		if (!m_fPistol && Caliber.m_fPistol)
		{
			if (!fCountOnly)
			{
				m_fPistol = Caliber.m_fPistol;
			}
			num++;
		}
		if (!m_fSmallPrimer && Caliber.m_fSmallPrimer)
		{
			if (!fCountOnly)
			{
				m_fSmallPrimer = Caliber.m_fSmallPrimer;
			}
			num++;
		}
		if (!m_fLargePrimer && Caliber.m_fLargePrimer)
		{
			if (!fCountOnly)
			{
				m_fLargePrimer = Caliber.m_fLargePrimer;
			}
			num++;
		}
		if (!m_fMagnumPrimer && Caliber.m_fMagnumPrimer)
		{
			if (!fCountOnly)
			{
				m_fMagnumPrimer = Caliber.m_fMagnumPrimer;
			}
			num++;
		}
		if (!m_fRimfire && Caliber.m_fRimfire)
		{
			if (!fCountOnly)
			{
				m_fRimfire = Caliber.m_fRimfire;
			}
			num++;
		}
		if (m_dMinBulletDiameter == 0.0 && Caliber.m_dMinBulletDiameter != 0.0)
		{
			if (!fCountOnly)
			{
				m_dMinBulletDiameter = Caliber.m_dMinBulletDiameter;
			}
			num++;
		}
		if (m_dMaxBulletDiameter == 0.0 && Caliber.m_dMaxBulletDiameter != 0.0)
		{
			if (!fCountOnly)
			{
				m_dMaxBulletDiameter = Caliber.m_dMaxBulletDiameter;
			}
			num++;
		}
		if (m_dMinBulletWeight == 0.0 && Caliber.m_dMinBulletWeight != 0.0)
		{
			if (!fCountOnly)
			{
				m_dMinBulletWeight = Caliber.m_dMinBulletWeight;
			}
			num++;
		}
		if (m_dMaxBulletWeight == 0.0 && Caliber.m_dMaxBulletWeight != 0.0)
		{
			if (!fCountOnly)
			{
				m_dMaxBulletWeight = Caliber.m_dMaxBulletWeight;
			}
			num++;
		}
		if (m_dCaseTrimLength == 0.0 && Caliber.m_dCaseTrimLength != 0.0)
		{
			if (!fCountOnly)
			{
				m_dCaseTrimLength = Caliber.m_dCaseTrimLength;
			}
			num++;
		}
		if (m_dMaxCaseLength == 0.0 && Caliber.m_dMaxCaseLength != 0.0)
		{
			if (!fCountOnly)
			{
				m_dMaxCaseLength = Caliber.m_dMaxCaseLength;
			}
			num++;
		}
		if (m_dMaxCOL == 0.0 && Caliber.m_dMaxCOL != 0.0)
		{
			if (!fCountOnly)
			{
				m_dMaxCOL = Caliber.m_dMaxCOL;
			}
			num++;
		}
		if (m_dMaxNeckDiameter == 0.0 && Caliber.m_dMaxNeckDiameter != 0.0)
		{
			if (!fCountOnly)
			{
				m_dMaxNeckDiameter = Caliber.m_dMaxNeckDiameter;
			}
			num++;
		}
		if (m_nSAAMIPDFPage == 0 && Caliber.m_nSAAMIPDFPage != 0)
		{
			if (!fCountOnly)
			{
				m_nSAAMIPDFPage = Caliber.m_nSAAMIPDFPage;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strSAAMIPDF) && !string.IsNullOrEmpty(Caliber.m_strSAAMIPDF))
		{
			if (!fCountOnly)
			{
				m_strSAAMIPDF = Caliber.m_strSAAMIPDF;
			}
			num++;
		}
		return num;
	}

	public void Copy(cCaliber Caliber)
	{
		m_eFirearmType = Caliber.m_eFirearmType;
		m_strName = Caliber.m_strName;
		m_fCrossUse = Caliber.m_fCrossUse;
		m_strHeadStamp = Caliber.m_strHeadStamp;
		m_fPistol = Caliber.m_fPistol;
		m_fSmallPrimer = Caliber.m_fSmallPrimer;
		m_fLargePrimer = Caliber.m_fLargePrimer;
		m_fMagnumPrimer = Caliber.m_fMagnumPrimer;
		m_fRimfire = Caliber.m_fRimfire;
		m_dMinBulletDiameter = Caliber.m_dMinBulletDiameter;
		m_dMaxBulletDiameter = Caliber.m_dMaxBulletDiameter;
		m_dMinBulletWeight = Caliber.m_dMinBulletWeight;
		m_dMaxBulletWeight = Caliber.m_dMaxBulletWeight;
		m_dCaseTrimLength = Caliber.m_dCaseTrimLength;
		m_dMaxCaseLength = Caliber.m_dMaxCaseLength;
		m_dMaxCOL = Caliber.m_dMaxCOL;
		m_dMaxNeckDiameter = Caliber.m_dMaxNeckDiameter;
		m_nSAAMIPDFPage = Caliber.m_nSAAMIPDFPage;
		m_strSAAMIPDF = Caliber.m_strSAAMIPDF;
		m_fChecked = Caliber.m_fChecked;
		m_fIdentity = Caliber.m_fIdentity;
		m_strHiddenBatchFields = Caliber.m_strHiddenBatchFields;
	}

	public static int Comparer(cCaliber Caliber1, cCaliber Caliber2)
	{
		if (Caliber1 == null)
		{
			if (Caliber2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Caliber2 == null)
		{
			return 1;
		}
		return Caliber1.CompareTo(Caliber2);
	}

	public int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		cCaliber cCaliber2 = (cCaliber)obj;
		CurrentFirearmType = FirearmType;
		int num = FirearmType.CompareTo(cCaliber2.FirearmType);
		if (num == 0)
		{
			num = Name.ToUpper().CompareTo(cCaliber2.Name.ToUpper());
		}
		return num;
	}

	public bool ResolveIdentities(cDataFiles Datafiles)
	{
		return false;
	}

	public static bool ShowSAAMIPDF(cDataFiles DataFiles, cCaliber Caliber)
	{
		string strSAAMIDocLocation = Settings.Default.strSAAMIDocLocation;
		string text = "";
		switch (Caliber.FirearmType)
		{
		case cFirearm.eFireArmType.Handgun:
			text = Settings.Default.strSAAMIHandgunFile;
			break;
		case cFirearm.eFireArmType.Rifle:
			text = Settings.Default.strSAAMIRifleFile;
			break;
		case cFirearm.eFireArmType.Shotgun:
			text = Settings.Default.strSAAMIShotshellFile;
			break;
		}
		string strDocPath = $"{Path.Combine(strSAAMIDocLocation, text)}";
		string text2 = Path.Combine(DataFiles.GetSAAMIPath(), text.Replace("/", "\\"));
		if (cMainForm.DownloadSAAMIDoc(DataFiles, strDocPath, text2))
		{
			try
			{
				using cPDFView cPDFView2 = new cPDFView();
				cPDFView2.fileName = text2;
				cPDFView2.pageNumber = Caliber.SAAMIPDFPage;
				cPDFView2.caliberName = Caliber.Name;
				cPDFView2.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Unable to view the PDF file!\n\n{ex.Message}", "View PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return false;
			}
		}
		return true;
	}

	public override string ToString()
	{
		string text = m_strName;
		if (sm_eCurrentFirearmType != m_eFirearmType)
		{
			switch (m_eFirearmType)
			{
			case cFirearm.eFireArmType.Handgun:
				text += " (Handgun)";
				break;
			case cFirearm.eFireArmType.Rifle:
				text += " (Rifle)";
				break;
			case cFirearm.eFireArmType.Shotgun:
				text += " (Shotgun)";
				break;
			}
		}
		return text;
	}

	public bool Validate(bool fIdentityOK = false)
	{
		if (m_eFirearmType == cFirearm.eFireArmType.None || string.IsNullOrEmpty(m_strName))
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
		if (string.IsNullOrEmpty(m_strHeadStamp) || m_strHeadStamp.Length > m_strName.Length)
		{
			return false;
		}
		if (!m_fSmallPrimer && !m_fLargePrimer && !m_fMagnumPrimer)
		{
			return false;
		}
		if (m_eFirearmType != cFirearm.eFireArmType.Shotgun)
		{
			if (m_dMinBulletDiameter <= 0.0)
			{
				return false;
			}
			if (m_dMaxBulletDiameter < m_dMinBulletDiameter)
			{
				return false;
			}
			if (m_dMaxCOL < m_dCaseTrimLength)
			{
				return false;
			}
		}
		if (m_dMinBulletWeight > m_dMaxBulletWeight)
		{
			return false;
		}
		if (m_dCaseTrimLength > m_dMaxCaseLength)
		{
			return false;
		}
		return true;
	}
}
