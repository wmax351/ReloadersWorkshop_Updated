using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cTransactionList : List<cTransaction>
{
	public static string ExportName => "TransactionList";

	public cTransactionList()
	{
	}

	public cTransactionList(cTransactionList TransactionList)
	{
		foreach (cTransaction Transaction in TransactionList)
		{
			Add(new cTransaction(Transaction));
		}
	}

	public bool AddTransaction(cTransaction Transaction)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.CompareTo(Transaction) == 0)
				{
					return false;
				}
			}
		}
		Add(Transaction);
		return true;
	}

	public void Export(StreamWriter Writer, cSupply Supply)
	{
		if (Count <= 0)
		{
			return;
		}
		string text = "";
		Writer.WriteLine("TransactionList");
		Writer.WriteLine();
		Writer.WriteLine(cTransaction.CSVLineHeader);
		Writer.WriteLine();
		foreach (cTransaction transaction in Supply.TransactionList)
		{
			text = transaction.CSVLine;
			Writer.WriteLine(text);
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

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles, cSupply Supply)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Transaction")
			{
				cTransaction cTransaction2 = new cTransaction();
				cTransaction2.Import(XMLDocument, xmlNode, DataFiles);
				cTransaction2.Supply = Supply;
				AddTransaction(cTransaction2);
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
