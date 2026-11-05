using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cTargetPreferencesForm : Form
{
	private cDataFiles m_DataFiles;

	private cTarget m_Target;

	private cTargetCalculatorForm m_TargetForm;

	private IContainer components;

	private Label label1;

	private Button AimPointColorButton;

	private Button OffsetColorButton;

	private Label label2;

	private Button ShotColorButton;

	private Label label3;

	private Button CloseButton;

	private Button CalibrationForecolorButton;

	private Label label4;

	private Button CalibrationBackcolorButton;

	private Label label5;

	private Button ReticleColorButton;

	private Label label6;

	private CheckBox TargetOnlyCheckBox;

	private GroupBox ColorsGroupBox;

	private Button ResetButton;

	private Button GroupBoxColorButton;

	private Label label8;

	private Button ExtremesColorButton;

	private Label label7;

	private Button ShotForecolorButton;

	private Label label9;

	public cTargetPreferencesForm(cDataFiles DataFiles, cTarget Target, cTargetCalculatorForm TargetForm)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_Target = Target;
		m_TargetForm = TargetForm;
		AimPointColorButton.Click += OnColorButtonClicked;
		OffsetColorButton.Click += OnColorButtonClicked;
		ShotColorButton.Click += OnColorButtonClicked;
		ShotForecolorButton.Click += OnColorButtonClicked;
		ReticleColorButton.Click += OnColorButtonClicked;
		CalibrationForecolorButton.Click += OnColorButtonClicked;
		CalibrationBackcolorButton.Click += OnColorButtonClicked;
		ExtremesColorButton.Click += OnColorButtonClicked;
		GroupBoxColorButton.Click += OnColorButtonClicked;
		ResetButton.Click += OnResetDefaultsClicked;
		SetClientSizeCore(ColorsGroupBox.Location.X + ColorsGroupBox.Width + 10, CloseButton.Location.Y + CloseButton.Height + 20);
		AimPointColorButton.BackColor = m_Target.AimPointColor;
		OffsetColorButton.BackColor = m_Target.OffsetColor;
		ShotColorButton.BackColor = m_Target.ShotColor;
		ShotColorButton.ForeColor = m_Target.ShotForecolor;
		ShotForecolorButton.BackColor = m_Target.ShotForecolor;
		ReticleColorButton.BackColor = m_Target.ReticleColor;
		CalibrationForecolorButton.BackColor = m_Target.ScaleForecolor;
		CalibrationBackcolorButton.BackColor = m_Target.ScaleBackcolor;
		ExtremesColorButton.BackColor = m_Target.ExtremesColor;
		GroupBoxColorButton.BackColor = m_Target.GroupBoxColor;
		CalibrationBackcolorButton.ForeColor = m_Target.ScaleForecolor;
	}

	private void OnColorButtonClicked(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		ColorDialog colorDialog = new ColorDialog();
		colorDialog.SolidColorOnly = true;
		colorDialog.Color = button.BackColor;
		colorDialog.AnyColor = true;
		if (colorDialog.ShowDialog() != DialogResult.OK || !(button.BackColor != colorDialog.Color))
		{
			return;
		}
		if (button.Name == "AimPointColorButton")
		{
			m_Target.AimPointColor = colorDialog.Color;
			if (!TargetOnlyCheckBox.Checked)
			{
				m_DataFiles.Preferences.TargetAimPointColor = colorDialog.Color;
			}
			button.BackColor = colorDialog.Color;
		}
		if (button.Name == "OffsetColorButton")
		{
			m_Target.OffsetColor = colorDialog.Color;
			if (!TargetOnlyCheckBox.Checked)
			{
				m_DataFiles.Preferences.TargetOffsetColor = colorDialog.Color;
			}
			button.BackColor = colorDialog.Color;
		}
		if (button.Name == "ExtremesColorButton")
		{
			m_Target.ExtremesColor = colorDialog.Color;
			if (!TargetOnlyCheckBox.Checked)
			{
				m_DataFiles.Preferences.TargetExtremesColor = colorDialog.Color;
			}
			button.BackColor = colorDialog.Color;
		}
		if (button.Name == "GroupBoxColorButton")
		{
			m_Target.GroupBoxColor = colorDialog.Color;
			if (!TargetOnlyCheckBox.Checked)
			{
				m_DataFiles.Preferences.TargetGroupBoxColor = colorDialog.Color;
			}
			button.BackColor = colorDialog.Color;
		}
		if (button.Name == "ReticleColorButton")
		{
			m_Target.ReticleColor = colorDialog.Color;
			if (!TargetOnlyCheckBox.Checked)
			{
				m_DataFiles.Preferences.TargetReticleColor = colorDialog.Color;
			}
			button.BackColor = colorDialog.Color;
		}
		if (button.Name == "ShotColorButton")
		{
			m_Target.ShotColor = colorDialog.Color;
			if (!TargetOnlyCheckBox.Checked)
			{
				m_DataFiles.Preferences.TargetShotColor = colorDialog.Color;
			}
			button.BackColor = colorDialog.Color;
		}
		if (button.Name == "ShotForecolorButton")
		{
			m_Target.ShotForecolor = colorDialog.Color;
			if (!TargetOnlyCheckBox.Checked)
			{
				m_DataFiles.Preferences.TargetShotForecolor = colorDialog.Color;
			}
			button.BackColor = colorDialog.Color;
			ShotColorButton.ForeColor = colorDialog.Color;
		}
		if (button.Name == "CalibrationBackcolorButton")
		{
			m_Target.ScaleBackcolor = colorDialog.Color;
			if (!TargetOnlyCheckBox.Checked)
			{
				m_DataFiles.Preferences.TargetScaleBackcolor = colorDialog.Color;
			}
			button.BackColor = colorDialog.Color;
		}
		if (button.Name == "CalibrationForecolorButton")
		{
			m_Target.ScaleForecolor = colorDialog.Color;
			if (!TargetOnlyCheckBox.Checked)
			{
				m_DataFiles.Preferences.TargetScaleForecolor = colorDialog.Color;
			}
			button.BackColor = colorDialog.Color;
			CalibrationBackcolorButton.ForeColor = colorDialog.Color;
		}
		m_TargetForm.ResetBitmaps();
	}

	private void OnResetDefaultsClicked(object sender, EventArgs e)
	{
		m_Target.SetDefaultColors();
		if (!TargetOnlyCheckBox.Checked)
		{
			m_DataFiles.Preferences.TargetAimPointColor = cTarget.DefaultAimPointColor;
			m_DataFiles.Preferences.TargetOffsetColor = cTarget.DefaultOffsetColor;
			m_DataFiles.Preferences.TargetShotColor = cTarget.DefaultShotColor;
			m_DataFiles.Preferences.TargetShotForecolor = cTarget.DefaultShotForecolor;
			m_DataFiles.Preferences.TargetReticleColor = cTarget.DefaultReticleColor;
			m_DataFiles.Preferences.TargetScaleBackcolor = cTarget.DefaultScaleBackcolor;
			m_DataFiles.Preferences.TargetScaleForecolor = cTarget.DefaultScaleForecolor;
			m_DataFiles.Preferences.TargetExtremesColor = cTarget.DefaultExtremesColor;
			m_DataFiles.Preferences.TargetGroupBoxColor = cTarget.DefaultGroupBoxColor;
		}
		AimPointColorButton.BackColor = cTarget.DefaultAimPointColor;
		OffsetColorButton.BackColor = cTarget.DefaultOffsetColor;
		ShotColorButton.BackColor = cTarget.DefaultShotColor;
		ShotColorButton.ForeColor = cTarget.DefaultShotForecolor;
		ShotForecolorButton.BackColor = cTarget.DefaultShotForecolor;
		ReticleColorButton.BackColor = cTarget.DefaultReticleColor;
		CalibrationForecolorButton.BackColor = cTarget.DefaultScaleForecolor;
		CalibrationBackcolorButton.BackColor = cTarget.DefaultScaleBackcolor;
		CalibrationBackcolorButton.ForeColor = cTarget.DefaultScaleForecolor;
		ExtremesColorButton.ForeColor = cTarget.DefaultExtremesColor;
		GroupBoxColorButton.BackColor = cTarget.DefaultGroupBoxColor;
		m_TargetForm.ResetBitmaps();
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
		this.label1 = new System.Windows.Forms.Label();
		this.AimPointColorButton = new System.Windows.Forms.Button();
		this.OffsetColorButton = new System.Windows.Forms.Button();
		this.label2 = new System.Windows.Forms.Label();
		this.ShotColorButton = new System.Windows.Forms.Button();
		this.label3 = new System.Windows.Forms.Label();
		this.CloseButton = new System.Windows.Forms.Button();
		this.CalibrationForecolorButton = new System.Windows.Forms.Button();
		this.label4 = new System.Windows.Forms.Label();
		this.CalibrationBackcolorButton = new System.Windows.Forms.Button();
		this.label5 = new System.Windows.Forms.Label();
		this.ReticleColorButton = new System.Windows.Forms.Button();
		this.label6 = new System.Windows.Forms.Label();
		this.TargetOnlyCheckBox = new System.Windows.Forms.CheckBox();
		this.ColorsGroupBox = new System.Windows.Forms.GroupBox();
		this.GroupBoxColorButton = new System.Windows.Forms.Button();
		this.label8 = new System.Windows.Forms.Label();
		this.ExtremesColorButton = new System.Windows.Forms.Button();
		this.label7 = new System.Windows.Forms.Label();
		this.ResetButton = new System.Windows.Forms.Button();
		this.ShotForecolorButton = new System.Windows.Forms.Button();
		this.label9 = new System.Windows.Forms.Label();
		this.ColorsGroupBox.SuspendLayout();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(34, 39);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(81, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "Aim Point Color:";
		this.AimPointColorButton.BackColor = System.Drawing.Color.Red;
		this.AimPointColorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AimPointColorButton.Location = new System.Drawing.Point(121, 34);
		this.AimPointColorButton.Name = "AimPointColorButton";
		this.AimPointColorButton.Size = new System.Drawing.Size(75, 23);
		this.AimPointColorButton.TabIndex = 1;
		this.AimPointColorButton.UseVisualStyleBackColor = false;
		this.OffsetColorButton.BackColor = System.Drawing.Color.Red;
		this.OffsetColorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.OffsetColorButton.Location = new System.Drawing.Point(338, 34);
		this.OffsetColorButton.Name = "OffsetColorButton";
		this.OffsetColorButton.Size = new System.Drawing.Size(75, 23);
		this.OffsetColorButton.TabIndex = 3;
		this.OffsetColorButton.UseVisualStyleBackColor = false;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(267, 39);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(65, 13);
		this.label2.TabIndex = 2;
		this.label2.Text = "Offset Color:";
		this.ShotColorButton.BackColor = System.Drawing.Color.Red;
		this.ShotColorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotColorButton.Location = new System.Drawing.Point(338, 92);
		this.ShotColorButton.Name = "ShotColorButton";
		this.ShotColorButton.Size = new System.Drawing.Size(75, 23);
		this.ShotColorButton.TabIndex = 5;
		this.ShotColorButton.Text = "1  2  3  4";
		this.ShotColorButton.UseVisualStyleBackColor = false;
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(273, 97);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(59, 13);
		this.label3.TabIndex = 4;
		this.label3.Text = "Shot Color:";
		this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.CloseButton.Location = new System.Drawing.Point(187, 250);
		this.CloseButton.Name = "CloseButton";
		this.CloseButton.Size = new System.Drawing.Size(75, 23);
		this.CloseButton.TabIndex = 7;
		this.CloseButton.Text = "Close";
		this.CloseButton.UseVisualStyleBackColor = true;
		this.CalibrationForecolorButton.BackColor = System.Drawing.Color.Yellow;
		this.CalibrationForecolorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CalibrationForecolorButton.Location = new System.Drawing.Point(121, 63);
		this.CalibrationForecolorButton.Name = "CalibrationForecolorButton";
		this.CalibrationForecolorButton.Size = new System.Drawing.Size(75, 23);
		this.CalibrationForecolorButton.TabIndex = 9;
		this.CalibrationForecolorButton.UseVisualStyleBackColor = false;
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label4.Location = new System.Drawing.Point(12, 68);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(103, 13);
		this.label4.TabIndex = 8;
		this.label4.Text = "Scale Bar Forecolor:";
		this.CalibrationBackcolorButton.BackColor = System.Drawing.Color.Red;
		this.CalibrationBackcolorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CalibrationBackcolorButton.Location = new System.Drawing.Point(338, 63);
		this.CalibrationBackcolorButton.Name = "CalibrationBackcolorButton";
		this.CalibrationBackcolorButton.Size = new System.Drawing.Size(75, 23);
		this.CalibrationBackcolorButton.TabIndex = 11;
		this.CalibrationBackcolorButton.Text = "1   2   3   4";
		this.CalibrationBackcolorButton.UseVisualStyleBackColor = false;
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label5.Location = new System.Drawing.Point(225, 68);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(107, 13);
		this.label5.TabIndex = 10;
		this.label5.Text = "Scale Bar Backcolor:";
		this.ReticleColorButton.BackColor = System.Drawing.Color.Red;
		this.ReticleColorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ReticleColorButton.Location = new System.Drawing.Point(121, 150);
		this.ReticleColorButton.Name = "ReticleColorButton";
		this.ReticleColorButton.Size = new System.Drawing.Size(75, 23);
		this.ReticleColorButton.TabIndex = 13;
		this.ReticleColorButton.UseVisualStyleBackColor = false;
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label6.Location = new System.Drawing.Point(45, 155);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(70, 13);
		this.label6.TabIndex = 12;
		this.label6.Text = "Reticle Color:";
		this.TargetOnlyCheckBox.AutoSize = true;
		this.TargetOnlyCheckBox.Location = new System.Drawing.Point(66, 217);
		this.TargetOnlyCheckBox.Name = "TargetOnlyCheckBox";
		this.TargetOnlyCheckBox.Size = new System.Drawing.Size(144, 17);
		this.TargetOnlyCheckBox.TabIndex = 14;
		this.TargetOnlyCheckBox.Text = "Change This Target Only";
		this.TargetOnlyCheckBox.UseVisualStyleBackColor = true;
		this.ColorsGroupBox.Controls.Add(this.ShotForecolorButton);
		this.ColorsGroupBox.Controls.Add(this.label9);
		this.ColorsGroupBox.Controls.Add(this.GroupBoxColorButton);
		this.ColorsGroupBox.Controls.Add(this.label8);
		this.ColorsGroupBox.Controls.Add(this.ExtremesColorButton);
		this.ColorsGroupBox.Controls.Add(this.label7);
		this.ColorsGroupBox.Controls.Add(this.ReticleColorButton);
		this.ColorsGroupBox.Controls.Add(this.label6);
		this.ColorsGroupBox.Controls.Add(this.CalibrationBackcolorButton);
		this.ColorsGroupBox.Controls.Add(this.label5);
		this.ColorsGroupBox.Controls.Add(this.CalibrationForecolorButton);
		this.ColorsGroupBox.Controls.Add(this.label4);
		this.ColorsGroupBox.Controls.Add(this.ShotColorButton);
		this.ColorsGroupBox.Controls.Add(this.label3);
		this.ColorsGroupBox.Controls.Add(this.OffsetColorButton);
		this.ColorsGroupBox.Controls.Add(this.label2);
		this.ColorsGroupBox.Controls.Add(this.AimPointColorButton);
		this.ColorsGroupBox.Controls.Add(this.label1);
		this.ColorsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ColorsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.ColorsGroupBox.Location = new System.Drawing.Point(12, 12);
		this.ColorsGroupBox.Name = "ColorsGroupBox";
		this.ColorsGroupBox.Size = new System.Drawing.Size(430, 195);
		this.ColorsGroupBox.TabIndex = 15;
		this.ColorsGroupBox.TabStop = false;
		this.ColorsGroupBox.Text = "Colors";
		this.GroupBoxColorButton.BackColor = System.Drawing.Color.Red;
		this.GroupBoxColorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GroupBoxColorButton.Location = new System.Drawing.Point(338, 121);
		this.GroupBoxColorButton.Name = "GroupBoxColorButton";
		this.GroupBoxColorButton.Size = new System.Drawing.Size(75, 23);
		this.GroupBoxColorButton.TabIndex = 17;
		this.GroupBoxColorButton.UseVisualStyleBackColor = false;
		this.label8.AutoSize = true;
		this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label8.Location = new System.Drawing.Point(245, 126);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(87, 13);
		this.label8.TabIndex = 16;
		this.label8.Text = "Group Box Color:";
		this.ExtremesColorButton.BackColor = System.Drawing.Color.Red;
		this.ExtremesColorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ExtremesColorButton.Location = new System.Drawing.Point(121, 121);
		this.ExtremesColorButton.Name = "ExtremesColorButton";
		this.ExtremesColorButton.Size = new System.Drawing.Size(75, 23);
		this.ExtremesColorButton.TabIndex = 15;
		this.ExtremesColorButton.UseVisualStyleBackColor = false;
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label7.Location = new System.Drawing.Point(3, 126);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(112, 13);
		this.label7.TabIndex = 14;
		this.label7.Text = "Group Extremes Color:";
		this.ResetButton.Location = new System.Drawing.Point(276, 213);
		this.ResetButton.Name = "ResetButton";
		this.ResetButton.Size = new System.Drawing.Size(106, 23);
		this.ResetButton.TabIndex = 16;
		this.ResetButton.Text = "Restore Defaults";
		this.ResetButton.UseVisualStyleBackColor = true;
		this.ShotForecolorButton.BackColor = System.Drawing.Color.Red;
		this.ShotForecolorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotForecolorButton.Location = new System.Drawing.Point(121, 92);
		this.ShotForecolorButton.Name = "ShotForecolorButton";
		this.ShotForecolorButton.Size = new System.Drawing.Size(75, 23);
		this.ShotForecolorButton.TabIndex = 19;
		this.ShotForecolorButton.UseVisualStyleBackColor = false;
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label9.Location = new System.Drawing.Point(36, 97);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(79, 13);
		this.label9.TabIndex = 18;
		this.label9.Text = "Shot Forecolor:";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.CloseButton;
		base.ClientSize = new System.Drawing.Size(449, 284);
		base.ControlBox = false;
		base.Controls.Add(this.ResetButton);
		base.Controls.Add(this.ColorsGroupBox);
		base.Controls.Add(this.TargetOnlyCheckBox);
		base.Controls.Add(this.CloseButton);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Name = "cTargetPreferencesForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Target Calculator Preferences";
		this.ColorsGroupBox.ResumeLayout(false);
		this.ColorsGroupBox.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
