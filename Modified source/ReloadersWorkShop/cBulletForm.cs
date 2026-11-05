using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Controls;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cBulletForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of firearm for which this bullet is used.";

	private const string cm_strManufacturerToolTip = "Manufacturer of this bullet.";

	private const string cm_strBulletWeightToolTip = "Bullet weight.";

	private const string cm_strPartNumberToolTip = "Manufacturer's part or mold number.";

	private const string cm_strSelfCastToolTip = "Indicates whether you cast this bullet yourself.";

	private const string cm_strTopPunchToolTip = "The top punch you use for sizing and lubing this cast bullet.";

	private const string cm_strBulletTypeToolTip = "Short description of the bullet.";

	private const string cm_strBulletDiameterToolTip = "Bullet diameter.";

	private const string cm_strBulletLengthToolTip = "Bullet length.";

	private const string cm_strBallisticCoefficientToolTip = "Ballistic Coefficient for this bullet.";

	private const string cm_strCaliberListToolTip = "List of cartridges for which this bullet is appropriate.";

	private const string cm_strQuantityAndPriceToolTip = "Optional quantity and price figures are used to calculate the cost per cartridge loaded.";

	private const string cm_strBulletOKButtonToolTip = "Click to add or update the bullet with the above data.";

	private const string cm_strBulletCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private const string cm_strAddCaliberButtonToolTip = "Click to add a cartridge for which this bullet would be appropriate.";

	private const string cm_strEditCaliberButtonToolTip = "Click to edit the selected cartridge.";

	private const string cm_strRemoveCaliberButtonToolTip = "Click to remove the selected cartridge.";

	private bool m_fChanged;

	private bool m_fViewOnly;

	private bool m_fAdd;

	private string m_strOriginalPartNumber = "";

	private double m_dOriginalQuantityOnHand;

	private double m_dOriginalCost;

	private cBullet m_Bullet;

	private Bitmap m_BulletBitmap;

	private cDataFiles m_DataFiles;

	private bool m_fInitialized;

	private cBulletCaliberListView m_BulletCalibersListView;

	private ToolTip m_FirearmTypeToolTip = new ToolTip();

	private ToolTip m_ManufacturerToolTip = new ToolTip();

	private ToolTip m_BulletWeightToolTip = new ToolTip();

	private ToolTip m_PartNumberToolTip = new ToolTip();

	private ToolTip m_SelfCastToolTip = new ToolTip();

	private ToolTip m_TopPunchToolTip = new ToolTip();

	private ToolTip m_BulletTypeToolTip = new ToolTip();

	private ToolTip m_BulletDiameterToolTip = new ToolTip();

	private ToolTip m_BulletLengthToolTip = new ToolTip();

	private ToolTip m_BallisticCoefficientToolTip = new ToolTip();

	private ToolTip m_CaliberListToolTip = new ToolTip();

	private ToolTip m_QuantityAndPriceToolTip = new ToolTip();

	private ToolTip m_BulletOKButtonToolTip = new ToolTip();

	private ToolTip m_BulletCancelButtonToolTip = new ToolTip();

	private ToolTip m_AddCaliberToolTip = new ToolTip();

	private ToolTip m_EditCaliberToolTip = new ToolTip();

	private ToolTip m_RemoveCaliberToolTip = new ToolTip();

	private IContainer components;

	private ComboBox ManufacturerCombo;

	private Button BulletOKButton;

	private Button BulletCancelButton;

	private Label label11;

	private Label label12;

	private Button TypeWizardButton;

	private Label PartNumberLabel;

	private GroupBox GeneralGroupBox;

	private PictureBox BulletImage;

	private GroupBox groupBox2;

	private GroupBox InventoryGroupBox;

	private GroupBox CaliberDataGroupBox;

	private Button RemoveCaliberButton;

	private Button EditCaliberButton;

	private Button AddCaliberButton;

	private RadioButton SelfCastRadioButton;

	private Label CostEachLabel;

	private Label SectionalDensityLabel;

	private Label DuplicateLabel;

	private Label CostLabel;

	private Label QuantityLabel;

	private cFirearmTypeCombo FirearmTypeCombo;

	private cDoubleValueTextBox BulletDiameterTextBox;

	private cDoubleValueTextBox BallisticCoefficientTextBox;

	private cIntegerValueTextBox QuantityTextBox;

	private cIntegerValueTextBox TopPunchTextBox;

	private cTextBox PartNumberTextBox;

	private cTextBox TypeTextBox;

	private cDoubleValueTextBox CostTextBox;

	private Label TopPunchLabel;

	private cDoubleValueTextBox BulletWeightTextBox;

	private cDoubleValueTextBox LengthTextBox;

	private Label BulletWeightMeasurementLabel;

	private Label DiameterMeasurementLabel;

	private Label LengthMeasurementLabel;

	private Button InventoryButton;

	private CheckBox CrossUseCheckBox;

	public cBullet Bullet => m_Bullet;

	public cBulletForm(cBullet Bullet, cDataFiles Datafiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = Datafiles;
		m_fViewOnly = fViewOnly;
		m_BulletCalibersListView = new cBulletCaliberListView(m_DataFiles);
		m_BulletCalibersListView.Location = new Point(6, 20);
		if (!m_fViewOnly)
		{
			m_BulletCalibersListView.Size = new Size(CaliberDataGroupBox.Width - 12, AddCaliberButton.Location.Y - m_BulletCalibersListView.Location.Y - 6);
		}
		else
		{
			m_BulletCalibersListView.Size = new Size(CaliberDataGroupBox.Width - 12, CaliberDataGroupBox.Height - m_BulletCalibersListView.Location.Y - 6);
		}
		m_BulletCalibersListView.TabIndex = 0;
		CaliberDataGroupBox.Controls.Add(m_BulletCalibersListView);
		if (Bullet == null)
		{
			if (fViewOnly)
			{
				return;
			}
			m_fAdd = true;
			BulletOKButton.Text = "Add";
			if (m_DataFiles.Preferences.LastBullet == null)
			{
				m_Bullet = new cBullet();
			}
			else
			{
				m_Bullet = new cBullet(m_DataFiles.Preferences.LastBullet);
				m_Bullet.PartNumber = "";
				m_Bullet.Type = "";
				m_Bullet.BallisticCoefficient = 0.0;
				m_Bullet.ResetAllInventoryData();
				m_Bullet.BulletCaliberList.Clear();
			}
		}
		else
		{
			m_Bullet = new cBullet(Bullet);
			if (fViewOnly)
			{
				BulletOKButton.Visible = false;
				int num = Size.Width / 2 - BulletCancelButton.Width / 2;
				BulletCancelButton.Location = new Point(num, BulletCancelButton.Location.Y);
				BulletCancelButton.Text = "Close";
			}
			else
			{
				BulletOKButton.Text = "Update";
			}
		}
		cCaliber.CurrentFirearmType = m_Bullet.FirearmType;
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, BulletCancelButton.Location.Y + BulletCancelButton.Height + 20);
		m_strOriginalPartNumber = m_Bullet.PartNumber;
		m_dOriginalCost = m_Bullet.Cost;
		m_dOriginalQuantityOnHand = m_Bullet.QuantityOnHand;
		if (!fViewOnly)
		{
			FirearmTypeCombo.SelectedIndexChanged += OnFirearmTypeSelected;
			CrossUseCheckBox.Click += OnCrossUseClicked;
			ManufacturerCombo.SelectedIndexChanged += OnManufacturerSelected;
			SelfCastRadioButton.Click += OnSelfCastClicked;
			PartNumberTextBox.TextChanged += OnPartNumberTextChanged;
			TopPunchTextBox.TextChanged += OnTopPunchTextChanged;
			TypeTextBox.TextChanged += OnTypeTextChanged;
			BallisticCoefficientTextBox.TextChanged += OnBallisticCoefficientChanged;
			BulletDiameterTextBox.TextChanged += OnDiameterChanged;
			LengthTextBox.TextChanged += OnLengthChanged;
			BulletWeightTextBox.TextChanged += OnWeightTextChanged;
			QuantityTextBox.TextChanged += OnQuantityTextChanged;
			CostTextBox.TextChanged += OnPriceChanged;
			TypeWizardButton.Click += OnTypeWizardButtonClicked;
			m_BulletCalibersListView.SelectedIndexChanged += OnCaliberSelected;
			AddCaliberButton.Click += OnAddCaliber;
			EditCaliberButton.Click += OnEditCaliber;
			RemoveCaliberButton.Click += OnRemoveCaliber;
		}
		else
		{
			PartNumberTextBox.ReadOnly = true;
			TopPunchTextBox.ReadOnly = true;
			TypeTextBox.ReadOnly = true;
			BallisticCoefficientTextBox.ReadOnly = true;
			BulletDiameterTextBox.ReadOnly = true;
			LengthTextBox.ReadOnly = true;
			BulletWeightTextBox.ReadOnly = true;
			QuantityTextBox.ReadOnly = true;
			CostTextBox.ReadOnly = true;
			TypeWizardButton.Enabled = false;
			AddCaliberButton.Visible = false;
			EditCaliberButton.Visible = false;
			RemoveCaliberButton.Visible = false;
		}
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
		SetInputParameters();
		PopulateComboBoxes();
		PopulateBulletData();
		SetBulletMinMax();
		SetBulletImage();
		SetStaticToolTips();
		SetCastBulletFields();
		m_BulletCalibersListView.Populate(m_Bullet);
		string text;
		if (Bullet != null)
		{
			text = ((!fViewOnly) ? "Edit" : "View");
		}
		else
		{
			text = "Add";
			m_fChanged = true;
		}
		text += " Bullet";
		Text = text;
		if (!fViewOnly)
		{
			UpdateButtons();
		}
		m_fInitialized = true;
		if (!fViewOnly)
		{
			FirearmTypeCombo.Focus();
		}
		else
		{
			BulletCancelButton.Focus();
		}
	}

	private void AddCaliber(cBulletCaliber BulletCaliber)
	{
		foreach (cBulletCaliber bulletCaliber in m_Bullet.BulletCaliberList)
		{
			if (bulletCaliber.CompareTo(BulletCaliber) == 0)
			{
				UpdateBulletCaliber(bulletCaliber, BulletCaliber);
				m_fChanged = true;
				return;
			}
		}
		m_Bullet.BulletCaliberList.Add(BulletCaliber);
		SetBulletMinMax();
		m_fChanged = true;
		m_BulletCalibersListView.AddBulletCaliber(BulletCaliber, fSelect: true);
	}

	private void OnAddCaliber(object sender, EventArgs e)
	{
		if (m_Bullet.Manufacturer == null)
		{
			m_Bullet.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
		}
		m_Bullet.FirearmType = (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex;
		m_Bullet.Weight = cDataFiles.MetricToStandard(BulletWeightTextBox.Value, cDataFiles.eDataType.BulletWeight);
		m_Bullet.Diameter = cDataFiles.MetricToStandard(BulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
		cBulletCaliberForm cBulletCaliberForm2 = new cBulletCaliberForm(null, m_Bullet, m_DataFiles);
		if (cBulletCaliberForm2.ShowDialog() == DialogResult.OK)
		{
			cBulletCaliber bulletCaliber = cBulletCaliberForm2.BulletCaliber;
			m_fChanged = true;
			AddCaliber(bulletCaliber);
			UpdateButtons();
		}
	}

	private void OnBallisticCoefficientChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Bullet.BallisticCoefficient = BallisticCoefficientTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnBulletCalibersListViewColumnWidthChanged(object sender, ColumnWidthChangedEventArgs args)
	{
		cControls.OnColumnWidthChanged(sender, args, m_DataFiles, cPreferences.eApplicationListView.BulletCalibersListView);
	}

	private void OnCaliberSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			SetSectionalDensity();
			UpdateButtons();
		}
	}

	private void OnCrossUseClicked(object sender, EventArgs e)
	{
		m_Bullet.CrossUse = CrossUseCheckBox.Checked;
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnDiameterChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Bullet.Diameter = cDataFiles.MetricToStandard(BulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			SetSectionalDensity();
			UpdateButtons();
		}
	}

	private void OnEditCaliber(object sender, EventArgs e)
	{
		cBulletCaliber cBulletCaliber2 = (cBulletCaliber)m_BulletCalibersListView.SelectedItems[0].Tag;
		cBulletCaliberForm cBulletCaliberForm2 = new cBulletCaliberForm(cBulletCaliber2, m_Bullet, m_DataFiles);
		if (cBulletCaliberForm2.ShowDialog(this) == DialogResult.OK)
		{
			cBulletCaliber bulletCaliber = cBulletCaliberForm2.BulletCaliber;
			UpdateBulletCaliber(cBulletCaliber2, bulletCaliber);
			m_fChanged = true;
			UpdateButtons();
			BulletOKButton.Focus();
		}
	}

	private void OnFirearmTypeSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && m_Bullet.FirearmType != FirearmTypeCombo.Value)
		{
			m_Bullet.FirearmType = FirearmTypeCombo.Value;
			cCaliber.CurrentFirearmType = m_Bullet.FirearmType;
			m_Bullet.Diameter = 0.0;
			m_Bullet.Weight = 0.0;
			m_Bullet.BallisticCoefficient = 0.0;
			m_Bullet.Length = 0.0;
			PopulateBulletData();
			SetBulletMinMax();
			m_fChanged = true;
			SetBulletImage();
			UpdateButtons();
		}
	}

	private void OnInventoryClicked(object sender, EventArgs e)
	{
		cInventoryForm cInventoryForm2 = new cInventoryForm(m_Bullet, m_DataFiles, m_fViewOnly);
		cInventoryForm2.ShowDialog();
		if (!m_fChanged)
		{
			m_fChanged = cInventoryForm2.Changed;
		}
		PopulateInventoryData();
		UpdateButtons();
	}

	private void OnLengthChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Bullet.Length = cDataFiles.MetricToStandard(LengthTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnManufacturerSelected(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_fChanged = true;
			m_Bullet.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
			SetCastBulletFields();
			SetBulletImage();
			UpdateButtons();
		}
	}

	private void OnPartNumberTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Bullet.PartNumber = PartNumberTextBox.Value;
			m_fChanged = true;
			SetBulletImage();
			UpdateButtons();
		}
	}

	private void OnPriceChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Bullet.Cost = CostTextBox.Value;
			m_fChanged = true;
			SetCostEach();
			UpdateButtons();
		}
	}

	private void OnQuantityTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Bullet.Quantity = QuantityTextBox.Value;
			m_fChanged = true;
			SetCostEach();
			UpdateButtons();
		}
	}

	private void OnRemoveCaliber(object sender, EventArgs e)
	{
		if (MessageBox.Show(this, "Warning, removing a caliber from a bullet's caliber list will result in all loads with this bullet/caliber combination being deleted as well.\n\nAre you SURE you wish to delete this caliber?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			cBulletCaliber item = (cBulletCaliber)m_BulletCalibersListView.SelectedItems[0].Tag;
			m_BulletCalibersListView.Items.Remove(m_BulletCalibersListView.SelectedItems[0]);
			m_Bullet.BulletCaliberList.Remove(item);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnSelfCastClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			SelfCastRadioButton.Checked = !SelfCastRadioButton.Checked;
			SetCastBulletFields();
			if (SelfCastRadioButton.Checked)
			{
				TopPunchTextBox.Focus();
			}
			m_Bullet.SelfCast = SelfCastRadioButton.Checked;
			if (!m_Bullet.SelfCast)
			{
				m_Bullet.TopPunch = 0;
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnTopPunchTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Bullet.TopPunch = TopPunchTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnTypeTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Bullet.Type = TypeTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnTypeWizardButtonClicked(object sender, EventArgs e)
	{
		cBulletTypeForm cBulletTypeForm2 = new cBulletTypeForm(TypeTextBox.Value, m_DataFiles);
		if (cBulletTypeForm2.ShowDialog() == DialogResult.OK && cBulletTypeForm2.ResultString != TypeTextBox.Value)
		{
			TypeTextBox.Value = cBulletTypeForm2.ResultString;
			m_Bullet.Type = cBulletTypeForm2.ResultString;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnWeightTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Bullet.Weight = cDataFiles.MetricToStandard(BulletWeightTextBox.Value, cDataFiles.eDataType.BulletWeight);
			SetSectionalDensity();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void PopulateBulletData()
	{
		PopulateComboBoxes();
		CrossUseCheckBox.Checked = m_Bullet.CrossUse;
		PartNumberTextBox.Value = m_Bullet.PartNumber;
		TypeTextBox.Value = m_Bullet.Type;
		BulletDiameterTextBox.Value = cDataFiles.StandardToMetric(m_Bullet.Diameter, cDataFiles.eDataType.Dimension);
		BulletWeightTextBox.Value = cDataFiles.StandardToMetric(m_Bullet.Weight, cDataFiles.eDataType.BulletWeight);
		BallisticCoefficientTextBox.Value = m_Bullet.BallisticCoefficient;
		LengthTextBox.Value = cDataFiles.StandardToMetric(m_Bullet.Length, cDataFiles.eDataType.Dimension);
		if (m_Bullet.Manufacturer == null || !m_Bullet.Manufacturer.BulletMolds)
		{
			m_Bullet.SelfCast = false;
		}
		SelfCastRadioButton.Checked = m_Bullet.SelfCast;
		TopPunchTextBox.Text = (m_Bullet.SelfCast ? $"{m_Bullet.TopPunch:G}" : "");
		PopulateInventoryData();
		SetBulletMinMax();
		SetSectionalDensity();
		m_BulletCalibersListView.Populate();
	}

	private void PopulateComboBoxes()
	{
		if (!m_fViewOnly)
		{
			PopulateManufacturerCombo();
		}
		else
		{
			ManufacturerCombo.Items.Clear();
			ManufacturerCombo.Items.Add(m_Bullet.Manufacturer);
			ManufacturerCombo.SelectedIndex = 0;
		}
		FirearmTypeCombo.Value = m_Bullet.FirearmType;
	}

	private void PopulateInventoryData()
	{
		QuantityTextBox.Value = (int)m_DataFiles.SupplyQuantity(m_Bullet);
		CostTextBox.Value = m_DataFiles.SupplyCost(m_Bullet);
		if (m_DataFiles.Preferences.TrackInventory)
		{
			CostTextBox.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCost(m_Bullet):F2}";
		}
		SetCostEach();
	}

	private void PopulateManufacturerCombo()
	{
		cControls.PopulateManufacturerCombo(ManufacturerCombo, m_DataFiles, m_Bullet.Manufacturer, cFirearm.eFireArmType.None, 0);
	}

	private void SetBulletImage()
	{
		if (ManufacturerCombo.Text.Length > 0 && PartNumberTextBox.Text.Length > 0)
		{
			try
			{
				string filename = $"Images\\{ManufacturerCombo.Text} {PartNumberTextBox.Value} Bullet.jpg";
				m_BulletBitmap = new Bitmap(filename);
			}
			catch
			{
				m_BulletBitmap = null;
			}
		}
		else
		{
			m_BulletBitmap = null;
		}
		BulletImage.Image = m_BulletBitmap;
	}

	private void SetBulletMinMax()
	{
		double num = 1.0;
		double num2 = 0.0;
		double num3 = 1000.0;
		double num4 = 0.0;
		if (m_Bullet.BulletCaliberList.Count > 0)
		{
			foreach (cBulletCaliber bulletCaliber in m_Bullet.BulletCaliberList)
			{
				if (num3 > bulletCaliber.Caliber.MinBulletWeight)
				{
					num3 = bulletCaliber.Caliber.MinBulletWeight;
				}
				if (num4 < bulletCaliber.Caliber.MaxBulletWeight)
				{
					num4 = bulletCaliber.Caliber.MaxBulletWeight;
				}
				if (num > bulletCaliber.Caliber.MinBulletDiameter)
				{
					num = bulletCaliber.Caliber.MinBulletDiameter;
				}
				if (num2 < bulletCaliber.Caliber.MaxBulletDiameter)
				{
					num2 = bulletCaliber.Caliber.MaxBulletDiameter;
				}
			}
		}
		else if (m_DataFiles.CaliberList.Count > 0)
		{
			foreach (cCaliber caliber in m_DataFiles.CaliberList)
			{
				if (num3 > caliber.MinBulletWeight)
				{
					num3 = caliber.MinBulletWeight;
				}
				if (num4 < caliber.MaxBulletWeight)
				{
					num4 = caliber.MaxBulletWeight;
				}
				if (num > caliber.MinBulletDiameter)
				{
					num = caliber.MinBulletDiameter;
				}
				if (num2 < caliber.MaxBulletDiameter)
				{
					num2 = caliber.MaxBulletDiameter;
				}
			}
		}
		else
		{
			num = 0.0;
			num2 = 1.0;
			num3 = cBullet.MinBulletWeight;
			num4 = cBullet.MaxBulletWeight;
		}
		BulletWeightTextBox.MinValue = cDataFiles.StandardToMetric(num3, cDataFiles.eDataType.BulletWeight);
		BulletWeightTextBox.MaxValue = cDataFiles.StandardToMetric(num4, cDataFiles.eDataType.BulletWeight);
		if (!BulletWeightTextBox.ValueOK)
		{
			BulletWeightTextBox.Value = cDataFiles.StandardToMetric(num3, cDataFiles.eDataType.BulletWeight);
		}
		if (Bullet.Weight == 0.0)
		{
			Bullet.Weight = cDataFiles.MetricToStandard(BulletWeightTextBox.Value, cDataFiles.eDataType.BulletWeight);
			m_fChanged = true;
			UpdateButtons();
		}
		BulletDiameterTextBox.MinValue = cDataFiles.StandardToMetric(num, cDataFiles.eDataType.Dimension);
		BulletDiameterTextBox.MaxValue = cDataFiles.StandardToMetric(num2, cDataFiles.eDataType.Dimension);
		if (!BulletDiameterTextBox.ValueOK)
		{
			BulletDiameterTextBox.Value = cDataFiles.StandardToMetric(num, cDataFiles.eDataType.Dimension);
		}
		if (Bullet.Diameter == 0.0)
		{
			Bullet.Diameter = cDataFiles.MetricToStandard(BulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void SetCastBulletFields()
	{
		cManufacturer cManufacturer2 = (cManufacturer)ManufacturerCombo.SelectedItem;
		string text = "Part #:";
		if (cManufacturer2.Bullets)
		{
			if (!cManufacturer2.BulletMolds)
			{
				SelfCastRadioButton.Enabled = false;
				SelfCastRadioButton.Checked = false;
				TopPunchLabel.Enabled = false;
				TopPunchTextBox.Enabled = false;
				TopPunchTextBox.Text = "";
			}
			else
			{
				SelfCastRadioButton.Enabled = true;
				TopPunchLabel.Enabled = SelfCastRadioButton.Checked;
				TopPunchTextBox.Enabled = SelfCastRadioButton.Checked;
				if (SelfCastRadioButton.Checked)
				{
					text = "Mold #:";
				}
			}
		}
		else
		{
			text = "Mold #:";
			if (!TypeTextBox.Value.Contains("(LC)"))
			{
				TypeTextBox.Value = "(LC) " + TypeTextBox.Value;
			}
			SelfCastRadioButton.Enabled = true;
			TopPunchLabel.Enabled = SelfCastRadioButton.Checked;
			TopPunchTextBox.Enabled = SelfCastRadioButton.Checked;
		}
		if (!TopPunchTextBox.Enabled)
		{
			TopPunchTextBox.Text = "0";
		}
		Point location = PartNumberLabel.Location;
		Size size = PartNumberLabel.Size;
		PartNumberLabel.Text = text;
		location.X = location.X + size.Width - PartNumberLabel.Size.Width;
		PartNumberLabel.Location = location;
	}

	private void SetCostEach()
	{
		CostEachLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(m_Bullet):F2}";
	}

	private void SetInputParameters()
	{
		cDataFiles.SetMetricLabel(DiameterMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(BulletWeightMeasurementLabel, cDataFiles.eDataType.BulletWeight);
		cDataFiles.SetMetricLabel(LengthMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(BulletDiameterTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(BulletWeightTextBox, cDataFiles.eDataType.BulletWeight);
		cDataFiles.SetInputParameters(LengthTextBox, cDataFiles.eDataType.Dimension);
	}

	private void SetSectionalDensity()
	{
		SectionalDensityLabel.Text = $"{m_Bullet.SectionalDensity:F3}";
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_FirearmTypeToolTip.ShowAlways = true;
			m_FirearmTypeToolTip.RemoveAll();
			m_FirearmTypeToolTip.SetToolTip(FirearmTypeCombo, "Type of firearm for which this bullet is used.");
			m_ManufacturerToolTip.ShowAlways = true;
			m_ManufacturerToolTip.RemoveAll();
			m_ManufacturerToolTip.SetToolTip(ManufacturerCombo, "Manufacturer of this bullet.");
			PartNumberTextBox.ToolTip = "Manufacturer's part or mold number.";
			m_SelfCastToolTip.ShowAlways = true;
			m_SelfCastToolTip.RemoveAll();
			m_SelfCastToolTip.SetToolTip(SelfCastRadioButton, "Indicates whether you cast this bullet yourself.");
			TopPunchTextBox.ToolTip = "The top punch you use for sizing and lubing this cast bullet.";
			TypeTextBox.ToolTip = "Short description of the bullet.";
			TypeTextBox.Required = true;
			BulletDiameterTextBox.ToolTip = "Bullet diameter.";
			BulletWeightTextBox.ToolTip = "Bullet weight.";
			BallisticCoefficientTextBox.ToolTip = "Ballistic Coefficient for this bullet.";
			LengthTextBox.ToolTip = "Bullet length.";
			m_CaliberListToolTip.ShowAlways = true;
			m_CaliberListToolTip.RemoveAll();
			m_CaliberListToolTip.SetToolTip(m_BulletCalibersListView, "List of cartridges for which this bullet is appropriate.");
			QuantityTextBox.ToolTip = "Optional quantity and price figures are used to calculate the cost per cartridge loaded.";
			m_BulletOKButtonToolTip.ShowAlways = true;
			m_BulletOKButtonToolTip.RemoveAll();
			m_BulletOKButtonToolTip.SetToolTip(BulletOKButton, "Click to add or update the bullet with the above data.");
			m_BulletCancelButtonToolTip.ShowAlways = true;
			m_BulletCancelButtonToolTip.RemoveAll();
			m_BulletCancelButtonToolTip.SetToolTip(BulletCancelButton, "Click to cancel changes and return to the main window.");
			m_AddCaliberToolTip.ShowAlways = true;
			m_AddCaliberToolTip.RemoveAll();
			m_AddCaliberToolTip.SetToolTip(AddCaliberButton, "Click to add a cartridge for which this bullet would be appropriate.");
			m_EditCaliberToolTip.ShowAlways = true;
			m_EditCaliberToolTip.RemoveAll();
			m_EditCaliberToolTip.SetToolTip(EditCaliberButton, "Click to edit the selected cartridge.");
			m_RemoveCaliberToolTip.ShowAlways = true;
			m_RemoveCaliberToolTip.RemoveAll();
			m_RemoveCaliberToolTip.SetToolTip(RemoveCaliberButton, "Click to remove the selected cartridge.");
		}
	}

	private void UpdateBulletCaliber(cBulletCaliber OldBulletCaliber, cBulletCaliber NewBulletCaliber)
	{
		foreach (cBulletCaliber bulletCaliber in m_Bullet.BulletCaliberList)
		{
			if (bulletCaliber.CompareTo(OldBulletCaliber) == 0)
			{
				bulletCaliber.Copy(NewBulletCaliber);
				m_BulletCalibersListView.UpdateBulletCaliber(bulletCaliber, fSelect: true);
				return;
			}
		}
		AddCaliber(NewBulletCaliber);
	}

	private void UpdateButtons()
	{
		if (m_fViewOnly)
		{
			return;
		}
		bool flag = m_fChanged;
		int value = QuantityTextBox.Value;
		double value2 = CostTextBox.Value;
		if (m_Bullet.BulletCaliberList.Count > 0)
		{
			FirearmTypeCombo.Enabled = false;
		}
		string text = "Manufacturer of this bullet.";
		if (ManufacturerCombo.SelectedIndex == -1)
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
		text = "Manufacturer's part or mold number.";
		if (((m_Bullet != null && m_fAdd) || m_Bullet.PartNumber != m_strOriginalPartNumber) && ManufacturerCombo.SelectedIndex != -1)
		{
			cManufacturer cManufacturer2 = (cManufacturer)ManufacturerCombo.SelectedItem;
			bool flag2 = false;
			foreach (cBullet bullet in m_DataFiles.BulletList)
			{
				if (m_Bullet.CompareTo(bullet) == 0)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2 || string.IsNullOrEmpty(m_Bullet.PartNumber))
			{
				if (flag2)
				{
					text += string.Format("\n\nThis Manufacturer/Part Number combination for {0} already exists.  Duplicates are not allowed.", (m_Bullet.FirearmType == cFirearm.eFireArmType.Handgun) ? "Handguns" : "Rifles");
					DuplicateLabel.Text = "Duplicate Bullet!";
					flag = false;
				}
				if (string.IsNullOrEmpty(m_Bullet.PartNumber))
				{
					text += $"\n\nYou must enter the {cManufacturer2.ToString()} part number for this bullet.";
				}
			}
			else
			{
				DuplicateLabel.Text = "";
			}
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_PartNumberToolTip.SetToolTip(PartNumberTextBox, text);
		}
		text = "The top punch you use for sizing and lubing this cast bullet.";
		int value3 = TopPunchTextBox.Value;
		if (value3 < 0 || (SelfCastRadioButton.Checked && value3 == 0))
		{
			flag = false;
			TopPunchTextBox.BackColor = Color.LightPink;
			text += "\n\nMust be set to a non-zero value when the \"Self Cast\" Button is checked.";
		}
		else
		{
			TopPunchTextBox.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_TopPunchToolTip.SetToolTip(TopPunchTextBox, text);
		}
		text = "Short description of the bullet.";
		if (TypeTextBox.Value.Length == 0)
		{
			flag = false;
			text += "\n\nUse the \"Wizard\" button to the right to create a standardized description.";
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_BulletTypeToolTip.SetToolTip(TypeTextBox, text);
		}
		double num = Math.Round(cDataFiles.MetricToStandard(BulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension), 4);
		double num2 = 1.0;
		double num3 = 0.0;
		double num4 = 1000.0;
		double num5 = 0.0;
		cFirearm.eFireArmType value4 = FirearmTypeCombo.Value;
		text = "Bullet diameter.";
		bool flag3 = false;
		if (m_BulletCalibersListView.SelectedItems.Count == 0)
		{
			BulletDiameterTextBox.Enabled = true;
			foreach (cCaliber caliber in m_DataFiles.CaliberList)
			{
				if (caliber.FirearmType == value4)
				{
					flag3 = true;
					if (caliber.MinBulletDiameter < num2)
					{
						num2 = caliber.MinBulletDiameter;
					}
					if (caliber.MaxBulletDiameter > num3)
					{
						num3 = caliber.MaxBulletDiameter;
					}
					if (caliber.MinBulletWeight < num4)
					{
						num4 = caliber.MinBulletWeight;
					}
					if (caliber.MaxBulletWeight > num5)
					{
						num5 = caliber.MaxBulletWeight;
					}
				}
			}
			if (!flag3)
			{
				text += "There are no usable calibers in the database that match the firearm type selected.";
			}
			else
			{
				text += "\n\nBased on the ";
				text += ((value4 == cFirearm.eFireArmType.Handgun) ? "Handgun" : "Rifle");
				text += " calibers in the database,\nbullet diameter must be between ";
				text += $"{num2:F3} and {num3:F3} inches, inclusive.";
			}
		}
		else
		{
			foreach (cBulletCaliber bulletCaliber in m_Bullet.BulletCaliberList)
			{
				if (bulletCaliber.Caliber.MinBulletDiameter < num2)
				{
					num2 = bulletCaliber.Caliber.MinBulletDiameter;
				}
				if (bulletCaliber.Caliber.MaxBulletDiameter > num3)
				{
					num3 = bulletCaliber.Caliber.MaxBulletDiameter;
				}
				if (bulletCaliber.Caliber.MinBulletWeight < num4)
				{
					num4 = bulletCaliber.Caliber.MinBulletWeight;
				}
				if (bulletCaliber.Caliber.MaxBulletWeight > num5)
				{
					num5 = bulletCaliber.Caliber.MaxBulletWeight;
				}
			}
			if (num2 == num3)
			{
				BulletDiameterTextBox.Enabled = false;
				text += $"\n\nBased on the calibers in the list below,\nbullet diameter must be {num2:F3} inches.";
			}
			else
			{
				text += "\n\nBased on the calibers in the list below,\nbullet diameter must be between ";
				text += $"{num2:F3} and {num3:F3} inches, inclusive.";
				BulletDiameterTextBox.Enabled = true;
			}
		}
		BulletDiameterTextBox.MinValue = cDataFiles.StandardToMetric(num2, cDataFiles.eDataType.Dimension);
		BulletDiameterTextBox.MaxValue = cDataFiles.StandardToMetric(num3, cDataFiles.eDataType.Dimension);
		BulletWeightTextBox.MinValue = cDataFiles.StandardToMetric(num4, cDataFiles.eDataType.BulletWeight);
		BulletWeightTextBox.MaxValue = cDataFiles.StandardToMetric(num5, cDataFiles.eDataType.BulletWeight);
		if (m_DataFiles.Preferences.ToolTips)
		{
			BulletDiameterTextBox.ToolTip = text;
		}
		if (!BulletDiameterTextBox.ValueOK)
		{
			flag = false;
		}
		if (!BallisticCoefficientTextBox.ValueOK)
		{
			flag = false;
		}
		double num6 = cDataFiles.MetricToStandard(BulletWeightTextBox.Value, cDataFiles.eDataType.BulletWeight);
		if (!BulletWeightTextBox.ValueOK)
		{
			flag = false;
		}
		text = "Optional quantity and price figures are used to calculate the cost per cartridge loaded.";
		if (!QuantityTextBox.ValueOK)
		{
			flag = false;
			text += QuantityTextBox.ToolTip;
		}
		else if (value == 0 && value2 > 0.0)
		{
			flag = false;
			QuantityTextBox.BackColor = Color.LightPink;
			text += "\n\nSince the price is not zero (0.00), quantity must be greater than zero.";
		}
		else
		{
			QuantityTextBox.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			QuantityTextBox.ToolTip = text;
		}
		if (!CostTextBox.ValueOK)
		{
			flag = false;
		}
		text = "List of cartridges for which this bullet is appropriate.";
		if (m_Bullet.BulletCaliberList.Count == 0)
		{
			flag = false;
			m_BulletCalibersListView.BackColor = Color.LightPink;
			text += "\n\nAt least one caliber must be selected.";
		}
		else
		{
			m_BulletCalibersListView.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_CaliberListToolTip.SetToolTip(m_BulletCalibersListView, text);
		}
		BulletOKButton.Enabled = flag;
		if (m_DataFiles.Preferences.ToolTips)
		{
			if (flag)
			{
				m_BulletOKButtonToolTip.SetToolTip(BulletOKButton, "Click to add or update the bullet with the above data.");
			}
			else
			{
				m_BulletOKButtonToolTip.SetToolTip(BulletOKButton, "You must fix the data highlighted in red above in order to add or update this bullet.");
			}
		}
		int num7 = 0;
		if (ManufacturerCombo.SelectedIndex != -1)
		{
			foreach (cCaliber caliber2 in m_DataFiles.CaliberList)
			{
				if (caliber2.FirearmType != m_Bullet.FirearmType || caliber2.Rimfire)
				{
					continue;
				}
				bool flag4 = true;
				if (!(num >= cDataFiles.StandardToMetric(caliber2.MinBulletDiameter, cDataFiles.eDataType.Dimension)) || !(num <= cDataFiles.StandardToMetric(caliber2.MaxBulletDiameter, cDataFiles.eDataType.Dimension)) || !(num6 >= cDataFiles.StandardToMetric(caliber2.MinBulletWeight, cDataFiles.eDataType.BulletWeight)) || !(num6 <= cDataFiles.StandardToMetric(caliber2.MaxBulletWeight, cDataFiles.eDataType.BulletWeight)))
				{
					continue;
				}
				foreach (cBulletCaliber bulletCaliber2 in m_Bullet.BulletCaliberList)
				{
					if (bulletCaliber2.Caliber.CompareTo(caliber2) == 0)
					{
						flag4 = false;
						break;
					}
				}
				if (flag4)
				{
					num7++;
				}
			}
		}
		text = "Click to add a cartridge for which this bullet would be appropriate.";
		if (num7 == 0)
		{
			string text2 = "List of cartridges for which this bullet is appropriate.";
			text2 += "\n\nThere are no calibers that can accomodate a bullet with this firearm Type, Diameter, and Weight.";
			m_CaliberListToolTip.SetToolTip(m_BulletCalibersListView, text2);
			AddCaliberButton.Enabled = false;
			text += "\n\nThis button has been disabled because there are currently\nno unselected calibers appropriate for the bullet diameter specifed above.";
		}
		else
		{
			AddCaliberButton.Enabled = true;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_AddCaliberToolTip.SetToolTip(AddCaliberButton, text);
		}
		string text3 = "Click to edit the selected cartridge.";
		string text4 = "Click to remove the selected cartridge.";
		if (m_BulletCalibersListView.SelectedItems.Count > 0)
		{
			EditCaliberButton.Enabled = true;
			RemoveCaliberButton.Enabled = true;
		}
		else
		{
			EditCaliberButton.Enabled = false;
			RemoveCaliberButton.Enabled = false;
			text3 += "\n\nThis button has been disabled because no caliber has been selected in the list above.";
			text4 += "\n\nThis button has been disabled because no caliber has been selected in the list above.";
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_EditCaliberToolTip.SetToolTip(EditCaliberButton, text3);
			m_RemoveCaliberToolTip.SetToolTip(RemoveCaliberButton, text4);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
			m_BulletBitmap.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.BulletWeightMeasurementLabel = new System.Windows.Forms.Label();
		this.DiameterMeasurementLabel = new System.Windows.Forms.Label();
		this.LengthMeasurementLabel = new System.Windows.Forms.Label();
		this.TopPunchLabel = new System.Windows.Forms.Label();
		this.ManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.BulletOKButton = new System.Windows.Forms.Button();
		this.BulletCancelButton = new System.Windows.Forms.Button();
		this.label11 = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.TypeWizardButton = new System.Windows.Forms.Button();
		this.PartNumberLabel = new System.Windows.Forms.Label();
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.PartNumberTextBox = new CommonLib.Controls.cTextBox();
		this.TopPunchTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.FirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.DuplicateLabel = new System.Windows.Forms.Label();
		this.SelfCastRadioButton = new System.Windows.Forms.RadioButton();
		this.BulletImage = new System.Windows.Forms.PictureBox();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.LengthTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BulletWeightTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.TypeTextBox = new CommonLib.Controls.cTextBox();
		this.BallisticCoefficientTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.BulletDiameterTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.SectionalDensityLabel = new System.Windows.Forms.Label();
		this.InventoryGroupBox = new System.Windows.Forms.GroupBox();
		this.InventoryButton = new System.Windows.Forms.Button();
		this.CostTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.QuantityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.CostEachLabel = new System.Windows.Forms.Label();
		this.CostLabel = new System.Windows.Forms.Label();
		this.QuantityLabel = new System.Windows.Forms.Label();
		this.CaliberDataGroupBox = new System.Windows.Forms.GroupBox();
		this.RemoveCaliberButton = new System.Windows.Forms.Button();
		this.EditCaliberButton = new System.Windows.Forms.Button();
		this.AddCaliberButton = new System.Windows.Forms.Button();
		this.CrossUseCheckBox = new System.Windows.Forms.CheckBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label7 = new System.Windows.Forms.Label();
		this.GeneralGroupBox.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.BulletImage).BeginInit();
		this.groupBox2.SuspendLayout();
		this.InventoryGroupBox.SuspendLayout();
		this.CaliberDataGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(8, 50);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label1";
		label.Size = new System.Drawing.Size(73, 13);
		label.TabIndex = 0;
		label.Text = "Manufacturer:";
		label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(27, 27);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(34, 13);
		label2.TabIndex = 2;
		label2.Text = "Type:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(145, 50);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label4";
		label3.Size = new System.Drawing.Size(44, 13);
		label3.TabIndex = 6;
		label3.Text = "Weight:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(11, 25);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label8";
		label4.Size = new System.Drawing.Size(71, 13);
		label4.TabIndex = 16;
		label4.Text = "Firearm Type:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(9, 50);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label9";
		label5.Size = new System.Drawing.Size(52, 13);
		label5.TabIndex = 17;
		label5.Text = "Diameter:";
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(359, 32);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label16";
		label6.Size = new System.Drawing.Size(67, 13);
		label6.TabIndex = 12;
		label6.Text = "Cost Each:";
		label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(18, 73);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label20";
		label7.Size = new System.Drawing.Size(43, 13);
		label7.TabIndex = 24;
		label7.Text = "Length:";
		this.BulletWeightMeasurementLabel.AutoSize = true;
		this.BulletWeightMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletWeightMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletWeightMeasurementLabel.Location = new System.Drawing.Point(233, 50);
		this.BulletWeightMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletWeightMeasurementLabel.Name = "BulletWeightMeasurementLabel";
		this.BulletWeightMeasurementLabel.Size = new System.Drawing.Size(16, 13);
		this.BulletWeightMeasurementLabel.TabIndex = 13;
		this.BulletWeightMeasurementLabel.Text = "gr";
		this.DiameterMeasurementLabel.AutoSize = true;
		this.DiameterMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DiameterMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DiameterMeasurementLabel.Location = new System.Drawing.Point(119, 50);
		this.DiameterMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.DiameterMeasurementLabel.Name = "DiameterMeasurementLabel";
		this.DiameterMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.DiameterMeasurementLabel.TabIndex = 19;
		this.DiameterMeasurementLabel.Text = "in.";
		this.LengthMeasurementLabel.AutoSize = true;
		this.LengthMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LengthMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LengthMeasurementLabel.Location = new System.Drawing.Point(119, 73);
		this.LengthMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LengthMeasurementLabel.Name = "LengthMeasurementLabel";
		this.LengthMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.LengthMeasurementLabel.TabIndex = 25;
		this.LengthMeasurementLabel.Text = "in.";
		this.TopPunchLabel.AutoSize = true;
		this.TopPunchLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TopPunchLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TopPunchLabel.Location = new System.Drawing.Point(115, 102);
		this.TopPunchLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TopPunchLabel.Name = "TopPunchLabel";
		this.TopPunchLabel.Size = new System.Drawing.Size(63, 13);
		this.TopPunchLabel.TabIndex = 4;
		this.TopPunchLabel.Text = "Top Punch:";
		this.ManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerCombo.FormattingEnabled = true;
		this.ManufacturerCombo.Location = new System.Drawing.Point(85, 47);
		this.ManufacturerCombo.Margin = new System.Windows.Forms.Padding(2);
		this.ManufacturerCombo.Name = "ManufacturerCombo";
		this.ManufacturerCombo.Size = new System.Drawing.Size(150, 21);
		this.ManufacturerCombo.Sorted = true;
		this.ManufacturerCombo.TabIndex = 1;
		this.BulletOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.BulletOKButton.Location = new System.Drawing.Point(208, 526);
		this.BulletOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.BulletOKButton.Name = "BulletOKButton";
		this.BulletOKButton.Size = new System.Drawing.Size(56, 19);
		this.BulletOKButton.TabIndex = 4;
		this.BulletOKButton.Text = "OK";
		this.BulletOKButton.UseVisualStyleBackColor = true;
		this.BulletCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.BulletCancelButton.Location = new System.Drawing.Point(281, 526);
		this.BulletCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.BulletCancelButton.Name = "BulletCancelButton";
		this.BulletCancelButton.Size = new System.Drawing.Size(56, 19);
		this.BulletCancelButton.TabIndex = 5;
		this.BulletCancelButton.Text = "Cancel";
		this.BulletCancelButton.UseVisualStyleBackColor = true;
		this.label11.AutoSize = true;
		this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label11.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label11.Location = new System.Drawing.Point(273, 49);
		this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(98, 13);
		this.label11.TabIndex = 20;
		this.label11.Text = "Ballistic Coefficient:";
		this.label12.AutoSize = true;
		this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label12.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label12.Location = new System.Drawing.Point(279, 73);
		this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(92, 13);
		this.label12.TabIndex = 22;
		this.label12.Text = "Sectional Density:";
		this.TypeWizardButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TypeWizardButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TypeWizardButton.Location = new System.Drawing.Point(271, 20);
		this.TypeWizardButton.Margin = new System.Windows.Forms.Padding(2);
		this.TypeWizardButton.Name = "TypeWizardButton";
		this.TypeWizardButton.Size = new System.Drawing.Size(56, 19);
		this.TypeWizardButton.TabIndex = 1;
		this.TypeWizardButton.Text = "Wizard";
		this.TypeWizardButton.UseVisualStyleBackColor = true;
		this.PartNumberLabel.AutoSize = true;
		this.PartNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PartNumberLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PartNumberLabel.Location = new System.Drawing.Point(43, 75);
		this.PartNumberLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PartNumberLabel.Name = "PartNumberLabel";
		this.PartNumberLabel.Size = new System.Drawing.Size(39, 13);
		this.PartNumberLabel.TabIndex = 27;
		this.PartNumberLabel.Text = "Part #:";
		this.GeneralGroupBox.Controls.Add(this.CrossUseCheckBox);
		this.GeneralGroupBox.Controls.Add(this.PartNumberTextBox);
		this.GeneralGroupBox.Controls.Add(this.TopPunchTextBox);
		this.GeneralGroupBox.Controls.Add(this.FirearmTypeCombo);
		this.GeneralGroupBox.Controls.Add(this.DuplicateLabel);
		this.GeneralGroupBox.Controls.Add(this.TopPunchLabel);
		this.GeneralGroupBox.Controls.Add(this.SelfCastRadioButton);
		this.GeneralGroupBox.Controls.Add(this.BulletImage);
		this.GeneralGroupBox.Controls.Add(this.PartNumberLabel);
		this.GeneralGroupBox.Controls.Add(label);
		this.GeneralGroupBox.Controls.Add(this.ManufacturerCombo);
		this.GeneralGroupBox.Controls.Add(label4);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(10, 10);
		this.GeneralGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.GeneralGroupBox.Size = new System.Drawing.Size(515, 124);
		this.GeneralGroupBox.TabIndex = 0;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.PartNumberTextBox.BackColor = System.Drawing.Color.LightPink;
		this.PartNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PartNumberTextBox.Location = new System.Drawing.Point(85, 72);
		this.PartNumberTextBox.MaxLength = 25;
		this.PartNumberTextBox.Name = "PartNumberTextBox";
		this.PartNumberTextBox.Required = true;
		this.PartNumberTextBox.Size = new System.Drawing.Size(100, 20);
		this.PartNumberTextBox.TabIndex = 2;
		this.PartNumberTextBox.ToolTip = "";
		this.PartNumberTextBox.Value = "";
		this.TopPunchTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TopPunchTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TopPunchTextBox.Location = new System.Drawing.Point(183, 99);
		this.TopPunchTextBox.MaxLength = 5;
		this.TopPunchTextBox.MaxValue = 0;
		this.TopPunchTextBox.MinValue = 0;
		this.TopPunchTextBox.Name = "TopPunchTextBox";
		this.TopPunchTextBox.Required = false;
		this.TopPunchTextBox.Size = new System.Drawing.Size(47, 20);
		this.TopPunchTextBox.TabIndex = 4;
		this.TopPunchTextBox.Text = "0";
		this.TopPunchTextBox.ToolTip = "";
		this.TopPunchTextBox.Value = 0;
		this.FirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmTypeCombo.DropDownWidth = 115;
		this.FirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeCombo.FormattingEnabled = true;
		this.FirearmTypeCombo.IncludeShotgun = false;
		this.FirearmTypeCombo.Location = new System.Drawing.Point(85, 22);
		this.FirearmTypeCombo.Name = "FirearmTypeCombo";
		this.FirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.FirearmTypeCombo.TabIndex = 0;
		this.FirearmTypeCombo.ToolTip = "";
		this.FirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.DuplicateLabel.AutoSize = true;
		this.DuplicateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DuplicateLabel.ForeColor = System.Drawing.Color.Red;
		this.DuplicateLabel.Location = new System.Drawing.Point(198, 75);
		this.DuplicateLabel.Name = "DuplicateLabel";
		this.DuplicateLabel.Size = new System.Drawing.Size(0, 13);
		this.DuplicateLabel.TabIndex = 28;
		this.SelfCastRadioButton.AutoCheck = false;
		this.SelfCastRadioButton.AutoSize = true;
		this.SelfCastRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.SelfCastRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SelfCastRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SelfCastRadioButton.Location = new System.Drawing.Point(28, 100);
		this.SelfCastRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.SelfCastRadioButton.Name = "SelfCastRadioButton";
		this.SelfCastRadioButton.Size = new System.Drawing.Size(70, 17);
		this.SelfCastRadioButton.TabIndex = 3;
		this.SelfCastRadioButton.TabStop = true;
		this.SelfCastRadioButton.Text = "Self Cast:";
		this.SelfCastRadioButton.UseVisualStyleBackColor = true;
		this.BulletImage.Location = new System.Drawing.Point(349, 17);
		this.BulletImage.Margin = new System.Windows.Forms.Padding(2);
		this.BulletImage.Name = "BulletImage";
		this.BulletImage.Size = new System.Drawing.Size(75, 100);
		this.BulletImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.BulletImage.TabIndex = 0;
		this.BulletImage.TabStop = false;
		this.groupBox2.Controls.Add(this.LengthTextBox);
		this.groupBox2.Controls.Add(this.BulletWeightTextBox);
		this.groupBox2.Controls.Add(this.TypeTextBox);
		this.groupBox2.Controls.Add(this.BallisticCoefficientTextBox);
		this.groupBox2.Controls.Add(this.BulletDiameterTextBox);
		this.groupBox2.Controls.Add(this.LengthMeasurementLabel);
		this.groupBox2.Controls.Add(label7);
		this.groupBox2.Controls.Add(this.SectionalDensityLabel);
		this.groupBox2.Controls.Add(this.TypeWizardButton);
		this.groupBox2.Controls.Add(this.label12);
		this.groupBox2.Controls.Add(this.label11);
		this.groupBox2.Controls.Add(this.DiameterMeasurementLabel);
		this.groupBox2.Controls.Add(label5);
		this.groupBox2.Controls.Add(this.BulletWeightMeasurementLabel);
		this.groupBox2.Controls.Add(label3);
		this.groupBox2.Controls.Add(label2);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(10, 138);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox2.Size = new System.Drawing.Size(515, 102);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Description";
		this.LengthTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.LengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LengthTextBox.Location = new System.Drawing.Point(65, 70);
		this.LengthTextBox.MaxLength = 5;
		this.LengthTextBox.MaxValue = 0.0;
		this.LengthTextBox.MinValue = 0.0;
		this.LengthTextBox.Name = "LengthTextBox";
		this.LengthTextBox.NumDecimals = 3;
		this.LengthTextBox.Size = new System.Drawing.Size(49, 20);
		this.LengthTextBox.TabIndex = 5;
		this.LengthTextBox.Text = "0.000";
		this.LengthTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.LengthTextBox.ToolTip = "";
		this.LengthTextBox.Value = 0.0;
		this.LengthTextBox.ZeroAllowed = true;
		this.BulletWeightTextBox.BackColor = System.Drawing.Color.LightPink;
		this.BulletWeightTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletWeightTextBox.Location = new System.Drawing.Point(190, 47);
		this.BulletWeightTextBox.MaxLength = 5;
		this.BulletWeightTextBox.MaxValue = 750.0;
		this.BulletWeightTextBox.MinValue = 5.0;
		this.BulletWeightTextBox.Name = "BulletWeightTextBox";
		this.BulletWeightTextBox.NumDecimals = 1;
		this.BulletWeightTextBox.Size = new System.Drawing.Size(38, 20);
		this.BulletWeightTextBox.TabIndex = 3;
		this.BulletWeightTextBox.Text = "0.0";
		this.BulletWeightTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.BulletWeightTextBox.ToolTip = "";
		this.BulletWeightTextBox.Value = 0.0;
		this.BulletWeightTextBox.ZeroAllowed = true;
		this.TypeTextBox.BackColor = System.Drawing.Color.LightPink;
		this.TypeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TypeTextBox.Location = new System.Drawing.Point(64, 21);
		this.TypeTextBox.MaxLength = 100;
		this.TypeTextBox.Name = "TypeTextBox";
		this.TypeTextBox.Required = true;
		this.TypeTextBox.Size = new System.Drawing.Size(175, 20);
		this.TypeTextBox.TabIndex = 0;
		this.TypeTextBox.ToolTip = "";
		this.TypeTextBox.Value = "";
		this.BallisticCoefficientTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticCoefficientTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticCoefficientTextBox.Location = new System.Drawing.Point(376, 46);
		this.BallisticCoefficientTextBox.MaxLength = 5;
		this.BallisticCoefficientTextBox.MaxValue = 0.0;
		this.BallisticCoefficientTextBox.MinValue = 0.0;
		this.BallisticCoefficientTextBox.Name = "BallisticCoefficientTextBox";
		this.BallisticCoefficientTextBox.NumDecimals = 3;
		this.BallisticCoefficientTextBox.Size = new System.Drawing.Size(38, 20);
		this.BallisticCoefficientTextBox.TabIndex = 4;
		this.BallisticCoefficientTextBox.Text = "0.000";
		this.BallisticCoefficientTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.BallisticCoefficientTextBox.ToolTip = "";
		this.BallisticCoefficientTextBox.Value = 0.0;
		this.BallisticCoefficientTextBox.ZeroAllowed = true;
		this.BulletDiameterTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BulletDiameterTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDiameterTextBox.Location = new System.Drawing.Point(65, 47);
		this.BulletDiameterTextBox.MaxLength = 5;
		this.BulletDiameterTextBox.MaxValue = 0.0;
		this.BulletDiameterTextBox.MinValue = 0.0;
		this.BulletDiameterTextBox.Name = "BulletDiameterTextBox";
		this.BulletDiameterTextBox.NumDecimals = 3;
		this.BulletDiameterTextBox.Size = new System.Drawing.Size(49, 20);
		this.BulletDiameterTextBox.TabIndex = 2;
		this.BulletDiameterTextBox.Text = "0.000";
		this.BulletDiameterTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.BulletDiameterTextBox.ToolTip = "";
		this.BulletDiameterTextBox.Value = 0.0;
		this.BulletDiameterTextBox.ZeroAllowed = true;
		this.SectionalDensityLabel.AutoSize = true;
		this.SectionalDensityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.SectionalDensityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SectionalDensityLabel.Location = new System.Drawing.Point(372, 73);
		this.SectionalDensityLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.SectionalDensityLabel.Name = "SectionalDensityLabel";
		this.SectionalDensityLabel.Size = new System.Drawing.Size(39, 13);
		this.SectionalDensityLabel.TabIndex = 5;
		this.SectionalDensityLabel.Text = "0.000";
		this.InventoryGroupBox.Controls.Add(this.InventoryButton);
		this.InventoryGroupBox.Controls.Add(this.CostTextBox);
		this.InventoryGroupBox.Controls.Add(this.QuantityTextBox);
		this.InventoryGroupBox.Controls.Add(this.CostEachLabel);
		this.InventoryGroupBox.Controls.Add(label6);
		this.InventoryGroupBox.Controls.Add(this.CostLabel);
		this.InventoryGroupBox.Controls.Add(this.QuantityLabel);
		this.InventoryGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.InventoryGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.InventoryGroupBox.Location = new System.Drawing.Point(10, 414);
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
		this.CostEachLabel.TabIndex = 6;
		this.CostEachLabel.Text = "$0.00";
		this.CostEachLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CostLabel.Location = new System.Drawing.Point(202, 32);
		this.CostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CostLabel.Name = "CostLabel";
		this.CostLabel.Size = new System.Drawing.Size(64, 13);
		this.CostLabel.TabIndex = 11;
		this.CostLabel.Text = "Cost:";
		this.CostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.QuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.QuantityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.QuantityLabel.Location = new System.Drawing.Point(28, 32);
		this.QuantityLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.QuantityLabel.Name = "QuantityLabel";
		this.QuantityLabel.Size = new System.Drawing.Size(97, 13);
		this.QuantityLabel.TabIndex = 9;
		this.QuantityLabel.Text = "Box of:";
		this.QuantityLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CaliberDataGroupBox.Controls.Add(this.RemoveCaliberButton);
		this.CaliberDataGroupBox.Controls.Add(this.EditCaliberButton);
		this.CaliberDataGroupBox.Controls.Add(this.AddCaliberButton);
		this.CaliberDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.CaliberDataGroupBox.Location = new System.Drawing.Point(10, 245);
		this.CaliberDataGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.CaliberDataGroupBox.Name = "CaliberDataGroupBox";
		this.CaliberDataGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.CaliberDataGroupBox.Size = new System.Drawing.Size(515, 163);
		this.CaliberDataGroupBox.TabIndex = 2;
		this.CaliberDataGroupBox.TabStop = false;
		this.CaliberDataGroupBox.Text = "Cartridge Specific Data";
		this.RemoveCaliberButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RemoveCaliberButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RemoveCaliberButton.Location = new System.Drawing.Point(260, 135);
		this.RemoveCaliberButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveCaliberButton.Name = "RemoveCaliberButton";
		this.RemoveCaliberButton.Size = new System.Drawing.Size(56, 19);
		this.RemoveCaliberButton.TabIndex = 2;
		this.RemoveCaliberButton.Text = "Remove";
		this.RemoveCaliberButton.UseVisualStyleBackColor = true;
		this.EditCaliberButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditCaliberButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditCaliberButton.Location = new System.Drawing.Point(190, 135);
		this.EditCaliberButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditCaliberButton.Name = "EditCaliberButton";
		this.EditCaliberButton.Size = new System.Drawing.Size(56, 19);
		this.EditCaliberButton.TabIndex = 1;
		this.EditCaliberButton.Text = "Edit";
		this.EditCaliberButton.UseVisualStyleBackColor = true;
		this.AddCaliberButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AddCaliberButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AddCaliberButton.Location = new System.Drawing.Point(122, 135);
		this.AddCaliberButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddCaliberButton.Name = "AddCaliberButton";
		this.AddCaliberButton.Size = new System.Drawing.Size(56, 19);
		this.AddCaliberButton.TabIndex = 0;
		this.AddCaliberButton.Text = "Add";
		this.AddCaliberButton.UseVisualStyleBackColor = true;
		this.CrossUseCheckBox.AutoSize = true;
		this.CrossUseCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CrossUseCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CrossUseCheckBox.Location = new System.Drawing.Point(191, 26);
		this.CrossUseCheckBox.Name = "CrossUseCheckBox";
		this.CrossUseCheckBox.Size = new System.Drawing.Size(80, 17);
		this.CrossUseCheckBox.TabIndex = 40;
		this.CrossUseCheckBox.Text = "Cross Use?";
		this.CrossUseCheckBox.UseVisualStyleBackColor = true;
		base.AcceptButton = this.BulletOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.BulletCancelButton;
		base.ClientSize = new System.Drawing.Size(529, 555);
		base.ControlBox = false;
		base.Controls.Add(this.CaliberDataGroupBox);
		base.Controls.Add(this.InventoryGroupBox);
		base.Controls.Add(this.BulletCancelButton);
		base.Controls.Add(this.BulletOKButton);
		base.Controls.Add(this.GeneralGroupBox);
		base.Controls.Add(this.groupBox2);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cBulletForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Bullet";
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.BulletImage).EndInit();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.InventoryGroupBox.ResumeLayout(false);
		this.InventoryGroupBox.PerformLayout();
		this.CaliberDataGroupBox.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
