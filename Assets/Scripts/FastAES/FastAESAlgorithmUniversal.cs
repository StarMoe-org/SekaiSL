using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using UnityEngine.Scripting;

public class FastAESAlgorithmUniversal : IFastAESAlgorithm
{
	private class Transform
	{
		[global::UnityEngine.Scripting.PreserveAttribute]
		private static global::System.Delegate _onErrorDelegateReference;
	}

	private static bool? _isSupported;

	public static bool IsSupported
	{
		get
		{
			bool valueOrDefault = (bool?)_isSupported == true;
			bool flag;
			if (((bool?)_isSupported).HasValue)
			{
				flag = valueOrDefault;
			}
			else
			{
				flag = CheckIsSupported();
				bool? flag2 = null;
				_isSupported = flag;
			}
			return flag;
		}
	}

	private static bool CheckIsSupported()
	{
		int num;
		try
		{
			num = is_supported();
		}
		catch (global::System.Exception ex)
		{
			if (ex is global::System.DllNotFoundException)
			{
				return false;
			}
			throw ex;
		}
		return num != 0;
	}

	[global::System.Runtime.InteropServices.DllImportAttribute("libfastaes_universal", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private static extern int is_supported();

	[global::System.Runtime.InteropServices.DllImportAttribute("libfastaes_universal", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private unsafe static extern int encrypt(byte* output, global::System.IntPtr outputLength, byte* input, global::System.IntPtr inputLength, global::System.Security.Cryptography.PaddingMode padding, global::System.Security.Cryptography.CipherMode cipherMode, byte* key, global::System.IntPtr keyLength, byte* iv);

	[global::System.Runtime.InteropServices.DllImportAttribute("libfastaes_universal", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private unsafe static extern int decrypt(byte* output, global::System.IntPtr outputLength, byte* input, global::System.IntPtr inputLength, global::System.Security.Cryptography.PaddingMode padding, global::System.Security.Cryptography.CipherMode cipherMode, byte* key, global::System.IntPtr keyLength, byte* iv);

	public unsafe int Encrypt(global::System.ReadOnlySpan<byte> plain, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		//The blocks IL_0228, IL_0238, IL_023c, IL_0266, IL_0280 are reachable both inside and outside the pinned region starting at IL_00de. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_0274, IL_0280, IL_02d6, IL_02db, IL_02e0, IL_02e4 are reachable both inside and outside the pinned region starting at IL_0096. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_0280, IL_02d6, IL_02db, IL_02e0, IL_02e4 are reachable both inside and outside the pinned region starting at IL_01b0. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_02d6, IL_02db, IL_02e0, IL_02e4 are reachable both inside and outside the pinned region starting at IL_0132. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		global::System.ReadOnlySpan<byte> readOnlySpan;
		byte referenceHolder = default;
		ref readonly byte reference = ref referenceHolder;
		byte[] array;
		int result;
		if (IsSupported)
		{
			readOnlySpan = plain;
			reference = ref readOnlySpan.GetPinnableReference();
			if (output != null)
			{
				if (key == null)
				{
					goto IL_0081;
				}
			}
			else if (key == null)
			{
				goto IL_0081;
			}
			if (iv != null)
			{
				fixed (byte* ptr = output)
				{
					fixed (byte* ptr2 = key)
					{
						byte* key2 = ptr2;
						byte* output2 = ptr;
						int num = iv.Length;
						array = iv;
						fixed (byte* ptr3 = array)
						{
							byte* iv2 = ptr3;
							int num2 = output.Length;
							result = encrypt(output: output2, outputLength: (global::System.IntPtr)num2, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
						}
					}
					return result;
				}
			}
			fixed (byte* ptr4 = output)
			{
				fixed (byte* ptr5 = key)
				{
					byte* key2 = ptr5;
					byte* output2 = ptr4;
					byte* iv2 = null;
					int num2 = output.Length;
					result = encrypt(output: output2, outputLength: (global::System.IntPtr)num2, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
				}
				return result;
			}
		}
		throw new global::System.PlatformNotSupportedException();
		IL_0081:
		if (iv == null)
		{
			fixed (byte* ptr6 = output)
			{
				byte* key2 = null;
				byte* output2 = ptr6;
				byte* iv2 = null;
				int num2 = output.Length;
				result = encrypt(output: output2, outputLength: (global::System.IntPtr)num2, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
				return result;
			}
		}
		fixed (byte* ptr7 = output)
		{
			byte* key2 = null;
			byte* output2 = ptr7;
			int num = iv.Length;
			array = iv;
			fixed (byte* ptr3 = array)
			{
				byte* iv2 = ptr3;
				int num2 = output.Length;
				result = encrypt(output: output2, outputLength: (global::System.IntPtr)num2, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
			}
		}
		return result;
	}

	public unsafe int Decrypt(global::System.ReadOnlySpan<byte> cipher, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		//The blocks IL_0228, IL_0238, IL_023c, IL_0266, IL_0280 are reachable both inside and outside the pinned region starting at IL_00de. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_0274, IL_0280, IL_02d6, IL_02db, IL_02e0, IL_02e4 are reachable both inside and outside the pinned region starting at IL_0096. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_0280, IL_02d6, IL_02db, IL_02e0, IL_02e4 are reachable both inside and outside the pinned region starting at IL_01b0. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_02d6, IL_02db, IL_02e0, IL_02e4 are reachable both inside and outside the pinned region starting at IL_0132. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		global::System.ReadOnlySpan<byte> readOnlySpan;
		byte referenceHolder = default;
		ref readonly byte reference = ref referenceHolder;
		byte[] array;
		int result;
		if (IsSupported)
		{
			readOnlySpan = cipher;
			reference = ref readOnlySpan.GetPinnableReference();
			if (output != null)
			{
				if (key == null)
				{
					goto IL_0081;
				}
			}
			else if (key == null)
			{
				goto IL_0081;
			}
			if (iv != null)
			{
				fixed (byte* ptr = output)
				{
					fixed (byte* ptr2 = key)
					{
						byte* key2 = ptr2;
						byte* output2 = ptr;
						int num = iv.Length;
						array = iv;
						fixed (byte* ptr3 = array)
						{
							byte* iv2 = ptr3;
							int num2 = output.Length;
							result = decrypt(output: output2, outputLength: (global::System.IntPtr)num2, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
						}
					}
					return result;
				}
			}
			fixed (byte* ptr4 = output)
			{
				fixed (byte* ptr5 = key)
				{
					byte* key2 = ptr5;
					byte* output2 = ptr4;
					byte* iv2 = null;
					int num2 = output.Length;
					result = decrypt(output: output2, outputLength: (global::System.IntPtr)num2, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
				}
				return result;
			}
		}
		throw new global::System.PlatformNotSupportedException();
		IL_0081:
		if (iv == null)
		{
			fixed (byte* ptr6 = output)
			{
				byte* key2 = null;
				byte* output2 = ptr6;
				byte* iv2 = null;
				int num2 = output.Length;
				result = decrypt(output: output2, outputLength: (global::System.IntPtr)num2, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
				return result;
			}
		}
		fixed (byte* ptr7 = output)
		{
			byte* key2 = null;
			byte* output2 = ptr7;
			int num = iv.Length;
			array = iv;
			fixed (byte* ptr3 = array)
			{
				byte* iv2 = ptr3;
				int num2 = output.Length;
				result = decrypt(output: output2, outputLength: (global::System.IntPtr)num2, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
			}
		}
		return result;
	}
}
