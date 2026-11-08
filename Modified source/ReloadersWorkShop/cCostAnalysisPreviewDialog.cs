using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cCostAnalysisPreviewDialog : PrintPreviewDialog
{
	private bool m_fInitialized;

	private cDataFiles m_DataFiles;

	private cCostAnalysisParms m_Parms;

	private cSupplyList m_SupplyList;

	private bool m_fOverviewPrinted;

	private cPrintColumn[] m_BulletColumns = new cPrintColumn[7]
	{
		new cPrintColumn("Bullet"),
		new cPrintColumn("Purchases"),
		new cPrintColumn("Cost"),
		new cPrintColumn("Adjustments"),
		new cPrintColumn("Used"),
		new cPrintColumn("In Stock"),
		new cPrintColumn("Value")
	};

	private cPrintColumn[] m_PowderColumns = new cPrintColumn[7]
	{
		new cPrintColumn("Powder"),
		new cPrintColumn("Purchases"),
		new cPrintColumn("Cost"),
		new cPrintColumn("Adjustments"),
		new cPrintColumn("Used"),
		new cPrintColumn("In Stock"),
		new cPrintColumn("Value")
	};

	private cPrintColumn[] m_PrimerColumns = new cPrintColumn[7]
	{
		new cPrintColumn("Primer"),
		new cPrintColumn("Purchases"),
		new cPrintColumn("Cost"),
		new cPrintColumn("Adjustments"),
		new cPrintColumn("Used"),
		new cPrintColumn("In Stock"),
		new cPrintColumn("Value")
	};

	private cPrintColumn[] m_CaseColumns = new cPrintColumn[7]
	{
		new cPrintColumn("Case"),
		new cPrintColumn("Purchases"),
		new cPrintColumn("Cost"),
		new cPrintColumn("Adjustments"),
		new cPrintColumn("Used"),
		new cPrintColumn("In Stock"),
		new cPrintColumn("Value")
	};

	private cPrintColumn[] m_AmmoColumns = new cPrintColumn[7]
	{
		new cPrintColumn("Ammo"),
		new cPrintColumn("Purchases"),
		new cPrintColumn("Cost"),
		new cPrintColumn("Adjustments"),
		new cPrintColumn("Fired"),
		new cPrintColumn("In Stock"),
		new cPrintColumn("Value")
	};

	public cCostAnalysisPreviewDialog(cDataFiles DataFiles, cCostAnalysisParms Parms)
	{
		m_DataFiles = DataFiles;
		m_Parms = Parms;
		if (m_DataFiles.Preferences.CostAnalysisPreviewMaximized)
		{
			WindowState = FormWindowState.Maximized;
		}
		else
		{
			Location = m_DataFiles.Preferences.CostAnalysisPreviewLocation;
			Size savedSize = m_DataFiles.Preferences.CostAnalysisPreviewSize;
			Rectangle workingArea = Screen.FromPoint(Location).WorkingArea;
			ClientSize = new Size(
				Math.Min(workingArea.Width, Math.Max(800, savedSize.Width)),
				Math.Min(workingArea.Height, Math.Max(700, savedSize.Height)));
		}
		Text = $"{Application.ProductName} Cost Analysis - Print Preview";
		PrintDocument printDocument = new PrintDocument();
		PaperSize paper = SelectReportPaperSize(printDocument.DefaultPageSettings.PaperSize, EnumeratePaperSizes(printDocument.PrinterSettings));
		if (paper != null)
		{
			printDocument.DefaultPageSettings.PaperSize = paper;
		}
		else
		{
			MessageBox.Show("The printer's default paper is too small for the cost analysis, and it does not offer Letter or A4 paper. Change the Windows default printer or its paper size before printing.", "Cost Analysis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}
		printDocument.PrintPage += OnPrintPage;
		Document = printDocument;
		UseAntiAlias = true;
		PrintPreviewControl.AutoZoom = true;
		PopulateSupplyList();
		ResetPrintedFlag();
		m_fInitialized = true;
	}

	private static IEnumerable<PaperSize> EnumeratePaperSizes(PrinterSettings settings)
	{
		foreach (PaperSize paper in settings.PaperSizes)
		{
			yield return paper;
		}
	}

	private static PaperSize SelectReportPaperSize(PaperSize current, IEnumerable<PaperSize> available)
	{
		if (Math.Min(current.Width, current.Height) >= 800 && Math.Max(current.Width, current.Height) >= 1000)
		{
			return current;
		}
		PaperSize a4 = null;
		foreach (PaperSize paper in available)
		{
			if (paper.Kind == PaperKind.Letter)
			{
				return paper;
			}
			if (paper.Kind == PaperKind.A4)
			{
				a4 = paper;
			}
		}
		return a4;
	}

	private float DrawOverview(float nStartY, Rectangle PageRect, PrintPageEventArgs e)
	{
		float num = 0f;
		int num2 = e.MarginBounds.Left - 15;
		if (m_fOverviewPrinted || !m_Parms.Overview)
		{
			return num;
		}
		Font font = new Font("Trebuchet MS", 14f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 8f, FontStyle.Bold);
		Font font3 = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		string s = "Inventory Activity Overview";
		SizeF sizeF = e.Graphics.MeasureString(s, font);
		num += sizeF.Height * 0.5f;
		e.Graphics.DrawString(s, font, Brushes.Black, (float)(e.MarginBounds.Left + e.MarginBounds.Width / 2) - sizeF.Width / 2f, num + nStartY);
		num += sizeF.Height * 1.5f;
		cCostAnalysisSupplyTotals cCostAnalysisSupplyTotals2 = new cCostAnalysisSupplyTotals();
		cCostAnalysisSupplyTotals cCostAnalysisSupplyTotals3 = new cCostAnalysisSupplyTotals();
		cCostAnalysisSupplyTotals cCostAnalysisSupplyTotals4 = new cCostAnalysisSupplyTotals();
		cCostAnalysisSupplyTotals cCostAnalysisSupplyTotals5 = new cCostAnalysisSupplyTotals();
		cCostAnalysisSupplyTotals cCostAnalysisSupplyTotals6 = new cCostAnalysisSupplyTotals();
		cCostAnalysisSupplyTotals cCostAnalysisSupplyTotals7 = new cCostAnalysisSupplyTotals();
		foreach (cSupply supply in m_SupplyList)
		{
			cCostAnalysisSupplyTotals cCostAnalysisSupplyTotals8 = m_Parms.SupplyTotals(supply);
			if (cCostAnalysisSupplyTotals8 == null)
			{
				continue;
			}
			switch (supply.SupplyType)
			{
			case cSupply.eSupplyTypes.Ammo:
				if (supply.Manufacturer.Name == "Batch Editor")
				{
					cCostAnalysisSupplyTotals7 += cCostAnalysisSupplyTotals8;
				}
				else
				{
					cCostAnalysisSupplyTotals6 += cCostAnalysisSupplyTotals8;
				}
				break;
			case cSupply.eSupplyTypes.Bullets:
				cCostAnalysisSupplyTotals2 += cCostAnalysisSupplyTotals8;
				break;
			case cSupply.eSupplyTypes.Cases:
				cCostAnalysisSupplyTotals3 += cCostAnalysisSupplyTotals8;
				break;
			case cSupply.eSupplyTypes.Powder:
				cCostAnalysisSupplyTotals4 += cCostAnalysisSupplyTotals8;
				break;
			case cSupply.eSupplyTypes.Primers:
				cCostAnalysisSupplyTotals5 += cCostAnalysisSupplyTotals8;
				break;
			}
		}
		float num3 = num;
		float num4 = num;
		num2 = e.MarginBounds.Left - 15;
		if (m_Parms.Bullets && cCostAnalysisSupplyTotals2.NumTransactions > 0)
		{
			s = "Bullets";
			sizeF = e.Graphics.MeasureString(s, font2);
			e.Graphics.DrawString(s, font2, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			s = string.Format("{0:G0} activit{1} found matching the search criteria.", cCostAnalysisSupplyTotals2.NumTransactions, (cCostAnalysisSupplyTotals2.NumTransactions != 1) ? "ies" : "y");
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (cCostAnalysisSupplyTotals2.NumInitialStock > 0)
			{
				s = string.Format("{0:G0} {1} in initial stock with a value of {2}{3:F2}.", cCostAnalysisSupplyTotals2.InitialStockQty, (cCostAnalysisSupplyTotals2.InitialStockQty == 1.0) ? "was" : "were", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals2.InitialStockTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals2.NumPurchases > 0)
			{
				s = string.Format("{0:G0} purchase{1} totaling {2:F0} bullets at a cost of {3}{4:F2}.", cCostAnalysisSupplyTotals2.NumPurchases, (cCostAnalysisSupplyTotals2.NumPurchases != 1) ? "s" : "", cCostAnalysisSupplyTotals2.PurchaseQty, m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals2.PurchaseTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals2.NumAdjustments > 0)
			{
				s = string.Format("{0} adjustment{1} ", cCostAnalysisSupplyTotals2.NumAdjustments, (cCostAnalysisSupplyTotals2.NumAdjustments != 1) ? "s" : "");
				s = ((!(cCostAnalysisSupplyTotals2.AdjustmentsQty < 0.0)) ? (s + $"with a net gain of {cCostAnalysisSupplyTotals2.AdjustmentsQty:F0} bullets valued at {m_DataFiles.Preferences.Currency}{cCostAnalysisSupplyTotals2.AdjustmentsTotal:F2}.") : (s + $"with a net loss of {Math.Abs(cCostAnalysisSupplyTotals2.AdjustmentsQty):F0} bullets at a cost of {m_DataFiles.Preferences.Currency}{Math.Abs(cCostAnalysisSupplyTotals2.AdjustmentsTotal):F2}."));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals2.NumUsed > 0)
			{
				s = string.Format("{0:F0} used in {1:G0} batch{2} at a cost of {3}{4:F2}.", Math.Abs(cCostAnalysisSupplyTotals2.UsedQty), cCostAnalysisSupplyTotals2.NumUsed, (cCostAnalysisSupplyTotals2.NumUsed != 1) ? "es" : "", m_DataFiles.Preferences.Currency, Math.Abs(cCostAnalysisSupplyTotals2.UsedTotal));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			num += sizeF.Height / 2f;
			s = string.Format("{0:F0} bullet{1} remain{2} in stock with a value of {3}{4:F2}.", cCostAnalysisSupplyTotals2.InStockQty, (cCostAnalysisSupplyTotals2.InStockQty != 1.0) ? "s" : "", (cCostAnalysisSupplyTotals2.InStockQty == 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals2.InStockTotal);
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (num > num4)
			{
				num4 = num;
			}
			if (num2 == e.MarginBounds.Left - 15)
			{
				num2 = e.MarginBounds.Left + e.MarginBounds.Width / 2;
				num = num3;
			}
			else
			{
				num2 = e.MarginBounds.Left - 15;
				num = num4;
				num3 = num;
			}
		}
		if (m_Parms.Cases && cCostAnalysisSupplyTotals3.NumTransactions > 0)
		{
			s = "Cases";
			sizeF = e.Graphics.MeasureString(s, font2);
			e.Graphics.DrawString(s, font2, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			s = string.Format("{0:G0} activit{1} found matching the search criteria.", cCostAnalysisSupplyTotals3.NumTransactions, (cCostAnalysisSupplyTotals3.NumTransactions != 1) ? "ies" : "y");
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (cCostAnalysisSupplyTotals3.NumInitialStock > 0)
			{
				s = string.Format("{0:G0} {1} in initial stock with a value of {2}{3:F2}.", cCostAnalysisSupplyTotals3.InitialStockQty, (cCostAnalysisSupplyTotals3.InitialStockQty == 1.0) ? "was" : "were", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals3.InitialStockTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals3.NumPurchases > 0)
			{
				s = string.Format("{0:G0} purchase{1} totaling {2:F0} cases at a cost of {3}{4:F2}.", cCostAnalysisSupplyTotals3.NumPurchases, (cCostAnalysisSupplyTotals3.NumPurchases != 1) ? "s" : "", cCostAnalysisSupplyTotals3.PurchaseQty, m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals3.PurchaseTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals3.NumAdjustments > 0)
			{
				s = string.Format("{0} adjustment{1} ", cCostAnalysisSupplyTotals3.NumAdjustments, (cCostAnalysisSupplyTotals3.NumAdjustments != 1) ? "s" : "");
				s = ((!(cCostAnalysisSupplyTotals3.AdjustmentsQty < 0.0)) ? (s + $"with a net gain of {cCostAnalysisSupplyTotals3.AdjustmentsQty:F0} cases valued at {m_DataFiles.Preferences.Currency}{cCostAnalysisSupplyTotals3.AdjustmentsTotal:F2}.") : (s + $"with a net loss of {Math.Abs(cCostAnalysisSupplyTotals3.AdjustmentsQty):F0} cases at a cost of {m_DataFiles.Preferences.Currency}{Math.Abs(cCostAnalysisSupplyTotals3.AdjustmentsTotal):F2}."));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals3.NumUsed > 0)
			{
				s = string.Format("{0:F0} used in {1:G0} batch{2} at a cost of {3}{4:F2}.", Math.Abs(cCostAnalysisSupplyTotals3.UsedQty), cCostAnalysisSupplyTotals3.NumUsed, (cCostAnalysisSupplyTotals3.NumUsed != 1) ? "es" : "", m_DataFiles.Preferences.Currency, Math.Abs(cCostAnalysisSupplyTotals3.UsedTotal));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			num += sizeF.Height / 2f;
			s = string.Format("{0:F0} case{1} remain{2} in stock with a value of {3}{4:F2}.", cCostAnalysisSupplyTotals3.InStockQty, (cCostAnalysisSupplyTotals3.InStockQty != 1.0) ? "s" : "", (cCostAnalysisSupplyTotals3.InStockQty == 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals3.InStockTotal);
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (num > num4)
			{
				num4 = num;
			}
			if (num2 == e.MarginBounds.Left - 15)
			{
				num2 = e.MarginBounds.Left + e.MarginBounds.Width / 2;
				num = num3;
			}
			else
			{
				num2 = e.MarginBounds.Left - 15;
				num = num4;
				num3 = num;
			}
		}
		if (m_Parms.Powder && cCostAnalysisSupplyTotals4.NumTransactions > 0)
		{
			s = "Powder";
			sizeF = e.Graphics.MeasureString(s, font2);
			e.Graphics.DrawString(s, font2, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			s = string.Format("{0:G0} activit{1} found matching the search criteria.", cCostAnalysisSupplyTotals4.NumTransactions, (cCostAnalysisSupplyTotals4.NumTransactions != 1) ? "ies" : "y");
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (cCostAnalysisSupplyTotals4.NumInitialStock > 0)
			{
				s = string.Format("{0:F3} {1}{2} {3} in initial stock with a value of {4}{5:F2}.", cCostAnalysisSupplyTotals4.InitialStockQty, cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (cCostAnalysisSupplyTotals4.InitialStockQty != 1.0) ? "s" : "", (cCostAnalysisSupplyTotals4.InitialStockQty == 1.0) ? "was" : "were", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals4.InitialStockTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals4.NumPurchases > 0)
			{
				s = string.Format(string.Concat("{0:G0} purchase{1} totaling {2:F" + $"{m_DataFiles.Preferences.CanWeightDecimals:G0}", "} {3}{4} at a cost of {5}{6:F2}."), cCostAnalysisSupplyTotals4.NumPurchases, (cCostAnalysisSupplyTotals4.NumPurchases != 1) ? "s" : "", cCostAnalysisSupplyTotals4.PurchaseQty, cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (cCostAnalysisSupplyTotals4.PurchaseQty != 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals4.PurchaseTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals4.NumAdjustments > 0)
			{
				s = string.Format("{0} adjustment{1} ", cCostAnalysisSupplyTotals4.NumAdjustments, (cCostAnalysisSupplyTotals4.NumAdjustments != 1) ? "s" : "");
				s = ((!(cCostAnalysisSupplyTotals3.AdjustmentsQty < 0.0)) ? (s + string.Format("with a net gain of {0:F3} {1}{2} valued at {3}{4:F2}.", cCostAnalysisSupplyTotals4.AdjustmentsQty, cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (cCostAnalysisSupplyTotals4.AdjustmentsQty != 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals4.AdjustmentsTotal)) : (s + string.Format("with a net loss of {0:F3} {1}{2} at a cost of {3}{4:F2}.", Math.Abs(cCostAnalysisSupplyTotals4.AdjustmentsQty), cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (cCostAnalysisSupplyTotals4.AdjustmentsQty != 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, Math.Abs(cCostAnalysisSupplyTotals4.AdjustmentsTotal))));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals4.NumUsed > 0)
			{
				s = string.Format("{0:F3} {1}{2} used in {3:G0} batch{4} at a cost of {5}{6:F2}.", Math.Abs(cCostAnalysisSupplyTotals4.UsedQty), cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (cCostAnalysisSupplyTotals4.UsedQty != 1.0) ? "s" : "", cCostAnalysisSupplyTotals4.NumUsed, ((double)cCostAnalysisSupplyTotals4.NumUsed != 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, Math.Abs(cCostAnalysisSupplyTotals4.UsedTotal));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			num += sizeF.Height / 2f;
			s = string.Format("{0:F3} {1}{2} remain{3} in stock with a value of {4}{5:F2}.", cCostAnalysisSupplyTotals4.InStockQty, cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (cCostAnalysisSupplyTotals4.InitialStockQty != 1.0) ? "s" : "", (cCostAnalysisSupplyTotals4.InStockQty == 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals4.InStockTotal);
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (num > num4)
			{
				num4 = num;
			}
			if (num2 == e.MarginBounds.Left - 15)
			{
				num2 = e.MarginBounds.Left + e.MarginBounds.Width / 2;
				num = num3;
			}
			else
			{
				num2 = e.MarginBounds.Left - 15;
				num = num4;
				num3 = num;
			}
		}
		if (m_Parms.Primers && cCostAnalysisSupplyTotals5.NumTransactions > 0)
		{
			s = "Primers";
			sizeF = e.Graphics.MeasureString(s, font2);
			e.Graphics.DrawString(s, font2, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			s = string.Format("{0:G0} activit{1} found matching the search criteria.", cCostAnalysisSupplyTotals5.NumTransactions, (cCostAnalysisSupplyTotals5.NumTransactions != 1) ? "ies" : "y");
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (cCostAnalysisSupplyTotals5.NumInitialStock > 0)
			{
				s = string.Format("{0:G0} {1} in initial stock with a value of {2}{3:F2}.", cCostAnalysisSupplyTotals5.InitialStockQty, (cCostAnalysisSupplyTotals5.InitialStockQty == 1.0) ? "was" : "were", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals5.InitialStockTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals5.NumPurchases > 0)
			{
				s = string.Format("{0:G0} purchase{1} totaling {2:F0} primers at a cost of {3}{4:F2}.", cCostAnalysisSupplyTotals5.NumPurchases, (cCostAnalysisSupplyTotals5.NumPurchases != 1) ? "s" : "", cCostAnalysisSupplyTotals5.PurchaseQty, m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals5.PurchaseTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals5.NumAdjustments > 0)
			{
				s = string.Format("{0} adjustment{1} ", cCostAnalysisSupplyTotals5.NumAdjustments, (cCostAnalysisSupplyTotals5.NumAdjustments != 1) ? "s" : "");
				s = ((!(cCostAnalysisSupplyTotals5.AdjustmentsQty < 0.0)) ? (s + $"with a net gain of {cCostAnalysisSupplyTotals5.AdjustmentsQty:F0} primers valued at {m_DataFiles.Preferences.Currency}{cCostAnalysisSupplyTotals5.AdjustmentsTotal:F2}.") : (s + $"with a net loss of {Math.Abs(cCostAnalysisSupplyTotals5.AdjustmentsQty):F0} primers at a cost of {m_DataFiles.Preferences.Currency}{Math.Abs(cCostAnalysisSupplyTotals5.AdjustmentsTotal):F2}."));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals5.NumUsed > 0)
			{
				s = string.Format("{0:F0} used in {1:G0} batch{2} at a cost of {3}{4:F2}.", Math.Abs(cCostAnalysisSupplyTotals5.UsedQty), cCostAnalysisSupplyTotals5.NumUsed, (cCostAnalysisSupplyTotals5.NumUsed != 1) ? "es" : "", m_DataFiles.Preferences.Currency, Math.Abs(cCostAnalysisSupplyTotals5.UsedTotal));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			num += sizeF.Height / 2f;
			s = string.Format("{0:F0} primer{1} remain{2} in stock with a value of {3}{4:F2}.", cCostAnalysisSupplyTotals5.InStockQty, (cCostAnalysisSupplyTotals5.InStockQty != 1.0) ? "s" : "", (cCostAnalysisSupplyTotals5.InStockQty == 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals5.InStockTotal);
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (num > num4)
			{
				num4 = num;
			}
			if (num2 == e.MarginBounds.Left - 15)
			{
				num2 = e.MarginBounds.Left + e.MarginBounds.Width / 2;
				num = num3;
			}
			else
			{
				num2 = e.MarginBounds.Left - 15;
				num = num4;
				num3 = num;
			}
		}
		if (m_Parms.Ammo && cCostAnalysisSupplyTotals6.NumTransactions > 0)
		{
			s = "Factory Ammo";
			sizeF = e.Graphics.MeasureString(s, font2);
			e.Graphics.DrawString(s, font2, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			s = string.Format("{0:G0} activit{1} found matching the search criteria.", cCostAnalysisSupplyTotals6.NumTransactions, (cCostAnalysisSupplyTotals6.NumTransactions != 1) ? "ies" : "y");
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (cCostAnalysisSupplyTotals6.NumInitialStock > 0)
			{
				s = string.Format("{0:G0} rounds {1} in initial stock with a value of {2}{3:F2}.", cCostAnalysisSupplyTotals6.InitialStockQty, (cCostAnalysisSupplyTotals6.InitialStockQty == 1.0) ? "was" : "were", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals6.InitialStockTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals6.NumPurchases > 0)
			{
				s = string.Format("{0:G0} purchase{1} totaling {2:F0} rounds at a cost of {3}{4:F2}.", cCostAnalysisSupplyTotals6.NumPurchases, (cCostAnalysisSupplyTotals6.NumPurchases != 1) ? "s" : "", cCostAnalysisSupplyTotals6.PurchaseQty, m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals6.PurchaseTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals6.NumAdjustments > 0)
			{
				s = string.Format("{0} adjustment{1} ", cCostAnalysisSupplyTotals6.NumAdjustments, (cCostAnalysisSupplyTotals6.NumAdjustments != 1) ? "s" : "");
				s = ((!(cCostAnalysisSupplyTotals6.AdjustmentsQty < 0.0)) ? (s + $"with a net gain of {cCostAnalysisSupplyTotals6.AdjustmentsQty:F0} rounds valued at {m_DataFiles.Preferences.Currency}{cCostAnalysisSupplyTotals6.AdjustmentsTotal:F2}.") : (s + $"with a net loss of {Math.Abs(cCostAnalysisSupplyTotals6.AdjustmentsQty):F0} rounds at a cost of {m_DataFiles.Preferences.Currency}{Math.Abs(cCostAnalysisSupplyTotals6.AdjustmentsTotal):F2}."));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals6.NumFired > 0)
			{
				s = string.Format("{0:F0} round{1} fired at a cost of {2}{3:F2}.", cCostAnalysisSupplyTotals6.FiredQty, (cCostAnalysisSupplyTotals6.FiredQty != 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals6.FiredTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals6.NumUsed > 0)
			{
				s = string.Format("{0:F0} used in {1:G0} batch{2} at a cost of {3}{4:F2}.", Math.Abs(cCostAnalysisSupplyTotals6.UsedQty), cCostAnalysisSupplyTotals6.NumUsed, (cCostAnalysisSupplyTotals6.NumUsed != 1) ? "es" : "", m_DataFiles.Preferences.Currency, Math.Abs(cCostAnalysisSupplyTotals6.UsedTotal));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			num += sizeF.Height / 2f;
			s = string.Format("{0:F0} round{1} remain{2} in stock with a value of {3}{4:F2}.", cCostAnalysisSupplyTotals6.InStockQty, (cCostAnalysisSupplyTotals6.InStockQty != 1.0) ? "s" : "", (cCostAnalysisSupplyTotals6.InStockQty == 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals6.InStockTotal);
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (num > num4)
			{
				num4 = num;
			}
			if (num2 == e.MarginBounds.Left - 15)
			{
				num2 = e.MarginBounds.Left + e.MarginBounds.Width / 2;
				num = num3;
			}
			else
			{
				num2 = e.MarginBounds.Left - 15;
				num = num4;
				num3 = num;
			}
		}
		if (m_Parms.Reloads && cCostAnalysisSupplyTotals7.NumTransactions > 0)
		{
			s = "Reloaded Ammo";
			sizeF = e.Graphics.MeasureString(s, font2);
			e.Graphics.DrawString(s, font2, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			s = string.Format("{0:G0} activit{1} found matching the search criteria.", cCostAnalysisSupplyTotals7.NumTransactions, (cCostAnalysisSupplyTotals7.NumTransactions != 1) ? "ies" : "y");
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (cCostAnalysisSupplyTotals7.NumInitialStock > 0)
			{
				s = string.Format("{0:G0} round{1} {2} loaded at a cost of {3}{4:F2}.", cCostAnalysisSupplyTotals7.InitialStockQty, (cCostAnalysisSupplyTotals7.InitialStockQty != 0.0) ? "s" : "", (cCostAnalysisSupplyTotals7.InitialStockQty == 1.0) ? "was" : "were", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals7.InitialStockTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals7.NumPurchases > 0)
			{
				s = string.Format("{0:G0} purchase{1} totaling {2:F0} rounds at a cost of {3}{4:F2}.", cCostAnalysisSupplyTotals7.NumPurchases, (cCostAnalysisSupplyTotals7.NumPurchases != 1) ? "s" : "", cCostAnalysisSupplyTotals7.PurchaseQty, m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals7.PurchaseTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals7.NumAdjustments > 0)
			{
				s = string.Format("{0} adjustment{1} ", cCostAnalysisSupplyTotals7.NumAdjustments, (cCostAnalysisSupplyTotals7.NumAdjustments != 1) ? "s" : "");
				s = ((!(cCostAnalysisSupplyTotals7.AdjustmentsQty < 0.0)) ? (s + $"with a net gain of {cCostAnalysisSupplyTotals7.AdjustmentsQty:F0} rounds valued at {m_DataFiles.Preferences.Currency}{cCostAnalysisSupplyTotals7.AdjustmentsTotal:F2}.") : (s + $"with a net loss of {Math.Abs(cCostAnalysisSupplyTotals7.AdjustmentsQty):F0} rounds at a cost of {m_DataFiles.Preferences.Currency}{Math.Abs(cCostAnalysisSupplyTotals7.AdjustmentsTotal):F2}."));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals7.NumFired > 0)
			{
				s = string.Format("{0:F0} round{1} fired at a cost of {2}{3:F2}.", cCostAnalysisSupplyTotals7.FiredQty, (cCostAnalysisSupplyTotals7.FiredQty != 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals7.FiredTotal);
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			if (cCostAnalysisSupplyTotals7.NumUsed > 0)
			{
				s = string.Format("{0:F0} used in {1:G0} batch{2} at a cost of {3}{4:F2}.", Math.Abs(cCostAnalysisSupplyTotals7.UsedQty), cCostAnalysisSupplyTotals7.NumUsed, (cCostAnalysisSupplyTotals7.NumUsed != 1) ? "es" : "", m_DataFiles.Preferences.Currency, Math.Abs(cCostAnalysisSupplyTotals7.UsedTotal));
				sizeF = e.Graphics.MeasureString(s, font3);
				e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
				num += sizeF.Height;
			}
			num += sizeF.Height / 2f;
			s = string.Format("{0:F0} round{1} remain{2} in stock with a value of {3}{4:F2}.", cCostAnalysisSupplyTotals7.InStockQty, (cCostAnalysisSupplyTotals7.InStockQty != 1.0) ? "s" : "", (cCostAnalysisSupplyTotals7.InStockQty == 1.0) ? "s" : "", m_DataFiles.Preferences.Currency, cCostAnalysisSupplyTotals7.InStockTotal);
			sizeF = e.Graphics.MeasureString(s, font3);
			e.Graphics.DrawString(s, font3, Brushes.Black, num2, num + nStartY);
			num += sizeF.Height * 1.5f;
			if (num > num4)
			{
				num4 = num;
			}
			if (num2 == e.MarginBounds.Left)
			{
				num2 = PageRect.Width / 2;
				num = num3;
			}
			else
			{
				num2 = e.MarginBounds.Left;
				num = num4;
				num3 = num;
			}
		}
		num = num4 + sizeF.Height / 2f;
		m_fOverviewPrinted = true;
		return num;
	}

	protected override void OnMove(EventArgs e)
	{
		base.OnMove(e);
		if (m_fInitialized)
		{
			if (WindowState == FormWindowState.Maximized)
			{
				m_DataFiles.Preferences.CostAnalysisPreviewMaximized = true;
				return;
			}
			m_DataFiles.Preferences.CostAnalysisPreviewLocation = Location;
			m_DataFiles.Preferences.CostAnalysisPreviewMaximized = false;
		}
	}

	private void OnPrintPage(object sender, PrintPageEventArgs e)
	{
		Font font = new Font("Trebuchet MS", 10f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 8f, FontStyle.Bold);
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
		bulletColumns = m_AmmoColumns;
		foreach (cPrintColumn cPrintColumn6 in bulletColumns)
		{
			SizeF sizeF = e.Graphics.MeasureString(cPrintColumn6.Name, font2);
			if (sizeF.Width > cPrintColumn6.Width)
			{
				cPrintColumn6.Width = sizeF.Width;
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
				break;
			}
			case cSupply.eSupplyTypes.Cases:
			{
				SizeF sizeF = e.Graphics.MeasureString((supply as cCase).ToString(), font3);
				if (sizeF.Width > m_CaseColumns[0].Width)
				{
					m_CaseColumns[0].Width = sizeF.Width;
				}
				break;
			}
			case cSupply.eSupplyTypes.Ammo:
			{
				SizeF sizeF = e.Graphics.MeasureString((supply as cAmmo).ToShortString(), font3);
				if (sizeF.Width > m_AmmoColumns[0].Width)
				{
					m_AmmoColumns[0].Width = sizeF.Width;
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
		float num4 = e.MarginBounds.Left;
		float num5 = 0f;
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
				cCostAnalysisSupplyTotals cCostAnalysisSupplyTotals2 = m_Parms.SupplyTotals(supply2);
				string s;
				if (!flag)
				{
					num3 = cPrintObject.PrintReportTitle("Cost Analysis", e, pageBounds);
					s = $"From {m_Parms.StartDate.ToShortDateString()} through {m_Parms.EndDate.ToShortDateString()}";
					SizeF sizeF = e.Graphics.MeasureString(s, font2);
					e.Graphics.DrawString(s, font2, Brushes.Black, (float)(e.MarginBounds.Left + e.MarginBounds.Width / 2) - sizeF.Width / 2f, num3);
					num3 += sizeF.Height;
					s = "";
					if (m_Parms.Manufacturer != null)
					{
						s = $"{m_Parms.Manufacturer.Name} Products Only";
					}
					if (!string.IsNullOrEmpty(m_Parms.Location))
					{
						if (s.Length > 0)
						{
							s += ", ";
						}
						s += $"Purchases from {m_Parms.Location} Only";
					}
					if (s.Length > 0)
					{
						sizeF = e.Graphics.MeasureString(s, font2);
						e.Graphics.DrawString(s, font2, Brushes.Black, (float)(e.MarginBounds.Left + e.MarginBounds.Width / 2) - sizeF.Width / 2f, num3);
						num3 += sizeF.Height;
					}
					s = m_DataFiles.CostText;
					sizeF = e.Graphics.MeasureString(s, font2);
					e.Graphics.DrawString(s, font2, Brushes.Black, (float)(e.MarginBounds.Left + e.MarginBounds.Width / 2) - sizeF.Width / 2f, num3);
					num3 += sizeF.Height;
					flag = true;
					flag2 = false;
				}
				if (m_Parms.Overview && !m_fOverviewPrinted)
				{
					num3 += DrawOverview(num3, pageBounds, e);
				}
				if (!m_Parms.Components)
				{
					e.HasMorePages = false;
					ResetPrintedFlag();
					return;
				}
				float num6 = 0f;
				s = "Unknown!";
				if (!flag2)
				{
					cPrintColumn[] array = null;
					switch (eSupplyTypes)
					{
					case cSupply.eSupplyTypes.Bullets:
						s = "Bullets";
						array = m_BulletColumns;
						break;
					case cSupply.eSupplyTypes.Powder:
						s = "Powder";
						array = m_PowderColumns;
						break;
					case cSupply.eSupplyTypes.Primers:
						s = "Primers";
						array = m_PrimerColumns;
						break;
					case cSupply.eSupplyTypes.Cases:
						s = "Cases";
						array = m_CaseColumns;
						break;
					case cSupply.eSupplyTypes.Ammo:
						s = "Ammo";
						array = m_AmmoColumns;
						break;
					}
					SizeF sizeF = e.Graphics.MeasureString(s, font);
					num6 = 0f;
					bulletColumns = array;
					foreach (cPrintColumn cPrintColumn7 in bulletColumns)
					{
						num6 += cPrintColumn7.Width;
					}
					num6 += (float)(array.Length - 1) * 10f;
					num5 = (float)(e.PageBounds.Width / 2) - num6 / 2f;
					num4 = num5;
					num3 += sizeF.Height * 0.5f;
					e.Graphics.DrawString(s, font, Brushes.Black, num4, num3);
					num3 += sizeF.Height * 1.5f;
					bulletColumns = array;
					foreach (cPrintColumn cPrintColumn8 in bulletColumns)
					{
						e.Graphics.DrawString(cPrintColumn8.Name, font2, Brushes.Black, num4, num3);
						num4 += cPrintColumn8.Width + 10f;
					}
					num3 += e.Graphics.MeasureString(array[0].Name, font2).Height;
					e.Graphics.DrawLine(Pens.Black, num5, num3, num4, num3);
					num4 = num5;
					flag2 = true;
				}
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 0.0;
				double num12 = 0.0;
				switch (eSupplyTypes)
				{
				case cSupply.eSupplyTypes.Bullets:
				{
					cBullet cBullet2 = (cBullet)supply2;
					s = cBullet2.ToString();
					num4 = num5;
					e.Graphics.DrawString(s, font3, Brushes.Black, num4, num3);
					num4 += m_BulletColumns[0].Width + 10f;
					num7 = cCostAnalysisSupplyTotals2.PurchaseQty + cCostAnalysisSupplyTotals2.InitialStockQty;
					s = ((num7 != 0.0) ? $"{num7:F0}" : "-");
					SizeF sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_BulletColumns[1].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_BulletColumns[1].Width + 10f;
					num8 = cCostAnalysisSupplyTotals2.PurchaseTotal + cCostAnalysisSupplyTotals2.InitialStockTotal;
					s = ((num8 != 0.0) ? $"{m_DataFiles.Preferences.Currency}{num8:F2}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_BulletColumns[2].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_BulletColumns[2].Width + 10f;
					num9 = cCostAnalysisSupplyTotals2.AdjustmentsQty;
					s = ((num9 != 0.0) ? $"{num9:F0}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_BulletColumns[3].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_BulletColumns[3].Width + 10f;
					num10 = Math.Abs(cCostAnalysisSupplyTotals2.UsedQty);
					s = ((num10 != 0.0) ? $"{num10:F0}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_BulletColumns[4].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_BulletColumns[4].Width + 10f;
					num11 = m_DataFiles.SupplyQuantity(cBullet2);
					s = $"{num11:F0}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_BulletColumns[5].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_BulletColumns[5].Width + 10f;
					num12 = m_DataFiles.SupplyCostEach(cBullet2) * m_DataFiles.SupplyQuantity(cBullet2);
					s = ((num12 != 0.0) ? $"{m_DataFiles.Preferences.Currency}{num12:F2}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_BulletColumns[6].Width - sizeF.Width, num3);
					num4 = num5;
					num3 += sizeF.Height;
					break;
				}
				case cSupply.eSupplyTypes.Powder:
				{
					s = ((cPowder)supply2).ToString();
					num4 = num5;
					e.Graphics.DrawString(s, font3, Brushes.Black, num4, num3);
					num4 += m_PowderColumns[0].Width + 10f;
					num11 = cCostAnalysisSupplyTotals2.PurchaseQty + cCostAnalysisSupplyTotals2.InitialStockQty;
					string text = "{0:F";
					text += $"{m_DataFiles.Preferences.CanWeightDecimals:G0}";
					text += "} {1}{2}";
					s = ((num11 != 0.0) ? string.Format(text, num11, cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (num11 != 1.0) ? "s" : "") : "-");
					SizeF sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PowderColumns[1].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PowderColumns[1].Width + 10f;
					num8 = cCostAnalysisSupplyTotals2.PurchaseTotal + cCostAnalysisSupplyTotals2.InitialStockTotal;
					s = ((num8 != 0.0) ? $"{m_DataFiles.Preferences.Currency}{num8:F2}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PowderColumns[2].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PowderColumns[2].Width + 10f;
					num9 = Math.Abs(cCostAnalysisSupplyTotals2.AdjustmentsQty);
					s = ((num9 != 0.0) ? string.Format("{0:F3} {1}{2}", num11, cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (num11 != 1.0) ? "s" : "") : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PowderColumns[3].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PowderColumns[3].Width + 10f;
					num10 = Math.Abs(cCostAnalysisSupplyTotals2.UsedQty);
					s = ((num10 != 0.0) ? string.Format("{0:F3} {1}{2}", num10, cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (num11 != 1.0) ? "s" : "") : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PowderColumns[4].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PowderColumns[4].Width + 10f;
					num11 = cDataFiles.StandardToMetric(m_DataFiles.SupplyQuantity(supply2) / 7000.0, cDataFiles.eDataType.CanWeight);
					s = ((num11 != 0.0) ? string.Format("{0:F3} {1}{2}", num11, cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (num11 != 1.0) ? "s" : "") : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PowderColumns[5].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PowderColumns[5].Width + 10f;
					num12 = m_DataFiles.SupplyCostEach(supply2) * m_DataFiles.SupplyQuantity(supply2);
					s = ((num12 != 0.0) ? $"{m_DataFiles.Preferences.Currency}{num12:F2}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PowderColumns[6].Width - sizeF.Width, num3);
					num4 = num5;
					num3 += sizeF.Height;
					break;
				}
				case cSupply.eSupplyTypes.Primers:
				{
					s = ((cPrimer)supply2).ToShortString();
					num4 = num5;
					e.Graphics.DrawString(s, font3, Brushes.Black, num4, num3);
					num4 += m_PrimerColumns[0].Width + 10f;
					num7 = cCostAnalysisSupplyTotals2.PurchaseQty + cCostAnalysisSupplyTotals2.InitialStockQty;
					s = ((num7 != 0.0) ? $"{num7:F0}" : "-");
					SizeF sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PrimerColumns[1].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PrimerColumns[1].Width + 10f;
					num8 = cCostAnalysisSupplyTotals2.PurchaseTotal + cCostAnalysisSupplyTotals2.InitialStockTotal;
					s = ((num8 != 0.0) ? $"{m_DataFiles.Preferences.Currency}{num8:F2}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PrimerColumns[2].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PrimerColumns[2].Width + 10f;
					num9 = cCostAnalysisSupplyTotals2.AdjustmentsQty;
					s = ((num9 != 0.0) ? $"{num9:F0}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PrimerColumns[3].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PrimerColumns[3].Width + 10f;
					num10 = Math.Abs(cCostAnalysisSupplyTotals2.UsedQty);
					s = ((num10 != 0.0) ? $"{num10:F0}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PrimerColumns[4].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_PrimerColumns[4].Width + 10f;
					num11 = m_DataFiles.SupplyQuantity(supply2);
					s = ((num11 != 0.0) ? $"{num11:F0}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PrimerColumns[5].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_BulletColumns[5].Width + 10f;
					num12 = m_DataFiles.SupplyCostEach(supply2) * m_DataFiles.SupplyQuantity(supply2);
					s = ((num12 != 0.0) ? $"{m_DataFiles.Preferences.Currency}{num12:F2}" : "-");
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_PrimerColumns[6].Width - sizeF.Width, num3);
					num4 = num5;
					num3 += sizeF.Height;
					break;
				}
				case cSupply.eSupplyTypes.Cases:
				{
					s = ((cCase)supply2).ToString();
					num4 = num5;
					e.Graphics.DrawString(s, font3, Brushes.Black, num4, num3);
					num4 += m_CaseColumns[0].Width + 10f;
					s = $"{cCostAnalysisSupplyTotals2.PurchaseQty + cCostAnalysisSupplyTotals2.InitialStockQty:F0}";
					SizeF sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_CaseColumns[1].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_CaseColumns[1].Width + 10f;
					s = $"{m_DataFiles.Preferences.Currency}{cCostAnalysisSupplyTotals2.PurchaseTotal + cCostAnalysisSupplyTotals2.InitialStockTotal:F2}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_CaseColumns[2].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_CaseColumns[2].Width + 10f;
					s = $"{cCostAnalysisSupplyTotals2.AdjustmentsQty:F0}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_CaseColumns[3].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_CaseColumns[3].Width + 10f;
					s = $"{Math.Abs(cCostAnalysisSupplyTotals2.UsedQty):F0}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_CaseColumns[4].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_CaseColumns[4].Width + 10f;
					s = $"{m_DataFiles.SupplyQuantity(supply2):F0}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_CaseColumns[5].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_CaseColumns[5].Width + 10f;
					s = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(supply2) * m_DataFiles.SupplyQuantity(supply2):F2}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_CaseColumns[6].Width - sizeF.Width, num3);
					num4 = num5;
					num3 += sizeF.Height;
					break;
				}
				case cSupply.eSupplyTypes.Ammo:
				{
					s = ((cAmmo)supply2).ToShortString();
					num4 = num5;
					e.Graphics.DrawString(s, font3, Brushes.Black, num4, num3);
					num4 += m_AmmoColumns[0].Width + 10f;
					s = $"{cCostAnalysisSupplyTotals2.PurchaseQty + cCostAnalysisSupplyTotals2.InitialStockQty:F0}";
					SizeF sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_AmmoColumns[1].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_AmmoColumns[1].Width + 10f;
					s = $"{m_DataFiles.Preferences.Currency}{cCostAnalysisSupplyTotals2.PurchaseTotal + cCostAnalysisSupplyTotals2.InitialStockTotal:F2}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_AmmoColumns[2].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_AmmoColumns[2].Width + 10f;
					s = $"{cCostAnalysisSupplyTotals2.AdjustmentsQty:F0}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_AmmoColumns[3].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_AmmoColumns[3].Width + 10f;
					s = $"{Math.Abs(cCostAnalysisSupplyTotals2.FiredQty):F0}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_AmmoColumns[4].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_AmmoColumns[4].Width + 10f;
					s = $"{m_DataFiles.SupplyQuantity(supply2):F0}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_AmmoColumns[5].Width / 2f - sizeF.Width / 2f, num3);
					num4 += m_AmmoColumns[5].Width + 10f;
					s = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(supply2) * m_DataFiles.SupplyQuantity(supply2):F2}";
					sizeF = e.Graphics.MeasureString(s, font3);
					e.Graphics.DrawString(s, font3, Brushes.Black, num4 + m_AmmoColumns[6].Width - sizeF.Width, num3);
					num4 = num5;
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
			m_DataFiles.Preferences.CostAnalysisPreviewMaximized = WindowState == FormWindowState.Maximized;
			if (WindowState == FormWindowState.Normal)
			{
				m_DataFiles.Preferences.CostAnalysisPreviewLocation = Location;
				m_DataFiles.Preferences.CostAnalysisPreviewSize = ClientSize;
			}
		}
	}

	private void PopulateSupplyList()
	{
		m_SupplyList = m_Parms.SupplyList();
	}

	private void ResetPrintedFlag()
	{
		m_fOverviewPrinted = false;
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
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
		{
			ammo.Printed = false;
		}
	}
}
