using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cChargeListView : cListView
{
	private cDataFiles m_DataFiles;

	private cLoad m_Load;

	private string m_strPowderWeightFormat = "{0:F1}";

	private cListViewColumn[] m_arColumns = new cListViewColumn[5]
	{
		new cListViewColumn(0, "ChargeHeader", "Charge", HorizontalAlignment.Center, 110),
		new cListViewColumn(1, "TestsHeader", "# Tests", HorizontalAlignment.Center, 110),
		new cListViewColumn(2, "RatioHeader", "Fill Ratio (%)", HorizontalAlignment.Center, 110),
		new cListViewColumn(3, "FavoriteHeader", "Favorite?", HorizontalAlignment.Center, 110),
		new cListViewColumn(4, "RejectHeader", "Reject?", HorizontalAlignment.Center, 110)
	};

	public cChargeListView(cDataFiles DataFiles, cLoad Load)
		: base(DataFiles, cPreferences.eApplicationListView.ChargeListView)
	{
		m_DataFiles = DataFiles;
		m_Load = Load;
		SortingOrder = m_DataFiles.Preferences.ChargeSortOrder;
		SortingColumn = m_DataFiles.Preferences.ChargeSortColumn;
		m_arColumns[0].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.PowderWeight)})";
		PopulateColumns(m_arColumns);
		Populate(m_Load, null);
		Initialized = true;
	}

	public ListViewItem AddCharge(cCharge Charge, bool fSelect = false)
	{
		ListViewItem listViewItem = null;
		listViewItem = new ListViewItem(Charge.ToString());
		SetChargeData(listViewItem, Charge);
		try
		{
			Items.Add(listViewItem);
		}
		catch
		{
		}
		if (Charge.Favorite)
		{
			listViewItem.ImageIndex = 0;
		}
		else if (Charge.Reject)
		{
			listViewItem.ImageIndex = 1;
		}
		else
		{
			listViewItem.ImageIndex = -1;
		}
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.ChargeSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewChargeComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			m_DataFiles.Preferences.ChargeSortColumn = args.Column;
			ListViewItemSorter = new cListViewChargeComparer(SortingColumn, SortingOrder);
		}
		Invalidate(invalidateChildren: true);
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
	}

	public void Populate(cLoad Load, cCharge SelectCharge)
	{
		Populating = true;
		m_strPowderWeightFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.PowderWeight);
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cCharge charge in Load.ChargeList)
		{
			ListViewItem listViewItem2 = AddCharge(charge);
			if (listViewItem2 != null && SelectCharge != null && SelectCharge.CompareTo(charge) == 0)
			{
				listViewItem = listViewItem2;
			}
		}
		Focus();
		if (listViewItem != null)
		{
			listViewItem.Selected = true;
			m_DataFiles.Preferences.LastChargeSelected = (cCharge)Items[0].Tag;
			EnsureVisible(listViewItem.Index);
		}
		else if (Items.Count > 0)
		{
			Items[0].Selected = true;
			EnsureVisible(Items[0].Index);
		}
		Populating = false;
	}

	public void SetChargeData(ListViewItem Item, cCharge Charge)
	{
		Item.SubItems.Clear();
		Item.Text = string.Format(Charge.ToString());
		Item.Tag = Charge;
		Item.SubItems.Add((Charge.TestList.Count > 0) ? $"{Charge.TestList.Count:G}" : "-");
		Item.SubItems.Add((Charge.FillRatio != 0.0) ? $"{Charge.FillRatio:F2}" : "-");
		Item.SubItems.Add(Charge.Favorite ? "Y" : "");
		Item.SubItems.Add(Charge.Reject ? "Y" : "");
	}
}
