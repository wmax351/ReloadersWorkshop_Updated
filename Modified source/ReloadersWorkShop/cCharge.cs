using System;
using System.Xml;
using CommonLib.Conversions;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

[Serializable]
public class cCharge
{
	private double m_dPowderWeight;

	private double m_dFillRatio;

	private bool m_fFavorite;

	private bool m_fReject;

	private cChargeTestList m_TestList = new cChargeTestList();

	public bool Favorite
	{
		get
		{
			return m_fFavorite;
		}
		set
		{
			m_fFavorite = value;
		}
	}

	public double FillRatio
	{
		get
		{
			return m_dFillRatio;
		}
		set
		{
			m_dFillRatio = value;
			if (m_dFillRatio < 0.0)
			{
				m_dFillRatio = 0.0;
			}
			if (m_dFillRatio > 150.0)
			{
				m_dFillRatio = 150.0;
			}
		}
	}

	public double PowderWeight
	{
		get
		{
			return m_dPowderWeight;
		}
		set
		{
			m_dPowderWeight = value;
		}
	}

	public bool Reject
	{
		get
		{
			return m_fReject;
		}
		set
		{
			m_fReject = value;
		}
	}

	public cChargeTestList TestList => m_TestList;

	public string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("," + m_dPowderWeight, ","), m_dFillRatio.ToString()), ","), m_fFavorite ? "Yes" : "-"), ","), m_fReject ? "Yes" : "-");

	public static string CSVLineHeader => "Powder Weight,Fill Ratio,Favorite,Reject";

	public cCharge()
	{
	}

	public cCharge(cCharge Charge)
	{
		m_dPowderWeight = Charge.m_dPowderWeight;
		m_dFillRatio = Charge.m_dFillRatio;
		m_fFavorite = Charge.m_fFavorite;
		m_fReject = Charge.m_fReject;
		m_TestList = new cChargeTestList(Charge.m_TestList);
	}

	public void AddTest(cChargeTest NewChargeTest)
	{
		bool flag = false;
		foreach (cChargeTest test in m_TestList)
		{
			if (test.CompareTo(NewChargeTest) == 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_TestList.Add(NewChargeTest);
		}
	}

	public static int Comparer(cCharge Charge1, cCharge Charge2)
	{
		if (Charge1 == null)
		{
			if (Charge2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Charge2 == null)
		{
			return 1;
		}
		return Charge1.CompareTo(Charge2);
	}

	public int CompareTo(cCharge Charge)
	{
		if (Charge == null)
		{
			return 1;
		}
		return m_dPowderWeight.CompareTo(Charge.m_dPowderWeight);
	}

	public bool ResolveIdentities(cDataFiles DataFiles)
	{
		return m_TestList.ResolveIdentities(DataFiles, this);
	}

	public void SetTestData()
	{
		foreach (cChargeTest test in TestList)
		{
			test.PowderWeight = m_dPowderWeight;
		}
	}

	public bool Synch(cFirearm Firearm)
	{
		bool result = false;
		foreach (cChargeTest test in m_TestList)
		{
			result = test.Synch(Firearm);
		}
		return result;
	}

	public override string ToString()
	{
		return string.Format(string.Concat("{0:F" + $"{cPreferences.StaticPreferences.PowderWeightDecimals:G0}", "}{1}"), Math.Round(cPreferences.StaticPreferences.MetricPowderWeights ? cConversions.GrainsToGrams(m_dPowderWeight) : m_dPowderWeight, cPreferences.StaticPreferences.PowderWeightDecimals), (m_dFillRatio > 100.0) ? "C" : "");
	}

	public bool Validate()
	{
		return m_dPowderWeight != 0.0;
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		XmlElement xmlElement = XMLDocument.CreateElement("Charge");
		XMLParentElement.AppendChild(xmlElement);
		XmlElement xmlElement2 = XMLDocument.CreateElement("PowderWeight");
		XmlText newChild = XMLDocument.CreateTextNode($"{m_dPowderWeight}");
		xmlElement2.AppendChild(newChild);
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = XMLDocument.CreateElement("FillRatio");
		newChild = XMLDocument.CreateTextNode($"{m_dFillRatio}");
		xmlElement2.AppendChild(newChild);
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = XMLDocument.CreateElement("Favorite");
		newChild = XMLDocument.CreateTextNode(m_fFavorite ? "Yes" : "-");
		xmlElement2.AppendChild(newChild);
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = XMLDocument.CreateElement("Reject");
		newChild = XMLDocument.CreateTextNode(m_fReject ? "Yes" : "-");
		xmlElement2.AppendChild(newChild);
		xmlElement.AppendChild(xmlElement2);
		TestList.Export(XMLDocument, xmlElement);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "PowderWeight":
				double.TryParse(xmlNode.FirstChild.Value, out m_dPowderWeight);
				break;
			case "FillRatio":
				double.TryParse(xmlNode.FirstChild.Value, out m_dFillRatio);
				break;
			case "Favorite":
				m_fFavorite = xmlNode.FirstChild.Value == "Yes";
				break;
			case "Reject":
				m_fReject = xmlNode.FirstChild.Value == "Yes";
				break;
			case "ChargeTestList":
			case "ChargeTests":
				m_TestList.Import(XMLDocument, xmlNode, DataFiles);
				break;
			}
		}
		return Validate();
	}
}
