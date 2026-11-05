using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cTargetCalibrationForm : Form
{
	private cDataFiles m_DataFiles;

	private cTarget m_Target;

	private IContainer components;

	private Button OKButton;

	private Button FormCancelButton;

	private Label label1;

	private cDoubleValueTextBox CalibrationLengthTextBox;

	private Label DPILabel;

	private Label LengthMeasurementLabel;

	public cTargetCalibrationForm(cDataFiles DataFiles, cTarget Target)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_Target = Target;
		CalibrationLengthTextBox.TextChanged += OnLengthChanged;
		cDataFiles.SetInputParameters(CalibrationLengthTextBox, cDataFiles.eDataType.GroupSize);
		CalibrationLengthTextBox.MinValue = m_Target.MinCalibrationLength;
		CalibrationLengthTextBox.Value = cDataFiles.StandardToMetric(m_Target.CalibrationLength, cDataFiles.eDataType.GroupSize);
		cDataFiles.SetMetricLabel(LengthMeasurementLabel, cDataFiles.eDataType.GroupSize);
		SetDPILabel();
		UpdateButtons();
	}

	protected void OnLengthChanged(object sender, EventArgs e)
	{
		m_Target.CalibrationLength = cDataFiles.MetricToStandard(CalibrationLengthTextBox.Value, cDataFiles.eDataType.GroupSize);
		SetDPILabel();
		UpdateButtons();
	}

	private void SetDPILabel()
	{
		string text = string.Format("{0:N0} pixels in Scale Line = {1:F3} {2} ({3:N0} DP{4})", m_Target.CalibrationPixels, cDataFiles.StandardToMetric(m_Target.CalibrationLength, cDataFiles.eDataType.GroupSize), m_DataFiles.MetricLongString(cDataFiles.eDataType.GroupSize), m_Target.CalibrationDPC, m_DataFiles.Preferences.MetricGroups ? "C" : "I");
		DPILabel.Text = text;
	}

	private void UpdateButtons()
	{
		bool enabled = true;
		if (m_Target.CalibrationLength < m_Target.MinCalibrationLength)
		{
			enabled = false;
		}
		OKButton.Enabled = enabled;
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
		this.OKButton = new System.Windows.Forms.Button();
		this.FormCancelButton = new System.Windows.Forms.Button();
		this.label1 = new System.Windows.Forms.Label();
		this.CalibrationLengthTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.DPILabel = new System.Windows.Forms.Label();
		this.LengthMeasurementLabel = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(129, 91);
		this.OKButton.Name = "OKButton";
		this.OKButton.Size = new System.Drawing.Size(75, 23);
		this.OKButton.TabIndex = 1;
		this.OKButton.Text = "OK";
		this.OKButton.UseVisualStyleBackColor = true;
		this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FormCancelButton.Location = new System.Drawing.Point(226, 91);
		this.FormCancelButton.Name = "FormCancelButton";
		this.FormCancelButton.Size = new System.Drawing.Size(75, 23);
		this.FormCancelButton.TabIndex = 2;
		this.FormCancelButton.Text = "Cancel";
		this.FormCancelButton.UseVisualStyleBackColor = true;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(125, 57);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(108, 13);
		this.label1.TabIndex = 2;
		this.label1.Text = "Length of Scale Line:";
		this.CalibrationLengthTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CalibrationLengthTextBox.Location = new System.Drawing.Point(239, 54);
		this.CalibrationLengthTextBox.MaxLength = 6;
		this.CalibrationLengthTextBox.MaxValue = 0.0;
		this.CalibrationLengthTextBox.MinValue = 0.0;
		this.CalibrationLengthTextBox.Name = "CalibrationLengthTextBox";
		this.CalibrationLengthTextBox.NumDecimals = 0;
		this.CalibrationLengthTextBox.Size = new System.Drawing.Size(46, 20);
		this.CalibrationLengthTextBox.TabIndex = 0;
		this.CalibrationLengthTextBox.Text = "3";
		this.CalibrationLengthTextBox.ToolTip = "";
		this.CalibrationLengthTextBox.Value = 3.0;
		this.CalibrationLengthTextBox.ZeroAllowed = true;
		this.DPILabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DPILabel.Location = new System.Drawing.Point(12, 18);
		this.DPILabel.Name = "DPILabel";
		this.DPILabel.Size = new System.Drawing.Size(406, 13);
		this.DPILabel.TabIndex = 4;
		this.DPILabel.Text = "999 Scale Pixels = 50 DPI";
		this.DPILabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.LengthMeasurementLabel.AutoSize = true;
		this.LengthMeasurementLabel.Location = new System.Drawing.Point(291, 57);
		this.LengthMeasurementLabel.Name = "LengthMeasurementLabel";
		this.LengthMeasurementLabel.Size = new System.Drawing.Size(15, 13);
		this.LengthMeasurementLabel.TabIndex = 5;
		this.LengthMeasurementLabel.Text = "in";
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.FormCancelButton;
		base.ClientSize = new System.Drawing.Size(430, 133);
		base.ControlBox = false;
		base.Controls.Add(this.LengthMeasurementLabel);
		base.Controls.Add(this.DPILabel);
		base.Controls.Add(this.CalibrationLengthTextBox);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.FormCancelButton);
		base.Controls.Add(this.OKButton);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Name = "cTargetCalibrationForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Scale Line Length";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
