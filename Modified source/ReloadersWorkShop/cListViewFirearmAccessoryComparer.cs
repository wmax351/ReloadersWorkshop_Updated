using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewFirearmAccessoryComparer : cListViewComparer
{
	public cListViewFirearmAccessoryComparer(int nSortColumn, SortOrder SortOrder)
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
		cGear cGear2 = (cGear)(Object1 as ListViewItem).Tag;
		cGear cGear3 = (cGear)(Object2 as ListViewItem).Tag;
		if (cGear2 == null)
		{
			return 0;
		}
		if (cGear3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		switch (SortColumn)
		{
		case 0:
			num = CompareGear(cGear2, cGear3);
			flag = true;
			break;
		case 1:
			num = cDataFiles.ComparePartNumbers(cGear2.PartNumber, cGear3.PartNumber);
			if (num == 0)
			{
				num = cGear2.Manufacturer.CompareTo(cGear3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cGear2.SerialNumber, cGear3.SerialNumber);
				}
			}
			flag = true;
			break;
		case 2:
			num = cDataFiles.ComparePartNumbers(cGear2.SerialNumber, cGear3.SerialNumber);
			if (num == 0)
			{
				num = cGear2.Manufacturer.CompareTo(cGear3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cGear2.PartNumber, cGear3.PartNumber);
				}
			}
			flag = true;
			break;
		case 3:
			num = cGear2.Description.CompareTo(cGear3.Description);
			if (num == 0)
			{
				num = cGear2.Manufacturer.CompareTo(cGear3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cGear2.PartNumber, cGear3.PartNumber);
					if (num == 0)
					{
						num = cDataFiles.ComparePartNumbers(cGear2.SerialNumber, cGear3.SerialNumber);
					}
				}
			}
			flag = true;
			break;
		case 4:
			num = (Object1 as ListViewItem).SubItems[4].Text.CompareTo((Object2 as ListViewItem).SubItems[4].Text);
			if (num == 0)
			{
				CompareGear(cGear2, cGear3);
			}
			flag = true;
			break;
		case 5:
			num = cGear2.Source.CompareTo(cGear3.Source);
			if (num == 0)
			{
				num = cGear2.Manufacturer.CompareTo(cGear3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cGear2.PartNumber, cGear3.PartNumber);
					if (num == 0)
					{
						num = cDataFiles.ComparePartNumbers(cGear2.SerialNumber, cGear3.SerialNumber);
						if (num == 0)
						{
							num = cGear2.Description.CompareTo(cGear3.Description);
						}
					}
				}
			}
			flag = true;
			break;
		case 6:
			num = cGear2.PurchaseDate.CompareTo(cGear3.PurchaseDate);
			if (num == 0)
			{
				num = CompareGear(cGear2, cGear3);
			}
			flag = true;
			break;
		case 7:
			num = cGear2.PurchasePrice.CompareTo(cGear3.PurchasePrice);
			if (num == 0)
			{
				num = cGear2.Manufacturer.CompareTo(cGear3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cGear2.PartNumber, cGear3.PartNumber);
					if (num == 0)
					{
						num = cGear2.Description.CompareTo(cGear3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cGear2.SerialNumber, cGear3.SerialNumber);
							if (num == 0)
							{
								num = cGear2.Source.CompareTo(cGear3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 8:
			num = cGear2.Tax.CompareTo(cGear3.Tax);
			if (num == 0)
			{
				num = cGear2.Manufacturer.CompareTo(cGear3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cGear2.PartNumber, cGear3.PartNumber);
					if (num == 0)
					{
						num = cGear2.Description.CompareTo(cGear3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cGear2.SerialNumber, cGear3.SerialNumber);
							if (num == 0)
							{
								num = cGear2.Source.CompareTo(cGear3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 9:
			num = cGear2.Shipping.CompareTo(cGear3.Shipping);
			if (num == 0)
			{
				num = cGear2.Manufacturer.CompareTo(cGear3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cGear2.PartNumber, cGear3.PartNumber);
					if (num == 0)
					{
						num = cGear2.Description.CompareTo(cGear3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cGear2.SerialNumber, cGear3.SerialNumber);
							if (num == 0)
							{
								num = cGear2.Source.CompareTo(cGear3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 10:
		{
			double result = 0.0;
			if ((Object1 as ListViewItem).Text != "-")
			{
				double.TryParse((Object1 as ListViewItem).SubItems[10].Text, out result);
			}
			double result2 = 0.0;
			if ((Object2 as ListViewItem).Text != "-")
			{
				double.TryParse((Object2 as ListViewItem).SubItems[10].Text, out result2);
			}
			num = result.CompareTo(result2);
			if (num == 0)
			{
				num = cGear2.Manufacturer.CompareTo(cGear3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cGear2.PartNumber, cGear3.PartNumber);
					if (num == 0)
					{
						num = cGear2.Description.CompareTo(cGear3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cGear2.SerialNumber, cGear3.SerialNumber);
							if (num == 0)
							{
								num = cGear2.Source.CompareTo(cGear3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		}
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
