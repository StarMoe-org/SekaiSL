using System;
using System.Text;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	internal static class StringPluginExtensions
	{
		public static readonly char[] ScrambledCharsAll;

		public static readonly char[] ScrambledCharsUppercase;

		public static readonly char[] ScrambledCharsLowercase;

		public static readonly char[] ScrambledCharsNumerals;

		private static int _lastRndSeed;

		static StringPluginExtensions()
		{
			ScrambledCharsAll = new char[60]
			{
				'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J',
				'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T',
				'U', 'V', 'X', 'Y', 'Z', 'a', 'b', 'c', 'd', 'e',
				'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o',
				'p', 'q', 'r', 's', 't', 'u', 'v', 'x', 'y', 'z',
				'1', '2', '3', '4', '5', '6', '7', '8', '9', '0'
			};
			ScrambledCharsUppercase = new char[25]
			{
				'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J',
				'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T',
				'U', 'V', 'X', 'Y', 'Z'
			};
			ScrambledCharsLowercase = new char[25]
			{
				'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j',
				'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't',
				'u', 'v', 'x', 'y', 'z'
			};
			ScrambledCharsNumerals = new char[10] { '1', '2', '3', '4', '5', '6', '7', '8', '9', '0' };
			ScrambledCharsAll.ScrambleChars();
			ScrambledCharsUppercase.ScrambleChars();
			ScrambledCharsLowercase.ScrambleChars();
			ScrambledCharsNumerals.ScrambleChars();
		}

		internal static void ScrambleChars(this char[] chars)
		{
			int num = chars.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				char c = chars[(nint)num2];
				int num4 = UnityEngine.Random.Range(num3, num);
				int num5 = chars.Length;
				if ((uint)num4 >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num2 >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				chars[(nint)num2] = chars[num4];
				chars[num4] = c;
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		internal static global::System.Text.StringBuilder AppendScrambledChars(this global::System.Text.StringBuilder buffer, int length, char[] chars)
		{
			if (length >= 1)
			{
				int num = chars.Length;
				int num2;
				for (num2 = _lastRndSeed; num2 == _lastRndSeed; num2 = UnityEngine.Random.Range(0, num))
				{
				}
				_lastRndSeed = num2;
				int num3 = length;
				while (true)
				{
					int num4 = chars.Length;
					if ((uint)((num2 < num) ? num2 : 0) >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (buffer == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::System.Text.StringBuilder stringBuilder = buffer.Append(chars[(num2 < num) ? num2 : 0]);
					if (num3 == 1)
					{
						break;
					}
					int num5 = ((num2 < num) ? num2 : 0) + 1;
					num3 += -1;
					num2 = num5;
				}
				return buffer;
			}
			return buffer;
		}
	}
}
