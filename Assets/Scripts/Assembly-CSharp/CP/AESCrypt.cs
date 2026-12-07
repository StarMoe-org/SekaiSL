using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace CP
{
	public class AESCrypt
	{
		protected global::System.Security.Cryptography.AesManaged aesAlgo;

		public AESCrypt(byte[] key, byte[] iv = null, int keySize = 128, global::System.Security.Cryptography.CipherMode mode = global::System.Security.Cryptography.CipherMode.CBC, global::System.Security.Cryptography.PaddingMode padding = global::System.Security.Cryptography.PaddingMode.ISO10126)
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

		public AESCrypt(string key, byte[] iv = null, int keySize = 128, global::System.Security.Cryptography.CipherMode mode = global::System.Security.Cryptography.CipherMode.CBC, global::System.Security.Cryptography.PaddingMode padding = global::System.Security.Cryptography.PaddingMode.ISO10126)
			: this(TextUtility.StringToByteArray(key), iv, keySize, mode, padding)
		{
		}

		protected byte[] EncryptCore(byte[] plainTextBytes, int offset = 0)
		{
			global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream();
			byte[] result;
			global::System.Exception ex4;
			try
			{
				using (global::System.Security.Cryptography.CryptoStream output = new global::System.Security.Cryptography.CryptoStream(memoryStream, aesAlgo.CreateEncryptor(), global::System.Security.Cryptography.CryptoStreamMode.Write))
				{
					global::System.IO.BinaryWriter binaryWriter = new global::System.IO.BinaryWriter(output);
					global::System.Exception ex2;
					bool flag;
					try
					{
						binaryWriter.Write(plainTextBytes, offset, plainTextBytes.Length - offset);
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (binaryWriter != null)
						{
							flag = true;
							goto IL_00cd;
						}
						flag = true;
						goto IL_00dc;
					}
					ex2 = null;
					flag = false;
					goto IL_00cd;
					IL_00dc:
					if (ex2 != null)
					{
						throw ex2;
					}
					if (!flag)
					{
					}
					goto end_IL_0042;
					IL_00cd:
					((global::System.IDisposable)binaryWriter).Dispose();
					goto IL_00dc;
					end_IL_0042:;
				}
				result = memoryStream.ToArray();
			}
			catch (global::System.Exception ex3)
			{
				ex4 = ex3;
				if (memoryStream != null)
				{
					result = null;
					goto IL_0182;
				}
				result = null;
				goto IL_0191;
			}
			ex4 = null;
			goto IL_0182;
			IL_0191:
			if (ex4 == null)
			{
				return result;
			}
			throw ex4;
			IL_0182:
			((global::System.IDisposable)memoryStream).Dispose();
			goto IL_0191;
		}

		protected byte[] DecryptCore(global::System.IO.MemoryStream memoryStream, int offset)
		{
			byte[] array = new byte[(int)(memoryStream.Length & 0xFFFFFFFFL)];
			global::System.Security.Cryptography.ICryptoTransform transform = aesAlgo.CreateDecryptor();
			if (offset >= 1)
			{
				long num = memoryStream.Seek((uint)offset, global::System.IO.SeekOrigin.Begin);
			}
			int newSize;
			using (global::System.Security.Cryptography.CryptoStream input = new global::System.Security.Cryptography.CryptoStream(memoryStream, transform, global::System.Security.Cryptography.CryptoStreamMode.Read))
			{
				newSize = 0;
				newSize = 0;
				global::System.IO.BinaryReader binaryReader = new global::System.IO.BinaryReader(input);
				global::System.Exception ex2;
				bool flag;
				try
				{
					newSize = binaryReader.Read(array, 0, array.Length);
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (binaryReader != null)
					{
						flag = true;
						newSize = 0;
						goto IL_0142;
					}
					flag = true;
					newSize = 0;
					goto IL_0151;
				}
				ex2 = null;
				flag = false;
				goto IL_0142;
				IL_0151:
				if (ex2 != null)
				{
					throw ex2;
				}
				if (!flag)
				{
				}
				goto end_IL_0096;
				IL_0142:
				((global::System.IDisposable)binaryReader).Dispose();
				goto IL_0151;
				end_IL_0096:;
			}
			global::System.Array.Resize(ref array, newSize);
			return array;
		}

		protected byte[] DecryptCore(byte[] cipherTextBytes, int offset)
		{
			using global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream(cipherTextBytes);
			return DecryptCore(memoryStream, offset);
		}

		public byte[] Encrypt(byte[] plainTextBytes, int offset = 0)
		{
			try
			{
				return EncryptCore(plainTextBytes, offset);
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
				return EncryptCore(TextUtility.StringToByteArray(plainText, encoding));
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}

		public string DecryptText(global::System.IO.MemoryStream stream, int offset = 0, global::System.Text.Encoding encoding = null)
		{
			try
			{
				return TextUtility.ByteArrayToString(DecryptCore(stream, offset), 0, encoding);
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}

		public string DecryptText(byte[] cipherTextBytes, int offset = 0, global::System.Text.Encoding encoding = null)
		{
			try
			{
				return TextUtility.ByteArrayToString(DecryptCore(cipherTextBytes, offset), 0, encoding);
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}

		public byte[] DecryptBytes(global::System.IO.MemoryStream stream, int offset = 0)
		{
			try
			{
				return DecryptCore(stream, offset);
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
				return DecryptCore(cipherTextBytes, offset);
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}

		public global::System.Security.Cryptography.ICryptoTransform CreateDecryptor()
		{
			return aesAlgo.CreateDecryptor();
		}

		public global::System.Security.Cryptography.ICryptoTransform CreateEncryptor()
		{
			return aesAlgo.CreateEncryptor();
		}
	}
}
