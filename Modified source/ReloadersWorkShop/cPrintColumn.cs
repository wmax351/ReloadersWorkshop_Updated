namespace ReloadersWorkShop;

public class cPrintColumn
{
	private string m_strName = "";

	private float m_dWidth;

	public string Name
	{
		get
		{
			return m_strName;
		}
		set
		{
			m_strName = value;
		}
	}

	public float Width
	{
		get
		{
			return m_dWidth;
		}
		set
		{
			m_dWidth = value;
		}
	}

	public cPrintColumn(string strName)
	{
		m_strName = strName;
	}
}
