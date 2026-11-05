using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Properties;

namespace ReloadersWorkShop;

public class cFirearmDetailForm : Form
{
	private const string cm_strPurchaseDateToolTip = "The date you purchsed or acquired this firearm.";

	private const string cm_strPriceToolTip = "The amount you paid for this firearm.";

	private const string cm_strFirearmOKButtonToolTip = "Click to add or update the firearm with the above data.";

	private const string cm_strFirearmCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private bool m_fInitialized;

	private bool m_fChanged;

	private cFirearm m_Firearm;

	private cDataFiles m_DataFiles;

	private bool m_fViewOnly;

	private ToolTip m_PurchaseDateToolTip = new ToolTip();

	private ToolTip m_PriceToolTip = new ToolTip();

	private ToolTip m_FirearmOKButtonToolTip = new ToolTip();

	private ToolTip m_FirearmCancelButtonToolTip = new ToolTip();

	private string m_strImagePath = "";

	private string m_strCurrentImagePath = "";

	private List<string> m_ImageList = new List<string>();

	private bool m_fUserTax;

	private IContainer components;

	private Button DetailCancelButton;

	private PictureBox FirearmPictureBox;

	private Label FirearmNameLabel;

	private Button AddImageButton;

	private GroupBox AcquisitionDetailsGroupBox;

	private cDoubleValueTextBox PriceTextBox;

	private DateTimePicker PurchaseDatePicker;

	private ComboBox SourceComboBox;

	private Label PriceLabel;

	private ComboBox TypeComboBox;

	private ComboBox ActionComboBox;

	private GroupBox FirearmImageGroupBox;

	private ComboBox HammerComboBox;

	private ComboBox MagazineComboBox;

	private cIntegerValueTextBox CapacityTextBox;

	private GroupBox NotesGroupBox;

	private TextBox NotesTextBox;

	private Button OKButton;

	private GroupBox FirearmDetailsGroupBox;

	private ComboBox BarrelFinishComboBox;

	private ComboBox ReceiverFinishComboBox;

	private Label BarrelFinishLabel;

	private Label ReceiverFinishLabel;

	private Button NextImageButton;

	private Button PreviousImageButton;

	private Button RemoveImageButton;

	private Button MakePrimaryButton;

	private cDoubleValueTextBox TaxTextBox;

	private Label TaxLabel;

	private cDoubleValueTextBox ShippingTextBox;

	private Label ShippingLabel;

	private Label TotalLabel;

	private Label label21;

	private cDoubleValueTextBox OtherFeesTextBox;

	private Label label8;

	private cDoubleValueTextBox TransferFeesTextBox;

	private Label label1;

	public cFirearm Firearm => m_Firearm;

	public cFirearmDetailForm(ref cFirearm Firearm, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_Firearm = new cFirearm(Firearm);
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly;
		SetClientSizeCore(AcquisitionDetailsGroupBox.Location.X + AcquisitionDetailsGroupBox.Width + 10, DetailCancelButton.Location.Y + DetailCancelButton.Height + 20);
		if (!m_fViewOnly)
		{
			AddImageButton.Click += OnAddImageClicked;
			RemoveImageButton.Click += OnRemoveImageClicked;
			MakePrimaryButton.Click += OnMakePrimaryClicked;
			SourceComboBox.TextChanged += OnSourceChanged;
			PurchaseDatePicker.TextChanged += OnPurchaseDateChanged;
			PriceTextBox.TextChanged += OnPriceChanged;
			TaxTextBox.TextChanged += OnTaxChanged;
			ShippingTextBox.TextChanged += OnShippingChanged;
			TransferFeesTextBox.TextChanged += OnTransferFeesChanged;
			OtherFeesTextBox.TextChanged += OnOtherFeesChanged;
			ReceiverFinishComboBox.TextChanged += OnReceiverFinishChanged;
			ReceiverFinishComboBox.GotFocus += OnFinishComboGotFocus;
			BarrelFinishComboBox.TextChanged += OnBarrelFinishChanged;
			BarrelFinishComboBox.GotFocus += OnFinishComboGotFocus;
			TypeComboBox.SelectedIndexChanged += OnTypeChanged;
			ActionComboBox.SelectedIndexChanged += OnActionChanged;
			HammerComboBox.SelectedIndexChanged += OnHammerChanged;
			MagazineComboBox.SelectedIndexChanged += OnMagazineChanged;
			CapacityTextBox.TextChanged += OnMagazineCapacityChanged;
			NotesTextBox.TextChanged += OnNotesChanged;
		}
		else
		{
			AddImageButton.Enabled = false;
			RemoveImageButton.Enabled = false;
			MakePrimaryButton.Enabled = false;
		}
		PreviousImageButton.Click += OnPreviousImageClicked;
		NextImageButton.Click += OnNextImageClicked;
		PriceLabel.Text = $"Price ({m_DataFiles.Preferences.Currency}):";
		TaxLabel.Text = $"Tax ({m_DataFiles.Preferences.Currency}):";
		ShippingLabel.Text = $"Shipping ({m_DataFiles.Preferences.Currency}):";
		m_strImagePath = Path.Combine(m_DataFiles.GetDataPath(), "Firearm Images");
		if (!Directory.Exists(m_strImagePath))
		{
			Directory.CreateDirectory(m_strImagePath);
		}
		string imageFileName = m_Firearm.ImageFileName;
		string[] files = Directory.GetFiles(m_strImagePath, imageFileName + "*.*");
		foreach (string item in files)
		{
			m_ImageList.Add(item);
		}
		if (m_ImageList.Count == 0 && !string.IsNullOrEmpty(m_Firearm.ImageFile))
		{
			try
			{
				string path = Path.Combine(m_strImagePath, imageFileName);
				path = Path.ChangeExtension(path, Path.GetExtension(m_Firearm.ImageFile));
				File.Copy(m_Firearm.ImageFile, Path.Combine(m_strImagePath, path));
				m_ImageList.Add(path);
				m_Firearm.ImageFile = path;
			}
			catch
			{
				m_Firearm.ImageFile = "";
			}
		}
		cDataFiles.SetInputParameters(PriceTextBox, cDataFiles.eDataType.Cost);
		cDataFiles.SetInputParameters(TaxTextBox, cDataFiles.eDataType.Cost);
		cDataFiles.SetInputParameters(ShippingTextBox, cDataFiles.eDataType.Cost);
		PopulateFirearmData();
		SetFinishLabels();
		SetStaticToolTips();
		Text = (m_fViewOnly ? "View Firearm Details" : "Edit Firearm Details");
		UpdateButtons();
		m_fInitialized = true;
	}

	protected void OnActionChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Action = ActionComboBox.Text;
			if (m_Firearm.Action == "Bolt Action")
			{
				m_Firearm.Hammer = "Striker";
				PopulateHammerCombo();
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnAddImageClicked(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = "Select Firearm Image File";
		openFileDialog.AddExtension = true;
		openFileDialog.CheckFileExists = true;
		if (!string.IsNullOrEmpty(m_DataFiles.Preferences.FirearmImagePath))
		{
			openFileDialog.InitialDirectory = m_DataFiles.Preferences.FirearmImagePath;
		}
		else
		{
			openFileDialog.InitialDirectory = Environment.SpecialFolder.MyPictures.ToString();
		}
		openFileDialog.Filter = "Image Files (*.jpg, *.jpeg, *.bmp, *.gif, *.png, *.tiff)|*.jpg;*.jpeg;*.bmp;*.gif;*.png;*.tiff";
		openFileDialog.FileName = "";
		if (openFileDialog.ShowDialog() == DialogResult.Cancel)
		{
			return;
		}
		m_DataFiles.Preferences.FirearmImagePath = Path.GetDirectoryName(openFileDialog.FileName);
		try
		{
			string text = Path.Combine(Path.Combine(m_DataFiles.GetDataPath(), "Firearm Images"), m_Firearm.ImageFileName);
			string text2 = text;
			int num = 1;
			while (File.Exists(Path.ChangeExtension(text2, Path.GetExtension(openFileDialog.FileName))))
			{
				text2 = text + $" ({num:D0})";
				num++;
			}
			text = text2;
			text = Path.ChangeExtension(text, Path.GetExtension(openFileDialog.FileName));
			m_ImageList.Add(text);
			m_strCurrentImagePath = text;
			File.Copy(openFileDialog.FileName, text);
			Bitmap image = new Bitmap(text);
			FirearmPictureBox.Image = image;
			if (string.IsNullOrEmpty(m_Firearm.ImageFile) || Path.GetDirectoryName(text) != Path.GetDirectoryName(m_Firearm.ImageFile))
			{
				m_Firearm.ImageFile = text;
			}
			SetImageDimensions();
			m_fChanged = true;
		}
		catch
		{
			MessageBox.Show("Unable to add the selected image file to this firearm.  Try another", "Image File Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		UpdateButtons();
	}

	protected void OnBarrelFinishChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.BarrelFinish = BarrelFinishComboBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnFinishComboGotFocus(object sender, EventArgs e)
	{
		PopulateFinishCombos();
		(sender as ComboBox).Select(0, (sender as ComboBox).Text.Length);
	}

	protected void OnHammerChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Hammer = HammerComboBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnMagazineChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Magazine = MagazineComboBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnMagazineCapacityChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.MagazineCapacity = CapacityTextBox.Value;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnMakePrimaryClicked(object sender, EventArgs e)
	{
		m_Firearm.ImageFile = m_strCurrentImagePath;
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnNextImageClicked(object sender, EventArgs e)
	{
		int num = -1;
		for (int i = 0; i < m_ImageList.Count; i++)
		{
			if (m_ImageList[i] == m_strCurrentImagePath)
			{
				num = i;
				break;
			}
		}
		if (num >= 0 && num < m_ImageList.Count - 1)
		{
			num++;
			try
			{
				Bitmap image = new Bitmap(m_ImageList[num]);
				FirearmPictureBox.Image = image;
				m_strCurrentImagePath = m_ImageList[num];
				SetImageDimensions();
			}
			catch
			{
			}
		}
		UpdateButtons();
	}

	protected void OnNotesChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Notes = NotesTextBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnOtherFeesChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.OtherFees = OtherFeesTextBox.Value;
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnPreviousImageClicked(object sender, EventArgs e)
	{
		int num = -1;
		for (int i = 0; i < m_ImageList.Count; i++)
		{
			if (m_ImageList[i] == m_strCurrentImagePath)
			{
				num = i;
				break;
			}
		}
		if (num > 0)
		{
			num--;
			try
			{
				Bitmap image = new Bitmap(m_ImageList[num]);
				FirearmPictureBox.Image = image;
				m_strCurrentImagePath = m_ImageList[num];
				SetImageDimensions();
			}
			catch
			{
			}
		}
		UpdateButtons();
	}

	protected void OnPriceChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.PurchasePrice = PriceTextBox.Value;
			if (m_DataFiles.Preferences.TaxRate != 0.0 && !m_fUserTax)
			{
				m_Firearm.Tax = m_Firearm.PurchasePrice * (m_DataFiles.Preferences.TaxRate / 100.0);
				TaxTextBox.Value = m_Firearm.Tax;
			}
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnPurchaseDateChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			try
			{
				m_Firearm.PurchaseDate = PurchaseDatePicker.Value;
			}
			catch
			{
				m_Firearm.PurchaseDate = DateTime.Today;
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnReceiverFinishChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.ReceiverFinish = ReceiverFinishComboBox.Text;
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnRemoveImageClicked(object sender, EventArgs args)
	{
		if (MessageBox.Show($"Warning: Image file will be deleted from the {Application.ProductName} data folder\n\nAre you sure you wish to remove this photo?", "Image Deletion Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
		{
			return;
		}
		string strCurrentImagePath = m_strCurrentImagePath;
		Bitmap bitmap = (Bitmap)FirearmPictureBox.Image;
		FirearmPictureBox.Image = null;
		bitmap.Dispose();
		m_ImageList.Remove(m_strCurrentImagePath);
		bool flag = m_Firearm.ImageFile == m_strCurrentImagePath;
		if (m_ImageList.Count > 0)
		{
			m_strCurrentImagePath = m_ImageList[0];
			if (flag)
			{
				m_Firearm.ImageFile = m_strCurrentImagePath;
			}
		}
		else
		{
			m_strCurrentImagePath = "";
			m_Firearm.ImageFile = m_strCurrentImagePath;
		}
		try
		{
			File.Delete(strCurrentImagePath);
		}
		catch
		{
		}
		m_fChanged = true;
		PopulateFirearmData();
		UpdateButtons();
	}

	protected void OnShippingChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Shipping = ShippingTextBox.Value;
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnSourceChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Source = SourceComboBox.Text;
			if (string.IsNullOrEmpty(m_Firearm.Source))
			{
				m_Firearm.PurchasePrice = 0.0;
				m_Firearm.Tax = 0.0;
				m_Firearm.Shipping = 0.0;
				PopulateFirearmData();
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnTaxChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Tax = TaxTextBox.Value;
			m_fUserTax = true;
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnTransferFeesChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.TransferFees = TransferFeesTextBox.Value;
			SetTotal();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	protected void OnTypeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized)
		{
			m_Firearm.Type = TypeComboBox.Text;
			SetFinishLabels();
			PopulateActionCombo();
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void PopulateActionCombo()
	{
		ActionComboBox.Items.Clear();
		switch (TypeComboBox.SelectedItem.ToString())
		{
		case "Pistol":
			ActionComboBox.Items.Add("Single Action Automatic");
			ActionComboBox.Items.Add("Double Action Automatic");
			ActionComboBox.Items.Add("Double Action Only");
			ActionComboBox.Items.Add("DA/SA");
			break;
		case "Rifle":
			ActionComboBox.Items.Add("Single Shot");
			ActionComboBox.Items.Add("Bolt Action");
			ActionComboBox.Items.Add("Lever Action");
			ActionComboBox.Items.Add("Semi-Automatic");
			ActionComboBox.Items.Add("Automatic");
			ActionComboBox.Items.Add("Pump");
			break;
		case "Shotgun":
			ActionComboBox.Items.Add("Pump");
			ActionComboBox.Items.Add("Semi-Automatic");
			ActionComboBox.Items.Add("Bolt Action");
			ActionComboBox.Items.Add("Break Action Single Barreled");
			ActionComboBox.Items.Add("Break Action Double Barreled");
			break;
		default:
			ActionComboBox.Items.Add("Single Action");
			ActionComboBox.Items.Add("Double Action");
			ActionComboBox.Items.Add("Double Action Only");
			break;
		}
		if (string.IsNullOrEmpty(m_Firearm.Action))
		{
			m_Firearm.Action = ActionComboBox.Items[0].ToString();
		}
		ActionComboBox.SelectedItem = m_Firearm.Action;
		if (ActionComboBox.SelectedIndex < 0)
		{
			ActionComboBox.SelectedIndex = 0;
		}
		PopulateHammerCombo();
	}

	private void PopulateFinishCombos()
	{
		ReceiverFinishComboBox.BeginUpdate();
		BarrelFinishComboBox.BeginUpdate();
		ReceiverFinishComboBox.Items.Clear();
		BarrelFinishComboBox.Items.Clear();
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			bool flag = false;
			bool flag2 = false;
			if (!string.IsNullOrEmpty(firearm.ReceiverFinish))
			{
				for (int i = 0; i < ReceiverFinishComboBox.Items.Count; i++)
				{
					if (ReceiverFinishComboBox.Items[i].ToString() == firearm.ReceiverFinish)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					ReceiverFinishComboBox.Items.Add(firearm.ReceiverFinish);
				}
				for (int j = 0; j < BarrelFinishComboBox.Items.Count; j++)
				{
					if (BarrelFinishComboBox.Items[j].ToString() == firearm.ReceiverFinish)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					BarrelFinishComboBox.Items.Add(firearm.ReceiverFinish);
				}
			}
			if (!string.IsNullOrEmpty(m_Firearm.ReceiverFinish))
			{
				ReceiverFinishComboBox.SelectedItem = m_Firearm.ReceiverFinish;
				if (ReceiverFinishComboBox.SelectedIndex < 0)
				{
					ReceiverFinishComboBox.Items.Add(m_Firearm.ReceiverFinish);
					ReceiverFinishComboBox.SelectedItem = m_Firearm.ReceiverFinish;
				}
			}
			flag = false;
			flag2 = false;
			if (!string.IsNullOrEmpty(firearm.BarrelFinish))
			{
				for (int k = 0; k < ReceiverFinishComboBox.Items.Count; k++)
				{
					if (ReceiverFinishComboBox.Items[k].ToString() == firearm.BarrelFinish)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					ReceiverFinishComboBox.Items.Add(firearm.BarrelFinish);
				}
				for (int l = 0; l < BarrelFinishComboBox.Items.Count; l++)
				{
					if (BarrelFinishComboBox.Items[l].ToString() == firearm.BarrelFinish)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					BarrelFinishComboBox.Items.Add(firearm.BarrelFinish);
				}
			}
			if (!string.IsNullOrEmpty(m_Firearm.BarrelFinish))
			{
				BarrelFinishComboBox.SelectedItem = m_Firearm.BarrelFinish;
				if (BarrelFinishComboBox.SelectedIndex < 0)
				{
					BarrelFinishComboBox.Items.Add(m_Firearm.BarrelFinish);
					BarrelFinishComboBox.SelectedItem = m_Firearm.BarrelFinish;
				}
			}
		}
		ReceiverFinishComboBox.EndUpdate();
		BarrelFinishComboBox.EndUpdate();
	}

	private void PopulateFirearmData()
	{
		FirearmNameLabel.Text = m_Firearm.ToString();
		Bitmap bitmap = null;
		try
		{
			if (m_ImageList.Count > 0 || !string.IsNullOrEmpty(m_Firearm.ImageFile))
			{
				if (!string.IsNullOrEmpty(m_Firearm.ImageFile))
				{
					bitmap = new Bitmap(m_Firearm.ImageFile);
					m_strCurrentImagePath = m_Firearm.ImageFile;
				}
				else
				{
					bitmap = new Bitmap(m_ImageList[0]);
					m_strCurrentImagePath = m_ImageList[0];
				}
			}
			else
			{
				bitmap = Resources.No_Photo_Available;
				m_strCurrentImagePath = "";
			}
		}
		catch
		{
			MessageBox.Show("One or more images file for this firearm have been moved or deleted.  You may need to select new images.", "Image File Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			m_Firearm.ImageFile = null;
			bitmap = Resources.No_Photo_Available;
			m_strCurrentImagePath = "";
			m_fChanged = true;
		}
		FirearmPictureBox.Image = new Bitmap(bitmap);
		SetImageDimensions();
		try
		{
			PurchaseDatePicker.Value = m_Firearm.PurchaseDate;
		}
		catch
		{
			PurchaseDatePicker.Value = DateTime.Today;
			m_Firearm.PurchaseDate = DateTime.Today;
			m_fChanged = true;
		}
		PriceTextBox.Value = m_Firearm.PurchasePrice;
		TaxTextBox.Value = m_Firearm.Tax;
		ShippingTextBox.Value = m_Firearm.Shipping;
		TransferFeesTextBox.Value = m_Firearm.TransferFees;
		OtherFeesTextBox.Value = m_Firearm.OtherFees;
		SetTotal();
		NotesTextBox.Text = m_Firearm.Notes;
		PopulateSourceCombo();
		PopulateFinishCombos();
	}

	private void PopulateHammerCombo()
	{
		HammerComboBox.Items.Clear();
		HammerComboBox.Items.Add("External");
		HammerComboBox.Items.Add("Internal");
		if (m_Firearm.Type == "Pistol")
		{
			HammerComboBox.Items.Add("Striker Fired");
		}
		if (string.IsNullOrEmpty(m_Firearm.Hammer))
		{
			m_Firearm.Hammer = HammerComboBox.Items[0].ToString();
		}
		HammerComboBox.SelectedItem = m_Firearm.Hammer;
		if (HammerComboBox.SelectedIndex < 0 && HammerComboBox.Items.Count > 0)
		{
			HammerComboBox.SelectedIndex = 0;
		}
		PopulateMagazineCombo();
	}

	private void PopulateMagazineCombo()
	{
		MagazineComboBox.Items.Clear();
		MagazineComboBox.Items.Add("None");
		MagazineComboBox.Items.Add("Cylinder");
		MagazineComboBox.Items.Add("Internal");
		MagazineComboBox.Items.Add("Removable");
		MagazineComboBox.Items.Add("Tubular");
		if (string.IsNullOrEmpty(m_Firearm.Magazine))
		{
			m_Firearm.Magazine = MagazineComboBox.Items[0].ToString();
		}
		MagazineComboBox.SelectedItem = m_Firearm.Magazine;
		if (MagazineComboBox.SelectedIndex < 0 && MagazineComboBox.Items.Count > 0)
		{
			MagazineComboBox.SelectedIndex = 0;
		}
		CapacityTextBox.MinValue = 1;
		CapacityTextBox.Value = m_Firearm.MagazineCapacity;
	}

	private void PopulateSourceCombo()
	{
		SourceComboBox.Items.Clear();
		if (!string.IsNullOrEmpty(m_Firearm.Source))
		{
			SourceComboBox.Items.Add(m_Firearm.Source);
		}
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			bool flag = false;
			for (int i = 0; i < SourceComboBox.Items.Count; i++)
			{
				if (SourceComboBox.Items[i].ToString() == firearm.Source)
				{
					flag = true;
					break;
				}
			}
			if (!flag && !string.IsNullOrEmpty(firearm.Source))
			{
				SourceComboBox.Items.Add(firearm.Source);
			}
		}
		SourceComboBox.SelectedItem = m_Firearm.Source;
		PopulateTypeCombo();
	}

	private void PopulateTypeCombo()
	{
		TypeComboBox.Items.Clear();
		switch (m_Firearm.FirearmType)
		{
		case cFirearm.eFireArmType.Handgun:
			TypeComboBox.Items.Add("Revolver");
			TypeComboBox.Items.Add("Pistol");
			TypeComboBox.Items.Add("Derringer");
			break;
		case cFirearm.eFireArmType.Rifle:
			TypeComboBox.Items.Add("Rifle");
			break;
		case cFirearm.eFireArmType.Shotgun:
			TypeComboBox.Items.Add("Shotgun");
			break;
		}
		TypeComboBox.SelectedItem = m_Firearm.Type;
		if (TypeComboBox.SelectedIndex < 0)
		{
			TypeComboBox.SelectedIndex = 0;
		}
		if (string.IsNullOrEmpty(m_Firearm.Type))
		{
			m_Firearm.Type = TypeComboBox.SelectedItem.ToString();
		}
		PopulateActionCombo();
	}

	private void SetFinishLabels()
	{
		string text = "";
		string text2 = "";
		switch (TypeComboBox.Text)
		{
		case "Rifle":
		case "Shotgun":
			text = "Receiver Finish:";
			text2 = "Barrel Finish";
			break;
		case "Pistol":
			text = "Frame Finish:";
			text2 = "Slide Finish:";
			break;
		case "Revolver":
			text = "Frame Finish:";
			text2 = "Cylinder Finish:";
			break;
		default:
			text = "Frame Finish:";
			text2 = "Barrel Finish:";
			break;
		}
		Graphics graphics = Graphics.FromHwnd(Handle);
		Point location = ReceiverFinishLabel.Location;
		SizeF sizeF = ReceiverFinishLabel.Size;
		SizeF sizeF2 = graphics.MeasureString(text, ReceiverFinishLabel.Font);
		ReceiverFinishLabel.Text = text;
		ReceiverFinishLabel.Location = new Point((int)((float)location.X + sizeF.Width - sizeF2.Width), location.Y);
		location = BarrelFinishLabel.Location;
		sizeF = BarrelFinishLabel.Size;
		sizeF2 = graphics.MeasureString(text2, BarrelFinishLabel.Font);
		BarrelFinishLabel.Text = text2;
		BarrelFinishLabel.Location = new Point((int)((float)location.X + sizeF.Width - sizeF2.Width), location.Y);
	}

	private void SetImageDimensions()
	{
		if (FirearmPictureBox.Image == null)
		{
			return;
		}
		FirearmPictureBox.Size = new Size(576, 295);
		FirearmPictureBox.Location = new Point(17, 23);
		double num = FirearmPictureBox.Image.Width;
		double num2 = FirearmPictureBox.Image.Height;
		if (num > 576.0 || num2 > 295.0)
		{
			if (num > 576.0)
			{
				num2 /= num;
				num = 576.0;
				num2 *= num;
				if (num2 > 295.0)
				{
					num /= num2;
					num2 = 295.0;
					num *= num2;
				}
			}
			else
			{
				num /= num2;
				num2 = 295.0;
				num *= num2;
				if (num > 576.0)
				{
					num2 /= num;
					num = 576.0;
					num2 *= num;
				}
			}
		}
		FirearmPictureBox.Size = new Size((int)num, (int)num2);
		FirearmPictureBox.Location = new Point(FirearmImageGroupBox.Width / 2 - FirearmPictureBox.Width / 2, FirearmPictureBox.Location.Y + 148 - FirearmPictureBox.Height / 2);
	}

	private void SetStaticToolTips()
	{
		_ = m_DataFiles.Preferences.ToolTips;
	}

	private void SetTotal()
	{
		TotalLabel.Text = $"{m_Firearm.PurchasePrice + m_Firearm.Tax + m_Firearm.Shipping + m_Firearm.TransferFees + m_Firearm.OtherFees:F2}";
	}

	private void UpdateButtons()
	{
		bool enabled = m_fChanged;
		if (!string.IsNullOrEmpty(m_strCurrentImagePath))
		{
			if (m_strCurrentImagePath != m_Firearm.ImageFile)
			{
				MakePrimaryButton.Enabled = !m_fViewOnly;
			}
			else
			{
				MakePrimaryButton.Enabled = false;
			}
			if (m_ImageList.Count < 2)
			{
				PreviousImageButton.Enabled = false;
				NextImageButton.Enabled = false;
			}
			else
			{
				for (int i = 0; i < m_ImageList.Count; i++)
				{
					if (m_ImageList[i] == m_strCurrentImagePath)
					{
						if (i > 0)
						{
							PreviousImageButton.Enabled = true;
						}
						else
						{
							PreviousImageButton.Enabled = false;
						}
						if (i < m_ImageList.Count - 1)
						{
							NextImageButton.Enabled = true;
						}
						else
						{
							NextImageButton.Enabled = false;
						}
					}
				}
			}
		}
		if (!m_fViewOnly)
		{
			PurchaseDatePicker.Enabled = !string.IsNullOrEmpty(m_Firearm.Source);
			PriceTextBox.ReadOnly = string.IsNullOrEmpty(m_Firearm.Source);
			TaxTextBox.ReadOnly = string.IsNullOrEmpty(m_Firearm.Source);
			ShippingTextBox.ReadOnly = string.IsNullOrEmpty(m_Firearm.Source);
			TransferFeesTextBox.ReadOnly = string.IsNullOrEmpty(m_Firearm.Source);
			OtherFeesTextBox.ReadOnly = string.IsNullOrEmpty(m_Firearm.Source);
			if (TypeComboBox.Text == "Revolver")
			{
				MagazineComboBox.SelectedItem = "Cylinder";
				MagazineComboBox.Enabled = false;
			}
			else
			{
				MagazineComboBox.Enabled = true;
			}
			if (!CapacityTextBox.ValueOK)
			{
				enabled = false;
			}
			OKButton.Enabled = enabled;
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
		this.PriceLabel = new System.Windows.Forms.Label();
		this.DetailCancelButton = new System.Windows.Forms.Button();
		this.FirearmPictureBox = new System.Windows.Forms.PictureBox();
		this.FirearmNameLabel = new System.Windows.Forms.Label();
		this.AddImageButton = new System.Windows.Forms.Button();
		this.AcquisitionDetailsGroupBox = new System.Windows.Forms.GroupBox();
		this.TotalLabel = new System.Windows.Forms.Label();
		this.label21 = new System.Windows.Forms.Label();
		this.ShippingTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.ShippingLabel = new System.Windows.Forms.Label();
		this.TaxTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.TaxLabel = new System.Windows.Forms.Label();
		this.SourceComboBox = new System.Windows.Forms.ComboBox();
		this.PriceTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.PurchaseDatePicker = new System.Windows.Forms.DateTimePicker();
		this.TypeComboBox = new System.Windows.Forms.ComboBox();
		this.ActionComboBox = new System.Windows.Forms.ComboBox();
		this.FirearmImageGroupBox = new System.Windows.Forms.GroupBox();
		this.MakePrimaryButton = new System.Windows.Forms.Button();
		this.NextImageButton = new System.Windows.Forms.Button();
		this.PreviousImageButton = new System.Windows.Forms.Button();
		this.RemoveImageButton = new System.Windows.Forms.Button();
		this.HammerComboBox = new System.Windows.Forms.ComboBox();
		this.MagazineComboBox = new System.Windows.Forms.ComboBox();
		this.NotesGroupBox = new System.Windows.Forms.GroupBox();
		this.NotesTextBox = new System.Windows.Forms.TextBox();
		this.OKButton = new System.Windows.Forms.Button();
		this.FirearmDetailsGroupBox = new System.Windows.Forms.GroupBox();
		this.BarrelFinishComboBox = new System.Windows.Forms.ComboBox();
		this.BarrelFinishLabel = new System.Windows.Forms.Label();
		this.ReceiverFinishComboBox = new System.Windows.Forms.ComboBox();
		this.ReceiverFinishLabel = new System.Windows.Forms.Label();
		this.CapacityTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.TransferFeesTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.OtherFeesTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.label8 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label7 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.FirearmPictureBox).BeginInit();
		this.AcquisitionDetailsGroupBox.SuspendLayout();
		this.FirearmImageGroupBox.SuspendLayout();
		this.NotesGroupBox.SuspendLayout();
		this.FirearmDetailsGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(7, 26);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label5";
		label.Size = new System.Drawing.Size(78, 13);
		label.TabIndex = 21;
		label.Text = "Acquired From:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(52, 53);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(33, 13);
		label2.TabIndex = 24;
		label2.Text = "Date:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(56, 26);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(34, 13);
		label3.TabIndex = 26;
		label3.Text = "Type:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(50, 107);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(40, 13);
		label4.TabIndex = 28;
		label4.Text = "Action:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(41, 134);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label6";
		label5.Size = new System.Drawing.Size(49, 13);
		label5.TabIndex = 30;
		label5.Text = "Hammer:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(34, 161);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label7";
		label6.Size = new System.Drawing.Size(56, 13);
		label6.TabIndex = 32;
		label6.Text = "Magazine:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(39, 188);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label9";
		label7.Size = new System.Drawing.Size(51, 13);
		label7.TabIndex = 36;
		label7.Text = "Capacity:";
		this.PriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PriceLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PriceLabel.Location = new System.Drawing.Point(204, 53);
		this.PriceLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PriceLabel.Name = "PriceLabel";
		this.PriceLabel.Size = new System.Drawing.Size(49, 13);
		this.PriceLabel.TabIndex = 22;
		this.PriceLabel.Text = "Price ($):";
		this.PriceLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.DetailCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.DetailCancelButton.Location = new System.Drawing.Point(508, 557);
		this.DetailCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.DetailCancelButton.Name = "DetailCancelButton";
		this.DetailCancelButton.Size = new System.Drawing.Size(56, 19);
		this.DetailCancelButton.TabIndex = 6;
		this.DetailCancelButton.Text = "Cancel";
		this.DetailCancelButton.UseVisualStyleBackColor = true;
		this.FirearmPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.FirearmPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.FirearmPictureBox.Location = new System.Drawing.Point(17, 23);
		this.FirearmPictureBox.Name = "FirearmPictureBox";
		this.FirearmPictureBox.Size = new System.Drawing.Size(576, 295);
		this.FirearmPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.FirearmPictureBox.TabIndex = 7;
		this.FirearmPictureBox.TabStop = false;
		this.FirearmNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmNameLabel.Location = new System.Drawing.Point(12, 18);
		this.FirearmNameLabel.Name = "FirearmNameLabel";
		this.FirearmNameLabel.Size = new System.Drawing.Size(926, 23);
		this.FirearmNameLabel.TabIndex = 8;
		this.FirearmNameLabel.Text = "Firearm Name";
		this.FirearmNameLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.AddImageButton.AutoSize = true;
		this.AddImageButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.AddImageButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AddImageButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AddImageButton.Location = new System.Drawing.Point(195, 337);
		this.AddImageButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddImageButton.Name = "AddImageButton";
		this.AddImageButton.Size = new System.Drawing.Size(36, 23);
		this.AddImageButton.TabIndex = 0;
		this.AddImageButton.Text = "Add";
		this.AddImageButton.UseVisualStyleBackColor = true;
		this.AcquisitionDetailsGroupBox.Controls.Add(this.OtherFeesTextBox);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.label8);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.TransferFeesTextBox);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.label1);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.TotalLabel);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.label21);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.ShippingTextBox);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.ShippingLabel);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.TaxTextBox);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.TaxLabel);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.SourceComboBox);
		this.AcquisitionDetailsGroupBox.Controls.Add(label2);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.PriceTextBox);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.PriceLabel);
		this.AcquisitionDetailsGroupBox.Controls.Add(this.PurchaseDatePicker);
		this.AcquisitionDetailsGroupBox.Controls.Add(label);
		this.AcquisitionDetailsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.AcquisitionDetailsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.AcquisitionDetailsGroupBox.Location = new System.Drawing.Point(629, 44);
		this.AcquisitionDetailsGroupBox.Name = "AcquisitionDetailsGroupBox";
		this.AcquisitionDetailsGroupBox.Size = new System.Drawing.Size(334, 160);
		this.AcquisitionDetailsGroupBox.TabIndex = 1;
		this.AcquisitionDetailsGroupBox.TabStop = false;
		this.AcquisitionDetailsGroupBox.Text = "Acquisition Details";
		this.TotalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TotalLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TotalLabel.Location = new System.Drawing.Point(163, 130);
		this.TotalLabel.Name = "TotalLabel";
		this.TotalLabel.Size = new System.Drawing.Size(72, 20);
		this.TotalLabel.TabIndex = 30;
		this.TotalLabel.Text = "0.00";
		this.TotalLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label21.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label21.Location = new System.Drawing.Point(99, 132);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(56, 13);
		this.label21.TabIndex = 29;
		this.label21.Text = "Total:";
		this.label21.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.ShippingTextBox.AllowDrop = true;
		this.ShippingTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.ShippingTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShippingTextBox.Location = new System.Drawing.Point(258, 102);
		this.ShippingTextBox.MaxLength = 8;
		this.ShippingTextBox.MaxValue = 0.0;
		this.ShippingTextBox.MinValue = 0.0;
		this.ShippingTextBox.Name = "ShippingTextBox";
		this.ShippingTextBox.NumDecimals = 2;
		this.ShippingTextBox.Size = new System.Drawing.Size(60, 20);
		this.ShippingTextBox.TabIndex = 4;
		this.ShippingTextBox.Text = "0.00";
		this.ShippingTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.ShippingTextBox.ToolTip = "";
		this.ShippingTextBox.Value = 0.0;
		this.ShippingTextBox.ZeroAllowed = true;
		this.ShippingLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ShippingLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ShippingLabel.Location = new System.Drawing.Point(187, 105);
		this.ShippingLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ShippingLabel.Name = "ShippingLabel";
		this.ShippingLabel.Size = new System.Drawing.Size(66, 13);
		this.ShippingLabel.TabIndex = 28;
		this.ShippingLabel.Text = "Shipping ($):";
		this.TaxTextBox.AllowDrop = true;
		this.TaxTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TaxTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TaxTextBox.Location = new System.Drawing.Point(258, 76);
		this.TaxTextBox.MaxLength = 8;
		this.TaxTextBox.MaxValue = 0.0;
		this.TaxTextBox.MinValue = 0.0;
		this.TaxTextBox.Name = "TaxTextBox";
		this.TaxTextBox.NumDecimals = 2;
		this.TaxTextBox.Size = new System.Drawing.Size(60, 20);
		this.TaxTextBox.TabIndex = 3;
		this.TaxTextBox.Text = "0.00";
		this.TaxTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TaxTextBox.ToolTip = "";
		this.TaxTextBox.Value = 0.0;
		this.TaxTextBox.ZeroAllowed = true;
		this.TaxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TaxLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TaxLabel.Location = new System.Drawing.Point(185, 79);
		this.TaxLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TaxLabel.Name = "TaxLabel";
		this.TaxLabel.Size = new System.Drawing.Size(68, 13);
		this.TaxLabel.TabIndex = 26;
		this.TaxLabel.Text = "Tax ($):";
		this.TaxLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.SourceComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.SourceComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.SourceComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.SourceComboBox.FormattingEnabled = true;
		this.SourceComboBox.Location = new System.Drawing.Point(90, 23);
		this.SourceComboBox.Name = "SourceComboBox";
		this.SourceComboBox.Size = new System.Drawing.Size(228, 21);
		this.SourceComboBox.Sorted = true;
		this.SourceComboBox.TabIndex = 0;
		this.PriceTextBox.AllowDrop = true;
		this.PriceTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.PriceTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PriceTextBox.Location = new System.Drawing.Point(258, 50);
		this.PriceTextBox.MaxLength = 8;
		this.PriceTextBox.MaxValue = 0.0;
		this.PriceTextBox.MinValue = 0.0;
		this.PriceTextBox.Name = "PriceTextBox";
		this.PriceTextBox.NumDecimals = 2;
		this.PriceTextBox.Size = new System.Drawing.Size(60, 20);
		this.PriceTextBox.TabIndex = 2;
		this.PriceTextBox.Text = "0.00";
		this.PriceTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.PriceTextBox.ToolTip = "";
		this.PriceTextBox.Value = 0.0;
		this.PriceTextBox.ZeroAllowed = true;
		this.PurchaseDatePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PurchaseDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.PurchaseDatePicker.Location = new System.Drawing.Point(90, 50);
		this.PurchaseDatePicker.Name = "PurchaseDatePicker";
		this.PurchaseDatePicker.Size = new System.Drawing.Size(96, 20);
		this.PurchaseDatePicker.TabIndex = 1;
		this.TypeComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.TypeComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.TypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.TypeComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TypeComboBox.FormattingEnabled = true;
		this.TypeComboBox.Location = new System.Drawing.Point(95, 23);
		this.TypeComboBox.Name = "TypeComboBox";
		this.TypeComboBox.Size = new System.Drawing.Size(121, 21);
		this.TypeComboBox.TabIndex = 0;
		this.ActionComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.ActionComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.ActionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ActionComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ActionComboBox.FormattingEnabled = true;
		this.ActionComboBox.Location = new System.Drawing.Point(95, 104);
		this.ActionComboBox.Name = "ActionComboBox";
		this.ActionComboBox.Size = new System.Drawing.Size(153, 21);
		this.ActionComboBox.TabIndex = 3;
		this.FirearmImageGroupBox.Controls.Add(this.MakePrimaryButton);
		this.FirearmImageGroupBox.Controls.Add(this.NextImageButton);
		this.FirearmImageGroupBox.Controls.Add(this.PreviousImageButton);
		this.FirearmImageGroupBox.Controls.Add(this.RemoveImageButton);
		this.FirearmImageGroupBox.Controls.Add(this.AddImageButton);
		this.FirearmImageGroupBox.Controls.Add(this.FirearmPictureBox);
		this.FirearmImageGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmImageGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FirearmImageGroupBox.Location = new System.Drawing.Point(12, 44);
		this.FirearmImageGroupBox.Name = "FirearmImageGroupBox";
		this.FirearmImageGroupBox.Size = new System.Drawing.Size(611, 373);
		this.FirearmImageGroupBox.TabIndex = 0;
		this.FirearmImageGroupBox.TabStop = false;
		this.FirearmImageGroupBox.Text = "Firearm Image";
		this.MakePrimaryButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.MakePrimaryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MakePrimaryButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MakePrimaryButton.Location = new System.Drawing.Point(336, 337);
		this.MakePrimaryButton.Margin = new System.Windows.Forms.Padding(2);
		this.MakePrimaryButton.Name = "MakePrimaryButton";
		this.MakePrimaryButton.Size = new System.Drawing.Size(79, 23);
		this.MakePrimaryButton.TabIndex = 11;
		this.MakePrimaryButton.Text = "Make Primary";
		this.MakePrimaryButton.UseVisualStyleBackColor = true;
		this.NextImageButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.NextImageButton.Enabled = false;
		this.NextImageButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NextImageButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NextImageButton.Location = new System.Drawing.Point(439, 337);
		this.NextImageButton.Margin = new System.Windows.Forms.Padding(2);
		this.NextImageButton.Name = "NextImageButton";
		this.NextImageButton.Size = new System.Drawing.Size(79, 23);
		this.NextImageButton.TabIndex = 10;
		this.NextImageButton.Text = "Next - >";
		this.NextImageButton.UseVisualStyleBackColor = true;
		this.PreviousImageButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.PreviousImageButton.Enabled = false;
		this.PreviousImageButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PreviousImageButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PreviousImageButton.Location = new System.Drawing.Point(92, 337);
		this.PreviousImageButton.Margin = new System.Windows.Forms.Padding(2);
		this.PreviousImageButton.Name = "PreviousImageButton";
		this.PreviousImageButton.Size = new System.Drawing.Size(79, 23);
		this.PreviousImageButton.TabIndex = 9;
		this.PreviousImageButton.Text = "<- Previous";
		this.PreviousImageButton.UseVisualStyleBackColor = true;
		this.RemoveImageButton.AutoSize = true;
		this.RemoveImageButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.RemoveImageButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RemoveImageButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RemoveImageButton.Location = new System.Drawing.Point(255, 337);
		this.RemoveImageButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveImageButton.Name = "RemoveImageButton";
		this.RemoveImageButton.Size = new System.Drawing.Size(57, 23);
		this.RemoveImageButton.TabIndex = 8;
		this.RemoveImageButton.Text = "Remove";
		this.RemoveImageButton.UseVisualStyleBackColor = true;
		this.HammerComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.HammerComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.HammerComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.HammerComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HammerComboBox.FormattingEnabled = true;
		this.HammerComboBox.Location = new System.Drawing.Point(95, 131);
		this.HammerComboBox.Name = "HammerComboBox";
		this.HammerComboBox.Size = new System.Drawing.Size(121, 21);
		this.HammerComboBox.TabIndex = 4;
		this.MagazineComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.MagazineComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.MagazineComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.MagazineComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MagazineComboBox.FormattingEnabled = true;
		this.MagazineComboBox.Location = new System.Drawing.Point(95, 159);
		this.MagazineComboBox.Name = "MagazineComboBox";
		this.MagazineComboBox.Size = new System.Drawing.Size(121, 21);
		this.MagazineComboBox.TabIndex = 5;
		this.NotesGroupBox.Controls.Add(this.NotesTextBox);
		this.NotesGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.NotesGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.NotesGroupBox.Location = new System.Drawing.Point(12, 423);
		this.NotesGroupBox.Name = "NotesGroupBox";
		this.NotesGroupBox.Size = new System.Drawing.Size(926, 117);
		this.NotesGroupBox.TabIndex = 4;
		this.NotesGroupBox.TabStop = false;
		this.NotesGroupBox.Text = "Notes";
		this.NotesTextBox.AcceptsReturn = true;
		this.NotesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NotesTextBox.Location = new System.Drawing.Point(17, 23);
		this.NotesTextBox.Multiline = true;
		this.NotesTextBox.Name = "NotesTextBox";
		this.NotesTextBox.Size = new System.Drawing.Size(897, 82);
		this.NotesTextBox.TabIndex = 0;
		this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.OKButton.Location = new System.Drawing.Point(407, 557);
		this.OKButton.Margin = new System.Windows.Forms.Padding(2);
		this.OKButton.Name = "OKButton";
		this.OKButton.Size = new System.Drawing.Size(56, 19);
		this.OKButton.TabIndex = 5;
		this.OKButton.Text = "OK";
		this.OKButton.UseVisualStyleBackColor = true;
		this.FirearmDetailsGroupBox.Controls.Add(this.BarrelFinishComboBox);
		this.FirearmDetailsGroupBox.Controls.Add(this.BarrelFinishLabel);
		this.FirearmDetailsGroupBox.Controls.Add(this.ReceiverFinishComboBox);
		this.FirearmDetailsGroupBox.Controls.Add(this.ReceiverFinishLabel);
		this.FirearmDetailsGroupBox.Controls.Add(this.TypeComboBox);
		this.FirearmDetailsGroupBox.Controls.Add(label3);
		this.FirearmDetailsGroupBox.Controls.Add(this.ActionComboBox);
		this.FirearmDetailsGroupBox.Controls.Add(label4);
		this.FirearmDetailsGroupBox.Controls.Add(label5);
		this.FirearmDetailsGroupBox.Controls.Add(this.HammerComboBox);
		this.FirearmDetailsGroupBox.Controls.Add(this.MagazineComboBox);
		this.FirearmDetailsGroupBox.Controls.Add(label6);
		this.FirearmDetailsGroupBox.Controls.Add(this.CapacityTextBox);
		this.FirearmDetailsGroupBox.Controls.Add(label7);
		this.FirearmDetailsGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmDetailsGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.FirearmDetailsGroupBox.Location = new System.Drawing.Point(629, 210);
		this.FirearmDetailsGroupBox.Name = "FirearmDetailsGroupBox";
		this.FirearmDetailsGroupBox.Size = new System.Drawing.Size(334, 207);
		this.FirearmDetailsGroupBox.TabIndex = 2;
		this.FirearmDetailsGroupBox.TabStop = false;
		this.FirearmDetailsGroupBox.Text = "Firearm Details";
		this.BarrelFinishComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.BarrelFinishComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.BarrelFinishComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BarrelFinishComboBox.FormattingEnabled = true;
		this.BarrelFinishComboBox.Location = new System.Drawing.Point(95, 77);
		this.BarrelFinishComboBox.Name = "BarrelFinishComboBox";
		this.BarrelFinishComboBox.Size = new System.Drawing.Size(153, 21);
		this.BarrelFinishComboBox.Sorted = true;
		this.BarrelFinishComboBox.TabIndex = 2;
		this.BarrelFinishLabel.AutoSize = true;
		this.BarrelFinishLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BarrelFinishLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BarrelFinishLabel.Location = new System.Drawing.Point(23, 80);
		this.BarrelFinishLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BarrelFinishLabel.Name = "BarrelFinishLabel";
		this.BarrelFinishLabel.Size = new System.Drawing.Size(67, 13);
		this.BarrelFinishLabel.TabIndex = 60;
		this.BarrelFinishLabel.Text = "Barrel Finish:";
		this.ReceiverFinishComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ReceiverFinishComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.ReceiverFinishComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ReceiverFinishComboBox.FormattingEnabled = true;
		this.ReceiverFinishComboBox.Location = new System.Drawing.Point(95, 50);
		this.ReceiverFinishComboBox.Name = "ReceiverFinishComboBox";
		this.ReceiverFinishComboBox.Size = new System.Drawing.Size(153, 21);
		this.ReceiverFinishComboBox.Sorted = true;
		this.ReceiverFinishComboBox.TabIndex = 1;
		this.ReceiverFinishLabel.AutoSize = true;
		this.ReceiverFinishLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ReceiverFinishLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ReceiverFinishLabel.Location = new System.Drawing.Point(7, 53);
		this.ReceiverFinishLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ReceiverFinishLabel.Name = "ReceiverFinishLabel";
		this.ReceiverFinishLabel.Size = new System.Drawing.Size(83, 13);
		this.ReceiverFinishLabel.TabIndex = 58;
		this.ReceiverFinishLabel.Text = "Receiver Finish:";
		this.CapacityTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CapacityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CapacityTextBox.Location = new System.Drawing.Point(95, 185);
		this.CapacityTextBox.MaxLength = 3;
		this.CapacityTextBox.MaxValue = 0;
		this.CapacityTextBox.MinValue = 0;
		this.CapacityTextBox.Name = "CapacityTextBox";
		this.CapacityTextBox.Required = false;
		this.CapacityTextBox.Size = new System.Drawing.Size(44, 20);
		this.CapacityTextBox.TabIndex = 6;
		this.CapacityTextBox.Text = "0";
		this.CapacityTextBox.ToolTip = "";
		this.CapacityTextBox.Value = 0;
		this.TransferFeesTextBox.AllowDrop = true;
		this.TransferFeesTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TransferFeesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TransferFeesTextBox.Location = new System.Drawing.Point(115, 76);
		this.TransferFeesTextBox.MaxLength = 8;
		this.TransferFeesTextBox.MaxValue = 0.0;
		this.TransferFeesTextBox.MinValue = 0.0;
		this.TransferFeesTextBox.Name = "TransferFeesTextBox";
		this.TransferFeesTextBox.NumDecimals = 2;
		this.TransferFeesTextBox.Size = new System.Drawing.Size(60, 20);
		this.TransferFeesTextBox.TabIndex = 31;
		this.TransferFeesTextBox.Text = "0.00";
		this.TransferFeesTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TransferFeesTextBox.ToolTip = "";
		this.TransferFeesTextBox.Value = 0.0;
		this.TransferFeesTextBox.ZeroAllowed = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(10, 79);
		this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(100, 13);
		this.label1.TabIndex = 32;
		this.label1.Text = "Transfer Fees ($):";
		this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.OtherFeesTextBox.AllowDrop = true;
		this.OtherFeesTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.OtherFeesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.OtherFeesTextBox.Location = new System.Drawing.Point(115, 102);
		this.OtherFeesTextBox.MaxLength = 8;
		this.OtherFeesTextBox.MaxValue = 0.0;
		this.OtherFeesTextBox.MinValue = 0.0;
		this.OtherFeesTextBox.Name = "OtherFeesTextBox";
		this.OtherFeesTextBox.NumDecimals = 2;
		this.OtherFeesTextBox.Size = new System.Drawing.Size(60, 20);
		this.OtherFeesTextBox.TabIndex = 33;
		this.OtherFeesTextBox.Text = "0.00";
		this.OtherFeesTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.OtherFeesTextBox.ToolTip = "";
		this.OtherFeesTextBox.Value = 0.0;
		this.OtherFeesTextBox.ZeroAllowed = true;
		this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label8.Location = new System.Drawing.Point(10, 105);
		this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(100, 13);
		this.label8.TabIndex = 34;
		this.label8.Text = "Other Fees ($):";
		this.label8.TextAlign = System.Drawing.ContentAlignment.TopRight;
		base.AcceptButton = this.OKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.DetailCancelButton;
		base.ClientSize = new System.Drawing.Size(967, 601);
		base.ControlBox = false;
		base.Controls.Add(this.FirearmDetailsGroupBox);
		base.Controls.Add(this.OKButton);
		base.Controls.Add(this.NotesGroupBox);
		base.Controls.Add(this.FirearmImageGroupBox);
		base.Controls.Add(this.AcquisitionDetailsGroupBox);
		base.Controls.Add(this.FirearmNameLabel);
		base.Controls.Add(this.DetailCancelButton);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cFirearmDetailForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Firearm Details";
		((System.ComponentModel.ISupportInitialize)this.FirearmPictureBox).EndInit();
		this.AcquisitionDetailsGroupBox.ResumeLayout(false);
		this.AcquisitionDetailsGroupBox.PerformLayout();
		this.FirearmImageGroupBox.ResumeLayout(false);
		this.FirearmImageGroupBox.PerformLayout();
		this.NotesGroupBox.ResumeLayout(false);
		this.NotesGroupBox.PerformLayout();
		this.FirearmDetailsGroupBox.ResumeLayout(false);
		this.FirearmDetailsGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
