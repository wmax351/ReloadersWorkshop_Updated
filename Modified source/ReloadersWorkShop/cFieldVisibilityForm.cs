using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public class cFieldVisibilityForm : Form
{
	private readonly CheckedListBox m_List = new CheckedListBox();

	public string HiddenFields { get; private set; }

	public cFieldVisibilityForm(string caliberName, string hiddenFields)
	{
		HiddenFields = hiddenFields ?? "";
		HashSet<string> hidden = cBatchFields.Parse(HiddenFields);
		Text = "Batch Field Visibility";
		FormBorderStyle = FormBorderStyle.FixedDialog;
		StartPosition = FormStartPosition.CenterParent;
		MaximizeBox = false;
		MinimizeBox = false;
		ShowInTaskbar = false;
		ClientSize = new Size(380, 480);
		Label info = new Label
		{
			AutoSize = false,
			Location = new Point(10, 10),
			Size = new Size(360, 34),
			Text = "Checked fields are shown on the New/Edit Batch window for " + caliberName + ". Unchecked fields are hidden (their data is kept)."
		};
		m_List.Location = new Point(10, 50);
		m_List.Size = new Size(360, 380);
		m_List.CheckOnClick = true;
		foreach (cBatchFields.cField field in cBatchFields.Fields)
		{
			m_List.Items.Add(new Item(field), !hidden.Contains(field.Key));
		}
		Button all = new Button { Text = "Show All", Location = new Point(10, 440), Size = new Size(75, 27) };
		Button none = new Button { Text = "Hide All", Location = new Point(90, 440), Size = new Size(75, 27) };
		Button ok = new Button { Text = "OK", Location = new Point(215, 440), Size = new Size(75, 27), DialogResult = DialogResult.OK };
		Button cancel = new Button { Text = "Cancel", Location = new Point(295, 440), Size = new Size(75, 27), DialogResult = DialogResult.Cancel };
		all.Click += delegate { SetAll(true); };
		none.Click += delegate { SetAll(false); };
		ok.Click += OnOKClicked;
		Controls.AddRange(new Control[] { info, m_List, all, none, ok, cancel });
		AcceptButton = ok;
		CancelButton = cancel;
	}

	private void SetAll(bool fChecked)
	{
		for (int i = 0; i < m_List.Items.Count; i++)
		{
			m_List.SetItemChecked(i, fChecked);
		}
	}

	private void OnOKClicked(object sender, EventArgs e)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < m_List.Items.Count; i++)
		{
			if (!m_List.GetItemChecked(i))
			{
				list.Add(((Item)m_List.Items[i]).Field.Key);
			}
		}
		HiddenFields = cBatchFields.Join(list);
	}

	private class Item
	{
		public readonly cBatchFields.cField Field;

		public Item(cBatchFields.cField field)
		{
			Field = field;
		}

		public override string ToString()
		{
			return Field.Caption;
		}
	}
}
