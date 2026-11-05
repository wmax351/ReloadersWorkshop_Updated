using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cCaseList : List<cCase>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public string ExportName => "Cases";

	public int HandgunCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.FirearmType == cFirearm.eFireArmType.Handgun)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int ImportCount => m_nImportCount;

	public int NewCount => m_nNewCount;

	public int RifleCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.FirearmType == cFirearm.eFireArmType.Rifle)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int UpdateCount => m_nUpdateCount;

	public bool AddCase(cCase Case, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cCase current = enumerator.Current;
				if (current.CompareTo(Case) == 0)
				{
					m_nUpdateCount += current.Append(Case, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(Case);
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
		Writer.WriteLine(cCase.CSVLineHeader);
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
			if (xmlNode.Name == "Case")
			{
				cCase cCase2 = new cCase();
				if (cCase2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddCase(cCase2, fCountOnly);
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
