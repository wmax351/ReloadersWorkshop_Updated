using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cLoadShoppingListPreviewDialog : PrintPreviewDialog
{
	private bool m_fInitialized;

	private cDataFiles m_DataFiles;

	private cSupplyList m_SupplyList;

	private cPrintColumn[] m_BulletColumns = new cPrintColumn[5]
	{
		new cPrintColumn("Bullet"),
		new cPrintColumn("Diameter"),
		new cPrintColumn("Weight"),
		new cPrintColumn("Qty on Hand"),
		new cPrintColumn("Est. Cost")
	};

	private cPrintColumn[] m_PowderColumns = new cPrintColumn[5]
	{
		new cPrintColumn("Powder"),
		new cPrintColumn("Type"),
		new cPrintColumn("Shape"),
		new cPrintColumn("Qty on Hand"),
		new cPrintColumn("Est. Cost")
	};

	private cPrintColumn[] m_PrimerColumns = new cPrintColumn[5]
	{
		new cPrintColumn("Primer"),
		new cPrintColumn("Size"),
		new cPrintColumn("Magnum"),
		new cPrintColumn("Qty on Hand"),
		new cPrintColumn("Est. Cost")
	};

	private cPrintColumn[] m_CaseColumns = new cPrintColumn[5]
	{
		new cPrintColumn("Manufacturer"),
		new cPrintColumn("Match"),
		new cPrintColumn("Caliber"),
		new cPrintColumn("Qty on Hand"),
		new cPrintColumn("Est. Cost")
	};

	public cLoadShoppingListPreviewDialog(cDataFiles DataFiles)
	{
		m_DataFiles = DataFiles;
		if (m_DataFiles.Preferences.ShoppingListPreviewMaximized)
		{
			WindowState = FormWindowState.Maximized;
		}
		else
		{
			Location = m_DataFiles.Preferences.ShoppingListPreviewLocation;
			ClientSize = m_DataFiles.Preferences.ShoppingListPreviewSize;
		}
		Text = $"{Application.ProductName} Load Shopping List - Print Preview";
		PrintDocument printDocument = new PrintDocument();
		printDocument.PrintPage += OnPrintPage;
		Document = printDocument;
		UseAntiAlias = true;
		m_PowderColumns[3].Name += $" ({cDataFiles.MetricString(cDataFiles.eDataType.CanWeight)}s)";
		m_SupplyList = new cSupplyList();
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			if (load.Checked)
			{
				if (!m_SupplyList.Contains(load.Bullet))
				{
					m_SupplyList.AddSupply(load.Bullet);
				}
				if (!m_SupplyList.Contains(load.Powder))
				{
					m_SupplyList.AddSupply(load.Powder);
				}
				if (!m_SupplyList.Contains(load.Primer))
				{
					m_SupplyList.AddSupply(load.Primer);
				}
				if (!m_SupplyList.Contains(load.Case))
				{
					m_SupplyList.AddSupply(load.Case);
				}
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
		Font font = new Font("Trebuchet MS", 14f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 10f, FontStyle.Bold);
		Font font3 = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		cPrintColumn[] bulletColumns = m_BulletColumns;
		foreach (cPrintColumn cPrintColumn2 in bulletColumns)
		{
			SizeF sizeF = e.Graphics.MeasureString(cPrintColumn2.Name, font2);
			if (sizeF.Width > cPrintColumn2.Width)
			{
				cPrintColumn2.Width = sizeF.Width;
			}
		}
		bulletColumns = m_PowderColumns;
		foreach (cPrintColumn cPrintColumn3 in bulletColumns)
		{
			SizeF sizeF = e.Graphics.MeasureString(cPrintColumn3.Name, font2);
			if (sizeF.Width > cPrintColumn3.Width)
			{
				cPrintColumn3.Width = sizeF.Width;
			}
		}
		bulletColumns = m_CaseColumns;
		foreach (cPrintColumn cPrintColumn4 in bulletColumns)
		{
			SizeF sizeF = e.Graphics.MeasureString(cPrintColumn4.Name, font2);
			if (sizeF.Width > cPrintColumn4.Width)
			{
				cPrintColumn4.Width = sizeF.Width;
			}
		}
		bulletColumns = m_PrimerColumns;
		foreach (cPrintColumn cPrintColumn5 in bulletColumns)
		{
			SizeF sizeF = e.Graphics.MeasureString(cPrintColumn5.Name, font2);
			if (sizeF.Width > cPrintColumn5.Width)
			{
				cPrintColumn5.Width = sizeF.Width;
			}
		}
		foreach (cSupply supply in m_SupplyList)
		{
			switch (supply.SupplyType)
			{
			case cSupply.eSupplyTypes.Bullets:
			{
				SizeF sizeF = e.Graphics.MeasureString((supply as cBullet).ToString(), font3);
				if (sizeF.Width > m_BulletColumns[0].Width)
				{
					m_BulletColumns[0].Width = sizeF.Width;
				}
				break;
			}
			case cSupply.eSupplyTypes.Powder:
			{
				SizeF sizeF = e.Graphics.MeasureString((supply as cPowder).ToString(), font3);
				if (sizeF.Width > m_PowderColumns[0].Width)
				{
					m_PowderColumns[0].Width = sizeF.Width;
				}
				break;
			}
			case cSupply.eSupplyTypes.Primers:
			{
				SizeF sizeF = e.Graphics.MeasureString((supply as cPrimer).ToShortString(), font3);
				if (sizeF.Width > m_PrimerColumns[0].Width)
				{
					m_PrimerColumns[0].Width = sizeF.Width;
				}
				sizeF = e.Graphics.MeasureString((supply as cPrimer).SizeString, font3);
				if (sizeF.Width > m_PrimerColumns[1].Width)
				{
					m_PrimerColumns[1].Width = sizeF.Width;
				}
				sizeF = e.Graphics.MeasureString("0.00/1000", font3);
				if (sizeF.Width > m_PrimerColumns[3].Width)
				{
					m_PrimerColumns[3].Width = sizeF.Width;
				}
				break;
			}
			case cSupply.eSupplyTypes.Cases:
			{
				SizeF sizeF = e.Graphics.MeasureString((supply as cCase).Manufacturer.Name, font3);
				if (sizeF.Width > m_CaseColumns[0].Width)
				{
					m_CaseColumns[0].Width = sizeF.Width;
				}
				sizeF = e.Graphics.MeasureString((supply as cCase).Caliber.ToString(), font3);
				if (sizeF.Width > m_CaseColumns[2].Width)
				{
					m_CaseColumns[2].Width = sizeF.Width;
				}
				break;
			}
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
		bool flag = false;
		for (int j = 0; j < 5; j++)
		{
			cSupply.eSupplyTypes eSupplyTypes = (cSupply.eSupplyTypes)j;
			bool flag2 = false;
			foreach (cSupply supply2 in m_SupplyList)
			{
				if (num3 > (float)pageBounds.Bottom)
				{
					e.HasMorePages = true;
					return;
				}
				if (supply2.Printed || supply2.SupplyType != eSupplyTypes)
				{
					continue;
				}
				supply2.Printed = true;
				if (!flag)
				{
					num3 = cPrintObject.PrintReportTitle("Load Shopping List", e, pageBounds);
					if (m_DataFiles.Preferences.TrackInventory)
					{
						string costText = m_DataFiles.CostText;
						SizeF sizeF = e.Graphics.MeasureString(costText, font2);
						e.Graphics.DrawString(costText, font2, Brushes.Black, (float)(pageBounds.Width / 2) - sizeF.Width / 2f, num3);
						num3 += sizeF.Height;
					}
					num3 += (float)font2.Height;
					flag = true;
					flag2 = false;
				}
				if (!flag2)
				{
					switch (eSupplyTypes)
					{
					case cSupply.eSupplyTypes.Bullets:
					{
						string costText = "Bullets";
						SizeF sizeF = e.Graphics.MeasureString(costText, font);
						num3 += sizeF.Height * 0.5f;
						e.Graphics.DrawString(costText, font, Brushes.Black, num4, num3);
						num3 += sizeF.Height * 1.5f;
						num4 = pageBounds.Left;
						bulletColumns = m_BulletColumns;
						foreach (cPrintColumn cPrintColumn8 in bulletColumns)
						{
							e.Graphics.DrawString(cPrintColumn8.Name, font2, Brushes.Black, num4, num3);
							num4 += cPrintColumn8.Width + 20f;
						}
						num3 += e.Graphics.MeasureString(m_BulletColumns[0].Name, font2).Height;
						e.Graphics.DrawLine(Pens.Black, pageBounds.Left, num3, num4, num3);
						num4 = pageBounds.Left;
						break;
					}
					case cSupply.eSupplyTypes.Powder:
					{
						string costText = "Powder";
						SizeF sizeF = e.Graphics.MeasureString(costText, font);
						num3 += sizeF.Height * 0.5f;
						e.Graphics.DrawString(costText, font, Brushes.Black, num4, num3);
						num3 += sizeF.Height * 1.5f;
						num4 = pageBounds.Left;
						bulletColumns = m_PowderColumns;
						foreach (cPrintColumn cPrintColumn7 in bulletColumns)
						{
							e.Graphics.DrawString(cPrintColumn7.Name, font2, Brushes.Black, num4, num3);
							num4 += cPrintColumn7.Width + 20f;
						}
						num3 += e.Graphics.MeasureString(m_PowderColumns[0].Name, font2).Height;
						e.Graphics.DrawLine(Pens.Black, pageBounds.Left, num3, num4, num3);
						num4 = pageBounds.Left;
						break;
					}
					case cSupply.eSupplyTypes.Primers:
					{
						string costText = "Primers";
						SizeF sizeF = e.Graphics.MeasureString(costText, font);
						num3 += sizeF.Height * 0.5f;
						e.Graphics.DrawString(costText, font, Brushes.Black, num4, num3);
						num3 += sizeF.Height * 1.5f;
						num4 = pageBounds.Left;
						bulletColumns = m_PrimerColumns;
						foreach (cPrintColumn cPrintColumn9 in bulletColumns)
						{
							e.Graphics.DrawString(cPrintColumn9.Name, font2, Brushes.Black, num4, num3);
							num4 += cPrintColumn9.Width + 20f;
						}
						num3 += e.Graphics.MeasureString(m_PrimerColumns[0].Name, font2).Height;
						e.Graphics.DrawLine(Pens.Black, pageBounds.Left, num3, num4, num3);
						num4 = pageBounds.Left;
						break;
					}
					case cSupply.eSupplyTypes.Cases:
					{
						string costText = "Cases";
						SizeF sizeF = e.Graphics.MeasureString(costText, font);
						num3 += sizeF.Height * 0.5f;
						e.Graphics.DrawString(costText, font, Brushes.Black, num4, num3);
						num3 += sizeF.Height * 1.5f;
						num4 = pageBounds.Left;
						bulletColumns = m_CaseColumns;
						foreach (cPrintColumn cPrintColumn6 in bulletColumns)
						{
							e.Graphics.DrawString(cPrintColumn6.Name, font2, Brushes.Black, num4, num3);
							num4 += cPrintColumn6.Width + 20f;
						}
						num3 += e.Graphics.MeasureString(m_CaseColumns[0].Name, font2).Height;
						e.Graphics.DrawLine(Pens.Black, pageBounds.Left, num3, num4, num3);
						num4 = pageBounds.Left;
						break;
					}
					}
					flag2 = true;
				}
				switch (eSupplyTypes)
				{
				case cSupply.eSupplyTypes.Bullets:
				{
					cBullet cBullet2 = (cBullet)supply2;
					string costText = cBullet2.ToString();
					num4 = pageBounds.Left;
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4, num3);
					num4 += m_BulletColumns[0].Width + 20f;
					costText = $"{cBullet2.Diameter:F3}";
					SizeF sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_BulletColumns[1].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_BulletColumns[1].Width + 20f;
					costText = $"{cBullet2.Weight:G0}";
					sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_BulletColumns[2].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_BulletColumns[2].Width + 20f;
					double num5 = m_DataFiles.SupplyQuantity(supply2);
					if (m_DataFiles.Preferences.TrackInventory)
					{
						costText = ((num5 == 0.0) ? "-" : $"{num5:G0}");
					}
					else
					{
						costText = "-";
					}
					sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_BulletColumns[3].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_BulletColumns[3].Width + 20f;
					costText = ((num5 == 0.0) ? "-" : $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(supply2) * 100.0:F2}/100");
					sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_BulletColumns[4].Width - sizeF.Width, num3);
					num4 = pageBounds.Left;
					num3 += sizeF.Height;
					break;
				}
				case cSupply.eSupplyTypes.Powder:
				{
					cPowder cPowder2 = (cPowder)supply2;
					string costText = cPowder2.ToString();
					num4 = pageBounds.Left;
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4, num3);
					num4 += m_PowderColumns[0].Width + 20f;
					costText = cPowder2.FirearmType.ToString();
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4, num3);
					num4 += m_PowderColumns[1].Width + 20f;
					costText = cPowder2.Shape.ToString();
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4, num3);
					num4 += m_PowderColumns[2].Width + 20f;
					double num5 = cDataFiles.StandardToMetric(m_DataFiles.SupplyQuantity(cPowder2) / 7000.0, cDataFiles.eDataType.CanWeight);
					if (m_DataFiles.Preferences.TrackInventory)
					{
						costText = ((num5 == 0.0) ? "-" : $"{num5:F3}");
					}
					else
					{
						costText = "-";
					}
					SizeF sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_PowderColumns[3].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PowderColumns[3].Width + 20f;
					costText = ((num5 == 0.0) ? "-" : $"{m_DataFiles.Preferences.Currency}{cDataFiles.StandardToMetric(m_DataFiles.SupplyCostEach(cPowder2) * 7000.0, cDataFiles.eDataType.CanWeight):F2}/{cDataFiles.MetricString(cDataFiles.eDataType.CanWeight)}");
					sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_PowderColumns[4].Width - sizeF.Width, num3);
					num4 = pageBounds.Left;
					num3 += sizeF.Height;
					break;
				}
				case cSupply.eSupplyTypes.Primers:
				{
					cPrimer cPrimer2 = (cPrimer)supply2;
					string costText = cPrimer2.ToShortString();
					num4 = pageBounds.Left;
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4, num3);
					num4 += m_PrimerColumns[0].Width + 20f;
					costText = cPrimer2.Size.ToString();
					SizeF sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4, num3);
					num4 += m_PrimerColumns[1].Width + 20f;
					costText = (cPrimer2.Magnum ? "Yes" : "No");
					sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_PrimerColumns[2].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PrimerColumns[2].Width + 20f;
					double num5 = m_DataFiles.SupplyQuantity(supply2);
					if (m_DataFiles.Preferences.TrackInventory)
					{
						costText = ((num5 == 0.0) ? "-" : $"{num5:G0}");
					}
					else
					{
						costText = "-";
					}
					sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_PrimerColumns[3].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PrimerColumns[3].Width + 20f;
					costText = ((num5 == 0.0) ? "-" : $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(supply2) * 1000.0:F2}/1000");
					sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_PrimerColumns[4].Width - sizeF.Width, num3);
					num4 = pageBounds.Left;
					num3 += sizeF.Height;
					break;
				}
				case cSupply.eSupplyTypes.Cases:
				{
					cCase cCase2 = (cCase)supply2;
					string costText = cCase2.Manufacturer.ToString();
					num4 = pageBounds.Left;
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4, num3);
					num4 += m_CaseColumns[0].Width + 20f;
					costText = "Y";
					SizeF sizeF = e.Graphics.MeasureString(costText, font3);
					if (cCase2.Match)
					{
						e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_CaseColumns[1].Width / 2f - sizeF.Width / 2f, num3);
					}
					num4 += m_CaseColumns[1].Width + 20f;
					costText = cCase2.Caliber.ToString();
					sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4, num3);
					num4 += m_CaseColumns[2].Width + 20f;
					double num5 = m_DataFiles.SupplyQuantity(supply2);
					if (m_DataFiles.Preferences.TrackInventory)
					{
						costText = ((num5 == 0.0) ? "-" : $"{num5:G0}");
					}
					else
					{
						costText = "-";
					}
					sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_CaseColumns[3].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_CaseColumns[3].Width + 20f;
					costText = ((num5 == 0.0) ? "-" : $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(supply2) * 100.0:F2}/100");
					sizeF = e.Graphics.MeasureString(costText, font3);
					e.Graphics.DrawString(costText, font3, Brushes.Black, num4 + m_CaseColumns[4].Width - sizeF.Width, num3);
					num4 = pageBounds.Left;
					num3 += sizeF.Height;
					break;
				}
				}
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
			m_DataFiles.Preferences.ShoppingListPreviewMaximized = WindowState == FormWindowState.Maximized;
			if (!m_DataFiles.Preferences.ShoppingListPreviewMaximized)
			{
				m_DataFiles.Preferences.ShoppingListPreviewLocation = Location;
				m_DataFiles.Preferences.ShoppingListPreviewSize = ClientSize;
			}
		}
	}

	private void ResetPrintedFlag()
	{
		foreach (cBullet bullet in m_DataFiles.BulletList)
		{
			bullet.Printed = false;
		}
		foreach (cCase @case in m_DataFiles.CaseList)
		{
			@case.Printed = false;
		}
		foreach (cPowder powder in m_DataFiles.PowderList)
		{
			powder.Printed = false;
		}
		foreach (cPrimer primer in m_DataFiles.PrimerList)
		{
			primer.Printed = false;
		}
	}
}
