using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cLoadList : List<cLoad>
{
	public static string ExportName => "LoadList";

	public bool AddLoad(cLoad Load)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.CompareTo(Load) == 0)
				{
					return false;
				}
			}
		}
		Add(Load);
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
		Writer.WriteLine(cLoad.CSVLineHeader);
		Writer.WriteLine();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cLoad current = enumerator.Current;
				cCaliber.CurrentFirearmType = current.FirearmType;
				text = current.CSVLine;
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

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Load")
			{
				cLoad cLoad2 = new cLoad();
				if (cLoad2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddLoad(cLoad2);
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
