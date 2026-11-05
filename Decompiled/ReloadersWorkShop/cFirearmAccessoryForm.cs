using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cFirearmAccessoryForm : Form
{
	private const string cm_strTypeToolTip = "The general type of this part or accessory.";

	private const string cm_strManufacturerToolTip = "Select the manufacturer of this part or accessory.";

	private const string cm_strPartNumberToolTip = "Enter the manufacturer's part number for this part or accessory.";

	private const string cm_strSerialNumberToolTip = "Enter this part or accessory's serial number, if any.";

	private const string cm_strDescriptionToolTip = "Enter a description of this part or accessory.";

	private const string cm_strNotesToolTip = "Enter any notes you might have for this part or accessory.";

	private const string cm_strSourceToolTip = "Enter where you obtained this part or accessory.";

	private const string cm_strPriceToolTip = "Enter what you paid for this part or accessory.";

	private const string cm_strPurchaseDateToolTip = "Enter the date when you obtained this part or accessory.";

	private const string cm_strMagnifierPowerToolTip = "Enter this Magnifier's magnification, leaving off the trailing 'x'. Example: 6, 3-9, 6-24, etc.";

	private const string cm_strMagnifierEyeReliefToolTip = "Enter this Magnifier's eye relief distance.";

	private const string cm_strMagnifierFoVToolTip = "Enter this Magnifier's Field of View in Degrees.";

	private const string cm_strScopePowerToolTip = "Enter this scope's power, leaving off the trailing 'x'. Example: 6, 3-9, 6-24, etc.";

	private const string cm_strScopeObjectiveToolTip = "Enter this scope's Objective in millimeters.";

	private const string cm_strScopeTubeSizeToolTip = "Enter this scope's tube diameter.";

	private const string cm_strScopeTubeToolTip = "Select this scope's tube diameter measurement.";

	private const string cm_strScopeClickToolTip = "Enter this scope's turret click increment.";

	private const string cm_strScopeTypeToolTip = "Select this scope's turret type.";

	private const string cm_strScopeBatteryToolTip = "Enter the battery information for this scope.  (2x2032, CR200, etc...)";

	private const string cm_strScopeEyeReliefToolTip = "Enter this Scope's eye relief distance.";

	private const string cm_strRedDotMOAToolTip = "Enter the MOA of this sight's dot.";

	private const string cm_strRedDotCowitnessHeightToolTip = "Enter the height at which this sight will line up with iron sights.";

	private const string cm_strRedDotTubeDiameterToolTip = "Enter this sight's tube diameter.";

	private const string cm_strRedDotBatteryToolTip = "Enter the battery information for this sight.  (2x2032, CR200, etc...)";

	private const string cm_strLightLumensToolTip = "Enter the lumen value for this light.";

	private const string cm_strLightBatteryToolTip = "Enter the battery information for this light.  (2x2032, CR200, etc...)";

	private const string cm_strOKButtonToolTip = "Click to add or update this part or accessory with the above data.";

	private const string cm_strCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private const string cm_strCloseButtonToolTip = "Click to close this dialog and return to the main window.";

	private bool m_fAdd;

	private bool m_fViewOnly;

	private bool m_fChanged;

	private bool m_fInitialized;

	private bool m_fPopulating;

	private bool m_fUserTax;

	private cDataFiles m_DataFiles;

	private cGear m_Gear;

	private ToolTip m_TypeToolTip = new ToolTip();

	private ToolTip m_ManufacturerToolTip = new ToolTip();

	private ToolTip m_SourceToolTip = new ToolTip();

	private ToolTip m_PurchaseDateToolTip = new ToolTip();

	private ToolTip m_ScopeTubeToolTip = new ToolTip();

	private ToolTip m_ScopeTypeToolTip = new ToolTip();

	private ToolTip m_OKButtonToolTip = new ToolTip();

	private ToolTip m_CancelButtonToolTip = new ToolTip();

	private IContainer components;

	private GroupBox GeneralGroupBox;

	private ComboBox TypeCombo;

	private Label label1;

	private ComboBox ManufacturerCombo;

	private Label label2;

	private Label label3;

	private Label label4;

	private Label label5;

	private GroupBox AcquisitionGroupBox;

	private cDoubleValueTextBox PriceTextBox;

	private DateTimePicker PurchaseDatePicker;

	private Label PriceLabel;

	private Label label9;

	private Label label10;

	private cTextBox DescriptionTextBox;

	private cTextBox SerialNumberTextBox;

	private cTextBox PartNumberTextBox;

	private GroupBox ScopeDetailsGroupBox;

	private Label label11;

	private ComboBox ScopeTubeSizeCombo;

	private Label label7;

	private Label label6;

	private Label label13;

	private cTextBox ScopeObjectiveTextBox;

	private Label label12;

	private cTextBox ScopePowerTextBox;

	private ComboBox ScopeTurretTypeCombo;

	private cDoubleValueTextBox ScopeClickTextBox;

	private GroupBox RedDotDetailsGroupBox;

	private Label RedDotTubeDiameterMeasurementLabel;

	private cDoubleValueTextBox RedDotTubeDiameterTextBox;

	private Label label8;

	private cDoubleValueTextBox RedDotCowitnessTextBox;

	private cDoubleValueTextBox RedDotMOATextBox;

	private Label label14;

	private cTextBox RedDotBatteryTextBox;

	private Label label17;

	private Label label19;

	private ComboBox SourceCombo;

	private Label TotalLabel;

	private Label label21;

	private cDoubleValueTextBox ShippingTextBox;

	private Label ShippingLabel;

	private cDoubleValueTextBox TaxTextBox;

	private Label TaxLabel;

	private Label RedDotCowitnessMeasurementLabel;

	private cTextBox NotesTextBox;

	private GroupBox NotesGroup;

	private cOKButton OKButton;

	private cCancelButton FormCancelButton;

	private Label label24;

	private cTextBox MagnifierPowerTextBox;

	private Label label23;

	private Label label22;

	private GroupBox MagnifierDetailsGroupBox;

	private Label label20;

	private Label MagnifierEyeReliefMeasurementLabel;

	private cDoubleValueTextBox MagnifierFoVTextBox;

	private Label label15;

	private cDoubleValueTextBox MagnifierEyeReliefTextBox;

	private cTextBox ScopeBatteryTextBox;

	private Label label16;

	private Label ScopeEyeReliefMeasurementLabel;

	private cDoubleValueTextBox ScopeEyeReliefTextBox;

	private Label label26;

	private Label label29;

	private cDoubleValueTextBox cDoubleValueTextBox1;

	private Label label28;

	private Label label27;

	private GroupBox LightDetailsGroupBox;

	private cTextBox LightBatteryTextBox;

	private Label label32;

	private Label label38;

	private cIntegerValueTextBox LightLumensTextBox;

	private cIntegerValueTextBox ScopeTubeSizeTextBox;

	public cGear Gear => m_Gear;

	public cFirearmAccessoryForm(cGear Gear, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		if (Gear == null)
		{
			m_Gear = CreateGearObject(cGear.eGearTypes.Misc);
		}
		else
		{
			switch (Gear.GearType)
			{
			case cGear.eGearTypes.Scope:
				m_Gear = new cScope(Gear as cScope);
				break;
			case cGear.eGearTypes.Light:
				m_Gear = new cLight(Gear as cLight);
				break;
			case cGear.eGearTypes.RedDot:
				m_Gear = new cRedDot(Gear as cRedDot);
				break;
			case cGear.eGearTypes.Magnifier:
				m_Gear = new cMagnifier(Gear as cMagnifier);
				break;
			default:
				m_Gear = new cGear(Gear);
				break;
			}
		}
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, FormCancelButton.Location.Y + FormCancelButton.Height + 20);
		if (!m_fViewOnly)
		{
			TypeCombo.SelectedIndexChanged += OnTypeChanged;
			ManufacturerCombo.SelectedIndexChanged += OnManufacturerChanged;
			PartNumberTextBox.TextChanged += OnPartNumberChanged;
			SerialNumberTextBox.TextChanged += OnSerialNumberChanged;
			DescriptionTextBox.TextChanged += OnDescriptionChanged;
			NotesTextBox.TextChanged += OnNotesChanged;
			SourceCombo.TextChanged += OnSourceChanged;
			PurchaseDatePicker.ValueChanged += OnPurchaseDateChanged;
			PriceTextBox.TextChanged += OnPriceChanged;
			TaxTextBox.TextChanged += OnTaxChanged;
			ShippingTextBox.TextChanged += OnShippingChanged;
			LightBatteryTextBox.TextChanged += OnLightBatteryChanged;
			LightLumensTextBox.TextChanged += OnLightLumensChanged;
			MagnifierPowerTextBox.TextChanged += OnMagnifierPowerChanged;
			MagnifierEyeReliefTextBox.TextChanged += OnMagnifierEyeReliefChanged;
			MagnifierFoVTextBox.TextChanged += OnMagnifierFoVChanged;
			ScopePowerTextBox.TextChanged += OnScopePowerChanged;
			ScopeObjectiveTextBox.TextChanged += OnScopeObjectiveChanged;
			ScopeTubeSizeTextBox.TextChanged += OnScopeTubeSizeChanged;
			ScopeTubeSizeCombo.SelectedIndexChanged += OnScopeTubeSizeChanged;
			ScopeClickTextBox.TextChanged += OnScopeClickChanged;
			ScopeTurretTypeCombo.SelectedIndexChanged += OnScopeTurretTypeChanged;
			ScopeBatteryTextBox.TextChanged += OnScopeBatteryChanged;
			ScopeEyeReliefTextBox.TextChanged += OnScopeEyeReliefChanged;
			RedDotMOATextBox.TextChanged += OnRedDotMOAChanged;
			RedDotCowitnessTextBox.TextChanged += OnRedDotCowitnessChanged;
			RedDotTubeDiameterTextBox.TextChanged += OnRedDotTubeSizeChanged;
			RedDotBatteryTextBox.TextChanged += OnRedDotBatteryChanged;
		}
		else
		{
			PartNumberTextBox.ReadOnly = true;
			SerialNumberTextBox.ReadOnly = true;
			DescriptionTextBox.ReadOnly = true;
			NotesTextBox.ReadOnly = true;
			SourceCombo.Enabled = false;
			PurchaseDatePicker.Enabled = false;
			PriceTextBox.ReadOnly = true;
			LightBatteryTextBox.ReadOnly = true;
			LightLumensTextBox.ReadOnly = true;
			MagnifierPowerTextBox.ReadOnly = true;
			MagnifierEyeReliefTextBox.ReadOnly = true;
			MagnifierFoVTextBox.ReadOnly = true;
			RedDotMOATextBox.ReadOnly = true;
			RedDotCowitnessTextBox.ReadOnly = true;
			RedDotTubeDiameterTextBox.ReadOnly = true;
			RedDotBatteryTextBox.ReadOnly = true;
			ScopePowerTextBox.ReadOnly = true;
			ScopeObjectiveTextBox.ReadOnly = true;
			ScopeClickTextBox.ReadOnly = true;
		}
		string text = "Add Firearm Part or Accessory";
		if (m_fViewOnly)
		{
			text = text.Replace("Add", "View");
			OKButton.Visible = false;
			FormCancelButton.Text = "Close";
			FormCancelButton.Location = new Point(ClientRectangle.Width / 2 - FormCancelButton.Width / 2, FormCancelButton.Location.Y);
			m_fAdd = false;
		}
		else if (Gear != null)
		{
			text = text.Replace("Add", "Edit");
			OKButton.Text = "Update";
			m_fAdd = false;
		}
		else
		{
			OKButton.Text = "Add";
			m_fAdd = true;
		}
		Text = text;
		SetStaticToolTips();
		SetInputParameters();
		PopulateTypeCombo();
		PopulateSourceCombo();
		PopulateGearData();
		SetDialogFormat();
		m_fInitialized = true;
		UpdateButtons();
	}

	public cGear CreateGearObject(cGear.eGearTypes eType)
	{
		return eType switch
		{
			cGear.eGearTypes.Light => new cLight(), 
			cGear.eGearTypes.Magnifier => new cMagnifier(), 
			cGear.eGearTypes.RedDot => new cRedDot(), 
			cGear.eGearTypes.Scope => new cScope(), 
			_ => new cGear(eType), 
		};
	}

	public void OnDescriptionChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Gear.Description = DescriptionTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnLightBatteryChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cLight).Battery = LightBatteryTextBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnLightLumensChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cLight).Lumens = LightLumensTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnMagnifierFoVChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cMagnifier).FoV = MagnifierFoVTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnMagnifierPowerChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cMagnifier).Magnification = MagnifierPowerTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnMagnifierEyeReliefChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cMagnifier).EyeRelief = MagnifierEyeReliefTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnManufacturerChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Gear.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnNotesChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Gear.Notes = NotesTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnPartNumberChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Gear.PartNumber = PartNumberTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnPriceChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Gear.PurchasePrice = PriceTextBox.Value;
			if (m_DataFiles.Preferences.TaxRate != 0.0 && !m_fUserTax)
			{
				m_Gear.Tax = Math.Round(m_Gear.PurchasePrice * (m_DataFiles.Preferences.TaxRate / 100.0), 2);
				TaxTextBox.Value = m_Gear.Tax;
			}
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnPurchaseDateChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			try
			{
				m_Gear.PurchaseDate = PurchaseDatePicker.Value;
			}
			catch
			{
				m_Gear.PurchaseDate = DateTime.Today;
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnRedDotBatteryChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cRedDot).Battery = RedDotBatteryTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnRedDotCowitnessChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cRedDot).CowitnessHeight = RedDotCowitnessTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnRedDotMOAChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cRedDot).DotMOA = RedDotMOATextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnRedDotTubeSizeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cRedDot).TubeDiameter = RedDotTubeDiameterTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnScopeBatteryChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cScope).Battery = ScopeBatteryTextBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnScopeClickChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cScope).TurretClick = ScopeClickTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnScopeEyeReliefChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cScope).EyeRelief = cDataFiles.MetricToStandard(ScopeEyeReliefTextBox.Value, cDataFiles.eDataType.Firearm);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnScopeObjectiveChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cScope).Objective = ScopeObjectiveTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnScopePowerChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cScope).Power = ScopePowerTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnScopeTubeSizeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			int result = 1;
			int.TryParse(ScopeTubeSizeTextBox.Text, out result);
			(m_Gear as cScope).TubeSize = result;
			(m_Gear as cScope).TubeMeasurement = (cScope.eTubeMeasurements)ScopeTubeSizeCombo.SelectedIndex;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnScopeTurretTypeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			(m_Gear as cScope).TurretType = (cFirearm.eTurretType)ScopeTurretTypeCombo.SelectedIndex;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnSerialNumberChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Gear.SerialNumber = SerialNumberTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnShippingChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Gear.Shipping = ShippingTextBox.Value;
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnSourceChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Gear.Source = SourceCombo.Text;
			if (string.IsNullOrEmpty(m_Gear.Source))
			{
				m_Gear.PurchasePrice = 0.0;
				m_Gear.Tax = 0.0;
				m_Gear.Shipping = 0.0;
				PopulateGearData();
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnTaxChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Gear.Tax = TaxTextBox.Value;
			m_fUserTax = true;
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void OnTypeChanged(object sender, EventArgs args)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Gear = CreateGearObject(cGear.GearTypeFromString(TypeCombo.SelectedItem.ToString()));
			PopulateManufacturerCombo();
			SetDialogFormat();
			PopulateGearData();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	public void PopulateGearData()
	{
		m_fPopulating = true;
		TypeCombo.SelectedItem = cGear.GearTypeString(m_Gear.GearType);
		if (TypeCombo.SelectedIndex < 0 && TypeCombo.Items.Count > 0)
		{
			TypeCombo.SelectedIndex = 0;
			m_Gear.GearType = cGear.GearTypeFromString(TypeCombo.Text);
		}
		ManufacturerCombo.SelectedItem = m_Gear.Manufacturer;
		if (ManufacturerCombo.SelectedIndex < 0 && ManufacturerCombo.Items.Count > 0)
		{
			ManufacturerCombo.SelectedIndex = 0;
			m_Gear.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
		}
		PartNumberTextBox.Value = m_Gear.PartNumber;
		SerialNumberTextBox.Value = m_Gear.SerialNumber;
		DescriptionTextBox.Value = m_Gear.Description;
		NotesTextBox.Value = m_Gear.Notes;
		SourceCombo.Text = m_Gear.Source;
		try
		{
			PurchaseDatePicker.Value = m_Gear.PurchaseDate;
		}
		catch
		{
			PurchaseDatePicker.Value = DateTime.Today;
			m_Gear.PurchaseDate = PurchaseDatePicker.Value;
			m_fChanged = true;
		}
		PriceTextBox.Value = m_Gear.PurchasePrice;
		TaxTextBox.Value = m_Gear.Tax;
		ShippingTextBox.Value = m_Gear.Shipping;
		SetTotal();
		switch (m_Gear.GearType)
		{
		case cGear.eGearTypes.Scope:
			ScopePowerTextBox.Value = (m_Gear as cScope).Power;
			ScopeObjectiveTextBox.Value = (m_Gear as cScope).Objective;
			ScopeClickTextBox.Value = (m_Gear as cScope).TurretClick;
			ScopeBatteryTextBox.Value = (m_Gear as cScope).Battery;
			ScopeEyeReliefTextBox.Value = (m_Gear as cScope).EyeRelief;
			ScopeTubeSizeTextBox.Text = (m_Gear as cScope).TubeSize.ToString();
			if (m_fViewOnly)
			{
				ScopeTubeSizeCombo.Items.Clear();
				ScopeTubeSizeCombo.Items.Add(cScope.TubeMeasurementString((m_Gear as cScope).TubeMeasurement));
				ScopeTubeSizeCombo.SelectedIndex = 0;
			}
			else
			{
				ScopeTubeSizeCombo.SelectedIndex = (int)(m_Gear as cScope).TubeMeasurement;
				if (ScopeTubeSizeCombo.SelectedIndex < 0 && ScopeTubeSizeCombo.Items.Count > 0)
				{
					ScopeTubeSizeCombo.SelectedIndex = 0;
					(m_Gear as cScope).TubeMeasurement = (cScope.eTubeMeasurements)ScopeTubeSizeCombo.SelectedIndex;
				}
			}
			if (m_fViewOnly)
			{
				ScopeTurretTypeCombo.Items.Clear();
				ScopeTurretTypeCombo.Items.Add(cFirearm.TurretTypeString((m_Gear as cScope).TurretType));
				ScopeTurretTypeCombo.SelectedIndex = 0;
				break;
			}
			ScopeTurretTypeCombo.SelectedIndex = (int)(m_Gear as cScope).TurretType;
			if (ScopeTurretTypeCombo.SelectedIndex < 0 && ScopeTurretTypeCombo.Items.Count > 0)
			{
				ScopeTurretTypeCombo.SelectedIndex = 0;
				(m_Gear as cScope).TurretType = (cFirearm.eTurretType)ScopeTurretTypeCombo.SelectedIndex;
			}
			break;
		case cGear.eGearTypes.Light:
			LightLumensTextBox.Value = (m_Gear as cLight).Lumens;
			LightBatteryTextBox.Value = (m_Gear as cLight).Battery;
			break;
		case cGear.eGearTypes.Magnifier:
			MagnifierPowerTextBox.Value = (m_Gear as cMagnifier).Magnification;
			MagnifierEyeReliefTextBox.Value = (m_Gear as cMagnifier).EyeRelief;
			MagnifierFoVTextBox.Value = (m_Gear as cMagnifier).FoV;
			break;
		case cGear.eGearTypes.RedDot:
			RedDotMOATextBox.Value = (m_Gear as cRedDot).DotMOA;
			RedDotCowitnessTextBox.Value = (m_Gear as cRedDot).CowitnessHeight;
			RedDotTubeDiameterTextBox.Value = (m_Gear as cRedDot).TubeDiameter;
			RedDotBatteryTextBox.Value = (m_Gear as cRedDot).Battery;
			break;
		}
		m_fPopulating = false;
	}

	public void PopulateManufacturerCombo()
	{
		m_fPopulating = true;
		ManufacturerCombo.Items.Clear();
		if (m_fViewOnly)
		{
			ManufacturerCombo.Items.Add(m_Gear.Manufacturer);
			ManufacturerCombo.SelectedIndex = 0;
		}
		else
		{
			foreach (cManufacturer manufacturer in m_DataFiles.ManufacturerList)
			{
				if (manufacturer.HasGear(m_Gear.GearType))
				{
					ManufacturerCombo.Items.Add(manufacturer);
				}
			}
			ManufacturerCombo.SelectedItem = m_Gear.Manufacturer;
			if (ManufacturerCombo.SelectedIndex < 0 && ManufacturerCombo.Items.Count > 0)
			{
				ManufacturerCombo.SelectedIndex = 0;
				m_Gear.Manufacturer = (cManufacturer)ManufacturerCombo.SelectedItem;
			}
		}
		m_fPopulating = false;
	}

	public void PopulateSourceCombo()
	{
		m_fPopulating = true;
		SourceCombo.Items.Clear();
		foreach (cGear gear in m_DataFiles.GearList)
		{
			if (!string.IsNullOrEmpty(gear.Source) && SourceCombo.FindStringExact(gear.Source) < 0)
			{
				SourceCombo.Items.Add(gear.Source);
			}
		}
		m_fPopulating = false;
	}

	public void PopulateTypeCombo()
	{
		m_fPopulating = true;
		TypeCombo.Items.Clear();
		if (m_fViewOnly || !m_fAdd)
		{
			TypeCombo.Items.Add(cGear.GearTypeString(m_Gear.GearType));
			TypeCombo.SelectedIndex = 0;
		}
		else
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			bool flag9 = false;
			bool flag10 = false;
			bool flag11 = false;
			bool flag12 = false;
			foreach (cManufacturer manufacturer in m_DataFiles.ManufacturerList)
			{
				flag = ((!flag) ? manufacturer.Scopes : flag);
				flag2 = ((!flag2) ? manufacturer.Lasers : flag2);
				flag3 = ((!flag3) ? manufacturer.RedDots : flag3);
				flag4 = ((!flag4) ? manufacturer.Magnifiers : flag4);
				flag5 = ((!flag5) ? manufacturer.Lights : flag5);
				flag6 = ((!flag6) ? manufacturer.Triggers : flag6);
				flag7 = ((!flag7) ? manufacturer.Furniture : flag7);
				flag8 = ((!flag8) ? manufacturer.Bipods : flag8);
				flag9 = ((!flag9) ? manufacturer.Magazines : flag9);
				flag10 = ((!flag10) ? manufacturer.Suppressors : flag10);
				flag11 = ((!flag11) ? manufacturer.Parts : flag11);
				flag12 = ((!flag12) ? manufacturer.Misc : flag12);
			}
			if (flag)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Scope));
			}
			if (flag2)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Laser));
			}
			if (flag3)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.RedDot));
			}
			if (flag4)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Magnifier));
			}
			if (flag5)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Light));
			}
			if (flag6)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Trigger));
			}
			if (flag7)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Furniture));
			}
			if (flag8)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Bipod));
			}
			if (flag9)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Magazine));
			}
			if (flag10)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Suppressor));
			}
			if (flag11)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Parts));
			}
			if (flag12)
			{
				TypeCombo.Items.Add(cGear.GearTypeString(cGear.eGearTypes.Misc));
			}
			TypeCombo.SelectedItem = cGear.GearTypeString(m_Gear.GearType);
			if (TypeCombo.SelectedIndex < 0 && TypeCombo.Items.Count > 0)
			{
				TypeCombo.SelectedIndex = 0;
				if (m_Gear.GearType != cGear.GearTypeFromString(TypeCombo.Text))
				{
					m_Gear = CreateGearObject(cGear.GearTypeFromString(TypeCombo.Text));
				}
			}
		}
		m_fPopulating = false;
		PopulateManufacturerCombo();
		PopulateGearData();
	}

	public void SetDialogFormat()
	{
		ScopeDetailsGroupBox.Visible = m_Gear.GearType == cGear.eGearTypes.Scope;
		RedDotDetailsGroupBox.Visible = m_Gear.GearType == cGear.eGearTypes.RedDot;
		MagnifierDetailsGroupBox.Visible = m_Gear.GearType == cGear.eGearTypes.Magnifier;
		LightDetailsGroupBox.Visible = m_Gear.GearType == cGear.eGearTypes.Light;
		GroupBox groupBox = null;
		switch (m_Gear.GearType)
		{
		case cGear.eGearTypes.Scope:
			groupBox = ScopeDetailsGroupBox;
			break;
		case cGear.eGearTypes.RedDot:
			groupBox = RedDotDetailsGroupBox;
			break;
		case cGear.eGearTypes.Light:
			groupBox = LightDetailsGroupBox;
			break;
		case cGear.eGearTypes.Magnifier:
			groupBox = MagnifierDetailsGroupBox;
			break;
		}
		if (groupBox != null)
		{
			groupBox.Location = new Point(12, GeneralGroupBox.Location.Y + GeneralGroupBox.Height + 6);
			AcquisitionGroupBox.Location = new Point(12, groupBox.Location.Y + groupBox.Height + 6);
		}
		else
		{
			AcquisitionGroupBox.Location = new Point(12, GeneralGroupBox.Location.Y + GeneralGroupBox.Height + 6);
		}
		NotesGroup.Location = new Point(12, AcquisitionGroupBox.Location.Y + AcquisitionGroupBox.Height + 6);
		OKButton.Location = new Point(OKButton.Location.X, NotesGroup.Location.Y + NotesGroup.Size.Height + 10);
		FormCancelButton.Location = new Point(FormCancelButton.Location.X, NotesGroup.Location.Y + NotesGroup.Size.Height + 10);
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, FormCancelButton.Location.Y + FormCancelButton.Height + 20);
	}

	public void SetInputParameters()
	{
		PartNumberTextBox.Required = true;
		PartNumberTextBox.MaxLength = 35;
		SerialNumberTextBox.Required = false;
		SerialNumberTextBox.MaxLength = 35;
		DescriptionTextBox.Required = true;
		DescriptionTextBox.MaxLength = 60;
		NotesTextBox.MaxLength = 1000;
		SourceCombo.MaxLength = 35;
		LightBatteryTextBox.MaxLength = 30;
		LightLumensTextBox.MaxLength = 5;
		MagnifierPowerTextBox.MaxLength = 10;
		MagnifierPowerTextBox.ValidChars = "0123456789-.";
		MagnifierEyeReliefTextBox.NumDecimals = m_DataFiles.Preferences.FirearmDecimals;
		MagnifierEyeReliefTextBox.MaxLength = m_DataFiles.Preferences.FirearmDecimals + 3;
		MagnifierFoVTextBox.NumDecimals = m_DataFiles.Preferences.FirearmDecimals;
		MagnifierFoVTextBox.MaxLength = m_DataFiles.Preferences.FirearmDecimals + 4;
		ScopePowerTextBox.MaxLength = 10;
		ScopePowerTextBox.ValidChars = "0123456789-.";
		ScopeObjectiveTextBox.MaxLength = 3;
		ScopeObjectiveTextBox.ValidChars = "0123456789.";
		RedDotMOATextBox.NumDecimals = m_DataFiles.Preferences.FirearmDecimals;
		RedDotMOATextBox.MaxLength = RedDotMOATextBox.NumDecimals + 2;
		RedDotCowitnessTextBox.NumDecimals = m_DataFiles.Preferences.FirearmDecimals;
		RedDotCowitnessTextBox.MaxLength = RedDotCowitnessTextBox.NumDecimals + 2;
		RedDotCowitnessMeasurementLabel.Text = cDataFiles.MetricString(cDataFiles.eDataType.Firearm);
		RedDotTubeDiameterTextBox.NumDecimals = m_DataFiles.Preferences.FirearmDecimals;
		RedDotTubeDiameterTextBox.MaxLength = RedDotTubeDiameterTextBox.NumDecimals + 3;
		RedDotTubeDiameterMeasurementLabel.Text = cDataFiles.MetricString(cDataFiles.eDataType.Firearm);
		RedDotBatteryTextBox.MaxLength = 30;
		cDataFiles.SetInputParameters(PriceTextBox, cDataFiles.eDataType.Cost);
		cDataFiles.SetInputParameters(TaxTextBox, cDataFiles.eDataType.Cost);
		cDataFiles.SetInputParameters(ShippingTextBox, cDataFiles.eDataType.Cost);
		PriceLabel.Text = $"Price ({m_DataFiles.Preferences.Currency}):";
		TaxLabel.Text = $"Tax ({m_DataFiles.Preferences.Currency}):";
		ShippingLabel.Text = $"Shipping ({m_DataFiles.Preferences.Currency}):";
		cDataFiles.SetInputParameters(PriceTextBox, cDataFiles.eDataType.Cost);
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			PartNumberTextBox.ToolTip = "Enter the manufacturer's part number for this part or accessory.";
			SerialNumberTextBox.ToolTip = "Enter this part or accessory's serial number, if any.";
			DescriptionTextBox.ToolTip = "Enter a description of this part or accessory.";
			NotesTextBox.ToolTip = "Enter any notes you might have for this part or accessory.";
			m_SourceToolTip.ShowAlways = true;
			m_SourceToolTip.RemoveAll();
			m_SourceToolTip.SetToolTip(SourceCombo, "Enter where you obtained this part or accessory.");
			PriceTextBox.ToolTip = "Enter what you paid for this part or accessory.";
			m_TypeToolTip.ShowAlways = true;
			m_TypeToolTip.RemoveAll();
			m_TypeToolTip.SetToolTip(TypeCombo, "The general type of this part or accessory.");
			m_ManufacturerToolTip.ShowAlways = true;
			m_ManufacturerToolTip.RemoveAll();
			m_ManufacturerToolTip.SetToolTip(ManufacturerCombo, "Select the manufacturer of this part or accessory.");
			m_PurchaseDateToolTip.ShowAlways = true;
			m_PurchaseDateToolTip.RemoveAll();
			m_PurchaseDateToolTip.SetToolTip(PurchaseDatePicker, "Enter the date when you obtained this part or accessory.");
			LightBatteryTextBox.ToolTip = "Enter the battery information for this light.  (2x2032, CR200, etc...)";
			LightLumensTextBox.ToolTip = "Enter the lumen value for this light.";
			MagnifierPowerTextBox.ToolTip = "Enter this Magnifier's magnification, leaving off the trailing 'x'. Example: 6, 3-9, 6-24, etc.";
			MagnifierEyeReliefTextBox.ToolTip = "Enter this Magnifier's eye relief distance.";
			MagnifierFoVTextBox.ToolTip = "Enter this Magnifier's Field of View in Degrees.";
			ScopePowerTextBox.ToolTip = "Enter this scope's power, leaving off the trailing 'x'. Example: 6, 3-9, 6-24, etc.";
			ScopeObjectiveTextBox.ToolTip = "Enter this scope's Objective in millimeters.";
			ScopeTubeSizeTextBox.ToolTip = "Enter this scope's tube diameter.";
			m_ScopeTubeToolTip.ShowAlways = true;
			m_ScopeTubeToolTip.RemoveAll();
			m_ScopeTubeToolTip.SetToolTip(ScopeTubeSizeCombo, "Select this scope's tube diameter measurement.");
			ScopeClickTextBox.ToolTip = "Enter this scope's turret click increment.";
			m_ScopeTypeToolTip.ShowAlways = true;
			m_ScopeTypeToolTip.RemoveAll();
			m_ScopeTypeToolTip.SetToolTip(ScopeTurretTypeCombo, "Select this scope's turret type.");
			ScopeBatteryTextBox.ToolTip = "Enter the battery information for this scope.  (2x2032, CR200, etc...)";
			ScopeEyeReliefTextBox.ToolTip = "Enter this Scope's eye relief distance.";
			RedDotMOATextBox.ToolTip = "Enter the MOA of this sight's dot.";
			RedDotCowitnessTextBox.ToolTip = "Enter the height at which this sight will line up with iron sights.";
			RedDotTubeDiameterTextBox.ToolTip = "Enter this sight's tube diameter.";
			RedDotBatteryTextBox.ToolTip = "Enter the battery information for this sight.  (2x2032, CR200, etc...)";
		}
	}

	private void SetTotal()
	{
		TotalLabel.Text = $"{m_Gear.PurchasePrice + m_Gear.Tax + m_Gear.Shipping:F2}";
	}

	public void UpdateButtons()
	{
		bool enabled = m_fChanged;
		string text = "The general type of this part or accessory.";
		if (m_fViewOnly || !m_fAdd)
		{
			text += "\n\nThe type may not be changed when editing or viewing accessories.";
		}
		m_TypeToolTip.SetToolTip(TypeCombo, text);
		if (TypeCombo.SelectedIndex < 0 || ManufacturerCombo.SelectedIndex < 0)
		{
			enabled = false;
		}
		if (!PartNumberTextBox.ValueOK)
		{
			enabled = false;
		}
		if (!DescriptionTextBox.ValueOK)
		{
			enabled = false;
		}
		PurchaseDatePicker.Enabled = !string.IsNullOrEmpty(SourceCombo.Text);
		PriceTextBox.ReadOnly = string.IsNullOrEmpty(SourceCombo.Text);
		TaxTextBox.ReadOnly = string.IsNullOrEmpty(SourceCombo.Text);
		ShippingTextBox.ReadOnly = string.IsNullOrEmpty(SourceCombo.Text);
		switch (m_Gear.GearType)
		{
		case cGear.eGearTypes.Light:
			if (!LightBatteryTextBox.ValueOK || !LightLumensTextBox.ValueOK)
			{
				enabled = false;
			}
			break;
		case cGear.eGearTypes.Magnifier:
			if (!MagnifierPowerTextBox.ValueOK || !MagnifierEyeReliefTextBox.ValueOK || !MagnifierFoVTextBox.ValueOK)
			{
				enabled = false;
			}
			break;
		case cGear.eGearTypes.Scope:
			if (!ScopePowerTextBox.ValueOK || !ScopeObjectiveTextBox.ValueOK || !ScopeClickTextBox.ValueOK)
			{
				enabled = false;
			}
			break;
		case cGear.eGearTypes.RedDot:
			if (!RedDotMOATextBox.ValueOK || !RedDotCowitnessTextBox.ValueOK || !RedDotTubeDiameterTextBox.ValueOK || !RedDotBatteryTextBox.ValueOK)
			{
				enabled = false;
			}
			break;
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
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.DescriptionTextBox = new CommonLib.Controls.cTextBox();
		this.SerialNumberTextBox = new CommonLib.Controls.cTextBox();
		this.PartNumberTextBox = new CommonLib.Controls.cTextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.ManufacturerCombo = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.TypeCombo = new System.Windows.Forms.ComboBox();
		this.label1 = new System.Windows.Forms.Label();
		this.AcquisitionGroupBox = new System.Windows.Forms.GroupBox();
		this.TotalLabel = new System.Windows.Forms.Label();
		this.label21 = new System.Windows.Forms.Label();
		this.ShippingTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.ShippingLabel = new System.Windows.Forms.Label();
		this.TaxTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.TaxLabel = new System.Windows.Forms.Label();
		this.SourceCombo = new System.Windows.Forms.ComboBox();
		this.PriceTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.PurchaseDatePicker = new System.Windows.Forms.DateTimePicker();
		this.PriceLabel = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.ScopeDetailsGroupBox = new System.Windows.Forms.GroupBox();
		this.ScopeTubeSizeTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.ScopeEyeReliefMeasurementLabel = new System.Windows.Forms.Label();
		this.ScopeEyeReliefTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.label26 = new System.Windows.Forms.Label();
		this.ScopeBatteryTextBox = new CommonLib.Controls.cTextBox();
		this.label16 = new System.Windows.Forms.Label();
		this.ScopeTurretTypeCombo = new System.Windows.Forms.ComboBox();
		this.ScopeClickTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.ScopeTubeSizeCombo = new System.Windows.Forms.ComboBox();
		this.label7 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.label13 = new System.Windows.Forms.Label();
		this.ScopeObjectiveTextBox = new CommonLib.Controls.cTextBox();
		this.label12 = new System.Windows.Forms.Label();
		this.ScopePowerTextBox = new CommonLib.Controls.cTextBox();
		this.label11 = new System.Windows.Forms.Label();
		this.RedDotDetailsGroupBox = new System.Windows.Forms.GroupBox();
		this.RedDotCowitnessMeasurementLabel = new System.Windows.Forms.Label();
		this.label29 = new System.Windows.Forms.Label();
		this.RedDotTubeDiameterMeasurementLabel = new System.Windows.Forms.Label();
		this.cDoubleValueTextBox1 = new CommonLib.Controls.cDoubleValueTextBox();
		this.RedDotTubeDiameterTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.label28 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.RedDotCowitnessTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.RedDotMOATextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.label14 = new System.Windows.Forms.Label();
		this.label27 = new System.Windows.Forms.Label();
		this.RedDotBatteryTextBox = new CommonLib.Controls.cTextBox();
		this.label17 = new System.Windows.Forms.Label();
		this.label19 = new System.Windows.Forms.Label();
		this.NotesTextBox = new CommonLib.Controls.cTextBox();
		this.NotesGroup = new System.Windows.Forms.GroupBox();
		this.OKButton = new CommonLib.Controls.cOKButton();
		this.FormCancelButton = new CommonLib.Controls.cCancelButton();
		this.label24 = new System.Windows.Forms.Label();
		this.MagnifierPowerTextBox = new CommonLib.Controls.cTextBox();
		this.label23 = new System.Windows.Forms.Label();
		this.label22 = new System.Windows.Forms.Label();
		this.MagnifierDetailsGroupBox = new System.Windows.Forms.GroupBox();
		this.label20 = new System.Windows.Forms.Label();
		this.MagnifierEyeReliefMeasurementLabel = new System.Windows.Forms.Label();
		this.MagnifierFoVTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.label15 = new System.Windows.Forms.Label();
		this.MagnifierEyeReliefTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.LightDetailsGroupBox = new System.Windows.Forms.GroupBox();
		this.LightLumensTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.LightBatteryTextBox = new CommonLib.Controls.cTextBox();
		this.label32 = new System.Windows.Forms.Label();
		this.label38 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		this.GeneralGroupBox.SuspendLayout();
		this.AcquisitionGroupBox.SuspendLayout();
		this.ScopeDetailsGroupBox.SuspendLayout();
		this.RedDotDetailsGroupBox.SuspendLayout();
		this.NotesGroup.SuspendLayout();
		this.MagnifierDetailsGroupBox.SuspendLayout();
		this.LightDetailsGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(153, 52);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label18";
		label.Size = new System.Drawing.Size(64, 13);
		label.TabIndex = 30;
		label.Text = "Turret Click:";
		this.GeneralGroupBox.Controls.Add(this.DescriptionTextBox);
		this.GeneralGroupBox.Controls.Add(this.SerialNumberTextBox);
		this.GeneralGroupBox.Controls.Add(this.PartNumberTextBox);
		this.GeneralGroupBox.Controls.Add(this.label5);
		this.GeneralGroupBox.Controls.Add(this.label4);
		this.GeneralGroupBox.Controls.Add(this.label3);
		this.GeneralGroupBox.Controls.Add(this.ManufacturerCombo);
		this.GeneralGroupBox.Controls.Add(this.label2);
		this.GeneralGroupBox.Controls.Add(this.TypeCombo);
		this.GeneralGroupBox.Controls.Add(this.label1);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(12, 12);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Size = new System.Drawing.Size(339, 170);
		this.GeneralGroupBox.TabIndex = 0;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.DescriptionTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.DescriptionTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DescriptionTextBox.Location = new System.Drawing.Point(107, 131);
		this.DescriptionTextBox.MaxLength = 35;
		this.DescriptionTextBox.Name = "DescriptionTextBox";
		this.DescriptionTextBox.Required = false;
		this.DescriptionTextBox.Size = new System.Drawing.Size(222, 20);
		this.DescriptionTextBox.TabIndex = 4;
		this.DescriptionTextBox.ToolTip = "";
		this.DescriptionTextBox.ValidChars = "";
		this.DescriptionTextBox.Value = "";
		this.SerialNumberTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.SerialNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SerialNumberTextBox.Location = new System.Drawing.Point(107, 105);
		this.SerialNumberTextBox.MaxLength = 35;
		this.SerialNumberTextBox.Name = "SerialNumberTextBox";
		this.SerialNumberTextBox.Required = false;
		this.SerialNumberTextBox.Size = new System.Drawing.Size(174, 20);
		this.SerialNumberTextBox.TabIndex = 3;
		this.SerialNumberTextBox.ToolTip = "";
		this.SerialNumberTextBox.ValidChars = "";
		this.SerialNumberTextBox.Value = "";
		this.PartNumberTextBox.BackColor = System.Drawing.Color.LightPink;
		this.PartNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PartNumberTextBox.Location = new System.Drawing.Point(107, 79);
		this.PartNumberTextBox.MaxLength = 35;
		this.PartNumberTextBox.Name = "PartNumberTextBox";
		this.PartNumberTextBox.Required = true;
		this.PartNumberTextBox.Size = new System.Drawing.Size(174, 20);
		this.PartNumberTextBox.TabIndex = 2;
		this.PartNumberTextBox.ToolTip = "";
		this.PartNumberTextBox.ValidChars = "";
		this.PartNumberTextBox.Value = "";
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label5.Location = new System.Drawing.Point(38, 134);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(63, 13);
		this.label5.TabIndex = 8;
		this.label5.Text = "Description:";
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label4.Location = new System.Drawing.Point(55, 108);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(46, 13);
		this.label4.TabIndex = 6;
		this.label4.Text = "Serial #:";
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(28, 82);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(73, 13);
		this.label3.TabIndex = 4;
		this.label3.Text = "Part #/Model:";
		this.ManufacturerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ManufacturerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ManufacturerCombo.FormattingEnabled = true;
		this.ManufacturerCombo.Location = new System.Drawing.Point(107, 51);
		this.ManufacturerCombo.Name = "ManufacturerCombo";
		this.ManufacturerCombo.Size = new System.Drawing.Size(174, 21);
		this.ManufacturerCombo.TabIndex = 1;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(28, 54);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(73, 13);
		this.label2.TabIndex = 2;
		this.label2.Text = "Manufacturer:";
		this.TypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.TypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TypeCombo.FormattingEnabled = true;
		this.TypeCombo.IntegralHeight = false;
		this.TypeCombo.Items.AddRange(new object[12]
		{
			"Bipod / Monopod", "Firearm Parts", "Furniture", "Laser", "Light", "Magazine", "Magnifier", "Other", "Red Dot", "Scope",
			"Suppressor", "Trigger"
		});
		this.TypeCombo.Location = new System.Drawing.Point(107, 24);
		this.TypeCombo.MaxDropDownItems = 12;
		this.TypeCombo.Name = "TypeCombo";
		this.TypeCombo.Size = new System.Drawing.Size(174, 21);
		this.TypeCombo.Sorted = true;
		this.TypeCombo.TabIndex = 0;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(15, 27);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(86, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "Accessory Type:";
		this.AcquisitionGroupBox.Controls.Add(this.TotalLabel);
		this.AcquisitionGroupBox.Controls.Add(this.label21);
		this.AcquisitionGroupBox.Controls.Add(this.ShippingTextBox);
		this.AcquisitionGroupBox.Controls.Add(this.ShippingLabel);
		this.AcquisitionGroupBox.Controls.Add(this.TaxTextBox);
		this.AcquisitionGroupBox.Controls.Add(this.TaxLabel);
		this.AcquisitionGroupBox.Controls.Add(this.SourceCombo);
		this.AcquisitionGroupBox.Controls.Add(this.PriceTextBox);
		this.AcquisitionGroupBox.Controls.Add(this.PurchaseDatePicker);
		this.AcquisitionGroupBox.Controls.Add(this.PriceLabel);
		this.AcquisitionGroupBox.Controls.Add(this.label9);
		this.AcquisitionGroupBox.Controls.Add(this.label10);
		this.AcquisitionGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AcquisitionGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.AcquisitionGroupBox.Location = new System.Drawing.Point(12, 188);
		this.AcquisitionGroupBox.Name = "AcquisitionGroupBox";
		this.AcquisitionGroupBox.Size = new System.Drawing.Size(339, 160);
		this.AcquisitionGroupBox.TabIndex = 2;
		this.AcquisitionGroupBox.TabStop = false;
		this.AcquisitionGroupBox.Text = "Acquisition Details";
		this.TotalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TotalLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TotalLabel.Location = new System.Drawing.Point(257, 130);
		this.TotalLabel.Name = "TotalLabel";
		this.TotalLabel.Size = new System.Drawing.Size(72, 20);
		this.TotalLabel.TabIndex = 11;
		this.TotalLabel.Text = "0.00";
		this.TotalLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label21.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label21.Location = new System.Drawing.Point(195, 132);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(56, 13);
		this.label21.TabIndex = 10;
		this.label21.Text = "Total:";
		this.label21.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.ShippingTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ShippingTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShippingTextBox.Location = new System.Drawing.Point(281, 102);
		this.ShippingTextBox.MaxValue = 0.0;
		this.ShippingTextBox.MinValue = 0.0;
		this.ShippingTextBox.Name = "ShippingTextBox";
		this.ShippingTextBox.NumDecimals = 0;
		this.ShippingTextBox.Size = new System.Drawing.Size(48, 20);
		this.ShippingTextBox.TabIndex = 4;
		this.ShippingTextBox.Text = "0";
		this.ShippingTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.ShippingTextBox.ToolTip = "";
		this.ShippingTextBox.Value = 0.0;
		this.ShippingTextBox.ZeroAllowed = true;
		this.ShippingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShippingLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShippingLabel.Location = new System.Drawing.Point(200, 105);
		this.ShippingLabel.Name = "ShippingLabel";
		this.ShippingLabel.Size = new System.Drawing.Size(75, 13);
		this.ShippingLabel.TabIndex = 9;
		this.ShippingLabel.Text = "Shipping ($):";
		this.ShippingLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.TaxTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TaxTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TaxTextBox.Location = new System.Drawing.Point(281, 76);
		this.TaxTextBox.MaxValue = 0.0;
		this.TaxTextBox.MinValue = 0.0;
		this.TaxTextBox.Name = "TaxTextBox";
		this.TaxTextBox.NumDecimals = 0;
		this.TaxTextBox.Size = new System.Drawing.Size(48, 20);
		this.TaxTextBox.TabIndex = 3;
		this.TaxTextBox.Text = "0";
		this.TaxTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TaxTextBox.ToolTip = "";
		this.TaxTextBox.Value = 0.0;
		this.TaxTextBox.ZeroAllowed = true;
		this.TaxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TaxLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TaxLabel.Location = new System.Drawing.Point(219, 79);
		this.TaxLabel.Name = "TaxLabel";
		this.TaxLabel.Size = new System.Drawing.Size(56, 13);
		this.TaxLabel.TabIndex = 7;
		this.TaxLabel.Text = "Tax ($):";
		this.TaxLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.SourceCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.SourceCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.SourceCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SourceCombo.FormattingEnabled = true;
		this.SourceCombo.Location = new System.Drawing.Point(107, 24);
		this.SourceCombo.Name = "SourceCombo";
		this.SourceCombo.Size = new System.Drawing.Size(222, 21);
		this.SourceCombo.TabIndex = 0;
		this.PriceTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.PriceTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PriceTextBox.Location = new System.Drawing.Point(281, 50);
		this.PriceTextBox.MaxValue = 0.0;
		this.PriceTextBox.MinValue = 0.0;
		this.PriceTextBox.Name = "PriceTextBox";
		this.PriceTextBox.NumDecimals = 0;
		this.PriceTextBox.Size = new System.Drawing.Size(48, 20);
		this.PriceTextBox.TabIndex = 2;
		this.PriceTextBox.Text = "0";
		this.PriceTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.PriceTextBox.ToolTip = "";
		this.PriceTextBox.Value = 0.0;
		this.PriceTextBox.ZeroAllowed = true;
		this.PurchaseDatePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PurchaseDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.PurchaseDatePicker.Location = new System.Drawing.Point(107, 50);
		this.PurchaseDatePicker.Name = "PurchaseDatePicker";
		this.PurchaseDatePicker.Size = new System.Drawing.Size(106, 20);
		this.PurchaseDatePicker.TabIndex = 1;
		this.PriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PriceLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PriceLabel.Location = new System.Drawing.Point(219, 53);
		this.PriceLabel.Name = "PriceLabel";
		this.PriceLabel.Size = new System.Drawing.Size(56, 13);
		this.PriceLabel.TabIndex = 4;
		this.PriceLabel.Text = "Price ($):";
		this.PriceLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label9.Location = new System.Drawing.Point(23, 53);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(81, 13);
		this.label9.TabIndex = 2;
		this.label9.Text = "Purchase Date:";
		this.label10.AutoSize = true;
		this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label10.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label10.Location = new System.Drawing.Point(23, 27);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(78, 13);
		this.label10.TabIndex = 0;
		this.label10.Text = "Acquired From:";
		this.ScopeDetailsGroupBox.Controls.Add(this.ScopeTubeSizeTextBox);
		this.ScopeDetailsGroupBox.Controls.Add(this.ScopeEyeReliefMeasurementLabel);
		this.ScopeDetailsGroupBox.Controls.Add(this.ScopeEyeReliefTextBox);
		this.ScopeDetailsGroupBox.Controls.Add(this.label26);
		this.ScopeDetailsGroupBox.Controls.Add(this.ScopeBatteryTextBox);
		this.ScopeDetailsGroupBox.Controls.Add(this.label16);
		this.ScopeDetailsGroupBox.Controls.Add(this.ScopeTurretTypeCombo);
		this.ScopeDetailsGroupBox.Controls.Add(this.ScopeClickTextBox);
		this.ScopeDetailsGroupBox.Controls.Add(label);
		this.ScopeDetailsGroupBox.Controls.Add(this.ScopeTubeSizeCombo);
		this.ScopeDetailsGroupBox.Controls.Add(this.label7);
		this.ScopeDetailsGroupBox.Controls.Add(this.label6);
		this.ScopeDetailsGroupBox.Controls.Add(this.label13);
		this.ScopeDetailsGroupBox.Controls.Add(this.ScopeObjectiveTextBox);
		this.ScopeDetailsGroupBox.Controls.Add(this.label12);
		this.ScopeDetailsGroupBox.Controls.Add(this.ScopePowerTextBox);
		this.ScopeDetailsGroupBox.Controls.Add(this.label11);
		this.ScopeDetailsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopeDetailsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.ScopeDetailsGroupBox.Location = new System.Drawing.Point(392, 12);
		this.ScopeDetailsGroupBox.Name = "ScopeDetailsGroupBox";
		this.ScopeDetailsGroupBox.Size = new System.Drawing.Size(339, 102);
		this.ScopeDetailsGroupBox.TabIndex = 1;
		this.ScopeDetailsGroupBox.TabStop = false;
		this.ScopeDetailsGroupBox.Text = "Scope Details";
		this.ScopeDetailsGroupBox.Visible = false;
		this.ScopeTubeSizeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ScopeTubeSizeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopeTubeSizeTextBox.Location = new System.Drawing.Point(51, 47);
		this.ScopeTubeSizeTextBox.MaxValue = 0;
		this.ScopeTubeSizeTextBox.MinValue = 0;
		this.ScopeTubeSizeTextBox.Name = "ScopeTubeSizeTextBox";
		this.ScopeTubeSizeTextBox.Required = false;
		this.ScopeTubeSizeTextBox.Size = new System.Drawing.Size(45, 22);
		this.ScopeTubeSizeTextBox.TabIndex = 38;
		this.ScopeTubeSizeTextBox.Text = "0";
		this.ScopeTubeSizeTextBox.ToolTip = "";
		this.ScopeTubeSizeTextBox.Value = 0;
		this.ScopeEyeReliefMeasurementLabel.AutoSize = true;
		this.ScopeEyeReliefMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopeEyeReliefMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ScopeEyeReliefMeasurementLabel.Location = new System.Drawing.Point(278, 77);
		this.ScopeEyeReliefMeasurementLabel.Name = "ScopeEyeReliefMeasurementLabel";
		this.ScopeEyeReliefMeasurementLabel.Size = new System.Drawing.Size(15, 13);
		this.ScopeEyeReliefMeasurementLabel.TabIndex = 37;
		this.ScopeEyeReliefMeasurementLabel.Text = "in";
		this.ScopeEyeReliefTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ScopeEyeReliefTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopeEyeReliefTextBox.Location = new System.Drawing.Point(222, 74);
		this.ScopeEyeReliefTextBox.MaxLength = 4;
		this.ScopeEyeReliefTextBox.MaxValue = 0.0;
		this.ScopeEyeReliefTextBox.MinValue = 0.0;
		this.ScopeEyeReliefTextBox.Name = "ScopeEyeReliefTextBox";
		this.ScopeEyeReliefTextBox.NumDecimals = 1;
		this.ScopeEyeReliefTextBox.Size = new System.Drawing.Size(50, 20);
		this.ScopeEyeReliefTextBox.TabIndex = 6;
		this.ScopeEyeReliefTextBox.Text = "0.0";
		this.ScopeEyeReliefTextBox.ToolTip = "";
		this.ScopeEyeReliefTextBox.Value = 0.0;
		this.ScopeEyeReliefTextBox.ZeroAllowed = true;
		this.label26.AutoSize = true;
		this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label26.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label26.Location = new System.Drawing.Point(158, 77);
		this.label26.Name = "label26";
		this.label26.Size = new System.Drawing.Size(58, 13);
		this.label26.TabIndex = 36;
		this.label26.Text = "Eye Relief:";
		this.ScopeBatteryTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ScopeBatteryTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopeBatteryTextBox.Location = new System.Drawing.Point(53, 74);
		this.ScopeBatteryTextBox.MaxLength = 20;
		this.ScopeBatteryTextBox.Name = "ScopeBatteryTextBox";
		this.ScopeBatteryTextBox.Required = false;
		this.ScopeBatteryTextBox.Size = new System.Drawing.Size(85, 20);
		this.ScopeBatteryTextBox.TabIndex = 5;
		this.ScopeBatteryTextBox.ToolTip = "";
		this.ScopeBatteryTextBox.ValidChars = "";
		this.ScopeBatteryTextBox.Value = "";
		this.label16.AutoSize = true;
		this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label16.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label16.Location = new System.Drawing.Point(7, 77);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(43, 13);
		this.label16.TabIndex = 32;
		this.label16.Text = "Battery:";
		this.ScopeTurretTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ScopeTurretTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopeTurretTypeCombo.ForeColor = System.Drawing.SystemColors.WindowText;
		this.ScopeTurretTypeCombo.FormattingEnabled = true;
		this.ScopeTurretTypeCombo.Items.AddRange(new object[2] { "MOA", "Mil" });
		this.ScopeTurretTypeCombo.Location = new System.Drawing.Point(265, 49);
		this.ScopeTurretTypeCombo.Margin = new System.Windows.Forms.Padding(2);
		this.ScopeTurretTypeCombo.Name = "ScopeTurretTypeCombo";
		this.ScopeTurretTypeCombo.Size = new System.Drawing.Size(55, 21);
		this.ScopeTurretTypeCombo.TabIndex = 4;
		this.ScopeClickTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ScopeClickTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopeClickTextBox.Location = new System.Drawing.Point(222, 49);
		this.ScopeClickTextBox.MaxLength = 5;
		this.ScopeClickTextBox.MaxValue = 0.0;
		this.ScopeClickTextBox.MinValue = 0.0;
		this.ScopeClickTextBox.Name = "ScopeClickTextBox";
		this.ScopeClickTextBox.NumDecimals = 3;
		this.ScopeClickTextBox.Size = new System.Drawing.Size(38, 20);
		this.ScopeClickTextBox.TabIndex = 3;
		this.ScopeClickTextBox.Text = "0.000";
		this.ScopeClickTextBox.ToolTip = "";
		this.ScopeClickTextBox.Value = 0.0;
		this.ScopeClickTextBox.ZeroAllowed = true;
		this.ScopeTubeSizeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ScopeTubeSizeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopeTubeSizeCombo.FormattingEnabled = true;
		this.ScopeTubeSizeCombo.Items.AddRange(new object[2] { "in", "mm" });
		this.ScopeTubeSizeCombo.Location = new System.Drawing.Point(102, 49);
		this.ScopeTubeSizeCombo.Name = "ScopeTubeSizeCombo";
		this.ScopeTubeSizeCombo.Size = new System.Drawing.Size(44, 21);
		this.ScopeTubeSizeCombo.TabIndex = 2;
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label7.Location = new System.Drawing.Point(12, 52);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(35, 13);
		this.label7.TabIndex = 10;
		this.label7.Text = "Tube:";
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label6.Location = new System.Drawing.Point(274, 27);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(23, 13);
		this.label6.TabIndex = 9;
		this.label6.Text = "mm";
		this.label13.AutoSize = true;
		this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label13.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label13.Location = new System.Drawing.Point(114, 27);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(12, 13);
		this.label13.TabIndex = 8;
		this.label13.Text = "x";
		this.ScopeObjectiveTextBox.BackColor = System.Drawing.Color.LightPink;
		this.ScopeObjectiveTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopeObjectiveTextBox.Location = new System.Drawing.Point(222, 24);
		this.ScopeObjectiveTextBox.MaxLength = 2;
		this.ScopeObjectiveTextBox.Name = "ScopeObjectiveTextBox";
		this.ScopeObjectiveTextBox.Required = true;
		this.ScopeObjectiveTextBox.ShortcutsEnabled = false;
		this.ScopeObjectiveTextBox.Size = new System.Drawing.Size(46, 20);
		this.ScopeObjectiveTextBox.TabIndex = 1;
		this.ScopeObjectiveTextBox.ToolTip = "";
		this.ScopeObjectiveTextBox.ValidChars = "0123456789";
		this.ScopeObjectiveTextBox.Value = "";
		this.label12.AutoSize = true;
		this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label12.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label12.Location = new System.Drawing.Point(161, 27);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(55, 13);
		this.label12.TabIndex = 6;
		this.label12.Text = "Objective:";
		this.ScopePowerTextBox.BackColor = System.Drawing.Color.LightPink;
		this.ScopePowerTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopePowerTextBox.Location = new System.Drawing.Point(53, 24);
		this.ScopePowerTextBox.MaxLength = 5;
		this.ScopePowerTextBox.Name = "ScopePowerTextBox";
		this.ScopePowerTextBox.Required = true;
		this.ScopePowerTextBox.Size = new System.Drawing.Size(55, 20);
		this.ScopePowerTextBox.TabIndex = 0;
		this.ScopePowerTextBox.ToolTip = "";
		this.ScopePowerTextBox.ValidChars = "";
		this.ScopePowerTextBox.Value = "";
		this.label11.AutoSize = true;
		this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label11.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label11.Location = new System.Drawing.Point(7, 27);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(40, 13);
		this.label11.TabIndex = 0;
		this.label11.Text = "Power:";
		this.RedDotDetailsGroupBox.Controls.Add(this.RedDotCowitnessMeasurementLabel);
		this.RedDotDetailsGroupBox.Controls.Add(this.label29);
		this.RedDotDetailsGroupBox.Controls.Add(this.RedDotTubeDiameterMeasurementLabel);
		this.RedDotDetailsGroupBox.Controls.Add(this.cDoubleValueTextBox1);
		this.RedDotDetailsGroupBox.Controls.Add(this.RedDotTubeDiameterTextBox);
		this.RedDotDetailsGroupBox.Controls.Add(this.label28);
		this.RedDotDetailsGroupBox.Controls.Add(this.label8);
		this.RedDotDetailsGroupBox.Controls.Add(this.RedDotCowitnessTextBox);
		this.RedDotDetailsGroupBox.Controls.Add(this.RedDotMOATextBox);
		this.RedDotDetailsGroupBox.Controls.Add(this.label14);
		this.RedDotDetailsGroupBox.Controls.Add(this.label27);
		this.RedDotDetailsGroupBox.Controls.Add(this.RedDotBatteryTextBox);
		this.RedDotDetailsGroupBox.Controls.Add(this.label17);
		this.RedDotDetailsGroupBox.Controls.Add(this.label19);
		this.RedDotDetailsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.RedDotDetailsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.RedDotDetailsGroupBox.Location = new System.Drawing.Point(392, 127);
		this.RedDotDetailsGroupBox.Name = "RedDotDetailsGroupBox";
		this.RedDotDetailsGroupBox.Size = new System.Drawing.Size(339, 85);
		this.RedDotDetailsGroupBox.TabIndex = 1;
		this.RedDotDetailsGroupBox.TabStop = false;
		this.RedDotDetailsGroupBox.Text = "Red Dot Details";
		this.RedDotDetailsGroupBox.Visible = false;
		this.RedDotCowitnessMeasurementLabel.AutoSize = true;
		this.RedDotCowitnessMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RedDotCowitnessMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RedDotCowitnessMeasurementLabel.Location = new System.Drawing.Point(286, 27);
		this.RedDotCowitnessMeasurementLabel.Name = "RedDotCowitnessMeasurementLabel";
		this.RedDotCowitnessMeasurementLabel.Size = new System.Drawing.Size(23, 13);
		this.RedDotCowitnessMeasurementLabel.TabIndex = 37;
		this.RedDotCowitnessMeasurementLabel.Text = "mm";
		this.label29.AutoSize = true;
		this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label29.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label29.Location = new System.Drawing.Point(128, 52);
		this.label29.Name = "label29";
		this.label29.Size = new System.Drawing.Size(23, 13);
		this.label29.TabIndex = 36;
		this.label29.Text = "mm";
		this.RedDotTubeDiameterMeasurementLabel.AutoSize = true;
		this.RedDotTubeDiameterMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RedDotTubeDiameterMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RedDotTubeDiameterMeasurementLabel.Location = new System.Drawing.Point(126, 53);
		this.RedDotTubeDiameterMeasurementLabel.Name = "RedDotTubeDiameterMeasurementLabel";
		this.RedDotTubeDiameterMeasurementLabel.Size = new System.Drawing.Size(23, 13);
		this.RedDotTubeDiameterMeasurementLabel.TabIndex = 36;
		this.RedDotTubeDiameterMeasurementLabel.Text = "mm";
		this.cDoubleValueTextBox1.BackColor = System.Drawing.SystemColors.Window;
		this.cDoubleValueTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cDoubleValueTextBox1.Location = new System.Drawing.Point(82, 49);
		this.cDoubleValueTextBox1.MaxLength = 2;
		this.cDoubleValueTextBox1.MaxValue = 0.0;
		this.cDoubleValueTextBox1.MinValue = 0.0;
		this.cDoubleValueTextBox1.Name = "cDoubleValueTextBox1";
		this.cDoubleValueTextBox1.NumDecimals = 0;
		this.cDoubleValueTextBox1.Size = new System.Drawing.Size(40, 20);
		this.cDoubleValueTextBox1.TabIndex = 2;
		this.cDoubleValueTextBox1.Text = "0";
		this.cDoubleValueTextBox1.ToolTip = "";
		this.cDoubleValueTextBox1.Value = 0.0;
		this.cDoubleValueTextBox1.ZeroAllowed = true;
		this.RedDotTubeDiameterTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.RedDotTubeDiameterTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RedDotTubeDiameterTextBox.Location = new System.Drawing.Point(80, 50);
		this.RedDotTubeDiameterTextBox.MaxValue = 0.0;
		this.RedDotTubeDiameterTextBox.MinValue = 0.0;
		this.RedDotTubeDiameterTextBox.Name = "RedDotTubeDiameterTextBox";
		this.RedDotTubeDiameterTextBox.NumDecimals = 0;
		this.RedDotTubeDiameterTextBox.Size = new System.Drawing.Size(40, 20);
		this.RedDotTubeDiameterTextBox.TabIndex = 2;
		this.RedDotTubeDiameterTextBox.Text = "0";
		this.RedDotTubeDiameterTextBox.ToolTip = "";
		this.RedDotTubeDiameterTextBox.Value = 0.0;
		this.RedDotTubeDiameterTextBox.ZeroAllowed = true;
		this.label28.AutoSize = true;
		this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label28.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label28.Location = new System.Drawing.Point(19, 52);
		this.label28.Name = "label28";
		this.label28.Size = new System.Drawing.Size(58, 13);
		this.label28.TabIndex = 34;
		this.label28.Text = "Tube Size:";
		this.label8.AutoSize = true;
		this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label8.Location = new System.Drawing.Point(17, 53);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(58, 13);
		this.label8.TabIndex = 34;
		this.label8.Text = "Tube Size:";
		this.RedDotCowitnessTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.RedDotCowitnessTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RedDotCowitnessTextBox.Location = new System.Drawing.Point(229, 24);
		this.RedDotCowitnessTextBox.MaxLength = 6;
		this.RedDotCowitnessTextBox.MaxValue = 0.0;
		this.RedDotCowitnessTextBox.MinValue = 0.0;
		this.RedDotCowitnessTextBox.Name = "RedDotCowitnessTextBox";
		this.RedDotCowitnessTextBox.NumDecimals = 2;
		this.RedDotCowitnessTextBox.Size = new System.Drawing.Size(51, 20);
		this.RedDotCowitnessTextBox.TabIndex = 1;
		this.RedDotCowitnessTextBox.Text = "0.00";
		this.RedDotCowitnessTextBox.ToolTip = "";
		this.RedDotCowitnessTextBox.Value = 0.0;
		this.RedDotCowitnessTextBox.ZeroAllowed = true;
		this.RedDotMOATextBox.BackColor = System.Drawing.SystemColors.Window;
		this.RedDotMOATextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RedDotMOATextBox.Location = new System.Drawing.Point(79, 24);
		this.RedDotMOATextBox.MaxLength = 4;
		this.RedDotMOATextBox.MaxValue = 0.0;
		this.RedDotMOATextBox.MinValue = 0.0;
		this.RedDotMOATextBox.Name = "RedDotMOATextBox";
		this.RedDotMOATextBox.NumDecimals = 1;
		this.RedDotMOATextBox.Size = new System.Drawing.Size(29, 20);
		this.RedDotMOATextBox.TabIndex = 0;
		this.RedDotMOATextBox.Text = "0.0";
		this.RedDotMOATextBox.ToolTip = "";
		this.RedDotMOATextBox.Value = 0.0;
		this.RedDotMOATextBox.ZeroAllowed = true;
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label14.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label14.Location = new System.Drawing.Point(125, 27);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(98, 13);
		this.label14.TabIndex = 10;
		this.label14.Text = "Co-Witness Height:";
		this.label27.AutoSize = true;
		this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label27.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label27.Location = new System.Drawing.Point(182, 52);
		this.label27.Name = "label27";
		this.label27.Size = new System.Drawing.Size(43, 13);
		this.label27.TabIndex = 6;
		this.label27.Text = "Battery:";
		this.RedDotBatteryTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.RedDotBatteryTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RedDotBatteryTextBox.Location = new System.Drawing.Point(229, 49);
		this.RedDotBatteryTextBox.MaxLength = 20;
		this.RedDotBatteryTextBox.Name = "RedDotBatteryTextBox";
		this.RedDotBatteryTextBox.Required = false;
		this.RedDotBatteryTextBox.Size = new System.Drawing.Size(85, 20);
		this.RedDotBatteryTextBox.TabIndex = 3;
		this.RedDotBatteryTextBox.ToolTip = "";
		this.RedDotBatteryTextBox.ValidChars = "";
		this.RedDotBatteryTextBox.Value = "";
		this.label17.AutoSize = true;
		this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label17.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label17.Location = new System.Drawing.Point(180, 53);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(43, 13);
		this.label17.TabIndex = 6;
		this.label17.Text = "Battery:";
		this.label19.AutoSize = true;
		this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label19.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label19.Location = new System.Drawing.Point(19, 27);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(54, 13);
		this.label19.TabIndex = 0;
		this.label19.Text = "Dot MOA:";
		this.NotesTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.NotesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.NotesTextBox.Location = new System.Drawing.Point(16, 21);
		this.NotesTextBox.MaxLength = 1000;
		this.NotesTextBox.Multiline = true;
		this.NotesTextBox.Name = "NotesTextBox";
		this.NotesTextBox.Required = false;
		this.NotesTextBox.Size = new System.Drawing.Size(307, 57);
		this.NotesTextBox.TabIndex = 0;
		this.NotesTextBox.ToolTip = "";
		this.NotesTextBox.ValidChars = "";
		this.NotesTextBox.Value = "";
		this.NotesGroup.Controls.Add(this.NotesTextBox);
		this.NotesGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.NotesGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.NotesGroup.Location = new System.Drawing.Point(12, 354);
		this.NotesGroup.Name = "NotesGroup";
		this.NotesGroup.Size = new System.Drawing.Size(339, 91);
		this.NotesGroup.TabIndex = 3;
		this.NotesGroup.TabStop = false;
		this.NotesGroup.Text = "Notes";
		this.OKButton.ButtonType = CommonLib.Controls.cOKButton.eButtonTypes.OK;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(95, 453);
		this.OKButton.Name = "OKButton";
		this.OKButton.ShowToolTips = true;
		this.OKButton.Size = new System.Drawing.Size(75, 23);
		this.OKButton.TabIndex = 4;
		this.OKButton.Text = "OK";
		this.OKButton.ToolTip = "Click to accept changes and exit.";
		this.OKButton.UseVisualStyleBackColor = true;
		this.FormCancelButton.ButtonType = CommonLib.Controls.cCancelButton.eButtonTypes.Cancel;
		this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FormCancelButton.Location = new System.Drawing.Point(192, 453);
		this.FormCancelButton.Name = "FormCancelButton";
		this.FormCancelButton.ShowToolTips = true;
		this.FormCancelButton.Size = new System.Drawing.Size(75, 23);
		this.FormCancelButton.TabIndex = 5;
		this.FormCancelButton.Text = "Cancel";
		this.FormCancelButton.ToolTip = "Click to cancel changes and exit.";
		this.FormCancelButton.UseVisualStyleBackColor = true;
		this.label24.AutoSize = true;
		this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label24.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label24.Location = new System.Drawing.Point(42, 26);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(40, 13);
		this.label24.TabIndex = 0;
		this.label24.Text = "Power:";
		this.MagnifierPowerTextBox.BackColor = System.Drawing.Color.LightPink;
		this.MagnifierPowerTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MagnifierPowerTextBox.Location = new System.Drawing.Point(88, 23);
		this.MagnifierPowerTextBox.MaxLength = 10;
		this.MagnifierPowerTextBox.Name = "MagnifierPowerTextBox";
		this.MagnifierPowerTextBox.Required = true;
		this.MagnifierPowerTextBox.Size = new System.Drawing.Size(55, 20);
		this.MagnifierPowerTextBox.TabIndex = 0;
		this.MagnifierPowerTextBox.ToolTip = "";
		this.MagnifierPowerTextBox.ValidChars = "0123456789.-";
		this.MagnifierPowerTextBox.Value = "";
		this.label23.AutoSize = true;
		this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label23.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label23.Location = new System.Drawing.Point(178, 26);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(58, 13);
		this.label23.TabIndex = 6;
		this.label23.Text = "Eye Relief:";
		this.label22.AutoSize = true;
		this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label22.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label22.Location = new System.Drawing.Point(149, 26);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(12, 13);
		this.label22.TabIndex = 8;
		this.label22.Text = "x";
		this.MagnifierDetailsGroupBox.Controls.Add(this.label20);
		this.MagnifierDetailsGroupBox.Controls.Add(this.MagnifierEyeReliefMeasurementLabel);
		this.MagnifierDetailsGroupBox.Controls.Add(this.MagnifierFoVTextBox);
		this.MagnifierDetailsGroupBox.Controls.Add(this.label15);
		this.MagnifierDetailsGroupBox.Controls.Add(this.MagnifierEyeReliefTextBox);
		this.MagnifierDetailsGroupBox.Controls.Add(this.label22);
		this.MagnifierDetailsGroupBox.Controls.Add(this.label23);
		this.MagnifierDetailsGroupBox.Controls.Add(this.MagnifierPowerTextBox);
		this.MagnifierDetailsGroupBox.Controls.Add(this.label24);
		this.MagnifierDetailsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.MagnifierDetailsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.MagnifierDetailsGroupBox.Location = new System.Drawing.Point(392, 218);
		this.MagnifierDetailsGroupBox.Name = "MagnifierDetailsGroupBox";
		this.MagnifierDetailsGroupBox.Size = new System.Drawing.Size(339, 85);
		this.MagnifierDetailsGroupBox.TabIndex = 1;
		this.MagnifierDetailsGroupBox.TabStop = false;
		this.MagnifierDetailsGroupBox.Text = "Magnifier Details";
		this.MagnifierDetailsGroupBox.Visible = false;
		this.label20.AutoSize = true;
		this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label20.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label20.Location = new System.Drawing.Point(144, 52);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(25, 13);
		this.label20.TabIndex = 36;
		this.label20.Text = "deg";
		this.MagnifierEyeReliefMeasurementLabel.AutoSize = true;
		this.MagnifierEyeReliefMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MagnifierEyeReliefMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MagnifierEyeReliefMeasurementLabel.Location = new System.Drawing.Point(298, 26);
		this.MagnifierEyeReliefMeasurementLabel.Name = "MagnifierEyeReliefMeasurementLabel";
		this.MagnifierEyeReliefMeasurementLabel.Size = new System.Drawing.Size(15, 13);
		this.MagnifierEyeReliefMeasurementLabel.TabIndex = 34;
		this.MagnifierEyeReliefMeasurementLabel.Text = "in";
		this.MagnifierFoVTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.MagnifierFoVTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MagnifierFoVTextBox.Location = new System.Drawing.Point(88, 49);
		this.MagnifierFoVTextBox.MaxLength = 5;
		this.MagnifierFoVTextBox.MaxValue = 0.0;
		this.MagnifierFoVTextBox.MinValue = 0.0;
		this.MagnifierFoVTextBox.Name = "MagnifierFoVTextBox";
		this.MagnifierFoVTextBox.NumDecimals = 1;
		this.MagnifierFoVTextBox.Size = new System.Drawing.Size(50, 20);
		this.MagnifierFoVTextBox.TabIndex = 2;
		this.MagnifierFoVTextBox.Text = "0.0";
		this.MagnifierFoVTextBox.ToolTip = "";
		this.MagnifierFoVTextBox.Value = 0.0;
		this.MagnifierFoVTextBox.ZeroAllowed = true;
		this.label15.AutoSize = true;
		this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label15.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label15.Location = new System.Drawing.Point(12, 52);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(70, 13);
		this.label15.TabIndex = 34;
		this.label15.Text = "Field of View:";
		this.MagnifierEyeReliefTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.MagnifierEyeReliefTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MagnifierEyeReliefTextBox.Location = new System.Drawing.Point(242, 23);
		this.MagnifierEyeReliefTextBox.MaxLength = 4;
		this.MagnifierEyeReliefTextBox.MaxValue = 0.0;
		this.MagnifierEyeReliefTextBox.MinValue = 0.0;
		this.MagnifierEyeReliefTextBox.Name = "MagnifierEyeReliefTextBox";
		this.MagnifierEyeReliefTextBox.NumDecimals = 1;
		this.MagnifierEyeReliefTextBox.Size = new System.Drawing.Size(50, 20);
		this.MagnifierEyeReliefTextBox.TabIndex = 1;
		this.MagnifierEyeReliefTextBox.Text = "0.0";
		this.MagnifierEyeReliefTextBox.ToolTip = "";
		this.MagnifierEyeReliefTextBox.Value = 0.0;
		this.MagnifierEyeReliefTextBox.ZeroAllowed = true;
		this.LightDetailsGroupBox.Controls.Add(this.LightLumensTextBox);
		this.LightDetailsGroupBox.Controls.Add(this.LightBatteryTextBox);
		this.LightDetailsGroupBox.Controls.Add(this.label32);
		this.LightDetailsGroupBox.Controls.Add(this.label38);
		this.LightDetailsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LightDetailsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.LightDetailsGroupBox.Location = new System.Drawing.Point(392, 309);
		this.LightDetailsGroupBox.Name = "LightDetailsGroupBox";
		this.LightDetailsGroupBox.Size = new System.Drawing.Size(339, 64);
		this.LightDetailsGroupBox.TabIndex = 1;
		this.LightDetailsGroupBox.TabStop = false;
		this.LightDetailsGroupBox.Text = "Light Details";
		this.LightDetailsGroupBox.Visible = false;
		this.LightLumensTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.LightLumensTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LightLumensTextBox.Location = new System.Drawing.Point(65, 24);
		this.LightLumensTextBox.MaxLength = 5;
		this.LightLumensTextBox.MaxValue = 0;
		this.LightLumensTextBox.MinValue = 0;
		this.LightLumensTextBox.Name = "LightLumensTextBox";
		this.LightLumensTextBox.Required = true;
		this.LightLumensTextBox.Size = new System.Drawing.Size(57, 20);
		this.LightLumensTextBox.TabIndex = 33;
		this.LightLumensTextBox.Text = "0";
		this.LightLumensTextBox.ToolTip = "";
		this.LightLumensTextBox.Value = 0;
		this.LightBatteryTextBox.BackColor = System.Drawing.Color.LightPink;
		this.LightBatteryTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LightBatteryTextBox.Location = new System.Drawing.Point(212, 24);
		this.LightBatteryTextBox.MaxLength = 20;
		this.LightBatteryTextBox.Name = "LightBatteryTextBox";
		this.LightBatteryTextBox.Required = true;
		this.LightBatteryTextBox.Size = new System.Drawing.Size(85, 20);
		this.LightBatteryTextBox.TabIndex = 2;
		this.LightBatteryTextBox.ToolTip = "";
		this.LightBatteryTextBox.ValidChars = "";
		this.LightBatteryTextBox.Value = "";
		this.label32.AutoSize = true;
		this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label32.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label32.Location = new System.Drawing.Point(166, 27);
		this.label32.Name = "label32";
		this.label32.Size = new System.Drawing.Size(43, 13);
		this.label32.TabIndex = 32;
		this.label32.Text = "Battery:";
		this.label38.AutoSize = true;
		this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label38.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label38.Location = new System.Drawing.Point(12, 27);
		this.label38.Name = "label38";
		this.label38.Size = new System.Drawing.Size(47, 13);
		this.label38.TabIndex = 0;
		this.label38.Text = "Lumens:";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(725, 468);
		base.ControlBox = false;
		base.Controls.Add(this.LightDetailsGroupBox);
		base.Controls.Add(this.FormCancelButton);
		base.Controls.Add(this.OKButton);
		base.Controls.Add(this.MagnifierDetailsGroupBox);
		base.Controls.Add(this.NotesGroup);
		base.Controls.Add(this.RedDotDetailsGroupBox);
		base.Controls.Add(this.ScopeDetailsGroupBox);
		base.Controls.Add(this.AcquisitionGroupBox);
		base.Controls.Add(this.GeneralGroupBox);
		this.DoubleBuffered = true;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cFirearmAccessoryForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Firearm Accessory";
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		this.AcquisitionGroupBox.ResumeLayout(false);
		this.AcquisitionGroupBox.PerformLayout();
		this.ScopeDetailsGroupBox.ResumeLayout(false);
		this.ScopeDetailsGroupBox.PerformLayout();
		this.RedDotDetailsGroupBox.ResumeLayout(false);
		this.RedDotDetailsGroupBox.PerformLayout();
		this.NotesGroup.ResumeLayout(false);
		this.NotesGroup.PerformLayout();
		this.MagnifierDetailsGroupBox.ResumeLayout(false);
		this.MagnifierDetailsGroupBox.PerformLayout();
		this.LightDetailsGroupBox.ResumeLayout(false);
		this.LightDetailsGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
