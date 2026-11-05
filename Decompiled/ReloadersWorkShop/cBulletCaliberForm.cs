using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cBulletCaliberForm : Form
{
	private const string cm_strCaliberToolTip = "Select a cartridge for which this bullet is usable.";

	private const string cm_strCOLToolTip = "The manufacturer's recommended Cartridge Overall Length for cartridges using this bullet.";

	private const string cm_strCBTOToolTip = "The length of cartridges using this bullet as measured from the case head to the ogive.";

	private bool m_fInitialized;

	private cBullet m_Bullet;

	private cDataFiles m_DataFiles;

	private bool m_fAdd;

	private cBulletCaliber m_BulletCaliber;

	private bool m_fChanged;

	private ToolTip m_CaliberToolTip = new ToolTip();

	private IContainer components;

	private Label BulletLabel;

	private ComboBox CaliberCombo;

	private Button BulletCaliberOKButton;

	private Button BulletCaliberCancelButton;

	private Label MaxCOLLabel;

	private cDoubleValueTextBox COALTextBox;

	private cDoubleValueTextBox CBTOTextBox;

	private Label SelectedCaliberLabel;

	private Label COALMeasurementLabel;

	private Label CBTOMeasurementLabel;

	public cBulletCaliber BulletCaliber => m_BulletCaliber;

	public cBulletCaliberForm(cBulletCaliber BulletCaliber, cBullet Bullet, cDataFiles DataFiles)
	{
		InitializeComponent();
		m_Bullet = Bullet;
		m_DataFiles = DataFiles;
		cCaliber.CurrentFirearmType = m_Bullet.FirearmType;
		if (BulletCaliber == null)
		{
			BulletCaliberOKButton.Text = "Add";
			m_fAdd = true;
			m_BulletCaliber = new cBulletCaliber();
		}
		else
		{
			m_BulletCaliber = new cBulletCaliber(BulletCaliber);
			BulletCaliberOKButton.Text = "Update";
		}
		SetClientSizeCore(SelectedCaliberLabel.Location.X + SelectedCaliberLabel.Width + 10, BulletCaliberCancelButton.Location.Y + BulletCaliberCancelButton.Height + 20);
		CaliberCombo.SelectedIndexChanged += OnCaliberChanged;
		COALTextBox.TextChanged += OnCOLTextChanged;
		CBTOTextBox.TextChanged += OnCBTOTextChanged;
		BulletCaliberOKButton.Click += OnOKClicked;
		SetInputParameters();
		PopulateCaliberCombo();
		SetStaticToolTips();
		string text;
		if (BulletCaliber == null)
		{
			text = "Add";
			m_fChanged = true;
		}
		else
		{
			text = "Edit";
			m_fChanged = false;
		}
		text += " Cartridge Specific Data";
		Text = text;
		m_fInitialized = true;
		UpdateButtons();
	}

	private void OnCaliberChanged(object sender, EventArgs e)
	{
		if (!m_fInitialized)
		{
			return;
		}
		cCaliber cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
		if (m_BulletCaliber.CompareTo(cCaliber2) == 0)
		{
			return;
		}
		m_BulletCaliber.Caliber = cCaliber2;
		m_fChanged = true;
		if (cCaliber2 != null)
		{
			if (m_DataFiles.Preferences.LastBulletCaliber != null && m_DataFiles.Preferences.LastBulletCaliber.CompareTo(cCaliber2) == 0)
			{
				m_BulletCaliber.COL = m_DataFiles.Preferences.LastBulletCaliberCOL;
			}
			else
			{
				m_BulletCaliber.COL = cCaliber2.MaxCOL;
			}
			m_BulletCaliber.CBTO = 0.0;
			COALTextBox.Value = cDataFiles.StandardToMetric(m_BulletCaliber.COL, cDataFiles.eDataType.Dimension);
			CBTOTextBox.Value = cDataFiles.StandardToMetric(m_BulletCaliber.CBTO, cDataFiles.eDataType.Dimension);
			SetMaxCOALLabel(cCaliber2);
		}
		UpdateButtons();
	}

	private void OnCOLTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_BulletCaliber.COL = cDataFiles.StandardToMetric(COALTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnCBTOTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_BulletCaliber.CBTO = cDataFiles.StandardToMetric(CBTOTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		m_BulletCaliber.Caliber = (cCaliber)CaliberCombo.SelectedItem;
		m_BulletCaliber.COL = cDataFiles.MetricToStandard(COALTextBox.Value, cDataFiles.eDataType.Dimension);
		m_BulletCaliber.CBTO = cDataFiles.MetricToStandard(CBTOTextBox.Value, cDataFiles.eDataType.Dimension);
		m_DataFiles.Preferences.LastBulletCaliber = m_BulletCaliber.Caliber;
		m_DataFiles.Preferences.LastBulletCaliberCOL = m_BulletCaliber.COL;
	}

	private void PopulateBulletCaliberData()
	{
		BulletLabel.Text = m_Bullet.ToString();
		cCaliber cCaliber2 = null;
		double num = 0.0;
		if (CaliberCombo.SelectedItem != null)
		{
			cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
		}
		num = ((cCaliber2 != null && (cCaliber2.CompareTo(m_DataFiles.Preferences.LastBulletCaliber) != 0 || m_DataFiles.Preferences.LastBulletCaliberCOL == 0.0)) ? cCaliber2.MaxCOL : m_DataFiles.Preferences.LastBulletCaliberCOL);
		if (m_BulletCaliber.COL == 0.0)
		{
			m_BulletCaliber.COL = num;
		}
		COALTextBox.Value = cDataFiles.StandardToMetric(m_BulletCaliber.COL, cDataFiles.eDataType.Dimension);
		CBTOTextBox.Value = cDataFiles.StandardToMetric(m_BulletCaliber.CBTO, cDataFiles.eDataType.Dimension);
		SetMaxCOALLabel(cCaliber2);
	}

	private void PopulateCaliberCombo()
	{
		cCaliber.CurrentFirearmType = m_Bullet.FirearmType;
		if (!m_fAdd)
		{
			CaliberCombo.Items.Add(m_BulletCaliber.Caliber);
			CaliberCombo.SelectedIndex = 0;
			PopulateBulletCaliberData();
			return;
		}
		foreach (cCaliber caliber in m_DataFiles.CaliberList)
		{
			if (!(Math.Round(caliber.MinBulletDiameter, 3) <= Math.Round(m_Bullet.Diameter, 3)) || !(Math.Round(caliber.MaxBulletDiameter, 3) >= Math.Round(m_Bullet.Diameter, 3)) || !(Math.Round(caliber.MinBulletWeight, 3) <= Math.Round(m_Bullet.Weight, 3)) || !(Math.Round(caliber.MaxBulletWeight, 3) >= Math.Round(m_Bullet.Weight, 3)) || (!m_Bullet.CrossUse && caliber.FirearmType != m_Bullet.FirearmType) || caliber.Rimfire)
			{
				continue;
			}
			bool flag = false;
			foreach (cBulletCaliber bulletCaliber in m_Bullet.BulletCaliberList)
			{
				if (bulletCaliber.Caliber.CompareTo(caliber) == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				CaliberCombo.Items.Add(caliber);
			}
		}
		if (CaliberCombo.Items.Count > 0)
		{
			CaliberCombo.SelectedItem = m_BulletCaliber;
			if (CaliberCombo.SelectedIndex < 0)
			{
				if (m_DataFiles.Preferences.LastBulletCaliber != null)
				{
					CaliberCombo.SelectedItem = m_DataFiles.Preferences.LastBulletCaliber;
					COALTextBox.Value = m_DataFiles.Preferences.LastBulletCaliberCOL;
				}
				if (CaliberCombo.SelectedIndex == -1)
				{
					CaliberCombo.SelectedIndex = 0;
				}
			}
		}
		PopulateBulletCaliberData();
	}

	private void SetInputParameters()
	{
		cDataFiles.SetMetricLabel(COALMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(CBTOMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(COALTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(CBTOTextBox, cDataFiles.eDataType.Dimension);
	}

	private void SetMaxCOALLabel(cCaliber Caliber)
	{
		string text = "{0:F";
		text += $"{m_DataFiles.Preferences.DimensionDecimals:G0}";
		text += "}";
		MaxCOLLabel.Text = string.Format(text, (Caliber != null) ? cDataFiles.StandardToMetric(Caliber.MaxCOL, cDataFiles.eDataType.Dimension) : 0.0);
	}

	private void SetMinMax()
	{
		cCaliber cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
		if (cCaliber2 != null)
		{
			COALTextBox.MinValue = cDataFiles.StandardToMetric(cCaliber2.CaseTrimLength, cDataFiles.eDataType.Dimension);
			COALTextBox.MaxValue = cDataFiles.StandardToMetric(cCaliber2.MaxCOL, cDataFiles.eDataType.Dimension);
			if (CBTOTextBox.Value > 0.0)
			{
				CBTOTextBox.MinValue = cDataFiles.StandardToMetric(cCaliber2.CaseTrimLength, cDataFiles.eDataType.Dimension) + cDataFiles.StandardToMetric(0.001, cDataFiles.eDataType.Dimension);
			}
			else
			{
				CBTOTextBox.MinValue = 0.0;
			}
			CBTOTextBox.MaxValue = COALTextBox.MaxValue - 0.001;
		}
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_CaliberToolTip.ShowAlways = true;
			m_CaliberToolTip.RemoveAll();
			m_CaliberToolTip.SetToolTip(CaliberCombo, "Select a cartridge for which this bullet is usable.");
			COALTextBox.ToolTip = "The manufacturer's recommended Cartridge Overall Length for cartridges using this bullet.";
			CBTOTextBox.ToolTip = "The length of cartridges using this bullet as measured from the case head to the ogive.";
		}
	}

	private void UpdateButtons()
	{
		bool flag = m_fChanged;
		SetMinMax();
		if (CaliberCombo.SelectedIndex < 0)
		{
			flag = false;
		}
		if (flag && CaliberCombo.SelectedItem != null && COALTextBox.Text.Length > 0)
		{
			if (!COALTextBox.ValueOK)
			{
				flag = false;
			}
			if (!CBTOTextBox.ValueOK)
			{
				flag = false;
			}
		}
		BulletCaliberOKButton.Enabled = flag;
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
		this.COALMeasurementLabel = new System.Windows.Forms.Label();
		this.CBTOMeasurementLabel = new System.Windows.Forms.Label();
		this.SelectedCaliberLabel = new System.Windows.Forms.Label();
		this.BulletLabel = new System.Windows.Forms.Label();
		this.CaliberCombo = new System.Windows.Forms.ComboBox();
		this.BulletCaliberOKButton = new System.Windows.Forms.Button();
		this.BulletCaliberCancelButton = new System.Windows.Forms.Button();
		this.MaxCOLLabel = new System.Windows.Forms.Label();
		this.COALTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.CBTOTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Location = new System.Drawing.Point(16, 24);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label1";
		label.Size = new System.Drawing.Size(36, 13);
		label.TabIndex = 0;
		label.Text = "Bullet:";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(9, 49);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label3";
		label2.Size = new System.Drawing.Size(42, 13);
		label2.TabIndex = 3;
		label2.Text = "Caliber:";
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(33, 79);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label4";
		label3.Size = new System.Drawing.Size(38, 13);
		label3.TabIndex = 4;
		label3.Text = "COAL:";
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(158, 79);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label2";
		label4.Size = new System.Drawing.Size(61, 13);
		label4.TabIndex = 9;
		label4.Text = "Max COAL:";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(32, 104);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label7";
		label5.Size = new System.Drawing.Size(39, 13);
		label5.TabIndex = 13;
		label5.Text = "CBTO:";
		this.COALMeasurementLabel.AutoSize = true;
		this.COALMeasurementLabel.Location = new System.Drawing.Point(119, 79);
		this.COALMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.COALMeasurementLabel.Name = "COALMeasurementLabel";
		this.COALMeasurementLabel.Size = new System.Drawing.Size(15, 13);
		this.COALMeasurementLabel.TabIndex = 6;
		this.COALMeasurementLabel.Text = "in";
		this.CBTOMeasurementLabel.AutoSize = true;
		this.CBTOMeasurementLabel.Location = new System.Drawing.Point(119, 104);
		this.CBTOMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CBTOMeasurementLabel.Name = "CBTOMeasurementLabel";
		this.CBTOMeasurementLabel.Size = new System.Drawing.Size(15, 13);
		this.CBTOMeasurementLabel.TabIndex = 14;
		this.CBTOMeasurementLabel.Text = "in";
		this.SelectedCaliberLabel.AutoSize = true;
		this.SelectedCaliberLabel.Location = new System.Drawing.Point(223, 98);
		this.SelectedCaliberLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.SelectedCaliberLabel.Name = "SelectedCaliberLabel";
		this.SelectedCaliberLabel.Size = new System.Drawing.Size(120, 13);
		this.SelectedCaliberLabel.TabIndex = 11;
		this.SelectedCaliberLabel.Text = "(for the selected caliber)";
		this.BulletLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletLabel.Location = new System.Drawing.Point(56, 24);
		this.BulletLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletLabel.Name = "BulletLabel";
		this.BulletLabel.Size = new System.Drawing.Size(349, 19);
		this.BulletLabel.TabIndex = 1;
		this.BulletLabel.Text = "Bullet Description";
		this.CaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CaliberCombo.FormattingEnabled = true;
		this.CaliberCombo.Location = new System.Drawing.Point(56, 46);
		this.CaliberCombo.Margin = new System.Windows.Forms.Padding(2);
		this.CaliberCombo.Name = "CaliberCombo";
		this.CaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.CaliberCombo.TabIndex = 0;
		this.BulletCaliberOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.BulletCaliberOKButton.Location = new System.Drawing.Point(114, 166);
		this.BulletCaliberOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.BulletCaliberOKButton.Name = "BulletCaliberOKButton";
		this.BulletCaliberOKButton.Size = new System.Drawing.Size(56, 19);
		this.BulletCaliberOKButton.TabIndex = 3;
		this.BulletCaliberOKButton.Text = "OK";
		this.BulletCaliberOKButton.UseVisualStyleBackColor = true;
		this.BulletCaliberCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.BulletCaliberCancelButton.Location = new System.Drawing.Point(184, 166);
		this.BulletCaliberCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.BulletCaliberCancelButton.Name = "BulletCaliberCancelButton";
		this.BulletCaliberCancelButton.Size = new System.Drawing.Size(56, 19);
		this.BulletCaliberCancelButton.TabIndex = 4;
		this.BulletCaliberCancelButton.Text = "Cancel";
		this.BulletCaliberCancelButton.UseVisualStyleBackColor = true;
		this.MaxCOLLabel.AutoSize = true;
		this.MaxCOLLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxCOLLabel.Location = new System.Drawing.Point(223, 79);
		this.MaxCOLLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxCOLLabel.Name = "MaxCOLLabel";
		this.MaxCOLLabel.Size = new System.Drawing.Size(66, 13);
		this.MaxCOLLabel.TabIndex = 10;
		this.MaxCOLLabel.Text = "Max COAL";
		this.COALTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.COALTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.COALTextBox.Location = new System.Drawing.Point(76, 76);
		this.COALTextBox.MaxLength = 5;
		this.COALTextBox.MaxValue = 0.0;
		this.COALTextBox.MinValue = 0.0;
		this.COALTextBox.Name = "COALTextBox";
		this.COALTextBox.NumDecimals = 3;
		this.COALTextBox.Size = new System.Drawing.Size(38, 20);
		this.COALTextBox.TabIndex = 1;
		this.COALTextBox.Text = "0.000";
		this.COALTextBox.ToolTip = "";
		this.COALTextBox.Value = 0.0;
		this.COALTextBox.ZeroAllowed = true;
		this.CBTOTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CBTOTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTOTextBox.Location = new System.Drawing.Point(76, 101);
		this.CBTOTextBox.MaxLength = 5;
		this.CBTOTextBox.MaxValue = 0.0;
		this.CBTOTextBox.MinValue = 0.0;
		this.CBTOTextBox.Name = "CBTOTextBox";
		this.CBTOTextBox.NumDecimals = 3;
		this.CBTOTextBox.Size = new System.Drawing.Size(38, 20);
		this.CBTOTextBox.TabIndex = 2;
		this.CBTOTextBox.Text = "0.000";
		this.CBTOTextBox.ToolTip = "";
		this.CBTOTextBox.Value = 0.0;
		this.CBTOTextBox.ZeroAllowed = true;
		base.AcceptButton = this.BulletCaliberOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.BulletCaliberCancelButton;
		base.ClientSize = new System.Drawing.Size(355, 196);
		base.ControlBox = false;
		base.Controls.Add(this.CBTOMeasurementLabel);
		base.Controls.Add(this.CBTOTextBox);
		base.Controls.Add(this.COALTextBox);
		base.Controls.Add(label5);
		base.Controls.Add(this.SelectedCaliberLabel);
		base.Controls.Add(this.MaxCOLLabel);
		base.Controls.Add(label4);
		base.Controls.Add(this.BulletCaliberCancelButton);
		base.Controls.Add(this.BulletCaliberOKButton);
		base.Controls.Add(this.COALMeasurementLabel);
		base.Controls.Add(label3);
		base.Controls.Add(label2);
		base.Controls.Add(this.CaliberCombo);
		base.Controls.Add(this.BulletLabel);
		base.Controls.Add(label);
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cBulletCaliberForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Bullet Caliber";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
