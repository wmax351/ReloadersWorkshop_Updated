using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewCopyChargeComparer : cListViewComparer
{
	public cListViewCopyChargeComparer(int nSortColumn, SortOrder SortOrder)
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
		cLoad cLoad2 = (cLoad)(Object1 as ListViewItem).Tag;
		cLoad cLoad3 = (cLoad)(Object2 as ListViewItem).Tag;
		if (cLoad2 == null)
		{
			return 0;
		}
		if (cLoad3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		if (SortColumn == 0)
		{
			num = cLoad2.Bullet.Manufacturer.CompareTo(cLoad3.Bullet.Manufacturer);
			if (num == 0)
			{
				string text = cLoad2.Bullet.PartNumber;
				string text2 = cLoad3.Bullet.PartNumber;
				if (text.Length != text2.Length)
				{
					if (text.Length > text2.Length)
					{
						string text3 = "";
						while (text.Length > text2.Length + text3.Length)
						{
							text3 += " ";
						}
						text2 = text3 + text2;
					}
					else
					{
						string text4 = "";
						while (text2.Length > text.Length + text4.Length)
						{
							text4 += " ";
						}
						text = text4 + text;
					}
				}
				num = text.CompareTo(text2);
				if (num == 0)
				{
					num = cLoad2.Powder.CompareTo(cLoad3.Powder);
				}
			}
			flag = true;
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
