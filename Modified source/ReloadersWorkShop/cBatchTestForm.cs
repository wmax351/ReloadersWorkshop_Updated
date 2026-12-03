using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cBatchTestForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of Firearm.";

	private const string cm_strCaliberComboToolTip = "Select the caliber of batches you wish to view.";

	private const string cm_strBatchComboToolTip = "Select the batch for which you wish to add test data.";

	private const string cm_strTestDateToolTip = "The date on which the test was conducted.";

	private const string cm_strLocationToolTip = "The location where this test was performed (name of range, my backyard, etc.).";

	private const string cm_strFirearmComboToolTip = "Select the firearm used for this test.";

	private const string cm_strNumTestShotsToolTip = "Enter the number of shots fired for this test.";

	private const string cm_strBestGroupToolTip = "Enter the best group size achieved for this test.";

	private const string cm_strBestGroupRangeToolTip = "The range at which the best group was achieved.";

	private const string cm_strTargetCalculatorToolTip = "Click to open the target calculator for precise measurement of group sizes.";

	private const string cm_strFavoriteLoadToolTip = "Check if this is one of your favorite loads.";

	private const string cm_strRejectLoadToolTip = "Check if this load should go to the reject pile.";

	private const string cm_strNotesToolTip = "Enter any notes you may have regarding this batch and/or load.";

	private const string cm_strShotListToolTip = "A list of the shots fired for this test.";

	private const string cm_strEditShotsToolTip = "Click to edit/view the shots fired for this test.";

	private const string cm_strBatchTestOKButtonToolTip = "Click to add or update the batch test with the above data.";

	private const string cm_strBatchTestDeleteButtonToolTip = "Click to delete the above batch test data from the batch.";

	private const string cm_strBatchTestCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private cBatchTest m_BatchTest;

	private cDataFiles m_DataFiles;

	private bool m_fViewOnly;

	private bool m_fInitialized;

	private bool m_fPopulating;

	private bool m_fChanged;

	private ToolTip m_TestDateToolTip = new ToolTip();

	private ToolTip m_FirearmTypeToolTip = new ToolTip();

	private ToolTip m_CaliberComboToolTip = new ToolTip();

	private ToolTip m_BatchComboToolTip = new ToolTip();

	private ToolTip m_FirearmComboToolTip = new ToolTip();

	private ToolTip m_LocationToolTip = new ToolTip();

	private ToolTip m_NumTestShotsToolTip = new ToolTip();

	private ToolTip m_BestGroupToolTip = new ToolTip();

	private ToolTip m_BestGroupRangeToolTip = new ToolTip();

	private ToolTip m_TargetCalculatorToolTip = new ToolTip();

	private ToolTip m_FavoriteLoadToolTip = new ToolTip();

	private ToolTip m_RejectLoadToolTip = new ToolTip();

	private ToolTip m_NotesToolTip = new ToolTip();

	private ToolTip m_ShotListToolTip = new ToolTip();

	private ToolTip m_EditShotsToolTip = new ToolTip();

	private ToolTip m_BatchTestOKButtonToolTip = new ToolTip();

	private ToolTip m_BatchTestCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private GroupBox BatchDataGroupBox;

	private Label DateLoadedLabel;

	private Label LoadLabel;

	private Label ChargeLabel;

	private Label NumRoundsLabel;

	private Button BatchTestOKButton;

	private Button BatchTestCancelButton;

	private GroupBox groupBox2;

	private Button EditShotsButton;

	private ListView ShotListView;

	private ColumnHeader ShotHeader;

	private ColumnHeader MuzzleVelHeader;

	private ColumnHeader PressureHeader;

	private Label TwistLabel;

	private Label BarrelLengthLabel;

	private ComboBox FirearmCombo;

	private Label CaliberLabel;

	private RadioButton FavoriteLoadRadioButton;

	private TextBox NotesTextBox;

	private ColumnHeader MFHeader;

	private ColumnHeader SQHeader;

	private Label FirearmTypeLabel;

	private Label BatchIDLabel;

	private Button BatchTestDeleteButton;

	private RadioButton RejectLoadRadioButton;

	private cIntegerValueTextBox BestGroupRangeTextBox;

	private cIntegerValueTextBox NumShotsTextBox;

	private cDoubleValueTextBox BestGroupTextBox;

	private Label BestGroupDistanceLabel;

	private Label BestGroupRangeDistanceLabel;

	private cTextBox LocationTextBox;

	private cDateTimePicker TestDatePicker;

	private Label BadDateLabel;

	private GroupBox groupBox1;

	private CheckBox SuppressedCheckBox;

	private Label label21;

	private Label label20;

	private Label StationPressureLabel;

	private Label TemperatureMeasurementLabel;

	private Label label14;

	private cIntegerValueTextBox TemperatureTextBox;

	private Label DensityAltitudeLabel;

	private Label label15;

	private cIntegerValueTextBox HumidityTextBox;

	private cIntegerValueTextBox AltitudeTextBox;

	private Label label22;

	private Label AltitudeMeasurementLabel;

	private Label PressureMeasurementLabel;

	private Label label25;

	private Label label19;

	private cDoubleValueTextBox PressureTextBox;

	private Label label27;

	private Label CrosswindLabel;

	private Label label13;

	private Label HeadwindLabel;

	private Label WindSpeedMeasurementLabel;

	private Label label23;

	private cIntegerValueTextBox WindSpeedTextBox;

	private Label label24;

	private cIntegerValueTextBox WindDirectionTextBox;

	private Label label26;

	private Label label28;

	private Button TargetCalculatorButton;

	public cBatchTest BatchTest => m_BatchTest;

	private bool m_fPrimary = true;

	public cBatchTestForm(cBatch Batch, cDataFiles DataFiles, bool fViewOnly = false)
		: this(Batch, DataFiles, Batch.BatchTest, true, fViewOnly)
	{
	}

	// Edits the given test (null adds a new one). Linked charge-test data is only updated for the primary test.
	public cBatchTestForm(cBatch Batch, cDataFiles DataFiles, cBatchTest Existing, bool fPrimary, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		m_fPrimary = fPrimary;
		string text = "";
		if (Existing == null)
		{
			m_BatchTest = new cBatchTest();
			m_BatchTest.Batch = Batch;
			m_BatchTest.Firearm = Batch.Firearm;
			m_BatchTest.TestDate = DateTime.Today;
			m_BatchTest.Temperature = 59;
			m_BatchTest.Altitude = 0;
			m_BatchTest.BarometricPressure = 29.92;
			m_BatchTest.Humidity = 0.78;
			text = "Add";
			BatchTestOKButton.Text = "Add";
			BatchTestDeleteButton.Enabled = false;
		}
		else
		{
			m_BatchTest = new cBatchTest(Existing);
			if (!m_fViewOnly)
			{
				text = "Edit";
				BatchTestOKButton.Text = "Update";
			}
			else
			{
				BatchTestCancelButton.Text = "Close";
				BatchTestDeleteButton.Visible = false;
				BatchTestOKButton.Visible = false;
				int num = Size.Width / 2 - BatchTestCancelButton.Width / 2;
				BatchTestCancelButton.Location = new Point(num, BatchTestCancelButton.Location.Y);
				text = "View";
			}
		}
		SetClientSizeCore(BatchDataGroupBox.Location.X + BatchDataGroupBox.Width + 10, BatchTestCancelButton.Location.Y + BatchTestCancelButton.Height + 20);
		text += " Batch Test";
		Text = text;
		if (!m_fViewOnly && !m_BatchTest.Batch.Archived)
		{
			TestDatePicker.TextChanged += OnDateChanged;
			FirearmCombo.SelectedIndexChanged += OnFirearmChanged;
			LocationTextBox.TextChanged += OnLocationTextChanged;
			SuppressedCheckBox.Click += OnSuppressedClicked;
			TemperatureTextBox.TextChanged += OnTemperatureChanged;
			AltitudeTextBox.TextChanged += OnAltitudeChanged;
			PressureTextBox.TextChanged += OnBarometricPressureChanged;
			HumidityTextBox.TextChanged += OnHumidityChanged;
			WindSpeedTextBox.TextChanged += OnWindSpeedChanged;
			WindDirectionTextBox.TextChanged += OnWindDirectionChanged;
			NumShotsTextBox.TextChanged += OnNumShotsTextChanged;
			BestGroupTextBox.TextChanged += OnBestGroupChanged;
			NotesTextBox.TextChanged += OnNotesChanged;
			BestGroupRangeTextBox.TextChanged += OnBestGroupRangeChanged;
			TargetCalculatorButton.Click += OnTargetCalculatorClicked;
			FavoriteLoadRadioButton.Click += OnFavoriteLoadClicked;
			RejectLoadRadioButton.Click += OnRejectLoadClicked;
			BatchTestOKButton.Click += OnOKClicked;
		}
		else
		{
			NumShotsTextBox.ReadOnly = true;
			BestGroupTextBox.ReadOnly = true;
			BestGroupRangeTextBox.ReadOnly = true;
			NotesTextBox.ReadOnly = true;
		}
		EditShotsButton.Click += OnEditShotsClicked;
		InitializeVelocityEditor();
		SetInputParameters();
		SetStaticToolTips();
		BatchIDLabel.Text = $"{m_BatchTest.Batch.BatchID:G0}";
		if (m_BatchTest.Batch.Archived)
		{
			BatchIDLabel.Text += " - Archived";
		}
		DateLoadedLabel.Text = m_BatchTest.Batch.DateLoaded.ToShortDateString();
		CaliberLabel.Text = m_BatchTest.Batch.Load.Caliber.ToString();
		LoadLabel.Text = m_BatchTest.Batch.Load.ToShortString();
		ChargeLabel.Text = $"{m_BatchTest.Batch.PowderWeight:F1}";
		NumRoundsLabel.Text = $"{m_BatchTest.Batch.NumRounds:G0}";
		switch (m_BatchTest.Batch.Load.FirearmType)
		{
		case cFirearm.eFireArmType.Handgun:
			FirearmTypeLabel.Text = "Handgun";
			break;
		case cFirearm.eFireArmType.Rifle:
			FirearmTypeLabel.Text = "Rifle";
			break;
		case cFirearm.eFireArmType.Shotgun:
			FirearmTypeLabel.Text = "Shotgun";
			break;
		}
		PopulateBatchTestData();
		PopulateShotList();
		m_fInitialized = true;
		UpdateButtons();
	}

	public void OnAltitudeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.Altitude = (int)cDataFiles.MetricToStandard(AltitudeTextBox.Value, cDataFiles.eDataType.Altitude);
			SetStationData();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnBarometricPressureChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.BarometricPressure = cDataFiles.MetricToStandard(PressureTextBox.Value, cDataFiles.eDataType.Pressure);
			SetStationData();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnBestGroupChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.BestGroup = cDataFiles.MetricToStandard(BestGroupTextBox.Value, cDataFiles.eDataType.GroupSize);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnBestGroupRangeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.BestGroupRange = cDataFiles.MetricToStandard(BestGroupRangeTextBox.Value, cDataFiles.eDataType.Range);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnDateChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.TestDate = TestDatePicker.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnEditShotsClicked(object sender, EventArgs args)
	{
		cTestShotForm cTestShotForm2 = new cTestShotForm(m_DataFiles, NumShotsTextBox.Value, m_BatchTest.TestShotList, m_BatchTest.Batch.NumRounds, m_fViewOnly);
		cTestShotForm2.Initialize();
		if (cTestShotForm2.ShowDialog() == DialogResult.OK)
		{
			m_BatchTest.TestShotList = new cTestShotList(cTestShotForm2.TestShotList);
			PopulateShotList();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnFavoriteLoadClicked(object sender, EventArgs args)
	{
		FavoriteLoadRadioButton.Checked = !FavoriteLoadRadioButton.Checked;
		if (FavoriteLoadRadioButton.Checked)
		{
			RejectLoadRadioButton.Checked = false;
		}
		m_fChanged = true;
		UpdateButtons();
	}

	public void OnFirearmChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.Firearm = (cFirearm)FirearmCombo.SelectedItem;
			PopulateBatchTestData();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnHumidityChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.Humidity = (double)HumidityTextBox.Value / 100.0;
			SetStationData();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnLocationTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.Location = LocationTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnNotesChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.Notes = NotesTextBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnNumShotsTextChanged(object sender, EventArgs e)
	{
		if (!m_fInitialized || m_fPopulating)
		{
			return;
		}
		int num = NumShotsTextBox.Value;
		if (num < 0)
		{
			num = 0;
			(sender as TextBox).Text = "0";
		}
		if (num != m_BatchTest.TestShotList.Count)
		{
			if (num == 0)
			{
				m_BatchTest.TestShotList.Clear();
			}
			else
			{
				while (num > m_BatchTest.TestShotList.Count)
				{
					m_BatchTest.TestShotList.Add(new cTestShot());
				}
				while (num < m_BatchTest.TestShotList.Count)
				{
					m_BatchTest.TestShotList.RemoveAt(m_BatchTest.TestShotList.Count - 1);
				}
			}
			PopulateShotList();
		}
		m_BatchTest.NumRounds = NumShotsTextBox.Value;
		m_fChanged = true;
		UpdateButtons();
	}

	public void OnOKClicked(object sender, EventArgs args)
	{
		string source = $"Batch #{m_BatchTest.Batch.BatchID:G} Testing";
		foreach (cCharge charge in m_BatchTest.Batch.Load.ChargeList)
		{
			if (!m_fPrimary || charge.PowderWeight != m_BatchTest.Batch.PowderWeight)
			{
				continue;
			}
			charge.Favorite = FavoriteLoadRadioButton.Checked;
			charge.Reject = RejectLoadRadioButton.Checked;
			cChargeTest cChargeTest2 = null;
			foreach (cChargeTest test in charge.TestList)
			{
				if (test.BatchID == m_BatchTest.Batch.BatchID)
				{
					cChargeTest2 = test;
					break;
				}
			}
			if (cChargeTest2 == null)
			{
				cChargeTest2 = new cChargeTest();
				charge.TestList.Add(cChargeTest2);
			}
			cChargeTest2.TestDate = TestDatePicker.Value;
			cChargeTest2.Firearm = m_BatchTest.Firearm;
			cChargeTest2.Source = source;
			cChargeTest2.BarrelLength = m_BatchTest.Firearm.BarrelLength;
			cChargeTest2.Twist = m_BatchTest.Firearm.Twist;
			cChargeTest2.BestGroup = m_BatchTest.BestGroup;
			cChargeTest2.BestGroupRange = m_BatchTest.BestGroupRange;
			cChargeTest2.MuzzleVelocity = m_BatchTest.MuzzleVelocity;
			cChargeTest2.Pressure = m_BatchTest.Pressure;
			cChargeTest2.Notes = m_BatchTest.Notes;
			cChargeTest2.BatchTest = true;
			cChargeTest2.BatchID = m_BatchTest.Batch.BatchID;
		}
		while (m_BatchTest.TestShotList.Count > 0 && m_BatchTest.NumRounds < m_BatchTest.TestShotList.Count)
		{
			m_BatchTest.TestShotList.RemoveAt(m_BatchTest.TestShotList.Count - 1);
		}
	}

	public void OnRejectLoadClicked(object sender, EventArgs args)
	{
		RejectLoadRadioButton.Checked = !RejectLoadRadioButton.Checked;
		if (RejectLoadRadioButton.Checked)
		{
			FavoriteLoadRadioButton.Checked = false;
		}
		m_fChanged = true;
		UpdateButtons();
	}

	public void OnSuppressedClicked(object sender, EventArgs args)
	{
		SuppressedCheckBox.Checked = !SuppressedCheckBox.Checked;
		m_BatchTest.Suppressed = SuppressedCheckBox.Checked;
		m_fChanged = true;
		UpdateButtons();
	}

	public void OnTargetCalculatorClicked(object sender, EventArgs args)
	{
		cTargetCalculatorForm cTargetCalculatorForm2 = new cTargetCalculatorForm(m_DataFiles, m_BatchTest);
		if (cTargetCalculatorForm2.ShowDialog() == DialogResult.OK)
		{
			m_BatchTest.TestDate = cTargetCalculatorForm2.Target.Date;
			m_BatchTest.NumRounds = cTargetCalculatorForm2.Target.NumShots;
			m_BatchTest.BestGroup = cTargetCalculatorForm2.Target.GroupSize;
			m_BatchTest.BestGroupRange = cTargetCalculatorForm2.Target.Range;
			m_BatchTest.Location = cTargetCalculatorForm2.Target.Location;
			m_BatchTest.Firearm = cTargetCalculatorForm2.Target.Firearm;
			TestDatePicker.Value = m_BatchTest.TestDate;
			BestGroupTextBox.Value = m_BatchTest.BestGroup;
			BestGroupRangeTextBox.Value = (int)Math.Round(cDataFiles.StandardToMetric(m_BatchTest.BestGroupRange, cDataFiles.eDataType.Range), 0);
			NumShotsTextBox.Value = m_BatchTest.NumRounds;
			LocationTextBox.Value = m_BatchTest.Location;
			FirearmCombo.SelectedItem = m_BatchTest.Firearm;
			OnNumShotsTextChanged(sender, args);
		}
	}

	public void OnTemperatureChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.Temperature = (int)cDataFiles.MetricToStandard(TemperatureTextBox.Value, cDataFiles.eDataType.Temperature);
			SetStationData();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnWindDirectionChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.WindDirection = WindDirectionTextBox.Value;
			SetStationData();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnWindSpeedChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BatchTest.WindSpeed = (int)cDataFiles.MetricToStandard(WindSpeedTextBox.Value, cDataFiles.eDataType.Speed);
			SetStationData();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void PopulateBatchTestData()
	{
		m_fPopulating = true;
		cFirearm firearm = m_BatchTest.Firearm;
		if (firearm == null)
		{
			firearm = m_BatchTest.Batch.Firearm;
		}
		if (m_fViewOnly)
		{
			FirearmCombo.Items.Add(firearm);
			FirearmCombo.SelectedIndex = 0;
		}
		else
		{
			cControls.PopulateFirearmCombo(FirearmCombo, m_DataFiles, firearm, m_BatchTest.Batch.Load.Caliber, m_BatchTest.Batch.Load.FirearmType);
		}
		if (m_BatchTest.Firearm == null)
		{
			m_BatchTest.Firearm = (cFirearm)FirearmCombo.SelectedItem;
		}
		TestDatePicker.Value = m_BatchTest.TestDate;
		if (m_BatchTest.Firearm != null)
		{
			string text = "{0:F";
			text += $"{m_DataFiles.Preferences.FirearmDecimals:G0}";
			text += "} {1}";
			BarrelLengthLabel.Text = string.Format(text, m_BatchTest.Firearm.BarrelLength, cDataFiles.MetricString(cDataFiles.eDataType.Firearm));
			text = "1 in {0:F";
			text += $"{m_DataFiles.Preferences.FirearmDecimals:G0}";
			text += "} {1}";
			TwistLabel.Text = string.Format(text, m_BatchTest.Firearm.Twist, cDataFiles.MetricString(cDataFiles.eDataType.Firearm));
		}
		else
		{
			BarrelLengthLabel.Text = "";
			TwistLabel.Text = "";
		}
		SuppressedCheckBox.Checked = m_BatchTest.Suppressed;
		LocationTextBox.Value = m_BatchTest.Location;
		cDataFiles.SetMetricLabel(TemperatureMeasurementLabel, cDataFiles.eDataType.Temperature);
		TemperatureTextBox.Value = (int)cDataFiles.StandardToMetric(m_BatchTest.Temperature, cDataFiles.eDataType.Temperature);
		cDataFiles.SetMetricLabel(PressureMeasurementLabel, cDataFiles.eDataType.Pressure);
		PressureTextBox.Value = cDataFiles.StandardToMetric(m_BatchTest.BarometricPressure, cDataFiles.eDataType.Pressure);
		cDataFiles.SetMetricLabel(AltitudeMeasurementLabel, cDataFiles.eDataType.Altitude);
		AltitudeTextBox.Value = (int)cDataFiles.StandardToMetric(m_BatchTest.Altitude, cDataFiles.eDataType.Altitude);
		HumidityTextBox.Value = (int)(m_BatchTest.Humidity * 100.0);
		cDataFiles.SetMetricLabel(WindSpeedMeasurementLabel, cDataFiles.eDataType.Speed);
		WindSpeedTextBox.Value = (int)cDataFiles.StandardToMetric(m_BatchTest.WindSpeed, cDataFiles.eDataType.Speed);
		WindDirectionTextBox.Value = m_BatchTest.WindDirection;
		SetStationData();
		NumShotsTextBox.Value = m_BatchTest.NumRounds;
		BestGroupTextBox.Value = cDataFiles.StandardToMetric(m_BatchTest.BestGroup, cDataFiles.eDataType.GroupSize);
		BestGroupRangeTextBox.Value = (int)cDataFiles.StandardToMetric(m_BatchTest.BestGroupRange, cDataFiles.eDataType.Range);
		BestGroupDistanceLabel.Text = cDataFiles.MetricString(cDataFiles.eDataType.GroupSize);
		BestGroupRangeDistanceLabel.Text = cDataFiles.MetricString(cDataFiles.eDataType.Range);
		BestGroupDistanceLabel.Text = (m_DataFiles.Preferences.MetricGroups ? "cm" : "in");
		BestGroupRangeDistanceLabel.Text = (m_DataFiles.Preferences.MetricRanges ? "m" : "yds");
		FavoriteLoadRadioButton.Checked = false;
		if (m_BatchTest.Batch != null && m_BatchTest.Batch.Load != null)
		{
			foreach (cCharge charge in m_BatchTest.Batch.Load.ChargeList)
			{
				if (charge.PowderWeight == m_BatchTest.Batch.PowderWeight)
				{
					FavoriteLoadRadioButton.Checked = charge.Favorite;
					RejectLoadRadioButton.Checked = charge.Reject;
					break;
				}
			}
		}
		NotesTextBox.Text = m_BatchTest.Notes;
		m_fPopulating = false;
	}

	public void PopulateShotList()
	{
		int num = 1;
		int value = NumShotsTextBox.Value;
		ShotListView.Items.Clear();
		foreach (cTestShot testShot in m_BatchTest.TestShotList)
		{
			if (num > value)
			{
				break;
			}
			ListViewItem listViewItem = new ListViewItem($"{num++:N0}");
			listViewItem.Tag = testShot;
			listViewItem.SubItems.Add($"{cDataFiles.StandardToMetric(testShot.MuzzleVelocity, cDataFiles.eDataType.Velocity):N0}");
			listViewItem.SubItems.Add($"{cDataFiles.StandardToMetric(testShot.Pressure, cDataFiles.eDataType.Pressure):N0}");
			listViewItem.SubItems.Add(testShot.Misfire ? "Y" : "N");
			listViewItem.SubItems.Add(testShot.Squib ? "Y" : "N");
			ShotListView.Items.Add(listViewItem);
		}
		RefreshVelocityBoxes();
	}

	private void InitializeVelocityEditor()
	{
		foreach (Control control in groupBox2.Controls)
		{
			if (control is Label && control.Text == "Notes:")
			{
				control.Location = new Point(10, 124);
			}
		}
		NotesTextBox.Location = new Point(10, 140);
		NotesTextBox.Size = new Size(250, 92);
		MeanVelocityLabel = new Label { Text = "Mean (" + cDataFiles.MetricString(cDataFiles.eDataType.Velocity) + "):", AutoSize = true, Font = new Font("Microsoft Sans Serif", 7.8f), ForeColor = SystemColors.ControlText, Location = new Point(9, 101) };
		StdDevLabel = new Label { Text = "SD:", AutoSize = true, Font = new Font("Microsoft Sans Serif", 7.8f), ForeColor = SystemColors.ControlText, Location = new Point(122, 101) };
		ExtremeSpreadLabel = new Label { Text = "ES:", AutoSize = true, Font = new Font("Microsoft Sans Serif", 7.8f), ForeColor = SystemColors.ControlText, Location = new Point(190, 101) };
		VelocityUnitLabel = new Label { Text = cDataFiles.MetricString(cDataFiles.eDataType.Velocity), AutoSize = true, Font = new Font("Microsoft Sans Serif", 7.8f), ForeColor = SystemColors.ControlText, Location = new Point(226, 101) };
		MeanVelocityTextBox = new cIntegerValueTextBox { Font = new Font("Microsoft Sans Serif", 8.25f), Location = new Point(76, 97), Size = new Size(42, 20), MaxLength = 4, MinValue = 0, MaxValue = 9999, Required = false, TabIndex = 6 };
		StdDevTextBox = new cDoubleValueTextBox { Font = new Font("Microsoft Sans Serif", 8.25f), Location = new Point(146, 97), Size = new Size(40, 20), MaxLength = 5, MinValue = 0.0, MaxValue = 9999.0, NumDecimals = 1, ZeroAllowed = true, TabIndex = 7 };
		ExtremeSpreadTextBox = new cIntegerValueTextBox { Font = new Font("Microsoft Sans Serif", 8.25f), Location = new Point(214, 97), Size = new Size(42, 20), MaxLength = 4, MinValue = 0, MaxValue = 9999, Required = false, TabIndex = 8 };
		MeanVelocityTextBox.ToolTip = "Average muzzle velocity. Calculated from the shot data if velocities were entered there.";
		StdDevTextBox.ToolTip = "Standard deviation of muzzle velocity. Calculated from the shot data if velocities were entered there.";
		ExtremeSpreadTextBox.ToolTip = "Extreme spread (highest minus lowest velocity). Calculated from the shot data if velocities were entered there.";
		groupBox2.Controls.Add(MeanVelocityLabel);
		groupBox2.Controls.Add(MeanVelocityTextBox);
		groupBox2.Controls.Add(StdDevLabel);
		groupBox2.Controls.Add(StdDevTextBox);
		groupBox2.Controls.Add(ExtremeSpreadLabel);
		groupBox2.Controls.Add(ExtremeSpreadTextBox);
		if (!m_fViewOnly && !m_BatchTest.Batch.Archived)
		{
			MeanVelocityTextBox.TextChanged += OnManualVelocityChanged;
			StdDevTextBox.TextChanged += OnManualVelocityChanged;
			ExtremeSpreadTextBox.TextChanged += OnManualVelocityChanged;
		}
	}

	private void OnManualVelocityChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating && !m_fRefreshingVelocity)
		{
			m_BatchTest.ManualMeanVelocity = (int)cDataFiles.MetricToStandard(MeanVelocityTextBox.Value, cDataFiles.eDataType.Velocity);
			m_BatchTest.ManualStdDev = cDataFiles.MetricToStandard(StdDevTextBox.Value, cDataFiles.eDataType.Velocity);
			m_BatchTest.ManualExtremeSpread = (int)cDataFiles.MetricToStandard(ExtremeSpreadTextBox.Value, cDataFiles.eDataType.Velocity);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void RefreshVelocityBoxes()
	{
		if (MeanVelocityTextBox == null)
		{
			return;
		}
		m_fRefreshingVelocity = true;
		bool flag = m_BatchTest.HasShotVelocities;
		bool flag2 = !m_fViewOnly && !m_BatchTest.Batch.Archived && !flag;
		MeanVelocityTextBox.Value = (int)Math.Round(cDataFiles.StandardToMetric(flag ? m_BatchTest.MuzzleVelocity : m_BatchTest.ManualMeanVelocity, cDataFiles.eDataType.Velocity));
		StdDevTextBox.Value = Math.Round(cDataFiles.StandardToMetric(flag ? m_BatchTest.StdDev : m_BatchTest.ManualStdDev, cDataFiles.eDataType.Velocity), 1);
		ExtremeSpreadTextBox.Value = (int)Math.Round(cDataFiles.StandardToMetric(flag ? m_BatchTest.ExtremeSpread : m_BatchTest.ManualExtremeSpread, cDataFiles.eDataType.Velocity));
		MeanVelocityTextBox.ReadOnly = !flag2;
		StdDevTextBox.ReadOnly = !flag2;
		ExtremeSpreadTextBox.ReadOnly = !flag2;
		m_fRefreshingVelocity = false;
	}

	private Label MeanVelocityLabel;

	private Label StdDevLabel;

	private Label ExtremeSpreadLabel;

	private Label VelocityUnitLabel;

	private cIntegerValueTextBox MeanVelocityTextBox;

	private cDoubleValueTextBox StdDevTextBox;

	private cIntegerValueTextBox ExtremeSpreadTextBox;

	private bool m_fRefreshingVelocity;

	private void SetInputParameters()
	{
		cDataFiles.SetInputParameters(BestGroupTextBox, cDataFiles.eDataType.GroupSize);
		cDataFiles.SetInputParameters(PressureTextBox, cDataFiles.eDataType.Pressure);
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_FirearmComboToolTip.ShowAlways = true;
			m_FirearmComboToolTip.RemoveAll();
			m_FirearmComboToolTip.SetToolTip(FirearmCombo, "Select the firearm used for this test.");
			LocationTextBox.ToolTip = "The location where this test was performed (name of range, my backyard, etc.).";
			NumShotsTextBox.ToolTip = "Enter the number of shots fired for this test.";
			BestGroupTextBox.ToolTip = "Enter the best group size achieved for this test.";
			BestGroupRangeTextBox.ToolTip = "The range at which the best group was achieved.";
			m_TargetCalculatorToolTip.ShowAlways = true;
			m_TargetCalculatorToolTip.RemoveAll();
			m_TargetCalculatorToolTip.SetToolTip(TargetCalculatorButton, "Click to open the target calculator for precise measurement of group sizes.");
			m_FavoriteLoadToolTip.ShowAlways = true;
			m_FavoriteLoadToolTip.RemoveAll();
			m_FavoriteLoadToolTip.SetToolTip(FavoriteLoadRadioButton, "Check if this is one of your favorite loads.");
			m_RejectLoadToolTip.ShowAlways = true;
			m_RejectLoadToolTip.RemoveAll();
			m_RejectLoadToolTip.SetToolTip(RejectLoadRadioButton, "Check if this load should go to the reject pile.");
			m_NotesToolTip.ShowAlways = true;
			m_NotesToolTip.RemoveAll();
			m_NotesToolTip.SetToolTip(NotesTextBox, "Enter any notes you may have regarding this batch and/or load.");
			m_ShotListToolTip.ShowAlways = true;
			m_ShotListToolTip.RemoveAll();
			m_ShotListToolTip.SetToolTip(ShotListView, "A list of the shots fired for this test.");
			m_EditShotsToolTip.ShowAlways = true;
			m_EditShotsToolTip.RemoveAll();
			m_EditShotsToolTip.SetToolTip(EditShotsButton, "Click to edit/view the shots fired for this test.");
			m_BatchTestOKButtonToolTip.ShowAlways = true;
			m_BatchTestOKButtonToolTip.RemoveAll();
			m_BatchTestOKButtonToolTip.SetToolTip(BatchTestOKButton, "Click to add or update the batch test with the above data.");
			m_BatchTestCancelButtonToolTip.ShowAlways = true;
			m_BatchTestCancelButtonToolTip.RemoveAll();
			m_BatchTestCancelButtonToolTip.SetToolTip(BatchTestCancelButton, "Click to cancel changes and return to the main window.");
		}
	}

	private void SetStationData()
	{
		HeadwindLabel.Text = $"{cDataFiles.StandardToMetric(m_BatchTest.HeadWind, cDataFiles.eDataType.Speed):F1} {cDataFiles.MetricString(cDataFiles.eDataType.Speed)}";
		CrosswindLabel.Text = $"{cDataFiles.StandardToMetric(m_BatchTest.CrossWind, cDataFiles.eDataType.Speed):F1} {cDataFiles.MetricString(cDataFiles.eDataType.Speed)}";
		DensityAltitudeLabel.Text = $"{cDataFiles.StandardToMetric(m_BatchTest.DensityAltitude, cDataFiles.eDataType.Altitude):G0} {cDataFiles.MetricString(cDataFiles.eDataType.Altitude)}";
		StationPressureLabel.Text = $"{cDataFiles.StandardToMetric(m_BatchTest.StationPressure, cDataFiles.eDataType.Pressure):F2} {cDataFiles.MetricString(cDataFiles.eDataType.Pressure)}";
	}

	private void UpdateButtons()
	{
		if (m_fInitialized)
		{
			bool enabled = m_fChanged;
			int value = NumShotsTextBox.Value;
			if (m_BatchTest.TestDate < m_BatchTest.Batch.DateLoaded)
			{
				TestDatePicker.DateBackColor = Color.LightPink;
				BadDateLabel.Visible = true;
				enabled = false;
			}
			else
			{
				TestDatePicker.DateBackColor = Control.DefaultBackColor;
				BadDateLabel.Visible = false;
			}
			string text = "Enter the number of shots fired for this test.";
			if (value < 0 || m_BatchTest.Batch == null || value > m_BatchTest.Batch.NumRounds)
			{
				enabled = false;
				text += $"\n\nValue must be between zero (0) and {m_BatchTest.Batch.NumRounds}, inclusive.";
				NumShotsTextBox.BackColor = Color.LightPink;
			}
			else
			{
				NumShotsTextBox.BackColor = SystemColors.Window;
			}
			if (m_DataFiles.Preferences.ToolTips)
			{
				m_NumTestShotsToolTip.SetToolTip(NumShotsTextBox, text);
			}
			text = "Enter the best group size achieved for this test.";
			BestGroupTextBox.BackColor = SystemColors.Window;
			if (m_DataFiles.Preferences.ToolTips)
			{
				m_BestGroupToolTip.SetToolTip(BestGroupTextBox, text);
			}
			text = "The range at which the best group was achieved.";
			BestGroupRangeTextBox.BackColor = SystemColors.Window;
			if (m_DataFiles.Preferences.ToolTips)
			{
				m_BestGroupRangeToolTip.SetToolTip(BestGroupRangeTextBox, text);
			}
			text = "A list of the shots fired for this test.";
			ShotListView.BackColor = SystemColors.Window;
			EditShotsButton.Enabled = value > 0 && value == ShotListView.Items.Count;
			if (m_DataFiles.Preferences.ToolTips)
			{
				m_ShotListToolTip.SetToolTip(ShotListView, text);
			}
			BatchTestOKButton.Enabled = enabled;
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
		this.BestGroupDistanceLabel = new System.Windows.Forms.Label();
		this.BestGroupRangeDistanceLabel = new System.Windows.Forms.Label();
		this.BatchDataGroupBox = new System.Windows.Forms.GroupBox();
		this.FirearmTypeLabel = new System.Windows.Forms.Label();
		this.BatchIDLabel = new System.Windows.Forms.Label();
		this.CaliberLabel = new System.Windows.Forms.Label();
		this.NumRoundsLabel = new System.Windows.Forms.Label();
		this.ChargeLabel = new System.Windows.Forms.Label();
		this.LoadLabel = new System.Windows.Forms.Label();
		this.DateLoadedLabel = new System.Windows.Forms.Label();
		this.BatchTestOKButton = new System.Windows.Forms.Button();
		this.BatchTestCancelButton = new System.Windows.Forms.Button();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.TargetCalculatorButton = new System.Windows.Forms.Button();
		this.label28 = new System.Windows.Forms.Label();
		this.BestGroupTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BestGroupRangeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.NumShotsTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.RejectLoadRadioButton = new System.Windows.Forms.RadioButton();
		this.NotesTextBox = new System.Windows.Forms.TextBox();
		this.FavoriteLoadRadioButton = new System.Windows.Forms.RadioButton();
		this.EditShotsButton = new System.Windows.Forms.Button();
		this.ShotListView = new System.Windows.Forms.ListView();
		this.ShotHeader = new System.Windows.Forms.ColumnHeader();
		this.MuzzleVelHeader = new System.Windows.Forms.ColumnHeader();
		this.PressureHeader = new System.Windows.Forms.ColumnHeader();
		this.MFHeader = new System.Windows.Forms.ColumnHeader();
		this.SQHeader = new System.Windows.Forms.ColumnHeader();
		this.BadDateLabel = new System.Windows.Forms.Label();
		this.TestDatePicker = new CommonLib.Controls.cDateTimePicker();
		this.LocationTextBox = new CommonLib.Controls.cTextBox();
		this.TwistLabel = new System.Windows.Forms.Label();
		this.BarrelLengthLabel = new System.Windows.Forms.Label();
		this.FirearmCombo = new System.Windows.Forms.ComboBox();
		this.BatchTestDeleteButton = new System.Windows.Forms.Button();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.label27 = new System.Windows.Forms.Label();
		this.CrosswindLabel = new System.Windows.Forms.Label();
		this.label13 = new System.Windows.Forms.Label();
		this.HeadwindLabel = new System.Windows.Forms.Label();
		this.WindSpeedMeasurementLabel = new System.Windows.Forms.Label();
		this.label23 = new System.Windows.Forms.Label();
		this.WindSpeedTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.label24 = new System.Windows.Forms.Label();
		this.WindDirectionTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.label26 = new System.Windows.Forms.Label();
		this.SuppressedCheckBox = new System.Windows.Forms.CheckBox();
		this.label21 = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.StationPressureLabel = new System.Windows.Forms.Label();
		this.TemperatureMeasurementLabel = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.TemperatureTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.DensityAltitudeLabel = new System.Windows.Forms.Label();
		this.label15 = new System.Windows.Forms.Label();
		this.HumidityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.AltitudeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.label22 = new System.Windows.Forms.Label();
		this.AltitudeMeasurementLabel = new System.Windows.Forms.Label();
		this.PressureMeasurementLabel = new System.Windows.Forms.Label();
		this.label25 = new System.Windows.Forms.Label();
		this.label19 = new System.Windows.Forms.Label();
		this.PressureTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label7 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label8 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label9 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label10 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label11 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label12 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label13 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label14 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label15 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label16 = new System.Windows.Forms.Label();
		this.BatchDataGroupBox.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(46, 24);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label1";
		label.Size = new System.Drawing.Size(38, 13);
		label.TabIndex = 0;
		label.Text = "Batch:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(238, 24);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(72, 13);
		label2.TabIndex = 2;
		label2.Text = "Date Loaded:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(266, 49);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label16";
		label3.Size = new System.Drawing.Size(42, 13);
		label3.TabIndex = 25;
		label3.Text = "Caliber:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(135, 98);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "ChargeMeasurementLabel";
		label4.Size = new System.Drawing.Size(16, 13);
		label4.TabIndex = 24;
		label4.Text = "gr";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(13, 49);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label9";
		label5.Size = new System.Drawing.Size(71, 13);
		label5.TabIndex = 21;
		label5.Text = "Firearm Type:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(199, 98);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(111, 13);
		label6.TabIndex = 8;
		label6.Text = "Num Rounds Loaded:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(40, 98);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label4";
		label7.Size = new System.Drawing.Size(44, 13);
		label7.TabIndex = 6;
		label7.Text = "Charge:";
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.ForeColor = System.Drawing.SystemColors.ControlText;
		label8.Location = new System.Drawing.Point(50, 74);
		label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Name = "label5";
		label8.Size = new System.Drawing.Size(34, 13);
		label8.TabIndex = 4;
		label8.Text = "Load:";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.ForeColor = System.Drawing.SystemColors.ControlText;
		label9.Location = new System.Drawing.Point(398, 50);
		label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label9.Name = "label12";
		label9.Size = new System.Drawing.Size(35, 13);
		label9.TabIndex = 18;
		label9.Text = "Twist:";
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label10.ForeColor = System.Drawing.SystemColors.ControlText;
		label10.Location = new System.Drawing.Point(249, 25);
		label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label10.Name = "label8";
		label10.Size = new System.Drawing.Size(44, 13);
		label10.TabIndex = 17;
		label10.Text = "Firearm:";
		label11.AutoSize = true;
		label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label11.ForeColor = System.Drawing.SystemColors.ControlText;
		label11.Location = new System.Drawing.Point(243, 50);
		label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label11.Name = "label10";
		label11.Size = new System.Drawing.Size(73, 13);
		label11.TabIndex = 10;
		label11.Text = "Barrel Length:";
		label12.AutoSize = true;
		label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label12.ForeColor = System.Drawing.SystemColors.ControlText;
		label12.Location = new System.Drawing.Point(21, 50);
		label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label12.Name = "label3";
		label12.Size = new System.Drawing.Size(63, 13);
		label12.TabIndex = 12;
		label12.Text = "Best Group:";
		label13.AutoSize = true;
		label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label13.ForeColor = System.Drawing.SystemColors.ControlText;
		label13.Location = new System.Drawing.Point(22, 25);
		label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label13.Name = "label7";
		label13.Size = new System.Drawing.Size(62, 13);
		label13.TabIndex = 10;
		label13.Text = "Num Shots:";
		label14.AutoSize = true;
		label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label14.ForeColor = System.Drawing.SystemColors.ControlText;
		label14.Location = new System.Drawing.Point(10, 100);
		label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label14.Name = "label17";
		label14.Size = new System.Drawing.Size(38, 13);
		label14.TabIndex = 25;
		label14.Text = "Notes:";
		label15.AutoSize = true;
		label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label15.ForeColor = System.Drawing.SystemColors.ControlText;
		label15.Location = new System.Drawing.Point(4, 25);
		label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label15.Name = "label18";
		label15.Size = new System.Drawing.Size(57, 13);
		label15.TabIndex = 27;
		label15.Text = "Test Date:";
		label16.AutoSize = true;
		label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label16.ForeColor = System.Drawing.SystemColors.ControlText;
		label16.Location = new System.Drawing.Point(11, 50);
		label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label16.Name = "label11";
		label16.Size = new System.Drawing.Size(51, 13);
		label16.TabIndex = 28;
		label16.Text = "Location:";
		this.BestGroupDistanceLabel.AutoSize = true;
		this.BestGroupDistanceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BestGroupDistanceLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BestGroupDistanceLabel.Location = new System.Drawing.Point(140, 50);
		this.BestGroupDistanceLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BestGroupDistanceLabel.Name = "BestGroupDistanceLabel";
		this.BestGroupDistanceLabel.Size = new System.Drawing.Size(18, 13);
		this.BestGroupDistanceLabel.TabIndex = 20;
		this.BestGroupDistanceLabel.Text = "in.";
		this.BestGroupRangeDistanceLabel.AutoSize = true;
		this.BestGroupRangeDistanceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BestGroupRangeDistanceLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BestGroupRangeDistanceLabel.Location = new System.Drawing.Point(222, 25);
		this.BestGroupRangeDistanceLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BestGroupRangeDistanceLabel.Name = "BestGroupRangeDistanceLabel";
		this.BestGroupRangeDistanceLabel.Size = new System.Drawing.Size(32, 13);
		this.BestGroupRangeDistanceLabel.TabIndex = 23;
		this.BestGroupRangeDistanceLabel.Text = "yards";
		this.BatchDataGroupBox.Controls.Add(this.FirearmTypeLabel);
		this.BatchDataGroupBox.Controls.Add(this.BatchIDLabel);
		this.BatchDataGroupBox.Controls.Add(this.CaliberLabel);
		this.BatchDataGroupBox.Controls.Add(label3);
		this.BatchDataGroupBox.Controls.Add(label4);
		this.BatchDataGroupBox.Controls.Add(label5);
		this.BatchDataGroupBox.Controls.Add(this.NumRoundsLabel);
		this.BatchDataGroupBox.Controls.Add(label6);
		this.BatchDataGroupBox.Controls.Add(this.ChargeLabel);
		this.BatchDataGroupBox.Controls.Add(label7);
		this.BatchDataGroupBox.Controls.Add(this.LoadLabel);
		this.BatchDataGroupBox.Controls.Add(label8);
		this.BatchDataGroupBox.Controls.Add(this.DateLoadedLabel);
		this.BatchDataGroupBox.Controls.Add(label);
		this.BatchDataGroupBox.Controls.Add(label2);
		this.BatchDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.BatchDataGroupBox.Location = new System.Drawing.Point(10, 10);
		this.BatchDataGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.BatchDataGroupBox.Name = "BatchDataGroupBox";
		this.BatchDataGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.BatchDataGroupBox.Size = new System.Drawing.Size(647, 127);
		this.BatchDataGroupBox.TabIndex = 0;
		this.BatchDataGroupBox.TabStop = false;
		this.BatchDataGroupBox.Text = "Batch Data";
		this.FirearmTypeLabel.AutoSize = true;
		this.FirearmTypeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmTypeLabel.Location = new System.Drawing.Point(88, 49);
		this.FirearmTypeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmTypeLabel.Name = "FirearmTypeLabel";
		this.FirearmTypeLabel.Size = new System.Drawing.Size(80, 13);
		this.FirearmTypeLabel.TabIndex = 28;
		this.FirearmTypeLabel.Text = "Firearm Type";
		this.BatchIDLabel.AutoSize = true;
		this.BatchIDLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchIDLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BatchIDLabel.Location = new System.Drawing.Point(88, 24);
		this.BatchIDLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BatchIDLabel.Name = "BatchIDLabel";
		this.BatchIDLabel.Size = new System.Drawing.Size(57, 13);
		this.BatchIDLabel.TabIndex = 27;
		this.BatchIDLabel.Text = "Batch ID";
		this.CaliberLabel.AutoSize = true;
		this.CaliberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CaliberLabel.Location = new System.Drawing.Point(312, 49);
		this.CaliberLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CaliberLabel.Name = "CaliberLabel";
		this.CaliberLabel.Size = new System.Drawing.Size(46, 13);
		this.CaliberLabel.TabIndex = 26;
		this.CaliberLabel.Text = "Caliber";
		this.NumRoundsLabel.AutoSize = true;
		this.NumRoundsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.NumRoundsLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NumRoundsLabel.Location = new System.Drawing.Point(313, 98);
		this.NumRoundsLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.NumRoundsLabel.Name = "NumRoundsLabel";
		this.NumRoundsLabel.Size = new System.Drawing.Size(106, 13);
		this.NumRoundsLabel.TabIndex = 9;
		this.NumRoundsLabel.Text = "NumRoundsLabel";
		this.ChargeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ChargeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ChargeLabel.Location = new System.Drawing.Point(88, 98);
		this.ChargeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ChargeLabel.Name = "ChargeLabel";
		this.ChargeLabel.Size = new System.Drawing.Size(42, 14);
		this.ChargeLabel.TabIndex = 7;
		this.ChargeLabel.Text = "ChargeLabel";
		this.ChargeLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.LoadLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadLabel.Location = new System.Drawing.Point(88, 73);
		this.LoadLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LoadLabel.Name = "LoadLabel";
		this.LoadLabel.Size = new System.Drawing.Size(546, 14);
		this.LoadLabel.TabIndex = 5;
		this.LoadLabel.Text = "LoadLabel";
		this.LoadLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.DateLoadedLabel.AutoSize = true;
		this.DateLoadedLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DateLoadedLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DateLoadedLabel.Location = new System.Drawing.Point(312, 24);
		this.DateLoadedLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.DateLoadedLabel.Name = "DateLoadedLabel";
		this.DateLoadedLabel.Size = new System.Drawing.Size(107, 13);
		this.DateLoadedLabel.TabIndex = 3;
		this.DateLoadedLabel.Text = "DateLoadedLabel";
		this.BatchTestOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.BatchTestOKButton.Location = new System.Drawing.Point(218, 563);
		this.BatchTestOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.BatchTestOKButton.Name = "BatchTestOKButton";
		this.BatchTestOKButton.Size = new System.Drawing.Size(56, 19);
		this.BatchTestOKButton.TabIndex = 3;
		this.BatchTestOKButton.Text = "OK";
		this.BatchTestOKButton.UseVisualStyleBackColor = true;
		this.BatchTestCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.BatchTestCancelButton.Location = new System.Drawing.Point(396, 563);
		this.BatchTestCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.BatchTestCancelButton.Name = "BatchTestCancelButton";
		this.BatchTestCancelButton.Size = new System.Drawing.Size(56, 19);
		this.BatchTestCancelButton.TabIndex = 5;
		this.BatchTestCancelButton.Text = "Cancel";
		this.BatchTestCancelButton.UseVisualStyleBackColor = true;
		this.groupBox2.Controls.Add(this.TargetCalculatorButton);
		this.groupBox2.Controls.Add(this.label28);
		this.groupBox2.Controls.Add(this.BestGroupTextBox);
		this.groupBox2.Controls.Add(this.BestGroupRangeTextBox);
		this.groupBox2.Controls.Add(this.NumShotsTextBox);
		this.groupBox2.Controls.Add(this.RejectLoadRadioButton);
		this.groupBox2.Controls.Add(label14);
		this.groupBox2.Controls.Add(this.NotesTextBox);
		this.groupBox2.Controls.Add(this.BestGroupRangeDistanceLabel);
		this.groupBox2.Controls.Add(this.FavoriteLoadRadioButton);
		this.groupBox2.Controls.Add(this.BestGroupDistanceLabel);
		this.groupBox2.Controls.Add(this.EditShotsButton);
		this.groupBox2.Controls.Add(this.ShotListView);
		this.groupBox2.Controls.Add(label12);
		this.groupBox2.Controls.Add(label13);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(10, 300);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox2.Size = new System.Drawing.Size(647, 246);
		this.groupBox2.TabIndex = 2;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Test Data";
		this.TargetCalculatorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TargetCalculatorButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TargetCalculatorButton.Location = new System.Drawing.Point(175, 50);
		this.TargetCalculatorButton.Name = "TargetCalculatorButton";
		this.TargetCalculatorButton.Size = new System.Drawing.Size(75, 42);
		this.TargetCalculatorButton.TabIndex = 5;
		this.TargetCalculatorButton.Text = "Target Calculator";
		this.TargetCalculatorButton.UseVisualStyleBackColor = true;
		this.label28.AutoSize = true;
		this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label28.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label28.Location = new System.Drawing.Point(142, 25);
		this.label28.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label28.Name = "label28";
		this.label28.Size = new System.Drawing.Size(16, 13);
		this.label28.TabIndex = 26;
		this.label28.Text = "at";
		this.BestGroupTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BestGroupTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BestGroupTextBox.Location = new System.Drawing.Point(93, 47);
		this.BestGroupTextBox.MaxLength = 7;
		this.BestGroupTextBox.MaxValue = 0.0;
		this.BestGroupTextBox.MinValue = 0.0;
		this.BestGroupTextBox.Name = "BestGroupTextBox";
		this.BestGroupTextBox.NumDecimals = 3;
		this.BestGroupTextBox.Size = new System.Drawing.Size(42, 20);
		this.BestGroupTextBox.TabIndex = 2;
		this.BestGroupTextBox.Text = "0.000";
		this.BestGroupTextBox.ToolTip = "";
		this.BestGroupTextBox.Value = 0.0;
		this.BestGroupTextBox.ZeroAllowed = true;
		this.BestGroupRangeTextBox.BackColor = System.Drawing.Color.LightPink;
		this.BestGroupRangeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BestGroupRangeTextBox.Location = new System.Drawing.Point(175, 22);
		this.BestGroupRangeTextBox.MaxLength = 4;
		this.BestGroupRangeTextBox.MaxValue = 5000;
		this.BestGroupRangeTextBox.MinValue = 0;
		this.BestGroupRangeTextBox.Name = "BestGroupRangeTextBox";
		this.BestGroupRangeTextBox.Required = false;
		this.BestGroupRangeTextBox.Size = new System.Drawing.Size(42, 20);
		this.BestGroupRangeTextBox.TabIndex = 1;
		this.BestGroupRangeTextBox.Text = "0";
		this.BestGroupRangeTextBox.ToolTip = "";
		this.BestGroupRangeTextBox.Value = 0;
		this.NumShotsTextBox.BackColor = System.Drawing.Color.LightPink;
		this.NumShotsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NumShotsTextBox.Location = new System.Drawing.Point(93, 22);
		this.NumShotsTextBox.MaxLength = 2;
		this.NumShotsTextBox.MaxValue = 99;
		this.NumShotsTextBox.MinValue = 0;
		this.NumShotsTextBox.Name = "NumShotsTextBox";
		this.NumShotsTextBox.Required = false;
		this.NumShotsTextBox.Size = new System.Drawing.Size(38, 20);
		this.NumShotsTextBox.TabIndex = 0;
		this.NumShotsTextBox.Text = "0";
		this.NumShotsTextBox.ToolTip = "";
		this.NumShotsTextBox.Value = 0;
		this.RejectLoadRadioButton.AutoCheck = false;
		this.RejectLoadRadioButton.AutoSize = true;
		this.RejectLoadRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.RejectLoadRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RejectLoadRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RejectLoadRadioButton.Location = new System.Drawing.Point(109, 75);
		this.RejectLoadRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.RejectLoadRadioButton.Name = "RejectLoadRadioButton";
		this.RejectLoadRadioButton.Size = new System.Drawing.Size(59, 17);
		this.RejectLoadRadioButton.TabIndex = 4;
		this.RejectLoadRadioButton.TabStop = true;
		this.RejectLoadRadioButton.Text = "Reject:";
		this.RejectLoadRadioButton.UseVisualStyleBackColor = true;
		this.NotesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NotesTextBox.Location = new System.Drawing.Point(10, 115);
		this.NotesTextBox.Margin = new System.Windows.Forms.Padding(2);
		this.NotesTextBox.MaxLength = 1000;
		this.NotesTextBox.Multiline = true;
		this.NotesTextBox.Name = "NotesTextBox";
		this.NotesTextBox.Size = new System.Drawing.Size(250, 117);
		this.NotesTextBox.TabIndex = 6;
		this.FavoriteLoadRadioButton.AutoCheck = false;
		this.FavoriteLoadRadioButton.AutoSize = true;
		this.FavoriteLoadRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.FavoriteLoadRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FavoriteLoadRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FavoriteLoadRadioButton.Location = new System.Drawing.Point(9, 75);
		this.FavoriteLoadRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.FavoriteLoadRadioButton.Name = "FavoriteLoadRadioButton";
		this.FavoriteLoadRadioButton.Size = new System.Drawing.Size(93, 17);
		this.FavoriteLoadRadioButton.TabIndex = 3;
		this.FavoriteLoadRadioButton.TabStop = true;
		this.FavoriteLoadRadioButton.Text = "Favorite Load:";
		this.FavoriteLoadRadioButton.UseVisualStyleBackColor = true;
		this.EditShotsButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditShotsButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditShotsButton.Location = new System.Drawing.Point(408, 213);
		this.EditShotsButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditShotsButton.Name = "EditShotsButton";
		this.EditShotsButton.Size = new System.Drawing.Size(89, 19);
		this.EditShotsButton.TabIndex = 8;
		this.EditShotsButton.Text = "&Shot Data";
		this.EditShotsButton.UseVisualStyleBackColor = true;
		this.ShotListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[5] { this.ShotHeader, this.MuzzleVelHeader, this.PressureHeader, this.MFHeader, this.SQHeader });
		this.ShotListView.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotListView.Location = new System.Drawing.Point(273, 21);
		this.ShotListView.Margin = new System.Windows.Forms.Padding(2);
		this.ShotListView.Name = "ShotListView";
		this.ShotListView.Size = new System.Drawing.Size(361, 184);
		this.ShotListView.TabIndex = 7;
		this.ShotListView.UseCompatibleStateImageBehavior = false;
		this.ShotListView.View = System.Windows.Forms.View.Details;
		this.ShotHeader.Text = "Shot";
		this.MuzzleVelHeader.Text = "Muzzle Velocity";
		this.MuzzleVelHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.MuzzleVelHeader.Width = 110;
		this.PressureHeader.Text = "Pressure";
		this.PressureHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PressureHeader.Width = 100;
		this.MFHeader.Text = "MF";
		this.MFHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.MFHeader.Width = 40;
		this.SQHeader.Text = "SQ";
		this.SQHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.SQHeader.Width = 40;
		this.BadDateLabel.AutoSize = true;
		this.BadDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BadDateLabel.ForeColor = System.Drawing.Color.Red;
		this.BadDateLabel.Location = new System.Drawing.Point(157, 25);
		this.BadDateLabel.Name = "BadDateLabel";
		this.BadDateLabel.Size = new System.Drawing.Size(49, 13);
		this.BadDateLabel.TabIndex = 30;
		this.BadDateLabel.Text = "Invalid!";
		this.TestDatePicker.BackColor = System.Drawing.SystemColors.Window;
		this.TestDatePicker.DateBackColor = System.Drawing.SystemColors.Window;
		this.TestDatePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TestDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.TestDatePicker.Location = new System.Drawing.Point(66, 22);
		this.TestDatePicker.Name = "TestDatePicker";
		this.TestDatePicker.Size = new System.Drawing.Size(85, 20);
		this.TestDatePicker.TabIndex = 0;
		this.LocationTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.LocationTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LocationTextBox.Location = new System.Drawing.Point(66, 47);
		this.LocationTextBox.MaxLength = 60;
		this.LocationTextBox.Name = "LocationTextBox";
		this.LocationTextBox.Required = false;
		this.LocationTextBox.Size = new System.Drawing.Size(166, 20);
		this.LocationTextBox.TabIndex = 2;
		this.LocationTextBox.ToolTip = "";
		this.LocationTextBox.ValidChars = "";
		this.LocationTextBox.Value = "";
		this.TwistLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TwistLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TwistLabel.Location = new System.Drawing.Point(437, 50);
		this.TwistLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TwistLabel.Name = "TwistLabel";
		this.TwistLabel.Size = new System.Drawing.Size(93, 14);
		this.TwistLabel.TabIndex = 4;
		this.TwistLabel.Text = "16";
		this.BarrelLengthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BarrelLengthLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BarrelLengthLabel.Location = new System.Drawing.Point(320, 50);
		this.BarrelLengthLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BarrelLengthLabel.Name = "BarrelLengthLabel";
		this.BarrelLengthLabel.Size = new System.Drawing.Size(69, 14);
		this.BarrelLengthLabel.TabIndex = 3;
		this.BarrelLengthLabel.Text = "5";
		this.FirearmCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCombo.FormattingEnabled = true;
		this.FirearmCombo.Location = new System.Drawing.Point(297, 22);
		this.FirearmCombo.Margin = new System.Windows.Forms.Padding(2);
		this.FirearmCombo.Name = "FirearmCombo";
		this.FirearmCombo.Size = new System.Drawing.Size(337, 21);
		this.FirearmCombo.TabIndex = 1;
		this.BatchTestDeleteButton.DialogResult = System.Windows.Forms.DialogResult.Ignore;
		this.BatchTestDeleteButton.Location = new System.Drawing.Point(307, 563);
		this.BatchTestDeleteButton.Margin = new System.Windows.Forms.Padding(2);
		this.BatchTestDeleteButton.Name = "BatchTestDeleteButton";
		this.BatchTestDeleteButton.Size = new System.Drawing.Size(56, 19);
		this.BatchTestDeleteButton.TabIndex = 4;
		this.BatchTestDeleteButton.Text = "Delete";
		this.BatchTestDeleteButton.UseVisualStyleBackColor = true;
		this.groupBox1.Controls.Add(this.label27);
		this.groupBox1.Controls.Add(this.CrosswindLabel);
		this.groupBox1.Controls.Add(this.label13);
		this.groupBox1.Controls.Add(this.HeadwindLabel);
		this.groupBox1.Controls.Add(this.WindSpeedMeasurementLabel);
		this.groupBox1.Controls.Add(this.label23);
		this.groupBox1.Controls.Add(this.WindSpeedTextBox);
		this.groupBox1.Controls.Add(this.label24);
		this.groupBox1.Controls.Add(this.WindDirectionTextBox);
		this.groupBox1.Controls.Add(this.label26);
		this.groupBox1.Controls.Add(this.SuppressedCheckBox);
		this.groupBox1.Controls.Add(this.label21);
		this.groupBox1.Controls.Add(this.label20);
		this.groupBox1.Controls.Add(this.StationPressureLabel);
		this.groupBox1.Controls.Add(this.TemperatureMeasurementLabel);
		this.groupBox1.Controls.Add(this.label14);
		this.groupBox1.Controls.Add(this.TemperatureTextBox);
		this.groupBox1.Controls.Add(this.DensityAltitudeLabel);
		this.groupBox1.Controls.Add(this.label15);
		this.groupBox1.Controls.Add(this.HumidityTextBox);
		this.groupBox1.Controls.Add(this.AltitudeTextBox);
		this.groupBox1.Controls.Add(this.label22);
		this.groupBox1.Controls.Add(this.AltitudeMeasurementLabel);
		this.groupBox1.Controls.Add(this.PressureMeasurementLabel);
		this.groupBox1.Controls.Add(this.label25);
		this.groupBox1.Controls.Add(this.label19);
		this.groupBox1.Controls.Add(this.PressureTextBox);
		this.groupBox1.Controls.Add(this.LocationTextBox);
		this.groupBox1.Controls.Add(label16);
		this.groupBox1.Controls.Add(this.BadDateLabel);
		this.groupBox1.Controls.Add(this.TestDatePicker);
		this.groupBox1.Controls.Add(label15);
		this.groupBox1.Controls.Add(this.FirearmCombo);
		this.groupBox1.Controls.Add(label11);
		this.groupBox1.Controls.Add(label10);
		this.groupBox1.Controls.Add(this.BarrelLengthLabel);
		this.groupBox1.Controls.Add(label9);
		this.groupBox1.Controls.Add(this.TwistLabel);
		this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox1.Location = new System.Drawing.Point(10, 142);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(647, 153);
		this.groupBox1.TabIndex = 1;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Test Environment";
		this.label27.AutoSize = true;
		this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label27.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label27.Location = new System.Drawing.Point(494, 74);
		this.label27.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label27.Name = "label27";
		this.label27.Size = new System.Drawing.Size(58, 13);
		this.label27.TabIndex = 95;
		this.label27.Text = "Crosswind:";
		this.CrosswindLabel.AutoSize = true;
		this.CrosswindLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CrosswindLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CrosswindLabel.Location = new System.Drawing.Point(556, 75);
		this.CrosswindLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CrosswindLabel.Name = "CrosswindLabel";
		this.CrosswindLabel.Size = new System.Drawing.Size(52, 13);
		this.CrosswindLabel.TabIndex = 94;
		this.CrosswindLabel.Text = "10 MPH";
		this.label13.AutoSize = true;
		this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label13.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label13.Location = new System.Drawing.Point(350, 75);
		this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(58, 13);
		this.label13.TabIndex = 93;
		this.label13.Text = "Headwind:";
		this.HeadwindLabel.AutoSize = true;
		this.HeadwindLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.HeadwindLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.HeadwindLabel.Location = new System.Drawing.Point(412, 75);
		this.HeadwindLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.HeadwindLabel.Name = "HeadwindLabel";
		this.HeadwindLabel.Size = new System.Drawing.Size(52, 13);
		this.HeadwindLabel.TabIndex = 92;
		this.HeadwindLabel.Text = "10 MPH";
		this.WindSpeedMeasurementLabel.AutoSize = true;
		this.WindSpeedMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.WindSpeedMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.WindSpeedMeasurementLabel.Location = new System.Drawing.Point(122, 75);
		this.WindSpeedMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.WindSpeedMeasurementLabel.Name = "WindSpeedMeasurementLabel";
		this.WindSpeedMeasurementLabel.Size = new System.Drawing.Size(31, 13);
		this.WindSpeedMeasurementLabel.TabIndex = 91;
		this.WindSpeedMeasurementLabel.Text = "MPH";
		this.label23.AutoSize = true;
		this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label23.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label23.Location = new System.Drawing.Point(179, 75);
		this.label23.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(80, 13);
		this.label23.TabIndex = 90;
		this.label23.Text = "Wind Direction:";
		this.WindSpeedTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.WindSpeedTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.WindSpeedTextBox.Location = new System.Drawing.Point(79, 71);
		this.WindSpeedTextBox.MaxLength = 3;
		this.WindSpeedTextBox.MaxValue = 120;
		this.WindSpeedTextBox.MinValue = 0;
		this.WindSpeedTextBox.Name = "WindSpeedTextBox";
		this.WindSpeedTextBox.Required = false;
		this.WindSpeedTextBox.Size = new System.Drawing.Size(38, 20);
		this.WindSpeedTextBox.TabIndex = 4;
		this.WindSpeedTextBox.Text = "0";
		this.WindSpeedTextBox.ToolTip = "";
		this.WindSpeedTextBox.Value = 0;
		this.label24.AutoSize = true;
		this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label24.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label24.Location = new System.Drawing.Point(5, 75);
		this.label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(69, 13);
		this.label24.TabIndex = 88;
		this.label24.Text = "Wind Speed:";
		this.WindDirectionTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.WindDirectionTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.WindDirectionTextBox.Location = new System.Drawing.Point(264, 72);
		this.WindDirectionTextBox.MaxLength = 5;
		this.WindDirectionTextBox.MaxValue = 15000;
		this.WindDirectionTextBox.MinValue = 0;
		this.WindDirectionTextBox.Name = "WindDirectionTextBox";
		this.WindDirectionTextBox.Required = false;
		this.WindDirectionTextBox.Size = new System.Drawing.Size(38, 20);
		this.WindDirectionTextBox.TabIndex = 5;
		this.WindDirectionTextBox.Text = "0";
		this.WindDirectionTextBox.ToolTip = "";
		this.WindDirectionTextBox.Value = 0;
		this.label26.AutoSize = true;
		this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label26.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label26.Location = new System.Drawing.Point(307, 75);
		this.label26.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label26.Name = "label26";
		this.label26.Size = new System.Drawing.Size(25, 13);
		this.label26.TabIndex = 89;
		this.label26.Text = "deg";
		this.SuppressedCheckBox.AutoCheck = false;
		this.SuppressedCheckBox.AutoSize = true;
		this.SuppressedCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SuppressedCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SuppressedCheckBox.Location = new System.Drawing.Point(545, 50);
		this.SuppressedCheckBox.Name = "SuppressedCheckBox";
		this.SuppressedCheckBox.Size = new System.Drawing.Size(82, 17);
		this.SuppressedCheckBox.TabIndex = 3;
		this.SuppressedCheckBox.Text = "Suppressed";
		this.SuppressedCheckBox.UseVisualStyleBackColor = true;
		this.label21.AutoSize = true;
		this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label21.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label21.Location = new System.Drawing.Point(134, 125);
		this.label21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(83, 13);
		this.label21.TabIndex = 84;
		this.label21.Text = "Density Altitude:";
		this.label20.AutoSize = true;
		this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label20.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label20.Location = new System.Drawing.Point(323, 125);
		this.label20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(87, 13);
		this.label20.TabIndex = 83;
		this.label20.Text = "Station Pressure:";
		this.StationPressureLabel.AutoSize = true;
		this.StationPressureLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.StationPressureLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StationPressureLabel.Location = new System.Drawing.Point(414, 125);
		this.StationPressureLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.StationPressureLabel.Name = "StationPressureLabel";
		this.StationPressureLabel.Size = new System.Drawing.Size(77, 13);
		this.StationPressureLabel.TabIndex = 82;
		this.StationPressureLabel.Text = "29.92 in. Hg";
		this.TemperatureMeasurementLabel.AutoSize = true;
		this.TemperatureMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TemperatureMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TemperatureMeasurementLabel.Location = new System.Drawing.Point(122, 100);
		this.TemperatureMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TemperatureMeasurementLabel.Name = "TemperatureMeasurementLabel";
		this.TemperatureMeasurementLabel.Size = new System.Drawing.Size(13, 13);
		this.TemperatureMeasurementLabel.TabIndex = 80;
		this.TemperatureMeasurementLabel.Text = "F";
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label14.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label14.Location = new System.Drawing.Point(171, 100);
		this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(45, 13);
		this.label14.TabIndex = 74;
		this.label14.Text = "Altitude:";
		this.TemperatureTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TemperatureTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TemperatureTextBox.Location = new System.Drawing.Point(79, 97);
		this.TemperatureTextBox.MaxLength = 3;
		this.TemperatureTextBox.MaxValue = 120;
		this.TemperatureTextBox.MinValue = 0;
		this.TemperatureTextBox.Name = "TemperatureTextBox";
		this.TemperatureTextBox.Required = false;
		this.TemperatureTextBox.Size = new System.Drawing.Size(38, 20);
		this.TemperatureTextBox.TabIndex = 6;
		this.TemperatureTextBox.Text = "59";
		this.TemperatureTextBox.ToolTip = "";
		this.TemperatureTextBox.Value = 59;
		this.DensityAltitudeLabel.AutoSize = true;
		this.DensityAltitudeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DensityAltitudeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DensityAltitudeLabel.Location = new System.Drawing.Point(221, 125);
		this.DensityAltitudeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.DensityAltitudeLabel.Name = "DensityAltitudeLabel";
		this.DensityAltitudeLabel.Size = new System.Drawing.Size(54, 13);
		this.DensityAltitudeLabel.TabIndex = 79;
		this.DensityAltitudeLabel.Text = "10000 ft";
		this.label15.AutoSize = true;
		this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label15.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label15.Location = new System.Drawing.Point(4, 100);
		this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(70, 13);
		this.label15.TabIndex = 72;
		this.label15.Text = "Temperature:";
		this.HumidityTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.HumidityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HumidityTextBox.Location = new System.Drawing.Point(561, 97);
		this.HumidityTextBox.MaxLength = 3;
		this.HumidityTextBox.MaxValue = 100;
		this.HumidityTextBox.MinValue = 0;
		this.HumidityTextBox.Name = "HumidityTextBox";
		this.HumidityTextBox.Required = false;
		this.HumidityTextBox.Size = new System.Drawing.Size(38, 20);
		this.HumidityTextBox.TabIndex = 9;
		this.HumidityTextBox.Text = "0";
		this.HumidityTextBox.ToolTip = "";
		this.HumidityTextBox.Value = 0;
		this.AltitudeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.AltitudeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AltitudeTextBox.Location = new System.Drawing.Point(221, 97);
		this.AltitudeTextBox.MaxLength = 5;
		this.AltitudeTextBox.MaxValue = 15000;
		this.AltitudeTextBox.MinValue = 0;
		this.AltitudeTextBox.Name = "AltitudeTextBox";
		this.AltitudeTextBox.Required = false;
		this.AltitudeTextBox.Size = new System.Drawing.Size(38, 20);
		this.AltitudeTextBox.TabIndex = 7;
		this.AltitudeTextBox.Text = "0";
		this.AltitudeTextBox.ToolTip = "";
		this.AltitudeTextBox.Value = 0;
		this.label22.AutoSize = true;
		this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label22.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label22.Location = new System.Drawing.Point(510, 100);
		this.label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(50, 13);
		this.label22.TabIndex = 78;
		this.label22.Text = "Humidity:";
		this.AltitudeMeasurementLabel.AutoSize = true;
		this.AltitudeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AltitudeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AltitudeMeasurementLabel.Location = new System.Drawing.Point(264, 100);
		this.AltitudeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.AltitudeMeasurementLabel.Name = "AltitudeMeasurementLabel";
		this.AltitudeMeasurementLabel.Size = new System.Drawing.Size(13, 13);
		this.AltitudeMeasurementLabel.TabIndex = 73;
		this.AltitudeMeasurementLabel.Text = "ft";
		this.PressureMeasurementLabel.AutoSize = true;
		this.PressureMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PressureMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PressureMeasurementLabel.Location = new System.Drawing.Point(466, 100);
		this.PressureMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PressureMeasurementLabel.Name = "PressureMeasurementLabel";
		this.PressureMeasurementLabel.Size = new System.Drawing.Size(35, 13);
		this.PressureMeasurementLabel.TabIndex = 75;
		this.PressureMeasurementLabel.Text = "in. Hg";
		this.label25.AutoSize = true;
		this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label25.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label25.Location = new System.Drawing.Point(604, 100);
		this.label25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(15, 13);
		this.label25.TabIndex = 77;
		this.label25.Text = "%";
		this.label19.AutoSize = true;
		this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label19.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label19.Location = new System.Drawing.Point(307, 100);
		this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(104, 13);
		this.label19.TabIndex = 76;
		this.label19.Text = "Barometric Pressure:";
		this.PressureTextBox.BackColor = System.Drawing.Color.LightPink;
		this.PressureTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PressureTextBox.Location = new System.Drawing.Point(417, 97);
		this.PressureTextBox.MaxLength = 5;
		this.PressureTextBox.MaxValue = 33.0;
		this.PressureTextBox.MinValue = 25.0;
		this.PressureTextBox.Name = "PressureTextBox";
		this.PressureTextBox.NumDecimals = 2;
		this.PressureTextBox.Size = new System.Drawing.Size(42, 20);
		this.PressureTextBox.TabIndex = 8;
		this.PressureTextBox.Text = "0.00";
		this.PressureTextBox.ToolTip = "";
		this.PressureTextBox.Value = 0.0;
		this.PressureTextBox.ZeroAllowed = true;
		base.AcceptButton = this.BatchTestOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.BatchTestCancelButton;
		base.ClientSize = new System.Drawing.Size(670, 587);
		base.ControlBox = false;
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.BatchTestDeleteButton);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.BatchTestCancelButton);
		base.Controls.Add(this.BatchTestOKButton);
		base.Controls.Add(this.BatchDataGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cBatchTestForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Batch Test";
		this.BatchDataGroupBox.ResumeLayout(false);
		this.BatchDataGroupBox.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}
}
