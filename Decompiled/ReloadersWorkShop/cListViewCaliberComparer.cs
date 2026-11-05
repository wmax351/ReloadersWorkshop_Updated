using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewCaliberComparer : cListViewComparer
{
	public cListViewCaliberComparer(int nSortColumn, SortOrder SortOrder)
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
		cCaliber cCaliber2 = (cCaliber)(Object1 as ListViewItem).Tag;
		cCaliber cCaliber3 = (cCaliber)(Object2 as ListViewItem).Tag;
		if (cCaliber2 == null)
		{
			if (cCaliber3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cCaliber3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		switch (SortColumn)
		{
		case 5:
			num = cCaliber2.MinBulletDiameter.CompareTo(cCaliber3.MinBulletDiameter);
			flag = true;
			break;
		case 6:
			num = cCaliber2.MaxBulletDiameter.CompareTo(cCaliber3.MaxBulletDiameter);
			flag = true;
			break;
		case 7:
			num = cCaliber2.MinBulletWeight.CompareTo(cCaliber3.MinBulletWeight);
			flag = true;
			break;
		case 8:
			num = cCaliber2.MaxBulletWeight.CompareTo(cCaliber3.MaxBulletWeight);
			flag = true;
			break;
		case 9:
			num = cCaliber2.CaseTrimLength.CompareTo(cCaliber3.CaseTrimLength);
			flag = true;
			break;
		case 10:
			num = cCaliber2.MaxCaseLength.CompareTo(cCaliber3.MaxCaseLength);
			flag = true;
			break;
		case 11:
			num = cCaliber2.MaxCOL.CompareTo(cCaliber3.MaxCOL);
			flag = true;
			break;
		case 12:
			num = cCaliber2.MaxNeckDiameter.CompareTo(cCaliber3.MaxNeckDiameter);
			flag = true;
			break;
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
