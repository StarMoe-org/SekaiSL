using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

internal class FastAESAlgorithmCCCrypt : IFastAESAlgorithm
{
	private enum Operation : uint
	{
		Encrypt,
		Decrypt
	}

	public static bool IsSupported => false;

	[MethodImpl((MethodImplOptions)256)]
	private static int Crypt(Operation op, global::System.ReadOnlySpan<byte> input, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		throw new global::System.PlatformNotSupportedException();
	}

	public int Encrypt(global::System.ReadOnlySpan<byte> plain, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		throw new global::System.PlatformNotSupportedException();
	}

	public int Decrypt(global::System.ReadOnlySpan<byte> cipher, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		throw new global::System.PlatformNotSupportedException();
	}
}
