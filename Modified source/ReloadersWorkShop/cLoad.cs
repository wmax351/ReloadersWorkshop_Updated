using System;
using System.Xml;

namespace ReloadersWorkShop;

[Serializable]
public class cLoad : IComparable
{
	private cFirearm.eFireArmType m_eFirearmType;

	private cCaliber m_Caliber;

	private cBullet m_Bullet;

	private cPowder m_Powder;

	private cCase m_Case;

	private cPrimer m_Primer;

	private cChargeList m_ChargeList = new cChargeList();

	private bool m_fChecked;

	[System.Runtime.Serialization.OptionalField]
	private bool m_fArchived;

	[System.Runtime.Serialization.OptionalField]
	private string m_strNotes = "";

	private bool m_fIdentity;

	public string CSVLine => string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("" + cFirearm.FirearmTypeString(FirearmType), ","), m_Caliber?.ToString()), ","), m_Bullet.ToString()), ","), m_Powder.ToString()), ","), m_Case.ToString()), ","), m_Primer.ToString()), ",");

	public static string CSVLineHeader => "Firearm Type,Caliber,Bullet,Powder,Case,Primer";

	public static string ExportName => "Load";

	public cBullet Bullet
	{
		get
		{
			return m_Bullet;
		}
		set
		{
			m_Bullet = value;
		}
	}

	public cCaliber Caliber
	{
		get
		{
			return m_Caliber;
		}
		set
		{
			m_Caliber = value;
		}
	}

	public cCase Case
	{
		get
		{
			return m_Case;
		}
		set
		{
			m_Case = value;
		}
	}

	public cChargeList ChargeList
	{
		get
		{
			return m_ChargeList;
		}
		set
		{
			m_ChargeList = value;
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

	public bool Archived
	{
		get
		{
			return m_fArchived;
		}
		set
		{
			m_fArchived = value;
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

	public cFirearm.eFireArmType FirearmType
	{
		get
		{
			return m_eFirearmType;
		}
		set
		{
			m_eFirearmType = value;
		}
	}

	public bool Identity => m_fIdentity;

	public cPowder Powder
	{
		get
		{
			return m_Powder;
		}
		set
		{
			m_Powder = value;
		}
	}

	public cPrimer Primer
	{
		get
		{
			return m_Primer;
		}
		set
		{
			m_Primer = value;
		}
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement, bool fIdentityOnly = false)
	{
		string text = ExportName;
		if (fIdentityOnly)
		{
			text += "Identity";
		}
		XmlElement xmlElement = XMLDocument.CreateElement(text, XMLParentElement);
		XMLDocument.CreateElement("FirearmType", m_eFirearmType, xmlElement);
		cCaliber.CurrentFirearmType = m_eFirearmType;
		m_Caliber.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		m_Bullet.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		m_Powder.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		m_Primer.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		m_Case.Export(XMLDocument, xmlElement, fIdentityOnly: true);
		if (!fIdentityOnly && m_ChargeList.Count > 0)
		{
			m_ChargeList.Export(XMLDocument, xmlElement);
		}
		if (!fIdentityOnly)
		{
			XMLDocument.CreateElement("Archived", m_fArchived, xmlElement);
			XMLDocument.CreateElement("Notes", m_strNotes, xmlElement);
		}
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, cDataFiles DataFiles)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "BulletIdentity":
				m_Bullet = cRWXMLDocument.GetBulletByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "PowderIdentity":
				m_Powder = cRWXMLDocument.GetPowderByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "CaliberIdentity":
				m_Caliber = cRWXMLDocument.GetCaliberByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "FirearmType":
				XMLDocument.Import(xmlNode, out m_eFirearmType);
				break;
			case "PrimerIdentity":
				m_Primer = cRWXMLDocument.GetPrimerByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "CaseIdentity":
				m_Case = cRWXMLDocument.GetCaseByIdentity(XMLDocument, xmlNode, DataFiles);
				break;
			case "Charges":
			case "ChargeList":
				m_ChargeList.Import(XMLDocument, xmlNode, DataFiles);
				break;
			case "Archived":
				XMLDocument.Import(xmlNode, out m_fArchived);
				break;
			case "Notes":
				XMLDocument.Import(xmlNode, out m_strNotes);
				break;
			}
		}
		return Validate();
	}

	public cLoad(bool fIdentity = false)
	{
		m_fIdentity = fIdentity;
	}

	public cLoad(cLoad Load)
	{
		m_eFirearmType = Load.m_eFirearmType;
		m_Caliber = Load.m_Caliber;
		m_Bullet = Load.m_Bullet;
		m_Powder = Load.m_Powder;
		m_Case = Load.m_Case;
		m_Primer = Load.m_Primer;
		m_fChecked = Load.m_fChecked;
		m_fArchived = Load.m_fArchived;
		m_strNotes = Load.m_strNotes;
		m_fIdentity = Load.m_fIdentity;
		m_ChargeList = new cChargeList(Load.m_ChargeList);
	}

	public void AddCharge(cCharge NewCharge)
	{
		cCharge cCharge2 = m_ChargeList.AddCharge(NewCharge);
		if (cCharge2.CompareTo(NewCharge) == 0)
		{
			return;
		}
		foreach (cChargeTest test in NewCharge.TestList)
		{
			cCharge2.AddTest(test);
		}
	}

	public static int Comparer(cLoad Load1, cLoad Load2)
	{
		if (Load1 == null)
		{
			if (Load2 != null)
			{
				return -1;
			}
			return 0;
		}
		if (Load2 == null)
		{
			return 1;
		}
		return Load1.CompareTo(Load2);
	}

	public int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		cLoad cLoad2 = (cLoad)obj;
		int num = m_eFirearmType.CompareTo(cLoad2.m_eFirearmType);
		if (num == 0)
		{
			num = ((m_Caliber != null) ? m_Caliber.CompareTo(cLoad2.m_Caliber) : (-1));
			if (num == 0)
			{
				num = ((m_Bullet != null) ? m_Bullet.CompareTo(cLoad2.m_Bullet) : (-1));
				if (num == 0)
				{
					num = ((m_Powder != null) ? m_Powder.CompareTo(cLoad2.m_Powder) : (-1));
					if (num == 0)
					{
						num = ((m_Case != null) ? m_Case.CompareTo(cLoad2.m_Case) : (-1));
						if (num == 0)
						{
							num = ((m_Primer != null) ? m_Primer.CompareTo(cLoad2.m_Primer) : (-1));
						}
					}
				}
			}
		}
		return num;
	}

	public bool ResolveIdentities(cDataFiles DataFiles)
	{
		bool flag = false;
		if (m_Caliber.Identity)
		{
			foreach (cCaliber caliber in DataFiles.CaliberList)
			{
				if (!caliber.Identity && caliber.CompareTo(m_Caliber) == 0)
				{
					m_Caliber = caliber;
					flag = true;
					break;
				}
			}
		}
		if (m_Bullet.Identity)
		{
			foreach (cBullet bullet in DataFiles.BulletList)
			{
				if (!bullet.Identity && m_Bullet.CompareTo(bullet) == 0)
				{
					m_Bullet = bullet;
					flag = true;
					break;
				}
			}
		}
		if (m_Case.Identity)
		{
			foreach (cCase @case in DataFiles.CaseList)
			{
				if (!@case.Identity && m_Case.CompareTo(@case) == 0)
				{
					m_Case = @case;
					flag = true;
					break;
				}
			}
		}
		if (m_Powder.Identity)
		{
			foreach (cPowder powder in DataFiles.PowderList)
			{
				if (!powder.Identity && m_Powder.CompareTo(powder) == 0)
				{
					m_Powder = powder;
					flag = true;
					break;
				}
			}
		}
		if (m_Primer.Identity)
		{
			foreach (cPrimer primer in DataFiles.PrimerList)
			{
				if (!primer.Identity && m_Primer.CompareTo(primer) == 0)
				{
					m_Primer = primer;
					flag = true;
					break;
				}
			}
		}
		return m_ChargeList.ResolveIdentities(DataFiles) || flag;
	}

	public bool Synch(cBullet Bullet)
	{
		if (m_Bullet != null && m_Bullet.CompareTo(Bullet) == 0)
		{
			m_Bullet = Bullet;
			return true;
		}
		return false;
	}

	public bool Synch(cCaliber Caliber)
	{
		if (m_Caliber != null && m_Caliber.CompareTo(Caliber) == 0)
		{
			m_Caliber = Caliber;
			return true;
		}
		return false;
	}

	public bool Synch(cCase Case)
	{
		if (m_Case != null && m_Case.CompareTo(Case) == 0)
		{
			m_Case = Case;
			return true;
		}
		return false;
	}

	public bool Synch(cFirearm Firearm)
	{
		bool result = false;
		foreach (cCharge charge in m_ChargeList)
		{
			result = charge.Synch(Firearm);
		}
		return result;
	}

	public bool Synch(cPowder Powder)
	{
		if (m_Powder != null && m_Powder.CompareTo(Powder) == 0)
		{
			m_Powder = Powder;
			return true;
		}
		return false;
	}

	public bool Synch(cPrimer Primer)
	{
		if (m_Primer != null && m_Primer.CompareTo(Primer) == 0)
		{
			m_Primer = Primer;
			return true;
		}
		return false;
	}

	public string ToShortString()
	{
		return string.Concat(string.Concat(m_Bullet.ToShortString() + " Bullet, ", m_Powder.ToString()), " Powder");
	}

	public override string ToString()
	{
		return string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(m_Bullet.ToShortString() + " Bullet, ", m_Powder.ToString()), " Powder, "), Case.ToShortString()), " Case, "), Primer.ToShortString()), " Primer");
	}

	public bool Validate(bool fIdentityOK = false)
	{
		if (m_Caliber == null || m_Bullet == null || m_Powder == null || m_Case == null || m_Primer == null)
		{
			return false;
		}
		if (!m_Caliber.Validate(fIdentityOK))
		{
			return false;
		}
		if (!m_Bullet.Validate(fIdentityOK))
		{
			return false;
		}
		if (!m_Case.Validate(fIdentityOK))
		{
			return false;
		}
		if (!m_Powder.Validate(fIdentityOK))
		{
			return false;
		}
		if (!m_Primer.Validate(fIdentityOK))
		{
			return false;
		}
		if (Identity & fIdentityOK)
		{
			return true;
		}
		if (Identity)
		{
			return false;
		}
		if (m_ChargeList.Count <= 0)
		{
			return false;
		}
		return true;
	}
}
