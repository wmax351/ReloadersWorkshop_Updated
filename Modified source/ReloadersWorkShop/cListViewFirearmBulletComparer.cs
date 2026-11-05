using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewFirearmBulletComparer : cListViewComparer
{
	public cListViewFirearmBulletComparer(int nSortColumn, SortOrder SortOrder)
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
		cFirearmBullet cFirearmBullet2 = (cFirearmBullet)(Object1 as ListViewItem).Tag;
		cFirearmBullet cFirearmBullet3 = (cFirearmBullet)(Object2 as ListViewItem).Tag;
		if (cFirearmBullet2 == null)
		{
			if (cFirearmBullet3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cFirearmBullet3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		switch (SortColumn)
		{
		case 0:
			num = cFirearmBullet2.Bullet.Manufacturer.CompareTo(cFirearmBullet3.Bullet.Manufacturer);
			if (num == 0)
			{
				string text = cFirearmBullet2.Bullet.PartNumber;
				string text2 = cFirearmBullet3.Bullet.PartNumber;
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
		case 1:
			num = cFirearmBullet2.COL.CompareTo(cFirearmBullet3.COL);
			flag = true;
			break;
		case 2:
			num = cFirearmBullet2.CBTO.CompareTo(cFirearmBullet3.CBTO);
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
