using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cFirearmCaliber
{
	private cCaliber m_Caliber = new cCaliber();

	private bool m_fPrimary;

	public string CSVLine => string.Concat(string.Concat(string.Concat("" + m_Caliber.ToString(), ","), m_fPrimary ? "Yes" : ""), ",");

	public static string CSVLineHeader => "Caliber,Primary";

	public static string ExportName => "FirearmCaliber";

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

	public bool Primary
	{
		get
		{
			return m_fPrimary;
		}
		set
		{
			m_fPrimary = value;
		}
	}

	public void Export(cRWXMLDocument XMLDocument, XmlNode XMLParentNode)
	{
		XmlElement xMLParentNode = XMLDocument.CreateElement(ExportName, XMLParentNode);
		m_Caliber.Export(XMLDocument, xMLParentNode, fIdentityOnly: true);
		XMLDocument.CreateElement("Primary", m_fPrimary, xMLParentNode);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			string name = xmlNode.Name;
			if (!(name == "Primary"))
			{
				if (name == "CaliberIdentity")
				{
					m_Caliber = cRWXMLDocument.GetCaliberByIdentity(XMLDocument, xmlNode, DataFiles);
				}
			}
			else
			{
				m_fPrimary = xmlNode.FirstChild.Value == "Yes";
			}
		}
		return Validate();
	}

	public cFirearmCaliber()
	{
	}

	public cFirearmCaliber(cFirearmCaliber FirearmCaliber)
	{
		Copy(FirearmCaliber);
	}

	public int Append(cFirearmCaliber FirearmCaliber, bool fCountOnly = false)
	{
		int num = 0;
		if (!m_fPrimary && FirearmCaliber.m_fPrimary)
		{
			if (!fCountOnly)
			{
				m_fPrimary = FirearmCaliber.m_fPrimary;
			}
			num++;
		}
		return num;
	}

	public static int Comparer(cFirearmCaliber FirearmCaliber1, cFirearmCaliber FirearmCaliber2)
	{
		if (FirearmCaliber1 == null)
		{
			if (FirearmCaliber2 != null)
			{
				return -1;
			}
			return 0;
		}
		return FirearmCaliber1.CompareTo(FirearmCaliber2);
	}

	public int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		cFirearmCaliber cFirearmCaliber2 = (cFirearmCaliber)obj;
		return m_Caliber.CompareTo(cFirearmCaliber2.m_Caliber);
	}

	public void Copy(cFirearmCaliber FirearmCaliber)
	{
		m_Caliber = FirearmCaliber.m_Caliber;
		m_fPrimary = FirearmCaliber.m_fPrimary;
	}

	public bool ResolveIdentities(cDataFiles Datafiles)
	{
		return false;
	}

	public bool Synch(cCaliber Caliber)
	{
		if (m_Caliber != null && m_Caliber.CompareTo(Caliber) == 0)
		{
			m_Caliber = Caliber;
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		string text = $"{m_Caliber.ToString()}";
		if (m_fPrimary)
		{
			text += " - Primary";
		}
		return text;
	}

	public bool Validate()
	{
		return m_Caliber != null;
	}
}
