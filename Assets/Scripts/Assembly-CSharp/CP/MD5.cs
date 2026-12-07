using System.IO;
using System.Security.Cryptography;

namespace CP
{
	public class MD5
	{
		public const int HASH_LENGTH = 16;

		public static byte[] HashBytes(global::System.IO.MemoryStream stream)
		{
			return new global::System.Security.Cryptography.MD5CryptoServiceProvider().ComputeHash(stream);
		}

		public static byte[] HashBytes(byte[] bytes)
		{
			return new global::System.Security.Cryptography.MD5CryptoServiceProvider().ComputeHash(bytes);
		}

		public static string Hash(byte[] bytes)
		{
			return TextUtility.ByteArrayToHexString(HashBytes(bytes)).PadLeft(32, '0');
		}

		public static string Hash(string str)
		{
			return Hash(TextUtility.StringToByteArray(str));
		}
	}
}
