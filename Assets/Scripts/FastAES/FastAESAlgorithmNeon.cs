using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

public class FastAESAlgorithmNeon : IFastAESAlgorithm
{
	private delegate int Encryptor(global::System.IntPtr output, uint outputLength, global::System.IntPtr input, uint inputLength, byte[] key, uint keyLength, byte[] iv, global::System.Security.Cryptography.PaddingMode padding);

	private delegate int Decryptor(global::System.IntPtr output, global::System.IntPtr input, uint inputLength, byte[] key, uint keyLength, byte[] iv, global::System.Security.Cryptography.PaddingMode padding);

	private static bool? s_isCpuSupported;

	public static bool IsSupported => IsCpuSupported;

	internal static bool IsCpuSupported
	{
		get
		{
			if (!((bool?)s_isCpuSupported).HasValue)
			{
				bool? flag;
				try
				{
					bool value = is_cpu_supported();
					flag = null;
					flag = value;
				}
				catch (global::System.Exception ex)
				{
					if (!(ex is global::System.DllNotFoundException))
					{
						throw ex;
					}
					flag = null;
					flag = false;
				}
				s_isCpuSupported = flag;
			}
			return s_isCpuSupported.Value;
		}
	}

	[global::System.Runtime.InteropServices.DllImportAttribute("FastAES", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private static extern bool is_cpu_supported();

	[global::System.Runtime.InteropServices.DllImportAttribute("FastAES", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private static extern int AES_CBC_decrypt_Native(global::System.IntPtr output, global::System.IntPtr input, uint length, byte[] key, uint keyLength, byte[] iv, global::System.Security.Cryptography.PaddingMode padding);

	[global::System.Runtime.InteropServices.DllImportAttribute("FastAES", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private static extern int AES_CBC_encrypt_Native(global::System.IntPtr output, uint outputLength, global::System.IntPtr input, uint inputLength, byte[] key, uint keyLength, byte[] iv, global::System.Security.Cryptography.PaddingMode padding);

	[global::System.Runtime.InteropServices.DllImportAttribute("FastAES", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private static extern int AES_ECB_decrypt_Native(global::System.IntPtr output, global::System.IntPtr input, uint length, byte[] key, uint keyLength, byte[] iv, global::System.Security.Cryptography.PaddingMode padding);

	[global::System.Runtime.InteropServices.DllImportAttribute("FastAES", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private static extern int AES_ECB_encrypt_Native(global::System.IntPtr output, uint outputLength, global::System.IntPtr input, uint inputLength, byte[] key, uint keyLength, byte[] iv, global::System.Security.Cryptography.PaddingMode padding);

	[MethodImpl((MethodImplOptions)256)]
	private unsafe static int Encrypt(Encryptor encryptor, global::System.ReadOnlySpan<byte> plain, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		global::System.ReadOnlySpan<byte> readOnlySpan = plain;
		ref readonly byte reference = ref readOnlySpan.GetPinnableReference();
		int outputLength = output.Length;
		int keyLength = key.Length;
		int result;
		fixed (byte* ptr = output)
		{
			result = encryptor((nint)ptr, (uint)outputLength, (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), (uint)readOnlySpan.Length, key, (uint)keyLength, iv, padding);
		}
		return result;
	}

	[MethodImpl((MethodImplOptions)256)]
	private unsafe static int Decrypt(Decryptor decryptor, global::System.ReadOnlySpan<byte> cipher, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		global::System.ReadOnlySpan<byte> readOnlySpan = cipher;
		ref readonly byte reference = ref readOnlySpan.GetPinnableReference();
		int keyLength = key.Length;
		int result;
		fixed (byte* ptr = output)
		{
			result = decryptor((nint)ptr, (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), (uint)readOnlySpan.Length, key, (uint)keyLength, iv, padding);
		}
		return result;
	}

	public unsafe int Encrypt(global::System.ReadOnlySpan<byte> plain, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		if (IsCpuSupported)
		{
			Encryptor encryptor = mode switch
			{
				global::System.Security.Cryptography.CipherMode.CBC => (Encryptor)AES_CBC_encrypt_Native, 
				global::System.Security.Cryptography.CipherMode.ECB => AES_ECB_encrypt_Native, 
				_ => throw new global::System.NotSupportedException($"{mode} isn't supported by FastAES"), 
			};
			global::System.ReadOnlySpan<byte> readOnlySpan = plain;
			ref readonly byte reference = ref readOnlySpan.GetPinnableReference();
			int outputLength = output.Length;
			int keyLength = key.Length;
			int result;
			fixed (byte* ptr = output)
			{
				result = encryptor((nint)ptr, (uint)outputLength, (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), (uint)readOnlySpan.Length, key, (uint)keyLength, iv, padding);
			}
			return result;
		}
		throw new global::System.PlatformNotSupportedException();
	}

	public unsafe int Decrypt(global::System.ReadOnlySpan<byte> cipher, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		if (IsCpuSupported)
		{
			Decryptor decryptor = mode switch
			{
				global::System.Security.Cryptography.CipherMode.CBC => (Decryptor)AES_CBC_decrypt_Native, 
				global::System.Security.Cryptography.CipherMode.ECB => AES_ECB_decrypt_Native, 
				_ => throw new global::System.NotSupportedException($"{mode} isn't supported by FastAES"), 
			};
			global::System.ReadOnlySpan<byte> readOnlySpan = cipher;
			ref readonly byte reference = ref readOnlySpan.GetPinnableReference();
			int keyLength = key.Length;
			int result;
			fixed (byte* ptr = output)
			{
				result = decryptor((nint)ptr, (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), (uint)readOnlySpan.Length, key, (uint)keyLength, iv, padding);
			}
			return result;
		}
		throw new global::System.PlatformNotSupportedException();
	}
}
