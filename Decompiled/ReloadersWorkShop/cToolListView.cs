using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cToolListView : cListView
{
	private cDataFiles m_DataFiles;

	private bool[] m_afFilters = new bool[11];

	private cListViewColumn[] m_arColumns = new cListViewColumn[10]
	{
		new cListViewColumn(0, "ManufacturerHeader", "Manufacturer", HorizontalAlignment.Left, 200),
		new cListViewColumn(1, "PartHeader", "Part Number", HorizontalAlignment.Left, 100),
		new cListViewColumn(2, "SerialHeader", "Serial #", HorizontalAlignment.Left, 100),
		new cListViewColumn(3, "DecriptionHeader", "Description", HorizontalAlignment.Left, 200),
		new cListViewColumn(4, "SourceHeader", "Acquired from", HorizontalAlignment.Left, 200),
		new cListViewColumn(5, "DateHeader", "Date", HorizontalAlignment.Center, 80),
		new cListViewColumn(6, "PriceHeader", "Price", HorizontalAlignment.Right, 80),
		new cListViewColumn(7, "TaxHeader", "Tax", HorizontalAlignment.Right, 80),
		new cListViewColumn(8, "ShippingHeader", "Shipping", HorizontalAlignment.Right, 80),
		new cListViewColumn(9, "TotalHeader", "Total", HorizontalAlignment.Right, 80)
	};

	public cToolListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.ToolsListView)
	{
		m_DataFiles = DataFiles;
		SetColumns();
		for (int i = 0; i < 11; i++)
		{
			m_afFilters[i] = true;
		}
		Font = new Font(Font, FontStyle.Bold);
		PopulateGroups();
		SortingOrder = m_DataFiles.Preferences.ToolsSortOrder;
		SortingColumn = m_DataFiles.Preferences.ToolsSortColumn;
		ListViewItemSorter = new cListViewToolComparer(SortingColumn, SortingOrder);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddTool(cTool Tool, bool fSelect = true)
	{
		if (!VerifyTool(Tool))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetToolData(listViewItem, Tool);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	public void Filter(cTool.eToolTypes eType, bool fShow = true)
	{
		m_afFilters[(int)eType] = fShow;
		Populate();
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.ToolsSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewToolComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			Invalidate(invalidateChildren: true);
			ListViewItemSorter = new cListViewToolComparer(SortingColumn, SortingOrder);
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		m_DataFiles.Preferences.ToolsSortColumn = args.Column;
	}

	public override void Populate()
	{
		Populating = true;
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cTool tool in m_DataFiles.ToolList)
		{
			ListViewItem listViewItem2 = AddTool(tool);
			if (listViewItem2 != null && m_DataFiles.Preferences.LastToolSelected != null && m_DataFiles.Preferences.LastToolSelected.CompareTo(tool) == 0)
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
			m_DataFiles.Preferences.LastToolSelected = (cTool)Items[0].Tag;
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
		ListViewGroup listViewGroup = new ListViewGroup("PressGroup", cTool.ToolTypeString(cTool.eToolTypes.Press));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("PressAccessoryGroup", cTool.ToolTypeString(cTool.eToolTypes.PressAccessory));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("DieGroup", cTool.ToolTypeString(cTool.eToolTypes.Die));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("DieAccessoryGroup", cTool.ToolTypeString(cTool.eToolTypes.DieAccessory));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("PowderToolsGroup", cTool.ToolTypeString(cTool.eToolTypes.PowderTool));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("CasePrepGroup", cTool.ToolTypeString(cTool.eToolTypes.CasePrepTool));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("MeasurementGroup", cTool.ToolTypeString(cTool.eToolTypes.MeasurementTool));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("CastingGroup", cTool.ToolTypeString(cTool.eToolTypes.BulletCasting));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("GunsmithingGroup", cTool.ToolTypeString(cTool.eToolTypes.Gunsmithing));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("BookGroup", cTool.ToolTypeString(cTool.eToolTypes.Book));
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("OtherGroup", cTool.ToolTypeString(cTool.eToolTypes.Other));
		Groups.Add(listViewGroup);
	}

	public void SetColumns()
	{
		m_arColumns[6].Text = $"Price ({m_DataFiles.Preferences.Currency})";
		m_arColumns[7].Text = $"Tax ({m_DataFiles.Preferences.Currency})";
		m_arColumns[8].Text = $"Shipping ({m_DataFiles.Preferences.Currency})";
		m_arColumns[9].Text = $"Total ({m_DataFiles.Preferences.Currency})";
		PopulateColumns(m_arColumns);
	}

	public void SetToolData(ListViewItem Item, cTool Tool)
	{
		Item.SubItems.Clear();
		Item.Text = Tool.Manufacturer.ToString();
		Item.Group = Groups[(int)Tool.ToolType];
		Item.Tag = Tool;
		Item.SubItems.Add($"{Tool.PartNumber}");
		Item.SubItems.Add($"{Tool.SerialNumber}");
		Item.SubItems.Add($"{Tool.Description}");
		Item.SubItems.Add($"{Tool.Source}");
		Item.SubItems.Add((!string.IsNullOrEmpty(Tool.Source)) ? $"{Tool.PurchaseDate.ToShortDateString()}" : "");
		Item.SubItems.Add((!string.IsNullOrEmpty(Tool.Source) && Tool.PurchasePrice > 0.0) ? $"{Tool.PurchasePrice:F2}" : "-");
		Item.SubItems.Add((!string.IsNullOrEmpty(Tool.Source) && Tool.Tax > 0.0) ? $"{Tool.Tax:F2}" : "-");
		Item.SubItems.Add((!string.IsNullOrEmpty(Tool.Source) && Tool.Shipping > 0.0) ? $"{Tool.Shipping:F2}" : "-");
		double num = Tool.PurchasePrice + Tool.Tax + Tool.Shipping;
		Item.SubItems.Add((!string.IsNullOrEmpty(Tool.Source) && num != 0.0) ? $"{num:F2}" : "-");
	}

	public ListViewItem UpdateTool(cTool Tool, bool fSelect = false)
	{
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cTool).CompareTo(Tool) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddTool(Tool, fSelect);
		}
		SetToolData(listViewItem, Tool);
		if (fSelect)
		{
			listViewItem.Selected = fSelect;
			listViewItem.EnsureVisible();
		}
		return listViewItem;
	}

	public bool VerifyTool(cTool Tool)
	{
		if (!m_afFilters[(int)Tool.ToolType])
		{
			return false;
		}
		return true;
	}
}
