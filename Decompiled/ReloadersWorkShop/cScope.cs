using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cScope : cGear
{
	public enum eTurretTubeSizes
	{
		Small,
		Large
	}

	public enum eTubeMeasurements
	{
		Inch,
		Millimeter
	}

	private string m_strPower = "";

	private string m_strObjective = "";

	private eTurretTubeSizes m_eTubeSize;

	private cFirearm.eTurretType m_eTurretType;

	private double m_dTurretClick;

	private string m_strBattery = "";

	private double m_dEyeRelief;

	private int m_nTubeSize;

	private eTubeMeasurements m_eTubeMeasurement;

	public string Battery
	{
		get
		{
			return m_strBattery;
		}
		set
		{
			m_strBattery = value;
		}
	}

	public double EyeRelief
	{
		get
		{
			return m_dEyeRelief;
		}
		set
		{
			m_dEyeRelief = value;
		}
	}

	public string Objective
	{
		get
		{
			return m_strObjective;
		}
		set
		{
			m_strObjective = value;
		}
	}

	public string Power
	{
		get
		{
			return m_strPower;
		}
		set
		{
			m_strPower = value;
		}
	}

	public int TubeSize
	{
		get
		{
			return m_nTubeSize;
		}
		set
		{
			m_nTubeSize = value;
		}
	}

	public eTubeMeasurements TubeMeasurement
	{
		get
		{
			return m_eTubeMeasurement;
		}
		set
		{
			m_eTubeMeasurement = value;
		}
	}

	public double TurretClick
	{
		get
		{
			return m_dTurretClick;
		}
		set
		{
			m_dTurretClick = value;
		}
	}

	public cFirearm.eTurretType TurretType
	{
		get
		{
			return m_eTurretType;
		}
		set
		{
			m_eTurretType = value;
		}
	}

	public override string CSVLineHeaderExtension => ",Power,Objective,Tube Size,Turret Click,Turret Type";

	public override string CSVLineExtension => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("," + Power, ","), Objective), ","), TubeMeasurementString(TubeMeasurement)), ","), TurretClick.ToString()), ","), cFirearm.TurretTypeString(TurretType));

	public static string ExportName => "Scope";

	public cScope()
		: base(eGearTypes.Scope)
	{
		FixTubeSize();
	}

	public cScope(cScope Scope)
		: base(Scope)
	{
		Copy(Scope);
	}

	public override void Copy(cGear Gear)
	{
		if (Gear.GearType == eGearTypes.Scope)
		{
			base.Copy(Gear);
			cScope cScope2 = (cScope)Gear;
			m_strPower = cScope2.m_strPower;
			m_strObjective = cScope2.m_strObjective;
			m_nTubeSize = cScope2.m_nTubeSize;
			m_eTubeMeasurement = cScope2.m_eTubeMeasurement;
			m_eTurretType = cScope2.m_eTurretType;
			m_dTurretClick = cScope2.m_dTurretClick;
			m_strBattery = cScope2.m_strBattery;
			m_dEyeRelief = cScope2.m_dEyeRelief;
			FixTubeSize();
		}
	}

	public void FixTubeSize()
	{
		if (m_nTubeSize == 0)
		{
			if (m_eTubeSize == eTurretTubeSizes.Small)
			{
				m_nTubeSize = 1;
				m_eTubeMeasurement = eTubeMeasurements.Inch;
			}
			else
			{
				m_nTubeSize = 30;
				m_eTubeMeasurement = eTubeMeasurements.Millimeter;
			}
		}
	}

	public override string ToString()
	{
		string text = $"{Manufacturer.Name} {PartNumber} {m_strPower}x{m_strObjective}mm Scope";
		if (!string.IsNullOrEmpty(SerialNumber))
		{
			text += $" {SerialNumber}";
		}
		return text;
	}

	public static eTubeMeasurements TubeMeasurementFromString(string strMeasurement)
	{
		switch (strMeasurement)
		{
		case "in":
		case "Inch":
			return eTubeMeasurements.Inch;
		case "mm":
		case "Millimeter":
			return eTubeMeasurements.Millimeter;
		default:
			return eTubeMeasurements.Inch;
		}
	}

	public static string TubeMeasurementString(eTubeMeasurements eTubeMeasurement)
	{
		return eTubeMeasurement switch
		{
			eTubeMeasurements.Inch => "in", 
			eTubeMeasurements.Millimeter => "mm", 
			_ => "", 
		};
	}

	public override void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIdentityOnly = false)
	{
		string exportName = ExportName;
		if (fIdentityOnly)
		{
			exportName += "Identity";
		}
		XmlElement xmlElement = XMLDocument.CreateElement(ExportName, XMLParentElement);
		base.Export(XMLDocument, xmlElement, fIdentityOnly);
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("Power", m_strPower, xmlElement);
			XMLDocument.CreateElement("Objective", m_strObjective, xmlElement);
			XMLDocument.CreateElement("TubeSize", m_nTubeSize.ToString(), xmlElement);
			XMLDocument.CreateElement("TubeMeasurement", m_eTubeMeasurement, xmlElement);
			XMLDocument.CreateElement("TurretClick", m_dTurretClick, xmlElement);
			XMLDocument.CreateElement("TurretType", m_eTurretType, xmlElement);
		}
	}

	public override bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		base.Import(XMLDocument, XMLThisNode, DataFiles);
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "Power":
				XMLDocument.Import(xmlNode, out m_strPower);
				break;
			case "Objective":
				XMLDocument.Import(xmlNode, out m_strObjective);
				break;
			case "TubeSize":
				XMLDocument.Import(xmlNode, out m_nTubeSize);
				break;
			case "TubeMeasurement":
				XMLDocument.Import(xmlNode, out m_eTubeMeasurement);
				break;
			case "TurretClick":
				XMLDocument.Import(xmlNode, out m_dTurretClick);
				break;
			case "TurretType":
				XMLDocument.Import(xmlNode, out m_eTurretType);
				break;
			}
		}
		return Validate();
	}
}
