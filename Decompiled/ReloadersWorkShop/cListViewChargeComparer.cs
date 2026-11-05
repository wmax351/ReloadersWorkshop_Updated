using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewChargeComparer : cListViewComparer
{
	public cListViewChargeComparer(int nSortColumn, SortOrder SortOrder)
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
		cCharge cCharge2 = (cCharge)(Object1 as ListViewItem).Tag;
		cCharge cCharge3 = (cCharge)(Object2 as ListViewItem).Tag;
		if (cCharge2 == null)
		{
			if (cCharge3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cCharge3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		switch (SortColumn)
		{
		case 0:
			num = cCharge2.PowderWeight.CompareTo(cCharge3.PowderWeight);
			flag = true;
			break;
		case 1:
			num = cCharge2.TestList.Count.CompareTo(cCharge3.TestList.Count);
			flag = true;
			break;
		case 2:
			num = cCharge2.FillRatio.CompareTo(cCharge3.FillRatio);
			flag = true;
			break;
		case 3:
			num = cCharge2.Favorite.CompareTo(cCharge3.Favorite);
			flag = true;
			break;
		case 4:
			num = cCharge2.Reject.CompareTo(cCharge3.Reject);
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
