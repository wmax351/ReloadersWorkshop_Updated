using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cMoveDataForm : Form
{
	private string m_strFromFolder;

	private string m_strToFolder;

	private cDataFiles m_DataFiles;

	private IContainer components;

	private Label label1;

	private Label label2;

	private Label label3;

	private Label lblFromFolder;

	private Label lblToFolder;

	private cCancelButton MoveDataCancelButton;

	private cOKButton MoveDataOKButton;

	public string FromFolder
	{
		get
		{
			return m_strFromFolder;
		}
		set
		{
			m_strFromFolder = value;
		}
	}

	public string ToFolder
	{
		get
		{
			return m_strToFolder;
		}
		set
		{
			m_strToFolder = value;
		}
	}

	public cMoveDataForm(cDataFiles DataFiles)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		MoveDataOKButton.Click += OnMoveDataOKButtonClicked;
	}

	private void cMoveDataForm_Load(object sender, EventArgs e)
	{
		lblFromFolder.Text = m_strFromFolder;
		lblToFolder.Text = m_strToFolder;
	}

	protected void OnMoveDataOKButtonClicked(object sender, EventArgs args)
	{
		_ = m_strFromFolder;
		_ = m_strToFolder;
		if (File.Exists(Path.Combine(m_strToFolder, "ReloadersWorkShop.rwd")))
		{
			if (MessageBox.Show("The data file already exists at that location. Overwrite?", "File Exists!", MessageBoxButtons.YesNo) == DialogResult.No)
			{
				DialogResult = DialogResult.Cancel;
				return;
			}
			MoveData(m_strFromFolder, m_strToFolder);
			Directory.Delete(m_strFromFolder);
			DialogResult = DialogResult.OK;
		}
		else
		{
			MoveData(m_strFromFolder, m_strToFolder);
			m_DataFiles.Preferences.DataFolder = m_strToFolder;
			Directory.Delete(m_strFromFolder);
			DialogResult = DialogResult.OK;
		}
	}

	protected void MoveData(string fromFolder, string toFolder)
	{
		if (!Directory.Exists(toFolder))
		{
			Directory.CreateDirectory(toFolder);
		}
		string[] files = Directory.GetFiles(fromFolder);
		foreach (string obj in files)
		{
			string fileName = Path.GetFileName(obj);
			string destFileName = Path.Combine(toFolder, fileName);
			File.Move(obj, destFileName);
		}
		string[] directories = Directory.GetDirectories(fromFolder);
		DirectoryInfo directoryInfo = new DirectoryInfo(toFolder);
		files = directories;
		foreach (string text in files)
		{
			string fileName2 = Path.GetFileName(text);
			string toFolder2 = Path.Combine(toFolder, fileName2);
			directoryInfo.CreateSubdirectory(fileName2);
			MoveData(text, toFolder2);
			Directory.Delete(text);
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
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.lblFromFolder = new System.Windows.Forms.Label();
		this.lblToFolder = new System.Windows.Forms.Label();
		this.MoveDataCancelButton = new CommonLib.Controls.cCancelButton();
		this.MoveDataOKButton = new CommonLib.Controls.cOKButton();
		base.SuspendLayout();
		this.label1.Location = new System.Drawing.Point(12, 9);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(339, 32);
		this.label1.TabIndex = 0;
		this.label1.Text = "Before Moving the location of your data folder, please make sure you backup the original directory.";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(31, 59);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(76, 13);
		this.label2.TabIndex = 1;
		this.label2.Text = "Source Folder:";
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(12, 77);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(95, 13);
		this.label3.TabIndex = 2;
		this.label3.Text = "Destination Folder:";
		this.lblFromFolder.AutoSize = true;
		this.lblFromFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblFromFolder.Location = new System.Drawing.Point(113, 59);
		this.lblFromFolder.Name = "lblFromFolder";
		this.lblFromFolder.Size = new System.Drawing.Size(41, 13);
		this.lblFromFolder.TabIndex = 4;
		this.lblFromFolder.Text = "label4";
		this.lblToFolder.AutoSize = true;
		this.lblToFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblToFolder.Location = new System.Drawing.Point(113, 77);
		this.lblToFolder.Name = "lblToFolder";
		this.lblToFolder.Size = new System.Drawing.Size(41, 13);
		this.lblToFolder.TabIndex = 5;
		this.lblToFolder.Text = "label4";
		this.MoveDataCancelButton.ButtonType = CommonLib.Controls.cCancelButton.eButtonTypes.Cancel;
		this.MoveDataCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.MoveDataCancelButton.Location = new System.Drawing.Point(268, 242);
		this.MoveDataCancelButton.Name = "MoveDataCancelButton";
		this.MoveDataCancelButton.ShowToolTips = true;
		this.MoveDataCancelButton.Size = new System.Drawing.Size(75, 23);
		this.MoveDataCancelButton.TabIndex = 7;
		this.MoveDataCancelButton.Text = "Cancel";
		this.MoveDataCancelButton.ToolTip = "Click to cancel changes and exit.";
		this.MoveDataCancelButton.UseVisualStyleBackColor = true;
		this.MoveDataOKButton.ButtonType = CommonLib.Controls.cOKButton.eButtonTypes.OK;
		this.MoveDataOKButton.Location = new System.Drawing.Point(147, 242);
		this.MoveDataOKButton.Name = "MoveDataOKButton";
		this.MoveDataOKButton.ShowToolTips = true;
		this.MoveDataOKButton.Size = new System.Drawing.Size(75, 23);
		this.MoveDataOKButton.TabIndex = 8;
		this.MoveDataOKButton.Text = "OK";
		this.MoveDataOKButton.ToolTip = "Click to accept changes and exit.";
		this.MoveDataOKButton.UseVisualStyleBackColor = true;
		base.AcceptButton = this.MoveDataOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.MoveDataCancelButton;
		base.ClientSize = new System.Drawing.Size(478, 277);
		base.ControlBox = false;
		base.Controls.Add(this.MoveDataOKButton);
		base.Controls.Add(this.MoveDataCancelButton);
		base.Controls.Add(this.lblToFolder);
		base.Controls.Add(this.lblFromFolder);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Name = "cMoveDataForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Move Data Folder";
		base.Load += new System.EventHandler(this.cMoveDataForm_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
