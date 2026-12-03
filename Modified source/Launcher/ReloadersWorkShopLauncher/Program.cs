using System;
using System.Threading;
using System.Windows.Forms;

namespace ReloadersWorkShopLauncher;

internal class Program
{
	[STAThread]
	private static void Main()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);
		using (Mutex mutex = new Mutex(true, "ReloadersWorkShopModifiedLauncher", out bool createdNew))
		{
			if (!createdNew)
			{
				MessageBox.Show("The modified launcher is already running.", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			Application.Run(new cMainForm());
		}
	}
}
