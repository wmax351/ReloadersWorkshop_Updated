using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cChargeTestForm : Form
{
	private const string cm_strTestDateToolTip = "Date test was conducted.  If this is factory data, just use today's date.";

	private const string cm_strSourceToolTip = "Source for this charge test data.";

	private const string cm_strFirearmToolTip = "Firearm used for this charge test.  If source is factory load data, select 'Factory'.";

	private const string cm_strBarrelLengthToolTip = "Barrel length of test firearm.";

	private const string cm_strTwistToolTip = "Twist rate of test firearm's bore.";

	private const string cm_strMuzzleVelocityToolTip = "Muzzle Velocity produced by this charge (if unknown, leave at zero (0)).";

	private const string cm_strPressureToolTip = "Pressure produced by this charge (if unknown leave at zero (0)).";

	private const string cm_strBestGroupToolTip = "Best grouping, in inches, achieved with this charge.";

	private const string cm_strBestGroupRangeToolTip = "Range, in yards, at which the indicated best group was achieved.";

	private const string cm_strNotesToolTip = "Notes regarding this charge test.";

	private const string cm_strChargeTestOKButtonToolTip = "Click to add or update the charge test with the above data.";

	private const string cm_strChargeTestCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private cChargeTest m_ChargeTest;

	private cDataFiles m_DataFiles;

	private cLoad m_Load;

	private ToolTip m_TestDateToolTip = new ToolTip();

	private ToolTip m_SourceToolTip = new ToolTip();

	private ToolTip m_FirearmToolTip = new ToolTip();

	private ToolTip m_BarrelLengthToolTip = new ToolTip();

	private ToolTip m_TwistToolTip = new ToolTip();

	private ToolTip m_MuzzleVelocityToolTip = new ToolTip();

	private ToolTip m_PressureToolTip = new ToolTip();

	private ToolTip m_BestGroupToolTip = new ToolTip();

	private ToolTip m_BestGroupRangeToolTip = new ToolTip();

	private ToolTip m_NotesToolTip = new ToolTip();

	private ToolTip m_ChargeTestOKButtonToolTip = new ToolTip();

	private ToolTip m_ChargeTestCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private GroupBox TestGroupBox;

	private ComboBox FirearmCombo;

	private GroupBox groupBox2;

	private Button ChargeTestOKButton;

	private Button ChargeTestCancelButton;

	private TextBox NotesTextBox;

	private Label label9;

	private DateTimePicker TestDatePicker;

	private cDoubleValueTextBox TwistTextBox;

	private cDoubleValueTextBox BarrelLengthTextBox;

	private cIntegerValueTextBox BestGroupRangeTextBox;

	private cDoubleValueTextBox BestGroupTextBox;

	private cIntegerValueTextBox PressureTextBox;

	private cIntegerValueTextBox MuzzleVelocityTextBox;

	private ComboBox SourceComboBox;

	private Label BarrelLengthMeasurementLabel;

	private Label TwistMeasurementLabel;

	private Label GroupMeasurementLabel;

	private Label RangeMeasurementLabel;

	private Label label7;

	private Label MuzzleVelocityMeasurementLabel;

	public cChargeTest ChargeTest => m_ChargeTest;

	public cChargeTestForm(cChargeTest ChargeTest, cLoad Load, cDataFiles DataFiles)
	{
		InitializeComponent();
		m_Load = Load;
		m_DataFiles = DataFiles;
		if (ChargeTest == null)
		{
			if (m_DataFiles.Preferences.LastChargeTest != null)
			{
				m_ChargeTest = new cChargeTest(m_DataFiles.Preferences.LastChargeTest);
				m_ChargeTest.TestDate = DateTime.Today;
				m_ChargeTest.MuzzleVelocity = 0;
				m_ChargeTest.Pressure = 0;
				m_ChargeTest.BestGroup = 0.0;
				m_ChargeTest.BestGroupRange = 0.0;
				m_ChargeTest.Notes = "";
			}
			else
			{
				m_ChargeTest = new cChargeTest();
			}
			ChargeTestOKButton.Text = "Add";
		}
		else
		{
			m_ChargeTest = new cChargeTest(ChargeTest);
			ChargeTestOKButton.Text = "Update";
		}
		SetClientSizeCore(TestGroupBox.Location.X + TestGroupBox.Width + 10, ChargeTestCancelButton.Location.Y + ChargeTestCancelButton.Height + 20);
		SourceComboBox.TextChanged += OnSourceChanged;
		FirearmCombo.SelectedIndexChanged += OnFirearmSelected;
		BarrelLengthTextBox.TextChanged += OnBarrelLengthChanged;
		TwistTextBox.TextChanged += OnTwistChanged;
		MuzzleVelocityTextBox.TextChanged += OnMuzzleVelocityChanged;
		PressureTextBox.TextChanged += OnPressureChanged;
		BestGroupTextBox.TextChanged += OnBestGroupChanged;
		BestGroupRangeTextBox.TextChanged += OnBestGroupRangeChanged;
		NotesTextBox.TextChanged += OnNotesChanged;
		ChargeTestOKButton.Click += OnOKClicked;
		cControls.PopulateFirearmCombo(FirearmCombo, m_DataFiles, m_ChargeTest.Firearm, m_Load.Caliber, m_Load.FirearmType, fAddFactory: true);
		PopulateSourceComboBox();
		SetInputParameters();
		PopulateChargeTestData();
		Text = ((ChargeTest != null) ? "Edit" : "Add") + " Basic Charge Test";
		SetStaticToolTips();
		UpdateButtons();
		SetInitialFocus();
	}

	private void OnBarrelLengthChanged(object sender, EventArgs e)
	{
		m_ChargeTest.BarrelLength = cDataFiles.MetricToStandard(BarrelLengthTextBox.Value, cDataFiles.eDataType.Firearm);
		UpdateButtons();
	}

	private void OnBestGroupChanged(object sender, EventArgs e)
	{
		m_ChargeTest.BestGroup = cDataFiles.MetricToStandard(BestGroupTextBox.Value, cDataFiles.eDataType.GroupSize);
		UpdateButtons();
	}

	private void OnBestGroupRangeChanged(object sender, EventArgs e)
	{
		m_ChargeTest.BestGroupRange = (int)cDataFiles.MetricToStandard(BestGroupRangeTextBox.Value, cDataFiles.eDataType.Range);
		UpdateButtons();
	}

	private void OnFirearmSelected(object sender, EventArgs e)
	{
		if (FirearmCombo.SelectedIndex == 0)
		{
			m_ChargeTest.Firearm = null;
			BarrelLengthTextBox.Enabled = true;
			TwistTextBox.Enabled = true;
		}
		else
		{
			cFirearm cFirearm2 = (cFirearm)FirearmCombo.SelectedItem;
			m_ChargeTest.Firearm = cFirearm2;
			m_ChargeTest.BarrelLength = cFirearm2.BarrelLength;
			m_ChargeTest.Twist = cFirearm2.Twist;
			BarrelLengthTextBox.Value = cDataFiles.StandardToMetric(m_ChargeTest.BarrelLength, cDataFiles.eDataType.Firearm);
			TwistTextBox.Value = cDataFiles.StandardToMetric(m_ChargeTest.Twist, cDataFiles.eDataType.Firearm);
			BarrelLengthTextBox.Enabled = false;
			TwistTextBox.Enabled = false;
		}
		UpdateButtons();
	}

	private void OnMuzzleVelocityChanged(object sender, EventArgs e)
	{
		m_ChargeTest.MuzzleVelocity = (int)cDataFiles.MetricToStandard(MuzzleVelocityTextBox.Value, cDataFiles.eDataType.Velocity);
		UpdateButtons();
	}

	private void OnNotesChanged(object sender, EventArgs e)
	{
		m_ChargeTest.Notes = NotesTextBox.Text;
		UpdateButtons();
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
	}

	private void OnPressureChanged(object sender, EventArgs e)
	{
		m_ChargeTest.Pressure = PressureTextBox.Value;
		UpdateButtons();
	}

	private void OnSourceChanged(object sender, EventArgs e)
	{
		m_ChargeTest.Source = SourceComboBox.Text;
		UpdateButtons();
	}

	private void OnTwistChanged(object sender, EventArgs e)
	{
		m_ChargeTest.Twist = cDataFiles.MetricToStandard(TwistTextBox.Value, cDataFiles.eDataType.Firearm);
		UpdateButtons();
	}

	private void PopulateChargeTestData()
	{
		TestDatePicker.Value = m_ChargeTest.TestDate;
		SourceComboBox.Text = m_ChargeTest.Source;
		BarrelLengthTextBox.Value = cDataFiles.StandardToMetric(m_ChargeTest.BarrelLength, cDataFiles.eDataType.Firearm);
		TwistTextBox.Value = cDataFiles.StandardToMetric(m_ChargeTest.Twist, cDataFiles.eDataType.Firearm);
		MuzzleVelocityTextBox.Value = (int)cDataFiles.StandardToMetric(m_ChargeTest.MuzzleVelocity, cDataFiles.eDataType.Velocity);
		PressureTextBox.Value = m_ChargeTest.Pressure;
		BestGroupTextBox.Value = cDataFiles.StandardToMetric(m_ChargeTest.BestGroup, cDataFiles.eDataType.GroupSize);
		BestGroupRangeTextBox.Value = (int)cDataFiles.StandardToMetric(m_ChargeTest.BestGroupRange, cDataFiles.eDataType.Range);
		NotesTextBox.Text = m_ChargeTest.Notes;
	}

	private void PopulateSourceComboBox()
	{
		SourceComboBox.Items.Clear();
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			foreach (cCharge charge in load.ChargeList)
			{
				foreach (cChargeTest test in charge.TestList)
				{
					if (test.BatchID != 0)
					{
						continue;
					}
					bool flag = false;
					for (int i = 0; i < SourceComboBox.Items.Count; i++)
					{
						if (SourceComboBox.Items[i].ToString() == test.Source)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						SourceComboBox.Items.Add(test.Source);
					}
				}
			}
		}
		SourceComboBox.SelectedIndex = -1;
		UpdateButtons();
	}

	private void SetInitialFocus()
	{
		if (SourceComboBox.BackColor == Color.LightPink)
		{
			SourceComboBox.Focus();
		}
		else if (BarrelLengthTextBox.BackColor == Color.LightPink)
		{
			BarrelLengthTextBox.Focus();
		}
		else if (TwistTextBox.BackColor == Color.LightPink)
		{
			TwistTextBox.Focus();
		}
		else if (MuzzleVelocityTextBox.BackColor == Color.LightPink)
		{
			MuzzleVelocityTextBox.Focus();
		}
		else if (PressureTextBox.BackColor == Color.LightPink)
		{
			PressureTextBox.Focus();
		}
		else if (BestGroupTextBox.BackColor == Color.LightPink)
		{
			BestGroupTextBox.Focus();
		}
		else if (BestGroupRangeTextBox.BackColor == Color.LightPink)
		{
			BestGroupRangeTextBox.Focus();
		}
		else
		{
			TestDatePicker.Focus();
		}
	}

	private void SetInputParameters()
	{
		cDataFiles.SetMetricLabel(BarrelLengthMeasurementLabel, cDataFiles.eDataType.Firearm);
		cDataFiles.SetMetricLabel(TwistMeasurementLabel, cDataFiles.eDataType.Firearm);
		cDataFiles.SetMetricLabel(MuzzleVelocityMeasurementLabel, cDataFiles.eDataType.Velocity);
		cDataFiles.SetMetricLabel(GroupMeasurementLabel, cDataFiles.eDataType.GroupSize);
		cDataFiles.SetMetricLabel(RangeMeasurementLabel, cDataFiles.eDataType.Range);
		cDataFiles.SetInputParameters(BarrelLengthTextBox, cDataFiles.eDataType.Firearm);
		cDataFiles.SetInputParameters(TwistTextBox, cDataFiles.eDataType.Firearm);
		cDataFiles.SetInputParameters(MuzzleVelocityTextBox, cDataFiles.eDataType.Velocity);
		cDataFiles.SetInputParameters(BestGroupTextBox, cDataFiles.eDataType.GroupSize);
		cDataFiles.SetInputParameters(BestGroupRangeTextBox, cDataFiles.eDataType.Range);
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_TestDateToolTip.ShowAlways = true;
			m_TestDateToolTip.RemoveAll();
			m_TestDateToolTip.SetToolTip(TestDatePicker, "Date test was conducted.  If this is factory data, just use today's date.");
			m_SourceToolTip.ShowAlways = true;
			m_SourceToolTip.RemoveAll();
			m_SourceToolTip.SetToolTip(SourceComboBox, "Source for this charge test data.");
			m_FirearmToolTip.ShowAlways = true;
			m_FirearmToolTip.RemoveAll();
			m_FirearmToolTip.SetToolTip(FirearmCombo, "Firearm used for this charge test.  If source is factory load data, select 'Factory'.");
			BarrelLengthTextBox.ToolTip = "Barrel length of test firearm.";
			TwistTextBox.ToolTip = "Twist rate of test firearm's bore.";
			MuzzleVelocityTextBox.ToolTip = "Muzzle Velocity produced by this charge (if unknown, leave at zero (0)).";
			PressureTextBox.ToolTip = "Pressure produced by this charge (if unknown leave at zero (0)).";
			BestGroupTextBox.ToolTip = "Best grouping, in inches, achieved with this charge.";
			BestGroupRangeTextBox.ToolTip = "Range, in yards, at which the indicated best group was achieved.";
			m_NotesToolTip.ShowAlways = true;
			m_NotesToolTip.RemoveAll();
			m_NotesToolTip.SetToolTip(NotesTextBox, "Notes regarding this charge test.");
			m_ChargeTestOKButtonToolTip.ShowAlways = true;
			m_ChargeTestOKButtonToolTip.RemoveAll();
			m_ChargeTestOKButtonToolTip.SetToolTip(ChargeTestOKButton, "Click to add or update the charge test with the above data.");
			m_ChargeTestCancelButtonToolTip.ShowAlways = true;
			m_ChargeTestCancelButtonToolTip.RemoveAll();
			m_ChargeTestCancelButtonToolTip.SetToolTip(ChargeTestCancelButton, "Click to cancel changes and return to the main window.");
		}
	}

	private void UpdateButtons()
	{
		bool enabled = true;
		string text = "Source for this charge test data.";
		if (SourceComboBox.Text.Length == 0)
		{
			enabled = false;
			text += "\n\nA source for this test data must be specified.";
			SourceComboBox.BackColor = Color.LightPink;
		}
		else
		{
			SourceComboBox.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_SourceToolTip.SetToolTip(SourceComboBox, text);
		}
		if (!BarrelLengthTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!TwistTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!MuzzleVelocityTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!PressureTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!BestGroupTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!BestGroupRangeTextBox.ValueOK)
		{
			enabled = false;
		}
		ChargeTestOKButton.Enabled = enabled;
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
		this.TwistMeasurementLabel = new System.Windows.Forms.Label();
		this.GroupMeasurementLabel = new System.Windows.Forms.Label();
		this.RangeMeasurementLabel = new System.Windows.Forms.Label();
		this.BarrelLengthMeasurementLabel = new System.Windows.Forms.Label();
		this.TestGroupBox = new System.Windows.Forms.GroupBox();
		this.SourceComboBox = new System.Windows.Forms.ComboBox();
		this.TwistTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BarrelLengthTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.TestDatePicker = new System.Windows.Forms.DateTimePicker();
		this.FirearmCombo = new System.Windows.Forms.ComboBox();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.label7 = new System.Windows.Forms.Label();
		this.MuzzleVelocityMeasurementLabel = new System.Windows.Forms.Label();
		this.BestGroupRangeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.BestGroupTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.PressureTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.MuzzleVelocityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.NotesTextBox = new System.Windows.Forms.TextBox();
		this.label9 = new System.Windows.Forms.Label();
		this.ChargeTestOKButton = new System.Windows.Forms.Button();
		this.ChargeTestCancelButton = new System.Windows.Forms.Button();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label7 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label8 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label9 = new System.Windows.Forms.Label();
		this.TestGroupBox.SuspendLayout();
		this.groupBox2.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(34, 50);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label8";
		label.Size = new System.Drawing.Size(44, 13);
		label.TabIndex = 8;
		label.Text = "Source:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(76, 125);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label6";
		label2.Size = new System.Drawing.Size(45, 13);
		label2.TabIndex = 5;
		label2.Text = "1 turn in";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(18, 125);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(61, 13);
		label3.TabIndex = 4;
		label3.Text = "Twist Rate:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(3, 100);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label2";
		label4.Size = new System.Drawing.Size(73, 13);
		label4.TabIndex = 2;
		label4.Text = "Barrel Length:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(31, 75);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label1";
		label5.Size = new System.Drawing.Size(44, 13);
		label5.TabIndex = 0;
		label5.Text = "Firearm:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(23, 49);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label10";
		label6.Size = new System.Drawing.Size(63, 13);
		label6.TabIndex = 8;
		label6.Text = "Best Group:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(186, 24);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label4";
		label7.Size = new System.Drawing.Size(51, 13);
		label7.TabIndex = 4;
		label7.Text = "Pressure:";
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.ForeColor = System.Drawing.SystemColors.ControlText;
		label8.Location = new System.Drawing.Point(3, 24);
		label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Name = "label5";
		label8.Size = new System.Drawing.Size(83, 13);
		label8.TabIndex = 2;
		label8.Text = "Muzzle Velocity:";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.ForeColor = System.Drawing.SystemColors.ControlText;
		label9.Location = new System.Drawing.Point(41, 25);
		label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label9.Name = "label13";
		label9.Size = new System.Drawing.Size(33, 13);
		label9.TabIndex = 9;
		label9.Text = "Date:";
		this.TwistMeasurementLabel.AutoSize = true;
		this.TwistMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TwistMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TwistMeasurementLabel.Location = new System.Drawing.Point(169, 125);
		this.TwistMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TwistMeasurementLabel.Name = "TwistMeasurementLabel";
		this.TwistMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.TwistMeasurementLabel.TabIndex = 6;
		this.TwistMeasurementLabel.Text = "in.";
		this.GroupMeasurementLabel.AutoSize = true;
		this.GroupMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GroupMeasurementLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.GroupMeasurementLabel.Location = new System.Drawing.Point(141, 49);
		this.GroupMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.GroupMeasurementLabel.Name = "GroupMeasurementLabel";
		this.GroupMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.GroupMeasurementLabel.TabIndex = 9;
		this.GroupMeasurementLabel.Text = "in.";
		this.RangeMeasurementLabel.AutoSize = true;
		this.RangeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RangeMeasurementLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.RangeMeasurementLabel.Location = new System.Drawing.Point(243, 49);
		this.RangeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.RangeMeasurementLabel.Name = "RangeMeasurementLabel";
		this.RangeMeasurementLabel.Size = new System.Drawing.Size(32, 13);
		this.RangeMeasurementLabel.TabIndex = 5;
		this.RangeMeasurementLabel.Text = "yards";
		this.BarrelLengthMeasurementLabel.AutoSize = true;
		this.BarrelLengthMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BarrelLengthMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BarrelLengthMeasurementLabel.Location = new System.Drawing.Point(124, 100);
		this.BarrelLengthMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BarrelLengthMeasurementLabel.Name = "BarrelLengthMeasurementLabel";
		this.BarrelLengthMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.BarrelLengthMeasurementLabel.TabIndex = 11;
		this.BarrelLengthMeasurementLabel.Text = "in.";
		this.TestGroupBox.Controls.Add(this.SourceComboBox);
		this.TestGroupBox.Controls.Add(this.TwistTextBox);
		this.TestGroupBox.Controls.Add(this.BarrelLengthMeasurementLabel);
		this.TestGroupBox.Controls.Add(this.BarrelLengthTextBox);
		this.TestGroupBox.Controls.Add(this.TestDatePicker);
		this.TestGroupBox.Controls.Add(label9);
		this.TestGroupBox.Controls.Add(label);
		this.TestGroupBox.Controls.Add(this.TwistMeasurementLabel);
		this.TestGroupBox.Controls.Add(label2);
		this.TestGroupBox.Controls.Add(label3);
		this.TestGroupBox.Controls.Add(label4);
		this.TestGroupBox.Controls.Add(this.FirearmCombo);
		this.TestGroupBox.Controls.Add(label5);
		this.TestGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TestGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.TestGroupBox.Location = new System.Drawing.Point(10, 10);
		this.TestGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.TestGroupBox.Name = "TestGroupBox";
		this.TestGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.TestGroupBox.Size = new System.Drawing.Size(342, 154);
		this.TestGroupBox.TabIndex = 0;
		this.TestGroupBox.TabStop = false;
		this.TestGroupBox.Text = "Test Conditions";
		this.SourceComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.SourceComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.SourceComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SourceComboBox.FormattingEnabled = true;
		this.SourceComboBox.Location = new System.Drawing.Point(79, 47);
		this.SourceComboBox.Name = "SourceComboBox";
		this.SourceComboBox.Size = new System.Drawing.Size(201, 21);
		this.SourceComboBox.TabIndex = 1;
		this.TwistTextBox.BackColor = System.Drawing.Color.LightPink;
		this.TwistTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TwistTextBox.Location = new System.Drawing.Point(126, 122);
		this.TwistTextBox.MaxLength = 4;
		this.TwistTextBox.MaxValue = 78.0;
		this.TwistTextBox.MinValue = 5.0;
		this.TwistTextBox.Name = "TwistTextBox";
		this.TwistTextBox.NumDecimals = 1;
		this.TwistTextBox.Size = new System.Drawing.Size(38, 20);
		this.TwistTextBox.TabIndex = 4;
		this.TwistTextBox.Text = "0.0";
		this.TwistTextBox.ToolTip = "";
		this.TwistTextBox.Value = 0.0;
		this.TwistTextBox.ZeroAllowed = true;
		this.BarrelLengthTextBox.BackColor = System.Drawing.Color.LightPink;
		this.BarrelLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BarrelLengthTextBox.Location = new System.Drawing.Point(81, 97);
		this.BarrelLengthTextBox.MaxLength = 5;
		this.BarrelLengthTextBox.MaxValue = 60.0;
		this.BarrelLengthTextBox.MinValue = 1.0;
		this.BarrelLengthTextBox.Name = "BarrelLengthTextBox";
		this.BarrelLengthTextBox.NumDecimals = 2;
		this.BarrelLengthTextBox.Size = new System.Drawing.Size(38, 20);
		this.BarrelLengthTextBox.TabIndex = 3;
		this.BarrelLengthTextBox.Text = "0.00";
		this.BarrelLengthTextBox.ToolTip = "";
		this.BarrelLengthTextBox.Value = 0.0;
		this.BarrelLengthTextBox.ZeroAllowed = true;
		this.TestDatePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TestDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.TestDatePicker.Location = new System.Drawing.Point(79, 22);
		this.TestDatePicker.Name = "TestDatePicker";
		this.TestDatePicker.Size = new System.Drawing.Size(80, 20);
		this.TestDatePicker.TabIndex = 0;
		this.FirearmCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCombo.FormattingEnabled = true;
		this.FirearmCombo.Location = new System.Drawing.Point(79, 72);
		this.FirearmCombo.Margin = new System.Windows.Forms.Padding(2);
		this.FirearmCombo.Name = "FirearmCombo";
		this.FirearmCombo.Size = new System.Drawing.Size(250, 21);
		this.FirearmCombo.TabIndex = 2;
		this.groupBox2.Controls.Add(this.label7);
		this.groupBox2.Controls.Add(this.MuzzleVelocityMeasurementLabel);
		this.groupBox2.Controls.Add(this.BestGroupRangeTextBox);
		this.groupBox2.Controls.Add(this.BestGroupTextBox);
		this.groupBox2.Controls.Add(this.PressureTextBox);
		this.groupBox2.Controls.Add(this.MuzzleVelocityTextBox);
		this.groupBox2.Controls.Add(this.RangeMeasurementLabel);
		this.groupBox2.Controls.Add(this.GroupMeasurementLabel);
		this.groupBox2.Controls.Add(label6);
		this.groupBox2.Controls.Add(this.NotesTextBox);
		this.groupBox2.Controls.Add(this.label9);
		this.groupBox2.Controls.Add(label7);
		this.groupBox2.Controls.Add(label8);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(10, 168);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox2.Size = new System.Drawing.Size(342, 178);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Results";
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.SystemColors.WindowText;
		this.label7.Location = new System.Drawing.Point(173, 49);
		this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(16, 13);
		this.label7.TabIndex = 13;
		this.label7.Text = "at";
		this.MuzzleVelocityMeasurementLabel.AutoSize = true;
		this.MuzzleVelocityMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MuzzleVelocityMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MuzzleVelocityMeasurementLabel.Location = new System.Drawing.Point(141, 24);
		this.MuzzleVelocityMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MuzzleVelocityMeasurementLabel.Name = "MuzzleVelocityMeasurementLabel";
		this.MuzzleVelocityMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.MuzzleVelocityMeasurementLabel.TabIndex = 12;
		this.MuzzleVelocityMeasurementLabel.Text = "in.";
		this.BestGroupRangeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BestGroupRangeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BestGroupRangeTextBox.Location = new System.Drawing.Point(196, 46);
		this.BestGroupRangeTextBox.MaxLength = 4;
		this.BestGroupRangeTextBox.MaxValue = 0;
		this.BestGroupRangeTextBox.MinValue = 0;
		this.BestGroupRangeTextBox.Name = "BestGroupRangeTextBox";
		this.BestGroupRangeTextBox.Required = false;
		this.BestGroupRangeTextBox.Size = new System.Drawing.Size(42, 20);
		this.BestGroupRangeTextBox.TabIndex = 3;
		this.BestGroupRangeTextBox.Text = "0";
		this.BestGroupRangeTextBox.ToolTip = "";
		this.BestGroupRangeTextBox.Value = 0;
		this.BestGroupTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BestGroupTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BestGroupTextBox.Location = new System.Drawing.Point(89, 46);
		this.BestGroupTextBox.MaxLength = 7;
		this.BestGroupTextBox.MaxValue = 0.0;
		this.BestGroupTextBox.MinValue = 0.0;
		this.BestGroupTextBox.Name = "BestGroupTextBox";
		this.BestGroupTextBox.NumDecimals = 3;
		this.BestGroupTextBox.Size = new System.Drawing.Size(47, 20);
		this.BestGroupTextBox.TabIndex = 2;
		this.BestGroupTextBox.Text = "0.000";
		this.BestGroupTextBox.ToolTip = "";
		this.BestGroupTextBox.Value = 0.0;
		this.BestGroupTextBox.ZeroAllowed = true;
		this.PressureTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.PressureTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PressureTextBox.Location = new System.Drawing.Point(242, 21);
		this.PressureTextBox.MaxLength = 6;
		this.PressureTextBox.MaxValue = 0;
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
		this.MuzzleVelocityTextBox.Location = new System.Drawing.Point(91, 21);
		this.MuzzleVelocityTextBox.MaxLength = 4;
		this.MuzzleVelocityTextBox.MaxValue = 9999;
		this.MuzzleVelocityTextBox.MinValue = 0;
		this.MuzzleVelocityTextBox.Name = "MuzzleVelocityTextBox";
		this.MuzzleVelocityTextBox.Required = false;
		this.MuzzleVelocityTextBox.Size = new System.Drawing.Size(45, 20);
		this.MuzzleVelocityTextBox.TabIndex = 0;
		this.MuzzleVelocityTextBox.Text = "0";
		this.MuzzleVelocityTextBox.ToolTip = "";
		this.MuzzleVelocityTextBox.Value = 0;
		this.NotesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NotesTextBox.Location = new System.Drawing.Point(9, 80);
		this.NotesTextBox.Margin = new System.Windows.Forms.Padding(2);
		this.NotesTextBox.MaxLength = 1000;
		this.NotesTextBox.Multiline = true;
		this.NotesTextBox.Name = "NotesTextBox";
		this.NotesTextBox.Size = new System.Drawing.Size(322, 84);
		this.NotesTextBox.TabIndex = 4;
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label9.Location = new System.Drawing.Point(7, 83);
		this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(38, 13);
		this.label9.TabIndex = 5;
		this.label9.Text = "Notes:";
		this.ChargeTestOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.ChargeTestOKButton.Location = new System.Drawing.Point(113, 357);
		this.ChargeTestOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.ChargeTestOKButton.Name = "ChargeTestOKButton";
		this.ChargeTestOKButton.Size = new System.Drawing.Size(56, 19);
		this.ChargeTestOKButton.TabIndex = 2;
		this.ChargeTestOKButton.Text = "OK";
		this.ChargeTestOKButton.UseVisualStyleBackColor = true;
		this.ChargeTestCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.ChargeTestCancelButton.Location = new System.Drawing.Point(191, 357);
		this.ChargeTestCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.ChargeTestCancelButton.Name = "ChargeTestCancelButton";
		this.ChargeTestCancelButton.Size = new System.Drawing.Size(56, 19);
		this.ChargeTestCancelButton.TabIndex = 3;
		this.ChargeTestCancelButton.Text = "Cancel";
		this.ChargeTestCancelButton.UseVisualStyleBackColor = true;
		base.AcceptButton = this.ChargeTestOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.ChargeTestCancelButton;
		base.ClientSize = new System.Drawing.Size(363, 383);
		base.ControlBox = false;
		base.Controls.Add(this.ChargeTestCancelButton);
		base.Controls.Add(this.ChargeTestOKButton);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.TestGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cChargeTestForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Basic Charge Test";
		this.TestGroupBox.ResumeLayout(false);
		this.TestGroupBox.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		base.ResumeLayout(false);
	}
}
