using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Ballistics;
using ReloadersWorkShop.Properties;

namespace ReloadersWorkShop;

public class cStabilityForm : Form
{
	private int cm_nMinVelocity = 500;

	private const string cm_strLoadToolTip = "Select the load containing the bullet to be analyzed (optional).";

	private const string cm_strBulletToolTip = "Select the specific bullet to be analyzed (optional).";

	private const string cm_strFirearmToolTip = "Select the firearm that will fire the bullet (optional).";

	private const string cm_strLengthToolTip = "Length of the bullet to be analyzed.";

	private const string cm_strCaliberToolTip = "Caliber (diameter) of the bullet to be analyzed.";

	private const string cm_strWeightToolTip = "Weight of the bullet to be analyzed.";

	private const string cm_strTwistToolTip = "Twist rate of the firearm that will fire the bullet to be analyzed.";

	private const string cm_strVelocityToolTip = "Muzzle velocity of the bullet to be analyzed.";

	private const string cm_strTemperatureToolTip = "Anticipated temperature where the bullet will be fired.";

	private const string cm_strPressureToolTip = "Anticipated barometric Pressure where the bullet will be fired.";

	private bool m_fInitialized;

	private bool m_fPopulating;

	private cDataFiles m_DataFiles;

	private cStability m_StabilityData = new cStability();

	private Bitmap m_ArrowBitmap;

	private Bitmap m_ArrowRightBitmap;

	private bool m_fCalculateOK;

	private ToolTip m_LoadToolTip = new ToolTip();

	private ToolTip m_BulletToolTip = new ToolTip();

	private ToolTip m_FirearmToolTip = new ToolTip();

	private IContainer components;

	private GroupBox BulletGroup;

	private ComboBox LoadCombo;

	private Label label2;

	private Label label1;

	private GroupBox FirearmGroup;

	private GroupBox groupBox1;

	private ComboBox BulletCombo;

	private Label VelocityMeasurementLabel;

	private Label label6;

	private Label TwistMeasurementLabel;

	private cDoubleValueTextBox TwistTextBox;

	private Label label4;

	private Label label3;

	private ComboBox FirearmCombo;

	private Label label7;

	private Button CloseButton;

	private Label WeightMeasurementLabel;

	private Label label11;

	private Label label10;

	private cDoubleValueTextBox WeightTextBox;

	private cDoubleValueTextBox LengthTextBox;

	private cDoubleValueTextBox CaliberTextBox;

	private Label label9;

	private Label label8;

	private Label CaliberMeasurementLabel;

	private Label LengthMeasurementLabel;

	private GroupBox groupBox2;

	private Label StabilityFactorLabel;

	private cIntegerValueTextBox TemperatureTextBox;

	private cIntegerValueTextBox VelocityTextBox;

	private Label PressureMeasurementLabel;

	private cDoubleValueTextBox PressureTextBox;

	private PictureBox StabilityPictureBox;

	private Label label15;

	private Label label14;

	private Label label16;

	private Label label22;

	private Label label21;

	private Label label20;

	private Label label19;

	private Label label18;

	private Label label17;

	private Label label25;

	private Label label24;

	private Label label23;

	private PictureBox ArrowPictureBox;

	private cDoubleValueTextBox BallisticCoefficientTextBox;

	private RadioButton AltitudeRadioButton;

	private cDoubleValueTextBox AltitudeTextBox;

	private Label AltitudeMeasurementLabel;

	private RadioButton PressureRadioButton;

	private Label BulletStabilityLabel;

	private Label DegradationLabel;

	private Label CalculatedBCLabel;

	private Label BulletBCLabel;

	private GroupBox ImpactGroup;

	private Label RecommendedTwistLabel;

	private Label TemperatureMeasurementLabel;

	public cStabilityForm(cDataFiles DataFiles)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		SetClientSizeCore(FirearmGroup.Location.X + FirearmGroup.Width + 10, CloseButton.Location.Y + CloseButton.Height + 20);
		LoadCombo.SelectedIndexChanged += OnLoadSelected;
		BulletCombo.SelectedIndexChanged += OnBulletSelected;
		FirearmCombo.SelectedIndexChanged += OnFirearmSelected;
		CaliberTextBox.TextChanged += OnCaliberChanged;
		LengthTextBox.TextChanged += OnLengthChanged;
		WeightTextBox.TextChanged += OnBulletWeightChanged;
		TwistTextBox.TextChanged += OnTwistChanged;
		VelocityTextBox.TextChanged += OnVelocityChanged;
		TemperatureTextBox.TextChanged += OnTemperatureChanged;
		PressureTextBox.TextChanged += OnPressureChanged;
		AltitudeTextBox.TextChanged += OnAltitudeChanged;
		PressureRadioButton.Click += OnPressureClicked;
		AltitudeRadioButton.Click += OnAltitudeClicked;
		SetStaticToolTips();
		SetDataParameters();
		PopulateLoadCombo();
		PopulateBulletCombo();
		PopulateFirearmCombo();
		PopulateData();
		SetMinMax();
		m_fInitialized = true;
		UpdateButtons();
		SetStabilityFactor();
	}

	private void OnAltitudeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_StabilityData.Altitude = (int)cDataFiles.MetricToStandard(AltitudeTextBox.Value, cDataFiles.eDataType.Altitude);
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void OnAltitudeClicked(object sender, EventArgs e)
	{
		AltitudeRadioButton.Checked = !AltitudeRadioButton.Checked;
		PressureRadioButton.Checked = !AltitudeRadioButton.Checked;
		m_StabilityData.UseAltitude = AltitudeRadioButton.Checked;
		UpdateButtons();
		SetStabilityFactor();
	}

	private void OnBulletSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (BulletCombo.SelectedIndex > 0 || BulletCombo.SelectedItem is cBullet)
			{
				cBullet bullet = (cBullet)BulletCombo.SelectedItem;
				m_StabilityData.Bullet = bullet;
			}
			PopulateLoadCombo();
			PopulateFirearmCombo();
			PopulateData();
			SetMinMax();
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void OnCaliberChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_StabilityData.BulletDiameter = cDataFiles.MetricToStandard(CaliberTextBox.Value, cDataFiles.eDataType.Dimension);
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void OnFirearmSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cFirearm cFirearm2 = null;
			if (FirearmCombo.SelectedIndex > 0)
			{
				cFirearm2 = (cFirearm)FirearmCombo.SelectedItem;
			}
			if (cFirearm2 != null)
			{
				m_StabilityData.Twist = cFirearm2.Twist;
			}
			PopulateLoadCombo();
			PopulateBulletCombo();
			PopulateData();
			SetMinMax();
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void OnLengthChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_StabilityData.BulletLength = cDataFiles.MetricToStandard(LengthTextBox.Value, cDataFiles.eDataType.Dimension);
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void OnLoadSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			PopulateBulletCombo();
			PopulateFirearmCombo();
			PopulateData();
			SetMinMax();
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void OnPressureChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_StabilityData.Pressure = cDataFiles.MetricToStandard(PressureTextBox.Value, cDataFiles.eDataType.Pressure);
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void OnPressureClicked(object sender, EventArgs e)
	{
		PressureRadioButton.Checked = !PressureRadioButton.Checked;
		AltitudeRadioButton.Checked = !PressureRadioButton.Checked;
		m_StabilityData.UseAltitude = AltitudeRadioButton.Checked;
		UpdateButtons();
		SetStabilityFactor();
	}

	private void OnTemperatureChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_StabilityData.Temperature = (int)cDataFiles.MetricToStandard(TemperatureTextBox.Value, cDataFiles.eDataType.Temperature);
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void OnTwistChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_StabilityData.Twist = cDataFiles.MetricToStandard(TwistTextBox.Value, cDataFiles.eDataType.Firearm);
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void OnVelocityChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_StabilityData.MuzzleVelocity = (int)cDataFiles.MetricToStandard(VelocityTextBox.Value, cDataFiles.eDataType.Velocity);
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void OnBulletWeightChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_StabilityData.BulletWeight = cDataFiles.MetricToStandard(WeightTextBox.Value, cDataFiles.eDataType.BulletWeight);
			UpdateButtons();
			SetStabilityFactor();
		}
	}

	private void PopulateBulletCombo()
	{
		m_fPopulating = true;
		cBullet cBullet2 = null;
		if (BulletCombo.SelectedIndex > 0 || BulletCombo.SelectedItem is cBullet)
		{
			cBullet2 = (cBullet)BulletCombo.SelectedItem;
		}
		BulletCombo.Items.Clear();
		cLoad cLoad2 = null;
		if (LoadCombo.SelectedIndex > 0)
		{
			cLoad2 = (cLoad)LoadCombo.SelectedItem;
		}
		cFirearm cFirearm2 = null;
		if (FirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)FirearmCombo.SelectedItem;
		}
		if (cLoad2 != null)
		{
			BulletCombo.Items.Add(cLoad2.Bullet);
			m_StabilityData.Bullet = cLoad2.Bullet;
		}
		else
		{
			BulletCombo.Items.Add("No Specific Bullet");
			foreach (cBullet bullet in m_DataFiles.BulletList)
			{
				if ((!m_DataFiles.Preferences.HideUncheckedSupplies || bullet.Checked) && (cFirearm2 == null || cFirearm2.CanUseBullet(bullet)) && bullet.FirearmType == cFirearm.eFireArmType.Rifle)
				{
					BulletCombo.Items.Add(bullet);
				}
			}
		}
		if (cBullet2 != null)
		{
			BulletCombo.SelectedItem = cBullet2;
		}
		if (BulletCombo.SelectedIndex == -1)
		{
			BulletCombo.SelectedIndex = 0;
		}
		if (BulletCombo.SelectedIndex > 0 || BulletCombo.SelectedItem is cBullet)
		{
			m_StabilityData.Bullet = BulletCombo.SelectedItem as cBullet;
		}
		m_fPopulating = false;
	}

	private void PopulateData()
	{
		m_fPopulating = true;
		CaliberTextBox.Value = cDataFiles.StandardToMetric(m_StabilityData.BulletDiameter, cDataFiles.eDataType.Dimension);
		BallisticCoefficientTextBox.Value = m_StabilityData.BallisticCoefficient;
		LengthTextBox.Value = cDataFiles.StandardToMetric(m_StabilityData.BulletLength, cDataFiles.eDataType.Dimension);
		WeightTextBox.Value = cDataFiles.StandardToMetric(m_StabilityData.BulletWeight, cDataFiles.eDataType.BulletWeight);
		TwistTextBox.Value = cDataFiles.StandardToMetric(m_StabilityData.Twist, cDataFiles.eDataType.Firearm);
		VelocityTextBox.Value = (int)cDataFiles.StandardToMetric(m_StabilityData.MuzzleVelocity, cDataFiles.eDataType.Velocity);
		TemperatureTextBox.Value = (int)cDataFiles.StandardToMetric(m_StabilityData.Temperature, cDataFiles.eDataType.Temperature);
		PressureTextBox.Value = cDataFiles.StandardToMetric(m_StabilityData.Pressure, cDataFiles.eDataType.Pressure);
		AltitudeTextBox.Value = (int)cDataFiles.StandardToMetric(m_StabilityData.Altitude, cDataFiles.eDataType.Altitude);
		AltitudeRadioButton.Checked = m_StabilityData.UseAltitude;
		PressureRadioButton.Checked = !m_StabilityData.UseAltitude;
		m_fPopulating = false;
	}

	private void PopulateFirearmCombo()
	{
		m_fPopulating = true;
		cFirearm cFirearm2 = null;
		if (FirearmCombo.SelectedIndex > 0 || FirearmCombo.SelectedItem is cFirearm)
		{
			cFirearm2 = (cFirearm)FirearmCombo.SelectedItem;
		}
		FirearmCombo.Items.Clear();
		cBullet cBullet2 = null;
		if (BulletCombo.SelectedIndex > 0 || BulletCombo.SelectedItem is cBullet)
		{
			cBullet2 = (cBullet)BulletCombo.SelectedItem;
		}
		FirearmCombo.Items.Add("No Specific Firearm");
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			if (firearm.FirearmType == cFirearm.eFireArmType.Rifle && (cBullet2 == null || firearm.CanUseBullet(cBullet2)))
			{
				FirearmCombo.Items.Add(firearm);
			}
		}
		if (cFirearm2 != null)
		{
			FirearmCombo.SelectedItem = cFirearm2;
		}
		if (FirearmCombo.SelectedIndex == -1)
		{
			FirearmCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
	}

	private void PopulateLoadCombo()
	{
		m_fPopulating = true;
		cLoad cLoad2 = null;
		if (LoadCombo.SelectedIndex > 0 || LoadCombo.SelectedItem is cFirearm)
		{
			cLoad2 = (cLoad)LoadCombo.SelectedItem;
		}
		cFirearm cFirearm2 = null;
		if (FirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)FirearmCombo.SelectedItem;
		}
		cBullet cBullet2 = null;
		if (BulletCombo.SelectedIndex > 0)
		{
			cBullet2 = (cBullet)BulletCombo.SelectedItem;
		}
		LoadCombo.Items.Clear();
		LoadCombo.Items.Add("No Specific Load");
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			if (load.FirearmType == cFirearm.eFireArmType.Rifle && (cBullet2 == null || load.Bullet.CompareTo(cBullet2) == 0) && (cFirearm2 == null || cFirearm2.HasCaliber(load.Caliber)) && (!m_DataFiles.Preferences.HideUncheckedCalibers || load.Caliber.Checked) && (!m_DataFiles.Preferences.HideUncheckedSupplies || load.Bullet.Checked) && (!m_DataFiles.Preferences.HideUncheckedSupplies || load.Case.Checked) && (!m_DataFiles.Preferences.HideUncheckedSupplies || load.Primer.Checked) && (!m_DataFiles.Preferences.HideUncheckedSupplies || load.Powder.Checked))
			{
				LoadCombo.Items.Add(load);
			}
		}
		if (cLoad2 != null)
		{
			LoadCombo.SelectedItem = cLoad2;
		}
		if (LoadCombo.SelectedIndex == -1)
		{
			LoadCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
	}

	private void SetDataParameters()
	{
		LengthTextBox.NumDecimals = m_DataFiles.Preferences.DimensionDecimals;
		LengthTextBox.MaxLength = m_DataFiles.Preferences.DimensionDecimals + 1 + ((!m_DataFiles.Preferences.MetricDimensions) ? 1 : 2);
		CaliberTextBox.NumDecimals = m_DataFiles.Preferences.DimensionDecimals;
		CaliberTextBox.MaxLength = m_DataFiles.Preferences.DimensionDecimals + 1 + ((!m_DataFiles.Preferences.MetricDimensions) ? 1 : 2);
		WeightTextBox.NumDecimals = m_DataFiles.Preferences.BulletWeightDecimals;
		WeightTextBox.MaxLength = 4 + m_DataFiles.Preferences.BulletWeightDecimals;
		TwistTextBox.NumDecimals = m_DataFiles.Preferences.FirearmDecimals;
		TwistTextBox.MaxLength = 3 + m_DataFiles.Preferences.FirearmDecimals;
		cDataFiles.SetMetricLabel(CaliberMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(LengthMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(WeightMeasurementLabel, cDataFiles.eDataType.BulletWeight);
		cDataFiles.SetMetricLabel(TwistMeasurementLabel, cDataFiles.eDataType.Firearm);
		cDataFiles.SetMetricLabel(VelocityMeasurementLabel, cDataFiles.eDataType.Velocity);
		cDataFiles.SetMetricLabel(TemperatureMeasurementLabel, cDataFiles.eDataType.Temperature);
		Bitmap stabilityChart = Resources.StabilityChart;
		m_ArrowBitmap = Resources.StabilityArrow;
		m_ArrowRightBitmap = Resources.StabilityArrowRight;
		StabilityPictureBox.Image = stabilityChart;
		ArrowPictureBox.Image = m_ArrowBitmap;
	}

	private void SetMinMax()
	{
		cLoad cLoad2 = null;
		if (LoadCombo.SelectedIndex > 0)
		{
			cLoad2 = (cLoad)LoadCombo.SelectedItem;
		}
		cBullet cBullet2 = null;
		if (BulletCombo.SelectedIndex > 0 || BulletCombo.SelectedItem is cBullet)
		{
			cBullet2 = (cBullet)BulletCombo.SelectedItem;
		}
		cFirearm cFirearm2 = null;
		if (FirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)FirearmCombo.SelectedItem;
		}
		cCaliberList cCaliberList2 = m_DataFiles.CaliberList;
		if (cBullet2 != null)
		{
			cCaliberList2 = new cCaliberList();
			foreach (cBulletCaliber bulletCaliber in cBullet2.BulletCaliberList)
			{
				cCaliberList2.Add(bulletCaliber.Caliber);
			}
		}
		else if (cFirearm2 != null)
		{
			cCaliberList2 = new cCaliberList();
			foreach (cFirearmCaliber caliber in cFirearm2.CaliberList)
			{
				cCaliberList2.Add(caliber.Caliber);
			}
		}
		double num = 1000.0;
		double num2 = 0.0;
		double num3 = cBullet.MaxBulletWeight;
		double num4 = 0.0;
		foreach (cCaliber item in cCaliberList2)
		{
			if ((cLoad2 == null || cLoad2.Caliber.CompareTo(item) == 0) && (cFirearm2 == null || cFirearm2.HasCaliber(item)) && (cBullet2 == null || cBullet2.HasCaliber(item)))
			{
				if (item.MinBulletDiameter < num)
				{
					num = item.MinBulletDiameter;
				}
				if (item.MaxBulletDiameter > num2)
				{
					num2 = item.MaxBulletDiameter;
				}
				if (item.MinBulletWeight < num3)
				{
					num3 = item.MinBulletWeight;
				}
				if (item.MaxBulletWeight > num4)
				{
					num4 = item.MaxBulletWeight;
				}
			}
		}
		CaliberTextBox.MinValue = cDataFiles.StandardToMetric(num, cDataFiles.eDataType.Dimension);
		CaliberTextBox.MaxValue = cDataFiles.StandardToMetric(num2, cDataFiles.eDataType.Dimension);
		if (!CaliberTextBox.ValueOK)
		{
			CaliberTextBox.Value = CaliberTextBox.MinValue;
			m_StabilityData.BulletDiameter = cDataFiles.MetricToStandard(CaliberTextBox.MinValue, cDataFiles.eDataType.Dimension);
		}
		if (CaliberTextBox.MinValue == CaliberTextBox.MaxValue)
		{
			CaliberTextBox.Enabled = false;
			m_StabilityData.BulletDiameter = cDataFiles.MetricToStandard(CaliberTextBox.MinValue, cDataFiles.eDataType.Dimension);
		}
		else
		{
			CaliberTextBox.Enabled = true;
		}
		if (cBullet2 != null)
		{
			WeightTextBox.MinValue = cDataFiles.StandardToMetric(cBullet2.Weight, cDataFiles.eDataType.BulletWeight);
			WeightTextBox.MaxValue = cDataFiles.StandardToMetric(cBullet2.Weight, cDataFiles.eDataType.BulletWeight);
			WeightTextBox.Enabled = false;
		}
		else
		{
			WeightTextBox.MinValue = cDataFiles.StandardToMetric(num3, cDataFiles.eDataType.BulletWeight);
			WeightTextBox.MaxValue = cDataFiles.StandardToMetric(num4, cDataFiles.eDataType.BulletWeight);
			WeightTextBox.Enabled = true;
		}
		if (!WeightTextBox.ValueOK)
		{
			WeightTextBox.Value = WeightTextBox.MinValue;
			m_StabilityData.BulletWeight = cDataFiles.MetricToStandard(WeightTextBox.Value, cDataFiles.eDataType.BulletWeight);
		}
		LengthTextBox.MinValue = cDataFiles.StandardToMetric(0.05, cDataFiles.eDataType.Dimension);
		LengthTextBox.MaxValue = cDataFiles.StandardToMetric(3.0, cDataFiles.eDataType.Dimension);
		LengthTextBox.Enabled = cBullet2 == null || cBullet2.Length == 0.0;
		BallisticCoefficientTextBox.Enabled = cBullet2 == null;
		if (cLoad2 != null)
		{
			int num5 = 5000;
			int num6 = 500;
			bool flag = false;
			foreach (cCharge charge in cLoad2.ChargeList)
			{
				foreach (cChargeTest test in charge.TestList)
				{
					flag = true;
					if (test.MuzzleVelocity < num5)
					{
						num5 = test.MuzzleVelocity;
					}
					if (test.MuzzleVelocity > num6)
					{
						num6 = test.MuzzleVelocity;
					}
				}
			}
			if (flag)
			{
				VelocityTextBox.MinValue = (int)cDataFiles.StandardToMetric(num5, cDataFiles.eDataType.Velocity);
				VelocityTextBox.MaxValue = (int)cDataFiles.StandardToMetric(num6, cDataFiles.eDataType.Velocity);
			}
			else
			{
				VelocityTextBox.MinValue = cm_nMinVelocity;
				VelocityTextBox.MaxValue = (int)cDataFiles.StandardToMetric(5000.0, cDataFiles.eDataType.Velocity);
			}
		}
		else
		{
			VelocityTextBox.MinValue = (int)cDataFiles.StandardToMetric(cm_nMinVelocity, cDataFiles.eDataType.Velocity);
			VelocityTextBox.MaxValue = (int)cDataFiles.StandardToMetric(5000.0, cDataFiles.eDataType.Velocity);
		}
		if (!VelocityTextBox.ValueOK)
		{
			VelocityTextBox.Value = VelocityTextBox.MinValue;
			m_StabilityData.MuzzleVelocity = (int)cDataFiles.MetricToStandard(VelocityTextBox.Value, cDataFiles.eDataType.Velocity);
		}
		if (cFirearm2 != null)
		{
			TwistTextBox.Enabled = false;
			return;
		}
		TwistTextBox.MinValue = cDataFiles.StandardToMetric(5.0, cDataFiles.eDataType.Firearm);
		TwistTextBox.MaxValue = cDataFiles.StandardToMetric(78.0, cDataFiles.eDataType.Firearm);
		TwistTextBox.Enabled = true;
	}

	private void SetStabilityFactor()
	{
		double num = (m_fCalculateOK ? m_StabilityData.StabilityFactor : 0.0);
		StabilityFactorLabel.Text = $"Stability Factor (Sg) = {num:F2}";
		BulletStabilityLabel.Visible = Math.Round(num, 2) > 0.0;
		if (num < 1.0)
		{
			BulletStabilityLabel.Text = "This bullet is unstable!";
		}
		else if (num < 1.5)
		{
			BulletStabilityLabel.Text = "This bullet is marginally stable.";
		}
		else
		{
			BulletStabilityLabel.Text = "This bullet is stable.";
		}
		if ((num > 0.0 && num < 1.5) || num > 4.0)
		{
			RecommendedTwistLabel.Visible = true;
			string text = "Recommended Twist: 1:{0:F";
			text += $"{m_DataFiles.Preferences.FirearmDecimals:G0}";
			text += "} ";
			text += cDataFiles.MetricString(cDataFiles.eDataType.Firearm);
			RecommendedTwistLabel.Text = string.Format(text, m_StabilityData.RecommendedTwist);
		}
		else
		{
			RecommendedTwistLabel.Visible = false;
		}
		if (num > 0.0 && num < 1.5)
		{
			ImpactGroup.Visible = true;
			BulletBCLabel.Text = $"{m_StabilityData.BallisticCoefficient:F3}";
			CalculatedBCLabel.Text = $"{m_StabilityData.AdjustedBC:F3}";
			DegradationLabel.Text = $"{((m_StabilityData.BallisticCoefficient != 0.0) ? ((1.0 - m_StabilityData.AdjustedBC / m_StabilityData.BallisticCoefficient) * 100.0) : 0.0):F0}%";
		}
		else
		{
			ImpactGroup.Visible = false;
		}
		if (num > 4.0)
		{
			ArrowPictureBox.Image = Resources.StabilityArrowRight;
		}
		else
		{
			ArrowPictureBox.Image = Resources.StabilityArrow;
		}
		int num2 = StabilityPictureBox.Location.X - ArrowPictureBox.Width / 2;
		int num3 = StabilityPictureBox.Location.Y - ArrowPictureBox.Height;
		int num4 = (int)((double)num2 + num * (double)(StabilityPictureBox.Width / 4));
		if (num4 < num2)
		{
			num4 = num2;
		}
		if (num4 > num2 + StabilityPictureBox.Width)
		{
			num4 = num2 + StabilityPictureBox.Width;
		}
		ArrowPictureBox.Location = new Point(num4, num3);
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_LoadToolTip.ShowAlways = true;
			m_LoadToolTip.RemoveAll();
			m_LoadToolTip.SetToolTip(LoadCombo, "Select the load containing the bullet to be analyzed (optional).");
			m_BulletToolTip.ShowAlways = true;
			m_BulletToolTip.RemoveAll();
			m_BulletToolTip.SetToolTip(BulletCombo, "Select the specific bullet to be analyzed (optional).");
			m_FirearmToolTip.ShowAlways = true;
			m_FirearmToolTip.RemoveAll();
			m_FirearmToolTip.SetToolTip(FirearmCombo, "Select the firearm that will fire the bullet (optional).");
			LengthTextBox.ToolTip = "Length of the bullet to be analyzed.";
			CaliberTextBox.ToolTip = "Caliber (diameter) of the bullet to be analyzed.";
			WeightTextBox.ToolTip = "Weight of the bullet to be analyzed.";
			TwistTextBox.ToolTip = "Twist rate of the firearm that will fire the bullet to be analyzed.";
			VelocityTextBox.ToolTip = "Muzzle velocity of the bullet to be analyzed.";
			TemperatureTextBox.ToolTip = "Anticipated temperature where the bullet will be fired.";
			PressureTextBox.ToolTip = "Anticipated barometric Pressure where the bullet will be fired.";
		}
	}

	private void UpdateButtons()
	{
		m_fCalculateOK = true;
		PressureTextBox.Enabled = !m_StabilityData.UseAltitude;
		TemperatureTextBox.Enabled = !m_StabilityData.UseAltitude;
		AltitudeTextBox.Enabled = m_StabilityData.UseAltitude;
		if (!CaliberTextBox.ValueOK)
		{
			m_fCalculateOK = false;
		}
		if (!LengthTextBox.ValueOK)
		{
			m_fCalculateOK = false;
		}
		if (!WeightTextBox.ValueOK)
		{
			m_fCalculateOK = false;
		}
		if (!TwistTextBox.ValueOK)
		{
			m_fCalculateOK = false;
		}
		if (!VelocityTextBox.ValueOK)
		{
			m_fCalculateOK = false;
		}
		if (!TemperatureTextBox.ValueOK)
		{
			m_fCalculateOK = false;
		}
		if (!PressureTextBox.ValueOK)
		{
			m_fCalculateOK = false;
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
		this.BulletGroup = new System.Windows.Forms.GroupBox();
		this.BallisticCoefficientTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.CaliberMeasurementLabel = new System.Windows.Forms.Label();
		this.LengthMeasurementLabel = new System.Windows.Forms.Label();
		this.WeightMeasurementLabel = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.WeightTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.LengthTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.CaliberTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.label9 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.BulletCombo = new System.Windows.Forms.ComboBox();
		this.LoadCombo = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.FirearmGroup = new System.Windows.Forms.GroupBox();
		this.VelocityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.VelocityMeasurementLabel = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.TwistMeasurementLabel = new System.Windows.Forms.Label();
		this.TwistTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.FirearmCombo = new System.Windows.Forms.ComboBox();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.TemperatureMeasurementLabel = new System.Windows.Forms.Label();
		this.AltitudeRadioButton = new System.Windows.Forms.RadioButton();
		this.AltitudeTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.AltitudeMeasurementLabel = new System.Windows.Forms.Label();
		this.PressureRadioButton = new System.Windows.Forms.RadioButton();
		this.PressureTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.PressureMeasurementLabel = new System.Windows.Forms.Label();
		this.TemperatureTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.label7 = new System.Windows.Forms.Label();
		this.CloseButton = new System.Windows.Forms.Button();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.RecommendedTwistLabel = new System.Windows.Forms.Label();
		this.ImpactGroup = new System.Windows.Forms.GroupBox();
		this.DegradationLabel = new System.Windows.Forms.Label();
		this.BulletBCLabel = new System.Windows.Forms.Label();
		this.CalculatedBCLabel = new System.Windows.Forms.Label();
		this.BulletStabilityLabel = new System.Windows.Forms.Label();
		this.ArrowPictureBox = new System.Windows.Forms.PictureBox();
		this.label25 = new System.Windows.Forms.Label();
		this.label24 = new System.Windows.Forms.Label();
		this.label23 = new System.Windows.Forms.Label();
		this.label22 = new System.Windows.Forms.Label();
		this.label21 = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.label19 = new System.Windows.Forms.Label();
		this.label18 = new System.Windows.Forms.Label();
		this.label17 = new System.Windows.Forms.Label();
		this.label16 = new System.Windows.Forms.Label();
		this.label15 = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.StabilityPictureBox = new System.Windows.Forms.PictureBox();
		this.StabilityFactorLabel = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		this.BulletGroup.SuspendLayout();
		this.FirearmGroup.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.ImpactGroup.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ArrowPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.StabilityPictureBox).BeginInit();
		base.SuspendLayout();
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(13, 25);
		label.Name = "label13";
		label.Size = new System.Drawing.Size(88, 13);
		label.TabIndex = 17;
		label.Text = "Bullet BC:";
		label.TextAlign = System.Drawing.ContentAlignment.TopRight;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(13, 48);
		label2.Name = "label27";
		label2.Size = new System.Drawing.Size(88, 13);
		label2.TabIndex = 19;
		label2.Text = "Calculated BC:";
		label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(13, 71);
		label3.Name = "label29";
		label3.Size = new System.Drawing.Size(88, 13);
		label3.TabIndex = 21;
		label3.Text = "BC Degradation:";
		label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.BulletGroup.Controls.Add(this.BallisticCoefficientTextBox);
		this.BulletGroup.Controls.Add(this.CaliberMeasurementLabel);
		this.BulletGroup.Controls.Add(this.LengthMeasurementLabel);
		this.BulletGroup.Controls.Add(this.WeightMeasurementLabel);
		this.BulletGroup.Controls.Add(this.label11);
		this.BulletGroup.Controls.Add(this.label10);
		this.BulletGroup.Controls.Add(this.WeightTextBox);
		this.BulletGroup.Controls.Add(this.LengthTextBox);
		this.BulletGroup.Controls.Add(this.CaliberTextBox);
		this.BulletGroup.Controls.Add(this.label9);
		this.BulletGroup.Controls.Add(this.label8);
		this.BulletGroup.Controls.Add(this.BulletCombo);
		this.BulletGroup.Controls.Add(this.LoadCombo);
		this.BulletGroup.Controls.Add(this.label2);
		this.BulletGroup.Controls.Add(this.label1);
		this.BulletGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.BulletGroup.Location = new System.Drawing.Point(12, 12);
		this.BulletGroup.Name = "BulletGroup";
		this.BulletGroup.Size = new System.Drawing.Size(493, 177);
		this.BulletGroup.TabIndex = 0;
		this.BulletGroup.TabStop = false;
		this.BulletGroup.Text = "Bullet Data";
		this.BallisticCoefficientTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BallisticCoefficientTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BallisticCoefficientTextBox.Location = new System.Drawing.Point(278, 72);
		this.BallisticCoefficientTextBox.MaxValue = 0.0;
		this.BallisticCoefficientTextBox.MinValue = 0.0;
		this.BallisticCoefficientTextBox.Name = "BallisticCoefficientTextBox";
		this.BallisticCoefficientTextBox.NumDecimals = 3;
		this.BallisticCoefficientTextBox.Size = new System.Drawing.Size(47, 20);
		this.BallisticCoefficientTextBox.TabIndex = 3;
		this.BallisticCoefficientTextBox.Text = "0.000";
		this.BallisticCoefficientTextBox.ToolTip = "";
		this.BallisticCoefficientTextBox.Value = 0.0;
		this.BallisticCoefficientTextBox.ZeroAllowed = true;
		this.CaliberMeasurementLabel.AutoSize = true;
		this.CaliberMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CaliberMeasurementLabel.Location = new System.Drawing.Point(118, 75);
		this.CaliberMeasurementLabel.Name = "CaliberMeasurementLabel";
		this.CaliberMeasurementLabel.Size = new System.Drawing.Size(16, 13);
		this.CaliberMeasurementLabel.TabIndex = 15;
		this.CaliberMeasurementLabel.Text = "gr";
		this.LengthMeasurementLabel.AutoSize = true;
		this.LengthMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LengthMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LengthMeasurementLabel.Location = new System.Drawing.Point(117, 100);
		this.LengthMeasurementLabel.Name = "LengthMeasurementLabel";
		this.LengthMeasurementLabel.Size = new System.Drawing.Size(15, 13);
		this.LengthMeasurementLabel.TabIndex = 14;
		this.LengthMeasurementLabel.Text = "in";
		this.WeightMeasurementLabel.AutoSize = true;
		this.WeightMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.WeightMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.WeightMeasurementLabel.Location = new System.Drawing.Point(331, 100);
		this.WeightMeasurementLabel.Name = "WeightMeasurementLabel";
		this.WeightMeasurementLabel.Size = new System.Drawing.Size(16, 13);
		this.WeightMeasurementLabel.TabIndex = 13;
		this.WeightMeasurementLabel.Text = "gr";
		this.label11.AutoSize = true;
		this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label11.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label11.Location = new System.Drawing.Point(228, 100);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(44, 13);
		this.label11.TabIndex = 12;
		this.label11.Text = "Weight:";
		this.label10.AutoSize = true;
		this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label10.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label10.Location = new System.Drawing.Point(174, 75);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(98, 13);
		this.label10.TabIndex = 11;
		this.label10.Text = "Ballistic Coefficient:";
		this.WeightTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.WeightTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.WeightTextBox.Location = new System.Drawing.Point(278, 97);
		this.WeightTextBox.MaxValue = 0.0;
		this.WeightTextBox.MinValue = 0.0;
		this.WeightTextBox.Name = "WeightTextBox";
		this.WeightTextBox.NumDecimals = 3;
		this.WeightTextBox.Size = new System.Drawing.Size(47, 20);
		this.WeightTextBox.TabIndex = 5;
		this.WeightTextBox.Text = "0.000";
		this.WeightTextBox.ToolTip = "";
		this.WeightTextBox.Value = 0.0;
		this.WeightTextBox.ZeroAllowed = true;
		this.LengthTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.LengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LengthTextBox.Location = new System.Drawing.Point(64, 97);
		this.LengthTextBox.MaxValue = 0.0;
		this.LengthTextBox.MinValue = 0.0;
		this.LengthTextBox.Name = "LengthTextBox";
		this.LengthTextBox.NumDecimals = 3;
		this.LengthTextBox.Size = new System.Drawing.Size(47, 20);
		this.LengthTextBox.TabIndex = 4;
		this.LengthTextBox.Text = "0.000";
		this.LengthTextBox.ToolTip = "";
		this.LengthTextBox.Value = 0.0;
		this.LengthTextBox.ZeroAllowed = true;
		this.CaliberTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CaliberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberTextBox.Location = new System.Drawing.Point(64, 72);
		this.CaliberTextBox.MaxValue = 0.0;
		this.CaliberTextBox.MinValue = 0.0;
		this.CaliberTextBox.Name = "CaliberTextBox";
		this.CaliberTextBox.NumDecimals = 3;
		this.CaliberTextBox.Size = new System.Drawing.Size(47, 20);
		this.CaliberTextBox.TabIndex = 2;
		this.CaliberTextBox.Text = "0.000";
		this.CaliberTextBox.ToolTip = "";
		this.CaliberTextBox.Value = 0.0;
		this.CaliberTextBox.ZeroAllowed = true;
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label9.Location = new System.Drawing.Point(15, 100);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(43, 13);
		this.label9.TabIndex = 5;
		this.label9.Text = "Length:";
		this.label8.AutoSize = true;
		this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label8.Location = new System.Drawing.Point(6, 75);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(52, 13);
		this.label8.TabIndex = 4;
		this.label8.Text = "Diameter:";
		this.BulletCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BulletCombo.DropDownWidth = 431;
		this.BulletCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletCombo.FormattingEnabled = true;
		this.BulletCombo.Location = new System.Drawing.Point(55, 47);
		this.BulletCombo.Name = "BulletCombo";
		this.BulletCombo.Size = new System.Drawing.Size(431, 21);
		this.BulletCombo.TabIndex = 1;
		this.LoadCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.LoadCombo.DropDownWidth = 500;
		this.LoadCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadCombo.FormattingEnabled = true;
		this.LoadCombo.Location = new System.Drawing.Point(55, 22);
		this.LoadCombo.Name = "LoadCombo";
		this.LoadCombo.Size = new System.Drawing.Size(431, 21);
		this.LoadCombo.TabIndex = 0;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(6, 50);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(43, 13);
		this.label2.TabIndex = 1;
		this.label2.Text = "* Bullet:";
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(7, 25);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(41, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "* Load:";
		this.FirearmGroup.Controls.Add(this.VelocityTextBox);
		this.FirearmGroup.Controls.Add(this.VelocityMeasurementLabel);
		this.FirearmGroup.Controls.Add(this.label6);
		this.FirearmGroup.Controls.Add(this.TwistMeasurementLabel);
		this.FirearmGroup.Controls.Add(this.TwistTextBox);
		this.FirearmGroup.Controls.Add(this.label4);
		this.FirearmGroup.Controls.Add(this.label3);
		this.FirearmGroup.Controls.Add(this.FirearmCombo);
		this.FirearmGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FirearmGroup.Location = new System.Drawing.Point(511, 12);
		this.FirearmGroup.Name = "FirearmGroup";
		this.FirearmGroup.Size = new System.Drawing.Size(400, 88);
		this.FirearmGroup.TabIndex = 1;
		this.FirearmGroup.TabStop = false;
		this.FirearmGroup.Text = "Firearm Data";
		this.VelocityTextBox.BackColor = System.Drawing.Color.LightPink;
		this.VelocityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.VelocityTextBox.Location = new System.Drawing.Point(268, 47);
		this.VelocityTextBox.MaxLength = 4;
		this.VelocityTextBox.MaxValue = 5000;
		this.VelocityTextBox.MinValue = 500;
		this.VelocityTextBox.Name = "VelocityTextBox";
		this.VelocityTextBox.Required = false;
		this.VelocityTextBox.Size = new System.Drawing.Size(43, 20);
		this.VelocityTextBox.TabIndex = 2;
		this.VelocityTextBox.Text = "0";
		this.VelocityTextBox.ToolTip = "";
		this.VelocityTextBox.Value = 0;
		this.VelocityMeasurementLabel.AutoSize = true;
		this.VelocityMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.VelocityMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.VelocityMeasurementLabel.Location = new System.Drawing.Point(317, 50);
		this.VelocityMeasurementLabel.Name = "VelocityMeasurementLabel";
		this.VelocityMeasurementLabel.Size = new System.Drawing.Size(21, 13);
		this.VelocityMeasurementLabel.TabIndex = 10;
		this.VelocityMeasurementLabel.Text = "fps";
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label6.Location = new System.Drawing.Point(179, 50);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(83, 13);
		this.label6.TabIndex = 8;
		this.label6.Text = "Muzzle Velocity:";
		this.TwistMeasurementLabel.AutoSize = true;
		this.TwistMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TwistMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TwistMeasurementLabel.Location = new System.Drawing.Point(124, 50);
		this.TwistMeasurementLabel.Name = "TwistMeasurementLabel";
		this.TwistMeasurementLabel.Size = new System.Drawing.Size(19, 13);
		this.TwistMeasurementLabel.TabIndex = 7;
		this.TwistMeasurementLabel.Text = "In.";
		this.TwistTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TwistTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TwistTextBox.Location = new System.Drawing.Point(73, 47);
		this.TwistTextBox.MaxLength = 2;
		this.TwistTextBox.MaxValue = 78.0;
		this.TwistTextBox.MinValue = 5.0;
		this.TwistTextBox.Name = "TwistTextBox";
		this.TwistTextBox.NumDecimals = 0;
		this.TwistTextBox.Size = new System.Drawing.Size(45, 20);
		this.TwistTextBox.TabIndex = 1;
		this.TwistTextBox.Text = "10";
		this.TwistTextBox.ToolTip = "";
		this.TwistTextBox.Value = 10.0;
		this.TwistTextBox.ZeroAllowed = true;
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label4.Location = new System.Drawing.Point(6, 50);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(61, 13);
		this.label4.TabIndex = 5;
		this.label4.Text = "Twist - 1 in:";
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(23, 25);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(44, 13);
		this.label3.TabIndex = 4;
		this.label3.Text = "Firearm:";
		this.FirearmCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCombo.FormattingEnabled = true;
		this.FirearmCombo.Location = new System.Drawing.Point(73, 22);
		this.FirearmCombo.Name = "FirearmCombo";
		this.FirearmCombo.Size = new System.Drawing.Size(297, 21);
		this.FirearmCombo.TabIndex = 0;
		this.groupBox1.Controls.Add(this.TemperatureMeasurementLabel);
		this.groupBox1.Controls.Add(this.AltitudeRadioButton);
		this.groupBox1.Controls.Add(this.AltitudeTextBox);
		this.groupBox1.Controls.Add(this.AltitudeMeasurementLabel);
		this.groupBox1.Controls.Add(this.PressureRadioButton);
		this.groupBox1.Controls.Add(this.PressureTextBox);
		this.groupBox1.Controls.Add(this.PressureMeasurementLabel);
		this.groupBox1.Controls.Add(this.TemperatureTextBox);
		this.groupBox1.Controls.Add(this.label7);
		this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox1.Location = new System.Drawing.Point(511, 109);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(400, 83);
		this.groupBox1.TabIndex = 2;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Environmental Data";
		this.TemperatureMeasurementLabel.AutoSize = true;
		this.TemperatureMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TemperatureMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TemperatureMeasurementLabel.Location = new System.Drawing.Point(306, 27);
		this.TemperatureMeasurementLabel.Name = "TemperatureMeasurementLabel";
		this.TemperatureMeasurementLabel.Size = new System.Drawing.Size(13, 13);
		this.TemperatureMeasurementLabel.TabIndex = 20;
		this.TemperatureMeasurementLabel.Text = "ft";
		this.AltitudeRadioButton.AutoCheck = false;
		this.AltitudeRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AltitudeRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AltitudeRadioButton.Location = new System.Drawing.Point(23, 50);
		this.AltitudeRadioButton.Name = "AltitudeRadioButton";
		this.AltitudeRadioButton.Size = new System.Drawing.Size(69, 17);
		this.AltitudeRadioButton.TabIndex = 19;
		this.AltitudeRadioButton.TabStop = true;
		this.AltitudeRadioButton.Text = "Altitude:";
		this.AltitudeRadioButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.AltitudeRadioButton.UseVisualStyleBackColor = true;
		this.AltitudeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.AltitudeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AltitudeTextBox.Location = new System.Drawing.Point(98, 49);
		this.AltitudeTextBox.MaxValue = 0.0;
		this.AltitudeTextBox.MinValue = 0.0;
		this.AltitudeTextBox.Name = "AltitudeTextBox";
		this.AltitudeTextBox.NumDecimals = 0;
		this.AltitudeTextBox.Size = new System.Drawing.Size(46, 20);
		this.AltitudeTextBox.TabIndex = 17;
		this.AltitudeTextBox.Text = "0";
		this.AltitudeTextBox.ToolTip = "";
		this.AltitudeTextBox.Value = 0.0;
		this.AltitudeTextBox.ZeroAllowed = true;
		this.AltitudeMeasurementLabel.AutoSize = true;
		this.AltitudeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AltitudeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AltitudeMeasurementLabel.Location = new System.Drawing.Point(150, 52);
		this.AltitudeMeasurementLabel.Name = "AltitudeMeasurementLabel";
		this.AltitudeMeasurementLabel.Size = new System.Drawing.Size(13, 13);
		this.AltitudeMeasurementLabel.TabIndex = 18;
		this.AltitudeMeasurementLabel.Text = "ft";
		this.PressureRadioButton.AutoCheck = false;
		this.PressureRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PressureRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PressureRadioButton.Location = new System.Drawing.Point(23, 25);
		this.PressureRadioButton.Name = "PressureRadioButton";
		this.PressureRadioButton.Size = new System.Drawing.Size(69, 17);
		this.PressureRadioButton.TabIndex = 16;
		this.PressureRadioButton.TabStop = true;
		this.PressureRadioButton.Text = "Pressure:";
		this.PressureRadioButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.PressureRadioButton.UseVisualStyleBackColor = true;
		this.PressureTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.PressureTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PressureTextBox.Location = new System.Drawing.Point(98, 24);
		this.PressureTextBox.MaxValue = 0.0;
		this.PressureTextBox.MinValue = 0.0;
		this.PressureTextBox.Name = "PressureTextBox";
		this.PressureTextBox.NumDecimals = 2;
		this.PressureTextBox.Size = new System.Drawing.Size(46, 20);
		this.PressureTextBox.TabIndex = 2;
		this.PressureTextBox.Text = "0.00";
		this.PressureTextBox.ToolTip = "";
		this.PressureTextBox.Value = 0.0;
		this.PressureTextBox.ZeroAllowed = true;
		this.PressureMeasurementLabel.AutoSize = true;
		this.PressureMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PressureMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PressureMeasurementLabel.Location = new System.Drawing.Point(150, 24);
		this.PressureMeasurementLabel.Name = "PressureMeasurementLabel";
		this.PressureMeasurementLabel.Size = new System.Drawing.Size(32, 13);
		this.PressureMeasurementLabel.TabIndex = 15;
		this.PressureMeasurementLabel.Text = "in Hg";
		this.TemperatureTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TemperatureTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TemperatureTextBox.Location = new System.Drawing.Point(268, 22);
		this.TemperatureTextBox.MaxLength = 3;
		this.TemperatureTextBox.MaxValue = 150;
		this.TemperatureTextBox.MinValue = 0;
		this.TemperatureTextBox.Name = "TemperatureTextBox";
		this.TemperatureTextBox.Required = false;
		this.TemperatureTextBox.Size = new System.Drawing.Size(32, 20);
		this.TemperatureTextBox.TabIndex = 0;
		this.TemperatureTextBox.Text = "59";
		this.TemperatureTextBox.ToolTip = "";
		this.TemperatureTextBox.Value = 59;
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label7.Location = new System.Drawing.Point(192, 25);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(70, 13);
		this.label7.TabIndex = 7;
		this.label7.Text = "Temperature:";
		this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.CloseButton.Location = new System.Drawing.Point(428, 405);
		this.CloseButton.Name = "CloseButton";
		this.CloseButton.Size = new System.Drawing.Size(75, 23);
		this.CloseButton.TabIndex = 4;
		this.CloseButton.Text = "Close";
		this.CloseButton.UseVisualStyleBackColor = true;
		this.groupBox2.Controls.Add(this.RecommendedTwistLabel);
		this.groupBox2.Controls.Add(this.ImpactGroup);
		this.groupBox2.Controls.Add(this.BulletStabilityLabel);
		this.groupBox2.Controls.Add(this.ArrowPictureBox);
		this.groupBox2.Controls.Add(this.label25);
		this.groupBox2.Controls.Add(this.label24);
		this.groupBox2.Controls.Add(this.label23);
		this.groupBox2.Controls.Add(this.label22);
		this.groupBox2.Controls.Add(this.label21);
		this.groupBox2.Controls.Add(this.label20);
		this.groupBox2.Controls.Add(this.label19);
		this.groupBox2.Controls.Add(this.label18);
		this.groupBox2.Controls.Add(this.label17);
		this.groupBox2.Controls.Add(this.label16);
		this.groupBox2.Controls.Add(this.label15);
		this.groupBox2.Controls.Add(this.label14);
		this.groupBox2.Controls.Add(this.StabilityPictureBox);
		this.groupBox2.Controls.Add(this.StabilityFactorLabel);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(12, 195);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(899, 185);
		this.groupBox2.TabIndex = 3;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Stability Analysis";
		this.RecommendedTwistLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.RecommendedTwistLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RecommendedTwistLabel.Location = new System.Drawing.Point(643, 47);
		this.RecommendedTwistLabel.Name = "RecommendedTwistLabel";
		this.RecommendedTwistLabel.Size = new System.Drawing.Size(246, 20);
		this.RecommendedTwistLabel.TabIndex = 24;
		this.RecommendedTwistLabel.Text = "Recommended Twist: 1:20.0 cm";
		this.RecommendedTwistLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ImpactGroup.Controls.Add(label2);
		this.ImpactGroup.Controls.Add(this.DegradationLabel);
		this.ImpactGroup.Controls.Add(label);
		this.ImpactGroup.Controls.Add(label3);
		this.ImpactGroup.Controls.Add(this.BulletBCLabel);
		this.ImpactGroup.Controls.Add(this.CalculatedBCLabel);
		this.ImpactGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ImpactGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.ImpactGroup.Location = new System.Drawing.Point(666, 77);
		this.ImpactGroup.Name = "ImpactGroup";
		this.ImpactGroup.Size = new System.Drawing.Size(223, 94);
		this.ImpactGroup.TabIndex = 23;
		this.ImpactGroup.TabStop = false;
		this.ImpactGroup.Text = "Impact on BC";
		this.DegradationLabel.AutoSize = true;
		this.DegradationLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DegradationLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.DegradationLabel.Location = new System.Drawing.Point(107, 71);
		this.DegradationLabel.Name = "DegradationLabel";
		this.DegradationLabel.Size = new System.Drawing.Size(76, 13);
		this.DegradationLabel.TabIndex = 22;
		this.DegradationLabel.Text = "Degradation %";
		this.BulletBCLabel.AutoSize = true;
		this.BulletBCLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletBCLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletBCLabel.Location = new System.Drawing.Point(107, 25);
		this.BulletBCLabel.Name = "BulletBCLabel";
		this.BulletBCLabel.Size = new System.Drawing.Size(50, 13);
		this.BulletBCLabel.TabIndex = 18;
		this.BulletBCLabel.Text = "Bullet BC";
		this.CalculatedBCLabel.AutoSize = true;
		this.CalculatedBCLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CalculatedBCLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CalculatedBCLabel.Location = new System.Drawing.Point(107, 48);
		this.CalculatedBCLabel.Name = "CalculatedBCLabel";
		this.CalculatedBCLabel.Size = new System.Drawing.Size(74, 13);
		this.CalculatedBCLabel.TabIndex = 20;
		this.CalculatedBCLabel.Text = "Calculated BC";
		this.BulletStabilityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletStabilityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletStabilityLabel.Location = new System.Drawing.Point(643, 25);
		this.BulletStabilityLabel.Name = "BulletStabilityLabel";
		this.BulletStabilityLabel.Size = new System.Drawing.Size(246, 20);
		this.BulletStabilityLabel.TabIndex = 16;
		this.BulletStabilityLabel.Text = "This bullet is marginally stable";
		this.BulletStabilityLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ArrowPictureBox.Location = new System.Drawing.Point(222, 20);
		this.ArrowPictureBox.Name = "ArrowPictureBox";
		this.ArrowPictureBox.Size = new System.Drawing.Size(20, 30);
		this.ArrowPictureBox.TabIndex = 15;
		this.ArrowPictureBox.TabStop = false;
		this.label25.AutoSize = true;
		this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label25.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label25.Location = new System.Drawing.Point(12, 100);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(126, 13);
		this.label25.TabIndex = 14;
		this.label25.Text = "Greater than 1.5 = Stable";
		this.label24.AutoSize = true;
		this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label24.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label24.Location = new System.Drawing.Point(12, 77);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(138, 13);
		this.label24.TabIndex = 13;
		this.label24.Text = "1.0 - 1.5 = Marginally Stable";
		this.label23.AutoSize = true;
		this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label23.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label23.Location = new System.Drawing.Point(12, 54);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(125, 13);
		this.label23.TabIndex = 12;
		this.label23.Text = "Less than 1.0 = Unstable";
		this.label22.AutoSize = true;
		this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label22.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label22.Location = new System.Drawing.Point(618, 100);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(25, 13);
		this.label22.TabIndex = 11;
		this.label22.Text = "4.0";
		this.label21.AutoSize = true;
		this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label21.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label21.Location = new System.Drawing.Point(568, 100);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(25, 13);
		this.label21.TabIndex = 10;
		this.label21.Text = "3.5";
		this.label20.AutoSize = true;
		this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label20.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label20.Location = new System.Drawing.Point(518, 100);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(25, 13);
		this.label20.TabIndex = 9;
		this.label20.Text = "3.0";
		this.label19.AutoSize = true;
		this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label19.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label19.Location = new System.Drawing.Point(468, 100);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(25, 13);
		this.label19.TabIndex = 8;
		this.label19.Text = "2.5";
		this.label18.AutoSize = true;
		this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label18.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label18.Location = new System.Drawing.Point(418, 100);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(25, 13);
		this.label18.TabIndex = 7;
		this.label18.Text = "2.0";
		this.label17.AutoSize = true;
		this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label17.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label17.Location = new System.Drawing.Point(368, 100);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(25, 13);
		this.label17.TabIndex = 6;
		this.label17.Text = "1.5";
		this.label16.AutoSize = true;
		this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label16.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label16.Location = new System.Drawing.Point(318, 100);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(25, 13);
		this.label16.TabIndex = 5;
		this.label16.Text = "1.0";
		this.label15.AutoSize = true;
		this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label15.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label15.Location = new System.Drawing.Point(268, 100);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(25, 13);
		this.label15.TabIndex = 4;
		this.label15.Text = "0.5";
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label14.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label14.Location = new System.Drawing.Point(225, 100);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(14, 13);
		this.label14.TabIndex = 3;
		this.label14.Text = "0";
		this.StabilityPictureBox.Location = new System.Drawing.Point(232, 50);
		this.StabilityPictureBox.Name = "StabilityPictureBox";
		this.StabilityPictureBox.Size = new System.Drawing.Size(400, 46);
		this.StabilityPictureBox.TabIndex = 2;
		this.StabilityPictureBox.TabStop = false;
		this.StabilityFactorLabel.AutoSize = true;
		this.StabilityFactorLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.StabilityFactorLabel.Location = new System.Drawing.Point(6, 25);
		this.StabilityFactorLabel.Name = "StabilityFactorLabel";
		this.StabilityFactorLabel.Size = new System.Drawing.Size(156, 16);
		this.StabilityFactorLabel.TabIndex = 1;
		this.StabilityFactorLabel.Text = "Stability Factor = 0.00";
		base.CancelButton = this.CloseButton;
		base.ClientSize = new System.Drawing.Size(902, 418);
		base.ControlBox = false;
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.CloseButton);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.FirearmGroup);
		base.Controls.Add(this.BulletGroup);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Name = "cStabilityForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Bullet Stability Calculator";
		this.BulletGroup.ResumeLayout(false);
		this.BulletGroup.PerformLayout();
		this.FirearmGroup.ResumeLayout(false);
		this.FirearmGroup.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.ImpactGroup.ResumeLayout(false);
		this.ImpactGroup.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.ArrowPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.StabilityPictureBox).EndInit();
		base.ResumeLayout(false);
	}
}
