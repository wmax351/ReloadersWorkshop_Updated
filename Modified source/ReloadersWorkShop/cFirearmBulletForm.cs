using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cFirearmBulletForm : Form
{
	private const string cm_strCOLToolTip = "The COAL to which cartridges using this bullet for this firearm should be set.";

	private const string cm_strCBTOToolTip = "The CBTO (Cartridge Base To Ogive) to which cartridges using this bullet for this firearm should be set.";

	private const string cm_strJumpToolTip = "The Jump, or  distance the bullet travels before engaging the rifling in the bore.";

	private bool m_fInitialized;

	private bool m_fChanged;

	private cFirearmBullet m_FirearmBullet;

	private cFirearm m_Firearm;

	private cCaliber m_Caliber;

	private cBullet m_Bullet;

	private Bitmap m_BulletBitmap;

	private cDataFiles m_DataFiles;

	private bool m_fAdd = true;

	private IContainer components;

	private Label FirearmLabel;

	private GroupBox BulletDataGroupBox;

	private ComboBox BulletCombo;

	private Button FirearmBulletOKButton;

	private Button FirearmBulletCancelButton;

	private PictureBox BulletImage;

	private Label MaxCOALLabel;

	private cDoubleValueTextBox CBTOTextBox;

	private cDoubleValueTextBox COALTextBox;

	private Label COLMeasurementLabel;

	private Label CBTOMeasurementLabel;

	private Label JumpMeasurementLabel;

	private cDoubleValueTextBox JumpTextBox;

	public cFirearmBullet FirearmBullet => m_FirearmBullet;

	public cFirearmBulletForm(cFirearmBullet FirearmBullet, cFirearm Firearm, cCaliber Caliber, cDataFiles DataFiles)
	{
		InitializeComponent();
		m_Firearm = Firearm;
		m_Caliber = Caliber;
		m_DataFiles = DataFiles;
		string text = "";
		if (FirearmBullet == null)
		{
			FirearmBulletOKButton.Text = "Add";
			text = "Add";
			m_FirearmBullet = new cFirearmBullet();
			m_FirearmBullet.Caliber = m_Caliber;
		}
		else
		{
			m_FirearmBullet = new cFirearmBullet(FirearmBullet);
			FirearmBulletOKButton.Text = "Update";
			text = "Update";
			m_fAdd = false;
		}
		SetClientSizeCore(BulletDataGroupBox.Location.X + BulletDataGroupBox.Width + 10, FirearmBulletCancelButton.Location.Y + FirearmBulletCancelButton.Height + 20);
		text += " Firearm Specific Bullet Data";
		Text = text;
		BulletCombo.SelectedIndexChanged += OnBulletSelected;
		COALTextBox.TextChanged += OnCOLChanged;
		CBTOTextBox.TextChanged += OnCBTOChanged;
		JumpTextBox.TextChanged += OnJumpChanged;
		FirearmBulletOKButton.Click += OnOKClicked;
		COALTextBox.MinValue = cDataFiles.StandardToMetric(m_Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension);
		COALTextBox.MaxValue = cDataFiles.StandardToMetric(m_Caliber.MaxCOL, cDataFiles.eDataType.Dimension);
		COALTextBox.NumDecimals = m_DataFiles.Preferences.DimensionDecimals;
		COALTextBox.ToolTip = "The COAL to which cartridges using this bullet for this firearm should be set.";
		CBTOTextBox.MinValue = 0.0;
		CBTOTextBox.MaxValue = cDataFiles.StandardToMetric(m_Caliber.MaxCOL, cDataFiles.eDataType.Dimension);
		CBTOTextBox.NumDecimals = m_DataFiles.Preferences.DimensionDecimals;
		CBTOTextBox.ToolTip = "The CBTO (Cartridge Base To Ogive) to which cartridges using this bullet for this firearm should be set.";
		JumpTextBox.MinValue = 0.0;
		JumpTextBox.MaxValue = cDataFiles.StandardToMetric(0.5, cDataFiles.eDataType.Dimension);
		JumpTextBox.NumDecimals = m_DataFiles.Preferences.DimensionDecimals;
		JumpTextBox.ToolTip = "The Jump, or  distance the bullet travels before engaging the rifling in the bore.";
		BulletCombo.Items.Clear();
		if (m_fAdd)
		{
			foreach (cBullet bullet in DataFiles.BulletList)
			{
				if ((!m_DataFiles.Preferences.HideUncheckedSupplies || bullet.Checked) && bullet.HasCaliber(m_Caliber) && m_Firearm.FirearmType == bullet.FirearmType && !m_Firearm.HasBullet(bullet, m_Caliber))
				{
					BulletCombo.Items.Add(bullet);
				}
			}
		}
		else
		{
			BulletCombo.Items.Add(m_FirearmBullet.Bullet);
		}
		if (BulletCombo.Items.Count > 0)
		{
			BulletCombo.SelectedIndex = 0;
		}
		cDataFiles.SetMetricLabel(COLMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(CBTOMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(JumpMeasurementLabel, cDataFiles.eDataType.Dimension);
		FirearmLabel.Text = m_Firearm.ToString() + " - " + m_Caliber.ToString();
		string format = COALTextBox.FormatString + "{1}";
		MaxCOALLabel.Text = string.Format(format, cDataFiles.StandardToMetric(m_Caliber.MaxCOL, cDataFiles.eDataType.Dimension), cDataFiles.MetricString(cDataFiles.eDataType.Dimension));
		COALTextBox.Value = cDataFiles.StandardToMetric(m_FirearmBullet.COL, cDataFiles.eDataType.Dimension);
		CBTOTextBox.Value = ((m_Firearm.FirearmType == cFirearm.eFireArmType.Rifle) ? cDataFiles.StandardToMetric(m_FirearmBullet.CBTO, cDataFiles.eDataType.Dimension) : 0.0);
		CBTOTextBox.Enabled = m_Firearm.FirearmType == cFirearm.eFireArmType.Rifle;
		JumpTextBox.Value = ((m_Firearm.FirearmType == cFirearm.eFireArmType.Rifle) ? cDataFiles.StandardToMetric(m_FirearmBullet.Jump, cDataFiles.eDataType.Dimension) : 0.0);
		JumpTextBox.Enabled = m_Firearm.FirearmType == cFirearm.eFireArmType.Rifle;
		m_fInitialized = true;
		UpdateButtons();
	}

	private void OnBulletSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Bullet = (cBullet)BulletCombo.SelectedItem;
			SetBulletImage();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnCOLChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_FirearmBullet.COL = cDataFiles.MetricToStandard(COALTextBox.Value, cDataFiles.eDataType.Dimension);
			if (m_FirearmBullet.COL != 0.0)
			{
				CBTOTextBox.MinValue = 0.0;
			}
			else
			{
				CBTOTextBox.MinValue = cDataFiles.StandardToMetric(m_Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension);
			}
			CBTOTextBox.MaxValue = COALTextBox.Value;
			SetBulletImage();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnCBTOChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_FirearmBullet.CBTO = cDataFiles.MetricToStandard(CBTOTextBox.Value, cDataFiles.eDataType.Dimension);
			COALTextBox.MinValue = ((cDataFiles.StandardToMetric(m_Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension) <= CBTOTextBox.Value) ? CBTOTextBox.Value : cDataFiles.StandardToMetric(m_Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension));
			SetBulletImage();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnJumpChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_FirearmBullet.Jump = cDataFiles.MetricToStandard(JumpTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		m_FirearmBullet.Bullet = (cBullet)BulletCombo.SelectedItem;
		m_FirearmBullet.COL = cDataFiles.MetricToStandard(COALTextBox.Value, cDataFiles.eDataType.Dimension);
		m_FirearmBullet.CBTO = ((m_Firearm.FirearmType == cFirearm.eFireArmType.Rifle) ? cDataFiles.MetricToStandard(CBTOTextBox.Value, cDataFiles.eDataType.Dimension) : 0.0);
	}

	private void SetBulletImage()
	{
		try
		{
			string filename = $"Images\\{m_Bullet.Manufacturer.Name} {m_Bullet.PartNumber} Bullet.jpg";
			m_BulletBitmap = new Bitmap(filename);
		}
		catch
		{
			m_BulletBitmap = null;
		}
		BulletImage.Image = m_BulletBitmap;
	}

	private void UpdateButtons()
	{
		bool enabled = m_fChanged;
		if (!COALTextBox.ValueOK)
		{
			enabled = false;
		}
		CBTOTextBox.Enabled = m_Firearm.FirearmType == cFirearm.eFireArmType.Rifle;
		if (CBTOTextBox.Enabled && CBTOTextBox.Value != 0.0 && CBTOTextBox.Value <= cDataFiles.StandardToMetric(m_Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension) + cDataFiles.StandardToMetric(0.05, cDataFiles.eDataType.Dimension))
		{
			enabled = false;
		}
		if (COALTextBox.Value == 0.0 && CBTOTextBox.Enabled && CBTOTextBox.Value == 0.0)
		{
			enabled = false;
		}
		FirearmBulletOKButton.Enabled = enabled;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (components != null)
			{
				components.Dispose();
			}
			if (m_BulletBitmap != null)
			{
				m_BulletBitmap.Dispose();
			}
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.COLMeasurementLabel = new System.Windows.Forms.Label();
		this.CBTOMeasurementLabel = new System.Windows.Forms.Label();
		this.FirearmLabel = new System.Windows.Forms.Label();
		this.BulletDataGroupBox = new System.Windows.Forms.GroupBox();
		this.CBTOTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.COALTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.MaxCOALLabel = new System.Windows.Forms.Label();
		this.BulletImage = new System.Windows.Forms.PictureBox();
		this.BulletCombo = new System.Windows.Forms.ComboBox();
		this.FirearmBulletOKButton = new System.Windows.Forms.Button();
		this.FirearmBulletCancelButton = new System.Windows.Forms.Button();
		this.JumpMeasurementLabel = new System.Windows.Forms.Label();
		this.JumpTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		this.BulletDataGroupBox.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.BulletImage).BeginInit();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(20, 50);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label1";
		label.Size = new System.Drawing.Size(61, 13);
		label.TabIndex = 7;
		label.Text = "Max COAL:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(163, 75);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label5";
		label2.Size = new System.Drawing.Size(39, 13);
		label2.TabIndex = 4;
		label2.Text = "CBTO:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(42, 75);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label4";
		label3.Size = new System.Drawing.Size(38, 13);
		label3.TabIndex = 3;
		label3.Text = "COAL:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(45, 25);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label3";
		label4.Size = new System.Drawing.Size(36, 13);
		label4.TabIndex = 0;
		label4.Text = "Bullet:";
		this.COLMeasurementLabel.AutoSize = true;
		this.COLMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.COLMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.COLMeasurementLabel.Location = new System.Drawing.Point(128, 75);
		this.COLMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.COLMeasurementLabel.Name = "COLMeasurementLabel";
		this.COLMeasurementLabel.Size = new System.Drawing.Size(15, 13);
		this.COLMeasurementLabel.TabIndex = 51;
		this.COLMeasurementLabel.Text = "in";
		this.CBTOMeasurementLabel.AutoSize = true;
		this.CBTOMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTOMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CBTOMeasurementLabel.Location = new System.Drawing.Point(250, 75);
		this.CBTOMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CBTOMeasurementLabel.Name = "CBTOMeasurementLabel";
		this.CBTOMeasurementLabel.Size = new System.Drawing.Size(15, 13);
		this.CBTOMeasurementLabel.TabIndex = 52;
		this.CBTOMeasurementLabel.Text = "in";
		this.FirearmLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmLabel.Location = new System.Drawing.Point(9, 15);
		this.FirearmLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmLabel.Name = "FirearmLabel";
		this.FirearmLabel.Size = new System.Drawing.Size(503, 19);
		this.FirearmLabel.TabIndex = 1;
		this.FirearmLabel.Text = "Firearm";
		this.FirearmLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.BulletDataGroupBox.BackColor = System.Drawing.SystemColors.Control;
		this.BulletDataGroupBox.Controls.Add(this.JumpMeasurementLabel);
		this.BulletDataGroupBox.Controls.Add(this.JumpTextBox);
		this.BulletDataGroupBox.Controls.Add(label5);
		this.BulletDataGroupBox.Controls.Add(this.CBTOMeasurementLabel);
		this.BulletDataGroupBox.Controls.Add(this.COLMeasurementLabel);
		this.BulletDataGroupBox.Controls.Add(this.CBTOTextBox);
		this.BulletDataGroupBox.Controls.Add(this.COALTextBox);
		this.BulletDataGroupBox.Controls.Add(this.MaxCOALLabel);
		this.BulletDataGroupBox.Controls.Add(label);
		this.BulletDataGroupBox.Controls.Add(this.BulletImage);
		this.BulletDataGroupBox.Controls.Add(label2);
		this.BulletDataGroupBox.Controls.Add(label3);
		this.BulletDataGroupBox.Controls.Add(this.BulletCombo);
		this.BulletDataGroupBox.Controls.Add(label4);
		this.BulletDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.BulletDataGroupBox.Location = new System.Drawing.Point(10, 46);
		this.BulletDataGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.BulletDataGroupBox.Name = "BulletDataGroupBox";
		this.BulletDataGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.BulletDataGroupBox.Size = new System.Drawing.Size(502, 131);
		this.BulletDataGroupBox.TabIndex = 0;
		this.BulletDataGroupBox.TabStop = false;
		this.BulletDataGroupBox.Text = "Bullet Data";
		this.CBTOTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CBTOTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTOTextBox.Location = new System.Drawing.Point(207, 72);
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
		this.COALTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.COALTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.COALTextBox.Location = new System.Drawing.Point(85, 72);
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
		this.MaxCOALLabel.AutoSize = true;
		this.MaxCOALLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxCOALLabel.Location = new System.Drawing.Point(86, 47);
		this.MaxCOALLabel.Name = "MaxCOALLabel";
		this.MaxCOALLabel.Size = new System.Drawing.Size(49, 17);
		this.MaxCOALLabel.TabIndex = 8;
		this.MaxCOALLabel.Text = "0.000";
		this.BulletImage.Location = new System.Drawing.Point(413, 20);
		this.BulletImage.Margin = new System.Windows.Forms.Padding(2);
		this.BulletImage.Name = "BulletImage";
		this.BulletImage.Size = new System.Drawing.Size(75, 100);
		this.BulletImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.BulletImage.TabIndex = 6;
		this.BulletImage.TabStop = false;
		this.BulletCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BulletCombo.DropDownWidth = 300;
		this.BulletCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletCombo.FormattingEnabled = true;
		this.BulletCombo.Location = new System.Drawing.Point(89, 22);
		this.BulletCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BulletCombo.Name = "BulletCombo";
		this.BulletCombo.Size = new System.Drawing.Size(250, 21);
		this.BulletCombo.TabIndex = 0;
		this.FirearmBulletOKButton.BackColor = System.Drawing.SystemColors.Control;
		this.FirearmBulletOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.FirearmBulletOKButton.Location = new System.Drawing.Point(189, 192);
		this.FirearmBulletOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.FirearmBulletOKButton.Name = "FirearmBulletOKButton";
		this.FirearmBulletOKButton.Size = new System.Drawing.Size(56, 19);
		this.FirearmBulletOKButton.TabIndex = 1;
		this.FirearmBulletOKButton.Text = "Add";
		this.FirearmBulletOKButton.UseVisualStyleBackColor = false;
		this.FirearmBulletCancelButton.BackColor = System.Drawing.SystemColors.Control;
		this.FirearmBulletCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FirearmBulletCancelButton.Location = new System.Drawing.Point(278, 192);
		this.FirearmBulletCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.FirearmBulletCancelButton.Name = "FirearmBulletCancelButton";
		this.FirearmBulletCancelButton.Size = new System.Drawing.Size(56, 19);
		this.FirearmBulletCancelButton.TabIndex = 2;
		this.FirearmBulletCancelButton.Text = "Cancel";
		this.FirearmBulletCancelButton.UseVisualStyleBackColor = false;
		this.JumpMeasurementLabel.AutoSize = true;
		this.JumpMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.JumpMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.JumpMeasurementLabel.Location = new System.Drawing.Point(368, 75);
		this.JumpMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.JumpMeasurementLabel.Name = "JumpMeasurementLabel";
		this.JumpMeasurementLabel.Size = new System.Drawing.Size(15, 13);
		this.JumpMeasurementLabel.TabIndex = 55;
		this.JumpMeasurementLabel.Text = "in";
		this.JumpTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.JumpTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.JumpTextBox.Location = new System.Drawing.Point(325, 72);
		this.JumpTextBox.MaxLength = 5;
		this.JumpTextBox.MaxValue = 0.0;
		this.JumpTextBox.MinValue = 0.0;
		this.JumpTextBox.Name = "JumpTextBox";
		this.JumpTextBox.NumDecimals = 3;
		this.JumpTextBox.Size = new System.Drawing.Size(38, 20);
		this.JumpTextBox.TabIndex = 53;
		this.JumpTextBox.Text = "0.000";
		this.JumpTextBox.ToolTip = "";
		this.JumpTextBox.Value = 0.0;
		this.JumpTextBox.ZeroAllowed = true;
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(285, 75);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label6";
		label5.Size = new System.Drawing.Size(35, 13);
		label5.TabIndex = 54;
		label5.Text = "Jump:";
		base.AcceptButton = this.FirearmBulletOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Control;
		base.CancelButton = this.FirearmBulletCancelButton;
		base.ClientSize = new System.Drawing.Size(518, 212);
		base.ControlBox = false;
		base.Controls.Add(this.FirearmBulletCancelButton);
		base.Controls.Add(this.FirearmBulletOKButton);
		base.Controls.Add(this.BulletDataGroupBox);
		base.Controls.Add(this.FirearmLabel);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cFirearmBulletForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Firearm Specific Bullet Data";
		this.BulletDataGroupBox.ResumeLayout(false);
		this.BulletDataGroupBox.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.BulletImage).EndInit();
		base.ResumeLayout(false);
	}
}
