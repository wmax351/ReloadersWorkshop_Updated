using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewChargeTestComparer : cListViewComparer
{
	public cListViewChargeTestComparer(int nSortColumn, SortOrder SortOrder)
		: base(nSortColumn, SortOrder)
	{
	}
}
