using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cEvaluationListView : cListView
{
	private cDataFiles m_DataFiles;

	private cLoadList m_LoadList;

	private bool m_fFactoryTest;

	private bool m_fAmmo;

	private cCaliber m_Caliber;

	private cBullet m_Bullet;

	private cPowder m_Powder;

	private cPrimer m_Primer;

	private cCase m_Case;

	private cListViewColumn[] m_arColumns = new cListViewColumn[14]
	{
		new cListViewColumn(0, "SourceHeader", "Source", HorizontalAlignment.Left, 100),
		new cListViewColumn(1, "CaliberHeader", "Caliber", HorizontalAlignment.Left, 120),
		new cListViewColumn(2, "BulletHeader", "Bullet", HorizontalAlignment.Left, 200),
		new cListViewColumn(3, "PowderHeader", "Powder", HorizontalAlignment.Left, 160),
		new cListViewColumn(4, "ChargeHeader", "Charge", HorizontalAlignment.Center, 80),
		new cListViewColumn(5, "PrimerHeader", "Primer", HorizontalAlignment.Left, 160),
		new cListViewColumn(6, "CaseHeader", "Case", HorizontalAlignment.Left, 160),
		new cListViewColumn(7, "NumRoundsHeader", "Num Rounds", HorizontalAlignment.Center, 80),
		new cListViewColumn(8, "BestGroupHeader", "Best Group", HorizontalAlignment.Center, 80),
		new cListViewColumn(9, "MOAHeader", "MOA", HorizontalAlignment.Center, 80),
		new cListViewColumn(10, "RangeHeader", "Range", HorizontalAlignment.Center, 80),
		new cListViewColumn(11, "VelocityHeader", "Muzzle Velociy", HorizontalAlignment.Center, 80),
		new cListViewColumn(12, "DeviationHeader", "Max Deviation", HorizontalAlignment.Center, 100),
		new cListViewColumn(13, "StdDeviationHeader", "Std Deviation", HorizontalAlignment.Center, 100)
	};

	public cBullet Bullet
	{
		get
		{
			return m_Bullet;
		}
		set
		{
			m_Bullet = value;
			Populate();
		}
	}

	public cCaliber Caliber
	{
		get
		{
			return m_Caliber;
		}
		set
		{
			m_Caliber = value;
			Populate();
		}
	}

	public cCase Case
	{
		get
		{
			return m_Case;
		}
		set
		{
			m_Case = value;
			Populate();
		}
	}

	public bool FactoryTest
	{
		get
		{
			return m_fFactoryTest;
		}
		set
		{
			m_fFactoryTest = value;
			Populate();
		}
	}

	public cPowder Powder
	{
		get
		{
			return m_Powder;
		}
		set
		{
			m_Powder = value;
			Populate();
		}
	}

	public cPrimer Primer
	{
		get
		{
			return m_Primer;
		}
		set
		{
			m_Primer = value;
			Populate();
		}
	}

	public cEvaluationListView(cDataFiles DataFiles, cLoadList LoadList, bool fFactoryTest = false, bool fAmmo = false)
		: base(DataFiles, cPreferences.eApplicationListView.LoadDataListView)
	{
		m_DataFiles = DataFiles;
		m_LoadList = LoadList;
		m_fFactoryTest = fFactoryTest;
		m_fAmmo = fAmmo;
		AllowColumnReorder = false;
		CheckBoxes = false;
		ListViewItemSorter = new cListViewEvaluationComparer(m_DataFiles, m_DataFiles.Preferences.EvaluationSortColumn, m_DataFiles.Preferences.EvaluationSortOrder);
		PopulateColumns(m_arColumns);
		SortingOrder = m_DataFiles.Preferences.EvaluationSortOrder;
		SortingColumn = m_DataFiles.Preferences.EvaluationSortColumn;
		Populate();
		Initialized = true;
	}

	public void AddLoad(cLoad Load)
	{
		if (VerifyLoad(Load))
		{
			SetLoadData(Load);
		}
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == m_DataFiles.Preferences.EvaluationSortColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.EvaluationSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewEvaluationComparer(m_DataFiles, m_DataFiles.Preferences.EvaluationSortColumn, m_DataFiles.Preferences.EvaluationSortOrder);
		}
		else
		{
			SortingColumn = args.Column;
			m_DataFiles.Preferences.EvaluationSortColumn = SortingColumn;
			ListViewItemSorter = new cListViewEvaluationComparer(m_DataFiles, SortingColumn, SortingOrder);
		}
		Invalidate(invalidateChildren: true);
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
	}

	public override void Populate()
	{
		Populating = true;
		Items.Clear();
		foreach (cLoad load in m_LoadList)
		{
			AddLoad(load);
		}
		Populating = false;
	}

	public void SetLoadData(cLoad Load)
	{
		string format = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.PowderWeight);
		string format2 = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.GroupSize);
		foreach (cCharge charge in Load.ChargeList)
		{
			foreach (cChargeTest test in charge.TestList)
			{
				if (test.BatchID == 0 && !m_fFactoryTest)
				{
					continue;
				}
				ListViewItem listViewItem = new ListViewItem();
				listViewItem.Text = ((test.BatchID != 0) ? $"Batch #{test.BatchID:G0}" : test.Source);
				listViewItem.Tag = new cEvaluationItem(Load, charge, test);
				listViewItem.SubItems.Add(Load.Caliber.ToString());
				listViewItem.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Load.Bullet.DisplayShortName(Load.Bullet.ToString()) : Load.Bullet.ToString());
				listViewItem.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Load.Powder.DisplayShortName(Load.Powder.ToString()) : Load.Powder.ToString());
				listViewItem.SubItems.Add(string.Format(format, cDataFiles.StandardToMetric(charge.PowderWeight, cDataFiles.eDataType.PowderWeight)));
				listViewItem.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Load.Primer.DisplayShortName(Load.Primer.ToShortString()) : Load.Primer.ToShortString());
				listViewItem.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Load.Case.DisplayShortName(Load.Case.ToShortString()) : Load.Case.ToShortString());
				cBatch cBatch2 = null;
				if (test.BatchID != 0)
				{
					cBatch2 = m_DataFiles.GetBatchByID(test.BatchID);
				}
				if (cBatch2 == null || cBatch2.BatchTest == null)
				{
					listViewItem.SubItems.Add("-");
				}
				else
				{
					listViewItem.SubItems.Add($"{cBatch2.BatchTest.NumRounds:G0}");
				}
				if (test.BestGroup == 0.0)
				{
					listViewItem.SubItems.Add("-");
				}
				else
				{
					listViewItem.SubItems.Add(string.Format(format2, cDataFiles.StandardToMetric(test.BestGroup, cDataFiles.eDataType.GroupSize)));
				}
				if (test.BestGroupRange == 0.0)
				{
					listViewItem.SubItems.Add("-");
					listViewItem.SubItems.Add("-");
				}
				else
				{
					listViewItem.SubItems.Add($"{test.BestGroup / (test.BestGroupRange / 100.0 * 1.047):F3}");
					listViewItem.SubItems.Add($"{cDataFiles.StandardToMetric(test.BestGroupRange, cDataFiles.eDataType.Range):N0}");
				}
				if (test.MuzzleVelocity == 0)
				{
					listViewItem.SubItems.Add("-");
				}
				else
				{
					listViewItem.SubItems.Add($"{cDataFiles.StandardToMetric(test.MuzzleVelocity, cDataFiles.eDataType.Velocity):N0}");
				}
				if (cBatch2 == null || cBatch2.BatchTest == null || cBatch2.BatchTest.TestShotList == null)
				{
					listViewItem.SubItems.Add("-");
					listViewItem.SubItems.Add("-");
				}
				else
				{
					cTestStatistics cTestStatistics2 = new cTestStatistics(cBatch2.BatchTest.TestShotList);
					if (cTestStatistics2.MaxDeviation == 0)
					{
						listViewItem.SubItems.Add("-");
					}
					else
					{
						listViewItem.SubItems.Add($"{cDataFiles.StandardToMetric(cTestStatistics2.MaxDeviation, cDataFiles.eDataType.Velocity):N0}");
					}
					if (cTestStatistics2.StdDev == 0.0)
					{
						listViewItem.SubItems.Add("-");
					}
					else
					{
						listViewItem.SubItems.Add($"{cDataFiles.StandardToMetric(cTestStatistics2.StdDev, cDataFiles.eDataType.Velocity):F2}");
					}
				}
				AddItem(listViewItem);
			}
		}
	}

	public bool VerifyLoad(cLoad Load)
	{
		if (m_Caliber != null && Load.Caliber.CompareTo(m_Caliber) != 0)
		{
			return false;
		}
		if (m_Bullet != null && Load.Bullet.CompareTo(m_Bullet) != 0)
		{
			return false;
		}
		if (m_Powder != null && Load.Powder.CompareTo(m_Powder) != 0)
		{
			return false;
		}
		if (m_Primer != null && Load.Primer.CompareTo(m_Primer) != 0)
		{
			return false;
		}
		if (m_Case != null && Load.Case.CompareTo(m_Case) != 0)
		{
			return false;
		}
		return true;
	}
}
