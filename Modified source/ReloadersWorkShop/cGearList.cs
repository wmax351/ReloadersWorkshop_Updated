using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cGearList : List<cGear>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public static string ExportName => "GearList";

	public virtual int ImportCount => m_nImportCount;

	public virtual int NewCount => m_nNewCount;

	public virtual int UpdateCount => m_nUpdateCount;

	public bool AddGear(cGear Gear, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cGear current = enumerator.Current;
				if (current.CompareTo(Gear) == 0)
				{
					m_nUpdateCount += current.Append(Gear, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(Gear);
		}
		m_nNewCount++;
		return true;
	}

	public void Export(StreamWriter Writer)
	{
		if (Count <= 0)
		{
			return;
		}
		string text = "";
		Writer.WriteLine(ExportName);
		Writer.WriteLine();
		for (int i = 0; i < 12; i++)
		{
			cGear.eGearTypes eGearTypes = (cGear.eGearTypes)i;
			Writer.WriteLine(cGear.GearTypeString(eGearTypes));
			Writer.WriteLine();
			bool flag = false;
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					cGear current = enumerator.Current;
					if (current.GearType == eGearTypes)
					{
						if (!flag)
						{
							Writer.WriteLine(current.CSVGearLineHeader);
							Writer.WriteLine();
							flag = true;
						}
						text = current.CSVLine;
						Writer.WriteLine(text);
					}
				}
			}
			Writer.WriteLine();
		}
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		if (Count <= 0)
		{
			return;
		}
		XmlElement xMLThisElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			XmlElement xmlGear = XMLDocument.CreateElement("Gear", xMLThisElement);
			enumerator.Current.Export(XMLDocument, xmlGear);
		}
	}

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles, bool fCountOnly = false)
	{
		m_nImportCount = 0;
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Gear" || xmlNode.Name == cScope.ExportName || xmlNode.Name == cRedDot.ExportName)
			{
				XmlNode gearNode = xmlNode;
				if (xmlNode.Name == "Gear" && xmlNode.FirstChild?.Name == cScope.ExportName)
				{
					gearNode = xmlNode.FirstChild;
				}
				else if (xmlNode.Name == "Gear" && xmlNode.FirstChild?.Name == cRedDot.ExportName)
				{
					gearNode = xmlNode.FirstChild;
				}
				XmlNode gearTypeNode = gearNode.SelectSingleNode("GearType");
				cGear.eGearTypes gearType = cGear.GearTypeFromString(gearTypeNode?.InnerText ?? gearNode.Name);
				cGear cGear2 = cGear.CreateGearObject(gearType);
				if (cGear2.Import(XMLDocument, gearNode, DataFiles))
				{
					AddGear(cGear2, fCountOnly);
				}
			}
		}
	}

	public bool ResolveIdentities(cDataFiles Datafiles)
	{
		bool flag = false;
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			flag = enumerator.Current.ResolveIdentities(Datafiles) || flag;
		}
		return flag;
	}

	public void Sort(bool fSortByType = true)
	{
		cGear.SortByType = fSortByType;
		Sort(cGear.Comparer);
	}
}
