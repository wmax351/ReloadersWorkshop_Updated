using System.Collections.Generic;

namespace ReloadersWorkShop;

internal class cChargeTestComparer : IComparer<cChargeTest>
{
	public int Compare(cChargeTest ChargeTest1, cChargeTest ChargeTest2)
	{
		if (ChargeTest1 == null)
		{
			if (ChargeTest2 == null)
			{
				return 0;
			}
			return -1;
		}
		if (ChargeTest2 == null)
		{
			return 1;
		}
		return ChargeTest1.CompareTo(ChargeTest2);
	}
}
