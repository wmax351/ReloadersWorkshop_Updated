using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cCostAnalysisForm : Form
{
	private cDataFiles m_DataFiles;

	private cCostAnalysisParms m_Parms;

	private bool m_fInitialized;

	private bool m_fPopulating;

	private IContainer components;

	private GroupBox FiltersGroupBox;

	private Label label2;

	private Label label1;

	private DateTimePicker EndDatePicker;

	private DateTimePicker StartDatePicker;

	private CheckBox ReloadsCheckBox;

	private CheckBox FactoryAmmoCheckBox;

	private CheckBox PowderCheckBox;

	private CheckBox PrimersCheckBox;

	private CheckBox CasesCheckBox;

	private CheckBox BulletsCheckBox;

	private Button PrintButton;

	private Button AnalysisCancelButton;

	private ComboBox ManufacturerCombo;

	private CheckBox OverviewCheckBox;

	private GroupBox groupBox1;

	private CheckBox ComponentsCheckBox;

	private CheckBox AdjustmentsCheckBox;

	private CheckBox InitialStockCheckBox;

	private CheckBox PurchasesCheckBox;

	private CheckBox FiredCheckBox;

	private ComboBox PurchaseLocationCombo;

	private Label ParmsOKLabel;

	public cCostAnalysisForm(cDataFiles DataFiles, cCostAnalysisParms Parms)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_Parms = Parms;
		SetClientSizeCore(FiltersGroupBox.Location.X + FiltersGroupBox.Width + 10, AnalysisCancelButton.Location.Y + AnalysisCancelButton.Height + 20);
		Initialize();
		UpdateButtons();
		m_fInitialized = true;
	}

	private void Initialize()
	{
		StartDatePicker.ValueChanged += OnStartDateChanged;
		EndDatePicker.ValueChanged += OnEndDateChanged;
		ComponentsCheckBox.Click += OnCheckBoxClicked;
		OverviewCheckBox.Click += OnCheckBoxClicked;
		AdjustmentsCheckBox.Click += OnCheckBoxClicked;
		InitialStockCheckBox.Click += OnCheckBoxClicked;
		PurchasesCheckBox.Click += OnCheckBoxClicked;
		FiredCheckBox.Click += OnCheckBoxClicked;
		BulletsCheckBox.Click += OnCheckBoxClicked;
		CasesCheckBox.Click += OnCheckBoxClicked;
		PrimersCheckBox.Click += OnCheckBoxClicked;
		PowderCheckBox.Click += OnCheckBoxClicked;
		ReloadsCheckBox.Click += OnCheckBoxClicked;
		FactoryAmmoCheckBox.Click += OnCheckBoxClicked;
		ManufacturerCombo.SelectedIndexChanged += OnManufacturerSelected;
		PurchaseLocationCombo.SelectedIndexChanged += OnLocationSelected;
		PrintButton.Click += OnPrintClicked;
		m_Parms.StartDate = m_DataFiles.FirstTransactionDate;
		m_Parms.EndDate = m_DataFiles.LastTransactionDate;
		Populate();
		PopulateLocationCombo();
	}

	private void OnCheckBoxClicked(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(sender as CheckBox).Checked = !(sender as CheckBox).Checked;
			switch ((sender as CheckBox).Name)
			{
			case "ActivityCheckBox":
				m_Parms.Activity = (sender as CheckBox).Checked;
				break;
			case "AdjustmentsCheckBox":
				m_Parms.Adjustments = (sender as CheckBox).Checked;
				break;
			case "BulletsCheckBox":
				m_Parms.Bullets = (sender as CheckBox).Checked;
				break;
			case "CasesCheckBox":
				m_Parms.Cases = (sender as CheckBox).Checked;
				break;
			case "ComponentsCheckBox":
				m_Parms.Components = (sender as CheckBox).Checked;
				break;
			case "FactoryAmmoCheckBox":
				m_Parms.Ammo = (sender as CheckBox).Checked;
				break;
			case "FiredCheckBox":
				m_Parms.Fired = (sender as CheckBox).Checked;
				break;
			case "InitialStockCheckBox":
				m_Parms.InitialStock = (sender as CheckBox).Checked;
				break;
			case "OverviewCheckBox":
				m_Parms.Overview = (sender as CheckBox).Checked;
				break;
			case "PowderCheckBox":
				m_Parms.Powder = (sender as CheckBox).Checked;
				break;
			case "PrimersCheckBox":
				m_Parms.Primers = (sender as CheckBox).Checked;
				break;
			case "PurchasesCheckBox":
				m_Parms.Purchases = (sender as CheckBox).Checked;
				break;
			case "ReloadsCheckBox":
				m_Parms.Reloads = (sender as CheckBox).Checked;
				break;
			}
			UpdateButtons();
		}
	}

	private void OnEndDateChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Parms.EndDate = EndDatePicker.Value;
			UpdateButtons();
		}
	}

	private void OnLocationSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (PurchaseLocationCombo.SelectedIndex > 0)
			{
				m_Parms.Location = (string)PurchaseLocationCombo.SelectedItem;
			}
			else
			{
				m_Parms.Location = "";
			}
			UpdateButtons();
		}
	}

	private void OnManufacturerSelected(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (ManufacturerCombo.SelectedIndex > 0)
			{
				m_Parms.Manufacturer = ManufacturerCombo.SelectedItem as cManufacturer;
			}
			else
			{
				m_Parms.Manufacturer = null;
			}
			Populate();
		}
	}

	private void OnPrintClicked(object sender, EventArgs args)
	{
		new cCostAnalysisPreviewDialog(m_DataFiles, m_Parms).ShowDialog();
	}

	private void OnStartDateChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Parms.StartDate = StartDatePicker.Value;
			UpdateButtons();
		}
	}

	private void Populate()
	{
		m_fPopulating = true;
		BulletsCheckBox.Checked = m_Parms.Bullets;
		CasesCheckBox.Checked = m_Parms.Cases;
		PowderCheckBox.Checked = m_Parms.Powder;
		PrimersCheckBox.Checked = m_Parms.Primers;
		ReloadsCheckBox.Checked = m_Parms.Reloads;
		FactoryAmmoCheckBox.Checked = m_Parms.Ammo;
		PurchasesCheckBox.Checked = m_Parms.Purchases;
		InitialStockCheckBox.Checked = m_Parms.InitialStock;
		AdjustmentsCheckBox.Checked = m_Parms.Adjustments;
		FiredCheckBox.Checked = m_Parms.Fired;
		OverviewCheckBox.Checked = m_Parms.Overview;
		ComponentsCheckBox.Checked = m_Parms.Components;
		m_fPopulating = false;
		PopulateManufacturersCombo();
		PopulateDates();
		UpdateButtons();
	}

	private void PopulateDates()
	{
		m_fPopulating = true;
		StartDatePicker.Value = m_Parms.StartDate;
		EndDatePicker.Value = m_Parms.EndDate;
		m_fPopulating = false;
	}

	private void PopulateLocationCombo()
	{
		PurchaseLocationCombo.Items.Clear();
		PurchaseLocationCombo.Items.Add("All Purchase Locations");
		foreach (string transactionSource in m_DataFiles.GetTransactionSourceList(cTransaction.eTransactionType.Purchase))
		{
			PurchaseLocationCombo.Items.Add(transactionSource);
		}
		PurchaseLocationCombo.SelectedIndex = 0;
	}

	private void PopulateManufacturersCombo()
	{
		m_fPopulating = true;
		cManufacturerList manufacturerList = m_Parms.ManufacturerList;
		ManufacturerCombo.Items.Clear();
		ManufacturerCombo.Items.Add("All Manufacturers");
		foreach (cManufacturer item in manufacturerList)
		{
			ManufacturerCombo.Items.Add(item);
		}
		if (m_Parms.Manufacturer == null)
		{
			ManufacturerCombo.SelectedIndex = 0;
		}
		else
		{
			ManufacturerCombo.SelectedItem = m_Parms.Manufacturer;
		}
		if (ManufacturerCombo.SelectedIndex < 0)
		{
			ManufacturerCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
	}

	private void SetChecks()
	{
	}

	private void UpdateButtons()
	{
		bool enabled = true;
		if (ManufacturerCombo.SelectedIndex <= 0)
		{
			BulletsCheckBox.Enabled = true;
			CasesCheckBox.Enabled = true;
			PowderCheckBox.Enabled = true;
			PrimersCheckBox.Enabled = true;
			FactoryAmmoCheckBox.Enabled = true;
			ReloadsCheckBox.Enabled = true;
		}
		else if (ManufacturerCombo.SelectedItem is cManufacturer cManufacturer2)
		{
			BulletsCheckBox.Enabled = cManufacturer2.Bullets;
			CasesCheckBox.Enabled = cManufacturer2.Cases;
			PowderCheckBox.Enabled = cManufacturer2.Powder;
			PrimersCheckBox.Enabled = cManufacturer2.Primers;
			FactoryAmmoCheckBox.Enabled = cManufacturer2.Ammo;
			ReloadsCheckBox.Enabled = cManufacturer2.Name == "Batch Editor";
			BulletsCheckBox.Checked = cManufacturer2.Bullets && BulletsCheckBox.Checked;
			CasesCheckBox.Checked = cManufacturer2.Cases && CasesCheckBox.Checked;
			PowderCheckBox.Checked = cManufacturer2.Powder && PowderCheckBox.Checked;
			PrimersCheckBox.Checked = cManufacturer2.Primers && PrimersCheckBox.Checked;
			FactoryAmmoCheckBox.Checked = cManufacturer2.Ammo && FactoryAmmoCheckBox.Checked;
			ReloadsCheckBox.Checked = !(cManufacturer2.Name != "Batch Editor") && ReloadsCheckBox.Checked;
		}
		if (!m_Parms.TransactionsExist())
		{
			enabled = false;
			ParmsOKLabel.Text = "No inventory activity found for the above search criteria.";
		}
		else
		{
			ParmsOKLabel.Text = "";
		}
		PrintButton.Enabled = enabled;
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
		this.FiltersGroupBox = new System.Windows.Forms.GroupBox();
		this.FiredCheckBox = new System.Windows.Forms.CheckBox();
		this.PurchaseLocationCombo = new System.Windows.Forms.ComboBox();
		this.PurchasesCheckBox = new System.Windows.Forms.CheckBox();
		this.AdjustmentsCheckBox = new System.Windows.Forms.CheckBox();
		this.label2 = new System.Windows.Forms.Label();
		this.InitialStockCheckBox = new System.Windows.Forms.CheckBox();
		this.label1 = new System.Windows.Forms.Label();
		this.EndDatePicker = new System.Windows.Forms.DateTimePicker();
		this.StartDatePicker = new System.Windows.Forms.DateTimePicker();
		this.ManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.ReloadsCheckBox = new System.Windows.Forms.CheckBox();
		this.FactoryAmmoCheckBox = new System.Windows.Forms.CheckBox();
		this.PowderCheckBox = new System.Windows.Forms.CheckBox();
		this.PrimersCheckBox = new System.Windows.Forms.CheckBox();
		this.CasesCheckBox = new System.Windows.Forms.CheckBox();
		this.BulletsCheckBox = new System.Windows.Forms.CheckBox();
		this.PrintButton = new System.Windows.Forms.Button();
		this.AnalysisCancelButton = new System.Windows.Forms.Button();
		this.OverviewCheckBox = new System.Windows.Forms.CheckBox();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.ComponentsCheckBox = new System.Windows.Forms.CheckBox();
		this.ParmsOKLabel = new System.Windows.Forms.Label();
		this.FiltersGroupBox.SuspendLayout();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.FiltersGroupBox.Controls.Add(this.FiredCheckBox);
		this.FiltersGroupBox.Controls.Add(this.PurchaseLocationCombo);
		this.FiltersGroupBox.Controls.Add(this.PurchasesCheckBox);
		this.FiltersGroupBox.Controls.Add(this.AdjustmentsCheckBox);
		this.FiltersGroupBox.Controls.Add(this.label2);
		this.FiltersGroupBox.Controls.Add(this.InitialStockCheckBox);
		this.FiltersGroupBox.Controls.Add(this.label1);
		this.FiltersGroupBox.Controls.Add(this.EndDatePicker);
		this.FiltersGroupBox.Controls.Add(this.StartDatePicker);
		this.FiltersGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FiltersGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FiltersGroupBox.Location = new System.Drawing.Point(298, 12);
		this.FiltersGroupBox.Name = "FiltersGroupBox";
		this.FiltersGroupBox.Size = new System.Drawing.Size(310, 157);
		this.FiltersGroupBox.TabIndex = 0;
		this.FiltersGroupBox.TabStop = false;
		this.FiltersGroupBox.Text = "Activity Search Criteria";
		this.FiredCheckBox.AutoCheck = false;
		this.FiredCheckBox.AutoSize = true;
		this.FiredCheckBox.Checked = true;
		this.FiredCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FiredCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FiredCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FiredCheckBox.Location = new System.Drawing.Point(196, 120);
		this.FiredCheckBox.Name = "FiredCheckBox";
		this.FiredCheckBox.Size = new System.Drawing.Size(49, 17);
		this.FiredCheckBox.TabIndex = 13;
		this.FiredCheckBox.Text = "Fired";
		this.FiredCheckBox.UseVisualStyleBackColor = true;
		this.PurchaseLocationCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.PurchaseLocationCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PurchaseLocationCombo.FormattingEnabled = true;
		this.PurchaseLocationCombo.Location = new System.Drawing.Point(100, 95);
		this.PurchaseLocationCombo.Name = "PurchaseLocationCombo";
		this.PurchaseLocationCombo.Size = new System.Drawing.Size(197, 21);
		this.PurchaseLocationCombo.TabIndex = 10;
		this.PurchasesCheckBox.AutoCheck = false;
		this.PurchasesCheckBox.AutoSize = true;
		this.PurchasesCheckBox.Checked = true;
		this.PurchasesCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.PurchasesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PurchasesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PurchasesCheckBox.Location = new System.Drawing.Point(18, 97);
		this.PurchasesCheckBox.Name = "PurchasesCheckBox";
		this.PurchasesCheckBox.Size = new System.Drawing.Size(76, 17);
		this.PurchasesCheckBox.TabIndex = 9;
		this.PurchasesCheckBox.Text = "Purchases";
		this.PurchasesCheckBox.UseVisualStyleBackColor = true;
		this.AdjustmentsCheckBox.AutoCheck = false;
		this.AdjustmentsCheckBox.AutoSize = true;
		this.AdjustmentsCheckBox.Checked = true;
		this.AdjustmentsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.AdjustmentsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AdjustmentsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AdjustmentsCheckBox.Location = new System.Drawing.Point(107, 120);
		this.AdjustmentsCheckBox.Name = "AdjustmentsCheckBox";
		this.AdjustmentsCheckBox.Size = new System.Drawing.Size(83, 17);
		this.AdjustmentsCheckBox.TabIndex = 12;
		this.AdjustmentsCheckBox.Text = "Adjustments";
		this.AdjustmentsCheckBox.UseVisualStyleBackColor = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(15, 46);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(72, 13);
		this.label2.TabIndex = 9;
		this.label2.Text = "End Date:";
		this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.InitialStockCheckBox.AutoCheck = false;
		this.InitialStockCheckBox.AutoSize = true;
		this.InitialStockCheckBox.Checked = true;
		this.InitialStockCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.InitialStockCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.InitialStockCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.InitialStockCheckBox.Location = new System.Drawing.Point(19, 120);
		this.InitialStockCheckBox.Name = "InitialStockCheckBox";
		this.InitialStockCheckBox.Size = new System.Drawing.Size(82, 17);
		this.InitialStockCheckBox.TabIndex = 11;
		this.InitialStockCheckBox.Text = "Inital Stock:";
		this.InitialStockCheckBox.UseVisualStyleBackColor = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(15, 23);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(72, 13);
		this.label1.TabIndex = 8;
		this.label1.Text = "Start Date:";
		this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.EndDatePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EndDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.EndDatePicker.Location = new System.Drawing.Point(93, 43);
		this.EndDatePicker.Name = "EndDatePicker";
		this.EndDatePicker.Size = new System.Drawing.Size(104, 20);
		this.EndDatePicker.TabIndex = 8;
		this.StartDatePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StartDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.StartDatePicker.Location = new System.Drawing.Point(93, 20);
		this.StartDatePicker.Name = "StartDatePicker";
		this.StartDatePicker.Size = new System.Drawing.Size(104, 20);
		this.StartDatePicker.TabIndex = 7;
		this.ManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerCombo.FormattingEnabled = true;
		this.ManufacturerCombo.Location = new System.Drawing.Point(25, 120);
		this.ManufacturerCombo.Name = "ManufacturerCombo";
		this.ManufacturerCombo.Size = new System.Drawing.Size(204, 21);
		this.ManufacturerCombo.TabIndex = 6;
		this.ReloadsCheckBox.AutoCheck = false;
		this.ReloadsCheckBox.AutoSize = true;
		this.ReloadsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ReloadsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ReloadsCheckBox.Location = new System.Drawing.Point(136, 97);
		this.ReloadsCheckBox.Name = "ReloadsCheckBox";
		this.ReloadsCheckBox.Size = new System.Drawing.Size(104, 17);
		this.ReloadsCheckBox.TabIndex = 5;
		this.ReloadsCheckBox.Text = "Reloaded Ammo";
		this.ReloadsCheckBox.UseVisualStyleBackColor = true;
		this.FactoryAmmoCheckBox.AutoCheck = false;
		this.FactoryAmmoCheckBox.AutoSize = true;
		this.FactoryAmmoCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FactoryAmmoCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FactoryAmmoCheckBox.Location = new System.Drawing.Point(25, 97);
		this.FactoryAmmoCheckBox.Name = "FactoryAmmoCheckBox";
		this.FactoryAmmoCheckBox.Size = new System.Drawing.Size(93, 17);
		this.FactoryAmmoCheckBox.TabIndex = 4;
		this.FactoryAmmoCheckBox.Text = "Factory Ammo";
		this.FactoryAmmoCheckBox.UseVisualStyleBackColor = true;
		this.PowderCheckBox.AutoCheck = false;
		this.PowderCheckBox.AutoSize = true;
		this.PowderCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderCheckBox.Location = new System.Drawing.Point(136, 74);
		this.PowderCheckBox.Name = "PowderCheckBox";
		this.PowderCheckBox.Size = new System.Drawing.Size(62, 17);
		this.PowderCheckBox.TabIndex = 3;
		this.PowderCheckBox.Text = "Powder";
		this.PowderCheckBox.UseVisualStyleBackColor = true;
		this.PrimersCheckBox.AutoCheck = false;
		this.PrimersCheckBox.AutoSize = true;
		this.PrimersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PrimersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PrimersCheckBox.Location = new System.Drawing.Point(25, 74);
		this.PrimersCheckBox.Name = "PrimersCheckBox";
		this.PrimersCheckBox.Size = new System.Drawing.Size(60, 17);
		this.PrimersCheckBox.TabIndex = 2;
		this.PrimersCheckBox.Text = "Primers";
		this.PrimersCheckBox.UseVisualStyleBackColor = true;
		this.CasesCheckBox.AutoCheck = false;
		this.CasesCheckBox.AutoSize = true;
		this.CasesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CasesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CasesCheckBox.Location = new System.Drawing.Point(136, 51);
		this.CasesCheckBox.Name = "CasesCheckBox";
		this.CasesCheckBox.Size = new System.Drawing.Size(55, 17);
		this.CasesCheckBox.TabIndex = 1;
		this.CasesCheckBox.Text = "Cases";
		this.CasesCheckBox.UseVisualStyleBackColor = true;
		this.BulletsCheckBox.AutoCheck = false;
		this.BulletsCheckBox.AutoSize = true;
		this.BulletsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletsCheckBox.Location = new System.Drawing.Point(25, 51);
		this.BulletsCheckBox.Name = "BulletsCheckBox";
		this.BulletsCheckBox.Size = new System.Drawing.Size(57, 17);
		this.BulletsCheckBox.TabIndex = 0;
		this.BulletsCheckBox.Text = "Bullets";
		this.BulletsCheckBox.UseVisualStyleBackColor = true;
		this.PrintButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.PrintButton.Location = new System.Drawing.Point(224, 208);
		this.PrintButton.Name = "PrintButton";
		this.PrintButton.Size = new System.Drawing.Size(75, 23);
		this.PrintButton.TabIndex = 2;
		this.PrintButton.Text = "Print";
		this.PrintButton.UseVisualStyleBackColor = true;
		this.AnalysisCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.AnalysisCancelButton.Location = new System.Drawing.Point(324, 208);
		this.AnalysisCancelButton.Name = "AnalysisCancelButton";
		this.AnalysisCancelButton.Size = new System.Drawing.Size(75, 23);
		this.AnalysisCancelButton.TabIndex = 3;
		this.AnalysisCancelButton.Text = "Close";
		this.AnalysisCancelButton.UseVisualStyleBackColor = true;
		this.OverviewCheckBox.AutoCheck = false;
		this.OverviewCheckBox.AutoSize = true;
		this.OverviewCheckBox.Checked = true;
		this.OverviewCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.OverviewCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.OverviewCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.OverviewCheckBox.Location = new System.Drawing.Point(25, 22);
		this.OverviewCheckBox.Name = "OverviewCheckBox";
		this.OverviewCheckBox.Size = new System.Drawing.Size(71, 17);
		this.OverviewCheckBox.TabIndex = 0;
		this.OverviewCheckBox.Text = "Overview";
		this.OverviewCheckBox.UseVisualStyleBackColor = true;
		this.groupBox1.Controls.Add(this.ComponentsCheckBox);
		this.groupBox1.Controls.Add(this.OverviewCheckBox);
		this.groupBox1.Controls.Add(this.ManufacturerCombo);
		this.groupBox1.Controls.Add(this.PrimersCheckBox);
		this.groupBox1.Controls.Add(this.BulletsCheckBox);
		this.groupBox1.Controls.Add(this.CasesCheckBox);
		this.groupBox1.Controls.Add(this.PowderCheckBox);
		this.groupBox1.Controls.Add(this.FactoryAmmoCheckBox);
		this.groupBox1.Controls.Add(this.ReloadsCheckBox);
		this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox1.Location = new System.Drawing.Point(13, 12);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(275, 157);
		this.groupBox1.TabIndex = 1;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Report Contents";
		this.ComponentsCheckBox.AutoCheck = false;
		this.ComponentsCheckBox.AutoSize = true;
		this.ComponentsCheckBox.Checked = true;
		this.ComponentsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ComponentsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComponentsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ComponentsCheckBox.Location = new System.Drawing.Point(140, 22);
		this.ComponentsCheckBox.Name = "ComponentsCheckBox";
		this.ComponentsCheckBox.Size = new System.Drawing.Size(99, 17);
		this.ComponentsCheckBox.TabIndex = 1;
		this.ComponentsCheckBox.Text = "Component List";
		this.ComponentsCheckBox.UseVisualStyleBackColor = true;
		this.ParmsOKLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ParmsOKLabel.ForeColor = System.Drawing.Color.Crimson;
		this.ParmsOKLabel.Location = new System.Drawing.Point(10, 172);
		this.ParmsOKLabel.Name = "ParmsOKLabel";
		this.ParmsOKLabel.Size = new System.Drawing.Size(598, 19);
		this.ParmsOKLabel.TabIndex = 4;
		this.ParmsOKLabel.Text = "Parms OK Label";
		this.ParmsOKLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		base.AcceptButton = this.PrintButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.AnalysisCancelButton;
		base.ClientSize = new System.Drawing.Size(623, 248);
		base.ControlBox = false;
		base.Controls.Add(this.ParmsOKLabel);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.AnalysisCancelButton);
		base.Controls.Add(this.PrintButton);
		base.Controls.Add(this.FiltersGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cCostAnalysisForm";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Cost Analysis Report";
		this.FiltersGroupBox.ResumeLayout(false);
		this.FiltersGroupBox.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}
}
