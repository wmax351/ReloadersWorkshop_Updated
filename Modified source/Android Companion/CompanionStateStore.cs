using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace ReloadersWorkShop.Companion;

internal sealed class CompanionStateStore
{
	private const string KeyName = "rws.companion.state-key";

	private static readonly byte[] sm_Magic = "RWSC1"u8.ToArray();

	private readonly string m_Path = Path.Combine(FileSystem.AppDataDirectory, "companion-state.bin");

	private readonly SemaphoreSlim m_Gate = new(1, 1);

	private static readonly JsonSerializerOptions sm_JsonOptions = new(JsonSerializerDefaults.Web);

	public async Task<CompanionState> LoadAsync()
	{
		await m_Gate.WaitAsync();
		try
		{
			if (!File.Exists(m_Path))
			{
				return new CompanionState();
			}
			byte[] encrypted = await File.ReadAllBytesAsync(m_Path);
			if (encrypted.Length < sm_Magic.Length + 12 + 16)
			{
				throw new InvalidDataException("Saved companion data is incomplete and cannot be decrypted.");
			}
			for (int i = 0; i < sm_Magic.Length; i++)
			{
				if (encrypted[i] != sm_Magic[i])
				{
					throw new InvalidDataException("Saved companion data has an unknown format.");
				}
			}
			byte[] key = await GetKeyAsync(fCreate: false);
			byte[] nonce = encrypted.AsSpan(sm_Magic.Length, 12).ToArray();
			byte[] tag = encrypted.AsSpan(sm_Magic.Length + 12, 16).ToArray();
			byte[] ciphertext = encrypted.AsSpan(sm_Magic.Length + 28).ToArray();
			byte[] plaintext = new byte[ciphertext.Length];
			using AesGcm aes = new(key, 16);
			aes.Decrypt(nonce, ciphertext, tag, plaintext, sm_Magic);
			return JsonSerializer.Deserialize<CompanionState>(plaintext, sm_JsonOptions)
				?? throw new InvalidDataException("Saved companion data is empty.");
		}
		finally
		{
			m_Gate.Release();
		}
	}

	public async Task SaveAsync(CompanionState State)
	{
		await m_Gate.WaitAsync();
		try
		{
			byte[] key = await GetKeyAsync(fCreate: true);
			byte[] plaintext = JsonSerializer.SerializeToUtf8Bytes(State, sm_JsonOptions);
			byte[] nonce = RandomNumberGenerator.GetBytes(12);
			byte[] ciphertext = new byte[plaintext.Length];
			byte[] tag = new byte[16];
			using (AesGcm aes = new(key, 16))
			{
				aes.Encrypt(nonce, plaintext, ciphertext, tag, sm_Magic);
			}
			byte[] encrypted = new byte[sm_Magic.Length + nonce.Length + tag.Length + ciphertext.Length];
			Buffer.BlockCopy(sm_Magic, 0, encrypted, 0, sm_Magic.Length);
			Buffer.BlockCopy(nonce, 0, encrypted, sm_Magic.Length, nonce.Length);
			Buffer.BlockCopy(tag, 0, encrypted, sm_Magic.Length + nonce.Length, tag.Length);
			Buffer.BlockCopy(ciphertext, 0, encrypted, sm_Magic.Length + nonce.Length + tag.Length, ciphertext.Length);
			Directory.CreateDirectory(Path.GetDirectoryName(m_Path)!);
			string tempPath = m_Path + ".tmp";
			try
			{
				await File.WriteAllBytesAsync(tempPath, encrypted);
				File.Move(tempPath, m_Path, overwrite: true);
			}
			finally
			{
				if (File.Exists(tempPath))
				{
					File.Delete(tempPath);
				}
			}
		}
		finally
		{
			m_Gate.Release();
		}
	}

	private static async Task<byte[]> GetKeyAsync(bool fCreate)
	{
		string? value;
		try
		{
			value = await SecureStorage.Default.GetAsync(KeyName);
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("Android secure storage is unavailable; saved companion data was not changed.", ex);
		}
		if (!string.IsNullOrEmpty(value))
		{
			byte[] existing;
			try
			{
				existing = Convert.FromBase64String(value);
			}
			catch (FormatException ex)
			{
				throw new InvalidDataException("The secure-storage key is invalid; saved companion data was not changed.", ex);
			}
			if (existing.Length != 32)
			{
				throw new InvalidDataException("The secure-storage key has the wrong length; saved companion data was not changed.");
			}
			return existing;
		}
		if (!fCreate)
		{
			throw new InvalidOperationException("The encryption key for saved companion data is missing. Do not clear the app's local files; review or restore them before pairing again.");
		}
		byte[] key = RandomNumberGenerator.GetBytes(32);
		try
		{
			await SecureStorage.Default.SetAsync(KeyName, Convert.ToBase64String(key));
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("Android secure storage could not save the local encryption key.", ex);
		}
		return key;
	}
}
