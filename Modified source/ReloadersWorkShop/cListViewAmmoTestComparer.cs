using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewAmmoTestComparer : cListViewComparer
{
	public cListViewAmmoTestComparer(int nSortColumn, SortOrder SortOrder)
		: base(nSortColumn, SortOrder)
	{
	}
}
