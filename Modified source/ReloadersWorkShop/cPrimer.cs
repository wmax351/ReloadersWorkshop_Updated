using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cPrimer : cSupply
{
	public enum ePrimerSize
	{
		Small,
		Large
	}

	private string m_strModel = "";

	private ePrimerSize m_eSize;

	private bool m_fStandard = true;

	private bool m_fMagnum;

	private bool m_fBenchRest;

	private bool m_fMilitary;

	public override string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(base.CSVLine + m_strModel, ","), (m_eSize == ePrimerSize.Small) ? "Small" : "Large"), ","), m_fStandard ? "Yes," : "-,"), m_fMagnum ? "Yes," : "-,"), m_fBenchRest ? "Yes," : "-,"), m_fMilitary ? "Yes," : "-");

	public static string CSVLineHeader => cSupply.CSVSupplyLineHeader + "Model,Size,Standard,Magnum,Bench Rest,Military";

	public static string ExportName => "Primer";

	public bool BenchRest
	{
		get
		{
			return m_fBenchRest;
		}
		set
		{
			m_fBenchRest = value;
		}
	}

	public bool Magnum
	{
		get
		{
			return m_fMagnum;
		}
		set
		{
			m_fMagnum = value;
		}
	}

	public bool Military
	{
		get
		{
			return m_fMilitary;
		}
		set
		{
			m_fMilitary = value;
		}
	}

	public string Model
	{
		get
		{
			return m_strModel;
		}
		set
		{
			m_strModel = value;
		}
	}

	public string ShortSizeString
	{
		get
		{
			string result = "";
			switch (m_eSize)
			{
			case ePrimerSize.Small:
				result = "Small";
				break;
			case ePrimerSize.Large:
				result = "Large";
				break;
			}
			return result;
		}
	}

	public ePrimerSize Size
	{
		get
		{
			return m_eSize;
		}
		set
		{
			m_eSize = value;
		}
	}

	public string SizeString
	{
		get
		{
			string shortSizeString = ShortSizeString;
			shortSizeString += " ";
			switch (FirearmType)
			{
			case cFirearm.eFireArmType.Handgun:
				shortSizeString += "Pistol";
				break;
			case cFirearm.eFireArmType.Rifle:
				shortSizeString += "Rifle";
				break;
			case cFirearm.eFireArmType.Shotgun:
				shortSizeString += "Shotgun";
				break;
			}
			return shortSizeString;
		}
	}

	public bool Standard
	{
		get
		{
			return m_fStandard;
		}
		set
		{
			m_fStandard = value;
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
		XMLDocument.CreateElement("Model", m_strModel, xmlElement);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("Size", m_eSize, xmlElement);
			XMLDocument.CreateElement("Standard", m_fStandard, xmlElement);
			XMLDocument.CreateElement("Magnum", m_fMagnum, xmlElement);
			XMLDocument.CreateElement("BenchRest", m_fBenchRest, xmlElement);
			XMLDocument.CreateElement("Military", m_fMilitary, xmlElement);
		}
	}

	public override bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		base.Import(XMLDocument, XMLThisNode, DataFiles);
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "Model":
				XMLDocument.Import(xmlNode, out m_strModel);
				break;
			case "Size":
				XMLDocument.Import(xmlNode, out m_eSize);
				break;
			case "Standard":
				XMLDocument.Import(xmlNode, out m_fStandard);
				break;
			case "Magnum":
				XMLDocument.Import(xmlNode, out m_fMagnum);
				break;
			case "BenchRest":
				XMLDocument.Import(xmlNode, out m_fBenchRest);
				break;
			case "Military":
				XMLDocument.Import(xmlNode, out m_fMilitary);
				break;
			}
		}
		return Validate();
	}

	public cPrimer(bool fIdentity = false)
		: base(eSupplyTypes.Primers, fIdentity)
	{
	}

	public cPrimer(cPrimer Primer)
		: base(Primer)
	{
		Copy(Primer, fCopyBase: false);
	}

	public static int Comparer(cPrimer Primer1, cPrimer Primer2)
	{
		if (Primer1 == null)
		{
			if (Primer2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Primer2 == null)
		{
			return 1;
		}
		return Primer1.CompareTo(Primer2);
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
			cPrimer cPrimer2 = (cPrimer)cSupply2;
			num = cDataFiles.ComparePartNumbers(m_strModel, cPrimer2.m_strModel);
		}
		return num;
	}

	public void Copy(cPrimer Primer, bool fCopyBase = true)
	{
		if (fCopyBase)
		{
			Copy((cSupply)Primer);
		}
		m_strModel = Primer.m_strModel;
		m_eSize = Primer.m_eSize;
		m_fStandard = Primer.m_fStandard;
		m_fMagnum = Primer.m_fMagnum;
		m_fMilitary = Primer.m_fMilitary;
		m_fBenchRest = Primer.m_fBenchRest;
	}

	public static ePrimerSize PrimerSizeFromString(string strString)
	{
		string text = strString.Substring(0, 5);
		if (!(text == "Small"))
		{
			if (text == "Large")
			{
				return ePrimerSize.Large;
			}
			return ePrimerSize.Small;
		}
		return ePrimerSize.Small;
	}

	public override bool ResolveIdentities(cDataFiles DataFiles)
	{
		return base.ResolveIdentities(DataFiles);
	}

	public static string ToShortSizeString(ePrimerSize eSize)
	{
		string result = "";
		switch (eSize)
		{
		case ePrimerSize.Small:
			result = "Small";
			break;
		case ePrimerSize.Large:
			result = "Large";
			break;
		}
		return result;
	}

	public string ToShortString()
	{
		string strString = string.Format("{0} {1}", (Manufacturer != null) ? Manufacturer.ToString() : "", (m_strModel != null) ? m_strModel : "");
		return ToCrossUseString(strString);
	}

	public override string ToString()
	{
		string text = string.Format("{0} {1} - {2} {3}", Manufacturer, m_strModel, (m_eSize == ePrimerSize.Small) ? "Small" : "Large", (FirearmType == cFirearm.eFireArmType.Handgun) ? "Pistol" : "Rifle");
		if (!m_fStandard && m_fMagnum)
		{
			text += " Magnum";
		}
		return ToCrossUseString(text);
	}

	public override bool Validate(bool fIdentityOK = false)
	{
		if (!base.Validate(fIdentityOK))
		{
			return false;
		}
		if (string.IsNullOrEmpty(m_strModel))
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
		if (!m_fStandard && !m_fMagnum && !m_fMilitary && !m_fBenchRest)
		{
			return false;
		}
		return true;
	}
}
