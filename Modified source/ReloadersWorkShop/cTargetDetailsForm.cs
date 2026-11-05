using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cTargetDetailsForm : Form
{
	private bool m_fInitialized;

	private bool m_fChanged;

	private cDataFiles m_DataFiles;

	private cTarget m_Target;

	private cTargetShotListView m_ShotListView;

	private cBatch m_Batch;

	private IContainer components;

	private Button OKButton;

	private GroupBox GeneralGroupBox;

	private cTextBox ShooterTextBox;

	private DateTimePicker DatePicker;

	private Label label2;

	private Label label1;

	private Label label4;

	private ComboBox FirearmCombo;

	private cTextBox LocationTextBox;

	private Label label3;

	private Button FormCancelButton;

	private GroupBox ShotDataGroupBox;

	private cTextBox NotesTextBox;

	private Label label6;

	private cTextBox EventTextBox;

	private Label label5;

	public cTarget Target => m_Target;

	public cTargetDetailsForm(cDataFiles DataFiles, cTarget Target)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_Target = new cTarget(Target);
		if (m_Target.BatchID != 0)
		{
			m_Batch = m_DataFiles.GetBatchByID(m_Target.BatchID);
		}
		DatePicker.ValueChanged += OnDateChanged;
		ShooterTextBox.TextChanged += OnShooterChanged;
		LocationTextBox.TextChanged += OnLocationChanged;
		EventTextBox.TextChanged += OnEventChanged;
		NotesTextBox.TextChanged += OnNotesChanged;
		FirearmCombo.SelectedIndexChanged += OnFirearmChanged;
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, OKButton.Location.Y + OKButton.Height + 20);
		m_ShotListView = new cTargetShotListView(m_DataFiles, m_Target);
		m_ShotListView.Location = new Point(6, 25);
		m_ShotListView.Size = new Size(ShotDataGroupBox.Width - 12, ShotDataGroupBox.Height - 31);
		m_ShotListView.TabIndex = 0;
		ShotDataGroupBox.Controls.Add(m_ShotListView);
		PopulateFirearmCombo();
		PopulateDetailData();
		m_fInitialized = true;
		UpdateButtons();
	}

	private void OnDateChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Target.Date = DatePicker.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnEventChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Target.Event = EventTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnFirearmChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			if (FirearmCombo.SelectedIndex > 0)
			{
				m_Target.Firearm = (cFirearm)FirearmCombo.SelectedItem;
			}
			else
			{
				m_Target.Firearm = null;
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnLocationChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Target.Location = LocationTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnNotesChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Target.Notes = NotesTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnShooterChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Target.Shooter = ShooterTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void PopulateDetailData()
	{
		DatePicker.Value = m_Target.Date;
		ShooterTextBox.Value = m_Target.Shooter;
		if (m_Target.BatchID != 0)
		{
			m_Target.Event = $"Batch {m_Target.BatchID:G0} Testing";
			EventTextBox.Enabled = false;
		}
		LocationTextBox.Value = m_Target.Location;
		EventTextBox.Value = m_Target.Event;
		NotesTextBox.Value = m_Target.Notes;
	}

	private void PopulateFirearmCombo()
	{
		FirearmCombo.Items.Clear();
		FirearmCombo.Items.Add("No Specific Firearm");
		if (m_Target.BatchID == 0)
		{
			cFirearm cFirearm2 = null;
			foreach (cFirearm firearm in m_DataFiles.FirearmList)
			{
				if (firearm.HasCaliber(m_Target.Caliber))
				{
					FirearmCombo.Items.Add(firearm);
					if (m_Target.Firearm != null && firearm.CompareTo(m_Target.Firearm) == 0)
					{
						cFirearm2 = firearm;
					}
				}
			}
			if (cFirearm2 != null)
			{
				FirearmCombo.SelectedItem = cFirearm2;
			}
		}
		else if (m_Target.Firearm != null)
		{
			FirearmCombo.Items.Clear();
			FirearmCombo.Items.Add(m_Target.Firearm);
			FirearmCombo.SelectedItem = m_Target.Firearm;
		}
		if (FirearmCombo.SelectedIndex < 0 && FirearmCombo.Items.Count > 0)
		{
			FirearmCombo.SelectedIndex = 0;
		}
	}

	private void UpdateButtons()
	{
		bool fChanged = m_fChanged;
		OKButton.Enabled = fChanged;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			m_Target.Dispose();
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.OKButton = new System.Windows.Forms.Button();
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.NotesTextBox = new CommonLib.Controls.cTextBox();
		this.label6 = new System.Windows.Forms.Label();
		this.EventTextBox = new CommonLib.Controls.cTextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.FirearmCombo = new System.Windows.Forms.ComboBox();
		this.LocationTextBox = new CommonLib.Controls.cTextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.ShooterTextBox = new CommonLib.Controls.cTextBox();
		this.DatePicker = new System.Windows.Forms.DateTimePicker();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.FormCancelButton = new System.Windows.Forms.Button();
		this.ShotDataGroupBox = new System.Windows.Forms.GroupBox();
		this.GeneralGroupBox.SuspendLayout();
		base.SuspendLayout();
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(211, 404);
		this.OKButton.Name = "OKButton";
		this.OKButton.Size = new System.Drawing.Size(75, 23);
		this.OKButton.TabIndex = 2;
		this.OKButton.Text = "OK";
		this.OKButton.UseVisualStyleBackColor = true;
		this.GeneralGroupBox.Controls.Add(this.NotesTextBox);
		this.GeneralGroupBox.Controls.Add(this.label6);
		this.GeneralGroupBox.Controls.Add(this.EventTextBox);
		this.GeneralGroupBox.Controls.Add(this.label5);
		this.GeneralGroupBox.Controls.Add(this.label4);
		this.GeneralGroupBox.Controls.Add(this.FirearmCombo);
		this.GeneralGroupBox.Controls.Add(this.LocationTextBox);
		this.GeneralGroupBox.Controls.Add(this.label3);
		this.GeneralGroupBox.Controls.Add(this.ShooterTextBox);
		this.GeneralGroupBox.Controls.Add(this.DatePicker);
		this.GeneralGroupBox.Controls.Add(this.label2);
		this.GeneralGroupBox.Controls.Add(this.label1);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(12, 12);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Size = new System.Drawing.Size(598, 180);
		this.GeneralGroupBox.TabIndex = 0;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.NotesTextBox.AcceptsReturn = true;
		this.NotesTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.NotesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NotesTextBox.Location = new System.Drawing.Point(64, 105);
		this.NotesTextBox.MaxLength = 1000;
		this.NotesTextBox.Multiline = true;
		this.NotesTextBox.Name = "NotesTextBox";
		this.NotesTextBox.Required = false;
		this.NotesTextBox.Size = new System.Drawing.Size(511, 69);
		this.NotesTextBox.TabIndex = 5;
		this.NotesTextBox.ToolTip = "";
		this.NotesTextBox.Value = "";
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label6.Location = new System.Drawing.Point(20, 108);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(38, 13);
		this.label6.TabIndex = 12;
		this.label6.Text = "Notes:";
		this.EventTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.EventTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EventTextBox.Location = new System.Drawing.Point(354, 78);
		this.EventTextBox.MaxLength = 35;
		this.EventTextBox.Name = "EventTextBox";
		this.EventTextBox.Required = false;
		this.EventTextBox.Size = new System.Drawing.Size(221, 20);
		this.EventTextBox.TabIndex = 4;
		this.EventTextBox.ToolTip = "";
		this.EventTextBox.Value = "";
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label5.Location = new System.Drawing.Point(310, 81);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(38, 13);
		this.label5.TabIndex = 10;
		this.label5.Text = "Event:";
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label4.Location = new System.Drawing.Point(14, 81);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(44, 13);
		this.label4.TabIndex = 8;
		this.label4.Text = "Firearm:";
		this.FirearmCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCombo.FormattingEnabled = true;
		this.FirearmCombo.Location = new System.Drawing.Point(64, 78);
		this.FirearmCombo.Name = "FirearmCombo";
		this.FirearmCombo.Size = new System.Drawing.Size(221, 21);
		this.FirearmCombo.TabIndex = 2;
		this.LocationTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.LocationTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LocationTextBox.Location = new System.Drawing.Point(354, 52);
		this.LocationTextBox.MaxLength = 35;
		this.LocationTextBox.Name = "LocationTextBox";
		this.LocationTextBox.Required = false;
		this.LocationTextBox.Size = new System.Drawing.Size(221, 20);
		this.LocationTextBox.TabIndex = 3;
		this.LocationTextBox.ToolTip = "";
		this.LocationTextBox.Value = "";
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(297, 55);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(51, 13);
		this.label3.TabIndex = 5;
		this.label3.Text = "Location:";
		this.ShooterTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ShooterTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShooterTextBox.Location = new System.Drawing.Point(64, 52);
		this.ShooterTextBox.MaxLength = 35;
		this.ShooterTextBox.Name = "ShooterTextBox";
		this.ShooterTextBox.Required = false;
		this.ShooterTextBox.Size = new System.Drawing.Size(186, 20);
		this.ShooterTextBox.TabIndex = 1;
		this.ShooterTextBox.ToolTip = "";
		this.ShooterTextBox.Value = "";
		this.DatePicker.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DatePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.DatePicker.Location = new System.Drawing.Point(64, 26);
		this.DatePicker.Name = "DatePicker";
		this.DatePicker.Size = new System.Drawing.Size(107, 20);
		this.DatePicker.TabIndex = 0;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(11, 55);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(47, 13);
		this.label2.TabIndex = 2;
		this.label2.Text = "Shooter:";
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(25, 30);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(33, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "Date:";
		this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FormCancelButton.Location = new System.Drawing.Point(339, 404);
		this.FormCancelButton.Name = "FormCancelButton";
		this.FormCancelButton.Size = new System.Drawing.Size(75, 23);
		this.FormCancelButton.TabIndex = 3;
		this.FormCancelButton.Text = "Cancel";
		this.FormCancelButton.UseVisualStyleBackColor = true;
		this.ShotDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.ShotDataGroupBox.Location = new System.Drawing.Point(12, 198);
		this.ShotDataGroupBox.Name = "ShotDataGroupBox";
		this.ShotDataGroupBox.Size = new System.Drawing.Size(598, 189);
		this.ShotDataGroupBox.TabIndex = 1;
		this.ShotDataGroupBox.TabStop = false;
		this.ShotDataGroupBox.Text = "Shot Data";
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.FormCancelButton;
		base.ClientSize = new System.Drawing.Size(625, 439);
		base.ControlBox = false;
		base.Controls.Add(this.ShotDataGroupBox);
		base.Controls.Add(this.FormCancelButton);
		base.Controls.Add(this.GeneralGroupBox);
		base.Controls.Add(this.OKButton);
		base.Name = "cTargetDetailsForm";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Target Details";
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
