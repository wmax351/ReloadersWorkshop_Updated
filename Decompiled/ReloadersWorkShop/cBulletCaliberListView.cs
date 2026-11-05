using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cBulletCaliberListView : cListView
{
	private cDataFiles m_DataFiles;

	private string m_strDimensionFormat = "";

	private cListViewColumn[] m_arColumns = new cListViewColumn[3]
	{
		new cListViewColumn(0, "CaliberHeader", "Caliber", HorizontalAlignment.Left, 240),
		new cListViewColumn(1, "COALHeader", "COAL", HorizontalAlignment.Center, 120),
		new cListViewColumn(2, "CBTOHeader", "CBTO", HorizontalAlignment.Center, 120)
	};

	public cBulletCaliberListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.BulletCalibersListView)
	{
		m_DataFiles = DataFiles;
		m_arColumns[1].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		m_arColumns[2].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		SortingOrder = m_DataFiles.Preferences.BulletCaliberSortOrder;
		SortingColumn = m_DataFiles.Preferences.BulletCaliberSortColumn;
		PopulateColumns(m_arColumns);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddBulletCaliber(cBulletCaliber BulletCaliber, bool fSelect = false)
	{
		if (!VerifyBulletCaliber(BulletCaliber))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetBulletCaliberData(listViewItem, BulletCaliber);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.BulletCaliberSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewBulletCaliberComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			ListViewItemSorter = new cListViewBulletCaliberComparer(SortingColumn, SortingOrder);
		}
		Invalidate(invalidateChildren: true);
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		m_DataFiles.Preferences.BulletCaliberSortColumn = args.Column;
	}

	public void Populate(cBullet Bullet)
	{
		Populating = true;
		m_strDimensionFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.Dimension);
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cBulletCaliber bulletCaliber in Bullet.BulletCaliberList)
		{
			ListViewItem listViewItem2 = AddBulletCaliber(bulletCaliber);
			if (listViewItem2 != null && m_DataFiles.Preferences.LastBulletCaliberSelected != null && m_DataFiles.Preferences.LastBulletCaliberSelected.CompareTo(bulletCaliber) == 0)
			{
				listViewItem = listViewItem2;
			}
		}
		Focus();
		if (listViewItem != null)
		{
			listViewItem.Selected = true;
			EnsureVisible(listViewItem.Index);
		}
		else if (Items.Count > 0)
		{
			Items[0].Selected = true;
			m_DataFiles.Preferences.LastBulletCaliberSelected = (cBulletCaliber)Items[0].Tag;
			EnsureVisible(Items[0].Index);
		}
		Populating = false;
	}

	public void SetBulletCaliberData(ListViewItem Item, cBulletCaliber BulletCaliber)
	{
		Item.SubItems.Clear();
		Item.Text = BulletCaliber.Caliber.ToString();
		Item.Tag = BulletCaliber;
		Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(BulletCaliber.COL, cDataFiles.eDataType.Dimension)));
		Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(BulletCaliber.CBTO, cDataFiles.eDataType.Dimension)));
	}

	public void UpdateBulletCaliber(cBulletCaliber BulletCaliber, bool fSelect = false)
	{
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cBulletCaliber).Equals(BulletCaliber))
			{
				SetBulletCaliberData(item, BulletCaliber);
				item.Selected = fSelect;
				if (SelectedItems.Count > 0)
				{
					SelectedItems[0].EnsureVisible();
				}
				return;
			}
		}
		AddBulletCaliber(BulletCaliber, fSelect);
	}

	public bool VerifyBulletCaliber(cBulletCaliber BulletCaliber)
	{
		return true;
	}
}
