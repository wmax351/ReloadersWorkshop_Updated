using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Controls;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public partial class cBatchForm : Form
{
	private const string cm_strNumRoundsToolTip = "Number of rounds to be loaded.";

	private const string cm_strUserIDToolTip = "Optional user-defined, alpha-numeric ID for this batch.";

	private const string cm_strTimesFiredToolTip = "Number of times the cases in this batch have been fired previously.";

	private const string cm_strCOLToolTip = "Overall length of the cartridges loaded from the head of the case to the tip of the bullet.";

	private const string cm_strTrimLengthToolTip = "Trim length of the cases loaded.";

	private const string cm_strHeadSpaceToolTip = "Headspace of the cartridges loaded. If not known, enter 0.000.";

	private const string cm_strNeckSizeToolTip = "Neck diameter of the cartridges loaded. If not known, enter 0.000.";

	private const string cm_strNeckWallToolTip = "Neck wall thickness of the cases used for this batch. If not known, enter 0.000.";

	private const string cm_strCBTOToolTip = "Measurement of the cartridges from the case head to the Ogive of the bullet. If not known, enter 0.000.";

	private cBatchLoadListView m_BatchLoadListView;

	private cFirearm.eFireArmType m_eFirearmType = cFirearm.eFireArmType.None;

	private bool m_fAdd;

	private int m_nInitalRounds;

	private bool m_fViewOnly;

	private bool m_fUserViewOnly;

	private bool m_fInitialized;

	private bool m_fForceUpdate;

	private bool m_fPopulating;

	private cBatch m_Batch;

	private cDataFiles m_DataFiles;

	private rOCW m_rOCW;

	private IContainer components;

	private Button BatchOKButton;

	private Button BatchCancelButton;

	private GroupBox groupBox2;

	private Label BatchIDLabel;

	private DateTimePicker BatchDateTimePicker;

	private GroupBox groupBox4;

	private Label FirearmCBTOLabel;

	private Label FirearmCOLLabel;

	private ComboBox FirearmCombo;

	private GroupBox LoadDetailsGroup;

	private Label MuzzleVelocityLabel;

	private Label FillRatioLabel;

	private Label LoadCOLLabel;

	private ComboBox ChargeCombo;

	private GroupBox LoadDataGroupBox;

	private Label BatchCostLabel;

	private Label CartridgeCostLabel;

	private Label FirearmHeadSpaceLabel;

	private Label FirearmNeckLabel;

	private Label LoadCOLMeasurementLabel;

	private Label HeadspaceMeasurementLabel;

	private Label NeckSizeMeasurementLabel;

	private Label CBTOMeasurementLabel;

	private Label COLMeasurementLabel;

	private Label FirearmNeckMeasurementLabel;

	private Label FirearmCOLMeasurementLabel;

	private Label FirearmCBTOMeasurementLabel;

	private Label FirearmHeadSpaceMeasurementLabel;

	private Label FillRatioPctLabel;

	private Button TestDataButton;

	private Button PrintButton;

	private ComboBox PowderCombo;

	private ComboBox BulletCombo;

	private ComboBox CaliberCombo;

	private cFirearmTypeCombo FirearmTypeCombo;

	private cDoubleValueTextBox CaseTrimLengthTextBox;

	private cDoubleValueTextBox COALTextBox;

	private cDoubleValueTextBox CBTOTextBox;

	private cDoubleValueTextBox NeckSizeTextBox;

	private cIntegerValueTextBox TimesFiredTextBox;

	private cIntegerValueTextBox NumRoundsTextBox;

	private cDoubleValueTextBox HeadSpaceTextBox;

	private Label TrimLengthMeasurementLabel;

	private Label NeckTensionlabel;

	private Label TimesFiredLabel;

	private cDoubleValueTextBox NeckWallTextBox;

	private Label NeckWallMeasurementLabel;

	private cDoubleValueTextBox BulletDiameterTextBox;

	private Label BulletDiameterMeasurementLabel;

	private Label BatchLoadLabel;

	private Label NumRoundsRangeLabel;

	private Label PowderChargeMeasurementLabel;

	private RadioButton ExpandedNeckRadioButton;

	private RadioButton NeckSizedRadioButton;

	private RadioButton FullLengthSizedRadioButton;

	private CheckBox NeckTurnedCheckBox;

	private CheckBox AnnealedCheckBox;

	private CheckBox ModifiedBulletCheckBox;

	private cTextBox UserIDTextBox;

	private Label NotesLabel;

	private TextBox NotesTextBox;

	private cDoubleValueTextBox JumpTextBox;

	private CheckBox JumpSetCheckBox;

	private Label JumpLabel;

	private Label FirearmJumpMeasurementLabel;

	private Label FirearmJumpLabel;

	private Button FirearmTransferButton;

	private Label JumpMeasurementLabel;

	private Label PressureLabel;

	private cButton ViewChargeButton;

	private Label OCWLabel;

	private CheckBox OCWCheckBox;

	private Label PowderChargeLabel;

	private Label LoadCOALLabel;

	private Label LoadFillRatioLabel;

	private Label LoadMuzzleVelocityLabel;

	private Label LoadPressureLabel;

	private CheckBox GasCheckCheckBox;

	public cBatch Batch
	{
		get
		{
			return m_Batch;
		}
		set
		{
			m_Batch = value;
		}
	}

	public bool OCW => OCWCheckBox.Checked;

	public rOCW OCWSettings => m_rOCW;

	public cBatchForm(cBatch Batch, cDataFiles DataFiles, cFirearm.eFireArmType eFirearmType = cFirearm.eFireArmType.None, bool fViewOnly = false, bool fAdd = false)
	{
		Cursor = Cursors.WaitCursor;
		InitializeComponent();
		InitializeNotesEditor();
		InitializeExtraFields();
		m_DataFiles = DataFiles;
		m_eFirearmType = eFirearmType;
		m_fViewOnly = fViewOnly;
		m_fUserViewOnly = fViewOnly;
		NotesTextBox.ReadOnly = fViewOnly;
		TestDataButton.Click += OnTestDataClicked;
		PrintButton.Click += OnPrintClicked;
		BatchCancelButton.Click += OnCancelClicked;
		if ((Batch == null) | fAdd)
		{
			if (m_fUserViewOnly)
			{
				return;
			}
			BatchOKButton.Text = "Add";
			m_fAdd = true;
			if (Batch != null)
			{
				m_Batch = new cBatch(Batch);
			}
			else
			{
				m_Batch = new cBatch();
			}
			m_Batch.BatchID = m_DataFiles.Preferences.NextBatchID;
			m_Batch.OCWBatchID = 0;
			m_Batch.UserID = "";
			m_Batch.DateLoaded = DateTime.Today;
			m_Batch.TrackInventory = m_DataFiles.Preferences.TrackInventory;
			m_Batch.BatchTest = null;
			m_nInitalRounds = m_Batch.NumRounds;
			m_Batch.NumRounds = 0;
		}
		else
		{
			m_Batch = new cBatch(Batch);
			m_nInitalRounds = Batch.NumRounds;
		}
		SetClientSizeCore(LoadDataGroupBox.Location.X + LoadDataGroupBox.Width + 10, BatchCancelButton.Location.Y + BatchCancelButton.Height + 20);
		Initialize();
		SetStaticToolTips();
		FinishExtraFields();
		m_fInitialized = true;
		Cursor = Cursors.Default;
	}

	private void InitializeNotesEditor()
	{
		NotesLabel = new Label
		{
			AutoSize = true,
			ForeColor = SystemColors.ControlText,
			Location = new Point(10, 176),
			Text = "Notes:"
		};
		NotesTextBox = new TextBox
		{
			AcceptsReturn = true,
			Multiline = true,
			MaxLength = 1000,
			ReadOnly = m_fViewOnly || m_fUserViewOnly,
			ScrollBars = ScrollBars.Vertical,
			ForeColor = SystemColors.ControlText,
			Location = new Point(65, 172),
			Size = new Size(570, 70),
			TabIndex = 54
		};
		groupBox2.Height = 260;
		groupBox2.Controls.Add(NotesTextBox);
		groupBox2.Controls.Add(NotesLabel);
		int buttonOffset = groupBox2.Height - 176;
		BatchOKButton.Location = new Point(BatchOKButton.Location.X, BatchOKButton.Location.Y + buttonOffset);
		PrintButton.Location = new Point(PrintButton.Location.X, PrintButton.Location.Y + buttonOffset);
		BatchCancelButton.Location = new Point(BatchCancelButton.Location.X, BatchCancelButton.Location.Y + buttonOffset);
	}

	private void GetBatchData()
	{
		m_Batch.Load = (cLoad)m_BatchLoadListView.SelectedItems[0].Tag;
		cCharge cCharge2 = null;
		if (ChargeCombo.SelectedIndex >= 0)
		{
			cCharge2 = (cCharge)ChargeCombo.SelectedItem;
		}
		double powderWeight = 0.0;
		if (cCharge2 != null)
		{
			powderWeight = cCharge2.PowderWeight;
		}
		m_Batch.PowderWeight = powderWeight;
		if (FirearmCombo.Text != "Any Firearm")
		{
			m_Batch.Firearm = (cFirearm)FirearmCombo.SelectedItem;
		}
		else
		{
			m_Batch.Firearm = null;
		}
		string text = BatchIDLabel.Text;
		text = text.Trim();
		int num = text.IndexOf(' ');
		if (num > 0)
		{
			text = text.Substring(0, num);
		}
		int result = 0;
		int.TryParse(text, out result);
		if (result == 0)
		{
			Console.WriteLine("Here!");
		}
		m_Batch.BatchID = result;
		m_Batch.UserID = UserIDTextBox.Value;
		m_Batch.Notes = NotesTextBox.Text;
		GetExtraFieldData();
		m_Batch.DateLoaded = BatchDateTimePicker.Value;
		m_Batch.NumRounds = NumRoundsTextBox.Value;
		m_Batch.CaseTrimLength = cDataFiles.MetricToStandard(CaseTrimLengthTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Batch.COL = cDataFiles.MetricToStandard(COALTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Batch.CBTO = cDataFiles.MetricToStandard(CBTOTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Batch.JumpSet = JumpSetCheckBox.Checked;
		m_Batch.Jump = cDataFiles.MetricToStandard(JumpTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Batch.HeadSpace = cDataFiles.MetricToStandard(HeadSpaceTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Batch.BulletDiameter = cDataFiles.MetricToStandard(BulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Batch.NeckSize = cDataFiles.MetricToStandard(NeckSizeTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Batch.NeckWall = cDataFiles.MetricToStandard(NeckWallTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Batch.TimesFired = TimesFiredTextBox.Value;
		m_Batch.FullLengthSized = FullLengthSizedRadioButton.Checked;
		m_Batch.NeckSized = NeckSizedRadioButton.Checked;
		m_Batch.ExpandedNeck = ExpandedNeckRadioButton.Checked;
		m_Batch.GasCheck = GasCheckCheckBox.Checked;
		m_Batch.NeckTurned = NeckTurnedCheckBox.Checked;
		m_Batch.ModifiedBullet = ModifiedBulletCheckBox.Checked;
		m_Batch.Annealed = AnnealedCheckBox.Checked;
	}

	private void Initialize()
	{
		if (!m_fViewOnly && !m_fUserViewOnly)
		{
			BatchOKButton.Visible = true;
			if (m_fAdd)
			{
				BatchOKButton.Text = "Add";
			}
			else
			{
				BatchOKButton.Text = "Update";
			}
			int num = Size.Width / 2 - (BatchOKButton.Width + PrintButton.Width + BatchCancelButton.Width + 40) / 2;
			BatchOKButton.Location = new Point(num, BatchOKButton.Location.Y);
			num += BatchOKButton.Width + 20;
			PrintButton.Location = new Point(num, PrintButton.Location.Y);
			num += PrintButton.Width + 20;
			NumRoundsRangeLabel.Visible = m_Batch.TrackInventory && m_Batch.BatchTest == null;
			BatchCancelButton.Location = new Point(num, BatchCancelButton.Location.Y);
			BatchCancelButton.Text = "Cancel";
		}
		else
		{
			BatchOKButton.Visible = false;
			NumRoundsRangeLabel.Visible = false;
			int num2 = Size.Width / 2 - (PrintButton.Width + BatchCancelButton.Width + 20) / 2;
			PrintButton.Location = new Point(num2, PrintButton.Location.Y);
			num2 += PrintButton.Width + 20;
			BatchCancelButton.Location = new Point(num2, BatchCancelButton.Location.Y);
			BatchCancelButton.Text = "Close";
		}
		m_BatchLoadListView = new cBatchLoadListView(m_DataFiles, m_Batch, !m_fAdd);
		m_BatchLoadListView.Location = new Point(6, BatchLoadLabel.Location.Y + BatchLoadLabel.Height + 6);
		m_BatchLoadListView.Size = new Size(LoadDataGroupBox.Width - 12, LoadDetailsGroup.Location.Y - BatchLoadLabel.Location.Y - BatchLoadLabel.Height - 12);
		LoadDataGroupBox.Controls.Add(m_BatchLoadListView);
		if (!m_fViewOnly && !m_fUserViewOnly && !m_Batch.Archived)
		{
			BatchDateTimePicker.Enabled = m_Batch.BatchTest == null;
			NumRoundsTextBox.ReadOnly = m_Batch.BatchTest != null;
			CaseTrimLengthTextBox.ReadOnly = false;
			COALTextBox.ReadOnly = false;
			CBTOTextBox.ReadOnly = false;
			HeadSpaceTextBox.ReadOnly = false;
			TimesFiredTextBox.ReadOnly = false;
			NeckSizeTextBox.ReadOnly = false;
			NeckWallTextBox.ReadOnly = false;
			if (m_Batch.BatchTest == null)
			{
				FirearmTypeCombo.SelectedIndexChanged += OnFirearmTypeChanged;
				BulletCombo.SelectedIndexChanged += OnBulletChanged;
				CaliberCombo.SelectedIndexChanged += OnCaliberChanged;
				PowderCombo.SelectedIndexChanged += OnPowderChanged;
				ChargeCombo.SelectedIndexChanged += OnChargeChanged;
				FirearmCombo.SelectedIndexChanged += OnFirearmChanged;
				FirearmTransferButton.Click += OnFirearmTransferClicked;
				NumRoundsTextBox.TextChanged += OnNumRoundsTextChanged;
				m_BatchLoadListView.SelectedIndexChanged += OnLoadSelected;
				m_BatchLoadListView.DoubleClick += OnBatchLoadDoubleClicked;
			}
			if (m_fAdd)
			{
				OCWCheckBox.Enabled = true;
				OCWCheckBox.Click += OnOCWClicked;
			}
			else
			{
				OCWCheckBox.Checked = m_Batch.OCWBatchID != 0;
				OCWCheckBox.Enabled = false;
			}
			CaseTrimLengthTextBox.TextChanged += OnCaseTrimLengthTextChanged;
			COALTextBox.TextChanged += OnCOALTextChanged;
			CBTOTextBox.TextChanged += OnCBTOTextChanged;
			HeadSpaceTextBox.TextChanged += OnHeadSpaceTextChanged;
			BulletDiameterTextBox.TextChanged += OnBulletDiameterChanged;
			NeckSizeTextBox.TextChanged += OnNeckSizeTextChanged;
			NeckWallTextBox.TextChanged += OnNeckWallTextChanged;
			JumpSetCheckBox.Click += OnJumpSetClicked;
			JumpTextBox.TextChanged += OnJumpChanged;
			ViewChargeButton.Click += OnViewChargeClicked;
			TimesFiredTextBox.TextChanged += OnTimesFiredTextChanged;
			FullLengthSizedRadioButton.Click += OnFullLengthSizeClicked;
			NeckSizedRadioButton.Click += OnNeckSizedClicked;
			ExpandedNeckRadioButton.Click += OnExpandedNeckClicked;
			GasCheckCheckBox.Click += OnGasCheckClicked;
			NeckTurnedCheckBox.Click += OnNeckTurnedClicked;
			AnnealedCheckBox.Click += OnAnnealedClicked;
			ModifiedBulletCheckBox.Click += OnModifiedBulletClicked;
			BatchOKButton.Click += OnOKClicked;
		}
		else
		{
			FirearmTypeCombo.Enabled = false;
			BatchDateTimePicker.Enabled = false;
			NumRoundsTextBox.ReadOnly = true;
			CaseTrimLengthTextBox.ReadOnly = true;
			COALTextBox.ReadOnly = true;
			CBTOTextBox.ReadOnly = true;
			HeadSpaceTextBox.ReadOnly = true;
			BulletDiameterTextBox.ReadOnly = true;
			NeckSizeTextBox.ReadOnly = true;
			NeckWallTextBox.ReadOnly = true;
			TimesFiredTextBox.ReadOnly = true;
			FullLengthSizedRadioButton.Enabled = false;
			NeckSizedRadioButton.Enabled = false;
			ExpandedNeckRadioButton.Enabled = false;
			GasCheckCheckBox.Enabled = false;
			NeckTurnedCheckBox.Enabled = false;
			AnnealedCheckBox.Enabled = false;
			ModifiedBulletCheckBox.Enabled = false;
			NotesTextBox.ReadOnly = true;
		}
		bool flag = false;
		if (m_Batch != null && m_Batch.Load != null)
		{
			foreach (cFirearm firearm in m_DataFiles.FirearmList)
			{
				if (firearm.HasCaliber(m_Batch.Load.Caliber) && firearm.FirearmType == m_Batch.Load.FirearmType)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			TestDataButton.Enabled = false;
		}
		if (m_Batch.Load != null && m_Batch.Load.FirearmType != cFirearm.eFireArmType.None)
		{
			FirearmTypeCombo.Value = m_Batch.Load.FirearmType;
		}
		else
		{
			FirearmTypeCombo.Value = m_eFirearmType;
		}
		PopulateCaliberCombo();
		string text;
		if (m_fAdd)
		{
			text = "Add";
		}
		else
		{
			text = (m_fViewOnly ? "View" : "Edit");
		}
		text += " Batch";
		Text = text;
		SetInputParameters();
		if (m_fAdd)
		{
			SetBatchData();
		}
		UpdateButtons();
	}

	public static int OCWBatchCount(rOCW OCWSettings, cBatch Batch, cDataFiles DataFiles)
	{
		int num = 0;
		if (Batch != null && Batch.Load != null)
		{
			double num2 = Math.Round(OCWSettings.m_dChargeIncrement, DataFiles.Preferences.PowderWeightDecimals);
			if (num2 <= 0.0)
			{
				num2 = 0.2;
			}
			double num3 = OCWSettings.m_dStartCharge;
			cCharge maxCharge = Batch.Load.ChargeList.MaxCharge;
			if (maxCharge != null)
			{
				while (Math.Round(num3, DataFiles.Preferences.PowderWeightDecimals) <= Math.Round(maxCharge.PowderWeight, DataFiles.Preferences.PowderWeightDecimals))
				{
					num++;
					num3 = Math.Round(num3 += num2, DataFiles.Preferences.PowderWeightDecimals);
				}
			}
		}
		return num;
	}

	private void OnAnnealedClicked(object sender, EventArgs e)
	{
		if (!m_fViewOnly && !m_fUserViewOnly && !m_fPopulating)
		{
			AnnealedCheckBox.Checked = !AnnealedCheckBox.Checked;
			m_Batch.Annealed = AnnealedCheckBox.Checked;
			UpdateButtons();
		}
	}

	protected void OnBatchLoadDoubleClicked(object sender, EventArgs args)
	{
		if (m_fInitialized && m_BatchLoadListView.SelectedItems.Count > 0)
		{
			new cLoadForm((cLoad)m_BatchLoadListView.SelectedItems[0].Tag, m_DataFiles, fViewOnly: true).ShowDialog();
		}
	}

	private void OnBulletChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (BulletCombo.SelectedIndex > 0)
			{
				cBullet lastBatchLoadBulletSelected = (cBullet)BulletCombo.SelectedItem;
				m_DataFiles.Preferences.LastBatchLoadBulletSelected = lastBatchLoadBulletSelected;
			}
			PopulatePowderCombo();
		}
	}

	private void OnBulletDiameterChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Batch.BulletDiameter = cDataFiles.MetricToStandard(BulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
			SetNeckTension();
			UpdateButtons();
		}
	}

	private void OnCancelClicked(object sender, EventArgs e)
	{
		if (m_fForceUpdate)
		{
			OnOKClicked(sender, e);
			DialogResult = DialogResult.OK;
		}
	}

	private void OnCaliberChanged(object sender, EventArgs e)
	{
		if (!m_fInitialized || m_fPopulating)
		{
			return;
		}
		if (CaliberCombo.SelectedIndex > 0)
		{
			cCaliber cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
			m_DataFiles.Preferences.LastBatchLoadCaliberSelected = cCaliber2;
			if (m_Batch.Load != null && m_Batch.Load.Caliber.CompareTo(cCaliber2) != 0)
			{
				m_Batch.Load = null;
			}
		}
		PopulateBulletCombo();
		ApplyFieldVisibility();
	}

	private void OnCaseTrimLengthTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Batch.CaseTrimLength = cDataFiles.MetricToStandard(CaseTrimLengthTextBox.Value, cDataFiles.eDataType.Dimension);
			UpdateButtons();
		}
	}

	private void OnChargeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			cCharge cCharge2 = null;
			if (ChargeCombo.SelectedIndex >= 0)
			{
				cCharge2 = (cCharge)ChargeCombo.SelectedItem;
			}
			double powderWeight = 0.0;
			if (cCharge2 != null)
			{
				powderWeight = cCharge2.PowderWeight;
			}
			m_Batch.PowderWeight = powderWeight;
			PopulateLoadDetails();
			UpdateButtons();
		}
	}

	private void OnCOALTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Batch.COL = cDataFiles.MetricToStandard(COALTextBox.Value, cDataFiles.eDataType.Dimension);
			UpdateButtons();
		}
	}

	private void OnExpandedNeckClicked(object sender, EventArgs e)
	{
		if (!m_fViewOnly && !m_fUserViewOnly && !m_fPopulating)
		{
			ExpandedNeckRadioButton.Checked = !ExpandedNeckRadioButton.Checked;
			if (ExpandedNeckRadioButton.Checked)
			{
				FullLengthSizedRadioButton.Checked = false;
				NeckSizedRadioButton.Checked = false;
			}
			m_Batch.FullLengthSized = FullLengthSizedRadioButton.Checked;
			m_Batch.NeckSized = NeckSizedRadioButton.Checked;
			m_Batch.ExpandedNeck = ExpandedNeckRadioButton.Checked;
			UpdateButtons();
		}
	}

	private void OnFirearmChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (FirearmCombo.SelectedIndex > 0)
			{
				m_Batch.Firearm = (cFirearm)FirearmCombo.SelectedItem;
			}
			else
			{
				m_Batch.Firearm = null;
			}
			PopulateFirearmData();
			UpdateButtons();
		}
	}

	private void OnFirearmTransferClicked(object sender, EventArgs e)
	{
		if (FirearmCombo.SelectedIndex > 0)
		{
			cFirearm firearm = m_Batch.Firearm;
			if (firearm != null)
			{
				if (FirearmHeadSpaceLabel.Text != "N/A")
				{
					m_Batch.HeadSpace = firearm.HeadSpace;
				}
				if (FirearmNeckLabel.Text != "N/A")
				{
					m_Batch.NeckSize = firearm.Neck;
				}
				foreach (cFirearmBullet firearmBullet in firearm.FirearmBulletList)
				{
					if (firearmBullet.Bullet.CompareTo(m_Batch.Load.Bullet) == 0)
					{
						if (FirearmCOLLabel.Text != "N/A")
						{
							double result = 0.0;
							double.TryParse(FirearmCOLLabel.Text, out result);
							m_Batch.COL = cDataFiles.MetricToStandard(result, cDataFiles.eDataType.Dimension);
						}
						if (FirearmCBTOLabel.Text != "N/A")
						{
							m_Batch.CBTO = firearmBullet.CBTO;
						}
						if (FirearmJumpLabel.Text != "N/A")
						{
							m_Batch.Jump = firearmBullet.Jump;
						}
						break;
					}
				}
			}
		}
		PopulateBatchData();
		UpdateButtons();
	}

	private void OnFirearmTypeChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (FirearmTypeCombo.Value == cFirearm.eFireArmType.Rifle)
			{
				FullLengthSizedRadioButton.Enabled = true;
				NeckSizedRadioButton.Enabled = true;
				ExpandedNeckRadioButton.Enabled = true;
				FullLengthSizedRadioButton.Checked = m_Batch.FullLengthSized;
				NeckSizedRadioButton.Checked = m_Batch.NeckSized;
				ExpandedNeckRadioButton.Checked = m_Batch.ExpandedNeck;
			}
			else
			{
				FullLengthSizedRadioButton.Enabled = false;
				NeckSizedRadioButton.Enabled = false;
				ExpandedNeckRadioButton.Enabled = false;
				FullLengthSizedRadioButton.Checked = false;
				NeckSizedRadioButton.Checked = false;
				ExpandedNeckRadioButton.Checked = false;
			}
			if (m_Batch.Load != null && m_Batch.Load.FirearmType != FirearmTypeCombo.Value)
			{
				m_Batch.Load = null;
			}
			PopulateCaliberCombo();
		}
	}

	private void OnFullLengthSizeClicked(object sender, EventArgs e)
	{
		if (!m_fViewOnly && !m_fUserViewOnly && !m_fPopulating)
		{
			FullLengthSizedRadioButton.Checked = !FullLengthSizedRadioButton.Checked;
			if (FullLengthSizedRadioButton.Checked)
			{
				NeckSizedRadioButton.Checked = false;
				ExpandedNeckRadioButton.Checked = false;
			}
			m_Batch.FullLengthSized = FullLengthSizedRadioButton.Checked;
			m_Batch.NeckSized = NeckSizedRadioButton.Checked;
			m_Batch.ExpandedNeck = ExpandedNeckRadioButton.Checked;
			UpdateButtons();
		}
	}

	private void OnGasCheckClicked(object sender, EventArgs e)
	{
		if (!m_fViewOnly && !m_fUserViewOnly && !m_fPopulating)
		{
			GasCheckCheckBox.Checked = !GasCheckCheckBox.Checked;
			m_Batch.GasCheck = GasCheckCheckBox.Checked;
			UpdateButtons();
		}
	}

	private void OnHeadSpaceTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Batch.HeadSpace = cDataFiles.MetricToStandard(HeadSpaceTextBox.Value, cDataFiles.eDataType.Dimension);
			UpdateButtons();
		}
	}

	private void OnJumpChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fViewOnly && !m_fUserViewOnly && !m_fPopulating)
		{
			m_Batch.JumpSet = JumpSetCheckBox.Checked;
			m_Batch.Jump = cDataFiles.MetricToStandard(JumpTextBox.Value, cDataFiles.eDataType.Dimension);
			UpdateButtons();
		}
	}

	private void OnJumpSetClicked(object sender, EventArgs e)
	{
		if (!m_fViewOnly && !m_fUserViewOnly && !m_fPopulating)
		{
			m_Batch.JumpSet = JumpSetCheckBox.Checked;
			UpdateButtons();
		}
	}

	private void OnLoadSelected(object sender, EventArgs e)
	{
		if (m_Batch.Load == null || (m_fInitialized && !m_fPopulating && !m_BatchLoadListView.Populating))
		{
			SetBatchData();
			SetBatchData();
			PopulateChargeCombo();
			ApplyFieldVisibility();
			if (m_fAdd)
			if (m_fAdd)
			{
				OCWCheckBox.Checked = false;
				m_rOCW.m_dStartCharge = 0.0;
			}
			UpdateButtons();
		}
	}

	private void OnModifiedBulletClicked(object sender, EventArgs e)
	{
		if (!m_fViewOnly && !m_fUserViewOnly && !m_fPopulating)
		{
			ModifiedBulletCheckBox.Checked = !ModifiedBulletCheckBox.Checked;
			m_Batch.ModifiedBullet = ModifiedBulletCheckBox.Checked;
			UpdateButtons();
		}
	}

	private void OnNeckSizedClicked(object sender, EventArgs e)
	{
		if (!m_fViewOnly && !m_fUserViewOnly && !m_fPopulating)
		{
			NeckSizedRadioButton.Checked = !NeckSizedRadioButton.Checked;
			if (NeckSizedRadioButton.Checked)
			{
				ExpandedNeckRadioButton.Checked = false;
				FullLengthSizedRadioButton.Checked = false;
			}
			m_Batch.FullLengthSized = FullLengthSizedRadioButton.Checked;
			m_Batch.NeckSized = NeckSizedRadioButton.Checked;
			m_Batch.ExpandedNeck = ExpandedNeckRadioButton.Checked;
			UpdateButtons();
		}
	}

	private void OnNeckSizeTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Batch.NeckSize = cDataFiles.MetricToStandard(NeckSizeTextBox.Value, cDataFiles.eDataType.Dimension);
			SetNeckTension();
			UpdateButtons();
		}
	}

	private void OnNeckTurnedClicked(object sender, EventArgs e)
	{
		if (!m_fViewOnly && !m_fUserViewOnly && !m_fPopulating)
		{
			NeckTurnedCheckBox.Checked = !NeckTurnedCheckBox.Checked;
			m_Batch.NeckTurned = NeckTurnedCheckBox.Checked;
			UpdateButtons();
		}
	}

	private void OnNeckWallTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Batch.NeckWall = cDataFiles.MetricToStandard(NeckWallTextBox.Value, cDataFiles.eDataType.Dimension);
			SetNeckTension();
			UpdateButtons();
		}
	}

	private void OnNumRoundsTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Batch.NumRounds = NumRoundsTextBox.Value;
			SetCosts();
			UpdateButtons();
		}
	}

	private void OnOCWClicked(object sender, EventArgs e)
	{
		if (m_fAdd)
		{
			string text = "Add ";
			text = ((!OCWCheckBox.Checked) ? (text + "Batch") : (text + "OCW Batches"));
			Text = text;
		}
		UpdateButtons();
	}

	private void OnCBTOTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Batch.CBTO = cDataFiles.MetricToStandard(CBTOTextBox.Value, cDataFiles.eDataType.Dimension);
			UpdateButtons();
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		GetBatchData();
		if (m_fAdd)
		{
			m_DataFiles.Preferences.NextBatchID++;
			m_Batch.TrackInventory = m_DataFiles.Preferences.TrackInventory;
		}
	}

	private void OnPowderChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			if (PowderCombo.SelectedIndex > 0)
			{
				cPowder lastBatchLoadPowderSelected = (cPowder)PowderCombo.SelectedItem;
				m_DataFiles.Preferences.LastBatchLoadPowderSelected = lastBatchLoadPowderSelected;
			}
			PopulateLoadListView();
		}
	}

	private void OnPrintClicked(object sender, EventArgs e)
	{
		GetBatchData();
		Cursor = Cursors.WaitCursor;
		cBatchPrintForm cBatchPrintForm2 = new cBatchPrintForm(new cBatchList { m_Batch }, m_DataFiles);
		Cursor = Cursors.Default;
		cBatchPrintForm2.ShowDialog();
	}

	private void OnTestDataClicked(object sender, EventArgs e)
	{
		cBatchTestForm cBatchTestForm2 = new cBatchTestForm(m_Batch, m_DataFiles, m_fUserViewOnly);
		DialogResult dialogResult = cBatchTestForm2.ShowDialog();
		if (dialogResult == DialogResult.Ignore)
		{
			m_Batch.BatchTest = null;
			foreach (cCharge charge in m_Batch.Load.ChargeList)
			{
				bool flag;
				do
				{
					flag = false;
					foreach (cChargeTest test in charge.TestList)
					{
						if (test.BatchTest && test.BatchID == m_Batch.BatchID)
						{
							charge.TestList.Remove(test);
							flag = true;
							break;
						}
					}
				}
				while (flag);
			}
			if (!m_fUserViewOnly && m_fViewOnly)
			{
				m_fForceUpdate = true;
			}
			m_fViewOnly = m_fUserViewOnly;
			Initialize();
		}
		if (dialogResult != DialogResult.OK)
		{
			return;
		}
		m_Batch.BatchTest = new cBatchTest(cBatchTestForm2.BatchTest);
		cChargeTest cChargeTest2 = null;
		cCharge cCharge2 = null;
		foreach (cCharge charge2 in m_Batch.Load.ChargeList)
		{
			if (charge2.PowderWeight != m_Batch.PowderWeight)
			{
				continue;
			}
			cCharge2 = charge2;
			foreach (cChargeTest test2 in charge2.TestList)
			{
				if (test2.BatchID == m_Batch.BatchID)
				{
					cChargeTest2 = test2;
					break;
				}
			}
		}
		if (cCharge2 != null)
		{
			if (cChargeTest2 == null)
			{
				cChargeTest2 = new cChargeTest();
				cCharge2.TestList.Add(cChargeTest2);
			}
			cChargeTest2.Copy(m_Batch.BatchTest);
		}
		if (!m_fUserViewOnly && !m_fViewOnly && m_Batch.BatchTest != null)
		{
			m_fForceUpdate = true;
		}
		Initialize();
	}

	private void OnTimesFiredTextChanged(object sender, EventArgs e)
	{
		if (m_fInitialized && !m_fPopulating)
		{
			m_Batch.TimesFired = TimesFiredTextBox.Value;
			SetCosts();
			UpdateButtons();
		}
	}

	private void OnViewChargeClicked(object sender, EventArgs e)
	{
		if (!m_fAdd || !OCWCheckBox.Checked)
		{
			cCharge cCharge2 = null;
			if (ChargeCombo.SelectedIndex >= 0)
			{
				cCharge2 = (cCharge)ChargeCombo.SelectedItem;
			}
			if (cCharge2 != null && m_Batch.Load != null)
			{
				new cChargeForm(cCharge2, m_Batch.Load, m_DataFiles, fViewOnly: true).ShowDialog();
			}
		}
		else
		{
			cOCWForm cOCWForm2 = new cOCWForm(m_DataFiles, m_rOCW, m_Batch);
			if (cOCWForm2.ShowDialog() == DialogResult.OK)
			{
				m_rOCW.Copy(cOCWForm2.OCWSettings);
				UpdateButtons();
			}
		}
	}

	private void PopulateBatchData()
	{
		m_fPopulating = true;
		BatchIDLabel.Text = m_Batch.BatchIDString;
		UserIDTextBox.Value = (string.IsNullOrEmpty(m_Batch.UserID) ? "" : m_Batch.UserID);
		NotesTextBox.Text = m_Batch.Notes;
		PopulateExtraFieldData();
		BatchDateTimePicker.Value = m_Batch.DateLoaded;
		NumRoundsTextBox.Value = m_Batch.NumRounds;
		if (m_Batch.Load != null && m_Batch.Load.Caliber != null)
		{
			CaseTrimLengthTextBox.MinValue = cDataFiles.StandardToMetric(m_Batch.Load.Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension);
			CaseTrimLengthTextBox.MaxValue = cDataFiles.StandardToMetric(m_Batch.Load.Caliber.MaxCaseLength, cDataFiles.eDataType.Dimension);
			COALTextBox.MinValue = cDataFiles.StandardToMetric(m_Batch.Load.Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension);
			COALTextBox.MaxValue = cDataFiles.StandardToMetric(m_Batch.Load.Caliber.MaxCOL, cDataFiles.eDataType.Dimension);
			CBTOTextBox.MinValue = (m_fViewOnly ? 0.0 : COALTextBox.MinValue);
			CBTOTextBox.MaxValue = COALTextBox.MaxValue;
		}
		CaseTrimLengthTextBox.Value = cDataFiles.StandardToMetric(m_Batch.CaseTrimLength, cDataFiles.eDataType.Dimension);
		COALTextBox.Value = cDataFiles.StandardToMetric(m_Batch.COL, cDataFiles.eDataType.Dimension);
		CBTOTextBox.Value = cDataFiles.StandardToMetric(m_Batch.CBTO, cDataFiles.eDataType.Dimension);
		NeckSizeTextBox.Value = cDataFiles.StandardToMetric(m_Batch.NeckSize, cDataFiles.eDataType.Dimension);
		TimesFiredTextBox.Value = m_Batch.TimesFired;
		HeadSpaceTextBox.Value = cDataFiles.StandardToMetric(m_Batch.HeadSpace, cDataFiles.eDataType.Dimension);
		FullLengthSizedRadioButton.Checked = m_Batch.FullLengthSized;
		NeckSizedRadioButton.Checked = m_Batch.NeckSized;
		ExpandedNeckRadioButton.Checked = m_Batch.ExpandedNeck;
		GasCheckCheckBox.Checked = m_Batch.GasCheck;
		NeckTurnedCheckBox.Checked = m_Batch.NeckTurned;
		AnnealedCheckBox.Checked = m_Batch.Annealed;
		ModifiedBulletCheckBox.Checked = m_Batch.ModifiedBullet;
		JumpSetCheckBox.Checked = m_Batch.JumpSet;
		JumpTextBox.Value = cDataFiles.StandardToMetric(m_Batch.Jump, cDataFiles.eDataType.Dimension);
		if (m_Batch.BulletDiameter != 0.0)
		{
			BulletDiameterTextBox.Value = cDataFiles.StandardToMetric(m_Batch.BulletDiameter, cDataFiles.eDataType.Dimension);
		}
		else
		{
			if (m_Batch.Load != null && m_Batch.Load.Bullet != null)
			{
				BulletDiameterTextBox.Value = cDataFiles.StandardToMetric(m_Batch.Load.Bullet.Diameter, cDataFiles.eDataType.Dimension);
			}
			else
			{
				BulletDiameterTextBox.Value = 0.0;
			}
			m_Batch.BulletDiameter = cDataFiles.MetricToStandard(BulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
		}
		NeckWallTextBox.Value = cDataFiles.StandardToMetric(m_Batch.NeckWall, cDataFiles.eDataType.Dimension);
		SetNeckTension();
		int num = 10000;
		if (m_Batch.TrackInventory)
		{
			if (m_Batch.Load != null)
			{
				if (m_Batch.Load.Bullet != null && (double)num > m_Batch.Load.Bullet.QuantityOnHand + (double)m_nInitalRounds)
				{
					num = (int)m_Batch.Load.Bullet.QuantityOnHand + m_nInitalRounds;
				}
				if (m_Batch.Load.Case != null && (double)num > m_Batch.Load.Case.QuantityOnHand + (double)m_nInitalRounds)
				{
					num = (int)m_Batch.Load.Case.QuantityOnHand + m_nInitalRounds;
				}
				if (m_Batch.Load.Powder != null && m_Batch.PowderWeight > 0.0 && (double)num > m_DataFiles.SupplyQuantity(m_Batch.Load.Powder) / m_Batch.PowderWeight + (double)m_nInitalRounds * m_Batch.PowderWeight)
				{
					num = (int)(m_DataFiles.SupplyQuantity(m_Batch.Load.Powder) / m_Batch.PowderWeight + (double)m_nInitalRounds * m_Batch.PowderWeight);
				}
				if (m_Batch.Load.Primer != null && (double)num > m_Batch.Load.Primer.QuantityOnHand + (double)m_nInitalRounds)
				{
					num = (int)m_Batch.Load.Primer.QuantityOnHand + m_nInitalRounds;
				}
			}
			else
			{
				num = 0;
			}
		}
		NumRoundsTextBox.MinValue = 1;
		NumRoundsTextBox.MaxValue = num;
		if (num > 0)
		{
			NumRoundsRangeLabel.Text = $"(1 to {num:G0})";
		}
		else
		{
			NumRoundsRangeLabel.Text = "";
		}
		SetCosts();
		UpdateButtons();
		m_fPopulating = false;
	}

	private void PopulateBulletCombo()
	{
		m_fPopulating = true;
		BulletCombo.Items.Clear();
		cCaliber cCaliber2 = null;
		if (CaliberCombo.SelectedIndex > 0)
		{
			cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
		}
		if (!m_fViewOnly && m_Batch.BatchTest == null)
		{
			BulletCombo.Items.Add("Any Bullet");
			foreach (cLoad load in m_DataFiles.LoadList)
			{
				if (load.FirearmType == FirearmTypeCombo.Value && (cCaliber2 == null || load.Caliber.CompareTo(cCaliber2) == 0) && (cCaliber2 == null || load.Bullet.HasCaliber(cCaliber2)) && BulletCombo.Items.IndexOf(load.Bullet) < 0)
				{
					BulletCombo.Items.Add(load.Bullet);
				}
			}
			BulletCombo.SelectedIndex = 0;
		}
		else
		{
			BulletCombo.Items.Clear();
			BulletCombo.Items.Add(m_Batch.Load.Bullet);
			BulletCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulatePowderCombo();
	}

	private void PopulateCaliberCombo()
	{
		m_fPopulating = true;
		CaliberCombo.Items.Clear();
		if (!m_fViewOnly && m_Batch.BatchTest == null)
		{
			CaliberCombo.Items.Add("Any Caliber");
			foreach (cLoad load in m_DataFiles.LoadList)
			{
				if (load.FirearmType == FirearmTypeCombo.Value && CaliberCombo.Items.IndexOf(load.Caliber) < 0)
				{
					CaliberCombo.Items.Add(load.Caliber);
				}
			}
			CaliberCombo.SelectedIndex = 0;
		}
		else
		{
			CaliberCombo.Items.Clear();
			CaliberCombo.Items.Add(m_Batch.Load.Caliber);
			CaliberCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateBulletCombo();
	}

	private void PopulateChargeCombo()
	{
		m_fPopulating = true;
		cLoad cLoad2 = null;
		if (m_BatchLoadListView.SelectedItems.Count > 0)
		{
			cLoad2 = (cLoad)m_BatchLoadListView.SelectedItems[0].Tag;
		}
		ChargeCombo.Items.Clear();
		cCharge cCharge2 = null;
		if (cLoad2 != null)
		{
			foreach (cCharge charge in m_Batch.Load.ChargeList)
			{
				if (((!m_fViewOnly && m_Batch.BatchTest == null) || charge.PowderWeight == m_Batch.PowderWeight) && !charge.Reject)
				{
					ChargeCombo.Items.Add(charge);
					if (charge.PowderWeight == m_Batch.PowderWeight)
					{
						cCharge2 = charge;
					}
				}
			}
		}
		if (cCharge2 != null)
		{
			ChargeCombo.SelectedItem = cCharge2;
		}
		else if (ChargeCombo.Items.Count > 0)
		{
			ChargeCombo.SelectedIndex = 0;
		}
		else
		{
			ChargeCombo.SelectedIndex = -1;
		}
		cCharge cCharge3 = null;
		if (ChargeCombo.SelectedIndex >= 0)
		{
			cCharge3 = (cCharge)ChargeCombo.SelectedItem;
		}
		double powderWeight = 0.0;
		if (cCharge3 != null)
		{
			powderWeight = cCharge3.PowderWeight;
		}
		m_Batch.PowderWeight = powderWeight;
		m_fPopulating = false;
		PopulateLoadDetails();
	}

	private void PopulateFirearmCombo()
	{
		m_fPopulating = true;
		FirearmCombo.Items.Clear();
		if (!m_fViewOnly && m_Batch.BatchTest == null)
		{
			cFirearm cFirearm2 = null;
			FirearmCombo.Items.Add("Any Firearm");
			foreach (cFirearm firearm in m_DataFiles.FirearmList)
			{
				if (FirearmCombo.FindString(firearm.ToString()) == -1 && (m_Batch.Load == null || firearm.FirearmType == m_Batch.Load.FirearmType) && (m_Batch.Load == null || firearm.HasCaliber(m_Batch.Load.Caliber)))
				{
					FirearmCombo.Items.Add(firearm);
					if (firearm.CompareTo(m_Batch.Firearm) == 0)
					{
						cFirearm2 = firearm;
					}
				}
			}
			if (cFirearm2 != null)
			{
				FirearmCombo.SelectedItem = cFirearm2;
			}
			else if (FirearmCombo.Items.Count > 0)
			{
				FirearmCombo.SelectedIndex = 0;
			}
			if (FirearmCombo.Items.Count > 1)
			{
				FirearmCombo.Enabled = true;
			}
			else
			{
				FirearmCombo.Enabled = false;
				FirearmCombo.SelectedIndex = 0;
			}
			if (m_Batch.Firearm == null && FirearmCombo.SelectedIndex > 0)
			{
				m_Batch.Firearm = (cFirearm)FirearmCombo.SelectedItem;
			}
		}
		else
		{
			if (m_Batch.Firearm == null)
			{
				FirearmCombo.Items.Add("Any Firearm");
			}
			else
			{
				FirearmCombo.Items.Add(m_Batch.Firearm);
			}
			FirearmCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateFirearmData();
	}

	private void PopulateFirearmData()
	{
		m_fPopulating = true;
		if (m_Batch.Firearm != null)
		{
			FirearmCombo.SelectedItem = m_Batch.Firearm;
		}
		else
		{
			FirearmCombo.SelectedItem = 0;
		}
		cLoad cLoad2 = null;
		if (m_BatchLoadListView.SelectedItems.Count > 0)
		{
			cLoad2 = (cLoad)m_BatchLoadListView.SelectedItems[0].Tag;
		}
		cFirearm cFirearm2 = null;
		if (FirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)FirearmCombo.SelectedItem;
		}
		cFirearmBullet cFirearmBullet2 = null;
		if (cLoad2 != null && cFirearm2 != null)
		{
			foreach (cFirearmBullet firearmBullet in cFirearm2.FirearmBulletList)
			{
				if (firearmBullet.Bullet.CompareTo(cLoad2.Bullet) == 0)
				{
					cFirearmBullet2 = firearmBullet;
					break;
				}
			}
		}
		FirearmHeadSpaceLabel.Text = ((cFirearm2 != null && cFirearm2.FirearmType == cFirearm.eFireArmType.Rifle && cFirearm2.HeadSpace != 0.0) ? $"{cDataFiles.StandardToMetric(cFirearm2.HeadSpace, cDataFiles.eDataType.Dimension):F3}" : "N/A");
		FirearmHeadSpaceMeasurementLabel.Visible = FirearmHeadSpaceLabel.Text != "N/A";
		FirearmNeckLabel.Text = ((cFirearm2 != null && cFirearm2.FirearmType == cFirearm.eFireArmType.Rifle && cFirearm2.Neck != 0.0) ? $"{cDataFiles.StandardToMetric(cFirearm2.Neck, cDataFiles.eDataType.Dimension):F3}" : "N/A");
		FirearmNeckMeasurementLabel.Visible = FirearmNeckLabel.Text != "N/A";
		FirearmCOLLabel.Text = ((cFirearm2 != null && cFirearmBullet2 != null && cFirearmBullet2.COL != m_Batch.COL) ? $"{cDataFiles.StandardToMetric(cFirearmBullet2.COL, cDataFiles.eDataType.Dimension):F3}" : LoadCOLLabel.Text);
		FirearmCOLMeasurementLabel.Visible = FirearmCOLLabel.Text != "N/A";
		FirearmCBTOLabel.Text = ((cFirearm2 != null && cFirearmBullet2 != null && cFirearmBullet2.CBTO != 0.0 && m_Batch.Load.FirearmType == cFirearm.eFireArmType.Rifle) ? $"{cDataFiles.StandardToMetric(cFirearmBullet2.CBTO, cDataFiles.eDataType.Dimension):F3}" : "N/A");
		FirearmCBTOMeasurementLabel.Visible = FirearmCBTOLabel.Text != "N/A";
		FirearmJumpLabel.Text = ((cFirearm2 != null && cFirearmBullet2 != null && m_Batch.JumpSet && m_Batch.Load.FirearmType == cFirearm.eFireArmType.Rifle) ? $"{cDataFiles.StandardToMetric(cFirearmBullet2.Jump, cDataFiles.eDataType.Dimension):F3}" : "N/A");
		FirearmJumpMeasurementLabel.Visible = FirearmJumpLabel.Text != "N/A";
		m_fPopulating = false;
		PopulateBatchData();
	}

	private void PopulateLoadDetails()
	{
		m_fPopulating = true;
		if (m_Batch.Load != null && m_Batch.Load.Bullet != null)
		{
			foreach (cBulletCaliber bulletCaliber in m_Batch.Load.Bullet.BulletCaliberList)
			{
				if (bulletCaliber.Caliber.CompareTo(m_Batch.Load.Caliber) == 0)
				{
					LoadCOLLabel.Text = $"{cDataFiles.StandardToMetric(bulletCaliber.COL, cDataFiles.eDataType.Dimension):F3}";
					break;
				}
			}
		}
		double num = 0.0;
		int num2 = 1000000;
		int num3 = 0;
		int num4 = 1000000;
		int num5 = 0;
		bool flag = false;
		if (m_Batch.Load != null)
		{
			foreach (cCharge charge in m_Batch.Load.ChargeList)
			{
				if (charge.PowderWeight == m_Batch.PowderWeight)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			if (m_Batch.Load != null)
			{
				double num6 = 7000.0;
				foreach (cCharge charge2 in m_Batch.Load.ChargeList)
				{
					if (charge2.PowderWeight < num6)
					{
						num6 = charge2.PowderWeight;
					}
				}
				m_Batch.PowderWeight = num6;
			}
			else
			{
				m_Batch.PowderWeight = 0.0;
			}
		}
		if (m_Batch.Load != null)
		{
			foreach (cCharge charge3 in m_Batch.Load.ChargeList)
			{
				if (charge3.PowderWeight != m_Batch.PowderWeight)
				{
					continue;
				}
				num = charge3.FillRatio;
				if (charge3.TestList.Count > 0)
				{
					foreach (cChargeTest test in charge3.TestList)
					{
						if (test.MuzzleVelocity < num2)
						{
							num2 = test.MuzzleVelocity;
						}
						if (test.MuzzleVelocity > num3)
						{
							num3 = test.MuzzleVelocity;
						}
						if (test.Pressure < num4)
						{
							num4 = test.Pressure;
						}
						if (test.Pressure > num5)
						{
							num5 = test.Pressure;
						}
					}
				}
				else
				{
					num2 = 0;
					num3 = 0;
					num4 = 0;
					num5 = 0;
				}
				break;
			}
		}
		if (num != 0.0)
		{
			FillRatioLabel.Text = $"{num:F1}";
		}
		else
		{
			FillRatioLabel.Text = "N/A";
		}
		if (num2 == 0 && num3 == 0)
		{
			MuzzleVelocityLabel.Text = "No test data available";
		}
		else if (num2 == num3)
		{
			MuzzleVelocityLabel.Text = $"{cDataFiles.StandardToMetric(num2, cDataFiles.eDataType.Velocity):N0} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)}";
		}
		else
		{
			MuzzleVelocityLabel.Text = $"{cDataFiles.StandardToMetric(num2, cDataFiles.eDataType.Velocity):N0} to {cDataFiles.StandardToMetric(num3, cDataFiles.eDataType.Velocity):N0} {cDataFiles.MetricString(cDataFiles.eDataType.Velocity)}";
		}
		if (num4 == 0 && num5 == 0)
		{
			PressureLabel.Text = "N/A";
		}
		else if (num4 == num5)
		{
			PressureLabel.Text = $"{num4:N0}";
		}
		else
		{
			PressureLabel.Text = $"{num4:N0} to {num5:N0}";
		}
		m_fPopulating = false;
		PopulateFirearmCombo();
	}

	private void PopulateLoadListView()
	{
		m_fPopulating = true;
		if (m_fViewOnly || m_Batch.BatchTest != null)
		{
			m_BatchLoadListView.Populate(m_Batch.Load, cFirearm.eFireArmType.None, null, null, null);
		}
		else
		{
			cCaliber caliber = null;
			cBullet bullet = null;
			cPowder powder = null;
			if (CaliberCombo.SelectedIndex > 0)
			{
				caliber = (cCaliber)CaliberCombo.SelectedItem;
			}
			if (BulletCombo.SelectedIndex > 0)
			{
				bullet = (cBullet)BulletCombo.SelectedItem;
			}
			if (PowderCombo.SelectedIndex > 0)
			{
				powder = (cPowder)PowderCombo.SelectedItem;
			}
			m_BatchLoadListView.Populate(FirearmTypeCombo.Value, caliber, bullet, powder);
		}
		m_fPopulating = false;
		SetBatchData();
		PopulateChargeCombo();
		UpdateButtons();
	}

	private void PopulatePowderCombo()
	{
		cCaliber.CurrentFirearmType = FirearmTypeCombo.Value;
		m_fPopulating = true;
		PowderCombo.Items.Clear();
		cCaliber cCaliber2 = null;
		if (CaliberCombo.SelectedIndex > 0)
		{
			cCaliber2 = (cCaliber)CaliberCombo.SelectedItem;
		}
		cBullet cBullet2 = null;
		if (BulletCombo.SelectedIndex > 0)
		{
			cBullet2 = (cBullet)BulletCombo.SelectedItem;
		}
		if (!m_fViewOnly && m_Batch.BatchTest == null)
		{
			PowderCombo.Items.Add("Any Powder");
			foreach (cLoad load in m_DataFiles.LoadList)
			{
				if (load.FirearmType == FirearmTypeCombo.Value && (cCaliber2 == null || load.Caliber.CompareTo(cCaliber2) == 0) && (cBullet2 == null || load.Bullet.CompareTo(cBullet2) == 0) && PowderCombo.Items.IndexOf(load.Powder) < 0)
				{
					PowderCombo.Items.Add(load.Powder);
				}
			}
			PowderCombo.SelectedIndex = 0;
		}
		else
		{
			PowderCombo.Items.Clear();
			PowderCombo.Items.Add(m_Batch.Load.Powder);
			PowderCombo.SelectedIndex = 0;
		}
		m_fPopulating = false;
		PopulateLoadListView();
	}

	private void SetBatchData()
	{
		bool flag = false;
		if (m_BatchLoadListView.SelectedItems.Count > 0)
		{
			cLoad cLoad2 = (cLoad)m_BatchLoadListView.SelectedItems[0].Tag;
			if (cLoad2 != null)
			{
				if (m_Batch.Load == null || m_Batch.COL == 0.0)
				{
					m_Batch.Load = cLoad2;
					flag = true;
				}
				else if (m_Batch.Load.CompareTo(cLoad2) != 0)
				{
					m_Batch.Load = cLoad2;
					flag = true;
				}
			}
		}
		if (flag)
		{
			m_Batch.CaseTrimLength = m_Batch.Load.Caliber.CaseTrimLength;
			m_Batch.BulletDiameter = m_Batch.Load.Bullet.Diameter;
			m_Batch.HeadSpace = 0.0;
			m_Batch.NeckSize = 0.0;
			m_Batch.CBTO = 0.0;
			m_Batch.PowderWeight = 0.0;
			m_Batch.COL = 0.0;
			m_Batch.Firearm = null;
			if (FirearmCombo.SelectedIndex > 0)
			{
				m_Batch.Firearm = (cFirearm)FirearmCombo.SelectedItem;
			}
			if (m_Batch.Firearm != null)
			{
				m_Batch.HeadSpace = m_Batch.Firearm.HeadSpace;
				m_Batch.NeckSize = m_Batch.Firearm.Neck;
				foreach (cFirearmBullet firearmBullet in m_Batch.Firearm.FirearmBulletList)
				{
					if (firearmBullet.Bullet.CompareTo(m_Batch.Load.Bullet) == 0)
					{
						m_Batch.COL = firearmBullet.COL;
						m_Batch.CBTO = firearmBullet.CBTO;
						break;
					}
				}
			}
			if (m_Batch.COL == 0.0 || m_Batch.CBTO == 0.0)
			{
				foreach (cBulletCaliber bulletCaliber in m_Batch.Load.Bullet.BulletCaliberList)
				{
					if (bulletCaliber.Caliber.CompareTo(m_Batch.Load.Caliber) == 0)
					{
						if (m_Batch.COL == 0.0)
						{
							m_Batch.COL = bulletCaliber.COL;
						}
						if (m_Batch.CBTO == 0.0)
						{
							m_Batch.CBTO = bulletCaliber.CBTO;
						}
						break;
					}
				}
			}
			if (m_Batch.COL == 0.0 && m_Batch.Load.Caliber != null)
			{
				m_Batch.COL = m_Batch.Load.Caliber.MaxCOL;
			}
		}
		PopulateBatchData();
	}

	private void SetCosts()
	{
		TimesFiredLabel.Text = string.Format("time{0}", (TimesFiredTextBox.Value != 1) ? "s" : "");
		CartridgeCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.BatchCartridgeCost(m_Batch):F2}";
		BatchCostLabel.Text = $"{m_DataFiles.Preferences.Currency}{m_DataFiles.BatchCost(m_Batch):F2}";
	}

	private void SetInputParameters()
	{
		cDataFiles.SetMetricLabel(PowderChargeMeasurementLabel, cDataFiles.eDataType.PowderWeight);
		cDataFiles.SetMetricLabel(LoadCOLMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(FirearmCOLMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(FirearmCBTOMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(FirearmJumpMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(FirearmHeadSpaceMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(FirearmNeckMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(TrimLengthMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(COLMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(CBTOMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(HeadspaceMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(NeckSizeMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(NeckWallMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(BulletDiameterMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(JumpMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(CaseTrimLengthTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(COALTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(CBTOTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(HeadSpaceTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(BulletDiameterTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(NeckSizeTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(NeckWallTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(JumpTextBox, cDataFiles.eDataType.Dimension);
		SetExtraFieldInputParameters();
	}

	private void SetNeckTension()
	{
		double num = 0.0;
		string text = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.Dimension);
		text += " ";
		text += cDataFiles.MetricString(cDataFiles.eDataType.Dimension);
		NeckSizeTextBox.MinValue = 0.0;
		NeckSizeTextBox.MaxValue = 0.0;
		NeckWallTextBox.MinValue = 0.0;
		NeckWallTextBox.MaxValue = cDataFiles.StandardToMetric(0.03, cDataFiles.eDataType.Dimension);
		double num2 = cDataFiles.MetricToStandard(NeckWallTextBox.Value, cDataFiles.eDataType.Dimension);
		double num3 = cDataFiles.MetricToStandard(NeckSizeTextBox.Value, cDataFiles.eDataType.Dimension);
		double num4 = cDataFiles.MetricToStandard(BulletDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
		if (m_Batch.Load != null)
		{
			if (m_Batch.Load.Caliber != null && m_Batch.Load.Caliber.MaxNeckDiameter > 0.0)
			{
				NeckSizeTextBox.MaxValue = cDataFiles.StandardToMetric(m_Batch.Load.Caliber.MaxNeckDiameter, cDataFiles.eDataType.Dimension);
			}
			if (NeckSizeTextBox.ValueOK && num3 > 0.0 && num2 > 0.0)
			{
				num = m_Batch.BulletDiameter + num2 * 2.0 - num3;
				if (num < 0.0)
				{
					NeckSizeTextBox.MaxValue = cDataFiles.StandardToMetric(num4 + num2 * 2.0, cDataFiles.eDataType.Dimension);
					NeckWallTextBox.MinValue = cDataFiles.StandardToMetric((num3 - num4) / 2.0, cDataFiles.eDataType.Dimension);
				}
			}
		}
		NeckTensionlabel.Text = string.Format(text, cDataFiles.StandardToMetric(num, cDataFiles.eDataType.Dimension));
		UpdateButtons();
	}

	public static void SetOCWString(cDataFiles DataFiles, Label OCWLabel, ref rOCW OCWSettings, cBatch Batch)
	{
		if (OCWSettings.m_dStartCharge == 0.0)
		{
			OCWSettings.m_nMaxBatches = 3;
			OCWSettings.m_nNumRounds = 5;
			if (Batch != null && Batch.Load != null)
			{
				cCharge minCharge = Batch.Load.ChargeList.MinCharge;
				cCharge maxCharge = Batch.Load.ChargeList.MaxCharge;
				double num = minCharge?.PowderWeight ?? 0.0;
				double dChargeIncrement = Math.Round(Math.Abs((maxCharge?.PowderWeight ?? 0.0) - num) / 2.0 / 2.0, cPreferences.StaticPreferences.PowderWeightDecimals);
				OCWSettings.m_dStartCharge = num;
				OCWSettings.m_dChargeIncrement = dChargeIncrement;
			}
			else
			{
				OCWSettings.m_dStartCharge = 0.0;
				OCWSettings.m_dChargeIncrement = 0.0;
			}
		}
		OCWSettings.m_dStartCharge = Math.Round(OCWSettings.m_dStartCharge, cPreferences.StaticPreferences.PowderWeightDecimals);
		OCWSettings.m_dChargeIncrement = Math.Round(OCWSettings.m_dChargeIncrement, cPreferences.StaticPreferences.PowderWeightDecimals);
		string format = cPreferences.StaticPreferences.FormatString(cDataFiles.eDataType.PowderWeight);
		string text = string.Format(format, cDataFiles.StandardToMetric(OCWSettings.m_dStartCharge, cDataFiles.eDataType.PowderWeight));
		string text2 = string.Format(format, cDataFiles.StandardToMetric(OCWSettings.m_dChargeIncrement, cDataFiles.eDataType.PowderWeight));
		string text3 = "";
		int num2 = OCWBatchCount(OCWSettings, Batch, DataFiles);
		if (num2 > OCWSettings.m_nMaxBatches)
		{
			num2 = OCWSettings.m_nMaxBatches;
		}
		text3 = string.Format("Create {0} batch{1} of {2} round{3}{4}", num2, (num2 != 1) ? "es" : "", OCWSettings.m_nNumRounds, (OCWSettings.m_nNumRounds != 1) ? "s" : "", (OCWSettings.m_nMaxBatches > 1) ? " each" : "");
		text3 = ((!(OCWSettings.m_dStartCharge > 0.0)) ? (text3 + ".") : (text3 + $", starting at {text} {DataFiles.MetricLongString(cDataFiles.eDataType.PowderWeight)} of {Batch.Load.Powder.ToString()} with increments of {text2} {DataFiles.MetricLongString(cDataFiles.eDataType.PowderWeight)}."));
		OCWLabel.Text = text3;
	}

	private void SetStaticToolTips()
	{
		if (m_DataFiles.Preferences.ToolTips)
		{
			UserIDTextBox.ToolTip = "Optional user-defined, alpha-numeric ID for this batch.";
			NumRoundsTextBox.ToolTip = "Number of rounds to be loaded.";
			CaseTrimLengthTextBox.ToolTip = "Trim length of the cases loaded.";
			COALTextBox.ToolTip = "Overall length of the cartridges loaded from the head of the case to the tip of the bullet.";
			TimesFiredTextBox.ToolTip = "Number of times the cases in this batch have been fired previously.";
			HeadSpaceTextBox.ToolTip = "Headspace of the cartridges loaded. If not known, enter 0.000.";
			NeckSizeTextBox.ToolTip = "Neck diameter of the cartridges loaded. If not known, enter 0.000.";
			NeckWallTextBox.ToolTip = "Neck wall thickness of the cases used for this batch. If not known, enter 0.000.";
			CBTOTextBox.ToolTip = "Measurement of the cartridges from the case head to the Ogive of the bullet. If not known, enter 0.000.";
		}
	}

	private void UpdateButtons()
	{
		if ((m_fUserViewOnly && m_Batch.BatchTest == null) || m_Batch.NumRounds <= 0)
		{
			TestDataButton.Enabled = false;
		}
		else
		{
			TestDataButton.Enabled = true;
		}
		if (m_fViewOnly)
		{
			return;
		}
		bool enabled = true;
		if (m_BatchLoadListView.SelectedItems.Count == 0)
		{
			enabled = false;
			m_BatchLoadListView.BackColor = Color.LightPink;
		}
		else
		{
			m_BatchLoadListView.BackColor = SystemColors.Window;
		}
		bool flag = OCWBatchCount(m_rOCW, m_Batch, m_DataFiles) >= 3;
		if (flag)
		{
			if (m_Batch.Load != null)
			{
				double num = 1000.0;
				double num2 = 0.0;
				foreach (cCharge charge in m_Batch.Load.ChargeList)
				{
					if (charge.PowderWeight < num)
					{
						num = charge.PowderWeight;
					}
					if (charge.PowderWeight > num2)
					{
						num2 = charge.PowderWeight;
					}
				}
				if (num2 - num < 1.0)
				{
					flag = false;
				}
			}
			else
			{
				flag = false;
			}
		}
		OCWCheckBox.Visible = flag;
		if (!flag)
		{
			OCWCheckBox.Checked = false;
		}
		if (!m_fAdd || !OCWCheckBox.Checked)
		{
			PowderChargeLabel.Visible = true;
			ChargeCombo.Visible = true;
			PowderChargeMeasurementLabel.Visible = true;
			ViewChargeButton.Text = "View";
			LoadCOALLabel.Visible = true;
			LoadCOLLabel.Visible = true;
			LoadCOLMeasurementLabel.Visible = true;
			LoadFillRatioLabel.Visible = true;
			FillRatioLabel.Visible = true;
			FillRatioPctLabel.Visible = true;
			LoadMuzzleVelocityLabel.Visible = true;
			MuzzleVelocityLabel.Visible = true;
			LoadPressureLabel.Visible = true;
			PressureLabel.Visible = true;
			OCWLabel.Visible = false;
			if (ChargeCombo.SelectedIndex < 0)
			{
				enabled = false;
			}
			NumRoundsTextBox.Enabled = true;
		}
		else
		{
			PowderChargeLabel.Visible = false;
			ChargeCombo.Visible = false;
			PowderChargeMeasurementLabel.Visible = false;
			ViewChargeButton.Text = "Edit";
			LoadCOALLabel.Visible = false;
			LoadCOLLabel.Visible = false;
			LoadCOLMeasurementLabel.Visible = false;
			LoadFillRatioLabel.Visible = false;
			FillRatioLabel.Visible = false;
			FillRatioPctLabel.Visible = false;
			LoadMuzzleVelocityLabel.Visible = false;
			MuzzleVelocityLabel.Visible = false;
			LoadPressureLabel.Visible = false;
			PressureLabel.Visible = false;
			SetOCWString(m_DataFiles, OCWLabel, ref m_rOCW, m_Batch);
			OCWLabel.Visible = true;
			OCWLabel.Location = new Point(5, 50);
			OCWLabel.Size = new Size(LoadDetailsGroup.Width - 20, LoadDetailsGroup.Height - 60);
			int num3 = OCWBatchCount(m_rOCW, Batch, m_DataFiles);
			if (num3 > m_rOCW.m_nMaxBatches)
			{
				num3 = m_rOCW.m_nMaxBatches;
			}
			NumRoundsTextBox.Enabled = false;
			NumRoundsTextBox.Value = num3 * m_rOCW.m_nNumRounds;
		}
		bool flag2 = true;
		if (FirearmCombo.SelectedIndex <= 0)
		{
			flag2 = false;
		}
		if (flag2 && FirearmCOLLabel.Text == "N/A" && FirearmCOLLabel.Text == "N/A" && FirearmCOLLabel.Text == "N/A" && FirearmCOLLabel.Text == "N/A" && FirearmCOLLabel.Text == "N/A")
		{
			flag2 = false;
		}
		FirearmTransferButton.Enabled = flag2;
		if (!NumRoundsTextBox.ValueOK)
		{
			enabled = false;
			TestDataButton.Enabled = false;
		}
		else
		{
			TestDataButton.Enabled = true;
		}
		if (!COALTextBox.ValueOK)
		{
			enabled = false;
		}
		TimesFiredTextBox.MinValue = 0;
		TimesFiredTextBox.MaxValue = 50;
		if (!TimesFiredTextBox.ValueOK)
		{
			enabled = false;
		}
		if (m_Batch.Load != null && m_Batch.Load.Caliber != null)
		{
			CaseTrimLengthTextBox.MinValue = cDataFiles.StandardToMetric(m_Batch.Load.Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension);
			CaseTrimLengthTextBox.MaxValue = cDataFiles.StandardToMetric(m_Batch.Load.Caliber.MaxCaseLength, cDataFiles.eDataType.Dimension);
		}
		if (!CaseTrimLengthTextBox.ValueOK)
		{
			enabled = false;
		}
		CBTOTextBox.MinValue = 0.0;
		if (FirearmTypeCombo.Value != cFirearm.eFireArmType.Rifle || m_Batch.Load == null || m_Batch.Load.Caliber == null)
		{
			CBTOTextBox.MaxValue = 0.0;
			CBTOTextBox.Value = 0.0;
			CBTOTextBox.Enabled = false;
		}
		else
		{
			CBTOTextBox.Enabled = true;
			CBTOTextBox.MaxValue = cDataFiles.StandardToMetric(m_Batch.Load.Caliber.MaxCOL, cDataFiles.eDataType.Dimension);
			if (!CBTOTextBox.ValueOK)
			{
				enabled = false;
			}
		}
		HeadSpaceTextBox.MinValue = 0.0;
		if (FirearmTypeCombo.Value != cFirearm.eFireArmType.Rifle || m_Batch.Load == null || m_Batch.Load.Caliber == null)
		{
			HeadSpaceTextBox.MaxValue = 0.0;
			HeadSpaceTextBox.Value = 0.0;
			HeadSpaceTextBox.Enabled = false;
		}
		else
		{
			HeadSpaceTextBox.Enabled = true;
			HeadSpaceTextBox.MaxValue = cDataFiles.StandardToMetric(m_Batch.Load.Caliber.MaxCaseLength, cDataFiles.eDataType.Dimension);
			if (!HeadSpaceTextBox.ValueOK)
			{
				enabled = false;
			}
		}
		NeckSizeTextBox.MinValue = 0.0;
		if (FirearmTypeCombo.Value != cFirearm.eFireArmType.Rifle || m_Batch.Load == null || m_Batch.Load.Caliber == null)
		{
			NeckSizeTextBox.MaxValue = 0.0;
			NeckSizeTextBox.Value = 0.0;
			NeckSizeTextBox.Enabled = false;
		}
		else
		{
			NeckSizeTextBox.Enabled = true;
			NeckSizeTextBox.MaxValue = cDataFiles.StandardToMetric(m_Batch.Load.Caliber.MaxBulletDiameter + cDataFiles.StandardToMetric(0.6, cDataFiles.eDataType.Dimension), cDataFiles.eDataType.Dimension);
			if (!NeckSizeTextBox.ValueOK)
			{
				enabled = false;
			}
		}
		cFirearm cFirearm2 = null;
		cFirearmBullet cFirearmBullet2 = null;
		if (FirearmCombo.SelectedIndex > 0)
		{
			cFirearm2 = (cFirearm)FirearmCombo.SelectedItem;
		}
		if (cFirearm2 != null)
		{
			foreach (cFirearmBullet firearmBullet in cFirearm2.FirearmBulletList)
			{
				if (firearmBullet.Bullet.CompareTo(m_Batch.Load.Bullet) == 0)
				{
					cFirearmBullet2 = firearmBullet;
					break;
				}
			}
		}
		JumpLabel.Visible = JumpSetCheckBox.Checked;
		JumpTextBox.Visible = JumpSetCheckBox.Checked;
		JumpMeasurementLabel.Visible = JumpSetCheckBox.Checked;
		if (JumpSetCheckBox.Checked && cFirearmBullet2 != null && cFirearmBullet2.Jump != 0.0 && cFirearmBullet2.COL != 0.0 && COALTextBox.Value != 0.0)
		{
			double num4 = cFirearmBullet2.Jump + (cFirearmBullet2.COL - cDataFiles.MetricToStandard(COALTextBox.Value, cDataFiles.eDataType.Dimension));
			m_Batch.Jump = num4;
			JumpTextBox.Value = cDataFiles.StandardToMetric(num4, cDataFiles.eDataType.Dimension);
			JumpTextBox.ReadOnly = true;
			JumpTextBox.BackColor = SystemColors.ButtonFace;
		}
		else
		{
			JumpTextBox.ReadOnly = false;
			JumpTextBox.BackColor = SystemColors.Window;
		}
		if (TestDataButton.Enabled)
		{
			bool flag3 = false;
			if (m_Batch.Load != null && m_Batch.Load.Caliber != null)
			{
				foreach (cFirearm firearm in m_DataFiles.FirearmList)
				{
					if (firearm.HasCaliber(Batch.Load.Caliber))
					{
						flag3 = true;
						break;
					}
				}
			}
			if (!flag3)
			{
				TestDataButton.Enabled = false;
			}
		}
		BatchOKButton.Enabled = enabled;
		PrintButton.Enabled = enabled;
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
		this.LoadMuzzleVelocityLabel = new System.Windows.Forms.Label();
		this.LoadFillRatioLabel = new System.Windows.Forms.Label();
		this.LoadCOALLabel = new System.Windows.Forms.Label();
		this.PowderChargeLabel = new System.Windows.Forms.Label();
		this.LoadPressureLabel = new System.Windows.Forms.Label();
		this.PowderChargeMeasurementLabel = new System.Windows.Forms.Label();
		this.BatchOKButton = new System.Windows.Forms.Button();
		this.BatchCancelButton = new System.Windows.Forms.Button();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.JumpMeasurementLabel = new System.Windows.Forms.Label();
		this.JumpLabel = new System.Windows.Forms.Label();
		this.JumpSetCheckBox = new System.Windows.Forms.CheckBox();
		this.ModifiedBulletCheckBox = new System.Windows.Forms.CheckBox();
		this.AnnealedCheckBox = new System.Windows.Forms.CheckBox();
		this.NeckTurnedCheckBox = new System.Windows.Forms.CheckBox();
		this.ExpandedNeckRadioButton = new System.Windows.Forms.RadioButton();
		this.NeckSizedRadioButton = new System.Windows.Forms.RadioButton();
		this.FullLengthSizedRadioButton = new System.Windows.Forms.RadioButton();
		this.NumRoundsRangeLabel = new System.Windows.Forms.Label();
		this.BulletDiameterMeasurementLabel = new System.Windows.Forms.Label();
		this.NeckTensionlabel = new System.Windows.Forms.Label();
		this.TimesFiredLabel = new System.Windows.Forms.Label();
		this.NeckWallMeasurementLabel = new System.Windows.Forms.Label();
		this.TrimLengthMeasurementLabel = new System.Windows.Forms.Label();
		this.TestDataButton = new System.Windows.Forms.Button();
		this.HeadspaceMeasurementLabel = new System.Windows.Forms.Label();
		this.NeckSizeMeasurementLabel = new System.Windows.Forms.Label();
		this.CBTOMeasurementLabel = new System.Windows.Forms.Label();
		this.COLMeasurementLabel = new System.Windows.Forms.Label();
		this.BatchCostLabel = new System.Windows.Forms.Label();
		this.CartridgeCostLabel = new System.Windows.Forms.Label();
		this.BatchDateTimePicker = new System.Windows.Forms.DateTimePicker();
		this.BatchIDLabel = new System.Windows.Forms.Label();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.FirearmTransferButton = new System.Windows.Forms.Button();
		this.FirearmJumpMeasurementLabel = new System.Windows.Forms.Label();
		this.FirearmJumpLabel = new System.Windows.Forms.Label();
		this.FirearmNeckMeasurementLabel = new System.Windows.Forms.Label();
		this.FirearmCOLMeasurementLabel = new System.Windows.Forms.Label();
		this.FirearmCBTOMeasurementLabel = new System.Windows.Forms.Label();
		this.FirearmHeadSpaceMeasurementLabel = new System.Windows.Forms.Label();
		this.FirearmNeckLabel = new System.Windows.Forms.Label();
		this.FirearmHeadSpaceLabel = new System.Windows.Forms.Label();
		this.FirearmCBTOLabel = new System.Windows.Forms.Label();
		this.FirearmCOLLabel = new System.Windows.Forms.Label();
		this.FirearmCombo = new System.Windows.Forms.ComboBox();
		this.LoadDetailsGroup = new System.Windows.Forms.GroupBox();
		this.OCWLabel = new System.Windows.Forms.Label();
		this.OCWCheckBox = new System.Windows.Forms.CheckBox();
		this.PressureLabel = new System.Windows.Forms.Label();
		this.FillRatioPctLabel = new System.Windows.Forms.Label();
		this.LoadCOLMeasurementLabel = new System.Windows.Forms.Label();
		this.MuzzleVelocityLabel = new System.Windows.Forms.Label();
		this.FillRatioLabel = new System.Windows.Forms.Label();
		this.LoadCOLLabel = new System.Windows.Forms.Label();
		this.ChargeCombo = new System.Windows.Forms.ComboBox();
		this.LoadDataGroupBox = new System.Windows.Forms.GroupBox();
		this.BatchLoadLabel = new System.Windows.Forms.Label();
		this.PowderCombo = new System.Windows.Forms.ComboBox();
		this.BulletCombo = new System.Windows.Forms.ComboBox();
		this.CaliberCombo = new System.Windows.Forms.ComboBox();
		this.PrintButton = new System.Windows.Forms.Button();
		this.JumpTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.UserIDTextBox = new CommonLib.Controls.cTextBox();
		this.BulletDiameterTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.NeckWallTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.HeadSpaceTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.NumRoundsTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.TimesFiredTextBox = new CommonLib.Controls.cIntegerValueTextBox();
		this.NeckSizeTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.CBTOTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.COALTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.CaseTrimLengthTextBox = new CommonLib.Controls.cDoubleValueTextBox();
		this.ViewChargeButton = new CommonLib.Controls.cButton();
		this.FirearmTypeCombo = new ReloadersWorkShop.Controls.cFirearmTypeCombo();
		this.GasCheckCheckBox = new System.Windows.Forms.CheckBox();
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
		System.Windows.Forms.Label label11 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label12 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label13 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label14 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label15 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label16 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label17 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label18 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label19 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label20 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label21 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label22 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label23 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label24 = new System.Windows.Forms.Label();
		System.Windows.Forms.Label label25 = new System.Windows.Forms.Label();
		this.groupBox2.SuspendLayout();
		this.groupBox4.SuspendLayout();
		this.LoadDetailsGroup.SuspendLayout();
		this.LoadDataGroupBox.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label.ForeColor = System.Drawing.SystemColors.ControlText;
		label.Location = new System.Drawing.Point(148, 151);
		label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label.Name = "label13";
		label.Size = new System.Drawing.Size(62, 13);
		label.TabIndex = 24;
		label.Text = "Batch Cost:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(11, 151);
		label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Name = "label10";
		label2.Size = new System.Drawing.Size(76, 13);
		label2.TabIndex = 22;
		label2.Text = "Cartridge Cost:";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.SystemColors.ControlText;
		label3.Location = new System.Drawing.Point(-1, 53);
		label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label3.Name = "label1";
		label3.Size = new System.Drawing.Size(93, 13);
		label3.TabIndex = 20;
		label3.Text = "Case Trim Length:";
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(344, 53);
		label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label4.Name = "label20";
		label4.Size = new System.Drawing.Size(39, 13);
		label4.TabIndex = 18;
		label4.Text = "CBTO:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(207, 53);
		label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Name = "label9";
		label5.Size = new System.Drawing.Size(38, 13);
		label5.TabIndex = 16;
		label5.Text = "COAL:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.SystemColors.ControlText;
		label6.Location = new System.Drawing.Point(438, 30);
		label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label6.Name = "label11";
		label6.Size = new System.Drawing.Size(57, 13);
		label6.TabIndex = 14;
		label6.Text = "# Rounds:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.SystemColors.ControlText;
		label7.Location = new System.Drawing.Point(299, 30);
		label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label7.Name = "label6";
		label7.Size = new System.Drawing.Size(46, 13);
		label7.TabIndex = 12;
		label7.Text = "Loaded:";
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.ForeColor = System.Drawing.SystemColors.ControlText;
		label8.Location = new System.Drawing.Point(27, 99);
		label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Name = "label5";
		label8.Size = new System.Drawing.Size(65, 13);
		label8.TabIndex = 8;
		label8.Text = "Cases Fired:";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.ForeColor = System.Drawing.SystemColors.ControlText;
		label9.Location = new System.Drawing.Point(5, 30);
		label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label9.Name = "label8";
		label9.Size = new System.Drawing.Size(48, 13);
		label9.TabIndex = 3;
		label9.Text = "Batch #:";
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label10.ForeColor = System.Drawing.SystemColors.ControlText;
		label10.Location = new System.Drawing.Point(46, 70);
		label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label10.Name = "label18";
		label10.Size = new System.Drawing.Size(39, 13);
		label10.TabIndex = 21;
		label10.Text = "CBTO:";
		label11.AutoSize = true;
		label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label11.ForeColor = System.Drawing.SystemColors.ControlText;
		label11.Location = new System.Drawing.Point(7, 24);
		label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label11.Name = "label4";
		label11.Size = new System.Drawing.Size(44, 13);
		label11.TabIndex = 8;
		label11.Text = "Firearm:";
		label12.AutoSize = true;
		label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label12.ForeColor = System.Drawing.SystemColors.ControlText;
		label12.Location = new System.Drawing.Point(47, 50);
		label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label12.Name = "label14";
		label12.Size = new System.Drawing.Size(38, 13);
		label12.TabIndex = 18;
		label12.Text = "COAL:";
		label13.AutoSize = true;
		label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label13.ForeColor = System.Drawing.SystemColors.ControlText;
		label13.Location = new System.Drawing.Point(14, 24);
		label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label13.Name = "label19";
		label13.Size = new System.Drawing.Size(71, 13);
		label13.TabIndex = 23;
		label13.Text = "Firearm Type:";
		label14.AutoSize = true;
		label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label14.ForeColor = System.Drawing.SystemColors.ControlText;
		label14.Location = new System.Drawing.Point(45, 49);
		label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label14.Name = "label15";
		label14.Size = new System.Drawing.Size(42, 13);
		label14.TabIndex = 26;
		label14.Text = "Caliber:";
		label15.AutoSize = true;
		label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label15.ForeColor = System.Drawing.SystemColors.ControlText;
		label15.Location = new System.Drawing.Point(476, 53);
		label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label15.Name = "label16";
		label15.Size = new System.Drawing.Size(67, 13);
		label15.TabIndex = 27;
		label15.Text = "HeadSpace:";
		label16.AutoSize = true;
		label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label16.ForeColor = System.Drawing.SystemColors.ControlText;
		label16.Location = new System.Drawing.Point(168, 76);
		label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label16.Name = "label17";
		label16.Size = new System.Drawing.Size(77, 13);
		label16.TabIndex = 30;
		label16.Text = "Neck Sized to:";
		label17.AutoSize = true;
		label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label17.ForeColor = System.Drawing.SystemColors.ControlText;
		label17.Location = new System.Drawing.Point(177, 50);
		label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label17.Name = "label23";
		label17.Size = new System.Drawing.Size(67, 13);
		label17.TabIndex = 24;
		label17.Text = "HeadSpace:";
		label18.AutoSize = true;
		label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label18.ForeColor = System.Drawing.SystemColors.ControlText;
		label18.Location = new System.Drawing.Point(209, 70);
		label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label18.Name = "label25";
		label18.Size = new System.Drawing.Size(36, 13);
		label18.TabIndex = 26;
		label18.Text = "Neck:";
		label19.AutoSize = true;
		label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label19.ForeColor = System.Drawing.SystemColors.ControlText;
		label19.Location = new System.Drawing.Point(326, 24);
		label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label19.Name = "label34";
		label19.Size = new System.Drawing.Size(36, 13);
		label19.TabIndex = 28;
		label19.Text = "Bullet:";
		label20.AutoSize = true;
		label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label20.ForeColor = System.Drawing.SystemColors.ControlText;
		label20.Location = new System.Drawing.Point(316, 49);
		label20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label20.Name = "label36";
		label20.Size = new System.Drawing.Size(46, 13);
		label20.TabIndex = 30;
		label20.Text = "Powder:";
		label21.AutoSize = true;
		label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label21.ForeColor = System.Drawing.SystemColors.ControlText;
		label21.Location = new System.Drawing.Point(323, 76);
		label21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label21.Name = "label21";
		label21.Size = new System.Drawing.Size(60, 13);
		label21.TabIndex = 38;
		label21.Text = "Neck Wall:";
		label22.AutoSize = true;
		label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label22.ForeColor = System.Drawing.SystemColors.ControlText;
		label22.Location = new System.Drawing.Point(460, 76);
		label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label22.Name = "label24";
		label22.Size = new System.Drawing.Size(77, 13);
		label22.TabIndex = 40;
		label22.Text = "Neck Tension:";
		label23.AutoSize = true;
		label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label23.ForeColor = System.Drawing.SystemColors.ControlText;
		label23.Location = new System.Drawing.Point(11, 76);
		label23.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label23.Name = "label28";
		label23.Size = new System.Drawing.Size(81, 13);
		label23.TabIndex = 45;
		label23.Text = "Bullet Diameter:";
		label24.AutoSize = true;
		label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label24.ForeColor = System.Drawing.SystemColors.ControlText;
		label24.Location = new System.Drawing.Point(137, 30);
		label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label24.Name = "label3";
		label24.Size = new System.Drawing.Size(46, 13);
		label24.TabIndex = 48;
		label24.Text = "User ID:";
		label25.AutoSize = true;
		label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label25.ForeColor = System.Drawing.SystemColors.ControlText;
		label25.Location = new System.Drawing.Point(50, 90);
		label25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label25.Name = "label29";
		label25.Size = new System.Drawing.Size(35, 13);
		label25.TabIndex = 40;
		label25.Text = "Jump:";
		this.LoadMuzzleVelocityLabel.AutoSize = true;
		this.LoadMuzzleVelocityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadMuzzleVelocityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadMuzzleVelocityLabel.Location = new System.Drawing.Point(7, 69);
		this.LoadMuzzleVelocityLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LoadMuzzleVelocityLabel.Name = "LoadMuzzleVelocityLabel";
		this.LoadMuzzleVelocityLabel.Size = new System.Drawing.Size(61, 13);
		this.LoadMuzzleVelocityLabel.TabIndex = 27;
		this.LoadMuzzleVelocityLabel.Text = "Muzzle Vel:";
		this.LoadFillRatioLabel.AutoSize = true;
		this.LoadFillRatioLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadFillRatioLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadFillRatioLabel.Location = new System.Drawing.Point(139, 50);
		this.LoadFillRatioLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LoadFillRatioLabel.Name = "LoadFillRatioLabel";
		this.LoadFillRatioLabel.Size = new System.Drawing.Size(50, 13);
		this.LoadFillRatioLabel.TabIndex = 25;
		this.LoadFillRatioLabel.Text = "Fill Ratio:";
		this.LoadCOALLabel.AutoSize = true;
		this.LoadCOALLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadCOALLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadCOALLabel.Location = new System.Drawing.Point(5, 50);
		this.LoadCOALLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LoadCOALLabel.Name = "LoadCOALLabel";
		this.LoadCOALLabel.Size = new System.Drawing.Size(38, 13);
		this.LoadCOALLabel.TabIndex = 5;
		this.LoadCOALLabel.Text = "COAL:";
		this.PowderChargeLabel.AutoSize = true;
		this.PowderChargeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderChargeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderChargeLabel.Location = new System.Drawing.Point(86, 24);
		this.PowderChargeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PowderChargeLabel.Name = "PowderChargeLabel";
		this.PowderChargeLabel.Size = new System.Drawing.Size(83, 13);
		this.PowderChargeLabel.TabIndex = 5;
		this.PowderChargeLabel.Text = "Powder Charge:";
		this.LoadPressureLabel.AutoSize = true;
		this.LoadPressureLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadPressureLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadPressureLabel.Location = new System.Drawing.Point(17, 90);
		this.LoadPressureLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LoadPressureLabel.Name = "LoadPressureLabel";
		this.LoadPressureLabel.Size = new System.Drawing.Size(51, 13);
		this.LoadPressureLabel.TabIndex = 41;
		this.LoadPressureLabel.Text = "Pressure:";
		this.PowderChargeMeasurementLabel.AutoSize = true;
		this.PowderChargeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderChargeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderChargeMeasurementLabel.Location = new System.Drawing.Point(232, 24);
		this.PowderChargeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PowderChargeMeasurementLabel.Name = "PowderChargeMeasurementLabel";
		this.PowderChargeMeasurementLabel.Size = new System.Drawing.Size(16, 13);
		this.PowderChargeMeasurementLabel.TabIndex = 6;
		this.PowderChargeMeasurementLabel.Text = "gr";
		this.BatchOKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.BatchOKButton.Location = new System.Drawing.Point(212, 616);
		this.BatchOKButton.Margin = new System.Windows.Forms.Padding(2);
		this.BatchOKButton.Name = "BatchOKButton";
		this.BatchOKButton.Size = new System.Drawing.Size(56, 19);
		this.BatchOKButton.TabIndex = 2;
		this.BatchOKButton.Text = "Add";
		this.BatchOKButton.UseVisualStyleBackColor = true;
		this.BatchCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.BatchCancelButton.Location = new System.Drawing.Point(378, 616);
		this.BatchCancelButton.Margin = new System.Windows.Forms.Padding(2);
		this.BatchCancelButton.Name = "BatchCancelButton";
		this.BatchCancelButton.Size = new System.Drawing.Size(56, 19);
		this.BatchCancelButton.TabIndex = 4;
		this.BatchCancelButton.Text = "Cancel";
		this.BatchCancelButton.UseVisualStyleBackColor = true;
		this.groupBox2.Controls.Add(this.GasCheckCheckBox);
		this.groupBox2.Controls.Add(this.JumpMeasurementLabel);
		this.groupBox2.Controls.Add(this.JumpTextBox);
		this.groupBox2.Controls.Add(this.JumpLabel);
		this.groupBox2.Controls.Add(this.JumpSetCheckBox);
		this.groupBox2.Controls.Add(this.ModifiedBulletCheckBox);
		this.groupBox2.Controls.Add(this.UserIDTextBox);
		this.groupBox2.Controls.Add(label24);
		this.groupBox2.Controls.Add(this.AnnealedCheckBox);
		this.groupBox2.Controls.Add(this.NeckTurnedCheckBox);
		this.groupBox2.Controls.Add(this.ExpandedNeckRadioButton);
		this.groupBox2.Controls.Add(this.NeckSizedRadioButton);
		this.groupBox2.Controls.Add(this.FullLengthSizedRadioButton);
		this.groupBox2.Controls.Add(this.NumRoundsRangeLabel);
		this.groupBox2.Controls.Add(this.BulletDiameterTextBox);
		this.groupBox2.Controls.Add(this.BulletDiameterMeasurementLabel);
		this.groupBox2.Controls.Add(label23);
		this.groupBox2.Controls.Add(this.NeckTensionlabel);
		this.groupBox2.Controls.Add(this.TimesFiredLabel);
		this.groupBox2.Controls.Add(label22);
		this.groupBox2.Controls.Add(this.NeckWallTextBox);
		this.groupBox2.Controls.Add(this.NeckWallMeasurementLabel);
		this.groupBox2.Controls.Add(label21);
		this.groupBox2.Controls.Add(this.TrimLengthMeasurementLabel);
		this.groupBox2.Controls.Add(this.HeadSpaceTextBox);
		this.groupBox2.Controls.Add(this.NumRoundsTextBox);
		this.groupBox2.Controls.Add(this.TimesFiredTextBox);
		this.groupBox2.Controls.Add(this.NeckSizeTextBox);
		this.groupBox2.Controls.Add(this.CBTOTextBox);
		this.groupBox2.Controls.Add(this.COALTextBox);
		this.groupBox2.Controls.Add(this.CaseTrimLengthTextBox);
		this.groupBox2.Controls.Add(this.TestDataButton);
		this.groupBox2.Controls.Add(this.HeadspaceMeasurementLabel);
		this.groupBox2.Controls.Add(this.NeckSizeMeasurementLabel);
		this.groupBox2.Controls.Add(this.CBTOMeasurementLabel);
		this.groupBox2.Controls.Add(this.COLMeasurementLabel);
		this.groupBox2.Controls.Add(label16);
		this.groupBox2.Controls.Add(label15);
		this.groupBox2.Controls.Add(this.BatchCostLabel);
		this.groupBox2.Controls.Add(this.CartridgeCostLabel);
		this.groupBox2.Controls.Add(label);
		this.groupBox2.Controls.Add(label2);
		this.groupBox2.Controls.Add(label3);
		this.groupBox2.Controls.Add(label4);
		this.groupBox2.Controls.Add(label5);
		this.groupBox2.Controls.Add(label6);
		this.groupBox2.Controls.Add(this.BatchDateTimePicker);
		this.groupBox2.Controls.Add(label7);
		this.groupBox2.Controls.Add(this.BatchIDLabel);
		this.groupBox2.Controls.Add(label8);
		this.groupBox2.Controls.Add(label9);
		this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox2.Location = new System.Drawing.Point(10, 424);
		this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox2.Size = new System.Drawing.Size(650, 176);
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Batch Details";
		this.JumpMeasurementLabel.AutoSize = true;
		this.JumpMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.JumpMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.JumpMeasurementLabel.Location = new System.Drawing.Point(592, 121);
		this.JumpMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.JumpMeasurementLabel.Name = "JumpMeasurementLabel";
		this.JumpMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.JumpMeasurementLabel.TabIndex = 52;
		this.JumpMeasurementLabel.Text = "in.";
		this.JumpLabel.AutoSize = true;
		this.JumpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.JumpLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.JumpLabel.Location = new System.Drawing.Point(501, 121);
		this.JumpLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.JumpLabel.Name = "JumpLabel";
		this.JumpLabel.Size = new System.Drawing.Size(35, 13);
		this.JumpLabel.TabIndex = 51;
		this.JumpLabel.Text = "Jump:";
		this.JumpSetCheckBox.AutoSize = true;
		this.JumpSetCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.JumpSetCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.JumpSetCheckBox.Location = new System.Drawing.Point(513, 98);
		this.JumpSetCheckBox.Name = "JumpSetCheckBox";
		this.JumpSetCheckBox.Size = new System.Drawing.Size(79, 17);
		this.JumpSetCheckBox.TabIndex = 49;
		this.JumpSetCheckBox.Text = "Jump  Set?";
		this.JumpSetCheckBox.UseVisualStyleBackColor = true;
		this.ModifiedBulletCheckBox.AutoCheck = false;
		this.ModifiedBulletCheckBox.AutoSize = true;
		this.ModifiedBulletCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ModifiedBulletCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ModifiedBulletCheckBox.Location = new System.Drawing.Point(388, 120);
		this.ModifiedBulletCheckBox.Name = "ModifiedBulletCheckBox";
		this.ModifiedBulletCheckBox.Size = new System.Drawing.Size(95, 17);
		this.ModifiedBulletCheckBox.TabIndex = 16;
		this.ModifiedBulletCheckBox.Text = "Modified Bullet";
		this.ModifiedBulletCheckBox.UseVisualStyleBackColor = true;
		this.AnnealedCheckBox.AutoCheck = false;
		this.AnnealedCheckBox.AutoSize = true;
		this.AnnealedCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.AnnealedCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.AnnealedCheckBox.Location = new System.Drawing.Point(303, 120);
		this.AnnealedCheckBox.Name = "AnnealedCheckBox";
		this.AnnealedCheckBox.Size = new System.Drawing.Size(71, 17);
		this.AnnealedCheckBox.TabIndex = 15;
		this.AnnealedCheckBox.Text = "Annealed";
		this.AnnealedCheckBox.UseVisualStyleBackColor = true;
		this.NeckTurnedCheckBox.AutoCheck = false;
		this.NeckTurnedCheckBox.AutoSize = true;
		this.NeckTurnedCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NeckTurnedCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NeckTurnedCheckBox.Location = new System.Drawing.Point(191, 120);
		this.NeckTurnedCheckBox.Name = "NeckTurnedCheckBox";
		this.NeckTurnedCheckBox.Size = new System.Drawing.Size(89, 17);
		this.NeckTurnedCheckBox.TabIndex = 14;
		this.NeckTurnedCheckBox.Text = "Neck Turned";
		this.NeckTurnedCheckBox.UseVisualStyleBackColor = true;
		this.ExpandedNeckRadioButton.AutoCheck = false;
		this.ExpandedNeckRadioButton.AutoSize = true;
		this.ExpandedNeckRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ExpandedNeckRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ExpandedNeckRadioButton.Location = new System.Drawing.Point(389, 97);
		this.ExpandedNeckRadioButton.Name = "ExpandedNeckRadioButton";
		this.ExpandedNeckRadioButton.Size = new System.Drawing.Size(102, 17);
		this.ExpandedNeckRadioButton.TabIndex = 13;
		this.ExpandedNeckRadioButton.TabStop = true;
		this.ExpandedNeckRadioButton.Text = "Expanded Neck";
		this.ExpandedNeckRadioButton.UseVisualStyleBackColor = true;
		this.NeckSizedRadioButton.AutoCheck = false;
		this.NeckSizedRadioButton.AutoSize = true;
		this.NeckSizedRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NeckSizedRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NeckSizedRadioButton.Location = new System.Drawing.Point(303, 97);
		this.NeckSizedRadioButton.Name = "NeckSizedRadioButton";
		this.NeckSizedRadioButton.Size = new System.Drawing.Size(80, 17);
		this.NeckSizedRadioButton.TabIndex = 12;
		this.NeckSizedRadioButton.TabStop = true;
		this.NeckSizedRadioButton.Text = "Neck Sized";
		this.NeckSizedRadioButton.UseVisualStyleBackColor = true;
		this.FullLengthSizedRadioButton.AutoCheck = false;
		this.FullLengthSizedRadioButton.AutoSize = true;
		this.FullLengthSizedRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FullLengthSizedRadioButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FullLengthSizedRadioButton.Location = new System.Drawing.Point(191, 97);
		this.FullLengthSizedRadioButton.Name = "FullLengthSizedRadioButton";
		this.FullLengthSizedRadioButton.Size = new System.Drawing.Size(106, 17);
		this.FullLengthSizedRadioButton.TabIndex = 11;
		this.FullLengthSizedRadioButton.TabStop = true;
		this.FullLengthSizedRadioButton.Text = "Full-Length Sized";
		this.FullLengthSizedRadioButton.UseVisualStyleBackColor = true;
		this.NumRoundsRangeLabel.AutoSize = true;
		this.NumRoundsRangeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NumRoundsRangeLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NumRoundsRangeLabel.Location = new System.Drawing.Point(550, 30);
		this.NumRoundsRangeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.NumRoundsRangeLabel.Name = "NumRoundsRangeLabel";
		this.NumRoundsRangeLabel.Size = new System.Drawing.Size(79, 13);
		this.NumRoundsRangeLabel.TabIndex = 47;
		this.NumRoundsRangeLabel.Text = "Allowed Range";
		this.BulletDiameterMeasurementLabel.AutoSize = true;
		this.BulletDiameterMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDiameterMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletDiameterMeasurementLabel.Location = new System.Drawing.Point(148, 76);
		this.BulletDiameterMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BulletDiameterMeasurementLabel.Name = "BulletDiameterMeasurementLabel";
		this.BulletDiameterMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.BulletDiameterMeasurementLabel.TabIndex = 46;
		this.BulletDiameterMeasurementLabel.Text = "in.";
		this.NeckTensionlabel.AutoSize = true;
		this.NeckTensionlabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.NeckTensionlabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NeckTensionlabel.Location = new System.Drawing.Point(538, 76);
		this.NeckTensionlabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.NeckTensionlabel.Name = "NeckTensionlabel";
		this.NeckTensionlabel.Size = new System.Drawing.Size(46, 13);
		this.NeckTensionlabel.TabIndex = 9;
		this.NeckTensionlabel.Text = "0.0000";
		this.TimesFiredLabel.AutoSize = true;
		this.TimesFiredLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TimesFiredLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TimesFiredLabel.Location = new System.Drawing.Point(146, 99);
		this.TimesFiredLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TimesFiredLabel.Name = "TimesFiredLabel";
		this.TimesFiredLabel.Size = new System.Drawing.Size(31, 13);
		this.TimesFiredLabel.TabIndex = 41;
		this.TimesFiredLabel.Text = "times";
		this.NeckWallMeasurementLabel.AutoSize = true;
		this.NeckWallMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NeckWallMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NeckWallMeasurementLabel.Location = new System.Drawing.Point(438, 76);
		this.NeckWallMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.NeckWallMeasurementLabel.Name = "NeckWallMeasurementLabel";
		this.NeckWallMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.NeckWallMeasurementLabel.TabIndex = 39;
		this.NeckWallMeasurementLabel.Text = "in.";
		this.TrimLengthMeasurementLabel.AutoSize = true;
		this.TrimLengthMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TrimLengthMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TrimLengthMeasurementLabel.Location = new System.Drawing.Point(146, 53);
		this.TrimLengthMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.TrimLengthMeasurementLabel.Name = "TrimLengthMeasurementLabel";
		this.TrimLengthMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.TrimLengthMeasurementLabel.TabIndex = 36;
		this.TrimLengthMeasurementLabel.Text = "in.";
		this.TestDataButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TestDataButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.TestDataButton.Location = new System.Drawing.Point(295, 145);
		this.TestDataButton.Margin = new System.Windows.Forms.Padding(2);
		this.TestDataButton.Name = "TestDataButton";
		this.TestDataButton.Size = new System.Drawing.Size(65, 19);
		this.TestDataButton.TabIndex = 17;
		this.TestDataButton.Text = "Test Data";
		this.TestDataButton.UseVisualStyleBackColor = true;
		this.HeadspaceMeasurementLabel.AutoSize = true;
		this.HeadspaceMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HeadspaceMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.HeadspaceMeasurementLabel.Location = new System.Drawing.Point(592, 53);
		this.HeadspaceMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.HeadspaceMeasurementLabel.Name = "HeadspaceMeasurementLabel";
		this.HeadspaceMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.HeadspaceMeasurementLabel.TabIndex = 35;
		this.HeadspaceMeasurementLabel.Text = "in.";
		this.NeckSizeMeasurementLabel.AutoSize = true;
		this.NeckSizeMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NeckSizeMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.NeckSizeMeasurementLabel.Location = new System.Drawing.Point(294, 76);
		this.NeckSizeMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.NeckSizeMeasurementLabel.Name = "NeckSizeMeasurementLabel";
		this.NeckSizeMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.NeckSizeMeasurementLabel.TabIndex = 34;
		this.NeckSizeMeasurementLabel.Text = "in.";
		this.CBTOMeasurementLabel.AutoSize = true;
		this.CBTOMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTOMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CBTOMeasurementLabel.Location = new System.Drawing.Point(437, 53);
		this.CBTOMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CBTOMeasurementLabel.Name = "CBTOMeasurementLabel";
		this.CBTOMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.CBTOMeasurementLabel.TabIndex = 33;
		this.CBTOMeasurementLabel.Text = "in.";
		this.COLMeasurementLabel.AutoSize = true;
		this.COLMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.COLMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.COLMeasurementLabel.Location = new System.Drawing.Point(294, 53);
		this.COLMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.COLMeasurementLabel.Name = "COLMeasurementLabel";
		this.COLMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.COLMeasurementLabel.TabIndex = 31;
		this.COLMeasurementLabel.Text = "in.";
		this.BatchCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BatchCostLabel.Location = new System.Drawing.Point(206, 149);
		this.BatchCostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BatchCostLabel.Name = "BatchCostLabel";
		this.BatchCostLabel.Size = new System.Drawing.Size(62, 14);
		this.BatchCostLabel.TabIndex = 25;
		this.BatchCostLabel.Text = "Batch Cost";
		this.CartridgeCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.CartridgeCostLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CartridgeCostLabel.Location = new System.Drawing.Point(86, 149);
		this.CartridgeCostLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.CartridgeCostLabel.Name = "CartridgeCostLabel";
		this.CartridgeCostLabel.Size = new System.Drawing.Size(62, 14);
		this.CartridgeCostLabel.TabIndex = 24;
		this.CartridgeCostLabel.Text = "Cart Cost";
		this.BatchDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		this.BatchDateTimePicker.Location = new System.Drawing.Point(344, 28);
		this.BatchDateTimePicker.Margin = new System.Windows.Forms.Padding(2);
		this.BatchDateTimePicker.Name = "BatchDateTimePicker";
		this.BatchDateTimePicker.Size = new System.Drawing.Size(80, 19);
		this.BatchDateTimePicker.TabIndex = 1;
		this.BatchIDLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchIDLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BatchIDLabel.Location = new System.Drawing.Point(50, 30);
		this.BatchIDLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.BatchIDLabel.Name = "BatchIDLabel";
		this.BatchIDLabel.Size = new System.Drawing.Size(83, 17);
		this.BatchIDLabel.TabIndex = 9;
		this.BatchIDLabel.Text = "99999";
		this.groupBox4.Controls.Add(this.FirearmTransferButton);
		this.groupBox4.Controls.Add(this.FirearmJumpMeasurementLabel);
		this.groupBox4.Controls.Add(this.FirearmJumpLabel);
		this.groupBox4.Controls.Add(label25);
		this.groupBox4.Controls.Add(this.FirearmNeckMeasurementLabel);
		this.groupBox4.Controls.Add(this.FirearmCOLMeasurementLabel);
		this.groupBox4.Controls.Add(this.FirearmCBTOMeasurementLabel);
		this.groupBox4.Controls.Add(this.FirearmHeadSpaceMeasurementLabel);
		this.groupBox4.Controls.Add(this.FirearmNeckLabel);
		this.groupBox4.Controls.Add(label18);
		this.groupBox4.Controls.Add(this.FirearmHeadSpaceLabel);
		this.groupBox4.Controls.Add(label17);
		this.groupBox4.Controls.Add(this.FirearmCBTOLabel);
		this.groupBox4.Controls.Add(this.FirearmCOLLabel);
		this.groupBox4.Controls.Add(label10);
		this.groupBox4.Controls.Add(this.FirearmCombo);
		this.groupBox4.Controls.Add(label11);
		this.groupBox4.Controls.Add(label12);
		this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox4.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.groupBox4.Location = new System.Drawing.Point(314, 283);
		this.groupBox4.Margin = new System.Windows.Forms.Padding(2);
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.Padding = new System.Windows.Forms.Padding(2);
		this.groupBox4.Size = new System.Drawing.Size(321, 116);
		this.groupBox4.TabIndex = 5;
		this.groupBox4.TabStop = false;
		this.groupBox4.Text = "Firearm Specific";
		this.FirearmTransferButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTransferButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmTransferButton.Location = new System.Drawing.Point(193, 85);
		this.FirearmTransferButton.Name = "FirearmTransferButton";
		this.FirearmTransferButton.Size = new System.Drawing.Size(75, 23);
		this.FirearmTransferButton.TabIndex = 43;
		this.FirearmTransferButton.Text = "Transfer";
		this.FirearmTransferButton.UseVisualStyleBackColor = true;
		this.FirearmJumpMeasurementLabel.AutoSize = true;
		this.FirearmJumpMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmJumpMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmJumpMeasurementLabel.Location = new System.Drawing.Point(146, 90);
		this.FirearmJumpMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmJumpMeasurementLabel.Name = "FirearmJumpMeasurementLabel";
		this.FirearmJumpMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.FirearmJumpMeasurementLabel.TabIndex = 42;
		this.FirearmJumpMeasurementLabel.Text = "in.";
		this.FirearmJumpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmJumpLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmJumpLabel.Location = new System.Drawing.Point(89, 88);
		this.FirearmJumpLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmJumpLabel.Name = "FirearmJumpLabel";
		this.FirearmJumpLabel.Size = new System.Drawing.Size(53, 14);
		this.FirearmJumpLabel.TabIndex = 41;
		this.FirearmJumpLabel.Text = "Firearm CBTO";
		this.FirearmNeckMeasurementLabel.AutoSize = true;
		this.FirearmNeckMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmNeckMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmNeckMeasurementLabel.Location = new System.Drawing.Point(296, 70);
		this.FirearmNeckMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmNeckMeasurementLabel.Name = "FirearmNeckMeasurementLabel";
		this.FirearmNeckMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.FirearmNeckMeasurementLabel.TabIndex = 39;
		this.FirearmNeckMeasurementLabel.Text = "in.";
		this.FirearmCOLMeasurementLabel.AutoSize = true;
		this.FirearmCOLMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCOLMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCOLMeasurementLabel.Location = new System.Drawing.Point(146, 50);
		this.FirearmCOLMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmCOLMeasurementLabel.Name = "FirearmCOLMeasurementLabel";
		this.FirearmCOLMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.FirearmCOLMeasurementLabel.TabIndex = 38;
		this.FirearmCOLMeasurementLabel.Text = "in.";
		this.FirearmCBTOMeasurementLabel.AutoSize = true;
		this.FirearmCBTOMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCBTOMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCBTOMeasurementLabel.Location = new System.Drawing.Point(146, 70);
		this.FirearmCBTOMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmCBTOMeasurementLabel.Name = "FirearmCBTOMeasurementLabel";
		this.FirearmCBTOMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.FirearmCBTOMeasurementLabel.TabIndex = 37;
		this.FirearmCBTOMeasurementLabel.Text = "in.";
		this.FirearmHeadSpaceMeasurementLabel.AutoSize = true;
		this.FirearmHeadSpaceMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmHeadSpaceMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmHeadSpaceMeasurementLabel.Location = new System.Drawing.Point(296, 50);
		this.FirearmHeadSpaceMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmHeadSpaceMeasurementLabel.Name = "FirearmHeadSpaceMeasurementLabel";
		this.FirearmHeadSpaceMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.FirearmHeadSpaceMeasurementLabel.TabIndex = 36;
		this.FirearmHeadSpaceMeasurementLabel.Text = "in.";
		this.FirearmNeckLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmNeckLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmNeckLabel.Location = new System.Drawing.Point(239, 68);
		this.FirearmNeckLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmNeckLabel.Name = "FirearmNeckLabel";
		this.FirearmNeckLabel.Size = new System.Drawing.Size(53, 14);
		this.FirearmNeckLabel.TabIndex = 27;
		this.FirearmNeckLabel.Text = "Firearm Neck";
		this.FirearmHeadSpaceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmHeadSpaceLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmHeadSpaceLabel.Location = new System.Drawing.Point(239, 48);
		this.FirearmHeadSpaceLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmHeadSpaceLabel.Name = "FirearmHeadSpaceLabel";
		this.FirearmHeadSpaceLabel.Size = new System.Drawing.Size(53, 14);
		this.FirearmHeadSpaceLabel.TabIndex = 25;
		this.FirearmHeadSpaceLabel.Text = "Firearm HeadSpace";
		this.FirearmCBTOLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCBTOLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCBTOLabel.Location = new System.Drawing.Point(89, 68);
		this.FirearmCBTOLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmCBTOLabel.Name = "FirearmCBTOLabel";
		this.FirearmCBTOLabel.Size = new System.Drawing.Size(53, 14);
		this.FirearmCBTOLabel.TabIndex = 23;
		this.FirearmCBTOLabel.Text = "Firearm CBTO";
		this.FirearmCOLLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCOLLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCOLLabel.Location = new System.Drawing.Point(89, 48);
		this.FirearmCOLLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FirearmCOLLabel.Name = "FirearmCOLLabel";
		this.FirearmCOLLabel.Size = new System.Drawing.Size(53, 14);
		this.FirearmCOLLabel.TabIndex = 22;
		this.FirearmCOLLabel.Text = "Firearm COL";
		this.FirearmCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmCombo.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FirearmCombo.FormattingEnabled = true;
		this.FirearmCombo.Location = new System.Drawing.Point(56, 22);
		this.FirearmCombo.Margin = new System.Windows.Forms.Padding(2);
		this.FirearmCombo.Name = "FirearmCombo";
		this.FirearmCombo.Size = new System.Drawing.Size(250, 21);
		this.FirearmCombo.TabIndex = 0;
		this.LoadDetailsGroup.Controls.Add(this.OCWLabel);
		this.LoadDetailsGroup.Controls.Add(this.OCWCheckBox);
		this.LoadDetailsGroup.Controls.Add(this.ViewChargeButton);
		this.LoadDetailsGroup.Controls.Add(this.LoadPressureLabel);
		this.LoadDetailsGroup.Controls.Add(this.PressureLabel);
		this.LoadDetailsGroup.Controls.Add(this.FillRatioPctLabel);
		this.LoadDetailsGroup.Controls.Add(this.LoadCOLMeasurementLabel);
		this.LoadDetailsGroup.Controls.Add(this.MuzzleVelocityLabel);
		this.LoadDetailsGroup.Controls.Add(this.LoadMuzzleVelocityLabel);
		this.LoadDetailsGroup.Controls.Add(this.FillRatioLabel);
		this.LoadDetailsGroup.Controls.Add(this.LoadFillRatioLabel);
		this.LoadDetailsGroup.Controls.Add(this.LoadCOLLabel);
		this.LoadDetailsGroup.Controls.Add(this.LoadCOALLabel);
		this.LoadDetailsGroup.Controls.Add(this.ChargeCombo);
		this.LoadDetailsGroup.Controls.Add(this.PowderChargeLabel);
		this.LoadDetailsGroup.Controls.Add(this.PowderChargeMeasurementLabel);
		this.LoadDetailsGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDetailsGroup.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.LoadDetailsGroup.Location = new System.Drawing.Point(7, 283);
		this.LoadDetailsGroup.Margin = new System.Windows.Forms.Padding(2);
		this.LoadDetailsGroup.Name = "LoadDetailsGroup";
		this.LoadDetailsGroup.Padding = new System.Windows.Forms.Padding(2);
		this.LoadDetailsGroup.Size = new System.Drawing.Size(303, 116);
		this.LoadDetailsGroup.TabIndex = 4;
		this.LoadDetailsGroup.TabStop = false;
		this.LoadDetailsGroup.Text = "Load Details";
		this.OCWLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.OCWLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.OCWLabel.Location = new System.Drawing.Point(249, 90);
		this.OCWLabel.Name = "OCWLabel";
		this.OCWLabel.Size = new System.Drawing.Size(33, 13);
		this.OCWLabel.TabIndex = 44;
		this.OCWLabel.Text = "OCW";
		this.OCWCheckBox.AutoSize = true;
		this.OCWCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.OCWCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.OCWCheckBox.Location = new System.Drawing.Point(10, 24);
		this.OCWCheckBox.Name = "OCWCheckBox";
		this.OCWCheckBox.Size = new System.Drawing.Size(58, 17);
		this.OCWCheckBox.TabIndex = 43;
		this.OCWCheckBox.Text = "OCW?";
		this.OCWCheckBox.UseVisualStyleBackColor = true;
		this.PressureLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.PressureLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PressureLabel.Location = new System.Drawing.Point(72, 88);
		this.PressureLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.PressureLabel.Name = "PressureLabel";
		this.PressureLabel.Size = new System.Drawing.Size(176, 14);
		this.PressureLabel.TabIndex = 40;
		this.PressureLabel.Text = "Pressure";
		this.FillRatioPctLabel.AutoSize = true;
		this.FillRatioPctLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FillRatioPctLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FillRatioPctLabel.Location = new System.Drawing.Point(234, 50);
		this.FillRatioPctLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FillRatioPctLabel.Name = "FillRatioPctLabel";
		this.FillRatioPctLabel.Size = new System.Drawing.Size(15, 13);
		this.FillRatioPctLabel.TabIndex = 38;
		this.FillRatioPctLabel.Text = "%";
		this.LoadCOLMeasurementLabel.AutoSize = true;
		this.LoadCOLMeasurementLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadCOLMeasurementLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadCOLMeasurementLabel.Location = new System.Drawing.Point(104, 50);
		this.LoadCOLMeasurementLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LoadCOLMeasurementLabel.Name = "LoadCOLMeasurementLabel";
		this.LoadCOLMeasurementLabel.Size = new System.Drawing.Size(18, 13);
		this.LoadCOLMeasurementLabel.TabIndex = 29;
		this.LoadCOLMeasurementLabel.Text = "in.";
		this.MuzzleVelocityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.MuzzleVelocityLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.MuzzleVelocityLabel.Location = new System.Drawing.Point(72, 68);
		this.MuzzleVelocityLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.MuzzleVelocityLabel.Name = "MuzzleVelocityLabel";
		this.MuzzleVelocityLabel.Size = new System.Drawing.Size(176, 14);
		this.MuzzleVelocityLabel.TabIndex = 28;
		this.MuzzleVelocityLabel.Text = "Muzzle Velocity";
		this.FillRatioLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.FillRatioLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.FillRatioLabel.Location = new System.Drawing.Point(191, 48);
		this.FillRatioLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.FillRatioLabel.Name = "FillRatioLabel";
		this.FillRatioLabel.Size = new System.Drawing.Size(39, 14);
		this.FillRatioLabel.TabIndex = 26;
		this.FillRatioLabel.Text = "Fill Ratio";
		this.LoadCOLLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadCOLLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.LoadCOLLabel.Location = new System.Drawing.Point(47, 48);
		this.LoadCOLLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.LoadCOLLabel.Name = "LoadCOLLabel";
		this.LoadCOLLabel.Size = new System.Drawing.Size(53, 14);
		this.LoadCOLLabel.TabIndex = 24;
		this.LoadCOLLabel.Text = "Load COL";
		this.ChargeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ChargeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ChargeCombo.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ChargeCombo.FormattingEnabled = true;
		this.ChargeCombo.Location = new System.Drawing.Point(172, 22);
		this.ChargeCombo.Margin = new System.Windows.Forms.Padding(2);
		this.ChargeCombo.Name = "ChargeCombo";
		this.ChargeCombo.Size = new System.Drawing.Size(56, 21);
		this.ChargeCombo.TabIndex = 0;
		this.LoadDataGroupBox.Controls.Add(this.BatchLoadLabel);
		this.LoadDataGroupBox.Controls.Add(this.FirearmTypeCombo);
		this.LoadDataGroupBox.Controls.Add(this.PowderCombo);
		this.LoadDataGroupBox.Controls.Add(label20);
		this.LoadDataGroupBox.Controls.Add(this.BulletCombo);
		this.LoadDataGroupBox.Controls.Add(label19);
		this.LoadDataGroupBox.Controls.Add(this.CaliberCombo);
		this.LoadDataGroupBox.Controls.Add(label14);
		this.LoadDataGroupBox.Controls.Add(this.LoadDetailsGroup);
		this.LoadDataGroupBox.Controls.Add(label13);
		this.LoadDataGroupBox.Controls.Add(this.groupBox4);
		this.LoadDataGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.LoadDataGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LoadDataGroupBox.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.LoadDataGroupBox.Location = new System.Drawing.Point(10, 10);
		this.LoadDataGroupBox.Margin = new System.Windows.Forms.Padding(2);
		this.LoadDataGroupBox.Name = "LoadDataGroupBox";
		this.LoadDataGroupBox.Padding = new System.Windows.Forms.Padding(2);
		this.LoadDataGroupBox.Size = new System.Drawing.Size(650, 410);
		this.LoadDataGroupBox.TabIndex = 0;
		this.LoadDataGroupBox.TabStop = false;
		this.LoadDataGroupBox.Text = "Load Selection";
		this.BatchLoadLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BatchLoadLabel.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BatchLoadLabel.Location = new System.Drawing.Point(5, 71);
		this.BatchLoadLabel.Name = "BatchLoadLabel";
		this.BatchLoadLabel.Size = new System.Drawing.Size(630, 13);
		this.BatchLoadLabel.TabIndex = 31;
		this.BatchLoadLabel.Text = "Double-Click a Load below to view it.";
		this.BatchLoadLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.PowderCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.PowderCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.PowderCombo.ForeColor = System.Drawing.SystemColors.ControlText;
		this.PowderCombo.FormattingEnabled = true;
		this.PowderCombo.Location = new System.Drawing.Point(366, 46);
		this.PowderCombo.Margin = new System.Windows.Forms.Padding(2);
		this.PowderCombo.Name = "PowderCombo";
		this.PowderCombo.Size = new System.Drawing.Size(150, 21);
		this.PowderCombo.TabIndex = 3;
		this.BulletCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BulletCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletCombo.ForeColor = System.Drawing.SystemColors.ControlText;
		this.BulletCombo.FormattingEnabled = true;
		this.BulletCombo.Location = new System.Drawing.Point(366, 21);
		this.BulletCombo.Margin = new System.Windows.Forms.Padding(2);
		this.BulletCombo.Name = "BulletCombo";
		this.BulletCombo.Size = new System.Drawing.Size(250, 21);
		this.BulletCombo.TabIndex = 2;
		this.CaliberCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CaliberCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaliberCombo.ForeColor = System.Drawing.SystemColors.ControlText;
		this.CaliberCombo.FormattingEnabled = true;
		this.CaliberCombo.Location = new System.Drawing.Point(91, 46);
		this.CaliberCombo.Margin = new System.Windows.Forms.Padding(2);
		this.CaliberCombo.Name = "CaliberCombo";
		this.CaliberCombo.Size = new System.Drawing.Size(200, 21);
		this.CaliberCombo.TabIndex = 1;
		this.PrintButton.Location = new System.Drawing.Point(295, 616);
		this.PrintButton.Margin = new System.Windows.Forms.Padding(2);
		this.PrintButton.Name = "PrintButton";
		this.PrintButton.Size = new System.Drawing.Size(56, 19);
		this.PrintButton.TabIndex = 3;
		this.PrintButton.Text = "Print";
		this.PrintButton.UseVisualStyleBackColor = true;
		this.JumpTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.JumpTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.JumpTextBox.Location = new System.Drawing.Point(541, 118);
		this.JumpTextBox.MaxLength = 5;
		this.JumpTextBox.MaxValue = 0.0;
		this.JumpTextBox.MinValue = 0.0;
		this.JumpTextBox.Name = "JumpTextBox";
		this.JumpTextBox.NumDecimals = 3;
		this.JumpTextBox.Size = new System.Drawing.Size(46, 20);
		this.JumpTextBox.TabIndex = 50;
		this.JumpTextBox.Text = "0.000";
		this.JumpTextBox.ToolTip = "";
		this.JumpTextBox.Value = 0.0;
		this.JumpTextBox.ZeroAllowed = true;
		this.UserIDTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.UserIDTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.UserIDTextBox.Location = new System.Drawing.Point(188, 27);
		this.UserIDTextBox.MaxLength = 15;
		this.UserIDTextBox.Name = "UserIDTextBox";
		this.UserIDTextBox.Required = false;
		this.UserIDTextBox.Size = new System.Drawing.Size(105, 20);
		this.UserIDTextBox.TabIndex = 0;
		this.UserIDTextBox.ToolTip = "";
		this.UserIDTextBox.ValidChars = "";
		this.UserIDTextBox.Value = "";
		this.BulletDiameterTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.BulletDiameterTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BulletDiameterTextBox.Location = new System.Drawing.Point(97, 73);
		this.BulletDiameterTextBox.MaxLength = 6;
		this.BulletDiameterTextBox.MaxValue = 0.0;
		this.BulletDiameterTextBox.MinValue = 0.0;
		this.BulletDiameterTextBox.Name = "BulletDiameterTextBox";
		this.BulletDiameterTextBox.NumDecimals = 4;
		this.BulletDiameterTextBox.Size = new System.Drawing.Size(45, 20);
		this.BulletDiameterTextBox.TabIndex = 7;
		this.BulletDiameterTextBox.Text = "0.0000";
		this.BulletDiameterTextBox.ToolTip = "";
		this.BulletDiameterTextBox.Value = 0.0;
		this.BulletDiameterTextBox.ZeroAllowed = true;
		this.NeckWallTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.NeckWallTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NeckWallTextBox.Location = new System.Drawing.Point(388, 73);
		this.NeckWallTextBox.MaxLength = 6;
		this.NeckWallTextBox.MaxValue = 0.0;
		this.NeckWallTextBox.MinValue = 0.0;
		this.NeckWallTextBox.Name = "NeckWallTextBox";
		this.NeckWallTextBox.NumDecimals = 4;
		this.NeckWallTextBox.Size = new System.Drawing.Size(45, 20);
		this.NeckWallTextBox.TabIndex = 9;
		this.NeckWallTextBox.Text = "0.0000";
		this.NeckWallTextBox.ToolTip = "";
		this.NeckWallTextBox.Value = 0.0;
		this.NeckWallTextBox.ZeroAllowed = true;
		this.HeadSpaceTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.HeadSpaceTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.HeadSpaceTextBox.Location = new System.Drawing.Point(541, 50);
		this.HeadSpaceTextBox.MaxLength = 5;
		this.HeadSpaceTextBox.MaxValue = 0.0;
		this.HeadSpaceTextBox.MinValue = 0.0;
		this.HeadSpaceTextBox.Name = "HeadSpaceTextBox";
		this.HeadSpaceTextBox.NumDecimals = 3;
		this.HeadSpaceTextBox.Size = new System.Drawing.Size(46, 20);
		this.HeadSpaceTextBox.TabIndex = 6;
		this.HeadSpaceTextBox.Text = "0.000";
		this.HeadSpaceTextBox.ToolTip = "";
		this.HeadSpaceTextBox.Value = 0.0;
		this.HeadSpaceTextBox.ZeroAllowed = true;
		this.NumRoundsTextBox.BackColor = System.Drawing.Color.LightPink;
		this.NumRoundsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NumRoundsTextBox.Location = new System.Drawing.Point(500, 27);
		this.NumRoundsTextBox.MaxLength = 5;
		this.NumRoundsTextBox.MaxValue = 0;
		this.NumRoundsTextBox.MinValue = 1;
		this.NumRoundsTextBox.Name = "NumRoundsTextBox";
		this.NumRoundsTextBox.Required = false;
		this.NumRoundsTextBox.Size = new System.Drawing.Size(45, 20);
		this.NumRoundsTextBox.TabIndex = 2;
		this.NumRoundsTextBox.Text = "0";
		this.NumRoundsTextBox.ToolTip = "";
		this.NumRoundsTextBox.Value = 0;
		this.TimesFiredTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.TimesFiredTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TimesFiredTextBox.Location = new System.Drawing.Point(98, 96);
		this.TimesFiredTextBox.MaxLength = 2;
		this.TimesFiredTextBox.MaxValue = 50;
		this.TimesFiredTextBox.MinValue = 0;
		this.TimesFiredTextBox.Name = "TimesFiredTextBox";
		this.TimesFiredTextBox.Required = false;
		this.TimesFiredTextBox.Size = new System.Drawing.Size(43, 20);
		this.TimesFiredTextBox.TabIndex = 10;
		this.TimesFiredTextBox.Text = "0";
		this.TimesFiredTextBox.ToolTip = "";
		this.TimesFiredTextBox.Value = 0;
		this.NeckSizeTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.NeckSizeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.NeckSizeTextBox.Location = new System.Drawing.Point(244, 73);
		this.NeckSizeTextBox.MaxLength = 6;
		this.NeckSizeTextBox.MaxValue = 0.0;
		this.NeckSizeTextBox.MinValue = 0.0;
		this.NeckSizeTextBox.Name = "NeckSizeTextBox";
		this.NeckSizeTextBox.NumDecimals = 4;
		this.NeckSizeTextBox.Size = new System.Drawing.Size(45, 20);
		this.NeckSizeTextBox.TabIndex = 8;
		this.NeckSizeTextBox.Text = "0.0000";
		this.NeckSizeTextBox.ToolTip = "";
		this.NeckSizeTextBox.Value = 0.0;
		this.NeckSizeTextBox.ZeroAllowed = true;
		this.CBTOTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CBTOTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTOTextBox.Location = new System.Drawing.Point(388, 50);
		this.CBTOTextBox.MaxLength = 5;
		this.CBTOTextBox.MaxValue = 0.0;
		this.CBTOTextBox.MinValue = 0.0;
		this.CBTOTextBox.Name = "CBTOTextBox";
		this.CBTOTextBox.NumDecimals = 3;
		this.CBTOTextBox.Size = new System.Drawing.Size(44, 20);
		this.CBTOTextBox.TabIndex = 5;
		this.CBTOTextBox.Text = "0.000";
		this.CBTOTextBox.ToolTip = "";
		this.CBTOTextBox.Value = 0.0;
		this.CBTOTextBox.ZeroAllowed = true;
		this.COALTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.COALTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.COALTextBox.Location = new System.Drawing.Point(245, 50);
		this.COALTextBox.MaxLength = 5;
		this.COALTextBox.MaxValue = 0.0;
		this.COALTextBox.MinValue = 0.0;
		this.COALTextBox.Name = "COALTextBox";
		this.COALTextBox.NumDecimals = 3;
		this.COALTextBox.Size = new System.Drawing.Size(44, 20);
		this.COALTextBox.TabIndex = 4;
		this.COALTextBox.Text = "0.000";
		this.COALTextBox.ToolTip = "";
		this.COALTextBox.Value = 0.0;
		this.COALTextBox.ZeroAllowed = true;
		this.CaseTrimLengthTextBox.BackColor = System.Drawing.SystemColors.Window;
		this.CaseTrimLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CaseTrimLengthTextBox.Location = new System.Drawing.Point(97, 50);
		this.CaseTrimLengthTextBox.MaxLength = 5;
		this.CaseTrimLengthTextBox.MaxValue = 0.0;
		this.CaseTrimLengthTextBox.MinValue = 0.0;
		this.CaseTrimLengthTextBox.Name = "CaseTrimLengthTextBox";
		this.CaseTrimLengthTextBox.NumDecimals = 3;
		this.CaseTrimLengthTextBox.Size = new System.Drawing.Size(44, 20);
		this.CaseTrimLengthTextBox.TabIndex = 3;
		this.CaseTrimLengthTextBox.Text = "0.000";
		this.CaseTrimLengthTextBox.ToolTip = "";
		this.CaseTrimLengthTextBox.Value = 0.0;
		this.CaseTrimLengthTextBox.ZeroAllowed = true;
		this.ViewChargeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ViewChargeButton.ForeColor = System.Drawing.SystemColors.ControlText;
		this.ViewChargeButton.Location = new System.Drawing.Point(253, 20);
		this.ViewChargeButton.Name = "ViewChargeButton";
		this.ViewChargeButton.ShowToolTips = true;
		this.ViewChargeButton.Size = new System.Drawing.Size(39, 20);
		this.ViewChargeButton.TabIndex = 42;
		this.ViewChargeButton.Text = "View";
		this.ViewChargeButton.ToolTip = "";
		this.ViewChargeButton.UseVisualStyleBackColor = true;
		this.FirearmTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FirearmTypeCombo.DropDownWidth = 115;
		this.FirearmTypeCombo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.FirearmTypeCombo.FormattingEnabled = true;
		this.FirearmTypeCombo.IncludeAny = false;
		this.FirearmTypeCombo.IncludeShotgun = false;
		this.FirearmTypeCombo.Items.AddRange(new object[12]
		{
			"Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle", "Handgun", "Rifle",
			"Handgun", "Rifle"
		});
		this.FirearmTypeCombo.Location = new System.Drawing.Point(91, 21);
		this.FirearmTypeCombo.Name = "FirearmTypeCombo";
		this.FirearmTypeCombo.ShowToolTips = true;
		this.FirearmTypeCombo.Size = new System.Drawing.Size(100, 21);
		this.FirearmTypeCombo.TabIndex = 0;
		this.FirearmTypeCombo.ToolTip = "";
		this.FirearmTypeCombo.Value = ReloadersWorkShop.cFirearm.eFireArmType.Handgun;
		this.GasCheckCheckBox.AutoCheck = false;
		this.GasCheckCheckBox.AutoSize = true;
		this.GasCheckCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GasCheckCheckBox.ForeColor = System.Drawing.SystemColors.ControlText;
		this.GasCheckCheckBox.Location = new System.Drawing.Point(98, 120);
		this.GasCheckCheckBox.Name = "GasCheckCheckBox";
		this.GasCheckCheckBox.Size = new System.Drawing.Size(79, 17);
		this.GasCheckCheckBox.TabIndex = 53;
		this.GasCheckCheckBox.Text = "Gas Check";
		this.GasCheckCheckBox.UseVisualStyleBackColor = true;
		base.AcceptButton = this.BatchOKButton;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.BatchCancelButton;
		base.ClientSize = new System.Drawing.Size(685, 632);
		base.ControlBox = false;
		base.Controls.Add(this.PrintButton);
		base.Controls.Add(this.BatchCancelButton);
		base.Controls.Add(this.BatchOKButton);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.LoadDataGroupBox);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cBatchForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Batch";
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		this.LoadDetailsGroup.ResumeLayout(false);
		this.LoadDetailsGroup.PerformLayout();
		this.LoadDataGroupBox.ResumeLayout(false);
		this.LoadDataGroupBox.PerformLayout();
		base.ResumeLayout(false);
	}
}
