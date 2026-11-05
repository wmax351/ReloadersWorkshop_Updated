using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cAmmoList : cSupplyList
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public static string ExportName => "AmmoList";

	public int ImportCount => m_nImportCount;

	public int NewAmmoTestCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cAmmo cAmmo2 = (cAmmo)enumerator.Current;
				num += cAmmo2.TestList.NewCount;
			}
			return num;
		}
	}

	public int NewCount => m_nNewCount;

	public int UpdateCount => m_nUpdateCount;

	public int UpdatedAmmoTestCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cAmmo cAmmo2 = (cAmmo)enumerator.Current;
				num += cAmmo2.TestList.UpdateCount;
			}
			return num;
		}
	}

	public override bool AddSupply(cSupply Supply, bool fCountOnly = false)
	{
		if (Supply.SupplyType != cSupply.eSupplyTypes.Ammo)
		{
			return false;
		}
		m_nImportCount++;
		cAmmo cAmmo2 = (cAmmo)Supply;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cAmmo cAmmo3 = (cAmmo)enumerator.Current;
				if (cAmmo3.CompareTo(cAmmo2) == 0)
				{
					m_nUpdateCount += cAmmo3.Append(cAmmo2, fCountOnly);
					return false;
				}
			}
		}
		base.AddSupply(cAmmo2, fCountOnly);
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
				text = ((cAmmo)enumerator.Current).CSVLine;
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
			((cAmmo)enumerator.Current).Export(XMLDocument, xMLParentElement);
		}
	}

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles, bool fCountOnly = false)
	{
		m_nImportCount = 0;
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Ammo")
			{
				cAmmo cAmmo2 = new cAmmo();
				if (cAmmo2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddSupply(cAmmo2, fCountOnly);
				}
			}
		}
	}
}
