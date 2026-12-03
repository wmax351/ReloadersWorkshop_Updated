using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public partial class cMainForm
{
	private FlowLayoutPanel m_BatchBulkPanel;
	private FlowLayoutPanel m_AmmoBulkPanel;
	private FlowLayoutPanel m_LoadArchivePanel;

	private static FlowLayoutPanel NewActionPanel(int y)
	{
		return new FlowLayoutPanel
		{
			Location = new Point(6, y),
			Size = new Size(900, 30),
			WrapContents = false
		};
	}

	private static void AddAction(FlowLayoutPanel panel, string text, EventHandler action)
	{
		Button button = new Button { Text = text, AutoSize = true, Height = 24 };
		button.Click += action;
		panel.Controls.Add(button);
	}

	private void InitializeBatchBulkControls()
	{
		m_BatchBulkPanel = NewActionPanel(BatchFiltersGroupBox.Bottom + 3);
		AddAction(m_BatchBulkPanel, "Check all batches", (sender, args) =>
		{
			foreach (cBatch batch in m_DataFiles.BatchList) batch.Checked = true;
			PopulateBatchListView();
		});
		AddAction(m_BatchBulkPanel, "Uncheck all batches", (sender, args) =>
		{
			foreach (cBatch batch in m_DataFiles.BatchList) batch.Checked = false;
			PopulateBatchListView();
		});
		m_BatchBulkPanel.Controls.Add(new Label { Text = "Includes filtered and archived records", AutoSize = true, Margin = new Padding(6, 8, 3, 0) });
		BatchEditorTab.Controls.Add(m_BatchBulkPanel);
	}

	private void InitializeAmmoBulkControls()
	{
		m_AmmoBulkPanel = NewActionPanel(AmmoPrintOptionsGroupBox.Bottom + 3);
		AddAction(m_AmmoBulkPanel, "Check all ammo", (sender, args) =>
		{
			foreach (cAmmo ammo in m_DataFiles.AmmoList) ammo.Checked = true;
			PopulateAmmoListView();
		});
		AddAction(m_AmmoBulkPanel, "Uncheck all ammo", (sender, args) =>
		{
			foreach (cAmmo ammo in m_DataFiles.AmmoList) ammo.Checked = false;
			PopulateAmmoListView();
		});
		AddAction(m_AmmoBulkPanel, "Archive checked", (sender, args) => ArchiveCheckedAmmo(true));
		AddAction(m_AmmoBulkPanel, "Restore checked", (sender, args) => ArchiveCheckedAmmo(false));
		CheckBox show = new CheckBox { Text = "Show archived", AutoSize = true, Checked = m_DataFiles.Preferences.ShowArchivedAmmo, Margin = new Padding(6, 6, 3, 0) };
		show.CheckedChanged += (sender, args) =>
		{
			m_DataFiles.Preferences.ShowArchivedAmmo = show.Checked;
			PopulateAmmoListView();
		};
		m_AmmoBulkPanel.Controls.Add(show);
		AddAction(m_AmmoBulkPanel, "Fired Ammo Analysis", (sender, args) =>
		{
			using (cFiredAmmoAnalysisForm form = new cFiredAmmoAnalysisForm(m_DataFiles))
				form.ShowDialog(this);
		});
		m_AmmoBulkPanel.Controls.Add(new Label { Text = "Bulk actions include hidden records", AutoSize = true, Margin = new Padding(6, 8, 3, 0) });
		AmmoTab.Controls.Add(m_AmmoBulkPanel);
	}

	private bool ConfirmArchive(int count, string noun, bool archive)
	{
		if (count == 0)
		{
			MessageBox.Show(this, "No checked " + noun + " need this change.", "Archive", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return false;
		}
		return MessageBox.Show(this, $"{(archive ? "Archive" : "Restore")} {count} checked {noun}, including any hidden by filters?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
	}

	private void ArchiveCheckedAmmo(bool archive)
	{
		int count = m_DataFiles.AmmoList.OfType<cAmmo>().Count(ammo => ammo.Checked && ammo.Archived != archive);
		if (!ConfirmArchive(count, "ammo records", archive)) return;
		foreach (cAmmo ammo in m_DataFiles.AmmoList)
			if (ammo.Checked && ammo.Archived != archive)
			{
				ammo.Archived = archive;
				ammo.Checked = false;
			}
		PopulateAmmoListView();
	}

	private void InitializeLoadArchiveControls()
	{
		m_LoadArchivePanel = NewActionPanel(LoadDataListViewInfoLabel.Bottom + 3);
		AddAction(m_LoadArchivePanel, "Archive checked", (sender, args) => ArchiveCheckedLoads(true));
		AddAction(m_LoadArchivePanel, "Restore checked", (sender, args) => ArchiveCheckedLoads(false));
		CheckBox show = new CheckBox { Text = "Show archived", AutoSize = true, Checked = m_DataFiles.Preferences.ShowArchivedLoads, Margin = new Padding(6, 6, 3, 0) };
		show.CheckedChanged += (sender, args) =>
		{
			m_DataFiles.Preferences.ShowArchivedLoads = show.Checked;
			PopulateLoadDataListView();
		};
		m_LoadArchivePanel.Controls.Add(show);
		m_LoadArchivePanel.Controls.Add(new Label { Text = "Grouped rows check only the displayed load", AutoSize = true, Margin = new Padding(6, 8, 3, 0) });
		LoadDataTab.Controls.Add(m_LoadArchivePanel);
	}

	private void ArchiveCheckedLoads(bool archive)
	{
		int count = m_DataFiles.LoadList.Count(load => load.Checked && load.Archived != archive);
		if (!ConfirmArchive(count, "loads", archive)) return;
		foreach (cLoad load in m_DataFiles.LoadList)
			if (load.Checked && load.Archived != archive)
			{
				load.Archived = archive;
				load.Checked = false;
			}
		PopulateLoadDataListView();
	}
}
