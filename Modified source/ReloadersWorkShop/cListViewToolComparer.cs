using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewToolComparer : cListViewComparer
{
	public cListViewToolComparer(int nSortColumn, SortOrder SortOrder)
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
		cTool cTool2 = (cTool)(Object1 as ListViewItem).Tag;
		cTool cTool3 = (cTool)(Object2 as ListViewItem).Tag;
		if (cTool2 == null)
		{
			return 0;
		}
		if (cTool3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		switch (SortColumn)
		{
		case 0:
			num = CompareTool(cTool2, cTool3);
			flag = true;
			break;
		case 1:
			num = cDataFiles.ComparePartNumbers(cTool2.PartNumber, cTool3.PartNumber);
			if (num == 0)
			{
				num = cTool2.Manufacturer.CompareTo(cTool3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cTool2.SerialNumber, cTool3.SerialNumber);
				}
			}
			flag = true;
			break;
		case 2:
			num = cDataFiles.ComparePartNumbers(cTool2.SerialNumber, cTool3.SerialNumber);
			if (num == 0)
			{
				num = cTool2.Manufacturer.CompareTo(cTool3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cTool2.PartNumber, cTool3.PartNumber);
				}
			}
			flag = true;
			break;
		case 3:
			num = cTool2.Description.CompareTo(cTool3.Description);
			if (num == 0)
			{
				num = cTool2.Manufacturer.CompareTo(cTool3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cTool2.PartNumber, cTool3.PartNumber);
					if (num == 0)
					{
						num = cDataFiles.ComparePartNumbers(cTool2.SerialNumber, cTool3.SerialNumber);
					}
				}
			}
			flag = true;
			break;
		case 4:
			num = (Object1 as ListViewItem).SubItems[4].Text.CompareTo((Object2 as ListViewItem).SubItems[4].Text);
			if (num == 0)
			{
				CompareTool(cTool2, cTool3);
			}
			flag = true;
			break;
		case 5:
			num = cTool2.Source.CompareTo(cTool3.Source);
			if (num == 0)
			{
				num = cTool2.Manufacturer.CompareTo(cTool3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cTool2.PartNumber, cTool3.PartNumber);
					if (num == 0)
					{
						num = cDataFiles.ComparePartNumbers(cTool2.SerialNumber, cTool3.SerialNumber);
						if (num == 0)
						{
							num = cTool2.Description.CompareTo(cTool3.Description);
						}
					}
				}
			}
			flag = true;
			break;
		case 6:
			num = cTool2.PurchaseDate.CompareTo(cTool3.PurchaseDate);
			if (num == 0)
			{
				num = CompareTool(cTool2, cTool3);
			}
			flag = true;
			break;
		case 7:
			num = cTool2.PurchasePrice.CompareTo(cTool3.PurchasePrice);
			if (num == 0)
			{
				num = cTool2.Manufacturer.CompareTo(cTool3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cTool2.PartNumber, cTool3.PartNumber);
					if (num == 0)
					{
						num = cTool2.Description.CompareTo(cTool3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cTool2.SerialNumber, cTool3.SerialNumber);
							if (num == 0)
							{
								num = cTool2.Source.CompareTo(cTool3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 8:
			num = cTool2.Tax.CompareTo(cTool3.Tax);
			if (num == 0)
			{
				num = cTool2.Manufacturer.CompareTo(cTool3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cTool2.PartNumber, cTool3.PartNumber);
					if (num == 0)
					{
						num = cTool2.Description.CompareTo(cTool3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cTool2.SerialNumber, cTool3.SerialNumber);
							if (num == 0)
							{
								num = cTool2.Source.CompareTo(cTool3.Source);
							}
						}
					}
				}
			}
			flag = true;
			break;
		case 9:
			num = cTool2.Shipping.CompareTo(cTool3.Shipping);
			if (num == 0)
			{
				num = cTool2.Manufacturer.CompareTo(cTool3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cTool2.PartNumber, cTool3.PartNumber);
					if (num == 0)
					{
						num = cTool2.Description.CompareTo(cTool3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cTool2.SerialNumber, cTool3.SerialNumber);
							if (num == 0)
							{
								num = cTool2.Source.CompareTo(cTool3.Source);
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
				num = cTool2.Manufacturer.CompareTo(cTool3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cTool2.PartNumber, cTool3.PartNumber);
					if (num == 0)
					{
						num = cTool2.Description.CompareTo(cTool3.Description);
						if (num == 0)
						{
							num = cDataFiles.ComparePartNumbers(cTool2.SerialNumber, cTool3.SerialNumber);
							if (num == 0)
							{
								num = cTool2.Source.CompareTo(cTool3.Source);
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

	public int CompareTool(cTool Tool1, cTool Tool2)
	{
		int num = Tool1.Manufacturer.CompareTo(Tool2.Manufacturer);
		if (num == 0)
		{
			num = cDataFiles.ComparePartNumbers(Tool1.PartNumber, Tool2.PartNumber);
			if (num == 0)
			{
				num = Tool1.Description.CompareTo(Tool2.Description);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(Tool1.SerialNumber, Tool2.SerialNumber);
				}
			}
		}
		return num;
	}
}
