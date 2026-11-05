using System.Linq;

namespace ReloadersWorkShop;

public class cDataIntegrity
{
	private cDataFiles m_DataFiles;

	private int m_nNumBadManufacturers;

	private int m_nNumBadCalibers;

	private int m_nNumBadFirearms;

	private int m_nNumFirearmCalibers;

	private int m_nNumBadFirearmCalibers;

	private int m_nNumFirearmBullets;

	private int m_nNumBadFirearmBullets;

	private int m_nNumBadAmmo;

	private int m_nNumAmmoTests;

	private int m_nNumBadAmmoTests;

	private int m_nNumBadBullets;

	private int m_nNumBulletCalibers;

	private int m_nNumBadBulletCalibers;

	private int m_nNumBadCases;

	private int m_nNumBadPrimers;

	private int m_nNumBadPowders;

	private int m_nNumBadLoads;

	private int m_nNumCharges;

	private int m_nNumBadCharges;

	private int m_nNumChargeTests;

	private int m_nNumBadChargeTests;

	private int m_nNumBadBatches;

	private int m_nNumBatchTests;

	private int m_nNumBadBatchTests;

	private int m_nNumTestShots;

	private int m_nNumBadTestShots;

	private int m_nNumTransactions;

	private int m_nNumBadTransactions;

	public int NumBadAmmo => m_nNumBadAmmo;

	public int NumBadAmmoTests => m_nNumBadAmmoTests;

	public int NumBadBatches => m_nNumBadBatches;

	public int NumBadBatchTests => m_nNumBadBatchTests;

	public int NumBadBullets => m_nNumBadBullets;

	public int NumBadBulletCalibers => m_nNumBadBulletCalibers;

	public int NumBadCalibers => m_nNumBadCalibers;

	public int NumBadCases => m_nNumBadCases;

	public int NumBadCharges => m_nNumBadCharges;

	public int NumBadChargeTests => m_nNumBadChargeTests;

	public int NumBadFirearms => m_nNumBadFirearms;

	public int NumBadFirearmBullets => m_nNumBadFirearmBullets;

	public int NumBadFirearmCalibers => m_nNumBadFirearmCalibers;

	public int NumBadLoads => m_nNumBadLoads;

	public int NumBadManufacturers => m_nNumBadManufacturers;

	public int NumBadPowders => m_nNumBadPowders;

	public int NumBadPrimers => m_nNumBadPrimers;

	public int NumBadTestShots => m_nNumBadTestShots;

	public int NumBadTransactions => m_nNumBadTransactions;

	public int NumAmmo => m_DataFiles.AmmoList.Count;

	public int NumAmmoTests => m_nNumAmmoTests;

	public int NumBatches => m_DataFiles.BatchList.Count;

	public int NumBatchTests => m_nNumBatchTests;

	public int NumBullets => m_DataFiles.BulletList.Count;

	public int NumBulletCalibers => m_nNumBulletCalibers;

	public int NumCalibers => m_DataFiles.CaliberList.Count;

	public int NumCases => m_DataFiles.CaseList.Count;

	public int NumCharges => m_nNumCharges;

	public int NumChargeTests => m_nNumChargeTests;

	public int NumFirearms => m_DataFiles.FirearmList.Count;

	public int NumFirearmBullets => m_nNumFirearmBullets;

	public int NumFirearmCalibers => m_nNumFirearmCalibers;

	public int NumLoads => m_DataFiles.LoadList.Count;

	public int NumManufacturers => m_DataFiles.ManufacturerList.Count;

	public int NumPowders => m_DataFiles.PowderList.Count;

	public int NumPrimers => m_DataFiles.PrimerList.Count;

	public int NumTestShots => m_nNumTestShots;

	public int NumTransactions => m_nNumTransactions;

	public cDataIntegrity(cDataFiles DataFiles)
	{
		m_DataFiles = DataFiles;
		ProcessAll();
	}

	public void ProcessAll()
	{
		ProcessManufacturers();
		ProcessCalibers();
		ProcessFirearms();
		ProcessAmmo();
		ProcessBullets();
		ProcessCases();
		ProcessPowders();
		ProcessPrimers();
		ProcessLoads();
		ProcessBatches();
	}

	public void ProcessAmmo()
	{
		m_nNumBadAmmo = 0;
		m_nNumAmmoTests = 0;
		m_nNumBadAmmoTests = 0;
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
		{
			if (!ammo.Validate())
			{
				m_nNumBadAmmo++;
			}
			ProcessTransactionList(ammo);
			m_nNumAmmoTests += Enumerable.Count(ammo.TestList);
			bool flag = false;
			foreach (cAmmoTest test in ammo.TestList)
			{
				if (!test.Validate())
				{
					m_nNumBadAmmoTests++;
				}
				if (ammo.CompareTo(test.Ammo) != 0)
				{
					m_nNumBadAmmoTests++;
				}
				if (test.Firearm != null)
				{
					foreach (cFirearm firearm in m_DataFiles.FirearmList)
					{
						if (firearm.CompareTo(test.Firearm) == 0)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						m_nNumBadAmmoTests++;
					}
				}
				m_nNumTestShots += test.TestShotList.Count;
				foreach (cTestShot testShot in test.TestShotList)
				{
					if (!testShot.Validate())
					{
						m_nNumBadTestShots++;
					}
				}
			}
		}
	}

	public void ProcessBatches()
	{
		m_nNumBadBatches = 0;
		m_nNumBatchTests = 0;
		m_nNumBadBatchTests = 0;
		foreach (cBatch batch in m_DataFiles.BatchList)
		{
			if (!batch.Validate())
			{
				m_nNumBadBatches++;
			}
			if (batch.BatchTest == null)
			{
				continue;
			}
			m_nNumBatchTests++;
			if (!batch.BatchTest.Validate())
			{
				m_nNumBadBatchTests++;
			}
			m_nNumTestShots += batch.BatchTest.TestShotList.Count;
			foreach (cTestShot testShot in batch.BatchTest.TestShotList)
			{
				if (!testShot.Validate())
				{
					m_nNumBadTestShots++;
				}
			}
		}
	}

	public void ProcessBullets()
	{
		m_nNumBadBullets = 0;
		m_nNumBulletCalibers = 0;
		m_nNumBadBulletCalibers = 0;
		foreach (cBullet bullet in m_DataFiles.BulletList)
		{
			if (!bullet.Validate())
			{
				m_nNumBadBullets++;
			}
			m_nNumBulletCalibers += bullet.BulletCaliberList.Count;
			foreach (cBulletCaliber bulletCaliber in bullet.BulletCaliberList)
			{
				if (!bulletCaliber.Validate())
				{
					m_nNumBadBulletCalibers++;
				}
			}
			ProcessTransactionList(bullet);
		}
	}

	public void ProcessCalibers()
	{
		m_nNumBadCalibers = 0;
		foreach (cCaliber caliber in m_DataFiles.CaliberList)
		{
			if (!caliber.Validate())
			{
				m_nNumBadCalibers++;
			}
		}
	}

	public void ProcessCases()
	{
		m_nNumBadCases = 0;
		foreach (cCase @case in m_DataFiles.CaseList)
		{
			if (!@case.Validate())
			{
				m_nNumBadCases++;
			}
			ProcessTransactionList(@case);
			ProcessTransactionList(@case);
		}
	}

	public void ProcessFirearms()
	{
		m_nNumBadFirearms = 0;
		m_nNumFirearmCalibers = 0;
		m_nNumBadFirearmCalibers = 0;
		m_nNumFirearmBullets = 0;
		m_nNumBadFirearmBullets = 0;
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			if (!firearm.Validate())
			{
				m_nNumBadFirearms++;
			}
			m_nNumFirearmCalibers += firearm.CaliberList.Count;
			foreach (cFirearmCaliber caliber in firearm.CaliberList)
			{
				if (!caliber.Validate())
				{
					m_nNumBadFirearmCalibers++;
				}
			}
			m_nNumFirearmBullets += firearm.FirearmBulletList.Count;
			foreach (cFirearmBullet firearmBullet in firearm.FirearmBulletList)
			{
				if (!firearmBullet.Validate())
				{
					m_nNumBadFirearmBullets++;
				}
			}
		}
	}

	public void ProcessLoads()
	{
		m_nNumBadLoads = 0;
		m_nNumCharges = 0;
		m_nNumBadCharges = 0;
		m_nNumChargeTests = 0;
		m_nNumBadChargeTests = 0;
		foreach (cLoad load in m_DataFiles.LoadList)
		{
			if (!load.Validate())
			{
				m_nNumBadLoads++;
			}
			m_nNumCharges += load.ChargeList.Count;
			foreach (cCharge charge in load.ChargeList)
			{
				if (!charge.Validate())
				{
					m_nNumBadCharges++;
				}
				m_nNumChargeTests += charge.TestList.Count;
				foreach (cChargeTest test in charge.TestList)
				{
					if (!test.Validate())
					{
						m_nNumBadChargeTests++;
					}
				}
			}
		}
	}

	public void ProcessManufacturers()
	{
		m_nNumBadManufacturers = 0;
		foreach (cManufacturer manufacturer in m_DataFiles.ManufacturerList)
		{
			if (!manufacturer.Validate())
			{
				m_nNumBadManufacturers++;
			}
		}
	}

	public void ProcessPowders()
	{
		m_nNumBadPowders = 0;
		foreach (cPowder powder in m_DataFiles.PowderList)
		{
			if (!powder.Validate())
			{
				m_nNumBadPowders++;
			}
			ProcessTransactionList(powder);
		}
	}

	public void ProcessPrimers()
	{
		m_nNumBadPrimers = 0;
		foreach (cPrimer primer in m_DataFiles.PrimerList)
		{
			if (!primer.Validate())
			{
				m_nNumBadPrimers++;
			}
			ProcessTransactionList(primer);
		}
	}

	public void ProcessTransactionList(cSupply Supply)
	{
		m_nNumTransactions += Enumerable.Count(Supply.TransactionList);
		foreach (cTransaction transaction in Supply.TransactionList)
		{
			if (!transaction.Validate())
			{
				m_nNumBadTransactions++;
			}
			if (transaction.Supply != null && transaction.Supply.CompareTo(Supply) != 0)
			{
				m_nNumBadTransactions++;
			}
		}
	}
}
