using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cInventoryForm : Form
{
	private cSupply m_Supply;

	private cDataFiles m_DataFiles;

	private bool m_fInitialized;

	private bool m_fChanged;

	private bool m_fViewOnly;

	private bool m_fReload;

	private cTransactionListView m_TransactionListView;

	private IContainer components;

	private GroupBox TotalsGroupBox;

	private Label ComponentLabel;

	private Label CostEachLabel;

	private Label ValueFieldLabel;

	private Label QuantityfieldLabel;

	private Label LastPurchaseCostLabel;

	private Label LastPurchaseQtyLabel;

	private Label TotalUsedLabel;

	private Label TotalAdjustLabel;

	private Label TotalCostLabel;

	private Label TotalPurchasedLabel;

	private GroupBox ActivityGroupBox;

	private Button CloseButton;

	private Button RemoveActivityButton;

	private Button EditActivityButton;

	private Button AddActivityButton;

	private Label ValueLabel;

	private Label QuantityLabel;

	private Label LastPurchaseDateLabel;

	private CheckBox ShowBatchCheckBox;

	private Label MethodLabel;

	private cDoubleValueTextBox MinimumStockLevelTextBox;

	private Label MinimumStockLevelMeasurementLabel;

	public bool Changed => m_fChanged;

	public cSupply Supply => m_Supply;

	public cInventoryForm(cSupply Supply, cDataFiles Datafiles, bool fViewOnly = false, bool fReload = false)
	{
		InitializeComponent();
		m_Supply = Supply;
		m_DataFiles = Datafiles;
		m_fViewOnly = fViewOnly;
		m_fReload = fReload;
		m_TransactionListView = new cTransactionListView(m_Supply.TransactionList, m_DataFiles, m_Supply);
		m_TransactionListView.Location = new Point(6, 20);
		m_TransactionListView.Size = new Size(TotalsGroupBox.Width - 12, AddActivityButton.Location.Y - 26);
		m_TransactionListView.TabIndex = 0;
		ActivityGroupBox.Controls.Add(m_TransactionListView);
		SetClientSizeCore(TotalsGroupBox.Location.X + TotalsGroupBox.Width + 10, CloseButton.Location.Y + CloseButton.Height + 20);
		if (!m_fViewOnly)
		{
			m_TransactionListView.SelectedIndexChanged += OnActivitySelected;
			MinimumStockLevelTextBox.TextChanged += OnMinimumStockLevelChanged;
			AddActivityButton.Click += OnAddActivityClicked;
			EditActivityButton.Click += OnEditActivityClicked;
			RemoveActivityButton.Click += OnRemoveActivityClicked;
		}
		else
		{
			AddActivityButton.Visible = false;
			EditActivityButton.Visible = false;
			RemoveActivityButton.Visible = false;
		}
		ShowBatchCheckBox.Click += OnShowBatchClicked;
		if (m_fViewOnly)
		{
			Text = "View " + Text;
		}
		else
		{
			Text = "Edit " + Text;
		}
		ShowBatchCheckBox.Checked = m_DataFiles.Preferences.ShowBatchTransactions;
		SetStaticToolTips();
		PopulateInventoryData();
		m_TransactionListView.Populate();
		m_fInitialized = true;
		UpdateButtons();
	}

	private void OnActivitySelected(object sender, EventArgs e)
	{
		UpdateButtons();
	}

	private void OnAddActivityClicked(object sender, EventArgs e)
	{
		cTransactionForm cTransactionForm2 = new cTransactionForm(m_Supply, m_DataFiles);
		if (cTransactionForm2.ShowDialog() == DialogResult.OK)
		{
			m_fChanged = true;
			m_Supply.TransactionList.Add(cTransactionForm2.Transaction);
			m_Supply.TransactionList.Sort();
			m_TransactionListView.AddTransaction(cTransactionForm2.Transaction, fSelect: true);
			m_Supply.RecalculateInventory(m_DataFiles);
			m_DataFiles.Preferences.LastTransaction = cTransactionForm2.Transaction;
			m_DataFiles.Preferences.LastTransactionSelected = cTransactionForm2.Transaction;
			PopulateInventoryData();
			UpdateButtons();
		}
	}

	private void OnEditActivityClicked(object sender, EventArgs e)
	{
		cTransaction cTransaction2 = m_TransactionListView.SelectedItems[0].Tag as cTransaction;
		cTransactionForm cTransactionForm2 = new cTransactionForm(cTransaction2, m_DataFiles);
		if (cTransactionForm2.ShowDialog() == DialogResult.OK)
		{
			m_fChanged = true;
			m_Supply.TransactionList.Remove(cTransaction2);
			m_Supply.TransactionList.Add(cTransactionForm2.Transaction);
			m_Supply.TransactionList.Sort();
			m_TransactionListView.Populate();
			m_Supply.RecalculateInventory(m_DataFiles);
			m_DataFiles.Preferences.LastTransaction = cTransactionForm2.Transaction;
			m_DataFiles.Preferences.LastTransactionSelected = cTransactionForm2.Transaction;
			PopulateInventoryData();
			UpdateButtons();
		}
	}

	private void OnMinimumStockLevelChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			if (m_Supply.SupplyType == cSupply.eSupplyTypes.Powder)
			{
				m_Supply.MinimumStockLevel = cDataFiles.MetricToStandard(MinimumStockLevelTextBox.Value, cDataFiles.eDataType.CanWeight) * 7000.0;
			}
			else
			{
				m_Supply.MinimumStockLevel = MinimumStockLevelTextBox.Value;
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnRemoveActivityClicked(object sender, EventArgs e)
	{
		cTransaction item = m_TransactionListView.SelectedItems[0].Tag as cTransaction;
		if (MessageBox.Show("Are you sure you wish to remove this activity from the list?", "Data Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			m_fChanged = true;
			m_Supply.TransactionList.Remove(item);
			m_Supply.TransactionList.Sort();
			m_DataFiles.Preferences.LastTransactionSelected = null;
			m_TransactionListView.Populate();
			m_Supply.RecalculateInventory(m_DataFiles);
			PopulateInventoryData();
			UpdateButtons();
		}
	}

	private void OnShowBatchClicked(object sender, EventArgs e)
	{
		ShowBatchCheckBox.Checked = !ShowBatchCheckBox.Checked;
		m_DataFiles.Preferences.ShowBatchTransactions = ShowBatchCheckBox.Checked;
		m_TransactionListView.Populate();
		UpdateButtons();
	}

	private void PopulateInventoryData()
	{
		ComponentLabel.Text = $"{m_Supply.ToString()} {cSupply.SupplyTypeString(m_Supply)}";
		double quantityOnHand = m_Supply.QuantityOnHand;
		double num = m_DataFiles.SupplyCost(m_Supply);
		double num2 = m_DataFiles.SupplyCostEach(m_Supply);
		double lastPurchaseQty = m_Supply.LastPurchaseQty;
		double totalPurchaseQty = m_Supply.TotalPurchaseQty;
		double totalAdjustQty = m_Supply.TotalAdjustQty;
		double totalUsedQty = m_Supply.TotalUsedQty;
		if (m_Supply.SupplyType == cSupply.eSupplyTypes.Powder)
		{
			quantityOnHand = cDataFiles.StandardToMetric(m_Supply.QuantityOnHand / 7000.0, cDataFiles.eDataType.CanWeight);
			num2 = cDataFiles.StandardToMetric(m_DataFiles.SupplyCostEach(m_Supply) * 7000.0, cDataFiles.eDataType.CanWeight);
			lastPurchaseQty = cDataFiles.StandardToMetric(m_Supply.LastPurchaseQty / 7000.0, cDataFiles.eDataType.CanWeight);
			totalPurchaseQty = cDataFiles.StandardToMetric(m_Supply.TotalPurchaseQty / 7000.0, cDataFiles.eDataType.CanWeight);
			totalAdjustQty = cDataFiles.StandardToMetric(m_Supply.TotalAdjustQty / 7000.0, cDataFiles.eDataType.CanWeight);
			totalUsedQty = cDataFiles.StandardToMetric(m_Supply.TotalUsedQty / 7000.0, cDataFiles.eDataType.CanWeight);
			string format = "{0:F3} {1}{2}";
			QuantityLabel.Text = string.Format(format, quantityOnHand, m_DataFiles.Preferences.MetricCanWeights ? "kilo" : "lb", (quantityOnHand != 1.0) ? "s" : "");
			LastPurchaseQtyLabel.Text = string.Format(format, lastPurchaseQty, m_DataFiles.Preferences.MetricCanWeights ? "kilo" : "lb", (lastPurchaseQty != 1.0) ? "s" : "");
			TotalPurchasedLabel.Text = string.Format(format, totalPurchaseQty, m_DataFiles.Preferences.MetricCanWeights ? "kilo" : "lb", (totalPurchaseQty != 1.0) ? "s" : "");
			TotalAdjustLabel.Text = string.Format(format, totalAdjustQty, m_DataFiles.Preferences.MetricCanWeights ? "kilo" : "lb", (totalAdjustQty != 1.0) ? "s" : "");
			TotalUsedLabel.Text = string.Format(format, totalUsedQty, m_DataFiles.Preferences.MetricCanWeights ? "kilo" : "lb", (totalUsedQty != 1.0) ? "s" : "");
		}
		else
		{
			string format2 = "{0:G0}";
			QuantityLabel.Text = string.Format(format2, quantityOnHand);
			LastPurchaseQtyLabel.Text = string.Format(format2, lastPurchaseQty);
			TotalPurchasedLabel.Text = string.Format(format2, totalPurchaseQty);
			TotalAdjustLabel.Text = string.Format(format2, totalAdjustQty);
			TotalUsedLabel.Text = string.Format(format2, totalUsedQty);
		}
		ValueLabel.Text = $"{m_DataFiles.Preferences.Currency}{num:F2} *";
		CostEachLabel.Text = $"{m_DataFiles.Preferences.Currency}{num2:F2} *";
		LastPurchaseDateLabel.Text = ((m_Supply.LastPurchaseDate.Year > 2009) ? m_Supply.LastPurchaseDate.ToShortDateString() : "N/A");
		LastPurchaseCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_Supply.LastPurchaseCost:F2}";
		TotalCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_Supply.TotalPurchaseCost:F2}";
		if (m_Supply.SupplyType == cSupply.eSupplyTypes.Powder)
		{
			MinimumStockLevelTextBox.Value = cDataFiles.StandardToMetric(m_Supply.MinimumStockLevel, cDataFiles.eDataType.CanWeight) / (m_DataFiles.Preferences.MetricCanWeights ? 1000.0 : 7000.0);
			MinimumStockLevelMeasurementLabel.Visible = true;
			cDataFiles.SetMetricLabel(MinimumStockLevelMeasurementLabel, cDataFiles.eDataType.CanWeight);
		}
		else
		{
			MinimumStockLevelTextBox.Value = m_Supply.MinimumStockLevel;
			MinimumStockLevelMeasurementLabel.Visible = false;
		}
		MinimumStockLevelTextBox.NumDecimals = ((m_Supply.SupplyType == cSupply.eSupplyTypes.Powder) ? 3 : 0);
		if (m_DataFiles.Preferences.AverageCosts)
		{
			MethodLabel.Text = "* - Values based on avg of all purchases";
		}
		else
		{
			MethodLabel.Text = "* - Values based on last purchase only";
		}
		if (m_DataFiles.Preferences.IncludeTaxShipping)
		{
			MethodLabel.Text += " including tax && shipping";
		}
	}

	private void SetCosts()
	{
		CostEachLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(m_Supply):F2}";
	}

	private void SetPurchaseHistory()
	{
		string format = ((m_Supply.SupplyType == cSupply.eSupplyTypes.Powder) ? "{0:F3)" : "{0:G0}");
		double num = m_Supply.TotalPurchaseQty;
		double num2 = m_Supply.TotalAdjustQty;
		double num3 = m_Supply.TotalUsedQty;
		double num4 = m_Supply.LastPurchaseQty;
		if (m_Supply.SupplyType == cSupply.eSupplyTypes.Powder)
		{
			num4 = cDataFiles.StandardToMetric(num4 / 7000.0, cDataFiles.eDataType.CanWeight);
			num = cDataFiles.StandardToMetric(num / 7000.0, cDataFiles.eDataType.CanWeight);
			num2 = cDataFiles.StandardToMetric(num2 / 7000.0, cDataFiles.eDataType.CanWeight);
			num3 = cDataFiles.StandardToMetric(num3 / 7000.0, cDataFiles.eDataType.CanWeight);
		}
		TotalPurchasedLabel.Text = string.Format(format, num);
		TotalCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_Supply.TotalPurchaseCost:F2}";
		TotalAdjustLabel.Text = string.Format(format, num2);
		TotalUsedLabel.Text = string.Format(format, num3);
		LastPurchaseQtyLabel.Text = $"{num4:F0}";
		LastPurchaseCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_Supply.LastPurchaseCost:F2}";
	}

	private void SetStaticToolTips()
	{
	}

	private void UpdateButtons()
	{
		if (!m_fViewOnly)
		{
			cTransaction cTransaction2 = null;
			if (m_TransactionListView.SelectedItems.Count > 0)
			{
				cTransaction2 = (cTransaction)m_TransactionListView.SelectedItems[0].Tag;
			}
			if (cTransaction2 == null)
			{
				EditActivityButton.Enabled = false;
				RemoveActivityButton.Enabled = false;
			}
			else
			{
				EditActivityButton.Enabled = m_TransactionListView.SelectedItems.Count > 0 && cTransaction2.BatchID == 0;
				RemoveActivityButton.Enabled = m_TransactionListView.SelectedItems.Count > 0 && cTransaction2.BatchID == 0;
			}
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
		this.TotalsGroupBox = new System.Windows.Forms.GroupBox();
		this.MinimumStockLevelMeasurementLabel = new System.Windows.Forms.Label();
		this.MinimumStockLevelTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.MethodLabel = new System.Windows.Forms.Label();
		this.LastPurchaseDateLabel = new System.Windows.Forms.Label();
		this.ValueLabel = new System.Windows.Forms.Label();
		this.QuantityLabel = new System.Windows.Forms.Label();
		this.LastPurchaseCostLabel = new System.Windows.Forms.Label();
		this.LastPurchaseQtyLabel = new System.Windows.Forms.Label();
		this.TotalUsedLabel = new System.Windows.Forms.Label();
		this.TotalAdjustLabel = new System.Windows.Forms.Label();
		this.TotalCostLabel = new System.Windows.Forms.Label();
		this.TotalPurchasedLabel = new System.Windows.Forms.Label();
		this.CostEachLabel = new System.Windows.Forms.Label();
		this.ValueFieldLabel = new System.Windows.Forms.Label();
		this.QuantityfieldLabel = new System.Windows.Forms.Label();
		this.ComponentLabel = new System.Windows.Forms.Label();
		this.ActivityGroupBox = new System.Windows.Forms.GroupBox();
		this.ShowBatchCheckBox = new System.Windows.Forms.CheckBox();
		this.RemoveActivityButton = new System.Windows.Forms.Button();
		this.EditActivityButton = new System.Windows.Forms.Button();
		this.AddActivityButton = new System.Windows.Forms.Button();
		this.CloseButton = new System.Windows.Forms.Button();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label7 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label8 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label9 = new System.Windows.Forms.Label();
		this.TotalsGroupBox.SuspendLayout();
		this.ActivityGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(49, 75);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label16";
		label.Size = new System.Drawing.Size(60, 13);
		label.TabIndex = 18;
		label.Text = "Cost Each:";
		label.TextAlign = System.Drawing.ContentAlignment.TopRight;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(194, 50);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label15";
		label2.Size = new System.Drawing.Size(102, 13);
		label2.TabIndex = 35;
		label2.Text = "Last Purchase Cost:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(196, 25);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label6";
		label3.Size = new System.Drawing.Size(100, 13);
		label3.TabIndex = 33;
		label3.Text = "Last  Purchase Qty:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(618, 50);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label17";
		label4.Size = new System.Drawing.Size(62, 13);
		label4.TabIndex = 30;
		label4.Text = "Total Used:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(586, 25);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label18";
		label5.Size = new System.Drawing.Size(94, 13);
		label5.TabIndex = 29;
		label5.Text = "Total Adjustments:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(429, 50);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label5";
		label6.Size = new System.Drawing.Size(58, 13);
		label6.TabIndex = 26;
		label6.Text = "Total Cost:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(380, 25);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label3";
		label7.Size = new System.Drawing.Size(107, 13);
		label7.TabIndex = 25;
		label7.Text = "Total Qty Purchased:";
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.ForeColor = System.Drawing.SystemColors.ControlText;
		label8.Location = new System.Drawing.Point(192, 75);
		label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Name = "label2";
		label8.Size = new System.Drawing.Size(104, 13);
		label8.TabIndex = 39;
		label8.Text = "Last Purchase Date:";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.ForeColor = System.Drawing.SystemColors.ControlText;
		label9.Location = new System.Drawing.Point(429, 99);
		label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label9.Name = "label1";
		label9.Size = new System.Drawing.Size(111, 13);
		label9.TabIndex = 42;
		label9.Text = "Minimum Stock Level:";
		this.TotalsGroupBox.Controls.Add(this.MinimumStockLevelMeasurementLabel);
		this.TotalsGroupBox.Controls.Add(this.MinimumStockLevelTextBox);
		this.TotalsGroupBox.Controls.Add(label9);
		this.TotalsGroupBox.Controls.Add(this.MethodLabel);
		this.TotalsGroupBox.Controls.Add(this.LastPurchaseDateLabel);
		this.TotalsGroupBox.Controls.Add(label8);
		this.TotalsGroupBox.Controls.Add(this.ValueLabel);
		this.TotalsGroupBox.Controls.Add(this.QuantityLabel);
		this.TotalsGroupBox.Controls.Add(this.LastPurchaseCostLabel);
		this.TotalsGroupBox.Controls.Add(label2);
		this.TotalsGroupBox.Controls.Add(this.LastPurchaseQtyLabel);
		this.TotalsGroupBox.Controls.Add(label3);
		this.TotalsGroupBox.Controls.Add(this.TotalUsedLabel);
		this.TotalsGroupBox.Controls.Add(this.TotalAdjustLabel);
		this.TotalsGroupBox.Controls.Add(label4);
		this.TotalsGroupBox.Controls.Add(label5);
		this.TotalsGroupBox.Controls.Add(this.TotalCostLabel);
		this.TotalsGroupBox.Controls.Add(this.TotalPurchasedLabel);
		this.TotalsGroupBox.Controls.Add(label6);
		this.TotalsGroupBox.Controls.Add(label7);
		this.TotalsGroupBox.Controls.Add(this.CostEachLabel);
		this.TotalsGroupBox.Controls.Add(label);
		this.TotalsGroupBox.Controls.Add(this.ValueFieldLabel);
		this.TotalsGroupBox.Controls.Add(this.QuantityfieldLabel);
		this.TotalsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TotalsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.TotalsGroupBox.Location = new System.Drawing.Point(12, 66);
		this.TotalsGroupBox.Name = "TotalsGroupBox";
		this.TotalsGroupBox.Size = new System.Drawing.Size(828, 123);
		this.TotalsGroupBox.TabIndex = 0;
		this.TotalsGroupBox.TabStop = false;
		this.TotalsGroupBox.Text = "Totals";
		this.MinimumStockLevelMeasurementLabel.AutoSize = true;
		this.MinimumStockLevelMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinimumStockLevelMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MinimumStockLevelMeasurementLabel.Location = new System.Drawing.Point(607, 99);
		this.MinimumStockLevelMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MinimumStockLevelMeasurementLabel.Name = "MinimumStockLevelMeasurementLabel";
		this.MinimumStockLevelMeasurementLabel.Size = new System.Drawing.Size(20, 13);
		this.MinimumStockLevelMeasurementLabel.TabIndex = 44;
		this.MinimumStockLevelMeasurementLabel.Text = "lbs";
		this.MinimumStockLevelTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.MinimumStockLevelTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinimumStockLevelTextBox.Location = new System.Drawing.Point(545, 96);
		this.MinimumStockLevelTextBox.MaxValue = 0.0;
		this.MinimumStockLevelTextBox.MinValue = 0.0;
		this.MinimumStockLevelTextBox.Name = "MinimumStockLevelTextBox";
		this.MinimumStockLevelTextBox.NumDecimals = 0;
		this.MinimumStockLevelTextBox.Size = new System.Drawing.Size(57, 20);
		this.MinimumStockLevelTextBox.TabIndex = 43;
		this.MinimumStockLevelTextBox.Text = "0";
		this.MinimumStockLevelTextBox.ToolTip = "";
		this.MinimumStockLevelTextBox.Value = 0.0;
		this.MinimumStockLevelTextBox.ZeroAllowed = true;
		this.MethodLabel.AutoSize = true;
		this.MethodLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MethodLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MethodLabel.Location = new System.Drawing.Point(5, 99);
		this.MethodLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MethodLabel.Name = "MethodLabel";
		this.MethodLabel.Size = new System.Drawing.Size(98, 13);
		this.MethodLabel.TabIndex = 41;
		this.MethodLabel.Text = "Calculation Method";
		this.MethodLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.LastPurchaseDateLabel.AutoSize = true;
		this.LastPurchaseDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LastPurchaseDateLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LastPurchaseDateLabel.Location = new System.Drawing.Point(300, 75);
		this.LastPurchaseDateLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LastPurchaseDateLabel.Name = "LastPurchaseDateLabel";
		this.LastPurchaseDateLabel.Size = new System.Drawing.Size(61, 13);
		this.LastPurchaseDateLabel.TabIndex = 40;
		this.LastPurchaseDateLabel.Text = "1/1/1900";
		this.ValueLabel.AutoSize = true;
		this.ValueLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ValueLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ValueLabel.Location = new System.Drawing.Point(113, 50);
		this.ValueLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ValueLabel.Name = "ValueLabel";
		this.ValueLabel.Size = new System.Drawing.Size(32, 13);
		this.ValueLabel.TabIndex = 38;
		this.ValueLabel.Text = "0.00";
		this.QuantityLabel.AutoSize = true;
		this.QuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.QuantityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.QuantityLabel.Location = new System.Drawing.Point(113, 25);
		this.QuantityLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.QuantityLabel.Name = "QuantityLabel";
		this.QuantityLabel.Size = new System.Drawing.Size(14, 13);
		this.QuantityLabel.TabIndex = 37;
		this.QuantityLabel.Text = "0";
		this.LastPurchaseCostLabel.AutoSize = true;
		this.LastPurchaseCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LastPurchaseCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LastPurchaseCostLabel.Location = new System.Drawing.Point(300, 50);
		this.LastPurchaseCostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LastPurchaseCostLabel.Name = "LastPurchaseCostLabel";
		this.LastPurchaseCostLabel.Size = new System.Drawing.Size(32, 13);
		this.LastPurchaseCostLabel.TabIndex = 36;
		this.LastPurchaseCostLabel.Text = "0.00";
		this.LastPurchaseQtyLabel.AutoSize = true;
		this.LastPurchaseQtyLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LastPurchaseQtyLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LastPurchaseQtyLabel.Location = new System.Drawing.Point(300, 25);
		this.LastPurchaseQtyLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LastPurchaseQtyLabel.Name = "LastPurchaseQtyLabel";
		this.LastPurchaseQtyLabel.Size = new System.Drawing.Size(14, 13);
		this.LastPurchaseQtyLabel.TabIndex = 34;
		this.LastPurchaseQtyLabel.Text = "0";
		this.TotalUsedLabel.AutoSize = true;
		this.TotalUsedLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TotalUsedLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TotalUsedLabel.Location = new System.Drawing.Point(684, 50);
		this.TotalUsedLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TotalUsedLabel.Name = "TotalUsedLabel";
		this.TotalUsedLabel.Size = new System.Drawing.Size(14, 13);
		this.TotalUsedLabel.TabIndex = 32;
		this.TotalUsedLabel.Text = "0";
		this.TotalAdjustLabel.AutoSize = true;
		this.TotalAdjustLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TotalAdjustLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TotalAdjustLabel.Location = new System.Drawing.Point(684, 25);
		this.TotalAdjustLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TotalAdjustLabel.Name = "TotalAdjustLabel";
		this.TotalAdjustLabel.Size = new System.Drawing.Size(14, 13);
		this.TotalAdjustLabel.TabIndex = 31;
		this.TotalAdjustLabel.Text = "0";
		this.TotalCostLabel.AutoSize = true;
		this.TotalCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TotalCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TotalCostLabel.Location = new System.Drawing.Point(491, 50);
		this.TotalCostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TotalCostLabel.Name = "TotalCostLabel";
		this.TotalCostLabel.Size = new System.Drawing.Size(32, 13);
		this.TotalCostLabel.TabIndex = 28;
		this.TotalCostLabel.Text = "0.00";
		this.TotalPurchasedLabel.AutoSize = true;
		this.TotalPurchasedLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TotalPurchasedLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TotalPurchasedLabel.Location = new System.Drawing.Point(491, 25);
		this.TotalPurchasedLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TotalPurchasedLabel.Name = "TotalPurchasedLabel";
		this.TotalPurchasedLabel.Size = new System.Drawing.Size(14, 13);
		this.TotalPurchasedLabel.TabIndex = 27;
		this.TotalPurchasedLabel.Text = "0";
		this.CostEachLabel.AutoSize = true;
		this.CostEachLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CostEachLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.CostEachLabel.Location = new System.Drawing.Point(113, 75);
		this.CostEachLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CostEachLabel.Name = "CostEachLabel";
		this.CostEachLabel.Size = new System.Drawing.Size(39, 13);
		this.CostEachLabel.TabIndex = 15;
		this.CostEachLabel.Text = "$0.00";
		this.CostEachLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.ValueFieldLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ValueFieldLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ValueFieldLabel.Location = new System.Drawing.Point(19, 50);
		this.ValueFieldLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ValueFieldLabel.Name = "ValueFieldLabel";
		this.ValueFieldLabel.Size = new System.Drawing.Size(90, 13);
		this.ValueFieldLabel.TabIndex = 17;
		this.ValueFieldLabel.Text = "Current Value:";
		this.ValueFieldLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.QuantityfieldLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.QuantityfieldLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.QuantityfieldLabel.Location = new System.Drawing.Point(16, 25);
		this.QuantityfieldLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.QuantityfieldLabel.Name = "QuantityfieldLabel";
		this.QuantityfieldLabel.Size = new System.Drawing.Size(93, 13);
		this.QuantityfieldLabel.TabIndex = 16;
		this.QuantityfieldLabel.Text = "Quantity on Hand:";
		this.QuantityfieldLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.ComponentLabel.AutoEllipsis = true;
		this.ComponentLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ComponentLabel.Location = new System.Drawing.Point(12, 26);
		this.ComponentLabel.Name = "ComponentLabel";
		this.ComponentLabel.Size = new System.Drawing.Size(828, 23);
		this.ComponentLabel.TabIndex = 1;
		this.ComponentLabel.Text = "Component Description";
		this.ComponentLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ActivityGroupBox.Controls.Add(this.ShowBatchCheckBox);
		this.ActivityGroupBox.Controls.Add(this.RemoveActivityButton);
		this.ActivityGroupBox.Controls.Add(this.EditActivityButton);
		this.ActivityGroupBox.Controls.Add(this.AddActivityButton);
		this.ActivityGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ActivityGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.ActivityGroupBox.Location = new System.Drawing.Point(12, 195);
		this.ActivityGroupBox.Name = "ActivityGroupBox";
		this.ActivityGroupBox.Size = new System.Drawing.Size(828, 309);
		this.ActivityGroupBox.TabIndex = 1;
		this.ActivityGroupBox.TabStop = false;
		this.ActivityGroupBox.Text = "Activity";
		this.ShowBatchCheckBox.AutoCheck = false;
		this.ShowBatchCheckBox.AutoSize = true;
		this.ShowBatchCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShowBatchCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShowBatchCheckBox.Location = new System.Drawing.Point(47, 276);
		this.ShowBatchCheckBox.Name = "ShowBatchCheckBox";
		this.ShowBatchCheckBox.Size = new System.Drawing.Size(121, 17);
		this.ShowBatchCheckBox.TabIndex = 3;
		this.ShowBatchCheckBox.Text = "Show Batch Activity";
		this.ShowBatchCheckBox.UseVisualStyleBackColor = true;
		this.RemoveActivityButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RemoveActivityButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RemoveActivityButton.Location = new System.Drawing.Point(476, 274);
		this.RemoveActivityButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveActivityButton.Name = "RemoveActivityButton";
		this.RemoveActivityButton.Size = new System.Drawing.Size(56, 19);
		this.RemoveActivityButton.TabIndex = 2;
		this.RemoveActivityButton.Text = "Remove";
		this.RemoveActivityButton.UseVisualStyleBackColor = true;
		this.EditActivityButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditActivityButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditActivityButton.Location = new System.Drawing.Point(386, 274);
		this.EditActivityButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditActivityButton.Name = "EditActivityButton";
		this.EditActivityButton.Size = new System.Drawing.Size(56, 19);
		this.EditActivityButton.TabIndex = 1;
		this.EditActivityButton.Text = "Edit";
		this.EditActivityButton.UseVisualStyleBackColor = true;
		this.AddActivityButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AddActivityButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AddActivityButton.Location = new System.Drawing.Point(296, 274);
		this.AddActivityButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddActivityButton.Name = "AddActivityButton";
		this.AddActivityButton.Size = new System.Drawing.Size(56, 19);
		this.AddActivityButton.TabIndex = 0;
		this.AddActivityButton.Text = "Add";
		this.AddActivityButton.UseVisualStyleBackColor = true;
		this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.CloseButton.Location = new System.Drawing.Point(389, 524);
		this.CloseButton.Name = "CloseButton";
		this.CloseButton.Size = new System.Drawing.Size(75, 23);
		this.CloseButton.TabIndex = 3;
		this.CloseButton.Text = "OK";
		this.CloseButton.UseVisualStyleBackColor = true;
		base.AcceptButton = this.CloseButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(852, 558);
		base.ControlBox = false;
		base.Controls.Add(this.CloseButton);
		base.Controls.Add(this.ActivityGroupBox);
		base.Controls.Add(this.ComponentLabel);
		base.Controls.Add(this.TotalsGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Name = "cInventoryForm";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Inventory Activity";
		this.TotalsGroupBox.ResumeLayout(false);
		this.TotalsGroupBox.PerformLayout();
		this.ActivityGroupBox.ResumeLayout(false);
		this.ActivityGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
