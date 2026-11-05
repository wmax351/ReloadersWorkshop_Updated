using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cToolForm : Form
{
	private const string cm_strTypeToolTip = "The general type of this tool or equipment.";

	private const string cm_strManufacturerToolTip = "Select the manufacturer of this tool or equipment.";

	private const string cm_strPartNumberToolTip = "Enter the manufacturer's part number for this tool or equipment.";

	private const string cm_strSerialNumberToolTip = "Enter this tool or equipment's serial number, if any.";

	private const string cm_strDescriptionToolTip = "Enter a description of this tool or equipment.";

	private const string cm_strNotesToolTip = "Enter any notes you might have for this tool or equipment.";

	private const string cm_strSourceToolTip = "Enter where you obtained this tool or equipment.";

	private const string cm_strPriceToolTip = "Enter what you paid for this tool or equipment.";

	private const string cm_strPurchaseDateToolTip = "Enter the date when you obtained this tool or equipment.";

	private const string cm_strOKButtonToolTip = "Click to add or update this tool or equipment with the above data.";

	private const string cm_strCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private const string cm_strCloseButtonToolTip = "Click to close this dialog and return to the main window.";

	private bool m_fAdd;

	private bool m_fViewOnly;

	private bool m_fChanged;

	private bool m_fInitialized;

	private bool m_fPopulating;

	private bool m_fUserTax;

	private cDataFiles m_DataFiles;

	private cTool m_Tool;

	private ToolTip m_TypeToolTip = new ToolTip();

	private ToolTip m_ManufacturerToolTip = new ToolTip();

	private ToolTip m_SourceToolTip = new ToolTip();

	private ToolTip m_PurchaseDateToolTip = new ToolTip();

	private ToolTip m_OKButtonToolTip = new ToolTip();

	private ToolTip m_CancelButtonToolTip = new ToolTip();

	private IContainer components;

	private GroupBox GeneralGroupBox;

	private cTextBox DescriptionTextBox;

	private cTextBox SerialNumberTextBox;

	private cTextBox PartNumberTextBox;

	private Label label5;

	private Label label4;

	private Label label3;

	private ComboBox ManufacturerCombo;

	private Label label2;

	private ComboBox TypeCombo;

	private Label label1;

	private GroupBox AcquisitionGroupBox;

	private Label TotalLabel;

	private Label label21;

	private cDoubleValueTextBox ShippingTextBox;

	private Label ShippingLabel;

	private cDoubleValueTextBox TaxTextBox;

	private Label TaxLabel;

	private ComboBox SourceCombo;

	private cDoubleValueTextBox PriceTextBox;

	private DateTimePicker PurchaseDatePicker;

	private Label PriceLabel;

	private Label label9;

	private Label label10;

	private cCancelButton FormCancelButton;

	private cOKButton OKButton;

	private cTextBox NotesTextBox;

	private GroupBox NotesGroup;

	public cTool Tool => m_Tool;

	public cToolForm(cTool Tool, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		if (Tool == null)
		{
			m_Tool = new cTool(cTool.eToolTypes.Other);
		}
		else
		{
			m_Tool = new cTool(Tool);
		}
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, FormCancelButton.Location.Y + FormCancelButton.Height + 20);
		if (!m_fViewOnly)
		{
			TypeCombo.SelectedIndexChanged += OnTypeChanged;
			ManufacturerCombo.SelectedIndexChanged += OnManufacturerChanged;
			PartNumberTextBox.TextChanged += OnPartNumberChanged;
			SerialNumberTextBox.TextChanged += OnSerialNumberChanged;
			DescriptionTextBox.TextChanged += OnDescriptionChanged;
			NotesTextBox.TextChanged += OnNotesChanged;
			SourceCombo.TextChanged += OnSourceChanged;
			PurchaseDatePicker.ValueChanged += OnPurchaseDateChanged;
			PriceTextBox.TextChanged += OnPriceChanged;
			TaxTextBox.TextChanged += OnTaxChanged;
			ShippingTextBox.TextChanged += OnShippingChanged;
		}
		else
		{
			PartNumberTextBox.ReadOnly = true;
			SerialNumberTextBox.ReadOnly = true;
			DescriptionTextBox.ReadOnly = true;
			NotesTextBox.ReadOnly = true;
			SourceCombo.Enabled = false;
			PurchaseDatePicker.Enabled = false;
			PriceTextBox.ReadOnly = true;
			TaxTextBox.ReadOnly = true;
			ShippingTextBox.ReadOnly = true;
		}
		string text = "Add Tool or Equipment";
		if (m_fViewOnly)
		{
			text = text.Replace("Add", "View");
			OKButton.Visible = false;
			FormCancelButton.Text = "Close";
			FormCancelButton.Location = new Point(ClientRectangle.Width / 2 - FormCancelButton.Width / 2, FormCancelButton.Location.Y);
			m_fAdd = false;
		}
		else if (Tool != null)
		{
			text = text.Replace("Add", "Edit");
			OKButton.Text = "Update";
			m_fAdd = false;
		}
		else
		{
			OKButton.Text = "Add";
			m_fAdd = true;
		}
		Text = text;
		SetStaticToolTips();
		SetInputParameters();
		PopulateTypeCombo();
		PopulateSourceCombo();
		PopulateToolData();
		m_fInitialized = true;
		UpdateButtons();
	}

	public void OnDescriptionChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Tool.Description = DescriptionTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnManufacturerChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Tool.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnNotesChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Tool.Notes = NotesTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnPartNumberChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Tool.PartNumber = PartNumberTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnPriceChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Tool.PurchasePrice = PriceTextBox.Value;
			if (m_DataFiles.Preferences.TaxRate != 0.0 && !m_fUserTax)
			{
				m_Tool.Tax = Math.Round(m_Tool.PurchasePrice * (m_DataFiles.Preferences.TaxRate / 100.0), 2);
				TaxTextBox.Value = m_Tool.Tax;
			}
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnPurchaseDateChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			try
			{
				m_Tool.PurchaseDate = PurchaseDatePicker.Value;
			}
			catch
			{
				m_Tool.PurchaseDate = DateTime.Today;
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnSerialNumberChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Tool.SerialNumber = SerialNumberTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnShippingChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Tool.Shipping = ShippingTextBox.Value;
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnSourceChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Tool.Source = SourceCombo.Text;
			if (string.IsNullOrEmpty(m_Tool.Source))
			{
				m_Tool.PurchasePrice = 0.0;
				m_Tool.Tax = 0.0;
				m_Tool.Shipping = 0.0;
				PopulateToolData();
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnTaxChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Tool.Tax = TaxTextBox.Value;
			m_fUserTax = true;
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnTypeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Tool.ToolType = (cTool.eToolTypes)TypeCombo.SelectedIndex;
			PopulateManufacturerCombo();
			PopulateToolData();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void PopulateToolData()
	{
		m_fPopulating = true;
		TypeCombo.SelectedItem = cTool.ToolTypeString(m_Tool.ToolType);
		if (TypeCombo.SelectedIndex < 0 && TypeCombo.Items.Count > 0)
		{
			TypeCombo.SelectedIndex = 0;
			m_Tool.ToolType = cTool.ToolTypeFromString(TypeCombo.Text);
		}
		ManufacturerCombo.SelectedItem = m_Tool.Manufacturer;
		if (ManufacturerCombo.SelectedIndex < 0 && ManufacturerCombo.Items.Count > 0)
		{
			ManufacturerCombo.SelectedIndex = 0;
			m_Tool.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
		}
		PartNumberTextBox.Value = m_Tool.PartNumber;
		SerialNumberTextBox.Value = m_Tool.SerialNumber;
		DescriptionTextBox.Value = m_Tool.Description;
		NotesTextBox.Value = m_Tool.Notes;
		SourceCombo.Text = m_Tool.Source;
		try
		{
			PurchaseDatePicker.Value = m_Tool.PurchaseDate;
		}
		catch
		{
			PurchaseDatePicker.Value = DateTime.Today;
			m_Tool.PurchaseDate = PurchaseDatePicker.Value;
			m_fChanged = true;
		}
		PriceTextBox.Value = m_Tool.PurchasePrice;
		TaxTextBox.Value = m_Tool.Tax;
		ShippingTextBox.Value = m_Tool.Shipping;
		SetTotal();
		m_fPopulating = false;
	}

	public void PopulateManufacturerCombo()
	{
		m_fPopulating = true;
		ManufacturerCombo.Items.Clear();
		if (m_fViewOnly)
		{
			ManufacturerCombo.Items.Add(m_Tool.Manufacturer);
			ManufacturerCombo.SelectedIndex = 0;
		}
		else
		{
			foreach (cManufacturer manufacturer in m_DataFiles.ManufacturerList)
			{
				if (manufacturer.Tools)
				{
					ManufacturerCombo.Items.Add(manufacturer);
				}
			}
			ManufacturerCombo.SelectedItem = m_Tool.Manufacturer;
			if (ManufacturerCombo.SelectedIndex < 0 && ManufacturerCombo.Items.Count > 0)
			{
				ManufacturerCombo.SelectedIndex = 0;
				m_Tool.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
			}
		}
		m_fPopulating = false;
	}

	public void PopulateSourceCombo()
	{
		m_fPopulating = true;
		SourceCombo.Items.Clear();
		foreach (cTool tool in m_DataFiles.ToolList)
		{
			if (!string.IsNullOrEmpty(tool.Source) && SourceCombo.FindStringExact(tool.Source) < 0)
			{
				SourceCombo.Items.Add(tool.Source);
			}
		}
		m_fPopulating = false;
	}

	public void PopulateTypeCombo()
	{
		m_fPopulating = true;
		TypeCombo.Items.Clear();
		if (m_fViewOnly || !m_fAdd)
		{
			TypeCombo.Items.Add(cTool.ToolTypeString(m_Tool.ToolType));
			TypeCombo.SelectedIndex = 0;
		}
		else
		{
			for (int i = 0; i < 11; i++)
			{
				TypeCombo.Items.Add(cTool.ToolTypeString((cTool.eToolTypes)i));
			}
			TypeCombo.SelectedItem = "Other";
			if (TypeCombo.SelectedIndex < 0 && TypeCombo.Items.Count > 0)
			{
				TypeCombo.SelectedIndex = 0;
			}
		}
		m_fPopulating = false;
		PopulateManufacturerCombo();
		PopulateToolData();
	}

	public void SetInputParameters()
	{
		PartNumberTextBox.Required = true;
		PartNumberTextBox.MaxLength = 35;
		SerialNumberTextBox.Required = false;
		SerialNumberTextBox.MaxLength = 35;
		DescriptionTextBox.Required = true;
		DescriptionTextBox.MaxLength = 60;
		NotesTextBox.MaxLength = 1000;
		SourceCombo.MaxLength = 35;
		cDataFiles.SetInputParameters(PriceTextBox, cDataFiles.eDataType.Cost);
		cDataFiles.SetInputParameters(TaxTextBox, cDataFiles.eDataType.Cost);
		cDataFiles.SetInputParameters(ShippingTextBox, cDataFiles.eDataType.Cost);
		PriceLabel.Text = $"Price ({m_DataFiles.Preferences.Currency}):";
		TaxLabel.Text = $"Tax ({m_DataFiles.Preferences.Currency}):";
		ShippingLabel.Text = $"Shipping ({m_DataFiles.Preferences.Currency}):";
		cDataFiles.SetInputParameters(PriceTextBox, cDataFiles.eDataType.Cost);
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			PartNumberTextBox.ToolTip = "Enter the manufacturer's part number for this tool or equipment.";
			SerialNumberTextBox.ToolTip = "Enter this tool or equipment's serial number, if any.";
			DescriptionTextBox.ToolTip = "Enter a description of this tool or equipment.";
			NotesTextBox.ToolTip = "Enter any notes you might have for this tool or equipment.";
			m_SourceToolTip.ShowAlways = true;
			m_SourceToolTip.RemoveAll();
			m_SourceToolTip.SetToolTip(SourceCombo, "Enter where you obtained this tool or equipment.");
			PriceTextBox.ToolTip = "Enter what you paid for this tool or equipment.";
			m_TypeToolTip.ShowAlways = true;
			m_TypeToolTip.RemoveAll();
			m_TypeToolTip.SetToolTip(TypeCombo, "The general type of this tool or equipment.");
			m_ManufacturerToolTip.ShowAlways = true;
			m_ManufacturerToolTip.RemoveAll();
			m_ManufacturerToolTip.SetToolTip(ManufacturerCombo, "Select the manufacturer of this tool or equipment.");
			m_PurchaseDateToolTip.ShowAlways = true;
			m_PurchaseDateToolTip.RemoveAll();
			m_PurchaseDateToolTip.SetToolTip(PurchaseDatePicker, "Enter the date when you obtained this tool or equipment.");
		}
	}

	private void SetTotal()
	{
		TotalLabel.Text = $"{m_Tool.PurchasePrice + m_Tool.Tax + m_Tool.Shipping:F2}";
	}

	public void UpdateButtons()
	{
		bool enabled = m_fChanged;
		string text = "The general type of this tool or equipment.";
		if (m_fViewOnly || !m_fAdd)
		{
			text += "\n\nThe type may not be changed when editing or viewing accessories.";
		}
		m_TypeToolTip.SetToolTip(TypeCombo, text);
		if (TypeCombo.SelectedIndex < 0 || ManufacturerCombo.SelectedIndex < 0)
		{
			enabled = false;
		}
		if (!PartNumberTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!DescriptionTextBox.ValueOK)
		{
			enabled = false;
		}
		PurchaseDatePicker.Enabled = !string.IsNullOrEmpty(SourceCombo.Text);
		PriceTextBox.ReadOnly = string.IsNullOrEmpty(SourceCombo.Text);
		TaxTextBox.ReadOnly = string.IsNullOrEmpty(SourceCombo.Text);
		ShippingTextBox.ReadOnly = string.IsNullOrEmpty(SourceCombo.Text);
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
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.DescriptionTextBox = new CommonLib.Controls.cTextBox();
		this.SerialNumberTextBox = new CommonLib.Controls.cTextBox();
		this.PartNumberTextBox = new CommonLib.Controls.cTextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.ManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.TypeCombo = new System.Windows.Forms.ComboBox();
		this.label1 = new System.Windows.Forms.Label();
		this.AcquisitionGroupBox = new System.Windows.Forms.GroupBox();
		this.TotalLabel = new System.Windows.Forms.Label();
		this.label21 = new System.Windows.Forms.Label();
		this.ShippingTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.ShippingLabel = new System.Windows.Forms.Label();
		this.TaxTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.TaxLabel = new System.Windows.Forms.Label();
		this.SourceCombo = new System.Windows.Forms.ComboBox();
		this.PriceTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.PurchaseDatePicker = new System.Windows.Forms.DateTimePicker();
		this.PriceLabel = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.FormCancelButton = new CommonLib.Controls.cCancelButton();
		this.OKButton = new CommonLib.Controls.cOKButton();
		this.NotesTextBox = new CommonLib.Controls.cTextBox();
		this.NotesGroup = new System.Windows.Forms.GroupBox();
		this.GeneralGroupBox.SuspendLayout();
		this.AcquisitionGroupBox.SuspendLayout();
		this.NotesGroup.SuspendLayout();
		base.SuspendLayout();
		this.GeneralGroupBox.Controls.Add(this.DescriptionTextBox);
		this.GeneralGroupBox.Controls.Add(this.SerialNumberTextBox);
		this.GeneralGroupBox.Controls.Add(this.PartNumberTextBox);
		this.GeneralGroupBox.Controls.Add(this.label5);
		this.GeneralGroupBox.Controls.Add(this.label4);
		this.GeneralGroupBox.Controls.Add(this.label3);
		this.GeneralGroupBox.Controls.Add(this.ManufacturerCombo);
		this.GeneralGroupBox.Controls.Add(this.label2);
		this.GeneralGroupBox.Controls.Add(this.TypeCombo);
		this.GeneralGroupBox.Controls.Add(this.label1);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(12, 12);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Size = new System.Drawing.Size(339, 170);
		this.GeneralGroupBox.TabIndex = 1;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.DescriptionTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.DescriptionTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DescriptionTextBox.Location = new System.Drawing.Point(107, 131);
		this.DescriptionTextBox.MaxLength = 35;
		this.DescriptionTextBox.Name = "DescriptionTextBox";
		this.DescriptionTextBox.Required = false;
		this.DescriptionTextBox.Size = new System.Drawing.Size(222, 20);
		this.DescriptionTextBox.TabIndex = 4;
		this.DescriptionTextBox.ToolTip = "";
		this.DescriptionTextBox.ValidChars = "";
		this.DescriptionTextBox.Value = "";
		this.SerialNumberTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.SerialNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SerialNumberTextBox.Location = new System.Drawing.Point(107, 105);
		this.SerialNumberTextBox.MaxLength = 35;
		this.SerialNumberTextBox.Name = "SerialNumberTextBox";
		this.SerialNumberTextBox.Required = false;
		this.SerialNumberTextBox.Size = new System.Drawing.Size(174, 20);
		this.SerialNumberTextBox.TabIndex = 3;
		this.SerialNumberTextBox.ToolTip = "";
		this.SerialNumberTextBox.ValidChars = "";
		this.SerialNumberTextBox.Value = "";
		this.PartNumberTextBox.BackColor = System.Drawing.Color.LightPink;
		this.PartNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PartNumberTextBox.Location = new System.Drawing.Point(107, 79);
		this.PartNumberTextBox.MaxLength = 35;
		this.PartNumberTextBox.Name = "PartNumberTextBox";
		this.PartNumberTextBox.Required = true;
		this.PartNumberTextBox.Size = new System.Drawing.Size(174, 20);
		this.PartNumberTextBox.TabIndex = 2;
		this.PartNumberTextBox.ToolTip = "";
		this.PartNumberTextBox.ValidChars = "";
		this.PartNumberTextBox.Value = "";
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label5.Location = new System.Drawing.Point(38, 134);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(63, 13);
		this.label5.TabIndex = 8;
		this.label5.Text = "Description:";
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label4.Location = new System.Drawing.Point(55, 108);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(46, 13);
		this.label4.TabIndex = 6;
		this.label4.Text = "Serial #:";
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(28, 82);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(73, 13);
		this.label3.TabIndex = 4;
		this.label3.Text = "Part #/Model:";
		this.ManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerCombo.FormattingEnabled = true;
		this.ManufacturerCombo.Location = new System.Drawing.Point(107, 51);
		this.ManufacturerCombo.Name = "ManufacturerCombo";
		this.ManufacturerCombo.Size = new System.Drawing.Size(174, 21);
		this.ManufacturerCombo.TabIndex = 1;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(28, 54);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(73, 13);
		this.label2.TabIndex = 2;
		this.label2.Text = "Manufacturer:";
		this.TypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.TypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TypeCombo.FormattingEnabled = true;
		this.TypeCombo.Items.AddRange(new object[10] { "Bipod / Monopod", "Firearm Parts", "Furniture", "Laser", "Light", "Magnifier", "Other", "Red Dot", "Scope", "Trigger" });
		this.TypeCombo.Location = new System.Drawing.Point(107, 24);
		this.TypeCombo.Name = "TypeCombo";
		this.TypeCombo.Size = new System.Drawing.Size(174, 21);
		this.TypeCombo.TabIndex = 0;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(15, 27);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(86, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "Accessory Type:";
		this.AcquisitionGroupBox.Controls.Add(this.TotalLabel);
		this.AcquisitionGroupBox.Controls.Add(this.label21);
		this.AcquisitionGroupBox.Controls.Add(this.ShippingTextBox);
		this.AcquisitionGroupBox.Controls.Add(this.ShippingLabel);
		this.AcquisitionGroupBox.Controls.Add(this.TaxTextBox);
		this.AcquisitionGroupBox.Controls.Add(this.TaxLabel);
		this.AcquisitionGroupBox.Controls.Add(this.SourceCombo);
		this.AcquisitionGroupBox.Controls.Add(this.PriceTextBox);
		this.AcquisitionGroupBox.Controls.Add(this.PurchaseDatePicker);
		this.AcquisitionGroupBox.Controls.Add(this.PriceLabel);
		this.AcquisitionGroupBox.Controls.Add(this.label9);
		this.AcquisitionGroupBox.Controls.Add(this.label10);
		this.AcquisitionGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AcquisitionGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.AcquisitionGroupBox.Location = new System.Drawing.Point(12, 188);
		this.AcquisitionGroupBox.Name = "AcquisitionGroupBox";
		this.AcquisitionGroupBox.Size = new System.Drawing.Size(339, 160);
		this.AcquisitionGroupBox.TabIndex = 9;
		this.AcquisitionGroupBox.TabStop = false;
		this.AcquisitionGroupBox.Text = "Acquisition Details";
		this.TotalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TotalLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TotalLabel.Location = new System.Drawing.Point(257, 130);
		this.TotalLabel.Name = "TotalLabel";
		this.TotalLabel.Size = new System.Drawing.Size(72, 20);
		this.TotalLabel.TabIndex = 11;
		this.TotalLabel.Text = "0.00";
		this.TotalLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label21.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label21.Location = new System.Drawing.Point(195, 132);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(56, 13);
		this.label21.TabIndex = 10;
		this.label21.Text = "Total:";
		this.label21.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.ShippingTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ShippingTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShippingTextBox.Location = new System.Drawing.Point(281, 102);
		this.ShippingTextBox.MaxValue = 0.0;
		this.ShippingTextBox.MinValue = 0.0;
		this.ShippingTextBox.Name = "ShippingTextBox";
		this.ShippingTextBox.NumDecimals = 0;
		this.ShippingTextBox.Size = new System.Drawing.Size(48, 20);
		this.ShippingTextBox.TabIndex = 4;
		this.ShippingTextBox.Text = "0";
		this.ShippingTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.ShippingTextBox.ToolTip = "";
		this.ShippingTextBox.Value = 0.0;
		this.ShippingTextBox.ZeroAllowed = true;
		this.ShippingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShippingLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShippingLabel.Location = new System.Drawing.Point(200, 105);
		this.ShippingLabel.Name = "ShippingLabel";
		this.ShippingLabel.Size = new System.Drawing.Size(75, 13);
		this.ShippingLabel.TabIndex = 9;
		this.ShippingLabel.Text = "Shipping ($):";
		this.ShippingLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.TaxTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TaxTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TaxTextBox.Location = new System.Drawing.Point(281, 76);
		this.TaxTextBox.MaxValue = 0.0;
		this.TaxTextBox.MinValue = 0.0;
		this.TaxTextBox.Name = "TaxTextBox";
		this.TaxTextBox.NumDecimals = 0;
		this.TaxTextBox.Size = new System.Drawing.Size(48, 20);
		this.TaxTextBox.TabIndex = 3;
		this.TaxTextBox.Text = "0";
		this.TaxTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TaxTextBox.ToolTip = "";
		this.TaxTextBox.Value = 0.0;
		this.TaxTextBox.ZeroAllowed = true;
		this.TaxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TaxLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TaxLabel.Location = new System.Drawing.Point(219, 79);
		this.TaxLabel.Name = "TaxLabel";
		this.TaxLabel.Size = new System.Drawing.Size(56, 13);
		this.TaxLabel.TabIndex = 7;
		this.TaxLabel.Text = "Tax ($):";
		this.TaxLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.SourceCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.SourceCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.SourceCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SourceCombo.FormattingEnabled = true;
		this.SourceCombo.Location = new System.Drawing.Point(107, 24);
		this.SourceCombo.Name = "SourceCombo";
		this.SourceCombo.Size = new System.Drawing.Size(222, 21);
		this.SourceCombo.TabIndex = 0;
		this.PriceTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.PriceTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PriceTextBox.Location = new System.Drawing.Point(281, 50);
		this.PriceTextBox.MaxValue = 0.0;
		this.PriceTextBox.MinValue = 0.0;
		this.PriceTextBox.Name = "PriceTextBox";
		this.PriceTextBox.NumDecimals = 0;
		this.PriceTextBox.Size = new System.Drawing.Size(48, 20);
		this.PriceTextBox.TabIndex = 2;
		this.PriceTextBox.Text = "0";
		this.PriceTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.PriceTextBox.ToolTip = "";
		this.PriceTextBox.Value = 0.0;
		this.PriceTextBox.ZeroAllowed = true;
		this.PurchaseDatePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PurchaseDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.PurchaseDatePicker.Location = new System.Drawing.Point(107, 50);
		this.PurchaseDatePicker.Name = "PurchaseDatePicker";
		this.PurchaseDatePicker.Size = new System.Drawing.Size(106, 20);
		this.PurchaseDatePicker.TabIndex = 1;
		this.PriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PriceLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PriceLabel.Location = new System.Drawing.Point(219, 53);
		this.PriceLabel.Name = "PriceLabel";
		this.PriceLabel.Size = new System.Drawing.Size(56, 13);
		this.PriceLabel.TabIndex = 4;
		this.PriceLabel.Text = "Price ($):";
		this.PriceLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label9.Location = new System.Drawing.Point(23, 53);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(81, 13);
		this.label9.TabIndex = 2;
		this.label9.Text = "Purchase Date:";
		this.label10.AutoSize = true;
		this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label10.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label10.Location = new System.Drawing.Point(23, 27);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(78, 13);
		this.label10.TabIndex = 0;
		this.label10.Text = "Acquired From:";
		this.FormCancelButton.ButtonType = CommonLib.Controls.cCancelButton.eButtonTypes.Cancel;
		this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FormCancelButton.Location = new System.Drawing.Point(194, 460);
		this.FormCancelButton.Name = "FormCancelButton";
		this.FormCancelButton.ShowToolTips = true;
		this.FormCancelButton.Size = new System.Drawing.Size(82, 23);
		this.FormCancelButton.TabIndex = 14;
		this.FormCancelButton.Text = "Cancel";
		this.FormCancelButton.ToolTip = "Click to cancel changes and exit.";
		this.FormCancelButton.UseVisualStyleBackColor = true;
		this.OKButton.ButtonType = CommonLib.Controls.cOKButton.eButtonTypes.OK;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(84, 460);
		this.OKButton.Name = "OKButton";
		this.OKButton.ShowToolTips = true;
		this.OKButton.Size = new System.Drawing.Size(82, 23);
		this.OKButton.TabIndex = 13;
		this.OKButton.Text = "OK";
		this.OKButton.ToolTip = "Click to accept changes and exit.";
		this.OKButton.UseVisualStyleBackColor = true;
		this.NotesTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.NotesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NotesTextBox.Location = new System.Drawing.Point(16, 21);
		this.NotesTextBox.MaxLength = 1000;
		this.NotesTextBox.Multiline = true;
		this.NotesTextBox.Name = "NotesTextBox";
		this.NotesTextBox.Required = false;
		this.NotesTextBox.Size = new System.Drawing.Size(307, 57);
		this.NotesTextBox.TabIndex = 0;
		this.NotesTextBox.ToolTip = "";
		this.NotesTextBox.ValidChars = "";
		this.NotesTextBox.Value = "";
		this.NotesGroup.Controls.Add(this.NotesTextBox);
		this.NotesGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.NotesGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.NotesGroup.Location = new System.Drawing.Point(12, 354);
		this.NotesGroup.Name = "NotesGroup";
		this.NotesGroup.Size = new System.Drawing.Size(339, 91);
		this.NotesGroup.TabIndex = 15;
		this.NotesGroup.TabStop = false;
		this.NotesGroup.Text = "Notes";
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.FormCancelButton;
		base.ClientSize = new System.Drawing.Size(360, 508);
		base.ControlBox = false;
		base.Controls.Add(this.NotesGroup);
		base.Controls.Add(this.FormCancelButton);
		base.Controls.Add(this.AcquisitionGroupBox);
		base.Controls.Add(this.OKButton);
		base.Controls.Add(this.GeneralGroupBox);
		base.Name = "cToolForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Tool";
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		this.AcquisitionGroupBox.ResumeLayout(false);
		this.AcquisitionGroupBox.PerformLayout();
		this.NotesGroup.ResumeLayout(false);
		this.NotesGroup.PerformLayout();
		base.ResumeLayout(false);
	}
}
