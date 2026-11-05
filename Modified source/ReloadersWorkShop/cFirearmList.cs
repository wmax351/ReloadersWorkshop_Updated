using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cFirearmList : List<cFirearm>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public static string ExportName => "FirearmList";

	public int FirearmBulletImportCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cFirearm current = enumerator.Current;
				num += current.FirearmBulletList.ImportCount;
			}
			return num;
		}
	}

	public int FirearmBulletNewCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cFirearm current = enumerator.Current;
				num += current.FirearmBulletList.NewCount;
			}
			return num;
		}
	}

	public int FirearmBulletUpdateCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cFirearm current = enumerator.Current;
				num += current.FirearmBulletList.UpdateCount;
			}
			return num;
		}
	}

	public int FirearmCaliberImportCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cFirearm current = enumerator.Current;
				num += current.CaliberList.ImportCount;
			}
			return num;
		}
	}

	public int FirearmCaliberNewCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cFirearm current = enumerator.Current;
				num += current.CaliberList.NewCount;
			}
			return num;
		}
	}

	public int FirearmCaliberUpdateCount
	{
		get
		{
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cFirearm current = enumerator.Current;
				num += current.CaliberList.UpdateCount;
			}
			return num;
		}
	}

	public int ImportCount => m_nImportCount;

	public int NewCount => m_nNewCount;

	public int UpdateCount => m_nUpdateCount;

	public bool AddFirearm(cFirearm Firearm, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cFirearm current = enumerator.Current;
				if (current.CompareTo(Firearm) == 0)
				{
					m_nUpdateCount += current.Append(Firearm, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(Firearm);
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
		Writer.WriteLine(cFirearm.CSVLineHeader);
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
			cFirearm current = enumerator.Current;
			if (current.Validate())
			{
				current.Export(XMLDocument, xmlElement);
			}
		}
	}

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles, bool fCountOnly = false)
	{
		m_nImportCount = 0;
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Firearm")
			{
				cFirearm cFirearm2 = new cFirearm();
				if (cFirearm2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddFirearm(cFirearm2, fCountOnly);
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

	public bool Validate()
	{
		bool result = true;
		bool flag;
		do
		{
			flag = false;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cFirearm current = enumerator.Current;
				if (!current.Validate())
				{
					result = false;
					Remove(current);
					flag = true;
					break;
				}
			}
		}
		while (flag);
		return result;
	}
}
