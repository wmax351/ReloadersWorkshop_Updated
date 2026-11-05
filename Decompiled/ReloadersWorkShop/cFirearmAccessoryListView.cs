using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cFirearmAccessoryListView : cListView
{
	private cDataFiles m_DataFiles;

	private cFirearm m_Firearm;

	private bool[] m_afFilters = new bool[12];

	private cListViewColumn[] m_arColumns = new cListViewColumn[11]
	{
		new cListViewColumn(0, "ManufacturerHeader", "Manufacturer", HorizontalAlignment.Left, 200),
		new cListViewColumn(1, "PartHeader", "Part Number", HorizontalAlignment.Left, 100),
		new cListViewColumn(2, "SerialHeader", "Serial #", HorizontalAlignment.Left, 100),
		new cListViewColumn(3, "DecriptionHeader", "Description", HorizontalAlignment.Left, 200),
		new cListViewColumn(4, "FirearmHeader", "Firearm", HorizontalAlignment.Left, 200),
		new cListViewColumn(5, "SourceHeader", "Acquired from", HorizontalAlignment.Left, 200),
		new cListViewColumn(6, "DateHeader", "Date", HorizontalAlignment.Center, 80),
		new cListViewColumn(7, "PriceHeader", "Price", HorizontalAlignment.Right, 80),
		new cListViewColumn(8, "TaxHeader", "Tax", HorizontalAlignment.Right, 80),
		new cListViewColumn(9, "ShippingHeader", "Shipping", HorizontalAlignment.Right, 80),
		new cListViewColumn(10, "TotalHeader", "Total", HorizontalAlignment.Right, 80)
	};

	public cFirearm Firearm
	{
		get
		{
			return m_Firearm;
		}
		set
		{
			if (value == null)
			{
				if (m_Firearm != null)
				{
					m_Firearm = value;
					Populate();
				}
			}
			else if (value.CompareTo(m_Firearm) != 0)
			{
				m_Firearm = value;
				Populate();
			}
		}
	}

	public cFirearmAccessoryListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.FirearmAccessoriesListView)
	{
		m_DataFiles = DataFiles;
		SetColumns();
		for (int i = 0; i < 12; i++)
		{
			m_afFilters[i] = true;
		}
		Font = new Font(Font, FontStyle.Bold);
		PopulateGroups();
		SortingOrder = m_DataFiles.Preferences.FirearmSortOrder;
		SortingColumn = m_DataFiles.Preferences.FirearmSortColumn;
		ListViewItemSorter = new cListViewFirearmAccessoryComparer(SortingColumn, SortingOrder);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddFirearmAccessory(cGear Gear, bool fSelect = true)
	{
		if (!VerifyFirearmAccessory(Gear))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetFirearmAccessoryData(listViewItem, Gear);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	public void Filter(cGear.eGearTypes eType, bool fShow = true)
	{
		m_afFilters[(int)eType] = fShow;
		Populate();
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.FirearmSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewFirearmAccessoryComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			Invalidate(invalidateChildren: true);
			ListViewItemSorter = new cListViewFirearmAccessoryComparer(SortingColumn, SortingOrder);
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		m_DataFiles.Preferences.FirearmSortColumn = args.Column;
	}

	public override void Populate()
	{
		Populating = true;
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cGear gear in m_DataFiles.GearList)
		{
			ListViewItem listViewItem2 = AddFirearmAccessory(gear);
			if (listViewItem2 != null && m_DataFiles.Preferences.LastFirearmAccessorySelected != null && m_DataFiles.Preferences.LastFirearmAccessorySelected.CompareTo(gear) == 0)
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
			m_DataFiles.Preferences.LastFirearmAccessorySelected = (cGear)Items[0].Tag;
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		Populating = false;
	}

	protected override void PopulateGroups()
	{
		Groups.Clear();
		ListViewGroup listViewGroup = new ListViewGroup("ScopeGroup", cGear.GearTypeString(cGear.eGearTypes.Scope));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("LaserGroup", cGear.GearTypeString(cGear.eGearTypes.Laser));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("RedDotGroup", cGear.GearTypeString(cGear.eGearTypes.RedDot));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("MagnifierGroup", cGear.GearTypeString(cGear.eGearTypes.Magnifier));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("LightGroup", cGear.GearTypeString(cGear.eGearTypes.Light));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("TriggerGroup", cGear.GearTypeString(cGear.eGearTypes.Trigger));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("FurnitureGroup", cGear.GearTypeString(cGear.eGearTypes.Furniture));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("BipodGroup", cGear.GearTypeString(cGear.eGearTypes.Bipod));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("PartsGroup", cGear.GearTypeString(cGear.eGearTypes.Parts));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("MagazineGroup", cGear.GearTypeString(cGear.eGearTypes.Magazine));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("SuppressorGroup", cGear.GearTypeString(cGear.eGearTypes.Suppressor));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("OtherGroup", cGear.GearTypeString(cGear.eGearTypes.Misc));
		Groups.Add(listViewGroup);
	}

	public void SetColumns()
	{
		m_arColumns[7].Text = $"Price ({m_DataFiles.Preferences.Currency})";
		m_arColumns[8].Text = $"Tax ({m_DataFiles.Preferences.Currency})";
		m_arColumns[9].Text = $"Shipping ({m_DataFiles.Preferences.Currency})";
		m_arColumns[10].Text = $"Total ({m_DataFiles.Preferences.Currency})";
		PopulateColumns(m_arColumns);
	}

	public void SetFirearmAccessoryData(ListViewItem Item, cGear Gear)
	{
		Item.SubItems.Clear();
		Item.Text = Gear.Manufacturer.ToString();
		Item.Group = Groups[(int)Gear.GearType];
		Item.Tag = Gear;
		Item.SubItems.Add($"{Gear.PartNumber}");
		Item.SubItems.Add($"{Gear.SerialNumber}");
		Item.SubItems.Add($"{Gear.Description}");
		Item.SubItems.Add((Gear.Parent != null) ? $"{Gear.Parent.ToString()}" : "");
		Item.SubItems.Add($"{Gear.Source}");
		Item.SubItems.Add((!string.IsNullOrEmpty(Gear.Source)) ? $"{Gear.PurchaseDate.ToShortDateString()}" : "");
		Item.SubItems.Add((!string.IsNullOrEmpty(Gear.Source) && Gear.PurchasePrice > 0.0) ? $"{Gear.PurchasePrice:F2}" : "-");
		Item.SubItems.Add((!string.IsNullOrEmpty(Gear.Source) && Gear.Tax > 0.0) ? $"{Gear.Tax:F2}" : "-");
		Item.SubItems.Add((!string.IsNullOrEmpty(Gear.Source) && Gear.Shipping > 0.0) ? $"{Gear.Shipping:F2}" : "-");
		double num = Gear.PurchasePrice + Gear.Tax + Gear.Shipping;
		Item.SubItems.Add((!string.IsNullOrEmpty(Gear.Source) && num != 0.0) ? $"{num:F2}" : "-");
	}

	public ListViewItem UpdateFirearmAccessory(cGear Gear, bool fSelect = false)
	{
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cGear).CompareTo(Gear) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddFirearmAccessory(Gear, fSelect);
		}
		SetFirearmAccessoryData(listViewItem, Gear);
		if (fSelect)
		{
			listViewItem.Selected = fSelect;
			listViewItem.EnsureVisible();
		}
		return listViewItem;
	}

	public bool VerifyFirearmAccessory(cGear Gear)
	{
		if (!m_afFilters[(int)Gear.GearType])
		{
			return false;
		}
		if (m_Firearm == null)
		{
			return true;
		}
		cFirearm cFirearm2 = (cFirearm)Gear.Parent;
		if (cFirearm2 == null || cFirearm2.CompareTo(m_Firearm) != 0)
		{
			return false;
		}
		return true;
	}
}
