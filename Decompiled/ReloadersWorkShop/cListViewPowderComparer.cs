using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class cListViewPowderComparer : cListViewComparer
{
	private cDataFiles m_DataFiles;

	public cListViewPowderComparer(cDataFiles DataFiles, int nSortColumn, SortOrder SortOrder)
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
		cPowder cPowder2 = (cPowder)(Object1 as ListViewItem).Tag;
		cPowder cPowder3 = (cPowder)(Object2 as ListViewItem).Tag;
		if (cPowder2 == null)
		{
			if (cPowder3 == null)
			{
				return 0;
			}
			return -1;
		}
		if (cPowder3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		switch (SortColumn)
		{
		case 0:
			num = cPowder2.Manufacturer.CompareTo(cPowder3.Manufacturer);
			if (num == 0)
			{
				string text = cPowder2.Model;
				string text2 = cPowder3.Model;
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
			if (num == 0)
			{
				string text4 = cPowder2.Model;
				string text5 = cPowder3.Model;
				if (text4.Length != text5.Length)
				{
					string text6 = "";
					if (text4.Length < text5.Length)
					{
						while (text4.Length + text6.Length < text5.Length)
						{
							text6 += " ";
						}
						text4 = text6 + text4;
					}
					else
					{
						while (text5.Length + text6.Length < text4.Length)
						{
							text6 += " ";
						}
						text5 = text6 + text5;
					}
				}
				num = text4.CompareTo(text5);
			}
			if (num == 0)
			{
				num = cPowder2.Manufacturer.CompareTo(cPowder3.Manufacturer);
			}
			flag = true;
			break;
		case 4:
		{
			double num2 = cPowder2.Quantity;
			double value = cPowder3.Quantity;
			if (m_DataFiles.Preferences.TrackInventory)
			{
				num2 = cPowder2.QuantityOnHand;
				value = cPowder3.QuantityOnHand;
			}
			num = num2.CompareTo(value);
			flag = true;
			break;
		}
		case 5:
		{
			double result = 0.0;
			if ((Object1 as ListViewItem).Text != "-")
			{
				double.TryParse((Object1 as ListViewItem).SubItems[5].Text, out result);
			}
			double result2 = 0.0;
			if ((Object2 as ListViewItem).Text != "-")
			{
				double.TryParse((Object2 as ListViewItem).SubItems[5].Text, out result2);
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
