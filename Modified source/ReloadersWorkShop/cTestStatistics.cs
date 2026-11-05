using System;

namespace ReloadersWorkShop;

[Serializable]
public class cTestStatistics
{
	private int m_nNumShots;

	private double m_dAverageVelocity;

	private int m_nMinVelocity;

	private int m_nMaxVelocity;

	private double m_dVariance;

	private double m_dStdDev;

	public double AverageVelocity
	{
		get
		{
			return m_dAverageVelocity;
		}
		set
		{
			m_dAverageVelocity = value;
		}
	}

	public int MaxDeviation => m_nMaxVelocity - m_nMinVelocity;

	public int MaxVelocity
	{
		get
		{
			return m_nMaxVelocity;
		}
		set
		{
			m_nMaxVelocity = value;
		}
	}

	public int MinVelocity
	{
		get
		{
			return m_nMinVelocity;
		}
		set
		{
			m_nMinVelocity = value;
		}
	}

	public int NumShots
	{
		get
		{
			return m_nNumShots;
		}
		set
		{
			m_nNumShots = value;
		}
	}

	public double StdDev
	{
		get
		{
			return m_dStdDev;
		}
		set
		{
			m_dStdDev = value;
		}
	}

	public double Variance
	{
		get
		{
			return m_dVariance;
		}
		set
		{
			m_dVariance = value;
		}
	}

	public cTestStatistics()
	{
	}

	public cTestStatistics(cTestShotList TestShotList)
	{
		Reset();
		if (TestShotList == null)
		{
			return;
		}
		int num = 0;
		foreach (cTestShot TestShot in TestShotList)
		{
			if (TestShot.MuzzleVelocity > 0 && !TestShot.Misfire && !TestShot.Squib)
			{
				m_nNumShots++;
				num += TestShot.MuzzleVelocity;
				if (m_nMinVelocity == 0 || TestShot.MuzzleVelocity < m_nMinVelocity)
				{
					m_nMinVelocity = TestShot.MuzzleVelocity;
				}
				if (m_nMaxVelocity == 0 || TestShot.MuzzleVelocity > m_nMaxVelocity)
				{
					m_nMaxVelocity = TestShot.MuzzleVelocity;
				}
			}
		}
		if (m_nNumShots <= 0 || num <= 0)
		{
			return;
		}
		m_dAverageVelocity = (double)num / (double)m_nNumShots;
		foreach (cTestShot TestShot2 in TestShotList)
		{
			if (TestShot2.MuzzleVelocity > 0 && !TestShot2.Misfire && !TestShot2.Squib)
			{
				m_dVariance += ((double)TestShot2.MuzzleVelocity - m_dAverageVelocity) * ((double)TestShot2.MuzzleVelocity - m_dAverageVelocity);
			}
		}
		m_dVariance /= m_nNumShots - 1;
		m_dStdDev = Math.Sqrt(m_dVariance);
	}

	public cTestStatistics(cTestStatistics TestStatistics)
	{
		m_nNumShots = TestStatistics.m_nNumShots;
		m_dAverageVelocity = TestStatistics.m_dAverageVelocity;
		m_nMinVelocity = TestStatistics.m_nMinVelocity;
		m_nMaxVelocity = TestStatistics.m_nMaxVelocity;
		m_dVariance = TestStatistics.m_dVariance;
		m_dStdDev = TestStatistics.m_dStdDev;
	}

	public static int Comparer(cTestStatistics Test1, cTestStatistics Test2)
	{
		if (Test1 == null)
		{
			if (Test2 != null)
			{
				return -1;
			}
			return 0;
		}
		return Test1.CompareTo(Test2);
	}

	public int CompareTo(cTestStatistics TestStatistics)
	{
		if (TestStatistics == null)
		{
			return 1;
		}
		return 0;
	}

	public void Reset()
	{
		m_nNumShots = 0;
		m_dAverageVelocity = 0.0;
		m_nMinVelocity = 0;
		m_nMaxVelocity = 0;
		m_dVariance = 0.0;
		m_dStdDev = 0.0;
	}
}
