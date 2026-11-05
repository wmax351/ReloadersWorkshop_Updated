using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cLoadEvaluationForm : Form
{
	private bool m_fInitialized;

	private cDataFiles m_DataFiles;

	private cLoadList m_LoadList;

	private cEvaluationListView m_EvaluationListView;

	private IContainer components;

	private GroupBox FiltersGroupBox;

	private Label label1;

	private ComboBox CaliberCombo;

	private Button CloseButton;

	private RadioButton FactoryTestRadioButton;

	private Label label5;

	private Label label4;

	private ComboBox CaseCombo;

	private Label label3;

	private ComboBox PrimerCombo;

	private Label label2;

	private ComboBox PowderCombo;

	private ComboBox BulletCombo;

	public cLoadEvaluationForm(cDataFiles DataFiles, cLoadList LoadList)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_LoadList = LoadList;
		FactoryTestRadioButton.Click += OnFactoryTestClicked;
		CaliberCombo.SelectedIndexChanged += OnCaliberSelected;
		BulletCombo.SelectedIndexChanged += OnBulletSelected;
		CaseCombo.SelectedIndexChanged += OnCaseSelected;
		PowderCombo.SelectedIndexChanged += OnPowderSelected;
		PrimerCombo.SelectedIndexChanged += OnPrimerSelected;
		SetClientSizeCore(FiltersGroupBox.Location.X + FiltersGroupBox.Width + 10, CloseButton.Location.Y + CloseButton.Height + 20);
		PopulateComboBoxes();
		m_EvaluationListView = new cEvaluationListView(m_DataFiles, m_LoadList);
		Controls.Add(m_EvaluationListView);
		m_EvaluationListView.Populate();
		m_fInitialized = true;
		if (m_DataFiles.Preferences.EvaluationListSize.Width != 0 && m_DataFiles.Preferences.EvaluationListSize.Height != 0)
		{
			Size = m_DataFiles.Preferences.EvaluationListSize;
		}
		if (m_DataFiles.Preferences.EvaluationListLocation.X != 0 && m_DataFiles.Preferences.EvaluationListLocation.Y != 0)
		{
			Location = m_DataFiles.Preferences.EvaluationListLocation;
		}
		SetControlPositions();
		UpdateButtons();
	}

	protected void OnBulletSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_EvaluationListView.Bullet = (cBullet)((BulletCombo.SelectedIndex > 0) ? BulletCombo.SelectedItem : null);
		}
	}

	protected void OnCaliberSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_EvaluationListView.Caliber = (cCaliber)((CaliberCombo.SelectedIndex > 0) ? CaliberCombo.SelectedItem : null);
		}
	}

	protected void OnCaseSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_EvaluationListView.Case = (cCase)((CaseCombo.SelectedIndex > 0) ? CaseCombo.SelectedItem : null);
		}
	}

	protected void OnFactoryTestClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			FactoryTestRadioButton.Checked = !FactoryTestRadioButton.Checked;
			m_EvaluationListView.FactoryTest = FactoryTestRadioButton.Checked;
			PopulateComboBoxes();
		}
	}

	protected override void OnMove(EventArgs e)
	{
		if (m_fInitialized)
		{
			base.OnMove(e);
			m_DataFiles.Preferences.EvaluationListLocation = Location;
		}
	}

	protected void OnPowderSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_EvaluationListView.Powder = (cPowder)((PowderCombo.SelectedIndex > 0) ? PowderCombo.SelectedItem : null);
		}
	}

	protected void OnPrimerSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_EvaluationListView.Primer = (cPrimer)((PrimerCombo.SelectedIndex > 0) ? PrimerCombo.SelectedItem : null);
		}
	}

	protected override void OnResize(EventArgs e)
	{
		if (m_fInitialized)
		{
			base.OnResize(e);
			SetControlPositions();
			m_DataFiles.Preferences.EvaluationListSize = Size;
		}
	}

	private void PopulateComboBoxes()
	{
		CaliberCombo.Items.Clear();
		BulletCombo.Items.Clear();
		PowderCombo.Items.Clear();
		PrimerCombo.Items.Clear();
		CaseCombo.Items.Clear();
		CaliberCombo.Items.Add("Any Caliber");
		BulletCombo.Items.Add("Any Bullet");
		PowderCombo.Items.Add("Any Powder");
		PrimerCombo.Items.Add("Any Primer");
		CaseCombo.Items.Add("Any Case");
		foreach (cLoad load in m_LoadList)
		{
			bool flag = FactoryTestRadioButton.Checked;
			if (!flag)
			{
				foreach (cCharge charge in load.ChargeList)
				{
					foreach (cChargeTest test in charge.TestList)
					{
						if (test.BatchID != 0)
						{
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				if (!CaliberCombo.Items.Contains(load.Caliber))
				{
					CaliberCombo.Items.Add(load.Caliber);
				}
				if (!BulletCombo.Items.Contains(load.Bullet))
				{
					BulletCombo.Items.Add(load.Bullet);
				}
				if (!PowderCombo.Items.Contains(load.Powder))
				{
					PowderCombo.Items.Add(load.Powder);
				}
				if (!PrimerCombo.Items.Contains(load.Primer))
				{
					PrimerCombo.Items.Add(load.Primer);
				}
				if (!CaseCombo.Items.Contains(load.Case))
				{
					CaseCombo.Items.Add(load.Case);
				}
			}
		}
		CaliberCombo.SelectedIndex = 0;
		BulletCombo.SelectedIndex = 0;
		PowderCombo.SelectedIndex = 0;
		PrimerCombo.SelectedIndex = 0;
		CaseCombo.SelectedIndex = 0;
	}

	private void SetControlPositions()
	{
		int num = ClientRectangle.Height - 20 - CloseButton.Height;
		int num2 = ClientRectangle.Width / 2 - CloseButton.Width / 2;
		CloseButton.Location = new Point(num2, num);
		m_EvaluationListView.Location = new Point(10, FiltersGroupBox.Location.Y + FiltersGroupBox.Height + 20);
		m_EvaluationListView.Size = new Size(ClientRectangle.Width - 30, num - m_EvaluationListView.Location.Y - 20);
	}

	private void UpdateButtons()
	{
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
		this.FiltersGroupBox = new System.Windows.Forms.GroupBox();
		this.label5 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.CaseCombo = new System.Windows.Forms.ComboBox();
		this.label3 = new System.Windows.Forms.Label();
		this.PrimerCombo = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.PowderCombo = new System.Windows.Forms.ComboBox();
		this.BulletCombo = new System.Windows.Forms.ComboBox();
		this.FactoryTestRadioButton = new System.Windows.Forms.RadioButton();
		this.label1 = new System.Windows.Forms.Label();
		this.CaliberCombo = new System.Windows.Forms.ComboBox();
		this.CloseButton = new System.Windows.Forms.Button();
		this.FiltersGroupBox.SuspendLayout();
		base.SuspendLayout();
		this.FiltersGroupBox.Controls.Add(this.label5);
		this.FiltersGroupBox.Controls.Add(this.label4);
		this.FiltersGroupBox.Controls.Add(this.CaseCombo);
		this.FiltersGroupBox.Controls.Add(this.label3);
		this.FiltersGroupBox.Controls.Add(this.PrimerCombo);
		this.FiltersGroupBox.Controls.Add(this.label2);
		this.FiltersGroupBox.Controls.Add(this.PowderCombo);
		this.FiltersGroupBox.Controls.Add(this.BulletCombo);
		this.FiltersGroupBox.Controls.Add(this.FactoryTestRadioButton);
		this.FiltersGroupBox.Controls.Add(this.label1);
		this.FiltersGroupBox.Controls.Add(this.CaliberCombo);
		this.FiltersGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FiltersGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FiltersGroupBox.Location = new System.Drawing.Point(10, 13);
		this.FiltersGroupBox.Name = "FiltersGroupBox";
		this.FiltersGroupBox.Size = new System.Drawing.Size(943, 87);
		this.FiltersGroupBox.TabIndex = 0;
		this.FiltersGroupBox.TabStop = false;
		this.FiltersGroupBox.Text = "Filters";
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label5.Location = new System.Drawing.Point(649, 57);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(34, 13);
		this.label5.TabIndex = 3;
		this.label5.Text = "Case:";
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label4.Location = new System.Drawing.Point(644, 30);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(39, 13);
		this.label4.TabIndex = 3;
		this.label4.Text = "Primer:";
		this.CaseCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CaseCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaseCombo.FormattingEnabled = true;
		this.CaseCombo.Location = new System.Drawing.Point(689, 54);
		this.CaseCombo.Name = "CaseCombo";
		this.CaseCombo.Size = new System.Drawing.Size(200, 21);
		this.CaseCombo.TabIndex = 4;
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(319, 57);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(46, 13);
		this.label3.TabIndex = 3;
		this.label3.Text = "Powder:";
		this.PrimerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.PrimerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PrimerCombo.FormattingEnabled = true;
		this.PrimerCombo.Location = new System.Drawing.Point(689, 27);
		this.PrimerCombo.Name = "PrimerCombo";
		this.PrimerCombo.Size = new System.Drawing.Size(200, 21);
		this.PrimerCombo.TabIndex = 2;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(329, 30);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(36, 13);
		this.label2.TabIndex = 5;
		this.label2.Text = "Bullet:";
		this.PowderCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.PowderCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderCombo.FormattingEnabled = true;
		this.PowderCombo.Location = new System.Drawing.Point(367, 54);
		this.PowderCombo.Name = "PowderCombo";
		this.PowderCombo.Size = new System.Drawing.Size(200, 21);
		this.PowderCombo.TabIndex = 3;
		this.BulletCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BulletCombo.DropDownWidth = 300;
		this.BulletCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletCombo.FormattingEnabled = true;
		this.BulletCombo.Location = new System.Drawing.Point(367, 27);
		this.BulletCombo.Name = "BulletCombo";
		this.BulletCombo.Size = new System.Drawing.Size(250, 21);
		this.BulletCombo.TabIndex = 1;
		this.FactoryTestRadioButton.AutoCheck = false;
		this.FactoryTestRadioButton.AutoSize = true;
		this.FactoryTestRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.FactoryTestRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FactoryTestRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FactoryTestRadioButton.Location = new System.Drawing.Point(102, 55);
		this.FactoryTestRadioButton.Name = "FactoryTestRadioButton";
		this.FactoryTestRadioButton.Size = new System.Drawing.Size(154, 17);
		this.FactoryTestRadioButton.TabIndex = 5;
		this.FactoryTestRadioButton.TabStop = true;
		this.FactoryTestRadioButton.Text = "Include Factory Test Data?";
		this.FactoryTestRadioButton.UseVisualStyleBackColor = true;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(41, 30);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(42, 13);
		this.label1.TabIndex = 1;
		this.label1.Text = "Caliber:";
		this.CaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberCombo.FormattingEnabled = true;
		this.CaliberCombo.Location = new System.Drawing.Point(89, 27);
		this.CaliberCombo.Name = "CaliberCombo";
		this.CaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.CaliberCombo.TabIndex = 0;
		this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.CloseButton.Location = new System.Drawing.Point(446, 448);
		this.CloseButton.Name = "CloseButton";
		this.CloseButton.Size = new System.Drawing.Size(75, 23);
		this.CloseButton.TabIndex = 1;
		this.CloseButton.Text = "Close";
		this.CloseButton.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.CloseButton;
		base.ClientSize = new System.Drawing.Size(967, 494);
		base.ControlBox = false;
		base.Controls.Add(this.CloseButton);
		base.Controls.Add(this.FiltersGroupBox);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cLoadEvaluationForm";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Load Evaluation";
		this.FiltersGroupBox.ResumeLayout(false);
		this.FiltersGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
