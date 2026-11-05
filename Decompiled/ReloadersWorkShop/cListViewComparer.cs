using System.Collections;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cListViewComparer : IComparer
{
	private int m_nSortColumn;

	private SortOrder m_SortOrder = SortOrder.Ascending;

	public int SortColumn
	{
		get
		{
			return m_nSortColumn;
		}
		set
		{
			m_nSortColumn = value;
		}
	}

	public SortOrder SortingOrder
	{
		get
		{
			return m_SortOrder;
		}
		set
		{
			m_SortOrder = value;
		}
	}

	public cListViewComparer(int nSortColumn, SortOrder SortOrder)
	{
		m_nSortColumn = nSortColumn;
		m_SortOrder = SortOrder;
	}

	public virtual int Compare(object Object1, object Object2)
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
		int num = string.Compare((Object1 as ListViewItem).SubItems[m_nSortColumn].Text, (Object2 as ListViewItem).SubItems[m_nSortColumn].Text);
		if (m_SortOrder == SortOrder.Descending)
		{
			return -num;
		}
		return num;
	}
}
