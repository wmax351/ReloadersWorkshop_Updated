using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cFirearmBulletListView : cListView
{
	private cDataFiles m_DataFiles;

	private cFirearm m_Firearm;

	private cCaliber m_Caliber;

	private string m_strDimensionFormat = "{0:F3}";

	private cListViewColumn[] m_arColumns = new cListViewColumn[4]
	{
		new cListViewColumn(0, "BulletHeader", "Bullet", HorizontalAlignment.Left, 200),
		new cListViewColumn(1, "COALHeader", "COAL", HorizontalAlignment.Center, 80),
		new cListViewColumn(2, "CBTOHeader", "CBTO", HorizontalAlignment.Center, 80),
		new cListViewColumn(3, "JumpHeader", "Jump", HorizontalAlignment.Center, 80)
	};

	public cCaliber Caliber
	{
		set
		{
			m_Caliber = value;
			Populate();
		}
	}

	public cFirearmBulletListView(cDataFiles DataFiles, cFirearm Firearm)
		: base(DataFiles, cPreferences.eApplicationListView.FirearmsBulletListView)
	{
		m_DataFiles = DataFiles;
		m_Firearm = Firearm;
		m_Caliber = m_Firearm.PrimaryCaliber;
		Font = new Font(Font, FontStyle.Bold);
		m_arColumns[1].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		m_arColumns[2].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		m_arColumns[3].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
		SortingOrder = m_DataFiles.Preferences.FirearmBulletSortOrder;
		SortingColumn = m_DataFiles.Preferences.FirearmBulletSortColumn;
		PopulateColumns(m_arColumns);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddFirearmBullet(cFirearmBullet FirearmBullet, bool fSelect = false)
	{
		ListViewItem listViewItem = new ListViewItem($"{FirearmBullet.Bullet.ToString():N0}");
		SetFirearmBulletData(listViewItem, FirearmBullet);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.FirearmBulletSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewFirearmBulletComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			m_DataFiles.Preferences.FirearmBulletSortColumn = args.Column;
			ListViewItemSorter = new cListViewFirearmBulletComparer(SortingColumn, SortingOrder);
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
		m_strDimensionFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.Dimension);
		Items.Clear();
		if (m_Firearm == null)
		{
			return;
		}
		if (m_Firearm.FirearmBulletList == null)
		{
			m_Firearm.FirearmBulletList = new cFirearmBulletList();
		}
		ListViewItem listViewItem = null;
		foreach (cFirearmBullet firearmBullet in m_Firearm.FirearmBulletList)
		{
			if (firearmBullet.Caliber == null)
			{
				firearmBullet.Caliber = m_Firearm.PrimaryCaliber;
			}
			if (m_Caliber != null && firearmBullet.Caliber != null && firearmBullet.Caliber.CompareTo(m_Caliber) == 0)
			{
				ListViewItem listViewItem2 = AddFirearmBullet(firearmBullet);
				if (listViewItem2 != null && m_DataFiles.Preferences.LastFirearmBulletSelected != null && m_DataFiles.Preferences.LastFirearmBulletSelected.CompareTo(firearmBullet) == 0)
				{
					listViewItem = listViewItem2;
				}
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
			m_DataFiles.Preferences.LastFirearmBulletSelected = (cFirearmBullet)Items[0].Tag;
			EnsureVisible(Items[0].Index);
		}
		Populating = false;
	}

	public void SetFirearmBulletData(ListViewItem Item, cFirearmBullet FirearmBullet)
	{
		Item.SubItems.Clear();
		Item.Text = FirearmBullet.ToString();
		Item.Tag = FirearmBullet;
		Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(FirearmBullet.COL, cDataFiles.eDataType.Dimension)));
		if (FirearmBullet.Bullet.FirearmType != cFirearm.eFireArmType.Rifle)
		{
			Item.SubItems.Add("N/A");
		}
		else
		{
			Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(FirearmBullet.CBTO, cDataFiles.eDataType.Dimension)));
		}
		if (FirearmBullet.Bullet.FirearmType != cFirearm.eFireArmType.Rifle)
		{
			Item.SubItems.Add("N/A");
		}
		else
		{
			Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(FirearmBullet.Jump, cDataFiles.eDataType.Dimension)));
		}
	}

	public ListViewItem UpdateFirearmBullet(cFirearmBullet FirearmBullet, bool fSelect = false)
	{
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cFirearmBullet).CompareTo(FirearmBullet) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddFirearmBullet(FirearmBullet, fSelect);
		}
		SetFirearmBulletData(listViewItem, FirearmBullet);
		if (fSelect)
		{
			listViewItem.Selected = fSelect;
			listViewItem.EnsureVisible();
		}
		Focus();
		return listViewItem;
	}
}
