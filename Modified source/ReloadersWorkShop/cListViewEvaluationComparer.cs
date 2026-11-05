using System.Windows.Forms;
using CommonLib.Conversions;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

internal class cListViewEvaluationComparer : cListViewComparer
{
	private cDataFiles m_DataFiles;

	public cListViewEvaluationComparer(cDataFiles DataFiles, int nSortColumn, SortOrder SortOrder)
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
		cEvaluationItem cEvaluationItem2 = (cEvaluationItem)(Object1 as ListViewItem).Tag;
		cEvaluationItem cEvaluationItem3 = (cEvaluationItem)(Object2 as ListViewItem).Tag;
		if (cEvaluationItem2 == null)
		{
			return 0;
		}
		if (cEvaluationItem3 == null)
		{
			return 1;
		}
		bool flag = false;
		int num = 0;
		string text = "";
		string text2 = "";
		cBatch cBatch2 = null;
		cBatch cBatch3 = null;
		switch (SortColumn)
		{
		case 0:
			num = cEvaluationItem2.ChargeTest.BatchID.CompareTo(cEvaluationItem3.ChargeTest.BatchID);
			flag = true;
			break;
		case 1:
			num = cEvaluationItem2.Load.Caliber.CompareTo(cEvaluationItem3.Load.Caliber);
			flag = true;
			break;
		case 2:
			num = cEvaluationItem2.Load.Bullet.Manufacturer.CompareTo(cEvaluationItem3.Load.Bullet.Manufacturer);
			if (num == 0)
			{
				text = cEvaluationItem2.Load.Bullet.PartNumber;
				text2 = cEvaluationItem3.Load.Bullet.PartNumber;
				if (text.Length != text2.Length)
				{
					if (text.Length > text2.Length)
					{
						string text6 = "";
						while (text.Length > text2.Length + text6.Length)
						{
							text6 += " ";
						}
						text2 = text6 + text2;
					}
					else
					{
						string text7 = "";
						while (text2.Length > text.Length + text7.Length)
						{
							text7 += " ";
						}
						text = text7 + text;
					}
				}
				num = text.CompareTo(text2);
				if (num == 0)
				{
					num = cEvaluationItem2.Load.Powder.CompareTo(cEvaluationItem3.Load.Powder);
				}
			}
			flag = true;
			break;
		case 3:
			num = cEvaluationItem2.Load.Powder.Manufacturer.CompareTo(cEvaluationItem3.Load.Powder.Manufacturer);
			if (num == 0)
			{
				text = cEvaluationItem2.Load.Powder.Type;
				text2 = cEvaluationItem3.Load.Powder.Type;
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
				if (num == 0)
				{
					num = cEvaluationItem2.Charge.PowderWeight.CompareTo(cEvaluationItem3.Charge.PowderWeight);
				}
			}
			flag = true;
			break;
		case 4:
			num = cEvaluationItem2.Charge.PowderWeight.CompareTo(cEvaluationItem3.Charge.PowderWeight);
			flag = true;
			break;
		case 5:
			num = cEvaluationItem2.Load.Primer.Manufacturer.CompareTo(cEvaluationItem3.Load.Primer.Manufacturer);
			if (num == 0)
			{
				text = cEvaluationItem2.Load.Primer.Model;
				text2 = cEvaluationItem3.Load.Primer.Model;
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
		case 6:
			num = cEvaluationItem2.Load.Case.Manufacturer.CompareTo(cEvaluationItem3.Load.Case.Manufacturer);
			if (num == 0)
			{
				num = cEvaluationItem2.Load.Case.Caliber.CompareTo(cEvaluationItem3.Load.Case.Caliber);
			}
			if (num == 0)
			{
				text = cEvaluationItem2.Load.Case.PartNumber;
				text2 = cEvaluationItem3.Load.Case.PartNumber;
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
		case 7:
		{
			int result = 0;
			int result2 = 0;
			int.TryParse((Object1 as ListViewItem).Text, out result);
			int.TryParse((Object2 as ListViewItem).Text, out result2);
			num = result.CompareTo(result2);
			flag = true;
			break;
		}
		case 8:
			num = cEvaluationItem2.ChargeTest.BestGroup.CompareTo(cEvaluationItem3.ChargeTest.BestGroup);
			flag = true;
			break;
		case 9:
		{
			double bestGroup = cEvaluationItem2.ChargeTest.BestGroup;
			double bestGroup2 = cEvaluationItem3.ChargeTest.BestGroup;
			bestGroup = cDataFiles.MetricToStandard(bestGroup, cDataFiles.eDataType.GroupSize);
			bestGroup2 = cDataFiles.MetricToStandard(bestGroup2, cDataFiles.eDataType.GroupSize);
			double num2 = cEvaluationItem2.ChargeTest.BestGroupRange;
			double num3 = cEvaluationItem3.ChargeTest.BestGroupRange;
			if (cPreferences.StaticPreferences.MetricRanges)
			{
				num2 = cConversions.MetersToYards(num2);
				num3 = cConversions.MetersToYards(num3);
			}
			double num4 = ((num2 > 0.0) ? (bestGroup / (num2 / 100.0 * 1.047)) : 0.0);
			double value = ((num3 > 0.0) ? (bestGroup2 / (num3 / 100.0 * 1.047)) : 0.0);
			num = num4.CompareTo(value);
			flag = true;
			break;
		}
		case 10:
			num = cEvaluationItem2.ChargeTest.BestGroupRange.CompareTo(cEvaluationItem3.ChargeTest.BestGroupRange);
			flag = true;
			break;
		case 11:
			num = cEvaluationItem2.ChargeTest.MuzzleVelocity.CompareTo(cEvaluationItem3.ChargeTest.MuzzleVelocity);
			flag = true;
			break;
		case 12:
			cBatch2 = m_DataFiles.GetBatchByID(cEvaluationItem2.ChargeTest.BatchID);
			cBatch3 = m_DataFiles.GetBatchByID(cEvaluationItem3.ChargeTest.BatchID);
			num = ((cBatch2 != null && cBatch2.BatchTest != null && cBatch2.BatchTest.TestShotList != null && cBatch3 != null && cBatch3.BatchTest != null && cBatch3.BatchTest.TestShotList != null) ? cBatch2.BatchTest.TestShotList.Statistics.MaxDeviation.CompareTo(cBatch3.BatchTest.TestShotList.Statistics.MaxDeviation) : 0);
			flag = true;
			break;
		case 13:
			cBatch2 = m_DataFiles.GetBatchByID(cEvaluationItem2.ChargeTest.BatchID);
			cBatch3 = m_DataFiles.GetBatchByID(cEvaluationItem3.ChargeTest.BatchID);
			num = ((cBatch2 != null && cBatch2.BatchTest != null && cBatch2.BatchTest.TestShotList != null && cBatch3 != null && cBatch3.BatchTest != null && cBatch3.BatchTest.TestShotList != null) ? cBatch2.BatchTest.TestShotList.Statistics.StdDev.CompareTo(cBatch3.BatchTest.TestShotList.Statistics.StdDev) : 0);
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
