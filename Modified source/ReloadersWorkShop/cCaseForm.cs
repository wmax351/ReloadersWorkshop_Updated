using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Controls;

namespace ReloadersWorkShop;

public class cCaseForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of Firearm for which this case is used.";

	private const string cm_strManufacturerToolTip = "Manufacturer of this case.";

	private const string cm_strPartNumberToolTip = "Manufacturer's part number for this case.";

	private const string cm_strCaliberToolTip = "Caliber for which this case is used.";

	private const string cm_strQuantityToolTip = "Quantity that can be bought for the price specified.";

	private const string cm_strPriceToolTip = "Price for the specified quantity of this case.";

	private const string cm_strCaseOKButtonToolTip = "Click to add or update the case with the above data.";

	private const string cm_strCaseCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private bool m_fInitialized;

	private bool m_fAdd;

	private bool m_fChanged;

	private cCase m_Case;

	private cCase m_OriginalCase;

	private cDataFiles m_DataFiles;

	private Bitmap m_CaseBitmap;

	private bool m_fViewOnly;

	private ToolTip m_FirearmTypeToolTip = new ToolTip();

	private ToolTip m_ManufacturerToolTip = new ToolTip();

	private ToolTip m_PartNumberToolTip = new ToolTip();

	private ToolTip m_CaliberToolTip = new ToolTip();

	private ToolTip m_QuantityToolTip = new ToolTip();

	private ToolTip m_PriceToolTip = new ToolTip();

	private ToolTip m_CaseOKButtonToolTip = new ToolTip();

	private ToolTip m_CaseCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private ComboBox CaliberCombo;

	private ComboBox ManufacturerCombo;

	private Button CaseCancelButton;

	private Button CaseOKButton;

	private GroupBox GeneralGroupBox;

	private PictureBox CaseImage;

	private GroupBox InventoryGroupBox;

	private Label HeadStampLabel;

	private TextBox PartNumberTextBox;

	private cFirearmTypeCombo FirearmTypeCombo;

	private Label CaliberScopeLabel;

	private CheckBox MilitaryCheckBox;

	private CheckBox MatchCheckBox;

	private Button InventoryButton;

	private cDoubleValueTextBox CostTextBox;

	private cIntegerValueTextBox QuantityTextBox;

	private Label CostEachLabel;

	private Label CostLabel;

	private Label QuantityLabel;

	private RadioButton LargePrimerRadioButton;

	private RadioButton SmallPrimerRadioButton;

	private Label DuplicateCaseLabel;

	private CheckBox CrossUseCheckBox;

	public cCase Case => m_Case;

	public cCaseForm(cCase Case, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		if (Case == null)
		{
			if (m_fViewOnly)
			{
				return;
			}
			m_fAdd = true;
			if (m_DataFiles.Preferences.LastCase == null)
			{
				m_Case = new cCase();
			}
			else
			{
				m_Case = new cCase(m_DataFiles.Preferences.LastCase);
			}
			m_Case.Military = false;
			m_Case.PartNumber = "";
			m_Case.Quantity = 0.0;
			m_Case.QuantityOnHand = 0.0;
			m_Case.Cost = 0.0;
			m_Case.TotalAdjustQty = 0.0;
			m_Case.TotalPurchaseCost = 0.0;
			m_Case.TotalPurchaseQty = 0.0;
			m_Case.TotalUsedQty = 0.0;
			m_Case.TransactionList.Clear();
			m_Case.RecalculateInventory(m_DataFiles);
			CaseOKButton.Text = "Add";
		}
		else
		{
			m_Case = new cCase(Case);
			m_OriginalCase = new cCase(m_Case);
			if (m_fViewOnly)
			{
				CaseOKButton.Visible = false;
				int num = Size.Width / 2 - CaseCancelButton.Width / 2;
				CaseCancelButton.Location = new Point(num, CaseCancelButton.Location.Y);
				CaseCancelButton.Text = "Close";
			}
			else
			{
				CaseOKButton.Text = "Update";
			}
		}
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, CaseCancelButton.Location.Y + CaseCancelButton.Height + 20);
		if (!m_fViewOnly)
		{
			FirearmTypeCombo.SelectedIndexChanged += OnFirearmTypeSelectedChanged;
			CrossUseCheckBox.Click += OnCrossUseClicked;
			ManufacturerCombo.SelectedIndexChanged += OnManufacturerSelectedChanged;
			PartNumberTextBox.TextChanged += OnPartNumberChanged;
			CaliberCombo.SelectedIndexChanged += OnCaliberChanged;
			SmallPrimerRadioButton.Click += OnSmallPrimerClicked;
			LargePrimerRadioButton.Click += OnLargePrimerClicked;
			MatchCheckBox.Click += OnMatchClicked;
			MilitaryCheckBox.Click += OnMilitaryClicked;
			QuantityTextBox.TextChanged += OnQuantityChanged;
			CostTextBox.TextChanged += OnPriceChanged;
		}
		else
		{
			QuantityTextBox.ReadOnly = true;
			CostTextBox.ReadOnly = true;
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
		FirearmTypeCombo.Value = m_Case.FirearmType;
		CrossUseCheckBox.Checked = m_Case.CrossUse;
		PopulateCaliberCombo();
		if (!m_fViewOnly)
		{
			cControls.PopulateManufacturerCombo(ManufacturerCombo, m_DataFiles, m_Case.Manufacturer, cFirearm.eFireArmType.None, 1);
		}
		else
		{
			ManufacturerCombo.Items.Add(m_Case.Manufacturer);
			ManufacturerCombo.SelectedIndex = 0;
		}
		if (m_Case.Manufacturer == null)
		{
			m_Case.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
		}
		PartNumberTextBox.Text = m_Case.PartNumber;
		MatchCheckBox.Checked = m_Case.Match;
		MilitaryCheckBox.Checked = m_Case.Military;
		HeadStampLabel.Text = m_Case.HeadStamp;
		if (!m_Case.LargePrimer && !m_Case.SmallPrimer && m_Case.Caliber != null)
		{
			if (m_Case.Caliber.LargePrimer && m_Case.Caliber.SmallPrimer)
			{
				m_Case.LargePrimer = true;
			}
			else
			{
				m_Case.LargePrimer = m_Case.Caliber.LargePrimer;
				m_Case.SmallPrimer = m_Case.Caliber.SmallPrimer;
			}
		}
		SmallPrimerRadioButton.Checked = m_Case.SmallPrimer;
		LargePrimerRadioButton.Checked = m_Case.LargePrimer;
		SetCaseImage();
		PopulateInventoryData();
		Text = (m_fAdd ? "Add" : ((!m_fViewOnly) ? "Edit" : "View")) + " Case";
		SetStaticToolTips();
		UpdateButtons();
		if (!m_fViewOnly)
		{
			FirearmTypeCombo.Focus();
		}
		else
		{
			CaseCancelButton.Focus();
		}
		m_fInitialized = true;
	}

	private void OnCaliberChanged(object sender, EventArgs e)
	{
		if (!m_fInitialized)
		{
			return;
		}
		if (CaliberCombo.SelectedIndex >= 0)
		{
			cCaliber cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
			if (m_Case.Caliber == null || m_Case.Caliber.CompareTo(cCaliber2) != 0)
			{
				m_Case.Caliber = cCaliber2;
				if (m_Case.SmallPrimer && !m_Case.Caliber.SmallPrimer)
				{
					m_Case.SmallPrimer = false;
				}
				if (m_Case.LargePrimer && !m_Case.Caliber.LargePrimer)
				{
					m_Case.LargePrimer = false;
				}
				SmallPrimerRadioButton.Checked = m_Case.SmallPrimer;
				LargePrimerRadioButton.Checked = m_Case.LargePrimer;
				HeadStampLabel.Text = m_Case.HeadStamp;
				SetCaseImage();
				m_fChanged = true;
			}
		}
		UpdateButtons();
	}

	private void OnCrossUseClicked(object sender, EventArgs e)
	{
		m_Case.CrossUse = CrossUseCheckBox.Checked;
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnFirearmTypeSelectedChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			if (FirearmTypeCombo.Value != m_Case.FirearmType)
			{
				PopulateCaliberCombo();
				m_Case.FirearmType = FirearmTypeCombo.Value;
				m_Case.Caliber = (cCaliber)CaliberCombo.SelectedItem;
				m_fChanged = true;
				HeadStampLabel.Text = m_Case.HeadStamp;
			}
			UpdateButtons();
		}
	}

	private void OnInventoryClicked(object sender, EventArgs e)
	{
		cInventoryForm cInventoryForm2 = new cInventoryForm(m_Case, m_DataFiles, m_fViewOnly);
		cInventoryForm2.ShowDialog();
		if (!m_fChanged)
		{
			m_fChanged = cInventoryForm2.Changed;
		}
		PopulateInventoryData();
		UpdateButtons();
	}

	private void OnLargePrimerClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			LargePrimerRadioButton.Checked = !LargePrimerRadioButton.Checked;
			SmallPrimerRadioButton.Checked = !LargePrimerRadioButton.Checked;
			m_Case.LargePrimer = LargePrimerRadioButton.Checked;
			m_Case.SmallPrimer = SmallPrimerRadioButton.Checked;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnManufacturerSelectedChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			if (ManufacturerCombo.SelectedIndex >= 0)
			{
				m_Case.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
				m_fChanged = true;
				HeadStampLabel.Text = m_Case.HeadStamp;
			}
			UpdateButtons();
		}
	}

	private void OnMatchClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			MatchCheckBox.Checked = !MatchCheckBox.Checked;
			m_Case.Match = MatchCheckBox.Checked;
			m_fChanged = true;
			HeadStampLabel.Text = m_Case.HeadStamp;
			UpdateButtons();
		}
	}

	private void OnMilitaryClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			MilitaryCheckBox.Checked = !MilitaryCheckBox.Checked;
			m_Case.Military = MilitaryCheckBox.Checked;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		if (m_Case.Manufacturer == null)
		{
			m_Case.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
		}
		if (m_Case.Caliber == null)
		{
			m_Case.Caliber = (cCaliber)CaliberCombo.SelectedItem;
		}
	}

	private void OnPartNumberChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Case.PartNumber = PartNumberTextBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnPriceChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Case.Cost = CostTextBox.Value;
			SetCostEach();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnQuantityChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Case.Quantity = QuantityTextBox.Value;
			SetCostEach();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnSmallPrimerClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			SmallPrimerRadioButton.Checked = !SmallPrimerRadioButton.Checked;
			LargePrimerRadioButton.Checked = !SmallPrimerRadioButton.Checked;
			m_Case.LargePrimer = LargePrimerRadioButton.Checked;
			m_Case.SmallPrimer = SmallPrimerRadioButton.Checked;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void PopulateCaliberCombo()
	{
		if (!m_fViewOnly)
		{
			cControls.PopulateCaliberCombo(CaliberCombo, m_DataFiles, m_fAdd ? null : m_Case, FirearmTypeCombo.Value);
			if (m_DataFiles.Preferences.HideUncheckedCalibers)
			{
				CaliberScopeLabel.Text = "(Only selected calibers listed)";
			}
			else
			{
				CaliberScopeLabel.Text = "(All calibers listed)";
			}
		}
		else
		{
			CaliberCombo.Items.Clear();
			CaliberCombo.Items.Add(m_Case.Caliber);
			CaliberCombo.SelectedIndex = 0;
			CaliberScopeLabel.Text = "";
		}
		if (CaliberCombo.Items.Count > 0)
		{
			if (m_fAdd || m_Case.Caliber == null)
			{
				m_Case.Caliber = (cCaliber)CaliberCombo.SelectedItem;
			}
		}
		else
		{
			m_Case.Caliber = null;
		}
	}

	private void PopulateInventoryData()
	{
		QuantityTextBox.Value = (int)m_DataFiles.SupplyQuantity(m_Case);
		CostTextBox.Value = m_DataFiles.SupplyCost(m_Case);
		if (m_DataFiles.Preferences.TrackInventory)
		{
			CostTextBox.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCost(m_Case):F2}";
		}
		SetCostEach();
	}

	private void SetCaseImage()
	{
		if (CaliberCombo.Text.Length > 0)
		{
			try
			{
				string filename = $"Images\\{CaliberCombo.Text} Case.jpg";
				m_CaseBitmap = new Bitmap(filename);
				m_CaseBitmap.MakeTransparent(Color.White);
			}
			catch
			{
				m_CaseBitmap = null;
			}
		}
		else
		{
			m_CaseBitmap = null;
		}
		CaseImage.Image = m_CaseBitmap;
	}

	private void SetCostEach()
	{
		CostEachLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.SupplyCostEach(m_Case):F2}";
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_FirearmTypeToolTip.ShowAlways = true;
			m_FirearmTypeToolTip.RemoveAll();
			m_FirearmTypeToolTip.SetToolTip(FirearmTypeCombo, "Type of Firearm for which this case is used.");
			m_ManufacturerToolTip.ShowAlways = true;
			m_ManufacturerToolTip.RemoveAll();
			m_ManufacturerToolTip.SetToolTip(ManufacturerCombo, "Manufacturer of this case.");
			m_PartNumberToolTip.ShowAlways = true;
			m_PartNumberToolTip.RemoveAll();
			m_PartNumberToolTip.SetToolTip(PartNumberTextBox, "Manufacturer's part number for this case.");
			m_CaliberToolTip.ShowAlways = true;
			m_CaliberToolTip.RemoveAll();
			m_CaliberToolTip.SetToolTip(CaliberCombo, "Caliber for which this case is used.");
			m_QuantityToolTip.ShowAlways = true;
			m_QuantityToolTip.RemoveAll();
			m_QuantityToolTip.SetToolTip(QuantityTextBox, "Quantity that can be bought for the price specified.");
			m_PriceToolTip.ShowAlways = true;
			m_PriceToolTip.RemoveAll();
			m_PriceToolTip.SetToolTip(CostTextBox, "Price for the specified quantity of this case.");
			m_CaseOKButtonToolTip.ShowAlways = true;
			m_CaseOKButtonToolTip.RemoveAll();
			m_CaseOKButtonToolTip.SetToolTip(CaseOKButton, "Click to add or update the case with the above data.");
			m_CaseCancelButtonToolTip.ShowAlways = true;
			m_CaseCancelButtonToolTip.RemoveAll();
			m_CaseCancelButtonToolTip.SetToolTip(CaseCancelButton, "Click to cancel changes and return to the main window.");
		}
	}

	private void UpdateButtons()
	{
		bool enabled = m_fChanged;
		if (m_fViewOnly)
		{
			DuplicateCaseLabel.Visible = false;
			return;
		}
		bool flag = true;
		foreach (cCase @case in m_DataFiles.CaseList)
		{
			if ((m_OriginalCase == null || @case.CompareTo(m_OriginalCase) != 0) && @case.CompareTo(m_Case) == 0)
			{
				enabled = false;
				flag = false;
				break;
			}
		}
		DuplicateCaseLabel.Visible = !flag;
		if (CaliberCombo.SelectedIndex < 0)
		{
			enabled = false;
		}
		else if (Case.Caliber == null)
		{
			cCaliber cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
			if (cCaliber2 != null)
			{
				Case.Caliber = cCaliber2;
			}
		}
		if (Case.Caliber != null)
		{
			if (Case.Caliber.LargePrimer && Case.Caliber.SmallPrimer)
			{
				if (!Case.LargePrimer && !Case.SmallPrimer)
				{
					Case.LargePrimer = true;
				}
				LargePrimerRadioButton.Enabled = true;
				SmallPrimerRadioButton.Enabled = true;
			}
			else
			{
				Case.LargePrimer = Case.Caliber.LargePrimer;
				Case.SmallPrimer = Case.Caliber.SmallPrimer;
				LargePrimerRadioButton.Enabled = false;
				SmallPrimerRadioButton.Enabled = false;
			}
		}
		else
		{
			LargePrimerRadioButton.Enabled = true;
			SmallPrimerRadioButton.Enabled = true;
		}
		if (!LargePrimerRadioButton.Checked && !SmallPrimerRadioButton.Checked)
		{
			enabled = false;
			LargePrimerRadioButton.BackColor = Color.LightPink;
			SmallPrimerRadioButton.BackColor = Color.LightPink;
			LargePrimerRadioButton.Enabled = true;
			SmallPrimerRadioButton.Enabled = true;
		}
		else
		{
			LargePrimerRadioButton.BackColor = SystemColors.Control;
			SmallPrimerRadioButton.BackColor = SystemColors.Control;
		}
		int value = QuantityTextBox.Value;
		double value2 = CostTextBox.Value;
		string text = "Quantity that can be bought for the price specified.";
		if (value < 0)
		{
			enabled = false;
			text += "\n\nValue must be greater than or equal to zero (0).";
			QuantityTextBox.BackColor = Color.LightPink;
		}
		else if (value == 0 && value2 > 0.0)
		{
			enabled = false;
			text += "\n\nSince the price is not zero (0.00), quantity must be greater than zero (0).";
			QuantityTextBox.BackColor = Color.LightPink;
		}
		else
		{
			QuantityTextBox.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_QuantityToolTip.SetToolTip(QuantityTextBox, text);
		}
		text = "Price for the specified quantity of this case.";
		if (value2 < 0.0)
		{
			enabled = false;
			text += "\n\nValue must be greater than or equal to zero (0.00).";
			CostTextBox.BackColor = Color.LightPink;
		}
		else
		{
			CostTextBox.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_PriceToolTip.SetToolTip(CostTextBox, text);
		}
		CaseOKButton.Enabled = enabled;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
			m_CaseBitmap.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.CaliberCombo = new System.Windows.Forms.ComboBox();
		this.ManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.CaseCancelButton = new System.Windows.Forms.Button();
		this.CaseOKButton = new System.Windows.Forms.Button();
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.DuplicateCaseLabel = new System.Windows.Forms.Label();
		this.LargePrimerRadioButton = new System.Windows.Forms.RadioButton();
		this.SmallPrimerRadioButton = new System.Windows.Forms.RadioButton();
		this.MatchCheckBox = new System.Windows.Forms.CheckBox();
		this.CaliberScopeLabel = new System.Windows.Forms.Label();
		this.FirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.PartNumberTextBox = new System.Windows.Forms.TextBox();
		this.HeadStampLabel = new System.Windows.Forms.Label();
		this.CaseImage = new System.Windows.Forms.PictureBox();
		this.MilitaryCheckBox = new System.Windows.Forms.CheckBox();
		this.InventoryGroupBox = new System.Windows.Forms.GroupBox();
		this.CostTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.QuantityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.CostEachLabel = new System.Windows.Forms.Label();
		this.CostLabel = new System.Windows.Forms.Label();
		this.QuantityLabel = new System.Windows.Forms.Label();
		this.InventoryButton = new System.Windows.Forms.Button();
		this.CrossUseCheckBox = new System.Windows.Forms.CheckBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		this.GeneralGroupBox.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.CaseImage).BeginInit();
		this.InventoryGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(18, 86);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label8";
		label.Size = new System.Drawing.Size(71, 13);
		label.TabIndex = 22;
		label.Text = "Firearm Type:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(46, 114);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label3";
		label2.Size = new System.Drawing.Size(42, 13);
		label2.TabIndex = 21;
		label2.Text = "Caliber:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(16, 30);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label1";
		label3.Size = new System.Drawing.Size(73, 13);
		label3.TabIndex = 17;
		label3.Text = "Manufacturer:";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(19, 142);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(69, 13);
		label4.TabIndex = 24;
		label4.Text = "Head Stamp:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(20, 58);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label9";
		label5.Size = new System.Drawing.Size(69, 13);
		label5.TabIndex = 27;
		label5.Text = "Part Number:";
		label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(359, 32);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label16";
		label6.Size = new System.Drawing.Size(67, 13);
		label6.TabIndex = 35;
		label6.Text = "Cost Each:";
		label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberCombo.FormattingEnabled = true;
		this.CaliberCombo.Location = new System.Drawing.Point(92, 111);
		this.CaliberCombo.Margin = new System.Windows.Forms.Padding(2);
		this.CaliberCombo.Name = "CaliberCombo";
		this.CaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.CaliberCombo.Sorted = true;
		this.CaliberCombo.TabIndex = 3;
		this.ManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerCombo.FormattingEnabled = true;
		this.ManufacturerCombo.Location = new System.Drawing.Point(92, 27);
		this.ManufacturerCombo.Margin = new System.Windows.Forms.Padding(2);
		this.ManufacturerCombo.Name = "ManufacturerCombo";
		this.ManufacturerCombo.Size = new System.Drawing.Size(150, 21);
		this.ManufacturerCombo.Sorted = true;
		this.ManufacturerCombo.TabIndex = 0;
		this.CaseCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.CaseCancelButton.Location = new System.Drawing.Point(277, 355);
		this.CaseCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.CaseCancelButton.Name = "CaseCancelButton";
		this.CaseCancelButton.Size = new System.Drawing.Size(56, 19);
		this.CaseCancelButton.TabIndex = 3;
		this.CaseCancelButton.Text = "Cancel";
		this.CaseCancelButton.UseVisualStyleBackColor = true;
		this.CaseOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.CaseOKButton.Location = new System.Drawing.Point(204, 355);
		this.CaseOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.CaseOKButton.Name = "CaseOKButton";
		this.CaseOKButton.Size = new System.Drawing.Size(56, 19);
		this.CaseOKButton.TabIndex = 2;
		this.CaseOKButton.Text = "OK";
		this.CaseOKButton.UseVisualStyleBackColor = true;
		this.GeneralGroupBox.Controls.Add(this.CrossUseCheckBox);
		this.GeneralGroupBox.Controls.Add(this.DuplicateCaseLabel);
		this.GeneralGroupBox.Controls.Add(this.LargePrimerRadioButton);
		this.GeneralGroupBox.Controls.Add(this.SmallPrimerRadioButton);
		this.GeneralGroupBox.Controls.Add(this.MatchCheckBox);
		this.GeneralGroupBox.Controls.Add(this.CaliberScopeLabel);
		this.GeneralGroupBox.Controls.Add(this.FirearmTypeCombo);
		this.GeneralGroupBox.Controls.Add(this.PartNumberTextBox);
		this.GeneralGroupBox.Controls.Add(label5);
		this.GeneralGroupBox.Controls.Add(this.HeadStampLabel);
		this.GeneralGroupBox.Controls.Add(label4);
		this.GeneralGroupBox.Controls.Add(this.CaseImage);
		this.GeneralGroupBox.Controls.Add(this.ManufacturerCombo);
		this.GeneralGroupBox.Controls.Add(label3);
		this.GeneralGroupBox.Controls.Add(label2);
		this.GeneralGroupBox.Controls.Add(this.CaliberCombo);
		this.GeneralGroupBox.Controls.Add(label);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(10, 10);
		this.GeneralGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.GeneralGroupBox.Size = new System.Drawing.Size(515, 224);
		this.GeneralGroupBox.TabIndex = 0;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.DuplicateCaseLabel.AutoSize = true;
		this.DuplicateCaseLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DuplicateCaseLabel.ForeColor = System.Drawing.Color.Red;
		this.DuplicateCaseLabel.Location = new System.Drawing.Point(216, 200);
		this.DuplicateCaseLabel.Name = "DuplicateCaseLabel";
		this.DuplicateCaseLabel.Size = new System.Drawing.Size(82, 13);
		this.DuplicateCaseLabel.TabIndex = 29;
		this.DuplicateCaseLabel.Text = "Duplicate Case!";
		this.LargePrimerRadioButton.AutoCheck = false;
		this.LargePrimerRadioButton.AutoSize = true;
		this.LargePrimerRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LargePrimerRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LargePrimerRadioButton.Location = new System.Drawing.Point(160, 167);
		this.LargePrimerRadioButton.Name = "LargePrimerRadioButton";
		this.LargePrimerRadioButton.Size = new System.Drawing.Size(84, 17);
		this.LargePrimerRadioButton.TabIndex = 6;
		this.LargePrimerRadioButton.TabStop = true;
		this.LargePrimerRadioButton.Text = "Large Primer";
		this.LargePrimerRadioButton.UseVisualStyleBackColor = true;
		this.SmallPrimerRadioButton.AutoCheck = false;
		this.SmallPrimerRadioButton.AutoSize = true;
		this.SmallPrimerRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SmallPrimerRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SmallPrimerRadioButton.Location = new System.Drawing.Point(60, 167);
		this.SmallPrimerRadioButton.Name = "SmallPrimerRadioButton";
		this.SmallPrimerRadioButton.Size = new System.Drawing.Size(82, 17);
		this.SmallPrimerRadioButton.TabIndex = 5;
		this.SmallPrimerRadioButton.TabStop = true;
		this.SmallPrimerRadioButton.Text = "Small Primer";
		this.SmallPrimerRadioButton.UseVisualStyleBackColor = true;
		this.MatchCheckBox.AutoCheck = false;
		this.MatchCheckBox.AutoSize = true;
		this.MatchCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MatchCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MatchCheckBox.Location = new System.Drawing.Point(291, 168);
		this.MatchCheckBox.Name = "MatchCheckBox";
		this.MatchCheckBox.Size = new System.Drawing.Size(56, 17);
		this.MatchCheckBox.TabIndex = 7;
		this.MatchCheckBox.Text = "Match";
		this.MatchCheckBox.UseVisualStyleBackColor = true;
		this.CaliberScopeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberScopeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CaliberScopeLabel.Location = new System.Drawing.Point(297, 114);
		this.CaliberScopeLabel.Name = "CaliberScopeLabel";
		this.CaliberScopeLabel.Size = new System.Drawing.Size(158, 13);
		this.CaliberScopeLabel.TabIndex = 28;
		this.CaliberScopeLabel.Text = "label10";
		this.CaliberScopeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.FirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmTypeCombo.DropDownWidth = 115;
		this.FirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeCombo.FormattingEnabled = true;
		this.FirearmTypeCombo.IncludeShotgun = false;
		this.FirearmTypeCombo.Items.AddRange(new object[38]
		{
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle"
		});
		this.FirearmTypeCombo.Location = new System.Drawing.Point(92, 83);
		this.FirearmTypeCombo.Name = "FirearmTypeCombo";
		this.FirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.FirearmTypeCombo.TabIndex = 2;
		this.FirearmTypeCombo.ToolTip = "";
		this.FirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.PartNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PartNumberTextBox.Location = new System.Drawing.Point(92, 55);
		this.PartNumberTextBox.Margin = new System.Windows.Forms.Padding(2);
		this.PartNumberTextBox.MaxLength = 25;
		this.PartNumberTextBox.Name = "PartNumberTextBox";
		this.PartNumberTextBox.Size = new System.Drawing.Size(150, 19);
		this.PartNumberTextBox.TabIndex = 1;
		this.HeadStampLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.HeadStampLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.HeadStampLabel.Location = new System.Drawing.Point(89, 142);
		this.HeadStampLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.HeadStampLabel.Name = "HeadStampLabel";
		this.HeadStampLabel.Size = new System.Drawing.Size(316, 14);
		this.HeadStampLabel.TabIndex = 4;
		this.HeadStampLabel.UseMnemonic = false;
		this.CaseImage.BackColor = System.Drawing.SystemColors.Control;
		this.CaseImage.Location = new System.Drawing.Point(347, 18);
		this.CaseImage.Margin = new System.Windows.Forms.Padding(2);
		this.CaseImage.Name = "CaseImage";
		this.CaseImage.Size = new System.Drawing.Size(71, 86);
		this.CaseImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.CaseImage.TabIndex = 23;
		this.CaseImage.TabStop = false;
		this.MilitaryCheckBox.AutoCheck = false;
		this.MilitaryCheckBox.AutoSize = true;
		this.MilitaryCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MilitaryCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MilitaryCheckBox.Location = new System.Drawing.Point(372, 178);
		this.MilitaryCheckBox.Name = "MilitaryCheckBox";
		this.MilitaryCheckBox.Size = new System.Drawing.Size(87, 17);
		this.MilitaryCheckBox.TabIndex = 0;
		this.MilitaryCheckBox.Text = "Military Crimp";
		this.MilitaryCheckBox.UseVisualStyleBackColor = true;
		this.InventoryGroupBox.Controls.Add(this.CostTextBox);
		this.InventoryGroupBox.Controls.Add(this.QuantityTextBox);
		this.InventoryGroupBox.Controls.Add(this.CostEachLabel);
		this.InventoryGroupBox.Controls.Add(label6);
		this.InventoryGroupBox.Controls.Add(this.CostLabel);
		this.InventoryGroupBox.Controls.Add(this.QuantityLabel);
		this.InventoryGroupBox.Controls.Add(this.InventoryButton);
		this.InventoryGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.InventoryGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.InventoryGroupBox.Location = new System.Drawing.Point(10, 238);
		this.InventoryGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.InventoryGroupBox.Name = "InventoryGroupBox";
		this.InventoryGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.InventoryGroupBox.Size = new System.Drawing.Size(515, 99);
		this.InventoryGroupBox.TabIndex = 1;
		this.InventoryGroupBox.TabStop = false;
		this.InventoryGroupBox.Text = "Costs && Pricing";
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
		this.CostEachLabel.TabIndex = 32;
		this.CostEachLabel.Text = "$0.00";
		this.CostEachLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CostLabel.Location = new System.Drawing.Point(202, 32);
		this.CostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CostLabel.Name = "CostLabel";
		this.CostLabel.Size = new System.Drawing.Size(46, 13);
		this.CostLabel.TabIndex = 34;
		this.CostLabel.Text = "Cost:";
		this.CostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.QuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.QuantityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.QuantityLabel.Location = new System.Drawing.Point(28, 32);
		this.QuantityLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.QuantityLabel.Name = "QuantityLabel";
		this.QuantityLabel.Size = new System.Drawing.Size(97, 13);
		this.QuantityLabel.TabIndex = 33;
		this.QuantityLabel.Text = "Box of:";
		this.QuantityLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.InventoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.InventoryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.InventoryButton.Location = new System.Drawing.Point(168, 58);
		this.InventoryButton.Margin = new System.Windows.Forms.Padding(2);
		this.InventoryButton.Name = "InventoryButton";
		this.InventoryButton.Size = new System.Drawing.Size(179, 32);
		this.InventoryButton.TabIndex = 2;
		this.InventoryButton.Text = "Inventory Totals && Activity";
		this.InventoryButton.UseVisualStyleBackColor = true;
		this.CrossUseCheckBox.AutoSize = true;
		this.CrossUseCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CrossUseCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CrossUseCheckBox.Location = new System.Drawing.Point(198, 85);
		this.CrossUseCheckBox.Name = "CrossUseCheckBox";
		this.CrossUseCheckBox.Size = new System.Drawing.Size(80, 17);
		this.CrossUseCheckBox.TabIndex = 41;
		this.CrossUseCheckBox.Text = "Cross Use?";
		this.CrossUseCheckBox.UseVisualStyleBackColor = true;
		base.AcceptButton = this.CaseOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.CaseCancelButton;
		base.ClientSize = new System.Drawing.Size(533, 381);
		base.ControlBox = false;
		base.Controls.Add(this.MilitaryCheckBox);
		base.Controls.Add(this.InventoryGroupBox);
		base.Controls.Add(this.CaseCancelButton);
		base.Controls.Add(this.CaseOKButton);
		base.Controls.Add(this.GeneralGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cCaseForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Case";
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.CaseImage).EndInit();
		this.InventoryGroupBox.ResumeLayout(false);
		this.InventoryGroupBox.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
