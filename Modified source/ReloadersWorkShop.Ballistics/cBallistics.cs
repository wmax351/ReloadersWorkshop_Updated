using System;
using CommonLib.Conversions;

namespace ReloadersWorkShop.Ballistics;

[Serializable]
public class cBallistics : cStability, IComparable
{
	public enum eDragFunction
	{
		Basic,
		G1,
		G2,
		G5,
		G6,
		G7,
		G8
	}

	private const double cm_dGravity = -32.194;

	private const double cm_dStandardPressure = 29.53;

	private eDragFunction m_eDragFunction = eDragFunction.G1;

	private int m_nMuzzleHeight = 60;

	private double m_dZeroRange = 200.0;

	private double m_dSightHeight = 1.5;

	private double m_dScopeClick = 0.25;

	private cFirearm.eTurretType m_eTurretType;

	private double m_dRange = 200.0;

	private double m_dMinRange;

	private double m_dMaxRange = 500.0;

	private double m_dTargetRange = 300.0;

	private double m_dIncrement = 50.0;

	private double m_dSlope;

	private bool m_fActive;

	private double m_dDK;

	private double m_dElevation0;

	private double m_dRemainingVelocity;

	private double m_dTimeOfFlight;

	private double m_dWindDrift;

	private double m_dWindDriftMOA;

	private double m_dBulletPath;

	private double m_dBulletPathMOA;

	private string m_strScopeClicks = "";

	public bool Active
	{
		get
		{
			return m_fActive;
		}
		set
		{
			m_fActive = value;
			if (m_fActive)
			{
				Recalculate();
			}
		}
	}

	public override int Altitude
	{
		set
		{
			base.Altitude = value;
			if (m_fActive)
			{
				Recalculate();
			}
			else
			{
				CalculateZeroRange();
			}
		}
	}

	private double AltitudeCorrectionFactor
	{
		get
		{
			double num = (UseDensityAltitude ? DensityAltitude : Altitude);
			return 1.0 / (-4E-15 * Math.Pow(num, 3.0) + 4E-10 * Math.Pow(num, 2.0) - 3E-05 * num + 1.0);
		}
	}

	private double AtmosphericBCCorrection => BallisticCoefficient * (AltitudeCorrectionFactor * (1.0 + TemperatureCorrectionFactor - PressureCorrectionFactor) * HumidityCorrectionFactor);

	public double BulletPath => m_dBulletPath;

	public double BulletPathMOA => m_dBulletPathMOA;

	public eDragFunction DragFunction
	{
		get
		{
			return m_eDragFunction;
		}
		set
		{
			m_eDragFunction = value;
		}
	}

	public double Energy => BulletWeight * Math.Pow(m_dRemainingVelocity, 2.0) / 450282.0;

	public override double Humidity
	{
		set
		{
			base.Humidity = value;
			if (m_fActive)
			{
				Recalculate();
			}
			else
			{
				CalculateZeroRange();
			}
		}
	}

	private double HumidityCorrectionFactor
	{
		get
		{
			double num = 4E-06 * Math.Pow(Temperature, 3.0) - 0.0004 * Math.Pow(Temperature, 2.0) + 0.0234 * (double)Temperature - 0.2517;
			return 0.995 * (Pressure / (Pressure - 0.3783 * Humidity * num));
		}
	}

	public double Increment
	{
		get
		{
			return m_dIncrement;
		}
		set
		{
			m_dIncrement = value;
		}
	}

	public double MaxRange
	{
		get
		{
			return m_dMaxRange;
		}
		set
		{
			m_dMaxRange = value;
		}
	}

	public double MinRange
	{
		get
		{
			return m_dMinRange;
		}
		set
		{
			m_dMinRange = value;
		}
	}

	public int MuzzleHeight
	{
		get
		{
			return m_nMuzzleHeight;
		}
		set
		{
			m_nMuzzleHeight = value;
		}
	}

	public override int MuzzleVelocity
	{
		set
		{
			base.MuzzleVelocity = value;
			if (m_fActive)
			{
				Recalculate();
			}
			else
			{
				CalculateZeroRange();
			}
		}
	}

	public override double Pressure
	{
		set
		{
			base.Pressure = value;
			if (m_fActive)
			{
				Recalculate();
			}
			else
			{
				CalculateZeroRange();
			}
		}
	}

	private double PressureCorrectionFactor => ((UseStationPressure ? StationPressure : Pressure) - 29.53) / 29.53;

	public double Range
	{
		get
		{
			return m_dRange;
		}
		set
		{
			m_dRange = value;
			if (m_fActive)
			{
				Calculate();
			}
			else
			{
				CalculateZeroRange();
			}
		}
	}

	public double RemainingVelocity => m_dRemainingVelocity;

	public double ScopeClick
	{
		get
		{
			return m_dScopeClick;
		}
		set
		{
			m_dScopeClick = value;
		}
	}

	public string ScopeClicks => m_strScopeClicks;

	public double SightHeight
	{
		get
		{
			return m_dSightHeight;
		}
		set
		{
			m_dSightHeight = value;
			if (m_fActive)
			{
				Recalculate();
			}
			else
			{
				CalculateZeroRange();
			}
		}
	}

	public double Slope
	{
		get
		{
			return m_dSlope;
		}
		set
		{
			m_dSlope = value;
		}
	}

	public double SpeedOfSoundInFPS => cConversions.MSToFPS(SpeedOfSoundInMS);

	public double SpeedOfSoundInMS => 331.3 + 0.6 * (double)cConversions.FahrenheitToCelsius(Temperature);

	public double TargetRange
	{
		get
		{
			return m_dTargetRange;
		}
		set
		{
			m_dTargetRange = value;
		}
	}

	public override int Temperature
	{
		set
		{
			base.Temperature = value;
			if (m_fActive)
			{
				Recalculate();
			}
			else
			{
				CalculateZeroRange();
			}
		}
	}

	private double TemperatureCorrectionFactor
	{
		get
		{
			double num = (UseDensityAltitude ? DensityAltitude : Altitude);
			double num2 = -0.0036 * num + 59.0;
			return ((double)Temperature - num2) / (459.6 + num2);
		}
	}

	public double TimeOfFlight => m_dTimeOfFlight;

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

	public string TurretTypeString
	{
		get
		{
			string result = "MOA:";
			if (m_eTurretType == cFirearm.eTurretType.MilDot)
			{
				result = "Mils";
			}
			return result;
		}
	}

	public double WindDrift => m_dWindDrift;

	public double WindDriftMOA => m_dWindDriftMOA;

	public override int WindSpeed
	{
		set
		{
			base.WindSpeed = value;
			if (m_fActive)
			{
				Recalculate();
			}
		}
	}

	public double ZeroAngle => Math.Atan(m_dSightHeight / (m_dRange * 36.0));

	public double ZeroRange
	{
		get
		{
			return m_dZeroRange;
		}
		set
		{
			m_dZeroRange = value;
			if (m_fActive)
			{
				Recalculate();
			}
			else
			{
				CalculateZeroRange();
			}
		}
	}

	public cBallistics()
	{
	}

	public cBallistics(cBallistics Ballistics)
		: base(Ballistics)
	{
		m_eDragFunction = Ballistics.m_eDragFunction;
		m_nMuzzleHeight = Ballistics.m_nMuzzleHeight;
		m_dZeroRange = Ballistics.m_dZeroRange;
		m_dSightHeight = Ballistics.m_dSightHeight;
		m_dScopeClick = Ballistics.m_dScopeClick;
		m_eTurretType = Ballistics.m_eTurretType;
		m_dRange = Ballistics.m_dRange;
		m_dMinRange = Ballistics.m_dMinRange;
		m_dMaxRange = Ballistics.m_dMaxRange;
		m_dTargetRange = Ballistics.m_dTargetRange;
		m_dIncrement = Ballistics.m_dIncrement;
		m_dSlope = Ballistics.m_dSlope;
		m_fActive = Ballistics.m_fActive;
		m_dDK = Ballistics.m_dDK;
		m_dElevation0 = Ballistics.m_dElevation0;
		m_dRemainingVelocity = Ballistics.m_dRemainingVelocity;
		m_dTimeOfFlight = Ballistics.m_dTimeOfFlight;
		m_dWindDrift = Ballistics.m_dWindDrift;
		m_dWindDriftMOA = Ballistics.m_dWindDriftMOA;
		m_dBulletPath = Ballistics.m_dBulletPath;
		m_dBulletPathMOA = Ballistics.m_dBulletPathMOA;
		m_strScopeClicks = Ballistics.m_strScopeClicks;
	}

	private void Calculate()
	{
		if (BallisticCoefficient <= 0.0)
		{
			return;
		}
		double num = -32.194 * Math.Cos(cConversions.DegreesToRadians(m_dSlope + ZeroAngle));
		double num2 = -32.194 * Math.Sin(cConversions.DegreesToRadians(m_dSlope + ZeroAngle));
		double num3 = (double)MuzzleVelocity * Math.Cos(cConversions.DegreesToRadians(0.0));
		double num4 = (double)MuzzleVelocity * Math.Sin(cConversions.DegreesToRadians(0.0));
		double num5 = num3;
		double num6 = num4;
		double atmosphericBCCorrection = AtmosphericBCCorrection;
		m_dRemainingVelocity = Math.Pow(Math.Sqrt(MuzzleVelocity) - 0.00863 * m_dRange / ((atmosphericBCCorrection != 0.0) ? atmosphericBCCorrection : 1.0), 2.0);
		double num7 = ((m_dRange > 0.0) ? m_dTimeOfFlight : 0.0);
		m_dTimeOfFlight = 3.0 * m_dRange / ((double)MuzzleVelocity * (1.0 - 0.003 * m_dRange * m_dDK));
		double num8 = m_dTimeOfFlight - num7;
		double num9 = DragRetardation(m_dRemainingVelocity + HeadWind);
		double num10 = (0.0 - num3 / m_dRemainingVelocity) * num9;
		double num11 = (0.0 - num4 / m_dRemainingVelocity) * num9;
		num3 = num3 + num8 * num10 + num8 * num2;
		num4 = num4 + num8 * num11 + num8 * num;
		_ = num8 * (num3 + num5) / 2.0;
		_ = m_dSightHeight / 12.0 + num8 * (num4 + num6) / 2.0;
		double num12 = 193.0 * (1.0 - 0.37 * ((double)MuzzleVelocity - m_dRemainingVelocity) / (double)MuzzleVelocity) * Math.Pow(m_dTimeOfFlight, 2.0);
		Math.Pow(m_dTimeOfFlight, 2.0);
		_ = m_dSightHeight;
		double num13 = 100.0 * (num12 + m_dSightHeight) / m_dRange;
		m_dBulletPath = ((m_dRange > 0.0) ? ((m_dElevation0 - num13) * m_dRange / 100.0) : (0.0 - m_dSightHeight));
		m_dBulletPathMOA = ((m_dBulletPath != 0.0 && m_dRange > 0.0) ? (m_dBulletPath / (m_dRange / 100.0 * 1.047)) : 0.0);
		if (m_eTurretType == cFirearm.eTurretType.MilDot)
		{
			m_dBulletPathMOA /= 3.44;
		}
		m_dWindDrift = CrossWind * 17.6 * (m_dTimeOfFlight - 3.0 * m_dRange / (double)MuzzleVelocity);
		m_dWindDriftMOA = ((m_dWindDrift != 0.0 && m_dRange > 0.0) ? (m_dWindDrift / (m_dRange / 100.0 * 1.047)) : 0.0);
		if (m_eTurretType == cFirearm.eTurretType.MilDot)
		{
			m_dWindDriftMOA /= 3.44;
		}
		m_strScopeClicks = "";
		if (m_dRange > 0.0 && m_dScopeClick != 0.0)
		{
			if (m_dBulletPathMOA > 0.0)
			{
				m_strScopeClicks += $"D{m_dBulletPathMOA / m_dScopeClick:F0}";
			}
			else if (m_dBulletPathMOA < 0.0)
			{
				m_strScopeClicks += $"U{(0.0 - m_dBulletPathMOA) / m_dScopeClick:F0}";
			}
			if (m_dWindDriftMOA > 0.0)
			{
				m_strScopeClicks += $"  L{m_dWindDriftMOA / m_dScopeClick:F0}";
			}
			else if (m_dWindDriftMOA < 0.0)
			{
				m_strScopeClicks += $"  R{(0.0 - m_dWindDriftMOA) / m_dScopeClick:F0}";
			}
		}
		else
		{
			m_strScopeClicks += "---";
		}
		if (m_strScopeClicks.Length == 0)
		{
			m_strScopeClicks = "---";
		}
	}

	private void CalculateZeroRange()
	{
		double atmosphericBCCorrection = AtmosphericBCCorrection;
		m_dRemainingVelocity = Math.Pow(Math.Sqrt(MuzzleVelocity) - 0.00863 * m_dZeroRange / ((atmosphericBCCorrection != 0.0) ? atmosphericBCCorrection : 1.0), 2.0);
		m_dDK = 2.878 / (atmosphericBCCorrection * Math.Sqrt(MuzzleVelocity));
		m_dTimeOfFlight = 3.0 * m_dZeroRange / ((double)MuzzleVelocity * (1.0 - 0.003 * m_dZeroRange * m_dDK));
		double num = 193.0 * (1.0 - 0.37 * ((double)MuzzleVelocity - m_dRemainingVelocity) / (double)MuzzleVelocity) * Math.Pow(m_dTimeOfFlight, 2.0);
		m_dElevation0 = 100.0 * (num + m_dSightHeight) / m_dZeroRange;
	}

	public int CompareAtmospherics(cBallistics Ballistics)
	{
		int num = WindDirection.CompareTo(Ballistics.WindDirection);
		if (num == 0)
		{
			num = WindSpeed.CompareTo(Ballistics.WindSpeed);
		}
		return num;
	}

	public int CompareBasics(cBallistics Ballistics)
	{
		if (Ballistics == null)
		{
			return 1;
		}
		int num = BallisticCoefficient.CompareTo(Ballistics.BallisticCoefficient);
		if (num == 0)
		{
			num = BulletDiameter.CompareTo(Ballistics.BulletDiameter);
			if (num == 0)
			{
				num = BulletWeight.CompareTo(Ballistics.BulletWeight);
				if (num == 0)
				{
					num = BulletLength.CompareTo(Ballistics.BulletLength);
					if (num == 0)
					{
						num = MuzzleVelocity.CompareTo(Ballistics.MuzzleVelocity);
					}
				}
			}
		}
		return num;
	}

	public static int Comparer(object Data1, object Data2)
	{
		if (Data1 == null)
		{
			if (Data2 != null)
			{
				return -1;
			}
			return 0;
		}
		return ((cBallistics)Data1).CompareTo(Data2);
	}

	public int CompareTo(object BallisticsObject)
	{
		cBallistics cBallistics2 = (cBallistics)BallisticsObject;
		if (cBallistics2 == null)
		{
			return 1;
		}
		int num = CompareBasics(cBallistics2);
		if (num == 0)
		{
			num = CompareAtmospherics(cBallistics2);
		}
		return num;
	}

	private double DragRetardation(double dVelocity)
	{
		double num = -1.0;
		double num2 = -1.0;
		switch (m_eDragFunction)
		{
		case eDragFunction.G1:
			if (dVelocity > 4230.0)
			{
				num = 0.0001477404177730177;
				num2 = 1.9565;
			}
			else if (dVelocity > 3680.0)
			{
				num = 0.0001920339268755614;
				num2 = 1.925;
			}
			else if (dVelocity > 3450.0)
			{
				num = 0.0002894751026819746;
				num2 = 1.875;
			}
			else if (dVelocity > 3295.0)
			{
				num = 0.0004349905111115636;
				num2 = 1.825;
			}
			else if (dVelocity > 3130.0)
			{
				num = 0.0006520421871892662;
				num2 = 1.775;
			}
			else if (dVelocity > 2960.0)
			{
				num = 0.0009748073694078696;
				num2 = 1.725;
			}
			else if (dVelocity > 2830.0)
			{
				num = 0.001453721560187286;
				num2 = 1.675;
			}
			else if (dVelocity > 2680.0)
			{
				num = 0.002162887202930376;
				num2 = 1.625;
			}
			else if (dVelocity > 2460.0)
			{
				num = 0.003209559783129881;
				num2 = 1.575;
			}
			else if (dVelocity > 2225.0)
			{
				num = 0.003904368218691249;
				num2 = 1.55;
			}
			else if (dVelocity > 2015.0)
			{
				num = 0.003222942271262336;
				num2 = 1.575;
			}
			else if (dVelocity > 1890.0)
			{
				num = 0.002203329542297809;
				num2 = 1.625;
			}
			else if (dVelocity > 1810.0)
			{
				num = 0.001511001028891904;
				num2 = 1.675;
			}
			else if (dVelocity > 1730.0)
			{
				num = 0.0008609957592468259;
				num2 = 1.75;
			}
			else if (dVelocity > 1595.0)
			{
				num = 0.0004086146797305117;
				num2 = 1.85;
			}
			else if (dVelocity > 1520.0)
			{
				num = 0.0001954473210037398;
				num2 = 1.95;
			}
			else if (dVelocity > 1420.0)
			{
				num = 5.431896266462351E-05;
				num2 = 2.125;
			}
			else if (dVelocity > 1360.0)
			{
				num = 8.847742581674416E-06;
				num2 = 2.375;
			}
			else if (dVelocity > 1315.0)
			{
				num = 1.456922328720298E-06;
				num2 = 2.625;
			}
			else if (dVelocity > 1280.0)
			{
				num = 2.419485191895565E-07;
				num2 = 2.875;
			}
			else if (dVelocity > 1220.0)
			{
				num = 1.657956321067612E-08;
				num2 = 3.25;
			}
			else if (dVelocity > 1185.0)
			{
				num = 4.745469537157371E-10;
				num2 = 3.75;
			}
			else if (dVelocity > 1150.0)
			{
				num = 1.379746590025088E-11;
				num2 = 4.25;
			}
			else if (dVelocity > 1100.0)
			{
				num = 4.070157961147882E-13;
				num2 = 4.75;
			}
			else if (dVelocity > 1060.0)
			{
				num = 2.938236954847331E-14;
				num2 = 5.125;
			}
			else if (dVelocity > 1025.0)
			{
				num = 1.228597370774746E-14;
				num2 = 5.25;
			}
			else if (dVelocity > 980.0)
			{
				num = 2.916938264100495E-14;
				num2 = 5.125;
			}
			else if (dVelocity > 945.0)
			{
				num = 3.855099424807451E-13;
				num2 = 4.75;
			}
			else if (dVelocity > 905.0)
			{
				num = 1.185097045689854E-11;
				num2 = 4.25;
			}
			else if (dVelocity > 860.0)
			{
				num = 3.566129470974951E-10;
				num2 = 3.75;
			}
			else if (dVelocity > 810.0)
			{
				num = 1.045513263966272E-08;
				num2 = 3.25;
			}
			else if (dVelocity > 780.0)
			{
				num = 1.291159200846216E-07;
				num2 = 2.875;
			}
			else if (dVelocity > 750.0)
			{
				num = 6.824429329105383E-07;
				num2 = 2.625;
			}
			else if (dVelocity > 700.0)
			{
				num = 3.569169672385163E-06;
				num2 = 2.375;
			}
			else if (dVelocity > 640.0)
			{
				num = 1.839015095899579E-05;
				num2 = 2.125;
			}
			else if (dVelocity > 600.0)
			{
				num = 5.71117468873424E-05;
				num2 = 1.95;
			}
			else if (dVelocity > 550.0)
			{
				num = 9.226557091973427E-05;
				num2 = 1.875;
			}
			else if (dVelocity > 250.0)
			{
				num = 9.337991957131389E-05;
				num2 = 1.875;
			}
			else if (dVelocity > 100.0)
			{
				num = 7.225247327590413E-05;
				num2 = 1.925;
			}
			else if (dVelocity > 65.0)
			{
				num = 5.792684957074546E-05;
				num2 = 1.975;
			}
			else if (dVelocity > 0.0)
			{
				num = 5.206214107320588E-05;
				num2 = 2.0;
			}
			break;
		case eDragFunction.G2:
			if (dVelocity > 1674.0)
			{
				num = 0.0079470052136733;
				num2 = 1.36999902851493;
			}
			else if (dVelocity > 1172.0)
			{
				num = 0.00100419763721974;
				num2 = 1.65392237010294;
			}
			else if (dVelocity > 1060.0)
			{
				num = 7.15571228255369E-23;
				num2 = 7.91913562392361;
			}
			else if (dVelocity > 949.0)
			{
				num = 1.39589807205091E-10;
				num2 = 3.81439537623717;
			}
			else if (dVelocity > 670.0)
			{
				num = 0.000234364342818625;
				num2 = 1.71869536324748;
			}
			else if (dVelocity > 335.0)
			{
				num = 0.000177962438921838;
				num2 = 1.76877550388679;
			}
			else if (dVelocity > 0.0)
			{
				num = 5.18033561289704E-05;
				num2 = 1.98160270524632;
			}
			break;
		case eDragFunction.G5:
			if (dVelocity > 1730.0)
			{
				num = 0.00724854775171929;
				num2 = 1.41538574492812;
			}
			else if (dVelocity > 1228.0)
			{
				num = 3.50563361516117E-05;
				num2 = 2.13077307854948;
			}
			else if (dVelocity > 1116.0)
			{
				num = 1.84029481181151E-13;
				num2 = 4.81927320350395;
			}
			else if (dVelocity > 1004.0)
			{
				num = 1.34713064017409E-22;
				num2 = 7.8100555281422;
			}
			else if (dVelocity > 837.0)
			{
				num = 1.03965974081168E-07;
				num2 = 2.84204791809926;
			}
			else if (dVelocity > 335.0)
			{
				num = 0.000109301593869823;
				num2 = 1.81096361579504;
			}
			else if (dVelocity > 0.0)
			{
				num = 3.51963178524273E-05;
				num2 = 2.00477856801111;
			}
			break;
		case eDragFunction.G6:
			if (dVelocity > 3236.0)
			{
				num = 0.0455384883480781;
				num2 = 1.15997674041274;
			}
			else if (dVelocity > 2065.0)
			{
				num = 0.0716726184965377;
				num2 = 1.10704436538885;
			}
			else if (dVelocity > 1311.0)
			{
				num = 0.00166676386084348;
				num2 = 1.60085100195952;
			}
			else if (dVelocity > 1144.0)
			{
				num = 1.01482730119215E-07;
				num2 = 2.9569674731838;
			}
			else if (dVelocity > 1004.0)
			{
				num = 4.31542773103552E-18;
				num2 = 6.34106317069757;
			}
			else if (dVelocity > 670.0)
			{
				num = 2.04835650496866E-05;
				num2 = 2.11688446325998;
			}
			else if (dVelocity > 0.0)
			{
				num = 7.50912466084823E-05;
				num2 = 1.92031057847052;
			}
			break;
		case eDragFunction.G7:
			if (dVelocity > 4200.0)
			{
				num = 1.29081656775919E-09;
				num2 = 3.24121295355962;
			}
			else if (dVelocity > 3000.0)
			{
				num = 0.0171422231434847;
				num2 = 1.27907168025204;
			}
			else if (dVelocity > 1470.0)
			{
				num = 0.00233355948302505;
				num2 = 1.52693913274526;
			}
			else if (dVelocity > 1260.0)
			{
				num = 0.000797592111627665;
				num2 = 1.67688974440324;
			}
			else if (dVelocity > 1110.0)
			{
				num = 5.71086414289273E-12;
				num2 = 4.3212826264889;
			}
			else if (dVelocity > 960.0)
			{
				num = 3.02865108244904E-17;
				num2 = 5.99074203776707;
			}
			else if (dVelocity > 670.0)
			{
				num = 7.52285155782535E-06;
				num2 = 2.1738019851075;
			}
			else if (dVelocity > 540.0)
			{
				num = 1.31766281225189E-05;
				num2 = 2.08774690257991;
			}
			else if (dVelocity > 0.0)
			{
				num = 1.34504843776525E-05;
				num2 = 2.08702306738884;
			}
			break;
		case eDragFunction.G8:
			if (dVelocity > 3571.0)
			{
				num = 0.0112263766252305;
				num2 = 1.33207346655961;
			}
			else if (dVelocity > 1841.0)
			{
				num = 0.0167252613732636;
				num2 = 1.28662041261785;
			}
			else if (dVelocity > 1120.0)
			{
				num = 0.00220172456619625;
				num2 = 1.55636358091189;
			}
			else if (dVelocity > 1088.0)
			{
				num = 2.0538037167098E-16;
				num2 = 5.80410776994789;
			}
			else if (dVelocity > 976.0)
			{
				num = 5.92182174254121E-12;
				num2 = 4.29275576134191;
			}
			else if (dVelocity > 0.0)
			{
				num = 4.3917343795117E-05;
				num2 = 1.99978116283334;
			}
			break;
		}
		if (num != -1.0 && num2 != -1.0 && dVelocity > 0.0 && dVelocity < 10000.0)
		{
			return num * Math.Pow(dVelocity, num2) / BallisticCoefficient;
		}
		return -1.0;
	}

	public void Recalculate()
	{
		CalculateZeroRange();
		Calculate();
	}
}
