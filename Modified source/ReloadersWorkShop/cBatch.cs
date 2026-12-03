using System;
using System.Xml;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

[Serializable]
public class cBatch : IComparable
{
	private int m_nBatchID;

	private string m_strUserID = "";

	public enum eCrimpType
	{
		None,
		Taper,
		Roll,
		Profile,
		Factory
	}

	[System.Runtime.Serialization.OptionalField]
	private eCrimpType m_eCrimpType;

	[System.Runtime.Serialization.OptionalField]
	private string m_strCrimpDie = "";

	[System.Runtime.Serialization.OptionalField]
	private double m_dCrimpDiameter;

	[System.Runtime.Serialization.OptionalField]
	private double m_dBaseToShoulder;

	[System.Runtime.Serialization.OptionalField]
	private bool m_fOldPrimers;

	[System.Runtime.Serialization.OptionalField]
	private bool m_fOldPowder;

	[System.Runtime.Serialization.OptionalField]
	private string m_strExpanderType = "";

	[System.Runtime.Serialization.OptionalField]
	private double m_dExpanderDiameter;

	public string ExpanderType
	{
		get
		{
			return m_strExpanderType ?? "";
		}
		set
		{
			m_strExpanderType = value ?? "";
		}
	}

	public double ExpanderDiameter
	{
		get
		{
			return m_dExpanderDiameter;
		}
		set
		{
			m_dExpanderDiameter = value;
		}
	}

	[System.Runtime.Serialization.OptionalField]
	private string m_strCaseLube = "";

	[System.Runtime.Serialization.OptionalField]
	private string m_strNotes = "";

	private DateTime m_DateLoaded = DateTime.Today;

	private cLoad m_Load;

	private cFirearm m_Firearm;

	private double m_dPowderWeight;

	private bool m_fTrackInventory;

	private int m_nNumRounds;

	private int m_nTimesFired;

	private double m_dCOL;

	private double m_dCBTO;

	private double m_dHeadSpace;

	private double m_dNeckSize;

	private double m_dNeckWall;

	private double m_dCaseTrimLength;

	private double m_dBulletDiameter;

	private bool m_fFullLengthSized;

	private bool m_fNeckSized;

	private bool m_fExpandedNeck;

	private bool m_fGasCheck;

	private bool m_fNeckTurned;

	private bool m_fAnnealed;

	private bool m_fModifiedBullet;

	private bool m_fJumpSet;

	private double m_dJump;

	private int m_nOCWBatchID;

	private cBatchTestList m_BatchTestList = new cBatchTestList();

	private bool m_fArchive;

	private bool m_fChecked;

	private int m_nNumPrinted;

	public bool Annealed
	{
		get
		{
			return m_fAnnealed;
		}
		set
		{
			m_fAnnealed = value;
		}
	}

	public bool Archived
	{
		get
		{
			return m_fArchive;
		}
		set
		{
			m_fArchive = value;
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

	public string BatchIDString
	{
		get
		{
			string text = $"{m_nBatchID:G0}";
			if (m_nOCWBatchID != 0)
			{
				text = ((m_nBatchID != m_nOCWBatchID) ? (text + $" - ocw {m_nOCWBatchID:G0}") : (text + " - ocw"));
			}
			if (m_fArchive)
			{
				text += " - Archived";
			}
			if (cPreferences.StaticPreferences.TrackInventory && !m_fTrackInventory)
			{
				text += " *";
			}
			return text;
		}
	}

	public double BatchCost
	{
		get
		{
			double num = 0.0;
			if (Load != null)
			{
				num += Load.Bullet.CostEach * (double)m_nNumRounds;
				num += Load.Case.CostEach * (double)m_nNumRounds;
				num += Load.Primer.CostEach * (double)m_nNumRounds;
				num += m_dPowderWeight * Load.Powder.CostEach * (double)m_nNumRounds;
			}
			return num;
		}
	}

	public cBatchTest BatchTest
	{
		get
		{
			if (m_BatchTestList != null && m_BatchTestList.Count > 0)
			{
				return m_BatchTestList[0];
			}
			return null;
		}
		set
		{
			if (m_BatchTestList == null)
			{
				m_BatchTestList = new cBatchTestList();
			}
			// Replaces or removes only the primary (first) test; other tests are preserved.
			if (value == null)
			{
				if (m_BatchTestList.Count > 0)
				{
					m_BatchTestList.RemoveAt(0);
				}
			}
			else if (m_BatchTestList.Count > 0)
			{
				m_BatchTestList[0] = value;
			}
			else
			{
				m_BatchTestList.Add(value);
			}
		}
	}

	public void SetPrimaryTest(int Index)
	{
		if (m_BatchTestList != null && Index > 0 && Index < m_BatchTestList.Count)
		{
			cBatchTest item = m_BatchTestList[Index];
			m_BatchTestList.RemoveAt(Index);
			m_BatchTestList.Insert(0, item);
		}
	}

	// Rebuilds the single charge test linked to this batch from the current primary test.
	public void SyncPrimaryChargeTest()
	{
		if (m_Load == null)
		{
			return;
		}
		foreach (cCharge charge in m_Load.ChargeList)
		{
			charge.TestList.RemoveAll((cChargeTest test) => test.BatchTest && test.BatchID == m_nBatchID);
		}
		cBatchTest batchTest = BatchTest;
		if (batchTest == null || batchTest.Firearm == null)
		{
			return;
		}
		foreach (cCharge charge2 in m_Load.ChargeList)
		{
			if (charge2.PowderWeight == m_dPowderWeight)
			{
				cChargeTest cChargeTest2 = new cChargeTest();
				charge2.TestList.Add(cChargeTest2);
				cChargeTest2.TestDate = batchTest.TestDate;
				cChargeTest2.Firearm = batchTest.Firearm;
				cChargeTest2.Source = $"Batch #{m_nBatchID:G} Testing";
				cChargeTest2.BarrelLength = batchTest.Firearm.BarrelLength;
				cChargeTest2.Twist = batchTest.Firearm.Twist;
				cChargeTest2.BestGroup = batchTest.BestGroup;
				cChargeTest2.BestGroupRange = batchTest.BestGroupRange;
				cChargeTest2.MuzzleVelocity = batchTest.MuzzleVelocity;
				cChargeTest2.Pressure = batchTest.Pressure;
				cChargeTest2.Notes = batchTest.Notes;
				cChargeTest2.BatchTest = true;
				cChargeTest2.BatchID = m_nBatchID;
			}
		}
	}

	public cBatchTestList BatchTestList
	{
		get
		{
			if (m_BatchTestList == null)
			{
				m_BatchTestList = new cBatchTestList();
			}
			return m_BatchTestList;
		}
	}

	public double BulletDiameter
	{
		get
		{
			return m_dBulletDiameter;
		}
		set
		{
			m_dBulletDiameter = value;
		}
	}

	public double CartridgeCost
	{
		get
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			if (Load != null && Load.Bullet != null)
			{
				num = Load.Bullet.CostEach;
				num2 = Load.Case.CostEach;
				if (m_nTimesFired > 0)
				{
					num2 /= (double)m_nTimesFired + 1.0;
				}
				num3 = Load.Powder.CostEach * (m_dPowderWeight / (cPreferences.StaticPreferences.MetricCanWeights ? 1000.0 : 7000.0));
				num4 = Load.Primer.CostEach;
			}
			return num + num2 + num3 + num4;
		}
	}

	public double CaseTrimLength
	{
		get
		{
			return m_dCaseTrimLength;
		}
		set
		{
			m_dCaseTrimLength = value;
		}
	}

	public double CBTO
	{
		get
		{
			return m_dCBTO;
		}
		set
		{
			m_dCBTO = value;
		}
	}

	public bool Checked
	{
		get
		{
			return m_fChecked;
		}
		set
		{
			m_fChecked = value;
		}
	}

	public double COL
	{
		get
		{
			return m_dCOL;
		}
		set
		{
			m_dCOL = value;
		}
	}

	public double Cost => CartridgeCost * (double)m_nNumRounds;

	public string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("" + m_nBatchID, ","), m_strUserID), ","), m_DateLoaded.ToShortDateString()), ","), m_Load.Bullet.ToString()), ","), m_Load.Powder.ToString()), ","), m_Load.Primer.ToString()), ","), m_Load.Case.ToString()), ","), m_Firearm?.ToString()), ","), m_dPowderWeight.ToString()), ","), m_nNumRounds.ToString()), ","), m_nTimesFired.ToString()), ","), m_dCOL.ToString()), ","), m_dCBTO.ToString()), ","), m_dHeadSpace.ToString()), ","), m_dNeckSize.ToString()), ","), m_dNeckWall.ToString()), ","), m_dCaseTrimLength.ToString()), ","), m_dBulletDiameter.ToString()), ","), m_fFullLengthSized ? "Yes," : "-,"), m_fNeckSized ? "Yes," : "-,"), m_fExpandedNeck ? "Yes," : "-,"), m_fGasCheck ? "Yes," : "-,"), m_fNeckTurned ? "Yes," : "-,"), m_fAnnealed ? "Yes," : "-,"), m_fModifiedBullet ? "Yes," : "-,"), m_fJumpSet ? "Yes," : "-,"), m_dJump.ToString()), ","), m_fArchive ? "Yes" : "-");

	public static string CSVLineHeader => "Batch ID,User Batch ID,Date Loaded,Bullet,Powder,Primer,Case,Firearm,Powder Weight,Num Rounds,Times Case Fired,COAL,CBTO,Headspace,Neck Size,Neck Wall," + "Case Trim Length,Bullet Diameter,Full-Length Sized,GasCheck,Neck Sized,Expanded Neck,Nect Turned,Annealed,Modified Bullet,Jumpset,Jump,Archived";

	public DateTime DateLoaded
	{
		get
		{
			return m_DateLoaded;
		}
		set
		{
			m_DateLoaded = value;
		}
	}

	public bool ExpandedNeck
	{
		get
		{
			return m_fExpandedNeck;
		}
		set
		{
			m_fExpandedNeck = value;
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

	public bool FullLengthSized
	{
		get
		{
			return m_fFullLengthSized;
		}
		set
		{
			m_fFullLengthSized = value;
		}
	}

	public bool GasCheck
	{
		get
		{
			return m_fGasCheck;
		}
		set
		{
			m_fGasCheck = value;
		}
	}

	public double HeadSpace
	{
		get
		{
			return m_dHeadSpace;
		}
		set
		{
			m_dHeadSpace = value;
		}
	}

	public double Jump
	{
		get
		{
			return m_dJump;
		}
		set
		{
			m_dJump = value;
		}
	}

	public bool JumpSet
	{
		get
		{
			return m_fJumpSet;
		}
		set
		{
			m_fJumpSet = value;
		}
	}

	public cLoad Load
	{
		get
		{
			return m_Load;
		}
		set
		{
			m_Load = value;
		}
	}

	public bool ModifiedBullet
	{
		get
		{
			return m_fModifiedBullet;
		}
		set
		{
			m_fModifiedBullet = value;
		}
	}

	public double NeckSize
	{
		get
		{
			return m_dNeckSize;
		}
		set
		{
			m_dNeckSize = value;
		}
	}

	public bool NeckSized
	{
		get
		{
			return m_fNeckSized;
		}
		set
		{
			m_fNeckSized = value;
		}
	}

	public bool NeckTurned
	{
		get
		{
			return m_fNeckTurned;
		}
		set
		{
			m_fNeckTurned = value;
		}
	}

	public double NeckWall
	{
		get
		{
			return m_dNeckWall;
		}
		set
		{
			m_dNeckWall = value;
		}
	}

	public int NumPrinted
	{
		get
		{
			return m_nNumPrinted;
		}
		set
		{
			m_nNumPrinted = value;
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

	public int OCWBatchID
	{
		get
		{
			return m_nOCWBatchID;
		}
		set
		{
			m_nOCWBatchID = value;
		}
	}

	public double PowderWeight
	{
		get
		{
			return Math.Round(m_dPowderWeight, cPreferences.StaticPreferences.PowderWeightDecimals);
		}
		set
		{
			m_dPowderWeight = Math.Round(value, cPreferences.StaticPreferences.PowderWeightDecimals);
		}
	}

	public int TimesFired
	{
		get
		{
			return m_nTimesFired;
		}
		set
		{
			m_nTimesFired = value;
		}
	}

	public bool TrackInventory
	{
		get
		{
			return m_fTrackInventory;
		}
		set
		{
			m_fTrackInventory = value;
		}
	}

	public string UserID
	{
		get
		{
			return m_strUserID;
		}
		set
		{
			m_strUserID = value;
		}
	}

	public string Notes
	{
		get
		{
			return m_strNotes ?? "";
		}
		set
		{
			m_strNotes = value ?? "";
		}
	}

	public eCrimpType CrimpType
	{
		get
		{
			return m_eCrimpType;
		}
		set
		{
			m_eCrimpType = value;
		}
	}

	public string CrimpDie
	{
		get
		{
			return m_strCrimpDie ?? "";
		}
		set
		{
			m_strCrimpDie = value ?? "";
		}
	}

	public double CrimpDiameter
	{
		get
		{
			return m_dCrimpDiameter;
		}
		set
		{
			m_dCrimpDiameter = value;
		}
	}

	public double BaseToShoulder
	{
		get
		{
			return m_dBaseToShoulder;
		}
		set
		{
			m_dBaseToShoulder = value;
		}
	}

	public bool OldPrimers
	{
		get
		{
			return m_fOldPrimers;
		}
		set
		{
			m_fOldPrimers = value;
		}
	}

	public bool OldPowder
	{
		get
		{
			return m_fOldPowder;
		}
		set
		{
			m_fOldPowder = value;
		}
	}

	public string CaseLube
	{
		get
		{
			return m_strCaseLube ?? "";
		}
		set
		{
			m_strCaseLube = value ?? "";
		}
	}

	public static string ExportName => "Batch";

	public cBatch()
	{
	}

	public cBatch(cBatch Batch)
	{
		Copy(Batch);
	}

	public static int Comparer(cBatch Batch1, cBatch Batch2)
	{
		if (Batch1 == null)
		{
			if (Batch2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Batch2 == null)
		{
			return 1;
		}
		return Batch1.CompareTo(Batch2);
	}

	public int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		cBatch cBatch2 = (cBatch)obj;
		return m_nBatchID.CompareTo(cBatch2.m_nBatchID);
	}

	public void Copy(cBatch Batch)
	{
		m_nBatchID = Batch.m_nBatchID;
		m_nOCWBatchID = Batch.m_nOCWBatchID;
		m_strUserID = Batch.m_strUserID;
		m_strNotes = Batch.m_strNotes;
		m_eCrimpType = Batch.m_eCrimpType;
		m_strCrimpDie = Batch.m_strCrimpDie;
		m_dCrimpDiameter = Batch.m_dCrimpDiameter;
		m_dBaseToShoulder = Batch.m_dBaseToShoulder;
		m_fOldPrimers = Batch.m_fOldPrimers;
		m_fOldPowder = Batch.m_fOldPowder;
		m_strCaseLube = Batch.m_strCaseLube;
		m_strExpanderType = Batch.m_strExpanderType;
		m_dExpanderDiameter = Batch.m_dExpanderDiameter;
		m_DateLoaded = new DateTime(Batch.DateLoaded.Ticks);
		m_dPowderWeight = Batch.m_dPowderWeight;
		m_nNumRounds = Batch.m_nNumRounds;
		m_nTimesFired = Batch.m_nTimesFired;
		m_dCOL = Batch.m_dCOL;
		m_dCBTO = Batch.m_dCBTO;
		m_dHeadSpace = Batch.m_dHeadSpace;
		m_dNeckSize = Batch.m_dNeckSize;
		m_dNeckWall = Batch.m_dNeckWall;
		m_dCaseTrimLength = Batch.m_dCaseTrimLength;
		m_dBulletDiameter = Batch.m_dBulletDiameter;
		m_fFullLengthSized = Batch.m_fFullLengthSized;
		m_fNeckSized = Batch.m_fNeckSized;
		m_fExpandedNeck = Batch.m_fExpandedNeck;
		m_fGasCheck = Batch.m_fGasCheck;
		m_fNeckTurned = Batch.m_fNeckTurned;
		m_fAnnealed = Batch.m_fAnnealed;
		m_fModifiedBullet = Batch.m_fModifiedBullet;
		m_fJumpSet = Batch.m_fJumpSet;
		m_dJump = Batch.m_dJump;
		m_Firearm = Batch.m_Firearm;
		m_Load = Batch.m_Load;
		m_BatchTestList = new cBatchTestList(Batch.BatchTestList);
		m_fArchive = Batch.m_fArchive;
		m_fTrackInventory = Batch.m_fTrackInventory;
	}

	public bool ResolveIdentities(cDataFiles DataFiles)
	{
		bool result = false;
		if (m_Firearm != null && m_Firearm.Identity)
		{
			foreach (cFirearm firearm in DataFiles.FirearmList)
			{
				if (!firearm.Identity && m_Firearm.CompareTo(firearm) == 0)
				{
					m_Firearm = firearm;
					result = true;
					break;
				}
			}
		}
		if (m_Load != null && m_Load.Identity)
		{
			foreach (cLoad load in DataFiles.LoadList)
			{
				if (!load.Identity && m_Load.CompareTo(load) == 0)
				{
					m_Load = load;
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool Synch()
	{
		if (m_BatchTestList == null)
		{
			m_BatchTestList = new cBatchTestList();
		}
		foreach (cBatchTest batchTest in m_BatchTestList)
		{
			batchTest.Batch = this;
		}
		return true;
	}

	public bool Synch(cLoad Load)
	{
		if (m_Load != null && m_Load.CompareTo(Load) == 0)
		{
			m_Load = Load;
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return $"Batch #{m_nBatchID:N0} - {m_Load.Bullet.ToString()} Bullet with {m_dPowderWeight:F1} grs of {m_Load.Powder.ToString()} Powder";
	}

	public bool Validate()
	{
		if (m_fArchive)
		{
			return true;
		}
		if (m_nBatchID == 0)
		{
			return false;
		}
		if (m_Load == null)
		{
			return false;
		}
		if (!m_Load.Validate())
		{
			return false;
		}
		if (m_dPowderWeight == 0.0)
		{
			return false;
		}
		return true;
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		XmlElement xmlElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		XMLDocument.CreateElement("BatchID", m_nBatchID, xmlElement);
		if (!string.IsNullOrEmpty(m_strUserID))
		{
			XMLDocument.CreateElement("UserBatchID", m_strUserID, xmlElement);
		}
		if (!string.IsNullOrEmpty(m_strNotes))
		{
			XMLDocument.CreateElement("Notes", m_strNotes, xmlElement);
		}
		XMLDocument.CreateElement("DateLoaded", m_DateLoaded, xmlElement);
		m_Load.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		if (m_Firearm != null)
		{
			m_Firearm.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		}
		XMLDocument.CreateElement("PowderWeight", m_dPowderWeight, xmlElement);
		XMLDocument.CreateElement("NumRounds", m_nNumRounds, xmlElement);
		XMLDocument.CreateElement("CasesFired", m_nTimesFired, xmlElement);
		XMLDocument.CreateElement("COAL", m_dCOL, xmlElement);
		XMLDocument.CreateElement("CBTO", m_dCBTO, xmlElement);
		XMLDocument.CreateElement("HeadSpace", m_dHeadSpace, xmlElement);
		XMLDocument.CreateElement("NeckSize", m_dNeckSize, xmlElement);
		XMLDocument.CreateElement("NeckWall", m_dNeckWall, xmlElement);
		XMLDocument.CreateElement("CaseTrimLength", m_dCaseTrimLength, xmlElement);
		XMLDocument.CreateElement("BulletDiameter", m_dBulletDiameter, xmlElement);
		XMLDocument.CreateElement("FullLengthSized", m_fFullLengthSized, xmlElement);
		XMLDocument.CreateElement("NeckSized", m_fNeckSized, xmlElement);
		XMLDocument.CreateElement("ExpandedNeck", m_fExpandedNeck, xmlElement);
		XMLDocument.CreateElement("GasCheck", m_fGasCheck, xmlElement);
		XMLDocument.CreateElement("NeckTurned", m_fNeckTurned, xmlElement);
		XMLDocument.CreateElement("Annealed", m_fAnnealed, xmlElement);
		XMLDocument.CreateElement("ModifiedBullet", m_fModifiedBullet, xmlElement);
		XMLDocument.CreateElement("JumpSet", m_fJumpSet, xmlElement);
		XMLDocument.CreateElement("Jump", m_dJump, xmlElement);
		XMLDocument.CreateElement("CrimpType", (int)m_eCrimpType, xmlElement);
		XMLDocument.CreateElement("CrimpDie", CrimpDie, xmlElement);
		XMLDocument.CreateElement("CrimpDiameter", m_dCrimpDiameter, xmlElement);
		XMLDocument.CreateElement("BaseToShoulder", m_dBaseToShoulder, xmlElement);
		XMLDocument.CreateElement("OldPrimers", m_fOldPrimers, xmlElement);
		XMLDocument.CreateElement("OldPowder", m_fOldPowder, xmlElement);
		XMLDocument.CreateElement("CaseLube", CaseLube, xmlElement);
		XMLDocument.CreateElement("ExpanderType", ExpanderType, xmlElement);
		XMLDocument.CreateElement("ExpanderDiameter", m_dExpanderDiameter, xmlElement);
		XMLDocument.CreateElement("Archived", m_fArchive, xmlElement);
		XMLDocument.CreateElement("TrackInventory", m_fTrackInventory, xmlElement);
		XMLDocument.CreateElement("Checked", m_fChecked, xmlElement);
		m_BatchTestList.Export(XMLDocument, xmlElement);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "BatchID":
				XMLDocument.Import(xmlNode, out m_nBatchID);
				break;
			case "UserBatchID":
				XMLDocument.Import(xmlNode, out m_strUserID);
				break;
			case "Notes":
				XMLDocument.Import(xmlNode, out m_strNotes);
				break;
			case "DateLoaded":
				XMLDocument.Import(xmlNode, out m_DateLoaded);
				break;
			case "LoadIdentity":
				m_Load = cRWXMLDocument.GetLoadByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "FirearmIdentity":
				m_Firearm = cRWXMLDocument.GetFirearmByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "PowderWeight":
				XMLDocument.Import(xmlNode, out m_dPowderWeight);
				break;
			case "NumRounds":
				XMLDocument.Import(xmlNode, out m_nNumRounds);
				break;
			case "CasesFired":
				XMLDocument.Import(xmlNode, out m_nTimesFired);
				break;
			case "COAL":
				XMLDocument.Import(xmlNode, out m_dCOL);
				break;
			case "CBTO":
				XMLDocument.Import(xmlNode, out m_dCBTO);
				break;
			case "HeadSpace":
			case "Headspace":
				XMLDocument.Import(xmlNode, out m_dHeadSpace);
				break;
			case "NeckSize":
				XMLDocument.Import(xmlNode, out m_dNeckSize);
				break;
			case "NeckWall":
				XMLDocument.Import(xmlNode, out m_dNeckWall);
				break;
			case "CaseTrimLength":
				XMLDocument.Import(xmlNode, out m_dCaseTrimLength);
				break;
			case "BulletDiameter":
				XMLDocument.Import(xmlNode, out m_dBulletDiameter);
				break;
			case "FullLengthSized":
				XMLDocument.Import(xmlNode, out m_fFullLengthSized);
				break;
			case "NeckSized":
				XMLDocument.Import(xmlNode, out m_fNeckSized);
				break;
			case "ExpandedNeck":
				XMLDocument.Import(xmlNode, out m_fExpandedNeck);
				break;
			case "GasCheck":
				XMLDocument.Import(xmlNode, out m_fGasCheck);
				break;
			case "NeckTurned":
				XMLDocument.Import(xmlNode, out m_fNeckTurned);
				break;
			case "Annealed":
				XMLDocument.Import(xmlNode, out m_fAnnealed);
				break;
			case "ModifiedBullet":
				XMLDocument.Import(xmlNode, out m_fModifiedBullet);
				break;
			case "JumpSet":
				XMLDocument.Import(xmlNode, out m_fJumpSet);
				break;
			case "Jump":
				XMLDocument.Import(xmlNode, out m_dJump);
				break;
			case "CrimpType":
			{
				XMLDocument.Import(xmlNode, out int value);
				m_eCrimpType = (eCrimpType)value;
				break;
			}
			case "CrimpDie":
				XMLDocument.Import(xmlNode, out m_strCrimpDie);
				break;
			case "CrimpDiameter":
				XMLDocument.Import(xmlNode, out m_dCrimpDiameter);
				break;
			case "BaseToShoulder":
				XMLDocument.Import(xmlNode, out m_dBaseToShoulder);
				break;
			case "OldPrimers":
				XMLDocument.Import(xmlNode, out m_fOldPrimers);
				break;
			case "OldPowder":
				XMLDocument.Import(xmlNode, out m_fOldPowder);
				break;
			case "ExpanderType":
				XMLDocument.Import(xmlNode, out m_strExpanderType);
				break;
			case "ExpanderDiameter":
				XMLDocument.Import(xmlNode, out m_dExpanderDiameter);
				break;
			case "CaseLube":
				XMLDocument.Import(xmlNode, out m_strCaseLube);
				break;
			case "Archived":
				XMLDocument.Import(xmlNode, out m_fArchive);
				break;
			case "TrackInventory":
				XMLDocument.Import(xmlNode, out m_fTrackInventory);
				break;
			case "Checked":
				XMLDocument.Import(xmlNode, out m_fChecked);
				break;
			case "BatchTests":
			case "BatchTestList":
				m_BatchTestList.Import(XMLDocument, xmlNode, DataFiles);
				break;
			}
		}
		return true;
	}
}
