using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cPowder : cSupply
{
	public enum ePowderShapes
	{
		Spherical,
		Extruded,
		Flake,
		Other
	}

	private string m_strType = "";

	private ePowderShapes m_eShape = ePowderShapes.Other;

	public override string CSVLine => string.Concat(string.Concat(base.CSVLine + m_strType, ","), ShapeString(m_eShape));

	public static string CSVLineHeader => cSupply.CSVSupplyLineHeader + "Type,Shape";

	public static string ExportName => "Powder";

	public string Model
	{
		get
		{
			return m_strType;
		}
		set
		{
			m_strType = value;
		}
	}

	public ePowderShapes Shape
	{
		get
		{
			return m_eShape;
		}
		set
		{
			m_eShape = value;
		}
	}

	public string Type
	{
		get
		{
			return m_strType;
		}
		set
		{
			m_strType = value;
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
		XMLDocument.CreateElement("Type", m_strType, xmlElement);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("Shape", m_eShape, xmlElement);
		}
	}

	public override bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		base.Import(XMLDocument, XMLThisNode, DataFiles);
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			string name = xmlNode.Name;
			if (!(name == "Type"))
			{
				if (name == "Shape")
				{
					m_eShape = ShapeFromString(xmlNode.FirstChild.Value);
				}
			}
			else
			{
				m_strType = xmlNode.FirstChild.Value;
			}
		}
		return Validate();
	}

	public cPowder(bool fIdentity = false)
		: base(eSupplyTypes.Powder, fIdentity)
	{
	}

	public cPowder(cPowder Powder)
		: base(Powder)
	{
		Copy(Powder, fCopyBase: false);
	}

	public int Append(cPowder Powder, bool fCountOnly = false)
	{
		return Append((cSupply)Powder, fCountOnly);
	}

	public static int Comparer(cPowder Powder1, cPowder Powder2)
	{
		if (Powder1 == null)
		{
			if (Powder2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Powder2 == null)
		{
			return 1;
		}
		return Powder1.CompareTo(Powder2);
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
			cPowder cPowder2 = (cPowder)cSupply2;
			num = cDataFiles.ComparePartNumbers(m_strType, cPowder2.m_strType);
		}
		return num;
	}

	public void Copy(cPowder Powder, bool fCopyBase = true)
	{
		if (fCopyBase)
		{
			Copy((cSupply)Powder);
		}
		m_strType = Powder.m_strType;
		m_eShape = Powder.m_eShape;
	}

	public override bool ResolveIdentities(cDataFiles DataFiles)
	{
		return base.ResolveIdentities(DataFiles);
	}

	public static ePowderShapes ShapeFromString(string strString)
	{
		return strString switch
		{
			"Spherical" => ePowderShapes.Spherical, 
			"Extruded" => ePowderShapes.Extruded, 
			"Flake" => ePowderShapes.Flake, 
			_ => ePowderShapes.Other, 
		};
	}

	public static string ShapeString(ePowderShapes eShape)
	{
		return eShape switch
		{
			ePowderShapes.Spherical => "Spherical", 
			ePowderShapes.Extruded => "Extruded", 
			ePowderShapes.Flake => "Flake", 
			_ => "Other", 
		};
	}

	public override string ToString()
	{
		string strString = "";
		if (Manufacturer != null && m_strType != null)
		{
			strString = $"{Manufacturer.Name} {m_strType}";
		}
		return ToCrossUseString(strString);
	}

	public override bool Validate(bool fIdentityOK = false)
	{
		if (!base.Validate(fIdentityOK))
		{
			return false;
		}
		if (string.IsNullOrEmpty(m_strType))
		{
			return false;
		}
		return true;
	}
}
