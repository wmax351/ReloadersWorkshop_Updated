using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cPowderList : List<cPowder>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public string ExportName => "Powders";

	public int ImportCount => m_nImportCount;

	public int NewCount => m_nNewCount;

	public int UpdateCount => m_nUpdateCount;

	public bool AddPowder(cPowder Powder, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cPowder current = enumerator.Current;
				if (current.CompareTo(Powder) == 0)
				{
					m_nUpdateCount += current.Append(Powder, fCountOnly);
				}
			}
		}
		if (!fCountOnly)
		{
			Add(Powder);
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
		Writer.WriteLine(cPowder.CSVLineHeader);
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

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIncludeTransactions = true)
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
			enumerator.Current.Export(XMLDocument, xmlElement, fIdentityOnly: false, fIncludeTransactions);
		}
	}

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles, bool fCountOnly = false)
	{
		m_nImportCount = 0;
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Powder")
			{
				cPowder cPowder2 = new cPowder();
				if (cPowder2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddPowder(cPowder2, fCountOnly);
				}
			}
		}
	}

	public void RecalulateInventory(cDataFiles DataFiles)
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.RecalculateInventory(DataFiles);
		}
	}
}
