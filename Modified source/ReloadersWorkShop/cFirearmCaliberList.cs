using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cFirearmCaliberList : List<cFirearmCaliber>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public static string ExportName => "FirearmCaliberList";

	public int ImportCount => m_nImportCount;

	public int NewCount => m_nNewCount;

	public int UpdateCount => m_nUpdateCount;

	public cFirearmCaliberList()
	{
	}

	public cFirearmCaliberList(cFirearmCaliberList FirearmCaliberList)
	{
		Clear();
		if (FirearmCaliberList == null)
		{
			return;
		}
		foreach (cFirearmCaliber FirearmCaliber in FirearmCaliberList)
		{
			cFirearmCaliber item = new cFirearmCaliber(FirearmCaliber);
			Add(item);
		}
	}

	public bool AddFirearmCaliber(cFirearmCaliber FirearmCaliber, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cFirearmCaliber current = enumerator.Current;
				if (current.CompareTo(FirearmCaliber) == 0)
				{
					m_nUpdateCount += current.Append(FirearmCaliber, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(FirearmCaliber);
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
		Writer.WriteLine(cAmmo.CSVLineHeader);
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

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles, bool fCountOnly = false)
	{
		m_nImportCount = 0;
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "FirearmCaliber")
			{
				cFirearmCaliber cFirearmCaliber2 = new cFirearmCaliber();
				if (cFirearmCaliber2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddFirearmCaliber(cFirearmCaliber2, fCountOnly);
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
