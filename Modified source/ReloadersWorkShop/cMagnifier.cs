using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cMagnifier : cGear
{
	private string m_strMagnification = "";

	private double m_dEyeRelief;

	private double m_dFoV;

	public double FoV
	{
		get
		{
			return m_dFoV;
		}
		set
		{
			m_dFoV = value;
		}
	}

	public string Magnification
	{
		get
		{
			return m_strMagnification;
		}
		set
		{
			m_strMagnification = value;
		}
	}

	public double EyeRelief
	{
		get
		{
			return m_dEyeRelief;
		}
		set
		{
			m_dEyeRelief = value;
		}
	}

	public cMagnifier()
		: base(eGearTypes.Magnifier)
	{
	}

	public cMagnifier(cMagnifier Magnifier)
		: base(Magnifier)
	{
		Copy(Magnifier);
	}

	public override void Copy(cGear Gear)
	{
		if (Gear.GearType == eGearTypes.Magnifier)
		{
			base.Copy(Gear);
			cMagnifier cMagnifier2 = (cMagnifier)Gear;
			m_strMagnification = cMagnifier2.m_strMagnification;
			m_dFoV = cMagnifier2.m_dFoV;
			m_dEyeRelief = cMagnifier2.m_dEyeRelief;
		}
	}

	public override void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIdentityOnly = false)
	{
		base.Export(XMLDocument, XMLParentElement, fIdentityOnly);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("Magnification", m_strMagnification, XMLParentElement);
			XMLDocument.CreateElement("EyeRelief", m_dEyeRelief, XMLParentElement);
			XMLDocument.CreateElement("FoV", m_dFoV, XMLParentElement);
		}
	}

	public override bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		base.Import(XMLDocument, XMLThisNode, DataFiles);
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "Magnification":
				XMLDocument.Import(xmlNode, out m_strMagnification);
				break;
			case "EyeRelief":
				XMLDocument.Import(xmlNode, out m_dEyeRelief);
				break;
			case "FoV":
				XMLDocument.Import(xmlNode, out m_dFoV);
				break;
			}
		}
		return Validate();
	}

	public override string ToString()
	{
		string text = $"{Manufacturer.Name} {PartNumber} {m_strMagnification}x Magnifier";
		if (!string.IsNullOrEmpty(SerialNumber))
		{
			text += $" {SerialNumber}";
		}
		return text;
	}
}
