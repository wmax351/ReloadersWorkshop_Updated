using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Controls;

namespace ReloadersWorkShop;

public class cFirearmForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of Firearm.";

	private const string cm_strManufacturerToolTip = "Manufacturer of this firearm.";

	private const string cm_strModelToolTip = "Manufacturer's model number for this firearm.";

	private const string cm_strSerialNumberToolTip = "Serial #, or ID, of this firearm.";

	private const string cm_strDescriptionToolTip = "A brief description of this firearm.";

	private const string cm_strPurchaseDateToolTip = "The date you purchsed or acquired this firearm.";

	private const string cm_strPriceToolTip = "The amount you paid for this firearm.";

	private const string cm_strCaliberToolTip = "Select a cartridge to add to this firearm's usable cartridge list.";

	private const string cm_strCaliberListToolTip = "List of usable cartridges for this firearm.";

	private const string cm_strBarrelLengthToolTip = "The length of this firearm's barrel.";

	private const string cm_strTwistToolTip = "The twist rate of the rifling in this firearm's barrel.";

	private const string cm_strZeroRangeToolTip = "The range at which this firearm's sights have been zeroed.";

	private const string cm_strSightHeightToolTip = "The height of the sight above the bore.";

	private const string cm_strScopedToolTip = "Check if this firearm has a scope.";

	private const string cm_strScopeClickToolTip = "The distance, in MOA or Mils, that each click of the scope turrets will move the impact point.";

	private const string cm_strHeadSpaceToolTip = "The headspace to which ammo for this firearm should be sized.";

	private const string cm_strNeckToolTip = "The neck size to which ammo for this firearm should be sized.";

	private const string cm_strHeadToolTip = "The distance that this firearm's sights are above the muzzle.";

	private const string cm_strBulletListToolTip = "List of bullets for which you have specific COAL or CBTO (Cartridge Base To Ogive) data.";

	private const string cm_strAddBulletButtonToolTip = "Click to add new bullet specific data for this firearm.";

	private const string cm_strRemoveBulletButtonToolTip = "Click to remove bullet specific data from the list.";

	private const string cm_strEditBulletButtonToolTip = "Click to edit the selected bullet specific data.";

	private bool m_fInitialized;

	private bool m_fChanged;

	private cFirearm m_Firearm;

	private cDataFiles m_DataFiles;

	private bool m_fViewOnly;

	private cFirearmBulletListView m_BulletListView;

	private ToolTip m_FirearmTypeToolTip = new ToolTip();

	private ToolTip m_ManufacturerToolTip = new ToolTip();

	private ToolTip m_PurchaseDateToolTip = new ToolTip();

	private ToolTip m_CaliberListToolTip = new ToolTip();

	private ToolTip m_CaliberToolTip = new ToolTip();

	private ToolTip m_ScopedToolTip = new ToolTip();

	private ToolTip m_TurretTypeToolTip = new ToolTip();

	private ToolTip m_BulletListToolTip = new ToolTip();

	private ToolTip m_AddBulletButtonToolTip = new ToolTip();

	private ToolTip m_RemoveBulletButtonToolTip = new ToolTip();

	private ToolTip m_EditBulletButtonToolTip = new ToolTip();

	private ToolTip m_FirearmOKButtonToolTip = new ToolTip();

	private ToolTip m_FirearmCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private Button OKButton;

	private Button FirearmCancelButton;

	private ComboBox ManufacturerCombo;

	private ComboBox CaliberCombo;

	private GroupBox groupBox1;

	private GroupBox groupBox2;

	private GroupBox CartridgeSpecsGroupBox;

	private Button RemoveBulletButton;

	private Button EditBulletButton;

	private Button AddBulletButton;

	private cDoubleValueTextBox SightHeightTextBox;

	private cDoubleValueTextBox ScopeClickTextBox;

	private cDoubleValueTextBox TwistTextBox;

	private cDoubleValueTextBox BarrelLengthTextBox;

	private cIntegerValueTextBox ZeroRangeTextBox;

	private cDoubleValueTextBox NeckTextBox;

	private cDoubleValueTextBox HeadSpaceTextBox;

	private cFirearmTypeCombo FirearmTypeCombo;

	private Label ZeroRangeDistancelabel;

	private cTextBox SerialNumberTextBox;

	private cTextBox ModelTextBox;

	private CheckBox ScopedCheckBox;

	private Label BarrelMeasurementLabel;

	private Label TwistMeasurementLabel;

	private Label HeadspaceMeasurementLabel;

	private Label NeckSizeMeasurementLabel;

	private Label SightHeightMeasurementLabel;

	private Button FirearmDetailsButton;

	private ListBox CaliberListBox;

	private GroupBox UsableCartridgeGroup;

	private Button RemoveCartridgeButton;

	private Button AddCartridgeButton;

	private Button MakePrimaryButton;

	private cTextBox DescriptionTextBox;

	private cTurretTypeCombo TurretTypeCombo;

	public cFirearm Firearm => m_Firearm;

	public cFirearmForm(cFirearm Firearm, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		if (Firearm == null)
		{
			if (m_fViewOnly)
			{
				return;
			}
			m_Firearm = new cFirearm();
			OKButton.Text = "Add";
		}
		else
		{
			m_Firearm = new cFirearm(Firearm);
			if (!m_fViewOnly)
			{
				OKButton.Text = "Update";
			}
			else
			{
				OKButton.Visible = false;
				FirearmCancelButton.Text = "Close";
				int num = Size.Width / 2 - FirearmCancelButton.Width / 2;
				FirearmCancelButton.Location = new Point(num, FirearmCancelButton.Location.Y);
			}
			FirearmTypeCombo.Enabled = false;
		}
		SetClientSizeCore(CartridgeSpecsGroupBox.Location.X + CartridgeSpecsGroupBox.Width + 10, FirearmCancelButton.Location.Y + FirearmCancelButton.Height + 20);
		m_BulletListView = new cFirearmBulletListView(m_DataFiles, m_Firearm);
		m_BulletListView.Location = new Point(6, 20);
		m_BulletListView.Size = new Size(CartridgeSpecsGroupBox.Width - 12, AddBulletButton.Location.Y - m_BulletListView.Location.Y - 6);
		CartridgeSpecsGroupBox.Controls.Add(m_BulletListView);
		if (!m_fViewOnly)
		{
			FirearmTypeCombo.SelectedIndexChanged += OnFirearmTypeSelected;
			ManufacturerCombo.SelectedIndexChanged += OnManufacturerSelected;
			CaliberCombo.SelectedIndexChanged += OnCaliberSelected;
			ModelTextBox.TextChanged += OnModelChanged;
			SerialNumberTextBox.TextChanged += OnSerialNumberChanged;
			DescriptionTextBox.TextChanged += OnDescriptionChanged;
			BarrelLengthTextBox.TextChanged += OnBarrelLengthChanged;
			TwistTextBox.TextChanged += OnTwistChanged;
			ZeroRangeTextBox.TextChanged += OnZeroRangeChanged;
			SightHeightTextBox.TextChanged += OnSightHeightChanged;
			ScopedCheckBox.Click += OnScopedClicked;
			TurretTypeCombo.SelectedIndexChanged += OnTurretTypeSelected;
			ScopeClickTextBox.TextChanged += OnScopeClickChanged;
			HeadSpaceTextBox.TextChanged += OnHeadSpaceChanged;
			NeckTextBox.TextChanged += OnNeckChanged;
			m_BulletListView.SelectedIndexChanged += OnBulletSelected;
			CaliberListBox.SelectedIndexChanged += OnFirearmCaliberSelected;
			AddCartridgeButton.Click += OnAddCartridge;
			RemoveCartridgeButton.Click += OnRemoveCartridge;
			MakePrimaryButton.Click += OnMakePrimaryClicked;
			AddBulletButton.Click += OnAddBullet;
			EditBulletButton.Click += OnEditBullet;
			RemoveBulletButton.Click += OnRemoveBullet;
		}
		else
		{
			ModelTextBox.ReadOnly = true;
			SerialNumberTextBox.ReadOnly = true;
			DescriptionTextBox.ReadOnly = true;
			BarrelLengthTextBox.ReadOnly = true;
			TwistTextBox.ReadOnly = true;
			ZeroRangeTextBox.ReadOnly = true;
			SightHeightTextBox.ReadOnly = true;
			ScopeClickTextBox.ReadOnly = true;
			TurretTypeCombo.Enabled = false;
			HeadSpaceTextBox.ReadOnly = true;
			NeckTextBox.ReadOnly = true;
			AddBulletButton.Enabled = false;
			EditBulletButton.Enabled = false;
			RemoveBulletButton.Enabled = false;
		}
		FirearmDetailsButton.Click += OnFirearmDetailsClicked;
		SetInputParameters();
		FirearmTypeCombo.Value = m_Firearm.FirearmType;
		cCaliber.CurrentFirearmType = m_Firearm.FirearmType;
		PopulateComboBoxes();
		string text = (Text = ((Firearm == null) ? "Add" : (m_fViewOnly ? "View" : "Edit")) + " Firearm");
		FirearmDetailsButton.Text = text + " Details";
		SetStaticToolTips();
		if (!m_fViewOnly)
		{
			UpdateButtons();
			ManufacturerCombo.Focus();
		}
		else
		{
			FirearmCancelButton.Focus();
		}
		m_fInitialized = true;
	}

	private void AddBullet(cFirearmBullet FirearmBullet)
	{
		foreach (cFirearmBullet firearmBullet in m_Firearm.FirearmBulletList)
		{
			if (firearmBullet.CompareTo(FirearmBullet) == 0)
			{
				UpdateBullet(firearmBullet, FirearmBullet);
				return;
			}
		}
		m_Firearm.FirearmBulletList.Add(FirearmBullet);
		m_BulletListView.AddFirearmBullet(FirearmBullet, fSelect: true);
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnAddBullet(object sender, EventArgs e)
	{
		cCaliber caliber = null;
		if (CaliberListBox.SelectedItems.Count > 0)
		{
			caliber = (CaliberListBox.SelectedItem as cFirearmCaliber).Caliber;
		}
		cFirearmBulletForm cFirearmBulletForm2 = new cFirearmBulletForm(null, m_Firearm, caliber, m_DataFiles);
		if (cFirearmBulletForm2.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		cFirearmBullet firearmBullet = cFirearmBulletForm2.FirearmBullet;
		foreach (cFirearmBullet firearmBullet2 in Firearm.FirearmBulletList)
		{
			if (firearmBullet2.CompareTo(firearmBullet) == 0)
			{
				UpdateBullet(firearmBullet2, firearmBullet);
				m_fChanged = true;
				return;
			}
		}
		AddBullet(firearmBullet);
	}

	private void OnAddCartridge(object sender, EventArgs e)
	{
		if (CaliberCombo.SelectedIndex < 1)
		{
			return;
		}
		cCaliber caliber = (cCaliber)CaliberCombo.SelectedItem;
		if (m_Firearm.AddCaliber(caliber))
		{
			if (string.IsNullOrEmpty(m_Firearm.Description) || m_Firearm.Description == "Handgun" || m_Firearm.Description == "Pistol" || m_Firearm.Description == "Revolver")
			{
				m_Firearm.SetDefaultDescription();
				DescriptionTextBox.Value = m_Firearm.Description;
			}
			PopulateCaliberList();
			PopulateCaliberCombo();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnBarrelLengthChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.BarrelLength = cDataFiles.MetricToStandard(BarrelLengthTextBox.Value, cDataFiles.eDataType.Firearm);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnBulletSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnCaliberSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			UpdateButtons();
		}
	}

	protected void OnDescriptionChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Description = DescriptionTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnEditBullet(object sender, EventArgs e)
	{
		ListViewItem listViewItem = m_BulletListView.SelectedItems[0];
		if (listViewItem == null)
		{
			return;
		}
		cFirearmBullet cFirearmBullet2 = (cFirearmBullet)listViewItem.Tag;
		if (cFirearmBullet2 != null)
		{
			cCaliber caliber = null;
			if (CaliberListBox.SelectedItems.Count > 0)
			{
				caliber = (CaliberListBox.SelectedItem as cFirearmCaliber).Caliber;
			}
			cFirearmBulletForm cFirearmBulletForm2 = new cFirearmBulletForm(cFirearmBullet2, m_Firearm, caliber, m_DataFiles);
			if (cFirearmBulletForm2.ShowDialog() == DialogResult.OK)
			{
				cFirearmBullet firearmBullet = cFirearmBulletForm2.FirearmBullet;
				m_Firearm.FirearmBulletList.Remove(cFirearmBullet2);
				m_Firearm.FirearmBulletList.Add(firearmBullet);
				m_BulletListView.Populate();
				m_fChanged = true;
			}
		}
	}

	protected void OnFirearmCaliberSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			cCaliber caliber = null;
			if (CaliberListBox.SelectedItems.Count > 0)
			{
				caliber = (CaliberListBox.SelectedItem as cFirearmCaliber).Caliber;
			}
			m_BulletListView.Caliber = caliber;
			UpdateButtons();
		}
	}

	private void OnFirearmDetailsClicked(object sender, EventArgs e)
	{
		cFirearmDetailForm cFirearmDetailForm2 = new cFirearmDetailForm(ref m_Firearm, m_DataFiles, m_fViewOnly);
		if (cFirearmDetailForm2.ShowDialog() == DialogResult.OK)
		{
			m_Firearm = cFirearmDetailForm2.Firearm;
			m_fChanged = true;
		}
		PopulateFirearmData();
		UpdateButtons();
	}

	private void OnFirearmTypeSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			if (m_Firearm.FirearmType != FirearmTypeCombo.Value)
			{
				m_Firearm.FirearmBulletList.Clear();
			}
			m_Firearm.FirearmType = FirearmTypeCombo.Value;
			cCaliber.CurrentFirearmType = m_Firearm.FirearmType;
			if (m_Firearm.FirearmType == cFirearm.eFireArmType.Shotgun)
			{
				UsableCartridgeGroup.Text = "Usable ShotShells";
			}
			else
			{
				UsableCartridgeGroup.Text = "Usable Cartridges";
			}
			PopulateComboBoxes();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnHeadSpaceChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.HeadSpace = cDataFiles.MetricToStandard(HeadSpaceTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnMakePrimaryClicked(object sender, EventArgs e)
	{
		cFirearmCaliber cFirearmCaliber2 = null;
		if (CaliberListBox.SelectedItems.Count > 0)
		{
			cFirearmCaliber2 = (cFirearmCaliber)CaliberListBox.SelectedItems[0];
		}
		if (cFirearmCaliber2 != null)
		{
			m_Firearm.PrimaryCaliber = cFirearmCaliber2.Caliber;
			PopulateCaliberList();
			if (string.IsNullOrEmpty(m_Firearm.Description) || m_Firearm.Description == "Handgun")
			{
				m_Firearm.SetDefaultDescription();
				DescriptionTextBox.Value = m_Firearm.Description;
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnManufacturerSelected(object sender, EventArgs e)
	{
		if (m_fInitialized || m_Firearm.Manufacturer == null)
		{
			m_Firearm.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnModelChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.PartNumber = ModelTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnNeckChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Neck = cDataFiles.MetricToStandard(NeckTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnRemoveBullet(object sender, EventArgs e)
	{
		if (MessageBox.Show(this, "Are you sure you wish to delete this bullet?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			cFirearmBullet item = (cFirearmBullet)m_BulletListView.SelectedItems[0].Tag;
			m_BulletListView.Items.Remove(m_BulletListView.SelectedItems[0]);
			m_Firearm.FirearmBulletList.Remove(item);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnRemoveCartridge(object sender, EventArgs e)
	{
		cFirearmCaliber cFirearmCaliber2 = null;
		if (CaliberListBox.SelectedItems.Count > 0)
		{
			cFirearmCaliber2 = (cFirearmCaliber)CaliberListBox.SelectedItems[0];
		}
		if (cFirearmCaliber2 != null)
		{
			m_Firearm.RemoveCaliber(cFirearmCaliber2);
			PopulateCaliberList();
			PopulateCaliberCombo();
			m_BulletListView.Populate();
			cCaliber caliber = null;
			if (CaliberListBox.SelectedItems.Count > 0)
			{
				caliber = (CaliberListBox.SelectedItem as cFirearmCaliber).Caliber;
			}
			m_BulletListView.Caliber = caliber;
			PopulateCaliberList();
			if (string.IsNullOrEmpty(m_Firearm.Description) || m_Firearm.Description == "Handgun")
			{
				m_Firearm.SetDefaultDescription();
				DescriptionTextBox.Value = m_Firearm.Description;
			}
			UpdateButtons();
		}
	}

	protected void OnScopedClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			ScopedCheckBox.Checked = !ScopedCheckBox.Checked;
			ScopeClickTextBox.Enabled = ScopedCheckBox.Checked;
			TurretTypeCombo.Enabled = ScopedCheckBox.Checked;
			m_Firearm.Scoped = ScopedCheckBox.Checked;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnScopeClickChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.ScopeClick = ScopeClickTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnSerialNumberChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.SerialNumber = SerialNumberTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnSightHeightChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.SightHeight = cDataFiles.MetricToStandard(SightHeightTextBox.Value, cDataFiles.eDataType.Firearm);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnTurretTypeSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.TurretType = TurretTypeCombo.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnTwistChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Twist = cDataFiles.MetricToStandard(TwistTextBox.Value, cDataFiles.eDataType.Firearm);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnZeroRangeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.ZeroRange = cDataFiles.MetricToStandard(ZeroRangeTextBox.Value, cDataFiles.eDataType.Range);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void PopulateComboBoxes()
	{
		PopulateManufacturerCombo();
		PopulateCaliberCombo();
		PopulateFirearmData();
	}

	private void PopulateCaliberCombo()
	{
		cCaliber primaryCaliber = m_Firearm.PrimaryCaliber;
		CaliberCombo.Items.Clear();
		CaliberCombo.Items.Add("Select Cartridge");
		foreach (cCaliber caliber in m_DataFiles.CaliberList)
		{
			if (caliber.FirearmType != FirearmTypeCombo.Value || (m_DataFiles.Preferences.HideUncheckedCalibers && !caliber.Checked) || m_Firearm.HasCaliber(caliber))
			{
				continue;
			}
			if (primaryCaliber != null)
			{
				if (caliber.MinBulletDiameter >= primaryCaliber.MinBulletDiameter && caliber.MaxBulletDiameter <= primaryCaliber.MaxBulletDiameter && (primaryCaliber.FirearmType != cFirearm.eFireArmType.Handgun || primaryCaliber.Pistol == caliber.Pistol))
				{
					CaliberCombo.Items.Add(caliber);
				}
			}
			else
			{
				CaliberCombo.Items.Add(caliber);
			}
		}
		CaliberCombo.SelectedIndex = 0;
	}

	private void PopulateCaliberList()
	{
		CaliberListBox.Items.Clear();
		cFirearmCaliber cFirearmCaliber2 = null;
		foreach (cFirearmCaliber caliber in m_Firearm.CaliberList)
		{
			CaliberListBox.Items.Add(caliber);
			if (caliber.Primary)
			{
				cFirearmCaliber2 = caliber;
			}
		}
		if (CaliberListBox.Items.Count > 0)
		{
			if (cFirearmCaliber2 != null)
			{
				CaliberListBox.SelectedItem = cFirearmCaliber2;
			}
			if (CaliberListBox.SelectedIndex < 0)
			{
				CaliberListBox.SelectedIndex = 0;
			}
		}
	}

	private void PopulateFirearmData()
	{
		ModelTextBox.Value = m_Firearm.PartNumber;
		SerialNumberTextBox.Value = m_Firearm.SerialNumber;
		DescriptionTextBox.Value = m_Firearm.Description;
		BarrelLengthTextBox.Value = cDataFiles.StandardToMetric(m_Firearm.BarrelLength, cDataFiles.eDataType.Firearm);
		TwistTextBox.Value = cDataFiles.StandardToMetric(m_Firearm.Twist, cDataFiles.eDataType.Firearm);
		SightHeightTextBox.Value = cDataFiles.StandardToMetric(m_Firearm.SightHeight, cDataFiles.eDataType.Firearm);
		ScopedCheckBox.Checked = m_Firearm.Scoped;
		ScopeClickTextBox.Value = m_Firearm.ScopeClick;
		ScopeClickTextBox.Enabled = m_Firearm.Scoped;
		TurretTypeCombo.Value = m_Firearm.TurretType;
		TurretTypeCombo.Enabled = m_Firearm.Scoped;
		HeadSpaceTextBox.Value = cDataFiles.StandardToMetric(m_Firearm.HeadSpace, cDataFiles.eDataType.Dimension);
		HeadSpaceTextBox.Enabled = FirearmTypeCombo.Value == cFirearm.eFireArmType.Rifle;
		NeckTextBox.Value = cDataFiles.StandardToMetric(m_Firearm.Neck, cDataFiles.eDataType.Dimension);
		NeckTextBox.Enabled = FirearmTypeCombo.Value == cFirearm.eFireArmType.Rifle;
		ZeroRangeTextBox.Value = (int)Math.Round(cDataFiles.StandardToMetric(m_Firearm.ZeroRange, cDataFiles.eDataType.Range), 0);
		m_BulletListView.Populate();
		PopulateCaliberList();
		UpdateButtons();
	}

	private void PopulateManufacturerCombo()
	{
		if (!m_fViewOnly)
		{
			cControls.PopulateManufacturerCombo(ManufacturerCombo, m_DataFiles, m_Firearm.Manufacturer, FirearmTypeCombo.Value);
			return;
		}
		ManufacturerCombo.Items.Clear();
		ManufacturerCombo.Items.Add(m_Firearm.Manufacturer);
		ManufacturerCombo.SelectedIndex = 0;
	}

	private void SetInputParameters()
	{
		cDataFiles.SetMetricLabel(BarrelMeasurementLabel, cDataFiles.eDataType.Firearm);
		cDataFiles.SetMetricLabel(TwistMeasurementLabel, cDataFiles.eDataType.Firearm);
		cDataFiles.SetMetricLabel(SightHeightMeasurementLabel, cDataFiles.eDataType.Firearm);
		cDataFiles.SetMetricLabel(HeadspaceMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(NeckSizeMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(ZeroRangeDistancelabel, cDataFiles.eDataType.Range);
		cDataFiles.SetInputParameters(BarrelLengthTextBox, cDataFiles.eDataType.Firearm);
		cDataFiles.SetInputParameters(TwistTextBox, cDataFiles.eDataType.Firearm);
		cDataFiles.SetInputParameters(SightHeightTextBox, cDataFiles.eDataType.Firearm);
		cDataFiles.SetInputParameters(HeadSpaceTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(NeckTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(ZeroRangeTextBox, cDataFiles.eDataType.Range);
	}

	private void SetMinMax()
	{
		BarrelLengthTextBox.MinValue = cDataFiles.StandardToMetric(1.0, cDataFiles.eDataType.Firearm);
		BarrelLengthTextBox.MaxValue = cDataFiles.StandardToMetric(99.0, cDataFiles.eDataType.Firearm);
		TwistTextBox.MinValue = cDataFiles.StandardToMetric(5.0, cDataFiles.eDataType.Firearm);
		TwistTextBox.MaxValue = cDataFiles.StandardToMetric(78.0, cDataFiles.eDataType.Firearm);
		SightHeightTextBox.MinValue = 0.0;
		SightHeightTextBox.MaxValue = cDataFiles.StandardToMetric(10.0, cDataFiles.eDataType.Firearm);
		ZeroRangeTextBox.MinValue = 0;
		ZeroRangeTextBox.MaxValue = 2000;
		HeadSpaceTextBox.MinValue = 0.0;
		HeadSpaceTextBox.MaxValue = 0.0;
		NeckTextBox.MinValue = 0.0;
		NeckTextBox.MaxValue = 0.0;
		if (m_Firearm.PrimaryCaliber != null)
		{
			HeadSpaceTextBox.MinValue = 0.0;
			HeadSpaceTextBox.MaxValue = cDataFiles.StandardToMetric(m_Firearm.PrimaryCaliber.MaxCaseLength, cDataFiles.eDataType.Dimension);
			NeckTextBox.MinValue = 0.0;
			if (m_Firearm.PrimaryCaliber.MaxNeckDiameter != 0.0)
			{
				NeckTextBox.MaxValue = cDataFiles.StandardToMetric(m_Firearm.PrimaryCaliber.MaxNeckDiameter, cDataFiles.eDataType.Dimension);
			}
			else
			{
				NeckTextBox.MaxValue = 0.0;
			}
		}
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_FirearmTypeToolTip.ShowAlways = true;
			m_FirearmTypeToolTip.RemoveAll();
			m_FirearmTypeToolTip.SetToolTip(FirearmTypeCombo, "Type of Firearm.");
			m_ManufacturerToolTip.ShowAlways = true;
			m_ManufacturerToolTip.RemoveAll();
			m_ManufacturerToolTip.SetToolTip(ManufacturerCombo, "Manufacturer of this firearm.");
			ModelTextBox.ToolTip = "Manufacturer's model number for this firearm.";
			SerialNumberTextBox.ToolTip = "Serial #, or ID, of this firearm.";
			DescriptionTextBox.ToolTip = "A brief description of this firearm.";
			m_CaliberListToolTip.ShowAlways = true;
			m_CaliberListToolTip.RemoveAll();
			m_CaliberListToolTip.SetToolTip(CaliberListBox, "List of usable cartridges for this firearm.");
			m_CaliberToolTip.ShowAlways = true;
			m_CaliberToolTip.RemoveAll();
			m_CaliberToolTip.SetToolTip(CaliberCombo, "Select a cartridge to add to this firearm's usable cartridge list.");
			BarrelLengthTextBox.ToolTip = "The length of this firearm's barrel.";
			TwistTextBox.ToolTip = "The twist rate of the rifling in this firearm's barrel.";
			ZeroRangeTextBox.ToolTip = "The range at which this firearm's sights have been zeroed.";
			SightHeightTextBox.ToolTip = "The height of the sight above the bore.";
			m_ScopedToolTip.ShowAlways = true;
			m_ScopedToolTip.RemoveAll();
			m_ScopedToolTip.SetToolTip(ScopedCheckBox, "Check if this firearm has a scope.");
			ScopeClickTextBox.ToolTip = "The distance, in MOA or Mils, that each click of the scope turrets will move the impact point.";
			HeadSpaceTextBox.ToolTip = "The headspace to which ammo for this firearm should be sized.";
			NeckTextBox.ToolTip = "The neck size to which ammo for this firearm should be sized.";
			m_BulletListToolTip.ShowAlways = true;
			m_BulletListToolTip.RemoveAll();
			m_BulletListToolTip.SetToolTip(m_BulletListView, "List of bullets for which you have specific COAL or CBTO (Cartridge Base To Ogive) data.");
			m_AddBulletButtonToolTip.ShowAlways = true;
			m_AddBulletButtonToolTip.RemoveAll();
			m_AddBulletButtonToolTip.SetToolTip(AddBulletButton, "Click to add new bullet specific data for this firearm.");
			m_EditBulletButtonToolTip.ShowAlways = true;
			m_EditBulletButtonToolTip.RemoveAll();
			m_EditBulletButtonToolTip.SetToolTip(EditBulletButton, "Click to edit the selected bullet specific data.");
			m_RemoveBulletButtonToolTip.ShowAlways = true;
			m_RemoveBulletButtonToolTip.RemoveAll();
			m_RemoveBulletButtonToolTip.SetToolTip(RemoveBulletButton, "Click to remove bullet specific data from the list.");
		}
	}

	private void UpdateBullet(cFirearmBullet OldFirearmBullet, cFirearmBullet NewFirearmBullet)
	{
		if (m_fViewOnly)
		{
			return;
		}
		foreach (cFirearmBullet firearmBullet in m_Firearm.FirearmBulletList)
		{
			if (!firearmBullet.Equals(OldFirearmBullet))
			{
				continue;
			}
			firearmBullet.COL = NewFirearmBullet.COL;
			firearmBullet.CBTO = NewFirearmBullet.CBTO;
			ListViewItem listViewItem = m_BulletListView.SelectedItems[0];
			if (listViewItem != null)
			{
				try
				{
					m_BulletListView.Items.Remove(listViewItem);
				}
				catch
				{
				}
				m_BulletListView.AddFirearmBullet(firearmBullet, fSelect: true);
			}
			m_fChanged = true;
			return;
		}
		AddBullet(NewFirearmBullet);
	}

	private void UpdateButtons()
	{
		if (m_fViewOnly)
		{
			return;
		}
		bool flag = m_fChanged;
		SetMinMax();
		string text = "Manufacturer of this firearm.";
		if (ManufacturerCombo.SelectedIndex < 0)
		{
			flag = false;
			ManufacturerCombo.BackColor = Color.LightPink;
			text += "\n\nYou must select a manufacturer.";
		}
		else
		{
			ManufacturerCombo.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_ManufacturerToolTip.SetToolTip(ManufacturerCombo, text);
		}
		if (!ModelTextBox.ValueOK)
		{
			flag = false;
		}
		if (!SerialNumberTextBox.ValueOK)
		{
			flag = false;
		}
		if (!DescriptionTextBox.ValueOK)
		{
			flag = false;
		}
		if (flag)
		{
			bool flag2 = false;
			foreach (cFirearm firearm in m_DataFiles.FirearmList)
			{
				if (firearm.Manufacturer.Equals((cManufacturer)ManufacturerCombo.SelectedItem) && firearm.FirearmType == (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex && firearm.PartNumber != m_Firearm.PartNumber && firearm.PartNumber.ToUpper() == ModelTextBox.Value.ToUpper() && firearm.SerialNumber != m_Firearm.SerialNumber && firearm.SerialNumber.ToUpper() == SerialNumberTextBox.Value.ToUpper())
				{
					flag2 = true;
					flag = false;
					ModelTextBox.BackColor = Color.LightPink;
					SerialNumberTextBox.BackColor = Color.LightPink;
					if (m_DataFiles.Preferences.ToolTips)
					{
						text = string.Format("{0}\n\nThis firearm already exists.  Duplicate firearms are not allowed.", "Manufacturer's model number for this firearm.");
						ModelTextBox.ToolTip = text;
						text = string.Format("{0}\n\nThis firearm already exists.  Duplicate firearms are not allowed.", "Serial #, or ID, of this firearm.");
						SerialNumberTextBox.ToolTip = text;
					}
					break;
				}
			}
			if (!flag2)
			{
				ModelTextBox.BackColor = SystemColors.Window;
				SerialNumberTextBox.BackColor = SystemColors.Window;
				if (m_DataFiles.Preferences.ToolTips)
				{
					ModelTextBox.ToolTip = "Manufacturer's model number for this firearm.";
					SerialNumberTextBox.ToolTip = "Serial #, or ID, of this firearm.";
				}
			}
		}
		text = "The length of this firearm's barrel.";
		if (!BarrelLengthTextBox.ValueOK)
		{
			flag = false;
		}
		if (m_Firearm.FirearmType == cFirearm.eFireArmType.Shotgun)
		{
			TwistTextBox.MinValue = 0.0;
		}
		if (!TwistTextBox.ValueOK)
		{
			flag = false;
		}
		if (!SightHeightTextBox.ValueOK)
		{
			flag = false;
		}
		if (ScopedCheckBox.Checked)
		{
			ScopeClickTextBox.MinValue = 0.001;
		}
		else
		{
			ScopeClickTextBox.Value = 0.0;
			ScopeClickTextBox.MinValue = 0.0;
			m_Firearm.ScopeClick = 0.0;
		}
		if (!ScopeClickTextBox.ValueOK)
		{
			flag = false;
		}
		if (m_Firearm.FirearmType == cFirearm.eFireArmType.Shotgun)
		{
			HeadSpaceTextBox.Enabled = false;
		}
		else if (!HeadSpaceTextBox.ValueOK)
		{
			flag = false;
		}
		if (m_Firearm.FirearmType == cFirearm.eFireArmType.Shotgun)
		{
			NeckTextBox.Enabled = false;
		}
		else if (!NeckTextBox.ValueOK)
		{
			flag = false;
		}
		if (!ZeroRangeTextBox.ValueOK)
		{
			flag = false;
		}
		AddCartridgeButton.Enabled = CaliberCombo.SelectedIndex != 0;
		RemoveCartridgeButton.Enabled = CaliberListBox.SelectedItems.Count > 0;
		cFirearmCaliber cFirearmCaliber2 = null;
		if (CaliberListBox.SelectedItems.Count > 0)
		{
			cFirearmCaliber2 = (cFirearmCaliber)CaliberListBox.SelectedItem;
		}
		MakePrimaryButton.Enabled = cFirearmCaliber2 != null && !cFirearmCaliber2.Primary;
		if (m_Firearm.CaliberList.Count == 0)
		{
			flag = false;
			CaliberListBox.BackColor = Color.LightPink;
		}
		else
		{
			CaliberListBox.BackColor = SystemColors.Window;
		}
		OKButton.Enabled = flag;
		if (m_Firearm.Manufacturer != null && !string.IsNullOrEmpty(m_Firearm.PartNumber) && !string.IsNullOrEmpty(m_Firearm.SerialNumber))
		{
			FirearmDetailsButton.Enabled = true;
		}
		else
		{
			FirearmDetailsButton.Enabled = false;
		}
		if (m_Firearm.FirearmType == cFirearm.eFireArmType.Shotgun)
		{
			AddBulletButton.Enabled = false;
			EditBulletButton.Enabled = false;
			RemoveBulletButton.Enabled = false;
			m_BulletListView.Enabled = false;
			return;
		}
		m_BulletListView.Enabled = true;
		bool flag3 = false;
		foreach (cBullet bullet in m_DataFiles.BulletList)
		{
			if ((!m_DataFiles.Preferences.HideUncheckedSupplies || bullet.Checked) && bullet.FirearmType == m_Firearm.FirearmType && cFirearmCaliber2 != null && bullet.HasCaliber(cFirearmCaliber2.Caliber))
			{
				bool flag4 = false;
				foreach (cFirearmBullet firearmBullet in m_Firearm.FirearmBulletList)
				{
					if (bullet.CompareTo(firearmBullet.Bullet) == 0)
					{
						flag4 = true;
						break;
					}
				}
				if (!flag4)
				{
					flag3 = true;
					break;
				}
			}
			if (flag3)
			{
				break;
			}
		}
		text = "The height of the sight above the bore.";
		if (flag3)
		{
			AddBulletButton.Enabled = true;
		}
		else
		{
			AddBulletButton.Enabled = false;
			text = "This button has been disabled because there are no more bullets available to select.";
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_AddBulletButtonToolTip.SetToolTip(AddBulletButton, text);
		}
		if (m_BulletListView.SelectedItems.Count > 0)
		{
			EditBulletButton.Enabled = true;
			RemoveBulletButton.Enabled = true;
			m_EditBulletButtonToolTip.SetToolTip(AddBulletButton, "Click to edit the selected bullet specific data.");
			m_RemoveBulletButtonToolTip.SetToolTip(AddBulletButton, "Click to remove bullet specific data from the list.");
			return;
		}
		EditBulletButton.Enabled = false;
		RemoveBulletButton.Enabled = false;
		text = "You must select a bullet from the list above that you wish to edit or remove.";
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_EditBulletButtonToolTip.SetToolTip(AddBulletButton, text);
			m_RemoveBulletButtonToolTip.SetToolTip(AddBulletButton, text);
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
		this.HeadspaceMeasurementLabel = new System.Windows.Forms.Label();
		this.NeckSizeMeasurementLabel = new System.Windows.Forms.Label();
		this.BarrelMeasurementLabel = new System.Windows.Forms.Label();
		this.TwistMeasurementLabel = new System.Windows.Forms.Label();
		this.ZeroRangeDistancelabel = new System.Windows.Forms.Label();
		this.ManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.CaliberCombo = new System.Windows.Forms.ComboBox();
		this.OKButton = new System.Windows.Forms.Button();
		this.FirearmCancelButton = new System.Windows.Forms.Button();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.DescriptionTextBox = new CommonLib.Controls.cTextBox();
		this.SerialNumberTextBox = new CommonLib.Controls.cTextBox();
		this.ModelTextBox = new CommonLib.Controls.cTextBox();
		this.FirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.FirearmDetailsButton = new System.Windows.Forms.Button();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.TurretTypeCombo = new ReloadersWorkShop.Controls.cTurretTypeCombo();
		this.SightHeightMeasurementLabel = new System.Windows.Forms.Label();
		this.ScopedCheckBox = new System.Windows.Forms.CheckBox();
		this.NeckTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.HeadSpaceTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.ZeroRangeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.SightHeightTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.ScopeClickTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.TwistTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BarrelLengthTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.CartridgeSpecsGroupBox = new System.Windows.Forms.GroupBox();
		this.RemoveBulletButton = new System.Windows.Forms.Button();
		this.EditBulletButton = new System.Windows.Forms.Button();
		this.AddBulletButton = new System.Windows.Forms.Button();
		this.CaliberListBox = new System.Windows.Forms.ListBox();
		this.UsableCartridgeGroup = new System.Windows.Forms.GroupBox();
		this.MakePrimaryButton = new System.Windows.Forms.Button();
		this.RemoveCartridgeButton = new System.Windows.Forms.Button();
		this.AddCartridgeButton = new System.Windows.Forms.Button();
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
		this.groupBox1.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.CartridgeSpecsGroupBox.SuspendLayout();
		this.UsableCartridgeGroup.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(23, 50);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label1";
		label.Size = new System.Drawing.Size(73, 13);
		label.TabIndex = 0;
		label.Text = "Manufacturer:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(7, 25);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label3";
		label2.Size = new System.Drawing.Size(73, 13);
		label2.TabIndex = 3;
		label2.Text = "Barrel Length:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(178, 25);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label6";
		label3.Size = new System.Drawing.Size(48, 13);
		label3.TabIndex = 8;
		label3.Text = "1 turn in ";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(58, 75);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label8";
		label4.Size = new System.Drawing.Size(39, 13);
		label4.TabIndex = 12;
		label4.Text = "Model:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(23, 25);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "FireArmTypeLabel";
		label5.Size = new System.Drawing.Size(71, 13);
		label5.TabIndex = 13;
		label5.Text = "Firearm Type:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(163, 75);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label9";
		label6.Size = new System.Drawing.Size(68, 13);
		label6.TabIndex = 14;
		label6.Text = "Sight Height:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(50, 100);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label13";
		label7.Size = new System.Drawing.Size(46, 13);
		label7.TabIndex = 15;
		label7.Text = "Serial #:";
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.ForeColor = System.Drawing.SystemColors.ControlText;
		label8.Location = new System.Drawing.Point(14, 75);
		label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Name = "label14";
		label8.Size = new System.Drawing.Size(67, 13);
		label8.TabIndex = 18;
		label8.Text = "Zero Range:";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.ForeColor = System.Drawing.SystemColors.ControlText;
		label9.Location = new System.Drawing.Point(16, 100);
		label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label9.Name = "label12";
		label9.Size = new System.Drawing.Size(67, 13);
		label9.TabIndex = 21;
		label9.Text = "HeadSpace:";
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label10.ForeColor = System.Drawing.SystemColors.ControlText;
		label10.Location = new System.Drawing.Point(191, 100);
		label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label10.Name = "label16";
		label10.Size = new System.Drawing.Size(36, 13);
		label10.TabIndex = 24;
		label10.Text = "Neck:";
		label11.AutoSize = true;
		label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label11.ForeColor = System.Drawing.SystemColors.ControlText;
		label11.Location = new System.Drawing.Point(167, 50);
		label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label11.Name = "label18";
		label11.Size = new System.Drawing.Size(64, 13);
		label11.TabIndex = 27;
		label11.Text = "Turret Click:";
		label12.AutoSize = true;
		label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label12.ForeColor = System.Drawing.SystemColors.ControlText;
		label12.Location = new System.Drawing.Point(32, 127);
		label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label12.Name = "label2";
		label12.Size = new System.Drawing.Size(63, 13);
		label12.TabIndex = 17;
		label12.Text = "Description:";
		this.HeadspaceMeasurementLabel.AutoSize = true;
		this.HeadspaceMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HeadspaceMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.HeadspaceMeasurementLabel.Location = new System.Drawing.Point(130, 100);
		this.HeadspaceMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.HeadspaceMeasurementLabel.Name = "HeadspaceMeasurementLabel";
		this.HeadspaceMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.HeadspaceMeasurementLabel.TabIndex = 22;
		this.HeadspaceMeasurementLabel.Text = "in.";
		this.NeckSizeMeasurementLabel.AutoSize = true;
		this.NeckSizeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NeckSizeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NeckSizeMeasurementLabel.Location = new System.Drawing.Point(280, 100);
		this.NeckSizeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.NeckSizeMeasurementLabel.Name = "NeckSizeMeasurementLabel";
		this.NeckSizeMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.NeckSizeMeasurementLabel.TabIndex = 25;
		this.NeckSizeMeasurementLabel.Text = "in.";
		this.BarrelMeasurementLabel.AutoSize = true;
		this.BarrelMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BarrelMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BarrelMeasurementLabel.Location = new System.Drawing.Point(128, 25);
		this.BarrelMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BarrelMeasurementLabel.Name = "BarrelMeasurementLabel";
		this.BarrelMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.BarrelMeasurementLabel.TabIndex = 5;
		this.BarrelMeasurementLabel.Text = "in.";
		this.TwistMeasurementLabel.AutoSize = true;
		this.TwistMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TwistMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TwistMeasurementLabel.Location = new System.Drawing.Point(270, 25);
		this.TwistMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TwistMeasurementLabel.Name = "TwistMeasurementLabel";
		this.TwistMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.TwistMeasurementLabel.TabIndex = 9;
		this.TwistMeasurementLabel.Text = "in.";
		this.ZeroRangeDistancelabel.AutoSize = true;
		this.ZeroRangeDistancelabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ZeroRangeDistancelabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ZeroRangeDistancelabel.Location = new System.Drawing.Point(128, 75);
		this.ZeroRangeDistancelabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ZeroRangeDistancelabel.Name = "ZeroRangeDistancelabel";
		this.ZeroRangeDistancelabel.Size = new System.Drawing.Size(23, 13);
		this.ZeroRangeDistancelabel.TabIndex = 19;
		this.ZeroRangeDistancelabel.Text = "yds";
		this.ManufacturerCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
		this.ManufacturerCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.ManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerCombo.FormattingEnabled = true;
		this.ManufacturerCombo.Location = new System.Drawing.Point(100, 47);
		this.ManufacturerCombo.Margin = new System.Windows.Forms.Padding(2);
		this.ManufacturerCombo.Name = "ManufacturerCombo";
		this.ManufacturerCombo.Size = new System.Drawing.Size(150, 21);
		this.ManufacturerCombo.Sorted = true;
		this.ManufacturerCombo.TabIndex = 1;
		this.CaliberCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.CaliberCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.CaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberCombo.ForeColor = System.Drawing.SystemColors.WindowText;
		this.CaliberCombo.FormattingEnabled = true;
		this.CaliberCombo.Location = new System.Drawing.Point(7, 134);
		this.CaliberCombo.Margin = new System.Windows.Forms.Padding(2);
		this.CaliberCombo.Name = "CaliberCombo";
		this.CaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.CaliberCombo.TabIndex = 0;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(255, 431);
		this.OKButton.Margin = new System.Windows.Forms.Padding(2);
		this.OKButton.Name = "OKButton";
		this.OKButton.Size = new System.Drawing.Size(56, 19);
		this.OKButton.TabIndex = 3;
		this.OKButton.Text = "OK";
		this.OKButton.UseVisualStyleBackColor = true;
		this.FirearmCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FirearmCancelButton.Location = new System.Drawing.Point(365, 431);
		this.FirearmCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.FirearmCancelButton.Name = "FirearmCancelButton";
		this.FirearmCancelButton.Size = new System.Drawing.Size(56, 19);
		this.FirearmCancelButton.TabIndex = 4;
		this.FirearmCancelButton.Text = "Cancel";
		this.FirearmCancelButton.UseVisualStyleBackColor = true;
		this.groupBox1.Controls.Add(this.DescriptionTextBox);
		this.groupBox1.Controls.Add(label12);
		this.groupBox1.Controls.Add(this.SerialNumberTextBox);
		this.groupBox1.Controls.Add(this.ModelTextBox);
		this.groupBox1.Controls.Add(this.FirearmTypeCombo);
		this.groupBox1.Controls.Add(label7);
		this.groupBox1.Controls.Add(label5);
		this.groupBox1.Controls.Add(label4);
		this.groupBox1.Controls.Add(this.ManufacturerCombo);
		this.groupBox1.Controls.Add(label);
		this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox1.Location = new System.Drawing.Point(10, 10);
		this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox1.Size = new System.Drawing.Size(323, 159);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "General";
		this.DescriptionTextBox.BackColor = System.Drawing.Color.LightPink;
		this.DescriptionTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DescriptionTextBox.Location = new System.Drawing.Point(100, 124);
		this.DescriptionTextBox.MaxLength = 50;
		this.DescriptionTextBox.Name = "DescriptionTextBox";
		this.DescriptionTextBox.Required = true;
		this.DescriptionTextBox.Size = new System.Drawing.Size(215, 20);
		this.DescriptionTextBox.TabIndex = 16;
		this.DescriptionTextBox.ToolTip = "";
		this.DescriptionTextBox.ValidChars = "";
		this.DescriptionTextBox.Value = "";
		this.SerialNumberTextBox.BackColor = System.Drawing.Color.LightPink;
		this.SerialNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SerialNumberTextBox.Location = new System.Drawing.Point(100, 98);
		this.SerialNumberTextBox.MaxLength = 35;
		this.SerialNumberTextBox.Name = "SerialNumberTextBox";
		this.SerialNumberTextBox.Required = true;
		this.SerialNumberTextBox.Size = new System.Drawing.Size(215, 20);
		this.SerialNumberTextBox.TabIndex = 3;
		this.SerialNumberTextBox.ToolTip = "";
		this.SerialNumberTextBox.ValidChars = "";
		this.SerialNumberTextBox.Value = "";
		this.ModelTextBox.BackColor = System.Drawing.Color.LightPink;
		this.ModelTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ModelTextBox.Location = new System.Drawing.Point(100, 72);
		this.ModelTextBox.MaxLength = 35;
		this.ModelTextBox.Name = "ModelTextBox";
		this.ModelTextBox.Required = true;
		this.ModelTextBox.Size = new System.Drawing.Size(215, 20);
		this.ModelTextBox.TabIndex = 2;
		this.ModelTextBox.ToolTip = "";
		this.ModelTextBox.ValidChars = "";
		this.ModelTextBox.Value = "";
		this.FirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmTypeCombo.DropDownWidth = 115;
		this.FirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeCombo.FormattingEnabled = true;
		this.FirearmTypeCombo.IncludeAny = false;
		this.FirearmTypeCombo.IncludeShotgun = true;
		this.FirearmTypeCombo.Items.AddRange(new object[99]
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
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun"
		});
		this.FirearmTypeCombo.Location = new System.Drawing.Point(100, 22);
		this.FirearmTypeCombo.Name = "FirearmTypeCombo";
		this.FirearmTypeCombo.ShowToolTips = true;
		this.FirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.FirearmTypeCombo.TabIndex = 0;
		this.FirearmTypeCombo.ToolTip = "";
		this.FirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.FirearmDetailsButton.AutoSize = true;
		this.FirearmDetailsButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmDetailsButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmDetailsButton.Location = new System.Drawing.Point(71, 126);
		this.FirearmDetailsButton.Margin = new System.Windows.Forms.Padding(2);
		this.FirearmDetailsButton.Name = "FirearmDetailsButton";
		this.FirearmDetailsButton.Size = new System.Drawing.Size(215, 23);
		this.FirearmDetailsButton.TabIndex = 4;
		this.FirearmDetailsButton.Text = "Edit Firearm Details";
		this.FirearmDetailsButton.UseVisualStyleBackColor = true;
		this.groupBox2.Controls.Add(this.TurretTypeCombo);
		this.groupBox2.Controls.Add(this.FirearmDetailsButton);
		this.groupBox2.Controls.Add(this.SightHeightMeasurementLabel);
		this.groupBox2.Controls.Add(this.ScopedCheckBox);
		this.groupBox2.Controls.Add(this.NeckTextBox);
		this.groupBox2.Controls.Add(this.HeadSpaceTextBox);
		this.groupBox2.Controls.Add(this.ZeroRangeTextBox);
		this.groupBox2.Controls.Add(this.SightHeightTextBox);
		this.groupBox2.Controls.Add(this.ScopeClickTextBox);
		this.groupBox2.Controls.Add(this.TwistTextBox);
		this.groupBox2.Controls.Add(this.BarrelLengthTextBox);
		this.groupBox2.Controls.Add(this.NeckSizeMeasurementLabel);
		this.groupBox2.Controls.Add(this.ZeroRangeDistancelabel);
		this.groupBox2.Controls.Add(label11);
		this.groupBox2.Controls.Add(label10);
		this.groupBox2.Controls.Add(label8);
		this.groupBox2.Controls.Add(this.HeadspaceMeasurementLabel);
		this.groupBox2.Controls.Add(label6);
		this.groupBox2.Controls.Add(label9);
		this.groupBox2.Controls.Add(this.TwistMeasurementLabel);
		this.groupBox2.Controls.Add(label3);
		this.groupBox2.Controls.Add(this.BarrelMeasurementLabel);
		this.groupBox2.Controls.Add(label2);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(337, 10);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox2.Size = new System.Drawing.Size(356, 159);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Firearm Specs";
		this.TurretTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.TurretTypeCombo.DropDownWidth = 100;
		this.TurretTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TurretTypeCombo.FormattingEnabled = true;
		this.TurretTypeCombo.Items.AddRange(new object[2] { "MOA", "MilDot" });
		this.TurretTypeCombo.Location = new System.Drawing.Point(275, 44);
		this.TurretTypeCombo.Name = "TurretTypeCombo";
		this.TurretTypeCombo.ShowToolTips = true;
		this.TurretTypeCombo.Size = new System.Drawing.Size(69, 21);
		this.TurretTypeCombo.TabIndex = 31;
		this.TurretTypeCombo.ToolTip = "Select a turret type.";
		this.TurretTypeCombo.Value = ReloadersWorkShop.cFirearm.eTurretType.MOA;
		this.SightHeightMeasurementLabel.AutoSize = true;
		this.SightHeightMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SightHeightMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SightHeightMeasurementLabel.Location = new System.Drawing.Point(274, 75);
		this.SightHeightMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.SightHeightMeasurementLabel.Name = "SightHeightMeasurementLabel";
		this.SightHeightMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.SightHeightMeasurementLabel.TabIndex = 30;
		this.SightHeightMeasurementLabel.Text = "in.";
		this.ScopedCheckBox.AutoCheck = false;
		this.ScopedCheckBox.AutoSize = true;
		this.ScopedCheckBox.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.ScopedCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopedCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ScopedCheckBox.Location = new System.Drawing.Point(32, 50);
		this.ScopedCheckBox.Name = "ScopedCheckBox";
		this.ScopedCheckBox.Size = new System.Drawing.Size(66, 17);
		this.ScopedCheckBox.TabIndex = 3;
		this.ScopedCheckBox.Text = "Scoped:";
		this.ScopedCheckBox.UseVisualStyleBackColor = true;
		this.NeckTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.NeckTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NeckTextBox.Location = new System.Drawing.Point(231, 97);
		this.NeckTextBox.MaxLength = 5;
		this.NeckTextBox.MaxValue = 0.0;
		this.NeckTextBox.MinValue = 0.0;
		this.NeckTextBox.Name = "NeckTextBox";
		this.NeckTextBox.NumDecimals = 3;
		this.NeckTextBox.Size = new System.Drawing.Size(44, 20);
		this.NeckTextBox.TabIndex = 8;
		this.NeckTextBox.Text = "0.000";
		this.NeckTextBox.ToolTip = "";
		this.NeckTextBox.Value = 0.0;
		this.NeckTextBox.ZeroAllowed = true;
		this.HeadSpaceTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.HeadSpaceTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HeadSpaceTextBox.Location = new System.Drawing.Point(81, 97);
		this.HeadSpaceTextBox.MaxLength = 5;
		this.HeadSpaceTextBox.MaxValue = 0.0;
		this.HeadSpaceTextBox.MinValue = 0.0;
		this.HeadSpaceTextBox.Name = "HeadSpaceTextBox";
		this.HeadSpaceTextBox.NumDecimals = 3;
		this.HeadSpaceTextBox.Size = new System.Drawing.Size(44, 20);
		this.HeadSpaceTextBox.TabIndex = 7;
		this.HeadSpaceTextBox.Text = "0.000";
		this.HeadSpaceTextBox.ToolTip = "";
		this.HeadSpaceTextBox.Value = 0.0;
		this.HeadSpaceTextBox.ZeroAllowed = true;
		this.ZeroRangeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ZeroRangeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ZeroRangeTextBox.Location = new System.Drawing.Point(81, 71);
		this.ZeroRangeTextBox.MaxLength = 4;
		this.ZeroRangeTextBox.MaxValue = 0;
		this.ZeroRangeTextBox.MinValue = 0;
		this.ZeroRangeTextBox.Name = "ZeroRangeTextBox";
		this.ZeroRangeTextBox.Required = false;
		this.ZeroRangeTextBox.Size = new System.Drawing.Size(42, 20);
		this.ZeroRangeTextBox.TabIndex = 5;
		this.ZeroRangeTextBox.Text = "0";
		this.ZeroRangeTextBox.ToolTip = "";
		this.ZeroRangeTextBox.Value = 0;
		this.SightHeightTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.SightHeightTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SightHeightTextBox.Location = new System.Drawing.Point(231, 71);
		this.SightHeightTextBox.MaxLength = 3;
		this.SightHeightTextBox.MaxValue = 0.0;
		this.SightHeightTextBox.MinValue = 0.0;
		this.SightHeightTextBox.Name = "SightHeightTextBox";
		this.SightHeightTextBox.NumDecimals = 1;
		this.SightHeightTextBox.Size = new System.Drawing.Size(38, 20);
		this.SightHeightTextBox.TabIndex = 6;
		this.SightHeightTextBox.Text = "0.0";
		this.SightHeightTextBox.ToolTip = "";
		this.SightHeightTextBox.Value = 0.0;
		this.SightHeightTextBox.ZeroAllowed = true;
		this.ScopeClickTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ScopeClickTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopeClickTextBox.Location = new System.Drawing.Point(231, 46);
		this.ScopeClickTextBox.MaxLength = 5;
		this.ScopeClickTextBox.MaxValue = 0.0;
		this.ScopeClickTextBox.MinValue = 0.0;
		this.ScopeClickTextBox.Name = "ScopeClickTextBox";
		this.ScopeClickTextBox.NumDecimals = 3;
		this.ScopeClickTextBox.Size = new System.Drawing.Size(38, 20);
		this.ScopeClickTextBox.TabIndex = 4;
		this.ScopeClickTextBox.Text = "0.000";
		this.ScopeClickTextBox.ToolTip = "";
		this.ScopeClickTextBox.Value = 0.0;
		this.ScopeClickTextBox.ZeroAllowed = true;
		this.TwistTextBox.BackColor = System.Drawing.Color.LightPink;
		this.TwistTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TwistTextBox.Location = new System.Drawing.Point(231, 22);
		this.TwistTextBox.MaxLength = 5;
		this.TwistTextBox.MaxValue = 0.0;
		this.TwistTextBox.MinValue = 2.0;
		this.TwistTextBox.Name = "TwistTextBox";
		this.TwistTextBox.NumDecimals = 2;
		this.TwistTextBox.Size = new System.Drawing.Size(34, 20);
		this.TwistTextBox.TabIndex = 2;
		this.TwistTextBox.Text = "0.00";
		this.TwistTextBox.ToolTip = "";
		this.TwistTextBox.Value = 0.0;
		this.TwistTextBox.ZeroAllowed = true;
		this.BarrelLengthTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BarrelLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BarrelLengthTextBox.Location = new System.Drawing.Point(85, 22);
		this.BarrelLengthTextBox.MaxLength = 5;
		this.BarrelLengthTextBox.MaxValue = 0.0;
		this.BarrelLengthTextBox.MinValue = 0.0;
		this.BarrelLengthTextBox.Name = "BarrelLengthTextBox";
		this.BarrelLengthTextBox.NumDecimals = 2;
		this.BarrelLengthTextBox.Size = new System.Drawing.Size(38, 20);
		this.BarrelLengthTextBox.TabIndex = 1;
		this.BarrelLengthTextBox.Text = "0.00";
		this.BarrelLengthTextBox.ToolTip = "";
		this.BarrelLengthTextBox.Value = 0.0;
		this.BarrelLengthTextBox.ZeroAllowed = true;
		this.CartridgeSpecsGroupBox.Controls.Add(this.RemoveBulletButton);
		this.CartridgeSpecsGroupBox.Controls.Add(this.EditBulletButton);
		this.CartridgeSpecsGroupBox.Controls.Add(this.AddBulletButton);
		this.CartridgeSpecsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CartridgeSpecsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.CartridgeSpecsGroupBox.Location = new System.Drawing.Point(226, 173);
		this.CartridgeSpecsGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.CartridgeSpecsGroupBox.Name = "CartridgeSpecsGroupBox";
		this.CartridgeSpecsGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.CartridgeSpecsGroupBox.Size = new System.Drawing.Size(467, 234);
		this.CartridgeSpecsGroupBox.TabIndex = 2;
		this.CartridgeSpecsGroupBox.TabStop = false;
		this.CartridgeSpecsGroupBox.Text = "Bullet Specific Cartridge Specs";
		this.RemoveBulletButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RemoveBulletButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RemoveBulletButton.Location = new System.Drawing.Point(304, 202);
		this.RemoveBulletButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveBulletButton.Name = "RemoveBulletButton";
		this.RemoveBulletButton.Size = new System.Drawing.Size(87, 19);
		this.RemoveBulletButton.TabIndex = 2;
		this.RemoveBulletButton.Text = "Remove Bullet";
		this.RemoveBulletButton.UseVisualStyleBackColor = true;
		this.EditBulletButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditBulletButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditBulletButton.Location = new System.Drawing.Point(190, 202);
		this.EditBulletButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditBulletButton.Name = "EditBulletButton";
		this.EditBulletButton.Size = new System.Drawing.Size(87, 19);
		this.EditBulletButton.TabIndex = 1;
		this.EditBulletButton.Text = "Edit Bullet";
		this.EditBulletButton.UseVisualStyleBackColor = true;
		this.AddBulletButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AddBulletButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AddBulletButton.Location = new System.Drawing.Point(76, 202);
		this.AddBulletButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddBulletButton.Name = "AddBulletButton";
		this.AddBulletButton.Size = new System.Drawing.Size(87, 19);
		this.AddBulletButton.TabIndex = 0;
		this.AddBulletButton.Text = "Add Bullet";
		this.AddBulletButton.UseVisualStyleBackColor = true;
		this.CaliberListBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberListBox.FormattingEnabled = true;
		this.CaliberListBox.HorizontalScrollbar = true;
		this.CaliberListBox.Location = new System.Drawing.Point(7, 20);
		this.CaliberListBox.Name = "CaliberListBox";
		this.CaliberListBox.Size = new System.Drawing.Size(200, 108);
		this.CaliberListBox.Sorted = true;
		this.CaliberListBox.TabIndex = 22;
		this.UsableCartridgeGroup.Controls.Add(this.MakePrimaryButton);
		this.UsableCartridgeGroup.Controls.Add(this.RemoveCartridgeButton);
		this.UsableCartridgeGroup.Controls.Add(this.CaliberListBox);
		this.UsableCartridgeGroup.Controls.Add(this.AddCartridgeButton);
		this.UsableCartridgeGroup.Controls.Add(this.CaliberCombo);
		this.UsableCartridgeGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.UsableCartridgeGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.UsableCartridgeGroup.Location = new System.Drawing.Point(10, 173);
		this.UsableCartridgeGroup.Margin = new System.Windows.Forms.Padding(2);
		this.UsableCartridgeGroup.Name = "UsableCartridgeGroup";
		this.UsableCartridgeGroup.Padding = new System.Windows.Forms.Padding(2);
		this.UsableCartridgeGroup.Size = new System.Drawing.Size(212, 234);
		this.UsableCartridgeGroup.TabIndex = 3;
		this.UsableCartridgeGroup.TabStop = false;
		this.UsableCartridgeGroup.Text = "Usable Cartridges";
		this.MakePrimaryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MakePrimaryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MakePrimaryButton.Location = new System.Drawing.Point(25, 202);
		this.MakePrimaryButton.Margin = new System.Windows.Forms.Padding(2);
		this.MakePrimaryButton.Name = "MakePrimaryButton";
		this.MakePrimaryButton.Size = new System.Drawing.Size(162, 19);
		this.MakePrimaryButton.TabIndex = 23;
		this.MakePrimaryButton.Text = "Make Primary";
		this.MakePrimaryButton.UseVisualStyleBackColor = true;
		this.RemoveCartridgeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RemoveCartridgeButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RemoveCartridgeButton.Location = new System.Drawing.Point(120, 167);
		this.RemoveCartridgeButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveCartridgeButton.Name = "RemoveCartridgeButton";
		this.RemoveCartridgeButton.Size = new System.Drawing.Size(67, 19);
		this.RemoveCartridgeButton.TabIndex = 2;
		this.RemoveCartridgeButton.Text = "Remove";
		this.RemoveCartridgeButton.UseVisualStyleBackColor = true;
		this.AddCartridgeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AddCartridgeButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AddCartridgeButton.Location = new System.Drawing.Point(25, 167);
		this.AddCartridgeButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddCartridgeButton.Name = "AddCartridgeButton";
		this.AddCartridgeButton.Size = new System.Drawing.Size(67, 19);
		this.AddCartridgeButton.TabIndex = 0;
		this.AddCartridgeButton.Text = "Add";
		this.AddCartridgeButton.UseVisualStyleBackColor = true;
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.FirearmCancelButton;
		base.ClientSize = new System.Drawing.Size(681, 454);
		base.ControlBox = false;
		base.Controls.Add(this.UsableCartridgeGroup);
		base.Controls.Add(this.CartridgeSpecsGroupBox);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.FirearmCancelButton);
		base.Controls.Add(this.OKButton);
		base.Controls.Add(this.groupBox2);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cFirearmForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Firearm";
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.CartridgeSpecsGroupBox.ResumeLayout(false);
		this.UsableCartridgeGroup.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
