using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using CommonLib.Controls;

namespace ReloadersWorkShop;

public partial class cBatchForm
{
	private Label CrimpTypeLabel;

	private ComboBox CrimpTypeCombo;

	private Label CrimpDieLabel;

	private ComboBox CrimpDieCombo;

	private Label CrimpDiameterLabel;

	private cDoubleValueTextBox CrimpDiameterTextBox;

	private Label CrimpDiameterMeasurementLabel;

	private Label BaseToShoulderLabel;

	private cDoubleValueTextBox BaseToShoulderTextBox;

	private Label BaseToShoulderMeasurementLabel;

	private Label CaseLubeLabel;

	private ComboBox CaseLubeCombo;

	private CheckBox OldPrimersCheckBox;

	private CheckBox OldPowderCheckBox;

	private Label ExpanderTypeLabel;

	private ComboBox ExpanderTypeCombo;

	private Label ExpanderDiameterLabel;

	private cDoubleValueTextBox ExpanderDiameterTextBox;

	private Label ExpanderDiameterMeasurementLabel;

	// Control.Visible is false for every control until the form is shown, so read the control's own flag.
	private static bool OwnVisible(Control control)
	{
		MethodInfo method = typeof(Control).GetMethod("GetState", BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[] { typeof(int) }, null);
		return method != null ? (bool)method.Invoke(control, new object[] { 2 }) : control.Visible;
	}

	private Button FieldsButton;

	private ContextMenuStrip FieldsMenu;

	private ToolStripMenuItem ShowAllFieldsMenuItem;

	private ToolStripMenuItem FieldSettingsMenuItem;

	private bool m_fShowAllFields;

	private Dictionary<Control, int> m_OriginalTops;

	private Dictionary<Control, bool> m_OriginalVisible;

	private int m_nOriginalGroupHeight;

	private Label NewLabel(string text, int x, int y)
	{
		return new Label
		{
			AutoSize = true,
			Font = new Font("Microsoft Sans Serif", 8.25f),
			ForeColor = SystemColors.ControlText,
			Location = new Point(x, y + 3),
			Text = text
		};
	}

	private cDoubleValueTextBox NewDimensionBox(int x, int y, int tabIndex)
	{
		return new cDoubleValueTextBox
		{
			Font = new Font("Microsoft Sans Serif", 8.25f),
			Location = new Point(x, y),
			Size = new Size(55, 20),
			MaxLength = 5,
			NumDecimals = 3,
			ZeroAllowed = true,
			TabIndex = tabIndex
		};
	}

	private ComboBox NewComboBox(int x, int y, int width, int tabIndex, bool fDropDownList)
	{
		return new ComboBox
		{
			Font = new Font("Microsoft Sans Serif", 8.25f),
			Location = new Point(x, y),
			Size = new Size(width, 21),
			DropDownStyle = fDropDownList ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown,
			TabIndex = tabIndex
		};
	}

	// Adds two rows of extra batch fields above Notes and shifts Notes and the buttons down.
	private void InitializeExtraFields()
	{
		const int rowShift = 78;
		const int row1 = 172;
		const int row2 = 198;
		const int row3 = 224;
		NotesLabel.Top += rowShift;
		NotesTextBox.Top += rowShift;
		groupBox2.Height += rowShift;
		BatchOKButton.Top += rowShift;
		PrintButton.Top += rowShift;
		BatchCancelButton.Top += rowShift;

		CrimpTypeLabel = NewLabel("Crimp Type:", 10, row1);
		CrimpTypeCombo = NewComboBox(80, row1, 80, 60, true);
		foreach (cBatch.eCrimpType value in Enum.GetValues(typeof(cBatch.eCrimpType)))
		{
			CrimpTypeCombo.Items.Add(value);
		}
		CrimpTypeCombo.SelectedIndex = 0;
		CrimpDieLabel = NewLabel("Crimp Die:", 175, row1);
		CrimpDieCombo = NewComboBox(235, row1, 150, 61, false);
		CrimpDiameterLabel = NewLabel("Crimp Diameter:", 400, row1);
		CrimpDiameterTextBox = NewDimensionBox(490, row1, 62);
		CrimpDiameterMeasurementLabel = NewLabel("in.", 556, row1);

		BaseToShoulderLabel = NewLabel("Base to Shoulder:", 10, row2);
		BaseToShoulderTextBox = NewDimensionBox(105, row2, 63);
		BaseToShoulderMeasurementLabel = NewLabel("in.", 165, row2);
		CaseLubeLabel = NewLabel("Case Lube:", 205, row2);
		CaseLubeCombo = NewComboBox(270, row2, 150, 64, false);
		OldPrimersCheckBox = new CheckBox { AutoSize = true, Font = new Font("Microsoft Sans Serif", 8.25f), Location = new Point(440, row2 + 2), Text = "Old Primers", TabIndex = 65 };
		OldPowderCheckBox = new CheckBox { AutoSize = true, Font = new Font("Microsoft Sans Serif", 8.25f), Location = new Point(540, row2 + 2), Text = "Old Powder", TabIndex = 66 };

		ExpanderTypeLabel = NewLabel("Expander Type:", 10, row3);
		ExpanderTypeCombo = NewComboBox(95, row3, 150, 67, false);
		ExpanderDiameterLabel = NewLabel("Expander Diameter:", 265, row3);
		ExpanderDiameterTextBox = NewDimensionBox(375, row3, 68);
		ExpanderDiameterMeasurementLabel = NewLabel("in.", 436, row3);
		groupBox2.Controls.AddRange(new Control[] { ExpanderTypeLabel, ExpanderTypeCombo, ExpanderDiameterLabel, ExpanderDiameterTextBox, ExpanderDiameterMeasurementLabel });

		groupBox2.Controls.AddRange(new Control[]
		{
			CrimpTypeLabel, CrimpTypeCombo, CrimpDieLabel, CrimpDieCombo, CrimpDiameterLabel, CrimpDiameterTextBox, CrimpDiameterMeasurementLabel,
			BaseToShoulderLabel, BaseToShoulderTextBox, BaseToShoulderMeasurementLabel, CaseLubeLabel, CaseLubeCombo, OldPrimersCheckBox, OldPowderCheckBox
		});
	}

	// Called once m_DataFiles and the view mode are known.
	private void FinishExtraFields()
	{
		FillAutoComplete(CrimpDieCombo, b => b.CrimpDie);
		FillAutoComplete(CaseLubeCombo, b => b.CaseLube);
		FillAutoComplete(ExpanderTypeCombo, b => b.ExpanderType);
		FieldsButton = new Button
		{
			Text = "Fields...",
			Size = new Size(90, BatchCancelButton.Height),
			TabIndex = 70
		};
		FieldsButton.Location = new Point(groupBox2.Right - FieldsButton.Width, BatchCancelButton.Top);
		ShowAllFieldsMenuItem = new ToolStripMenuItem("Show all fields") { CheckOnClick = true };
		ShowAllFieldsMenuItem.CheckedChanged += OnShowAllFieldsChanged;
		FieldSettingsMenuItem = new ToolStripMenuItem("Field visibility settings...");
		FieldSettingsMenuItem.Click += OnFieldSettingsClicked;
		FieldsMenu = new ContextMenuStrip();
		FieldsMenu.Items.Add(ShowAllFieldsMenuItem);
		FieldsMenu.Items.Add(new ToolStripSeparator());
		FieldsMenu.Items.Add(FieldSettingsMenuItem);
		FieldsMenu.Opening += OnFieldsMenuOpening;
		FieldsButton.Click += delegate { FieldsMenu.Show(FieldsButton, new Point(0, FieldsButton.Height)); };
		Controls.Add(FieldsButton);
		if (m_fViewOnly || m_fUserViewOnly || (m_Batch != null && m_Batch.Archived))
		{
			CrimpTypeCombo.Enabled = false;
			CrimpDieCombo.Enabled = false;
			CaseLubeCombo.Enabled = false;
			ExpanderTypeCombo.Enabled = false;
			ExpanderDiameterTextBox.ReadOnly = true;
			CrimpDiameterTextBox.ReadOnly = true;
			BaseToShoulderTextBox.ReadOnly = true;
			OldPrimersCheckBox.Enabled = false;
			OldPowderCheckBox.Enabled = false;
		}
		ApplyFieldVisibility();
	}

	private void FillAutoComplete(ComboBox combo, Func<cBatch, string> selector)
	{
		HashSet<string> values = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (cBatch batch in m_DataFiles.BatchList)
		{
			string value = selector(batch);
			if (!string.IsNullOrWhiteSpace(value))
			{
				values.Add(value.Trim());
			}
		}
		combo.Items.Clear();
		combo.Items.AddRange(values.OrderBy(v => v, StringComparer.OrdinalIgnoreCase).ToArray());
		combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
		combo.AutoCompleteSource = AutoCompleteSource.ListItems;
	}

	private void SetExtraFieldInputParameters()
	{
		cDataFiles.SetMetricLabel(CrimpDiameterMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(BaseToShoulderMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetMetricLabel(ExpanderDiameterMeasurementLabel, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(ExpanderDiameterTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(CrimpDiameterTextBox, cDataFiles.eDataType.Dimension);
		cDataFiles.SetInputParameters(BaseToShoulderTextBox, cDataFiles.eDataType.Dimension);
	}

	private void PopulateExtraFieldData()
	{
		CrimpTypeCombo.SelectedItem = m_Batch.CrimpType;
		CrimpDieCombo.Text = m_Batch.CrimpDie;
		CrimpDiameterTextBox.Value = cDataFiles.StandardToMetric(m_Batch.CrimpDiameter, cDataFiles.eDataType.Dimension);
		BaseToShoulderTextBox.Value = cDataFiles.StandardToMetric(m_Batch.BaseToShoulder, cDataFiles.eDataType.Dimension);
		OldPrimersCheckBox.Checked = m_Batch.OldPrimers;
		OldPowderCheckBox.Checked = m_Batch.OldPowder;
		CaseLubeCombo.Text = m_Batch.CaseLube;
		ExpanderTypeCombo.Text = m_Batch.ExpanderType;
		ExpanderDiameterTextBox.Value = cDataFiles.StandardToMetric(m_Batch.ExpanderDiameter, cDataFiles.eDataType.Dimension);
	}

	private void GetExtraFieldData()
	{
		m_Batch.CrimpType = (CrimpTypeCombo.SelectedItem is cBatch.eCrimpType crimpType) ? crimpType : cBatch.eCrimpType.None;
		m_Batch.CrimpDie = CrimpDieCombo.Text.Trim();
		m_Batch.CrimpDiameter = cDataFiles.MetricToStandard(CrimpDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Batch.BaseToShoulder = cDataFiles.MetricToStandard(BaseToShoulderTextBox.Value, cDataFiles.eDataType.Dimension);
		m_Batch.OldPrimers = OldPrimersCheckBox.Checked;
		m_Batch.OldPowder = OldPowderCheckBox.Checked;
		m_Batch.CaseLube = CaseLubeCombo.Text.Trim();
		m_Batch.ExpanderType = ExpanderTypeCombo.Text.Trim();
		m_Batch.ExpanderDiameter = cDataFiles.MetricToStandard(ExpanderDiameterTextBox.Value, cDataFiles.eDataType.Dimension);
	}

	private cCaliber CurrentBatchCaliber()
	{
		cCaliber caliber = null;
		if (m_BatchLoadListView != null && m_BatchLoadListView.SelectedItems.Count > 0 && m_BatchLoadListView.SelectedItems[0].Tag is cLoad load)
		{
			caliber = load.Caliber;
		}
		if (caliber == null && m_Batch != null && m_Batch.Load != null)
		{
			caliber = m_Batch.Load.Caliber;
		}
		if (caliber == null && CaliberCombo.SelectedIndex > 0)
		{
			caliber = CaliberCombo.SelectedItem as cCaliber;
		}
		if (caliber != null)
		{
			foreach (cCaliber item in m_DataFiles.CaliberList)
			{
				if (item.CompareTo(caliber) == 0)
				{
					return item;
				}
			}
		}
		return caliber;
	}

	private Control FindFieldControl(string name)
	{
		FieldInfo field = typeof(cBatchForm).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
		if (field?.GetValue(this) is Control found)
		{
			return found;
		}
		// Designer labels are locals, so fall back to the control's Name.
		return groupBox2.Controls.Find(name, false).FirstOrDefault();
	}

	// Hides the controls of fields the caliber hides and collapses rows that end up empty.
	private void ApplyFieldVisibility()
	{
		if (FieldsButton == null)
		{
			return;
		}
		if (m_OriginalTops == null)
		{
			m_OriginalTops = new Dictionary<Control, int>();
			m_OriginalVisible = new Dictionary<Control, bool>();
			foreach (Control control in groupBox2.Controls)
			{
				m_OriginalTops[control] = control.Top;
				m_OriginalVisible[control] = OwnVisible(control);
			}
			foreach (Control button in new Control[] { BatchOKButton, PrintButton, BatchCancelButton, FieldsButton })
			{
				m_OriginalTops[button] = button.Top;
				m_OriginalVisible[button] = OwnVisible(button);
			}
			m_nOriginalGroupHeight = groupBox2.Height;
		}
		HashSet<string> hiddenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (!m_fShowAllFields)
		{
			cCaliber caliber = CurrentBatchCaliber();
			if (caliber != null)
			{
				hiddenKeys = cBatchFields.Parse(caliber.HiddenBatchFields);
			}
		}
		HashSet<Control> hidden = new HashSet<Control>();
		foreach (cBatchFields.cField field in cBatchFields.Fields)
		{
			if (!hiddenKeys.Contains(field.Key))
			{
				continue;
			}
			foreach (string name in field.Controls)
			{
				Control control = FindFieldControl(name);
				if (control != null && m_OriginalTops.ContainsKey(control))
				{
					hidden.Add(control);
				}
			}
		}
		List<Control> ordered = groupBox2.Controls.Cast<Control>().Where(c => m_OriginalTops.ContainsKey(c)).OrderBy(c => m_OriginalTops[c]).ToList();
		List<List<Control>> rows = new List<List<Control>>();
		foreach (Control control in ordered)
		{
			if (rows.Count == 0 || m_OriginalTops[control] - m_OriginalTops[rows[rows.Count - 1][0]] > 8)
			{
				rows.Add(new List<Control>());
			}
			rows[rows.Count - 1].Add(control);
		}
		int shift = 0;
		for (int i = 0; i < rows.Count; i++)
		{
			int rowTop = m_OriginalTops[rows[i][0]];
			int nextTop = (i + 1 < rows.Count) ? m_OriginalTops[rows[i + 1][0]] : m_nOriginalGroupHeight - 10;
			foreach (Control control in rows[i])
			{
				control.Top = m_OriginalTops[control] - shift;
				control.Visible = !hidden.Contains(control) && m_OriginalVisible[control];
			}
			if (rows[i].All(c => hidden.Contains(c)))
			{
				shift += nextTop - rowTop;
			}
		}
		groupBox2.Height = m_nOriginalGroupHeight - shift;
		foreach (Control button in new Control[] { BatchOKButton, PrintButton, BatchCancelButton, FieldsButton })
		{
			button.Top = m_OriginalTops[button] - shift;
		}
		SetClientSizeCore(ClientSize.Width, BatchCancelButton.Bottom + 20);
	}

	private void OnShowAllFieldsChanged(object sender, EventArgs e)
	{
		m_fShowAllFields = ShowAllFieldsMenuItem.Checked;
		ApplyFieldVisibility();
	}

	private void OnFieldsMenuOpening(object sender, CancelEventArgs e)
	{
		cCaliber caliber = CurrentBatchCaliber();
		FieldSettingsMenuItem.Enabled = caliber != null;
		FieldSettingsMenuItem.Text = (caliber != null) ? ("Field visibility settings for " + caliber.Name + "...") : "Field visibility settings (select a load first)";
	}

	private void OnFieldSettingsClicked(object sender, EventArgs e)
	{
		cCaliber caliber = CurrentBatchCaliber();
		if (caliber == null)
		{
			return;
		}
		cFieldVisibilityForm form = new cFieldVisibilityForm(caliber.Name, caliber.HiddenBatchFields);
		if (form.ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		caliber.HiddenBatchFields = form.HiddenFields;
		if (m_Batch != null && m_Batch.Load != null && m_Batch.Load.Caliber != null)
		{
			m_Batch.Load.Caliber.HiddenBatchFields = form.HiddenFields;
		}
		ApplyFieldVisibility();
	}
}
