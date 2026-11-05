using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cAmmoTest
{
	private cAmmo m_Ammo;

	private DateTime m_TestDate = new DateTime(DateTime.Today.Ticks);

	private cFirearm m_Firearm;

	private double m_dBarrelLength;

	private double m_dTwist;

	private int m_nNumRounds;

	private double m_dBestGroup;

	private double m_dBestGroupRange;

	private string m_strNotes;

	private int m_nMuzzleVelocity;

	private cTestShotList m_TestShotList = new cTestShotList();

	public string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(m_TestDate.ToShortDateString() + ",", m_Firearm.ToString()), ","), m_dBarrelLength.ToString()), ","), m_dTwist.ToString()), ","), m_nNumRounds.ToString()), ","), m_dBestGroup.ToString()), ","), m_dBestGroupRange.ToString()), ","), m_nMuzzleVelocity.ToString()), ","), m_strNotes);

	public static string CSVLineHeader => "Date,Firearm,Barrel Length,Twist,NumRounds,Best Group,Best Group Range,Muzzle Velocity,Notes";

	public static string ExportName => "AmmoTest";

	public cAmmo Ammo
	{
		get
		{
			return m_Ammo;
		}
		set
		{
			m_Ammo = value;
		}
	}

	public double BarrelLength
	{
		get
		{
			return m_dBarrelLength;
		}
		set
		{
			m_dBarrelLength = value;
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
		}
	}

	public int MuzzleVelocity
	{
		get
		{
			if (m_TestShotList.Count == 0)
			{
				return m_nMuzzleVelocity;
			}
			int num = 0;
			foreach (cTestShot testShot in m_TestShotList)
			{
				num += testShot.MuzzleVelocity;
			}
			m_nMuzzleVelocity = num / m_TestShotList.Count;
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

	public int NumRounds
	{
		get
		{
			return m_nNumRounds;
		}
		set
		{
			m_nNumRounds = value;
		}
	}

	public int Pressure
	{
		get
		{
			if (m_TestShotList.Count == 0)
			{
				return 0;
			}
			int num = 0;
			foreach (cTestShot testShot in m_TestShotList)
			{
				num += testShot.Pressure;
			}
			return num / m_TestShotList.Count;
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

	public cTestShotList TestShotList
	{
		get
		{
			return m_TestShotList;
		}
		set
		{
			m_TestShotList = value;
		}
	}

	public double Twist
	{
		get
		{
			return m_dTwist;
		}
		set
		{
			m_dTwist = value;
		}
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		XmlElement xmlElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		XMLDocument.CreateElement("TestDate", m_TestDate, xmlElement);
		if (m_Firearm != null)
		{
			m_Firearm.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		}
		XMLDocument.CreateElement("BarrelLength", m_dBarrelLength, xmlElement);
		XMLDocument.CreateElement("Twist", m_dTwist, xmlElement);
		XMLDocument.CreateElement("NumRounds", m_nNumRounds, xmlElement);
		XMLDocument.CreateElement("BestGroup", m_dBestGroup, xmlElement);
		XMLDocument.CreateElement("BestGroupRange", m_dBestGroupRange, xmlElement);
		XMLDocument.CreateElement("MuzzleVelocity", m_nMuzzleVelocity, xmlElement);
		if (!string.IsNullOrEmpty(m_strNotes))
		{
			XMLDocument.CreateElement("Notes", m_strNotes, xmlElement);
		}
		m_TestShotList.Export(XMLDocument, xmlElement);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "TestDate":
				XMLDocument.Import(xmlNode, out m_TestDate);
				break;
			case "FirearmIdentity":
				m_Firearm = cRWXMLDocument.GetFirearmByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "BarrelLength":
				XMLDocument.Import(xmlNode, out m_dBarrelLength);
				break;
			case "Twist":
				XMLDocument.Import(xmlNode, out m_dTwist);
				break;
			case "NumRounds":
				XMLDocument.Import(xmlNode, out m_nNumRounds);
				break;
			case "BestGroup":
				XMLDocument.Import(xmlNode, out m_dBestGroup);
				break;
			case "BestGroupRange":
				XMLDocument.Import(xmlNode, out m_dBestGroupRange);
				break;
			case "MuzzleVelocity":
				XMLDocument.Import(xmlNode, out m_nMuzzleVelocity);
				break;
			case "Notes":
				XMLDocument.Import(xmlNode, out m_strNotes);
				break;
			case "TestShots":
			case "TestShotList":
				m_TestShotList.Import(XMLDocument, xmlNode, DataFiles);
				if (m_nNumRounds != m_TestShotList.Count)
				{
					m_nNumRounds = m_TestShotList.Count;
				}
				break;
			}
		}
		return Validate();
	}

	public cAmmoTest()
	{
	}

	public cAmmoTest(cAmmoTest AmmoTest)
	{
		Copy(AmmoTest);
	}

	public int Append(cAmmoTest AmmoTest, bool fCountOnly = false)
	{
		int num = 0;
		if (m_dBarrelLength == 0.0 && AmmoTest.m_dBarrelLength != 0.0)
		{
			if (!fCountOnly)
			{
				m_dBarrelLength = AmmoTest.m_dBarrelLength;
			}
			num++;
		}
		if (m_dTwist == 0.0 && AmmoTest.m_dTwist != 0.0)
		{
			if (!fCountOnly)
			{
				m_dTwist = AmmoTest.m_dTwist;
			}
			num++;
		}
		if (m_nNumRounds == 0 && AmmoTest.m_nNumRounds != 0)
		{
			if (!fCountOnly)
			{
				m_nNumRounds = AmmoTest.m_nNumRounds;
			}
			num++;
		}
		if (m_nMuzzleVelocity == 0 && AmmoTest.m_nMuzzleVelocity != 0)
		{
			if (!fCountOnly)
			{
				m_nMuzzleVelocity = AmmoTest.m_nMuzzleVelocity;
			}
			num++;
		}
		if (m_dBestGroup == 0.0 && AmmoTest.m_dBestGroup != 0.0)
		{
			if (!fCountOnly)
			{
				m_dBestGroup = AmmoTest.m_dBestGroup;
			}
			num++;
		}
		if (m_dBestGroupRange == 0.0 && AmmoTest.m_dBestGroupRange != 0.0)
		{
			if (!fCountOnly)
			{
				m_dBestGroupRange = AmmoTest.m_dBestGroupRange;
			}
			num++;
		}
		if (string.IsNullOrEmpty(m_strNotes) && !string.IsNullOrEmpty(AmmoTest.m_strNotes))
		{
			if (!fCountOnly)
			{
				m_strNotes = AmmoTest.m_strNotes;
			}
			num++;
		}
		return num;
	}

	public void Copy(cAmmoTest AmmoTest)
	{
		m_Ammo = AmmoTest.m_Ammo;
		m_Firearm = AmmoTest.m_Firearm;
		m_TestDate = AmmoTest.m_TestDate;
		m_dBarrelLength = AmmoTest.m_dBarrelLength;
		m_dTwist = AmmoTest.m_dTwist;
		m_nNumRounds = AmmoTest.m_nNumRounds;
		m_nMuzzleVelocity = AmmoTest.m_nMuzzleVelocity;
		m_dBestGroup = AmmoTest.m_dBestGroup;
		m_dBestGroupRange = AmmoTest.m_dBestGroupRange;
		m_strNotes = AmmoTest.m_strNotes;
		m_TestShotList = new cTestShotList(AmmoTest.TestShotList);
	}

	public static int Comparer(cAmmoTest AmmoTest1, cAmmoTest AmmoTest2)
	{
		if (AmmoTest1 == null)
		{
			if (AmmoTest2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (AmmoTest2 == null)
		{
			return 1;
		}
		return AmmoTest1.CompareTo(AmmoTest2);
	}

	public int CompareTo(cAmmoTest AmmoTest)
	{
		if (AmmoTest == null)
		{
			return 1;
		}
		int num = m_TestDate.CompareTo(AmmoTest.m_TestDate);
		if (num == 0)
		{
			num = ((m_Firearm == null) ? ((AmmoTest.m_Firearm != null) ? (-1) : 0) : ((AmmoTest.m_Firearm == null) ? 1 : m_Firearm.CompareTo(AmmoTest.m_Firearm)));
			if (num == 0)
			{
				num = m_nNumRounds.CompareTo(AmmoTest.m_nNumRounds);
				if (num == 0)
				{
					num = m_nMuzzleVelocity.CompareTo(AmmoTest.m_nMuzzleVelocity);
					if (num == 0)
					{
						num = m_dBarrelLength.CompareTo(AmmoTest.m_dBarrelLength);
						if (num == 0)
						{
							num = m_dTwist.CompareTo(AmmoTest.m_dTwist);
							if (num == 0)
							{
								num = m_dBestGroup.CompareTo(AmmoTest.m_dBestGroup);
								if (num == 0)
								{
									num = m_dBestGroupRange.CompareTo(AmmoTest.m_dBestGroupRange);
									if (num == 0)
									{
										if (m_strNotes == null)
										{
											m_strNotes = "";
										}
										num = m_strNotes.CompareTo(AmmoTest.m_strNotes);
									}
								}
							}
						}
					}
				}
			}
		}
		return num;
	}

	public bool ResolveIdentities(cDataFiles Datafiles)
	{
		bool result = false;
		if (m_Ammo != null && m_Ammo.Identity)
		{
			foreach (cAmmo ammo in Datafiles.AmmoList)
			{
				if (m_Ammo.CompareTo(ammo) == 0)
				{
					m_Ammo = ammo;
					result = true;
					break;
				}
			}
		}
		if (m_Firearm != null && m_Firearm.Identity)
		{
			foreach (cFirearm firearm in Datafiles.FirearmList)
			{
				if (m_Firearm.CompareTo(firearm) == 0)
				{
					m_Firearm = firearm;
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public void Synch(cAmmo CheckFactoryAmmo)
	{
		if (CheckFactoryAmmo != null && CheckFactoryAmmo.CompareTo(m_Ammo) == 0)
		{
			m_Ammo = CheckFactoryAmmo;
		}
	}

	public override string ToString()
	{
		return $"Firearm: {m_Firearm.ToString()}, {m_nNumRounds} Rounds Tested";
	}

	public bool Validate()
	{
		if (m_Ammo == null)
		{
			return false;
		}
		return true;
	}
}
