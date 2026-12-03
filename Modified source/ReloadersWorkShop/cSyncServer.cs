using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace ReloadersWorkShop;

// Single-phone companion endpoint. Plain TCP with the encrypted, authenticated framing from cSyncCrypto; the first
// frame the server sends proves it holds the pairing secret, and nothing is sent in clear except the nonces.
public sealed class cSyncServer
{
	public const int DefaultPort = 47831;

	private static readonly byte[] sm_Magic = Encoding.ASCII.GetBytes("RWS1");

	private readonly cSyncEngine m_Engine;

	private readonly cSyncState m_State;

	private readonly Func<Func<string>, string> m_InvokeOnUI;

	private readonly Func<bool> m_IsBusy;

	private TcpListener m_Listener;

	private Thread m_Thread;

	private volatile bool m_fStopping;

	public int Port { get; private set; }

	public bool IsRunning => m_Listener != null;

	public event Action<string> Status;

	public cSyncServer(cSyncEngine Engine, cSyncState State, Func<Func<string>, string> InvokeOnUI, Func<bool> IsBusy = null)
	{
		m_Engine = Engine;
		m_State = State;
		m_InvokeOnUI = InvokeOnUI;
		m_IsBusy = IsBusy ?? (() => false);
	}

	private void Report(string Text)
	{
		Status?.Invoke(Text);
	}

	public void Start(int RequestedPort)
	{
		if (m_Listener != null)
		{
			return;
		}
		m_fStopping = false;
		TcpListener tcpListener = new TcpListener(IPAddress.Any, RequestedPort);
		tcpListener.Start(1);
		m_Listener = tcpListener;
		Port = ((IPEndPoint)tcpListener.LocalEndpoint).Port;
		m_Thread = new Thread(AcceptLoop)
		{
			IsBackground = true,
			Name = "RWS companion sync"
		};
		m_Thread.Start();
		Report($"Listening on port {Port}.");
	}

	public void Stop()
	{
		m_fStopping = true;
		TcpListener listener = m_Listener;
		m_Listener = null;
		try
		{
			listener?.Stop();
		}
		catch (Exception)
		{
			Report("Listener could not be stopped cleanly.");
		}
		Report("Stopped.");
	}

	private void AcceptLoop()
	{
		TcpListener listener = m_Listener;
		while (!m_fStopping && listener != null)
		{
			TcpClient tcpClient;
			try
			{
				tcpClient = listener.AcceptTcpClient();
			}
			catch (Exception ex)
			{
				if (!m_fStopping)
				{
					Report("Listener failed: " + ex.Message);
				}
				break;
			}
			using (tcpClient)
			{
				try
				{
					tcpClient.ReceiveTimeout = 15000;
					tcpClient.SendTimeout = 15000;
					Serve(tcpClient);
				}
				catch (Exception ex)
				{
					Report("Connection ended: " + ex.Message);
					Thread.Sleep(1000);
				}
			}
		}
		if (!m_fStopping && ReferenceEquals(m_Listener, listener))
		{
			m_Listener = null;
			Port = 0;
			Report("Listener stopped after an error.");
		}
	}

	private static string Json(object Value)
	{
		return new JavaScriptSerializer { MaxJsonLength = int.MaxValue, RecursionLimit = 20 }.Serialize(Value);
	}

	private static long SealedFrameLength(int PlaintextLength)
	{
		return 16L + ((long)PlaintextLength / 16 + 1) * 16 + 32;
	}

	private void Serve(TcpClient Client)
	{
		System.IO.Stream stream = Client.GetStream();
		byte[] array = cSyncCrypto.ReadExactly(stream, sm_Magic.Length + cSyncCrypto.NonceLength);
		for (int i = 0; i < sm_Magic.Length; i++)
		{
			if (array[i] != sm_Magic[i])
			{
				throw new System.IO.InvalidDataException("Bad handshake.");
			}
		}
		byte[] array2 = new byte[cSyncCrypto.NonceLength];
		Buffer.BlockCopy(array, sm_Magic.Length, array2, 0, cSyncCrypto.NonceLength);
		byte[] secret = m_State.GetSecret();
		if (secret == null)
		{
			throw new InvalidOperationException("Not paired.");
		}
		byte[] array3 = cSyncCrypto.RandomBytes(cSyncCrypto.NonceLength);
		stream.Write(array3, 0, array3.Length);
		cSyncCrypto crypto = new cSyncCrypto(secret, array2, array3, fServer: true);
		Dictionary<string, object> hello = new Dictionary<string, object>
		{
			["type"] = "hello",
			["protocol"] = 1,
			["databaseId"] = m_State.DatabaseId,
			["epoch"] = m_State.Epoch,
			["paused"] = m_State.Paused,
			["reason"] = m_State.PauseReason
		};
		cSyncCrypto.WriteFrame(stream, crypto.Seal(Encoding.UTF8.GetBytes(Json(hello))));
		for (int j = 0; j < 200; j++)
		{
			byte[] body = cSyncCrypto.ReadFrame(stream, cSyncCrypto.MaxClientFrame);
			string text = Encoding.UTF8.GetString(crypto.Open(body));
			Dictionary<string, object> request = new JavaScriptSerializer { MaxJsonLength = cSyncCrypto.MaxClientFrame, RecursionLimit = 12 }.DeserializeObject(text) as Dictionary<string, object>;
			string text2 = request?["cmd"] as string;
			if (text2 == "bye")
			{
				return;
			}
			string text3 = m_InvokeOnUI(() => Handle(text2, request));
			byte[] array4 = Encoding.UTF8.GetBytes(text3);
			if (SealedFrameLength(array4.Length) > cSyncCrypto.MaxServerFrame)
			{
				array4 = Encoding.UTF8.GetBytes(Json(new Dictionary<string, object> { ["ok"] = false, ["error"] = "too large" }));
			}
			cSyncCrypto.WriteFrame(stream, crypto.Seal(array4));
		}
	}

	// Runs on the UI thread.
	private string Handle(string Cmd, Dictionary<string, object> Request)
	{
		if (m_State.Paused || !m_State.VerifyDataFile(DataFilePath))
		{
			return Json(new Dictionary<string, object>
			{
				["ok"] = false,
				["error"] = "paused",
				["reason"] = m_State.PauseReason
			});
		}
		if (m_IsBusy())
		{
			return Json(new Dictionary<string, object> { ["ok"] = false, ["error"] = "busy" });
		}
		switch (Cmd)
		{
		case "snapshot":
			return Json(new Dictionary<string, object>
			{
				["ok"] = true,
				["snapshot"] = m_Engine.BuildSnapshot()
			});
		case "apply":
		{
			System.Collections.IList list = Request.ContainsKey("ops") ? (Request["ops"] as System.Collections.IList) : null;
			if (list == null || list.Count == 0 || list.Count > cSyncEngine.MaxOperationsPerRequest)
			{
				return Json(new Dictionary<string, object> { ["ok"] = false, ["error"] = "bad request" });
			}
			List<object> list2 = new List<object>();
			foreach (object item in list)
			{
				list2.Add(item);
			}
			List<object> value = m_Engine.ApplyAll(list2);
			Report($"Applied {value.Count} operation(s) from the phone.");
			return Json(new Dictionary<string, object>
			{
				["ok"] = true,
				["results"] = value
			});
		}
		default:
			return Json(new Dictionary<string, object> { ["ok"] = false, ["error"] = "unknown command" });
		}
	}

	public string DataFilePath { get; set; }
}
