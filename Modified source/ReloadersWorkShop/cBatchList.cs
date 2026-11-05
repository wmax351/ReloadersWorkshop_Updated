using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cBatchList : List<cBatch>
{
	public string ExportName => "BatchList";

	public bool AddBatch(cBatch Batch)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.CompareTo(Batch) == 0)
				{
					return false;
				}
			}
		}
		Add(Batch);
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
		Writer.WriteLine(cBatch.CSVLineHeader);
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

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIncludeTests = true)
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
			if (xmlNode.Name == "Batch")
			{
				cBatch cBatch2 = new cBatch();
				if (cBatch2.Import(XMLDocument, xmlNode, DataFiles))
				{
					AddBatch(cBatch2);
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
