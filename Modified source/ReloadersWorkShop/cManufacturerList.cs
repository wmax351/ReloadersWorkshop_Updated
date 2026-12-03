using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cManufacturerList : List<cManufacturer>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public static string ExportName => "ManufacturerList";

	public int ImportCount => m_nImportCount;

	public int NewCount => m_nNewCount;

	public int UpdateCount => m_nUpdateCount;

	public bool AddManufacturer(cManufacturer Manufacturer, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cManufacturer current = enumerator.Current;
				if (current.CompareTo(Manufacturer) == 0)
				{
					m_nUpdateCount += current.Append(Manufacturer, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(Manufacturer);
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
		Writer.WriteLine(ExportName);
		Writer.WriteLine();
		string text = "";
		Writer.WriteLine(cManufacturer.CSVLineHeader);
		Writer.WriteLine();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				text = enumerator.Current.CSVLine;
				Writer.WriteLine(text);
			}
		}
		Writer.WriteLine();
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		if (Count <= 0)
		{
			return;
		}
		XmlElement xMLParentElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Export(XMLDocument, xMLParentElement);
		}
	}

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, bool fCountOnly = false)
	{
		m_nImportCount = 0;
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Manufacturer")
			{
				cManufacturer cManufacturer2 = new cManufacturer();
				cManufacturer2.Import(XMLDocument, xmlNode);
				AddManufacturer(cManufacturer2, fCountOnly);
			}
		}
	}
}
