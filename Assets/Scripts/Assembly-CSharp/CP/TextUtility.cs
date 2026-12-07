using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Beebyte.Obfuscator;

namespace CP
{
	public class TextUtility
	{
		public static string ByteArrayToHexString(byte[] bytes, int offset = 0)
		{
			int num = bytes.Length;
			string text = string.Empty;
			if (num > offset)
			{
				int num2 = offset;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					text += global::System.Convert.ToString(bytes[(nint)(offset + num3)], 16).PadLeft(2, '0');
					num = bytes.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
				return text;
			}
			return text;
		}

		public static byte[] HexStringToByteArray(string hexString)
		{
			int length = hexString.Length;
			byte[] array;
			if ((length & 1) == 0)
			{
				array = new byte[(int)((uint)((length < 0) ? (length + 1) : length) >> 1 << 1) >> 1];
				if (length >= 2)
				{
					int num = 0;
					long num2 = 0L;
					int num3 = -32;
					while (true)
					{
						byte b = global::System.Convert.ToByte(hexString.Substring(num, 2), 16);
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)(num3 + 32L)] = b;
						if ((uint)((int)((uint)((length < 0) ? (length + 1) : length) >> 1 << 1) >> 1) == num2 + 1L)
						{
							break;
						}
						num += 2;
						num2++;
						num3++;
					}
				}
			}
			else
			{
				array = null;
			}
			return array;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static string ByteArrayToString(byte[] bytes, int offset = 0, global::System.Text.Encoding encoding = null)
		{
			if (encoding == null)
			{
				return global::System.Text.Encoding.UTF8.GetString(bytes, offset, bytes.Length - offset);
			}
			return encoding.GetString(bytes, offset, bytes.Length - offset);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static byte[] StringToByteArray(string text, global::System.Text.Encoding encoding = null)
		{
			global::System.Text.Encoding encoding2 = ((encoding == null) ? global::System.Text.Encoding.UTF8 : encoding);
			if (string.IsNullOrEmpty(text))
			{
				return global::System.Array.Empty<byte>();
			}
			return encoding2.GetBytes(text);
		}

		public static bool ByteArraysEqual(byte[] b1, byte[] b2)
		{
			if (b1 != b2)
			{
				if (b1 == null)
				{
					return false;
				}
				if (b2 == null)
				{
					return false;
				}
				int num = b1.Length;
				if (num == b2.Length)
				{
					if (num < 1)
					{
						return true;
					}
					int num2 = 0;
					long num3 = 0L;
					byte b3;
					byte b4;
					while (true)
					{
						if (0 - num + num2 == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						b3 = b1[(nint)num3];
						b4 = b2[(nint)num3];
						if (0 - num + num2 == -1)
						{
							return b3 == b4;
						}
						if (b3 != b4)
						{
							break;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
					return b3 == b4;
				}
				return false;
			}
			return true;
		}

		public static byte[] CombineArrays(byte[] first, byte[] second)
		{
			int num = first.Length;
			byte[] array = new byte[second.Length + num];
			global::System.Buffer.BlockCopy(first, 0, array, 0, first.Length);
			global::System.Buffer.BlockCopy(second, 0, array, first.Length, second.Length);
			return array;
		}

		public static string GetFirstLine(string original)
		{
			return original.Split(new string[1] { global::System.Environment.NewLine }, global::System.StringSplitOptions.None)[0];
		}

		public static string RemoveSurrogateString(string val)
		{
			if (string.IsNullOrEmpty(val))
			{
				return val;
			}
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			if (val.Length >= 1)
			{
				int num = 0;
				while (true)
				{
					if (!char.IsSurrogate(val[num]))
					{
						global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(val[num]);
					}
					if (num + 1 >= val.Length)
					{
						break;
					}
					num++;
				}
				return stringBuilder.ToString();
			}
			return stringBuilder.ToString();
		}

		public static uint StringToUint(string source)
		{
			if (uint.TryParse(source, out var result))
			{
				return uint.Parse(source);
			}
			LogUtility.LogError("StringToInt:Error" + source);
			return result;
		}

		public static int StringToInt(string source)
		{
			if (int.TryParse(source, out var result))
			{
				return int.Parse(source);
			}
			LogUtility.LogError("StringToInt:Error" + source);
			return result;
		}

		public static long StringToLong(string source)
		{
			if (!long.TryParse(source, out var result))
			{
				LogUtility.LogError("StringToLong:Error" + source);
			}
			return result;
		}

		public static float StringToFloat(string source)
		{
			if (float.TryParse(source, out var result))
			{
				return float.Parse(source);
			}
			LogUtility.LogError("StringToFloat:Error" + source);
			return result;
		}

		public static global::System.Collections.Generic.List<string[]> ParseCSV(string csvText)
		{
			global::System.IO.StringReader stringReader = new global::System.IO.StringReader(csvText);
			global::System.Collections.Generic.List<string[]> list = new global::System.Collections.Generic.List<string[]>();
			if ((uint)stringReader.Peek() >> 31 << 31 == 0)
			{
				do
				{
					list.Add(stringReader.ReadLine().Split(','));
				}
				while ((uint)stringReader.Peek() >> 31 << 31 == 0);
				return list;
			}
			return list;
		}

		public static T StringToEnum<T>(string text, T defaultValue = default(T), bool ignoreCase = false) where T : struct, global::System.Enum
		{
			T result = default;
			if (!global::System.Enum.TryParse<T>(text, out result))
			{
				LogUtility.LogError("文字列の変換に失敗しました " + text);
				result = defaultValue;
			}
			return result;
		}

		public static string[] SubstringAtCount(string text, int count)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			int length = text.Length;
			int num;
			if (global::System.Math.Ceiling((double)length / (double)count) == double.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				double num2 = global::System.Math.Ceiling((double)length / (double)count);
				num = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
			}
			if (num >= 1)
			{
				int num3;
				if (global::System.Math.Ceiling((double)length / (double)count) == double.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					double num4 = global::System.Math.Ceiling((double)length / (double)count);
					num3 = ((num4 == num4) ? ((!(num4 < 2147483648.0)) ? int.MaxValue : ((num4 > -2147483648.0) ? ((int)num4) : int.MinValue)) : 0);
				}
				int num5 = num3;
				int num6 = 0;
				while (true)
				{
					int length2 = text.Length;
					if (length2 <= num6)
					{
						break;
					}
					list.Add((length2 >= count + num6) ? text.Substring(num6, count) : text.Substring(num6));
					if (num5 == 1)
					{
						break;
					}
					num6 += count;
					num5 += -1;
				}
			}
			return list.ToArray();
		}

		public static bool IsAlphaNumeric(string text)
		{
			return !global::System.Text.RegularExpressions.Regex.IsMatch(text, "[^a-zA-z0-9]");
		}

		public static bool CheckLength(string text, int min, int max)
		{
			int length = text.Length;
			if (length < min)
			{
				return false;
			}
			return length <= max;
		}

		public static string JsonFormat(string json)
		{
			if (string.IsNullOrEmpty(json))
			{
				return json;
			}
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			int num = 0;
			int num2 = 0;
			bool flag = false;
			int num3 = 0;
			long num4 = 0L;
			while (true)
			{
				if (num != 0 && json[num] == '"')
				{
					flag = ((json[num + -1] != '\\') ? (!flag) : flag);
				}
				if (!flag)
				{
					int num5;
					if (json[num] != '{' && json[num] != '[')
					{
						if (json[num] == '}' || json[num] == ']')
						{
							num5 = 0;
							num4 = (uint)(num3 + -1);
							num3 += -1;
							goto IL_02e8;
						}
						if (json.Length <= num || json[num] != ',' || json[num + 1] != '"')
						{
							goto IL_0380;
						}
					}
					else
					{
						num4 = (uint)(num3 + 1);
						num3++;
					}
					num5 = 1;
					IL_02e8:
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendLine(json.Substring(num2, num5 + num - num2));
					global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(new string(' ', (int)(num4 & 0x3FFFFFFFL) << 2));
					num2 = num5 + num;
				}
				IL_0380:
				if (json.Length <= num + 1)
				{
					break;
				}
				num++;
			}
			global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append(json.Substring(num2));
			return stringBuilder.ToString();
		}

		public static string ConvertBreakLineToSpace(string text)
		{
			return text.Replace("\n", " ");
		}

		public static string FormatText(string text, params object[] args)
		{
			try
			{
				return string.Format(text, args);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.ArgumentNullException)
				{
					LogUtility.LogError($"FormatText:Error\n{ex}");
					return string.Empty;
				}
				throw ex;
			}
		}

		public static void Intern(ref string target)
		{
			if (!string.IsNullOrEmpty(target))
			{
				target = string.Intern(target);
			}
		}
	}
}
