using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using ReloadersWorkShop.Ballistics;

namespace ReloadersWorkShop;

public class cBallisticsPreviewDialog : PrintPreviewDialog
{
	private bool m_fInitialized;

	private cDataFiles m_DataFiles;

	private ListView m_DropTable;

	private cBallistics m_Ballistics;

	private Image m_DropChartBitmap;

	private Image m_WindDriftChartBitmap;

	private cPrintColumn[] m_BallisticsColumns = new cPrintColumn[9]
	{
		new cPrintColumn("Range"),
		new cPrintColumn("Drop"),
		new cPrintColumn("Drop"),
		new cPrintColumn("Wind Drift"),
		new cPrintColumn("Wind Drift"),
		new cPrintColumn("Velocity"),
		new cPrintColumn("Energy (ft. lbs)"),
		new cPrintColumn("Time (sec)"),
		new cPrintColumn("Turret Clicks")
	};

	public cBallisticsPreviewDialog(cDataFiles DataFiles, ListView DropTable, cBallistics Ballistics, Image DropChartBitmap, Image WindDriftChartBitmap)
	{
		m_DataFiles = DataFiles;
		m_DropTable = DropTable;
		m_Ballistics = Ballistics;
		m_DropChartBitmap = DropChartBitmap;
		m_WindDriftChartBitmap = WindDriftChartBitmap;
		if (m_DataFiles.Preferences.BallisticsPreviewMaximized)
		{
			WindowState = FormWindowState.Maximized;
		}
		else
		{
			Location = m_DataFiles.Preferences.BallisticsPreviewLocation;
			ClientSize = m_DataFiles.Preferences.BallisticsPreviewSize;
		}
		Text = $"{Application.ProductName} Ballistics Table - Print Preview";
		PrintDocument printDocument = new PrintDocument();
		printDocument.PrintPage += OnPrintPage;
		Document = printDocument;
		UseAntiAlias = true;
		for (int i = 0; i < DropTable.Columns.Count - 2; i++)
		{
			m_BallisticsColumns[i].Name = DropTable.Columns[i].Text;
		}
		m_fInitialized = true;
	}

	protected override void OnMove(EventArgs e)
	{
		base.OnMove(e);
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.BallisticsPreviewLocation = Location;
		}
	}

	private void OnPrintPage(object sender, PrintPageEventArgs e)
	{
		Font font = new Font("Trebuchet MS", 12f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 8f, FontStyle.Bold);
		Font font3 = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		SizeF sizeF = default;
		cPrintColumn[] ballisticsColumns = m_BallisticsColumns;
		foreach (cPrintColumn cPrintColumn2 in ballisticsColumns)
		{
			sizeF = e.Graphics.MeasureString(cPrintColumn2.Name, font2);
			if (sizeF.Width > cPrintColumn2.Width)
			{
				cPrintColumn2.Width = sizeF.Width;
			}
		}
		ListViewItem listViewItem = m_DropTable.Items[0];
		for (int j = 0; j < listViewItem.SubItems.Count - 2; j++)
		{
			sizeF = e.Graphics.MeasureString(listViewItem.SubItems[j].Text, font3);
			if (sizeF.Width > m_BallisticsColumns[j].Width)
			{
				m_BallisticsColumns[j].Width = sizeF.Width;
			}
		}
		Rectangle pageBounds = e.PageBounds;
		int num = (int)((double)pageBounds.Width / 8.5);
		int num2 = (int)((double)pageBounds.Height / 11.0);
		pageBounds.X += (int)((double)num * 0.5);
		pageBounds.Width -= (int)((double)num * 0.5) * 2;
		pageBounds.Y += (int)((double)num2 * 0.5);
		pageBounds.Height -= (int)((double)num2 * 0.5) * 2;
		float num3 = pageBounds.Top;
		float num4 = pageBounds.Left;
		string format = string.Concat(string.Concat("{0:F" + $"{m_DataFiles.Preferences.DimensionDecimals:G0}", "} "), cDataFiles.MetricString(cDataFiles.eDataType.Dimension));
		string text = "{0:F";
		text += $"{m_DataFiles.Preferences.FirearmDecimals:G0}";
		text += "} ";
		text += cDataFiles.MetricString(cDataFiles.eDataType.Firearm);
		string text2 = "{0:F";
		text2 += $"{m_DataFiles.Preferences.BulletWeightDecimals:G0}";
		text2 += "} ";
		text2 += cDataFiles.MetricString(cDataFiles.eDataType.BulletWeight);
		num3 = cPrintObject.PrintReportTitle("Ballistics Table", e, pageBounds);
		num4 = pageBounds.Left;
		sizeF = e.Graphics.MeasureString("Input Data", font);
		e.Graphics.DrawString("Input Data", font, Brushes.Black, num4, num3);
		num3 += sizeF.Height * 1.5f;
		num4 = pageBounds.Left;
		int[] array = new int[4]
		{
			(int)e.Graphics.MeasureString("Ballistic Coefficient: ", font2).Width,
			(int)e.Graphics.MeasureString("Density Altitude: ", font2).Width,
			(int)e.Graphics.MeasureString("Barometric Pressure: ", font2).Width,
			(int)e.Graphics.MeasureString("Bullet Length: ", font2).Width
		};
		num4 = pageBounds.Left;
		float num5 = num3;
		float num6 = array[0];
		float num7 = num4 + num6;
		string s = "Ballistic Coefficient: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{m_Ballistics.BallisticCoefficient:F3}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Zero Range: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.ZeroRange, cDataFiles.eDataType.Range):F0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Wind Speed: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.WindSpeed, cDataFiles.eDataType.Speed):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Speed)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Temperature: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.Temperature, cDataFiles.eDataType.Temperature):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Temperature)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Min Range: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.MinRange, cDataFiles.eDataType.Range):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 = num3;
		num7 = num6 + 20f + (float)array[1];
		s = "Bullet Diameter: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = string.Format(format, cDataFiles.StandardToMetric(m_Ballistics.BulletDiameter, cDataFiles.eDataType.Dimension));
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Sight Height: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = string.Format(text, cDataFiles.StandardToMetric(m_Ballistics.SightHeight, cDataFiles.eDataType.Firearm));
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Wind Direction: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{m_Ballistics.WindDirection:G0} deg.";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = (m_Ballistics.UseDensityAltitude ? "Density Altitude:" : "Altitude: ");
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.UseDensityAltitude ? m_Ballistics.DensityAltitude : m_Ballistics.Altitude, cDataFiles.eDataType.Altitude):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Altitude)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Max Range:";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.MaxRange, cDataFiles.eDataType.Range):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 = num3;
		num7 = num6 + 20f + (float)array[2];
		s = "Bullet Weight: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = string.Format(text2, cDataFiles.StandardToMetric(m_Ballistics.BulletWeight, cDataFiles.eDataType.BulletWeight));
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Turret Click Inc.: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = string.Format("{0:F3} {1}", m_Ballistics.ScopeClick, (m_Ballistics.TurretType == cFirearm.eTurretType.MOA) ? "MOA" : "Mils");
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Headwind: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.HeadWind, cDataFiles.eDataType.Speed):F0} {cDataFiles.MetricString(cDataFiles.eDataType.Speed)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Barometric Pressure:";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.Pressure, cDataFiles.eDataType.Pressure):F2} {cDataFiles.MetricString(cDataFiles.eDataType.Pressure)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Increment:";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.Increment, cDataFiles.eDataType.Range):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 = num3;
		num7 = num6 + 20f + (float)array[3];
		s = "Bullet Length: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = string.Format(format, cDataFiles.StandardToMetric(m_Ballistics.BulletLength, cDataFiles.eDataType.Dimension));
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Twist: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = string.Format(text, cDataFiles.StandardToMetric(m_Ballistics.Twist, cDataFiles.eDataType.Firearm));
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Crosswind: ";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.CrossWind, cDataFiles.eDataType.Speed):F0} {cDataFiles.MetricString(cDataFiles.eDataType.Speed)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Humidity:";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{m_Ballistics.Humidity * 100.0:G0}%";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height * 1.5f;
		s = "Target Range:";
		sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, num7 - sizeF.Width, num5);
		s = $"{cDataFiles.StandardToMetric(m_Ballistics.TargetRange, cDataFiles.eDataType.Range):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
		sizeF = e.Graphics.MeasureString(s, font3);
		e.Graphics.DrawString(s, font3, Brushes.Black, num7, num5);
		if (num7 + sizeF.Width > num6)
		{
			num6 = num7 + sizeF.Width;
		}
		num5 += sizeF.Height;
		num3 = num5 + sizeF.Height;
		num4 = pageBounds.Left;
		s = "Ballistics Table ";
		sizeF = e.Graphics.MeasureString(s, font);
		e.Graphics.DrawString(s, font, Brushes.Black, num4, num3);
		s = $"(Muzzle Velocity: {m_Ballistics.MuzzleVelocity:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)})";
		SizeF sizeF2 = e.Graphics.MeasureString(s, font2);
		num4 += sizeF.Width;
		e.Graphics.DrawString(s, font2, Brushes.Black, num4, num3 + sizeF.Height / 2f - sizeF2.Height / 2f);
		num3 += sizeF.Height * 1.5f;
		num4 = pageBounds.Left;
		num4 = pageBounds.Left;
		ballisticsColumns = m_BallisticsColumns;
		foreach (cPrintColumn cPrintColumn3 in ballisticsColumns)
		{
			e.Graphics.DrawString(cPrintColumn3.Name, font2, Brushes.Black, num4, num3);
			num4 += cPrintColumn3.Width + 10f;
		}
		sizeF = e.Graphics.MeasureString(m_BallisticsColumns[0].Name, font2);
		num3 += sizeF.Height;
		e.Graphics.DrawLine(Pens.Black, pageBounds.Left, num3, num4, num3);
		num4 = pageBounds.Left;
		for (int k = 0; k < m_DropTable.Items.Count; k++)
		{
			if (num3 > (float)pageBounds.Bottom)
			{
				e.HasMorePages = true;
				return;
			}
			ListViewItem listViewItem2 = m_DropTable.Items[k];
			num4 = pageBounds.Left;
			for (int l = 0; l < listViewItem2.SubItems.Count - 2; l++)
			{
				s = listViewItem2.SubItems[l].Text;
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_BallisticsColumns[l].Width / 2f - sizeF.Width / 2f, num3);
				num4 += m_BallisticsColumns[l].Width + 10f;
			}
			num3 += sizeF.Height;
		}
		num3 += sizeF.Height;
		num4 = pageBounds.Left;
		sizeF = e.Graphics.MeasureString("Bullet Drop Chart", font);
		e.Graphics.DrawString("Bullet Drop Chart", font, Brushes.Black, num4, num3);
		num3 += sizeF.Height * 1.5f;
		e.Graphics.DrawImage(m_DropChartBitmap, num4, num3);
		e.Graphics.DrawRectangle(Pens.Black, num4, num3, (float)m_DropChartBitmap.Width / m_DropChartBitmap.HorizontalResolution * 100f, (float)m_DropChartBitmap.Height / m_DropChartBitmap.VerticalResolution * 100f);
		num3 += (float)m_DropChartBitmap.Height / m_DropChartBitmap.VerticalResolution * 100f + sizeF.Height * 1.5f;
		sizeF = e.Graphics.MeasureString("Wind Drift Chart", font);
		e.Graphics.DrawString("Wind Drift Chart", font, Brushes.Black, num4, num3);
		num3 += sizeF.Height * 1.5f;
		e.Graphics.DrawImage(m_WindDriftChartBitmap, num4, num3);
		e.Graphics.DrawRectangle(Pens.Black, num4, num3, (float)m_DropChartBitmap.Width / m_DropChartBitmap.HorizontalResolution * 100f, (float)m_DropChartBitmap.Height / m_DropChartBitmap.VerticalResolution * 100f);
		num3 += (float)m_DropChartBitmap.Height / m_DropChartBitmap.VerticalResolution * 100f + sizeF.Height * 1.5f;
		e.HasMorePages = false;
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.BallisticsPreviewMaximized = WindowState == FormWindowState.Maximized;
			if (!m_DataFiles.Preferences.BallisticsPreviewMaximized)
			{
				m_DataFiles.Preferences.BallisticsPreviewLocation = Location;
				m_DataFiles.Preferences.BallisticsPreviewSize = ClientSize;
			}
		}
	}
}
