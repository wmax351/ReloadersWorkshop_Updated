using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Controls;

namespace ReloadersWorkShop;

public class cCaliberForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of firearm for which this caliber is designed.";

	private const string cm_strNameToolTip = "Name of this caliber.";

	private const string cm_strCrossUseToolTip = "Check this box if cartridges of this caliber can be used in both handguns and rifles.";

	private const string cm_strHeadStampToolTip = "HeadStamp description (or abbreviated name) of this caliber.";

	private const string cm_strPrimerSizeToolTip = "Size of the primer used in cartridges of this caliber.";

	private const string cm_strMagnumToolTip = "Indicates whether this is a magnum caliber.";

	private const string cm_strRimfireToolTip = "Indicates whether this is a rimfire caliber.";

	private const string cm_strPistolToolTip = "Indicates that this is a pistol caliber.";

	private const string cm_strRevolverToolTip = "Indicates that this is a revolver caliber.";

	private const string cm_strMinBulletDiameterToolTip = "Minimum bullet diameter of bullets usable for cartridges of this caliber.";

	private const string cm_strMaxBulletDiameterToolTip = "Maximum bullet diameter of bullets usable for cartridges of this caliber.";

	private const string cm_strMinBulletWeightToolTip = "Minimum bullet weight of bullets usable for cartridges of this caliber.";

	private const string cm_strMaxBulletWeightToolTip = "Maximum bullet weight of bullets usable for cartridges of this caliber.";

	private const string cm_strMinShotWeightToolTip = "Minimum shot weight for this shotgun caliber.";

	private const string cm_strMaxShotWeightToolTip = "Maximum shot weight for this shotgun caliber.";

	private const string cm_strCaseTrimLengthToolTip = "Length to which cases for cartridges of this caliber should be trimmed.";

	private const string cm_strMaxCaseLengthToolTip = "Maximum length of cases for cartridges of this caliber.";

	private const string cm_strMaxCOLToolTip = "Maximum Cartridge Overall Length (COAL) of cartridges in this caliber.";

	private const string cm_strMaxNeckDiameterToolTip = "Maximum neck diameter of cartridges of this caliber.";

	private const string cm_strSAAMIPDFToolTip = "Name of the SAAMI PDF file containg the drawing for cartridges of this caliber.\nYou do not need to specify the full URL, just the PDf file name.  You may leave the .pdf extension off as well.";

	private bool m_fChanged;

	private bool m_fInitialized;

	private cCaliber m_Caliber;

	private bool m_fViewOnly;

	private ToolTip m_FirearmTypeToolTip = new ToolTip();

	private ToolTip m_CrossUseToolTip = new ToolTip();

	private ToolTip m_PistolToolTip = new ToolTip();

	private ToolTip m_RevolverToolTip = new ToolTip();

	private ToolTip m_PrimerSizeToolTip = new ToolTip();

	private ToolTip m_MagnumToolTip = new ToolTip();

	private ToolTip m_RimfireToolTip = new ToolTip();

	private cDataFiles m_DataFiles;

	private IContainer components;

	private GroupBox GeneralGroupBox;

	private GroupBox groupBox2;

	private RadioButton RevolverRadioButton;

	private RadioButton PistolRadioButton;

	private cDoubleValueTextBox MinBulletDiameterTextBox;

	private cDoubleValueTextBox MaxBulletDiameterTextBox;

	private cDoubleValueTextBox MaxCaseLengthTextBox;

	private cDoubleValueTextBox CaseTrimLengthTextBox;

	private cDoubleValueTextBox MaxCOLTextBox;

	private cFirearmTypeCombo FirearmTypeCombo;

	private Label MaxBulletWeightMeasurementLabel;

	private Label MaxBulletWeightLabel;

	private Label MinBulletWeightMeasurementLabel;

	private Label MinBulletWeightLabel;

	private cDoubleValueTextBox MaxBulletWeightTextBox;

	private cDoubleValueTextBox MinBulletWeightTextBox;

	private Label MinCaseLengthLabel;

	private Label MinCaseLengthMeasurementLabel;

	private Label MaxCaseLengthMeasurementLabel;

	private Label MaxCaseLengthLabel;

	private Label MinBulletDiameterLabel;

	private Label MaxBulletDiameterLabel;

	private Label MaxBulletDiameterMeasurementLabel;

	private Label MinBulletDiameterMeasurementLabel;

	private Label MaxCOLLabel;

	private Label MaxCOLMeasurementLabel;

	private cTextBox NameTextBox;

	private cTextBox HeadStampTextBox;

	private CheckBox MagnumPrimerCheckBox;

	private CheckBox LargePrimerCheckBox;

	private CheckBox SmallPrimerCheckBox;

	private cDoubleValueTextBox MaxNeckDiameterTextBox;

	private Label MaxNeckDiameterMeasurementLabel;

	private Label MaxNeckDiameterLabel;

	private Button TestSAAMIPDFButton;

	private cCancelButton FormCancelButton;

	private cOKButton OKButton;

	private CheckBox RimfireCheckBox;

	private CheckBox CrossUseCheckBox;

	private cIntegerValueTextBox SAAMIPDFTextBox;

	public cCaliber Caliber => m_Caliber;

	private void OnBatchFieldsClicked(object sender, EventArgs e)
	{
		string name = string.IsNullOrEmpty(m_Caliber.Name) ? "this caliber" : m_Caliber.Name;
		cFieldVisibilityForm cFieldVisibilityForm2 = new cFieldVisibilityForm(name, m_Caliber.HiddenBatchFields);
		if (cFieldVisibilityForm2.ShowDialog(this) == DialogResult.OK)
		{
			m_Caliber.HiddenBatchFields = cFieldVisibilityForm2.HiddenFields;
		}
	}

	public cCaliberForm(cCaliber Caliber, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		if (Caliber == null)
		{
			if (m_fViewOnly)
			{
				return;
			}
			m_Caliber = new cCaliber();
			OKButton.ButtonType = cOKButton.eButtonTypes.Add;
		}
		else
		{
			m_Caliber = new cCaliber(Caliber);
			if (!m_fViewOnly)
			{
				OKButton.ButtonType = cOKButton.eButtonTypes.Update;
			}
			else
			{
				FormCancelButton.ButtonType = cCancelButton.eButtonTypes.Close;
			}
		}
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, FormCancelButton.Location.Y + FormCancelButton.Height + 20);
		if (!m_fViewOnly)
		{
			Button batchFieldsButton = new Button
			{
				Text = "Batch Fields...",
				Location = new Point(8, OKButton.Location.Y - 1),
				Size = new Size(82, 25)
			};
			batchFieldsButton.Click += OnBatchFieldsClicked;
			Controls.Add(batchFieldsButton);
			FirearmTypeCombo.SelectedIndexChanged += OnFirearmTypeChanged;
			NameTextBox.TextChanged += OnNameChanged;
			HeadStampTextBox.TextChanged += OnHeadStampChanged;
			CrossUseCheckBox.Click += OnCrossUseClicked;
			PistolRadioButton.Click += OnPistolClicked;
			RevolverRadioButton.Click += OnRevolverClicked;
			SmallPrimerCheckBox.Click += OnSmallPrimerClicked;
			LargePrimerCheckBox.Click += OnLargePrimerClicked;
			MagnumPrimerCheckBox.Click += OnMagnumClicked;
			RimfireCheckBox.Click += OnRimfireClicked;
			CaseTrimLengthTextBox.TextChanged += OnCaseTrimLengthChanged;
			MaxBulletDiameterTextBox.TextChanged += OnMaxBulletDiameterChanged;
			MaxBulletWeightTextBox.TextChanged += OnMaxBulletWeightChanged;
			MaxCaseLengthTextBox.TextChanged += OnMaxCaseLengthChanged;
			MaxCOLTextBox.TextChanged += OnMaxCOLChanged;
			MinBulletDiameterTextBox.TextChanged += OnMinBulletDiameterChanged;
			MinBulletWeightTextBox.TextChanged += OnMinBulletWeightChanged;
			MaxNeckDiameterTextBox.TextChanged += OnMaxNeckDiameterChanged;
			SAAMIPDFTextBox.TextChanged += OnSAAMIPDFChanged;
			TestSAAMIPDFButton.Click += OnTestSAAMIPDFClicked;
		}
		else
		{
			FirearmTypeCombo.Enabled = false;
			NameTextBox.ReadOnly = true;
			HeadStampTextBox.ReadOnly = true;
			SmallPrimerCheckBox.Enabled = false;
			LargePrimerCheckBox.Enabled = false;
			MagnumPrimerCheckBox.Enabled = false;
			MinBulletDiameterTextBox.ReadOnly = true;
			MaxBulletDiameterTextBox.ReadOnly = true;
			MinBulletWeightTextBox.ReadOnly = true;
			MaxBulletWeightTextBox.ReadOnly = true;
			CaseTrimLengthTextBox.ReadOnly = true;
			MaxCaseLengthTextBox.ReadOnly = true;
			MaxCOLTextBox.ReadOnly = true;
			MaxNeckDiameterTextBox.ReadOnly = true;
			SAAMIPDFTextBox.ReadOnly = true;
			OKButton.Visible = false;
		}
		SetInputParameters();
		SetStaticToolTips();
		PopulateCaliberData();
		if (FirearmTypeCombo.Value != cFirearm.eFireArmType.Rifle && FirearmTypeCombo.Value != cFirearm.eFireArmType.Handgun)
		{
			MaxNeckDiameterLabel.Visible = false;
			MaxNeckDiameterTextBox.Visible = false;
			MaxNeckDiameterMeasurementLabel.Visible = false;
		}
		string text;
		if (Caliber == null)
		{
			text = "Add";
		}
		else if (!m_fViewOnly)
		{
			text = "Edit";
		}
		else
		{
			text = "View";
			int num = Size.Width / 2 - FormCancelButton.Width / 2;
			FormCancelButton.Location = new Point(num, FormCancelButton.Location.Y);
			FormCancelButton.Text = "Close";
		}
		text += " Caliber";
		Text = text;
		ConfigureFirearmType();
		if (!m_fViewOnly)
		{
			UpdateButtons();
			FirearmTypeCombo.Focus();
		}
		else
		{
			FormCancelButton.Focus();
		}
		m_fInitialized = true;
		UpdateButtons();
	}

	private void ConfigureFirearmType()
	{
		int num = 0;
		string text = "";
		Graphics graphics = Graphics.FromHwnd(MinBulletWeightLabel.Handle);
		switch (m_Caliber.FirearmType)
		{
		case cFirearm.eFireArmType.Handgun:
		case cFirearm.eFireArmType.Rifle:
			MinBulletDiameterLabel.Visible = true;
			MinBulletDiameterTextBox.Visible = true;
			MinBulletDiameterMeasurementLabel.Visible = true;
			MaxBulletDiameterLabel.Visible = true;
			MaxBulletDiameterTextBox.Visible = true;
			MaxBulletDiameterMeasurementLabel.Visible = true;
			MaxCOLLabel.Visible = true;
			MaxCOLTextBox.Visible = true;
			MaxCOLMeasurementLabel.Visible = true;
			MinBulletWeightTextBox.ToolTip = "Minimum bullet weight of bullets usable for cartridges of this caliber.";
			MaxBulletWeightTextBox.ToolTip = "Maximum bullet weight of bullets usable for cartridges of this caliber.";
			num = MinBulletWeightLabel.Location.X + (int)graphics.MeasureString(MinBulletWeightLabel.Text, MinBulletWeightLabel.Font).Width;
			text = "Min Bullet Weight: ";
			num -= (int)graphics.MeasureString(text, MinBulletWeightLabel.Font).Width;
			MinBulletWeightLabel.Text = text;
			MinBulletWeightLabel.Location = new Point(num, MinBulletWeightLabel.Location.Y);
			num = MaxBulletWeightLabel.Location.X + (int)graphics.MeasureString(MaxBulletWeightLabel.Text, MaxBulletWeightLabel.Font).Width;
			text = "Max Bullet Weight: ";
			num -= (int)graphics.MeasureString(text, MaxBulletWeightLabel.Font).Width;
			MaxBulletWeightLabel.Text = text;
			MaxBulletWeightLabel.Location = new Point(num, MaxBulletWeightLabel.Location.Y);
			num = MinCaseLengthLabel.Location.X + (int)graphics.MeasureString(MinCaseLengthLabel.Text, MinCaseLengthLabel.Font).Width;
			text = "Case Trim Length: ";
			num -= (int)graphics.MeasureString(text, MinCaseLengthLabel.Font).Width;
			MinCaseLengthLabel.Text = text;
			MinCaseLengthLabel.Location = new Point(num, MinCaseLengthLabel.Location.Y);
			num = MaxCaseLengthLabel.Location.X + (int)graphics.MeasureString(MaxCaseLengthLabel.Text, MaxCaseLengthLabel.Font).Width;
			text = "Max Case Length: ";
			num -= (int)graphics.MeasureString(text, MaxCaseLengthLabel.Font).Width;
			MaxCaseLengthLabel.Text = text;
			MaxCaseLengthLabel.Location = new Point(num, MaxCaseLengthLabel.Location.Y);
			break;
		case cFirearm.eFireArmType.Shotgun:
			MinBulletDiameterLabel.Visible = false;
			MinBulletDiameterTextBox.Visible = false;
			MinBulletDiameterMeasurementLabel.Visible = false;
			MaxBulletDiameterLabel.Visible = false;
			MaxBulletDiameterTextBox.Visible = false;
			MaxBulletDiameterMeasurementLabel.Visible = false;
			MaxCOLLabel.Visible = false;
			MaxCOLTextBox.Visible = false;
			MaxCOLMeasurementLabel.Visible = false;
			MinBulletWeightTextBox.ToolTip = "Minimum shot weight for this shotgun caliber.";
			MaxBulletWeightTextBox.ToolTip = "Maximum shot weight for this shotgun caliber.";
			num = MinBulletWeightLabel.Location.X + (int)graphics.MeasureString(MinBulletWeightLabel.Text, MinBulletWeightLabel.Font).Width;
			text = "Min Shot Weight: ";
			num -= (int)graphics.MeasureString(text, MinBulletWeightLabel.Font).Width;
			MinBulletWeightLabel.Text = text;
			MinBulletWeightLabel.Location = new Point(num, MinBulletWeightLabel.Location.Y);
			cDataFiles.SetMetricLabel(MinBulletWeightMeasurementLabel, cDataFiles.eDataType.ShotWeight);
			cDataFiles.SetInputParameters(MinBulletWeightTextBox, cDataFiles.eDataType.ShotWeight);
			num = MaxBulletWeightLabel.Location.X + (int)graphics.MeasureString(MaxBulletWeightLabel.Text, MaxBulletWeightLabel.Font).Width;
			text = "Max Shot Weight: ";
			num -= (int)graphics.MeasureString(text, MaxBulletWeightLabel.Font).Width;
			MaxBulletWeightLabel.Text = text;
			MaxBulletWeightLabel.Location = new Point(num, MaxBulletWeightLabel.Location.Y);
			cDataFiles.SetMetricLabel(MaxBulletWeightMeasurementLabel, cDataFiles.eDataType.ShotWeight);
			cDataFiles.SetInputParameters(MaxBulletWeightTextBox, cDataFiles.eDataType.ShotWeight);
			num = MinCaseLengthLabel.Location.X + (int)graphics.MeasureString(MinCaseLengthLabel.Text, MinCaseLengthLabel.Font).Width;
			text = "Min Shell Length: ";
			num -= (int)graphics.MeasureString(text, MinCaseLengthLabel.Font).Width;
			MinCaseLengthLabel.Text = text;
			MinCaseLengthLabel.Location = new Point(num, MinCaseLengthLabel.Location.Y);
			num = MaxCaseLengthLabel.Location.X + (int)graphics.MeasureString(MaxCaseLengthLabel.Text, MaxCaseLengthLabel.Font).Width;
			text = "Max Shell Length: ";
			num -= (int)graphics.MeasureString(text, MaxCaseLengthLabel.Font).Width;
			MaxCaseLengthLabel.Text = text;
			MaxCaseLengthLabel.Location = new Point(num, MaxCaseLengthLabel.Location.Y);
			break;
		}
		switch (m_Caliber.FirearmType)
		{
		case cFirearm.eFireArmType.Handgun:
		case cFirearm.eFireArmType.Rifle:
			MinBulletDiameterLabel.Enabled = true;
			MinBulletDiameterTextBox.Enabled = true;
			MinBulletDiameterMeasurementLabel.Enabled = true;
			MaxBulletDiameterLabel.Enabled = true;
			MaxBulletDiameterTextBox.Enabled = true;
			MaxBulletDiameterMeasurementLabel.Enabled = true;
			MinBulletWeightTextBox.MinValue = cBullet.MinBulletWeight;
			MinBulletWeightTextBox.MaxValue = cBullet.MaxBulletWeight;
			break;
		case cFirearm.eFireArmType.Shotgun:
			MinBulletDiameterLabel.Enabled = false;
			MinBulletDiameterTextBox.Enabled = false;
			MinBulletDiameterMeasurementLabel.Enabled = false;
			MaxBulletDiameterLabel.Enabled = false;
			MaxBulletDiameterTextBox.Enabled = false;
			MaxBulletDiameterMeasurementLabel.Enabled = false;
			MaxCOLLabel.Enabled = false;
			MaxCOLTextBox.Enabled = false;
			MaxCOLMeasurementLabel.Enabled = false;
			MinBulletWeightTextBox.MinValue = 0.1;
			MinBulletWeightTextBox.MaxValue = 10.0;
			break;
		}
		SetInputParameters();
	}

	private void OnCaseTrimLengthChanged(object sender, EventArgs e)
	{
		if (!m_fInitialized)
		{
			return;
		}
		if (MaxCOLTextBox.Value < CaseTrimLengthTextBox.Value)
		{
			MaxCOLTextBox.Value = CaseTrimLengthTextBox.Value;
		}
		if (m_Caliber.FirearmType != cFirearm.eFireArmType.Shotgun)
		{
			if (MaxCaseLengthTextBox.Value < CaseTrimLengthTextBox.Value + cDataFiles.StandardToMetric(0.005, cDataFiles.eDataType.Dimension))
			{
				MaxCaseLengthTextBox.Value = CaseTrimLengthTextBox.Value + cDataFiles.StandardToMetric(0.005, cDataFiles.eDataType.Dimension);
			}
			MaxCOLTextBox.MinValue = CaseTrimLengthTextBox.Value;
			MaxCOLTextBox.MaxValue = MaxCOLTextBox.MinValue + cDataFiles.StandardToMetric(1.5, cDataFiles.eDataType.Dimension);
			m_Caliber.MaxCOL = cDataFiles.MetricToStandard(MaxCOLTextBox.Value, cDataFiles.eDataType.Dimension);
		}
		else
		{
			if (MaxCaseLengthTextBox.Value < CaseTrimLengthTextBox.Value)
			{
				MaxCaseLengthTextBox.Value = CaseTrimLengthTextBox.Value;
			}
			MaxCOLTextBox.MinValue = 0.0;
			m_Caliber.MaxCOL = 0.0;
		}
		MaxCaseLengthTextBox.MinValue = CaseTrimLengthTextBox.Value;
		MaxCaseLengthTextBox.MaxValue = MaxCaseLengthTextBox.MinValue + cDataFiles.StandardToMetric(0.02, cDataFiles.eDataType.Dimension);
		m_Caliber.CaseTrimLength = cDataFiles.MetricToStandard(CaseTrimLengthTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Caliber.MaxCaseLength = cDataFiles.MetricToStandard(MaxCaseLengthTextBox.Value, cDataFiles.eDataType.Dimension);
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnCrossUseClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			CrossUseCheckBox.Checked = !CrossUseCheckBox.Checked;
			m_Caliber.CrossUse = CrossUseCheckBox.Checked;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnFirearmTypeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && m_Caliber.FirearmType != FirearmTypeCombo.Value)
		{
			m_Caliber.FirearmType = FirearmTypeCombo.Value;
			if (FirearmTypeCombo.Value == cFirearm.eFireArmType.Handgun)
			{
				PistolRadioButton.Checked = m_Caliber.Pistol;
				RevolverRadioButton.Checked = !m_Caliber.Pistol;
			}
			if (m_Caliber.FirearmType == cFirearm.eFireArmType.Shotgun)
			{
				MaxNeckDiameterLabel.Visible = false;
				MaxNeckDiameterTextBox.Visible = false;
				MaxNeckDiameterMeasurementLabel.Visible = false;
			}
			else
			{
				MaxNeckDiameterLabel.Visible = true;
				MaxNeckDiameterTextBox.Visible = true;
				MaxNeckDiameterMeasurementLabel.Visible = true;
			}
			ConfigureFirearmType();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnHeadStampChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Caliber.HeadStamp = HeadStampTextBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnLargePrimerClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			LargePrimerCheckBox.Checked = !LargePrimerCheckBox.Checked;
			m_Caliber.LargePrimer = LargePrimerCheckBox.Checked;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnMagnumClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			MagnumPrimerCheckBox.Checked = !MagnumPrimerCheckBox.Checked;
			m_Caliber.MagnumPrimer = MagnumPrimerCheckBox.Checked;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnMaxBulletDiameterChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Caliber.MaxBulletDiameter = cDataFiles.MetricToStandard(MaxBulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnMaxBulletWeightChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Caliber.MaxBulletWeight = cDataFiles.MetricToStandard(MaxBulletWeightTextBox.Value, cDataFiles.eDataType.BulletWeight);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnMaxCaseLengthChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			MaxCOLTextBox.MinValue = MaxCaseLengthTextBox.Value;
			m_Caliber.MaxCaseLength = cDataFiles.MetricToStandard(MaxCaseLengthTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnMaxCOLChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Caliber.MaxCOL = cDataFiles.MetricToStandard(MaxCOLTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnMaxNeckDiameterChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Caliber.MaxNeckDiameter = cDataFiles.MetricToStandard(MaxNeckDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnMinBulletDiameterChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			MaxBulletDiameterTextBox.MinValue = MinBulletDiameterTextBox.Value;
			m_Caliber.MinBulletDiameter = cDataFiles.MetricToStandard(MinBulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnMinBulletWeightChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			MaxBulletWeightTextBox.MinValue = MinBulletWeightTextBox.Value;
			m_Caliber.MinBulletWeight = cDataFiles.MetricToStandard(MinBulletWeightTextBox.Value, cDataFiles.eDataType.BulletWeight);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnNameChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Caliber.Name = NameTextBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnPistolClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			PistolRadioButton.Checked = !PistolRadioButton.Checked;
			RevolverRadioButton.Checked = !PistolRadioButton.Checked;
			m_Caliber.Pistol = PistolRadioButton.Checked;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnRevolverClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			RevolverRadioButton.Checked = !RevolverRadioButton.Checked;
			PistolRadioButton.Checked = !RevolverRadioButton.Checked;
			m_Caliber.Pistol = PistolRadioButton.Checked;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnRimfireClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			RimfireCheckBox.Checked = !RimfireCheckBox.Checked;
			m_Caliber.Rimfire = RimfireCheckBox.Checked;
			if (m_Caliber.Rimfire)
			{
				m_Caliber.SmallPrimer = false;
				m_Caliber.LargePrimer = false;
				m_Caliber.MagnumPrimer = false;
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnSAAMIPDFChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Caliber.SAAMIPDFPage = SAAMIPDFTextBox.Value;
			m_Caliber.SAAMIPDF = null;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnSmallPrimerClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			SmallPrimerCheckBox.Checked = !SmallPrimerCheckBox.Checked;
			m_Caliber.SmallPrimer = SmallPrimerCheckBox.Checked;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnTestSAAMIPDFClicked(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			cCaliber.ShowSAAMIPDF(m_DataFiles, m_Caliber);
			UpdateButtons();
		}
	}

	private void PopulateCaliberData()
	{
		FirearmTypeCombo.Value = m_Caliber.FirearmType;
		NameTextBox.Value = m_Caliber.Name;
		HeadStampTextBox.Value = m_Caliber.HeadStamp;
		if (m_Caliber.SAAMIPDFPage == 0 && !string.IsNullOrEmpty(m_Caliber.SAAMIPDF))
		{
			m_Caliber.SAAMIPDFPage = 3;
		}
		SAAMIPDFTextBox.Value = m_Caliber.SAAMIPDFPage;
		PistolRadioButton.Checked = m_Caliber.Pistol;
		RevolverRadioButton.Checked = !m_Caliber.Pistol;
		SmallPrimerCheckBox.Checked = m_Caliber.SmallPrimer;
		LargePrimerCheckBox.Checked = m_Caliber.LargePrimer;
		MagnumPrimerCheckBox.Checked = m_Caliber.MagnumPrimer;
		RimfireCheckBox.Checked = m_Caliber.Rimfire;
		MinBulletDiameterTextBox.Value = cDataFiles.StandardToMetric(m_Caliber.MinBulletDiameter, cDataFiles.eDataType.Dimension);
		MaxBulletDiameterTextBox.Value = cDataFiles.StandardToMetric(m_Caliber.MaxBulletDiameter, cDataFiles.eDataType.Dimension);
		MinBulletWeightTextBox.Value = cDataFiles.StandardToMetric(m_Caliber.MinBulletWeight, cDataFiles.eDataType.BulletWeight);
		MaxBulletWeightTextBox.Value = cDataFiles.StandardToMetric(m_Caliber.MaxBulletWeight, cDataFiles.eDataType.BulletWeight);
		CaseTrimLengthTextBox.Value = cDataFiles.StandardToMetric(m_Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension);
		MaxCaseLengthTextBox.Value = cDataFiles.StandardToMetric(m_Caliber.MaxCaseLength, cDataFiles.eDataType.Dimension);
		MaxNeckDiameterTextBox.Value = cDataFiles.StandardToMetric(m_Caliber.MaxNeckDiameter, cDataFiles.eDataType.Dimension);
		MaxCOLTextBox.Value = cDataFiles.StandardToMetric(m_Caliber.MaxCOL, cDataFiles.eDataType.Dimension);
	}

	private void SetInputParameters()
	{
		cDataFiles.SetMetricLabel(MinBulletDiameterMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(MaxBulletDiameterMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(MinBulletWeightMeasurementLabel, (m_Caliber.FirearmType != cFirearm.eFireArmType.Shotgun) ? cDataFiles.eDataType.BulletWeight : cDataFiles.eDataType.ShotWeight);
		cDataFiles.SetMetricLabel(MaxBulletWeightMeasurementLabel, (m_Caliber.FirearmType != cFirearm.eFireArmType.Shotgun) ? cDataFiles.eDataType.BulletWeight : cDataFiles.eDataType.ShotWeight);
		cDataFiles.SetMetricLabel(MinCaseLengthMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(MaxCaseLengthMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(MaxCOLMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(MaxNeckDiameterMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(MinBulletDiameterTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(MaxBulletDiameterTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(MaxBulletWeightTextBox, (m_Caliber.FirearmType != cFirearm.eFireArmType.Shotgun) ? cDataFiles.eDataType.BulletWeight : cDataFiles.eDataType.ShotWeight);
		cDataFiles.SetInputParameters(MinBulletWeightTextBox, (m_Caliber.FirearmType != cFirearm.eFireArmType.Shotgun) ? cDataFiles.eDataType.BulletWeight : cDataFiles.eDataType.ShotWeight);
		cDataFiles.SetInputParameters(CaseTrimLengthTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(MaxCOLTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(MaxCaseLengthTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(MaxNeckDiameterTextBox, cDataFiles.eDataType.Dimension);
	}

	private void SetMinMax()
	{
		MinBulletDiameterTextBox.MinValue = cDataFiles.StandardToMetric(0.17, cDataFiles.eDataType.Dimension);
		MinBulletDiameterTextBox.MaxValue = cDataFiles.StandardToMetric(0.6, cDataFiles.eDataType.Dimension);
		MaxBulletDiameterTextBox.MinValue = MinBulletDiameterTextBox.Value;
		MaxBulletDiameterTextBox.MaxValue = cDataFiles.StandardToMetric(0.6, cDataFiles.eDataType.Dimension);
		MinBulletWeightTextBox.MinValue = cDataFiles.StandardToMetric((m_Caliber.FirearmType == cFirearm.eFireArmType.Shotgun) ? 0.1 : cBullet.MinBulletWeight, (m_Caliber.FirearmType != cFirearm.eFireArmType.Shotgun) ? cDataFiles.eDataType.BulletWeight : cDataFiles.eDataType.ShotWeight);
		MinBulletWeightTextBox.MaxValue = cDataFiles.StandardToMetric((m_Caliber.FirearmType == cFirearm.eFireArmType.Shotgun) ? 10.0 : cBullet.MaxBulletWeight, (m_Caliber.FirearmType != cFirearm.eFireArmType.Shotgun) ? cDataFiles.eDataType.BulletWeight : cDataFiles.eDataType.ShotWeight);
		MaxBulletWeightTextBox.MinValue = MinBulletWeightTextBox.Value;
		MaxBulletWeightTextBox.MaxValue = cDataFiles.StandardToMetric((m_Caliber.FirearmType == cFirearm.eFireArmType.Shotgun) ? 10.0 : cBullet.MaxBulletWeight, (m_Caliber.FirearmType != cFirearm.eFireArmType.Shotgun) ? cDataFiles.eDataType.BulletWeight : cDataFiles.eDataType.ShotWeight);
		CaseTrimLengthTextBox.MinValue = cDataFiles.StandardToMetric(0.5, cDataFiles.eDataType.Dimension);
		CaseTrimLengthTextBox.MaxValue = MaxCaseLengthTextBox.Value;
		MaxCaseLengthTextBox.MinValue = CaseTrimLengthTextBox.Value;
		MaxCaseLengthTextBox.MaxValue = cDataFiles.StandardToMetric(4.0, cDataFiles.eDataType.Dimension);
		MaxCOLTextBox.MinValue = CaseTrimLengthTextBox.Value;
		MaxCOLTextBox.MaxValue = cDataFiles.StandardToMetric(6.0, cDataFiles.eDataType.Dimension);
		if (MaxNeckDiameterTextBox.Value != 0.0)
		{
			MaxNeckDiameterTextBox.MinValue = MaxBulletDiameterTextBox.Value;
		}
		else
		{
			MaxNeckDiameterTextBox.MinValue = 0.0;
		}
		MaxNeckDiameterTextBox.MaxValue = MaxBulletDiameterTextBox.Value + cDataFiles.StandardToMetric(0.05, cDataFiles.eDataType.Dimension);
	}

	private void SetStaticToolTips()
	{
		OKButton.ShowToolTips = m_DataFiles.Preferences.ToolTips;
		FormCancelButton.ShowToolTips = m_DataFiles.Preferences.ToolTips;
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_FirearmTypeToolTip.RemoveAll();
			m_FirearmTypeToolTip.SetToolTip(FirearmTypeCombo, "Type of firearm for which this caliber is designed.");
			NameTextBox.ToolTip = (m_DataFiles.Preferences.ToolTips ? "Name of this caliber." : "");
			HeadStampTextBox.ToolTip = (m_DataFiles.Preferences.ToolTips ? "HeadStamp description (or abbreviated name) of this caliber." : "");
			m_CrossUseToolTip.ShowAlways = true;
			m_CrossUseToolTip.RemoveAll();
			m_CrossUseToolTip.SetToolTip(CrossUseCheckBox, "Check this box if cartridges of this caliber can be used in both handguns and rifles.");
			m_PistolToolTip.ShowAlways = true;
			m_PistolToolTip.RemoveAll();
			m_PistolToolTip.SetToolTip(PistolRadioButton, "Indicates that this is a pistol caliber.");
			m_RevolverToolTip.ShowAlways = true;
			m_RevolverToolTip.RemoveAll();
			m_RevolverToolTip.SetToolTip(RevolverRadioButton, "Indicates that this is a revolver caliber.");
			m_PrimerSizeToolTip.ShowAlways = true;
			m_PrimerSizeToolTip.RemoveAll();
			m_PrimerSizeToolTip.SetToolTip(SmallPrimerCheckBox, "Size of the primer used in cartridges of this caliber.");
			m_PrimerSizeToolTip.SetToolTip(LargePrimerCheckBox, "Size of the primer used in cartridges of this caliber.");
			m_MagnumToolTip.ShowAlways = true;
			m_MagnumToolTip.RemoveAll();
			m_MagnumToolTip.SetToolTip(MagnumPrimerCheckBox, "Indicates whether this is a magnum caliber.");
			m_RimfireToolTip.ShowAlways = true;
			m_RimfireToolTip.RemoveAll();
			m_RimfireToolTip.SetToolTip(RimfireCheckBox, "Indicates whether this is a rimfire caliber.");
			MinBulletDiameterTextBox.ToolTip = "Minimum bullet diameter of bullets usable for cartridges of this caliber.";
			MaxBulletDiameterTextBox.ToolTip = "Maximum bullet diameter of bullets usable for cartridges of this caliber.";
			MinBulletWeightTextBox.ToolTip = "Minimum bullet weight of bullets usable for cartridges of this caliber.";
			MaxBulletWeightTextBox.ToolTip = "Maximum bullet weight of bullets usable for cartridges of this caliber.";
			CaseTrimLengthTextBox.ToolTip = "Length to which cases for cartridges of this caliber should be trimmed.";
			MaxCaseLengthTextBox.ToolTip = "Maximum length of cases for cartridges of this caliber.";
			MaxCOLTextBox.ToolTip = "Maximum Cartridge Overall Length (COAL) of cartridges in this caliber.";
			MaxNeckDiameterTextBox.ToolTip = "Maximum neck diameter of cartridges of this caliber.";
			SAAMIPDFTextBox.ToolTip = "Name of the SAAMI PDF file containg the drawing for cartridges of this caliber.\nYou do not need to specify the full URL, just the PDf file name.  You may leave the .pdf extension off as well.";
		}
	}

	private void UpdateButtons()
	{
		if (m_fViewOnly)
		{
			return;
		}
		SetMinMax();
		bool enabled = m_fChanged;
		string text = "Name of this caliber.";
		if (NameTextBox.ValueOK && (FirearmTypeCombo.Value != m_Caliber.FirearmType || NameTextBox.Value.ToUpper() != m_Caliber.Name.ToUpper()))
		{
			foreach (cCaliber caliber in m_DataFiles.CaliberList)
			{
				if (FirearmTypeCombo.Value == caliber.FirearmType && NameTextBox.Value.ToUpper() == caliber.Name.ToUpper())
				{
					enabled = false;
					NameTextBox.BackColor = Color.LightPink;
					text += $"\n\nThis caliber, \"{NameTextBox.Text}\" for ";
					switch (FirearmTypeCombo.Value)
					{
					case cFirearm.eFireArmType.Handgun:
						text += "handguns";
						break;
					case cFirearm.eFireArmType.Rifle:
						text += "rifles";
						break;
					case cFirearm.eFireArmType.Shotgun:
						text += "shotguns";
						break;
					}
					text += ", already exists.  Duplicate calibers are not allowed.";
					break;
				}
			}
		}
		text = "HeadStamp description (or abbreviated name) of this caliber.";
		if (!HeadStampTextBox.ValueOK)
		{
			enabled = false;
		}
		else if (HeadStampTextBox.Value.Length > NameTextBox.Value.Length)
		{
			enabled = false;
			HeadStampTextBox.BackColor = Color.LightPink;
			text += "\n\nThe headstamp (or abbreviated name) must have the same or fewer characters than the caliber's name.  That's kinda the point.";
		}
		else
		{
			HeadStampTextBox.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			HeadStampTextBox.ToolTip = text;
		}
		TestSAAMIPDFButton.Enabled = SAAMIPDFTextBox.Value != 0;
		text = "";
		if (FirearmTypeCombo.Value == cFirearm.eFireArmType.Handgun)
		{
			PistolRadioButton.Enabled = true;
			RevolverRadioButton.Enabled = true;
			if (!PistolRadioButton.Checked && !RevolverRadioButton.Checked)
			{
				enabled = false;
				PistolRadioButton.BackColor = Color.LightPink;
				RevolverRadioButton.BackColor = Color.LightPink;
				text = "\n\nYou must select either pistol or revolver.";
			}
			else
			{
				PistolRadioButton.BackColor = SystemColors.Control;
				RevolverRadioButton.BackColor = SystemColors.Control;
			}
		}
		else
		{
			PistolRadioButton.Enabled = false;
			PistolRadioButton.Checked = false;
			PistolRadioButton.BackColor = SystemColors.Control;
			RevolverRadioButton.Enabled = false;
			RevolverRadioButton.Checked = false;
			RevolverRadioButton.BackColor = SystemColors.Control;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_PistolToolTip.SetToolTip(PistolRadioButton, "Indicates that this is a pistol caliber." + text);
			m_RevolverToolTip.SetToolTip(RevolverRadioButton, "Indicates that this is a revolver caliber." + text);
		}
		text = "Size of the primer used in cartridges of this caliber.";
		if (m_Caliber.Rimfire)
		{
			SmallPrimerCheckBox.Checked = false;
			LargePrimerCheckBox.Checked = false;
			MagnumPrimerCheckBox.Checked = false;
			SmallPrimerCheckBox.Enabled = false;
			LargePrimerCheckBox.Enabled = false;
			MagnumPrimerCheckBox.Enabled = false;
		}
		else
		{
			SmallPrimerCheckBox.Enabled = true;
			LargePrimerCheckBox.Enabled = true;
			MagnumPrimerCheckBox.Enabled = true;
		}
		if (!SmallPrimerCheckBox.Checked && !LargePrimerCheckBox.Checked && !RimfireCheckBox.Checked)
		{
			enabled = false;
			SmallPrimerCheckBox.BackColor = Color.LightPink;
			LargePrimerCheckBox.BackColor = Color.LightPink;
			RimfireCheckBox.BackColor = Color.LightPink;
			text += "\n\nYou must select either a small or large primer size, or Rimfire.";
		}
		else
		{
			SmallPrimerCheckBox.BackColor = SystemColors.Control;
			LargePrimerCheckBox.BackColor = SystemColors.Control;
			RimfireCheckBox.BackColor = SystemColors.Control;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_PrimerSizeToolTip.SetToolTip(SmallPrimerCheckBox, text);
			m_PrimerSizeToolTip.SetToolTip(LargePrimerCheckBox, text);
		}
		double num = 1000.0;
		double num2 = 0.0;
		double num3 = 1.0;
		double num4 = 0.0;
		int num5 = 0;
		foreach (cBullet bullet in m_DataFiles.BulletList)
		{
			foreach (cBulletCaliber bulletCaliber in bullet.BulletCaliberList)
			{
				if (bulletCaliber.CompareTo(m_Caliber) == 0)
				{
					num5++;
					FirearmTypeCombo.Enabled = false;
					if (bullet.Weight < num)
					{
						num = bullet.Weight;
					}
					if (bullet.Weight > num2)
					{
						num2 = bullet.Weight;
					}
					if (bullet.Diameter < num3)
					{
						num3 = bullet.Diameter;
					}
					if (bullet.Diameter > num4)
					{
						num4 = bullet.Diameter;
					}
				}
			}
		}
		if (!MinBulletDiameterTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!MaxBulletDiameterTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!MinBulletWeightTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!MaxBulletWeightTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!CaseTrimLengthTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!MaxCaseLengthTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!MaxCOLTextBox.ValueOK)
		{
			enabled = false;
		}
		OKButton.Enabled = enabled;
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
		this.MinCaseLengthLabel = new System.Windows.Forms.Label();
		this.MinCaseLengthMeasurementLabel = new System.Windows.Forms.Label();
		this.MaxCaseLengthMeasurementLabel = new System.Windows.Forms.Label();
		this.MaxCaseLengthLabel = new System.Windows.Forms.Label();
		this.MinBulletDiameterMeasurementLabel = new System.Windows.Forms.Label();
		this.MinBulletDiameterLabel = new System.Windows.Forms.Label();
		this.MaxCOLMeasurementLabel = new System.Windows.Forms.Label();
		this.MaxCOLLabel = new System.Windows.Forms.Label();
		this.MaxBulletDiameterMeasurementLabel = new System.Windows.Forms.Label();
		this.MaxBulletDiameterLabel = new System.Windows.Forms.Label();
		this.MaxBulletWeightMeasurementLabel = new System.Windows.Forms.Label();
		this.MaxBulletWeightLabel = new System.Windows.Forms.Label();
		this.MinBulletWeightMeasurementLabel = new System.Windows.Forms.Label();
		this.MinBulletWeightLabel = new System.Windows.Forms.Label();
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.SAAMIPDFTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.CrossUseCheckBox = new System.Windows.Forms.CheckBox();
		this.TestSAAMIPDFButton = new System.Windows.Forms.Button();
		this.HeadStampTextBox = new CommonLib.Controls.cTextBox();
		this.NameTextBox = new CommonLib.Controls.cTextBox();
		this.FirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.RevolverRadioButton = new System.Windows.Forms.RadioButton();
		this.PistolRadioButton = new System.Windows.Forms.RadioButton();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.RimfireCheckBox = new System.Windows.Forms.CheckBox();
		this.MaxNeckDiameterTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.MaxNeckDiameterMeasurementLabel = new System.Windows.Forms.Label();
		this.MaxNeckDiameterLabel = new System.Windows.Forms.Label();
		this.MagnumPrimerCheckBox = new System.Windows.Forms.CheckBox();
		this.LargePrimerCheckBox = new System.Windows.Forms.CheckBox();
		this.SmallPrimerCheckBox = new System.Windows.Forms.CheckBox();
		this.MaxBulletWeightTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.MinBulletWeightTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.MaxCOLTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.MaxCaseLengthTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.CaseTrimLengthTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.MaxBulletDiameterTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.MinBulletDiameterTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.FormCancelButton = new CommonLib.Controls.cCancelButton();
		this.OKButton = new CommonLib.Controls.cOKButton();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		this.GeneralGroupBox.SuspendLayout();
		this.groupBox2.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(58, 50);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label1";
		label.Size = new System.Drawing.Size(38, 13);
		label.TabIndex = 0;
		label.Text = "Name:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(23, 26);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label9";
		label2.Size = new System.Drawing.Size(71, 13);
		label2.TabIndex = 16;
		label2.Text = "Firearm Type:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(27, 73);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label13";
		label3.Size = new System.Drawing.Size(69, 13);
		label3.TabIndex = 17;
		label3.Text = "Head Stamp:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(32, 24);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label10";
		label4.Size = new System.Drawing.Size(62, 13);
		label4.TabIndex = 16;
		label4.Text = "Primer Size:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(4, 104);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label2";
		label5.Size = new System.Drawing.Size(95, 13);
		label5.TabIndex = 19;
		label5.Text = "SAAMI PDF Page:";
		this.MinCaseLengthLabel.AutoSize = true;
		this.MinCaseLengthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinCaseLengthLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MinCaseLengthLabel.Location = new System.Drawing.Point(12, 98);
		this.MinCaseLengthLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MinCaseLengthLabel.Name = "MinCaseLengthLabel";
		this.MinCaseLengthLabel.Size = new System.Drawing.Size(93, 13);
		this.MinCaseLengthLabel.TabIndex = 4;
		this.MinCaseLengthLabel.Text = "Case Trim Length:";
		this.MinCaseLengthMeasurementLabel.AutoSize = true;
		this.MinCaseLengthMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinCaseLengthMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MinCaseLengthMeasurementLabel.Location = new System.Drawing.Point(163, 98);
		this.MinCaseLengthMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MinCaseLengthMeasurementLabel.Name = "MinCaseLengthMeasurementLabel";
		this.MinCaseLengthMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.MinCaseLengthMeasurementLabel.TabIndex = 6;
		this.MinCaseLengthMeasurementLabel.Text = "in.";
		this.MaxCaseLengthMeasurementLabel.AutoSize = true;
		this.MaxCaseLengthMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxCaseLengthMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxCaseLengthMeasurementLabel.Location = new System.Drawing.Point(356, 98);
		this.MaxCaseLengthMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxCaseLengthMeasurementLabel.Name = "MaxCaseLengthMeasurementLabel";
		this.MaxCaseLengthMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.MaxCaseLengthMeasurementLabel.TabIndex = 9;
		this.MaxCaseLengthMeasurementLabel.Text = "in.";
		this.MaxCaseLengthLabel.AutoSize = true;
		this.MaxCaseLengthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxCaseLengthLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxCaseLengthLabel.Location = new System.Drawing.Point(207, 98);
		this.MaxCaseLengthLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxCaseLengthLabel.Name = "MaxCaseLengthLabel";
		this.MaxCaseLengthLabel.Size = new System.Drawing.Size(93, 13);
		this.MaxCaseLengthLabel.TabIndex = 7;
		this.MaxCaseLengthLabel.Text = "Max Case Length:";
		this.MinBulletDiameterMeasurementLabel.AutoSize = true;
		this.MinBulletDiameterMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinBulletDiameterMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MinBulletDiameterMeasurementLabel.Location = new System.Drawing.Point(163, 49);
		this.MinBulletDiameterMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MinBulletDiameterMeasurementLabel.Name = "MinBulletDiameterMeasurementLabel";
		this.MinBulletDiameterMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.MinBulletDiameterMeasurementLabel.TabIndex = 12;
		this.MinBulletDiameterMeasurementLabel.Text = "in.";
		this.MinBulletDiameterLabel.AutoSize = true;
		this.MinBulletDiameterLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinBulletDiameterLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MinBulletDiameterLabel.Location = new System.Drawing.Point(4, 49);
		this.MinBulletDiameterLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MinBulletDiameterLabel.Name = "MinBulletDiameterLabel";
		this.MinBulletDiameterLabel.Size = new System.Drawing.Size(101, 13);
		this.MinBulletDiameterLabel.TabIndex = 10;
		this.MinBulletDiameterLabel.Text = "Min Bullet Diameter:";
		this.MaxCOLMeasurementLabel.AutoSize = true;
		this.MaxCOLMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxCOLMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxCOLMeasurementLabel.Location = new System.Drawing.Point(163, 122);
		this.MaxCOLMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxCOLMeasurementLabel.Name = "MaxCOLMeasurementLabel";
		this.MaxCOLMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.MaxCOLMeasurementLabel.TabIndex = 15;
		this.MaxCOLMeasurementLabel.Text = "in.";
		this.MaxCOLLabel.AutoSize = true;
		this.MaxCOLLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxCOLLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxCOLLabel.Location = new System.Drawing.Point(44, 122);
		this.MaxCOLLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxCOLLabel.Name = "MaxCOLLabel";
		this.MaxCOLLabel.Size = new System.Drawing.Size(61, 13);
		this.MaxCOLLabel.TabIndex = 13;
		this.MaxCOLLabel.Text = "Max COAL:";
		this.MaxBulletDiameterMeasurementLabel.AutoSize = true;
		this.MaxBulletDiameterMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxBulletDiameterMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxBulletDiameterMeasurementLabel.Location = new System.Drawing.Point(356, 50);
		this.MaxBulletDiameterMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxBulletDiameterMeasurementLabel.Name = "MaxBulletDiameterMeasurementLabel";
		this.MaxBulletDiameterMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.MaxBulletDiameterMeasurementLabel.TabIndex = 19;
		this.MaxBulletDiameterMeasurementLabel.Text = "in.";
		this.MaxBulletDiameterLabel.AutoSize = true;
		this.MaxBulletDiameterLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxBulletDiameterLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxBulletDiameterLabel.Location = new System.Drawing.Point(196, 49);
		this.MaxBulletDiameterLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxBulletDiameterLabel.Name = "MaxBulletDiameterLabel";
		this.MaxBulletDiameterLabel.Size = new System.Drawing.Size(104, 13);
		this.MaxBulletDiameterLabel.TabIndex = 18;
		this.MaxBulletDiameterLabel.Text = "Max Bullet Diameter:";
		this.MaxBulletWeightMeasurementLabel.AutoSize = true;
		this.MaxBulletWeightMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxBulletWeightMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxBulletWeightMeasurementLabel.Location = new System.Drawing.Point(356, 73);
		this.MaxBulletWeightMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxBulletWeightMeasurementLabel.Name = "MaxBulletWeightMeasurementLabel";
		this.MaxBulletWeightMeasurementLabel.Size = new System.Drawing.Size(16, 13);
		this.MaxBulletWeightMeasurementLabel.TabIndex = 25;
		this.MaxBulletWeightMeasurementLabel.Text = "gr";
		this.MaxBulletWeightLabel.AutoSize = true;
		this.MaxBulletWeightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxBulletWeightLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxBulletWeightLabel.Location = new System.Drawing.Point(204, 73);
		this.MaxBulletWeightLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxBulletWeightLabel.Name = "MaxBulletWeightLabel";
		this.MaxBulletWeightLabel.Size = new System.Drawing.Size(96, 13);
		this.MaxBulletWeightLabel.TabIndex = 24;
		this.MaxBulletWeightLabel.Text = "Max Bullet Weight:";
		this.MinBulletWeightMeasurementLabel.AutoSize = true;
		this.MinBulletWeightMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinBulletWeightMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MinBulletWeightMeasurementLabel.Location = new System.Drawing.Point(163, 73);
		this.MinBulletWeightMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MinBulletWeightMeasurementLabel.Name = "MinBulletWeightMeasurementLabel";
		this.MinBulletWeightMeasurementLabel.Size = new System.Drawing.Size(16, 13);
		this.MinBulletWeightMeasurementLabel.TabIndex = 23;
		this.MinBulletWeightMeasurementLabel.Text = "gr";
		this.MinBulletWeightLabel.AutoSize = true;
		this.MinBulletWeightLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinBulletWeightLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MinBulletWeightLabel.Location = new System.Drawing.Point(12, 73);
		this.MinBulletWeightLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MinBulletWeightLabel.Name = "MinBulletWeightLabel";
		this.MinBulletWeightLabel.Size = new System.Drawing.Size(93, 13);
		this.MinBulletWeightLabel.TabIndex = 22;
		this.MinBulletWeightLabel.Text = "Min Bullet Weight:";
		this.GeneralGroupBox.Controls.Add(this.SAAMIPDFTextBox);
		this.GeneralGroupBox.Controls.Add(this.CrossUseCheckBox);
		this.GeneralGroupBox.Controls.Add(this.TestSAAMIPDFButton);
		this.GeneralGroupBox.Controls.Add(label5);
		this.GeneralGroupBox.Controls.Add(this.HeadStampTextBox);
		this.GeneralGroupBox.Controls.Add(this.NameTextBox);
		this.GeneralGroupBox.Controls.Add(this.FirearmTypeCombo);
		this.GeneralGroupBox.Controls.Add(this.RevolverRadioButton);
		this.GeneralGroupBox.Controls.Add(this.PistolRadioButton);
		this.GeneralGroupBox.Controls.Add(label3);
		this.GeneralGroupBox.Controls.Add(label2);
		this.GeneralGroupBox.Controls.Add(label);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(10, 9);
		this.GeneralGroupBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
		this.GeneralGroupBox.Size = new System.Drawing.Size(392, 130);
		this.GeneralGroupBox.TabIndex = 0;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.SAAMIPDFTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.SAAMIPDFTextBox.Location = new System.Drawing.Point(93, 99);
		this.SAAMIPDFTextBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
		this.SAAMIPDFTextBox.MaxValue = 0;
		this.SAAMIPDFTextBox.MinValue = 0;
		this.SAAMIPDFTextBox.Name = "SAAMIPDFTextBox";
		this.SAAMIPDFTextBox.Required = false;
		this.SAAMIPDFTextBox.Size = new System.Drawing.Size(44, 23);
		this.SAAMIPDFTextBox.TabIndex = 22;
		this.SAAMIPDFTextBox.Text = "0";
		this.SAAMIPDFTextBox.ToolTip = "";
		this.SAAMIPDFTextBox.Value = 0;
		this.CrossUseCheckBox.AutoCheck = false;
		this.CrossUseCheckBox.AutoSize = true;
		this.CrossUseCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CrossUseCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CrossUseCheckBox.Location = new System.Drawing.Point(199, 23);
		this.CrossUseCheckBox.Name = "CrossUseCheckBox";
		this.CrossUseCheckBox.Size = new System.Drawing.Size(74, 17);
		this.CrossUseCheckBox.TabIndex = 21;
		this.CrossUseCheckBox.Text = "Cross Use";
		this.CrossUseCheckBox.UseVisualStyleBackColor = true;
		this.TestSAAMIPDFButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TestSAAMIPDFButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TestSAAMIPDFButton.Location = new System.Drawing.Point(141, 101);
		this.TestSAAMIPDFButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
		this.TestSAAMIPDFButton.Name = "TestSAAMIPDFButton";
		this.TestSAAMIPDFButton.Size = new System.Drawing.Size(44, 19);
		this.TestSAAMIPDFButton.TabIndex = 6;
		this.TestSAAMIPDFButton.Text = "View";
		this.TestSAAMIPDFButton.UseVisualStyleBackColor = true;
		this.HeadStampTextBox.BackColor = System.Drawing.Color.LightPink;
		this.HeadStampTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HeadStampTextBox.Location = new System.Drawing.Point(93, 70);
		this.HeadStampTextBox.MaxLength = 20;
		this.HeadStampTextBox.Name = "HeadStampTextBox";
		this.HeadStampTextBox.Required = true;
		this.HeadStampTextBox.Size = new System.Drawing.Size(186, 20);
		this.HeadStampTextBox.TabIndex = 2;
		this.HeadStampTextBox.ToolTip = "";
		this.HeadStampTextBox.ValidChars = "";
		this.HeadStampTextBox.Value = "";
		this.NameTextBox.BackColor = System.Drawing.Color.LightPink;
		this.NameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NameTextBox.Location = new System.Drawing.Point(93, 46);
		this.NameTextBox.MaxLength = 45;
		this.NameTextBox.Name = "NameTextBox";
		this.NameTextBox.Required = true;
		this.NameTextBox.Size = new System.Drawing.Size(186, 20);
		this.NameTextBox.TabIndex = 1;
		this.NameTextBox.ToolTip = "";
		this.NameTextBox.ValidChars = "";
		this.NameTextBox.Value = "";
		this.FirearmTypeCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.FirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmTypeCombo.DropDownWidth = 115;
		this.FirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeCombo.FormattingEnabled = true;
		this.FirearmTypeCombo.IncludeAny = false;
		this.FirearmTypeCombo.IncludeShotgun = true;
		this.FirearmTypeCombo.Items.AddRange(new object[90]
		{
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun",
			"Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle",
			"Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun",
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun",
			"Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle",
			"Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun",
			"Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun",
			"Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle",
			"Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun", "Handgun", "Rifle", "Shotgun"
		});
		this.FirearmTypeCombo.Location = new System.Drawing.Point(93, 21);
		this.FirearmTypeCombo.Name = "FirearmTypeCombo";
		this.FirearmTypeCombo.ShowToolTips = true;
		this.FirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.FirearmTypeCombo.TabIndex = 0;
		this.FirearmTypeCombo.ToolTip = "";
		this.FirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.RevolverRadioButton.AutoCheck = false;
		this.RevolverRadioButton.AutoSize = true;
		this.RevolverRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RevolverRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RevolverRadioButton.Location = new System.Drawing.Point(306, 73);
		this.RevolverRadioButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
		this.RevolverRadioButton.Name = "RevolverRadioButton";
		this.RevolverRadioButton.Size = new System.Drawing.Size(71, 17);
		this.RevolverRadioButton.TabIndex = 4;
		this.RevolverRadioButton.TabStop = true;
		this.RevolverRadioButton.Text = "Revolver:";
		this.RevolverRadioButton.UseVisualStyleBackColor = true;
		this.PistolRadioButton.AutoCheck = false;
		this.PistolRadioButton.AutoSize = true;
		this.PistolRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PistolRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PistolRadioButton.Location = new System.Drawing.Point(306, 49);
		this.PistolRadioButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
		this.PistolRadioButton.Name = "PistolRadioButton";
		this.PistolRadioButton.Size = new System.Drawing.Size(53, 17);
		this.PistolRadioButton.TabIndex = 3;
		this.PistolRadioButton.TabStop = true;
		this.PistolRadioButton.Text = "Pistol:";
		this.PistolRadioButton.UseVisualStyleBackColor = true;
		this.groupBox2.Controls.Add(this.RimfireCheckBox);
		this.groupBox2.Controls.Add(this.MaxNeckDiameterTextBox);
		this.groupBox2.Controls.Add(this.MaxNeckDiameterMeasurementLabel);
		this.groupBox2.Controls.Add(this.MaxNeckDiameterLabel);
		this.groupBox2.Controls.Add(this.MagnumPrimerCheckBox);
		this.groupBox2.Controls.Add(this.LargePrimerCheckBox);
		this.groupBox2.Controls.Add(this.SmallPrimerCheckBox);
		this.groupBox2.Controls.Add(this.MaxBulletWeightTextBox);
		this.groupBox2.Controls.Add(this.MinBulletWeightTextBox);
		this.groupBox2.Controls.Add(this.MaxCOLTextBox);
		this.groupBox2.Controls.Add(this.MaxCaseLengthTextBox);
		this.groupBox2.Controls.Add(this.CaseTrimLengthTextBox);
		this.groupBox2.Controls.Add(this.MaxBulletDiameterTextBox);
		this.groupBox2.Controls.Add(this.MinBulletDiameterTextBox);
		this.groupBox2.Controls.Add(this.MaxBulletWeightMeasurementLabel);
		this.groupBox2.Controls.Add(this.MaxBulletWeightLabel);
		this.groupBox2.Controls.Add(this.MinBulletWeightMeasurementLabel);
		this.groupBox2.Controls.Add(this.MinBulletWeightLabel);
		this.groupBox2.Controls.Add(this.MaxBulletDiameterMeasurementLabel);
		this.groupBox2.Controls.Add(this.MaxBulletDiameterLabel);
		this.groupBox2.Controls.Add(label4);
		this.groupBox2.Controls.Add(this.MaxCOLMeasurementLabel);
		this.groupBox2.Controls.Add(this.MaxCOLLabel);
		this.groupBox2.Controls.Add(this.MinBulletDiameterMeasurementLabel);
		this.groupBox2.Controls.Add(this.MinBulletDiameterLabel);
		this.groupBox2.Controls.Add(this.MaxCaseLengthMeasurementLabel);
		this.groupBox2.Controls.Add(this.MaxCaseLengthLabel);
		this.groupBox2.Controls.Add(this.MinCaseLengthMeasurementLabel);
		this.groupBox2.Controls.Add(this.MinCaseLengthLabel);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(10, 143);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
		this.groupBox2.Size = new System.Drawing.Size(392, 149);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Sizing";
		this.RimfireCheckBox.AutoCheck = false;
		this.RimfireCheckBox.AutoSize = true;
		this.RimfireCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RimfireCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RimfireCheckBox.Location = new System.Drawing.Point(284, 23);
		this.RimfireCheckBox.Name = "RimfireCheckBox";
		this.RimfireCheckBox.Size = new System.Drawing.Size(58, 17);
		this.RimfireCheckBox.TabIndex = 32;
		this.RimfireCheckBox.Text = "Rimfire";
		this.RimfireCheckBox.UseVisualStyleBackColor = true;
		this.MaxNeckDiameterTextBox.BackColor = System.Drawing.Color.LightPink;
		this.MaxNeckDiameterTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxNeckDiameterTextBox.Location = new System.Drawing.Point(303, 119);
		this.MaxNeckDiameterTextBox.MaxLength = 5;
		this.MaxNeckDiameterTextBox.MaxValue = 4.0;
		this.MaxNeckDiameterTextBox.MinValue = 1.0;
		this.MaxNeckDiameterTextBox.Name = "MaxNeckDiameterTextBox";
		this.MaxNeckDiameterTextBox.NumDecimals = 3;
		this.MaxNeckDiameterTextBox.Size = new System.Drawing.Size(48, 20);
		this.MaxNeckDiameterTextBox.TabIndex = 10;
		this.MaxNeckDiameterTextBox.Text = "0.000";
		this.MaxNeckDiameterTextBox.ToolTip = "";
		this.MaxNeckDiameterTextBox.Value = 0.0;
		this.MaxNeckDiameterTextBox.ZeroAllowed = true;
		this.MaxNeckDiameterMeasurementLabel.AutoSize = true;
		this.MaxNeckDiameterMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxNeckDiameterMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxNeckDiameterMeasurementLabel.Location = new System.Drawing.Point(356, 122);
		this.MaxNeckDiameterMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxNeckDiameterMeasurementLabel.Name = "MaxNeckDiameterMeasurementLabel";
		this.MaxNeckDiameterMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.MaxNeckDiameterMeasurementLabel.TabIndex = 31;
		this.MaxNeckDiameterMeasurementLabel.Text = "in.";
		this.MaxNeckDiameterLabel.AutoSize = true;
		this.MaxNeckDiameterLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxNeckDiameterLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxNeckDiameterLabel.Location = new System.Drawing.Point(194, 122);
		this.MaxNeckDiameterLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxNeckDiameterLabel.Name = "MaxNeckDiameterLabel";
		this.MaxNeckDiameterLabel.Size = new System.Drawing.Size(104, 13);
		this.MaxNeckDiameterLabel.TabIndex = 29;
		this.MaxNeckDiameterLabel.Text = "Max Neck Diameter:";
		this.MagnumPrimerCheckBox.AutoCheck = false;
		this.MagnumPrimerCheckBox.AutoSize = true;
		this.MagnumPrimerCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MagnumPrimerCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MagnumPrimerCheckBox.Location = new System.Drawing.Point(215, 23);
		this.MagnumPrimerCheckBox.Name = "MagnumPrimerCheckBox";
		this.MagnumPrimerCheckBox.Size = new System.Drawing.Size(67, 17);
		this.MagnumPrimerCheckBox.TabIndex = 2;
		this.MagnumPrimerCheckBox.Text = "Magnum";
		this.MagnumPrimerCheckBox.UseVisualStyleBackColor = true;
		this.LargePrimerCheckBox.AutoCheck = false;
		this.LargePrimerCheckBox.AutoSize = true;
		this.LargePrimerCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LargePrimerCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LargePrimerCheckBox.Location = new System.Drawing.Point(156, 23);
		this.LargePrimerCheckBox.Name = "LargePrimerCheckBox";
		this.LargePrimerCheckBox.Size = new System.Drawing.Size(53, 17);
		this.LargePrimerCheckBox.TabIndex = 1;
		this.LargePrimerCheckBox.Text = "Large";
		this.LargePrimerCheckBox.UseVisualStyleBackColor = true;
		this.SmallPrimerCheckBox.AutoCheck = false;
		this.SmallPrimerCheckBox.AutoSize = true;
		this.SmallPrimerCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SmallPrimerCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SmallPrimerCheckBox.Location = new System.Drawing.Point(99, 23);
		this.SmallPrimerCheckBox.Name = "SmallPrimerCheckBox";
		this.SmallPrimerCheckBox.Size = new System.Drawing.Size(51, 17);
		this.SmallPrimerCheckBox.TabIndex = 0;
		this.SmallPrimerCheckBox.Text = "Small";
		this.SmallPrimerCheckBox.UseVisualStyleBackColor = true;
		this.MaxBulletWeightTextBox.BackColor = System.Drawing.Color.LightPink;
		this.MaxBulletWeightTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxBulletWeightTextBox.Location = new System.Drawing.Point(303, 70);
		this.MaxBulletWeightTextBox.MaxLength = 5;
		this.MaxBulletWeightTextBox.MaxValue = 750.0;
		this.MaxBulletWeightTextBox.MinValue = 5.0;
		this.MaxBulletWeightTextBox.Name = "MaxBulletWeightTextBox";
		this.MaxBulletWeightTextBox.NumDecimals = 1;
		this.MaxBulletWeightTextBox.Size = new System.Drawing.Size(48, 20);
		this.MaxBulletWeightTextBox.TabIndex = 6;
		this.MaxBulletWeightTextBox.Text = "0.0";
		this.MaxBulletWeightTextBox.ToolTip = "";
		this.MaxBulletWeightTextBox.Value = 0.0;
		this.MaxBulletWeightTextBox.ZeroAllowed = true;
		this.MinBulletWeightTextBox.BackColor = System.Drawing.Color.LightPink;
		this.MinBulletWeightTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinBulletWeightTextBox.Location = new System.Drawing.Point(110, 70);
		this.MinBulletWeightTextBox.MaxLength = 5;
		this.MinBulletWeightTextBox.MaxValue = 750.0;
		this.MinBulletWeightTextBox.MinValue = 5.0;
		this.MinBulletWeightTextBox.Name = "MinBulletWeightTextBox";
		this.MinBulletWeightTextBox.NumDecimals = 1;
		this.MinBulletWeightTextBox.Size = new System.Drawing.Size(48, 20);
		this.MinBulletWeightTextBox.TabIndex = 5;
		this.MinBulletWeightTextBox.Text = "0.0";
		this.MinBulletWeightTextBox.ToolTip = "";
		this.MinBulletWeightTextBox.Value = 0.0;
		this.MinBulletWeightTextBox.ZeroAllowed = true;
		this.MaxCOLTextBox.BackColor = System.Drawing.Color.LightPink;
		this.MaxCOLTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxCOLTextBox.Location = new System.Drawing.Point(110, 119);
		this.MaxCOLTextBox.MaxLength = 5;
		this.MaxCOLTextBox.MaxValue = 6.0;
		this.MaxCOLTextBox.MinValue = 1.0;
		this.MaxCOLTextBox.Name = "MaxCOLTextBox";
		this.MaxCOLTextBox.NumDecimals = 3;
		this.MaxCOLTextBox.Size = new System.Drawing.Size(48, 20);
		this.MaxCOLTextBox.TabIndex = 9;
		this.MaxCOLTextBox.Text = "0.000";
		this.MaxCOLTextBox.ToolTip = "";
		this.MaxCOLTextBox.Value = 0.0;
		this.MaxCOLTextBox.ZeroAllowed = true;
		this.MaxCaseLengthTextBox.BackColor = System.Drawing.Color.LightPink;
		this.MaxCaseLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxCaseLengthTextBox.Location = new System.Drawing.Point(303, 95);
		this.MaxCaseLengthTextBox.MaxLength = 5;
		this.MaxCaseLengthTextBox.MaxValue = 4.0;
		this.MaxCaseLengthTextBox.MinValue = 1.0;
		this.MaxCaseLengthTextBox.Name = "MaxCaseLengthTextBox";
		this.MaxCaseLengthTextBox.NumDecimals = 3;
		this.MaxCaseLengthTextBox.Size = new System.Drawing.Size(48, 20);
		this.MaxCaseLengthTextBox.TabIndex = 8;
		this.MaxCaseLengthTextBox.Text = "0.000";
		this.MaxCaseLengthTextBox.ToolTip = "";
		this.MaxCaseLengthTextBox.Value = 0.0;
		this.MaxCaseLengthTextBox.ZeroAllowed = true;
		this.CaseTrimLengthTextBox.BackColor = System.Drawing.Color.LightPink;
		this.CaseTrimLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaseTrimLengthTextBox.Location = new System.Drawing.Point(110, 95);
		this.CaseTrimLengthTextBox.MaxLength = 5;
		this.CaseTrimLengthTextBox.MaxValue = 4.0;
		this.CaseTrimLengthTextBox.MinValue = 1.0;
		this.CaseTrimLengthTextBox.Name = "CaseTrimLengthTextBox";
		this.CaseTrimLengthTextBox.NumDecimals = 3;
		this.CaseTrimLengthTextBox.Size = new System.Drawing.Size(48, 20);
		this.CaseTrimLengthTextBox.TabIndex = 7;
		this.CaseTrimLengthTextBox.Text = "0.000";
		this.CaseTrimLengthTextBox.ToolTip = "";
		this.CaseTrimLengthTextBox.Value = 0.0;
		this.CaseTrimLengthTextBox.ZeroAllowed = true;
		this.MaxBulletDiameterTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.MaxBulletDiameterTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxBulletDiameterTextBox.Location = new System.Drawing.Point(303, 46);
		this.MaxBulletDiameterTextBox.MaxLength = 5;
		this.MaxBulletDiameterTextBox.MaxValue = 1.0;
		this.MaxBulletDiameterTextBox.MinValue = 0.0;
		this.MaxBulletDiameterTextBox.Name = "MaxBulletDiameterTextBox";
		this.MaxBulletDiameterTextBox.NumDecimals = 3;
		this.MaxBulletDiameterTextBox.Size = new System.Drawing.Size(48, 20);
		this.MaxBulletDiameterTextBox.TabIndex = 4;
		this.MaxBulletDiameterTextBox.Text = "0.000";
		this.MaxBulletDiameterTextBox.ToolTip = "";
		this.MaxBulletDiameterTextBox.Value = 0.0;
		this.MaxBulletDiameterTextBox.ZeroAllowed = true;
		this.MinBulletDiameterTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.MinBulletDiameterTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinBulletDiameterTextBox.Location = new System.Drawing.Point(110, 47);
		this.MinBulletDiameterTextBox.MaxLength = 5;
		this.MinBulletDiameterTextBox.MaxValue = 1.0;
		this.MinBulletDiameterTextBox.MinValue = 0.0;
		this.MinBulletDiameterTextBox.Name = "MinBulletDiameterTextBox";
		this.MinBulletDiameterTextBox.NumDecimals = 3;
		this.MinBulletDiameterTextBox.Size = new System.Drawing.Size(48, 20);
		this.MinBulletDiameterTextBox.TabIndex = 3;
		this.MinBulletDiameterTextBox.Text = "0.000";
		this.MinBulletDiameterTextBox.ToolTip = "";
		this.MinBulletDiameterTextBox.Value = 0.0;
		this.MinBulletDiameterTextBox.ZeroAllowed = true;
		this.FormCancelButton.ButtonType = CommonLib.Controls.cCancelButton.eButtonTypes.Cancel;
		this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FormCancelButton.Location = new System.Drawing.Point(211, 302);
		this.FormCancelButton.Name = "FormCancelButton";
		this.FormCancelButton.ShowToolTips = true;
		this.FormCancelButton.Size = new System.Drawing.Size(75, 23);
		this.FormCancelButton.TabIndex = 2;
		this.FormCancelButton.Text = "Cancel";
		this.FormCancelButton.ToolTip = "Click to cancel changes and exit.";
		this.FormCancelButton.UseVisualStyleBackColor = true;
		this.OKButton.ButtonType = CommonLib.Controls.cOKButton.eButtonTypes.OK;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(95, 302);
		this.OKButton.Name = "OKButton";
		this.OKButton.ShowToolTips = true;
		this.OKButton.Size = new System.Drawing.Size(75, 23);
		this.OKButton.TabIndex = 3;
		this.OKButton.Text = "OK";
		this.OKButton.ToolTip = "Click to accept changes and exit.";
		this.OKButton.UseVisualStyleBackColor = true;
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.FormCancelButton;
		base.ClientSize = new System.Drawing.Size(393, 334);
		base.ControlBox = false;
		base.Controls.Add(this.OKButton);
		base.Controls.Add(this.FormCancelButton);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.GeneralGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cCaliberForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Caliber";
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		base.ResumeLayout(false);
	}
}
