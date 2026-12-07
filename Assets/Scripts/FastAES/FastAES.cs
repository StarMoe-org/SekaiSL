using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

public class FastAES
{
	public static readonly string Version;

	private static readonly byte[] EmptyBytes;

	internal static readonly IFastAESAlgorithm _aesAlgorithm;

	static FastAES()
	{
		Version = "v1.3.1";
		EmptyBytes = global::System.Array.Empty<byte>();
		_aesAlgorithm = FastAESAlgorithmFactory.Create();
	}

	public static byte[] Encrypt(global::System.ReadOnlySpan<byte> plain, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv)
	{
		return Encrypt(plain, 0, plain.Length, mode, padding, key, iv);
	}

	public static byte[] Encrypt(global::System.ReadOnlySpan<byte> plain, int offset, int length, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv)
	{
		PooledByteArray pooledByteArray = default;
		pooledByteArray = new PooledByteArray(length + 16);
		global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(FastAES).TypeHandle);
		byte[] array;
		global::System.Exception ex2;
		try
		{
			int num = Encrypt(plain, offset, length, mode, padding, key, iv, pooledByteArray._Array);
			if ((uint)num >> 31 << 31 == 0)
			{
				array = new byte[num];
				global::System.Buffer.BlockCopy(pooledByteArray._Array, 0, array, 0, num);
				ex2 = null;
				goto IL_0107;
			}
		}
		catch (global::System.Exception ex)
		{
			ex2 = ex;
			array = null;
			goto IL_0107;
		}
		array = EmptyBytes;
		ex2 = null;
		IL_0107:
		pooledByteArray.Dispose();
		if (ex2 == null)
		{
			return array;
		}
		throw ex2;
	}

	public static int Encrypt(global::System.ReadOnlySpan<byte> plain, int offset, int length, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		if ((uint)plain.Length >= (uint)offset && (uint)(plain.Length - offset) >= (uint)length)
		{
			return Encrypt(plain.Slice(offset, length), mode, padding, key, iv, output);
		}
		throw new global::System.ArgumentOutOfRangeException();
	}

	public static int Encrypt(global::System.ReadOnlySpan<byte> plain, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		string paramName;
		if (key != null)
		{
			if (output != null)
			{
				if (padding == global::System.Security.Cryptography.PaddingMode.None && (long)(uint)(plain.Length & 0xF) != 0L)
				{
					throw new global::System.Security.Cryptography.CryptographicException($"When padding mode is None, length must be a multiple of {16}");
				}
				return _aesAlgorithm.Encrypt(plain, mode, padding, key, iv, output);
			}
			paramName = "\"output\" is null";
		}
		else
		{
			paramName = "\"key\" is null";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static byte[] Decrypt(global::System.ReadOnlySpan<byte> cipher, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, int keySize, byte[] key, byte[] iv)
	{
		return Decrypt(cipher, 0, cipher.Length, mode, padding, keySize, key, iv);
	}

	public static byte[] Decrypt(global::System.ReadOnlySpan<byte> cipher, int offset, int length, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, int keySize, byte[] key, byte[] iv)
	{
		PooledByteArray pooledByteArray = default;
		pooledByteArray = new PooledByteArray(length);
		global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(FastAES).TypeHandle);
		byte[] array;
		global::System.Exception ex2;
		try
		{
			int num = Decrypt(cipher, offset, length, mode, padding, keySize, key, iv, pooledByteArray._Array);
			if ((uint)num >> 31 << 31 == 0)
			{
				array = new byte[num];
				global::System.Buffer.BlockCopy(pooledByteArray._Array, 0, array, 0, num);
				ex2 = null;
				goto IL_0102;
			}
		}
		catch (global::System.Exception ex)
		{
			ex2 = ex;
			array = null;
			goto IL_0102;
		}
		array = EmptyBytes;
		ex2 = null;
		IL_0102:
		pooledByteArray.Dispose();
		if (ex2 == null)
		{
			return array;
		}
		throw ex2;
	}

	public static int Decrypt(global::System.ReadOnlySpan<byte> cipher, int offset, int length, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, int keySize, byte[] key, byte[] iv, byte[] output)
	{
		if ((uint)cipher.Length >= (uint)offset && (uint)(cipher.Length - offset) >= (uint)length)
		{
			return Decrypt(cipher.Slice(offset, length), mode, padding, 0, key, iv, output);
		}
		throw new global::System.ArgumentOutOfRangeException();
	}

	public static int Decrypt(global::System.ReadOnlySpan<byte> cipher, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, int keySize, byte[] key, byte[] iv, byte[] output)
	{
		string paramName;
		if (key != null)
		{
			global::System.ReadOnlySpan<byte> readOnlySpan = null;
			if (!(cipher == readOnlySpan))
			{
				if (output != null)
				{
					if ((cipher.Length & 0xF) == 0 && (padding != global::System.Security.Cryptography.PaddingMode.PKCS7 || cipher.Length != 0))
					{
						return _aesAlgorithm.Decrypt(cipher, mode, padding, key, iv, output);
					}
					throw new global::System.Security.Cryptography.CryptographicException($"length must be a multiple of {16}");
				}
				paramName = "\"output\" is null";
			}
			else
			{
				paramName = "\"cipher\" is null";
			}
		}
		else
		{
			paramName = "\"key\" is null";
		}
		throw new global::System.ArgumentNullException(paramName);
	}
}
