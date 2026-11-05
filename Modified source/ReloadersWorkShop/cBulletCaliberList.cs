using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cBulletCaliberList : List<cBulletCaliber>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public string ExportName => "BulletCaliberList";

	public int ImportCount => m_nImportCount;

	public int NewCount => m_nNewCount;

	public int UpdateCount => m_nUpdateCount;

	public cBulletCaliberList()
	{
	}

	public cBulletCaliberList(cBulletCaliberList CaliberList)
	{
		if (CaliberList != null)
		{
			foreach (cBulletCaliber Caliber in CaliberList)
			{
				cBulletCaliber item = new cBulletCaliber(Caliber);
				Add(item);
			}
		}
		Sort(cBulletCaliber.Comparer);
	}

	public bool AddBulletCaliber(cBulletCaliber BulletCaliber, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cBulletCaliber current = enumerator.Current;
				if (current.CompareTo(BulletCaliber) == 0)
				{
					m_nUpdateCount += current.Append(BulletCaliber, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(BulletCaliber);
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
			if (xmlNode.Name == "BulletCaliber")
			{
				cBulletCaliber cBulletCaliber2 = new cBulletCaliber();
				if (cBulletCaliber2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddBulletCaliber(cBulletCaliber2, fCountOnly);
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
