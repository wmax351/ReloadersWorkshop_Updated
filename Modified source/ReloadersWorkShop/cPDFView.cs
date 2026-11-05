using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Syncfusion.Windows.Forms.PdfViewer;
using Syncfusion.Windows.PdfViewer;

namespace ReloadersWorkShop;

public class cPDFView : Form
{
	private string m_strFileName;

	private string m_strCaliber;

	private int m_nPage;

	private IContainer components;

	private PdfViewerControl pdfViewer;

	public string fileName
	{
		get
		{
			return m_strFileName;
		}
		set
		{
			m_strFileName = value;
		}
	}

	public int pageNumber
	{
		get
		{
			return m_nPage;
		}
		set
		{
			m_nPage = value;
		}
	}

	public string caliberName
	{
		get
		{
			return m_strCaliber;
		}
		set
		{
			m_strCaliber = value;
		}
	}

	public cPDFView()
	{
		InitializeComponent();
		Width = pdfViewer.Width + 110;
		Height = 750;
	}

	private void cPDFView_Load(object sender, EventArgs e)
	{
		string startupPath = Application.StartupPath;
		Text = m_strCaliber;
		pdfViewer.ReferencePath = startupPath;
		pdfViewer.ToolbarSettings.OpenButton.IsVisible = false;
		pdfViewer.ToolbarSettings.SaveButton.IsVisible = false;
		pdfViewer.ToolbarSettings.GoToFirstPageButton.IsVisible = false;
		pdfViewer.ToolbarSettings.GoToLastPageButton.IsVisible = false;
		pdfViewer.ToolbarSettings.GoToNextPageButton.IsVisible = false;
		pdfViewer.ToolbarSettings.GoToPreviousPageButton.IsVisible = false;
		pdfViewer.RenderingEngine = PdfRenderingEngine.Pdfium;
		if (Directory.Exists(Path.Combine(startupPath, "Pdfium")))
		{
			pdfViewer.Load(m_strFileName);
			pdfViewer.GoToPageAtIndex(m_nPage);
		}
		else
		{
			MessageBox.Show("Please provide a valid Pdfium path\n" + startupPath, "Invalid reference path");
			Close();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		Syncfusion.Windows.Forms.PdfViewer.MessageBoxSettings messageBoxSettings = new Syncfusion.Windows.Forms.PdfViewer.MessageBoxSettings();
		Syncfusion.Windows.PdfViewer.PdfViewerPrinterSettings pdfViewerPrinterSettings = new Syncfusion.Windows.PdfViewer.PdfViewerPrinterSettings();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReloadersWorkShop.cPDFView));
		Syncfusion.Windows.Forms.PdfViewer.TextSearchSettings textSearchSettings = new Syncfusion.Windows.Forms.PdfViewer.TextSearchSettings();
		this.pdfViewer = new Syncfusion.Windows.Forms.PdfViewer.PdfViewerControl();
		base.SuspendLayout();
		this.pdfViewer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.pdfViewer.CursorMode = Syncfusion.Windows.Forms.PdfViewer.PdfViewerCursorMode.SelectTool;
		this.pdfViewer.EnableContextMenu = true;
		this.pdfViewer.EnableNotificationBar = true;
		this.pdfViewer.HorizontalScrollOffset = 0;
		this.pdfViewer.IsBookmarkEnabled = false;
		this.pdfViewer.IsTextSearchEnabled = true;
		this.pdfViewer.IsTextSelectionEnabled = true;
		this.pdfViewer.Location = new System.Drawing.Point(1, 1);
		messageBoxSettings.EnableNotification = true;
		this.pdfViewer.MessageBoxSettings = messageBoxSettings;
		this.pdfViewer.MinimumZoomPercentage = 50;
		this.pdfViewer.Name = "pdfViewer";
		this.pdfViewer.PageBorderThickness = 1;
		pdfViewerPrinterSettings.PageOrientation = Syncfusion.Windows.PdfViewer.PdfViewerPrintOrientation.Auto;
		pdfViewerPrinterSettings.PageSize = Syncfusion.Windows.PdfViewer.PdfViewerPrintSize.ActualSize;
		pdfViewerPrinterSettings.PrintLocation = (System.Drawing.PointF)resources.GetObject("pdfViewerPrinterSettings1.PrintLocation");
		pdfViewerPrinterSettings.ShowPrintStatusDialog = true;
		this.pdfViewer.PrinterSettings = pdfViewerPrinterSettings;
		this.pdfViewer.ReferencePath = null;
		this.pdfViewer.ScrollDisplacementValue = 0;
		this.pdfViewer.ShowHorizontalScrollBar = true;
		this.pdfViewer.ShowToolBar = true;
		this.pdfViewer.ShowVerticalScrollBar = true;
		this.pdfViewer.Size = new System.Drawing.Size(799, 620);
		this.pdfViewer.SpaceBetweenPages = 8;
		this.pdfViewer.TabIndex = 0;
		this.pdfViewer.Text = "pdfViewerControl1";
		textSearchSettings.CurrentInstanceColor = System.Drawing.Color.FromArgb(127, 255, 171, 64);
		textSearchSettings.HighlightAllInstance = true;
		textSearchSettings.OtherInstanceColor = System.Drawing.Color.FromArgb(127, 254, 255, 0);
		this.pdfViewer.TextSearchSettings = textSearchSettings;
		this.pdfViewer.ThemeName = "Default";
		this.pdfViewer.VerticalScrollOffset = 0;
		this.pdfViewer.VisualStyle = Syncfusion.Windows.Forms.PdfViewer.VisualStyle.Default;
		this.pdfViewer.ZoomMode = Syncfusion.Windows.Forms.PdfViewer.ZoomMode.Default;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(800, 621);
		base.Controls.Add(this.pdfViewer);
		base.Name = "cPDFView";
		this.Text = "cPDFView";
		base.Load += new System.EventHandler(this.cPDFView_Load);
		base.ResumeLayout(false);
	}
}
