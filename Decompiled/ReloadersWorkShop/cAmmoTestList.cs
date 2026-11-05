using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cAmmoTestList : List<cAmmoTest>
{
	private int m_nNewCount;

	private int m_nUpdateCount;

	public static string ExportName => "AmmoTestList";

	public int NewCount => m_nNewCount;

	public int UpdateCount => m_nUpdateCount;

	public cAmmoTestList()
	{
	}

	public cAmmoTestList(cAmmoTestList FactoryAmmoTestList)
	{
		if (FactoryAmmoTestList == null)
		{
			return;
		}
		foreach (cAmmoTest FactoryAmmoTest in FactoryAmmoTestList)
		{
			Add(new cAmmoTest(FactoryAmmoTest));
		}
	}

	public bool AddAmmoTest(cAmmoTest AmmoTest, bool fCountOnly = false)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cAmmoTest current = enumerator.Current;
				if (current.CompareTo(AmmoTest) == 0)
				{
					m_nUpdateCount += current.Append(AmmoTest, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(AmmoTest);
		}
		m_nNewCount++;
		return true;
	}

	public bool Append(cAmmoTestList AmmoTestList, bool fCountOnly = false)
	{
		foreach (cAmmoTest AmmoTest in AmmoTestList)
		{
			bool flag = false;
			using (Enumerator enumerator2 = GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					cAmmoTest current2 = enumerator2.Current;
					if (AmmoTest.CompareTo(current2) == 0)
					{
						current2.Append(AmmoTest, fCountOnly);
						flag = true;
					}
				}
			}
			if (!flag && !fCountOnly)
			{
				Add(AmmoTest);
			}
		}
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

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles, cAmmo Ammo, bool fCountOnly = false)
	{
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "AmmoTest")
			{
				cAmmoTest cAmmoTest2 = new cAmmoTest();
				cAmmoTest2.Ammo = Ammo;
				if (cAmmoTest2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddAmmoTest(cAmmoTest2);
				}
			}
		}
	}

	public bool ResolveIdentities(cDataFiles DataFiles)
	{
		bool flag = false;
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			flag = enumerator.Current.ResolveIdentities(DataFiles) || flag;
		}
		return flag;
	}
}
