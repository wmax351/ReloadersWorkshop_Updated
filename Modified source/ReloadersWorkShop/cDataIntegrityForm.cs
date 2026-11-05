using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cDataIntegrityForm : Form
{
	private cDataFiles m_DataFiles;

	private cDataIntegrity m_DataIntegrity;

	private IContainer components;

	private Button OKButton;

	private GroupBox SummaryGroupBox;

	private cTextBox SummaryTextBox;

	public cDataIntegrityForm(cDataFiles DataFiles)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_DataIntegrity = new cDataIntegrity(m_DataFiles);
		PopulateSummaryTextBox();
		SetClientSizeCore(SummaryGroupBox.Location.X + SummaryGroupBox.Width + 12, OKButton.Location.Y + OKButton.Height + 20);
	}

	private void AppendSummaryText(string strItem, int nNumItems, int nNumBadItems, int nIndentLevel = 0)
	{
		string text = "";
		for (int i = 0; i < nIndentLevel; i++)
		{
			text += "    ";
		}
		text += "{0:N0} {1}{2} - {3} issue{4}\r\n";
		SummaryTextBox.AppendText(string.Format(text, nNumItems, strItem, (nNumItems != 1) ? "s" : "", (nNumBadItems == 0) ? "No" : (nNumBadItems + " minor"), (nNumBadItems != 1) ? "s" : ""));
	}

	public void PopulateSummaryTextBox()
	{
		AppendSummaryText("Manufacturer", m_DataIntegrity.NumManufacturers, m_DataIntegrity.NumBadManufacturers);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Caliber", m_DataIntegrity.NumCalibers, m_DataIntegrity.NumBadCalibers);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Firearm", m_DataIntegrity.NumFirearms, m_DataIntegrity.NumBadFirearms);
		AppendSummaryText("Usable Cartridge Record", m_DataIntegrity.NumFirearmCalibers, m_DataIntegrity.NumBadFirearmCalibers, 1);
		AppendSummaryText("Bullet Specific Record", m_DataIntegrity.NumFirearmBullets, m_DataIntegrity.NumBadFirearmBullets, 1);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Ammo Record", m_DataIntegrity.NumAmmo, m_DataIntegrity.NumBadAmmo);
		AppendSummaryText("Ammo Test", m_DataIntegrity.NumAmmoTests, m_DataIntegrity.NumBadAmmoTests, 1);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Bullet", m_DataIntegrity.NumBullets, m_DataIntegrity.NumBadBullets);
		AppendSummaryText("Cartridge Specific Data Record", m_DataIntegrity.NumBulletCalibers, m_DataIntegrity.NumBadBulletCalibers, 1);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Case", m_DataIntegrity.NumCases, m_DataIntegrity.NumBadCases);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Powder", m_DataIntegrity.NumPowders, m_DataIntegrity.NumBadPowders);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Primer", m_DataIntegrity.NumPrimers, m_DataIntegrity.NumBadPrimers);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Load", m_DataIntegrity.NumLoads, m_DataIntegrity.NumBadLoads);
		AppendSummaryText("Charge", m_DataIntegrity.NumCharges, m_DataIntegrity.NumBadCharges, 1);
		AppendSummaryText("Charge Test", m_DataIntegrity.NumChargeTests, m_DataIntegrity.NumBadChargeTests, 1);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Batch" + ((m_DataIntegrity.NumBatches != 1) ? "e" : ""), m_DataIntegrity.NumBatches, m_DataIntegrity.NumBadBatches);
		AppendSummaryText("Batch Test", m_DataIntegrity.NumBatchTests, m_DataIntegrity.NumBadBatchTests, 1);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Test Shot", m_DataIntegrity.NumTestShots, m_DataIntegrity.NumBadTestShots);
		SummaryTextBox.AppendText("\r\n");
		AppendSummaryText("Inventory Transaction", m_DataIntegrity.NumTransactions, m_DataIntegrity.NumBadTransactions);
		SummaryTextBox.AppendText("\r\n");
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
		this.OKButton = new System.Windows.Forms.Button();
		this.SummaryGroupBox = new System.Windows.Forms.GroupBox();
		this.SummaryTextBox = new CommonLib.Controls.cTextBox();
		this.SummaryGroupBox.SuspendLayout();
		base.SuspendLayout();
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.OKButton.Location = new System.Drawing.Point(226, 455);
		this.OKButton.Name = "OKButton";
		this.OKButton.Size = new System.Drawing.Size(75, 23);
		this.OKButton.TabIndex = 0;
		this.OKButton.Text = "OK";
		this.OKButton.UseVisualStyleBackColor = true;
		this.SummaryGroupBox.Controls.Add(this.SummaryTextBox);
		this.SummaryGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.SummaryGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.SummaryGroupBox.Location = new System.Drawing.Point(12, 12);
		this.SummaryGroupBox.Name = "SummaryGroupBox";
		this.SummaryGroupBox.Size = new System.Drawing.Size(502, 423);
		this.SummaryGroupBox.TabIndex = 1;
		this.SummaryGroupBox.TabStop = false;
		this.SummaryGroupBox.Text = "Summary";
		this.SummaryTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.SummaryTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SummaryTextBox.Location = new System.Drawing.Point(6, 21);
		this.SummaryTextBox.Multiline = true;
		this.SummaryTextBox.Name = "SummaryTextBox";
		this.SummaryTextBox.ReadOnly = true;
		this.SummaryTextBox.Required = false;
		this.SummaryTextBox.Size = new System.Drawing.Size(490, 396);
		this.SummaryTextBox.TabIndex = 0;
		this.SummaryTextBox.ToolTip = "";
		this.SummaryTextBox.ValidChars = "";
		this.SummaryTextBox.Value = "";
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.OKButton;
		base.ClientSize = new System.Drawing.Size(526, 512);
		base.ControlBox = false;
		base.Controls.Add(this.SummaryGroupBox);
		base.Controls.Add(this.OKButton);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cDataIntegrityForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Data Integrity Test Results";
		this.SummaryGroupBox.ResumeLayout(false);
		this.SummaryGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
