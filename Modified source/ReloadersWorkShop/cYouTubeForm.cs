using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AxShockwaveFlashObjects;

namespace ReloadersWorkShop;

public class cYouTubeForm : Form
{
	private IContainer components;

	private AxShockwaveFlash axSwFlash;

	public cYouTubeForm()
	{
		InitializeComponent();
	}

	private void cYouTubeForm_Load(object sender, EventArgs e)
	{
		string text = "https://www.youtube.com/watch?v=bBy36tpgfTI&t=11s?autoplay=1".Replace("watch?v=", "v/");
		axSwFlash.LoadMovie(0, text);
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
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReloadersWorkShop.cYouTubeForm));
		this.axSwFlash = new AxShockwaveFlash();
		((System.ComponentModel.ISupportInitialize)this.axSwFlash).BeginInit();
		base.SuspendLayout();
		((System.Windows.Forms.AxHost)(object)this.axSwFlash).Enabled = true;
		((System.Windows.Forms.Control)(object)this.axSwFlash).Location = new System.Drawing.Point(12, 12);
		((System.Windows.Forms.Control)(object)this.axSwFlash).Name = "axSwFlash";
		((System.Windows.Forms.AxHost)(object)this.axSwFlash).OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("axSwFlash.OcxState");
		((System.Windows.Forms.Control)(object)this.axSwFlash).Size = new System.Drawing.Size(776, 426);
		((System.Windows.Forms.Control)(object)this.axSwFlash).TabIndex = 0;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(800, 450);
		base.Controls.Add((System.Windows.Forms.Control)(object)this.axSwFlash);
		base.Name = "cYouTubeForm";
		this.Text = "cYouTubeForm";
		base.Load += new System.EventHandler(this.cYouTubeForm_Load);
		((System.ComponentModel.ISupportInitialize)this.axSwFlash).EndInit();
		base.ResumeLayout(false);
	}
}
