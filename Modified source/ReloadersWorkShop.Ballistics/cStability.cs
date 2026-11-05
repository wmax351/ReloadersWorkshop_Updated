using System;

namespace ReloadersWorkShop.Ballistics;

[Serializable]
public class cStability : cAtmospherics
{
	private double m_dBallisticCoefficient = 0.338;

	private double m_dBulletDiameter = 0.308;

	private double m_dBulletLength = 1.089;

	private double m_dBulletWeight = 150.0;

	private double m_dTwist = 10.0;

	private int m_nMuzzleVelocity = 2400;

	private double m_dAdjustedBC = 0.338;

	private bool m_fUseAltitude = true;

	private bool m_fUseDensityAltitude = true;

	private bool m_fUseStationPressure = true;

	public double AdjustedBC => m_dAdjustedBC;

	public double BallisticCoefficient
	{
		get
		{
			return m_dBallisticCoefficient;
		}
		set
		{
			m_dBallisticCoefficient = value;
		}
	}

	public cBullet Bullet
	{
		set
		{
			m_dBulletDiameter = value.Diameter;
			m_dBallisticCoefficient = value.BallisticCoefficient;
			m_dBulletWeight = value.Weight;
			m_dBulletLength = value.Length;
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

	public double BulletLength
	{
		get
		{
			return m_dBulletLength;
		}
		set
		{
			m_dBulletLength = value;
		}
	}

	public double BulletWeight
	{
		get
		{
			return m_dBulletWeight;
		}
		set
		{
			m_dBulletWeight = value;
		}
	}

	public virtual int MuzzleVelocity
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

	public double RecommendedTwist
	{
		get
		{
			double num = 30.0 * m_dBulletWeight;
			double num2 = m_dBulletLength / m_dBulletDiameter;
			double num3 = 2.0 * m_dBulletDiameter * num2 * (1.0 + Math.Pow(num2, 2.0));
			return Math.Sqrt(num / num3);
		}
	}

	public double StabilityFactor
	{
		get
		{
			double num = 30.0 * m_dBulletWeight;
			double x = m_dTwist / m_dBulletDiameter;
			double num2 = m_dBulletLength / m_dBulletDiameter;
			Math.Pow(x, 2.0);
			Math.Pow(m_dBulletDiameter, 3.0);
			Math.Pow(num2, 2.0);
			double num3 = Math.Pow((double)m_nMuzzleVelocity / 2800.0, 1.0 / 3.0);
			double num4 = ((double)Temperature + 460.0) / 519.0 * 29.92 / Pressure;
			double num5 = Math.Exp(3.158E-05 * (double)(m_fUseDensityAltitude ? DensityAltitude : Altitude));
			double num6 = (m_fUseAltitude ? num5 : num4);
			double num7 = num / (Math.Pow(x, 2.0) * Math.Pow(m_dBulletDiameter, 3.0) * num2 * (1.0 + Math.Pow(num2, 2.0))) * num3 * num6;
			m_dAdjustedBC = m_dBallisticCoefficient;
			if (num7 < 1.5)
			{
				m_dAdjustedBC *= num7 / 1.5;
			}
			return num7;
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

	public bool UseAltitude
	{
		get
		{
			return m_fUseAltitude;
		}
		set
		{
			m_fUseAltitude = value;
		}
	}

	public bool UseDensityAltitude
	{
		get
		{
			return m_fUseDensityAltitude;
		}
		set
		{
			m_fUseDensityAltitude = value;
		}
	}

	public bool UseStationPressure
	{
		get
		{
			return m_fUseStationPressure;
		}
		set
		{
			m_fUseStationPressure = value;
		}
	}

	public cStability()
	{
	}

	public cStability(cStability Stability)
		: base(Stability)
	{
		m_fUseDensityAltitude = Stability.m_fUseDensityAltitude;
		m_dBallisticCoefficient = Stability.m_dBallisticCoefficient;
		m_dBulletDiameter = Stability.m_dBulletDiameter;
		m_dBulletLength = Stability.m_dBulletLength;
		m_dBulletWeight = Stability.m_dBulletWeight;
		m_dTwist = Stability.m_dTwist;
		m_nMuzzleVelocity = Stability.m_nMuzzleVelocity;
		m_dAdjustedBC = Stability.m_dAdjustedBC;
		m_fUseAltitude = Stability.m_fUseAltitude;
		m_fUseStationPressure = Stability.m_fUseStationPressure;
	}
}
