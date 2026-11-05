using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewBatchTestComparer : cListViewComparer
{
	public cListViewBatchTestComparer(int nSortColumn, SortOrder SortOrder)
		: base(nSortColumn, SortOrder)
	{
	}
}
