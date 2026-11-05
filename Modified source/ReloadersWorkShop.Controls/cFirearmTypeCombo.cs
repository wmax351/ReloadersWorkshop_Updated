using System;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop.Controls;

public class cFirearmTypeCombo : cComboBox
{
	private cFirearm.eFireArmType m_eValue;

	private bool m_fIncludeAny;

	private bool m_fIncludeShotgun;

	private bool m_fPopulating;

	public bool IncludeAny
	{
		get
		{
			return m_fIncludeAny;
		}
		set
		{
			m_fIncludeAny = value;
			Populate();
		}
	}

	public bool IncludeShotgun
	{
		get
		{
			return m_fIncludeShotgun;
		}
		set
		{
			m_fIncludeShotgun = value;
			Populate();
		}
	}

	public cFirearm.eFireArmType Value
	{
		get
		{
			return m_eValue - (m_fIncludeAny ? 1 : 0);
		}
		set
		{
			m_eValue = value;
			SelectedIndex = (int)m_eValue;
		}
	}

	public cFirearmTypeCombo()
	{
		Initialize();
	}

	public cFirearmTypeCombo(bool fIncludeShotgun = false, bool fIncludeAny = false)
	{
		Initialize();
		m_fIncludeShotgun = fIncludeShotgun;
		m_fIncludeAny = fIncludeAny;
	}

	private void Initialize()
	{
		DropDownStyle = ComboBoxStyle.DropDownList;
		DropDownWidth = 100;
		ShowToolTips = cPreferences.StaticPreferences.ToolTips;
		ToolTip = "Select a firearm type.";
	}

	protected override void OnDropDown(EventArgs e)
	{
		int num = 2 + (m_fIncludeAny ? 1 : 0) + (m_fIncludeShotgun ? 1 : 0);
		while (Items.Count > num)
		{
			Items.RemoveAt(num);
		}
		base.OnDropDown(e);
	}

	protected override void OnSelectedIndexChanged(EventArgs e)
	{
		if (!m_fPopulating)
		{
			m_eValue = (cFirearm.eFireArmType)SelectedIndex;
			base.OnSelectedIndexChanged(e);
		}
	}

	private void Populate()
	{
		m_fPopulating = true;
		Items.Clear();
		if (m_fIncludeAny)
		{
			Items.Add("Any Firearm Type");
		}
		Items.Add("Handgun");
		Items.Add("Rifle");
		if (m_fIncludeShotgun)
		{
			Items.Add("Shotgun");
		}
		m_eValue = cFirearm.eFireArmType.Handgun;
		SelectedIndex = 0;
		m_fPopulating = false;
	}
}
