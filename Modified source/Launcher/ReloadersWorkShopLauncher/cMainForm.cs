using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using ReloadersWorkShopLauncher.Properties;

namespace ReloadersWorkShopLauncher;

public class cMainForm : Form
{
	private string m_strGUID = "1aa3257d-fa44-4f49-9546-076b2385cd35";

	private IContainer components;

	private Button ContinueButton;

	private Button ExitButton;

	private Label CopyrightLabel;

	public cMainForm()
	{
		InitializeComponent();
		if (WindowState == FormWindowState.Minimized)
		{
			WindowState = FormWindowState.Normal;
		}
		NativeMethods.SetForegroundWindow(Handle);
		SetClientSizeCore(800, 450);
		int num = ContinueButton.Location.X;
		int num2 = ExitButton.Location.X + ExitButton.Size.Width - num;
		int num3 = 400 - num2 / 2;
		ContinueButton.Location = new Point(num3, 384);
		ExitButton.Location = new Point(400 + (400 - num3) - ExitButton.Size.Width, 384);
		SetRegistrationInfo();
		Bitmap workShop = Resources.WorkShop;
		BackgroundImageLayout = ImageLayout.Stretch;
		BackgroundImage = workShop;
		ContinueButton.Click += OnContinueClicked;
		ExitButton.Click += OnExitClicked;
		Controls.Add(new Label
		{
			Text = "MODIFIED EDITION",
			AutoSize = false,
			TextAlign = ContentAlignment.MiddleCenter,
			BackColor = Color.Black,
			ForeColor = Color.White,
			Font = new Font(Font.FontFamily, 14f, FontStyle.Bold),
			Location = new Point(250, 300),
			Size = new Size(300, 30)
		});
		string appVersion = typeof(cMainForm).Assembly
			.GetCustomAttributes(typeof(AssemblyMetadataAttribute), inherit: false)
			.Cast<AssemblyMetadataAttribute>()
			.Single(attribute => attribute.Key == "TargetAppVersion").Value;
		string buildDate = typeof(cMainForm).Assembly
			.GetCustomAttributes(typeof(AssemblyMetadataAttribute), inherit: false)
			.Cast<AssemblyMetadataAttribute>()
			.Single(attribute => attribute.Key == "TargetAppBuildDate").Value;
		Controls.Add(new Label
		{
			Text = $"Version {appVersion}  |  Build date: {buildDate}",
			AutoSize = false,
			TextAlign = ContentAlignment.MiddleCenter,
			BackColor = Color.Black,
			ForeColor = Color.White,
			Font = new Font(Font.FontFamily, 10f, FontStyle.Bold),
			Location = new Point(150, 338),
			Size = new Size(500, 24)
		});
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		Bitmap title = Resources.Title;
		e.Graphics.DrawImage(title, new Rectangle(ClientSize.Width / 2 - 450, 50, 900, 150));
	}

	protected void OnContinueClicked(object Sender, EventArgs Args)
	{
		string arguments = "/GUID=" + m_strGUID;
		string directory = AppDomain.CurrentDomain.BaseDirectory;
		try
		{
			Process.Start(new ProcessStartInfo(Path.Combine(directory, "ReloadersWorkShop.exe"), arguments)
			{
				WorkingDirectory = directory
			});
			Close();
		}
		catch (Exception ex) when (ex is System.ComponentModel.Win32Exception || ex is IOException || ex is InvalidOperationException)
		{
			MessageBox.Show(this, "Unable to start the modified application: " + ex.Message, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	protected void OnExitClicked(object Sender, EventArgs Args)
	{
		Close();
	}

	private void SetRegistrationInfo()
	{
		CopyrightLabel.Location = new Point(400 - CopyrightLabel.Width / 2, 150);
		Text = Application.ProductName;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReloadersWorkShopLauncher.cMainForm));
		this.ContinueButton = new System.Windows.Forms.Button();
		this.ExitButton = new System.Windows.Forms.Button();
		this.CopyrightLabel = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.ContinueButton.AutoSize = true;
		this.ContinueButton.BackColor = System.Drawing.SystemColors.ControlDarkDark;
		this.ContinueButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.ContinueButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ContinueButton.ForeColor = System.Drawing.Color.Yellow;
		this.ContinueButton.Location = new System.Drawing.Point(155, 380);
		this.ContinueButton.Name = "ContinueButton";
		this.ContinueButton.Size = new System.Drawing.Size(85, 28);
		this.ContinueButton.TabIndex = 0;
		this.ContinueButton.Text = "Continue";
		this.ContinueButton.UseVisualStyleBackColor = false;
		this.ExitButton.AutoSize = true;
		this.ExitButton.BackColor = System.Drawing.SystemColors.ControlDarkDark;
		this.ExitButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.ExitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ExitButton.ForeColor = System.Drawing.Color.Yellow;
		this.ExitButton.Location = new System.Drawing.Point(452, 380);
		this.ExitButton.Name = "ExitButton";
		this.ExitButton.Size = new System.Drawing.Size(75, 28);
		this.ExitButton.TabIndex = 1;
		this.ExitButton.Text = "Exit";
		this.ExitButton.UseVisualStyleBackColor = false;
		this.CopyrightLabel.BackColor = System.Drawing.Color.Transparent;
		this.CopyrightLabel.Font = new System.Drawing.Font("Stencil", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CopyrightLabel.ForeColor = System.Drawing.Color.White;
		this.CopyrightLabel.Location = new System.Drawing.Point(181, 220);
		this.CopyrightLabel.Name = "CopyrightLabel";
		this.CopyrightLabel.Size = new System.Drawing.Size(328, 45);
		this.CopyrightLabel.TabIndex = 4;
		this.CopyrightLabel.Text = "Copyright © 2020, Reuel Victa";
		this.CopyrightLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AcceptButton = this.ContinueButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.ExitButton;
		base.ClientSize = new System.Drawing.Size(683, 468);
		base.Controls.Add(this.CopyrightLabel);
		base.Controls.Add(this.ExitButton);
		base.Controls.Add(this.ContinueButton);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cMainForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Reloader's WorkShop Launcher";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
