using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cFiredAmmoAnalysisForm : Form
{
	private const string Any = "(Any)";
	private const string Unknown = "(Unknown)";
	private static readonly string[] Names = { "Caliber", "Bullet", "Case", "Powder", "Primer", "Bullet weight", "Batch" };
	private readonly cDataFiles m_DataFiles;
	private readonly ComboBox m_Mode = new ComboBox();
	private readonly ComboBox m_Component = new ComboBox();
	private readonly DateTimePicker m_Start = new DateTimePicker();
	private readonly DateTimePicker m_End = new DateTimePicker();
	private readonly ComboBox[] m_Filters = new ComboBox[Names.Length];
	private readonly CheckBox[] m_Group = new CheckBox[Names.Length];
	private readonly DataGridView m_Results = new DataGridView();
	private readonly Label m_Note = new Label();
	private bool m_Updating;
	private bool m_DatesInitialized;
	private List<AnalysisRecord> m_Records = new List<AnalysisRecord>();

	private sealed class AnalysisRecord
	{
		public DateTime Date;
		public string Kind;
		public string Unit;
		public double Quantity;
		public string[] Values;
	}

	public cFiredAmmoAnalysisForm(cDataFiles dataFiles)
	{
		m_DataFiles = dataFiles;
		Text = "Fired Ammo Analysis";
		StartPosition = FormStartPosition.CenterParent;
		MinimumSize = new Size(850, 530);
		ClientSize = new Size(1050, 650);

		FlowLayoutPanel top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38, Padding = new Padding(6, 6, 0, 0), WrapContents = false };
		m_Mode.DropDownStyle = ComboBoxStyle.DropDownList;
		m_Mode.Width = 210;
		m_Mode.Items.AddRange(new object[] { "Fired rounds", "Component inventory usage" });
		m_Component.DropDownStyle = ComboBoxStyle.DropDownList;
		m_Component.Width = 115;
		m_Component.Items.AddRange(new object[] { Any, "Bullet", "Case", "Powder", "Primer" });
		m_Start.Format = m_End.Format = DateTimePickerFormat.Short;
		m_Start.Width = m_End.Width = 105;
		top.Controls.AddRange(new Control[] { new Label { Text = "Mode:", AutoSize = true, Margin = new Padding(3, 5, 3, 0) }, m_Mode,
			new Label { Text = "Component:", AutoSize = true, Margin = new Padding(8, 5, 3, 0) }, m_Component,
			new Label { Text = "From:", AutoSize = true, Margin = new Padding(8, 5, 3, 0) }, m_Start,
			new Label { Text = "Through:", AutoSize = true, Margin = new Padding(8, 5, 3, 0) }, m_End });

		TableLayoutPanel filters = new TableLayoutPanel { Dock = DockStyle.Top, Height = 98, ColumnCount = Names.Length, RowCount = 3, Padding = new Padding(6, 0, 6, 0) };
		for (int i = 0; i < Names.Length; i++)
		{
			filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / Names.Length));
			filters.Controls.Add(new Label { Text = Names[i], AutoSize = true }, i, 0);
			m_Filters[i] = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
			m_Group[i] = new CheckBox { Text = "Summarize by", AutoSize = true, Checked = i == 0 };
			filters.Controls.Add(m_Filters[i], i, 1);
			filters.Controls.Add(m_Group[i], i, 2);
			m_Filters[i].SelectedIndexChanged += (sender, args) => RefreshResults();
			m_Group[i].CheckedChanged += (sender, args) => RefreshResults();
		}
		m_Note.Dock = DockStyle.Bottom;
		m_Note.Height = 48;
		m_Note.Padding = new Padding(8, 4, 8, 0);
		m_Results.Dock = DockStyle.Fill;
		m_Results.AllowUserToAddRows = false;
		m_Results.AllowUserToDeleteRows = false;
		m_Results.ReadOnly = true;
		m_Results.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
		m_Results.RowHeadersVisible = false;
		Controls.Add(m_Results);
		Controls.Add(m_Note);
		Controls.Add(filters);
		Controls.Add(top);

		m_Mode.SelectedIndexChanged += (sender, args) => LoadRecords();
		m_Component.SelectedIndexChanged += (sender, args) => RefreshResults();
		m_Start.ValueChanged += (sender, args) => RefreshResults();
		m_End.ValueChanged += (sender, args) => RefreshResults();
		m_Component.SelectedIndex = 0;
		m_Mode.SelectedIndex = 0;
	}

	private static string Describe(object value) => value == null ? Unknown : value.ToString();

	private static string Weight(double weight, bool shotgun) => weight > 0 ? weight.ToString("0.###") + (shotgun ? " oz" : " gr") : Unknown;

	private static string BatchLabel(cBatch batch)
	{
		if (batch == null) return Unknown;
		string label = "Batch #" + batch.BatchID.ToString("N0");
		if (!string.IsNullOrWhiteSpace(batch.UserID)) label += " (" + batch.UserID.Trim() + ")";
		return label;
	}

	private string[] Values(cBatch batch, cAmmo ammo)
	{
		cLoad load = batch?.Load;
		cCaliber caliber = load?.Caliber ?? ammo?.Caliber;
		return new[]
		{
			caliber == null ? Unknown : caliber.Name + " (" + cFirearm.FirearmTypeString(caliber.FirearmType) + ")", Describe(load?.Bullet),
			Describe(load?.Case), Describe(load?.Powder), Describe(load?.Primer),
			Weight(load?.Bullet != null ? load.Bullet.Weight : ammo != null ? ammo.BulletWeight : 0,
				load != null ? load.FirearmType == cFirearm.eFireArmType.Shotgun : ammo != null && ammo.FirearmType == cFirearm.eFireArmType.Shotgun),
			BatchLabel(batch)
		};
	}

	private void LoadRecords()
	{
		m_Updating = true;
		m_Records.Clear();
		if (m_Mode.SelectedIndex == 0)
		{
			foreach (cAmmo ammo in m_DataFiles.AmmoList)
			{
				cBatch batch = ammo.BatchID == 0 ? null : m_DataFiles.GetBatchByID(ammo.BatchID);
				foreach (cTransaction transaction in ammo.TransactionList)
				{
					if (transaction.TransactionType == cTransaction.eTransactionType.Fired)
						m_Records.Add(new AnalysisRecord { Date = transaction.Date, Kind = "Fired", Unit = "rounds", Quantity = transaction.Quantity, Values = Values(batch, ammo) });
				}
			}
			m_Component.Enabled = false;
			m_Component.SelectedIndex = 0;
			m_Note.Text = "Fired transactions only. Components and batch are from the currently linked batch, not a historical snapshot; factory or missing batch details are unknown. Previously deleted records cannot be included.";
		}
		else
		{
			foreach (cBullet supply in m_DataFiles.BulletList) AddSupply(supply, "Bullet", 1);
			foreach (cCase supply in m_DataFiles.CaseList) AddSupply(supply, "Case", 2);
			foreach (cPowder supply in m_DataFiles.PowderList) AddSupply(supply, "Powder", 3);
			foreach (cPrimer supply in m_DataFiles.PrimerList) AddSupply(supply, "Primer", 4);
			m_Component.Enabled = true;
			m_Note.Text = "Component stock reductions by transaction date, including manual reductions. Powder is in grains; other components are counts. Other attributes come from the currently linked batch and may be unknown.";
		}
		for (int i = 0; i < m_Filters.Length; i++)
		{
			int index = i;
			string previous = m_Filters[i].SelectedItem as string;
			m_Filters[i].Items.Clear();
			m_Filters[i].Items.Add(Any);
			foreach (string value in m_Records.Select(record => record.Values[index]).Distinct().OrderBy(value => value))
				m_Filters[i].Items.Add(value);
			m_Filters[i].SelectedItem = previous != null && m_Filters[i].Items.Contains(previous) ? previous : Any;
		}
		if (!m_DatesInitialized && m_Records.Count > 0)
		{
			DateTime earliest = m_Records.Min(record => record.Date).Date;
			DateTime latest = m_Records.Max(record => record.Date).Date;
			m_Start.Value = earliest < m_Start.MinDate ? m_Start.MinDate : earliest > m_Start.MaxDate ? m_Start.MaxDate : earliest;
			m_End.Value = latest < m_End.MinDate ? m_End.MinDate : latest > m_End.MaxDate ? m_End.MaxDate : latest;
			m_DatesInitialized = true;
		}
		m_Updating = false;
		RefreshResults();
	}

	private void AddSupply(cSupply supply, string kind, int dimension)
	{
		foreach (cTransaction transaction in supply.TransactionList)
		{
			if (transaction.TransactionType != cTransaction.eTransactionType.ReduceStock) continue;
			cBatch batch = transaction.BatchID == 0 ? null : m_DataFiles.GetBatchByID(transaction.BatchID);
			string[] values = Values(batch, null);
			values[dimension] = Describe(supply);
			if (supply is cBullet bullet) values[5] = Weight(bullet.Weight, bullet.FirearmType == cFirearm.eFireArmType.Shotgun);
			m_Records.Add(new AnalysisRecord { Date = transaction.Date, Kind = kind, Unit = kind == "Powder" ? "grains" : "items", Quantity = transaction.Quantity, Values = values });
		}
	}

	private void RefreshResults()
	{
		if (m_Updating || m_Mode.SelectedIndex < 0 || m_Filters.Any(filter => filter.SelectedIndex < 0)) return;
		m_Results.Columns.Clear();
		m_Results.Rows.Clear();
		m_Results.Columns.Add("kind", "Type");
		List<int> dimensions = new List<int>();
		for (int i = 0; i < Names.Length; i++)
			if (m_Group[i].Checked) { dimensions.Add(i); m_Results.Columns.Add("dimension" + i, Names[i]); }
		m_Results.Columns.Add("quantity", "Total");
		m_Results.Columns.Add("unit", "Unit");
		if (m_Start.Value.Date > m_End.Value.Date)
		{
			m_Results.Rows.Add("Start date must not be after end date.");
			return;
		}
		IEnumerable<AnalysisRecord> selected = m_Records.Where(record =>
			record.Date.Date >= m_Start.Value.Date && record.Date.Date <= m_End.Value.Date &&
			(m_Component.SelectedIndex <= 0 || record.Kind == (string)m_Component.SelectedItem) &&
			Enumerable.Range(0, Names.Length).All(i => (string)m_Filters[i].SelectedItem == Any || (string)m_Filters[i].SelectedItem == record.Values[i]));
		var groups = selected.GroupBy(record => string.Concat(new[] { record.Kind, record.Unit }.Concat(dimensions.Select(i => record.Values[i])).Select(value => value.Length + ":" + value)));
		foreach (var group in groups.OrderBy(group => group.Key))
		{
			AnalysisRecord first = group.First();
			List<object> cells = new List<object> { first.Kind };
			foreach (int i in dimensions) cells.Add(first.Values[i]);
			cells.Add(group.Sum(record => record.Quantity).ToString("N2"));
			cells.Add(first.Unit);
			m_Results.Rows.Add(cells.ToArray());
		}
	}
}
