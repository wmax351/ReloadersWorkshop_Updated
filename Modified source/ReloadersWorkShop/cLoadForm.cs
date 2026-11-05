using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Controls;
using ReloadersWorkShop.Properties;

namespace ReloadersWorkShop;

public class cLoadForm : Form
{
	private const string cm_strFirearmTypeToolTip = "Type of firearm for which this load is designed.";

	private const string cm_strCaliberToolTip = "Caliber for which thisload is designed.";

	private const string cm_strBulletToolTip = "Bullet to be used for this load.";

	private const string cm_strCaseToolTip = "Case to be used for this load.";

	private const string cm_strPowderToolTip = "Powder to be used for this load.";

	private const string cm_strPrimerToolTip = "Primer to be used for this load.";

	private const string cm_strChargeListToolTip = "List of powder charges usable with the above components.";

	private const string cm_strAddChargeToolTip = "Add a new powder charge for this load.";

	private const string cm_strEditChargeToolTip = "Edit the selected powder charge.";

	private const string cm_strRemoveChargeToolTip = "Remove the selected powder charge.";

	private const string cm_strCopyChargeListToolTip = "Copy Charge Data from an existing Load.";

	private const string cm_strLoadOKButtonToolTip = "Click to add or update the load with the above data.";

	private const string cm_strLoadCancelButtonToolTip = "Click to cancel changes and return to the main window.";

	private cChargeListView m_ChargeListView;

	private bool m_fInitialized;

	private bool m_fPopulating;

	private cLoad m_Load;

	private cLoad m_OriginalLoad;

	private cDataFiles m_DataFiles;

	private bool m_fUserViewOnly;

	private bool m_fViewOnly;

	private Image m_CartridgeBitmap;

	private Image m_CartridgeDimensionsBitmap;

	private bool m_fChanged;

	private bool m_fAdd;

	private Bitmap m_BulletBitmap;

	private ToolTip m_FirearmTypeToolTip = new ToolTip();

	private ToolTip m_CaliberToolTip = new ToolTip();

	private ToolTip m_BulletToolTip = new ToolTip();

	private ToolTip m_PowderToolTip = new ToolTip();

	private ToolTip m_PrimerToolTip = new ToolTip();

	private ToolTip m_CaseToolTip = new ToolTip();

	private ToolTip m_ChargeListToolTip = new ToolTip();

	private ToolTip m_AddChargeToolTip = new ToolTip();

	private ToolTip m_EditChargeToolTip = new ToolTip();

	private ToolTip m_RemoveChargeToolTip = new ToolTip();

	private ToolTip m_CopyChargeListToolTip = new ToolTip();

	private ToolTip m_LoadOKButtonToolTip = new ToolTip();

	private ToolTip m_LoadCancelButtonToolTip = new ToolTip();

	private IContainer components;

	private ComboBox CaliberCombo;

	private GroupBox GeneralGroupBox;

	private GroupBox groupBox3;

	private ComboBox BulletCombo;

	private ComboBox PowderCombo;

	private ComboBox CaseCombo;

	private ComboBox PrimerCombo;

	private Button LoadOKButton;

	private Button LoadCancelButton;

	private Label label22;

	private PictureBox CartridgeImage;

	private PictureBox CartridgeDimensionsImage;

	private Label COLLabel;

	private PictureBox BulletImage;

	private GroupBox PowderChargeGroup;

	private Button RemoveChargeButton;

	private Button EditChargeButton;

	private Button AddChargeButton;

	private Label BulletCOLLabel;

	private Label MaxCOLLabel;

	private Label MaxCaseLengthLabel;

	private Label CaseLengthLabel;

	private Label PrimerCostLabel;

	private Label CaseCostLabel;

	private Label PowderCostLabel;

	private Label BulletCostLabel;

	private Label ErrorMessageLabel;

	private Label CartridgeCostLabel;

	private Button CopyChargeListButton;

	private Button ViewChargeButton;

	private cFirearmTypeCombo FirearmTypeCombo;

	private Label label3;

	private cIntegerValueTextBox CasesLoadedTextBox;

	private Label label2;

	private TextBox NotesTextBox;

	private CheckBox ArchivedCheckBox;

	public new cLoad Load => m_Load;

	public cLoadForm(cLoad Load, cDataFiles DataFiles, bool fViewOnly = false)
	{
		InitializeComponent();
		m_DataFiles = DataFiles;
		m_fUserViewOnly = fViewOnly;
		m_fViewOnly = fViewOnly;
		InitializeLoadMetadataControls();
		if (Load == null)
		{
			m_fAdd = true;
			if (m_fViewOnly)
			{
				return;
			}
			if (m_DataFiles.Preferences.LastLoad == null)
			{
				m_Load = new cLoad();
			}
			else
			{
				m_Load = new cLoad(m_DataFiles.Preferences.LastLoad);
				m_Load.Checked = false;
				m_Load.Bullet = null;
				m_Load.Powder = null;
				m_Load.Case = null;
				m_Load.Primer = null;
				m_Load.ChargeList.Clear();
			}
			Text = "Add Load";
			LoadOKButton.Text = "Add";
		}
		else
		{
			m_Load = new cLoad(Load);
			m_OriginalLoad = new cLoad(Load);
			if (!m_fViewOnly)
			{
				Text = "Edit Load";
				LoadOKButton.Text = "Update";
			}
			else
			{
				Text = "View Load";
				LoadOKButton.Visible = false;
				int num = Size.Width / 2 - LoadCancelButton.Width / 2;
				LoadCancelButton.Location = new Point(num, LoadCancelButton.Location.Y);
				LoadCancelButton.Text = "Close";
			}
		}
		NotesTextBox.Text = m_Load.Notes;
		ArchivedCheckBox.Checked = m_Load.Archived;
		SetClientSizeCore(GeneralGroupBox.Location.X + GeneralGroupBox.Width + 10, LoadCancelButton.Location.Y + LoadCancelButton.Height + 20);
		m_ChargeListView = new cChargeListView(m_DataFiles, m_Load);
		m_ChargeListView.Location = new Point(6, 20);
		m_ChargeListView.Size = new Size(PowderChargeGroup.Width - 12, AddChargeButton.Location.Y - m_ChargeListView.Location.Y - 6);
		m_ChargeListView.ListViewItemSorter = new cListViewChargeComparer(m_DataFiles.Preferences.ChargeSortColumn, m_DataFiles.Preferences.ChargeSortOrder);
		m_ChargeListView.Populate(m_Load, null);
		PowderChargeGroup.Controls.Add(m_ChargeListView);
		try
		{
			m_CartridgeDimensionsBitmap = Resources.CartridgeDimensions;
			CartridgeDimensionsImage.Image = m_CartridgeDimensionsBitmap;
		}
		catch
		{
		}
		m_ChargeListView.SelectedIndexChanged += OnChargeTestSelected;
		ViewChargeButton.Click += OnViewCharge;
		CasesLoadedTextBox.TextChanged += OnCasesLoadedChanged;
		if (!m_fUserViewOnly)
		{
			AddChargeButton.Click += OnAddCharge;
			EditChargeButton.Click += OnEditCharge;
			RemoveChargeButton.Click += OnRemoveCharge;
			CopyChargeListButton.Click += OnCopyChargeList;
			FirearmTypeCombo.SelectedIndexChanged += OnFirearmTypeSelected;
			CaliberCombo.SelectedIndexChanged += OnCaliberSelected;
			BulletCombo.SelectedIndexChanged += OnBulletSelected;
			PowderCombo.SelectedIndexChanged += OnPowderSelected;
			PrimerCombo.SelectedIndexChanged += OnPrimerSelected;
			CaseCombo.SelectedIndexChanged += OnCaseSelected;
			LoadOKButton.Click += OnOKClicked;
		}
		else
		{
			LoadOKButton.Visible = false;
		}
		cCaliber.CurrentFirearmType = m_Load.FirearmType;
		FirearmTypeCombo.Value = m_Load.FirearmType;
		PopulateCaliberCombo();
		SetBulletImage();
		SetCartridgeCost();
		SetCartridgeDimensions();
		SetCaseDimensions();
		SetCartridgeImage();
		m_fChanged = false;
		m_fInitialized = true;
		UpdateButtons();
		if (!m_fUserViewOnly)
		{
			FirearmTypeCombo.Focus();
		}
		else
		{
			LoadCancelButton.Focus();
		}
	}

	private void OnAddCharge(object sender, EventArgs args)
	{
		if (m_Load.ChargeList.Count != 0 || MessageBox.Show("Warning: Adding charge data to this load will lock the firearm type, caliber, and components for this load.  Make sure these are correct before adding charges.\n\nDo you wish to continue?", "Load Data Lock Verification", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
		{
			cLoad cLoad2 = new cLoad();
			cLoad2.Bullet = (cBullet)BulletCombo.SelectedItem;
			cLoad2.Caliber = (cCaliber)CaliberCombo.SelectedItem;
			cLoad2.Case = (cCase)CaseCombo.SelectedItem;
			cLoad2.ChargeList = new cChargeList(m_Load.ChargeList);
			cLoad2.FirearmType = (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex;
			cLoad2.Powder = (cPowder)PowderCombo.SelectedItem;
			cLoad2.Primer = (cPrimer)PrimerCombo.SelectedItem;
			cChargeForm cChargeForm2 = new cChargeForm(null, cLoad2, m_DataFiles);
			if (cChargeForm2.ShowDialog() == DialogResult.OK)
			{
				cCharge cCharge2 = new cCharge(cChargeForm2.Charge);
				m_Load.AddCharge(cCharge2);
				m_DataFiles.Preferences.LastCharge = new cCharge(cCharge2);
				m_ChargeListView.Populate(m_Load, cCharge2);
				m_fChanged = true;
				UpdateButtons();
			}
		}
	}

	private void OnBulletSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cBullet cBullet2 = (cBullet)BulletCombo.SelectedItem;
			if (m_Load.Bullet == null || m_Load.Bullet.CompareTo(cBullet2) != 0)
			{
				m_fChanged = true;
				m_Load.Bullet = cBullet2;
				SetBulletImage();
				SetCartridgeCost();
				SetCartridgeDimensions();
				SetCaseDimensions();
				PopulatePowderCombo();
				UpdateButtons();
			}
		}
	}

	private void OnCaliberSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cCaliber cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
			if (m_Load.Caliber == null || m_Load.Caliber.CompareTo(cCaliber2) != 0)
			{
				m_fChanged = true;
				m_Load.Caliber = cCaliber2;
				m_Load.Bullet = null;
				m_Load.Case = null;
				m_Load.Primer = null;
				COLLabel.Text = $"{m_Load.Caliber.MaxCOL:F3}\"";
				PopulateBulletCombo();
				SetCaseDimensions();
				SetCartridgeImage();
				SetCartridgeDimensions();
				UpdateButtons();
			}
		}
	}

	private void OnCaseSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cCase cCase2 = (cCase)CaseCombo.SelectedItem;
			if (m_Load.Case == null || m_Load.Case.CompareTo(cCase2) != 0)
			{
				m_fChanged = true;
				m_Load.Case = cCase2;
				m_ChargeListView.Populate(m_Load, null);
				SetCartridgeCost();
				UpdateButtons();
			}
		}
	}

	private void OnCasesLoadedChanged(object sender, EventArgs e)
	{
		SetCartridgeCost();
	}

	private void OnChargeTestSelected(object sender, EventArgs e)
	{
		if (!m_fInitialized || m_fPopulating)
		{
			UpdateButtons();
			return;
		}
		if (m_ChargeListView.SelectedItems.Count > 0)
		{
			m_DataFiles.Preferences.LastChargeSelected = (cCharge)m_ChargeListView.SelectedItems[0].Tag;
		}
		SetCartridgeCost();
		UpdateButtons();
	}

	protected void OnCopyChargeList(object sender, EventArgs args)
	{
		cCopyChargeListForm cCopyChargeListForm2 = new cCopyChargeListForm(new cLoad
		{
			FirearmType = (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex,
			Caliber = (cCaliber)CaliberCombo.SelectedItem,
			Bullet = (cBullet)BulletCombo.SelectedItem,
			Powder = (cPowder)PowderCombo.SelectedItem,
			Primer = (cPrimer)PrimerCombo.SelectedItem,
			Case = (cCase)CaseCombo.SelectedItem
		}, m_DataFiles);
		if (cCopyChargeListForm2.ShowDialog(this) == DialogResult.OK)
		{
			cLoad load = cCopyChargeListForm2.Load;
			m_Load.ChargeList = new cChargeList(load.ChargeList);
			m_ChargeListView.Populate(m_Load, null);
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void InitializeLoadMetadataControls()
	{
		NotesTextBox = new TextBox
		{
			Multiline = true,
			ScrollBars = ScrollBars.Vertical,
			MaxLength = 1000,
			Location = new Point(95, 106),
			Size = new Size(480, 70),
			TabIndex = 5,
			ReadOnly = m_fViewOnly
		};
		Label notesLabel = new Label
		{
			AutoSize = true,
			Location = new Point(40, 109),
			Text = "Notes:"
		};
		ArchivedCheckBox = new CheckBox
		{
			AutoSize = true,
			Location = new Point(585, 108),
			Text = "Archived",
			Enabled = !m_fViewOnly,
			TabIndex = 6
		};
		GeneralGroupBox.Height = 220;
		GeneralGroupBox.Controls.Add(NotesTextBox);
		GeneralGroupBox.Controls.Add(notesLabel);
		GeneralGroupBox.Controls.Add(ArchivedCheckBox);
		groupBox3.Location = new Point(groupBox3.Location.X, groupBox3.Location.Y + 80);
		PowderChargeGroup.Location = new Point(PowderChargeGroup.Location.X, PowderChargeGroup.Location.Y + 80);
		LoadOKButton.Location = new Point(LoadOKButton.Location.X, LoadOKButton.Location.Y + 80);
		LoadCancelButton.Location = new Point(LoadCancelButton.Location.X, LoadCancelButton.Location.Y + 80);
		CopyChargeListButton.Text = "Copy Load Data";
	}

	private void OnEditCharge(object sender, EventArgs e)
	{
		cCharge cCharge2 = null;
		if (m_ChargeListView.SelectedItems.Count > 0)
		{
			cCharge2 = (cCharge)m_ChargeListView.SelectedItems[0].Tag;
		}
		if (cCharge2 != null)
		{
			cChargeForm cChargeForm2 = new cChargeForm(cCharge2, m_Load, m_DataFiles);
			if (cChargeForm2.ShowDialog() == DialogResult.OK)
			{
				cCharge cCharge3 = new cCharge(cChargeForm2.Charge);
				m_Load.ChargeList.Remove(cCharge2);
				m_Load.ChargeList.AddCharge(cCharge3);
				m_fChanged = true;
				m_ChargeListView.Populate(m_Load, cCharge3);
			}
		}
	}

	private void OnFirearmTypeSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cFirearm.eFireArmType selectedIndex = (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex;
			if (m_Load.FirearmType != selectedIndex)
			{
				cCaliber.CurrentFirearmType = selectedIndex;
				m_Load.FirearmType = selectedIndex;
				m_Load.Caliber = null;
				m_Load.Bullet = null;
				m_Load.Powder = null;
				m_Load.Primer = null;
				m_Load.Case = null;
				PopulateCaliberCombo();
			}
			else
			{
				m_Load.FirearmType = selectedIndex;
			}
			m_fChanged = true;
			UpdateButtons();
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		if (!m_fViewOnly)
		{
			m_Load.FirearmType = (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex;
		}
		m_Load.Caliber = (cCaliber)CaliberCombo.SelectedItem;
		m_Load.Bullet = (cBullet)BulletCombo.SelectedItem;
		m_Load.Powder = (cPowder)PowderCombo.SelectedItem;
		m_Load.Case = (cCase)CaseCombo.SelectedItem;
		m_Load.Primer = (cPrimer)PrimerCombo.SelectedItem;
		m_Load.Notes = NotesTextBox.Text;
		m_Load.Archived = ArchivedCheckBox.Checked;
	}

	private void OnPowderSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cPowder cPowder2 = (cPowder)PowderCombo.SelectedItem;
			if (m_Load.Powder == null || m_Load.Powder.CompareTo(cPowder2) != 0)
			{
				m_fChanged = true;
				m_Load.Powder = cPowder2;
				PopulateCaseCombo();
				SetCartridgeCost();
				UpdateButtons();
			}
		}
	}

	private void OnPrimerSelected(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cPrimer cPrimer2 = (cPrimer)PrimerCombo.SelectedItem;
			if (m_Load.Primer == null || m_Load.Primer.CompareTo(cPrimer2) != 0)
			{
				m_fChanged = true;
				m_Load.Primer = cPrimer2;
				SetCartridgeCost();
				UpdateButtons();
			}
		}
	}

	private void OnRemoveCharge(object sender, EventArgs e)
	{
		if (m_ChargeListView.SelectedItems.Count == 0)
		{
			return;
		}
		ListViewItem listViewItem = m_ChargeListView.SelectedItems[0];
		cCharge cCharge2 = (cCharge)listViewItem.Tag;
		cChargeTest cChargeTest2 = null;
		if (cCharge2 == null || MessageBox.Show(this, "Are you sure you wish to delete the selected charge data?", "Deletion verification", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
		{
			return;
		}
		m_ChargeListView.Items.Remove(listViewItem);
		m_Load.ChargeList.Remove(cCharge2);
		foreach (cChargeTest test in cCharge2.TestList)
		{
			if (test.Source == listViewItem.SubItems[1].Text)
			{
				cChargeTest2 = test;
				break;
			}
		}
		if (cChargeTest2 != null)
		{
			cCharge2.TestList.Remove(cChargeTest2);
		}
		m_fChanged = true;
		UpdateButtons();
	}

	private void OnViewCharge(object sender, EventArgs e)
	{
		cCharge cCharge2 = null;
		if (m_ChargeListView.SelectedItems.Count > 0)
		{
			cCharge2 = (cCharge)m_ChargeListView.SelectedItems[0].Tag;
		}
		if (cCharge2 != null)
		{
			new cChargeForm(cCharge2, m_Load, m_DataFiles, fViewOnly: true).ShowDialog();
		}
	}

	private void PopulateBulletCombo()
	{
		m_fPopulating = true;
		BulletCombo.Items.Clear();
		if (!m_fViewOnly)
		{
			cBullet cBullet2 = null;
			foreach (cBullet bullet in m_DataFiles.BulletList)
			{
				if ((m_Load.Bullet != null && m_Load.Bullet.CompareTo(bullet) == 0) || ((bullet.CrossUse || bullet.FirearmType == (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex) && (!m_DataFiles.Preferences.HideUncheckedSupplies || bullet.Checked) && CaliberCombo.SelectedIndex >= 0 && bullet.HasCaliber((cCaliber)CaliberCombo.SelectedItem)))
				{
					BulletCombo.Items.Add(bullet);
					if (m_Load.Bullet != null && m_Load.Bullet.CompareTo(bullet) == 0)
					{
						cBullet2 = bullet;
					}
				}
			}
			if (cBullet2 == null)
			{
				if (BulletCombo.Items.Count > 0)
				{
					BulletCombo.SelectedIndex = 0;
				}
				else
				{
					BulletCombo.SelectedIndex = -1;
				}
			}
			else
			{
				BulletCombo.SelectedItem = cBullet2;
			}
			if (m_Load.Bullet == null && BulletCombo.SelectedIndex >= 0)
			{
				m_Load.Bullet = (cBullet)BulletCombo.SelectedItem;
			}
		}
		else
		{
			BulletCombo.Items.Clear();
			BulletCombo.Items.Add(Load.Bullet);
			BulletCombo.SelectedIndex = 0;
		}
		SetCartridgeDimensions();
		SetBulletImage();
		m_fPopulating = false;
		PopulatePowderCombo();
	}

	private void PopulateCaliberCombo()
	{
		m_fPopulating = true;
		cCaliber.CurrentFirearmType = m_Load.FirearmType;
		CaliberCombo.Items.Clear();
		if (!m_fViewOnly)
		{
			cCaliber cCaliber2 = null;
			foreach (cCaliber caliber in m_DataFiles.CaliberList)
			{
				if ((m_Load.Caliber != null && m_Load.Caliber.CompareTo(caliber) == 0) || (caliber.FirearmType == (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex && (!m_DataFiles.Preferences.HideUncheckedCalibers || caliber.Checked) && !caliber.Rimfire))
				{
					CaliberCombo.Items.Add(caliber);
					if (m_Load.Caliber != null && m_Load.Caliber.CompareTo(caliber) == 0)
					{
						cCaliber2 = caliber;
					}
				}
			}
			if (cCaliber2 == null)
			{
				if (CaliberCombo.Items.Count > 0)
				{
					CaliberCombo.SelectedIndex = 0;
				}
				else
				{
					CaliberCombo.SelectedIndex = -1;
				}
			}
			else
			{
				CaliberCombo.SelectedItem = cCaliber2;
			}
			if (m_Load.Caliber == null && CaliberCombo.SelectedIndex >= 0)
			{
				m_Load.Caliber = (cCaliber)CaliberCombo.SelectedItem;
			}
		}
		else
		{
			CaliberCombo.Items.Clear();
			CaliberCombo.Items.Add(Load.Caliber);
			CaliberCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		SetCartridgeImage();
		PopulateBulletCombo();
	}

	private void PopulateCaseCombo()
	{
		m_fPopulating = true;
		CaseCombo.Items.Clear();
		if (!m_fViewOnly)
		{
			cCase cCase2 = null;
			foreach (cCase @case in m_DataFiles.CaseList)
			{
				if ((m_Load.Case != null && m_Load.Case.CompareTo(@case) == 0) || (CaliberCombo.SelectedIndex >= 0 && @case.Caliber.CompareTo((cCaliber)CaliberCombo.SelectedItem) == 0 && (!m_DataFiles.Preferences.HideUncheckedSupplies || @case.Checked)))
				{
					CaseCombo.Items.Add(@case);
					if (m_Load.Case != null && m_Load.Case.CompareTo(@case) == 0)
					{
						cCase2 = @case;
					}
				}
			}
			if (cCase2 == null)
			{
				if (CaseCombo.Items.Count > 0)
				{
					CaseCombo.SelectedIndex = 0;
				}
				else
				{
					CaseCombo.SelectedIndex = -1;
				}
			}
			else
			{
				CaseCombo.SelectedItem = cCase2;
			}
			if (m_Load.Case == null && CaseCombo.SelectedIndex >= 0)
			{
				m_Load.Case = (cCase)CaseCombo.SelectedItem;
			}
		}
		else
		{
			CaseCombo.Items.Clear();
			CaseCombo.Items.Add(Load.Case);
			CaseCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulatePrimerCombo();
	}

	private void PopulatePowderCombo()
	{
		m_fPopulating = true;
		PowderCombo.Items.Clear();
		if (!m_fViewOnly)
		{
			cPowder cPowder2 = null;
			foreach (cPowder powder in m_DataFiles.PowderList)
			{
				if ((m_Load.Powder != null && m_Load.Powder.CompareTo(powder) == 0) || ((powder.CrossUse || (FirearmTypeCombo.SelectedIndex >= 0 && powder.FirearmType == (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex)) && (!m_DataFiles.Preferences.HideUncheckedSupplies || powder.Checked)))
				{
					PowderCombo.Items.Add(powder);
					if (m_Load.Powder != null && m_Load.Powder.CompareTo(powder) == 0)
					{
						cPowder2 = powder;
					}
				}
			}
			if (cPowder2 == null)
			{
				if (PowderCombo.Items.Count > 0)
				{
					PowderCombo.SelectedIndex = 0;
				}
				else
				{
					PowderCombo.SelectedIndex = -1;
				}
			}
			else
			{
				PowderCombo.SelectedItem = cPowder2;
			}
			if (m_Load.Powder == null && PowderCombo.SelectedIndex >= 0)
			{
				m_Load.Powder = (cPowder)PowderCombo.SelectedItem;
			}
		}
		else
		{
			PowderCombo.Items.Clear();
			PowderCombo.Items.Add(m_Load.Powder);
			PowderCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateCaseCombo();
	}

	private void PopulatePrimerCombo()
	{
		m_fPopulating = true;
		PrimerCombo.Items.Clear();
		if (!m_fViewOnly)
		{
			cPrimer cPrimer2 = null;
			cCaliber cCaliber2 = null;
			if (CaliberCombo.SelectedIndex >= 0)
			{
				cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
			}
			if (cCaliber2 != null)
			{
				cCaliber.CurrentFirearmType = cCaliber2.FirearmType;
				foreach (cPrimer primer in m_DataFiles.PrimerList)
				{
					if ((m_Load.Primer != null && m_Load.Primer.CompareTo(primer) == 0) || ((primer.CrossUse || primer.FirearmType == (cFirearm.eFireArmType)FirearmTypeCombo.SelectedIndex) && ((primer.Size == cPrimer.ePrimerSize.Small && cCaliber2.SmallPrimer) || (primer.Size == cPrimer.ePrimerSize.Large && cCaliber2.LargePrimer)) && ((cCaliber2.MagnumPrimer && primer.Magnum) || (!cCaliber2.MagnumPrimer && primer.Standard)) && (!m_DataFiles.Preferences.HideUncheckedSupplies || primer.Checked)))
					{
						PrimerCombo.Items.Add(primer);
						if (m_Load.Primer != null && m_Load.Primer.CompareTo(primer) == 0)
						{
							cPrimer2 = primer;
						}
					}
				}
			}
			if (cPrimer2 == null)
			{
				if (PrimerCombo.Items.Count > 0)
				{
					PrimerCombo.SelectedIndex = 0;
				}
				else
				{
					PrimerCombo.SelectedIndex = -1;
				}
			}
			else
			{
				PrimerCombo.SelectedItem = cPrimer2;
			}
			if (m_Load.Primer == null && PrimerCombo.SelectedIndex >= 0)
			{
				m_Load.Primer = (cPrimer)PrimerCombo.SelectedItem;
			}
		}
		else
		{
			PrimerCombo.Items.Clear();
			PrimerCombo.Items.Add(Load.Primer);
			PrimerCombo.SelectedIndex = 0;
		}
		m_ChargeListView.Populate(m_Load, null);
		m_fPopulating = false;
		UpdateButtons();
	}

	private void SetBulletImage()
	{
		if (m_Load.Bullet == null)
		{
			BulletImage.Image = null;
			return;
		}
		try
		{
			string filename = $"Images\\{m_Load.Bullet.Manufacturer} {m_Load.Bullet.PartNumber} Bullet.jpg";
			m_BulletBitmap = new Bitmap(filename);
			m_BulletBitmap.MakeTransparent(Color.White);
		}
		catch
		{
			m_BulletBitmap = null;
		}
		BulletImage.Image = m_BulletBitmap;
	}

	private void SetCartridgeCost()
	{
		double num = m_DataFiles.SupplyCostEach((cSupply)BulletCombo.SelectedItem);
		BulletCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{num:F3} ea.";
		double num2 = m_DataFiles.SupplyCostEach((cSupply)PowderCombo.SelectedItem);
		cCharge cCharge2 = null;
		if (m_ChargeListView.SelectedItems.Count > 0)
		{
			cCharge2 = (cCharge)m_ChargeListView.SelectedItems[0].Tag;
		}
		double num3 = 0.0;
		if (cCharge2 != null)
		{
			num3 = cCharge2.PowderWeight;
			num2 *= num3;
		}
		else
		{
			num2 = 0.0;
		}
		PowderCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{num2:F3} ea.";
		double num4 = m_DataFiles.SupplyCostEach((cSupply)PrimerCombo.SelectedItem);
		PrimerCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{num4:F3} ea.";
		double num5 = m_DataFiles.SupplyCostEach((cSupply)CaseCombo.SelectedItem);
		num5 /= (double)CasesLoadedTextBox.Value + 1.0;
		CaseCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{num5:F3} ea.";
		CartridgeCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{num + num2 + num5 + num4:F2}";
	}

	private void SetCartridgeDimensions()
	{
		if (m_Load.Bullet != null && m_Load.Caliber != null)
		{
			if (m_Load.Bullet.BulletCaliber(m_Load.Caliber) != null)
			{
				COLLabel.Text = $"{m_Load.Bullet.BulletCaliber(m_Load.Caliber).COL:F3}\"";
			}
			else
			{
				COLLabel.Text = $"{m_Load.Caliber.MaxCOL:F3}\" (Max)";
			}
		}
		else if (m_Load.Caliber != null)
		{
			COLLabel.Text = $"{m_Load.Caliber.MaxCOL:F3}\" (Max)";
		}
		else
		{
			COLLabel.Text = "?.???\"";
		}
	}

	private void SetCartridgeImage()
	{
		cCaliber cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
		string text = "";
		if (cCaliber2 != null)
		{
			try
			{
				text = $"Images/{cCaliber2.Name} Cartridge.jpg";
				m_CartridgeBitmap = new Bitmap(text);
			}
			catch
			{
				try
				{
					if (cCaliber2.FirearmType == cFirearm.eFireArmType.Rifle)
					{
						text = "Images/Rifle Cartridge.jpg";
					}
					else
					{
						text = ((!cCaliber2.Pistol) ? "Images/Revolver Cartridge.jpg" : "Images/Pistol Cartridge.jpg");
					}
					m_CartridgeBitmap = new Bitmap(text);
				}
				catch
				{
					m_CartridgeBitmap = null;
				}
			}
		}
		else
		{
			m_CartridgeBitmap = null;
		}
		CartridgeImage.Image = m_CartridgeBitmap;
	}

	private void SetCaseDimensions()
	{
		string text = "{0:F";
		text += $"{m_DataFiles.Preferences.DimensionDecimals:G0}";
		text += "} {1}";
		cCaliber cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
		if (m_Load.Caliber != null)
		{
			CaseLengthLabel.Text = string.Format(text, cDataFiles.StandardToMetric(m_Load.Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension), cDataFiles.MetricString(cDataFiles.eDataType.Dimension));
			MaxCaseLengthLabel.Text = string.Format(text, cDataFiles.StandardToMetric(m_Load.Caliber.MaxCaseLength, cDataFiles.eDataType.Dimension), cDataFiles.MetricString(cDataFiles.eDataType.Dimension));
			MaxCOLLabel.Text = string.Format(text, cDataFiles.StandardToMetric(m_Load.Caliber.MaxCOL, cDataFiles.eDataType.Dimension), cDataFiles.MetricString(cDataFiles.eDataType.Dimension));
		}
		else if (cCaliber2 != null)
		{
			CaseLengthLabel.Text = string.Format(text, cDataFiles.StandardToMetric(cCaliber2.CaseTrimLength, cDataFiles.eDataType.Dimension), cDataFiles.MetricString(cDataFiles.eDataType.Dimension));
			MaxCaseLengthLabel.Text = string.Format(text, cDataFiles.StandardToMetric(cCaliber2.MaxCaseLength, cDataFiles.eDataType.Dimension), cDataFiles.MetricString(cDataFiles.eDataType.Dimension));
			MaxCOLLabel.Text = string.Format(text, cDataFiles.StandardToMetric(cCaliber2.MaxCOL, cDataFiles.eDataType.Dimension), cDataFiles.MetricString(cDataFiles.eDataType.Dimension));
		}
		double num = 0.0;
		if (m_Load.Bullet != null && m_Load.Caliber != null)
		{
			num = m_Load.Bullet.BulletCaliber(m_Load.Caliber)?.COL ?? 0.0;
		}
		BulletCOLLabel.Text = ((num != 0.0) ? string.Format(text, cDataFiles.StandardToMetric(num, cDataFiles.eDataType.Dimension), cDataFiles.MetricString(cDataFiles.eDataType.Dimension)) : "?.???");
		if (num != 0.0)
		{
			COLLabel.Text = string.Format(text, cDataFiles.StandardToMetric(num, cDataFiles.eDataType.Dimension), cDataFiles.MetricString(cDataFiles.eDataType.Dimension));
		}
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_FirearmTypeToolTip.ShowAlways = true;
			m_FirearmTypeToolTip.RemoveAll();
			m_FirearmTypeToolTip.SetToolTip(FirearmTypeCombo, "Type of firearm for which this load is designed.");
			m_CaliberToolTip.ShowAlways = true;
			m_CaliberToolTip.RemoveAll();
			m_CaliberToolTip.SetToolTip(CaliberCombo, "Caliber for which thisload is designed.");
			m_BulletToolTip.ShowAlways = true;
			m_BulletToolTip.RemoveAll();
			m_BulletToolTip.SetToolTip(BulletCombo, "Bullet to be used for this load.");
			m_CaseToolTip.ShowAlways = true;
			m_CaseToolTip.RemoveAll();
			m_CaseToolTip.SetToolTip(CaseCombo, "Case to be used for this load.");
			m_PowderToolTip.ShowAlways = true;
			m_PowderToolTip.RemoveAll();
			m_PowderToolTip.SetToolTip(PowderCombo, "Powder to be used for this load.");
			m_PrimerToolTip.ShowAlways = true;
			m_PrimerToolTip.RemoveAll();
			m_PrimerToolTip.SetToolTip(PowderCombo, "Powder to be used for this load.");
			m_LoadOKButtonToolTip.ShowAlways = true;
			m_LoadOKButtonToolTip.RemoveAll();
			m_LoadOKButtonToolTip.SetToolTip(LoadOKButton, "Click to add or update the load with the above data.");
			m_LoadCancelButtonToolTip.ShowAlways = true;
			m_LoadCancelButtonToolTip.RemoveAll();
			m_LoadCancelButtonToolTip.SetToolTip(LoadCancelButton, "Click to cancel changes and return to the main window.");
			m_AddChargeToolTip.ShowAlways = true;
			m_AddChargeToolTip.RemoveAll();
			m_AddChargeToolTip.SetToolTip(AddChargeButton, "Add a new powder charge for this load.");
			m_EditChargeToolTip.ShowAlways = true;
			m_EditChargeToolTip.RemoveAll();
			m_EditChargeToolTip.SetToolTip(EditChargeButton, "Edit the selected powder charge.");
			m_RemoveChargeToolTip.ShowAlways = true;
			m_RemoveChargeToolTip.RemoveAll();
			m_RemoveChargeToolTip.SetToolTip(RemoveChargeButton, "Remove the selected powder charge.");
		}
	}

	private void UpdateButtons()
	{
		if (!m_fInitialized)
		{
			return;
		}
		bool enabled = m_fChanged;
		string text = "";
		bool flag = false;
		bool enabled2 = true;
		text = "Bullet to be used for this load.";
		if (BulletCombo.SelectedIndex < 0)
		{
			enabled = false;
			enabled2 = false;
			text += "\n\nYou must select a bullet for this load.";
		}
		else if (m_OriginalLoad != null && m_OriginalLoad.Bullet != (cBullet)BulletCombo.SelectedItem)
		{
			flag = true;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_BulletToolTip.SetToolTip(BulletCombo, text);
		}
		text = "Powder to be used for this load.";
		if (PowderCombo.SelectedIndex < 0)
		{
			enabled = false;
			enabled2 = false;
			text += "\n\nYou must select a powder for this load.";
		}
		else if (m_OriginalLoad != null && m_OriginalLoad.Powder != (cPowder)PowderCombo.SelectedItem)
		{
			flag = true;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_PowderToolTip.SetToolTip(PowderCombo, text);
		}
		text = "Case to be used for this load.";
		if (CaseCombo.SelectedIndex < 0)
		{
			enabled = false;
			enabled2 = false;
			text += "\n\nYou must select a case for this load.";
		}
		else if (m_OriginalLoad != null && m_OriginalLoad.Case != (cCase)CaseCombo.SelectedItem)
		{
			flag = true;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_CaseToolTip.SetToolTip(CaseCombo, text);
		}
		text = "Primer to be used for this load.";
		if (PrimerCombo.SelectedIndex < 0)
		{
			enabled = false;
			enabled2 = false;
			text += "\n\nYou must select a primer for this load.";
		}
		else if (m_OriginalLoad != null && m_OriginalLoad.Primer != (cPrimer)PrimerCombo.SelectedItem)
		{
			flag = true;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_PrimerToolTip.SetToolTip(PrimerCombo, text);
		}
		bool flag2 = false;
		if ((m_fAdd | flag) && FirearmTypeCombo.SelectedIndex >= 0 && CaliberCombo.SelectedIndex >= 0 && BulletCombo.SelectedIndex >= 0 && CaseCombo.SelectedIndex >= 0 && PowderCombo.SelectedIndex >= 0 && PrimerCombo.SelectedIndex >= 0)
		{
			foreach (cLoad load in m_DataFiles.LoadList)
			{
				if (FirearmTypeCombo.SelectedIndex == (int)load.FirearmType && (CaliberCombo.SelectedItem as cCaliber).CompareTo(load.Caliber) == 0 && (BulletCombo.SelectedItem as cBullet).CompareTo(load.Bullet) == 0 && (PowderCombo.SelectedItem as cPowder).CompareTo(load.Powder) == 0 && (CaseCombo.SelectedItem as cCase).CompareTo(load.Case) == 0 && (PrimerCombo.SelectedItem as cPrimer).CompareTo(load.Primer) == 0)
				{
					flag2 = true;
					enabled = false;
					text = "\n\nDuplicate loads are not allowed.";
					break;
				}
			}
		}
		text = "List of powder charges usable with the above components.";
		if (m_ChargeListView.Items.Count == 0)
		{
			enabled = false;
			m_ChargeListView.BackColor = Color.LightPink;
			text += "\n\nYou must add at least one powder charge for this load.";
		}
		else
		{
			m_ChargeListView.BackColor = SystemColors.Window;
		}
		if (m_DataFiles.Preferences.ToolTips)
		{
			m_ChargeListToolTip.SetToolTip(m_ChargeListView, text);
		}
		if (flag2)
		{
			AddChargeButton.Enabled = false;
			RemoveChargeButton.Enabled = false;
			ErrorMessageLabel.Text = "This load already exists in the database.  Duplicate loads are not allowed";
		}
		else
		{
			AddChargeButton.Enabled = enabled2;
			if (!m_fUserViewOnly)
			{
				int num = 0;
				bool flag3 = true;
				foreach (cBatch batch in m_DataFiles.BatchList)
				{
					if (batch.Load.CompareTo(m_Load) == 0)
					{
						num++;
					}
				}
				if (num > 0)
				{
					ErrorMessageLabel.Text = string.Format("This load is used in {0:N0} batch{1}.  Load components may not be modified.", num, (num != 1) ? "es" : "");
					m_fViewOnly = true;
					flag3 = false;
				}
				else
				{
					if (m_Load.ChargeList.Count > 0)
					{
						ErrorMessageLabel.Text = string.Format("This load has {0:N0} charge{1}.  Load components may not be modified once charge data has been entered.", m_Load.ChargeList.Count, (m_Load.ChargeList.Count != 1) ? "s" : "");
					}
					else
					{
						ErrorMessageLabel.Text = "";
					}
					flag3 = m_Load.ChargeList.Count == 0;
				}
				FirearmTypeCombo.Enabled = flag3;
				CaliberCombo.Enabled = flag3;
				BulletCombo.Enabled = flag3;
				PowderCombo.Enabled = flag3;
				PrimerCombo.Enabled = flag3;
				CaseCombo.Enabled = flag3;
			}
			else
			{
				ErrorMessageLabel.Visible = false;
				FirearmTypeCombo.Enabled = false;
			}
		}
		bool enabled3 = false;
		if (!flag2 && !m_fViewOnly)
		{
			if (m_ChargeListView.Items.Count == 0)
			{
				foreach (cLoad load2 in m_DataFiles.LoadList)
				{
					if (load2.ChargeList.Count > 0 && load2.Powder.CompareTo((cPowder)PowderCombo.SelectedItem) == 0)
					{
						enabled3 = true;
						break;
					}
				}
			}
			if (FirearmTypeCombo.SelectedIndex == -1 || CaliberCombo.SelectedIndex == -1 || BulletCombo.SelectedIndex == -1 || PowderCombo.SelectedIndex == -1 || CaseCombo.SelectedIndex == -1 || PrimerCombo.SelectedIndex == -1)
			{
				enabled3 = false;
			}
		}
		CopyChargeListButton.Enabled = enabled3;
		ViewChargeButton.Enabled = true;
		if (m_fUserViewOnly)
		{
			AddChargeButton.Enabled = false;
			EditChargeButton.Enabled = false;
			RemoveChargeButton.Enabled = false;
			if (m_ChargeListView.SelectedItems.Count == 0)
			{
				ViewChargeButton.Enabled = false;
			}
		}
		else if (m_ChargeListView.SelectedItems.Count == 0)
		{
			EditChargeButton.Enabled = false;
			ViewChargeButton.Enabled = false;
			RemoveChargeButton.Enabled = false;
		}
		else
		{
			cCharge cCharge2 = (cCharge)m_ChargeListView.SelectedItems[0].Tag;
			if (cCharge2 != null)
			{
				EditChargeButton.Enabled = true;
				ViewChargeButton.Enabled = true;
				RemoveChargeButton.Enabled = true;
				foreach (cBatch batch2 in m_DataFiles.BatchList)
				{
					if (batch2.Load.CompareTo(m_Load) == 0 && cCharge2.PowderWeight == batch2.PowderWeight)
					{
						RemoveChargeButton.Enabled = false;
						break;
					}
				}
			}
		}
		LoadOKButton.Enabled = enabled;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (components != null)
			{
				components.Dispose();
			}
			if (m_BulletBitmap != null)
			{
				m_BulletBitmap.Dispose();
			}
			if (m_CartridgeBitmap != null)
			{
				m_CartridgeBitmap.Dispose();
			}
			if (m_CartridgeDimensionsBitmap != null)
			{
				m_CartridgeDimensionsBitmap.Dispose();
			}
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.CaliberCombo = new System.Windows.Forms.ComboBox();
		this.GeneralGroupBox = new System.Windows.Forms.GroupBox();
		this.FirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.ErrorMessageLabel = new System.Windows.Forms.Label();
		this.BulletCOLLabel = new System.Windows.Forms.Label();
		this.MaxCOLLabel = new System.Windows.Forms.Label();
		this.MaxCaseLengthLabel = new System.Windows.Forms.Label();
		this.CaseLengthLabel = new System.Windows.Forms.Label();
		this.COLLabel = new System.Windows.Forms.Label();
		this.CartridgeDimensionsImage = new System.Windows.Forms.PictureBox();
		this.CartridgeImage = new System.Windows.Forms.PictureBox();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.label3 = new System.Windows.Forms.Label();
		this.CasesLoadedTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.CartridgeCostLabel = new System.Windows.Forms.Label();
		this.PrimerCostLabel = new System.Windows.Forms.Label();
		this.CaseCostLabel = new System.Windows.Forms.Label();
		this.PowderCostLabel = new System.Windows.Forms.Label();
		this.BulletCostLabel = new System.Windows.Forms.Label();
		this.BulletImage = new System.Windows.Forms.PictureBox();
		this.label22 = new System.Windows.Forms.Label();
		this.BulletCombo = new System.Windows.Forms.ComboBox();
		this.PowderCombo = new System.Windows.Forms.ComboBox();
		this.CaseCombo = new System.Windows.Forms.ComboBox();
		this.PrimerCombo = new System.Windows.Forms.ComboBox();
		this.LoadOKButton = new System.Windows.Forms.Button();
		this.LoadCancelButton = new System.Windows.Forms.Button();
		this.PowderChargeGroup = new System.Windows.Forms.GroupBox();
		this.ViewChargeButton = new System.Windows.Forms.Button();
		this.CopyChargeListButton = new System.Windows.Forms.Button();
		this.RemoveChargeButton = new System.Windows.Forms.Button();
		this.EditChargeButton = new System.Windows.Forms.Button();
		this.AddChargeButton = new System.Windows.Forms.Button();
		System.Windows.Forms.Label label = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label2 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label3 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label4 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label5 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label6 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label7 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label8 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label9 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label10 = new System.Windows.Forms.Label();
		this.GeneralGroupBox.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.CartridgeDimensionsImage).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CartridgeImage).BeginInit();
		this.groupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.BulletImage).BeginInit();
		this.PowderChargeGroup.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(52, 49);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label7";
		label.Size = new System.Drawing.Size(42, 13);
		label.TabIndex = 11;
		label.Text = "Caliber:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(22, 24);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label8";
		label2.Size = new System.Drawing.Size(71, 13);
		label2.TabIndex = 13;
		label2.Text = "Firearm Type:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(454, 98);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label14";
		label3.Size = new System.Drawing.Size(108, 13);
		label3.TabIndex = 27;
		label3.Text = "COAL with this Bullet:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(501, 73);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label6";
		label4.Size = new System.Drawing.Size(61, 13);
		label4.TabIndex = 21;
		label4.Text = "Max COAL:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(469, 49);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label4";
		label5.Size = new System.Drawing.Size(93, 13);
		label5.TabIndex = 18;
		label5.Text = "Max Case Length:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(469, 24);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label1";
		label6.Size = new System.Drawing.Size(93, 13);
		label6.TabIndex = 15;
		label6.Text = "Case Trim Length:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(18, 24);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label9";
		label7.Size = new System.Drawing.Size(36, 13);
		label7.TabIndex = 0;
		label7.Text = "Bullet:";
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.ForeColor = System.Drawing.SystemColors.ControlText;
		label8.Location = new System.Drawing.Point(9, 49);
		label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Name = "label10";
		label8.Size = new System.Drawing.Size(46, 13);
		label8.TabIndex = 2;
		label8.Text = "Powder:";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.ForeColor = System.Drawing.SystemColors.ControlText;
		label9.Location = new System.Drawing.Point(20, 73);
		label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label9.Name = "label11";
		label9.Size = new System.Drawing.Size(34, 13);
		label9.TabIndex = 4;
		label9.Text = "Case:";
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label10.ForeColor = System.Drawing.SystemColors.ControlText;
		label10.Location = new System.Drawing.Point(14, 98);
		label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label10.Name = "label12";
		label10.Size = new System.Drawing.Size(39, 13);
		label10.TabIndex = 6;
		label10.Text = "Primer:";
		this.CaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberCombo.FormattingEnabled = true;
		this.CaliberCombo.Location = new System.Drawing.Point(96, 46);
		this.CaliberCombo.Margin = new System.Windows.Forms.Padding(2);
		this.CaliberCombo.Name = "CaliberCombo";
		this.CaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.CaliberCombo.Sorted = true;
		this.CaliberCombo.TabIndex = 1;
		this.GeneralGroupBox.Controls.Add(this.FirearmTypeCombo);
		this.GeneralGroupBox.Controls.Add(this.ErrorMessageLabel);
		this.GeneralGroupBox.Controls.Add(this.BulletCOLLabel);
		this.GeneralGroupBox.Controls.Add(this.MaxCOLLabel);
		this.GeneralGroupBox.Controls.Add(this.MaxCaseLengthLabel);
		this.GeneralGroupBox.Controls.Add(this.CaseLengthLabel);
		this.GeneralGroupBox.Controls.Add(label3);
		this.GeneralGroupBox.Controls.Add(this.COLLabel);
		this.GeneralGroupBox.Controls.Add(this.CartridgeDimensionsImage);
		this.GeneralGroupBox.Controls.Add(this.CartridgeImage);
		this.GeneralGroupBox.Controls.Add(label4);
		this.GeneralGroupBox.Controls.Add(label5);
		this.GeneralGroupBox.Controls.Add(label6);
		this.GeneralGroupBox.Controls.Add(label);
		this.GeneralGroupBox.Controls.Add(this.CaliberCombo);
		this.GeneralGroupBox.Controls.Add(label2);
		this.GeneralGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.GeneralGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.GeneralGroupBox.Location = new System.Drawing.Point(10, 10);
		this.GeneralGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.GeneralGroupBox.Name = "GeneralGroupBox";
		this.GeneralGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.GeneralGroupBox.Size = new System.Drawing.Size(697, 140);
		this.GeneralGroupBox.TabIndex = 0;
		this.GeneralGroupBox.TabStop = false;
		this.GeneralGroupBox.Text = "General";
		this.FirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmTypeCombo.DropDownWidth = 115;
		this.FirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeCombo.FormattingEnabled = true;
		this.FirearmTypeCombo.IncludeAny = false;
		this.FirearmTypeCombo.IncludeShotgun = false;
		this.FirearmTypeCombo.Items.AddRange(new object[28]
		{
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle"
		});
		this.FirearmTypeCombo.Location = new System.Drawing.Point(96, 22);
		this.FirearmTypeCombo.Name = "FirearmTypeCombo";
		this.FirearmTypeCombo.ShowToolTips = true;
		this.FirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.FirearmTypeCombo.TabIndex = 0;
		this.FirearmTypeCombo.ToolTip = "";
		this.FirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.ErrorMessageLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ErrorMessageLabel.ForeColor = System.Drawing.Color.FromArgb(255, 128, 128);
		this.ErrorMessageLabel.Location = new System.Drawing.Point(9, 82);
		this.ErrorMessageLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.ErrorMessageLabel.Name = "ErrorMessageLabel";
		this.ErrorMessageLabel.Size = new System.Drawing.Size(256, 44);
		this.ErrorMessageLabel.TabIndex = 32;
		this.ErrorMessageLabel.Text = "Error Message Label";
		this.BulletCOLLabel.AutoSize = true;
		this.BulletCOLLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletCOLLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletCOLLabel.Location = new System.Drawing.Point(566, 98);
		this.BulletCOLLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletCOLLabel.Name = "BulletCOLLabel";
		this.BulletCOLLabel.Size = new System.Drawing.Size(67, 13);
		this.BulletCOLLabel.TabIndex = 31;
		this.BulletCOLLabel.Text = "Bullet COL";
		this.MaxCOLLabel.AutoSize = true;
		this.MaxCOLLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxCOLLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxCOLLabel.Location = new System.Drawing.Point(566, 73);
		this.MaxCOLLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxCOLLabel.Name = "MaxCOLLabel";
		this.MaxCOLLabel.Size = new System.Drawing.Size(58, 13);
		this.MaxCOLLabel.TabIndex = 30;
		this.MaxCOLLabel.Text = "Max COL";
		this.MaxCaseLengthLabel.AutoSize = true;
		this.MaxCaseLengthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.MaxCaseLengthLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MaxCaseLengthLabel.Location = new System.Drawing.Point(566, 49);
		this.MaxCaseLengthLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MaxCaseLengthLabel.Name = "MaxCaseLengthLabel";
		this.MaxCaseLengthLabel.Size = new System.Drawing.Size(105, 13);
		this.MaxCaseLengthLabel.TabIndex = 29;
		this.MaxCaseLengthLabel.Text = "Max Case Length";
		this.CaseLengthLabel.AutoSize = true;
		this.CaseLengthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaseLengthLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CaseLengthLabel.Location = new System.Drawing.Point(566, 24);
		this.CaseLengthLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CaseLengthLabel.Name = "CaseLengthLabel";
		this.CaseLengthLabel.Size = new System.Drawing.Size(78, 13);
		this.CaseLengthLabel.TabIndex = 28;
		this.CaseLengthLabel.Text = "Case Length";
		this.COLLabel.BackColor = System.Drawing.Color.White;
		this.COLLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.COLLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.COLLabel.Location = new System.Drawing.Point(376, 72);
		this.COLLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.COLLabel.Name = "COLLabel";
		this.COLLabel.Size = new System.Drawing.Size(74, 14);
		this.COLLabel.TabIndex = 26;
		this.COLLabel.Text = "0.000\"";
		this.COLLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.CartridgeDimensionsImage.BackColor = System.Drawing.SystemColors.Control;
		this.CartridgeDimensionsImage.BackgroundImage = ReloadersWorkShop.Properties.Resources.CartridgeDimensions;
		this.CartridgeDimensionsImage.ImageLocation = "";
		this.CartridgeDimensionsImage.Location = new System.Drawing.Point(375, 26);
		this.CartridgeDimensionsImage.Margin = new System.Windows.Forms.Padding(2);
		this.CartridgeDimensionsImage.Name = "CartridgeDimensionsImage";
		this.CartridgeDimensionsImage.Size = new System.Drawing.Size(75, 100);
		this.CartridgeDimensionsImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.CartridgeDimensionsImage.TabIndex = 25;
		this.CartridgeDimensionsImage.TabStop = false;
		this.CartridgeImage.BackColor = System.Drawing.SystemColors.Control;
		this.CartridgeImage.Location = new System.Drawing.Point(325, 26);
		this.CartridgeImage.Margin = new System.Windows.Forms.Padding(2);
		this.CartridgeImage.Name = "CartridgeImage";
		this.CartridgeImage.Size = new System.Drawing.Size(50, 100);
		this.CartridgeImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.CartridgeImage.TabIndex = 24;
		this.CartridgeImage.TabStop = false;
		this.groupBox3.Controls.Add(this.label3);
		this.groupBox3.Controls.Add(this.CasesLoadedTextBox);
		this.groupBox3.Controls.Add(this.label2);
		this.groupBox3.Controls.Add(this.CartridgeCostLabel);
		this.groupBox3.Controls.Add(this.PrimerCostLabel);
		this.groupBox3.Controls.Add(this.CaseCostLabel);
		this.groupBox3.Controls.Add(this.PowderCostLabel);
		this.groupBox3.Controls.Add(this.BulletCostLabel);
		this.groupBox3.Controls.Add(this.BulletImage);
		this.groupBox3.Controls.Add(this.label22);
		this.groupBox3.Controls.Add(this.BulletCombo);
		this.groupBox3.Controls.Add(label7);
		this.groupBox3.Controls.Add(label8);
		this.groupBox3.Controls.Add(this.PowderCombo);
		this.groupBox3.Controls.Add(label9);
		this.groupBox3.Controls.Add(this.CaseCombo);
		this.groupBox3.Controls.Add(label10);
		this.groupBox3.Controls.Add(this.PrimerCombo);
		this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox3.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox3.Location = new System.Drawing.Point(10, 154);
		this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox3.Size = new System.Drawing.Size(697, 128);
		this.groupBox3.TabIndex = 1;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "Load Components";
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(610, 101);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(34, 13);
		this.label3.TabIndex = 24;
		this.label3.Text = "times)";
		this.CasesLoadedTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CasesLoadedTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CasesLoadedTextBox.Location = new System.Drawing.Point(580, 98);
		this.CasesLoadedTextBox.MaxLength = 2;
		this.CasesLoadedTextBox.MaxValue = 0;
		this.CasesLoadedTextBox.MinValue = 0;
		this.CasesLoadedTextBox.Name = "CasesLoadedTextBox";
		this.CasesLoadedTextBox.Required = false;
		this.CasesLoadedTextBox.Size = new System.Drawing.Size(24, 20);
		this.CasesLoadedTextBox.TabIndex = 4;
		this.CasesLoadedTextBox.Text = "0";
		this.CasesLoadedTextBox.ToolTip = "";
		this.CasesLoadedTextBox.Value = 0;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label2.Location = new System.Drawing.Point(577, 79);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(74, 13);
		this.label2.TabIndex = 22;
		this.label2.Text = "(Cases loaded";
		this.CartridgeCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CartridgeCostLabel.Location = new System.Drawing.Point(565, 49);
		this.CartridgeCostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CartridgeCostLabel.Name = "CartridgeCostLabel";
		this.CartridgeCostLabel.Size = new System.Drawing.Size(99, 14);
		this.CartridgeCostLabel.TabIndex = 21;
		this.CartridgeCostLabel.Text = "0.00";
		this.CartridgeCostLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.PrimerCostLabel.AutoSize = true;
		this.PrimerCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.PrimerCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PrimerCostLabel.Location = new System.Drawing.Point(322, 98);
		this.PrimerCostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PrimerCostLabel.Name = "PrimerCostLabel";
		this.PrimerCostLabel.Size = new System.Drawing.Size(71, 13);
		this.PrimerCostLabel.TabIndex = 20;
		this.PrimerCostLabel.Text = "Primer Cost";
		this.CaseCostLabel.AutoSize = true;
		this.CaseCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CaseCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CaseCostLabel.Location = new System.Drawing.Point(322, 73);
		this.CaseCostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CaseCostLabel.Name = "CaseCostLabel";
		this.CaseCostLabel.Size = new System.Drawing.Size(64, 13);
		this.CaseCostLabel.TabIndex = 19;
		this.CaseCostLabel.Text = "Case Cost";
		this.PowderCostLabel.AutoSize = true;
		this.PowderCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderCostLabel.Location = new System.Drawing.Point(323, 49);
		this.PowderCostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PowderCostLabel.Name = "PowderCostLabel";
		this.PowderCostLabel.Size = new System.Drawing.Size(78, 13);
		this.PowderCostLabel.TabIndex = 18;
		this.PowderCostLabel.Text = "Powder Cost";
		this.BulletCostLabel.AutoSize = true;
		this.BulletCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletCostLabel.Location = new System.Drawing.Point(323, 24);
		this.BulletCostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletCostLabel.Name = "BulletCostLabel";
		this.BulletCostLabel.Size = new System.Drawing.Size(68, 13);
		this.BulletCostLabel.TabIndex = 17;
		this.BulletCostLabel.Text = "Bullet Cost";
		this.BulletImage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.BulletImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.BulletImage.Location = new System.Drawing.Point(427, 17);
		this.BulletImage.Margin = new System.Windows.Forms.Padding(2);
		this.BulletImage.Name = "BulletImage";
		this.BulletImage.Size = new System.Drawing.Size(100, 100);
		this.BulletImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.BulletImage.TabIndex = 16;
		this.BulletImage.TabStop = false;
		this.label22.AutoSize = true;
		this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label22.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.label22.Location = new System.Drawing.Point(561, 24);
		this.label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(117, 17);
		this.label22.TabIndex = 14;
		this.label22.Text = "Cartridge Cost:";
		this.BulletCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BulletCombo.DropDownWidth = 300;
		this.BulletCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletCombo.FormattingEnabled = true;
		this.BulletCombo.Location = new System.Drawing.Point(58, 22);
		this.BulletCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BulletCombo.Name = "BulletCombo";
		this.BulletCombo.Size = new System.Drawing.Size(250, 21);
		this.BulletCombo.TabIndex = 0;
		this.PowderCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.PowderCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderCombo.FormattingEnabled = true;
		this.PowderCombo.Location = new System.Drawing.Point(58, 46);
		this.PowderCombo.Margin = new System.Windows.Forms.Padding(2);
		this.PowderCombo.Name = "PowderCombo";
		this.PowderCombo.Size = new System.Drawing.Size(250, 21);
		this.PowderCombo.Sorted = true;
		this.PowderCombo.TabIndex = 1;
		this.CaseCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CaseCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaseCombo.FormattingEnabled = true;
		this.CaseCombo.Location = new System.Drawing.Point(58, 71);
		this.CaseCombo.Margin = new System.Windows.Forms.Padding(2);
		this.CaseCombo.Name = "CaseCombo";
		this.CaseCombo.Size = new System.Drawing.Size(250, 21);
		this.CaseCombo.Sorted = true;
		this.CaseCombo.TabIndex = 2;
		this.PrimerCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.PrimerCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PrimerCombo.FormattingEnabled = true;
		this.PrimerCombo.Location = new System.Drawing.Point(58, 95);
		this.PrimerCombo.Margin = new System.Windows.Forms.Padding(2);
		this.PrimerCombo.Name = "PrimerCombo";
		this.PrimerCombo.Size = new System.Drawing.Size(250, 21);
		this.PrimerCombo.Sorted = true;
		this.PrimerCombo.TabIndex = 3;
		this.LoadOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.LoadOKButton.Location = new System.Drawing.Point(289, 552);
		this.LoadOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.LoadOKButton.Name = "LoadOKButton";
		this.LoadOKButton.Size = new System.Drawing.Size(56, 19);
		this.LoadOKButton.TabIndex = 3;
		this.LoadOKButton.Text = "OK";
		this.LoadOKButton.UseVisualStyleBackColor = true;
		this.LoadCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.LoadCancelButton.Location = new System.Drawing.Point(374, 552);
		this.LoadCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.LoadCancelButton.Name = "LoadCancelButton";
		this.LoadCancelButton.Size = new System.Drawing.Size(56, 19);
		this.LoadCancelButton.TabIndex = 4;
		this.LoadCancelButton.Text = "Cancel";
		this.LoadCancelButton.UseVisualStyleBackColor = true;
		this.PowderChargeGroup.Controls.Add(this.ViewChargeButton);
		this.PowderChargeGroup.Controls.Add(this.CopyChargeListButton);
		this.PowderChargeGroup.Controls.Add(this.RemoveChargeButton);
		this.PowderChargeGroup.Controls.Add(this.EditChargeButton);
		this.PowderChargeGroup.Controls.Add(this.AddChargeButton);
		this.PowderChargeGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderChargeGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.PowderChargeGroup.Location = new System.Drawing.Point(10, 288);
		this.PowderChargeGroup.Margin = new System.Windows.Forms.Padding(2);
		this.PowderChargeGroup.Name = "PowderChargeGroup";
		this.PowderChargeGroup.Padding = new System.Windows.Forms.Padding(2);
		this.PowderChargeGroup.Size = new System.Drawing.Size(697, 249);
		this.PowderChargeGroup.TabIndex = 2;
		this.PowderChargeGroup.TabStop = false;
		this.PowderChargeGroup.Text = "Powder Charge Data";
		this.ViewChargeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ViewChargeButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ViewChargeButton.Location = new System.Drawing.Point(298, 216);
		this.ViewChargeButton.Margin = new System.Windows.Forms.Padding(2);
		this.ViewChargeButton.Name = "ViewChargeButton";
		this.ViewChargeButton.Size = new System.Drawing.Size(100, 19);
		this.ViewChargeButton.TabIndex = 2;
		this.ViewChargeButton.Text = "View Charge";
		this.ViewChargeButton.UseVisualStyleBackColor = true;
		this.CopyChargeListButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CopyChargeListButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CopyChargeListButton.Location = new System.Drawing.Point(536, 216);
		this.CopyChargeListButton.Margin = new System.Windows.Forms.Padding(2);
		this.CopyChargeListButton.Name = "CopyChargeListButton";
		this.CopyChargeListButton.Size = new System.Drawing.Size(100, 19);
		this.CopyChargeListButton.TabIndex = 4;
		this.CopyChargeListButton.Text = "Copy Charge List";
		this.CopyChargeListButton.UseVisualStyleBackColor = true;
		this.RemoveChargeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.RemoveChargeButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.RemoveChargeButton.Location = new System.Drawing.Point(417, 216);
		this.RemoveChargeButton.Margin = new System.Windows.Forms.Padding(2);
		this.RemoveChargeButton.Name = "RemoveChargeButton";
		this.RemoveChargeButton.Size = new System.Drawing.Size(100, 19);
		this.RemoveChargeButton.TabIndex = 3;
		this.RemoveChargeButton.Text = "Remove Charge";
		this.RemoveChargeButton.UseVisualStyleBackColor = true;
		this.EditChargeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.EditChargeButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.EditChargeButton.Location = new System.Drawing.Point(179, 216);
		this.EditChargeButton.Margin = new System.Windows.Forms.Padding(2);
		this.EditChargeButton.Name = "EditChargeButton";
		this.EditChargeButton.Size = new System.Drawing.Size(100, 19);
		this.EditChargeButton.TabIndex = 1;
		this.EditChargeButton.Text = "Edit Charge";
		this.EditChargeButton.UseVisualStyleBackColor = true;
		this.AddChargeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AddChargeButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AddChargeButton.Location = new System.Drawing.Point(60, 216);
		this.AddChargeButton.Margin = new System.Windows.Forms.Padding(2);
		this.AddChargeButton.Name = "AddChargeButton";
		this.AddChargeButton.Size = new System.Drawing.Size(100, 19);
		this.AddChargeButton.TabIndex = 0;
		this.AddChargeButton.Text = "Add Charge";
		this.AddChargeButton.UseVisualStyleBackColor = true;
		base.AcceptButton = this.LoadOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.LoadCancelButton;
		base.ClientSize = new System.Drawing.Size(702, 575);
		base.ControlBox = false;
		base.Controls.Add(this.PowderChargeGroup);
		base.Controls.Add(this.LoadCancelButton);
		base.Controls.Add(this.LoadOKButton);
		base.Controls.Add(this.groupBox3);
		base.Controls.Add(this.GeneralGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cLoadForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Load";
		this.GeneralGroupBox.ResumeLayout(false);
		this.GeneralGroupBox.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.CartridgeDimensionsImage).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CartridgeImage).EndInit();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.BulletImage).EndInit();
		this.PowderChargeGroup.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
