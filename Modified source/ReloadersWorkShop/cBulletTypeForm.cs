using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cBulletTypeForm : Form
{
	private string m_strResultString = "";

	private cDataFiles m_DataFiles;

	private IContainer components;

	private GroupBox GeneralGroupBox;

	private Label CaliberLabel;

	private Label FirearmTypeLabel;

	private Label ManufacturerLabel;

	private GroupBox groupBox2;

	private RadioButton CastRadioButton;

	private RadioButton LeadRadioButton;

	private RadioButton JacketedRadioButton;

	private RadioButton SwagedRadioButton;

	private RadioButton FMJRadioButton;

	private GroupBox groupBox3;

	private RadioButton HollowPointRadioButton;

	private RadioButton SpirePointRadioButton;

	private RadioButton FlatPointRadioButton;

	private RadioButton RoundNoseRadioButton;

	private TextBox textBox1;

	private RadioButton PlatedRadioButton;

	private RadioButton GasCheckRadioButton;

	private RadioButton TruncatedConeRadioButton;

	private RadioButton SemiWadCutterRadioButton;

	private RadioButton WadCutterRadioButton;

	private RadioButton HollowBaseRadioButton;

	private RadioButton FlatBaseRadioButton;

	private RadioButton BevelBaseRadioButton;

	private RadioButton BoatTailRadioButton;

	private GroupBox groupBox4;

	private RadioButton TMJRadioButton;

	private RadioButton FlatNoseRadioButton;

	private Label ResultLabel;

	private Button BulletTypeOKButton;

	private Button BulletTypeCancelButton;

	private RadioButton ShortJacketRadioButton;

	private CheckBox CannelureCheckBox;

	private CheckBox HornetCheckBox;

	private CheckBox VarmintCheckBox;

	private CheckBox CombatTargetCheckBox;

	private CheckBox MatchCheckBox;

	private cTextBox ModelTextBox;

	private cTextBox CustomTextBox;

	public string ResultString => m_strResultString;

	public cBulletTypeForm(string strTypeString, cDataFiles DataFiles)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		ModelTextBox.TextChanged += OnTextChanged;
		CustomTextBox.TextChanged += OnTextChanged;
		LeadRadioButton.Click += OnLeadButtonClicked;
		CastRadioButton.Click += OnCastButtonClicked;
		SwagedRadioButton.Click += OnSwagedButtonClicked;
		GasCheckRadioButton.Click += OnGasCheckButtonClicked;
		PlatedRadioButton.Click += OnPlatedButtonClicked;
		ShortJacketRadioButton.Click += OnShortJacketButtonClicked;
		JacketedRadioButton.Click += OnJacketedButtonClicked;
		FMJRadioButton.Click += OnFMJButtonClicked;
		TMJRadioButton.Click += OnTMJButtonClicked;
		RoundNoseRadioButton.Click += OnRoundNoseButtonClicked;
		HollowPointRadioButton.Click += OnHollowPointButtonClicked;
		WadCutterRadioButton.Click += OnWadCutterButtonClicked;
		SemiWadCutterRadioButton.Click += OnSemiWadCutterButtonClicked;
		FlatNoseRadioButton.Click += OnFlatNoseButtonClicked;
		FlatPointRadioButton.Click += OnFlatPointButtonClicked;
		SpirePointRadioButton.Click += OnSpirePointButtonClicked;
		TruncatedConeRadioButton.Click += OnTruncatedConeButtonClicked;
		BevelBaseRadioButton.Click += OnBevelBaseButtonClicked;
		BoatTailRadioButton.Click += OnBoatTailButtonClicked;
		FlatBaseRadioButton.Click += OnFlatBaseButtonClicked;
		HollowBaseRadioButton.Click += OnHollowBaseButtonClicked;
		MatchCheckBox.Click += OnCheckBoxClicked;
		CombatTargetCheckBox.Click += OnCheckBoxClicked;
		VarmintCheckBox.Click += OnCheckBoxClicked;
		HornetCheckBox.Click += OnCheckBoxClicked;
		CannelureCheckBox.Click += OnCheckBoxClicked;
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, BulletTypeCancelButton.Location.Y + BulletTypeCancelButton.Height + 20);
		foreach (object control in Controls)
		{
			if (control is GroupBox)
			{
				foreach (object control2 in (control as GroupBox).Controls)
				{
					if (control2 is RadioButton && strTypeString.Contains((string)(control2 as RadioButton).Tag))
					{
						(control2 as RadioButton).Checked = true;
					}
				}
			}
			if (control is RadioButton && strTypeString.Contains((string)(control as RadioButton).Tag))
			{
				(control as RadioButton).Checked = true;
			}
		}
		BuildResultString();
		SetStaticToolTips();
		ModelTextBox.Focus();
	}

	private void BuildResultString()
	{
		m_strResultString = "";
		if (LeadRadioButton.Checked)
		{
			m_strResultString = (string)LeadRadioButton.Tag;
		}
		if (CastRadioButton.Checked)
		{
			m_strResultString = (string)CastRadioButton.Tag;
		}
		if (SwagedRadioButton.Checked)
		{
			m_strResultString = (string)SwagedRadioButton.Tag;
		}
		if (GasCheckRadioButton.Checked)
		{
			m_strResultString += (string)GasCheckRadioButton.Tag;
		}
		if (PlatedRadioButton.Checked)
		{
			m_strResultString = (string)PlatedRadioButton.Tag;
		}
		if (ShortJacketRadioButton.Checked)
		{
			m_strResultString = (string)ShortJacketRadioButton.Tag;
		}
		if (JacketedRadioButton.Checked)
		{
			m_strResultString = (string)JacketedRadioButton.Tag;
		}
		if (FMJRadioButton.Checked)
		{
			m_strResultString = (string)FMJRadioButton.Tag;
		}
		if (TMJRadioButton.Checked)
		{
			m_strResultString = (string)TMJRadioButton.Tag;
		}
		if (RoundNoseRadioButton.Checked)
		{
			m_strResultString += (string)RoundNoseRadioButton.Tag;
		}
		if (HollowPointRadioButton.Checked)
		{
			m_strResultString += (string)HollowPointRadioButton.Tag;
		}
		if (WadCutterRadioButton.Checked)
		{
			m_strResultString += (string)WadCutterRadioButton.Tag;
		}
		if (SemiWadCutterRadioButton.Checked)
		{
			m_strResultString += (string)SemiWadCutterRadioButton.Tag;
		}
		if (FlatNoseRadioButton.Checked)
		{
			m_strResultString += (string)FlatNoseRadioButton.Tag;
		}
		if (FlatPointRadioButton.Checked)
		{
			m_strResultString += (string)FlatPointRadioButton.Tag;
		}
		if (SpirePointRadioButton.Checked)
		{
			m_strResultString += (string)SpirePointRadioButton.Tag;
		}
		if (TruncatedConeRadioButton.Checked)
		{
			m_strResultString += (string)TruncatedConeRadioButton.Tag;
		}
		if (BoatTailRadioButton.Checked)
		{
			m_strResultString += (string)BoatTailRadioButton.Tag;
		}
		if (BevelBaseRadioButton.Checked)
		{
			m_strResultString += (string)BevelBaseRadioButton.Tag;
		}
		if (FlatBaseRadioButton.Checked)
		{
			m_strResultString += (string)FlatBaseRadioButton.Tag;
		}
		if (HollowBaseRadioButton.Checked)
		{
			m_strResultString += (string)HollowBaseRadioButton.Tag;
		}
		if (HornetCheckBox.Checked)
		{
			if (m_strResultString.Length > 0)
			{
				m_strResultString += " ";
			}
			m_strResultString += (string)HornetCheckBox.Tag;
		}
		if (MatchCheckBox.Checked)
		{
			if (m_strResultString.Length > 0)
			{
				m_strResultString += " ";
			}
			m_strResultString += (string)MatchCheckBox.Tag;
		}
		if (CombatTargetCheckBox.Checked)
		{
			if (m_strResultString.Length > 0)
			{
				m_strResultString += " ";
			}
			m_strResultString += (string)CombatTargetCheckBox.Tag;
		}
		if (VarmintCheckBox.Checked)
		{
			if (m_strResultString.Length > 0)
			{
				m_strResultString += " ";
			}
			m_strResultString += (string)VarmintCheckBox.Tag;
		}
		if (ModelTextBox.Text.Length > 0)
		{
			if (m_strResultString.Length > 0)
			{
				m_strResultString += " - ";
			}
			m_strResultString += ModelTextBox.Text;
		}
		if (CustomTextBox.Text.Length > 0)
		{
			if (m_strResultString.Length > 0)
			{
				m_strResultString += " - ";
			}
			m_strResultString += CustomTextBox.Text;
		}
		if (CannelureCheckBox.Checked)
		{
			if (m_strResultString.Length > 0)
			{
				m_strResultString += " ";
			}
			m_strResultString += (string)CannelureCheckBox.Tag;
		}
		ResultLabel.Text = m_strResultString;
	}

	private void OnBevelBaseButtonClicked(object sender, EventArgs e)
	{
		BevelBaseRadioButton.Checked = !BevelBaseRadioButton.Checked;
		if (BevelBaseRadioButton.Checked)
		{
			BoatTailRadioButton.Checked = false;
			FlatBaseRadioButton.Checked = false;
			HollowBaseRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnBoatTailButtonClicked(object sender, EventArgs e)
	{
		BoatTailRadioButton.Checked = !BoatTailRadioButton.Checked;
		if (BoatTailRadioButton.Checked)
		{
			BevelBaseRadioButton.Checked = false;
			FlatBaseRadioButton.Checked = false;
			HollowBaseRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnCastButtonClicked(object sender, EventArgs e)
	{
		CastRadioButton.Checked = !CastRadioButton.Checked;
		if (CastRadioButton.Checked)
		{
			LeadRadioButton.Checked = false;
			SwagedRadioButton.Checked = false;
			PlatedRadioButton.Checked = false;
			JacketedRadioButton.Checked = false;
			FMJRadioButton.Checked = false;
			TMJRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnFlatBaseButtonClicked(object sender, EventArgs e)
	{
		FlatBaseRadioButton.Checked = !FlatBaseRadioButton.Checked;
		if (FlatBaseRadioButton.Checked)
		{
			BoatTailRadioButton.Checked = false;
			BevelBaseRadioButton.Checked = false;
			HollowBaseRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnFlatNoseButtonClicked(object sender, EventArgs e)
	{
		FlatNoseRadioButton.Checked = !FlatNoseRadioButton.Checked;
		if (FlatNoseRadioButton.Checked)
		{
			RoundNoseRadioButton.Checked = false;
			WadCutterRadioButton.Checked = false;
			SemiWadCutterRadioButton.Checked = false;
			FlatPointRadioButton.Checked = false;
			HollowPointRadioButton.Checked = false;
			SpirePointRadioButton.Checked = false;
			TruncatedConeRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnFlatPointButtonClicked(object sender, EventArgs e)
	{
		FlatPointRadioButton.Checked = !FlatPointRadioButton.Checked;
		if (FlatPointRadioButton.Checked)
		{
			WadCutterRadioButton.Checked = false;
			SemiWadCutterRadioButton.Checked = false;
			FlatNoseRadioButton.Checked = false;
			HollowPointRadioButton.Checked = false;
			SpirePointRadioButton.Checked = false;
			TruncatedConeRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnFMJButtonClicked(object sender, EventArgs e)
	{
		FMJRadioButton.Checked = !FMJRadioButton.Checked;
		if (FMJRadioButton.Checked)
		{
			LeadRadioButton.Checked = false;
			CastRadioButton.Checked = false;
			SwagedRadioButton.Checked = false;
			GasCheckRadioButton.Checked = false;
			PlatedRadioButton.Checked = false;
			ShortJacketRadioButton.Checked = false;
			JacketedRadioButton.Checked = false;
			TMJRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnGasCheckButtonClicked(object sender, EventArgs e)
	{
		GasCheckRadioButton.Checked = !GasCheckRadioButton.Checked;
		if (GasCheckRadioButton.Checked)
		{
			PlatedRadioButton.Checked = false;
			JacketedRadioButton.Checked = false;
			FMJRadioButton.Checked = false;
			TMJRadioButton.Checked = false;
			if (!LeadRadioButton.Checked && !CastRadioButton.Checked && !SwagedRadioButton.Checked)
			{
				LeadRadioButton.Checked = true;
			}
		}
		BuildResultString();
	}

	private void OnCheckBoxClicked(object sender, EventArgs e)
	{
		(sender as CheckBox).Checked = !(sender as CheckBox).Checked;
		BuildResultString();
	}

	private void OnHollowBaseButtonClicked(object sender, EventArgs e)
	{
		HollowBaseRadioButton.Checked = !HollowBaseRadioButton.Checked;
		if (HollowBaseRadioButton.Checked)
		{
			BoatTailRadioButton.Checked = false;
			BevelBaseRadioButton.Checked = false;
			FlatBaseRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnHollowPointButtonClicked(object sender, EventArgs e)
	{
		HollowPointRadioButton.Checked = !HollowPointRadioButton.Checked;
		if (HollowPointRadioButton.Checked)
		{
			RoundNoseRadioButton.Checked = false;
			WadCutterRadioButton.Checked = false;
			SemiWadCutterRadioButton.Checked = false;
			FlatPointRadioButton.Checked = false;
			FlatNoseRadioButton.Checked = false;
			SpirePointRadioButton.Checked = false;
			TruncatedConeRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnJacketedButtonClicked(object sender, EventArgs e)
	{
		JacketedRadioButton.Checked = !JacketedRadioButton.Checked;
		if (JacketedRadioButton.Checked)
		{
			LeadRadioButton.Checked = false;
			CastRadioButton.Checked = false;
			SwagedRadioButton.Checked = false;
			GasCheckRadioButton.Checked = false;
			ShortJacketRadioButton.Checked = false;
			PlatedRadioButton.Checked = false;
			FMJRadioButton.Checked = false;
			TMJRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnLeadButtonClicked(object sender, EventArgs e)
	{
		LeadRadioButton.Checked = !LeadRadioButton.Checked;
		if (LeadRadioButton.Checked)
		{
			CastRadioButton.Checked = false;
			SwagedRadioButton.Checked = false;
			PlatedRadioButton.Checked = false;
			JacketedRadioButton.Checked = false;
			FMJRadioButton.Checked = false;
			TMJRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnPlatedButtonClicked(object sender, EventArgs e)
	{
		PlatedRadioButton.Checked = !PlatedRadioButton.Checked;
		if (PlatedRadioButton.Checked)
		{
			LeadRadioButton.Checked = false;
			CastRadioButton.Checked = false;
			SwagedRadioButton.Checked = false;
			GasCheckRadioButton.Checked = false;
			ShortJacketRadioButton.Checked = false;
			JacketedRadioButton.Checked = false;
			FMJRadioButton.Checked = false;
			TMJRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnRadioButtonClicked(object sender, EventArgs e)
	{
		(sender as RadioButton).Checked = !(sender as RadioButton).Checked;
		BuildResultString();
	}

	private void OnRoundNoseButtonClicked(object sender, EventArgs e)
	{
		RoundNoseRadioButton.Checked = !RoundNoseRadioButton.Checked;
		if (RoundNoseRadioButton.Checked)
		{
			HollowPointRadioButton.Checked = false;
			WadCutterRadioButton.Checked = false;
			SemiWadCutterRadioButton.Checked = false;
			FlatNoseRadioButton.Checked = false;
			SpirePointRadioButton.Checked = false;
			TruncatedConeRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnSemiWadCutterButtonClicked(object sender, EventArgs e)
	{
		SemiWadCutterRadioButton.Checked = !SemiWadCutterRadioButton.Checked;
		if (SemiWadCutterRadioButton.Checked)
		{
			RoundNoseRadioButton.Checked = false;
			HollowPointRadioButton.Checked = false;
			WadCutterRadioButton.Checked = false;
			FlatPointRadioButton.Checked = false;
			FlatNoseRadioButton.Checked = false;
			SpirePointRadioButton.Checked = false;
			TruncatedConeRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnShortJacketButtonClicked(object sender, EventArgs e)
	{
		ShortJacketRadioButton.Checked = !ShortJacketRadioButton.Checked;
		if (ShortJacketRadioButton.Checked)
		{
			LeadRadioButton.Checked = false;
			CastRadioButton.Checked = false;
			SwagedRadioButton.Checked = false;
			GasCheckRadioButton.Checked = false;
			PlatedRadioButton.Checked = false;
			FMJRadioButton.Checked = false;
			JacketedRadioButton.Checked = false;
			TMJRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnSpirePointButtonClicked(object sender, EventArgs e)
	{
		SpirePointRadioButton.Checked = !SpirePointRadioButton.Checked;
		if (SpirePointRadioButton.Checked)
		{
			RoundNoseRadioButton.Checked = false;
			HollowPointRadioButton.Checked = false;
			SemiWadCutterRadioButton.Checked = false;
			FlatPointRadioButton.Checked = false;
			FlatNoseRadioButton.Checked = false;
			WadCutterRadioButton.Checked = false;
			TruncatedConeRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnSwagedButtonClicked(object sender, EventArgs e)
	{
		SwagedRadioButton.Checked = !SwagedRadioButton.Checked;
		if (SwagedRadioButton.Checked)
		{
			LeadRadioButton.Checked = false;
			CastRadioButton.Checked = false;
			PlatedRadioButton.Checked = false;
			JacketedRadioButton.Checked = false;
			FMJRadioButton.Checked = false;
			TMJRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnTextChanged(object sender, EventArgs e)
	{
		BuildResultString();
	}

	private void OnTMJButtonClicked(object sender, EventArgs e)
	{
		TMJRadioButton.Checked = !TMJRadioButton.Checked;
		if (TMJRadioButton.Checked)
		{
			LeadRadioButton.Checked = false;
			CastRadioButton.Checked = false;
			SwagedRadioButton.Checked = false;
			GasCheckRadioButton.Checked = false;
			PlatedRadioButton.Checked = false;
			ShortJacketRadioButton.Checked = false;
			JacketedRadioButton.Checked = false;
			FMJRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnTruncatedConeButtonClicked(object sender, EventArgs e)
	{
		TruncatedConeRadioButton.Checked = !TruncatedConeRadioButton.Checked;
		if (TruncatedConeRadioButton.Checked)
		{
			RoundNoseRadioButton.Checked = false;
			HollowPointRadioButton.Checked = false;
			SemiWadCutterRadioButton.Checked = false;
			FlatPointRadioButton.Checked = false;
			FlatNoseRadioButton.Checked = false;
			WadCutterRadioButton.Checked = false;
			SpirePointRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void OnWadCutterButtonClicked(object sender, EventArgs e)
	{
		WadCutterRadioButton.Checked = !WadCutterRadioButton.Checked;
		if (WadCutterRadioButton.Checked)
		{
			RoundNoseRadioButton.Checked = false;
			HollowPointRadioButton.Checked = false;
			SemiWadCutterRadioButton.Checked = false;
			FlatPointRadioButton.Checked = false;
			FlatNoseRadioButton.Checked = false;
			SpirePointRadioButton.Checked = false;
			TruncatedConeRadioButton.Checked = false;
		}
		BuildResultString();
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			ToolTip toolTip = new ToolTip();
			toolTip.ShowAlways = true;
			toolTip.RemoveAll();
			toolTip.SetToolTip(ModelTextBox, "Manufacturer specific model for this bullet.");
			ToolTip toolTip2 = new ToolTip();
			toolTip2.ShowAlways = true;
			toolTip2.RemoveAll();
			toolTip2.SetToolTip(ModelTextBox, "Any additional custom info you would like in the bullet's type description.");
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
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.CaliberLabel = new System.Windows.Forms.Label();
		this.FirearmTypeLabel = new System.Windows.Forms.Label();
		this.ManufacturerLabel = new System.Windows.Forms.Label();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.ShortJacketRadioButton = new System.Windows.Forms.RadioButton();
		this.TMJRadioButton = new System.Windows.Forms.RadioButton();
		this.PlatedRadioButton = new System.Windows.Forms.RadioButton();
		this.GasCheckRadioButton = new System.Windows.Forms.RadioButton();
		this.FMJRadioButton = new System.Windows.Forms.RadioButton();
		this.JacketedRadioButton = new System.Windows.Forms.RadioButton();
		this.SwagedRadioButton = new System.Windows.Forms.RadioButton();
		this.CastRadioButton = new System.Windows.Forms.RadioButton();
		this.LeadRadioButton = new System.Windows.Forms.RadioButton();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.FlatNoseRadioButton = new System.Windows.Forms.RadioButton();
		this.TruncatedConeRadioButton = new System.Windows.Forms.RadioButton();
		this.SemiWadCutterRadioButton = new System.Windows.Forms.RadioButton();
		this.WadCutterRadioButton = new System.Windows.Forms.RadioButton();
		this.HollowBaseRadioButton = new System.Windows.Forms.RadioButton();
		this.FlatBaseRadioButton = new System.Windows.Forms.RadioButton();
		this.BevelBaseRadioButton = new System.Windows.Forms.RadioButton();
		this.BoatTailRadioButton = new System.Windows.Forms.RadioButton();
		this.HollowPointRadioButton = new System.Windows.Forms.RadioButton();
		this.SpirePointRadioButton = new System.Windows.Forms.RadioButton();
		this.FlatPointRadioButton = new System.Windows.Forms.RadioButton();
		this.RoundNoseRadioButton = new System.Windows.Forms.RadioButton();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.CannelureCheckBox = new System.Windows.Forms.CheckBox();
		this.HornetCheckBox = new System.Windows.Forms.CheckBox();
		this.VarmintCheckBox = new System.Windows.Forms.CheckBox();
		this.CombatTargetCheckBox = new System.Windows.Forms.CheckBox();
		this.MatchCheckBox = new System.Windows.Forms.CheckBox();
		this.ResultLabel = new System.Windows.Forms.Label();
		this.BulletTypeOKButton = new System.Windows.Forms.Button();
		this.BulletTypeCancelButton = new System.Windows.Forms.Button();
		this.ModelTextBox = new CommonLib.Controls.cTextBox();
		this.CustomTextBox = new CommonLib.Controls.cTextBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label7 = new System.Windows.Forms.Label();
		this.GeneralGroupBox.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox3.SuspendLayout();
		this.groupBox4.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(208, 73);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label5";
		label.Size = new System.Drawing.Size(39, 13);
		label.TabIndex = 8;
		label.Text = "Model:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(4, 73);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(105, 13);
		label2.TabIndex = 6;
		label2.Text = "Manufacturer Part #:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(244, 49);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label4";
		label3.Size = new System.Drawing.Size(42, 13);
		label3.TabIndex = 4;
		label3.Text = "Caliber:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(36, 24);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label3";
		label4.Size = new System.Drawing.Size(71, 13);
		label4.TabIndex = 2;
		label4.Text = "Firearm Type:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(36, 49);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label1";
		label5.Size = new System.Drawing.Size(73, 13);
		label5.TabIndex = 0;
		label5.Text = "Manufacturer:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(4, 49);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(45, 13);
		label6.TabIndex = 4;
		label6.Text = "Custom:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(19, 418);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(40, 13);
		label7.TabIndex = 4;
		label7.Text = "Result:";
		this.GeneralGroupBox.Controls.Add(this.ModelTextBox);
		this.GeneralGroupBox.Controls.Add(label);
		this.GeneralGroupBox.Controls.Add(this.textBox1);
		this.GeneralGroupBox.Controls.Add(label2);
		this.GeneralGroupBox.Controls.Add(this.CaliberLabel);
		this.GeneralGroupBox.Controls.Add(label3);
		this.GeneralGroupBox.Controls.Add(this.FirearmTypeLabel);
		this.GeneralGroupBox.Controls.Add(label4);
		this.GeneralGroupBox.Controls.Add(this.ManufacturerLabel);
		this.GeneralGroupBox.Controls.Add(label5);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(10, 10);
		this.GeneralGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.GeneralGroupBox.Size = new System.Drawing.Size(418, 107);
		this.GeneralGroupBox.TabIndex = 0;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.textBox1.Location = new System.Drawing.Point(115, 71);
		this.textBox1.Margin = new System.Windows.Forms.Padding(2);
		this.textBox1.MaxLength = 35;
		this.textBox1.Name = "textBox1";
		this.textBox1.ReadOnly = true;
		this.textBox1.Size = new System.Drawing.Size(76, 19);
		this.textBox1.TabIndex = 4;
		this.textBox1.TabStop = false;
		this.CaliberLabel.Location = new System.Drawing.Point(290, 49);
		this.CaliberLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CaliberLabel.Name = "CaliberLabel";
		this.CaliberLabel.Size = new System.Drawing.Size(105, 14);
		this.CaliberLabel.TabIndex = 5;
		this.FirearmTypeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmTypeLabel.Location = new System.Drawing.Point(112, 24);
		this.FirearmTypeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmTypeLabel.Name = "FirearmTypeLabel";
		this.FirearmTypeLabel.Size = new System.Drawing.Size(105, 14);
		this.FirearmTypeLabel.TabIndex = 3;
		this.ManufacturerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ManufacturerLabel.Location = new System.Drawing.Point(112, 49);
		this.ManufacturerLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ManufacturerLabel.Name = "ManufacturerLabel";
		this.ManufacturerLabel.Size = new System.Drawing.Size(105, 14);
		this.ManufacturerLabel.TabIndex = 1;
		this.groupBox2.Controls.Add(this.ShortJacketRadioButton);
		this.groupBox2.Controls.Add(this.TMJRadioButton);
		this.groupBox2.Controls.Add(this.PlatedRadioButton);
		this.groupBox2.Controls.Add(this.GasCheckRadioButton);
		this.groupBox2.Controls.Add(this.FMJRadioButton);
		this.groupBox2.Controls.Add(this.JacketedRadioButton);
		this.groupBox2.Controls.Add(this.SwagedRadioButton);
		this.groupBox2.Controls.Add(this.CastRadioButton);
		this.groupBox2.Controls.Add(this.LeadRadioButton);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(10, 122);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox2.Size = new System.Drawing.Size(418, 82);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Construction";
		this.ShortJacketRadioButton.AutoCheck = false;
		this.ShortJacketRadioButton.AutoSize = true;
		this.ShortJacketRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShortJacketRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShortJacketRadioButton.Location = new System.Drawing.Point(7, 49);
		this.ShortJacketRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.ShortJacketRadioButton.Name = "ShortJacketRadioButton";
		this.ShortJacketRadioButton.Size = new System.Drawing.Size(85, 17);
		this.ShortJacketRadioButton.TabIndex = 5;
		this.ShortJacketRadioButton.TabStop = true;
		this.ShortJacketRadioButton.Tag = "SJ";
		this.ShortJacketRadioButton.Text = "Short Jacket";
		this.ShortJacketRadioButton.UseVisualStyleBackColor = true;
		this.TMJRadioButton.AutoCheck = false;
		this.TMJRadioButton.AutoSize = true;
		this.TMJRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TMJRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TMJRadioButton.Location = new System.Drawing.Point(302, 49);
		this.TMJRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.TMJRadioButton.Name = "TMJRadioButton";
		this.TMJRadioButton.Size = new System.Drawing.Size(113, 17);
		this.TMJRadioButton.TabIndex = 8;
		this.TMJRadioButton.TabStop = true;
		this.TMJRadioButton.Tag = "TMJ-";
		this.TMJRadioButton.Text = "Total Metal Jacket";
		this.TMJRadioButton.UseVisualStyleBackColor = true;
		this.PlatedRadioButton.AutoCheck = false;
		this.PlatedRadioButton.AutoSize = true;
		this.PlatedRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PlatedRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PlatedRadioButton.Location = new System.Drawing.Point(267, 24);
		this.PlatedRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.PlatedRadioButton.Name = "PlatedRadioButton";
		this.PlatedRadioButton.Size = new System.Drawing.Size(55, 17);
		this.PlatedRadioButton.TabIndex = 4;
		this.PlatedRadioButton.TabStop = true;
		this.PlatedRadioButton.Tag = "(P) ";
		this.PlatedRadioButton.Text = "Plated";
		this.PlatedRadioButton.UseVisualStyleBackColor = true;
		this.GasCheckRadioButton.AutoCheck = false;
		this.GasCheckRadioButton.AutoSize = true;
		this.GasCheckRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GasCheckRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.GasCheckRadioButton.Location = new System.Drawing.Point(170, 24);
		this.GasCheckRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.GasCheckRadioButton.Name = "GasCheckRadioButton";
		this.GasCheckRadioButton.Size = new System.Drawing.Size(78, 17);
		this.GasCheckRadioButton.TabIndex = 3;
		this.GasCheckRadioButton.TabStop = true;
		this.GasCheckRadioButton.Tag = "GC ";
		this.GasCheckRadioButton.Text = "Gas Check";
		this.GasCheckRadioButton.UseVisualStyleBackColor = true;
		this.FMJRadioButton.AutoCheck = false;
		this.FMJRadioButton.AutoSize = true;
		this.FMJRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FMJRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FMJRadioButton.Location = new System.Drawing.Point(170, 49);
		this.FMJRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.FMJRadioButton.Name = "FMJRadioButton";
		this.FMJRadioButton.Size = new System.Drawing.Size(134, 17);
		this.FMJRadioButton.TabIndex = 7;
		this.FMJRadioButton.TabStop = true;
		this.FMJRadioButton.Tag = "FMJ-";
		this.FMJRadioButton.Text = "Full Metal Jacket (FMJ)";
		this.FMJRadioButton.UseVisualStyleBackColor = true;
		this.JacketedRadioButton.AutoCheck = false;
		this.JacketedRadioButton.AutoSize = true;
		this.JacketedRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.JacketedRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.JacketedRadioButton.Location = new System.Drawing.Point(97, 49);
		this.JacketedRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.JacketedRadioButton.Name = "JacketedRadioButton";
		this.JacketedRadioButton.Size = new System.Drawing.Size(69, 17);
		this.JacketedRadioButton.TabIndex = 6;
		this.JacketedRadioButton.TabStop = true;
		this.JacketedRadioButton.Tag = "J";
		this.JacketedRadioButton.Text = "Jacketed";
		this.JacketedRadioButton.UseVisualStyleBackColor = true;
		this.SwagedRadioButton.AutoCheck = false;
		this.SwagedRadioButton.AutoSize = true;
		this.SwagedRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SwagedRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SwagedRadioButton.Location = new System.Drawing.Point(97, 24);
		this.SwagedRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.SwagedRadioButton.Name = "SwagedRadioButton";
		this.SwagedRadioButton.Size = new System.Drawing.Size(64, 17);
		this.SwagedRadioButton.TabIndex = 2;
		this.SwagedRadioButton.TabStop = true;
		this.SwagedRadioButton.Tag = "(LS) ";
		this.SwagedRadioButton.Text = "Swaged";
		this.SwagedRadioButton.UseVisualStyleBackColor = true;
		this.CastRadioButton.AutoCheck = false;
		this.CastRadioButton.AutoSize = true;
		this.CastRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CastRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CastRadioButton.Location = new System.Drawing.Point(52, 24);
		this.CastRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.CastRadioButton.Name = "CastRadioButton";
		this.CastRadioButton.Size = new System.Drawing.Size(46, 17);
		this.CastRadioButton.TabIndex = 1;
		this.CastRadioButton.TabStop = true;
		this.CastRadioButton.Tag = "(LC) ";
		this.CastRadioButton.Text = "Cast";
		this.CastRadioButton.UseVisualStyleBackColor = true;
		this.LeadRadioButton.AutoCheck = false;
		this.LeadRadioButton.AutoSize = true;
		this.LeadRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LeadRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LeadRadioButton.Location = new System.Drawing.Point(7, 24);
		this.LeadRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.LeadRadioButton.Name = "LeadRadioButton";
		this.LeadRadioButton.Size = new System.Drawing.Size(49, 17);
		this.LeadRadioButton.TabIndex = 0;
		this.LeadRadioButton.TabStop = true;
		this.LeadRadioButton.Tag = "(L) ";
		this.LeadRadioButton.Text = "Lead";
		this.LeadRadioButton.UseVisualStyleBackColor = true;
		this.groupBox3.Controls.Add(this.FlatNoseRadioButton);
		this.groupBox3.Controls.Add(this.TruncatedConeRadioButton);
		this.groupBox3.Controls.Add(this.SemiWadCutterRadioButton);
		this.groupBox3.Controls.Add(this.WadCutterRadioButton);
		this.groupBox3.Controls.Add(this.HollowBaseRadioButton);
		this.groupBox3.Controls.Add(this.FlatBaseRadioButton);
		this.groupBox3.Controls.Add(this.BevelBaseRadioButton);
		this.groupBox3.Controls.Add(this.BoatTailRadioButton);
		this.groupBox3.Controls.Add(this.HollowPointRadioButton);
		this.groupBox3.Controls.Add(this.SpirePointRadioButton);
		this.groupBox3.Controls.Add(this.FlatPointRadioButton);
		this.groupBox3.Controls.Add(this.RoundNoseRadioButton);
		this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox3.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox3.Location = new System.Drawing.Point(10, 209);
		this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox3.Size = new System.Drawing.Size(418, 103);
		this.groupBox3.TabIndex = 2;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "Shape";
		this.FlatNoseRadioButton.AutoCheck = false;
		this.FlatNoseRadioButton.AutoSize = true;
		this.FlatNoseRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FlatNoseRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FlatNoseRadioButton.Location = new System.Drawing.Point(7, 49);
		this.FlatNoseRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.FlatNoseRadioButton.Name = "FlatNoseRadioButton";
		this.FlatNoseRadioButton.Size = new System.Drawing.Size(70, 17);
		this.FlatNoseRadioButton.TabIndex = 4;
		this.FlatNoseRadioButton.TabStop = true;
		this.FlatNoseRadioButton.Tag = "FN";
		this.FlatNoseRadioButton.Text = "Flat Nose";
		this.FlatNoseRadioButton.UseVisualStyleBackColor = true;
		this.TruncatedConeRadioButton.AutoCheck = false;
		this.TruncatedConeRadioButton.AutoSize = true;
		this.TruncatedConeRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TruncatedConeRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TruncatedConeRadioButton.Location = new System.Drawing.Point(258, 49);
		this.TruncatedConeRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.TruncatedConeRadioButton.Name = "TruncatedConeRadioButton";
		this.TruncatedConeRadioButton.Size = new System.Drawing.Size(102, 17);
		this.TruncatedConeRadioButton.TabIndex = 7;
		this.TruncatedConeRadioButton.TabStop = true;
		this.TruncatedConeRadioButton.Tag = "TC";
		this.TruncatedConeRadioButton.Text = "Truncated Cone";
		this.TruncatedConeRadioButton.UseVisualStyleBackColor = true;
		this.SemiWadCutterRadioButton.AutoCheck = false;
		this.SemiWadCutterRadioButton.AutoSize = true;
		this.SemiWadCutterRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SemiWadCutterRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SemiWadCutterRadioButton.Location = new System.Drawing.Point(258, 24);
		this.SemiWadCutterRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.SemiWadCutterRadioButton.Name = "SemiWadCutterRadioButton";
		this.SemiWadCutterRadioButton.Size = new System.Drawing.Size(101, 17);
		this.SemiWadCutterRadioButton.TabIndex = 3;
		this.SemiWadCutterRadioButton.TabStop = true;
		this.SemiWadCutterRadioButton.Tag = "SWC ";
		this.SemiWadCutterRadioButton.Text = "Semi Wadcutter";
		this.SemiWadCutterRadioButton.UseVisualStyleBackColor = true;
		this.WadCutterRadioButton.AutoCheck = false;
		this.WadCutterRadioButton.AutoSize = true;
		this.WadCutterRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.WadCutterRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.WadCutterRadioButton.Location = new System.Drawing.Point(178, 24);
		this.WadCutterRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.WadCutterRadioButton.Name = "WadCutterRadioButton";
		this.WadCutterRadioButton.Size = new System.Drawing.Size(79, 17);
		this.WadCutterRadioButton.TabIndex = 2;
		this.WadCutterRadioButton.TabStop = true;
		this.WadCutterRadioButton.Tag = "WC ";
		this.WadCutterRadioButton.Text = "Wad Cutter";
		this.WadCutterRadioButton.UseVisualStyleBackColor = true;
		this.HollowBaseRadioButton.AutoCheck = false;
		this.HollowBaseRadioButton.AutoSize = true;
		this.HollowBaseRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HollowBaseRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.HollowBaseRadioButton.Location = new System.Drawing.Point(258, 73);
		this.HollowBaseRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.HollowBaseRadioButton.Name = "HollowBaseRadioButton";
		this.HollowBaseRadioButton.Size = new System.Drawing.Size(84, 17);
		this.HollowBaseRadioButton.TabIndex = 11;
		this.HollowBaseRadioButton.TabStop = true;
		this.HollowBaseRadioButton.Tag = "HB";
		this.HollowBaseRadioButton.Text = "Hollow Base";
		this.HollowBaseRadioButton.UseVisualStyleBackColor = true;
		this.FlatBaseRadioButton.AutoCheck = false;
		this.FlatBaseRadioButton.AutoSize = true;
		this.FlatBaseRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FlatBaseRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FlatBaseRadioButton.Location = new System.Drawing.Point(178, 73);
		this.FlatBaseRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.FlatBaseRadioButton.Name = "FlatBaseRadioButton";
		this.FlatBaseRadioButton.Size = new System.Drawing.Size(69, 17);
		this.FlatBaseRadioButton.TabIndex = 10;
		this.FlatBaseRadioButton.TabStop = true;
		this.FlatBaseRadioButton.Tag = "FB";
		this.FlatBaseRadioButton.Text = "Flat Base";
		this.FlatBaseRadioButton.UseVisualStyleBackColor = true;
		this.BevelBaseRadioButton.AutoCheck = false;
		this.BevelBaseRadioButton.AutoSize = true;
		this.BevelBaseRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BevelBaseRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BevelBaseRadioButton.Location = new System.Drawing.Point(92, 73);
		this.BevelBaseRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.BevelBaseRadioButton.Name = "BevelBaseRadioButton";
		this.BevelBaseRadioButton.Size = new System.Drawing.Size(79, 17);
		this.BevelBaseRadioButton.TabIndex = 9;
		this.BevelBaseRadioButton.TabStop = true;
		this.BevelBaseRadioButton.Tag = "BB";
		this.BevelBaseRadioButton.Text = "Bevel Base";
		this.BevelBaseRadioButton.UseVisualStyleBackColor = true;
		this.BoatTailRadioButton.AutoCheck = false;
		this.BoatTailRadioButton.AutoSize = true;
		this.BoatTailRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BoatTailRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BoatTailRadioButton.Location = new System.Drawing.Point(7, 73);
		this.BoatTailRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.BoatTailRadioButton.Name = "BoatTailRadioButton";
		this.BoatTailRadioButton.Size = new System.Drawing.Size(67, 17);
		this.BoatTailRadioButton.TabIndex = 8;
		this.BoatTailRadioButton.TabStop = true;
		this.BoatTailRadioButton.Tag = "BT";
		this.BoatTailRadioButton.Text = "Boat Tail";
		this.BoatTailRadioButton.UseVisualStyleBackColor = true;
		this.HollowPointRadioButton.AutoCheck = false;
		this.HollowPointRadioButton.AutoSize = true;
		this.HollowPointRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HollowPointRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.HollowPointRadioButton.Location = new System.Drawing.Point(92, 24);
		this.HollowPointRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.HollowPointRadioButton.Name = "HollowPointRadioButton";
		this.HollowPointRadioButton.Size = new System.Drawing.Size(84, 17);
		this.HollowPointRadioButton.TabIndex = 1;
		this.HollowPointRadioButton.TabStop = true;
		this.HollowPointRadioButton.Tag = "HP";
		this.HollowPointRadioButton.Text = "Hollow Point";
		this.HollowPointRadioButton.UseVisualStyleBackColor = true;
		this.SpirePointRadioButton.AutoCheck = false;
		this.SpirePointRadioButton.AutoSize = true;
		this.SpirePointRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SpirePointRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SpirePointRadioButton.Location = new System.Drawing.Point(178, 49);
		this.SpirePointRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.SpirePointRadioButton.Name = "SpirePointRadioButton";
		this.SpirePointRadioButton.Size = new System.Drawing.Size(76, 17);
		this.SpirePointRadioButton.TabIndex = 6;
		this.SpirePointRadioButton.TabStop = true;
		this.SpirePointRadioButton.Tag = "SP";
		this.SpirePointRadioButton.Text = "Spire Point";
		this.SpirePointRadioButton.UseVisualStyleBackColor = true;
		this.FlatPointRadioButton.AutoCheck = false;
		this.FlatPointRadioButton.AutoSize = true;
		this.FlatPointRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FlatPointRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FlatPointRadioButton.Location = new System.Drawing.Point(92, 49);
		this.FlatPointRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.FlatPointRadioButton.Name = "FlatPointRadioButton";
		this.FlatPointRadioButton.Size = new System.Drawing.Size(69, 17);
		this.FlatPointRadioButton.TabIndex = 5;
		this.FlatPointRadioButton.TabStop = true;
		this.FlatPointRadioButton.Tag = "FP";
		this.FlatPointRadioButton.Text = "Flat Point";
		this.FlatPointRadioButton.UseVisualStyleBackColor = true;
		this.RoundNoseRadioButton.AutoCheck = false;
		this.RoundNoseRadioButton.AutoSize = true;
		this.RoundNoseRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RoundNoseRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RoundNoseRadioButton.Location = new System.Drawing.Point(7, 24);
		this.RoundNoseRadioButton.Margin = new System.Windows.Forms.Padding(2);
		this.RoundNoseRadioButton.Name = "RoundNoseRadioButton";
		this.RoundNoseRadioButton.Size = new System.Drawing.Size(85, 17);
		this.RoundNoseRadioButton.TabIndex = 0;
		this.RoundNoseRadioButton.TabStop = true;
		this.RoundNoseRadioButton.Tag = "RN";
		this.RoundNoseRadioButton.Text = "Round Nose";
		this.RoundNoseRadioButton.UseVisualStyleBackColor = true;
		this.groupBox4.Controls.Add(this.CustomTextBox);
		this.groupBox4.Controls.Add(this.CannelureCheckBox);
		this.groupBox4.Controls.Add(this.HornetCheckBox);
		this.groupBox4.Controls.Add(this.VarmintCheckBox);
		this.groupBox4.Controls.Add(this.CombatTargetCheckBox);
		this.groupBox4.Controls.Add(this.MatchCheckBox);
		this.groupBox4.Controls.Add(label6);
		this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox4.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox4.Location = new System.Drawing.Point(10, 317);
		this.groupBox4.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox4.Size = new System.Drawing.Size(418, 78);
		this.groupBox4.TabIndex = 3;
		this.groupBox4.TabStop = false;
		this.groupBox4.Text = "Miscellaneous";
		this.CannelureCheckBox.AutoCheck = false;
		this.CannelureCheckBox.AutoSize = true;
		this.CannelureCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CannelureCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CannelureCheckBox.Location = new System.Drawing.Point(302, 24);
		this.CannelureCheckBox.Name = "CannelureCheckBox";
		this.CannelureCheckBox.Size = new System.Drawing.Size(74, 17);
		this.CannelureCheckBox.TabIndex = 4;
		this.CannelureCheckBox.Tag = "W/C";
		this.CannelureCheckBox.Text = "Cannelure";
		this.CannelureCheckBox.UseVisualStyleBackColor = true;
		this.HornetCheckBox.AutoCheck = false;
		this.HornetCheckBox.AutoSize = true;
		this.HornetCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HornetCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.HornetCheckBox.Location = new System.Drawing.Point(238, 25);
		this.HornetCheckBox.Name = "HornetCheckBox";
		this.HornetCheckBox.Size = new System.Drawing.Size(58, 17);
		this.HornetCheckBox.TabIndex = 3;
		this.HornetCheckBox.Tag = "Hornet";
		this.HornetCheckBox.Text = "Hornet";
		this.HornetCheckBox.UseVisualStyleBackColor = true;
		this.VarmintCheckBox.AutoCheck = false;
		this.VarmintCheckBox.AutoSize = true;
		this.VarmintCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.VarmintCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.VarmintCheckBox.Location = new System.Drawing.Point(171, 25);
		this.VarmintCheckBox.Name = "VarmintCheckBox";
		this.VarmintCheckBox.Size = new System.Drawing.Size(61, 17);
		this.VarmintCheckBox.TabIndex = 2;
		this.VarmintCheckBox.Tag = "Varmint";
		this.VarmintCheckBox.Text = "Varmint";
		this.VarmintCheckBox.UseVisualStyleBackColor = true;
		this.CombatTargetCheckBox.AutoCheck = false;
		this.CombatTargetCheckBox.AutoSize = true;
		this.CombatTargetCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CombatTargetCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CombatTargetCheckBox.Location = new System.Drawing.Point(69, 25);
		this.CombatTargetCheckBox.Name = "CombatTargetCheckBox";
		this.CombatTargetCheckBox.Size = new System.Drawing.Size(96, 17);
		this.CombatTargetCheckBox.TabIndex = 1;
		this.CombatTargetCheckBox.Tag = "Combat Target";
		this.CombatTargetCheckBox.Text = "Combat Target";
		this.CombatTargetCheckBox.UseVisualStyleBackColor = true;
		this.MatchCheckBox.AutoCheck = false;
		this.MatchCheckBox.AutoSize = true;
		this.MatchCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MatchCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MatchCheckBox.Location = new System.Drawing.Point(7, 25);
		this.MatchCheckBox.Name = "MatchCheckBox";
		this.MatchCheckBox.Size = new System.Drawing.Size(56, 17);
		this.MatchCheckBox.TabIndex = 0;
		this.MatchCheckBox.Tag = "Match";
		this.MatchCheckBox.Text = "Match";
		this.MatchCheckBox.UseVisualStyleBackColor = true;
		this.ResultLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ResultLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ResultLabel.Location = new System.Drawing.Point(63, 416);
		this.ResultLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ResultLabel.Name = "ResultLabel";
		this.ResultLabel.Size = new System.Drawing.Size(341, 19);
		this.ResultLabel.TabIndex = 5;
		this.BulletTypeOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.BulletTypeOKButton.Location = new System.Drawing.Point(146, 452);
		this.BulletTypeOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.BulletTypeOKButton.Name = "BulletTypeOKButton";
		this.BulletTypeOKButton.Size = new System.Drawing.Size(56, 19);
		this.BulletTypeOKButton.TabIndex = 4;
		this.BulletTypeOKButton.Text = "OK";
		this.BulletTypeOKButton.UseVisualStyleBackColor = true;
		this.BulletTypeCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.BulletTypeCancelButton.Location = new System.Drawing.Point(232, 452);
		this.BulletTypeCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.BulletTypeCancelButton.Name = "BulletTypeCancelButton";
		this.BulletTypeCancelButton.Size = new System.Drawing.Size(56, 19);
		this.BulletTypeCancelButton.TabIndex = 5;
		this.BulletTypeCancelButton.Text = "Cancel";
		this.BulletTypeCancelButton.UseVisualStyleBackColor = true;
		this.ModelTextBox.BackColor = System.Drawing.Color.LightPink;
		this.ModelTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ModelTextBox.Location = new System.Drawing.Point(252, 71);
		this.ModelTextBox.MaxLength = 30;
		this.ModelTextBox.Name = "ModelTextBox";
		this.ModelTextBox.Required = true;
		this.ModelTextBox.Size = new System.Drawing.Size(100, 20);
		this.ModelTextBox.TabIndex = 9;
		this.ModelTextBox.ToolTip = "";
		this.ModelTextBox.ValidChars = "";
		this.ModelTextBox.Value = "";
		this.CustomTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CustomTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CustomTextBox.Location = new System.Drawing.Point(54, 46);
		this.CustomTextBox.MaxLength = 30;
		this.CustomTextBox.Name = "CustomTextBox";
		this.CustomTextBox.Required = false;
		this.CustomTextBox.Size = new System.Drawing.Size(322, 20);
		this.CustomTextBox.TabIndex = 10;
		this.CustomTextBox.ToolTip = "";
		this.CustomTextBox.ValidChars = "";
		this.CustomTextBox.Value = "";
		base.AcceptButton = this.BulletTypeOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.BulletTypeCancelButton;
		base.ClientSize = new System.Drawing.Size(420, 469);
		base.ControlBox = false;
		base.Controls.Add(this.BulletTypeCancelButton);
		base.Controls.Add(this.BulletTypeOKButton);
		base.Controls.Add(this.ResultLabel);
		base.Controls.Add(label7);
		base.Controls.Add(this.groupBox4);
		base.Controls.Add(this.groupBox3);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.GeneralGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cBulletTypeForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Bullet Type Wizard";
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
