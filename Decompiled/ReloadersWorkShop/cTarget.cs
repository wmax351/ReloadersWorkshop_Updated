using System;
using System.Collections.Generic;
using System.Drawing;
using CommonLib.Conversions;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

[Serializable]
public class cTarget : IDisposable
{
	private const int cm_nMinImageWidth = 640;

	private const int cm_nMinImageHeight = 480;

	private const double cm_dMinCalibrationLength = 3.0;

	private const int cm_nMinCalibrationPixels = 300;

	private static Color sm_DefaultAimPointColor = Color.FromName("LightGreen");

	private static Color sm_DefaultOffsetColor = Color.FromName("Red");

	private static Color sm_DefaultShotColor = Color.FromName("White");

	private static Color sm_DefaultShotForecolor = Color.FromName("Black");

	private static Color sm_DefaultReticleColor = Color.FromName("Black");

	private static Color sm_DefaultScaleForecolor = Color.FromName("Black");

	private static Color sm_DefaultScaleBackcolor = Color.FromName("Yellow");

	private static Color sm_DefaultExtremesColor = Color.FromName("White");

	private static Color sm_DefaultGroupBoxColor = Color.FromName("LightGray");

	private static Color sm_DefaultZoomBadColor = Color.FromName("Red");

	private static Color sm_DefaultZoomOKColor = Color.FromName("White");

	private bool m_fDisposed;

	private int m_nBatchID;

	private double m_dRange = 100.0;

	private double m_dBulletDiameter;

	private cCaliber m_Caliber;

	private int m_nRotation;

	private double m_dCalibrationLength;

	private Point m_CalibrationStart = new Point(0, 0);

	private Point m_CalibrationEnd = new Point(0, 0);

	private double m_dGroupSize;

	private Bitmap m_TargetImage;

	private Point m_AimPoint = new Point(0, 0);

	private List<Point> m_ShotList = new List<Point>();

	private DateTime m_Date = DateTime.Today;

	private string m_strShooter = "";

	private string m_strLocation = "";

	private cFirearm m_Firearm;

	private string m_strEvent = "";

	private string m_strNotes = "";

	public Color m_AimPointColor = sm_DefaultAimPointColor;

	public Color m_OffsetColor = sm_DefaultOffsetColor;

	public Color m_ShotColor = sm_DefaultShotColor;

	public Color m_ShotForecolor = sm_DefaultShotForecolor;

	public Color m_ReticleColor = sm_DefaultReticleColor;

	public Color m_ScaleForecolor = sm_DefaultScaleForecolor;

	public Color m_ScaleBackcolor = sm_DefaultScaleBackcolor;

	public Color m_ExtremesColor = sm_DefaultExtremesColor;

	public Color m_GroupBoxColor = sm_DefaultGroupBoxColor;

	public Color m_ZoomBadColor = sm_DefaultZoomBadColor;

	public Color m_ZoomOKColor = sm_DefaultZoomOKColor;

	public Point AimPoint
	{
		get
		{
			return m_AimPoint;
		}
		set
		{
			m_AimPoint = value;
		}
	}

	public Color AimPointColor
	{
		get
		{
			return m_AimPointColor;
		}
		set
		{
			m_AimPointColor = value;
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

	public int BulletPixels
	{
		get
		{
			int result = 0;
			if (Calibrated && PixelsPerInch > 0 && m_dBulletDiameter > 0.0)
			{
				result = (int)((double)PixelsPerInch * m_dBulletDiameter);
			}
			return result;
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
			if (m_Caliber != null)
			{
				m_dBulletDiameter = m_Caliber.MinBulletDiameter;
			}
			else
			{
				m_dBulletDiameter = 0.0;
			}
		}
	}

	public bool Calibrated
	{
		get
		{
			if (CalibrationPixels >= 300)
			{
				return CalibrationLength >= 3.0;
			}
			return false;
		}
	}

	public int CalibrationDPC
	{
		get
		{
			int result = 0;
			if (m_dCalibrationLength != 0.0 && CalibrationPixels != 0)
			{
				result = (int)((double)CalibrationPixels / cConversions.InchesToCentimeters(m_dCalibrationLength));
			}
			return result;
		}
	}

	public int CalibrationDPI
	{
		get
		{
			int result = 0;
			if (m_dCalibrationLength != 0.0 && CalibrationPixels != 0)
			{
				result = (int)((double)CalibrationPixels / m_dCalibrationLength);
			}
			return result;
		}
	}

	public Point CalibrationEnd
	{
		get
		{
			return m_CalibrationEnd;
		}
		set
		{
			m_CalibrationEnd = value;
		}
	}

	public double CalibrationLength
	{
		get
		{
			return m_dCalibrationLength;
		}
		set
		{
			m_dCalibrationLength = value;
		}
	}

	public int CalibrationPixels
	{
		get
		{
			Size size = new Size(Math.Abs(m_CalibrationStart.X - m_CalibrationEnd.X), Math.Abs(m_CalibrationStart.Y - m_CalibrationEnd.Y));
			return (int)Math.Sqrt(Math.Pow(size.Width, 2.0) + Math.Pow(size.Height, 2.0));
		}
	}

	public Point CalibrationStart
	{
		get
		{
			return m_CalibrationStart;
		}
		set
		{
			m_CalibrationStart = value;
		}
	}

	public DateTime Date
	{
		get
		{
			return m_Date;
		}
		set
		{
			m_Date = value;
		}
	}

	public static Color DefaultAimPointColor => sm_DefaultAimPointColor;

	public static Color DefaultScaleBackcolor => sm_DefaultScaleBackcolor;

	public static Color DefaultScaleForecolor => sm_DefaultScaleForecolor;

	public static Color DefaultExtremesColor => sm_DefaultExtremesColor;

	public static Color DefaultGroupBoxColor => sm_DefaultGroupBoxColor;

	public static Color DefaultOffsetColor => sm_DefaultOffsetColor;

	public static Color DefaultReticleColor => sm_DefaultReticleColor;

	public static Color DefaultShotColor => sm_DefaultShotColor;

	public static Color DefaultShotForecolor => sm_DefaultShotForecolor;

	public static Color DefaultZoomBadColor => sm_DefaultZoomBadColor;

	public static Color DefaultZoomOKColor => sm_DefaultZoomOKColor;

	public string Event
	{
		get
		{
			return m_strEvent;
		}
		set
		{
			m_strEvent = value;
		}
	}

	public Color ExtremesColor
	{
		get
		{
			return m_ExtremesColor;
		}
		set
		{
			m_ExtremesColor = value;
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

	public Rectangle GroupBox
	{
		get
		{
			Point point = new Point(1080, 768);
			Point point2 = default;
			Rectangle result = default;
			if (Calibrated)
			{
				foreach (Point shot in m_ShotList)
				{
					if (shot.X < point.X)
					{
						point.X = shot.X;
					}
					if (shot.X > point2.X)
					{
						point2.X = shot.X;
					}
					if (shot.Y < point.Y)
					{
						point.Y = shot.Y;
					}
					if (shot.Y > point2.Y)
					{
						point2.Y = shot.Y;
					}
				}
				result.X = point.X;
				result.Y = point.Y;
				result.Width = point2.X - result.X;
				result.Height = point2.Y - result.Y;
			}
			return result;
		}
	}

	public Color GroupBoxColor
	{
		get
		{
			return m_GroupBoxColor;
		}
		set
		{
			m_GroupBoxColor = value;
		}
	}

	public double GroupMils => cConversions.MOAToMils(GroupMOA);

	public double GroupMOA
	{
		get
		{
			double result = 0.0;
			if (m_dRange > 0.0)
			{
				result = GroupSize / (m_dRange / 100.0 * 1.047);
			}
			return result;
		}
	}

	public double GroupSize
	{
		get
		{
			m_dGroupSize = 0.0;
			int num = 0;
			if (Calibrated)
			{
				foreach (Point shot in m_ShotList)
				{
					for (int i = 0; i < m_ShotList.Count; i++)
					{
						if (i != num)
						{
							Point point = m_ShotList[i];
							double num2 = Math.Sqrt(Math.Pow(Math.Abs(shot.X - point.X), 2.0) + Math.Pow(Math.Abs(shot.Y - point.Y), 2.0));
							if (num2 > m_dGroupSize)
							{
								m_dGroupSize = num2;
							}
						}
					}
					num++;
				}
				m_dGroupSize /= PixelsPerInch;
			}
			return m_dGroupSize;
		}
	}

	public Bitmap Image
	{
		get
		{
			return m_TargetImage;
		}
		set
		{
			m_TargetImage = value;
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

	public PointF MeanOffset
	{
		get
		{
			PointF result = new PointF(0f, 0f);
			if (m_AimPoint.X != 0 && AimPoint.Y != 0 && m_ShotList.Count != 0 && PixelsPerInch != 0)
			{
				foreach (Point shot in m_ShotList)
				{
					result.X += shot.X - m_AimPoint.X;
					result.Y += m_AimPoint.Y - shot.Y;
				}
				result.X /= m_ShotList.Count;
				result.Y /= m_ShotList.Count;
				result.X /= PixelsPerInch;
				result.Y /= PixelsPerInch;
			}
			return result;
		}
	}

	public double MinCalibrationLength => 3.0;

	public int MinCalibrationPixels => 300;

	public int MinImageHeight => 480;

	public int MinImageWidth => 640;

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

	public int NumShots => m_ShotList.Count;

	public Color OffsetColor
	{
		get
		{
			return m_OffsetColor;
		}
		set
		{
			m_OffsetColor = value;
		}
	}

	public int PixelsPerCentimeter
	{
		get
		{
			double num = cConversions.InchesToCentimeters(m_dCalibrationLength);
			if (m_dCalibrationLength == 0.0)
			{
				return 0;
			}
			return (int)((double)CalibrationPixels / num);
		}
	}

	public int PixelsPerInch
	{
		get
		{
			if (m_dCalibrationLength == 0.0)
			{
				return 0;
			}
			return (int)((double)CalibrationPixels / m_dCalibrationLength);
		}
	}

	public double Range
	{
		get
		{
			return m_dRange;
		}
		set
		{
			m_dRange = value;
		}
	}

	public Color ReticleColor
	{
		get
		{
			return m_ReticleColor;
		}
		set
		{
			m_ReticleColor = value;
		}
	}

	public int Rotation
	{
		get
		{
			return m_nRotation;
		}
		set
		{
			for (m_nRotation = value; m_nRotation > 3; m_nRotation -= 4)
			{
			}
			while (m_nRotation < 0)
			{
				m_nRotation += 4;
			}
		}
	}

	public Color ScaleBackcolor
	{
		get
		{
			return m_ScaleBackcolor;
		}
		set
		{
			m_ScaleBackcolor = value;
		}
	}

	public Color ScaleForecolor
	{
		get
		{
			return m_ScaleForecolor;
		}
		set
		{
			m_ScaleForecolor = value;
		}
	}

	public string Shooter
	{
		get
		{
			return m_strShooter;
		}
		set
		{
			m_strShooter = value;
		}
	}

	public Color ShotColor
	{
		get
		{
			return m_ShotColor;
		}
		set
		{
			m_ShotColor = value;
		}
	}

	public Color ShotForecolor
	{
		get
		{
			return m_ShotForecolor;
		}
		set
		{
			m_ShotForecolor = value;
		}
	}

	public List<Point> ShotList => m_ShotList;

	public string SuggestedFileName
	{
		get
		{
			string text = $"{m_Date.Year:D4}{m_Date.Month:D2}{m_Date.Day:D2}";
			if (!string.IsNullOrEmpty(m_strShooter))
			{
				text += " - ";
				text += m_strShooter;
			}
			if (!string.IsNullOrEmpty(m_strEvent))
			{
				text += " - ";
				text += m_strEvent;
			}
			if (m_Firearm != null)
			{
				text = (string.IsNullOrEmpty(m_strEvent) ? (text + " - ") : (text + " with "));
				text += m_Firearm.ToString();
			}
			else if (m_Caliber != null)
			{
				text += " - ";
				text += m_Caliber.ToString();
			}
			if (!string.IsNullOrEmpty(m_strLocation))
			{
				text += " at ";
				text += m_strLocation;
			}
			return text + ".rwt";
		}
	}

	public Color ZoomBadColor
	{
		get
		{
			return m_ZoomBadColor;
		}
		set
		{
			m_ZoomBadColor = value;
		}
	}

	public Color ZoomOKColor
	{
		get
		{
			return m_ZoomOKColor;
		}
		set
		{
			m_ZoomOKColor = value;
		}
	}

	public cTarget()
	{
	}

	public cTarget(cDataFiles DataFiles)
	{
		m_AimPointColor = DataFiles.Preferences.TargetAimPointColor;
		m_OffsetColor = DataFiles.Preferences.TargetOffsetColor;
		m_ShotColor = DataFiles.Preferences.TargetShotColor;
		m_ShotForecolor = DataFiles.Preferences.TargetShotForecolor;
		m_ReticleColor = DataFiles.Preferences.TargetReticleColor;
		m_ScaleForecolor = DataFiles.Preferences.TargetScaleForecolor;
		m_ScaleBackcolor = DataFiles.Preferences.TargetScaleBackcolor;
		m_ExtremesColor = DataFiles.Preferences.TargetExtremesColor;
		m_GroupBoxColor = DataFiles.Preferences.TargetGroupBoxColor;
	}

	public cTarget(cTarget Target)
	{
		m_nBatchID = Target.m_nBatchID;
		m_dRange = Target.m_dRange;
		m_nRotation = Target.m_nRotation;
		m_dBulletDiameter = Target.m_dBulletDiameter;
		m_Caliber = Target.m_Caliber;
		m_dCalibrationLength = Target.m_dCalibrationLength;
		m_CalibrationStart = new Point(Target.m_CalibrationStart.X, Target.m_CalibrationStart.Y);
		m_CalibrationEnd = new Point(Target.m_CalibrationEnd.X, Target.m_CalibrationEnd.Y);
		m_dGroupSize = Target.m_dGroupSize;
		if (Target.m_TargetImage != null)
		{
			m_TargetImage = new Bitmap(Target.m_TargetImage);
		}
		m_AimPoint = new Point(Target.m_AimPoint.X, Target.m_AimPoint.Y);
		m_ShotList = new List<Point>(Target.m_ShotList);
		m_Date = Target.m_Date;
		m_strShooter = Target.m_strShooter;
		m_strLocation = Target.m_strLocation;
		m_strEvent = Target.m_strEvent;
		m_strNotes = Target.m_strNotes;
		m_Firearm = Target.Firearm;
		m_AimPointColor = Target.m_AimPointColor;
		m_OffsetColor = Target.m_OffsetColor;
		m_ShotColor = Target.m_ShotColor;
		m_ShotForecolor = Target.m_ShotForecolor;
		m_ReticleColor = Target.m_ReticleColor;
		m_ScaleForecolor = Target.m_ScaleForecolor;
		m_ScaleBackcolor = Target.m_ScaleBackcolor;
		m_ExtremesColor = Target.m_ExtremesColor;
		m_GroupBoxColor = Target.m_GroupBoxColor;
	}

	public bool AddShot(Point Shot)
	{
		m_ShotList.Add(Shot);
		return true;
	}

	public void Dispose()
	{
		Dispose(fDisposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool fDisposing)
	{
		if (!m_fDisposed && fDisposing && m_TargetImage != null)
		{
			m_TargetImage.Dispose();
		}
		m_fDisposed = true;
	}

	public string GroupBoxString()
	{
		string text = "{0:F";
		text += $"{cPreferences.StaticPreferences.GroupDecimals:G0}";
		text += "} {1}";
		Rectangle groupBox = GroupBox;
		double num = 0.0;
		double num2 = 0.0;
		if (cPreferences.StaticPreferences.MetricGroups)
		{
			if ((double)PixelsPerCentimeter > 0.0)
			{
				num = (double)groupBox.Width / (double)PixelsPerCentimeter;
				num2 = (double)groupBox.Height / (double)PixelsPerCentimeter;
			}
		}
		else if ((double)PixelsPerInch > 0.0)
		{
			num = (double)groupBox.Width / (double)PixelsPerInch;
			num2 = (double)groupBox.Height / (double)PixelsPerInch;
		}
		return string.Concat(string.Format(text, num, cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)) + " x ", string.Format(text, num2, cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)));
	}

	public void GroupExtremes(out Point Extremes1, out Point Extremes2)
	{
		Extremes1 = Point.Empty;
		Extremes2 = Point.Empty;
		double num = 0.0;
		int num2 = 0;
		if (!Calibrated)
		{
			return;
		}
		foreach (Point shot in m_ShotList)
		{
			for (int i = 0; i < m_ShotList.Count; i++)
			{
				if (i != num2)
				{
					Point point = m_ShotList[i];
					double num3 = Math.Sqrt(Math.Pow(Math.Abs(shot.X - point.X), 2.0) + Math.Pow(Math.Abs(shot.Y - point.Y), 2.0));
					if (num3 > num)
					{
						Extremes1 = shot;
						Extremes2 = point;
						num = num3;
					}
				}
			}
			num2++;
		}
	}

	public string MeanOffsetString()
	{
		string text = "{0:F";
		text += $"{cPreferences.StaticPreferences.GroupDecimals:G0}";
		text += "} {1}";
		string text2 = string.Format(text, Math.Abs(cDataFiles.StandardToMetric(MeanOffset.X, cDataFiles.eDataType.GroupSize)), cDataFiles.MetricString(cDataFiles.eDataType.GroupSize));
		if (Math.Round(MeanOffset.X, cPreferences.StaticPreferences.DimensionDecimals) == 0.0)
		{
			text2 += " Horiz.";
		}
		else
		{
			text2 = ((!(MeanOffset.X < 0f)) ? (text2 + " Right") : (text2 + " Left"));
		}
		text2 += " x ";
		text2 += string.Format(text, Math.Abs(cDataFiles.StandardToMetric(MeanOffset.Y, cDataFiles.eDataType.GroupSize)), cDataFiles.MetricString(cDataFiles.eDataType.GroupSize));
		if (Math.Round(MeanOffset.Y, cPreferences.StaticPreferences.DimensionDecimals) == 0.0)
		{
			return text2 + " Vert.";
		}
		if (MeanOffset.Y > 0f)
		{
			return text2 + " High";
		}
		return text2 + " Low";
	}

	public double OffsetLength(Point Shot)
	{
		return Math.Sqrt(Math.Pow(Math.Abs(m_AimPoint.X - Shot.X), 2.0) + Math.Pow(Math.Abs(m_AimPoint.Y - Shot.Y), 2.0)) / (double)PixelsPerInch;
	}

	public double OffsetMils(Point Shot)
	{
		return cConversions.MOAToMils(OffsetMOA(Shot));
	}

	public double OffsetMOA(Point Shot)
	{
		double result = 0.0;
		if (m_dRange > 0.0)
		{
			result = OffsetLength(Shot) / (m_dRange / 100.0 * 1.047);
		}
		return result;
	}

	public string OffsetString(Point Shot)
	{
		string text = "";
		double num = OffsetX(Shot);
		double num2 = OffsetY(Shot);
		string text2 = "{0:F";
		text2 += $"{cPreferences.StaticPreferences.GroupDecimals:G0}";
		text2 += "}";
		text = string.Format(text2, Math.Abs(cDataFiles.StandardToMetric(num, cDataFiles.eDataType.GroupSize)));
		text += " ";
		text += cDataFiles.MetricString(cDataFiles.eDataType.GroupSize);
		if (num == 0.0)
		{
			text += "Horiz.";
		}
		else
		{
			text = ((!(num > 0.0)) ? (text + "Left") : (text + "Right"));
		}
		text += " x ";
		text += string.Format(text2, Math.Abs(cDataFiles.StandardToMetric(num2, cDataFiles.eDataType.GroupSize)));
		text += " ";
		text += cDataFiles.MetricString(cDataFiles.eDataType.GroupSize);
		if (num2 == 0.0)
		{
			return text + "Vert.";
		}
		if (num2 < 0.0)
		{
			return text + "High";
		}
		return text + "Low";
	}

	public double OffsetX(Point Shot)
	{
		return (double)(Shot.X - m_AimPoint.X) / (double)PixelsPerInch;
	}

	public double OffsetY(Point Shot)
	{
		return (double)(Shot.Y - m_AimPoint.Y) / (double)PixelsPerInch;
	}

	public void SetDefaultColors()
	{
		m_AimPointColor = sm_DefaultAimPointColor;
		m_OffsetColor = sm_DefaultOffsetColor;
		m_ShotColor = sm_DefaultShotColor;
		m_ShotForecolor = sm_DefaultShotForecolor;
		m_ReticleColor = sm_DefaultReticleColor;
		m_ScaleForecolor = sm_DefaultScaleForecolor;
		m_ScaleBackcolor = sm_DefaultScaleBackcolor;
		m_ExtremesColor = sm_DefaultExtremesColor;
		m_GroupBoxColor = sm_DefaultGroupBoxColor;
	}

	public void SetPreferencesColors(cDataFiles Datafiles)
	{
		m_AimPointColor = Datafiles.Preferences.TargetAimPointColor;
		m_OffsetColor = Datafiles.Preferences.TargetOffsetColor;
		m_ShotColor = Datafiles.Preferences.TargetShotColor;
		m_ShotForecolor = Datafiles.Preferences.TargetShotForecolor;
		m_ReticleColor = Datafiles.Preferences.TargetReticleColor;
		m_ScaleForecolor = Datafiles.Preferences.TargetScaleForecolor;
		m_ScaleBackcolor = Datafiles.Preferences.TargetScaleBackcolor;
		m_ExtremesColor = Datafiles.Preferences.TargetExtremesColor;
		m_GroupBoxColor = Datafiles.Preferences.TargetGroupBoxColor;
	}

	public void Synch(cDataFiles Datafiles)
	{
		foreach (cFirearm firearm in Datafiles.FirearmList)
		{
			if (Synch(firearm))
			{
				break;
			}
		}
		foreach (cCaliber caliber in Datafiles.CaliberList)
		{
			if (Synch(caliber))
			{
				break;
			}
		}
	}

	public bool Synch(cFirearm Firearm)
	{
		if (Firearm != null && Firearm.CompareTo(m_Firearm) == 0)
		{
			m_Firearm = Firearm;
			return true;
		}
		return false;
	}

	public bool Synch(cCaliber Caliber)
	{
		if (Caliber != null && Caliber.CompareTo(m_Caliber) == 0)
		{
			m_Caliber = Caliber;
			return true;
		}
		return false;
	}
}
