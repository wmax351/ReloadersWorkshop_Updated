using System;
using System.Collections.Generic;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cChargeTest
{
	private DateTime m_TestDate = DateTime.Today;

	private string m_strSource = "";

	private cFirearm m_Firearm;

	private double m_dBarrelLength;

	private double m_dTwist;

	private int m_nMuzzleVelocity;

	private int m_nPressure;

	private double m_dBestGroup;

	private double m_dBestGroupRange;

	private string m_strNotes = "";

	private bool m_fBatchTest;

	private int m_nBatchID;

	private double m_dPowderWeight;

	public double BarrelLength
	{
		get
		{
			if (m_Firearm != null)
			{
				return m_Firearm.BarrelLength;
			}
			return m_dBarrelLength;
		}
		set
		{
			if (m_Firearm == null)
			{
				m_dBarrelLength = value;
			}
		}
	}

	public int BatchID
	{
		get
		{
			return m_nBatchID;
		}
		set
		{
			m_nBatchID = value;
		}
	}

	public bool BatchTest
	{
		get
		{
			return m_fBatchTest;
		}
		set
		{
			m_fBatchTest = value;
		}
	}

	public double BestGroup
	{
		get
		{
			return m_dBestGroup;
		}
		set
		{
			m_dBestGroup = value;
		}
	}

	public double BestGroupRange
	{
		get
		{
			return m_dBestGroupRange;
		}
		set
		{
			m_dBestGroupRange = value;
		}
	}

	public cFirearm Firearm
	{
		get
		{
			return m_Firearm;
		}
		set
		{
			m_Firearm = value;
			if (m_Firearm != null)
			{
				m_dBarrelLength = Firearm.BarrelLength;
				m_dTwist = Firearm.Twist;
			}
		}
	}

	public int MuzzleVelocity
	{
		get
		{
			return m_nMuzzleVelocity;
		}
		set
		{
			m_nMuzzleVelocity = value;
		}
	}

	public string Notes
	{
		get
		{
			return m_strNotes;
		}
		set
		{
			m_strNotes = value;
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

	public int Pressure
	{
		get
		{
			return m_nPressure;
		}
		set
		{
			m_nPressure = value;
		}
	}

	public string Source
	{
		get
		{
			return m_strSource;
		}
		set
		{
			m_strSource = value;
		}
	}

	public DateTime TestDate
	{
		get
		{
			return m_TestDate;
		}
		set
		{
			m_TestDate = value;
		}
	}

	public double Twist
	{
		get
		{
			if (m_Firearm != null)
			{
				return m_Firearm.Twist;
			}
			return m_dTwist;
		}
		set
		{
			if (m_Firearm == null)
			{
				m_dTwist = value;
			}
		}
	}

	public static string ExportName => "ChargeTest";

	public cChargeTest()
	{
	}

	public cChargeTest(cChargeTest ChargeTest)
	{
		Copy(ChargeTest);
	}

	public static int Comparer(cChargeTest Test1, cChargeTest Test2)
	{
		if (Test1 == null)
		{
			if (Test2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Test2 == null)
		{
			return 1;
		}
		return Test1.CompareTo(Test2);
	}

	public int CompareTo(cChargeTest ChargeTest)
	{
		if (ChargeTest == null)
		{
			return 1;
		}
		int num = m_TestDate.CompareTo(ChargeTest.m_TestDate);
		if (num != 0)
		{
			if (num >= 0)
			{
				return -1;
			}
			return 1;
		}
		if (num == 0)
		{
			num = m_strSource.ToUpper().CompareTo(ChargeTest.m_strSource.ToUpper());
			if (num == 0)
			{
				if (m_Firearm != null)
				{
					num = m_Firearm.CompareTo(ChargeTest.m_Firearm);
				}
				if (num == 0)
				{
					num = m_dBarrelLength.CompareTo(ChargeTest.m_dBarrelLength);
					if (num == 0)
					{
						num = m_dTwist.CompareTo(ChargeTest.m_dTwist);
						if (num == 0)
						{
							num = m_nMuzzleVelocity.CompareTo(ChargeTest.m_nMuzzleVelocity);
							if (num == 0)
							{
								num = m_nPressure.CompareTo(ChargeTest.m_nPressure);
							}
						}
					}
				}
			}
		}
		return num;
	}

	public void Copy(cBatchTest BatchTest)
	{
		if (BatchTest != null)
		{
			return;
		}
		using (List<cCharge>.Enumerator enumerator = BatchTest.Batch.Load.ChargeList.GetEnumerator())
		{
			while (enumerator.MoveNext() && enumerator.Current.PowderWeight != BatchTest.Batch.PowderWeight)
			{
			}
		}
		m_dBarrelLength = BatchTest.Firearm.BarrelLength;
		m_dBestGroup = BatchTest.BestGroup;
		m_dBestGroupRange = BatchTest.BestGroupRange;
		m_Firearm = BatchTest.Firearm;
		m_nMuzzleVelocity = BatchTest.MuzzleVelocity;
		m_strNotes = BatchTest.Notes;
		m_nPressure = BatchTest.Pressure;
		m_TestDate = BatchTest.TestDate;
		m_dTwist = BatchTest.Firearm.Twist;
		m_dPowderWeight = BatchTest.Batch.PowderWeight;
		m_fBatchTest = true;
		if (BatchTest.Batch != null)
		{
			m_nBatchID = BatchTest.Batch.BatchID;
			m_strSource = $"Batch #{BatchTest.Batch.BatchID:G0} Testing";
		}
	}

	public void Copy(cChargeTest ChargeTest)
	{
		m_TestDate = ChargeTest.m_TestDate;
		m_strSource = ChargeTest.m_strSource;
		m_Firearm = ChargeTest.m_Firearm;
		m_dBarrelLength = ChargeTest.m_dBarrelLength;
		m_dTwist = ChargeTest.m_dTwist;
		m_nMuzzleVelocity = ChargeTest.m_nMuzzleVelocity;
		m_nPressure = ChargeTest.m_nPressure;
		m_dBestGroup = ChargeTest.m_dBestGroup;
		m_dBestGroupRange = ChargeTest.m_dBestGroupRange;
		m_strNotes = ChargeTest.m_strNotes;
		m_fBatchTest = ChargeTest.m_fBatchTest;
		m_nBatchID = ChargeTest.m_nBatchID;
		m_dPowderWeight = ChargeTest.m_dPowderWeight;
	}

	public bool ResolveIdentities(cDataFiles DataFiles)
	{
		bool result = false;
		if (m_Firearm.Identity)
		{
			foreach (cFirearm firearm in DataFiles.FirearmList)
			{
				if (!firearm.Identity && firearm.CompareTo(m_Firearm) == 0)
				{
					m_Firearm = firearm;
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool Synch(cFirearm Firearm)
	{
		if (m_Firearm != null && m_Firearm.CompareTo(Firearm) == 0)
		{
			m_Firearm = Firearm;
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		string strSource = m_strSource;
		strSource = ((m_Firearm == null) ? (strSource + $", Bbl: {m_dBarrelLength:f1} Twist: {m_dTwist:f1}") : (strSource + $", Bbl: {m_Firearm.BarrelLength:f1} Twist: {m_Firearm.Twist:f1}"));
		if (m_nMuzzleVelocity > 0)
		{
			strSource += $", Muzzle Vel.: {m_nMuzzleVelocity:N0}";
		}
		if (m_nPressure > 0)
		{
			strSource += $", Pressure: {m_nPressure:N0}";
		}
		return strSource;
	}

	public bool Validate()
	{
		return true;
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		XmlElement xmlElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		XMLDocument.CreateElement("TestDate", m_TestDate, xmlElement);
		XMLDocument.CreateElement("Source", m_strSource, xmlElement);
		if (m_Firearm != null && Firearm.Validate())
		{
			m_Firearm.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		}
		XMLDocument.CreateElement("BarrelLength", m_dBarrelLength, xmlElement);
		XMLDocument.CreateElement("Twist", m_dTwist, xmlElement);
		XMLDocument.CreateElement("MuzzleVelocity", m_nMuzzleVelocity, xmlElement);
		XMLDocument.CreateElement("Pressure", m_nPressure, xmlElement);
		XMLDocument.CreateElement("BestGroup", m_dBestGroup, xmlElement);
		XMLDocument.CreateElement("BestGroupRange", m_dBestGroupRange, xmlElement);
		XMLDocument.CreateElement("Notes", m_strNotes, xmlElement);
		XMLDocument.CreateElement("BatchTest", m_fBatchTest, xmlElement);
		XMLDocument.CreateElement("BatchID", m_nBatchID, xmlElement);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "Charge":
				double.TryParse(xmlNode.FirstChild.Value, out m_dPowderWeight);
				break;
			case "TestDate":
				DateTime.TryParse(xmlNode.FirstChild.Value, out m_TestDate);
				break;
			case "Source":
				m_strSource = xmlNode.FirstChild.Value;
				break;
			case "FirearmIdentity":
				m_Firearm = cRWXMLDocument.GetFirearmByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "BarrelLength":
				double.TryParse(xmlNode.FirstChild.Value, out m_dBarrelLength);
				break;
			case "Twist":
				double.TryParse(xmlNode.FirstChild.Value, out m_dTwist);
				break;
			case "MuzzleVelocity":
				int.TryParse(xmlNode.FirstChild.Value, out m_nMuzzleVelocity);
				break;
			case "Pressure":
				int.TryParse(xmlNode.FirstChild.Value, out m_nPressure);
				break;
			case "BestGroup":
				double.TryParse(xmlNode.FirstChild.Value, out m_dBestGroup);
				break;
			case "BestGroupRange":
				double.TryParse(xmlNode.FirstChild.Value, out m_dBestGroupRange);
				break;
			case "Notes":
				m_strNotes = xmlNode.FirstChild.Value;
				break;
			case "BatchTest":
				m_fBatchTest = xmlNode.FirstChild.Value == "Yes";
				break;
			case "BatchID":
				int.TryParse(xmlNode.FirstChild.Value, out m_nBatchID);
				break;
			}
		}
		return Validate();
	}
}
