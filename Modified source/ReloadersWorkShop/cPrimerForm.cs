using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Controls;

namespace ReloadersWorkShop;

public class cPrimerForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of Firearm for which this primer is designed.";

	private const string cm_strManufacturerToolTip = "Manufacturer of this primer.";

	private const string cm_strModelToolTip = "Manufacturer's model number or Type for this primer.";

	private const string cm_strPrimerSizeToolTip = "Size of this primer.";

	private const string cm_strStandardToolTip = "Indicates that this primer is designed for standard cartridges.";

	private const string cm_strMagnumToolTip = "Indicates that this primer is designed for magnum cartridges.";

	private const string cm_strMilitaryToolTip = "Indicates that this primer is designed for military cartridges.";

	private const string cm_strBenchRestToolTip = "Indicates that this primer is designed for Bench Rest cartridges.";

	private const string cm_strQuantityToolTip = "Quantity and price values used to calculate batch costs.";

	private const string cm_strPriceToolTip = "Quantity and price values used to calculate batch costs.";

	private const string cm_strPrimerOKButtonToolTip = "Click to add or update the primer with the above info.";

	private const string cm_strPrimerCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private cPrimer m_Primer;

	private cDataFiles m_DataFiles;

	private bool m_fChanged;

	private bool m_fViewOnly;

	private bool m_fInitialized;

	private bool m_fPopulating;

	private cManufacturer m_OriginalManufacturer;

	private string m_strOriginalModel = "";

	private ToolTip m_ManufacturerToolTip = new ToolTip();

	private ToolTip m_PrimerSizeToolTip = new ToolTip();

	private ToolTip m_StandardToolTip = new ToolTip();

	private ToolTip m_MagnumToolTip = new ToolTip();

	private ToolTip m_MilitaryToolTip = new ToolTip();

	private ToolTip m_BenchRestToolTip = new ToolTip();

	private ToolTip m_PrimerOKButtonToolTip = new ToolTip();

	private ToolTip m_PrimerCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private Button PrimerCancelButton;

	private Button PrimerOKButton;

	private ComboBox SizeCombo;

	private ComboBox ManufacturerCombo;

	private GroupBox GeneralGroupBox;

	private GroupBox groupBox2;

	private GroupBox InventoryGroupBox;

	private cFirearmTypeCombo FirearmTypeCombo;

	private CheckBox BenchRestCheckBox;

	private CheckBox MilitaryCheckBox;

	private CheckBox MagnumCheckBox;

	private CheckBox StandardCheckBox;

	private Button InventoryButton;

	private cDoubleValueTextBox CostTextBox;

	private cIntegerValueTextBox QuantityTextBox;

	private Label CostEachLabel;

	private Label CostLabel;

	private Label QuantityLabel;

	private cTextBox ModelTextBox;

	private CheckBox CrossUseCheckBox;

	public cPrimer Primer => m_Primer;

	public cPrimerForm(cPrimer Primer, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_fViewOnly = fViewOnly;
		m_DataFiles = DataFiles;
		if (Primer == null)
		{
			if (m_fViewOnly)
			{
				return;
			}
			if (m_DataFiles.Preferences.LastPrimer != null)
			{
				m_Primer = new cPrimer(m_DataFiles.Preferences.LastPrimer);
				m_Primer.Model = "";
				m_Primer.TransactionList.Clear();
				m_Primer.RecalculateInventory(m_DataFiles);
			}
			else
			{
				m_Primer = new cPrimer();
			}
			PrimerOKButton.Text = "Add";
		}
		else
		{
			m_Primer = new cPrimer(Primer);
			if (m_fViewOnly)
			{
				PrimerOKButton.Visible = false;
				int num = Size.Width / 2 - PrimerCancelButton.Width / 2;
				PrimerCancelButton.Location = new Point(num, PrimerCancelButton.Location.Y);
				PrimerCancelButton.Text = "Close";
			}
			else
			{
				PrimerOKButton.Text = "Update";
			}
		}
		m_OriginalManufacturer = m_Primer.Manufacturer;
		m_strOriginalModel = m_Primer.Model;
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, PrimerCancelButton.Location.Y + PrimerCancelButton.Height + 20);
		if (!m_fViewOnly)
		{
			FirearmTypeCombo.SelectedIndexChanged += OnFirearmTypeSelected;
			CrossUseCheckBox.Click += OnCrossUseClicked;
			ManufacturerCombo.SelectedIndexChanged += OnManufacturerChanged;
			SizeCombo.SelectedIndexChanged += OnSizeChanged;
			StandardCheckBox.Click += OnPrimerTypeClicked;
			MagnumCheckBox.Click += OnPrimerTypeClicked;
			BenchRestCheckBox.Click += OnPrimerTypeClicked;
			MilitaryCheckBox.Click += OnPrimerTypeClicked;
			ModelTextBox.TextChanged += OnModelChanged;
			QuantityTextBox.TextChanged += OnQuantityChanged;
			CostTextBox.TextChanged += OnPriceChanged;
			PrimerOKButton.Click += OnOKClicked;
		}
		else
		{
			ModelTextBox.ReadOnly = true;
			QuantityTextBox.ReadOnly = true;
			CostTextBox.ReadOnly = true;
		}
		InventoryButton.Click += OnInventoryClicked;
		FirearmTypeCombo.Value = m_Primer.FirearmType;
		CrossUseCheckBox.Checked = m_Primer.CrossUse;
		if (!m_fViewOnly)
		{
			SizeCombo.Items.Clear();
			SizeCombo.Items.Add("Small");
			SizeCombo.Items.Add("Large");
			SizeCombo.SelectedIndex = (int)m_Primer.Size;
		}
		else
		{
			SizeCombo.Items.Clear();
			SizeCombo.Items.Add(m_Primer.ShortSizeString);
			SizeCombo.SelectedIndex = 0;
		}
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
		ModelTextBox.Text = m_Primer.Model;
		StandardCheckBox.Checked = m_Primer.Standard;
		MagnumCheckBox.Checked = m_Primer.Magnum;
		MilitaryCheckBox.Checked = m_Primer.Military;
		BenchRestCheckBox.Checked = m_Primer.BenchRest;
		PopulateInventoryData();
		Text = ((Primer == null) ? "Add" : ((!m_fViewOnly) ? "Edit" : "View")) + " Primer";
		PopulateManufacturerCombo();
		UpdateButtons();
		m_fInitialized = true;
	}

	private void OnCrossUseClicked(object sender, EventArgs e)
	{
		m_Primer.CrossUse = CrossUseCheckBox.Checked;
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnFirearmTypeSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Primer.FirearmType = (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnInventoryClicked(object sender, EventArgs e)
	{
		cInventoryForm cInventoryForm2 = new cInventoryForm(m_Primer, m_DataFiles, m_fViewOnly);
		cInventoryForm2.ShowDialog();
		if (!m_fChanged)
		{
			m_fChanged = cInventoryForm2.Changed;
		}
		PopulateInventoryData();
		UpdateButtons();
	}

	private void OnManufacturerChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Primer.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
			UpdateButtons();
		}
	}

	private void OnModelChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Primer.Model = ModelTextBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
	}

	private void OnPriceChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Primer.Cost = CostTextBox.Value;
			SetCostEach();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnPrimerTypeClicked(object sender, EventArgs e)
	{
		(sender as CheckBox).Checked = !(sender as CheckBox).Checked;
		if ((sender as CheckBox).Equals(StandardCheckBox))
		{
			m_Primer.Standard = (sender as CheckBox).Checked;
		}
		if ((sender as CheckBox).Equals(MagnumCheckBox))
		{
			m_Primer.Magnum = (sender as CheckBox).Checked;
		}
		if ((sender as CheckBox).Equals(MilitaryCheckBox))
		{
			m_Primer.Military = (sender as CheckBox).Checked;
		}
		if ((sender as CheckBox).Equals(BenchRestCheckBox))
		{
			m_Primer.BenchRest = (sender as CheckBox).Checked;
		}
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnQuantityChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Primer.Quantity = QuantityTextBox.Value;
			SetCostEach();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnSizeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Primer.Size = (cPrimer.ePrimerSize)SizeCombo.SelectedIndex;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void PopulateInventoryData()
	{
		m_fPopulating = true;
		QuantityTextBox.Value = (int)m_DataFiles.SupplyQuantity(m_Primer);
		CostTextBox.Value = m_DataFiles.SupplyCost(m_Primer);
		if (m_DataFiles.Preferences.TrackInventory)
		{
			CostTextBox.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCost(m_Primer):F2}";
		}
		m_fPopulating = false;
		SetCostEach();
	}

	private void PopulateManufacturerCombo()
	{
		m_fPopulating = true;
		if (!m_fViewOnly)
		{
			cControls.PopulateManufacturerCombo(ManufacturerCombo, m_DataFiles, m_Primer.Manufacturer, cFirearm.eFireArmType.None, 3);
		}
		else
		{
			ManufacturerCombo.Items.Clear();
			ManufacturerCombo.Items.Add(m_Primer.Manufacturer);
			ManufacturerCombo.SelectedIndex = 0;
		}
		if (m_Primer.Manufacturer == null)
		{
			m_Primer.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
		}
		m_fPopulating = false;
	}

	private void SetCostEach()
	{
		CostEachLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(m_Primer):F2}";
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			FirearmTypeCombo.ToolTip = "Type of Firearm for which this primer is designed.";
			m_ManufacturerToolTip.ShowAlways = true;
			m_ManufacturerToolTip.RemoveAll();
			m_ManufacturerToolTip.SetToolTip(ManufacturerCombo, "Manufacturer of this primer.");
			ModelTextBox.ToolTip = "Manufacturer's model number or Type for this primer.";
			m_PrimerSizeToolTip.ShowAlways = true;
			m_PrimerSizeToolTip.RemoveAll();
			m_PrimerSizeToolTip.SetToolTip(SizeCombo, "Size of this primer.");
			m_PrimerSizeToolTip.SetToolTip(SizeCombo, "Size of this primer.");
			m_StandardToolTip.ShowAlways = true;
			m_StandardToolTip.RemoveAll();
			m_StandardToolTip.SetToolTip(StandardCheckBox, "Indicates that this primer is designed for standard cartridges.");
			m_MagnumToolTip.ShowAlways = true;
			m_MagnumToolTip.RemoveAll();
			m_MagnumToolTip.SetToolTip(MagnumCheckBox, "Indicates that this primer is designed for magnum cartridges.");
			m_MilitaryToolTip.ShowAlways = true;
			m_MilitaryToolTip.RemoveAll();
			m_MilitaryToolTip.SetToolTip(MilitaryCheckBox, "Indicates that this primer is designed for military cartridges.");
			m_BenchRestToolTip.ShowAlways = true;
			m_BenchRestToolTip.RemoveAll();
			m_BenchRestToolTip.SetToolTip(BenchRestCheckBox, "Indicates that this primer is designed for Bench Rest cartridges.");
			QuantityTextBox.ToolTip = "Quantity and price values used to calculate batch costs.";
			CostTextBox.ToolTip = "Quantity and price values used to calculate batch costs.";
			m_PrimerOKButtonToolTip.ShowAlways = true;
			m_PrimerOKButtonToolTip.RemoveAll();
			m_PrimerOKButtonToolTip.SetToolTip(PrimerOKButton, "Click to add or update the primer with the above info.");
			m_PrimerCancelButtonToolTip.ShowAlways = true;
			m_PrimerCancelButtonToolTip.RemoveAll();
			m_PrimerCancelButtonToolTip.SetToolTip(PrimerCancelButton, "Click to cancel changes and return to the main window.");
		}
	}

	private void UpdateButtons()
	{
		if (m_fViewOnly)
		{
			return;
		}
		bool enabled = m_fChanged;
		string text = "";
		if (!ModelTextBox.ValueOK)
		{
			enabled = false;
		}
		ModelTextBox.ToolTip = "Manufacturer's model number or Type for this primer.";
		bool flag = false;
		cManufacturer cManufacturer2 = (cManufacturer)ManufacturerCombo.SelectedItem;
		if (cManufacturer2 != null && m_OriginalManufacturer != null && m_strOriginalModel != null && (cManufacturer2.CompareTo(m_OriginalManufacturer) != 0 || ModelTextBox.Text.ToUpper() != m_strOriginalModel.ToUpper()))
		{
			foreach (cPrimer primer in m_DataFiles.PrimerList)
			{
				if (cManufacturer2.CompareTo(primer.Manufacturer) == 0 && ModelTextBox.Text.ToUpper() == primer.Model.ToUpper())
				{
					flag = true;
					enabled = false;
					ModelTextBox.BackColor = Color.LightPink;
					text += $"\n\nThis primer, \"{(ManufacturerCombo.SelectedItem as cManufacturer).Name} {ModelTextBox.Text}\", already exists.  Duplicate primers are not allowed.";
					break;
				}
			}
			if (!flag)
			{
				ModelTextBox.BackColor = SystemColors.Window;
			}
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			ModelTextBox.ToolTip += text;
		}
		text = "";
		if (!StandardCheckBox.Checked && !MagnumCheckBox.Checked)
		{
			enabled = false;
			StandardCheckBox.BackColor = Color.LightPink;
			MagnumCheckBox.BackColor = Color.LightPink;
			text += "\n\nYou must select either Standard, Magnum, or both.";
		}
		else
		{
			StandardCheckBox.BackColor = SystemColors.Control;
			MagnumCheckBox.BackColor = SystemColors.Control;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_StandardToolTip.SetToolTip(StandardCheckBox, "Indicates that this primer is designed for standard cartridges." + text);
			m_MagnumToolTip.SetToolTip(MagnumCheckBox, "Indicates that this primer is designed for magnum cartridges." + text);
		}
		if (!QuantityTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!CostTextBox.ValueOK)
		{
			enabled = false;
		}
		PrimerOKButton.Enabled = enabled;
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
		this.PrimerCancelButton = new System.Windows.Forms.Button();
		this.PrimerOKButton = new System.Windows.Forms.Button();
		this.SizeCombo = new System.Windows.Forms.ComboBox();
		this.ManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.ModelTextBox = new CommonLib.Controls.cTextBox();
		this.FirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.BenchRestCheckBox = new System.Windows.Forms.CheckBox();
		this.MilitaryCheckBox = new System.Windows.Forms.CheckBox();
		this.MagnumCheckBox = new System.Windows.Forms.CheckBox();
		this.StandardCheckBox = new System.Windows.Forms.CheckBox();
		this.InventoryGroupBox = new System.Windows.Forms.GroupBox();
		this.InventoryButton = new System.Windows.Forms.Button();
		this.CostTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.QuantityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.CostEachLabel = new System.Windows.Forms.Label();
		this.CostLabel = new System.Windows.Forms.Label();
		this.QuantityLabel = new System.Windows.Forms.Label();
		this.CrossUseCheckBox = new System.Windows.Forms.CheckBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		this.GeneralGroupBox.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.InventoryGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(16, 24);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label8";
		label.Size = new System.Drawing.Size(71, 13);
		label.TabIndex = 36;
		label.Text = "Firearm Type:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(38, 24);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label3";
		label2.Size = new System.Drawing.Size(30, 13);
		label2.TabIndex = 35;
		label2.Text = "Size:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(14, 49);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label1";
		label3.Size = new System.Drawing.Size(73, 13);
		label3.TabIndex = 34;
		label3.Text = "Manufacturer:";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(19, 76);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(68, 13);
		label4.TabIndex = 42;
		label4.Text = "Type/Model:";
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(359, 32);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label16";
		label5.Size = new System.Drawing.Size(67, 13);
		label5.TabIndex = 19;
		label5.Text = "Cost Each:";
		label5.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.PrimerCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.PrimerCancelButton.Location = new System.Drawing.Point(281, 328);
		this.PrimerCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.PrimerCancelButton.Name = "PrimerCancelButton";
		this.PrimerCancelButton.Size = new System.Drawing.Size(56, 19);
		this.PrimerCancelButton.TabIndex = 4;
		this.PrimerCancelButton.Text = "Cancel";
		this.PrimerCancelButton.UseVisualStyleBackColor = true;
		this.PrimerOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.PrimerOKButton.Location = new System.Drawing.Point(208, 328);
		this.PrimerOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.PrimerOKButton.Name = "PrimerOKButton";
		this.PrimerOKButton.Size = new System.Drawing.Size(56, 19);
		this.PrimerOKButton.TabIndex = 3;
		this.PrimerOKButton.Text = "OK";
		this.PrimerOKButton.UseVisualStyleBackColor = true;
		this.SizeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.SizeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SizeCombo.FormattingEnabled = true;
		this.SizeCombo.Items.AddRange(new object[2] { "Small", "Large" });
		this.SizeCombo.Location = new System.Drawing.Point(72, 21);
		this.SizeCombo.Margin = new System.Windows.Forms.Padding(2);
		this.SizeCombo.Name = "SizeCombo";
		this.SizeCombo.Size = new System.Drawing.Size(80, 21);
		this.SizeCombo.TabIndex = 0;
		this.ManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerCombo.FormattingEnabled = true;
		this.ManufacturerCombo.Location = new System.Drawing.Point(91, 46);
		this.ManufacturerCombo.Margin = new System.Windows.Forms.Padding(2);
		this.ManufacturerCombo.Name = "ManufacturerCombo";
		this.ManufacturerCombo.Size = new System.Drawing.Size(150, 21);
		this.ManufacturerCombo.Sorted = true;
		this.ManufacturerCombo.TabIndex = 1;
		this.GeneralGroupBox.Controls.Add(this.CrossUseCheckBox);
		this.GeneralGroupBox.Controls.Add(this.ModelTextBox);
		this.GeneralGroupBox.Controls.Add(this.FirearmTypeCombo);
		this.GeneralGroupBox.Controls.Add(label4);
		this.GeneralGroupBox.Controls.Add(this.ManufacturerCombo);
		this.GeneralGroupBox.Controls.Add(label3);
		this.GeneralGroupBox.Controls.Add(label);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(11, 11);
		this.GeneralGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.GeneralGroupBox.Size = new System.Drawing.Size(515, 110);
		this.GeneralGroupBox.TabIndex = 0;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.ModelTextBox.BackColor = System.Drawing.Color.LightPink;
		this.ModelTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ModelTextBox.Location = new System.Drawing.Point(91, 73);
		this.ModelTextBox.MaxLength = 35;
		this.ModelTextBox.Name = "ModelTextBox";
		this.ModelTextBox.Required = true;
		this.ModelTextBox.Size = new System.Drawing.Size(187, 20);
		this.ModelTextBox.TabIndex = 2;
		this.ModelTextBox.ToolTip = "";
		this.ModelTextBox.Value = "";
		this.FirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmTypeCombo.DropDownWidth = 115;
		this.FirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeCombo.FormattingEnabled = true;
		this.FirearmTypeCombo.IncludeShotgun = false;
		this.FirearmTypeCombo.Items.AddRange(new object[24]
		{
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle"
		});
		this.FirearmTypeCombo.Location = new System.Drawing.Point(91, 22);
		this.FirearmTypeCombo.Name = "FirearmTypeCombo";
		this.FirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.FirearmTypeCombo.TabIndex = 0;
		this.FirearmTypeCombo.ToolTip = "";
		this.FirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.groupBox2.Controls.Add(this.BenchRestCheckBox);
		this.groupBox2.Controls.Add(this.MilitaryCheckBox);
		this.groupBox2.Controls.Add(this.MagnumCheckBox);
		this.groupBox2.Controls.Add(this.StandardCheckBox);
		this.groupBox2.Controls.Add(this.SizeCombo);
		this.groupBox2.Controls.Add(label2);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(11, 128);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox2.Size = new System.Drawing.Size(515, 78);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Type";
		this.BenchRestCheckBox.AutoCheck = false;
		this.BenchRestCheckBox.AutoSize = true;
		this.BenchRestCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BenchRestCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BenchRestCheckBox.Location = new System.Drawing.Point(284, 46);
		this.BenchRestCheckBox.Name = "BenchRestCheckBox";
		this.BenchRestCheckBox.Size = new System.Drawing.Size(82, 17);
		this.BenchRestCheckBox.TabIndex = 4;
		this.BenchRestCheckBox.Text = "Bench Rest";
		this.BenchRestCheckBox.UseVisualStyleBackColor = true;
		this.MilitaryCheckBox.AutoCheck = false;
		this.MilitaryCheckBox.AutoSize = true;
		this.MilitaryCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MilitaryCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MilitaryCheckBox.Location = new System.Drawing.Point(209, 46);
		this.MilitaryCheckBox.Name = "MilitaryCheckBox";
		this.MilitaryCheckBox.Size = new System.Drawing.Size(58, 17);
		this.MilitaryCheckBox.TabIndex = 3;
		this.MilitaryCheckBox.Text = "Military";
		this.MilitaryCheckBox.UseVisualStyleBackColor = true;
		this.MagnumCheckBox.AutoCheck = false;
		this.MagnumCheckBox.AutoSize = true;
		this.MagnumCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MagnumCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MagnumCheckBox.Location = new System.Drawing.Point(284, 23);
		this.MagnumCheckBox.Name = "MagnumCheckBox";
		this.MagnumCheckBox.Size = new System.Drawing.Size(67, 17);
		this.MagnumCheckBox.TabIndex = 2;
		this.MagnumCheckBox.Text = "Magnum";
		this.MagnumCheckBox.UseVisualStyleBackColor = true;
		this.StandardCheckBox.AutoCheck = false;
		this.StandardCheckBox.AutoSize = true;
		this.StandardCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.StandardCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StandardCheckBox.Location = new System.Drawing.Point(209, 23);
		this.StandardCheckBox.Name = "StandardCheckBox";
		this.StandardCheckBox.Size = new System.Drawing.Size(69, 17);
		this.StandardCheckBox.TabIndex = 1;
		this.StandardCheckBox.Text = "Standard";
		this.StandardCheckBox.UseVisualStyleBackColor = true;
		this.InventoryGroupBox.Controls.Add(this.InventoryButton);
		this.InventoryGroupBox.Controls.Add(this.CostTextBox);
		this.InventoryGroupBox.Controls.Add(this.QuantityTextBox);
		this.InventoryGroupBox.Controls.Add(this.CostEachLabel);
		this.InventoryGroupBox.Controls.Add(label5);
		this.InventoryGroupBox.Controls.Add(this.CostLabel);
		this.InventoryGroupBox.Controls.Add(this.QuantityLabel);
		this.InventoryGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.InventoryGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.InventoryGroupBox.Location = new System.Drawing.Point(11, 210);
		this.InventoryGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.InventoryGroupBox.Name = "InventoryGroupBox";
		this.InventoryGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.InventoryGroupBox.Size = new System.Drawing.Size(515, 99);
		this.InventoryGroupBox.TabIndex = 2;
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
		this.QuantityTextBox.Size = new System.Drawing.Size(45, 20);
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
		this.CrossUseCheckBox.AutoSize = true;
		this.CrossUseCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CrossUseCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CrossUseCheckBox.Location = new System.Drawing.Point(197, 24);
		this.CrossUseCheckBox.Name = "CrossUseCheckBox";
		this.CrossUseCheckBox.Size = new System.Drawing.Size(80, 17);
		this.CrossUseCheckBox.TabIndex = 43;
		this.CrossUseCheckBox.Text = "Cross Use?";
		this.CrossUseCheckBox.UseVisualStyleBackColor = true;
		base.AcceptButton = this.PrimerOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.PrimerCancelButton;
		base.ClientSize = new System.Drawing.Size(536, 361);
		base.ControlBox = false;
		base.Controls.Add(this.InventoryGroupBox);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.PrimerCancelButton);
		base.Controls.Add(this.PrimerOKButton);
		base.Controls.Add(this.GeneralGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cPrimerForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "cPrimerForm";
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.InventoryGroupBox.ResumeLayout(false);
		this.InventoryGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
