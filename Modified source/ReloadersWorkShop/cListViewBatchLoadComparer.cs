using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewBatchLoadComparer : cListViewComparer
{
	public cListViewBatchLoadComparer(int nSortColumn, SortOrder SortOrder)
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
			if (cLoad3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cLoad3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		string text = "";
		string text2 = "";
		switch (SortColumn)
		{
		case 0:
			num = cLoad2.Caliber.CompareTo(cLoad3.Caliber);
			flag = true;
			break;
		case 1:
			num = cLoad2.Bullet.Manufacturer.CompareTo(cLoad3.Bullet.Manufacturer);
			if (num == 0)
			{
				text = cLoad2.Bullet.PartNumber;
				text2 = cLoad3.Bullet.PartNumber;
				if (text.Length != text2.Length)
				{
					string text3 = "";
					if (text.Length < text2.Length)
					{
						while (text.Length + text3.Length < text2.Length)
						{
							text3 += " ";
						}
						text = text3 + text;
					}
					else
					{
						while (text2.Length + text3.Length < text.Length)
						{
							text3 += " ";
						}
						text2 = text3 + text2;
					}
				}
				num = text.CompareTo(text2);
			}
			flag = true;
			break;
		case 2:
			num = cLoad2.Powder.Manufacturer.CompareTo(cLoad3.Powder.Manufacturer);
			if (num == 0)
			{
				text = cLoad2.Powder.Type;
				text2 = cLoad3.Powder.Type;
				if (text.Length != text2.Length)
				{
					string text5 = "";
					if (text.Length < text2.Length)
					{
						while (text.Length + text5.Length < text2.Length)
						{
							text5 += " ";
						}
						text = text5 + text;
					}
					else
					{
						while (text2.Length + text5.Length < text.Length)
						{
							text5 += " ";
						}
						text2 = text5 + text2;
					}
				}
				num = text.CompareTo(text2);
			}
			flag = true;
			break;
		case 3:
			num = cLoad2.Primer.Manufacturer.CompareTo(cLoad3.Primer.Manufacturer);
			if (num == 0)
			{
				text = cLoad2.Primer.Model;
				text2 = cLoad3.Primer.Model;
				if (text.Length != text2.Length)
				{
					string text4 = "";
					if (text.Length < text2.Length)
					{
						while (text.Length + text4.Length < text2.Length)
						{
							text4 += " ";
						}
						text = text4 + text;
					}
					else
					{
						while (text2.Length + text4.Length < text.Length)
						{
							text4 += " ";
						}
						text2 = text4 + text2;
					}
				}
				num = text.CompareTo(text2);
			}
			flag = true;
			break;
		case 4:
			num = cLoad2.Case.Manufacturer.CompareTo(cLoad3.Case.Manufacturer);
			if (num == 0)
			{
				num = cLoad2.Case.Caliber.CompareTo(cLoad3.Case.Caliber);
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
