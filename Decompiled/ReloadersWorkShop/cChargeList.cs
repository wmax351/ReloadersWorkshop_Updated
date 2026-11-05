using System;
using System.Collections.Generic;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cChargeList : List<cCharge>
{
	public static string ExportName => "ChargeList";

	public cCharge MinCharge
	{
		get
		{
			cCharge cCharge2 = null;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cCharge current = enumerator.Current;
				if (cCharge2 == null || current.PowderWeight < cCharge2.PowderWeight)
				{
					cCharge2 = current;
				}
			}
			return cCharge2;
		}
	}

	public cCharge MaxCharge
	{
		get
		{
			cCharge cCharge2 = null;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				cCharge current = enumerator.Current;
				if (cCharge2 == null || current.PowderWeight > cCharge2.PowderWeight)
				{
					cCharge2 = current;
				}
			}
			return cCharge2;
		}
	}

	public cChargeList()
	{
	}

	public cChargeList(cChargeList ChargeList)
	{
		foreach (cCharge Charge in ChargeList)
		{
			cCharge item = new cCharge(Charge);
			Add(item);
		}
		Sort(new cChargeComparer());
	}

	public cCharge AddCharge(cCharge Charge)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cCharge current = enumerator.Current;
				if (Charge.CompareTo(current) == 0)
				{
					return current;
				}
			}
		}
		Add(Charge);
		Sort(new cChargeComparer());
		return Charge;
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		XmlElement xMLParentElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Export(XMLDocument, xMLParentElement);
		}
	}

	public void Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Name == "Charge")
			{
				cCharge cCharge2 = new cCharge();
				if (cCharge2.Import(XMLDocument, xmlNode, DataFiles))
				{
					if (cCharge2.Validate())
					{
						AddCharge(cCharge2);
					}
					else
					{
						Console.WriteLine("Invalid Charge!");
					}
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
