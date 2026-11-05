using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Properties;
using WIA;

namespace ReloadersWorkShop;

public class cTargetCalculatorForm : Form
{
	private enum eMode
	{
		LoadTarget,
		Calibrate,
		AimPoint,
		MarkShots,
		Zoom
	}

	private const int cm_nMaxWidth = 984;

	private const int cm_nMaxHeight = 519;

	private bool m_fInitialized;

	private bool m_fChanged;

	private bool m_fBatchTest;

	private eMode m_eMode;

	private cDataFiles m_DataFiles;

	private cBatchTest m_BatchTest;

	private string m_strFileName = "";

	private cTarget m_Target;

	private bool m_fMouseDown;

	private Bitmap m_TargetImage;

	private Bitmap m_ScaleBar;

	private Bitmap m_AimPoint;

	private Bitmap m_AimPointOffset;

	private Point m_ZoomStart = new Point(0, 0);

	private Point m_ZoomEnd = new Point(0, 0);

	private int m_nRightCount;

	private string m_strFolder;

	private Bitmap m_MousePointer;

	private IContainer components;

	private Button FormCancelButton;

	private Button OKButton;

	private MenuStrip TargetCalculatorMenuStrip;

	private ToolStripMenuItem fileToolStripMenuItem;

	private ToolStripMenuItem FileNewMenuItem;

	private ToolStripMenuItem FileOpenMenuItem;

	private ToolStripMenuItem FileSaveMenuItem;

	private ToolStripMenuItem FileSaveAsMenuItem;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripMenuItem FileOpenTargetImageMenuItem;

	private Label NumShotsLabel;

	private Label label1;

	private cIntegerValueTextBox RangeTextBox;

	private Label TotalShotsLabel;

	private GroupBox OutputGroupBox;

	private Label RangeMeasurementLabel;

	private Label MOALabel;

	private Label label5;

	private Label GroupSizeLabel;

	private Label label2;

	private Label ModeLabel;

	private Label label3;

	private ComboBox CaliberCombo;

	private Label label4;

	private GroupBox groupBox1;

	private PictureBox TargetImageBox;

	private Label BulletDiameterLabel;

	private Label MilsLabel;

	private Label label7;

	private Label OffsetLabel;

	private Label label8;

	private CheckBox ShowScaleCheckBox;

	private ToolStripMenuItem editToolStripMenuItem;

	private ToolStripMenuItem EditUndoMenuItem;

	private CheckBox ShowAimPointCheckBox;

	private CheckBox ShowOffsetCheckBox;

	private ToolStripSeparator toolStripSeparator2;

	private ToolStripMenuItem EditPreferencesMenuItem;

	private CheckBox ShowExtremesCheckBox;

	private CheckBox ShowGroupBoxCheckBox;

	private ToolStripMenuItem EditDetailsMenuItem;

	private CheckBox ShowShotNumCheckBox;

	private ToolStripMenuItem FilePrintMenuItem;

	private ToolStripSeparator toolStripSeparator3;

	private Label GroupBoxLabel;

	private Label label9;

	private ToolStripMenuItem FileSaveTargetImageMenuItem;

	private ToolStripMenuItem FileScanTargetImageMenuItem;

	private ToolStripMenuItem imageToolStripMenuItem;

	private ToolStripMenuItem ImageRotateMenuItem;

	private ToolStripMenuItem ImageRotateRightMenuItem;

	private ToolStripMenuItem ImageRotateLeftMenuItem;

	private ToolStripMenuItem ImageFlipMenuItem;

	private ToolStripMenuItem helpToolStripMenuItem;

	private ToolStripMenuItem VideoTutorialsMenuItem;

	private ToolStripMenuItem HelpVideoTargetCalculatorMenuItem;

	private ToolStripMenuItem HelpVideoScanningTargetsMenuItem;

	private ToolStripSeparator toolStripSeparator4;

	private ToolStripMenuItem HelpAboutMenuItem;

	private ToolStripMenuItem ImageZoomMenuItem;

	private ToolStripMenuItem HelpVideoManipulatingMenuItem;

	private double GroupSize => m_Target.GroupSize;

	public cTarget Target => m_Target;

	public cTargetCalculatorForm(cDataFiles DataFiles)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fBatchTest = false;
		Initialize();
	}

	public cTargetCalculatorForm(cDataFiles DataFiles, cBatchTest BatchTest = null)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_BatchTest = BatchTest;
		Initialize();
	}

	private Bitmap CreateAimPointBitmap()
	{
		return CreateAimPointBitmap(m_Target.AimPointColor);
	}

	private Bitmap CreateAimPointOffsetBitmap()
	{
		return CreateAimPointBitmap(m_Target.OffsetColor);
	}

	private Bitmap CreateAimPointBitmap(Color AimPointColor)
	{
		if (m_Target.AimPoint == Point.Empty)
		{
			return null;
		}
		Bitmap bitmap = new Bitmap((int)((double)m_Target.PixelsPerInch * 0.75), (int)((double)m_Target.PixelsPerInch * 0.75));
		Pen pen = new Pen(AimPointColor, 3f);
		Graphics graphics = Graphics.FromImage(bitmap);
		int num = bitmap.Width / 2;
		int x = num;
		int num2 = m_Target.PixelsPerInch / 8;
		int num3 = num2 + m_Target.PixelsPerInch / 8;
		graphics.DrawLine(pen, num, num2, x, num3);
		num2 = num3 + m_Target.PixelsPerInch / 4;
		num3 = num2 + m_Target.PixelsPerInch / 8;
		graphics.DrawLine(pen, num, num2, x, num3);
		num = m_Target.PixelsPerInch / 8;
		x = num + m_Target.PixelsPerInch / 8;
		num2 = bitmap.Height / 2;
		num3 = num2;
		graphics.DrawLine(pen, num, num2, x, num3);
		num = x + m_Target.PixelsPerInch / 4;
		x = num + m_Target.PixelsPerInch / 8;
		graphics.DrawLine(pen, num, num2, x, num3);
		graphics.DrawLine(pen, bitmap.Width / 2 - m_Target.PixelsPerInch / 16, bitmap.Height / 2, bitmap.Width / 2 + m_Target.PixelsPerInch / 16, bitmap.Height / 2);
		graphics.DrawLine(pen, bitmap.Width / 2, bitmap.Height / 2 - m_Target.PixelsPerInch / 16, bitmap.Width / 2, bitmap.Height / 2 + m_Target.PixelsPerInch / 16);
		return bitmap;
	}

	private Bitmap CreateReticleBitmap()
	{
		if (m_Target.PixelsPerInch < 7)
		{
			return null;
		}
		Bitmap bitmap = new Bitmap(m_Target.PixelsPerInch, m_Target.PixelsPerInch, PixelFormat.Format32bppArgb);
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.FillRectangle(Brushes.AliceBlue, 0, 0, m_Target.PixelsPerInch, m_Target.PixelsPerInch);
		GraphicsUnit pageUnit = GraphicsUnit.Pixel;
		RectangleF bounds = bitmap.GetBounds(ref pageUnit);
		bounds.Width -= 3f;
		bounds.Height -= 3f;
		Pen pen = new Pen(m_Target.m_ReticleColor, 2f);
		graphics.DrawEllipse(pen, bounds);
		int num = bitmap.Width / 2;
		int num2 = 0;
		int x = num;
		int y = bitmap.Height;
		Pen pen2 = new Pen(m_Target.m_ReticleColor, 1f);
		graphics.DrawLine(pen2, num, num2, x, y);
		y = num2 + (int)((double)m_Target.PixelsPerInch * 0.35);
		graphics.DrawLine(pen, num, num2, x, y);
		num2 = y + (int)((double)m_Target.PixelsPerInch * 0.3);
		y = bitmap.Height;
		graphics.DrawLine(pen, num, num2, x, y);
		num = 3;
		num2 = bitmap.Height / 2;
		x = num + bitmap.Width;
		y = num2;
		graphics.DrawLine(pen2, num, num2, x, y);
		x = (int)((double)m_Target.PixelsPerInch * 0.35);
		graphics.DrawLine(pen, num, num2, x, y);
		num = x + (int)((double)m_Target.PixelsPerInch * 0.3);
		x = bitmap.Width;
		graphics.DrawLine(pen, num, num2, x, y);
		bitmap.MakeTransparent(Color.AliceBlue);
		return bitmap;
	}

	private Bitmap CreateScaleBar()
	{
		if (!m_Target.Calibrated)
		{
			return null;
		}
		Font font = new Font(SystemFonts.DefaultFont, FontStyle.Bold);
		Bitmap bitmap = new Bitmap(m_TargetImage.Width, (int)((double)font.Height * 4.5));
		Graphics graphics = Graphics.FromImage(bitmap);
		SolidBrush brush = new SolidBrush(m_Target.ScaleBackcolor);
		SolidBrush brush2 = new SolidBrush(m_Target.ScaleForecolor);
		graphics.FillRectangle(brush, 0, 0, bitmap.Width, bitmap.Height);
		int num = bitmap.Height;
		cDataFiles.MetricString(cDataFiles.eDataType.GroupSize);
		SizeF sizeF = graphics.MeasureString("MMM", font);
		SizeF sizeF2 = graphics.MeasureString(cDataFiles.MetricString(cDataFiles.eDataType.GroupSize), font);
		graphics.DrawString(cDataFiles.MetricString(cDataFiles.eDataType.GroupSize), font, brush2, (int)(sizeF.Width / 2f) - (int)(sizeF2.Width / 2f), bitmap.Height / 2);
		if (m_DataFiles.Preferences.MetricGroups)
		{
			int num2 = bitmap.Width / (m_Target.PixelsPerCentimeter / 10);
			for (int i = 0; i <= num2; i++)
			{
				int num3 = (int)sizeF.Width + i * (m_Target.PixelsPerCentimeter / 10);
				int num4 = num - font.Height;
				if (i % 10 == 0)
				{
					num4 -= font.Height * 2;
					graphics.DrawLine(Pens.Black, num3, num, num3, num4);
					num4 -= font.Height;
					string s = $"{i / 10:G0}";
					graphics.DrawString(s, font, brush2, (float)num3 - graphics.MeasureString(s, font).Width / 2f, num4);
				}
				else
				{
					graphics.DrawLine(Pens.Black, num3, num, num3, num4);
				}
			}
		}
		else
		{
			int num5 = bitmap.Width / (m_Target.PixelsPerInch / 4);
			for (int j = 0; j <= num5; j++)
			{
				int num6 = (int)sizeF.Width + j * (m_Target.PixelsPerInch / 4);
				int num7 = num - font.Height;
				if (j % 4 == 0)
				{
					num7 -= font.Height * 2;
					graphics.DrawLine(Pens.Black, num6, num, num6, num7);
					num7 -= font.Height;
					string s2 = $"{j / 4:G0}";
					graphics.DrawString(s2, font, brush2, (float)num6 - graphics.MeasureString(s2, font).Width / 2f, num7);
				}
				else if (j % 2 == 0)
				{
					num7 -= font.Height;
					graphics.DrawLine(Pens.Black, num6, num, num6, num7);
				}
				else
				{
					graphics.DrawLine(Pens.Black, num6, num, num6, num7);
				}
			}
		}
		return bitmap;
	}

	private Bitmap CreateShotBitmap(bool fPointer = false)
	{
		if (m_Target.AimPoint == Point.Empty)
		{
			return null;
		}
		if (m_Target.BulletPixels == 0 || m_Target.BulletDiameter < 0.017)
		{
			return null;
		}
		Bitmap bitmap = new Bitmap(m_Target.BulletPixels, m_Target.BulletPixels);
		Graphics graphics = Graphics.FromImage(bitmap);
		GraphicsUnit pageUnit = GraphicsUnit.Pixel;
		RectangleF bounds = bitmap.GetBounds(ref pageUnit);
		bounds.Width--;
		bounds.Height--;
		if (!fPointer && ShowShotNumCheckBox.Checked)
		{
			SolidBrush brush = new SolidBrush(m_Target.ShotColor);
			Pen pen = new Pen(m_Target.ShotForecolor, 2f);
			graphics.FillEllipse(brush, bounds);
			graphics.DrawEllipse(pen, bounds);
		}
		else
		{
			Pen pen2 = new Pen(m_Target.ShotColor, 1f);
			Pen pen3 = new Pen(m_Target.ShotColor, 2f);
			graphics.DrawEllipse(pen3, bounds);
			int num = bitmap.Width / 2;
			int num2 = bitmap.Height / 4;
			int x = num;
			int y = num2 + bitmap.Height / 2;
			graphics.DrawLine(pen2, num, num2, x, y);
			num = bitmap.Width / 4;
			num2 = bitmap.Height / 2;
			x = num + bitmap.Width / 2;
			y = num2;
			graphics.DrawLine(pen2, num, num2, x, y);
		}
		return bitmap;
	}

	private void FitImage()
	{
		if (m_TargetImage == null)
		{
			return;
		}
		int num = ModeLabel.Location.Y + ModeLabel.Height + 20;
		double num2 = ClientRectangle.Height - num - OKButton.Height - 40;
		double num3 = num2 / 9.0 * 16.0;
		double num4 = num2;
		double num5 = num3;
		if (num5 > (double)(ClientRectangle.Width - 24))
		{
			num5 = ClientRectangle.Width - 24;
			num4 = num5 / 16.0 * 9.0;
		}
		if (m_TargetImage != null)
		{
			num5 = m_TargetImage.Width;
			num4 = m_TargetImage.Height;
			if (num5 > 984.0 || num4 > 519.0)
			{
				TargetImageBox.SizeMode = PictureBoxSizeMode.StretchImage;
				if (num5 > 984.0)
				{
					num4 /= num5;
					num5 = 984.0;
					num4 *= num5;
					if (num4 > 519.0)
					{
						num5 /= num4;
						num4 = 519.0;
						num5 *= num4;
					}
				}
				else
				{
					num5 /= num4;
					num4 = 519.0;
					num5 *= num4;
					if (num5 > 984.0)
					{
						num4 /= num5;
						num5 = 984.0;
						num4 *= num5;
					}
				}
			}
			else
			{
				TargetImageBox.SizeMode = PictureBoxSizeMode.Normal;
			}
		}
		TargetImageBox.Size = new Size((int)num5, (int)num4);
		TargetImageBox.Location = new Point(ClientRectangle.Width / 2 - TargetImageBox.Width / 2, num + (int)(num2 / 2.0) - TargetImageBox.Height / 2);
		TargetImageBox.Image = m_TargetImage;
	}

	private Bitmap GetNewTargetImage()
	{
		int num = ModeLabel.Location.Y + ModeLabel.Height + 20;
		double num2 = ClientRectangle.Height - num - OKButton.Height - 40;
		double num3 = num2 / 9.0 * 16.0;
		double num4 = num2;
		double num5 = num3;
		if (num5 > (double)(ClientRectangle.Width - 24))
		{
			num5 = ClientRectangle.Width - 24;
			num4 = num5 / 16.0 * 9.0;
		}
		if (m_Target.Image != null)
		{
			num5 = m_Target.Image.Width;
			num4 = m_Target.Image.Height;
			if (num5 > 984.0 || num4 > 519.0)
			{
				if (num5 > 984.0)
				{
					num4 /= num5;
					num5 = 984.0;
					num4 *= num5;
					if (num4 > 519.0)
					{
						num5 /= num4;
						num4 = 519.0;
						num5 *= num4;
					}
				}
				else
				{
					num5 /= num4;
					num4 = 519.0;
					num5 *= num4;
					if (num5 > 984.0)
					{
						num4 /= num5;
						num5 = 984.0;
						num4 *= num5;
					}
				}
			}
		}
		Bitmap bitmap = new Bitmap((int)num5, (int)num4);
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.DrawImage(m_Target.Image, 0, 0, bitmap.Width, bitmap.Height);
		return bitmap;
	}

	private string GetUniqueFileName()
	{
		string text = m_Target.SuggestedFileName;
		int num = 1;
		while (File.Exists(Path.Combine(m_strFolder, text)))
		{
			text = $"{m_Target.SuggestedFileName} ({num})";
			num++;
		}
		return text;
	}

	private Rectangle GetZoomRectangle()
	{
		Rectangle result = default;
		if (m_ZoomStart.X <= m_ZoomEnd.X)
		{
			result.X = m_ZoomStart.X;
			result.Width = Math.Abs(m_ZoomEnd.X - m_ZoomStart.X);
		}
		else
		{
			result.X = m_ZoomEnd.X;
			result.Width = Math.Abs(m_ZoomStart.X - m_ZoomEnd.X);
		}
		if (m_ZoomStart.Y <= m_ZoomEnd.Y)
		{
			result.Y = m_ZoomStart.Y;
			result.Height = Math.Abs(m_ZoomEnd.Y - m_ZoomStart.Y);
		}
		else
		{
			result.Y = m_ZoomEnd.Y;
			result.Height = Math.Abs(m_ZoomStart.Y - m_ZoomEnd.Y);
		}
		return result;
	}

	private void Initialize()
	{
		VerifyTargetFolder();
		m_Target = new cTarget(m_DataFiles);
		if (m_BatchTest != null)
		{
			SetBatchTestInfo();
		}
		m_fBatchTest = m_BatchTest != null;
		if (!m_fInitialized)
		{
			FileNewMenuItem.Click += OnFileNew;
			FileOpenMenuItem.Click += OnFileOpen;
			FileOpenTargetImageMenuItem.Click += OnFileOpenTargetImage;
			FilePrintMenuItem.Click += OnFilePrint;
			FileSaveAsMenuItem.Click += OnFileSaveAs;
			FileSaveMenuItem.Click += OnFileSave;
			FileSaveTargetImageMenuItem.Click += OnFileSaveTargetImage;
			FileScanTargetImageMenuItem.Click += OnFileScanTargetImage;
			EditDetailsMenuItem.Click += OnEditDetails;
			EditPreferencesMenuItem.Click += OnEditPreferences;
			EditUndoMenuItem.Click += OnEditUndo;
			ImageRotateRightMenuItem.Click += OnRotateRight;
			ImageRotateLeftMenuItem.Click += OnRotateLeft;
			ImageFlipMenuItem.Click += OnFlip;
			ImageZoomMenuItem.Click += OnZoom;
			HelpAboutMenuItem.Click += OnHelpAboutClicked;
			HelpVideoTargetCalculatorMenuItem.Click += OnHelpVideoClicked;
			HelpVideoScanningTargetsMenuItem.Click += OnHelpVideoClicked;
			HelpVideoManipulatingMenuItem.Click += OnHelpVideoClicked;
			CaliberCombo.SelectedIndexChanged += OnCaliberSelected;
			RangeTextBox.TextChanged += OnRangeChanged;
			TargetImageBox.MouseDown += OnTargetMouseDown;
			TargetImageBox.MouseUp += OnTargetMouseUp;
			TargetImageBox.MouseMove += OnTargetMouseMove;
			ShowAimPointCheckBox.Click += OnShowButtonClicked;
			ShowOffsetCheckBox.Click += OnShowButtonClicked;
			ShowScaleCheckBox.Click += OnShowButtonClicked;
			ShowExtremesCheckBox.Click += OnShowButtonClicked;
			ShowGroupBoxCheckBox.Click += OnShowButtonClicked;
			ShowShotNumCheckBox.Click += OnShowButtonClicked;
			OKButton.Click += OnOKClicked;
			FormClosing += OnFormClosing;
			SetClientSizeCore(OutputGroupBox.Location.X + OutputGroupBox.Width + 10, FormCancelButton.Location.Y + FormCancelButton.Height + 20);
		}
		ShowAimPointCheckBox.Checked = m_DataFiles.Preferences.TargetShowAimPoint;
		ShowExtremesCheckBox.Checked = m_DataFiles.Preferences.TargetShowExtremes;
		ShowGroupBoxCheckBox.Checked = m_DataFiles.Preferences.TargetShowGroupBox;
		ShowOffsetCheckBox.Checked = m_DataFiles.Preferences.TargetShowOffset;
		ShowScaleCheckBox.Checked = m_DataFiles.Preferences.TargetShowScale;
		ShowShotNumCheckBox.Checked = m_DataFiles.Preferences.TargetShowShotNum;
		Reset(fResetDetails: true);
		FitImage();
		bool flag = false;
		if (m_BatchTest != null)
		{
			m_strFileName = $"Batch {m_Target.BatchID:G0} Target File.rwt";
			m_strFolder = Path.Combine(m_DataFiles.GetDataPath(), "Target Files");
			if (File.Exists(Path.Combine(m_strFolder, m_strFileName)))
			{
				Open(m_strFolder, m_strFileName);
				SetBatchTestInfo();
				flag = true;
			}
		}
		if (!flag)
		{
			PopulateCaliberCombo();
			SetInputParameters();
			SetInputData();
			SetMode((m_Target.BatchID != 0) ? eMode.MarkShots : eMode.LoadTarget);
			FitImage();
			m_strFileName = "";
			SetTitle();
		}
		m_fInitialized = true;
		OnResize(null);
		UpdateButtons();
	}

	private bool OKToLoseData()
	{
		string text = "";
		if (m_Target.Calibrated)
		{
			text += "Warning: You've already set the Scale";
		}
		if (m_Target.AimPoint != Point.Empty)
		{
			text = ((m_Target.ShotList.Count <= 0) ? (text + " and Aim Point") : (text + ", the Aim Point"));
		}
		if (m_Target.ShotList.Count > 0)
		{
			text += string.Format(", and have marked {0:G0} Shot{1}", m_Target.ShotList.Count, (m_Target.ShotList.Count > 1) ? "s" : "");
		}
		if (!string.IsNullOrEmpty(text))
		{
			text += " for this target.  Changing the target image will cause this information to be lost.\n\nAre you sure you want to continue?";
			if (MessageBox.Show(text, "Data Loss Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
			{
				return false;
			}
		}
		return true;
	}

	private void OnCaliberSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			if (CaliberCombo.SelectedIndex >= 0)
			{
				m_Target.Caliber = (cCaliber)CaliberCombo.SelectedItem;
			}
			else
			{
				m_Target.Caliber = null;
			}
			SetInputData();
			SetImage();
			SetTargetCursor();
			m_fChanged = true;
			SetTitle();
		}
	}

	private void OnEditDetails(object sender, EventArgs e)
	{
		cTargetDetailsForm cTargetDetailsForm2 = new cTargetDetailsForm(m_DataFiles, m_Target);
		if (cTargetDetailsForm2.ShowDialog() == DialogResult.OK)
		{
			cTarget target = cTargetDetailsForm2.Target;
			m_Target.Date = target.Date;
			m_Target.Firearm = target.Firearm;
			m_Target.Location = target.Location;
			m_Target.Shooter = target.Shooter;
			m_Target.Event = target.Event;
			m_Target.Notes = target.Notes;
			m_fChanged = true;
			SetTitle();
			UpdateButtons();
		}
	}

	private void OnEditPreferences(object sender, EventArgs e)
	{
		new cTargetPreferencesForm(m_DataFiles, m_Target, this).ShowDialog();
	}

	private void OnEditUndo(object sender, EventArgs e)
	{
		if (m_eMode == eMode.Zoom)
		{
			SetMode(eMode.Calibrate);
		}
		else if (m_eMode == eMode.MarkShots)
		{
			if (m_Target.ShotList.Count > 0)
			{
				m_Target.ShotList.RemoveAt(m_Target.ShotList.Count - 1);
			}
			if (m_Target.ShotList.Count == 0)
			{
				SetMode(eMode.AimPoint, fReset: false);
			}
			else
			{
				SetImage();
				SetNumShotsLabel();
				SetOutputData();
			}
			m_fChanged = true;
			SetTitle();
		}
		else if (m_eMode == eMode.AimPoint)
		{
			SetMode(eMode.Calibrate);
			m_Target.AimPoint = new Point(0, 0);
			m_fChanged = true;
			SetTitle();
		}
		else if (m_eMode == eMode.Calibrate)
		{
			OnFileNew(sender, e);
			m_fChanged = true;
			SetTitle();
		}
	}

	private void OnFileNew(object sender, EventArgs e)
	{
		if (VerifyDiscardChanges())
		{
			Reset(fResetDetails: true);
			SetColors();
			m_nRightCount = 0;
			m_strFileName = null;
			m_Target = new cTarget(m_DataFiles);
			m_Target.Caliber = (cCaliber)CaliberCombo.SelectedItem;
			m_TargetImage = null;
			FitImage();
			m_AimPoint = null;
			m_AimPointOffset = null;
			SetImage();
			SetMode(eMode.LoadTarget);
			SetOutputData();
			m_fChanged = false;
			SetTitle();
		}
	}

	private void OnFileOpen(object sender, EventArgs e)
	{
		if (VerifyDiscardChanges())
		{
			Reset(fResetDetails: true);
			m_nRightCount = 0;
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Title = "Open Target File";
			openFileDialog.DefaultExt = "rwt";
			openFileDialog.CheckFileExists = true;
			openFileDialog.CheckPathExists = true;
			openFileDialog.Filter = "Target Files (*.rwt)|*.rwt";
			openFileDialog.InitialDirectory = m_strFolder;
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileName = Path.GetFileName(openFileDialog.FileName);
				string directoryName = Path.GetDirectoryName(openFileDialog.FileName);
				Open(directoryName, fileName);
				m_fChanged = false;
				SetTitle();
			}
		}
	}

	private void OnFileOpenTargetImage(object sender, EventArgs e)
	{
		if (!VerifyDiscardChanges())
		{
			return;
		}
		Reset(fResetDetails: true);
		m_Target.Image = null;
		SetColors();
		m_nRightCount = 0;
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.CheckFileExists = true;
		openFileDialog.CheckPathExists = true;
		openFileDialog.Filter = "Image Files (*.bmp, *.jpg, *.jpeg)|*.bmp;*.jpg;*.jpeg";
		if (!string.IsNullOrEmpty(m_DataFiles.Preferences.TargetFolder))
		{
			openFileDialog.InitialDirectory = m_DataFiles.Preferences.TargetFolder;
		}
		else
		{
			openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
		}
		openFileDialog.Multiselect = false;
		openFileDialog.Title = "Open Target Image";
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		try
		{
			m_Target.Image = new Bitmap(openFileDialog.FileName);
			if (m_Target.Image.Width < m_Target.MinImageWidth || m_Target.Image.Height < m_Target.MinImageHeight)
			{
				MessageBox.Show($"Target image must be at least {m_Target.MinImageWidth:G0} x {m_Target.MinImageHeight:G0} pixels in size", "Invalid Target Image", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				m_Target.Image = null;
				return;
			}
			m_TargetImage = GetNewTargetImage();
			m_DataFiles.Preferences.TargetFolder = Path.GetDirectoryName(openFileDialog.FileName);
			FitImage();
			SetImage();
			SetMode(eMode.Calibrate);
			m_fChanged = true;
			SetTitle();
		}
		catch
		{
			MessageBox.Show("Unable to open Image File!", "Image File Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void OnFilePrint(object sender, EventArgs e)
	{
		new cTargetPrintPreviewDialog(m_DataFiles, m_Target, TargetImageBox.Image).ShowDialog();
	}

	private void OnFileSave(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(m_strFileName))
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Title = "Save Target File";
			saveFileDialog.DefaultExt = "rwt";
			saveFileDialog.CheckFileExists = false;
			saveFileDialog.CheckPathExists = false;
			saveFileDialog.FileName = GetUniqueFileName();
			saveFileDialog.Filter = "Target Files (*.rwt)|*.rwt";
			saveFileDialog.InitialDirectory = m_strFolder;
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				m_strFileName = Path.GetFileName(saveFileDialog.FileName);
				m_fChanged = true;
			}
		}
		if (m_fChanged && !string.IsNullOrEmpty(m_strFileName))
		{
			Save();
			m_fChanged = false;
			SetTitle();
		}
	}

	private void OnFileSaveAs(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Title = "Save Target File As";
		saveFileDialog.DefaultExt = "rwt";
		saveFileDialog.CheckFileExists = false;
		saveFileDialog.CheckPathExists = true;
		saveFileDialog.OverwritePrompt = true;
		saveFileDialog.Filter = "Target Files (*.rwt)|*.rwt";
		saveFileDialog.InitialDirectory = m_strFolder;
		saveFileDialog.FileName = GetUniqueFileName();
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			m_strFileName = Path.GetFileName(saveFileDialog.FileName);
			Save();
			m_fChanged = false;
			SetTitle();
		}
	}

	private void OnFileSaveTargetImage(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		string suggestedFileName = m_Target.SuggestedFileName;
		suggestedFileName = Path.ChangeExtension(suggestedFileName, "jpg");
		saveFileDialog.CheckFileExists = false;
		saveFileDialog.CheckPathExists = false;
		saveFileDialog.FileName = suggestedFileName;
		saveFileDialog.Filter = "Image Files (*.bmp, *.jpg, *.jpeg)|*.bmp;*.jpg;*.jpeg";
		saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
		saveFileDialog.Title = "Save Target Image";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			suggestedFileName = saveFileDialog.FileName;
			TargetImageBox.Image.Save(suggestedFileName, ImageFormat.Jpeg);
		}
	}

	private void OnFileScanTargetImage(object sender, EventArgs e)
	{
		if (!OKToLoseData())
		{
			return;
		}
		Reset(fResetDetails: true);
		m_Target.Image = null;
		try
		{
			ImageFile imageFile = ((ICommonDialog)new CommonDialogClass()).ShowAcquireImage(WiaDeviceType.ScannerDeviceType, WiaImageIntent.UnspecifiedIntent, WiaImageBias.MaximizeQuality, "{B96B3CAE-0728-11D3-9D7B-0000F81EF32E}", true, true, false);
			if (imageFile != null)
			{
				MemoryStream stream = new MemoryStream((byte[])imageFile.FileData.get_BinaryData());
				m_Target.Image = (Bitmap)Image.FromStream(stream);
				m_TargetImage = GetNewTargetImage();
				FitImage();
				SetImage();
				SetMode(eMode.Calibrate);
				m_fChanged = true;
				SetTitle();
			}
		}
		catch
		{
			MessageBox.Show("Unable to scan Image File!\n\nMake sure your scanner is connected and ready to use.", "Image File Scan  Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void OnFlip(object sender, EventArgs e)
	{
		if (!OKToLoseData())
		{
			return;
		}
		Reset();
		m_TargetImage = GetNewTargetImage();
		m_nRightCount += 2;
		if (m_nRightCount > 3)
		{
			m_nRightCount = 0;
		}
		if (m_nRightCount > 0)
		{
			for (int i = 0; i < m_nRightCount; i++)
			{
				RotateRight();
			}
			TargetImageBox.Image = m_TargetImage;
		}
		m_Target.Rotation = m_nRightCount;
		m_fChanged = true;
		FitImage();
		SetMode(eMode.Calibrate);
	}

	private void OnFormClosing(object sender, FormClosingEventArgs e)
	{
		if (!VerifyDiscardChanges())
		{
			e.Cancel = true;
		}
	}

	protected void OnHelpAboutClicked(object sender, EventArgs args)
	{
		new AboutDialog().ShowDialog();
	}

	private void OnHelpVideoClicked(object sender, EventArgs e)
	{
		try
		{
			switch ((sender as ToolStripDropDownItem).Name)
			{
			case "HelpVideoTargetCalculatorMenuItem":
				Process.Start("https://www.youtube.com/watch?v=WgaOR49oU-c?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoScanningTargetsMenuItem":
				Process.Start("https://www.youtube.com/watch?v=wQmP49edQBo?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoManipulatingMenuItem":
				Process.Start("https://www.youtube.com/watch?v=IlI_sHs-lJ0?autoplay=1&rel=0&showinfo=0");
				break;
			}
		}
		catch
		{
			MessageBox.Show("Unable to navigate to YouTube at this time, try again later.  Please make sure you are connected to the Internet.", "YouTube Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void OnRotateLeft(object sender, EventArgs e)
	{
		if (sender == null || OKToLoseData())
		{
			if (sender != null)
			{
				Reset();
			}
			m_TargetImage = GetNewTargetImage();
			m_nRightCount--;
			if (m_nRightCount < 0)
			{
				m_nRightCount = 3;
			}
			for (int i = 0; i < m_nRightCount; i++)
			{
				RotateRight();
			}
			if (sender != null)
			{
				m_Target.Rotation = m_nRightCount;
			}
			m_fChanged = true;
			FitImage();
			if (sender != null)
			{
				SetMode(eMode.Calibrate);
			}
			else
			{
				SetImage();
			}
		}
	}

	private void OnRotateRight(object sender, EventArgs e)
	{
		if (sender == null || OKToLoseData())
		{
			if (sender != null)
			{
				Reset();
				m_Target.ShotList.Clear();
			}
			m_TargetImage = GetNewTargetImage();
			m_nRightCount++;
			if (m_nRightCount > 3)
			{
				m_nRightCount = 0;
			}
			for (int i = 0; i < m_nRightCount; i++)
			{
				RotateRight();
			}
			if (sender != null)
			{
				m_Target.Rotation = m_nRightCount;
				m_fChanged = true;
				SetMode(eMode.Calibrate);
			}
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		OnFileSave(sender, e);
	}

	private void OnRangeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Target.Range = (int)cDataFiles.MetricToStandard(RangeTextBox.Value, cDataFiles.eDataType.Range);
			SetOutputData();
			m_fChanged = true;
			SetTitle();
		}
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		if (m_fInitialized)
		{
			OKButton.Location = new Point(ClientRectangle.Width / 2 - OKButton.Width - 20, ClientRectangle.Height - 20 - OKButton.Height);
			FormCancelButton.Location = new Point(ClientRectangle.Width / 2 + 20, ClientRectangle.Height - 20 - FormCancelButton.Height);
			FitImage();
			SetImage();
			SetMode(m_eMode);
		}
	}

	private void OnShowButtonClicked(object sender, EventArgs e)
	{
		SetImage();
		switch ((sender as CheckBox).Name)
		{
		case "ShowAimPointCheckBox":
			m_DataFiles.Preferences.TargetShowAimPoint = ShowAimPointCheckBox.Checked;
			break;
		case "ShowExtremesCheckBox":
			m_DataFiles.Preferences.TargetShowExtremes = ShowExtremesCheckBox.Checked;
			break;
		case "ShowGroupBoxCheckBox":
			m_DataFiles.Preferences.TargetShowGroupBox = ShowGroupBoxCheckBox.Checked;
			break;
		case "ShowOffsetCheckBox":
			m_DataFiles.Preferences.TargetShowOffset = ShowOffsetCheckBox.Checked;
			break;
		case "ShowScaleCheckBox":
			m_DataFiles.Preferences.TargetShowScale = ShowScaleCheckBox.Checked;
			break;
		case "ShowShotNumCheckBox":
			m_DataFiles.Preferences.TargetShowShotNum = ShowShotNumCheckBox.Checked;
			break;
		}
		UpdateButtons();
	}

	private void OnTargetMouseDown(object sender, MouseEventArgs e)
	{
		switch (m_eMode)
		{
		case eMode.LoadTarget:
			OnFileOpenTargetImage(sender, e);
			m_fChanged = true;
			break;
		case eMode.Calibrate:
			m_fMouseDown = true;
			m_Target.CalibrationStart = e.Location;
			m_Target.CalibrationEnd = e.Location;
			SetImage();
			m_fChanged = true;
			break;
		case eMode.AimPoint:
		{
			Point aimPoint = new Point(e.X, e.Y);
			m_Target.AimPoint = aimPoint;
			m_AimPoint = CreateAimPointBitmap();
			m_AimPointOffset = CreateAimPointOffsetBitmap();
			SetMode(eMode.MarkShots);
			m_fChanged = true;
			break;
		}
		case eMode.MarkShots:
		{
			Point shot = new Point(e.X, e.Y);
			if (!m_Target.AddShot(shot))
			{
				Console.Beep(1000, 100);
				break;
			}
			SetImage();
			SetNumShotsLabel();
			SetOutputData();
			m_fChanged = true;
			break;
		}
		case eMode.Zoom:
			m_fMouseDown = true;
			m_ZoomStart = e.Location;
			m_ZoomEnd = e.Location;
			SetImage();
			break;
		}
		SetTitle();
	}

	private void OnTargetMouseMove(object sender, MouseEventArgs e)
	{
		if ((m_eMode != eMode.Zoom && m_eMode != eMode.Calibrate) || !m_fMouseDown)
		{
			return;
		}
		switch (m_eMode)
		{
		case eMode.Calibrate:
			m_Target.CalibrationEnd = e.Location;
			break;
		case eMode.Zoom:
			if (e.Location.X < 0)
			{
				m_ZoomEnd.X = 1;
			}
			else if (e.Location.X >= TargetImageBox.Width)
			{
				m_ZoomEnd.X = TargetImageBox.Width - 3;
			}
			else
			{
				m_ZoomEnd.X = e.X;
			}
			if (e.Location.Y < 0)
			{
				m_ZoomEnd.Y = 1;
			}
			else if (e.Location.Y >= TargetImageBox.Height)
			{
				m_ZoomEnd.Y = TargetImageBox.Height - 3;
			}
			else
			{
				m_ZoomEnd.Y = e.Location.Y;
			}
			break;
		}
		SetImage();
	}

	private void OnTargetMouseUp(object sender, MouseEventArgs e)
	{
		if ((m_eMode != eMode.Zoom && m_eMode != eMode.Calibrate) || !m_fMouseDown)
		{
			return;
		}
		m_fMouseDown = false;
		switch (m_eMode)
		{
		case eMode.Calibrate:
			m_Target.CalibrationEnd = e.Location;
			SetCalibration();
			break;
		case eMode.Zoom:
			m_ZoomEnd = e.Location;
			if (Math.Abs(m_ZoomStart.X - m_ZoomEnd.X) < 300 || Math.Abs(m_ZoomStart.Y - m_ZoomEnd.Y) < 300)
			{
				MessageBox.Show("Each side of the zoom box must be at least 300 pixels.\n\nTry again.", "Zoom Box Too Small", MessageBoxButtons.OK);
				m_ZoomStart = new Point(0, 0);
				m_ZoomEnd = new Point(0, 0);
				SetImage();
			}
			else
			{
				SetZoom();
			}
			break;
		}
	}

	private void OnZoom(object sender, EventArgs e)
	{
		if (OKToLoseData())
		{
			Reset();
			SetMode(eMode.Zoom);
		}
	}

	private void Open(string strFolder, string strFileName)
	{
		TargetImageBox.Cursor = Cursors.WaitCursor;
		Stream stream = null;
		string path = Path.Combine(strFolder, strFileName);
		try
		{
			stream = File.Open(path, FileMode.Open);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			cTarget cTarget2 = new cTarget();
			cTarget2 = (cTarget)binaryFormatter.Deserialize(stream);
			if (!m_fBatchTest && cTarget2.BatchID != 0)
			{
				MessageBox.Show(string.Format("This Target file is associated with Batch {0:G0} Test Data.  Target data may only be changed via the Batch {0:G0} Test Data Editor.", cTarget2.BatchID), "Changes Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				m_Target = new cTarget(cTarget2);
				m_strFolder = strFolder;
				m_strFileName = strFileName;
				m_TargetImage = GetNewTargetImage();
				m_nRightCount = 0;
				while (m_Target.Rotation != m_nRightCount)
				{
					OnRotateRight(null, new EventArgs());
				}
				FitImage();
				m_AimPoint = CreateAimPointBitmap();
				m_AimPointOffset = CreateAimPointOffsetBitmap();
				m_ScaleBar = CreateScaleBar();
				m_Target.Synch(m_DataFiles);
				PopulateCaliberCombo();
				SetInputData();
				SetOutputData();
				SetImage();
				if (m_Target.ShotList.Count > 0 && m_Target.AimPoint != Point.Empty)
				{
					SetMode(eMode.MarkShots);
				}
				else if (m_Target.Calibrated)
				{
					SetMode(eMode.AimPoint);
				}
				else if (m_Target.Image != null)
				{
					SetMode(eMode.Calibrate);
				}
				else
				{
					SetMode(eMode.LoadTarget);
				}
				m_fChanged = false;
				SetTitle();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Unable to open target file. File is corrupt or in the wrong format.\n\n" + ex.Message, "Target File Load Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			m_Target.Image = null;
			Reset(fResetDetails: true);
			FitImage();
			SetImage();
			SetTitle();
			SetMode(eMode.LoadTarget);
		}
		finally
		{
			stream?.Close();
		}
		TargetImageBox.Cursor = Cursors.Default;
	}

	private void PopulateCaliberCombo()
	{
		CaliberCombo.Items.Clear();
		if (m_BatchTest == null)
		{
			foreach (cCaliber caliber in m_DataFiles.CaliberList)
			{
				if (!m_DataFiles.Preferences.HideUncheckedCalibers || caliber.Checked)
				{
					CaliberCombo.Items.Add(caliber);
				}
			}
			if (CaliberCombo.Items.Count > 0)
			{
				if (m_Target.Caliber == null)
				{
					CaliberCombo.SelectedIndex = 0;
				}
				else
				{
					CaliberCombo.SelectedItem = m_Target.Caliber;
				}
				if (CaliberCombo.SelectedIndex < 0)
				{
					CaliberCombo.SelectedIndex = 0;
				}
			}
		}
		else
		{
			CaliberCombo.Items.Add(m_BatchTest.Batch.Load.Caliber);
			CaliberCombo.SelectedIndex = 0;
		}
		if (CaliberCombo.SelectedIndex >= 0 && (m_Target.Caliber == null || m_Target.Caliber.CompareTo((cCaliber)CaliberCombo.SelectedItem) != 0))
		{
			cCaliber cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
			if (cCaliber2 != null)
			{
				m_Target.Caliber = cCaliber2;
			}
		}
	}

	public void Reset(bool fResetDetails = false, bool fSetZoom = false)
	{
		m_Target.AimPoint = new Point(0, 0);
		m_Target.CalibrationStart = new Point(0, 0);
		m_Target.CalibrationEnd = new Point(0, 0);
		m_Target.ShotList.Clear();
		if (m_Target.Image == null)
		{
			SetMode(eMode.LoadTarget);
		}
		else
		{
			SetMode(fSetZoom ? eMode.Calibrate : eMode.Zoom);
		}
		if (fResetDetails)
		{
			ResetDetails();
		}
		m_fChanged = false;
	}

	public void ResetBitmaps()
	{
		m_AimPoint = CreateAimPointBitmap();
		m_AimPointOffset = CreateAimPointOffsetBitmap();
		m_ScaleBar = CreateScaleBar();
		SetTargetCursor();
		SetImage();
		m_fChanged = true;
		SetTitle();
		UpdateButtons();
	}

	public void ResetDetails()
	{
		m_Target.Shooter = "";
		m_Target.Location = "";
		m_Target.Firearm = null;
		m_Target.Event = "";
		m_Target.Notes = "";
	}

	private void RotateRight()
	{
		Bitmap bitmap = new Bitmap(m_TargetImage.Height, m_TargetImage.Width);
		for (int i = 0; i < m_TargetImage.Width; i++)
		{
			for (int j = 0; j < m_TargetImage.Height; j++)
			{
				Color pixel = m_TargetImage.GetPixel(i, j);
				bitmap.SetPixel(bitmap.Width - 1 - j, i, pixel);
			}
		}
		m_TargetImage = bitmap;
	}

	private void Save()
	{
		Stream stream = null;
		string path = Path.Combine(m_strFolder, m_strFileName);
		try
		{
			stream = File.Open(path, FileMode.Create);
			new BinaryFormatter().Serialize(stream, m_Target);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
		finally
		{
			stream?.Close();
		}
	}

	private void SetBatchTestInfo()
	{
		m_Target.BatchID = m_BatchTest.Batch.BatchID;
		if (m_BatchTest.BestGroupRange != 0.0)
		{
			m_Target.Range = m_BatchTest.BestGroupRange;
		}
		m_Target.Date = m_BatchTest.TestDate;
		m_Target.Location = m_BatchTest.Location;
		m_Target.Firearm = m_BatchTest.Firearm;
		m_Target.Caliber = m_BatchTest.Batch.Load.Caliber;
		if (m_Target.Range == 0.0)
		{
			m_Target.Range = ((m_BatchTest.Batch.Load.FirearmType == cFirearm.eFireArmType.Rifle) ? 100 : 25);
		}
	}

	private void SetCalibration()
	{
		SetImage();
		if (m_Target.CalibrationPixels < m_Target.MinCalibrationPixels)
		{
			MessageBox.Show($"Your scale line is only {m_Target.CalibrationPixels:N0} pixels long.  You must mark a line of at least {m_Target.MinCalibrationPixels:N0} pixels.\n\nTry again.", "Invalid Scale Line", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			m_Target.CalibrationStart = new Point(0, 0);
			m_Target.CalibrationEnd = new Point(0, 0);
			m_Target.CalibrationLength = 0.0;
			m_ScaleBar = null;
		}
		else
		{
			if (new cTargetCalibrationForm(m_DataFiles, m_Target).ShowDialog() == DialogResult.OK)
			{
				SetMode(eMode.AimPoint);
				m_ScaleBar = CreateScaleBar();
			}
			else
			{
				m_Target.CalibrationStart = new Point(0, 0);
				m_Target.CalibrationEnd = new Point(0, 0);
				m_Target.CalibrationLength = 0.0;
				m_ScaleBar = null;
			}
			m_fChanged = true;
			SetTitle();
		}
		SetImage();
	}

	public void SetColors()
	{
		m_Target.AimPointColor = m_DataFiles.Preferences.TargetAimPointColor;
		m_Target.OffsetColor = m_DataFiles.Preferences.TargetOffsetColor;
		m_Target.ScaleBackcolor = m_DataFiles.Preferences.TargetScaleBackcolor;
		m_Target.ScaleForecolor = m_DataFiles.Preferences.TargetScaleForecolor;
		m_Target.ShotColor = m_DataFiles.Preferences.TargetShotColor;
		m_Target.ShotForecolor = m_DataFiles.Preferences.TargetShotForecolor;
		m_Target.ExtremesColor = m_DataFiles.Preferences.TargetExtremesColor;
		m_Target.GroupBoxColor = m_DataFiles.Preferences.TargetGroupBoxColor;
		m_Target.ReticleColor = m_DataFiles.Preferences.TargetReticleColor;
	}

	public void SetImage()
	{
		if (m_TargetImage == null)
		{
			TargetImageBox.Image = null;
			TargetImageBox.Width = 984;
			TargetImageBox.Height = 519;
			return;
		}
		Bitmap bitmap = new Bitmap(m_TargetImage);
		TargetImageBox.Image = bitmap;
		Graphics graphics = Graphics.FromImage(bitmap);
		if (m_Target.CalibrationPixels > 0 && m_eMode == eMode.Calibrate)
		{
			Pen pen = new Pen((m_Target.CalibrationPixels < m_Target.MinCalibrationPixels) ? Brushes.Red : Brushes.Green, 3f);
			graphics.DrawLine(pen, m_Target.CalibrationStart, m_Target.CalibrationEnd);
		}
		if (m_Target.Calibrated && m_ScaleBar != null && ShowScaleCheckBox.Checked)
		{
			graphics.DrawImage(m_ScaleBar, 0, bitmap.Height - m_ScaleBar.Height);
		}
		if (m_Target.Calibrated && m_Target.ShotList.Count > 2 && ShowGroupBoxCheckBox.Checked)
		{
			Pen pen2 = new Pen(m_Target.GroupBoxColor, 2f);
			graphics.DrawRectangle(pen2, m_Target.GroupBox);
		}
		if (m_AimPoint != null && ShowAimPointCheckBox.Checked && m_Target.Calibrated)
		{
			int num = m_Target.AimPoint.X - m_AimPoint.Width / 2;
			int num2 = m_Target.AimPoint.Y - m_AimPoint.Height / 2;
			graphics.DrawImage(m_AimPoint, num, num2);
		}
		if (m_AimPointOffset != null && ShowOffsetCheckBox.Checked && m_Target.ShotList.Count > 1)
		{
			int num3 = m_Target.AimPoint.X + (int)(m_Target.MeanOffset.X * (float)m_Target.PixelsPerInch) - m_AimPointOffset.Width / 2;
			int num4 = m_Target.AimPoint.Y - (int)(m_Target.MeanOffset.Y * (float)m_Target.PixelsPerInch) - m_AimPointOffset.Height / 2;
			graphics.DrawImage(m_AimPointOffset, num3, num4);
		}
		if (m_Target.ShotList.Count > 0 && ShowExtremesCheckBox.Checked)
		{
			Pen pen3 = new Pen(m_Target.ExtremesColor, 2f);
			m_Target.GroupExtremes(out var Extremes, out var Extremes2);
			if (Extremes != Point.Empty && Extremes2 != Point.Empty)
			{
				graphics.DrawLine(pen3, Extremes, Extremes2);
			}
		}
		if (m_Target.ShotList.Count > 0)
		{
			Bitmap bitmap2 = CreateShotBitmap();
			int num5 = 1;
			SolidBrush brush = new SolidBrush(m_Target.ShotForecolor);
			foreach (Point shot in m_Target.ShotList)
			{
				int num6 = shot.X - bitmap2.Width / 2;
				int num7 = shot.Y - bitmap2.Height / 2;
				graphics.DrawImage(bitmap2, num6, num7);
				if (ShowShotNumCheckBox.Checked)
				{
					string s = $"{num5:G0}";
					SizeF sizeF = graphics.MeasureString(s, SystemFonts.DefaultFont);
					graphics.DrawString(s, SystemFonts.DefaultFont, brush, (float)shot.X - sizeF.Width / 2f, (float)shot.Y - sizeF.Height / 2f);
				}
				num5++;
			}
		}
		if (m_eMode == eMode.Zoom && m_ZoomEnd != Point.Empty && m_ZoomStart != m_ZoomEnd)
		{
			Color color = m_Target.ZoomOKColor;
			if (Math.Abs(m_ZoomStart.X - m_ZoomEnd.X) < 300 || Math.Abs(m_ZoomStart.Y - m_ZoomEnd.Y) < 300)
			{
				color = m_Target.m_ZoomBadColor;
			}
			Pen pen4 = new Pen(color, 2f);
			float[] dashPattern = new float[4] { 4f, 2f, 1f, 3f };
			pen4.DashPattern = dashPattern;
			Rectangle zoomRectangle = GetZoomRectangle();
			graphics.DrawRectangle(pen4, zoomRectangle);
		}
	}

	private void SetInputData()
	{
		RangeTextBox.Value = (int)cDataFiles.StandardToMetric(m_Target.Range, cDataFiles.eDataType.Range);
		RangeMeasurementLabel.Text = m_DataFiles.MetricLongString(cDataFiles.eDataType.Range);
		double dValue = 0.0;
		if (m_BatchTest == null)
		{
			if (m_Target.Caliber != null)
			{
				dValue = m_Target.Caliber.MinBulletDiameter;
			}
		}
		else
		{
			dValue = m_BatchTest.Batch.BulletDiameter;
		}
		string text = "{0:F";
		text += $"{m_DataFiles.Preferences.DimensionDecimals:G0}";
		text += "} ";
		text += cDataFiles.MetricString(cDataFiles.eDataType.Dimension);
		BulletDiameterLabel.Text = string.Format(text, cDataFiles.StandardToMetric(dValue, cDataFiles.eDataType.Dimension));
		SetNumShotsLabel();
		CaliberCombo.SelectedItem = m_Target.Caliber;
		if (CaliberCombo.SelectedIndex < 0 && CaliberCombo.Items.Count > 0)
		{
			CaliberCombo.SelectedIndex = 0;
		}
		SetOutputData();
	}

	private void SetInputParameters()
	{
		cDataFiles.SetInputParameters(RangeTextBox, cDataFiles.eDataType.Range);
	}

	private void SetMode(eMode eMode, bool fReset = true)
	{
		m_eMode = eMode;
		if (m_Target.Image == null)
		{
			m_eMode = eMode.LoadTarget;
			ImageRotateLeftMenuItem.Enabled = false;
			ImageRotateRightMenuItem.Enabled = false;
			ImageFlipMenuItem.Enabled = false;
			ImageZoomMenuItem.Enabled = false;
		}
		else
		{
			ImageRotateLeftMenuItem.Enabled = true;
			ImageRotateRightMenuItem.Enabled = true;
			ImageFlipMenuItem.Enabled = true;
			ImageZoomMenuItem.Enabled = true;
		}
		if (m_eMode == eMode.AimPoint && fReset)
		{
			m_Target.AimPoint = new Point(0, 0);
			m_AimPoint = null;
			m_AimPointOffset = null;
		}
		if (m_eMode == eMode.Calibrate)
		{
			m_Target.CalibrationStart = new Point(0, 0);
			m_Target.CalibrationEnd = new Point(0, 0);
			m_Target.CalibrationLength = 0.0;
		}
		if (m_eMode == eMode.Zoom)
		{
			m_ZoomStart = new Point(0, 0);
			m_ZoomEnd = new Point(0, 0);
			ImageRotateLeftMenuItem.Enabled = false;
			ImageRotateRightMenuItem.Enabled = false;
			ImageFlipMenuItem.Enabled = false;
			ImageZoomMenuItem.Enabled = false;
		}
		SetImage();
		SetModeLabel();
		SetTargetCursor();
		UpdateButtons();
	}

	private void SetModeLabel()
	{
		ModeLabel.ForeColor = SystemColors.ControlText;
		ModeLabel.Text = "Mode: ";
		switch (m_eMode)
		{
		case eMode.LoadTarget:
			ModeLabel.Text += "Load Target Image";
			break;
		case eMode.Calibrate:
			ModeLabel.Text += "Set Scale";
			break;
		case eMode.AimPoint:
			ModeLabel.Text += "Mark Aim Point";
			break;
		case eMode.Zoom:
			ModeLabel.Text += "Select Area to Zoom";
			break;
		default:
			ModeLabel.Text += "Mark Shots";
			break;
		}
	}

	private void SetNumShotsLabel()
	{
		TotalShotsLabel.Text = $"{m_Target.ShotList.Count:G0}";
	}

	private void SetOutputData()
	{
		double dValue = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		if (RangeTextBox.ValueOK)
		{
			dValue = m_Target.GroupSize;
			num = m_Target.GroupMOA;
			num2 = m_Target.GroupMils;
		}
		string text = "{0:F";
		text += $"{m_DataFiles.Preferences.GroupDecimals:G0}";
		text += "} {1}";
		GroupSizeLabel.Text = string.Format(text, cDataFiles.StandardToMetric(dValue, cDataFiles.eDataType.GroupSize), cDataFiles.MetricString(cDataFiles.eDataType.GroupSize));
		MOALabel.Text = $"{num:F3}";
		MilsLabel.Text = $"{num2:F3}";
		OffsetLabel.Text = m_Target.MeanOffsetString();
		GroupBoxLabel.Text = m_Target.GroupBoxString();
	}

	private void SetTargetCursor()
	{
		m_MousePointer = null;
		switch (m_eMode)
		{
		case eMode.LoadTarget:
		{
			m_MousePointer = new Bitmap(Resources.OpenTarget);
			IntPtr hicon = m_MousePointer.GetHicon();
			TargetImageBox.Cursor = new Cursor(hicon);
			break;
		}
		case eMode.AimPoint:
		{
			m_MousePointer = CreateReticleBitmap();
			IntPtr hicon = m_MousePointer.GetHicon();
			TargetImageBox.Cursor = new Cursor(hicon);
			break;
		}
		case eMode.MarkShots:
			m_MousePointer = CreateShotBitmap(fPointer: true);
			if (m_MousePointer != null)
			{
				IntPtr hicon = m_MousePointer.GetHicon();
				TargetImageBox.Cursor = new Cursor(hicon);
			}
			break;
		case eMode.Zoom:
			TargetImageBox.Cursor = Cursors.Cross;
			break;
		default:
			TargetImageBox.Cursor = Cursors.Default;
			break;
		}
	}

	private void SetTitle()
	{
		string text = "Target Calculator - ";
		if (string.IsNullOrEmpty(m_strFileName) && m_Target.BatchID != 0)
		{
			m_strFileName = $"Batch {m_Target.BatchID:G0} Target File.rwt";
		}
		text = ((!string.IsNullOrEmpty(m_strFileName)) ? (text + Path.GetFileNameWithoutExtension(m_strFileName)) : (text + "<Untitled>"));
		if (m_fChanged)
		{
			text += " *";
		}
		Text = text;
		UpdateButtons();
	}

	private void SetZoom()
	{
		Rectangle zoomRectangle = GetZoomRectangle();
		double num = (double)m_TargetImage.Height / (double)zoomRectangle.Height;
		double num2 = (double)zoomRectangle.Width * num;
		int num3 = m_TargetImage.Height;
		int num4 = (int)num2;
		Rectangle destRect = new Rectangle(0, 0, num4, num3);
		Bitmap bitmap = new Bitmap(num4, num3);
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.DrawImage(m_TargetImage, destRect, zoomRectangle, GraphicsUnit.Pixel);
		m_TargetImage = bitmap;
		m_Target.Image = bitmap;
		FitImage();
		SetImage();
		m_fChanged = true;
		Reset(fResetDetails: false, fSetZoom: true);
	}

	private void UpdateButtons()
	{
		bool flag = m_fChanged;
		if (!RangeTextBox.ValueOK || CaliberCombo.SelectedIndex < 0)
		{
			ModeLabel.ForeColor = Color.Red;
			ModeLabel.Text = "Mode: Fix Input Data";
			TargetImageBox.Enabled = false;
			flag = false;
		}
		else
		{
			SetModeLabel();
			TargetImageBox.Enabled = true;
		}
		FileNewMenuItem.Enabled = m_Target.Image != null && m_Target.BatchID == 0;
		FileOpenMenuItem.Enabled = !m_fBatchTest;
		FileSaveTargetImageMenuItem.Enabled = m_TargetImage != null;
		EditUndoMenuItem.Enabled = m_Target.Image != null && !m_fBatchTest;
		if (m_Target.ShotList.Count > 0)
		{
			FileSaveMenuItem.Enabled = m_fChanged && !m_fBatchTest;
			FileSaveAsMenuItem.Enabled = !m_fBatchTest;
			FilePrintMenuItem.Enabled = true;
		}
		else
		{
			FilePrintMenuItem.Enabled = false;
			FileSaveMenuItem.Enabled = false;
			FileSaveAsMenuItem.Enabled = false;
		}
		if (m_eMode != eMode.Zoom)
		{
			if (m_Target.ShotList.Count > 0)
			{
				EditUndoMenuItem.Text = "Undo Last Shot Marker";
			}
			else if (m_Target.AimPoint != Point.Empty)
			{
				EditUndoMenuItem.Text = "Undo Aim Point";
			}
			else if (m_Target.Calibrated)
			{
				EditUndoMenuItem.Text = "Undo Scale Setting";
			}
			else
			{
				EditUndoMenuItem.Enabled = false;
				EditUndoMenuItem.Text = "Undo";
			}
		}
		else
		{
			EditUndoMenuItem.Enabled = true;
			EditUndoMenuItem.Text = "Cancel Zoom Mode";
		}
		if (flag && (m_Target.Image == null || !m_Target.Calibrated || m_Target.ShotList.Count < 2))
		{
			flag = false;
		}
		OKButton.Enabled = flag;
	}

	private bool VerifyDiscardChanges()
	{
		if (!m_fChanged || m_Target.ShotList.Count == 0)
		{
			return true;
		}
		switch (MessageBox.Show("You have made changes to this Target File that have not been saved.\n\nDo you wish to save changes?", "Discard Changes?", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3))
		{
		case DialogResult.Yes:
			OnFileSave(null, new EventArgs());
			return true;
		case DialogResult.No:
			return true;
		default:
			return false;
		}
	}

	private void VerifyTargetFolder()
	{
		m_strFolder = Path.Combine(m_DataFiles.GetDataPath(), "Target Files");
		try
		{
			if (!Directory.Exists(m_strFolder))
			{
				Directory.CreateDirectory(m_strFolder);
			}
		}
		catch
		{
			MessageBox.Show("Unable to create Target File Directory!  You will not be able to save Target Files!", "Direcotry Creation Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			m_strFolder = null;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			m_MousePointer.Dispose();
			m_Target.Dispose();
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.FormCancelButton = new System.Windows.Forms.Button();
		this.OKButton = new System.Windows.Forms.Button();
		this.TargetCalculatorMenuStrip = new System.Windows.Forms.MenuStrip();
		this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileNewMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileOpenMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileSaveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileSaveAsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.FilePrintMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
		this.FileOpenTargetImageMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileSaveTargetImageMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileScanTargetImageMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.EditUndoMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this.EditDetailsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.EditPreferencesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.imageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ImageRotateMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ImageRotateRightMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ImageRotateLeftMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ImageFlipMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ImageZoomMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.VideoTutorialsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoTargetCalculatorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoScanningTargetsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
		this.HelpAboutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.NumShotsLabel = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.TotalShotsLabel = new System.Windows.Forms.Label();
		this.OutputGroupBox = new System.Windows.Forms.GroupBox();
		this.GroupBoxLabel = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.OffsetLabel = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.MilsLabel = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.MOALabel = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.GroupSizeLabel = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.RangeMeasurementLabel = new System.Windows.Forms.Label();
		this.ModeLabel = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.CaliberCombo = new System.Windows.Forms.ComboBox();
		this.label4 = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.BulletDiameterLabel = new System.Windows.Forms.Label();
		this.TargetImageBox = new System.Windows.Forms.PictureBox();
		this.ShowScaleCheckBox = new System.Windows.Forms.CheckBox();
		this.ShowAimPointCheckBox = new System.Windows.Forms.CheckBox();
		this.ShowOffsetCheckBox = new System.Windows.Forms.CheckBox();
		this.ShowExtremesCheckBox = new System.Windows.Forms.CheckBox();
		this.ShowGroupBoxCheckBox = new System.Windows.Forms.CheckBox();
		this.ShowShotNumCheckBox = new System.Windows.Forms.CheckBox();
		this.RangeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.HelpVideoManipulatingMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.TargetCalculatorMenuStrip.SuspendLayout();
		this.OutputGroupBox.SuspendLayout();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.TargetImageBox).BeginInit();
		base.SuspendLayout();
		this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FormCancelButton.Location = new System.Drawing.Point(583, 694);
		this.FormCancelButton.Name = "FormCancelButton";
		this.FormCancelButton.Size = new System.Drawing.Size(75, 23);
		this.FormCancelButton.TabIndex = 0;
		this.FormCancelButton.Text = "Cancel";
		this.FormCancelButton.UseVisualStyleBackColor = true;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(411, 694);
		this.OKButton.Name = "OKButton";
		this.OKButton.Size = new System.Drawing.Size(75, 23);
		this.OKButton.TabIndex = 1;
		this.OKButton.Text = "OK";
		this.OKButton.UseVisualStyleBackColor = true;
		this.TargetCalculatorMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.fileToolStripMenuItem, this.editToolStripMenuItem, this.imageToolStripMenuItem, this.helpToolStripMenuItem });
		this.TargetCalculatorMenuStrip.Location = new System.Drawing.Point(0, 0);
		this.TargetCalculatorMenuStrip.Name = "TargetCalculatorMenuStrip";
		this.TargetCalculatorMenuStrip.Size = new System.Drawing.Size(1043, 24);
		this.TargetCalculatorMenuStrip.TabIndex = 4;
		this.TargetCalculatorMenuStrip.Text = "menuStrip1";
		this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.FileNewMenuItem, this.FileOpenMenuItem, this.FileSaveMenuItem, this.FileSaveAsMenuItem, this.toolStripSeparator1, this.FilePrintMenuItem, this.toolStripSeparator3, this.FileOpenTargetImageMenuItem, this.FileSaveTargetImageMenuItem, this.FileScanTargetImageMenuItem });
		this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
		this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
		this.fileToolStripMenuItem.Text = "&File";
		this.FileNewMenuItem.Name = "FileNewMenuItem";
		this.FileNewMenuItem.ShortcutKeys = System.Windows.Forms.Keys.N | System.Windows.Forms.Keys.Control;
		this.FileNewMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FileNewMenuItem.Text = "&New";
		this.FileOpenMenuItem.Name = "FileOpenMenuItem";
		this.FileOpenMenuItem.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Control;
		this.FileOpenMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FileOpenMenuItem.Text = "&Open";
		this.FileSaveMenuItem.Name = "FileSaveMenuItem";
		this.FileSaveMenuItem.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
		this.FileSaveMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FileSaveMenuItem.Text = "&Save";
		this.FileSaveAsMenuItem.Name = "FileSaveAsMenuItem";
		this.FileSaveAsMenuItem.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Control;
		this.FileSaveAsMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FileSaveAsMenuItem.Text = "Save &As";
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(183, 6);
		this.FilePrintMenuItem.Name = "FilePrintMenuItem";
		this.FilePrintMenuItem.ShortcutKeys = System.Windows.Forms.Keys.P | System.Windows.Forms.Keys.Control;
		this.FilePrintMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FilePrintMenuItem.Text = "&Print";
		this.toolStripSeparator3.Name = "toolStripSeparator3";
		this.toolStripSeparator3.Size = new System.Drawing.Size(183, 6);
		this.FileOpenTargetImageMenuItem.Name = "FileOpenTargetImageMenuItem";
		this.FileOpenTargetImageMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FileOpenTargetImageMenuItem.Text = "Open &Target Image";
		this.FileSaveTargetImageMenuItem.Name = "FileSaveTargetImageMenuItem";
		this.FileSaveTargetImageMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FileSaveTargetImageMenuItem.Text = "Save Target &Image";
		this.FileScanTargetImageMenuItem.Name = "FileScanTargetImageMenuItem";
		this.FileScanTargetImageMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FileScanTargetImageMenuItem.Text = "S&can Target Image";
		this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.EditUndoMenuItem, this.toolStripSeparator2, this.EditDetailsMenuItem, this.EditPreferencesMenuItem });
		this.editToolStripMenuItem.Name = "editToolStripMenuItem";
		this.editToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
		this.editToolStripMenuItem.Text = "&Edit";
		this.EditUndoMenuItem.Name = "EditUndoMenuItem";
		this.EditUndoMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Z | System.Windows.Forms.Keys.Control;
		this.EditUndoMenuItem.Size = new System.Drawing.Size(220, 22);
		this.EditUndoMenuItem.Text = "&Undo";
		this.toolStripSeparator2.Name = "toolStripSeparator2";
		this.toolStripSeparator2.Size = new System.Drawing.Size(217, 6);
		this.EditDetailsMenuItem.Name = "EditDetailsMenuItem";
		this.EditDetailsMenuItem.ShortcutKeys = System.Windows.Forms.Keys.D | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Control;
		this.EditDetailsMenuItem.Size = new System.Drawing.Size(220, 22);
		this.EditDetailsMenuItem.Text = "Target &Details";
		this.EditPreferencesMenuItem.Name = "EditPreferencesMenuItem";
		this.EditPreferencesMenuItem.ShortcutKeys = System.Windows.Forms.Keys.P | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Control;
		this.EditPreferencesMenuItem.Size = new System.Drawing.Size(220, 22);
		this.EditPreferencesMenuItem.Text = "&Preferences";
		this.imageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.ImageRotateMenuItem, this.ImageFlipMenuItem, this.ImageZoomMenuItem });
		this.imageToolStripMenuItem.Name = "imageToolStripMenuItem";
		this.imageToolStripMenuItem.Size = new System.Drawing.Size(52, 20);
		this.imageToolStripMenuItem.Text = "&Image";
		this.ImageRotateMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.ImageRotateRightMenuItem, this.ImageRotateLeftMenuItem });
		this.ImageRotateMenuItem.Name = "ImageRotateMenuItem";
		this.ImageRotateMenuItem.Size = new System.Drawing.Size(220, 22);
		this.ImageRotateMenuItem.Text = "&Rotate";
		this.ImageRotateRightMenuItem.Name = "ImageRotateRightMenuItem";
		this.ImageRotateRightMenuItem.ShortcutKeys = System.Windows.Forms.Keys.R | System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt;
		this.ImageRotateRightMenuItem.Size = new System.Drawing.Size(208, 22);
		this.ImageRotateRightMenuItem.Text = "&Right 90 Deg.";
		this.ImageRotateLeftMenuItem.Name = "ImageRotateLeftMenuItem";
		this.ImageRotateLeftMenuItem.ShortcutKeys = System.Windows.Forms.Keys.L | System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt;
		this.ImageRotateLeftMenuItem.Size = new System.Drawing.Size(208, 22);
		this.ImageRotateLeftMenuItem.Text = "&Left 90 Deg.";
		this.ImageFlipMenuItem.Name = "ImageFlipMenuItem";
		this.ImageFlipMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F | System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt;
		this.ImageFlipMenuItem.Size = new System.Drawing.Size(220, 22);
		this.ImageFlipMenuItem.Text = "&Flip";
		this.ImageZoomMenuItem.Name = "ImageZoomMenuItem";
		this.ImageZoomMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Z | System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt;
		this.ImageZoomMenuItem.Size = new System.Drawing.Size(220, 22);
		this.ImageZoomMenuItem.Text = "&Zoom";
		this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.VideoTutorialsMenuItem, this.toolStripSeparator4, this.HelpAboutMenuItem });
		this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
		this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
		this.helpToolStripMenuItem.Text = "&Help";
		this.VideoTutorialsMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.HelpVideoTargetCalculatorMenuItem, this.HelpVideoScanningTargetsMenuItem, this.HelpVideoManipulatingMenuItem });
		this.VideoTutorialsMenuItem.Name = "VideoTutorialsMenuItem";
		this.VideoTutorialsMenuItem.Size = new System.Drawing.Size(153, 22);
		this.VideoTutorialsMenuItem.Text = "Video &Tutorials";
		this.HelpVideoTargetCalculatorMenuItem.Name = "HelpVideoTargetCalculatorMenuItem";
		this.HelpVideoTargetCalculatorMenuItem.Size = new System.Drawing.Size(191, 22);
		this.HelpVideoTargetCalculatorMenuItem.Text = "&Target Calculator";
		this.HelpVideoScanningTargetsMenuItem.Name = "HelpVideoScanningTargetsMenuItem";
		this.HelpVideoScanningTargetsMenuItem.Size = new System.Drawing.Size(191, 22);
		this.HelpVideoScanningTargetsMenuItem.Text = "&Scanning Targets";
		this.toolStripSeparator4.Name = "toolStripSeparator4";
		this.toolStripSeparator4.Size = new System.Drawing.Size(150, 6);
		this.HelpAboutMenuItem.Name = "HelpAboutMenuItem";
		this.HelpAboutMenuItem.Size = new System.Drawing.Size(153, 22);
		this.HelpAboutMenuItem.Text = "&About";
		this.NumShotsLabel.AutoSize = true;
		this.NumShotsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NumShotsLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NumShotsLabel.Location = new System.Drawing.Point(7, 56);
		this.NumShotsLabel.Name = "NumShotsLabel";
		this.NumShotsLabel.Size = new System.Drawing.Size(62, 13);
		this.NumShotsLabel.TabIndex = 5;
		this.NumShotsLabel.Text = "Num Shots:";
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(27, 31);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(42, 13);
		this.label1.TabIndex = 6;
		this.label1.Text = "Range:";
		this.TotalShotsLabel.AutoSize = true;
		this.TotalShotsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TotalShotsLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TotalShotsLabel.Location = new System.Drawing.Point(75, 56);
		this.TotalShotsLabel.Name = "TotalShotsLabel";
		this.TotalShotsLabel.Size = new System.Drawing.Size(28, 13);
		this.TotalShotsLabel.TabIndex = 8;
		this.TotalShotsLabel.Text = "999";
		this.OutputGroupBox.Controls.Add(this.GroupBoxLabel);
		this.OutputGroupBox.Controls.Add(this.label9);
		this.OutputGroupBox.Controls.Add(this.OffsetLabel);
		this.OutputGroupBox.Controls.Add(this.label8);
		this.OutputGroupBox.Controls.Add(this.MilsLabel);
		this.OutputGroupBox.Controls.Add(this.label7);
		this.OutputGroupBox.Controls.Add(this.MOALabel);
		this.OutputGroupBox.Controls.Add(this.label5);
		this.OutputGroupBox.Controls.Add(this.GroupSizeLabel);
		this.OutputGroupBox.Controls.Add(this.label2);
		this.OutputGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.OutputGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.OutputGroupBox.Location = new System.Drawing.Point(537, 27);
		this.OutputGroupBox.Name = "OutputGroupBox";
		this.OutputGroupBox.Size = new System.Drawing.Size(519, 77);
		this.OutputGroupBox.TabIndex = 9;
		this.OutputGroupBox.TabStop = false;
		this.OutputGroupBox.Text = "Output Data";
		this.GroupBoxLabel.AutoSize = true;
		this.GroupBoxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GroupBoxLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.GroupBoxLabel.Location = new System.Drawing.Point(345, 56);
		this.GroupBoxLabel.Name = "GroupBoxLabel";
		this.GroupBoxLabel.Size = new System.Drawing.Size(121, 13);
		this.GroupBoxLabel.TabIndex = 9;
		this.GroupBoxLabel.Text = "9.999 in. x 9.999 in.";
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label9.Location = new System.Drawing.Point(286, 56);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(63, 13);
		this.label9.TabIndex = 8;
		this.label9.Text = "Group Box::";
		this.OffsetLabel.AutoSize = true;
		this.OffsetLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.OffsetLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.OffsetLabel.Location = new System.Drawing.Point(84, 56);
		this.OffsetLabel.Name = "OffsetLabel";
		this.OffsetLabel.Size = new System.Drawing.Size(189, 13);
		this.OffsetLabel.TabIndex = 7;
		this.OffsetLabel.Text = "9.999 in. Horiz. x 9.999 in. Vert.";
		this.label8.AutoSize = true;
		this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label8.Location = new System.Drawing.Point(10, 56);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(68, 13);
		this.label8.TabIndex = 6;
		this.label8.Text = "Mean Offset:";
		this.MilsLabel.AutoSize = true;
		this.MilsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.MilsLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MilsLabel.Location = new System.Drawing.Point(296, 31);
		this.MilsLabel.Name = "MilsLabel";
		this.MilsLabel.Size = new System.Drawing.Size(39, 13);
		this.MilsLabel.TabIndex = 5;
		this.MilsLabel.Text = "0.000";
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label7.Location = new System.Drawing.Point(262, 31);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(28, 13);
		this.label7.TabIndex = 4;
		this.label7.Text = "Mils:";
		this.MOALabel.AutoSize = true;
		this.MOALabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.MOALabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MOALabel.Location = new System.Drawing.Point(197, 31);
		this.MOALabel.Name = "MOALabel";
		this.MOALabel.Size = new System.Drawing.Size(39, 13);
		this.MOALabel.TabIndex = 3;
		this.MOALabel.Text = "0.000";
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label5.Location = new System.Drawing.Point(156, 31);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(34, 13);
		this.label5.TabIndex = 2;
		this.label5.Text = "MOA:";
		this.GroupSizeLabel.AutoSize = true;
		this.GroupSizeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GroupSizeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.GroupSizeLabel.Location = new System.Drawing.Point(84, 31);
		this.GroupSizeLabel.Name = "GroupSizeLabel";
		this.GroupSizeLabel.Size = new System.Drawing.Size(54, 13);
		this.GroupSizeLabel.TabIndex = 1;
		this.GroupSizeLabel.Text = "0.000 In";
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(16, 31);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(62, 13);
		this.label2.TabIndex = 0;
		this.label2.Text = "Group Size:";
		this.RangeMeasurementLabel.AutoSize = true;
		this.RangeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RangeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RangeMeasurementLabel.Location = new System.Drawing.Point(116, 31);
		this.RangeMeasurementLabel.Name = "RangeMeasurementLabel";
		this.RangeMeasurementLabel.Size = new System.Drawing.Size(34, 13);
		this.RangeMeasurementLabel.TabIndex = 10;
		this.RangeMeasurementLabel.Text = "Yards";
		this.ModeLabel.AutoSize = true;
		this.ModeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ModeLabel.Location = new System.Drawing.Point(26, 118);
		this.ModeLabel.Name = "ModeLabel";
		this.ModeLabel.Size = new System.Drawing.Size(55, 16);
		this.ModeLabel.TabIndex = 11;
		this.ModeLabel.Text = "Mode: ";
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(211, 31);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(42, 13);
		this.label3.TabIndex = 13;
		this.label3.Text = "Caliber:";
		this.CaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberCombo.FormattingEnabled = true;
		this.CaliberCombo.Location = new System.Drawing.Point(259, 28);
		this.CaliberCombo.Name = "CaliberCombo";
		this.CaliberCombo.Size = new System.Drawing.Size(251, 21);
		this.CaliberCombo.TabIndex = 14;
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label4.Location = new System.Drawing.Point(172, 56);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(81, 13);
		this.label4.TabIndex = 15;
		this.label4.Text = "Bullet Diameter:";
		this.groupBox1.Controls.Add(this.BulletDiameterLabel);
		this.groupBox1.Controls.Add(this.NumShotsLabel);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Controls.Add(this.RangeTextBox);
		this.groupBox1.Controls.Add(this.label4);
		this.groupBox1.Controls.Add(this.TotalShotsLabel);
		this.groupBox1.Controls.Add(this.CaliberCombo);
		this.groupBox1.Controls.Add(this.RangeMeasurementLabel);
		this.groupBox1.Controls.Add(this.label3);
		this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox1.Location = new System.Drawing.Point(12, 27);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(519, 77);
		this.groupBox1.TabIndex = 10;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Input Data";
		this.BulletDiameterLabel.AutoSize = true;
		this.BulletDiameterLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDiameterLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletDiameterLabel.Location = new System.Drawing.Point(259, 56);
		this.BulletDiameterLabel.Name = "BulletDiameterLabel";
		this.BulletDiameterLabel.Size = new System.Drawing.Size(39, 13);
		this.BulletDiameterLabel.TabIndex = 16;
		this.BulletDiameterLabel.Text = "0.999";
		this.TargetImageBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TargetImageBox.Location = new System.Drawing.Point(42, 148);
		this.TargetImageBox.Name = "TargetImageBox";
		this.TargetImageBox.Size = new System.Drawing.Size(984, 519);
		this.TargetImageBox.TabIndex = 12;
		this.TargetImageBox.TabStop = false;
		this.ShowScaleCheckBox.AutoSize = true;
		this.ShowScaleCheckBox.Checked = true;
		this.ShowScaleCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowScaleCheckBox.Location = new System.Drawing.Point(274, 119);
		this.ShowScaleCheckBox.Name = "ShowScaleCheckBox";
		this.ShowScaleCheckBox.Size = new System.Drawing.Size(83, 17);
		this.ShowScaleCheckBox.TabIndex = 13;
		this.ShowScaleCheckBox.Text = "Show Scale";
		this.ShowScaleCheckBox.UseVisualStyleBackColor = true;
		this.ShowAimPointCheckBox.AutoSize = true;
		this.ShowAimPointCheckBox.Checked = true;
		this.ShowAimPointCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowAimPointCheckBox.Location = new System.Drawing.Point(368, 119);
		this.ShowAimPointCheckBox.Name = "ShowAimPointCheckBox";
		this.ShowAimPointCheckBox.Size = new System.Drawing.Size(100, 17);
		this.ShowAimPointCheckBox.TabIndex = 14;
		this.ShowAimPointCheckBox.Text = "Show Aim Point";
		this.ShowAimPointCheckBox.UseVisualStyleBackColor = true;
		this.ShowOffsetCheckBox.AutoSize = true;
		this.ShowOffsetCheckBox.Checked = true;
		this.ShowOffsetCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowOffsetCheckBox.Location = new System.Drawing.Point(479, 119);
		this.ShowOffsetCheckBox.Name = "ShowOffsetCheckBox";
		this.ShowOffsetCheckBox.Size = new System.Drawing.Size(114, 17);
		this.ShowOffsetCheckBox.TabIndex = 15;
		this.ShowOffsetCheckBox.Text = "Show Mean Offset";
		this.ShowOffsetCheckBox.UseVisualStyleBackColor = true;
		this.ShowExtremesCheckBox.AutoSize = true;
		this.ShowExtremesCheckBox.Checked = true;
		this.ShowExtremesCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowExtremesCheckBox.Location = new System.Drawing.Point(604, 119);
		this.ShowExtremesCheckBox.Name = "ShowExtremesCheckBox";
		this.ShowExtremesCheckBox.Size = new System.Drawing.Size(131, 17);
		this.ShowExtremesCheckBox.TabIndex = 17;
		this.ShowExtremesCheckBox.Text = "Show Group Extremes";
		this.ShowExtremesCheckBox.UseVisualStyleBackColor = true;
		this.ShowGroupBoxCheckBox.AutoSize = true;
		this.ShowGroupBoxCheckBox.Checked = true;
		this.ShowGroupBoxCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowGroupBoxCheckBox.Location = new System.Drawing.Point(746, 119);
		this.ShowGroupBoxCheckBox.Name = "ShowGroupBoxCheckBox";
		this.ShowGroupBoxCheckBox.Size = new System.Drawing.Size(106, 17);
		this.ShowGroupBoxCheckBox.TabIndex = 18;
		this.ShowGroupBoxCheckBox.Text = "Show Group Box";
		this.ShowGroupBoxCheckBox.UseVisualStyleBackColor = true;
		this.ShowShotNumCheckBox.AutoSize = true;
		this.ShowShotNumCheckBox.Checked = true;
		this.ShowShotNumCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowShotNumCheckBox.Location = new System.Drawing.Point(863, 119);
		this.ShowShotNumCheckBox.Name = "ShowShotNumCheckBox";
		this.ShowShotNumCheckBox.Size = new System.Drawing.Size(95, 17);
		this.ShowShotNumCheckBox.TabIndex = 19;
		this.ShowShotNumCheckBox.Text = "Show Shot #'s";
		this.ShowShotNumCheckBox.UseVisualStyleBackColor = true;
		this.RangeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.RangeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RangeTextBox.Location = new System.Drawing.Point(75, 28);
		this.RangeTextBox.MaxLength = 4;
		this.RangeTextBox.MaxValue = 0;
		this.RangeTextBox.MinValue = 5;
		this.RangeTextBox.Name = "RangeTextBox";
		this.RangeTextBox.Required = false;
		this.RangeTextBox.Size = new System.Drawing.Size(35, 20);
		this.RangeTextBox.TabIndex = 7;
		this.RangeTextBox.Text = "9999";
		this.RangeTextBox.ToolTip = "";
		this.RangeTextBox.Value = 9999;
		this.HelpVideoManipulatingMenuItem.Name = "HelpVideoManipulatingMenuItem";
		this.HelpVideoManipulatingMenuItem.Size = new System.Drawing.Size(191, 22);
		this.HelpVideoManipulatingMenuItem.Text = "&Manupulating Targets";
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.FormCancelButton;
		base.ClientSize = new System.Drawing.Size(1043, 758);
		base.ControlBox = false;
		base.Controls.Add(this.ShowShotNumCheckBox);
		base.Controls.Add(this.ShowGroupBoxCheckBox);
		base.Controls.Add(this.ShowExtremesCheckBox);
		base.Controls.Add(this.ShowOffsetCheckBox);
		base.Controls.Add(this.ShowAimPointCheckBox);
		base.Controls.Add(this.ShowScaleCheckBox);
		base.Controls.Add(this.TargetImageBox);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.ModeLabel);
		base.Controls.Add(this.OutputGroupBox);
		base.Controls.Add(this.TargetCalculatorMenuStrip);
		base.Controls.Add(this.OKButton);
		base.Controls.Add(this.FormCancelButton);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MainMenuStrip = this.TargetCalculatorMenuStrip;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(1024, 768);
		base.Name = "cTargetCalculatorForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Target Calculator";
		this.TargetCalculatorMenuStrip.ResumeLayout(false);
		this.TargetCalculatorMenuStrip.PerformLayout();
		this.OutputGroupBox.ResumeLayout(false);
		this.OutputGroupBox.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.TargetImageBox).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
