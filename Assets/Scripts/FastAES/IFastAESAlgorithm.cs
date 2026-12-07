using System;
using System.Security.Cryptography;

internal interface IFastAESAlgorithm
{
	int Encrypt(global::System.ReadOnlySpan<byte> plain, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output);

	int Decrypt(global::System.ReadOnlySpan<byte> cipher, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output);
}
