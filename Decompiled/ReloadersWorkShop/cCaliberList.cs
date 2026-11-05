using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cCaliberList : List<cCaliber>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public string ExportName => "CaliberList";

	public int ImportCount => m_nImportCount;

	public int NewCount => m_nNewCount;

	public int UpdateCount => m_nUpdateCount;

	public cCaliberList()
	{
		Clear();
	}

	public cCaliberList(cCaliberList CaliberList)
	{
		Clear();
		foreach (cCaliber Caliber in CaliberList)
		{
			Add(Caliber);
		}
	}

	public bool AddCaliber(cCaliber Caliber, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cCaliber current = enumerator.Current;
				if (current.CompareTo(Caliber) == 0)
				{
					m_nUpdateCount += current.Append(Caliber, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(Caliber);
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
		Writer.WriteLine(cCaliber.CSVLineHeader);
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
		XmlElement xmlElement = XMLDocument.CreateElement(ExportName);
		XMLParentElement.AppendChild(xmlElement);
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Export(XMLDocument, xmlElement);
		}
	}

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, bool fCountOnly = false)
	{
		m_nImportCount = 0;
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Caliber")
			{
				cCaliber cCaliber2 = new cCaliber();
				if (cCaliber2.Import(XMLDocument, xmlNode))
				{
					AddCaliber(cCaliber2, fCountOnly);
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
}
