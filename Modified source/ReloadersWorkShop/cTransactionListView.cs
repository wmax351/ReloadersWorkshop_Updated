using System.Drawing;
using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public class cTransactionListView : cListView
{
	private cTransactionList m_TransactionList;

	private cDataFiles m_DataFiles;

	private cSupply m_Supply;

	private cListViewColumn[] m_arColumns = new cListViewColumn[9]
	{
		new cListViewColumn(0, "DateHeader", "Date", HorizontalAlignment.Left, 150),
		new cListViewColumn(1, "TypeHeader", "Type", HorizontalAlignment.Left, 100),
		new cListViewColumn(2, "SourceHeader", "Location/Reason", HorizontalAlignment.Left, 100),
		new cListViewColumn(3, "QuantityHeader", "Quantity", HorizontalAlignment.Center, 80),
		new cListViewColumn(4, "CostHeader", "Cost", HorizontalAlignment.Right, 80),
		new cListViewColumn(5, "TaxHeader", "Tax", HorizontalAlignment.Right, 80),
		new cListViewColumn(6, "ShippingHeader", "Shipping", HorizontalAlignment.Right, 80),
		new cListViewColumn(7, "TotalHeader", "Total", HorizontalAlignment.Right, 80),
		new cListViewColumn(8, "CostEachHeader", "Cost Each", HorizontalAlignment.Right, 80)
	};

	public cTransactionListView(cTransactionList TransactionList, cDataFiles DataFiles, cSupply Supply = null)
		: base(DataFiles, cPreferences.eApplicationListView.TransactionsListView)
	{
		m_TransactionList = TransactionList;
		m_DataFiles = DataFiles;
		m_Supply = Supply;
		DoubleBuffered = true;
		CheckBoxes = true;
		Font = new Font(Font, FontStyle.Bold);
		ListViewItemSorter = new cListViewTransactionComparer(m_DataFiles.Preferences.TransactionSortColumn, m_DataFiles.Preferences.TransactionSortOrder);
		SortingOrder = m_DataFiles.Preferences.TransactionSortOrder;
		SortingColumn = m_DataFiles.Preferences.TransactionSortColumn;
		if (m_Supply != null && m_Supply.SupplyType == cSupply.eSupplyTypes.Powder)
		{
			m_arColumns[3].Text += $" ({cDataFiles.MetricString(cDataFiles.eDataType.CanWeight)}s)";
		}
		m_arColumns[4].Text += $" ({m_DataFiles.Preferences.Currency})";
		m_arColumns[5].Text += $" ({m_DataFiles.Preferences.Currency})";
		m_arColumns[6].Text += $" ({m_DataFiles.Preferences.Currency})";
		m_arColumns[7].Text += $" ({m_DataFiles.Preferences.Currency})";
		m_arColumns[8].Text += $" ({m_DataFiles.Preferences.Currency})";
		PopulateColumns(m_arColumns);
		Populate();
		Initialized = true;
	}

	public ListViewItem AddTransaction(cTransaction Transaction, bool fSelect = false)
	{
		if (!Verify(Transaction))
		{
			return null;
		}
		ListViewItem listViewItem = new ListViewItem();
		SetTransactionData(listViewItem, Transaction);
		AddItem(listViewItem, fSelect);
		if (Transaction.CompareTo(m_DataFiles.Preferences.LastTransactionSelected) == 0)
		{
			listViewItem.Selected = true;
		}
		return listViewItem;
	}

	protected override void OnColumnClick(ColumnClickEventArgs args)
	{
		if (args.Column == SortingColumn)
		{
			SortingOrder = ((SortingOrder != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
			m_DataFiles.Preferences.TransactionSortOrder = SortingOrder;
			ListViewItemSorter = new cListViewTransactionComparer(SortingColumn, SortingOrder);
		}
		else
		{
			SortingColumn = args.Column;
			m_DataFiles.Preferences.TransactionSortColumn = args.Column;
			ListViewItemSorter = new cListViewTransactionComparer(SortingColumn, SortingOrder);
			Invalidate(invalidateChildren: true);
		}
		if (SelectedItems.Count > 0)
		{
			SelectedItems[0].EnsureVisible();
		}
	}

	public override void Populate()
	{
		Populating = true;
		Items.Clear();
		foreach (cTransaction transaction in m_TransactionList)
		{
			AddTransaction(transaction);
		}
		if (Items.Count > 0 && SelectedItems.Count == 0)
		{
			Items[0].Selected = true;
			EnsureVisible(Items[0].Index);
		}
		Focus();
		Populating = false;
	}

	public void SetTransactionData(ListViewItem Item, cTransaction Transaction)
	{
		Item.SubItems.Clear();
		if (Transaction.TransactionType == cTransaction.eTransactionType.SetStockLevel)
		{
			Item.Text = "";
		}
		else
		{
			Item.Text = Transaction.Date.ToShortDateString();
		}
		if (Transaction.Archived)
		{
			Item.Text += " - Archived";
		}
		Item.Checked = Transaction.Checked;
		Item.Tag = Transaction;
		if (Transaction.TransactionType == cTransaction.eTransactionType.SetStockLevel)
		{
			Transaction.Source = "";
		}
		if (Transaction.BatchID != 0)
		{
			Transaction.Source = $"Batch {Transaction.BatchID:G0}";
		}
		Item.SubItems.Add(cTransaction.TransactionDescriptionString(Transaction.TransactionType));
		Item.SubItems.Add(Transaction.Source);
		double num = Transaction.Quantity;
		switch (Transaction.Supply.SupplyType)
		{
		case cSupply.eSupplyTypes.Bullets:
		case cSupply.eSupplyTypes.Cases:
		case cSupply.eSupplyTypes.Primers:
		case cSupply.eSupplyTypes.Ammo:
			Item.SubItems.Add($"{num:N0}");
			break;
		case cSupply.eSupplyTypes.Powder:
			num = cDataFiles.StandardToMetric(num / 7000.0, cDataFiles.eDataType.CanWeight);
			Item.SubItems.Add($"{num:F3}");
			break;
		}
		double num2 = m_DataFiles.SupplyCostEach(Transaction.Supply);
		double num3 = 0.0;
		if (Transaction.BatchID != 0)
		{
			num3 = ((Transaction.Supply.SupplyType != cSupply.eSupplyTypes.Ammo) ? (Transaction.Quantity * num2) : m_DataFiles.BatchCost(Transaction.BatchID));
		}
		else
		{
			num3 = Transaction.Cost;
		}
		Item.SubItems.Add($"{num3:F2}");
		if (Transaction.BatchID == 0 && (Transaction.TransactionType == cTransaction.eTransactionType.Purchase || Transaction.TransactionType == cTransaction.eTransactionType.SetStockLevel))
		{
			Item.SubItems.Add((Transaction.Tax != 0.0) ? $"{Transaction.Tax:F2}" : "-");
			Item.SubItems.Add((Transaction.Shipping != 0.0) ? $"{Transaction.Shipping:F2}" : "-");
		}
		else
		{
			Item.SubItems.Add("-");
			Item.SubItems.Add("-");
		}
		Item.SubItems.Add($"{num3 + Transaction.Tax + Transaction.Shipping:F2}");
		if (Transaction.TransactionType == cTransaction.eTransactionType.Purchase || Transaction.TransactionType == cTransaction.eTransactionType.SetStockLevel)
		{
			if (m_DataFiles.Preferences.IncludeTaxShipping)
			{
				num3 += Transaction.Tax + Transaction.Shipping;
			}
			num2 = 0.0;
			if (num > 0.0)
			{
				num2 = num3 / num;
			}
			Item.SubItems.Add($"{num2:F2}");
		}
		else
		{
			Item.SubItems.Add("-");
		}
	}

	public ListViewItem UpdateTransaction(cTransaction Transaction, bool fSelect = false)
	{
		ListViewItem listViewItem = null;
		foreach (ListViewItem item in Items)
		{
			if ((item.Tag as cTransaction).CompareTo(Transaction) == 0)
			{
				listViewItem = item;
				break;
			}
		}
		if (listViewItem == null)
		{
			return AddTransaction(Transaction, fSelect);
		}
		SetTransactionData(listViewItem, Transaction);
		listViewItem.Selected = fSelect;
		Focus();
		return listViewItem;
	}

	public bool Verify(cTransaction Transaction)
	{
		if (!m_DataFiles.Preferences.ShowBatchTransactions && Transaction.BatchID != 0)
		{
			return false;
		}
		return true;
	}
}
