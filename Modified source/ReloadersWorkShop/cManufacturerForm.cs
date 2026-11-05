using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public class cManufacturerForm : Form
{
	private const string cm_strNameToolTip = "Name of Manufacturer.";

	private const string cm_strWebsiteToolTip = "Manufacturer's Website (optional).";

	private const string cm_strHeadStampToolTip = "Manufacturer's name as found on case heads.";

	private const string cm_strProductsToolTip = "Check if this manufacturer supplies this product.";

	private bool m_fAdd;

	private bool m_fViewOnly;

	private bool m_fChanged;

	private cManufacturer m_Manufacturer;

	private cManufacturer m_OriginalManufacturer;

	private bool m_fInitialized;

	private ToolTip m_NameToolTip = new ToolTip();

	private ToolTip m_WebsiteToolTip = new ToolTip();

	private ToolTip m_HeadStampToolTip = new ToolTip();

	private ToolTip m_ProductsToolTip = new ToolTip();

	private cDataFiles m_DataFiles;

	private IContainer components;

	private GroupBox groupBox1;

	private GroupBox FirearmsGroup;

	private GroupBox groupBox2;

	private Label label4;

	private cTextBox HeadStampTextBox;

	private cTextBox NameTextBox;

	private cURLTextBox WebsiteTextBox;

	private Label ProductUseLabel;

	private CheckBox AmmoCheckBox;

	private CheckBox BulletMoldsCheckBox;

	private CheckBox PrimersCheckBox;

	private CheckBox PowderCheckBox;

	private CheckBox CasesCheckBox;

	private CheckBox BulletsCheckBox;

	private CheckBox ShotgunsCheckBox;

	private CheckBox RiflesCheckBox;

	private CheckBox HandgunsCheckBox;

	private GroupBox groupBox3;

	private CheckBox FurnitureCheckBox;

	private CheckBox TriggersCheckBox;

	private CheckBox ScopesCheckBox;

	private CheckBox RedDotsCheckBox;

	private CheckBox BipodsCheckBox;

	private CheckBox PartsCheckBox;

	private CheckBox OtherCheckBox;

	private CheckBox LasersCheckBox;

	private CheckBox MagnifiersCheckBox;

	private CheckBox LightsCheckBox;

	private cCancelButton FormCancelButton;

	private cOKButton OKButton;

	private CheckBox ToolsCheckBox;

	private CheckBox SuppressorsCheckBox;

	private CheckBox MagazinesCheckBox;

	public cManufacturer Manufacturer => m_Manufacturer;

	public cManufacturerForm(cManufacturer Manufacturer, ref cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		if (Manufacturer == null)
		{
			if (m_fViewOnly)
			{
				return;
			}
			m_Manufacturer = new cManufacturer();
			m_fAdd = true;
			OKButton.ButtonType = cOKButton.eButtonTypes.Add;
		}
		else
		{
			m_Manufacturer = new cManufacturer(Manufacturer);
			m_OriginalManufacturer = Manufacturer;
			if (m_fViewOnly)
			{
				OKButton.Visible = false;
				FormCancelButton.ButtonType = cCancelButton.eButtonTypes.Close;
				int num = Size.Width / 2 - FormCancelButton.Width / 2;
				FormCancelButton.Location = new Point(num, FormCancelButton.Location.Y);
			}
			else
			{
				OKButton.ButtonType = cOKButton.eButtonTypes.Update;
			}
		}
		SetClientSizeCore(FirearmsGroup.Location.X + FirearmsGroup.Width + 10, FormCancelButton.Location.Y + FormCancelButton.Height + 20);
		if (!m_fViewOnly)
		{
			NameTextBox.TextChanged += OnNameChanged;
			WebsiteTextBox.TextChanged += OnWebsiteChanged;
			HeadStampTextBox.TextChanged += OnHeadStampChanged;
			AmmoCheckBox.Click += OnCheckBoxClicked;
			BulletsCheckBox.Click += OnCheckBoxClicked;
			CasesCheckBox.Click += OnCheckBoxClicked;
			PowderCheckBox.Click += OnCheckBoxClicked;
			PrimersCheckBox.Click += OnCheckBoxClicked;
			BulletMoldsCheckBox.Click += OnCheckBoxClicked;
			HandgunsCheckBox.Click += OnCheckBoxClicked;
			RiflesCheckBox.Click += OnCheckBoxClicked;
			ShotgunsCheckBox.Click += OnCheckBoxClicked;
			ToolsCheckBox.Click += OnCheckBoxClicked;
			ScopesCheckBox.Click += OnCheckBoxClicked;
			LasersCheckBox.Click += OnCheckBoxClicked;
			RedDotsCheckBox.Click += OnCheckBoxClicked;
			MagazinesCheckBox.Click += OnCheckBoxClicked;
			MagnifiersCheckBox.Click += OnCheckBoxClicked;
			LightsCheckBox.Click += OnCheckBoxClicked;
			SuppressorsCheckBox.Click += OnCheckBoxClicked;
			TriggersCheckBox.Click += OnCheckBoxClicked;
			FurnitureCheckBox.Click += OnCheckBoxClicked;
			BipodsCheckBox.Click += OnCheckBoxClicked;
			PartsCheckBox.Click += OnCheckBoxClicked;
			OtherCheckBox.Click += OnCheckBoxClicked;
		}
		else
		{
			AmmoCheckBox.AutoCheck = false;
			BulletsCheckBox.AutoCheck = false;
			CasesCheckBox.AutoCheck = false;
			PowderCheckBox.AutoCheck = false;
			PrimersCheckBox.AutoCheck = false;
			BulletMoldsCheckBox.AutoCheck = false;
			HandgunsCheckBox.AutoCheck = false;
			RiflesCheckBox.AutoCheck = false;
			ShotgunsCheckBox.AutoCheck = false;
			ToolsCheckBox.AutoCheck = false;
			ScopesCheckBox.AutoCheck = false;
			LasersCheckBox.AutoCheck = false;
			RedDotsCheckBox.AutoCheck = false;
			MagazinesCheckBox.AutoCheck = false;
			MagnifiersCheckBox.AutoCheck = false;
			LightsCheckBox.AutoCheck = false;
			SuppressorsCheckBox.AutoCheck = false;
			TriggersCheckBox.AutoCheck = false;
			FurnitureCheckBox.AutoCheck = false;
			BipodsCheckBox.AutoCheck = false;
			PartsCheckBox.AutoCheck = false;
			OtherCheckBox.AutoCheck = false;
		}
		OKButton.Click += OnOKClicked;
		NameTextBox.Value = m_Manufacturer.Name;
		WebsiteTextBox.Value = m_Manufacturer.Website;
		AmmoCheckBox.Checked = m_Manufacturer.Ammo;
		BulletsCheckBox.Checked = m_Manufacturer.Bullets;
		BulletMoldsCheckBox.Checked = m_Manufacturer.BulletMolds;
		CasesCheckBox.Checked = m_Manufacturer.Cases;
		PowderCheckBox.Checked = m_Manufacturer.Powder;
		PrimersCheckBox.Checked = m_Manufacturer.Primers;
		if (fViewOnly || CasesCheckBox.Checked)
		{
			HeadStampTextBox.Enabled = true;
			HeadStampTextBox.Value = m_Manufacturer.HeadStamp;
		}
		else
		{
			HeadStampTextBox.Enabled = false;
			HeadStampTextBox.Value = "";
		}
		HandgunsCheckBox.Checked = m_Manufacturer.Handguns;
		RiflesCheckBox.Checked = m_Manufacturer.Rifles;
		ShotgunsCheckBox.Checked = m_Manufacturer.Shotguns;
		ToolsCheckBox.Checked = m_Manufacturer.Tools;
		ScopesCheckBox.Checked = m_Manufacturer.Scopes;
		LasersCheckBox.Checked = m_Manufacturer.Lasers;
		RedDotsCheckBox.Checked = m_Manufacturer.RedDots;
		MagazinesCheckBox.Checked = m_Manufacturer.Magazines;
		MagnifiersCheckBox.Checked = m_Manufacturer.Magnifiers;
		LightsCheckBox.Checked = m_Manufacturer.Lights;
		SuppressorsCheckBox.Checked = m_Manufacturer.Suppressors;
		TriggersCheckBox.Checked = m_Manufacturer.Triggers;
		FurnitureCheckBox.Checked = m_Manufacturer.Furniture;
		BipodsCheckBox.Checked = m_Manufacturer.Bipods;
		PartsCheckBox.Checked = m_Manufacturer.Parts;
		OtherCheckBox.Checked = m_Manufacturer.Misc;
		string text;
		if (Manufacturer == null)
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
			NameTextBox.ReadOnly = true;
			NameTextBox.Select(0, 0);
			WebsiteTextBox.ReadOnly = true;
			HeadStampTextBox.ReadOnly = true;
		}
		text += " Manufacturer";
		Text = text;
		SetStaticToolTips();
		CheckProductUse();
		UpdateButtons();
		m_fInitialized = true;
	}

	private void AddManufacturer()
	{
		foreach (cManufacturer manufacturer in m_DataFiles.ManufacturerList)
		{
			if (manufacturer.CompareTo(Manufacturer) == 0)
			{
				UpdateManufacturer();
				return;
			}
		}
		m_DataFiles.ManufacturerList.Add(Manufacturer);
	}

	private void CheckProductUse()
	{
		string text = "";
		if (m_OriginalManufacturer == null)
		{
			return;
		}
		int num = -1;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		if (m_OriginalManufacturer.Handguns || m_OriginalManufacturer.Rifles || m_OriginalManufacturer.Shotguns || m_OriginalManufacturer.Scopes || m_OriginalManufacturer.RedDots || m_OriginalManufacturer.Lights || m_OriginalManufacturer.Triggers || m_OriginalManufacturer.Furniture || m_OriginalManufacturer.Bipods || m_OriginalManufacturer.Parts || m_OriginalManufacturer.Misc || m_OriginalManufacturer.Tools || m_OriginalManufacturer.Bullets || m_OriginalManufacturer.BulletMolds || m_OriginalManufacturer.Cases || m_OriginalManufacturer.Powder || m_OriginalManufacturer.Primers || m_OriginalManufacturer.Ammo || m_OriginalManufacturer.Magazines || m_OriginalManufacturer.Suppressors)
		{
			foreach (cFirearm firearm in m_DataFiles.FirearmList)
			{
				if (firearm.Manufacturer.CompareTo(m_OriginalManufacturer) == 0)
				{
					num3++;
					switch (firearm.FirearmType)
					{
					case cFirearm.eFireArmType.Handgun:
						HandgunsCheckBox.Enabled = false;
						break;
					case cFirearm.eFireArmType.Rifle:
						RiflesCheckBox.Enabled = false;
						break;
					case cFirearm.eFireArmType.Shotgun:
						ShotgunsCheckBox.Enabled = false;
						break;
					}
				}
			}
			if (num3 > 0)
			{
				text += string.Format("{0:N0} firearm{1}", num3, (num3 > 1) ? "s" : "");
				num2++;
			}
			if (num6 > 0)
			{
				if (text.Length > 0)
				{
					text += ", ";
					num = text.IndexOf(',', (num > 0) ? (num + 1) : 0);
				}
				text += string.Format("{0:N0} firearm stock{1}", num6, (num6 > 1) ? "s" : "");
				num2++;
			}
			if (num4 > 0)
			{
				if (text.Length > 0)
				{
					text += ", ";
					num = text.IndexOf(',', (num > 0) ? (num + 1) : 0);
				}
				text += string.Format("{0:N0} firearm scope{1}", num4, (num4 > 1) ? "s" : "");
				num2++;
			}
			if (num5 > 0)
			{
				if (text.Length > 0)
				{
					text += ", ";
					num = text.IndexOf(',', (num > 0) ? (num + 1) : 0);
				}
				text += string.Format("{0:N0} firearm trigger{1}", num5, (num5 > 1) ? "s" : "");
				num2++;
			}
			int num7 = 0;
			int num8 = 0;
			if (m_OriginalManufacturer.Bullets || m_Manufacturer.BulletMolds)
			{
				foreach (cBullet bullet in m_DataFiles.BulletList)
				{
					if (bullet.Manufacturer.CompareTo(m_OriginalManufacturer) == 0)
					{
						if (bullet.SelfCast)
						{
							num8++;
						}
						else
						{
							num7++;
						}
					}
				}
				if (num7 > 0)
				{
					BulletsCheckBox.Enabled = false;
					if (text.Length > 0)
					{
						text += ", ";
						num = text.IndexOf(',', (num > 0) ? (num + 1) : 0);
					}
					text += string.Format("{0:N0} bullet{1}", num7, (num7 > 1) ? "s" : "");
					num2++;
				}
				if (num8 > 0)
				{
					BulletMoldsCheckBox.Enabled = false;
					if (text.Length > 0)
					{
						text += ", ";
						num = text.IndexOf(',', (num > 0) ? (num + 1) : 0);
					}
					text += string.Format("{0:N0} bullet mold{1}", num8, (num8 > 1) ? "s" : "");
					num2++;
				}
			}
			int num9 = 0;
			if (m_OriginalManufacturer.Cases)
			{
				foreach (cCase @case in m_DataFiles.CaseList)
				{
					if (@case.Manufacturer.CompareTo(m_OriginalManufacturer) == 0)
					{
						num9++;
					}
				}
				if (num9 > 0)
				{
					CasesCheckBox.Enabled = false;
					if (text.Length > 0)
					{
						text += ", ";
						num = text.IndexOf(',', (num > 0) ? (num + 1) : 0);
					}
					text += string.Format("{0:N0} case{1}", num9, (num9 > 1) ? "s" : "");
					num2++;
				}
			}
			int num10 = 0;
			if (m_Manufacturer.Powder)
			{
				foreach (cPowder powder in m_DataFiles.PowderList)
				{
					if (powder.Manufacturer.CompareTo(m_OriginalManufacturer) == 0)
					{
						num10++;
					}
				}
				if (num10 > 0)
				{
					PowderCheckBox.Enabled = false;
					if (text.Length > 0)
					{
						text += ", ";
						num = text.IndexOf(',', (num > 0) ? (num + 1) : 0);
					}
					text += string.Format("{0:N0} powder{1}", num10, (num10 > 1) ? "s" : "");
					num2++;
				}
			}
			int num11 = 0;
			if (m_Manufacturer.Primers)
			{
				foreach (cPrimer primer in m_DataFiles.PrimerList)
				{
					if (primer.Manufacturer.CompareTo(m_OriginalManufacturer) == 0)
					{
						num11++;
					}
				}
				if (num11 > 0)
				{
					PrimersCheckBox.Enabled = false;
					if (text.Length > 0)
					{
						text += ", ";
						num = text.IndexOf(',', (num > 0) ? (num + 1) : 0);
					}
					text += string.Format("{0:N0} primer{1}", num11, (num11 > 1) ? "s" : "");
					num2++;
				}
			}
			int num12 = 0;
			if (m_Manufacturer.Tools)
			{
				foreach (cTool tool in m_DataFiles.ToolList)
				{
					if (tool.Manufacturer.CompareTo(m_OriginalManufacturer) == 0)
					{
						num12++;
					}
				}
				if (num12 > 0)
				{
					ToolsCheckBox.Enabled = false;
					if (text.Length > 0)
					{
						text += ", ";
						num = text.IndexOf(',', (num > 0) ? (num + 1) : 0);
					}
					text += string.Format("{0:N0} tool{1}", num12, (num12 > 1) ? "s" : "");
					num2++;
				}
			}
			if (text.Length > 0)
			{
				if (num > 0)
				{
					text = text.Substring(0, num) + " and" + text.Substring(num + 1);
				}
				text = "This manufacturer has been used in " + text + ".";
				text = ((num2 <= 1) ? (text + "  That product selection may not be changed.") : (text + "  Those product selections may not be changed."));
				ProductUseLabel.ForeColor = Color.Maroon;
				ProductUseLabel.TextAlign = ContentAlignment.TopLeft;
				ProductUseLabel.Text = text;
			}
			else
			{
				ProductUseLabel.ForeColor = SystemColors.ControlText;
				ProductUseLabel.TextAlign = ContentAlignment.MiddleCenter;
				ProductUseLabel.Text = "This manufacturer's products have not yet been used.";
			}
		}
		else
		{
			ProductUseLabel.Text = "";
		}
	}

	private void OnCheckBoxClicked(object sender, EventArgs e)
	{
		CheckBox checkBox = (CheckBox)sender;
		switch (checkBox.Name)
		{
		case "AmmoCheckBox":
			m_Manufacturer.Ammo = checkBox.Checked;
			break;
		case "BulletsCheckBox":
			m_Manufacturer.Bullets = checkBox.Checked;
			break;
		case "CasesCheckBox":
			m_Manufacturer.Cases = checkBox.Checked;
			break;
		case "PowderCheckBox":
			m_Manufacturer.Powder = checkBox.Checked;
			break;
		case "PrimersCheckBox":
			m_Manufacturer.Primers = checkBox.Checked;
			break;
		case "BulletMoldsCheckBox":
			m_Manufacturer.BulletMolds = checkBox.Checked;
			break;
		case "HandgunsCheckBox":
			m_Manufacturer.Handguns = checkBox.Checked;
			break;
		case "RiflesCheckBox":
			m_Manufacturer.Rifles = checkBox.Checked;
			break;
		case "ShotgunsCheckBox":
			m_Manufacturer.Shotguns = checkBox.Checked;
			break;
		case "ScopesCheckBox":
			m_Manufacturer.Scopes = checkBox.Checked;
			break;
		case "LasersCheckBox":
			m_Manufacturer.Lasers = checkBox.Checked;
			break;
		case "RedDotsCheckBox":
			m_Manufacturer.RedDots = checkBox.Checked;
			break;
		case "MagazinesCheckBox":
			m_Manufacturer.Magazines = checkBox.Checked;
			break;
		case "MagnifiersCheckBox":
			m_Manufacturer.Magnifiers = checkBox.Checked;
			break;
		case "LightsCheckBox":
			m_Manufacturer.Lights = checkBox.Checked;
			break;
		case "SuppressorsCheckBox":
			m_Manufacturer.Suppressors = checkBox.Checked;
			break;
		case "TriggersCheckBox":
			m_Manufacturer.Triggers = checkBox.Checked;
			break;
		case "ToolsCheckBox":
			m_Manufacturer.Tools = checkBox.Checked;
			break;
		case "FurnitureCheckBox":
			m_Manufacturer.Furniture = checkBox.Checked;
			break;
		case "BipodsCheckBox":
			m_Manufacturer.Bipods = checkBox.Checked;
			break;
		case "PartsCheckBox":
			m_Manufacturer.Parts = checkBox.Checked;
			break;
		case "OtherCheckBox":
			m_Manufacturer.Misc = checkBox.Checked;
			break;
		}
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnHeadStampChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Manufacturer.HeadStamp = HeadStampTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnNameChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Manufacturer.Name = NameTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		if (!m_fViewOnly)
		{
			if (m_fAdd)
			{
				AddManufacturer();
			}
			else
			{
				UpdateManufacturer();
			}
		}
	}

	private void OnWebsiteChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Manufacturer.Website = WebsiteTextBox.Value;
			m_Manufacturer.WebSiteVisited = false;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void SetStaticToolTips()
	{
		OKButton.ShowToolTips = m_DataFiles.Preferences.ToolTips;
		FormCancelButton.ShowToolTips = m_DataFiles.Preferences.ToolTips;
		if (m_DataFiles.Preferences.ToolTips)
		{
			NameTextBox.ToolTip = "Name of Manufacturer.";
			WebsiteTextBox.ToolTip = "Manufacturer's Website (optional).";
			HeadStampTextBox.ToolTip = "Manufacturer's name as found on case heads.";
			m_ProductsToolTip.ShowAlways = true;
			m_ProductsToolTip.RemoveAll();
			m_ProductsToolTip.SetToolTip(AmmoCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(BulletsCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(CasesCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(PowderCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(PrimersCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(BulletMoldsCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(HandgunsCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(RiflesCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(ShotgunsCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(ToolsCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(ScopesCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(LasersCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(RedDotsCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(MagazinesCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(MagnifiersCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(LightsCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(SuppressorsCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(TriggersCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(FurnitureCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(BipodsCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(PartsCheckBox, "Check if this manufacturer supplies this product.");
			m_ProductsToolTip.SetToolTip(OtherCheckBox, "Check if this manufacturer supplies this product.");
		}
	}

	private void UpdateButtons()
	{
		bool enabled = m_fChanged;
		string text = "";
		text = "Name of Manufacturer.";
		if (!NameTextBox.ValueOK)
		{
			enabled = false;
		}
		else
		{
			bool flag = false;
			if (m_fAdd || (m_OriginalManufacturer != null && m_OriginalManufacturer.Name.ToUpper() != m_Manufacturer.Name.ToUpper()))
			{
				foreach (cManufacturer manufacturer in m_DataFiles.ManufacturerList)
				{
					if ((m_fAdd || manufacturer.Name.ToUpper() != m_OriginalManufacturer.Name.ToUpper()) && m_Manufacturer.Name.ToUpper() == manufacturer.Name.ToUpper())
					{
						flag = true;
						enabled = false;
						NameTextBox.BackColor = Color.LightPink;
						text += $"\n\nThis manufacturer, \"{NameTextBox.Value}\", already exists.  Duplicate names are not allowed.";
						break;
					}
				}
			}
			if (!flag)
			{
				if (m_Manufacturer.Name.ToUpper() != "BATCH EDITOR")
				{
					NameTextBox.BackColor = SystemColors.Window;
				}
				else
				{
					enabled = false;
					NameTextBox.BackColor = Color.LightPink;
					text += "\n\nThe name \"Batch Editor\" is reserved for the inventory system.";
				}
			}
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			NameTextBox.ToolTip = text;
		}
		if (!WebsiteTextBox.ValueOK)
		{
			enabled = false;
		}
		text = "Check if this manufacturer supplies this product.";
		if (!AmmoCheckBox.Checked && !BulletsCheckBox.Checked && !CasesCheckBox.Checked && !PowderCheckBox.Checked && !PrimersCheckBox.Checked && !BulletMoldsCheckBox.Checked && !HandgunsCheckBox.Checked && !RiflesCheckBox.Checked && !ShotgunsCheckBox.Checked && !ScopesCheckBox.Checked && !LasersCheckBox.Checked && !RedDotsCheckBox.Checked && !MagazinesCheckBox.Checked && !MagnifiersCheckBox.Checked && !LightsCheckBox.Checked && !SuppressorsCheckBox.Checked && !TriggersCheckBox.Checked && !FurnitureCheckBox.Checked && !BipodsCheckBox.Checked && !PartsCheckBox.Checked && !ToolsCheckBox.Checked && !OtherCheckBox.Checked)
		{
			enabled = false;
			AmmoCheckBox.BackColor = Color.LightPink;
			BulletsCheckBox.BackColor = Color.LightPink;
			CasesCheckBox.BackColor = Color.LightPink;
			PowderCheckBox.BackColor = Color.LightPink;
			PrimersCheckBox.BackColor = Color.LightPink;
			BulletMoldsCheckBox.BackColor = Color.LightPink;
			HandgunsCheckBox.BackColor = Color.LightPink;
			RiflesCheckBox.BackColor = Color.LightPink;
			ShotgunsCheckBox.BackColor = Color.LightPink;
			ToolsCheckBox.BackColor = Color.LightPink;
			ScopesCheckBox.BackColor = Color.LightPink;
			LasersCheckBox.BackColor = Color.LightPink;
			RedDotsCheckBox.BackColor = Color.LightPink;
			MagazinesCheckBox.BackColor = Color.LightPink;
			MagnifiersCheckBox.BackColor = Color.LightPink;
			LightsCheckBox.BackColor = Color.LightPink;
			SuppressorsCheckBox.BackColor = Color.LightPink;
			TriggersCheckBox.BackColor = Color.LightPink;
			FurnitureCheckBox.BackColor = Color.LightPink;
			BipodsCheckBox.BackColor = Color.LightPink;
			PartsCheckBox.BackColor = Color.LightPink;
			OtherCheckBox.BackColor = Color.LightPink;
			text += "\n\nYou must select at least one product type.";
		}
		else
		{
			AmmoCheckBox.BackColor = SystemColors.Control;
			BulletsCheckBox.BackColor = SystemColors.Control;
			CasesCheckBox.BackColor = SystemColors.Control;
			PowderCheckBox.BackColor = SystemColors.Control;
			PrimersCheckBox.BackColor = SystemColors.Control;
			BulletMoldsCheckBox.BackColor = SystemColors.Control;
			HandgunsCheckBox.BackColor = SystemColors.Control;
			RiflesCheckBox.BackColor = SystemColors.Control;
			ShotgunsCheckBox.BackColor = SystemColors.Control;
			ToolsCheckBox.BackColor = SystemColors.Control;
			ScopesCheckBox.BackColor = SystemColors.Control;
			LasersCheckBox.BackColor = SystemColors.Control;
			RedDotsCheckBox.BackColor = SystemColors.Control;
			MagazinesCheckBox.BackColor = SystemColors.Control;
			MagnifiersCheckBox.BackColor = SystemColors.Control;
			LightsCheckBox.BackColor = SystemColors.Control;
			SuppressorsCheckBox.BackColor = SystemColors.Control;
			TriggersCheckBox.BackColor = SystemColors.Control;
			FurnitureCheckBox.BackColor = SystemColors.Control;
			BipodsCheckBox.BackColor = SystemColors.Control;
			PartsCheckBox.BackColor = SystemColors.Control;
			OtherCheckBox.BackColor = SystemColors.Control;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_ProductsToolTip.SetToolTip(AmmoCheckBox, text);
			m_ProductsToolTip.SetToolTip(BulletsCheckBox, text);
			m_ProductsToolTip.SetToolTip(BulletMoldsCheckBox, text);
			m_ProductsToolTip.SetToolTip(CasesCheckBox, text);
			m_ProductsToolTip.SetToolTip(PowderCheckBox, text);
			m_ProductsToolTip.SetToolTip(PrimersCheckBox, text);
			m_ProductsToolTip.SetToolTip(HandgunsCheckBox, text);
			m_ProductsToolTip.SetToolTip(RiflesCheckBox, text);
			m_ProductsToolTip.SetToolTip(ShotgunsCheckBox, text);
			m_ProductsToolTip.SetToolTip(ToolsCheckBox, text);
			m_ProductsToolTip.SetToolTip(ScopesCheckBox, text);
			m_ProductsToolTip.SetToolTip(LasersCheckBox, text);
			m_ProductsToolTip.SetToolTip(RedDotsCheckBox, text);
			m_ProductsToolTip.SetToolTip(MagazinesCheckBox, text);
			m_ProductsToolTip.SetToolTip(MagnifiersCheckBox, text);
			m_ProductsToolTip.SetToolTip(LightsCheckBox, text);
			m_ProductsToolTip.SetToolTip(SuppressorsCheckBox, text);
			m_ProductsToolTip.SetToolTip(TriggersCheckBox, text);
			m_ProductsToolTip.SetToolTip(FurnitureCheckBox, text);
			m_ProductsToolTip.SetToolTip(BipodsCheckBox, text);
			m_ProductsToolTip.SetToolTip(PartsCheckBox, text);
			m_ProductsToolTip.SetToolTip(OtherCheckBox, text);
		}
		HeadStampTextBox.Enabled = CasesCheckBox.Checked;
		if (!HeadStampTextBox.Enabled)
		{
			HeadStampTextBox.Value = "";
		}
		if (!HeadStampTextBox.ValueOK)
		{
			enabled = false;
		}
		OKButton.Enabled = enabled;
	}

	private void UpdateManufacturer()
	{
		foreach (cManufacturer manufacturer in m_DataFiles.ManufacturerList)
		{
			if (manufacturer.CompareTo(m_OriginalManufacturer) == 0)
			{
				manufacturer.Copy(m_Manufacturer);
				return;
			}
		}
		AddManufacturer();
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
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.BulletMoldsCheckBox = new System.Windows.Forms.CheckBox();
		this.PrimersCheckBox = new System.Windows.Forms.CheckBox();
		this.PowderCheckBox = new System.Windows.Forms.CheckBox();
		this.CasesCheckBox = new System.Windows.Forms.CheckBox();
		this.BulletsCheckBox = new System.Windows.Forms.CheckBox();
		this.AmmoCheckBox = new System.Windows.Forms.CheckBox();
		this.HeadStampTextBox = new CommonLib.Controls.cTextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.FirearmsGroup = new System.Windows.Forms.GroupBox();
		this.ShotgunsCheckBox = new System.Windows.Forms.CheckBox();
		this.RiflesCheckBox = new System.Windows.Forms.CheckBox();
		this.HandgunsCheckBox = new System.Windows.Forms.CheckBox();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.WebsiteTextBox = new CommonLib.Controls.cURLTextBox();
		this.NameTextBox = new CommonLib.Controls.cTextBox();
		this.ProductUseLabel = new System.Windows.Forms.Label();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.ToolsCheckBox = new System.Windows.Forms.CheckBox();
		this.LightsCheckBox = new System.Windows.Forms.CheckBox();
		this.MagnifiersCheckBox = new System.Windows.Forms.CheckBox();
		this.LasersCheckBox = new System.Windows.Forms.CheckBox();
		this.OtherCheckBox = new System.Windows.Forms.CheckBox();
		this.PartsCheckBox = new System.Windows.Forms.CheckBox();
		this.BipodsCheckBox = new System.Windows.Forms.CheckBox();
		this.RedDotsCheckBox = new System.Windows.Forms.CheckBox();
		this.FurnitureCheckBox = new System.Windows.Forms.CheckBox();
		this.TriggersCheckBox = new System.Windows.Forms.CheckBox();
		this.ScopesCheckBox = new System.Windows.Forms.CheckBox();
		this.FormCancelButton = new CommonLib.Controls.cCancelButton();
		this.OKButton = new CommonLib.Controls.cOKButton();
		this.MagazinesCheckBox = new System.Windows.Forms.CheckBox();
		this.SuppressorsCheckBox = new System.Windows.Forms.CheckBox();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		this.groupBox1.SuspendLayout();
		this.FirearmsGroup.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox3.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(36, 24);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label1";
		label.Size = new System.Drawing.Size(38, 13);
		label.TabIndex = 4;
		label.Text = "Name:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(26, 49);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label3";
		label2.Size = new System.Drawing.Size(49, 13);
		label2.TabIndex = 7;
		label2.Text = "Website:";
		this.groupBox1.Controls.Add(this.BulletMoldsCheckBox);
		this.groupBox1.Controls.Add(this.PrimersCheckBox);
		this.groupBox1.Controls.Add(this.PowderCheckBox);
		this.groupBox1.Controls.Add(this.CasesCheckBox);
		this.groupBox1.Controls.Add(this.BulletsCheckBox);
		this.groupBox1.Controls.Add(this.AmmoCheckBox);
		this.groupBox1.Controls.Add(this.HeadStampTextBox);
		this.groupBox1.Controls.Add(this.label4);
		this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox1.Location = new System.Drawing.Point(11, 91);
		this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox1.Size = new System.Drawing.Size(302, 96);
		this.groupBox1.TabIndex = 1;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Supply Products";
		this.BulletMoldsCheckBox.AutoSize = true;
		this.BulletMoldsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletMoldsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletMoldsCheckBox.Location = new System.Drawing.Point(97, 46);
		this.BulletMoldsCheckBox.Name = "BulletMoldsCheckBox";
		this.BulletMoldsCheckBox.Size = new System.Drawing.Size(83, 17);
		this.BulletMoldsCheckBox.TabIndex = 5;
		this.BulletMoldsCheckBox.Text = "Bullet Molds";
		this.BulletMoldsCheckBox.UseVisualStyleBackColor = true;
		this.PrimersCheckBox.AutoSize = true;
		this.PrimersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PrimersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PrimersCheckBox.Location = new System.Drawing.Point(31, 46);
		this.PrimersCheckBox.Name = "PrimersCheckBox";
		this.PrimersCheckBox.Size = new System.Drawing.Size(60, 17);
		this.PrimersCheckBox.TabIndex = 4;
		this.PrimersCheckBox.Text = "Primers";
		this.PrimersCheckBox.UseVisualStyleBackColor = true;
		this.PowderCheckBox.AutoSize = true;
		this.PowderCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderCheckBox.Location = new System.Drawing.Point(221, 25);
		this.PowderCheckBox.Name = "PowderCheckBox";
		this.PowderCheckBox.Size = new System.Drawing.Size(62, 17);
		this.PowderCheckBox.TabIndex = 3;
		this.PowderCheckBox.Text = "Powder";
		this.PowderCheckBox.UseVisualStyleBackColor = true;
		this.CasesCheckBox.AutoSize = true;
		this.CasesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CasesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CasesCheckBox.Location = new System.Drawing.Point(160, 25);
		this.CasesCheckBox.Name = "CasesCheckBox";
		this.CasesCheckBox.Size = new System.Drawing.Size(55, 17);
		this.CasesCheckBox.TabIndex = 2;
		this.CasesCheckBox.Text = "Cases";
		this.CasesCheckBox.UseVisualStyleBackColor = true;
		this.BulletsCheckBox.AutoSize = true;
		this.BulletsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletsCheckBox.Location = new System.Drawing.Point(97, 25);
		this.BulletsCheckBox.Name = "BulletsCheckBox";
		this.BulletsCheckBox.Size = new System.Drawing.Size(57, 17);
		this.BulletsCheckBox.TabIndex = 1;
		this.BulletsCheckBox.Text = "Bullets";
		this.BulletsCheckBox.UseVisualStyleBackColor = true;
		this.AmmoCheckBox.AutoSize = true;
		this.AmmoCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AmmoCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AmmoCheckBox.Location = new System.Drawing.Point(31, 25);
		this.AmmoCheckBox.Name = "AmmoCheckBox";
		this.AmmoCheckBox.Size = new System.Drawing.Size(55, 17);
		this.AmmoCheckBox.TabIndex = 0;
		this.AmmoCheckBox.Text = "Ammo";
		this.AmmoCheckBox.UseVisualStyleBackColor = true;
		this.HeadStampTextBox.BackColor = System.Drawing.Color.LightPink;
		this.HeadStampTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HeadStampTextBox.Location = new System.Drawing.Point(128, 65);
		this.HeadStampTextBox.MaxLength = 20;
		this.HeadStampTextBox.Name = "HeadStampTextBox";
		this.HeadStampTextBox.Required = true;
		this.HeadStampTextBox.Size = new System.Drawing.Size(100, 20);
		this.HeadStampTextBox.TabIndex = 6;
		this.HeadStampTextBox.ToolTip = "";
		this.HeadStampTextBox.ValidChars = "";
		this.HeadStampTextBox.Value = "";
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label4.Location = new System.Drawing.Point(57, 68);
		this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(66, 13);
		this.label4.TabIndex = 8;
		this.label4.Text = "HeadStamp:";
		this.FirearmsGroup.Controls.Add(this.ShotgunsCheckBox);
		this.FirearmsGroup.Controls.Add(this.RiflesCheckBox);
		this.FirearmsGroup.Controls.Add(this.HandgunsCheckBox);
		this.FirearmsGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmsGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FirearmsGroup.Location = new System.Drawing.Point(11, 191);
		this.FirearmsGroup.Margin = new System.Windows.Forms.Padding(2);
		this.FirearmsGroup.Name = "FirearmsGroup";
		this.FirearmsGroup.Padding = new System.Windows.Forms.Padding(2);
		this.FirearmsGroup.Size = new System.Drawing.Size(302, 55);
		this.FirearmsGroup.TabIndex = 2;
		this.FirearmsGroup.TabStop = false;
		this.FirearmsGroup.Text = "Firearms";
		this.ShotgunsCheckBox.AutoSize = true;
		this.ShotgunsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShotgunsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShotgunsCheckBox.Location = new System.Drawing.Point(202, 25);
		this.ShotgunsCheckBox.Name = "ShotgunsCheckBox";
		this.ShotgunsCheckBox.Size = new System.Drawing.Size(71, 17);
		this.ShotgunsCheckBox.TabIndex = 2;
		this.ShotgunsCheckBox.Text = "Shotguns";
		this.ShotgunsCheckBox.UseVisualStyleBackColor = true;
		this.RiflesCheckBox.AutoSize = true;
		this.RiflesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RiflesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RiflesCheckBox.Location = new System.Drawing.Point(128, 25);
		this.RiflesCheckBox.Name = "RiflesCheckBox";
		this.RiflesCheckBox.Size = new System.Drawing.Size(52, 17);
		this.RiflesCheckBox.TabIndex = 1;
		this.RiflesCheckBox.Text = "Rifles";
		this.RiflesCheckBox.UseVisualStyleBackColor = true;
		this.HandgunsCheckBox.AutoSize = true;
		this.HandgunsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HandgunsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.HandgunsCheckBox.Location = new System.Drawing.Point(31, 25);
		this.HandgunsCheckBox.Name = "HandgunsCheckBox";
		this.HandgunsCheckBox.Size = new System.Drawing.Size(75, 17);
		this.HandgunsCheckBox.TabIndex = 0;
		this.HandgunsCheckBox.Text = "Handguns";
		this.HandgunsCheckBox.UseVisualStyleBackColor = true;
		this.groupBox2.Controls.Add(this.WebsiteTextBox);
		this.groupBox2.Controls.Add(this.NameTextBox);
		this.groupBox2.Controls.Add(label2);
		this.groupBox2.Controls.Add(label);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(11, 10);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox2.Size = new System.Drawing.Size(302, 76);
		this.groupBox2.TabIndex = 0;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Company Info";
		this.WebsiteTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.WebsiteTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.WebsiteTextBox.Location = new System.Drawing.Point(77, 46);
		this.WebsiteTextBox.MaxLength = 254;
		this.WebsiteTextBox.Name = "WebsiteTextBox";
		this.WebsiteTextBox.Required = false;
		this.WebsiteTextBox.Size = new System.Drawing.Size(215, 20);
		this.WebsiteTextBox.TabIndex = 1;
		this.WebsiteTextBox.ToolTip = "";
		this.WebsiteTextBox.ValidChars = "";
		this.WebsiteTextBox.Value = "";
		this.NameTextBox.BackColor = System.Drawing.Color.LightPink;
		this.NameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NameTextBox.Location = new System.Drawing.Point(77, 21);
		this.NameTextBox.MaxLength = 35;
		this.NameTextBox.Name = "NameTextBox";
		this.NameTextBox.Required = true;
		this.NameTextBox.Size = new System.Drawing.Size(215, 20);
		this.NameTextBox.TabIndex = 0;
		this.NameTextBox.ToolTip = "";
		this.NameTextBox.ValidChars = "";
		this.NameTextBox.Value = "";
		this.ProductUseLabel.BackColor = System.Drawing.SystemColors.Control;
		this.ProductUseLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ProductUseLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ProductUseLabel.Location = new System.Drawing.Point(8, 400);
		this.ProductUseLabel.Name = "ProductUseLabel";
		this.ProductUseLabel.Size = new System.Drawing.Size(305, 50);
		this.ProductUseLabel.TabIndex = 4;
		this.ProductUseLabel.Text = "Product Use Label";
		this.groupBox3.Controls.Add(this.SuppressorsCheckBox);
		this.groupBox3.Controls.Add(this.MagazinesCheckBox);
		this.groupBox3.Controls.Add(this.ToolsCheckBox);
		this.groupBox3.Controls.Add(this.LightsCheckBox);
		this.groupBox3.Controls.Add(this.MagnifiersCheckBox);
		this.groupBox3.Controls.Add(this.LasersCheckBox);
		this.groupBox3.Controls.Add(this.OtherCheckBox);
		this.groupBox3.Controls.Add(this.PartsCheckBox);
		this.groupBox3.Controls.Add(this.BipodsCheckBox);
		this.groupBox3.Controls.Add(this.RedDotsCheckBox);
		this.groupBox3.Controls.Add(this.FurnitureCheckBox);
		this.groupBox3.Controls.Add(this.TriggersCheckBox);
		this.groupBox3.Controls.Add(this.ScopesCheckBox);
		this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox3.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox3.Location = new System.Drawing.Point(11, 250);
		this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox3.Size = new System.Drawing.Size(302, 138);
		this.groupBox3.TabIndex = 3;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "Tools, Parts && Accessories";
		this.ToolsCheckBox.AutoSize = true;
		this.ToolsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ToolsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ToolsCheckBox.Location = new System.Drawing.Point(18, 116);
		this.ToolsCheckBox.Name = "ToolsCheckBox";
		this.ToolsCheckBox.Size = new System.Drawing.Size(165, 17);
		this.ToolsCheckBox.TabIndex = 10;
		this.ToolsCheckBox.Text = "Tools && Reloading Equipment";
		this.ToolsCheckBox.UseVisualStyleBackColor = true;
		this.LightsCheckBox.AutoSize = true;
		this.LightsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LightsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LightsCheckBox.Location = new System.Drawing.Point(111, 48);
		this.LightsCheckBox.Name = "LightsCheckBox";
		this.LightsCheckBox.Size = new System.Drawing.Size(54, 17);
		this.LightsCheckBox.TabIndex = 4;
		this.LightsCheckBox.Text = "Lights";
		this.LightsCheckBox.UseVisualStyleBackColor = true;
		this.MagnifiersCheckBox.AutoSize = true;
		this.MagnifiersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MagnifiersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MagnifiersCheckBox.Location = new System.Drawing.Point(18, 48);
		this.MagnifiersCheckBox.Name = "MagnifiersCheckBox";
		this.MagnifiersCheckBox.Size = new System.Drawing.Size(74, 17);
		this.MagnifiersCheckBox.TabIndex = 3;
		this.MagnifiersCheckBox.Text = "Magnifiers";
		this.MagnifiersCheckBox.UseVisualStyleBackColor = true;
		this.LasersCheckBox.AutoSize = true;
		this.LasersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LasersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LasersCheckBox.Location = new System.Drawing.Point(111, 25);
		this.LasersCheckBox.Name = "LasersCheckBox";
		this.LasersCheckBox.Size = new System.Drawing.Size(57, 17);
		this.LasersCheckBox.TabIndex = 1;
		this.LasersCheckBox.Text = "Lasers";
		this.LasersCheckBox.UseVisualStyleBackColor = true;
		this.OtherCheckBox.AutoSize = true;
		this.OtherCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.OtherCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.OtherCheckBox.Location = new System.Drawing.Point(204, 94);
		this.OtherCheckBox.Name = "OtherCheckBox";
		this.OtherCheckBox.Size = new System.Drawing.Size(52, 17);
		this.OtherCheckBox.TabIndex = 9;
		this.OtherCheckBox.Text = "Other";
		this.OtherCheckBox.UseVisualStyleBackColor = true;
		this.PartsCheckBox.AutoSize = true;
		this.PartsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PartsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PartsCheckBox.Location = new System.Drawing.Point(111, 94);
		this.PartsCheckBox.Name = "PartsCheckBox";
		this.PartsCheckBox.Size = new System.Drawing.Size(87, 17);
		this.PartsCheckBox.TabIndex = 8;
		this.PartsCheckBox.Text = "Firearm Parts";
		this.PartsCheckBox.UseVisualStyleBackColor = true;
		this.BipodsCheckBox.AutoSize = true;
		this.BipodsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BipodsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BipodsCheckBox.Location = new System.Drawing.Point(111, 71);
		this.BipodsCheckBox.Name = "BipodsCheckBox";
		this.BipodsCheckBox.Size = new System.Drawing.Size(58, 17);
		this.BipodsCheckBox.TabIndex = 7;
		this.BipodsCheckBox.Text = "Bipods";
		this.BipodsCheckBox.UseVisualStyleBackColor = true;
		this.RedDotsCheckBox.AutoSize = true;
		this.RedDotsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RedDotsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RedDotsCheckBox.Location = new System.Drawing.Point(204, 25);
		this.RedDotsCheckBox.Name = "RedDotsCheckBox";
		this.RedDotsCheckBox.Size = new System.Drawing.Size(71, 17);
		this.RedDotsCheckBox.TabIndex = 2;
		this.RedDotsCheckBox.Text = "Red Dots";
		this.RedDotsCheckBox.UseVisualStyleBackColor = true;
		this.FurnitureCheckBox.AutoSize = true;
		this.FurnitureCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FurnitureCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FurnitureCheckBox.Location = new System.Drawing.Point(18, 71);
		this.FurnitureCheckBox.Name = "FurnitureCheckBox";
		this.FurnitureCheckBox.Size = new System.Drawing.Size(67, 17);
		this.FurnitureCheckBox.TabIndex = 6;
		this.FurnitureCheckBox.Text = "Furniture";
		this.FurnitureCheckBox.UseVisualStyleBackColor = true;
		this.TriggersCheckBox.AutoSize = true;
		this.TriggersCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TriggersCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TriggersCheckBox.Location = new System.Drawing.Point(204, 48);
		this.TriggersCheckBox.Name = "TriggersCheckBox";
		this.TriggersCheckBox.Size = new System.Drawing.Size(64, 17);
		this.TriggersCheckBox.TabIndex = 5;
		this.TriggersCheckBox.Text = "Triggers";
		this.TriggersCheckBox.UseVisualStyleBackColor = true;
		this.ScopesCheckBox.AutoSize = true;
		this.ScopesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ScopesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ScopesCheckBox.Location = new System.Drawing.Point(18, 25);
		this.ScopesCheckBox.Name = "ScopesCheckBox";
		this.ScopesCheckBox.Size = new System.Drawing.Size(62, 17);
		this.ScopesCheckBox.TabIndex = 0;
		this.ScopesCheckBox.Text = "Scopes";
		this.ScopesCheckBox.UseVisualStyleBackColor = true;
		this.FormCancelButton.ButtonType = CommonLib.Controls.cCancelButton.eButtonTypes.Cancel;
		this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.FormCancelButton.Location = new System.Drawing.Point(174, 467);
		this.FormCancelButton.Name = "FormCancelButton";
		this.FormCancelButton.ShowToolTips = true;
		this.FormCancelButton.Size = new System.Drawing.Size(75, 23);
		this.FormCancelButton.TabIndex = 6;
		this.FormCancelButton.Text = "Cancel";
		this.FormCancelButton.ToolTip = "Click to cancel changes and exit.";
		this.FormCancelButton.UseVisualStyleBackColor = true;
		this.OKButton.ButtonType = CommonLib.Controls.cOKButton.eButtonTypes.OK;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(81, 467);
		this.OKButton.Name = "OKButton";
		this.OKButton.ShowToolTips = true;
		this.OKButton.Size = new System.Drawing.Size(75, 23);
		this.OKButton.TabIndex = 5;
		this.OKButton.Text = "OK";
		this.OKButton.ToolTip = "Click to accept changes and exit.";
		this.OKButton.UseVisualStyleBackColor = true;
		this.MagazinesCheckBox.AutoSize = true;
		this.MagazinesCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MagazinesCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MagazinesCheckBox.Location = new System.Drawing.Point(204, 71);
		this.MagazinesCheckBox.Name = "MagazinesCheckBox";
		this.MagazinesCheckBox.Size = new System.Drawing.Size(77, 17);
		this.MagazinesCheckBox.TabIndex = 11;
		this.MagazinesCheckBox.Text = "Magazines";
		this.MagazinesCheckBox.UseVisualStyleBackColor = true;
		this.SuppressorsCheckBox.AutoSize = true;
		this.SuppressorsCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SuppressorsCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.SuppressorsCheckBox.Location = new System.Drawing.Point(18, 94);
		this.SuppressorsCheckBox.Name = "SuppressorsCheckBox";
		this.SuppressorsCheckBox.Size = new System.Drawing.Size(84, 17);
		this.SuppressorsCheckBox.TabIndex = 12;
		this.SuppressorsCheckBox.Text = "Suppressors";
		this.SuppressorsCheckBox.UseVisualStyleBackColor = true;
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.FormCancelButton;
		base.ClientSize = new System.Drawing.Size(314, 494);
		base.ControlBox = false;
		base.Controls.Add(this.OKButton);
		base.Controls.Add(this.FormCancelButton);
		base.Controls.Add(this.groupBox3);
		base.Controls.Add(this.ProductUseLabel);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.FirearmsGroup);
		base.Controls.Add(this.groupBox2);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cManufacturerForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Manufacturer";
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.FirearmsGroup.ResumeLayout(false);
		this.FirearmsGroup.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		base.ResumeLayout(false);
	}
}
