using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cExportForm : Form
{
	private cDataFiles m_DataFiles;

	private string m_strFilePath;

	private bool m_fDev;

	private IContainer components;

	private ComboBox FileTypeCombo;

	private Label label1;

	private Label label2;

	private cTextBox FileNameTextBox;

	private GroupBox ExportFileGroupBox;

	private GroupBox groupBox2;

	private CheckBox ManufacturersCheckBox;

	private CheckBox AmmoCheckBox;

	private CheckBox BatchesCheckBox;

	private CheckBox LoadsCheckBox;

	private CheckBox PowdersCheckBox;

	private CheckBox PrimersCheckBox;

	private CheckBox CasesCheckBox;

	private CheckBox BulletsCheckBox;

	private CheckBox FirearmsCheckBox;

	private CheckBox CalibersCheckBox;

	private Label FileNameLabel;

	private Button CancelFormButton;

	private Button BrowseButton;

	private CheckBox PartsCheckBox;

	private CheckBox ToolsCheckBox;

	private CheckBox FullDataDumpCheckBox;

	private Label XMLPreferencesLabel;

	private cButton ExportButton;

	private CheckBox DatabaseUpdateCheckBox;

	private string ExportFilter
	{
		get
		{
			if (FileTypeCombo.SelectedIndex == 1)
			{
				return "XML Files (*.xml)|*.xml";
			}
			FileTypeCombo.SelectedIndex = 0;
			return "Comma Delimited Text Files (*.csv)|*.csv";
		}
	}

	public cExportForm(cDataFiles DataFiles, bool fDev = false)
	{
		InitializeComponent();
		m_strFilePath = Path.Combine(DataFiles.GetDataPath(), "Exported Data", "RWData.csv");
		if (!Directory.Exists(Path.GetDirectoryName(m_strFilePath)))
		{
			Directory.CreateDirectory(Path.GetDirectoryName(m_strFilePath));
		}
		m_DataFiles = DataFiles;
		m_fDev = fDev;
		SetClientSizeCore(ExportFileGroupBox.Location.X + ExportFileGroupBox.Width + 10, CancelFormButton.Location.Y + CancelFormButton.Height + 20);
		if (!m_fDev)
		{
			DatabaseUpdateCheckBox.Visible = false;
			DatabaseUpdateCheckBox.Enabled = false;
			DatabaseUpdateCheckBox.Checked = false;
		}
		BrowseButton.Click += OnBrowseClicked;
		ExportButton.Click += OnExportClicked;
		FullDataDumpCheckBox.Click += OnFilterClicked;
		DatabaseUpdateCheckBox.Click += OnFilterClicked;
		LoadsCheckBox.Click += OnFilterClicked;
		BatchesCheckBox.Click += OnFilterClicked;
		ManufacturersCheckBox.Click += OnFilterClicked;
		CalibersCheckBox.Click += OnFilterClicked;
		FirearmsCheckBox.Click += OnFilterClicked;
		PartsCheckBox.Click += OnFilterClicked;
		ToolsCheckBox.Click += OnFilterClicked;
		BulletsCheckBox.Click += OnFilterClicked;
		CasesCheckBox.Click += OnFilterClicked;
		PowdersCheckBox.Click += OnFilterClicked;
		PrimersCheckBox.Click += OnFilterClicked;
		AmmoCheckBox.Click += OnFilterClicked;
		FileTypeCombo.SelectedIndexChanged += OnFileTypeSelected;
		FileTypeCombo.SelectedIndex = 0;
		SetFileName();
		UpdateButtons();
	}

	public void Export()
	{
		bool flag = false;
		switch ((cDataFiles.eExportType)FileTypeCombo.SelectedIndex)
		{
		case cDataFiles.eExportType.CSV:
		{
			StreamWriter streamWriter = null;
			try
			{
				streamWriter = new StreamWriter(m_strFilePath);
			}
			catch
			{
				MessageBox.Show("Unable to open export file!  Make sure  you have the appropriate permissions for the destination folder.", "CSV Export Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (streamWriter != null)
			{
				flag = ExportCSV(streamWriter);
				streamWriter.Close();
			}
			break;
		}
		case cDataFiles.eExportType.XML:
		{
			XmlDocument xmlDocument = ExportXML();
			if (xmlDocument != null)
			{
				try
				{
					XmlTextWriter xmlTextWriter = new XmlTextWriter(m_strFilePath, Encoding.ASCII);
					xmlTextWriter.Formatting = Formatting.Indented;
					xmlTextWriter.Indentation = 4;
					xmlTextWriter.IndentChar = '\t';
					xmlDocument.PreserveWhitespace = true;
					xmlDocument.Save(xmlTextWriter);
					xmlTextWriter.Close();
					flag = true;
				}
				catch
				{
					MessageBox.Show("Unable to export XML file!  Make sure  you have the appropriate permissions for the destination folder.", "XML Export Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
			}
			break;
		}
		}
		if (flag)
		{
			MessageBox.Show("Data Exported Successfully!", "Export Status", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	public bool ExportCSV(StreamWriter Writer)
	{
		bool result = true;
		try
		{
			if (Writer != null)
			{
				Writer.WriteLine($"{Application.ProductName} Data File Export");
				Writer.WriteLine();
				if (ManufacturersCheckBox.Checked)
				{
					m_DataFiles.ManufacturerList.Export(Writer);
				}
				if (CalibersCheckBox.Checked)
				{
					m_DataFiles.CaliberList.Export(Writer);
				}
				if (FirearmsCheckBox.Checked)
				{
					m_DataFiles.FirearmList.Export(Writer);
				}
				if (AmmoCheckBox.Checked)
				{
					m_DataFiles.AmmoList.Export(Writer);
				}
				if (BulletsCheckBox.Checked)
				{
					m_DataFiles.BulletList.Export(Writer);
				}
				if (PowdersCheckBox.Checked)
				{
					m_DataFiles.PowderList.Export(Writer);
				}
				if (PrimersCheckBox.Checked)
				{
					m_DataFiles.PrimerList.Export(Writer);
				}
				if (CasesCheckBox.Checked)
				{
					m_DataFiles.CaseList.Export(Writer);
				}
				if (LoadsCheckBox.Checked)
				{
					m_DataFiles.LoadList.Export(Writer);
				}
				if (BatchesCheckBox.Checked)
				{
					m_DataFiles.BatchList.Export(Writer);
				}
			}
		}
		catch
		{
			MessageBox.Show("Unable to export data!  Make sure  you have the appropriate permissions for the destination folder.", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			result = false;
		}
		return result;
	}

	public cRWXMLDocument ExportXML()
	{
		cRWXMLDocument cRWXMLDocument2 = new cRWXMLDocument(m_DataFiles);
		cRWXMLDocument2.FullDataDump = FullDataDumpCheckBox.Checked;
		cRWXMLDocument2.IncludeAmmo = AmmoCheckBox.Checked;
		cRWXMLDocument2.IncludeBatches = BatchesCheckBox.Checked;
		cRWXMLDocument2.IncludeBullets = BulletsCheckBox.Checked;
		cRWXMLDocument2.IncludeCalibers = CalibersCheckBox.Checked;
		cRWXMLDocument2.IncludeCases = CasesCheckBox.Checked;
		cRWXMLDocument2.IncludeFirearms = FirearmsCheckBox.Checked;
		cRWXMLDocument2.IncludeLoads = LoadsCheckBox.Checked;
		cRWXMLDocument2.IncludeManufacturers = ManufacturersCheckBox.Checked;
		cRWXMLDocument2.IncludePowders = PowdersCheckBox.Checked;
		cRWXMLDocument2.IncludePrimers = PrimersCheckBox.Checked;
		cRWXMLDocument2.IncludeParts = PartsCheckBox.Checked;
		cRWXMLDocument2.IncludeTools = ToolsCheckBox.Checked;
		cRWXMLDocument2.Export(FullDataDumpCheckBox.Checked, DatabaseUpdateCheckBox.Checked);
		return cRWXMLDocument2;
	}

	private void OnBrowseClicked(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Title = $"Export {Application.ProductName} Data Files";
		saveFileDialog.AddExtension = true;
		saveFileDialog.DefaultExt = Path.GetExtension(m_strFilePath);
		saveFileDialog.InitialDirectory = Path.GetDirectoryName(m_strFilePath);
		saveFileDialog.Filter = ExportFilter;
		saveFileDialog.OverwritePrompt = true;
		saveFileDialog.FileName = Path.GetFileName(m_strFilePath);
		if (saveFileDialog.ShowDialog() != DialogResult.Cancel)
		{
			m_strFilePath = saveFileDialog.FileName;
			FileNameTextBox.Value = m_strFilePath;
			FileNameLabel.Text = Path.GetFileName(m_strFilePath);
			UpdateButtons();
		}
	}

	private void OnExportClicked(object sender, EventArgs e)
	{
		Export();
		UpdateButtons();
	}

	private void OnFileTypeSelected(object sender, EventArgs e)
	{
		switch ((cDataFiles.eExportType)FileTypeCombo.SelectedIndex)
		{
		case cDataFiles.eExportType.CSV:
			m_strFilePath = Path.ChangeExtension(m_strFilePath, "csv");
			break;
		case cDataFiles.eExportType.XML:
			m_strFilePath = Path.ChangeExtension(m_strFilePath, "xml");
			break;
		}
		SetFileName();
		UpdateButtons();
	}

	private void OnFilterClicked(object sender, EventArgs e)
	{
		UpdateButtons();
	}

	private void SetFileName()
	{
		FileNameLabel.Text = Path.GetFileName(m_strFilePath);
		FileNameTextBox.Value = m_strFilePath;
	}

	private void UpdateButtons()
	{
		bool flag = true;
		if (FileTypeCombo.SelectedIndex < 0)
		{
			flag = false;
		}
		XMLPreferencesLabel.Visible = FileTypeCombo.SelectedIndex == 1;
		FullDataDumpCheckBox.Checked = FileTypeCombo.SelectedIndex == 1 && FullDataDumpCheckBox.Checked;
		FullDataDumpCheckBox.Enabled = FileTypeCombo.SelectedIndex == 1;
		if (FullDataDumpCheckBox.Checked)
		{
			ManufacturersCheckBox.Checked = true;
			CalibersCheckBox.Checked = true;
			FirearmsCheckBox.Checked = true;
			PartsCheckBox.Checked = true;
			ToolsCheckBox.Checked = true;
			BulletsCheckBox.Checked = true;
			CasesCheckBox.Checked = true;
			PrimersCheckBox.Checked = true;
			PowdersCheckBox.Checked = true;
			AmmoCheckBox.Checked = true;
			LoadsCheckBox.Checked = true;
			BatchesCheckBox.Checked = true;
			ManufacturersCheckBox.Enabled = false;
			CalibersCheckBox.Enabled = false;
			FirearmsCheckBox.Enabled = false;
			PartsCheckBox.Enabled = false;
			ToolsCheckBox.Enabled = false;
			BulletsCheckBox.Enabled = false;
			CasesCheckBox.Enabled = false;
			PrimersCheckBox.Enabled = false;
			PowdersCheckBox.Enabled = false;
			AmmoCheckBox.Enabled = false;
			LoadsCheckBox.Enabled = false;
			BatchesCheckBox.Enabled = false;
			DatabaseUpdateCheckBox.Enabled = false;
			DatabaseUpdateCheckBox.Checked = false;
		}
		else if (m_fDev && DatabaseUpdateCheckBox.Checked)
		{
			ManufacturersCheckBox.Checked = true;
			CalibersCheckBox.Checked = true;
			FirearmsCheckBox.Checked = false;
			PartsCheckBox.Checked = false;
			ToolsCheckBox.Checked = false;
			BulletsCheckBox.Checked = true;
			CasesCheckBox.Checked = true;
			PrimersCheckBox.Checked = true;
			PowdersCheckBox.Checked = true;
			AmmoCheckBox.Checked = false;
			LoadsCheckBox.Checked = false;
			BatchesCheckBox.Checked = false;
			ManufacturersCheckBox.Enabled = false;
			CalibersCheckBox.Enabled = false;
			FirearmsCheckBox.Enabled = false;
			PartsCheckBox.Enabled = false;
			ToolsCheckBox.Enabled = false;
			BulletsCheckBox.Enabled = false;
			CasesCheckBox.Enabled = false;
			PrimersCheckBox.Enabled = false;
			PowdersCheckBox.Enabled = false;
			AmmoCheckBox.Enabled = false;
			LoadsCheckBox.Enabled = false;
			BatchesCheckBox.Enabled = false;
			FullDataDumpCheckBox.Enabled = false;
			FullDataDumpCheckBox.Checked = false;
		}
		else
		{
			ManufacturersCheckBox.Enabled = true;
			CalibersCheckBox.Enabled = true;
			FirearmsCheckBox.Enabled = true;
			PartsCheckBox.Enabled = true;
			ToolsCheckBox.Enabled = FileTypeCombo.SelectedIndex == 1;
			BulletsCheckBox.Enabled = true;
			CasesCheckBox.Enabled = true;
			PrimersCheckBox.Enabled = true;
			PowdersCheckBox.Enabled = true;
			AmmoCheckBox.Enabled = true;
			LoadsCheckBox.Enabled = true;
			BatchesCheckBox.Enabled = true;
			FullDataDumpCheckBox.Enabled = true;
			DatabaseUpdateCheckBox.Enabled = true;
		}
		if (flag && (FileNameTextBox.Value.Length == 0 || !Directory.Exists(Path.GetDirectoryName(m_strFilePath))))
		{
			flag = false;
		}
		if (!ManufacturersCheckBox.Checked && !CalibersCheckBox.Checked && !FirearmsCheckBox.Checked && !AmmoCheckBox.Checked && !BulletsCheckBox.Checked && !CasesCheckBox.Checked && !PowdersCheckBox.Checked && !PrimersCheckBox.Checked && !LoadsCheckBox.Checked && !BatchesCheckBox.Checked && !PartsCheckBox.Checked && (FileTypeCombo.SelectedIndex != 1 || !ToolsCheckBox.Checked))
		{
			flag = false;
		}
		ExportButton.Enabled = flag;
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
		this.FileTypeCombo = new System.Windows.Forms.ComboBox();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.FileNameTextBox = new CommonLib.Controls.cTextBox();
		this.ExportFileGroupBox = new System.Windows.Forms.GroupBox();
		this.BrowseButton = new System.Windows.Forms.Button();
		this.FileNameLabel = new System.Windows.Forms.Label();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.XMLPreferencesLabel = new System.Windows.Forms.Label();
		this.FullDataDumpCheckBox = new System.Windows.Forms.CheckBox();
		this.PartsCheckBox = new System.Windows.Forms.CheckBox();
		this.ToolsCheckBox = new System.Windows.Forms.CheckBox();
		this.AmmoCheckBox = new System.Windows.Forms.CheckBox();
		this.BatchesCheckBox = new System.Windows.Forms.CheckBox();
		this.LoadsCheckBox = new System.Windows.Forms.CheckBox();
		this.PowdersCheckBox = new System.Windows.Forms.CheckBox();
		this.PrimersCheckBox = new System.Windows.Forms.CheckBox();
		this.CasesCheckBox = new System.Windows.Forms.CheckBox();
		this.BulletsCheckBox = new System.Windows.Forms.CheckBox();
		this.FirearmsCheckBox = new System.Windows.Forms.CheckBox();
		this.CalibersCheckBox = new System.Windows.Forms.CheckBox();
		this.ManufacturersCheckBox = new System.Windows.Forms.CheckBox();
		this.CancelFormButton = new System.Windows.Forms.Button();
		this.ExportButton = new CommonLib.Controls.cButton();
		this.DatabaseUpdateCheckBox = new System.Windows.Forms.CheckBox();
		this.ExportFileGroupBox.SuspendLayout();
		this.groupBox2.SuspendLayout();
		base.SuspendLayout();
		this.FileTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FileTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FileTypeCombo.FormattingEnabled = true;
		this.FileTypeCombo.Items.AddRange(new object[2] { "Comma Delimited Text File (*.csv)", "XML File (*.xml)" });
		this.FileTypeCombo.Location = new System.Drawing.Point(78, 19);
		this.FileTypeCombo.Name = "FileTypeCombo";
		this.FileTypeCombo.Size = new System.Drawing.Size(193, 21);
		this.FileTypeCombo.TabIndex = 0;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(19, 24);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(53, 13);
		this.label1.TabIndex = 1;
		this.label1.Text = "File Type:";
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(21, 51);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(51, 13);
		this.label2.TabIndex = 2;
		this.label2.Text = "File Path:";
		this.FileNameTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.FileNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FileNameTextBox.Location = new System.Drawing.Point(78, 46);
		this.FileNameTextBox.Name = "FileNameTextBox";
		this.FileNameTextBox.ReadOnly = true;
		this.FileNameTextBox.Required = false;
		this.FileNameTextBox.Size = new System.Drawing.Size(402, 20);
		this.FileNameTextBox.TabIndex = 3;
		this.FileNameTextBox.ToolTip = "";
		this.FileNameTextBox.ValidChars = "";
		this.FileNameTextBox.Value = "";
		this.ExportFileGroupBox.Controls.Add(this.BrowseButton);
		this.ExportFileGroupBox.Controls.Add(this.FileNameLabel);
		this.ExportFileGroupBox.Controls.Add(this.FileTypeCombo);
		this.ExportFileGroupBox.Controls.Add(this.FileNameTextBox);
		this.ExportFileGroupBox.Controls.Add(this.label1);
		this.ExportFileGroupBox.Controls.Add(this.label2);
		this.ExportFileGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ExportFileGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.ExportFileGroupBox.Location = new System.Drawing.Point(12, 12);
		this.ExportFileGroupBox.Name = "ExportFileGroupBox";
		this.ExportFileGroupBox.Size = new System.Drawing.Size(529, 85);
		this.ExportFileGroupBox.TabIndex = 4;
		this.ExportFileGroupBox.TabStop = false;
		this.ExportFileGroupBox.Text = "Export File";
		this.BrowseButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BrowseButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BrowseButton.Location = new System.Drawing.Point(486, 46);
		this.BrowseButton.Name = "BrowseButton";
		this.BrowseButton.Size = new System.Drawing.Size(37, 23);
		this.BrowseButton.TabIndex = 13;
		this.BrowseButton.Text = "...";
		this.BrowseButton.UseVisualStyleBackColor = true;
		this.FileNameLabel.AutoSize = true;
		this.FileNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FileNameLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FileNameLabel.Location = new System.Drawing.Point(290, 22);
		this.FileNameLabel.Name = "FileNameLabel";
		this.FileNameLabel.Size = new System.Drawing.Size(82, 15);
		this.FileNameLabel.TabIndex = 4;
		this.FileNameLabel.Text = "filename.txt";
		this.groupBox2.Controls.Add(this.DatabaseUpdateCheckBox);
		this.groupBox2.Controls.Add(this.XMLPreferencesLabel);
		this.groupBox2.Controls.Add(this.FullDataDumpCheckBox);
		this.groupBox2.Controls.Add(this.PartsCheckBox);
		this.groupBox2.Controls.Add(this.ToolsCheckBox);
		this.groupBox2.Controls.Add(this.AmmoCheckBox);
		this.groupBox2.Controls.Add(this.BatchesCheckBox);
		this.groupBox2.Controls.Add(this.LoadsCheckBox);
		this.groupBox2.Controls.Add(this.PowdersCheckBox);
		this.groupBox2.Controls.Add(this.PrimersCheckBox);
		this.groupBox2.Controls.Add(this.CasesCheckBox);
		this.groupBox2.Controls.Add(this.BulletsCheckBox);
		this.groupBox2.Controls.Add(this.FirearmsCheckBox);
		this.groupBox2.Controls.Add(this.CalibersCheckBox);
		this.groupBox2.Controls.Add(this.ManufacturersCheckBox);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(12, 103);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(529, 137);
		this.groupBox2.TabIndex = 5;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Filters";
		this.XMLPreferencesLabel.AutoSize = true;
		this.XMLPreferencesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.XMLPreferencesLabel.ForeColor = System.Drawing.Color.Blue;
		this.XMLPreferencesLabel.Location = new System.Drawing.Point(26, 65);
		this.XMLPreferencesLabel.Name = "XMLPreferencesLabel";
		this.XMLPreferencesLabel.Size = new System.Drawing.Size(162, 13);
		this.XMLPreferencesLabel.TabIndex = 14;
		this.XMLPreferencesLabel.Text = "Includes Preferences (XML Only)";
		this.FullDataDumpCheckBox.AutoSize = true;
		this.FullDataDumpCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FullDataDumpCheckBox.ForeColor = System.Drawing.Color.Blue;
		this.FullDataDumpCheckBox.Location = new System.Drawing.Point(10, 42);
		this.FullDataDumpCheckBox.Name = "FullDataDumpCheckBox";
		this.FullDataDumpCheckBox.Size = new System.Drawing.Size(178, 20);
		this.FullDataDumpCheckBox.TabIndex = 13;
		this.FullDataDumpCheckBox.Text = "Complete Data Export";
		this.FullDataDumpCheckBox.UseVisualStyleBackColor = true;
		this.PartsCheckBox.AutoSize = true;
		this.PartsCheckBox.Checked = true;
		this.PartsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.PartsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PartsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PartsCheckBox.Location = new System.Drawing.Point(219, 90);
		this.PartsCheckBox.Name = "PartsCheckBox";
		this.PartsCheckBox.Size = new System.Drawing.Size(119, 17);
		this.PartsCheckBox.TabIndex = 12;
		this.PartsCheckBox.Text = "Parts && Accessories";
		this.PartsCheckBox.UseVisualStyleBackColor = true;
		this.ToolsCheckBox.AutoSize = true;
		this.ToolsCheckBox.Checked = true;
		this.ToolsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ToolsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsCheckBox.Location = new System.Drawing.Point(219, 111);
		this.ToolsCheckBox.Name = "ToolsCheckBox";
		this.ToolsCheckBox.Size = new System.Drawing.Size(54, 17);
		this.ToolsCheckBox.TabIndex = 16;
		this.ToolsCheckBox.Text = "Tools";
		this.ToolsCheckBox.UseVisualStyleBackColor = true;
		this.AmmoCheckBox.AutoSize = true;
		this.AmmoCheckBox.Checked = true;
		this.AmmoCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.AmmoCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoCheckBox.Location = new System.Drawing.Point(427, 21);
		this.AmmoCheckBox.Name = "AmmoCheckBox";
		this.AmmoCheckBox.Size = new System.Drawing.Size(80, 17);
		this.AmmoCheckBox.TabIndex = 11;
		this.AmmoCheckBox.Text = "Ammunition";
		this.AmmoCheckBox.UseVisualStyleBackColor = true;
		this.BatchesCheckBox.AutoSize = true;
		this.BatchesCheckBox.Checked = true;
		this.BatchesCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.BatchesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BatchesCheckBox.Location = new System.Drawing.Point(427, 90);
		this.BatchesCheckBox.Name = "BatchesCheckBox";
		this.BatchesCheckBox.Size = new System.Drawing.Size(65, 17);
		this.BatchesCheckBox.TabIndex = 9;
		this.BatchesCheckBox.Text = "Batches";
		this.BatchesCheckBox.UseVisualStyleBackColor = true;
		this.LoadsCheckBox.AutoSize = true;
		this.LoadsCheckBox.Checked = true;
		this.LoadsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.LoadsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadsCheckBox.Location = new System.Drawing.Point(427, 67);
		this.LoadsCheckBox.Name = "LoadsCheckBox";
		this.LoadsCheckBox.Size = new System.Drawing.Size(55, 17);
		this.LoadsCheckBox.TabIndex = 7;
		this.LoadsCheckBox.Text = "Loads";
		this.LoadsCheckBox.UseVisualStyleBackColor = true;
		this.PowdersCheckBox.AutoSize = true;
		this.PowdersCheckBox.Checked = true;
		this.PowdersCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.PowdersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowdersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowdersCheckBox.Location = new System.Drawing.Point(350, 44);
		this.PowdersCheckBox.Name = "PowdersCheckBox";
		this.PowdersCheckBox.Size = new System.Drawing.Size(67, 17);
		this.PowdersCheckBox.TabIndex = 6;
		this.PowdersCheckBox.Text = "Powders";
		this.PowdersCheckBox.UseVisualStyleBackColor = true;
		this.PrimersCheckBox.AutoSize = true;
		this.PrimersCheckBox.Checked = true;
		this.PrimersCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.PrimersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PrimersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PrimersCheckBox.Location = new System.Drawing.Point(350, 67);
		this.PrimersCheckBox.Name = "PrimersCheckBox";
		this.PrimersCheckBox.Size = new System.Drawing.Size(60, 17);
		this.PrimersCheckBox.TabIndex = 5;
		this.PrimersCheckBox.Text = "Primers";
		this.PrimersCheckBox.UseVisualStyleBackColor = true;
		this.CasesCheckBox.AutoSize = true;
		this.CasesCheckBox.Checked = true;
		this.CasesCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.CasesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CasesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CasesCheckBox.Location = new System.Drawing.Point(350, 90);
		this.CasesCheckBox.Name = "CasesCheckBox";
		this.CasesCheckBox.Size = new System.Drawing.Size(55, 17);
		this.CasesCheckBox.TabIndex = 4;
		this.CasesCheckBox.Text = "Cases";
		this.CasesCheckBox.UseVisualStyleBackColor = true;
		this.BulletsCheckBox.AutoSize = true;
		this.BulletsCheckBox.Checked = true;
		this.BulletsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.BulletsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletsCheckBox.Location = new System.Drawing.Point(350, 21);
		this.BulletsCheckBox.Name = "BulletsCheckBox";
		this.BulletsCheckBox.Size = new System.Drawing.Size(57, 17);
		this.BulletsCheckBox.TabIndex = 3;
		this.BulletsCheckBox.Text = "Bullets";
		this.BulletsCheckBox.UseVisualStyleBackColor = true;
		this.FirearmsCheckBox.AutoSize = true;
		this.FirearmsCheckBox.Checked = true;
		this.FirearmsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.FirearmsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmsCheckBox.Location = new System.Drawing.Point(219, 67);
		this.FirearmsCheckBox.Name = "FirearmsCheckBox";
		this.FirearmsCheckBox.Size = new System.Drawing.Size(65, 17);
		this.FirearmsCheckBox.TabIndex = 2;
		this.FirearmsCheckBox.Text = "Firearms";
		this.FirearmsCheckBox.UseVisualStyleBackColor = true;
		this.CalibersCheckBox.AutoSize = true;
		this.CalibersCheckBox.Checked = true;
		this.CalibersCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.CalibersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CalibersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CalibersCheckBox.Location = new System.Drawing.Point(219, 44);
		this.CalibersCheckBox.Name = "CalibersCheckBox";
		this.CalibersCheckBox.Size = new System.Drawing.Size(63, 17);
		this.CalibersCheckBox.TabIndex = 1;
		this.CalibersCheckBox.Text = "Calibers";
		this.CalibersCheckBox.UseVisualStyleBackColor = true;
		this.ManufacturersCheckBox.AutoSize = true;
		this.ManufacturersCheckBox.Checked = true;
		this.ManufacturersCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
		this.ManufacturersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ManufacturersCheckBox.Location = new System.Drawing.Point(219, 21);
		this.ManufacturersCheckBox.Name = "ManufacturersCheckBox";
		this.ManufacturersCheckBox.Size = new System.Drawing.Size(94, 17);
		this.ManufacturersCheckBox.TabIndex = 0;
		this.ManufacturersCheckBox.Text = "Manufacturers";
		this.ManufacturersCheckBox.UseVisualStyleBackColor = true;
		this.CancelFormButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.CancelFormButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CancelFormButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CancelFormButton.Location = new System.Drawing.Point(291, 241);
		this.CancelFormButton.Name = "CancelFormButton";
		this.CancelFormButton.Size = new System.Drawing.Size(75, 23);
		this.CancelFormButton.TabIndex = 13;
		this.CancelFormButton.Text = "Done";
		this.CancelFormButton.UseVisualStyleBackColor = true;
		this.ExportButton.Location = new System.Drawing.Point(182, 241);
		this.ExportButton.Name = "ExportButton";
		this.ExportButton.ShowToolTips = true;
		this.ExportButton.Size = new System.Drawing.Size(75, 23);
		this.ExportButton.TabIndex = 14;
		this.ExportButton.Text = "Export";
		this.ExportButton.ToolTip = "";
		this.ExportButton.UseVisualStyleBackColor = true;
		this.DatabaseUpdateCheckBox.AutoSize = true;
		this.DatabaseUpdateCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DatabaseUpdateCheckBox.ForeColor = System.Drawing.Color.Blue;
		this.DatabaseUpdateCheckBox.Location = new System.Drawing.Point(10, 88);
		this.DatabaseUpdateCheckBox.Name = "DatabaseUpdateCheckBox";
		this.DatabaseUpdateCheckBox.Size = new System.Drawing.Size(185, 20);
		this.DatabaseUpdateCheckBox.TabIndex = 15;
		this.DatabaseUpdateCheckBox.Text = "Data Base Update File";
		this.DatabaseUpdateCheckBox.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.CancelFormButton;
		base.ClientSize = new System.Drawing.Size(545, 267);
		base.ControlBox = false;
		base.Controls.Add(this.ExportButton);
		base.Controls.Add(this.CancelFormButton);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.ExportFileGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cExportForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Export Data Files";
		this.ExportFileGroupBox.ResumeLayout(false);
		this.ExportFileGroupBox.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		base.ResumeLayout(false);
	}
}
