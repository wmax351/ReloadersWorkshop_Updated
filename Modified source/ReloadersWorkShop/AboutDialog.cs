using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class AboutDialog : Form
{
	private IContainer components;

	private Label VersionLabel;

	private Label BuildDateLabel;

	private Label CopyrightLabel;

	private Label label1;

	private Button CloseButton;

	private Button btnSystem;

	public AboutDialog()
	{
		InitializeComponent();
		VersionLabel.Text = ProductName + " - v" + ProductVersion;
		BuildDateLabel.Text = "Build date: " + typeof(AboutDialog).Assembly
			.GetCustomAttributes(typeof(AssemblyMetadataAttribute), inherit: false)
			.Cast<AssemblyMetadataAttribute>()
			.Single(attribute => attribute.Key == "BuildDate").Value;
		object[] customAttributes = typeof(AboutDialog).Assembly.GetCustomAttributes(typeof(AssemblyCopyrightAttribute), inherit: true);
		if (customAttributes.Length != 0)
		{
			CopyrightLabel.Text = ((AssemblyCopyrightAttribute)customAttributes[0]).Copyright;
		}
	}

	private void btnSystem_Click(object sender, EventArgs e)
	{
		Process.Start("msinfo32.exe");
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
		this.VersionLabel = new System.Windows.Forms.Label();
		this.BuildDateLabel = new System.Windows.Forms.Label();
		this.CopyrightLabel = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.CloseButton = new System.Windows.Forms.Button();
		this.btnSystem = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.VersionLabel.Font = new System.Drawing.Font("Stencil", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.VersionLabel.ForeColor = System.Drawing.Color.RoyalBlue;
		this.VersionLabel.Location = new System.Drawing.Point(6, 24);
		this.VersionLabel.Name = "VersionLabel";
		this.VersionLabel.Size = new System.Drawing.Size(507, 23);
		this.VersionLabel.TabIndex = 0;
		this.VersionLabel.Text = "Version";
		this.VersionLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.BuildDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BuildDateLabel.Location = new System.Drawing.Point(12, 49);
		this.BuildDateLabel.Name = "BuildDateLabel";
		this.BuildDateLabel.Size = new System.Drawing.Size(501, 23);
		this.BuildDateLabel.TabIndex = 5;
		this.BuildDateLabel.Text = "Build date";
		this.BuildDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.CopyrightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CopyrightLabel.Location = new System.Drawing.Point(12, 80);
		this.CopyrightLabel.Name = "CopyrightLabel";
		this.CopyrightLabel.Size = new System.Drawing.Size(501, 23);
		this.CopyrightLabel.TabIndex = 1;
		this.CopyrightLabel.Text = "Copyright © 2016, Kevin S. Beebe";
		this.CopyrightLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.Location = new System.Drawing.Point(12, 108);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(501, 23);
		this.label1.TabIndex = 2;
		this.label1.Text = "All Rights Reserved";
		this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.CloseButton.Location = new System.Drawing.Point(221, 235);
		this.CloseButton.Name = "CloseButton";
		this.CloseButton.Size = new System.Drawing.Size(75, 23);
		this.CloseButton.TabIndex = 3;
		this.CloseButton.Text = "Close";
		this.CloseButton.UseVisualStyleBackColor = true;
		this.btnSystem.Location = new System.Drawing.Point(421, 235);
		this.btnSystem.Name = "btnSystem";
		this.btnSystem.Size = new System.Drawing.Size(75, 23);
		this.btnSystem.TabIndex = 4;
		this.btnSystem.Text = "System...";
		this.btnSystem.UseVisualStyleBackColor = true;
		this.btnSystem.Click += new System.EventHandler(this.btnSystem_Click);
		base.AcceptButton = this.CloseButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
		base.CancelButton = this.CloseButton;
		base.ClientSize = new System.Drawing.Size(508, 262);
		base.ControlBox = false;
		base.Controls.Add(this.btnSystem);
		base.Controls.Add(this.CloseButton);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.CopyrightLabel);
		base.Controls.Add(this.BuildDateLabel);
		base.Controls.Add(this.VersionLabel);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "AboutDialog";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "About Reloader's WorkShop - Modified";
		base.ResumeLayout(false);
	}
}
