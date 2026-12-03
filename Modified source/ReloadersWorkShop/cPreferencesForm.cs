using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cPreferencesForm : Form
{
	private cMainForm m_MainForm;

	private cDataFiles m_DataFiles;

	private bool m_fInitialized;

	private IContainer components;

	private GroupBox groupBox3;

	private GroupBox groupBox2;

	private Label label71;

	private RadioButton MetricCanWeightsRadioButton;

	private RadioButton StandardCanWeightsRadioButton;

	private RadioButton MetricGroupsRadioButton;

	private RadioButton StandardGroupsRadioButton;

	private Label label69;

	private RadioButton MetricFirearmsRadioButton;

	private RadioButton StandardFirearmsRadioButton;

	private Label label68;

	private RadioButton MetricVelocitiesRadioButton;

	private RadioButton StandardVelocitiesRadioButton;

	private Label label63;

	private RadioButton MetricRangesRadioButton;

	private RadioButton StandardRangesRadioButton;

	private Label label45;

	private RadioButton MetricDimensionsRadioButton;

	private RadioButton StandardDimensionsRadioButton;

	private Label label44;

	private Label label43;

	private Label label42;

	private RadioButton MetricPowderWeightsRadioButton;

	private RadioButton StandardPowderWeightsRadioButton;

	private Label label41;

	private CheckBox ToolTipsCheckBox;

	private CheckBox AutoCheckCheckBox;

	private GroupBox groupBox7;

	private RadioButton CanWeightTwoDecimalsRadioButton;

	private RadioButton CanWeightZeroDecimalsRadioButton;

	private RadioButton CanWeightOneDecimalRadioButton;

	private RadioButton BulletWeightTwoDecimalsRadioButton;

	private RadioButton DimensionTwoDecimalsRadioButton;

	private RadioButton BulletWeightOneDecimalRadioButton;

	private RadioButton DimensionOneDecimalRadioButton;

	private RadioButton DimensionFourDecimalsRadioButton;

	private RadioButton DimensionThreeDecimalsRadioButton;

	private GroupBox InventoryGroupBox;

	private CheckBox IncludeTaxShippingCheckBox;

	private CheckBox IgnoreBrassCostCheckBox;

	private CheckBox KeepZeroAmmoCheckBox;

	private CheckBox TrackReloadsCheckBox;

	private CheckBox TrackInventoryCheckBox;

	private cDoubleValueTextBox TaxRateTextBox;

	private TextBox CurrencyTextBox;

	private RadioButton AverageCostsRadioButton;

	private RadioButton UseLastPurchaseRadioButton;

	private GroupBox groupBox1;

	private CheckBox AutoBackupCheckBox;

	private cIntegerValueTextBox AutoSaveTextBox;

	private TextBox BackupKeepDaysTextBox;

	private Button BackupFolderButton;

	private TextBox BackupFolderTextBox;

	private Label label48;

	private Button RestoreBackupButton;

	private Button BackupButton;

	private Button CloseButton;

	private RadioButton GroupTwoDecimalsRadioButton;

	private RadioButton GroupOneDecimalRadioButton;

	private RadioButton GroupThreeDecimalsRadioButton;

	private RadioButton FirearmTwoDecimalsRadioButton;

	private RadioButton FirearmZeroDecimalsRadioButton;

	private RadioButton FirearmOneDecimalRadioButton;

	private Label CostCalculationsLabel;

	private Label TaxRateLabel;

	private Label label1;

	private RadioButton CanWeightThreeDecimalsRadioButton;

	private RadioButton MetricTemperaturesRadioButton;

	private RadioButton StandardTemperaturesRadioButton;

	private Label label3;

	private RadioButton MetricAltitudesRadioButton;

	private RadioButton StandardAltitudesRadioButton;

	private Label label2;

	private GroupBox groupBox4;

	private RadioButton MetricPressuresRadioButton;

	private RadioButton StandardPressuresRadioButton;

	private Label label4;

	private RadioButton MetricShotWeightsRadioButton;

	private RadioButton StandardShotWeightsRadioButton;

	private Label label5;

	private RadioButton MetricBulletWeightsRadioButton;

	private RadioButton StandardBulletWeightsRadioButton;

	private RadioButton PowderWeightTwoDecimalsRadioButton;

	private RadioButton PowderWeightOneDecimalRadioButton;

	private RadioButton PowderWeightThreeDecimalsRadioButton;

	private RadioButton ShotWeightTwoDecimalsRadioButton;

	private RadioButton ShotWeightOneDecimalRadioButton;

	private RadioButton ShotWeightThreeDecimalsRadioButton;

	private CheckBox AutoCheckNonZeroCheckBox;

	private cIntegerValueTextBox ReloadKeepDaysTextBox;

	private Label ReloadKeepDaysLabel1;

	private Label ReloadKeepDaysLabel;

	private GroupBox groupBox5;

	private Button DataFolderButton;

	private Label label6;

	private TextBox DataFolderTextBox;

	private Button MoveDataButton;

	private RadioButton FirearmThreeDecimalsRadioButton;

	public cPreferencesForm(cMainForm MainForm, cDataFiles Datafiles)
	{
		InitializeComponent();
		m_DataFiles = Datafiles;
		m_MainForm = MainForm;
		KeepZeroAmmoCheckBox = new CheckBox
		{
			Text = "Keep zero-quantity ammo indefinitely",
			AutoSize = true,
			Location = new Point(145, 20),
			Font = new Font("Microsoft Sans Serif", 8.25f),
			ForeColor = SystemColors.ControlText,
			Checked = m_DataFiles.Preferences.KeepZeroAmmoIndefinitely
		};
		KeepZeroAmmoCheckBox.CheckedChanged += (sender, args) =>
		{
			m_DataFiles.Preferences.KeepZeroAmmoIndefinitely = KeepZeroAmmoCheckBox.Checked;
			ReloadKeepDaysTextBox.Enabled = !KeepZeroAmmoCheckBox.Checked;
		};
		InventoryGroupBox.Controls.Add(KeepZeroAmmoCheckBox);
		ReloadKeepDaysTextBox.Enabled = !KeepZeroAmmoCheckBox.Checked;
		SetClientSizeCore(InventoryGroupBox.Location.X + InventoryGroupBox.Width + 10, CloseButton.Location.Y + CloseButton.Height + 20);
		AutoCheckCheckBox.Click += OnAutoCheckClicked;
		AutoCheckNonZeroCheckBox.Click += OnAutoCheckNonZeroClicked;
		ToolTipsCheckBox.Click += OnToolTipsClicked;
		StandardAltitudesRadioButton.Click += OnStandardAltitudesClicked;
		StandardBulletWeightsRadioButton.Click += OnStandardBulletWeightClicked;
		StandardDimensionsRadioButton.Click += OnStandardDimensionsClicked;
		StandardPowderWeightsRadioButton.Click += OnStandardPowderWeightsClicked;
		StandardCanWeightsRadioButton.Click += OnStandardCanClicked;
		StandardFirearmsRadioButton.Click += OnStandardFirearmsClicked;
		StandardRangesRadioButton.Click += OnStandardRangesClicked;
		StandardGroupsRadioButton.Click += OnStandardGroupsClicked;
		StandardPressuresRadioButton.Click += OnStandardPressuresClicked;
		StandardShotWeightsRadioButton.Click += OnStandardShotWeightsClicked;
		StandardTemperaturesRadioButton.Click += OnStandardTemperaturesClicked;
		StandardVelocitiesRadioButton.Click += OnStandardVelocitiesClicked;
		MetricAltitudesRadioButton.Click += OnMetricAltitudesClicked;
		MetricBulletWeightsRadioButton.Click += OnMetricBulletWeightClicked;
		MetricDimensionsRadioButton.Click += OnMetricDimensionsClicked;
		MetricPowderWeightsRadioButton.Click += OnMetricPowderWeightsClicked;
		MetricCanWeightsRadioButton.Click += OnMetricCanClicked;
		MetricFirearmsRadioButton.Click += OnMetricFirearmsClicked;
		MetricRangesRadioButton.Click += OnMetricRangesClicked;
		MetricGroupsRadioButton.Click += OnMetricGroupsClicked;
		MetricPressuresRadioButton.Click += OnMetricPressuresClicked;
		MetricShotWeightsRadioButton.Click += OnMetricShotWeightsClicked;
		MetricTemperaturesRadioButton.Click += OnMetricTemperaturesClicked;
		MetricVelocitiesRadioButton.Click += OnMetricVelocitiesClicked;
		BulletWeightOneDecimalRadioButton.Click += OnBulletWeightOneDecimalClicked;
		BulletWeightTwoDecimalsRadioButton.Click += OnBulletWeightTwoDecimalsClicked;
		CanWeightZeroDecimalsRadioButton.Click += OnCanWeightZeroDecimalsClicked;
		CanWeightOneDecimalRadioButton.Click += OnCanWeightOneDecimalClicked;
		CanWeightTwoDecimalsRadioButton.Click += OnCanWeightTwoDecimalsClicked;
		CanWeightThreeDecimalsRadioButton.Click += OnCanWeightThreeDecimalsClicked;
		DimensionOneDecimalRadioButton.Click += OnDimensionOneDecimalRadioButtonClicked;
		DimensionTwoDecimalsRadioButton.Click += OnDimensionTwoDecimalsRadioButtonClicked;
		DimensionThreeDecimalsRadioButton.Click += OnDimensionThreeDecimalsRadioButtonClicked;
		DimensionFourDecimalsRadioButton.Click += OnDimensionFourDecimalsRadioButtonClicked;
		FirearmZeroDecimalsRadioButton.Click += OnFirearmZeroDecimalsClicked;
		FirearmOneDecimalRadioButton.Click += OnFirearmOneDecimalClicked;
		FirearmTwoDecimalsRadioButton.Click += OnFirearmTwoDecimalsClicked;
		FirearmThreeDecimalsRadioButton.Click += OnFirearmThreeDecimalsClicked;
		GroupOneDecimalRadioButton.Click += OnGroupOneDecimalClicked;
		GroupTwoDecimalsRadioButton.Click += OnGroupTwoDecimalsClicked;
		GroupThreeDecimalsRadioButton.Click += OnGroupThreeDecimalsClicked;
		PowderWeightOneDecimalRadioButton.Click += OnPowderWeightOneDecimalRadioButtonClicked;
		PowderWeightTwoDecimalsRadioButton.Click += OnPowderWeightTwoDecimalsRadioButtonClicked;
		PowderWeightThreeDecimalsRadioButton.Click += OnPowderWeightThreeDecimalsRadioButtonClicked;
		ShotWeightOneDecimalRadioButton.Click += OnShotWeightOneDecimalRadioButtonClicked;
		ShotWeightTwoDecimalsRadioButton.Click += OnShotWeightTwoDecimalsRadioButtonClicked;
		ShotWeightThreeDecimalsRadioButton.Click += OnShotWeightThreeDecimalsRadioButtonClicked;
		TrackInventoryCheckBox.Click += OnTrackInventoryClicked;
		TrackReloadsCheckBox.Click += OnTrackReloadsClicked;
		ReloadKeepDaysTextBox.TextChanged += OnReloadKeepDaysChanged;
		UseLastPurchaseRadioButton.Click += OnUseLastPurchaseClicked;
		AverageCostsRadioButton.Click += OnAverageCostsClicked;
		IncludeTaxShippingCheckBox.Click += OnIncludeTaxShippingClicked;
		IgnoreBrassCostCheckBox.Click += OnIgnoreBrassCostClicked;
		TaxRateTextBox.TextChanged += OnTaxRateChanged;
		CurrencyTextBox.TextChanged += OnCurrencyChanged;
		AutoSaveTextBox.TextChanged += OnAutoSaveChanged;
		AutoBackupCheckBox.Click += OnAutoBackupClicked;
		BackupKeepDaysTextBox.TextChanged += OnBackupKeepDaysChanged;
		BackupFolderTextBox.TextChanged += OnBackupFolderChanged;
		BackupFolderButton.Click += OnBackupFolderClicked;
		BackupButton.Click += OnBackupNowClicked;
		DataFolderButton.Click += OnDataFolderClicked;
		DataFolderTextBox.TextChanged += OnDataFolderChanged;
		MoveDataButton.Click += OnMoveDataClicked;
		RestoreBackupButton.Click += OnRestoreBackupClicked;
		PopulatePreferences();
		UpdateButtons();
		m_fInitialized = true;
	}

	private void OnAutoBackupClicked(object sender, EventArgs args)
	{
		AutoBackupCheckBox.Checked = !AutoBackupCheckBox.Checked;
		m_DataFiles.Preferences.AutoBackup = AutoBackupCheckBox.Checked;
	}

	private void OnAutoCheckClicked(object sender, EventArgs args)
	{
		AutoCheckCheckBox.Checked = !AutoCheckCheckBox.Checked;
		m_DataFiles.Preferences.AutoCheck = AutoCheckCheckBox.Checked;
	}

	private void OnAutoCheckNonZeroClicked(object sender, EventArgs args)
	{
		AutoCheckNonZeroCheckBox.Checked = !AutoCheckNonZeroCheckBox.Checked;
		m_DataFiles.Preferences.AutoCheckNonZero = AutoCheckNonZeroCheckBox.Checked;
		m_DataFiles.CheckNonZero();
		m_MainForm.InitializeSuppliesTab();
		m_MainForm.InitializeAmmoTab();
		UpdateButtons();
	}

	protected void OnAutoSaveChanged(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			if (AutoSaveTextBox.ValueOK)
			{
				m_DataFiles.Preferences.AutoSaveTime = AutoSaveTextBox.Value * 60000;
				m_MainForm.SetTimer();
			}
			UpdateButtons();
		}
	}

	protected void OnAverageCostsClicked(object sender, EventArgs args)
	{
		if (!AverageCostsRadioButton.Checked)
		{
			UseLastPurchaseRadioButton.Checked = false;
			m_DataFiles.Preferences.UseLastPurchase = false;
			m_MainForm.InitializeSuppliesTab();
			m_MainForm.InitializeAmmoTab();
			UpdateButtons();
		}
	}

	protected void OnBackupFolderClicked(object sender, EventArgs args)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Select Backup Folder";
		folderBrowserDialog.ShowNewFolderButton = true;
		if (m_DataFiles.Preferences.BackupFolder == null)
		{
			m_DataFiles.Preferences.BackupFolder = ".\\Backup";
		}
		folderBrowserDialog.SelectedPath = Path.GetFullPath(m_DataFiles.Preferences.BackupFolder);
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			m_DataFiles.Preferences.BackupFolder = folderBrowserDialog.SelectedPath;
			BackupFolderTextBox.Text = m_DataFiles.Preferences.BackupFolder;
		}
	}

	protected void OnMoveDataClicked(object sender, EventArgs args)
	{
		using cMoveDataForm cMoveDataForm2 = new cMoveDataForm(m_DataFiles);
		cMoveDataForm2.FromFolder = m_DataFiles.Preferences.OldDataFolder;
		cMoveDataForm2.ToFolder = DataFolderTextBox.Text;
		if (cMoveDataForm2.ShowDialog() == DialogResult.Cancel)
		{
			DataFolderTextBox.Text = m_DataFiles.Preferences.OldDataFolder;
		}
		else
		{
			m_DataFiles.Preferences.DataFolder = DataFolderTextBox.Text;
		}
	}

	protected void OnBackupFolderChanged(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.BackupFolder = BackupFolderTextBox.Text;
			UpdateButtons();
		}
	}

	protected void OnDataFolderChanged(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.TempDataFolder = DataFolderTextBox.Text;
			UpdateButtons();
		}
	}

	protected void OnBackupKeepDaysChanged(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			int result = 0;
			int.TryParse(BackupKeepDaysTextBox.Text, out result);
			m_DataFiles.Preferences.BackupKeepDays = result;
			UpdateButtons();
		}
	}

	protected void OnBackupNowClicked(object sender, EventArgs args)
	{
		m_MainForm.BackupData();
	}

	protected void OnBulletWeightOneDecimalClicked(object sender, EventArgs args)
	{
		if (!BulletWeightOneDecimalRadioButton.Checked)
		{
			m_DataFiles.Preferences.BulletWeightDecimals = 1;
			SetDecimalData();
		}
	}

	protected void OnBulletWeightTwoDecimalsClicked(object sender, EventArgs args)
	{
		if (!BulletWeightTwoDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.BulletWeightDecimals = 2;
			SetDecimalData();
		}
	}

	protected void OnCanWeightOneDecimalClicked(object sender, EventArgs args)
	{
		if (!CanWeightOneDecimalRadioButton.Checked)
		{
			m_DataFiles.Preferences.CanWeightDecimals = 1;
			SetDecimalData();
		}
	}

	protected void OnCanWeightThreeDecimalsClicked(object sender, EventArgs args)
	{
		if (!CanWeightThreeDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.CanWeightDecimals = 3;
			SetDecimalData();
		}
	}

	protected void OnCanWeightTwoDecimalsClicked(object sender, EventArgs args)
	{
		if (!CanWeightTwoDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.CanWeightDecimals = 2;
			SetDecimalData();
		}
	}

	protected void OnCanWeightZeroDecimalsClicked(object sender, EventArgs args)
	{
		if (!CanWeightZeroDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.CanWeightDecimals = 0;
			SetDecimalData();
		}
	}

	protected void OnCurrencyChanged(object sender, EventArgs args)
	{
		if (CurrencyTextBox.Text.Length < 1)
		{
			CurrencyTextBox.Text = "$";
			CurrencyTextBox.Select(0, 1);
		}
		m_DataFiles.Preferences.Currency = CurrencyTextBox.Text;
		m_MainForm.PopulateSuppliesListViewColumns(fPopulate: false);
		UpdateButtons();
	}

	protected void OnDataFolderClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.OldDataFolder = DataFolderTextBox.Text;
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Select Default Data Folder";
		folderBrowserDialog.ShowNewFolderButton = true;
		if (m_DataFiles.Preferences.DataFolder == null)
		{
			m_DataFiles.Preferences.DataFolder = ".\\";
		}
		folderBrowserDialog.SelectedPath = Path.GetFullPath(m_DataFiles.Preferences.DataFolder);
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			m_DataFiles.Preferences.TempDataFolder = folderBrowserDialog.SelectedPath;
			DataFolderTextBox.Text = m_DataFiles.Preferences.TempDataFolder;
			if (DataFolderTextBox.Text != m_DataFiles.Preferences.OldDataFolder)
			{
				MoveDataButton.Enabled = true;
			}
		}
	}

	protected void OnDimensionFourDecimalsRadioButtonClicked(object sender, EventArgs args)
	{
		if (!DimensionFourDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.DimensionDecimals = 4;
			SetDecimalData();
		}
	}

	protected void OnDimensionOneDecimalRadioButtonClicked(object sender, EventArgs args)
	{
		if (!DimensionOneDecimalRadioButton.Checked)
		{
			m_DataFiles.Preferences.DimensionDecimals = 1;
			SetDecimalData();
		}
	}

	protected void OnDimensionThreeDecimalsRadioButtonClicked(object sender, EventArgs args)
	{
		if (!DimensionThreeDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.DimensionDecimals = 3;
			SetDecimalData();
		}
	}

	protected void OnDimensionTwoDecimalsRadioButtonClicked(object sender, EventArgs args)
	{
		if (!DimensionTwoDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.DimensionDecimals = 2;
			SetDecimalData();
		}
	}

	protected void OnFirearmOneDecimalClicked(object sender, EventArgs args)
	{
		if (!FirearmOneDecimalRadioButton.Checked)
		{
			m_DataFiles.Preferences.FirearmDecimals = 1;
		}
		SetDecimalData();
	}

	protected void OnFirearmTwoDecimalsClicked(object sender, EventArgs args)
	{
		if (!FirearmTwoDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.FirearmDecimals = 2;
		}
		SetDecimalData();
	}

	protected void OnFirearmThreeDecimalsClicked(object sender, EventArgs args)
	{
		if (!FirearmThreeDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.FirearmDecimals = 3;
		}
		SetDecimalData();
	}

	protected void OnFirearmZeroDecimalsClicked(object sender, EventArgs args)
	{
		if (!FirearmZeroDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.FirearmDecimals = 0;
		}
		SetDecimalData();
	}

	protected void OnGroupOneDecimalClicked(object sender, EventArgs args)
	{
		if (!GroupOneDecimalRadioButton.Checked)
		{
			m_DataFiles.Preferences.GroupDecimals = 1;
			SetDecimalData();
		}
	}

	protected void OnGroupThreeDecimalsClicked(object sender, EventArgs args)
	{
		if (!GroupThreeDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.GroupDecimals = 3;
			SetDecimalData();
		}
	}

	protected void OnGroupTwoDecimalsClicked(object sender, EventArgs args)
	{
		if (!GroupTwoDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.GroupDecimals = 2;
			SetDecimalData();
		}
	}

	protected void OnIgnoreBrassCostClicked(object sender, EventArgs args)
	{
		IgnoreBrassCostCheckBox.Checked = !IgnoreBrassCostCheckBox.Checked;
		m_DataFiles.Preferences.IgnoreBrassCost = IgnoreBrassCostCheckBox.Checked;
		m_MainForm.InitializeSuppliesTab();
		m_MainForm.InitializeAmmoTab();
		m_MainForm.InitializeBatchTab();
	}

	protected void OnIncludeTaxShippingClicked(object sender, EventArgs args)
	{
		IncludeTaxShippingCheckBox.Checked = !IncludeTaxShippingCheckBox.Checked;
		m_DataFiles.Preferences.IncludeTaxShipping = IncludeTaxShippingCheckBox.Checked;
		m_DataFiles.RecalculateInventory();
		m_MainForm.InitializeSuppliesTab();
		m_MainForm.InitializeAmmoTab();
		UpdateButtons();
	}

	protected void OnMetricAltitudesClicked(object sender, EventArgs args)
	{
		if (!MetricAltitudesRadioButton.Checked)
		{
			StandardAltitudesRadioButton.Checked = false;
			MetricAltitudesRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricAltitudes = true;
			m_MainForm.InitializeBallisticsTab();
		}
	}

	protected void OnMetricBulletWeightClicked(object sender, EventArgs args)
	{
		if (!MetricBulletWeightsRadioButton.Checked)
		{
			StandardBulletWeightsRadioButton.Checked = false;
			MetricBulletWeightsRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricBulletWeights = MetricBulletWeightsRadioButton.Checked;
			SetDecimalData();
			m_MainForm.InitializeAllTabs();
		}
	}

	protected void OnMetricCanClicked(object sender, EventArgs args)
	{
		if (!MetricCanWeightsRadioButton.Checked)
		{
			StandardCanWeightsRadioButton.Checked = false;
			MetricCanWeightsRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricCanWeights = true;
			SetDecimalData();
		}
	}

	protected void OnMetricDimensionsClicked(object sender, EventArgs args)
	{
		if (!MetricDimensionsRadioButton.Checked)
		{
			StandardDimensionsRadioButton.Checked = false;
			MetricDimensionsRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricDimensions = true;
			SetDecimalData();
		}
	}

	protected void OnMetricFirearmsClicked(object sender, EventArgs args)
	{
		if (!MetricFirearmsRadioButton.Checked)
		{
			StandardFirearmsRadioButton.Checked = false;
			MetricFirearmsRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricFirearms = true;
			SetDecimalData();
		}
	}

	protected void OnMetricGroupsClicked(object sender, EventArgs args)
	{
		if (!MetricGroupsRadioButton.Checked)
		{
			StandardGroupsRadioButton.Checked = false;
			MetricGroupsRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricGroups = true;
			SetDecimalData();
		}
	}

	protected void OnMetricPowderWeightsClicked(object sender, EventArgs args)
	{
		if (!MetricPowderWeightsRadioButton.Checked)
		{
			StandardPowderWeightsRadioButton.Checked = false;
			MetricPowderWeightsRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricPowderWeights = true;
			SetDecimalData();
		}
	}

	protected void OnMetricPressuresClicked(object sender, EventArgs args)
	{
		if (!MetricPressuresRadioButton.Checked)
		{
			StandardPressuresRadioButton.Checked = false;
			MetricPressuresRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricPressures = true;
			m_MainForm.InitializeBallisticsTab();
		}
	}

	protected void OnMetricRangesClicked(object sender, EventArgs args)
	{
		if (!MetricRangesRadioButton.Checked)
		{
			StandardRangesRadioButton.Checked = false;
			MetricRangesRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricRanges = true;
			SetDecimalData();
		}
	}

	protected void OnMetricShotWeightsClicked(object sender, EventArgs args)
	{
		if (!MetricShotWeightsRadioButton.Checked)
		{
			StandardShotWeightsRadioButton.Checked = false;
			MetricShotWeightsRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricShotWeights = true;
			SetDecimalData();
		}
	}

	protected void OnMetricTemperaturesClicked(object sender, EventArgs args)
	{
		if (!MetricTemperaturesRadioButton.Checked)
		{
			StandardTemperaturesRadioButton.Checked = false;
			MetricTemperaturesRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricTemperatures = true;
			m_MainForm.InitializeBallisticsTab();
		}
	}

	protected void OnMetricVelocitiesClicked(object sender, EventArgs args)
	{
		if (!MetricVelocitiesRadioButton.Checked)
		{
			StandardVelocitiesRadioButton.Checked = false;
			MetricVelocitiesRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricVelocities = true;
			SetDecimalData();
		}
	}

	protected void OnMetricWeightsClicked(object sender, EventArgs args)
	{
		if (!MetricPowderWeightsRadioButton.Checked)
		{
			StandardPowderWeightsRadioButton.Checked = false;
			MetricPowderWeightsRadioButton.Checked = true;
			m_DataFiles.Preferences.MetricBulletWeights = true;
			SetDecimalData();
		}
	}

	protected void OnPowderWeightOneDecimalRadioButtonClicked(object sender, EventArgs args)
	{
		if (!PowderWeightOneDecimalRadioButton.Checked)
		{
			m_DataFiles.Preferences.PowderWeightDecimals = 1;
		}
		SetDecimalData();
	}

	protected void OnPowderWeightThreeDecimalsRadioButtonClicked(object sender, EventArgs args)
	{
		if (!PowderWeightThreeDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.PowderWeightDecimals = 3;
		}
		SetDecimalData();
	}

	protected void OnPowderWeightTwoDecimalsRadioButtonClicked(object sender, EventArgs args)
	{
		if (!PowderWeightTwoDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.PowderWeightDecimals = 2;
		}
		SetDecimalData();
	}

	protected void OnReloadKeepDaysChanged(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.ReloadKeepDays = ReloadKeepDaysTextBox.Value;
		UpdateButtons();
	}

	protected void OnRestoreBackupClicked(object sender, EventArgs args)
	{
		m_MainForm.RestoreBackup();
	}

	protected void OnShotWeightOneDecimalRadioButtonClicked(object sender, EventArgs args)
	{
		if (!ShotWeightOneDecimalRadioButton.Checked)
		{
			m_DataFiles.Preferences.ShotWeightDecimals = 1;
		}
		SetDecimalData();
	}

	protected void OnShotWeightThreeDecimalsRadioButtonClicked(object sender, EventArgs args)
	{
		if (!ShotWeightThreeDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.ShotWeightDecimals = 3;
		}
		SetDecimalData();
	}

	protected void OnShotWeightTwoDecimalsRadioButtonClicked(object sender, EventArgs args)
	{
		if (!ShotWeightTwoDecimalsRadioButton.Checked)
		{
			m_DataFiles.Preferences.ShotWeightDecimals = 2;
		}
		SetDecimalData();
	}

	protected void OnStandardAltitudesClicked(object sender, EventArgs args)
	{
		if (!StandardAltitudesRadioButton.Checked)
		{
			StandardAltitudesRadioButton.Checked = true;
			MetricAltitudesRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricAltitudes = false;
			m_MainForm.InitializeBallisticsTab();
		}
	}

	protected void OnStandardBulletWeightClicked(object sender, EventArgs args)
	{
		if (!StandardBulletWeightsRadioButton.Checked)
		{
			StandardBulletWeightsRadioButton.Checked = true;
			MetricBulletWeightsRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricBulletWeights = MetricBulletWeightsRadioButton.Checked;
			SetDecimalData();
			m_MainForm.InitializeAllTabs();
		}
	}

	protected void OnStandardCanClicked(object sender, EventArgs args)
	{
		if (!StandardCanWeightsRadioButton.Checked)
		{
			StandardCanWeightsRadioButton.Checked = true;
			MetricCanWeightsRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricCanWeights = false;
			SetDecimalData();
		}
	}

	protected void OnStandardDimensionsClicked(object sender, EventArgs args)
	{
		if (!StandardDimensionsRadioButton.Checked)
		{
			StandardDimensionsRadioButton.Checked = true;
			MetricDimensionsRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricDimensions = false;
			SetDecimalData();
		}
	}

	protected void OnStandardFirearmsClicked(object sender, EventArgs args)
	{
		if (!StandardFirearmsRadioButton.Checked)
		{
			StandardFirearmsRadioButton.Checked = true;
			MetricFirearmsRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricFirearms = false;
			SetDecimalData();
		}
	}

	protected void OnStandardGroupsClicked(object sender, EventArgs args)
	{
		if (!StandardGroupsRadioButton.Checked)
		{
			StandardGroupsRadioButton.Checked = true;
			MetricGroupsRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricGroups = false;
			SetDecimalData();
		}
	}

	protected void OnStandardPowderWeightsClicked(object sender, EventArgs args)
	{
		if (!StandardPowderWeightsRadioButton.Checked)
		{
			StandardPowderWeightsRadioButton.Checked = true;
			MetricPowderWeightsRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricPowderWeights = false;
			SetDecimalData();
		}
	}

	protected void OnStandardPressuresClicked(object sender, EventArgs args)
	{
		if (!StandardPressuresRadioButton.Checked)
		{
			StandardPressuresRadioButton.Checked = true;
			MetricPressuresRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricPressures = false;
			m_MainForm.InitializeBallisticsTab();
		}
	}

	protected void OnStandardRangesClicked(object sender, EventArgs args)
	{
		if (!StandardRangesRadioButton.Checked)
		{
			StandardRangesRadioButton.Checked = true;
			MetricRangesRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricRanges = false;
			SetDecimalData();
		}
	}

	protected void OnStandardShotWeightsClicked(object sender, EventArgs args)
	{
		if (!StandardShotWeightsRadioButton.Checked)
		{
			StandardShotWeightsRadioButton.Checked = true;
			MetricShotWeightsRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricShotWeights = false;
			SetDecimalData();
		}
	}

	protected void OnStandardTemperaturesClicked(object sender, EventArgs args)
	{
		if (!StandardTemperaturesRadioButton.Checked)
		{
			StandardTemperaturesRadioButton.Checked = true;
			MetricTemperaturesRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricTemperatures = false;
			m_MainForm.InitializeBallisticsTab();
		}
	}

	protected void OnStandardVelocitiesClicked(object sender, EventArgs args)
	{
		if (!StandardVelocitiesRadioButton.Checked)
		{
			StandardVelocitiesRadioButton.Checked = true;
			MetricVelocitiesRadioButton.Checked = false;
			m_DataFiles.Preferences.MetricVelocities = false;
			SetDecimalData();
		}
	}

	protected void OnTaxRateChanged(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.TaxRate = TaxRateTextBox.Value;
		UpdateButtons();
	}

	protected void OnToolTipsClicked(object sender, EventArgs args)
	{
		ToolTipsCheckBox.Checked = !ToolTipsCheckBox.Checked;
		m_DataFiles.Preferences.ToolTips = ToolTipsCheckBox.Checked;
		UpdateButtons();
	}

	protected void OnTrackInventoryClicked(object sender, EventArgs args)
	{
		if (TrackInventoryCheckBox.Checked)
		{
			int activityCount = m_DataFiles.ActivityCount;
			if (activityCount > 0 && MessageBox.Show(string.Format("WARNING: There {0} been {1:G0} activity entr{2} applied to your inventory.\n\n", (activityCount != 1) ? "have" : "has", activityCount, (activityCount != 1) ? "ies" : "y") + string.Format("Turning Inventory Tracking off will result in the deletion of th{0} entr{1}.\n\nAre you sure you want to turn Inventory Tracking off?", (activityCount != 1) ? "ese" : "is", (activityCount != 1) ? "ies" : "y"), "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
			{
				return;
			}
			m_DataFiles.ResetTransactions();
			bool flag = true;
			while (flag)
			{
				flag = false;
				foreach (cAmmo ammo in m_DataFiles.AmmoList)
				{
					if (ammo.BatchID != 0)
					{
						m_DataFiles.AmmoList.Remove(ammo);
						flag = true;
						break;
					}
				}
			}
			foreach (cBatch batch in m_DataFiles.BatchList)
			{
				batch.TrackInventory = false;
			}
			m_DataFiles.Preferences.LastTransaction = null;
			m_DataFiles.Preferences.LastAddStockReason = "";
			m_DataFiles.Preferences.LastActivity = cTransaction.eTransactionType.SetStockLevel;
			m_DataFiles.Preferences.LastFiredLocation = "";
			m_DataFiles.Preferences.LastPurchaseSource = "";
			m_DataFiles.Preferences.LastReduceStockReason = "";
			m_DataFiles.Preferences.LastTransactionSelected = null;
			m_DataFiles.Save();
		}
		else
		{
			string text = string.Format("WARNING: Turning Inventory Tracking on will dramatically change the way {0} operates.  You may want to view the {0} Tutorial on Inventory Control before turning it on.", Application.ProductName);
			if (m_DataFiles.BatchList.Count > 0)
			{
				text += string.Format("\n\nNOTE: You currently have {0:G0} batch{1} in your database.  ", m_DataFiles.BatchList.Count, (m_DataFiles.BatchList.Count != 1) ? "es" : "");
				text += string.Format("Th{0} batch{1} will not be tracked in inventory.  ", (m_DataFiles.BatchList.Count != 1) ? "ese" : "is", (m_DataFiles.BatchList.Count != 1) ? "es" : "");
				text += "Only batches entered from this point forward will increase or decrease costs and on-hand quantities of supplies and reloaded ammo.";
			}
			text += "\n\nAre you sure you want to turn Inventory Tracking on?";
			if (MessageBox.Show(text, "Application Change Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
			{
				return;
			}
		}
		TrackInventoryCheckBox.Checked = !TrackInventoryCheckBox.Checked;
		m_DataFiles.Preferences.TrackInventory = TrackInventoryCheckBox.Checked;
		m_MainForm.InitializeAllTabs();
		UpdateButtons();
	}

	protected void OnTrackReloadsClicked(object sender, EventArgs args)
	{
		TrackReloadsCheckBox.Checked = !TrackReloadsCheckBox.Checked;
		m_DataFiles.Preferences.TrackReloads = TrackReloadsCheckBox.Checked;
		m_MainForm.PopulateAmmoListView();
		UpdateButtons();
	}

	protected void OnUseLastPurchaseClicked(object sender, EventArgs args)
	{
		UseLastPurchaseRadioButton.Checked = !UseLastPurchaseRadioButton.Checked;
		AverageCostsRadioButton.Checked = !UseLastPurchaseRadioButton.Checked;
		m_DataFiles.Preferences.UseLastPurchase = UseLastPurchaseRadioButton.Checked;
		m_MainForm.InitializeSuppliesTab();
		m_MainForm.InitializeAmmoTab();
		UpdateButtons();
	}

	private void PopulateBackupGroup()
	{
		if (m_DataFiles.Preferences.AutoSaveTime < 300000)
		{
			m_DataFiles.Preferences.AutoSaveTime = 300000;
		}
		AutoSaveTextBox.Text = $"{m_DataFiles.Preferences.AutoSaveTime / 60000:G0}";
		AutoBackupCheckBox.Checked = m_DataFiles.Preferences.AutoBackup;
		BackupKeepDaysTextBox.Text = $"{m_DataFiles.Preferences.BackupKeepDays:G0}";
		if (m_DataFiles.Preferences.BackupFolder == null)
		{
			m_DataFiles.Preferences.BackupFolder = Environment.SystemDirectory;
		}
		BackupFolderTextBox.Text = Path.GetFullPath(m_DataFiles.Preferences.BackupFolder);
		PopulateDataEntryDecimals();
	}

	private void PopulateDataFolderGroup()
	{
		m_DataFiles.Preferences.EnforceLocalFolders();
		DataFolderTextBox.Text = m_DataFiles.GetDataPath();
	}

	private void PopulateDataEntryGroup()
	{
		AutoCheckCheckBox.Checked = m_DataFiles.Preferences.AutoCheck;
		AutoCheckNonZeroCheckBox.Checked = m_DataFiles.Preferences.AutoCheckNonZero;
		ToolTipsCheckBox.Checked = m_DataFiles.Preferences.ToolTips;
		StandardAltitudesRadioButton.Checked = !m_DataFiles.Preferences.MetricAltitudes;
		MetricAltitudesRadioButton.Checked = !StandardAltitudesRadioButton.Checked;
		StandardBulletWeightsRadioButton.Checked = !m_DataFiles.Preferences.MetricBulletWeights;
		MetricBulletWeightsRadioButton.Checked = !StandardBulletWeightsRadioButton.Checked;
		StandardCanWeightsRadioButton.Checked = !m_DataFiles.Preferences.MetricCanWeights;
		MetricCanWeightsRadioButton.Checked = !StandardCanWeightsRadioButton.Checked;
		StandardDimensionsRadioButton.Checked = !m_DataFiles.Preferences.MetricDimensions;
		MetricDimensionsRadioButton.Checked = !StandardDimensionsRadioButton.Checked;
		StandardFirearmsRadioButton.Checked = !m_DataFiles.Preferences.MetricFirearms;
		MetricFirearmsRadioButton.Checked = !StandardFirearmsRadioButton.Checked;
		StandardGroupsRadioButton.Checked = !m_DataFiles.Preferences.MetricGroups;
		MetricGroupsRadioButton.Checked = !StandardGroupsRadioButton.Checked;
		StandardPowderWeightsRadioButton.Checked = !m_DataFiles.Preferences.MetricPowderWeights;
		MetricPowderWeightsRadioButton.Checked = !StandardPowderWeightsRadioButton.Checked;
		StandardPressuresRadioButton.Checked = !m_DataFiles.Preferences.MetricPressures;
		MetricPressuresRadioButton.Checked = !StandardPressuresRadioButton.Checked;
		StandardRangesRadioButton.Checked = !m_DataFiles.Preferences.MetricRanges;
		MetricRangesRadioButton.Checked = !StandardRangesRadioButton.Checked;
		StandardShotWeightsRadioButton.Checked = !m_DataFiles.Preferences.MetricShotWeights;
		MetricShotWeightsRadioButton.Checked = !StandardShotWeightsRadioButton.Checked;
		StandardTemperaturesRadioButton.Checked = !m_DataFiles.Preferences.MetricTemperatures;
		MetricTemperaturesRadioButton.Checked = !StandardTemperaturesRadioButton.Checked;
		StandardVelocitiesRadioButton.Checked = !m_DataFiles.Preferences.MetricVelocities;
		MetricVelocitiesRadioButton.Checked = !StandardVelocitiesRadioButton.Checked;
	}

	private void PopulateDataEntryDecimals()
	{
		if (m_DataFiles.Preferences.MetricDimensions)
		{
			DimensionOneDecimalRadioButton.Enabled = true;
			DimensionTwoDecimalsRadioButton.Enabled = true;
			DimensionThreeDecimalsRadioButton.Enabled = false;
			DimensionFourDecimalsRadioButton.Enabled = false;
			if (m_DataFiles.Preferences.DimensionDecimals > 2)
			{
				m_DataFiles.Preferences.DimensionDecimals = 2;
			}
		}
		else
		{
			DimensionOneDecimalRadioButton.Enabled = false;
			DimensionTwoDecimalsRadioButton.Enabled = false;
			DimensionThreeDecimalsRadioButton.Enabled = true;
			DimensionFourDecimalsRadioButton.Enabled = true;
			if (m_DataFiles.Preferences.DimensionDecimals < 3)
			{
				m_DataFiles.Preferences.DimensionDecimals = 3;
			}
		}
		switch (m_DataFiles.Preferences.DimensionDecimals)
		{
		case 1:
			DimensionOneDecimalRadioButton.Checked = true;
			DimensionTwoDecimalsRadioButton.Checked = false;
			DimensionThreeDecimalsRadioButton.Checked = false;
			DimensionFourDecimalsRadioButton.Checked = false;
			break;
		case 2:
			DimensionOneDecimalRadioButton.Checked = false;
			DimensionTwoDecimalsRadioButton.Checked = true;
			DimensionThreeDecimalsRadioButton.Checked = false;
			DimensionFourDecimalsRadioButton.Checked = false;
			break;
		case 3:
			DimensionOneDecimalRadioButton.Checked = false;
			DimensionTwoDecimalsRadioButton.Checked = false;
			DimensionThreeDecimalsRadioButton.Checked = true;
			DimensionFourDecimalsRadioButton.Checked = false;
			break;
		case 4:
			DimensionOneDecimalRadioButton.Checked = false;
			DimensionTwoDecimalsRadioButton.Checked = false;
			DimensionThreeDecimalsRadioButton.Checked = false;
			DimensionFourDecimalsRadioButton.Checked = true;
			break;
		default:
			if (m_DataFiles.Preferences.MetricDimensions)
			{
				m_DataFiles.Preferences.DimensionDecimals = 2;
				DimensionOneDecimalRadioButton.Checked = false;
				DimensionTwoDecimalsRadioButton.Checked = true;
				DimensionThreeDecimalsRadioButton.Checked = false;
				DimensionFourDecimalsRadioButton.Checked = false;
			}
			else
			{
				m_DataFiles.Preferences.DimensionDecimals = 3;
				DimensionOneDecimalRadioButton.Checked = false;
				DimensionTwoDecimalsRadioButton.Checked = false;
				DimensionThreeDecimalsRadioButton.Checked = true;
				DimensionFourDecimalsRadioButton.Checked = false;
			}
			break;
		}
		if (m_DataFiles.Preferences.BulletWeightDecimals == 2)
		{
			BulletWeightOneDecimalRadioButton.Checked = false;
			BulletWeightTwoDecimalsRadioButton.Checked = true;
		}
		else
		{
			m_DataFiles.Preferences.BulletWeightDecimals = 1;
			BulletWeightOneDecimalRadioButton.Checked = true;
			BulletWeightTwoDecimalsRadioButton.Checked = false;
		}
		switch (m_DataFiles.Preferences.PowderWeightDecimals)
		{
		case 2:
			PowderWeightOneDecimalRadioButton.Checked = false;
			PowderWeightTwoDecimalsRadioButton.Checked = true;
			PowderWeightThreeDecimalsRadioButton.Checked = false;
			break;
		case 3:
			PowderWeightOneDecimalRadioButton.Checked = false;
			PowderWeightTwoDecimalsRadioButton.Checked = false;
			PowderWeightThreeDecimalsRadioButton.Checked = true;
			break;
		default:
			m_DataFiles.Preferences.PowderWeightDecimals = 1;
			PowderWeightOneDecimalRadioButton.Checked = true;
			PowderWeightTwoDecimalsRadioButton.Checked = false;
			PowderWeightThreeDecimalsRadioButton.Checked = false;
			break;
		}
		switch (m_DataFiles.Preferences.CanWeightDecimals)
		{
		case 1:
			CanWeightZeroDecimalsRadioButton.Checked = false;
			CanWeightOneDecimalRadioButton.Checked = true;
			CanWeightTwoDecimalsRadioButton.Checked = false;
			CanWeightThreeDecimalsRadioButton.Checked = false;
			break;
		case 2:
			CanWeightZeroDecimalsRadioButton.Checked = false;
			CanWeightOneDecimalRadioButton.Checked = false;
			CanWeightTwoDecimalsRadioButton.Checked = true;
			CanWeightThreeDecimalsRadioButton.Checked = false;
			break;
		case 3:
			CanWeightZeroDecimalsRadioButton.Checked = false;
			CanWeightOneDecimalRadioButton.Checked = false;
			CanWeightTwoDecimalsRadioButton.Checked = false;
			CanWeightThreeDecimalsRadioButton.Checked = true;
			break;
		default:
			m_DataFiles.Preferences.CanWeightDecimals = 0;
			CanWeightZeroDecimalsRadioButton.Checked = true;
			CanWeightOneDecimalRadioButton.Checked = false;
			CanWeightTwoDecimalsRadioButton.Checked = false;
			CanWeightThreeDecimalsRadioButton.Checked = false;
			break;
		}
		switch (m_DataFiles.Preferences.ShotWeightDecimals)
		{
		case 2:
			ShotWeightOneDecimalRadioButton.Checked = false;
			ShotWeightTwoDecimalsRadioButton.Checked = true;
			ShotWeightThreeDecimalsRadioButton.Checked = false;
			break;
		case 3:
			ShotWeightOneDecimalRadioButton.Checked = false;
			ShotWeightTwoDecimalsRadioButton.Checked = false;
			ShotWeightThreeDecimalsRadioButton.Checked = true;
			break;
		default:
			m_DataFiles.Preferences.ShotWeightDecimals = 1;
			ShotWeightOneDecimalRadioButton.Checked = true;
			ShotWeightTwoDecimalsRadioButton.Checked = false;
			ShotWeightThreeDecimalsRadioButton.Checked = false;
			break;
		}
		switch (m_DataFiles.Preferences.FirearmDecimals)
		{
		case 1:
			FirearmZeroDecimalsRadioButton.Checked = false;
			FirearmOneDecimalRadioButton.Checked = true;
			FirearmTwoDecimalsRadioButton.Checked = false;
			FirearmThreeDecimalsRadioButton.Checked = false;
			break;
		case 2:
			FirearmZeroDecimalsRadioButton.Checked = false;
			FirearmOneDecimalRadioButton.Checked = false;
			FirearmTwoDecimalsRadioButton.Checked = true;
			FirearmThreeDecimalsRadioButton.Checked = false;
			break;
		case 3:
			FirearmZeroDecimalsRadioButton.Checked = false;
			FirearmOneDecimalRadioButton.Checked = false;
			FirearmTwoDecimalsRadioButton.Checked = false;
			FirearmThreeDecimalsRadioButton.Checked = true;
			break;
		default:
			m_DataFiles.Preferences.FirearmDecimals = 0;
			FirearmZeroDecimalsRadioButton.Checked = true;
			FirearmOneDecimalRadioButton.Checked = false;
			FirearmTwoDecimalsRadioButton.Checked = false;
			FirearmThreeDecimalsRadioButton.Checked = false;
			break;
		}
		switch (m_DataFiles.Preferences.GroupDecimals)
		{
		case 2:
			GroupOneDecimalRadioButton.Checked = false;
			GroupTwoDecimalsRadioButton.Checked = true;
			GroupThreeDecimalsRadioButton.Checked = false;
			break;
		case 3:
			GroupOneDecimalRadioButton.Checked = false;
			GroupTwoDecimalsRadioButton.Checked = false;
			GroupThreeDecimalsRadioButton.Checked = true;
			break;
		default:
			m_DataFiles.Preferences.GroupDecimals = 1;
			GroupOneDecimalRadioButton.Checked = true;
			GroupTwoDecimalsRadioButton.Checked = false;
			GroupThreeDecimalsRadioButton.Checked = false;
			break;
		}
	}

	private void PopulateInventoryGroup()
	{
		TrackInventoryCheckBox.Checked = m_DataFiles.Preferences.TrackInventory;
		UseLastPurchaseRadioButton.Checked = m_DataFiles.Preferences.UseLastPurchase;
		AverageCostsRadioButton.Checked = !m_DataFiles.Preferences.UseLastPurchase;
		IncludeTaxShippingCheckBox.Checked = m_DataFiles.Preferences.IncludeTaxShipping;
		IgnoreBrassCostCheckBox.Checked = m_DataFiles.Preferences.IgnoreBrassCost;
		TaxRateTextBox.Value = m_DataFiles.Preferences.TaxRate;
		CurrencyTextBox.Text = m_DataFiles.Preferences.Currency.ToString();
	}

	private void PopulatePreferences()
	{
		PopulateDataEntryGroup();
		PopulateInventoryGroup();
		PopulateBackupGroup();
		PopulateDataFolderGroup();
		UpdateButtons();
	}

	private void SetDecimalData()
	{
		PopulateDataEntryDecimals();
		m_MainForm.InitializeAllTabs();
	}

	private void SetStaticToolTips()
	{
		_ = m_DataFiles.Preferences.ToolTips;
	}

	private void UpdateButtons()
	{
		if (TrackInventoryCheckBox.Checked)
		{
			TrackReloadsCheckBox.Checked = m_DataFiles.Preferences.TrackReloads;
			TrackReloadsCheckBox.Enabled = true;
			UseLastPurchaseRadioButton.Checked = m_DataFiles.Preferences.UseLastPurchase;
			UseLastPurchaseRadioButton.Enabled = true;
			AverageCostsRadioButton.Checked = m_DataFiles.Preferences.AverageCosts;
			AverageCostsRadioButton.Enabled = true;
			IncludeTaxShippingCheckBox.Checked = m_DataFiles.Preferences.IncludeTaxShipping;
			IncludeTaxShippingCheckBox.Enabled = true;
			CostCalculationsLabel.Enabled = true;
		}
		else
		{
			TrackReloadsCheckBox.Checked = false;
			TrackReloadsCheckBox.Enabled = false;
			UseLastPurchaseRadioButton.Checked = false;
			UseLastPurchaseRadioButton.Enabled = false;
			AverageCostsRadioButton.Checked = false;
			AverageCostsRadioButton.Enabled = false;
			IncludeTaxShippingCheckBox.Checked = false;
			IncludeTaxShippingCheckBox.Enabled = false;
			CostCalculationsLabel.Enabled = false;
		}
		if (TrackReloadsCheckBox.Checked)
		{
			ReloadKeepDaysLabel.Visible = true;
			ReloadKeepDaysLabel1.Visible = true;
			ReloadKeepDaysTextBox.Visible = true;
			ReloadKeepDaysTextBox.Value = m_DataFiles.Preferences.ReloadKeepDays;
		}
		else
		{
			ReloadKeepDaysLabel.Visible = false;
			ReloadKeepDaysLabel1.Visible = false;
			ReloadKeepDaysTextBox.Visible = false;
		}
		if (CurrencyTextBox.Text.Length < 1)
		{
			if (m_DataFiles.Preferences.Currency == null || m_DataFiles.Preferences.Currency.Length < 1)
			{
				m_DataFiles.Preferences.Currency = "$";
			}
			CurrencyTextBox.Text = m_DataFiles.Preferences.Currency;
		}
		m_DataFiles.Preferences.BackupOK = true;
		if (!VerifyFolder(m_DataFiles.Preferences.BackupFolder, 'B'))
		{
			BackupFolderTextBox.BackColor = Color.LightPink;
			m_DataFiles.Preferences.BackupOK = false;
		}
		else
		{
			BackupFolderTextBox.BackColor = SystemColors.Window;
		}
		int result = 0;
		int.TryParse(BackupKeepDaysTextBox.Text, out result);
		if (result == 0)
		{
			BackupKeepDaysTextBox.BackColor = Color.LightPink;
			m_DataFiles.Preferences.BackupOK = false;
		}
		else
		{
			BackupKeepDaysTextBox.BackColor = SystemColors.Window;
		}
		if (!m_DataFiles.Preferences.BackupOK)
		{
			AutoBackupCheckBox.Checked = false;
			AutoBackupCheckBox.Enabled = false;
		}
		else
		{
			AutoBackupCheckBox.Checked = m_DataFiles.Preferences.AutoBackup;
			AutoBackupCheckBox.Enabled = true;
		}
		BackupButton.Enabled = m_DataFiles.Preferences.BackupOK;
		RestoreBackupButton.Enabled = m_DataFiles.Preferences.BackupOK;
		m_DataFiles.Preferences.DataFolderOK = true;
		if (!VerifyFolder(m_DataFiles.Preferences.DataFolder, 'D'))
		{
			DataFolderTextBox.BackColor = Color.LightPink;
			m_DataFiles.Preferences.DataFolderOK = false;
		}
		else
		{
			DataFolderTextBox.BackColor = SystemColors.Window;
		}
	}

	private bool VerifyFolder(string strFolder, char chrType)
	{
		if (strFolder.Length == 0)
		{
			return false;
		}
		if (!new DirectoryInfo(strFolder).Exists)
		{
			return false;
		}
		return true;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReloadersWorkShop.cPreferencesForm));
		this.TaxRateLabel = new System.Windows.Forms.Label();
		this.CostCalculationsLabel = new System.Windows.Forms.Label();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.AutoCheckNonZeroCheckBox = new System.Windows.Forms.CheckBox();
		this.label1 = new System.Windows.Forms.Label();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.MetricPressuresRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardPressuresRadioButton = new System.Windows.Forms.RadioButton();
		this.label4 = new System.Windows.Forms.Label();
		this.MetricTemperaturesRadioButton = new System.Windows.Forms.RadioButton();
		this.label2 = new System.Windows.Forms.Label();
		this.StandardTemperaturesRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardAltitudesRadioButton = new System.Windows.Forms.RadioButton();
		this.label3 = new System.Windows.Forms.Label();
		this.MetricAltitudesRadioButton = new System.Windows.Forms.RadioButton();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.MetricShotWeightsRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardShotWeightsRadioButton = new System.Windows.Forms.RadioButton();
		this.label5 = new System.Windows.Forms.Label();
		this.MetricBulletWeightsRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardBulletWeightsRadioButton = new System.Windows.Forms.RadioButton();
		this.label71 = new System.Windows.Forms.Label();
		this.MetricCanWeightsRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardCanWeightsRadioButton = new System.Windows.Forms.RadioButton();
		this.MetricGroupsRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardGroupsRadioButton = new System.Windows.Forms.RadioButton();
		this.label69 = new System.Windows.Forms.Label();
		this.MetricFirearmsRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardFirearmsRadioButton = new System.Windows.Forms.RadioButton();
		this.label68 = new System.Windows.Forms.Label();
		this.MetricVelocitiesRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardVelocitiesRadioButton = new System.Windows.Forms.RadioButton();
		this.label63 = new System.Windows.Forms.Label();
		this.MetricRangesRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardRangesRadioButton = new System.Windows.Forms.RadioButton();
		this.label45 = new System.Windows.Forms.Label();
		this.MetricDimensionsRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardDimensionsRadioButton = new System.Windows.Forms.RadioButton();
		this.label44 = new System.Windows.Forms.Label();
		this.label43 = new System.Windows.Forms.Label();
		this.label42 = new System.Windows.Forms.Label();
		this.MetricPowderWeightsRadioButton = new System.Windows.Forms.RadioButton();
		this.StandardPowderWeightsRadioButton = new System.Windows.Forms.RadioButton();
		this.label41 = new System.Windows.Forms.Label();
		this.ToolTipsCheckBox = new System.Windows.Forms.CheckBox();
		this.AutoCheckCheckBox = new System.Windows.Forms.CheckBox();
		this.groupBox7 = new System.Windows.Forms.GroupBox();
		this.PowderWeightTwoDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.PowderWeightOneDecimalRadioButton = new System.Windows.Forms.RadioButton();
		this.PowderWeightThreeDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.ShotWeightTwoDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.ShotWeightOneDecimalRadioButton = new System.Windows.Forms.RadioButton();
		this.ShotWeightThreeDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.CanWeightThreeDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.GroupTwoDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.GroupOneDecimalRadioButton = new System.Windows.Forms.RadioButton();
		this.GroupThreeDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.FirearmTwoDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.FirearmZeroDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.FirearmOneDecimalRadioButton = new System.Windows.Forms.RadioButton();
		this.CanWeightTwoDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.CanWeightZeroDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.CanWeightOneDecimalRadioButton = new System.Windows.Forms.RadioButton();
		this.BulletWeightTwoDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.DimensionTwoDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.BulletWeightOneDecimalRadioButton = new System.Windows.Forms.RadioButton();
		this.DimensionOneDecimalRadioButton = new System.Windows.Forms.RadioButton();
		this.DimensionFourDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.DimensionThreeDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.InventoryGroupBox = new System.Windows.Forms.GroupBox();
		this.ReloadKeepDaysLabel1 = new System.Windows.Forms.Label();
		this.ReloadKeepDaysLabel = new System.Windows.Forms.Label();
		this.IncludeTaxShippingCheckBox = new System.Windows.Forms.CheckBox();
		this.IgnoreBrassCostCheckBox = new System.Windows.Forms.CheckBox();
		this.IgnoreBrassCostCheckBox.AutoCheck = false;
		this.IgnoreBrassCostCheckBox.AutoSize = true;
		this.IgnoreBrassCostCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.IgnoreBrassCostCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.IgnoreBrassCostCheckBox.Location = new System.Drawing.Point(12, 88);
		this.IgnoreBrassCostCheckBox.Name = "IgnoreBrassCostCheckBox";
		this.IgnoreBrassCostCheckBox.Size = new System.Drawing.Size(120, 17);
		this.IgnoreBrassCostCheckBox.TabIndex = 7;
		this.IgnoreBrassCostCheckBox.Text = "Ignore Brass Cost";
		this.IgnoreBrassCostCheckBox.UseVisualStyleBackColor = true;
		this.TrackReloadsCheckBox = new System.Windows.Forms.CheckBox();
		this.TrackInventoryCheckBox = new System.Windows.Forms.CheckBox();
		this.CurrencyTextBox = new System.Windows.Forms.TextBox();
		this.AverageCostsRadioButton = new System.Windows.Forms.RadioButton();
		this.UseLastPurchaseRadioButton = new System.Windows.Forms.RadioButton();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.AutoBackupCheckBox = new System.Windows.Forms.CheckBox();
		this.BackupKeepDaysTextBox = new System.Windows.Forms.TextBox();
		this.BackupFolderButton = new System.Windows.Forms.Button();
		this.BackupFolderTextBox = new System.Windows.Forms.TextBox();
		this.label48 = new System.Windows.Forms.Label();
		this.RestoreBackupButton = new System.Windows.Forms.Button();
		this.BackupButton = new System.Windows.Forms.Button();
		this.CloseButton = new System.Windows.Forms.Button();
		this.groupBox5 = new System.Windows.Forms.GroupBox();
		this.MoveDataButton = new System.Windows.Forms.Button();
		this.DataFolderButton = new System.Windows.Forms.Button();
		this.label6 = new System.Windows.Forms.Label();
		this.DataFolderTextBox = new System.Windows.Forms.TextBox();
		this.FirearmThreeDecimalsRadioButton = new System.Windows.Forms.RadioButton();
		this.AutoSaveTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.ReloadKeepDaysTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.TaxRateTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		this.groupBox3.SuspendLayout();
		this.groupBox4.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox7.SuspendLayout();
		this.InventoryGroupBox.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.groupBox5.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0, 1);
		label.Location = new System.Drawing.Point(64, 153);
		label.Name = "label55";
		label.Size = new System.Drawing.Size(89, 13);
		label.TabIndex = 17;
		label.Text = "Currency Symbol:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(139, 80);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label52";
		label2.Size = new System.Drawing.Size(29, 13);
		label2.TabIndex = 20;
		label2.Text = "days";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(7, 80);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label53";
		label3.Size = new System.Drawing.Size(94, 13);
		label3.TabIndex = 19;
		label3.Text = "Keep backups for:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(132, 30);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label50";
		label4.Size = new System.Drawing.Size(129, 13);
		label4.TabIndex = 17;
		label4.Text = "minutes (5 to 60 inclusive)";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(7, 30);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label49";
		label5.Size = new System.Drawing.Size(87, 13);
		label5.TabIndex = 15;
		label5.Text = "AutoSave Every:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0, 1);
		label6.Location = new System.Drawing.Point(201, 128);
		label6.Name = "TaxRatePercentLabel";
		label6.Size = new System.Drawing.Size(15, 13);
		label6.TabIndex = 14;
		label6.Text = "%";
		this.TaxRateLabel.AutoSize = true;
		this.TaxRateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TaxRateLabel.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0, 1);
		this.TaxRateLabel.Location = new System.Drawing.Point(61, 128);
		this.TaxRateLabel.Name = "TaxRateLabel";
		this.TaxRateLabel.Size = new System.Drawing.Size(91, 13);
		this.TaxRateLabel.TabIndex = 4;
		this.TaxRateLabel.Text = "Default Tax Rate:";
		this.CostCalculationsLabel.AutoSize = true;
		this.CostCalculationsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CostCalculationsLabel.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0, 1);
		this.CostCalculationsLabel.Location = new System.Drawing.Point(31, 63);
		this.CostCalculationsLabel.Name = "CostCalculationsLabel";
		this.CostCalculationsLabel.Size = new System.Drawing.Size(121, 13);
		this.CostCalculationsLabel.TabIndex = 1;
		this.CostCalculationsLabel.Text = "When calculating costs:";
		this.groupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.groupBox3.Controls.Add(this.AutoCheckNonZeroCheckBox);
		this.groupBox3.Controls.Add(this.label1);
		this.groupBox3.Controls.Add(this.groupBox4);
		this.groupBox3.Controls.Add(this.groupBox2);
		this.groupBox3.Controls.Add(this.ToolTipsCheckBox);
		this.groupBox3.Controls.Add(this.AutoCheckCheckBox);
		this.groupBox3.Controls.Add(this.groupBox7);
		this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox3.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox3.Location = new System.Drawing.Point(12, 12);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(581, 456);
		this.groupBox3.TabIndex = 0;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "Data Entry";
		this.AutoCheckNonZeroCheckBox.AutoCheck = false;
		this.AutoCheckNonZeroCheckBox.AutoSize = true;
		this.AutoCheckNonZeroCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AutoCheckNonZeroCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AutoCheckNonZeroCheckBox.Location = new System.Drawing.Point(242, 22);
		this.AutoCheckNonZeroCheckBox.Name = "AutoCheckNonZeroCheckBox";
		this.AutoCheckNonZeroCheckBox.Size = new System.Drawing.Size(245, 17);
		this.AutoCheckNonZeroCheckBox.TabIndex = 28;
		this.AutoCheckNonZeroCheckBox.Text = "Auto Check Supplies with Non-Zero Quantities";
		this.AutoCheckNonZeroCheckBox.UseVisualStyleBackColor = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(146, 431);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(301, 13);
		this.label1.TabIndex = 27;
		this.label1.Text = "Note: Rounding errors possible during conversion.";
		this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.groupBox4.Controls.Add(this.MetricPressuresRadioButton);
		this.groupBox4.Controls.Add(this.StandardPressuresRadioButton);
		this.groupBox4.Controls.Add(this.label4);
		this.groupBox4.Controls.Add(this.MetricTemperaturesRadioButton);
		this.groupBox4.Controls.Add(this.label2);
		this.groupBox4.Controls.Add(this.StandardTemperaturesRadioButton);
		this.groupBox4.Controls.Add(this.StandardAltitudesRadioButton);
		this.groupBox4.Controls.Add(this.label3);
		this.groupBox4.Controls.Add(this.MetricAltitudesRadioButton);
		this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox4.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox4.Location = new System.Drawing.Point(6, 322);
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.Size = new System.Drawing.Size(569, 100);
		this.groupBox4.TabIndex = 3;
		this.groupBox4.TabStop = false;
		this.groupBox4.Text = "Atmospheric Data";
		this.MetricPressuresRadioButton.AutoCheck = false;
		this.MetricPressuresRadioButton.AutoSize = true;
		this.MetricPressuresRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricPressuresRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricPressuresRadioButton.Location = new System.Drawing.Point(192, 69);
		this.MetricPressuresRadioButton.Name = "MetricPressuresRadioButton";
		this.MetricPressuresRadioButton.Size = new System.Drawing.Size(62, 17);
		this.MetricPressuresRadioButton.TabIndex = 5;
		this.MetricPressuresRadioButton.TabStop = true;
		this.MetricPressuresRadioButton.Text = "Millibars";
		this.MetricPressuresRadioButton.UseVisualStyleBackColor = true;
		this.StandardPressuresRadioButton.AutoCheck = false;
		this.StandardPressuresRadioButton.AutoSize = true;
		this.StandardPressuresRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardPressuresRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardPressuresRadioButton.Location = new System.Drawing.Point(93, 69);
		this.StandardPressuresRadioButton.Name = "StandardPressuresRadioButton";
		this.StandardPressuresRadioButton.Size = new System.Drawing.Size(50, 17);
		this.StandardPressuresRadioButton.TabIndex = 4;
		this.StandardPressuresRadioButton.TabStop = true;
		this.StandardPressuresRadioButton.Text = "in Hg";
		this.StandardPressuresRadioButton.UseVisualStyleBackColor = true;
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label4.Location = new System.Drawing.Point(28, 71);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(56, 13);
		this.label4.TabIndex = 34;
		this.label4.Text = "Pressures:";
		this.MetricTemperaturesRadioButton.AutoCheck = false;
		this.MetricTemperaturesRadioButton.AutoSize = true;
		this.MetricTemperaturesRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricTemperaturesRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricTemperaturesRadioButton.Location = new System.Drawing.Point(192, 46);
		this.MetricTemperaturesRadioButton.Name = "MetricTemperaturesRadioButton";
		this.MetricTemperaturesRadioButton.Size = new System.Drawing.Size(74, 17);
		this.MetricTemperaturesRadioButton.TabIndex = 3;
		this.MetricTemperaturesRadioButton.TabStop = true;
		this.MetricTemperaturesRadioButton.Text = "Celsius (C)";
		this.MetricTemperaturesRadioButton.UseVisualStyleBackColor = true;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(34, 25);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(50, 13);
		this.label2.TabIndex = 28;
		this.label2.Text = "Altitudes:";
		this.StandardTemperaturesRadioButton.AutoCheck = false;
		this.StandardTemperaturesRadioButton.AutoSize = true;
		this.StandardTemperaturesRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardTemperaturesRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardTemperaturesRadioButton.Location = new System.Drawing.Point(93, 46);
		this.StandardTemperaturesRadioButton.Name = "StandardTemperaturesRadioButton";
		this.StandardTemperaturesRadioButton.Size = new System.Drawing.Size(90, 17);
		this.StandardTemperaturesRadioButton.TabIndex = 2;
		this.StandardTemperaturesRadioButton.TabStop = true;
		this.StandardTemperaturesRadioButton.Text = "Fahrenheit (F)";
		this.StandardTemperaturesRadioButton.UseVisualStyleBackColor = true;
		this.StandardAltitudesRadioButton.AutoCheck = false;
		this.StandardAltitudesRadioButton.AutoSize = true;
		this.StandardAltitudesRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardAltitudesRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardAltitudesRadioButton.Location = new System.Drawing.Point(93, 23);
		this.StandardAltitudesRadioButton.Name = "StandardAltitudesRadioButton";
		this.StandardAltitudesRadioButton.Size = new System.Drawing.Size(61, 17);
		this.StandardAltitudesRadioButton.TabIndex = 0;
		this.StandardAltitudesRadioButton.TabStop = true;
		this.StandardAltitudesRadioButton.Text = "Feet (ft)";
		this.StandardAltitudesRadioButton.UseVisualStyleBackColor = true;
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(12, 48);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(75, 13);
		this.label3.TabIndex = 31;
		this.label3.Text = "Temperatures:";
		this.MetricAltitudesRadioButton.AutoCheck = false;
		this.MetricAltitudesRadioButton.AutoSize = true;
		this.MetricAltitudesRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricAltitudesRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricAltitudesRadioButton.Location = new System.Drawing.Point(192, 23);
		this.MetricAltitudesRadioButton.Name = "MetricAltitudesRadioButton";
		this.MetricAltitudesRadioButton.Size = new System.Drawing.Size(74, 17);
		this.MetricAltitudesRadioButton.TabIndex = 1;
		this.MetricAltitudesRadioButton.TabStop = true;
		this.MetricAltitudesRadioButton.Text = "Meters (m)";
		this.MetricAltitudesRadioButton.UseVisualStyleBackColor = true;
		this.groupBox2.Controls.Add(this.MetricShotWeightsRadioButton);
		this.groupBox2.Controls.Add(this.StandardShotWeightsRadioButton);
		this.groupBox2.Controls.Add(this.label5);
		this.groupBox2.Controls.Add(this.MetricBulletWeightsRadioButton);
		this.groupBox2.Controls.Add(this.StandardBulletWeightsRadioButton);
		this.groupBox2.Controls.Add(this.label71);
		this.groupBox2.Controls.Add(this.MetricCanWeightsRadioButton);
		this.groupBox2.Controls.Add(this.StandardCanWeightsRadioButton);
		this.groupBox2.Controls.Add(this.MetricGroupsRadioButton);
		this.groupBox2.Controls.Add(this.StandardGroupsRadioButton);
		this.groupBox2.Controls.Add(this.label69);
		this.groupBox2.Controls.Add(this.MetricFirearmsRadioButton);
		this.groupBox2.Controls.Add(this.StandardFirearmsRadioButton);
		this.groupBox2.Controls.Add(this.label68);
		this.groupBox2.Controls.Add(this.MetricVelocitiesRadioButton);
		this.groupBox2.Controls.Add(this.StandardVelocitiesRadioButton);
		this.groupBox2.Controls.Add(this.label63);
		this.groupBox2.Controls.Add(this.MetricRangesRadioButton);
		this.groupBox2.Controls.Add(this.StandardRangesRadioButton);
		this.groupBox2.Controls.Add(this.label45);
		this.groupBox2.Controls.Add(this.MetricDimensionsRadioButton);
		this.groupBox2.Controls.Add(this.StandardDimensionsRadioButton);
		this.groupBox2.Controls.Add(this.label44);
		this.groupBox2.Controls.Add(this.label43);
		this.groupBox2.Controls.Add(this.label42);
		this.groupBox2.Controls.Add(this.MetricPowderWeightsRadioButton);
		this.groupBox2.Controls.Add(this.StandardPowderWeightsRadioButton);
		this.groupBox2.Controls.Add(this.label41);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(6, 79);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(354, 237);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Measurements";
		this.MetricShotWeightsRadioButton.AutoCheck = false;
		this.MetricShotWeightsRadioButton.AutoSize = true;
		this.MetricShotWeightsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricShotWeightsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricShotWeightsRadioButton.Location = new System.Drawing.Point(236, 124);
		this.MetricShotWeightsRadioButton.Name = "MetricShotWeightsRadioButton";
		this.MetricShotWeightsRadioButton.Size = new System.Drawing.Size(70, 17);
		this.MetricShotWeightsRadioButton.TabIndex = 31;
		this.MetricShotWeightsRadioButton.TabStop = true;
		this.MetricShotWeightsRadioButton.Text = "Grams (g)";
		this.MetricShotWeightsRadioButton.UseVisualStyleBackColor = true;
		this.StandardShotWeightsRadioButton.AutoCheck = false;
		this.StandardShotWeightsRadioButton.AutoSize = true;
		this.StandardShotWeightsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardShotWeightsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardShotWeightsRadioButton.Location = new System.Drawing.Point(137, 124);
		this.StandardShotWeightsRadioButton.Name = "StandardShotWeightsRadioButton";
		this.StandardShotWeightsRadioButton.Size = new System.Drawing.Size(82, 17);
		this.StandardShotWeightsRadioButton.TabIndex = 30;
		this.StandardShotWeightsRadioButton.TabStop = true;
		this.StandardShotWeightsRadioButton.Text = "Ounces (oz)";
		this.StandardShotWeightsRadioButton.UseVisualStyleBackColor = true;
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label5.Location = new System.Drawing.Point(9, 126);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(120, 13);
		this.label5.TabIndex = 29;
		this.label5.Text = "Shotshell Shot Weights:";
		this.MetricBulletWeightsRadioButton.AutoCheck = false;
		this.MetricBulletWeightsRadioButton.AutoSize = true;
		this.MetricBulletWeightsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricBulletWeightsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricBulletWeightsRadioButton.Location = new System.Drawing.Point(236, 61);
		this.MetricBulletWeightsRadioButton.Name = "MetricBulletWeightsRadioButton";
		this.MetricBulletWeightsRadioButton.Size = new System.Drawing.Size(70, 17);
		this.MetricBulletWeightsRadioButton.TabIndex = 28;
		this.MetricBulletWeightsRadioButton.TabStop = true;
		this.MetricBulletWeightsRadioButton.Text = "Grams (g)";
		this.MetricBulletWeightsRadioButton.UseVisualStyleBackColor = true;
		this.StandardBulletWeightsRadioButton.AutoCheck = false;
		this.StandardBulletWeightsRadioButton.AutoSize = true;
		this.StandardBulletWeightsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardBulletWeightsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardBulletWeightsRadioButton.Location = new System.Drawing.Point(137, 61);
		this.StandardBulletWeightsRadioButton.Name = "StandardBulletWeightsRadioButton";
		this.StandardBulletWeightsRadioButton.Size = new System.Drawing.Size(73, 17);
		this.StandardBulletWeightsRadioButton.TabIndex = 27;
		this.StandardBulletWeightsRadioButton.TabStop = true;
		this.StandardBulletWeightsRadioButton.Text = "Grains (gr)";
		this.StandardBulletWeightsRadioButton.UseVisualStyleBackColor = true;
		this.label71.AutoSize = true;
		this.label71.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label71.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label71.Location = new System.Drawing.Point(21, 105);
		this.label71.Name = "label71";
		this.label71.Size = new System.Drawing.Size(110, 13);
		this.label71.TabIndex = 26;
		this.label71.Text = "Powder Can Weights:";
		this.MetricCanWeightsRadioButton.AutoCheck = false;
		this.MetricCanWeightsRadioButton.AutoSize = true;
		this.MetricCanWeightsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricCanWeightsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricCanWeightsRadioButton.Location = new System.Drawing.Point(236, 103);
		this.MetricCanWeightsRadioButton.Name = "MetricCanWeightsRadioButton";
		this.MetricCanWeightsRadioButton.Size = new System.Drawing.Size(77, 17);
		this.MetricCanWeightsRadioButton.TabIndex = 5;
		this.MetricCanWeightsRadioButton.TabStop = true;
		this.MetricCanWeightsRadioButton.Text = "Kilos (kilos)";
		this.MetricCanWeightsRadioButton.UseVisualStyleBackColor = true;
		this.StandardCanWeightsRadioButton.AutoCheck = false;
		this.StandardCanWeightsRadioButton.AutoSize = true;
		this.StandardCanWeightsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardCanWeightsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardCanWeightsRadioButton.Location = new System.Drawing.Point(137, 103);
		this.StandardCanWeightsRadioButton.Name = "StandardCanWeightsRadioButton";
		this.StandardCanWeightsRadioButton.Size = new System.Drawing.Size(83, 17);
		this.StandardCanWeightsRadioButton.TabIndex = 4;
		this.StandardCanWeightsRadioButton.TabStop = true;
		this.StandardCanWeightsRadioButton.Text = "Pounds (lbs)";
		this.StandardCanWeightsRadioButton.UseVisualStyleBackColor = true;
		this.MetricGroupsRadioButton.AutoCheck = false;
		this.MetricGroupsRadioButton.AutoSize = true;
		this.MetricGroupsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricGroupsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricGroupsRadioButton.Location = new System.Drawing.Point(236, 166);
		this.MetricGroupsRadioButton.Name = "MetricGroupsRadioButton";
		this.MetricGroupsRadioButton.Size = new System.Drawing.Size(103, 17);
		this.MetricGroupsRadioButton.TabIndex = 9;
		this.MetricGroupsRadioButton.TabStop = true;
		this.MetricGroupsRadioButton.Text = "Centimeters (cm)";
		this.MetricGroupsRadioButton.UseVisualStyleBackColor = true;
		this.StandardGroupsRadioButton.AutoCheck = false;
		this.StandardGroupsRadioButton.AutoSize = true;
		this.StandardGroupsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardGroupsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardGroupsRadioButton.Location = new System.Drawing.Point(137, 166);
		this.StandardGroupsRadioButton.Name = "StandardGroupsRadioButton";
		this.StandardGroupsRadioButton.Size = new System.Drawing.Size(74, 17);
		this.StandardGroupsRadioButton.TabIndex = 8;
		this.StandardGroupsRadioButton.TabStop = true;
		this.StandardGroupsRadioButton.Text = "Inches (in)";
		this.StandardGroupsRadioButton.UseVisualStyleBackColor = true;
		this.label69.AutoSize = true;
		this.label69.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label69.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label69.Location = new System.Drawing.Point(64, 168);
		this.label69.Name = "label69";
		this.label69.Size = new System.Drawing.Size(67, 13);
		this.label69.TabIndex = 20;
		this.label69.Text = "Group Sizes:";
		this.MetricFirearmsRadioButton.AutoCheck = false;
		this.MetricFirearmsRadioButton.AutoSize = true;
		this.MetricFirearmsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricFirearmsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricFirearmsRadioButton.Location = new System.Drawing.Point(236, 145);
		this.MetricFirearmsRadioButton.Name = "MetricFirearmsRadioButton";
		this.MetricFirearmsRadioButton.Size = new System.Drawing.Size(103, 17);
		this.MetricFirearmsRadioButton.TabIndex = 7;
		this.MetricFirearmsRadioButton.TabStop = true;
		this.MetricFirearmsRadioButton.Text = "Centimeters (cm)";
		this.MetricFirearmsRadioButton.UseVisualStyleBackColor = true;
		this.StandardFirearmsRadioButton.AutoCheck = false;
		this.StandardFirearmsRadioButton.AutoSize = true;
		this.StandardFirearmsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardFirearmsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardFirearmsRadioButton.Location = new System.Drawing.Point(137, 145);
		this.StandardFirearmsRadioButton.Name = "StandardFirearmsRadioButton";
		this.StandardFirearmsRadioButton.Size = new System.Drawing.Size(74, 17);
		this.StandardFirearmsRadioButton.TabIndex = 6;
		this.StandardFirearmsRadioButton.TabStop = true;
		this.StandardFirearmsRadioButton.Text = "Inches (in)";
		this.StandardFirearmsRadioButton.UseVisualStyleBackColor = true;
		this.label68.AutoSize = true;
		this.label68.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label68.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label68.Location = new System.Drawing.Point(30, 147);
		this.label68.Name = "label68";
		this.label68.Size = new System.Drawing.Size(101, 13);
		this.label68.TabIndex = 16;
		this.label68.Text = "Firearm Dimensions:";
		this.MetricVelocitiesRadioButton.AutoCheck = false;
		this.MetricVelocitiesRadioButton.AutoSize = true;
		this.MetricVelocitiesRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricVelocitiesRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricVelocitiesRadioButton.Location = new System.Drawing.Point(236, 187);
		this.MetricVelocitiesRadioButton.Name = "MetricVelocitiesRadioButton";
		this.MetricVelocitiesRadioButton.Size = new System.Drawing.Size(76, 17);
		this.MetricVelocitiesRadioButton.TabIndex = 11;
		this.MetricVelocitiesRadioButton.TabStop = true;
		this.MetricVelocitiesRadioButton.Text = "m/s / KPH";
		this.MetricVelocitiesRadioButton.UseVisualStyleBackColor = true;
		this.StandardVelocitiesRadioButton.AutoCheck = false;
		this.StandardVelocitiesRadioButton.AutoSize = true;
		this.StandardVelocitiesRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardVelocitiesRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardVelocitiesRadioButton.Location = new System.Drawing.Point(137, 187);
		this.StandardVelocitiesRadioButton.Name = "StandardVelocitiesRadioButton";
		this.StandardVelocitiesRadioButton.Size = new System.Drawing.Size(74, 17);
		this.StandardVelocitiesRadioButton.TabIndex = 10;
		this.StandardVelocitiesRadioButton.TabStop = true;
		this.StandardVelocitiesRadioButton.Text = "fps / MPH";
		this.StandardVelocitiesRadioButton.UseVisualStyleBackColor = true;
		this.label63.AutoSize = true;
		this.label63.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label63.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label63.Location = new System.Drawing.Point(76, 189);
		this.label63.Name = "label63";
		this.label63.Size = new System.Drawing.Size(55, 13);
		this.label63.TabIndex = 13;
		this.label63.Text = "Velocities:";
		this.MetricRangesRadioButton.AutoCheck = false;
		this.MetricRangesRadioButton.AutoSize = true;
		this.MetricRangesRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricRangesRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricRangesRadioButton.Location = new System.Drawing.Point(236, 208);
		this.MetricRangesRadioButton.Name = "MetricRangesRadioButton";
		this.MetricRangesRadioButton.Size = new System.Drawing.Size(74, 17);
		this.MetricRangesRadioButton.TabIndex = 13;
		this.MetricRangesRadioButton.TabStop = true;
		this.MetricRangesRadioButton.Text = "Meters (m)";
		this.MetricRangesRadioButton.UseVisualStyleBackColor = true;
		this.StandardRangesRadioButton.AutoCheck = false;
		this.StandardRangesRadioButton.AutoSize = true;
		this.StandardRangesRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardRangesRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardRangesRadioButton.Location = new System.Drawing.Point(137, 208);
		this.StandardRangesRadioButton.Name = "StandardRangesRadioButton";
		this.StandardRangesRadioButton.Size = new System.Drawing.Size(77, 17);
		this.StandardRangesRadioButton.TabIndex = 12;
		this.StandardRangesRadioButton.TabStop = true;
		this.StandardRangesRadioButton.Text = "Yards (yds)";
		this.StandardRangesRadioButton.UseVisualStyleBackColor = true;
		this.label45.AutoSize = true;
		this.label45.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label45.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label45.Location = new System.Drawing.Point(84, 210);
		this.label45.Name = "label45";
		this.label45.Size = new System.Drawing.Size(47, 13);
		this.label45.TabIndex = 10;
		this.label45.Text = "Ranges:";
		this.MetricDimensionsRadioButton.AutoCheck = false;
		this.MetricDimensionsRadioButton.AutoSize = true;
		this.MetricDimensionsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricDimensionsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricDimensionsRadioButton.Location = new System.Drawing.Point(236, 41);
		this.MetricDimensionsRadioButton.Name = "MetricDimensionsRadioButton";
		this.MetricDimensionsRadioButton.Size = new System.Drawing.Size(98, 17);
		this.MetricDimensionsRadioButton.TabIndex = 1;
		this.MetricDimensionsRadioButton.TabStop = true;
		this.MetricDimensionsRadioButton.Text = "Millimeters (mm)";
		this.MetricDimensionsRadioButton.UseVisualStyleBackColor = true;
		this.StandardDimensionsRadioButton.AutoCheck = false;
		this.StandardDimensionsRadioButton.AutoSize = true;
		this.StandardDimensionsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardDimensionsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardDimensionsRadioButton.Location = new System.Drawing.Point(137, 40);
		this.StandardDimensionsRadioButton.Name = "StandardDimensionsRadioButton";
		this.StandardDimensionsRadioButton.Size = new System.Drawing.Size(74, 17);
		this.StandardDimensionsRadioButton.TabIndex = 0;
		this.StandardDimensionsRadioButton.TabStop = true;
		this.StandardDimensionsRadioButton.Text = "Inches (in)";
		this.StandardDimensionsRadioButton.UseVisualStyleBackColor = true;
		this.label44.AutoSize = true;
		this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label44.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label44.Location = new System.Drawing.Point(38, 42);
		this.label44.Name = "label44";
		this.label44.Size = new System.Drawing.Size(93, 13);
		this.label44.TabIndex = 7;
		this.label44.Text = "Bullet Dimensions:";
		this.label43.AutoSize = true;
		this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label43.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label43.Location = new System.Drawing.Point(34, 26);
		this.label43.Name = "label43";
		this.label43.Size = new System.Drawing.Size(88, 13);
		this.label43.TabIndex = 6;
		this.label43.Text = "Case, Cartridge &&";
		this.label42.AutoSize = true;
		this.label42.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label42.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label42.Location = new System.Drawing.Point(53, 63);
		this.label42.Name = "label42";
		this.label42.Size = new System.Drawing.Size(78, 13);
		this.label42.TabIndex = 3;
		this.label42.Text = "Bullet Weights:";
		this.MetricPowderWeightsRadioButton.AutoCheck = false;
		this.MetricPowderWeightsRadioButton.AutoSize = true;
		this.MetricPowderWeightsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MetricPowderWeightsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MetricPowderWeightsRadioButton.Location = new System.Drawing.Point(236, 82);
		this.MetricPowderWeightsRadioButton.Name = "MetricPowderWeightsRadioButton";
		this.MetricPowderWeightsRadioButton.Size = new System.Drawing.Size(70, 17);
		this.MetricPowderWeightsRadioButton.TabIndex = 3;
		this.MetricPowderWeightsRadioButton.TabStop = true;
		this.MetricPowderWeightsRadioButton.Text = "Grams (g)";
		this.MetricPowderWeightsRadioButton.UseVisualStyleBackColor = true;
		this.StandardPowderWeightsRadioButton.AutoCheck = false;
		this.StandardPowderWeightsRadioButton.AutoSize = true;
		this.StandardPowderWeightsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardPowderWeightsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardPowderWeightsRadioButton.Location = new System.Drawing.Point(137, 82);
		this.StandardPowderWeightsRadioButton.Name = "StandardPowderWeightsRadioButton";
		this.StandardPowderWeightsRadioButton.Size = new System.Drawing.Size(73, 17);
		this.StandardPowderWeightsRadioButton.TabIndex = 2;
		this.StandardPowderWeightsRadioButton.TabStop = true;
		this.StandardPowderWeightsRadioButton.Text = "Grains (gr)";
		this.StandardPowderWeightsRadioButton.UseVisualStyleBackColor = true;
		this.label41.AutoSize = true;
		this.label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label41.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label41.Location = new System.Drawing.Point(43, 84);
		this.label41.Name = "label41";
		this.label41.Size = new System.Drawing.Size(88, 13);
		this.label41.TabIndex = 0;
		this.label41.Text = "Powder Weights:";
		this.ToolTipsCheckBox.AutoCheck = false;
		this.ToolTipsCheckBox.AutoSize = true;
		this.ToolTipsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolTipsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolTipsCheckBox.Location = new System.Drawing.Point(12, 45);
		this.ToolTipsCheckBox.Name = "ToolTipsCheckBox";
		this.ToolTipsCheckBox.Size = new System.Drawing.Size(104, 17);
		this.ToolTipsCheckBox.TabIndex = 1;
		this.ToolTipsCheckBox.Text = "Display ToolTips";
		this.ToolTipsCheckBox.UseVisualStyleBackColor = true;
		this.AutoCheckCheckBox.AutoCheck = false;
		this.AutoCheckCheckBox.AutoSize = true;
		this.AutoCheckCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AutoCheckCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AutoCheckCheckBox.Location = new System.Drawing.Point(12, 22);
		this.AutoCheckCheckBox.Name = "AutoCheckCheckBox";
		this.AutoCheckCheckBox.Size = new System.Drawing.Size(211, 17);
		this.AutoCheckCheckBox.TabIndex = 0;
		this.AutoCheckCheckBox.Text = "Auto Check New Supplies and Calibers";
		this.AutoCheckCheckBox.UseVisualStyleBackColor = true;
		this.groupBox7.Controls.Add(this.FirearmThreeDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.PowderWeightTwoDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.PowderWeightOneDecimalRadioButton);
		this.groupBox7.Controls.Add(this.PowderWeightThreeDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.ShotWeightTwoDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.ShotWeightOneDecimalRadioButton);
		this.groupBox7.Controls.Add(this.ShotWeightThreeDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.CanWeightThreeDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.GroupTwoDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.GroupOneDecimalRadioButton);
		this.groupBox7.Controls.Add(this.GroupThreeDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.FirearmTwoDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.FirearmZeroDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.FirearmOneDecimalRadioButton);
		this.groupBox7.Controls.Add(this.CanWeightTwoDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.CanWeightZeroDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.CanWeightOneDecimalRadioButton);
		this.groupBox7.Controls.Add(this.BulletWeightTwoDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.DimensionTwoDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.BulletWeightOneDecimalRadioButton);
		this.groupBox7.Controls.Add(this.DimensionOneDecimalRadioButton);
		this.groupBox7.Controls.Add(this.DimensionFourDecimalsRadioButton);
		this.groupBox7.Controls.Add(this.DimensionThreeDecimalsRadioButton);
		this.groupBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox7.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox7.Location = new System.Drawing.Point(366, 79);
		this.groupBox7.Name = "groupBox7";
		this.groupBox7.Size = new System.Drawing.Size(209, 237);
		this.groupBox7.TabIndex = 2;
		this.groupBox7.TabStop = false;
		this.groupBox7.Text = "Decimal Places";
		this.PowderWeightTwoDecimalsRadioButton.AutoCheck = false;
		this.PowderWeightTwoDecimalsRadioButton.AutoSize = true;
		this.PowderWeightTwoDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderWeightTwoDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderWeightTwoDecimalsRadioButton.Location = new System.Drawing.Point(92, 82);
		this.PowderWeightTwoDecimalsRadioButton.Name = "PowderWeightTwoDecimalsRadioButton";
		this.PowderWeightTwoDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.PowderWeightTwoDecimalsRadioButton.TabIndex = 20;
		this.PowderWeightTwoDecimalsRadioButton.TabStop = true;
		this.PowderWeightTwoDecimalsRadioButton.Text = "2";
		this.PowderWeightTwoDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.PowderWeightOneDecimalRadioButton.AutoCheck = false;
		this.PowderWeightOneDecimalRadioButton.AutoSize = true;
		this.PowderWeightOneDecimalRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderWeightOneDecimalRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderWeightOneDecimalRadioButton.Location = new System.Drawing.Point(55, 82);
		this.PowderWeightOneDecimalRadioButton.Name = "PowderWeightOneDecimalRadioButton";
		this.PowderWeightOneDecimalRadioButton.Size = new System.Drawing.Size(31, 17);
		this.PowderWeightOneDecimalRadioButton.TabIndex = 19;
		this.PowderWeightOneDecimalRadioButton.TabStop = true;
		this.PowderWeightOneDecimalRadioButton.Text = "1";
		this.PowderWeightOneDecimalRadioButton.UseVisualStyleBackColor = true;
		this.PowderWeightThreeDecimalsRadioButton.AutoCheck = false;
		this.PowderWeightThreeDecimalsRadioButton.AutoSize = true;
		this.PowderWeightThreeDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderWeightThreeDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderWeightThreeDecimalsRadioButton.Location = new System.Drawing.Point(129, 82);
		this.PowderWeightThreeDecimalsRadioButton.Name = "PowderWeightThreeDecimalsRadioButton";
		this.PowderWeightThreeDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.PowderWeightThreeDecimalsRadioButton.TabIndex = 21;
		this.PowderWeightThreeDecimalsRadioButton.TabStop = true;
		this.PowderWeightThreeDecimalsRadioButton.Text = "3";
		this.PowderWeightThreeDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.ShotWeightTwoDecimalsRadioButton.AutoCheck = false;
		this.ShotWeightTwoDecimalsRadioButton.AutoSize = true;
		this.ShotWeightTwoDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotWeightTwoDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShotWeightTwoDecimalsRadioButton.Location = new System.Drawing.Point(92, 124);
		this.ShotWeightTwoDecimalsRadioButton.Name = "ShotWeightTwoDecimalsRadioButton";
		this.ShotWeightTwoDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.ShotWeightTwoDecimalsRadioButton.TabIndex = 17;
		this.ShotWeightTwoDecimalsRadioButton.TabStop = true;
		this.ShotWeightTwoDecimalsRadioButton.Text = "2";
		this.ShotWeightTwoDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.ShotWeightOneDecimalRadioButton.AutoCheck = false;
		this.ShotWeightOneDecimalRadioButton.AutoSize = true;
		this.ShotWeightOneDecimalRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotWeightOneDecimalRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShotWeightOneDecimalRadioButton.Location = new System.Drawing.Point(55, 124);
		this.ShotWeightOneDecimalRadioButton.Name = "ShotWeightOneDecimalRadioButton";
		this.ShotWeightOneDecimalRadioButton.Size = new System.Drawing.Size(31, 17);
		this.ShotWeightOneDecimalRadioButton.TabIndex = 16;
		this.ShotWeightOneDecimalRadioButton.TabStop = true;
		this.ShotWeightOneDecimalRadioButton.Text = "1";
		this.ShotWeightOneDecimalRadioButton.UseVisualStyleBackColor = true;
		this.ShotWeightThreeDecimalsRadioButton.AutoCheck = false;
		this.ShotWeightThreeDecimalsRadioButton.AutoSize = true;
		this.ShotWeightThreeDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotWeightThreeDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShotWeightThreeDecimalsRadioButton.Location = new System.Drawing.Point(129, 124);
		this.ShotWeightThreeDecimalsRadioButton.Name = "ShotWeightThreeDecimalsRadioButton";
		this.ShotWeightThreeDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.ShotWeightThreeDecimalsRadioButton.TabIndex = 18;
		this.ShotWeightThreeDecimalsRadioButton.TabStop = true;
		this.ShotWeightThreeDecimalsRadioButton.Text = "3";
		this.ShotWeightThreeDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.CanWeightThreeDecimalsRadioButton.AutoCheck = false;
		this.CanWeightThreeDecimalsRadioButton.AutoSize = true;
		this.CanWeightThreeDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CanWeightThreeDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CanWeightThreeDecimalsRadioButton.Location = new System.Drawing.Point(129, 103);
		this.CanWeightThreeDecimalsRadioButton.Name = "CanWeightThreeDecimalsRadioButton";
		this.CanWeightThreeDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.CanWeightThreeDecimalsRadioButton.TabIndex = 15;
		this.CanWeightThreeDecimalsRadioButton.TabStop = true;
		this.CanWeightThreeDecimalsRadioButton.Text = "3";
		this.CanWeightThreeDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.GroupTwoDecimalsRadioButton.AutoCheck = false;
		this.GroupTwoDecimalsRadioButton.AutoSize = true;
		this.GroupTwoDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GroupTwoDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.GroupTwoDecimalsRadioButton.Location = new System.Drawing.Point(92, 166);
		this.GroupTwoDecimalsRadioButton.Name = "GroupTwoDecimalsRadioButton";
		this.GroupTwoDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.GroupTwoDecimalsRadioButton.TabIndex = 13;
		this.GroupTwoDecimalsRadioButton.TabStop = true;
		this.GroupTwoDecimalsRadioButton.Text = "2";
		this.GroupTwoDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.GroupOneDecimalRadioButton.AutoCheck = false;
		this.GroupOneDecimalRadioButton.AutoSize = true;
		this.GroupOneDecimalRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GroupOneDecimalRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.GroupOneDecimalRadioButton.Location = new System.Drawing.Point(55, 166);
		this.GroupOneDecimalRadioButton.Name = "GroupOneDecimalRadioButton";
		this.GroupOneDecimalRadioButton.Size = new System.Drawing.Size(31, 17);
		this.GroupOneDecimalRadioButton.TabIndex = 12;
		this.GroupOneDecimalRadioButton.TabStop = true;
		this.GroupOneDecimalRadioButton.Text = "1";
		this.GroupOneDecimalRadioButton.UseVisualStyleBackColor = true;
		this.GroupThreeDecimalsRadioButton.AutoCheck = false;
		this.GroupThreeDecimalsRadioButton.AutoSize = true;
		this.GroupThreeDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GroupThreeDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.GroupThreeDecimalsRadioButton.Location = new System.Drawing.Point(129, 166);
		this.GroupThreeDecimalsRadioButton.Name = "GroupThreeDecimalsRadioButton";
		this.GroupThreeDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.GroupThreeDecimalsRadioButton.TabIndex = 14;
		this.GroupThreeDecimalsRadioButton.TabStop = true;
		this.GroupThreeDecimalsRadioButton.Text = "3";
		this.GroupThreeDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.FirearmTwoDecimalsRadioButton.AutoCheck = false;
		this.FirearmTwoDecimalsRadioButton.AutoSize = true;
		this.FirearmTwoDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTwoDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmTwoDecimalsRadioButton.Location = new System.Drawing.Point(92, 145);
		this.FirearmTwoDecimalsRadioButton.Name = "FirearmTwoDecimalsRadioButton";
		this.FirearmTwoDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.FirearmTwoDecimalsRadioButton.TabIndex = 11;
		this.FirearmTwoDecimalsRadioButton.TabStop = true;
		this.FirearmTwoDecimalsRadioButton.Text = "2";
		this.FirearmTwoDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.FirearmZeroDecimalsRadioButton.AutoCheck = false;
		this.FirearmZeroDecimalsRadioButton.AutoSize = true;
		this.FirearmZeroDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmZeroDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmZeroDecimalsRadioButton.Location = new System.Drawing.Point(18, 145);
		this.FirearmZeroDecimalsRadioButton.Name = "FirearmZeroDecimalsRadioButton";
		this.FirearmZeroDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.FirearmZeroDecimalsRadioButton.TabIndex = 9;
		this.FirearmZeroDecimalsRadioButton.TabStop = true;
		this.FirearmZeroDecimalsRadioButton.Text = "0";
		this.FirearmZeroDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.FirearmOneDecimalRadioButton.AutoCheck = false;
		this.FirearmOneDecimalRadioButton.AutoSize = true;
		this.FirearmOneDecimalRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmOneDecimalRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmOneDecimalRadioButton.Location = new System.Drawing.Point(55, 145);
		this.FirearmOneDecimalRadioButton.Name = "FirearmOneDecimalRadioButton";
		this.FirearmOneDecimalRadioButton.Size = new System.Drawing.Size(31, 17);
		this.FirearmOneDecimalRadioButton.TabIndex = 10;
		this.FirearmOneDecimalRadioButton.TabStop = true;
		this.FirearmOneDecimalRadioButton.Text = "1";
		this.FirearmOneDecimalRadioButton.UseVisualStyleBackColor = true;
		this.CanWeightTwoDecimalsRadioButton.AutoCheck = false;
		this.CanWeightTwoDecimalsRadioButton.AutoSize = true;
		this.CanWeightTwoDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CanWeightTwoDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CanWeightTwoDecimalsRadioButton.Location = new System.Drawing.Point(92, 103);
		this.CanWeightTwoDecimalsRadioButton.Name = "CanWeightTwoDecimalsRadioButton";
		this.CanWeightTwoDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.CanWeightTwoDecimalsRadioButton.TabIndex = 8;
		this.CanWeightTwoDecimalsRadioButton.TabStop = true;
		this.CanWeightTwoDecimalsRadioButton.Text = "2";
		this.CanWeightTwoDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.CanWeightZeroDecimalsRadioButton.AutoCheck = false;
		this.CanWeightZeroDecimalsRadioButton.AutoSize = true;
		this.CanWeightZeroDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CanWeightZeroDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CanWeightZeroDecimalsRadioButton.Location = new System.Drawing.Point(18, 103);
		this.CanWeightZeroDecimalsRadioButton.Name = "CanWeightZeroDecimalsRadioButton";
		this.CanWeightZeroDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.CanWeightZeroDecimalsRadioButton.TabIndex = 6;
		this.CanWeightZeroDecimalsRadioButton.TabStop = true;
		this.CanWeightZeroDecimalsRadioButton.Text = "0";
		this.CanWeightZeroDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.CanWeightOneDecimalRadioButton.AutoCheck = false;
		this.CanWeightOneDecimalRadioButton.AutoSize = true;
		this.CanWeightOneDecimalRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CanWeightOneDecimalRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CanWeightOneDecimalRadioButton.Location = new System.Drawing.Point(55, 103);
		this.CanWeightOneDecimalRadioButton.Name = "CanWeightOneDecimalRadioButton";
		this.CanWeightOneDecimalRadioButton.Size = new System.Drawing.Size(31, 17);
		this.CanWeightOneDecimalRadioButton.TabIndex = 7;
		this.CanWeightOneDecimalRadioButton.TabStop = true;
		this.CanWeightOneDecimalRadioButton.Text = "1";
		this.CanWeightOneDecimalRadioButton.UseVisualStyleBackColor = true;
		this.BulletWeightTwoDecimalsRadioButton.AutoCheck = false;
		this.BulletWeightTwoDecimalsRadioButton.AutoSize = true;
		this.BulletWeightTwoDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletWeightTwoDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletWeightTwoDecimalsRadioButton.Location = new System.Drawing.Point(92, 61);
		this.BulletWeightTwoDecimalsRadioButton.Name = "BulletWeightTwoDecimalsRadioButton";
		this.BulletWeightTwoDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.BulletWeightTwoDecimalsRadioButton.TabIndex = 5;
		this.BulletWeightTwoDecimalsRadioButton.TabStop = true;
		this.BulletWeightTwoDecimalsRadioButton.Text = "2";
		this.BulletWeightTwoDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.DimensionTwoDecimalsRadioButton.AutoCheck = false;
		this.DimensionTwoDecimalsRadioButton.AutoSize = true;
		this.DimensionTwoDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DimensionTwoDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DimensionTwoDecimalsRadioButton.Location = new System.Drawing.Point(92, 41);
		this.DimensionTwoDecimalsRadioButton.Name = "DimensionTwoDecimalsRadioButton";
		this.DimensionTwoDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.DimensionTwoDecimalsRadioButton.TabIndex = 1;
		this.DimensionTwoDecimalsRadioButton.TabStop = true;
		this.DimensionTwoDecimalsRadioButton.Text = "2";
		this.DimensionTwoDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.BulletWeightOneDecimalRadioButton.AutoCheck = false;
		this.BulletWeightOneDecimalRadioButton.AutoSize = true;
		this.BulletWeightOneDecimalRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletWeightOneDecimalRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletWeightOneDecimalRadioButton.Location = new System.Drawing.Point(55, 61);
		this.BulletWeightOneDecimalRadioButton.Name = "BulletWeightOneDecimalRadioButton";
		this.BulletWeightOneDecimalRadioButton.Size = new System.Drawing.Size(31, 17);
		this.BulletWeightOneDecimalRadioButton.TabIndex = 4;
		this.BulletWeightOneDecimalRadioButton.TabStop = true;
		this.BulletWeightOneDecimalRadioButton.Text = "1";
		this.BulletWeightOneDecimalRadioButton.UseVisualStyleBackColor = true;
		this.DimensionOneDecimalRadioButton.AutoCheck = false;
		this.DimensionOneDecimalRadioButton.AutoSize = true;
		this.DimensionOneDecimalRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DimensionOneDecimalRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DimensionOneDecimalRadioButton.Location = new System.Drawing.Point(55, 41);
		this.DimensionOneDecimalRadioButton.Name = "DimensionOneDecimalRadioButton";
		this.DimensionOneDecimalRadioButton.Size = new System.Drawing.Size(31, 17);
		this.DimensionOneDecimalRadioButton.TabIndex = 0;
		this.DimensionOneDecimalRadioButton.TabStop = true;
		this.DimensionOneDecimalRadioButton.Text = "1";
		this.DimensionOneDecimalRadioButton.UseVisualStyleBackColor = true;
		this.DimensionFourDecimalsRadioButton.AutoCheck = false;
		this.DimensionFourDecimalsRadioButton.AutoSize = true;
		this.DimensionFourDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DimensionFourDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DimensionFourDecimalsRadioButton.Location = new System.Drawing.Point(166, 41);
		this.DimensionFourDecimalsRadioButton.Name = "DimensionFourDecimalsRadioButton";
		this.DimensionFourDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.DimensionFourDecimalsRadioButton.TabIndex = 3;
		this.DimensionFourDecimalsRadioButton.TabStop = true;
		this.DimensionFourDecimalsRadioButton.Text = "4";
		this.DimensionFourDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.DimensionThreeDecimalsRadioButton.AutoCheck = false;
		this.DimensionThreeDecimalsRadioButton.AutoSize = true;
		this.DimensionThreeDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DimensionThreeDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DimensionThreeDecimalsRadioButton.Location = new System.Drawing.Point(129, 41);
		this.DimensionThreeDecimalsRadioButton.Name = "DimensionThreeDecimalsRadioButton";
		this.DimensionThreeDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.DimensionThreeDecimalsRadioButton.TabIndex = 2;
		this.DimensionThreeDecimalsRadioButton.TabStop = true;
		this.DimensionThreeDecimalsRadioButton.Text = "3";
		this.DimensionThreeDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.InventoryGroupBox.BackColor = System.Drawing.SystemColors.Control;
		this.InventoryGroupBox.Controls.Add(this.ReloadKeepDaysLabel1);
		this.InventoryGroupBox.Controls.Add(this.ReloadKeepDaysTextBox);
		this.InventoryGroupBox.Controls.Add(this.ReloadKeepDaysLabel);
		this.InventoryGroupBox.Controls.Add(this.IncludeTaxShippingCheckBox);
		this.InventoryGroupBox.Controls.Add(this.IgnoreBrassCostCheckBox);
		this.InventoryGroupBox.Controls.Add(this.TrackReloadsCheckBox);
		this.InventoryGroupBox.Controls.Add(this.TrackInventoryCheckBox);
		this.InventoryGroupBox.Controls.Add(this.TaxRateTextBox);
		this.InventoryGroupBox.Controls.Add(this.CurrencyTextBox);
		this.InventoryGroupBox.Controls.Add(label);
		this.InventoryGroupBox.Controls.Add(label6);
		this.InventoryGroupBox.Controls.Add(this.TaxRateLabel);
		this.InventoryGroupBox.Controls.Add(this.AverageCostsRadioButton);
		this.InventoryGroupBox.Controls.Add(this.UseLastPurchaseRadioButton);
		this.InventoryGroupBox.Controls.Add(this.CostCalculationsLabel);
		this.InventoryGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.InventoryGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.InventoryGroupBox.Location = new System.Drawing.Point(599, 12);
		this.InventoryGroupBox.Name = "InventoryGroupBox";
		this.InventoryGroupBox.Size = new System.Drawing.Size(354, 179);
		this.InventoryGroupBox.TabIndex = 1;
		this.InventoryGroupBox.TabStop = false;
		this.InventoryGroupBox.Text = "Inventory";
		this.ReloadKeepDaysLabel1.AutoSize = true;
		this.ReloadKeepDaysLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ReloadKeepDaysLabel1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ReloadKeepDaysLabel1.Location = new System.Drawing.Point(308, 44);
		this.ReloadKeepDaysLabel1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ReloadKeepDaysLabel1.Name = "ReloadKeepDaysLabel1";
		this.ReloadKeepDaysLabel1.Size = new System.Drawing.Size(29, 13);
		this.ReloadKeepDaysLabel1.TabIndex = 20;
		this.ReloadKeepDaysLabel1.Text = "days";
		this.ReloadKeepDaysLabel.AutoSize = true;
		this.ReloadKeepDaysLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ReloadKeepDaysLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ReloadKeepDaysLabel.Location = new System.Drawing.Point(175, 44);
		this.ReloadKeepDaysLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ReloadKeepDaysLabel.Name = "ReloadKeepDaysLabel";
		this.ReloadKeepDaysLabel.Size = new System.Drawing.Size(91, 13);
		this.ReloadKeepDaysLabel.TabIndex = 19;
		this.ReloadKeepDaysLabel.Text = "Keep Zero Qty for";
		this.IncludeTaxShippingCheckBox.AutoCheck = false;
		this.IncludeTaxShippingCheckBox.AutoSize = true;
		this.IncludeTaxShippingCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.IncludeTaxShippingCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.IncludeTaxShippingCheckBox.Location = new System.Drawing.Point(157, 101);
		this.IncludeTaxShippingCheckBox.Name = "IncludeTaxShippingCheckBox";
		this.IncludeTaxShippingCheckBox.Size = new System.Drawing.Size(135, 17);
		this.IncludeTaxShippingCheckBox.TabIndex = 4;
		this.IncludeTaxShippingCheckBox.Text = "Include Tax && Shipping";
		this.IncludeTaxShippingCheckBox.UseVisualStyleBackColor = true;
		this.TrackReloadsCheckBox.AutoCheck = false;
		this.TrackReloadsCheckBox.AutoSize = true;
		this.TrackReloadsCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.TrackReloadsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TrackReloadsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TrackReloadsCheckBox.Location = new System.Drawing.Point(32, 43);
		this.TrackReloadsCheckBox.Name = "TrackReloadsCheckBox";
		this.TrackReloadsCheckBox.Size = new System.Drawing.Size(138, 17);
		this.TrackReloadsCheckBox.TabIndex = 1;
		this.TrackReloadsCheckBox.Text = "Track Reloaded Ammo:";
		this.TrackReloadsCheckBox.UseVisualStyleBackColor = true;
		this.TrackInventoryCheckBox.AutoCheck = false;
		this.TrackInventoryCheckBox.AutoSize = true;
		this.TrackInventoryCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TrackInventoryCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TrackInventoryCheckBox.Location = new System.Drawing.Point(10, 22);
		this.TrackInventoryCheckBox.Name = "TrackInventoryCheckBox";
		this.TrackInventoryCheckBox.Size = new System.Drawing.Size(101, 17);
		this.TrackInventoryCheckBox.TabIndex = 0;
		this.TrackInventoryCheckBox.Text = "Track Inventory";
		this.TrackInventoryCheckBox.UseVisualStyleBackColor = true;
		this.CurrencyTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CurrencyTextBox.Location = new System.Drawing.Point(158, 150);
		this.CurrencyTextBox.Margin = new System.Windows.Forms.Padding(2);
		this.CurrencyTextBox.MaxLength = 1;
		this.CurrencyTextBox.Name = "CurrencyTextBox";
		this.CurrencyTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		this.CurrencyTextBox.Size = new System.Drawing.Size(28, 19);
		this.CurrencyTextBox.TabIndex = 6;
		this.AverageCostsRadioButton.AutoCheck = false;
		this.AverageCostsRadioButton.AutoSize = true;
		this.AverageCostsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AverageCostsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AverageCostsRadioButton.Location = new System.Drawing.Point(157, 81);
		this.AverageCostsRadioButton.Name = "AverageCostsRadioButton";
		this.AverageCostsRadioButton.Size = new System.Drawing.Size(132, 17);
		this.AverageCostsRadioButton.TabIndex = 3;
		this.AverageCostsRadioButton.TabStop = true;
		this.AverageCostsRadioButton.Text = "Average All Purchases";
		this.AverageCostsRadioButton.UseVisualStyleBackColor = true;
		this.UseLastPurchaseRadioButton.AutoCheck = false;
		this.UseLastPurchaseRadioButton.AutoSize = true;
		this.UseLastPurchaseRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.UseLastPurchaseRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.UseLastPurchaseRadioButton.Location = new System.Drawing.Point(157, 61);
		this.UseLastPurchaseRadioButton.Name = "UseLastPurchaseRadioButton";
		this.UseLastPurchaseRadioButton.Size = new System.Drawing.Size(115, 17);
		this.UseLastPurchaseRadioButton.TabIndex = 2;
		this.UseLastPurchaseRadioButton.TabStop = true;
		this.UseLastPurchaseRadioButton.Text = "Use Last Purchase";
		this.UseLastPurchaseRadioButton.UseVisualStyleBackColor = true;
		this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.groupBox1.Controls.Add(this.AutoBackupCheckBox);
		this.groupBox1.Controls.Add(this.AutoSaveTextBox);
		this.groupBox1.Controls.Add(label2);
		this.groupBox1.Controls.Add(this.BackupKeepDaysTextBox);
		this.groupBox1.Controls.Add(label3);
		this.groupBox1.Controls.Add(this.BackupFolderButton);
		this.groupBox1.Controls.Add(label4);
		this.groupBox1.Controls.Add(label5);
		this.groupBox1.Controls.Add(this.BackupFolderTextBox);
		this.groupBox1.Controls.Add(this.label48);
		this.groupBox1.Controls.Add(this.RestoreBackupButton);
		this.groupBox1.Controls.Add(this.BackupButton);
		this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox1.Location = new System.Drawing.Point(599, 194);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(354, 176);
		this.groupBox1.TabIndex = 2;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Auto Save && Backup";
		this.AutoBackupCheckBox.AutoCheck = false;
		this.AutoBackupCheckBox.AutoSize = true;
		this.AutoBackupCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.AutoBackupCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AutoBackupCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AutoBackupCheckBox.Location = new System.Drawing.Point(10, 55);
		this.AutoBackupCheckBox.Name = "AutoBackupCheckBox";
		this.AutoBackupCheckBox.Size = new System.Drawing.Size(171, 17);
		this.AutoBackupCheckBox.TabIndex = 1;
		this.AutoBackupCheckBox.Text = "Auto Backup on Program Exit?";
		this.AutoBackupCheckBox.UseVisualStyleBackColor = true;
		this.BackupKeepDaysTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BackupKeepDaysTextBox.Location = new System.Drawing.Point(105, 77);
		this.BackupKeepDaysTextBox.Margin = new System.Windows.Forms.Padding(2);
		this.BackupKeepDaysTextBox.MaxLength = 3;
		this.BackupKeepDaysTextBox.Name = "BackupKeepDaysTextBox";
		this.BackupKeepDaysTextBox.Size = new System.Drawing.Size(30, 19);
		this.BackupKeepDaysTextBox.TabIndex = 2;
		this.BackupKeepDaysTextBox.Text = "5";
		this.BackupFolderButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BackupFolderButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BackupFolderButton.Location = new System.Drawing.Point(322, 123);
		this.BackupFolderButton.Margin = new System.Windows.Forms.Padding(2);
		this.BackupFolderButton.Name = "BackupFolderButton";
		this.BackupFolderButton.Size = new System.Drawing.Size(27, 19);
		this.BackupFolderButton.TabIndex = 4;
		this.BackupFolderButton.Text = "...";
		this.BackupFolderButton.UseVisualStyleBackColor = true;
		this.BackupFolderTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BackupFolderTextBox.Location = new System.Drawing.Point(10, 123);
		this.BackupFolderTextBox.Margin = new System.Windows.Forms.Padding(2);
		this.BackupFolderTextBox.MaxLength = 240;
		this.BackupFolderTextBox.Name = "BackupFolderTextBox";
		this.BackupFolderTextBox.ReadOnly = true;
		this.BackupFolderTextBox.Size = new System.Drawing.Size(308, 19);
		this.BackupFolderTextBox.TabIndex = 3;
		this.label48.AutoSize = true;
		this.label48.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label48.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label48.Location = new System.Drawing.Point(7, 105);
		this.label48.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label48.Name = "label48";
		this.label48.Size = new System.Drawing.Size(109, 13);
		this.label48.TabIndex = 13;
		this.label48.Text = "Default Backup Path:";
		this.RestoreBackupButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RestoreBackupButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RestoreBackupButton.Location = new System.Drawing.Point(175, 148);
		this.RestoreBackupButton.Margin = new System.Windows.Forms.Padding(2);
		this.RestoreBackupButton.Name = "RestoreBackupButton";
		this.RestoreBackupButton.Size = new System.Drawing.Size(137, 19);
		this.RestoreBackupButton.TabIndex = 6;
		this.RestoreBackupButton.Text = "Restore Backup";
		this.RestoreBackupButton.UseVisualStyleBackColor = true;
		this.BackupButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BackupButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BackupButton.Location = new System.Drawing.Point(19, 148);
		this.BackupButton.Margin = new System.Windows.Forms.Padding(2);
		this.BackupButton.Name = "BackupButton";
		this.BackupButton.Size = new System.Drawing.Size(137, 19);
		this.BackupButton.TabIndex = 5;
		this.BackupButton.Text = "Backup Now";
		this.BackupButton.UseVisualStyleBackColor = true;
		this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.CloseButton.Location = new System.Drawing.Point(451, 478);
		this.CloseButton.Name = "CloseButton";
		this.CloseButton.Size = new System.Drawing.Size(75, 23);
		this.CloseButton.TabIndex = 3;
		this.CloseButton.Text = "Close";
		this.CloseButton.UseVisualStyleBackColor = true;
		this.groupBox5.Controls.Add(this.MoveDataButton);
		this.groupBox5.Controls.Add(this.DataFolderButton);
		this.groupBox5.Controls.Add(this.label6);
		this.groupBox5.Controls.Add(this.DataFolderTextBox);
		this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox5.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox5.Location = new System.Drawing.Point(599, 376);
		this.groupBox5.Name = "groupBox5";
		this.groupBox5.Size = new System.Drawing.Size(354, 92);
		this.groupBox5.TabIndex = 4;
		this.groupBox5.TabStop = false;
		this.groupBox5.Text = "Database";
		this.MoveDataButton.Enabled = false;
		this.MoveDataButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MoveDataButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MoveDataButton.Location = new System.Drawing.Point(19, 62);
		this.MoveDataButton.Name = "MoveDataButton";
		this.MoveDataButton.Size = new System.Drawing.Size(137, 19);
		this.MoveDataButton.TabIndex = 3;
		this.MoveDataButton.Text = "Move Data Now";
		this.MoveDataButton.UseVisualStyleBackColor = true;
		this.DataFolderButton.Enabled = false;
		this.DataFolderButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DataFolderButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DataFolderButton.Location = new System.Drawing.Point(322, 35);
		this.DataFolderButton.Name = "DataFolderButton";
		this.DataFolderButton.Size = new System.Drawing.Size(27, 19);
		this.DataFolderButton.TabIndex = 2;
		this.DataFolderButton.Text = "...";
		this.DataFolderButton.UseVisualStyleBackColor = true;
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label6.Location = new System.Drawing.Point(7, 17);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(95, 13);
		this.label6.TabIndex = 1;
		this.label6.Text = "Default Data Path:";
		this.DataFolderTextBox.BackColor = System.Drawing.SystemColors.Control;
		this.DataFolderTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DataFolderTextBox.Location = new System.Drawing.Point(10, 34);
		this.DataFolderTextBox.Name = "DataFolderTextBox";
		this.DataFolderTextBox.ReadOnly = true;
		this.DataFolderTextBox.Size = new System.Drawing.Size(308, 19);
		this.DataFolderTextBox.TabIndex = 0;
		this.FirearmThreeDecimalsRadioButton.AutoCheck = false;
		this.FirearmThreeDecimalsRadioButton.AutoSize = true;
		this.FirearmThreeDecimalsRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmThreeDecimalsRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmThreeDecimalsRadioButton.Location = new System.Drawing.Point(129, 145);
		this.FirearmThreeDecimalsRadioButton.Name = "FirearmThreeDecimalsRadioButton";
		this.FirearmThreeDecimalsRadioButton.Size = new System.Drawing.Size(31, 17);
		this.FirearmThreeDecimalsRadioButton.TabIndex = 22;
		this.FirearmThreeDecimalsRadioButton.TabStop = true;
		this.FirearmThreeDecimalsRadioButton.Text = "3";
		this.FirearmThreeDecimalsRadioButton.UseVisualStyleBackColor = true;
		this.AutoSaveTextBox.BackColor = System.Drawing.Color.LightPink;
		this.AutoSaveTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AutoSaveTextBox.Location = new System.Drawing.Point(99, 27);
		this.AutoSaveTextBox.MaxValue = 60;
		this.AutoSaveTextBox.MinValue = 5;
		this.AutoSaveTextBox.Name = "AutoSaveTextBox";
		this.AutoSaveTextBox.Required = false;
		this.AutoSaveTextBox.Size = new System.Drawing.Size(28, 20);
		this.AutoSaveTextBox.TabIndex = 0;
		this.AutoSaveTextBox.Text = "0";
		this.AutoSaveTextBox.ToolTip = "";
		this.AutoSaveTextBox.Value = 0;
		this.ReloadKeepDaysTextBox.BackColor = System.Drawing.Color.LightPink;
		this.ReloadKeepDaysTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ReloadKeepDaysTextBox.Location = new System.Drawing.Point(271, 41);
		this.ReloadKeepDaysTextBox.MaxLength = 3;
		this.ReloadKeepDaysTextBox.MaxValue = 999;
		this.ReloadKeepDaysTextBox.MinValue = 1;
		this.ReloadKeepDaysTextBox.Name = "ReloadKeepDaysTextBox";
		this.ReloadKeepDaysTextBox.Required = false;
		this.ReloadKeepDaysTextBox.Size = new System.Drawing.Size(32, 20);
		this.ReloadKeepDaysTextBox.TabIndex = 18;
		this.ReloadKeepDaysTextBox.Text = "0";
		this.ReloadKeepDaysTextBox.ToolTip = "";
		this.ReloadKeepDaysTextBox.Value = 0;
		this.TaxRateTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TaxRateTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TaxRateTextBox.Location = new System.Drawing.Point(158, 125);
		this.TaxRateTextBox.MaxLength = 5;
		this.TaxRateTextBox.MaxValue = 0.0;
		this.TaxRateTextBox.MinValue = 0.0;
		this.TaxRateTextBox.Name = "TaxRateTextBox";
		this.TaxRateTextBox.NumDecimals = 2;
		this.TaxRateTextBox.Size = new System.Drawing.Size(38, 20);
		this.TaxRateTextBox.TabIndex = 5;
		this.TaxRateTextBox.Text = "0.00";
		this.TaxRateTextBox.ToolTip = "";
		this.TaxRateTextBox.Value = 0.0;
		this.TaxRateTextBox.ZeroAllowed = true;
		base.AcceptButton = this.CloseButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(938, 488);
		base.Controls.Add(this.groupBox5);
		base.Controls.Add(this.CloseButton);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.InventoryGroupBox);
		base.Controls.Add(this.groupBox3);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cPreferencesForm";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Reloader's WorkShop Preferences";
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox7.ResumeLayout(false);
		this.groupBox7.PerformLayout();
		this.InventoryGroupBox.ResumeLayout(false);
		this.InventoryGroupBox.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.groupBox5.ResumeLayout(false);
		this.groupBox5.PerformLayout();
		base.ResumeLayout(false);
	}
}
