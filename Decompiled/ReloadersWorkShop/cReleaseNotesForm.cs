using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cReleaseNotesForm : Form
{
	private IContainer components;

	private Button ContinueButton;

	private RichTextBox ReleaseNotesTextBox;

	public cReleaseNotesForm()
	{
		InitializeComponent();
		SetClientSizeCore(ReleaseNotesTextBox.Location.X + ReleaseNotesTextBox.Width + 10, ContinueButton.Location.Y + ContinueButton.Height + 20);
		GetReleaseNotes();
	}

	private void GetReleaseNotes()
	{
		try
		{
			ReleaseNotesTextBox.LoadFile("ReleaseNotes.rtf");
			ReleaseNotesTextBox.Select(0, 0);
		}
		catch
		{
			ReleaseNotesTextBox.Text = "NO RELEASE NOTES AVAILABLE!";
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
		this.ContinueButton = new System.Windows.Forms.Button();
		this.ReleaseNotesTextBox = new System.Windows.Forms.RichTextBox();
		base.SuspendLayout();
		this.ContinueButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.ContinueButton.Location = new System.Drawing.Point(292, 563);
		this.ContinueButton.Name = "ContinueButton";
		this.ContinueButton.Size = new System.Drawing.Size(75, 23);
		this.ContinueButton.TabIndex = 1;
		this.ContinueButton.Text = "Close";
		this.ContinueButton.UseVisualStyleBackColor = true;
		this.ReleaseNotesTextBox.Location = new System.Drawing.Point(12, 12);
		this.ReleaseNotesTextBox.Name = "ReleaseNotesTextBox";
		this.ReleaseNotesTextBox.ReadOnly = true;
		this.ReleaseNotesTextBox.Size = new System.Drawing.Size(634, 545);
		this.ReleaseNotesTextBox.TabIndex = 2;
		this.ReleaseNotesTextBox.Text = "";
		base.AcceptButton = this.ContinueButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.ContinueButton;
		base.ClientSize = new System.Drawing.Size(658, 601);
		base.ControlBox = false;
		base.Controls.Add(this.ReleaseNotesTextBox);
		base.Controls.Add(this.ContinueButton);
		base.Name = "cReleaseNotesForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Release Notes";
		base.ResumeLayout(false);
	}
}
