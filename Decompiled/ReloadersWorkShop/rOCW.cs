namespace ReloadersWorkShop;

public struct rOCW
{
	public int m_nMaxBatches = 0;

	public int m_nNumRounds = 0;

	public double m_dStartCharge = 0.0;

	public double m_dChargeIncrement = 0.0;

	public rOCW(rOCW OCW)
	{
		Copy(OCW);
	}

	public void Copy(rOCW OCW)
	{
		m_dChargeIncrement = OCW.m_dChargeIncrement;
		m_dStartCharge = OCW.m_dStartCharge;
		m_nMaxBatches = OCW.m_nMaxBatches;
		m_nNumRounds = OCW.m_nNumRounds;
	}
}
