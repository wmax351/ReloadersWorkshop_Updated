using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cAmmoTestForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of Firearm.";

	private const string cm_strCaliberComboToolTip = "Select the caliber of batches you wish to view.";

	private const string cm_strBatchComboToolTip = "Select the batch for which you wish to add test data.";

	private const string cm_strTestDateToolTip = "The date on which the test was conducted.  For factory test data, just use today's date.";

	private const string cm_strFirearmComboToolTip = "Select the firearm used for this test.";

	private const string cm_strNumTestShotsToolTip = "Enter the number of shots fired for this test.";

	private const string cm_strBarrelLengthToolTip = "The length, in inches, of the firearm used for this test.";

	private const string cm_strTwistToolTip = "The twist rate, in turns per inch, of the barrel on the firearm used for this test.  For factory \ntest data, if you don't know the twist rate, just leave it at zero (0).";

	private const string cm_strBestGroupToolTip = "Enter the best group size, in inches, achieved for this test.";

	private const string cm_strBestGroupRangeToolTip = "The range, in yards, at which the best group was achieved.";

	private const string cm_strFavoriteLoadToolTip = "Check if this is one of your favorite loads.";

	private const string cm_strRejectLoadToolTip = "Check if this load should go to the reject pile.";

	private const string cm_strNotesToolTip = "Enter any notes you may have regarding this batch and/or load.";

	private const string cm_strMuzzleVelocityToolTip = "Muzzle Velocity of the test shots fired.  This will be calculated based on test shots fired with \nyour own firearm or you can enter the velocity listed on the box for factory firearms.";

	private const string cm_strShotListToolTip = "A list of the shots fired for this test.";

	private const string cm_strEditShotsToolTip = "Click to edit/view the shots fired for this test.";

	private const string cm_strBatchTestOKButtonToolTip = "Click to add or update the batch test with the above data.";

	private const string cm_strBatchTestDeleteButtonToolTip = "Click to delete the above batch test data from the batch.";

	private const string cm_strBatchTestCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private cAmmoTest m_AmmoTest;

	private cDataFiles m_DataFiles;

	private bool m_fViewOnly;

	private bool m_fInitialized;

	private ToolTip m_TestDateToolTip = new ToolTip();

	private ToolTip m_FirearmTypeToolTip = new ToolTip();

	private ToolTip m_CaliberComboToolTip = new ToolTip();

	private ToolTip m_BatchComboToolTip = new ToolTip();

	private ToolTip m_FirearmComboToolTip = new ToolTip();

	private ToolTip m_NumTestShotsToolTip = new ToolTip();

	private ToolTip m_BarrelLengthToolTip = new ToolTip();

	private ToolTip m_TwistToolTip = new ToolTip();

	private ToolTip m_BestGroupToolTip = new ToolTip();

	private ToolTip m_BestGroupRangeToolTip = new ToolTip();

	private ToolTip m_FavoriteLoadToolTip = new ToolTip();

	private ToolTip m_RejectLoadToolTip = new ToolTip();

	private ToolTip m_NotesToolTip = new ToolTip();

	private ToolTip m_ShotListToolTip = new ToolTip();

	private ToolTip m_MuzzleVelocityToolTip = new ToolTip();

	private ToolTip m_EditShotsToolTip = new ToolTip();

	private ToolTip m_AmmoTestOKButtonToolTip = new ToolTip();

	private ToolTip m_AmmoTestCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private GroupBox AmmoDataGroupBox;

	private Label FirearmTypeLabel;

	private Label CaliberLabel;

	private GroupBox groupBox2;

	private DateTimePicker TestDatePicker;

	private TextBox NotesTextBox;

	private ComboBox FirearmCombo;

	private Button EditShotsButton;

	private ListView ShotListView;

	private ColumnHeader ShotHeader;

	private ColumnHeader MuzzleVelHeader;

	private ColumnHeader PressureHeader;

	private ColumnHeader MFHeader;

	private ColumnHeader SQHeader;

	private Button AmmoTestCancelButton;

	private Button OKButton;

	private Label ManufacturerLabel;

	private Label TypeLabel;

	private Label PartNumberLabel;

	private Label BallisticCoefficientLabel;

	private Label BulletWeightLabel;

	private Label BulletDiameterLabel;

	private cDoubleValueTextBox BarrelLengthTextBox;

	private cDoubleValueTextBox TwistTextBox;

	private cIntegerValueTextBox NumShotsTextBox;

	private cIntegerValueTextBox MuzzleVelocityTextBox;

	private cDoubleValueTextBox BestGroupTextBox;

	private cIntegerValueTextBox BestGroupRangeTextBox;

	private Label TwistMeasurementLabel;

	private Label BarrelLengthMeasurementLabel;

	private Label MuzzleVelocityMeasurementLabel;

	private Label RangeMeasurementLabel;

	private Label GroupMeasurementLabel;

	public cAmmoTest AmmoTest => m_AmmoTest;

	public cAmmoTestForm(cAmmo Ammo, cAmmoTest AmmoTest, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		string text = "";
		if (AmmoTest == null)
		{
			m_AmmoTest = new cAmmoTest();
			m_AmmoTest.Ammo = Ammo;
			m_AmmoTest.TestDate = DateTime.Today;
			if (Ammo.TestList.Count == 0)
			{
				m_AmmoTest.Firearm = null;
			}
			else
			{
				foreach (cFirearm firearm in m_DataFiles.FirearmList)
				{
					if (firearm.HasCaliber(Ammo.Caliber))
					{
						m_AmmoTest.Firearm = firearm;
						break;
					}
				}
			}
			text = "Add";
			OKButton.Text = "Add";
		}
		else
		{
			m_AmmoTest = new cAmmoTest(AmmoTest);
			if (m_AmmoTest.Ammo == null)
			{
				m_AmmoTest.Ammo = Ammo;
			}
			if (Ammo != null && Ammo.TestList.Count == 0)
			{
				m_AmmoTest.Firearm = null;
			}
			if (!m_fViewOnly)
			{
				text = "Edit";
				OKButton.Text = "Update";
			}
			else
			{
				AmmoTestCancelButton.Text = "Close";
				OKButton.Visible = false;
				int num = Size.Width / 2 - AmmoTestCancelButton.Width / 2;
				AmmoTestCancelButton.Location = new Point(num, AmmoTestCancelButton.Location.Y);
				text = "View";
			}
		}
		SetClientSizeCore(AmmoDataGroupBox.Location.X + AmmoDataGroupBox.Width + 10, AmmoTestCancelButton.Location.Y + AmmoTestCancelButton.Height + 20);
		text += " Ammo Test";
		Text = text;
		if (!m_fViewOnly)
		{
			TestDatePicker.TextChanged += OnDateChanged;
			BarrelLengthTextBox.TextChanged += OnTextChanged;
			TwistTextBox.TextChanged += OnTextChanged;
			NumShotsTextBox.TextChanged += OnTextChanged;
			MuzzleVelocityTextBox.TextChanged += OnTextChanged;
			BestGroupTextBox.TextChanged += OnTextChanged;
			BestGroupRangeTextBox.TextChanged += OnTextChanged;
			NumShotsTextBox.TextChanged += OnNumShotsTextChanged;
			OKButton.Click += OnOKClicked;
		}
		else
		{
			NumShotsTextBox.ReadOnly = true;
			BestGroupTextBox.ReadOnly = true;
			BestGroupRangeTextBox.ReadOnly = true;
			NotesTextBox.ReadOnly = true;
		}
		EditShotsButton.Click += OnEditShotsClicked;
		SetStaticToolTips();
		SetInputParameters();
		ManufacturerLabel.Text = m_AmmoTest.Ammo.Manufacturer.ToString();
		CaliberLabel.Text = m_AmmoTest.Ammo.Caliber.ToString();
		PartNumberLabel.Text = m_AmmoTest.Ammo.PartNumber;
		TypeLabel.Text = m_AmmoTest.Ammo.Type;
		BulletWeightLabel.Text = $"{cDataFiles.StandardToMetric(m_AmmoTest.Ammo.BulletWeight, cDataFiles.eDataType.BulletWeight):G0} {cDataFiles.MetricString(cDataFiles.eDataType.BulletWeight)}";
		BulletDiameterLabel.Text = $"{cDataFiles.StandardToMetric(m_AmmoTest.Ammo.BulletDiameter, cDataFiles.eDataType.Dimension):F3} {cDataFiles.MetricString(cDataFiles.eDataType.Dimension)}";
		BallisticCoefficientLabel.Text = $"{m_AmmoTest.Ammo.BallisticCoefficient:F3}";
		switch (m_AmmoTest.Ammo.FirearmType)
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
		if (!m_AmmoTest.Ammo.Reload && (m_AmmoTest.Firearm == null || m_AmmoTest.Ammo.TestList.Count == 0))
		{
			FirearmCombo.Items.Add("Factory");
			FirearmCombo.SelectedIndex = 0;
			FirearmCombo.Enabled = false;
		}
		else
		{
			foreach (cFirearm firearm2 in m_DataFiles.FirearmList)
			{
				if (firearm2.FirearmType == m_AmmoTest.Ammo.FirearmType && firearm2.HasCaliber(m_AmmoTest.Ammo.Caliber))
				{
					FirearmCombo.Items.Add(firearm2);
				}
			}
			FirearmCombo.SelectedItem = m_AmmoTest.Firearm;
			if (FirearmCombo.SelectedIndex < 0 && FirearmCombo.Items.Count > 0)
			{
				FirearmCombo.SelectedIndex = 0;
			}
			if (FirearmCombo.SelectedIndex >= 0)
			{
				m_AmmoTest.Firearm = (cFirearm)FirearmCombo.SelectedItem;
			}
			else
			{
				m_AmmoTest.Firearm = null;
			}
		}
		TestDatePicker.Value = m_AmmoTest.TestDate;
		if (m_AmmoTest.Firearm != null)
		{
			BarrelLengthTextBox.Value = cDataFiles.StandardToMetric(m_AmmoTest.Firearm.BarrelLength, cDataFiles.eDataType.Firearm);
			TwistTextBox.Value = cDataFiles.StandardToMetric(m_AmmoTest.Firearm.Twist, cDataFiles.eDataType.Firearm);
			BarrelLengthTextBox.Enabled = false;
			TwistTextBox.Enabled = false;
		}
		else
		{
			BarrelLengthTextBox.Value = cDataFiles.StandardToMetric(m_AmmoTest.BarrelLength, cDataFiles.eDataType.Firearm);
			TwistTextBox.Value = cDataFiles.StandardToMetric(m_AmmoTest.Twist, cDataFiles.eDataType.Firearm);
			BarrelLengthTextBox.Enabled = true;
			TwistTextBox.Enabled = true;
		}
		PopulateShotList();
		NumShotsTextBox.Value = m_AmmoTest.NumRounds;
		BestGroupTextBox.Value = cDataFiles.StandardToMetric(m_AmmoTest.BestGroup, cDataFiles.eDataType.GroupSize);
		BestGroupRangeTextBox.Value = (int)cDataFiles.StandardToMetric(m_AmmoTest.BestGroupRange, cDataFiles.eDataType.Range);
		MuzzleVelocityTextBox.Value = (int)cDataFiles.StandardToMetric(m_AmmoTest.MuzzleVelocity, cDataFiles.eDataType.Velocity);
		if (m_AmmoTest.Firearm == null)
		{
			NumShotsTextBox.Enabled = false;
			BestGroupTextBox.Enabled = false;
			BestGroupRangeTextBox.Enabled = false;
			MuzzleVelocityTextBox.Enabled = true;
		}
		else
		{
			MuzzleVelocityTextBox.Enabled = true;
			NumShotsTextBox.Enabled = true;
			BestGroupTextBox.Enabled = true;
			BestGroupRangeTextBox.Enabled = true;
			MuzzleVelocityTextBox.Enabled = true;
		}
		NotesTextBox.Text = m_AmmoTest.Notes;
		PopulateShotList();
		m_fInitialized = true;
		UpdateButtons();
	}

	private void OnDateChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			UpdateButtons();
		}
	}

	public void OnEditShotsClicked(object sender, EventArgs args)
	{
		cTestShotForm cTestShotForm2 = new cTestShotForm(m_DataFiles, NumShotsTextBox.Value, m_AmmoTest.TestShotList, m_AmmoTest.NumRounds, m_fViewOnly);
		cTestShotForm2.Initialize();
		if (cTestShotForm2.ShowDialog() == DialogResult.OK)
		{
			m_AmmoTest.TestShotList = new cTestShotList(cTestShotForm2.TestShotList);
			PopulateShotList();
			PopulateStatistics();
			UpdateButtons();
		}
	}

	public void OnFirearmChanged(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			PopulateAmmoTestData();
			UpdateButtons();
		}
	}

	private void OnNumShotsTextChanged(object sender, EventArgs e)
	{
		if (!m_fInitialized)
		{
			return;
		}
		if (NumShotsTextBox.Value != m_AmmoTest.TestShotList.Count)
		{
			if (NumShotsTextBox.Value == 0)
			{
				m_AmmoTest.TestShotList.Clear();
			}
			else
			{
				while (NumShotsTextBox.Value > m_AmmoTest.TestShotList.Count)
				{
					m_AmmoTest.TestShotList.Add(new cTestShot());
				}
				while (NumShotsTextBox.Value < m_AmmoTest.TestShotList.Count)
				{
					m_AmmoTest.TestShotList.RemoveAt(m_AmmoTest.TestShotList.Count - 1);
				}
			}
			PopulateShotList();
		}
		UpdateButtons();
	}

	public void OnOKClicked(object sender, EventArgs args)
	{
		m_AmmoTest.TestDate = TestDatePicker.Value;
		m_AmmoTest.BarrelLength = cDataFiles.MetricToStandard(BarrelLengthTextBox.Value, cDataFiles.eDataType.Firearm);
		m_AmmoTest.Twist = cDataFiles.MetricToStandard(TwistTextBox.Value, cDataFiles.eDataType.Firearm);
		m_AmmoTest.NumRounds = NumShotsTextBox.Value;
		m_AmmoTest.MuzzleVelocity = (int)cDataFiles.MetricToStandard(MuzzleVelocityTextBox.Value, cDataFiles.eDataType.Velocity);
		m_AmmoTest.BestGroup = cDataFiles.MetricToStandard(BestGroupTextBox.Value, cDataFiles.eDataType.GroupSize);
		m_AmmoTest.BestGroupRange = (int)cDataFiles.MetricToStandard(BestGroupRangeTextBox.Value, cDataFiles.eDataType.Range);
		m_AmmoTest.Notes = NotesTextBox.Text;
		while (m_AmmoTest.TestShotList.Count > 0 && m_AmmoTest.NumRounds < m_AmmoTest.TestShotList.Count)
		{
			m_AmmoTest.TestShotList.RemoveAt(m_AmmoTest.TestShotList.Count - 1);
		}
	}

	protected void OnTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			UpdateButtons();
		}
	}

	public void PopulateAmmoTestData()
	{
		TestDatePicker.Value = m_AmmoTest.TestDate;
		cFirearm cFirearm2 = (cFirearm)FirearmCombo.SelectedItem;
		if (cFirearm2 != null)
		{
			BarrelLengthTextBox.Value = cFirearm2.BarrelLength;
			BarrelLengthTextBox.Enabled = false;
			TwistTextBox.Value = cFirearm2.Twist;
			TwistTextBox.Enabled = false;
		}
		else
		{
			BarrelLengthTextBox.Value = 0.0;
			BarrelLengthTextBox.Enabled = true;
			TwistTextBox.Value = 0.0;
			TwistTextBox.Enabled = true;
		}
		NumShotsTextBox.Value = m_AmmoTest.NumRounds;
		BestGroupTextBox.Value = cDataFiles.StandardToMetric(m_AmmoTest.BestGroup, cDataFiles.eDataType.GroupSize);
		BestGroupRangeTextBox.Value = (int)cDataFiles.StandardToMetric(m_AmmoTest.BestGroupRange, cDataFiles.eDataType.Range);
	}

	public void PopulateShotList()
	{
		int num = 1;
		ShotListView.Items.Clear();
		foreach (cTestShot testShot in m_AmmoTest.TestShotList)
		{
			if (num > NumShotsTextBox.Value)
			{
				break;
			}
			ListViewItem listViewItem = new ListViewItem($"{num++:N0}");
			listViewItem.Tag = testShot;
			listViewItem.SubItems.Add($"{testShot.MuzzleVelocity:N0}");
			listViewItem.SubItems.Add($"{testShot.Pressure:N0}");
			listViewItem.SubItems.Add(testShot.Misfire ? "Y" : "N");
			listViewItem.SubItems.Add(testShot.Squib ? "Y" : "N");
			ShotListView.Items.Add(listViewItem);
		}
	}

	private void PopulateStatistics()
	{
		cTestStatistics cTestStatistics2 = new cTestStatistics(m_AmmoTest.TestShotList);
		m_AmmoTest.MuzzleVelocity = (int)cTestStatistics2.AverageVelocity;
		MuzzleVelocityTextBox.Value = (int)cDataFiles.StandardToMetric(m_AmmoTest.MuzzleVelocity, cDataFiles.eDataType.Velocity);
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
			m_TestDateToolTip.SetToolTip(TestDatePicker, "The date on which the test was conducted.  For factory test data, just use today's date.");
			m_FirearmComboToolTip.ShowAlways = true;
			m_FirearmComboToolTip.RemoveAll();
			m_FirearmComboToolTip.SetToolTip(FirearmCombo, "Select the firearm used for this test.");
			NumShotsTextBox.ToolTip = "Enter the number of shots fired for this test.";
			BarrelLengthTextBox.ToolTip = "The length, in inches, of the firearm used for this test.";
			TwistTextBox.ToolTip = "The twist rate, in turns per inch, of the barrel on the firearm used for this test.  For factory \ntest data, if you don't know the twist rate, just leave it at zero (0).";
			BestGroupTextBox.ToolTip = "Enter the best group size, in inches, achieved for this test.";
			BestGroupRangeTextBox.ToolTip = "The range, in yards, at which the best group was achieved.";
			m_NotesToolTip.ShowAlways = true;
			m_NotesToolTip.RemoveAll();
			m_NotesToolTip.SetToolTip(NotesTextBox, "Enter any notes you may have regarding this batch and/or load.");
			m_ShotListToolTip.ShowAlways = true;
			m_ShotListToolTip.RemoveAll();
			m_ShotListToolTip.SetToolTip(ShotListView, "A list of the shots fired for this test.");
			MuzzleVelocityTextBox.ToolTip = "Muzzle Velocity of the test shots fired.  This will be calculated based on test shots fired with \nyour own firearm or you can enter the velocity listed on the box for factory firearms.";
			m_EditShotsToolTip.ShowAlways = true;
			m_EditShotsToolTip.RemoveAll();
			m_EditShotsToolTip.SetToolTip(EditShotsButton, "Click to edit/view the shots fired for this test.");
			m_AmmoTestOKButtonToolTip.ShowAlways = true;
			m_AmmoTestOKButtonToolTip.RemoveAll();
			m_AmmoTestOKButtonToolTip.SetToolTip(OKButton, "Click to add or update the batch test with the above data.");
			m_AmmoTestCancelButtonToolTip.ShowAlways = true;
			m_AmmoTestCancelButtonToolTip.RemoveAll();
			m_AmmoTestCancelButtonToolTip.SetToolTip(AmmoTestCancelButton, "Click to cancel changes and return to the main window.");
		}
	}

	private void UpdateButtons()
	{
		if (!m_fInitialized)
		{
			return;
		}
		bool enabled = true;
		if (m_AmmoTest.TestDate < m_AmmoTest.TestDate)
		{
			m_AmmoTest.TestDate = DateTime.Today;
			TestDatePicker.Value = m_AmmoTest.TestDate;
		}
		string text = "Enter the number of shots fired for this test.";
		if (m_AmmoTest.Firearm != null)
		{
			if (!NumShotsTextBox.ValueOK)
			{
				enabled = false;
			}
			else if (BestGroupTextBox.Value > 0.0 && NumShotsTextBox.Value == 0)
			{
				enabled = false;
				text += "\n\nYou must enter the number of shots fired to achieve the best group specified.";
			}
		}
		else
		{
			NumShotsTextBox.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			NumShotsTextBox.ToolTip = text;
		}
		if (!BarrelLengthTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!TwistTextBox.ValueOK)
		{
			enabled = false;
		}
		text = "Enter the best group size, in inches, achieved for this test.";
		if (m_AmmoTest.Firearm != null)
		{
			if (!BestGroupTextBox.ValueOK)
			{
				enabled = false;
				text += BestGroupTextBox.ToolTip;
			}
			else if (BestGroupTextBox.Value == 0.0 && NumShotsTextBox.Value > 0)
			{
				enabled = false;
				text += $"\n\nYou must enter the best group achieved with the {NumShotsTextBox.Value} test shots specified.";
				BestGroupTextBox.BackColor = Color.LightPink;
			}
			else
			{
				BestGroupTextBox.BackColor = SystemColors.Window;
			}
		}
		else
		{
			BestGroupTextBox.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_BestGroupToolTip.SetToolTip(BestGroupTextBox, text);
		}
		text = "The range, in yards, at which the best group was achieved.";
		if (m_AmmoTest.Firearm != null)
		{
			if (!BestGroupRangeTextBox.ValueOK)
			{
				enabled = false;
				text += BestGroupRangeTextBox.ToolTip;
			}
			else if (BestGroupRangeTextBox.Value == 0 && (BestGroupTextBox.Value > 0.0 || NumShotsTextBox.Value > 0))
			{
				enabled = false;
				text += "\n\nYou must enter the range, in yards, at which the best group indicated was achieved";
				BestGroupRangeTextBox.BackColor = Color.LightPink;
			}
			else
			{
				BestGroupRangeTextBox.BackColor = SystemColors.Window;
			}
		}
		else
		{
			BestGroupRangeTextBox.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			BestGroupRangeTextBox.ToolTip = text;
		}
		if (!MuzzleVelocityTextBox.ValueOK)
		{
			enabled = false;
		}
		text = "A list of the shots fired for this test.";
		if (m_AmmoTest.Firearm != null)
		{
			if (ShotListView.Items.Count == 0 || NumShotsTextBox.Value != ShotListView.Items.Count)
			{
				enabled = false;
				text += "\n\nList must contain a record for each test shot fired.";
				ShotListView.BackColor = Color.LightPink;
				EditShotsButton.Enabled = false;
			}
			else
			{
				ShotListView.BackColor = SystemColors.Window;
				EditShotsButton.Enabled = true;
			}
		}
		else
		{
			ShotListView.BackColor = SystemColors.Window;
			ShotListView.Enabled = false;
			EditShotsButton.Enabled = false;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_ShotListToolTip.SetToolTip(ShotListView, text);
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
		this.TwistMeasurementLabel = new System.Windows.Forms.Label();
		this.RangeMeasurementLabel = new System.Windows.Forms.Label();
		this.GroupMeasurementLabel = new System.Windows.Forms.Label();
		this.BarrelLengthMeasurementLabel = new System.Windows.Forms.Label();
		this.AmmoDataGroupBox = new System.Windows.Forms.GroupBox();
		this.BulletDiameterLabel = new System.Windows.Forms.Label();
		this.BallisticCoefficientLabel = new System.Windows.Forms.Label();
		this.BulletWeightLabel = new System.Windows.Forms.Label();
		this.TypeLabel = new System.Windows.Forms.Label();
		this.PartNumberLabel = new System.Windows.Forms.Label();
		this.ManufacturerLabel = new System.Windows.Forms.Label();
		this.FirearmTypeLabel = new System.Windows.Forms.Label();
		this.CaliberLabel = new System.Windows.Forms.Label();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.BestGroupRangeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.BestGroupTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.MuzzleVelocityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.NumShotsTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.TwistTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BarrelLengthTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.TestDatePicker = new System.Windows.Forms.DateTimePicker();
		this.NotesTextBox = new System.Windows.Forms.TextBox();
		this.FirearmCombo = new System.Windows.Forms.ComboBox();
		this.EditShotsButton = new System.Windows.Forms.Button();
		this.ShotListView = new System.Windows.Forms.ListView();
		this.ShotHeader = new System.Windows.Forms.ColumnHeader();
		this.MuzzleVelHeader = new System.Windows.Forms.ColumnHeader();
		this.PressureHeader = new System.Windows.Forms.ColumnHeader();
		this.MFHeader = new System.Windows.Forms.ColumnHeader();
		this.SQHeader = new System.Windows.Forms.ColumnHeader();
		this.AmmoTestCancelButton = new System.Windows.Forms.Button();
		this.OKButton = new System.Windows.Forms.Button();
		this.MuzzleVelocityMeasurementLabel = new System.Windows.Forms.Label();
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
		System.Windows.Forms.Label label17 = new System.Windows.Forms.Label();
		this.AmmoDataGroupBox.SuspendLayout();
		this.groupBox2.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(191, 25);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label16";
		label.Size = new System.Drawing.Size(42, 13);
		label.TabIndex = 25;
		label.Text = "Caliber:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(9, 25);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label9";
		label2.Size = new System.Drawing.Size(71, 13);
		label2.TabIndex = 21;
		label2.Text = "Firearm Type:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(26, 24);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label18";
		label3.Size = new System.Drawing.Size(57, 13);
		label3.TabIndex = 27;
		label3.Text = "Test Date:";
		this.TwistMeasurementLabel.AutoSize = true;
		this.TwistMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TwistMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TwistMeasurementLabel.Location = new System.Drawing.Point(269, 49);
		this.TwistMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TwistMeasurementLabel.Name = "TwistMeasurementLabel";
		this.TwistMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.TwistMeasurementLabel.TabIndex = 26;
		this.TwistMeasurementLabel.Text = "in.";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(2, 119);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label17";
		label4.Size = new System.Drawing.Size(38, 13);
		label4.TabIndex = 25;
		label4.Text = "Notes:";
		this.RangeMeasurementLabel.AutoSize = true;
		this.RangeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RangeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RangeMeasurementLabel.Location = new System.Drawing.Point(267, 98);
		this.RangeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.RangeMeasurementLabel.Name = "RangeMeasurementLabel";
		this.RangeMeasurementLabel.Size = new System.Drawing.Size(32, 13);
		this.RangeMeasurementLabel.TabIndex = 23;
		this.RangeMeasurementLabel.Text = "yards";
		this.GroupMeasurementLabel.AutoSize = true;
		this.GroupMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GroupMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.GroupMeasurementLabel.Location = new System.Drawing.Point(132, 98);
		this.GroupMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.GroupMeasurementLabel.Name = "GroupMeasurementLabel";
		this.GroupMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.GroupMeasurementLabel.TabIndex = 20;
		this.GroupMeasurementLabel.Text = "in.";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(172, 49);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label12";
		label5.Size = new System.Drawing.Size(58, 13);
		label5.TabIndex = 18;
		label5.Text = "Twist: 1 in ";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(264, 24);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label8";
		label6.Size = new System.Drawing.Size(44, 13);
		label6.TabIndex = 17;
		label6.Text = "Firearm:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(10, 49);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label10";
		label7.Size = new System.Drawing.Size(73, 13);
		label7.TabIndex = 10;
		label7.Text = "Barrel Length:";
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.ForeColor = System.Drawing.SystemColors.ControlText;
		label8.Location = new System.Drawing.Point(21, 98);
		label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Name = "label3";
		label8.Size = new System.Drawing.Size(63, 13);
		label8.TabIndex = 12;
		label8.Text = "Best Group:";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.ForeColor = System.Drawing.SystemColors.ControlText;
		label9.Location = new System.Drawing.Point(18, 74);
		label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label9.Name = "label7";
		label9.Size = new System.Drawing.Size(62, 13);
		label9.TabIndex = 10;
		label9.Text = "Num Shots:";
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label10.ForeColor = System.Drawing.SystemColors.ControlText;
		label10.Location = new System.Drawing.Point(10, 50);
		label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label10.Name = "label2";
		label10.Size = new System.Drawing.Size(73, 13);
		label10.TabIndex = 29;
		label10.Text = "Manufacturer:";
		this.BarrelLengthMeasurementLabel.AutoSize = true;
		this.BarrelLengthMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BarrelLengthMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BarrelLengthMeasurementLabel.Location = new System.Drawing.Point(131, 49);
		this.BarrelLengthMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BarrelLengthMeasurementLabel.Name = "BarrelLengthMeasurementLabel";
		this.BarrelLengthMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.BarrelLengthMeasurementLabel.TabIndex = 30;
		this.BarrelLengthMeasurementLabel.Text = "in.";
		label11.AutoSize = true;
		label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label11.ForeColor = System.Drawing.SystemColors.ControlText;
		label11.Location = new System.Drawing.Point(148, 74);
		label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label11.Name = "label4";
		label11.Size = new System.Drawing.Size(64, 13);
		label11.TabIndex = 32;
		label11.Text = "Muzzle Vel.:";
		label12.AutoSize = true;
		label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label12.ForeColor = System.Drawing.SystemColors.ControlText;
		label12.Location = new System.Drawing.Point(14, 75);
		label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label12.Name = "label6";
		label12.Size = new System.Drawing.Size(69, 13);
		label12.TabIndex = 31;
		label12.Text = "Part Number:";
		label13.AutoSize = true;
		label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label13.ForeColor = System.Drawing.SystemColors.ControlText;
		label13.Location = new System.Drawing.Point(166, 75);
		label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label13.Name = "label19";
		label13.Size = new System.Drawing.Size(67, 13);
		label13.TabIndex = 33;
		label13.Text = "Brand/Type:";
		label14.AutoSize = true;
		label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label14.ForeColor = System.Drawing.SystemColors.ControlText;
		label14.Location = new System.Drawing.Point(9, 100);
		label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label14.Name = "label13";
		label14.Size = new System.Drawing.Size(73, 13);
		label14.TabIndex = 35;
		label14.Text = "Bullet Weight:";
		label15.AutoSize = true;
		label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label15.ForeColor = System.Drawing.SystemColors.ControlText;
		label15.Location = new System.Drawing.Point(302, 100);
		label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label15.Name = "label21";
		label15.Size = new System.Drawing.Size(98, 13);
		label15.TabIndex = 37;
		label15.Text = "Ballistic Coefficient:";
		label16.AutoSize = true;
		label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label16.ForeColor = System.Drawing.SystemColors.ControlText;
		label16.Location = new System.Drawing.Point(152, 100);
		label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label16.Name = "label20";
		label16.Size = new System.Drawing.Size(81, 13);
		label16.TabIndex = 39;
		label16.Text = "Bullet Diameter:";
		this.AmmoDataGroupBox.Controls.Add(this.BulletDiameterLabel);
		this.AmmoDataGroupBox.Controls.Add(label16);
		this.AmmoDataGroupBox.Controls.Add(this.BallisticCoefficientLabel);
		this.AmmoDataGroupBox.Controls.Add(label15);
		this.AmmoDataGroupBox.Controls.Add(this.BulletWeightLabel);
		this.AmmoDataGroupBox.Controls.Add(label14);
		this.AmmoDataGroupBox.Controls.Add(this.TypeLabel);
		this.AmmoDataGroupBox.Controls.Add(label13);
		this.AmmoDataGroupBox.Controls.Add(this.PartNumberLabel);
		this.AmmoDataGroupBox.Controls.Add(label12);
		this.AmmoDataGroupBox.Controls.Add(this.ManufacturerLabel);
		this.AmmoDataGroupBox.Controls.Add(label10);
		this.AmmoDataGroupBox.Controls.Add(this.FirearmTypeLabel);
		this.AmmoDataGroupBox.Controls.Add(this.CaliberLabel);
		this.AmmoDataGroupBox.Controls.Add(label);
		this.AmmoDataGroupBox.Controls.Add(label2);
		this.AmmoDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.AmmoDataGroupBox.Location = new System.Drawing.Point(10, 11);
		this.AmmoDataGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.AmmoDataGroupBox.Name = "AmmoDataGroupBox";
		this.AmmoDataGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.AmmoDataGroupBox.Size = new System.Drawing.Size(631, 127);
		this.AmmoDataGroupBox.TabIndex = 0;
		this.AmmoDataGroupBox.TabStop = false;
		this.AmmoDataGroupBox.Text = "Ammo Data";
		this.BulletDiameterLabel.AutoSize = true;
		this.BulletDiameterLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDiameterLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletDiameterLabel.Location = new System.Drawing.Point(237, 100);
		this.BulletDiameterLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletDiameterLabel.Name = "BulletDiameterLabel";
		this.BulletDiameterLabel.Size = new System.Drawing.Size(32, 13);
		this.BulletDiameterLabel.TabIndex = 40;
		this.BulletDiameterLabel.Text = "0.00";
		this.BallisticCoefficientLabel.AutoSize = true;
		this.BallisticCoefficientLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticCoefficientLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticCoefficientLabel.Location = new System.Drawing.Point(404, 100);
		this.BallisticCoefficientLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BallisticCoefficientLabel.Name = "BallisticCoefficientLabel";
		this.BallisticCoefficientLabel.Size = new System.Drawing.Size(32, 13);
		this.BallisticCoefficientLabel.TabIndex = 38;
		this.BallisticCoefficientLabel.Text = "0.00";
		this.BulletWeightLabel.AutoSize = true;
		this.BulletWeightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletWeightLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletWeightLabel.Location = new System.Drawing.Point(86, 100);
		this.BulletWeightLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletWeightLabel.Name = "BulletWeightLabel";
		this.BulletWeightLabel.Size = new System.Drawing.Size(14, 13);
		this.BulletWeightLabel.TabIndex = 36;
		this.BulletWeightLabel.Text = "0";
		this.TypeLabel.AutoSize = true;
		this.TypeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TypeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TypeLabel.Location = new System.Drawing.Point(237, 75);
		this.TypeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TypeLabel.Name = "TypeLabel";
		this.TypeLabel.Size = new System.Drawing.Size(74, 13);
		this.TypeLabel.TabIndex = 34;
		this.TypeLabel.Text = "Brand/Type";
		this.PartNumberLabel.AutoSize = true;
		this.PartNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.PartNumberLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PartNumberLabel.Location = new System.Drawing.Point(86, 75);
		this.PartNumberLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PartNumberLabel.Name = "PartNumberLabel";
		this.PartNumberLabel.Size = new System.Drawing.Size(14, 13);
		this.PartNumberLabel.TabIndex = 32;
		this.PartNumberLabel.Text = "0";
		this.ManufacturerLabel.AutoSize = true;
		this.ManufacturerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ManufacturerLabel.Location = new System.Drawing.Point(86, 50);
		this.ManufacturerLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ManufacturerLabel.Name = "ManufacturerLabel";
		this.ManufacturerLabel.Size = new System.Drawing.Size(82, 13);
		this.ManufacturerLabel.TabIndex = 30;
		this.ManufacturerLabel.Text = "Manufacturer";
		this.FirearmTypeLabel.AutoSize = true;
		this.FirearmTypeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmTypeLabel.Location = new System.Drawing.Point(85, 25);
		this.FirearmTypeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmTypeLabel.Name = "FirearmTypeLabel";
		this.FirearmTypeLabel.Size = new System.Drawing.Size(80, 13);
		this.FirearmTypeLabel.TabIndex = 28;
		this.FirearmTypeLabel.Text = "Firearm Type";
		this.CaliberLabel.AutoSize = true;
		this.CaliberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CaliberLabel.Location = new System.Drawing.Point(237, 25);
		this.CaliberLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CaliberLabel.Name = "CaliberLabel";
		this.CaliberLabel.Size = new System.Drawing.Size(46, 13);
		this.CaliberLabel.TabIndex = 26;
		this.CaliberLabel.Text = "Caliber";
		this.groupBox2.Controls.Add(label17);
		this.groupBox2.Controls.Add(this.MuzzleVelocityMeasurementLabel);
		this.groupBox2.Controls.Add(this.BestGroupRangeTextBox);
		this.groupBox2.Controls.Add(this.BestGroupTextBox);
		this.groupBox2.Controls.Add(this.MuzzleVelocityTextBox);
		this.groupBox2.Controls.Add(this.NumShotsTextBox);
		this.groupBox2.Controls.Add(this.TwistTextBox);
		this.groupBox2.Controls.Add(this.BarrelLengthTextBox);
		this.groupBox2.Controls.Add(label11);
		this.groupBox2.Controls.Add(this.BarrelLengthMeasurementLabel);
		this.groupBox2.Controls.Add(this.TestDatePicker);
		this.groupBox2.Controls.Add(label3);
		this.groupBox2.Controls.Add(this.TwistMeasurementLabel);
		this.groupBox2.Controls.Add(label4);
		this.groupBox2.Controls.Add(this.NotesTextBox);
		this.groupBox2.Controls.Add(this.RangeMeasurementLabel);
		this.groupBox2.Controls.Add(this.GroupMeasurementLabel);
		this.groupBox2.Controls.Add(label5);
		this.groupBox2.Controls.Add(label6);
		this.groupBox2.Controls.Add(label7);
		this.groupBox2.Controls.Add(this.FirearmCombo);
		this.groupBox2.Controls.Add(this.EditShotsButton);
		this.groupBox2.Controls.Add(this.ShotListView);
		this.groupBox2.Controls.Add(label8);
		this.groupBox2.Controls.Add(label9);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(10, 142);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox2.Size = new System.Drawing.Size(631, 293);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Test Data";
		this.BestGroupRangeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BestGroupRangeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BestGroupRangeTextBox.Location = new System.Drawing.Point(220, 95);
		this.BestGroupRangeTextBox.MaxLength = 4;
		this.BestGroupRangeTextBox.MaxValue = 2000;
		this.BestGroupRangeTextBox.MinValue = 0;
		this.BestGroupRangeTextBox.Name = "BestGroupRangeTextBox";
		this.BestGroupRangeTextBox.Required = false;
		this.BestGroupRangeTextBox.Size = new System.Drawing.Size(42, 20);
		this.BestGroupRangeTextBox.TabIndex = 7;
		this.BestGroupRangeTextBox.Text = "0";
		this.BestGroupRangeTextBox.ToolTip = "";
		this.BestGroupRangeTextBox.Value = 0;
		this.BestGroupTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BestGroupTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BestGroupTextBox.Location = new System.Drawing.Point(89, 95);
		this.BestGroupTextBox.MaxLength = 7;
		this.BestGroupTextBox.MaxValue = 9999.0;
		this.BestGroupTextBox.MinValue = 0.0;
		this.BestGroupTextBox.Name = "BestGroupTextBox";
		this.BestGroupTextBox.NumDecimals = 3;
		this.BestGroupTextBox.Size = new System.Drawing.Size(38, 20);
		this.BestGroupTextBox.TabIndex = 6;
		this.BestGroupTextBox.Text = "0.000";
		this.BestGroupTextBox.ToolTip = "";
		this.BestGroupTextBox.Value = 0.0;
		this.BestGroupTextBox.ZeroAllowed = true;
		this.MuzzleVelocityTextBox.BackColor = System.Drawing.Color.LightPink;
		this.MuzzleVelocityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MuzzleVelocityTextBox.Location = new System.Drawing.Point(217, 71);
		this.MuzzleVelocityTextBox.MaxLength = 5;
		this.MuzzleVelocityTextBox.MaxValue = 99999;
		this.MuzzleVelocityTextBox.MinValue = 500;
		this.MuzzleVelocityTextBox.Name = "MuzzleVelocityTextBox";
		this.MuzzleVelocityTextBox.Required = false;
		this.MuzzleVelocityTextBox.Size = new System.Drawing.Size(45, 20);
		this.MuzzleVelocityTextBox.TabIndex = 5;
		this.MuzzleVelocityTextBox.Text = "0";
		this.MuzzleVelocityTextBox.ToolTip = "";
		this.MuzzleVelocityTextBox.Value = 0;
		this.NumShotsTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.NumShotsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NumShotsTextBox.Location = new System.Drawing.Point(89, 71);
		this.NumShotsTextBox.MaxLength = 2;
		this.NumShotsTextBox.MaxValue = 99;
		this.NumShotsTextBox.MinValue = 0;
		this.NumShotsTextBox.Name = "NumShotsTextBox";
		this.NumShotsTextBox.Required = false;
		this.NumShotsTextBox.Size = new System.Drawing.Size(38, 20);
		this.NumShotsTextBox.TabIndex = 4;
		this.NumShotsTextBox.Text = "0";
		this.NumShotsTextBox.ToolTip = "";
		this.NumShotsTextBox.Value = 0;
		this.TwistTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TwistTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TwistTextBox.Location = new System.Drawing.Point(230, 46);
		this.TwistTextBox.MaxLength = 4;
		this.TwistTextBox.MaxValue = 20.0;
		this.TwistTextBox.MinValue = 0.0;
		this.TwistTextBox.Name = "TwistTextBox";
		this.TwistTextBox.NumDecimals = 1;
		this.TwistTextBox.Size = new System.Drawing.Size(34, 20);
		this.TwistTextBox.TabIndex = 3;
		this.TwistTextBox.Text = "0.0";
		this.TwistTextBox.ToolTip = "";
		this.TwistTextBox.Value = 0.0;
		this.TwistTextBox.ZeroAllowed = true;
		this.BarrelLengthTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BarrelLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BarrelLengthTextBox.Location = new System.Drawing.Point(88, 46);
		this.BarrelLengthTextBox.MaxLength = 5;
		this.BarrelLengthTextBox.MaxValue = 50.0;
		this.BarrelLengthTextBox.MinValue = 0.0;
		this.BarrelLengthTextBox.Name = "BarrelLengthTextBox";
		this.BarrelLengthTextBox.NumDecimals = 2;
		this.BarrelLengthTextBox.Size = new System.Drawing.Size(38, 20);
		this.BarrelLengthTextBox.TabIndex = 2;
		this.BarrelLengthTextBox.Text = "0.00";
		this.BarrelLengthTextBox.ToolTip = "";
		this.BarrelLengthTextBox.Value = 0.0;
		this.BarrelLengthTextBox.ZeroAllowed = true;
		this.TestDatePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TestDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.TestDatePicker.Location = new System.Drawing.Point(88, 22);
		this.TestDatePicker.Name = "TestDatePicker";
		this.TestDatePicker.Size = new System.Drawing.Size(94, 20);
		this.TestDatePicker.TabIndex = 0;
		this.NotesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NotesTextBox.Location = new System.Drawing.Point(2, 138);
		this.NotesTextBox.Margin = new System.Windows.Forms.Padding(2);
		this.NotesTextBox.MaxLength = 1000;
		this.NotesTextBox.Multiline = true;
		this.NotesTextBox.Name = "NotesTextBox";
		this.NotesTextBox.Size = new System.Drawing.Size(296, 117);
		this.NotesTextBox.TabIndex = 8;
		this.FirearmCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCombo.FormattingEnabled = true;
		this.FirearmCombo.Location = new System.Drawing.Point(319, 21);
		this.FirearmCombo.Margin = new System.Windows.Forms.Padding(2);
		this.FirearmCombo.Name = "FirearmCombo";
		this.FirearmCombo.Size = new System.Drawing.Size(267, 21);
		this.FirearmCombo.TabIndex = 1;
		this.EditShotsButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditShotsButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditShotsButton.Location = new System.Drawing.Point(424, 263);
		this.EditShotsButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditShotsButton.Name = "EditShotsButton";
		this.EditShotsButton.Size = new System.Drawing.Size(89, 19);
		this.EditShotsButton.TabIndex = 10;
		this.EditShotsButton.Text = "&Shot Data";
		this.EditShotsButton.UseVisualStyleBackColor = true;
		this.ShotListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[5] { this.ShotHeader, this.MuzzleVelHeader, this.PressureHeader, this.MFHeader, this.SQHeader });
		this.ShotListView.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotListView.Location = new System.Drawing.Point(318, 71);
		this.ShotListView.Margin = new System.Windows.Forms.Padding(2);
		this.ShotListView.Name = "ShotListView";
		this.ShotListView.Size = new System.Drawing.Size(309, 184);
		this.ShotListView.TabIndex = 9;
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
		this.AmmoTestCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.AmmoTestCancelButton.Location = new System.Drawing.Point(339, 451);
		this.AmmoTestCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.AmmoTestCancelButton.Name = "AmmoTestCancelButton";
		this.AmmoTestCancelButton.Size = new System.Drawing.Size(56, 19);
		this.AmmoTestCancelButton.TabIndex = 3;
		this.AmmoTestCancelButton.Text = "Cancel";
		this.AmmoTestCancelButton.UseVisualStyleBackColor = true;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(258, 451);
		this.OKButton.Margin = new System.Windows.Forms.Padding(2);
		this.OKButton.Name = "OKButton";
		this.OKButton.Size = new System.Drawing.Size(56, 19);
		this.OKButton.TabIndex = 2;
		this.OKButton.Text = "OK";
		this.OKButton.UseVisualStyleBackColor = true;
		this.MuzzleVelocityMeasurementLabel.AutoSize = true;
		this.MuzzleVelocityMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MuzzleVelocityMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MuzzleVelocityMeasurementLabel.Location = new System.Drawing.Point(267, 74);
		this.MuzzleVelocityMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MuzzleVelocityMeasurementLabel.Name = "MuzzleVelocityMeasurementLabel";
		this.MuzzleVelocityMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.MuzzleVelocityMeasurementLabel.TabIndex = 33;
		this.MuzzleVelocityMeasurementLabel.Text = "in.";
		label17.AutoSize = true;
		label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label17.ForeColor = System.Drawing.SystemColors.ControlText;
		label17.Location = new System.Drawing.Point(194, 98);
		label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label17.Name = "label1";
		label17.Size = new System.Drawing.Size(16, 13);
		label17.TabIndex = 34;
		label17.Text = "at";
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.AmmoTestCancelButton;
		base.ClientSize = new System.Drawing.Size(652, 479);
		base.ControlBox = false;
		base.Controls.Add(this.AmmoTestCancelButton);
		base.Controls.Add(this.OKButton);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.AmmoDataGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cAmmoTestForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Ammo Test";
		this.AmmoDataGroupBox.ResumeLayout(false);
		this.AmmoDataGroupBox.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		base.ResumeLayout(false);
	}
}
