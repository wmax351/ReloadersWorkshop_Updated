using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewAmmoComparer : cListViewComparer
{
	public cListViewAmmoComparer(int nSortColumn, SortOrder SortOrder)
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
		cAmmo cAmmo2 = (cAmmo)(Object1 as ListViewItem).Tag;
		cAmmo cAmmo3 = (cAmmo)(Object2 as ListViewItem).Tag;
		if (cAmmo2 == null)
		{
			return 0;
		}
		if (cAmmo3 == null)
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
			if (cAmmo2.Manufacturer == null)
			{
				num = ((cAmmo3.Manufacturer != null) ? "Reload".CompareTo(cAmmo3.Manufacturer.Name) : 0);
			}
			else
			{
				num = ((cAmmo3.Manufacturer != null) ? cAmmo2.Manufacturer.CompareTo(cAmmo3.Manufacturer) : cAmmo2.Manufacturer.Name.CompareTo("Reload"));
			}
			if (num == 0)
			{
				text = cAmmo2.PartNumber;
				text2 = cAmmo3.PartNumber;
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
		case 1:
			text = cAmmo2.PartNumber;
			text2 = cAmmo3.PartNumber;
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
			flag = true;
			break;
		case 6:
			num = cAmmo2.BulletWeight.CompareTo(cAmmo3.BulletWeight);
			flag = true;
			break;
		case 8:
			num = cAmmo2.BallisticCoefficient.CompareTo(cAmmo3.BallisticCoefficient);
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
