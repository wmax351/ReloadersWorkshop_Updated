using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewBatchComparer : cListViewComparer
{
	public cListViewBatchComparer(int nSortColumn, SortOrder SortOrder)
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
		cBatch cBatch2 = (cBatch)(Object1 as ListViewItem).Tag;
		cBatch cBatch3 = (cBatch)(Object2 as ListViewItem).Tag;
		if (cBatch2 == null)
		{
			if (cBatch3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cBatch3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		switch (SortColumn)
		{
		case 0:
			num = cBatch2.BatchID.CompareTo(cBatch3.BatchID);
			flag = true;
			break;
		case 2:
			num = cBatch2.DateLoaded.CompareTo(cBatch3.DateLoaded);
			if (num == 0)
			{
				num = cBatch2.BatchID.CompareTo(cBatch3.BatchID);
			}
			flag = true;
			break;
		case 3:
			num = 0;
			if (cBatch2.BatchTest != null)
			{
				if (cBatch3.BatchTest == null)
				{
					num = 1;
				}
			}
			else if (cBatch3.BatchTest != null)
			{
				num = -1;
			}
			if (num == 0)
			{
				num = cBatch2.BatchID.CompareTo(cBatch3.BatchID);
			}
			flag = true;
			break;
		case 5:
			num = cBatch2.NumRounds.CompareTo(cBatch3.NumRounds);
			if (num == 0)
			{
				num = cBatch2.BatchID.CompareTo(cBatch3.BatchID);
			}
			flag = true;
			break;
		case 6:
			num = cBatch2.Load.Bullet.CompareTo(cBatch3.Load.Bullet);
			if (num == 0)
			{
				num = cBatch2.BatchID.CompareTo(cBatch3.BatchID);
			}
			flag = true;
			break;
		case 7:
			num = cBatch2.Load.Powder.CompareTo(cBatch3.Load.Powder);
			if (num == 0)
			{
				num = cBatch2.PowderWeight.CompareTo(cBatch3.PowderWeight);
				if (num == 0)
				{
					num = cBatch2.BatchID.CompareTo(cBatch3.BatchID);
				}
			}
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
