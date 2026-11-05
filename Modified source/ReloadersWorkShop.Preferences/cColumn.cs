using System;

namespace ReloadersWorkShop.Preferences;

[Serializable]
public class cColumn
{
	private cPreferences.eApplicationListView m_eListView;

	private string m_strName;

	private int m_nDisplayIndex = -1;

	private int m_nWidth = -1;

	public int DisplayIndex
	{
		get
		{
			return m_nDisplayIndex;
		}
		set
		{
			m_nDisplayIndex = value;
		}
	}

	public cPreferences.eApplicationListView ListView
	{
		get
		{
			return m_eListView;
		}
		set
		{
			m_eListView = value;
		}
	}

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

	public int Width
	{
		get
		{
			return m_nWidth;
		}
		set
		{
			m_nWidth = value;
		}
	}
}
