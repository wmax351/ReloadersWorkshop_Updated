using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cAmmoListView : cListView
{
	private cDataFiles m_DataFiles;

	private string m_strDimensionFormat = "{0:F3}";

	private string m_strBulletWeightFormat = "{0:F1}";

	private cFirearm.eFireArmType m_eFirearmType = cFirearm.eFireArmType.None;

	private cCaliber m_Caliber;

	private cManufacturer m_Manufacturer;

	private cListViewColumn[] m_arColumns = new cListViewColumn[13]
	{
		new cListViewColumn(0, "ManufacturerHeader", "Manufacturer", HorizontalAlignment.Left, 140),
		new cListViewColumn(1, "PartNumHeader", "Part Number", HorizontalAlignment.Left, 140),
		new cListViewColumn(2, "TypeHeader", "Model/Type", HorizontalAlignment.Left, 160),
		new cListViewColumn(3, "ReloadHeader", "Reloads?", HorizontalAlignment.Center, 100),
		new cListViewColumn(4, "TestDataHeader", "Test Data?", HorizontalAlignment.Center, 100),
		new cListViewColumn(5, "CaliberHeader", "Caliber", HorizontalAlignment.Left, 160),
		new cListViewColumn(6, "BulletWeightHeader", "Bullet Weight", HorizontalAlignment.Center, 115),
		new cListViewColumn(7, "BulletDiameterHeader", "Bullet Diameter", HorizontalAlignment.Center, 115),
		new cListViewColumn(8, "BCHeader", "B.C.", HorizontalAlignment.Center, 80),
		new cListViewColumn(9, "SDHeader", "S.D.", HorizontalAlignment.Center, 80),
		new cListViewColumn(10, "MinStockHeader", "Min Stock Lvl", HorizontalAlignment.Center, 80),
		new cListViewColumn(11, "QuantityHeader", "Box of", HorizontalAlignment.Center, 80),
		new cListViewColumn(12, "CostHeader", "Costs", HorizontalAlignment.Right, 80)
	};

	private cListViewColumn[] m_arShotgunColumns = new cListViewColumn[11]
	{
		new cListViewColumn(0, "ManufacturerHeader", "Manufacturer", HorizontalAlignment.Left, 140),
		new cListViewColumn(1, "PartNumHeader", "Part Number", HorizontalAlignment.Left, 140),
		new cListViewColumn(2, "TypeHeader", "Model/Type", HorizontalAlignment.Left, 160),
		new cListViewColumn(3, "ReloadHeader", "Reloads?", HorizontalAlignment.Center, 100),
		new cListViewColumn(4, "CaliberHeader", "Caliber", HorizontalAlignment.Left, 160),
		new cListViewColumn(5, "ShotWeightHeader", "Shot Weight", HorizontalAlignment.Center, 115),
		new cListViewColumn(6, "ShotSizeHeader", "Shot Size", HorizontalAlignment.Center, 115),
		new cListViewColumn(7, "ShellLengthHeader", "Shell Length", HorizontalAlignment.Center, 115),
		new cListViewColumn(8, "MinStockHeader", "Min Stock Lvl", HorizontalAlignment.Center, 80),
		new cListViewColumn(9, "QuantityHeader", "Box of", HorizontalAlignment.Center, 80),
		new cListViewColumn(10, "CostHeader", "Costs", HorizontalAlignment.Right, 80)
	};

	public cCaliber Caliber
	{
		get
		{
			return m_Caliber;
		}
		set
		{
			m_Caliber = value;
		}
	}

	public cFirearm.eFireArmType FirearmType
	{
		get
		{
			return m_eFirearmType;
		}
		set
		{
			if (m_eFirearmType != value)
			{
				m_eFirearmType = value;
				PopulateColumns();
			}
		}
	}

	public cManufacturer Manufacturer
	{
		get
		{
			return m_Manufacturer;
		}
		set
		{
			m_Manufacturer = value;
		}
	}

	public cAmmoListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.AmmoListView)
	{
		m_DataFiles = DataFiles;
		CheckBoxes = true;
		Font = new Font(Font, FontStyle.Bold);
		PopulateGroups();
		PopulateColumns();
		SortingOrder = m_DataFiles.Preferences.AmmoSortOrder;
		SortingColumn = m_DataFiles.Preferences.AmmoSortColumn;
		ListViewItemSorter = new cListViewAmmoComparer(SortingColumn, SortingOrder);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddAmmo(cAmmo Ammo, bool fSelect = false)
	{
		if (!VerifyAmmo(Ammo))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetAmmoData(listViewItem, Ammo);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.AmmoSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewAmmoComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			Invalidate(invalidateChildren: true);
			ListViewItemSorter = new cListViewAmmoComparer(SortingColumn, SortingOrder);
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		m_DataFiles.Preferences.AmmoSortColumn = args.Column;
	}

	public override void Populate()
	{
		Populating = true;
		PopulateColumns();
		m_strDimensionFormat = m_DataFiles.Preferences.FormatString(cDataFiles.eDataType.Dimension);
		m_strBulletWeightFormat = m_DataFiles.Preferences.FormatString((m_eFirearmType != cFirearm.eFireArmType.Shotgun) ? cDataFiles.eDataType.BulletWeight : cDataFiles.eDataType.ShotWeight);
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
		{
			ListViewItem listViewItem2 = AddAmmo(ammo);
			if (listViewItem2 != null && m_DataFiles.Preferences.LastAmmoSelected != null && m_DataFiles.Preferences.LastAmmoSelected.CompareTo(ammo) == 0)
			{
				listViewItem = listViewItem2;
			}
		}
		if (listViewItem != null)
		{
			listViewItem.Selected = true;
		}
		else if (Items.Count > 0)
		{
			Items[0].Selected = true;
			m_DataFiles.Preferences.LastAmmoSelected = (cAmmo)Items[0].Tag;
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		Populating = false;
	}

	public void PopulateColumns()
	{
		if (m_eFirearmType == cFirearm.eFireArmType.Shotgun)
		{
			PopulateColumns(m_arShotgunColumns);
		}
		else
		{
			PopulateColumns(m_arColumns);
		}
	}

	protected override void PopulateColumns(cListViewColumn[] arColumns)
	{
		base.PopulateColumns(arColumns);
		if (m_eFirearmType == cFirearm.eFireArmType.Shotgun)
		{
			Columns[5].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.ShotWeight)})";
			Columns[7].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
			if (m_DataFiles.Preferences.TrackInventory)
			{
				Columns[9].Text = "Qty on Hand";
				Columns[10].Text = $"Value ({m_DataFiles.Preferences.Currency})";
			}
			else
			{
				Columns[9].Text = "Box of";
				Columns[10].Text = $"Costs ({m_DataFiles.Preferences.Currency})";
			}
		}
		else
		{
			Columns[6].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.BulletWeight)})";
			Columns[7].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.Dimension)})";
			if (m_DataFiles.Preferences.TrackInventory)
			{
				Columns[11].Text = "Qty on Hand";
				Columns[12].Text = $"Value ({m_DataFiles.Preferences.Currency})";
			}
			else
			{
				Columns[11].Text = "Box of";
				Columns[12].Text = $"Costs ({m_DataFiles.Preferences.Currency})";
			}
		}
	}

	public void SetAmmoData(ListViewItem Item, cAmmo Ammo)
	{
		Item.SubItems.Clear();
		Item.Text = ((Ammo.Manufacturer != null) ? Ammo.Manufacturer.DisplayName(m_DataFiles.Preferences.UseShortNames) : "Reloads") + (Ammo.Archived ? " (Archived)" : "");
		Item.Group = Groups[(int)Ammo.FirearmType];
		Item.Tag = Ammo;
		Item.Checked = Ammo.Checked;
		Item.SubItems.Add(m_DataFiles.Preferences.UseShortNames && !string.IsNullOrWhiteSpace(Ammo.ShortName) ? Ammo.ShortName : Ammo.PartNumber);
		Item.SubItems.Add(Ammo.Type);
		Item.SubItems.Add(Ammo.Reload ? "Y" : "");
		if (Ammo.FirearmType != cFirearm.eFireArmType.Shotgun)
		{
			Item.SubItems.Add((Ammo.TestList.Count > 0) ? "Y" : "");
		}
		cCaliber.CurrentFirearmType = Ammo.Caliber.FirearmType;
		Item.SubItems.Add(Ammo.Caliber.ToString());
		Item.SubItems.Add(string.Format(m_strBulletWeightFormat, cDataFiles.StandardToMetric(Ammo.BulletWeight, (m_eFirearmType != cFirearm.eFireArmType.Shotgun) ? cDataFiles.eDataType.BulletWeight : cDataFiles.eDataType.ShotWeight)));
		Item.SubItems.Add(string.Format(m_strDimensionFormat, cDataFiles.StandardToMetric(Ammo.BulletDiameter, cDataFiles.eDataType.Dimension)));
		Item.SubItems.Add((Ammo.BallisticCoefficient > 0.0) ? $"{Ammo.BallisticCoefficient:F3}" : "-");
		if (Ammo.FirearmType != cFirearm.eFireArmType.Shotgun)
		{
			Item.SubItems.Add($"{cBullet.CalculateSectionalDensity(Ammo.BulletDiameter, Ammo.BulletWeight):F3}");
		}
		Item.SubItems.Add((Ammo.MinimumStockLevel != 0.0) ? $"{Ammo.MinimumStockLevel:N0}" : "-");
		double num = 0.0;
		if (m_DataFiles.Preferences.TrackInventory)
		{
			Item.SubItems.Add((Ammo.QuantityOnHand != 0.0) ? $"{Ammo.QuantityOnHand:N0}" : "-");
			num = Ammo.QuantityOnHand * m_DataFiles.SupplyCostEach(Ammo);
		}
		else
		{
			Item.SubItems.Add((Ammo.Quantity != 0.0) ? $"{Ammo.Quantity:N0}" : "-");
			num = Ammo.Cost;
		}
		Item.SubItems.Add((num != 0.0) ? $"{num:F2}" : "-");
	}

	public ListViewItem UpdateAmmo(cAmmo Ammo, cAmmo NewAmmo, bool fSelect = false)
	{
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cAmmo).CompareTo(Ammo) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddAmmo(Ammo, fSelect);
		}
		SetAmmoData(listViewItem, NewAmmo);
		listViewItem.Selected = fSelect;
		Focus();
		return listViewItem;
	}

	public bool VerifyAmmo(cAmmo Ammo)
	{
		if (Ammo.Archived && !m_DataFiles.Preferences.ShowArchivedAmmo)
		{
			return false;
		}
		if (m_eFirearmType != cFirearm.eFireArmType.None && Ammo.FirearmType != m_eFirearmType)
		{
			return false;
		}
		if (m_Caliber != null && m_Caliber.CompareTo(Ammo.Caliber) != 0)
		{
			return false;
		}
		if (m_Manufacturer != null && m_Manufacturer.CompareTo(Ammo.Manufacturer) != 0)
		{
			return false;
		}
		if (Ammo.Reload)
		{
			if (Ammo.BatchID != 0)
			{
				if (!m_DataFiles.Preferences.AmmoMyReloadFilter)
				{
					return false;
				}
			}
			else if (!m_DataFiles.Preferences.AmmoFactoryReloadFilter)
			{
				return false;
			}
		}
		else if (!m_DataFiles.Preferences.AmmoFactoryFilter)
		{
			return false;
		}
		if (m_DataFiles.Preferences.TrackInventory)
		{
			if (!m_DataFiles.Preferences.TrackReloads && Ammo.Reload && Ammo.BatchID != 0)
			{
				return false;
			}
			if (Ammo.QuantityOnHand <= 0.0 && m_DataFiles.Preferences.AmmoNonZeroFilter)
			{
				return false;
			}
			if (Ammo.QuantityOnHand >= Ammo.MinimumStockLevel && m_DataFiles.Preferences.AmmoMinStockFilter)
			{
				return false;
			}
		}
		return true;
	}
}
