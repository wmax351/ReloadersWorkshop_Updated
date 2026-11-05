using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewPrimerComparer : cListViewComparer
{
	private cDataFiles m_DataFiles;

	public cListViewPrimerComparer(cDataFiles DataFiles, int nSortColumn, SortOrder SortOrder)
		: base(nSortColumn, SortOrder)
	{
		m_DataFiles = DataFiles;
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
		cPrimer cPrimer2 = (cPrimer)(Object1 as ListViewItem).Tag;
		cPrimer cPrimer3 = (cPrimer)(Object2 as ListViewItem).Tag;
		if (cPrimer2 == null)
		{
			if (cPrimer3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cPrimer3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		switch (SortColumn)
		{
		case 0:
			num = cPrimer2.Manufacturer.CompareTo(cPrimer3.Manufacturer);
			if (num == 0)
			{
				num = cPrimer2.Model.CompareTo(cPrimer3.Model);
			}
			flag = true;
			break;
		case 8:
		{
			double num2 = cPrimer2.Quantity;
			double value = cPrimer3.Quantity;
			if (m_DataFiles.Preferences.TrackInventory)
			{
				num2 = cPrimer2.QuantityOnHand;
				value = cPrimer3.QuantityOnHand;
			}
			num = num2.CompareTo(value);
			flag = true;
			break;
		}
		case 9:
		{
			double result = 0.0;
			if ((Object1 as ListViewItem).Text != "-")
			{
				double.TryParse((Object1 as ListViewItem).SubItems[9].Text, out result);
			}
			double result2 = 0.0;
			if ((Object2 as ListViewItem).Text != "-")
			{
				double.TryParse((Object2 as ListViewItem).SubItems[9].Text, out result2);
			}
			num = result.CompareTo(result2);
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
