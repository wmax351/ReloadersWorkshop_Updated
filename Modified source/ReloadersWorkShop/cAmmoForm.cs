using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Controls;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cAmmoForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of firearm for which this ammunition is used.";

	private const string cm_strManufacturerToolTip = "Manufacturer of this ammunition.";

	private const string cm_strCaliberToolTip = "Caliber of this ammunition.";

	private const string cm_strBulletWeightToolTip = "Bullet weight (should be listed on the box).";

	private const string cm_strBulletDiameterToolTip = "Bullet diameter (should be listed on the box).";

	private const string cm_strPartNumberToolTip = "Manufacturer's part number.";

	private const string cm_strBulletTypeToolTip = "Manufacturer's Brand name for the ammunition.";

	private const string cm_strBallisticCoefficientToolTip = "Ballistic Coefficient for the bullet used in this ammunition.";

	private const string cm_strTestListToolTip = "List of tests performed for this ammunition.";

	private const string cm_strAddTestButtonToolTip = "Click to add a test for this ammo.";

	private const string cm_strEditTestButtonToolTip = "Click to edit the selected test.";

	private const string cm_strRemoveTestButtonToolTip = "Click to remove the selected test.";

	private const string cm_strPrintButtonToolTip = "Click to print labels for this ammunition.";

	private bool m_fChanged;

	private bool m_fViewOnly;

	private bool m_fAdd;

	private string m_strOriginalPartNumber = "";

	private double m_dOriginalQuantityOnHand;

	private double m_dOriginalCost;

	private cAmmo m_Ammo;

	private cDataFiles m_DataFiles;

	private cAmmoTestListView m_TestListView;

	private bool m_fInitialized;

	private bool m_fPopulating;

	private ToolTip m_FirearmTypeToolTip = new ToolTip();

	private ToolTip m_ManufacturerToolTip = new ToolTip();

	private ToolTip m_AddTestToolTip = new ToolTip();

	private ToolTip m_EditTestToolTip = new ToolTip();

	private ToolTip m_RemoveTestToolTip = new ToolTip();

	private IContainer components;

	private ComboBox ManufacturerCombo;

	private ComboBox CaliberCombo;

	private GroupBox TestDataGroupBox;

	private cFirearmTypeCombo FirearmTypeCombo;

	private cDoubleValueTextBox BallisticCoefficientTextBox;

	private cDoubleValueTextBox BulletDiameterTextBox;

	private GroupBox BulletDataGroupBox;

	private cTextBox TypeTextBox;

	private cTextBox PartNumberTextBox;

	private GroupBox GeneralGroupBox;

	private cDoubleValueTextBox BulletWeightTextBox;

	private Button InventoryButton;

	private cDoubleValueTextBox CostTextBox;

	private cIntegerValueTextBox QuantityTextBox;

	private Label CostEachLabel;

	private Label CostLabel;

	private Label QuantityLabel;

	private GroupBox InventoryGroupBox;

	private Label DuplicateLabel;

	private Label SectionalDensityLabel;

	private Label BulletWeightMeasurementLabel;

	private Label BulletDiameterMeasurementLabel;

	private CheckBox ReloadCheckBox;

	private cCancelButton FormCancelButton;

	private Label BulletWeightFieldLabel;

	private Label BallisticCoefficientFieldLabel;

	private Label BulletDiameterFieldLabel;

	private Label SectionalDensityFieldLabel;

	private Label ShellLengthMeasurementLabel;

	private cOKButton OKButton;

	private cButton PrintButton;

	private cButton RemoveTestButton;

	private cButton EditTestButton;

	private cButton AddTestButton;

	public cAmmo Ammo => m_Ammo;

	public cAmmoForm(cAmmo Ammo, cDataFiles Datafiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = Datafiles;
		m_fViewOnly = fViewOnly;
		if (Ammo == null)
		{
			if (fViewOnly)
			{
				return;
			}
			m_fAdd = true;
			if (m_DataFiles.Preferences.LastAmmo == null)
			{
				m_Ammo = new cAmmo();
			}
			else
			{
				m_Ammo = new cAmmo(m_DataFiles.Preferences.LastAmmo);
				m_Ammo.PartNumber = "";
				m_Ammo.Type = "";
				m_Ammo.BallisticCoefficient = 0.0;
				m_Ammo.BatchID = 0;
				m_Ammo.Reload = false;
				m_Ammo.Archived = false;
				m_Ammo.ResetAllInventoryData();
				m_Ammo.TestList.Clear();
				OKButton.ButtonType = cOKButton.eButtonTypes.Add;
			}
		}
		else
		{
			m_Ammo = new cAmmo(Ammo);
		}
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, FormCancelButton.Location.Y + FormCancelButton.Height + 20);
		m_strOriginalPartNumber = m_Ammo.PartNumber;
		m_dOriginalCost = m_Ammo.Cost;
		m_dOriginalQuantityOnHand = m_Ammo.QuantityOnHand;
		Initialize();
		SetInputParameters();
		PopulateComboBoxes();
		SetFirearmType();
		PopulateAmmoData();
		UpdateButtons();
		m_fInitialized = true;
	}

	private void AddTest(cAmmoTest AmmoTest)
	{
		m_Ammo.TestList.Add(AmmoTest);
		m_fChanged = true;
		m_TestListView.AddAmmoTest(AmmoTest, fSelect: true);
	}

	private void Initialize()
	{
		FirearmTypeCombo.ShowToolTips = cPreferences.StaticPreferences.ToolTips;
		OKButton.ShowToolTips = cPreferences.StaticPreferences.ToolTips;
		FormCancelButton.ShowToolTips = cPreferences.StaticPreferences.ToolTips;
		if (!m_fViewOnly)
		{
			OKButton.Visible = true;
			if (m_fAdd)
			{
				OKButton.ButtonType = cOKButton.eButtonTypes.Add;
			}
			else
			{
				OKButton.ButtonType = cOKButton.eButtonTypes.Update;
			}
			int num = Size.Width / 2 - (OKButton.Width + PrintButton.Width + FormCancelButton.Width + 40) / 2;
			OKButton.Location = new Point(num, OKButton.Location.Y);
			num += OKButton.Width + 20;
			PrintButton.Location = new Point(num, PrintButton.Location.Y);
			num += PrintButton.Width + 20;
			FormCancelButton.Location = new Point(num, FormCancelButton.Location.Y);
			FormCancelButton.ButtonType = cCancelButton.eButtonTypes.Cancel;
		}
		else
		{
			OKButton.Visible = false;
			int num2 = Size.Width / 2 - (PrintButton.Width + FormCancelButton.Width + 20) / 2;
			PrintButton.Location = new Point(num2, PrintButton.Location.Y);
			num2 += PrintButton.Width + 20;
			FormCancelButton.Location = new Point(num2, FormCancelButton.Location.Y);
			FormCancelButton.ButtonType = cCancelButton.eButtonTypes.Close;
		}
		m_TestListView = new cAmmoTestListView(m_DataFiles, m_Ammo);
		m_TestListView.Location = new Point(6, 20);
		m_TestListView.Size = new Size(TestDataGroupBox.Width - 12, AddTestButton.Location.Y - m_TestListView.Location.Y - 6);
		m_TestListView.TabIndex = 0;
		TestDataGroupBox.Controls.Add(m_TestListView);
		if (!m_fViewOnly)
		{
			FirearmTypeCombo.Enabled = m_fAdd && m_Ammo.TestList.Count == 0;
			ManufacturerCombo.Enabled = m_Ammo.TestList.Count == 0;
			CaliberCombo.Enabled = m_Ammo.TestList.Count == 0;
			BulletDiameterTextBox.Enabled = m_Ammo.TestList.Count == 0;
			BulletWeightTextBox.Enabled = m_Ammo.TestList.Count == 0;
			if (m_Ammo.TestList.Count == 0)
			{
				FirearmTypeCombo.SelectedIndexChanged += OnFirearmTypeSelected;
				ManufacturerCombo.SelectedIndexChanged += OnManufacturerSelected;
				CaliberCombo.SelectedIndexChanged += OnCaliberSelected;
				BulletDiameterTextBox.TextChanged += OnBulletDiameterChanged;
				BulletWeightTextBox.TextChanged += OnWeightChanged;
			}
			PartNumberTextBox.TextChanged += OnPartNumberChanged;
			ReloadCheckBox.Click += OnReloadClicked;
			TypeTextBox.TextChanged += OnTypeChanged;
			BallisticCoefficientTextBox.TextChanged += OnBallisticCoefficientChanged;
			QuantityTextBox.TextChanged += OnQuantityChanged;
			CostTextBox.TextChanged += OnPriceChanged;
			m_TestListView.SelectedIndexChanged += OnTestSelected;
			AddTestButton.Click += OnAddTest;
			EditTestButton.Click += OnEditTest;
			RemoveTestButton.Click += OnRemoveTest;
			OKButton.Click += OnOKClicked;
		}
		else
		{
			FirearmTypeCombo.Enabled = false;
			PartNumberTextBox.ReadOnly = true;
			ReloadCheckBox.Enabled = false;
			TypeTextBox.ReadOnly = true;
			BallisticCoefficientTextBox.ReadOnly = true;
			BulletDiameterTextBox.ReadOnly = true;
			BulletWeightTextBox.ReadOnly = true;
			QuantityTextBox.ReadOnly = true;
			CostTextBox.ReadOnly = true;
			AddTestButton.Enabled = false;
			EditTestButton.Enabled = false;
			RemoveTestButton.Enabled = false;
		}
		PrintButton.Click += OnPrintClicked;
		InventoryButton.Click += OnInventoryClicked;
		if (m_DataFiles.Preferences.TrackInventory)
		{
			QuantityLabel.Text = "Qty on Hand:";
			QuantityTextBox.BorderStyle = BorderStyle.None;
			QuantityTextBox.Font = new Font(QuantityTextBox.Font, FontStyle.Bold);
			QuantityTextBox.Location = new Point(QuantityTextBox.Location.X, QuantityTextBox.Location.Y + 3);
			QuantityTextBox.Enabled = false;
			CostTextBox.BorderStyle = BorderStyle.None;
			CostTextBox.Font = new Font(CostTextBox.Font, FontStyle.Bold);
			CostTextBox.TextAlign = HorizontalAlignment.Left;
			CostTextBox.Location = new Point(CostTextBox.Location.X, CostTextBox.Location.Y + 3);
			CostTextBox.Enabled = false;
			InventoryGroupBox.Text = "Inventory Info";
			CostLabel.Text = "Value:";
		}
		else
		{
			InventoryButton.Visible = false;
			CostLabel.Text = $"Cost ({m_DataFiles.Preferences.Currency}):";
		}
		string text;
		if (m_fAdd)
		{
			text = "Add";
			m_fChanged = true;
		}
		else
		{
			text = ((!m_fViewOnly) ? "Edit" : "View");
			m_fChanged = false;
		}
		text += " Ammo";
		Text = text;
		SetStaticToolTips();
	}

	private void OnAddTest(object sender, EventArgs e)
	{
		cAmmoTestForm cAmmoTestForm2 = new cAmmoTestForm(m_Ammo, null, m_DataFiles);
		if (cAmmoTestForm2.ShowDialog() == DialogResult.OK)
		{
			cAmmoTest ammoTest = cAmmoTestForm2.AmmoTest;
			m_fChanged = true;
			AddTest(ammoTest);
			UpdateButtons();
		}
	}

	private void OnBallisticCoefficientChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Ammo.BallisticCoefficient = BallisticCoefficientTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnBulletDiameterChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Ammo.BulletDiameter = cDataFiles.MetricToStandard(BulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
			SetSectionalDensity();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnCaliberSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cCaliber cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
			if (cCaliber2.CompareTo(m_Ammo.Caliber) != 0)
			{
				m_fChanged = true;
				m_Ammo.Caliber = cCaliber2;
				m_Ammo.PartNumber = "";
				m_Ammo.Type = "";
				m_Ammo.BallisticCoefficient = 0.0;
				PopulateAmmoData();
				m_DataFiles.Preferences.LastAmmoCaliber = m_Ammo.Caliber;
				m_fChanged = true;
				UpdateButtons();
			}
		}
	}

	private void OnEditTest(object sender, EventArgs e)
	{
		cAmmoTest cAmmoTest2 = (cAmmoTest)m_TestListView.SelectedItems[0].Tag;
		cAmmoTestForm cAmmoTestForm2 = new cAmmoTestForm(m_Ammo, cAmmoTest2, m_DataFiles);
		if (cAmmoTestForm2.ShowDialog(this) == DialogResult.OK)
		{
			cAmmoTest ammoTest = cAmmoTestForm2.AmmoTest;
			UpdateTest(cAmmoTest2, ammoTest);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnFirearmTypeSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating && m_Ammo.FirearmType != FirearmTypeCombo.Value)
		{
			m_Ammo.FirearmType = FirearmTypeCombo.Value;
			m_fChanged = true;
			PopulateCaliberCombo();
			m_Ammo.Caliber = (cCaliber)CaliberCombo.SelectedItem;
			m_Ammo.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
			SetFirearmType();
			PopulateBulletData();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnInventoryClicked(object sender, EventArgs e)
	{
		cInventoryForm cInventoryForm2 = new cInventoryForm(m_Ammo, m_DataFiles, m_fViewOnly);
		cInventoryForm2.ShowDialog();
		if (!m_fChanged)
		{
			m_fChanged = cInventoryForm2.Changed;
		}
		PopulateInventoryData();
		UpdateButtons();
	}

	private void OnManufacturerSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cManufacturer cManufacturer2 = (cManufacturer)ManufacturerCombo.SelectedItem;
			if (cManufacturer2 != null && cManufacturer2.CompareTo(m_Ammo.Manufacturer) != 0)
			{
				m_fChanged = true;
				m_Ammo.Manufacturer = cManufacturer2;
				m_Ammo.PartNumber = "";
				m_Ammo.Type = "";
				PopulateAmmoData();
				m_DataFiles.Preferences.LastAmmoManufacturer = m_Ammo.Manufacturer;
				m_fChanged = true;
				UpdateButtons();
			}
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		m_DataFiles.Preferences.LastAmmoCaliber = m_Ammo.Caliber;
		m_DataFiles.Preferences.LastAmmoManufacturer = m_Ammo.Manufacturer;
	}

	private void OnPartNumberChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Ammo.PartNumber = PartNumberTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnPriceChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Ammo.Cost = CostTextBox.Value;
			SetCostEach();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnPrintClicked(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		cAmmoPrintForm cAmmoPrintForm2 = new cAmmoPrintForm(m_Ammo, m_DataFiles);
		Cursor = Cursors.Default;
		cAmmoPrintForm2.ShowDialog();
	}

	private void OnReloadClicked(object sender, EventArgs e)
	{
		m_Ammo.Reload = ReloadCheckBox.Checked;
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnQuantityChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Ammo.Quantity = QuantityTextBox.Value;
			m_fChanged = true;
			SetCostEach();
			UpdateButtons();
		}
	}

	private void OnRemoveTest(object sender, EventArgs e)
	{
		if (MessageBox.Show(this, "Are you SURE you wish to delete this test?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			cAmmoTest item = (cAmmoTest)m_TestListView.SelectedItems[0].Tag;
			m_TestListView.Items.Remove(m_TestListView.SelectedItems[0]);
			m_Ammo.TestList.Remove(item);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnTestSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			UpdateButtons();
		}
	}

	private void OnTypeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Ammo.Type = TypeTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnWeightChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Ammo.BulletWeight = cDataFiles.MetricToStandard(BulletWeightTextBox.Value, (m_Ammo.FirearmType != cFirearm.eFireArmType.Shotgun) ? cDataFiles.eDataType.BulletWeight : cDataFiles.eDataType.ShotWeight);
			SetSectionalDensity();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void PopulateAmmoData()
	{
		PopulateBulletData();
		SetCosts();
		m_TestListView.Populate();
	}

	private void PopulateBulletData()
	{
		m_fPopulating = true;
		if (m_Ammo.Manufacturer == null)
		{
			m_Ammo.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
		}
		if (m_Ammo.Caliber == null)
		{
			m_Ammo.Caliber = (cCaliber)CaliberCombo.SelectedItem;
		}
		PartNumberTextBox.Value = m_Ammo.PartNumber;
		TypeTextBox.Value = m_Ammo.Type;
		ReloadCheckBox.Checked = m_Ammo.Reload;
		if (m_Ammo.BulletWeight == 0.0 && m_Ammo.Caliber != null)
		{
			m_Ammo.BulletWeight = m_Ammo.Caliber.MinBulletWeight;
		}
		if (m_Ammo.FirearmType == cFirearm.eFireArmType.Shotgun && m_Ammo.BallisticCoefficient == 0.0 && m_Ammo.Caliber != null)
		{
			m_Ammo.BallisticCoefficient = m_Ammo.Caliber.CaseTrimLength;
		}
		BulletDiameterTextBox.Value = cDataFiles.StandardToMetric(m_Ammo.BulletDiameter, cDataFiles.eDataType.Dimension);
		BulletWeightTextBox.Value = cDataFiles.StandardToMetric(m_Ammo.BulletWeight, cDataFiles.eDataType.BulletWeight);
		BallisticCoefficientTextBox.Value = m_Ammo.BallisticCoefficient;
		if (m_Ammo.FirearmType != cFirearm.eFireArmType.Shotgun)
		{
			SetSectionalDensity();
		}
		m_fPopulating = false;
	}

	private void PopulateCaliberCombo()
	{
		m_fPopulating = true;
		cCaliber.CurrentFirearmType = FirearmTypeCombo.Value;
		CaliberCombo.Items.Clear();
		cCaliber cCaliber2 = null;
		if (m_fViewOnly)
		{
			if (m_Ammo.Caliber != null)
			{
				CaliberCombo.Items.Add(m_Ammo.Caliber);
			}
		}
		else
		{
			foreach (cCaliber caliber in m_DataFiles.CaliberList)
			{
				if ((!m_DataFiles.Preferences.HideUncheckedCalibers || caliber.Checked) && caliber.FirearmType == FirearmTypeCombo.Value)
				{
					CaliberCombo.Items.Add(caliber);
					if (caliber.CompareTo(m_Ammo.Caliber) == 0)
					{
						cCaliber2 = caliber;
					}
				}
			}
		}
		if (cCaliber2 != null)
		{
			CaliberCombo.SelectedItem = cCaliber2;
		}
		else if (m_DataFiles.Preferences.LastAmmoCaliber != null)
		{
			CaliberCombo.SelectedItem = m_DataFiles.Preferences.LastAmmoCaliber;
		}
		if (CaliberCombo.SelectedIndex == -1 && CaliberCombo.Items.Count > 0)
		{
			CaliberCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateManufacturerCombo();
	}

	private void PopulateComboBoxes()
	{
		m_fPopulating = true;
		FirearmTypeCombo.Value = m_Ammo.FirearmType;
		m_fPopulating = false;
		PopulateCaliberCombo();
	}

	private void PopulateInventoryData()
	{
		QuantityTextBox.Value = (int)m_DataFiles.SupplyQuantity(m_Ammo);
		CostTextBox.Value = m_DataFiles.SupplyCost(m_Ammo);
		if (m_DataFiles.Preferences.TrackInventory)
		{
			CostTextBox.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCost(m_Ammo):F2}";
		}
		SetCostEach();
	}

	private void PopulateManufacturerCombo()
	{
		m_fPopulating = true;
		ManufacturerCombo.Items.Clear();
		cManufacturer cManufacturer2 = null;
		if (m_fViewOnly)
		{
			if (m_Ammo.Manufacturer != null)
			{
				ManufacturerCombo.Items.Add(m_Ammo.Manufacturer);
			}
			if (ManufacturerCombo.Items.Count > 0)
			{
				ManufacturerCombo.SelectedIndex = 0;
			}
		}
		else
		{
			foreach (cManufacturer manufacturer in m_DataFiles.ManufacturerList)
			{
				if (!m_fAdd || !(manufacturer.Name == "Batch Editor"))
				{
					if (manufacturer.Ammo)
					{
						ManufacturerCombo.Items.Add(manufacturer);
					}
					if (manufacturer.CompareTo(m_Ammo.Manufacturer) == 0)
					{
						cManufacturer2 = manufacturer;
					}
				}
			}
			if (cManufacturer2 == null)
			{
				if (m_DataFiles.Preferences.LastAmmoManufacturer != null)
				{
					ManufacturerCombo.SelectedItem = m_DataFiles.Preferences.LastAmmoManufacturer;
				}
			}
			else
			{
				ManufacturerCombo.SelectedItem = cManufacturer2;
			}
			if (ManufacturerCombo.SelectedIndex < 0 && ManufacturerCombo.Items.Count > 0)
			{
				ManufacturerCombo.SelectedIndex = 0;
				m_Ammo.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
			}
		}
		m_fPopulating = false;
	}

	private void SetCostEach()
	{
		CostEachLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(m_Ammo):F2}";
	}

	private void SetCosts()
	{
		m_fPopulating = true;
		QuantityTextBox.Value = (int)m_DataFiles.SupplyQuantity(m_Ammo);
		CostTextBox.Value = m_DataFiles.SupplyCost(m_Ammo);
		CostEachLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(m_Ammo):F2}";
		m_fPopulating = false;
	}

	private void SetFirearmType()
	{
		bool flag = FirearmTypeCombo.Value == cFirearm.eFireArmType.Shotgun;
		SectionalDensityFieldLabel.Visible = !flag;
		SectionalDensityLabel.Visible = !flag;
		BulletDiameterTextBox.NumDecimals = m_DataFiles.Preferences.DimensionDecimals;
		BulletDiameterTextBox.MaxLength = m_DataFiles.Preferences.DimensionDecimals + 2;
		if (flag)
		{
			BulletDataGroupBox.Text = "Shot Data";
			BulletDiameterFieldLabel.Text = "Shot Size:";
			BulletDiameterMeasurementLabel.Visible = false;
			BulletWeightFieldLabel.Text = "Shot Weight:";
			cDataFiles.MetricLabel(BulletWeightMeasurementLabel, cDataFiles.eDataType.ShotWeight);
			BulletWeightTextBox.NumDecimals = m_DataFiles.Preferences.ShotWeightDecimals;
			BulletWeightTextBox.MaxLength = m_DataFiles.Preferences.ShotWeightDecimals + 3;
			BallisticCoefficientFieldLabel.Text = "Shell Length:";
			BallisticCoefficientTextBox.NumDecimals = m_DataFiles.Preferences.DimensionDecimals;
			BallisticCoefficientTextBox.MaxLength = m_DataFiles.Preferences.DimensionDecimals + 3;
			ShellLengthMeasurementLabel.Visible = true;
			cDataFiles.MetricLabel(ShellLengthMeasurementLabel, cDataFiles.eDataType.Dimension);
			TestDataGroupBox.Visible = false;
			InventoryGroupBox.Location = new Point(InventoryGroupBox.Location.X, BulletDataGroupBox.Location.Y + BulletDataGroupBox.Height + 6);
		}
		else
		{
			BulletDataGroupBox.Text = "Bullet Data";
			BulletDiameterFieldLabel.Text = "Bullet Diameter:";
			BulletDiameterMeasurementLabel.Visible = true;
			cDataFiles.MetricLabel(BulletDiameterMeasurementLabel, cDataFiles.eDataType.Dimension);
			BulletWeightFieldLabel.Text = "Bullet Weight:";
			cDataFiles.MetricLabel(BulletWeightMeasurementLabel, cDataFiles.eDataType.BulletWeight);
			BulletWeightTextBox.NumDecimals = m_DataFiles.Preferences.BulletWeightDecimals;
			BulletWeightTextBox.MaxLength = m_DataFiles.Preferences.BulletWeightDecimals + 4;
			BallisticCoefficientFieldLabel.Text = "Ballistic Coefficient:";
			BallisticCoefficientTextBox.NumDecimals = 3;
			BallisticCoefficientTextBox.MaxLength = 5;
			ShellLengthMeasurementLabel.Visible = false;
			TestDataGroupBox.Visible = true;
			InventoryGroupBox.Location = new Point(InventoryGroupBox.Location.X, TestDataGroupBox.Location.Y + TestDataGroupBox.Height + 6);
		}
		OKButton.Location = new Point(OKButton.Location.X, InventoryGroupBox.Location.Y + InventoryGroupBox.Height + 10);
		PrintButton.Location = new Point(PrintButton.Location.X, OKButton.Location.Y);
		FormCancelButton.Location = new Point(FormCancelButton.Location.X, OKButton.Location.Y);
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, FormCancelButton.Location.Y + FormCancelButton.Height + 20);
	}

	private void SetInputParameters()
	{
		cDataFiles.SetMetricLabel(BulletWeightMeasurementLabel, cDataFiles.eDataType.BulletWeight);
		cDataFiles.SetMetricLabel(BulletDiameterMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(BulletDiameterTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(BulletWeightTextBox, cDataFiles.eDataType.BulletWeight);
	}

	private void SetMinMax()
	{
		if (m_Ammo.Caliber == null)
		{
			m_Ammo.Caliber = (cCaliber)CaliberCombo.SelectedItem;
		}
		if (m_Ammo.Caliber != null)
		{
			BulletWeightTextBox.MinValue = cDataFiles.StandardToMetric(m_Ammo.Caliber.MinBulletWeight, cDataFiles.eDataType.BulletWeight);
			BulletWeightTextBox.MaxValue = cDataFiles.StandardToMetric(m_Ammo.Caliber.MaxBulletWeight, cDataFiles.eDataType.BulletWeight);
			BulletDiameterTextBox.MinValue = cDataFiles.StandardToMetric(m_Ammo.Caliber.MinBulletDiameter, cDataFiles.eDataType.Dimension);
			BulletDiameterTextBox.MaxValue = cDataFiles.StandardToMetric(m_Ammo.Caliber.MaxBulletDiameter, cDataFiles.eDataType.Dimension);
		}
	}

	private void SetSectionalDensity()
	{
		if (m_Ammo.FirearmType != cFirearm.eFireArmType.Shotgun)
		{
			SectionalDensityLabel.Text = $"{cBullet.CalculateSectionalDensity(m_Ammo.BulletDiameter, m_Ammo.BulletWeight):F3}";
		}
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			FirearmTypeCombo.ToolTip = "Type of firearm for which this ammunition is used.";
			m_ManufacturerToolTip.ShowAlways = true;
			m_ManufacturerToolTip.RemoveAll();
			m_ManufacturerToolTip.SetToolTip(ManufacturerCombo, "Manufacturer of this ammunition.");
			BulletDiameterTextBox.ToolTip = "Bullet diameter (should be listed on the box).";
			BulletWeightTextBox.ToolTip = "Bullet weight (should be listed on the box).";
			PartNumberTextBox.ToolTip = "Manufacturer's part number.";
			TypeTextBox.ToolTip = "Manufacturer's Brand name for the ammunition.";
			BallisticCoefficientTextBox.ToolTip = "Ballistic Coefficient for the bullet used in this ammunition.";
			m_TestListView.ToolTip = "List of tests performed for this ammunition.";
			AddTestButton.ToolTip = "Click to add a test for this ammo.";
			EditTestButton.ToolTip = "Click to edit the selected test.";
			RemoveTestButton.ToolTip = "Click to remove the selected test.";
			PrintButton.ToolTip = "Click to print labels for this ammunition.";
		}
	}

	private void UpdateButtons()
	{
		if (m_fViewOnly)
		{
			return;
		}
		bool enabled = m_fChanged;
		bool enabled2 = true;
		SetMinMax();
		_ = QuantityTextBox.Value;
		_ = CostTextBox.Value;
		string text = "Manufacturer of this ammunition.";
		if (ManufacturerCombo.SelectedIndex == -1)
		{
			enabled = false;
			enabled2 = false;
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
		if (!PartNumberTextBox.ValueOK)
		{
			enabled = false;
			enabled2 = false;
		}
		_ = (cManufacturer)ManufacturerCombo.SelectedItem;
		text = "Manufacturer's part number.";
		bool visible = false;
		if ((m_fAdd || m_Ammo.PartNumber != m_strOriginalPartNumber) && ManufacturerCombo.SelectedIndex != -1)
		{
			foreach (cAmmo ammo in m_DataFiles.AmmoList)
			{
				if (m_Ammo.CompareTo(ammo) == 0)
				{
					visible = true;
					break;
				}
			}
		}
		DuplicateLabel.Visible = visible;
		if (!TypeTextBox.ValueOK)
		{
			enabled = false;
			enabled2 = false;
		}
		if (!BulletDiameterTextBox.ValueOK)
		{
			enabled = false;
			enabled2 = false;
		}
		if (!BallisticCoefficientTextBox.ValueOK)
		{
			enabled = false;
			enabled2 = false;
		}
		if (!BulletWeightTextBox.ValueOK)
		{
			enabled = false;
			enabled2 = false;
		}
		AddTestButton.Enabled = !m_fViewOnly;
		EditTestButton.Enabled = m_TestListView.SelectedItems.Count > 0;
		if (m_TestListView.SelectedItems.Count > 0)
		{
			cAmmoTest cAmmoTest2 = (cAmmoTest)m_TestListView.SelectedItems[0].Tag;
			if (cAmmoTest2 != null)
			{
				if (cAmmoTest2.Firearm == null)
				{
					RemoveTestButton.Enabled = false;
				}
				else
				{
					RemoveTestButton.Enabled = true;
				}
				foreach (cFirearm firearm in m_DataFiles.FirearmList)
				{
					if (firearm.HasCaliber(m_Ammo.Caliber))
					{
						AddTestButton.Enabled = !m_fViewOnly;
						break;
					}
				}
			}
			else
			{
				RemoveTestButton.Enabled = false;
			}
		}
		else
		{
			RemoveTestButton.Enabled = false;
		}
		OKButton.Enabled = enabled;
		PrintButton.Enabled = enabled2;
	}

	private void UpdateTest(cAmmoTest OldAmmoTest, cAmmoTest NewAmmoTest)
	{
		foreach (cAmmoTest test in m_Ammo.TestList)
		{
			if (test.CompareTo(OldAmmoTest) == 0)
			{
				test.Ammo = NewAmmoTest.Ammo;
				test.Firearm = NewAmmoTest.Firearm;
				test.TestDate = NewAmmoTest.TestDate;
				test.BarrelLength = NewAmmoTest.BarrelLength;
				test.Twist = NewAmmoTest.Twist;
				test.NumRounds = NewAmmoTest.NumRounds;
				test.MuzzleVelocity = NewAmmoTest.MuzzleVelocity;
				test.BestGroup = NewAmmoTest.BestGroup;
				test.BestGroupRange = NewAmmoTest.BestGroupRange;
				test.Notes = NewAmmoTest.Notes;
				test.TestShotList = NewAmmoTest.TestShotList;
				m_TestListView.UpdateAmmoTest(test, fSelect: true);
				return;
			}
		}
		AddTest(NewAmmoTest);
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
		this.BulletWeightFieldLabel = new System.Windows.Forms.Label();
		this.BallisticCoefficientFieldLabel = new System.Windows.Forms.Label();
		this.BulletDiameterFieldLabel = new System.Windows.Forms.Label();
		this.SectionalDensityFieldLabel = new System.Windows.Forms.Label();
		this.BulletWeightMeasurementLabel = new System.Windows.Forms.Label();
		this.BulletDiameterMeasurementLabel = new System.Windows.Forms.Label();
		this.InventoryGroupBox = new System.Windows.Forms.GroupBox();
		this.InventoryButton = new System.Windows.Forms.Button();
		this.CostTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.QuantityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.CostEachLabel = new System.Windows.Forms.Label();
		this.CostLabel = new System.Windows.Forms.Label();
		this.QuantityLabel = new System.Windows.Forms.Label();
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.ReloadCheckBox = new System.Windows.Forms.CheckBox();
		this.DuplicateLabel = new System.Windows.Forms.Label();
		this.TypeTextBox = new CommonLib.Controls.cTextBox();
		this.PartNumberTextBox = new CommonLib.Controls.cTextBox();
		this.CaliberCombo = new System.Windows.Forms.ComboBox();
		this.ManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.TestDataGroupBox = new System.Windows.Forms.GroupBox();
		this.RemoveTestButton = new CommonLib.Controls.cButton();
		this.EditTestButton = new CommonLib.Controls.cButton();
		this.AddTestButton = new CommonLib.Controls.cButton();
		this.BulletDataGroupBox = new System.Windows.Forms.GroupBox();
		this.ShellLengthMeasurementLabel = new System.Windows.Forms.Label();
		this.SectionalDensityLabel = new System.Windows.Forms.Label();
		this.BulletWeightTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BallisticCoefficientTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BulletDiameterTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.FormCancelButton = new CommonLib.Controls.cCancelButton();
		this.OKButton = new CommonLib.Controls.cOKButton();
		this.PrintButton = new CommonLib.Controls.cButton();
		this.FirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		this.InventoryGroupBox.SuspendLayout();
		this.GeneralGroupBox.SuspendLayout();
		this.TestDataGroupBox.SuspendLayout();
		this.BulletDataGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(6, 79);
		label.Name = "label1";
		label.Size = new System.Drawing.Size(73, 13);
		label.TabIndex = 0;
		label.Text = "Manufacturer:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(8, 25);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(71, 13);
		label2.TabIndex = 3;
		label2.Text = "Firearm Type:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(10, 106);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(69, 13);
		label3.TabIndex = 4;
		label3.Text = "Part Number:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(37, 52);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(42, 13);
		label4.TabIndex = 6;
		label4.Text = "Caliber:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(45, 132);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(34, 13);
		label5.TabIndex = 8;
		label5.Text = "Type:";
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(359, 32);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label16";
		label6.Size = new System.Drawing.Size(67, 13);
		label6.TabIndex = 19;
		label6.Text = "Cost Each:";
		label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.BulletWeightFieldLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletWeightFieldLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletWeightFieldLabel.Location = new System.Drawing.Point(20, 30);
		this.BulletWeightFieldLabel.Name = "BulletWeightFieldLabel";
		this.BulletWeightFieldLabel.Size = new System.Drawing.Size(74, 13);
		this.BulletWeightFieldLabel.TabIndex = 10;
		this.BulletWeightFieldLabel.Text = "Bullet Weight:";
		this.BulletWeightFieldLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.BallisticCoefficientFieldLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticCoefficientFieldLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BallisticCoefficientFieldLabel.Location = new System.Drawing.Point(197, 30);
		this.BallisticCoefficientFieldLabel.Name = "BallisticCoefficientFieldLabel";
		this.BallisticCoefficientFieldLabel.Size = new System.Drawing.Size(98, 13);
		this.BallisticCoefficientFieldLabel.TabIndex = 12;
		this.BallisticCoefficientFieldLabel.Text = "Ballistic Coefficient:";
		this.BallisticCoefficientFieldLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.BulletDiameterFieldLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDiameterFieldLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletDiameterFieldLabel.Location = new System.Drawing.Point(13, 56);
		this.BulletDiameterFieldLabel.Name = "BulletDiameterFieldLabel";
		this.BulletDiameterFieldLabel.Size = new System.Drawing.Size(81, 13);
		this.BulletDiameterFieldLabel.TabIndex = 16;
		this.BulletDiameterFieldLabel.Text = "Bullet Diameter:";
		this.BulletDiameterFieldLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.SectionalDensityFieldLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SectionalDensityFieldLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SectionalDensityFieldLabel.Location = new System.Drawing.Point(203, 56);
		this.SectionalDensityFieldLabel.Name = "SectionalDensityFieldLabel";
		this.SectionalDensityFieldLabel.Size = new System.Drawing.Size(92, 13);
		this.SectionalDensityFieldLabel.TabIndex = 18;
		this.SectionalDensityFieldLabel.Text = "Sectional Density:";
		this.SectionalDensityFieldLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.BulletWeightMeasurementLabel.AutoSize = true;
		this.BulletWeightMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletWeightMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletWeightMeasurementLabel.Location = new System.Drawing.Point(144, 30);
		this.BulletWeightMeasurementLabel.Name = "BulletWeightMeasurementLabel";
		this.BulletWeightMeasurementLabel.Size = new System.Drawing.Size(19, 13);
		this.BulletWeightMeasurementLabel.TabIndex = 14;
		this.BulletWeightMeasurementLabel.Text = "gr.";
		this.BulletDiameterMeasurementLabel.AutoSize = true;
		this.BulletDiameterMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDiameterMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletDiameterMeasurementLabel.Location = new System.Drawing.Point(144, 56);
		this.BulletDiameterMeasurementLabel.Name = "BulletDiameterMeasurementLabel";
		this.BulletDiameterMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.BulletDiameterMeasurementLabel.TabIndex = 17;
		this.BulletDiameterMeasurementLabel.Text = "in.";
		this.InventoryGroupBox.Controls.Add(this.InventoryButton);
		this.InventoryGroupBox.Controls.Add(this.CostTextBox);
		this.InventoryGroupBox.Controls.Add(this.QuantityTextBox);
		this.InventoryGroupBox.Controls.Add(this.CostEachLabel);
		this.InventoryGroupBox.Controls.Add(label6);
		this.InventoryGroupBox.Controls.Add(this.CostLabel);
		this.InventoryGroupBox.Controls.Add(this.QuantityLabel);
		this.InventoryGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.InventoryGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.InventoryGroupBox.Location = new System.Drawing.Point(11, 444);
		this.InventoryGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.InventoryGroupBox.Name = "InventoryGroupBox";
		this.InventoryGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.InventoryGroupBox.Size = new System.Drawing.Size(515, 99);
		this.InventoryGroupBox.TabIndex = 3;
		this.InventoryGroupBox.TabStop = false;
		this.InventoryGroupBox.Text = "Pricing";
		this.InventoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.InventoryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.InventoryButton.Location = new System.Drawing.Point(168, 58);
		this.InventoryButton.Margin = new System.Windows.Forms.Padding(2);
		this.InventoryButton.Name = "InventoryButton";
		this.InventoryButton.Size = new System.Drawing.Size(179, 32);
		this.InventoryButton.TabIndex = 2;
		this.InventoryButton.Text = "Inventory Totals && Activity";
		this.InventoryButton.UseVisualStyleBackColor = true;
		this.CostTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CostTextBox.Location = new System.Drawing.Point(271, 29);
		this.CostTextBox.MaxLength = 7;
		this.CostTextBox.MaxValue = 0.0;
		this.CostTextBox.MinValue = 0.0;
		this.CostTextBox.Name = "CostTextBox";
		this.CostTextBox.NumDecimals = 2;
		this.CostTextBox.Size = new System.Drawing.Size(56, 20);
		this.CostTextBox.TabIndex = 1;
		this.CostTextBox.Text = "0.00";
		this.CostTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.CostTextBox.ToolTip = "";
		this.CostTextBox.Value = 0.0;
		this.CostTextBox.ZeroAllowed = true;
		this.QuantityTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.QuantityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.QuantityTextBox.Location = new System.Drawing.Point(130, 29);
		this.QuantityTextBox.MaxLength = 5;
		this.QuantityTextBox.MaxValue = 0;
		this.QuantityTextBox.MinValue = 0;
		this.QuantityTextBox.Name = "QuantityTextBox";
		this.QuantityTextBox.Required = false;
		this.QuantityTextBox.Size = new System.Drawing.Size(56, 20);
		this.QuantityTextBox.TabIndex = 0;
		this.QuantityTextBox.Text = "0";
		this.QuantityTextBox.ToolTip = "";
		this.QuantityTextBox.Value = 0;
		this.CostEachLabel.AutoSize = true;
		this.CostEachLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CostEachLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.CostEachLabel.Location = new System.Drawing.Point(430, 32);
		this.CostEachLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CostEachLabel.Name = "CostEachLabel";
		this.CostEachLabel.Size = new System.Drawing.Size(39, 13);
		this.CostEachLabel.TabIndex = 16;
		this.CostEachLabel.Text = "$0.00";
		this.CostEachLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CostLabel.Location = new System.Drawing.Point(202, 32);
		this.CostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CostLabel.Name = "CostLabel";
		this.CostLabel.Size = new System.Drawing.Size(64, 13);
		this.CostLabel.TabIndex = 18;
		this.CostLabel.Text = "Cost:";
		this.CostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.QuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.QuantityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.QuantityLabel.Location = new System.Drawing.Point(28, 32);
		this.QuantityLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.QuantityLabel.Name = "QuantityLabel";
		this.QuantityLabel.Size = new System.Drawing.Size(97, 13);
		this.QuantityLabel.TabIndex = 17;
		this.QuantityLabel.Text = "Box of:";
		this.QuantityLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.GeneralGroupBox.Controls.Add(this.ReloadCheckBox);
		this.GeneralGroupBox.Controls.Add(this.DuplicateLabel);
		this.GeneralGroupBox.Controls.Add(this.TypeTextBox);
		this.GeneralGroupBox.Controls.Add(this.PartNumberTextBox);
		this.GeneralGroupBox.Controls.Add(this.FirearmTypeCombo);
		this.GeneralGroupBox.Controls.Add(label5);
		this.GeneralGroupBox.Controls.Add(this.CaliberCombo);
		this.GeneralGroupBox.Controls.Add(label4);
		this.GeneralGroupBox.Controls.Add(label3);
		this.GeneralGroupBox.Controls.Add(label2);
		this.GeneralGroupBox.Controls.Add(this.ManufacturerCombo);
		this.GeneralGroupBox.Controls.Add(label);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(12, 12);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Size = new System.Drawing.Size(515, 164);
		this.GeneralGroupBox.TabIndex = 0;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.ReloadCheckBox.AutoSize = true;
		this.ReloadCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ReloadCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ReloadCheckBox.Location = new System.Drawing.Point(195, 105);
		this.ReloadCheckBox.Name = "ReloadCheckBox";
		this.ReloadCheckBox.Size = new System.Drawing.Size(71, 17);
		this.ReloadCheckBox.TabIndex = 4;
		this.ReloadCheckBox.Text = "Reloads?";
		this.ReloadCheckBox.UseVisualStyleBackColor = true;
		this.DuplicateLabel.AutoSize = true;
		this.DuplicateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DuplicateLabel.ForeColor = System.Drawing.Color.Red;
		this.DuplicateLabel.Location = new System.Drawing.Point(250, 79);
		this.DuplicateLabel.Name = "DuplicateLabel";
		this.DuplicateLabel.Size = new System.Drawing.Size(185, 13);
		this.DuplicateLabel.TabIndex = 9;
		this.DuplicateLabel.Text = "Duplicate Manufacturer/Part Number!";
		this.DuplicateLabel.Visible = false;
		this.TypeTextBox.BackColor = System.Drawing.Color.LightPink;
		this.TypeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TypeTextBox.Location = new System.Drawing.Point(85, 129);
		this.TypeTextBox.Name = "TypeTextBox";
		this.TypeTextBox.Required = true;
		this.TypeTextBox.Size = new System.Drawing.Size(350, 20);
		this.TypeTextBox.TabIndex = 5;
		this.TypeTextBox.ToolTip = "";
		this.TypeTextBox.ValidChars = "";
		this.TypeTextBox.Value = "";
		this.PartNumberTextBox.BackColor = System.Drawing.Color.LightPink;
		this.PartNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PartNumberTextBox.Location = new System.Drawing.Point(85, 103);
		this.PartNumberTextBox.MaxLength = 50;
		this.PartNumberTextBox.Name = "PartNumberTextBox";
		this.PartNumberTextBox.Required = true;
		this.PartNumberTextBox.Size = new System.Drawing.Size(100, 20);
		this.PartNumberTextBox.TabIndex = 3;
		this.PartNumberTextBox.ToolTip = "";
		this.PartNumberTextBox.ValidChars = "";
		this.PartNumberTextBox.Value = "";
		this.CaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberCombo.FormattingEnabled = true;
		this.CaliberCombo.Location = new System.Drawing.Point(85, 49);
		this.CaliberCombo.Name = "CaliberCombo";
		this.CaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.CaliberCombo.TabIndex = 1;
		this.ManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerCombo.FormattingEnabled = true;
		this.ManufacturerCombo.Location = new System.Drawing.Point(85, 76);
		this.ManufacturerCombo.Name = "ManufacturerCombo";
		this.ManufacturerCombo.Size = new System.Drawing.Size(150, 21);
		this.ManufacturerCombo.TabIndex = 2;
		this.TestDataGroupBox.Controls.Add(this.RemoveTestButton);
		this.TestDataGroupBox.Controls.Add(this.EditTestButton);
		this.TestDataGroupBox.Controls.Add(this.AddTestButton);
		this.TestDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TestDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.TestDataGroupBox.Location = new System.Drawing.Point(12, 271);
		this.TestDataGroupBox.Name = "TestDataGroupBox";
		this.TestDataGroupBox.Size = new System.Drawing.Size(515, 168);
		this.TestDataGroupBox.TabIndex = 2;
		this.TestDataGroupBox.TabStop = false;
		this.TestDataGroupBox.Text = "Test Data";
		this.RemoveTestButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RemoveTestButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RemoveTestButton.Location = new System.Drawing.Point(307, 137);
		this.RemoveTestButton.Name = "RemoveTestButton";
		this.RemoveTestButton.ShowToolTips = true;
		this.RemoveTestButton.Size = new System.Drawing.Size(75, 23);
		this.RemoveTestButton.TabIndex = 2;
		this.RemoveTestButton.Text = "Remove";
		this.RemoveTestButton.ToolTip = "";
		this.RemoveTestButton.UseVisualStyleBackColor = true;
		this.EditTestButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditTestButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditTestButton.Location = new System.Drawing.Point(220, 137);
		this.EditTestButton.Name = "EditTestButton";
		this.EditTestButton.ShowToolTips = true;
		this.EditTestButton.Size = new System.Drawing.Size(75, 23);
		this.EditTestButton.TabIndex = 1;
		this.EditTestButton.Text = "Edit";
		this.EditTestButton.ToolTip = "";
		this.EditTestButton.UseVisualStyleBackColor = true;
		this.AddTestButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AddTestButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AddTestButton.Location = new System.Drawing.Point(133, 137);
		this.AddTestButton.Name = "AddTestButton";
		this.AddTestButton.ShowToolTips = true;
		this.AddTestButton.Size = new System.Drawing.Size(75, 23);
		this.AddTestButton.TabIndex = 0;
		this.AddTestButton.Text = "Add";
		this.AddTestButton.ToolTip = "";
		this.AddTestButton.UseVisualStyleBackColor = true;
		this.BulletDataGroupBox.Controls.Add(this.ShellLengthMeasurementLabel);
		this.BulletDataGroupBox.Controls.Add(this.SectionalDensityLabel);
		this.BulletDataGroupBox.Controls.Add(this.SectionalDensityFieldLabel);
		this.BulletDataGroupBox.Controls.Add(this.BulletWeightTextBox);
		this.BulletDataGroupBox.Controls.Add(this.BulletDiameterMeasurementLabel);
		this.BulletDataGroupBox.Controls.Add(this.BallisticCoefficientTextBox);
		this.BulletDataGroupBox.Controls.Add(this.BallisticCoefficientFieldLabel);
		this.BulletDataGroupBox.Controls.Add(this.BulletDiameterTextBox);
		this.BulletDataGroupBox.Controls.Add(this.BulletWeightFieldLabel);
		this.BulletDataGroupBox.Controls.Add(this.BulletWeightMeasurementLabel);
		this.BulletDataGroupBox.Controls.Add(this.BulletDiameterFieldLabel);
		this.BulletDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.BulletDataGroupBox.Location = new System.Drawing.Point(12, 182);
		this.BulletDataGroupBox.Name = "BulletDataGroupBox";
		this.BulletDataGroupBox.Size = new System.Drawing.Size(515, 83);
		this.BulletDataGroupBox.TabIndex = 1;
		this.BulletDataGroupBox.TabStop = false;
		this.BulletDataGroupBox.Text = "Bullet Data";
		this.ShellLengthMeasurementLabel.AutoSize = true;
		this.ShellLengthMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShellLengthMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShellLengthMeasurementLabel.Location = new System.Drawing.Point(345, 30);
		this.ShellLengthMeasurementLabel.Name = "ShellLengthMeasurementLabel";
		this.ShellLengthMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.ShellLengthMeasurementLabel.TabIndex = 20;
		this.ShellLengthMeasurementLabel.Text = "in.";
		this.ShellLengthMeasurementLabel.Visible = false;
		this.SectionalDensityLabel.AutoSize = true;
		this.SectionalDensityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.SectionalDensityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SectionalDensityLabel.Location = new System.Drawing.Point(301, 56);
		this.SectionalDensityLabel.Name = "SectionalDensityLabel";
		this.SectionalDensityLabel.Size = new System.Drawing.Size(39, 13);
		this.SectionalDensityLabel.TabIndex = 19;
		this.SectionalDensityLabel.Text = "0.225";
		this.BulletWeightTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BulletWeightTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletWeightTextBox.Location = new System.Drawing.Point(100, 27);
		this.BulletWeightTextBox.MaxLength = 5;
		this.BulletWeightTextBox.MaxValue = 0.0;
		this.BulletWeightTextBox.MinValue = 0.0;
		this.BulletWeightTextBox.Name = "BulletWeightTextBox";
		this.BulletWeightTextBox.NumDecimals = 1;
		this.BulletWeightTextBox.Size = new System.Drawing.Size(38, 20);
		this.BulletWeightTextBox.TabIndex = 0;
		this.BulletWeightTextBox.Text = "0.0";
		this.BulletWeightTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.BulletWeightTextBox.ToolTip = "";
		this.BulletWeightTextBox.Value = 0.0;
		this.BulletWeightTextBox.ZeroAllowed = true;
		this.BallisticCoefficientTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticCoefficientTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticCoefficientTextBox.Location = new System.Drawing.Point(301, 27);
		this.BallisticCoefficientTextBox.MaxLength = 5;
		this.BallisticCoefficientTextBox.MaxValue = 0.0;
		this.BallisticCoefficientTextBox.MinValue = 0.0;
		this.BallisticCoefficientTextBox.Name = "BallisticCoefficientTextBox";
		this.BallisticCoefficientTextBox.NumDecimals = 3;
		this.BallisticCoefficientTextBox.Size = new System.Drawing.Size(38, 20);
		this.BallisticCoefficientTextBox.TabIndex = 2;
		this.BallisticCoefficientTextBox.Text = "0.000";
		this.BallisticCoefficientTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.BallisticCoefficientTextBox.ToolTip = "";
		this.BallisticCoefficientTextBox.Value = 0.0;
		this.BallisticCoefficientTextBox.ZeroAllowed = true;
		this.BulletDiameterTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BulletDiameterTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDiameterTextBox.Location = new System.Drawing.Point(100, 53);
		this.BulletDiameterTextBox.MaxLength = 5;
		this.BulletDiameterTextBox.MaxValue = 0.0;
		this.BulletDiameterTextBox.MinValue = 0.0;
		this.BulletDiameterTextBox.Name = "BulletDiameterTextBox";
		this.BulletDiameterTextBox.NumDecimals = 3;
		this.BulletDiameterTextBox.Size = new System.Drawing.Size(38, 20);
		this.BulletDiameterTextBox.TabIndex = 1;
		this.BulletDiameterTextBox.Text = "0.000";
		this.BulletDiameterTextBox.ToolTip = "";
		this.BulletDiameterTextBox.Value = 0.0;
		this.BulletDiameterTextBox.ZeroAllowed = true;
		this.FormCancelButton.ButtonType = CommonLib.Controls.cCancelButton.eButtonTypes.Cancel;
		this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FormCancelButton.Location = new System.Drawing.Point(315, 560);
		this.FormCancelButton.Name = "FormCancelButton";
		this.FormCancelButton.ShowToolTips = true;
		this.FormCancelButton.Size = new System.Drawing.Size(75, 23);
		this.FormCancelButton.TabIndex = 6;
		this.FormCancelButton.Text = "Cancel";
		this.FormCancelButton.ToolTip = "Click to cancel changes and exit.";
		this.FormCancelButton.UseVisualStyleBackColor = true;
		this.OKButton.ButtonType = CommonLib.Controls.cOKButton.eButtonTypes.OK;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(145, 560);
		this.OKButton.Name = "OKButton";
		this.OKButton.ShowToolTips = true;
		this.OKButton.Size = new System.Drawing.Size(75, 23);
		this.OKButton.TabIndex = 4;
		this.OKButton.Text = "OK";
		this.OKButton.ToolTip = "Click to accept changes and exit.";
		this.OKButton.UseVisualStyleBackColor = true;
		this.PrintButton.Location = new System.Drawing.Point(231, 560);
		this.PrintButton.Name = "PrintButton";
		this.PrintButton.ShowToolTips = true;
		this.PrintButton.Size = new System.Drawing.Size(75, 23);
		this.PrintButton.TabIndex = 5;
		this.PrintButton.Text = "Print";
		this.PrintButton.ToolTip = "";
		this.PrintButton.UseVisualStyleBackColor = true;
		this.FirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmTypeCombo.DropDownWidth = 115;
		this.FirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeCombo.FormattingEnabled = true;
		this.FirearmTypeCombo.IncludeAny = false;
		this.FirearmTypeCombo.IncludeShotgun = true;
		this.FirearmTypeCombo.Items.AddRange(new object[6] { "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun" });
		this.FirearmTypeCombo.Location = new System.Drawing.Point(85, 22);
		this.FirearmTypeCombo.Name = "FirearmTypeCombo";
		this.FirearmTypeCombo.ShowToolTips = true;
		this.FirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.FirearmTypeCombo.TabIndex = 0;
		this.FirearmTypeCombo.ToolTip = "Select a Firearm Type";
		this.FirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.FormCancelButton;
		base.ClientSize = new System.Drawing.Size(535, 611);
		base.ControlBox = false;
		base.Controls.Add(this.PrintButton);
		base.Controls.Add(this.OKButton);
		base.Controls.Add(this.FormCancelButton);
		base.Controls.Add(this.BulletDataGroupBox);
		base.Controls.Add(this.InventoryGroupBox);
		base.Controls.Add(this.TestDataGroupBox);
		base.Controls.Add(this.GeneralGroupBox);
		this.DoubleBuffered = true;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cAmmoForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Ammo";
		this.InventoryGroupBox.ResumeLayout(false);
		this.InventoryGroupBox.PerformLayout();
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		this.TestDataGroupBox.ResumeLayout(false);
		this.BulletDataGroupBox.ResumeLayout(false);
		this.BulletDataGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
