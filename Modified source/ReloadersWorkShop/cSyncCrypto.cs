using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ReloadersWorkShop;

// Encrypt-then-MAC framing for the companion protocol. Session keys derive from the 128-bit pairing secret and
// per-connection nonces; each frame carries a direction and sequence number so replayed or reordered frames fail.
public sealed class cSyncCrypto
{
	public const int NonceLength = 16;

	public const int SecretLength = 16;

	public const int MaxClientFrame = 1 << 20;

	public const int MaxServerFrame = 16 << 20;

	private const int IVLength = 16;

	private const int MacLength = 32;

	private readonly byte[] m_EncKey;

	private readonly byte[] m_MacKey;

	private readonly bool m_fServer;

	private ulong m_SendSeq;

	private ulong m_RecvSeq;

	public cSyncCrypto(byte[] Secret, byte[] ClientNonce, byte[] ServerNonce, bool fServer)
	{
		if (Secret == null || Secret.Length != SecretLength || ClientNonce == null || ClientNonce.Length != NonceLength || ServerNonce == null || ServerNonce.Length != NonceLength)
		{
			throw new ArgumentException("Invalid key material.");
		}
		m_fServer = fServer;
		byte[] nonces = new byte[NonceLength * 2];
		Buffer.BlockCopy(ClientNonce, 0, nonces, 0, NonceLength);
		Buffer.BlockCopy(ServerNonce, 0, nonces, NonceLength, NonceLength);
		m_EncKey = Derive(Secret, "rws-sync-enc", nonces);
		m_MacKey = Derive(Secret, "rws-sync-mac", nonces);
	}

	public static byte[] NewSecret()
	{
		return RandomBytes(SecretLength);
	}

	public static byte[] RandomBytes(int Length)
	{
		byte[] array = new byte[Length];
		using RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
		randomNumberGenerator.GetBytes(array);
		return array;
	}

	private static byte[] Derive(byte[] Secret, string Label, byte[] Nonces)
	{
		using HMACSHA256 hMACSHA = new HMACSHA256(Secret);
		byte[] bytes = Encoding.ASCII.GetBytes(Label);
		byte[] array = new byte[bytes.Length + Nonces.Length];
		Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
		Buffer.BlockCopy(Nonces, 0, array, bytes.Length, Nonces.Length);
		return hMACSHA.ComputeHash(array);
	}

	private byte[] ComputeMac(bool fFromServer, ulong Sequence, byte[] IV, byte[] Cipher)
	{
		using HMACSHA256 hMACSHA = new HMACSHA256(m_MacKey);
		byte[] array = new byte[9 + IV.Length + Cipher.Length];
		array[0] = (byte)(fFromServer ? 1 : 0);
		for (int i = 0; i < 8; i++)
		{
			array[1 + i] = (byte)(Sequence >> 56 - 8 * i);
		}
		Buffer.BlockCopy(IV, 0, array, 9, IV.Length);
		Buffer.BlockCopy(Cipher, 0, array, 9 + IV.Length, Cipher.Length);
		return hMACSHA.ComputeHash(array);
	}

	// Returns the body that follows the 4-byte length prefix: IV | ciphertext | MAC.
	public byte[] Seal(byte[] Plain)
	{
		byte[] array = RandomBytes(IVLength);
		byte[] array2;
		using (Aes aes = Aes.Create())
		{
			aes.Key = m_EncKey;
			aes.IV = array;
			aes.Mode = CipherMode.CBC;
			aes.Padding = PaddingMode.PKCS7;
			using ICryptoTransform cryptoTransform = aes.CreateEncryptor();
			array2 = cryptoTransform.TransformFinalBlock(Plain, 0, Plain.Length);
		}
		byte[] array3 = ComputeMac(m_fServer, m_SendSeq++, array, array2);
		byte[] array4 = new byte[array.Length + array2.Length + array3.Length];
		Buffer.BlockCopy(array, 0, array4, 0, array.Length);
		Buffer.BlockCopy(array2, 0, array4, array.Length, array2.Length);
		Buffer.BlockCopy(array3, 0, array4, array.Length + array2.Length, array3.Length);
		return array4;
	}

	// Throws CryptographicException for any tampered, replayed, reordered or malformed frame.
	public byte[] Open(byte[] Body)
	{
		if (Body == null || Body.Length < IVLength + 16 + MacLength || (Body.Length - IVLength - MacLength) % 16 != 0)
		{
			throw new CryptographicException("Malformed frame.");
		}
		byte[] array = new byte[IVLength];
		byte[] array2 = new byte[Body.Length - IVLength - MacLength];
		byte[] array3 = new byte[MacLength];
		Buffer.BlockCopy(Body, 0, array, 0, IVLength);
		Buffer.BlockCopy(Body, IVLength, array2, 0, array2.Length);
		Buffer.BlockCopy(Body, IVLength + array2.Length, array3, 0, MacLength);
		byte[] b = ComputeMac(!m_fServer, m_RecvSeq, array, array2);
		int num = 0;
		for (int i = 0; i < MacLength; i++)
		{
			num |= array3[i] ^ b[i];
		}
		if (num != 0)
		{
			throw new CryptographicException("Authentication failed.");
		}
		m_RecvSeq++;
		using Aes aes = Aes.Create();
		aes.Key = m_EncKey;
		aes.IV = array;
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		using ICryptoTransform cryptoTransform = aes.CreateDecryptor();
		return cryptoTransform.TransformFinalBlock(array2, 0, array2.Length);
	}

	public static void WriteFrame(Stream Stream, byte[] Body)
	{
		byte[] array = new byte[4]
		{
			(byte)(Body.Length >> 24),
			(byte)(Body.Length >> 16),
			(byte)(Body.Length >> 8),
			(byte)Body.Length
		};
		Stream.Write(array, 0, 4);
		Stream.Write(Body, 0, Body.Length);
		Stream.Flush();
	}

	public static byte[] ReadFrame(Stream Stream, int MaxLength)
	{
		byte[] array = ReadExactly(Stream, 4);
		int num = (array[0] << 24) | (array[1] << 16) | (array[2] << 8) | array[3];
		if (num <= 0 || num > MaxLength)
		{
			throw new InvalidDataException("Frame length out of range.");
		}
		return ReadExactly(Stream, num);
	}

	public static byte[] ReadExactly(Stream Stream, int Count)
	{
		byte[] array = new byte[Count];
		int num = 0;
		while (num < Count)
		{
			int num2 = Stream.Read(array, num, Count - num);
			if (num2 <= 0)
			{
				throw new EndOfStreamException();
			}
			num += num2;
		}
		return array;
	}
}
