using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewBulletCaliberComparer : cListViewComparer
{
	public cListViewBulletCaliberComparer(int nSortColumn, SortOrder SortOrder)
		: base(nSortColumn, SortOrder)
	{
	}

	public override int Compare(object Object1, object Object2)
	{
		if (Object1 == null)
		{
			if (Object2 == null)
			{
				return 0;
			}
			return -1;
		}
		if (Object2 == null)
		{
			return 1;
		}
		cBulletCaliber cBulletCaliber2 = (cBulletCaliber)(Object1 as ListViewItem).Tag;
		cBulletCaliber cBulletCaliber3 = (cBulletCaliber)(Object2 as ListViewItem).Tag;
		if (cBulletCaliber2 == null)
		{
			if (cBulletCaliber3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cBulletCaliber3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		if (SortColumn == 1)
		{
			num = cBulletCaliber2.COL.CompareTo(cBulletCaliber3.COL);
			flag = true;
		}
		if (flag)
		{
			if (SortingOrder == SortOrder.Descending)
			{
				return -num;
			}
			return num;
		}
		return base.Compare(Object1, Object2);
	}
}
