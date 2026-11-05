using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

[Serializable]
public class cPrintObject
{
	private bool m_fPrinted;

	public bool Printed
	{
		get
		{
			return m_fPrinted;
		}
		set
		{
			m_fPrinted = value;
		}
	}

	public cPrintObject()
	{
	}

	public cPrintObject(cPrintObject PrintObj)
	{
		Copy(PrintObj);
	}

	public void Copy(cPrintObject PrintObj)
	{
		m_fPrinted = PrintObj.m_fPrinted;
	}

	public static float PrintReportTitle(string strReportTitle, PrintPageEventArgs e, Rectangle PageRect)
	{
		Font font = new Font("Trebuchet MS", 16f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		float num = PageRect.Top;
		string s = DateTime.Now.ToShortDateString();
		e.Graphics.DrawString(s, font2, Brushes.Black, PageRect.Left, num);
		s = DateTime.Now.ToShortTimeString();
		SizeF sizeF = e.Graphics.MeasureString(s, font2);
		e.Graphics.DrawString(s, font2, Brushes.Black, (float)PageRect.Right - sizeF.Width, num);
		s = Application.ProductName;
		sizeF = e.Graphics.MeasureString(s, font);
		e.Graphics.DrawString(s, font, Brushes.Black, (float)(e.MarginBounds.Left + e.MarginBounds.Width / 2) - sizeF.Width / 2f, num);
		num += sizeF.Height;
		s = strReportTitle;
		sizeF = e.Graphics.MeasureString(s, font);
		e.Graphics.DrawString(s, font, Brushes.Black, (float)(e.MarginBounds.Left + e.MarginBounds.Width / 2) - sizeF.Width / 2f, num);
		return num + (float)(int)sizeF.Height;
	}
}
