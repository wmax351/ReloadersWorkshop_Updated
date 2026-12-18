using System.Buffers.Binary;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ReloadersWorkShop.Companion;

internal sealed class DesktopSyncClient
{
	private const int NonceLength = 16;

	private const int IvLength = 16;

	private const int MacLength = 32;

	private const int MaxClientFrame = 1 << 20;

	private const int MaxServerFrame = 16 << 20;

	private static readonly byte[] sm_Magic = "RWS1"u8.ToArray();

	private static readonly JsonSerializerOptions sm_JsonOptions = new(JsonSerializerDefaults.Web);

	private readonly CompanionStateStore m_Store;

	public DesktopSyncClient(CompanionStateStore Store)
	{
		m_Store = Store;
	}

	public async Task SyncAsync(CompanionState State, CancellationToken CancellationToken = default)
	{
		using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(CancellationToken);
		timeout.CancelAfter(TimeSpan.FromSeconds(60));
		CancellationToken = timeout.Token;
		if (string.IsNullOrWhiteSpace(State.Host))
		{
			throw new InvalidOperationException("Enter the desktop's IPv4 address or host name.");
		}
		if (State.Port is < 1 or > 65535)
		{
			throw new InvalidOperationException("The desktop port must be between 1 and 65535.");
		}
		byte[] secret;
		try
		{
			secret = Convert.FromHexString(State.PairingSecret.Trim().Replace(" ", "", StringComparison.Ordinal));
		}
		catch (FormatException ex)
		{
			throw new InvalidOperationException("The pairing secret must be 32 hexadecimal characters.", ex);
		}
		if (secret.Length != 16)
		{
			throw new InvalidOperationException("The pairing secret must be 32 hexadecimal characters.");
		}

		using TcpClient client = new();
		client.NoDelay = true;
		await client.ConnectAsync(State.Host.Trim(), State.Port, CancellationToken);
		await using NetworkStream stream = client.GetStream();
		byte[] clientNonce = RandomNumberGenerator.GetBytes(NonceLength);
		byte[] handshake = new byte[sm_Magic.Length + clientNonce.Length];
		Buffer.BlockCopy(sm_Magic, 0, handshake, 0, sm_Magic.Length);
		Buffer.BlockCopy(clientNonce, 0, handshake, sm_Magic.Length, clientNonce.Length);
		await stream.WriteAsync(handshake, CancellationToken);
		byte[] serverNonce = await ReadExactlyAsync(stream, NonceLength, CancellationToken);
		SessionCrypto crypto = new(secret, clientNonce, serverNonce);

		JsonDocument helloDocument = await ReadJsonFrameAsync(stream, crypto, MaxServerFrame, CancellationToken);
		using (helloDocument)
		{
			JsonElement hello = helloDocument.RootElement;
			if (!hello.TryGetProperty("type", out JsonElement type) || type.GetString() != "hello" ||
				!hello.TryGetProperty("protocol", out JsonElement protocol) || protocol.GetInt32() != 1)
			{
				throw new InvalidDataException("The desktop returned an unsupported sync protocol.");
			}
			string databaseId = hello.GetProperty("databaseId").GetString() ?? "";
			int epoch = hello.GetProperty("epoch").GetInt32();
			bool paused = hello.GetProperty("paused").GetBoolean();
			string reason = hello.TryGetProperty("reason", out JsonElement reasonValue) ? reasonValue.GetString() ?? "" : "";
			if (paused)
			{
				State.IsPaused = true;
				State.Status = "Desktop sync is paused: " + reason;
				await m_Store.SaveAsync(State);
				throw new InvalidOperationException(State.Status);
			}
			if (!string.IsNullOrEmpty(State.DatabaseId) &&
				(!string.Equals(State.DatabaseId, databaseId, StringComparison.Ordinal) || State.Epoch != epoch))
			{
				State.IsPaused = true;
				State.Status = "This pairing now identifies a different desktop database or epoch. Pending operations were kept; review before pairing again.";
				await m_Store.SaveAsync(State);
				throw new InvalidOperationException(State.Status);
			}
			State.DatabaseId = databaseId;
			State.Epoch = epoch;
			State.IsPaused = false;
		}

		SyncSnapshot snapshot = await RequestSnapshotAsync(stream, crypto, State, CancellationToken);
		await ValidateSnapshotAsync(State, snapshot);
		State.SetSnapshot(snapshot);
		State.Status = $"Connected. Received {snapshot.Batches.Count} batches and {snapshot.Ammo.Count} ammunition records.";
		await m_Store.SaveAsync(State);

		while (true)
		{
			List<PendingOperation> eligible = State.Pending
				.Where(operation => operation.TargetDatabaseId == State.DatabaseId &&
					operation.TargetEpoch == State.Epoch &&
					operation.Status is "queued" or "error" or "busy")
				.Take(50)
				.ToList();
			if (eligible.Count == 0)
			{
				break;
			}
			JsonObject request = new()
			{
				["cmd"] = "apply",
				["ops"] = new JsonArray(eligible.Select(operation => (JsonNode?)operation.ToWireObject()).ToArray())
			};
			await WriteJsonFrameAsync(stream, crypto, request, MaxClientFrame, CancellationToken);
			JsonDocument applyDocument = await ReadJsonFrameAsync(stream, crypto, MaxServerFrame, CancellationToken);
			using (applyDocument)
			{
				JsonElement root = applyDocument.RootElement;
				if (!root.GetProperty("ok").GetBoolean())
				{
					string error = root.TryGetProperty("error", out JsonElement errorValue) ? errorValue.GetString() ?? "request failed" : "request failed";
					string detail = root.TryGetProperty("reason", out JsonElement detailValue) ? detailValue.GetString() ?? "" : "";
					if (error == "paused")
					{
						State.IsPaused = true;
					}
					State.Status = $"Desktop did not apply pending changes: {error}. {detail}".Trim();
					await m_Store.SaveAsync(State);
					throw new InvalidOperationException(State.Status);
				}
				if (!root.TryGetProperty("results", out JsonElement results) ||
					results.ValueKind != JsonValueKind.Array ||
					results.GetArrayLength() != eligible.Count)
				{
					throw new InvalidDataException("The desktop returned an incomplete operation result list. Pending operations were kept.");
				}
				HashSet<string> resultIds = new(StringComparer.Ordinal);
				foreach (JsonElement result in results.EnumerateArray())
				{
					string id = result.GetProperty("id").GetString() ?? "";
					string status = result.GetProperty("status").GetString() ?? "error";
					string reason = result.TryGetProperty("reason", out JsonElement reasonElement) ? reasonElement.GetString() ?? "" : "";
					if (!resultIds.Add(id) || !eligible.Any(operation => operation.Id == id))
					{
						throw new InvalidDataException("The desktop returned an unexpected or duplicate operation result. Pending operations were kept.");
					}
					PendingOperation? operation = State.Pending.FirstOrDefault(candidate => candidate.Id == id);
					if (operation == null)
					{
						continue;
					}
					if (status is "applied" or "duplicate")
					{
						State.Pending.Remove(operation);
					}
					else
					{
						if (status == "paused")
						{
							State.IsPaused = true;
						}
						operation.Status = status is "conflict" or "rejected" or "paused" or "busy" or "error" ? status : "error";
						operation.Reason = reason;
						if (operation.Status is "conflict" or "rejected" or "paused")
						{
							State.ReleaseLocalInventoryDeduction(operation);
						}
					}
				}
				if (resultIds.Count != eligible.Count)
				{
					throw new InvalidDataException("The desktop omitted one or more operation results. Pending operations were kept.");
				}
				int acknowledged = eligible.Count - State.Pending.Count(operation => eligible.Contains(operation));
				State.Status = $"{acknowledged} change(s) acknowledged; {State.Pending.Count} remain for review or retry.";
				await m_Store.SaveAsync(State);
				if (eligible.Any(operation => State.Pending.Contains(operation) && (operation.Status is "error" or "busy" or "paused")))
				{
					break;
				}
			}
		}
		snapshot = await RequestSnapshotAsync(stream, crypto, State, CancellationToken);
		await ValidateSnapshotAsync(State, snapshot);
		State.SetSnapshot(snapshot);
		await m_Store.SaveAsync(State);
		await WriteJsonFrameAsync(stream, crypto, new JsonObject { ["cmd"] = "bye" }, MaxClientFrame, CancellationToken);
	}

	private async Task ValidateSnapshotAsync(CompanionState State, SyncSnapshot Snapshot)
	{
		if (Snapshot.Protocol == 1 && Snapshot.DatabaseId == State.DatabaseId && Snapshot.Epoch == State.Epoch)
		{
			return;
		}
		State.IsPaused = true;
		State.Status = "The desktop snapshot identity changed during sync. Pending operations were kept for review.";
		await m_Store.SaveAsync(State);
		throw new InvalidDataException(State.Status);
	}

	private async Task<SyncSnapshot> RequestSnapshotAsync(NetworkStream Stream, SessionCrypto Crypto, CompanionState State, CancellationToken CancellationToken)
	{
		await WriteJsonFrameAsync(Stream, Crypto, new JsonObject { ["cmd"] = "snapshot" }, MaxClientFrame, CancellationToken);
		JsonDocument document = await ReadJsonFrameAsync(Stream, Crypto, MaxServerFrame, CancellationToken);
		using (document)
		{
			JsonElement root = document.RootElement;
			if (!root.GetProperty("ok").GetBoolean())
			{
				string error = root.TryGetProperty("error", out JsonElement errorValue) ? errorValue.GetString() ?? "request failed" : "request failed";
				string reason = root.TryGetProperty("reason", out JsonElement reasonValue) ? reasonValue.GetString() ?? "" : "";
				if (error == "paused")
				{
					State.IsPaused = true;
					State.Status = $"Desktop sync is paused: {reason}";
					await m_Store.SaveAsync(State);
				}
				throw new InvalidOperationException($"Desktop snapshot failed: {error}. {reason}".Trim());
			}
			return root.GetProperty("snapshot").Deserialize<SyncSnapshot>(sm_JsonOptions)
				?? throw new InvalidDataException("The desktop returned an empty snapshot.");
		}
	}

	private static async Task WriteJsonFrameAsync(NetworkStream Stream, SessionCrypto Crypto, JsonNode Message, int MaxLength, CancellationToken CancellationToken)
	{
		byte[] plaintext = JsonSerializer.SerializeToUtf8Bytes(Message, sm_JsonOptions);
		byte[] body = Crypto.Seal(plaintext);
		if (body.Length > MaxLength)
		{
			throw new InvalidDataException("The encrypted request exceeds the desktop frame limit.");
		}
		byte[] length = new byte[4];
		BinaryPrimitives.WriteInt32BigEndian(length, body.Length);
		await Stream.WriteAsync(length, CancellationToken);
		await Stream.WriteAsync(body, CancellationToken);
		await Stream.FlushAsync(CancellationToken);
	}

	private static async Task<JsonDocument> ReadJsonFrameAsync(NetworkStream Stream, SessionCrypto Crypto, int MaxLength, CancellationToken CancellationToken)
	{
		byte[] header = await ReadExactlyAsync(Stream, 4, CancellationToken);
		int length = BinaryPrimitives.ReadInt32BigEndian(header);
		if (length <= 0 || length > MaxLength)
		{
			throw new InvalidDataException("The desktop frame length is invalid.");
		}
		byte[] body = await ReadExactlyAsync(Stream, length, CancellationToken);
		byte[] plaintext = Crypto.Open(body);
		return JsonDocument.Parse(plaintext, new JsonDocumentOptions { MaxDepth = 20 });
	}

	private static async Task<byte[]> ReadExactlyAsync(Stream Stream, int Count, CancellationToken CancellationToken)
	{
		byte[] buffer = new byte[Count];
		int offset = 0;
		while (offset < Count)
		{
			int read = await Stream.ReadAsync(buffer.AsMemory(offset, Count - offset), CancellationToken);
			if (read == 0)
			{
				throw new EndOfStreamException("The desktop closed the connection.");
			}
			offset += read;
		}
		return buffer;
	}

	private sealed class SessionCrypto
	{
		private readonly byte[] m_EncryptionKey;

		private readonly byte[] m_MacKey;

		private ulong m_SendSequence;

		private ulong m_ReceiveSequence;

		public SessionCrypto(byte[] Secret, byte[] ClientNonce, byte[] ServerNonce)
		{
			byte[] nonces = new byte[ClientNonce.Length + ServerNonce.Length];
			Buffer.BlockCopy(ClientNonce, 0, nonces, 0, ClientNonce.Length);
			Buffer.BlockCopy(ServerNonce, 0, nonces, ClientNonce.Length, ServerNonce.Length);
			m_EncryptionKey = Derive(Secret, "rws-sync-enc", nonces);
			m_MacKey = Derive(Secret, "rws-sync-mac", nonces);
		}

		private static byte[] Derive(byte[] Secret, string Label, byte[] Nonces)
		{
			using HMACSHA256 hmac = new(Secret);
			byte[] label = Encoding.ASCII.GetBytes(Label);
			byte[] material = new byte[label.Length + Nonces.Length];
			Buffer.BlockCopy(label, 0, material, 0, label.Length);
			Buffer.BlockCopy(Nonces, 0, material, label.Length, Nonces.Length);
			return hmac.ComputeHash(material);
		}

		private byte[] ComputeMac(bool FromServer, ulong Sequence, byte[] Iv, byte[] Ciphertext)
		{
			using HMACSHA256 hmac = new(m_MacKey);
			byte[] material = new byte[9 + Iv.Length + Ciphertext.Length];
			material[0] = FromServer ? (byte)1 : (byte)0;
			BinaryPrimitives.WriteUInt64BigEndian(material.AsSpan(1, 8), Sequence);
			Buffer.BlockCopy(Iv, 0, material, 9, Iv.Length);
			Buffer.BlockCopy(Ciphertext, 0, material, 9 + Iv.Length, Ciphertext.Length);
			return hmac.ComputeHash(material);
		}

		public byte[] Seal(byte[] Plaintext)
		{
			byte[] iv = RandomNumberGenerator.GetBytes(IvLength);
			byte[] ciphertext;
			using (Aes aes = Aes.Create())
			{
				aes.Key = m_EncryptionKey;
				aes.IV = iv;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				using ICryptoTransform encryptor = aes.CreateEncryptor();
				ciphertext = encryptor.TransformFinalBlock(Plaintext, 0, Plaintext.Length);
			}
			byte[] mac = ComputeMac(FromServer: false, m_SendSequence++, iv, ciphertext);
			byte[] body = new byte[iv.Length + ciphertext.Length + mac.Length];
			Buffer.BlockCopy(iv, 0, body, 0, iv.Length);
			Buffer.BlockCopy(ciphertext, 0, body, iv.Length, ciphertext.Length);
			Buffer.BlockCopy(mac, 0, body, iv.Length + ciphertext.Length, mac.Length);
			return body;
		}

		public byte[] Open(byte[] Body)
		{
			if (Body.Length < IvLength + 16 + MacLength || (Body.Length - IvLength - MacLength) % 16 != 0)
			{
				throw new CryptographicException("The desktop sent a malformed encrypted frame.");
			}
			byte[] iv = Body.AsSpan(0, IvLength).ToArray();
			byte[] ciphertext = Body.AsSpan(IvLength, Body.Length - IvLength - MacLength).ToArray();
			byte[] suppliedMac = Body.AsSpan(Body.Length - MacLength, MacLength).ToArray();
			byte[] expectedMac = ComputeMac(FromServer: true, m_ReceiveSequence, iv, ciphertext);
			if (!CryptographicOperations.FixedTimeEquals(suppliedMac, expectedMac))
			{
				throw new CryptographicException("The desktop frame authentication failed.");
			}
			m_ReceiveSequence++;
			using Aes aes = Aes.Create();
			aes.Key = m_EncryptionKey;
			aes.IV = iv;
			aes.Mode = CipherMode.CBC;
			aes.Padding = PaddingMode.PKCS7;
			using ICryptoTransform decryptor = aes.CreateDecryptor();
			return decryptor.TransformFinalBlock(ciphertext, 0, ciphertext.Length);
		}
	}
}
