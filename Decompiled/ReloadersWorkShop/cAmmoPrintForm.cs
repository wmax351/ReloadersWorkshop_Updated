using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cAmmoPrintForm : Form
{
	private bool m_fInitialized;

	private cAmmo m_Ammo;

	private cDataFiles m_DataFiles;

	private PrintDocument m_PrintDocument = new PrintDocument();

	private int m_nStartLabel;

	private int m_nNumCopies;

	private string m_strBulletWeightFormat = "{0:F1}";

	private string m_strDimensionFormat = "{0:F1}";

	private IContainer components;

	private PictureBox LabelImage;

	private GroupBox LabelFormatGroup;

	private ComboBox PaperComboBox;

	private Label label2;

	private PictureBox PageImageBox;

	private RadioButton TestShotBlanksRadioButton;

	private Label label1;

	private Button CancelPrintButton;

	private Button PrintButton;

	private RadioButton TestDataRadioButton;

	private cIntegerValueTextBox NumLabelsTextBox;

	public cAmmoPrintForm(cAmmo FactoryAmmo, cDataFiles DataFiles)
	{
		InitializeComponent();
		m_Ammo = FactoryAmmo;
		m_DataFiles = DataFiles;
		NumLabelsTextBox.TextChanged += OnNumLabelsTextChanged;
		PrintButton.Click += PrintButtonClicked;
		PaperComboBox.SelectedIndexChanged += OnPaperChanged;
		PageImageBox.MouseClick += OnPageImageClicked;
		m_PrintDocument.PrintPage += OnPrintPage;
		TestShotBlanksRadioButton.Click += OnTestShotBlanksClicked;
		TestDataRadioButton.Click += OnTestDataClicked;
		PaperComboBox.SelectedIndex = m_DataFiles.Preferences.BatchPrintPaper;
		m_nStartLabel = m_DataFiles.Preferences.BatchPrintStartLabel;
		NumLabelsTextBox.Value = 1;
		if (m_DataFiles.Preferences.BatchPrintPaper != 1)
		{
			TestShotBlanksRadioButton.Checked = true;
		}
		else
		{
			TestShotBlanksRadioButton.Checked = false;
		}
		TestDataRadioButton.Checked = false;
		SetClientSizeCore(LabelFormatGroup.Location.X + LabelFormatGroup.Width + 10, CancelPrintButton.Location.Y + CancelPrintButton.Height + 20);
		CreatePageImage();
		m_fInitialized = true;
		UpdateButtons();
		DrawLabelImage(LabelRectangle());
		NumLabelsTextBox.Focus();
	}

	private void CreatePageImage()
	{
		Size size = PageImageBox.Size;
		Bitmap image = new Bitmap(size.Width, size.Height);
		Graphics graphics = Graphics.FromImage(image);
		graphics.FillRectangle(Brushes.White, 0, 0, size.Width, size.Height);
		switch (PaperComboBox.SelectedIndex)
		{
		case 0:
		case 3:
		{
			graphics.DrawLine(Pens.Black, size.Width / 2, 0, size.Width / 2, size.Height);
			for (int i = 0; i < size.Height / 3; i++)
			{
				graphics.DrawLine(Pens.Black, 0, (i + 1) * size.Height / 3, size.Width, (i + 1) * size.Height / 3);
			}
			break;
		}
		case 1:
		case 2:
			graphics.DrawLine(Pens.Black, 0, size.Height / 2, size.Width, size.Height / 2);
			break;
		}
		Rectangle rect = new Rectangle(0, 0, 0, 0);
		Font font = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		for (int j = 0; j < 6; j++)
		{
			switch (PaperComboBox.SelectedIndex)
			{
			case 0:
			case 3:
			{
				if (m_nStartLabel > 5)
				{
					m_nStartLabel = 0;
					m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
				}
				rect.X = j % 2 * (size.Width / 2) + 1;
				rect.Y = j / 2 * (size.Height / 3) + 1;
				rect.Width = size.Width / 2 - 2;
				rect.Height = size.Height / 3 - 2;
				if (j == m_nStartLabel)
				{
					graphics.FillRectangle(Brushes.LightGray, rect);
				}
				string s = $"{j + 1:G0}";
				SizeF sizeF = graphics.MeasureString(s, font);
				float num = (float)rect.X + (float)((double)(float)rect.Width / 2.0) - sizeF.Width / 2f;
				float num2 = (float)rect.Y + (float)((double)(float)rect.Height / 2.0) - sizeF.Height / 2f;
				graphics.DrawString(s, font, Brushes.Black, num, num2);
				break;
			}
			case 1:
			case 2:
				if (j <= 1)
				{
					if (m_nStartLabel > 1)
					{
						m_nStartLabel = 0;
						m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
					}
					rect.X = 1;
					rect.Y = j * (size.Height / 2) + 1;
					rect.Width = size.Width;
					rect.Height = size.Height / 2 - 2;
					if (j == m_nStartLabel)
					{
						graphics.FillRectangle(Brushes.LightGray, rect);
					}
					string s = $"{j + 1:G0}";
					SizeF sizeF = graphics.MeasureString(s, font);
					float num = (float)rect.X + (float)((double)(float)rect.Width / 2.0) - sizeF.Width / 2f;
					float num2 = (float)rect.Y + (float)((double)(float)rect.Height / 2.0) - sizeF.Height / 2f;
					graphics.DrawString(s, font, Brushes.Black, num, num2);
				}
				break;
			}
		}
		PageImageBox.Image = image;
	}

	private void DrawLabel(Rectangle LabelRect, Graphics Graphics)
	{
		cCaliber.CurrentFirearmType = m_Ammo.FirearmType;
		m_strBulletWeightFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.BulletWeight);
		m_strDimensionFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.Dimension);
		Font font = new Font("Trebuchet MS", 10f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		new Font("Trebuchet MS", 8f, FontStyle.Underline);
		Font font3 = new Font("Trebuchet MS", 8f, FontStyle.Bold);
		if (PaperComboBox.SelectedIndex != 3)
		{
			Graphics.FillRectangle(Brushes.LightBlue, LabelRect.X, LabelRect.Y, LabelRect.Width, (int)((double)font.Height * 4.5));
		}
		Graphics.DrawLine(Pens.Black, LabelRect.X, LabelRect.Y + (int)((double)font.Height * 4.5) + 1, LabelRect.X + LabelRect.Width, LabelRect.Y + (int)((double)font.Height * 4.5) + 1);
		float num = LabelRect.X;
		float num2 = LabelRect.Y;
		Graphics.DrawString($"{m_Ammo.ToShortString()}", font, Brushes.Black, num, num2);
		num2 += (float)font.Height;
		Graphics.DrawString($"{m_Ammo.Type}", font, Brushes.Black, num, num2);
		num2 += (float)font.Height * 2f;
		Graphics.DrawString($"{m_Ammo.Caliber.ToString()}", font, Brushes.Black, num, num2);
		num2 = (float)LabelRect.Y + (float)((double)font.Height * 5.0);
		num += (float)(int)Graphics.MeasureString("Ballistic Coefficient: ", font2).Width;
		float num3 = num + 10f;
		SizeF sizeF = Graphics.MeasureString("Bullet Weight: ", font2);
		num = num3 - sizeF.Width;
		Graphics.DrawString("Bullet Weight:", font2, Brushes.Black, num, num2);
		num2 -= (float)(int)(Graphics.MeasureString("Bullet Weight: ", font3).Height - sizeF.Height);
		string s = string.Format(m_strBulletWeightFormat + " {1}", cDataFiles.StandardToMetric(m_Ammo.BulletWeight, cDataFiles.eDataType.BulletWeight), cDataFiles.MetricString(cDataFiles.eDataType.BulletWeight));
		Graphics.DrawString(s, font3, Brushes.Black, num3, num2);
		float num4 = num3 + Graphics.MeasureString(s, font3).Width + 15f;
		s = "Bullet Diameter: ";
		Graphics.DrawString(s, font2, Brushes.Black, num4, num2);
		SizeF sizeF2 = Graphics.MeasureString(s, font3);
		num = num4 + sizeF2.Width;
		num2 -= (float)(int)(sizeF2.Height - sizeF.Height);
		s = string.Format(m_strDimensionFormat + " {1}", cDataFiles.StandardToMetric(m_Ammo.BulletDiameter, cDataFiles.eDataType.Dimension), cDataFiles.MetricString(cDataFiles.eDataType.Dimension));
		Graphics.DrawString(s, font3, Brushes.Black, num, num2);
		num = LabelRect.X;
		num2 += (float)font3.Height;
		sizeF = Graphics.MeasureString("Ballistic Coefficient: ", font2);
		num = num3 - sizeF.Width;
		Graphics.DrawString("Ballistic Coefficient:", font2, Brushes.Black, num, num2);
		num2 -= (float)(int)(Graphics.MeasureString("Ballistic Coefficient: ", font3).Height - sizeF.Height);
		Graphics.DrawString($"{m_Ammo.BallisticCoefficient:F3}", font3, Brushes.Black, num3, num2);
		num2 += (float)((double)font3.Height * 1.5);
		if (TestShotBlanksRadioButton.Checked)
		{
			num = LabelRect.X;
			Graphics.DrawString("Test Shots (Muzzle Vel.)", font3, Brushes.Black, num, num2);
			string text = "____________";
			s = "Best Group: " + text;
			sizeF2 = Graphics.MeasureString(s, font3);
			num = (float)(LabelRect.X + LabelRect.Width) - sizeF.Width - 10f;
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			num = LabelRect.X;
			num2 += (float)font3.Height * 1.5f;
			float num5 = num2;
			int num6 = 1;
			s = $"{num6:G0} {text}  ";
			SizeF sizeF3 = Graphics.MeasureString(s, font2);
			while (num + sizeF3.Width < (float)(LabelRect.X + LabelRect.Width))
			{
				if (num2 + sizeF3.Height > (float)(LabelRect.Y + LabelRect.Height))
				{
					num2 = num5;
					num += sizeF3.Width;
					continue;
				}
				s = $"{num6++:G0} {text}  ";
				sizeF3 = Graphics.MeasureString(s, font2);
				Graphics.DrawString(s, font2, Brushes.Black, num, num2);
				num2 += (float)font2.Height * 1.5f;
			}
		}
		if (!TestDataRadioButton.Checked)
		{
			return;
		}
		num = LabelRect.X;
		s = "Test Data";
		Graphics.DrawString(s, font3, Brushes.Black, num, num2);
		num2 += (float)((double)font3.Height * 1.25);
		foreach (cAmmoTest test in m_Ammo.TestList)
		{
			cTestStatistics cTestStatistics2 = new cTestStatistics(test.TestShotList);
			num = LabelRect.X;
			s = "Date: ";
			Graphics.DrawString(s, font2, Brushes.Black, num, num2);
			sizeF = Graphics.MeasureString(s, font2);
			sizeF2 = Graphics.MeasureString(s, font3);
			num += sizeF.Width;
			num2 -= sizeF2.Height - sizeF.Height;
			s = $"{test.TestDate.ToShortDateString()}   ";
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			sizeF2 = Graphics.MeasureString(s, font3);
			num += sizeF2.Width;
			num2 += sizeF2.Height - sizeF.Height;
			s = "Muzzel Vel.: ";
			num3 = num + Graphics.MeasureString(s, font2).Width;
			s = "Firearm: ";
			sizeF = Graphics.MeasureString(s, font2);
			Graphics.DrawString(s, font2, Brushes.Black, num3 - sizeF.Width, num2);
			sizeF = Graphics.MeasureString(s, font2);
			sizeF2 = Graphics.MeasureString(s, font3);
			num = num3;
			num2 -= sizeF2.Height - sizeF.Height;
			s = string.Format("{0}", (test.Firearm != null) ? test.Firearm.ToString() : "Factory");
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			sizeF2 = Graphics.MeasureString(s, font3);
			num += sizeF2.Width;
			num2 += sizeF2.Height;
			s = "Muzzle Vel.: ";
			sizeF = Graphics.MeasureString(s, font2);
			num = num3 - sizeF.Width;
			Graphics.DrawString(s, font2, Brushes.Black, num, num2);
			sizeF2 = Graphics.MeasureString(s, font3);
			num += sizeF.Width;
			num2 -= sizeF2.Height - sizeF.Height;
			s = $"{((test.Firearm != null) ? cDataFiles.StandardToMetric(cTestStatistics2.AverageVelocity, cDataFiles.eDataType.Velocity) : cDataFiles.StandardToMetric(test.MuzzleVelocity, cDataFiles.eDataType.Velocity)):F0} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)}";
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			num2 += Graphics.MeasureString(s, font3).Height * 1.25f;
			if (num2 > (float)(LabelRect.Y + LabelRect.Height))
			{
				break;
			}
		}
	}

	private void DrawLabelImage(Rectangle LabelRect)
	{
		Bitmap image = new Bitmap(LabelRect.Width, LabelRect.Height);
		Graphics graphics = Graphics.FromImage(image);
		graphics.FillRectangle(Brushes.White, LabelRect);
		DrawLabel(LabelRect, graphics);
		LabelImage.Image = image;
	}

	private Rectangle LabelRectangle()
	{
		Rectangle result = new Rectangle(0, 0, 0, 0);
		if (LabelImage.Image == null)
		{
			LabelImage.Image = new Bitmap(1920, 1080);
		}
		Graphics graphics = Graphics.FromImage(LabelImage.Image);
		switch (PaperComboBox.SelectedIndex)
		{
		case 0:
		case 3:
			result.Width = (int)((double)graphics.DpiX * 4.0);
			result.Height = (int)(graphics.DpiY * 3.25f);
			break;
		case 1:
			result.Width = (int)((double)graphics.DpiX * 3.625);
			result.Height = (int)((double)graphics.DpiY * 2.0);
			break;
		case 2:
			result.Width = (int)((double)graphics.DpiX * 4.0);
			result.Height = (int)((double)graphics.DpiY * 3.0);
			break;
		}
		return result;
	}

	private void OnTestDataClicked(object sender, EventArgs e)
	{
		TestDataRadioButton.Checked = !TestDataRadioButton.Checked;
		if (TestDataRadioButton.Checked)
		{
			TestShotBlanksRadioButton.Checked = false;
		}
		DrawLabelImage(LabelRectangle());
		UpdateButtons();
	}

	private void OnNumLabelsTextChanged(object sender, EventArgs e)
	{
		m_nNumCopies = NumLabelsTextBox.Value;
		UpdateButtons();
	}

	private void OnPageImageClicked(object sender, MouseEventArgs e)
	{
		m_nStartLabel = 0;
		switch (PaperComboBox.SelectedIndex)
		{
		case 0:
		case 3:
			m_nStartLabel += e.Y / (PageImageBox.Height / 3) * 2;
			m_nStartLabel += e.X / (PageImageBox.Width / 2);
			break;
		case 1:
		case 2:
			m_nStartLabel += e.Y / (PageImageBox.Height / 2);
			break;
		}
		m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
		CreatePageImage();
	}

	private void OnPaperChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.BatchPrintPaper = PaperComboBox.SelectedIndex;
			m_nStartLabel = 0;
			m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
		}
		if (PaperComboBox.SelectedIndex == 1)
		{
			TestDataRadioButton.Checked = false;
			TestShotBlanksRadioButton.Checked = false;
		}
		CreatePageImage();
		Rectangle labelRect = LabelRectangle();
		int num = labelRect.Width;
		num = ((labelRect.Width >= LabelFormatGroup.Width) ? (labelRect.Width + 24) : (LabelFormatGroup.Width + 24));
		LabelImage.Size = labelRect.Size;
		LabelImage.Location = new Point(ClientSize.Width / 2 - LabelImage.Size.Width / 2, LabelImage.Location.Y);
		LabelFormatGroup.Location = new Point(12, LabelImage.Location.Y + LabelImage.Height + 6);
		PrintButton.Location = new Point(PrintButton.Location.X, LabelFormatGroup.Location.Y + LabelFormatGroup.Height + 20);
		CancelPrintButton.Location = new Point(CancelPrintButton.Location.X, LabelFormatGroup.Location.Y + LabelFormatGroup.Height + 20);
		ClientSize = new Size(num, PrintButton.Location.Y + PrintButton.Size.Height + 20);
		DrawLabelImage(labelRect);
		UpdateButtons();
	}

	private void OnPrintPage(object sender, PrintPageEventArgs e)
	{
		int num = 0;
		switch (PaperComboBox.SelectedIndex)
		{
		case 0:
		case 3:
			if (m_nStartLabel > 5)
			{
				m_nStartLabel = 0;
				m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
			}
			num = 6 - m_nStartLabel;
			break;
		case 1:
		case 2:
			if (m_nStartLabel > 1)
			{
				m_nStartLabel = 0;
				m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
			}
			num = 2 - m_nStartLabel;
			break;
		}
		if (num > m_nNumCopies)
		{
			num = m_nNumCopies;
		}
		Rectangle pageBounds = e.PageBounds;
		double num2 = 8.5;
		double num3 = 11.0;
		if (PaperComboBox.SelectedIndex == 1 || PaperComboBox.SelectedIndex == 2)
		{
			num2 = 4.0;
			num3 = 6.0;
		}
		int num4 = (int)((double)pageBounds.Width / num2);
		int num5 = (int)((double)pageBounds.Height / num3);
		pageBounds.Width -= (int)((double)e.PageSettings.HardMarginX * 2.0);
		pageBounds.Height -= (int)((double)e.PageSettings.HardMarginY * 2.0);
		while (num > 0)
		{
			Rectangle labelRect = new Rectangle(0, 0, e.PageBounds.Width, e.PageBounds.Height);
			switch (PaperComboBox.SelectedIndex)
			{
			case 0:
			case 3:
				if (m_nStartLabel > 5)
				{
					m_nStartLabel = 0;
					m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
				}
				labelRect.X = (int)((float)num4 * 4.15f) * (m_nStartLabel % 2) + (int)(0.2f * (float)num4);
				labelRect.Y = (int)((float)num5 * 3.375f) * (m_nStartLabel / 2) + (int)(0.5f * (float)num5);
				labelRect.Width = num4 * 4 - (int)((double)e.PageSettings.HardMarginX * 2.0);
				labelRect.Height = (int)((float)num5 * 3.25f) - (int)((double)e.PageSettings.HardMarginY * 2.0);
				break;
			case 1:
				if (m_nStartLabel > 1)
				{
					m_nStartLabel = 0;
					m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
				}
				labelRect.X = (int)((float)num4 * 0.25f - e.PageSettings.HardMarginX);
				labelRect.Y = (int)(0.625f * (float)num5) + (int)((float)num5 * 2.75f) * m_nStartLabel;
				labelRect.Width = (int)((double)(float)num4 * 3.625) - (int)((double)e.PageSettings.HardMarginX * 2.0);
				labelRect.Height = num5 * 2 - (int)e.PageSettings.HardMarginY;
				break;
			case 2:
				if (m_nStartLabel > 1)
				{
					m_nStartLabel = 0;
					m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
				}
				labelRect.X = 0;
				labelRect.Y = num5 * 3 * m_nStartLabel;
				labelRect.Width = num4 * 4 - (int)((double)e.PageSettings.HardMarginX * 2.0);
				labelRect.Height = num5 * 3 - (int)((double)e.PageSettings.HardMarginY * 2.0);
				break;
			}
			e.Graphics.DrawRectangle(Pens.Black, labelRect.X, labelRect.Y, labelRect.Width, labelRect.Height);
			labelRect.X++;
			labelRect.Y++;
			labelRect.Width -= 2;
			labelRect.Height -= 2;
			DrawLabel(labelRect, e.Graphics);
			m_nStartLabel++;
			m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
			num--;
			m_nNumCopies--;
		}
		if (m_nNumCopies > 0)
		{
			e.HasMorePages = true;
		}
		else
		{
			e.HasMorePages = false;
		}
	}

	private void OnTestShotBlanksClicked(object sender, EventArgs e)
	{
		TestShotBlanksRadioButton.Checked = !TestShotBlanksRadioButton.Checked;
		if (TestShotBlanksRadioButton.Checked)
		{
			TestDataRadioButton.Checked = false;
		}
		DrawLabelImage(LabelRectangle());
		UpdateButtons();
	}

	private void PrintButtonClicked(object sender, EventArgs e)
	{
		if (new PrintDialog
		{
			Document = m_PrintDocument,
			AllowPrintToFile = false,
			AllowSomePages = false,
			AllowCurrentPage = false,
			AllowSelection = false
		}.ShowDialog() == DialogResult.OK)
		{
			m_nNumCopies = NumLabelsTextBox.Value;
			if (!NumLabelsTextBox.ValueOK)
			{
				MessageBox.Show("Invalid Number of Labels Entered", "Input Data Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			m_PrintDocument.Print();
			CreatePageImage();
		}
	}

	private void UpdateButtons()
	{
		if (m_fInitialized)
		{
			_ = NumLabelsTextBox.Value;
			if (!NumLabelsTextBox.ValueOK)
			{
				PrintButton.Enabled = false;
			}
			else
			{
				PrintButton.Enabled = true;
			}
			if (PaperComboBox.SelectedIndex != 1)
			{
				TestShotBlanksRadioButton.Enabled = true;
				TestDataRadioButton.Enabled = true;
			}
			else
			{
				TestShotBlanksRadioButton.Enabled = false;
				TestDataRadioButton.Enabled = false;
			}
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
		this.LabelImage = new System.Windows.Forms.PictureBox();
		this.LabelFormatGroup = new System.Windows.Forms.GroupBox();
		this.NumLabelsTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.PaperComboBox = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.TestDataRadioButton = new System.Windows.Forms.RadioButton();
		this.PageImageBox = new System.Windows.Forms.PictureBox();
		this.TestShotBlanksRadioButton = new System.Windows.Forms.RadioButton();
		this.label1 = new System.Windows.Forms.Label();
		this.CancelPrintButton = new System.Windows.Forms.Button();
		this.PrintButton = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.LabelImage).BeginInit();
		this.LabelFormatGroup.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PageImageBox).BeginInit();
		base.SuspendLayout();
		this.LabelImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LabelImage.Location = new System.Drawing.Point(10, 16);
		this.LabelImage.Name = "LabelImage";
		this.LabelImage.Size = new System.Drawing.Size(482, 263);
		this.LabelImage.TabIndex = 17;
		this.LabelImage.TabStop = false;
		this.LabelFormatGroup.Controls.Add(this.NumLabelsTextBox);
		this.LabelFormatGroup.Controls.Add(this.PaperComboBox);
		this.LabelFormatGroup.Controls.Add(this.label2);
		this.LabelFormatGroup.Controls.Add(this.TestDataRadioButton);
		this.LabelFormatGroup.Controls.Add(this.PageImageBox);
		this.LabelFormatGroup.Controls.Add(this.TestShotBlanksRadioButton);
		this.LabelFormatGroup.Controls.Add(this.label1);
		this.LabelFormatGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LabelFormatGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.LabelFormatGroup.Location = new System.Drawing.Point(10, 285);
		this.LabelFormatGroup.Name = "LabelFormatGroup";
		this.LabelFormatGroup.Size = new System.Drawing.Size(482, 186);
		this.LabelFormatGroup.TabIndex = 0;
		this.LabelFormatGroup.TabStop = false;
		this.LabelFormatGroup.Text = "Label Format";
		this.NumLabelsTextBox.BackColor = System.Drawing.Color.LightPink;
		this.NumLabelsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NumLabelsTextBox.Location = new System.Drawing.Point(107, 46);
		this.NumLabelsTextBox.MaxLength = 2;
		this.NumLabelsTextBox.MaxValue = 99;
		this.NumLabelsTextBox.MinValue = 1;
		this.NumLabelsTextBox.Name = "NumLabelsTextBox";
		this.NumLabelsTextBox.Required = false;
		this.NumLabelsTextBox.Size = new System.Drawing.Size(38, 20);
		this.NumLabelsTextBox.TabIndex = 1;
		this.NumLabelsTextBox.Text = "0";
		this.NumLabelsTextBox.ToolTip = "";
		this.NumLabelsTextBox.Value = 0;
		this.PaperComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.PaperComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PaperComboBox.FormattingEnabled = true;
		this.PaperComboBox.Items.AddRange(new object[4] { "8.5\" x 11\" Letter (Six 4\" x 3.33\" labels per sheet)", "Avery 5444 (Two 4\" x 2\" labels per sheet)", "Avery 5453 (Two 4\" x 3\" labels per sheet)", "Avery 6482 (Six 4\" x 3.33\" labels per sheet)" });
		this.PaperComboBox.Location = new System.Drawing.Point(107, 21);
		this.PaperComboBox.Name = "PaperComboBox";
		this.PaperComboBox.Size = new System.Drawing.Size(256, 21);
		this.PaperComboBox.TabIndex = 0;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(63, 24);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(38, 13);
		this.label2.TabIndex = 4;
		this.label2.Text = "Paper:";
		this.TestDataRadioButton.AutoCheck = false;
		this.TestDataRadioButton.AutoSize = true;
		this.TestDataRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.TestDataRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TestDataRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TestDataRadioButton.Location = new System.Drawing.Point(41, 97);
		this.TestDataRadioButton.Name = "TestDataRadioButton";
		this.TestDataRadioButton.Size = new System.Drawing.Size(75, 17);
		this.TestDataRadioButton.TabIndex = 3;
		this.TestDataRadioButton.TabStop = true;
		this.TestDataRadioButton.Text = "Test Data:";
		this.TestDataRadioButton.UseVisualStyleBackColor = true;
		this.PageImageBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PageImageBox.Location = new System.Drawing.Point(373, 21);
		this.PageImageBox.Name = "PageImageBox";
		this.PageImageBox.Size = new System.Drawing.Size(100, 150);
		this.PageImageBox.TabIndex = 6;
		this.PageImageBox.TabStop = false;
		this.TestShotBlanksRadioButton.AutoCheck = false;
		this.TestShotBlanksRadioButton.AutoSize = true;
		this.TestShotBlanksRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.TestShotBlanksRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TestShotBlanksRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TestShotBlanksRadioButton.Location = new System.Drawing.Point(7, 74);
		this.TestShotBlanksRadioButton.Name = "TestShotBlanksRadioButton";
		this.TestShotBlanksRadioButton.Size = new System.Drawing.Size(109, 17);
		this.TestShotBlanksRadioButton.TabIndex = 2;
		this.TestShotBlanksRadioButton.TabStop = true;
		this.TestShotBlanksRadioButton.Text = "Test Shot Blanks:";
		this.TestShotBlanksRadioButton.UseVisualStyleBackColor = true;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(35, 51);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(66, 13);
		this.label1.TabIndex = 7;
		this.label1.Text = "Num Labels:";
		this.CancelPrintButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.CancelPrintButton.Location = new System.Drawing.Point(271, 490);
		this.CancelPrintButton.Name = "CancelPrintButton";
		this.CancelPrintButton.Size = new System.Drawing.Size(75, 23);
		this.CancelPrintButton.TabIndex = 2;
		this.CancelPrintButton.Text = "Cancel";
		this.CancelPrintButton.UseVisualStyleBackColor = true;
		this.PrintButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.PrintButton.Location = new System.Drawing.Point(160, 490);
		this.PrintButton.Name = "PrintButton";
		this.PrintButton.Size = new System.Drawing.Size(75, 23);
		this.PrintButton.TabIndex = 1;
		this.PrintButton.Text = "Print";
		this.PrintButton.UseVisualStyleBackColor = true;
		base.AcceptButton = this.PrintButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.CancelPrintButton;
		base.ClientSize = new System.Drawing.Size(506, 528);
		base.ControlBox = false;
		base.Controls.Add(this.LabelImage);
		base.Controls.Add(this.LabelFormatGroup);
		base.Controls.Add(this.CancelPrintButton);
		base.Controls.Add(this.PrintButton);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cAmmoPrintForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Print Ammo Label";
		((System.ComponentModel.ISupportInitialize)this.LabelImage).EndInit();
		this.LabelFormatGroup.ResumeLayout(false);
		this.LabelFormatGroup.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PageImageBox).EndInit();
		base.ResumeLayout(false);
	}
}
