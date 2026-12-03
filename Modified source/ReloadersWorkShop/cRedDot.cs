using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cRedDot : cGear
{
	private double m_dDotMOA;

	private double m_dCowitnessHeight;

	private double m_dTubeDiameter;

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

	public double CowitnessHeight
	{
		get
		{
			return m_dCowitnessHeight;
		}
		set
		{
			m_dCowitnessHeight = value;
		}
	}

	public override string CSVLineHeaderExtension => ",Dot MOA,Co-witness Height,Tube Diameter,Battery";

	public override string CSVLineExtension => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("," + m_dDotMOA, ","), m_dCowitnessHeight.ToString()), ","), m_dTubeDiameter.ToString()), ","), m_strBattery);

	public double DotMOA
	{
		get
		{
			return m_dDotMOA;
		}
		set
		{
			m_dDotMOA = value;
		}
	}

	public static string ExportName => "RedDot";

	public double TubeDiameter
	{
		get
		{
			return m_dTubeDiameter;
		}
		set
		{
			m_dTubeDiameter = value;
		}
	}

	public cRedDot()
		: base(eGearTypes.RedDot)
	{
	}

	public cRedDot(cRedDot RedDot)
		: base(RedDot)
	{
		Copy(RedDot);
	}

	public override void Copy(cGear Gear)
	{
		if (Gear.GearType == eGearTypes.RedDot)
		{
			base.Copy(Gear);
			cRedDot cRedDot2 = (cRedDot)Gear;
			m_dDotMOA = cRedDot2.m_dDotMOA;
			m_dCowitnessHeight = cRedDot2.m_dCowitnessHeight;
			m_dTubeDiameter = cRedDot2.m_dTubeDiameter;
			m_strBattery = cRedDot2.m_strBattery;
		}
	}

	public override void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIdentityOnly = false)
	{
		base.Export(XMLDocument, XMLParentElement, fIdentityOnly);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("DotMOA", m_dDotMOA, XMLParentElement);
			XMLDocument.CreateElement("CowitnessHeight", m_dCowitnessHeight, XMLParentElement);
			XMLDocument.CreateElement("TubeDiameter", m_dTubeDiameter, XMLParentElement);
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
			case "DotMOA":
				XMLDocument.Import(xmlNode, out m_dDotMOA);
				break;
			case "CowitnessHeight":
				XMLDocument.Import(xmlNode, out m_dCowitnessHeight);
				break;
			case "TubeDiameter":
				XMLDocument.Import(xmlNode, out m_dTubeDiameter);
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
		string text = $"{Manufacturer.Name} {PartNumber} {Description}";
		if (!string.IsNullOrEmpty(SerialNumber))
		{
			text += $" {SerialNumber}";
		}
		return text;
	}
}
