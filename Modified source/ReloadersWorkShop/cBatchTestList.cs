using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cBatchTestList : List<cBatchTest>
{
	public string ExportName => "BatchTestList";

	public cBatchTestList()
	{
	}

	public cBatchTestList(cBatchTestList BatchTestList)
	{
		if (BatchTestList == null)
		{
			return;
		}
		foreach (cBatchTest BatchTest in BatchTestList)
		{
			Add(new cBatchTest(BatchTest));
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
				cBatchTest current = enumerator.Current;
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
		XmlElement xMLParentElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Export(XMLDocument, xMLParentElement);
		}
	}

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		Clear();
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "BatchTest")
			{
				cBatchTest cBatchTest2 = new cBatchTest();
				if (cBatchTest2.Import(XMLDocument, xmlNode, DataFiles))
				{
					if (cBatchTest2.Validate())
					{
						Add(cBatchTest2);
					}
					else
					{
						Console.WriteLine("Invalid BatchTest!");
					}
				}
			}
		}
	}
}
