using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cAmmoListPreviewDialog : PrintPreviewDialog
{
	private bool m_fInitialized;

	private cDataFiles m_DataFiles;

	private cAmmoList m_AmmoList = new cAmmoList();

	private cPrintColumn[] m_AmmoColumns = new cPrintColumn[8]
	{
		new cPrintColumn("Manufacturer"),
		new cPrintColumn("Part #"),
		new cPrintColumn("Model"),
		new cPrintColumn("Reload?"),
		new cPrintColumn("Cal."),
		new cPrintColumn("Min. Qty"),
		new cPrintColumn("On Hand"),
		new cPrintColumn("Cost")
	};

	private double m_dTotalRounds;

	private double m_dTotalCost;

	public cAmmoListPreviewDialog(cDataFiles DataFiles, ListView AmmoListView)
	{
		m_DataFiles = DataFiles;
		if (m_DataFiles.Preferences.AmmoListPreviewMaximized)
		{
			WindowState = FormWindowState.Maximized;
		}
		else
		{
			Location = m_DataFiles.Preferences.AmmoListPreviewLocation;
			ClientSize = m_DataFiles.Preferences.AmmoListPreviewSize;
		}
		Text = $"{Application.ProductName} Ammuniton List - Print Preview";
		PrintDocument printDocument = new PrintDocument();
		printDocument.PrintPage += OnPrintPage;
		Document = printDocument;
		UseAntiAlias = true;
		m_AmmoColumns[4].Name += $" ({cDataFiles.MetricString(cDataFiles.eDataType.BulletWeight)})";
		m_AmmoColumns[7].Name += $" ({m_DataFiles.Preferences.Currency})";
		if (!m_DataFiles.Preferences.TrackInventory)
		{
			m_AmmoColumns[6].Name = "Box of";
		}
		foreach (ListViewItem item in AmmoListView.Items)
		{
			cAmmo cAmmo2 = (cAmmo)item.Tag;
			if (cAmmo2 != null && (!m_DataFiles.Preferences.AmmoPrintChecked || cAmmo2.Checked))
			{
				m_AmmoList.Add(cAmmo2);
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
			m_DataFiles.Preferences.ShoppingListPreviewLocation = Location;
		}
	}

	private void OnPrintPage(object sender, PrintPageEventArgs e)
	{
		m_dTotalRounds = 0.0;
		m_dTotalCost = 0.0;
		Font font = new Font("Trebuchet MS", 8f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		cPrintColumn[] ammoColumns = m_AmmoColumns;
		foreach (cPrintColumn cPrintColumn2 in ammoColumns)
		{
			SizeF sizeF = e.Graphics.MeasureString(cPrintColumn2.Name, font);
			if (sizeF.Width > cPrintColumn2.Width)
			{
				cPrintColumn2.Width = sizeF.Width;
			}
		}
		foreach (cAmmo ammo in m_AmmoList)
		{
			cCaliber.CurrentFirearmType = ammo.FirearmType;
			SizeF sizeF = e.Graphics.MeasureString(ammo.Manufacturer.ToString(), font2);
			if (sizeF.Width > m_AmmoColumns[0].Width)
			{
				m_AmmoColumns[0].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString(ammo.PartNumber, font2);
			if (sizeF.Width > m_AmmoColumns[1].Width)
			{
				m_AmmoColumns[1].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString(ammo.Type, font2);
			if (sizeF.Width > m_AmmoColumns[2].Width)
			{
				m_AmmoColumns[2].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString(ammo.Caliber.ToString(), font2);
			if (sizeF.Width > m_AmmoColumns[4].Width)
			{
				m_AmmoColumns[4].Width = sizeF.Width;
			}
			sizeF = e.Graphics.MeasureString("99999.99", font2);
			if (sizeF.Width > m_AmmoColumns[7].Width)
			{
				m_AmmoColumns[7].Width = sizeF.Width;
			}
		}
		float num = 0f;
		ammoColumns = m_AmmoColumns;
		foreach (cPrintColumn cPrintColumn3 in ammoColumns)
		{
			num += cPrintColumn3.Width;
		}
		num += (float)(m_AmmoColumns.Length - 1) * 10f;
		float num2 = (float)(e.PageBounds.Width / 2) - num / 2f;
		Rectangle pageBounds = e.PageBounds;
		int num3 = (int)((double)pageBounds.Width / 8.5);
		int num4 = (int)((double)pageBounds.Height / 11.0);
		pageBounds.X += (int)((double)num3 * 0.5);
		pageBounds.Width -= (int)((double)num3 * 0.5) * 2;
		pageBounds.Y += (int)((double)num4 * 0.5);
		pageBounds.Height -= (int)((double)num4 * 0.5) * 2;
		float num5 = pageBounds.Top;
		float num6 = num2;
		bool flag = false;
		float num7 = 0f;
		float num8 = 0f;
		bool flag2 = false;
		foreach (cAmmo ammo2 in m_AmmoList)
		{
			if (num5 > (float)pageBounds.Bottom)
			{
				e.HasMorePages = true;
				return;
			}
			if (ammo2.Printed)
			{
				continue;
			}
			ammo2.Printed = true;
			cCaliber.CurrentFirearmType = ammo2.FirearmType;
			string costText;
			SizeF sizeF;
			if (!flag)
			{
				num5 = cPrintObject.PrintReportTitle(m_DataFiles.Preferences.AmmoMinStockFilter ? "Ammunition Shopping List" : "Ammunition List", e, pageBounds);
				if (m_DataFiles.Preferences.TrackInventory)
				{
					costText = m_DataFiles.CostText;
					sizeF = e.Graphics.MeasureString(costText, font);
					e.Graphics.DrawString(costText, font, Brushes.Black, (float)(e.MarginBounds.Left + e.MarginBounds.Width / 2) - sizeF.Width / 2f, num5);
					num5 += sizeF.Height;
				}
				num5 += (float)font.Height;
				flag = true;
				flag2 = false;
			}
			if (!flag2)
			{
				num6 = num2;
				ammoColumns = m_AmmoColumns;
				foreach (cPrintColumn cPrintColumn4 in ammoColumns)
				{
					if (cPrintColumn4.Name.Substring(0, 4) == "Cost")
					{
						sizeF = e.Graphics.MeasureString(cPrintColumn4.Name, font);
						e.Graphics.DrawString(cPrintColumn4.Name, font, Brushes.Black, num6 + cPrintColumn4.Width - sizeF.Width, num5);
					}
					else
					{
						e.Graphics.DrawString(cPrintColumn4.Name, font, Brushes.Black, num6, num5);
					}
					num6 += cPrintColumn4.Width + 10f;
				}
				num6 -= 10f;
				num5 += e.Graphics.MeasureString(m_AmmoColumns[0].Name, font).Height;
				e.Graphics.DrawLine(Pens.Black, num2, num5, num6, num5);
				num6 = num2;
				flag2 = true;
			}
			costText = ammo2.Manufacturer.ToString();
			num6 = num2;
			e.Graphics.DrawString(costText, font2, Brushes.Black, num6, num5);
			num6 += m_AmmoColumns[0].Width + 10f;
			costText = $"{ammo2.PartNumber}";
			sizeF = e.Graphics.MeasureString(costText, font2);
			e.Graphics.DrawString(costText, font2, Brushes.Black, num6, num5);
			num6 += m_AmmoColumns[1].Width + 10f;
			costText = $"{ammo2.Type}";
			sizeF = e.Graphics.MeasureString(costText, font2);
			e.Graphics.DrawString(costText, font2, Brushes.Black, num6, num5);
			num6 += m_AmmoColumns[2].Width + 10f;
			if (ammo2.Reload)
			{
				costText = "Yes";
				sizeF = e.Graphics.MeasureString(costText, font2);
				e.Graphics.DrawString(costText, font2, Brushes.Black, num6 + m_AmmoColumns[3].Width / 2f - sizeF.Width / 2f, num5);
			}
			num6 += m_AmmoColumns[3].Width + 10f;
			costText = $"{ammo2.Caliber:G0}";
			sizeF = e.Graphics.MeasureString(costText, font2);
			e.Graphics.DrawString(costText, font2, Brushes.Black, num6, num5);
			num6 += m_AmmoColumns[4].Width + 10f;
			double minimumStockLevel = ammo2.MinimumStockLevel;
			if (m_DataFiles.Preferences.TrackInventory)
			{
				costText = ((minimumStockLevel == 0.0) ? "-" : $"{minimumStockLevel:G0}");
			}
			else
			{
				costText = "-";
			}
			sizeF = e.Graphics.MeasureString(costText, font2);
			e.Graphics.DrawString(costText, font2, Brushes.Black, num6 + m_AmmoColumns[5].Width / 2f - sizeF.Width / 2f, num5);
			num6 += m_AmmoColumns[5].Width + 20f;
			num7 = num6 - 10f;
			minimumStockLevel = m_DataFiles.SupplyQuantity(ammo2);
			costText = ((minimumStockLevel == 0.0) ? "-" : $"{minimumStockLevel:N0}");
			if (m_DataFiles.Preferences.TrackInventory)
			{
				m_dTotalRounds += minimumStockLevel;
				m_dTotalCost += minimumStockLevel * m_DataFiles.SupplyCostEach(ammo2);
			}
			sizeF = e.Graphics.MeasureString(costText, font2);
			e.Graphics.DrawString(costText, font2, Brushes.Black, num6 + m_AmmoColumns[6].Width / 2f - sizeF.Width / 2f, num5);
			num6 += m_AmmoColumns[6].Width + 10f;
			num8 = num6 - 10f;
			double num9 = 50.0;
			if (ammo2.FirearmType == cFirearm.eFireArmType.Rifle)
			{
				num9 = 20.0;
			}
			if (m_DataFiles.SupplyCostEach(ammo2) > 0.0)
			{
				costText = ((!m_DataFiles.Preferences.TrackInventory || !m_DataFiles.Preferences.AmmoShowCostPerBox) ? $"{m_DataFiles.SupplyCostEach(ammo2) * minimumStockLevel:F2}" : $"{m_DataFiles.SupplyCostEach(ammo2) * num9:F2}/{num9:F0}");
			}
			else
			{
				costText = "-";
			}
			sizeF = e.Graphics.MeasureString(costText, font2);
			e.Graphics.DrawString(costText, font2, Brushes.Black, num6 + m_AmmoColumns[7].Width - sizeF.Width - 10f, num5);
			num6 = num2;
			num5 += sizeF.Height;
		}
		e.HasMorePages = false;
		if ((double)num7 > 0.0 && (double)num8 > 0.0)
		{
			PrintTotals(num5, e, font2, num7, num8);
		}
		ResetPrintedFlag();
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.AmmoListPreviewMaximized = WindowState == FormWindowState.Maximized;
			if (!m_DataFiles.Preferences.AmmoListPreviewMaximized)
			{
				m_DataFiles.Preferences.AmmoListPreviewLocation = Location;
				m_DataFiles.Preferences.AmmoListPreviewSize = ClientSize;
			}
		}
	}

	private void PrintTotals(float nY, PrintPageEventArgs e, Font DataFont, float nQtyX, float nCostX)
	{
		string s = "----------";
		SizeF sizeF = e.Graphics.MeasureString(s, DataFont);
		float num = nQtyX + m_AmmoColumns[6].Width / 2f - sizeF.Width / 2f;
		e.Graphics.DrawString(s, DataFont, Brushes.Black, num, nY);
		num = nCostX + m_AmmoColumns[7].Width;
		e.Graphics.DrawString(s, DataFont, Brushes.Black, num - sizeF.Width, nY);
		nY += (float)DataFont.Height;
		num = nQtyX + m_AmmoColumns[6].Width - sizeF.Width / 2f;
		s = $"{m_dTotalRounds:F0}";
		sizeF = e.Graphics.MeasureString(s, DataFont);
		e.Graphics.DrawString(s, DataFont, Brushes.Black, num, nY);
		s = $"{m_dTotalCost:F2}";
		sizeF = e.Graphics.MeasureString(s, DataFont);
		num = nCostX + m_AmmoColumns[7].Width;
		e.Graphics.DrawString(s, DataFont, Brushes.Black, num - sizeF.Width, nY);
	}

	private void ResetPrintedFlag()
	{
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
		{
			ammo.Printed = false;
		}
	}
}
