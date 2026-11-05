using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace ReloadersWorkShop;

internal class ReloadersWorkShopProgram
{
	[STAThread]
	private static void Main(string[] args)
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		bool fDev = false;
		string text = "";
		foreach (string text2 in args)
		{
			if (text2.ToUpper() == "/DEV")
			{
				fDev = true;
			}
			if (text2.Length > 6 && text2.ToUpper().Substring(0, 6) == "/GUID=")
			{
				text = text2.Substring(6);
			}
		}
		if (text == null || text != "1aa3257d-fa44-4f49-9546-076b2385cd35")
		{
			MessageBox.Show($"You must use the launcher to start {Application.ProductName}.  You can not execute it directly.", "Execution Out of Order", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		bool createdNew = true;
		using (new Mutex(initiallyOwned: true, "ReloadersWorkShop", out createdNew))
		{
			if (createdNew)
			{
				try
				{
					Application.Run(new cMainForm(fDev));
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, "Exception in Reloader's Work Shop!", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
			}
			Process currentProcess = Process.GetCurrentProcess();
			Process[] processesByName = Process.GetProcessesByName(currentProcess.ProcessName);
			foreach (Process process in processesByName)
			{
				if (process.Id != currentProcess.Id)
				{
					NativeMethods.SetForegroundWindow(process.MainWindowHandle);
					break;
				}
			}
		}
	}
}
