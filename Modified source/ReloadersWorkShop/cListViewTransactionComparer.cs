using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewTransactionComparer : cListViewComparer
{
	public cListViewTransactionComparer(int nSortColumn, SortOrder SortOrder)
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
		cTransaction cTransaction2 = (cTransaction)(Object1 as ListViewItem).Tag;
		cTransaction cTransaction3 = (cTransaction)(Object2 as ListViewItem).Tag;
		if (cTransaction2 == null)
		{
			if (cTransaction3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cTransaction3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		switch (SortColumn)
		{
		case 0:
			num = cTransaction2.Date.CompareTo(cTransaction3.Date);
			if (num == 0)
			{
				num = ((cTransaction2.BatchID == 0) ? cTransaction2.Source.CompareTo(cTransaction3.Source) : cTransaction2.BatchID.CompareTo(cTransaction3.BatchID));
			}
			flag = true;
			break;
		case 2:
			num = ((cTransaction2.BatchID == 0) ? cTransaction2.Source.CompareTo(cTransaction3.Source) : cTransaction2.BatchID.CompareTo(cTransaction3.BatchID));
			flag = true;
			break;
		case 3:
			num = cTransaction2.Quantity.CompareTo(cTransaction3.Quantity);
			flag = true;
			break;
		case 4:
			num = cTransaction2.Cost.CompareTo(cTransaction3.Cost);
			flag = true;
			break;
		case 5:
			num = cTransaction2.Tax.CompareTo(cTransaction3.Tax);
			flag = true;
			break;
		case 6:
			num = cTransaction2.Shipping.CompareTo(cTransaction3.Shipping);
			flag = true;
			break;
		case 7:
		{
			double num2 = cTransaction2.Cost + cTransaction2.Tax + cTransaction2.Shipping;
			double value = cTransaction3.Cost + cTransaction3.Tax + cTransaction3.Shipping;
			num = num2.CompareTo(value);
			flag = true;
			break;
		}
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
