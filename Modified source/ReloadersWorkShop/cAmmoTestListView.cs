using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cAmmoTestListView : cListView
{
	private cDataFiles m_DataFiles;

	private cAmmo m_Ammo;

	private string m_strGroupFormat = "{0:F2}";

	private cListViewColumn[] m_arColumns = new cListViewColumn[6]
	{
		new cListViewColumn(0, "DateHeader", "Test Date", HorizontalAlignment.Left, 120),
		new cListViewColumn(1, "FirearmHeader", "Firearm", HorizontalAlignment.Left, 200),
		new cListViewColumn(2, "MuzzleVelocityHeader", "Muzzle Vel.", HorizontalAlignment.Center, 100),
		new cListViewColumn(3, "BestGroupHeader", "Best Group", HorizontalAlignment.Center, 100),
		new cListViewColumn(4, "MOAHeader", "MOA", HorizontalAlignment.Center, 100),
		new cListViewColumn(5, "RangeHeader", "Range", HorizontalAlignment.Center, 100)
	};

	public cAmmoTestListView(cDataFiles DataFiles, cAmmo Ammo)
		: base(DataFiles, cPreferences.eApplicationListView.AmmoTestListView)
	{
		m_DataFiles = DataFiles;
		m_Ammo = Ammo;
		SortingOrder = m_DataFiles.Preferences.AmmoTestSortOrder;
		SortingColumn = m_DataFiles.Preferences.AmmoTestSortColumn;
		m_arColumns[2].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Velocity)})";
		m_arColumns[3].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.GroupSize)})";
		m_arColumns[5].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Range)})";
		PopulateColumns(m_arColumns);
		Populate(m_Ammo);
		Initialized = true;
	}

	public ListViewItem AddAmmoTest(cAmmoTest AmmoTest, bool fSelect = false)
	{
		if (!VerifyAmmoTest(AmmoTest))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetAmmoTestData(listViewItem, AmmoTest);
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

	public void Populate(cAmmo Ammo)
	{
		Populating = true;
		m_strGroupFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.GroupSize);
		Items.Clear();
		foreach (cAmmoTest test in Ammo.TestList)
		{
			AddAmmoTest(test);
		}
		Focus();
		if (Items.Count > 0)
		{
			Items[0].Selected = true;
			EnsureVisible(Items[0].Index);
		}
		Populating = false;
	}

	public void SetAmmoTestData(ListViewItem Item, cAmmoTest AmmoTest)
	{
		Item.SubItems.Clear();
		Item.Text = AmmoTest.TestDate.ToShortDateString();
		Item.Tag = AmmoTest;
		Item.SubItems.Add((AmmoTest.Firearm != null) ? AmmoTest.Firearm.ToString() : "Factory");
		Item.SubItems.Add($"{cDataFiles.StandardToMetric(AmmoTest.MuzzleVelocity, cDataFiles.eDataType.Velocity):G0}");
		Item.SubItems.Add(string.Format(m_strGroupFormat, cDataFiles.StandardToMetric(AmmoTest.BestGroup, cDataFiles.eDataType.GroupSize)));
		double bestGroup = AmmoTest.BestGroup;
		double bestGroupRange = AmmoTest.BestGroupRange;
		double num = ((bestGroup != 0.0 && bestGroupRange != 0.0) ? (bestGroup / (bestGroupRange / 100.0 * 1.047)) : 0.0);
		Item.SubItems.Add($"{num:F3}");
		Item.SubItems.Add($"{cDataFiles.StandardToMetric(AmmoTest.BestGroupRange, cDataFiles.eDataType.Range):N0}");
	}

	public void UpdateAmmoTest(cAmmoTest AmmoTest, bool fSelect = false)
	{
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cAmmoTest).Equals(AmmoTest))
			{
				SetAmmoTestData(item, AmmoTest);
				item.Selected = fSelect;
				if (SelectedItems.Count > 0)
				{
					SelectedItems[0].EnsureVisible();
				}
				return;
			}
		}
		AddAmmoTest(AmmoTest, fSelect);
	}

	public bool VerifyAmmoTest(cAmmoTest AmmoTest)
	{
		return true;
	}
}
