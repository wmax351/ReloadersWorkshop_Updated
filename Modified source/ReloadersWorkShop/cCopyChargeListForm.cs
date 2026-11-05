using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cCopyChargeListForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of firearm for which this load is designed.";

	private const string cm_strCaliberToolTip = "Caliber for which thisload is designed.";

	private const string cm_strBulletToolTip = "Bullet to be used for this load.";

	private const string cm_strCaseToolTip = "Case to be used for this load.";

	private const string cm_strPowderToolTip = "Powder to be used for this load.";

	private const string cm_strPrimerToolTip = "Primer to be used for this load.";

	private const string cm_strChargeListToolTip = "List of powder charges usable with the above components.";

	private const string cm_strLoadOKButtonToolTip = "Click to copy the above charge list.";

	private const string cm_strLoadCancelButtonToolTip = "Click to cancel copying the charge list.";

	private cLoad m_Load;

	private cDataFiles m_DataFiles;

	private cCopyChargeListView m_ChargeListView;

	private ToolTip m_FirearmTypeToolTip = new ToolTip();

	private ToolTip m_CaliberToolTip = new ToolTip();

	private ToolTip m_BulletToolTip = new ToolTip();

	private ToolTip m_PowderToolTip = new ToolTip();

	private ToolTip m_PrimerToolTip = new ToolTip();

	private ToolTip m_CaseToolTip = new ToolTip();

	private ToolTip m_ChargeListToolTip = new ToolTip();

	private ToolTip m_LoadOKButtonToolTip = new ToolTip();

	private ToolTip m_LoadCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private Button CopyChargeListOKButton;

	private Button CopyChargeListCancelButton;

	private Label BulletLabel;

	private Label PowderLabel;

	private Label PrimerLabel;

	private Label CaseLabel;

	private RadioButton MatchPrimerRadioButton;

	private RadioButton MatchCaseRadioButton;

	private GroupBox FiltersGroupBox;

	private Label CaliberLabel;

	private Label FirearmTypeLabel;

	private RadioButton MatchBulletRadioButton;

	public new cLoad Load => m_Load;

	public cCopyChargeListForm(cLoad Load, cDataFiles DataFiles)
	{
		InitializeComponent();
		if (Load == null)
		{
			throw new Exception("Inavlid Load.");
		}
		m_DataFiles = DataFiles;
		m_Load = new cLoad(Load);
		FirearmTypeLabel.Text = ((m_Load.FirearmType == cFirearm.eFireArmType.Handgun) ? "Handgun" : "Rifle");
		CaliberLabel.Text = m_Load.Caliber.ToString();
		BulletLabel.Text = m_Load.Bullet.ToString();
		PowderLabel.Text = m_Load.Powder.ToString();
		CaseLabel.Text = m_Load.Case.ToString();
		PrimerLabel.Text = m_Load.Primer.ToString();
		CopyChargeListOKButton.Click += OnOKClicked;
		MatchBulletRadioButton.Click += OnMatchBulletClicked;
		MatchPrimerRadioButton.Click += OnMatchPrimerClicked;
		MatchCaseRadioButton.Click += OnMatchCaseClicked;
		m_ChargeListView = new cCopyChargeListView(m_DataFiles);
		m_ChargeListView.Location = new Point(6, FiltersGroupBox.Location.Y + FiltersGroupBox.Height + 6);
		m_ChargeListView.Size = new Size(ClientSize.Width - 12, CopyChargeListOKButton.Location.Y - FiltersGroupBox.Location.Y - FiltersGroupBox.Height - 16);
		Controls.Add(m_ChargeListView);
		m_ChargeListView.SelectedIndexChanged += OnChargeListSelected;
		SetClientSizeCore(FiltersGroupBox.Location.X + FiltersGroupBox.Width + 10, CopyChargeListCancelButton.Location.Y + CopyChargeListCancelButton.Height + 20);
		PopulateChargeListView();
		UpdateButtons();
	}

	protected void OnChargeListSelected(object sender, EventArgs args)
	{
		UpdateButtons();
	}

	protected void OnChargeListViewColumnWidthChanged(object sender, ColumnWidthChangedEventArgs args)
	{
		m_DataFiles.Preferences.SetColumnWidth(cPreferences.eApplicationListView.CopyChargeListView, (sender as ListView).Columns[args.ColumnIndex].Text, (sender as ListView).Columns[args.ColumnIndex].Width);
	}

	protected void OnMatchBulletClicked(object sender, EventArgs args)
	{
		MatchBulletRadioButton.Checked = !MatchBulletRadioButton.Checked;
		PopulateChargeListView();
	}

	protected void OnMatchCaseClicked(object sender, EventArgs args)
	{
		MatchCaseRadioButton.Checked = !MatchCaseRadioButton.Checked;
		PopulateChargeListView();
	}

	protected void OnMatchPrimerClicked(object sender, EventArgs args)
	{
		MatchPrimerRadioButton.Checked = !MatchPrimerRadioButton.Checked;
		PopulateChargeListView();
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		cLoad cLoad2 = (cLoad)m_ChargeListView.SelectedItems[0].Tag;
		m_Load.ChargeList = new cChargeList(cLoad2.ChargeList);
		m_Load.Notes = cLoad2.Notes;
		foreach (cCharge charge in m_Load.ChargeList)
		{
			bool flag;
			do
			{
				flag = false;
				foreach (cChargeTest test in charge.TestList)
				{
					if (test.BatchTest)
					{
						charge.TestList.Remove(test);
						flag = true;
						break;
					}
				}
			}
			while (flag);
		}
	}

	private void PopulateChargeListView()
	{
		cFirearm.eFireArmType firearmType = m_Load.FirearmType;
		cCaliber caliber = m_Load.Caliber;
		cPowder powder = m_Load.Powder;
		cBullet bullet = (MatchBulletRadioButton.Checked ? m_Load.Bullet : null);
		cPrimer primer = (MatchPrimerRadioButton.Checked ? m_Load.Primer : null);
		cCase cCase2 = (MatchCaseRadioButton.Checked ? m_Load.Case : null);
		m_ChargeListView.Populate(firearmType, caliber, bullet, m_Load.Bullet.Weight, powder, primer, cCase2);
		UpdateButtons();
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_FirearmTypeToolTip.ShowAlways = true;
			m_FirearmTypeToolTip.RemoveAll();
			m_FirearmTypeToolTip.SetToolTip(FirearmTypeLabel, "Type of firearm for which this load is designed.");
			m_CaliberToolTip.ShowAlways = true;
			m_CaliberToolTip.RemoveAll();
			m_CaliberToolTip.SetToolTip(CaliberLabel, "Caliber for which thisload is designed.");
			m_BulletToolTip.ShowAlways = true;
			m_BulletToolTip.RemoveAll();
			m_BulletToolTip.SetToolTip(BulletLabel, "Bullet to be used for this load.");
			m_CaseToolTip.ShowAlways = true;
			m_CaseToolTip.RemoveAll();
			m_CaseToolTip.SetToolTip(CaseLabel, "Case to be used for this load.");
			m_PowderToolTip.ShowAlways = true;
			m_PowderToolTip.RemoveAll();
			m_PowderToolTip.SetToolTip(PowderLabel, "Powder to be used for this load.");
			m_PrimerToolTip.ShowAlways = true;
			m_PrimerToolTip.RemoveAll();
			m_PrimerToolTip.SetToolTip(PowderLabel, "Powder to be used for this load.");
			m_LoadOKButtonToolTip.ShowAlways = true;
			m_LoadOKButtonToolTip.RemoveAll();
			m_LoadOKButtonToolTip.SetToolTip(CopyChargeListOKButton, "Click to copy the above charge list.");
			m_LoadCancelButtonToolTip.ShowAlways = true;
			m_LoadCancelButtonToolTip.RemoveAll();
			m_LoadCancelButtonToolTip.SetToolTip(CopyChargeListCancelButton, "Click to cancel copying the charge list.");
		}
	}

	private void UpdateButtons()
	{
		bool enabled = true;
		if (m_ChargeListView.SelectedItems.Count == 0)
		{
			enabled = false;
		}
		CopyChargeListOKButton.Enabled = enabled;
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
		this.CopyChargeListOKButton = new System.Windows.Forms.Button();
		this.CopyChargeListCancelButton = new System.Windows.Forms.Button();
		this.BulletLabel = new System.Windows.Forms.Label();
		this.PowderLabel = new System.Windows.Forms.Label();
		this.PrimerLabel = new System.Windows.Forms.Label();
		this.CaseLabel = new System.Windows.Forms.Label();
		this.MatchPrimerRadioButton = new System.Windows.Forms.RadioButton();
		this.MatchCaseRadioButton = new System.Windows.Forms.RadioButton();
		this.FiltersGroupBox = new System.Windows.Forms.GroupBox();
		this.MatchBulletRadioButton = new System.Windows.Forms.RadioButton();
		this.CaliberLabel = new System.Windows.Forms.Label();
		this.FirearmTypeLabel = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		this.FiltersGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(41, 49);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "Label";
		label.Size = new System.Drawing.Size(36, 13);
		label.TabIndex = 2;
		label.Text = "Bullet:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(32, 73);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(46, 13);
		label2.TabIndex = 4;
		label2.Text = "Powder:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(37, 98);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(39, 13);
		label3.TabIndex = 6;
		label3.Text = "Primer:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(44, 122);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(34, 13);
		label4.TabIndex = 8;
		label4.Text = "Case:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(200, 24);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label6";
		label5.Size = new System.Drawing.Size(42, 13);
		label5.TabIndex = 14;
		label5.Text = "Caliber:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(4, 24);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label1";
		label6.Size = new System.Drawing.Size(71, 13);
		label6.TabIndex = 12;
		label6.Text = "Firearm Type:";
		this.CopyChargeListOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.CopyChargeListOKButton.Location = new System.Drawing.Point(226, 353);
		this.CopyChargeListOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.CopyChargeListOKButton.Name = "CopyChargeListOKButton";
		this.CopyChargeListOKButton.Size = new System.Drawing.Size(56, 19);
		this.CopyChargeListOKButton.TabIndex = 1;
		this.CopyChargeListOKButton.Text = "OK";
		this.CopyChargeListOKButton.UseVisualStyleBackColor = true;
		this.CopyChargeListCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.CopyChargeListCancelButton.Location = new System.Drawing.Point(323, 353);
		this.CopyChargeListCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.CopyChargeListCancelButton.Name = "CopyChargeListCancelButton";
		this.CopyChargeListCancelButton.Size = new System.Drawing.Size(56, 19);
		this.CopyChargeListCancelButton.TabIndex = 2;
		this.CopyChargeListCancelButton.Text = "Cancel";
		this.CopyChargeListCancelButton.UseVisualStyleBackColor = true;
		this.BulletLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.BulletLabel.Location = new System.Drawing.Point(78, 49);
		this.BulletLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletLabel.Name = "BulletLabel";
		this.BulletLabel.Size = new System.Drawing.Size(389, 19);
		this.BulletLabel.TabIndex = 3;
		this.BulletLabel.Text = "BulletLabel";
		this.PowderLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.PowderLabel.Location = new System.Drawing.Point(78, 73);
		this.PowderLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PowderLabel.Name = "PowderLabel";
		this.PowderLabel.Size = new System.Drawing.Size(389, 19);
		this.PowderLabel.TabIndex = 5;
		this.PowderLabel.Text = "PowderLabel";
		this.PrimerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.PrimerLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.PrimerLabel.Location = new System.Drawing.Point(78, 98);
		this.PrimerLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PrimerLabel.Name = "PrimerLabel";
		this.PrimerLabel.Size = new System.Drawing.Size(389, 19);
		this.PrimerLabel.TabIndex = 7;
		this.PrimerLabel.Text = "PrimerLabel";
		this.CaseLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaseLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.CaseLabel.Location = new System.Drawing.Point(78, 122);
		this.CaseLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CaseLabel.Name = "CaseLabel";
		this.CaseLabel.Size = new System.Drawing.Size(389, 19);
		this.CaseLabel.TabIndex = 9;
		this.CaseLabel.Text = "CaseLabel";
		this.MatchPrimerRadioButton.AutoCheck = false;
		this.MatchPrimerRadioButton.AutoSize = true;
		this.MatchPrimerRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MatchPrimerRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MatchPrimerRadioButton.Location = new System.Drawing.Point(484, 98);
		this.MatchPrimerRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.MatchPrimerRadioButton.Name = "MatchPrimerRadioButton";
		this.MatchPrimerRadioButton.Size = new System.Drawing.Size(87, 17);
		this.MatchPrimerRadioButton.TabIndex = 1;
		this.MatchPrimerRadioButton.TabStop = true;
		this.MatchPrimerRadioButton.Text = "Match Primer";
		this.MatchPrimerRadioButton.UseVisualStyleBackColor = true;
		this.MatchCaseRadioButton.AutoCheck = false;
		this.MatchCaseRadioButton.AutoSize = true;
		this.MatchCaseRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MatchCaseRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MatchCaseRadioButton.Location = new System.Drawing.Point(484, 122);
		this.MatchCaseRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.MatchCaseRadioButton.Name = "MatchCaseRadioButton";
		this.MatchCaseRadioButton.Size = new System.Drawing.Size(82, 17);
		this.MatchCaseRadioButton.TabIndex = 2;
		this.MatchCaseRadioButton.TabStop = true;
		this.MatchCaseRadioButton.Text = "Match Case";
		this.MatchCaseRadioButton.UseVisualStyleBackColor = true;
		this.FiltersGroupBox.Controls.Add(this.MatchBulletRadioButton);
		this.FiltersGroupBox.Controls.Add(label5);
		this.FiltersGroupBox.Controls.Add(this.CaliberLabel);
		this.FiltersGroupBox.Controls.Add(label6);
		this.FiltersGroupBox.Controls.Add(this.FirearmTypeLabel);
		this.FiltersGroupBox.Controls.Add(label);
		this.FiltersGroupBox.Controls.Add(this.MatchCaseRadioButton);
		this.FiltersGroupBox.Controls.Add(this.BulletLabel);
		this.FiltersGroupBox.Controls.Add(this.MatchPrimerRadioButton);
		this.FiltersGroupBox.Controls.Add(label2);
		this.FiltersGroupBox.Controls.Add(this.CaseLabel);
		this.FiltersGroupBox.Controls.Add(this.PowderLabel);
		this.FiltersGroupBox.Controls.Add(label4);
		this.FiltersGroupBox.Controls.Add(label3);
		this.FiltersGroupBox.Controls.Add(this.PrimerLabel);
		this.FiltersGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FiltersGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FiltersGroupBox.Location = new System.Drawing.Point(10, 10);
		this.FiltersGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.FiltersGroupBox.Name = "FiltersGroupBox";
		this.FiltersGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.FiltersGroupBox.Size = new System.Drawing.Size(592, 153);
		this.FiltersGroupBox.TabIndex = 0;
		this.FiltersGroupBox.TabStop = false;
		this.FiltersGroupBox.Text = "Filters";
		this.MatchBulletRadioButton.AutoCheck = false;
		this.MatchBulletRadioButton.AutoSize = true;
		this.MatchBulletRadioButton.Checked = true;
		this.MatchBulletRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MatchBulletRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MatchBulletRadioButton.Location = new System.Drawing.Point(484, 47);
		this.MatchBulletRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.MatchBulletRadioButton.Name = "MatchBulletRadioButton";
		this.MatchBulletRadioButton.Size = new System.Drawing.Size(84, 17);
		this.MatchBulletRadioButton.TabIndex = 0;
		this.MatchBulletRadioButton.TabStop = true;
		this.MatchBulletRadioButton.Text = "Match Bullet";
		this.MatchBulletRadioButton.UseVisualStyleBackColor = true;
		this.CaliberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.CaliberLabel.Location = new System.Drawing.Point(247, 24);
		this.CaliberLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CaliberLabel.Name = "CaliberLabel";
		this.CaliberLabel.Size = new System.Drawing.Size(98, 19);
		this.CaliberLabel.TabIndex = 15;
		this.CaliberLabel.Text = "Caliber";
		this.FirearmTypeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeLabel.ForeColor = System.Drawing.SystemColors.WindowText;
		this.FirearmTypeLabel.Location = new System.Drawing.Point(78, 24);
		this.FirearmTypeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmTypeLabel.Name = "FirearmTypeLabel";
		this.FirearmTypeLabel.Size = new System.Drawing.Size(98, 19);
		this.FirearmTypeLabel.TabIndex = 13;
		this.FirearmTypeLabel.Text = "Firearm Type";
		base.AcceptButton = this.CopyChargeListOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.CopyChargeListCancelButton;
		base.ClientSize = new System.Drawing.Size(608, 377);
		base.ControlBox = false;
		base.Controls.Add(this.CopyChargeListCancelButton);
		base.Controls.Add(this.CopyChargeListOKButton);
		base.Controls.Add(this.FiltersGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cCopyChargeListForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Copy Charge List";
		this.FiltersGroupBox.ResumeLayout(false);
		this.FiltersGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
