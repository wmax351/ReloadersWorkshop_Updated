namespace ReloadersWorkShop;

public class cCostAnalysisSupplyTotals
{
	private int m_nNumTransactions;

	private int m_nNumPurchases;

	private double m_dPurchaseQty;

	private double m_dPurchaseTotal;

	private int m_nNumInitialStock;

	private double m_dInitialStockQty;

	private double m_dInitialStockTotal;

	private int m_nNumAdjustments;

	private double m_dAdjustmentQty;

	private double m_dAdjustmentTotal;

	private int m_nNumFired;

	private double m_dFiredQty;

	private double m_dFiredTotal;

	private int m_nNumUsed;

	private double m_dUsedQty;

	private double m_dUsedTotal;

	private double m_dInStockQty;

	private double m_dInStockTotal;

	public double AdjustmentsQty
	{
		get
		{
			return m_dAdjustmentQty;
		}
		set
		{
			m_dAdjustmentQty = value;
		}
	}

	public double AdjustmentsTotal
	{
		get
		{
			return m_dAdjustmentTotal;
		}
		set
		{
			m_dAdjustmentTotal = value;
		}
	}

	public double FiredQty
	{
		get
		{
			return m_dFiredQty;
		}
		set
		{
			m_dFiredQty = value;
		}
	}

	public double FiredTotal
	{
		get
		{
			return m_dFiredTotal;
		}
		set
		{
			m_dFiredTotal = value;
		}
	}

	public double InitialStockQty
	{
		get
		{
			return m_dInitialStockQty;
		}
		set
		{
			m_dInitialStockQty = value;
		}
	}

	public double InitialStockTotal
	{
		get
		{
			return m_dInitialStockTotal;
		}
		set
		{
			m_dInitialStockTotal = value;
		}
	}

	public double InStockQty
	{
		get
		{
			return m_dInStockQty;
		}
		set
		{
			m_dInStockQty = value;
		}
	}

	public double InStockTotal
	{
		get
		{
			return m_dInStockTotal;
		}
		set
		{
			m_dInStockTotal = value;
		}
	}

	public int NumAdjustments
	{
		get
		{
			return m_nNumAdjustments;
		}
		set
		{
			m_nNumAdjustments = value;
		}
	}

	public int NumFired
	{
		get
		{
			return m_nNumFired;
		}
		set
		{
			m_nNumFired = value;
		}
	}

	public int NumInitialStock
	{
		get
		{
			return m_nNumInitialStock;
		}
		set
		{
			m_nNumInitialStock = value;
		}
	}

	public int NumPurchases
	{
		get
		{
			return m_nNumPurchases;
		}
		set
		{
			m_nNumPurchases = value;
		}
	}

	public int NumTransactions
	{
		get
		{
			return m_nNumTransactions;
		}
		set
		{
			m_nNumTransactions = value;
		}
	}

	public int NumUsed
	{
		get
		{
			return m_nNumUsed;
		}
		set
		{
			m_nNumUsed = value;
		}
	}

	public double PurchaseQty
	{
		get
		{
			return m_dPurchaseQty;
		}
		set
		{
			m_dPurchaseQty = value;
		}
	}

	public double PurchaseTotal
	{
		get
		{
			return m_dPurchaseTotal;
		}
		set
		{
			m_dPurchaseTotal = value;
		}
	}

	public double UsedQty
	{
		get
		{
			return m_dUsedQty;
		}
		set
		{
			m_dUsedQty = value;
		}
	}

	public double UsedTotal
	{
		get
		{
			return m_dUsedTotal;
		}
		set
		{
			m_dUsedTotal = value;
		}
	}

	public static cCostAnalysisSupplyTotals operator +(cCostAnalysisSupplyTotals Totals1, cCostAnalysisSupplyTotals Totals2)
	{
		Totals1.m_dAdjustmentQty += Totals2.m_dAdjustmentQty;
		Totals1.m_dAdjustmentTotal += Totals2.m_dAdjustmentTotal;
		Totals1.m_dFiredQty += Totals2.m_dFiredQty;
		Totals1.m_dFiredTotal += Totals2.m_dFiredTotal;
		Totals1.m_dInitialStockQty += Totals2.m_dInitialStockQty;
		Totals1.m_dInitialStockTotal += Totals2.m_dInitialStockTotal;
		Totals1.InStockQty += Totals2.InStockQty;
		Totals1.InStockTotal += Totals2.InStockTotal;
		Totals1.m_dPurchaseQty += Totals2.m_dPurchaseQty;
		Totals1.m_dPurchaseTotal += Totals2.m_dPurchaseTotal;
		Totals1.m_dUsedQty += Totals2.m_dUsedQty;
		Totals1.m_dUsedTotal += Totals2.m_dUsedTotal;
		Totals1.m_nNumAdjustments += Totals2.m_nNumAdjustments;
		Totals1.m_nNumFired += Totals2.m_nNumFired;
		Totals1.m_nNumInitialStock += Totals2.m_nNumInitialStock;
		Totals1.m_nNumPurchases += Totals2.m_nNumPurchases;
		Totals1.m_nNumTransactions += Totals2.m_nNumTransactions;
		Totals1.m_nNumUsed += Totals2.m_nNumUsed;
		return Totals1;
	}
}
