using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using ReloadersWorkShop.Preferences;
using ReloadersWorkShop.Properties;

namespace ReloadersWorkShop;

public class cListView : ListView
{
	private static Bitmap sm_CheckMarkImage;

	private static Bitmap sm_CheckMarkSelectedImage;

	private static Bitmap sm_SortAscendingImage;

	private static Bitmap sm_SortDescendingImage;

	private cDataFiles m_DataFiles;

	private bool m_fPopulating;

	private bool m_fShowToolTips = true;

	private cPreferences.eApplicationListView m_eListViewType;

	private int m_nSortColumn;

	private SortOrder m_SortOrder = SortOrder.Ascending;

	private string m_strToolTip = "";

	private ToolTip m_ToolTip;

	private bool m_fInitialized;

	private bool m_fCheckFromDoubleClick;

	protected cDataFiles DataFiles => m_DataFiles;

	protected bool Initialized
	{
		get
		{
			return m_fInitialized;
		}
		set
		{
			m_fInitialized = value;
		}
	}

	protected cPreferences.eApplicationListView ListViewType
	{
		get
		{
			return m_eListViewType;
		}
		set
		{
			m_eListViewType = value;
		}
	}

	public bool Populating
	{
		get
		{
			return m_fPopulating;
		}
		protected set
		{
			m_fPopulating = value;
		}
	}

	public int SortingColumn
	{
		get
		{
			return m_nSortColumn;
		}
		set
		{
			m_nSortColumn = value;
		}
	}

	public SortOrder SortingOrder
	{
		get
		{
			return m_SortOrder;
		}
		set
		{
			m_SortOrder = value;
		}
	}

	public bool ShowToolTips
	{
		get
		{
			return m_fShowToolTips;
		}
		set
		{
			m_fShowToolTips = value;
			ToolTip = m_strToolTip;
		}
	}

	public string ToolTip
	{
		get
		{
			return m_strToolTip;
		}
		set
		{
			m_strToolTip = value;
			if (m_fShowToolTips && !string.IsNullOrEmpty(m_strToolTip))
			{
				if (m_ToolTip == null)
				{
					m_ToolTip = new ToolTip();
				}
				m_ToolTip.ShowAlways = true;
				m_ToolTip.RemoveAll();
				m_ToolTip.SetToolTip(this, m_strToolTip);
			}
			else if (m_ToolTip != null)
			{
				m_ToolTip.ShowAlways = false;
				m_ToolTip.RemoveAll();
			}
		}
	}

	public cListView()
	{
	}

	public cListView(cDataFiles DataFiles, cPreferences.eApplicationListView eListViewType)
	{
		m_DataFiles = DataFiles;
		m_eListViewType = eListViewType;
		AllowColumnReorder = true;
		AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
		DoubleBuffered = true;
		HeaderStyle = ColumnHeaderStyle.Clickable;
		HideSelection = false;
		MultiSelect = false;
		OwnerDraw = true;
		SortingColumn = 0;
		SortingOrder = SortOrder.Ascending;
		TabStop = true;
		FullRowSelect = true;
		View = View.Details;
		Visible = true;
		ListViewItemSorter = new cListViewComparer(0, SortOrder.Ascending);
		if (sm_CheckMarkImage == null)
		{
			sm_CheckMarkImage = (Bitmap)Resources.ResourceManager.GetObject("CheckMark");
			sm_CheckMarkImage.MakeTransparent(Color.White);
		}
		if (sm_CheckMarkSelectedImage == null)
		{
			sm_CheckMarkSelectedImage = (Bitmap)Resources.ResourceManager.GetObject("CheckMarkSelected");
			sm_CheckMarkSelectedImage.MakeTransparent(Color.Black);
		}
		if (sm_SortAscendingImage == null)
		{
			sm_SortAscendingImage = (Bitmap)Resources.ResourceManager.GetObject("SortAscending");
			sm_SortAscendingImage.MakeTransparent(Color.White);
		}
		if (sm_SortDescendingImage == null)
		{
			sm_SortDescendingImage = (Bitmap)Resources.ResourceManager.GetObject("SortDescending");
			sm_SortDescendingImage.MakeTransparent(Color.White);
		}
		Font = SystemFonts.DefaultFont;
	}

	public void AddItem(ListViewItem Item, bool fSelect = false)
	{
		try
		{
			Items.Add(Item);
			if (fSelect)
			{
				Item.Selected = true;
				Item.EnsureVisible();
			}
		}
		catch
		{
		}
		Focus();
	}

	private cCaliber GetCaliberFromTag(ListViewItem Item)
	{
		cCaliber cCaliber2 = null;
		if (Item.Tag is cCaliber)
		{
			cCaliber2 = (cCaliber)Item.Tag;
		}
		if (cCaliber2 == null)
		{
			if (Item.Tag is cCase)
			{
				cCaliber2 = (Item.Tag as cCase).Caliber;
			}
			if (cCaliber2 == null)
			{
				if (Item.Tag is cLoad)
				{
					cCaliber2 = (Item.Tag as cLoad).Caliber;
				}
				if (cCaliber2 == null)
				{
					if (Item.Tag is cBatch)
					{
						cCaliber2 = (Item.Tag as cBatch).Load.Caliber;
					}
					if (cCaliber2 == null)
					{
						if (Item.Tag is cFirearm)
						{
							cCaliber2 = (Item.Tag as cFirearm).PrimaryCaliber;
						}
						if (cCaliber2 == null)
						{
							if (Item.Tag is cAmmo)
							{
								cCaliber2 = (Item.Tag as cAmmo).Caliber;
							}
							if (cCaliber2 == null && Item.Tag is cBulletCaliber)
							{
								cCaliber2 = (Item.Tag as cBulletCaliber).Caliber;
							}
						}
					}
				}
			}
		}
		return cCaliber2;
	}

	protected override void OnColumnReordered(ColumnReorderedEventArgs args)
	{
		base.OnColumnReordered(args);
		if (!m_fInitialized || args.NewDisplayIndex == args.OldDisplayIndex)
		{
			return;
		}
		foreach (ColumnHeader column in Columns)
		{
			if (args.NewDisplayIndex > args.OldDisplayIndex)
			{
				if (column.DisplayIndex > args.OldDisplayIndex && column.DisplayIndex > 0)
				{
					m_DataFiles.Preferences.SetColumnIndex(m_eListViewType, column.Text, column.DisplayIndex - 1);
				}
				if (column.DisplayIndex == args.NewDisplayIndex)
				{
					break;
				}
			}
			else
			{
				if (column.DisplayIndex >= args.NewDisplayIndex && column.DisplayIndex < args.OldDisplayIndex && column.DisplayIndex < Columns.Count - 1)
				{
					m_DataFiles.Preferences.SetColumnIndex(m_eListViewType, column.Text, column.DisplayIndex + 1);
				}
				if (column.DisplayIndex == args.OldDisplayIndex)
				{
					break;
				}
			}
		}
		m_DataFiles.Preferences.SetColumnIndex(m_eListViewType, args.Header.Text, args.NewDisplayIndex);
	}

	protected override void OnColumnWidthChanged(ColumnWidthChangedEventArgs args)
	{
		base.OnColumnWidthChanged(args);
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.SetColumnWidth(m_eListViewType, Columns[args.ColumnIndex].Text, Columns[args.ColumnIndex].Width);
		}
	}

	protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs args)
	{
		args.DrawBackground();
		string s = Columns[args.ColumnIndex].Text;
		Font font = new Font(SystemFonts.DefaultFont, FontStyle.Bold);
		SizeF sizeF = args.Graphics.MeasureString(s, font);
		Bitmap bitmap = ((SortingOrder == SortOrder.Ascending) ? sm_SortAscendingImage : sm_SortDescendingImage);
		int num = 0;
		if (args.ColumnIndex == SortingColumn)
		{
			num = bitmap.Width;
		}
		int num2 = args.Bounds.X;
		int num3 = args.Bounds.Height / 2 - font.Height / 2;
		switch (Columns[args.ColumnIndex].TextAlign)
		{
		case HorizontalAlignment.Center:
			num2 += (int)((float)(args.Bounds.Width / 2) - (sizeF.Width + (float)num + 5f) / 2f);
			args.Graphics.DrawString(s, font, Brushes.Black, num2, num3);
			num2 += (int)sizeF.Width + 5;
			break;
		case HorizontalAlignment.Right:
			num2 += args.Bounds.Width - (int)sizeF.Width;
			args.Graphics.DrawString(s, font, Brushes.Black, num2, num3);
			num2 -= 5 + num;
			break;
		case HorizontalAlignment.Left:
			args.Graphics.DrawString(s, font, Brushes.Black, num2, num3);
			num2 += (int)sizeF.Width + 5;
			break;
		}
		if (args.ColumnIndex == SortingColumn)
		{
			args.Graphics.DrawImage(bitmap, num2, num3);
		}
	}

	protected override void OnDrawSubItem(DrawListViewSubItemEventArgs args)
	{
		if (args.Header.Text == "Website")
		{
			Brush brush = Brushes.Blue;
			if (((cManufacturer)args.Item.Tag).WebSiteVisited)
			{
				brush = Brushes.Maroon;
			}
			if (args.Item.Selected)
			{
				if (Focused)
				{
					args.SubItem.BackColor = SystemColors.Highlight;
					brush = Brushes.White;
				}
				else
				{
					args.SubItem.BackColor = SystemColors.ControlLight;
				}
				args.SubItem.ForeColor = SystemColors.HighlightText;
			}
			else
			{
				args.SubItem.BackColor = SystemColors.Window;
				args.SubItem.ForeColor = SystemColors.WindowText;
			}
			args.DrawBackground();
			Font font = new Font(SystemFonts.DefaultFont, FontStyle.Bold | FontStyle.Underline);
			args.Graphics.DrawString(args.SubItem.Text, font, brush, args.Bounds);
			return;
		}
		if (args.Header.Text == "Caliber" || args.Header.Text == "Primary Caliber")
		{
			cCaliber caliberFromTag = GetCaliberFromTag(args.Item);
			if (caliberFromTag != null && caliberFromTag.SAAMIPDFPage > 0)
			{
				Brush brush2 = Brushes.Blue;
				if (args.Item.Selected)
				{
					if (Focused)
					{
						args.SubItem.BackColor = SystemColors.Highlight;
						brush2 = Brushes.White;
					}
					else
					{
						args.SubItem.BackColor = SystemColors.ControlLight;
					}
					args.SubItem.ForeColor = SystemColors.HighlightText;
				}
				else
				{
					args.SubItem.BackColor = SystemColors.Window;
					args.SubItem.ForeColor = Color.Blue;
				}
				args.DrawBackground();
				Font font2 = new Font(SystemFonts.DefaultFont, FontStyle.Bold | FontStyle.Underline);
				SizeF sizeF = args.Graphics.MeasureString(args.SubItem.Text, font2);
				Rectangle bounds = args.Bounds;
				bounds.Y += bounds.Height / 2 - (int)(sizeF.Height / 2f);
				if (args.ColumnIndex == 0 && CheckBoxes)
				{
					CheckBoxRenderer.DrawCheckBox(args.Graphics, new Point(bounds.Left + 4, bounds.Top), args.Bounds, "", font2, focused: false, (!args.Item.Checked) ? CheckBoxState.UncheckedNormal : CheckBoxState.CheckedNormal);
					Size glyphSize = CheckBoxRenderer.GetGlyphSize(args.Graphics, (!args.Item.Checked) ? CheckBoxState.UncheckedNormal : CheckBoxState.CheckedNormal);
					args.Graphics.DrawString(args.SubItem.Text, font2, brush2, args.Bounds.X + glyphSize.Width + 6, args.Bounds.Y);
				}
				else
				{
					args.Graphics.DrawString(args.SubItem.Text, font2, brush2, args.Bounds.X + 4, args.Bounds.Y);
				}
				return;
			}
		}
		if (args.Header.Text == "Part Number" && IsBatchEditorItem(args.Item))
		{
			string text = BatchEditorPartNumber(args.Item);
			text = ((text.Length < 7 || !(text.Substring(0, 6) == "Batch ")) ? "" : text.Substring(6));
			int result = 0;
			int.TryParse(text, out result);
			if (result > 0)
			{
				Brush brush3 = Brushes.Blue;
				if (args.Item.Selected)
				{
					if (Focused)
					{
						args.SubItem.BackColor = SystemColors.Highlight;
						brush3 = Brushes.White;
					}
					else
					{
						args.SubItem.BackColor = SystemColors.ControlLight;
					}
					args.SubItem.ForeColor = SystemColors.HighlightText;
				}
				else
				{
					args.SubItem.BackColor = SystemColors.Window;
					args.SubItem.ForeColor = Color.Blue;
				}
				args.DrawBackground();
				Font font3 = new Font(SystemFonts.DefaultFont, FontStyle.Bold | FontStyle.Underline);
				SizeF sizeF2 = args.Graphics.MeasureString(args.SubItem.Text, font3);
				Rectangle bounds2 = args.Bounds;
				bounds2.Y += bounds2.Height / 2 - (int)(sizeF2.Height / 2f);
				if (args.ColumnIndex == 0 && CheckBoxes)
				{
					CheckBoxRenderer.DrawCheckBox(args.Graphics, new Point(bounds2.Left + 4, bounds2.Top), args.Bounds, "", font3, focused: false, (!args.Item.Checked) ? CheckBoxState.UncheckedNormal : CheckBoxState.CheckedNormal);
					Size glyphSize2 = CheckBoxRenderer.GetGlyphSize(args.Graphics, (!args.Item.Checked) ? CheckBoxState.UncheckedNormal : CheckBoxState.CheckedNormal);
					args.Graphics.DrawString(args.SubItem.Text, font3, brush3, args.Bounds.X + glyphSize2.Width + 6, args.Bounds.Y);
				}
				else
				{
					args.Graphics.DrawString(args.SubItem.Text, font3, brush3, args.Bounds.X + 4, args.Bounds.Y);
				}
				return;
			}
		}
		if (args.SubItem.Text == "Y")
		{
			Bitmap bitmap = null;
			if (args.Item.Selected)
			{
				if (Focused)
				{
					args.SubItem.BackColor = SystemColors.Highlight;
					bitmap = sm_CheckMarkSelectedImage;
				}
				else
				{
					args.SubItem.BackColor = SystemColors.ControlLight;
					bitmap = sm_CheckMarkImage;
				}
				args.SubItem.ForeColor = SystemColors.HighlightText;
			}
			else
			{
				bitmap = sm_CheckMarkImage;
				args.SubItem.ForeColor = SystemColors.WindowText;
				args.SubItem.BackColor = SystemColors.Window;
			}
			args.DrawBackground();
			args.Graphics.DrawImage(bitmap, args.Bounds.Left + args.Bounds.Width / 2 - bitmap.Width / 2, args.Bounds.Top + args.Bounds.Height / 2 - bitmap.Height / 2);
		}
		else
		{
			args.DrawDefault = true;
		}
	}

	protected override void OnGotFocus(EventArgs args)
	{
		if (SelectedItems.Count > 0)
		{
			EnsureVisible(SelectedItems[0].Index);
		}
	}

	protected override void OnItemCheck(ItemCheckEventArgs ice)
	{
		if (m_fCheckFromDoubleClick)
		{
			ice.NewValue = ice.CurrentValue;
			m_fCheckFromDoubleClick = false;
		}
		else
		{
			base.OnItemCheck(ice);
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		m_fCheckFromDoubleClick = false;
		base.OnKeyDown(e);
	}

	protected override void OnMouseClick(MouseEventArgs args)
	{
		int num = args.X;
		int num2 = args.Y;
		ListViewItem itemAt = GetItemAt(num, num2);
		int num3 = 0;
		int num4 = 0;
		bool flag = false;
		if (itemAt != null)
		{
			foreach (ColumnHeader column in Columns)
			{
				if (num >= num4 && num <= num4 + column.Width)
				{
					flag = true;
					break;
				}
				num4 += column.Width;
				num3++;
			}
		}
		if (flag)
		{
			ColumnHeader columnHeader2 = Columns[num3];
			Graphics graphics = Graphics.FromHwnd(Handle);
			SizeF sizeF = graphics.MeasureString(itemAt.SubItems[num3].Text, Font);
			if (columnHeader2.Text == "Website" && itemAt.SubItems[num3].Text.Length > 0 && num - num4 < (int)sizeF.Width)
			{
				try
				{
					Process.Start(itemAt.SubItems[num3].Text);
					WebsiteVisited(itemAt);
				}
				catch
				{
					MessageBox.Show("Invalid Website URL.  Correct the URL and try again.", "Invalid URL", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
			}
			if (columnHeader2.Text == "Part Number" && IsBatchEditorItem(itemAt))
			{
				Size glyphSize = CheckBoxRenderer.GetGlyphSize(graphics, (!itemAt.Checked) ? CheckBoxState.UncheckedNormal : CheckBoxState.CheckedNormal);
				if ((num3 == 0 && CheckBoxes && num > 4 + glyphSize.Width && num - 4 - glyphSize.Width - num4 < (int)sizeF.Width) || (num3 == 0 && !CheckBoxes && num > 4 && num - num4 < (int)sizeF.Width) || (num3 != 0 && num > 4 && num - num4 < (int)sizeF.Width))
				{
					string text = BatchEditorPartNumber(itemAt);
					text = ((text.Length < 7 || !(text.Substring(0, 6) == "Batch ")) ? "" : text.Substring(6));
					int result = 0;
					int.TryParse(text, out result);
					if (result > 0)
					{
						cBatch batchByID = m_DataFiles.GetBatchByID(result);
						if (batchByID != null)
						{
							new cBatchForm(batchByID, m_DataFiles, cFirearm.eFireArmType.None, fViewOnly: true).ShowDialog();
						}
					}
				}
			}
			if (columnHeader2.Text == "Caliber" || columnHeader2.Text == "Primary Caliber")
			{
				cCaliber caliberFromTag = GetCaliberFromTag(itemAt);
				if (caliberFromTag != null && caliberFromTag.SAAMIPDFPage > 0)
				{
					Size glyphSize2 = CheckBoxRenderer.GetGlyphSize(graphics, (!itemAt.Checked) ? CheckBoxState.UncheckedNormal : CheckBoxState.CheckedNormal);
					if ((num3 == 0 && CheckBoxes && num > 4 + glyphSize2.Width && num - 4 - glyphSize2.Width - num4 < (int)sizeF.Width) || (num3 == 0 && !CheckBoxes && num > 4 && num - num4 < (int)sizeF.Width) || (num3 != 0 && num > 4 && num - num4 < (int)sizeF.Width))
					{
						cCaliber.ShowSAAMIPDF(m_DataFiles, caliberFromTag);
					}
				}
			}
		}
		base.OnMouseClick(args);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left && e.Clicks > 1)
		{
			m_fCheckFromDoubleClick = true;
		}
		base.OnMouseDown(e);
	}

	protected override void OnMouseMove(MouseEventArgs args)
	{
		int num = args.X;
		int num2 = args.Y;
		ListViewItem itemAt = GetItemAt(num, num2);
		int num3 = 0;
		int num4 = 0;
		bool flag = false;
		if (itemAt != null)
		{
			foreach (ColumnHeader column in Columns)
			{
				if (num >= num4 && num <= num4 + column.Width)
				{
					flag = true;
					break;
				}
				num4 += column.Width;
				num3++;
			}
		}
		Cursor = Cursors.Default;
		if (flag && num3 < itemAt.SubItems.Count && num3 < Columns.Count)
		{
			ColumnHeader columnHeader2 = Columns[num3];
			Graphics graphics = Graphics.FromHwnd(Handle);
			SizeF sizeF = graphics.MeasureString(itemAt.SubItems[num3].Text, Font);
			if (columnHeader2.Text == "Website" && !string.IsNullOrEmpty(itemAt.SubItems[num3].Text) && num - num4 < (int)sizeF.Width)
			{
				Cursor = Cursors.Hand;
			}
			if (columnHeader2.Text == "Part Number" && IsBatchEditorItem(itemAt))
			{
				Size glyphSize = CheckBoxRenderer.GetGlyphSize(graphics, (!itemAt.Checked) ? CheckBoxState.UncheckedNormal : CheckBoxState.CheckedNormal);
				if ((num3 == 0 && CheckBoxes && num > 4 + glyphSize.Width && num - 4 - glyphSize.Width - num4 < (int)sizeF.Width) || (num3 == 0 && !CheckBoxes && num > 4 && num - num4 < (int)sizeF.Width) || (num3 != 0 && num > 4 && num - num4 < (int)sizeF.Width))
				{
					Cursor = Cursors.Hand;
				}
			}
			if (columnHeader2.Text == "Caliber" || columnHeader2.Text == "Primary Caliber")
			{
				cCaliber caliberFromTag = GetCaliberFromTag(itemAt);
				if (caliberFromTag != null && caliberFromTag.SAAMIPDFPage > 0)
				{
					Size glyphSize2 = CheckBoxRenderer.GetGlyphSize(graphics, (!itemAt.Checked) ? CheckBoxState.UncheckedNormal : CheckBoxState.CheckedNormal);
					if ((num3 == 0 && CheckBoxes && num > 4 + glyphSize2.Width && num - 4 - glyphSize2.Width - num4 < (int)sizeF.Width) || (num3 == 0 && !CheckBoxes && num > 4 && num - num4 < (int)sizeF.Width) || (num3 != 0 && num > 4 && num - num4 < (int)sizeF.Width))
					{
						Cursor = Cursors.Hand;
					}
				}
			}
		}
		base.OnMouseMove(args);
	}

	private static bool IsBatchEditorItem(ListViewItem Item)
	{
		return Item.Tag is cAmmo ammo ? ammo.Manufacturer?.Name == "Batch Editor" : Item.Text == "Batch Editor";
	}

	private static string BatchEditorPartNumber(ListViewItem Item)
	{
		return Item.Tag is cAmmo ammo ? ammo.PartNumber : Item.SubItems[1].Text;
	}

	public virtual void Populate()
	{
	}

	protected virtual void PopulateColumns(cListViewColumn[] arColumns)
	{
		Columns.Clear();
		foreach (cListViewColumn cListViewColumn2 in arColumns)
		{
			ColumnHeader columnHeader = new ColumnHeader();
			columnHeader.Text = cListViewColumn2.Text;
			columnHeader.Name = cListViewColumn2.Name;
			columnHeader.TextAlign = cListViewColumn2.TextAlign;
			int columnWidth = m_DataFiles.Preferences.GetColumnWidth(m_eListViewType, cListViewColumn2.Text);
			columnHeader.Width = ((columnWidth > 0) ? columnWidth : cListViewColumn2.Width);
			Columns.Add(columnHeader);
		}
		foreach (ColumnHeader column in Columns)
		{
			int num = m_DataFiles.Preferences.GetColumnIndex(m_eListViewType, column.Text);
			column.DisplayIndex = ((num >= 0 && num < Columns.Count && num >= 0) ? num : column.DisplayIndex);
		}
	}

	protected virtual void PopulateGroups()
	{
		ListViewGroup listViewGroup = new ListViewGroup("HandgunGroup", "Handgun");
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("RifleGroup", "Rifle");
		Groups.Add(listViewGroup);
		listViewGroup = new ListViewGroup("ShotgunGroup", "Shotgun");
		Groups.Add(listViewGroup);
	}

	protected virtual void WebsiteVisited(ListViewItem Item)
	{
	}
}
