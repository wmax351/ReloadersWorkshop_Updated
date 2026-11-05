using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cTargetPrintPreviewDialog : PrintPreviewDialog
{
	private bool m_fInitialized;

	private cDataFiles m_DataFiles;

	private cTarget m_Target;

	private Image m_Image;

	public cTargetPrintPreviewDialog(cDataFiles DataFiles, cTarget Target, Image TargetImage)
	{
		m_DataFiles = DataFiles;
		m_Target = Target;
		m_Image = TargetImage;
		if (m_DataFiles.Preferences.TargetPrintMaximized)
		{
			WindowState = FormWindowState.Maximized;
		}
		else
		{
			WindowState = FormWindowState.Normal;
			Location = m_DataFiles.Preferences.TargetPrintLocation;
			ClientSize = m_DataFiles.Preferences.TargetPrintSize;
		}
		Text = $"{Application.ProductName} Target Calculator - Print Preview";
		PrintDocument printDocument = new PrintDocument();
		printDocument.PrintPage += OnPrintPage;
		Document = printDocument;
		UseAntiAlias = true;
		m_fInitialized = true;
	}

	protected override void OnMove(EventArgs e)
	{
		base.OnMove(e);
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.TargetPrintLocation = Location;
		}
	}

	private void OnPrintPage(object sender, PrintPageEventArgs e)
	{
		new Font("Trebuchet MS", 14f, FontStyle.Bold);
		Font font = new Font("Trebuchet MS", 12f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 10f, FontStyle.Bold);
		Font font3 = new Font("Trebuchet MS", 9f, FontStyle.Regular);
		new Font("Trebuchet MS", 8f, FontStyle.Regular);
		Rectangle pageBounds = e.PageBounds;
		int num = (int)((double)pageBounds.Width / 8.5);
		int num2 = (int)((double)pageBounds.Height / 11.0);
		pageBounds.X += (int)((double)num * 0.5);
		pageBounds.Width -= (int)((double)num * 0.5) * 2;
		pageBounds.Y += (int)((double)num2 * 0.5);
		pageBounds.Height -= (int)((double)num2 * 0.5) * 2;
		float num3 = pageBounds.Top;
		float num4 = pageBounds.Left;
		num3 = cPrintObject.PrintReportTitle("Target Detail", e, pageBounds);
		string text = "Event: ";
		SizeF sizeF = e.Graphics.MeasureString(text, font);
		if (!string.IsNullOrEmpty(m_Target.Event))
		{
			text += $"{m_Target.Event}";
			sizeF = e.Graphics.MeasureString(text, font);
			e.Graphics.DrawString(text, font, Brushes.Black, num4 + (float)(pageBounds.Width / 2) - sizeF.Width / 2f, num3);
			num3 += sizeF.Height;
		}
		num3 += (float)(int)((double)sizeF.Height * 1.5);
		text = "Shot ";
		if (!string.IsNullOrEmpty(m_Target.Shooter))
		{
			text += "by ";
			text += m_Target.Shooter;
			text += " ";
		}
		if (!string.IsNullOrEmpty(m_Target.Location))
		{
			text += "at ";
			text += m_Target.Location;
		}
		if (text.Length > 5)
		{
			sizeF = e.Graphics.MeasureString(text, font);
			e.Graphics.DrawString(text, font, Brushes.Black, num4 + (float)(pageBounds.Width / 2) - sizeF.Width / 2f, num3);
			text = "";
			num3 += sizeF.Height;
		}
		text += $"on {m_Target.Date.ToShortDateString()} with a ";
		text = ((m_Target.Firearm == null) ? (text + m_Target.Caliber.ToString()) : (text + m_Target.Firearm.ToString()));
		text += " ";
		switch (m_Target.Caliber.FirearmType)
		{
		case cFirearm.eFireArmType.Handgun:
			text += "Handgun";
			break;
		case cFirearm.eFireArmType.Rifle:
			text += "Rifle";
			break;
		case cFirearm.eFireArmType.Shotgun:
			text += "Shotgun";
			break;
		}
		sizeF = e.Graphics.MeasureString(text, font);
		e.Graphics.DrawString(text, font, Brushes.Black, num4 + (float)(pageBounds.Width / 2) - sizeF.Width / 2f, num3);
		num3 += sizeF.Height;
		if (m_Target.Firearm != null)
		{
			text = $"Chambered for {m_Target.Caliber.ToString()}";
			sizeF = e.Graphics.MeasureString(text, font);
			e.Graphics.DrawString(text, font, Brushes.Black, num4 + (float)(pageBounds.Width / 2) - sizeF.Width / 2f, num3);
			num3 += sizeF.Height;
		}
		num3 += sizeF.Height;
		if (m_Image != null)
		{
			double num5 = m_Image.Width;
			double num6 = m_Image.Height;
			if (m_Image.Width > pageBounds.Width)
			{
				num6 /= num5;
				num5 = pageBounds.Width;
				num6 *= num5;
			}
			e.Graphics.DrawImage(m_Image, new Rectangle((int)((double)num4 + (double)pageBounds.Width / 2.0 - num5 / 2.0), (int)num3, (int)num5, (int)num6));
			num3 += (float)(int)num6 + sizeF.Height;
		}
		num3 += sizeF.Height;
		text = string.Format("{0:D0} Shot{1} at ", m_Target.NumShots, (m_Target.NumShots > 1) ? "s" : "");
		text += $"{m_Target.Range:N0} {m_DataFiles.MetricLongString(cDataFiles.eDataType.Range)}";
		sizeF = e.Graphics.MeasureString(text, font2);
		e.Graphics.DrawString(text, font2, Brushes.Black, num4 + (float)(pageBounds.Width / 2) - sizeF.Width / 2f, num3);
		num3 += (float)(int)((double)sizeF.Height * 1.5);
		text = "Group Size: ";
		string text2 = "{0:F";
		text2 += $"{m_DataFiles.Preferences.GroupDecimals:G0}";
		text2 += "}";
		text += string.Format(text2, m_Target.GroupSize);
		text += $" {cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)}   MOA: {m_Target.GroupMOA:F3}   Mils: {m_Target.GroupMils:F3}";
		sizeF = e.Graphics.MeasureString(text, font3);
		e.Graphics.DrawString(text, font3, Brushes.Black, num4 + (float)(pageBounds.Width / 2) - sizeF.Width / 2f, num3);
		num3 += (float)(int)((double)sizeF.Height * 1.5);
		text = $"Group Box: {m_Target.GroupBoxString()}";
		sizeF = e.Graphics.MeasureString(text, font3);
		e.Graphics.DrawString(text, font3, Brushes.Black, num4 + (float)(pageBounds.Width / 2) - sizeF.Width / 2f, num3);
		num3 += (float)(int)((double)sizeF.Height * 1.5);
		text = $"Mean Offset from Aim Point: {m_Target.MeanOffsetString()}";
		sizeF = e.Graphics.MeasureString(text, font3);
		e.Graphics.DrawString(text, font3, Brushes.Black, num4 + (float)(pageBounds.Width / 2) - sizeF.Width / 2f, num3);
		num3 += (float)(int)((double)sizeF.Height * 1.5);
		if (!string.IsNullOrEmpty(m_Target.Notes))
		{
			text = "Notes:";
			sizeF = e.Graphics.MeasureString(text, font3);
			e.Graphics.DrawString(text, font3, Brushes.Black, num4, num3);
			num3 += (float)(int)((double)sizeF.Height * 1.5);
			float num7 = num4;
			num4 += sizeF.Width;
			int length = 0;
			string text3 = m_Target.Notes;
			text = "";
			sizeF = e.Graphics.MeasureString(text3, font3);
			int num8 = 0;
			bool flag;
			do
			{
				flag = false;
				for (int i = 0; i < text3.Length; i++)
				{
					num8++;
					if (text3[i] == '\n')
					{
						continue;
					}
					if (text3[i] == '\r')
					{
						e.Graphics.DrawString(text, font3, Brushes.Black, num4, num3);
						text = "";
						length = 0;
						num3 += sizeF.Height;
						num8++;
						text3 = m_Target.Notes.Substring(num8);
						flag = true;
						break;
					}
					text = text3.Substring(0, i + 1);
					if (text3[i] == ' ')
					{
						sizeF = e.Graphics.MeasureString(text, font3);
						if (sizeF.Width > (float)pageBounds.Width - num4)
						{
							text = text3.Substring(0, length);
							e.Graphics.DrawString(text, font3, Brushes.Black, num4, num3);
							text = "";
							length = 0;
							num3 += sizeF.Height;
							text3 = m_Target.Notes.Substring(num8);
							flag = true;
							break;
						}
						length = i;
					}
				}
			}
			while (flag);
			if (text.Length > 0)
			{
				e.Graphics.DrawString(text, font3, Brushes.Black, num4, num3);
				num3 += sizeF.Height;
			}
			num4 = num7;
		}
		e.HasMorePages = false;
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.TargetPrintMaximized = WindowState == FormWindowState.Maximized;
			if (!m_DataFiles.Preferences.TargetPrintMaximized)
			{
				m_DataFiles.Preferences.TargetPrintLocation = Location;
				m_DataFiles.Preferences.TargetPrintSize = ClientSize;
			}
		}
	}
}
