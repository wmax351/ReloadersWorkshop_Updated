using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cFirearmBullet
{
	private cCaliber m_Caliber = new cCaliber();

	private cBullet m_Bullet;

	private double m_dCOL;

	private double m_dCBTO;

	private double m_dJump;

	public static string ExportName => "FirearmBullet";

	public cBullet Bullet
	{
		get
		{
			return m_Bullet;
		}
		set
		{
			m_Bullet = value;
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

	public double Jump
	{
		get
		{
			return m_dJump;
		}
		set
		{
			m_dJump = value;
		}
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		XmlElement xmlElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		m_Caliber.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		m_Bullet.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		XMLDocument.CreateElement("COAL", m_dCOL, xmlElement);
		XMLDocument.CreateElement("CBTO", m_dCBTO, xmlElement);
		XMLDocument.CreateElement("Jump", m_dJump, xmlElement);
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
			case "BulletIdentity":
				m_Bullet = cRWXMLDocument.GetBulletByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "COAL":
				XMLDocument.Import(xmlNode, out m_dCOL);
				break;
			case "CBTO":
				XMLDocument.Import(xmlNode, out m_dCBTO);
				break;
			case "Jump":
				XMLDocument.Import(xmlNode, out m_dJump);
				break;
			}
		}
		return Validate(fIdentityOK: true);
	}

	public cFirearmBullet()
	{
	}

	public cFirearmBullet(cFirearmBullet FirearmBullet)
	{
		Copy(FirearmBullet);
	}

	public int Append(cFirearmBullet FirearmBullet, bool fCountOnly = false)
	{
		int num = 0;
		if (m_dCOL == 0.0 && FirearmBullet.m_dCOL != 0.0)
		{
			if (!fCountOnly)
			{
				m_dCOL = FirearmBullet.m_dCOL;
			}
			num++;
		}
		if (m_dCBTO == 0.0 && FirearmBullet.m_dCBTO != 0.0)
		{
			if (!fCountOnly)
			{
				m_dCBTO = FirearmBullet.m_dCBTO;
			}
			num++;
		}
		if (m_dJump == 0.0 && FirearmBullet.m_dJump != 0.0)
		{
			if (!fCountOnly)
			{
				m_dJump = FirearmBullet.m_dJump;
			}
			num++;
		}
		return num;
	}

	public void Copy(cFirearmBullet FirearmBullet)
	{
		m_Caliber = FirearmBullet.m_Caliber;
		m_Bullet = FirearmBullet.m_Bullet;
		m_dCOL = FirearmBullet.m_dCOL;
		m_dCBTO = FirearmBullet.m_dCBTO;
		m_dJump = FirearmBullet.m_dJump;
	}

	public static int Comparer(cFirearmBullet FirearmBullet1, cFirearmBullet FirearmBullet2)
	{
		if (FirearmBullet1 == null)
		{
			if (FirearmBullet2 != null)
			{
				return -1;
			}
			return 0;
		}
		return FirearmBullet1.CompareTo(FirearmBullet2);
	}

	public int CompareTo(cFirearmBullet FirearmBullet)
	{
		if (FirearmBullet == null)
		{
			return 1;
		}
		int num = m_Caliber.CompareTo(FirearmBullet.m_Caliber);
		if (num == 0)
		{
			num = m_Bullet.CompareTo(FirearmBullet.m_Bullet);
		}
		return num;
	}

	public bool Synch(cBullet Bullet)
	{
		if (m_Bullet != null && m_Bullet.CompareTo(Bullet) == 0)
		{
			m_Bullet = Bullet;
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return $"{m_Bullet.ToWeightString()}";
	}

	public bool Validate(bool fIdentityOK = false)
	{
		if (m_Caliber == null)
		{
			return false;
		}
		if (!fIdentityOK && m_Caliber.Identity)
		{
			return false;
		}
		if (m_Bullet == null)
		{
			return false;
		}
		if (!fIdentityOK && m_Bullet.Identity)
		{
			return false;
		}
		if (m_dCBTO == 0.0 && m_dCOL == 0.0)
		{
			return false;
		}
		return true;
	}
}
