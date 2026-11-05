using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cFirearmListPreviewDialog : PrintPreviewDialog
{
	private bool m_fInitialized;

	private cDataFiles m_DataFiles;

	private cFirearmList m_FirearmList;

	private cPrintColumn[] m_Columns = new cPrintColumn[9]
	{
		new cPrintColumn("Firearm"),
		new cPrintColumn("Description"),
		new cPrintColumn("Caliber"),
		new cPrintColumn("Serial #"),
		new cPrintColumn("Acquired on"),
		new cPrintColumn("Price"),
		new cPrintColumn("Tax"),
		new cPrintColumn("Shipping"),
		new cPrintColumn("Total")
	};

	public cFirearmListPreviewDialog(cDataFiles DataFiles)
	{
		m_DataFiles = DataFiles;
		if (m_DataFiles.Preferences.FirearmListPreviewMaximized)
		{
			WindowState = FormWindowState.Maximized;
		}
		else
		{
			WindowState = FormWindowState.Normal;
			Location = m_DataFiles.Preferences.FirearmListPreviewLocation;
			ClientSize = m_DataFiles.Preferences.FirearmListPreviewSize;
		}
		Text = $"{Application.ProductName} Firearm List - Print Preview";
		PrintDocument printDocument = new PrintDocument();
		printDocument.DefaultPageSettings.Landscape = true;
		printDocument.PrintPage += OnPrintPage;
		Document = printDocument;
		UseAntiAlias = true;
		m_Columns[5].Name = $"Price ({m_DataFiles.Preferences.Currency})";
		m_Columns[6].Name = $"Tax ({m_DataFiles.Preferences.Currency})";
		m_Columns[7].Name = $"Shipping ({m_DataFiles.Preferences.Currency})";
		m_Columns[8].Name = $"Total ({m_DataFiles.Preferences.Currency})";
		m_FirearmList = new cFirearmList();
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			if (m_DataFiles.Preferences.FirearmPrintAll || firearm.Checked)
			{
				m_FirearmList.Add(firearm);
			}
		}
		ResetPrintedFlag();
		m_fInitialized = true;
	}

	protected override void OnMove(EventArgs e)
	{
		base.OnMove(e);
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.FirearmListPreviewLocation = Location;
		}
	}

	private void OnPrintPage(object sender, PrintPageEventArgs e)
	{
		Font font = new Font("Trebuchet MS", 10f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 8f, FontStyle.Bold);
		Font font3 = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		Font font4 = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		cPrintColumn[] columns = m_Columns;
		foreach (cPrintColumn cPrintColumn2 in columns)
		{
			SizeF sizeF = e.Graphics.MeasureString(cPrintColumn2.Name, font2);
			if (sizeF.Width > cPrintColumn2.Width)
			{
				cPrintColumn2.Width = sizeF.Width;
			}
		}
		foreach (cFirearm firearm in m_FirearmList)
		{
			SizeF sizeF = e.Graphics.MeasureString(firearm.ToShortString(), font3);
			if (sizeF.Width > m_Columns[0].Width)
			{
				m_Columns[0].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString(firearm.Description, font3);
			if (sizeF.Width > m_Columns[1].Width)
			{
				m_Columns[1].Width = sizeF.Width;
			}
			cCaliber.CurrentFirearmType = firearm.PrimaryCaliber.FirearmType;
			sizeF = e.Graphics.MeasureString(firearm.PrimaryCaliber.ToString(), font3);
			if (sizeF.Width > m_Columns[2].Width)
			{
				m_Columns[2].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString(firearm.SerialNumber, font3);
			if (sizeF.Width > m_Columns[3].Width)
			{
				m_Columns[3].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString(firearm.PurchaseDate.ToShortDateString(), font3);
			if (sizeF.Width > m_Columns[4].Width)
			{
				m_Columns[4].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString($"{firearm.PurchasePrice:F2}", font3);
			if (sizeF.Width > m_Columns[5].Width)
			{
				m_Columns[5].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString($"{firearm.Tax:F2}", font3);
			if (sizeF.Width > m_Columns[6].Width)
			{
				m_Columns[6].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString($"{firearm.Shipping:F2}", font3);
			if (sizeF.Width > m_Columns[7].Width)
			{
				m_Columns[7].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString($"{firearm.PurchasePrice + firearm.Tax + firearm.Shipping:F2}", font3);
			if (sizeF.Width > m_Columns[8].Width)
			{
				m_Columns[8].Width = sizeF.Width;
			}
		}
		float num = 0f;
		columns = m_Columns;
		foreach (cPrintColumn cPrintColumn3 in columns)
		{
			num += cPrintColumn3.Width;
		}
		num += (float)(m_Columns.Length - 1) * 10f;
		float num2 = (float)(e.PageBounds.Width / 2) - num / 2f;
		Rectangle pageBounds = e.PageBounds;
		int num3 = (int)((double)pageBounds.Width / 11.0);
		int num4 = (int)((double)pageBounds.Height / 8.5);
		pageBounds.X += (int)((double)num3 * 0.5);
		pageBounds.Width -= (int)((double)num3 * 0.5) * 2;
		pageBounds.Y += (int)((double)num4 * 0.5);
		pageBounds.Height -= (int)((double)num4 * 0.5) * 2;
		float num5 = pageBounds.Top;
		float num6 = num2;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		for (int j = 0; j < 3; j++)
		{
			flag2 = false;
			foreach (cFirearm firearm2 in m_FirearmList)
			{
				if (firearm2.Printed || firearm2.FirearmType != (cFirearm.eFireArmType)j)
				{
					continue;
				}
				int num7 = font3.Height;
				if (m_DataFiles.Preferences.FirearmPrintSpecs)
				{
					num7 += 4 * font3.Height;
				}
				if (num5 + (float)num7 > (float)pageBounds.Bottom)
				{
					e.HasMorePages = true;
					return;
				}
				if (!flag)
				{
					num5 = cPrintObject.PrintReportTitle("Firearm List", e, pageBounds);
					flag = true;
					flag2 = false;
				}
				SizeF sizeF;
				string s;
				if (!flag2)
				{
					num5 += (float)font.Height;
					s = "Unknown!!!";
					switch ((cFirearm.eFireArmType)j)
					{
					case cFirearm.eFireArmType.Handgun:
						s = "Handguns";
						cCaliber.CurrentFirearmType = cFirearm.eFireArmType.Handgun;
						break;
					case cFirearm.eFireArmType.Rifle:
						s = "Rifles";
						cCaliber.CurrentFirearmType = cFirearm.eFireArmType.Rifle;
						break;
					case cFirearm.eFireArmType.Shotgun:
						s = "Shotguns";
						cCaliber.CurrentFirearmType = cFirearm.eFireArmType.Shotgun;
						break;
					}
					sizeF = e.Graphics.MeasureString(s, font);
					e.Graphics.DrawString(s, font, Brushes.Black, num2, num5);
					num5 += sizeF.Height;
					flag2 = true;
					flag3 = false;
				}
				if (!flag3)
				{
					num6 = num2;
					columns = m_Columns;
					foreach (cPrintColumn cPrintColumn4 in columns)
					{
						e.Graphics.DrawString(cPrintColumn4.Name, font2, Brushes.Black, num6, num5);
						num6 += cPrintColumn4.Width + 10f;
					}
					num5 += (float)font2.Height;
					e.Graphics.DrawLine(Pens.Black, num2, num5, num6 - 10f, num5);
					num6 = num2;
					num5 += 4f;
					flag3 = true;
				}
				s = firearm2.ToShortString();
				num6 = num2;
				e.Graphics.DrawString(s, font3, Brushes.Black, num6, num5);
				num6 += m_Columns[0].Width + 10f;
				s = firearm2.Description.ToString();
				e.Graphics.DrawString(s, font3, Brushes.Black, num6, num5);
				num6 += m_Columns[1].Width + 10f;
				s = firearm2.PrimaryCaliber.ToString();
				e.Graphics.DrawString(s, font3, Brushes.Black, num6, num5);
				num6 += m_Columns[2].Width + 10f;
				s = firearm2.SerialNumber;
				e.Graphics.DrawString(s, font3, Brushes.Black, num6, num5);
				num6 += m_Columns[3].Width + 10f;
				s = ((firearm2.PurchaseDate.Year >= 1900) ? firearm2.PurchaseDate.ToShortDateString() : "-");
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num6 + m_Columns[4].Width / 2f - sizeF.Width / 2f, num5);
				num6 += m_Columns[4].Width + 10f;
				s = ((firearm2.PurchasePrice > 0.0) ? $"{firearm2.PurchasePrice:N2}" : "-");
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num6 + m_Columns[5].Width - sizeF.Width, num5);
				num6 += m_Columns[5].Width + 10f;
				s = ((firearm2.Tax > 0.0) ? $"{firearm2.Tax:N2}" : "-");
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num6 + m_Columns[6].Width - sizeF.Width, num5);
				num6 += m_Columns[6].Width + 10f;
				s = ((firearm2.Shipping > 0.0) ? $"{firearm2.Shipping:N2}" : "-");
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num6 + m_Columns[7].Width - sizeF.Width, num5);
				num6 += m_Columns[7].Width + 10f;
				double num8 = firearm2.PurchasePrice + firearm2.Tax + firearm2.Shipping;
				s = ((num8 > 0.0) ? $"{num8:N2}" : "-");
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num6 + m_Columns[8].Width - sizeF.Width, num5);
				num6 = num2;
				num5 += (float)font3.Height;
				if (m_DataFiles.Preferences.FirearmPrintSpecs)
				{
					int num9 = (int)e.Graphics.MeasureString("Barrel Length: ", font4).Width;
					int num10 = (int)e.Graphics.MeasureString("Zero Range: ", font4).Width;
					int num11 = (int)e.Graphics.MeasureString("Turret Click: ", font4).Width;
					int num12 = (int)num2 + (int)(m_Columns[0].Width / 2f);
					int num13 = num12 + (int)e.Graphics.MeasureString("Barrel Length: 00.00", font4).Width + 20;
					int num14 = num13 + (int)e.Graphics.MeasureString("Zero Range: ", font4).Width + (int)e.Graphics.MeasureString("1:00.00", font4).Width + 20;
					num5 += (float)(font4.Height / 2);
					num6 = num12;
					s = $"Barrel Length: {firearm2.BarrelLength:F2}";
					e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
					if (firearm2.Twist > 0.0)
					{
						s = "Twist: ";
						num6 = (float)(num13 + num10) - e.Graphics.MeasureString(s, font4).Width;
						e.Graphics.DrawString("Twist: ", font4, Brushes.Black, num6, num5);
						num6 += e.Graphics.MeasureString(s, font4).Width;
						s = $"1:{firearm2.Twist:F2}";
						e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
					}
					num5 += (float)font4.Height;
					s = "Sight Height: ";
					num6 = (float)(num12 + num9) - e.Graphics.MeasureString(s, font4).Width;
					e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
					num6 += e.Graphics.MeasureString(s, font4).Width;
					s = $"{firearm2.SightHeight:F1}";
					e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
					if (firearm2.ZeroRange != 0.0)
					{
						s = "Zero Range: ";
						num6 = (float)(num13 + num10) - e.Graphics.MeasureString(s, font4).Width;
						e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
						num6 += e.Graphics.MeasureString(s, font4).Width;
						s = $"{firearm2.ZeroRange:N0}";
						e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
					}
					if (firearm2.Scoped)
					{
						s = "Turret Click: ";
						num6 = (float)(num14 + num11) - e.Graphics.MeasureString(s, font4).Width;
						e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
						num6 += e.Graphics.MeasureString(s, font4).Width;
						s = $"{firearm2.ScopeClick:F3} {cFirearm.TurretTypeString(firearm2.TurretType)}";
						e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
					}
					num5 += (float)font4.Height;
					if (firearm2.FirearmType == cFirearm.eFireArmType.Rifle)
					{
						if (firearm2.HeadSpace != 0.0)
						{
							s = "Headspace: ";
							num6 = (float)(num12 + num9) - e.Graphics.MeasureString(s, font4).Width;
							e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
							num6 += e.Graphics.MeasureString(s, font4).Width;
							s = $"{firearm2.HeadSpace:F3}";
							e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
						}
						if (firearm2.Neck != 0.0)
						{
							s = "Neck Size: ";
							num6 = (float)(num13 + num10) - e.Graphics.MeasureString(s, font4).Width;
							e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
							num6 += e.Graphics.MeasureString(s, font4).Width;
							s = $"{firearm2.Neck:F3}";
							e.Graphics.DrawString(s, font4, Brushes.Black, num6, num5);
						}
						if (firearm2.HeadSpace != 0.0 || firearm2.Neck != 0.0)
						{
							num5 += (float)font4.Height;
						}
					}
					num5 += (float)(font4.Height / 2);
					e.Graphics.DrawLine(Pens.Black, num2, num5, num2 + (float)num14 + (float)num11, num5);
					num5 += (float)(font4.Height / 2);
				}
				firearm2.Printed = true;
			}
		}
		e.HasMorePages = false;
		ResetPrintedFlag();
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.FirearmListPreviewMaximized = WindowState == FormWindowState.Maximized;
			if (!m_DataFiles.Preferences.FirearmListPreviewMaximized)
			{
				m_DataFiles.Preferences.FirearmListPreviewLocation = Location;
				m_DataFiles.Preferences.FirearmListPreviewSize = ClientSize;
			}
		}
	}

	private void ResetPrintedFlag()
	{
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			firearm.Printed = false;
		}
	}

	private void InitializeComponent()
	{
		base.SuspendLayout();
		base.ClientSize = new System.Drawing.Size(645, 487);
		base.Name = "cFirearmListPreviewDialog";
		base.ResumeLayout(false);
	}
}
