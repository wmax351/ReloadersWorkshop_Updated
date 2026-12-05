using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cBatchLoadListView : cListView
{
	private cDataFiles m_DataFiles;

	private cBatch m_Batch;

	private bool m_fShowBatchLoad;

	private cListViewColumn[] m_arColumns = new cListViewColumn[5]
	{
		new cListViewColumn(0, "CaliberHeader", "Caliber", HorizontalAlignment.Left, 200),
		new cListViewColumn(1, "BulletHeader", "Bullet", HorizontalAlignment.Left, 200),
		new cListViewColumn(2, "PowderHeader", "Powder", HorizontalAlignment.Left, 100),
		new cListViewColumn(3, "PrimerHeader", "Primer", HorizontalAlignment.Left, 100),
		new cListViewColumn(4, "CaseHeader", "Case", HorizontalAlignment.Left, 100)
	};

	public cBatchLoadListView(cDataFiles DataFiles, cBatch Batch, bool fShowBatchLoad)
		: base(DataFiles, cPreferences.eApplicationListView.BatchLoadListView)
	{
		m_DataFiles = DataFiles;
		m_Batch = Batch;
		m_fShowBatchLoad = fShowBatchLoad;
		SortingOrder = m_DataFiles.Preferences.BatchLoadSortOrder;
		SortingColumn = m_DataFiles.Preferences.BatchLoadSortColumn;
		PopulateColumns(m_arColumns);
		Initialized = true;
	}

	public ListViewItem AddLoad(cLoad Load, cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, cPowder Powder)
	{
		if (!VerifyLoad(Load, eFirearmType, Caliber, Bullet, Powder))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetLoadData(listViewItem, Load);
		AddItem(listViewItem);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.BatchLoadSortOrder = SortingOrder;
		}
		else
		{
			SortingColumn = args.Column;
			Invalidate(invalidateChildren: true);
		}
		ListViewItemSorter = new cListViewBatchLoadComparer(SortingColumn, SortingOrder);
		Invalidate(invalidateChildren: true);
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		m_DataFiles.Preferences.BatchLoadSortColumn = args.Column;
	}

	public void Populate(cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, cPowder Powder)
	{
		Populating = true;
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			ListViewItem listViewItem2 = AddLoad(load, eFirearmType, Caliber, Bullet, Powder);
			if (listViewItem2 != null && m_Batch.Load != null && m_Batch.Load.CompareTo(load) == 0)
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
			m_DataFiles.Preferences.LastBatchLoadSelected = (cLoad)Items[0].Tag;
			EnsureVisible(Items[0].Index);
		}
		Populating = false;
	}

	public void Populate(cLoad Load, cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, cPowder Powder)
	{
		Populating = true;
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			if (load.CompareTo(Load) == 0)
			{
				listViewItem = AddLoad(load, eFirearmType, Caliber, Bullet, Powder);
			}
		}
		if (listViewItem != null)
		{
			listViewItem.Selected = true;
			EnsureVisible(listViewItem.Index);
		}
		else if (Items.Count > 0)
		{
			Items[0].Selected = true;
			m_DataFiles.Preferences.LastBatchLoadSelected = (cLoad)Items[0].Tag;
			EnsureVisible(Items[0].Index);
		}
		Populating = false;
	}

	public void SetLoadData(ListViewItem Item, cLoad Load)
	{
		Item.SubItems.Clear();
		Item.Text = Load.Caliber.ToString();
		Item.Tag = Load;
		Item.Checked = Load.Checked;
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Load.Bullet.DisplayShortName(Load.Bullet.ToWeightString()) : Load.Bullet.ToWeightString());
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Load.Powder.DisplayShortName(Load.Powder.ToString()) : Load.Powder.ToString());
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Load.Primer.DisplayShortName(Load.Primer.ToShortString()) : Load.Primer.ToShortString());
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Load.Case.DisplayShortName(Load.Case.ToShortString()) : Load.Case.ToShortString());
	}

	public bool VerifyLoad(cLoad Load, cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, cPowder Powder)
	{
		if (Load == null)
		{
			return false;
		}
		if (m_fShowBatchLoad && m_Batch.Load.CompareTo(Load) == 0)
		{
			return true;
		}
		if (Load.Archived)
		{
			return false;
		}
		if ((eFirearmType != cFirearm.eFireArmType.None && Load.FirearmType != eFirearmType) || (Caliber != null && Load.Caliber.CompareTo(Caliber) != 0) || (Bullet != null && Load.Bullet.CompareTo(Bullet) != 0) || (Powder != null && Load.Powder.CompareTo(Powder) != 0))
		{
			return false;
		}
		if (!m_DataFiles.VerifyLoadQuantities(m_Batch, Load))
		{
			return false;
		}
		if (m_DataFiles.Preferences.HideUncheckedCalibers && !Load.Caliber.Checked)
		{
			return false;
		}
		if (m_DataFiles.Preferences.HideUncheckedSupplies && (!Load.Bullet.Checked || !Load.Powder.Checked || !Load.Primer.Checked || !Load.Case.Checked))
		{
			return false;
		}
		return true;
	}
}
