using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cBatchPrintForm : Form
{
	private enum ePaper
	{
		Letter,
		Avery5444,
		Avery5453,
		Avery6464,
		Avery6482
	}

	private bool m_fInitialized;

	private cBatchList m_BatchList = new cBatchList();

	private cDataFiles m_DataFiles;

	private PrintDocument m_PrintDocument = new PrintDocument();

	private int m_nStartLabel;

	private int m_nNumCopies;

	private IContainer components;

	private Button BatchPrintButton;

	private Button BatchPrintCancelButton;

	private ComboBox PaperComboBox;

	private PictureBox PageImageBox;

	private Label label1;

	private RadioButton TestShotBlanksRadioButton;

	private RadioButton LoadDataTestRadioButton;

	private RadioButton BatchTestRadioButton;

	private GroupBox LabelFormatGroupBox;

	private PictureBox LabelImage;

	private cIntegerValueTextBox NumLabelsTextBox;

	private Label PerBatchLabel;

	public cBatchPrintForm(cBatchList BatchList, cDataFiles DataFiles)
	{
		InitializeComponent();
		m_BatchList = BatchList;
		m_DataFiles = DataFiles;
		SetClientSizeCore(LabelFormatGroupBox.Location.X + LabelFormatGroupBox.Width + 10, BatchPrintCancelButton.Location.Y + BatchPrintCancelButton.Height + 20);
		if (m_BatchList.Count == 1)
		{
			Text = $"Print Batch #{m_BatchList[0].BatchID:G0} Labels";
			PerBatchLabel.Visible = false;
		}
		else
		{
			Text = $"Print Checked Batch Labels ({m_BatchList.Count:G0})";
		}
		NumLabelsTextBox.TextChanged += OnNumLabelsTextChanged;
		BatchPrintButton.Click += PrintButtonClicked;
		PaperComboBox.SelectedIndexChanged += OnPaperChanged;
		PageImageBox.MouseClick += OnPageImageClicked;
		m_PrintDocument.PrintPage += OnPrintPage;
		TestShotBlanksRadioButton.Click += OnTestShotBlanksClicked;
		LoadDataTestRadioButton.Click += OnLoadDataTestClicked;
		BatchTestRadioButton.Click += OnBatchTestClicked;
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
		LoadDataTestRadioButton.Checked = false;
		BatchTestRadioButton.Checked = false;
		CreatePageImage();
		m_fInitialized = true;
		UpdateButtons();
		DrawLabelImage(m_BatchList[0], LabelRectangle());
		NumLabelsTextBox.Focus();
	}

	private void CreatePageImage()
	{
		Size size = PageImageBox.Size;
		Bitmap image = new Bitmap(size.Width, size.Height);
		Graphics graphics = Graphics.FromImage(image);
		graphics.FillRectangle(Brushes.White, 0, 0, size.Width, size.Height);
		switch ((ePaper)PaperComboBox.SelectedIndex)
		{
		case ePaper.Letter:
		case ePaper.Avery6464:
		case ePaper.Avery6482:
		{
			graphics.DrawLine(Pens.Black, size.Width / 2, 0, size.Width / 2, size.Height);
			for (int i = 0; i < size.Height / 3; i++)
			{
				graphics.DrawLine(Pens.Black, 0, (i + 1) * size.Height / 3, size.Width, (i + 1) * size.Height / 3);
			}
			break;
		}
		case ePaper.Avery5444:
		case ePaper.Avery5453:
			graphics.DrawLine(Pens.Black, 0, size.Height / 2, size.Width, size.Height / 2);
			break;
		}
		Rectangle rect = new Rectangle(0, 0, 0, 0);
		Font font = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		for (int j = 0; j < 6; j++)
		{
			switch ((ePaper)PaperComboBox.SelectedIndex)
			{
			case ePaper.Letter:
			case ePaper.Avery6464:
			case ePaper.Avery6482:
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
			case ePaper.Avery5444:
			case ePaper.Avery5453:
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

	private void DrawLabel(cBatch Batch, Rectangle LabelRect, Graphics Graphics)
	{
		cCaliber.CurrentFirearmType = Batch.Load.FirearmType;
		bool compact = PaperComboBox.SelectedIndex == (int)ePaper.Avery5444
			|| (PaperComboBox.SelectedIndex == (int)ePaper.Avery6464 && TestShotBlanksRadioButton.Checked);
		using Font font = new Font("Trebuchet MS", compact ? 8f : 10f, FontStyle.Bold);
		using Font font2 = new Font("Trebuchet MS", compact ? 6.5f : 8f, FontStyle.Regular);
		using Font font3 = new Font("Trebuchet MS", compact ? 6.5f : 8f, FontStyle.Bold);
		if (PaperComboBox.SelectedIndex != 4)
		{
			Graphics.FillRectangle(Brushes.LightBlue, LabelRect.X, LabelRect.Y, LabelRect.Width, (int)((double)font.Height * 4.5));
		}
		Graphics.DrawLine(Pens.Black, LabelRect.X, LabelRect.Y + (int)((double)font.Height * 4.5) + 1, LabelRect.X + LabelRect.Width, LabelRect.Y + (int)((double)font.Height * 4.5) + 1);
		float num = LabelRect.X;
		float num2 = LabelRect.Y;
		Graphics.DrawString(string.Format("Batch #{0:G0} - {1}", Batch.BatchID, string.IsNullOrEmpty(Batch.UserID) ? "" : Batch.UserID), font, Brushes.Black, num, num2);
		string s = $"Date Loaded: {Batch.DateLoaded.ToShortDateString()}";
		SizeF sizeF = Graphics.MeasureString(s, font);
		num = (float)(LabelRect.X + LabelRect.Width) - sizeF.Width;
		Graphics.DrawString(s, font, Brushes.Black, num, num2);
		num = LabelRect.X;
		num2 += (float)font.Height * 2f;
		Graphics.DrawString(string.Format("For {0}", (Batch.Firearm != null) ? Batch.Firearm.ToString() : "Any Firearm"), font, Brushes.Black, num, num2);
		num2 += (float)font.Height;
		Graphics.DrawString($"Caliber: {Batch.Load.Caliber.ToString()}", font, Brushes.Black, num, num2);
		s = $"{Batch.NumRounds:G0} Rounds";
		sizeF = Graphics.MeasureString(s, font);
		num = (float)LabelRect.X + ((float)LabelRect.Width - sizeF.Width);
		Graphics.DrawString(s, font, Brushes.Black, num, num2);
		num = LabelRect.X;
		num2 += (float)font.Height * 2f;
		num += (float)(int)Graphics.MeasureString("Powder: ", font2).Width;
		float num3 = num;
		SizeF sizeF2 = Graphics.MeasureString("Bullet: ", font2);
		num = num3 - sizeF2.Width;
		Graphics.DrawString("Bullet:", font2, Brushes.Black, num, num2);
		num2 -= (float)(int)(Graphics.MeasureString("Bullet: ", font3).Height - sizeF2.Height);
		s = FormatBulletLabel(Batch, Graphics, font3, LabelRect.Right - num3);
		Graphics.DrawString(s, font3, Brushes.Black, num3, num2);
		num2 += (float)font3.Height;
		sizeF2 = Graphics.MeasureString("Powder: ", font2);
		num = num3 - sizeF2.Width;
		Graphics.DrawString("Powder:", font2, Brushes.Black, num, num2);
		num2 -= (float)(int)(Graphics.MeasureString("Powder: ", font3).Height - sizeF2.Height);
		Graphics.DrawString($"{Batch.PowderWeight:F2} gr of {Batch.Load.Powder.ToString()}", font3, Brushes.Black, num3, num2);
		num2 += (float)font3.Height;
		sizeF2 = Graphics.MeasureString("Primer: ", font2);
		num = num3 - sizeF2.Width;
		Graphics.DrawString("Primer:", font2, Brushes.Black, num, num2);
		num2 -= (float)(int)(Graphics.MeasureString("Primer: ", font3).Height - sizeF2.Height);
		Graphics.DrawString(Batch.Load.Primer.ToString(), font3, Brushes.Black, num3, num2);
		num2 += (float)font3.Height;
		sizeF2 = Graphics.MeasureString("Case: ", font2);
		num = num3 - sizeF2.Width;
		Graphics.DrawString("Case:", font2, Brushes.Black, num, num2);
		num2 -= (float)(int)(Graphics.MeasureString("Case: ", font3).Height - sizeF2.Height);
		s = Batch.Load.Case.HeadStamp;
		Graphics.DrawString(s, font3, Brushes.Black, num3, num2);
		if (Batch.Load.FirearmType == cFirearm.eFireArmType.Rifle && (Batch.FullLengthSized || Batch.NeckSized || Batch.ExpandedNeck || Batch.NeckTurned || Batch.Annealed))
		{
			num = num3 + Graphics.MeasureString(s, font3).Width;
			s = "- ";
			if (Batch.NeckTurned)
			{
				s += "Neck Turned";
			}
			if (Batch.Annealed)
			{
				if (s.Length > 2)
				{
					s += ", ";
				}
				s += "Annealed";
			}
			if (Batch.FullLengthSized)
			{
				if (s.Length > 2)
				{
					s += ", ";
				}
				s += "FL Sized";
			}
			else if (Batch.NeckSized)
			{
				if (s.Length > 2)
				{
					s += ", ";
				}
				s += "Neck Sized";
			}
			else if (Batch.ExpandedNeck)
			{
				if (s.Length > 2)
				{
					s += ", ";
				}
				s += "Neck Exp";
			}
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
		}
		num2 += (float)font3.Height * 1.5f;
		float num4 = 0f;
		num = LabelRect.X;
		Graphics.DrawString("Case Length:", font2, Brushes.Black, num, num2);
		sizeF2 = Graphics.MeasureString("Case Length: ", font2);
		num += (float)(int)sizeF2.Width;
		num3 = num;
		SizeF sizeF3 = Graphics.MeasureString("Case Length: ", font3);
		num2 -= (float)(int)(sizeF3.Height - sizeF2.Height);
		s = $" {cDataFiles.StandardToMetric(Batch.CaseTrimLength, cDataFiles.eDataType.Dimension):F3} {cDataFiles.MetricString(cDataFiles.eDataType.Dimension)}";
		Graphics.DrawString(s, font3, Brushes.Black, num, num2);
		s += "   ";
		num += Graphics.MeasureString(s, font3).Width;
		num2 += (float)(int)(sizeF3.Height - sizeF2.Height);
		float num5 = num + Graphics.MeasureString("CBTO: ", font2).Width;
		sizeF2 = Graphics.MeasureString("COAL: ", font2);
		num = num5 - sizeF2.Width;
		Graphics.DrawString("COAL:", font2, Brushes.Black, num, num2);
		num2 -= (float)(int)(Graphics.MeasureString("COAL: ", font3).Height - sizeF2.Height);
		s = ((Batch.COL > 0.0) ? $" {cDataFiles.StandardToMetric(Batch.COL, cDataFiles.eDataType.Dimension):F3} {cDataFiles.MetricString(cDataFiles.eDataType.Dimension)}" : "N/A");
		Graphics.DrawString(s, font3, Brushes.Black, num5, num2);
		s += "   ";
		num = num5 + Graphics.MeasureString(s, font3).Width;
		if (num > num4)
		{
			num4 = num;
		}
		num = num4;
		float num6 = num + Graphics.MeasureString("Neck sized to: ", font2).Width;
		sizeF2 = Graphics.MeasureString("Fired: ", font2);
		num = num6 - sizeF2.Width;
		Graphics.DrawString("Fired:", font2, Brushes.Black, num, num2);
		num += (float)(int)sizeF2.Width;
		sizeF3 = Graphics.MeasureString("Fired: ", font3);
		num2 -= (float)(int)(sizeF3.Height - sizeF2.Height);
		s = string.Format(" {0:N0} time{1}", Batch.TimesFired, (Batch.TimesFired != 1) ? "s" : "");
		Graphics.DrawString(s, font3, Brushes.Black, num, num2);
		num = LabelRect.X;
		num2 += (float)font3.Height;
		if (Batch.Load.FirearmType == cFirearm.eFireArmType.Rifle)
		{
			num2 += (float)(int)(sizeF3.Height - sizeF2.Height);
			sizeF2 = Graphics.MeasureString("Headspace: ", font2);
			num = num3 - sizeF2.Width;
			Graphics.DrawString("Headspace:", font2, Brushes.Black, num, num2);
			num = num3;
			sizeF3 = Graphics.MeasureString("Headspace: ", font3);
			num2 -= (float)(int)(sizeF3.Height - sizeF2.Height);
			Graphics.DrawString((Batch.HeadSpace > 0.0) ? $" {cDataFiles.StandardToMetric(Batch.HeadSpace, cDataFiles.eDataType.Dimension):F3} {cDataFiles.MetricString(cDataFiles.eDataType.Dimension)}" : "N/A", font3, Brushes.Black, num, num2);
			num2 += (float)(int)(sizeF3.Height - sizeF2.Height);
			sizeF2 = Graphics.MeasureString("CBTO: ", font2);
			num = num5 - sizeF2.Width;
			Graphics.DrawString("CBTO:", font2, Brushes.Black, num, num2);
			num = num5;
			sizeF3 = Graphics.MeasureString("CBTO: ", font3);
			num2 -= (float)(int)(sizeF3.Height - sizeF2.Height);
			s = ((Batch.CBTO > 0.0) ? $" {cDataFiles.StandardToMetric(Batch.CBTO, cDataFiles.eDataType.Dimension):F3} {cDataFiles.MetricString(cDataFiles.eDataType.Dimension)}" : "N/A");
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			num2 += (float)(int)(sizeF3.Height - sizeF2.Height);
			s += "   ";
			num += Graphics.MeasureString(s, font3).Width;
			if (num > num4)
			{
				num4 = num;
			}
			num = num4;
			sizeF2 = Graphics.MeasureString("Neck sized to: ", font2);
			num = num6 - sizeF2.Width;
			Graphics.DrawString("Neck sized to:", font2, Brushes.Black, num, num2);
			num = num6;
			num2 -= (float)(int)(Graphics.MeasureString("Neck sized to: ", font3).Height - sizeF2.Height);
			s = ((Batch.NeckSize > 0.0) ? $" {cDataFiles.StandardToMetric(Batch.NeckSize, cDataFiles.eDataType.Dimension):F3} {cDataFiles.MetricString(cDataFiles.eDataType.Dimension)}" : "N/A");
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			num2 += (float)font3.Height;
		}
		num = LabelRect.X;
		if (Batch.Load.FirearmType == cFirearm.eFireArmType.Rifle)
		{
			if (Batch.JumpSet)
			{
				sizeF2 = Graphics.MeasureString("Jump: ", font2);
				num = num3 - sizeF2.Width;
				Graphics.DrawString("Jump:", font2, Brushes.Black, num, num2);
				num = num3;
				sizeF3 = Graphics.MeasureString("Jump: ", font3);
				num2 -= (float)(int)(sizeF3.Height - sizeF2.Height);
				Graphics.DrawString($" {cDataFiles.StandardToMetric(Batch.Jump, cDataFiles.eDataType.Dimension):F3}", font3, Brushes.Black, num, num2);
				num2 += (float)(int)(sizeF3.Height - sizeF2.Height);
			}
			num2 += (float)font3.Height;
		}
		DrawCrimpAndExpander(Batch, LabelRect, Graphics, font2, font3, ref num2);
		num = LabelRect.X;
		num2 += (float)font3.Height;
		if (PaperComboBox.SelectedIndex != 1 && ((!TestShotBlanksRadioButton.Checked && !LoadDataTestRadioButton.Checked && !BatchTestRadioButton.Checked) || (BatchTestRadioButton.Checked && Batch.BatchTest == null)))
		{
			Graphics.DrawString("Notes:", font2, Brushes.Black, num, num2);
		}
		if (TestShotBlanksRadioButton.Checked)
		{
			bool fourColumnShots = PaperComboBox.SelectedIndex == (int)ePaper.Avery6464;
			string heading = fourColumnShots && Batch.NumRounds > 20 ? "Test Shots 1-20 (Muzzle Vel.)" : "Test Shots (Muzzle Vel.)";
			Graphics.DrawString(heading, font2, Brushes.Black, num, num2);
			string text = "____________";
			if (fourColumnShots)
			{
				num = LabelRect.Left + LabelRect.Width * 0.6f;
				s = "Best Group: ";
				Graphics.DrawString(s, font2, Brushes.Black, num, num2);
				float lineStart = num + Graphics.MeasureString(s, font2).Width;
				Graphics.DrawLine(Pens.Black, lineStart, num2 + font2.GetHeight(Graphics), LabelRect.Right - 4f, num2 + font2.GetHeight(Graphics));
			}
			else
			{
				s = "Best Group: " + text;
				sizeF2 = Graphics.MeasureString(s, font2);
				num = (float)(LabelRect.X + LabelRect.Width) - sizeF2.Width - 10f;
				Graphics.DrawString(s, font2, Brushes.Black, num, num2);
			}
			num = LabelRect.X;
			num2 += (float)font2.Height * 1.5f;
			if (fourColumnShots)
			{
				DrawFourColumnTestShots(Graphics, LabelRect, font2, num2, Batch.NumRounds);
			}
			else
			{
				float num7 = num2;
				int num8 = 1;
				s = $"{num8:G0} {text}  ";
				sizeF = Graphics.MeasureString(s, font2);
				while (num + sizeF.Width < (float)(LabelRect.X + LabelRect.Width) && num8 <= Batch.NumRounds)
				{
					if (num2 + sizeF.Height > (float)(LabelRect.Y + LabelRect.Height))
					{
						num2 = num7;
						num += sizeF.Width;
						continue;
					}
					s = $"{num8++:G0} {text}  ";
					sizeF = Graphics.MeasureString(s, font2);
					Graphics.DrawString(s, font2, Brushes.Black, num, num2);
					num2 += (float)font2.Height * 1.5f;
				}
			}
		}
		if (BatchTestRadioButton.Checked && Batch.BatchTest != null)
		{
			s = $"Batch {Batch.BatchID:G0} Test Data";
			Graphics.DrawString(s, font2, Brushes.Black, num, num2);
			num2 += (float)font2.Height * 1.5f;
			cTestStatistics cTestStatistics2 = new cTestStatistics(Batch.BatchTest.TestShotList);
			s = "Num Shots: ";
			Graphics.DrawString(s, font2, Brushes.Black, num, num2);
			sizeF2 = Graphics.MeasureString(s, font2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num += sizeF2.Width;
			num2 -= sizeF3.Height - sizeF2.Height;
			s = $"{cTestStatistics2.NumShots:G0}, ";
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num += sizeF3.Width;
			num2 += sizeF3.Height - sizeF2.Height;
			s = "Muzzle Vel.: ";
			Graphics.DrawString(s, font2, Brushes.Black, num, num2);
			sizeF2 = Graphics.MeasureString(s, font2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num += sizeF2.Width;
			num2 -= sizeF3.Height - sizeF2.Height;
			s = $"{cTestStatistics2.AverageVelocity:F1}, ";
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num += sizeF3.Width;
			num2 += sizeF3.Height - sizeF2.Height;
			s = "Min Vel.: ";
			Graphics.DrawString(s, font2, Brushes.Black, num, num2);
			sizeF2 = Graphics.MeasureString(s, font2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num += sizeF2.Width;
			num2 -= sizeF3.Height - sizeF2.Height;
			s = $"{cTestStatistics2.MinVelocity:G0}, ";
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num += sizeF3.Width;
			num2 += sizeF3.Height - sizeF2.Height;
			s = "Max Vel.: ";
			Graphics.DrawString(s, font2, Brushes.Black, num, num2);
			sizeF2 = Graphics.MeasureString(s, font2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num += sizeF2.Width;
			num2 -= sizeF3.Height - sizeF2.Height;
			s = $"{cTestStatistics2.MaxVelocity:G0}, ";
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num = LabelRect.X;
			num2 += sizeF3.Height;
			s = "Deviation: ";
			Graphics.DrawString(s, font2, Brushes.Black, num, num2);
			sizeF2 = Graphics.MeasureString(s, font2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num += sizeF2.Width;
			num2 -= sizeF3.Height - sizeF2.Height;
			s = $"{cTestStatistics2.MaxVelocity - cTestStatistics2.MinVelocity:G0}, ";
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num += sizeF3.Width;
			num2 += sizeF3.Height - sizeF2.Height;
			s = "Std Deviation: ";
			Graphics.DrawString(s, font2, Brushes.Black, num, num2);
			sizeF2 = Graphics.MeasureString(s, font2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num += sizeF2.Width;
			num2 -= sizeF3.Height - sizeF2.Height;
			s = $"{cTestStatistics2.StdDev:F2}";
			Graphics.DrawString(s, font3, Brushes.Black, num, num2);
			sizeF3 = Graphics.MeasureString(s, font3);
			num = LabelRect.X;
			num2 += sizeF3.Height;
		}
		if (!LoadDataTestRadioButton.Checked)
		{
			return;
		}
		s = "Load Test Data";
		Graphics.DrawString(s, font2, Brushes.Black, num, num2);
		num2 += Graphics.MeasureString(s, font2).Height * 1.5f;
		foreach (cCharge charge in Batch.Load.ChargeList)
		{
			if (num2 > (float)LabelRect.Height)
			{
				break;
			}
			if (charge.PowderWeight != Batch.PowderWeight)
			{
				continue;
			}
			charge.TestList.Sort(new cChargeTestComparer());
			foreach (cChargeTest test in charge.TestList)
			{
				if (num2 > (float)LabelRect.Height)
				{
					break;
				}
				num = LabelRect.X;
				s = $"{test.TestDate.ToShortDateString()} - ";
				Graphics.DrawString(s, font2, Brushes.Black, num, num2);
				num += Graphics.MeasureString(s, font2).Width;
				Graphics.DrawString(test.Source, font2, Brushes.Black, num, num2);
				sizeF2 = Graphics.MeasureString(test.Source, font2);
				num += sizeF2.Width;
				if (test.MuzzleVelocity > 0)
				{
					s = $", {test.MuzzleVelocity:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)}";
					Graphics.DrawString(s, font2, Brushes.Black, num, num2);
					sizeF2 = Graphics.MeasureString(s, font2);
					num += sizeF2.Width;
				}
				if (test.Pressure > 0)
				{
					s = $", Press: {test.Pressure:G0}";
					Graphics.DrawString(s, font2, Brushes.Black, num, num2);
					sizeF2 = Graphics.MeasureString(s, font2);
					num += sizeF2.Width;
				}
				if (test.BestGroup > 0.0)
				{
					s = $", {test.BestGroup:F2} {cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)} Group";
					Graphics.DrawString(s, font2, Brushes.Black, num, num2);
					sizeF2 = Graphics.MeasureString(s, font2);
					num += sizeF2.Width;
				}
				num2 += sizeF2.Height;
			}
		}
	}

	private static void DrawFourColumnTestShots(Graphics graphics, Rectangle rect, Font font, float top, int rounds)
	{
		float columnWidth = rect.Width / 4f;
		float rowHeight = font.GetHeight(graphics) * 1.35f;
		for (int shot = 1; shot <= Math.Min(rounds, 20); shot++)
		{
			int column = (shot - 1) / 5;
			int row = (shot - 1) % 5;
			float x = rect.Left + column * columnWidth;
			float y = top + row * rowHeight;
			string number = shot.ToString() + " ";
			graphics.DrawString(number, font, Brushes.Black, x, y);
			float start = x + graphics.MeasureString(number, font).Width;
			float end = rect.Left + (column + 1) * columnWidth - 4f;
			graphics.DrawLine(Pens.Black, start, y + font.GetHeight(graphics), end, y + font.GetHeight(graphics));
		}
	}

	private static string FormatBulletLabel(cBatch batch, Graphics graphics, Font font, float width)
	{
		string name = batch.Load.Bullet.ToShortString();
		string weight = string.Format(cPreferences.StaticPreferences.FormatString(cDataFiles.eDataType.BulletWeight),
			cDataFiles.StandardToMetric(batch.Load.Bullet.Weight, cDataFiles.eDataType.BulletWeight));
		string suffix = ", " + weight + " " + cDataFiles.MetricString(cDataFiles.eDataType.BulletWeight)
			+ (batch.ModifiedBullet ? " (Modified)" : "");
		if (graphics.MeasureString(name + suffix, font).Width <= width)
		{
			return name + suffix;
		}
		while (name.Length > 0 && graphics.MeasureString(name + "..." + suffix, font).Width > width)
		{
			name = name.Substring(0, name.Length - 1);
		}
		return name.TrimEnd() + "..." + suffix;
	}

	private static void DrawCrimpAndExpander(cBatch batch, Rectangle rect, Graphics graphics, Font labelFont, Font valueFont, ref float y)
	{
		string unit = cDataFiles.MetricString(cDataFiles.eDataType.Dimension);
		string crimp = batch.CrimpDiameter > 0.0
			? $"{cDataFiles.StandardToMetric(batch.CrimpDiameter, cDataFiles.eDataType.Dimension):F3} {unit}" : "N/A";
		string expander = batch.ExpanderDiameter > 0.0
			? $"{cDataFiles.StandardToMetric(batch.ExpanderDiameter, cDataFiles.eDataType.Dimension):F3} {unit}" : "N/A";
		string dieLabel = "Crimp Die: ";
		graphics.DrawString(dieLabel, labelFont, Brushes.Black, rect.X, y);
		float dieX = rect.X + graphics.MeasureString(dieLabel, labelFont).Width;
		using (StringFormat format = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
		{
			graphics.DrawString(string.IsNullOrWhiteSpace(batch.CrimpDie) ? "N/A" : batch.CrimpDie,
				valueFont, Brushes.Black, new RectangleF(dieX, y, Math.Max(0, rect.Right - dieX), valueFont.GetHeight(graphics) * 1.2f), format);
		}
		y += valueFont.Height;
		DrawLabelValue(graphics, "Crimp Diameter: ", crimp, rect.X, y, labelFont, valueFont);
		DrawLabelValue(graphics, "Expander Diameter: ", expander, rect.X + rect.Width / 2f, y, labelFont, valueFont);
		y += valueFont.Height;
	}

	private static void DrawLabelValue(Graphics graphics, string label, string value, float x, float y, Font labelFont, Font valueFont)
	{
		graphics.DrawString(label, labelFont, Brushes.Black, x, y);
		graphics.DrawString(value, valueFont, Brushes.Black, x + graphics.MeasureString(label, labelFont).Width, y);
	}

	private void DrawLabelImage(cBatch Batch, Rectangle LabelRect)
	{
		const int previewScale = 2;
		Bitmap image = new Bitmap(LabelRect.Width * previewScale, LabelRect.Height * previewScale);
		using (Graphics graphics = Graphics.FromImage(image))
		{
			graphics.Clear(Color.White);
			graphics.ScaleTransform(previewScale, previewScale);
			graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
			DrawLabel(Batch, LabelRect, graphics);
		}
		Image previous = LabelImage.Image;
		LabelImage.SizeMode = PictureBoxSizeMode.StretchImage;
		LabelImage.Image = image;
		previous?.Dispose();
	}

	private Rectangle LabelRectangle()
	{
		Rectangle result = new Rectangle(0, 0, 0, 0);
		if (LabelImage.Image == null)
		{
			LabelImage.Image = new Bitmap(1920, 1080);
		}
		using Graphics graphics = Graphics.FromImage(LabelImage.Image);
		switch ((ePaper)PaperComboBox.SelectedIndex)
		{
		case ePaper.Letter:
		case ePaper.Avery6464:
		case ePaper.Avery6482:
			result.Width = (int)((double)graphics.DpiX * 4.0);
			result.Height = (int)(graphics.DpiY * 3.25f);
			break;
		case ePaper.Avery5444:
			result.Width = (int)((double)graphics.DpiX * 3.625);
			result.Height = (int)((double)graphics.DpiY * 2.0);
			break;
		case ePaper.Avery5453:
			result.Width = (int)((double)graphics.DpiX * 3.97);
			result.Height = (int)((double)graphics.DpiY * 2.97);
			break;
		}
		return result;
	}

	private void OnBatchTestClicked(object sender, EventArgs e)
	{
		BatchTestRadioButton.Checked = !BatchTestRadioButton.Checked;
		if (BatchTestRadioButton.Checked)
		{
			TestShotBlanksRadioButton.Checked = false;
			LoadDataTestRadioButton.Checked = false;
		}
		DrawLabelImage(m_BatchList[0], LabelRectangle());
		UpdateButtons();
	}

	private void OnLoadDataTestClicked(object sender, EventArgs e)
	{
		LoadDataTestRadioButton.Checked = !LoadDataTestRadioButton.Checked;
		if (LoadDataTestRadioButton.Checked)
		{
			TestShotBlanksRadioButton.Checked = false;
			BatchTestRadioButton.Checked = false;
		}
		DrawLabelImage(m_BatchList[0], LabelRectangle());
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
		switch ((ePaper)PaperComboBox.SelectedIndex)
		{
		case ePaper.Letter:
		case ePaper.Avery6464:
		case ePaper.Avery6482:
			m_nStartLabel += e.Y / (PageImageBox.Height / 3) * 2;
			m_nStartLabel += e.X / (PageImageBox.Width / 2);
			break;
		case ePaper.Avery5444:
		case ePaper.Avery5453:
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
			LoadDataTestRadioButton.Checked = false;
			BatchTestRadioButton.Checked = false;
			TestShotBlanksRadioButton.Checked = false;
		}
		CreatePageImage();
		Rectangle labelRect = LabelRectangle();
		int num = labelRect.Width;
		num = ((labelRect.Width >= LabelFormatGroupBox.Width) ? (labelRect.Width + 24) : (LabelFormatGroupBox.Width + 24));
		LabelImage.Size = labelRect.Size;
		LabelImage.Location = new Point(ClientSize.Width / 2 - LabelImage.Size.Width / 2, LabelImage.Location.Y);
		LabelFormatGroupBox.Location = new Point(12, LabelImage.Location.Y + LabelImage.Height + 6);
		BatchPrintButton.Location = new Point(BatchPrintButton.Location.X, LabelFormatGroupBox.Location.Y + LabelFormatGroupBox.Height + 20);
		BatchPrintCancelButton.Location = new Point(BatchPrintCancelButton.Location.X, LabelFormatGroupBox.Location.Y + LabelFormatGroupBox.Height + 20);
		ClientSize = new Size(num, BatchPrintButton.Location.Y + BatchPrintButton.Size.Height + 20);
		DrawLabelImage(m_BatchList[0], labelRect);
		UpdateButtons();
	}

	private void OnPrintPage(object sender, PrintPageEventArgs e)
	{
		int num = 6;
		foreach (cBatch batch in m_BatchList)
		{
			if (batch.NumPrinted >= m_nNumCopies)
			{
				continue;
			}
			int num2 = 0;
			switch ((ePaper)PaperComboBox.SelectedIndex)
			{
			case ePaper.Letter:
			case ePaper.Avery6464:
			case ePaper.Avery6482:
				num = 6;
				if (m_nStartLabel > 5)
				{
					m_nStartLabel = 0;
					m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
				}
				num2 = 6 - m_nStartLabel;
				break;
			case ePaper.Avery5444:
			case ePaper.Avery5453:
				num = 2;
				if (m_nStartLabel > 1)
				{
					m_nStartLabel = 0;
					m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
				}
				num2 = 2 - m_nStartLabel;
				break;
			}
			if (num2 > m_nNumCopies - batch.NumPrinted)
			{
				num2 = m_nNumCopies - batch.NumPrinted;
			}
			Rectangle pageBounds = e.PageBounds;
			double num3 = 8.5;
			double num4 = 11.0;
			if (PaperComboBox.SelectedIndex == 1 || PaperComboBox.SelectedIndex == 2)
			{
				num3 = 4.0;
				num4 = 6.0;
			}
			int num5 = (int)((double)pageBounds.Width / num3);
			int num6 = (int)((double)pageBounds.Height / num4);
			pageBounds.Width -= (int)((double)e.PageSettings.HardMarginX * 2.0);
			pageBounds.Height -= (int)((double)e.PageSettings.HardMarginY * 2.0);
			while (num2 > 0)
			{
				Rectangle labelRect = new Rectangle(0, 0, e.PageBounds.Width, e.PageBounds.Height);
				switch ((ePaper)PaperComboBox.SelectedIndex)
				{
				case ePaper.Letter:
				case ePaper.Avery6464:
				case ePaper.Avery6482:
					if (m_nStartLabel > 5)
					{
						m_nStartLabel = 0;
						m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
					}
					labelRect.X = (int)((float)num5 * 4.15f) * (m_nStartLabel % 2) + (int)(0.2f * (float)num5);
					labelRect.Y = (int)((float)num6 * 3.375f) * (m_nStartLabel / 2) + (int)(0.5f * (float)num6);
					labelRect.Width = num5 * 4 - (int)((double)e.PageSettings.HardMarginX * 2.0);
					labelRect.Height = (int)((float)num6 * 3.25f) - (int)((double)e.PageSettings.HardMarginY * 2.0);
					break;
				case ePaper.Avery5444:
					if (m_nStartLabel > 1)
					{
						m_nStartLabel = 0;
						m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
					}
					labelRect.X = (int)((float)num5 * 0.25f - e.PageSettings.HardMarginX);
					labelRect.Y = (int)(0.625f * (float)num6) + (int)((float)num6 * 2.75f) * m_nStartLabel;
					labelRect.Width = (int)((double)(float)num5 * 3.625) - (int)((double)e.PageSettings.HardMarginX * 2.0);
					labelRect.Height = num6 * 2 - (int)e.PageSettings.HardMarginY;
					break;
				case ePaper.Avery5453:
					if (m_nStartLabel > 1)
					{
						m_nStartLabel = 0;
						m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
					}
					labelRect.X = 0;
					labelRect.Y = num6 * 3 * m_nStartLabel;
					labelRect.Width = (int)((double)num5 * 3.97 - (double)e.PageSettings.HardMarginX * 2.0);
					labelRect.Height = (int)((double)num6 * 2.97 - (double)e.PageSettings.HardMarginY * 2.0);
					break;
				}
				e.Graphics.DrawRectangle(Pens.Black, labelRect.X, labelRect.Y, labelRect.Width, labelRect.Height);
				labelRect.X++;
				labelRect.Y++;
				labelRect.Width -= 2;
				labelRect.Height -= 2;
				DrawLabel(batch, labelRect, e.Graphics);
				m_nStartLabel++;
				m_DataFiles.Preferences.BatchPrintStartLabel = m_nStartLabel;
				batch.NumPrinted++;
				num2--;
			}
			if (m_nStartLabel > num - 1)
			{
				break;
			}
		}
		e.HasMorePages = false;
		foreach (cBatch batch2 in m_BatchList)
		{
			if (batch2.NumPrinted < m_nNumCopies)
			{
				e.HasMorePages = true;
				break;
			}
		}
	}

	private void OnTestShotBlanksClicked(object sender, EventArgs e)
	{
		TestShotBlanksRadioButton.Checked = !TestShotBlanksRadioButton.Checked;
		if (TestShotBlanksRadioButton.Checked)
		{
			BatchTestRadioButton.Checked = false;
			LoadDataTestRadioButton.Checked = false;
		}
		DrawLabelImage(m_BatchList[0], LabelRectangle());
		UpdateButtons();
	}

	private void PrintButtonClicked(object sender, EventArgs e)
	{
		if (m_PrintDocument.PrinterSettings.IsValid)
		{
			PrinterResolution resolution = SelectBestPrinterResolution(GetPrinterResolutions(m_PrintDocument.PrinterSettings));
			if (resolution != null)
			{
				m_PrintDocument.DefaultPageSettings.PrinterResolution = resolution;
			}
		}
		if (new PrintDialog
		{
			Document = m_PrintDocument,
			AllowPrintToFile = false,
			AllowSomePages = false,
			AllowCurrentPage = false,
			AllowSelection = false
		}.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		m_nNumCopies = NumLabelsTextBox.Value;
		if (m_nNumCopies <= 0)
		{
			MessageBox.Show("Invalid Number of Labels Entered", "Input Data Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		foreach (cBatch batch in m_BatchList)
		{
			batch.NumPrinted = 0;
		}
		m_PrintDocument.Print();
		CreatePageImage();
	}

	private static IEnumerable<PrinterResolution> GetPrinterResolutions(PrinterSettings settings)
	{
		foreach (PrinterResolution resolution in settings.PrinterResolutions)
		{
			yield return resolution;
		}
	}

	private static PrinterResolution SelectBestPrinterResolution(IEnumerable<PrinterResolution> resolutions)
	{
		PrinterResolution best = null;
		long bestPixels = 0;
		foreach (PrinterResolution resolution in resolutions)
		{
			if (resolution.Kind == PrinterResolutionKind.High)
			{
				return resolution;
			}
			if (resolution.Kind == PrinterResolutionKind.Custom && resolution.X > 0 && resolution.Y > 0)
			{
				long pixels = (long)resolution.X * resolution.Y;
				if (pixels > bestPixels)
				{
					best = resolution;
					bestPixels = pixels;
				}
			}
		}
		return best;
	}

	private void UpdateButtons()
	{
		if (!m_fInitialized)
		{
			return;
		}
		if (!NumLabelsTextBox.ValueOK)
		{
			BatchPrintButton.Enabled = false;
		}
		else
		{
			BatchPrintButton.Enabled = true;
		}
		if (PaperComboBox.SelectedIndex == 1)
		{
			TestShotBlanksRadioButton.Enabled = false;
			TestShotBlanksRadioButton.Checked = false;
			LoadDataTestRadioButton.Enabled = false;
			LoadDataTestRadioButton.Checked = false;
			BatchTestRadioButton.Enabled = false;
			BatchTestRadioButton.Checked = false;
		}
		else
		{
			TestShotBlanksRadioButton.Enabled = true;
			LoadDataTestRadioButton.Enabled = true;
			BatchTestRadioButton.Enabled = true;
		}
		bool enabled = false;
		if (PaperComboBox.SelectedIndex != 1)
		{
			foreach (cBatch batch in m_BatchList)
			{
				foreach (cCharge charge in batch.Load.ChargeList)
				{
					if (charge.PowderWeight == batch.PowderWeight)
					{
						if (charge.TestList.Count > 0)
						{
							enabled = true;
						}
						break;
					}
				}
			}
		}
		LoadDataTestRadioButton.Enabled = enabled;
		if (PaperComboBox.SelectedIndex != 1)
		{
			bool enabled2 = false;
			foreach (cBatch batch2 in m_BatchList)
			{
				if (batch2.BatchTest != null)
				{
					enabled2 = true;
					break;
				}
			}
			BatchTestRadioButton.Enabled = enabled2;
		}
		else
		{
			BatchTestRadioButton.Enabled = false;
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
		this.BatchPrintButton = new System.Windows.Forms.Button();
		this.BatchPrintCancelButton = new System.Windows.Forms.Button();
		this.PaperComboBox = new System.Windows.Forms.ComboBox();
		this.PageImageBox = new System.Windows.Forms.PictureBox();
		this.label1 = new System.Windows.Forms.Label();
		this.TestShotBlanksRadioButton = new System.Windows.Forms.RadioButton();
		this.LoadDataTestRadioButton = new System.Windows.Forms.RadioButton();
		this.BatchTestRadioButton = new System.Windows.Forms.RadioButton();
		this.LabelFormatGroupBox = new System.Windows.Forms.GroupBox();
		this.PerBatchLabel = new System.Windows.Forms.Label();
		this.NumLabelsTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.LabelImage = new System.Windows.Forms.PictureBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.PageImageBox).BeginInit();
		this.LabelFormatGroupBox.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.LabelImage).BeginInit();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(63, 24);
		label.Name = "label2";
		label.Size = new System.Drawing.Size(38, 13);
		label.TabIndex = 4;
		label.Text = "Paper:";
		this.BatchPrintButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.BatchPrintButton.Location = new System.Drawing.Point(160, 486);
		this.BatchPrintButton.Name = "BatchPrintButton";
		this.BatchPrintButton.Size = new System.Drawing.Size(75, 23);
		this.BatchPrintButton.TabIndex = 1;
		this.BatchPrintButton.Text = "Print";
		this.BatchPrintButton.UseVisualStyleBackColor = true;
		this.BatchPrintCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.BatchPrintCancelButton.Location = new System.Drawing.Point(271, 486);
		this.BatchPrintCancelButton.Name = "BatchPrintCancelButton";
		this.BatchPrintCancelButton.Size = new System.Drawing.Size(75, 23);
		this.BatchPrintCancelButton.TabIndex = 2;
		this.BatchPrintCancelButton.Text = "Cancel";
		this.BatchPrintCancelButton.UseVisualStyleBackColor = true;
		this.PaperComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.PaperComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PaperComboBox.FormattingEnabled = true;
		this.PaperComboBox.Items.AddRange(new object[5] { "8.5\" x 11\" Letter (Six 4\" x 3.33\" labels per sheet)", "Avery 5444 (Two 4\" x 2\" labels per sheet)", "Avery 5453 (Two 4\" x 3\" labels per sheet)", "Avery 6464 (Six 4\" x 3.33\" labels per sheet)", "Avery 6482 (Six 4\" x 3.33\" labels per sheet)" });
		this.PaperComboBox.Location = new System.Drawing.Point(107, 21);
		this.PaperComboBox.Name = "PaperComboBox";
		this.PaperComboBox.Size = new System.Drawing.Size(256, 21);
		this.PaperComboBox.TabIndex = 0;
		this.PageImageBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PageImageBox.Location = new System.Drawing.Point(373, 21);
		this.PageImageBox.Name = "PageImageBox";
		this.PageImageBox.Size = new System.Drawing.Size(100, 150);
		this.PageImageBox.TabIndex = 6;
		this.PageImageBox.TabStop = false;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(35, 51);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(66, 13);
		this.label1.TabIndex = 7;
		this.label1.Text = "Num Labels:";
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
		this.LoadDataTestRadioButton.AutoCheck = false;
		this.LoadDataTestRadioButton.AutoSize = true;
		this.LoadDataTestRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.LoadDataTestRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataTestRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadDataTestRadioButton.Location = new System.Drawing.Point(14, 99);
		this.LoadDataTestRadioButton.Name = "LoadDataTestRadioButton";
		this.LoadDataTestRadioButton.Size = new System.Drawing.Size(102, 17);
		this.LoadDataTestRadioButton.TabIndex = 3;
		this.LoadDataTestRadioButton.TabStop = true;
		this.LoadDataTestRadioButton.Text = "Load Test Data:";
		this.LoadDataTestRadioButton.UseVisualStyleBackColor = true;
		this.BatchTestRadioButton.AutoCheck = false;
		this.BatchTestRadioButton.AutoSize = true;
		this.BatchTestRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.BatchTestRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchTestRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BatchTestRadioButton.Location = new System.Drawing.Point(10, 123);
		this.BatchTestRadioButton.Name = "BatchTestRadioButton";
		this.BatchTestRadioButton.Size = new System.Drawing.Size(106, 17);
		this.BatchTestRadioButton.TabIndex = 4;
		this.BatchTestRadioButton.TabStop = true;
		this.BatchTestRadioButton.Text = "Batch Test Data:";
		this.BatchTestRadioButton.UseVisualStyleBackColor = true;
		this.LabelFormatGroupBox.Controls.Add(this.PerBatchLabel);
		this.LabelFormatGroupBox.Controls.Add(this.NumLabelsTextBox);
		this.LabelFormatGroupBox.Controls.Add(this.PaperComboBox);
		this.LabelFormatGroupBox.Controls.Add(this.BatchTestRadioButton);
		this.LabelFormatGroupBox.Controls.Add(label);
		this.LabelFormatGroupBox.Controls.Add(this.LoadDataTestRadioButton);
		this.LabelFormatGroupBox.Controls.Add(this.PageImageBox);
		this.LabelFormatGroupBox.Controls.Add(this.TestShotBlanksRadioButton);
		this.LabelFormatGroupBox.Controls.Add(this.label1);
		this.LabelFormatGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LabelFormatGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.LabelFormatGroupBox.Location = new System.Drawing.Point(10, 281);
		this.LabelFormatGroupBox.Name = "LabelFormatGroupBox";
		this.LabelFormatGroupBox.Size = new System.Drawing.Size(482, 186);
		this.LabelFormatGroupBox.TabIndex = 0;
		this.LabelFormatGroupBox.TabStop = false;
		this.LabelFormatGroupBox.Text = "Label Format";
		this.PerBatchLabel.AutoSize = true;
		this.PerBatchLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PerBatchLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PerBatchLabel.Location = new System.Drawing.Point(151, 51);
		this.PerBatchLabel.Name = "PerBatchLabel";
		this.PerBatchLabel.Size = new System.Drawing.Size(64, 13);
		this.PerBatchLabel.TabIndex = 8;
		this.PerBatchLabel.Text = "( per batch )";
		this.NumLabelsTextBox.BackColor = System.Drawing.Color.LightPink;
		this.NumLabelsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NumLabelsTextBox.Location = new System.Drawing.Point(107, 48);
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
		this.LabelImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LabelImage.Location = new System.Drawing.Point(10, 12);
		this.LabelImage.Name = "LabelImage";
		this.LabelImage.Size = new System.Drawing.Size(482, 263);
		this.LabelImage.TabIndex = 13;
		this.LabelImage.TabStop = false;
		base.AcceptButton = this.BatchPrintButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.BatchPrintCancelButton;
		base.ClientSize = new System.Drawing.Size(506, 528);
		base.ControlBox = false;
		base.Controls.Add(this.LabelImage);
		base.Controls.Add(this.LabelFormatGroupBox);
		base.Controls.Add(this.BatchPrintCancelButton);
		base.Controls.Add(this.BatchPrintButton);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cBatchPrintForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Print Batch Label";
		((System.ComponentModel.ISupportInitialize)this.PageImageBox).EndInit();
		this.LabelFormatGroupBox.ResumeLayout(false);
		this.LabelFormatGroupBox.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.LabelImage).EndInit();
		base.ResumeLayout(false);
	}
}
