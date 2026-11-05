using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using ReloadersWorkShop.Ballistics;

namespace ReloadersWorkShop;

[Serializable]
public class cBatchTest
{
	private cBatch m_Batch;

	private int m_nAltitude;

	private double m_dPressure = 29.92;

	private int m_nTemperature = 59;

	private double m_dHumidity = 0.78;

	private int m_nWindSpeed;

	private int m_nWindDirection;

	private DateTime m_TestDate = DateTime.Today;

	private cFirearm m_Firearm;

	private string m_strLocation = "";

	private bool m_fSuppressed;

	private int m_nNumRounds;

	private double m_dBestGroup;

	private double m_dBestGroupRange;

	private string m_strNotes = "";

	[OptionalField]
	private int m_nManualMeanVelocity;

	[OptionalField]
	private double m_dManualStdDev;

	[OptionalField]
	private int m_nManualExtremeSpread;

	private cTestShotList m_TestShotList = new cTestShotList();

	public int Altitude
	{
		get
		{
			return m_nAltitude;
		}
		set
		{
			m_nAltitude = value;
		}
	}

	public double BarometricPressure
	{
		get
		{
			return m_dPressure;
		}
		set
		{
			m_dPressure = value;
		}
	}

	public cBatch Batch
	{
		get
		{
			return m_Batch;
		}
		set
		{
			m_Batch = value;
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

	public double CrossWind => new cAtmospherics
	{
		WindSpeed = m_nWindSpeed,
		WindDirection = m_nWindDirection
	}.CrossWind;

	public string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("," + m_TestDate.ToShortDateString(), ","), m_Firearm?.ToString()), ","), m_fSuppressed.ToString()), ","), m_strLocation), ","), m_nAltitude.ToString()), ","), m_dPressure.ToString()), ","), m_nTemperature.ToString()), ","), m_dHumidity.ToString()), ","), m_nWindSpeed.ToString()), ","), m_nWindDirection.ToString()), ","), m_nNumRounds.ToString()), ","), m_dBestGroup.ToString()), ","), m_dBestGroupRange.ToString()), ","), m_strNotes);

	public static string CSVLineHeader => ",Test Date,Firearm,Suppressed,Location,Altitude,Pressure,Temperature,Humidity,Wind Speed,Wind Direction,Number of Rounds,Best Group,Best Group Range,Notes";

	public int DensityAltitude => new cAtmospherics
	{
		Temperature = m_nTemperature,
		Altitude = m_nAltitude,
		Pressure = m_dPressure,
		Humidity = m_dHumidity
	}.DensityAltitude;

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

	public double HeadWind => new cAtmospherics
	{
		WindSpeed = m_nWindSpeed,
		WindDirection = m_nWindDirection
	}.HeadWind;

	public double Humidity
	{
		get
		{
			return m_dHumidity;
		}
		set
		{
			m_dHumidity = value;
			if (m_dHumidity < 0.0)
			{
				m_dHumidity = 0.0;
			}
			if (m_dHumidity > 1.0)
			{
				m_dHumidity = 1.0;
			}
		}
	}

	public string Location
	{
		get
		{
			return m_strLocation;
		}
		set
		{
			m_strLocation = value;
		}
	}

	public int ManualMeanVelocity
	{
		get
		{
			return m_nManualMeanVelocity;
		}
		set
		{
			m_nManualMeanVelocity = value;
		}
	}

	public double ManualStdDev
	{
		get
		{
			return m_dManualStdDev;
		}
		set
		{
			m_dManualStdDev = value;
		}
	}

	public int ManualExtremeSpread
	{
		get
		{
			return m_nManualExtremeSpread;
		}
		set
		{
			m_nManualExtremeSpread = value;
		}
	}

	public bool HasShotVelocities => new cTestStatistics(m_TestShotList).NumShots > 0;

	public int MuzzleVelocity
	{
		get
		{
			int num = 0;
			int num2 = 0;
			foreach (cTestShot testShot in m_TestShotList)
			{
				if (!testShot.Squib && !testShot.Misfire && testShot.MuzzleVelocity != 0)
				{
					num += testShot.MuzzleVelocity;
					num2++;
				}
			}
			if (num2 > 0)
			{
				return num / num2;
			}
			return m_nManualMeanVelocity;
		}
	}

	public double StdDev
	{
		get
		{
			cTestStatistics cTestStatistics2 = new cTestStatistics(m_TestShotList);
			if (cTestStatistics2.NumShots > 1)
			{
				return cTestStatistics2.StdDev;
			}
			return m_dManualStdDev;
		}
	}

	public int ExtremeSpread
	{
		get
		{
			cTestStatistics cTestStatistics2 = new cTestStatistics(m_TestShotList);
			if (cTestStatistics2.NumShots > 1)
			{
				return cTestStatistics2.MaxDeviation;
			}
			return m_nManualExtremeSpread;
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

	public double StationPressure => new cAtmospherics
	{
		Temperature = m_nTemperature,
		Altitude = m_nAltitude,
		Pressure = m_dPressure,
		Humidity = m_dHumidity
	}.StationPressure;

	public bool Suppressed
	{
		get
		{
			return m_fSuppressed;
		}
		set
		{
			m_fSuppressed = value;
		}
	}

	public int Temperature
	{
		get
		{
			return m_nTemperature;
		}
		set
		{
			m_nTemperature = value;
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

	public int WindDirection
	{
		get
		{
			return m_nWindDirection;
		}
		set
		{
			m_nWindDirection = value;
		}
	}

	public int WindSpeed
	{
		get
		{
			return m_nWindSpeed;
		}
		set
		{
			m_nWindSpeed = value;
		}
	}

	public static string ExportName => "BatchTest";

	public cBatchTest()
	{
	}

	public cBatchTest(cBatchTest BatchTest)
	{
		Copy(BatchTest);
	}

	public static int Comparer(cBatchTest BatchTest1, cBatchTest BatchTest2)
	{
		if (BatchTest1 == null)
		{
			if (BatchTest2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (BatchTest2 == null)
		{
			return 1;
		}
		return BatchTest1.CompareTo(BatchTest2);
	}

	public int CompareTo(cBatchTest BatchTest)
	{
		if (BatchTest == null)
		{
			return 1;
		}
		int num = m_Batch.CompareTo(BatchTest.m_Batch);
		if (num == 0)
		{
			num = m_Firearm.CompareTo(BatchTest.m_Firearm);
			if (num == 0)
			{
				num = m_nNumRounds.CompareTo(BatchTest.m_nNumRounds);
			}
		}
		return num;
	}

	public void Copy(cBatchTest BatchTest)
	{
		m_Batch = BatchTest.m_Batch;
		m_TestDate = BatchTest.m_TestDate;
		m_strLocation = BatchTest.m_strLocation;
		m_Firearm = BatchTest.m_Firearm;
		m_nNumRounds = BatchTest.m_nNumRounds;
		m_dBestGroup = BatchTest.m_dBestGroup;
		m_dBestGroupRange = BatchTest.m_dBestGroupRange;
		m_strNotes = BatchTest.m_strNotes;
		m_nManualMeanVelocity = BatchTest.m_nManualMeanVelocity;
		m_dManualStdDev = BatchTest.m_dManualStdDev;
		m_nManualExtremeSpread = BatchTest.m_nManualExtremeSpread;
		m_TestShotList =  new cTestShotList(BatchTest.TestShotList);
		m_nAltitude = BatchTest.m_nAltitude;
		m_nTemperature = BatchTest.m_nTemperature;
		m_dPressure = BatchTest.m_dPressure;
		m_dHumidity = BatchTest.m_dHumidity;
		m_nWindDirection = BatchTest.m_nWindDirection;
		m_nWindSpeed = BatchTest.m_nWindSpeed;
		m_fSuppressed = BatchTest.m_fSuppressed;
	}

	public bool Synch(cBatch Batch)
	{
		if (m_Batch != null && m_Batch.CompareTo(Batch) == 0)
		{
			m_Batch = Batch;
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return $"Load: {m_Batch.ToString()}, Firearm: {m_Firearm.ToString()}, {m_nNumRounds} Rounds Tested";
	}

	public bool Validate()
	{
		return true;
	}

	public void Export(StreamWriter Writer)
	{
		string text = ",";
		Writer.WriteLine(ExportName);
		Writer.WriteLine();
		Writer.WriteLine(CSVLineHeader);
		Writer.WriteLine();
		text = Batch.BatchTest.CSVLine;
		Writer.WriteLine(text);
		if (m_TestShotList.Count > 0)
		{
			Writer.WriteLine();
			m_TestShotList.Export(Writer);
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
		XMLDocument.CreateElement("Suppressed", m_fSuppressed, xmlElement);
		XMLDocument.CreateElement("Location", m_strLocation, xmlElement);
		XMLDocument.CreateElement("Altitude", m_nAltitude, xmlElement);
		XMLDocument.CreateElement("Pressure", m_dPressure, xmlElement);
		XMLDocument.CreateElement("Temperature", m_nTemperature, xmlElement);
		XMLDocument.CreateElement("Humidity", m_dHumidity, xmlElement);
		XMLDocument.CreateElement("WindSpeed", m_nWindSpeed, xmlElement);
		XMLDocument.CreateElement("WindDirection", m_nWindDirection, xmlElement);
		XMLDocument.CreateElement("NumRounds", m_nNumRounds, xmlElement);
		XMLDocument.CreateElement("BestGroup", m_dBestGroup, xmlElement);
		XMLDocument.CreateElement("BestGroupRange", m_dBestGroupRange, xmlElement);
		XMLDocument.CreateElement("Notes", m_strNotes, xmlElement);
		XMLDocument.CreateElement("ManualMeanVelocity", m_nManualMeanVelocity, xmlElement);
		XMLDocument.CreateElement("ManualStdDev", m_dManualStdDev, xmlElement);
		XMLDocument.CreateElement("ManualExtremeSpread", m_nManualExtremeSpread, xmlElement);
		m_TestShotList.Export(XMLDocument, xmlElement);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		int result = 0;
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "BatchID":
				int.TryParse(xmlNode.FirstChild.Value, out result);
				m_Batch = DataFiles.GetBatchByID(result);
				break;
			case "TestDate":
				DateTime.TryParse(xmlNode.FirstChild.Value, out m_TestDate);
				break;
			case "FirearmIdentity":
				m_Firearm = cRWXMLDocument.GetFirearmByIdentity(XMLDocument, XMLThisNode, DataFiles);
				break;
			case "Suppressed":
				m_fSuppressed = xmlNode.FirstChild.Value == "Yes";
				break;
			case "Location":
				m_strLocation = xmlNode.FirstChild.Value;
				break;
			case "Altitude":
				int.TryParse(xmlNode.FirstChild.Value, out m_nAltitude);
				break;
			case "Pressure":
				double.TryParse(xmlNode.FirstChild.Value, out m_dPressure);
				break;
			case "Temperature":
				int.TryParse(xmlNode.FirstChild.Value, out m_nTemperature);
				break;
			case "Humidity":
				double.TryParse(xmlNode.FirstChild.Value, out m_dHumidity);
				break;
			case "WindSpeed":
				int.TryParse(xmlNode.FirstChild.Value, out m_nWindSpeed);
				break;
			case "WindDirection":
				int.TryParse(xmlNode.FirstChild.Value, out m_nWindDirection);
				break;
			case "NumRounds":
				int.TryParse(xmlNode.FirstChild.Value, out m_nNumRounds);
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
			case "ManualMeanVelocity":
				int.TryParse(xmlNode.FirstChild.Value, out m_nManualMeanVelocity);
				break;
			case "ManualStdDev":
				double.TryParse(xmlNode.FirstChild.Value, out m_dManualStdDev);
				break;
			case "ManualExtremeSpread":
				int.TryParse(xmlNode.FirstChild.Value, out m_nManualExtremeSpread);
				break;
			case "TestShots":
			case "TestShotList":
				m_TestShotList.Import(XMLDocument, xmlNode, DataFiles);
				break;
			}
		}
		if (m_TestShotList.Count > 0)
		{
			m_nNumRounds = m_TestShotList.Count;
		}
		return true;
	}
}
