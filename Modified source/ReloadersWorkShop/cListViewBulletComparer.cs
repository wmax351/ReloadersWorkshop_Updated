using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewBulletComparer : cListViewComparer
{
	private cDataFiles m_DataFiles;

	public cListViewBulletComparer(cDataFiles DataFiles, int nSortColumn, SortOrder SortOrder)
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
		cBullet cBullet2 = (cBullet)(Object1 as ListViewItem).Tag;
		cBullet cBullet3 = (cBullet)(Object2 as ListViewItem).Tag;
		if (cBullet2 == null)
		{
			if (cBullet3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cBullet3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		switch (SortColumn)
		{
		case 0:
			num = cBullet2.Manufacturer.CompareTo(cBullet3.Manufacturer);
			if (num == 0)
			{
				num = cDataFiles.ComparePartNumbers(cBullet2.PartNumber, cBullet3.PartNumber);
			}
			flag = true;
			break;
		case 1:
			_ = cBullet2.PartNumber;
			_ = cBullet3.PartNumber;
			num = cDataFiles.ComparePartNumbers(cBullet2.PartNumber, cBullet3.PartNumber);
			if (num == 0)
			{
				num = cBullet2.Manufacturer.CompareTo(cBullet3.Manufacturer);
			}
			flag = true;
			break;
		case 4:
		{
			double diameter = cBullet2.Diameter;
			double diameter2 = cBullet3.Diameter;
			num = diameter.CompareTo(diameter2);
			if (num == 0)
			{
				num = cBullet2.Manufacturer.CompareTo(cBullet3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cBullet2.PartNumber, cBullet3.PartNumber);
				}
			}
			flag = true;
			break;
		}
		case 5:
		{
			double weight = cBullet2.Weight;
			double weight2 = cBullet3.Weight;
			num = weight.CompareTo(weight2);
			if (num == 0)
			{
				num = cBullet2.Manufacturer.CompareTo(cBullet3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cBullet2.PartNumber, cBullet3.PartNumber);
				}
			}
			flag = true;
			break;
		}
		case 6:
		{
			double length = cBullet2.Length;
			double length2 = cBullet3.Length;
			num = length.CompareTo(length2);
			if (num == 0)
			{
				num = cBullet2.Manufacturer.CompareTo(cBullet3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cBullet2.PartNumber, cBullet3.PartNumber);
				}
			}
			flag = true;
			break;
		}
		case 7:
		{
			double ballisticCoefficient = cBullet2.BallisticCoefficient;
			double ballisticCoefficient2 = cBullet3.BallisticCoefficient;
			num = ballisticCoefficient.CompareTo(ballisticCoefficient2);
			if (num == 0)
			{
				num = cBullet2.Manufacturer.CompareTo(cBullet3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cBullet2.PartNumber, cBullet3.PartNumber);
				}
			}
			flag = true;
			break;
		}
		case 8:
		{
			double sectionalDensity = cBullet2.SectionalDensity;
			double sectionalDensity2 = cBullet3.SectionalDensity;
			num = sectionalDensity.CompareTo(sectionalDensity2);
			if (num == 0)
			{
				num = cBullet2.Manufacturer.CompareTo(cBullet3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cBullet2.PartNumber, cBullet3.PartNumber);
				}
			}
			flag = true;
			break;
		}
		case 9:
		{
			double num3 = cBullet2.BulletCaliberList.Count;
			double value2 = cBullet3.BulletCaliberList.Count;
			num = num3.CompareTo(value2);
			if (num == 0)
			{
				num = cBullet2.Manufacturer.CompareTo(cBullet3.Manufacturer);
				if (num == 0)
				{
					num = cDataFiles.ComparePartNumbers(cBullet2.PartNumber, cBullet3.PartNumber);
				}
			}
			flag = true;
			break;
		}
		case 11:
		{
			int topPunch = cBullet2.TopPunch;
			int topPunch2 = cBullet3.TopPunch;
			num = topPunch.CompareTo(topPunch2);
			flag = true;
			break;
		}
		case 12:
		{
			double num2 = cBullet2.Quantity;
			double value = cBullet3.Quantity;
			if (m_DataFiles.Preferences.TrackInventory)
			{
				num2 = cBullet2.QuantityOnHand;
				value = cBullet3.QuantityOnHand;
			}
			num = num2.CompareTo(value);
			flag = true;
			break;
		}
		case 13:
		{
			double result = 0.0;
			if ((Object1 as ListViewItem).Text != "-")
			{
				double.TryParse((Object1 as ListViewItem).SubItems[13].Text, out result);
			}
			double result2 = 0.0;
			if ((Object2 as ListViewItem).Text != "-")
			{
				double.TryParse((Object2 as ListViewItem).SubItems[13].Text, out result2);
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
