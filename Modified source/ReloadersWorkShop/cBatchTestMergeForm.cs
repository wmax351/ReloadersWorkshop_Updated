using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ReloadersWorkShop;

// Lets the user pick shots and resolve conflicting fields when merging tests into a new test.
public class cBatchTestMergeForm : Form
{
	private readonly List<cBatchTest> m_Sources;

	private readonly List<cBatchTestMerger.MergeField> m_Conflicts;

	private readonly List<ComboBox> m_Combos = new List<ComboBox>();

	private readonly List<cTestShot> m_Shots = new List<cTestShot>();

	private readonly CheckedListBox m_ShotList = new CheckedListBox();

	public cBatchTest MergedTest { get; private set; }

	public cBatchTestMergeForm(List<cBatchTest> Sources)
	{
		m_Sources = Sources;
		m_Conflicts = cBatchTestMerger.FindConflicts(Sources);
		Text = "Merge Batch Tests";
		FormBorderStyle = FormBorderStyle.FixedDialog;
		StartPosition = FormStartPosition.CenterParent;
		MaximizeBox = false;
		MinimizeBox = false;
		ClientSize = new Size(520, 460);
		Label label = new Label
		{
			Text = "Select the shots to include. The merged test is added as a new test; the originals are not changed.",
			Location = new Point(10, 8),
			Size = new Size(500, 32)
		};
		Controls.Add(label);
		m_ShotList.Location = new Point(10, 44);
		m_ShotList.Size = new Size(500, 150);
		m_ShotList.CheckOnClick = true;
		for (int i = 0; i < Sources.Count; i++)
		{
			for (int j = 0; j < Sources[i].TestShotList.Count; j++)
			{
				cTestShot cTestShot2 = Sources[i].TestShotList[j];
				m_Shots.Add(cTestShot2);
				string text = $"Test {i + 1} ({Sources[i].TestDate.ToShortDateString()}) shot {j + 1}: {cTestShot2.MuzzleVelocity} fps";
				if (cTestShot2.Misfire)
				{
					text += ", misfire";
				}
				if (cTestShot2.Squib)
				{
					text += ", squib";
				}
				m_ShotList.Items.Add(text, true);
			}
		}
		Controls.Add(m_ShotList);
		Panel panel = new Panel
		{
			Location = new Point(10, 204),
			Size = new Size(500, 210),
			AutoScroll = true,
			BorderStyle = BorderStyle.FixedSingle
		};
		int y = 6;
		if (m_Conflicts.Count == 0)
		{
			panel.Controls.Add(new Label
			{
				Text = "The selected tests have no conflicting fields. Notes are combined.",
				Location = new Point(6, y),
				Size = new Size(460, 20)
			});
		}
		foreach (cBatchTestMerger.MergeField conflict in m_Conflicts)
		{
			panel.Controls.Add(new Label
			{
				Text = conflict.Name,
				Location = new Point(6, y + 3),
				Size = new Size(150, 20)
			});
			ComboBox comboBox = new ComboBox
			{
				DropDownStyle = ComboBoxStyle.DropDownList,
				Location = new Point(160, y),
				Size = new Size(300, 21)
			};
			foreach (object value in conflict.Values)
			{
				comboBox.Items.Add(cBatchTestMerger.MergeField.Display(value));
			}
			comboBox.SelectedIndex = 0;
			m_Combos.Add(comboBox);
			panel.Controls.Add(comboBox);
			y += 28;
		}
		Controls.Add(panel);
		Button button = new Button
		{
			Text = "Merge",
			Location = new Point(350, 424),
			Size = new Size(75, 26)
		};
		button.Click += OnMerge;
		Controls.Add(button);
		Button button2 = new Button
		{
			Text = "Cancel",
			Location = new Point(435, 424),
			Size = new Size(75, 26),
			DialogResult = DialogResult.Cancel
		};
		Controls.Add(button2);
		AcceptButton = button;
		CancelButton = button2;
	}

	private void OnMerge(object sender, System.EventArgs e)
	{
		List<cTestShot> list = new List<cTestShot>();
		for (int i = 0; i < m_Shots.Count; i++)
		{
			if (m_ShotList.GetItemChecked(i))
			{
				list.Add(m_Shots[i]);
			}
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int j = 0; j < m_Conflicts.Count; j++)
		{
			dictionary[m_Conflicts[j].Name] = m_Combos[j].SelectedIndex;
		}
		MergedTest = cBatchTestMerger.Merge(m_Sources, list, m_Conflicts, dictionary);
		DialogResult = DialogResult.OK;
	}
}
