using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cLight : cGear
{
	private int m_nLumens;

	private string m_strBattery = "";

	public string Battery
	{
		get
		{
			return m_strBattery;
		}
		set
		{
			m_strBattery = value;
		}
	}

	public int Lumens
	{
		get
		{
			return m_nLumens;
		}
		set
		{
			m_nLumens = value;
		}
	}

	public cLight()
		: base(eGearTypes.Light)
	{
	}

	public cLight(cLight Light)
		: base(Light)
	{
		Copy(Light);
	}

	public override void Copy(cGear Gear)
	{
		if (Gear.GearType == eGearTypes.Light)
		{
			base.Copy(Gear);
			cLight cLight2 = (cLight)Gear;
			m_nLumens = cLight2.m_nLumens;
			m_strBattery = cLight2.m_strBattery;
		}
	}

	public override void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIdentityOnly = false)
	{
		base.Export(XMLDocument, XMLParentElement, fIdentityOnly);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("Lumens", m_nLumens, XMLParentElement);
			XMLDocument.CreateElement("Battery", m_strBattery, XMLParentElement);
		}
	}

	public override bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		base.Import(XMLDocument, XMLThisNode, DataFiles);
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "Lumens":
				XMLDocument.Import(xmlNode, out m_nLumens);
				break;
			case "Battery":
				XMLDocument.Import(xmlNode, out m_strBattery);
				break;
			}
		}
		return Validate();
	}

	public override string ToString()
	{
		return string.Format("{0} {1} - [2} Lumen Light", Manufacturer.Name, PartNumber, m_nLumens);
	}
}
