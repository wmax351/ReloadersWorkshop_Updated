using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cChargeForm : Form
{
	private const string cm_strPowderWeightToolTip = "Weight of the powder charge for this load.";

	private const string cm_strFillRatioToolTip = "Percentage of the case that will be filled by this powder charge.  Vaules higher than 100% indicate a compressed load.";

	private const string cm_strFavoriteToolTip = "Check if this load, with this powder charge, is one of your favorites.";

	private const string cm_strRejectToolTip = "Check if this load, with this powder charge, has been rejected for whatever reason.";

	private const string cm_strTestListToolTip = "List of tests performed using cartridges loaded with this power charge.";

	private const string cm_strAddTestToolTip = "Add a new test record for this powder charge.";

	private const string cm_strEditTestToolTip = "Edit the selected test record.";

	private const string cm_strRemoveTestToolTip = "Remove the selected test record.";

	private const string cm_strChargeOKButtonToolTip = "Click to add or update the charge with the above data.";

	private const string cm_strChargeCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private bool m_fViewOnly;

	private bool m_fEditCharge;

	private bool m_fAdd;

	private bool m_fInitialized;

	private cCharge m_Charge;

	private double m_dOriginalCharge;

	private cLoad m_Load;

	private cDataFiles m_DataFiles;

	private ToolTip m_FavoriteToolTip = new ToolTip();

	private ToolTip m_RejectToolTip = new ToolTip();

	private ToolTip m_TestListToolTip = new ToolTip();

	private ToolTip m_AddTestToolTip = new ToolTip();

	private ToolTip m_EditTestToolTip = new ToolTip();

	private ToolTip m_RemoveTestToolTip = new ToolTip();

	private ToolTip m_ChargeOKButtonToolTip = new ToolTip();

	private ToolTip m_ChargeCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private Label FirearmTypeLabel;

	private GroupBox LoadDataGroupBox;

	private Label PowderLabel;

	private Label BulletLabel;

	private Label CaliberLabel;

	private Label CaseLabel;

	private Label PrimerLabel;

	private GroupBox groupBox2;

	private Button RemoveChargeTestButton;

	private Button EditChargeTestButton;

	private Button AddChargeTestButton;

	private ListView ChargeTestListView;

	private ColumnHeader SourceHeader;

	private ColumnHeader BarrelLengthHeader;

	private ColumnHeader TwistHeader;

	private ColumnHeader MuzzleVelocityHeader;

	private ColumnHeader PressureHeader;

	private Button ChargeOKButton;

	private Button ChargeCancelButton;

	private ColumnHeader BestGroupHeader;

	private Label ErrorMessageLabel;

	private RadioButton FavoriteRadioButton;

	private RadioButton RejectRadioButton;

	private cDoubleValueTextBox PowderWeightTextBox;

	private ColumnHeader RangeHeader;

	private Label ChargeMeasurementLabel;

	private cDoubleValueTextBox FillRatioTextBox;

	public cCharge Charge => m_Charge;

	public cChargeForm(cCharge Charge, cLoad Load, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_Load = Load;
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		m_fEditCharge = !m_fViewOnly;
		if (Charge == null)
		{
			Text = "Add Charge";
			ChargeOKButton.Text = "Add";
			if (m_DataFiles.Preferences.LastCharge == null)
			{
				m_Charge = new cCharge();
			}
			else
			{
				m_Charge = new cCharge(m_DataFiles.Preferences.LastCharge);
				m_Charge.PowderWeight = 0.0;
				m_Charge.Favorite = false;
				m_Charge.Reject = false;
				m_Charge.TestList.Clear();
			}
			m_fAdd = true;
			m_fEditCharge = true;
		}
		else
		{
			m_Charge = new cCharge(Charge);
			if (!m_fViewOnly)
			{
				Text = "Edit Charge";
				ChargeOKButton.Text = "Update";
			}
			else
			{
				Text = "View Charge";
				ChargeOKButton.Visible = false;
				int num = Size.Width / 2 - ChargeCancelButton.Width / 2;
				ChargeCancelButton.Location = new Point(num, ChargeCancelButton.Location.Y);
				ChargeCancelButton.Text = "Close";
			}
		}
		SetClientSizeCore(LoadDataGroupBox.Location.X + LoadDataGroupBox.Width + 10, ChargeCancelButton.Location.Y + ChargeCancelButton.Height + 20);
		m_dOriginalCharge = m_Charge.PowderWeight;
		ChargeTestListView.ListViewItemSorter = new cListViewChargeTestComparer(m_DataFiles.Preferences.ChargeTestSortColumn, m_DataFiles.Preferences.ChargeTestSortOrder);
		ChargeTestListView.ColumnWidthChanged += OnChargeTestListViewColumnWidthChanged;
		ChargeTestListView.SelectedIndexChanged += OnTestSelected;
		ChargeTestListView.ColumnWidthChanged += OnChargeTestListViewColumnWidthChanged;
		if (!m_fViewOnly)
		{
			PowderWeightTextBox.TextChanged += OnPowderWeightChanged;
			FillRatioTextBox.TextChanged += OnFillRatioChanged;
			AddChargeTestButton.Click += OnAddChargeTest;
			EditChargeTestButton.Click += OnEditChargeTest;
			RemoveChargeTestButton.Click += OnRemoveChargeTest;
			FavoriteRadioButton.Click += OnFavoriteClicked;
			RejectRadioButton.Click += OnRejectClicked;
			PowderWeightTextBox.ReadOnly = false;
			FillRatioTextBox.ReadOnly = false;
			AddChargeTestButton.Enabled = true;
			EditChargeTestButton.Enabled = true;
			RemoveChargeTestButton.Enabled = true;
		}
		else
		{
			PowderWeightTextBox.ReadOnly = true;
			FillRatioTextBox.ReadOnly = true;
			AddChargeTestButton.Enabled = false;
			EditChargeTestButton.Enabled = false;
			RemoveChargeTestButton.Enabled = false;
		}
		ChargeTestListView.Columns[1].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Firearm)})";
		ChargeTestListView.Columns[3].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Velocity)})";
		ChargeTestListView.Columns[5].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)})";
		ChargeTestListView.Columns[6].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Range)})";
		FirearmTypeLabel.Text = cFirearm.FirearmTypeString(m_Load.FirearmType);
		if (m_Load != null)
		{
			if (m_Load.Caliber != null)
			{
				CaliberLabel.Text = m_Load.Caliber.ToString();
			}
			if (m_Load.Bullet != null)
			{
				BulletLabel.Text = m_Load.Bullet.ToString();
			}
			if (m_Load.Powder != null)
			{
				PowderLabel.Text = m_Load.Powder.ToString();
			}
			if (m_Load.Primer != null)
			{
				PrimerLabel.Text = m_Load.Primer.ToString();
			}
			if (m_Load.Case != null)
			{
				CaseLabel.Text = m_Load.Case.ToString();
			}
		}
		SetStaticToolTips();
		SetInputParameters();
		PopulateChargeData();
		if (!m_fViewOnly)
		{
			PowderWeightTextBox.Focus();
		}
		else
		{
			ChargeCancelButton.Focus();
		}
		UpdateButtons();
		m_fInitialized = true;
	}

	private void EnableChanges()
	{
		if (!m_fViewOnly)
		{
			PowderWeightTextBox.Enabled = m_fEditCharge || m_fAdd;
			FillRatioTextBox.Enabled = true;
			FavoriteRadioButton.Enabled = true;
			RejectRadioButton.Enabled = true;
		}
		else
		{
			PowderWeightTextBox.Enabled = false;
			FillRatioTextBox.Enabled = false;
			FavoriteRadioButton.Enabled = false;
			RejectRadioButton.Enabled = false;
		}
	}

	private void OnAddChargeTest(object sender, EventArgs e)
	{
		cChargeTestForm cChargeTestForm2 = new cChargeTestForm(null, m_Load, m_DataFiles);
		if (cChargeTestForm2.ShowDialog() == DialogResult.OK)
		{
			cChargeTest chargeTest = cChargeTestForm2.ChargeTest;
			m_DataFiles.Preferences.LastChargeTest = cChargeTestForm2.ChargeTest;
			m_Charge.TestList.Add(chargeTest);
			PopulateChargeTestListView();
		}
	}

	protected void OnChargeTestListViewColumnWidthChanged(object sender, ColumnWidthChangedEventArgs args)
	{
		cControls.OnColumnWidthChanged(sender, args, m_DataFiles, cPreferences.eApplicationListView.ChargeTestListView);
	}

	private void OnEditChargeTest(object sender, EventArgs e)
	{
		cChargeTest cChargeTest2 = (cChargeTest)ChargeTestListView.SelectedItems[0].Tag;
		cChargeTestForm cChargeTestForm2 = new cChargeTestForm(cChargeTest2, m_Load, m_DataFiles);
		if (cChargeTestForm2.ShowDialog() == DialogResult.OK)
		{
			cChargeTest chargeTest = cChargeTestForm2.ChargeTest;
			m_Charge.TestList.Remove(cChargeTest2);
			m_Charge.TestList.Add(chargeTest);
			PopulateChargeTestListView();
		}
	}

	private void OnFavoriteClicked(object sender, EventArgs e)
	{
		if (!m_fInitialized)
		{
			return;
		}
		FavoriteRadioButton.Checked = !FavoriteRadioButton.Checked;
		if (FavoriteRadioButton.Checked)
		{
			double value = PowderWeightTextBox.Value;
			bool flag = true;
			foreach (cCharge charge in m_Load.ChargeList)
			{
				if (value < charge.PowderWeight)
				{
					flag = false;
					break;
				}
			}
			if (flag && MessageBox.Show($"{value:F1} grains is currently the maximum powder weight for this load.  Are you sure you want to mark it as a favorite?", "Verify Selection", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
			{
				FavoriteRadioButton.Checked = false;
			}
		}
		if (FavoriteRadioButton.Checked)
		{
			RejectRadioButton.Checked = false;
		}
		m_Charge.Favorite = FavoriteRadioButton.Checked;
		m_Charge.Reject = RejectRadioButton.Checked;
		UpdateButtons();
	}

	private void OnFillRatioChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Charge.FillRatio = FillRatioTextBox.Value;
			UpdateButtons();
		}
	}

	private void OnPowderWeightChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Charge.PowderWeight = cDataFiles.MetricToStandard(PowderWeightTextBox.Value, cDataFiles.eDataType.PowderWeight);
			UpdateButtons();
		}
	}

	private void OnRejectClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			RejectRadioButton.Checked = !RejectRadioButton.Checked;
			if (RejectRadioButton.Checked)
			{
				FavoriteRadioButton.Checked = false;
			}
			m_Charge.Favorite = FavoriteRadioButton.Checked;
			m_Charge.Reject = RejectRadioButton.Checked;
			UpdateButtons();
		}
	}

	private void OnRemoveChargeTest(object sender, EventArgs e)
	{
		if (ChargeTestListView.SelectedItems.Count > 0)
		{
			cChargeTest cChargeTest2 = (cChargeTest)ChargeTestListView.SelectedItems[0].Tag;
			if (cChargeTest2 != null && MessageBox.Show("Are you sure you wish to delete the selected test data?", "Deletion Verification", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
			{
				m_Charge.TestList.Remove(cChargeTest2);
				PopulateChargeTestListView();
			}
		}
	}

	private void OnTestSelected(object sender, EventArgs e)
	{
		UpdateButtons();
	}

	private void PopulateChargeData()
	{
		PowderWeightTextBox.Value = cDataFiles.StandardToMetric(m_Charge.PowderWeight, cDataFiles.eDataType.PowderWeight);
		FillRatioTextBox.Value = m_Charge.FillRatio;
		FavoriteRadioButton.Checked = m_Charge.Favorite;
		RejectRadioButton.Checked = m_Charge.Reject;
		PopulateChargeTestListView();
	}

	private void PopulateChargeTestListView()
	{
		string text = "{0:F";
		text += $"{m_DataFiles.Preferences.FirearmDecimals:G0}";
		text += "}";
		string text2 = "{0:F";
		text2 += $"{m_DataFiles.Preferences.GroupDecimals:G0}";
		text2 += "}";
		foreach (ColumnHeader column in ChargeTestListView.Columns)
		{
			int columnWidth = m_DataFiles.Preferences.GetColumnWidth(cPreferences.eApplicationListView.ChargeTestListView, column.Text);
			if (columnWidth != 0)
			{
				column.Width = columnWidth;
			}
		}
		ChargeTestListView.Items.Clear();
		foreach (cChargeTest test in m_Charge.TestList)
		{
			ListViewItem listViewItem = new ListViewItem(test.Source);
			listViewItem.Tag = test;
			listViewItem.SubItems.Add(string.Format(text, test.BarrelLength));
			string format = "1 in " + text + " {1}";
			listViewItem.SubItems.Add(string.Format(format, cDataFiles.StandardToMetric(test.Twist, cDataFiles.eDataType.Firearm), cDataFiles.MetricString(cDataFiles.eDataType.Firearm)));
			listViewItem.SubItems.Add($"{cDataFiles.StandardToMetric(test.MuzzleVelocity, cDataFiles.eDataType.Velocity):N0}");
			listViewItem.SubItems.Add($"{test.Pressure:N0}");
			listViewItem.SubItems.Add(string.Format(text2, cDataFiles.StandardToMetric(test.BestGroup, cDataFiles.eDataType.GroupSize)));
			listViewItem.SubItems.Add($"{cDataFiles.StandardToMetric(test.BestGroupRange, cDataFiles.eDataType.Range):N0}");
			try
			{
				ChargeTestListView.Items.Add(listViewItem);
			}
			catch
			{
			}
			UpdateButtons();
		}
	}

	private void SetInputParameters()
	{
		cDataFiles.SetMetricLabel(ChargeMeasurementLabel, cDataFiles.eDataType.PowderWeight);
		cDataFiles.SetInputParameters(PowderWeightTextBox, cDataFiles.eDataType.PowderWeight);
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			PowderWeightTextBox.ToolTip = "Weight of the powder charge for this load.";
			FillRatioTextBox.ToolTip = "Percentage of the case that will be filled by this powder charge.  Vaules higher than 100% indicate a compressed load.";
			m_FavoriteToolTip.ShowAlways = true;
			m_FavoriteToolTip.RemoveAll();
			m_FavoriteToolTip.SetToolTip(FavoriteRadioButton, "Check if this load, with this powder charge, is one of your favorites.");
			m_RejectToolTip.ShowAlways = true;
			m_RejectToolTip.RemoveAll();
			m_RejectToolTip.SetToolTip(RejectRadioButton, "Check if this load, with this powder charge, has been rejected for whatever reason.");
			m_TestListToolTip.ShowAlways = true;
			m_TestListToolTip.RemoveAll();
			m_TestListToolTip.SetToolTip(ChargeTestListView, "List of tests performed using cartridges loaded with this power charge.");
			m_ChargeOKButtonToolTip.ShowAlways = true;
			m_ChargeOKButtonToolTip.RemoveAll();
			m_ChargeOKButtonToolTip.SetToolTip(ChargeOKButton, "Click to add or update the charge with the above data.");
			m_ChargeCancelButtonToolTip.ShowAlways = true;
			m_ChargeCancelButtonToolTip.RemoveAll();
			m_ChargeCancelButtonToolTip.SetToolTip(ChargeCancelButton, "Click to cancel changes and return to the main window.");
		}
	}

	private void UpdateButtons()
	{
		if (m_fViewOnly)
		{
			return;
		}
		bool flag = true;
		string text = "";
		bool flag2 = false;
		if (!PowderWeightTextBox.ValueOK || m_Charge.PowderWeight == 0.0)
		{
			flag = false;
			AddChargeTestButton.Enabled = false;
		}
		else
		{
			flag2 = false;
			if (PowderWeightTextBox.Value != cDataFiles.StandardToMetric(m_dOriginalCharge, cDataFiles.eDataType.PowderWeight))
			{
				foreach (cCharge charge in m_Load.ChargeList)
				{
					if (cDataFiles.StandardToMetric(charge.PowderWeight, cDataFiles.eDataType.PowderWeight) == PowderWeightTextBox.Value)
					{
						flag2 = true;
						flag = false;
						PowderWeightTextBox.BackColor = Color.LightPink;
						string text2 = $"This powder weight, \"{PowderWeightTextBox.Value:F1} {cDataFiles.MetricString(cDataFiles.eDataType.PowderWeight)}\", already exists for this load.  Duplicate charges are not allowed.";
						text += text2;
						ErrorMessageLabel.Text = text2;
						break;
					}
				}
			}
			if (!flag2)
			{
				AddChargeTestButton.Enabled = flag;
				PowderWeightTextBox.BackColor = SystemColors.Window;
				if (m_fEditCharge)
				{
					int num = 0;
					foreach (cBatch batch in m_DataFiles.BatchList)
					{
						if (batch.Load.CompareTo(m_Load) == 0 && batch.PowderWeight == Charge.PowderWeight)
						{
							num++;
						}
					}
					if (num > 0)
					{
						ErrorMessageLabel.Text = string.Format("This powder weight for this load has been used in {0:N0} batch{1} and may not be changed.  Fill Ratio, Favorite, and Reject selections may be changed.", num, (num > 1) ? "es" : "");
						m_fEditCharge = false;
					}
					else
					{
						ErrorMessageLabel.Text = "";
					}
				}
				EnableChanges();
			}
		}
		if (!FillRatioTextBox.ValueOK)
		{
			flag = false;
		}
		AddChargeTestButton.Enabled = flag;
		if ((!flag | flag2) || ChargeTestListView.SelectedItems.Count == 0)
		{
			EditChargeTestButton.Enabled = false;
			RemoveChargeTestButton.Enabled = false;
		}
		else if (ChargeTestListView.SelectedItems.Count > 0)
		{
			if (!((cChargeTest)ChargeTestListView.SelectedItems[0].Tag).BatchTest)
			{
				EditChargeTestButton.Enabled = true;
				RemoveChargeTestButton.Enabled = true;
			}
			else
			{
				EditChargeTestButton.Enabled = false;
				RemoveChargeTestButton.Enabled = false;
			}
		}
		ChargeOKButton.Enabled = flag;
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
		this.ChargeMeasurementLabel = new System.Windows.Forms.Label();
		this.FirearmTypeLabel = new System.Windows.Forms.Label();
		this.LoadDataGroupBox = new System.Windows.Forms.GroupBox();
		this.FillRatioTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.PowderWeightTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.RejectRadioButton = new System.Windows.Forms.RadioButton();
		this.FavoriteRadioButton = new System.Windows.Forms.RadioButton();
		this.ErrorMessageLabel = new System.Windows.Forms.Label();
		this.CaseLabel = new System.Windows.Forms.Label();
		this.PrimerLabel = new System.Windows.Forms.Label();
		this.PowderLabel = new System.Windows.Forms.Label();
		this.BulletLabel = new System.Windows.Forms.Label();
		this.CaliberLabel = new System.Windows.Forms.Label();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.RemoveChargeTestButton = new System.Windows.Forms.Button();
		this.EditChargeTestButton = new System.Windows.Forms.Button();
		this.AddChargeTestButton = new System.Windows.Forms.Button();
		this.ChargeTestListView = new System.Windows.Forms.ListView();
		this.SourceHeader = new System.Windows.Forms.ColumnHeader();
		this.BarrelLengthHeader = new System.Windows.Forms.ColumnHeader();
		this.TwistHeader = new System.Windows.Forms.ColumnHeader();
		this.MuzzleVelocityHeader = new System.Windows.Forms.ColumnHeader();
		this.PressureHeader = new System.Windows.Forms.ColumnHeader();
		this.BestGroupHeader = new System.Windows.Forms.ColumnHeader();
		this.RangeHeader = new System.Windows.Forms.ColumnHeader();
		this.ChargeOKButton = new System.Windows.Forms.Button();
		this.ChargeCancelButton = new System.Windows.Forms.Button();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label7 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label8 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label9 = new System.Windows.Forms.Label();
		this.LoadDataGroupBox.SuspendLayout();
		this.groupBox2.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(21, 24);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label1";
		label.Size = new System.Drawing.Size(71, 13);
		label.TabIndex = 0;
		label.Text = "Firearm Type:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(51, 49);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label3";
		label2.Size = new System.Drawing.Size(42, 13);
		label2.TabIndex = 2;
		label2.Text = "Caliber:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(362, 130);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label4";
		label3.Size = new System.Drawing.Size(15, 13);
		label3.TabIndex = 16;
		label3.Text = "%";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(264, 130);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label2";
		label4.Size = new System.Drawing.Size(50, 13);
		label4.TabIndex = 1;
		label4.Text = "Fill Ratio:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(101, 130);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label13";
		label5.Size = new System.Drawing.Size(83, 13);
		label5.TabIndex = 12;
		label5.Text = "Powder Weight:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(310, 98);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label11";
		label6.Size = new System.Drawing.Size(34, 13);
		label6.TabIndex = 10;
		label6.Text = "Case:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(303, 73);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label9";
		label7.Size = new System.Drawing.Size(39, 13);
		label7.TabIndex = 8;
		label7.Text = "Primer:";
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.ForeColor = System.Drawing.SystemColors.ControlText;
		label8.Location = new System.Drawing.Point(49, 98);
		label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Name = "label7";
		label8.Size = new System.Drawing.Size(46, 13);
		label8.TabIndex = 6;
		label8.Text = "Powder:";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.ForeColor = System.Drawing.SystemColors.ControlText;
		label9.Location = new System.Drawing.Point(58, 73);
		label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label9.Name = "label5";
		label9.Size = new System.Drawing.Size(36, 13);
		label9.TabIndex = 4;
		label9.Text = "Bullet:";
		this.ChargeMeasurementLabel.AutoSize = true;
		this.ChargeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ChargeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ChargeMeasurementLabel.Location = new System.Drawing.Point(244, 130);
		this.ChargeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ChargeMeasurementLabel.Name = "ChargeMeasurementLabel";
		this.ChargeMeasurementLabel.Size = new System.Drawing.Size(16, 13);
		this.ChargeMeasurementLabel.TabIndex = 20;
		this.ChargeMeasurementLabel.Text = "gr";
		this.FirearmTypeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.FirearmTypeLabel.Location = new System.Drawing.Point(98, 24);
		this.FirearmTypeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmTypeLabel.Name = "FirearmTypeLabel";
		this.FirearmTypeLabel.Size = new System.Drawing.Size(101, 19);
		this.FirearmTypeLabel.TabIndex = 1;
		this.FirearmTypeLabel.Text = "eFirearmType";
		this.LoadDataGroupBox.Controls.Add(this.FillRatioTextBox);
		this.LoadDataGroupBox.Controls.Add(this.ChargeMeasurementLabel);
		this.LoadDataGroupBox.Controls.Add(this.PowderWeightTextBox);
		this.LoadDataGroupBox.Controls.Add(this.RejectRadioButton);
		this.LoadDataGroupBox.Controls.Add(this.FavoriteRadioButton);
		this.LoadDataGroupBox.Controls.Add(this.ErrorMessageLabel);
		this.LoadDataGroupBox.Controls.Add(label3);
		this.LoadDataGroupBox.Controls.Add(label4);
		this.LoadDataGroupBox.Controls.Add(label5);
		this.LoadDataGroupBox.Controls.Add(this.CaseLabel);
		this.LoadDataGroupBox.Controls.Add(label6);
		this.LoadDataGroupBox.Controls.Add(this.PrimerLabel);
		this.LoadDataGroupBox.Controls.Add(label7);
		this.LoadDataGroupBox.Controls.Add(this.PowderLabel);
		this.LoadDataGroupBox.Controls.Add(label8);
		this.LoadDataGroupBox.Controls.Add(this.BulletLabel);
		this.LoadDataGroupBox.Controls.Add(label9);
		this.LoadDataGroupBox.Controls.Add(this.CaliberLabel);
		this.LoadDataGroupBox.Controls.Add(label);
		this.LoadDataGroupBox.Controls.Add(label2);
		this.LoadDataGroupBox.Controls.Add(this.FirearmTypeLabel);
		this.LoadDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.LoadDataGroupBox.Location = new System.Drawing.Point(10, 10);
		this.LoadDataGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.LoadDataGroupBox.Name = "LoadDataGroupBox";
		this.LoadDataGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.LoadDataGroupBox.Size = new System.Drawing.Size(561, 240);
		this.LoadDataGroupBox.TabIndex = 0;
		this.LoadDataGroupBox.TabStop = false;
		this.LoadDataGroupBox.Text = "Load";
		this.FillRatioTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.FillRatioTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FillRatioTextBox.Location = new System.Drawing.Point(319, 127);
		this.FillRatioTextBox.MaxLength = 5;
		this.FillRatioTextBox.MaxValue = 150.0;
		this.FillRatioTextBox.MinValue = 0.0;
		this.FillRatioTextBox.Name = "FillRatioTextBox";
		this.FillRatioTextBox.NumDecimals = 1;
		this.FillRatioTextBox.Size = new System.Drawing.Size(42, 20);
		this.FillRatioTextBox.TabIndex = 1;
		this.FillRatioTextBox.Text = "0.0";
		this.FillRatioTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.FillRatioTextBox.ToolTip = "";
		this.FillRatioTextBox.Value = 0.0;
		this.FillRatioTextBox.ZeroAllowed = true;
		this.PowderWeightTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.PowderWeightTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderWeightTextBox.Location = new System.Drawing.Point(189, 127);
		this.PowderWeightTextBox.MaxLength = 4;
		this.PowderWeightTextBox.MaxValue = 0.0;
		this.PowderWeightTextBox.MinValue = 0.0;
		this.PowderWeightTextBox.Name = "PowderWeightTextBox";
		this.PowderWeightTextBox.NumDecimals = 1;
		this.PowderWeightTextBox.Size = new System.Drawing.Size(50, 20);
		this.PowderWeightTextBox.TabIndex = 0;
		this.PowderWeightTextBox.Text = "0.0";
		this.PowderWeightTextBox.ToolTip = "";
		this.PowderWeightTextBox.Value = 0.0;
		this.PowderWeightTextBox.ZeroAllowed = true;
		this.RejectRadioButton.AutoCheck = false;
		this.RejectRadioButton.AutoSize = true;
		this.RejectRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.RejectRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RejectRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RejectRadioButton.Location = new System.Drawing.Point(405, 150);
		this.RejectRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.RejectRadioButton.Name = "RejectRadioButton";
		this.RejectRadioButton.Size = new System.Drawing.Size(59, 17);
		this.RejectRadioButton.TabIndex = 3;
		this.RejectRadioButton.TabStop = true;
		this.RejectRadioButton.Text = "Reject:";
		this.RejectRadioButton.UseVisualStyleBackColor = true;
		this.FavoriteRadioButton.AutoCheck = false;
		this.FavoriteRadioButton.AutoSize = true;
		this.FavoriteRadioButton.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.FavoriteRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FavoriteRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FavoriteRadioButton.Location = new System.Drawing.Point(397, 128);
		this.FavoriteRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.FavoriteRadioButton.Name = "FavoriteRadioButton";
		this.FavoriteRadioButton.Size = new System.Drawing.Size(66, 17);
		this.FavoriteRadioButton.TabIndex = 2;
		this.FavoriteRadioButton.TabStop = true;
		this.FavoriteRadioButton.Text = "Favorite:";
		this.FavoriteRadioButton.UseVisualStyleBackColor = true;
		this.ErrorMessageLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ErrorMessageLabel.ForeColor = System.Drawing.Color.FromArgb(255, 128, 128);
		this.ErrorMessageLabel.Location = new System.Drawing.Point(14, 181);
		this.ErrorMessageLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ErrorMessageLabel.Name = "ErrorMessageLabel";
		this.ErrorMessageLabel.Size = new System.Drawing.Size(536, 44);
		this.ErrorMessageLabel.TabIndex = 17;
		this.CaseLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaseLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.CaseLabel.Location = new System.Drawing.Point(347, 98);
		this.CaseLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CaseLabel.Name = "CaseLabel";
		this.CaseLabel.Size = new System.Drawing.Size(194, 19);
		this.CaseLabel.TabIndex = 11;
		this.CaseLabel.Text = "cCase";
		this.PrimerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.PrimerLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.PrimerLabel.Location = new System.Drawing.Point(347, 73);
		this.PrimerLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PrimerLabel.Name = "PrimerLabel";
		this.PrimerLabel.Size = new System.Drawing.Size(194, 19);
		this.PrimerLabel.TabIndex = 9;
		this.PrimerLabel.Text = "cPrimer";
		this.PowderLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.PowderLabel.Location = new System.Drawing.Point(98, 98);
		this.PowderLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PowderLabel.Name = "PowderLabel";
		this.PowderLabel.Size = new System.Drawing.Size(194, 19);
		this.PowderLabel.TabIndex = 7;
		this.PowderLabel.Text = "cPowder";
		this.BulletLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.BulletLabel.Location = new System.Drawing.Point(98, 73);
		this.BulletLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletLabel.Name = "BulletLabel";
		this.BulletLabel.Size = new System.Drawing.Size(194, 19);
		this.BulletLabel.TabIndex = 5;
		this.BulletLabel.Text = "cBullet";
		this.CaliberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.CaliberLabel.Location = new System.Drawing.Point(98, 49);
		this.CaliberLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CaliberLabel.Name = "CaliberLabel";
		this.CaliberLabel.Size = new System.Drawing.Size(169, 19);
		this.CaliberLabel.TabIndex = 3;
		this.CaliberLabel.Text = "Caliber";
		this.groupBox2.Controls.Add(this.RemoveChargeTestButton);
		this.groupBox2.Controls.Add(this.EditChargeTestButton);
		this.groupBox2.Controls.Add(this.AddChargeTestButton);
		this.groupBox2.Controls.Add(this.ChargeTestListView);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(10, 254);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox2.Size = new System.Drawing.Size(561, 261);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Test Data";
		this.RemoveChargeTestButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RemoveChargeTestButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RemoveChargeTestButton.Location = new System.Drawing.Point(333, 223);
		this.RemoveChargeTestButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveChargeTestButton.Name = "RemoveChargeTestButton";
		this.RemoveChargeTestButton.Size = new System.Drawing.Size(80, 19);
		this.RemoveChargeTestButton.TabIndex = 3;
		this.RemoveChargeTestButton.Text = "Remove Test";
		this.RemoveChargeTestButton.UseVisualStyleBackColor = true;
		this.EditChargeTestButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditChargeTestButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditChargeTestButton.Location = new System.Drawing.Point(240, 223);
		this.EditChargeTestButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditChargeTestButton.Name = "EditChargeTestButton";
		this.EditChargeTestButton.Size = new System.Drawing.Size(80, 19);
		this.EditChargeTestButton.TabIndex = 2;
		this.EditChargeTestButton.Text = "Edit Test";
		this.EditChargeTestButton.UseVisualStyleBackColor = true;
		this.AddChargeTestButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AddChargeTestButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AddChargeTestButton.Location = new System.Drawing.Point(147, 223);
		this.AddChargeTestButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddChargeTestButton.Name = "AddChargeTestButton";
		this.AddChargeTestButton.Size = new System.Drawing.Size(80, 19);
		this.AddChargeTestButton.TabIndex = 1;
		this.AddChargeTestButton.Text = "Add Test";
		this.AddChargeTestButton.UseVisualStyleBackColor = true;
		this.ChargeTestListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[7] { this.SourceHeader, this.BarrelLengthHeader, this.TwistHeader, this.MuzzleVelocityHeader, this.PressureHeader, this.BestGroupHeader, this.RangeHeader });
		this.ChargeTestListView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.ChargeTestListView.FullRowSelect = true;
		this.ChargeTestListView.HideSelection = false;
		this.ChargeTestListView.Location = new System.Drawing.Point(11, 21);
		this.ChargeTestListView.Margin = new System.Windows.Forms.Padding(2);
		this.ChargeTestListView.Name = "ChargeTestListView";
		this.ChargeTestListView.Size = new System.Drawing.Size(539, 186);
		this.ChargeTestListView.TabIndex = 0;
		this.ChargeTestListView.UseCompatibleStateImageBehavior = false;
		this.ChargeTestListView.View = System.Windows.Forms.View.Details;
		this.SourceHeader.Text = "Source";
		this.SourceHeader.Width = 180;
		this.BarrelLengthHeader.Text = "Barrel Length";
		this.BarrelLengthHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.BarrelLengthHeader.Width = 100;
		this.TwistHeader.Text = "Twist";
		this.TwistHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TwistHeader.Width = 90;
		this.MuzzleVelocityHeader.Text = "Muzzle Velocity";
		this.MuzzleVelocityHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.MuzzleVelocityHeader.Width = 120;
		this.PressureHeader.Text = "Pressure";
		this.PressureHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PressureHeader.Width = 120;
		this.BestGroupHeader.Text = "Best Group";
		this.BestGroupHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.BestGroupHeader.Width = 100;
		this.RangeHeader.Text = "Range";
		this.RangeHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.RangeHeader.Width = 100;
		this.ChargeOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.ChargeOKButton.Location = new System.Drawing.Point(223, 538);
		this.ChargeOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.ChargeOKButton.Name = "ChargeOKButton";
		this.ChargeOKButton.Size = new System.Drawing.Size(56, 19);
		this.ChargeOKButton.TabIndex = 2;
		this.ChargeOKButton.Text = "Add";
		this.ChargeOKButton.UseVisualStyleBackColor = true;
		this.ChargeCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.ChargeCancelButton.Location = new System.Drawing.Point(299, 538);
		this.ChargeCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.ChargeCancelButton.Name = "ChargeCancelButton";
		this.ChargeCancelButton.Size = new System.Drawing.Size(56, 19);
		this.ChargeCancelButton.TabIndex = 3;
		this.ChargeCancelButton.Text = "Cancel";
		this.ChargeCancelButton.UseVisualStyleBackColor = true;
		base.AcceptButton = this.ChargeOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.ChargeCancelButton;
		base.ClientSize = new System.Drawing.Size(561, 559);
		base.ControlBox = false;
		base.Controls.Add(this.ChargeCancelButton);
		base.Controls.Add(this.ChargeOKButton);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.LoadDataGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cChargeForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Powder Charge";
		this.LoadDataGroupBox.ResumeLayout(false);
		this.LoadDataGroupBox.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
