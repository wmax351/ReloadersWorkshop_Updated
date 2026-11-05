using System;

namespace ReloadersWorkShop;

[Serializable]
public class cMagnifier : cGear
{
	private string m_strMagnification = "";

	private double m_dEyeRelief;

	private double m_dFoV;

	public double FoV
	{
		get
		{
			return m_dFoV;
		}
		set
		{
			m_dFoV = value;
		}
	}

	public string Magnification
	{
		get
		{
			return m_strMagnification;
		}
		set
		{
			m_strMagnification = value;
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

	public cMagnifier()
		: base(eGearTypes.Magnifier)
	{
	}

	public cMagnifier(cMagnifier Magnifier)
		: base(Magnifier)
	{
		Copy(Magnifier);
	}

	public override void Copy(cGear Gear)
	{
		if (Gear.GearType == eGearTypes.Magnifier)
		{
			base.Copy(Gear);
			cMagnifier cMagnifier2 = (cMagnifier)Gear;
			m_strMagnification = cMagnifier2.m_strMagnification;
			m_dFoV = cMagnifier2.m_dFoV;
			m_dEyeRelief = cMagnifier2.m_dEyeRelief;
		}
	}

	public override string ToString()
	{
		string text = $"{Manufacturer.Name} {PartNumber} {m_strMagnification}x Magnifier";
		if (!string.IsNullOrEmpty(SerialNumber))
		{
			text += $" {SerialNumber}";
		}
		return text;
	}
}
