using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cBulletList : List<cBullet>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public int BulletCaliberCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cBullet current = enumerator.Current;
				num += current.BulletCaliberList.Count;
			}
			return num;
		}
	}

	public int BulletCaliberImportCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cBullet current = enumerator.Current;
				num += current.BulletCaliberList.ImportCount;
			}
			return num;
		}
	}

	public int BulletCaliberNewCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cBullet current = enumerator.Current;
				num += current.BulletCaliberList.NewCount;
			}
			return num;
		}
	}

	public int BulletCaliberUpdateCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cBullet current = enumerator.Current;
				num += current.BulletCaliberList.UpdateCount;
			}
			return num;
		}
	}

	public static string ExportName => "BulletList";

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

	public bool AddBullet(cBullet Bullet, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cBullet current = enumerator.Current;
				if (current.CompareTo(Bullet) == 0)
				{
					m_nUpdateCount += current.Append(Bullet, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(Bullet);
		}
		m_nNewCount++;
		Sort();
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
		Writer.WriteLine(cBullet.CSVLineHeader);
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
		XmlElement xMLParentElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Export(XMLDocument, xMLParentElement, fIdentityOnly: false, fIncludeTransactions);
		}
	}

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles, bool fCountOnly = false)
	{
		m_nImportCount = 0;
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Bullet")
			{
				cBullet cBullet2 = new cBullet();
				if (cBullet2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddBullet(cBullet2, fCountOnly);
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
