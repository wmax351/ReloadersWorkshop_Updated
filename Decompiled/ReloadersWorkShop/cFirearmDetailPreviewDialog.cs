using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using ReloadersWorkShop.Properties;

namespace ReloadersWorkShop;

public class cFirearmDetailPreviewDialog : PrintPreviewDialog
{
	private bool m_fInitialized;

	private cDataFiles m_DataFiles;

	private cFirearmList m_FirearmList;

	public cFirearmDetailPreviewDialog(cDataFiles DataFiles)
	{
		m_DataFiles = DataFiles;
		if (m_DataFiles.Preferences.FirearmListPreviewMaximized)
		{
			WindowState = FormWindowState.Maximized;
		}
		else
		{
			WindowState = FormWindowState.Normal;
			Location = m_DataFiles.Preferences.FirearmListPreviewLocation;
			ClientSize = m_DataFiles.Preferences.FirearmListPreviewSize;
		}
		Text = $"{Application.ProductName} Firearm Detail Report - Print Preview";
		PrintDocument printDocument = new PrintDocument();
		printDocument.PrintPage += OnPrintPage;
		Document = printDocument;
		UseAntiAlias = true;
		m_FirearmList = new cFirearmList();
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			if (m_DataFiles.Preferences.FirearmPrintAll || firearm.Checked)
			{
				m_FirearmList.Add(firearm);
			}
		}
		ResetPrintedFlag();
		m_fInitialized = true;
	}

	protected override void OnMove(EventArgs e)
	{
		base.OnMove(e);
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.FirearmListPreviewLocation = Location;
		}
	}

	private void OnPrintPage(object sender, PrintPageEventArgs e)
	{
		Font font = new Font("Trebuchet MS", 14f, FontStyle.Bold);
		Font font2 = new Font("Trebuchet MS", 10f, FontStyle.Regular);
		Font font3 = new Font("Trebuchet MS", 10f, FontStyle.Bold);
		Font font4 = new Font("Trebuchet MS", 9f, FontStyle.Regular);
		Font font5 = new Font("Trebuchet MS", 8f, FontStyle.Regular);
		Rectangle pageBounds = e.PageBounds;
		Rectangle pageBounds2 = e.PageBounds;
		pageBounds2.Width = e.MarginBounds.Width;
		pageBounds2.Height = e.MarginBounds.Height;
		int left = e.MarginBounds.Left;
		int num = (int)((double)pageBounds.Width / 8.5);
		int num2 = (int)((double)pageBounds.Height / 11.0);
		pageBounds.X += (int)((double)num * 0.5);
		pageBounds.Width -= (int)((double)num * 0.5) * 2;
		pageBounds.Y += (int)((double)num2 * 0.5);
		pageBounds.Height -= (int)((double)num2 * 0.5) * 2;
		float num3 = pageBounds.Top;
		float num4 = pageBounds.Left;
		foreach (cFirearm firearm in m_FirearmList)
		{
			if (firearm.Printed)
			{
				bool flag = true;
				if (cFirearmAccessoryListPreviewDialog.GearList != null)
				{
					foreach (cGear gear in cFirearmAccessoryListPreviewDialog.GearList)
					{
						if (!gear.Printed)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					continue;
				}
			}
			cCaliber.CurrentFirearmType = firearm.FirearmType;
			num3 = cPrintObject.PrintReportTitle("Firearm Detail Report", e, pageBounds);
			string text = "";
			SizeF sizeF;
			if (firearm.Printed)
			{
				text = "(Continued)";
				sizeF = e.Graphics.MeasureString(text, font);
				e.Graphics.DrawString(text, font, Brushes.Black, (float)(left + pageBounds2.Width / 2) - sizeF.Width / 2f, num3);
				num3 += sizeF.Height;
			}
			text = firearm.ToShortString();
			sizeF = e.Graphics.MeasureString(text, font);
			num3 += sizeF.Height;
			e.Graphics.DrawString(text, font, Brushes.Black, (float)(left + pageBounds2.Width / 2) - sizeF.Width / 2f, num3);
			num3 += sizeF.Height;
			text = "Serial Number: ";
			text += firearm.SerialNumber;
			sizeF = e.Graphics.MeasureString(text, font2);
			e.Graphics.DrawString(text, font2, Brushes.Black, (float)(left + pageBounds2.Width / 2) - sizeF.Width / 2f, num3);
			num3 += sizeF.Height * 2f;
			if (!firearm.Printed)
			{
				Bitmap bitmap = null;
				try
				{
					bitmap = (string.IsNullOrEmpty(firearm.ImageFile) ? Resources.No_Photo_Available : new Bitmap(firearm.ImageFile));
				}
				catch
				{
					bitmap = Resources.No_Photo_Available;
				}
				if (bitmap != null)
				{
					double num5 = bitmap.Width;
					double num6 = bitmap.Height;
					if (bitmap.Width > pageBounds.Width)
					{
						num6 /= num5;
						num5 = pageBounds.Width;
						num6 *= num5;
					}
					e.Graphics.DrawImage(bitmap, new Rectangle((int)((double)num4 + (double)pageBounds.Width / 2.0 - num5 / 2.0), (int)num3, (int)num5, (int)num6));
					num3 += (float)(int)num6 + sizeF.Height;
				}
				if (!string.IsNullOrEmpty(firearm.Source))
				{
					text = "Acquired from ";
					text += firearm.Source;
					text += " on ";
					text += firearm.PurchaseDate.ToLongDateString();
					if (firearm.PurchasePrice > 0.0)
					{
						text += " for ";
						text += $"{m_DataFiles.Preferences.Currency}{firearm.PurchasePrice:F2}.";
					}
					else
					{
						text += " at no cost.";
					}
					sizeF = e.Graphics.MeasureString(text, font4);
					e.Graphics.DrawString(text, font4, Brushes.Black, (float)(left + pageBounds2.Width / 2) - sizeF.Width / 2f, num3);
					num3 += sizeF.Height * 2f;
				}
				text = "";
				switch (firearm.Type)
				{
				case "Rifle":
					text = $"{firearm.Action} {firearm.Type} Chambered for {firearm.PrimaryCaliber.ToString()}";
					break;
				case "Shotgun":
					text = $"{firearm.PrimaryCaliber.ToString()} {firearm.Action} {firearm.Type}";
					break;
				case "Revolver":
					text = string.Format("{1} {2} in {0} with a {3:G0} Round Cylinder.", firearm.PrimaryCaliber.ToString(), firearm.Action, firearm.Type, firearm.Capacity);
					break;
				case "Derringer":
					text = string.Format("{1} {2} in {0} with a {3:G0} Round Capacity.", firearm.PrimaryCaliber.ToString(), firearm.Action, firearm.Type, firearm.Capacity);
					break;
				case "Pistol":
					text = ((!(firearm.Hammer == "Striker Fired")) ? string.Format("{1} {2} in {0}", firearm.PrimaryCaliber.ToString(), firearm.Action, firearm.Type) : $"{firearm.Hammer} {firearm.Action} {firearm.Type} in {firearm.PrimaryCaliber.ToString()}");
					if (!string.IsNullOrEmpty(firearm.Magazine))
					{
						text += string.Format(" with a{0} {1:G0} Round {2} Magazine.", (firearm.Capacity == 8 || firearm.Capacity == 18) ? "n" : "", firearm.Capacity, firearm.Magazine);
					}
					break;
				}
				if (text.Length > 0)
				{
					sizeF = e.Graphics.MeasureString(text, font4);
					e.Graphics.DrawString(text, font4, Brushes.Black, (float)(left + pageBounds2.Width / 2) - sizeF.Width / 2f, num3);
					num3 += sizeF.Height;
				}
				text = "";
				if (!string.IsNullOrEmpty(firearm.ReceiverFinish))
				{
					text = firearm.ReceiverFinish;
					string type = firearm.Type;
					text = ((!(type == "Rifle") && !(type == "Shotgun")) ? (text + " Frame") : (text + " Receiver"));
				}
				if (!string.IsNullOrEmpty(firearm.BarrelFinish))
				{
					if (text.Length > 0)
					{
						if (firearm.ReceiverFinish == firearm.BarrelFinish)
						{
							text += " and";
						}
						else
						{
							text += " with a ";
							text += firearm.BarrelFinish;
						}
					}
					else
					{
						text = firearm.BarrelFinish;
					}
					string type = firearm.Type;
					if (type == "Pistol")
					{
						text += " Slide";
					}
					else
					{
						text = ((!(type == "Revolver")) ? (text + " Barrel") : (text + " Cylinder"));
					}
				}
				sizeF = e.Graphics.MeasureString(text, font4);
				e.Graphics.DrawString(text, font4, Brushes.Black, (float)(left + pageBounds2.Width / 2) - sizeF.Width / 2f, num3);
				num3 += sizeF.Height * 2f;
				text = "";
				if (firearm.Magazine != "None")
				{
					text = ((!(firearm.Magazine == "Cylinder")) ? $"{firearm.Capacity:G0} Round {firearm.Magazine} Magazine" : $"{firearm.Capacity:G0} Round Cylinder");
					sizeF = e.Graphics.MeasureString(text, font4);
					e.Graphics.DrawString(text, font4, Brushes.Black, (float)(left + pageBounds2.Width / 2) - sizeF.Width / 2f, num3);
					num3 += sizeF.Height * 2f;
				}
				if (!string.IsNullOrEmpty(firearm.Notes))
				{
					text = "Notes:";
					sizeF = e.Graphics.MeasureString(text, font3);
					e.Graphics.DrawString(text, font3, Brushes.Black, num4, num3);
					float num7 = num4;
					num4 += sizeF.Width / 2f;
					num3 += sizeF.Height * 1.5f;
					int length = 0;
					string text2 = firearm.Notes;
					text = "";
					sizeF = e.Graphics.MeasureString(text2, font4);
					int num8 = 0;
					bool flag2;
					do
					{
						flag2 = false;
						for (int i = 0; i < text2.Length; i++)
						{
							num8++;
							if (text2[i] == '\n')
							{
								continue;
							}
							if (text2[i] == '\r')
							{
								e.Graphics.DrawString(text, font4, Brushes.Black, num4, num3);
								text = "";
								length = 0;
								num3 += sizeF.Height;
								num8++;
								text2 = firearm.Notes.Substring(num8);
								flag2 = true;
								break;
							}
							text = text2.Substring(0, i + 1);
							if (text2[i] == ' ')
							{
								sizeF = e.Graphics.MeasureString(text, font4);
								if (sizeF.Width > (float)pageBounds.Width - num4)
								{
									text = text2.Substring(0, length);
									e.Graphics.DrawString(text, font4, Brushes.Black, num4, num3);
									text = "";
									length = 0;
									num3 += sizeF.Height;
									text2 = firearm.Notes.Substring(num8);
									flag2 = true;
									break;
								}
								length = i;
							}
						}
					}
					while (flag2);
					if (text.Length > 0)
					{
						e.Graphics.DrawString(text, font4, Brushes.Black, num4, num3);
						num3 += sizeF.Height;
					}
					num4 = num7;
				}
				if (m_DataFiles.Preferences.FirearmPrintSpecs)
				{
					text = "Additional Specifications:";
					sizeF = e.Graphics.MeasureString(text, font3);
					num3 += sizeF.Height / 2f;
					e.Graphics.DrawString(text, font3, Brushes.Black, num4, num3);
					num4 += sizeF.Width / 2f;
					num3 += sizeF.Height * 1.5f;
					int num9 = (int)e.Graphics.MeasureString("Barrel Length: ", font5).Width;
					int num10 = (int)e.Graphics.MeasureString("Zero Range: ", font5).Width;
					int num11 = (int)e.Graphics.MeasureString("Turret Click: ", font5).Width;
					int num12 = (int)num4;
					int num13 = num12 + (int)e.Graphics.MeasureString("Barrel Length: 00.00", font5).Width + 20;
					int num14 = num13 + (int)e.Graphics.MeasureString("Zero Range: ", font5).Width + (int)e.Graphics.MeasureString("1:00.00", font5).Width + 20;
					num4 = num12;
					text = $"Barrel Length: {firearm.BarrelLength:F2}";
					e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
					if (firearm.Twist > 0.0)
					{
						text = "Twist: ";
						num4 = (float)(num13 + num10) - e.Graphics.MeasureString(text, font5).Width;
						e.Graphics.DrawString("Twist: ", font5, Brushes.Black, num4, num3);
						num4 += e.Graphics.MeasureString(text, font5).Width;
						text = $"1:{firearm.Twist:F2}";
						e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
					}
					num3 += (float)font5.Height;
					text = "Sight Height: ";
					num4 = (float)(num12 + num9) - e.Graphics.MeasureString(text, font5).Width;
					e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
					num4 += e.Graphics.MeasureString(text, font5).Width;
					text = $"{firearm.SightHeight:F1}";
					e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
					if (firearm.ZeroRange != 0.0)
					{
						text = "Zero Range: ";
						num4 = (float)(num13 + num10) - e.Graphics.MeasureString(text, font5).Width;
						e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
						num4 += e.Graphics.MeasureString(text, font5).Width;
						text = $"{firearm.ZeroRange:N0}";
						e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
					}
					if (firearm.Scoped)
					{
						text = "Turret Click: ";
						num4 = (float)(num14 + num11) - e.Graphics.MeasureString(text, font5).Width;
						e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
						num4 += e.Graphics.MeasureString(text, font5).Width;
						text = $"{firearm.ScopeClick:F3} {cFirearm.TurretTypeString(firearm.TurretType)}";
						e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
					}
					num3 += (float)font5.Height;
					if (firearm.FirearmType == cFirearm.eFireArmType.Rifle)
					{
						if (firearm.HeadSpace != 0.0)
						{
							text = "Headspace: ";
							num4 = (float)(num12 + num9) - e.Graphics.MeasureString(text, font5).Width;
							e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
							num4 += e.Graphics.MeasureString(text, font5).Width;
							text = $"{firearm.HeadSpace:F3}";
							e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
						}
						if (firearm.Neck != 0.0)
						{
							text = "Neck Size: ";
							num4 = (float)(num13 + num10) - e.Graphics.MeasureString(text, font5).Width;
							e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
							num4 += e.Graphics.MeasureString(text, font5).Width;
							text = $"{firearm.Neck:F3}";
							e.Graphics.DrawString(text, font5, Brushes.Black, num4, num3);
						}
						if (firearm.HeadSpace != 0.0 || firearm.Neck != 0.0)
						{
							num3 += (float)font5.Height;
						}
					}
				}
				num4 = pageBounds.Left;
			}
			if (m_DataFiles.FirearmAccessoryCount(firearm) > 0)
			{
				text = "Parts, Accessories, & Other Costs";
				sizeF = e.Graphics.MeasureString(text, font3);
				e.Graphics.DrawString(text, font3, Brushes.Black, (float)(left + pageBounds2.Width / 2) - sizeF.Width / 2f, num3);
				num3 += (float)font3.Height;
				cFirearmAccessoryListPreviewDialog.DrawHeader = false;
				cFirearmAccessoryListPreviewDialog.GearList = null;
				cFirearmAccessoryListPreviewDialog.Firearm = firearm;
				num3 = cFirearmAccessoryListPreviewDialog.DrawAccessoryList(m_DataFiles, ref e, num3);
			}
			firearm.Printed = true;
			break;
		}
		if (!e.HasMorePages)
		{
			foreach (cFirearm firearm2 in m_FirearmList)
			{
				if (!firearm2.Printed)
				{
					e.HasMorePages = true;
					break;
				}
			}
		}
		if (!e.HasMorePages)
		{
			ResetPrintedFlag();
		}
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		if (m_fInitialized)
		{
			m_DataFiles.Preferences.FirearmListPreviewMaximized = WindowState == FormWindowState.Maximized;
			if (!m_DataFiles.Preferences.FirearmListPreviewMaximized)
			{
				m_DataFiles.Preferences.FirearmListPreviewLocation = Location;
				m_DataFiles.Preferences.FirearmListPreviewSize = ClientSize;
			}
		}
	}

	private void ResetPrintedFlag()
	{
		foreach (cFirearm firearm in m_DataFiles.FirearmList)
		{
			firearm.Printed = false;
		}
		cFirearmAccessoryListPreviewDialog.ResetPrintedFlag(m_DataFiles);
	}
}
