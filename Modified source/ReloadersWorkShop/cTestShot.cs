using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cTestShot
{
	private int m_nMuzzleVelocity;

	private int m_nPressure;

	private bool m_fMisfire;

	private bool m_fSquib;

	public string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(",," + m_nMuzzleVelocity, ","), m_nPressure.ToString()), ","), m_fMisfire ? "Yes" : "-"), ","), m_fSquib ? "Yes" : "-");

	public static string CSVLineHeader => "Muzzle Velocity,Pressure,Misfire,Squib";

	public static string ExportName => "TestShot";

	public bool Misfire
	{
		get
		{
			return m_fMisfire;
		}
		set
		{
			m_fMisfire = value;
			if (m_fMisfire)
			{
				m_fSquib = false;
			}
		}
	}

	public int MuzzleVelocity
	{
		get
		{
			return m_nMuzzleVelocity;
		}
		set
		{
			m_nMuzzleVelocity = value;
		}
	}

	public int Pressure
	{
		get
		{
			return m_nPressure;
		}
		set
		{
			m_nPressure = value;
		}
	}

	public bool Squib
	{
		get
		{
			return m_fSquib;
		}
		set
		{
			m_fSquib = value;
			if (m_fSquib)
			{
				m_fMisfire = false;
			}
		}
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		XmlElement xMLParentNode = XMLDocument.CreateElement(ExportName, XMLParentElement);
		XMLDocument.CreateElement("MuzzleVelocity", m_nMuzzleVelocity, xMLParentNode);
		XMLDocument.CreateElement("Pressure", m_nPressure, xMLParentNode);
		XMLDocument.CreateElement("Misfire", m_fMisfire, xMLParentNode);
		XMLDocument.CreateElement("Squib", m_fSquib, xMLParentNode);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "MuzzleVelocity":
				XMLDocument.Import(xmlNode, out m_nMuzzleVelocity);
				break;
			case "Pressure":
				XMLDocument.Import(xmlNode, out m_nPressure);
				break;
			case "Misfire":
				XMLDocument.Import(xmlNode, out m_fMisfire);
				break;
			case "Squib":
				XMLDocument.Import(xmlNode, out m_fSquib);
				break;
			}
		}
		return Validate();
	}

	public cTestShot()
	{
	}

	public cTestShot(cTestShot TestShot)
	{
		m_nMuzzleVelocity = TestShot.m_nMuzzleVelocity;
		m_nPressure = TestShot.m_nPressure;
		m_fMisfire = TestShot.m_fMisfire;
		m_fSquib = TestShot.m_fSquib;
	}

	public static int Comparer(cTestShot TestShot1, cTestShot TestShot2)
	{
		if (TestShot1 == null)
		{
			if (TestShot2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (TestShot2 == null)
		{
			return 1;
		}
		return TestShot1.CompareTo(TestShot2);
	}

	public int CompareTo(cTestShot TestShot)
	{
		if (TestShot == null)
		{
			return 1;
		}
		int num = m_nMuzzleVelocity.CompareTo(TestShot.m_nMuzzleVelocity);
		if (num == 0)
		{
			num = m_nPressure.CompareTo(TestShot.m_nPressure);
			if (num == 0)
			{
				num = m_fMisfire.CompareTo(TestShot.m_fMisfire);
				if (num == 0)
				{
					num = m_fSquib.CompareTo(TestShot.m_fSquib);
				}
			}
		}
		return num;
	}

	public override string ToString()
	{
		return string.Format("Muzzle Velocity: {0}, Pressure: {1}, Misfire: {2}, Squib: {3}", m_nMuzzleVelocity, m_nPressure, m_fMisfire ? "Yes" : "No", m_fSquib ? "Yes" : "No");
	}

	public bool Validate()
	{
		if (m_nMuzzleVelocity < 0)
		{
			return false;
		}
		if (m_nPressure < 0)
		{
			return false;
		}
		return true;
	}
}
