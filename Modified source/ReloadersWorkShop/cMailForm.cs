using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cMailForm : Form
{
	private IContainer components;

	private GroupBox gbxUser;

	private cTextBox ctextFirstName;

	private Label label3;

	private Label label2;

	private Label label1;

	private Label label4;

	private Label label5;

	private cTextBox ctextEmail;

	private cTextBox ctextLastName;

	private cTextBox ctextSubject;

	private TextBox txtDescription;

	private cButton cbtnSend;

	private cButton cbtnExit;

	public cMailForm()
	{
		InitializeComponent();
		cbtnExit.Click += OnExitButtonClicked;
		cbtnSend.Click += OnSendButtonClicked;
	}

	private void OnExitButtonClicked(object sender, EventArgs e)
	{
		Close();
	}

	private void OnSendButtonClicked(object sender, EventArgs e)
	{
		string smtpPassword = Environment.GetEnvironmentVariable("RW_SMTP_PASSWORD");
		if (string.IsNullOrWhiteSpace(smtpPassword))
		{
			MessageBox.Show(this, "Email reporting is not configured. Set the RW_SMTP_PASSWORD environment variable and restart the application.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
			return;
		}
		MailMessage mailMessage = new MailMessage();
		SmtpClient smtpClient = new SmtpClient();
		mailMessage.From = new MailAddress("support@reloadersworkshop.net");
		mailMessage.To.Add(new MailAddress("reloadersworkshop_1469009000000028777@bugs.zohoprojects.com"));
		mailMessage.To.Add(new MailAddress("support@reloadersworkshop.net"));
		mailMessage.Subject = ctextSubject.Text;
		mailMessage.Body = ctextFirstName.Text + " " + ctextLastName.Text + Environment.NewLine + ctextEmail.Text + Environment.NewLine + Environment.NewLine + txtDescription.Text;
		smtpClient.Port = 587;
		smtpClient.Host = "smtp.ionos.com";
		smtpClient.EnableSsl = true;
		smtpClient.UseDefaultCredentials = false;
		smtpClient.Credentials = new NetworkCredential("support@reloadersworkshop.net", smtpPassword);
		smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
		smtpClient.Send(mailMessage);
		Close();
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
		this.gbxUser = new System.Windows.Forms.GroupBox();
		this.ctextFirstName = new CommonLib.Controls.cTextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.ctextLastName = new CommonLib.Controls.cTextBox();
		this.ctextEmail = new CommonLib.Controls.cTextBox();
		this.ctextSubject = new CommonLib.Controls.cTextBox();
		this.txtDescription = new System.Windows.Forms.TextBox();
		this.cbtnSend = new CommonLib.Controls.cButton();
		this.cbtnExit = new CommonLib.Controls.cButton();
		this.gbxUser.SuspendLayout();
		base.SuspendLayout();
		this.gbxUser.Controls.Add(this.ctextEmail);
		this.gbxUser.Controls.Add(this.ctextLastName);
		this.gbxUser.Controls.Add(this.ctextFirstName);
		this.gbxUser.Controls.Add(this.label3);
		this.gbxUser.Controls.Add(this.label2);
		this.gbxUser.Controls.Add(this.label1);
		this.gbxUser.Location = new System.Drawing.Point(12, 12);
		this.gbxUser.Name = "gbxUser";
		this.gbxUser.Size = new System.Drawing.Size(438, 91);
		this.gbxUser.TabIndex = 0;
		this.gbxUser.TabStop = false;
		this.gbxUser.Text = "User Information";
		this.ctextFirstName.BackColor = System.Drawing.SystemColors.Window;
		this.ctextFirstName.Location = new System.Drawing.Point(87, 23);
		this.ctextFirstName.Name = "ctextFirstName";
		this.ctextFirstName.Required = false;
		this.ctextFirstName.Size = new System.Drawing.Size(115, 20);
		this.ctextFirstName.TabIndex = 3;
		this.ctextFirstName.ToolTip = "";
		this.ctextFirstName.ValidChars = "";
		this.ctextFirstName.Value = "";
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(46, 56);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(35, 13);
		this.label3.TabIndex = 2;
		this.label3.Text = "Email:";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(219, 25);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(61, 13);
		this.label2.TabIndex = 1;
		this.label2.Text = "Last Name:";
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(21, 25);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(60, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "First Name:";
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(47, 119);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(46, 13);
		this.label4.TabIndex = 1;
		this.label4.Text = "Subject:";
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(30, 145);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(63, 13);
		this.label5.TabIndex = 2;
		this.label5.Text = "Description:";
		this.ctextLastName.BackColor = System.Drawing.SystemColors.Window;
		this.ctextLastName.Location = new System.Drawing.Point(286, 23);
		this.ctextLastName.Name = "ctextLastName";
		this.ctextLastName.Required = false;
		this.ctextLastName.Size = new System.Drawing.Size(115, 20);
		this.ctextLastName.TabIndex = 4;
		this.ctextLastName.ToolTip = "";
		this.ctextLastName.ValidChars = "";
		this.ctextLastName.Value = "";
		this.ctextEmail.BackColor = System.Drawing.SystemColors.Window;
		this.ctextEmail.Location = new System.Drawing.Point(87, 54);
		this.ctextEmail.Name = "ctextEmail";
		this.ctextEmail.Required = false;
		this.ctextEmail.Size = new System.Drawing.Size(314, 20);
		this.ctextEmail.TabIndex = 5;
		this.ctextEmail.ToolTip = "";
		this.ctextEmail.ValidChars = "";
		this.ctextEmail.Value = "";
		this.ctextSubject.BackColor = System.Drawing.SystemColors.Window;
		this.ctextSubject.Location = new System.Drawing.Point(99, 116);
		this.ctextSubject.Name = "ctextSubject";
		this.ctextSubject.Required = false;
		this.ctextSubject.Size = new System.Drawing.Size(331, 20);
		this.ctextSubject.TabIndex = 3;
		this.ctextSubject.ToolTip = "";
		this.ctextSubject.ValidChars = "";
		this.ctextSubject.Value = "";
		this.txtDescription.Location = new System.Drawing.Point(99, 142);
		this.txtDescription.Multiline = true;
		this.txtDescription.Name = "txtDescription";
		this.txtDescription.Size = new System.Drawing.Size(331, 167);
		this.txtDescription.TabIndex = 4;
		this.cbtnSend.Location = new System.Drawing.Point(292, 330);
		this.cbtnSend.Name = "cbtnSend";
		this.cbtnSend.ShowToolTips = true;
		this.cbtnSend.Size = new System.Drawing.Size(75, 23);
		this.cbtnSend.TabIndex = 6;
		this.cbtnSend.Text = "&Send";
		this.cbtnSend.ToolTip = "";
		this.cbtnSend.UseVisualStyleBackColor = true;
		this.cbtnExit.Location = new System.Drawing.Point(375, 330);
		this.cbtnExit.Name = "cbtnExit";
		this.cbtnExit.ShowToolTips = true;
		this.cbtnExit.Size = new System.Drawing.Size(75, 23);
		this.cbtnExit.TabIndex = 7;
		this.cbtnExit.Text = "E&xit";
		this.cbtnExit.ToolTip = "";
		this.cbtnExit.UseVisualStyleBackColor = true;
		base.AcceptButton = this.cbtnSend;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.cbtnExit;
		base.ClientSize = new System.Drawing.Size(461, 365);
		base.ControlBox = false;
		base.Controls.Add(this.cbtnExit);
		base.Controls.Add(this.cbtnSend);
		base.Controls.Add(this.txtDescription);
		base.Controls.Add(this.ctextSubject);
		base.Controls.Add(this.label5);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.gbxUser);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Name = "cMailForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Contact Support";
		this.gbxUser.ResumeLayout(false);
		this.gbxUser.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
