using System;
using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cSuppliesListView : cListView
{
	private cDataFiles m_DataFiles;

	private cSupply.eSupplyTypes m_eSupplyType;

	private cFirearm.eFireArmType m_eFirearmTypeFilter = cFirearm.eFireArmType.None;

	private cManufacturer m_ManufacturerFilter;

	private cCaliber m_CaliberFilter;

	private bool m_fNonZeroFilter;

	private bool m_fMinStockFilter;

	private bool m_fCheckedFilter;

	private string m_strDimensionFormat = "{0:F3}";

	private string m_strBulletWeightFormat = "{0:F1}";

	private string m_strCanWeightFormat = "{0:F0}";

	public cCaliber CaliberFilter
	{
		get
		{
			return m_CaliberFilter;
		}
		set
		{
			m_CaliberFilter = value;
		}
	}

	public bool CheckedFilter
	{
		get
		{
			return m_fCheckedFilter;
		}
		set
		{
			m_fCheckedFilter = value;
		}
	}

	public cFirearm.eFireArmType FirearmTypeFilter
	{
		get
		{
			return m_eFirearmTypeFilter;
		}
		set
		{
			m_eFirearmTypeFilter = value;
		}
	}

	public int HandgunCount
	{
		get
		{
			int num = 0;
			foreach (ListViewItem item in Items)
			{
				cSupply cSupply2 = (cSupply)item.Tag;
				if (cSupply2 != null && cSupply2.FirearmType == cFirearm.eFireArmType.Handgun)
				{
					num++;
				}
			}
			return num;
		}
	}

	public cManufacturer ManufacturerFilter
	{
		get
		{
			return m_ManufacturerFilter;
		}
		set
		{
			m_ManufacturerFilter = value;
		}
	}

	public bool MinStockFilter
	{
		get
		{
			return m_fMinStockFilter;
		}
		set
		{
			m_fMinStockFilter = value;
		}
	}

	public bool NonZeroFilter
	{
		get
		{
			return m_fNonZeroFilter;
		}
		set
		{
			m_fNonZeroFilter = value;
		}
	}

	public int RifleCount
	{
		get
		{
			int num = 0;
			foreach (ListViewItem item in Items)
			{
				cSupply cSupply2 = (cSupply)item.Tag;
				if (cSupply2 != null && cSupply2.FirearmType == cFirearm.eFireArmType.Rifle)
				{
					num++;
				}
			}
			return num;
		}
	}

	public cSupply.eSupplyTypes SupplyType
	{
		get
		{
			return m_eSupplyType;
		}
		set
		{
			Items.Clear();
			m_eSupplyType = value;
			m_DataFiles.Preferences.LastSupplyTypeSelected = m_eSupplyType;
			switch (m_eSupplyType)
			{
			case cSupply.eSupplyTypes.Bullets:
				ListViewType = cPreferences.eApplicationListView.BulletSuppliesListView;
				GridLines = false;
				SortingOrder = m_DataFiles.Preferences.BulletSortOrder;
				SortingColumn = m_DataFiles.Preferences.BulletSortColumn;
				ListViewItemSorter = new cListViewBulletComparer(m_DataFiles, SortingColumn, SortingOrder);
				break;
			case cSupply.eSupplyTypes.Cases:
				ListViewType = cPreferences.eApplicationListView.CaseSuppliesListView;
				GridLines = false;
				SortingOrder = m_DataFiles.Preferences.CaseSortOrder;
				SortingColumn = m_DataFiles.Preferences.CaseSortColumn;
				ListViewItemSorter = new cListViewCaseComparer(m_DataFiles, SortingColumn, SortingOrder);
				break;
			case cSupply.eSupplyTypes.Powder:
				ListViewType = cPreferences.eApplicationListView.PowderSuppliesListView;
				GridLines = false;
				SortingOrder = m_DataFiles.Preferences.PowderSortOrder;
				SortingColumn = m_DataFiles.Preferences.PowderSortColumn;
				ListViewItemSorter = new cListViewPowderComparer(m_DataFiles, SortingColumn, SortingOrder);
				break;
			case cSupply.eSupplyTypes.Primers:
				ListViewType = cPreferences.eApplicationListView.PrimerSuppliesListView;
				GridLines = true;
				SortingOrder = m_DataFiles.Preferences.PrimerSortOrder;
				SortingColumn = m_DataFiles.Preferences.PrimerSortColumn;
				ListViewItemSorter = new cListViewPrimerComparer(m_DataFiles, SortingColumn, SortingOrder);
				break;
			}
		}
	}

	public cSuppliesListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.BulletSuppliesListView)
	{
		m_DataFiles = DataFiles;
		CheckBoxes = true;
		Font = new Font(Font, FontStyle.Bold);
		PopulateGroups();
		SupplyType = m_DataFiles.Preferences.LastSupplyTypeSelected;
		Initialized = true;
	}

	public ListViewItem AddBullet(cBullet Bullet, bool fSelect = false)
	{
		if (m_eSupplyType != cSupply.eSupplyTypes.Bullets)
		{
			return null;
		}
		if (!VerifyBullet(Bullet))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetBulletData(listViewItem, Bullet);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	public ListViewItem AddCase(cCase Case, bool fSelect = false)
	{
		if (m_eSupplyType != cSupply.eSupplyTypes.Cases)
		{
			return null;
		}
		if (!VerifyCase(Case))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetCaseData(listViewItem, Case);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	public ListViewItem AddPowder(cPowder Powder, bool fSelect = false)
	{
		if (m_eSupplyType != cSupply.eSupplyTypes.Powder)
		{
			return null;
		}
		if (!VerifyPowder(Powder))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetPowderData(listViewItem, Powder);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	public ListViewItem AddPrimer(cPrimer Primer, bool fSelect = false)
	{
		if (m_eSupplyType != cSupply.eSupplyTypes.Primers)
		{
			return null;
		}
		if (!VerifyPrimer(Primer))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetPrimerData(listViewItem, Primer);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		switch (m_eSupplyType)
		{
		case cSupply.eSupplyTypes.Bullets:
			if (args.Column == SortingColumn)
			{
				SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
				m_DataFiles.Preferences.BulletSortOrder = SortingOrder;
			}
			else
			{
				SortingColumn = args.Column;
				m_DataFiles.Preferences.BulletSortColumn = args.Column;
				Invalidate(invalidateChildren: true);
			}
			ListViewItemSorter = new cListViewBulletComparer(m_DataFiles, SortingColumn, SortingOrder);
			break;
		case cSupply.eSupplyTypes.Cases:
			if (args.Column == SortingColumn)
			{
				SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
				m_DataFiles.Preferences.CaseSortOrder = SortingOrder;
			}
			else
			{
				SortingColumn = args.Column;
				m_DataFiles.Preferences.CaseSortColumn = args.Column;
				Invalidate(invalidateChildren: true);
			}
			ListViewItemSorter = new cListViewCaseComparer(m_DataFiles, SortingColumn, SortingOrder);
			break;
		case cSupply.eSupplyTypes.Powder:
			if (args.Column == SortingColumn)
			{
				SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
				m_DataFiles.Preferences.PowderSortOrder = SortingOrder;
			}
			else
			{
				SortingColumn = args.Column;
				m_DataFiles.Preferences.PowderSortColumn = args.Column;
				Invalidate(invalidateChildren: true);
			}
			ListViewItemSorter = new cListViewPowderComparer(m_DataFiles, SortingColumn, SortingOrder);
			break;
		case cSupply.eSupplyTypes.Primers:
			if (args.Column == SortingColumn)
			{
				SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
				m_DataFiles.Preferences.PrimerSortOrder = SortingOrder;
			}
			else
			{
				SortingColumn = args.Column;
				m_DataFiles.Preferences.PrimerSortColumn = args.Column;
				Invalidate(invalidateChildren: true);
			}
			ListViewItemSorter = new cListViewPrimerComparer(m_DataFiles, SortingColumn, SortingOrder);
			break;
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
	}

	public override void Populate()
	{
		m_strCanWeightFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.CanWeight);
		m_strDimensionFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.Dimension);
		m_strBulletWeightFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.BulletWeight);
		Populating = true;
		Items.Clear();
		ListViewItem listViewItem = null;
		ListViewItem listViewItem2 = null;
		switch (m_eSupplyType)
		{
		case cSupply.eSupplyTypes.Bullets:
			foreach (cBullet bullet in m_DataFiles.BulletList)
			{
				double num3 = Math.Round(m_DataFiles.SupplyQuantity(bullet), 4);
				double num4 = Math.Round(bullet.MinimumStockLevel, 4);
				if ((bullet.CrossUse || m_eFirearmTypeFilter == cFirearm.eFireArmType.None || bullet.FirearmType == m_eFirearmTypeFilter) && (m_ManufacturerFilter == null || bullet.Manufacturer.CompareTo(m_ManufacturerFilter) == 0) && (m_CaliberFilter == null || (bullet as cBullet).HasCaliber(m_CaliberFilter)) && (!m_fNonZeroFilter || num3 > 0.0) && (!m_fMinStockFilter || num3 < num4))
				{
					listViewItem2 = AddBullet(bullet as cBullet);
					if (listViewItem2 != null && m_DataFiles.Preferences.LastBulletSelected != null && m_DataFiles.Preferences.LastBulletSelected.CompareTo(bullet as cBullet) == 0)
					{
						listViewItem = listViewItem2;
					}
				}
			}
			break;
		case cSupply.eSupplyTypes.Cases:
			foreach (cCase @case in m_DataFiles.CaseList)
			{
				if ((@case.CrossUse || m_eFirearmTypeFilter == cFirearm.eFireArmType.None || @case.FirearmType == m_eFirearmTypeFilter) && (m_ManufacturerFilter == null || @case.Manufacturer.CompareTo(m_ManufacturerFilter) == 0) && (m_CaliberFilter == null || (@case as cCase).Caliber.CompareTo(m_CaliberFilter) == 0) && (!m_fNonZeroFilter || m_DataFiles.SupplyQuantity(@case) > 0.0) && (!m_fMinStockFilter || m_DataFiles.SupplyQuantity(@case) < @case.MinimumStockLevel))
				{
					listViewItem2 = AddCase(@case as cCase);
					if (listViewItem2 != null && m_DataFiles.Preferences.LastCaseSelected != null && m_DataFiles.Preferences.LastCaseSelected.CompareTo(@case as cCase) == 0)
					{
						listViewItem = listViewItem2;
					}
				}
			}
			break;
		case cSupply.eSupplyTypes.Powder:
			foreach (cPowder powder in m_DataFiles.PowderList)
			{
				double num = Math.Round(m_DataFiles.SupplyQuantity(powder), m_DataFiles.Preferences.CanWeightDecimals);
				double num2 = Math.Round(powder.MinimumStockLevel, m_DataFiles.Preferences.CanWeightDecimals);
				if ((powder.CrossUse || m_eFirearmTypeFilter == cFirearm.eFireArmType.None || powder.FirearmType == m_eFirearmTypeFilter) && (m_ManufacturerFilter == null || powder.Manufacturer.CompareTo(m_ManufacturerFilter) == 0) && (!m_fNonZeroFilter || num > 0.0) && (!m_fMinStockFilter || num < num2))
				{
					listViewItem2 = AddPowder(powder as cPowder);
					if (listViewItem2 != null && m_DataFiles.Preferences.LastPowderSelected != null && m_DataFiles.Preferences.LastPowderSelected.CompareTo(powder as cPowder) == 0)
					{
						listViewItem = listViewItem2;
					}
				}
			}
			break;
		case cSupply.eSupplyTypes.Primers:
			foreach (cPrimer primer in m_DataFiles.PrimerList)
			{
				if ((primer.CrossUse || m_eFirearmTypeFilter == cFirearm.eFireArmType.None || primer.FirearmType == m_eFirearmTypeFilter) && (m_ManufacturerFilter == null || primer.Manufacturer.CompareTo(m_ManufacturerFilter) == 0) && (!m_fNonZeroFilter || m_DataFiles.SupplyQuantity(primer) > 0.0) && (!m_fMinStockFilter || m_DataFiles.SupplyQuantity(primer) < primer.MinimumStockLevel))
				{
					listViewItem2 = AddPrimer(primer as cPrimer);
					if (listViewItem2 != null && m_DataFiles.Preferences.LastPrimerSelected != null && m_DataFiles.Preferences.LastPrimerSelected.CompareTo(primer as cPrimer) == 0)
					{
						listViewItem = listViewItem2;
					}
				}
			}
			break;
		}
		if (listViewItem != null)
		{
			Focus();
			listViewItem.Selected = true;
			EnsureVisible(listViewItem.Index);
		}
		else if (Items.Count > 0)
		{
			Items[0].Selected = true;
			EnsureVisible(0);
		}
		Populating = false;
	}

	public void PopulateColumns(bool fPopulate = true)
	{
		Populating = true;
		cListViewColumn[] array = null;
		switch (m_eSupplyType)
		{
		case cSupply.eSupplyTypes.Bullets:
			array = new cListViewColumn[14]
			{
				new cListViewColumn(0, "ManufacturerHeader", "Manufacturer", HorizontalAlignment.Left, 140),
				new cListViewColumn(1, "PartHeader", "Part #", HorizontalAlignment.Left, 90),
				new cListViewColumn(2, "TypeHeader", "Type", HorizontalAlignment.Left, 160),
				new cListViewColumn(3, "CrossHeader", "Cross Use?", HorizontalAlignment.Center, 110),
				new cListViewColumn(4, "DiameterHeader", $"Diameter ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})", HorizontalAlignment.Center, 120),
				new cListViewColumn(5, "WeightHeader", $"Weight ({cDataFiles.MetricString(cDataFiles.eDataType.BulletWeight)})", HorizontalAlignment.Center, 120),
				new cListViewColumn(6, "LengthHeader", $"Length ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})", HorizontalAlignment.Center, 120),
				new cListViewColumn(7, "BCHeader", "B.C.", HorizontalAlignment.Center, 70),
				new cListViewColumn(8, "SDHeader", "S.D.", HorizontalAlignment.Center, 70),
				new cListViewColumn(9, "NumCalibersHeader", "# Calibers", HorizontalAlignment.Center, 100),
				new cListViewColumn(10, "SelfCastHeader", "Self Cast", HorizontalAlignment.Center, 100),
				new cListViewColumn(11, "TopPunchHeader", "Top Punch", HorizontalAlignment.Center, 80),
				new cListViewColumn(12, "QtyHeader", m_DataFiles.Preferences.TrackInventory ? "Qty on Hand" : "Box of", HorizontalAlignment.Center, 80),
				new cListViewColumn(13, "CostHeader", m_DataFiles.Preferences.TrackInventory ? $"Value ({m_DataFiles.Preferences.Currency})" : $"Cost ({m_DataFiles.Preferences.Currency})", HorizontalAlignment.Right, 80)
			};
			base.PopulateColumns(array);
			break;
		case cSupply.eSupplyTypes.Cases:
			array = new cListViewColumn[10]
			{
				new cListViewColumn(0, "ManufacturerHeader", "Manufacturer", HorizontalAlignment.Left, 140),
				new cListViewColumn(1, "PartNumberHeader", "Part Number", HorizontalAlignment.Left, 140),
				new cListViewColumn(2, "CaliberHeader", "Caliber", HorizontalAlignment.Left, 140),
				new cListViewColumn(3, "PrimerHeader", "Primer", HorizontalAlignment.Left, 100),
				new cListViewColumn(4, "HeadStampHeader", "HeadStamp", HorizontalAlignment.Left, 140),
				new cListViewColumn(5, "CrossHeader", "Cross Use?", HorizontalAlignment.Center, 110),
				new cListViewColumn(6, "MatchHeader", "Match", HorizontalAlignment.Left, 70),
				new cListViewColumn(7, "MilitaryHeader", "Military", HorizontalAlignment.Left, 70),
				new cListViewColumn(8, "QtyHeader", m_DataFiles.Preferences.TrackInventory ? "Qty on Hand" : "Box of", HorizontalAlignment.Center, 80),
				new cListViewColumn(9, "CostHeader", m_DataFiles.Preferences.TrackInventory ? $"Value ({m_DataFiles.Preferences.Currency})" : $"Cost ({m_DataFiles.Preferences.Currency})", HorizontalAlignment.Right, 80)
			};
			base.PopulateColumns(array);
			break;
		case cSupply.eSupplyTypes.Powder:
		{
			string text = (m_DataFiles.Preferences.TrackInventory ? "Qty on Hand" : "Can of");
			text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.CanWeight)}s)";
			array = new cListViewColumn[6]
			{
				new cListViewColumn(0, "ManufacturerHeader", "Manufacturer", HorizontalAlignment.Left, 140),
				new cListViewColumn(1, "TypeHeader", "Type", HorizontalAlignment.Left, 120),
				new cListViewColumn(2, "ShapeHeader", "Shape", HorizontalAlignment.Center, 100),
				new cListViewColumn(3, "CrossHeader", "Cross Use?", HorizontalAlignment.Center, 110),
				new cListViewColumn(4, "QtyHeader", text, HorizontalAlignment.Center, 80),
				new cListViewColumn(5, "CostHeader", m_DataFiles.Preferences.TrackInventory ? $"Value ({m_DataFiles.Preferences.Currency})" : $"Cost ({m_DataFiles.Preferences.Currency})", HorizontalAlignment.Right, 80)
			};
			base.PopulateColumns(array);
			break;
		}
		case cSupply.eSupplyTypes.Primers:
			array = new cListViewColumn[10]
			{
				new cListViewColumn(0, "ManufacturerHeader", "Manufacturer", HorizontalAlignment.Left, 140),
				new cListViewColumn(1, "ModelHeader", "Model", HorizontalAlignment.Left, 140),
				new cListViewColumn(2, "SizeHeader", "Size", HorizontalAlignment.Left, 120),
				new cListViewColumn(3, "CrossHeader", "Cross Use?", HorizontalAlignment.Center, 110),
				new cListViewColumn(4, "StandardHeader", "Standard", HorizontalAlignment.Center, 120),
				new cListViewColumn(5, "MagnumHeader", "Magnum", HorizontalAlignment.Center, 120),
				new cListViewColumn(6, "BenchRestHeader", "Bench Rest", HorizontalAlignment.Center, 120),
				new cListViewColumn(7, "MilitaryHeader", "Military", HorizontalAlignment.Center, 120),
				new cListViewColumn(8, "QtyHeader", m_DataFiles.Preferences.TrackInventory ? "Qty on Hand" : "Box of", HorizontalAlignment.Center, 80),
				new cListViewColumn(9, "CostHeader", m_DataFiles.Preferences.TrackInventory ? $"Value ({m_DataFiles.Preferences.Currency})" : $"Cost ({m_DataFiles.Preferences.Currency})", HorizontalAlignment.Right, 80)
			};
			base.PopulateColumns(array);
			break;
		}
		foreach (ColumnHeader column2 in Columns)
		{
			cColumn column = m_DataFiles.Preferences.GetColumn(ListViewType, column2.Text);
			if (column != null)
			{
				if (column.Width != -1)
				{
					column2.Width = column.Width;
				}
				if (column.DisplayIndex != -1)
				{
					column2.DisplayIndex = column.DisplayIndex;
				}
			}
		}
		Populating = false;
		if (fPopulate)
		{
			Populate();
		}
	}

	public void SetBulletData(ListViewItem Item, cBullet Bullet)
	{
		Item.SubItems.Clear();
		Item.Text = Bullet.Manufacturer.DisplayName(m_DataFiles.Preferences.UseShortNames);
		Item.Group = Groups[(int)Bullet.FirearmType];
		Item.Tag = Bullet;
		if (Bullet.Checked)
		{
			Item.Checked = true;
		}
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames && !string.IsNullOrWhiteSpace(Bullet.ShortName) ? Bullet.ShortName : Bullet.PartNumber);
		Item.SubItems.Add(Bullet.Type);
		Item.SubItems.Add(Bullet.CrossUse ? "Y" : "");
		Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(Bullet.Diameter, cDataFiles.eDataType.Dimension)));
		Item.SubItems.Add(string.Format(m_strBulletWeightFormat, cDataFiles.StandardToMetric(Bullet.Weight, cDataFiles.eDataType.BulletWeight)));
		if (Bullet.Length <= 0.0)
		{
			Item.SubItems.Add("-");
		}
		else
		{
			Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(Bullet.Length, cDataFiles.eDataType.Dimension)));
		}
		Item.SubItems.Add($"{Bullet.BallisticCoefficient:F3}");
		Item.SubItems.Add($"{Bullet.SectionalDensity:F3}");
		Item.SubItems.Add($"{((Bullet.BulletCaliberList != null) ? Bullet.BulletCaliberList.Count : 0):N0}");
		Item.SubItems.Add(Bullet.SelfCast ? "Y" : "");
		Item.SubItems.Add(Bullet.SelfCast ? $"{Bullet.TopPunch:G}" : "-");
		double num = m_DataFiles.SupplyQuantity(Bullet);
		double num2 = m_DataFiles.SupplyCost(Bullet);
		if (num == 0.0)
		{
			Item.SubItems.Add("-");
			Item.SubItems.Add("-");
			return;
		}
		Item.SubItems.Add($"{num:G0}");
		if (num2 == 0.0)
		{
			Item.SubItems.Add("-");
		}
		else
		{
			Item.SubItems.Add($"{num2:F2}");
		}
	}

	public void SetCaseData(ListViewItem Item, cCase Case)
	{
		Item.SubItems.Clear();
		cCaliber.CurrentFirearmType = Case.FirearmType;
		if (Case.Manufacturer == null)
		{
			return;
		}
		if (!Case.LargePrimer && !Case.SmallPrimer)
		{
			if (Case.Caliber.LargePrimer && Case.Caliber.SmallPrimer)
			{
				Case.LargePrimer = true;
			}
			else
			{
				Case.LargePrimer = Case.Caliber.LargePrimer;
				Case.SmallPrimer = Case.Caliber.SmallPrimer;
			}
		}
		Item.Text = Case.Manufacturer.DisplayName(m_DataFiles.Preferences.UseShortNames);
		Item.Checked = Case.Checked;
		Item.Tag = Case;
		Item.Group = Groups[(int)Case.FirearmType];
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames && !string.IsNullOrWhiteSpace(Case.ShortName) ? Case.ShortName : Case.PartNumber);
		cCaliber.CurrentFirearmType = Case.Caliber.FirearmType;
		Item.SubItems.Add(Case.Caliber.ToString());
		Item.SubItems.Add(Case.SmallPrimer ? "Small" : "Large");
		Item.SubItems.Add(Case.HeadStamp);
		Item.SubItems.Add(Case.CrossUse ? "Y" : "");
		Item.SubItems.Add(Case.Match ? "Y" : "");
		Item.SubItems.Add(Case.Military ? "Y" : "");
		double num = m_DataFiles.SupplyQuantity(Case);
		double num2 = m_DataFiles.SupplyCost(Case);
		if (num == 0.0)
		{
			Item.SubItems.Add("-");
			Item.SubItems.Add("-");
			return;
		}
		Item.SubItems.Add($"{num:G0}");
		if (num2 == 0.0)
		{
			Item.SubItems.Add("-");
		}
		else
		{
			Item.SubItems.Add($"{num2:F2}");
		}
	}

	public void SetPowderData(ListViewItem Item, cPowder Powder)
	{
		Item.SubItems.Clear();
		Item.Text = Powder.Manufacturer.DisplayName(m_DataFiles.Preferences.UseShortNames);
		Item.Checked = Powder.Checked;
		Item.Group = Groups[(int)Powder.FirearmType];
		Item.Tag = Powder;
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames && !string.IsNullOrWhiteSpace(Powder.ShortName) ? Powder.ShortName : Powder.Model);
		Item.SubItems.Add(cPowder.ShapeString(Powder.Shape));
		Item.SubItems.Add(Powder.CrossUse ? "Y" : "");
		double num = m_DataFiles.SupplyQuantity(Powder);
		num = cDataFiles.StandardToMetric(num / 7000.0, cDataFiles.eDataType.CanWeight);
		num = Math.Round(num, m_DataFiles.Preferences.CanWeightDecimals);
		double num2 = m_DataFiles.SupplyCost(Powder);
		if (num == 0.0)
		{
			Item.SubItems.Add("-");
			Item.SubItems.Add("-");
			return;
		}
		Item.SubItems.Add(string.Format(m_strCanWeightFormat, num));
		if (num2 == 0.0)
		{
			Item.SubItems.Add("-");
		}
		else
		{
			Item.SubItems.Add($"{num2:F2}");
		}
	}

	public void SetPrimerData(ListViewItem Item, cPrimer Primer)
	{
		Item.SubItems.Clear();
		Item.Text = Primer.Manufacturer.DisplayName(m_DataFiles.Preferences.UseShortNames);
		Item.Checked = Primer.Checked;
		Item.Group = Groups[(int)Primer.FirearmType];
		Item.Tag = Primer;
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames && !string.IsNullOrWhiteSpace(Primer.ShortName) ? Primer.ShortName : Primer.Model);
		Item.SubItems.Add(Primer.SizeString);
		Item.SubItems.Add(Primer.CrossUse ? "Y" : "");
		Item.SubItems.Add(Primer.Standard ? "Y" : "");
		Item.SubItems.Add(Primer.Magnum ? "Y" : "");
		Item.SubItems.Add(Primer.BenchRest ? "Y" : "");
		Item.SubItems.Add(Primer.Military ? "Y" : "");
		double num = m_DataFiles.SupplyQuantity(Primer);
		double num2 = m_DataFiles.SupplyCost(Primer);
		if (num == 0.0)
		{
			Item.SubItems.Add("-");
			Item.SubItems.Add("-");
			return;
		}
		Item.SubItems.Add($"{num:G0}");
		if (num2 == 0.0)
		{
			Item.SubItems.Add("-");
		}
		else
		{
			Item.SubItems.Add($"{num2:F2}");
		}
	}

	public ListViewItem UpdateBullet(cBullet Bullet, bool fSelect = false)
	{
		if (m_eSupplyType != cSupply.eSupplyTypes.Bullets)
		{
			return null;
		}
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cBullet).CompareTo(Bullet) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddBullet(Bullet, fSelect);
		}
		SetBulletData(listViewItem, Bullet);
		listViewItem.Selected = fSelect;
		Focus();
		return listViewItem;
	}

	public ListViewItem UpdateCase(cCase Case, bool fSelect = false)
	{
		if (m_eSupplyType != cSupply.eSupplyTypes.Cases)
		{
			return null;
		}
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cCase).CompareTo(Case) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddCase(Case, fSelect);
		}
		SetCaseData(listViewItem, Case);
		listViewItem.Selected = fSelect;
		Focus();
		return listViewItem;
	}

	public ListViewItem UpdatePowder(cPowder Powder, bool fSelect = false)
	{
		if (m_eSupplyType != cSupply.eSupplyTypes.Powder)
		{
			return null;
		}
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cPowder).CompareTo(Powder) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddPowder(Powder, fSelect);
		}
		SetPowderData(listViewItem, Powder);
		listViewItem.Selected = fSelect;
		Focus();
		return listViewItem;
	}

	public ListViewItem UpdatePrimer(cPrimer Primer, bool fSelect = false)
	{
		if (Primer == null)
		{
			return null;
		}
		if (m_eSupplyType != cSupply.eSupplyTypes.Primers)
		{
			return null;
		}
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cPrimer).CompareTo(Primer) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddPrimer(Primer, fSelect);
		}
		SetPrimerData(listViewItem, Primer);
		listViewItem.Selected = fSelect;
		Focus();
		return listViewItem;
	}

	public bool VerifyBullet(cBullet Bullet)
	{
		if (m_DataFiles.Preferences.HideUncheckedSupplies && !Bullet.Checked)
		{
			return false;
		}
		bool result = true;
		if (m_DataFiles.Preferences.HideUncheckedCalibers)
		{
			bool flag = false;
			foreach (cBulletCaliber bulletCaliber in Bullet.BulletCaliberList)
			{
				if (bulletCaliber.Caliber.Checked)
				{
					flag = true;
					break;
				}
			}
			result = flag;
		}
		return result;
	}

	public bool VerifyCase(cCase Case)
	{
		if (m_DataFiles.Preferences.HideUncheckedSupplies && !Case.Checked)
		{
			return false;
		}
		if (m_DataFiles.Preferences.HideUncheckedCalibers && !Case.Caliber.Checked)
		{
			return false;
		}
		return true;
	}

	public bool VerifyPowder(cPowder Powder)
	{
		if (m_DataFiles.Preferences.HideUncheckedSupplies && !Powder.Checked)
		{
			return false;
		}
		return true;
	}

	public bool VerifyPrimer(cPrimer Primer)
	{
		if (m_DataFiles.Preferences.HideUncheckedSupplies && !Primer.Checked)
		{
			return false;
		}
		return true;
	}
}
