using System;
using System.Windows.Forms;
using CommonLib.Controls;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop.Controls;

public class cTurretTypeCombo : cComboBox
{
	private cFirearm.eTurretType m_eValue;

	private bool m_fPopulating;

	public cFirearm.eTurretType Value
	{
		get
		{
			return m_eValue;
		}
		set
		{
			if (Items.Count != 2)
			{
				Populate();
			}
			m_eValue = value;
			SelectedIndex = (int)m_eValue;
		}
	}

	public cTurretTypeCombo()
	{
		Initialize();
	}

	public cTurretTypeCombo(bool fIncludeShotgun = false, bool fIncludeAny = false)
	{
		Initialize();
	}

	private void Initialize()
	{
		DropDownStyle = ComboBoxStyle.DropDownList;
		DropDownWidth = 100;
		ShowToolTips = cPreferences.StaticPreferences.ToolTips;
		ToolTip = "Select the adjustment type for the specified scope.";
	}

	protected override void OnDropDown(EventArgs e)
	{
		while (Items.Count > 2)
		{
			Items.RemoveAt(2);
		}
		base.OnDropDown(e);
	}

	protected override void OnSelectedIndexChanged(EventArgs e)
	{
		if (!m_fPopulating)
		{
			if (SelectedIndex >= 0)
			{
				m_eValue = (cFirearm.eTurretType)SelectedIndex;
			}
			base.OnSelectedIndexChanged(e);
		}
	}

	private void Populate()
	{
		m_fPopulating = true;
		Items.Clear();
		Items.Add("MOA");
		Items.Add("MilDot");
		m_fPopulating = false;
	}
}
