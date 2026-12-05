using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cBatchListView : cListView
{
	private cDataFiles m_DataFiles;

	private cListViewColumn[] m_arColumns = new cListViewColumn[11]
	{
		new cListViewColumn(0, "BatchIDHeader", "Batch ID", HorizontalAlignment.Left, 100),
		new cListViewColumn(1, "UserIDHeader", "User Batch ID", HorizontalAlignment.Left, 100),
		new cListViewColumn(2, "DateHeader", "Date", HorizontalAlignment.Left, 80),
		new cListViewColumn(3, "TestHeader", "Test Data?", HorizontalAlignment.Center, 80),
		new cListViewColumn(4, "CaliberHeader", "Caliber", HorizontalAlignment.Left, 150),
		new cListViewColumn(5, "NumRoundsHeader", "# Rounds", HorizontalAlignment.Center, 80),
		new cListViewColumn(6, "BulletHeader", "Bullet", HorizontalAlignment.Left, 150),
		new cListViewColumn(7, "PowderHeader", "Powder", HorizontalAlignment.Left, 150),
		new cListViewColumn(8, "PrimerHeader", "Primer", HorizontalAlignment.Left, 150),
		new cListViewColumn(9, "CaseHeader", "Case", HorizontalAlignment.Left, 150),
		new cListViewColumn(10, "FirearmHeader", "Firearm", HorizontalAlignment.Left, 200)
	};

	public cBatchListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.BatchListView)
	{
		m_DataFiles = DataFiles;
		CheckBoxes = true;
		Font = new Font(Font, FontStyle.Bold);
		SortingOrder = m_DataFiles.Preferences.BatchSortOrder;
		SortingColumn = m_DataFiles.Preferences.BatchSortColumn;
		ListViewItemSorter = new cListViewBatchComparer(SortingColumn, SortingOrder);
		PopulateColumns(m_arColumns);
		PopulateGroups();
		Initialized = true;
	}

	public ListViewItem AddBatch(cBatch Batch, cFirearm.eFireArmType eFireArmType, cCaliber Caliber, cBullet Bullet, cPowder Powder, bool fSelect = false)
	{
		if (!VerifyBatch(Batch, eFireArmType, Caliber, Bullet, Powder))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetBatchData(listViewItem, Batch);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
		}
		else
		{
			SortingColumn = args.Column;
		}
		ListViewItemSorter = new cListViewBatchComparer(SortingColumn, SortingOrder);
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		m_DataFiles.Preferences.BatchSortColumn = args.Column;
		m_DataFiles.Preferences.BatchSortOrder = SortingOrder;
	}

	public void Populate(cFirearm.eFireArmType eFireArmType, cCaliber Caliber, cBullet Bullet, cPowder Powder)
	{
		if (Populating)
		{
			return;
		}
		Populating = true;
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cBatch batch in m_DataFiles.BatchList)
		{
			if ((!batch.Archived || m_DataFiles.Preferences.ShowArchivedBatches) && (!m_DataFiles.Preferences.HideUncheckedCalibers || batch.Load.Caliber.Checked) && (!m_DataFiles.Preferences.HideUncheckedSupplies || (batch.Load.Bullet.Checked && batch.Load.Case.Checked && batch.Load.Powder.Checked && batch.Load.Primer.Checked)))
			{
				ListViewItem listViewItem2 = AddBatch(batch, eFireArmType, Caliber, Bullet, Powder);
				if (listViewItem2 != null && m_DataFiles.Preferences.LastBatchSelected != null && m_DataFiles.Preferences.LastBatchSelected.CompareTo(batch) == 0)
				{
					listViewItem = listViewItem2;
				}
			}
		}
		Focus();
		if (listViewItem != null && listViewItem.Index >= 0)
		{
			listViewItem.Selected = true;
			EnsureVisible(listViewItem.Index);
		}
		else if (Items.Count > 0)
		{
			Items[0].Selected = true;
			m_DataFiles.Preferences.LastBatchSelected = (cBatch)Items[0].Tag;
			EnsureVisible(Items[0].Index);
		}
		Populating = false;
	}

	public void SetBatchData(ListViewItem Item, cBatch Batch)
	{
		Item.SubItems.Clear();
		Item.Text = Batch.BatchIDString;
		Item.Checked = Batch.Checked;
		Item.Group = Groups[(int)Batch.Load.FirearmType];
		Item.Tag = Batch;
		Item.SubItems.Add(string.IsNullOrEmpty(Batch.UserID) ? "" : Batch.UserID);
		Item.SubItems.Add(Batch.DateLoaded.ToShortDateString());
		Item.SubItems.Add((Batch.BatchTest != null) ? "Y" : "");
		Item.SubItems.Add(Batch.Load.Caliber.ToString());
		Item.SubItems.Add($"{Batch.NumRounds:N0}");
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Batch.Load.Bullet.DisplayShortName(Batch.Load.Bullet.ToWeightString()) : Batch.Load.Bullet.ToWeightString());
		bool flag = false;
		foreach (cCharge charge in Batch.Load.ChargeList)
		{
			if (charge.PowderWeight == Batch.PowderWeight)
			{
				if (charge.FillRatio > 100.0)
				{
					flag = true;
				}
				break;
			}
		}
		string text = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.PowderWeight);
		if (flag)
		{
			text += "C";
		}
		text += " {1} of {2}";
		Item.SubItems.Add(string.Format(text, cDataFiles.StandardToMetric(Batch.PowderWeight, cDataFiles.eDataType.PowderWeight), cDataFiles.MetricString(cDataFiles.eDataType.PowderWeight), m_DataFiles.Preferences.UseShortNames ? Batch.Load.Powder.DisplayShortName(Batch.Load.Powder.ToString()) : Batch.Load.Powder.ToString()));
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Batch.Load.Primer.DisplayShortName(Batch.Load.Primer.ToString()) : Batch.Load.Primer.ToString());
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Batch.Load.Case.DisplayShortName(Batch.Load.Case.ToShortString()) : Batch.Load.Case.ToShortString());
		if (Batch.Firearm != null)
		{
			Item.SubItems.Add(Batch.Firearm.ToString());
		}
		else
		{
			Item.SubItems.Add("Any Firearm");
		}
	}

	public ListViewItem UpdateBatch(cBatch Batch, cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, cPowder Powder, bool fSelect = false)
	{
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cBatch).CompareTo(Batch) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return null;
		}
		SetBatchData(listViewItem, Batch);
		listViewItem.Selected = fSelect;
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		Focus();
		return listViewItem;
	}

	public bool VerifyBatch(cBatch Batch, cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, cPowder Powder)
	{
		if (Batch.Load.FirearmType != eFirearmType)
		{
			return false;
		}
		if (Caliber != null && Batch.Load.Caliber != Caliber)
		{
			return false;
		}
		if (Bullet != null && Batch.Load.Bullet != Bullet)
		{
			return false;
		}
		if (Powder != null && Batch.Load.Powder != Powder)
		{
			return false;
		}
		return true;
	}
}
