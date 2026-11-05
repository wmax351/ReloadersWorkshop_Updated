using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Controls;

namespace ReloadersWorkShop;

public class cPowderForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of Firearm for which this powder is used.";

	private const string cm_strManufacturerToolTip = "Manufacturer of this powder.";

	private const string cm_strModelToolTip = "Manufacturer's model or part number for this powder.";

	private const string cm_strShapeToolTip = "Shape of the kernels for this powder.";

	private const string cm_strWeightToolTip = "Weight, in pounds, that can be bought for the price specified.";

	private const string cm_strPriceToolTip = "Price for the specified weight of this powder.";

	private const string cm_strPowderOKButtonToolTip = "Click to add or update the powder with the above data.";

	private const string cm_strPowderCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private cPowder m_Powder;

	private cDataFiles m_DataFiles;

	private bool m_fViewOnly;

	private bool m_fInitialized;

	private bool m_fAdd;

	private bool m_fChanged;

	private string m_strOriginalModel = "";

	private ToolTip m_FirearmTypeToolTip = new ToolTip();

	private ToolTip m_ManufacturerToolTip = new ToolTip();

	private ToolTip m_ModelToolTip = new ToolTip();

	private ToolTip m_ShapeToolTip = new ToolTip();

	private ToolTip m_WeightToolTip = new ToolTip();

	private ToolTip m_PriceToolTip = new ToolTip();

	private ToolTip m_PowderOKButtonToolTip = new ToolTip();

	private ToolTip m_PowderCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private ComboBox ManufacturerCombo;

	private Button PowderCancelButton;

	private Button PowderOKButton;

	private GroupBox GeneralGroupBox;

	private GroupBox InventoryGroupBox;

	private ComboBox ShapeCombo;

	private cFirearmTypeCombo FirearmTypeCombo;

	private cDoubleValueTextBox CostTextBox;

	private Label CostEachLabel;

	private Label CostLabel;

	private Label QuantityLabel;

	private Button InventoryButton;

	private cDoubleValueTextBox QuantityTextBox;

	private Label CanWeightLabel;

	private Label CostLbLabel;

	private cTextBox ModelTextBox;

	private CheckBox CrossUseCheckBox;

	public cPowder Powder => m_Powder;

	public cPowderForm(cPowder Powder, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		if (Powder == null)
		{
			if (m_fViewOnly)
			{
				return;
			}
			m_fAdd = true;
			if (m_DataFiles.Preferences.LastPowder == null)
			{
				m_Powder = new cPowder();
			}
			else
			{
				if (m_DataFiles.Preferences.LastPowder != null)
				{
					m_Powder = new cPowder(m_DataFiles.Preferences.LastPowder);
				}
				m_Powder.Model = "";
				m_Powder.Shape = cPowder.ePowderShapes.Other;
				m_Powder.Cost = 0.0;
				m_Powder.Quantity = 0.0;
				m_Powder.TransactionList.Clear();
				m_Powder.RecalculateInventory(m_DataFiles);
			}
			PowderOKButton.Text = "Add";
		}
		else
		{
			m_Powder = new cPowder(Powder);
			m_strOriginalModel = m_Powder.Model;
			if (m_fViewOnly)
			{
				PowderOKButton.Visible = false;
				int num = Size.Width / 2 - PowderCancelButton.Width / 2;
				PowderCancelButton.Location = new Point(num, PowderCancelButton.Location.Y);
				PowderCancelButton.Text = "Close";
			}
			else
			{
				PowderOKButton.Text = "Update";
			}
		}
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, PowderCancelButton.Location.Y + PowderCancelButton.Height + 20);
		if (!m_fViewOnly)
		{
			FirearmTypeCombo.SelectedIndexChanged += OnFirearmTypeChanged;
			CrossUseCheckBox.Click += OnCrossUseClicked;
			ManufacturerCombo.SelectedIndexChanged += OnManufacturerSelected;
			ModelTextBox.TextChanged += OnModelChanged;
			ShapeCombo.SelectedIndexChanged += OnShapeChanged;
			QuantityTextBox.TextChanged += OnQuantityChanged;
			CostTextBox.TextChanged += OnPriceChanged;
		}
		else
		{
			ModelTextBox.ReadOnly = true;
			QuantityTextBox.ReadOnly = true;
			CostTextBox.ReadOnly = true;
		}
		InventoryButton.Click += OnInventoryClicked;
		SetInputParameters();
		FirearmTypeCombo.Value = m_Powder.FirearmType;
		CrossUseCheckBox.Checked = m_Powder.CrossUse;
		PopulateManufacturerCombo();
		ModelTextBox.Text = m_Powder.Model;
		if ((int)m_Powder.Shape < ShapeCombo.Items.Count)
		{
			ShapeCombo.SelectedIndex = (int)m_Powder.Shape;
		}
		else if (ShapeCombo.Items.Count > 0)
		{
			ShapeCombo.SelectedIndex = 0;
		}
		PopulateInventoryData();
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
			CostLabel.Text = "Value:";
		}
		else
		{
			InventoryButton.Visible = false;
			CostLabel.Text = $"Cost ({m_DataFiles.Preferences.Currency}):";
		}
		InventoryGroupBox.Text = "Inventory Info";
		Text = ((Powder == null) ? "Add" : ((!m_fViewOnly) ? "Edit" : "View")) + " Powder";
		SetStaticToolTips();
		m_fInitialized = true;
		UpdateButtons();
		if (!m_fViewOnly)
		{
			FirearmTypeCombo.Focus();
		}
		else
		{
			PowderCancelButton.Focus();
		}
	}

	private void OnCrossUseClicked(object sender, EventArgs e)
	{
		m_Powder.CrossUse = CrossUseCheckBox.Checked;
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnFirearmTypeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Powder.FirearmType = FirearmTypeCombo.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnInventoryClicked(object sender, EventArgs e)
	{
		cInventoryForm cInventoryForm2 = new cInventoryForm(m_Powder, m_DataFiles, m_fViewOnly);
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
		if (m_fInitialized && ManufacturerCombo.SelectedIndex >= 0)
		{
			m_Powder.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnModelChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Powder.Model = ModelTextBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnPriceChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Powder.Cost = CostTextBox.Value;
			m_fChanged = true;
			SetCostEach();
			UpdateButtons();
		}
	}

	private void OnQuantityChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			double quantity = cDataFiles.MetricToStandard(QuantityTextBox.Value, cDataFiles.eDataType.CanWeight) * 7000.0;
			m_Powder.Quantity = quantity;
			m_fChanged = true;
			SetCostEach();
			UpdateButtons();
		}
	}

	private void OnShapeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Powder.Shape = (cPowder.ePowderShapes)ShapeCombo.SelectedIndex;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void PopulateInventoryData()
	{
		double value = cDataFiles.StandardToMetric(m_DataFiles.SupplyQuantity(m_Powder) / 7000.0, cDataFiles.eDataType.CanWeight);
		QuantityTextBox.Value = value;
		CostTextBox.Value = m_DataFiles.SupplyCost(m_Powder);
		if (m_DataFiles.Preferences.TrackInventory)
		{
			CostTextBox.Text = $"{m_DataFiles.Preferences.Currency}{CostTextBox.Value:F2}";
		}
		SetCostEach();
	}

	private void PopulateManufacturerCombo()
	{
		ManufacturerCombo.Items.Clear();
		if (!m_fViewOnly)
		{
			cManufacturer cManufacturer2 = null;
			foreach (cManufacturer manufacturer in m_DataFiles.ManufacturerList)
			{
				if (manufacturer.Powder)
				{
					ManufacturerCombo.Items.Add(manufacturer);
					if (manufacturer.CompareTo(m_Powder.Manufacturer) == 0)
					{
						cManufacturer2 = manufacturer;
					}
				}
			}
			if (cManufacturer2 != null)
			{
				ManufacturerCombo.SelectedItem = cManufacturer2;
			}
			if (ManufacturerCombo.SelectedIndex < 0 && ManufacturerCombo.Items.Count > 0)
			{
				ManufacturerCombo.SelectedIndex = 0;
			}
		}
		else
		{
			ManufacturerCombo.Items.Clear();
			ManufacturerCombo.Items.Add(m_Powder.Manufacturer);
			ManufacturerCombo.SelectedIndex = 0;
		}
		if (m_Powder.Manufacturer == null)
		{
			m_Powder.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
		}
	}

	private void SetCostEach()
	{
		double num = ((QuantityTextBox.Value > 0.0) ? (CostTextBox.Value / QuantityTextBox.Value) : 0.0);
		if (m_DataFiles.Preferences.TrackInventory)
		{
			num = m_DataFiles.SupplyCostEach(m_Powder) * cDataFiles.StandardToMetric(7000.0, cDataFiles.eDataType.CanWeight);
		}
		CostLbLabel.Text = $"Cost/{cDataFiles.MetricString(cDataFiles.eDataType.CanWeight)}:";
		CostEachLabel.Text = $"{m_DataFiles.Preferences.Currency}{num:F2}";
		CanWeightLabel.Text = string.Format("{0}{1}", cDataFiles.MetricString(cDataFiles.eDataType.CanWeight), (QuantityTextBox.Value != 1.0) ? "s" : "");
	}

	private void SetInputParameters()
	{
		cDataFiles.SetInputParameters(QuantityTextBox, cDataFiles.eDataType.Quantity, fPowder: true);
		cDataFiles.SetInputParameters(CostTextBox, cDataFiles.eDataType.Cost);
	}

	private void SetMinMax()
	{
		QuantityTextBox.MinValue = 0.0;
		CostTextBox.MinValue = 0.0;
		if (CostTextBox.Value > 0.0)
		{
			QuantityTextBox.MinValue = 0.01;
		}
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_FirearmTypeToolTip.ShowAlways = true;
			m_FirearmTypeToolTip.RemoveAll();
			m_FirearmTypeToolTip.SetToolTip(FirearmTypeCombo, "Type of Firearm for which this powder is used.");
			m_ManufacturerToolTip.ShowAlways = true;
			m_ManufacturerToolTip.RemoveAll();
			m_ManufacturerToolTip.SetToolTip(ManufacturerCombo, "Manufacturer of this powder.");
			ModelTextBox.ToolTip = "Manufacturer's model or part number for this powder.";
			m_ShapeToolTip.ShowAlways = true;
			m_ShapeToolTip.RemoveAll();
			m_ShapeToolTip.SetToolTip(ShapeCombo, "Shape of the kernels for this powder.");
			QuantityTextBox.ToolTip = "Weight, in pounds, that can be bought for the price specified.";
			CostTextBox.ToolTip = "Price for the specified weight of this powder.";
			m_PowderOKButtonToolTip.ShowAlways = true;
			m_PowderOKButtonToolTip.RemoveAll();
			m_PowderOKButtonToolTip.SetToolTip(PowderOKButton, "Click to add or update the powder with the above data.");
			m_PowderCancelButtonToolTip.ShowAlways = true;
			m_PowderCancelButtonToolTip.RemoveAll();
			m_PowderCancelButtonToolTip.SetToolTip(PowderCancelButton, "Click to cancel changes and return to the main window.");
		}
	}

	private void UpdateButtons()
	{
		if (m_fViewOnly)
		{
			return;
		}
		SetMinMax();
		bool enabled = m_fChanged;
		string text = "Manufacturer's model or part number for this powder.";
		if (!ModelTextBox.ValueOK)
		{
			enabled = false;
		}
		if (m_fAdd)
		{
			bool flag = false;
			foreach (cPowder powder in m_DataFiles.PowderList)
			{
				if (m_Powder.CompareTo(powder) == 0)
				{
					enabled = false;
					text += "\n\nThis Manufacturer/Type combination already exists.  Duplicates are not allowed.";
					flag = true;
					break;
				}
			}
			if (flag)
			{
				ModelTextBox.BackColor = Color.LightPink;
			}
			else
			{
				ModelTextBox.BackColor = SystemColors.Window;
			}
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_ModelToolTip.SetToolTip(ModelTextBox, text);
		}
		if (!QuantityTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!CostTextBox.ValueOK)
		{
			enabled = false;
		}
		PowderOKButton.Enabled = enabled;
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
		this.CostLbLabel = new System.Windows.Forms.Label();
		this.ManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.PowderCancelButton = new System.Windows.Forms.Button();
		this.PowderOKButton = new System.Windows.Forms.Button();
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.ModelTextBox = new CommonLib.Controls.cTextBox();
		this.FirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.ShapeCombo = new System.Windows.Forms.ComboBox();
		this.InventoryGroupBox = new System.Windows.Forms.GroupBox();
		this.CanWeightLabel = new System.Windows.Forms.Label();
		this.QuantityTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.InventoryButton = new System.Windows.Forms.Button();
		this.CostTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.CostEachLabel = new System.Windows.Forms.Label();
		this.CostLabel = new System.Windows.Forms.Label();
		this.QuantityLabel = new System.Windows.Forms.Label();
		this.CrossUseCheckBox = new System.Windows.Forms.CheckBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		this.GeneralGroupBox.SuspendLayout();
		this.InventoryGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(6, 30);
		label.Name = "label8";
		label.Size = new System.Drawing.Size(90, 13);
		label.TabIndex = 32;
		label.Text = "Firearm Type:";
		label.TextAlign = System.Drawing.ContentAlignment.TopRight;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(9, 60);
		label2.Name = "label1";
		label2.Size = new System.Drawing.Size(89, 13);
		label2.TabIndex = 31;
		label2.Text = "Manufacturer:";
		label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(12, 112);
		label3.Name = "label2";
		label3.Size = new System.Drawing.Size(84, 17);
		label3.TabIndex = 35;
		label3.Text = "Shape:";
		label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(15, 87);
		label4.Name = "label3";
		label4.Size = new System.Drawing.Size(81, 17);
		label4.TabIndex = 37;
		label4.Text = "Model/ID:";
		label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CostLbLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CostLbLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CostLbLabel.Location = new System.Drawing.Point(359, 32);
		this.CostLbLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CostLbLabel.Name = "CostLbLabel";
		this.CostLbLabel.Size = new System.Drawing.Size(67, 17);
		this.CostLbLabel.TabIndex = 18;
		this.CostLbLabel.Text = "Cost/Kilo:";
		this.CostLbLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.ManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerCombo.FormattingEnabled = true;
		this.ManufacturerCombo.Location = new System.Drawing.Point(102, 57);
		this.ManufacturerCombo.Name = "ManufacturerCombo";
		this.ManufacturerCombo.Size = new System.Drawing.Size(150, 21);
		this.ManufacturerCombo.Sorted = true;
		this.ManufacturerCombo.TabIndex = 1;
		this.PowderCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.PowderCancelButton.Location = new System.Drawing.Point(279, 277);
		this.PowderCancelButton.Name = "PowderCancelButton";
		this.PowderCancelButton.Size = new System.Drawing.Size(75, 24);
		this.PowderCancelButton.TabIndex = 3;
		this.PowderCancelButton.Text = "Cancel";
		this.PowderCancelButton.UseVisualStyleBackColor = true;
		this.PowderOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.PowderOKButton.Location = new System.Drawing.Point(182, 277);
		this.PowderOKButton.Name = "PowderOKButton";
		this.PowderOKButton.Size = new System.Drawing.Size(75, 24);
		this.PowderOKButton.TabIndex = 2;
		this.PowderOKButton.Text = "OK";
		this.PowderOKButton.UseVisualStyleBackColor = true;
		this.GeneralGroupBox.Controls.Add(this.CrossUseCheckBox);
		this.GeneralGroupBox.Controls.Add(this.ModelTextBox);
		this.GeneralGroupBox.Controls.Add(this.FirearmTypeCombo);
		this.GeneralGroupBox.Controls.Add(this.ShapeCombo);
		this.GeneralGroupBox.Controls.Add(label4);
		this.GeneralGroupBox.Controls.Add(label);
		this.GeneralGroupBox.Controls.Add(label2);
		this.GeneralGroupBox.Controls.Add(this.ManufacturerCombo);
		this.GeneralGroupBox.Controls.Add(label3);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(10, 12);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Size = new System.Drawing.Size(515, 149);
		this.GeneralGroupBox.TabIndex = 0;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.ModelTextBox.BackColor = System.Drawing.Color.LightPink;
		this.ModelTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ModelTextBox.Location = new System.Drawing.Point(102, 84);
		this.ModelTextBox.Name = "ModelTextBox";
		this.ModelTextBox.Required = true;
		this.ModelTextBox.Size = new System.Drawing.Size(150, 20);
		this.ModelTextBox.TabIndex = 38;
		this.ModelTextBox.ToolTip = "";
		this.ModelTextBox.Value = "";
		this.FirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmTypeCombo.DropDownWidth = 115;
		this.FirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeCombo.FormattingEnabled = true;
		this.FirearmTypeCombo.IncludeShotgun = false;
		this.FirearmTypeCombo.Items.AddRange(new object[56]
		{
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle"
		});
		this.FirearmTypeCombo.Location = new System.Drawing.Point(102, 27);
		this.FirearmTypeCombo.Name = "FirearmTypeCombo";
		this.FirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.FirearmTypeCombo.TabIndex = 0;
		this.FirearmTypeCombo.ToolTip = "";
		this.FirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.ShapeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ShapeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShapeCombo.FormattingEnabled = true;
		this.ShapeCombo.Items.AddRange(new object[4] { "Spherical", "Extruded", "Flake", "Other" });
		this.ShapeCombo.Location = new System.Drawing.Point(102, 109);
		this.ShapeCombo.Name = "ShapeCombo";
		this.ShapeCombo.Size = new System.Drawing.Size(120, 21);
		this.ShapeCombo.TabIndex = 3;
		this.InventoryGroupBox.Controls.Add(this.CanWeightLabel);
		this.InventoryGroupBox.Controls.Add(this.QuantityTextBox);
		this.InventoryGroupBox.Controls.Add(this.InventoryButton);
		this.InventoryGroupBox.Controls.Add(this.CostTextBox);
		this.InventoryGroupBox.Controls.Add(this.CostEachLabel);
		this.InventoryGroupBox.Controls.Add(this.CostLbLabel);
		this.InventoryGroupBox.Controls.Add(this.CostLabel);
		this.InventoryGroupBox.Controls.Add(this.QuantityLabel);
		this.InventoryGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.InventoryGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.InventoryGroupBox.Location = new System.Drawing.Point(10, 167);
		this.InventoryGroupBox.Name = "InventoryGroupBox";
		this.InventoryGroupBox.Size = new System.Drawing.Size(515, 99);
		this.InventoryGroupBox.TabIndex = 1;
		this.InventoryGroupBox.TabStop = false;
		this.InventoryGroupBox.Text = "Costs && Pricing";
		this.CanWeightLabel.AutoSize = true;
		this.CanWeightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CanWeightLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CanWeightLabel.Location = new System.Drawing.Point(191, 32);
		this.CanWeightLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CanWeightLabel.Name = "CanWeightLabel";
		this.CanWeightLabel.Size = new System.Drawing.Size(29, 13);
		this.CanWeightLabel.TabIndex = 21;
		this.CanWeightLabel.Text = "Kilos";
		this.CanWeightLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.QuantityTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.QuantityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.QuantityTextBox.Location = new System.Drawing.Point(130, 29);
		this.QuantityTextBox.MaxLength = 7;
		this.QuantityTextBox.MaxValue = 0.0;
		this.QuantityTextBox.MinValue = 0.0;
		this.QuantityTextBox.Name = "QuantityTextBox";
		this.QuantityTextBox.NumDecimals = 2;
		this.QuantityTextBox.Size = new System.Drawing.Size(56, 20);
		this.QuantityTextBox.TabIndex = 0;
		this.QuantityTextBox.Text = "0.00";
		this.QuantityTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.QuantityTextBox.ToolTip = "";
		this.QuantityTextBox.Value = 0.0;
		this.QuantityTextBox.ZeroAllowed = true;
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
		this.CostTextBox.Location = new System.Drawing.Point(307, 29);
		this.CostTextBox.MaxLength = 7;
		this.CostTextBox.MaxValue = 0.0;
		this.CostTextBox.MinValue = 0.0;
		this.CostTextBox.Name = "CostTextBox";
		this.CostTextBox.NumDecimals = 2;
		this.CostTextBox.Size = new System.Drawing.Size(48, 20);
		this.CostTextBox.TabIndex = 1;
		this.CostTextBox.Text = "0.00";
		this.CostTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.CostTextBox.ToolTip = "";
		this.CostTextBox.Value = 0.0;
		this.CostTextBox.ZeroAllowed = true;
		this.CostEachLabel.AutoSize = true;
		this.CostEachLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CostEachLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.CostEachLabel.Location = new System.Drawing.Point(430, 32);
		this.CostEachLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CostEachLabel.Name = "CostEachLabel";
		this.CostEachLabel.Size = new System.Drawing.Size(39, 13);
		this.CostEachLabel.TabIndex = 15;
		this.CostEachLabel.Text = "$0.00";
		this.CostEachLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CostLabel.Location = new System.Drawing.Point(253, 32);
		this.CostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CostLabel.Name = "CostLabel";
		this.CostLabel.Size = new System.Drawing.Size(49, 17);
		this.CostLabel.TabIndex = 17;
		this.CostLabel.Text = "Cost:";
		this.CostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.QuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.QuantityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.QuantityLabel.Location = new System.Drawing.Point(18, 32);
		this.QuantityLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.QuantityLabel.Name = "QuantityLabel";
		this.QuantityLabel.Size = new System.Drawing.Size(107, 17);
		this.QuantityLabel.TabIndex = 16;
		this.QuantityLabel.Text = "Can of:";
		this.QuantityLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CrossUseCheckBox.AutoSize = true;
		this.CrossUseCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CrossUseCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CrossUseCheckBox.Location = new System.Drawing.Point(208, 31);
		this.CrossUseCheckBox.Name = "CrossUseCheckBox";
		this.CrossUseCheckBox.Size = new System.Drawing.Size(80, 17);
		this.CrossUseCheckBox.TabIndex = 39;
		this.CrossUseCheckBox.Text = "Cross Use?";
		this.CrossUseCheckBox.UseVisualStyleBackColor = true;
		base.AcceptButton = this.PowderOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.PowderCancelButton;
		base.ClientSize = new System.Drawing.Size(522, 311);
		base.ControlBox = false;
		base.Controls.Add(this.InventoryGroupBox);
		base.Controls.Add(this.PowderCancelButton);
		base.Controls.Add(this.PowderOKButton);
		base.Controls.Add(this.GeneralGroupBox);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cPowderForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Powder";
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		this.InventoryGroupBox.ResumeLayout(false);
		this.InventoryGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
