using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cImportForm : Form
{
	private cRWXMLDocument m_XMLDocument;

	private IContainer components;

	private cOKButton OKButton;

	private cCancelButton FormCancelButton;

	private GroupBox groupBox1;

	private GroupBox groupBox2;

	private Label label2;

	private Label FileNameLabel;

	private GroupBox groupBox3;

	private GroupBox groupBox4;

	private GroupBox groupBox5;

	private Label label3;

	private CheckBox BatchCountCheckBox;

	private Label ChargeCountLabel;

	private CheckBox LoadCountCheckBox;

	private GroupBox groupBox6;

	private CheckBox UpdatePreferencesCheckBox;

	private CheckBox ResetPreferencesCheckBox;

	private Label PreferencesWarningLabel;

	private CheckBox DifferencesOnlyCheckBox;

	private CheckBox ImportAllCheckBox;

	private CheckBox AmmoCountCheckBox;

	private CheckBox AmmoTestCountCheckBox;

	private CheckBox BulletCaliberCountCheckBox;

	private CheckBox BulletCountCheckBox;

	private CheckBox CaliberCountCheckBox;

	private CheckBox ManufacturerCountCheckBox;

	private GroupBox groupBox7;

	private Label FileContentsLabel;

	private CheckBox ResetAllDataCheckBox;

	private CheckBox AccessoryCountCheckBox;

	private CheckBox FirearmCountCheckBox;

	private CheckBox FirearmBulletCountCheckBox;

	private CheckBox FirearmCaliberCountCheckBox;

	private CheckBox PrimerCountCheckBox;

	private CheckBox PowderCountCheckBox;

	private CheckBox CaseCountCheckBox;

	private GroupBox groupBox8;

	private Label label1;

	private CheckBox TransactionCountCheckBox;

	private CheckBox ToolCountCheckBox;

	public cImportForm(cRWXMLDocument XMLDocument)
	{
		InitializeComponent();
		m_XMLDocument = XMLDocument;
		SetClientSizeCore(FileNameLabel.Location.X + FileNameLabel.Width + 10, FormCancelButton.Location.Y + FormCancelButton.Height + 20);
		DifferencesOnlyCheckBox.Click += OnOptionClicked;
		ImportAllCheckBox.Click += OnOptionClicked;
		ResetAllDataCheckBox.Click += OnOptionClicked;
		foreach (CheckBox checkBox in new[]
		{
			AmmoCountCheckBox, AmmoTestCountCheckBox, BulletCaliberCountCheckBox, BulletCountCheckBox,
			CaliberCountCheckBox, ManufacturerCountCheckBox, AccessoryCountCheckBox, FirearmCountCheckBox,
			FirearmBulletCountCheckBox, FirearmCaliberCountCheckBox, CaseCountCheckBox, PowderCountCheckBox,
			PrimerCountCheckBox, TransactionCountCheckBox, ToolCountCheckBox, LoadCountCheckBox,
			BatchCountCheckBox, UpdatePreferencesCheckBox, ResetPreferencesCheckBox
		})
		{
			checkBox.Click += OnOptionClicked;
		}
		OKButton.DialogResult = DialogResult.None;
		OKButton.Click += OnImportClicked;
		PopulateDataFileContents();
		UpdateButtons();
	}

	private void OnOptionClicked(object sender, EventArgs args)
	{
		PopulateDataFileContents();
		UpdateButtons();
	}

	private void PopulateDataFileContents()
	{
		if (m_XMLDocument.ContainsPreferences)
		{
			ResetAllDataCheckBox.Enabled = true;
		}
		else
		{
			ResetAllDataCheckBox.Enabled = false;
			ResetAllDataCheckBox.Checked = false;
		}
		FileNameLabel.Text = Path.GetFileName(m_XMLDocument.FilePath);
		FileContentsLabel.Text = "(" + m_XMLDocument.FileDescription + ")";
		SetContentLabel(AmmoCountCheckBox, "Ammo Record", m_XMLDocument.AmmoCount, m_XMLDocument.AmmoNewCount, m_XMLDocument.AmmoUpdateCount);
		SetFileCount(AmmoTestCountCheckBox, "Ammo Test", m_XMLDocument.AmmoTestCount);
		SetContentLabel(CaliberCountCheckBox, "Caliber", m_XMLDocument.CaliberCount, m_XMLDocument.CaliberNewCount, m_XMLDocument.CaliberUpdateCount);
		SetContentLabel(ManufacturerCountCheckBox, "Manufacturer", m_XMLDocument.ManufacturerCount, m_XMLDocument.ManufacturerNewCount, m_XMLDocument.ManufacturerUpdateCount);
		SetContentLabel(BulletCountCheckBox, "Bullet", m_XMLDocument.BulletCount, m_XMLDocument.BulletNewCount, m_XMLDocument.BulletUpdateCount);
		SetContentLabel(BulletCaliberCountCheckBox, "Bullet Caliber", m_XMLDocument.BulletCaliberCount, m_XMLDocument.BulletCaliberNewCount, m_XMLDocument.BulletCaliberUpdateCount);
		SetContentLabel(CaseCountCheckBox, "Case", m_XMLDocument.CaseCount, m_XMLDocument.CaseNewCount, m_XMLDocument.CaseUpdateCount);
		SetContentLabel(PowderCountCheckBox, "Powder", m_XMLDocument.PowderCount, m_XMLDocument.PowderNewCount, m_XMLDocument.PowderUpdateCount);
		SetContentLabel(PrimerCountCheckBox, "Primer", m_XMLDocument.PrimerCount, m_XMLDocument.PrimerNewCount, m_XMLDocument.PrimerUpdateCount);
		SetContentLabel(FirearmCountCheckBox, "Firearm", m_XMLDocument.FirearmCount, m_XMLDocument.FirearmNewCount, m_XMLDocument.FirearmUpdateCount);
		SetContentLabel(FirearmCaliberCountCheckBox, "Firearm Caliber", m_XMLDocument.FirearmCaliberCount, m_XMLDocument.FirearmCaliberNewCount, m_XMLDocument.FirearmCaliberUpdateCount);
		SetContentLabel(FirearmBulletCountCheckBox, "Firearm Bullet", m_XMLDocument.FirearmBulletCount, m_XMLDocument.FirearmBulletNewCount, m_XMLDocument.FirearmBulletUpdateCount);
		SetContentLabel(AccessoryCountCheckBox, "Firearm Accessory", m_XMLDocument.AccessoryCount, m_XMLDocument.AccessoryNewCount, m_XMLDocument.AccessoryUpdateCount);
		SetContentLabel(ToolCountCheckBox, "Tool", m_XMLDocument.ToolCount, m_XMLDocument.ToolNewCount, m_XMLDocument.ToolUpdateCount);
		SetFileCount(LoadCountCheckBox, "Load", m_XMLDocument.LoadCount);
		SetFileCount(BatchCountCheckBox, "Batch", m_XMLDocument.BatchCount);
		SetFileCount(TransactionCountCheckBox, "Transaction", m_XMLDocument.TransactionCount);
		ChargeCountLabel.Text = $"{m_XMLDocument.ChargeCount:N0} Charges in File";
		label3.Text = $"{m_XMLDocument.BatchTestCount:N0} Batch Tests in File";
	}

	private void SetFileCount(CheckBox CountCheckBox, string strData, int nCount)
	{
		CountCheckBox.Text = $"{nCount:N0} {strData}{(nCount == 1 ? "" : "s")} in File";
		CountCheckBox.Enabled = nCount > 0 && !ResetAllDataCheckBox.Checked && !ImportAllCheckBox.Checked;
		if (ResetAllDataCheckBox.Checked || ImportAllCheckBox.Checked)
		{
			CountCheckBox.Checked = nCount > 0;
		}
		else if (nCount == 0)
		{
			CountCheckBox.Checked = false;
		}
	}

	private void SetContentLabel(CheckBox CountCheckBox, string strData, int nCount, int nNewCount, int nUpdateCount)
	{
		string text = strData;
		if (nNewCount != 1)
		{
			text = ((text[text.Length - 1] != 'y') ? (text + "s") : (text.Substring(0, text.Length - 1) + "ies"));
		}
		string text2 = string.Format("{0} new {1}", (nNewCount > 0) ? $"{nNewCount:N0}" : "No", text);
		if (!DifferencesOnlyCheckBox.Checked)
		{
			text2 = ((nCount <= 0) ? (text2 + " (None in File)") : (text2 + $" (out of {nCount:N0})"));
		}
		if (nUpdateCount > 0)
		{
			text2 = ((nNewCount <= 0) ? (text2 + " but there are") : (text2 + " with"));
			text = strData;
			if (nUpdateCount != 1)
			{
				text = ((text[text.Length - 1] != 'y') ? (text + "s") : (text.Substring(0, text.Length - 1) + "ies"));
			}
			text2 += string.Format(" {0:N0} update{1} to {2}existing {3}.", nUpdateCount, (nUpdateCount != 1) ? "s" : "", (nUpdateCount == 1) ? "an " : "", text);
		}
		CountCheckBox.Text = text2;
		CountCheckBox.Enabled = (nNewCount != 0 || nUpdateCount != 0) && !ResetAllDataCheckBox.Checked && !ImportAllCheckBox.Checked;
		if (ResetAllDataCheckBox.Checked || ImportAllCheckBox.Checked)
		{
			CountCheckBox.Checked = ResetAllDataCheckBox.Checked ? nCount != 0 : nNewCount != 0 || nUpdateCount != 0;
		}
		else if (nNewCount == 0 && nUpdateCount == 0)
		{
			CountCheckBox.Checked = false;
		}
	}

	private void UpdateButtons()
	{
		bool enabled = true;
		if (ResetAllDataCheckBox.Checked || ImportAllCheckBox.Checked)
		{
			AmmoCountCheckBox.Checked = m_XMLDocument.AmmoUpdateCount > 0 || m_XMLDocument.AmmoNewCount > 0;
			AmmoCountCheckBox.Enabled = false;
			AmmoTestCountCheckBox.Checked = m_XMLDocument.AmmoTestCount > 0;
			AmmoTestCountCheckBox.Enabled = false;
		}
		else
		{
			AmmoCountCheckBox.Enabled = m_XMLDocument.AmmoUpdateCount > 0 || m_XMLDocument.AmmoNewCount > 0;
			AmmoTestCountCheckBox.Enabled = m_XMLDocument.AmmoTestCount > 0;
		}
		if (ResetAllDataCheckBox.Checked || ImportAllCheckBox.Checked)
		{
			FirearmCountCheckBox.Checked = m_XMLDocument.FirearmUpdateCount > 0 || m_XMLDocument.FirearmNewCount > 0;
			FirearmCountCheckBox.Enabled = false;
			FirearmCaliberCountCheckBox.Checked = m_XMLDocument.FirearmCaliberUpdateCount > 0 || m_XMLDocument.FirearmCaliberNewCount > 0;
			FirearmCaliberCountCheckBox.Enabled = false;
			FirearmBulletCountCheckBox.Checked = m_XMLDocument.FirearmBulletUpdateCount > 0 || m_XMLDocument.FirearmBulletNewCount > 0;
			FirearmBulletCountCheckBox.Enabled = false;
		}
		else
		{
			FirearmCountCheckBox.Enabled = m_XMLDocument.FirearmCount != 0 || m_XMLDocument.FirearmUpdateCount != 0;
			FirearmCaliberCountCheckBox.Enabled = m_XMLDocument.FirearmCaliberCount != 0 || m_XMLDocument.FirearmCaliberUpdateCount != 0;
			FirearmBulletCountCheckBox.Enabled = m_XMLDocument.FirearmBulletCount != 0 || m_XMLDocument.FirearmBulletUpdateCount != 0;
		}
		if (ResetAllDataCheckBox.Checked || ImportAllCheckBox.Checked)
		{
			BulletCountCheckBox.Checked = m_XMLDocument.BulletUpdateCount > 0 || m_XMLDocument.BulletNewCount > 0;
			BulletCountCheckBox.Enabled = false;
			BulletCaliberCountCheckBox.Checked = m_XMLDocument.BulletCaliberUpdateCount > 0 || m_XMLDocument.BulletCaliberNewCount > 0;
			BulletCaliberCountCheckBox.Enabled = false;
			CaseCountCheckBox.Checked = m_XMLDocument.CaseUpdateCount > 0 || m_XMLDocument.CaseNewCount > 0;
			CaseCountCheckBox.Enabled = false;
			PowderCountCheckBox.Checked = m_XMLDocument.PowderUpdateCount > 0 || m_XMLDocument.PowderNewCount > 0;
			PowderCountCheckBox.Enabled = false;
			PrimerCountCheckBox.Checked = m_XMLDocument.PrimerUpdateCount > 0 || m_XMLDocument.PrimerNewCount > 0;
			PrimerCountCheckBox.Enabled = false;
		}
		else
		{
			BulletCountCheckBox.Enabled = m_XMLDocument.BulletCount != 0 || m_XMLDocument.BulletUpdateCount != 0;
			BulletCaliberCountCheckBox.Enabled = m_XMLDocument.BulletCaliberCount != 0 || m_XMLDocument.BulletCaliberUpdateCount != 0;
			CaseCountCheckBox.Enabled = m_XMLDocument.CaseCount != 0 || m_XMLDocument.CaseUpdateCount != 0;
			PowderCountCheckBox.Enabled = m_XMLDocument.PowderCount != 0 || m_XMLDocument.PowderUpdateCount != 0;
			PrimerCountCheckBox.Enabled = m_XMLDocument.PrimerCount != 0 || m_XMLDocument.PrimerUpdateCount != 0;
		}
		bool importAll = ResetAllDataCheckBox.Checked || ImportAllCheckBox.Checked;
		SetOptionalEnabled(ToolCountCheckBox, m_XMLDocument.ToolCount, importAll);
		SetOptionalEnabled(LoadCountCheckBox, m_XMLDocument.LoadCount, importAll);
		SetOptionalEnabled(BatchCountCheckBox, m_XMLDocument.BatchCount, importAll);
		SetOptionalEnabled(TransactionCountCheckBox, m_XMLDocument.TransactionCount, importAll);
		if (m_XMLDocument.ContainsPreferences)
		{
			PreferencesWarningLabel.Text = "Warning! This Data File Contains Preferences Options";
			PreferencesWarningLabel.ForeColor = Color.Red;
			ResetPreferencesCheckBox.Enabled = true;
			if (ResetAllDataCheckBox.Checked)
			{
				UpdatePreferencesCheckBox.Enabled = false;
				UpdatePreferencesCheckBox.Checked = false;
				ResetPreferencesCheckBox.Enabled = false;
				ResetPreferencesCheckBox.Checked = true;
				ImportAllCheckBox.Enabled = false;
				ImportAllCheckBox.Checked = false;
			}
			else if (ImportAllCheckBox.Checked)
			{
				UpdatePreferencesCheckBox.Enabled = false;
				UpdatePreferencesCheckBox.Checked = true;
				ResetPreferencesCheckBox.Enabled = false;
				ResetPreferencesCheckBox.Checked = false;
			}
			else
			{
				UpdatePreferencesCheckBox.Enabled = m_XMLDocument.ContainsPreferences;
				ResetPreferencesCheckBox.Enabled = m_XMLDocument.ContainsPreferences;
			}
		}
		else
		{
			PreferencesWarningLabel.Text = "This Data File Contains No Preferences";
			PreferencesWarningLabel.ForeColor = Color.Black;
			ResetPreferencesCheckBox.Enabled = false;
			ResetPreferencesCheckBox.Checked = false;
			UpdatePreferencesCheckBox.Enabled = false;
			UpdatePreferencesCheckBox.Checked = false;
		}
		if (!AmmoCountCheckBox.Checked && !AmmoTestCountCheckBox.Checked && !BulletCountCheckBox.Checked && !BulletCaliberCountCheckBox.Checked && !CaseCountCheckBox.Checked && !PowderCountCheckBox.Checked && !PrimerCountCheckBox.Checked && !ManufacturerCountCheckBox.Checked && !CaliberCountCheckBox.Checked && !FirearmCountCheckBox.Checked && !FirearmBulletCountCheckBox.Checked && !FirearmCaliberCountCheckBox.Checked && !AccessoryCountCheckBox.Checked && !ToolCountCheckBox.Checked && !LoadCountCheckBox.Checked && !BatchCountCheckBox.Checked && !TransactionCountCheckBox.Checked && !UpdatePreferencesCheckBox.Checked && !ResetPreferencesCheckBox.Checked)
		{
			enabled = false;
		}
		OKButton.Enabled = enabled;
	}

	private void SetOptionalEnabled(CheckBox checkBox, int count, bool importAll)
	{
		checkBox.Enabled = count > 0 && !importAll;
		if (importAll)
		{
			checkBox.Checked = count > 0;
		}
		else if (count == 0)
		{
			checkBox.Checked = false;
		}
	}

	private void OnImportClicked(object sender, EventArgs args)
	{
		cXMLImportSections sections = cXMLImportSections.None;
		if (ManufacturerCountCheckBox.Checked) sections |= cXMLImportSections.Manufacturers;
		if (CaliberCountCheckBox.Checked) sections |= cXMLImportSections.Calibers;
		if (BulletCountCheckBox.Checked) sections |= cXMLImportSections.Bullets;
		if (BulletCaliberCountCheckBox.Checked) sections |= cXMLImportSections.BulletCalibers;
		if (FirearmCountCheckBox.Checked) sections |= cXMLImportSections.Firearms;
		if (FirearmCaliberCountCheckBox.Checked) sections |= cXMLImportSections.FirearmCalibers;
		if (FirearmBulletCountCheckBox.Checked) sections |= cXMLImportSections.FirearmBullets;
		if (AccessoryCountCheckBox.Checked) sections |= cXMLImportSections.Gear;
		if (AmmoCountCheckBox.Checked) sections |= cXMLImportSections.Ammo;
		if (AmmoTestCountCheckBox.Checked) sections |= cXMLImportSections.AmmoTests;
		if (PowderCountCheckBox.Checked) sections |= cXMLImportSections.Powders;
		if (PrimerCountCheckBox.Checked) sections |= cXMLImportSections.Primers;
		if (CaseCountCheckBox.Checked) sections |= cXMLImportSections.Cases;
		if (LoadCountCheckBox.Checked) sections |= cXMLImportSections.Loads;
		if (BatchCountCheckBox.Checked) sections |= cXMLImportSections.Batches;
		if (ToolCountCheckBox.Checked) sections |= cXMLImportSections.Tools;
		if (TransactionCountCheckBox.Checked) sections |= cXMLImportSections.Transactions;
		if (UpdatePreferencesCheckBox.Checked || ResetPreferencesCheckBox.Checked || ResetAllDataCheckBox.Checked)
		{
			sections |= cXMLImportSections.Preferences;
		}
		try
		{
			if (m_XMLDocument.Import(!ResetAllDataCheckBox.Checked, false, sections, PromptLegacyApplyTax, ResetPreferencesCheckBox.Checked))
			{
				DialogResult = DialogResult.OK;
				Close();
			}
			else
			{
				DialogResult = DialogResult.Cancel;
				Close();
			}
		}
		catch (OperationCanceledException)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show($"Import could not be completed.\n\n{ex.Message}", "XML Import Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	private static bool? PromptLegacyApplyTax()
	{
		DialogResult answer = MessageBox.Show(
			"Some legacy transactions do not contain ApplyTax. Should tax be applied to those transactions?\n\nChoose Yes or No to apply that choice to every missing value, or Cancel to abort without importing.",
			"Legacy Transaction Tax",
			MessageBoxButtons.YesNoCancel,
			MessageBoxIcon.Question,
			MessageBoxDefaultButton.Button3);
		return answer switch
		{
			DialogResult.Yes => true,
			DialogResult.No => false,
			_ => null
		};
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
		this.OKButton = new CommonLib.Controls.cOKButton();
		this.FormCancelButton = new CommonLib.Controls.cCancelButton();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.AmmoTestCountCheckBox = new System.Windows.Forms.CheckBox();
		this.AmmoCountCheckBox = new System.Windows.Forms.CheckBox();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.BulletCaliberCountCheckBox = new System.Windows.Forms.CheckBox();
		this.BulletCountCheckBox = new System.Windows.Forms.CheckBox();
		this.label2 = new System.Windows.Forms.Label();
		this.FileNameLabel = new System.Windows.Forms.Label();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.CaliberCountCheckBox = new System.Windows.Forms.CheckBox();
		this.ManufacturerCountCheckBox = new System.Windows.Forms.CheckBox();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.groupBox5 = new System.Windows.Forms.GroupBox();
		this.label3 = new System.Windows.Forms.Label();
		this.BatchCountCheckBox = new System.Windows.Forms.CheckBox();
		this.ChargeCountLabel = new System.Windows.Forms.Label();
		this.LoadCountCheckBox = new System.Windows.Forms.CheckBox();
		this.groupBox6 = new System.Windows.Forms.GroupBox();
		this.UpdatePreferencesCheckBox = new System.Windows.Forms.CheckBox();
		this.ResetPreferencesCheckBox = new System.Windows.Forms.CheckBox();
		this.PreferencesWarningLabel = new System.Windows.Forms.Label();
		this.DifferencesOnlyCheckBox = new System.Windows.Forms.CheckBox();
		this.ImportAllCheckBox = new System.Windows.Forms.CheckBox();
		this.groupBox7 = new System.Windows.Forms.GroupBox();
		this.ResetAllDataCheckBox = new System.Windows.Forms.CheckBox();
		this.FileContentsLabel = new System.Windows.Forms.Label();
		this.FirearmCaliberCountCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmBulletCountCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmCountCheckBox = new System.Windows.Forms.CheckBox();
		this.AccessoryCountCheckBox = new System.Windows.Forms.CheckBox();
		this.CaseCountCheckBox = new System.Windows.Forms.CheckBox();
		this.PowderCountCheckBox = new System.Windows.Forms.CheckBox();
		this.PrimerCountCheckBox = new System.Windows.Forms.CheckBox();
		this.groupBox8 = new System.Windows.Forms.GroupBox();
		this.TransactionCountCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolCountCheckBox = new System.Windows.Forms.CheckBox();
		this.label1 = new System.Windows.Forms.Label();
		this.groupBox1.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox3.SuspendLayout();
		this.groupBox4.SuspendLayout();
		this.groupBox5.SuspendLayout();
		this.groupBox6.SuspendLayout();
		this.groupBox7.SuspendLayout();
		this.groupBox8.SuspendLayout();
		base.SuspendLayout();
		this.OKButton.ButtonType = CommonLib.Controls.cOKButton.eButtonTypes.OK;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(376, 591);
		this.OKButton.Name = "OKButton";
		this.OKButton.ShowToolTips = true;
		this.OKButton.Size = new System.Drawing.Size(75, 23);
		this.OKButton.TabIndex = 0;
		this.OKButton.Text = "Import";
		this.OKButton.ToolTip = "Click to accept changes and exit.";
		this.OKButton.UseVisualStyleBackColor = true;
		this.FormCancelButton.ButtonType = CommonLib.Controls.cCancelButton.eButtonTypes.Cancel;
		this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FormCancelButton.Location = new System.Drawing.Point(487, 591);
		this.FormCancelButton.Name = "FormCancelButton";
		this.FormCancelButton.ShowToolTips = true;
		this.FormCancelButton.Size = new System.Drawing.Size(75, 23);
		this.FormCancelButton.TabIndex = 1;
		this.FormCancelButton.Text = "Cancel";
		this.FormCancelButton.ToolTip = "Click to cancel changes and exit.";
		this.FormCancelButton.UseVisualStyleBackColor = true;
		this.groupBox1.Controls.Add(this.AmmoTestCountCheckBox);
		this.groupBox1.Controls.Add(this.AmmoCountCheckBox);
		this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox1.Location = new System.Drawing.Point(473, 290);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(455, 74);
		this.groupBox1.TabIndex = 2;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Ammunition";
		this.AmmoTestCountCheckBox.AutoSize = true;
		this.AmmoTestCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoTestCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoTestCountCheckBox.Location = new System.Drawing.Point(18, 48);
		this.AmmoTestCountCheckBox.Name = "AmmoTestCountCheckBox";
		this.AmmoTestCountCheckBox.Size = new System.Drawing.Size(328, 17);
		this.AmmoTestCountCheckBox.TabIndex = 3;
		this.AmmoTestCountCheckBox.Text = "2 new Ammo Tests (out of 167) with 39 updates to existing data.";
		this.AmmoTestCountCheckBox.UseVisualStyleBackColor = true;
		this.AmmoCountCheckBox.AutoSize = true;
		this.AmmoCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoCountCheckBox.Location = new System.Drawing.Point(6, 25);
		this.AmmoCountCheckBox.Name = "AmmoCountCheckBox";
		this.AmmoCountCheckBox.Size = new System.Drawing.Size(393, 17);
		this.AmmoCountCheckBox.TabIndex = 2;
		this.AmmoCountCheckBox.Text = "2 new Ammo Records (out of 167) with 39 updates to existing Ammo Records.";
		this.AmmoCountCheckBox.UseVisualStyleBackColor = true;
		this.groupBox2.Controls.Add(this.PrimerCountCheckBox);
		this.groupBox2.Controls.Add(this.PowderCountCheckBox);
		this.groupBox2.Controls.Add(this.CaseCountCheckBox);
		this.groupBox2.Controls.Add(this.BulletCaliberCountCheckBox);
		this.groupBox2.Controls.Add(this.BulletCountCheckBox);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(11, 258);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(455, 152);
		this.groupBox2.TabIndex = 3;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Reloading Components";
		this.BulletCaliberCountCheckBox.AutoSize = true;
		this.BulletCaliberCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletCaliberCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletCaliberCountCheckBox.Location = new System.Drawing.Point(18, 48);
		this.BulletCaliberCountCheckBox.Name = "BulletCaliberCountCheckBox";
		this.BulletCaliberCountCheckBox.Size = new System.Drawing.Size(336, 17);
		this.BulletCaliberCountCheckBox.TabIndex = 6;
		this.BulletCaliberCountCheckBox.Text = "2 new Bullet Calibers (out of 167) with 39 updates to existing data.";
		this.BulletCaliberCountCheckBox.UseVisualStyleBackColor = true;
		this.BulletCountCheckBox.AutoSize = true;
		this.BulletCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletCountCheckBox.Location = new System.Drawing.Point(6, 25);
		this.BulletCountCheckBox.Name = "BulletCountCheckBox";
		this.BulletCountCheckBox.Size = new System.Drawing.Size(301, 17);
		this.BulletCountCheckBox.TabIndex = 5;
		this.BulletCountCheckBox.Text = "2 new Bullets (out of 167) with 39 updates to existing data.";
		this.BulletCountCheckBox.UseVisualStyleBackColor = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.Desktop;
		this.label2.Location = new System.Drawing.Point(9, 9);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(919, 23);
		this.label2.TabIndex = 4;
		this.label2.Text = "Contents of";
		this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.FileNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FileNameLabel.ForeColor = System.Drawing.Color.DarkBlue;
		this.FileNameLabel.Location = new System.Drawing.Point(12, 32);
		this.FileNameLabel.Name = "FileNameLabel";
		this.FileNameLabel.Size = new System.Drawing.Size(916, 23);
		this.FileNameLabel.TabIndex = 5;
		this.FileNameLabel.Text = "FileName.xml";
		this.FileNameLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.groupBox3.Controls.Add(this.CaliberCountCheckBox);
		this.groupBox3.Controls.Add(this.ManufacturerCountCheckBox);
		this.groupBox3.Controls.Add(this.ToolCountCheckBox);
		this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox3.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox3.Location = new System.Drawing.Point(11, 162);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(455, 90);
		this.groupBox3.TabIndex = 3;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "Basic Data";
		this.CaliberCountCheckBox.AutoSize = true;
		this.CaliberCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CaliberCountCheckBox.Location = new System.Drawing.Point(6, 48);
		this.CaliberCountCheckBox.Name = "CaliberCountCheckBox";
		this.CaliberCountCheckBox.Size = new System.Drawing.Size(307, 17);
		this.CaliberCountCheckBox.TabIndex = 8;
		this.CaliberCountCheckBox.Text = "2 new Calibers (out of 167) with 39 updates to existing data.";
		this.CaliberCountCheckBox.UseVisualStyleBackColor = true;
		this.ManufacturerCountCheckBox.AutoSize = true;
		this.ManufacturerCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ManufacturerCountCheckBox.Location = new System.Drawing.Point(6, 25);
		this.ManufacturerCountCheckBox.Name = "ManufacturerCountCheckBox";
		this.ManufacturerCountCheckBox.Size = new System.Drawing.Size(338, 17);
		this.ManufacturerCountCheckBox.TabIndex = 7;
		this.ManufacturerCountCheckBox.Text = "2 new Manufacturers (out of 167) with 39 updates to existing data.";
		this.ManufacturerCountCheckBox.UseVisualStyleBackColor = true;
		this.ToolCountCheckBox.AutoSize = true;
		this.ToolCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolCountCheckBox.Location = new System.Drawing.Point(6, 71);
		this.ToolCountCheckBox.Name = "ToolCountCheckBox";
		this.ToolCountCheckBox.Size = new System.Drawing.Size(290, 17);
		this.ToolCountCheckBox.TabIndex = 12;
		this.ToolCountCheckBox.Text = "Tools in File";
		this.ToolCountCheckBox.UseVisualStyleBackColor = true;
		this.groupBox4.Controls.Add(this.AccessoryCountCheckBox);
		this.groupBox4.Controls.Add(this.FirearmCountCheckBox);
		this.groupBox4.Controls.Add(this.FirearmBulletCountCheckBox);
		this.groupBox4.Controls.Add(this.FirearmCaliberCountCheckBox);
		this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox4.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox4.Location = new System.Drawing.Point(473, 162);
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.Size = new System.Drawing.Size(455, 122);
		this.groupBox4.TabIndex = 4;
		this.groupBox4.TabStop = false;
		this.groupBox4.Text = "Firearms";
		this.groupBox5.Controls.Add(this.label3);
		this.groupBox5.Controls.Add(this.BatchCountCheckBox);
		this.groupBox5.Controls.Add(this.ChargeCountLabel);
		this.groupBox5.Controls.Add(this.LoadCountCheckBox);
		this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox5.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox5.Location = new System.Drawing.Point(12, 416);
		this.groupBox5.Name = "groupBox5";
		this.groupBox5.Size = new System.Drawing.Size(455, 120);
		this.groupBox5.TabIndex = 5;
		this.groupBox5.TabStop = false;
		this.groupBox5.Text = "My Reloading Data";
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(18, 94);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(314, 13);
		this.label3.TabIndex = 3;
		this.label3.Text = "23 new Batch Tests (out of 364) with 39 updates to existing data.";
		this.BatchCountCheckBox.AutoSize = true;
		this.BatchCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BatchCountCheckBox.Location = new System.Drawing.Point(6, 71);
		this.BatchCountCheckBox.Name = "BatchCountCheckBox";
		this.BatchCountCheckBox.Size = new System.Drawing.Size(290, 17);
		this.BatchCountCheckBox.TabIndex = 2;
		this.BatchCountCheckBox.Text = "2 Batches in File";
		this.BatchCountCheckBox.UseVisualStyleBackColor = true;
		this.ChargeCountLabel.AutoSize = true;
		this.ChargeCountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ChargeCountLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ChargeCountLabel.Location = new System.Drawing.Point(18, 48);
		this.ChargeCountLabel.Name = "ChargeCountLabel";
		this.ChargeCountLabel.Size = new System.Drawing.Size(296, 13);
		this.ChargeCountLabel.TabIndex = 1;
		this.ChargeCountLabel.Text = "23 new Charges (out of 364) with 39 updates to existing data.";
		this.LoadCountCheckBox.AutoSize = true;
		this.LoadCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadCountCheckBox.Location = new System.Drawing.Point(6, 25);
		this.LoadCountCheckBox.Name = "LoadCountCheckBox";
		this.LoadCountCheckBox.Size = new System.Drawing.Size(280, 17);
		this.LoadCountCheckBox.TabIndex = 0;
		this.LoadCountCheckBox.Text = "2 Loads in File";
		this.LoadCountCheckBox.UseVisualStyleBackColor = true;
		this.groupBox6.Controls.Add(this.UpdatePreferencesCheckBox);
		this.groupBox6.Controls.Add(this.ResetPreferencesCheckBox);
		this.groupBox6.Controls.Add(this.PreferencesWarningLabel);
		this.groupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox6.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox6.Location = new System.Drawing.Point(473, 468);
		this.groupBox6.Name = "groupBox6";
		this.groupBox6.Size = new System.Drawing.Size(455, 72);
		this.groupBox6.TabIndex = 3;
		this.groupBox6.TabStop = false;
		this.groupBox6.Text = "Preferences";
		this.UpdatePreferencesCheckBox.AutoSize = true;
		this.UpdatePreferencesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.UpdatePreferencesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.UpdatePreferencesCheckBox.Location = new System.Drawing.Point(189, 48);
		this.UpdatePreferencesCheckBox.Name = "UpdatePreferencesCheckBox";
		this.UpdatePreferencesCheckBox.Size = new System.Drawing.Size(181, 17);
		this.UpdatePreferencesCheckBox.TabIndex = 2;
		this.UpdatePreferencesCheckBox.Text = "Update my Preferences to match";
		this.UpdatePreferencesCheckBox.UseVisualStyleBackColor = true;
		this.ResetPreferencesCheckBox.AutoSize = true;
		this.ResetPreferencesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ResetPreferencesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ResetPreferencesCheckBox.Location = new System.Drawing.Point(9, 48);
		this.ResetPreferencesCheckBox.Name = "ResetPreferencesCheckBox";
		this.ResetPreferencesCheckBox.Size = new System.Drawing.Size(174, 17);
		this.ResetPreferencesCheckBox.TabIndex = 1;
		this.ResetPreferencesCheckBox.Text = "Reset my Preferences to match";
		this.ResetPreferencesCheckBox.UseVisualStyleBackColor = true;
		this.PreferencesWarningLabel.AutoSize = true;
		this.PreferencesWarningLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.PreferencesWarningLabel.ForeColor = System.Drawing.Color.Red;
		this.PreferencesWarningLabel.Location = new System.Drawing.Point(29, 25);
		this.PreferencesWarningLabel.Name = "PreferencesWarningLabel";
		this.PreferencesWarningLabel.Size = new System.Drawing.Size(304, 13);
		this.PreferencesWarningLabel.TabIndex = 0;
		this.PreferencesWarningLabel.Text = "WARNING: This Data File contains Preferences Info";
		this.DifferencesOnlyCheckBox.AutoSize = true;
		this.DifferencesOnlyCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DifferencesOnlyCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DifferencesOnlyCheckBox.Location = new System.Drawing.Point(211, 22);
		this.DifferencesOnlyCheckBox.Name = "DifferencesOnlyCheckBox";
		this.DifferencesOnlyCheckBox.Size = new System.Drawing.Size(134, 17);
		this.DifferencesOnlyCheckBox.TabIndex = 6;
		this.DifferencesOnlyCheckBox.Text = "Show Differences Only";
		this.DifferencesOnlyCheckBox.UseVisualStyleBackColor = true;
		this.ImportAllCheckBox.AutoSize = true;
		this.ImportAllCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ImportAllCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ImportAllCheckBox.Location = new System.Drawing.Point(6, 22);
		this.ImportAllCheckBox.Name = "ImportAllCheckBox";
		this.ImportAllCheckBox.Size = new System.Drawing.Size(173, 17);
		this.ImportAllCheckBox.TabIndex = 7;
		this.ImportAllCheckBox.Text = "Import All New && Updated Data";
		this.ImportAllCheckBox.UseVisualStyleBackColor = true;
		this.groupBox7.Controls.Add(this.ResetAllDataCheckBox);
		this.groupBox7.Controls.Add(this.ImportAllCheckBox);
		this.groupBox7.Controls.Add(this.DifferencesOnlyCheckBox);
		this.groupBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox7.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox7.Location = new System.Drawing.Point(287, 85);
		this.groupBox7.Name = "groupBox7";
		this.groupBox7.Size = new System.Drawing.Size(364, 71);
		this.groupBox7.TabIndex = 9;
		this.groupBox7.TabStop = false;
		this.groupBox7.Text = "Options";
		this.ResetAllDataCheckBox.AutoSize = true;
		this.ResetAllDataCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ResetAllDataCheckBox.ForeColor = System.Drawing.Color.Red;
		this.ResetAllDataCheckBox.Location = new System.Drawing.Point(55, 45);
		this.ResetAllDataCheckBox.Name = "ResetAllDataCheckBox";
		this.ResetAllDataCheckBox.Size = new System.Drawing.Size(255, 17);
		this.ResetAllDataCheckBox.TabIndex = 8;
		this.ResetAllDataCheckBox.Text = "Reset All Data Files to Match Import File";
		this.ResetAllDataCheckBox.UseVisualStyleBackColor = true;
		this.FileContentsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FileContentsLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FileContentsLabel.Location = new System.Drawing.Point(12, 59);
		this.FileContentsLabel.Name = "FileContentsLabel";
		this.FileContentsLabel.Size = new System.Drawing.Size(913, 23);
		this.FileContentsLabel.TabIndex = 10;
		this.FileContentsLabel.Text = "Reloader's WorkShop Complete Data Export";
		this.FileContentsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.FirearmCaliberCountCheckBox.AutoSize = true;
		this.FirearmCaliberCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCaliberCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCaliberCountCheckBox.Location = new System.Drawing.Point(18, 48);
		this.FirearmCaliberCountCheckBox.Name = "FirearmCaliberCountCheckBox";
		this.FirearmCaliberCountCheckBox.Size = new System.Drawing.Size(397, 17);
		this.FirearmCaliberCountCheckBox.TabIndex = 8;
		this.FirearmCaliberCountCheckBox.Text = "2 new Firearm Calibers (out of 167) with 39 updates to existing Firearm Calibers.";
		this.FirearmCaliberCountCheckBox.UseVisualStyleBackColor = true;
		this.FirearmBulletCountCheckBox.AutoSize = true;
		this.FirearmBulletCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmBulletCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmBulletCountCheckBox.Location = new System.Drawing.Point(18, 71);
		this.FirearmBulletCountCheckBox.Name = "FirearmBulletCountCheckBox";
		this.FirearmBulletCountCheckBox.Size = new System.Drawing.Size(434, 17);
		this.FirearmBulletCountCheckBox.TabIndex = 9;
		this.FirearmBulletCountCheckBox.Text = "No new Firearm Bullets (out of 167) but there are 39 updates to existing Firearm Bullets.";
		this.FirearmBulletCountCheckBox.UseVisualStyleBackColor = true;
		this.FirearmCountCheckBox.AutoSize = true;
		this.FirearmCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCountCheckBox.Location = new System.Drawing.Point(6, 25);
		this.FirearmCountCheckBox.Name = "FirearmCountCheckBox";
		this.FirearmCountCheckBox.Size = new System.Drawing.Size(327, 17);
		this.FirearmCountCheckBox.TabIndex = 10;
		this.FirearmCountCheckBox.Text = "2 new Firearms (out of 167) with 39 updates to existing Firearms.";
		this.FirearmCountCheckBox.UseVisualStyleBackColor = true;
		this.AccessoryCountCheckBox.AutoSize = true;
		this.AccessoryCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AccessoryCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AccessoryCountCheckBox.Location = new System.Drawing.Point(6, 94);
		this.AccessoryCountCheckBox.Name = "AccessoryCountCheckBox";
		this.AccessoryCountCheckBox.Size = new System.Drawing.Size(412, 17);
		this.AccessoryCountCheckBox.TabIndex = 11;
		this.AccessoryCountCheckBox.Text = "No new Accessories (out of 167) but there are 39 updates to existing Accessories.";
		this.AccessoryCountCheckBox.UseVisualStyleBackColor = true;
		this.CaseCountCheckBox.AutoSize = true;
		this.CaseCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaseCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CaseCountCheckBox.Location = new System.Drawing.Point(6, 71);
		this.CaseCountCheckBox.Name = "CaseCountCheckBox";
		this.CaseCountCheckBox.Size = new System.Drawing.Size(307, 17);
		this.CaseCountCheckBox.TabIndex = 7;
		this.CaseCountCheckBox.Text = "2 new Cases (out of 167) with 39 updates to existing Cases.";
		this.CaseCountCheckBox.UseVisualStyleBackColor = true;
		this.PowderCountCheckBox.AutoSize = true;
		this.PowderCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderCountCheckBox.Location = new System.Drawing.Point(6, 94);
		this.PowderCountCheckBox.Name = "PowderCountCheckBox";
		this.PowderCountCheckBox.Size = new System.Drawing.Size(331, 17);
		this.PowderCountCheckBox.TabIndex = 8;
		this.PowderCountCheckBox.Text = "2 new Powders (out of 167) with 39 updates to existing Powders.";
		this.PowderCountCheckBox.UseVisualStyleBackColor = true;
		this.PrimerCountCheckBox.AutoSize = true;
		this.PrimerCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PrimerCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PrimerCountCheckBox.Location = new System.Drawing.Point(6, 117);
		this.PrimerCountCheckBox.Name = "PrimerCountCheckBox";
		this.PrimerCountCheckBox.Size = new System.Drawing.Size(317, 17);
		this.PrimerCountCheckBox.TabIndex = 9;
		this.PrimerCountCheckBox.Text = "2 new Primers (out of 167) with 39 updates to existing Primers.";
		this.PrimerCountCheckBox.UseVisualStyleBackColor = true;
		this.groupBox8.Controls.Add(this.label1);
		this.groupBox8.Controls.Add(this.TransactionCountCheckBox);
		this.groupBox8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox8.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox8.Location = new System.Drawing.Point(472, 370);
		this.groupBox8.Name = "groupBox8";
		this.groupBox8.Size = new System.Drawing.Size(455, 76);
		this.groupBox8.TabIndex = 4;
		this.groupBox8.TabStop = false;
		this.groupBox8.Text = "Inventory";
		this.TransactionCountCheckBox.AutoSize = true;
		this.TransactionCountCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TransactionCountCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TransactionCountCheckBox.Location = new System.Drawing.Point(18, 48);
		this.TransactionCountCheckBox.Name = "TransactionCountCheckBox";
		this.TransactionCountCheckBox.Size = new System.Drawing.Size(420, 17);
		this.TransactionCountCheckBox.TabIndex = 3;
		this.TransactionCountCheckBox.Text = "No new Transactions (out of 167) but there are 39 updates to existing Transactions.";
		this.TransactionCountCheckBox.UseVisualStyleBackColor = true;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.Color.Red;
		this.label1.Location = new System.Drawing.Point(6, 25);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(420, 13);
		this.label1.TabIndex = 4;
		this.label1.Text = "WARNING: This File contains Activity but you have Tracking turned OFF";
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.FormCancelButton;
		base.ClientSize = new System.Drawing.Size(938, 639);
		base.ControlBox = false;
		base.Controls.Add(this.groupBox8);
		base.Controls.Add(this.FileContentsLabel);
		base.Controls.Add(this.groupBox7);
		base.Controls.Add(this.groupBox6);
		base.Controls.Add(this.groupBox5);
		base.Controls.Add(this.groupBox4);
		base.Controls.Add(this.groupBox3);
		base.Controls.Add(this.FileNameLabel);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.FormCancelButton);
		base.Controls.Add(this.OKButton);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cImportForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Import File Data Summary";
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		this.groupBox5.ResumeLayout(false);
		this.groupBox5.PerformLayout();
		this.groupBox6.ResumeLayout(false);
		this.groupBox6.PerformLayout();
		this.groupBox7.ResumeLayout(false);
		this.groupBox7.PerformLayout();
		this.groupBox8.ResumeLayout(false);
		this.groupBox8.PerformLayout();
		base.ResumeLayout(false);
	}
}
