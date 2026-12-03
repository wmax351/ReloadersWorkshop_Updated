using System;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Windows.Forms;

namespace ReloadersWorkShop;

public sealed class cCompanionSyncForm : Form
{
	private readonly cSyncState m_State;

	private readonly cSyncServer m_Server;

	private readonly string m_DataFilePath;

	private readonly TextBox m_DeviceNameTextBox = new TextBox();

	private readonly TextBox m_SecretTextBox = new TextBox();

	private readonly Label m_StatusLabel = new Label();

	private readonly ListBox m_LogListBox = new ListBox();

	private readonly Button m_PairButton = new Button();

	private readonly Button m_UnpairButton = new Button();

	private readonly Button m_StartButton = new Button();

	private readonly Button m_StopButton = new Button();

	public cCompanionSyncForm(cSyncState State, cSyncServer Server, string DataFilePath)
	{
		m_State = State;
		m_Server = Server;
		m_DataFilePath = DataFilePath;
		Text = "Companion Sync";
		StartPosition = FormStartPosition.CenterParent;
		MinimumSize = new Size(620, 430);
		Size = new Size(720, 520);
		BuildLayout();
		m_Server.Status += OnServerStatus;
		FormClosed += delegate
		{
			m_Server.Status -= OnServerStatus;
		};
		UpdateState();
	}

	private void BuildLayout()
	{
		TableLayoutPanel layout = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 9,
			Padding = new Padding(12),
			AutoSize = false
		};
		layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

		Label description = new Label
		{
			Text = "Pair one phone on the same local network. The desktop must remain open while syncing.",
			AutoSize = true,
			Dock = DockStyle.Fill,
			Margin = new Padding(3, 3, 3, 10)
		};
		layout.Controls.Add(description, 0, 0);
		layout.SetColumnSpan(description, 2);

		layout.Controls.Add(new Label { Text = "Phone name:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
		m_DeviceNameTextBox.Dock = DockStyle.Fill;
		m_DeviceNameTextBox.MaxLength = 100;
		layout.Controls.Add(m_DeviceNameTextBox, 1, 1);

		FlowLayoutPanel pairButtons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
		m_PairButton.Text = "Pair / Re-pair";
		m_PairButton.AutoSize = true;
		m_PairButton.Click += OnPairClicked;
		m_UnpairButton.Text = "Unpair";
		m_UnpairButton.AutoSize = true;
		m_UnpairButton.Click += OnUnpairClicked;
		pairButtons.Controls.Add(m_PairButton);
		pairButtons.Controls.Add(m_UnpairButton);
		layout.Controls.Add(pairButtons, 1, 2);
		layout.Controls.Add(new Label { Text = "Pairing secret:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
		m_SecretTextBox.ReadOnly = true;
		m_SecretTextBox.Dock = DockStyle.Fill;
		m_SecretTextBox.Font = new Font(FontFamily.GenericMonospace, 9f);
		layout.Controls.Add(m_SecretTextBox, 1, 3);

		Label secretInfo = new Label
		{
			Text = "Copy this 128-bit secret into the companion phone. It is shown only when pairing; re-pair to replace it.",
			AutoSize = true,
			Dock = DockStyle.Fill,
			ForeColor = SystemColors.GrayText,
			Margin = new Padding(3, 2, 3, 10)
		};
		layout.Controls.Add(secretInfo, 0, 4);
		layout.SetColumnSpan(secretInfo, 2);

		FlowLayoutPanel serverButtons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
		m_StartButton.Text = "Start";
		m_StartButton.AutoSize = true;
		m_StartButton.Click += OnStartClicked;
		m_StopButton.Text = "Stop";
		m_StopButton.AutoSize = true;
		m_StopButton.Click += OnStopClicked;
		serverButtons.Controls.Add(m_StartButton);
		serverButtons.Controls.Add(m_StopButton);
		layout.Controls.Add(new Label { Text = "Listener:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 5);
		layout.Controls.Add(serverButtons, 1, 5);

		layout.Controls.Add(new Label { Text = "Status:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 6);
		m_StatusLabel.AutoSize = true;
		m_StatusLabel.Dock = DockStyle.Fill;
		m_StatusLabel.MaximumSize = new Size(600, 0);
		layout.Controls.Add(m_StatusLabel, 1, 6);
		layout.Controls.Add(new Label { Text = "Activity:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 7);
		m_LogListBox.Dock = DockStyle.Fill;
		layout.Controls.Add(m_LogListBox, 1, 7);

		Label networkInfo = new Label
		{
			Text = $"Port {cSyncServer.DefaultPort}. Connect using one of these desktop IPv4 addresses:\r\n{GetLocalAddresses()}\r\nAllow the app through Windows Firewall on private networks only.",
			AutoSize = true,
			Dock = DockStyle.Fill,
			ForeColor = SystemColors.GrayText,
			Margin = new Padding(3, 8, 3, 3)
		};
		layout.Controls.Add(networkInfo, 0, 8);
		layout.SetColumnSpan(networkInfo, 2);
		Controls.Add(layout);
	}

	private static string GetLocalAddresses()
	{
		System.Collections.Generic.List<string> addresses = new System.Collections.Generic.List<string>();
		foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
		{
			if (networkInterface.OperationalStatus != OperationalStatus.Up)
			{
				continue;
			}
			foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
			{
				if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(unicastAddress.Address))
				{
					addresses.Add(unicastAddress.Address.ToString());
				}
			}
		}
		return addresses.Count == 0 ? "(no active IPv4 address)" : string.Join(", ", addresses);
	}

	private void UpdateState()
	{
		m_DeviceNameTextBox.Text = m_State.DeviceName ?? "";
		m_StatusLabel.Text = m_State.Paused
			? "Paused: " + m_State.PauseReason
			: m_Server.IsRunning ? $"Listening on port {m_Server.Port}." : "Stopped.";
		m_PairButton.Enabled = !m_Server.IsRunning;
		m_UnpairButton.Enabled = !m_Server.IsRunning && m_State.IsPaired;
		m_StartButton.Enabled = !m_Server.IsRunning && m_State.IsPaired && !m_State.Paused;
		m_StopButton.Enabled = m_Server.IsRunning;
		if (!m_State.IsPaired)
		{
			m_SecretTextBox.Text = "";
		}
	}

	private void OnPairClicked(object Sender, EventArgs Args)
	{
		if (m_DeviceNameTextBox.Text.Trim().Length == 0)
		{
			MessageBox.Show(this, "Enter a name for the phone before pairing.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
			m_DeviceNameTextBox.Focus();
			return;
		}
		if (m_State.IsPaired && MessageBox.Show(this, "Pairing again disconnects the currently paired phone and clears its operation receipts. Continue?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			byte[] secret = m_State.Pair(m_DataFilePath, m_DeviceNameTextBox.Text.Trim());
			m_SecretTextBox.Text = BitConverter.ToString(secret).Replace("-", "");
			OnServerStatus("Paired " + m_State.DeviceName + ". Copy the secret to the phone now.");
			UpdateState();
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "Pairing could not be saved: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void OnUnpairClicked(object Sender, EventArgs Args)
	{
		if (MessageBox.Show(this, "Unpairing revokes the phone's access. Its pending phone changes must be reviewed before pairing again.", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			m_State.Unpair(m_DataFilePath);
			m_SecretTextBox.Clear();
			OnServerStatus("Phone unpaired.");
			UpdateState();
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "Unpairing could not be saved: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void OnStartClicked(object Sender, EventArgs Args)
	{
		if (m_State.Paused || !m_State.VerifyDataFile(m_DataFilePath))
		{
			UpdateState();
			MessageBox.Show(this, "Sync is paused. Review the database and pair the phone again before syncing.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}
		try
		{
			m_Server.Start(cSyncServer.DefaultPort);
			UpdateState();
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "The sync listener could not start: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void OnStopClicked(object Sender, EventArgs Args)
	{
		m_Server.Stop();
		UpdateState();
	}

	private void OnServerStatus(string Message)
	{
		if (IsDisposed || Disposing)
		{
			return;
		}
		if (InvokeRequired)
		{
			try
			{
				BeginInvoke(new Action<string>(OnServerStatus), Message);
			}
			catch (InvalidOperationException)
			{
			}
			return;
		}
		m_LogListBox.Items.Insert(0, DateTime.Now.ToString("HH:mm:ss") + "  " + Message);
		while (m_LogListBox.Items.Count > 100)
		{
			m_LogListBox.Items.RemoveAt(m_LogListBox.Items.Count - 1);
		}
		UpdateState();
	}
}
