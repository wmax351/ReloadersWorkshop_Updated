using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Windows.Forms;
using System.Xml;
using CommonLib.Controls;
using CommonLib.Conversions;
using RWCommonLib.Updates;
using ReloadersWorkShop.Ballistics;
using ReloadersWorkShop.Controls;
using ReloadersWorkShop.Preferences;
using ReloadersWorkShop.Properties;

namespace ReloadersWorkShop;

public partial class cMainForm : Form
{
	private cToolListView m_ToolsListView;

	private bool m_fToolsTabInitialized;

	private const string cm_strBallisticsFirearmToolTip = "Select a Firearm in order to set Firearm specific data.";

	private const string cm_strBallisticsBatchToolTip = "Select a Batch in order to set Bullet and Muzzle Velocity data.\n\nOnly Batches containing test data with non-zero muzzle velocities are listed.";

	private const string cm_strBallisticsLoadToolTip = "Select a Load in order to set Bullet and Muzzle Velocity data.";

	private const string cm_strBallisticsChargeToolTip = "Select a Powder Weight in order to set Muzzle Velocity data.";

	private const string cm_strBallisticsCaliberToolTip = "Select a Caliber in order to limit the Bullets listed in the Bullet drop-down.";

	private const string cm_strBallisticsBulletToolTip = "Select a Bullet in order to set Bullet specific data.";

	private const string cm_strBallisticsBatchVelocityToolTip = "Check this if you wish to use the Muzzle Velocity from the selected Batch's test data.";

	private const string cm_strBallisticsLoadVelocityToolTip = "Check this if you wish to use the Muzzle Velocity from the selected Load's test data.";

	private const string cm_strBallisticsBCToolTip = "The Ballistic Coefficient of the bullet to be analyzed.";

	private const string cm_strBallisticsBulletDiameterToolTip = "The diameter of the bullet to be analyzed.";

	private const string cm_strBallisticsBulletWeightToolTip = "The weight of the bullet to be analyzed.";

	private const string cm_strBallisticsMuzzleVelocityToolTip = "The muzzle velocity of the bullet to be analyzed.";

	private const string cm_strBallisticsZeroRangeToolTip = "The range at which the firearm's sights have been zeroed.";

	private const string cm_strBallisticsSightHeightToolTip = "The distance between the center of the bore and the crosshair or the top of the sight of the firearm to used in the analysis.";

	private const string cm_strBallisticsScopeClickToolTip = "The fraction of MOA or Mils that each click of the scope will move the impact point.";

	private const string cm_strBallisticsTurretTypeToolTip = "Select whether the Scope Click value represents MOA or Mils.";

	private const string cm_strBallisticsWindDirectionToolTip = "The direction, in degrees, from which the wind is blowing.";

	private const string cm_strBallisticsWindSpeedToolTip = "The windspeed desired to calculate wind drift.";

	private const string cm_strBallisticsAltitudeToolTip = "The altitude above Mean Sea Level (MSL) at your location.";

	private const string cm_strBallisticsTemperatureToolTip = "The current temperature at your location.";

	private const string cm_strBallisticsPressureToolTip = "The barometric pressure at sea level.  This is the pressure reported by weather radio and news reports.";

	private const string cm_strBallisticsKestrelToolTip = "Click to retrive atmospheric data from a bluetooth equipped Kestrel device.";

	private const string cm_strBallisticsMinRangeToolTip = "The first range you would like to appear on the Bullet Drop Table.";

	private const string cm_strBallisticsMaxRangeToolTip = "The last range you would like to appear on the Bullet Drop Table.";

	private const string cm_strBallisticsIncrementToolTip = "The increments to be calculated between the minimum and maximum ranges.";

	private const string cm_strBallisticsTargetRangeToolTip = "The range at which you would like to place the target on the charts below.";

	private const string cm_strSaveReferenceBulletToolTip = "Click to save the above data as the reference data for ballistics comparisons.";

	private const string cm_strRestoreReferenceBulletToolTip = "Click to restore the reference data used for ballistics comparisons.";

	private const string cm_strCompareReferenceBulletToolTip = "Check this if you wish to compare the ballistics data to the  left with the saved reference data.";

	private bool m_fBallisticsTabInitialized;

	private cBallistics m_BallisticsData;

	private Bitmap m_DropChartStandingShooter;

	private Bitmap m_DropChartTarget;

	private Bitmap m_DriftChartShooter;

	private Bitmap m_GroundStrike;

	private int m_nChartStartX;

	private int m_nChartStartY;

	private int m_nChartEndY;

	private int m_nGroundY;

	private int m_nDriftChartStartY;

	private double m_dPixelsPerXUnit;

	private double m_dPixelsPerYUnit;

	private bool m_fCalculateOK;

	private int m_nDropChartHeight = 210;

	private int m_nDropChartWidth = 1426;

	private Timer m_KestrelTimer = new Timer();

	private ToolTip m_BallisticsBatchToolTip = new ToolTip();

	private ToolTip m_BallisticsLoadToolTip = new ToolTip();

	private ToolTip m_BallisticsFirearmToolTip = new ToolTip();

	private ToolTip m_BallisticsChargeToolTip = new ToolTip();

	private ToolTip m_BallisticsCaliberToolTip = new ToolTip();

	private ToolTip m_BallisticsBulletToolTip = new ToolTip();

	private ToolTip m_BallisticsBatchVelocityToolTip = new ToolTip();

	private ToolTip m_BallisticsLoadVelocityToolTip = new ToolTip();

	private ToolTip m_BallisticsTurretTypeToolTip = new ToolTip();

	private ToolTip m_BallisticsKestrelToolTip = new ToolTip();

	private ToolTip m_SaveReferenceBulletToolTip = new ToolTip();

	private ToolTip m_RestoreReferenceBulletToolTip = new ToolTip();

	private ToolTip m_CompareReferenceBulletToolTip = new ToolTip();

	private cBatchListView m_BatchListView;

	private bool m_fBatchTabInitialized;

	private cCaliberListView m_CalibersListView;

	private bool m_fCaliberTabInitialized;

	private cAmmoListView m_AmmoListView;

	private bool m_fAmmoTabInitialized;

	private bool m_fAmmoPopulating;

	private static bool sm_fSkip = true;

	private cFirearmListView m_FirearmsListView;

	private cFirearmAccessoryListView m_FirearmAccessoriesListView;

	private bool m_fFirearmTabInitialized;

	private cLoadDataListView m_LoadDataListView;

	private bool m_fLoadDataTabInitialized;

	private cManufacturerListView m_ManufacturersListView;

	private bool m_fManufacturerTabInitialized;

	private cSuppliesListView m_SuppliesListView;

	private bool m_fSuppliesTabInitialized;

	private cDataFiles m_DataFiles;

	private cSyncState m_SyncState;

	private cSyncServer m_SyncServer;

	private cCompanionSyncForm m_CompanionSyncForm;

	private ToolStripMenuItem m_CompanionSyncMenuItem;

	private bool m_fInitialized;

	private bool m_fPopulating;

	private Timer m_SaveTimer = new Timer();

	private bool m_fDev;

	private IContainer components;

	private MenuStrip MainMenu;

	private ToolStripMenuItem FileMenuItem;

	private ToolStripMenuItem FileSaveMenuItem;

	private ToolStripMenuItem FileBackupMenuItem;

	private ToolStripMenuItem FileRestoreBackupMenuItem;

	private ToolStripMenuItem EditMenuItem;

	private ToolStripMenuItem EditRemoveMenuItem;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripSeparator toolStripSeparator3;

	private ToolStripMenuItem FilePrintMenuItem;

	private ToolStripSeparator toolStripSeparator2;

	private ToolStripMenuItem FileExitMenuItem;

	private ToolStripMenuItem EditNewMenuItem;

	private ToolStripMenuItem ViewMenuItem;

	private ToolStripMenuItem ViewViewMenuItem;

	private ToolStripMenuItem ViewCheckedMenuItem;

	private ToolStripMenuItem HelpMenuItem;

	private ToolStripMenuItem HelpSupportForumMenuItem;

	private ToolStripMenuItem HelpAboutMenuItem;

	private ToolStripMenuItem ViewManufacturersMenuItem;

	private ToolStripMenuItem ViewCalibersMenuItem;

	private ToolStripMenuItem ViewFirearmsMenuItem;

	private ToolStripMenuItem ViewSuppliesMenuItem;

	private ToolStripMenuItem ViewBulletsMenuItem;

	private ToolStripMenuItem ViewCasesMenuItem;

	private ToolStripMenuItem ViewPowdersMenuItem;

	private ToolStripMenuItem ViewPrimersMenuItem;

	private ToolStripMenuItem ViewLoadDataMenuItem;

	private ToolStripMenuItem ViewBatchEditorMenuItem;

	private ToolStripMenuItem ViewBallisticsMenuItem;

	private ToolStripMenuItem ViewAmmoMenuItem;

	private ToolStripMenuItem FilePrintFirearmsListMenuItem;

	private ToolStripMenuItem FilePrintLoadShoppingListMenuItem;

	private ToolStripMenuItem EditEditMenuItem;

	private ToolStripSeparator toolStripSeparator4;

	private ToolStripMenuItem HelpProgramUpdateMenuItem;

	private ToolStripSeparator toolStripSeparator5;

	private ToolStripSeparator toolStripSeparator6;

	private ToolStripMenuItem FilePreferencesMenuItem;

	private ToolStripMenuItem ToolsMenuItem;

	private ToolStripMenuItem ToolsConversionCalculatorMenuItem;

	private ToolStripMenuItem FilePrintSupplyListMenuItem;

	private ToolStripMenuItem FilePrintAmmoListMenuItem;

	private ToolStripMenuItem HelpNotesMenuItem;

	private ToolStripMenuItem FileResetDataMenuItem;

	private ToolStripMenuItem EditInventoryActivityMenuItem;

	private ToolStripMenuItem ViewInventoryActivityMenuItem;

	private ToolStripSeparator toolStripMenuItem1;

	private ToolStripMenuItem FilePrintCostAnalysisMenuItem;

	private ToolStripMenuItem HelpVideoMenuItem;

	private ToolStripSeparator toolStripSeparator8;

	private ToolStripMenuItem ToolsStabilityCalculatorMenuItem;

	private ToolStripMenuItem HelpDataUpdateMenuItem;

	private ToolStripMenuItem HelpVideoCrimpingMenuItem;

	private ToolStripMenuItem HelpVideoHeadspaceMenuItem;

	private ToolStripSeparator toolStripSeparator9;

	private ToolStripMenuItem HelpVideoRWMenuItem;

	private ToolStripMenuItem HelpVideoRWInventoryMenuItem;

	private ToolStripMenuItem HelpVideoRWOperationMenuItem;

	private ToolStripMenuItem HelpVideoBulletSelectionMenuItem;

	private ToolStripMenuItem HelpVideoSDBCMenuItem;

	private ToolStripMenuItem HelpVideoRWLoadDataMenuItem;

	private ToolStripMenuItem HelpVideoRWBatchEditorMenuItem;

	private ToolStripMenuItem HelpVideoRWBallisticsCalculatorMenuItem;

	private ToolStripMenuItem FilePrintSupplyShoppingListMenuItem;

	private ToolStripMenuItem FilePrintAmmoShoppingListMenuItem;

	private ToolStripMenuItem ToolsTargetCalculatorMenuItem;

	private ToolStripMenuItem HelpVideoRWTargetCalculatorMenuItem;

	private ToolStripMenuItem FileExportMenuItem;

	private ToolStripMenuItem HelpVideoRWCrossUseMenuItem;

	private ToolStripMenuItem HelpVideoRWExportingDataMenuItem;

	private ToolStripMenuItem HelpVideoRWSettingJumpMenuItem;

	private CheckBox checkBox1;

	private CheckBox checkBox2;

	private RadioButton radioButton1;

	private RadioButton radioButton2;

	private Button button1;

	private ToolStripSeparator toolStripSeparator10;

	private ToolStripMenuItem ToolsIntegrityCheckerMenuItem;

	private ToolStripMenuItem FileImportMenuItem;

	private TabPage BallisticsTab;

	private GroupBox WindDriftChartGroup;

	private Label label6;

	private Button ResetWindageTurretButton;

	private Label DriftTurretTypeLabel;

	private Label label23;

	private NumericUpDown WindageTurretUpDown;

	private Label ReferenceDataDriftLegendLabel;

	private Label CurrentDataDriftLegendLabel;

	private CheckBox ShowWindDriftRangeMarkersCheckBox;

	private PictureBox WindDriftChart;

	private GroupBox BulletDropChartGroup;

	private Label BallisticsSoundSpeedLabel;

	private Label label35;

	private Label label5;

	private Button ResetElevationTurretButton;

	private Label TurretTypeLabel;

	private Label BallisticsMuzzleHeightLabel;

	private Label label21;

	private NumericUpDown ElevationTurretUpDown;

	private CheckBox ShowTransonicMarkersCheckBox;

	private CheckBox ShowApexMarkerCheckBox;

	private Label ReferenceDataLegendLabel;

	private Label CurrentDataLegendLabel;

	private CheckBox ShowGroundStrikeMarkerCheckBox;

	private CheckBox ShowDropChartRangeMarkersCheckBox;

	private PictureBox BulletDropChart;

	private Label label4;

	private GroupBox DropTableGroup;

	private Button BallisticsPrintButton;

	private CheckBox BallisticsUseSFCheckBox;

	private CheckBox CompareToReferenceBulletCheckBox;

	private ListView BallisticsListView;

	private ColumnHeader RangeHeader;

	private ColumnHeader DropHeader;

	private ColumnHeader DropMOAHeader;

	private ColumnHeader WindDriftHeader;

	private ColumnHeader WindDriftMOAHeader;

	private ColumnHeader VelocityHeader;

	private ColumnHeader EnergyHeader;

	private ColumnHeader TimeOfFlightHeader;

	private ColumnHeader ScopeClickHeader;

	private ColumnHeader SFHeader;

	private ColumnHeader AdjBCHeader;

	private Label label17;

	private Label MuzzleVelocityMeasurementLabel;

	private cIntegerValueTextBox BallisticsMuzzleVelocityTextBox;

	private GroupBox BallisticsDatabaseGroupBox;

	private Label label2;

	private cFirearmTypeCombo BallisticsFirearmTypeCombo;

	private Button BallisticsResetButton;

	private RadioButton BallisticsLoadDataVelocityRadioButton;

	private RadioButton BallisticsBatchTestVelocityRadioButton;

	private ComboBox BallisticsBulletCombo;

	private ComboBox BallisticsCaliberCombo;

	private Label label11;

	private ComboBox BallisticsChargeCombo;

	private Label label12;

	private ComboBox BallisticsFirearmCombo;

	private Label label10;

	private ComboBox BallisticsLoadCombo;

	private Label label13;

	private Label label9;

	private ComboBox BallisticsBatchCombo;

	private Label label8;

	private GroupBox BallisticsInputDataGroupBox;

	private GroupBox groupBox2;

	private CheckBox BallisticsUseStationPressureCheckBox;

	private Label BallisticsStationPressureLabel;

	private Label TemperatureMeasurementLabel;

	private Label label14;

	private CheckBox BallisticsUseDensityAltitudeCheckBox;

	private cIntegerValueTextBox BallisticsTemperatureTextBox;

	private Label BallisticsDensityAltitudeLabel;

	private Label label7;

	private cIntegerValueTextBox BallisticsHumidityTextBox;

	private cIntegerValueTextBox BallisticsAltitudeTextBox;

	private Label label22;

	private Label AltitudeMeasurementLabel;

	private Label label32;

	private Label BallisticsPressureMeasurementLabel;

	private Label label25;

	private Label label30;

	private Label label19;

	private Label label31;

	private cDoubleValueTextBox BallisticsPressureTextBox;

	private Label WindSpeedMeasurementLabel;

	private cIntegerValueTextBox BallisticsWindSpeedTextBox;

	private Label CrossWindLabel;

	private Label HeadWindLabel;

	private cIntegerValueTextBox BallisticsWindDirectionTextBox;

	private cDoubleValueTextBox BallisticsTwistTextBox;

	private Label TwistMeasurementLabel;

	private Label label33;

	private cDoubleValueTextBox BallisticsBulletLengthTextBox;

	private Label BulletLengthMeasurementLabel;

	private Label label29;

	private CheckBox ShowReferenceDataCheckBox;

	private GroupBox groupBox1;

	private Label MaxRangeMeasurementLabel;

	private Label label34;

	private Label label36;

	private Label label38;

	private Label IncrementMeasurementLabel;

	private cIntegerValueTextBox BallisticsIncrementTextBox;

	private Label MinRangeMeasurementLabel;

	private cIntegerValueTextBox BallisticsMinRangeTextBox;

	private cIntegerValueTextBox BallisticsMaxRangeTextBox;

	private Label label3;

	private cIntegerValueTextBox BallisticsTargetRangeTextBox;

	private Label TargetRangeMeasurementLabel;

	private ComboBox BallisticsTurretTypeComboBox;

	private cDoubleValueTextBox BallisticsSightHeightTextBox;

	private Label SightHeightMeasurementLabel;

	private cDoubleValueTextBox BallisticsScopeClickTextBox;

	private cDoubleValueTextBox BallisticsBCTextBox;

	private cIntegerValueTextBox BallisticsZeroRangeTextBox;

	private Label ZeroRangeMeasurementLabel;

	private cDoubleValueTextBox BallisticsBulletDiameterTextBox;

	private Label BulletDiameterMeasurementLabel;

	private cDoubleValueTextBox BallisticsBulletWeightTextBox;

	private Label BulletWeightMeasurementLabel;

	private Button SaveReferenceBulletButton;

	private Button RestoreReferenceBulletButton;

	private Label label28;

	private Label label26;

	private Label label24;

	private Label label18;

	private Label label16;

	private Label label15;

	private TabPage AmmoTab;

	private GroupBox AmmunitionFiltersGroupBox;

	private cFirearmTypeCombo AmmunitionFirearmTypeCombo;

	private CheckBox AmmoMyReloadsCheckBox;

	private CheckBox AmmoFactoryReloadsCheckBox;

	private CheckBox AmmoMinStockCheckBox;

	private CheckBox AmmoFactoryCheckBox;

	private CheckBox AmmoNonZeroCheckBox;

	private ComboBox AmmunitionCaliberCombo;

	private Label label52;

	private ComboBox AmmunitionManufacturerCombo;

	private GroupBox AmmoInventoryGroup;

	private Button AmmoCostAnalysisButton;

	private Button ViewAmmoInventoryButton;

	private Button EditAmmoInventoryButton;

	private GroupBox AmmoPrintOptionsGroupBox;

	private Label NoAmmoListLabel;

	private RadioButton AmmoPrintCheckedRadioButton;

	private RadioButton AmmoPrintAllRadioButton;

	private Button AmmoListPrintButton;

	private Button ViewAmmoButton;

	private Button RemoveAmmoButton;

	private Button EditAmmoButton;

	private Button AddAmmoButton;

	private TabPage BatchEditorTab;

	private Label BatchNotTrackedLabel;

	private Label NoInventoryWarningLabel;

	private GroupBox BatchEditorActionsGroupBox;

	private Button CopyBatchButton;

	private Button PrintCheckedBatchLabelsButton;

	private CheckBox ShowArchivedBatchesCheckBox;

	private Button UnarchiveCheckedButton;

	private Button ArchiveCheckedButton;

	private Button ViewBatchButton;

	private Button RemoveBatchButton;

	private Button EditBatchButton;

	private Button AddBatchButton;

	private GroupBox BatchFiltersGroupBox;

	private cFirearmTypeCombo BatchFirearmTypeCombo;

	private ComboBox BatchCaliberCombo;

	private Label BatchBulletLabel;

	private ComboBox BatchBulletCombo;

	private ComboBox BatchPowderCombo;

	private TabPage LoadDataTab;

	private Label LoadDataListViewInfoLabel;

	private Button ViewLoadButton;

	private Button RemoveLoadButton;

	private Button EditLoadButton;

	private Button AddLoadButton;

	private GroupBox LoadDataFiltersGroupBox;

	private cFirearmTypeCombo LoadDataFirearmTypeCombo;

	private ComboBox LoadDataCaliberCombo;

	private ComboBox LoadDataBulletCombo;

	private ComboBox LoadDataPowderCombo;

	private GroupBox groupBox5;

	private Button ShareFileButton;

	private Button LoadDataDeselectAllButton;

	private Button LoadShoppingListButton;

	private Button LoadDataSelectAllButton;

	private Button EvaluateLoadButton;

	private TabPage SuppliesTab;

	private GroupBox groupBox4;

	private ComboBox SupplyCaliberCombo;

	private Label SupplyCaliberLabel;

	private ComboBox SupplyTypeCombo;

	private cFirearmTypeCombo SupplyFirearmTypeCombo;

	private ComboBox SupplyManufacturerCombo;

	private CheckBox HideUncheckedSuppliesCheckBox;

	private Button DeselectAllSuppliesButton;

	private Button SelectAllSuppliesButton;

	private CheckBox SuppliesMinStockCheckBox;

	private CheckBox SuppliesNonZeroCheckBox;

	private GroupBox SuppliesInventoryGroup;

	private Button SuppliesCostAnalysisButton;

	private Button ViewInventoryButton;

	private Button EditInventoryButton;

	private GroupBox SuppliesPrintOptionsGroupBox;

	private Label SupplyListFilterCountLabel;

	private RadioButton SuppliesPrintCheckedRadioButton;

	private RadioButton SuppliesPrintAllRadioButton;

	private Button SupplyListPrintButton;

	private Label SupplyCountLabel;

	private Button ViewSupplyButton;

	private Button RemoveSupplyButton;

	private Button EditSupplyButton;

	private Button AddSupplyButton;

	private TabPage FirearmsTab;

	private GroupBox FirearmAccessoriesGroupBox;

	private GroupBox FirearmAccessoriesCostDetailsGroupBox;

	private Label FirearmAccessoriesGrandTotalLabel;

	private Label label43;

	private Label FirearmAccessoriesTotalShippingLabel;

	private Label FirearmAccessoriesTotalTaxLabel;

	private Label label49;

	private Label label50;

	private Label FirearmAccessoriesTotalCostLabel;

	private Label FirearmAccessoriesCountLabel;

	private Label label53;

	private Label label55;

	private GroupBox groupBox3;

	private CheckBox FirearmsLightFilterCheckBox;

	private CheckBox FirearmsMagnifierFilterCheckBox;

	private CheckBox FirearmsOtherFilterCheckBox;

	private CheckBox FirearmsPartsFilterCheckBox;

	private CheckBox FirearmsBipodFilterCheckBox;

	private CheckBox FirearmsFurnitureFilterCheckBox;

	private CheckBox FirearmsTriggerFilterCheckBox;

	private CheckBox FirearmsLaserFilterCheckBox;

	private CheckBox FirearmsRedDotFilterCheckBox;

	private CheckBox FirearmsScopeFilterCheckBox;

	private GroupBox FirearmAccessoriesActionsGroupBox;

	private Button FirearmAccessoriesPrintButton;

	private CheckBox FirearmAccessoriesShowGroupsCheckBox;

	private CheckBox FirearmAccessoriesShowAllCheckBox;

	private Button FirearmAccessoryAttachButton;

	private Button RemoveFirearmAccessoryButton;

	private Button AddFirearmAccessoryButton;

	private Button EditFirearmAccessoryButton;

	private Button ViewFirearmAccessoryButton;

	private GroupBox FirearmsGroupBox;

	private GroupBox FirearmCollectionGroupBox;

	private Label FirearmCollectionOtherFeesLabel;

	private Label FirearmCollectionTransferFeesLabel;

	private Label label48;

	private Label label51;

	private Label FirearmCollectionGrandTotalLabel;

	private Label FirearmCollectionTotalCostLabel;

	private Label label58;

	private Label label59;

	private Label FirearmCollectionTotalShippingLabel;

	private Label FirearmCollectionTotalTaxLabel;

	private Label label62;

	private Label label63;

	private Label FirearmCollectionAccessoryCostLabel;

	private Label FirearmCollectionCostLabel;

	private Label label66;

	private Label label67;

	private GroupBox FirearmCostDetailsGroupBox;

	private Label FirearmOtherFeesLabel;

	private Label FirearmTransferFeesLabel;

	private Label label44;

	private Label label47;

	private Label FirearmGrandTotalLabel;

	private Label FirearmTotalCostsLabel;

	private Label label45;

	private Label label46;

	private Label FirearmTotalShippingLabel;

	private Label FirearmTotalTaxesLabel;

	private Label label41;

	private Label label42;

	private Label FirearmAccessoryCostLabel;

	private Label FirearmCostLabel;

	private Label label27;

	private Label label20;

	private Button RemoveFirearmButton;

	private Button AddFirearmButton;

	private GroupBox FirearmPrintOptionsGroupBox;

	private CheckBox FirearmPrintSpecsCheckBox;

	private CheckBox FirearmPrintDetailCheckBox;

	private RadioButton FirearmPrintAllRadioButton;

	private RadioButton FirearmPrintCheckedRadioButton;

	private Button FirearmPrintButton;

	private Button EditFirearmButton;

	private Button ViewFirearmButton;

	private TabPage CalibersTab;

	private CheckBox HideUncheckedCalibersCheckBox;

	private Label CaliberCountLabel;

	private Button ViewCaliberButton;

	private Button RemoveCaliberButton;

	private Button EditCaliberButton;

	private Button AddCaliberButton;

	private TabPage ManufacturersTab;

	private Button ViewManufacturerButton;

	private Button RemoveManufacturerButton;

	private Button EditManufacturerButton;

	private Button AddManufacturerButton;

	private TabControl MainTabControl;

	private TabPage ToolsTab;

	private GroupBox ToolsCostsGroupBox;

	private Label ToolsGrandTotalLabel;

	private Label label64;

	private Label ToolsTotalShippingLabel;

	private Label ToolsTotalTaxLabel;

	private Label label69;

	private Label label70;

	private Label ToolsTotalCostLabel;

	private Label ToolsCountLabel;

	private Label label73;

	private Label label74;

	private GroupBox ToolsFiltersGroupBox;

	private CheckBox ToolsCasePrepFilterCheckBox;

	private CheckBox ToolsDieAccessoriesFilterCheckBox;

	private CheckBox ToolsBooksFilterCheckBox;

	private CheckBox ToolsGunsmithingFilterCheckBox;

	private CheckBox ToolsCastingFilterCheckBox;

	private CheckBox ToolsMeasurementToolsFilterCheckBox;

	private CheckBox ToolsPowderToolsFilterCheckBox;

	private CheckBox ToolsDiesFilterCheckBox;

	private CheckBox ToolsPressesFilterCheckBox;

	private CheckBox ToolsPressAccessoriesFilterCheckBox;

	private CheckBox ToolsOtherFilterCheckBox;

	private Button ViewToolButton;

	private Button RemoveToolButton;

	private Button EditToolButton;

	private Button AddToolButton;

	private CheckBox AmmoShowCostPerBoxCheckBox;

	private CheckBox ToolsShowGroupsCheckBox;

	private ToolStripMenuItem ToolsSAAMIWebsiteMenuItem;

	private CheckBox FirearmsSuppressorFilterCheckBox;

	private CheckBox FirearmsMagazineFilterCheckBox;

	private ToolStripMenuItem HelpHomeMenuItem;

	private void AddTool(cTool Tool)
	{
		foreach (cTool tool in m_DataFiles.ToolList)
		{
			if (tool.CompareTo(Tool) == 0)
			{
				return;
			}
		}
		m_DataFiles.ToolList.Add(Tool);
		m_ToolsListView.AddTool(Tool);
		AddToolButton.Focus();
	}

	public void InitializeToolTab()
	{
		if (!m_fToolsTabInitialized)
		{
			m_ToolsListView = new cToolListView(m_DataFiles);
			ToolsTab.Controls.Add(m_ToolsListView);
			AddToolButton.Click += OnAddTool;
			EditToolButton.Click += OnEditTool;
			ViewToolButton.Click += OnViewTool;
			RemoveToolButton.Click += OnRemoveTool;
			m_ToolsListView.SelectedIndexChanged += OnToolSelected;
			m_ToolsListView.DoubleClick += OnToolDoubleClicked;
			ToolsPressesFilterCheckBox.Click += OnToolFilterClicked;
			ToolsPressAccessoriesFilterCheckBox.Click += OnToolFilterClicked;
			ToolsDiesFilterCheckBox.Click += OnToolFilterClicked;
			ToolsDieAccessoriesFilterCheckBox.Click += OnToolFilterClicked;
			ToolsPowderToolsFilterCheckBox.Click += OnToolFilterClicked;
			ToolsCasePrepFilterCheckBox.Click += OnToolFilterClicked;
			ToolsMeasurementToolsFilterCheckBox.Click += OnToolFilterClicked;
			ToolsCastingFilterCheckBox.Click += OnToolFilterClicked;
			ToolsGunsmithingFilterCheckBox.Click += OnToolFilterClicked;
			ToolsBooksFilterCheckBox.Click += OnToolFilterClicked;
			ToolsOtherFilterCheckBox.Click += OnToolFilterClicked;
			m_fToolsTabInitialized = true;
		}
		ToolsPressesFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsPressesFilter;
		ToolsPressAccessoriesFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsPressAccessoriesFilter;
		ToolsDiesFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsDiesFilter;
		ToolsDieAccessoriesFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsDieAccessoriesFilter;
		ToolsPowderToolsFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsPowderToolsFilter;
		ToolsCasePrepFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsCasePrepFilter;
		ToolsMeasurementToolsFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsMeasurementToolsFilter;
		ToolsCastingFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsCastingFilter;
		ToolsGunsmithingFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsGunsmithingFilter;
		ToolsBooksFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsBooksFilter;
		ToolsOtherFilterCheckBox.Checked = m_DataFiles.Preferences.ToolsOtherFilter;
		SetToolsCostDetails();
		UpdateToolsTabButtons();
	}

	protected void OnAddTool(object sender, EventArgs args)
	{
		Cursor = Cursors.WaitCursor;
		cToolForm cToolForm2 = new cToolForm(null, m_DataFiles);
		Cursor = Cursors.Default;
		if (cToolForm2.ShowDialog() == DialogResult.OK)
		{
			cTool tool = cToolForm2.Tool;
			m_DataFiles.Preferences.LastTool = cToolForm2.Tool;
			m_ToolsListView.Focus();
			foreach (cTool tool2 in m_DataFiles.ToolList)
			{
				if (tool2.CompareTo(tool) == 0)
				{
					return;
				}
			}
			AddTool(tool);
		}
		UpdateToolsTabButtons();
	}

	protected void OnEditTool(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_ToolsListView.SelectedItems[0];
		if (listViewItem == null)
		{
			return;
		}
		cTool cTool2 = (cTool)listViewItem.Tag;
		if (cTool2 != null)
		{
			Cursor = Cursors.WaitCursor;
			cToolForm cToolForm2 = new cToolForm(cTool2, m_DataFiles);
			Cursor = Cursors.Default;
			if (cToolForm2.ShowDialog() == DialogResult.OK)
			{
				cTool tool = cToolForm2.Tool;
				m_DataFiles.Preferences.LastTool = cToolForm2.Tool;
				UpdateTool(cTool2, tool);
			}
			UpdateToolsTabButtons();
			m_ToolsListView.Focus();
		}
	}

	protected void OnToolDoubleClicked(object sender, EventArgs args)
	{
		if (m_ToolsListView.SelectedItems.Count > 0)
		{
			m_DataFiles.Preferences.LastToolSelected = (cTool)(sender as ListView).SelectedItems[0].Tag;
			OnEditTool(sender, args);
		}
		UpdateToolsTabButtons();
	}

	protected void OnToolFilterClicked(object sender, EventArgs args)
	{
		switch ((sender as CheckBox).Name)
		{
		case "ToolsPressesFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.Press, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsPressesFilter = (sender as CheckBox).Checked;
			break;
		case "ToolsPressAccessoriesFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.PressAccessory, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsPressAccessoriesFilter = (sender as CheckBox).Checked;
			break;
		case "ToolsDiesFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.Die, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsDiesFilter = (sender as CheckBox).Checked;
			break;
		case "ToolsDieAccessoriesFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.DieAccessory, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsDieAccessoriesFilter = (sender as CheckBox).Checked;
			break;
		case "ToolsPowderToolsFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.PowderTool, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsPowderToolsFilter = (sender as CheckBox).Checked;
			break;
		case "ToolsCasePrepFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.CasePrepTool, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsCasePrepFilter = (sender as CheckBox).Checked;
			break;
		case "ToolsMeasurementToolsFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.MeasurementTool, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsMeasurementToolsFilter = (sender as CheckBox).Checked;
			break;
		case "ToolsCastingFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.BulletCasting, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsCastingFilter = (sender as CheckBox).Checked;
			break;
		case "ToolsGunsmithingFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.Gunsmithing, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsGunsmithingFilter = (sender as CheckBox).Checked;
			break;
		case "ToolsBooksFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.Book, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsBooksFilter = (sender as CheckBox).Checked;
			break;
		case "ToolsOtherFilterCheckBox":
			m_ToolsListView.Filter(cTool.eToolTypes.Other, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.ToolsOtherFilter = (sender as CheckBox).Checked;
			break;
		}
		SetToolsCostDetails();
		UpdateToolsTabButtons();
	}

	protected void OnToolSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_ToolsListView.Populating)
		{
			cTool cTool2 = null;
			if (m_ToolsListView.SelectedItems.Count > 0)
			{
				cTool2 = (cTool)m_ToolsListView.SelectedItems[0].Tag;
				m_DataFiles.Preferences.LastToolSelected = cTool2;
			}
			UpdateToolsTabButtons();
		}
	}

	protected void OnRemoveTool(object sender, EventArgs args)
	{
		cTool cTool2 = null;
		ListViewItem listViewItem = m_ToolsListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cTool2 = (cTool)listViewItem.Tag;
		}
		if (cTool2 == null)
		{
			m_ToolsListView.Focus();
			return;
		}
		if (MessageBox.Show(this, "Are you sure you wish to remove this tool/accessory?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			m_DataFiles.DeleteTool(cTool2);
			m_ToolsListView.Items.Remove(listViewItem);
		}
		UpdateToolsTabButtons();
		m_ToolsListView.Focus();
	}

	protected void OnViewTool(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_ToolsListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cTool cTool2 = (cTool)listViewItem.Tag;
			if (cTool2 != null)
			{
				Cursor = Cursors.WaitCursor;
				cToolForm cToolForm2 = new cToolForm(cTool2, m_DataFiles, fViewOnly: true);
				Cursor = Cursors.Default;
				cToolForm2.ShowDialog();
				m_ToolsListView.Focus();
			}
		}
	}

	public void PopulateToolsListView()
	{
		m_ToolsListView.Populate();
		UpdateToolsTabButtons();
	}

	public void SetToolsCostDetails()
	{
		int num = 0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		foreach (ListViewItem item in m_ToolsListView.Items)
		{
			cTool cTool2 = (cTool)item.Tag;
			if (cTool2 != null)
			{
				num++;
				num3 += cTool2.Tax;
				num4 += cTool2.Shipping;
				num2 += cTool2.PurchasePrice;
			}
		}
		num5 = num2 + num3 + num4;
		ToolsCountLabel.Text = $"{num}";
		ToolsTotalCostLabel.Text = $"{num2:N2}";
		ToolsTotalTaxLabel.Text = $"{num3:N2}";
		ToolsTotalShippingLabel.Text = $"{num4:N2}";
		num5 = num2 + num3 + num4;
		ToolsGrandTotalLabel.Text = $"{m_DataFiles.Preferences.Currency}{num5:N2}";
	}

	private void UpdateTool(cTool OldTool, cTool NewTool)
	{
		foreach (cTool tool in m_DataFiles.ToolList)
		{
			if (tool.CompareTo(OldTool) != 0)
			{
				continue;
			}
			tool.Copy(NewTool);
			ListViewItem listViewItem = null;
			foreach (ListViewItem item in m_ToolsListView.Items)
			{
				if ((item.Tag as cTool).CompareTo(tool) == 0)
				{
					listViewItem = item;
					break;
				}
			}
			if (listViewItem != null)
			{
				try
				{
					m_ToolsListView.Items.Remove(listViewItem);
				}
				catch
				{
				}
				m_ToolsListView.AddTool(tool);
			}
			return;
		}
		AddTool(NewTool);
	}

	private void UpdateToolsTabButtons()
	{
		if (m_fToolsTabInitialized)
		{
			SetToolsCostDetails();
			EditToolButton.Enabled = m_ToolsListView.SelectedItems.Count > 0;
			ViewToolButton.Enabled = m_ToolsListView.SelectedItems.Count > 0;
			RemoveToolButton.Enabled = m_ToolsListView.SelectedItems.Count > 0;
		}
	}

	private void ClearBallisticsDatabaseInfo()
	{
		m_DataFiles.Preferences.BallisticsFirearm = null;
		m_DataFiles.Preferences.BallisticsBatch = null;
		m_DataFiles.Preferences.BallisticsLoad = null;
		m_DataFiles.Preferences.BallisticsCharge = 0.0;
		m_DataFiles.Preferences.BallisticsCaliber = null;
		m_DataFiles.Preferences.BallisticsBullet = null;
		PopulateBallisticsFirearmCombo();
	}

	private void ClearBallisticsResults()
	{
		BallisticsListView.Items.Clear();
		SetChartBackgrounds();
	}

	public void InitializeBallisticsTab()
	{
		if (!m_fBallisticsTabInitialized)
		{
			BallisticsBCTextBox.TextChanged += OnBallisticsBCChanged;
			BallisticsBulletDiameterTextBox.TextChanged += OnBallisticsBulletDiameterChanged;
			BallisticsBulletWeightTextBox.TextChanged += OnBallisticsBulletWeightChanged;
			BallisticsBulletLengthTextBox.TextChanged += OnBallisticsBulletLengthChanged;
			BallisticsMuzzleVelocityTextBox.TextChanged += OnBallisticsMuzzleVelocityChanged;
			BallisticsZeroRangeTextBox.TextChanged += OnBallisticsZeroRangeChanged;
			BallisticsSightHeightTextBox.TextChanged += OnBallisticsSightHeightChanged;
			BallisticsScopeClickTextBox.TextChanged += OnBallisticsScopeClickChanged;
			BallisticsTurretTypeComboBox.SelectedIndexChanged += OnBallisticsTurretTypeSelected;
			BallisticsTwistTextBox.TextChanged += OnBallisticsTwistChanged;
			BallisticsTemperatureTextBox.TextChanged += OnBallisticsTemperatureChanged;
			BallisticsWindSpeedTextBox.TextChanged += OnBallisticsWindSpeedChanged;
			BallisticsWindDirectionTextBox.TextChanged += OnBallisticsWindDirectionChanged;
			BallisticsAltitudeTextBox.TextChanged += OnBallisticsAltitudeChanged;
			BallisticsUseDensityAltitudeCheckBox.Click += OnBallisticsUseDensityAltitudeClicked;
			BallisticsUseStationPressureCheckBox.Click += OnBallisticsUseStationPressureClicked;
			BallisticsPressureTextBox.TextChanged += OnBallisticsPressureChanged;
			BallisticsHumidityTextBox.TextChanged += OnBallisticsHumidityChanged;
			BallisticsMinRangeTextBox.TextChanged += OnBallisticsMinRangeChanged;
			BallisticsMaxRangeTextBox.TextChanged += OnBallisticsMaxRangeChanged;
			BallisticsIncrementTextBox.TextChanged += OnBallisticsIncrementChanged;
			BallisticsTargetRangeTextBox.TextChanged += OnBallisticsTargetRangeChanged;
			BallisticsBatchCombo.SelectedIndexChanged += OnBallisticsBatchSelected;
			BallisticsBulletCombo.SelectedIndexChanged += OnBallisticsBulletSelected;
			BallisticsCaliberCombo.SelectedIndexChanged += OnBallisticsCaliberSelected;
			BallisticsChargeCombo.SelectedIndexChanged += OnBallisticsChargeSelected;
			BallisticsFirearmCombo.SelectedIndexChanged += OnBallisticsFirearmSelected;
			BallisticsFirearmTypeCombo.SelectedIndexChanged += OnBallisticsFirearmTypeSelected;
			BallisticsLoadCombo.SelectedIndexChanged += OnBallisticsLoadSelected;
			BallisticsBatchTestVelocityRadioButton.Click += OnBallisticsBatchTestVelocityClicked;
			BallisticsLoadDataVelocityRadioButton.Click += OnBallisticsLoadDataVelocityClicked;
			BallisticsResetButton.Click += OnBallisticsResetClicked;
			SaveReferenceBulletButton.Click += OnSaveReferenceBulletClicked;
			RestoreReferenceBulletButton.Click += OnRestoreReferenceBulletClicked;
			CompareToReferenceBulletCheckBox.Click += OnCompareToReferenceBulletClicked;
			BallisticsUseSFCheckBox.Click += OnUseSFClicked;
			ElevationTurretUpDown.ValueChanged += OnBallisticsElevationTurretChanged;
			WindageTurretUpDown.ValueChanged += OnBallisticsWindageTurretChanged;
			ResetElevationTurretButton.Click += OnBallisticsResetElevationTurretClicked;
			ResetWindageTurretButton.Click += OnBallisticsResetWindageTurretClicked;
			ShowApexMarkerCheckBox.Click += OnShowApexMarkersClicked;
			ShowDropChartRangeMarkersCheckBox.Click += OnShowDropChartRangeMarkersClicked;
			ShowGroundStrikeMarkerCheckBox.Click += OnShowGroundStrikeMarkersClicked;
			ShowReferenceDataCheckBox.Click += OnShowReferenceDataClicked;
			ShowTransonicMarkersCheckBox.Click += OnShowTransonicMarkersClicked;
			ShowWindDriftRangeMarkersCheckBox.Click += OnShowWindDriftRangeMarkersClicked;
			BallisticsPrintButton.Click += OnBallisticsPrintClicked;
			m_nDropChartHeight = BulletDropChart.Height;
			m_nDropChartWidth = BulletDropChart.Width;
			PopulateBallisticsTurretTypeCombo();
			if (m_DataFiles.Preferences.BallisticsData == null)
			{
				m_DataFiles.Preferences.BallisticsData = new cBallistics();
			}
			m_BallisticsData = new cBallistics(m_DataFiles.Preferences.BallisticsData);
			m_DropChartTarget = Resources.DropChartTarget;
			m_DropChartStandingShooter = Resources.DropChartStandingShooter;
			m_DriftChartShooter = Resources.DriftChartShooter;
			m_GroundStrike = Resources.GroundStrike;
			SetChartBackgrounds();
			if (m_KestrelTimer == null)
			{
				m_KestrelTimer = new Timer();
			}
			m_KestrelTimer.Interval = 1000;
			SetStaticToolTips();
			m_fBallisticsTabInitialized = true;
		}
		m_BallisticsData = new cBallistics(m_DataFiles.Preferences.BallisticsData);
		PopulateBallisticsTab();
	}

	protected void OnBallisticsAltitudeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			SetBallisticsAltitude();
			SetDensityAltitude();
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsBatchSelected(object sender, EventArgs args)
	{
		if (m_fBallisticsTabInitialized && !m_fPopulating)
		{
			PopulateBallisticsLoadCombo();
		}
	}

	protected void OnBallisticsBatchTestVelocityClicked(object sender, EventArgs args)
	{
		BallisticsBatchTestVelocityRadioButton.Checked = !BallisticsBatchTestVelocityRadioButton.Checked;
		if (BallisticsBatchTestVelocityRadioButton.Checked && BallisticsLoadDataVelocityRadioButton.Checked)
		{
			BallisticsLoadDataVelocityRadioButton.Checked = false;
		}
		SetBallisticsData();
	}

	protected void OnBallisticsBulletSelected(object sender, EventArgs args)
	{
		if (m_fBallisticsTabInitialized && !m_fPopulating)
		{
			SetBallisticsData();
		}
	}

	protected void OnBallisticsCaliberSelected(object sender, EventArgs args)
	{
		if (m_fBallisticsTabInitialized && !m_fPopulating)
		{
			PopulateBallisticsBulletCombo();
		}
	}

	protected void OnBallisticsChargeSelected(object sender, EventArgs args)
	{
		if (m_fBallisticsTabInitialized && !m_fPopulating)
		{
			PopulateBallisticsCaliberCombo();
		}
	}

	protected void OnBallisticsBCChanged(object sender, EventArgs args)
	{
		if (m_fBallisticsTabInitialized && !m_fPopulating)
		{
			m_BallisticsData.BallisticCoefficient = BallisticsBCTextBox.Value;
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsBulletDiameterChanged(object sender, EventArgs args)
	{
		if (m_fBallisticsTabInitialized && !m_fPopulating)
		{
			m_BallisticsData.BulletDiameter = cDataFiles.MetricToStandard(BallisticsBulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsBulletLengthChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.BulletLength = cDataFiles.MetricToStandard(BallisticsBulletLengthTextBox.Value, cDataFiles.eDataType.Dimension);
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsBulletWeightChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.BulletWeight = cDataFiles.MetricToStandard(BallisticsBulletWeightTextBox.Value, cDataFiles.eDataType.BulletWeight);
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsElevationTurretChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData(fCalculateTable: false);
			}
		}
	}

	protected void OnBallisticsFirearmSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			PopulateBallisticsBatchCombo();
		}
	}

	protected void OnBallisticsFirearmTypeSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			PopulateBallisticsFirearmCombo();
		}
	}

	protected void OnBallisticsHumidityChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			SetBallisticsHumidity();
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsIncrementChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.Increment = cDataFiles.MetricToStandard(BallisticsIncrementTextBox.Value, cDataFiles.eDataType.Range);
			m_DataFiles.Preferences.BallisticsData.Increment = cDataFiles.MetricToStandard(BallisticsIncrementTextBox.Value, cDataFiles.eDataType.Range);
			SetBallisticsMinMax();
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsLoadSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			PopulateBallisticsChargeCombo();
		}
	}

	protected void OnBallisticsLoadDataVelocityClicked(object sender, EventArgs args)
	{
		BallisticsLoadDataVelocityRadioButton.Checked = !BallisticsLoadDataVelocityRadioButton.Checked;
		if (BallisticsLoadDataVelocityRadioButton.Checked && BallisticsBatchTestVelocityRadioButton.Checked)
		{
			BallisticsBatchTestVelocityRadioButton.Checked = false;
		}
		SetBallisticsData();
	}

	protected void OnBallisticsMaxRangeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.MaxRange = cDataFiles.MetricToStandard(BallisticsMaxRangeTextBox.Value, cDataFiles.eDataType.Range);
			m_DataFiles.Preferences.BallisticsData.MaxRange = (int)cDataFiles.MetricToStandard(BallisticsMaxRangeTextBox.Value, cDataFiles.eDataType.Range);
			SetBallisticsMinMax();
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsMinRangeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.MinRange = (int)cDataFiles.MetricToStandard(BallisticsMinRangeTextBox.Value, cDataFiles.eDataType.Range);
			m_DataFiles.Preferences.BallisticsData.MinRange = (int)cDataFiles.MetricToStandard(BallisticsMinRangeTextBox.Value, cDataFiles.eDataType.Range);
			SetBallisticsMinMax();
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsMuzzleVelocityChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.MuzzleVelocity = (int)cDataFiles.MetricToStandard(BallisticsMuzzleVelocityTextBox.Value, cDataFiles.eDataType.Velocity);
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsPressureChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			SetBallisticsPressure();
			SetDensityAltitude();
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsPrintClicked(object sender, EventArgs args)
	{
		new cBallisticsPreviewDialog(m_DataFiles, BallisticsListView, m_BallisticsData, BulletDropChart.Image, WindDriftChart.Image).ShowDialog();
	}

	protected void OnBallisticsResetClicked(object sender, EventArgs args)
	{
		ClearBallisticsDatabaseInfo();
		SetBallisticsMinMax();
		UpdateBallisticsTabButtons();
		if (m_fCalculateOK)
		{
			PopulateBallisticsData();
		}
	}

	protected void OnBallisticsResetElevationTurretClicked(object sender, EventArgs args)
	{
		ElevationTurretUpDown.Value = 0m;
		UpdateBallisticsTabButtons();
		if (m_fCalculateOK)
		{
			PopulateBallisticsData();
		}
	}

	protected void OnBallisticsResetWindageTurretClicked(object sender, EventArgs args)
	{
		WindageTurretUpDown.Value = 0m;
		UpdateBallisticsTabButtons();
		if (m_fCalculateOK)
		{
			PopulateBallisticsData();
		}
	}

	protected void OnBallisticsScopeClickChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.ScopeClick = BallisticsScopeClickTextBox.Value;
			m_DataFiles.Preferences.BallisticsData.ScopeClick = BallisticsScopeClickTextBox.Value;
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsSightHeightChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.SightHeight = cDataFiles.MetricToStandard(BallisticsSightHeightTextBox.Value, cDataFiles.eDataType.Firearm);
			m_DataFiles.Preferences.BallisticsData.SightHeight = cDataFiles.MetricToStandard(BallisticsSightHeightTextBox.Value, cDataFiles.eDataType.Firearm);
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsTargetRangeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.TargetRange = (int)cDataFiles.MetricToStandard(BallisticsTargetRangeTextBox.Value, cDataFiles.eDataType.Range);
			m_DataFiles.Preferences.BallisticsData.TargetRange = (int)cDataFiles.MetricToStandard(BallisticsTargetRangeTextBox.Value, cDataFiles.eDataType.Range);
			SetBallisticsMinMax();
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData(fCalculateTable: false);
			}
		}
	}

	protected void OnBallisticsTemperatureChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			SetBallisticsTemperature();
			SetDensityAltitude();
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsTurretTypeSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.TurretType = (cFirearm.eTurretType)BallisticsTurretTypeComboBox.SelectedIndex;
			m_DataFiles.Preferences.BallisticsData.TurretType = (cFirearm.eTurretType)BallisticsTurretTypeComboBox.SelectedIndex;
			TurretTypeLabel.Text = m_BallisticsData.TurretTypeString;
			DriftTurretTypeLabel.Text = m_BallisticsData.TurretTypeString;
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsTwistChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.Twist = cDataFiles.MetricToStandard(BallisticsTwistTextBox.Value, cDataFiles.eDataType.Firearm);
			m_DataFiles.Preferences.BallisticsData.Twist = cDataFiles.MetricToStandard(BallisticsTwistTextBox.Value, cDataFiles.eDataType.Firearm);
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsUseDensityAltitudeClicked(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.UseDensityAltitude = BallisticsUseDensityAltitudeCheckBox.Checked;
			m_DataFiles.Preferences.BallisticsData.UseDensityAltitude = BallisticsUseDensityAltitudeCheckBox.Checked;
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsUseStationPressureClicked(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.UseStationPressure = BallisticsUseStationPressureCheckBox.Checked;
			m_DataFiles.Preferences.BallisticsData.UseStationPressure = BallisticsUseStationPressureCheckBox.Checked;
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsWindageTurretChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData(fCalculateTable: false);
			}
		}
	}

	protected void OnBallisticsWindDirectionChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			SetBallisticsWindDirection();
			SetWindage();
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsWindSpeedChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			SetBallisticsWindSpeed();
			SetWindage();
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnBallisticsZeroRangeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_BallisticsData.ZeroRange = (int)cDataFiles.MetricToStandard(BallisticsZeroRangeTextBox.Value, cDataFiles.eDataType.Range);
			m_DataFiles.Preferences.BallisticsData.ZeroRange = (int)cDataFiles.MetricToStandard(BallisticsZeroRangeTextBox.Value, cDataFiles.eDataType.Range);
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	protected void OnCompareToReferenceBulletClicked(object sender, EventArgs args)
	{
		PopulateBallisticsData();
		UpdateBallisticsTabButtons();
	}

	protected void OnRestoreReferenceBulletClicked(object sender, EventArgs args)
	{
		ClearBallisticsDatabaseInfo();
		m_BallisticsData = new cBallistics(m_DataFiles.Preferences.BallisticsData);
		PopulateBallisticsFirearmCombo();
	}

	protected void OnSaveReferenceBulletClicked(object sender, EventArgs args)
	{
		ClearBallisticsDatabaseInfo();
		m_DataFiles.Preferences.BallisticsData = new cBallistics(m_BallisticsData);
		PopulateBallisticsFirearmCombo();
	}

	protected void OnShowApexMarkersClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.ShowApexMarker = ShowApexMarkerCheckBox.Checked;
		PopulateBallisticsData(fCalculateTable: false);
		UpdateBallisticsTabButtons();
		if (m_fCalculateOK)
		{
			PopulateBallisticsData(fCalculateTable: false);
		}
	}

	protected void OnShowDropChartRangeMarkersClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.ShowDropChartRangeMarkers = ShowDropChartRangeMarkersCheckBox.Checked;
		PopulateBallisticsData(fCalculateTable: false);
		UpdateBallisticsTabButtons();
		if (m_fCalculateOK)
		{
			PopulateBallisticsData(fCalculateTable: false);
		}
	}

	protected void OnShowGroundStrikeMarkersClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.ShowGroundStrikeMarkers = ShowGroundStrikeMarkerCheckBox.Checked;
		PopulateBallisticsData(fCalculateTable: false);
		UpdateBallisticsTabButtons();
		if (m_fCalculateOK)
		{
			PopulateBallisticsData(fCalculateTable: false);
		}
	}

	protected void OnShowReferenceDataClicked(object sender, EventArgs args)
	{
		PopulateBallisticsInputData();
		UpdateBallisticsTabButtons();
	}

	protected void OnShowTransonicMarkersClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.ShowTransonicMarkers = ShowTransonicMarkersCheckBox.Checked;
		PopulateBallisticsData(fCalculateTable: false);
		UpdateBallisticsTabButtons();
		if (m_fCalculateOK)
		{
			PopulateBallisticsData(fCalculateTable: false);
		}
	}

	protected void OnShowWindDriftRangeMarkersClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.ShowWindDriftRangeMarkers = ShowWindDriftRangeMarkersCheckBox.Checked;
		PopulateBallisticsData(fCalculateTable: false);
		UpdateBallisticsTabButtons();
		if (m_fCalculateOK)
		{
			PopulateBallisticsData(fCalculateTable: false);
		}
	}

	protected void OnUseSFClicked(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_DataFiles.Preferences.BallisticsUseSF = BallisticsUseSFCheckBox.Checked;
			UpdateBallisticsTabButtons();
			if (m_fCalculateOK)
			{
				PopulateBallisticsData();
			}
		}
	}

	private void PopulateBallisticsAtmosphericData()
	{
		BallisticsAltitudeTextBox.Value = (int)cDataFiles.StandardToMetric(m_BallisticsData.Altitude, cDataFiles.eDataType.Altitude);
		SetBallisticsAltitude();
		BallisticsHumidityTextBox.Value = (int)(m_BallisticsData.Humidity * 100.0);
		SetBallisticsHumidity();
		BallisticsPressureTextBox.Value = cDataFiles.StandardToMetric(m_BallisticsData.Pressure, cDataFiles.eDataType.Pressure);
		SetBallisticsPressure();
		BallisticsTemperatureTextBox.Value = (int)cDataFiles.StandardToMetric(m_BallisticsData.Temperature, cDataFiles.eDataType.Temperature);
		SetBallisticsTemperature();
		BallisticsWindDirectionTextBox.Value = m_BallisticsData.WindDirection;
		SetBallisticsWindDirection();
		BallisticsWindSpeedTextBox.Value = (int)cDataFiles.StandardToMetric(m_BallisticsData.WindSpeed, cDataFiles.eDataType.Speed);
		SetBallisticsWindSpeed();
		SetDensityAltitude();
		SetWindage();
		UpdateBallisticsTabButtons();
		if (m_fCalculateOK)
		{
			PopulateBallisticsData();
		}
	}

	private void PopulateBallisticsBatchCombo()
	{
		m_fPopulating = true;
		cFirearm.eFireArmType value = BallisticsFirearmTypeCombo.Value;
		cFirearm cFirearm2 = null;
		if (BallisticsFirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)BallisticsFirearmCombo.SelectedItem;
		}
		BallisticsBatchCombo.Items.Clear();
		BallisticsBatchCombo.Items.Add("No Specific Batch");
		cBatch cBatch2 = null;
		foreach (cBatch batch in m_DataFiles.BatchList)
		{
			if (batch.Load.FirearmType == value && (cFirearm2 == null || (batch.Firearm != null && batch.Firearm.CompareTo(cFirearm2) == 0)) && (cFirearm2 == null || cFirearm2.HasCaliber(batch.Load.Caliber)) && batch.BatchTest != null && batch.BatchTest.MuzzleVelocity > 0 && (!batch.Archived || m_DataFiles.Preferences.ShowArchivedBatches))
			{
				BallisticsBatchCombo.Items.Add(batch);
				if (batch.CompareTo(m_DataFiles.Preferences.BallisticsBatch) == 0)
				{
					cBatch2 = batch;
				}
			}
		}
		if (cBatch2 != null)
		{
			BallisticsBatchCombo.SelectedItem = cBatch2;
		}
		else
		{
			BallisticsBatchCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateBallisticsLoadCombo();
	}

	private void PopulateBallisticsBulletCombo()
	{
		m_fPopulating = true;
		cFirearm.eFireArmType value = BallisticsFirearmTypeCombo.Value;
		cFirearm cFirearm2 = null;
		if (BallisticsFirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)BallisticsFirearmCombo.SelectedItem;
		}
		cBatch cBatch2 = null;
		if (BallisticsBatchCombo.SelectedIndex > 0)
		{
			cBatch2 = (cBatch)BallisticsBatchCombo.SelectedItem;
		}
		cLoad cLoad2 = null;
		if (BallisticsLoadCombo.SelectedIndex > 0)
		{
			cLoad2 = (cLoad)BallisticsLoadCombo.SelectedItem;
		}
		cCaliber cCaliber2 = null;
		if (cBatch2 != null)
		{
			cCaliber2 = cBatch2.Load.Caliber;
		}
		else if (cLoad2 != null)
		{
			cCaliber2 = cLoad2.Caliber;
		}
		else if (BallisticsCaliberCombo.SelectedIndex > 0)
		{
			cCaliber2 = (cCaliber)BallisticsCaliberCombo.SelectedItem;
		}
		BallisticsBulletCombo.Items.Clear();
		cBullet cBullet2 = null;
		if (cBatch2 != null && cBatch2.Load != null)
		{
			BallisticsBulletCombo.Items.Add(cBatch2.Load.Bullet);
		}
		else if (cLoad2 != null)
		{
			BallisticsBulletCombo.Items.Add(cLoad2.Bullet);
		}
		else
		{
			BallisticsBulletCombo.Items.Add("No Specific Bullet");
			foreach (cBullet bullet in m_DataFiles.BulletList)
			{
				if ((m_DataFiles.Preferences.HideUncheckedSupplies && !bullet.Checked) || bullet.FirearmType != value || (cCaliber2 != null && !bullet.HasCaliber(cCaliber2)))
				{
					continue;
				}
				bool flag = false;
				if (cFirearm2 == null)
				{
					flag = true;
				}
				else
				{
					foreach (cFirearmCaliber caliber in cFirearm2.CaliberList)
					{
						flag = bullet.HasCaliber(caliber.Caliber);
						if (flag)
						{
							break;
						}
					}
				}
				if (flag)
				{
					BallisticsBulletCombo.Items.Add(bullet);
					if (bullet.CompareTo(m_DataFiles.Preferences.BallisticsBullet) == 0)
					{
						cBullet2 = bullet;
					}
				}
			}
		}
		if (cBullet2 != null)
		{
			BallisticsBulletCombo.SelectedItem = cBullet2;
		}
		else if (BallisticsBulletCombo.Items.Count > 0)
		{
			BallisticsBulletCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		SetBallisticsData();
	}

	private void PopulateBallisticsCaliberCombo()
	{
		m_fPopulating = true;
		cFirearm.eFireArmType value = BallisticsFirearmTypeCombo.Value;
		cFirearm cFirearm2 = null;
		if (BallisticsFirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)BallisticsFirearmCombo.SelectedItem;
		}
		cBatch cBatch2 = null;
		if (BallisticsBatchCombo.SelectedIndex > 0)
		{
			cBatch2 = (cBatch)BallisticsBatchCombo.SelectedItem;
		}
		cLoad cLoad2 = null;
		if (cBatch2 != null)
		{
			cLoad2 = cBatch2.Load;
		}
		else if (BallisticsLoadCombo.SelectedIndex > 0)
		{
			cLoad2 = (cLoad)BallisticsLoadCombo.SelectedItem;
		}
		BallisticsCaliberCombo.Items.Clear();
		cCaliber cCaliber2 = null;
		if (cBatch2 != null && cBatch2.Load != null)
		{
			BallisticsCaliberCombo.Items.Add(cBatch2.Load.Caliber);
			cCaliber2 = cBatch2.Load.Caliber;
		}
		else if (cLoad2 != null)
		{
			BallisticsCaliberCombo.Items.Add(cLoad2.Caliber);
			cCaliber2 = cLoad2.Caliber;
		}
		else if (cFirearm2 != null)
		{
			foreach (cFirearmCaliber caliber in cFirearm2.CaliberList)
			{
				BallisticsCaliberCombo.Items.Add(caliber.Caliber);
				if (caliber.Primary)
				{
					cCaliber2 = caliber.Caliber;
				}
			}
		}
		else
		{
			BallisticsCaliberCombo.Items.Add("No Specific Caliber");
			foreach (cCaliber caliber2 in m_DataFiles.CaliberList)
			{
				if ((m_DataFiles.Preferences.HideUncheckedCalibers && !caliber2.Checked) || caliber2.FirearmType != value)
				{
					continue;
				}
				bool flag = false;
				foreach (cBullet bullet in m_DataFiles.BulletList)
				{
					flag = bullet.HasCaliber(caliber2, m_DataFiles.Preferences.HideUncheckedCalibers);
					if (flag)
					{
						break;
					}
				}
				if (flag)
				{
					BallisticsCaliberCombo.Items.Add(caliber2);
					if (caliber2.CompareTo(m_DataFiles.Preferences.BallisticsCaliber) == 0)
					{
						cCaliber2 = caliber2;
					}
				}
			}
		}
		if (cCaliber2 != null)
		{
			BallisticsCaliberCombo.SelectedItem = cCaliber2;
		}
		else if (BallisticsCaliberCombo.Items.Count > 0)
		{
			BallisticsCaliberCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateBallisticsBulletCombo();
	}

	private void PopulateBallisticsChargeCombo()
	{
		m_fPopulating = true;
		cBatch cBatch2 = null;
		if (BallisticsBatchCombo.SelectedIndex > 0)
		{
			cBatch2 = (cBatch)BallisticsBatchCombo.SelectedItem;
		}
		cLoad cLoad2 = null;
		if (cBatch2 != null)
		{
			cLoad2 = cBatch2.Load;
		}
		else if (BallisticsLoadCombo.SelectedIndex > 0)
		{
			cLoad2 = (cLoad)BallisticsLoadCombo.SelectedItem;
		}
		string text = "{0:F";
		text += $"{m_DataFiles.Preferences.PowderWeightDecimals:G0}";
		text += "}";
		BallisticsChargeCombo.Items.Clear();
		double num = 0.0;
		if (cBatch2 == null && cLoad2 == null)
		{
			BallisticsChargeCombo.Items.Add("N/A");
		}
		else if (BallisticsBatchCombo.SelectedIndex != 0)
		{
			BallisticsChargeCombo.Items.Add(string.Format(text, (BallisticsBatchCombo.SelectedItem as cBatch).PowderWeight));
		}
		else
		{
			foreach (cCharge charge in cLoad2.ChargeList)
			{
				if (charge.TestList.Count > 0)
				{
					BallisticsChargeCombo.Items.Add(string.Format(text, charge.PowderWeight));
					if (charge.PowderWeight == m_DataFiles.Preferences.BallisticsCharge)
					{
						num = charge.PowderWeight;
					}
				}
			}
		}
		if (num != 0.0)
		{
			BallisticsChargeCombo.SelectedItem = string.Format(text, num);
		}
		if (BallisticsChargeCombo.SelectedIndex < 0 && BallisticsChargeCombo.Items.Count > 0)
		{
			BallisticsChargeCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateBallisticsCaliberCombo();
	}

	private void PopulateBallisticsData(bool fCalculateTable = true)
	{
		if (fCalculateTable)
		{
			ClearBallisticsResults();
			foreach (ColumnHeader column in BallisticsListView.Columns)
			{
				int columnWidth = m_DataFiles.Preferences.GetColumnWidth(cPreferences.eApplicationListView.BallisticsListView, column.Text);
				if (columnWidth != 0)
				{
					column.Width = columnWidth;
				}
			}
			ColumnHeader columnHeader2 = BallisticsListView.Columns[0];
			if (columnHeader2 != null)
			{
				columnHeader2.Text = $"Range ({cDataFiles.MetricString(cDataFiles.eDataType.Range)})";
			}
			columnHeader2 = BallisticsListView.Columns[1];
			if (columnHeader2 != null)
			{
				columnHeader2.Text = $"Drop ( {cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)})";
			}
			columnHeader2 = BallisticsListView.Columns[2];
			if (columnHeader2 != null)
			{
				columnHeader2.Text = "Drop " + ((m_BallisticsData.TurretType == cFirearm.eTurretType.MOA) ? "(MOA)" : "(Mils)");
			}
			columnHeader2 = BallisticsListView.Columns[3];
			if (columnHeader2 != null)
			{
				columnHeader2.Text = $"Wind Drift ( {cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)})";
			}
			columnHeader2 = BallisticsListView.Columns[4];
			if (columnHeader2 != null)
			{
				columnHeader2.Text = "Wind Drift " + ((m_BallisticsData.TurretType == cFirearm.eTurretType.MOA) ? "(MOA)" : "(Mils)");
			}
			columnHeader2 = BallisticsListView.Columns[5];
			if (columnHeader2 != null)
			{
				columnHeader2.Text = "Velocity " + $"({cDataFiles.MetricString(cDataFiles.eDataType.Velocity)})";
			}
		}
		else
		{
			SetChartBackgrounds();
		}
		Font font = new Font(Font.FontFamily, Font.SizeInPoints / 1.75f, FontStyle.Bold);
		Pen pen = new Pen(Color.Red, 2f);
		Pen pen2 = new Pen(Color.Red, 1f);
		Brush red = Brushes.Red;
		Pen pen3 = new Pen(Color.Black, 2f);
		Pen pen4 = new Pen(Color.Black, 1f);
		Brush black = Brushes.Black;
		Pen pen5 = new Pen(Color.Black, 1f);
		Bitmap image = (Bitmap)BulletDropChart.Image;
		Bitmap image2 = (Bitmap)WindDriftChart.Image;
		Graphics graphics = Graphics.FromImage(image);
		Graphics graphics2 = Graphics.FromImage(image2);
		bool flag = CompareToReferenceBulletCheckBox.Checked;
		bool flag2 = true;
		if (m_DataFiles.Preferences.BallisticsData.CompareTo(m_BallisticsData) == 0)
		{
			flag = true;
			flag2 = false;
		}
		m_BallisticsData.Active = true;
		m_DataFiles.Preferences.BallisticsData.Active = flag;
		bool flag3 = ShowGroundStrikeMarkerCheckBox.Checked;
		bool flag4 = ShowTransonicMarkersCheckBox.Checked;
		CurrentDataLegendLabel.Visible = flag2;
		CurrentDataDriftLegendLabel.Visible = flag2;
		ReferenceDataLegendLabel.Visible = flag;
		ReferenceDataDriftLegendLabel.Visible = flag;
		Point pt = new Point(m_nChartStartX, m_nChartStartY);
		Point point = new Point(m_nChartStartX, m_nChartStartY);
		Point pt2 = new Point(m_nChartStartX, m_nChartStartY);
		Point point2 = new Point(m_nChartStartX, m_nChartStartY);
		Point pt3 = new Point(m_nChartStartX, m_nDriftChartStartY);
		Point point3 = new Point(m_nChartStartX, m_nDriftChartStartY);
		Point pt4 = new Point(m_nChartStartX, m_nDriftChartStartY);
		Point point4 = new Point(m_nChartStartX, m_nDriftChartStartY);
		int num = 0;
		int num2 = 0;
		int num3 = (int)cDataFiles.StandardToMetric(m_BallisticsData.MinRange, cDataFiles.eDataType.Range);
		string text = " - {0:F";
		text += $"{m_DataFiles.Preferences.GroupDecimals:G0}";
		text += "} ";
		text += cDataFiles.MetricString(cDataFiles.eDataType.GroupSize);
		bool flag5 = false;
		int num4 = 0;
		bool flag6 = false;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		double num9 = -10000.0;
		int num10 = 0;
		double num11 = -10000.0;
		int num12 = -1;
		double num13 = 0.0;
		int num14 = -1;
		double num15 = 0.0;
		decimal value = ElevationTurretUpDown.Value;
		decimal value2 = WindageTurretUpDown.Value;
		double num16 = (m_DataFiles.Preferences.MetricVelocities ? m_BallisticsData.SpeedOfSoundInMS : m_BallisticsData.SpeedOfSoundInFPS);
		BallisticsSoundSpeedLabel.Text = $"{num16:F1} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)}";
		CurrentDataLegendLabel.Text = "Current Data";
		ReferenceDataLegendLabel.Text = "Reference Data";
		CurrentDataDriftLegendLabel.Text = "Current Data";
		ReferenceDataDriftLegendLabel.Text = "Reference Data";
		if (!flag2)
		{
			ReferenceDataLegendLabel.Location = new Point(ReferenceDataLegendLabel.Location.X, 247);
			ReferenceDataDriftLegendLabel.Location = new Point(ReferenceDataLegendLabel.Location.X, 247);
		}
		else
		{
			ReferenceDataLegendLabel.Location = new Point(ReferenceDataLegendLabel.Location.X, 269);
			ReferenceDataDriftLegendLabel.Location = new Point(ReferenceDataLegendLabel.Location.X, 269);
		}
		for (int i = 0; (double)i <= m_BallisticsData.MaxRange; i++)
		{
			double num17 = cDataFiles.MetricToStandard(i, cDataFiles.eDataType.Range);
			num = m_nChartStartX + (int)(num17 * m_dPixelsPerXUnit);
			if (flag && num <= BulletDropChart.Width - 50)
			{
				m_DataFiles.Preferences.BallisticsData.Range = num17;
				double num18 = m_DataFiles.Preferences.BallisticsData.BulletPath;
				double num19 = 0.0;
				if (value != 0m)
				{
					double num20 = ((num17 > 0.0) ? (num17 / 100.0 * 1.047 * m_BallisticsData.ScopeClick) : 0.0);
					if (m_BallisticsData.TurretType == cFirearm.eTurretType.MilDot)
					{
						num20 *= 3.44;
					}
					num19 = (double)value * num20;
					if (!double.IsInfinity(num19))
					{
						num18 += num19;
					}
				}
				if (num14 < 0 && m_DataFiles.Preferences.BallisticsData.RemainingVelocity < num16)
				{
					num14 = i;
					num15 = num18;
				}
				if (i > 0 && !flag6)
				{
					num2 = m_nChartStartY - (int)(num18 * m_dPixelsPerYUnit);
					point2.X = num;
					point2.Y = num2;
					if (num18 > num11)
					{
						num11 = num18;
						num10 = i;
					}
					if (i == (int)cDataFiles.StandardToMetric(m_DataFiles.Preferences.BallisticsData.TargetRange, cDataFiles.eDataType.Range))
					{
						string text2 = ((num18 == 0.0) ? " - Bullseye!" : string.Format(text, Math.Abs(cDataFiles.StandardToMetric(num18, cDataFiles.eDataType.GroupSize))));
						if (num18 != 0.0)
						{
							text2 += ((num18 < 0.0) ? " low" : " high");
						}
						ReferenceDataLegendLabel.Text += text2;
					}
					if ((double)m_DataFiles.Preferences.BallisticsData.MuzzleHeight + num18 <= 0.0)
					{
						flag6 = true;
						num5 = i;
						double num21 = 0.0 - m_DataFiles.Preferences.BallisticsData.WindDrift;
						double num22 = 0.0;
						if (value2 != 0m)
						{
							double num23 = ((num17 > 0.0) ? (num17 / 100.0 * 1.047 * m_BallisticsData.ScopeClick) : 0.0);
							if (m_BallisticsData.TurretType == cFirearm.eTurretType.MilDot)
							{
								num23 *= 3.44;
							}
							num22 = (double)value2 * num23;
							if (!double.IsInfinity(num22))
							{
								num21 += m_dPixelsPerYUnit * num22;
							}
						}
						num6 = m_nDriftChartStartY - (int)(num21 * m_dPixelsPerYUnit);
					}
					graphics.DrawLine(pen, pt2, point2);
					pt2 = point2;
				}
			}
			m_BallisticsData.Range = num17;
			if (flag2 && num <= BulletDropChart.Width - 50)
			{
				double num24 = m_BallisticsData.BulletPath;
				if (value != 0m)
				{
					double num25 = ((num17 > 0.0) ? (num17 / 100.0 * 1.047 * m_BallisticsData.ScopeClick) : 0.0);
					if (m_BallisticsData.TurretType == cFirearm.eTurretType.MilDot)
					{
						num25 *= 3.44;
					}
					double num26 = (double)value * num25;
					if (!double.IsInfinity(num26))
					{
						num24 += num26;
					}
				}
				if (num12 < 0 && m_BallisticsData.RemainingVelocity < num16)
				{
					num12 = i;
					num13 = num24;
				}
				if (num17 > 0.0 && !flag5)
				{
					num2 = m_nChartStartY - (int)(num24 * m_dPixelsPerYUnit);
					point.X = num;
					point.Y = num2;
					if (num24 > num9)
					{
						num9 = num24;
						num8 = i;
					}
					if (i == (int)cDataFiles.StandardToMetric(m_BallisticsData.TargetRange, cDataFiles.eDataType.Range))
					{
						double num27 = cDataFiles.StandardToMetric(num24, cDataFiles.eDataType.GroupSize);
						string text3 = ((num27 == 0.0) ? " - Bullseye!" : string.Format(text, Math.Abs(num27)));
						if (num27 != 0.0)
						{
							text3 += ((num24 < 0.0) ? " low" : " high");
						}
						CurrentDataLegendLabel.Text += text3;
					}
					if ((double)m_BallisticsData.MuzzleHeight + num24 <= 0.0)
					{
						flag5 = true;
						num4 = i;
						double num28 = 0.0 - m_BallisticsData.WindDrift;
						double num29 = 0.0;
						if (value2 != 0m)
						{
							double num30 = ((num17 > 0.0) ? (num17 / 100.0 * 1.047 * m_BallisticsData.ScopeClick) : 0.0);
							if (m_BallisticsData.TurretType == cFirearm.eTurretType.MilDot)
							{
								num30 *= 3.44;
							}
							num29 = (double)value2 * num30;
							if (!double.IsInfinity(num29))
							{
								num28 += m_dPixelsPerYUnit * num29;
							}
						}
						num7 = m_nDriftChartStartY - (int)(num28 * m_dPixelsPerYUnit);
					}
					graphics.DrawLine(pen3, pt, point);
					pt = point;
				}
			}
			if (flag)
			{
				double num31 = 0.0 - m_DataFiles.Preferences.BallisticsData.WindDrift;
				double num32 = 0.0;
				if (value2 != 0m)
				{
					double num33 = ((num17 > 0.0) ? (num17 / 100.0 * 1.047 * m_BallisticsData.ScopeClick) : 0.0);
					if (m_BallisticsData.TurretType == cFirearm.eTurretType.MilDot)
					{
						num33 *= 3.44;
					}
					num32 = (double)value2 * num33;
					if (!double.IsInfinity(num32))
					{
						num31 += num32;
					}
				}
				if (i > 0 && !flag6)
				{
					num2 = m_nDriftChartStartY - (int)(num31 * m_dPixelsPerYUnit);
					point4.X = num;
					point4.Y = num2;
					if (num <= BulletDropChart.Width - 50)
					{
						if (i == (int)cDataFiles.StandardToMetric(m_DataFiles.Preferences.BallisticsData.TargetRange, cDataFiles.eDataType.Range))
						{
							double num34 = cDataFiles.StandardToMetric(num31, cDataFiles.eDataType.GroupSize);
							string text4 = ((num34 == 0.0) ? " - Bullseye!" : string.Format(text, Math.Abs(num34)));
							if (num34 != 0.0)
							{
								text4 += ((num31 < 0.0) ? " right" : " left");
							}
							ReferenceDataDriftLegendLabel.Text += text4;
						}
						graphics2.DrawLine(pen, pt4, point4);
						pt4 = point4;
					}
				}
			}
			if (flag2)
			{
				double num35 = 0.0 - m_BallisticsData.WindDrift;
				if (value2 != 0m)
				{
					double num36 = ((i > 0) ? (num17 / 100.0 * 1.047 * m_BallisticsData.ScopeClick) : 0.0);
					if (m_BallisticsData.TurretType == cFirearm.eTurretType.MilDot)
					{
						num36 *= 3.44;
					}
					double num37 = (double)value2 * num36;
					if (!double.IsInfinity(num37))
					{
						num35 += m_dPixelsPerYUnit * num37;
					}
				}
				if (i > 0 && !flag5)
				{
					num2 = (int)((double)m_nDriftChartStartY - num35 * m_dPixelsPerYUnit);
					point3.X = num;
					point3.Y = num2;
					if (num <= BulletDropChart.Width - 50)
					{
						if (i == (int)cDataFiles.StandardToMetric(m_BallisticsData.TargetRange, cDataFiles.eDataType.Range))
						{
							double num38 = cDataFiles.StandardToMetric(num35, cDataFiles.eDataType.GroupSize);
							string text5 = ((num38 == 0.0) ? " - Bullseye!" : string.Format(text, Math.Abs(num38)));
							if (num38 != 0.0)
							{
								text5 += ((num35 < 0.0) ? " right" : " left");
							}
							CurrentDataDriftLegendLabel.Text += text5;
						}
						graphics2.DrawLine(pen3, pt3, point3);
						pt3 = point3;
					}
				}
			}
			if (i == num3)
			{
				num = m_nChartStartX + (int)(m_dPixelsPerXUnit * cDataFiles.MetricToStandard(i, cDataFiles.eDataType.Range));
				if (ShowDropChartRangeMarkersCheckBox.Checked)
				{
					string s = $"{i:G0}";
					SizeF sizeF = graphics.MeasureString(s, font);
					graphics.DrawString(s, font, Brushes.Black, num - (int)((double)sizeF.Width / 2.0), m_nDropChartHeight - 5 - (int)sizeF.Height);
					graphics.DrawLine(pen5, new Point(num, m_nDropChartHeight - 10 - (int)sizeF.Height), new Point(num, 0));
				}
				if (ShowWindDriftRangeMarkersCheckBox.Checked)
				{
					string s2 = $"{i:G0}";
					SizeF sizeF2 = graphics.MeasureString(s2, font);
					graphics2.DrawString(s2, font, Brushes.Black, num - (int)((double)sizeF2.Width / 2.0), m_nDropChartHeight - 5 - (int)sizeF2.Height);
					graphics2.DrawLine(pen5, new Point(num, m_nDropChartHeight - 10 - (int)sizeF2.Height), new Point(num, 0));
				}
			}
			if (i != num3)
			{
				continue;
			}
			if (fCalculateTable)
			{
				ListViewItem listViewItem = new ListViewItem($"{i:N0}");
				string text6 = "{0:F";
				text6 += $"{m_DataFiles.Preferences.GroupDecimals:G0}";
				text6 += "}";
				listViewItem.SubItems.Add(string.Format(text6, cDataFiles.StandardToMetric(m_BallisticsData.BulletPath, cDataFiles.eDataType.GroupSize)));
				listViewItem.SubItems.Add((i > 0 && !double.IsInfinity(m_BallisticsData.BulletPathMOA)) ? string.Format(text6, m_BallisticsData.BulletPathMOA) : "---");
				listViewItem.SubItems.Add(string.Format(text6, cDataFiles.StandardToMetric(m_BallisticsData.WindDrift, cDataFiles.eDataType.GroupSize)));
				listViewItem.SubItems.Add((i > 0 && !double.IsInfinity(m_BallisticsData.WindDriftMOA)) ? string.Format(text6, m_BallisticsData.WindDriftMOA) : "---");
				listViewItem.SubItems.Add($"{cDataFiles.StandardToMetric(m_BallisticsData.RemainingVelocity, cDataFiles.eDataType.Velocity):F1}");
				listViewItem.SubItems.Add($"{m_BallisticsData.Energy:F1}");
				listViewItem.SubItems.Add($"{m_BallisticsData.TimeOfFlight:F3}");
				listViewItem.SubItems.Add(m_BallisticsData.ScopeClicks);
				if (BallisticsUseSFCheckBox.Checked)
				{
					cBallistics cBallistics2 = new cBallistics(m_BallisticsData);
					cBallistics2.MuzzleVelocity = (int)m_BallisticsData.RemainingVelocity;
					listViewItem.SubItems.Add($"{cBallistics2.StabilityFactor:F2}");
					listViewItem.SubItems.Add($"{cBallistics2.AdjustedBC:F3}");
				}
				else
				{
					listViewItem.SubItems.Add("-");
					listViewItem.SubItems.Add("-");
				}
				BallisticsListView.Items.Add(listViewItem);
			}
			num3 += (int)cDataFiles.StandardToMetric(m_BallisticsData.Increment, cDataFiles.eDataType.Range);
		}
		if (flag6)
		{
			int num39 = m_nChartStartX + (int)(cDataFiles.MetricToStandard(num5, cDataFiles.eDataType.Range) * m_dPixelsPerXUnit);
			Brush brush = new SolidBrush(Color.FromArgb(127, 255, 254));
			graphics.DrawImage(m_GroundStrike, new Point(num39 - m_GroundStrike.Width / 2, m_nGroundY - m_GroundStrike.Height));
			graphics2.DrawImage(m_GroundStrike, new Point(num39 - m_GroundStrike.Width / 2, num6 - m_GroundStrike.Height / 2));
			if ((double)num5 < cDataFiles.StandardToMetric(m_BallisticsData.TargetRange, cDataFiles.eDataType.Range))
			{
				ReferenceDataLegendLabel.Text += $" - {cDataFiles.StandardToMetric(m_BallisticsData.TargetRange, cDataFiles.eDataType.Range) - (double)num5:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)} short!";
			}
			if (flag3)
			{
				string s3 = "Ground Strike";
				SizeF sizeF3 = graphics.MeasureString(s3, font);
				graphics.DrawLine(pen2, num39, m_nGroundY, num39, 10f + sizeF3.Height / 2f);
				int num40 = ((num4 > num5) ? (num39 - 5 - (int)sizeF3.Width) : (num39 + 5));
				graphics.FillRectangle(brush, num40, 10f, sizeF3.Width, sizeF3.Height);
				graphics.DrawString(s3, font, red, num40, 10f);
				s3 = $"{num5:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
				SizeF sizeF4 = graphics.MeasureString(s3, font);
				num40 = ((num4 > num5) ? (num39 - 5 - (int)((double)sizeF3.Width / 2.0) - (int)((double)sizeF4.Width / 2.0)) : (num39 + 5 + (int)((double)sizeF3.Width / 2.0) - (int)((double)sizeF4.Width / 2.0)));
				graphics.FillRectangle(brush, num40, 10f + sizeF4.Height, sizeF4.Width, sizeF4.Height);
				graphics.DrawString(s3, font, red, num40, 10f + sizeF4.Height);
			}
			brush.Dispose();
		}
		if (flag5)
		{
			int num41 = m_nChartStartX + (int)(cDataFiles.MetricToStandard(num4, cDataFiles.eDataType.Range) * m_dPixelsPerXUnit);
			Brush brush2 = new SolidBrush(Color.FromArgb(127, 255, 254));
			graphics.DrawImage(m_GroundStrike, new Point(num41 - m_GroundStrike.Width / 2, m_nGroundY - m_GroundStrike.Height));
			graphics2.DrawImage(m_GroundStrike, new Point(num41 - m_GroundStrike.Width / 2, num7 - m_GroundStrike.Height / 2));
			if ((double)num4 < cDataFiles.StandardToMetric(m_BallisticsData.TargetRange, cDataFiles.eDataType.Range))
			{
				CurrentDataLegendLabel.Text += $" - {cDataFiles.StandardToMetric(m_BallisticsData.TargetRange, cDataFiles.eDataType.Range) - (double)num4:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)} short!";
			}
			if (flag3)
			{
				string s4 = "Ground Strike";
				SizeF sizeF5 = graphics.MeasureString(s4, font);
				graphics.DrawLine(pen4, num41, m_nGroundY, num41, 10f + sizeF5.Height / 2f);
				int num42 = ((num4 < num5) ? (num41 - 5 - (int)sizeF5.Width) : (num41 + 5));
				graphics.FillRectangle(brush2, num42, 10f, sizeF5.Width, sizeF5.Height);
				graphics.DrawString(s4, font, black, num42, 10f);
				s4 = $"{num4:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
				SizeF sizeF6 = graphics.MeasureString(s4, font);
				num42 = ((num4 < num5) ? (num41 - 5 - (int)((double)sizeF5.Width / 2.0) - (int)((double)sizeF6.Width / 2.0)) : (num41 + 5 + (int)((double)sizeF5.Width / 2.0) - (int)((double)sizeF6.Width / 2.0)));
				graphics.FillRectangle(brush2, num42, 10f + sizeF6.Height, sizeF6.Width, sizeF6.Height);
				graphics.DrawString(s4, font, black, num42, 10f + sizeF6.Height);
			}
			brush2.Dispose();
		}
		if (ShowApexMarkerCheckBox.Checked)
		{
			Brush brush3 = new SolidBrush(Color.FromArgb(85, 254, 1));
			if (flag)
			{
				int num43 = m_nChartStartX + (int)(cDataFiles.MetricToStandard(num10, cDataFiles.eDataType.Range) * m_dPixelsPerXUnit);
				string s5 = "Apogee";
				string s6 = $"{cDataFiles.StandardToMetric(num11, cDataFiles.eDataType.GroupSize):F2} {cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)} ({num10:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)})";
				SizeF sizeF7 = graphics.MeasureString(s5, font);
				SizeF sizeF8 = graphics.MeasureString(s6, font);
				int num44 = num43 + 3;
				int y = 130 + (int)((double)sizeF7.Height / 2.0);
				graphics.DrawLine(pen2, num43, y, num43, m_nChartStartY - (int)num11);
				if (num10 <= num8)
				{
					num44 = num43 - 3 - (int)sizeF7.Width;
				}
				y = 130;
				graphics.FillRectangle(brush3, num44, y, sizeF7.Width, sizeF7.Height);
				graphics.DrawString(s5, font, red, num44, y);
				num44 = num43 + 3;
				y += (int)sizeF8.Height;
				if (num10 <= num8)
				{
					num44 = num43 - 3 - (int)sizeF8.Width;
				}
				graphics.FillRectangle(brush3, num44, y, sizeF8.Width, sizeF8.Height);
				graphics.DrawString(s6, font, red, num44, y);
			}
			if (flag2)
			{
				int num45 = m_nChartStartX + (int)(cDataFiles.MetricToStandard(num8, cDataFiles.eDataType.Range) * m_dPixelsPerXUnit);
				string s7 = "Apogee";
				string s8 = $"{num9:F2} {cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)} ({num8:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)})";
				SizeF sizeF9 = graphics.MeasureString(s7, font);
				SizeF sizeF10 = graphics.MeasureString(s8, font);
				int num46 = num45 + 3;
				int y2 = 130 + (int)((double)sizeF9.Height / 2.0);
				graphics.DrawLine(pen4, num45, y2, num45, m_nChartStartY - (int)num9);
				if (num8 < num10)
				{
					num46 = num45 - 3 - (int)sizeF9.Width;
				}
				y2 = 130;
				graphics.FillRectangle(brush3, num46, y2, sizeF9.Width, sizeF9.Height);
				graphics.DrawString(s7, font, black, num46, y2);
				num46 = num45 + 3;
				y2 += (int)sizeF10.Height;
				if (num8 < num10)
				{
					num46 = num45 - 3 - (int)sizeF10.Width;
				}
				graphics.FillRectangle(brush3, num46, y2, sizeF10.Width, sizeF10.Height);
				graphics.DrawString(s8, font, black, num46, y2);
			}
			brush3.Dispose();
		}
		if ((flag4 & flag) && num14 >= 0 && num14 < num5)
		{
			int num47 = m_nChartStartX + (int)(cDataFiles.MetricToStandard(num14, cDataFiles.eDataType.Range) * m_dPixelsPerXUnit);
			int num48 = m_nChartStartY - (int)(num15 * m_dPixelsPerYUnit);
			Brush brush4 = new SolidBrush(Color.FromArgb(127, 255, 254));
			string s9 = ((num14 == 0) ? "SubSonic" : "Transonic");
			SizeF sizeF11 = graphics.MeasureString(s9, font);
			int num49 = ((num14 <= num12) ? (num47 - 5 - (int)sizeF11.Width) : (num47 + 5));
			graphics.FillRectangle(brush4, num49, 10f + sizeF11.Height * 2f, sizeF11.Width, sizeF11.Height);
			graphics.DrawString(s9, font, red, num49, 10f + sizeF11.Height * 2f);
			if (num14 > 0)
			{
				s9 = $"{num14:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
				SizeF sizeF12 = graphics.MeasureString(s9, font);
				num49 = ((num14 <= num12) ? (num47 - 5 - (int)((double)sizeF11.Width / 2.0) - (int)((double)sizeF12.Width / 2.0)) : (num47 + 5 + (int)((double)sizeF11.Width / 2.0) - (int)((double)sizeF12.Width / 2.0)));
				graphics.FillRectangle(brush4, num49, 10f + sizeF11.Height * 3f, sizeF12.Width, sizeF12.Height);
				graphics.DrawString(s9, font, red, num49, 10f + sizeF11.Height * 3f);
				graphics.DrawLine(pen2, num47, num48, num47, 10f + sizeF11.Height * 2f + sizeF11.Height / 2f);
			}
			brush4.Dispose();
		}
		if ((flag4 & flag2) && num12 >= 0 && num12 < num4)
		{
			int num50 = m_nChartStartX + (int)(cDataFiles.MetricToStandard(num12, cDataFiles.eDataType.Range) * m_dPixelsPerXUnit);
			int num51 = m_nChartStartY - (int)(num13 * m_dPixelsPerYUnit);
			Brush brush5 = new SolidBrush(Color.FromArgb(127, 255, 254));
			string s10 = ((num12 == 0) ? "SubSonic" : "Transonic");
			SizeF sizeF13 = graphics.MeasureString(s10, font);
			int num52 = ((num12 < num14) ? (num50 - 5 - (int)sizeF13.Width) : (num50 + 5));
			graphics.FillRectangle(brush5, num52, 10f + sizeF13.Height * 2f, sizeF13.Width, sizeF13.Height);
			graphics.DrawString(s10, font, black, num52, 10f + sizeF13.Height * 2f);
			if (num12 > 0)
			{
				s10 = $"{num12:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
				SizeF sizeF14 = graphics.MeasureString(s10, font);
				num52 = ((num12 < num14) ? (num50 - 5 - (int)((double)sizeF13.Width / 2.0) - (int)((double)sizeF14.Width / 2.0)) : (num50 + 5 + (int)((double)sizeF13.Width / 2.0) - (int)((double)sizeF14.Width / 2.0)));
				graphics.FillRectangle(brush5, num52, 10f + sizeF13.Height * 3f, sizeF14.Width, sizeF14.Height);
				graphics.DrawString(s10, font, black, num52, 10f + sizeF13.Height * 3f);
				graphics.DrawLine(pen4, num50, num51, num50, 10f + sizeF13.Height * 2f + sizeF13.Height / 2f);
			}
			brush5.Dispose();
		}
		string text7 = $"Apogee: {num11:F2} {cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)} at {num10:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
		Label referenceDataLegendLabel = ReferenceDataLegendLabel;
		referenceDataLegendLabel.Text = referenceDataLegendLabel.Text + " - " + text7;
		text7 = $"Apogee: {num9:F2} {cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)} at {num8:G0} {cDataFiles.MetricString(cDataFiles.eDataType.Range)}";
		Label currentDataLegendLabel = CurrentDataLegendLabel;
		currentDataLegendLabel.Text = currentDataLegendLabel.Text + " - " + text7;
		m_BallisticsData.Active = false;
		m_DataFiles.Preferences.BallisticsData.Active = false;
		BulletDropChart.Image = image;
		UpdateBallisticsTabButtons();
	}

	private void PopulateBallisticsFirearmCombo()
	{
		m_fPopulating = true;
		BallisticsFirearmCombo.Items.Clear();
		cFirearm.eFireArmType selectedIndex = (cFirearm.eFireArmType)BallisticsFirearmTypeCombo.SelectedIndex;
		BallisticsFirearmCombo.Items.Add("Any Firearm");
		cFirearm cFirearm2 = null;
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			if (firearm.FirearmType == selectedIndex)
			{
				BallisticsFirearmCombo.Items.Add(firearm);
				if (firearm.CompareTo(m_DataFiles.Preferences.BallisticsFirearm) == 0)
				{
					cFirearm2 = firearm;
				}
			}
		}
		if (cFirearm2 != null)
		{
			BallisticsFirearmCombo.SelectedItem = cFirearm2;
		}
		else if (BallisticsFirearmCombo.Items.Count > 0)
		{
			BallisticsFirearmCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateBallisticsBatchCombo();
	}

	private void PopulateBallisticsInputData()
	{
		m_fPopulating = true;
		cBallistics cBallistics2 = (ShowReferenceDataCheckBox.Checked ? m_DataFiles.Preferences.BallisticsData : m_BallisticsData);
		BallisticsBCTextBox.Value = cBallistics2.BallisticCoefficient;
		BallisticsBulletDiameterTextBox.Value = cDataFiles.StandardToMetric(cBallistics2.BulletDiameter, cDataFiles.eDataType.Dimension);
		BallisticsBulletWeightTextBox.Value = cDataFiles.StandardToMetric(cBallistics2.BulletWeight, cDataFiles.eDataType.BulletWeight);
		BallisticsBulletLengthTextBox.Value = cDataFiles.StandardToMetric(cBallistics2.BulletLength, cDataFiles.eDataType.Dimension);
		BallisticsMuzzleVelocityTextBox.Value = (int)cDataFiles.StandardToMetric(cBallistics2.MuzzleVelocity, cDataFiles.eDataType.Velocity);
		BallisticsMuzzleHeightLabel.Text = $"{cDataFiles.StandardToMetric(cBallistics2.MuzzleHeight, cDataFiles.eDataType.GroupSize):G0} {cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)}";
		BallisticsZeroRangeTextBox.Value = (int)cDataFiles.StandardToMetric(cBallistics2.ZeroRange, cDataFiles.eDataType.Range);
		BallisticsSightHeightTextBox.Value = cDataFiles.StandardToMetric(cBallistics2.SightHeight, cDataFiles.eDataType.Firearm);
		BallisticsScopeClickTextBox.Value = cBallistics2.ScopeClick;
		BallisticsTurretTypeComboBox.SelectedIndex = (int)cBallistics2.TurretType;
		BallisticsTwistTextBox.Value = cDataFiles.StandardToMetric(cBallistics2.Twist, cDataFiles.eDataType.Firearm);
		BallisticsMaxRangeTextBox.Value = (int)cDataFiles.StandardToMetric(cBallistics2.MaxRange, cDataFiles.eDataType.Range);
		BallisticsMinRangeTextBox.Value = (int)cDataFiles.StandardToMetric(cBallistics2.MinRange, cDataFiles.eDataType.Range);
		BallisticsIncrementTextBox.Value = (int)cDataFiles.StandardToMetric(cBallistics2.Increment, cDataFiles.eDataType.Range);
		BallisticsTargetRangeTextBox.Value = (int)cDataFiles.StandardToMetric(cBallistics2.TargetRange, cDataFiles.eDataType.Range);
		PopulateBallisticsAtmosphericData();
		BallisticsUseDensityAltitudeCheckBox.Checked = cBallistics2.UseDensityAltitude;
		BallisticsUseStationPressureCheckBox.Checked = m_DataFiles.Preferences.BallisticsData.UseStationPressure;
		BallisticsUseSFCheckBox.Checked = m_DataFiles.Preferences.BallisticsUseSF;
		m_fPopulating = false;
		UpdateBallisticsTabButtons();
		if (m_fCalculateOK)
		{
			PopulateBallisticsData();
		}
	}

	private void PopulateBallisticsLoadCombo()
	{
		m_fPopulating = true;
		cFirearm.eFireArmType value = BallisticsFirearmTypeCombo.Value;
		cFirearm cFirearm2 = null;
		if (BallisticsFirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)BallisticsFirearmCombo.SelectedItem;
		}
		cBatch cBatch2 = null;
		if (BallisticsBatchCombo.SelectedIndex > 0)
		{
			cBatch2 = (cBatch)BallisticsBatchCombo.SelectedItem;
		}
		BallisticsLoadCombo.Items.Clear();
		cLoad cLoad2 = null;
		if (cBatch2 != null && cBatch2.Load != null)
		{
			BallisticsLoadCombo.Items.Add(cBatch2.Load);
		}
		else
		{
			BallisticsLoadCombo.Items.Add("No Specific Load");
			foreach (cLoad load in m_DataFiles.LoadList)
			{
				if (load.FirearmType == value && (cFirearm2 == null || cFirearm2.HasCaliber(load.Caliber)))
				{
					BallisticsLoadCombo.Items.Add(load);
					if (load.CompareTo(m_DataFiles.Preferences.BallisticsLoad) == 0)
					{
						cLoad2 = load;
					}
				}
			}
		}
		if (cLoad2 != null)
		{
			BallisticsLoadCombo.SelectedItem = cLoad2;
		}
		else if (BallisticsLoadCombo.Items.Count > 0)
		{
			BallisticsLoadCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateBallisticsChargeCombo();
	}

	private void PopulateBallisticsTab()
	{
		m_fPopulating = true;
		SetInputParameters();
		BallisticsFirearmTypeCombo.Value = m_DataFiles.Preferences.BallisticsFirearmType;
		m_fPopulating = false;
		PopulateBallisticsFirearmCombo();
	}

	private void PopulateBallisticsTurretTypeCombo()
	{
		BallisticsTurretTypeComboBox.Items.Clear();
		BallisticsTurretTypeComboBox.Items.Add("MOA");
		BallisticsTurretTypeComboBox.Items.Add("Mils");
	}

	private void SetBallisticsAltitude()
	{
		m_BallisticsData.Altitude = (int)cDataFiles.MetricToStandard(BallisticsAltitudeTextBox.Value, cDataFiles.eDataType.Altitude);
		m_DataFiles.Preferences.BallisticsData.Altitude = (int)cDataFiles.MetricToStandard(BallisticsAltitudeTextBox.Value, cDataFiles.eDataType.Altitude);
	}

	private void SetBallisticsData()
	{
		m_fPopulating = true;
		cFirearm cFirearm2 = null;
		if (BallisticsFirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)BallisticsFirearmCombo.SelectedItem;
		}
		cBatch cBatch2 = null;
		if (BallisticsBatchCombo.SelectedIndex > 0)
		{
			cBatch2 = (cBatch)BallisticsBatchCombo.SelectedItem;
		}
		cLoad cLoad2 = null;
		if (cBatch2 != null)
		{
			cLoad2 = cBatch2.Load;
			if (cBatch2.BatchTest != null && cBatch2.BatchTest.MuzzleVelocity > 0)
			{
				BallisticsBatchTestVelocityRadioButton.Enabled = true;
			}
			else
			{
				BallisticsBatchTestVelocityRadioButton.Enabled = false;
			}
		}
		else if (BallisticsLoadCombo.SelectedIndex > 0)
		{
			cLoad2 = (cLoad)BallisticsLoadCombo.SelectedItem;
		}
		double result = 0.0;
		if (cLoad2 != null)
		{
			double.TryParse(BallisticsChargeCombo.Text, out result);
		}
		else
		{
			BallisticsBatchTestVelocityRadioButton.Enabled = false;
			BallisticsBatchTestVelocityRadioButton.Checked = false;
			BallisticsLoadDataVelocityRadioButton.Enabled = false;
			BallisticsLoadDataVelocityRadioButton.Checked = false;
		}
		cCaliber cCaliber2 = null;
		cBullet cBullet2 = null;
		if (cLoad2 != null)
		{
			cCaliber2 = cLoad2.Caliber;
			cBullet2 = cLoad2.Bullet;
		}
		else if (cFirearm2 != null || BallisticsCaliberCombo.SelectedIndex > 0)
		{
			cCaliber2 = (cCaliber)BallisticsCaliberCombo.SelectedItem;
		}
		if (cBullet2 == null && BallisticsBulletCombo.SelectedIndex > 0)
		{
			cBullet2 = (cBullet)BallisticsBulletCombo.SelectedItem;
		}
		m_DataFiles.Preferences.BallisticsFirearmType = BallisticsFirearmTypeCombo.Value;
		m_DataFiles.Preferences.BallisticsFirearm = cFirearm2;
		m_DataFiles.Preferences.BallisticsBatch = cBatch2;
		m_DataFiles.Preferences.BallisticsLoad = cLoad2;
		m_DataFiles.Preferences.BallisticsCharge = result;
		m_DataFiles.Preferences.BallisticsCaliber = cCaliber2;
		m_DataFiles.Preferences.BallisticsBullet = cBullet2;
		if (cBullet2 != null)
		{
			m_BallisticsData.BallisticCoefficient = cBullet2.BallisticCoefficient;
			m_BallisticsData.BulletDiameter = cBullet2.Diameter;
			m_BallisticsData.BulletWeight = cBullet2.Weight;
			m_BallisticsData.BulletLength = cBullet2.Length;
		}
		if (cCaliber2 != null)
		{
			if (m_BallisticsData.BulletDiameter < cCaliber2.MinBulletDiameter)
			{
				m_BallisticsData.BulletDiameter = cCaliber2.MinBulletDiameter;
			}
			if (m_BallisticsData.BulletDiameter > cCaliber2.MaxBulletDiameter)
			{
				m_BallisticsData.BulletDiameter = cCaliber2.MaxBulletDiameter;
			}
			if (m_BallisticsData.BulletWeight < cCaliber2.MinBulletWeight)
			{
				m_BallisticsData.BulletWeight = cCaliber2.MinBulletWeight;
			}
			if (m_BallisticsData.BulletWeight > cCaliber2.MaxBulletWeight)
			{
				m_BallisticsData.BulletWeight = cCaliber2.MaxBulletWeight;
			}
		}
		int num = 10000;
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		if (cLoad2 != null && result != 0.0)
		{
			foreach (cCharge charge in cLoad2.ChargeList)
			{
				if (result != charge.PowderWeight)
				{
					continue;
				}
				foreach (cChargeTest test in charge.TestList)
				{
					if (test.MuzzleVelocity == 0)
					{
						continue;
					}
					if (test.BatchID == 0)
					{
						flag = true;
					}
					else
					{
						flag2 = true;
					}
					if ((!BallisticsBatchTestVelocityRadioButton.Checked && !BallisticsLoadDataVelocityRadioButton.Checked) || (BallisticsBatchTestVelocityRadioButton.Checked && test.BatchID != 0) || (BallisticsLoadDataVelocityRadioButton.Checked && test.BatchID == 0))
					{
						if (test.MuzzleVelocity < num)
						{
							num = test.MuzzleVelocity;
						}
						if (test.MuzzleVelocity > num2)
						{
							num2 = test.MuzzleVelocity;
						}
					}
				}
			}
			if (m_BallisticsData.MuzzleVelocity < num)
			{
				m_BallisticsData.MuzzleVelocity = num;
			}
			if (m_BallisticsData.MuzzleVelocity > num2)
			{
				m_BallisticsData.MuzzleVelocity = num2;
			}
			BallisticsBatchTestVelocityRadioButton.Enabled = flag2;
			if (!flag2)
			{
				BallisticsBatchTestVelocityRadioButton.Checked = false;
			}
			BallisticsLoadDataVelocityRadioButton.Enabled = flag;
			if (!flag)
			{
				BallisticsLoadDataVelocityRadioButton.Checked = false;
			}
		}
		if (cFirearm2 != null)
		{
			m_BallisticsData.ZeroRange = cFirearm2.ZeroRange;
			m_BallisticsData.SightHeight = cFirearm2.SightHeight;
			m_BallisticsData.TurretType = cFirearm2.TurretType;
			m_BallisticsData.ScopeClick = cFirearm2.ScopeClick;
			m_BallisticsData.Twist = cFirearm2.Twist;
			m_DataFiles.Preferences.BallisticsData.ZeroRange = cFirearm2.ZeroRange;
			m_DataFiles.Preferences.BallisticsData.SightHeight = cFirearm2.SightHeight;
			m_DataFiles.Preferences.BallisticsData.TurretType = cFirearm2.TurretType;
			m_DataFiles.Preferences.BallisticsData.ScopeClick = cFirearm2.ScopeClick;
			m_DataFiles.Preferences.BallisticsData.Twist = cFirearm2.Twist;
		}
		ReferenceDataLegendLabel.Visible = CompareToReferenceBulletCheckBox.Checked;
		ReferenceDataDriftLegendLabel.Visible = CompareToReferenceBulletCheckBox.Checked;
		ShowApexMarkerCheckBox.Checked = m_DataFiles.Preferences.ShowApexMarker;
		ShowDropChartRangeMarkersCheckBox.Checked = m_DataFiles.Preferences.ShowDropChartRangeMarkers;
		ShowGroundStrikeMarkerCheckBox.Checked = m_DataFiles.Preferences.ShowGroundStrikeMarkers;
		ShowWindDriftRangeMarkersCheckBox.Checked = m_DataFiles.Preferences.ShowWindDriftRangeMarkers;
		TurretTypeLabel.Text = m_BallisticsData.TurretTypeString;
		DriftTurretTypeLabel.Text = m_BallisticsData.TurretTypeString;
		m_fPopulating = false;
		SetBallisticsMinMax();
		PopulateBallisticsInputData();
	}

	private void SetBallisticsHumidity()
	{
		m_BallisticsData.Humidity = (double)BallisticsHumidityTextBox.Value / 100.0;
		m_DataFiles.Preferences.BallisticsData.Humidity = (double)BallisticsHumidityTextBox.Value / 100.0;
	}

	private void SetBallisticsMinMax()
	{
		cFirearm cFirearm2 = null;
		if (BallisticsFirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)BallisticsFirearmCombo.SelectedItem;
		}
		cBatch cBatch2 = null;
		if (BallisticsBatchCombo.SelectedIndex > 0)
		{
			cBatch2 = (cBatch)BallisticsBatchCombo.SelectedItem;
		}
		cLoad cLoad2 = null;
		if (cBatch2 != null)
		{
			cLoad2 = cBatch2.Load;
		}
		else if (BallisticsLoadCombo.SelectedIndex > 0)
		{
			cLoad2 = (cLoad)BallisticsLoadCombo.SelectedItem;
		}
		double result = 0.0;
		if (cLoad2 != null)
		{
			double.TryParse(BallisticsChargeCombo.Text, out result);
		}
		cCaliber cCaliber2 = null;
		cBullet cBullet2 = null;
		if (cLoad2 != null)
		{
			cCaliber2 = cLoad2.Caliber;
			cBullet2 = cLoad2.Bullet;
		}
		else if (cFirearm2 != null || BallisticsCaliberCombo.SelectedIndex > 0)
		{
			cCaliber2 = (cCaliber)BallisticsCaliberCombo.SelectedItem;
		}
		if (cBullet2 == null && BallisticsBulletCombo.SelectedIndex > 0)
		{
			cBullet2 = (cBullet)BallisticsBulletCombo.SelectedItem;
		}
		double num = 0.001;
		double num2 = 1.2;
		double num3 = 1000.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 1000.0;
		if (cBullet2 != null)
		{
			BallisticsBCTextBox.Enabled = cBullet2.BallisticCoefficient == 0.0;
			BallisticsBulletDiameterTextBox.Enabled = cBullet2.Diameter == 0.0;
			BallisticsBulletWeightTextBox.Enabled = cBullet2.Weight == 0.0;
			BallisticsBulletLengthTextBox.Enabled = cBullet2.Length == 0.0;
			num3 = 0.17;
			num4 = 0.65;
			num5 = cBullet.MinBulletWeight;
			num6 = cBullet.MaxBulletWeight;
		}
		else
		{
			BallisticsBCTextBox.Enabled = true;
			BallisticsBulletDiameterTextBox.Enabled = true;
			BallisticsBulletWeightTextBox.Enabled = true;
			BallisticsBulletLengthTextBox.Enabled = true;
			if (cCaliber2 != null)
			{
				if (cCaliber2.MinBulletDiameter < num3)
				{
					num3 = cCaliber2.MinBulletDiameter;
				}
				if (cCaliber2.MaxBulletDiameter > num4)
				{
					num4 = cCaliber2.MaxBulletDiameter;
				}
				if (cCaliber2.MinBulletWeight < num5)
				{
					num5 = cCaliber2.MinBulletWeight;
				}
				if (cCaliber2.MaxBulletWeight < num6)
				{
					num6 = cCaliber2.MaxBulletWeight;
				}
			}
			else
			{
				num = 2.0;
				num2 = 0.0;
				foreach (cBullet bullet in m_DataFiles.BulletList)
				{
					if (bullet.BallisticCoefficient != 0.0 && bullet.BallisticCoefficient < num)
					{
						num = bullet.BallisticCoefficient;
					}
					if (bullet.BallisticCoefficient != 0.0 && bullet.BallisticCoefficient > num2)
					{
						num2 = bullet.BallisticCoefficient;
					}
					if (bullet.Weight < num5)
					{
						num5 = bullet.Weight;
					}
					if (bullet.Weight > num6)
					{
						num6 = bullet.Weight;
					}
					if (bullet.Diameter < num3)
					{
						num3 = bullet.Diameter;
					}
					if (bullet.Diameter > num4)
					{
						num4 = bullet.Diameter;
					}
				}
			}
		}
		BallisticsBCTextBox.MinValue = num;
		BallisticsBCTextBox.MaxValue = num2;
		BallisticsBulletDiameterTextBox.MinValue = cDataFiles.StandardToMetric(num3, cDataFiles.eDataType.Dimension);
		BallisticsBulletDiameterTextBox.MaxValue = cDataFiles.StandardToMetric(num4, cDataFiles.eDataType.Dimension);
		BallisticsBulletWeightTextBox.MinValue = cDataFiles.StandardToMetric(num5, cDataFiles.eDataType.BulletWeight);
		BallisticsBulletWeightTextBox.MaxValue = cDataFiles.StandardToMetric(num6, cDataFiles.eDataType.BulletWeight);
		BallisticsBulletLengthTextBox.MinValue = 0.0;
		BallisticsBulletLengthTextBox.MaxValue = (m_DataFiles.Preferences.MetricDimensions ? cConversions.InchesToMillimeters(3.0) : 3.0);
		int num7 = 500;
		int num8 = 5000;
		bool flag = true;
		if (cLoad2 != null && result != 0.0)
		{
			num7 = 5000;
			num8 = 0;
			foreach (cCharge charge in cLoad2.ChargeList)
			{
				foreach (cChargeTest test in charge.TestList)
				{
					if (test.MuzzleVelocity != 0 && (!BallisticsBatchTestVelocityRadioButton.Checked || test.BatchID != 0) && (!BallisticsLoadDataVelocityRadioButton.Checked || test.BatchID == 0))
					{
						if (test.MuzzleVelocity < num7)
						{
							num7 = test.MuzzleVelocity;
						}
						if (test.MuzzleVelocity > num8)
						{
							num8 = test.MuzzleVelocity;
						}
						flag = false;
					}
				}
			}
			if (num7 > num8)
			{
				num7 = 500;
				num8 = 5000;
			}
		}
		BallisticsMuzzleVelocityTextBox.Enabled = flag || (!BallisticsBatchTestVelocityRadioButton.Checked && !BallisticsLoadDataVelocityRadioButton.Checked);
		BallisticsMuzzleVelocityTextBox.MinValue = (int)Math.Round(cDataFiles.StandardToMetric(num7, cDataFiles.eDataType.Velocity), 0);
		BallisticsMuzzleVelocityTextBox.MaxValue = (int)Math.Round(cDataFiles.StandardToMetric(num8, cDataFiles.eDataType.Velocity), 0);
		int num9 = 25;
		int num10 = 100;
		int num11 = 100;
		int num12 = 2000;
		if (cFirearm2 != null)
		{
			BallisticsZeroRangeTextBox.Enabled = false;
			BallisticsSightHeightTextBox.Enabled = false;
			BallisticsTurretTypeComboBox.Enabled = false;
			BallisticsScopeClickTextBox.Enabled = false;
			BallisticsTwistTextBox.Enabled = false;
		}
		else
		{
			BallisticsZeroRangeTextBox.MinValue = ((BallisticsFirearmTypeCombo.Value == cFirearm.eFireArmType.Handgun) ? num9 : num11);
			BallisticsZeroRangeTextBox.MaxValue = ((BallisticsFirearmTypeCombo.Value == cFirearm.eFireArmType.Handgun) ? num10 : num12);
			BallisticsZeroRangeTextBox.Enabled = true;
			BallisticsSightHeightTextBox.MinValue = 0.0;
			BallisticsSightHeightTextBox.MaxValue = (m_DataFiles.Preferences.MetricFirearms ? cConversions.InchesToCentimeters(5.0) : 5.0);
			BallisticsSightHeightTextBox.Enabled = true;
			BallisticsTurretTypeComboBox.Enabled = true;
			BallisticsScopeClickTextBox.MinValue = 0.0;
			BallisticsScopeClickTextBox.MaxValue = 1.0;
			BallisticsScopeClickTextBox.Enabled = true;
			BallisticsTwistTextBox.MinValue = (m_DataFiles.Preferences.MetricFirearms ? cConversions.InchesToCentimeters(5.0) : 5.0);
			BallisticsTwistTextBox.MaxValue = (m_DataFiles.Preferences.MetricFirearms ? cConversions.InchesToCentimeters(78.0) : 78.0);
			BallisticsTwistTextBox.Enabled = true;
		}
		ElevationTurretUpDown.Minimum = -300m;
		ElevationTurretUpDown.Maximum = 300m;
		WindageTurretUpDown.Minimum = -300m;
		WindageTurretUpDown.Maximum = 300m;
		BallisticsTemperatureTextBox.MinValue = (m_DataFiles.Preferences.MetricTemperatures ? cConversions.FahrenheitToCelsius(0) : 0);
		BallisticsTemperatureTextBox.MaxValue = (m_DataFiles.Preferences.MetricTemperatures ? cConversions.FahrenheitToCelsius(120) : 120);
		BallisticsAltitudeTextBox.MinValue = 0;
		BallisticsAltitudeTextBox.MaxValue = (m_DataFiles.Preferences.MetricAltitudes ? ((int)cConversions.FeetToMeters(15000.0)) : 15000);
		BallisticsHumidityTextBox.MinValue = 0;
		BallisticsHumidityTextBox.MaxValue = 100;
		BallisticsWindSpeedTextBox.MinValue = 0;
		BallisticsWindSpeedTextBox.MaxValue = (m_DataFiles.Preferences.MetricVelocities ? ((int)cConversions.MPHToKPH(30.0)) : 30);
		BallisticsWindDirectionTextBox.MinValue = 0;
		BallisticsWindDirectionTextBox.MaxValue = 359;
		BallisticsPressureTextBox.MinValue = (m_DataFiles.Preferences.MetricPressures ? cConversions.InHgToMillibars(25.0) : 25.0);
		BallisticsPressureTextBox.MaxValue = (m_DataFiles.Preferences.MetricPressures ? cConversions.InHgToMillibars(33.0) : 33.0);
		BallisticsMinRangeTextBox.MinValue = 0;
		BallisticsMinRangeTextBox.MaxValue = ((BallisticsFirearmTypeCombo.Value == cFirearm.eFireArmType.Handgun) ? num9 : num11);
		BallisticsMaxRangeTextBox.MinValue = (int)((m_BallisticsData.MinRange == 0.0) ? ((double)((BallisticsFirearmTypeCombo.Value == cFirearm.eFireArmType.Handgun) ? 25 : 100)) : ((BallisticsFirearmTypeCombo.Value == cFirearm.eFireArmType.Handgun) ? (m_BallisticsData.MinRange + (double)num9) : (m_BallisticsData.MinRange + (double)num11)));
		BallisticsMaxRangeTextBox.MaxValue = ((BallisticsFirearmTypeCombo.Value == cFirearm.eFireArmType.Handgun) ? num10 : num12);
		BallisticsIncrementTextBox.MinValue = (BallisticsMaxRangeTextBox.Value - BallisticsMinRangeTextBox.Value) / 20;
		BallisticsIncrementTextBox.MaxValue = (BallisticsMaxRangeTextBox.Value - BallisticsMinRangeTextBox.Value) / 5;
		BallisticsTargetRangeTextBox.MinValue = (int)((m_BallisticsData.MinRange < m_BallisticsData.Increment) ? m_BallisticsData.Increment : m_BallisticsData.MinRange);
		BallisticsTargetRangeTextBox.MaxValue = (int)m_BallisticsData.MaxRange;
	}

	private void SetBallisticsPressure()
	{
		m_BallisticsData.Pressure = cDataFiles.MetricToStandard(BallisticsPressureTextBox.Value, cDataFiles.eDataType.Pressure);
		m_DataFiles.Preferences.BallisticsData.Pressure = cDataFiles.MetricToStandard(BallisticsPressureTextBox.Value, cDataFiles.eDataType.Pressure);
	}

	private void SetBallisticsTemperature()
	{
		m_BallisticsData.Temperature = (int)cDataFiles.MetricToStandard(BallisticsTemperatureTextBox.Value, cDataFiles.eDataType.Temperature);
		m_DataFiles.Preferences.BallisticsData.Temperature = (int)cDataFiles.MetricToStandard(BallisticsTemperatureTextBox.Value, cDataFiles.eDataType.Temperature);
	}

	private void SetBallisticsWindDirection()
	{
		m_BallisticsData.WindDirection = BallisticsWindDirectionTextBox.Value;
		m_DataFiles.Preferences.BallisticsData.WindDirection = BallisticsWindDirectionTextBox.Value;
	}

	private void SetBallisticsWindSpeed()
	{
		m_BallisticsData.WindSpeed = (int)cDataFiles.MetricToStandard(BallisticsWindSpeedTextBox.Value, cDataFiles.eDataType.Speed);
		m_DataFiles.Preferences.BallisticsData.WindSpeed = (int)cDataFiles.MetricToStandard(BallisticsWindSpeedTextBox.Value, cDataFiles.eDataType.Speed);
	}

	private void SetChartBackgrounds()
	{
		SetDropChartBackground();
		SetDriftChartBackground();
	}

	private void SetDensityAltitude()
	{
		double num = cDataFiles.StandardToMetric(m_BallisticsData.DensityAltitude, cDataFiles.eDataType.Altitude);
		BallisticsDensityAltitudeLabel.Text = $"{num:F0} {cDataFiles.MetricString(cDataFiles.eDataType.Altitude)}";
		SetStationPressure();
	}

	private void SetDropChartBackground()
	{
		Bitmap bitmap = new Bitmap(BulletDropChart.Width, BulletDropChart.Height, PixelFormat.Format16bppRgb555);
		bitmap.SetResolution(200f, 200f);
		Graphics graphics = Graphics.FromImage(bitmap);
		Brush brush = new SolidBrush(Color.FromArgb(85, 254, 1));
		Brush brush2 = new SolidBrush(Color.FromArgb(127, 255, 254));
		graphics.FillRectangle(brush2, 0, 0, bitmap.Width, bitmap.Height / 2);
		graphics.FillRectangle(brush, 0, bitmap.Height / 2, bitmap.Width, bitmap.Height / 2);
		int num = 50;
		double num2 = BulletDropChart.Width - 50 - num;
		if (m_BallisticsData.MaxRange != 0.0)
		{
			m_dPixelsPerXUnit = num2 / m_BallisticsData.MaxRange;
			m_dPixelsPerYUnit = (double)m_DropChartStandingShooter.Height / 72.0;
			int num3 = num - m_DropChartStandingShooter.Width;
			int num4 = (int)((double)bitmap.Height / 2.0 - (double)m_DropChartStandingShooter.Height / 3.0);
			m_nGroundY = num4 + m_DropChartStandingShooter.Height;
			graphics.DrawImage(m_DropChartStandingShooter, num3, num4);
			m_nChartStartX = num3 + m_DropChartStandingShooter.Width;
			m_nChartStartY = num4 + 8;
			num3 = m_nChartStartX + (int)(m_dPixelsPerXUnit * m_BallisticsData.TargetRange - (double)m_DropChartTarget.Width / 2.0);
			num4 = m_nChartStartY - m_DropChartTarget.Height / 2;
			m_nChartEndY = num4 + m_DropChartTarget.Height / 2;
			Pen pen = new Pen(Color.Brown, 10f);
			graphics.DrawLine(pen, num3 + 3 + m_DropChartTarget.Width / 2, m_nGroundY, num3 + 3 + m_DropChartTarget.Width / 2, m_nChartEndY);
			graphics.DrawImage(m_DropChartTarget, num3, num4);
			BulletDropChart.Image = bitmap;
			brush.Dispose();
			brush2.Dispose();
		}
	}

	private void SetDriftChartBackground()
	{
		Bitmap bitmap = new Bitmap(WindDriftChart.Width, WindDriftChart.Height, PixelFormat.Format16bppRgb555);
		bitmap.SetResolution(200f, 200f);
		Graphics graphics = Graphics.FromImage(bitmap);
		Brush brush = new SolidBrush(Color.FromArgb(85, 254, 1));
		graphics.FillRectangle(brush, 0, 0, bitmap.Width, bitmap.Height);
		m_nDriftChartStartY = bitmap.Height / 2;
		graphics.DrawImage(x: m_nChartStartX - m_DriftChartShooter.Width, y: m_nDriftChartStartY - m_DriftChartShooter.Height / 2, image: m_DriftChartShooter);
		graphics.DrawImage(x: m_nChartStartX + (int)(m_dPixelsPerXUnit * m_BallisticsData.TargetRange - (double)m_DropChartTarget.Width / 2.0), y: m_nDriftChartStartY - m_DropChartTarget.Height / 2, image: m_DropChartTarget);
		WindDriftChart.Image = bitmap;
		brush.Dispose();
	}

	private void SetInputParameters()
	{
		BallisticsBCTextBox.NumDecimals = 3;
		BallisticsBCTextBox.MaxLength = 5;
		cDataFiles.SetInputParameters(BallisticsBulletDiameterTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(BulletDiameterMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(BallisticsBulletWeightTextBox, cDataFiles.eDataType.BulletWeight);
		cDataFiles.SetMetricLabel(BulletWeightMeasurementLabel, cDataFiles.eDataType.BulletWeight);
		cDataFiles.SetInputParameters(BallisticsBulletLengthTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(BulletLengthMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(BallisticsZeroRangeTextBox, cDataFiles.eDataType.Range);
		cDataFiles.SetMetricLabel(ZeroRangeMeasurementLabel, cDataFiles.eDataType.Range);
		cDataFiles.SetInputParameters(BallisticsSightHeightTextBox, cDataFiles.eDataType.Firearm);
		cDataFiles.SetMetricLabel(SightHeightMeasurementLabel, cDataFiles.eDataType.Firearm);
		BallisticsScopeClickTextBox.NumDecimals = m_DataFiles.Preferences.FirearmDecimals;
		BallisticsScopeClickTextBox.MaxLength = 2 + m_DataFiles.Preferences.FirearmDecimals;
		BallisticsTwistTextBox.NumDecimals = m_DataFiles.Preferences.FirearmDecimals;
		BallisticsTwistTextBox.MaxLength = 3 + m_DataFiles.Preferences.FirearmDecimals;
		cDataFiles.SetMetricLabel(TwistMeasurementLabel, cDataFiles.eDataType.Firearm);
		cDataFiles.SetInputParameters(BallisticsWindSpeedTextBox, cDataFiles.eDataType.Speed);
		cDataFiles.SetMetricLabel(WindSpeedMeasurementLabel, cDataFiles.eDataType.Speed);
		BallisticsWindDirectionTextBox.MaxLength = 3;
		BallisticsWindDirectionTextBox.MaxValue = 359;
		cDataFiles.SetInputParameters(BallisticsTemperatureTextBox, cDataFiles.eDataType.Temperature);
		cDataFiles.SetMetricLabel(TemperatureMeasurementLabel, cDataFiles.eDataType.Temperature);
		cDataFiles.SetInputParameters(BallisticsAltitudeTextBox, cDataFiles.eDataType.Altitude);
		cDataFiles.SetMetricLabel(AltitudeMeasurementLabel, cDataFiles.eDataType.Altitude);
		cDataFiles.SetInputParameters(BallisticsPressureTextBox, cDataFiles.eDataType.Pressure);
		cDataFiles.SetMetricLabel(BallisticsPressureMeasurementLabel, cDataFiles.eDataType.Pressure);
		BallisticsHumidityTextBox.MaxLength = 3;
		BallisticsHumidityTextBox.MaxValue = 100;
		cDataFiles.SetInputParameters(BallisticsMinRangeTextBox, cDataFiles.eDataType.Range);
		cDataFiles.SetMetricLabel(MinRangeMeasurementLabel, cDataFiles.eDataType.Range);
		cDataFiles.SetInputParameters(BallisticsMaxRangeTextBox, cDataFiles.eDataType.Range);
		cDataFiles.SetMetricLabel(MaxRangeMeasurementLabel, cDataFiles.eDataType.Range);
		cDataFiles.SetInputParameters(BallisticsIncrementTextBox, cDataFiles.eDataType.Range);
		cDataFiles.SetMetricLabel(IncrementMeasurementLabel, cDataFiles.eDataType.Range);
		cDataFiles.SetInputParameters(BallisticsTargetRangeTextBox, cDataFiles.eDataType.Range);
		cDataFiles.SetMetricLabel(TargetRangeMeasurementLabel, cDataFiles.eDataType.Range);
		cDataFiles.SetInputParameters(BallisticsMuzzleVelocityTextBox, cDataFiles.eDataType.Velocity);
		cDataFiles.SetMetricLabel(MuzzleVelocityMeasurementLabel, cDataFiles.eDataType.Velocity);
	}

	private void SetStaticToolTips()
	{
		m_BallisticsBatchToolTip.ShowAlways = true;
		m_BallisticsBatchToolTip.RemoveAll();
		m_BallisticsBatchToolTip.SetToolTip(BallisticsBatchCombo, "Select a Batch in order to set Bullet and Muzzle Velocity data.\n\nOnly Batches containing test data with non-zero muzzle velocities are listed.");
		m_BallisticsLoadToolTip.ShowAlways = true;
		m_BallisticsLoadToolTip.RemoveAll();
		m_BallisticsLoadToolTip.SetToolTip(BallisticsLoadCombo, "Select a Load in order to set Bullet and Muzzle Velocity data.");
		m_BallisticsFirearmToolTip.ShowAlways = true;
		m_BallisticsFirearmToolTip.RemoveAll();
		m_BallisticsFirearmToolTip.SetToolTip(BallisticsFirearmCombo, "Select a Firearm in order to set Firearm specific data.");
		m_BallisticsChargeToolTip.ShowAlways = true;
		m_BallisticsChargeToolTip.RemoveAll();
		m_BallisticsChargeToolTip.SetToolTip(BallisticsChargeCombo, "Select a Powder Weight in order to set Muzzle Velocity data.");
		m_BallisticsCaliberToolTip.ShowAlways = true;
		m_BallisticsCaliberToolTip.RemoveAll();
		m_BallisticsCaliberToolTip.SetToolTip(BallisticsCaliberCombo, "Select a Caliber in order to limit the Bullets listed in the Bullet drop-down.");
		m_BallisticsBulletToolTip.ShowAlways = true;
		m_BallisticsBulletToolTip.RemoveAll();
		m_BallisticsBulletToolTip.SetToolTip(BallisticsBulletCombo, "Select a Bullet in order to set Bullet specific data.");
		m_BallisticsTurretTypeToolTip.ShowAlways = true;
		m_BallisticsTurretTypeToolTip.RemoveAll();
		m_BallisticsTurretTypeToolTip.SetToolTip(BallisticsTurretTypeComboBox, "Select whether the Scope Click value represents MOA or Mils.");
		m_SaveReferenceBulletToolTip.ShowAlways = true;
		m_SaveReferenceBulletToolTip.RemoveAll();
		m_SaveReferenceBulletToolTip.SetToolTip(SaveReferenceBulletButton, "Click to save the above data as the reference data for ballistics comparisons.");
		m_RestoreReferenceBulletToolTip.ShowAlways = true;
		m_RestoreReferenceBulletToolTip.RemoveAll();
		m_RestoreReferenceBulletToolTip.SetToolTip(RestoreReferenceBulletButton, "Click to restore the reference data used for ballistics comparisons.");
		m_CompareReferenceBulletToolTip.ShowAlways = true;
		m_CompareReferenceBulletToolTip.RemoveAll();
		m_CompareReferenceBulletToolTip.SetToolTip(RestoreReferenceBulletButton, "Check this if you wish to compare the ballistics data to the  left with the saved reference data.");
		BallisticsBCTextBox.ToolTip = "The Ballistic Coefficient of the bullet to be analyzed.";
		BallisticsBulletDiameterTextBox.ToolTip = "The diameter of the bullet to be analyzed.";
		BallisticsBulletWeightTextBox.ToolTip = "The weight of the bullet to be analyzed.";
		BallisticsMuzzleVelocityTextBox.ToolTip = "The muzzle velocity of the bullet to be analyzed.";
		BallisticsZeroRangeTextBox.ToolTip = "The range at which the firearm's sights have been zeroed.";
		BallisticsSightHeightTextBox.ToolTip = "The distance between the center of the bore and the crosshair or the top of the sight of the firearm to used in the analysis.";
		BallisticsScopeClickTextBox.ToolTip = "The fraction of MOA or Mils that each click of the scope will move the impact point.";
		BallisticsSightHeightTextBox.ToolTip = "The distance between the center of the bore and the crosshair or the top of the sight of the firearm to used in the analysis.";
		BallisticsAltitudeTextBox.ToolTip = "The altitude above Mean Sea Level (MSL) at your location.";
		BallisticsTemperatureTextBox.ToolTip = "The current temperature at your location.";
		BallisticsPressureTextBox.ToolTip = "The barometric pressure at sea level.  This is the pressure reported by weather radio and news reports.";
		BallisticsWindSpeedTextBox.ToolTip = "The windspeed desired to calculate wind drift.";
		BallisticsWindDirectionTextBox.ToolTip = "The direction, in degrees, from which the wind is blowing.";
		BallisticsMinRangeTextBox.ToolTip = "The first range you would like to appear on the Bullet Drop Table.";
		BallisticsMaxRangeTextBox.ToolTip = "The last range you would like to appear on the Bullet Drop Table.";
		BallisticsIncrementTextBox.ToolTip = "The increments to be calculated between the minimum and maximum ranges.";
		BallisticsTargetRangeTextBox.ToolTip = "The range at which you would like to place the target on the charts below.";
	}

	private void SetStationPressure()
	{
		BallisticsStationPressureLabel.Text = $"{cDataFiles.StandardToMetric(m_BallisticsData.StationPressure, cDataFiles.eDataType.Pressure):F2} {cDataFiles.MetricString(cDataFiles.eDataType.Pressure)}";
	}

	private void SetWindage()
	{
		HeadWindLabel.Text = $"{m_BallisticsData.HeadWind:F1}";
		CrossWindLabel.Text = $"{m_BallisticsData.CrossWind:F1}";
	}

	private void UpdateBallisticsTabButtons()
	{
		bool flag = true;
		if (!BallisticsBCTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsBulletDiameterTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsBulletWeightTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsZeroRangeTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsScopeClickTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsSightHeightTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsTwistTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsMuzzleVelocityTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsZeroRangeTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsWindSpeedTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsWindDirectionTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsMinRangeTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsMaxRangeTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsIncrementTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsTargetRangeTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsAltitudeTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsTemperatureTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsPressureTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticsPressureTextBox.ValueOK)
		{
			flag = false;
		}
		m_fCalculateOK = flag;
		SaveReferenceBulletButton.Enabled = flag;
		RestoreReferenceBulletButton.Enabled = true;
		CompareToReferenceBulletCheckBox.Enabled = flag;
		BallisticsUseSFCheckBox.Enabled = flag && BallisticsBulletLengthTextBox.Value != 0.0;
		if (!flag || !BallisticsUseSFCheckBox.Enabled)
		{
			BallisticsUseSFCheckBox.Checked = false;
			m_DataFiles.Preferences.BallisticsUseSF = false;
		}
		bool flag2 = m_DataFiles.Preferences.BallisticsData.CompareTo(m_BallisticsData) == 0;
		if (flag2 || ShowReferenceDataCheckBox.Checked)
		{
			BallisticsInputDataGroupBox.Text = "Input Parameters (Reference Data)";
		}
		else
		{
			BallisticsInputDataGroupBox.Text = "Input Parameters";
		}
		if (flag)
		{
			if (flag2)
			{
				SaveReferenceBulletButton.Enabled = false;
				ShowReferenceDataCheckBox.Enabled = ShowReferenceDataCheckBox.Checked;
				ShowReferenceDataCheckBox.Checked = false;
				RestoreReferenceBulletButton.Enabled = false;
				CompareToReferenceBulletCheckBox.Enabled = false;
				CompareToReferenceBulletCheckBox.Checked = false;
			}
			else
			{
				ShowReferenceDataCheckBox.Enabled = true;
			}
		}
		if (CompareToReferenceBulletCheckBox.Enabled && m_DataFiles.Preferences.BallisticsData.CompareAtmospherics(m_BallisticsData) != 0)
		{
			CompareToReferenceBulletCheckBox.Enabled = false;
			CompareToReferenceBulletCheckBox.Checked = false;
		}
	}

	private void AddBatch(cBatch Batch)
	{
		foreach (cBatch batch in m_DataFiles.BatchList)
		{
			if (batch.CompareTo(Batch) == 0)
			{
				UpdateBatch(batch, Batch);
				return;
			}
		}
		m_DataFiles.BatchList.Add(Batch);
		if (Batch.TrackInventory)
		{
			CreateBatchTransactions(Batch);
		}
		BatchFirearmTypeCombo.SelectedIndex = (int)Batch.Load.FirearmType;
		cCaliber.CurrentFirearmType = Batch.Load.FirearmType;
		if (!Batch.Archived)
		{
			m_BatchListView.AddBatch(Batch, BatchFirearmTypeCombo.Value, (BatchCaliberCombo.SelectedIndex > 0) ? (BatchCaliberCombo.SelectedItem as cCaliber) : null, (BatchBulletCombo.SelectedIndex > 0) ? (BatchBulletCombo.SelectedItem as cBullet) : null, (BatchPowderCombo.SelectedIndex > 0) ? (BatchPowderCombo.SelectedItem as cPowder) : null, fSelect: true);
		}
		PopulateBallisticsBatchCombo();
		PopulateBatchListView();
		AddBatchButton.Focus();
	}

	private void CreateBatchTransactions(cBatch Batch)
	{
		cTransaction cTransaction2 = new cTransaction();
		cTransaction2.AutoTrans = true;
		cTransaction2.BatchID = Batch.BatchID;
		cTransaction2.Date = Batch.DateLoaded;
		cTransaction2.Quantity = Batch.NumRounds;
		cTransaction2.Source = $"Batch {Batch.BatchID:G0}";
		cTransaction2.TransactionType = cTransaction.eTransactionType.ReduceStock;
		cTransaction2.Cost = m_DataFiles.SupplyCostEach(Batch.Load.Bullet) * (double)Batch.NumRounds;
		cTransaction2.Supply = Batch.Load.Bullet;
		Batch.Load.Bullet.TransactionList.Add(cTransaction2);
		Batch.Load.Bullet.RecalculateInventory(m_DataFiles);
		cTransaction cTransaction3 = new cTransaction(cTransaction2);
		cTransaction3.Cost = m_DataFiles.SupplyCostEach(Batch.Load.Case) * (double)Batch.NumRounds;
		cTransaction3.Supply = Batch.Load.Case;
		Batch.Load.Case.TransactionList.Add(cTransaction3);
		Batch.Load.Case.RecalculateInventory(m_DataFiles);
		cTransaction cTransaction4 = new cTransaction(cTransaction2);
		cTransaction4.Cost = m_DataFiles.SupplyCostEach(Batch.Load.Primer) * (double)Batch.NumRounds;
		cTransaction4.Supply = Batch.Load.Primer;
		Batch.Load.Primer.TransactionList.Add(cTransaction4);
		Batch.Load.Primer.RecalculateInventory(m_DataFiles);
		cTransaction cTransaction5 = new cTransaction(cTransaction2);
		cTransaction5.Cost = m_DataFiles.SupplyCostEach(Batch.Load.Powder) * ((double)Batch.NumRounds * Batch.PowderWeight);
		cTransaction5.Supply = Batch.Load.Powder;
		cTransaction5.Quantity = Batch.PowderWeight * (double)Batch.NumRounds;
		Batch.Load.Powder.TransactionList.Add(cTransaction5);
		Batch.Load.Powder.RecalculateInventory(m_DataFiles);
		if (m_DataFiles.Preferences.TrackReloads)
		{
			cAmmo cAmmo2 = new cAmmo(m_DataFiles.BatchManufacturer, Batch);
			m_DataFiles.AmmoList.Add(cAmmo2);
			m_DataFiles.AmmoList.Sort();
			cTransaction cTransaction6 = new cTransaction(cTransaction2);
			cTransaction6.TransactionType = cTransaction.eTransactionType.SetStockLevel;
			cTransaction6.Cost = m_DataFiles.BatchCartridgeCost(Batch) * (double)Batch.NumRounds;
			cTransaction6.Supply = cAmmo2;
			cAmmo2.TransactionList.Add(cTransaction6);
			cAmmo2.RecalculateInventory(m_DataFiles);
		}
		InitializeAmmoTab();
		InitializeSuppliesTab();
		InitializeBatchTab();
		InitializeBallisticsTab();
	}

	public void InitializeBatchTab()
	{
		if (!m_fBatchTabInitialized)
		{
			m_BatchListView = new cBatchListView(m_DataFiles);
			BatchEditorTab.Controls.Add(m_BatchListView);
			m_BatchListView.SelectedIndexChanged += OnBatchSelected;
			m_BatchListView.DoubleClick += OnBatchDoubleClicked;
			m_BatchListView.ItemChecked += OnBatchChecked;
			BatchFirearmTypeCombo.SelectedIndexChanged += OnBatchFirearmTypeSelected;
			BatchBulletCombo.SelectedIndexChanged += OnBatchBulletSelected;
			BatchCaliberCombo.SelectedIndexChanged += OnBatchCaliberSelected;
			BatchPowderCombo.SelectedIndexChanged += OnBatchPowderSelected;
			CopyBatchButton.Click += OnAddBatch;
			ArchiveCheckedButton.Click += OnArchiveChecked;
			UnarchiveCheckedButton.Click += OnUnarchiveChecked;
			PrintCheckedBatchLabelsButton.Click += OnPrintCheckedBatchLabelsClicked;
			ShowArchivedBatchesCheckBox.Click += OnShowArchivedBatchesClicked;
			InitializeBatchBulkControls();
			AddBatchButton.Click += OnAddBatch;
			EditBatchButton.Click += OnEditBatch;
			RemoveBatchButton.Click += OnRemoveBatch;
			ViewBatchButton.Click += OnViewBatch;
			m_fBatchTabInitialized = true;
		}
		PopulateBatchTab();
	}

	protected void OnAddBatch(object sender, EventArgs args)
	{
		cBatch batch = null;
		if (sender is Button && (sender as Button).Name == "CopyBatchButton" && m_BatchListView.SelectedItems.Count > 0)
		{
			batch = (cBatch)m_BatchListView.SelectedItems[0].Tag;
		}
		cBatchForm cBatchForm2 = new cBatchForm(batch, m_DataFiles, BatchFirearmTypeCombo.Value, fViewOnly: false, fAdd: true);
		if (cBatchForm2.ShowDialog() == DialogResult.OK)
		{
			if (cBatchForm2.OCW)
			{
				rOCW oCWSettings = cBatchForm2.OCWSettings;
				cBatch cBatch2 = new cBatch(cBatchForm2.Batch);
				int batchID = cBatch2.BatchID;
				int num = cBatchForm.OCWBatchCount(oCWSettings, cBatch2, m_DataFiles);
				if (num > oCWSettings.m_nMaxBatches)
				{
					num = oCWSettings.m_nMaxBatches;
				}
				double num2 = oCWSettings.m_dStartCharge;
				for (int i = 0; i < num; i++)
				{
					if (cBatch2 == null)
					{
						cBatch2 = new cBatch(cBatchForm2.Batch);
						cBatch2.BatchID = m_DataFiles.Preferences.NextBatchID++;
					}
					cBatch2.NumRounds = oCWSettings.m_nNumRounds;
					cBatch2.OCWBatchID = batchID;
					cBatch2.PowderWeight = num2;
					cCharge cCharge2 = new cCharge();
					cCharge2.PowderWeight = Math.Round(num2, m_DataFiles.Preferences.PowderWeightDecimals);
					cBatch2.Load.ChargeList.AddCharge(cCharge2);
					m_DataFiles.Preferences.LastBatch = cBatchForm2.Batch;
					AddBatch(cBatch2);
					cBatch2 = null;
					num2 = Math.Round(num2 + oCWSettings.m_dChargeIncrement, m_DataFiles.Preferences.PowderWeightDecimals);
				}
				InitializeLoadDataTab();
			}
			else
			{
				cBatch batch2 = new cBatch(cBatchForm2.Batch);
				m_DataFiles.Preferences.LastBatch = cBatchForm2.Batch;
				AddBatch(batch2);
			}
			InitializeBallisticsTab();
			PopulateBatchTab();
		}
		UpdateBatchTabButtons();
	}

	protected void OnArchiveChecked(object sender, EventArgs args)
	{
		if (m_BatchListView.CheckedItems.Count > 0)
		{
			foreach (ListViewItem checkedItem in m_BatchListView.CheckedItems)
			{
				cBatch cBatch2 = (cBatch)checkedItem.Tag;
				if (cBatch2 != null)
				{
					cBatch2.Archived = true;
				}
			}
		}
		PopulateBatchListView();
	}

	protected void OnBatchBulletSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (BatchBulletCombo.SelectedIndex > 0)
			{
				m_DataFiles.Preferences.LastBatchBulletSelected = (cBullet)BatchBulletCombo.SelectedItem;
			}
			else
			{
				m_DataFiles.Preferences.LastBatchBulletSelected = null;
			}
			PopulateBatchPowderCombo();
		}
	}

	protected void OnBatchCaliberSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (BatchCaliberCombo.SelectedIndex > 0)
			{
				m_DataFiles.Preferences.LastBatchCaliberSelected = (cCaliber)BatchCaliberCombo.SelectedItem;
			}
			else
			{
				m_DataFiles.Preferences.LastBatchCaliberSelected = null;
			}
			PopulateBatchBulletCombo();
		}
	}

	protected void OnBatchChecked(object sender, ItemCheckedEventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			((cBatch)args.Item.Tag).Checked = args.Item.Checked;
			UpdateBatchTabButtons();
		}
	}

	protected void OnBatchDoubleClicked(object sender, EventArgs args)
	{
		if (m_BatchListView.SelectedItems.Count > 0)
		{
			m_DataFiles.Preferences.LastBatchSelected = (cBatch)m_BatchListView.SelectedItems[0].Tag;
		}
		OnEditBatch(sender, args);
		PopulateBallisticsBatchCombo();
	}

	protected void OnBatchFirearmTypeSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_DataFiles.Preferences.BatchEditorFirearmType = BatchFirearmTypeCombo.Value;
			PopulateBatchCaliberCombo();
		}
	}

	protected void OnBatchPowderSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (BatchPowderCombo.SelectedIndex > 0)
			{
				m_DataFiles.Preferences.LastBatchPowderSelected = (cPowder)BatchPowderCombo.SelectedItem;
			}
			else
			{
				m_DataFiles.Preferences.LastBatchPowderSelected = null;
			}
			PopulateBatchListView();
		}
	}

	protected void OnBatchSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (m_BatchListView.SelectedItems.Count > 0)
			{
				m_DataFiles.Preferences.LastBatchSelected = (cBatch)m_BatchListView.SelectedItems[0].Tag;
			}
			UpdateBatchTabButtons();
		}
	}

	protected void OnEditBatch(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_BatchListView.SelectedItems[0];
		if (listViewItem == null)
		{
			return;
		}
		cBatch cBatch2 = (cBatch)listViewItem.Tag;
		if (cBatch2 != null)
		{
			cBatchForm cBatchForm2 = new cBatchForm(cBatch2, m_DataFiles);
			if (cBatchForm2.ShowDialog() == DialogResult.OK)
			{
				cBatch batch = cBatchForm2.Batch;
				m_DataFiles.Preferences.LastBatch = cBatchForm2.Batch;
				UpdateBatch(cBatch2, batch);
				InitializeBallisticsTab();
			}
			UpdateBatchTabButtons();
		}
	}

	protected void OnPrintCheckedBatchLabelsClicked(object sender, EventArgs args)
	{
		cBatchList cBatchList2 = new cBatchList();
		for (int i = 0; i < m_BatchListView.CheckedItems.Count; i++)
		{
			if (m_BatchListView.CheckedItems[i].Tag is cBatch item)
			{
				cBatchList2.Add(item);
			}
		}
		if (cBatchList2.Count > 0)
		{
			new cBatchPrintForm(cBatchList2, m_DataFiles).ShowDialog();
		}
	}

	protected void OnRemoveBatch(object sender, EventArgs args)
	{
		cBatch cBatch2 = null;
		ListViewItem listViewItem = null;
		if (m_BatchListView.SelectedItems.Count > 0)
		{
			listViewItem = m_BatchListView.SelectedItems[0];
		}
		if (listViewItem != null)
		{
			cBatch2 = (cBatch)listViewItem.Tag;
		}
		if (cBatch2 == null)
		{
			m_BatchListView.Focus();
		}
		else if (MessageBox.Show(this, "Are you sure you wish to remove this batch?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes && m_DataFiles.DeleteBatch(cBatch2))
		{
			RemoveBatchTransactions(cBatch2);
			m_BatchListView.Items.Remove(listViewItem);
			m_DataFiles.SetNextBatchID();
			InitializeSuppliesTab();
			InitializeLoadDataTab();
			InitializeBatchTab();
			InitializeBallisticsTab();
			InitializeAmmoTab();
			UpdateBatchTabButtons();
		}
	}

	protected void OnShowArchivedBatchesClicked(object sender, EventArgs args)
	{
		ShowArchivedBatchesCheckBox.Checked = !ShowArchivedBatchesCheckBox.Checked;
		m_DataFiles.Preferences.ShowArchivedBatches = ShowArchivedBatchesCheckBox.Checked;
		PopulateBatchListView();
	}

	protected void OnUnarchiveChecked(object sender, EventArgs args)
	{
		if (m_BatchListView.CheckedItems.Count > 0)
		{
			foreach (ListViewItem checkedItem in m_BatchListView.CheckedItems)
			{
				cBatch cBatch2 = (cBatch)checkedItem.Tag;
				if (cBatch2 != null)
				{
					cBatch2.Archived = false;
				}
			}
		}
		PopulateBatchListView();
	}

	protected void OnViewBatch(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_BatchListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cBatch cBatch2 = (cBatch)listViewItem.Tag;
			if (cBatch2 != null)
			{
				new cBatchForm(cBatch2, m_DataFiles, cFirearm.eFireArmType.None, fViewOnly: true).ShowDialog();
				m_BatchListView.Focus();
			}
		}
	}

	private void PopulateBatchBulletCombo()
	{
		cCaliber.CurrentFirearmType = BatchFirearmTypeCombo.Value;
		m_fPopulating = true;
		BatchBulletCombo.Items.Clear();
		cCaliber cCaliber2 = null;
		if (BatchCaliberCombo.SelectedIndex > 0)
		{
			cCaliber2 = (cCaliber)BatchCaliberCombo.SelectedItem;
		}
		cBullet cBullet2 = null;
		BatchBulletCombo.Items.Add("Any Bullet");
		foreach (cBullet bullet in m_DataFiles.BulletList)
		{
			if (!bullet.CrossUse && bullet.FirearmType != BatchFirearmTypeCombo.Value)
			{
				continue;
			}
			bool flag = false;
			foreach (cBatch batch in m_DataFiles.BatchList)
			{
				if ((m_DataFiles.Preferences.ShowArchivedBatches || !batch.Archived) && (cCaliber2 == null || batch.Load.Caliber.CompareTo(cCaliber2) == 0) && batch.Load.Bullet.CompareTo(bullet) == 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				BatchBulletCombo.Items.Add(bullet);
				if (bullet.CompareTo(m_DataFiles.Preferences.LastBatchBulletSelected) == 0)
				{
					cBullet2 = bullet;
				}
			}
		}
		if (cBullet2 != null)
		{
			BatchBulletCombo.SelectedItem = cBullet2;
		}
		else if (BatchBulletCombo.Items.Count > 0)
		{
			BatchBulletCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateBatchPowderCombo();
	}

	private void PopulateBatchCaliberCombo()
	{
		m_fPopulating = true;
		BatchCaliberCombo.Items.Clear();
		BatchCaliberCombo.Items.Add("Any Caliber");
		cCaliber cCaliber2 = null;
		foreach (cCaliber caliber in m_DataFiles.CaliberList)
		{
			if (caliber.FirearmType != BatchFirearmTypeCombo.Value || (m_DataFiles.Preferences.HideUncheckedCalibers && !caliber.Checked))
			{
				continue;
			}
			bool flag = false;
			foreach (cBatch batch in m_DataFiles.BatchList)
			{
				if ((m_DataFiles.Preferences.ShowArchivedBatches || !batch.Archived) && batch.Load != null && batch.Load.Caliber != null && batch.Load.Caliber.CompareTo(caliber) == 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				cCaliber.CurrentFirearmType = caliber.FirearmType;
				BatchCaliberCombo.Items.Add(caliber);
				if (caliber.CompareTo(m_DataFiles.Preferences.LastBatchCaliberSelected) == 0)
				{
					cCaliber2 = caliber;
				}
			}
		}
		if (cCaliber2 != null)
		{
			BatchCaliberCombo.SelectedItem = cCaliber2;
		}
		else if (BatchCaliberCombo.Items.Count > 0)
		{
			BatchCaliberCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateBatchBulletCombo();
	}

	public void PopulateBatchListView()
	{
		m_fPopulating = true;
		m_BatchListView.Populate(BatchFirearmTypeCombo.Value, (BatchCaliberCombo.SelectedIndex > 0) ? (BatchCaliberCombo.SelectedItem as cCaliber) : null, (BatchBulletCombo.SelectedIndex > 0) ? (BatchBulletCombo.SelectedItem as cBullet) : null, (BatchPowderCombo.SelectedIndex > 0) ? (BatchPowderCombo.SelectedItem as cPowder) : null);
		m_fPopulating = false;
		UpdateBatchTabButtons();
	}

	private void PopulateBatchPowderCombo()
	{
		cCaliber.CurrentFirearmType = BatchFirearmTypeCombo.Value;
		m_fPopulating = true;
		BatchPowderCombo.Items.Clear();
		cPowder cPowder2 = null;
		BatchPowderCombo.Items.Add("Any Powder");
		foreach (cPowder powder in m_DataFiles.PowderList)
		{
			if (!powder.CrossUse && powder.FirearmType != BatchFirearmTypeCombo.Value)
			{
				continue;
			}
			bool flag = false;
			foreach (cBatch batch in m_DataFiles.BatchList)
			{
				if ((m_DataFiles.Preferences.ShowArchivedBatches || !batch.Archived) && (BatchCaliberCombo.SelectedIndex <= 0 || (BatchCaliberCombo.SelectedItem as cCaliber).CompareTo(batch.Load.Caliber) == 0) && (BatchBulletCombo.SelectedIndex <= 0 || (BatchBulletCombo.SelectedItem as cBullet).CompareTo(batch.Load.Bullet) == 0) && batch.Load.Powder.CompareTo(powder) == 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				BatchPowderCombo.Items.Add(powder);
				if (powder.CompareTo(m_DataFiles.Preferences.LastBatchPowderSelected) == 0)
				{
					cPowder2 = powder;
				}
			}
		}
		if (cPowder2 != null)
		{
			BatchPowderCombo.SelectedItem = cPowder2;
		}
		else if (BatchPowderCombo.Items.Count > 0)
		{
			BatchPowderCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateBatchListView();
	}

	private void PopulateBatchTab()
	{
		m_fPopulating = true;
		ShowArchivedBatchesCheckBox.Checked = m_DataFiles.Preferences.ShowArchivedBatches;
		BatchFirearmTypeCombo.Value = m_DataFiles.Preferences.BatchEditorFirearmType;
		m_fPopulating = false;
		PopulateBatchCaliberCombo();
	}

	public void RedrawBatchListView()
	{
		m_BatchListView.RedrawItems(m_BatchListView.TopItem.Index, m_BatchListView.Items.Count - m_BatchListView.TopItem.Index - 1, invalidateOnly: false);
		UpdateBatchTabButtons();
	}

	private void RemoveBatchTransactions(cBatch Batch)
	{
		foreach (cTransaction transaction in Batch.Load.Bullet.TransactionList)
		{
			if (transaction.BatchID == Batch.BatchID)
			{
				Batch.Load.Bullet.TransactionList.Remove(transaction);
				Batch.Load.Bullet.RecalculateInventory(m_DataFiles);
				break;
			}
		}
		foreach (cTransaction transaction2 in Batch.Load.Case.TransactionList)
		{
			if (transaction2.BatchID == Batch.BatchID)
			{
				Batch.Load.Case.TransactionList.Remove(transaction2);
				Batch.Load.Case.RecalculateInventory(m_DataFiles);
				break;
			}
		}
		foreach (cTransaction transaction3 in Batch.Load.Powder.TransactionList)
		{
			if (transaction3.BatchID == Batch.BatchID)
			{
				Batch.Load.Powder.TransactionList.Remove(transaction3);
				Batch.Load.Powder.RecalculateInventory(m_DataFiles);
				break;
			}
		}
		foreach (cTransaction transaction4 in Batch.Load.Primer.TransactionList)
		{
			if (transaction4.BatchID == Batch.BatchID)
			{
				Batch.Load.Primer.TransactionList.Remove(transaction4);
				Batch.Load.Primer.RecalculateInventory(m_DataFiles);
				break;
			}
		}
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
		{
			if (ammo.BatchID == Batch.BatchID)
			{
				m_DataFiles.AmmoList.Remove(ammo);
				break;
			}
		}
	}

	private void UpdateBatch(cBatch OldBatch, cBatch NewBatch)
	{
		foreach (cBatch batch in m_DataFiles.BatchList)
		{
			if (batch.CompareTo(OldBatch) != 0)
			{
				continue;
			}
			bool flag = false;
			if ((batch.TrackInventory && batch.Load.CompareTo(NewBatch.Load) != 0) || !NewBatch.TrackInventory)
			{
				flag = true;
				RemoveBatchTransactions(batch);
			}
			batch.Copy(NewBatch);
			if (batch.TrackInventory)
			{
				if (flag)
				{
					CreateBatchTransactions(batch);
				}
				else
				{
					UpdateBatchTransactions(batch);
				}
			}
			m_BatchListView.UpdateBatch(batch, BatchFirearmTypeCombo.Value, (BatchCaliberCombo.SelectedIndex > 0) ? (BatchCaliberCombo.SelectedItem as cCaliber) : null, (BatchBulletCombo.SelectedIndex > 0) ? (BatchBulletCombo.SelectedItem as cBullet) : null, (BatchPowderCombo.SelectedIndex > 0) ? (BatchPowderCombo.SelectedItem as cPowder) : null, fSelect: true);
			PopulateSuppliesListView();
			PopulateAmmoListView();
			PopulateBallisticsBatchCombo();
			return;
		}
		AddBatch(NewBatch);
	}

	public void UpdateBatchTabButtons()
	{
		CopyBatchButton.Enabled = m_BatchListView.SelectedItems.Count != 0;
		ArchiveCheckedButton.Enabled = false;
		UnarchiveCheckedButton.Enabled = false;
		foreach (ListViewItem checkedItem in m_BatchListView.CheckedItems)
		{
			cBatch cBatch2 = (cBatch)checkedItem.Tag;
			if (cBatch2 != null)
			{
				if (!cBatch2.Archived)
				{
					ArchiveCheckedButton.Enabled = true;
				}
				else
				{
					UnarchiveCheckedButton.Enabled = true;
				}
			}
			if (ArchiveCheckedButton.Enabled && UnarchiveCheckedButton.Enabled)
			{
				break;
			}
		}
		ShowArchivedBatchesCheckBox.Enabled = false;
		bool flag = false;
		foreach (cBatch batch in m_DataFiles.BatchList)
		{
			if (!batch.TrackInventory)
			{
				flag = true;
			}
			if (batch.Archived)
			{
				ShowArchivedBatchesCheckBox.Enabled = true;
				break;
			}
		}
		if (!ShowArchivedBatchesCheckBox.Enabled)
		{
			ShowArchivedBatchesCheckBox.Checked = false;
		}
		PrintCheckedBatchLabelsButton.Enabled = m_BatchListView.CheckedItems.Count > 0;
		AddBatchButton.Enabled = true;
		NoInventoryWarningLabel.Text = "";
		if (m_DataFiles.Preferences.TrackInventory)
		{
			bool flag2 = false;
			foreach (cLoad load in m_DataFiles.LoadList)
			{
				if (m_DataFiles.VerifyLoadQuantities(load))
				{
					flag2 = true;
					break;
				}
			}
			AddBatchButton.Enabled = flag2;
			if (!flag2)
			{
				NoInventoryWarningLabel.Text = "NOTE: You do not have enough components in inventory to create a new batch of ammo.  You will need to use the Inventory Activity Editor to add components to your inventory.";
			}
		}
		else if (m_DataFiles.LoadList.Count == 0)
		{
			AddBatchButton.Enabled = false;
		}
		EditBatchButton.Enabled = m_BatchListView.SelectedItems.Count > 0;
		ViewBatchButton.Enabled = m_BatchListView.SelectedItems.Count > 0;
		RemoveBatchButton.Enabled = m_BatchListView.SelectedItems.Count > 0;
		BatchNotTrackedLabel.Visible = m_DataFiles.Preferences.TrackInventory & flag;
	}

	private void UpdateBatchTransactions(cBatch Batch)
	{
		foreach (cTransaction transaction in Batch.Load.Bullet.TransactionList)
		{
			if (transaction.BatchID == Batch.BatchID && transaction.TransactionType == cTransaction.eTransactionType.ReduceStock)
			{
				transaction.Quantity = Batch.NumRounds;
				transaction.Cost = m_DataFiles.SupplyCostEach(Batch.Load.Bullet) * (double)Batch.NumRounds;
				transaction.Supply = Batch.Load.Bullet;
				Batch.Load.Bullet.RecalculateInventory(m_DataFiles);
				break;
			}
		}
		foreach (cTransaction transaction2 in Batch.Load.Case.TransactionList)
		{
			if (transaction2.BatchID == Batch.BatchID && transaction2.TransactionType == cTransaction.eTransactionType.ReduceStock)
			{
				transaction2.Quantity = Batch.NumRounds;
				transaction2.Cost = m_DataFiles.SupplyCostEach(Batch.Load.Case) * (double)Batch.NumRounds;
				transaction2.Supply = Batch.Load.Case;
				Batch.Load.Case.RecalculateInventory(m_DataFiles);
				break;
			}
		}
		foreach (cTransaction transaction3 in Batch.Load.Powder.TransactionList)
		{
			if (transaction3.BatchID == Batch.BatchID && transaction3.TransactionType == cTransaction.eTransactionType.ReduceStock)
			{
				transaction3.Quantity = (double)Batch.NumRounds * Batch.PowderWeight;
				transaction3.Cost = m_DataFiles.SupplyCostEach(Batch.Load.Powder) * (double)Batch.NumRounds;
				transaction3.Supply = Batch.Load.Powder;
				Batch.Load.Powder.RecalculateInventory(m_DataFiles);
				break;
			}
		}
		foreach (cTransaction transaction4 in Batch.Load.Primer.TransactionList)
		{
			if (transaction4.BatchID == Batch.BatchID && transaction4.TransactionType == cTransaction.eTransactionType.ReduceStock)
			{
				transaction4.Quantity = Batch.NumRounds;
				transaction4.Cost = m_DataFiles.SupplyCostEach(Batch.Load.Primer) * (double)Batch.NumRounds;
				transaction4.Supply = Batch.Load.Primer;
				Batch.Load.Primer.RecalculateInventory(m_DataFiles);
				break;
			}
		}
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
		{
			bool flag = false;
			if (ammo.BatchID != Batch.BatchID)
			{
				continue;
			}
			flag = true;
			ammo.Type = Batch.Load.Bullet.ToString();
			foreach (cTransaction transaction5 in ammo.TransactionList)
			{
				if (transaction5.TransactionType == cTransaction.eTransactionType.SetStockLevel)
				{
					transaction5.Quantity = Batch.NumRounds;
					transaction5.Cost = Batch.CartridgeCost * (double)Batch.NumRounds;
					ammo.RecalculateInventory(m_DataFiles);
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
	}

	private void AddCaliber(cCaliber Caliber)
	{
		foreach (cCaliber caliber in m_DataFiles.CaliberList)
		{
			if (caliber.CompareTo(Caliber) == 0)
			{
				UpdateCaliber(caliber, Caliber);
				return;
			}
		}
		m_DataFiles.CaliberList.Add(Caliber);
		m_CalibersListView.AddCaliber(Caliber, fSelect: true);
		PopulateLoadDataCaliberCombo();
		PopulateBatchCaliberCombo();
		PopulateBallisticsCaliberCombo();
		SetCaliberCount();
	}

	public void InitializeCaliberTab()
	{
		if (!m_fCaliberTabInitialized)
		{
			m_CalibersListView = new cCaliberListView(m_DataFiles);
			m_CalibersListView.ToolTip = "List of calibers in the database.";
			CalibersTab.Controls.Add(m_CalibersListView);
			AddCaliberButton.Click += OnAddCaliber;
			EditCaliberButton.Click += OnEditCaliber;
			RemoveCaliberButton.Click += OnRemoveCaliber;
			ViewCaliberButton.Click += OnViewCaliber;
			m_CalibersListView.SelectedIndexChanged += OnCaliberSelected;
			m_CalibersListView.DoubleClick += OnCaliberDoubleClicked;
			m_CalibersListView.ItemChecked += OnCaliberChecked;
			HideUncheckedCalibersCheckBox.Click += OnHideUncheckedCalibersClicked;
			m_fCaliberTabInitialized = true;
		}
		m_CalibersListView.ShowToolTips = m_DataFiles.Preferences.ToolTips;
		HideUncheckedCalibersCheckBox.Checked = m_DataFiles.Preferences.HideUncheckedCalibers;
		PopulateCalibersListViewColumns();
		SetCaliberCount();
	}

	protected void OnAddCaliber(object sender, EventArgs args)
	{
		cCaliberForm cCaliberForm2 = new cCaliberForm(null, m_DataFiles);
		if (cCaliberForm2.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		cCaliber caliber = cCaliberForm2.Caliber;
		caliber.Checked = m_DataFiles.Preferences.AutoCheck;
		VerifyUncheckedCaliber(caliber);
		m_DataFiles.Preferences.LastCaliber = cCaliberForm2.Caliber;
		cCaliber oldCaliber = caliber;
		foreach (cCaliber caliber2 in m_DataFiles.CaliberList)
		{
			if (caliber2.FirearmType == caliber.FirearmType && caliber2.Name == caliber.Name)
			{
				if (MessageBox.Show(string.Concat("Caliber '" + caliber.Name, "' already exists.  Update the exising data?"), "Duplicate Caliber", MessageBoxButtons.YesNo) == DialogResult.No)
				{
					return;
				}
				break;
			}
		}
		UpdateCaliber(oldCaliber, caliber);
	}

	protected void OnCaliberChecked(object sender, ItemCheckedEventArgs args)
	{
		if (m_fInitialized && !m_fPopulating && !m_CalibersListView.Populating)
		{
			cCaliber cCaliber2 = (cCaliber)args.Item.Tag;
			if (cCaliber2 != null)
			{
				cCaliber2.Checked = args.Item.Checked;
			}
			if (m_DataFiles.Preferences.HideUncheckedCalibers)
			{
				PopulateFirearmsListView();
				PopulateSuppliesListView();
				PopulateLoadDataCaliberCombo();
				PopulateBatchCaliberCombo();
			}
		}
	}

	protected void OnCaliberDoubleClicked(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			if (m_CalibersListView.SelectedItems.Count > 0)
			{
				m_DataFiles.Preferences.LastCaliberSelected = (cCaliber)m_CalibersListView.SelectedItems[0].Tag;
				_ = m_CalibersListView.SelectedItems[0];
			}
			OnEditCaliber(sender, args);
			UpdateButtons();
		}
	}

	protected void OnCaliberSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (m_CalibersListView.SelectedItems.Count > 0)
			{
				m_DataFiles.Preferences.LastCaliberSelected = (cCaliber)m_CalibersListView.SelectedItems[0].Tag;
			}
			UpdateButtons();
		}
	}

	protected void OnEditCaliber(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_CalibersListView.SelectedItems[0];
		if (listViewItem == null)
		{
			return;
		}
		cCaliber cCaliber2 = (cCaliber)listViewItem.Tag;
		if (cCaliber2 != null)
		{
			cCaliberForm cCaliberForm2 = new cCaliberForm(cCaliber2, m_DataFiles);
			if (cCaliberForm2.ShowDialog() == DialogResult.OK)
			{
				cCaliber caliber = cCaliberForm2.Caliber;
				m_DataFiles.Preferences.LastCaliber = cCaliberForm2.Caliber;
				UpdateCaliber(cCaliber2, caliber);
			}
			m_CalibersListView.Focus();
		}
	}

	protected void OnHideUncheckedCalibersClicked(object sender, EventArgs args)
	{
		HideUncheckedCalibersCheckBox.Checked = !HideUncheckedCalibersCheckBox.Checked;
		m_CalibersListView.HideUnchecked = HideUncheckedCalibersCheckBox.Checked;
		InitializeFirearmTab();
		InitializeSuppliesTab();
		InitializeLoadDataTab();
		InitializeBatchTab();
		InitializeAmmoTab();
		InitializeBallisticsTab();
		SetSupplyCount();
		SetCaliberCount();
	}

	protected void OnRemoveCaliber(object sender, EventArgs args)
	{
		cCaliber cCaliber2 = null;
		ListViewItem listViewItem = m_CalibersListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cCaliber2 = (cCaliber)listViewItem.Tag;
		}
		if (cCaliber2 == null)
		{
			m_CalibersListView.Focus();
			return;
		}
		string text = m_DataFiles.DeleteCaliber(cCaliber2, fCountOnly: true);
		if (text.Length > 0)
		{
			string text2 = $"This caliber, {cCaliber2.Name}, is used in\n\n";
			text2 += text;
			text2 += "\nThe above component(s) must be removed in order to remove this caliber.";
			MessageBox.Show(this, text2, "Caliber in Use", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			m_CalibersListView.Focus();
			return;
		}
		if (MessageBox.Show(this, "Are you sure you wish to remove this caliber?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			m_DataFiles.DeleteCaliber(cCaliber2);
			m_CalibersListView.Items.Remove(listViewItem);
			UpdateButtons();
		}
		SetCaliberCount();
		m_CalibersListView.Focus();
	}

	protected void OnViewCaliber(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_CalibersListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cCaliber cCaliber2 = (cCaliber)listViewItem.Tag;
			if (cCaliber2 != null)
			{
				Cursor = Cursors.WaitCursor;
				cCaliberForm cCaliberForm2 = new cCaliberForm(cCaliber2, m_DataFiles, fViewOnly: true);
				Cursor = Cursors.Default;
				cCaliberForm2.ShowDialog();
				m_CalibersListView.Focus();
			}
		}
	}

	public void PopulateCalibersListView()
	{
		m_fPopulating = true;
		m_CalibersListView.Populate();
		m_fPopulating = false;
		UpdateCaliberTabButtons();
	}

	public void PopulateCalibersListViewColumns()
	{
		m_CalibersListView.SetColumns();
		PopulateCalibersListView();
	}

	private void SetCaliberCount()
	{
		CaliberCountLabel.Text = $"{m_CalibersListView.HandgunCount:N0} Handgun,  {m_CalibersListView.RifleCount:N0} Rifle,  {m_CalibersListView.ShotgunCount:N0} Shotgun";
		if (m_DataFiles.Preferences.HideUncheckedCalibers)
		{
			CaliberCountLabel.Text += "    (All checked calibers are displayed)";
		}
		else
		{
			CaliberCountLabel.Text += "    (All calibers are displayed)";
		}
	}

	private void UpdateCaliber(cCaliber OldCaliber, cCaliber NewCaliber)
	{
		foreach (cCaliber caliber in m_DataFiles.CaliberList)
		{
			if (caliber.CompareTo(OldCaliber) == 0)
			{
				caliber.Copy(NewCaliber);
				m_CalibersListView.UpdateCaliber(caliber, fSelect: true);
				InitializeFirearmTab();
				InitializeSuppliesTab();
				InitializeLoadDataTab();
				InitializeBatchTab();
				InitializeBallisticsTab();
				return;
			}
		}
		AddCaliber(NewCaliber);
	}

	private void UpdateCaliberTabButtons()
	{
		EditCaliberButton.Enabled = m_CalibersListView.SelectedItems.Count > 0;
		ViewCaliberButton.Enabled = m_CalibersListView.SelectedItems.Count > 0;
		RemoveCaliberButton.Enabled = m_CalibersListView.SelectedItems.Count > 0;
	}

	private void VerifyUncheckedCaliber(cCaliber Caliber)
	{
		if (m_DataFiles.Preferences.HideUncheckedCalibers && !Caliber.Checked && MessageBox.Show("You are currently hiding unckecked calibers and do not have 'AutoCheck New Supplies and Calibers' turned on in Preferences.\n\n" + "Your new caliber will not appear on the caliber list unless it is checked.  Do you wish to check it now?", "Hidden Data Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
		{
			Caliber.Checked = true;
		}
	}

	private void AddAmmo(cAmmo Ammo)
	{
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
		{
			if (ammo.CompareTo(Ammo) == 0)
			{
				return;
			}
		}
		m_DataFiles.AmmoList.Add(Ammo);
		m_AmmoListView.AddAmmo(Ammo, fSelect: true);
		AddAmmoButton.Focus();
	}

	public void InitializeAmmoTab()
	{
		if (!m_fAmmoTabInitialized)
		{
			m_AmmoListView = new cAmmoListView(m_DataFiles);
			AmmoTab.Controls.Add(m_AmmoListView);
			AddAmmoButton.Click += OnAddAmmo;
			EditAmmoButton.Click += OnEditAmmo;
			ViewAmmoButton.Click += OnViewAmmo;
			RemoveAmmoButton.Click += OnRemoveAmmo;
			m_AmmoListView.ItemSelectionChanged += OnAmmoSelected;
			m_AmmoListView.DoubleClick += OnAmmoDoubleClicked;
			AmmunitionFirearmTypeCombo.SelectedIndexChanged += OnAmmoFirearmTypeChanged;
			AmmunitionCaliberCombo.SelectedIndexChanged += OnAmmoCaliberChanged;
			AmmunitionManufacturerCombo.SelectedIndexChanged += OnAmmoManufacturerChanged;
			AmmoPrintAllRadioButton.Click += OnAmmoPrintAllClicked;
			AmmoPrintCheckedRadioButton.Click += OnAmmoPrintCheckedClicked;
			AmmoNonZeroCheckBox.Click += OnAmmoNonZeroFilterClicked;
			AmmoMinStockCheckBox.Click += OnAmmoMinStockFilterClicked;
			AmmoFactoryCheckBox.Click += OnAmmoFactoryFilterClicked;
			AmmoFactoryReloadsCheckBox.Click += OnAmmoFactoryReloadsFilterClicked;
			AmmoMyReloadsCheckBox.Click += OnAmmoMyReloadsFilterClicked;
			AmmoListPrintButton.Click += OnPrintAmmoListClicked;
			AmmoShowCostPerBoxCheckBox.Click += OnAmmoShowCostPerBoxClicked;
			AmmoPrintAllRadioButton.Checked = m_DataFiles.Preferences.AmmoPrintAll;
			AmmoPrintCheckedRadioButton.Checked = m_DataFiles.Preferences.AmmoPrintChecked;
			AmmoFactoryCheckBox.Checked = m_DataFiles.Preferences.AmmoFactoryFilter;
			AmmoFactoryReloadsCheckBox.Checked = m_DataFiles.Preferences.AmmoFactoryReloadFilter;
			AmmoMyReloadsCheckBox.Checked = m_DataFiles.Preferences.AmmoMyReloadFilter;
			AmmoNonZeroCheckBox.Checked = m_DataFiles.Preferences.AmmoNonZeroFilter;
			AmmoMinStockCheckBox.Checked = m_DataFiles.Preferences.AmmoMinStockFilter;
			EditAmmoInventoryButton.Click += OnEditInventoryActivity;
			ViewAmmoInventoryButton.Click += OnViewInventoryActivity;
			AmmoCostAnalysisButton.Click += OnPrintCostAnalysisClicked;
			m_AmmoListView.ItemChecked += OnAmmoItemChecked;
			InitializeAmmoBulkControls();
			PruneReloads();
			m_fAmmoTabInitialized = true;
		}
		AmmunitionFirearmTypeCombo.Value = m_DataFiles.Preferences.LastAmmoFirearmType;
		m_AmmoListView.FirearmType = AmmunitionFirearmTypeCombo.Value;
		AmmunitionCaliberCombo.SelectedIndex = 0;
		AmmunitionManufacturerCombo.SelectedIndex = 0;
		AmmoNonZeroCheckBox.Visible = m_DataFiles.Preferences.TrackInventory;
		AmmoNonZeroCheckBox.Checked = m_DataFiles.Preferences.AmmoNonZeroFilter;
		AmmoMinStockCheckBox.Visible = m_DataFiles.Preferences.TrackInventory;
		AmmoMinStockCheckBox.Checked = m_DataFiles.Preferences.AmmoMinStockFilter;
		AmmoShowCostPerBoxCheckBox.Visible = m_DataFiles.Preferences.TrackInventory;
		AmmoShowCostPerBoxCheckBox.Checked = m_DataFiles.Preferences.AmmoShowCostPerBox;
		AmmoInventoryGroup.Visible = m_DataFiles.Preferences.TrackInventory;
		PopulateAmmoCaliberCombo();
		PopulateAmmoListViewColumns();
		UpdateAmmoTabButtons();
	}

	protected void OnAddAmmo(object sender, EventArgs args)
	{
		Cursor = Cursors.WaitCursor;
		cAmmoForm cAmmoForm2 = new cAmmoForm(null, m_DataFiles);
		Cursor = Cursors.Default;
		if (cAmmoForm2.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		cAmmo ammo = cAmmoForm2.Ammo;
		m_DataFiles.Preferences.LastAmmo = cAmmoForm2.Ammo;
		m_AmmoListView.Focus();
		foreach (cAmmo ammo2 in m_DataFiles.AmmoList)
		{
			if (ammo2.CompareTo(ammo) == 0)
			{
				return;
			}
		}
		AddAmmo(ammo);
	}

	protected void OnAmmoCaliberChanged(object sender, EventArgs args)
	{
		if (!m_fAmmoPopulating)
		{
			PopulateAmmoManufacturerCombo();
			UpdateAmmoTabButtons();
		}
	}

	protected void OnAmmoFirearmTypeChanged(object sender, EventArgs args)
	{
		if (!m_fAmmoPopulating)
		{
			m_AmmoListView.FirearmType = AmmunitionFirearmTypeCombo.Value;
			PopulateAmmoCaliberCombo();
			m_DataFiles.Preferences.LastAmmoFirearmType = AmmunitionFirearmTypeCombo.Value;
			UpdateAmmoTabButtons();
		}
	}

	protected void OnAmmoItemChecked(object sender, ItemCheckedEventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cAmmo cAmmo2 = (cAmmo)args.Item.Tag;
			if (cAmmo2 != null)
			{
				cAmmo2.Checked = args.Item.Checked;
			}
			UpdateAmmoTabButtons();
		}
	}

	protected void OnAmmoManufacturerChanged(object sender, EventArgs args)
	{
		if (!m_fAmmoPopulating)
		{
			PopulateAmmoListView();
		}
	}

	protected void OnAmmoPrintAllClicked(object sender, EventArgs args)
	{
		AmmoPrintAllRadioButton.Checked = !AmmoPrintAllRadioButton.Checked;
		AmmoPrintCheckedRadioButton.Checked = !AmmoPrintAllRadioButton.Checked;
		m_DataFiles.Preferences.AmmoPrintAll = AmmoPrintAllRadioButton.Checked;
		m_DataFiles.Preferences.AmmoPrintChecked = AmmoPrintCheckedRadioButton.Checked;
		UpdateAmmoTabButtons();
	}

	protected void OnAmmoMinStockFilterClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.AmmoMinStockFilter = AmmoMinStockCheckBox.Checked;
		PopulateAmmoListView();
	}

	protected void OnAmmoPrintCheckedClicked(object sender, EventArgs args)
	{
		AmmoPrintCheckedRadioButton.Checked = !AmmoPrintCheckedRadioButton.Checked;
		AmmoPrintAllRadioButton.Checked = !AmmoPrintCheckedRadioButton.Checked;
		m_DataFiles.Preferences.AmmoPrintAll = AmmoPrintAllRadioButton.Checked;
		m_DataFiles.Preferences.AmmoPrintChecked = AmmoPrintCheckedRadioButton.Checked;
		UpdateAmmoTabButtons();
	}

	protected void OnAmmoFactoryFilterClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.AmmoFactoryFilter = AmmoFactoryCheckBox.Checked;
		PopulateAmmoListView();
	}

	protected void OnAmmoFactoryReloadsFilterClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.AmmoFactoryReloadFilter = AmmoFactoryReloadsCheckBox.Checked;
		PopulateAmmoListView();
	}

	protected void OnAmmoNonZeroFilterClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.AmmoNonZeroFilter = AmmoNonZeroCheckBox.Checked;
		PopulateAmmoListView();
	}

	protected void OnAmmoDoubleClicked(object sender, EventArgs args)
	{
		try
		{
			m_DataFiles.Preferences.LastAmmoSelected = (cAmmo)(sender as ListView).SelectedItems[0].Tag;
		}
		catch
		{
		}
		OnEditAmmo(sender, args);
		UpdateButtons();
	}

	protected void OnAmmoMyReloadsFilterClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.AmmoMyReloadFilter = AmmoMyReloadsCheckBox.Checked;
		PopulateAmmoManufacturerCombo();
		UpdateAmmoTabButtons();
	}

	protected void OnAmmoSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_AmmoListView.Populating)
		{
			if ((sender as cAmmoListView).SelectedItems.Count > 0)
			{
				m_DataFiles.Preferences.LastAmmoSelected = (cAmmo)(sender as ListView).SelectedItems[0].Tag;
			}
			UpdateAmmoTabButtons();
		}
	}

	protected void OnAmmoShowCostPerBoxClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.AmmoShowCostPerBox = AmmoShowCostPerBoxCheckBox.Checked;
		PopulateAmmoListView();
	}

	protected void OnEditAmmo(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_AmmoListView.SelectedItems[0];
		if (listViewItem == null)
		{
			return;
		}
		cAmmo cAmmo2 = (cAmmo)listViewItem.Tag;
		if (cAmmo2 != null)
		{
			Cursor = Cursors.WaitCursor;
			cAmmoForm cAmmoForm2 = new cAmmoForm(cAmmo2, m_DataFiles);
			Cursor = Cursors.Default;
			if (cAmmoForm2.ShowDialog() == DialogResult.OK)
			{
				cAmmo ammo = cAmmoForm2.Ammo;
				m_DataFiles.Preferences.LastAmmo = cAmmoForm2.Ammo;
				UpdateAmmo(cAmmo2, ammo);
				UpdateAmmoTabButtons();
			}
			m_AmmoListView.Focus();
		}
	}

	protected void OnPrintAmmoListClicked(object sender, EventArgs args)
	{
		new cAmmoListPreviewDialog(m_DataFiles, m_AmmoListView).ShowDialog();
	}

	protected void OnRemoveAmmo(object sender, EventArgs args)
	{
		cAmmo cAmmo2 = null;
		ListViewItem listViewItem = m_AmmoListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cAmmo2 = (cAmmo)listViewItem.Tag;
		}
		if (cAmmo2 == null)
		{
			m_AmmoListView.Focus();
			return;
		}
		if (MessageBox.Show(this, "Are you sure you wish to remove this ammo?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			m_DataFiles.DeleteAmmo(cAmmo2);
			m_AmmoListView.Items.Remove(listViewItem);
		}
		UpdateButtons();
		m_AmmoListView.Focus();
	}

	protected void OnViewAmmo(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_AmmoListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cAmmo cAmmo2 = (cAmmo)listViewItem.Tag;
			if (cAmmo2 != null)
			{
				Cursor = Cursors.WaitCursor;
				cAmmoForm cAmmoForm2 = new cAmmoForm(cAmmo2, m_DataFiles, fViewOnly: true);
				Cursor = Cursors.Default;
				cAmmoForm2.ShowDialog();
				m_AmmoListView.Focus();
			}
		}
	}

	public void PopulateAmmoCaliberCombo()
	{
		List<cCaliber> list = new List<cCaliber>();
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
		{
			cCaliber.CurrentFirearmType = ammo.FirearmType;
			if (list.IndexOf(ammo.Caliber) < 0 && AmmunitionFirearmTypeCombo.Value == ammo.FirearmType)
			{
				list.Add(ammo.Caliber);
			}
		}
		m_fAmmoPopulating = true;
		AmmunitionCaliberCombo.Items.Clear();
		AmmunitionCaliberCombo.Items.Add("Any Caliber");
		list.Sort();
		foreach (cCaliber item in list)
		{
			AmmunitionCaliberCombo.Items.Add(item);
		}
		AmmunitionCaliberCombo.SelectedIndex = 0;
		m_fAmmoPopulating = false;
		PopulateAmmoManufacturerCombo();
	}

	public void PopulateAmmoListView()
	{
		m_fAmmoPopulating = true;
		m_AmmoListView.Caliber = ((AmmunitionCaliberCombo.SelectedIndex > 0) ? ((cCaliber)AmmunitionCaliberCombo.SelectedItem) : null);
		m_AmmoListView.Manufacturer = ((AmmunitionManufacturerCombo.SelectedIndex > 0) ? ((cManufacturer)AmmunitionManufacturerCombo.SelectedItem) : null);
		m_AmmoListView.Populate();
		m_fAmmoPopulating = false;
		UpdateAmmoTabButtons();
	}

	public void PopulateAmmoListViewColumns()
	{
		m_AmmoListView.PopulateColumns();
		PopulateAmmoListView();
	}

	public void PopulateAmmoManufacturerCombo()
	{
		List<cManufacturer> list = new List<cManufacturer>();
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
		{
			if (ammo.BatchID != 0 && !AmmoMyReloadsCheckBox.Checked)
			{
				continue;
			}
			cCaliber.CurrentFirearmType = ammo.FirearmType;
			if (list.IndexOf(ammo.Manufacturer) < 0 && AmmunitionFirearmTypeCombo.Value == ammo.FirearmType)
			{
				cCaliber cCaliber2 = null;
				if (AmmunitionCaliberCombo.SelectedIndex > 0)
				{
					cCaliber2 = (cCaliber)AmmunitionCaliberCombo.SelectedItem;
				}
				if (cCaliber2 == null || ammo.Caliber.CompareTo(cCaliber2) == 0)
				{
					list.Add(ammo.Manufacturer);
				}
			}
		}
		m_fAmmoPopulating = true;
		AmmunitionManufacturerCombo.Items.Clear();
		AmmunitionManufacturerCombo.Items.Add("Any Manufacturer");
		list.Sort();
		foreach (cManufacturer item in list)
		{
			AmmunitionManufacturerCombo.Items.Add(item);
		}
		AmmunitionManufacturerCombo.SelectedIndex = 0;
		m_fAmmoPopulating = false;
		PopulateAmmoListView();
	}

	private void PruneReloads()
	{
		if (m_DataFiles.Preferences.KeepZeroAmmoIndefinitely)
		{
			return;
		}
		bool flag = true;
		while (flag)
		{
			flag = false;
			foreach (cAmmo ammo in m_DataFiles.AmmoList)
			{
				if (ammo.Archived || (!ammo.Reload && ammo.BatchID == 0) || m_DataFiles.SupplyQuantity(ammo) != 0.0)
				{
					continue;
				}
				bool flag2 = false;
				foreach (cTransaction transaction in ammo.TransactionList)
				{
					if ((DateTime.Today - transaction.Date).Days <= m_DataFiles.Preferences.ReloadKeepDays)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					m_DataFiles.AmmoList.Remove(ammo);
					flag = true;
					break;
				}
			}
		}
	}

	private void UpdateAmmo(cAmmo OldAmmo, cAmmo NewAmmo)
	{
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
		{
			if (ammo.CompareTo(OldAmmo) == 0)
			{
				ammo.Copy(NewAmmo);
				ammo.RecalculateInventory(m_DataFiles);
				m_AmmoListView.UpdateAmmo(OldAmmo, ammo, fSelect: true);
				return;
			}
		}
		AddAmmo(NewAmmo);
	}

	public void UpdateAmmoTabButtons()
	{
		if (m_AmmoListView.CheckedItems.Count == 0)
		{
			AmmoPrintCheckedRadioButton.Checked = false;
			AmmoPrintAllRadioButton.Checked = true;
			AmmoPrintCheckedRadioButton.Enabled = false;
			m_DataFiles.Preferences.AmmoPrintAll = true;
			m_DataFiles.Preferences.AmmoPrintChecked = false;
		}
		else
		{
			AmmoPrintCheckedRadioButton.Enabled = true;
		}
		if (m_AmmoListView.Items.Count == 0)
		{
			AmmoListPrintButton.Enabled = false;
			NoAmmoListLabel.Visible = true;
		}
		else
		{
			AmmoListPrintButton.Enabled = true;
			NoAmmoListLabel.Visible = false;
		}
		if (m_AmmoListView.SelectedItems.Count > 0)
		{
			cAmmo cAmmo2 = (cAmmo)m_AmmoListView.SelectedItems[0].Tag;
			EditAmmoButton.Enabled = cAmmo2.Manufacturer != null && cAmmo2.BatchID == 0;
			ViewAmmoButton.Enabled = true;
			RemoveAmmoButton.Enabled = cAmmo2.Manufacturer != null && (cAmmo2.BatchID == 0 || (m_DataFiles.Preferences.TrackInventory && m_DataFiles.SupplyQuantity(cAmmo2) == 0.0));
		}
		else
		{
			EditAmmoButton.Enabled = false;
			ViewAmmoButton.Enabled = false;
			RemoveAmmoButton.Enabled = false;
		}
	}

	private void AddFirearm(cFirearm Firearm)
	{
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			if (firearm.CompareTo(Firearm) == 0)
			{
				return;
			}
		}
		m_DataFiles.FirearmList.Add(Firearm);
		m_FirearmsListView.AddFirearm(Firearm, fSelect: true);
		AddFirearmButton.Focus();
	}

	private void AddFirearmAccessory(cGear Gear)
	{
		foreach (cGear gear in m_DataFiles.GearList)
		{
			if (gear.CompareTo(Gear) == 0)
			{
				return;
			}
		}
		m_DataFiles.GearList.Add(Gear);
		m_FirearmAccessoriesListView.AddFirearmAccessory(Gear);
		AddFirearmButton.Focus();
	}

	public void InitializeFirearmTab()
	{
		if (!m_fFirearmTabInitialized)
		{
			m_FirearmsListView = new cFirearmListView(m_DataFiles);
			FirearmsGroupBox.Controls.Add(m_FirearmsListView);
			m_FirearmAccessoriesListView = new cFirearmAccessoryListView(m_DataFiles);
			FirearmAccessoriesGroupBox.Controls.Add(m_FirearmAccessoriesListView);
			AddFirearmButton.Click += OnAddFirearm;
			EditFirearmButton.Click += OnEditFirearm;
			ViewFirearmButton.Click += OnViewFirearm;
			RemoveFirearmButton.Click += OnRemoveFirearm;
			AddFirearmAccessoryButton.Click += OnAddFirearmAccessory;
			EditFirearmAccessoryButton.Click += OnEditFirearmAccessory;
			ViewFirearmAccessoryButton.Click += OnViewFirearmAccessory;
			RemoveFirearmAccessoryButton.Click += OnRemoveFirearmAccessory;
			FirearmPrintButton.Click += OnFirearmPrintClicked;
			FirearmPrintAllRadioButton.Click += OnFirearmPrintAllClicked;
			FirearmPrintCheckedRadioButton.Click += OnFirearmPrintCheckedClicked;
			FirearmPrintDetailCheckBox.Click += OnFirearmPrintDetailClicked;
			FirearmPrintSpecsCheckBox.Click += OnFirearmPrintSpecsClicked;
			m_FirearmsListView.SelectedIndexChanged += OnFirearmSelected;
			m_FirearmsListView.DoubleClick += OnFirearmDoubleClicked;
			m_FirearmsListView.ItemChecked += OnFirearmChecked;
			m_FirearmAccessoriesListView.SelectedIndexChanged += OnFirearmAccessorySelected;
			m_FirearmAccessoriesListView.DoubleClick += OnFirearmAccessoryDoubleClicked;
			FirearmAccessoriesShowAllCheckBox.Click += OnFirearmAccessoriesShowAllClicked;
			FirearmAccessoriesShowGroupsCheckBox.Click += OnFirearmAccessoriesShowGroupsClicked;
			FirearmAccessoryAttachButton.Click += OnFirearmAccessoryAttachClicked;
			FirearmAccessoriesPrintButton.Click += OnFirearmAccessoriesPrintClicked;
			FirearmsScopeFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsLaserFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsRedDotFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsMagnifierFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsLightFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsTriggerFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsFurnitureFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsBipodFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsPartsFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsOtherFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsMagazineFilterCheckBox.Click += OnFirearmFilterClicked;
			FirearmsSuppressorFilterCheckBox.Click += OnFirearmFilterClicked;
			m_fFirearmTabInitialized = true;
		}
		FirearmPrintAllRadioButton.Checked = m_DataFiles.Preferences.FirearmPrintAll;
		FirearmPrintCheckedRadioButton.Checked = !m_DataFiles.Preferences.FirearmPrintAll;
		FirearmPrintDetailCheckBox.Checked = m_DataFiles.Preferences.FirearmPrintDetail;
		FirearmPrintSpecsCheckBox.Checked = m_DataFiles.Preferences.FirearmPrintSpecs;
		if (FirearmCostDetailsGroupBox.Text.IndexOf(m_DataFiles.Preferences.Currency) < 0)
		{
			FirearmCostDetailsGroupBox.Text = $"{FirearmCostDetailsGroupBox.Text} ({m_DataFiles.Preferences.Currency})";
		}
		if (FirearmCollectionGroupBox.Text.IndexOf(m_DataFiles.Preferences.Currency) < 0)
		{
			FirearmCollectionGroupBox.Text = $"{FirearmCollectionGroupBox.Text} ({m_DataFiles.Preferences.Currency})";
		}
		if (FirearmAccessoriesCostDetailsGroupBox.Text.IndexOf(m_DataFiles.Preferences.Currency) < 0)
		{
			FirearmAccessoriesCostDetailsGroupBox.Text = $"{FirearmAccessoriesCostDetailsGroupBox.Text} ({m_DataFiles.Preferences.Currency})";
		}
		FirearmAccessoriesShowAllCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryShowAll;
		FirearmAccessoriesShowGroupsCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryShowGroups;
		FirearmsScopeFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryScopeFilter;
		FirearmsLaserFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryLaserFilter;
		FirearmsRedDotFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryRedDotFilter;
		FirearmsMagnifierFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryMagnifierFilter;
		FirearmsLightFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryLightFilter;
		FirearmsTriggerFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryTriggerFilter;
		FirearmsFurnitureFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryFurnitureFilter;
		FirearmsBipodFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryBipodFilter;
		FirearmsPartsFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryPartsFilter;
		FirearmsMagazineFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryMagazineFilter;
		FirearmsSuppressorFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessorySuppressorFilter;
		FirearmsOtherFilterCheckBox.Checked = m_DataFiles.Preferences.FirearmAccessoryOtherFilter;
		cFirearm cFirearm2 = null;
		if (m_FirearmsListView.SelectedItems.Count > 0 && !FirearmAccessoriesShowAllCheckBox.Checked)
		{
			cFirearm2 = (cFirearm)m_FirearmsListView.SelectedItems[0].Tag;
		}
		m_FirearmAccessoriesListView.Firearm = cFirearm2;
		m_FirearmAccessoriesListView.ShowGroups = m_DataFiles.Preferences.FirearmAccessoryShowGroups;
		SetAccessoriesGroupText(cFirearm2);
		SetFirearmAttachButton();
		SetFirearmCostDetails();
		UpdateFirearmTabButtons();
	}

	protected void OnAddFirearm(object sender, EventArgs args)
	{
		Cursor = Cursors.WaitCursor;
		cFirearmForm cFirearmForm2 = new cFirearmForm(null, m_DataFiles);
		Cursor = Cursors.Default;
		if (cFirearmForm2.ShowDialog() == DialogResult.OK)
		{
			cFirearm firearm = cFirearmForm2.Firearm;
			m_DataFiles.Preferences.LastFirearm = cFirearmForm2.Firearm;
			m_FirearmsListView.Focus();
			foreach (cFirearm firearm2 in m_DataFiles.FirearmList)
			{
				if (firearm2.CompareTo(firearm) == 0)
				{
					return;
				}
			}
			AddFirearm(firearm);
		}
		UpdateFirearmTabButtons();
	}

	protected void OnAddFirearmAccessory(object sender, EventArgs args)
	{
		cFirearmAccessoryForm cFirearmAccessoryForm2 = new cFirearmAccessoryForm(null, m_DataFiles);
		if (cFirearmAccessoryForm2.ShowDialog() == DialogResult.OK)
		{
			cGear gear = cFirearmAccessoryForm2.Gear;
			foreach (cGear gear2 in m_DataFiles.GearList)
			{
				if (gear2.CompareTo(gear) == 0)
				{
					return;
				}
			}
			if (m_FirearmsListView.SelectedItems.Count > 0 && MessageBox.Show("Attach this part or accessory to the selected firearm?", "Attachment Verification", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
			{
				gear.Parent = (cFirearm)m_FirearmsListView.SelectedItems[0].Tag;
			}
			AddFirearmAccessory(gear);
		}
		UpdateFirearmTabButtons();
	}

	protected void OnEditFirearm(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_FirearmsListView.SelectedItems[0];
		if (listViewItem == null)
		{
			return;
		}
		cFirearm cFirearm2 = (cFirearm)listViewItem.Tag;
		if (cFirearm2 != null)
		{
			Cursor = Cursors.WaitCursor;
			cFirearmForm cFirearmForm2 = new cFirearmForm(cFirearm2, m_DataFiles);
			Cursor = Cursors.Default;
			if (cFirearmForm2.ShowDialog() == DialogResult.OK)
			{
				cFirearm firearm = cFirearmForm2.Firearm;
				m_DataFiles.Preferences.LastFirearm = cFirearmForm2.Firearm;
				UpdateFirearm(cFirearm2, firearm);
			}
			UpdateFirearmTabButtons();
			m_FirearmsListView.Focus();
		}
	}

	protected void OnEditFirearmAccessory(object sender, EventArgs args)
	{
		if (m_FirearmAccessoriesListView.SelectedItems.Count == 0)
		{
			return;
		}
		ListViewItem listViewItem = m_FirearmAccessoriesListView.SelectedItems[0];
		if (listViewItem == null)
		{
			return;
		}
		cGear cGear2 = (cGear)listViewItem.Tag;
		if (cGear2 != null)
		{
			cFirearmAccessoryForm cFirearmAccessoryForm2 = new cFirearmAccessoryForm(cGear2, m_DataFiles);
			if (cFirearmAccessoryForm2.ShowDialog() == DialogResult.OK)
			{
				cGear gear = cFirearmAccessoryForm2.Gear;
				UpdateFirearmAccessory(cGear2, gear);
			}
			UpdateFirearmTabButtons();
		}
	}

	protected void OnFirearmAccessoriesPrintClicked(object sender, EventArgs args)
	{
		cGearList cGearList2 = new cGearList();
		cFirearm firearm = null;
		if (!FirearmAccessoriesShowAllCheckBox.Checked && m_FirearmsListView.SelectedItems.Count > 0)
		{
			firearm = (cFirearm)m_FirearmsListView.SelectedItems[0].Tag;
		}
		foreach (ListViewItem item in m_FirearmAccessoriesListView.Items)
		{
			cGear cGear2 = (cGear)item.Tag;
			if (cGear2 != null)
			{
				cGearList2.Add(cGear2);
			}
		}
		cFirearmAccessoryListPreviewDialog cFirearmAccessoryListPreviewDialog2 = new cFirearmAccessoryListPreviewDialog(m_DataFiles, fDrawHeader: true, FirearmAccessoriesShowGroupsCheckBox.Checked);
		cFirearmAccessoryListPreviewDialog.Firearm = firearm;
		cFirearmAccessoryListPreviewDialog.GearList = cGearList2;
		cFirearmAccessoryListPreviewDialog2.ShowDialog();
	}

	protected void OnFirearmAccessoriesShowAllClicked(object sender, EventArgs args)
	{
		cFirearm cFirearm2 = null;
		if (!FirearmAccessoriesShowAllCheckBox.Checked && m_FirearmsListView.SelectedItems.Count > 0)
		{
			cFirearm2 = (cFirearm)m_FirearmsListView.SelectedItems[0].Tag;
		}
		m_FirearmAccessoriesListView.Firearm = cFirearm2;
		m_DataFiles.Preferences.FirearmAccessoryShowAll = FirearmAccessoriesShowAllCheckBox.Checked;
		SetAccessoriesGroupText(cFirearm2);
		SetFirearmAccessoriesCostDetails();
		UpdateFirearmTabButtons();
	}

	protected void OnFirearmAccessoriesShowGroupsClicked(object sender, EventArgs args)
	{
		m_FirearmAccessoriesListView.ShowGroups = FirearmAccessoriesShowGroupsCheckBox.Checked;
		m_FirearmAccessoriesListView.Populate();
		SetFirearmAttachButton();
		SetFirearmAccessoriesCostDetails();
		m_DataFiles.Preferences.FirearmAccessoryShowGroups = FirearmAccessoriesShowGroupsCheckBox.Checked;
		UpdateFirearmTabButtons();
	}

	protected void OnFirearmAccessoryAttachClicked(object sender, EventArgs args)
	{
		cFirearm cFirearm2 = null;
		if (m_FirearmsListView.SelectedItems.Count > 0)
		{
			cFirearm2 = (cFirearm)m_FirearmsListView.SelectedItems[0].Tag;
		}
		if (m_FirearmAccessoriesListView.SelectedItems.Count > 0)
		{
			cGear cGear2 = (cGear)m_FirearmAccessoriesListView.SelectedItems[0].Tag;
			if (cGear2.Parent != null)
			{
				cGear2.Parent = null;
			}
			else
			{
				cGear2.Parent = cFirearm2;
			}
			if (FirearmAccessoriesShowAllCheckBox.Checked)
			{
				m_FirearmAccessoriesListView.UpdateFirearmAccessory(cGear2, fSelect: true);
			}
			else
			{
				m_FirearmAccessoriesListView.Populate();
			}
			SetFirearmAccessoriesCostDetails();
		}
		UpdateFirearmTabButtons();
	}

	protected void OnFirearmAccessorySelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_FirearmAccessoriesListView.Populating)
		{
			cGear cGear2 = null;
			if (m_FirearmAccessoriesListView.SelectedItems.Count > 0)
			{
				cGear2 = (cGear)m_FirearmAccessoriesListView.SelectedItems[0].Tag;
				m_DataFiles.Preferences.LastFirearmAccessorySelected = cGear2;
			}
			UpdateFirearmTabButtons();
		}
	}

	protected void OnFirearmChecked(object sender, ItemCheckedEventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(args.Item.Tag as cFirearm).Checked = args.Item.Checked;
			UpdateFirearmTabButtons();
		}
	}

	protected void OnFirearmDoubleClicked(object sender, EventArgs args)
	{
		if (m_FirearmsListView.SelectedItems.Count > 0)
		{
			m_DataFiles.Preferences.LastFirearmSelected = (cFirearm)(sender as ListView).SelectedItems[0].Tag;
			OnEditFirearm(sender, args);
		}
		UpdateFirearmTabButtons();
	}

	protected void OnFirearmAccessoryDoubleClicked(object sender, EventArgs args)
	{
		if (m_FirearmAccessoriesListView.SelectedItems.Count > 0)
		{
			OnEditFirearmAccessory(sender, args);
		}
		UpdateFirearmTabButtons();
	}

	protected void OnFirearmPrintAllClicked(object sender, EventArgs args)
	{
		FirearmPrintAllRadioButton.Checked = !FirearmPrintAllRadioButton.Checked;
		FirearmPrintCheckedRadioButton.Checked = !FirearmPrintAllRadioButton.Checked;
		m_DataFiles.Preferences.FirearmPrintAll = FirearmPrintAllRadioButton.Checked;
		UpdateFirearmTabButtons();
	}

	protected void OnFirearmPrintCheckedClicked(object sender, EventArgs args)
	{
		FirearmPrintCheckedRadioButton.Checked = !FirearmPrintCheckedRadioButton.Checked;
		FirearmPrintAllRadioButton.Checked = !FirearmPrintCheckedRadioButton.Checked;
		m_DataFiles.Preferences.FirearmPrintAll = FirearmPrintAllRadioButton.Checked;
		UpdateFirearmTabButtons();
	}

	protected void OnFirearmPrintClicked(object sender, EventArgs args)
	{
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			firearm.Printed = false;
		}
		cFirearmAccessoryListPreviewDialog.DrawGroups = false;
		if (!FirearmPrintDetailCheckBox.Checked)
		{
			new cFirearmListPreviewDialog(m_DataFiles).ShowDialog();
		}
		else
		{
			new cFirearmDetailPreviewDialog(m_DataFiles).ShowDialog();
		}
	}

	protected void OnFirearmPrintDetailClicked(object sender, EventArgs args)
	{
		FirearmPrintDetailCheckBox.Checked = !FirearmPrintDetailCheckBox.Checked;
		m_DataFiles.Preferences.FirearmPrintDetail = FirearmPrintDetailCheckBox.Checked;
		UpdateFirearmTabButtons();
	}

	protected void OnFirearmPrintSpecsClicked(object sender, EventArgs args)
	{
		FirearmPrintSpecsCheckBox.Checked = !FirearmPrintSpecsCheckBox.Checked;
		m_DataFiles.Preferences.FirearmPrintSpecs = FirearmPrintSpecsCheckBox.Checked;
		UpdateFirearmTabButtons();
	}

	protected void OnFirearmFilterClicked(object sender, EventArgs args)
	{
		switch ((sender as CheckBox).Name)
		{
		case "FirearmsScopeFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Scope, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryScopeFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsLaserFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Laser, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryLaserFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsRedDotFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.RedDot, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryRedDotFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsMagnifierFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Magnifier, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryMagnifierFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsLightFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Light, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryLightFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsTriggerFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Trigger, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryTriggerFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsFurnitureFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Furniture, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryFurnitureFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsBipodFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Bipod, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryBipodFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsMagazineFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Magazine, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryMagazineFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsSupressorFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Suppressor, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessorySuppressorFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsPartsFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Parts, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryPartsFilter = (sender as CheckBox).Checked;
			break;
		case "FirearmsOtherFilterCheckBox":
			m_FirearmAccessoriesListView.Filter(cGear.eGearTypes.Misc, (sender as CheckBox).Checked);
			m_DataFiles.Preferences.FirearmAccessoryOtherFilter = (sender as CheckBox).Checked;
			break;
		}
		SetFirearmAccessoriesCostDetails();
		UpdateFirearmTabButtons();
	}

	protected void OnFirearmSelected(object sender, EventArgs args)
	{
		if (!m_fInitialized || m_FirearmsListView.Populating)
		{
			return;
		}
		if (sm_fSkip)
		{
			sm_fSkip = false;
			return;
		}
		sm_fSkip = true;
		cFirearm cFirearm2 = null;
		if (m_FirearmsListView.SelectedItems.Count > 0)
		{
			cFirearm2 = (cFirearm)m_FirearmsListView.SelectedItems[0].Tag;
			m_DataFiles.Preferences.LastFirearmSelected = cFirearm2;
			m_FirearmAccessoriesListView.Firearm = ((!FirearmAccessoriesShowAllCheckBox.Checked) ? cFirearm2 : null);
		}
		else
		{
			m_FirearmAccessoriesListView.Firearm = null;
		}
		SetAccessoriesGroupText(m_FirearmAccessoriesListView.Firearm);
		UpdateFirearmTabButtons();
	}

	protected void OnRemoveFirearm(object sender, EventArgs args)
	{
		cFirearm cFirearm2 = null;
		ListViewItem listViewItem = m_FirearmsListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cFirearm2 = (cFirearm)listViewItem.Tag;
		}
		if (cFirearm2 == null)
		{
			m_FirearmsListView.Focus();
			return;
		}
		string text = m_DataFiles.DeleteFirearm(cFirearm2, fCountOnly: true);
		if (text.Length > 0)
		{
			string text2 = $"This firearm, {cFirearm2.ToString()}, is used in\n\n";
			text2 += text;
			text2 += "\nThe above component(s) must be removed in order to remove this firearm.";
			MessageBox.Show(this, text2, "Firearm in Use", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			m_FirearmsListView.Focus();
			return;
		}
		if (MessageBox.Show(this, "Are you sure you wish to remove this firearm?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			m_DataFiles.DeleteFirearm(cFirearm2);
			m_FirearmsListView.Items.Remove(listViewItem);
		}
		UpdateFirearmTabButtons();
		m_FirearmsListView.Focus();
	}

	protected void OnRemoveFirearmAccessory(object sender, EventArgs args)
	{
		if (m_FirearmAccessoriesListView.SelectedItems.Count == 0)
		{
			return;
		}
		cGear cGear2 = null;
		ListViewItem listViewItem = m_FirearmAccessoriesListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cGear2 = (cGear)listViewItem.Tag;
		}
		if (cGear2 != null && cGear2.Parent == null)
		{
			string text = $"Are you sure you wish to remove this {cGear.GearTypeString(cGear2.GearType)}?";
			if (MessageBox.Show(this, text, "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
			{
				m_DataFiles.DeleteFirearmAccessory(cGear2);
				m_FirearmAccessoriesListView.Items.Remove(listViewItem);
			}
			UpdateFirearmTabButtons();
			m_FirearmsListView.Focus();
		}
	}

	protected void OnViewFirearm(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_FirearmsListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cFirearm cFirearm2 = (cFirearm)listViewItem.Tag;
			if (cFirearm2 != null)
			{
				Cursor = Cursors.WaitCursor;
				cFirearmForm cFirearmForm2 = new cFirearmForm(cFirearm2, m_DataFiles, fViewOnly: true);
				Cursor = Cursors.Default;
				cFirearmForm2.ShowDialog();
				m_FirearmsListView.Focus();
			}
		}
	}

	protected void OnViewFirearmAccessory(object sender, EventArgs args)
	{
		if (m_FirearmAccessoriesListView.SelectedItems.Count == 0)
		{
			return;
		}
		ListViewItem listViewItem = m_FirearmAccessoriesListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cGear cGear2 = (cGear)listViewItem.Tag;
			if (cGear2 != null)
			{
				new cFirearmAccessoryForm(cGear2, m_DataFiles, fViewOnly: true).ShowDialog();
			}
		}
	}

	public void PopulateFirearmsListView()
	{
		m_FirearmsListView.Populate();
		UpdateFirearmTabButtons();
	}

	public void SetAccessoriesGroupText(cFirearm Firearm)
	{
		string text = "Parts && Accessories";
		if (Firearm != null)
		{
			text += " for ";
			string text2 = Firearm.ToString();
			text2 = text2.Replace("&", "&&");
			text += text2;
		}
		else
		{
			text = "All " + text;
		}
		FirearmAccessoriesGroupBox.Text = text;
	}

	public void SetFirearmAttachButton()
	{
		string text = "Attach";
		FirearmAccessoryAttachButton.Enabled = false;
		cGear cGear2 = null;
		if (m_FirearmAccessoriesListView.SelectedItems.Count > 0)
		{
			cGear2 = (cGear)m_FirearmAccessoriesListView.SelectedItems[0].Tag;
			if (cGear2 != null)
			{
				if (cGear2.Parent != null)
				{
					text = "Detach";
					FirearmAccessoryAttachButton.Enabled = true;
					RemoveFirearmAccessoryButton.Enabled = false;
				}
				else
				{
					text = "Attach";
					FirearmAccessoryAttachButton.Enabled = m_FirearmsListView.SelectedItems.Count > 0;
				}
			}
		}
		FirearmAccessoryAttachButton.Text = text;
	}

	public void SetFirearmCostDetails()
	{
		cFirearm cFirearm2 = null;
		if (m_FirearmsListView.SelectedItems.Count > 0)
		{
			cFirearm2 = (cFirearm)m_FirearmsListView.SelectedItems[0].Tag;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		if (cFirearm2 != null)
		{
			num = cFirearm2.PurchasePrice;
			num3 = cFirearm2.Tax;
			num4 = cFirearm2.Shipping;
			num6 = cFirearm2.TransferFees;
			num7 = cFirearm2.OtherFees;
			num8 = 0.0;
			num2 = num;
			foreach (cGear gear in m_DataFiles.GearList)
			{
				if (gear.Parent != null && gear.Parent.CompareTo(cFirearm2) == 0)
				{
					num8 += gear.PurchasePrice;
					num3 += gear.Tax;
					num4 += gear.Shipping;
				}
			}
			num2 += num8;
		}
		FirearmCostLabel.Text = $"{num:N2}";
		FirearmAccessoryCostLabel.Text = $"{num8:N2}";
		FirearmTotalCostsLabel.Text = $"{num2:N2}";
		FirearmTotalTaxesLabel.Text = $"{num3:N2}";
		FirearmTotalShippingLabel.Text = $"{num4:N2}";
		FirearmTransferFeesLabel.Text = $"{num6:N2}";
		FirearmOtherFeesLabel.Text = $"{num7:N2}";
		num5 += num2 + num3 + num4 + num6 + num7;
		FirearmGrandTotalLabel.Text = $"{m_DataFiles.Preferences.Currency}{num5:N2}";
		SetFirearmCollectionCostDetails();
	}

	public void SetFirearmAccessoriesCostDetails()
	{
		int num = 0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		foreach (ListViewItem item in m_FirearmAccessoriesListView.Items)
		{
			cGear cGear2 = (cGear)item.Tag;
			if (cGear2 != null)
			{
				num++;
				num3 += cGear2.Tax;
				num4 += cGear2.Shipping;
				num2 += cGear2.PurchasePrice;
			}
		}
		num5 = num2 + num3 + num4;
		FirearmAccessoriesCountLabel.Text = $"{num}";
		FirearmAccessoriesTotalCostLabel.Text = $"{num2:N2}";
		FirearmAccessoriesTotalTaxLabel.Text = $"{num3:N2}";
		FirearmAccessoriesTotalShippingLabel.Text = $"{num4:N2}";
		num5 = num2 + num3 + num4;
		FirearmAccessoriesGrandTotalLabel.Text = $"{m_DataFiles.Preferences.Currency}{num5:N2}";
	}

	public void SetFirearmCollectionCostDetails()
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			num += firearm.PurchasePrice;
			num3 += firearm.Tax;
			num4 += firearm.Shipping;
			num7 += firearm.TransferFees;
			num8 += firearm.OtherFees;
			num2 += firearm.PurchasePrice;
			foreach (cGear gear in m_DataFiles.GearList)
			{
				if (gear.Parent != null && gear.Parent.CompareTo(firearm) == 0)
				{
					num5 += gear.PurchasePrice;
					num3 += gear.Tax;
					num4 += gear.Shipping;
				}
			}
		}
		num2 += num5;
		FirearmCollectionCostLabel.Text = $"{num:N2}";
		FirearmCollectionAccessoryCostLabel.Text = $"{num5:N2}";
		FirearmCollectionTotalCostLabel.Text = $"{num2:N2}";
		FirearmCollectionTotalTaxLabel.Text = $"{num3:N2}";
		FirearmCollectionTotalShippingLabel.Text = $"{num4:N2}";
		FirearmCollectionTransferFeesLabel.Text = $"{num7:N2}";
		FirearmCollectionOtherFeesLabel.Text = $"{num8:N2}";
		num6 += num2 + num3 + num4 + num7 + num8;
		FirearmCollectionGrandTotalLabel.Text = $"{m_DataFiles.Preferences.Currency}{num6:N2}";
		SetFirearmAccessoriesCostDetails();
	}

	private void UpdateFirearm(cFirearm OldFirearm, cFirearm NewFirearm)
	{
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			if (firearm.CompareTo(OldFirearm) != 0)
			{
				continue;
			}
			if (OldFirearm.Manufacturer != NewFirearm.Manufacturer || OldFirearm.PartNumber != NewFirearm.PartNumber || OldFirearm.SerialNumber != NewFirearm.SerialNumber)
			{
				string path = Path.Combine(m_DataFiles.GetDataPath(), "Firearm Images");
				string imageFileName = NewFirearm.ImageFileName;
				string imageFileName2 = OldFirearm.ImageFileName;
				imageFileName2 = Path.Combine(path, imageFileName2);
				imageFileName2 = Path.ChangeExtension(imageFileName2, Path.GetExtension(OldFirearm.ImageFile));
				string path2 = Path.Combine(path, imageFileName);
				path2 = Path.ChangeExtension(path2, Path.GetExtension(NewFirearm.ImageFile));
				File.Move(imageFileName2, path2);
			}
			firearm.Copy(NewFirearm);
			ListViewItem listViewItem = null;
			foreach (ListViewItem item in m_FirearmsListView.Items)
			{
				if ((item.Tag as cFirearm).CompareTo(firearm) == 0)
				{
					listViewItem = item;
					break;
				}
			}
			if (listViewItem != null)
			{
				try
				{
					m_FirearmsListView.Items.Remove(listViewItem);
				}
				catch
				{
				}
				m_FirearmsListView.AddFirearm(firearm, fSelect: true);
			}
			return;
		}
		AddFirearm(NewFirearm);
	}

	private void UpdateFirearmAccessory(cGear OldGear, cGear NewGear)
	{
		foreach (cGear gear in m_DataFiles.GearList)
		{
			if (gear.CompareTo(OldGear) != 0)
			{
				continue;
			}
			gear.Copy(NewGear);
			ListViewItem listViewItem = null;
			foreach (ListViewItem item in m_FirearmAccessoriesListView.Items)
			{
				if ((item.Tag as cGear).CompareTo(gear) == 0)
				{
					listViewItem = item;
					break;
				}
			}
			if (listViewItem != null)
			{
				try
				{
					m_FirearmAccessoriesListView.Items.Remove(listViewItem);
				}
				catch
				{
				}
				m_FirearmAccessoriesListView.AddFirearmAccessory(gear);
			}
			return;
		}
		AddFirearmAccessory(NewGear);
	}

	private void UpdateFirearmTabButtons()
	{
		if (!m_fFirearmTabInitialized)
		{
			return;
		}
		SetFirearmCostDetails();
		if (m_FirearmsListView.Items.Count > 0)
		{
			FirearmPrintButton.Enabled = true;
			if (m_FirearmsListView.CheckedItems.Count == 0 && FirearmPrintCheckedRadioButton.Checked)
			{
				FirearmPrintButton.Enabled = false;
			}
		}
		else
		{
			FirearmPrintButton.Enabled = false;
		}
		FirearmAccessoriesShowAllCheckBox.Enabled = m_FirearmsListView.SelectedItems.Count > 0;
		FirearmAccessoriesPrintButton.Enabled = m_FirearmAccessoriesListView.Items.Count > 0;
		EditFirearmButton.Enabled = m_FirearmsListView.SelectedItems.Count > 0;
		ViewFirearmButton.Enabled = m_FirearmsListView.SelectedItems.Count > 0;
		RemoveFirearmButton.Enabled = m_FirearmsListView.SelectedItems.Count > 0;
		EditFirearmAccessoryButton.Enabled = m_FirearmAccessoriesListView.SelectedItems.Count > 0;
		ViewFirearmAccessoryButton.Enabled = m_FirearmAccessoriesListView.SelectedItems.Count > 0;
		RemoveFirearmAccessoryButton.Enabled = m_FirearmAccessoriesListView.SelectedItems.Count > 0;
		SetFirearmAttachButton();
	}

	private void AddLoad(cLoad Load)
	{
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			if (load.CompareTo(Load) == 0)
			{
				UpdateLoad(load, Load);
				return;
			}
		}
		m_DataFiles.LoadList.Add(Load);
		cCaliber.CurrentFirearmType = Load.FirearmType;
		m_LoadDataListView.AddLoad(Load, LoadDataFirearmTypeCombo.Value, (LoadDataCaliberCombo.SelectedIndex > 0) ? ((cCaliber)LoadDataCaliberCombo.SelectedItem) : null, (LoadDataBulletCombo.SelectedIndex > 0) ? ((cBullet)LoadDataBulletCombo.SelectedItem) : null, (LoadDataPowderCombo.SelectedIndex > 0) ? ((cPowder)LoadDataPowderCombo.SelectedItem) : null, fSelect: true);
		PopulateLoadDataCaliberCombo();
		m_LoadDataListView.Focus();
	}

	private void CreateShareFile()
	{
		cManufacturerList cManufacturerList2 = new cManufacturerList();
		cCaliberList cCaliberList2 = new cCaliberList();
		cBulletList cBulletList2 = new cBulletList();
		cCaseList cCaseList2 = new cCaseList();
		cPowderList cPowderList2 = new cPowderList();
		cPrimerList cPrimerList2 = new cPrimerList();
		cLoadList cLoadList2 = new cLoadList();
		foreach (ListViewItem checkedItem in m_LoadDataListView.CheckedItems)
		{
			cLoad cLoad2 = (cLoad)checkedItem.Tag;
			if (cLoad2 == null || cLoad2.Bullet == null || cLoad2.Case == null || cLoad2.Powder == null || cLoad2.Primer == null)
			{
				continue;
			}
			foreach (cBulletCaliber bulletCaliber in cLoad2.Bullet.BulletCaliberList)
			{
				cCaliberList2.AddCaliber(bulletCaliber.Caliber);
			}
			cManufacturerList2.AddManufacturer(cLoad2.Bullet.Manufacturer);
			cBulletList2.AddBullet(cLoad2.Bullet);
			cManufacturerList2.AddManufacturer(cLoad2.Case.Manufacturer);
			cCaseList2.AddCase(cLoad2.Case);
			cManufacturerList2.AddManufacturer(cLoad2.Powder.Manufacturer);
			cPowderList2.AddPowder(cLoad2.Powder);
			cManufacturerList2.AddManufacturer(cLoad2.Primer.Manufacturer);
			cPrimerList2.AddPrimer(cLoad2.Primer);
			cLoadList2.Add(cLoad2);
		}
		cRWXMLDocument cRWXMLDocument2 = new cRWXMLDocument(m_DataFiles);
		XmlElement xmlElement = cRWXMLDocument2.CreateElement("Body");
		cRWXMLDocument2.AppendChild(xmlElement);
		XmlText newChild = cRWXMLDocument2.CreateTextNode($"{Application.ProductName} Load Data Share File Export");
		xmlElement.AppendChild(newChild);
		cManufacturerList2.Export(cRWXMLDocument2, xmlElement);
		cBulletList2.Export(cRWXMLDocument2, xmlElement, fIncludeTransactions: false);
		cCaliberList2.Export(cRWXMLDocument2, xmlElement);
		cCaseList2.Export(cRWXMLDocument2, xmlElement, fIncludeTransactions: false);
		cPowderList2.Export(cRWXMLDocument2, xmlElement, fIncludeTransactions: false);
		cPrimerList2.Export(cRWXMLDocument2, xmlElement, fIncludeTransactions: false);
		cLoadList2.Export(cRWXMLDocument2, xmlElement);
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.AddExtension = true;
		saveFileDialog.CheckPathExists = true;
		saveFileDialog.DefaultExt = "xml";
		saveFileDialog.FileName = $"{Application.ProductName} Load Data Share File - {DateTime.Now.Year}{DateTime.Now.Month}{DateTime.Now.Day}";
		saveFileDialog.Filter = "XML Files {*.xml)|*.xml";
		saveFileDialog.InitialDirectory = Path.Combine(m_DataFiles.GetDataPath(), "Share");
		saveFileDialog.OverwritePrompt = true;
		saveFileDialog.Title = $"Export Load Data";
		saveFileDialog.ValidateNames = true;
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			cRWXMLDocument2.Save(saveFileDialog.OpenFile());
		}
	}

	public void InitializeLoadDataTab()
	{
		if (!m_fLoadDataTabInitialized)
		{
			m_LoadDataListView = new cLoadDataListView(m_DataFiles);
			LoadDataTab.Controls.Add(m_LoadDataListView);
			LoadDataFirearmTypeCombo.SelectedIndexChanged += OnLoadDataFirearmTypeSelected;
			LoadDataCaliberCombo.SelectedIndexChanged += OnLoadDataCaliberSelected;
			LoadDataBulletCombo.SelectedIndexChanged += OnLoadDataBulletSelected;
			LoadDataPowderCombo.SelectedIndexChanged += OnLoadDataPowderSelected;
			AddLoadButton.Click += OnAddLoad;
			EditLoadButton.Click += OnEditLoad;
			ViewLoadButton.Click += OnViewLoad;
			RemoveLoadButton.Click += OnRemoveLoad;
			m_LoadDataListView.SelectedIndexChanged += OnLoadDataSelected;
			m_LoadDataListView.DoubleClick += OnLoadDataDoubleClicked;
			m_LoadDataListView.ItemChecked += OnLoadDataChecked;
			EvaluateLoadButton.Click += OnEvaluateLoad;
			ShareFileButton.Click += OnCreateShareFile;
			LoadShoppingListButton.Click += OnShoppingListClicked;
			LoadDataSelectAllButton.Click += OnLoadDataSelectAllClicked;
			LoadDataDeselectAllButton.Click += OnLoadDataDeselectAllClicked;
			InitializeLoadArchiveControls();
			m_fLoadDataTabInitialized = true;
		}
		m_LoadDataListView.SetColumns();
		PopulateLoadDataTab();
	}

	protected void OnAddLoad(object sender, EventArgs args)
	{
		cLoadForm cLoadForm2 = new cLoadForm(null, m_DataFiles);
		if (cLoadForm2.ShowDialog() == DialogResult.OK)
		{
			cLoad load = new cLoad(cLoadForm2.Load);
			m_DataFiles.Preferences.LastLoad = cLoadForm2.Load;
			AddLoad(load);
		}
		m_LoadDataListView.Focus();
	}

	protected void OnCreateShareFile(object sender, EventArgs args)
	{
		CreateShareFile();
	}

	protected void OnEditLoad(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_LoadDataListView.SelectedItems[0];
		if (listViewItem == null)
		{
			return;
		}
		cLoad cLoad2 = (cLoad)listViewItem.Tag;
		if (cLoad2 != null)
		{
			cLoadForm cLoadForm2 = new cLoadForm(cLoad2, m_DataFiles);
			if (cLoadForm2.ShowDialog() == DialogResult.OK)
			{
				cLoad load = cLoadForm2.Load;
				m_DataFiles.Preferences.LastLoad = cLoadForm2.Load;
				UpdateLoad(cLoad2, load);
			}
			m_LoadDataListView.Focus();
		}
	}

	protected void OnEvaluateLoad(object sender, EventArgs args)
	{
		cLoadList cLoadList2 = new cLoadList();
		foreach (ListViewItem checkedItem in m_LoadDataListView.CheckedItems)
		{
			cLoad load = (cLoad)checkedItem.Tag;
			cLoadList2.AddLoad(load);
		}
		new cLoadEvaluationForm(m_DataFiles, cLoadList2).ShowDialog();
	}

	protected void OnLoad(object sender, EventArgs args)
	{
		if ((m_DataFiles.Preferences.MainFormLocation.X != -1 && m_DataFiles.Preferences.MainFormLocation.Y != -1 && m_DataFiles.Preferences.MainFormSize.Width != -1 && m_DataFiles.Preferences.MainFormSize.Width != -1) || m_DataFiles.Preferences.Maximized)
		{
			if (m_DataFiles.Preferences.Maximized)
			{
				WindowState = FormWindowState.Maximized;
			}
			else
			{
				SetDesktopBounds(m_DataFiles.Preferences.MainFormLocation.X, m_DataFiles.Preferences.MainFormLocation.Y, m_DataFiles.Preferences.MainFormSize.Width, m_DataFiles.Preferences.MainFormSize.Height);
			}
		}
	}

	protected void OnLoadDataBulletSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (LoadDataBulletCombo.SelectedIndex > 0)
			{
				m_DataFiles.Preferences.LastLoadDataBulletSelected = (cBullet)LoadDataBulletCombo.SelectedItem;
			}
			else
			{
				m_DataFiles.Preferences.LastLoadDataBulletSelected = null;
			}
			PopulateLoadDataPowderCombo();
		}
	}

	protected void OnLoadDataCaliberSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (LoadDataCaliberCombo.SelectedIndex > 0)
			{
				m_DataFiles.Preferences.LastLoadDataCaliberSelected = (cCaliber)LoadDataCaliberCombo.SelectedItem;
			}
			else
			{
				m_DataFiles.Preferences.LastLoadDataCaliberSelected = null;
			}
			PopulateLoadDataBulletCombo();
		}
	}

	protected void OnLoadDataChecked(object sender, ItemCheckedEventArgs args)
	{
		if (m_fInitialized && !m_fPopulating && !m_LoadDataListView.Populating)
		{
			(args.Item.Tag as cLoad).Checked = args.Item.Checked;
			UpdateLoadDataTabButtons();
		}
	}

	protected void OnLoadDataDeselectAllClicked(object sender, EventArgs args)
	{
		for (int i = 0; i < m_LoadDataListView.Items.Count; i++)
		{
			m_LoadDataListView.Items[i].Checked = false;
		}
		UpdateButtons();
	}

	protected void OnLoadDataDoubleClicked(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			if (m_LoadDataListView.SelectedItems.Count > 0)
			{
				m_DataFiles.Preferences.LastLoadSelected = (cLoad)m_LoadDataListView.SelectedItems[0].Tag;
			}
			OnEditLoad(sender, args);
			UpdateButtons();
		}
	}

	protected void OnLoadDataFirearmTypeSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_DataFiles.Preferences.LoadDataFirearmType = LoadDataFirearmTypeCombo.Value;
			PopulateLoadDataCaliberCombo();
		}
	}

	protected void OnLoadDataPowderSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (LoadDataPowderCombo.SelectedIndex > 0)
			{
				m_DataFiles.Preferences.LastLoadDataPowderSelected = (cPowder)LoadDataPowderCombo.SelectedItem;
			}
			else
			{
				m_DataFiles.Preferences.LastLoadDataPowderSelected = null;
			}
			PopulateLoadDataListView();
		}
	}

	protected void OnLoadDataSelectAllClicked(object sender, EventArgs args)
	{
		for (int i = 0; i < m_LoadDataListView.Items.Count; i++)
		{
			m_LoadDataListView.Items[i].Checked = true;
		}
		UpdateButtons();
	}

	protected void OnLoadDataSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_LoadDataListView.Populating)
		{
			if (m_LoadDataListView.SelectedItems.Count > 0)
			{
				m_DataFiles.Preferences.LastLoadSelected = (cLoad)m_LoadDataListView.SelectedItems[0].Tag;
			}
			UpdateLoadDataTabButtons();
		}
	}

	protected void OnRemoveLoad(object sender, EventArgs args)
	{
		cLoad cLoad2 = null;
		ListViewItem listViewItem = m_LoadDataListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cLoad2 = (cLoad)listViewItem.Tag;
		}
		if (cLoad2 == null)
		{
			m_LoadDataListView.Focus();
			return;
		}
		string text = m_DataFiles.DeleteLoad(cLoad2, fCountOnly: true);
		if (text.Length > 0)
		{
			string text2 = "This load is used in\n\n";
			text2 += text;
			text2 += "\nThe above item(s) must be removed in order to remove this load.";
			MessageBox.Show(this, text2, "Load in Use", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			m_LoadDataListView.Focus();
			return;
		}
		if (MessageBox.Show(this, "Are you sure you wish to remove this load data?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			m_DataFiles.DeleteLoad(cLoad2);
			m_LoadDataListView.Items.Remove(listViewItem);
			UpdateButtons();
		}
		m_LoadDataListView.Focus();
	}

	protected void OnShoppingListClicked(object sender, EventArgs args)
	{
		new cLoadShoppingListPreviewDialog(m_DataFiles).ShowDialog();
	}

	protected void OnViewLoad(object sender, EventArgs args)
	{
		if (m_LoadDataListView.SelectedItems.Count == 0)
		{
			return;
		}
		ListViewItem listViewItem = m_LoadDataListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cLoad cLoad2 = (cLoad)listViewItem.Tag;
			if (cLoad2 != null)
			{
				new cLoadForm(cLoad2, m_DataFiles, fViewOnly: true).ShowDialog();
				m_LoadDataListView.Focus();
			}
		}
	}

	private void PopulateLoadDataBulletCombo()
	{
		cCaliber.CurrentFirearmType = LoadDataFirearmTypeCombo.Value;
		m_fPopulating = true;
		LoadDataBulletCombo.Items.Clear();
		cFirearm.eFireArmType value = LoadDataFirearmTypeCombo.Value;
		cCaliber cCaliber2 = null;
		if (LoadDataCaliberCombo.SelectedIndex > 0)
		{
			cCaliber2 = (cCaliber)LoadDataCaliberCombo.SelectedItem;
		}
		LoadDataBulletCombo.Items.Add("Any Bullet");
		cBullet cBullet2 = null;
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			if ((cCaliber2 == null || load.Caliber.CompareTo(cCaliber2) == 0) && (value == cFirearm.eFireArmType.None || load.FirearmType == value) && (load.Bullet.CrossUse || load.Bullet.FirearmType == value) && (cCaliber2 == null || load.Bullet.HasCaliber(cCaliber2)) && LoadDataBulletCombo.Items.IndexOf(load.Bullet) < 0)
			{
				LoadDataBulletCombo.Items.Add(load.Bullet);
				if (load.Bullet.CompareTo(m_DataFiles.Preferences.LastLoadDataBulletSelected) == 0)
				{
					cBullet2 = load.Bullet;
				}
			}
		}
		if (cBullet2 != null)
		{
			LoadDataBulletCombo.SelectedItem = cBullet2;
		}
		else if (LoadDataBulletCombo.Items.Count > 0)
		{
			LoadDataBulletCombo.SelectedIndex = 0;
		}
		if (LoadDataBulletCombo.SelectedIndex < 0)
		{
			LoadDataBulletCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateLoadDataPowderCombo();
	}

	private void PopulateLoadDataCaliberCombo()
	{
		m_fPopulating = true;
		LoadDataCaliberCombo.Items.Clear();
		LoadDataCaliberCombo.Items.Add("Any Caliber");
		cCaliber cCaliber2 = null;
		foreach (cCaliber caliber in m_DataFiles.CaliberList)
		{
			if (caliber.FirearmType != LoadDataFirearmTypeCombo.Value)
			{
				continue;
			}
			bool flag = false;
			foreach (cLoad load in m_DataFiles.LoadList)
			{
				if (caliber.CompareTo(load.Caliber) == 0 && (!m_DataFiles.Preferences.HideUncheckedCalibers || caliber.Checked))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				cCaliber.CurrentFirearmType = caliber.FirearmType;
				LoadDataCaliberCombo.Items.Add(caliber);
				if (caliber.CompareTo(m_DataFiles.Preferences.LastLoadDataCaliberSelected) == 0)
				{
					cCaliber2 = caliber;
				}
			}
		}
		if (cCaliber2 != null)
		{
			LoadDataCaliberCombo.SelectedItem = cCaliber2;
		}
		else if (LoadDataCaliberCombo.Items.Count > 0)
		{
			LoadDataCaliberCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateLoadDataBulletCombo();
	}

	public void PopulateLoadDataListView()
	{
		m_LoadDataListView.Populate(LoadDataFirearmTypeCombo.Value, (LoadDataCaliberCombo.SelectedIndex > 0) ? (LoadDataCaliberCombo.SelectedItem as cCaliber) : null, (LoadDataBulletCombo.SelectedIndex > 0) ? (LoadDataBulletCombo.SelectedItem as cBullet) : null, (LoadDataPowderCombo.SelectedIndex > 0) ? (LoadDataPowderCombo.SelectedItem as cPowder) : null);
		UpdateLoadDataTabButtons();
	}

	public void PopulateLoadDataListViewColumns()
	{
		m_LoadDataListView.SetColumns();
		PopulateLoadDataListView();
	}

	private void PopulateLoadDataPowderCombo()
	{
		cCaliber.CurrentFirearmType = LoadDataFirearmTypeCombo.Value;
		m_fPopulating = true;
		LoadDataPowderCombo.Items.Clear();
		cFirearm.eFireArmType value = LoadDataFirearmTypeCombo.Value;
		cCaliber cCaliber2 = null;
		if (LoadDataCaliberCombo.SelectedIndex > 0)
		{
			cCaliber2 = (cCaliber)LoadDataCaliberCombo.SelectedItem;
		}
		cBullet cBullet2 = null;
		if (LoadDataBulletCombo.SelectedIndex > 0)
		{
			cBullet2 = (cBullet)LoadDataBulletCombo.SelectedItem;
		}
		LoadDataPowderCombo.Items.Add("Any Powder");
		cPowder cPowder2 = null;
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			if ((cCaliber2 == null || load.Caliber.CompareTo(cCaliber2) == 0) && (value == cFirearm.eFireArmType.None || load.FirearmType == value) && (cBullet2 == null || load.Bullet.CompareTo(cBullet2) == 0) && (load.Powder.CrossUse || load.Powder.FirearmType == value) && LoadDataPowderCombo.Items.IndexOf(load.Powder) < 0)
			{
				LoadDataPowderCombo.Items.Add(load.Powder);
				if (load.Powder.CompareTo(m_DataFiles.Preferences.LastLoadDataPowderSelected) == 0)
				{
					cPowder2 = load.Powder;
				}
			}
		}
		if (cPowder2 != null)
		{
			LoadDataPowderCombo.SelectedItem = cPowder2;
		}
		else if (LoadDataPowderCombo.Items.Count > 0)
		{
			LoadDataPowderCombo.SelectedIndex = 0;
		}
		if (LoadDataPowderCombo.SelectedIndex < 0)
		{
			LoadDataPowderCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateLoadDataListView();
	}

	private void PopulateLoadDataTab()
	{
		m_fPopulating = true;
		LoadDataFirearmTypeCombo.Value = m_DataFiles.Preferences.LoadDataFirearmType;
		m_fPopulating = false;
		PopulateLoadDataCaliberCombo();
	}

	private void UpdateLoad(cLoad OldLoad, cLoad NewLoad)
	{
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			if (load.CompareTo(OldLoad) == 0)
			{
				load.FirearmType = NewLoad.FirearmType;
				load.Caliber = NewLoad.Caliber;
				load.Bullet = NewLoad.Bullet;
				load.Powder = NewLoad.Powder;
				load.Case = NewLoad.Case;
				load.Primer = NewLoad.Primer;
				load.ChargeList = new cChargeList(NewLoad.ChargeList);
				load.Notes = NewLoad.Notes;
				load.Archived = NewLoad.Archived;
				m_LoadDataListView.UpdateLoad(load, LoadDataFirearmTypeCombo.Value, (LoadDataCaliberCombo.SelectedIndex > 0) ? ((cCaliber)LoadDataCaliberCombo.SelectedItem) : null, (LoadDataBulletCombo.SelectedIndex > 0) ? ((cBullet)LoadDataBulletCombo.SelectedItem) : null, (LoadDataPowderCombo.SelectedIndex > 0) ? ((cPowder)LoadDataPowderCombo.SelectedItem) : null, fSelect: true);
				PopulateBatchListView();
				return;
			}
		}
		AddLoad(NewLoad);
	}

	private void UpdateLoadDataTabButtons()
	{
		EditLoadButton.Enabled = m_LoadDataListView.SelectedItems.Count > 0;
		ViewLoadButton.Enabled = m_LoadDataListView.SelectedItems.Count > 0;
		RemoveLoadButton.Enabled = m_LoadDataListView.SelectedItems.Count > 0;
		int num = 0;
		if (m_LoadDataListView.CheckedCount > 0)
		{
			foreach (ListViewItem checkedItem in m_LoadDataListView.CheckedItems)
			{
				foreach (cCharge charge in ((cLoad)checkedItem.Tag).ChargeList)
				{
					foreach (cChargeTest test in charge.TestList)
					{
						if (test.BatchID != 0)
						{
							num++;
						}
					}
				}
			}
			EvaluateLoadButton.Enabled = num > 1;
		}
		else
		{
			EvaluateLoadButton.Enabled = false;
		}
		LoadShoppingListButton.Enabled = m_LoadDataListView.CheckedCount > 0;
		ShareFileButton.Enabled = m_LoadDataListView.CheckedItems.Count > 0;
	}

	public void InitializeManufacturerTab()
	{
		if (!m_fManufacturerTabInitialized)
		{
			m_ManufacturersListView = new cManufacturerListView(m_DataFiles);
			m_ManufacturersListView.ToolTip = "List of Manufacturers in the database.";
			ManufacturersTab.Controls.Add(m_ManufacturersListView);
			AddManufacturerButton.Click += OnAddManufacturer;
			EditManufacturerButton.Click += OnEditManufacturer;
			ViewManufacturerButton.Click += OnViewManufacturer;
			RemoveManufacturerButton.Click += OnRemoveManufacturer;
			m_ManufacturersListView.SelectedIndexChanged += OnManufacturerSelected;
			m_ManufacturersListView.DoubleClick += OnManufacturerDoubleClicked;
			m_fManufacturerTabInitialized = true;
		}
		m_ManufacturersListView.ShowToolTips = m_DataFiles.Preferences.ToolTips;
		PopulateManufacturersListView();
		UpdateManufacturerTabButtons();
	}

	protected void OnAddManufacturer(object sender, EventArgs args)
	{
		cManufacturerForm cManufacturerForm2 = new cManufacturerForm(null, ref m_DataFiles);
		if (cManufacturerForm2.ShowDialog() == DialogResult.OK)
		{
			m_ManufacturersListView.AddManufacturer(cManufacturerForm2.Manufacturer, fSelect: true);
			UpdateManufacturers();
		}
		AddManufacturerButton.Focus();
	}

	protected void OnEditManufacturer(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_ManufacturersListView.SelectedItems[0];
		if (listViewItem == null)
		{
			return;
		}
		cManufacturer cManufacturer2 = (cManufacturer)listViewItem.Tag;
		if (cManufacturer2 != null)
		{
			cManufacturerForm cManufacturerForm2 = new cManufacturerForm(cManufacturer2, ref m_DataFiles);
			if (cManufacturerForm2.ShowDialog() == DialogResult.OK)
			{
				m_ManufacturersListView.UpdateManufacturer(cManufacturer2, cManufacturerForm2.Manufacturer, fSelect: true);
				UpdateManufacturers();
			}
			EditManufacturerButton.Focus();
		}
	}

	protected void OnManufacturerDoubleClicked(object sender, EventArgs args)
	{
		if (m_fInitialized)
		{
			if (m_ManufacturersListView.SelectedItems.Count > 0)
			{
				m_DataFiles.Preferences.LastManufacturerSelected = (cManufacturer)(sender as ListView).SelectedItems[0].Tag;
			}
			OnEditManufacturer(sender, args);
			UpdateButtons();
		}
	}

	protected void OnManufacturerSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_ManufacturersListView.Populating)
		{
			if (m_ManufacturersListView.SelectedItems.Count > 0)
			{
				m_DataFiles.Preferences.LastManufacturerSelected = (cManufacturer)(sender as ListView).SelectedItems[0].Tag;
			}
			UpdateButtons();
		}
	}

	protected void OnRemoveManufacturer(object sender, EventArgs args)
	{
		cManufacturer cManufacturer2 = null;
		ListViewItem listViewItem = m_ManufacturersListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cManufacturer2 = (cManufacturer)listViewItem.Tag;
		}
		if (cManufacturer2 == null)
		{
			m_ManufacturersListView.Focus();
			return;
		}
		string text = m_DataFiles.DeleteManufacturer(cManufacturer2, fCountOnly: true);
		if (text.Length > 0)
		{
			string text2 = $"This manufacturer, {cManufacturer2.Name}, is used in\n\n";
			text2 += text;
			text2 += "\nThe above item(s) must be removed in order to remove this manufacturer.";
			MessageBox.Show(this, text2, "Manufacturer in Use", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			m_ManufacturersListView.Focus();
			return;
		}
		if (MessageBox.Show(this, "Are you sure you wish to remove this manufacturer?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			m_DataFiles.DeleteManufacturer(cManufacturer2);
			m_ManufacturersListView.Items.Remove(listViewItem);
			UpdateButtons();
		}
		m_ManufacturersListView.Focus();
	}

	protected void OnViewManufacturer(object sender, EventArgs args)
	{
		ListViewItem listViewItem = m_ManufacturersListView.SelectedItems[0];
		if (listViewItem != null)
		{
			cManufacturer cManufacturer2 = (cManufacturer)listViewItem.Tag;
			if (cManufacturer2 != null)
			{
				new cManufacturerForm(cManufacturer2, ref m_DataFiles, fViewOnly: true).ShowDialog();
				ViewManufacturerButton.Focus();
			}
		}
	}

	public void PopulateManufacturersListView()
	{
		m_ManufacturersListView.Populate();
	}

	private void UpdateManufacturers()
	{
		InitializeFirearmTab();
		InitializeSuppliesTab();
		InitializeLoadDataTab();
		InitializeBatchTab();
		InitializeAmmoTab();
		InitializeBallisticsTab();
	}

	private void UpdateManufacturerTabButtons()
	{
		EditManufacturerButton.Enabled = m_ManufacturersListView.SelectedItems.Count > 0;
		ViewManufacturerButton.Enabled = m_ManufacturersListView.SelectedItems.Count > 0;
		RemoveManufacturerButton.Enabled = m_ManufacturersListView.SelectedItems.Count > 0;
	}

	private void AddBullet(cBullet Bullet)
	{
		foreach (cBullet bullet in m_DataFiles.BulletList)
		{
			if (bullet.CompareTo(Bullet) == 0)
			{
				UpdateBullet(bullet, Bullet);
				return;
			}
		}
		m_DataFiles.BulletList.Add(Bullet);
		m_DataFiles.BulletList.Sort();
		SetCommonBulletInfo(Bullet);
		if (m_SuppliesListView.AddBullet(Bullet, fSelect: true) == null)
		{
			MessageBox.Show("This bullet has been added to the database, but it will not appear on the list of bullets because it is not usable with any of the calibers you have checked on the Calibers tab.", "Bullet Added", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		SetSupplyCount();
	}

	private void AddCase(cCase Case)
	{
		foreach (cCase @case in m_DataFiles.CaseList)
		{
			if (@case.CompareTo(Case) == 0)
			{
				UpdateCase(@case, Case);
				return;
			}
		}
		m_DataFiles.CaseList.Add(Case);
		m_DataFiles.CaseList.Sort();
		m_SuppliesListView.AddCase(Case, fSelect: true);
		m_SuppliesListView.Focus();
		SetSupplyCount();
	}

	private void AddPowder(cPowder Powder)
	{
		foreach (cPowder powder in m_DataFiles.PowderList)
		{
			if (powder.CompareTo(Powder) == 0)
			{
				UpdatePowder(powder, Powder);
				return;
			}
		}
		m_DataFiles.PowderList.Add(Powder);
		m_DataFiles.PowderList.Sort();
		m_SuppliesListView.AddPowder(Powder, fSelect: true);
		PopulateLoadDataPowderCombo();
		PopulateBatchPowderCombo();
		SetSupplyCount();
	}

	private void AddPrimer(cPrimer Primer)
	{
		foreach (cPrimer primer in m_DataFiles.PrimerList)
		{
			if (primer.CompareTo(Primer) == 0)
			{
				UpdatePrimer(primer, Primer);
				return;
			}
		}
		m_DataFiles.PrimerList.Add(Primer);
		m_DataFiles.PrimerList.Sort();
		m_SuppliesListView.AddPrimer(Primer, fSelect: true);
		SetSupplyCount();
	}

	public void InitializeSuppliesTab()
	{
		if (!m_fSuppliesTabInitialized)
		{
			m_SuppliesListView = new cSuppliesListView(m_DataFiles);
			m_SuppliesListView.TabIndex = 1;
			SuppliesTab.Controls.Add(m_SuppliesListView);
			AddSupplyButton.Click += OnAddSupply;
			EditSupplyButton.Click += OnEditSupply;
			ViewSupplyButton.Click += OnViewSupply;
			RemoveSupplyButton.Click += OnRemoveSupply;
			SupplyTypeCombo.SelectedIndexChanged += OnSupplyTypeSelected;
			SupplyFirearmTypeCombo.SelectedIndexChanged += OnSupplyFirearmTypeSelected;
			SupplyFirearmTypeCombo.IncludeAny = true;
			SupplyFirearmTypeCombo.IncludeShotgun = false;
			SupplyManufacturerCombo.SelectedIndexChanged += OnSupplyManufacturerSelected;
			SupplyCaliberCombo.SelectedIndexChanged += OnSupplyCaliberSelected;
			m_SuppliesListView.SelectedIndexChanged += OnSupplySelected;
			m_SuppliesListView.DoubleClick += OnSupplyDoubleClicked;
			m_SuppliesListView.ItemChecked += OnSupplyChecked;
			SelectAllSuppliesButton.Click += OnSelectAllSuppliesClicked;
			DeselectAllSuppliesButton.Click += OnDeselectAllSuppliesClicked;
			SuppliesPrintAllRadioButton.Click += OnSuppliesPrintAllClicked;
			SuppliesPrintCheckedRadioButton.Click += OnSuppliesPrintCheckedClicked;
			SuppliesNonZeroCheckBox.Click += OnSuppliesNonZeroClicked;
			SuppliesMinStockCheckBox.Click += OnSuppliesBelowStockClicked;
			SupplyListPrintButton.Click += OnPrintSupplyListClicked;
			EditInventoryButton.Click += OnEditInventoryActivity;
			ViewInventoryButton.Click += OnViewInventoryActivity;
			SuppliesCostAnalysisButton.Click += OnPrintCostAnalysisClicked;
			HideUncheckedSuppliesCheckBox.Click += OnHideUncheckedSuppliesClicked;
			m_fSuppliesTabInitialized = true;
		}
		SuppliesInventoryGroup.Visible = m_DataFiles.Preferences.TrackInventory;
		PopulateSupplyTab();
		UpdateSuppliesTabButtons();
	}

	protected void OnAddSupply(object sender, EventArgs args)
	{
		switch ((cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex)
		{
		case cSupply.eSupplyTypes.Bullets:
		{
			cBulletForm cBulletForm2 = new cBulletForm(null, m_DataFiles);
			if (cBulletForm2.ShowDialog() != DialogResult.OK)
			{
				break;
			}
			cBullet bullet = cBulletForm2.Bullet;
			if (bullet == null)
			{
				break;
			}
			bullet.Checked = bullet.Checked || m_DataFiles.Preferences.AutoCheck || (m_DataFiles.Preferences.AutoCheckNonZero && m_DataFiles.SupplyQuantity(bullet) > 0.0);
			foreach (cBullet bullet2 in m_DataFiles.BulletList)
			{
				if (bullet2.CompareTo(bullet) == 0)
				{
					bullet2.Checked = bullet.Checked;
				}
			}
			VerifyUncheckedSupply(bullet);
			m_DataFiles.Preferences.LastBullet = bullet;
			AddBullet(bullet);
			break;
		}
		case cSupply.eSupplyTypes.Cases:
		{
			cCaseForm cCaseForm2 = new cCaseForm(null, m_DataFiles);
			if (cCaseForm2.ShowDialog() == DialogResult.OK)
			{
				cCase cCase2 = cCaseForm2.Case;
				if (cCase2 != null)
				{
					cCase2.Checked = m_DataFiles.Preferences.AutoCheck || (m_DataFiles.Preferences.AutoCheckNonZero && m_DataFiles.SupplyQuantity(cCase2) > 0.0);
					VerifyUncheckedSupply(cCase2);
					m_DataFiles.Preferences.LastCase = cCaseForm2.Case;
					AddCase(cCase2);
				}
			}
			break;
		}
		case cSupply.eSupplyTypes.Powder:
		{
			cPowderForm cPowderForm2 = new cPowderForm(null, m_DataFiles);
			if (cPowderForm2.ShowDialog() == DialogResult.OK)
			{
				cPowder powder = cPowderForm2.Powder;
				if (powder != null)
				{
					powder.Checked = m_DataFiles.Preferences.AutoCheck || (m_DataFiles.Preferences.AutoCheckNonZero && m_DataFiles.SupplyQuantity(powder) > 0.0);
					VerifyUncheckedSupply(powder);
					m_DataFiles.Preferences.LastPowder = cPowderForm2.Powder;
					AddPowder(powder);
				}
			}
			break;
		}
		case cSupply.eSupplyTypes.Primers:
		{
			cPrimerForm cPrimerForm2 = new cPrimerForm(null, m_DataFiles);
			if (cPrimerForm2.ShowDialog() == DialogResult.OK)
			{
				cPrimer primer = cPrimerForm2.Primer;
				if (primer != null)
				{
					primer.Checked = m_DataFiles.Preferences.AutoCheck || (m_DataFiles.Preferences.AutoCheckNonZero && m_DataFiles.SupplyQuantity(primer) > 0.0);
					VerifyUncheckedSupply(primer);
					m_DataFiles.Preferences.LastPrimer = cPrimerForm2.Primer;
					AddPrimer(primer);
				}
			}
			break;
		}
		}
		m_SuppliesListView.Focus();
	}

	protected void OnDeselectAllSuppliesClicked(object sender, EventArgs args)
	{
		m_fPopulating = true;
		foreach (ListViewItem item in m_SuppliesListView.Items)
		{
			cSupply cSupply2 = (cSupply)item.Tag;
			if (cSupply2 != null)
			{
				item.Checked = false;
				cSupply2.Checked = false;
			}
		}
		m_fPopulating = false;
	}

	protected void OnEditSupply(object sender, EventArgs args)
	{
		ListViewItem listViewItem = null;
		if (m_SuppliesListView.SelectedItems.Count == 0)
		{
			return;
		}
		switch (SupplyTypeCombo.SelectedIndex)
		{
		case 0:
		{
			listViewItem = m_SuppliesListView.SelectedItems[0];
			if (listViewItem == null)
			{
				return;
			}
			cBullet cBullet2 = (cBullet)listViewItem.Tag;
			if (cBullet2 == null)
			{
				return;
			}
			cBullet oldBullet = cBullet2;
			cBulletForm cBulletForm2 = new cBulletForm(cBullet2, m_DataFiles);
			if (cBulletForm2.ShowDialog() == DialogResult.OK)
			{
				cBullet newBullet = new cBullet(cBulletForm2.Bullet);
				m_DataFiles.Preferences.LastBullet = cBulletForm2.Bullet;
				UpdateBullet(oldBullet, newBullet);
			}
			break;
		}
		case 1:
		{
			listViewItem = m_SuppliesListView.SelectedItems[0];
			if (listViewItem == null)
			{
				return;
			}
			cCase cCase2 = (cCase)listViewItem.Tag;
			if (cCase2 == null)
			{
				return;
			}
			cCase oldCase = new cCase(cCase2);
			cCaseForm cCaseForm2 = new cCaseForm(cCase2, m_DataFiles);
			if (cCaseForm2.ShowDialog() == DialogResult.OK)
			{
				cCase newCase = cCaseForm2.Case;
				m_DataFiles.Preferences.LastCase = cCaseForm2.Case;
				UpdateCase(oldCase, newCase);
			}
			break;
		}
		case 2:
		{
			listViewItem = m_SuppliesListView.SelectedItems[0];
			if (listViewItem == null)
			{
				return;
			}
			cPowder cPowder2 = (cPowder)listViewItem.Tag;
			if (cPowder2 == null)
			{
				return;
			}
			cPowder oldPowder = cPowder2;
			cPowderForm cPowderForm2 = new cPowderForm(cPowder2, m_DataFiles);
			if (cPowderForm2.ShowDialog() == DialogResult.OK)
			{
				cPowder powder = cPowderForm2.Powder;
				m_DataFiles.Preferences.LastPowder = cPowderForm2.Powder;
				UpdatePowder(oldPowder, powder);
			}
			break;
		}
		case 3:
		{
			listViewItem = m_SuppliesListView.SelectedItems[0];
			if (listViewItem == null)
			{
				return;
			}
			cPrimer cPrimer2 = (cPrimer)listViewItem.Tag;
			if (cPrimer2 == null)
			{
				return;
			}
			cPrimer oldPrimer = cPrimer2;
			cPrimerForm cPrimerForm2 = new cPrimerForm(cPrimer2, m_DataFiles);
			if (cPrimerForm2.ShowDialog() == DialogResult.OK)
			{
				cPrimer primer = cPrimerForm2.Primer;
				m_DataFiles.Preferences.LastPrimer = cPrimerForm2.Primer;
				UpdatePrimer(oldPrimer, primer);
			}
			break;
		}
		}
		m_SuppliesListView.Focus();
	}

	protected void OnHideUncheckedSuppliesClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.HideUncheckedSupplies = HideUncheckedSuppliesCheckBox.Checked;
		m_SuppliesListView.CheckedFilter = m_DataFiles.Preferences.HideUncheckedSupplies;
		PopulateSuppliesListView();
		InitializeLoadDataTab();
		InitializeBallisticsTab();
		SetSupplyCount();
		UpdateSuppliesTabButtons();
	}

	protected void OnPrintSupplyListClicked(object sender, EventArgs args)
	{
		new cSupplyListPreviewDialog(m_DataFiles, m_SuppliesListView).ShowDialog();
	}

	protected void OnRemoveSupply(object sender, EventArgs args)
	{
		switch ((cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex)
		{
		case cSupply.eSupplyTypes.Bullets:
		{
			cBullet cBullet2 = null;
			ListViewItem listViewItem2 = m_SuppliesListView.SelectedItems[0];
			if (listViewItem2 != null)
			{
				cBullet2 = (cBullet)listViewItem2.Tag;
			}
			if (cBullet2 != null)
			{
				string text3 = m_DataFiles.DeleteBullet(cBullet2, fCountOnly: true);
				if (text3.Length > 0)
				{
					string text4 = $"This bullet, {cBullet2.ToString()}, is used in\n\n";
					text4 += text3;
					text4 += "\nThe above item(s) must be removed in order to remove this bullet.";
					MessageBox.Show(this, text4, "Bullet in Use", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else if (MessageBox.Show(this, "Are you sure you wish to remove this bullet?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					m_DataFiles.DeleteBullet(cBullet2);
					m_SuppliesListView.Items.Remove(listViewItem2);
				}
			}
			break;
		}
		case cSupply.eSupplyTypes.Cases:
		{
			cCase cCase2 = null;
			ListViewItem listViewItem4 = m_SuppliesListView.SelectedItems[0];
			if (listViewItem4 != null)
			{
				cCase2 = (cCase)listViewItem4.Tag;
			}
			if (cCase2 != null)
			{
				string text7 = m_DataFiles.DeleteCase(cCase2, fCountOnly: true);
				if (text7.Length > 0)
				{
					string text8 = $"This case, {cCase2.ToString()}, is used in\n\n";
					text8 += text7;
					text8 += "\nThe above item(s) must be removed in order to remove this case.";
					MessageBox.Show(this, text8, "Case in Use", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else if (MessageBox.Show(this, "Are you sure you wish to remove this case?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					m_DataFiles.DeleteCase(cCase2);
					m_SuppliesListView.Items.Remove(listViewItem4);
				}
			}
			break;
		}
		case cSupply.eSupplyTypes.Powder:
		{
			cPowder cPowder2 = null;
			ListViewItem listViewItem3 = m_SuppliesListView.SelectedItems[0];
			if (listViewItem3 != null)
			{
				cPowder2 = (cPowder)listViewItem3.Tag;
			}
			if (cPowder2 != null)
			{
				string text5 = m_DataFiles.DeletePowder(cPowder2, fCountOnly: true);
				if (text5.Length > 0)
				{
					string text6 = $"This powder, {cPowder2.ToString()}, is used in\n\n";
					text6 += text5;
					text6 += "\nThe above item(s) must be removed in order to remove this powder.";
					MessageBox.Show(this, text6, "Powder in Use", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else if (MessageBox.Show(this, "Are you sure you wish to remove this powder?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					m_DataFiles.DeletePowder(cPowder2);
					m_SuppliesListView.Items.Remove(listViewItem3);
				}
			}
			break;
		}
		case cSupply.eSupplyTypes.Primers:
		{
			cPrimer cPrimer2 = null;
			ListViewItem listViewItem = m_SuppliesListView.SelectedItems[0];
			if (listViewItem != null)
			{
				cPrimer2 = (cPrimer)listViewItem.Tag;
			}
			if (cPrimer2 != null)
			{
				string text = m_DataFiles.DeletePrimer(cPrimer2, fCountOnly: true);
				if (text.Length > 0)
				{
					string text2 = $"This primer, {cPrimer2.ToString()}, is used in\n\n";
					text2 += text;
					text2 += "\nThe above item(s) must be removed in order to remove this primer.";
					MessageBox.Show(this, text2, "Primer in Use", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else if (MessageBox.Show(this, "Are you sure you wish to remove this primer?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					m_DataFiles.DeletePrimer(cPrimer2);
					m_SuppliesListView.Items.Remove(listViewItem);
				}
			}
			break;
		}
		}
		SetSupplyCount();
		UpdateSuppliesTabButtons();
		m_SuppliesListView.Focus();
	}

	protected void OnSelectAllSuppliesClicked(object sender, EventArgs args)
	{
		m_fPopulating = true;
		foreach (ListViewItem item in m_SuppliesListView.Items)
		{
			cSupply cSupply2 = (cSupply)item.Tag;
			if (cSupply2 != null)
			{
				item.Checked = true;
				cSupply2.Checked = true;
			}
		}
		m_fPopulating = false;
	}

	protected void OnSuppliesPrintAllClicked(object sender, EventArgs args)
	{
		SuppliesPrintAllRadioButton.Checked = !SuppliesPrintAllRadioButton.Checked;
		SuppliesPrintCheckedRadioButton.Checked = !SuppliesPrintAllRadioButton.Checked;
		m_DataFiles.Preferences.SupplyPrintAll = SuppliesPrintAllRadioButton.Checked;
		m_DataFiles.Preferences.SupplyPrintChecked = SuppliesPrintCheckedRadioButton.Checked;
		m_SuppliesListView.CheckedFilter = SuppliesPrintCheckedRadioButton.Checked;
		UpdateSuppliesTabButtons();
	}

	protected void OnSuppliesBelowStockClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.SupplyPrintBelowStock = SuppliesMinStockCheckBox.Checked;
		m_SuppliesListView.MinStockFilter = SuppliesMinStockCheckBox.Checked;
		m_SuppliesListView.Populate();
		SetSupplyCount();
		UpdateSuppliesTabButtons();
	}

	protected void OnSuppliesPrintCheckedClicked(object sender, EventArgs args)
	{
		SuppliesPrintCheckedRadioButton.Checked = !SuppliesPrintCheckedRadioButton.Checked;
		SuppliesPrintAllRadioButton.Checked = !SuppliesPrintCheckedRadioButton.Checked;
		m_DataFiles.Preferences.SupplyPrintAll = SuppliesPrintAllRadioButton.Checked;
		m_DataFiles.Preferences.SupplyPrintChecked = SuppliesPrintCheckedRadioButton.Checked;
		m_SuppliesListView.CheckedFilter = SuppliesPrintCheckedRadioButton.Checked;
		UpdateSuppliesTabButtons();
	}

	protected void OnSuppliesNonZeroClicked(object sender, EventArgs args)
	{
		m_DataFiles.Preferences.SupplyPrintNonZero = SuppliesNonZeroCheckBox.Checked;
		m_SuppliesListView.NonZeroFilter = SuppliesNonZeroCheckBox.Checked;
		m_SuppliesListView.Populate();
		SetSupplyCount();
		UpdateSuppliesTabButtons();
	}

	protected void OnSupplyCaliberSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cCaliber caliberFilter = null;
			if (SupplyCaliberCombo.SelectedIndex > 0)
			{
				caliberFilter = (cCaliber)SupplyCaliberCombo.SelectedItem;
			}
			m_SuppliesListView.CaliberFilter = caliberFilter;
			m_SuppliesListView.Populate();
			SetSupplyCount();
			UpdateSuppliesTabButtons();
		}
	}

	protected void OnSupplyChecked(object sender, ItemCheckedEventArgs args)
	{
		if (m_fInitialized && !m_fPopulating && !m_SuppliesListView.Populating)
		{
			cSupply cSupply2 = (cSupply)args.Item.Tag;
			if (cSupply2 != null)
			{
				cSupply2.Checked = args.Item.Checked;
			}
			InitializeLoadDataTab();
			InitializeBatchTab();
			InitializeAmmoTab();
			InitializeBallisticsTab();
			UpdateSuppliesTabButtons();
		}
	}

	protected void OnSupplyDoubleClicked(object sender, EventArgs args)
	{
		if (!m_fInitialized)
		{
			return;
		}
		if (m_SuppliesListView.SelectedItems.Count > 0)
		{
			switch ((cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex)
			{
			case cSupply.eSupplyTypes.Bullets:
				m_DataFiles.Preferences.LastBulletSelected = (cBullet)m_SuppliesListView.SelectedItems[0].Tag;
				break;
			case cSupply.eSupplyTypes.Cases:
				m_DataFiles.Preferences.LastCaseSelected = (cCase)m_SuppliesListView.SelectedItems[0].Tag;
				break;
			case cSupply.eSupplyTypes.Primers:
				m_DataFiles.Preferences.LastPrimerSelected = (cPrimer)m_SuppliesListView.SelectedItems[0].Tag;
				break;
			case cSupply.eSupplyTypes.Powder:
				m_DataFiles.Preferences.LastPowderSelected = (cPowder)m_SuppliesListView.SelectedItems[0].Tag;
				break;
			}
			OnEditSupply(sender, args);
		}
		UpdateSuppliesTabButtons();
	}

	protected void OnSupplyFirearmTypeSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cFirearm.eFireArmType value = SupplyFirearmTypeCombo.Value;
			m_SuppliesListView.FirearmTypeFilter = value;
			m_SuppliesListView.Populate();
			PopulateSupplyCaliberCombo();
			SetSupplyCount();
			UpdateSuppliesTabButtons();
		}
	}

	protected void OnSupplyManufacturerSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cManufacturer manufacturerFilter = null;
			if (SupplyManufacturerCombo.SelectedIndex > 0)
			{
				manufacturerFilter = (cManufacturer)SupplyManufacturerCombo.SelectedItem;
			}
			m_SuppliesListView.ManufacturerFilter = manufacturerFilter;
			m_SuppliesListView.Populate();
			SetSupplyCount();
			UpdateSuppliesTabButtons();
		}
	}

	protected void OnSupplySelected(object sender, EventArgs args)
	{
		if (!m_fInitialized || m_fPopulating)
		{
			return;
		}
		if (m_SuppliesListView.SelectedItems.Count > 0)
		{
			cSupply cSupply2 = (cSupply)m_SuppliesListView.SelectedItems[0].Tag;
			if (cSupply2 != null)
			{
				switch (cSupply2.SupplyType)
				{
				case cSupply.eSupplyTypes.Bullets:
					m_DataFiles.Preferences.LastBulletSelected = (cBullet)cSupply2;
					break;
				case cSupply.eSupplyTypes.Cases:
					m_DataFiles.Preferences.LastCaseSelected = (cCase)cSupply2;
					break;
				case cSupply.eSupplyTypes.Primers:
					m_DataFiles.Preferences.LastPrimerSelected = (cPrimer)cSupply2;
					break;
				case cSupply.eSupplyTypes.Powder:
					m_DataFiles.Preferences.LastPowderSelected = (cPowder)cSupply2;
					break;
				}
			}
		}
		UpdateSuppliesTabButtons();
	}

	protected void OnSupplyTypeSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating && m_SuppliesListView.SupplyType != (cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex)
		{
			m_DataFiles.Preferences.LastSupplyTypeSelected = (cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex;
			m_SuppliesListView.SupplyType = (cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex;
			PopulateSupplyCaliberCombo();
			UpdateSuppliesTabButtons();
		}
	}

	protected void OnViewSupply(object sender, EventArgs args)
	{
		ListViewItem listViewItem = null;
		switch (SupplyTypeCombo.SelectedIndex)
		{
		case 0:
		{
			listViewItem = m_SuppliesListView.SelectedItems[0];
			if (listViewItem == null)
			{
				return;
			}
			cBullet cBullet2 = (cBullet)listViewItem.Tag;
			if (cBullet2 == null)
			{
				return;
			}
			new cBulletForm(cBullet2, m_DataFiles, fViewOnly: true).ShowDialog();
			break;
		}
		case 1:
		{
			listViewItem = m_SuppliesListView.SelectedItems[0];
			if (listViewItem == null)
			{
				return;
			}
			cCase cCase2 = (cCase)listViewItem.Tag;
			if (cCase2 == null)
			{
				return;
			}
			new cCaseForm(cCase2, m_DataFiles, fViewOnly: true).ShowDialog();
			break;
		}
		case 2:
		{
			listViewItem = m_SuppliesListView.SelectedItems[0];
			if (listViewItem == null)
			{
				return;
			}
			cPowder cPowder2 = (cPowder)listViewItem.Tag;
			if (cPowder2 == null)
			{
				return;
			}
			new cPowderForm(cPowder2, m_DataFiles, fViewOnly: true).ShowDialog();
			break;
		}
		case 3:
		{
			listViewItem = m_SuppliesListView.SelectedItems[0];
			if (listViewItem == null)
			{
				return;
			}
			cPrimer cPrimer2 = (cPrimer)listViewItem.Tag;
			if (cPrimer2 == null)
			{
				return;
			}
			new cPrimerForm(cPrimer2, m_DataFiles, fViewOnly: true).ShowDialog();
			break;
		}
		}
		m_SuppliesListView.Focus();
	}

	public void PopulateSuppliesListView()
	{
		m_SuppliesListView.Populate();
		SetSupplyCount();
		UpdateSuppliesTabButtons();
	}

	public void PopulateSuppliesListViewColumns(bool fPopulate = true)
	{
		m_SuppliesListView.PopulateColumns(fPopulate);
		SetSupplyCount();
	}

	public void PopulateSupplyCaliberCombo()
	{
		SupplyCaliberCombo.Items.Clear();
		SupplyCaliberCombo.Items.Add("Any Caliber");
		cCaliberList cCaliberList2 = new cCaliberList();
		cSupply.eSupplyTypes selectedIndex = (cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex;
		cFirearm.eFireArmType eFireArmType = (cCaliber.CurrentFirearmType = SupplyFirearmTypeCombo.Value);
		switch (selectedIndex)
		{
		case cSupply.eSupplyTypes.Bullets:
			foreach (cBullet bullet in m_DataFiles.BulletList)
			{
				if (m_DataFiles.Preferences.HideUncheckedSupplies && !bullet.Checked)
				{
					continue;
				}
				foreach (cBulletCaliber bulletCaliber in bullet.BulletCaliberList)
				{
					if ((eFireArmType == cFirearm.eFireArmType.None || bulletCaliber.Caliber.FirearmType == eFireArmType) && (!m_DataFiles.Preferences.HideUncheckedCalibers || bulletCaliber.Caliber.Checked) && cCaliberList2.IndexOf(bulletCaliber.Caliber) < 0)
					{
						cCaliberList2.Add(bulletCaliber.Caliber);
					}
				}
			}
			break;
		case cSupply.eSupplyTypes.Cases:
			foreach (cCase @case in m_DataFiles.CaseList)
			{
				if ((eFireArmType == cFirearm.eFireArmType.None || @case.FirearmType == eFireArmType) && (!m_DataFiles.Preferences.HideUncheckedCalibers || @case.Caliber.Checked) && (!m_DataFiles.Preferences.HideUncheckedSupplies || @case.Checked) && cCaliberList2.IndexOf(@case.Caliber) < 0)
				{
					cCaliberList2.Add(@case.Caliber);
				}
			}
			break;
		case cSupply.eSupplyTypes.Powder:
		case cSupply.eSupplyTypes.Primers:
			foreach (cCaliber caliber in m_DataFiles.CaliberList)
			{
				if ((eFireArmType == cFirearm.eFireArmType.None || caliber.FirearmType == eFireArmType) && (!m_DataFiles.Preferences.HideUncheckedCalibers || caliber.Checked))
				{
					cCaliberList2.Add(caliber);
				}
			}
			break;
		}
		cCaliberList2.Sort(cCaliber.Comparer);
		foreach (cCaliber item in cCaliberList2)
		{
			SupplyCaliberCombo.Items.Add(item);
		}
		SupplyCaliberCombo.SelectedIndex = 0;
		PopulateSupplyManufacturerCombo();
	}

	public void PopulateSupplyManufacturerCombo()
	{
		SupplyManufacturerCombo.Items.Clear();
		SupplyManufacturerCombo.Items.Add("Any Manufacturer");
		List<cManufacturer> list = new List<cManufacturer>();
		cFirearm.eFireArmType value = SupplyFirearmTypeCombo.Value;
		switch (SupplyTypeCombo.SelectedIndex)
		{
		case 0:
			foreach (cBullet bullet in m_DataFiles.BulletList)
			{
				if ((value == cFirearm.eFireArmType.None || bullet.CrossUse || bullet.FirearmType == value) && list.IndexOf(bullet.Manufacturer) < 0)
				{
					list.Add(bullet.Manufacturer);
				}
			}
			break;
		case 1:
			foreach (cCase @case in m_DataFiles.CaseList)
			{
				if ((value == cFirearm.eFireArmType.None || @case.CrossUse || @case.FirearmType == value) && list.IndexOf(@case.Manufacturer) < 0)
				{
					list.Add(@case.Manufacturer);
				}
			}
			break;
		case 2:
			foreach (cPowder powder in m_DataFiles.PowderList)
			{
				if ((value == cFirearm.eFireArmType.None || powder.CrossUse || powder.FirearmType == value) && list.IndexOf(powder.Manufacturer) < 0)
				{
					list.Add(powder.Manufacturer);
				}
			}
			break;
		case 3:
			foreach (cPrimer primer in m_DataFiles.PrimerList)
			{
				if ((value == cFirearm.eFireArmType.None || primer.CrossUse || primer.FirearmType == value) && list.IndexOf(primer.Manufacturer) < 0)
				{
					list.Add(primer.Manufacturer);
				}
			}
			break;
		}
		list.Sort(cManufacturer.Comparer);
		foreach (cManufacturer item in list)
		{
			SupplyManufacturerCombo.Items.Add(item);
		}
		SupplyManufacturerCombo.SelectedIndex = 0;
		m_SuppliesListView.PopulateColumns();
		SetSupplyCount();
	}

	private void PopulateSupplyTab()
	{
		m_fPopulating = true;
		SupplyTypeCombo.Items.Clear();
		SupplyTypeCombo.Items.Add("Bullets");
		SupplyTypeCombo.Items.Add("Cases");
		SupplyTypeCombo.Items.Add("Powder");
		SupplyTypeCombo.Items.Add("Primers");
		SupplyTypeCombo.SelectedIndex = (int)m_DataFiles.Preferences.LastSupplyTypeSelected;
		if (SupplyTypeCombo.SelectedIndex < 0)
		{
			SupplyTypeCombo.SelectedIndex = 0;
		}
		PopulateSupplyCaliberCombo();
		HideUncheckedSuppliesCheckBox.Checked = m_DataFiles.Preferences.HideUncheckedSupplies;
		SuppliesPrintAllRadioButton.Checked = m_DataFiles.Preferences.SupplyPrintAll;
		SuppliesPrintCheckedRadioButton.Checked = m_DataFiles.Preferences.SupplyPrintChecked;
		if (m_DataFiles.Preferences.TrackInventory)
		{
			SuppliesNonZeroCheckBox.Checked = m_DataFiles.Preferences.SupplyPrintNonZero;
			SuppliesNonZeroCheckBox.Visible = true;
			SuppliesMinStockCheckBox.Checked = m_DataFiles.Preferences.SupplyPrintBelowStock;
			SuppliesMinStockCheckBox.Visible = true;
		}
		else
		{
			SuppliesNonZeroCheckBox.Checked = false;
			SuppliesNonZeroCheckBox.Visible = false;
			SuppliesMinStockCheckBox.Checked = false;
			SuppliesMinStockCheckBox.Visible = false;
		}
		m_SuppliesListView.CaliberFilter = null;
		m_SuppliesListView.CheckedFilter = m_DataFiles.Preferences.HideUncheckedSupplies;
		m_SuppliesListView.NonZeroFilter = SuppliesNonZeroCheckBox.Checked;
		m_SuppliesListView.MinStockFilter = SuppliesMinStockCheckBox.Checked;
		m_SuppliesListView.SupplyType = (cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex;
		m_SuppliesListView.PopulateColumns();
		SetSupplyCount();
		m_fPopulating = false;
	}

	private void SetCommonBulletInfo(cBullet Bullet)
	{
		foreach (cBullet bullet in m_DataFiles.BulletList)
		{
			if (Bullet.CompareTo(bullet) != 0 && Bullet.Manufacturer.CompareTo(bullet.Manufacturer) == 0 && Bullet.PartNumber == bullet.PartNumber)
			{
				bullet.Type = Bullet.Type;
				bullet.Diameter = Bullet.Diameter;
				bullet.Length = Bullet.Length;
				bullet.Weight = Bullet.Weight;
				bullet.BallisticCoefficient = Bullet.BallisticCoefficient;
				bullet.SelfCast = Bullet.SelfCast;
				bullet.TopPunch = Bullet.TopPunch;
				bullet.MinimumStockLevel = Bullet.MinimumStockLevel;
				bullet.Checked = Bullet.Checked;
				if (!m_DataFiles.Preferences.TrackInventory)
				{
					bullet.Quantity = Bullet.Quantity;
					bullet.Cost = Bullet.Cost;
				}
				m_SuppliesListView.UpdateBullet(bullet);
			}
		}
	}

	private void SetSupplyCount()
	{
		SupplyCountLabel.Text = $"{m_SuppliesListView.HandgunCount:N0} Handgun, {m_SuppliesListView.RifleCount:N0} Rifle";
		string text = "";
		switch ((cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex)
		{
		case cSupply.eSupplyTypes.Bullets:
			text = "bullets";
			break;
		case cSupply.eSupplyTypes.Cases:
			text = "cases";
			break;
		case cSupply.eSupplyTypes.Powder:
			text = "powders";
			break;
		case cSupply.eSupplyTypes.Primers:
			text = "primers";
			break;
		}
		if (text.Length <= 0)
		{
			return;
		}
		if (m_DataFiles.Preferences.HideUncheckedCalibers)
		{
			if (SupplyTypeCombo.SelectedIndex == 2 || SupplyTypeCombo.SelectedIndex == 3)
			{
				SupplyCountLabel.ForeColor = SystemColors.WindowText;
				SupplyCountLabel.Text += "    (All ";
			}
			else
			{
				SupplyCountLabel.ForeColor = Color.DarkRed;
				SupplyCountLabel.Text += "    (Only ";
			}
			if (m_DataFiles.Preferences.HideUncheckedSupplies)
			{
				SupplyCountLabel.Text += "checked ";
			}
			SupplyCountLabel.Text += text;
			if (SupplyTypeCombo.SelectedIndex == 2 || SupplyTypeCombo.SelectedIndex == 3)
			{
				SupplyCountLabel.Text += " are displayed)";
			}
			else
			{
				SupplyCountLabel.Text += " usable in the selected calibers are displayed)";
			}
		}
		else
		{
			SupplyCountLabel.ForeColor = SystemColors.ControlText;
			SupplyCountLabel.Text += "    (All ";
			if (m_DataFiles.Preferences.HideUncheckedSupplies)
			{
				SupplyCountLabel.Text += "checked ";
			}
			SupplyCountLabel.Text += text;
			SupplyCountLabel.Text += " are displayed)";
		}
	}

	private void UpdateBullet(cBullet OldBullet, cBullet NewBullet)
	{
		foreach (cBullet bullet in m_DataFiles.BulletList)
		{
			if (bullet.CompareTo(OldBullet) == 0)
			{
				bullet.Copy(NewBullet);
				bullet.RecalculateInventory(m_DataFiles);
				if (m_DataFiles.Preferences.AutoCheckNonZero)
				{
					bullet.Checked = bullet.Checked || m_DataFiles.SupplyQuantity(bullet) > 0.0;
				}
				SetCommonBulletInfo(bullet);
				m_SuppliesListView.UpdateBullet(bullet, fSelect: true);
				InitializeLoadDataTab();
				InitializeBatchTab();
				InitializeBallisticsTab();
				return;
			}
		}
		AddBullet(NewBullet);
	}

	private void UpdateCase(cCase OldCase, cCase NewCase)
	{
		foreach (cCase @case in m_DataFiles.CaseList)
		{
			if (@case.CompareTo(OldCase) == 0)
			{
				@case.Copy(NewCase);
				@case.RecalculateInventory(m_DataFiles);
				if (m_DataFiles.Preferences.AutoCheckNonZero)
				{
					@case.Checked = @case.Checked || m_DataFiles.SupplyQuantity(@case) > 0.0;
				}
				m_SuppliesListView.UpdateCase(@case, fSelect: true);
				InitializeLoadDataTab();
				InitializeBatchTab();
				return;
			}
		}
		AddCase(NewCase);
	}

	private void UpdatePowder(cPowder OldPowder, cPowder NewPowder)
	{
		foreach (cPowder powder in m_DataFiles.PowderList)
		{
			if (powder.Equals(OldPowder))
			{
				powder.Copy(NewPowder);
				powder.RecalculateInventory(m_DataFiles);
				if (!m_DataFiles.Preferences.TrackInventory)
				{
					powder.Quantity = NewPowder.Quantity;
					powder.Cost = NewPowder.Cost;
				}
				if (m_DataFiles.Preferences.AutoCheckNonZero)
				{
					powder.Checked = powder.Checked || m_DataFiles.SupplyQuantity(powder) > 0.0;
				}
				m_SuppliesListView.UpdatePowder(powder, fSelect: true);
				PopulateLoadDataPowderCombo();
				PopulateBatchPowderCombo();
				m_SuppliesListView.Focus();
				return;
			}
		}
		AddPowder(NewPowder);
		m_SuppliesListView.Focus();
	}

	private void UpdatePrimer(cPrimer OldPrimer, cPrimer NewPrimer)
	{
		foreach (cPrimer primer in m_DataFiles.PrimerList)
		{
			if (primer.CompareTo(OldPrimer) == 0)
			{
				primer.Copy(NewPrimer);
				primer.RecalculateInventory(m_DataFiles);
				if (m_DataFiles.Preferences.AutoCheckNonZero)
				{
					primer.Checked = primer.Checked || m_DataFiles.SupplyQuantity(primer) > 0.0;
				}
				m_SuppliesListView.UpdatePrimer(primer, fSelect: true);
				InitializeLoadDataTab();
				InitializeBatchTab();
				m_SuppliesListView.Focus();
				return;
			}
		}
		AddPrimer(NewPrimer);
		m_SuppliesListView.Focus();
	}

	public void UpdateSuppliesTabButtons()
	{
		cSupply.eSupplyTypes selectedIndex = (cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex;
		SupplyCaliberCombo.Visible = selectedIndex == cSupply.eSupplyTypes.Bullets || selectedIndex == cSupply.eSupplyTypes.Cases;
		SupplyCaliberLabel.Visible = selectedIndex == cSupply.eSupplyTypes.Bullets || selectedIndex == cSupply.eSupplyTypes.Cases;
		int num = 0;
		if (m_SuppliesListView.Items.Count == 0)
		{
			SupplyListPrintButton.Enabled = false;
			SuppliesPrintAllRadioButton.Enabled = false;
			SuppliesPrintCheckedRadioButton.Enabled = false;
		}
		else
		{
			num = m_SuppliesListView.Items.Count;
			SupplyListPrintButton.Enabled = true;
			SuppliesPrintAllRadioButton.Enabled = true;
			if (m_SuppliesListView.CheckedItems.Count == 0)
			{
				SuppliesPrintAllRadioButton.Checked = true;
				SuppliesPrintCheckedRadioButton.Checked = false;
				SuppliesPrintCheckedRadioButton.Enabled = false;
				m_DataFiles.Preferences.SupplyPrintAll = true;
				m_DataFiles.Preferences.SupplyPrintChecked = false;
			}
			else
			{
				SuppliesPrintCheckedRadioButton.Enabled = true;
				if (SuppliesPrintCheckedRadioButton.Checked)
				{
					num = m_SuppliesListView.CheckedItems.Count;
				}
			}
		}
		SupplyListFilterCountLabel.Text = string.Format("{0} {1}{2} match{3} the filter criteria", (num == 0) ? "No" : num.ToString(), cSupply.SupplyTypeString((cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex, fPlural: false), (num != 1) ? "s" : "", (num == 1) ? "es" : "");
		SupplyListFilterCountLabel.ForeColor = ((num == 0) ? Color.Maroon : SystemColors.ControlText);
		EditInventoryButton.Enabled = m_SuppliesListView.SelectedItems.Count > 0;
		ViewInventoryButton.Enabled = m_SuppliesListView.SelectedItems.Count > 0;
		EditSupplyButton.Enabled = m_SuppliesListView.SelectedItems.Count > 0;
		ViewSupplyButton.Enabled = m_SuppliesListView.SelectedItems.Count > 0;
		RemoveSupplyButton.Enabled = m_SuppliesListView.SelectedItems.Count > 0;
	}

	private void VerifyUncheckedSupply(cSupply Supply)
	{
		if (m_DataFiles.Preferences.HideUncheckedSupplies && !Supply.Checked && MessageBox.Show("You are currently hiding unchecked supplies, and do not have an applicable 'AutoCheck' option selected in Preferences.\n\n" + $"Your new {cSupply.SupplyTypeString(Supply.SupplyType, fPlural: false)} will not appear on the supplies list unless it is checked.  Do you wish to check it now?", "Hidden Data Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
		{
			Supply.Checked = true;
		}
	}

	public cMainForm(bool fDev)
	{
		InitializeComponent();
		HelpProgramUpdateMenuItem.Visible = false;
		HelpDataUpdateMenuItem.Visible = false;
		m_fDev = fDev;
		Text = $"{Application.ProductName} - v{Application.ProductVersion}";
		m_DataFiles = new cDataFiles(this);
		string syncDataFilePath = Path.Combine(m_DataFiles.GetDataPath(), "ReloadersWorkShop.rwd");
		m_SyncState = cSyncState.Load(syncDataFilePath);
		m_SyncServer = new cSyncServer(
			new cSyncEngine(m_DataFiles, m_SyncState, syncDataFilePath, () => m_DataFiles.Save(), () => !Enabled, RefreshSyncDataViews),
			m_SyncState,
			Handler => (string)Invoke(Handler),
			() => !Enabled)
		{
			DataFilePath = syncDataFilePath
		};
		m_SyncServer.Status += OnSyncServerStatus;
		m_CompanionSyncMenuItem = new ToolStripMenuItem("&Companion Sync...");
		ToolsMenuItem.DropDownItems.Add(new ToolStripSeparator());
		ToolStripMenuItem shortNamesMenuItem = new ToolStripMenuItem("Short &Names...");
		shortNamesMenuItem.Click += OnShortNamesClicked;
		ToolsMenuItem.DropDownItems.Add(shortNamesMenuItem);
		ToolsMenuItem.DropDownItems.Add(m_CompanionSyncMenuItem);
		m_CompanionSyncMenuItem.Click += OnCompanionSyncClicked;
		m_DataFiles.Preferences.Dev = fDev;
		MainTabControl.SelectedIndexChanged += OnMainTabChanged;
		MainTabControl.GotFocus += OnMainTabGotFocus;
		InitializeAllTabs();
		if (m_DataFiles.Preferences.LastMainTabSelected != null)
		{
			try
			{
				MainTabControl.Focus();
				MainTabControl.SelectTab(m_DataFiles.Preferences.LastMainTabSelected);
			}
			catch
			{
				MainTabControl.SelectedIndex = 0;
			}
		}
		else
		{
			MainTabControl.SelectedIndex = 0;
		}
		m_SaveTimer.Tick += OnAutoSave;
		SetTimer();
		FileMenuItem.DropDownOpened += OnFileClicked;
		FileBackupMenuItem.Click += OnFileBackupClicked;
		FileExitMenuItem.Click += OnFileExitClicked;
		FileExportMenuItem.Click += OnFileExportClicked;
		FileImportMenuItem.Click += OnFileImportClicked;
		FilePreferencesMenuItem.Click += OnFilePreferencesClicked;
		FilePrintAmmoListMenuItem.Click += OnPrintAmmoListClicked;
		FilePrintCostAnalysisMenuItem.Click += OnPrintCostAnalysisClicked;
		FilePrintFirearmsListMenuItem.Click += OnFirearmPrintClicked;
		FilePrintMenuItem.Click += OnFilePrintClicked;
		FilePrintMenuItem.DropDownOpened += OnFilePrintClicked;
		FilePrintLoadShoppingListMenuItem.Click += OnShoppingListClicked;
		FilePrintSupplyListMenuItem.Click += OnPrintSupplyListClicked;
		FileResetDataMenuItem.Click += OnFileResetDataClicked;
		FileRestoreBackupMenuItem.Click += OnFileRestoreBackupClicked;
		FileSaveMenuItem.Click += OnFileSaveClicked;
		EditMenuItem.Click += OnEditClicked;
		EditMenuItem.DropDownOpened += OnEditClicked;
		EditNewMenuItem.Click += OnEditNewClicked;
		EditEditMenuItem.Click += OnEditEditClicked;
		EditRemoveMenuItem.Click += OnEditRemoveClicked;
		EditInventoryActivityMenuItem.Click += OnEditInventoryActivity;
		ViewMenuItem.Click += OnViewClicked;
		ViewMenuItem.DropDownOpened += OnViewClicked;
		ViewViewMenuItem.Click += OnViewViewClicked;
		ViewCheckedMenuItem.Click += OnViewCheckedClicked;
		ViewInventoryActivityMenuItem.Click += OnViewInventoryActivity;
		ViewManufacturersMenuItem.Click += OnViewManufacturersClicked;
		ViewCalibersMenuItem.Click += OnViewCalibersClicked;
		ViewFirearmsMenuItem.Click += OnViewFirearmsClicked;
		ViewSuppliesMenuItem.Click += OnViewSuppliesClicked;
		ViewBulletsMenuItem.Click += OnViewBulletsClicked;
		ViewCasesMenuItem.Click += OnViewCasesClicked;
		ViewPowdersMenuItem.Click += OnViewPowdersClicked;
		ViewPrimersMenuItem.Click += OnViewPrimersClicked;
		ViewLoadDataMenuItem.Click += OnViewLoadDataClicked;
		ViewBatchEditorMenuItem.Click += OnViewBatchEditorClicked;
		ViewBallisticsMenuItem.Click += OnViewBallisticsClicked;
		ViewAmmoMenuItem.Click += OnViewAmmoClicked;
		ToolsConversionCalculatorMenuItem.Click += OnToolsConversionCalculatorClicked;
		ToolsIntegrityCheckerMenuItem.Click += OnToolsIntegrityCheckerClicked;
		ToolsSAAMIWebsiteMenuItem.Click += OnToolsSAAMIWebsiteClicked;
		ToolsStabilityCalculatorMenuItem.Click += OnToolsStabilityCalculatorClicked;
		ToolsTargetCalculatorMenuItem.Click += OnToolsTargetCalculatorClicked;
		HelpHomeMenuItem.Click += OnHelpHomeClicked;
		HelpAboutMenuItem.Click += OnHelpAboutClicked;
		HelpSupportForumMenuItem.Click += OnHelpContactSupportClicked;
		HelpNotesMenuItem.Click += OnHelpNotesClicked;
		HelpProgramUpdateMenuItem.Click += OnHelpProgramUpdateClicked;
		HelpDataUpdateMenuItem.Click += OnHelpDataUpdateClicked;
		HelpVideoBulletSelectionMenuItem.Click += OnHelpVideoClicked;
		HelpVideoCrimpingMenuItem.Click += OnHelpVideoClicked;
		HelpVideoHeadspaceMenuItem.Click += OnHelpVideoClicked;
		HelpVideoRWBallisticsCalculatorMenuItem.Click += OnHelpVideoClicked;
		HelpVideoRWBatchEditorMenuItem.Click += OnHelpVideoClicked;
		HelpVideoRWCrossUseMenuItem.Click += OnHelpVideoClicked;
		HelpVideoRWExportingDataMenuItem.Click += OnHelpVideoClicked;
		HelpVideoRWInventoryMenuItem.Click += OnHelpVideoClicked;
		HelpVideoRWLoadDataMenuItem.Click += OnHelpVideoClicked;
		HelpVideoRWSettingJumpMenuItem.Click += OnHelpVideoClicked;
		HelpVideoRWTargetCalculatorMenuItem.Click += OnHelpVideoClicked;
		HelpVideoRWOperationMenuItem.Click += OnHelpVideoClicked;
		HelpVideoSDBCMenuItem.Click += OnHelpVideoClicked;
		m_fInitialized = true;
		if (m_DataFiles.Preferences.Maximized)
		{
			NativeMethods.ShowWindowAsync(Handle, 3);
			OnResize(new EventArgs());
			return;
		}
		Size = m_DataFiles.Preferences.MainFormSize;
		Location = m_DataFiles.Preferences.MainFormLocation;
		NativeMethods.ShowWindowAsync(Handle, 1);
		OnResize(new EventArgs());
	}

	public void BackupData()
	{
		DateTime now = DateTime.Now;
		string fileName = $"Backup {now.Year}-{now.Month:00}-{now.Day:00} at {now.Hour:00}{now.Minute:00}{now.Second:00}.rwb";
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Title = $"Save {Application.ProductName} Backup File";
		saveFileDialog.AddExtension = true;
		saveFileDialog.DefaultExt = "rwb";
		saveFileDialog.InitialDirectory = m_DataFiles.Preferences.BackupFolder;
		saveFileDialog.Filter = $"{Application.ProductName} Backup Files (*.rwb)|*.rwb";
		saveFileDialog.OverwritePrompt = true;
		saveFileDialog.FileName = fileName;
		if (saveFileDialog.ShowDialog() != DialogResult.Cancel)
		{
			string fileName2 = saveFileDialog.FileName;
			m_DataFiles.Preferences.BackupFolder = Path.GetDirectoryName(fileName2);
			bool flag = m_DataFiles.Save(fileName2);
			string caption = "Backup Completed";
			string text = "";
			MessageBoxIcon messageBoxIcon = MessageBoxIcon.Asterisk;
			if (flag)
			{
				text = $"Backup completed successfully!\n\nBackup File Name: {Path.GetFileName(fileName2)}\n\nBackup was saved to \"{m_DataFiles.Preferences.BackupFolder}\"";
			}
			else
			{
				caption = "Backup Error!";
				messageBoxIcon = MessageBoxIcon.Hand;
				text = "An error was encountered during backup operations.  Please check that the backup folder specified is valid.  If the folder is on a removable device, please ensure that the device is connected to your computer.";
			}
			MessageBox.Show(text, caption, MessageBoxButtons.OK, messageBoxIcon);
		}
	}

	public static bool DownloadSAAMIDoc(cDataFiles DataFiles, string strDocPath, string strLocalFilePath)
	{
		string directoryName = Path.GetDirectoryName(strLocalFilePath);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		if (!File.Exists(strLocalFilePath))
		{
			try
			{
				new WebClient().DownloadFile(strDocPath, strLocalFilePath);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Unable to download the SAAMI document for the following reason:\n\n" + ex.Message, "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return false;
			}
		}
		return true;
	}

	public void FilePreferences()
	{
		new cPreferencesForm(this, m_DataFiles).ShowDialog();
	}

	public void FileSave()
	{
		if (m_DataFiles.Save())
		{
			MessageBox.Show("Data file saved successfully.", "Data Saved", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			MessageBox.Show("Unable to save data file!", "Data Save Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	public void InitializeAllTabs()
	{
		if (m_DataFiles.CanSave)
		{
			m_DataFiles.CleanBackups();
		}
		InitializeManufacturerTab();
		InitializeCaliberTab();
		InitializeFirearmTab();
		InitializeSuppliesTab();
		InitializeLoadDataTab();
		InitializeBatchTab();
		InitializeAmmoTab();
		InitializeToolTab();
		InitializeBallisticsTab();
	}

	protected void OnAutoSave(object sender, EventArgs args)
	{
		if (m_DataFiles.CanSave)
		{
			m_DataFiles.Save();
		}
	}

	private void OnEditClicked(object sender, EventArgs e)
	{
		EditInventoryActivityMenuItem.Visible = false;
		switch (MainTabControl.SelectedTab.Name)
		{
		case "ManufacturersTab":
			EditNewMenuItem.Text = "&New Manufacturer";
			EditNewMenuItem.Enabled = AddManufacturerButton.Enabled;
			EditEditMenuItem.Text = "&Edit Manufacturer";
			EditNewMenuItem.Enabled = EditManufacturerButton.Enabled;
			EditRemoveMenuItem.Text = "&Remove Manufacturer";
			EditNewMenuItem.Enabled = RemoveManufacturerButton.Enabled;
			break;
		case "CalibersTab":
			EditNewMenuItem.Text = "&New Caliber";
			EditNewMenuItem.Enabled = AddCaliberButton.Enabled;
			EditEditMenuItem.Text = "&Edit Caliber";
			EditEditMenuItem.Enabled = EditCaliberButton.Enabled;
			EditRemoveMenuItem.Text = "&Remove Caliber";
			EditRemoveMenuItem.Enabled = RemoveCaliberButton.Enabled;
			break;
		case "FirearmsTab":
			EditNewMenuItem.Text = "&New Firearm";
			EditNewMenuItem.Enabled = AddFirearmButton.Enabled;
			EditEditMenuItem.Text = "&Edit Firearm";
			EditEditMenuItem.Enabled = EditFirearmButton.Enabled;
			EditRemoveMenuItem.Text = "&Remove Firearm";
			EditRemoveMenuItem.Enabled = RemoveFirearmButton.Enabled;
			break;
		case "SuppliesTab":
			EditNewMenuItem.Enabled = AddSupplyButton.Enabled;
			EditEditMenuItem.Enabled = EditSupplyButton.Enabled;
			EditRemoveMenuItem.Enabled = RemoveSupplyButton.Enabled;
			EditInventoryActivityMenuItem.Visible = m_DataFiles.Preferences.TrackInventory;
			switch ((cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex)
			{
			case cSupply.eSupplyTypes.Bullets:
				EditNewMenuItem.Text = "&New Bullet";
				EditEditMenuItem.Text = "&Edit Bullet";
				EditRemoveMenuItem.Text = "&Remove Bullet";
				break;
			case cSupply.eSupplyTypes.Cases:
				EditNewMenuItem.Text = "&New Case";
				EditEditMenuItem.Text = "&Edit Case";
				EditRemoveMenuItem.Text = "&Remove Case";
				break;
			case cSupply.eSupplyTypes.Powder:
				EditNewMenuItem.Text = "&New Powder";
				EditEditMenuItem.Text = "&Edit Powder";
				EditRemoveMenuItem.Text = "&Remove Powder";
				break;
			case cSupply.eSupplyTypes.Primers:
				EditNewMenuItem.Text = "&New Primer";
				EditEditMenuItem.Text = "&Edit Primer";
				EditRemoveMenuItem.Text = "&Remove Primer";
				break;
			}
			break;
		case "LoadDataTab":
			EditNewMenuItem.Text = "&New Load";
			EditNewMenuItem.Enabled = AddLoadButton.Enabled;
			EditEditMenuItem.Text = "&Edit Load";
			EditEditMenuItem.Enabled = EditLoadButton.Enabled;
			EditRemoveMenuItem.Text = "&Remove Load";
			EditRemoveMenuItem.Enabled = RemoveLoadButton.Enabled;
			break;
		case "BatchEditorTab":
			EditNewMenuItem.Text = "&New Batch";
			EditNewMenuItem.Enabled = AddBatchButton.Enabled;
			EditEditMenuItem.Text = "&Edit Batch";
			EditEditMenuItem.Enabled = EditBatchButton.Enabled;
			EditRemoveMenuItem.Text = "&Remove Batch";
			EditRemoveMenuItem.Enabled = RemoveBatchButton.Enabled;
			break;
		case "BallisticsTab":
			EditNewMenuItem.Text = "&New";
			EditNewMenuItem.Enabled = false;
			EditEditMenuItem.Text = "&Edit";
			EditEditMenuItem.Enabled = false;
			EditRemoveMenuItem.Text = "&Remove";
			EditRemoveMenuItem.Enabled = false;
			break;
		case "AmmoTab":
			EditNewMenuItem.Text = "&New Ammo";
			EditNewMenuItem.Enabled = AddAmmoButton.Enabled;
			EditEditMenuItem.Text = "&Edit Ammo";
			EditEditMenuItem.Enabled = EditAmmoButton.Enabled;
			EditRemoveMenuItem.Text = "&Remove Ammo";
			EditRemoveMenuItem.Enabled = RemoveAmmoButton.Enabled;
			EditInventoryActivityMenuItem.Visible = m_DataFiles.Preferences.TrackInventory;
			break;
		case "ToolsTab":
			EditNewMenuItem.Text = "&New Tool";
			EditNewMenuItem.Enabled = AddToolButton.Enabled;
			EditEditMenuItem.Text = "&Edit Tool";
			EditEditMenuItem.Enabled = EditToolButton.Enabled;
			EditRemoveMenuItem.Text = "&Remove Tool";
			EditRemoveMenuItem.Enabled = RemoveToolButton.Enabled;
			break;
		case "PreferencesTab":
			EditNewMenuItem.Text = "&New";
			EditNewMenuItem.Enabled = false;
			EditEditMenuItem.Text = "&Edit";
			EditEditMenuItem.Enabled = false;
			EditRemoveMenuItem.Text = "&Remove";
			EditRemoveMenuItem.Enabled = false;
			break;
		}
	}

	private void OnEditNewClicked(object sender, EventArgs e)
	{
		switch (MainTabControl.SelectedTab.Name)
		{
		case "ManufacturersTab":
			OnAddManufacturer(sender, e);
			break;
		case "CalibersTab":
			OnAddCaliber(sender, e);
			break;
		case "FirearmsTab":
			OnAddFirearm(sender, e);
			break;
		case "SuppliesTab":
			OnAddSupply(sender, e);
			break;
		case "LoadDataTab":
			OnAddLoad(sender, e);
			break;
		case "BatchTab":
			OnAddBatch(sender, e);
			break;
		case "AmmoTab":
			OnAddAmmo(sender, e);
			break;
		case "ToolsTab":
			OnAddTool(sender, e);
			break;
		}
	}

	private void OnEditEditClicked(object sender, EventArgs e)
	{
		switch (MainTabControl.SelectedTab.Name)
		{
		case "ManufacturersTab":
			if (EditManufacturerButton.Enabled)
			{
				OnEditManufacturer(sender, e);
			}
			break;
		case "CalibersTab":
			if (EditCaliberButton.Enabled)
			{
				OnEditCaliber(sender, e);
			}
			break;
		case "FirearmsTab":
			if (EditFirearmButton.Enabled)
			{
				OnEditFirearm(sender, e);
			}
			break;
		case "SuppliesTab":
			if (EditSupplyButton.Enabled)
			{
				OnEditSupply(sender, e);
			}
			break;
		case "LoadDataTab":
			if (EditLoadButton.Enabled)
			{
				OnEditLoad(sender, e);
			}
			break;
		case "BatchTab":
			if (EditBatchButton.Enabled)
			{
				OnEditBatch(sender, e);
			}
			break;
		case "AmmoTab":
			if (EditAmmoButton.Enabled)
			{
				OnEditAmmo(sender, e);
			}
			break;
		case "ToolsTab":
			if (EditToolButton.Enabled)
			{
				OnEditTool(sender, e);
			}
			break;
		}
	}

	protected void OnEditInventoryActivity(object sender, EventArgs args)
	{
		ListViewItem listViewItem = null;
		string name = MainTabControl.SelectedTab.Name;
		if (!(name == "SuppliesTab"))
		{
			if (name == "AmmoTab")
			{
				if (m_AmmoListView.SelectedItems.Count == 0)
				{
					return;
				}
				listViewItem = m_AmmoListView.SelectedItems[0];
			}
		}
		else
		{
			if (m_SuppliesListView.SelectedItems.Count == 0)
			{
				return;
			}
			listViewItem = m_SuppliesListView.SelectedItems[0];
		}
		if (listViewItem == null)
		{
			return;
		}
		cSupply cSupply2 = (cSupply)listViewItem.Tag;
		if (cSupply2 == null)
		{
			return;
		}
		cSupply cSupply3 = cSupply2;
		cInventoryForm cInventoryForm2 = new cInventoryForm(cSupply2, m_DataFiles);
		if (cInventoryForm2.ShowDialog() == DialogResult.OK && cInventoryForm2.Changed)
		{
			switch (cSupply2.SupplyType)
			{
			case cSupply.eSupplyTypes.Bullets:
			{
				cBullet newBullet = new cBullet(cInventoryForm2.Supply as cBullet);
				UpdateBullet(cSupply3 as cBullet, newBullet);
				UpdateSuppliesTabButtons();
				break;
			}
			case cSupply.eSupplyTypes.Cases:
			{
				cCase newCase = new cCase(cInventoryForm2.Supply as cCase);
				UpdateCase(cSupply3 as cCase, newCase);
				UpdateSuppliesTabButtons();
				break;
			}
			case cSupply.eSupplyTypes.Powder:
			{
				cPowder newPowder = new cPowder(cInventoryForm2.Supply as cPowder);
				UpdatePowder(cSupply3 as cPowder, newPowder);
				UpdateSuppliesTabButtons();
				break;
			}
			case cSupply.eSupplyTypes.Primers:
			{
				cPrimer newPrimer = new cPrimer(cInventoryForm2.Supply as cPrimer);
				UpdatePrimer(cSupply3 as cPrimer, newPrimer);
				UpdateSuppliesTabButtons();
				break;
			}
			case cSupply.eSupplyTypes.Ammo:
			{
				cAmmo newAmmo = new cAmmo(cInventoryForm2.Supply as cAmmo);
				UpdateAmmo(cSupply3 as cAmmo, newAmmo);
				UpdateAmmoTabButtons();
				break;
			}
			}
		}
	}

	private void OnEditRemoveClicked(object sender, EventArgs e)
	{
		switch (MainTabControl.SelectedTab.Name)
		{
		case "ManufacturersTab":
			if (RemoveManufacturerButton.Enabled)
			{
				OnRemoveManufacturer(sender, e);
			}
			break;
		case "CalibersTab":
			if (RemoveCaliberButton.Enabled)
			{
				OnRemoveCaliber(sender, e);
			}
			break;
		case "FirearmsTab":
			if (RemoveFirearmButton.Enabled)
			{
				OnRemoveFirearm(sender, e);
			}
			break;
		case "SuppliesTab":
			if (RemoveSupplyButton.Enabled)
			{
				OnRemoveSupply(sender, e);
			}
			break;
		case "LoadDataTab":
			if (RemoveLoadButton.Enabled)
			{
				OnRemoveLoad(sender, e);
			}
			break;
		case "BatchTab":
			if (RemoveBatchButton.Enabled)
			{
				OnRemoveBatch(sender, e);
			}
			break;
		case "AmmoTab":
			if (RemoveAmmoButton.Enabled)
			{
				OnRemoveAmmo(sender, e);
			}
			break;
		case "ToolsTab":
			if (RemoveToolButton.Enabled)
			{
				OnRemoveTool(sender, e);
			}
			break;
		}
	}

	private void OnFileClicked(object sender, EventArgs e)
	{
		if (FileMenuItem.DropDownItems.Contains(FileResetDataMenuItem) && !m_fDev)
		{
			FileMenuItem.DropDownItems.Remove(FileResetDataMenuItem);
		}
	}

	private void OnFileBackupClicked(object sender, EventArgs e)
	{
		BackupData();
	}

	private void OnFileExitClicked(object sender, EventArgs e)
	{
		if (MessageBox.Show("Are you sure you wish to exit Reloader's workShop?", "Program Exit Verification", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.No)
		{
			Close();
		}
	}

	public void OnFileExportClicked(object sender, EventArgs e)
	{
		new cExportForm(m_DataFiles, m_fDev).ShowDialog();
	}

	public void OnFileImportClicked(object sender, EventArgs args)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = $"Import {Application.ProductName} XML File";
		openFileDialog.AddExtension = true;
		openFileDialog.DefaultExt = "xml";
		openFileDialog.InitialDirectory = m_DataFiles.GetDataPath();
		openFileDialog.Filter = "XML Files (*.xml)|*.xml";
		if (openFileDialog.ShowDialog() != DialogResult.Cancel)
		{
			string fileName = openFileDialog.FileName;
			cRWXMLDocument cRWXMLDocument2 = new cRWXMLDocument(m_DataFiles);
			try
			{
				cRWXMLDocument2.Load(fileName);
				if (!cRWXMLDocument2.Import(fMerge: true, fCountOnly: true))
				{
					throw new InvalidDataException("The selected XML file could not be previewed.");
				}
				using cImportForm importForm = new cImportForm(cRWXMLDocument2);
				if (importForm.ShowDialog(this) == DialogResult.OK)
				{
					InitializeAllTabs();
					if (!m_DataFiles.Save())
					{
						MessageBox.Show("The imported data could not be saved.", "Import Save Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "XML Import Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
		}
	}

	private void OnFilePreferencesClicked(object sender, EventArgs e)
	{
		FilePreferences();
	}

	private void OnFilePrintClicked(object sender, EventArgs e)
	{
		FilePrintAmmoListMenuItem.Enabled = AmmoListPrintButton.Enabled;
		FilePrintAmmoShoppingListMenuItem.Enabled = m_DataFiles.Preferences.TrackInventory && AmmoListPrintButton.Enabled && AmmoMinStockCheckBox.Checked;
		FilePrintSupplyListMenuItem.Enabled = SupplyListPrintButton.Enabled;
		FilePrintSupplyShoppingListMenuItem.Enabled = m_DataFiles.Preferences.TrackInventory && SupplyListPrintButton.Enabled && SuppliesMinStockCheckBox.Checked;
		FilePrintLoadShoppingListMenuItem.Enabled = LoadShoppingListButton.Enabled;
		FilePrintFirearmsListMenuItem.Enabled = FirearmPrintButton.Enabled;
	}

	private void OnFilePrintDropDownOpened(object sender, EventArgs e)
	{
		OnFilePrintClicked(sender, e);
	}

	protected void OnFileResetDataClicked(object sender, EventArgs args)
	{
		if (MessageBox.Show("WARNING: ARE YOU SURE YOU WANT TO RESET ALL DATA?", "Massive Data Deletion Warning!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			m_DataFiles.Reset();
			Size = m_DataFiles.Preferences.MainFormSize;
			Location = m_DataFiles.Preferences.MainFormLocation;
			InitializeAllTabs();
		}
	}

	protected void OnFileRestoreBackupClicked(object sender, EventArgs args)
	{
		RestoreBackup();
	}

	private void OnFileSaveClicked(object sender, EventArgs e)
	{
		FileSave();
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		m_SyncServer?.Stop();
		if (WindowState == FormWindowState.Normal)
		{
			m_DataFiles.Preferences.MainFormLocation = Location;
			m_DataFiles.Preferences.MainFormSize = Size;
		}
		m_DataFiles.Preferences.Maximized = WindowState == FormWindowState.Maximized;
		if (m_DataFiles.CanSave)
		{
			m_DataFiles.Save();
			m_DataFiles.ExportRecoveryFile();
			if (m_DataFiles.Preferences.BackupOK && m_DataFiles.Preferences.AutoBackup)
			{
				DateTime now = DateTime.Now;
				string path = $"Backup {now.Year}-{now.Month:00}-{now.Day:00} at {now.Hour:00}{now.Minute:00}{now.Second:00}.rwb";
				string strFilePath = Path.Combine(m_DataFiles.Preferences.BackupFolder, path);
				m_DataFiles.Save(strFilePath);
			}
		}
		base.OnFormClosing(e);
	}

	private void OnCompanionSyncClicked(object Sender, EventArgs Args)
	{
		if (m_CompanionSyncForm == null || m_CompanionSyncForm.IsDisposed)
		{
			string dataFilePath = Path.Combine(m_DataFiles.GetDataPath(), "ReloadersWorkShop.rwd");
			m_CompanionSyncForm = new cCompanionSyncForm(m_SyncState, m_SyncServer, dataFilePath);
			m_CompanionSyncForm.FormClosed += delegate
			{
				m_CompanionSyncForm = null;
			};
			m_CompanionSyncForm.Show(this);
		}
		else
		{
			m_CompanionSyncForm.Activate();
		}
	}

	private void OnShortNamesClicked(object Sender, EventArgs Args)
	{
		using cShortNamesForm form = new cShortNamesForm(m_DataFiles);
		if (form.ShowDialog(this) == DialogResult.OK)
		{
			if (m_fManufacturerTabInitialized) PopulateManufacturersListView();
			if (m_fLoadDataTabInitialized) PopulateLoadDataListView();
			RefreshSyncDataViews();
		}
	}

	private void RefreshSyncDataViews()
	{
		if (m_fBatchTabInitialized)
		{
			PopulateBatchListView();
		}
		if (m_fAmmoTabInitialized)
		{
			m_AmmoListView.Populate();
			UpdateAmmoTabButtons();
		}
		if (m_fSuppliesTabInitialized)
		{
			PopulateSuppliesListView();
		}
		if (m_fBallisticsTabInitialized)
		{
			PopulateBallisticsBatchCombo();
		}
	}

	protected void OnHelpHomeClicked(object sender, EventArgs args)
	{
		OpenUri("https://www.reloadersworkshop.net");
	}

	protected void OnHelpAboutClicked(object sender, EventArgs args)
	{
		using AboutDialog aboutDialog = new AboutDialog();
		aboutDialog.ShowDialog();
	}

	protected void OnHelpContactSupportClicked(object sender, EventArgs args)
	{
		using cMailForm cMailForm2 = new cMailForm();
		cMailForm2.ShowDialog();
	}

	protected void OnHelpDataUpdateClicked(object sender, EventArgs args)
	{
		bool flag = true;
		new cRWUpdater();
		try
		{
			string dataPath = m_DataFiles.GetDataPath();
			if (false)
			{
				cRWXMLDocument cRWXMLDocument2 = new cRWXMLDocument(m_DataFiles);
				cRWXMLDocument2.Load(Path.Combine(dataPath, "RWDatabaseUpdate.xml"));
				cRWXMLDocument2.Import(fMerge: true, fCountOnly: true);
				new cImportForm(cRWXMLDocument2).ShowDialog();
			}
			else
			{
				flag = false;
			}
		}
		catch
		{
			flag = false;
		}
		if (!flag)
		{
			MessageBox.Show("No new data updates are available", "No Update Required", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	protected void OnHelpNotesClicked(object sender, EventArgs args)
	{
		new cReleaseNotesForm().ShowDialog();
	}

	protected void OnHelpProgramUpdateClicked(object sender, EventArgs args)
	{
		if (new cRWUpdater().UpdatesAvailable)
		{
			if (MessageBox.Show(string.Format("A newer version of {0} is available.\n\nUpdate now? ({0} will restart)", Application.ProductName), "Update Available", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1) != DialogResult.No)
			{
				m_DataFiles.Save();
				Process.Start("ReloadersWorkShopUpdater.exe");
				Close();
			}
		}
		else
		{
			MessageBox.Show($"{Application.ProductName} is up to date", "No Update Required", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	protected void OnHelpVideoClicked(object sender, EventArgs args)
	{
		try
		{
			switch ((sender as ToolStripDropDownItem).Name)
			{
			case "HelpVideoBulletSelectionMenuItem":
				Process.Start("https://www.youtube.com/watch?v=bBy36tpgfTI&t=11s?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoCrimpingMenuItem":
				Process.Start("https://www.youtube.com/watch?v=MXWEfLE-tJg?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoHeadspaceMenuItem":
				Process.Start("https://www.youtube.com/watch?v=OS5bfJ_2HNQ?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoRWBallisticsCalculatorMenuItem":
				Process.Start("https://www.youtube.com/watch?v=6syoP-_TvZI?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoRWBatchEditorMenuItem":
				Process.Start("https://www.youtube.com/watch?v=FO5z6Qvo-Lg?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoRWCrossUseMenuItem":
				Process.Start("https://www.youtube.com/watch?v=xiSWuVINOf8?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoRWExportingDataMenuItem":
				Process.Start("https://www.youtube.com/watch?v=kO0X6nvIiCg?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoRWInventoryMenuItem":
				Process.Start("https://www.youtube.com/watch?v=xrkLTBP9jZs?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoRWLoadDataMenuItem":
				Process.Start("https://www.youtube.com/watch?v=w2v_E3GaTbE?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoRWOperationMenuItem":
				Process.Start("https://www.youtube.com/watch?v=MOWC-ljqo6s?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoRWSettingJumpMenuItem":
				Process.Start("https://www.youtube.com/watch?v=qxTpO5z-Vto?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoRWTargetCalculatorMenuItem":
				Process.Start("https://www.youtube.com/watch?v=WgaOR49oU-c?autoplay=1&rel=0&showinfo=0");
				break;
			case "HelpVideoSDBCMenuItem":
				Process.Start("https://www.youtube.com/watch?v=r5JdL_7saWg?autoplay=1&rel=0&showinfo=0");
				break;
			}
		}
		catch
		{
			MessageBox.Show("Unable to navigate to YouTube at this time, try again later.  Please make sure you are connected to the Internet.", "YouTube Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	protected void OnMainTabChanged(object sender, EventArgs args)
	{
		if (!m_fInitialized)
		{
			return;
		}
		if ((sender as TabControl).SelectedTab.Name == "InventoryTab" && !m_DataFiles.Preferences.TrackInventory)
		{
			MessageBox.Show("You must activate Inventory Tracking on the Preferences Tab in order to use the Inventory Tab", "Inventory Tracking Not Activated", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			if (m_DataFiles.Preferences.LastTransactionSelected != null)
			{
				MainTabControl.SelectTab(m_DataFiles.Preferences.LastMainTabSelected);
			}
			else
			{
				MainTabControl.SelectTab("ManufacturersTab");
			}
		}
		m_DataFiles.Preferences.LastMainTabSelected = (sender as TabControl).SelectedTab.Name;
		switch ((sender as TabControl).SelectedTab.Name)
		{
		case "ManufacturersTab":
			m_ManufacturersListView.Focus();
			break;
		case "CalibersTab":
			m_CalibersListView.Focus();
			break;
		case "FirearmsTab":
			m_FirearmsListView.Focus();
			break;
		case "SuppliesTab":
			m_SuppliesListView.Focus();
			break;
		case "LoadDataTab":
			m_LoadDataListView.Focus();
			break;
		case "BatchEditorTab":
			m_BatchListView.Focus();
			break;
		case "AmmoTab":
			m_AmmoListView.Focus();
			break;
		}
	}

	protected void OnMainTabGotFocus(object sender, EventArgs args)
	{
		switch ((sender as TabControl).SelectedTab.Name)
		{
		case "ManufacturersTab":
			m_ManufacturersListView.Focus();
			break;
		case "FirearmsTab":
			m_FirearmsListView.Focus();
			if (m_FirearmsListView.SelectedItems.Count > 0)
			{
				m_FirearmsListView.EnsureVisible(m_FirearmsListView.SelectedItems[0].Index);
			}
			if (m_FirearmAccessoriesListView.SelectedItems.Count > 0)
			{
				m_FirearmAccessoriesListView.EnsureVisible(m_FirearmAccessoriesListView.SelectedItems[0].Index);
			}
			break;
		case "CalibersTab":
			m_CalibersListView.Focus();
			if (m_CalibersListView.SelectedItems.Count > 0)
			{
				m_CalibersListView.EnsureVisible(m_CalibersListView.SelectedItems[0].Index);
			}
			break;
		case "SuppliesTab":
			m_SuppliesListView.Focus();
			if (m_SuppliesListView.SelectedItems.Count > 0)
			{
				m_SuppliesListView.EnsureVisible(m_SuppliesListView.SelectedItems[0].Index);
			}
			break;
		case "LoadDataTab":
			m_LoadDataListView.Focus();
			if (m_LoadDataListView.SelectedItems.Count > 0)
			{
				m_LoadDataListView.EnsureVisible(m_LoadDataListView.SelectedItems[0].Index);
			}
			break;
		case "BatchEditorTab":
			m_BatchListView.Focus();
			if (m_BatchListView.SelectedItems.Count > 0)
			{
				m_BatchListView.EnsureVisible(m_BatchListView.SelectedItems[0].Index);
			}
			break;
		}
	}

	protected override void OnMove(EventArgs e)
	{
		base.OnMove(e);
		if (m_fInitialized && WindowState == FormWindowState.Normal && m_DataFiles != null)
		{
			if (m_DataFiles.Preferences.Maximized)
			{
				Location = m_DataFiles.Preferences.MainFormLocation;
			}
			else
			{
				m_DataFiles.Preferences.MainFormLocation = Location;
			}
		}
	}

	protected void OnPrintCostAnalysisClicked(object sender, EventArgs args)
	{
		cCostAnalysisParms cCostAnalysisParms2 = new cCostAnalysisParms(m_DataFiles);
		if (!(sender is ToolStripMenuItem))
		{
			if ((sender as Button).Name == "SuppliesCostAnalysisButton")
			{
				cCostAnalysisParms2.Reloads = false;
				cCostAnalysisParms2.Ammo = false;
			}
			if ((sender as Button).Name == "AmmoCostAnalysisButton")
			{
				cCostAnalysisParms2.Bullets = false;
				cCostAnalysisParms2.Cases = false;
				cCostAnalysisParms2.Powder = false;
				cCostAnalysisParms2.Primers = false;
			}
		}
		new cCostAnalysisForm(m_DataFiles, cCostAnalysisParms2).ShowDialog();
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		if (!m_fInitialized)
		{
			return;
		}
		if (WindowState == FormWindowState.Normal && m_DataFiles != null)
		{
			if (m_DataFiles.Preferences.Maximized)
			{
				Size = m_DataFiles.Preferences.MainFormSize;
			}
			else
			{
				m_DataFiles.Preferences.MainFormSize = Size;
			}
		}
		m_DataFiles.Preferences.Maximized = WindowState == FormWindowState.Maximized;
		MainTabControl.Location = new Point(0, MainMenu.Height);
		MainTabControl.Size = new Size(ClientRectangle.Width, ClientRectangle.Height - MainMenu.Height);
		int num = ClientRectangle.Height - 20 - AddManufacturerButton.Height - MainMenu.Height - ((MainTabControl.ItemSize.Height == 0) ? 21 : MainTabControl.ItemSize.Height);
		int num2 = (MainTabControl.Width / 4 - (AddManufacturerButton.Width + EditManufacturerButton.Width + ViewManufacturerButton.Width + RemoveManufacturerButton.Width)) / 2;
		if (num2 <= 0)
		{
			num2 = 20;
		}
		int num3 = MainTabControl.Size.Width / 2 - (AddManufacturerButton.Width + EditManufacturerButton.Width + RemoveManufacturerButton.Width + ViewManufacturerButton.Width + num2 * 2) / 2;
		AddManufacturerButton.Location = new Point(num3, num);
		num3 += AddManufacturerButton.Width + num2;
		EditManufacturerButton.Location = new Point(num3, num);
		num3 += EditManufacturerButton.Width + num2;
		ViewManufacturerButton.Location = new Point(num3, num);
		num3 += ViewManufacturerButton.Width + num2;
		RemoveManufacturerButton.Location = new Point(num3, num);
		m_ManufacturersListView.Location = new Point(0, 0);
		m_ManufacturersListView.Size = new Size(MainTabControl.Width, num - 20);
		num = ClientRectangle.Height - 20 - AddCaliberButton.Height - MainMenu.Height - ((MainTabControl.ItemSize.Height == 0) ? 21 : MainTabControl.ItemSize.Height);
		num2 = (MainTabControl.Width / 4 - (AddCaliberButton.Width + EditCaliberButton.Width + ViewCaliberButton.Width + RemoveCaliberButton.Width)) / 2;
		if (num2 <= 0)
		{
			num2 = 20;
		}
		num3 = MainTabControl.Size.Width / 2 - (AddCaliberButton.Width + EditCaliberButton.Width + RemoveCaliberButton.Width + ViewCaliberButton.Width + num2 * 2) / 2;
		AddCaliberButton.Location = new Point(num3, num);
		num3 += AddCaliberButton.Width + num2;
		EditCaliberButton.Location = new Point(num3, num);
		num3 += EditCaliberButton.Width + num2;
		ViewCaliberButton.Location = new Point(num3, num);
		num3 += ViewCaliberButton.Width + num2;
		RemoveCaliberButton.Location = new Point(num3, num);
		m_CalibersListView.Location = new Point(6, CaliberCountLabel.Location.Y + CaliberCountLabel.Height + 12);
		m_CalibersListView.Size = new Size(MainTabControl.Width - 26, num - 20 - m_CalibersListView.Location.Y);
		FirearmCollectionGroupBox.Location = new Point(FirearmCostDetailsGroupBox.Location.X + FirearmCostDetailsGroupBox.Width + 6, FirearmCostDetailsGroupBox.Location.Y);
		Rectangle clientRectangle = MainTabControl.ClientRectangle;
		clientRectangle.X = 6;
		clientRectangle.Y = 6;
		clientRectangle.Height /= 2;
		clientRectangle.Width = ((clientRectangle.Width > FirearmCollectionGroupBox.Location.X + FirearmCollectionGroupBox.Width) ? (clientRectangle.Width - 24) : (FirearmCollectionGroupBox.Location.X + FirearmCollectionGroupBox.Width + 6));
		FirearmsGroupBox.Location = clientRectangle.Location;
		FirearmsGroupBox.Size = clientRectangle.Size;
		m_FirearmsListView.Location = new Point(10, FirearmCollectionGroupBox.Location.Y + FirearmCollectionGroupBox.Height + 10);
		m_FirearmsListView.Size = new Size(FirearmsGroupBox.Width - 18, FirearmsGroupBox.Height - AddFirearmButton.Height - FirearmCollectionGroupBox.Location.Y - FirearmCollectionGroupBox.Height - 30);
		num = FirearmsGroupBox.Height - AddFirearmAccessoryButton.Height - 10;
		num2 = (FirearmsGroupBox.Width / 4 - (AddFirearmButton.Width + EditFirearmButton.Width + ViewFirearmButton.Width + RemoveFirearmButton.Width)) / 2;
		if (num2 <= 0)
		{
			num2 = 20;
		}
		num3 = FirearmsGroupBox.Size.Width / 2 - (AddFirearmButton.Width + EditFirearmButton.Width + ViewFirearmButton.Width + RemoveFirearmButton.Width + num2 * 2) / 2;
		AddFirearmButton.Location = new Point(num3, num);
		num3 += AddFirearmButton.Width + num2;
		EditFirearmButton.Location = new Point(num3, num);
		num3 += EditFirearmButton.Width + num2;
		ViewFirearmButton.Location = new Point(num3, num);
		num3 += ViewFirearmButton.Width + num2;
		RemoveFirearmButton.Location = new Point(num3, num);
		clientRectangle.Y += clientRectangle.Height + 6;
		clientRectangle.Height = MainTabControl.Height - clientRectangle.Y - MainTabControl.ItemSize.Height - 12;
		FirearmAccessoriesGroupBox.Location = clientRectangle.Location;
		FirearmAccessoriesGroupBox.Size = clientRectangle.Size;
		m_FirearmAccessoriesListView.Location = new Point(10, FirearmAccessoriesActionsGroupBox.Location.Y + FirearmAccessoriesActionsGroupBox.Height + 10);
		m_FirearmAccessoriesListView.Size = new Size(FirearmAccessoriesGroupBox.Width - 20, FirearmAccessoriesGroupBox.Height - AddFirearmAccessoryButton.Height - FirearmAccessoriesActionsGroupBox.Location.Y - FirearmAccessoriesActionsGroupBox.Height - 30);
		num = FirearmAccessoriesGroupBox.Height - AddFirearmAccessoryButton.Height - 10;
		num2 = (FirearmAccessoriesGroupBox.Width / 4 - (AddFirearmAccessoryButton.Width + EditFirearmAccessoryButton.Width + ViewFirearmAccessoryButton.Width + RemoveFirearmAccessoryButton.Width)) / 2;
		if (num2 <= 0)
		{
			num2 = 20;
		}
		num3 = FirearmAccessoriesGroupBox.Size.Width / 2 - (AddFirearmAccessoryButton.Width + EditFirearmAccessoryButton.Width + ViewFirearmAccessoryButton.Width + RemoveFirearmAccessoryButton.Width + num2 * 2) / 2;
		AddFirearmAccessoryButton.Location = new Point(num3, num);
		num3 += AddFirearmAccessoryButton.Width + num2;
		EditFirearmAccessoryButton.Location = new Point(num3, num);
		num3 += EditFirearmAccessoryButton.Width + num2;
		ViewFirearmAccessoryButton.Location = new Point(num3, num);
		num3 += ViewFirearmAccessoryButton.Width + num2;
		RemoveFirearmAccessoryButton.Location = new Point(num3, num);
		num = ClientRectangle.Height - 20 - AddSupplyButton.Height - MainMenu.Height - ((MainTabControl.ItemSize.Height == 0) ? 21 : MainTabControl.ItemSize.Height);
		num2 = (MainTabControl.Width / 4 - (AddSupplyButton.Width + EditSupplyButton.Width + ViewSupplyButton.Width + RemoveSupplyButton.Width)) / 2;
		if (num2 <= 0)
		{
			num2 = 20;
		}
		num3 = MainTabControl.Size.Width / 2 - (AddSupplyButton.Width + EditSupplyButton.Width + ViewSupplyButton.Width + RemoveSupplyButton.Width + num2 * 2) / 2;
		AddSupplyButton.Location = new Point(num3, num);
		num3 += AddSupplyButton.Width + num2;
		EditSupplyButton.Location = new Point(num3, num);
		num3 += EditSupplyButton.Width + num2;
		ViewSupplyButton.Location = new Point(num3, num);
		num3 += ViewSupplyButton.Width + num2;
		RemoveSupplyButton.Location = new Point(num3, num);
		num3 += ViewSupplyButton.Width + num2;
		m_SuppliesListView.Location = new Point(6, SupplyCountLabel.Location.Y + SupplyCountLabel.Height + 6);
		m_SuppliesListView.Size = new Size(MainTabControl.Width - 20, num - m_SuppliesListView.Location.Y - 20);
		num = ClientRectangle.Height - 20 - AddLoadButton.Height - MainMenu.Height - ((MainTabControl.ItemSize.Height == 0) ? 21 : MainTabControl.ItemSize.Height);
		num2 = (MainTabControl.Width / 4 - (AddLoadButton.Width + EditLoadButton.Width + RemoveLoadButton.Width + ViewLoadButton.Width)) / 2;
		if (num2 <= 0)
		{
			num2 = 20;
		}
		num3 = MainTabControl.Size.Width / 2 - (AddLoadButton.Width + EditLoadButton.Width + RemoveLoadButton.Width + ViewLoadButton.Width + num2 * 2) / 2;
		AddLoadButton.Location = new Point(num3, num);
		num3 += AddLoadButton.Width + num2;
		EditLoadButton.Location = new Point(num3, num);
		num3 += EditLoadButton.Width + num2;
		ViewLoadButton.Location = new Point(num3, num);
		num3 += ViewLoadButton.Width + num2;
		RemoveLoadButton.Location = new Point(num3, num);
		LoadDataListViewInfoLabel.Size = new Size(ClientRectangle.Width, LoadDataListViewInfoLabel.Height);
		m_LoadDataListView.Location = new Point(6, m_LoadArchivePanel.Bottom + 6);
		m_LoadDataListView.Size = new Size(MainTabControl.Width - 26, num - m_LoadDataListView.Location.Y - 20);
		num = ClientRectangle.Height - 20 - AddBatchButton.Height - MainMenu.Height - MainTabControl.ItemSize.Height;
		num2 = (MainTabControl.Width / 4 - (AddBatchButton.Width + EditBatchButton.Width + RemoveBatchButton.Width + ViewBatchButton.Width)) / 2;
		if (num2 <= 0)
		{
			num2 = 20;
		}
		num3 = ClientRectangle.Size.Width / 2 - (AddBatchButton.Width + EditBatchButton.Width + RemoveBatchButton.Width + ViewBatchButton.Width + num2 * 2) / 2;
		AddBatchButton.Location = new Point(num3, num);
		num3 += AddBatchButton.Width + num2;
		EditBatchButton.Location = new Point(num3, num);
		num3 += EditBatchButton.Width + num2;
		ViewBatchButton.Location = new Point(num3, num);
		num3 += ViewBatchButton.Width + num2;
		RemoveBatchButton.Location = new Point(num3, num);
		BatchNotTrackedLabel.Location = new Point(10, num);
		m_BatchListView.Location = new Point(6, m_BatchBulkPanel.Bottom + 6);
		m_BatchListView.Size = new Size(MainTabControl.Width - 20, num - m_BatchListView.Location.Y - 20);
		num = ClientRectangle.Height - 20 - AddAmmoButton.Height - MainMenu.Height - MainTabControl.ItemSize.Height;
		num2 = (ClientRectangle.Width / 4 - (AddAmmoButton.Width + EditAmmoButton.Width + RemoveAmmoButton.Width + ViewAmmoButton.Width)) / 2;
		if (num2 <= 0)
		{
			num2 = 20;
		}
		num3 = ClientRectangle.Width / 2 - (AddAmmoButton.Width + EditAmmoButton.Width + RemoveAmmoButton.Width + ViewAmmoButton.Width + num2 * 2) / 2;
		AddAmmoButton.Location = new Point(num3, num);
		num3 += AddAmmoButton.Width + num2;
		EditAmmoButton.Location = new Point(num3, num);
		num3 += EditAmmoButton.Width + num2;
		ViewAmmoButton.Location = new Point(num3, num);
		num3 += ViewAmmoButton.Width + num2;
		RemoveAmmoButton.Location = new Point(num3, num);
		m_AmmoListView.Location = new Point(7, m_AmmoBulkPanel.Bottom + 6);
		m_AmmoListView.Size = new Size(ClientRectangle.Width - 24, num - m_AmmoListView.Location.Y - 20);
		num = ClientRectangle.Height - 20 - AddLoadButton.Height - MainMenu.Height - ((MainTabControl.ItemSize.Height == 0) ? 21 : MainTabControl.ItemSize.Height);
		num2 = (MainTabControl.Width / 4 - (AddToolButton.Width + EditToolButton.Width + RemoveToolButton.Width + ViewToolButton.Width)) / 2;
		if (num2 <= 0)
		{
			num2 = 20;
		}
		num3 = MainTabControl.Size.Width / 2 - (AddToolButton.Width + EditToolButton.Width + RemoveToolButton.Width + ViewToolButton.Width + num2 * 2) / 2;
		AddToolButton.Location = new Point(num3, num);
		num3 += AddToolButton.Width + num2;
		EditToolButton.Location = new Point(num3, num);
		num3 += EditToolButton.Width + num2;
		ViewToolButton.Location = new Point(num3, num);
		num3 += ViewToolButton.Width + num2;
		RemoveToolButton.Location = new Point(num3, num);
		m_ToolsListView.Location = new Point(6, ToolsFiltersGroupBox.Location.Y + ToolsFiltersGroupBox.Height + 6);
		m_ToolsListView.Size = new Size(MainTabControl.Width - 26, num - m_ToolsListView.Location.Y - 20);
	}

	protected void OnSaveTimer(object sender, EventArgs args)
	{
		m_DataFiles.Save();
	}

	private void OnToolsConversionCalculatorClicked(object sender, EventArgs e)
	{
		new cConversionForm(m_DataFiles).ShowDialog();
	}

	private void OnToolsIntegrityCheckerClicked(object sender, EventArgs e)
	{
		new cDataIntegrityForm(m_DataFiles).ShowDialog();
	}

	private void OnToolsSAAMIWebsiteClicked(object sender, EventArgs e)
	{
		Process.Start("http://www.SAAMI.org/");
	}

	private void OnToolsStabilityCalculatorClicked(object sender, EventArgs e)
	{
		new cStabilityForm(m_DataFiles).ShowDialog();
	}

	private void OnToolsTargetCalculatorClicked(object sender, EventArgs e)
	{
		new cTargetCalculatorForm(m_DataFiles).ShowDialog();
	}

	private void OnViewAmmoClicked(object sender, EventArgs e)
	{
		MainTabControl.SelectedTab = AmmoTab;
	}

	private void OnViewBallisticsClicked(object sender, EventArgs e)
	{
		MainTabControl.SelectedTab = BallisticsTab;
	}

	private void OnViewBatchEditorClicked(object sender, EventArgs e)
	{
		MainTabControl.SelectedTab = BatchEditorTab;
	}

	private void OnViewBulletsClicked(object sender, EventArgs e)
	{
		SupplyTypeCombo.SelectedIndex = 0;
		MainTabControl.SelectedTab = SuppliesTab;
	}

	private void OnViewCalibersClicked(object sender, EventArgs e)
	{
		MainTabControl.SelectedTab = CalibersTab;
	}

	private void OnViewCasesClicked(object sender, EventArgs e)
	{
		SupplyTypeCombo.SelectedIndex = 1;
		MainTabControl.SelectedTab = SuppliesTab;
	}

	private void OnViewCheckedClicked(object sender, EventArgs e)
	{
		string name = MainTabControl.SelectedTab.Name;
		if (!(name == "CalibersTab"))
		{
			if (name == "SuppliesTab")
			{
				OnHideUncheckedSuppliesClicked(sender, e);
			}
		}
		else
		{
			OnHideUncheckedCalibersClicked(sender, e);
		}
	}

	private void OnViewClicked(object sender, EventArgs e)
	{
		ViewInventoryActivityMenuItem.Visible = false;
		ViewCheckedMenuItem.Text = "Checked Only";
		switch (MainTabControl.SelectedTab.Name)
		{
		case "ManufacturersTab":
			ViewViewMenuItem.Text = "&View Manufacturer";
			ViewViewMenuItem.Enabled = ViewManufacturerButton.Enabled;
			ViewCheckedMenuItem.Visible = false;
			ViewCheckedMenuItem.Checked = false;
			break;
		case "CalibersTab":
			ViewViewMenuItem.Text = "&View Caliber";
			ViewViewMenuItem.Enabled = ViewCaliberButton.Enabled;
			ViewCheckedMenuItem.Text = "Checked Calibers &Only";
			ViewCheckedMenuItem.Visible = true;
			ViewCheckedMenuItem.Checked = m_DataFiles.Preferences.HideUncheckedCalibers;
			break;
		case "FirearmsTab":
			ViewViewMenuItem.Text = "&View Firearm";
			ViewViewMenuItem.Enabled = ViewFirearmButton.Enabled;
			ViewCheckedMenuItem.Visible = false;
			ViewCheckedMenuItem.Checked = false;
			break;
		case "SuppliesTab":
			ViewViewMenuItem.Enabled = ViewSupplyButton.Enabled;
			ViewViewMenuItem.Visible = true;
			ViewCheckedMenuItem.Text = "Checked Supplies &Only";
			ViewCheckedMenuItem.Checked = m_DataFiles.Preferences.HideUncheckedSupplies;
			ViewCheckedMenuItem.Visible = true;
			ViewInventoryActivityMenuItem.Visible = m_DataFiles.Preferences.TrackInventory;
			switch ((cSupply.eSupplyTypes)SupplyTypeCombo.SelectedIndex)
			{
			case cSupply.eSupplyTypes.Bullets:
				ViewViewMenuItem.Text = "&View Bullet";
				break;
			case cSupply.eSupplyTypes.Cases:
				ViewViewMenuItem.Text = "&View Case";
				break;
			case cSupply.eSupplyTypes.Powder:
				ViewViewMenuItem.Text = "&View Powder";
				break;
			case cSupply.eSupplyTypes.Primers:
				ViewViewMenuItem.Text = "&View Primer";
				break;
			}
			break;
		case "LoadDataTab":
			ViewViewMenuItem.Text = "&View Load";
			ViewViewMenuItem.Enabled = ViewLoadButton.Enabled;
			ViewCheckedMenuItem.Visible = false;
			ViewCheckedMenuItem.Checked = false;
			break;
		case "BatchEditorTab":
			ViewViewMenuItem.Text = "&View Batch";
			ViewViewMenuItem.Enabled = ViewBatchButton.Enabled;
			ViewCheckedMenuItem.Visible = false;
			ViewCheckedMenuItem.Checked = false;
			break;
		case "BallisticsTab":
			ViewViewMenuItem.Text = "&View";
			ViewViewMenuItem.Visible = false;
			ViewCheckedMenuItem.Visible = false;
			ViewCheckedMenuItem.Checked = false;
			break;
		case "AmmoTab":
			ViewViewMenuItem.Text = "&View Ammo";
			ViewViewMenuItem.Enabled = ViewAmmoButton.Enabled;
			ViewCheckedMenuItem.Text = "Checked Only";
			ViewCheckedMenuItem.Visible = false;
			ViewCheckedMenuItem.Checked = false;
			ViewInventoryActivityMenuItem.Visible = m_DataFiles.Preferences.TrackInventory;
			break;
		case "ToolsTab":
			ViewViewMenuItem.Text = "&View Tool";
			ViewViewMenuItem.Enabled = ViewToolButton.Enabled;
			ViewCheckedMenuItem.Visible = false;
			ViewCheckedMenuItem.Checked = false;
			break;
		}
	}

	private void OnViewFirearmsClicked(object sender, EventArgs e)
	{
		MainTabControl.SelectedTab = FirearmsTab;
	}

	protected void OnViewInventoryActivity(object sender, EventArgs args)
	{
		ListViewItem listViewItem = null;
		string name = MainTabControl.SelectedTab.Name;
		if (!(name == "SuppliesTab"))
		{
			if (name == "AmmoTab")
			{
				if (m_AmmoListView.SelectedItems.Count == 0)
				{
					return;
				}
				listViewItem = m_AmmoListView.SelectedItems[0];
			}
		}
		else
		{
			if (m_SuppliesListView.SelectedItems.Count == 0)
			{
				return;
			}
			listViewItem = m_SuppliesListView.SelectedItems[0];
		}
		if (listViewItem != null)
		{
			cSupply cSupply2 = (cSupply)listViewItem.Tag;
			if (cSupply2 != null)
			{
				new cInventoryForm(cSupply2, m_DataFiles, fViewOnly: true).ShowDialog();
			}
		}
	}

	private void OnViewLoadDataClicked(object sender, EventArgs e)
	{
		MainTabControl.SelectedTab = LoadDataTab;
	}

	private void OnViewManufacturersClicked(object sender, EventArgs e)
	{
		MainTabControl.SelectedTab = ManufacturersTab;
	}

	private void OnViewPowdersClicked(object sender, EventArgs e)
	{
		SupplyTypeCombo.SelectedIndex = 2;
		MainTabControl.SelectedTab = SuppliesTab;
	}

	private void OnViewPrimersClicked(object sender, EventArgs e)
	{
		SupplyTypeCombo.SelectedIndex = 3;
		MainTabControl.SelectedTab = SuppliesTab;
	}

	private void OnViewSuppliesClicked(object sender, EventArgs e)
	{
		MainTabControl.SelectedTab = SuppliesTab;
	}

	private void OnViewViewClicked(object sender, EventArgs e)
	{
		switch (MainTabControl.SelectedTab.Name)
		{
		case "ManufacturersTab":
			OnViewManufacturer(sender, e);
			break;
		case "CalibersTab":
			OnViewCaliber(sender, e);
			break;
		case "FirearmsTab":
			OnViewFirearm(sender, e);
			break;
		case "SuppliesTab":
			OnViewSupply(sender, e);
			break;
		case "LoadDataTab":
			OnViewLoad(sender, e);
			break;
		case "BatchEditorTab":
			OnViewBatch(sender, e);
			break;
		case "AmmoTab":
			OnViewAmmo(sender, e);
			break;
		case "ToolsTab":
			OnViewTool(sender, e);
			break;
		}
	}

	public void RestoreBackup()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = $"Restore {Application.ProductName} Backup File";
		openFileDialog.AddExtension = true;
		openFileDialog.DefaultExt = "rwb";
		openFileDialog.InitialDirectory = m_DataFiles.Preferences.BackupFolder;
		openFileDialog.Filter = $"{Application.ProductName} Backup Files (*.rwb)|*.rwb";
		if (openFileDialog.ShowDialog() != DialogResult.Cancel)
		{
			string fileName = openFileDialog.FileName;
			if (MessageBox.Show($"Warning: Your current data will be replaced with the data contained in \n\n{fileName}\n\nAre you sure you wish to continue?", "Data Restoration Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes && m_DataFiles.Load(fileName, fRestore: true))
			{
				InitializeAllTabs();
			}
			UpdateButtons();
		}
	}

	public void SetTimer()
	{
		if (m_SaveTimer == null)
		{
			m_SaveTimer = new Timer();
		}
		m_SaveTimer.Stop();
		m_SaveTimer.Interval = m_DataFiles.Preferences.AutoSaveTime;
		m_SaveTimer.Start();
	}

	private void UpdateButtons()
	{
		UpdateManufacturerTabButtons();
		UpdateCaliberTabButtons();
		UpdateFirearmTabButtons();
		UpdateSuppliesTabButtons();
		UpdateBatchTabButtons();
		UpdateBallisticsTabButtons();
		UpdateAmmoTabButtons();
	}

	private static void UpdateLauncher()
	{
		cRWUpdater cRWUpdater2 = new cRWUpdater();
		try
		{
			cRWUpdater2.UpdateFile("ReloadersWorkShopLauncher.exe");
			Process.Start("ReloadersWorkShopLauncher.exe");
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	public static bool IsValidUri(string uri)
	{
		if (!Uri.IsWellFormedUriString(uri, UriKind.Absolute))
		{
			return false;
		}
		if (!Uri.TryCreate(uri, UriKind.Absolute, out var result))
		{
			return false;
		}
		if (!(result.Scheme == Uri.UriSchemeHttp))
		{
			return result.Scheme == Uri.UriSchemeHttps;
		}
		return true;
	}

	public static bool OpenUri(string uri)
	{
		if (!IsValidUri(uri))
		{
			return false;
		}
		Process.Start(uri);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReloadersWorkShop.cMainForm));
		this.MainMenu = new System.Windows.Forms.MenuStrip();
		this.FileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileSaveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileExportMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileImportMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.FileBackupMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileRestoreBackupMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
		this.FilePrintMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FilePrintAmmoListMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FilePrintAmmoShoppingListMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FilePrintFirearmsListMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FilePrintLoadShoppingListMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FilePrintSupplyListMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FilePrintSupplyShoppingListMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
		this.FilePrintCostAnalysisMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this.FilePreferencesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
		this.FileResetDataMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FileExitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.EditMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.EditNewMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.EditEditMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.EditRemoveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.EditInventoryActivityMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewViewMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewCheckedMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewInventoryActivityMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
		this.ViewManufacturersMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewCalibersMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewFirearmsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewSuppliesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewBulletsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewCasesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewPowdersMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewPrimersMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewLoadDataMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewBatchEditorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewAmmoMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ViewBallisticsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolsStabilityCalculatorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolsConversionCalculatorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolsSAAMIWebsiteMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolsTargetCalculatorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
		this.ToolsIntegrityCheckerMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpHomeMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpSupportForumMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoBulletSelectionMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoCrimpingMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoSDBCMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoHeadspaceMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
		this.HelpVideoRWMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoRWOperationMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoRWLoadDataMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoRWBatchEditorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoRWInventoryMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoRWBallisticsCalculatorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoRWTargetCalculatorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoRWCrossUseMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoRWExportingDataMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpVideoRWSettingJumpMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpNotesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
		this.HelpProgramUpdateMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.HelpDataUpdateMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
		this.HelpAboutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.checkBox2 = new System.Windows.Forms.CheckBox();
		this.radioButton1 = new System.Windows.Forms.RadioButton();
		this.radioButton2 = new System.Windows.Forms.RadioButton();
		this.button1 = new System.Windows.Forms.Button();
		this.BallisticsTab = new System.Windows.Forms.TabPage();
		this.WindDriftChartGroup = new System.Windows.Forms.GroupBox();
		this.label6 = new System.Windows.Forms.Label();
		this.ResetWindageTurretButton = new System.Windows.Forms.Button();
		this.DriftTurretTypeLabel = new System.Windows.Forms.Label();
		this.label23 = new System.Windows.Forms.Label();
		this.WindageTurretUpDown = new System.Windows.Forms.NumericUpDown();
		this.ReferenceDataDriftLegendLabel = new System.Windows.Forms.Label();
		this.CurrentDataDriftLegendLabel = new System.Windows.Forms.Label();
		this.ShowWindDriftRangeMarkersCheckBox = new System.Windows.Forms.CheckBox();
		this.WindDriftChart = new System.Windows.Forms.PictureBox();
		this.BulletDropChartGroup = new System.Windows.Forms.GroupBox();
		this.BallisticsSoundSpeedLabel = new System.Windows.Forms.Label();
		this.label35 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.ResetElevationTurretButton = new System.Windows.Forms.Button();
		this.TurretTypeLabel = new System.Windows.Forms.Label();
		this.BallisticsMuzzleHeightLabel = new System.Windows.Forms.Label();
		this.label21 = new System.Windows.Forms.Label();
		this.ElevationTurretUpDown = new System.Windows.Forms.NumericUpDown();
		this.ShowTransonicMarkersCheckBox = new System.Windows.Forms.CheckBox();
		this.ShowApexMarkerCheckBox = new System.Windows.Forms.CheckBox();
		this.ReferenceDataLegendLabel = new System.Windows.Forms.Label();
		this.CurrentDataLegendLabel = new System.Windows.Forms.Label();
		this.ShowGroundStrikeMarkerCheckBox = new System.Windows.Forms.CheckBox();
		this.ShowDropChartRangeMarkersCheckBox = new System.Windows.Forms.CheckBox();
		this.BulletDropChart = new System.Windows.Forms.PictureBox();
		this.label4 = new System.Windows.Forms.Label();
		this.DropTableGroup = new System.Windows.Forms.GroupBox();
		this.BallisticsPrintButton = new System.Windows.Forms.Button();
		this.BallisticsUseSFCheckBox = new System.Windows.Forms.CheckBox();
		this.CompareToReferenceBulletCheckBox = new System.Windows.Forms.CheckBox();
		this.BallisticsListView = new System.Windows.Forms.ListView();
		this.RangeHeader = new System.Windows.Forms.ColumnHeader();
		this.DropHeader = new System.Windows.Forms.ColumnHeader();
		this.DropMOAHeader = new System.Windows.Forms.ColumnHeader();
		this.WindDriftHeader = new System.Windows.Forms.ColumnHeader();
		this.WindDriftMOAHeader = new System.Windows.Forms.ColumnHeader();
		this.VelocityHeader = new System.Windows.Forms.ColumnHeader();
		this.EnergyHeader = new System.Windows.Forms.ColumnHeader();
		this.TimeOfFlightHeader = new System.Windows.Forms.ColumnHeader();
		this.ScopeClickHeader = new System.Windows.Forms.ColumnHeader();
		this.SFHeader = new System.Windows.Forms.ColumnHeader();
		this.AdjBCHeader = new System.Windows.Forms.ColumnHeader();
		this.label17 = new System.Windows.Forms.Label();
		this.MuzzleVelocityMeasurementLabel = new System.Windows.Forms.Label();
		this.BallisticsMuzzleVelocityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.BallisticsDatabaseGroupBox = new System.Windows.Forms.GroupBox();
		this.label2 = new System.Windows.Forms.Label();
		this.BallisticsResetButton = new System.Windows.Forms.Button();
		this.BallisticsLoadDataVelocityRadioButton = new System.Windows.Forms.RadioButton();
		this.BallisticsBatchTestVelocityRadioButton = new System.Windows.Forms.RadioButton();
		this.BallisticsBulletCombo = new System.Windows.Forms.ComboBox();
		this.BallisticsCaliberCombo = new System.Windows.Forms.ComboBox();
		this.label11 = new System.Windows.Forms.Label();
		this.BallisticsChargeCombo = new System.Windows.Forms.ComboBox();
		this.label12 = new System.Windows.Forms.Label();
		this.BallisticsFirearmCombo = new System.Windows.Forms.ComboBox();
		this.label10 = new System.Windows.Forms.Label();
		this.BallisticsLoadCombo = new System.Windows.Forms.ComboBox();
		this.label13 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.BallisticsBatchCombo = new System.Windows.Forms.ComboBox();
		this.label8 = new System.Windows.Forms.Label();
		this.BallisticsInputDataGroupBox = new System.Windows.Forms.GroupBox();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.BallisticsUseStationPressureCheckBox = new System.Windows.Forms.CheckBox();
		this.BallisticsStationPressureLabel = new System.Windows.Forms.Label();
		this.TemperatureMeasurementLabel = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.BallisticsUseDensityAltitudeCheckBox = new System.Windows.Forms.CheckBox();
		this.BallisticsTemperatureTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.BallisticsDensityAltitudeLabel = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.BallisticsHumidityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.BallisticsAltitudeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.label22 = new System.Windows.Forms.Label();
		this.AltitudeMeasurementLabel = new System.Windows.Forms.Label();
		this.label32 = new System.Windows.Forms.Label();
		this.BallisticsPressureMeasurementLabel = new System.Windows.Forms.Label();
		this.label25 = new System.Windows.Forms.Label();
		this.label30 = new System.Windows.Forms.Label();
		this.label19 = new System.Windows.Forms.Label();
		this.label31 = new System.Windows.Forms.Label();
		this.BallisticsPressureTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.WindSpeedMeasurementLabel = new System.Windows.Forms.Label();
		this.BallisticsWindSpeedTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.CrossWindLabel = new System.Windows.Forms.Label();
		this.HeadWindLabel = new System.Windows.Forms.Label();
		this.BallisticsWindDirectionTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.BallisticsTwistTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.TwistMeasurementLabel = new System.Windows.Forms.Label();
		this.label33 = new System.Windows.Forms.Label();
		this.BallisticsBulletLengthTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BulletLengthMeasurementLabel = new System.Windows.Forms.Label();
		this.label29 = new System.Windows.Forms.Label();
		this.ShowReferenceDataCheckBox = new System.Windows.Forms.CheckBox();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.MaxRangeMeasurementLabel = new System.Windows.Forms.Label();
		this.label34 = new System.Windows.Forms.Label();
		this.label36 = new System.Windows.Forms.Label();
		this.label38 = new System.Windows.Forms.Label();
		this.IncrementMeasurementLabel = new System.Windows.Forms.Label();
		this.BallisticsIncrementTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.MinRangeMeasurementLabel = new System.Windows.Forms.Label();
		this.BallisticsMinRangeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.BallisticsMaxRangeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.BallisticsTargetRangeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.TargetRangeMeasurementLabel = new System.Windows.Forms.Label();
		this.BallisticsTurretTypeComboBox = new System.Windows.Forms.ComboBox();
		this.BallisticsSightHeightTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.SightHeightMeasurementLabel = new System.Windows.Forms.Label();
		this.BallisticsScopeClickTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BallisticsBCTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BallisticsZeroRangeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.ZeroRangeMeasurementLabel = new System.Windows.Forms.Label();
		this.BallisticsBulletDiameterTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BulletDiameterMeasurementLabel = new System.Windows.Forms.Label();
		this.BallisticsBulletWeightTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BulletWeightMeasurementLabel = new System.Windows.Forms.Label();
		this.SaveReferenceBulletButton = new System.Windows.Forms.Button();
		this.RestoreReferenceBulletButton = new System.Windows.Forms.Button();
		this.label28 = new System.Windows.Forms.Label();
		this.label26 = new System.Windows.Forms.Label();
		this.label24 = new System.Windows.Forms.Label();
		this.label18 = new System.Windows.Forms.Label();
		this.label16 = new System.Windows.Forms.Label();
		this.label15 = new System.Windows.Forms.Label();
		this.AmmoTab = new System.Windows.Forms.TabPage();
		this.AmmunitionFiltersGroupBox = new System.Windows.Forms.GroupBox();
		this.AmmoMyReloadsCheckBox = new System.Windows.Forms.CheckBox();
		this.AmmoFactoryReloadsCheckBox = new System.Windows.Forms.CheckBox();
		this.AmmoMinStockCheckBox = new System.Windows.Forms.CheckBox();
		this.AmmoFactoryCheckBox = new System.Windows.Forms.CheckBox();
		this.AmmoNonZeroCheckBox = new System.Windows.Forms.CheckBox();
		this.AmmunitionCaliberCombo = new System.Windows.Forms.ComboBox();
		this.label52 = new System.Windows.Forms.Label();
		this.AmmunitionManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.AmmoInventoryGroup = new System.Windows.Forms.GroupBox();
		this.AmmoCostAnalysisButton = new System.Windows.Forms.Button();
		this.ViewAmmoInventoryButton = new System.Windows.Forms.Button();
		this.EditAmmoInventoryButton = new System.Windows.Forms.Button();
		this.AmmoPrintOptionsGroupBox = new System.Windows.Forms.GroupBox();
		this.AmmoShowCostPerBoxCheckBox = new System.Windows.Forms.CheckBox();
		this.NoAmmoListLabel = new System.Windows.Forms.Label();
		this.AmmoPrintCheckedRadioButton = new System.Windows.Forms.RadioButton();
		this.AmmoPrintAllRadioButton = new System.Windows.Forms.RadioButton();
		this.AmmoListPrintButton = new System.Windows.Forms.Button();
		this.ViewAmmoButton = new System.Windows.Forms.Button();
		this.RemoveAmmoButton = new System.Windows.Forms.Button();
		this.EditAmmoButton = new System.Windows.Forms.Button();
		this.AddAmmoButton = new System.Windows.Forms.Button();
		this.BatchEditorTab = new System.Windows.Forms.TabPage();
		this.BatchNotTrackedLabel = new System.Windows.Forms.Label();
		this.NoInventoryWarningLabel = new System.Windows.Forms.Label();
		this.BatchEditorActionsGroupBox = new System.Windows.Forms.GroupBox();
		this.CopyBatchButton = new System.Windows.Forms.Button();
		this.PrintCheckedBatchLabelsButton = new System.Windows.Forms.Button();
		this.ShowArchivedBatchesCheckBox = new System.Windows.Forms.CheckBox();
		this.UnarchiveCheckedButton = new System.Windows.Forms.Button();
		this.ArchiveCheckedButton = new System.Windows.Forms.Button();
		this.ViewBatchButton = new System.Windows.Forms.Button();
		this.RemoveBatchButton = new System.Windows.Forms.Button();
		this.EditBatchButton = new System.Windows.Forms.Button();
		this.AddBatchButton = new System.Windows.Forms.Button();
		this.BatchFiltersGroupBox = new System.Windows.Forms.GroupBox();
		this.BatchCaliberCombo = new System.Windows.Forms.ComboBox();
		this.BatchBulletLabel = new System.Windows.Forms.Label();
		this.BatchBulletCombo = new System.Windows.Forms.ComboBox();
		this.BatchPowderCombo = new System.Windows.Forms.ComboBox();
		this.LoadDataTab = new System.Windows.Forms.TabPage();
		this.LoadDataListViewInfoLabel = new System.Windows.Forms.Label();
		this.ViewLoadButton = new System.Windows.Forms.Button();
		this.RemoveLoadButton = new System.Windows.Forms.Button();
		this.EditLoadButton = new System.Windows.Forms.Button();
		this.AddLoadButton = new System.Windows.Forms.Button();
		this.LoadDataFiltersGroupBox = new System.Windows.Forms.GroupBox();
		this.LoadDataCaliberCombo = new System.Windows.Forms.ComboBox();
		this.LoadDataBulletCombo = new System.Windows.Forms.ComboBox();
		this.LoadDataPowderCombo = new System.Windows.Forms.ComboBox();
		this.groupBox5 = new System.Windows.Forms.GroupBox();
		this.ShareFileButton = new System.Windows.Forms.Button();
		this.LoadDataDeselectAllButton = new System.Windows.Forms.Button();
		this.LoadShoppingListButton = new System.Windows.Forms.Button();
		this.LoadDataSelectAllButton = new System.Windows.Forms.Button();
		this.EvaluateLoadButton = new System.Windows.Forms.Button();
		this.SuppliesTab = new System.Windows.Forms.TabPage();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.SupplyCaliberCombo = new System.Windows.Forms.ComboBox();
		this.SupplyCaliberLabel = new System.Windows.Forms.Label();
		this.SupplyTypeCombo = new System.Windows.Forms.ComboBox();
		this.SupplyManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.HideUncheckedSuppliesCheckBox = new System.Windows.Forms.CheckBox();
		this.DeselectAllSuppliesButton = new System.Windows.Forms.Button();
		this.SelectAllSuppliesButton = new System.Windows.Forms.Button();
		this.SuppliesMinStockCheckBox = new System.Windows.Forms.CheckBox();
		this.SuppliesNonZeroCheckBox = new System.Windows.Forms.CheckBox();
		this.SuppliesInventoryGroup = new System.Windows.Forms.GroupBox();
		this.SuppliesCostAnalysisButton = new System.Windows.Forms.Button();
		this.ViewInventoryButton = new System.Windows.Forms.Button();
		this.EditInventoryButton = new System.Windows.Forms.Button();
		this.SuppliesPrintOptionsGroupBox = new System.Windows.Forms.GroupBox();
		this.SupplyListFilterCountLabel = new System.Windows.Forms.Label();
		this.SuppliesPrintCheckedRadioButton = new System.Windows.Forms.RadioButton();
		this.SuppliesPrintAllRadioButton = new System.Windows.Forms.RadioButton();
		this.SupplyListPrintButton = new System.Windows.Forms.Button();
		this.SupplyCountLabel = new System.Windows.Forms.Label();
		this.ViewSupplyButton = new System.Windows.Forms.Button();
		this.RemoveSupplyButton = new System.Windows.Forms.Button();
		this.EditSupplyButton = new System.Windows.Forms.Button();
		this.AddSupplyButton = new System.Windows.Forms.Button();
		this.FirearmsTab = new System.Windows.Forms.TabPage();
		this.FirearmAccessoriesGroupBox = new System.Windows.Forms.GroupBox();
		this.FirearmAccessoriesCostDetailsGroupBox = new System.Windows.Forms.GroupBox();
		this.FirearmAccessoriesGrandTotalLabel = new System.Windows.Forms.Label();
		this.label43 = new System.Windows.Forms.Label();
		this.FirearmAccessoriesTotalShippingLabel = new System.Windows.Forms.Label();
		this.FirearmAccessoriesTotalTaxLabel = new System.Windows.Forms.Label();
		this.label49 = new System.Windows.Forms.Label();
		this.label50 = new System.Windows.Forms.Label();
		this.FirearmAccessoriesTotalCostLabel = new System.Windows.Forms.Label();
		this.FirearmAccessoriesCountLabel = new System.Windows.Forms.Label();
		this.label53 = new System.Windows.Forms.Label();
		this.label55 = new System.Windows.Forms.Label();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.FirearmsSuppressorFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsMagazineFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsLightFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsMagnifierFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsOtherFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsPartsFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsBipodFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsFurnitureFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsTriggerFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsLaserFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsRedDotFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsScopeFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmAccessoriesActionsGroupBox = new System.Windows.Forms.GroupBox();
		this.FirearmAccessoriesPrintButton = new System.Windows.Forms.Button();
		this.FirearmAccessoriesShowGroupsCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmAccessoriesShowAllCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmAccessoryAttachButton = new System.Windows.Forms.Button();
		this.RemoveFirearmAccessoryButton = new System.Windows.Forms.Button();
		this.AddFirearmAccessoryButton = new System.Windows.Forms.Button();
		this.EditFirearmAccessoryButton = new System.Windows.Forms.Button();
		this.ViewFirearmAccessoryButton = new System.Windows.Forms.Button();
		this.FirearmsGroupBox = new System.Windows.Forms.GroupBox();
		this.FirearmCollectionGroupBox = new System.Windows.Forms.GroupBox();
		this.FirearmCollectionOtherFeesLabel = new System.Windows.Forms.Label();
		this.FirearmCollectionTransferFeesLabel = new System.Windows.Forms.Label();
		this.label48 = new System.Windows.Forms.Label();
		this.label51 = new System.Windows.Forms.Label();
		this.FirearmCollectionGrandTotalLabel = new System.Windows.Forms.Label();
		this.FirearmCollectionTotalCostLabel = new System.Windows.Forms.Label();
		this.label58 = new System.Windows.Forms.Label();
		this.label59 = new System.Windows.Forms.Label();
		this.FirearmCollectionTotalShippingLabel = new System.Windows.Forms.Label();
		this.FirearmCollectionTotalTaxLabel = new System.Windows.Forms.Label();
		this.label62 = new System.Windows.Forms.Label();
		this.label63 = new System.Windows.Forms.Label();
		this.FirearmCollectionAccessoryCostLabel = new System.Windows.Forms.Label();
		this.FirearmCollectionCostLabel = new System.Windows.Forms.Label();
		this.label66 = new System.Windows.Forms.Label();
		this.label67 = new System.Windows.Forms.Label();
		this.FirearmCostDetailsGroupBox = new System.Windows.Forms.GroupBox();
		this.FirearmOtherFeesLabel = new System.Windows.Forms.Label();
		this.FirearmTransferFeesLabel = new System.Windows.Forms.Label();
		this.label44 = new System.Windows.Forms.Label();
		this.label47 = new System.Windows.Forms.Label();
		this.FirearmGrandTotalLabel = new System.Windows.Forms.Label();
		this.FirearmTotalCostsLabel = new System.Windows.Forms.Label();
		this.label45 = new System.Windows.Forms.Label();
		this.label46 = new System.Windows.Forms.Label();
		this.FirearmTotalShippingLabel = new System.Windows.Forms.Label();
		this.FirearmTotalTaxesLabel = new System.Windows.Forms.Label();
		this.label41 = new System.Windows.Forms.Label();
		this.label42 = new System.Windows.Forms.Label();
		this.FirearmAccessoryCostLabel = new System.Windows.Forms.Label();
		this.FirearmCostLabel = new System.Windows.Forms.Label();
		this.label27 = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.RemoveFirearmButton = new System.Windows.Forms.Button();
		this.AddFirearmButton = new System.Windows.Forms.Button();
		this.FirearmPrintOptionsGroupBox = new System.Windows.Forms.GroupBox();
		this.FirearmPrintSpecsCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmPrintDetailCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmPrintAllRadioButton = new System.Windows.Forms.RadioButton();
		this.FirearmPrintCheckedRadioButton = new System.Windows.Forms.RadioButton();
		this.FirearmPrintButton = new System.Windows.Forms.Button();
		this.EditFirearmButton = new System.Windows.Forms.Button();
		this.ViewFirearmButton = new System.Windows.Forms.Button();
		this.CalibersTab = new System.Windows.Forms.TabPage();
		this.HideUncheckedCalibersCheckBox = new System.Windows.Forms.CheckBox();
		this.CaliberCountLabel = new System.Windows.Forms.Label();
		this.ViewCaliberButton = new System.Windows.Forms.Button();
		this.RemoveCaliberButton = new System.Windows.Forms.Button();
		this.EditCaliberButton = new System.Windows.Forms.Button();
		this.AddCaliberButton = new System.Windows.Forms.Button();
		this.ManufacturersTab = new System.Windows.Forms.TabPage();
		this.ViewManufacturerButton = new System.Windows.Forms.Button();
		this.RemoveManufacturerButton = new System.Windows.Forms.Button();
		this.EditManufacturerButton = new System.Windows.Forms.Button();
		this.AddManufacturerButton = new System.Windows.Forms.Button();
		this.MainTabControl = new System.Windows.Forms.TabControl();
		this.ToolsTab = new System.Windows.Forms.TabPage();
		this.ViewToolButton = new System.Windows.Forms.Button();
		this.RemoveToolButton = new System.Windows.Forms.Button();
		this.EditToolButton = new System.Windows.Forms.Button();
		this.AddToolButton = new System.Windows.Forms.Button();
		this.ToolsCostsGroupBox = new System.Windows.Forms.GroupBox();
		this.ToolsGrandTotalLabel = new System.Windows.Forms.Label();
		this.label64 = new System.Windows.Forms.Label();
		this.ToolsTotalShippingLabel = new System.Windows.Forms.Label();
		this.ToolsTotalTaxLabel = new System.Windows.Forms.Label();
		this.label69 = new System.Windows.Forms.Label();
		this.label70 = new System.Windows.Forms.Label();
		this.ToolsTotalCostLabel = new System.Windows.Forms.Label();
		this.ToolsCountLabel = new System.Windows.Forms.Label();
		this.label73 = new System.Windows.Forms.Label();
		this.label74 = new System.Windows.Forms.Label();
		this.ToolsFiltersGroupBox = new System.Windows.Forms.GroupBox();
		this.ToolsShowGroupsCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsOtherFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsPressAccessoriesFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsCasePrepFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsDieAccessoriesFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsBooksFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsGunsmithingFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsCastingFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsMeasurementToolsFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsPowderToolsFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsDiesFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsPressesFilterCheckBox = new System.Windows.Forms.CheckBox();
		this.SupplyFirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.LoadDataFirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.BatchFirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.AmmunitionFirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.BallisticsFirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Button button = new System.Windows.Forms.Button();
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
		this.MainMenu.SuspendLayout();
		this.BallisticsTab.SuspendLayout();
		this.WindDriftChartGroup.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.WindageTurretUpDown).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.WindDriftChart).BeginInit();
		this.BulletDropChartGroup.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ElevationTurretUpDown).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.BulletDropChart).BeginInit();
		this.DropTableGroup.SuspendLayout();
		this.BallisticsDatabaseGroupBox.SuspendLayout();
		this.BallisticsInputDataGroupBox.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.AmmoTab.SuspendLayout();
		this.AmmunitionFiltersGroupBox.SuspendLayout();
		this.AmmoInventoryGroup.SuspendLayout();
		this.AmmoPrintOptionsGroupBox.SuspendLayout();
		this.BatchEditorTab.SuspendLayout();
		this.BatchEditorActionsGroupBox.SuspendLayout();
		this.BatchFiltersGroupBox.SuspendLayout();
		this.LoadDataTab.SuspendLayout();
		this.LoadDataFiltersGroupBox.SuspendLayout();
		this.groupBox5.SuspendLayout();
		this.SuppliesTab.SuspendLayout();
		this.groupBox4.SuspendLayout();
		this.SuppliesInventoryGroup.SuspendLayout();
		this.SuppliesPrintOptionsGroupBox.SuspendLayout();
		this.FirearmsTab.SuspendLayout();
		this.FirearmAccessoriesGroupBox.SuspendLayout();
		this.FirearmAccessoriesCostDetailsGroupBox.SuspendLayout();
		this.groupBox3.SuspendLayout();
		this.FirearmAccessoriesActionsGroupBox.SuspendLayout();
		this.FirearmsGroupBox.SuspendLayout();
		this.FirearmCollectionGroupBox.SuspendLayout();
		this.FirearmCostDetailsGroupBox.SuspendLayout();
		this.FirearmPrintOptionsGroupBox.SuspendLayout();
		this.CalibersTab.SuspendLayout();
		this.ManufacturersTab.SuspendLayout();
		this.MainTabControl.SuspendLayout();
		this.ToolsTab.SuspendLayout();
		this.ToolsCostsGroupBox.SuspendLayout();
		this.ToolsFiltersGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(307, 24);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label40";
		label.Size = new System.Drawing.Size(36, 13);
		label.TabIndex = 11;
		label.Text = "Bullet:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(372, 24);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label56";
		label2.Size = new System.Drawing.Size(61, 13);
		label2.TabIndex = 44;
		label2.Text = "HeadWind:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(472, 24);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label54";
		label3.Size = new System.Drawing.Size(58, 13);
		label3.TabIndex = 9;
		label3.Text = "Crosswind:";
		button.AutoSize = true;
		button.BackColor = System.Drawing.Color.Green;
		button.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		button.FlatAppearance.BorderSize = 0;
		button.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button.ForeColor = System.Drawing.Color.White;
		button.Location = new System.Drawing.Point(567, 70);
		button.Margin = new System.Windows.Forms.Padding(2);
		button.Name = "BallisticsKestrelButton";
		button.Size = new System.Drawing.Size(92, 23);
		button.TabIndex = 62;
		button.Text = "Kestrel Start";
		button.UseVisualStyleBackColor = false;
		button.Visible = false;
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(35, 51);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label39";
		label4.Size = new System.Drawing.Size(42, 13);
		label4.TabIndex = 3;
		label4.Text = "Caliber:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(6, 26);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label37";
		label5.Size = new System.Drawing.Size(71, 13);
		label5.TabIndex = 8;
		label5.Text = "Firearm Type:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(294, 49);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "BatchPowderLabel";
		label6.Size = new System.Drawing.Size(46, 13);
		label6.TabIndex = 14;
		label6.Text = "Powder:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(36, 49);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "BatchCaliberLabel";
		label7.Size = new System.Drawing.Size(42, 13);
		label7.TabIndex = 3;
		label7.Text = "Caliber:";
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.ForeColor = System.Drawing.SystemColors.ControlText;
		label8.Location = new System.Drawing.Point(6, 24);
		label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Name = "BatchFirearmTypeLabel";
		label8.Size = new System.Drawing.Size(71, 13);
		label8.TabIndex = 8;
		label8.Text = "Firearm Type:";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.ForeColor = System.Drawing.SystemColors.ControlText;
		label9.Location = new System.Drawing.Point(294, 49);
		label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label9.Name = "LoadDataFiltersPowderLabel";
		label9.Size = new System.Drawing.Size(46, 13);
		label9.TabIndex = 10;
		label9.Text = "Powder:";
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label10.ForeColor = System.Drawing.SystemColors.ControlText;
		label10.Location = new System.Drawing.Point(302, 24);
		label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label10.Name = "LoadDataFiltersBulletLabel";
		label10.Size = new System.Drawing.Size(36, 13);
		label10.TabIndex = 1;
		label10.Text = "Bullet:";
		label11.AutoSize = true;
		label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label11.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0, 1);
		label11.Location = new System.Drawing.Point(36, 49);
		label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label11.Name = "LoadDataFiltersCaliberlabel";
		label11.Size = new System.Drawing.Size(42, 13);
		label11.TabIndex = 7;
		label11.Text = "Caliber:";
		label12.AutoSize = true;
		label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label12.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0, 1);
		label12.Location = new System.Drawing.Point(6, 24);
		label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label12.Name = "LoadDataFiltersFirearmTypeLabel";
		label12.Size = new System.Drawing.Size(71, 13);
		label12.TabIndex = 5;
		label12.Text = "Firearm Type:";
		label13.AutoSize = true;
		label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label13.ForeColor = System.Drawing.SystemColors.ControlText;
		label13.Location = new System.Drawing.Point(10, 25);
		label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label13.Name = "label1";
		label13.Size = new System.Drawing.Size(69, 13);
		label13.TabIndex = 6;
		label13.Text = "Supply Type:";
		label14.AutoSize = true;
		label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label14.ForeColor = System.Drawing.SystemColors.ControlText;
		label14.Location = new System.Drawing.Point(250, 25);
		label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label14.Name = "label57";
		label14.Size = new System.Drawing.Size(71, 13);
		label14.TabIndex = 18;
		label14.Text = "Firearm Type:";
		label15.AutoSize = true;
		label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label15.ForeColor = System.Drawing.SystemColors.ControlText;
		label15.Location = new System.Drawing.Point(6, 81);
		label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label15.Name = "label60";
		label15.Size = new System.Drawing.Size(73, 13);
		label15.TabIndex = 20;
		label15.Text = "Manufacturer:";
		this.MainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.FileMenuItem, this.EditMenuItem, this.ViewMenuItem, this.ToolsMenuItem, this.HelpMenuItem });
		this.MainMenu.Location = new System.Drawing.Point(0, 0);
		this.MainMenu.Name = "MainMenu";
		this.MainMenu.Size = new System.Drawing.Size(1484, 24);
		this.MainMenu.TabIndex = 1;
		this.MainMenu.Text = "menuStrip1";
		this.FileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[13]
		{
			this.FileSaveMenuItem, this.FileExportMenuItem, this.FileImportMenuItem, this.toolStripSeparator1, this.FileBackupMenuItem, this.FileRestoreBackupMenuItem, this.toolStripSeparator3, this.FilePrintMenuItem, this.toolStripSeparator2, this.FilePreferencesMenuItem,
			this.toolStripSeparator6, this.FileResetDataMenuItem, this.FileExitMenuItem
		});
		this.FileMenuItem.Name = "FileMenuItem";
		this.FileMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F | System.Windows.Forms.Keys.Alt;
		this.FileMenuItem.Size = new System.Drawing.Size(37, 20);
		this.FileMenuItem.Text = "&File";
		this.FileSaveMenuItem.Name = "FileSaveMenuItem";
		this.FileSaveMenuItem.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
		this.FileSaveMenuItem.Size = new System.Drawing.Size(208, 22);
		this.FileSaveMenuItem.Text = "&Save";
		this.FileExportMenuItem.Name = "FileExportMenuItem";
		this.FileExportMenuItem.ShortcutKeys = System.Windows.Forms.Keys.X | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Control;
		this.FileExportMenuItem.Size = new System.Drawing.Size(208, 22);
		this.FileExportMenuItem.Text = "&Export";
		this.FileExportMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.FileImportMenuItem.Name = "FileImportMenuItem";
		this.FileImportMenuItem.ShortcutKeys = System.Windows.Forms.Keys.I | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Control;
		this.FileImportMenuItem.Size = new System.Drawing.Size(208, 22);
		this.FileImportMenuItem.Text = "&Import";
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(205, 6);
		this.FileBackupMenuItem.Name = "FileBackupMenuItem";
		this.FileBackupMenuItem.Size = new System.Drawing.Size(208, 22);
		this.FileBackupMenuItem.Text = "&Backup";
		this.FileRestoreBackupMenuItem.Name = "FileRestoreBackupMenuItem";
		this.FileRestoreBackupMenuItem.Size = new System.Drawing.Size(208, 22);
		this.FileRestoreBackupMenuItem.Text = "&Restore Backup";
		this.toolStripSeparator3.Name = "toolStripSeparator3";
		this.toolStripSeparator3.Size = new System.Drawing.Size(205, 6);
		this.FilePrintMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this.FilePrintAmmoListMenuItem, this.FilePrintAmmoShoppingListMenuItem, this.FilePrintFirearmsListMenuItem, this.FilePrintLoadShoppingListMenuItem, this.FilePrintSupplyListMenuItem, this.FilePrintSupplyShoppingListMenuItem, this.toolStripMenuItem1, this.FilePrintCostAnalysisMenuItem });
		this.FilePrintMenuItem.Name = "FilePrintMenuItem";
		this.FilePrintMenuItem.Size = new System.Drawing.Size(208, 22);
		this.FilePrintMenuItem.Text = "&Print";
		this.FilePrintAmmoListMenuItem.Name = "FilePrintAmmoListMenuItem";
		this.FilePrintAmmoListMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FilePrintAmmoListMenuItem.Text = "Ammo List";
		this.FilePrintAmmoShoppingListMenuItem.Name = "FilePrintAmmoShoppingListMenuItem";
		this.FilePrintAmmoShoppingListMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FilePrintAmmoShoppingListMenuItem.Text = "Ammo Shopping List";
		this.FilePrintFirearmsListMenuItem.Name = "FilePrintFirearmsListMenuItem";
		this.FilePrintFirearmsListMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FilePrintFirearmsListMenuItem.Text = "Firearms List";
		this.FilePrintLoadShoppingListMenuItem.Name = "FilePrintLoadShoppingListMenuItem";
		this.FilePrintLoadShoppingListMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FilePrintLoadShoppingListMenuItem.Text = "Load Shopping List";
		this.FilePrintSupplyListMenuItem.Name = "FilePrintSupplyListMenuItem";
		this.FilePrintSupplyListMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FilePrintSupplyListMenuItem.Text = "Supply List";
		this.FilePrintSupplyShoppingListMenuItem.Name = "FilePrintSupplyShoppingListMenuItem";
		this.FilePrintSupplyShoppingListMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FilePrintSupplyShoppingListMenuItem.Text = "Supply Shopping List";
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		this.toolStripMenuItem1.Size = new System.Drawing.Size(183, 6);
		this.FilePrintCostAnalysisMenuItem.Name = "FilePrintCostAnalysisMenuItem";
		this.FilePrintCostAnalysisMenuItem.Size = new System.Drawing.Size(186, 22);
		this.FilePrintCostAnalysisMenuItem.Text = "Cost Analysis";
		this.toolStripSeparator2.Name = "toolStripSeparator2";
		this.toolStripSeparator2.Size = new System.Drawing.Size(205, 6);
		this.FilePreferencesMenuItem.Name = "FilePreferencesMenuItem";
		this.FilePreferencesMenuItem.ShortcutKeys = System.Windows.Forms.Keys.P | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Control;
		this.FilePreferencesMenuItem.Size = new System.Drawing.Size(208, 22);
		this.FilePreferencesMenuItem.Text = "P&references";
		this.toolStripSeparator6.Name = "toolStripSeparator6";
		this.toolStripSeparator6.Size = new System.Drawing.Size(205, 6);
		this.FileResetDataMenuItem.Name = "FileResetDataMenuItem";
		this.FileResetDataMenuItem.Size = new System.Drawing.Size(208, 22);
		this.FileResetDataMenuItem.Text = "Reset Data";
		this.FileExitMenuItem.Name = "FileExitMenuItem";
		this.FileExitMenuItem.ShortcutKeys = System.Windows.Forms.Keys.X | System.Windows.Forms.Keys.Control;
		this.FileExitMenuItem.Size = new System.Drawing.Size(208, 22);
		this.FileExitMenuItem.Text = "E&xit";
		this.EditMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.EditNewMenuItem, this.EditEditMenuItem, this.EditRemoveMenuItem, this.EditInventoryActivityMenuItem });
		this.EditMenuItem.Name = "EditMenuItem";
		this.EditMenuItem.Size = new System.Drawing.Size(39, 20);
		this.EditMenuItem.Text = "&Edit";
		this.EditNewMenuItem.Name = "EditNewMenuItem";
		this.EditNewMenuItem.ShortcutKeys = System.Windows.Forms.Keys.N | System.Windows.Forms.Keys.Control;
		this.EditNewMenuItem.Size = new System.Drawing.Size(204, 22);
		this.EditNewMenuItem.Text = "New xxx";
		this.EditEditMenuItem.Name = "EditEditMenuItem";
		this.EditEditMenuItem.ShortcutKeys = System.Windows.Forms.Keys.E | System.Windows.Forms.Keys.Control;
		this.EditEditMenuItem.Size = new System.Drawing.Size(204, 22);
		this.EditEditMenuItem.Text = "Edit xxx";
		this.EditRemoveMenuItem.Name = "EditRemoveMenuItem";
		this.EditRemoveMenuItem.ShortcutKeys = System.Windows.Forms.Keys.R | System.Windows.Forms.Keys.Control;
		this.EditRemoveMenuItem.Size = new System.Drawing.Size(204, 22);
		this.EditRemoveMenuItem.Text = "&Remove xxx";
		this.EditInventoryActivityMenuItem.Name = "EditInventoryActivityMenuItem";
		this.EditInventoryActivityMenuItem.ShortcutKeys = System.Windows.Forms.Keys.I | System.Windows.Forms.Keys.Control;
		this.EditInventoryActivityMenuItem.Size = new System.Drawing.Size(204, 22);
		this.EditInventoryActivityMenuItem.Text = "Inventory Activity";
		this.ViewMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[12]
		{
			this.ViewViewMenuItem, this.ViewCheckedMenuItem, this.ViewInventoryActivityMenuItem, this.toolStripSeparator4, this.ViewManufacturersMenuItem, this.ViewCalibersMenuItem, this.ViewFirearmsMenuItem, this.ViewSuppliesMenuItem, this.ViewLoadDataMenuItem, this.ViewBatchEditorMenuItem,
			this.ViewAmmoMenuItem, this.ViewBallisticsMenuItem
		});
		this.ViewMenuItem.Name = "ViewMenuItem";
		this.ViewMenuItem.Size = new System.Drawing.Size(44, 20);
		this.ViewMenuItem.Text = "&View";
		this.ViewViewMenuItem.Name = "ViewViewMenuItem";
		this.ViewViewMenuItem.ShortcutKeys = System.Windows.Forms.Keys.V | System.Windows.Forms.Keys.Control;
		this.ViewViewMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewViewMenuItem.Text = "View xxx";
		this.ViewCheckedMenuItem.Name = "ViewCheckedMenuItem";
		this.ViewCheckedMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewCheckedMenuItem.Text = "Checked xxx &Only";
		this.ViewInventoryActivityMenuItem.Name = "ViewInventoryActivityMenuItem";
		this.ViewInventoryActivityMenuItem.ShortcutKeys = System.Windows.Forms.Keys.V | System.Windows.Forms.Keys.Alt;
		this.ViewInventoryActivityMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewInventoryActivityMenuItem.Text = "Inventory Activity";
		this.toolStripSeparator4.Name = "toolStripSeparator4";
		this.toolStripSeparator4.Size = new System.Drawing.Size(201, 6);
		this.ViewManufacturersMenuItem.Name = "ViewManufacturersMenuItem";
		this.ViewManufacturersMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F2;
		this.ViewManufacturersMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewManufacturersMenuItem.Text = "&Manufacturers";
		this.ViewCalibersMenuItem.Name = "ViewCalibersMenuItem";
		this.ViewCalibersMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F3;
		this.ViewCalibersMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewCalibersMenuItem.Text = "&Calibers";
		this.ViewFirearmsMenuItem.Name = "ViewFirearmsMenuItem";
		this.ViewFirearmsMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F4;
		this.ViewFirearmsMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewFirearmsMenuItem.Text = "&Firearms";
		this.ViewSuppliesMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.ViewBulletsMenuItem, this.ViewCasesMenuItem, this.ViewPowdersMenuItem, this.ViewPrimersMenuItem });
		this.ViewSuppliesMenuItem.Name = "ViewSuppliesMenuItem";
		this.ViewSuppliesMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewSuppliesMenuItem.Text = "Supplies";
		this.ViewBulletsMenuItem.Name = "ViewBulletsMenuItem";
		this.ViewBulletsMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F5;
		this.ViewBulletsMenuItem.Size = new System.Drawing.Size(170, 22);
		this.ViewBulletsMenuItem.Text = "&Bullets";
		this.ViewCasesMenuItem.Name = "ViewCasesMenuItem";
		this.ViewCasesMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F5 | System.Windows.Forms.Keys.Control;
		this.ViewCasesMenuItem.Size = new System.Drawing.Size(170, 22);
		this.ViewCasesMenuItem.Text = "&Cases";
		this.ViewPowdersMenuItem.Name = "ViewPowdersMenuItem";
		this.ViewPowdersMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F5 | System.Windows.Forms.Keys.Shift;
		this.ViewPowdersMenuItem.Size = new System.Drawing.Size(170, 22);
		this.ViewPowdersMenuItem.Text = "&Powders";
		this.ViewPrimersMenuItem.Name = "ViewPrimersMenuItem";
		this.ViewPrimersMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F5 | System.Windows.Forms.Keys.Alt;
		this.ViewPrimersMenuItem.Size = new System.Drawing.Size(170, 22);
		this.ViewPrimersMenuItem.Text = "P&rimers";
		this.ViewLoadDataMenuItem.Name = "ViewLoadDataMenuItem";
		this.ViewLoadDataMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F6;
		this.ViewLoadDataMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewLoadDataMenuItem.Text = "&Loads";
		this.ViewBatchEditorMenuItem.Name = "ViewBatchEditorMenuItem";
		this.ViewBatchEditorMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F7;
		this.ViewBatchEditorMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewBatchEditorMenuItem.Text = "&Batches";
		this.ViewAmmoMenuItem.Name = "ViewAmmoMenuItem";
		this.ViewAmmoMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F8;
		this.ViewAmmoMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewAmmoMenuItem.Text = "&Ammo";
		this.ViewBallisticsMenuItem.Name = "ViewBallisticsMenuItem";
		this.ViewBallisticsMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F9;
		this.ViewBallisticsMenuItem.Size = new System.Drawing.Size(204, 22);
		this.ViewBallisticsMenuItem.Text = "Ba&llistics";
		this.ToolsMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.ToolsStabilityCalculatorMenuItem, this.ToolsConversionCalculatorMenuItem, this.ToolsSAAMIWebsiteMenuItem, this.ToolsTargetCalculatorMenuItem, this.toolStripSeparator10, this.ToolsIntegrityCheckerMenuItem });
		this.ToolsMenuItem.Name = "ToolsMenuItem";
		this.ToolsMenuItem.Size = new System.Drawing.Size(46, 20);
		this.ToolsMenuItem.Text = "&Tools";
		this.ToolsStabilityCalculatorMenuItem.Name = "ToolsStabilityCalculatorMenuItem";
		this.ToolsStabilityCalculatorMenuItem.Size = new System.Drawing.Size(216, 22);
		this.ToolsStabilityCalculatorMenuItem.Text = "Bullet &Stability Calculator";
		this.ToolsConversionCalculatorMenuItem.Name = "ToolsConversionCalculatorMenuItem";
		this.ToolsConversionCalculatorMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F12;
		this.ToolsConversionCalculatorMenuItem.Size = new System.Drawing.Size(216, 22);
		this.ToolsConversionCalculatorMenuItem.Text = "Conversion &Calculator";
		this.ToolsSAAMIWebsiteMenuItem.Name = "ToolsSAAMIWebsiteMenuItem";
		this.ToolsSAAMIWebsiteMenuItem.Size = new System.Drawing.Size(216, 22);
		this.ToolsSAAMIWebsiteMenuItem.Text = "SAAMI Website";
		this.ToolsTargetCalculatorMenuItem.Name = "ToolsTargetCalculatorMenuItem";
		this.ToolsTargetCalculatorMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F11;
		this.ToolsTargetCalculatorMenuItem.Size = new System.Drawing.Size(216, 22);
		this.ToolsTargetCalculatorMenuItem.Text = "&Target Calculator";
		this.toolStripSeparator10.Name = "toolStripSeparator10";
		this.toolStripSeparator10.Size = new System.Drawing.Size(213, 6);
		this.ToolsIntegrityCheckerMenuItem.Name = "ToolsIntegrityCheckerMenuItem";
		this.ToolsIntegrityCheckerMenuItem.Size = new System.Drawing.Size(216, 22);
		this.ToolsIntegrityCheckerMenuItem.Text = "Data &Integrity Checker";
		this.HelpMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.HelpHomeMenuItem, this.HelpSupportForumMenuItem, this.HelpVideoMenuItem, this.HelpNotesMenuItem, this.toolStripSeparator8, this.HelpProgramUpdateMenuItem, this.HelpDataUpdateMenuItem, this.toolStripSeparator5, this.HelpAboutMenuItem });
		this.HelpMenuItem.Name = "HelpMenuItem";
		this.HelpMenuItem.Size = new System.Drawing.Size(44, 20);
		this.HelpMenuItem.Text = "&Help";
		this.HelpHomeMenuItem.Name = "HelpHomeMenuItem";
		this.HelpHomeMenuItem.Size = new System.Drawing.Size(264, 22);
		this.HelpHomeMenuItem.Text = "Reloader's WorkShop Home";
		this.HelpSupportForumMenuItem.Name = "HelpSupportForumMenuItem";
		this.HelpSupportForumMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F1 | System.Windows.Forms.Keys.Alt;
		this.HelpSupportForumMenuItem.Size = new System.Drawing.Size(264, 22);
		this.HelpSupportForumMenuItem.Text = "Contact &Support";
		this.HelpVideoMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.HelpVideoBulletSelectionMenuItem, this.HelpVideoCrimpingMenuItem, this.HelpVideoSDBCMenuItem, this.HelpVideoHeadspaceMenuItem, this.toolStripSeparator9, this.HelpVideoRWMenuItem });
		this.HelpVideoMenuItem.Name = "HelpVideoMenuItem";
		this.HelpVideoMenuItem.Size = new System.Drawing.Size(264, 22);
		this.HelpVideoMenuItem.Text = "&Video Tutorials";
		this.HelpVideoBulletSelectionMenuItem.Name = "HelpVideoBulletSelectionMenuItem";
		this.HelpVideoBulletSelectionMenuItem.Size = new System.Drawing.Size(283, 22);
		this.HelpVideoBulletSelectionMenuItem.Text = "Bullet Selection";
		this.HelpVideoCrimpingMenuItem.Name = "HelpVideoCrimpingMenuItem";
		this.HelpVideoCrimpingMenuItem.Size = new System.Drawing.Size(283, 22);
		this.HelpVideoCrimpingMenuItem.Text = "Crimping Handgun and Rifle Cartridges";
		this.HelpVideoSDBCMenuItem.Name = "HelpVideoSDBCMenuItem";
		this.HelpVideoSDBCMenuItem.Size = new System.Drawing.Size(283, 22);
		this.HelpVideoSDBCMenuItem.Text = "Sectional Density && Ballistic Coefficient";
		this.HelpVideoHeadspaceMenuItem.Name = "HelpVideoHeadspaceMenuItem";
		this.HelpVideoHeadspaceMenuItem.Size = new System.Drawing.Size(283, 22);
		this.HelpVideoHeadspaceMenuItem.Text = "Understanding Headspace";
		this.toolStripSeparator9.Name = "toolStripSeparator9";
		this.toolStripSeparator9.Size = new System.Drawing.Size(280, 6);
		this.HelpVideoRWMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.HelpVideoRWOperationMenuItem, this.HelpVideoRWLoadDataMenuItem, this.HelpVideoRWBatchEditorMenuItem, this.HelpVideoRWInventoryMenuItem, this.HelpVideoRWBallisticsCalculatorMenuItem, this.HelpVideoRWTargetCalculatorMenuItem, this.HelpVideoRWCrossUseMenuItem, this.HelpVideoRWExportingDataMenuItem, this.HelpVideoRWSettingJumpMenuItem });
		this.HelpVideoRWMenuItem.Name = "HelpVideoRWMenuItem";
		this.HelpVideoRWMenuItem.Size = new System.Drawing.Size(283, 22);
		this.HelpVideoRWMenuItem.Text = "Reloader's WorkShop";
		this.HelpVideoRWOperationMenuItem.Name = "HelpVideoRWOperationMenuItem";
		this.HelpVideoRWOperationMenuItem.Size = new System.Drawing.Size(282, 22);
		this.HelpVideoRWOperationMenuItem.Text = "Part 1 - General Operation";
		this.HelpVideoRWLoadDataMenuItem.Name = "HelpVideoRWLoadDataMenuItem";
		this.HelpVideoRWLoadDataMenuItem.Size = new System.Drawing.Size(282, 22);
		this.HelpVideoRWLoadDataMenuItem.Text = "Part 2 - Load Data";
		this.HelpVideoRWBatchEditorMenuItem.Name = "HelpVideoRWBatchEditorMenuItem";
		this.HelpVideoRWBatchEditorMenuItem.Size = new System.Drawing.Size(282, 22);
		this.HelpVideoRWBatchEditorMenuItem.Text = "Part 2a - Batch Editor";
		this.HelpVideoRWInventoryMenuItem.Name = "HelpVideoRWInventoryMenuItem";
		this.HelpVideoRWInventoryMenuItem.Size = new System.Drawing.Size(282, 22);
		this.HelpVideoRWInventoryMenuItem.Text = "Part 3 - Inventory Control";
		this.HelpVideoRWBallisticsCalculatorMenuItem.Name = "HelpVideoRWBallisticsCalculatorMenuItem";
		this.HelpVideoRWBallisticsCalculatorMenuItem.Size = new System.Drawing.Size(282, 22);
		this.HelpVideoRWBallisticsCalculatorMenuItem.Text = "Part 4 - Ballistics Calculator";
		this.HelpVideoRWTargetCalculatorMenuItem.Name = "HelpVideoRWTargetCalculatorMenuItem";
		this.HelpVideoRWTargetCalculatorMenuItem.Size = new System.Drawing.Size(282, 22);
		this.HelpVideoRWTargetCalculatorMenuItem.Text = "Part 5 - Target Calculator";
		this.HelpVideoRWCrossUseMenuItem.Name = "HelpVideoRWCrossUseMenuItem";
		this.HelpVideoRWCrossUseMenuItem.Size = new System.Drawing.Size(282, 22);
		this.HelpVideoRWCrossUseMenuItem.Text = "Part 6 - How to Cross-Use Components";
		this.HelpVideoRWExportingDataMenuItem.Name = "HelpVideoRWExportingDataMenuItem";
		this.HelpVideoRWExportingDataMenuItem.Size = new System.Drawing.Size(282, 22);
		this.HelpVideoRWExportingDataMenuItem.Text = "Part 6a - Exporting Data";
		this.HelpVideoRWSettingJumpMenuItem.Name = "HelpVideoRWSettingJumpMenuItem";
		this.HelpVideoRWSettingJumpMenuItem.Size = new System.Drawing.Size(282, 22);
		this.HelpVideoRWSettingJumpMenuItem.Text = "Part 6b - Setting \"Jump\" in Batches";
		this.HelpNotesMenuItem.Name = "HelpNotesMenuItem";
		this.HelpNotesMenuItem.Size = new System.Drawing.Size(264, 22);
		this.HelpNotesMenuItem.Text = "Show Release &Notes";
		this.toolStripSeparator8.Name = "toolStripSeparator8";
		this.toolStripSeparator8.Size = new System.Drawing.Size(261, 6);
		this.HelpProgramUpdateMenuItem.Name = "HelpProgramUpdateMenuItem";
		this.HelpProgramUpdateMenuItem.Size = new System.Drawing.Size(264, 22);
		this.HelpProgramUpdateMenuItem.Text = "Check for &Program Updates";
		this.HelpDataUpdateMenuItem.Name = "HelpDataUpdateMenuItem";
		this.HelpDataUpdateMenuItem.Size = new System.Drawing.Size(264, 22);
		this.HelpDataUpdateMenuItem.Text = "Check for &Data Updates";
		this.toolStripSeparator5.Name = "toolStripSeparator5";
		this.toolStripSeparator5.Size = new System.Drawing.Size(261, 6);
		this.HelpAboutMenuItem.Name = "HelpAboutMenuItem";
		this.HelpAboutMenuItem.ShortcutKeys = System.Windows.Forms.Keys.A | System.Windows.Forms.Keys.Control;
		this.HelpAboutMenuItem.Size = new System.Drawing.Size(264, 22);
		this.HelpAboutMenuItem.Text = "&About Reloader's WorkShop";
		this.checkBox1.Location = new System.Drawing.Point(0, 0);
		this.checkBox1.Name = "checkBox1";
		this.checkBox1.Size = new System.Drawing.Size(104, 24);
		this.checkBox1.TabIndex = 0;
		this.checkBox2.Location = new System.Drawing.Point(0, 0);
		this.checkBox2.Name = "checkBox2";
		this.checkBox2.Size = new System.Drawing.Size(104, 24);
		this.checkBox2.TabIndex = 0;
		this.radioButton1.Location = new System.Drawing.Point(0, 0);
		this.radioButton1.Name = "radioButton1";
		this.radioButton1.Size = new System.Drawing.Size(104, 24);
		this.radioButton1.TabIndex = 0;
		this.radioButton2.Location = new System.Drawing.Point(0, 0);
		this.radioButton2.Name = "radioButton2";
		this.radioButton2.Size = new System.Drawing.Size(104, 24);
		this.radioButton2.TabIndex = 0;
		this.button1.Location = new System.Drawing.Point(0, 0);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(75, 23);
		this.button1.TabIndex = 0;
		this.BallisticsTab.AutoScroll = true;
		this.BallisticsTab.Controls.Add(this.WindDriftChartGroup);
		this.BallisticsTab.Controls.Add(this.BulletDropChartGroup);
		this.BallisticsTab.Controls.Add(this.DropTableGroup);
		this.BallisticsTab.Controls.Add(this.BallisticsDatabaseGroupBox);
		this.BallisticsTab.Controls.Add(this.BallisticsInputDataGroupBox);
		this.BallisticsTab.Location = new System.Drawing.Point(4, 22);
		this.BallisticsTab.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsTab.Name = "BallisticsTab";
		this.BallisticsTab.Size = new System.Drawing.Size(1465, 1025);
		this.BallisticsTab.TabIndex = 7;
		this.BallisticsTab.Text = "Ballistics";
		this.BallisticsTab.ToolTipText = "Get ballistics data (drop charts) for your loads.";
		this.BallisticsTab.UseVisualStyleBackColor = true;
		this.WindDriftChartGroup.BackColor = System.Drawing.SystemColors.Control;
		this.WindDriftChartGroup.Controls.Add(this.label6);
		this.WindDriftChartGroup.Controls.Add(this.ResetWindageTurretButton);
		this.WindDriftChartGroup.Controls.Add(this.DriftTurretTypeLabel);
		this.WindDriftChartGroup.Controls.Add(this.label23);
		this.WindDriftChartGroup.Controls.Add(this.WindageTurretUpDown);
		this.WindDriftChartGroup.Controls.Add(this.ReferenceDataDriftLegendLabel);
		this.WindDriftChartGroup.Controls.Add(this.CurrentDataDriftLegendLabel);
		this.WindDriftChartGroup.Controls.Add(this.ShowWindDriftRangeMarkersCheckBox);
		this.WindDriftChartGroup.Controls.Add(this.WindDriftChart);
		this.WindDriftChartGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.WindDriftChartGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.WindDriftChartGroup.Location = new System.Drawing.Point(7, 780);
		this.WindDriftChartGroup.Name = "WindDriftChartGroup";
		this.WindDriftChartGroup.Size = new System.Drawing.Size(1444, 315);
		this.WindDriftChartGroup.TabIndex = 4;
		this.WindDriftChartGroup.TabStop = false;
		this.WindDriftChartGroup.Text = "Wind Drift Chart";
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label6.Location = new System.Drawing.Point(604, 264);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(124, 13);
		this.label6.TabIndex = 55;
		this.label6.Text = "(Pos = Left, Neg = Right)";
		this.ResetWindageTurretButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ResetWindageTurretButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ResetWindageTurretButton.Location = new System.Drawing.Point(736, 269);
		this.ResetWindageTurretButton.Name = "ResetWindageTurretButton";
		this.ResetWindageTurretButton.Size = new System.Drawing.Size(75, 23);
		this.ResetWindageTurretButton.TabIndex = 19;
		this.ResetWindageTurretButton.Text = "Reset";
		this.ResetWindageTurretButton.UseVisualStyleBackColor = true;
		this.DriftTurretTypeLabel.AutoSize = true;
		this.DriftTurretTypeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DriftTurretTypeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DriftTurretTypeLabel.Location = new System.Drawing.Point(799, 247);
		this.DriftTurretTypeLabel.Name = "DriftTurretTypeLabel";
		this.DriftTurretTypeLabel.Size = new System.Drawing.Size(31, 13);
		this.DriftTurretTypeLabel.TabIndex = 18;
		this.DriftTurretTypeLabel.Text = "MOA";
		this.label23.AutoSize = true;
		this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label23.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label23.Location = new System.Drawing.Point(615, 247);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(115, 13);
		this.label23.TabIndex = 17;
		this.label23.Text = "Windage Turret Clicks:";
		this.WindageTurretUpDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.WindageTurretUpDown.Location = new System.Drawing.Point(736, 245);
		this.WindageTurretUpDown.Name = "WindageTurretUpDown";
		this.WindageTurretUpDown.Size = new System.Drawing.Size(57, 20);
		this.WindageTurretUpDown.TabIndex = 0;
		this.ReferenceDataDriftLegendLabel.AutoSize = true;
		this.ReferenceDataDriftLegendLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ReferenceDataDriftLegendLabel.ForeColor = System.Drawing.Color.Red;
		this.ReferenceDataDriftLegendLabel.Location = new System.Drawing.Point(13, 269);
		this.ReferenceDataDriftLegendLabel.Name = "ReferenceDataDriftLegendLabel";
		this.ReferenceDataDriftLegendLabel.Size = new System.Drawing.Size(97, 13);
		this.ReferenceDataDriftLegendLabel.TabIndex = 10;
		this.ReferenceDataDriftLegendLabel.Text = "Reference Data";
		this.CurrentDataDriftLegendLabel.AutoSize = true;
		this.CurrentDataDriftLegendLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CurrentDataDriftLegendLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CurrentDataDriftLegendLabel.Location = new System.Drawing.Point(31, 247);
		this.CurrentDataDriftLegendLabel.Name = "CurrentDataDriftLegendLabel";
		this.CurrentDataDriftLegendLabel.Size = new System.Drawing.Size(79, 13);
		this.CurrentDataDriftLegendLabel.TabIndex = 8;
		this.CurrentDataDriftLegendLabel.Text = "Current Data";
		this.ShowWindDriftRangeMarkersCheckBox.AutoSize = true;
		this.ShowWindDriftRangeMarkersCheckBox.Checked = true;
		this.ShowWindDriftRangeMarkersCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowWindDriftRangeMarkersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShowWindDriftRangeMarkersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShowWindDriftRangeMarkersCheckBox.Location = new System.Drawing.Point(1107, 246);
		this.ShowWindDriftRangeMarkersCheckBox.Name = "ShowWindDriftRangeMarkersCheckBox";
		this.ShowWindDriftRangeMarkersCheckBox.Size = new System.Drawing.Size(129, 17);
		this.ShowWindDriftRangeMarkersCheckBox.TabIndex = 1;
		this.ShowWindDriftRangeMarkersCheckBox.Text = "Show Range Markers";
		this.ShowWindDriftRangeMarkersCheckBox.UseVisualStyleBackColor = true;
		this.WindDriftChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.WindDriftChart.Location = new System.Drawing.Point(6, 30);
		this.WindDriftChart.Name = "WindDriftChart";
		this.WindDriftChart.Size = new System.Drawing.Size(1426, 210);
		this.WindDriftChart.TabIndex = 0;
		this.WindDriftChart.TabStop = false;
		this.BulletDropChartGroup.BackColor = System.Drawing.SystemColors.Control;
		this.BulletDropChartGroup.Controls.Add(this.BallisticsSoundSpeedLabel);
		this.BulletDropChartGroup.Controls.Add(this.label35);
		this.BulletDropChartGroup.Controls.Add(this.label5);
		this.BulletDropChartGroup.Controls.Add(this.ResetElevationTurretButton);
		this.BulletDropChartGroup.Controls.Add(this.TurretTypeLabel);
		this.BulletDropChartGroup.Controls.Add(this.BallisticsMuzzleHeightLabel);
		this.BulletDropChartGroup.Controls.Add(this.label21);
		this.BulletDropChartGroup.Controls.Add(this.ElevationTurretUpDown);
		this.BulletDropChartGroup.Controls.Add(this.ShowTransonicMarkersCheckBox);
		this.BulletDropChartGroup.Controls.Add(this.ShowApexMarkerCheckBox);
		this.BulletDropChartGroup.Controls.Add(this.ReferenceDataLegendLabel);
		this.BulletDropChartGroup.Controls.Add(this.CurrentDataLegendLabel);
		this.BulletDropChartGroup.Controls.Add(this.ShowGroundStrikeMarkerCheckBox);
		this.BulletDropChartGroup.Controls.Add(this.ShowDropChartRangeMarkersCheckBox);
		this.BulletDropChartGroup.Controls.Add(this.BulletDropChart);
		this.BulletDropChartGroup.Controls.Add(this.label4);
		this.BulletDropChartGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDropChartGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.BulletDropChartGroup.Location = new System.Drawing.Point(7, 475);
		this.BulletDropChartGroup.Name = "BulletDropChartGroup";
		this.BulletDropChartGroup.Size = new System.Drawing.Size(1444, 299);
		this.BulletDropChartGroup.TabIndex = 3;
		this.BulletDropChartGroup.TabStop = false;
		this.BulletDropChartGroup.Text = "Bullet Drop Chart";
		this.BallisticsSoundSpeedLabel.AutoSize = true;
		this.BallisticsSoundSpeedLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsSoundSpeedLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsSoundSpeedLabel.Location = new System.Drawing.Point(983, 269);
		this.BallisticsSoundSpeedLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BallisticsSoundSpeedLabel.Name = "BallisticsSoundSpeedLabel";
		this.BallisticsSoundSpeedLabel.Size = new System.Drawing.Size(74, 13);
		this.BallisticsSoundSpeedLabel.TabIndex = 56;
		this.BallisticsSoundSpeedLabel.Text = "1132.22 fps";
		this.label35.AutoSize = true;
		this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label35.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label35.Location = new System.Drawing.Point(892, 269);
		this.label35.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label35.Name = "label35";
		this.label35.Size = new System.Drawing.Size(87, 13);
		this.label35.TabIndex = 55;
		this.label35.Text = "Speed of Sound:";
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label5.Location = new System.Drawing.Point(607, 264);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(123, 13);
		this.label5.TabIndex = 54;
		this.label5.Text = "(Pos = Up, Neg = Down)";
		this.ResetElevationTurretButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ResetElevationTurretButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ResetElevationTurretButton.Location = new System.Drawing.Point(736, 269);
		this.ResetElevationTurretButton.Name = "ResetElevationTurretButton";
		this.ResetElevationTurretButton.Size = new System.Drawing.Size(75, 23);
		this.ResetElevationTurretButton.TabIndex = 1;
		this.ResetElevationTurretButton.Text = "Reset";
		this.ResetElevationTurretButton.UseVisualStyleBackColor = true;
		this.TurretTypeLabel.AutoSize = true;
		this.TurretTypeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TurretTypeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TurretTypeLabel.Location = new System.Drawing.Point(799, 247);
		this.TurretTypeLabel.Name = "TurretTypeLabel";
		this.TurretTypeLabel.Size = new System.Drawing.Size(31, 13);
		this.TurretTypeLabel.TabIndex = 14;
		this.TurretTypeLabel.Text = "MOA";
		this.BallisticsMuzzleHeightLabel.AutoSize = true;
		this.BallisticsMuzzleHeightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsMuzzleHeightLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsMuzzleHeightLabel.Location = new System.Drawing.Point(983, 247);
		this.BallisticsMuzzleHeightLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BallisticsMuzzleHeightLabel.Name = "BallisticsMuzzleHeightLabel";
		this.BallisticsMuzzleHeightLabel.Size = new System.Drawing.Size(39, 13);
		this.BallisticsMuzzleHeightLabel.TabIndex = 53;
		this.BallisticsMuzzleHeightLabel.Text = "60 in.";
		this.label21.AutoSize = true;
		this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label21.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label21.Location = new System.Drawing.Point(614, 247);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(116, 13);
		this.label21.TabIndex = 13;
		this.label21.Text = "Elevation Turret Clicks:";
		this.ElevationTurretUpDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ElevationTurretUpDown.Location = new System.Drawing.Point(736, 245);
		this.ElevationTurretUpDown.Name = "ElevationTurretUpDown";
		this.ElevationTurretUpDown.Size = new System.Drawing.Size(57, 20);
		this.ElevationTurretUpDown.TabIndex = 0;
		this.ShowTransonicMarkersCheckBox.AutoSize = true;
		this.ShowTransonicMarkersCheckBox.Checked = true;
		this.ShowTransonicMarkersCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowTransonicMarkersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShowTransonicMarkersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShowTransonicMarkersCheckBox.Location = new System.Drawing.Point(1285, 269);
		this.ShowTransonicMarkersCheckBox.Name = "ShowTransonicMarkersCheckBox";
		this.ShowTransonicMarkersCheckBox.Size = new System.Drawing.Size(144, 17);
		this.ShowTransonicMarkersCheckBox.TabIndex = 5;
		this.ShowTransonicMarkersCheckBox.Text = "Show Transonic Markers";
		this.ShowTransonicMarkersCheckBox.UseVisualStyleBackColor = true;
		this.ShowApexMarkerCheckBox.AutoSize = true;
		this.ShowApexMarkerCheckBox.Checked = true;
		this.ShowApexMarkerCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowApexMarkerCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShowApexMarkerCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShowApexMarkerCheckBox.Location = new System.Drawing.Point(1285, 246);
		this.ShowApexMarkerCheckBox.Name = "ShowApexMarkerCheckBox";
		this.ShowApexMarkerCheckBox.Size = new System.Drawing.Size(129, 17);
		this.ShowApexMarkerCheckBox.TabIndex = 4;
		this.ShowApexMarkerCheckBox.Text = "Show Apogee Marker";
		this.ShowApexMarkerCheckBox.UseVisualStyleBackColor = true;
		this.ReferenceDataLegendLabel.AutoSize = true;
		this.ReferenceDataLegendLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ReferenceDataLegendLabel.ForeColor = System.Drawing.Color.Red;
		this.ReferenceDataLegendLabel.Location = new System.Drawing.Point(13, 269);
		this.ReferenceDataLegendLabel.Name = "ReferenceDataLegendLabel";
		this.ReferenceDataLegendLabel.Size = new System.Drawing.Size(97, 13);
		this.ReferenceDataLegendLabel.TabIndex = 7;
		this.ReferenceDataLegendLabel.Text = "Reference Data";
		this.CurrentDataLegendLabel.AutoSize = true;
		this.CurrentDataLegendLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CurrentDataLegendLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CurrentDataLegendLabel.Location = new System.Drawing.Point(31, 247);
		this.CurrentDataLegendLabel.Name = "CurrentDataLegendLabel";
		this.CurrentDataLegendLabel.Size = new System.Drawing.Size(79, 13);
		this.CurrentDataLegendLabel.TabIndex = 5;
		this.CurrentDataLegendLabel.Text = "Current Data";
		this.ShowGroundStrikeMarkerCheckBox.AutoSize = true;
		this.ShowGroundStrikeMarkerCheckBox.Checked = true;
		this.ShowGroundStrikeMarkerCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowGroundStrikeMarkerCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShowGroundStrikeMarkerCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShowGroundStrikeMarkerCheckBox.Location = new System.Drawing.Point(1105, 269);
		this.ShowGroundStrikeMarkerCheckBox.Name = "ShowGroundStrikeMarkerCheckBox";
		this.ShowGroundStrikeMarkerCheckBox.Size = new System.Drawing.Size(157, 17);
		this.ShowGroundStrikeMarkerCheckBox.TabIndex = 3;
		this.ShowGroundStrikeMarkerCheckBox.Text = "Show Ground Strike Marker";
		this.ShowGroundStrikeMarkerCheckBox.UseVisualStyleBackColor = true;
		this.ShowDropChartRangeMarkersCheckBox.AutoSize = true;
		this.ShowDropChartRangeMarkersCheckBox.Checked = true;
		this.ShowDropChartRangeMarkersCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ShowDropChartRangeMarkersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShowDropChartRangeMarkersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShowDropChartRangeMarkersCheckBox.Location = new System.Drawing.Point(1107, 246);
		this.ShowDropChartRangeMarkersCheckBox.Name = "ShowDropChartRangeMarkersCheckBox";
		this.ShowDropChartRangeMarkersCheckBox.Size = new System.Drawing.Size(129, 17);
		this.ShowDropChartRangeMarkersCheckBox.TabIndex = 2;
		this.ShowDropChartRangeMarkersCheckBox.Text = "Show Range Markers";
		this.ShowDropChartRangeMarkersCheckBox.UseVisualStyleBackColor = true;
		this.BulletDropChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.BulletDropChart.Location = new System.Drawing.Point(6, 30);
		this.BulletDropChart.Name = "BulletDropChart";
		this.BulletDropChart.Size = new System.Drawing.Size(1426, 210);
		this.BulletDropChart.TabIndex = 0;
		this.BulletDropChart.TabStop = false;
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label4.Location = new System.Drawing.Point(902, 247);
		this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(77, 13);
		this.label4.TabIndex = 49;
		this.label4.Text = "Muzzle Height:";
		this.DropTableGroup.BackColor = System.Drawing.SystemColors.Control;
		this.DropTableGroup.Controls.Add(this.BallisticsPrintButton);
		this.DropTableGroup.Controls.Add(this.BallisticsUseSFCheckBox);
		this.DropTableGroup.Controls.Add(this.CompareToReferenceBulletCheckBox);
		this.DropTableGroup.Controls.Add(this.BallisticsListView);
		this.DropTableGroup.Controls.Add(this.label17);
		this.DropTableGroup.Controls.Add(this.MuzzleVelocityMeasurementLabel);
		this.DropTableGroup.Controls.Add(this.BallisticsMuzzleVelocityTextBox);
		this.DropTableGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DropTableGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.DropTableGroup.Location = new System.Drawing.Point(711, 0);
		this.DropTableGroup.Name = "DropTableGroup";
		this.DropTableGroup.Size = new System.Drawing.Size(740, 469);
		this.DropTableGroup.TabIndex = 2;
		this.DropTableGroup.TabStop = false;
		this.DropTableGroup.Text = "Bullet Trajectory Table";
		this.BallisticsPrintButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsPrintButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsPrintButton.Location = new System.Drawing.Point(333, 414);
		this.BallisticsPrintButton.Name = "BallisticsPrintButton";
		this.BallisticsPrintButton.Size = new System.Drawing.Size(75, 23);
		this.BallisticsPrintButton.TabIndex = 11;
		this.BallisticsPrintButton.Text = "Print";
		this.BallisticsPrintButton.UseVisualStyleBackColor = true;
		this.BallisticsUseSFCheckBox.AutoSize = true;
		this.BallisticsUseSFCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsUseSFCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsUseSFCheckBox.Location = new System.Drawing.Point(538, 443);
		this.BallisticsUseSFCheckBox.Name = "BallisticsUseSFCheckBox";
		this.BallisticsUseSFCheckBox.Size = new System.Drawing.Size(142, 17);
		this.BallisticsUseSFCheckBox.TabIndex = 1;
		this.BallisticsUseSFCheckBox.Text = "Calculate Stability Factor";
		this.BallisticsUseSFCheckBox.UseVisualStyleBackColor = true;
		this.CompareToReferenceBulletCheckBox.AutoSize = true;
		this.CompareToReferenceBulletCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CompareToReferenceBulletCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CompareToReferenceBulletCheckBox.Location = new System.Drawing.Point(538, 418);
		this.CompareToReferenceBulletCheckBox.Name = "CompareToReferenceBulletCheckBox";
		this.CompareToReferenceBulletCheckBox.Size = new System.Drawing.Size(163, 17);
		this.CompareToReferenceBulletCheckBox.TabIndex = 2;
		this.CompareToReferenceBulletCheckBox.Text = "Compare To Reference Data";
		this.CompareToReferenceBulletCheckBox.UseVisualStyleBackColor = true;
		this.BallisticsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[11]
		{
			this.RangeHeader, this.DropHeader, this.DropMOAHeader, this.WindDriftHeader, this.WindDriftMOAHeader, this.VelocityHeader, this.EnergyHeader, this.TimeOfFlightHeader, this.ScopeClickHeader, this.SFHeader,
			this.AdjBCHeader
		});
		this.BallisticsListView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsListView.FullRowSelect = true;
		this.BallisticsListView.GridLines = true;
		this.BallisticsListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.BallisticsListView.HideSelection = false;
		this.BallisticsListView.Location = new System.Drawing.Point(6, 27);
		this.BallisticsListView.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsListView.MultiSelect = false;
		this.BallisticsListView.Name = "BallisticsListView";
		this.BallisticsListView.Size = new System.Drawing.Size(720, 377);
		this.BallisticsListView.TabIndex = 2;
		this.BallisticsListView.UseCompatibleStateImageBehavior = false;
		this.BallisticsListView.View = System.Windows.Forms.View.Details;
		this.RangeHeader.Text = "Range";
		this.RangeHeader.Width = 75;
		this.DropHeader.Text = "Drop (in)";
		this.DropHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.DropHeader.Width = 70;
		this.DropMOAHeader.Text = "Drop";
		this.DropMOAHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.DropMOAHeader.Width = 85;
		this.WindDriftHeader.Text = "Wind Drift (in)";
		this.WindDriftHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.WindDriftHeader.Width = 90;
		this.WindDriftMOAHeader.Text = "Wind Drift";
		this.WindDriftMOAHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.WindDriftMOAHeader.Width = 110;
		this.VelocityHeader.Text = "Velocity (fps)";
		this.VelocityHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.VelocityHeader.Width = 90;
		this.EnergyHeader.Text = "Energy (ft. lbs)";
		this.EnergyHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.EnergyHeader.Width = 90;
		this.TimeOfFlightHeader.Text = "Time (sec)";
		this.TimeOfFlightHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TimeOfFlightHeader.Width = 75;
		this.ScopeClickHeader.Text = "Turret Clicks";
		this.ScopeClickHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ScopeClickHeader.Width = 120;
		this.SFHeader.Text = "Sg";
		this.SFHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.AdjBCHeader.Text = "Adj. BC";
		this.AdjBCHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.label17.AutoSize = true;
		this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label17.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label17.Location = new System.Drawing.Point(43, 419);
		this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(83, 13);
		this.label17.TabIndex = 10;
		this.label17.Text = "Muzzle Velocity:";
		this.MuzzleVelocityMeasurementLabel.AutoSize = true;
		this.MuzzleVelocityMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MuzzleVelocityMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MuzzleVelocityMeasurementLabel.Location = new System.Drawing.Point(178, 418);
		this.MuzzleVelocityMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MuzzleVelocityMeasurementLabel.Name = "MuzzleVelocityMeasurementLabel";
		this.MuzzleVelocityMeasurementLabel.Size = new System.Drawing.Size(21, 13);
		this.MuzzleVelocityMeasurementLabel.TabIndex = 3;
		this.MuzzleVelocityMeasurementLabel.Text = "fps";
		this.BallisticsMuzzleVelocityTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsMuzzleVelocityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsMuzzleVelocityTextBox.Location = new System.Drawing.Point(131, 415);
		this.BallisticsMuzzleVelocityTextBox.MaxLength = 4;
		this.BallisticsMuzzleVelocityTextBox.MaxValue = 0;
		this.BallisticsMuzzleVelocityTextBox.MinValue = 0;
		this.BallisticsMuzzleVelocityTextBox.Name = "BallisticsMuzzleVelocityTextBox";
		this.BallisticsMuzzleVelocityTextBox.Required = false;
		this.BallisticsMuzzleVelocityTextBox.Size = new System.Drawing.Size(42, 20);
		this.BallisticsMuzzleVelocityTextBox.TabIndex = 0;
		this.BallisticsMuzzleVelocityTextBox.Text = "0";
		this.BallisticsMuzzleVelocityTextBox.ToolTip = "";
		this.BallisticsMuzzleVelocityTextBox.Value = 0;
		this.BallisticsDatabaseGroupBox.BackColor = System.Drawing.SystemColors.Control;
		this.BallisticsDatabaseGroupBox.Controls.Add(this.label2);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.BallisticsFirearmTypeCombo);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.BallisticsResetButton);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.BallisticsLoadDataVelocityRadioButton);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.BallisticsBatchTestVelocityRadioButton);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.BallisticsBulletCombo);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.BallisticsCaliberCombo);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.label11);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.BallisticsChargeCombo);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.label12);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.BallisticsFirearmCombo);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.label10);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.BallisticsLoadCombo);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.label13);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.label9);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.BallisticsBatchCombo);
		this.BallisticsDatabaseGroupBox.Controls.Add(this.label8);
		this.BallisticsDatabaseGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsDatabaseGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.BallisticsDatabaseGroupBox.Location = new System.Drawing.Point(7, 2);
		this.BallisticsDatabaseGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsDatabaseGroupBox.Name = "BallisticsDatabaseGroupBox";
		this.BallisticsDatabaseGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.BallisticsDatabaseGroupBox.Size = new System.Drawing.Size(697, 176);
		this.BallisticsDatabaseGroupBox.TabIndex = 0;
		this.BallisticsDatabaseGroupBox.TabStop = false;
		this.BallisticsDatabaseGroupBox.Text = "Workshop Database";
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(51, 126);
		this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(36, 13);
		this.label2.TabIndex = 10;
		this.label2.Text = "Bullet:";
		this.BallisticsResetButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsResetButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsResetButton.Location = new System.Drawing.Point(320, 148);
		this.BallisticsResetButton.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsResetButton.Name = "BallisticsResetButton";
		this.BallisticsResetButton.Size = new System.Drawing.Size(56, 19);
		this.BallisticsResetButton.TabIndex = 9;
		this.BallisticsResetButton.Text = "Reset";
		this.BallisticsResetButton.UseVisualStyleBackColor = true;
		this.BallisticsLoadDataVelocityRadioButton.AutoCheck = false;
		this.BallisticsLoadDataVelocityRadioButton.AutoSize = true;
		this.BallisticsLoadDataVelocityRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsLoadDataVelocityRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsLoadDataVelocityRadioButton.Location = new System.Drawing.Point(450, 126);
		this.BallisticsLoadDataVelocityRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsLoadDataVelocityRadioButton.Name = "BallisticsLoadDataVelocityRadioButton";
		this.BallisticsLoadDataVelocityRadioButton.Size = new System.Drawing.Size(140, 17);
		this.BallisticsLoadDataVelocityRadioButton.TabIndex = 8;
		this.BallisticsLoadDataVelocityRadioButton.TabStop = true;
		this.BallisticsLoadDataVelocityRadioButton.Text = "Use Load Data Velocity:";
		this.BallisticsLoadDataVelocityRadioButton.UseVisualStyleBackColor = true;
		this.BallisticsBatchTestVelocityRadioButton.AutoCheck = false;
		this.BallisticsBatchTestVelocityRadioButton.AutoSize = true;
		this.BallisticsBatchTestVelocityRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsBatchTestVelocityRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsBatchTestVelocityRadioButton.Location = new System.Drawing.Point(450, 100);
		this.BallisticsBatchTestVelocityRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsBatchTestVelocityRadioButton.Name = "BallisticsBatchTestVelocityRadioButton";
		this.BallisticsBatchTestVelocityRadioButton.Size = new System.Drawing.Size(142, 17);
		this.BallisticsBatchTestVelocityRadioButton.TabIndex = 7;
		this.BallisticsBatchTestVelocityRadioButton.TabStop = true;
		this.BallisticsBatchTestVelocityRadioButton.Text = "Use Batch Test Velocity:";
		this.BallisticsBatchTestVelocityRadioButton.UseVisualStyleBackColor = true;
		this.BallisticsBulletCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.BallisticsBulletCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.BallisticsBulletCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BallisticsBulletCombo.DropDownWidth = 300;
		this.BallisticsBulletCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsBulletCombo.FormattingEnabled = true;
		this.BallisticsBulletCombo.Location = new System.Drawing.Point(94, 123);
		this.BallisticsBulletCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsBulletCombo.Name = "BallisticsBulletCombo";
		this.BallisticsBulletCombo.Size = new System.Drawing.Size(250, 21);
		this.BallisticsBulletCombo.TabIndex = 6;
		this.BallisticsCaliberCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.BallisticsCaliberCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.BallisticsCaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BallisticsCaliberCombo.DropDownWidth = 220;
		this.BallisticsCaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsCaliberCombo.FormattingEnabled = true;
		this.BallisticsCaliberCombo.Location = new System.Drawing.Point(207, 98);
		this.BallisticsCaliberCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsCaliberCombo.Name = "BallisticsCaliberCombo";
		this.BallisticsCaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.BallisticsCaliberCombo.TabIndex = 5;
		this.label11.AutoSize = true;
		this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label11.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label11.Location = new System.Drawing.Point(159, 100);
		this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(42, 13);
		this.label11.TabIndex = 4;
		this.label11.Text = "Caliber:";
		this.BallisticsChargeCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.BallisticsChargeCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.BallisticsChargeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BallisticsChargeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsChargeCombo.FormattingEnabled = true;
		this.BallisticsChargeCombo.Location = new System.Drawing.Point(94, 99);
		this.BallisticsChargeCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsChargeCombo.Name = "BallisticsChargeCombo";
		this.BallisticsChargeCombo.Size = new System.Drawing.Size(56, 21);
		this.BallisticsChargeCombo.TabIndex = 4;
		this.label12.AutoSize = true;
		this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label12.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label12.Location = new System.Drawing.Point(46, 100);
		this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(44, 13);
		this.label12.TabIndex = 2;
		this.label12.Text = "Charge:";
		this.BallisticsFirearmCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.BallisticsFirearmCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.BallisticsFirearmCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BallisticsFirearmCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsFirearmCombo.FormattingEnabled = true;
		this.BallisticsFirearmCombo.Location = new System.Drawing.Point(254, 22);
		this.BallisticsFirearmCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsFirearmCombo.Name = "BallisticsFirearmCombo";
		this.BallisticsFirearmCombo.Size = new System.Drawing.Size(250, 21);
		this.BallisticsFirearmCombo.TabIndex = 1;
		this.label10.AutoSize = true;
		this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label10.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label10.Location = new System.Drawing.Point(206, 25);
		this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(44, 13);
		this.label10.TabIndex = 4;
		this.label10.Text = "Firearm:";
		this.BallisticsLoadCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.BallisticsLoadCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.BallisticsLoadCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BallisticsLoadCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsLoadCombo.FormattingEnabled = true;
		this.BallisticsLoadCombo.Location = new System.Drawing.Point(94, 73);
		this.BallisticsLoadCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsLoadCombo.Name = "BallisticsLoadCombo";
		this.BallisticsLoadCombo.Size = new System.Drawing.Size(580, 21);
		this.BallisticsLoadCombo.TabIndex = 3;
		this.label13.AutoSize = true;
		this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label13.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label13.Location = new System.Drawing.Point(55, 74);
		this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(34, 13);
		this.label13.TabIndex = 0;
		this.label13.Text = "Load:";
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label9.Location = new System.Drawing.Point(19, 25);
		this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(71, 13);
		this.label9.TabIndex = 2;
		this.label9.Text = "Firearm Type:";
		this.BallisticsBatchCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.BallisticsBatchCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.BallisticsBatchCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BallisticsBatchCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsBatchCombo.FormattingEnabled = true;
		this.BallisticsBatchCombo.Location = new System.Drawing.Point(94, 47);
		this.BallisticsBatchCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsBatchCombo.Name = "BallisticsBatchCombo";
		this.BallisticsBatchCombo.Size = new System.Drawing.Size(580, 21);
		this.BallisticsBatchCombo.TabIndex = 2;
		this.label8.AutoSize = true;
		this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label8.Location = new System.Drawing.Point(52, 49);
		this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(38, 13);
		this.label8.TabIndex = 0;
		this.label8.Text = "Batch:";
		this.BallisticsInputDataGroupBox.BackColor = System.Drawing.SystemColors.Control;
		this.BallisticsInputDataGroupBox.Controls.Add(this.groupBox2);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BallisticsTwistTextBox);
		this.BallisticsInputDataGroupBox.Controls.Add(this.TwistMeasurementLabel);
		this.BallisticsInputDataGroupBox.Controls.Add(this.label33);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BallisticsBulletLengthTextBox);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BulletLengthMeasurementLabel);
		this.BallisticsInputDataGroupBox.Controls.Add(this.label29);
		this.BallisticsInputDataGroupBox.Controls.Add(this.ShowReferenceDataCheckBox);
		this.BallisticsInputDataGroupBox.Controls.Add(this.groupBox1);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BallisticsTurretTypeComboBox);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BallisticsSightHeightTextBox);
		this.BallisticsInputDataGroupBox.Controls.Add(this.SightHeightMeasurementLabel);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BallisticsScopeClickTextBox);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BallisticsBCTextBox);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BallisticsZeroRangeTextBox);
		this.BallisticsInputDataGroupBox.Controls.Add(this.ZeroRangeMeasurementLabel);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BallisticsBulletDiameterTextBox);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BulletDiameterMeasurementLabel);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BallisticsBulletWeightTextBox);
		this.BallisticsInputDataGroupBox.Controls.Add(this.BulletWeightMeasurementLabel);
		this.BallisticsInputDataGroupBox.Controls.Add(this.SaveReferenceBulletButton);
		this.BallisticsInputDataGroupBox.Controls.Add(this.RestoreReferenceBulletButton);
		this.BallisticsInputDataGroupBox.Controls.Add(this.label28);
		this.BallisticsInputDataGroupBox.Controls.Add(this.label26);
		this.BallisticsInputDataGroupBox.Controls.Add(this.label24);
		this.BallisticsInputDataGroupBox.Controls.Add(this.label18);
		this.BallisticsInputDataGroupBox.Controls.Add(this.label16);
		this.BallisticsInputDataGroupBox.Controls.Add(this.label15);
		this.BallisticsInputDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsInputDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.BallisticsInputDataGroupBox.Location = new System.Drawing.Point(7, 182);
		this.BallisticsInputDataGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.BallisticsInputDataGroupBox.Name = "BallisticsInputDataGroupBox";
		this.BallisticsInputDataGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.BallisticsInputDataGroupBox.Size = new System.Drawing.Size(697, 288);
		this.BallisticsInputDataGroupBox.TabIndex = 1;
		this.BallisticsInputDataGroupBox.TabStop = false;
		this.BallisticsInputDataGroupBox.Text = "Input Parameters";
		this.groupBox2.Controls.Add(button);
		this.groupBox2.Controls.Add(this.BallisticsUseStationPressureCheckBox);
		this.groupBox2.Controls.Add(this.BallisticsStationPressureLabel);
		this.groupBox2.Controls.Add(this.TemperatureMeasurementLabel);
		this.groupBox2.Controls.Add(this.label14);
		this.groupBox2.Controls.Add(this.BallisticsUseDensityAltitudeCheckBox);
		this.groupBox2.Controls.Add(this.BallisticsTemperatureTextBox);
		this.groupBox2.Controls.Add(this.BallisticsDensityAltitudeLabel);
		this.groupBox2.Controls.Add(this.label7);
		this.groupBox2.Controls.Add(this.BallisticsHumidityTextBox);
		this.groupBox2.Controls.Add(this.BallisticsAltitudeTextBox);
		this.groupBox2.Controls.Add(this.label22);
		this.groupBox2.Controls.Add(this.AltitudeMeasurementLabel);
		this.groupBox2.Controls.Add(this.label32);
		this.groupBox2.Controls.Add(this.BallisticsPressureMeasurementLabel);
		this.groupBox2.Controls.Add(this.label25);
		this.groupBox2.Controls.Add(this.label30);
		this.groupBox2.Controls.Add(this.label19);
		this.groupBox2.Controls.Add(this.label31);
		this.groupBox2.Controls.Add(this.BallisticsPressureTextBox);
		this.groupBox2.Controls.Add(label3);
		this.groupBox2.Controls.Add(this.WindSpeedMeasurementLabel);
		this.groupBox2.Controls.Add(this.BallisticsWindSpeedTextBox);
		this.groupBox2.Controls.Add(this.CrossWindLabel);
		this.groupBox2.Controls.Add(this.HeadWindLabel);
		this.groupBox2.Controls.Add(this.BallisticsWindDirectionTextBox);
		this.groupBox2.Controls.Add(label2);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(7, 75);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(686, 100);
		this.groupBox2.TabIndex = 53;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Atmospheric Conditions";
		this.BallisticsUseStationPressureCheckBox.AutoSize = true;
		this.BallisticsUseStationPressureCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsUseStationPressureCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsUseStationPressureCheckBox.Location = new System.Drawing.Point(340, 74);
		this.BallisticsUseStationPressureCheckBox.Name = "BallisticsUseStationPressureCheckBox";
		this.BallisticsUseStationPressureCheckBox.Size = new System.Drawing.Size(128, 17);
		this.BallisticsUseStationPressureCheckBox.TabIndex = 65;
		this.BallisticsUseStationPressureCheckBox.Text = "Use Station Pressure:";
		this.BallisticsUseStationPressureCheckBox.UseVisualStyleBackColor = true;
		this.BallisticsStationPressureLabel.AutoSize = true;
		this.BallisticsStationPressureLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsStationPressureLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsStationPressureLabel.Location = new System.Drawing.Point(468, 75);
		this.BallisticsStationPressureLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BallisticsStationPressureLabel.Name = "BallisticsStationPressureLabel";
		this.BallisticsStationPressureLabel.Size = new System.Drawing.Size(77, 13);
		this.BallisticsStationPressureLabel.TabIndex = 66;
		this.BallisticsStationPressureLabel.Text = "29.92 in. Hg";
		this.TemperatureMeasurementLabel.AutoSize = true;
		this.TemperatureMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TemperatureMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TemperatureMeasurementLabel.Location = new System.Drawing.Point(161, 50);
		this.TemperatureMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TemperatureMeasurementLabel.Name = "TemperatureMeasurementLabel";
		this.TemperatureMeasurementLabel.Size = new System.Drawing.Size(13, 13);
		this.TemperatureMeasurementLabel.TabIndex = 64;
		this.TemperatureMeasurementLabel.Text = "F";
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label14.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label14.Location = new System.Drawing.Point(225, 50);
		this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(45, 13);
		this.label14.TabIndex = 50;
		this.label14.Text = "Altitude:";
		this.BallisticsUseDensityAltitudeCheckBox.AutoSize = true;
		this.BallisticsUseDensityAltitudeCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsUseDensityAltitudeCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsUseDensityAltitudeCheckBox.Location = new System.Drawing.Point(148, 74);
		this.BallisticsUseDensityAltitudeCheckBox.Name = "BallisticsUseDensityAltitudeCheckBox";
		this.BallisticsUseDensityAltitudeCheckBox.Size = new System.Drawing.Size(124, 17);
		this.BallisticsUseDensityAltitudeCheckBox.TabIndex = 12;
		this.BallisticsUseDensityAltitudeCheckBox.Text = "Use Density Altitude:";
		this.BallisticsUseDensityAltitudeCheckBox.UseVisualStyleBackColor = true;
		this.BallisticsTemperatureTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsTemperatureTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsTemperatureTextBox.Location = new System.Drawing.Point(118, 47);
		this.BallisticsTemperatureTextBox.MaxLength = 3;
		this.BallisticsTemperatureTextBox.MaxValue = 120;
		this.BallisticsTemperatureTextBox.MinValue = 0;
		this.BallisticsTemperatureTextBox.Name = "BallisticsTemperatureTextBox";
		this.BallisticsTemperatureTextBox.Required = false;
		this.BallisticsTemperatureTextBox.Size = new System.Drawing.Size(38, 20);
		this.BallisticsTemperatureTextBox.TabIndex = 11;
		this.BallisticsTemperatureTextBox.Text = "59";
		this.BallisticsTemperatureTextBox.ToolTip = "";
		this.BallisticsTemperatureTextBox.Value = 59;
		this.BallisticsDensityAltitudeLabel.AutoSize = true;
		this.BallisticsDensityAltitudeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsDensityAltitudeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsDensityAltitudeLabel.Location = new System.Drawing.Point(275, 75);
		this.BallisticsDensityAltitudeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BallisticsDensityAltitudeLabel.Name = "BallisticsDensityAltitudeLabel";
		this.BallisticsDensityAltitudeLabel.Size = new System.Drawing.Size(54, 13);
		this.BallisticsDensityAltitudeLabel.TabIndex = 63;
		this.BallisticsDensityAltitudeLabel.Text = "10000 ft";
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label7.Location = new System.Drawing.Point(42, 50);
		this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(70, 13);
		this.label7.TabIndex = 47;
		this.label7.Text = "Temperature:";
		this.BallisticsHumidityTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsHumidityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsHumidityTextBox.Location = new System.Drawing.Point(615, 47);
		this.BallisticsHumidityTextBox.MaxLength = 3;
		this.BallisticsHumidityTextBox.MaxValue = 100;
		this.BallisticsHumidityTextBox.MinValue = 0;
		this.BallisticsHumidityTextBox.Name = "BallisticsHumidityTextBox";
		this.BallisticsHumidityTextBox.Required = false;
		this.BallisticsHumidityTextBox.Size = new System.Drawing.Size(38, 20);
		this.BallisticsHumidityTextBox.TabIndex = 14;
		this.BallisticsHumidityTextBox.Text = "0";
		this.BallisticsHumidityTextBox.ToolTip = "";
		this.BallisticsHumidityTextBox.Value = 0;
		this.BallisticsAltitudeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsAltitudeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsAltitudeTextBox.Location = new System.Drawing.Point(275, 47);
		this.BallisticsAltitudeTextBox.MaxLength = 5;
		this.BallisticsAltitudeTextBox.MaxValue = 15000;
		this.BallisticsAltitudeTextBox.MinValue = 0;
		this.BallisticsAltitudeTextBox.Name = "BallisticsAltitudeTextBox";
		this.BallisticsAltitudeTextBox.Required = false;
		this.BallisticsAltitudeTextBox.Size = new System.Drawing.Size(38, 20);
		this.BallisticsAltitudeTextBox.TabIndex = 12;
		this.BallisticsAltitudeTextBox.Text = "0";
		this.BallisticsAltitudeTextBox.ToolTip = "";
		this.BallisticsAltitudeTextBox.Value = 0;
		this.label22.AutoSize = true;
		this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label22.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label22.Location = new System.Drawing.Point(564, 50);
		this.label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(50, 13);
		this.label22.TabIndex = 56;
		this.label22.Text = "Humidity:";
		this.AltitudeMeasurementLabel.AutoSize = true;
		this.AltitudeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AltitudeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AltitudeMeasurementLabel.Location = new System.Drawing.Point(318, 50);
		this.AltitudeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.AltitudeMeasurementLabel.Name = "AltitudeMeasurementLabel";
		this.AltitudeMeasurementLabel.Size = new System.Drawing.Size(13, 13);
		this.AltitudeMeasurementLabel.TabIndex = 49;
		this.AltitudeMeasurementLabel.Text = "ft";
		this.label32.AutoSize = true;
		this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label32.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label32.Location = new System.Drawing.Point(193, 24);
		this.label32.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label32.Name = "label32";
		this.label32.Size = new System.Drawing.Size(80, 13);
		this.label32.TabIndex = 10;
		this.label32.Text = "Wind Direction:";
		this.BallisticsPressureMeasurementLabel.AutoSize = true;
		this.BallisticsPressureMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsPressureMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticsPressureMeasurementLabel.Location = new System.Drawing.Point(520, 50);
		this.BallisticsPressureMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BallisticsPressureMeasurementLabel.Name = "BallisticsPressureMeasurementLabel";
		this.BallisticsPressureMeasurementLabel.Size = new System.Drawing.Size(35, 13);
		this.BallisticsPressureMeasurementLabel.TabIndex = 52;
		this.BallisticsPressureMeasurementLabel.Text = "in. Hg";
		this.label25.AutoSize = true;
		this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label25.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label25.Location = new System.Drawing.Point(658, 50);
		this.label25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(15, 13);
		this.label25.TabIndex = 55;
		this.label25.Text = "%";
		this.label30.AutoSize = true;
		this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label30.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label30.Location = new System.Drawing.Point(44, 25);
		this.label30.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label30.Name = "label30";
		this.label30.Size = new System.Drawing.Size(69, 13);
		this.label30.TabIndex = 28;
		this.label30.Text = "Wind Speed:";
		this.label19.AutoSize = true;
		this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label19.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label19.Location = new System.Drawing.Point(361, 50);
		this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(104, 13);
		this.label19.TabIndex = 53;
		this.label19.Text = "Barometric Pressure:";
		this.label31.AutoSize = true;
		this.label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label31.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label31.Location = new System.Drawing.Point(319, 25);
		this.label31.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label31.Name = "label31";
		this.label31.Size = new System.Drawing.Size(28, 13);
		this.label31.TabIndex = 9;
		this.label31.Text = "deg.";
		this.BallisticsPressureTextBox.BackColor = System.Drawing.Color.LightPink;
		this.BallisticsPressureTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsPressureTextBox.Location = new System.Drawing.Point(471, 47);
		this.BallisticsPressureTextBox.MaxLength = 5;
		this.BallisticsPressureTextBox.MaxValue = 33.0;
		this.BallisticsPressureTextBox.MinValue = 25.0;
		this.BallisticsPressureTextBox.Name = "BallisticsPressureTextBox";
		this.BallisticsPressureTextBox.NumDecimals = 2;
		this.BallisticsPressureTextBox.Size = new System.Drawing.Size(42, 20);
		this.BallisticsPressureTextBox.TabIndex = 13;
		this.BallisticsPressureTextBox.Text = "0.00";
		this.BallisticsPressureTextBox.ToolTip = "";
		this.BallisticsPressureTextBox.Value = 0.0;
		this.BallisticsPressureTextBox.ZeroAllowed = true;
		this.WindSpeedMeasurementLabel.AutoSize = true;
		this.WindSpeedMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.WindSpeedMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.WindSpeedMeasurementLabel.Location = new System.Drawing.Point(159, 24);
		this.WindSpeedMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.WindSpeedMeasurementLabel.Name = "WindSpeedMeasurementLabel";
		this.WindSpeedMeasurementLabel.Size = new System.Drawing.Size(27, 13);
		this.WindSpeedMeasurementLabel.TabIndex = 29;
		this.WindSpeedMeasurementLabel.Text = "mph";
		this.BallisticsWindSpeedTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsWindSpeedTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsWindSpeedTextBox.Location = new System.Drawing.Point(118, 21);
		this.BallisticsWindSpeedTextBox.MaxLength = 2;
		this.BallisticsWindSpeedTextBox.MaxValue = 0;
		this.BallisticsWindSpeedTextBox.MinValue = 0;
		this.BallisticsWindSpeedTextBox.Name = "BallisticsWindSpeedTextBox";
		this.BallisticsWindSpeedTextBox.Required = false;
		this.BallisticsWindSpeedTextBox.Size = new System.Drawing.Size(38, 20);
		this.BallisticsWindSpeedTextBox.TabIndex = 9;
		this.BallisticsWindSpeedTextBox.Text = "0";
		this.BallisticsWindSpeedTextBox.ToolTip = "";
		this.BallisticsWindSpeedTextBox.Value = 0;
		this.CrossWindLabel.AutoSize = true;
		this.CrossWindLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CrossWindLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CrossWindLabel.Location = new System.Drawing.Point(534, 24);
		this.CrossWindLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CrossWindLabel.Name = "CrossWindLabel";
		this.CrossWindLabel.Size = new System.Drawing.Size(14, 13);
		this.CrossWindLabel.TabIndex = 43;
		this.CrossWindLabel.Text = "0";
		this.HeadWindLabel.AutoSize = true;
		this.HeadWindLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.HeadWindLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.HeadWindLabel.Location = new System.Drawing.Point(434, 24);
		this.HeadWindLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.HeadWindLabel.Name = "HeadWindLabel";
		this.HeadWindLabel.Size = new System.Drawing.Size(14, 13);
		this.HeadWindLabel.TabIndex = 45;
		this.HeadWindLabel.Text = "0";
		this.BallisticsWindDirectionTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsWindDirectionTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsWindDirectionTextBox.Location = new System.Drawing.Point(276, 22);
		this.BallisticsWindDirectionTextBox.MaxLength = 3;
		this.BallisticsWindDirectionTextBox.MaxValue = 0;
		this.BallisticsWindDirectionTextBox.MinValue = 0;
		this.BallisticsWindDirectionTextBox.Name = "BallisticsWindDirectionTextBox";
		this.BallisticsWindDirectionTextBox.Required = false;
		this.BallisticsWindDirectionTextBox.Size = new System.Drawing.Size(38, 20);
		this.BallisticsWindDirectionTextBox.TabIndex = 10;
		this.BallisticsWindDirectionTextBox.Text = "0";
		this.BallisticsWindDirectionTextBox.ToolTip = "";
		this.BallisticsWindDirectionTextBox.Value = 0;
		this.BallisticsTwistTextBox.BackColor = System.Drawing.Color.LightPink;
		this.BallisticsTwistTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsTwistTextBox.Location = new System.Drawing.Point(612, 47);
		this.BallisticsTwistTextBox.MaxLength = 5;
		this.BallisticsTwistTextBox.MaxValue = 78.0;
		this.BallisticsTwistTextBox.MinValue = 5.0;
		this.BallisticsTwistTextBox.Name = "BallisticsTwistTextBox";
		this.BallisticsTwistTextBox.NumDecimals = 1;
		this.BallisticsTwistTextBox.Size = new System.Drawing.Size(42, 20);
		this.BallisticsTwistTextBox.TabIndex = 8;
		this.BallisticsTwistTextBox.Text = "0.0";
		this.BallisticsTwistTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.BallisticsTwistTextBox.ToolTip = "";
		this.BallisticsTwistTextBox.Value = 0.0;
		this.BallisticsTwistTextBox.ZeroAllowed = true;
		this.TwistMeasurementLabel.AutoSize = true;
		this.TwistMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TwistMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TwistMeasurementLabel.Location = new System.Drawing.Point(659, 51);
		this.TwistMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TwistMeasurementLabel.Name = "TwistMeasurementLabel";
		this.TwistMeasurementLabel.Size = new System.Drawing.Size(15, 13);
		this.TwistMeasurementLabel.TabIndex = 61;
		this.TwistMeasurementLabel.Text = "in";
		this.label33.AutoSize = true;
		this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label33.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label33.Location = new System.Drawing.Point(552, 51);
		this.label33.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label33.Name = "label33";
		this.label33.Size = new System.Drawing.Size(55, 13);
		this.label33.TabIndex = 60;
		this.label33.Text = "Twist: 1 in";
		this.BallisticsBulletLengthTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsBulletLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsBulletLengthTextBox.Location = new System.Drawing.Point(613, 22);
		this.BallisticsBulletLengthTextBox.MaxLength = 5;
		this.BallisticsBulletLengthTextBox.MaxValue = 0.0;
		this.BallisticsBulletLengthTextBox.MinValue = 0.0;
		this.BallisticsBulletLengthTextBox.Name = "BallisticsBulletLengthTextBox";
		this.BallisticsBulletLengthTextBox.NumDecimals = 1;
		this.BallisticsBulletLengthTextBox.Size = new System.Drawing.Size(42, 20);
		this.BallisticsBulletLengthTextBox.TabIndex = 3;
		this.BallisticsBulletLengthTextBox.Text = "0.0";
		this.BallisticsBulletLengthTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.BallisticsBulletLengthTextBox.ToolTip = "";
		this.BallisticsBulletLengthTextBox.Value = 0.0;
		this.BallisticsBulletLengthTextBox.ZeroAllowed = true;
		this.BulletLengthMeasurementLabel.AutoSize = true;
		this.BulletLengthMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletLengthMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletLengthMeasurementLabel.Location = new System.Drawing.Point(660, 24);
		this.BulletLengthMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletLengthMeasurementLabel.Name = "BulletLengthMeasurementLabel";
		this.BulletLengthMeasurementLabel.Size = new System.Drawing.Size(16, 13);
		this.BulletLengthMeasurementLabel.TabIndex = 57;
		this.BulletLengthMeasurementLabel.Text = "gr";
		this.label29.AutoSize = true;
		this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label29.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label29.Location = new System.Drawing.Point(535, 25);
		this.label29.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label29.Name = "label29";
		this.label29.Size = new System.Drawing.Size(72, 13);
		this.label29.TabIndex = 58;
		this.label29.Text = "Bullet Length:";
		this.ShowReferenceDataCheckBox.AutoSize = true;
		this.ShowReferenceDataCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShowReferenceDataCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShowReferenceDataCheckBox.Location = new System.Drawing.Point(109, 252);
		this.ShowReferenceDataCheckBox.Name = "ShowReferenceDataCheckBox";
		this.ShowReferenceDataCheckBox.Size = new System.Drawing.Size(132, 17);
		this.ShowReferenceDataCheckBox.TabIndex = 1;
		this.ShowReferenceDataCheckBox.Text = "Show Reference Data";
		this.ShowReferenceDataCheckBox.UseVisualStyleBackColor = true;
		this.groupBox1.Controls.Add(this.MaxRangeMeasurementLabel);
		this.groupBox1.Controls.Add(this.label34);
		this.groupBox1.Controls.Add(this.label36);
		this.groupBox1.Controls.Add(this.label38);
		this.groupBox1.Controls.Add(this.IncrementMeasurementLabel);
		this.groupBox1.Controls.Add(this.BallisticsIncrementTextBox);
		this.groupBox1.Controls.Add(this.MinRangeMeasurementLabel);
		this.groupBox1.Controls.Add(this.BallisticsMinRangeTextBox);
		this.groupBox1.Controls.Add(this.BallisticsMaxRangeTextBox);
		this.groupBox1.Controls.Add(this.label3);
		this.groupBox1.Controls.Add(this.BallisticsTargetRangeTextBox);
		this.groupBox1.Controls.Add(this.TargetRangeMeasurementLabel);
		this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox1.Location = new System.Drawing.Point(5, 185);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(686, 50);
		this.groupBox1.TabIndex = 14;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Output Options";
		this.MaxRangeMeasurementLabel.AutoSize = true;
		this.MaxRangeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxRangeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxRangeMeasurementLabel.Location = new System.Drawing.Point(314, 24);
		this.MaxRangeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxRangeMeasurementLabel.Name = "MaxRangeMeasurementLabel";
		this.MaxRangeMeasurementLabel.Size = new System.Drawing.Size(23, 13);
		this.MaxRangeMeasurementLabel.TabIndex = 10;
		this.MaxRangeMeasurementLabel.Text = "yds";
		this.label34.AutoSize = true;
		this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label34.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label34.Location = new System.Drawing.Point(44, 25);
		this.label34.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label34.Name = "label34";
		this.label34.Size = new System.Drawing.Size(62, 13);
		this.label34.TabIndex = 34;
		this.label34.Text = "Min Range:";
		this.label36.AutoSize = true;
		this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label36.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label36.Location = new System.Drawing.Point(200, 24);
		this.label36.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label36.Name = "label36";
		this.label36.Size = new System.Drawing.Size(65, 13);
		this.label36.TabIndex = 37;
		this.label36.Text = "Max Range:";
		this.label38.AutoSize = true;
		this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label38.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label38.Location = new System.Drawing.Point(352, 24);
		this.label38.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label38.Name = "label38";
		this.label38.Size = new System.Drawing.Size(57, 13);
		this.label38.TabIndex = 40;
		this.label38.Text = "Increment:";
		this.IncrementMeasurementLabel.AutoSize = true;
		this.IncrementMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.IncrementMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.IncrementMeasurementLabel.Location = new System.Drawing.Point(456, 24);
		this.IncrementMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.IncrementMeasurementLabel.Name = "IncrementMeasurementLabel";
		this.IncrementMeasurementLabel.Size = new System.Drawing.Size(23, 13);
		this.IncrementMeasurementLabel.TabIndex = 12;
		this.IncrementMeasurementLabel.Text = "yds";
		this.BallisticsIncrementTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsIncrementTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsIncrementTextBox.Location = new System.Drawing.Point(414, 22);
		this.BallisticsIncrementTextBox.MaxLength = 3;
		this.BallisticsIncrementTextBox.MaxValue = 0;
		this.BallisticsIncrementTextBox.MinValue = 0;
		this.BallisticsIncrementTextBox.Name = "BallisticsIncrementTextBox";
		this.BallisticsIncrementTextBox.Required = false;
		this.BallisticsIncrementTextBox.Size = new System.Drawing.Size(38, 20);
		this.BallisticsIncrementTextBox.TabIndex = 2;
		this.BallisticsIncrementTextBox.Text = "0";
		this.BallisticsIncrementTextBox.ToolTip = "";
		this.BallisticsIncrementTextBox.Value = 0;
		this.MinRangeMeasurementLabel.AutoSize = true;
		this.MinRangeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinRangeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MinRangeMeasurementLabel.Location = new System.Drawing.Point(158, 24);
		this.MinRangeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MinRangeMeasurementLabel.Name = "MinRangeMeasurementLabel";
		this.MinRangeMeasurementLabel.Size = new System.Drawing.Size(23, 13);
		this.MinRangeMeasurementLabel.TabIndex = 11;
		this.MinRangeMeasurementLabel.Text = "yds";
		this.BallisticsMinRangeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsMinRangeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsMinRangeTextBox.Location = new System.Drawing.Point(111, 21);
		this.BallisticsMinRangeTextBox.MaxLength = 4;
		this.BallisticsMinRangeTextBox.MaxValue = 0;
		this.BallisticsMinRangeTextBox.MinValue = 0;
		this.BallisticsMinRangeTextBox.Name = "BallisticsMinRangeTextBox";
		this.BallisticsMinRangeTextBox.Required = false;
		this.BallisticsMinRangeTextBox.Size = new System.Drawing.Size(42, 20);
		this.BallisticsMinRangeTextBox.TabIndex = 0;
		this.BallisticsMinRangeTextBox.Text = "0";
		this.BallisticsMinRangeTextBox.ToolTip = "";
		this.BallisticsMinRangeTextBox.Value = 0;
		this.BallisticsMaxRangeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsMaxRangeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsMaxRangeTextBox.Location = new System.Drawing.Point(268, 22);
		this.BallisticsMaxRangeTextBox.MaxLength = 4;
		this.BallisticsMaxRangeTextBox.MaxValue = 0;
		this.BallisticsMaxRangeTextBox.MinValue = 0;
		this.BallisticsMaxRangeTextBox.Name = "BallisticsMaxRangeTextBox";
		this.BallisticsMaxRangeTextBox.Required = false;
		this.BallisticsMaxRangeTextBox.Size = new System.Drawing.Size(42, 20);
		this.BallisticsMaxRangeTextBox.TabIndex = 1;
		this.BallisticsMaxRangeTextBox.Text = "0";
		this.BallisticsMaxRangeTextBox.ToolTip = "";
		this.BallisticsMaxRangeTextBox.Value = 0;
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(527, 25);
		this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(76, 13);
		this.label3.TabIndex = 51;
		this.label3.Text = "Target Range:";
		this.BallisticsTargetRangeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsTargetRangeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsTargetRangeTextBox.Location = new System.Drawing.Point(608, 22);
		this.BallisticsTargetRangeTextBox.MaxLength = 4;
		this.BallisticsTargetRangeTextBox.MaxValue = 0;
		this.BallisticsTargetRangeTextBox.MinValue = 0;
		this.BallisticsTargetRangeTextBox.Name = "BallisticsTargetRangeTextBox";
		this.BallisticsTargetRangeTextBox.Required = false;
		this.BallisticsTargetRangeTextBox.Size = new System.Drawing.Size(42, 20);
		this.BallisticsTargetRangeTextBox.TabIndex = 3;
		this.BallisticsTargetRangeTextBox.Text = "0";
		this.BallisticsTargetRangeTextBox.ToolTip = "";
		this.BallisticsTargetRangeTextBox.Value = 0;
		this.TargetRangeMeasurementLabel.AutoSize = true;
		this.TargetRangeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TargetRangeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TargetRangeMeasurementLabel.Location = new System.Drawing.Point(655, 25);
		this.TargetRangeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TargetRangeMeasurementLabel.Name = "TargetRangeMeasurementLabel";
		this.TargetRangeMeasurementLabel.Size = new System.Drawing.Size(23, 13);
		this.TargetRangeMeasurementLabel.TabIndex = 52;
		this.TargetRangeMeasurementLabel.Text = "yds";
		this.BallisticsTurretTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BallisticsTurretTypeComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsTurretTypeComboBox.FormattingEnabled = true;
		this.BallisticsTurretTypeComboBox.Location = new System.Drawing.Point(463, 48);
		this.BallisticsTurretTypeComboBox.Name = "BallisticsTurretTypeComboBox";
		this.BallisticsTurretTypeComboBox.Size = new System.Drawing.Size(50, 21);
		this.BallisticsTurretTypeComboBox.TabIndex = 7;
		this.BallisticsSightHeightTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsSightHeightTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsSightHeightTextBox.Location = new System.Drawing.Point(274, 48);
		this.BallisticsSightHeightTextBox.MaxLength = 5;
		this.BallisticsSightHeightTextBox.MaxValue = 0.0;
		this.BallisticsSightHeightTextBox.MinValue = 0.0;
		this.BallisticsSightHeightTextBox.Name = "BallisticsSightHeightTextBox";
		this.BallisticsSightHeightTextBox.NumDecimals = 2;
		this.BallisticsSightHeightTextBox.Size = new System.Drawing.Size(34, 20);
		this.BallisticsSightHeightTextBox.TabIndex = 5;
		this.BallisticsSightHeightTextBox.Text = "0.00";
		this.BallisticsSightHeightTextBox.ToolTip = "";
		this.BallisticsSightHeightTextBox.Value = 0.0;
		this.BallisticsSightHeightTextBox.ZeroAllowed = true;
		this.SightHeightMeasurementLabel.AutoSize = true;
		this.SightHeightMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SightHeightMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SightHeightMeasurementLabel.Location = new System.Drawing.Point(308, 50);
		this.SightHeightMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.SightHeightMeasurementLabel.Name = "SightHeightMeasurementLabel";
		this.SightHeightMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.SightHeightMeasurementLabel.TabIndex = 6;
		this.SightHeightMeasurementLabel.Text = "in.";
		this.BallisticsScopeClickTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsScopeClickTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsScopeClickTextBox.Location = new System.Drawing.Point(419, 48);
		this.BallisticsScopeClickTextBox.MaxLength = 5;
		this.BallisticsScopeClickTextBox.MaxValue = 0.0;
		this.BallisticsScopeClickTextBox.MinValue = 0.0;
		this.BallisticsScopeClickTextBox.Name = "BallisticsScopeClickTextBox";
		this.BallisticsScopeClickTextBox.NumDecimals = 3;
		this.BallisticsScopeClickTextBox.Size = new System.Drawing.Size(38, 20);
		this.BallisticsScopeClickTextBox.TabIndex = 6;
		this.BallisticsScopeClickTextBox.Text = "0.000";
		this.BallisticsScopeClickTextBox.ToolTip = "";
		this.BallisticsScopeClickTextBox.Value = 0.0;
		this.BallisticsScopeClickTextBox.ZeroAllowed = true;
		this.BallisticsBCTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsBCTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsBCTextBox.Location = new System.Drawing.Point(116, 21);
		this.BallisticsBCTextBox.MaxLength = 5;
		this.BallisticsBCTextBox.MaxValue = 0.0;
		this.BallisticsBCTextBox.MinValue = 0.0;
		this.BallisticsBCTextBox.Name = "BallisticsBCTextBox";
		this.BallisticsBCTextBox.NumDecimals = 3;
		this.BallisticsBCTextBox.Size = new System.Drawing.Size(38, 20);
		this.BallisticsBCTextBox.TabIndex = 0;
		this.BallisticsBCTextBox.Text = "0.000";
		this.BallisticsBCTextBox.ToolTip = "";
		this.BallisticsBCTextBox.Value = 0.0;
		this.BallisticsBCTextBox.ZeroAllowed = true;
		this.BallisticsZeroRangeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsZeroRangeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsZeroRangeTextBox.Location = new System.Drawing.Point(116, 48);
		this.BallisticsZeroRangeTextBox.MaxLength = 4;
		this.BallisticsZeroRangeTextBox.MaxValue = 0;
		this.BallisticsZeroRangeTextBox.MinValue = 0;
		this.BallisticsZeroRangeTextBox.Name = "BallisticsZeroRangeTextBox";
		this.BallisticsZeroRangeTextBox.Required = false;
		this.BallisticsZeroRangeTextBox.Size = new System.Drawing.Size(42, 20);
		this.BallisticsZeroRangeTextBox.TabIndex = 4;
		this.BallisticsZeroRangeTextBox.Text = "0";
		this.BallisticsZeroRangeTextBox.ToolTip = "";
		this.BallisticsZeroRangeTextBox.Value = 0;
		this.ZeroRangeMeasurementLabel.AutoSize = true;
		this.ZeroRangeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ZeroRangeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ZeroRangeMeasurementLabel.Location = new System.Drawing.Point(162, 50);
		this.ZeroRangeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ZeroRangeMeasurementLabel.Name = "ZeroRangeMeasurementLabel";
		this.ZeroRangeMeasurementLabel.Size = new System.Drawing.Size(23, 13);
		this.ZeroRangeMeasurementLabel.TabIndex = 20;
		this.ZeroRangeMeasurementLabel.Text = "yds";
		this.BallisticsBulletDiameterTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsBulletDiameterTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsBulletDiameterTextBox.Location = new System.Drawing.Point(274, 22);
		this.BallisticsBulletDiameterTextBox.MaxLength = 5;
		this.BallisticsBulletDiameterTextBox.MaxValue = 0.0;
		this.BallisticsBulletDiameterTextBox.MinValue = 0.0;
		this.BallisticsBulletDiameterTextBox.Name = "BallisticsBulletDiameterTextBox";
		this.BallisticsBulletDiameterTextBox.NumDecimals = 3;
		this.BallisticsBulletDiameterTextBox.Size = new System.Drawing.Size(42, 20);
		this.BallisticsBulletDiameterTextBox.TabIndex = 1;
		this.BallisticsBulletDiameterTextBox.Text = "0.000";
		this.BallisticsBulletDiameterTextBox.ToolTip = "";
		this.BallisticsBulletDiameterTextBox.Value = 0.0;
		this.BallisticsBulletDiameterTextBox.ZeroAllowed = true;
		this.BulletDiameterMeasurementLabel.AutoSize = true;
		this.BulletDiameterMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDiameterMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletDiameterMeasurementLabel.Location = new System.Drawing.Point(321, 25);
		this.BulletDiameterMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletDiameterMeasurementLabel.Name = "BulletDiameterMeasurementLabel";
		this.BulletDiameterMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.BulletDiameterMeasurementLabel.TabIndex = 1;
		this.BulletDiameterMeasurementLabel.Text = "in.";
		this.BallisticsBulletWeightTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticsBulletWeightTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsBulletWeightTextBox.Location = new System.Drawing.Point(449, 22);
		this.BallisticsBulletWeightTextBox.MaxLength = 5;
		this.BallisticsBulletWeightTextBox.MaxValue = 0.0;
		this.BallisticsBulletWeightTextBox.MinValue = 0.0;
		this.BallisticsBulletWeightTextBox.Name = "BallisticsBulletWeightTextBox";
		this.BallisticsBulletWeightTextBox.NumDecimals = 1;
		this.BallisticsBulletWeightTextBox.Size = new System.Drawing.Size(46, 20);
		this.BallisticsBulletWeightTextBox.TabIndex = 2;
		this.BallisticsBulletWeightTextBox.Text = "0.0";
		this.BallisticsBulletWeightTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.BallisticsBulletWeightTextBox.ToolTip = "";
		this.BallisticsBulletWeightTextBox.Value = 0.0;
		this.BallisticsBulletWeightTextBox.ZeroAllowed = true;
		this.BulletWeightMeasurementLabel.AutoSize = true;
		this.BulletWeightMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletWeightMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletWeightMeasurementLabel.Location = new System.Drawing.Point(500, 25);
		this.BulletWeightMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletWeightMeasurementLabel.Name = "BulletWeightMeasurementLabel";
		this.BulletWeightMeasurementLabel.Size = new System.Drawing.Size(16, 13);
		this.BulletWeightMeasurementLabel.TabIndex = 2;
		this.BulletWeightMeasurementLabel.Text = "gr";
		this.SaveReferenceBulletButton.AutoSize = true;
		this.SaveReferenceBulletButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SaveReferenceBulletButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SaveReferenceBulletButton.Location = new System.Drawing.Point(277, 248);
		this.SaveReferenceBulletButton.Margin = new System.Windows.Forms.Padding(2);
		this.SaveReferenceBulletButton.Name = "SaveReferenceBulletButton";
		this.SaveReferenceBulletButton.Size = new System.Drawing.Size(138, 23);
		this.SaveReferenceBulletButton.TabIndex = 2;
		this.SaveReferenceBulletButton.Text = "Save as Reference Data";
		this.SaveReferenceBulletButton.UseVisualStyleBackColor = true;
		this.RestoreReferenceBulletButton.AutoSize = true;
		this.RestoreReferenceBulletButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RestoreReferenceBulletButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RestoreReferenceBulletButton.Location = new System.Drawing.Point(450, 248);
		this.RestoreReferenceBulletButton.Margin = new System.Windows.Forms.Padding(2);
		this.RestoreReferenceBulletButton.Name = "RestoreReferenceBulletButton";
		this.RestoreReferenceBulletButton.Size = new System.Drawing.Size(138, 23);
		this.RestoreReferenceBulletButton.TabIndex = 3;
		this.RestoreReferenceBulletButton.Text = "Restore Reference Data";
		this.RestoreReferenceBulletButton.UseVisualStyleBackColor = true;
		this.label28.AutoSize = true;
		this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label28.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label28.Location = new System.Drawing.Point(329, 51);
		this.label28.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label28.Name = "label28";
		this.label28.Size = new System.Drawing.Size(85, 13);
		this.label28.TabIndex = 5;
		this.label28.Text = "Turret Click Inc.:";
		this.label26.AutoSize = true;
		this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label26.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label26.Location = new System.Drawing.Point(202, 50);
		this.label26.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label26.Name = "label26";
		this.label26.Size = new System.Drawing.Size(68, 13);
		this.label26.TabIndex = 6;
		this.label26.Text = "Sight Height:";
		this.label24.AutoSize = true;
		this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label24.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label24.Location = new System.Drawing.Point(44, 50);
		this.label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(67, 13);
		this.label24.TabIndex = 19;
		this.label24.Text = "Zero Range:";
		this.label18.AutoSize = true;
		this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label18.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label18.Location = new System.Drawing.Point(188, 25);
		this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(81, 13);
		this.label18.TabIndex = 1;
		this.label18.Text = "Bullet Diameter:";
		this.label16.AutoSize = true;
		this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label16.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label16.Location = new System.Drawing.Point(371, 25);
		this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(73, 13);
		this.label16.TabIndex = 8;
		this.label16.Text = "Bullet Weight:";
		this.label15.AutoSize = true;
		this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label15.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label15.Location = new System.Drawing.Point(13, 25);
		this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(98, 13);
		this.label15.TabIndex = 6;
		this.label15.Text = "Ballistic Coefficient:";
		this.AmmoTab.Controls.Add(this.AmmunitionFiltersGroupBox);
		this.AmmoTab.Controls.Add(this.AmmoInventoryGroup);
		this.AmmoTab.Controls.Add(this.AmmoPrintOptionsGroupBox);
		this.AmmoTab.Controls.Add(this.ViewAmmoButton);
		this.AmmoTab.Controls.Add(this.RemoveAmmoButton);
		this.AmmoTab.Controls.Add(this.EditAmmoButton);
		this.AmmoTab.Controls.Add(this.AddAmmoButton);
		this.AmmoTab.Location = new System.Drawing.Point(4, 22);
		this.AmmoTab.Name = "AmmoTab";
		this.AmmoTab.Padding = new System.Windows.Forms.Padding(3);
		this.AmmoTab.Size = new System.Drawing.Size(1465, 1025);
		this.AmmoTab.TabIndex = 10;
		this.AmmoTab.Text = "Ammunition";
		this.AmmoTab.UseVisualStyleBackColor = true;
		this.AmmunitionFiltersGroupBox.Controls.Add(this.AmmunitionFirearmTypeCombo);
		this.AmmunitionFiltersGroupBox.Controls.Add(this.AmmoMyReloadsCheckBox);
		this.AmmunitionFiltersGroupBox.Controls.Add(this.AmmoFactoryReloadsCheckBox);
		this.AmmunitionFiltersGroupBox.Controls.Add(this.AmmoMinStockCheckBox);
		this.AmmunitionFiltersGroupBox.Controls.Add(this.AmmoFactoryCheckBox);
		this.AmmunitionFiltersGroupBox.Controls.Add(this.AmmoNonZeroCheckBox);
		this.AmmunitionFiltersGroupBox.Controls.Add(label5);
		this.AmmunitionFiltersGroupBox.Controls.Add(label4);
		this.AmmunitionFiltersGroupBox.Controls.Add(this.AmmunitionCaliberCombo);
		this.AmmunitionFiltersGroupBox.Controls.Add(this.label52);
		this.AmmunitionFiltersGroupBox.Controls.Add(this.AmmunitionManufacturerCombo);
		this.AmmunitionFiltersGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmunitionFiltersGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.AmmunitionFiltersGroupBox.Location = new System.Drawing.Point(7, 6);
		this.AmmunitionFiltersGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.AmmunitionFiltersGroupBox.Name = "AmmunitionFiltersGroupBox";
		this.AmmunitionFiltersGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.AmmunitionFiltersGroupBox.Size = new System.Drawing.Size(621, 109);
		this.AmmunitionFiltersGroupBox.TabIndex = 16;
		this.AmmunitionFiltersGroupBox.TabStop = false;
		this.AmmunitionFiltersGroupBox.Text = "Filters";
		this.AmmoMyReloadsCheckBox.AutoSize = true;
		this.AmmoMyReloadsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoMyReloadsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoMyReloadsCheckBox.Location = new System.Drawing.Point(528, 27);
		this.AmmoMyReloadsCheckBox.Name = "AmmoMyReloadsCheckBox";
		this.AmmoMyReloadsCheckBox.Size = new System.Drawing.Size(82, 17);
		this.AmmoMyReloadsCheckBox.TabIndex = 23;
		this.AmmoMyReloadsCheckBox.Text = "My Reloads";
		this.AmmoMyReloadsCheckBox.UseVisualStyleBackColor = true;
		this.AmmoFactoryReloadsCheckBox.AutoSize = true;
		this.AmmoFactoryReloadsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoFactoryReloadsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoFactoryReloadsCheckBox.Location = new System.Drawing.Point(419, 27);
		this.AmmoFactoryReloadsCheckBox.Name = "AmmoFactoryReloadsCheckBox";
		this.AmmoFactoryReloadsCheckBox.Size = new System.Drawing.Size(103, 17);
		this.AmmoFactoryReloadsCheckBox.TabIndex = 22;
		this.AmmoFactoryReloadsCheckBox.Text = "Factory Reloads";
		this.AmmoFactoryReloadsCheckBox.UseVisualStyleBackColor = true;
		this.AmmoMinStockCheckBox.AutoSize = true;
		this.AmmoMinStockCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoMinStockCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoMinStockCheckBox.Location = new System.Drawing.Point(320, 73);
		this.AmmoMinStockCheckBox.Name = "AmmoMinStockCheckBox";
		this.AmmoMinStockCheckBox.Size = new System.Drawing.Size(183, 17);
		this.AmmoMinStockCheckBox.TabIndex = 20;
		this.AmmoMinStockCheckBox.Text = "Below Minimum Stock Level Only";
		this.AmmoMinStockCheckBox.UseVisualStyleBackColor = true;
		this.AmmoFactoryCheckBox.AutoSize = true;
		this.AmmoFactoryCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoFactoryCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoFactoryCheckBox.Location = new System.Drawing.Point(320, 27);
		this.AmmoFactoryCheckBox.Name = "AmmoFactoryCheckBox";
		this.AmmoFactoryCheckBox.Size = new System.Drawing.Size(93, 17);
		this.AmmoFactoryCheckBox.TabIndex = 19;
		this.AmmoFactoryCheckBox.Text = "Factory Ammo";
		this.AmmoFactoryCheckBox.UseVisualStyleBackColor = true;
		this.AmmoNonZeroCheckBox.AutoSize = true;
		this.AmmoNonZeroCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoNonZeroCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoNonZeroCheckBox.Location = new System.Drawing.Point(320, 50);
		this.AmmoNonZeroCheckBox.Name = "AmmoNonZeroCheckBox";
		this.AmmoNonZeroCheckBox.Size = new System.Drawing.Size(145, 17);
		this.AmmoNonZeroCheckBox.TabIndex = 18;
		this.AmmoNonZeroCheckBox.Text = "Non-Zero Quantities Only";
		this.AmmoNonZeroCheckBox.UseVisualStyleBackColor = true;
		this.AmmunitionCaliberCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.AmmunitionCaliberCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.AmmunitionCaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.AmmunitionCaliberCombo.DropDownWidth = 220;
		this.AmmunitionCaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmunitionCaliberCombo.FormattingEnabled = true;
		this.AmmunitionCaliberCombo.Items.AddRange(new object[1] { "Any Caliber" });
		this.AmmunitionCaliberCombo.Location = new System.Drawing.Point(81, 48);
		this.AmmunitionCaliberCombo.Margin = new System.Windows.Forms.Padding(2);
		this.AmmunitionCaliberCombo.Name = "AmmunitionCaliberCombo";
		this.AmmunitionCaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.AmmunitionCaliberCombo.TabIndex = 1;
		this.label52.AutoSize = true;
		this.label52.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label52.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label52.Location = new System.Drawing.Point(4, 76);
		this.label52.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label52.Name = "label52";
		this.label52.Size = new System.Drawing.Size(73, 13);
		this.label52.TabIndex = 4;
		this.label52.Text = "Manufacturer:";
		this.AmmunitionManufacturerCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.AmmunitionManufacturerCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.AmmunitionManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.AmmunitionManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmunitionManufacturerCombo.FormattingEnabled = true;
		this.AmmunitionManufacturerCombo.Items.AddRange(new object[1] { "Any Manufacturer" });
		this.AmmunitionManufacturerCombo.Location = new System.Drawing.Point(81, 73);
		this.AmmunitionManufacturerCombo.Margin = new System.Windows.Forms.Padding(2);
		this.AmmunitionManufacturerCombo.MaxDropDownItems = 15;
		this.AmmunitionManufacturerCombo.Name = "AmmunitionManufacturerCombo";
		this.AmmunitionManufacturerCombo.Size = new System.Drawing.Size(200, 21);
		this.AmmunitionManufacturerCombo.TabIndex = 2;
		this.AmmoInventoryGroup.Controls.Add(this.AmmoCostAnalysisButton);
		this.AmmoInventoryGroup.Controls.Add(this.ViewAmmoInventoryButton);
		this.AmmoInventoryGroup.Controls.Add(this.EditAmmoInventoryButton);
		this.AmmoInventoryGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoInventoryGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.AmmoInventoryGroup.Location = new System.Drawing.Point(891, 6);
		this.AmmoInventoryGroup.Name = "AmmoInventoryGroup";
		this.AmmoInventoryGroup.Size = new System.Drawing.Size(227, 109);
		this.AmmoInventoryGroup.TabIndex = 15;
		this.AmmoInventoryGroup.TabStop = false;
		this.AmmoInventoryGroup.Text = "Inventory";
		this.AmmoCostAnalysisButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoCostAnalysisButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoCostAnalysisButton.Location = new System.Drawing.Point(120, 26);
		this.AmmoCostAnalysisButton.Margin = new System.Windows.Forms.Padding(2);
		this.AmmoCostAnalysisButton.Name = "AmmoCostAnalysisButton";
		this.AmmoCostAnalysisButton.Size = new System.Drawing.Size(79, 23);
		this.AmmoCostAnalysisButton.TabIndex = 22;
		this.AmmoCostAnalysisButton.Text = "Cost Analysis";
		this.AmmoCostAnalysisButton.UseVisualStyleBackColor = true;
		this.ViewAmmoInventoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ViewAmmoInventoryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ViewAmmoInventoryButton.Location = new System.Drawing.Point(27, 56);
		this.ViewAmmoInventoryButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewAmmoInventoryButton.Name = "ViewAmmoInventoryButton";
		this.ViewAmmoInventoryButton.Size = new System.Drawing.Size(79, 23);
		this.ViewAmmoInventoryButton.TabIndex = 21;
		this.ViewAmmoInventoryButton.Text = "View Activity";
		this.ViewAmmoInventoryButton.UseVisualStyleBackColor = true;
		this.EditAmmoInventoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditAmmoInventoryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditAmmoInventoryButton.Location = new System.Drawing.Point(27, 26);
		this.EditAmmoInventoryButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditAmmoInventoryButton.Name = "EditAmmoInventoryButton";
		this.EditAmmoInventoryButton.Size = new System.Drawing.Size(79, 23);
		this.EditAmmoInventoryButton.TabIndex = 20;
		this.EditAmmoInventoryButton.Text = "Edit Activity";
		this.EditAmmoInventoryButton.UseVisualStyleBackColor = true;
		this.AmmoPrintOptionsGroupBox.Controls.Add(this.AmmoShowCostPerBoxCheckBox);
		this.AmmoPrintOptionsGroupBox.Controls.Add(this.NoAmmoListLabel);
		this.AmmoPrintOptionsGroupBox.Controls.Add(this.AmmoPrintCheckedRadioButton);
		this.AmmoPrintOptionsGroupBox.Controls.Add(this.AmmoPrintAllRadioButton);
		this.AmmoPrintOptionsGroupBox.Controls.Add(this.AmmoListPrintButton);
		this.AmmoPrintOptionsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoPrintOptionsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.AmmoPrintOptionsGroupBox.Location = new System.Drawing.Point(633, 6);
		this.AmmoPrintOptionsGroupBox.Name = "AmmoPrintOptionsGroupBox";
		this.AmmoPrintOptionsGroupBox.Size = new System.Drawing.Size(252, 109);
		this.AmmoPrintOptionsGroupBox.TabIndex = 9;
		this.AmmoPrintOptionsGroupBox.TabStop = false;
		this.AmmoPrintOptionsGroupBox.Text = "Print Options";
		this.AmmoShowCostPerBoxCheckBox.AutoSize = true;
		this.AmmoShowCostPerBoxCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoShowCostPerBoxCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoShowCostPerBoxCheckBox.Location = new System.Drawing.Point(19, 69);
		this.AmmoShowCostPerBoxCheckBox.Name = "AmmoShowCostPerBoxCheckBox";
		this.AmmoShowCostPerBoxCheckBox.Size = new System.Drawing.Size(117, 17);
		this.AmmoShowCostPerBoxCheckBox.TabIndex = 17;
		this.AmmoShowCostPerBoxCheckBox.Text = "Show Cost Per Box";
		this.AmmoShowCostPerBoxCheckBox.UseVisualStyleBackColor = true;
		this.NoAmmoListLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NoAmmoListLabel.ForeColor = System.Drawing.Color.Maroon;
		this.NoAmmoListLabel.Location = new System.Drawing.Point(15, 91);
		this.NoAmmoListLabel.Name = "NoAmmoListLabel";
		this.NoAmmoListLabel.Size = new System.Drawing.Size(231, 13);
		this.NoAmmoListLabel.TabIndex = 16;
		this.NoAmmoListLabel.Text = "No Ammo meets the filter criteria";
		this.NoAmmoListLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.AmmoPrintCheckedRadioButton.AutoCheck = false;
		this.AmmoPrintCheckedRadioButton.AutoSize = true;
		this.AmmoPrintCheckedRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoPrintCheckedRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoPrintCheckedRadioButton.Location = new System.Drawing.Point(19, 46);
		this.AmmoPrintCheckedRadioButton.Name = "AmmoPrintCheckedRadioButton";
		this.AmmoPrintCheckedRadioButton.Size = new System.Drawing.Size(92, 17);
		this.AmmoPrintCheckedRadioButton.TabIndex = 6;
		this.AmmoPrintCheckedRadioButton.TabStop = true;
		this.AmmoPrintCheckedRadioButton.Text = "Checked Only";
		this.AmmoPrintCheckedRadioButton.UseVisualStyleBackColor = true;
		this.AmmoPrintAllRadioButton.AutoCheck = false;
		this.AmmoPrintAllRadioButton.AutoSize = true;
		this.AmmoPrintAllRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoPrintAllRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoPrintAllRadioButton.Location = new System.Drawing.Point(19, 23);
		this.AmmoPrintAllRadioButton.Name = "AmmoPrintAllRadioButton";
		this.AmmoPrintAllRadioButton.Size = new System.Drawing.Size(117, 17);
		this.AmmoPrintAllRadioButton.TabIndex = 5;
		this.AmmoPrintAllRadioButton.TabStop = true;
		this.AmmoPrintAllRadioButton.Text = "All Ammo Displayed";
		this.AmmoPrintAllRadioButton.UseVisualStyleBackColor = true;
		this.AmmoListPrintButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoListPrintButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoListPrintButton.Location = new System.Drawing.Point(159, 45);
		this.AmmoListPrintButton.Name = "AmmoListPrintButton";
		this.AmmoListPrintButton.Size = new System.Drawing.Size(75, 23);
		this.AmmoListPrintButton.TabIndex = 4;
		this.AmmoListPrintButton.Text = "Print";
		this.AmmoListPrintButton.UseVisualStyleBackColor = true;
		this.ViewAmmoButton.Location = new System.Drawing.Point(511, 443);
		this.ViewAmmoButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewAmmoButton.Name = "ViewAmmoButton";
		this.ViewAmmoButton.Size = new System.Drawing.Size(56, 19);
		this.ViewAmmoButton.TabIndex = 7;
		this.ViewAmmoButton.Text = "View";
		this.ViewAmmoButton.UseVisualStyleBackColor = true;
		this.RemoveAmmoButton.Location = new System.Drawing.Point(583, 443);
		this.RemoveAmmoButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveAmmoButton.Name = "RemoveAmmoButton";
		this.RemoveAmmoButton.Size = new System.Drawing.Size(56, 19);
		this.RemoveAmmoButton.TabIndex = 8;
		this.RemoveAmmoButton.Text = "Remove";
		this.RemoveAmmoButton.UseVisualStyleBackColor = true;
		this.EditAmmoButton.Location = new System.Drawing.Point(438, 443);
		this.EditAmmoButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditAmmoButton.Name = "EditAmmoButton";
		this.EditAmmoButton.Size = new System.Drawing.Size(56, 19);
		this.EditAmmoButton.TabIndex = 6;
		this.EditAmmoButton.Text = "Edit";
		this.EditAmmoButton.UseVisualStyleBackColor = true;
		this.AddAmmoButton.Location = new System.Drawing.Point(357, 443);
		this.AddAmmoButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddAmmoButton.Name = "AddAmmoButton";
		this.AddAmmoButton.Size = new System.Drawing.Size(56, 19);
		this.AddAmmoButton.TabIndex = 5;
		this.AddAmmoButton.Text = "Add";
		this.AddAmmoButton.UseVisualStyleBackColor = true;
		this.BatchEditorTab.Controls.Add(this.BatchNotTrackedLabel);
		this.BatchEditorTab.Controls.Add(this.NoInventoryWarningLabel);
		this.BatchEditorTab.Controls.Add(this.BatchEditorActionsGroupBox);
		this.BatchEditorTab.Controls.Add(this.ViewBatchButton);
		this.BatchEditorTab.Controls.Add(this.RemoveBatchButton);
		this.BatchEditorTab.Controls.Add(this.EditBatchButton);
		this.BatchEditorTab.Controls.Add(this.AddBatchButton);
		this.BatchEditorTab.Controls.Add(this.BatchFiltersGroupBox);
		this.BatchEditorTab.Location = new System.Drawing.Point(4, 22);
		this.BatchEditorTab.Margin = new System.Windows.Forms.Padding(2);
		this.BatchEditorTab.Name = "BatchEditorTab";
		this.BatchEditorTab.Size = new System.Drawing.Size(1465, 1025);
		this.BatchEditorTab.TabIndex = 2;
		this.BatchEditorTab.Text = "Batch Data";
		this.BatchEditorTab.ToolTipText = "Manage batches of cartridges that you create.";
		this.BatchEditorTab.UseVisualStyleBackColor = true;
		this.BatchNotTrackedLabel.AutoSize = true;
		this.BatchNotTrackedLabel.Location = new System.Drawing.Point(14, 444);
		this.BatchNotTrackedLabel.Name = "BatchNotTrackedLabel";
		this.BatchNotTrackedLabel.Size = new System.Drawing.Size(136, 13);
		this.BatchNotTrackedLabel.TabIndex = 17;
		this.BatchNotTrackedLabel.Text = "* = Not tracked in inventory";
		this.NoInventoryWarningLabel.ForeColor = System.Drawing.Color.DarkRed;
		this.NoInventoryWarningLabel.Location = new System.Drawing.Point(1048, 29);
		this.NoInventoryWarningLabel.Name = "NoInventoryWarningLabel";
		this.NoInventoryWarningLabel.Size = new System.Drawing.Size(270, 70);
		this.NoInventoryWarningLabel.TabIndex = 16;
		this.NoInventoryWarningLabel.Text = "No Inventory Warning Label";
		this.BatchEditorActionsGroupBox.Controls.Add(this.CopyBatchButton);
		this.BatchEditorActionsGroupBox.Controls.Add(this.PrintCheckedBatchLabelsButton);
		this.BatchEditorActionsGroupBox.Controls.Add(this.ShowArchivedBatchesCheckBox);
		this.BatchEditorActionsGroupBox.Controls.Add(this.UnarchiveCheckedButton);
		this.BatchEditorActionsGroupBox.Controls.Add(this.ArchiveCheckedButton);
		this.BatchEditorActionsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchEditorActionsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.BatchEditorActionsGroupBox.Location = new System.Drawing.Point(619, 16);
		this.BatchEditorActionsGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.BatchEditorActionsGroupBox.Name = "BatchEditorActionsGroupBox";
		this.BatchEditorActionsGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.BatchEditorActionsGroupBox.Size = new System.Drawing.Size(424, 83);
		this.BatchEditorActionsGroupBox.TabIndex = 15;
		this.BatchEditorActionsGroupBox.TabStop = false;
		this.BatchEditorActionsGroupBox.Text = "Additional Actions";
		this.CopyBatchButton.Enabled = false;
		this.CopyBatchButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CopyBatchButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CopyBatchButton.Location = new System.Drawing.Point(12, 24);
		this.CopyBatchButton.Margin = new System.Windows.Forms.Padding(2);
		this.CopyBatchButton.Name = "CopyBatchButton";
		this.CopyBatchButton.Size = new System.Drawing.Size(88, 22);
		this.CopyBatchButton.TabIndex = 10;
		this.CopyBatchButton.Text = "Copy Batch";
		this.CopyBatchButton.UseVisualStyleBackColor = true;
		this.CopyBatchButton.Visible = false;
		this.PrintCheckedBatchLabelsButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PrintCheckedBatchLabelsButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PrintCheckedBatchLabelsButton.Location = new System.Drawing.Point(256, 51);
		this.PrintCheckedBatchLabelsButton.Margin = new System.Windows.Forms.Padding(2);
		this.PrintCheckedBatchLabelsButton.Name = "PrintCheckedBatchLabelsButton";
		this.PrintCheckedBatchLabelsButton.Size = new System.Drawing.Size(157, 19);
		this.PrintCheckedBatchLabelsButton.TabIndex = 9;
		this.PrintCheckedBatchLabelsButton.Text = "Print Checked Batch Labels";
		this.PrintCheckedBatchLabelsButton.UseVisualStyleBackColor = true;
		this.ShowArchivedBatchesCheckBox.AutoCheck = false;
		this.ShowArchivedBatchesCheckBox.AutoSize = true;
		this.ShowArchivedBatchesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShowArchivedBatchesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShowArchivedBatchesCheckBox.Location = new System.Drawing.Point(256, 24);
		this.ShowArchivedBatchesCheckBox.Name = "ShowArchivedBatchesCheckBox";
		this.ShowArchivedBatchesCheckBox.Size = new System.Drawing.Size(140, 17);
		this.ShowArchivedBatchesCheckBox.TabIndex = 8;
		this.ShowArchivedBatchesCheckBox.Text = "Show Archived Batches";
		this.ShowArchivedBatchesCheckBox.UseVisualStyleBackColor = true;
		this.UnarchiveCheckedButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.UnarchiveCheckedButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.UnarchiveCheckedButton.Location = new System.Drawing.Point(123, 51);
		this.UnarchiveCheckedButton.Margin = new System.Windows.Forms.Padding(2);
		this.UnarchiveCheckedButton.Name = "UnarchiveCheckedButton";
		this.UnarchiveCheckedButton.Size = new System.Drawing.Size(115, 19);
		this.UnarchiveCheckedButton.TabIndex = 7;
		this.UnarchiveCheckedButton.Text = "Unarchive Checked";
		this.UnarchiveCheckedButton.UseVisualStyleBackColor = true;
		this.ArchiveCheckedButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ArchiveCheckedButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ArchiveCheckedButton.Location = new System.Drawing.Point(123, 24);
		this.ArchiveCheckedButton.Margin = new System.Windows.Forms.Padding(2);
		this.ArchiveCheckedButton.Name = "ArchiveCheckedButton";
		this.ArchiveCheckedButton.Size = new System.Drawing.Size(115, 19);
		this.ArchiveCheckedButton.TabIndex = 5;
		this.ArchiveCheckedButton.Text = "Archive Checked";
		this.ArchiveCheckedButton.UseVisualStyleBackColor = true;
		this.ViewBatchButton.Location = new System.Drawing.Point(487, 444);
		this.ViewBatchButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewBatchButton.Name = "ViewBatchButton";
		this.ViewBatchButton.Size = new System.Drawing.Size(56, 19);
		this.ViewBatchButton.TabIndex = 3;
		this.ViewBatchButton.Text = "View";
		this.ViewBatchButton.UseVisualStyleBackColor = true;
		this.RemoveBatchButton.Location = new System.Drawing.Point(559, 444);
		this.RemoveBatchButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveBatchButton.Name = "RemoveBatchButton";
		this.RemoveBatchButton.Size = new System.Drawing.Size(56, 19);
		this.RemoveBatchButton.TabIndex = 4;
		this.RemoveBatchButton.Text = "Remove";
		this.RemoveBatchButton.UseVisualStyleBackColor = true;
		this.EditBatchButton.Location = new System.Drawing.Point(414, 444);
		this.EditBatchButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditBatchButton.Name = "EditBatchButton";
		this.EditBatchButton.Size = new System.Drawing.Size(56, 19);
		this.EditBatchButton.TabIndex = 2;
		this.EditBatchButton.Text = "Edit";
		this.EditBatchButton.UseVisualStyleBackColor = true;
		this.AddBatchButton.Location = new System.Drawing.Point(333, 444);
		this.AddBatchButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddBatchButton.Name = "AddBatchButton";
		this.AddBatchButton.Size = new System.Drawing.Size(56, 19);
		this.AddBatchButton.TabIndex = 1;
		this.AddBatchButton.Text = "Add";
		this.AddBatchButton.UseVisualStyleBackColor = true;
		this.BatchFiltersGroupBox.Controls.Add(label8);
		this.BatchFiltersGroupBox.Controls.Add(this.BatchFirearmTypeCombo);
		this.BatchFiltersGroupBox.Controls.Add(label7);
		this.BatchFiltersGroupBox.Controls.Add(this.BatchCaliberCombo);
		this.BatchFiltersGroupBox.Controls.Add(this.BatchBulletLabel);
		this.BatchFiltersGroupBox.Controls.Add(this.BatchBulletCombo);
		this.BatchFiltersGroupBox.Controls.Add(label6);
		this.BatchFiltersGroupBox.Controls.Add(this.BatchPowderCombo);
		this.BatchFiltersGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchFiltersGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.BatchFiltersGroupBox.Location = new System.Drawing.Point(12, 16);
		this.BatchFiltersGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.BatchFiltersGroupBox.Name = "BatchFiltersGroupBox";
		this.BatchFiltersGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.BatchFiltersGroupBox.Size = new System.Drawing.Size(603, 83);
		this.BatchFiltersGroupBox.TabIndex = 0;
		this.BatchFiltersGroupBox.TabStop = false;
		this.BatchFiltersGroupBox.Text = "Filters";
		this.BatchCaliberCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.BatchCaliberCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.BatchCaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BatchCaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchCaliberCombo.FormattingEnabled = true;
		this.BatchCaliberCombo.Location = new System.Drawing.Point(83, 47);
		this.BatchCaliberCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BatchCaliberCombo.Name = "BatchCaliberCombo";
		this.BatchCaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.BatchCaliberCombo.TabIndex = 1;
		this.BatchBulletLabel.AutoSize = true;
		this.BatchBulletLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchBulletLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BatchBulletLabel.Location = new System.Drawing.Point(302, 24);
		this.BatchBulletLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BatchBulletLabel.Name = "BatchBulletLabel";
		this.BatchBulletLabel.Size = new System.Drawing.Size(36, 13);
		this.BatchBulletLabel.TabIndex = 4;
		this.BatchBulletLabel.Text = "Bullet:";
		this.BatchBulletCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.BatchBulletCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.BatchBulletCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BatchBulletCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchBulletCombo.FormattingEnabled = true;
		this.BatchBulletCombo.Location = new System.Drawing.Point(343, 22);
		this.BatchBulletCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BatchBulletCombo.MaxDropDownItems = 15;
		this.BatchBulletCombo.Name = "BatchBulletCombo";
		this.BatchBulletCombo.Size = new System.Drawing.Size(250, 21);
		this.BatchBulletCombo.TabIndex = 2;
		this.BatchPowderCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.BatchPowderCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.BatchPowderCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BatchPowderCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchPowderCombo.FormattingEnabled = true;
		this.BatchPowderCombo.Location = new System.Drawing.Point(343, 46);
		this.BatchPowderCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BatchPowderCombo.Name = "BatchPowderCombo";
		this.BatchPowderCombo.Size = new System.Drawing.Size(200, 21);
		this.BatchPowderCombo.TabIndex = 3;
		this.LoadDataTab.Controls.Add(this.LoadDataListViewInfoLabel);
		this.LoadDataTab.Controls.Add(this.ViewLoadButton);
		this.LoadDataTab.Controls.Add(this.RemoveLoadButton);
		this.LoadDataTab.Controls.Add(this.EditLoadButton);
		this.LoadDataTab.Controls.Add(this.AddLoadButton);
		this.LoadDataTab.Controls.Add(this.LoadDataFiltersGroupBox);
		this.LoadDataTab.Controls.Add(this.groupBox5);
		this.LoadDataTab.Location = new System.Drawing.Point(4, 22);
		this.LoadDataTab.Margin = new System.Windows.Forms.Padding(2);
		this.LoadDataTab.Name = "LoadDataTab";
		this.LoadDataTab.Padding = new System.Windows.Forms.Padding(2);
		this.LoadDataTab.Size = new System.Drawing.Size(1465, 1025);
		this.LoadDataTab.TabIndex = 1;
		this.LoadDataTab.Text = "Load Data";
		this.LoadDataTab.ToolTipText = "Manage list of loads.";
		this.LoadDataTab.UseVisualStyleBackColor = true;
		this.LoadDataListViewInfoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataListViewInfoLabel.Location = new System.Drawing.Point(22, 105);
		this.LoadDataListViewInfoLabel.Name = "LoadDataListViewInfoLabel";
		this.LoadDataListViewInfoLabel.Size = new System.Drawing.Size(967, 13);
		this.LoadDataListViewInfoLabel.TabIndex = 13;
		this.LoadDataListViewInfoLabel.Text = "NOTE: Charge weights listed in bold have been used in one or more batches.";
		this.LoadDataListViewInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.ViewLoadButton.Location = new System.Drawing.Point(519, 352);
		this.ViewLoadButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewLoadButton.Name = "ViewLoadButton";
		this.ViewLoadButton.Size = new System.Drawing.Size(56, 19);
		this.ViewLoadButton.TabIndex = 3;
		this.ViewLoadButton.Text = "View";
		this.ViewLoadButton.UseVisualStyleBackColor = true;
		this.RemoveLoadButton.Location = new System.Drawing.Point(604, 352);
		this.RemoveLoadButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveLoadButton.Name = "RemoveLoadButton";
		this.RemoveLoadButton.Size = new System.Drawing.Size(56, 20);
		this.RemoveLoadButton.TabIndex = 4;
		this.RemoveLoadButton.Text = "Remove";
		this.RemoveLoadButton.UseVisualStyleBackColor = true;
		this.EditLoadButton.Location = new System.Drawing.Point(438, 352);
		this.EditLoadButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditLoadButton.Name = "EditLoadButton";
		this.EditLoadButton.Size = new System.Drawing.Size(56, 20);
		this.EditLoadButton.TabIndex = 2;
		this.EditLoadButton.Text = "Edit";
		this.EditLoadButton.UseVisualStyleBackColor = true;
		this.AddLoadButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.AddLoadButton.Location = new System.Drawing.Point(358, 352);
		this.AddLoadButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddLoadButton.Name = "AddLoadButton";
		this.AddLoadButton.Size = new System.Drawing.Size(56, 20);
		this.AddLoadButton.TabIndex = 1;
		this.AddLoadButton.Text = "Add";
		this.AddLoadButton.UseVisualStyleBackColor = true;
		this.LoadDataFiltersGroupBox.Controls.Add(label12);
		this.LoadDataFiltersGroupBox.Controls.Add(this.LoadDataFirearmTypeCombo);
		this.LoadDataFiltersGroupBox.Controls.Add(label11);
		this.LoadDataFiltersGroupBox.Controls.Add(this.LoadDataCaliberCombo);
		this.LoadDataFiltersGroupBox.Controls.Add(label10);
		this.LoadDataFiltersGroupBox.Controls.Add(this.LoadDataBulletCombo);
		this.LoadDataFiltersGroupBox.Controls.Add(label9);
		this.LoadDataFiltersGroupBox.Controls.Add(this.LoadDataPowderCombo);
		this.LoadDataFiltersGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataFiltersGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.LoadDataFiltersGroupBox.Location = new System.Drawing.Point(12, 16);
		this.LoadDataFiltersGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.LoadDataFiltersGroupBox.Name = "LoadDataFiltersGroupBox";
		this.LoadDataFiltersGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.LoadDataFiltersGroupBox.Size = new System.Drawing.Size(603, 83);
		this.LoadDataFiltersGroupBox.TabIndex = 0;
		this.LoadDataFiltersGroupBox.TabStop = false;
		this.LoadDataFiltersGroupBox.Text = "Filters";
		this.LoadDataCaliberCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.LoadDataCaliberCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.LoadDataCaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.LoadDataCaliberCombo.DropDownWidth = 220;
		this.LoadDataCaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataCaliberCombo.FormattingEnabled = true;
		this.LoadDataCaliberCombo.Location = new System.Drawing.Point(83, 47);
		this.LoadDataCaliberCombo.Margin = new System.Windows.Forms.Padding(2);
		this.LoadDataCaliberCombo.Name = "LoadDataCaliberCombo";
		this.LoadDataCaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.LoadDataCaliberCombo.TabIndex = 1;
		this.LoadDataBulletCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.LoadDataBulletCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.LoadDataBulletCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.LoadDataBulletCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataBulletCombo.FormattingEnabled = true;
		this.LoadDataBulletCombo.Location = new System.Drawing.Point(343, 22);
		this.LoadDataBulletCombo.Margin = new System.Windows.Forms.Padding(2);
		this.LoadDataBulletCombo.MaxDropDownItems = 15;
		this.LoadDataBulletCombo.Name = "LoadDataBulletCombo";
		this.LoadDataBulletCombo.Size = new System.Drawing.Size(250, 21);
		this.LoadDataBulletCombo.TabIndex = 2;
		this.LoadDataPowderCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.LoadDataPowderCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.LoadDataPowderCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.LoadDataPowderCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataPowderCombo.FormattingEnabled = true;
		this.LoadDataPowderCombo.Location = new System.Drawing.Point(343, 46);
		this.LoadDataPowderCombo.Margin = new System.Windows.Forms.Padding(2);
		this.LoadDataPowderCombo.Name = "LoadDataPowderCombo";
		this.LoadDataPowderCombo.Size = new System.Drawing.Size(200, 21);
		this.LoadDataPowderCombo.TabIndex = 3;
		this.groupBox5.Controls.Add(this.ShareFileButton);
		this.groupBox5.Controls.Add(this.LoadDataDeselectAllButton);
		this.groupBox5.Controls.Add(this.LoadShoppingListButton);
		this.groupBox5.Controls.Add(this.LoadDataSelectAllButton);
		this.groupBox5.Controls.Add(this.EvaluateLoadButton);
		this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox5.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox5.Location = new System.Drawing.Point(619, 16);
		this.groupBox5.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox5.Name = "groupBox5";
		this.groupBox5.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox5.Size = new System.Drawing.Size(358, 83);
		this.groupBox5.TabIndex = 11;
		this.groupBox5.TabStop = false;
		this.groupBox5.Text = "Additional Actions";
		this.ShareFileButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.ShareFileButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShareFileButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShareFileButton.Location = new System.Drawing.Point(235, 20);
		this.ShareFileButton.Margin = new System.Windows.Forms.Padding(2);
		this.ShareFileButton.Name = "ShareFileButton";
		this.ShareFileButton.Size = new System.Drawing.Size(109, 20);
		this.ShareFileButton.TabIndex = 6;
		this.ShareFileButton.Text = "Export Share File";
		this.ShareFileButton.UseVisualStyleBackColor = true;
		this.LoadDataDeselectAllButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.LoadDataDeselectAllButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataDeselectAllButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadDataDeselectAllButton.Location = new System.Drawing.Point(14, 45);
		this.LoadDataDeselectAllButton.Margin = new System.Windows.Forms.Padding(2);
		this.LoadDataDeselectAllButton.Name = "LoadDataDeselectAllButton";
		this.LoadDataDeselectAllButton.Size = new System.Drawing.Size(80, 20);
		this.LoadDataDeselectAllButton.TabIndex = 12;
		this.LoadDataDeselectAllButton.Text = "Uncheck All";
		this.LoadDataDeselectAllButton.UseVisualStyleBackColor = true;
		this.LoadShoppingListButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.LoadShoppingListButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadShoppingListButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadShoppingListButton.Location = new System.Drawing.Point(110, 45);
		this.LoadShoppingListButton.Margin = new System.Windows.Forms.Padding(2);
		this.LoadShoppingListButton.Name = "LoadShoppingListButton";
		this.LoadShoppingListButton.Size = new System.Drawing.Size(109, 20);
		this.LoadShoppingListButton.TabIndex = 8;
		this.LoadShoppingListButton.Text = "Shopping List";
		this.LoadShoppingListButton.UseVisualStyleBackColor = true;
		this.LoadDataSelectAllButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.LoadDataSelectAllButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataSelectAllButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadDataSelectAllButton.Location = new System.Drawing.Point(14, 21);
		this.LoadDataSelectAllButton.Margin = new System.Windows.Forms.Padding(2);
		this.LoadDataSelectAllButton.Name = "LoadDataSelectAllButton";
		this.LoadDataSelectAllButton.Size = new System.Drawing.Size(80, 20);
		this.LoadDataSelectAllButton.TabIndex = 10;
		this.LoadDataSelectAllButton.Text = "Check All";
		this.LoadDataSelectAllButton.UseVisualStyleBackColor = true;
		this.EvaluateLoadButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.EvaluateLoadButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EvaluateLoadButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EvaluateLoadButton.Location = new System.Drawing.Point(110, 21);
		this.EvaluateLoadButton.Margin = new System.Windows.Forms.Padding(2);
		this.EvaluateLoadButton.Name = "EvaluateLoadButton";
		this.EvaluateLoadButton.Size = new System.Drawing.Size(109, 20);
		this.EvaluateLoadButton.TabIndex = 7;
		this.EvaluateLoadButton.Text = "Evaluate";
		this.EvaluateLoadButton.UseVisualStyleBackColor = true;
		this.SuppliesTab.Controls.Add(this.groupBox4);
		this.SuppliesTab.Controls.Add(this.SuppliesInventoryGroup);
		this.SuppliesTab.Controls.Add(this.SuppliesPrintOptionsGroupBox);
		this.SuppliesTab.Controls.Add(this.SupplyCountLabel);
		this.SuppliesTab.Controls.Add(this.ViewSupplyButton);
		this.SuppliesTab.Controls.Add(this.RemoveSupplyButton);
		this.SuppliesTab.Controls.Add(this.EditSupplyButton);
		this.SuppliesTab.Controls.Add(this.AddSupplyButton);
		this.SuppliesTab.Location = new System.Drawing.Point(4, 22);
		this.SuppliesTab.Margin = new System.Windows.Forms.Padding(2);
		this.SuppliesTab.Name = "SuppliesTab";
		this.SuppliesTab.Padding = new System.Windows.Forms.Padding(2);
		this.SuppliesTab.Size = new System.Drawing.Size(1465, 1025);
		this.SuppliesTab.TabIndex = 0;
		this.SuppliesTab.Text = "Supplies";
		this.SuppliesTab.ToolTipText = "Manage list of reloading supplies that you use.";
		this.SuppliesTab.UseVisualStyleBackColor = true;
		this.groupBox4.Controls.Add(this.SupplyCaliberCombo);
		this.groupBox4.Controls.Add(this.SupplyCaliberLabel);
		this.groupBox4.Controls.Add(this.SupplyTypeCombo);
		this.groupBox4.Controls.Add(this.SupplyFirearmTypeCombo);
		this.groupBox4.Controls.Add(this.SupplyManufacturerCombo);
		this.groupBox4.Controls.Add(label15);
		this.groupBox4.Controls.Add(this.HideUncheckedSuppliesCheckBox);
		this.groupBox4.Controls.Add(this.DeselectAllSuppliesButton);
		this.groupBox4.Controls.Add(label14);
		this.groupBox4.Controls.Add(this.SelectAllSuppliesButton);
		this.groupBox4.Controls.Add(this.SuppliesMinStockCheckBox);
		this.groupBox4.Controls.Add(this.SuppliesNonZeroCheckBox);
		this.groupBox4.Controls.Add(label13);
		this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox4.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox4.Location = new System.Drawing.Point(8, 5);
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.Size = new System.Drawing.Size(565, 109);
		this.groupBox4.TabIndex = 0;
		this.groupBox4.TabStop = false;
		this.groupBox4.Text = "Filters";
		this.SupplyCaliberCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.SupplyCaliberCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.SupplyCaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.SupplyCaliberCombo.DropDownWidth = 220;
		this.SupplyCaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.SupplyCaliberCombo.FormattingEnabled = true;
		this.SupplyCaliberCombo.Location = new System.Drawing.Point(83, 50);
		this.SupplyCaliberCombo.Margin = new System.Windows.Forms.Padding(2);
		this.SupplyCaliberCombo.Name = "SupplyCaliberCombo";
		this.SupplyCaliberCombo.Size = new System.Drawing.Size(153, 21);
		this.SupplyCaliberCombo.TabIndex = 2;
		this.SupplyCaliberLabel.AutoSize = true;
		this.SupplyCaliberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SupplyCaliberLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SupplyCaliberLabel.Location = new System.Drawing.Point(37, 53);
		this.SupplyCaliberLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.SupplyCaliberLabel.Name = "SupplyCaliberLabel";
		this.SupplyCaliberLabel.Size = new System.Drawing.Size(42, 13);
		this.SupplyCaliberLabel.TabIndex = 24;
		this.SupplyCaliberLabel.Text = "Caliber:";
		this.SupplyTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.SupplyTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.SupplyTypeCombo.FormattingEnabled = true;
		this.SupplyTypeCombo.Location = new System.Drawing.Point(83, 20);
		this.SupplyTypeCombo.Name = "SupplyTypeCombo";
		this.SupplyTypeCombo.Size = new System.Drawing.Size(121, 24);
		this.SupplyTypeCombo.TabIndex = 0;
		this.SupplyManufacturerCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.SupplyManufacturerCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.SupplyManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.SupplyManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.SupplyManufacturerCombo.FormattingEnabled = true;
		this.SupplyManufacturerCombo.Location = new System.Drawing.Point(83, 78);
		this.SupplyManufacturerCombo.Margin = new System.Windows.Forms.Padding(2);
		this.SupplyManufacturerCombo.Name = "SupplyManufacturerCombo";
		this.SupplyManufacturerCombo.Size = new System.Drawing.Size(153, 21);
		this.SupplyManufacturerCombo.TabIndex = 3;
		this.HideUncheckedSuppliesCheckBox.AutoSize = true;
		this.HideUncheckedSuppliesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HideUncheckedSuppliesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.HideUncheckedSuppliesCheckBox.Location = new System.Drawing.Point(270, 87);
		this.HideUncheckedSuppliesCheckBox.Name = "HideUncheckedSuppliesCheckBox";
		this.HideUncheckedSuppliesCheckBox.Size = new System.Drawing.Size(150, 17);
		this.HideUncheckedSuppliesCheckBox.TabIndex = 8;
		this.HideUncheckedSuppliesCheckBox.Text = "Hide Unchecked Supplies";
		this.HideUncheckedSuppliesCheckBox.UseVisualStyleBackColor = true;
		this.DeselectAllSuppliesButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DeselectAllSuppliesButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DeselectAllSuppliesButton.Location = new System.Drawing.Point(464, 73);
		this.DeselectAllSuppliesButton.Margin = new System.Windows.Forms.Padding(2);
		this.DeselectAllSuppliesButton.Name = "DeselectAllSuppliesButton";
		this.DeselectAllSuppliesButton.Size = new System.Drawing.Size(83, 19);
		this.DeselectAllSuppliesButton.TabIndex = 7;
		this.DeselectAllSuppliesButton.Text = "Uncheck All";
		this.DeselectAllSuppliesButton.UseVisualStyleBackColor = true;
		this.SelectAllSuppliesButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SelectAllSuppliesButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SelectAllSuppliesButton.Location = new System.Drawing.Point(464, 51);
		this.SelectAllSuppliesButton.Margin = new System.Windows.Forms.Padding(2);
		this.SelectAllSuppliesButton.Name = "SelectAllSuppliesButton";
		this.SelectAllSuppliesButton.Size = new System.Drawing.Size(83, 19);
		this.SelectAllSuppliesButton.TabIndex = 6;
		this.SelectAllSuppliesButton.Text = "Check All";
		this.SelectAllSuppliesButton.UseVisualStyleBackColor = true;
		this.SuppliesMinStockCheckBox.AutoSize = true;
		this.SuppliesMinStockCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SuppliesMinStockCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SuppliesMinStockCheckBox.Location = new System.Drawing.Point(270, 67);
		this.SuppliesMinStockCheckBox.Name = "SuppliesMinStockCheckBox";
		this.SuppliesMinStockCheckBox.Size = new System.Drawing.Size(183, 17);
		this.SuppliesMinStockCheckBox.TabIndex = 5;
		this.SuppliesMinStockCheckBox.Text = "Below Minimum Stock Level Only";
		this.SuppliesMinStockCheckBox.UseVisualStyleBackColor = true;
		this.SuppliesNonZeroCheckBox.AutoSize = true;
		this.SuppliesNonZeroCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SuppliesNonZeroCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SuppliesNonZeroCheckBox.Location = new System.Drawing.Point(270, 47);
		this.SuppliesNonZeroCheckBox.Name = "SuppliesNonZeroCheckBox";
		this.SuppliesNonZeroCheckBox.Size = new System.Drawing.Size(145, 17);
		this.SuppliesNonZeroCheckBox.TabIndex = 4;
		this.SuppliesNonZeroCheckBox.Text = "Non-Zero Quantities Only";
		this.SuppliesNonZeroCheckBox.UseVisualStyleBackColor = true;
		this.SuppliesInventoryGroup.Controls.Add(this.SuppliesCostAnalysisButton);
		this.SuppliesInventoryGroup.Controls.Add(this.ViewInventoryButton);
		this.SuppliesInventoryGroup.Controls.Add(this.EditInventoryButton);
		this.SuppliesInventoryGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.SuppliesInventoryGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.SuppliesInventoryGroup.Location = new System.Drawing.Point(837, 5);
		this.SuppliesInventoryGroup.Name = "SuppliesInventoryGroup";
		this.SuppliesInventoryGroup.Size = new System.Drawing.Size(227, 109);
		this.SuppliesInventoryGroup.TabIndex = 14;
		this.SuppliesInventoryGroup.TabStop = false;
		this.SuppliesInventoryGroup.Text = "Inventory";
		this.SuppliesCostAnalysisButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SuppliesCostAnalysisButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SuppliesCostAnalysisButton.Location = new System.Drawing.Point(120, 26);
		this.SuppliesCostAnalysisButton.Margin = new System.Windows.Forms.Padding(2);
		this.SuppliesCostAnalysisButton.Name = "SuppliesCostAnalysisButton";
		this.SuppliesCostAnalysisButton.Size = new System.Drawing.Size(79, 23);
		this.SuppliesCostAnalysisButton.TabIndex = 22;
		this.SuppliesCostAnalysisButton.Text = "Cost Analysis";
		this.SuppliesCostAnalysisButton.UseVisualStyleBackColor = true;
		this.ViewInventoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ViewInventoryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ViewInventoryButton.Location = new System.Drawing.Point(27, 56);
		this.ViewInventoryButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewInventoryButton.Name = "ViewInventoryButton";
		this.ViewInventoryButton.Size = new System.Drawing.Size(79, 23);
		this.ViewInventoryButton.TabIndex = 21;
		this.ViewInventoryButton.Text = "View Activity";
		this.ViewInventoryButton.UseVisualStyleBackColor = true;
		this.EditInventoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditInventoryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditInventoryButton.Location = new System.Drawing.Point(27, 26);
		this.EditInventoryButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditInventoryButton.Name = "EditInventoryButton";
		this.EditInventoryButton.Size = new System.Drawing.Size(79, 23);
		this.EditInventoryButton.TabIndex = 20;
		this.EditInventoryButton.Text = "Edit Activity";
		this.EditInventoryButton.UseVisualStyleBackColor = true;
		this.SuppliesPrintOptionsGroupBox.Controls.Add(this.SupplyListFilterCountLabel);
		this.SuppliesPrintOptionsGroupBox.Controls.Add(this.SuppliesPrintCheckedRadioButton);
		this.SuppliesPrintOptionsGroupBox.Controls.Add(this.SuppliesPrintAllRadioButton);
		this.SuppliesPrintOptionsGroupBox.Controls.Add(this.SupplyListPrintButton);
		this.SuppliesPrintOptionsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.SuppliesPrintOptionsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.SuppliesPrintOptionsGroupBox.Location = new System.Drawing.Point(579, 5);
		this.SuppliesPrintOptionsGroupBox.Name = "SuppliesPrintOptionsGroupBox";
		this.SuppliesPrintOptionsGroupBox.Size = new System.Drawing.Size(252, 109);
		this.SuppliesPrintOptionsGroupBox.TabIndex = 13;
		this.SuppliesPrintOptionsGroupBox.TabStop = false;
		this.SuppliesPrintOptionsGroupBox.Text = "Print Options";
		this.SupplyListFilterCountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SupplyListFilterCountLabel.ForeColor = System.Drawing.Color.Maroon;
		this.SupplyListFilterCountLabel.Location = new System.Drawing.Point(15, 83);
		this.SupplyListFilterCountLabel.Name = "SupplyListFilterCountLabel";
		this.SupplyListFilterCountLabel.Size = new System.Drawing.Size(231, 13);
		this.SupplyListFilterCountLabel.TabIndex = 15;
		this.SupplyListFilterCountLabel.Text = "No supplies meet the filter criteria";
		this.SupplyListFilterCountLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.SuppliesPrintCheckedRadioButton.AutoCheck = false;
		this.SuppliesPrintCheckedRadioButton.AutoSize = true;
		this.SuppliesPrintCheckedRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SuppliesPrintCheckedRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SuppliesPrintCheckedRadioButton.Location = new System.Drawing.Point(19, 47);
		this.SuppliesPrintCheckedRadioButton.Name = "SuppliesPrintCheckedRadioButton";
		this.SuppliesPrintCheckedRadioButton.Size = new System.Drawing.Size(92, 17);
		this.SuppliesPrintCheckedRadioButton.TabIndex = 2;
		this.SuppliesPrintCheckedRadioButton.TabStop = true;
		this.SuppliesPrintCheckedRadioButton.Text = "Checked Only";
		this.SuppliesPrintCheckedRadioButton.UseVisualStyleBackColor = true;
		this.SuppliesPrintAllRadioButton.AutoCheck = false;
		this.SuppliesPrintAllRadioButton.AutoSize = true;
		this.SuppliesPrintAllRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SuppliesPrintAllRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SuppliesPrintAllRadioButton.Location = new System.Drawing.Point(19, 24);
		this.SuppliesPrintAllRadioButton.Name = "SuppliesPrintAllRadioButton";
		this.SuppliesPrintAllRadioButton.Size = new System.Drawing.Size(128, 17);
		this.SuppliesPrintAllRadioButton.TabIndex = 1;
		this.SuppliesPrintAllRadioButton.TabStop = true;
		this.SuppliesPrintAllRadioButton.Text = "All Supplies Displayed";
		this.SuppliesPrintAllRadioButton.UseVisualStyleBackColor = true;
		this.SupplyListPrintButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SupplyListPrintButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SupplyListPrintButton.Location = new System.Drawing.Point(159, 29);
		this.SupplyListPrintButton.Name = "SupplyListPrintButton";
		this.SupplyListPrintButton.Size = new System.Drawing.Size(75, 23);
		this.SupplyListPrintButton.TabIndex = 0;
		this.SupplyListPrintButton.Text = "Print";
		this.SupplyListPrintButton.UseVisualStyleBackColor = true;
		this.SupplyCountLabel.AutoSize = true;
		this.SupplyCountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.SupplyCountLabel.Location = new System.Drawing.Point(14, 117);
		this.SupplyCountLabel.Name = "SupplyCountLabel";
		this.SupplyCountLabel.Size = new System.Drawing.Size(114, 13);
		this.SupplyCountLabel.TabIndex = 10;
		this.SupplyCountLabel.Text = "0 Handgun, 0 Rifle";
		this.SupplyCountLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ViewSupplyButton.Location = new System.Drawing.Point(463, 436);
		this.ViewSupplyButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewSupplyButton.Name = "ViewSupplyButton";
		this.ViewSupplyButton.Size = new System.Drawing.Size(56, 19);
		this.ViewSupplyButton.TabIndex = 3;
		this.ViewSupplyButton.Text = "View";
		this.ViewSupplyButton.UseVisualStyleBackColor = true;
		this.RemoveSupplyButton.Location = new System.Drawing.Point(536, 436);
		this.RemoveSupplyButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveSupplyButton.Name = "RemoveSupplyButton";
		this.RemoveSupplyButton.Size = new System.Drawing.Size(56, 19);
		this.RemoveSupplyButton.TabIndex = 4;
		this.RemoveSupplyButton.Text = "Remove";
		this.RemoveSupplyButton.UseVisualStyleBackColor = true;
		this.EditSupplyButton.Location = new System.Drawing.Point(389, 436);
		this.EditSupplyButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditSupplyButton.Name = "EditSupplyButton";
		this.EditSupplyButton.Size = new System.Drawing.Size(56, 19);
		this.EditSupplyButton.TabIndex = 2;
		this.EditSupplyButton.Text = "Edit";
		this.EditSupplyButton.UseVisualStyleBackColor = true;
		this.AddSupplyButton.Location = new System.Drawing.Point(316, 436);
		this.AddSupplyButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddSupplyButton.Name = "AddSupplyButton";
		this.AddSupplyButton.Size = new System.Drawing.Size(56, 19);
		this.AddSupplyButton.TabIndex = 1;
		this.AddSupplyButton.Text = "Add";
		this.AddSupplyButton.UseVisualStyleBackColor = true;
		this.FirearmsTab.AutoScroll = true;
		this.FirearmsTab.Controls.Add(this.FirearmAccessoriesGroupBox);
		this.FirearmsTab.Controls.Add(this.FirearmsGroupBox);
		this.FirearmsTab.Location = new System.Drawing.Point(4, 22);
		this.FirearmsTab.Margin = new System.Windows.Forms.Padding(2);
		this.FirearmsTab.Name = "FirearmsTab";
		this.FirearmsTab.Padding = new System.Windows.Forms.Padding(2);
		this.FirearmsTab.Size = new System.Drawing.Size(1465, 1025);
		this.FirearmsTab.TabIndex = 6;
		this.FirearmsTab.Text = "Firearms";
		this.FirearmsTab.ToolTipText = "Manage firearms that you own and/or use for testing loads.";
		this.FirearmsTab.UseVisualStyleBackColor = true;
		this.FirearmAccessoriesGroupBox.Controls.Add(this.FirearmAccessoriesCostDetailsGroupBox);
		this.FirearmAccessoriesGroupBox.Controls.Add(this.groupBox3);
		this.FirearmAccessoriesGroupBox.Controls.Add(this.FirearmAccessoriesActionsGroupBox);
		this.FirearmAccessoriesGroupBox.Controls.Add(this.RemoveFirearmAccessoryButton);
		this.FirearmAccessoriesGroupBox.Controls.Add(this.AddFirearmAccessoryButton);
		this.FirearmAccessoriesGroupBox.Controls.Add(this.EditFirearmAccessoryButton);
		this.FirearmAccessoriesGroupBox.Controls.Add(this.ViewFirearmAccessoryButton);
		this.FirearmAccessoriesGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesGroupBox.ForeColor = System.Drawing.Color.Blue;
		this.FirearmAccessoriesGroupBox.Location = new System.Drawing.Point(8, 320);
		this.FirearmAccessoriesGroupBox.Name = "FirearmAccessoriesGroupBox";
		this.FirearmAccessoriesGroupBox.Size = new System.Drawing.Size(1452, 244);
		this.FirearmAccessoriesGroupBox.TabIndex = 5;
		this.FirearmAccessoriesGroupBox.TabStop = false;
		this.FirearmAccessoriesGroupBox.Text = "Parts && Accessories";
		this.FirearmAccessoriesCostDetailsGroupBox.Controls.Add(this.FirearmAccessoriesGrandTotalLabel);
		this.FirearmAccessoriesCostDetailsGroupBox.Controls.Add(this.label43);
		this.FirearmAccessoriesCostDetailsGroupBox.Controls.Add(this.FirearmAccessoriesTotalShippingLabel);
		this.FirearmAccessoriesCostDetailsGroupBox.Controls.Add(this.FirearmAccessoriesTotalTaxLabel);
		this.FirearmAccessoriesCostDetailsGroupBox.Controls.Add(this.label49);
		this.FirearmAccessoriesCostDetailsGroupBox.Controls.Add(this.label50);
		this.FirearmAccessoriesCostDetailsGroupBox.Controls.Add(this.FirearmAccessoriesTotalCostLabel);
		this.FirearmAccessoriesCostDetailsGroupBox.Controls.Add(this.FirearmAccessoriesCountLabel);
		this.FirearmAccessoriesCostDetailsGroupBox.Controls.Add(this.label53);
		this.FirearmAccessoriesCostDetailsGroupBox.Controls.Add(this.label55);
		this.FirearmAccessoriesCostDetailsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesCostDetailsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FirearmAccessoriesCostDetailsGroupBox.Location = new System.Drawing.Point(775, 23);
		this.FirearmAccessoriesCostDetailsGroupBox.Name = "FirearmAccessoriesCostDetailsGroupBox";
		this.FirearmAccessoriesCostDetailsGroupBox.Size = new System.Drawing.Size(525, 74);
		this.FirearmAccessoriesCostDetailsGroupBox.TabIndex = 10;
		this.FirearmAccessoriesCostDetailsGroupBox.TabStop = false;
		this.FirearmAccessoriesCostDetailsGroupBox.Text = "Part && Accessory Costs";
		this.FirearmAccessoriesGrandTotalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesGrandTotalLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmAccessoriesGrandTotalLabel.Location = new System.Drawing.Point(417, 27);
		this.FirearmAccessoriesGrandTotalLabel.Name = "FirearmAccessoriesGrandTotalLabel";
		this.FirearmAccessoriesGrandTotalLabel.Size = new System.Drawing.Size(91, 25);
		this.FirearmAccessoriesGrandTotalLabel.TabIndex = 11;
		this.FirearmAccessoriesGrandTotalLabel.Text = "1000.00";
		this.FirearmAccessoriesGrandTotalLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label43.AutoSize = true;
		this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label43.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label43.Location = new System.Drawing.Point(333, 32);
		this.label43.Name = "label43";
		this.label43.Size = new System.Drawing.Size(78, 13);
		this.label43.TabIndex = 9;
		this.label43.Text = "Grand Total:";
		this.FirearmAccessoriesTotalShippingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesTotalShippingLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmAccessoriesTotalShippingLabel.Location = new System.Drawing.Point(259, 43);
		this.FirearmAccessoriesTotalShippingLabel.Name = "FirearmAccessoriesTotalShippingLabel";
		this.FirearmAccessoriesTotalShippingLabel.Size = new System.Drawing.Size(53, 13);
		this.FirearmAccessoriesTotalShippingLabel.TabIndex = 7;
		this.FirearmAccessoriesTotalShippingLabel.Text = "0.00";
		this.FirearmAccessoriesTotalShippingLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.FirearmAccessoriesTotalTaxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesTotalTaxLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmAccessoriesTotalTaxLabel.Location = new System.Drawing.Point(259, 23);
		this.FirearmAccessoriesTotalTaxLabel.Name = "FirearmAccessoriesTotalTaxLabel";
		this.FirearmAccessoriesTotalTaxLabel.Size = new System.Drawing.Size(53, 13);
		this.FirearmAccessoriesTotalTaxLabel.TabIndex = 6;
		this.FirearmAccessoriesTotalTaxLabel.Text = "0.00";
		this.FirearmAccessoriesTotalTaxLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label49.AutoSize = true;
		this.label49.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label49.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label49.Location = new System.Drawing.Point(175, 43);
		this.label49.Name = "label49";
		this.label49.Size = new System.Drawing.Size(78, 13);
		this.label49.TabIndex = 5;
		this.label49.Text = "Total Shipping:";
		this.label50.AutoSize = true;
		this.label50.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label50.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label50.Location = new System.Drawing.Point(187, 22);
		this.label50.Name = "label50";
		this.label50.Size = new System.Drawing.Size(66, 13);
		this.label50.TabIndex = 4;
		this.label50.Text = "Total Taxes:";
		this.FirearmAccessoriesTotalCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesTotalCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmAccessoriesTotalCostLabel.Location = new System.Drawing.Point(103, 43);
		this.FirearmAccessoriesTotalCostLabel.Name = "FirearmAccessoriesTotalCostLabel";
		this.FirearmAccessoriesTotalCostLabel.Size = new System.Drawing.Size(66, 13);
		this.FirearmAccessoriesTotalCostLabel.TabIndex = 3;
		this.FirearmAccessoriesTotalCostLabel.Text = "0.00";
		this.FirearmAccessoriesTotalCostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.FirearmAccessoriesCountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesCountLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmAccessoriesCountLabel.Location = new System.Drawing.Point(103, 23);
		this.FirearmAccessoriesCountLabel.Name = "FirearmAccessoriesCountLabel";
		this.FirearmAccessoriesCountLabel.Size = new System.Drawing.Size(66, 13);
		this.FirearmAccessoriesCountLabel.TabIndex = 2;
		this.FirearmAccessoriesCountLabel.Text = "0";
		this.FirearmAccessoriesCountLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label53.AutoSize = true;
		this.label53.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label53.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label53.Location = new System.Drawing.Point(34, 43);
		this.label53.Name = "label53";
		this.label53.Size = new System.Drawing.Size(63, 13);
		this.label53.TabIndex = 1;
		this.label53.Text = "Total Costs:";
		this.label55.AutoSize = true;
		this.label55.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label55.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label55.Location = new System.Drawing.Point(20, 23);
		this.label55.Name = "label55";
		this.label55.Size = new System.Drawing.Size(77, 13);
		this.label55.TabIndex = 0;
		this.label55.Text = "# Accessories:";
		this.groupBox3.Controls.Add(this.FirearmsSuppressorFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsMagazineFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsLightFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsMagnifierFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsOtherFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsPartsFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsBipodFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsFurnitureFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsTriggerFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsLaserFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsRedDotFilterCheckBox);
		this.groupBox3.Controls.Add(this.FirearmsScopeFilterCheckBox);
		this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox3.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox3.Location = new System.Drawing.Point(230, 23);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(538, 74);
		this.groupBox3.TabIndex = 9;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "Filters";
		this.FirearmsSuppressorFilterCheckBox.AutoSize = true;
		this.FirearmsSuppressorFilterCheckBox.Checked = true;
		this.FirearmsSuppressorFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsSuppressorFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsSuppressorFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsSuppressorFilterCheckBox.Location = new System.Drawing.Point(445, 22);
		this.FirearmsSuppressorFilterCheckBox.Name = "FirearmsSuppressorFilterCheckBox";
		this.FirearmsSuppressorFilterCheckBox.Size = new System.Drawing.Size(84, 17);
		this.FirearmsSuppressorFilterCheckBox.TabIndex = 16;
		this.FirearmsSuppressorFilterCheckBox.Text = "Suppressors";
		this.FirearmsSuppressorFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsMagazineFilterCheckBox.AutoSize = true;
		this.FirearmsMagazineFilterCheckBox.Checked = true;
		this.FirearmsMagazineFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsMagazineFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsMagazineFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsMagazineFilterCheckBox.Location = new System.Drawing.Point(338, 45);
		this.FirearmsMagazineFilterCheckBox.Name = "FirearmsMagazineFilterCheckBox";
		this.FirearmsMagazineFilterCheckBox.Size = new System.Drawing.Size(77, 17);
		this.FirearmsMagazineFilterCheckBox.TabIndex = 15;
		this.FirearmsMagazineFilterCheckBox.Text = "Magazines";
		this.FirearmsMagazineFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsLightFilterCheckBox.AutoSize = true;
		this.FirearmsLightFilterCheckBox.Checked = true;
		this.FirearmsLightFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsLightFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsLightFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsLightFilterCheckBox.Location = new System.Drawing.Point(185, 45);
		this.FirearmsLightFilterCheckBox.Name = "FirearmsLightFilterCheckBox";
		this.FirearmsLightFilterCheckBox.Size = new System.Drawing.Size(54, 17);
		this.FirearmsLightFilterCheckBox.TabIndex = 14;
		this.FirearmsLightFilterCheckBox.Text = "Lights";
		this.FirearmsLightFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsMagnifierFilterCheckBox.AutoSize = true;
		this.FirearmsMagnifierFilterCheckBox.Checked = true;
		this.FirearmsMagnifierFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsMagnifierFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsMagnifierFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsMagnifierFilterCheckBox.Location = new System.Drawing.Point(100, 45);
		this.FirearmsMagnifierFilterCheckBox.Name = "FirearmsMagnifierFilterCheckBox";
		this.FirearmsMagnifierFilterCheckBox.Size = new System.Drawing.Size(74, 17);
		this.FirearmsMagnifierFilterCheckBox.TabIndex = 13;
		this.FirearmsMagnifierFilterCheckBox.Text = "Magnifiers";
		this.FirearmsMagnifierFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsOtherFilterCheckBox.AutoSize = true;
		this.FirearmsOtherFilterCheckBox.Checked = true;
		this.FirearmsOtherFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsOtherFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsOtherFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsOtherFilterCheckBox.Location = new System.Drawing.Point(445, 45);
		this.FirearmsOtherFilterCheckBox.Name = "FirearmsOtherFilterCheckBox";
		this.FirearmsOtherFilterCheckBox.Size = new System.Drawing.Size(52, 17);
		this.FirearmsOtherFilterCheckBox.TabIndex = 12;
		this.FirearmsOtherFilterCheckBox.Text = "Other";
		this.FirearmsOtherFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsPartsFilterCheckBox.AutoSize = true;
		this.FirearmsPartsFilterCheckBox.Checked = true;
		this.FirearmsPartsFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsPartsFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsPartsFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsPartsFilterCheckBox.Location = new System.Drawing.Point(338, 22);
		this.FirearmsPartsFilterCheckBox.Name = "FirearmsPartsFilterCheckBox";
		this.FirearmsPartsFilterCheckBox.Size = new System.Drawing.Size(87, 17);
		this.FirearmsPartsFilterCheckBox.TabIndex = 11;
		this.FirearmsPartsFilterCheckBox.Text = "Firearm Parts";
		this.FirearmsPartsFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsBipodFilterCheckBox.AutoSize = true;
		this.FirearmsBipodFilterCheckBox.Checked = true;
		this.FirearmsBipodFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsBipodFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsBipodFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsBipodFilterCheckBox.Location = new System.Drawing.Point(259, 45);
		this.FirearmsBipodFilterCheckBox.Name = "FirearmsBipodFilterCheckBox";
		this.FirearmsBipodFilterCheckBox.Size = new System.Drawing.Size(58, 17);
		this.FirearmsBipodFilterCheckBox.TabIndex = 10;
		this.FirearmsBipodFilterCheckBox.Text = "Bipods";
		this.FirearmsBipodFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsFurnitureFilterCheckBox.AutoSize = true;
		this.FirearmsFurnitureFilterCheckBox.Checked = true;
		this.FirearmsFurnitureFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsFurnitureFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsFurnitureFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsFurnitureFilterCheckBox.Location = new System.Drawing.Point(259, 22);
		this.FirearmsFurnitureFilterCheckBox.Name = "FirearmsFurnitureFilterCheckBox";
		this.FirearmsFurnitureFilterCheckBox.Size = new System.Drawing.Size(67, 17);
		this.FirearmsFurnitureFilterCheckBox.TabIndex = 9;
		this.FirearmsFurnitureFilterCheckBox.Text = "Furniture";
		this.FirearmsFurnitureFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsTriggerFilterCheckBox.AutoSize = true;
		this.FirearmsTriggerFilterCheckBox.Checked = true;
		this.FirearmsTriggerFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsTriggerFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsTriggerFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsTriggerFilterCheckBox.Location = new System.Drawing.Point(185, 22);
		this.FirearmsTriggerFilterCheckBox.Name = "FirearmsTriggerFilterCheckBox";
		this.FirearmsTriggerFilterCheckBox.Size = new System.Drawing.Size(64, 17);
		this.FirearmsTriggerFilterCheckBox.TabIndex = 8;
		this.FirearmsTriggerFilterCheckBox.Text = "Triggers";
		this.FirearmsTriggerFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsLaserFilterCheckBox.AutoSize = true;
		this.FirearmsLaserFilterCheckBox.Checked = true;
		this.FirearmsLaserFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsLaserFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsLaserFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsLaserFilterCheckBox.Location = new System.Drawing.Point(100, 22);
		this.FirearmsLaserFilterCheckBox.Name = "FirearmsLaserFilterCheckBox";
		this.FirearmsLaserFilterCheckBox.Size = new System.Drawing.Size(57, 17);
		this.FirearmsLaserFilterCheckBox.TabIndex = 7;
		this.FirearmsLaserFilterCheckBox.Text = "Lasers";
		this.FirearmsLaserFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsRedDotFilterCheckBox.AutoSize = true;
		this.FirearmsRedDotFilterCheckBox.Checked = true;
		this.FirearmsRedDotFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsRedDotFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsRedDotFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsRedDotFilterCheckBox.Location = new System.Drawing.Point(23, 45);
		this.FirearmsRedDotFilterCheckBox.Name = "FirearmsRedDotFilterCheckBox";
		this.FirearmsRedDotFilterCheckBox.Size = new System.Drawing.Size(71, 17);
		this.FirearmsRedDotFilterCheckBox.TabIndex = 6;
		this.FirearmsRedDotFilterCheckBox.Text = "Red Dots";
		this.FirearmsRedDotFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsScopeFilterCheckBox.AutoSize = true;
		this.FirearmsScopeFilterCheckBox.Checked = true;
		this.FirearmsScopeFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsScopeFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsScopeFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsScopeFilterCheckBox.Location = new System.Drawing.Point(23, 22);
		this.FirearmsScopeFilterCheckBox.Name = "FirearmsScopeFilterCheckBox";
		this.FirearmsScopeFilterCheckBox.Size = new System.Drawing.Size(62, 17);
		this.FirearmsScopeFilterCheckBox.TabIndex = 5;
		this.FirearmsScopeFilterCheckBox.Text = "Scopes";
		this.FirearmsScopeFilterCheckBox.UseVisualStyleBackColor = true;
		this.FirearmAccessoriesActionsGroupBox.Controls.Add(this.FirearmAccessoriesPrintButton);
		this.FirearmAccessoriesActionsGroupBox.Controls.Add(this.FirearmAccessoriesShowGroupsCheckBox);
		this.FirearmAccessoriesActionsGroupBox.Controls.Add(this.FirearmAccessoriesShowAllCheckBox);
		this.FirearmAccessoriesActionsGroupBox.Controls.Add(this.FirearmAccessoryAttachButton);
		this.FirearmAccessoriesActionsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesActionsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FirearmAccessoriesActionsGroupBox.Location = new System.Drawing.Point(6, 23);
		this.FirearmAccessoriesActionsGroupBox.Name = "FirearmAccessoriesActionsGroupBox";
		this.FirearmAccessoriesActionsGroupBox.Size = new System.Drawing.Size(218, 74);
		this.FirearmAccessoriesActionsGroupBox.TabIndex = 8;
		this.FirearmAccessoriesActionsGroupBox.TabStop = false;
		this.FirearmAccessoriesActionsGroupBox.Text = "Additional Actions";
		this.FirearmAccessoriesPrintButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesPrintButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmAccessoriesPrintButton.Location = new System.Drawing.Point(137, 44);
		this.FirearmAccessoriesPrintButton.Name = "FirearmAccessoriesPrintButton";
		this.FirearmAccessoriesPrintButton.Size = new System.Drawing.Size(75, 23);
		this.FirearmAccessoriesPrintButton.TabIndex = 7;
		this.FirearmAccessoriesPrintButton.Text = "Print";
		this.FirearmAccessoriesPrintButton.UseVisualStyleBackColor = true;
		this.FirearmAccessoriesShowGroupsCheckBox.AutoSize = true;
		this.FirearmAccessoriesShowGroupsCheckBox.Checked = true;
		this.FirearmAccessoriesShowGroupsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmAccessoriesShowGroupsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesShowGroupsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmAccessoriesShowGroupsCheckBox.Location = new System.Drawing.Point(23, 45);
		this.FirearmAccessoriesShowGroupsCheckBox.Name = "FirearmAccessoriesShowGroupsCheckBox";
		this.FirearmAccessoriesShowGroupsCheckBox.Size = new System.Drawing.Size(90, 17);
		this.FirearmAccessoriesShowGroupsCheckBox.TabIndex = 6;
		this.FirearmAccessoriesShowGroupsCheckBox.Text = "Show Groups";
		this.FirearmAccessoriesShowGroupsCheckBox.UseVisualStyleBackColor = true;
		this.FirearmAccessoriesShowAllCheckBox.AutoSize = true;
		this.FirearmAccessoriesShowAllCheckBox.Checked = true;
		this.FirearmAccessoriesShowAllCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmAccessoriesShowAllCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoriesShowAllCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmAccessoriesShowAllCheckBox.Location = new System.Drawing.Point(23, 22);
		this.FirearmAccessoriesShowAllCheckBox.Name = "FirearmAccessoriesShowAllCheckBox";
		this.FirearmAccessoriesShowAllCheckBox.Size = new System.Drawing.Size(67, 17);
		this.FirearmAccessoriesShowAllCheckBox.TabIndex = 5;
		this.FirearmAccessoriesShowAllCheckBox.Text = "Show All";
		this.FirearmAccessoriesShowAllCheckBox.UseVisualStyleBackColor = true;
		this.FirearmAccessoryAttachButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoryAttachButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmAccessoryAttachButton.Location = new System.Drawing.Point(137, 15);
		this.FirearmAccessoryAttachButton.Name = "FirearmAccessoryAttachButton";
		this.FirearmAccessoryAttachButton.Size = new System.Drawing.Size(75, 23);
		this.FirearmAccessoryAttachButton.TabIndex = 0;
		this.FirearmAccessoryAttachButton.Text = "Attach";
		this.FirearmAccessoryAttachButton.UseVisualStyleBackColor = true;
		this.RemoveFirearmAccessoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RemoveFirearmAccessoryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RemoveFirearmAccessoryButton.Location = new System.Drawing.Point(572, 202);
		this.RemoveFirearmAccessoryButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveFirearmAccessoryButton.Name = "RemoveFirearmAccessoryButton";
		this.RemoveFirearmAccessoryButton.Size = new System.Drawing.Size(56, 19);
		this.RemoveFirearmAccessoryButton.TabIndex = 7;
		this.RemoveFirearmAccessoryButton.Text = "Remove";
		this.RemoveFirearmAccessoryButton.UseVisualStyleBackColor = true;
		this.AddFirearmAccessoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AddFirearmAccessoryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AddFirearmAccessoryButton.Location = new System.Drawing.Point(334, 202);
		this.AddFirearmAccessoryButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddFirearmAccessoryButton.Name = "AddFirearmAccessoryButton";
		this.AddFirearmAccessoryButton.Size = new System.Drawing.Size(57, 19);
		this.AddFirearmAccessoryButton.TabIndex = 4;
		this.AddFirearmAccessoryButton.Text = "Add";
		this.AddFirearmAccessoryButton.UseVisualStyleBackColor = true;
		this.EditFirearmAccessoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditFirearmAccessoryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditFirearmAccessoryButton.Location = new System.Drawing.Point(408, 202);
		this.EditFirearmAccessoryButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditFirearmAccessoryButton.Name = "EditFirearmAccessoryButton";
		this.EditFirearmAccessoryButton.Size = new System.Drawing.Size(56, 19);
		this.EditFirearmAccessoryButton.TabIndex = 5;
		this.EditFirearmAccessoryButton.Text = "Edit";
		this.EditFirearmAccessoryButton.UseVisualStyleBackColor = true;
		this.ViewFirearmAccessoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ViewFirearmAccessoryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ViewFirearmAccessoryButton.Location = new System.Drawing.Point(486, 202);
		this.ViewFirearmAccessoryButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewFirearmAccessoryButton.Name = "ViewFirearmAccessoryButton";
		this.ViewFirearmAccessoryButton.Size = new System.Drawing.Size(56, 19);
		this.ViewFirearmAccessoryButton.TabIndex = 6;
		this.ViewFirearmAccessoryButton.Text = "View";
		this.ViewFirearmAccessoryButton.UseVisualStyleBackColor = true;
		this.FirearmsGroupBox.Controls.Add(this.FirearmCollectionGroupBox);
		this.FirearmsGroupBox.Controls.Add(this.FirearmCostDetailsGroupBox);
		this.FirearmsGroupBox.Controls.Add(this.RemoveFirearmButton);
		this.FirearmsGroupBox.Controls.Add(this.AddFirearmButton);
		this.FirearmsGroupBox.Controls.Add(this.FirearmPrintOptionsGroupBox);
		this.FirearmsGroupBox.Controls.Add(this.EditFirearmButton);
		this.FirearmsGroupBox.Controls.Add(this.ViewFirearmButton);
		this.FirearmsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsGroupBox.ForeColor = System.Drawing.Color.Blue;
		this.FirearmsGroupBox.Location = new System.Drawing.Point(8, 5);
		this.FirearmsGroupBox.Name = "FirearmsGroupBox";
		this.FirearmsGroupBox.Size = new System.Drawing.Size(1690, 309);
		this.FirearmsGroupBox.TabIndex = 0;
		this.FirearmsGroupBox.TabStop = false;
		this.FirearmsGroupBox.Text = "Firearm Collection";
		this.FirearmCollectionGroupBox.Controls.Add(this.FirearmCollectionOtherFeesLabel);
		this.FirearmCollectionGroupBox.Controls.Add(this.FirearmCollectionTransferFeesLabel);
		this.FirearmCollectionGroupBox.Controls.Add(this.label48);
		this.FirearmCollectionGroupBox.Controls.Add(this.label51);
		this.FirearmCollectionGroupBox.Controls.Add(this.FirearmCollectionGrandTotalLabel);
		this.FirearmCollectionGroupBox.Controls.Add(this.FirearmCollectionTotalCostLabel);
		this.FirearmCollectionGroupBox.Controls.Add(this.label58);
		this.FirearmCollectionGroupBox.Controls.Add(this.label59);
		this.FirearmCollectionGroupBox.Controls.Add(this.FirearmCollectionTotalShippingLabel);
		this.FirearmCollectionGroupBox.Controls.Add(this.FirearmCollectionTotalTaxLabel);
		this.FirearmCollectionGroupBox.Controls.Add(this.label62);
		this.FirearmCollectionGroupBox.Controls.Add(this.label63);
		this.FirearmCollectionGroupBox.Controls.Add(this.FirearmCollectionAccessoryCostLabel);
		this.FirearmCollectionGroupBox.Controls.Add(this.FirearmCollectionCostLabel);
		this.FirearmCollectionGroupBox.Controls.Add(this.label66);
		this.FirearmCollectionGroupBox.Controls.Add(this.label67);
		this.FirearmCollectionGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCollectionGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FirearmCollectionGroupBox.Location = new System.Drawing.Point(362, 100);
		this.FirearmCollectionGroupBox.Name = "FirearmCollectionGroupBox";
		this.FirearmCollectionGroupBox.Size = new System.Drawing.Size(688, 71);
		this.FirearmCollectionGroupBox.TabIndex = 16;
		this.FirearmCollectionGroupBox.TabStop = false;
		this.FirearmCollectionGroupBox.Text = "Collection Costs";
		this.FirearmCollectionOtherFeesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCollectionOtherFeesLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCollectionOtherFeesLabel.Location = new System.Drawing.Point(256, 43);
		this.FirearmCollectionOtherFeesLabel.Name = "FirearmCollectionOtherFeesLabel";
		this.FirearmCollectionOtherFeesLabel.Size = new System.Drawing.Size(53, 13);
		this.FirearmCollectionOtherFeesLabel.TabIndex = 15;
		this.FirearmCollectionOtherFeesLabel.Text = "0.00";
		this.FirearmCollectionOtherFeesLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.FirearmCollectionTransferFeesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCollectionTransferFeesLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCollectionTransferFeesLabel.Location = new System.Drawing.Point(256, 23);
		this.FirearmCollectionTransferFeesLabel.Name = "FirearmCollectionTransferFeesLabel";
		this.FirearmCollectionTransferFeesLabel.Size = new System.Drawing.Size(53, 13);
		this.FirearmCollectionTransferFeesLabel.TabIndex = 14;
		this.FirearmCollectionTransferFeesLabel.Text = "0.00";
		this.FirearmCollectionTransferFeesLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label48.AutoSize = true;
		this.label48.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label48.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label48.Location = new System.Drawing.Point(188, 43);
		this.label48.Name = "label48";
		this.label48.Size = new System.Drawing.Size(62, 13);
		this.label48.TabIndex = 13;
		this.label48.Text = "Other Fees:";
		this.label51.AutoSize = true;
		this.label51.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label51.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label51.Location = new System.Drawing.Point(175, 23);
		this.label51.Name = "label51";
		this.label51.Size = new System.Drawing.Size(75, 13);
		this.label51.TabIndex = 12;
		this.label51.Text = "Transfer Fees:";
		this.FirearmCollectionGrandTotalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCollectionGrandTotalLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCollectionGrandTotalLabel.Location = new System.Drawing.Point(554, 43);
		this.FirearmCollectionGrandTotalLabel.Name = "FirearmCollectionGrandTotalLabel";
		this.FirearmCollectionGrandTotalLabel.Size = new System.Drawing.Size(125, 25);
		this.FirearmCollectionGrandTotalLabel.TabIndex = 11;
		this.FirearmCollectionGrandTotalLabel.Text = "1000.00";
		this.FirearmCollectionGrandTotalLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.FirearmCollectionTotalCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCollectionTotalCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCollectionTotalCostLabel.Location = new System.Drawing.Point(552, 23);
		this.FirearmCollectionTotalCostLabel.Name = "FirearmCollectionTotalCostLabel";
		this.FirearmCollectionTotalCostLabel.Size = new System.Drawing.Size(78, 13);
		this.FirearmCollectionTotalCostLabel.TabIndex = 10;
		this.FirearmCollectionTotalCostLabel.Text = "0.00";
		this.FirearmCollectionTotalCostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label58.AutoSize = true;
		this.label58.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label58.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label58.Location = new System.Drawing.Point(470, 48);
		this.label58.Name = "label58";
		this.label58.Size = new System.Drawing.Size(78, 13);
		this.label58.TabIndex = 9;
		this.label58.Text = "Grand Total:";
		this.label59.AutoSize = true;
		this.label59.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label59.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label59.Location = new System.Drawing.Point(483, 23);
		this.label59.Name = "label59";
		this.label59.Size = new System.Drawing.Size(63, 13);
		this.label59.TabIndex = 8;
		this.label59.Text = "Total Costs:";
		this.FirearmCollectionTotalShippingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCollectionTotalShippingLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCollectionTotalShippingLabel.Location = new System.Drawing.Point(399, 43);
		this.FirearmCollectionTotalShippingLabel.Name = "FirearmCollectionTotalShippingLabel";
		this.FirearmCollectionTotalShippingLabel.Size = new System.Drawing.Size(65, 13);
		this.FirearmCollectionTotalShippingLabel.TabIndex = 7;
		this.FirearmCollectionTotalShippingLabel.Text = "0.00";
		this.FirearmCollectionTotalShippingLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.FirearmCollectionTotalTaxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCollectionTotalTaxLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCollectionTotalTaxLabel.Location = new System.Drawing.Point(399, 23);
		this.FirearmCollectionTotalTaxLabel.Name = "FirearmCollectionTotalTaxLabel";
		this.FirearmCollectionTotalTaxLabel.Size = new System.Drawing.Size(65, 13);
		this.FirearmCollectionTotalTaxLabel.TabIndex = 6;
		this.FirearmCollectionTotalTaxLabel.Text = "0.00";
		this.FirearmCollectionTotalTaxLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label62.AutoSize = true;
		this.label62.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label62.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label62.Location = new System.Drawing.Point(315, 43);
		this.label62.Name = "label62";
		this.label62.Size = new System.Drawing.Size(78, 13);
		this.label62.TabIndex = 5;
		this.label62.Text = "Total Shipping:";
		this.label63.AutoSize = true;
		this.label63.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label63.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label63.Location = new System.Drawing.Point(327, 23);
		this.label63.Name = "label63";
		this.label63.Size = new System.Drawing.Size(66, 13);
		this.label63.TabIndex = 4;
		this.label63.Text = "Total Taxes:";
		this.FirearmCollectionAccessoryCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCollectionAccessoryCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCollectionAccessoryCostLabel.Location = new System.Drawing.Point(103, 43);
		this.FirearmCollectionAccessoryCostLabel.Name = "FirearmCollectionAccessoryCostLabel";
		this.FirearmCollectionAccessoryCostLabel.Size = new System.Drawing.Size(65, 13);
		this.FirearmCollectionAccessoryCostLabel.TabIndex = 3;
		this.FirearmCollectionAccessoryCostLabel.Text = "0.00";
		this.FirearmCollectionAccessoryCostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.FirearmCollectionCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCollectionCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCollectionCostLabel.Location = new System.Drawing.Point(103, 23);
		this.FirearmCollectionCostLabel.Name = "FirearmCollectionCostLabel";
		this.FirearmCollectionCostLabel.Size = new System.Drawing.Size(65, 13);
		this.FirearmCollectionCostLabel.TabIndex = 2;
		this.FirearmCollectionCostLabel.Text = "0.00";
		this.FirearmCollectionCostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label66.AutoSize = true;
		this.label66.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label66.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label66.Location = new System.Drawing.Point(9, 43);
		this.label66.Name = "label66";
		this.label66.Size = new System.Drawing.Size(88, 13);
		this.label66.TabIndex = 1;
		this.label66.Text = "Accessory Costs:";
		this.label67.AutoSize = true;
		this.label67.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label67.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label67.Location = new System.Drawing.Point(24, 23);
		this.label67.Name = "label67";
		this.label67.Size = new System.Drawing.Size(73, 13);
		this.label67.TabIndex = 0;
		this.label67.Text = "Firearm Costs:";
		this.FirearmCostDetailsGroupBox.Controls.Add(this.FirearmOtherFeesLabel);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.FirearmTransferFeesLabel);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.label44);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.label47);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.FirearmGrandTotalLabel);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.FirearmTotalCostsLabel);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.label45);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.label46);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.FirearmTotalShippingLabel);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.FirearmTotalTaxesLabel);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.label41);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.label42);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.FirearmAccessoryCostLabel);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.FirearmCostLabel);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.label27);
		this.FirearmCostDetailsGroupBox.Controls.Add(this.label20);
		this.FirearmCostDetailsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCostDetailsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FirearmCostDetailsGroupBox.Location = new System.Drawing.Point(362, 23);
		this.FirearmCostDetailsGroupBox.Name = "FirearmCostDetailsGroupBox";
		this.FirearmCostDetailsGroupBox.Size = new System.Drawing.Size(679, 71);
		this.FirearmCostDetailsGroupBox.TabIndex = 7;
		this.FirearmCostDetailsGroupBox.TabStop = false;
		this.FirearmCostDetailsGroupBox.Text = "Selected Firearm Costs";
		this.FirearmOtherFeesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmOtherFeesLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmOtherFeesLabel.Location = new System.Drawing.Point(255, 43);
		this.FirearmOtherFeesLabel.Name = "FirearmOtherFeesLabel";
		this.FirearmOtherFeesLabel.Size = new System.Drawing.Size(53, 13);
		this.FirearmOtherFeesLabel.TabIndex = 15;
		this.FirearmOtherFeesLabel.Text = "0.00";
		this.FirearmOtherFeesLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.FirearmTransferFeesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTransferFeesLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmTransferFeesLabel.Location = new System.Drawing.Point(255, 23);
		this.FirearmTransferFeesLabel.Name = "FirearmTransferFeesLabel";
		this.FirearmTransferFeesLabel.Size = new System.Drawing.Size(53, 13);
		this.FirearmTransferFeesLabel.TabIndex = 14;
		this.FirearmTransferFeesLabel.Text = "0.00";
		this.FirearmTransferFeesLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label44.AutoSize = true;
		this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label44.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label44.Location = new System.Drawing.Point(187, 41);
		this.label44.Name = "label44";
		this.label44.Size = new System.Drawing.Size(62, 13);
		this.label44.TabIndex = 13;
		this.label44.Text = "Other Fees:";
		this.label47.AutoSize = true;
		this.label47.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label47.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label47.Location = new System.Drawing.Point(174, 23);
		this.label47.Name = "label47";
		this.label47.Size = new System.Drawing.Size(75, 13);
		this.label47.TabIndex = 12;
		this.label47.Text = "Transfer Fees:";
		this.FirearmGrandTotalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmGrandTotalLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmGrandTotalLabel.Location = new System.Drawing.Point(541, 43);
		this.FirearmGrandTotalLabel.Name = "FirearmGrandTotalLabel";
		this.FirearmGrandTotalLabel.Size = new System.Drawing.Size(125, 25);
		this.FirearmGrandTotalLabel.TabIndex = 11;
		this.FirearmGrandTotalLabel.Text = "1000.00";
		this.FirearmGrandTotalLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.FirearmTotalCostsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTotalCostsLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmTotalCostsLabel.Location = new System.Drawing.Point(541, 23);
		this.FirearmTotalCostsLabel.Name = "FirearmTotalCostsLabel";
		this.FirearmTotalCostsLabel.Size = new System.Drawing.Size(78, 13);
		this.FirearmTotalCostsLabel.TabIndex = 10;
		this.FirearmTotalCostsLabel.Text = "0.00";
		this.FirearmTotalCostsLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label45.AutoSize = true;
		this.label45.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label45.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label45.Location = new System.Drawing.Point(457, 48);
		this.label45.Name = "label45";
		this.label45.Size = new System.Drawing.Size(78, 13);
		this.label45.TabIndex = 9;
		this.label45.Text = "Grand Total:";
		this.label46.AutoSize = true;
		this.label46.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label46.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label46.Location = new System.Drawing.Point(472, 23);
		this.label46.Name = "label46";
		this.label46.Size = new System.Drawing.Size(63, 13);
		this.label46.TabIndex = 8;
		this.label46.Text = "Total Costs:";
		this.FirearmTotalShippingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTotalShippingLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmTotalShippingLabel.Location = new System.Drawing.Point(398, 43);
		this.FirearmTotalShippingLabel.Name = "FirearmTotalShippingLabel";
		this.FirearmTotalShippingLabel.Size = new System.Drawing.Size(53, 13);
		this.FirearmTotalShippingLabel.TabIndex = 7;
		this.FirearmTotalShippingLabel.Text = "0.00";
		this.FirearmTotalShippingLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.FirearmTotalTaxesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTotalTaxesLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmTotalTaxesLabel.Location = new System.Drawing.Point(398, 23);
		this.FirearmTotalTaxesLabel.Name = "FirearmTotalTaxesLabel";
		this.FirearmTotalTaxesLabel.Size = new System.Drawing.Size(53, 13);
		this.FirearmTotalTaxesLabel.TabIndex = 6;
		this.FirearmTotalTaxesLabel.Text = "0.00";
		this.FirearmTotalTaxesLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label41.AutoSize = true;
		this.label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label41.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label41.Location = new System.Drawing.Point(314, 43);
		this.label41.Name = "label41";
		this.label41.Size = new System.Drawing.Size(78, 13);
		this.label41.TabIndex = 5;
		this.label41.Text = "Total Shipping:";
		this.label42.AutoSize = true;
		this.label42.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label42.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label42.Location = new System.Drawing.Point(326, 23);
		this.label42.Name = "label42";
		this.label42.Size = new System.Drawing.Size(66, 13);
		this.label42.TabIndex = 4;
		this.label42.Text = "Total Taxes:";
		this.FirearmAccessoryCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmAccessoryCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmAccessoryCostLabel.Location = new System.Drawing.Point(103, 41);
		this.FirearmAccessoryCostLabel.Name = "FirearmAccessoryCostLabel";
		this.FirearmAccessoryCostLabel.Size = new System.Drawing.Size(65, 13);
		this.FirearmAccessoryCostLabel.TabIndex = 3;
		this.FirearmAccessoryCostLabel.Text = "0.00";
		this.FirearmAccessoryCostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.FirearmCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCostLabel.Location = new System.Drawing.Point(103, 23);
		this.FirearmCostLabel.Name = "FirearmCostLabel";
		this.FirearmCostLabel.Size = new System.Drawing.Size(65, 13);
		this.FirearmCostLabel.TabIndex = 2;
		this.FirearmCostLabel.Text = "0.00";
		this.FirearmCostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label27.AutoSize = true;
		this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label27.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label27.Location = new System.Drawing.Point(6, 43);
		this.label27.Name = "label27";
		this.label27.Size = new System.Drawing.Size(91, 13);
		this.label27.TabIndex = 1;
		this.label27.Text = "Accessories Cost:";
		this.label20.AutoSize = true;
		this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label20.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label20.Location = new System.Drawing.Point(29, 23);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(68, 13);
		this.label20.TabIndex = 0;
		this.label20.Text = "Firearm Cost:";
		this.RemoveFirearmButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RemoveFirearmButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RemoveFirearmButton.Location = new System.Drawing.Point(572, 274);
		this.RemoveFirearmButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveFirearmButton.Name = "RemoveFirearmButton";
		this.RemoveFirearmButton.Size = new System.Drawing.Size(56, 19);
		this.RemoveFirearmButton.TabIndex = 3;
		this.RemoveFirearmButton.Text = "Remove";
		this.RemoveFirearmButton.UseVisualStyleBackColor = true;
		this.AddFirearmButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AddFirearmButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AddFirearmButton.Location = new System.Drawing.Point(334, 274);
		this.AddFirearmButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddFirearmButton.Name = "AddFirearmButton";
		this.AddFirearmButton.Size = new System.Drawing.Size(57, 19);
		this.AddFirearmButton.TabIndex = 0;
		this.AddFirearmButton.Text = "Add";
		this.AddFirearmButton.UseVisualStyleBackColor = true;
		this.FirearmPrintOptionsGroupBox.Controls.Add(this.FirearmPrintSpecsCheckBox);
		this.FirearmPrintOptionsGroupBox.Controls.Add(this.FirearmPrintDetailCheckBox);
		this.FirearmPrintOptionsGroupBox.Controls.Add(this.FirearmPrintAllRadioButton);
		this.FirearmPrintOptionsGroupBox.Controls.Add(this.FirearmPrintCheckedRadioButton);
		this.FirearmPrintOptionsGroupBox.Controls.Add(this.FirearmPrintButton);
		this.FirearmPrintOptionsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmPrintOptionsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FirearmPrintOptionsGroupBox.Location = new System.Drawing.Point(6, 23);
		this.FirearmPrintOptionsGroupBox.Name = "FirearmPrintOptionsGroupBox";
		this.FirearmPrintOptionsGroupBox.Size = new System.Drawing.Size(350, 71);
		this.FirearmPrintOptionsGroupBox.TabIndex = 4;
		this.FirearmPrintOptionsGroupBox.TabStop = false;
		this.FirearmPrintOptionsGroupBox.Text = "Print Options";
		this.FirearmPrintSpecsCheckBox.AutoCheck = false;
		this.FirearmPrintSpecsCheckBox.AutoSize = true;
		this.FirearmPrintSpecsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmPrintSpecsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmPrintSpecsCheckBox.Location = new System.Drawing.Point(119, 42);
		this.FirearmPrintSpecsCheckBox.Name = "FirearmPrintSpecsCheckBox";
		this.FirearmPrintSpecsCheckBox.Size = new System.Drawing.Size(80, 17);
		this.FirearmPrintSpecsCheckBox.TabIndex = 6;
		this.FirearmPrintSpecsCheckBox.Text = "Print Specs";
		this.FirearmPrintSpecsCheckBox.UseVisualStyleBackColor = true;
		this.FirearmPrintDetailCheckBox.AutoCheck = false;
		this.FirearmPrintDetailCheckBox.AutoSize = true;
		this.FirearmPrintDetailCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmPrintDetailCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmPrintDetailCheckBox.Location = new System.Drawing.Point(119, 22);
		this.FirearmPrintDetailCheckBox.Name = "FirearmPrintDetailCheckBox";
		this.FirearmPrintDetailCheckBox.Size = new System.Drawing.Size(137, 17);
		this.FirearmPrintDetailCheckBox.TabIndex = 5;
		this.FirearmPrintDetailCheckBox.Text = "Print Detail (1 per page)";
		this.FirearmPrintDetailCheckBox.UseVisualStyleBackColor = true;
		this.FirearmPrintAllRadioButton.AutoCheck = false;
		this.FirearmPrintAllRadioButton.AutoSize = true;
		this.FirearmPrintAllRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmPrintAllRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmPrintAllRadioButton.Location = new System.Drawing.Point(23, 21);
		this.FirearmPrintAllRadioButton.Name = "FirearmPrintAllRadioButton";
		this.FirearmPrintAllRadioButton.Size = new System.Drawing.Size(60, 17);
		this.FirearmPrintAllRadioButton.TabIndex = 2;
		this.FirearmPrintAllRadioButton.TabStop = true;
		this.FirearmPrintAllRadioButton.Text = "Print All";
		this.FirearmPrintAllRadioButton.UseVisualStyleBackColor = true;
		this.FirearmPrintCheckedRadioButton.AutoCheck = false;
		this.FirearmPrintCheckedRadioButton.AutoSize = true;
		this.FirearmPrintCheckedRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmPrintCheckedRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmPrintCheckedRadioButton.Location = new System.Drawing.Point(23, 41);
		this.FirearmPrintCheckedRadioButton.Name = "FirearmPrintCheckedRadioButton";
		this.FirearmPrintCheckedRadioButton.Size = new System.Drawing.Size(92, 17);
		this.FirearmPrintCheckedRadioButton.TabIndex = 1;
		this.FirearmPrintCheckedRadioButton.TabStop = true;
		this.FirearmPrintCheckedRadioButton.Text = "Print Checked";
		this.FirearmPrintCheckedRadioButton.UseVisualStyleBackColor = true;
		this.FirearmPrintButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmPrintButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmPrintButton.Location = new System.Drawing.Point(262, 28);
		this.FirearmPrintButton.Name = "FirearmPrintButton";
		this.FirearmPrintButton.Size = new System.Drawing.Size(75, 23);
		this.FirearmPrintButton.TabIndex = 0;
		this.FirearmPrintButton.Text = "Print";
		this.FirearmPrintButton.UseVisualStyleBackColor = true;
		this.EditFirearmButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditFirearmButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditFirearmButton.Location = new System.Drawing.Point(408, 274);
		this.EditFirearmButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditFirearmButton.Name = "EditFirearmButton";
		this.EditFirearmButton.Size = new System.Drawing.Size(56, 19);
		this.EditFirearmButton.TabIndex = 1;
		this.EditFirearmButton.Text = "Edit";
		this.EditFirearmButton.UseVisualStyleBackColor = true;
		this.ViewFirearmButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ViewFirearmButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ViewFirearmButton.Location = new System.Drawing.Point(486, 274);
		this.ViewFirearmButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewFirearmButton.Name = "ViewFirearmButton";
		this.ViewFirearmButton.Size = new System.Drawing.Size(56, 19);
		this.ViewFirearmButton.TabIndex = 2;
		this.ViewFirearmButton.Text = "View";
		this.ViewFirearmButton.UseVisualStyleBackColor = true;
		this.CalibersTab.Controls.Add(this.HideUncheckedCalibersCheckBox);
		this.CalibersTab.Controls.Add(this.CaliberCountLabel);
		this.CalibersTab.Controls.Add(this.ViewCaliberButton);
		this.CalibersTab.Controls.Add(this.RemoveCaliberButton);
		this.CalibersTab.Controls.Add(this.EditCaliberButton);
		this.CalibersTab.Controls.Add(this.AddCaliberButton);
		this.CalibersTab.Location = new System.Drawing.Point(4, 22);
		this.CalibersTab.Margin = new System.Windows.Forms.Padding(2);
		this.CalibersTab.Name = "CalibersTab";
		this.CalibersTab.Size = new System.Drawing.Size(1465, 1025);
		this.CalibersTab.TabIndex = 4;
		this.CalibersTab.Text = "Calibers";
		this.CalibersTab.ToolTipText = "Manage list of calibers that you reload";
		this.CalibersTab.UseVisualStyleBackColor = true;
		this.HideUncheckedCalibersCheckBox.AutoCheck = false;
		this.HideUncheckedCalibersCheckBox.AutoSize = true;
		this.HideUncheckedCalibersCheckBox.Location = new System.Drawing.Point(19, 21);
		this.HideUncheckedCalibersCheckBox.Name = "HideUncheckedCalibersCheckBox";
		this.HideUncheckedCalibersCheckBox.Size = new System.Drawing.Size(199, 17);
		this.HideUncheckedCalibersCheckBox.TabIndex = 6;
		this.HideUncheckedCalibersCheckBox.Text = "Hide Unchecked Calibers/Cartridges";
		this.HideUncheckedCalibersCheckBox.UseVisualStyleBackColor = true;
		this.CaliberCountLabel.AutoSize = true;
		this.CaliberCountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberCountLabel.Location = new System.Drawing.Point(230, 22);
		this.CaliberCountLabel.Name = "CaliberCountLabel";
		this.CaliberCountLabel.Size = new System.Drawing.Size(118, 13);
		this.CaliberCountLabel.TabIndex = 5;
		this.CaliberCountLabel.Text = "Caliber Count Label";
		this.ViewCaliberButton.Location = new System.Drawing.Point(392, 361);
		this.ViewCaliberButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewCaliberButton.Name = "ViewCaliberButton";
		this.ViewCaliberButton.Size = new System.Drawing.Size(56, 19);
		this.ViewCaliberButton.TabIndex = 2;
		this.ViewCaliberButton.Text = "View";
		this.ViewCaliberButton.UseVisualStyleBackColor = true;
		this.RemoveCaliberButton.Location = new System.Drawing.Point(467, 361);
		this.RemoveCaliberButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveCaliberButton.Name = "RemoveCaliberButton";
		this.RemoveCaliberButton.Size = new System.Drawing.Size(56, 19);
		this.RemoveCaliberButton.TabIndex = 3;
		this.RemoveCaliberButton.Text = "Remove";
		this.RemoveCaliberButton.UseVisualStyleBackColor = true;
		this.EditCaliberButton.Location = new System.Drawing.Point(306, 361);
		this.EditCaliberButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditCaliberButton.Name = "EditCaliberButton";
		this.EditCaliberButton.Size = new System.Drawing.Size(56, 19);
		this.EditCaliberButton.TabIndex = 1;
		this.EditCaliberButton.Text = "Edit";
		this.EditCaliberButton.UseVisualStyleBackColor = true;
		this.AddCaliberButton.Location = new System.Drawing.Point(212, 361);
		this.AddCaliberButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddCaliberButton.Name = "AddCaliberButton";
		this.AddCaliberButton.Size = new System.Drawing.Size(56, 19);
		this.AddCaliberButton.TabIndex = 0;
		this.AddCaliberButton.Text = "Add";
		this.AddCaliberButton.UseVisualStyleBackColor = true;
		this.ManufacturersTab.Controls.Add(this.ViewManufacturerButton);
		this.ManufacturersTab.Controls.Add(this.RemoveManufacturerButton);
		this.ManufacturersTab.Controls.Add(this.EditManufacturerButton);
		this.ManufacturersTab.Controls.Add(this.AddManufacturerButton);
		this.ManufacturersTab.Location = new System.Drawing.Point(4, 22);
		this.ManufacturersTab.Margin = new System.Windows.Forms.Padding(2);
		this.ManufacturersTab.Name = "ManufacturersTab";
		this.ManufacturersTab.Padding = new System.Windows.Forms.Padding(2);
		this.ManufacturersTab.Size = new System.Drawing.Size(1465, 1025);
		this.ManufacturersTab.TabIndex = 3;
		this.ManufacturersTab.Text = "Manufacturers";
		this.ManufacturersTab.ToolTipText = "Manage list of manufacturers that supply firearms and reloading materials";
		this.ManufacturersTab.UseVisualStyleBackColor = true;
		this.ViewManufacturerButton.Location = new System.Drawing.Point(343, 361);
		this.ViewManufacturerButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewManufacturerButton.Name = "ViewManufacturerButton";
		this.ViewManufacturerButton.Size = new System.Drawing.Size(56, 19);
		this.ViewManufacturerButton.TabIndex = 2;
		this.ViewManufacturerButton.Text = "View";
		this.ViewManufacturerButton.UseVisualStyleBackColor = true;
		this.RemoveManufacturerButton.Location = new System.Drawing.Point(416, 361);
		this.RemoveManufacturerButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveManufacturerButton.Name = "RemoveManufacturerButton";
		this.RemoveManufacturerButton.Size = new System.Drawing.Size(56, 19);
		this.RemoveManufacturerButton.TabIndex = 3;
		this.RemoveManufacturerButton.Text = "Remove";
		this.RemoveManufacturerButton.UseVisualStyleBackColor = true;
		this.EditManufacturerButton.Location = new System.Drawing.Point(269, 361);
		this.EditManufacturerButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditManufacturerButton.Name = "EditManufacturerButton";
		this.EditManufacturerButton.Size = new System.Drawing.Size(56, 19);
		this.EditManufacturerButton.TabIndex = 1;
		this.EditManufacturerButton.Text = "Edit";
		this.EditManufacturerButton.UseVisualStyleBackColor = true;
		this.AddManufacturerButton.Location = new System.Drawing.Point(200, 361);
		this.AddManufacturerButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddManufacturerButton.Name = "AddManufacturerButton";
		this.AddManufacturerButton.Size = new System.Drawing.Size(56, 19);
		this.AddManufacturerButton.TabIndex = 0;
		this.AddManufacturerButton.Text = "Add";
		this.AddManufacturerButton.UseVisualStyleBackColor = true;
		this.MainTabControl.Controls.Add(this.ManufacturersTab);
		this.MainTabControl.Controls.Add(this.CalibersTab);
		this.MainTabControl.Controls.Add(this.FirearmsTab);
		this.MainTabControl.Controls.Add(this.SuppliesTab);
		this.MainTabControl.Controls.Add(this.LoadDataTab);
		this.MainTabControl.Controls.Add(this.BatchEditorTab);
		this.MainTabControl.Controls.Add(this.AmmoTab);
		this.MainTabControl.Controls.Add(this.ToolsTab);
		this.MainTabControl.Controls.Add(this.BallisticsTab);
		this.MainTabControl.Location = new System.Drawing.Point(-9, 26);
		this.MainTabControl.Margin = new System.Windows.Forms.Padding(2);
		this.MainTabControl.Name = "MainTabControl";
		this.MainTabControl.SelectedIndex = 0;
		this.MainTabControl.Size = new System.Drawing.Size(1473, 1051);
		this.MainTabControl.TabIndex = 0;
		this.ToolsTab.Controls.Add(this.ViewToolButton);
		this.ToolsTab.Controls.Add(this.RemoveToolButton);
		this.ToolsTab.Controls.Add(this.EditToolButton);
		this.ToolsTab.Controls.Add(this.AddToolButton);
		this.ToolsTab.Controls.Add(this.ToolsCostsGroupBox);
		this.ToolsTab.Controls.Add(this.ToolsFiltersGroupBox);
		this.ToolsTab.Location = new System.Drawing.Point(4, 22);
		this.ToolsTab.Name = "ToolsTab";
		this.ToolsTab.Padding = new System.Windows.Forms.Padding(3);
		this.ToolsTab.Size = new System.Drawing.Size(1465, 1025);
		this.ToolsTab.TabIndex = 11;
		this.ToolsTab.Text = "Tools & Equipment";
		this.ToolsTab.UseVisualStyleBackColor = true;
		this.ViewToolButton.Location = new System.Drawing.Point(741, 503);
		this.ViewToolButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewToolButton.Name = "ViewToolButton";
		this.ViewToolButton.Size = new System.Drawing.Size(56, 19);
		this.ViewToolButton.TabIndex = 15;
		this.ViewToolButton.Text = "View";
		this.ViewToolButton.UseVisualStyleBackColor = true;
		this.RemoveToolButton.Location = new System.Drawing.Point(814, 503);
		this.RemoveToolButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveToolButton.Name = "RemoveToolButton";
		this.RemoveToolButton.Size = new System.Drawing.Size(56, 19);
		this.RemoveToolButton.TabIndex = 16;
		this.RemoveToolButton.Text = "Remove";
		this.RemoveToolButton.UseVisualStyleBackColor = true;
		this.EditToolButton.Location = new System.Drawing.Point(667, 503);
		this.EditToolButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditToolButton.Name = "EditToolButton";
		this.EditToolButton.Size = new System.Drawing.Size(56, 19);
		this.EditToolButton.TabIndex = 14;
		this.EditToolButton.Text = "Edit";
		this.EditToolButton.UseVisualStyleBackColor = true;
		this.AddToolButton.Location = new System.Drawing.Point(594, 503);
		this.AddToolButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddToolButton.Name = "AddToolButton";
		this.AddToolButton.Size = new System.Drawing.Size(56, 19);
		this.AddToolButton.TabIndex = 13;
		this.AddToolButton.Text = "Add";
		this.AddToolButton.UseVisualStyleBackColor = true;
		this.ToolsCostsGroupBox.Controls.Add(this.ToolsGrandTotalLabel);
		this.ToolsCostsGroupBox.Controls.Add(this.label64);
		this.ToolsCostsGroupBox.Controls.Add(this.ToolsTotalShippingLabel);
		this.ToolsCostsGroupBox.Controls.Add(this.ToolsTotalTaxLabel);
		this.ToolsCostsGroupBox.Controls.Add(this.label69);
		this.ToolsCostsGroupBox.Controls.Add(this.label70);
		this.ToolsCostsGroupBox.Controls.Add(this.ToolsTotalCostLabel);
		this.ToolsCostsGroupBox.Controls.Add(this.ToolsCountLabel);
		this.ToolsCostsGroupBox.Controls.Add(this.label73);
		this.ToolsCostsGroupBox.Controls.Add(this.label74);
		this.ToolsCostsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsCostsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.ToolsCostsGroupBox.Location = new System.Drawing.Point(656, 6);
		this.ToolsCostsGroupBox.Name = "ToolsCostsGroupBox";
		this.ToolsCostsGroupBox.Size = new System.Drawing.Size(525, 74);
		this.ToolsCostsGroupBox.TabIndex = 12;
		this.ToolsCostsGroupBox.TabStop = false;
		this.ToolsCostsGroupBox.Text = "Tools && Equipment Costs";
		this.ToolsGrandTotalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsGrandTotalLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsGrandTotalLabel.Location = new System.Drawing.Point(417, 27);
		this.ToolsGrandTotalLabel.Name = "ToolsGrandTotalLabel";
		this.ToolsGrandTotalLabel.Size = new System.Drawing.Size(91, 25);
		this.ToolsGrandTotalLabel.TabIndex = 11;
		this.ToolsGrandTotalLabel.Text = "1000.00";
		this.ToolsGrandTotalLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label64.AutoSize = true;
		this.label64.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label64.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label64.Location = new System.Drawing.Point(333, 32);
		this.label64.Name = "label64";
		this.label64.Size = new System.Drawing.Size(78, 13);
		this.label64.TabIndex = 9;
		this.label64.Text = "Grand Total:";
		this.ToolsTotalShippingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsTotalShippingLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsTotalShippingLabel.Location = new System.Drawing.Point(259, 43);
		this.ToolsTotalShippingLabel.Name = "ToolsTotalShippingLabel";
		this.ToolsTotalShippingLabel.Size = new System.Drawing.Size(53, 13);
		this.ToolsTotalShippingLabel.TabIndex = 7;
		this.ToolsTotalShippingLabel.Text = "0.00";
		this.ToolsTotalShippingLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.ToolsTotalTaxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsTotalTaxLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsTotalTaxLabel.Location = new System.Drawing.Point(259, 22);
		this.ToolsTotalTaxLabel.Name = "ToolsTotalTaxLabel";
		this.ToolsTotalTaxLabel.Size = new System.Drawing.Size(53, 13);
		this.ToolsTotalTaxLabel.TabIndex = 6;
		this.ToolsTotalTaxLabel.Text = "0.00";
		this.ToolsTotalTaxLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label69.AutoSize = true;
		this.label69.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label69.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label69.Location = new System.Drawing.Point(175, 43);
		this.label69.Name = "label69";
		this.label69.Size = new System.Drawing.Size(78, 13);
		this.label69.TabIndex = 5;
		this.label69.Text = "Total Shipping:";
		this.label70.AutoSize = true;
		this.label70.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label70.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label70.Location = new System.Drawing.Point(187, 22);
		this.label70.Name = "label70";
		this.label70.Size = new System.Drawing.Size(66, 13);
		this.label70.TabIndex = 4;
		this.label70.Text = "Total Taxes:";
		this.ToolsTotalCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsTotalCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsTotalCostLabel.Location = new System.Drawing.Point(103, 43);
		this.ToolsTotalCostLabel.Name = "ToolsTotalCostLabel";
		this.ToolsTotalCostLabel.Size = new System.Drawing.Size(66, 13);
		this.ToolsTotalCostLabel.TabIndex = 3;
		this.ToolsTotalCostLabel.Text = "0.00";
		this.ToolsTotalCostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.ToolsCountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsCountLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsCountLabel.Location = new System.Drawing.Point(103, 23);
		this.ToolsCountLabel.Name = "ToolsCountLabel";
		this.ToolsCountLabel.Size = new System.Drawing.Size(66, 13);
		this.ToolsCountLabel.TabIndex = 2;
		this.ToolsCountLabel.Text = "0";
		this.ToolsCountLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label73.AutoSize = true;
		this.label73.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label73.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label73.Location = new System.Drawing.Point(34, 43);
		this.label73.Name = "label73";
		this.label73.Size = new System.Drawing.Size(63, 13);
		this.label73.TabIndex = 1;
		this.label73.Text = "Total Costs:";
		this.label74.AutoSize = true;
		this.label74.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label74.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label74.Location = new System.Drawing.Point(19, 22);
		this.label74.Name = "label74";
		this.label74.Size = new System.Drawing.Size(78, 13);
		this.label74.TabIndex = 0;
		this.label74.Text = "# Tools/Equip:";
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsShowGroupsCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsOtherFilterCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsPressAccessoriesFilterCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsCasePrepFilterCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsDieAccessoriesFilterCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsBooksFilterCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsGunsmithingFilterCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsCastingFilterCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsMeasurementToolsFilterCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsPowderToolsFilterCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsDiesFilterCheckBox);
		this.ToolsFiltersGroupBox.Controls.Add(this.ToolsPressesFilterCheckBox);
		this.ToolsFiltersGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsFiltersGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.ToolsFiltersGroupBox.Location = new System.Drawing.Point(17, 6);
		this.ToolsFiltersGroupBox.Name = "ToolsFiltersGroupBox";
		this.ToolsFiltersGroupBox.Size = new System.Drawing.Size(633, 74);
		this.ToolsFiltersGroupBox.TabIndex = 11;
		this.ToolsFiltersGroupBox.TabStop = false;
		this.ToolsFiltersGroupBox.Text = "Filters";
		this.ToolsShowGroupsCheckBox.AutoSize = true;
		this.ToolsShowGroupsCheckBox.Checked = true;
		this.ToolsShowGroupsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsShowGroupsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsShowGroupsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsShowGroupsCheckBox.Location = new System.Drawing.Point(535, 45);
		this.ToolsShowGroupsCheckBox.Name = "ToolsShowGroupsCheckBox";
		this.ToolsShowGroupsCheckBox.Size = new System.Drawing.Size(90, 17);
		this.ToolsShowGroupsCheckBox.TabIndex = 17;
		this.ToolsShowGroupsCheckBox.Text = "Show Groups";
		this.ToolsShowGroupsCheckBox.UseVisualStyleBackColor = true;
		this.ToolsOtherFilterCheckBox.AutoSize = true;
		this.ToolsOtherFilterCheckBox.Checked = true;
		this.ToolsOtherFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsOtherFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsOtherFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsOtherFilterCheckBox.Location = new System.Drawing.Point(535, 22);
		this.ToolsOtherFilterCheckBox.Name = "ToolsOtherFilterCheckBox";
		this.ToolsOtherFilterCheckBox.Size = new System.Drawing.Size(52, 17);
		this.ToolsOtherFilterCheckBox.TabIndex = 16;
		this.ToolsOtherFilterCheckBox.Text = "Other";
		this.ToolsOtherFilterCheckBox.UseVisualStyleBackColor = true;
		this.ToolsPressAccessoriesFilterCheckBox.AutoSize = true;
		this.ToolsPressAccessoriesFilterCheckBox.Checked = true;
		this.ToolsPressAccessoriesFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsPressAccessoriesFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsPressAccessoriesFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsPressAccessoriesFilterCheckBox.Location = new System.Drawing.Point(92, 21);
		this.ToolsPressAccessoriesFilterCheckBox.Name = "ToolsPressAccessoriesFilterCheckBox";
		this.ToolsPressAccessoriesFilterCheckBox.Size = new System.Drawing.Size(112, 17);
		this.ToolsPressAccessoriesFilterCheckBox.TabIndex = 15;
		this.ToolsPressAccessoriesFilterCheckBox.Text = "Press Accessories";
		this.ToolsPressAccessoriesFilterCheckBox.UseVisualStyleBackColor = true;
		this.ToolsCasePrepFilterCheckBox.AutoSize = true;
		this.ToolsCasePrepFilterCheckBox.Checked = true;
		this.ToolsCasePrepFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsCasePrepFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsCasePrepFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsCasePrepFilterCheckBox.Location = new System.Drawing.Point(210, 45);
		this.ToolsCasePrepFilterCheckBox.Name = "ToolsCasePrepFilterCheckBox";
		this.ToolsCasePrepFilterCheckBox.Size = new System.Drawing.Size(104, 17);
		this.ToolsCasePrepFilterCheckBox.TabIndex = 14;
		this.ToolsCasePrepFilterCheckBox.Text = "Case Prep Tools";
		this.ToolsCasePrepFilterCheckBox.UseVisualStyleBackColor = true;
		this.ToolsDieAccessoriesFilterCheckBox.AutoSize = true;
		this.ToolsDieAccessoriesFilterCheckBox.Checked = true;
		this.ToolsDieAccessoriesFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsDieAccessoriesFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsDieAccessoriesFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsDieAccessoriesFilterCheckBox.Location = new System.Drawing.Point(92, 45);
		this.ToolsDieAccessoriesFilterCheckBox.Name = "ToolsDieAccessoriesFilterCheckBox";
		this.ToolsDieAccessoriesFilterCheckBox.Size = new System.Drawing.Size(102, 17);
		this.ToolsDieAccessoriesFilterCheckBox.TabIndex = 13;
		this.ToolsDieAccessoriesFilterCheckBox.Text = "Die Accessories";
		this.ToolsDieAccessoriesFilterCheckBox.UseVisualStyleBackColor = true;
		this.ToolsBooksFilterCheckBox.AutoSize = true;
		this.ToolsBooksFilterCheckBox.Checked = true;
		this.ToolsBooksFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsBooksFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsBooksFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsBooksFilterCheckBox.Location = new System.Drawing.Point(445, 45);
		this.ToolsBooksFilterCheckBox.Name = "ToolsBooksFilterCheckBox";
		this.ToolsBooksFilterCheckBox.Size = new System.Drawing.Size(56, 17);
		this.ToolsBooksFilterCheckBox.TabIndex = 12;
		this.ToolsBooksFilterCheckBox.Text = "Books";
		this.ToolsBooksFilterCheckBox.UseVisualStyleBackColor = true;
		this.ToolsGunsmithingFilterCheckBox.AutoSize = true;
		this.ToolsGunsmithingFilterCheckBox.Checked = true;
		this.ToolsGunsmithingFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsGunsmithingFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsGunsmithingFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsGunsmithingFilterCheckBox.Location = new System.Drawing.Point(445, 21);
		this.ToolsGunsmithingFilterCheckBox.Name = "ToolsGunsmithingFilterCheckBox";
		this.ToolsGunsmithingFilterCheckBox.Size = new System.Drawing.Size(84, 17);
		this.ToolsGunsmithingFilterCheckBox.TabIndex = 11;
		this.ToolsGunsmithingFilterCheckBox.Text = "Gunsmithing";
		this.ToolsGunsmithingFilterCheckBox.UseVisualStyleBackColor = true;
		this.ToolsCastingFilterCheckBox.AutoSize = true;
		this.ToolsCastingFilterCheckBox.Checked = true;
		this.ToolsCastingFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsCastingFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsCastingFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsCastingFilterCheckBox.Location = new System.Drawing.Point(320, 45);
		this.ToolsCastingFilterCheckBox.Name = "ToolsCastingFilterCheckBox";
		this.ToolsCastingFilterCheckBox.Size = new System.Drawing.Size(92, 17);
		this.ToolsCastingFilterCheckBox.TabIndex = 10;
		this.ToolsCastingFilterCheckBox.Text = "Bullet Castiing";
		this.ToolsCastingFilterCheckBox.UseVisualStyleBackColor = true;
		this.ToolsMeasurementToolsFilterCheckBox.AutoSize = true;
		this.ToolsMeasurementToolsFilterCheckBox.Checked = true;
		this.ToolsMeasurementToolsFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsMeasurementToolsFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsMeasurementToolsFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsMeasurementToolsFilterCheckBox.Location = new System.Drawing.Point(320, 19);
		this.ToolsMeasurementToolsFilterCheckBox.Name = "ToolsMeasurementToolsFilterCheckBox";
		this.ToolsMeasurementToolsFilterCheckBox.Size = new System.Drawing.Size(119, 17);
		this.ToolsMeasurementToolsFilterCheckBox.TabIndex = 9;
		this.ToolsMeasurementToolsFilterCheckBox.Text = "Measurement Tools";
		this.ToolsMeasurementToolsFilterCheckBox.UseVisualStyleBackColor = true;
		this.ToolsPowderToolsFilterCheckBox.AutoSize = true;
		this.ToolsPowderToolsFilterCheckBox.Checked = true;
		this.ToolsPowderToolsFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsPowderToolsFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsPowderToolsFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsPowderToolsFilterCheckBox.Location = new System.Drawing.Point(210, 22);
		this.ToolsPowderToolsFilterCheckBox.Name = "ToolsPowderToolsFilterCheckBox";
		this.ToolsPowderToolsFilterCheckBox.Size = new System.Drawing.Size(91, 17);
		this.ToolsPowderToolsFilterCheckBox.TabIndex = 7;
		this.ToolsPowderToolsFilterCheckBox.Text = "Powder Tools";
		this.ToolsPowderToolsFilterCheckBox.UseVisualStyleBackColor = true;
		this.ToolsDiesFilterCheckBox.AutoSize = true;
		this.ToolsDiesFilterCheckBox.Checked = true;
		this.ToolsDiesFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsDiesFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsDiesFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsDiesFilterCheckBox.Location = new System.Drawing.Point(23, 45);
		this.ToolsDiesFilterCheckBox.Name = "ToolsDiesFilterCheckBox";
		this.ToolsDiesFilterCheckBox.Size = new System.Drawing.Size(47, 17);
		this.ToolsDiesFilterCheckBox.TabIndex = 6;
		this.ToolsDiesFilterCheckBox.Text = "Dies";
		this.ToolsDiesFilterCheckBox.UseVisualStyleBackColor = true;
		this.ToolsPressesFilterCheckBox.AutoSize = true;
		this.ToolsPressesFilterCheckBox.Checked = true;
		this.ToolsPressesFilterCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsPressesFilterCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsPressesFilterCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsPressesFilterCheckBox.Location = new System.Drawing.Point(23, 22);
		this.ToolsPressesFilterCheckBox.Name = "ToolsPressesFilterCheckBox";
		this.ToolsPressesFilterCheckBox.Size = new System.Drawing.Size(63, 17);
		this.ToolsPressesFilterCheckBox.TabIndex = 5;
		this.ToolsPressesFilterCheckBox.Text = "Presses";
		this.ToolsPressesFilterCheckBox.UseVisualStyleBackColor = true;
		this.SupplyFirearmTypeCombo.DropDownHeight = 200;
		this.SupplyFirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.SupplyFirearmTypeCombo.DropDownWidth = 100;
		this.SupplyFirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.SupplyFirearmTypeCombo.FormattingEnabled = true;
		this.SupplyFirearmTypeCombo.IncludeAny = false;
		this.SupplyFirearmTypeCombo.IncludeShotgun = true;
		this.SupplyFirearmTypeCombo.IntegralHeight = false;
		this.SupplyFirearmTypeCombo.Items.AddRange(new object[96]
		{
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun",
			"Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle",
			"Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun",
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun",
			"Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle",
			"Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun",
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun",
			"Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle",
			"Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun",
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun"
		});
		this.SupplyFirearmTypeCombo.Location = new System.Drawing.Point(326, 21);
		this.SupplyFirearmTypeCombo.Name = "SupplyFirearmTypeCombo";
		this.SupplyFirearmTypeCombo.ShowToolTips = true;
		this.SupplyFirearmTypeCombo.Size = new System.Drawing.Size(121, 21);
		this.SupplyFirearmTypeCombo.TabIndex = 1;
		this.SupplyFirearmTypeCombo.ToolTip = "";
		this.SupplyFirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.None;
		this.LoadDataFirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.LoadDataFirearmTypeCombo.DropDownWidth = 115;
		this.LoadDataFirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataFirearmTypeCombo.FormattingEnabled = true;
		this.LoadDataFirearmTypeCombo.IncludeAny = false;
		this.LoadDataFirearmTypeCombo.IncludeShotgun = false;
		this.LoadDataFirearmTypeCombo.Items.AddRange(new object[64]
		{
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle"
		});
		this.LoadDataFirearmTypeCombo.Location = new System.Drawing.Point(83, 22);
		this.LoadDataFirearmTypeCombo.Name = "LoadDataFirearmTypeCombo";
		this.LoadDataFirearmTypeCombo.ShowToolTips = true;
		this.LoadDataFirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.LoadDataFirearmTypeCombo.TabIndex = 11;
		this.LoadDataFirearmTypeCombo.ToolTip = "";
		this.LoadDataFirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.BatchFirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BatchFirearmTypeCombo.DropDownWidth = 115;
		this.BatchFirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchFirearmTypeCombo.FormattingEnabled = true;
		this.BatchFirearmTypeCombo.IncludeAny = false;
		this.BatchFirearmTypeCombo.IncludeShotgun = false;
		this.BatchFirearmTypeCombo.Items.AddRange(new object[64]
		{
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle"
		});
		this.BatchFirearmTypeCombo.Location = new System.Drawing.Point(83, 22);
		this.BatchFirearmTypeCombo.Name = "BatchFirearmTypeCombo";
		this.BatchFirearmTypeCombo.ShowToolTips = true;
		this.BatchFirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.BatchFirearmTypeCombo.TabIndex = 15;
		this.BatchFirearmTypeCombo.ToolTip = "";
		this.BatchFirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.AmmunitionFirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.AmmunitionFirearmTypeCombo.DropDownWidth = 100;
		this.AmmunitionFirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmunitionFirearmTypeCombo.FormattingEnabled = true;
		this.AmmunitionFirearmTypeCombo.IncludeAny = false;
		this.AmmunitionFirearmTypeCombo.IncludeShotgun = true;
		this.AmmunitionFirearmTypeCombo.Items.AddRange(new object[96]
		{
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun",
			"Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle",
			"Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun",
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun",
			"Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle",
			"Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun",
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun",
			"Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle",
			"Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun",
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun"
		});
		this.AmmunitionFirearmTypeCombo.Location = new System.Drawing.Point(81, 23);
		this.AmmunitionFirearmTypeCombo.Name = "AmmunitionFirearmTypeCombo";
		this.AmmunitionFirearmTypeCombo.ShowToolTips = true;
		this.AmmunitionFirearmTypeCombo.Size = new System.Drawing.Size(121, 21);
		this.AmmunitionFirearmTypeCombo.TabIndex = 24;
		this.AmmunitionFirearmTypeCombo.ToolTip = "";
		this.AmmunitionFirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.BallisticsFirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BallisticsFirearmTypeCombo.DropDownWidth = 115;
		this.BallisticsFirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticsFirearmTypeCombo.FormattingEnabled = true;
		this.BallisticsFirearmTypeCombo.IncludeAny = false;
		this.BallisticsFirearmTypeCombo.IncludeShotgun = false;
		this.BallisticsFirearmTypeCombo.Items.AddRange(new object[48]
		{
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle"
		});
		this.BallisticsFirearmTypeCombo.Location = new System.Drawing.Point(94, 22);
		this.BallisticsFirearmTypeCombo.Name = "BallisticsFirearmTypeCombo";
		this.BallisticsFirearmTypeCombo.ShowToolTips = true;
		this.BallisticsFirearmTypeCombo.Size = new System.Drawing.Size(98, 21);
		this.BallisticsFirearmTypeCombo.TabIndex = 0;
		this.BallisticsFirearmTypeCombo.ToolTip = "";
		this.BallisticsFirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		base.AccessibleRole = System.Windows.Forms.AccessibleRole.Window;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1484, 1045);
		base.Controls.Add(this.MainTabControl);
		base.Controls.Add(this.MainMenu);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.MainMenu;
		base.Margin = new System.Windows.Forms.Padding(2);
		this.MinimumSize = new System.Drawing.Size(1024, 768);
		base.Name = "cMainForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Reloader's WorkShop";
		this.MainMenu.ResumeLayout(false);
		this.MainMenu.PerformLayout();
		this.BallisticsTab.ResumeLayout(false);
		this.WindDriftChartGroup.ResumeLayout(false);
		this.WindDriftChartGroup.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.WindageTurretUpDown).EndInit();
		((System.ComponentModel.ISupportInitialize)this.WindDriftChart).EndInit();
		this.BulletDropChartGroup.ResumeLayout(false);
		this.BulletDropChartGroup.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.ElevationTurretUpDown).EndInit();
		((System.ComponentModel.ISupportInitialize)this.BulletDropChart).EndInit();
		this.DropTableGroup.ResumeLayout(false);
		this.DropTableGroup.PerformLayout();
		this.BallisticsDatabaseGroupBox.ResumeLayout(false);
		this.BallisticsDatabaseGroupBox.PerformLayout();
		this.BallisticsInputDataGroupBox.ResumeLayout(false);
		this.BallisticsInputDataGroupBox.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.AmmoTab.ResumeLayout(false);
		this.AmmunitionFiltersGroupBox.ResumeLayout(false);
		this.AmmunitionFiltersGroupBox.PerformLayout();
		this.AmmoInventoryGroup.ResumeLayout(false);
		this.AmmoPrintOptionsGroupBox.ResumeLayout(false);
		this.AmmoPrintOptionsGroupBox.PerformLayout();
		this.BatchEditorTab.ResumeLayout(false);
		this.BatchEditorTab.PerformLayout();
		this.BatchEditorActionsGroupBox.ResumeLayout(false);
		this.BatchEditorActionsGroupBox.PerformLayout();
		this.BatchFiltersGroupBox.ResumeLayout(false);
		this.BatchFiltersGroupBox.PerformLayout();
		this.LoadDataTab.ResumeLayout(false);
		this.LoadDataFiltersGroupBox.ResumeLayout(false);
		this.LoadDataFiltersGroupBox.PerformLayout();
		this.groupBox5.ResumeLayout(false);
		this.SuppliesTab.ResumeLayout(false);
		this.SuppliesTab.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		this.SuppliesInventoryGroup.ResumeLayout(false);
		this.SuppliesPrintOptionsGroupBox.ResumeLayout(false);
		this.SuppliesPrintOptionsGroupBox.PerformLayout();
		this.FirearmsTab.ResumeLayout(false);
		this.FirearmAccessoriesGroupBox.ResumeLayout(false);
		this.FirearmAccessoriesCostDetailsGroupBox.ResumeLayout(false);
		this.FirearmAccessoriesCostDetailsGroupBox.PerformLayout();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		this.FirearmAccessoriesActionsGroupBox.ResumeLayout(false);
		this.FirearmAccessoriesActionsGroupBox.PerformLayout();
		this.FirearmsGroupBox.ResumeLayout(false);
		this.FirearmCollectionGroupBox.ResumeLayout(false);
		this.FirearmCollectionGroupBox.PerformLayout();
		this.FirearmCostDetailsGroupBox.ResumeLayout(false);
		this.FirearmCostDetailsGroupBox.PerformLayout();
		this.FirearmPrintOptionsGroupBox.ResumeLayout(false);
		this.FirearmPrintOptionsGroupBox.PerformLayout();
		this.CalibersTab.ResumeLayout(false);
		this.CalibersTab.PerformLayout();
		this.ManufacturersTab.ResumeLayout(false);
		this.MainTabControl.ResumeLayout(false);
		this.ToolsTab.ResumeLayout(false);
		this.ToolsCostsGroupBox.ResumeLayout(false);
		this.ToolsCostsGroupBox.PerformLayout();
		this.ToolsFiltersGroupBox.ResumeLayout(false);
		this.ToolsFiltersGroupBox.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
