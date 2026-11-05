using System.Windows.Forms;
using ReloadersWorkShop.Preferences;

namespace ReloadersWorkShop;

public static class cControls
{
	public static void OnColumnWidthChanged(object sender, ColumnWidthChangedEventArgs args, cDataFiles DataFiles, cPreferences.eApplicationListView eListView)
	{
		DataFiles.Preferences.SetColumnWidth(eListView, (sender as ListView).Columns[args.ColumnIndex].Text, (sender as ListView).Columns[args.ColumnIndex].Width);
	}

	public static void PopulateCaliberCombo(ComboBox CaliberCombo, cDataFiles DataFiles, cCase Case, cFirearm.eFireArmType eFirearmType = cFirearm.eFireArmType.None)
	{
		CaliberCombo.Items.Clear();
		cCaliber.CurrentFirearmType = eFirearmType;
		cCaliber cCaliber2 = null;
		foreach (cCaliber caliber in DataFiles.CaliberList)
		{
			if ((!DataFiles.Preferences.HideUncheckedCalibers || caliber.Checked) && !caliber.Rimfire && (eFirearmType == cFirearm.eFireArmType.None || caliber.FirearmType == eFirearmType))
			{
				CaliberCombo.Items.Add(caliber);
				if (Case != null && cCaliber2 == null && Case.Caliber != null && Case.Caliber.CompareTo(caliber) == 0)
				{
					cCaliber2 = caliber;
				}
			}
		}
		if (cCaliber2 != null)
		{
			CaliberCombo.SelectedItem = cCaliber2;
			if (CaliberCombo.SelectedIndex < 0 && CaliberCombo.Items.Count > 0)
			{
				CaliberCombo.SelectedIndex = 0;
			}
			return;
		}
		if (Case != null && Case.Caliber != null)
		{
			if (!CaliberCombo.Items.Contains(Case.Caliber))
			{
				CaliberCombo.Items.Add(Case.Caliber);
			}
			CaliberCombo.SelectedItem = Case.Caliber;
		}
		if (CaliberCombo.SelectedIndex == -1 && CaliberCombo.Items.Count > 0)
		{
			CaliberCombo.SelectedIndex = 0;
		}
	}

	public static void PopulateFirearmCombo(ComboBox FirearmCombo, cDataFiles DataFiles, cFirearm Firearm = null, cCaliber Caliber = null, cFirearm.eFireArmType eFirearmType = cFirearm.eFireArmType.None, bool fAddFactory = false)
	{
		if (DataFiles == null || FirearmCombo == null)
		{
			return;
		}
		FirearmCombo.Items.Clear();
		if (fAddFactory)
		{
			FirearmCombo.Items.Add("Factory");
		}
		cCaliber.CurrentFirearmType = eFirearmType;
		cFirearm cFirearm2 = null;
		foreach (cFirearm firearm in DataFiles.FirearmList)
		{
			if ((Caliber == null || firearm.HasCaliber(Caliber)) && (eFirearmType == cFirearm.eFireArmType.None || firearm.FirearmType == eFirearmType))
			{
				FirearmCombo.Items.Add(firearm);
				if (Firearm != null && firearm.CompareTo(Firearm) == 0)
				{
					cFirearm2 = firearm;
				}
			}
		}
		if (cFirearm2 != null)
		{
			FirearmCombo.SelectedItem = cFirearm2;
		}
		else if (FirearmCombo.Items.Count > 0)
		{
			FirearmCombo.SelectedIndex = 0;
		}
		else
		{
			FirearmCombo.SelectedIndex = -1;
		}
	}

	public static void PopulateManufacturerCombo(ComboBox ManufacturerCombo, cDataFiles DataFiles, cManufacturer Manufacturer = null, cFirearm.eFireArmType eFirearmType = cFirearm.eFireArmType.None, int nSupplyType = -1)
	{
		ManufacturerCombo.Items.Clear();
		cManufacturer cManufacturer2 = null;
		foreach (cManufacturer manufacturer in DataFiles.ManufacturerList)
		{
			switch (eFirearmType)
			{
			case cFirearm.eFireArmType.Handgun:
				if (!manufacturer.Handguns)
				{
					continue;
				}
				break;
			case cFirearm.eFireArmType.Rifle:
				if (!manufacturer.Rifles)
				{
					continue;
				}
				break;
			case cFirearm.eFireArmType.Shotgun:
				if (!manufacturer.Shotguns)
				{
					continue;
				}
				break;
			}
			switch (nSupplyType)
			{
			case 0:
				if (!manufacturer.Bullets && !manufacturer.BulletMolds)
				{
					continue;
				}
				break;
			case 1:
				if (!manufacturer.Cases)
				{
					continue;
				}
				break;
			case 2:
				if (!manufacturer.Powder)
				{
					continue;
				}
				break;
			case 3:
				if (!manufacturer.Primers)
				{
					continue;
				}
				break;
			}
			if (Manufacturer != null && manufacturer.CompareTo(Manufacturer) == 0)
			{
				cManufacturer2 = manufacturer;
			}
			ManufacturerCombo.Items.Add(manufacturer);
		}
		if (cManufacturer2 != null)
		{
			ManufacturerCombo.SelectedIndex = ManufacturerCombo.Items.IndexOf(cManufacturer2);
			if (ManufacturerCombo.SelectedIndex < 0 && ManufacturerCombo.Items.Count > 0)
			{
				ManufacturerCombo.SelectedIndex = 0;
			}
		}
		else if (ManufacturerCombo.Items.Count > 0)
		{
			ManufacturerCombo.SelectedIndex = 0;
		}
	}
}
