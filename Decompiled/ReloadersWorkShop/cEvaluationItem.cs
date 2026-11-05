namespace ReloadersWorkShop;

internal class cEvaluationItem
{
	private cLoad m_Load;

	private cCharge m_Charge;

	private cChargeTest m_ChargeTest;

	public cCharge Charge
	{
		get
		{
			return m_Charge;
		}
		set
		{
			m_Charge = value;
		}
	}

	public cChargeTest ChargeTest
	{
		get
		{
			return m_ChargeTest;
		}
		set
		{
			m_ChargeTest = value;
		}
	}

	public cLoad Load
	{
		get
		{
			return m_Load;
		}
		set
		{
			m_Load = value;
		}
	}

	public cEvaluationItem(cLoad Load, cCharge Charge, cChargeTest ChargeTest)
	{
		m_Load = Load;
		m_Charge = Charge;
		m_ChargeTest = ChargeTest;
	}
}
