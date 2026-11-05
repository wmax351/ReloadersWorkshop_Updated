using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewCaseComparer : cListViewComparer
{
	private cDataFiles m_DataFiles;

	public cListViewCaseComparer(cDataFiles DataFiles, int nSortColumn, SortOrder SortOrder)
		: base(nSortColumn, SortOrder)
	{
		m_DataFiles = DataFiles;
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
		cCase cCase2 = (cCase)(Object1 as ListViewItem).Tag;
		cCase cCase3 = (cCase)(Object2 as ListViewItem).Tag;
		if (cCase2 == null)
		{
			if (cCase3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cCase3 == null)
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
			num = cCase2.Manufacturer.CompareTo(cCase3.Manufacturer);
			if (num == 0)
			{
				text = cCase2.PartNumber;
				text2 = cCase3.PartNumber;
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
			num = cCase2.PartNumber.CompareTo(cCase3.PartNumber);
			if (num == 0)
			{
				num = cCase2.Manufacturer.CompareTo(cCase3.Manufacturer);
			}
			if (num == 0)
			{
				num = cDataFiles.ComparePartNumbers(cCase2.PartNumber, cCase3.PartNumber);
			}
			flag = true;
			break;
		case 2:
			num = cCase2.Caliber.CompareTo(cCase3.Caliber);
			if (num == 0)
			{
				num = cCase2.Manufacturer.CompareTo(cCase3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cCase2.PartNumber, cCase3.PartNumber);
				}
			}
			flag = true;
			break;
		case 6:
			num = cCase2.Match.CompareTo(cCase3.Match);
			if (num == 0)
			{
				num = cCase2.Manufacturer.CompareTo(cCase3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cCase2.PartNumber, cCase3.PartNumber);
				}
			}
			flag = true;
			break;
		case 7:
			num = cCase2.Military.CompareTo(cCase3.Military);
			if (num == 0)
			{
				num = cCase2.Manufacturer.CompareTo(cCase3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cCase2.PartNumber, cCase3.PartNumber);
				}
			}
			flag = true;
			break;
		case 8:
		{
			double num2 = cCase2.Quantity;
			double value = cCase3.Quantity;
			if (m_DataFiles.Preferences.TrackInventory)
			{
				num2 = cCase2.QuantityOnHand;
				value = cCase3.QuantityOnHand;
			}
			num = num2.CompareTo(value);
			flag = true;
			break;
		}
		case 9:
		{
			double result = 0.0;
			if ((Object1 as ListViewItem).Text != "-")
			{
				double.TryParse((Object1 as ListViewItem).SubItems[9].Text, out result);
			}
			double result2 = 0.0;
			if ((Object2 as ListViewItem).Text != "-")
			{
				double.TryParse((Object2 as ListViewItem).SubItems[9].Text, out result2);
			}
			num = result.CompareTo(result2);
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
}
