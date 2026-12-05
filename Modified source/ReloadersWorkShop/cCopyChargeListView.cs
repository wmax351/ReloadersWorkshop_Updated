using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;
using ReloadersWorkShop.Properties;

namespace ReloadersWorkShop;

public class cCopyChargeListView : cListView
{
	private static Color cm_StartColor = Color.DarkGreen;

	private static Color cm_MidColor = Color.Yellow;

	private static Color cm_EndColor = Color.DarkRed;

	private cDataFiles m_DataFiles;

	private cListViewColumn[] m_arColumns = new cListViewColumn[3]
	{
		new cListViewColumn(0, "BulletHeader", "Bullet", HorizontalAlignment.Left, 300),
		new cListViewColumn(1, "PrimerHeader", "Primer", HorizontalAlignment.Left, 160),
		new cListViewColumn(2, "CaseHeader", "Case", HorizontalAlignment.Left, 160)
	};

	public cCopyChargeListView(cDataFiles DataFiles)
		: base(DataFiles, cPreferences.eApplicationListView.LoadDataListView)
	{
		m_DataFiles = DataFiles;
		AllowColumnReorder = false;
		ListViewItemSorter = new cListViewCopyChargeComparer(m_DataFiles.Preferences.CopyChargeSortColumn, m_DataFiles.Preferences.CopyChargeSortOrder);
		PopulateColumns(m_arColumns);
		SortingOrder = m_DataFiles.Preferences.CopyChargeSortOrder;
		SortingColumn = m_DataFiles.Preferences.CopyChargeSortColumn;
		Initialized = true;
	}

	public ListViewItem AddLoad(cLoad Load, bool fSelect = false)
	{
		if (Load.Archived)
		{
			return null;
		}
		if (m_DataFiles.Preferences.HideUncheckedCalibers && !Load.Caliber.Checked)
		{
			return null;
		}
		if (m_DataFiles.Preferences.HideUncheckedSupplies && !Load.Bullet.Checked)
		{
			return null;
		}
		if (m_DataFiles.Preferences.HideUncheckedSupplies && !Load.Primer.Checked)
		{
			return null;
		}
		if (m_DataFiles.Preferences.HideUncheckedSupplies && !Load.Case.Checked)
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem(m_DataFiles.Preferences.UseShortNames ? Load.Bullet.DisplayShortName(Load.Bullet.ToString()) : Load.Bullet.ToString());
		listViewItem.Tag = Load;
		listViewItem.Checked = Load.Checked;
		listViewItem.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Load.Primer.DisplayShortName(Load.Primer.ToShortString()) : Load.Primer.ToShortString());
		listViewItem.SubItems.Add(m_DataFiles.Preferences.UseShortNames ? Load.Case.DisplayShortName(Load.Case.ToShortString()) : Load.Case.ToShortString());
		int num = 4;
		foreach (cCharge charge in Load.ChargeList)
		{
			if (Columns.Count < num)
			{
				ColumnHeader columnHeader = Columns.Add($"Charge {num - 3:G}");
				columnHeader.TextAlign = HorizontalAlignment.Center;
				columnHeader.Width = 100;
			}
			listViewItem.SubItems.Add($"{charge.PowderWeight:F1}");
			num++;
		}
		try
		{
			Items.Add(listViewItem);
			if (fSelect)
			{
				Focus();
				listViewItem.Selected = true;
			}
		}
		catch
		{
		}
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column > 3)
		{
			Console.Beep(1000, 100);
			return;
		}
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.LoadDataSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewCopyChargeComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			m_DataFiles.Preferences.LoadDataSortColumn = args.Column;
			ListViewItemSorter = new cListViewCopyChargeComparer(SortingColumn, SortingOrder);
		}
		Invalidate(invalidateChildren: true);
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
	}

	protected override void OnDrawSubItem(DrawListViewSubItemEventArgs args)
	{
		if (args.ColumnIndex < 3)
		{
			args.DrawDefault = true;
			return;
		}
		cChargeList chargeList = ((cLoad)args.Item.Tag).ChargeList;
		cCharge cCharge2 = chargeList[args.ColumnIndex - 3];
		Color color = cm_StartColor;
		Color color2 = cm_EndColor;
		if (args.ColumnIndex == 3)
		{
			if (chargeList.Count > 1)
			{
				color2 = cm_MidColor;
			}
		}
		else
		{
			color = cm_MidColor;
			if (chargeList.Count > args.ColumnIndex - 2)
			{
				color2 = cm_MidColor;
			}
		}
		LinearGradientBrush brush = new LinearGradientBrush(args.Bounds, color, color2, LinearGradientMode.Horizontal);
		args.Graphics.FillRectangle(brush, args.Bounds);
		SizeF sizeF = args.Graphics.MeasureString(args.SubItem.Text, SystemFonts.DefaultFont, args.Bounds.Width);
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
		Font font;
		if (cCharge2.Reject)
		{
			font = new Font(SystemFonts.DefaultFont, FontStyle.Strikeout);
		}
		else
		{
			font = ((!cCharge2.Favorite) ? new Font(SystemFonts.DefaultFont, FontStyle.Regular) : new Font(SystemFonts.DefaultFont, FontStyle.Bold));
		}
		args.Graphics.DrawString(args.SubItem.Text, font, brush2, num, num2);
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

	public void Populate(cFirearm.eFireArmType eFirearmType, cCaliber Caliber, cBullet Bullet, double dBulletWeight, cPowder Powder, cPrimer Primer, cCase Case)
	{
		Populating = true;
		Items.Clear();
		while (Columns.Count > 3)
		{
			Columns.RemoveAt(3);
		}
		ListViewItem listViewItem = null;
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			if (load.FirearmType == eFirearmType && (Caliber == null || load.Caliber.CompareTo(Caliber) == 0) && (Bullet == null || load.Bullet.CompareTo(Bullet) == 0) && load.Bullet.Weight == dBulletWeight && (Powder == null || load.Powder.CompareTo(Powder) == 0) && (Case == null || load.Case.CompareTo(Case) == 0) && (Primer == null || load.Primer.CompareTo(Primer) == 0))
			{
				ListViewItem listViewItem2 = AddLoad(load);
				if (listViewItem2 != null && load.CompareTo(m_DataFiles.Preferences.LastCopyLoadSelected) == 0)
				{
					listViewItem = listViewItem2;
				}
			}
		}
		if (listViewItem != null)
		{
			listViewItem.Selected = true;
		}
		else if (Items.Count > 0)
		{
			Items[0].Selected = true;
			m_DataFiles.Preferences.LastCopyLoadSelected = (cLoad)Items[0].Tag;
			Items[0].EnsureVisible();
		}
		Populating = false;
	}
}
