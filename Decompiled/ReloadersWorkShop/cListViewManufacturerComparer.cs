using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewManufacturerComparer : cListViewComparer
{
	public cListViewManufacturerComparer(int nSortColumn, SortOrder SortOrder)
		: base(nSortColumn, SortOrder)
	{
	}
}
