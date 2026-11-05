using System;
using System.Windows.Forms;

namespace ReloadersWorkShop;

[Serializable]
public class cListViewColumn : ColumnHeader
{
	public cListViewColumn()
	{
	}

	public cListViewColumn(int nDisplayIndex, string strName, string strText, HorizontalAlignment Alignment, int nWidth)
	{
		DisplayIndex = nDisplayIndex;
		Name = strName;
		Text = strText;
		TextAlign = Alignment;
		Width = nWidth;
	}

	public cListViewColumn(ColumnHeader Column)
	{
		DisplayIndex = Column.DisplayIndex;
		Name = Column.Name;
		Text = Column.Text;
		TextAlign = Column.TextAlign;
		Width = Column.Width;
	}

	public cListViewColumn(cListViewColumn Column)
	{
		DisplayIndex = Column.DisplayIndex;
		Name = Column.Name;
		Text = Column.Text;
		TextAlign = Column.TextAlign;
		Width = Column.Width;
	}

	public static int Comparer(cListViewColumn Column1, cListViewColumn Column2)
	{
		if (Column1 == null)
		{
			if (Column2 != null)
			{
				return -1;
			}
			return 0;
		}
		return Column1.CompareTo(Column2);
	}

	public int CompareTo(cListViewColumn Column)
	{
		if (Column == null)
		{
			return 1;
		}
		return DisplayIndex.CompareTo(Column.DisplayIndex);
	}
}
