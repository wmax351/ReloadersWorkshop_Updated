using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cTestShotForm : Form
{
	private const string cm_strMuzzleVelocityToolTip = "Muzzle Velocity attained by the given load.  If unknown, leave at zero (0).";

	private const string cm_strPressureToolTip = "Pressure attained by the given load.  If unknown, leave at zero (0)";

	private const string cm_strMisfireToolTip = "Check (mouse or ALT-M) if this shot was a misfire.";

	private const string cm_strSquibToolTip = "Check (mouse or ALT-S) if this shot was a squib load";

	private const string cm_strPreviousShotToolTip = "Click (or use ALT-P) to select the previous shot data.";

	private const string cm_strNextShotToolTip = "Click (or use Alt-N) to select the next shot data.";

	private const string cm_strTestShotOKButtonToolTip = "Click (or press ENTER) to update the test shot with the above data.";

	private const string cm_strTestShotCancelButtonToolTip = "Click (or press ESC) to cancel changes and return to the main window.";

	private int m_nShotNum;

	private int m_nNumShots;

	private int m_nNumRounds;

	private cTestShotList m_TestShotList;

	private cDataFiles m_DataFiles;

	private bool m_fViewOnly;

	private bool m_fInitialized;

	private ToolTip m_MuzzleVelocityToolTip = new ToolTip();

	private ToolTip m_PressureToolTip = new ToolTip();

	private ToolTip m_MisfireToolTip = new ToolTip();

	private ToolTip m_SquibToolTip = new ToolTip();

	private ToolTip m_PreviousShotButtonToolTip = new ToolTip();

	private ToolTip m_NextShotButtonToolTip = new ToolTip();

	private ToolTip m_TestShotOKButtonToolTip = new ToolTip();

	private ToolTip m_TestShotCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private Button TestShotOKButton;

	private Button TestShotCancelButton;

	private Button PreviousShotButton;

	private Button NextShotButton;

	private Label ShotNumLabel;

	private RadioButton MisfireRadioButton;

	private RadioButton SquibRadioButton;

	private Label StdDevLabel;

	private Label MaxLabel;

	private Label MinLabel;

	private Label DeviationLabel;

	private Label AvgLabel;

	private GroupBox ShotDataGroupBox;

	private cIntegerValueTextBox PressureTextBox;

	private cIntegerValueTextBox MuzzleVelocityTextBox;

	private Label VelocityMeasurementLabel;

	public cTestShotList TestShotList => m_TestShotList;

	public cTestShotForm(cDataFiles DataFiles, int nNumshots, cTestShotList TestShotList, int nNumRounds, bool fViewOnly = false)
	{
		InitializeComponent();
		m_TestShotList = TestShotList;
		m_nNumShots = nNumshots;
		m_nNumRounds = nNumRounds;
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		string text = "";
		if (TestShotList == null)
		{
			m_TestShotList = new cTestShotList();
			TestShotOKButton.Text = "Add";
		}
		else
		{
			m_TestShotList = new cTestShotList(TestShotList);
			TestShotOKButton.Text = "Update";
		}
		SetClientSizeCore(ShotDataGroupBox.Location.X + ShotDataGroupBox.Width + 10, TestShotCancelButton.Location.Y + TestShotCancelButton.Height + 20);
		PreviousShotButton.Click += OnPreviousShotClicked;
		NextShotButton.Click += OnNextShotClicked;
		if (!m_fViewOnly)
		{
			MuzzleVelocityTextBox.TextChanged += OnMuzzleVelocityChanged;
			PressureTextBox.TextChanged += OnPressureChanged;
			MisfireRadioButton.Click += OnMisfireClicked;
			SquibRadioButton.Click += OnSquibClicked;
		}
		else
		{
			MuzzleVelocityTextBox.ReadOnly = true;
			PressureTextBox.ReadOnly = true;
		}
		if (m_fViewOnly)
		{
			TestShotOKButton.Visible = false;
			TestShotCancelButton.Text = "Close";
			int num = Size.Width / 2 - TestShotCancelButton.Width / 2;
			TestShotCancelButton.Location = new Point(num, TestShotCancelButton.Location.Y);
			text = "View";
		}
		else
		{
			text = "Edit";
		}
		text += " Test Shots";
		cDataFiles.SetMetricLabel(VelocityMeasurementLabel, cDataFiles.eDataType.Velocity);
		PopulateShotData();
		SetStaticToolTips();
		PopulateStatistics();
		UpdateButtons();
		MuzzleVelocityTextBox.Focus();
		m_fInitialized = true;
	}

	public void Initialize()
	{
		MuzzleVelocityTextBox.Focus();
		MuzzleVelocityTextBox.Select(0, 5);
	}

	private void OnMisfireClicked(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			MisfireRadioButton.Checked = !MisfireRadioButton.Checked;
			if (MisfireRadioButton.Checked)
			{
				SquibRadioButton.Checked = false;
				m_TestShotList[m_nShotNum].MuzzleVelocity = 0;
				m_TestShotList[m_nShotNum].Pressure = 0;
			}
			else
			{
				MuzzleVelocityTextBox.Focus();
			}
			m_TestShotList[m_nShotNum].Misfire = MisfireRadioButton.Checked;
			m_TestShotList[m_nShotNum].Squib = SquibRadioButton.Checked;
			PopulateShotData();
			PopulateStatistics();
			UpdateButtons();
		}
	}

	private void OnMuzzleVelocityChanged(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			m_TestShotList[m_nShotNum].MuzzleVelocity = (int)cDataFiles.MetricToStandard(MuzzleVelocityTextBox.Value, cDataFiles.eDataType.Velocity);
			PopulateStatistics();
			UpdateButtons();
		}
	}

	private void OnNextShotClicked(object sender, EventArgs args)
	{
		m_nShotNum++;
		if (m_nShotNum >= m_nNumShots)
		{
			m_nShotNum = 0;
		}
		PopulateShotData();
		UpdateButtons();
		MuzzleVelocityTextBox.Focus();
	}

	private void OnPreviousShotClicked(object sender, EventArgs args)
	{
		m_nShotNum--;
		if (m_nShotNum < 0)
		{
			m_nShotNum = m_nNumShots - 1;
		}
		PopulateShotData();
		UpdateButtons();
		MuzzleVelocityTextBox.Focus();
	}

	private void OnPressureChanged(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			m_TestShotList[m_nShotNum].Pressure = PressureTextBox.Value;
			UpdateButtons();
		}
	}

	private void OnSquibClicked(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			SquibRadioButton.Checked = !SquibRadioButton.Checked;
			if (SquibRadioButton.Checked)
			{
				MisfireRadioButton.Checked = false;
				m_TestShotList[m_nShotNum].MuzzleVelocity = 0;
				m_TestShotList[m_nShotNum].Pressure = 0;
			}
			else
			{
				MuzzleVelocityTextBox.Focus();
			}
			m_TestShotList[m_nShotNum].Misfire = MisfireRadioButton.Checked;
			m_TestShotList[m_nShotNum].Squib = SquibRadioButton.Checked;
			PopulateShotData();
			PopulateStatistics();
			UpdateButtons();
		}
	}

	public void PopulateShotData()
	{
		ShotNumLabel.Text = $"Shot {m_nShotNum + 1:N0} of {m_nNumShots:N0}";
		MisfireRadioButton.Checked = m_TestShotList[m_nShotNum].Misfire;
		SquibRadioButton.Checked = m_TestShotList[m_nShotNum].Squib;
		if (m_TestShotList[m_nShotNum].Misfire || m_TestShotList[m_nShotNum].Squib)
		{
			MuzzleVelocityTextBox.Enabled = false;
			PressureTextBox.Enabled = false;
			m_TestShotList[m_nShotNum].MuzzleVelocity = 0;
			m_TestShotList[m_nShotNum].Pressure = 0;
		}
		else
		{
			MuzzleVelocityTextBox.Enabled = true;
			PressureTextBox.Enabled = true;
		}
		MuzzleVelocityTextBox.Value = (int)Math.Round(cDataFiles.StandardToMetric(m_TestShotList[m_nShotNum].MuzzleVelocity, cDataFiles.eDataType.Velocity), 0);
		PressureTextBox.Value = m_TestShotList[m_nShotNum].Pressure;
		MuzzleVelocityTextBox.Focus();
	}

	private void PopulateStatistics()
	{
		cTestStatistics cTestStatistics2 = new cTestStatistics(m_TestShotList);
		AvgLabel.Text = $"{cDataFiles.StandardToMetric(cTestStatistics2.AverageVelocity, cDataFiles.eDataType.Velocity):F1} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)}";
		MinLabel.Text = $"{cDataFiles.StandardToMetric(cTestStatistics2.MinVelocity, cDataFiles.eDataType.Velocity):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)}";
		MaxLabel.Text = $"{cDataFiles.StandardToMetric(cTestStatistics2.MaxVelocity, cDataFiles.eDataType.Velocity):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)}";
		DeviationLabel.Text = $"{cDataFiles.StandardToMetric(cTestStatistics2.MaxVelocity - cTestStatistics2.MinVelocity, cDataFiles.eDataType.Velocity):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)}";
		StdDevLabel.Text = $"{cDataFiles.StandardToMetric(cTestStatistics2.StdDev, cDataFiles.eDataType.Velocity):F2} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)}";
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_MuzzleVelocityToolTip.ShowAlways = true;
			m_MuzzleVelocityToolTip.RemoveAll();
			m_MuzzleVelocityToolTip.SetToolTip(MuzzleVelocityTextBox, "Muzzle Velocity attained by the given load.  If unknown, leave at zero (0).");
			m_PressureToolTip.ShowAlways = true;
			m_PressureToolTip.RemoveAll();
			m_PressureToolTip.SetToolTip(PressureTextBox, "Pressure attained by the given load.  If unknown, leave at zero (0)");
			m_MisfireToolTip.ShowAlways = true;
			m_MisfireToolTip.RemoveAll();
			m_MisfireToolTip.SetToolTip(MisfireRadioButton, "Check (mouse or ALT-M) if this shot was a misfire.");
			m_SquibToolTip.ShowAlways = true;
			m_SquibToolTip.RemoveAll();
			m_SquibToolTip.SetToolTip(SquibRadioButton, "Check (mouse or ALT-S) if this shot was a squib load");
			m_PreviousShotButtonToolTip.ShowAlways = true;
			m_PreviousShotButtonToolTip.RemoveAll();
			m_PreviousShotButtonToolTip.SetToolTip(PreviousShotButton, "Click (or use ALT-P) to select the previous shot data.");
			m_NextShotButtonToolTip.ShowAlways = true;
			m_NextShotButtonToolTip.RemoveAll();
			m_NextShotButtonToolTip.SetToolTip(NextShotButton, "Click (or use Alt-N) to select the next shot data.");
			m_TestShotOKButtonToolTip.ShowAlways = true;
			m_TestShotOKButtonToolTip.RemoveAll();
			m_TestShotOKButtonToolTip.SetToolTip(TestShotOKButton, "Click (or press ENTER) to update the test shot with the above data.");
			m_TestShotCancelButtonToolTip.ShowAlways = true;
			m_TestShotCancelButtonToolTip.RemoveAll();
			m_TestShotCancelButtonToolTip.SetToolTip(TestShotCancelButton, "Click (or press ESC) to cancel changes and return to the main window.");
		}
	}

	private void UpdateButtons()
	{
		bool enabled = true;
		if (!MuzzleVelocityTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!PressureTextBox.ValueOK)
		{
			enabled = false;
		}
		TestShotOKButton.Enabled = enabled;
		PreviousShotButton.Enabled = enabled;
		NextShotButton.Enabled = enabled;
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
		this.VelocityMeasurementLabel = new System.Windows.Forms.Label();
		this.StdDevLabel = new System.Windows.Forms.Label();
		this.MaxLabel = new System.Windows.Forms.Label();
		this.MinLabel = new System.Windows.Forms.Label();
		this.DeviationLabel = new System.Windows.Forms.Label();
		this.AvgLabel = new System.Windows.Forms.Label();
		this.ShotDataGroupBox = new System.Windows.Forms.GroupBox();
		this.PressureTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.MuzzleVelocityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.ShotNumLabel = new System.Windows.Forms.Label();
		this.SquibRadioButton = new System.Windows.Forms.RadioButton();
		this.PreviousShotButton = new System.Windows.Forms.Button();
		this.MisfireRadioButton = new System.Windows.Forms.RadioButton();
		this.NextShotButton = new System.Windows.Forms.Button();
		this.TestShotOKButton = new System.Windows.Forms.Button();
		this.TestShotCancelButton = new System.Windows.Forms.Button();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.GroupBox groupBox = new System.Windows.Forms.GroupBox();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label7 = new System.Windows.Forms.Label();
		groupBox.SuspendLayout();
		this.ShotDataGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(18, 49);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label1";
		label.Size = new System.Drawing.Size(83, 13);
		label.TabIndex = 5;
		label.Text = "Muzzle Velocity:";
		label.UseMnemonic = false;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(48, 73);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(51, 13);
		label2.TabIndex = 7;
		label2.Text = "Pressure:";
		this.VelocityMeasurementLabel.AutoSize = true;
		this.VelocityMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.VelocityMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.VelocityMeasurementLabel.Location = new System.Drawing.Point(153, 49);
		this.VelocityMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.VelocityMeasurementLabel.Name = "VelocityMeasurementLabel";
		this.VelocityMeasurementLabel.Size = new System.Drawing.Size(21, 13);
		this.VelocityMeasurementLabel.TabIndex = 8;
		this.VelocityMeasurementLabel.Text = "fps";
		groupBox.Controls.Add(this.StdDevLabel);
		groupBox.Controls.Add(label3);
		groupBox.Controls.Add(this.MaxLabel);
		groupBox.Controls.Add(label4);
		groupBox.Controls.Add(this.MinLabel);
		groupBox.Controls.Add(label5);
		groupBox.Controls.Add(this.DeviationLabel);
		groupBox.Controls.Add(label6);
		groupBox.Controls.Add(this.AvgLabel);
		groupBox.Controls.Add(label7);
		groupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		groupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		groupBox.Location = new System.Drawing.Point(10, 209);
		groupBox.Margin = new System.Windows.Forms.Padding(2);
		groupBox.Name = "groupBox2";
		groupBox.Padding = new System.Windows.Forms.Padding(2);
		groupBox.Size = new System.Drawing.Size(239, 101);
		groupBox.TabIndex = 0;
		groupBox.TabStop = false;
		groupBox.Text = "Statistics";
		this.StdDevLabel.AutoSize = true;
		this.StdDevLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.StdDevLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StdDevLabel.Location = new System.Drawing.Point(158, 73);
		this.StdDevLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.StdDevLabel.Name = "StdDevLabel";
		this.StdDevLabel.Size = new System.Drawing.Size(61, 13);
		this.StdDevLabel.TabIndex = 18;
		this.StdDevLabel.Text = "Std. Dev.";
		this.StdDevLabel.UseMnemonic = false;
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(104, 73);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label9";
		label3.Size = new System.Drawing.Size(52, 13);
		label3.TabIndex = 17;
		label3.Text = "Std. Dev:";
		label3.UseMnemonic = false;
		this.MaxLabel.AutoSize = true;
		this.MaxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxLabel.Location = new System.Drawing.Point(42, 73);
		this.MaxLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxLabel.Name = "MaxLabel";
		this.MaxLabel.Size = new System.Drawing.Size(30, 13);
		this.MaxLabel.TabIndex = 16;
		this.MaxLabel.Text = "Max";
		this.MaxLabel.UseMnemonic = false;
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(10, 73);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "MaxHeaderLabel";
		label4.Size = new System.Drawing.Size(30, 13);
		label4.TabIndex = 15;
		label4.Text = "Max:";
		label4.UseMnemonic = false;
		this.MinLabel.AutoSize = true;
		this.MinLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.MinLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MinLabel.Location = new System.Drawing.Point(42, 49);
		this.MinLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MinLabel.Name = "MinLabel";
		this.MinLabel.Size = new System.Drawing.Size(27, 13);
		this.MinLabel.TabIndex = 14;
		this.MinLabel.Text = "Min";
		this.MinLabel.UseMnemonic = false;
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(12, 49);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "MinHeaderLabel";
		label5.Size = new System.Drawing.Size(27, 13);
		label5.TabIndex = 13;
		label5.Text = "Min:";
		label5.UseMnemonic = false;
		this.DeviationLabel.AutoSize = true;
		this.DeviationLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DeviationLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DeviationLabel.Location = new System.Drawing.Point(158, 49);
		this.DeviationLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.DeviationLabel.Name = "DeviationLabel";
		this.DeviationLabel.Size = new System.Drawing.Size(61, 13);
		this.DeviationLabel.TabIndex = 12;
		this.DeviationLabel.Text = "Deviation";
		this.DeviationLabel.UseMnemonic = false;
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(100, 49);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(55, 13);
		label6.TabIndex = 11;
		label6.Text = "Deviation:";
		label6.UseMnemonic = false;
		this.AvgLabel.AutoSize = true;
		this.AvgLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AvgLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AvgLabel.Location = new System.Drawing.Point(42, 24);
		this.AvgLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.AvgLabel.Name = "AvgLabel";
		this.AvgLabel.Size = new System.Drawing.Size(32, 13);
		this.AvgLabel.TabIndex = 10;
		this.AvgLabel.Text = "AVG";
		this.AvgLabel.UseMnemonic = false;
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(10, 24);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label4";
		label7.Size = new System.Drawing.Size(29, 13);
		label7.TabIndex = 9;
		label7.Text = "Avg:";
		label7.UseMnemonic = false;
		this.ShotDataGroupBox.Controls.Add(this.PressureTextBox);
		this.ShotDataGroupBox.Controls.Add(this.MuzzleVelocityTextBox);
		this.ShotDataGroupBox.Controls.Add(this.VelocityMeasurementLabel);
		this.ShotDataGroupBox.Controls.Add(label);
		this.ShotDataGroupBox.Controls.Add(this.ShotNumLabel);
		this.ShotDataGroupBox.Controls.Add(this.SquibRadioButton);
		this.ShotDataGroupBox.Controls.Add(this.PreviousShotButton);
		this.ShotDataGroupBox.Controls.Add(this.MisfireRadioButton);
		this.ShotDataGroupBox.Controls.Add(this.NextShotButton);
		this.ShotDataGroupBox.Controls.Add(label2);
		this.ShotDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.ShotDataGroupBox.Location = new System.Drawing.Point(10, 13);
		this.ShotDataGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.ShotDataGroupBox.Name = "ShotDataGroupBox";
		this.ShotDataGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.ShotDataGroupBox.Size = new System.Drawing.Size(239, 183);
		this.ShotDataGroupBox.TabIndex = 0;
		this.ShotDataGroupBox.TabStop = false;
		this.ShotDataGroupBox.Text = "Shot Detail";
		this.PressureTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.PressureTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PressureTextBox.Location = new System.Drawing.Point(106, 70);
		this.PressureTextBox.MaxLength = 6;
		this.PressureTextBox.MaxValue = 500000;
		this.PressureTextBox.MinValue = 0;
		this.PressureTextBox.Name = "PressureTextBox";
		this.PressureTextBox.Required = false;
		this.PressureTextBox.Size = new System.Drawing.Size(56, 20);
		this.PressureTextBox.TabIndex = 1;
		this.PressureTextBox.Text = "0";
		this.PressureTextBox.ToolTip = "";
		this.PressureTextBox.Value = 0;
		this.MuzzleVelocityTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.MuzzleVelocityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MuzzleVelocityTextBox.Location = new System.Drawing.Point(106, 46);
		this.MuzzleVelocityTextBox.MaxLength = 4;
		this.MuzzleVelocityTextBox.MaxValue = 5000;
		this.MuzzleVelocityTextBox.MinValue = 100;
		this.MuzzleVelocityTextBox.Name = "MuzzleVelocityTextBox";
		this.MuzzleVelocityTextBox.Required = true;
		this.MuzzleVelocityTextBox.Size = new System.Drawing.Size(42, 20);
		this.MuzzleVelocityTextBox.TabIndex = 0;
		this.MuzzleVelocityTextBox.Text = "100";
		this.MuzzleVelocityTextBox.ToolTip = "";
		this.MuzzleVelocityTextBox.Value = 100;
		this.ShotNumLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotNumLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShotNumLabel.Location = new System.Drawing.Point(14, 24);
		this.ShotNumLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ShotNumLabel.Name = "ShotNumLabel";
		this.ShotNumLabel.Size = new System.Drawing.Size(184, 19);
		this.ShotNumLabel.TabIndex = 4;
		this.ShotNumLabel.Text = "ShotNumLabel";
		this.ShotNumLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.SquibRadioButton.AutoCheck = false;
		this.SquibRadioButton.AutoSize = true;
		this.SquibRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.SquibRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SquibRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SquibRadioButton.Location = new System.Drawing.Point(61, 119);
		this.SquibRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.SquibRadioButton.Name = "SquibRadioButton";
		this.SquibRadioButton.Size = new System.Drawing.Size(55, 17);
		this.SquibRadioButton.TabIndex = 3;
		this.SquibRadioButton.Text = "&Squib:";
		this.SquibRadioButton.UseVisualStyleBackColor = true;
		this.PreviousShotButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PreviousShotButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PreviousShotButton.Location = new System.Drawing.Point(27, 154);
		this.PreviousShotButton.Margin = new System.Windows.Forms.Padding(2);
		this.PreviousShotButton.Name = "PreviousShotButton";
		this.PreviousShotButton.Size = new System.Drawing.Size(80, 19);
		this.PreviousShotButton.TabIndex = 4;
		this.PreviousShotButton.Text = "<<- &Previous";
		this.PreviousShotButton.UseVisualStyleBackColor = true;
		this.MisfireRadioButton.AutoCheck = false;
		this.MisfireRadioButton.AutoSize = true;
		this.MisfireRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.MisfireRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MisfireRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MisfireRadioButton.Location = new System.Drawing.Point(58, 98);
		this.MisfireRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.MisfireRadioButton.Name = "MisfireRadioButton";
		this.MisfireRadioButton.Size = new System.Drawing.Size(58, 17);
		this.MisfireRadioButton.TabIndex = 2;
		this.MisfireRadioButton.TabStop = true;
		this.MisfireRadioButton.Text = "&Misfire:";
		this.MisfireRadioButton.UseVisualStyleBackColor = true;
		this.NextShotButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NextShotButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NextShotButton.Location = new System.Drawing.Point(131, 154);
		this.NextShotButton.Margin = new System.Windows.Forms.Padding(2);
		this.NextShotButton.Name = "NextShotButton";
		this.NextShotButton.Size = new System.Drawing.Size(80, 19);
		this.NextShotButton.TabIndex = 5;
		this.NextShotButton.Text = "&Next ->>";
		this.NextShotButton.UseVisualStyleBackColor = true;
		this.TestShotOKButton.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
		this.TestShotOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.TestShotOKButton.Location = new System.Drawing.Point(65, 323);
		this.TestShotOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.TestShotOKButton.Name = "TestShotOKButton";
		this.TestShotOKButton.Size = new System.Drawing.Size(56, 19);
		this.TestShotOKButton.TabIndex = 1;
		this.TestShotOKButton.Text = "OK";
		this.TestShotOKButton.UseVisualStyleBackColor = true;
		this.TestShotCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.TestShotCancelButton.Location = new System.Drawing.Point(142, 323);
		this.TestShotCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.TestShotCancelButton.Name = "TestShotCancelButton";
		this.TestShotCancelButton.Size = new System.Drawing.Size(56, 19);
		this.TestShotCancelButton.TabIndex = 2;
		this.TestShotCancelButton.Text = "Cancel";
		this.TestShotCancelButton.UseVisualStyleBackColor = true;
		base.AcceptButton = this.TestShotOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.TestShotCancelButton;
		base.ClientSize = new System.Drawing.Size(239, 349);
		base.ControlBox = false;
		base.Controls.Add(groupBox);
		base.Controls.Add(this.ShotDataGroupBox);
		base.Controls.Add(this.TestShotCancelButton);
		base.Controls.Add(this.TestShotOKButton);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cTestShotForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Edit Test Shots";
		groupBox.ResumeLayout(false);
		groupBox.PerformLayout();
		this.ShotDataGroupBox.ResumeLayout(false);
		this.ShotDataGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
