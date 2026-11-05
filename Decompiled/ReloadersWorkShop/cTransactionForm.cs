using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cTransactionForm : Form
{
	private const string cm_strDateToolTip = "Date of activity.";

	private const string cm_strTypeToolTip = "Type of activity.";

	private const string cm_strPurchaseSourceToolTip = "The store (or gun show, etc.) where you purchased the component.";

	private const string cm_strAdjustReasonToolTip = "The reason for the adjustment.";

	private const string cm_strSourceToolTip = "The source of this activity.";

	private const string cm_strQuantityToolTip = "Quantity (or weight, for powders), being purchased or adjusted.";

	private const string cm_strCostToolTip = "Cost of the quantity (or weight, for powders) of the component being purchased or adjusted.";

	private const string cm_strTaxToolTip = "Taxes paid for this purchase or stock.";

	private const string cm_strShippingToolTip = "Shipping paid for this purchase or stock.";

	private cTransaction m_Transaction;

	private cDataFiles m_DataFiles;

	private bool m_fReload;

	private bool m_fViewOnly;

	private bool m_fAdd;

	private bool m_fChanged;

	private double m_dRefQuantity;

	private bool m_fInitialized;

	private bool m_fPopulating;

	private ToolTip m_DateToolTip = new ToolTip();

	private ToolTip m_TypeToolTip = new ToolTip();

	private ToolTip m_SourceToolTip = new ToolTip();

	private IContainer components;

	private GroupBox TransactionGroupBox;

	private ComboBox TransactionTypeCombo;

	private Label label2;

	private DateTimePicker DatePicker;

	private Label DateLabel;

	private Label SourceLabel;

	private GroupBox CostsGroup;

	private Label label10;

	private Label TaxLabel;

	private Label CostLabel;

	private Label label7;

	private Label AvgCostLabel;

	private Label AvgCostEachLabel;

	private cDoubleValueTextBox TotalTextBox;

	private cDoubleValueTextBox TaxTextBox;

	private cDoubleValueTextBox CostTextBox;

	private cDoubleValueTextBox ShippingTextBox;

	private Label ShippingLabel;

	private ComboBox SourceCombo;

	private Label PowderWeightLabel;

	private cDoubleValueTextBox QuantityTextBox;

	private Label ComponentLabel;

	private Label StartDateLabel;

	private cOKButton OKButton;

	private cCancelButton FormCancelButton;

	public cTransaction Transaction => m_Transaction;

	public cTransactionForm(cSupply Supply, cDataFiles DataFiles)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_Transaction = new cTransaction();
		m_Transaction.Supply = Supply;
		m_Transaction.TransactionType = m_DataFiles.Preferences.LastActivity;
		if (Supply is cAmmo)
		{
			m_fReload = (Supply as cAmmo).BatchID != 0;
		}
		switch (m_Transaction.TransactionType)
		{
		case cTransaction.eTransactionType.SetStockLevel:
			m_Transaction.Source = "";
			break;
		case cTransaction.eTransactionType.Purchase:
			m_Transaction.Source = m_DataFiles.Preferences.LastPurchaseSource;
			break;
		case cTransaction.eTransactionType.AddStock:
			m_Transaction.Source = m_DataFiles.Preferences.LastAddStockReason;
			break;
		case cTransaction.eTransactionType.ReduceStock:
			m_Transaction.Source = m_DataFiles.Preferences.LastReduceStockReason;
			break;
		case cTransaction.eTransactionType.Fired:
			m_Transaction.Source = m_DataFiles.Preferences.LastFiredLocation;
			break;
		}
		Text = "Add Activity";
		m_fAdd = true;
		OKButton.ButtonType = cOKButton.eButtonTypes.Add;
		Initialize();
	}

	public cTransactionForm(cTransaction Transaction, cDataFiles DataFiles, bool fReload = false)
	{
		InitializeComponent();
		m_Transaction = new cTransaction(Transaction);
		m_DataFiles = DataFiles;
		m_fReload = fReload;
		Text = "Edit Activity";
		m_fAdd = false;
		if (m_Transaction.Supply.SupplyType == cSupply.eSupplyTypes.Powder)
		{
			m_Transaction.Quantity /= 7000.0;
		}
		m_dRefQuantity = m_Transaction.Quantity;
		OKButton.ButtonType = cOKButton.eButtonTypes.Update;
		Initialize();
	}

	private void Initialize()
	{
		SetClientSizeCore(TransactionGroupBox.Location.X + TransactionGroupBox.Width + 10, FormCancelButton.Location.Y + FormCancelButton.Height + 20);
		TransactionTypeCombo.SelectedIndexChanged += OnTransactionTypeChanged;
		SourceCombo.TextChanged += OnSourceChanged;
		DatePicker.ValueChanged += OnDateChanged;
		QuantityTextBox.TextChanged += OnQuantityChanged;
		CostTextBox.TextChanged += OnCostChanged;
		TaxTextBox.TextChanged += OnTaxChanged;
		ShippingTextBox.TextChanged += OnShippingChanged;
		OKButton.Click += OnOKClicked;
		SetInputParameters();
		SetStaticToolTips();
		PopulateTransactionTypeCombo();
		SetTransactionTypeControls();
		PopulateSourceCombo();
		PopulateTransactionData();
		SetMinMax();
		m_fInitialized = true;
	}

	private void OnCostChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			double value = CostTextBox.Value;
			m_Transaction.Cost = value;
			if (m_DataFiles.Preferences.TaxRate != 0.0 && (m_Transaction.TransactionType == cTransaction.eTransactionType.Purchase || m_Transaction.TransactionType == cTransaction.eTransactionType.SetStockLevel))
			{
				m_Transaction.Tax = m_Transaction.Cost * (m_DataFiles.Preferences.TaxRate / 100.0);
			}
			TaxTextBox.Value = m_Transaction.Tax;
			TotalTextBox.Value = m_Transaction.Cost + m_Transaction.Tax + m_Transaction.Shipping;
			SetAvgCost();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnDateChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Transaction.Date = DatePicker.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		m_Transaction.ApplyTax = m_Transaction.Tax != 0.0;
		if (m_Transaction.Supply.SupplyType == cSupply.eSupplyTypes.Powder)
		{
			m_Transaction.Quantity = cDataFiles.MetricToStandard(m_Transaction.Quantity, cDataFiles.eDataType.CanWeight) * 7000.0;
		}
		m_DataFiles.Preferences.LastActivity = m_Transaction.TransactionType;
		switch (m_Transaction.TransactionType)
		{
		case cTransaction.eTransactionType.AddStock:
			m_DataFiles.Preferences.LastAddStockReason = SourceCombo.Text;
			break;
		case cTransaction.eTransactionType.Purchase:
			m_DataFiles.Preferences.LastPurchaseSource = SourceCombo.Text;
			break;
		case cTransaction.eTransactionType.ReduceStock:
			m_DataFiles.Preferences.LastReduceStockReason = SourceCombo.Text;
			break;
		case cTransaction.eTransactionType.Fired:
			m_DataFiles.Preferences.LastFiredLocation = SourceCombo.Text;
			break;
		case cTransaction.eTransactionType.SetStockLevel:
			m_Transaction.Date = new DateTime(m_Transaction.Date.Year, m_Transaction.Date.Month, m_Transaction.Date.Day, 0, 0, 0);
			break;
		}
	}

	private void OnQuantityChanged(object sender, EventArgs e)
	{
		if (!m_fInitialized || m_fPopulating)
		{
			return;
		}
		double value = QuantityTextBox.Value;
		m_Transaction.Quantity = value;
		m_fChanged = true;
		if (m_Transaction.TransactionType == cTransaction.eTransactionType.ReduceStock || m_Transaction.TransactionType == cTransaction.eTransactionType.Fired)
		{
			double num = m_DataFiles.SupplyCostEach(m_Transaction.Supply);
			if (m_Transaction.Supply.SupplyType == cSupply.eSupplyTypes.Powder)
			{
				num = cDataFiles.StandardToMetric(num * 7000.0, cDataFiles.eDataType.CanWeight);
			}
			m_Transaction.Cost = num * m_Transaction.Quantity;
			CostTextBox.Value = m_Transaction.Cost;
			TotalTextBox.Value = m_Transaction.Cost;
		}
		SetAvgCost();
		UpdateButtons();
	}

	private void OnShippingChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Transaction.Shipping = ShippingTextBox.Value;
			TotalTextBox.Value = m_Transaction.Cost + m_Transaction.Tax + m_Transaction.Shipping;
			m_fChanged = true;
			SetAvgCost();
			UpdateButtons();
		}
	}

	private void OnSourceChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Transaction.Source = SourceCombo.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnTaxChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Transaction.Tax = TaxTextBox.Value;
			TotalTextBox.Value = m_Transaction.Cost + m_Transaction.Tax + m_Transaction.Shipping;
			m_fChanged = true;
			SetAvgCost();
			UpdateButtons();
		}
	}

	private void OnTransactionTypeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating && m_Transaction.TransactionType != cTransaction.TransactionTypeFromString(TransactionTypeCombo.Text))
		{
			m_Transaction.TransactionType = cTransaction.TransactionTypeFromString(TransactionTypeCombo.Text);
			if (m_Transaction.TransactionType == cTransaction.eTransactionType.SetStockLevel)
			{
				m_Transaction.Date = new DateTime(2010, 1, 1, 0, 0, 0);
			}
			else
			{
				m_Transaction.Date = DateTime.Now;
			}
			SetTransactionTypeControls();
			m_Transaction.Source = "";
			PopulateSourceCombo();
			m_fChanged = true;
			PopulateTransactionData();
			SetMinMax();
		}
	}

	private void PopulateSourceCombo()
	{
		m_fPopulating = true;
		SourceCombo.Items.Clear();
		List<string> transactionSourceList = m_DataFiles.GetTransactionSourceList(m_Transaction.TransactionType);
		string lastTransactionSource = m_DataFiles.GetLastTransactionSource(m_Transaction.TransactionType);
		int num = -1;
		foreach (string item in transactionSourceList)
		{
			int num2 = SourceCombo.Items.Add(item);
			if (m_Transaction.Source == lastTransactionSource)
			{
				num = num2;
			}
		}
		if (string.IsNullOrEmpty(m_Transaction.Source))
		{
			SourceCombo.Text = "";
		}
		else
		{
			if (num == -1 && SourceCombo.FindString(m_Transaction.Source) == -1)
			{
				num = SourceCombo.Items.Add(m_Transaction.Source);
			}
			if (num >= 0)
			{
				SourceCombo.SelectedIndex = num;
			}
		}
		m_fPopulating = false;
	}

	private void PopulateTransactionData()
	{
		ComponentLabel.Text = $"{m_Transaction.Supply.ToString()} {cSupply.SupplyTypeString(m_Transaction.Supply)}";
		if (TransactionTypeCombo.FindString(cTransaction.TransactionTypeString(m_Transaction.TransactionType)) != -1)
		{
			TransactionTypeCombo.SelectedItem = cTransaction.TransactionTypeString(m_Transaction.TransactionType);
		}
		if (TransactionTypeCombo.SelectedIndex == -1 && TransactionTypeCombo.Items.Count > 0)
		{
			TransactionTypeCombo.SelectedIndex = 0;
		}
		SourceCombo.Text = m_Transaction.Source;
		DatePicker.Value = m_Transaction.Date;
		QuantityTextBox.Value = m_Transaction.Quantity;
		CostTextBox.Value = m_Transaction.Cost;
		TaxTextBox.Value = m_Transaction.Tax;
		ShippingTextBox.Value = m_Transaction.Shipping;
		TotalTextBox.Value = m_Transaction.Cost + m_Transaction.Tax + m_Transaction.Shipping;
		SetAvgCost();
	}

	private void PopulateTransactionTypeCombo()
	{
		m_fPopulating = true;
		TransactionTypeCombo.Items.Clear();
		if (!m_fAdd)
		{
			TransactionTypeCombo.Items.Add(cTransaction.TransactionTypeString(m_Transaction.TransactionType));
			if (TransactionTypeCombo.Items.Count > 0)
			{
				TransactionTypeCombo.SelectedIndex = 0;
			}
		}
		else
		{
			if (!m_fReload)
			{
				TransactionTypeCombo.Items.Add(cTransaction.TransactionTypeString(cTransaction.eTransactionType.Purchase));
			}
			bool flag = !m_fReload;
			if (flag)
			{
				foreach (cTransaction transaction in m_Transaction.Supply.TransactionList)
				{
					if (transaction.TransactionType == cTransaction.eTransactionType.SetStockLevel)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				TransactionTypeCombo.Items.Add(cTransaction.TransactionTypeString(cTransaction.eTransactionType.SetStockLevel));
			}
			if (!m_fReload && m_Transaction.Supply.TransactionList.Count > 0)
			{
				TransactionTypeCombo.Items.Add(cTransaction.TransactionTypeString(cTransaction.eTransactionType.AddStock));
			}
			if (m_Transaction.Supply != null && m_Transaction.Supply.QuantityOnHand > 0.0)
			{
				TransactionTypeCombo.Items.Add(cTransaction.TransactionTypeString(cTransaction.eTransactionType.ReduceStock));
			}
			if (m_Transaction.Supply.SupplyType == cSupply.eSupplyTypes.Ammo && m_Transaction.Supply.QuantityOnHand > 0.0)
			{
				TransactionTypeCombo.Items.Add(cTransaction.TransactionTypeString(cTransaction.eTransactionType.Fired));
			}
			TransactionTypeCombo.SelectedItem = cTransaction.TransactionTypeString(m_Transaction.TransactionType);
			if (TransactionTypeCombo.SelectedIndex < 0 && TransactionTypeCombo.Items.Count > 0)
			{
				TransactionTypeCombo.SelectedIndex = 0;
				m_Transaction.TransactionType = cTransaction.TransactionTypeFromString(TransactionTypeCombo.Text);
			}
		}
		m_fPopulating = false;
	}

	private void SetAvgCost()
	{
		double num = m_Transaction.Cost;
		double quantity = m_Transaction.Quantity;
		if (m_DataFiles.Preferences.IncludeTaxShipping)
		{
			num += m_Transaction.Tax + m_Transaction.Shipping;
		}
		double num2 = 0.0;
		if (num != 0.0 && quantity != 0.0)
		{
			num2 = num / quantity;
		}
		AvgCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{num2:F2}";
	}

	private void SetInputParameters()
	{
		if (m_Transaction.Supply.SupplyType != cSupply.eSupplyTypes.Powder)
		{
			PowderWeightLabel.Visible = false;
		}
		else
		{
			PowderWeightLabel.Visible = true;
			PowderWeightLabel.Text = cDataFiles.MetricString(cDataFiles.eDataType.CanWeight);
		}
		CostsGroup.Text = $"Costs ({m_DataFiles.Preferences.Currency})";
		cDataFiles.SetInputParameters(QuantityTextBox, cDataFiles.eDataType.Quantity, m_Transaction.Supply.SupplyType == cSupply.eSupplyTypes.Powder);
		cDataFiles.SetInputParameters(CostTextBox, cDataFiles.eDataType.Cost);
		cDataFiles.SetInputParameters(TaxTextBox, cDataFiles.eDataType.Cost);
		cDataFiles.SetInputParameters(ShippingTextBox, cDataFiles.eDataType.Cost);
		cDataFiles.SetInputParameters(TotalTextBox, cDataFiles.eDataType.Cost);
	}

	private void SetMinMax()
	{
		if (m_fViewOnly)
		{
			UpdateButtons();
			return;
		}
		QuantityTextBox.ReadOnly = false;
		QuantityTextBox.MinValue = 1.0;
		QuantityTextBox.MaxValue = 0.0;
		double num = m_Transaction.Supply.QuantityOnHand + m_dRefQuantity;
		if (m_Transaction.Supply.SupplyType == cSupply.eSupplyTypes.Powder)
		{
			num = cDataFiles.StandardToMetric(num / 7000.0, cDataFiles.eDataType.CanWeight);
		}
		QuantityTextBox.MinValue = ((m_Transaction.Supply.SupplyType == cSupply.eSupplyTypes.Powder) ? 0.01 : 1.0);
		switch (m_Transaction.TransactionType)
		{
		case cTransaction.eTransactionType.AddStock:
			QuantityTextBox.MaxValue = 0.0;
			break;
		case cTransaction.eTransactionType.ReduceStock:
		case cTransaction.eTransactionType.Fired:
			QuantityTextBox.MaxValue = num;
			break;
		case cTransaction.eTransactionType.Purchase:
			QuantityTextBox.MaxValue = 0.0;
			break;
		case cTransaction.eTransactionType.SetStockLevel:
			QuantityTextBox.MaxValue = 0.0;
			break;
		}
		UpdateButtons();
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_DateToolTip.ShowAlways = true;
			m_DateToolTip.RemoveAll();
			m_DateToolTip.SetToolTip(DatePicker, "Date of activity.");
			m_TypeToolTip.ShowAlways = true;
			m_TypeToolTip.RemoveAll();
			m_TypeToolTip.SetToolTip(TransactionTypeCombo, "Type of activity.");
			m_SourceToolTip.ShowAlways = true;
			m_SourceToolTip.RemoveAll();
			switch (m_Transaction.TransactionType)
			{
			case cTransaction.eTransactionType.Purchase:
				m_SourceToolTip.SetToolTip(SourceCombo, "The store (or gun show, etc.) where you purchased the component.");
				break;
			case cTransaction.eTransactionType.AddStock:
			case cTransaction.eTransactionType.ReduceStock:
				m_SourceToolTip.SetToolTip(SourceCombo, "The reason for the adjustment.");
				break;
			case cTransaction.eTransactionType.SetStockLevel:
				m_SourceToolTip.SetToolTip(SourceCombo, "The source of this activity.");
				break;
			}
			QuantityTextBox.ToolTip = "Quantity (or weight, for powders), being purchased or adjusted.";
			CostTextBox.ToolTip = "Cost of the quantity (or weight, for powders) of the component being purchased or adjusted.";
			TaxTextBox.ToolTip = "Taxes paid for this purchase or stock.";
			ShippingTextBox.ToolTip = "Shipping paid for this purchase or stock.";
		}
	}

	private void SetTransactionTypeControls()
	{
		TransactionTypeCombo.Enabled = true;
		CostTextBox.ReadOnly = ((m_Transaction.TransactionType == cTransaction.eTransactionType.ReduceStock || m_Transaction.TransactionType == cTransaction.eTransactionType.Fired) ? true : false);
		switch (m_Transaction.TransactionType)
		{
		case cTransaction.eTransactionType.Purchase:
			SourceLabel.Text = "Location:";
			SourceLabel.Visible = true;
			SourceCombo.Visible = true;
			SourceCombo.Enabled = true;
			DateLabel.Visible = true;
			DatePicker.Visible = true;
			StartDateLabel.Visible = true;
			CostLabel.Text = "Cost:";
			TaxLabel.Text = "Tax:";
			TaxLabel.Visible = true;
			TaxTextBox.Visible = true;
			ShippingLabel.Text = "Shipping:";
			ShippingLabel.Visible = true;
			ShippingTextBox.Visible = true;
			ShippingTextBox.ReadOnly = false;
			AvgCostEachLabel.Visible = true;
			AvgCostLabel.Visible = true;
			break;
		case cTransaction.eTransactionType.SetStockLevel:
			SourceLabel.Visible = false;
			SourceCombo.Visible = false;
			SourceCombo.Enabled = false;
			DateLabel.Visible = false;
			DatePicker.Visible = false;
			StartDateLabel.Visible = false;
			CostLabel.Text = "Est. Cost:";
			TaxLabel.Text = "Est. Tax:";
			TaxLabel.Visible = true;
			TaxTextBox.Visible = true;
			ShippingLabel.Text = "Est. Shipping:";
			ShippingLabel.Visible = true;
			ShippingTextBox.Visible = true;
			ShippingTextBox.ReadOnly = false;
			AvgCostEachLabel.Visible = true;
			AvgCostLabel.Visible = true;
			break;
		case cTransaction.eTransactionType.AddStock:
		case cTransaction.eTransactionType.ReduceStock:
		case cTransaction.eTransactionType.Fired:
			SourceLabel.Text = ((m_Transaction.TransactionType == cTransaction.eTransactionType.Fired) ? "Location:" : "Reason:");
			SourceLabel.Visible = true;
			SourceCombo.Visible = true;
			SourceCombo.Enabled = true;
			DateLabel.Visible = true;
			DatePicker.Visible = true;
			StartDateLabel.Visible = true;
			CostLabel.Text = ((m_Transaction.TransactionType == cTransaction.eTransactionType.AddStock) ? "Est. Cost:" : "Cost:");
			TaxLabel.Visible = false;
			TaxTextBox.Visible = false;
			m_Transaction.Tax = 0.0;
			ShippingLabel.Visible = false;
			ShippingTextBox.Visible = false;
			m_Transaction.Shipping = 0.0;
			AvgCostEachLabel.Visible = false;
			AvgCostLabel.Visible = false;
			break;
		}
		UpdateButtons();
	}

	private void UpdateButtons()
	{
		if (m_fViewOnly)
		{
			return;
		}
		bool enabled = m_fChanged;
		string text = "The source of this activity.";
		switch (m_Transaction.TransactionType)
		{
		case cTransaction.eTransactionType.Purchase:
			text = "The store (or gun show, etc.) where you purchased the component.";
			break;
		case cTransaction.eTransactionType.SetStockLevel:
			text = "The source of this activity.";
			break;
		}
		SourceCombo.BackColor = SystemColors.Window;
		if (string.IsNullOrEmpty(m_Transaction.Source))
		{
			if (m_Transaction.Supply != null && m_Transaction.TransactionType == cTransaction.eTransactionType.Purchase)
			{
				text += string.Format("\n\nYou must enter a seller (store name, gun show, etc) where you purchased th{0} {1}.", (m_Transaction.Supply.SupplyType == cSupply.eSupplyTypes.Powder) ? "is" : "ese", cSupply.SupplyTypeString(m_Transaction.Supply));
				enabled = false;
				SourceCombo.BackColor = Color.LightPink;
			}
			else if (m_Transaction.TransactionType == cTransaction.eTransactionType.AddStock || m_Transaction.TransactionType == cTransaction.eTransactionType.ReduceStock)
			{
				text += "\n\nYou must enter a reason for the adjustment activity.";
				enabled = false;
				SourceCombo.BackColor = Color.LightPink;
			}
			else if (m_Transaction.TransactionType == cTransaction.eTransactionType.Fired)
			{
				text += "\n\nYou must enter a location where you fired this ammo.";
				enabled = false;
				SourceCombo.BackColor = Color.LightPink;
			}
			else
			{
				SourceCombo.BackColor = SystemColors.Window;
			}
		}
		else
		{
			SourceCombo.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_SourceToolTip.SetToolTip(SourceCombo, text);
		}
		if (!QuantityTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!CostTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!TaxTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!ShippingTextBox.ValueOK)
		{
			enabled = false;
		}
		TotalTextBox.Text = $"{CostTextBox.Value + TaxTextBox.Value + ShippingTextBox.Value:F2}";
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
		this.TransactionGroupBox = new System.Windows.Forms.GroupBox();
		this.StartDateLabel = new System.Windows.Forms.Label();
		this.SourceCombo = new System.Windows.Forms.ComboBox();
		this.SourceLabel = new System.Windows.Forms.Label();
		this.TransactionTypeCombo = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.DatePicker = new System.Windows.Forms.DateTimePicker();
		this.DateLabel = new System.Windows.Forms.Label();
		this.CostsGroup = new System.Windows.Forms.GroupBox();
		this.QuantityTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.PowderWeightLabel = new System.Windows.Forms.Label();
		this.ShippingTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.ShippingLabel = new System.Windows.Forms.Label();
		this.TotalTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.TaxTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.CostTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.AvgCostLabel = new System.Windows.Forms.Label();
		this.AvgCostEachLabel = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.TaxLabel = new System.Windows.Forms.Label();
		this.CostLabel = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.ComponentLabel = new System.Windows.Forms.Label();
		this.OKButton = new CommonLib.Controls.cOKButton();
		this.FormCancelButton = new CommonLib.Controls.cCancelButton();
		this.TransactionGroupBox.SuspendLayout();
		this.CostsGroup.SuspendLayout();
		base.SuspendLayout();
		this.TransactionGroupBox.Controls.Add(this.StartDateLabel);
		this.TransactionGroupBox.Controls.Add(this.SourceCombo);
		this.TransactionGroupBox.Controls.Add(this.SourceLabel);
		this.TransactionGroupBox.Controls.Add(this.TransactionTypeCombo);
		this.TransactionGroupBox.Controls.Add(this.label2);
		this.TransactionGroupBox.Controls.Add(this.DatePicker);
		this.TransactionGroupBox.Controls.Add(this.DateLabel);
		this.TransactionGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TransactionGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.TransactionGroupBox.Location = new System.Drawing.Point(12, 52);
		this.TransactionGroupBox.Name = "TransactionGroupBox";
		this.TransactionGroupBox.Size = new System.Drawing.Size(511, 115);
		this.TransactionGroupBox.TabIndex = 1;
		this.TransactionGroupBox.TabStop = false;
		this.TransactionGroupBox.Text = "Activity Details";
		this.StartDateLabel.AutoSize = true;
		this.StartDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StartDateLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StartDateLabel.Location = new System.Drawing.Point(201, 84);
		this.StartDateLabel.Name = "StartDateLabel";
		this.StartDateLabel.Size = new System.Drawing.Size(69, 13);
		this.StartDateLabel.TabIndex = 5;
		this.StartDateLabel.Text = "Starting Date";
		this.StartDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.SourceCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.SourceCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.SourceCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SourceCombo.FormattingEnabled = true;
		this.SourceCombo.Location = new System.Drawing.Point(103, 54);
		this.SourceCombo.MaxDropDownItems = 15;
		this.SourceCombo.Name = "SourceCombo";
		this.SourceCombo.Size = new System.Drawing.Size(252, 21);
		this.SourceCombo.TabIndex = 1;
		this.SourceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SourceLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SourceLabel.Location = new System.Drawing.Point(11, 57);
		this.SourceLabel.Name = "SourceLabel";
		this.SourceLabel.Size = new System.Drawing.Size(87, 13);
		this.SourceLabel.TabIndex = 4;
		this.SourceLabel.Text = "Purchased From:";
		this.SourceLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.TransactionTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.TransactionTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TransactionTypeCombo.FormattingEnabled = true;
		this.TransactionTypeCombo.Items.AddRange(new object[6] { "Purchase", "Adjustment", "Batch", "Damage", "Set Stock Level", "Spillage" });
		this.TransactionTypeCombo.Location = new System.Drawing.Point(104, 27);
		this.TransactionTypeCombo.Name = "TransactionTypeCombo";
		this.TransactionTypeCombo.Size = new System.Drawing.Size(169, 21);
		this.TransactionTypeCombo.TabIndex = 0;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(27, 30);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(71, 13);
		this.label2.TabIndex = 2;
		this.label2.Text = "Activity Type:";
		this.DatePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.DatePicker.Location = new System.Drawing.Point(103, 81);
		this.DatePicker.Name = "DatePicker";
		this.DatePicker.Size = new System.Drawing.Size(92, 20);
		this.DatePicker.TabIndex = 2;
		this.DateLabel.AutoSize = true;
		this.DateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DateLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DateLabel.Location = new System.Drawing.Point(65, 84);
		this.DateLabel.Name = "DateLabel";
		this.DateLabel.Size = new System.Drawing.Size(33, 13);
		this.DateLabel.TabIndex = 0;
		this.DateLabel.Text = "Date:";
		this.CostsGroup.Controls.Add(this.QuantityTextBox);
		this.CostsGroup.Controls.Add(this.PowderWeightLabel);
		this.CostsGroup.Controls.Add(this.ShippingTextBox);
		this.CostsGroup.Controls.Add(this.ShippingLabel);
		this.CostsGroup.Controls.Add(this.TotalTextBox);
		this.CostsGroup.Controls.Add(this.TaxTextBox);
		this.CostsGroup.Controls.Add(this.CostTextBox);
		this.CostsGroup.Controls.Add(this.AvgCostLabel);
		this.CostsGroup.Controls.Add(this.AvgCostEachLabel);
		this.CostsGroup.Controls.Add(this.label10);
		this.CostsGroup.Controls.Add(this.TaxLabel);
		this.CostsGroup.Controls.Add(this.CostLabel);
		this.CostsGroup.Controls.Add(this.label7);
		this.CostsGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CostsGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.CostsGroup.Location = new System.Drawing.Point(12, 173);
		this.CostsGroup.Name = "CostsGroup";
		this.CostsGroup.Size = new System.Drawing.Size(511, 140);
		this.CostsGroup.TabIndex = 2;
		this.CostsGroup.TabStop = false;
		this.CostsGroup.Text = "Costs";
		this.QuantityTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.QuantityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.QuantityTextBox.Location = new System.Drawing.Point(69, 27);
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
		this.QuantityTextBox.ZeroAllowed = false;
		this.PowderWeightLabel.AutoSize = true;
		this.PowderWeightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderWeightLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderWeightLabel.Location = new System.Drawing.Point(133, 30);
		this.PowderWeightLabel.Name = "PowderWeightLabel";
		this.PowderWeightLabel.Size = new System.Drawing.Size(41, 13);
		this.PowderWeightLabel.TabIndex = 15;
		this.PowderWeightLabel.Text = "Weight";
		this.ShippingTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ShippingTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShippingTextBox.Location = new System.Drawing.Point(271, 77);
		this.ShippingTextBox.MaxLength = 7;
		this.ShippingTextBox.MaxValue = 0.0;
		this.ShippingTextBox.MinValue = 0.0;
		this.ShippingTextBox.Name = "ShippingTextBox";
		this.ShippingTextBox.NumDecimals = 2;
		this.ShippingTextBox.Size = new System.Drawing.Size(56, 20);
		this.ShippingTextBox.TabIndex = 3;
		this.ShippingTextBox.Text = "0.00";
		this.ShippingTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.ShippingTextBox.ToolTip = "";
		this.ShippingTextBox.Value = 0.0;
		this.ShippingTextBox.ZeroAllowed = true;
		this.ShippingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShippingLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShippingLabel.Location = new System.Drawing.Point(180, 80);
		this.ShippingLabel.Name = "ShippingLabel";
		this.ShippingLabel.Size = new System.Drawing.Size(87, 13);
		this.ShippingLabel.TabIndex = 14;
		this.ShippingLabel.Text = "Est. Shipping:";
		this.ShippingLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.TotalTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TotalTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TotalTextBox.Location = new System.Drawing.Point(271, 102);
		this.TotalTextBox.MaxLength = 7;
		this.TotalTextBox.MaxValue = 0.0;
		this.TotalTextBox.MinValue = 0.0;
		this.TotalTextBox.Name = "TotalTextBox";
		this.TotalTextBox.NumDecimals = 2;
		this.TotalTextBox.ReadOnly = true;
		this.TotalTextBox.Size = new System.Drawing.Size(56, 20);
		this.TotalTextBox.TabIndex = 4;
		this.TotalTextBox.TabStop = false;
		this.TotalTextBox.Text = "0.00";
		this.TotalTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TotalTextBox.ToolTip = "";
		this.TotalTextBox.Value = 0.0;
		this.TotalTextBox.ZeroAllowed = true;
		this.TaxTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TaxTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TaxTextBox.Location = new System.Drawing.Point(271, 52);
		this.TaxTextBox.MaxLength = 7;
		this.TaxTextBox.MaxValue = 0.0;
		this.TaxTextBox.MinValue = 0.0;
		this.TaxTextBox.Name = "TaxTextBox";
		this.TaxTextBox.NumDecimals = 2;
		this.TaxTextBox.Size = new System.Drawing.Size(56, 20);
		this.TaxTextBox.TabIndex = 2;
		this.TaxTextBox.Text = "0.00";
		this.TaxTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TaxTextBox.ToolTip = "";
		this.TaxTextBox.Value = 0.0;
		this.TaxTextBox.ZeroAllowed = true;
		this.CostTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CostTextBox.Location = new System.Drawing.Point(271, 27);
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
		this.AvgCostLabel.AutoSize = true;
		this.AvgCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AvgCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AvgCostLabel.Location = new System.Drawing.Point(442, 30);
		this.AvgCostLabel.Name = "AvgCostLabel";
		this.AvgCostLabel.Size = new System.Drawing.Size(32, 13);
		this.AvgCostLabel.TabIndex = 12;
		this.AvgCostLabel.Text = "0.00";
		this.AvgCostEachLabel.AutoSize = true;
		this.AvgCostEachLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AvgCostEachLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AvgCostEachLabel.Location = new System.Drawing.Point(352, 30);
		this.AvgCostEachLabel.Name = "AvgCostEachLabel";
		this.AvgCostEachLabel.Size = new System.Drawing.Size(84, 13);
		this.AvgCostEachLabel.TabIndex = 11;
		this.AvgCostEachLabel.Text = "Avg. Cost Each:";
		this.label10.AutoSize = true;
		this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label10.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label10.Location = new System.Drawing.Point(231, 105);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(34, 13);
		this.label10.TabIndex = 10;
		this.label10.Text = "Total:";
		this.TaxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TaxLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TaxLabel.Location = new System.Drawing.Point(213, 55);
		this.TaxLabel.Name = "TaxLabel";
		this.TaxLabel.Size = new System.Drawing.Size(52, 13);
		this.TaxLabel.TabIndex = 8;
		this.TaxLabel.Text = "Est. Tax:";
		this.TaxLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CostLabel.Location = new System.Drawing.Point(210, 30);
		this.CostLabel.Name = "CostLabel";
		this.CostLabel.Size = new System.Drawing.Size(55, 13);
		this.CostLabel.TabIndex = 6;
		this.CostLabel.Text = "Est. Cost:";
		this.CostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label7.Location = new System.Drawing.Point(16, 30);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(49, 13);
		this.label7.TabIndex = 4;
		this.label7.Text = "Quantity:";
		this.ComponentLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ComponentLabel.Location = new System.Drawing.Point(12, 26);
		this.ComponentLabel.Name = "ComponentLabel";
		this.ComponentLabel.Size = new System.Drawing.Size(511, 23);
		this.ComponentLabel.TabIndex = 5;
		this.ComponentLabel.Text = "Component Description";
		this.ComponentLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.OKButton.ButtonType = CommonLib.Controls.cOKButton.eButtonTypes.OK;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(177, 327);
		this.OKButton.Name = "OKButton";
		this.OKButton.ShowToolTips = true;
		this.OKButton.Size = new System.Drawing.Size(75, 23);
		this.OKButton.TabIndex = 6;
		this.OKButton.Text = "OK";
		this.OKButton.ToolTip = "Click to accept changes and exit.";
		this.OKButton.UseVisualStyleBackColor = true;
		this.FormCancelButton.ButtonType = CommonLib.Controls.cCancelButton.eButtonTypes.Cancel;
		this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FormCancelButton.Location = new System.Drawing.Point(281, 327);
		this.FormCancelButton.Name = "FormCancelButton";
		this.FormCancelButton.ShowToolTips = true;
		this.FormCancelButton.Size = new System.Drawing.Size(75, 23);
		this.FormCancelButton.TabIndex = 7;
		this.FormCancelButton.Text = "Cancel";
		this.FormCancelButton.ToolTip = "Click to cancel changes and exit.";
		this.FormCancelButton.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(533, 372);
		base.ControlBox = false;
		base.Controls.Add(this.FormCancelButton);
		base.Controls.Add(this.OKButton);
		base.Controls.Add(this.ComponentLabel);
		base.Controls.Add(this.CostsGroup);
		base.Controls.Add(this.TransactionGroupBox);
		this.DoubleBuffered = true;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cTransactionForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Activity";
		this.TransactionGroupBox.ResumeLayout(false);
		this.TransactionGroupBox.PerformLayout();
		this.CostsGroup.ResumeLayout(false);
		this.CostsGroup.PerformLayout();
		base.ResumeLayout(false);
	}
}
