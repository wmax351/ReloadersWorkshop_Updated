using System;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using System.Xml;
using ReloadersWorkShop.Ballistics;

namespace ReloadersWorkShop.Preferences;

[Serializable]
public class cPreferences
{
	public enum eApplicationListView
	{
		BatchListView,
		BatchTestListView,
		BallisticsListView,
		BulletCalibersListView,
		CalibersListView,
		ChargeListView,
		ChargeTestListView,
		FirearmsListView,
		FirearmsBulletListView,
		LoadDataListView,
		ManufacturersListView,
		BulletSuppliesListView,
		CaseSuppliesListView,
		PowderSuppliesListView,
		PrimerSuppliesListView,
		BatchLoadListView,
		CopyChargeListView,
		TransactionsListView,
		AmmoListView,
		EvaluationListView,
		AmmoTestListView,
		FirearmAccessoriesListView,
		ToolsListView
	}

	private bool m_fMetricBulletWeights;

	private bool m_fMetricCanWeights;

	private bool m_fMetricDimensions;

	private bool m_fMetricFirearms;

	private bool m_fMetricGroups;

	private bool m_fMetricPowderWeights;

	private bool m_fMetricRanges;

	private bool m_fMetricShotWeights;

	private bool m_fMetricVelocities;

	private bool m_fTrackInventory;

	private bool m_fMetricAltitudes;

	private bool m_fMetricPressures;

	private bool m_fMetricTemperatures;

	private int m_nBulletWeightDecimals = 1;

	private int m_nCanWeightDecimals;

	private int m_nDimensionDecimals = 3;

	private int m_nFirearmDecimals = 2;

	private int m_nGroupDecimals = 2;

	private int m_nPowderWeightDecimals = 1;

	private int m_nShotWeightDecimals = 1;

	private static cPreferences sm_StaticPreferences;

	private bool m_fDev;

	private string m_strLastMainTabSelected;

	private bool m_fMaximized;

	private Point m_MainFormLocation = new Point(0, 0);

	private Size m_MainFormSize = new Size(1024, 768);

	private cColumnList m_ColumnList = new cColumnList();

	private bool m_fAmmoPrintAll = true;

	private bool m_fAmmoPrintChecked;

	private bool m_fAmmoNonZeroFilter;

	private bool m_fAmmoMinStockFilter;

	private bool m_fAmmoFactoryFilter;

	private bool m_fAmmoFactoryReloadFilter;

	private bool m_fAmmoMyReloadFilter;

	private bool m_fAmmoShowCostPerBox = true;

	private int m_nReloadKeepDays = 30;

	[System.Runtime.Serialization.OptionalField]
	private bool m_fKeepZeroAmmoIndefinitely = true;

	[System.Runtime.Serialization.OptionalField]
	private bool m_fShowArchivedAmmo;

	[System.Runtime.Serialization.OptionalField]
	private bool m_fShowArchivedLoads;

	[System.Runtime.Serialization.OptionalField]
	private bool m_fUseShortNames;

	public bool KeepZeroAmmoIndefinitely { get => m_fKeepZeroAmmoIndefinitely; set => m_fKeepZeroAmmoIndefinitely = value; }
	public bool ShowArchivedAmmo { get => m_fShowArchivedAmmo; set => m_fShowArchivedAmmo = value; }
	public bool ShowArchivedLoads { get => m_fShowArchivedLoads; set => m_fShowArchivedLoads = value; }
	public bool UseShortNames { get => m_fUseShortNames; set => m_fUseShortNames = value; }

	[System.Runtime.Serialization.OnDeserializing]
	private void SetRetentionDefault(System.Runtime.Serialization.StreamingContext context)
	{
		m_fKeepZeroAmmoIndefinitely = true;
	}

	private cFirearm.eFireArmType m_eLastAmmoFirearmType;

	private cAmmo m_LastAmmo;

	private cAmmo m_LastAmmoSelected;

	private cCaliber m_LastAmmoCaliber;

	private cManufacturer m_LastAmmoManufacturer;

	private int m_nAmmoSortColumn;

	private SortOrder m_AmmoSortOrder = SortOrder.Ascending;

	private bool m_fAmmoListPreviewMaximized;

	private Point m_AmmoListPreviewLocation = new Point(100, 100);

	private Size m_AmmoListPreviewSize = new Size(425, 550);

	private int m_nAmmoTestSortColumn;

	private SortOrder m_AmmoTestSortOrder = SortOrder.Ascending;

	private bool m_fBackupOK;

	private bool m_fAutoBackup;

	private string m_strBackupFolder = "C:\\Users\\Public\\ReloadersWorkShop\\Backup";

	private int m_nAutoSaveTime = 30000;

	private int m_nBackupKeepDays = 30;

	private bool m_fDataFolderOK;

	private string m_strOldDataFolder;

	private string m_strDataFolder;

	private string m_strTempDataFolder;

	private cBatch m_BallisticsBatch;

	private cBullet m_BallisticsBullet;

	private cCaliber m_BallisticsCaliber;

	private double m_BallisticsCharge;

	private cFirearm m_BallisticsFirearm;

	private cFirearm.eFireArmType m_BallisticsFirearmType = cFirearm.eFireArmType.Rifle;

	private cLoad m_BallisticsLoad;

	private cBallistics m_BallisticsData = new cBallistics();

	private bool m_fShowApexMarker = true;

	private bool m_fShowDropChartRangeMarkers = true;

	private bool m_fShowGroundStrikeMarkers = true;

	private bool m_fShowTransonicMarkers = true;

	private bool m_fShowWindDriftRangeMarkers = true;

	private bool m_fBallisticsUseSF;

	private bool m_fBallisticsPreviewMaximized;

	private Point m_BallisticsPreviewLocation = new Point(100, 100);

	private Size m_BallisticsPreviewSize = new Size(425, 550);

	private int m_nNextBatchID = 1;

	private cFirearm.eFireArmType m_BatchEditorFirearmType;

	private cCaliber m_BatchEditorCaliber;

	private cBullet m_BatchEditorBullet;

	private cPowder m_BatchEditorPowder;

	private bool m_fBatchEditorIgnoreInventory;

	private cBatch m_LastBatch;

	private cBatch m_LastBatchSelected;

	private cBatchTest m_LastBatchTest;

	private cCaliber m_LastBatchCaliberSelected;

	private cBullet m_LastBatchBulletSelected;

	private cPowder m_LastBatchPowderSelected;

	private cBatchTest m_LastBatchTestSelected;

	private int m_nBatchSortColumn;

	private SortOrder m_BatchSortOrder = SortOrder.Ascending;

	private cLoad m_LastBatchLoadSelected;

	private cCaliber m_LastBatchLoadCaliberSelected;

	private cBullet m_LastBatchLoadBulletSelected;

	private cPowder m_LastBatchLoadPowderSelected;

	private int m_nBatchLoadSortColumn;

	private SortOrder m_BatchLoadSortOrder = SortOrder.Ascending;

	private int m_nBatchPrintPaper;

	private int m_nBatchPrintStartLabel;

	private int m_nIndentMultiplier = 30;

	private cCaliber m_LastBulletCaliber;

	private double m_dLastBulletCaliberCOL;

	private cBulletCaliber m_LastBulletCaliberSelected;

	private int m_nBulletCaliberSortColumn;

	private SortOrder m_BulletCaliberSortOrder = SortOrder.Ascending;

	private cBullet m_LastBullet;

	private cBullet m_LastBulletSelected;

	private int m_nBulletSortColumn;

	private SortOrder m_BulletSortOrder = SortOrder.Ascending;

	private cCaliber m_LastCaliber;

	private cCaliber m_LastCaliberSelected;

	private int m_nCaliberSortColumn;

	private SortOrder m_CaliberSortOrder = SortOrder.Ascending;

	private cCase m_LastCase;

	private cCase m_LastCaseSelected;

	private int m_nCaseSortColumn;

	private SortOrder m_CaseSortOrder = SortOrder.Ascending;

	private cChargeTest m_LastChargeTest;

	private cCharge m_LastCharge;

	private cCharge m_LastChargeSelected;

	private int m_nChargeSortColumn;

	private SortOrder m_ChargeSortOrder = SortOrder.Ascending;

	private int m_nChargeTestSortColumn;

	private SortOrder m_ChargeTestSortOrder = SortOrder.Ascending;

	private int m_nConversionDecimals = 3;

	private cLoad m_LastCopyLoadSelected;

	private int m_nCopyChargeSortColumn;

	private SortOrder m_CopyChargeSortOrder = SortOrder.Ascending;

	private bool m_fCostAnalysisPreviewMaximized;

	private Point m_CostAnalysisPreviewLocation = new Point(100, 100);

	private Size m_CostAnalysisPreviewSize = new Size(425, 550);

	private bool m_fAutoCheck;

	private bool m_fAutoCheckNonZero;

	private bool m_fToolTips = true;

	private bool m_fShowArchivedBatches;

	private int m_nDateFormat;

	private string m_strDateFormat = "M/d/yyyy";

	private int m_nEvaluationSortColumn;

	private SortOrder m_EvaluationSortOrder = SortOrder.Ascending;

	private Point m_EvaluationListLocation = new Point(0, 0);

	private Size m_EvaluationListSize = new Size(0, 0);

	private cFirearmBullet m_LastFirearmBulletSelected;

	private int m_nFirearmBulletSortColumn;

	private SortOrder m_FirearmBulletSortOrder = SortOrder.Ascending;

	private string m_strFirearmImagePath = "";

	private bool m_fFirearmPrintAll = true;

	private bool m_fFirearmPrintDetail;

	private bool m_fFirearmPrintSpecs;

	private cFirearm m_LastFirearm;

	private cFirearm m_LastFirearmSelected;

	private cFirearmBullet m_LastFirearmBullet;

	private int m_nFirearmSortColumn;

	private SortOrder m_FirearmSortOrder = SortOrder.Ascending;

	private bool m_fFirearmListPreviewMaximized;

	private Point m_FirearmListPreviewLocation = new Point(100, 100);

	private Size m_FirearmListPreviewSize = new Size(425, 550);

	private bool m_fFirearmAccessoryShowAll = true;

	private bool m_fFirearmAccessoryShowGroups = true;

	private bool m_fFirearmAccessoryScopeFilter = true;

	private bool m_fFirearmAccessoryLaserFilter = true;

	private bool m_fFirearmAccessoryRedDotFilter = true;

	private bool m_fFirearmAccessoryMagnifierFilter = true;

	private bool m_fFirearmAccessoryLightFilter = true;

	private bool m_fFirearmAccessoryTriggerFilter = true;

	private bool m_fFirearmAccessoryFurnitureFilter = true;

	private bool m_fFirearmAccessoryBipodFilter = true;

	private bool m_fFirearmAccessoryMagazineFilter = true;

	private bool m_fFirearmAccessorySuppressorFilter = true;

	private bool m_fFirearmAccessoryPartsFilter = true;

	private bool m_fFirearmAccessoryOtherFilter = true;

	private cGear m_LastFirearmAccessorySelected;

	private bool m_fHideUncheckedCalibers;

	private bool m_fHideUncheckedSupplies;

	private cTransaction.eTransactionType m_eLastActivityType = cTransaction.eTransactionType.SetStockLevel;

	private string m_strLastPurchaseSource = "";

	private string m_strLastAddStockReason = "";

	private string m_strLastReduceStockReason = "";

	private string m_strLastFiredLocation = "";

	private bool m_fShowBatchTransactions = true;

	private bool m_fShowArchivedTransactions;

	private string m_strCurrency = "$";

	private bool m_fTrackReloads;

	private bool m_fUseLastPurchase;

	private bool m_fIncludeTaxShipping;

	[System.Runtime.Serialization.OptionalField]
	private bool m_fIgnoreBrassCost;

	public bool IgnoreBrassCost
	{
		get
		{
			return m_fIgnoreBrassCost;
		}
		set
		{
			m_fIgnoreBrassCost = value;
		}
	}

	private double m_dTaxRate;

	private cLoad m_LastLoad;

	private cFirearm.eFireArmType m_LoadDataFirearmType;

	private cCaliber m_LastLoadDataCaliberSelected;

	private cBullet m_LastLoadDataBulletSelected;

	private cPowder m_LastLoadDataPowderSelected;

	private string m_strShareFilePath = ".\\Share";

	private cLoad m_LastLoadSelected;

	private int m_nLoadDataSortColumn;

	private SortOrder m_LoadDataSortOrder = SortOrder.Ascending;

	private cManufacturer m_LastManufacturerSelected;

	private int m_nManufacturerSortColumn;

	private SortOrder m_ManufacturerSortOrder = SortOrder.Ascending;

	private int m_nPowderSortColumn;

	private SortOrder m_PowderSortOrder = SortOrder.Ascending;

	private cPowder m_LastPowder;

	private cPowder m_LastPowderSelected;

	private cPrimer m_LastPrimer;

	private cPrimer m_LastPrimerSelected;

	private int m_nPrimerSortColumn;

	private SortOrder m_PrimerSortOrder = SortOrder.Ascending;

	private bool m_fShoppingListPreviewMaximized;

	private Point m_ShoppingListPreviewLocation = new Point(100, 100);

	private Size m_ShoppingListPreviewSize = new Size(425, 550);

	private cSupply.eSupplyTypes m_eLastSupplyTypeSelected;

	private bool m_fSupplyPrintAll = true;

	private bool m_fSupplyPrintChecked;

	private bool m_fSupplyPrintNonZero;

	private bool m_fSupplyPrintBelowStock;

	private Color m_TargetAimPointColor = cTarget.DefaultAimPointColor;

	private Color m_TargetExtremesColor = cTarget.DefaultExtremesColor;

	private Color m_TargetGroupBoxColor = cTarget.DefaultGroupBoxColor;

	private Color m_TargetOffsetColor = cTarget.DefaultOffsetColor;

	private Color m_TargetReticleColor = cTarget.DefaultReticleColor;

	private Color m_TargetScaleBackcolor = cTarget.DefaultScaleBackcolor;

	private Color m_TargetScaleForecolor = cTarget.DefaultScaleForecolor;

	private Color m_TargetShotColor = cTarget.DefaultShotColor;

	private Color m_TargetShotForecolor = cTarget.DefaultShotForecolor;

	private bool m_fTargetShowBoxesSet;

	private bool m_fTargetShowAimPoint = true;

	private bool m_fTargetShowExtremes;

	private bool m_fTargetShowGroupBox;

	private bool m_fTargetShowOffset = true;

	private bool m_fTargetShowScale = true;

	private bool m_fTargetShowShotNum;

	private bool m_fTargetPrintMaximized;

	private Point m_TargetPrintLocation = new Point(100, 100);

	private Size m_TargetPrintSize = new Size(425, 550);

	private string m_strTargetFolder = "";

	private cTool m_LastTool;

	private cTool m_LastToolSelected;

	private int m_nToolsSortColumn;

	private SortOrder m_ToolsSortOrder = SortOrder.Ascending;

	private bool m_fToolsPressesFilter = true;

	private bool m_fToolsPressAccessoriesFilter = true;

	private bool m_fToolsDiesFilter = true;

	private bool m_fToolsDieAccessoriesFilter = true;

	private bool m_fToolsPowderToolsFilter = true;

	private bool m_fToolsCasePrepFilter = true;

	private bool m_fToolsMeasurementToolsFilter = true;

	private bool m_fToolsCastingFilter = true;

	private bool m_fToolsGunsmithingFilter = true;

	private bool m_fToolsBooksFilter = true;

	private bool m_fToolsOtherFilter = true;

	private cTransaction m_LastTransaction;

	private cTransaction m_LastTransactionSelected;

	private int m_nTransactionSortColumn;

	private SortOrder m_TransactionSortOrder = SortOrder.Ascending;

	public Point AmmoListPreviewLocation
	{
		get
		{
			return m_AmmoListPreviewLocation;
		}
		set
		{
			m_AmmoListPreviewLocation = value;
		}
	}

	public bool AmmoListPreviewMaximized
	{
		get
		{
			return m_fAmmoListPreviewMaximized;
		}
		set
		{
			m_fAmmoListPreviewMaximized = value;
		}
	}

	public Size AmmoListPreviewSize
	{
		get
		{
			return m_AmmoListPreviewSize;
		}
		set
		{
			m_AmmoListPreviewSize = value;
		}
	}

	public bool AmmoPrintAll
	{
		get
		{
			return m_fAmmoPrintAll;
		}
		set
		{
			m_fAmmoPrintAll = value;
		}
	}

	public bool AmmoMinStockFilter
	{
		get
		{
			return m_fAmmoMinStockFilter;
		}
		set
		{
			m_fAmmoMinStockFilter = value;
		}
	}

	public bool AmmoPrintChecked
	{
		get
		{
			return m_fAmmoPrintChecked;
		}
		set
		{
			m_fAmmoPrintChecked = value;
		}
	}

	public bool AmmoFactoryFilter
	{
		get
		{
			return m_fAmmoFactoryFilter;
		}
		set
		{
			m_fAmmoFactoryFilter = value;
		}
	}

	public bool AmmoFactoryReloadFilter
	{
		get
		{
			return m_fAmmoFactoryReloadFilter;
		}
		set
		{
			m_fAmmoFactoryReloadFilter = value;
		}
	}

	public bool AmmoMyReloadFilter
	{
		get
		{
			return m_fAmmoMyReloadFilter;
		}
		set
		{
			m_fAmmoMyReloadFilter = value;
		}
	}

	public bool AmmoNonZeroFilter
	{
		get
		{
			return m_fAmmoNonZeroFilter;
		}
		set
		{
			m_fAmmoNonZeroFilter = value;
		}
	}

	public bool AmmoShowCostPerBox
	{
		get
		{
			return m_fAmmoShowCostPerBox;
		}
		set
		{
			m_fAmmoShowCostPerBox = value;
		}
	}

	public int AmmoSortColumn
	{
		get
		{
			return m_nAmmoSortColumn;
		}
		set
		{
			m_nAmmoSortColumn = value;
		}
	}

	public SortOrder AmmoSortOrder
	{
		get
		{
			return m_AmmoSortOrder;
		}
		set
		{
			m_AmmoSortOrder = value;
		}
	}

	public int AmmoTestSortColumn
	{
		get
		{
			return m_nAmmoTestSortColumn;
		}
		set
		{
			m_nAmmoTestSortColumn = value;
		}
	}

	public SortOrder AmmoTestSortOrder
	{
		get
		{
			return m_AmmoTestSortOrder;
		}
		set
		{
			m_AmmoTestSortOrder = value;
		}
	}

	public bool AutoBackup
	{
		get
		{
			return m_fAutoBackup;
		}
		set
		{
			m_fAutoBackup = value;
		}
	}

	public bool AutoCheck
	{
		get
		{
			return m_fAutoCheck;
		}
		set
		{
			m_fAutoCheck = value;
		}
	}

	public bool AutoCheckNonZero
	{
		get
		{
			return m_fAutoCheckNonZero;
		}
		set
		{
			m_fAutoCheckNonZero = value;
		}
	}

	public int AutoSaveTime
	{
		get
		{
			return m_nAutoSaveTime;
		}
		set
		{
			m_nAutoSaveTime = value;
		}
	}

	public bool AverageCosts
	{
		get
		{
			return !m_fUseLastPurchase;
		}
		set
		{
			m_fUseLastPurchase = !value;
		}
	}

	public string BackupFolder
	{
		get
		{
			return m_strBackupFolder;
		}
		set
		{
			m_strBackupFolder = value;
		}
	}

	public string DataFolder
	{
		get
		{
			return m_strDataFolder;
		}
		set
		{
			m_strDataFolder = value;
		}
	}

	public string TempDataFolder
	{
		get
		{
			return m_strTempDataFolder;
		}
		set
		{
			m_strTempDataFolder = value;
		}
	}

	public string OldDataFolder
	{
		get
		{
			return m_strOldDataFolder;
		}
		set
		{
			m_strOldDataFolder = value;
		}
	}

	public int BackupKeepDays
	{
		get
		{
			return m_nBackupKeepDays;
		}
		set
		{
			m_nBackupKeepDays = value;
		}
	}

	public bool BackupOK
	{
		get
		{
			return m_fBackupOK;
		}
		set
		{
			m_fBackupOK = value;
		}
	}

	public bool DataFolderOK
	{
		get
		{
			return m_fDataFolderOK;
		}
		set
		{
			m_fDataFolderOK = value;
		}
	}

	public cBatch BallisticsBatch
	{
		get
		{
			return m_BallisticsBatch;
		}
		set
		{
			m_BallisticsBatch = value;
		}
	}

	public cBullet BallisticsBullet
	{
		get
		{
			return m_BallisticsBullet;
		}
		set
		{
			m_BallisticsBullet = value;
		}
	}

	public cCaliber BallisticsCaliber
	{
		get
		{
			return m_BallisticsCaliber;
		}
		set
		{
			m_BallisticsCaliber = value;
		}
	}

	public double BallisticsCharge
	{
		get
		{
			return m_BallisticsCharge;
		}
		set
		{
			m_BallisticsCharge = value;
		}
	}

	public cFirearm BallisticsFirearm
	{
		get
		{
			return m_BallisticsFirearm;
		}
		set
		{
			m_BallisticsFirearm = value;
		}
	}

	public cFirearm.eFireArmType BallisticsFirearmType
	{
		get
		{
			return m_BallisticsFirearmType;
		}
		set
		{
			m_BallisticsFirearmType = value;
		}
	}

	public cBallistics BallisticsData
	{
		get
		{
			return m_BallisticsData;
		}
		set
		{
			m_BallisticsData = value;
		}
	}

	public cLoad BallisticsLoad
	{
		get
		{
			return m_BallisticsLoad;
		}
		set
		{
			m_BallisticsLoad = value;
		}
	}

	public Point BallisticsPreviewLocation
	{
		get
		{
			return m_BallisticsPreviewLocation;
		}
		set
		{
			m_BallisticsPreviewLocation = value;
		}
	}

	public bool BallisticsPreviewMaximized
	{
		get
		{
			return m_fBallisticsPreviewMaximized;
		}
		set
		{
			m_fBallisticsPreviewMaximized = value;
		}
	}

	public Size BallisticsPreviewSize
	{
		get
		{
			return m_BallisticsPreviewSize;
		}
		set
		{
			m_BallisticsPreviewSize = value;
		}
	}

	public bool BallisticsUseSF
	{
		get
		{
			return m_fBallisticsUseSF;
		}
		set
		{
			m_fBallisticsUseSF = value;
		}
	}

	public cBullet BatchEditorBullet
	{
		get
		{
			return m_BatchEditorBullet;
		}
		set
		{
			m_BatchEditorBullet = value;
		}
	}

	public cCaliber BatchEditorCaliber
	{
		get
		{
			return m_BatchEditorCaliber;
		}
		set
		{
			m_BatchEditorCaliber = value;
		}
	}

	public cFirearm.eFireArmType BatchEditorFirearmType
	{
		get
		{
			return m_BatchEditorFirearmType;
		}
		set
		{
			m_BatchEditorFirearmType = value;
		}
	}

	public bool BatchEditorIgnoreInventory
	{
		get
		{
			return m_fBatchEditorIgnoreInventory;
		}
		set
		{
			m_fBatchEditorIgnoreInventory = value;
		}
	}

	public cPowder BatchEditorPowder
	{
		get
		{
			return m_BatchEditorPowder;
		}
		set
		{
			m_BatchEditorPowder = value;
		}
	}

	public int BatchLoadSortColumn
	{
		get
		{
			return m_nBatchLoadSortColumn;
		}
		set
		{
			m_nBatchLoadSortColumn = value;
		}
	}

	public SortOrder BatchLoadSortOrder
	{
		get
		{
			return m_BatchLoadSortOrder;
		}
		set
		{
			m_BatchLoadSortOrder = value;
		}
	}

	public int BatchPrintPaper
	{
		get
		{
			return m_nBatchPrintPaper;
		}
		set
		{
			m_nBatchPrintPaper = value;
		}
	}

	public int BatchPrintStartLabel
	{
		get
		{
			return m_nBatchPrintStartLabel;
		}
		set
		{
			m_nBatchPrintStartLabel = value;
		}
	}

	public int BatchSortColumn
	{
		get
		{
			return m_nBatchSortColumn;
		}
		set
		{
			m_nBatchSortColumn = value;
		}
	}

	public SortOrder BatchSortOrder
	{
		get
		{
			return m_BatchSortOrder;
		}
		set
		{
			m_BatchSortOrder = value;
		}
	}

	public int BulletCaliberSortColumn
	{
		get
		{
			return m_nBulletCaliberSortColumn;
		}
		set
		{
			m_nBulletCaliberSortColumn = value;
		}
	}

	public SortOrder BulletCaliberSortOrder
	{
		get
		{
			return m_BulletCaliberSortOrder;
		}
		set
		{
			m_BulletCaliberSortOrder = value;
		}
	}

	public int BulletSortColumn
	{
		get
		{
			return m_nBulletSortColumn;
		}
		set
		{
			m_nBulletSortColumn = value;
		}
	}

	public SortOrder BulletSortOrder
	{
		get
		{
			return m_BulletSortOrder;
		}
		set
		{
			m_BulletSortOrder = value;
		}
	}

	public int BulletWeightDecimals
	{
		get
		{
			return m_nBulletWeightDecimals;
		}
		set
		{
			m_nBulletWeightDecimals = value;
		}
	}

	public int CaliberSortColumn
	{
		get
		{
			return m_nCaliberSortColumn;
		}
		set
		{
			m_nCaliberSortColumn = value;
		}
	}

	public SortOrder CaliberSortOrder
	{
		get
		{
			return m_CaliberSortOrder;
		}
		set
		{
			m_CaliberSortOrder = value;
		}
	}

	public int CanWeightDecimals
	{
		get
		{
			return m_nCanWeightDecimals;
		}
		set
		{
			m_nCanWeightDecimals = value;
		}
	}

	public int CaseSortColumn
	{
		get
		{
			return m_nCaseSortColumn;
		}
		set
		{
			m_nCaseSortColumn = value;
		}
	}

	public SortOrder CaseSortOrder
	{
		get
		{
			return m_CaseSortOrder;
		}
		set
		{
			m_CaseSortOrder = value;
		}
	}

	public int ChargeSortColumn
	{
		get
		{
			return m_nChargeSortColumn;
		}
		set
		{
			m_nChargeSortColumn = value;
		}
	}

	public SortOrder ChargeSortOrder
	{
		get
		{
			return m_ChargeSortOrder;
		}
		set
		{
			m_ChargeSortOrder = value;
		}
	}

	public int ChargeTestSortColumn
	{
		get
		{
			return m_nChargeTestSortColumn;
		}
		set
		{
			m_nChargeTestSortColumn = value;
		}
	}

	public SortOrder ChargeTestSortOrder
	{
		get
		{
			return m_ChargeTestSortOrder;
		}
		set
		{
			m_ChargeTestSortOrder = value;
		}
	}

	public int ConversionDecimals
	{
		get
		{
			return m_nConversionDecimals;
		}
		set
		{
			m_nConversionDecimals = value;
		}
	}

	public int CopyChargeSortColumn
	{
		get
		{
			return m_nCopyChargeSortColumn;
		}
		set
		{
			m_nCopyChargeSortColumn = value;
		}
	}

	public SortOrder CopyChargeSortOrder
	{
		get
		{
			return m_CopyChargeSortOrder;
		}
		set
		{
			m_CopyChargeSortOrder = value;
		}
	}

	public Point CostAnalysisPreviewLocation
	{
		get
		{
			return m_CostAnalysisPreviewLocation;
		}
		set
		{
			m_CostAnalysisPreviewLocation = value;
		}
	}

	public bool CostAnalysisPreviewMaximized
	{
		get
		{
			return m_fCostAnalysisPreviewMaximized;
		}
		set
		{
			m_fCostAnalysisPreviewMaximized = value;
		}
	}

	public Size CostAnalysisPreviewSize
	{
		get
		{
			return m_CostAnalysisPreviewSize;
		}
		set
		{
			m_CostAnalysisPreviewSize = value;
		}
	}

	public string Currency
	{
		get
		{
			return m_strCurrency;
		}
		set
		{
			m_strCurrency = value;
		}
	}

	public bool Dev
	{
		get
		{
			return m_fDev;
		}
		set
		{
			m_fDev = value;
		}
	}

	public int DimensionDecimals
	{
		get
		{
			return m_nDimensionDecimals;
		}
		set
		{
			m_nDimensionDecimals = value;
		}
	}

	public int DateFormat
	{
		get
		{
			return m_nDateFormat;
		}
		set
		{
			m_nDateFormat = value;
		}
	}

	public string DateFormatString
	{
		get
		{
			return m_strDateFormat;
		}
		set
		{
			m_strDateFormat = value;
		}
	}

	public Point EvaluationListLocation
	{
		get
		{
			return m_EvaluationListLocation;
		}
		set
		{
			m_EvaluationListLocation = value;
		}
	}

	public Size EvaluationListSize
	{
		get
		{
			return m_EvaluationListSize;
		}
		set
		{
			m_EvaluationListSize = value;
		}
	}

	public int EvaluationSortColumn
	{
		get
		{
			return m_nEvaluationSortColumn;
		}
		set
		{
			m_nEvaluationSortColumn = value;
		}
	}

	public SortOrder EvaluationSortOrder
	{
		get
		{
			return m_EvaluationSortOrder;
		}
		set
		{
			m_EvaluationSortOrder = value;
		}
	}

	public int FirearmBulletSortColumn
	{
		get
		{
			return m_nFirearmBulletSortColumn;
		}
		set
		{
			m_nFirearmBulletSortColumn = value;
		}
	}

	public SortOrder FirearmBulletSortOrder
	{
		get
		{
			return m_FirearmBulletSortOrder;
		}
		set
		{
			m_FirearmBulletSortOrder = value;
		}
	}

	public string FirearmImagePath
	{
		get
		{
			return m_strFirearmImagePath;
		}
		set
		{
			m_strFirearmImagePath = value;
		}
	}

	public Point FirearmListPreviewLocation
	{
		get
		{
			return m_FirearmListPreviewLocation;
		}
		set
		{
			m_FirearmListPreviewLocation = value;
		}
	}

	public bool FirearmListPreviewMaximized
	{
		get
		{
			return m_fFirearmListPreviewMaximized;
		}
		set
		{
			m_fFirearmListPreviewMaximized = value;
		}
	}

	public Size FirearmListPreviewSize
	{
		get
		{
			return m_FirearmListPreviewSize;
		}
		set
		{
			m_FirearmListPreviewSize = value;
		}
	}

	public bool FirearmPrintAll
	{
		get
		{
			return m_fFirearmPrintAll;
		}
		set
		{
			m_fFirearmPrintAll = value;
		}
	}

	public bool FirearmPrintDetail
	{
		get
		{
			return m_fFirearmPrintDetail;
		}
		set
		{
			m_fFirearmPrintDetail = value;
		}
	}

	public bool FirearmPrintSpecs
	{
		get
		{
			return m_fFirearmPrintSpecs;
		}
		set
		{
			m_fFirearmPrintSpecs = value;
		}
	}

	public bool FirearmAccessoryBipodFilter
	{
		get
		{
			return m_fFirearmAccessoryBipodFilter;
		}
		set
		{
			m_fFirearmAccessoryBipodFilter = value;
		}
	}

	public bool FirearmAccessoryFurnitureFilter
	{
		get
		{
			return m_fFirearmAccessoryFurnitureFilter;
		}
		set
		{
			m_fFirearmAccessoryFurnitureFilter = value;
		}
	}

	public bool FirearmAccessoryLaserFilter
	{
		get
		{
			return m_fFirearmAccessoryLaserFilter;
		}
		set
		{
			m_fFirearmAccessoryLaserFilter = value;
		}
	}

	public bool FirearmAccessoryLightFilter
	{
		get
		{
			return m_fFirearmAccessoryLightFilter;
		}
		set
		{
			m_fFirearmAccessoryLightFilter = value;
		}
	}

	public bool FirearmAccessoryMagazineFilter
	{
		get
		{
			return m_fFirearmAccessoryMagazineFilter;
		}
		set
		{
			m_fFirearmAccessoryMagazineFilter = value;
		}
	}

	public bool FirearmAccessoryMagnifierFilter
	{
		get
		{
			return m_fFirearmAccessoryMagnifierFilter;
		}
		set
		{
			m_fFirearmAccessoryMagnifierFilter = value;
		}
	}

	public bool FirearmAccessoryOtherFilter
	{
		get
		{
			return m_fFirearmAccessoryOtherFilter;
		}
		set
		{
			m_fFirearmAccessoryOtherFilter = value;
		}
	}

	public bool FirearmAccessoryPartsFilter
	{
		get
		{
			return m_fFirearmAccessoryPartsFilter;
		}
		set
		{
			m_fFirearmAccessoryPartsFilter = value;
		}
	}

	public bool FirearmAccessoryRedDotFilter
	{
		get
		{
			return m_fFirearmAccessoryRedDotFilter;
		}
		set
		{
			m_fFirearmAccessoryRedDotFilter = value;
		}
	}

	public bool FirearmAccessoryScopeFilter
	{
		get
		{
			return m_fFirearmAccessoryScopeFilter;
		}
		set
		{
			m_fFirearmAccessoryScopeFilter = value;
		}
	}

	public bool FirearmAccessoryShowAll
	{
		get
		{
			return m_fFirearmAccessoryShowAll;
		}
		set
		{
			m_fFirearmAccessoryShowAll = value;
		}
	}

	public bool FirearmAccessoryShowGroups
	{
		get
		{
			return m_fFirearmAccessoryShowGroups;
		}
		set
		{
			m_fFirearmAccessoryShowGroups = value;
		}
	}

	public bool FirearmAccessorySuppressorFilter
	{
		get
		{
			return m_fFirearmAccessorySuppressorFilter;
		}
		set
		{
			m_fFirearmAccessorySuppressorFilter = value;
		}
	}

	public bool FirearmAccessoryTriggerFilter
	{
		get
		{
			return m_fFirearmAccessoryTriggerFilter;
		}
		set
		{
			m_fFirearmAccessoryTriggerFilter = value;
		}
	}

	public int FirearmSortColumn
	{
		get
		{
			return m_nFirearmSortColumn;
		}
		set
		{
			m_nFirearmSortColumn = value;
		}
	}

	public SortOrder FirearmSortOrder
	{
		get
		{
			return m_FirearmSortOrder;
		}
		set
		{
			m_FirearmSortOrder = value;
		}
	}

	public int GroupDecimals
	{
		get
		{
			return m_nGroupDecimals;
		}
		set
		{
			m_nGroupDecimals = value;
		}
	}

	public bool HideUncheckedCalibers
	{
		get
		{
			return m_fHideUncheckedCalibers;
		}
		set
		{
			m_fHideUncheckedCalibers = value;
		}
	}

	public bool HideUncheckedSupplies
	{
		get
		{
			return m_fHideUncheckedSupplies;
		}
		set
		{
			m_fHideUncheckedSupplies = value;
		}
	}

	public bool IncludeTaxShipping
	{
		get
		{
			return m_fIncludeTaxShipping;
		}
		set
		{
			m_fIncludeTaxShipping = value;
		}
	}

	public int IndentMultiplier
	{
		get
		{
			return m_nIndentMultiplier;
		}
		set
		{
			m_nIndentMultiplier = value;
		}
	}

	public cTransaction.eTransactionType LastActivity
	{
		get
		{
			return m_eLastActivityType;
		}
		set
		{
			m_eLastActivityType = value;
		}
	}

	public string LastAddStockReason
	{
		get
		{
			return m_strLastAddStockReason;
		}
		set
		{
			m_strLastAddStockReason = value;
		}
	}

	public cAmmo LastAmmo
	{
		get
		{
			return m_LastAmmo;
		}
		set
		{
			m_LastAmmo = value;
		}
	}

	public cCaliber LastAmmoCaliber
	{
		get
		{
			return m_LastAmmoCaliber;
		}
		set
		{
			m_LastAmmoCaliber = value;
		}
	}

	public cFirearm.eFireArmType LastAmmoFirearmType
	{
		get
		{
			return m_eLastAmmoFirearmType;
		}
		set
		{
			m_eLastAmmoFirearmType = value;
		}
	}

	public cManufacturer LastAmmoManufacturer
	{
		get
		{
			return m_LastAmmoManufacturer;
		}
		set
		{
			m_LastAmmoManufacturer = value;
		}
	}

	public cAmmo LastAmmoSelected
	{
		get
		{
			return m_LastAmmoSelected;
		}
		set
		{
			m_LastAmmoSelected = value;
		}
	}

	public cBatch LastBatch
	{
		get
		{
			return m_LastBatch;
		}
		set
		{
			m_LastBatch = value;
		}
	}

	public cBullet LastBatchBulletSelected
	{
		get
		{
			return m_LastBatchBulletSelected;
		}
		set
		{
			m_LastBatchBulletSelected = value;
		}
	}

	public cCaliber LastBatchCaliberSelected
	{
		get
		{
			return m_LastBatchCaliberSelected;
		}
		set
		{
			m_LastBatchCaliberSelected = value;
		}
	}

	public cBullet LastBatchLoadBulletSelected
	{
		get
		{
			return m_LastBatchLoadBulletSelected;
		}
		set
		{
			m_LastBatchLoadBulletSelected = value;
		}
	}

	public cCaliber LastBatchLoadCaliberSelected
	{
		get
		{
			return m_LastBatchLoadCaliberSelected;
		}
		set
		{
			m_LastBatchLoadCaliberSelected = value;
		}
	}

	public cPowder LastBatchLoadPowderSelected
	{
		get
		{
			return m_LastBatchLoadPowderSelected;
		}
		set
		{
			m_LastBatchLoadPowderSelected = value;
		}
	}

	public cLoad LastBatchLoadSelected
	{
		get
		{
			return m_LastBatchLoadSelected;
		}
		set
		{
			m_LastBatchLoadSelected = value;
		}
	}

	public cPowder LastBatchPowderSelected
	{
		get
		{
			return m_LastBatchPowderSelected;
		}
		set
		{
			m_LastBatchPowderSelected = value;
		}
	}

	public cBatchTest LastBatchTest
	{
		get
		{
			return m_LastBatchTest;
		}
		set
		{
			m_LastBatchTest = value;
		}
	}

	public cBatch LastBatchSelected
	{
		get
		{
			return m_LastBatchSelected;
		}
		set
		{
			m_LastBatchSelected = value;
		}
	}

	public cBatchTest LastBatchTestSelected
	{
		get
		{
			return m_LastBatchTestSelected;
		}
		set
		{
			m_LastBatchTestSelected = value;
		}
	}

	public cBullet LastBullet
	{
		get
		{
			return m_LastBullet;
		}
		set
		{
			m_LastBullet = value;
		}
	}

	public cCaliber LastBulletCaliber
	{
		get
		{
			return m_LastBulletCaliber;
		}
		set
		{
			m_LastBulletCaliber = value;
		}
	}

	public double LastBulletCaliberCOL
	{
		get
		{
			return m_dLastBulletCaliberCOL;
		}
		set
		{
			m_dLastBulletCaliberCOL = value;
		}
	}

	public cBulletCaliber LastBulletCaliberSelected
	{
		get
		{
			return m_LastBulletCaliberSelected;
		}
		set
		{
			m_LastBulletCaliberSelected = value;
		}
	}

	public cBullet LastBulletSelected
	{
		get
		{
			return m_LastBulletSelected;
		}
		set
		{
			m_LastBulletSelected = value;
		}
	}

	public cCaliber LastCaliber
	{
		get
		{
			return m_LastCaliber;
		}
		set
		{
			m_LastCaliber = value;
		}
	}

	public cCaliber LastCaliberSelected
	{
		get
		{
			return m_LastCaliberSelected;
		}
		set
		{
			m_LastCaliberSelected = value;
		}
	}

	public cCase LastCase
	{
		get
		{
			return m_LastCase;
		}
		set
		{
			m_LastCase = value;
		}
	}

	public cCase LastCaseSelected
	{
		get
		{
			return m_LastCaseSelected;
		}
		set
		{
			m_LastCaseSelected = value;
		}
	}

	public cCharge LastCharge
	{
		get
		{
			return m_LastCharge;
		}
		set
		{
			m_LastCharge = value;
		}
	}

	public cChargeTest LastChargeTest
	{
		get
		{
			return m_LastChargeTest;
		}
		set
		{
			m_LastChargeTest = value;
		}
	}

	public cCharge LastChargeSelected
	{
		get
		{
			return m_LastChargeSelected;
		}
		set
		{
			m_LastChargeSelected = value;
		}
	}

	public cLoad LastCopyLoadSelected
	{
		get
		{
			return m_LastCopyLoadSelected;
		}
		set
		{
			m_LastCopyLoadSelected = value;
		}
	}

	public string LastFiredLocation
	{
		get
		{
			return m_strLastFiredLocation;
		}
		set
		{
			m_strLastFiredLocation = value;
		}
	}

	public cFirearm LastFirearm
	{
		get
		{
			return m_LastFirearm;
		}
		set
		{
			m_LastFirearm = value;
		}
	}

	public cGear LastFirearmAccessorySelected
	{
		get
		{
			return m_LastFirearmAccessorySelected;
		}
		set
		{
			m_LastFirearmAccessorySelected = value;
		}
	}

	public cFirearmBullet LastFirearmBullet
	{
		get
		{
			return m_LastFirearmBullet;
		}
		set
		{
			m_LastFirearmBullet = value;
		}
	}

	public cFirearmBullet LastFirearmBulletSelected
	{
		get
		{
			return m_LastFirearmBulletSelected;
		}
		set
		{
			m_LastFirearmBulletSelected = value;
		}
	}

	public cFirearm LastFirearmSelected
	{
		get
		{
			return m_LastFirearmSelected;
		}
		set
		{
			m_LastFirearmSelected = value;
		}
	}

	public cLoad LastLoad
	{
		get
		{
			return m_LastLoad;
		}
		set
		{
			m_LastLoad = value;
		}
	}

	public cBullet LastLoadDataBulletSelected
	{
		get
		{
			return m_LastLoadDataBulletSelected;
		}
		set
		{
			m_LastLoadDataBulletSelected = value;
		}
	}

	public cCaliber LastLoadDataCaliberSelected
	{
		get
		{
			return m_LastLoadDataCaliberSelected;
		}
		set
		{
			m_LastLoadDataCaliberSelected = value;
		}
	}

	public cPowder LastLoadDataPowderSelected
	{
		get
		{
			return m_LastLoadDataPowderSelected;
		}
		set
		{
			m_LastLoadDataPowderSelected = value;
		}
	}

	public cLoad LastLoadSelected
	{
		get
		{
			return m_LastLoadSelected;
		}
		set
		{
			m_LastLoadSelected = value;
		}
	}

	public string LastMainTabSelected
	{
		get
		{
			return m_strLastMainTabSelected;
		}
		set
		{
			m_strLastMainTabSelected = value;
		}
	}

	public cManufacturer LastManufacturerSelected
	{
		get
		{
			return m_LastManufacturerSelected;
		}
		set
		{
			m_LastManufacturerSelected = value;
		}
	}

	public cPowder LastPowder
	{
		get
		{
			return m_LastPowder;
		}
		set
		{
			m_LastPowder = value;
		}
	}

	public cPowder LastPowderSelected
	{
		get
		{
			return m_LastPowderSelected;
		}
		set
		{
			m_LastPowderSelected = value;
		}
	}

	public cPrimer LastPrimer
	{
		get
		{
			return m_LastPrimer;
		}
		set
		{
			m_LastPrimer = value;
		}
	}

	public cPrimer LastPrimerSelected
	{
		get
		{
			return m_LastPrimerSelected;
		}
		set
		{
			m_LastPrimerSelected = value;
		}
	}

	public string LastPurchaseSource
	{
		get
		{
			return m_strLastPurchaseSource;
		}
		set
		{
			m_strLastPurchaseSource = value;
		}
	}

	public string LastReduceStockReason
	{
		get
		{
			return m_strLastReduceStockReason;
		}
		set
		{
			m_strLastReduceStockReason = value;
		}
	}

	public cSupply.eSupplyTypes LastSupplyTypeSelected
	{
		get
		{
			return m_eLastSupplyTypeSelected;
		}
		set
		{
			m_eLastSupplyTypeSelected = value;
		}
	}

	public cTool LastTool
	{
		get
		{
			return m_LastTool;
		}
		set
		{
			m_LastTool = value;
		}
	}

	public cTool LastToolSelected
	{
		get
		{
			return m_LastToolSelected;
		}
		set
		{
			m_LastToolSelected = value;
		}
	}

	public cTransaction LastTransaction
	{
		get
		{
			return m_LastTransaction;
		}
		set
		{
			m_LastTransaction = value;
		}
	}

	public cTransaction LastTransactionSelected
	{
		get
		{
			return m_LastTransactionSelected;
		}
		set
		{
			m_LastTransactionSelected = value;
		}
	}

	public int FirearmDecimals
	{
		get
		{
			return m_nFirearmDecimals;
		}
		set
		{
			m_nFirearmDecimals = value;
		}
	}

	public cFirearm.eFireArmType LoadDataFirearmType
	{
		get
		{
			return m_LoadDataFirearmType;
		}
		set
		{
			m_LoadDataFirearmType = value;
		}
	}

	public int LoadDataSortColumn
	{
		get
		{
			return m_nLoadDataSortColumn;
		}
		set
		{
			m_nLoadDataSortColumn = value;
		}
	}

	public SortOrder LoadDataSortOrder
	{
		get
		{
			return m_LoadDataSortOrder;
		}
		set
		{
			m_LoadDataSortOrder = value;
		}
	}

	public Point MainFormLocation
	{
		get
		{
			return m_MainFormLocation;
		}
		set
		{
			m_MainFormLocation = value;
		}
	}

	public Size MainFormSize
	{
		get
		{
			return m_MainFormSize;
		}
		set
		{
			m_MainFormSize = value;
		}
	}

	public int ManufacturerSortColumn
	{
		get
		{
			return m_nManufacturerSortColumn;
		}
		set
		{
			m_nManufacturerSortColumn = value;
		}
	}

	public SortOrder ManufacturerSortOrder
	{
		get
		{
			return m_ManufacturerSortOrder;
		}
		set
		{
			m_ManufacturerSortOrder = value;
		}
	}

	public bool Maximized
	{
		get
		{
			return m_fMaximized;
		}
		set
		{
			m_fMaximized = value;
		}
	}

	public bool MetricAltitudes
	{
		get
		{
			return m_fMetricAltitudes;
		}
		set
		{
			m_fMetricAltitudes = value;
		}
	}

	public bool MetricBulletWeights
	{
		get
		{
			return m_fMetricBulletWeights;
		}
		set
		{
			m_fMetricBulletWeights = value;
		}
	}

	public bool MetricCanWeights
	{
		get
		{
			return m_fMetricCanWeights;
		}
		set
		{
			m_fMetricCanWeights = value;
		}
	}

	public bool MetricDimensions
	{
		get
		{
			return m_fMetricDimensions;
		}
		set
		{
			m_fMetricDimensions = value;
		}
	}

	public bool MetricFirearms
	{
		get
		{
			return m_fMetricFirearms;
		}
		set
		{
			m_fMetricFirearms = value;
		}
	}

	public bool MetricGroups
	{
		get
		{
			return m_fMetricGroups;
		}
		set
		{
			m_fMetricGroups = value;
		}
	}

	public bool MetricPowderWeights
	{
		get
		{
			return m_fMetricPowderWeights;
		}
		set
		{
			m_fMetricPowderWeights = value;
		}
	}

	public bool MetricPressures
	{
		get
		{
			return m_fMetricPressures;
		}
		set
		{
			m_fMetricPressures = value;
		}
	}

	public bool MetricRanges
	{
		get
		{
			return m_fMetricRanges;
		}
		set
		{
			m_fMetricRanges = value;
		}
	}

	public bool MetricShotWeights
	{
		get
		{
			return m_fMetricShotWeights;
		}
		set
		{
			m_fMetricShotWeights = value;
		}
	}

	public bool MetricTemperatures
	{
		get
		{
			return m_fMetricTemperatures;
		}
		set
		{
			m_fMetricTemperatures = value;
		}
	}

	public bool MetricVelocities
	{
		get
		{
			return m_fMetricVelocities;
		}
		set
		{
			m_fMetricVelocities = value;
		}
	}

	public int NextBatchID
	{
		get
		{
			return m_nNextBatchID;
		}
		set
		{
			m_nNextBatchID = value;
		}
	}

	public int PowderSortColumn
	{
		get
		{
			return m_nPowderSortColumn;
		}
		set
		{
			m_nPowderSortColumn = value;
		}
	}

	public SortOrder PowderSortOrder
	{
		get
		{
			return m_PowderSortOrder;
		}
		set
		{
			m_PowderSortOrder = value;
		}
	}

	public int PowderWeightDecimals
	{
		get
		{
			return m_nPowderWeightDecimals;
		}
		set
		{
			m_nPowderWeightDecimals = value;
		}
	}

	public int PrimerSortColumn
	{
		get
		{
			return m_nPrimerSortColumn;
		}
		set
		{
			m_nPrimerSortColumn = value;
		}
	}

	public SortOrder PrimerSortOrder
	{
		get
		{
			return m_PrimerSortOrder;
		}
		set
		{
			m_PrimerSortOrder = value;
		}
	}

	public int ReloadKeepDays
	{
		get
		{
			return m_nReloadKeepDays;
		}
		set
		{
			m_nReloadKeepDays = value;
		}
	}

	public string ShareFilePath
	{
		get
		{
			return m_strShareFilePath;
		}
		set
		{
			m_strShareFilePath = value;
		}
	}

	public Point ShoppingListPreviewLocation
	{
		get
		{
			return m_ShoppingListPreviewLocation;
		}
		set
		{
			m_ShoppingListPreviewLocation = value;
		}
	}

	public bool ShoppingListPreviewMaximized
	{
		get
		{
			return m_fShoppingListPreviewMaximized;
		}
		set
		{
			m_fShoppingListPreviewMaximized = value;
		}
	}

	public Size ShoppingListPreviewSize
	{
		get
		{
			return m_ShoppingListPreviewSize;
		}
		set
		{
			m_ShoppingListPreviewSize = value;
		}
	}

	public int ShotWeightDecimals
	{
		get
		{
			return m_nShotWeightDecimals;
		}
		set
		{
			m_nShotWeightDecimals = value;
		}
	}

	public bool ShowApexMarker
	{
		get
		{
			return m_fShowApexMarker;
		}
		set
		{
			m_fShowApexMarker = value;
		}
	}

	public bool ShowArchivedBatches
	{
		get
		{
			return m_fShowArchivedBatches;
		}
		set
		{
			m_fShowArchivedBatches = value;
		}
	}

	public bool ShowArchivedTransactions
	{
		get
		{
			return m_fShowArchivedTransactions;
		}
		set
		{
			m_fShowArchivedTransactions = value;
		}
	}

	public bool ShowDropChartRangeMarkers
	{
		get
		{
			return m_fShowDropChartRangeMarkers;
		}
		set
		{
			m_fShowDropChartRangeMarkers = value;
		}
	}

	public bool ShowBatchTransactions
	{
		get
		{
			return m_fShowBatchTransactions;
		}
		set
		{
			m_fShowBatchTransactions = value;
		}
	}

	public bool ShowGroundStrikeMarkers
	{
		get
		{
			return m_fShowGroundStrikeMarkers;
		}
		set
		{
			m_fShowGroundStrikeMarkers = value;
		}
	}

	public bool ShowTransonicMarkers
	{
		get
		{
			return m_fShowTransonicMarkers;
		}
		set
		{
			m_fShowTransonicMarkers = value;
		}
	}

	public bool ShowWindDriftRangeMarkers
	{
		get
		{
			return m_fShowWindDriftRangeMarkers;
		}
		set
		{
			m_fShowWindDriftRangeMarkers = value;
		}
	}

	public static cPreferences StaticPreferences
	{
		get
		{
			if (sm_StaticPreferences == null)
			{
				sm_StaticPreferences = new cPreferences();
				sm_StaticPreferences.Maximized = false;
				sm_StaticPreferences.MainFormLocation = new Point(0, 0);
				sm_StaticPreferences.MainFormSize = new Size(1024, 768);
				sm_StaticPreferences.BallisticsData = new cBallistics();
			}
			return sm_StaticPreferences;
		}
	}

	public bool SupplyPrintAll
	{
		get
		{
			return m_fSupplyPrintAll;
		}
		set
		{
			m_fSupplyPrintAll = value;
		}
	}

	public bool SupplyPrintBelowStock
	{
		get
		{
			return m_fSupplyPrintBelowStock;
		}
		set
		{
			m_fSupplyPrintBelowStock = value;
		}
	}

	public bool SupplyPrintChecked
	{
		get
		{
			return m_fSupplyPrintChecked;
		}
		set
		{
			m_fSupplyPrintChecked = value;
		}
	}

	public bool SupplyPrintNonZero
	{
		get
		{
			return m_fSupplyPrintNonZero;
		}
		set
		{
			m_fSupplyPrintNonZero = value;
		}
	}

	public Color TargetAimPointColor
	{
		get
		{
			return m_TargetAimPointColor;
		}
		set
		{
			m_TargetAimPointColor = value;
		}
	}

	public Color TargetExtremesColor
	{
		get
		{
			return m_TargetExtremesColor;
		}
		set
		{
			m_TargetExtremesColor = value;
		}
	}

	public string TargetFolder
	{
		get
		{
			return m_strTargetFolder;
		}
		set
		{
			m_strTargetFolder = value;
		}
	}

	public Color TargetGroupBoxColor
	{
		get
		{
			return m_TargetGroupBoxColor;
		}
		set
		{
			m_TargetGroupBoxColor = value;
		}
	}

	public Color TargetOffsetColor
	{
		get
		{
			return m_TargetOffsetColor;
		}
		set
		{
			m_TargetOffsetColor = value;
		}
	}

	public Point TargetPrintLocation
	{
		get
		{
			return m_TargetPrintLocation;
		}
		set
		{
			m_TargetPrintLocation = value;
		}
	}

	public bool TargetPrintMaximized
	{
		get
		{
			return m_fTargetPrintMaximized;
		}
		set
		{
			m_fTargetPrintMaximized = value;
		}
	}

	public Size TargetPrintSize
	{
		get
		{
			return m_TargetPrintSize;
		}
		set
		{
			m_TargetPrintSize = value;
		}
	}

	public Color TargetReticleColor
	{
		get
		{
			return m_TargetReticleColor;
		}
		set
		{
			m_TargetReticleColor = value;
		}
	}

	public Color TargetScaleBackcolor
	{
		get
		{
			return m_TargetScaleBackcolor;
		}
		set
		{
			m_TargetScaleBackcolor = value;
		}
	}

	public Color TargetScaleForecolor
	{
		get
		{
			return m_TargetScaleForecolor;
		}
		set
		{
			m_TargetScaleForecolor = value;
		}
	}

	public Color TargetShotColor
	{
		get
		{
			return m_TargetShotColor;
		}
		set
		{
			m_TargetShotColor = value;
		}
	}

	public Color TargetShotForecolor
	{
		get
		{
			return m_TargetShotForecolor;
		}
		set
		{
			m_TargetShotForecolor = value;
		}
	}

	public bool TargetShowAimPoint
	{
		get
		{
			return m_fTargetShowAimPoint;
		}
		set
		{
			m_fTargetShowAimPoint = value;
		}
	}

	public bool TargetShowBoxesSet
	{
		get
		{
			return m_fTargetShowBoxesSet;
		}
		set
		{
			m_fTargetShowBoxesSet = value;
		}
	}

	public bool TargetShowExtremes
	{
		get
		{
			return m_fTargetShowExtremes;
		}
		set
		{
			m_fTargetShowExtremes = value;
		}
	}

	public bool TargetShowGroupBox
	{
		get
		{
			return m_fTargetShowGroupBox;
		}
		set
		{
			m_fTargetShowGroupBox = value;
		}
	}

	public bool TargetShowOffset
	{
		get
		{
			return m_fTargetShowOffset;
		}
		set
		{
			m_fTargetShowOffset = value;
		}
	}

	public bool TargetShowScale
	{
		get
		{
			return m_fTargetShowScale;
		}
		set
		{
			m_fTargetShowScale = value;
		}
	}

	public bool TargetShowShotNum
	{
		get
		{
			return m_fTargetShowShotNum;
		}
		set
		{
			m_fTargetShowShotNum = value;
		}
	}

	public double TaxRate
	{
		get
		{
			return m_dTaxRate;
		}
		set
		{
			m_dTaxRate = value;
		}
	}

	public SortOrder ToolsSortOrder
	{
		get
		{
			return m_ToolsSortOrder;
		}
		set
		{
			m_ToolsSortOrder = value;
		}
	}

	public bool ToolsBooksFilter
	{
		get
		{
			return m_fToolsBooksFilter;
		}
		set
		{
			m_fToolsBooksFilter = value;
		}
	}

	public bool ToolsCasePrepFilter
	{
		get
		{
			return m_fToolsCasePrepFilter;
		}
		set
		{
			m_fToolsCasePrepFilter = value;
		}
	}

	public bool ToolsCastingFilter
	{
		get
		{
			return m_fToolsCastingFilter;
		}
		set
		{
			m_fToolsCastingFilter = value;
		}
	}

	public bool ToolsDiesFilter
	{
		get
		{
			return m_fToolsDiesFilter;
		}
		set
		{
			m_fToolsDiesFilter = value;
		}
	}

	public bool ToolsDieAccessoriesFilter
	{
		get
		{
			return m_fToolsDieAccessoriesFilter;
		}
		set
		{
			m_fToolsDieAccessoriesFilter = value;
		}
	}

	public bool ToolsGunsmithingFilter
	{
		get
		{
			return m_fToolsGunsmithingFilter;
		}
		set
		{
			m_fToolsGunsmithingFilter = value;
		}
	}

	public bool ToolsMeasurementToolsFilter
	{
		get
		{
			return m_fToolsMeasurementToolsFilter;
		}
		set
		{
			m_fToolsMeasurementToolsFilter = value;
		}
	}

	public bool ToolsOtherFilter
	{
		get
		{
			return m_fToolsOtherFilter;
		}
		set
		{
			m_fToolsOtherFilter = value;
		}
	}

	public bool ToolsPowderToolsFilter
	{
		get
		{
			return m_fToolsPowderToolsFilter;
		}
		set
		{
			m_fToolsPowderToolsFilter = value;
		}
	}

	public bool ToolsPressesFilter
	{
		get
		{
			return m_fToolsPressesFilter;
		}
		set
		{
			m_fToolsPressesFilter = value;
		}
	}

	public bool ToolsPressAccessoriesFilter
	{
		get
		{
			return m_fToolsPressAccessoriesFilter;
		}
		set
		{
			m_fToolsPressAccessoriesFilter = value;
		}
	}

	public int ToolsSortColumn
	{
		get
		{
			return m_nToolsSortColumn;
		}
		set
		{
			m_nToolsSortColumn = value;
		}
	}

	public bool ToolTips
	{
		get
		{
			return m_fToolTips;
		}
		set
		{
			m_fToolTips = value;
		}
	}

	public bool TrackInventory
	{
		get
		{
			return m_fTrackInventory;
		}
		set
		{
			m_fTrackInventory = value;
		}
	}

	public bool TrackReloads
	{
		get
		{
			return m_fTrackReloads;
		}
		set
		{
			m_fTrackReloads = value;
		}
	}

	public int TransactionSortColumn
	{
		get
		{
			return m_nTransactionSortColumn;
		}
		set
		{
			m_nTransactionSortColumn = value;
		}
	}

	public SortOrder TransactionSortOrder
	{
		get
		{
			return m_TransactionSortOrder;
		}
		set
		{
			m_TransactionSortOrder = value;
		}
	}

	public bool UseLastPurchase
	{
		get
		{
			return m_fUseLastPurchase;
		}
		set
		{
			m_fUseLastPurchase = value;
		}
	}

	public cPreferences()
	{
		string text = GetApplicationDataPath();
		BackupFolder = Path.Combine(text, "Backup");
		ShareFilePath = Path.Combine(text, "Share");
	}

	public static string GetApplicationDataPath()
	{
		string directory = Path.GetDirectoryName(Application.ExecutablePath);
		if (File.Exists(Path.Combine(directory, "InstalledDataMode")))
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Reloader's Workshop (Modified)", "Data");
		}
		return Path.Combine(directory, "Data");
	}

	public void Deserialize(BinaryFormatter Formatter, Stream Stream)
	{
		try
		{
			sm_StaticPreferences = (cPreferences)Formatter.Deserialize(Stream);
		}
		catch
		{
			sm_StaticPreferences = new cPreferences();
		}
		if (BallisticsData == null)
		{
			BallisticsData = new cBallistics();
		}
		sm_StaticPreferences.EnforceLocalFolders();
	}

	public void EnforceLocalFolders()
	{
		string text = GetApplicationDataPath();
		if (string.IsNullOrEmpty(m_strBackupFolder) || m_strBackupFolder.IndexOf("\\Users\\", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			m_strBackupFolder = Path.Combine(text, "Backup");
		}
		if (string.IsNullOrEmpty(m_strShareFilePath) || m_strShareFilePath.StartsWith(".") || m_strShareFilePath.IndexOf("\\Users\\", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			m_strShareFilePath = Path.Combine(text, "Share");
		}
		m_strDataFolder = text;
		m_strTempDataFolder = text;
		m_strOldDataFolder = text;
		try
		{
			Directory.CreateDirectory(m_strBackupFolder);
			Directory.CreateDirectory(m_strShareFilePath);
		}
		catch
		{
		}
	}

	public string FormatString(cDataFiles.eDataType eDataType, int nParmNum = 0)
	{
		string text = "{";
		text += $"{nParmNum}:F";
		switch (eDataType)
		{
		case cDataFiles.eDataType.BulletWeight:
			text += $"{m_nBulletWeightDecimals:G0}";
			break;
		case cDataFiles.eDataType.CanWeight:
			text += $"{m_nCanWeightDecimals:G0}";
			break;
		case cDataFiles.eDataType.Dimension:
			text += $"{m_nDimensionDecimals:G0}";
			break;
		case cDataFiles.eDataType.GroupSize:
			text += $"{m_nGroupDecimals:G0}";
			break;
		case cDataFiles.eDataType.PowderWeight:
			text += $"{m_nPowderWeightDecimals:G0}";
			break;
		}
		return text + "}";
	}

	public cColumn GetColumn(eApplicationListView eListView, string strName)
	{
		foreach (cColumn column in m_ColumnList)
		{
			if (column.ListView == eListView && column.Name == strName)
			{
				return column;
			}
		}
		return null;
	}

	public int GetColumnIndex(eApplicationListView eListView, string strName)
	{
		foreach (cColumn column in m_ColumnList)
		{
			if (column.ListView == eListView && column.Name == strName)
			{
				return column.DisplayIndex;
			}
		}
		return -1;
	}

	public int GetColumnWidth(eApplicationListView eListView, string strName)
	{
		foreach (cColumn column in m_ColumnList)
		{
			if (column.ListView == eListView && column.Name == strName)
			{
				return column.Width;
			}
		}
		return 0;
	}

	public static void Reset()
	{
		sm_StaticPreferences = new cPreferences();
		sm_StaticPreferences.Dev = false;
		sm_StaticPreferences.LastMainTabSelected = "ManufacturersTab";
	}

	public void Serialize(BinaryFormatter Formatter, Stream Stream)
	{
		try
		{
			Formatter.Serialize(Stream, this);
		}
		catch
		{
		}
	}

	public void SetColumnIndex(eApplicationListView eApplicationListView, string strHeaderName, int nDisplayIndex)
	{
		bool flag = false;
		foreach (cColumn column in m_ColumnList)
		{
			if (column.ListView == eApplicationListView)
			{
				if (column.Name == strHeaderName)
				{
					column.DisplayIndex = nDisplayIndex;
					flag = true;
				}
				else if (column.DisplayIndex == nDisplayIndex)
				{
					column.DisplayIndex++;
				}
			}
		}
		if (!flag)
		{
			cColumn cColumn2 = new cColumn();
			cColumn2.ListView = eApplicationListView;
			cColumn2.Name = strHeaderName;
			cColumn2.DisplayIndex = nDisplayIndex;
			m_ColumnList.Add(cColumn2);
		}
	}

	public void SetColumnWidth(eApplicationListView eApplicationListView, string strHeaderName, int nWidth)
	{
		foreach (cColumn column in m_ColumnList)
		{
			if (column.ListView == eApplicationListView && column.Name == strHeaderName)
			{
				column.Width = nWidth;
				return;
			}
		}
		cColumn cColumn2 = new cColumn();
		cColumn2.ListView = eApplicationListView;
		cColumn2.Name = strHeaderName;
		cColumn2.Width = nWidth;
		m_ColumnList.Add(cColumn2);
	}

	public void Export(cRWXMLDocument XMLDocument, XmlElement XMLParentElement)
	{
		XmlElement xmlElement = XMLDocument.CreateElement("Preferences");
		XMLParentElement.AppendChild(xmlElement);
		XMLDocument.CreateElement("MetricBulletWeights", m_fMetricBulletWeights, xmlElement);
		XMLDocument.CreateElement("MetricCanWeights", m_fMetricCanWeights, xmlElement);
		XMLDocument.CreateElement("MetricDimensions", m_fMetricDimensions, xmlElement);
		XMLDocument.CreateElement("MetricFirearms", m_fMetricFirearms, xmlElement);
		XMLDocument.CreateElement("MetricGroups", m_fMetricGroups, xmlElement);
		XMLDocument.CreateElement("MetricPowderWeights", m_fMetricPowderWeights, xmlElement);
		XMLDocument.CreateElement("MetricRanges", m_fMetricRanges, xmlElement);
		XMLDocument.CreateElement("MetricShotWeights", m_fMetricShotWeights, xmlElement);
		XMLDocument.CreateElement("MetricVelocities", m_fMetricVelocities, xmlElement);
		XMLDocument.CreateElement("TrackInventory", m_fTrackInventory, xmlElement);
		XMLDocument.CreateElement("strCurrency", m_strCurrency, xmlElement);
		XMLDocument.CreateElement("TrackReloads", m_fTrackReloads, xmlElement);
		XMLDocument.CreateElement("UseLastPurchase", m_fUseLastPurchase, xmlElement);
		XMLDocument.CreateElement("IncludeTaxShipping", m_fIncludeTaxShipping, xmlElement);
		XMLDocument.CreateElement("TaxRate", m_dTaxRate, xmlElement);
		XMLDocument.CreateElement("IgnoreBrassCost", m_fIgnoreBrassCost, xmlElement);
		XMLDocument.CreateElement("MetricAltitudes", m_fMetricAltitudes, xmlElement);
		XMLDocument.CreateElement("MetricPressures", m_fMetricPressures, xmlElement);
		XMLDocument.CreateElement("MetricTemperatures", m_fMetricTemperatures, xmlElement);
		XMLDocument.CreateElement("BulletWeightDecimals", m_nBulletWeightDecimals, xmlElement);
		XMLDocument.CreateElement("CanWeightDecimals", m_nCanWeightDecimals, xmlElement);
		XMLDocument.CreateElement("DimensionDecimals", m_nDimensionDecimals, xmlElement);
		XMLDocument.CreateElement("FirearmDecimals", m_nFirearmDecimals, xmlElement);
		XMLDocument.CreateElement("GroupDecimals", m_nGroupDecimals, xmlElement);
		XMLDocument.CreateElement("PowderWeightDecimals", m_nPowderWeightDecimals, xmlElement);
		XMLDocument.CreateElement("ShotWeightDecimals", m_nShotWeightDecimals, xmlElement);
		XMLDocument.CreateElement("Maximized", m_fMaximized, xmlElement);
		XMLDocument.CreateElement("MainFormLocation", m_MainFormLocation, xmlElement);
		XMLDocument.CreateElement("MainFormSize", m_MainFormSize, xmlElement);
		XMLDocument.CreateElement("LastMainTabSelected", m_strLastMainTabSelected, xmlElement);
		XMLDocument.CreateElement("AmmoNonZeroFilter", m_fAmmoNonZeroFilter, xmlElement);
		XMLDocument.CreateElement("AmmoMinStockFilter", m_fAmmoMinStockFilter, xmlElement);
		XMLDocument.CreateElement("AmmoFactoryFilter", m_fAmmoFactoryFilter, xmlElement);
		XMLDocument.CreateElement("AmmoFactoryReloadFilter", m_fAmmoFactoryReloadFilter, xmlElement);
		XMLDocument.CreateElement("AmmoMyReloadFilter", m_fAmmoMyReloadFilter, xmlElement);
		XMLDocument.CreateElement("AmmoSortColumn", m_nAmmoSortColumn, xmlElement);
		XMLDocument.CreateElement("AmmoSortOrder", m_AmmoSortOrder, xmlElement);
		XMLDocument.CreateElement("ReloadKeepDays", m_nReloadKeepDays, xmlElement);
		XMLDocument.CreateElement("KeepZeroAmmoIndefinitely", m_fKeepZeroAmmoIndefinitely, xmlElement);
		XMLDocument.CreateElement("ShowArchivedAmmo", m_fShowArchivedAmmo, xmlElement);
		XMLDocument.CreateElement("ShowArchivedLoads", m_fShowArchivedLoads, xmlElement);
		XMLDocument.CreateElement("UseShortNames", m_fUseShortNames, xmlElement);
		XMLDocument.CreateElement("BackupOK", m_fBackupOK, xmlElement);
		XMLDocument.CreateElement("AutoBackup", m_fAutoBackup, xmlElement);
		XMLDocument.CreateElement("BackupFolder", m_strBackupFolder, xmlElement);
		XMLDocument.CreateElement("AutoSaveTime", m_nAutoSaveTime, xmlElement);
		XMLDocument.CreateElement("BackupKeepDays", m_nBackupKeepDays, xmlElement);
		XMLDocument.CreateElement("ShowApexMarker", m_fShowApexMarker, xmlElement);
		XMLDocument.CreateElement("ShowDropChartRangeMarkers", m_fShowDropChartRangeMarkers, xmlElement);
		XMLDocument.CreateElement("ShowGroundStrikeMarkers", m_fShowGroundStrikeMarkers, xmlElement);
		XMLDocument.CreateElement("ShowTransonicMarkers", m_fShowTransonicMarkers, xmlElement);
		XMLDocument.CreateElement("ShowWindDriftRangeMarkers", m_fShowWindDriftRangeMarkers, xmlElement);
		XMLDocument.CreateElement("BallisticsUseSF", m_fBallisticsUseSF, xmlElement);
		XMLDocument.CreateElement("BatchLoadSortColumn", m_nBatchLoadSortColumn, xmlElement);
		XMLDocument.CreateElement("BatchLoadSortOrder", m_BatchLoadSortOrder, xmlElement);
		XMLDocument.CreateElement("BatchPrintPaper", m_nBatchPrintPaper, xmlElement);
		XMLDocument.CreateElement("BatchPrintStartLabel", m_nBatchPrintStartLabel, xmlElement);
		XMLDocument.CreateElement("BulletCaliberSortColumn", m_nBulletCaliberSortColumn, xmlElement);
		XMLDocument.CreateElement("BulletCaliberSortOrder", m_BulletCaliberSortOrder, xmlElement);
		XMLDocument.CreateElement("BulletSortColumn", m_nBulletSortColumn, xmlElement);
		XMLDocument.CreateElement("BulletSortOrder", m_BulletSortOrder, xmlElement);
		XMLDocument.CreateElement("CaliberSortColumn", m_nCaliberSortColumn, xmlElement);
		XMLDocument.CreateElement("CaliberSortOrder", m_CaliberSortOrder, xmlElement);
		XMLDocument.CreateElement("CaseSortColumn", m_nCaseSortColumn, xmlElement);
		XMLDocument.CreateElement("CaseSortOrder", m_CaseSortOrder, xmlElement);
		XMLDocument.CreateElement("ChargeSortColumn", m_nChargeSortColumn, xmlElement);
		XMLDocument.CreateElement("ChargeSortOrder", m_ChargeSortOrder, xmlElement);
		XMLDocument.CreateElement("ChargeTestSortColumn", m_nChargeTestSortColumn, xmlElement);
		XMLDocument.CreateElement("ChargeTestSortOrder", m_ChargeTestSortOrder, xmlElement);
		XMLDocument.CreateElement("ConversionDecimals", m_nConversionDecimals, xmlElement);
		XMLDocument.CreateElement("CopyChargeSortColumn", m_nCopyChargeSortColumn, xmlElement);
		XMLDocument.CreateElement("CopyChargeSortOrder", m_CopyChargeSortOrder, xmlElement);
		XMLDocument.CreateElement("AutoCheck", m_fAutoCheck, xmlElement);
		XMLDocument.CreateElement("AutoCheckNonZero", m_fAutoCheckNonZero, xmlElement);
		XMLDocument.CreateElement("ToolTips", m_fToolTips, xmlElement);
		XMLDocument.CreateElement("ShowArchivedBatches", m_fShowArchivedBatches, xmlElement);
		XMLDocument.CreateElement("EvaluationSortColumn", m_nEvaluationSortColumn, xmlElement);
		XMLDocument.CreateElement("EvaluationSortOrder", m_EvaluationSortOrder, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryBipodFilter", m_fFirearmAccessoryBipodFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryFurnitureFilter", m_fFirearmAccessoryFurnitureFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryLaserFilter", m_fFirearmAccessoryLaserFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryLightFilter", m_fFirearmAccessoryLightFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryMagnifierFilter", m_fFirearmAccessoryMagnifierFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryOtherFilter", m_fFirearmAccessoryOtherFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryPartsFilter", m_fFirearmAccessoryPartsFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryRedDotFilter", m_fFirearmAccessoryRedDotFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryScopeFilter", m_fFirearmAccessoryScopeFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryMagazineFilter", m_fFirearmAccessoryMagazineFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessorySuppressorFilter", m_fFirearmAccessorySuppressorFilter, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryShowAll", m_fFirearmAccessoryShowAll, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryShowGroups", m_fFirearmAccessoryShowGroups, xmlElement);
		XMLDocument.CreateElement("FirearmAccessoryTriggerFilter", m_fFirearmAccessoryTriggerFilter, xmlElement);
		XMLDocument.CreateElement("FirearmBulletSortColumn", m_nFirearmBulletSortColumn, xmlElement);
		XMLDocument.CreateElement("FirearmBulletSortOrder", m_FirearmBulletSortOrder, xmlElement);
		XMLDocument.CreateElement("FirearmImagePath", m_strFirearmImagePath, xmlElement);
		XMLDocument.CreateElement("FirearmPrintAll", m_fFirearmPrintAll, xmlElement);
		XMLDocument.CreateElement("FirearmPrintDetail", m_fFirearmPrintDetail, xmlElement);
		XMLDocument.CreateElement("FirearmPrintSpecs", m_fFirearmPrintSpecs, xmlElement);
		XMLDocument.CreateElement("FirearmSortColumn", m_nFirearmSortColumn, xmlElement);
		XMLDocument.CreateElement("FirearmSortOrder", m_FirearmSortOrder, xmlElement);
		XMLDocument.CreateElement("HideUncheckedCalibers", m_fHideUncheckedCalibers, xmlElement);
		XMLDocument.CreateElement("HideUncheckedSupplies", m_fHideUncheckedSupplies, xmlElement);
		XMLDocument.CreateElement("LastActivityType", m_eLastActivityType, xmlElement);
		XMLDocument.CreateElement("LastPurchaseSource", m_strLastPurchaseSource, xmlElement);
		XMLDocument.CreateElement("LastAddStockReason", m_strLastAddStockReason, xmlElement);
		XMLDocument.CreateElement("LastReduceStockReason", m_strLastReduceStockReason, xmlElement);
		XMLDocument.CreateElement("LastFiredLocation", m_strLastFiredLocation, xmlElement);
		XMLDocument.CreateElement("ShowBatchTransactions", m_fShowBatchTransactions, xmlElement);
		XMLDocument.CreateElement("ShowArchivedTransactions", m_fShowArchivedTransactions, xmlElement);
		XMLDocument.CreateElement("Currency", m_strCurrency, xmlElement);
		XMLDocument.CreateElement("TrackReloads", m_fTrackReloads, xmlElement);
		XMLDocument.CreateElement("UseLastPurchase", m_fUseLastPurchase, xmlElement);
		XMLDocument.CreateElement("IncludeTaxShipping", m_fIncludeTaxShipping, xmlElement);
		XMLDocument.CreateElement("TaxRate", m_dTaxRate, xmlElement);
		XMLDocument.CreateElement("IgnoreBrassCost", m_fIgnoreBrassCost, xmlElement);
		XMLDocument.CreateElement("LoadDataSortColumn", m_nLoadDataSortColumn, xmlElement);
		XMLDocument.CreateElement("LoadDataSortOrder", m_LoadDataSortOrder, xmlElement);
		XMLDocument.CreateElement("ManufacturerSortColumn", m_nManufacturerSortColumn, xmlElement);
		XMLDocument.CreateElement("ManufacturerSortOrder", m_ManufacturerSortOrder, xmlElement);
		XMLDocument.CreateElement("PowderSortColumn", m_nPowderSortColumn, xmlElement);
		XMLDocument.CreateElement("PowderSortOrder", m_PowderSortOrder, xmlElement);
		XMLDocument.CreateElement("PrimerSortColumn", m_nPrimerSortColumn, xmlElement);
		XMLDocument.CreateElement("PrimerSortOrder", m_PrimerSortOrder, xmlElement);
		XMLDocument.CreateElement("LastSupplyTypeSelected", m_eLastSupplyTypeSelected, xmlElement);
		XMLDocument.CreateElement("SupplyPrintAll", m_fSupplyPrintAll, xmlElement);
		XMLDocument.CreateElement("SupplyPrintChecked", m_fSupplyPrintChecked, xmlElement);
		XMLDocument.CreateElement("SupplyPrintNonZero", m_fSupplyPrintNonZero, xmlElement);
		XMLDocument.CreateElement("SupplyPrintBelowStock", m_fSupplyPrintBelowStock, xmlElement);
		XMLDocument.CreateElement("TargetAimPointColor", m_TargetAimPointColor, xmlElement);
		XMLDocument.CreateElement("TargetExtremesColor", m_TargetExtremesColor, xmlElement);
		XMLDocument.CreateElement("TargetGroupBoxColor", m_TargetGroupBoxColor, xmlElement);
		XMLDocument.CreateElement("TargetOffsetColor", m_TargetOffsetColor, xmlElement);
		XMLDocument.CreateElement("TargetReticleColor", m_TargetReticleColor, xmlElement);
		XMLDocument.CreateElement("TargetScaleBackcolor", m_TargetScaleBackcolor, xmlElement);
		XMLDocument.CreateElement("TargetScaleForecolor", m_TargetScaleForecolor, xmlElement);
		XMLDocument.CreateElement("TargetShotColor", m_TargetShotColor, xmlElement);
		XMLDocument.CreateElement("TargetShotForecolor", m_TargetShotForecolor, xmlElement);
		XMLDocument.CreateElement("TargetShowBoxesSet", m_fTargetShowBoxesSet, xmlElement);
		XMLDocument.CreateElement("TargetShowAimPoint", m_fTargetShowAimPoint, xmlElement);
		XMLDocument.CreateElement("TargetShowExtremes", m_fTargetShowExtremes, xmlElement);
		XMLDocument.CreateElement("TargetShowGroupBox", m_fTargetShowGroupBox, xmlElement);
		XMLDocument.CreateElement("TargetShowOffset", m_fTargetShowOffset, xmlElement);
		XMLDocument.CreateElement("TargetShowScale", m_fTargetShowScale, xmlElement);
		XMLDocument.CreateElement("TargetShowShotNum", m_fTargetShowShotNum, xmlElement);
		XMLDocument.CreateElement("TransactionSortColumn", m_nTransactionSortColumn, xmlElement);
		XMLDocument.CreateElement("TransactionSortOrder", m_TransactionSortOrder, xmlElement);
	}

	public bool Import(cRWXMLDocument XMLDocument, XmlNode XMLThisNode, bool fCountOnly = false)
	{
		for (XmlNode xmlNode = XMLThisNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			switch (xmlNode.Name)
			{
			case "MetricBulletWeights":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricBulletWeights);
				}
				break;
			case "MetricCanWeights":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricCanWeights);
				}
				break;
			case "MetricDimensions":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricDimensions);
				}
				break;
			case "MetricFirearms":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricFirearms);
				}
				break;
			case "MetricGroups":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricGroups);
				}
				break;
			case "MetricPowderWeights":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricPowderWeights);
				}
				break;
			case "MetricRanges":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricRanges);
				}
				break;
			case "MetricShotWeights":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricShotWeights);
				}
				break;
			case "MetricVelocities":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricVelocities);
				}
				break;
			case "TrackInventory":
			{
				bool fBool = false;
				XMLDocument.Import(xmlNode, out fBool);
				XMLDocument.TrackInventory = fBool;
				if (!fCountOnly)
				{
					m_fTrackInventory = fBool;
				}
				break;
			}
			case "Currency":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_strCurrency);
				}
				break;
			case "TrackReloads":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fTrackReloads);
				}
				break;
			case "ReloadKeepDays":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nReloadKeepDays);
				}
				break;
			case "KeepZeroAmmoIndefinitely":
				if (!fCountOnly)
					XMLDocument.Import(xmlNode, out m_fKeepZeroAmmoIndefinitely);
				break;
			case "ShowArchivedAmmo":
				if (!fCountOnly)
					XMLDocument.Import(xmlNode, out m_fShowArchivedAmmo);
				break;
			case "ShowArchivedLoads":
				if (!fCountOnly)
					XMLDocument.Import(xmlNode, out m_fShowArchivedLoads);
				break;
			case "UseShortNames":
				if (!fCountOnly)
					XMLDocument.Import(xmlNode, out m_fUseShortNames);
				break;
			case "UseLastPurchase":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fUseLastPurchase);
				}
				break;
			case "IncludeTaxShipping":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fIncludeTaxShipping);
				}
				break;
			case "IgnoreBrassCost":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fIgnoreBrassCost);
				}
				break;
			case "TaxRate":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_dTaxRate);
				}
				break;
			case "MetricAltitudes":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricAltitudes);
				}
				break;
			case "MetricPressures":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricPressures);
				}
				break;
			case "MetricTemperatures":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMetricTemperatures);
				}
				break;
			case "BulletWeightDecimals":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nBulletWeightDecimals);
				}
				break;
			case "CanWeightDecimals":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nCanWeightDecimals);
				}
				break;
			case "DimensionDecimals":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nDimensionDecimals);
				}
				break;
			case "FirearmDecimals":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nFirearmDecimals);
				}
				break;
			case "GroupDecimals":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nGroupDecimals);
				}
				break;
			case "PowderWeightDecimals":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nPowderWeightDecimals);
				}
				break;
			case "ShotWeightDecimals":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nShotWeightDecimals);
				}
				break;
			case "Maximized":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fMaximized);
				}
				break;
			case "MainFormLocation":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_MainFormLocation);
				}
				break;
			case "MainFormSize":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_MainFormSize);
				}
				break;
			case "LastMainTabSelected":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_strLastMainTabSelected);
				}
				break;
			case "AmmoPrintAll":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fAmmoPrintAll);
				}
				break;
			case "AmmoPrintChecked":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fAmmoPrintChecked);
				}
				break;
			case "AmmoPrintNonZero":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fAmmoNonZeroFilter);
				}
				break;
			case "AmmoMinStockFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fAmmoMinStockFilter);
				}
				break;
			case "AmmoFactoryFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fAmmoFactoryFilter);
				}
				break;
			case "AmmoFactoryReloadFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fAmmoFactoryReloadFilter);
				}
				break;
			case "AmmoMyReloadFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fAmmoFactoryReloadFilter);
				}
				break;
			case "AmmoSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nAmmoSortColumn);
				}
				break;
			case "AmmoSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_AmmoSortOrder);
				}
				break;
			case "BackupOK":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fBackupOK);
				}
				break;
			case "AutoBackup":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fAutoBackup);
				}
				break;
			case "BackupFolder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_strBackupFolder);
				}
				break;
			case "AutoSaveTime":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nAutoSaveTime);
				}
				break;
			case "BackupKeepDays":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nBackupKeepDays);
				}
				break;
			case "ShowApexMarker":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fShowApexMarker);
				}
				break;
			case "ShowDropChartRangeMarkers":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fShowDropChartRangeMarkers);
				}
				break;
			case "ShowGroundStrikeMarkers":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fShowGroundStrikeMarkers);
				}
				break;
			case "ShowTransonicMarkers":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fShowTransonicMarkers);
				}
				break;
			case "ShowWindDriftRangeMarkers":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fShowWindDriftRangeMarkers);
				}
				break;
			case "BallisticsUseSF":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fBallisticsUseSF);
				}
				break;
			case "BatchLoadSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nBatchLoadSortColumn);
				}
				break;
			case "BatchLoadSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_BatchLoadSortOrder);
				}
				break;
			case "BatchPrintPaper":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nBatchPrintPaper);
				}
				break;
			case "BatchPrintStartLabel":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nBatchPrintStartLabel);
				}
				break;
			case "BulletCaliberSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nBulletCaliberSortColumn);
				}
				break;
			case "BulletCaliberSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_BulletCaliberSortOrder);
				}
				break;
			case "BulletSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nBulletSortColumn);
				}
				break;
			case "BulletSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_BulletSortOrder);
				}
				break;
			case "CaliberSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nCaliberSortColumn);
				}
				break;
			case "CaliberSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_CaliberSortOrder);
				}
				break;
			case "CaseSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nCaseSortColumn);
				}
				break;
			case "CaseSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_CaseSortOrder);
				}
				break;
			case "ChargeSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nChargeSortColumn);
				}
				break;
			case "ChargeSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_ChargeSortOrder);
				}
				break;
			case "ChargeTestSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nChargeTestSortColumn);
				}
				break;
			case "ChargeTestSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_ChargeTestSortOrder);
				}
				break;
			case "ConversionDecimals":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nConversionDecimals);
				}
				break;
			case "CopyChargeSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nCopyChargeSortColumn);
				}
				break;
			case "CopyChargeSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_CopyChargeSortOrder);
				}
				break;
			case "AutoCheck":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fAutoCheck);
				}
				break;
			case "AutoCheckNonZero":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fAutoCheckNonZero);
				}
				break;
			case "ToolTips":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fToolTips);
				}
				break;
			case "ShowArchivedBatches":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fShowArchivedBatches);
				}
				break;
			case "EvaluationSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nEvaluationSortColumn);
				}
				break;
			case "EvaluationSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_EvaluationSortOrder);
				}
				break;
			case "FirearmAccessoryBipodFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryBipodFilter);
				}
				break;
			case "FirearmAccessoryFurnitureFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryFurnitureFilter);
				}
				break;
			case "FirearmAccessoryLaserFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryLaserFilter);
				}
				break;
			case "FirearmAccessoryLightFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryLightFilter);
				}
				break;
			case "FirearmAccessoryMagnifierFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryMagnifierFilter);
				}
				break;
			case "FirearmAccessoryOtherFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryOtherFilter);
				}
				break;
			case "FirearmAccessoryPartsFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryPartsFilter);
				}
				break;
			case "FirearmAccessoryRedDotFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryRedDotFilter);
				}
				break;
			case "FirearmAccessoryScopeFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryScopeFilter);
				}
				break;
			case "FirearmAccessoryMagazineFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryMagazineFilter);
				}
				break;
			case "FirearmAccessorySuppressorFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessorySuppressorFilter);
				}
				break;
			case "FirearmAccessoryShowAll":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryShowAll);
				}
				break;
			case "FirearmAccessoryShowGroups":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryShowGroups);
				}
				break;
			case "FirearmAccessoryTriggerFilter":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmAccessoryTriggerFilter);
				}
				break;
			case "FirearmBulletSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nFirearmBulletSortColumn);
				}
				break;
			case "FirearmBulletSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_FirearmBulletSortOrder);
				}
				break;
			case "FirearmImagePath":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_strFirearmImagePath);
				}
				break;
			case "FirearmPrintAll":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmPrintAll);
				}
				break;
			case "FirearmPrintDetail":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmPrintDetail);
				}
				break;
			case "FirearmPrintSpecs":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fFirearmPrintSpecs);
				}
				break;
			case "FirearmSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nFirearmSortColumn);
				}
				break;
			case "FirearmSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_FirearmSortOrder);
				}
				break;
			case "HideUncheckedCalibers":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fHideUncheckedCalibers);
				}
				break;
			case "HideUncheckedSupplies":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fHideUncheckedSupplies);
				}
				break;
			case "LastActivityType":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_eLastActivityType);
				}
				break;
			case "LastPurchaseSource":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_strLastPurchaseSource);
				}
				break;
			case "LastAddStockReason":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_strLastAddStockReason);
				}
				break;
			case "LastReduceStockReason":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_strLastReduceStockReason);
				}
				break;
			case "LastFiredLocation":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_strLastFiredLocation);
				}
				break;
			case "ShowBatchTransactions":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fShowBatchTransactions);
				}
				break;
			case "ShowArchivedTransactions":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fShowArchivedTransactions);
				}
				break;
			case "LoadDataSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nLoadDataSortColumn);
				}
				break;
			case "LoadDataSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_LoadDataSortOrder);
				}
				break;
			case "ManufacturerSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nManufacturerSortColumn);
				}
				break;
			case "ManufacturerSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_ManufacturerSortOrder);
				}
				break;
			case "PowderSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nPowderSortColumn);
				}
				break;
			case "PowderSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_PowderSortOrder);
				}
				break;
			case "PrimerSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nPrimerSortColumn);
				}
				break;
			case "PrimerSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_PrimerSortOrder);
				}
				break;
			case "LastSupplyTypeSelected":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_eLastSupplyTypeSelected);
				}
				break;
			case "SupplyPrintAll":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fSupplyPrintAll);
				}
				break;
			case "SupplyPrintChecked":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fSupplyPrintChecked);
				}
				break;
			case "SupplyPrintNonZero":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fSupplyPrintNonZero);
				}
				break;
			case "SupplyPrintBelowStock":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fSupplyPrintBelowStock);
				}
				break;
			case "TargetAimPointColor":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_TargetAimPointColor);
				}
				break;
			case "TargetExtremesColor":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_TargetExtremesColor);
				}
				break;
			case "TargetGroupBoxColor":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_TargetGroupBoxColor);
				}
				break;
			case "TargetOffsetColor":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_TargetOffsetColor);
				}
				break;
			case "TargetReticleColor":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_TargetReticleColor);
				}
				break;
			case "TargetScaleBackcolor":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_TargetScaleBackcolor);
				}
				break;
			case "TargetScaleForecolor":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_TargetScaleForecolor);
				}
				break;
			case "TargetShotColor":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_TargetShotColor);
				}
				break;
			case "TargetShotForecolor":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_TargetShotForecolor);
				}
				break;
			case "TargetShowBoxesSet":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fTargetShowBoxesSet);
				}
				break;
			case "TargetShowAimPoint":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fTargetShowAimPoint);
				}
				break;
			case "TargetShowExtremes":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fTargetShowExtremes);
				}
				break;
			case "TargetShowGroupBox":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fTargetShowGroupBox);
				}
				break;
			case "TargetShowOffset":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fTargetShowOffset);
				}
				break;
			case "TargetShowScale":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fTargetShowScale);
				}
				break;
			case "TargetShowShotNum":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_fTargetShowShotNum);
				}
				break;
			case "TransactionSortColumn":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_nTransactionSortColumn);
				}
				break;
			case "TransactionSortOrder":
				if (!fCountOnly)
				{
					XMLDocument.Import(xmlNode, out m_TransactionSortOrder);
				}
				break;
			}
		}
		return true;
	}
}
