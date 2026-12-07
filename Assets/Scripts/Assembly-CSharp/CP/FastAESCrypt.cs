using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace CP
{
	public class FastAESCrypt
	{
		protected global::System.Security.Cryptography.AesManaged aesAlgo;

		public FastAESCrypt(byte[] key, byte[] iv = null, int keySize = 128, global::System.Security.Cryptography.CipherMode mode = global::System.Security.Cryptography.CipherMode.CBC, global::System.Security.Cryptography.PaddingMode padding = global::System.Security.Cryptography.PaddingMode.PKCS7)
		{
			aesAlgo = new global::System.Security.Cryptography.AesManaged();
			aesAlgo.Mode = mode;
			aesAlgo.KeySize = keySize;
			aesAlgo.BlockSize = 128;
			aesAlgo.Padding = padding;
			int keySize2 = aesAlgo.KeySize;
			string text;
			string text2;
			if (key.Length == (int)((uint)((keySize2 >= 0) ? keySize2 : (keySize2 + 7)) >> 3 << 3) >> 3)
			{
				int blockSize = aesAlgo.BlockSize;
				int num = iv?.Length ?? key.Length;
				global::System.Security.Cryptography.AesManaged aesManaged = aesAlgo;
				if (num == (int)((uint)((blockSize >= 0) ? blockSize : (blockSize + 7)) >> 3 << 3) >> 3)
				{
					object obj = key.Clone();
					if (aesManaged == null)
					{
						throw new global::System.NullReferenceException();
					}
					byte[] array;
					if (obj != null)
					{
						array = obj as byte[];
						if (array == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						array = null;
					}
					aesManaged.Key = array;
					global::System.Security.Cryptography.AesManaged aesManaged2 = aesAlgo;
					object obj2 = ((iv != null) ? iv : key).Clone();
					if (aesManaged2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					byte[] array2;
					if (obj2 != null)
					{
						array2 = obj2 as byte[];
						if (array2 == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						array2 = null;
					}
					aesManaged2.IV = array2;
					return;
				}
				int blockSize2 = aesManaged.BlockSize;
				text = ((int)((uint)((blockSize2 >= 0) ? blockSize2 : (blockSize2 + 7)) >> 3 << 3) >> 3).ToString();
				text2 = "IV must be exactly ";
			}
			else
			{
				int keySize3 = aesAlgo.KeySize;
				text = ((int)((uint)((keySize3 >= 0) ? keySize3 : (keySize3 + 7)) >> 3 << 3) >> 3).ToString();
				text2 = "Key must be exactly ";
			}
			throw new global::System.ArgumentException(text2 + text + " bytes long!");
		}

		public FastAESCrypt(string key, byte[] iv = null, int keySize = 128, global::System.Security.Cryptography.CipherMode mode = global::System.Security.Cryptography.CipherMode.CBC, global::System.Security.Cryptography.PaddingMode padding = global::System.Security.Cryptography.PaddingMode.PKCS7)
			: this(TextUtility.StringToByteArray(key), iv, keySize, mode, padding)
		{
		}

		public byte[] Encrypt(byte[] plainBytes, int offset = 0)
		{
			try
			{
				global::System.ReadOnlySpan<byte> plain = plainBytes;
				global::System.Security.Cryptography.CipherMode mode = aesAlgo.Mode;
				global::System.Security.Cryptography.PaddingMode padding = aesAlgo.Padding;
				byte[] key = aesAlgo.Key;
				byte[] iV = aesAlgo.IV;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(FastAES).TypeHandle);
				return FastAES.Encrypt(plain, mode, padding, key, iV);
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}

		public byte[] Encrypt(byte[] plainBytes, int offset, int length)
		{
			try
			{
				global::System.ReadOnlySpan<byte> plain = plainBytes;
				global::System.Security.Cryptography.CipherMode mode = aesAlgo.Mode;
				global::System.Security.Cryptography.PaddingMode padding = aesAlgo.Padding;
				byte[] key = aesAlgo.Key;
				byte[] iV = aesAlgo.IV;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(FastAES).TypeHandle);
				return FastAES.Encrypt(plain, offset, length, mode, padding, key, iV);
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}

		public byte[] Encrypt(string plainText, global::System.Text.Encoding encoding = null)
		{
			try
			{
				global::System.ReadOnlySpan<byte> plain = TextUtility.StringToByteArray(plainText, encoding);
				global::System.Security.Cryptography.CipherMode mode = aesAlgo.Mode;
				global::System.Security.Cryptography.PaddingMode padding = aesAlgo.Padding;
				byte[] key = aesAlgo.Key;
				byte[] iV = aesAlgo.IV;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(FastAES).TypeHandle);
				return FastAES.Encrypt(plain, mode, padding, key, iV);
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}

		public byte[] DecryptBytes(byte[] cipherTextBytes, int offset = 0)
		{
			try
			{
				global::System.ReadOnlySpan<byte> cipher = cipherTextBytes;
				global::System.Security.Cryptography.CipherMode mode = aesAlgo.Mode;
				global::System.Security.Cryptography.PaddingMode padding = aesAlgo.Padding;
				int keySize = aesAlgo.KeySize;
				byte[] key = aesAlgo.Key;
				byte[] iV = aesAlgo.IV;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(FastAES).TypeHandle);
				return FastAES.Decrypt(cipher, mode, padding, keySize, key, iV);
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}
	}
}
