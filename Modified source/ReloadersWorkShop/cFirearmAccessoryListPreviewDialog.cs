using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cFirearmAccessoryListPreviewDialog : PrintPreviewDialog
{
	private static cFirearm sm_Firearm = null;

	private static cGearList sm_GearList = null;

	private static bool sm_fDrawHeader = true;

	private static bool sm_fDrawGroups = true;

	private static cPrintColumn[] sm_Columns = new cPrintColumn[8]
	{
		new cPrintColumn("Manufacturer"),
		new cPrintColumn("Part #"),
		new cPrintColumn("Description"),
		new cPrintColumn("Acquired on"),
		new cPrintColumn("Price"),
		new cPrintColumn("Tax"),
		new cPrintColumn("Shipping"),
		new cPrintColumn("Total")
	};

	private bool m_fInitialized;

	private cDataFiles m_DataFiles;

	public static bool DrawGroups
	{
		get
		{
			return sm_fDrawGroups;
		}
		set
		{
			sm_fDrawGroups = value;
		}
	}

	public static bool DrawHeader
	{
		get
		{
			return sm_fDrawHeader;
		}
		set
		{
			sm_fDrawHeader = value;
		}
	}

	public static cFirearm Firearm
	{
		get
		{
			return sm_Firearm;
		}
		set
		{
			sm_Firearm = value;
		}
	}

	public static cGearList GearList
	{
		get
		{
			return sm_GearList;
		}
		set
		{
			sm_GearList = value;
		}
	}

	public cFirearmAccessoryListPreviewDialog(cDataFiles DataFiles, bool fDrawHeader = true, bool fDrawGroups = true)
	{
		m_DataFiles = DataFiles;
		sm_fDrawHeader = fDrawHeader;
		sm_fDrawGroups = fDrawGroups;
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
		Text = $"{Application.ProductName} Firearm Accessory List - Print Preview";
		sm_Columns[4].Name = $"Price ({m_DataFiles.Preferences.Currency})";
		sm_Columns[5].Name = $"Tax ({m_DataFiles.Preferences.Currency})";
		sm_Columns[6].Name = $"Shipping ({m_DataFiles.Preferences.Currency})";
		sm_Columns[7].Name = $"Total ({m_DataFiles.Preferences.Currency})";
		PrintDocument printDocument = new PrintDocument();
		printDocument.PrintPage += OnPrintPage;
		Document = printDocument;
		UseAntiAlias = true;
		ResetPrintedFlag(m_DataFiles);
		m_fInitialized = true;
	}

	public static float DrawAccessoryList(cDataFiles DataFiles, ref PrintPageEventArgs e, float nStartY = -1f, cGear.eGearTypes eType = cGear.eGearTypes.Firearm)
	{
		sm_Columns[4].Name = $"Price ({DataFiles.Preferences.Currency})";
		if (sm_GearList == null)
		{
			sm_GearList = DataFiles.FirearmAccessoryList(sm_Firearm, eType);
		}
		sm_GearList.Sort(sm_fDrawGroups);
		Font font = new Font("Trebuchet MS", 10f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 8f, FontStyle.Bold);
		Font font3 = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		cPrintColumn[] array = sm_Columns;
		foreach (cPrintColumn cPrintColumn2 in array)
		{
			SizeF sizeF = e.Graphics.MeasureString(cPrintColumn2.Name, font2);
			if (sizeF.Width > cPrintColumn2.Width)
			{
				cPrintColumn2.Width = sizeF.Width;
			}
		}
		foreach (cGear sm_Gear in sm_GearList)
		{
			SizeF sizeF = e.Graphics.MeasureString(sm_Gear.Manufacturer.ToString(), font3);
			if (sizeF.Width > sm_Columns[0].Width)
			{
				sm_Columns[0].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString(sm_Gear.PartNumber, font3);
			if (sizeF.Width > sm_Columns[1].Width)
			{
				sm_Columns[1].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString(sm_Gear.Description, font3);
			if (sizeF.Width > sm_Columns[2].Width)
			{
				sm_Columns[2].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString(sm_Gear.PurchaseDate.ToShortDateString(), font3);
			if (sizeF.Width > sm_Columns[3].Width)
			{
				sm_Columns[3].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString($"{sm_Gear.PurchasePrice:N2}", font3);
			if (sizeF.Width > sm_Columns[4].Width)
			{
				sm_Columns[4].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString($"{sm_Gear.Tax:N2}", font3);
			if (sizeF.Width > sm_Columns[5].Width)
			{
				sm_Columns[5].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString($"{sm_Gear.Shipping:N2}", font3);
			if (sizeF.Width > sm_Columns[6].Width)
			{
				sm_Columns[6].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString($"{sm_Gear.PurchasePrice + sm_Gear.Tax + sm_Gear.Shipping:N2}", font3);
			if (sizeF.Width > sm_Columns[7].Width)
			{
				sm_Columns[7].Width = sizeF.Width;
			}
		}
		float num = 0f;
		array = sm_Columns;
		foreach (cPrintColumn cPrintColumn3 in array)
		{
			num += cPrintColumn3.Width;
		}
		num += (float)(sm_Columns.Length - 1) * 10f;
		float num2 = (float)(e.PageBounds.Width / 2) - num / 2f;
		Rectangle pageBounds = e.PageBounds;
		int num3 = (int)((double)pageBounds.Width / 8.5);
		int num4 = (int)((double)pageBounds.Height / 11.0);
		pageBounds.X += (int)((double)num3 * 0.5);
		pageBounds.Width -= (int)((double)num3 * 0.5) * 2;
		pageBounds.Y += (int)((double)num4 * 0.5);
		pageBounds.Height -= (int)((double)num4 * 0.5) * 2;
		float num5 = ((nStartY >= 0f) ? nStartY : ((float)pageBounds.Top));
		float num6 = pageBounds.Left;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		cGear.eGearTypes eGearTypes = cGear.eGearTypes.Firearm;
		if (sm_fDrawGroups)
		{
			sm_GearList.Sort(cGear.Comparer);
		}
		foreach (cGear sm_Gear2 in sm_GearList)
		{
			if (sm_Gear2.Printed)
			{
				continue;
			}
			if (num5 > (float)(pageBounds.Height - font2.Height - font.Height * 2))
			{
				e.HasMorePages = true;
				return num5;
			}
			if (sm_Gear2.GearType != eGearTypes)
			{
				flag2 = false;
				eGearTypes = sm_Gear2.GearType;
			}
			string text;
			SizeF sizeF;
			if (!flag && sm_fDrawHeader)
			{
				num5 = cPrintObject.PrintReportTitle("Firearm Parts & Accessories List", e, pageBounds);
				text = "";
				if (sm_Firearm != null)
				{
					text = $"Attached to {sm_Firearm.ToString()} only.";
				}
				if (!string.IsNullOrEmpty(text))
				{
					sizeF = e.Graphics.MeasureString(text, font2);
					e.Graphics.DrawString(text, font2, Brushes.Black, (float)(e.MarginBounds.Left + e.MarginBounds.Width / 2) - sizeF.Width / 2f, num5);
					num5 += (float)font2.Height;
				}
				flag = true;
				flag2 = false;
			}
			if (!flag2 && sm_fDrawGroups)
			{
				num5 += (float)font.Height;
				text = cGear.GearTypeString(sm_Gear2.GearType);
				sizeF = e.Graphics.MeasureString(text, font);
				e.Graphics.DrawString(text, font, Brushes.Black, num2, num5);
				num5 += sizeF.Height;
				flag2 = true;
				flag3 = false;
			}
			if (!flag3)
			{
				num5 += (float)font2.Height;
				num6 = num2;
				array = sm_Columns;
				foreach (cPrintColumn cPrintColumn4 in array)
				{
					e.Graphics.DrawString(cPrintColumn4.Name, font2, Brushes.Black, num6, num5);
					num6 += cPrintColumn4.Width + 10f;
				}
				num5 += (float)font2.Height;
				e.Graphics.DrawLine(Pens.Black, num2, num5, num6 - 10f, num5);
				num5 += 4f;
				flag3 = true;
			}
			text = sm_Gear2.Manufacturer.Name;
			num6 = num2;
			e.Graphics.DrawString(text, font3, Brushes.Black, num6, num5);
			num6 += sm_Columns[0].Width + 10f;
			text = sm_Gear2.PartNumber;
			e.Graphics.DrawString(text, font3, Brushes.Black, num6, num5);
			num6 += sm_Columns[1].Width + 10f;
			text = sm_Gear2.Description;
			e.Graphics.DrawString(text, font3, Brushes.Black, num6, num5);
			num6 += sm_Columns[2].Width + 10f;
			text = ((sm_Gear2.PurchaseDate.Year >= 1900) ? sm_Gear2.PurchaseDate.ToShortDateString() : "Unknown");
			sizeF = e.Graphics.MeasureString(text, font3);
			e.Graphics.DrawString(text, font3, Brushes.Black, num6 + sm_Columns[3].Width / 2f - sizeF.Width / 2f, num5);
			num6 += sm_Columns[3].Width + 10f;
			text = ((sm_Gear2.PurchasePrice > 0.0) ? $"{sm_Gear2.PurchasePrice:N2}" : "-");
			sizeF = e.Graphics.MeasureString(text, font3);
			e.Graphics.DrawString(text, font3, Brushes.Black, num6 + sm_Columns[4].Width - sizeF.Width, num5);
			num6 += sm_Columns[4].Width + 10f;
			text = ((sm_Gear2.Tax > 0.0) ? $"{sm_Gear2.Tax:N2}" : "-");
			sizeF = e.Graphics.MeasureString(text, font3);
			e.Graphics.DrawString(text, font3, Brushes.Black, num6 + sm_Columns[5].Width - sizeF.Width, num5);
			num6 += sm_Columns[5].Width + 10f;
			text = ((sm_Gear2.Shipping > 0.0) ? $"{sm_Gear2.Shipping:N2}" : "-");
			sizeF = e.Graphics.MeasureString(text, font3);
			e.Graphics.DrawString(text, font3, Brushes.Black, num6 + sm_Columns[6].Width - sizeF.Width, num5);
			num6 += sm_Columns[6].Width + 10f;
			double num7 = sm_Gear2.PurchasePrice + sm_Gear2.Tax + sm_Gear2.Shipping;
			text = ((num7 > 0.0) ? $"{num7:N2}" : "-");
			sizeF = e.Graphics.MeasureString(text, font3);
			e.Graphics.DrawString(text, font3, Brushes.Black, num6 + sm_Columns[7].Width - sizeF.Width, num5);
			num6 += sm_Columns[7].Width;
			num5 += (float)font3.Height;
			sm_Gear2.Printed = true;
		}
		e.HasMorePages = false;
		ResetPrintedFlag(DataFiles);
		return num5;
	}

	public static void DrawColumnHeaders(PrintPageEventArgs e, Rectangle PageRect)
	{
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
		DrawAccessoryList(m_DataFiles, ref e);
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

	public static void ResetPrintedFlag(cDataFiles DataFiles)
	{
		foreach (cGear gear in DataFiles.GearList)
		{
			gear.Printed = false;
		}
	}
}
