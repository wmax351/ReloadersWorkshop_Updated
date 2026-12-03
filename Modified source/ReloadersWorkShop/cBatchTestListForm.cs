using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

// Lists every test stored on a batch; the first test is the primary used by existing single-test views.
public class cBatchTestListForm : Form
{
	private readonly cBatch m_Batch;

	private readonly cDataFiles m_DataFiles;

	private readonly bool m_fViewOnly;

	private readonly Action m_PrimaryChanged;

	private ListView m_ListView;

	private Button m_AddButton;

	private Button m_EditButton;

	private Button m_DeleteButton;

	private Button m_PrimaryButton;

	private Button m_MergeButton;

	public bool Changed { get; private set; }

	// PrimaryChanged runs whenever the primary test is added, edited, replaced or removed so linked charge data can be refreshed.
	public cBatchTestListForm(cBatch Batch, cDataFiles DataFiles, bool fViewOnly, Action PrimaryChanged)
	{
		m_Batch = Batch;
		m_DataFiles = DataFiles;
		m_fViewOnly = fViewOnly || Batch.Archived;
		m_PrimaryChanged = PrimaryChanged;
		Text = $"Batch #{Batch.BatchID:G0} Tests";
		FormBorderStyle = FormBorderStyle.FixedDialog;
		StartPosition = FormStartPosition.CenterParent;
		MaximizeBox = false;
		MinimizeBox = false;
		ClientSize = new Size(560, 270);
		m_ListView = new ListView
		{
			View = View.Details,
			FullRowSelect = true,
			HideSelection = false,
			MultiSelect = true,
			Location = new Point(10, 10),
			Size = new Size(540, 210)
		};
		m_ListView.Columns.Add("Primary", 60);
		m_ListView.Columns.Add("Date", 80);
		m_ListView.Columns.Add("Firearm", 190);
		m_ListView.Columns.Add("Shots", 50);
		m_ListView.Columns.Add("Velocity", 70);
		m_ListView.Columns.Add("Group", 70);
		m_ListView.SelectedIndexChanged += delegate { UpdateButtons(); };
		m_ListView.DoubleClick += delegate { OnEdit(); };
		m_AddButton = MakeButton("Add...", 10, delegate { OnAdd(); });
		m_EditButton = MakeButton(m_fViewOnly ? "View..." : "Edit...", 100, delegate { OnEdit(); });
		m_DeleteButton = MakeButton("Delete", 190, delegate { OnDelete(); });
		m_PrimaryButton = MakeButton("Make primary", 280, delegate { OnMakePrimary(); });
		m_MergeButton = MakeButton("Merge...", 370, delegate { OnMerge(); });
		Button closeButton = MakeButton("Close", 470, null);
		closeButton.DialogResult = DialogResult.OK;
		CancelButton = closeButton;
		Controls.Add(m_ListView);
		PopulateList(0);
	}

	private Button MakeButton(string Caption, int X, EventHandler Handler)
	{
		Button button = new Button
		{
			Text = Caption,
			Location = new Point(X, 232),
			Size = new Size(80, 26)
		};
		if (Handler != null)
		{
			button.Click += Handler;
		}
		Controls.Add(button);
		return button;
	}

	private void PopulateList(int Select)
	{
		m_ListView.Items.Clear();
		for (int i = 0; i < m_Batch.BatchTestList.Count; i++)
		{
			cBatchTest cBatchTest2 = m_Batch.BatchTestList[i];
			ListViewItem listViewItem = new ListViewItem((i == 0) ? "Yes" : "");
			listViewItem.SubItems.Add(cBatchTest2.TestDate.ToShortDateString());
			listViewItem.SubItems.Add((cBatchTest2.Firearm != null) ? cBatchTest2.Firearm.ToString() : "");
			listViewItem.SubItems.Add($"{cBatchTest2.NumRounds:G0}");
			listViewItem.SubItems.Add((cBatchTest2.MuzzleVelocity > 0) ? $"{cBatchTest2.MuzzleVelocity:G0}" : "");
			listViewItem.SubItems.Add((cBatchTest2.BestGroup > 0.0) ? $"{cBatchTest2.BestGroup:F2}" : "");
			m_ListView.Items.Add(listViewItem);
		}
		if (m_ListView.Items.Count > 0)
		{
			m_ListView.Items[Math.Max(0, Math.Min(Select, m_ListView.Items.Count - 1))].Selected = true;
		}
		UpdateButtons();
	}

	private int SelectedIndex => (m_ListView.SelectedIndices.Count == 1) ? m_ListView.SelectedIndices[0] : -1;

	private void UpdateButtons()
	{
		int selectedIndex = SelectedIndex;
		m_AddButton.Enabled = !m_fViewOnly;
		m_EditButton.Enabled = selectedIndex >= 0;
		m_DeleteButton.Enabled = !m_fViewOnly && selectedIndex >= 0;
		m_PrimaryButton.Enabled = !m_fViewOnly && selectedIndex > 0;
		m_MergeButton.Enabled = !m_fViewOnly && m_ListView.SelectedIndices.Count >= 2;
	}

	private void OnMerge()
	{
		List<cBatchTest> list = new List<cBatchTest>();
		foreach (int selectedIndex in m_ListView.SelectedIndices)
		{
			list.Add(m_Batch.BatchTestList[selectedIndex]);
		}
		cBatchTestMergeForm cBatchTestMergeForm2 = new cBatchTestMergeForm(list);
		if (cBatchTestMergeForm2.ShowDialog(this) == DialogResult.OK)
		{
			m_Batch.BatchTestList.Add(cBatchTestMergeForm2.MergedTest);
			Changed = true;
			PopulateList(m_Batch.BatchTestList.Count - 1);
		}
	}

	private void OnAdd()
	{
		bool fPrimary = m_Batch.BatchTestList.Count == 0;
		cBatchTestForm cBatchTestForm2 = new cBatchTestForm(m_Batch, m_DataFiles, null, fPrimary);
		if (cBatchTestForm2.ShowDialog(this) == DialogResult.OK)
		{
			m_Batch.BatchTestList.Add(new cBatchTest(cBatchTestForm2.BatchTest));
			Changed = true;
			if (fPrimary)
			{
				m_PrimaryChanged();
			}
			PopulateList(m_Batch.BatchTestList.Count - 1);
		}
	}

	private void OnEdit()
	{
		int selectedIndex = SelectedIndex;
		if (selectedIndex < 0)
		{
			return;
		}
		cBatchTestForm cBatchTestForm2 = new cBatchTestForm(m_Batch, m_DataFiles, m_Batch.BatchTestList[selectedIndex], selectedIndex == 0, m_fViewOnly);
		DialogResult dialogResult = cBatchTestForm2.ShowDialog(this);
		if (dialogResult == DialogResult.OK)
		{
			m_Batch.BatchTestList[selectedIndex] = new cBatchTest(cBatchTestForm2.BatchTest);
		}
		else if (dialogResult == DialogResult.Ignore)
		{
			m_Batch.BatchTestList.RemoveAt(selectedIndex);
		}
		else
		{
			return;
		}
		Changed = true;
		if (selectedIndex == 0)
		{
			m_PrimaryChanged();
		}
		PopulateList(selectedIndex);
	}

	private void OnDelete()
	{
		int selectedIndex = SelectedIndex;
		if (selectedIndex < 0)
		{
			return;
		}
		string text = (selectedIndex == 0 && m_Batch.BatchTestList.Count > 1) ? "Delete the primary test? The next test will become the primary." : "Delete the selected test?";
		if (MessageBox.Show(this, text, "Delete Test", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			m_Batch.BatchTestList.RemoveAt(selectedIndex);
			Changed = true;
			if (selectedIndex == 0)
			{
				m_PrimaryChanged();
			}
			PopulateList(selectedIndex);
		}
	}

	private void OnMakePrimary()
	{
		int selectedIndex = SelectedIndex;
		if (selectedIndex > 0)
		{
			m_Batch.SetPrimaryTest(selectedIndex);
			Changed = true;
			m_PrimaryChanged();
			PopulateList(0);
		}
	}
}
