using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewFirearmComparer : cListViewComparer
{
	public cListViewFirearmComparer(int nSortColumn, SortOrder SortOrder)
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
		cFirearm cFirearm2 = (cFirearm)(Object1 as ListViewItem).Tag;
		cFirearm cFirearm3 = (cFirearm)(Object2 as ListViewItem).Tag;
		if (cFirearm2 == null)
		{
			return 0;
		}
		if (cFirearm3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		double num2 = 0.0;
		double num3 = 0.0;
		switch (SortColumn)
		{
		case 0:
			num = CompareGear(cFirearm2, cFirearm3);
			if (num == 0)
			{
				num = cFirearm2.PrimaryCaliber.CompareTo(cFirearm3.PrimaryCaliber);
			}
			flag = true;
			break;
		case 1:
			num = cDataFiles.ComparePartNumbers(cFirearm2.PartNumber, cFirearm3.PartNumber);
			if (num == 0)
			{
				num = cFirearm2.Manufacturer.CompareTo(cFirearm3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cFirearm2.SerialNumber, cFirearm3.SerialNumber);
				}
			}
			flag = true;
			break;
		case 2:
			num = cDataFiles.ComparePartNumbers(cFirearm2.SerialNumber, cFirearm3.SerialNumber);
			if (num == 0)
			{
				num = cFirearm2.Manufacturer.CompareTo(cFirearm3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cFirearm2.PartNumber, cFirearm3.PartNumber);
				}
			}
			flag = true;
			break;
		case 3:
			num = cFirearm2.Description.CompareTo(cFirearm3.Description);
			if (num == 0)
			{
				num = cFirearm2.Manufacturer.CompareTo(cFirearm3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cFirearm2.PartNumber, cFirearm3.PartNumber);
					if (num == 0)
					{
						num = cDataFiles.ComparePartNumbers(cFirearm2.SerialNumber, cFirearm3.SerialNumber);
					}
				}
			}
			flag = true;
			break;
		case 4:
			num = cFirearm2.PrimaryCaliber.CompareTo(cFirearm3.PrimaryCaliber);
			if (num == 0)
			{
				CompareGear(cFirearm2, cFirearm3);
			}
			flag = true;
			break;
		case 5:
			num = cFirearm2.Source.CompareTo(cFirearm3.Source);
			if (num == 0)
			{
				num = cFirearm2.Manufacturer.CompareTo(cFirearm3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cFirearm2.PartNumber, cFirearm3.PartNumber);
					if (num == 0)
					{
						num = cDataFiles.ComparePartNumbers(cFirearm2.SerialNumber, cFirearm3.SerialNumber);
						if (num == 0)
						{
							num = cFirearm2.Description.CompareTo(cFirearm3.Description);
						}
					}
				}
			}
			flag = true;
			break;
		case 6:
			num = cFirearm2.PurchaseDate.CompareTo(cFirearm3.PurchaseDate);
			if (num == 0)
			{
				num = CompareGear(cFirearm2, cFirearm3);
			}
			flag = true;
			break;
		case 7:
			num = cFirearm2.PurchasePrice.CompareTo(cFirearm3.PurchasePrice);
			if (num == 0)
			{
				num = cFirearm2.Manufacturer.CompareTo(cFirearm3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cFirearm2.PartNumber, cFirearm3.PartNumber);
					if (num == 0)
					{
						num = cFirearm2.Description.CompareTo(cFirearm3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cFirearm2.SerialNumber, cFirearm3.SerialNumber);
							if (num == 0)
							{
								num = cFirearm2.Source.CompareTo(cFirearm3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 8:
			num = cFirearm2.Tax.CompareTo(cFirearm3.Tax);
			if (num == 0)
			{
				num = cFirearm2.Manufacturer.CompareTo(cFirearm3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cFirearm2.PartNumber, cFirearm3.PartNumber);
					if (num == 0)
					{
						num = cFirearm2.Description.CompareTo(cFirearm3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cFirearm2.SerialNumber, cFirearm3.SerialNumber);
							if (num == 0)
							{
								num = cFirearm2.Source.CompareTo(cFirearm3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 9:
			num = cFirearm2.Shipping.CompareTo(cFirearm3.Shipping);
			if (num == 0)
			{
				num = cFirearm2.Manufacturer.CompareTo(cFirearm3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cFirearm2.PartNumber, cFirearm3.PartNumber);
					if (num == 0)
					{
						num = cFirearm2.Description.CompareTo(cFirearm3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cFirearm2.SerialNumber, cFirearm3.SerialNumber);
							if (num == 0)
							{
								num = cFirearm2.Source.CompareTo(cFirearm3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 10:
			num2 = 0.0;
			if ((Object1 as ListViewItem).Text != "-")
			{
				double.TryParse((Object1 as ListViewItem).SubItems[10].Text, out num2);
			}
			num3 = 0.0;
			if ((Object2 as ListViewItem).Text != "-")
			{
				double.TryParse((Object2 as ListViewItem).SubItems[10].Text, out num3);
			}
			num = num2.CompareTo(num3);
			if (num == 0)
			{
				num = cFirearm2.Manufacturer.CompareTo(cFirearm3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cFirearm2.PartNumber, cFirearm3.PartNumber);
					if (num == 0)
					{
						num = cFirearm2.Description.CompareTo(cFirearm3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cFirearm2.SerialNumber, cFirearm3.SerialNumber);
							if (num == 0)
							{
								num = cFirearm2.Source.CompareTo(cFirearm3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 11:
			num2 = 0.0;
			if ((Object1 as ListViewItem).Text != "-")
			{
				double.TryParse((Object1 as ListViewItem).SubItems[11].Text, out num2);
			}
			num3 = 0.0;
			if ((Object2 as ListViewItem).Text != "-")
			{
				double.TryParse((Object2 as ListViewItem).SubItems[11].Text, out num3);
			}
			num = num2.CompareTo(num3);
			if (num == 0)
			{
				num = cFirearm2.Manufacturer.CompareTo(cFirearm3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cFirearm2.PartNumber, cFirearm3.PartNumber);
					if (num == 0)
					{
						num = cFirearm2.Description.CompareTo(cFirearm3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cFirearm2.SerialNumber, cFirearm3.SerialNumber);
							if (num == 0)
							{
								num = cFirearm2.Source.CompareTo(cFirearm3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 12:
			num2 = 0.0;
			if ((Object1 as ListViewItem).Text != "-")
			{
				double.TryParse((Object1 as ListViewItem).SubItems[12].Text, out num2);
			}
			num3 = 0.0;
			if ((Object2 as ListViewItem).Text != "-")
			{
				double.TryParse((Object2 as ListViewItem).SubItems[12].Text, out num3);
			}
			num = num2.CompareTo(num3);
			if (num == 0)
			{
				num = cFirearm2.Manufacturer.CompareTo(cFirearm3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cFirearm2.PartNumber, cFirearm3.PartNumber);
					if (num == 0)
					{
						num = cFirearm2.Description.CompareTo(cFirearm3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cFirearm2.SerialNumber, cFirearm3.SerialNumber);
							if (num == 0)
							{
								num = cFirearm2.Source.CompareTo(cFirearm3.Source);
							}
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

	public int CompareGear(cGear Gear1, cGear Gear2)
	{
		int num = Gear1.Manufacturer.CompareTo(Gear2.Manufacturer);
		if (num == 0)
		{
			num = cDataFiles.ComparePartNumbers(Gear1.PartNumber, Gear2.PartNumber);
			if (num == 0)
			{
				num = Gear1.Description.CompareTo(Gear2.Description);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(Gear1.SerialNumber, Gear2.SerialNumber);
				}
			}
		}
		return num;
	}
}
