using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewLoadComparer : cListViewComparer
{
	public cListViewLoadComparer(int nSortColumn, SortOrder SortOrder)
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
		switch (SortColumn)
		{
		case 0:
			num = cLoad2.Caliber.CompareTo(cLoad3.Caliber);
			if (num == 0)
			{
				num = cLoad2.Bullet.CompareTo(cLoad3.Bullet);
				if (num == 0)
				{
					num = cLoad2.Powder.CompareTo(cLoad3.Powder);
					if (num == 0)
					{
						num = cLoad2.Primer.CompareTo(cLoad3.Primer);
						if (num == 0)
						{
							num = cLoad2.Case.CompareTo(cLoad3.Case);
						}
					}
				}
			}
			flag = true;
			break;
		case 1:
			num = cLoad2.Bullet.CompareTo(cLoad3.Bullet);
			if (num == 0)
			{
				num = cLoad2.Caliber.CompareTo(cLoad3.Caliber);
				if (num == 0)
				{
					num = cLoad2.Powder.CompareTo(cLoad3.Powder);
					if (num == 0)
					{
						num = cLoad2.Primer.CompareTo(cLoad3.Primer);
						if (num == 0)
						{
							num = cLoad2.Case.CompareTo(cLoad3.Case);
						}
					}
				}
			}
			flag = true;
			break;
		case 2:
			num = cLoad2.Powder.CompareTo(cLoad3.Powder);
			if (num == 0)
			{
				num = cLoad2.Caliber.CompareTo(cLoad3.Caliber);
				if (num == 0)
				{
					num = cLoad2.Bullet.CompareTo(cLoad3.Bullet);
					if (num == 0)
					{
						num = cLoad2.Primer.CompareTo(cLoad3.Primer);
						if (num == 0)
						{
							num = cLoad2.Case.CompareTo(cLoad3.Case);
						}
					}
				}
			}
			flag = true;
			break;
		case 3:
			num = cLoad2.Primer.Manufacturer.CompareTo(cLoad3.Primer.Manufacturer);
			if (num == 0)
			{
				num = cLoad2.Caliber.CompareTo(cLoad3.Caliber);
				if (num == 0)
				{
					num = cLoad2.Bullet.CompareTo(cLoad3.Bullet);
					if (num == 0)
					{
						num = cLoad2.Powder.CompareTo(cLoad3.Powder);
						if (num == 0)
						{
							num = cLoad2.Primer.CompareTo(cLoad3.Primer);
							if (num == 0)
							{
								num = cLoad2.Case.CompareTo(cLoad3.Case);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 4:
			num = cLoad2.Case.CompareTo(cLoad3.Case);
			if (num == 0)
			{
				num = cLoad2.Case.Caliber.CompareTo(cLoad3.Case.Caliber);
				if (num == 0)
				{
					num = cLoad2.Bullet.CompareTo(cLoad3.Bullet);
					if (num == 0)
					{
						num = cLoad2.Powder.CompareTo(cLoad3.Powder);
						if (num == 0)
						{
							num = cLoad2.Primer.CompareTo(cLoad3.Primer);
						}
					}
				}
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
