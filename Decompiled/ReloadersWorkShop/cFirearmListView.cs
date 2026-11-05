using System;
using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cFirearmListView : cListView
{
	private cDataFiles m_DataFiles;

	private cListViewColumn[] m_arColumns = new cListViewColumn[13]
	{
		new cListViewColumn(0, "ManufacturerHeader", "Manufacturer", HorizontalAlignment.Left, 140),
		new cListViewColumn(1, "ModelHeader", "Model", HorizontalAlignment.Left, 140),
		new cListViewColumn(2, "SerialHeader", "Serial #", HorizontalAlignment.Left, 140),
		new cListViewColumn(3, "DescriptionHeader", "Description", HorizontalAlignment.Left, 160),
		new cListViewColumn(4, "CaliberHeader", "Primary Caliber", HorizontalAlignment.Left, 160),
		new cListViewColumn(5, "SourceHeader", "Acquired from", HorizontalAlignment.Left, 200),
		new cListViewColumn(6, "DateHeader", "Date", HorizontalAlignment.Center, 80),
		new cListViewColumn(7, "PriceHeader", "Price", HorizontalAlignment.Right, 80),
		new cListViewColumn(8, "TaxHeader", "Tax", HorizontalAlignment.Right, 80),
		new cListViewColumn(9, "ShippingHeader", "Shipping", HorizontalAlignment.Right, 80),
		new cListViewColumn(10, "TransferFeesHeader", "Transfer Fees", HorizontalAlignment.Right, 100),
		new cListViewColumn(11, "OtherFeesHeader", "Other Fees", HorizontalAlignment.Right, 100),
		new cListViewColumn(12, "TotalHeader", "Total", HorizontalAlignment.Right, 80)
	};

	public cFirearmListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.FirearmsListView)
	{
		m_DataFiles = DataFiles;
		SetColumns();
		CheckBoxes = true;
		Font = new Font(Font, FontStyle.Bold);
		PopulateGroups();
		SortingOrder = m_DataFiles.Preferences.FirearmSortOrder;
		SortingColumn = m_DataFiles.Preferences.FirearmSortColumn;
		ListViewItemSorter = new cListViewFirearmComparer(SortingColumn, SortingOrder);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddFirearm(cFirearm Firearm, bool fSelect = false)
	{
		if (!VerifyFirearm(Firearm))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetFirearmData(listViewItem, Firearm);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.FirearmSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewFirearmComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			Invalidate(invalidateChildren: true);
			ListViewItemSorter = new cListViewFirearmComparer(SortingColumn, SortingOrder);
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		m_DataFiles.Preferences.FirearmSortColumn = args.Column;
	}

	public override void Populate()
	{
		Populating = true;
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			ListViewItem listViewItem2 = AddFirearm(firearm);
			if (listViewItem2 != null && m_DataFiles.Preferences.LastFirearmSelected != null && m_DataFiles.Preferences.LastFirearmSelected.CompareTo(firearm) == 0)
			{
				listViewItem = listViewItem2;
			}
		}
		if (listViewItem != null)
		{
			listViewItem.Selected = true;
		}
		else if (Items.Count > 0)
		{
			Items[0].Selected = true;
			m_DataFiles.Preferences.LastFirearmSelected = (cFirearm)Items[0].Tag;
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		Populating = false;
	}

	public void SetColumns()
	{
		m_arColumns[7].Text = $"Price ({m_DataFiles.Preferences.Currency})";
		m_arColumns[8].Text = $"Tax ({m_DataFiles.Preferences.Currency})";
		m_arColumns[9].Text = $"Shipping ({m_DataFiles.Preferences.Currency})";
		m_arColumns[10].Text = $"Transfer Fees ({m_DataFiles.Preferences.Currency})";
		m_arColumns[11].Text = $"Other Fees ({m_DataFiles.Preferences.Currency})";
		m_arColumns[12].Text = $"Total ({m_DataFiles.Preferences.Currency})";
		PopulateColumns(m_arColumns);
	}

	public void SetFirearmData(ListViewItem Item, cFirearm Firearm)
	{
		Item.SubItems.Clear();
		cCaliber.CurrentFirearmType = Firearm.FirearmType;
		Item.Text = Firearm.Manufacturer.ToString();
		Item.Group = Groups[(int)Firearm.FirearmType];
		Item.Tag = Firearm;
		Item.Checked = Firearm.Checked;
		Item.SubItems.Add(Firearm.PartNumber);
		Item.SubItems.Add(Firearm.SerialNumber);
		Item.SubItems.Add(Firearm.Description);
		Item.SubItems.Add(Firearm.PrimaryCaliber.ToString());
		Item.SubItems.Add(Firearm.Source);
		if (Firearm.PurchaseDate.Year == 1)
		{
			Firearm.PurchaseDate = DateTime.Today;
		}
		Item.SubItems.Add((!string.IsNullOrEmpty(Firearm.Source)) ? $"{Firearm.PurchaseDate.ToShortDateString()}" : "");
		Item.SubItems.Add((!string.IsNullOrEmpty(Firearm.Source) && Firearm.PurchasePrice != 0.0) ? $"{Firearm.PurchasePrice:F2}" : "-");
		Item.SubItems.Add((!string.IsNullOrEmpty(Firearm.Source) && Firearm.Tax != 0.0) ? $"{Firearm.Tax:F2}" : "-");
		Item.SubItems.Add((!string.IsNullOrEmpty(Firearm.Source) && Firearm.Shipping != 0.0) ? $"{Firearm.Shipping:F2}" : "-");
		Item.SubItems.Add((!string.IsNullOrEmpty(Firearm.Source) && Firearm.TransferFees != 0.0) ? $"{Firearm.TransferFees:F2}" : "-");
		Item.SubItems.Add((!string.IsNullOrEmpty(Firearm.Source) && Firearm.OtherFees != 0.0) ? $"{Firearm.OtherFees:F2}" : "-");
		double num = Firearm.PurchasePrice + Firearm.Tax + Firearm.Shipping + Firearm.TransferFees + Firearm.OtherFees;
		Item.SubItems.Add((!string.IsNullOrEmpty(Firearm.Source) && num != 0.0 && Firearm.PurchaseDate.Year > 1) ? $"{num:F2}" : "-");
	}

	public ListViewItem UpdateFirearm(cFirearm Firearm, bool fSelect = false)
	{
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cFirearm).CompareTo(Firearm) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddFirearm(Firearm, fSelect);
		}
		SetFirearmData(listViewItem, Firearm);
		if (fSelect)
		{
			listViewItem.Selected = fSelect;
			listViewItem.EnsureVisible();
		}
		Focus();
		return listViewItem;
	}

	public bool VerifyFirearm(cFirearm Firearm)
	{
		return true;
	}
}
