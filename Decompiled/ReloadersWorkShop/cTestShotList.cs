using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cTestShotList : List<cTestShot>
{
	public static string ExportName => "TestShotList";

	public cTestStatistics Statistics => new cTestStatistics(this);

	public cTestShotList()
	{
	}

	public cTestShotList(cTestShotList TestShotList)
	{
		foreach (cTestShot TestShot in TestShotList)
		{
			Add(new cTestShot(TestShot));
		}
	}

	public void Export(StreamWriter Writer)
	{
		if (Count <= 0)
		{
			return;
		}
		Writer.WriteLine(ExportName);
		Writer.WriteLine();
		Writer.WriteLine(cTestShot.CSVLineHeader);
		Writer.WriteLine();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cTestShot current = enumerator.Current;
				Writer.WriteLine(current.CSVLine);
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
		Clear();
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "TestShot")
			{
				cTestShot cTestShot2 = new cTestShot();
				if (cTestShot2.Import(XMLDocument, xmlNode, DataFiles) && cTestShot2.Validate())
				{
					Add(cTestShot2);
				}
			}
		}
	}
}
