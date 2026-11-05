using System.Collections.Generic;

namespace ReloadersWorkShop;

internal class cChargeComparer : IComparer<cCharge>
{
	public int Compare(cCharge Charge1, cCharge Charge2)
	{
		if (Charge1 == null)
		{
			if (Charge2 == null)
			{
				return 0;
			}
			return -1;
		}
		if (Charge2 == null)
		{
			return 1;
		}
		return Charge1.CompareTo(Charge2);
	}
}
