using System;
using System.Collections.Generic;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cFirearmBulletList : List<cFirearmBullet>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public string ExportName => "FirearmBulletList";

	public int ImportCount => m_nImportCount;

	public int NewCount => m_nNewCount;

	public int UpdateCount => m_nUpdateCount;

	public cFirearmBulletList()
	{
	}

	public cFirearmBulletList(cFirearmBulletList FirearmBulletList)
	{
		Clear();
		if (FirearmBulletList == null)
		{
			return;
		}
		foreach (cFirearmBullet FirearmBullet in FirearmBulletList)
		{
			cFirearmBullet item = new cFirearmBullet(FirearmBullet);
			Add(item);
		}
	}

	public bool AddFirearmBullet(cFirearmBullet FirearmBullet, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cFirearmBullet current = enumerator.Current;
				if (current.CompareTo(FirearmBullet) == 0)
				{
					m_nUpdateCount += current.Append(FirearmBullet, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(FirearmBullet);
		}
		m_nNewCount++;
		return true;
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

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		m_nImportCount = 0;
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "FirearmBullet")
			{
				cFirearmBullet cFirearmBullet2 = new cFirearmBullet();
				if (cFirearmBullet2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddFirearmBullet(cFirearmBullet2);
				}
			}
		}
	}
}
