using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;

namespace CP
{
	public static class Base64Utility
	{
		public enum PaddingPolicy
		{
			Discard,
			Preserve
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static string Encode(byte[] bytes)
		{
			return global::System.Convert.ToBase64String(bytes);
		}

		public static string UrlSafeEncode(byte[] bytes, PaddingPolicy padding = PaddingPolicy.Discard)
		{
			string text = global::System.Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_');
			if (padding != PaddingPolicy.Discard)
			{
				return text;
			}
			return text.TrimEnd('=');
		}

		public static byte[] Decode(string encoded)
		{
			char[] array = encoded.ToCharArray();
			return global::System.Convert.FromBase64CharArray(array, 0, array.Length);
		}

		public static byte[] UrlSafeDecode(string encoded)
		{
			char[] array = new char[2];
			int num = array.Length;
			array[0] = '=';
			array[1] = '=';
			global::System.Collections.Generic.List<char> list = new global::System.Collections.Generic.List<char>(encoded.ToCharArray());
			int count = list.Count;
			if (count < 1)
			{
				long num2 = (uint)count;
			}
			else
			{
				int num3 = 0;
				while (true)
				{
					char value;
					if (list[num3] == '_')
					{
						value = '/';
					}
					else
					{
						if (list[num3] != '-')
						{
							goto IL_014a;
						}
						value = '+';
					}
					list[num3] = value;
					IL_014a:
					count = list.Count;
					if (num3 + 1 >= count)
					{
						break;
					}
					num3++;
				}
				long num2 = (uint)count;
			}
			int length = encoded.Length;
			if (length - (int)((uint)((length >= 0) ? length : (length + 3)) >> 2 << 2) != 3)
			{
				if (length - (int)((uint)((length >= 0) ? length : (length + 3)) >> 2 << 2) == 2)
				{
					list.AddRange(array);
				}
			}
			else
			{
				list.Add('=');
			}
			char[] array2 = list.ToArray();
			return global::System.Convert.FromBase64CharArray(array2, 0, array2.Length);
		}
	}
}
