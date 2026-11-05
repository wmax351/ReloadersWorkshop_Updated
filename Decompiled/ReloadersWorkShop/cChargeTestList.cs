using System;
using System.Collections.Generic;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cChargeTestList : List<cChargeTest>
{
	public cChargeTestList()
	{
	}

	public cChargeTestList(cChargeTestList ChargeTestList)
	{
		foreach (cChargeTest ChargeTest in ChargeTestList)
		{
			cChargeTest chargeTest = new cChargeTest(ChargeTest);
			Add(chargeTest);
		}
		Sort(cChargeTest.Comparer);
	}

	public new void Add(cChargeTest ChargeTest)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.CompareTo(ChargeTest) == 0)
				{
					return;
				}
			}
		}
		base.Add(ChargeTest);
		Sort(cChargeTest.Comparer);
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		if (Count <= 0)
		{
			return;
		}
		XmlElement xmlElement = XMLDocument.CreateElement("ChargeTests");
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
			if (xmlNode.Name == "ChargeTest")
			{
				cChargeTest cChargeTest2 = new cChargeTest();
				if (cChargeTest2.Import(XMLDocument, xmlNode, DataFiles))
				{
					if (cChargeTest2.Validate())
					{
						Add(cChargeTest2);
					}
					else
					{
						Console.WriteLine("Invalid ChargeTest!");
					}
				}
			}
		}
	}

	public bool ResolveIdentities(cDataFiles Datafiles, cCharge Charge)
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
