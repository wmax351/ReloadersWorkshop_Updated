using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cCaliberListView : cListView
{
	private cDataFiles m_DataFiles;

	private string m_strDimensionFormat = "{0:F3}";

	private string m_strBulletWeightFormat = "{0:F1}";

	private cListViewColumn[] m_arColumns = new cListViewColumn[14]
	{
		new cListViewColumn(0, "NameHeader", "Caliber", HorizontalAlignment.Left, 160),
		new cListViewColumn(1, "TypeHeader", "Type", HorizontalAlignment.Left, 100),
		new cListViewColumn(2, "CrossUseHeader", "Cross Use", HorizontalAlignment.Center, 95),
		new cListViewColumn(3, "HeadStampHeader", "Head Stamp", HorizontalAlignment.Left, 120),
		new cListViewColumn(4, "PrimerSizeHeader", "Primer Size", HorizontalAlignment.Left, 100),
		new cListViewColumn(5, "MagnumHeader", "Magnum", HorizontalAlignment.Center, 95),
		new cListViewColumn(6, "MinDiameterHeader", "Min Bullet Diameter", HorizontalAlignment.Center, 150),
		new cListViewColumn(7, "MaxDiameterHeader", "Max Bullet Diameter", HorizontalAlignment.Center, 150),
		new cListViewColumn(8, "MinWeightHeader", "Min Bullet Weight", HorizontalAlignment.Center, 150),
		new cListViewColumn(9, "MaxWeightHeader", "Max Bullet Weight", HorizontalAlignment.Center, 150),
		new cListViewColumn(10, "CaseTrimHeader", "Min Case/Shell Length", HorizontalAlignment.Center, 150),
		new cListViewColumn(11, "MaxCaseLengthHeader", "Max Case/Shell Length", HorizontalAlignment.Center, 150),
		new cListViewColumn(12, "MaxCOLHeader", "Max COAL", HorizontalAlignment.Center, 120),
		new cListViewColumn(13, "MaxNeckDiameterHeader", "Max Neck Diameter", HorizontalAlignment.Center, 120)
	};

	public int HandgunCount
	{
		get
		{
			int num = 0;
			foreach (ListViewItem item in Items)
			{
				if (((cCaliber)item.Tag).FirearmType == cFirearm.eFireArmType.Handgun)
				{
					num++;
				}
			}
			return num;
		}
	}

	public bool HideUnchecked
	{
		set
		{
			if (m_DataFiles.Preferences.HideUncheckedCalibers != value)
			{
				m_DataFiles.Preferences.HideUncheckedCalibers = value;
				Populate();
			}
		}
	}

	public int RifleCount
	{
		get
		{
			int num = 0;
			foreach (ListViewItem item in Items)
			{
				if (((cCaliber)item.Tag).FirearmType == cFirearm.eFireArmType.Rifle)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int ShotgunCount
	{
		get
		{
			int num = 0;
			foreach (ListViewItem item in Items)
			{
				if (((cCaliber)item.Tag).FirearmType == cFirearm.eFireArmType.Shotgun)
				{
					num++;
				}
			}
			return num;
		}
	}

	public cCaliberListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.CalibersListView)
	{
		m_DataFiles = DataFiles;
		CheckBoxes = true;
		GridLines = true;
		Font = new Font(Font, FontStyle.Bold);
		SetColumns();
		PopulateGroups();
		SortingOrder = m_DataFiles.Preferences.CaliberSortOrder;
		SortingColumn = m_DataFiles.Preferences.CaliberSortColumn;
		ListViewItemSorter = new cListViewCaliberComparer(SortingColumn, SortingOrder);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddCaliber(cCaliber Caliber, bool fSelect = false)
	{
		if (!VerifyCaliber(Caliber))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetCaliberData(listViewItem, Caliber);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.CaliberSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewCaliberComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			m_DataFiles.Preferences.CaliberSortColumn = args.Column;
			ListViewItemSorter = new cListViewCaliberComparer(SortingColumn, SortingOrder);
		}
		Invalidate(invalidateChildren: true);
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
	}

	public override void Populate()
	{
		Populating = true;
		Cursor = Cursors.WaitCursor;
		m_strDimensionFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.Dimension);
		m_strBulletWeightFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.BulletWeight);
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cCaliber caliber in m_DataFiles.CaliberList)
		{
			ListViewItem listViewItem2 = AddCaliber(caliber);
			if (listViewItem2 != null && m_DataFiles.Preferences.LastCaliberSelected != null && m_DataFiles.Preferences.LastCaliberSelected.CompareTo(caliber) == 0)
			{
				listViewItem = listViewItem2;
			}
		}
		if (listViewItem != null)
		{
			Focus();
			listViewItem.Selected = true;
			EnsureVisible(listViewItem.Index);
		}
		else if (Items.Count > 0)
		{
			Items[0].Selected = true;
			EnsureVisible(0);
		}
		Cursor = Cursors.Default;
		Populating = false;
	}

	public void SetCaliberData(ListViewItem Item, cCaliber Caliber)
	{
		Item.SubItems.Clear();
		Item.Text = Caliber.Name;
		Item.Group = Groups[(int)Caliber.FirearmType];
		Item.Tag = Caliber;
		Item.Checked = Caliber.Checked;
		if (Caliber.FirearmType == cFirearm.eFireArmType.Handgun)
		{
			Item.SubItems.Add(Caliber.Pistol ? "Pistol" : "Revolver");
		}
		else
		{
			Item.SubItems.Add("-");
		}
		Item.SubItems.Add(Caliber.CrossUse ? "Y" : "");
		Item.SubItems.Add(Caliber.HeadStamp);
		string text = "";
		if (Caliber.Rimfire)
		{
			text = "Rimfire";
		}
		else
		{
			if (Caliber.SmallPrimer)
			{
				text += "Small";
			}
			if (Caliber.LargePrimer)
			{
				if (text.Length > 0)
				{
					text += "/";
				}
				text += "Large";
			}
		}
		Item.SubItems.Add(text);
		Item.SubItems.Add(Caliber.MagnumPrimer ? "Y" : "");
		Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(Caliber.MinBulletDiameter, cDataFiles.eDataType.Dimension)));
		Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(Caliber.MaxBulletDiameter, cDataFiles.eDataType.Dimension)));
		if (Caliber.FirearmType != cFirearm.eFireArmType.Shotgun)
		{
			Item.SubItems.Add(string.Format(m_strBulletWeightFormat, cDataFiles.StandardToMetric(Caliber.MinBulletWeight, cDataFiles.eDataType.BulletWeight)));
			Item.SubItems.Add(string.Format(m_strBulletWeightFormat, cDataFiles.StandardToMetric(Caliber.MaxBulletWeight, cDataFiles.eDataType.BulletWeight)));
		}
		else
		{
			Item.SubItems.Add($"{cDataFiles.StandardToMetric(Caliber.MinBulletWeight, cDataFiles.eDataType.BulletWeight):F3}");
			Item.SubItems.Add($"{cDataFiles.StandardToMetric(Caliber.MaxBulletWeight, cDataFiles.eDataType.BulletWeight):F3}");
		}
		Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(Caliber.CaseTrimLength, cDataFiles.eDataType.Dimension)));
		Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(Caliber.MaxCaseLength, cDataFiles.eDataType.Dimension)));
		Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(Caliber.MaxCOL, cDataFiles.eDataType.Dimension)));
		Item.SubItems.Add((Caliber.MaxNeckDiameter > 0.0) ? string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(Caliber.MaxNeckDiameter, cDataFiles.eDataType.Dimension)) : "-");
	}

	public void SetColumns()
	{
		m_arColumns[6].Text = $"Min Bullet Diameter ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		m_arColumns[7].Text = $"Max Bullet Diameter ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		m_arColumns[8].Text = $"Min Bullet Weight ({cDataFiles.MetricString(cDataFiles.eDataType.BulletWeight)})";
		m_arColumns[9].Text = $"Max Bullet Weight ({cDataFiles.MetricString(cDataFiles.eDataType.BulletWeight)})";
		m_arColumns[10].Text = $"Min Case Length ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		m_arColumns[11].Text = $"Max Case Length ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		m_arColumns[12].Text = $"Max COAL ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		m_arColumns[13].Text = $"Max Neck Diameter ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		PopulateColumns(m_arColumns);
	}

	public void UpdateCaliber(cCaliber Caliber, bool fSelect = false)
	{
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cCaliber).Equals(Caliber))
			{
				SetCaliberData(item, Caliber);
				item.Selected = fSelect;
				if (SelectedItems.Count > 0)
				{
					SelectedItems[0].EnsureVisible();
				}
				return;
			}
		}
		AddCaliber(Caliber, fSelect);
	}

	public bool VerifyCaliber(cCaliber Caliber)
	{
		if (m_DataFiles.Preferences.HideUncheckedCalibers && !Caliber.Checked)
		{
			return false;
		}
		return true;
	}
}
