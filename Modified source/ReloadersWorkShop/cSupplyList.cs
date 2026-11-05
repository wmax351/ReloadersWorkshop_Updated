using System;
using System.Collections.Generic;

namespace ReloadersWorkShop;

[Serializable]
public class cSupplyList : List<cSupply>
{
	public virtual bool AddSupply(cSupply Supply, bool fCountOnly = false)
	{
		if (!fCountOnly)
		{
			Supply.Printed = false;
			Add(Supply);
		}
		return true;
	}

	public virtual void RecalulateInventory(cDataFiles DataFiles)
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.RecalculateInventory(DataFiles);
		}
	}
}
