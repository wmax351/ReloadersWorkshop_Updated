using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cCase : cSupply
{
	private string m_strPartNumber = "";

	private cCaliber m_Caliber;

	private bool m_fMatch;

	private bool m_fMilitary;

	private bool m_fLargePrimer;

	private bool m_fSmallPrimer;

	public override string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(base.CSVLine + m_strPartNumber, ","), m_Caliber.Name), ","), m_fMatch ? "Yes," : "-,"), ","), m_fMilitary ? "Yes," : "-,"), ","), m_fLargePrimer ? "Yes," : "-,"), ","), m_fSmallPrimer ? "Yes," : "-,");

	public static string CSVLineHeader => cSupply.CSVSupplyLineHeader + "Part Number,Caliber,Match,Military,Large Primer,Small Primer";

	public static string ExportName => "Case";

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

	public string HeadStamp
	{
		get
		{
			string text = "";
			if (Manufacturer != null && !string.IsNullOrEmpty(Manufacturer.HeadStamp))
			{
				text += Manufacturer.HeadStamp;
			}
			if (m_fMatch)
			{
				text += " Match";
			}
			if (m_Caliber != null)
			{
				text += " - ";
				text += m_Caliber.HeadStamp;
			}
			return text;
		}
	}

	public bool LargePrimer
	{
		get
		{
			return m_fLargePrimer;
		}
		set
		{
			m_fLargePrimer = value;
			m_fSmallPrimer = !m_fLargePrimer;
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

	public bool SmallPrimer
	{
		get
		{
			return m_fSmallPrimer;
		}
		set
		{
			m_fSmallPrimer = value;
			m_fLargePrimer = !m_fSmallPrimer;
		}
	}

	public bool Match
	{
		get
		{
			return m_fMatch;
		}
		set
		{
			m_fMatch = value;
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
		m_Caliber.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("Match", m_fMatch, xmlElement);
			XMLDocument.CreateElement("Military", m_fMilitary, xmlElement);
			XMLDocument.CreateElement("LargePrimer", m_fLargePrimer, xmlElement);
			XMLDocument.CreateElement("SmallPrimer", m_fSmallPrimer, xmlElement);
		}
	}

	public override bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		base.Import(XMLDocument, XMLThisNode, DataFiles);
		XmlNode xmlNode = XMLThisNode.FirstChild;
		while (xmlNode != null)
		{
			if (xmlNode.FirstChild == null)
			{
				xmlNode = xmlNode.NextSibling;
				continue;
			}
			switch (xmlNode.Name)
			{
			case "CaliberIdentity":
				m_Caliber = cRWXMLDocument.GetCaliberByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "PartNumber":
				XMLDocument.Import(xmlNode, out m_strPartNumber);
				break;
			case "Match":
				XMLDocument.Import(xmlNode, out m_fMatch);
				break;
			case "Military":
				XMLDocument.Import(xmlNode, out m_fMilitary);
				break;
			case "LargePrimer":
				XMLDocument.Import(xmlNode, out m_fLargePrimer);
				break;
			case "SmallPrimer":
				XMLDocument.Import(xmlNode, out m_fSmallPrimer);
				break;
			}
			xmlNode = xmlNode.NextSibling;
		}
		return Validate();
	}

	public cCase(bool fIdentity = false)
		: base(eSupplyTypes.Cases, fIdentity)
	{
	}

	public cCase(cCase Case)
		: base(Case)
	{
		Copy(Case, fCopyBase: false);
	}

	public int Append(cCase Case, bool fCountOnly = false)
	{
		int num = Append((cSupply)Case, fCountOnly);
		if (!m_fMatch && Case.m_fMatch)
		{
			if (fCountOnly)
			{
				m_fMatch = Case.m_fMatch;
			}
			num++;
		}
		if (!m_fMilitary && Case.m_fMilitary)
		{
			if (fCountOnly)
			{
				m_fMilitary = Case.m_fMilitary;
			}
			num++;
		}
		if (!m_fLargePrimer && Case.m_fLargePrimer)
		{
			if (fCountOnly)
			{
				m_fLargePrimer = Case.m_fLargePrimer;
			}
			num++;
		}
		if (!m_fSmallPrimer && Case.m_fSmallPrimer)
		{
			if (fCountOnly)
			{
				m_fSmallPrimer = Case.m_fSmallPrimer;
			}
			num++;
		}
		return num;
	}

	public static int Comparer(cCase Case1, cCase Case2)
	{
		if (Case1 == null)
		{
			if (Case2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Case2 == null)
		{
			return 1;
		}
		return Case1.CompareTo(Case2);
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
			cCase cCase2 = (cCase)cSupply2;
			num = cDataFiles.ComparePartNumbers(m_strPartNumber, cCase2.m_strPartNumber);
			if (num == 0)
			{
				num = ((m_Caliber == null) ? ((cCase2.m_Caliber != null) ? (-1) : 0) : ((cCase2.m_Caliber == null) ? 1 : m_Caliber.CompareTo(cCase2.m_Caliber)));
			}
		}
		return num;
	}

	public void Copy(cCase Case, bool fCopyBase = true)
	{
		if (fCopyBase)
		{
			Copy((cSupply)Case);
		}
		m_strPartNumber = Case.m_strPartNumber;
		m_Caliber = Case.m_Caliber;
		m_fMatch = Case.m_fMatch;
		m_fMilitary = Case.m_fMilitary;
		m_fLargePrimer = Case.m_fLargePrimer;
		m_fSmallPrimer = Case.m_fSmallPrimer;
	}

	public override bool ResolveIdentities(cDataFiles DataFiles)
	{
		bool result = base.ResolveIdentities(DataFiles);
		if (m_Caliber.Identity)
		{
			foreach (cCaliber caliber in DataFiles.CaliberList)
			{
				if (!caliber.Identity && caliber.CompareTo(m_Caliber) == 0)
				{
					m_Caliber = caliber;
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool Synch(cCaliber Caliber)
	{
		if (m_Caliber.CompareTo(Caliber) == 0)
		{
			m_Caliber = Caliber;
			return true;
		}
		return false;
	}

	public string ToShortString()
	{
		string text = $"{Manufacturer.Name}";
		text = text + " " + m_strPartNumber;
		if (!string.IsNullOrEmpty(Manufacturer.HeadStamp) && Manufacturer.HeadStamp != Manufacturer.Name)
		{
			text += $" ({Manufacturer.HeadStamp})";
		}
		if (m_fMatch)
		{
			text += " Match";
		}
		return ToCrossUseString(text);
	}

	public override string ToString()
	{
		string text = "";
		if (Manufacturer != null)
		{
			text = Manufacturer.Name;
		}
		string text2 = "";
		if (!string.IsNullOrEmpty(Manufacturer.HeadStamp) && Manufacturer.HeadStamp != Manufacturer.Name)
		{
			text2 += string.Format("({0}", (Manufacturer != null) ? Manufacturer.HeadStamp : "");
		}
		if (!string.IsNullOrEmpty(m_strPartNumber))
		{
			text = text + " " + m_strPartNumber;
		}
		if (m_fMatch)
		{
			text += " Match";
		}
		if (m_Caliber != null && !string.IsNullOrEmpty(m_Caliber.HeadStamp))
		{
			text2 = ((text2.Length != 0) ? (text2 + " - ") : "(");
			text2 += $"{m_Caliber.HeadStamp})";
		}
		else if (text2.Length != 0)
		{
			text2 += ")";
		}
		text = text + " " + text2;
		return ToCrossUseString(text);
	}

	public override bool Validate(bool fIdentityOK = false)
	{
		if (!base.Validate(fIdentityOK))
		{
			return false;
		}
		if (m_Caliber == null)
		{
			return false;
		}
		return true;
	}
}
