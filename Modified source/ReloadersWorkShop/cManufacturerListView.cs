using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cManufacturerListView : cListView
{
	private cDataFiles m_DataFiles;

	private cListViewColumn[] m_arColumns = new cListViewColumn[25]
	{
		new cListViewColumn(0, "NameHeader", "Name", HorizontalAlignment.Left, 140),
		new cListViewColumn(1, "WebsiteHeader", "Website", HorizontalAlignment.Left, 160),
		new cListViewColumn(2, "HeadStampHeader", "Headstamp", HorizontalAlignment.Left, 100),
		new cListViewColumn(3, "AmmoHeader", "Ammo", HorizontalAlignment.Center, 70),
		new cListViewColumn(4, "BulletsHeader", "Bullets", HorizontalAlignment.Center, 70),
		new cListViewColumn(5, "PowderHeader", "Powder", HorizontalAlignment.Center, 70),
		new cListViewColumn(6, "PrimersHeader", "Primers", HorizontalAlignment.Center, 70),
		new cListViewColumn(7, "CasesHeader", "Cases", HorizontalAlignment.Center, 70),
		new cListViewColumn(8, "BulletMoldsHeader", "Bullet Molds", HorizontalAlignment.Center, 70),
		new cListViewColumn(9, "HandgunsHeader", "Handguns", HorizontalAlignment.Center, 70),
		new cListViewColumn(10, "RiflesHeader", "Rifles", HorizontalAlignment.Center, 70),
		new cListViewColumn(11, "ShotgunsHeader", "Shotguns", HorizontalAlignment.Center, 70),
		new cListViewColumn(12, "ToolsHeader", "Tools & Equipment", HorizontalAlignment.Center, 120),
		new cListViewColumn(13, "ScopesHeader", "Scopes", HorizontalAlignment.Center, 70),
		new cListViewColumn(14, "LasersHeader", "Lasers", HorizontalAlignment.Center, 70),
		new cListViewColumn(15, "RedDotsHeader", "Red Dots", HorizontalAlignment.Center, 70),
		new cListViewColumn(16, "MagnifiersHeader", "Magnifiers", HorizontalAlignment.Center, 70),
		new cListViewColumn(17, "LightsHeader", "Lights", HorizontalAlignment.Center, 70),
		new cListViewColumn(18, "MagazinesHeader", "Magazines", HorizontalAlignment.Center, 70),
		new cListViewColumn(19, "TriggersHeader", "Triggers", HorizontalAlignment.Center, 70),
		new cListViewColumn(20, "SuppressorsHeader", "Suppressors", HorizontalAlignment.Center, 70),
		new cListViewColumn(21, "FurnitureHeader", "Furniture", HorizontalAlignment.Center, 70),
		new cListViewColumn(22, "BipodsHeader", "Bipods", HorizontalAlignment.Center, 70),
		new cListViewColumn(23, "PartsHeader", "Firearm Parts", HorizontalAlignment.Center, 70),
		new cListViewColumn(24, "OtherHeader", "Other", HorizontalAlignment.Center, 70)
	};

	public cManufacturerListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.ManufacturersListView)
	{
		m_DataFiles = DataFiles;
		GridLines = true;
		Font = new Font(Font, FontStyle.Bold);
		PopulateColumns(m_arColumns);
		SortingOrder = m_DataFiles.Preferences.ManufacturerSortOrder;
		SortingColumn = m_DataFiles.Preferences.ManufacturerSortColumn;
		ListViewItemSorter = new cListViewManufacturerComparer(SortingColumn, SortingOrder);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddManufacturer(cManufacturer Manufacturer, bool fSelect = false)
	{
		if (!VerifyManufacturer(Manufacturer))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetManufacturerData(listViewItem, Manufacturer);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.ManufacturerSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewManufacturerComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			Invalidate(invalidateChildren: true);
			ListViewItemSorter = new cListViewManufacturerComparer(SortingColumn, SortingOrder);
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		m_DataFiles.Preferences.ManufacturerSortColumn = args.Column;
	}

	public override void Populate()
	{
		Populating = true;
		Items.Clear();
		ListViewItem listViewItem = null;
		foreach (cManufacturer manufacturer in DataFiles.ManufacturerList)
		{
			if (!(manufacturer.Name == "Batch Editor"))
			{
				ListViewItem listViewItem2 = AddManufacturer(manufacturer);
				if (DataFiles.Preferences.LastManufacturerSelected != null && DataFiles.Preferences.LastManufacturerSelected.CompareTo(manufacturer) == 0)
				{
					listViewItem = listViewItem2;
				}
			}
		}
		if (listViewItem != null)
		{
			Focus();
			listViewItem.Selected = true;
			listViewItem.EnsureVisible();
		}
		Populating = false;
	}

	public void SetManufacturerData(ListViewItem Item, cManufacturer Manufacturer)
	{
		Item.SubItems.Clear();
		Item.Text = Manufacturer.DisplayName(DataFiles.Preferences.UseShortNames);
		Item.Tag = Manufacturer;
		Item.SubItems.Add(Manufacturer.Website);
		Item.SubItems.Add(Manufacturer.Cases ? Manufacturer.HeadStamp : "-");
		Item.SubItems.Add(Manufacturer.Ammo ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Bullets ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Powder ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Primers ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Cases ? "Y" : "");
		Item.SubItems.Add(Manufacturer.BulletMolds ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Handguns ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Rifles ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Shotguns ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Tools ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Scopes ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Lasers ? "Y" : "");
		Item.SubItems.Add(Manufacturer.RedDots ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Magnifiers ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Lights ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Magazines ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Triggers ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Suppressors ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Furniture ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Bipods ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Parts ? "Y" : "");
		Item.SubItems.Add(Manufacturer.Misc ? "Y" : "");
	}

	public ListViewItem UpdateManufacturer(cManufacturer OldManufacturer, cManufacturer Manufacturer, bool fSelect = false)
	{
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cManufacturer).CompareTo(OldManufacturer) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddManufacturer(Manufacturer, fSelect);
		}
		SetManufacturerData(listViewItem, Manufacturer);
		listViewItem.Selected = fSelect;
		Focus();
		return listViewItem;
	}

	public bool VerifyManufacturer(cManufacturer Manufacturer)
	{
		return true;
	}

	protected override void WebsiteVisited(ListViewItem Item)
	{
		if (Item.Tag is cManufacturer)
		{
			(Item.Tag as cManufacturer).WebSiteVisited = true;
		}
	}
}
