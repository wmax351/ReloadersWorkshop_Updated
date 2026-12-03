using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cToolList : List<cTool>
{
	private int m_nImportCount;

	private int m_nNewCount;

	private int m_nUpdateCount;

	public static string ExportName => "ToolList";

	public virtual int ImportCount => m_nImportCount;

	public virtual int NewCount => m_nNewCount;

	public virtual int UpdateCount => m_nUpdateCount;

	public bool AddTool(cTool Tool, bool fCountOnly = false)
	{
		m_nImportCount++;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cTool current = enumerator.Current;
				if (current.CompareTo(Tool) == 0)
				{
					m_nUpdateCount += current.Append(Tool, fCountOnly);
					return false;
				}
			}
		}
		if (!fCountOnly)
		{
			Add(Tool);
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
		for (int i = 0; i < 11; i++)
		{
			cTool.eToolTypes eToolTypes = (cTool.eToolTypes)i;
			Writer.WriteLine(cTool.ToolTypeString(eToolTypes));
			Writer.WriteLine();
			bool flag = false;
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					cTool current = enumerator.Current;
					if (current.ToolType == eToolTypes)
					{
						if (!flag)
						{
							Writer.WriteLine(current.CSVToolLineHeader);
							Writer.WriteLine();
							flag = true;
						}
						text = current.CSVLine;
						Writer.WriteLine(text);
					}
				}
			}
			Writer.WriteLine();
		}
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		if (Count <= 0)
		{
			return;
		}
		XmlElement xMLThisElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			XmlElement xmlTool = XMLDocument.CreateElement("Tool", xMLThisElement);
			enumerator.Current.Export(XMLDocument, xmlTool);
		}
	}

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles, bool fCountOnly = false)
	{
		m_nImportCount = 0;
		m_nNewCount = 0;
		m_nUpdateCount = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Tool")
			{
				cTool cTool2 = new cTool(cTool.eToolTypes.Other);
				if (cTool2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddTool(cTool2, fCountOnly);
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

	public void Sort(bool fSortByType = true)
	{
		cTool.SortByType = fSortByType;
		Sort(cTool.Comparer);
	}
}
