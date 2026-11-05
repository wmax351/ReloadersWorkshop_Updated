using System;

namespace ReloadersWorkShop;

[Serializable]
public class cLight : cGear
{
	private int m_nLumens;

	private string m_strBattery = "";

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

	public int Lumens
	{
		get
		{
			return m_nLumens;
		}
		set
		{
			m_nLumens = value;
		}
	}

	public cLight()
		: base(eGearTypes.Light)
	{
	}

	public cLight(cLight Light)
		: base(Light)
	{
		Copy(Light);
	}

	public override void Copy(cGear Gear)
	{
		if (Gear.GearType == eGearTypes.Light)
		{
			base.Copy(Gear);
			cLight cLight2 = (cLight)Gear;
			m_nLumens = cLight2.m_nLumens;
			m_strBattery = cLight2.m_strBattery;
		}
	}

	public override string ToString()
	{
		return string.Format("{0} {1} - [2} Lumen Light", Manufacturer.Name, PartNumber, m_nLumens);
	}
}
