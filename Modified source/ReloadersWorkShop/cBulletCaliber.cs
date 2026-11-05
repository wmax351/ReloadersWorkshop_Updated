using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cBulletCaliber
{
	private cCaliber m_Caliber = new cCaliber();

	private double m_dCOL;

	private double m_dCBTO;

	public double CBTO
	{
		get
		{
			return m_dCBTO;
		}
		set
		{
			m_dCBTO = value;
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

	public double COL
	{
		get
		{
			return m_dCOL;
		}
		set
		{
			m_dCOL = value;
		}
	}

	public string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(m_Caliber.ToString() + ",", m_dCOL.ToString()), ","), m_dCBTO.ToString()), ",");

	public static string CSVLineHeader => "Caliber,COAL,CBTO";

	public string ExportName => "BulletCaliber";

	public cBulletCaliber()
	{
	}

	public cBulletCaliber(cBulletCaliber BulletCaliber)
	{
		Copy(BulletCaliber);
	}

	public int Append(cBulletCaliber BulletCaliber, bool fCountOnly = false)
	{
		int num = 0;
		if (m_dCOL == 0.0 && BulletCaliber.m_dCOL != 0.0)
		{
			if (!fCountOnly)
			{
				m_dCOL = BulletCaliber.m_dCOL;
			}
			num++;
		}
		if (m_dCBTO == 0.0 && BulletCaliber.m_dCBTO != 0.0)
		{
			if (!fCountOnly)
			{
				m_dCBTO = BulletCaliber.m_dCBTO;
			}
			num++;
		}
		return num;
	}

	public static int Comparer(cBulletCaliber Caliber1, cBulletCaliber Caliber2)
	{
		if (Caliber1 == null)
		{
			if (Caliber2 != null)
			{
				return -1;
			}
			return 0;
		}
		return Caliber1.CompareTo(Caliber2);
	}

	public int CompareTo(cBulletCaliber BulletCaliber)
	{
		if (BulletCaliber == null)
		{
			return 1;
		}
		return m_Caliber.CompareTo(BulletCaliber.m_Caliber);
	}

	public int CompareTo(cCaliber Caliber)
	{
		if (Caliber == null)
		{
			return 1;
		}
		if (m_Caliber == null)
		{
			return -1;
		}
		return m_Caliber.CompareTo(Caliber);
	}

	public void Copy(cBulletCaliber BulletCaliber)
	{
		m_Caliber = BulletCaliber.m_Caliber;
		m_dCOL = BulletCaliber.m_dCOL;
		m_dCBTO = BulletCaliber.m_dCBTO;
	}

	public bool ResolveIdentities(cDataFiles Datafiles)
	{
		bool result = false;
		if (m_Caliber.Identity)
		{
			foreach (cCaliber caliber in Datafiles.CaliberList)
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
		if (m_Caliber != null && m_Caliber.CompareTo(Caliber) == 0)
		{
			m_Caliber = Caliber;
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return m_Caliber.Name;
	}

	public bool Validate()
	{
		return m_Caliber != null;
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIdentityOnly = false)
	{
		string text = ExportName;
		if (fIdentityOnly)
		{
			text += "Identity";
		}
		XmlElement xMLParentNode = XMLDocument.CreateElement(text, XMLParentElement);
		m_Caliber.Export(XMLDocument, xMLParentNode, fIdentityOnly: true);
		XMLDocument.CreateElement("COAL", m_dCOL, xMLParentNode);
		XMLDocument.CreateElement("CBTO", m_dCBTO, xMLParentNode);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "CaliberIdentity":
				m_Caliber = cRWXMLDocument.GetCaliberByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "COAL":
				double.TryParse(xmlNode.FirstChild.Value, out m_dCOL);
				break;
			case "CBTO":
				double.TryParse(xmlNode.FirstChild.Value, out m_dCBTO);
				break;
			}
		}
		return Validate();
	}
}
