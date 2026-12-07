using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

public class FastAESAlgorithmDotnet : IFastAESAlgorithm
{
	[MethodImpl((MethodImplOptions)8)]
	private static global::System.Security.Cryptography.SymmetricAlgorithm CreateCryptAlgorithm()
	{
		return global::System.Security.Cryptography.Aes.Create();
	}

	public int Encrypt(global::System.ReadOnlySpan<byte> plain, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		using (global::System.Security.Cryptography.SymmetricAlgorithm symmetricAlgorithm = CreateCryptAlgorithm())
		{
			int num = 0;
			num = 0;
			symmetricAlgorithm.Mode = mode;
			num = 0;
			symmetricAlgorithm.Padding = padding;
			num = 0;
			symmetricAlgorithm.Key = key;
			num = 0;
			symmetricAlgorithm.IV = iv;
			num = 0;
			global::System.Security.Cryptography.ICryptoTransform cryptoTransform = symmetricAlgorithm.CreateEncryptor();
			global::System.Exception ex2;
			try
			{
				num = Crypt(cryptoTransform, plain, output);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (cryptoTransform != null)
				{
					num = 0;
					cryptoTransform.Dispose();
					goto IL_010f;
				}
				num = 0;
				goto IL_010f;
			}
			if (cryptoTransform != null)
			{
				ex2 = null;
				cryptoTransform.Dispose();
			}
			else
			{
				ex2 = null;
			}
			IL_010f:
			if (ex2 != null)
			{
				throw ex2;
			}
			return num;
		}
	}

	public int Decrypt(global::System.ReadOnlySpan<byte> cipher, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		using (global::System.Security.Cryptography.SymmetricAlgorithm symmetricAlgorithm = CreateCryptAlgorithm())
		{
			int num = 0;
			num = 0;
			symmetricAlgorithm.Mode = mode;
			num = 0;
			symmetricAlgorithm.Padding = padding;
			num = 0;
			symmetricAlgorithm.Key = key;
			num = 0;
			symmetricAlgorithm.IV = iv;
			num = 0;
			global::System.Security.Cryptography.ICryptoTransform cryptoTransform = symmetricAlgorithm.CreateDecryptor();
			global::System.Exception ex2;
			try
			{
				num = Crypt(cryptoTransform, cipher, output);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (cryptoTransform != null)
				{
					num = 0;
					cryptoTransform.Dispose();
					goto IL_010f;
				}
				num = 0;
				goto IL_010f;
			}
			if (cryptoTransform != null)
			{
				ex2 = null;
				cryptoTransform.Dispose();
			}
			else
			{
				ex2 = null;
			}
			IL_010f:
			if (ex2 != null)
			{
				throw ex2;
			}
			return num;
		}
	}

	private unsafe static int Crypt(global::System.Security.Cryptography.ICryptoTransform transform, global::System.ReadOnlySpan<byte> input, byte[] output)
	{
		global::System.ReadOnlySpan<byte> readOnlySpan = input;
		if (readOnlySpan.IsEmpty)
		{
			return Crypt(transform, global::System.IO.Stream.Null, output);
		}
		global::System.ReadOnlySpan<byte> readOnlySpan2 = readOnlySpan;
		using global::System.IO.UnmanagedMemoryStream input2 = new global::System.IO.UnmanagedMemoryStream((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in readOnlySpan2.GetPinnableReference())), readOnlySpan2.Length);
		return Crypt(transform, input2, output);
	}

	private static int Crypt(global::System.Security.Cryptography.ICryptoTransform transform, global::System.IO.Stream input, byte[] output)
	{
		global::System.Security.Cryptography.CryptoStream cryptoStream = new global::System.Security.Cryptography.CryptoStream(input, transform, global::System.Security.Cryptography.CryptoStreamMode.Read);
		global::System.Exception ex;
		int result;
		try
		{
			int num = output.Length;
			int num2 = 0;
			while (true)
			{
				int num3 = cryptoStream.Read(output, num2, num - num2);
				if (num3 < 1)
				{
					ex = null;
					result = num3 + num2;
					break;
				}
				num = output.Length;
				if (num3 + num2 >= num)
				{
					ex = null;
					result = num3 + num2;
					break;
				}
				num2 = num3 + num2;
			}
		}
		catch (global::System.Exception ex2)
		{
			ex = ex2;
			if (cryptoStream == null)
			{
				result = 0;
				goto IL_011f;
			}
			result = 0;
		}
		((global::System.IDisposable)cryptoStream).Dispose();
		IL_011f:
		if (ex == null)
		{
			return result;
		}
		throw ex;
	}
}
