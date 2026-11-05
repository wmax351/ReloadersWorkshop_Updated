using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;
using ReloadersWorkShop.Properties;

namespace ReloadersWorkShop;

public class cLoadDataListView : cListView
{
	private static Color cm_StartColor = Color.DarkGreen;

	private static Color cm_MidColor = Color.Yellow;

	private static Color cm_EndColor = Color.DarkRed;

	private cDataFiles m_DataFiles;

	private cListViewColumn[] m_arColumns = new cListViewColumn[5]
	{
		new cListViewColumn(0, "CaliberHeader", "Caliber", HorizontalAlignment.Left, 200),
		new cListViewColumn(1, "BulletHeader", "Bullet", HorizontalAlignment.Left, 200),
		new cListViewColumn(2, "PowderHeader", "Powder", HorizontalAlignment.Left, 160),
		new cListViewColumn(3, "PrimerHeader", "Primer", HorizontalAlignment.Left, 160),
		new cListViewColumn(4, "CaseHeader", "Case", HorizontalAlignment.Left, 160)
	};

	public int CheckedCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < Items.Count; i++)
			{
				try
				{
					if (Items[i].Checked)
					{
						num++;
					}
				}
				catch
				{
				}
			}
			return num;
		}
	}

	public cLoadDataListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.LoadDataListView)
	{
		m_DataFiles = DataFiles;
		AllowColumnReorder = false;
		CheckBoxes = true;
		Font = new Font(Font, FontStyle.Bold);
		ListViewItemSorter = new cListViewLoadComparer(m_DataFiles.Preferences.LoadDataSortColumn, m_DataFiles.Preferences.LoadDataSortOrder);
		SortingOrder = m_DataFiles.Preferences.LoadDataSortOrder;
		SortingColumn = m_DataFiles.Preferences.LoadDataSortColumn;
		PopulateColumns(m_arColumns);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddLoad(cLoad Load, cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, cPowder Powder, bool fSelect = false)
	{
		if (!VerifyLoad(Load, eFirearmType, Caliber, Bullet, Powder))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetLoadData(listViewItem, Load);
		AddItem(listViewItem, fSelect);
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column > 4)
		{
			Console.Beep(1000, 100);
			return;
		}
		if (args.Column == m_DataFiles.Preferences.LoadDataSortColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.LoadDataSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewLoadComparer(m_DataFiles.Preferences.LoadDataSortColumn, m_DataFiles.Preferences.LoadDataSortOrder);
		}
		else
		{
			SortingColumn = args.Column;
			m_DataFiles.Preferences.LoadDataSortColumn = SortingColumn;
			ListViewItemSorter = new cListViewLoadComparer(SortingColumn, SortingOrder);
		}
		Invalidate(invalidateChildren: true);
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
	}

	protected override void OnDrawSubItem(DrawListViewSubItemEventArgs args)
	{
		if (args.ColumnIndex < 5)
		{
			base.OnDrawSubItem(args);
			return;
		}
		cLoad cLoad2 = (cLoad)args.Item.Tag;
		cCharge cCharge2 = cLoad2.ChargeList[args.ColumnIndex - 5];
		Color color = cm_StartColor;
		Color color2 = cm_EndColor;
		if (args.ColumnIndex == 5)
		{
			if (cLoad2.ChargeList.Count > 1)
			{
				color2 = cm_MidColor;
			}
		}
		else
		{
			color = cm_MidColor;
			if (cLoad2.ChargeList.Count > args.ColumnIndex - 4)
			{
				color2 = cm_MidColor;
			}
		}
		LinearGradientBrush brush = new LinearGradientBrush(args.Bounds, color, color2, LinearGradientMode.Horizontal);
		args.Graphics.FillRectangle(brush, args.Bounds);
		Font font = SystemFonts.DefaultFont;
		SizeF sizeF = args.Graphics.MeasureString(args.SubItem.Text, font, args.Bounds.Width);
		float num = (float)(args.Bounds.Left + args.Bounds.Width / 2) - sizeF.Width / 2f - (float)(cCharge2.Favorite ? (Resources.Favorite.Width / 2) : 0);
		float num2 = (float)(args.Bounds.Top + args.Bounds.Height / 2) - sizeF.Height / 2f;
		if (color == cm_StartColor && color2 == cm_MidColor)
		{
			num = args.Bounds.Left;
		}
		if (color == cm_MidColor && color2 == cm_EndColor)
		{
			num = (float)(args.Bounds.Left + args.Bounds.Width) - sizeF.Width;
			if (cCharge2.Favorite && color2 != cm_EndColor)
			{
				num -= (float)Resources.Favorite.Width;
			}
			if (cCharge2.Reject && color2 != cm_EndColor)
			{
				num -= (float)Resources.Reject.Width;
			}
		}
		Brush brush2 = SystemBrushes.WindowText;
		if (color == cm_StartColor || color2 == cm_EndColor)
		{
			brush2 = SystemBrushes.HighlightText;
		}
		bool flag = false;
		foreach (cBatch batch in m_DataFiles.BatchList)
		{
			if (batch.Load.CompareTo(cLoad2) == 0 && batch.PowderWeight == cCharge2.PowderWeight)
			{
				flag = true;
				break;
			}
		}
		Font font2;
		if (cCharge2.Reject)
		{
			font2 = new Font(SystemFonts.DefaultFont, (FontStyle)(8 | (flag ? 1 : 8)));
		}
		else
		{
			font2 = ((!cCharge2.Favorite) ? new Font(SystemFonts.DefaultFont, flag ? FontStyle.Bold : FontStyle.Regular) : new Font(SystemFonts.DefaultFont, FontStyle.Bold));
		}
		args.Graphics.DrawString(args.SubItem.Text, font2, brush2, num, num2);
		if (cCharge2.Favorite)
		{
			Bitmap favorite = Resources.Favorite;
			favorite.MakeTransparent(Color.White);
			if (color2 == cm_EndColor)
			{
				args.Graphics.DrawImage(favorite, num - (float)favorite.Width, num2, favorite.Width, favorite.Height);
			}
			else
			{
				args.Graphics.DrawImage(favorite, num + sizeF.Width, num2, favorite.Width, favorite.Height);
			}
		}
		if (cCharge2.Reject)
		{
			Bitmap reject = Resources.Reject;
			reject.MakeTransparent(Color.White);
			if (color2 == cm_EndColor)
			{
				args.Graphics.DrawImage(reject, num - (float)reject.Width, num2, reject.Width, reject.Height);
			}
			else
			{
				args.Graphics.DrawImage(reject, num + sizeF.Width, num2, reject.Width, reject.Height);
			}
		}
	}

	public void Populate(cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, cPowder Powder)
	{
		Populating = true;
		Items.Clear();
		while (Columns.Count > 5)
		{
			Columns.RemoveAt(5);
		}
		ListViewItem listViewItem = null;
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			ListViewItem listViewItem2 = AddLoad(load, eFirearmType, Caliber, Bullet, Powder);
			if (listViewItem2 != null && load.CompareTo(m_DataFiles.Preferences.LastLoadSelected) == 0)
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
			m_DataFiles.Preferences.LastLoadSelected = (cLoad)Items[0].Tag;
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		Populating = false;
	}

	public void SetColumns()
	{
		foreach (ColumnHeader column in Columns)
		{
			if (column.Index > 4)
			{
				column.Text = $"Charge {column.Index - 4} ({cDataFiles.MetricString(cDataFiles.eDataType.PowderWeight)})";
			}
		}
	}

	public void SetLoadData(ListViewItem Item, cLoad Load)
	{
		Item.SubItems.Clear();
		Item.Text = Load.Caliber.ToString();
		Item.Tag = Load;
		Item.Checked = Load.Checked;
		Item.SubItems.Add(Load.Bullet.ToWeightString());
		Item.SubItems.Add(Load.Powder.ToString());
		Item.SubItems.Add(Load.Primer.ToShortString());
		Item.SubItems.Add(Load.Case.ToShortString());
		int num = 6;
		foreach (cCharge charge in Load.ChargeList)
		{
			if (Columns.Count < num)
			{
				ColumnHeader columnHeader = Columns.Add($"Charge {num - 5:G} ({cDataFiles.MetricString(cDataFiles.eDataType.PowderWeight)})");
				columnHeader.TextAlign = ((num != 6) ? HorizontalAlignment.Center : HorizontalAlignment.Left);
				columnHeader.Width = 100;
			}
			Item.SubItems.Add(string.Format(charge.ToString()));
			num++;
		}
	}

	public ListViewItem UpdateLoad(cLoad Load, cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, cPowder Powder, bool fSelect = false)
	{
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cLoad).Equals(Load))
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddLoad(Load, eFirearmType, Caliber, Bullet, Powder, fSelect);
		}
		SetLoadData(listViewItem, Load);
		listViewItem.Selected = fSelect;
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
		Focus();
		return listViewItem;
	}

	public bool VerifyLoad(cLoad Load, cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, cPowder Powder)
	{
		if (Load.FirearmType != eFirearmType || (Caliber != null && Load.Caliber.CompareTo(Caliber) != 0) || (Bullet != null && Load.Bullet.CompareTo(Bullet) != 0) || (Powder != null && Load.Powder.CompareTo(Powder) != 0))
		{
			return false;
		}
		if (m_DataFiles.Preferences.HideUncheckedCalibers && !Load.Caliber.Checked)
		{
			return false;
		}
		if (m_DataFiles.Preferences.HideUncheckedSupplies && (!Load.Bullet.Checked || !Load.Powder.Checked || !Load.Primer.Checked || !Load.Case.Checked))
		{
			return false;
		}
		return true;
	}
}
