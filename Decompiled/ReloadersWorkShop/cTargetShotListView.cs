using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cTargetShotListView : cListView
{
	private cDataFiles m_DataFiles;

	private cTarget m_Target;

	private string m_strGroupFormat = "{0:F2}";

	private cListViewColumn[] m_arColumns = new cListViewColumn[5]
	{
		new cListViewColumn(0, "ShotHeader", "Shot #", HorizontalAlignment.Center, 100),
		new cListViewColumn(1, "OffsetHeader", "Offset", HorizontalAlignment.Left, 200),
		new cListViewColumn(2, "InchesHeader", "Offset", HorizontalAlignment.Center, 100),
		new cListViewColumn(3, "MOAHeader", "Offset MOA", HorizontalAlignment.Center, 100),
		new cListViewColumn(4, "MilsHeader", "Offset Mils", HorizontalAlignment.Center, 100)
	};

	public cTargetShotListView(cDataFiles DataFiles, cTarget Target)
		: base(DataFiles, cPreferences.eApplicationListView.AmmoTestListView)
	{
		m_DataFiles = DataFiles;
		m_Target = Target;
		Font = new Font(Font, FontStyle.Bold);
		SortingOrder = m_DataFiles.Preferences.AmmoTestSortOrder;
		SortingColumn = m_DataFiles.Preferences.AmmoTestSortColumn;
		m_arColumns[2].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)})";
		PopulateColumns(m_arColumns);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddShot(Point Shot, bool fSelect = false)
	{
		ListViewItem listViewItem = new ListViewItem();
		SetShotData(listViewItem, Shot);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.AmmoTestSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewAmmoTestComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			ListViewItemSorter = new cListViewAmmoTestComparer(SortingColumn, SortingOrder);
		}
		Invalidate(invalidateChildren: true);
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		m_DataFiles.Preferences.AmmoTestSortColumn = args.Column;
	}

	public override void Populate()
	{
		Populating = true;
		m_strGroupFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.GroupSize);
		Items.Clear();
		foreach (Point shot in m_Target.ShotList)
		{
			AddShot(shot);
		}
		Focus();
		if (Items.Count > 0)
		{
			Items[0].Selected = true;
			EnsureVisible(Items[0].Index);
		}
		Populating = false;
	}

	public void SetShotData(ListViewItem Item, Point Shot)
	{
		Item.SubItems.Clear();
		Item.Text = $"{Items.Count + 1:G0}";
		Item.SubItems.Add(m_Target.OffsetString(Shot));
		Item.SubItems.Add(string.Format(m_strGroupFormat, cDataFiles.StandardToMetric(m_Target.OffsetLength(Shot), cDataFiles.eDataType.GroupSize)));
		Item.SubItems.Add($"{m_Target.OffsetMOA(Shot):F3}");
		Item.SubItems.Add($"{m_Target.OffsetMils(Shot):F3}");
	}
}
