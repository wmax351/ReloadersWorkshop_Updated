using System;
using System.Drawing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public sealed class cShortNamesForm : Form
{
	private readonly cDataFiles m_DataFiles;

	private readonly DataGridView m_Grid = new DataGridView();

	private readonly CheckBox m_UseShortNames = new CheckBox();

	public cShortNamesForm(cDataFiles DataFiles)
	{
		m_DataFiles = DataFiles;
		Text = "Short names";
		StartPosition = FormStartPosition.CenterParent;
		MinimumSize = new Size(600, 400);
		ClientSize = new Size(850, 600);

		m_Grid.Dock = DockStyle.Fill;
		m_Grid.AllowUserToAddRows = false;
		m_Grid.AllowUserToDeleteRows = false;
		m_Grid.RowHeadersVisible = false;
		m_Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		m_Grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Kind", HeaderText = "Type", ReadOnly = true, FillWeight = 22 });
		m_Grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", HeaderText = "Full name", ReadOnly = true, FillWeight = 48 });
		m_Grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ShortName", HeaderText = "Abbreviation / short name", MaxInputLength = 100, FillWeight = 30 });
		foreach (cManufacturer manufacturer in DataFiles.ManufacturerList)
		{
			int index = m_Grid.Rows.Add("Manufacturer", manufacturer.Name, manufacturer.ShortName);
			m_Grid.Rows[index].Tag = manufacturer;
		}
		foreach (cSupply supply in DataFiles.BulletList) AddSupply("Bullet", supply);
		foreach (cSupply supply in DataFiles.CaseList) AddSupply("Case", supply);
		foreach (cSupply supply in DataFiles.PowderList) AddSupply("Powder", supply);
		foreach (cSupply supply in DataFiles.PrimerList) AddSupply("Primer", supply);
		foreach (cSupply supply in DataFiles.AmmoList) AddSupply("Ammunition", supply);

		m_UseShortNames.Text = "Use short names in desktop lists";
		m_UseShortNames.AutoSize = true;
		m_UseShortNames.Checked = DataFiles.Preferences.UseShortNames;
		Button save = new Button { Text = "Save", AutoSize = true };
		Button cancel = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
		save.Click += OnSave;
		AcceptButton = save;
		CancelButton = cancel;
		FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
		actions.Controls.Add(cancel);
		actions.Controls.Add(save);
		TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		layout.Controls.Add(new Label { Text = "Optional names are for display only. Full names remain the record identity.", AutoSize = true }, 0, 0);
		layout.Controls.Add(m_Grid, 0, 1);
		layout.Controls.Add(m_UseShortNames, 0, 2);
		layout.Controls.Add(actions, 0, 3);
		Controls.Add(layout);
	}

	private void AddSupply(string Kind, cSupply Supply)
	{
		int index = m_Grid.Rows.Add(Kind, Supply.ToString(), Supply.ShortName);
		m_Grid.Rows[index].Tag = Supply;
	}

	private void OnSave(object Sender, EventArgs Args)
	{
		if (!Validate() || !m_Grid.EndEdit())
		{
			MessageBox.Show(this, "Finish editing the short name before saving.", "Short names", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}
		foreach (DataGridViewRow row in m_Grid.Rows)
		{
			string value = Convert.ToString(row.Cells["ShortName"].Value)?.Trim() ?? "";
			if (row.Tag is cManufacturer manufacturer) manufacturer.ShortName = value;
			else if (row.Tag is cSupply supply) supply.ShortName = value;
		}
		m_DataFiles.Preferences.UseShortNames = m_UseShortNames.Checked;
		DialogResult = DialogResult.OK;
		Close();
	}
}
