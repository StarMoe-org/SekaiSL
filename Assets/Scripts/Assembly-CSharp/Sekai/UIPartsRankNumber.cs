using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsRankNumber : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage number1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage number2;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage number3;

		[global::UnityEngine.SerializeField]
		private float numberSize;

		private int[] numbers;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UI.CustomImage> customImages = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UI.CustomImage>();

		public void Setup(int rank, int size, RankUpColorType rankUpColorType)
		{
			float num = numberSize;
			Setup(rank, size, rankUpColorType, new global::UnityEngine.Vector3
			{
				x = num,
				y = num
			});
		}

		public void Setup(int rank, int size, RankUpColorType rankUpColorType, global::UnityEngine.Vector3 scale)
		{
			Initialize();
			int digit;
			if (rank != 0)
			{
				float num = global::ReSekai.Decompiler.NativeImports.log10f(rank);
				int num2;
				if (num == float.PositiveInfinity)
				{
					num2 = -2147483647;
				}
				else
				{
					float num3 = num;
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) + 1;
				}
				digit = num2;
			}
			else
			{
				digit = 1;
			}
			GetNumber(rank, digit);
			SetSprite(digit, size, rankUpColorType, scale);
		}

		private void Initialize()
		{
			if (!customImages.ContainsKey(0))
			{
				customImages.Add(0, number1);
			}
			if (!customImages.ContainsKey(1))
			{
				customImages.Add(1, number2);
			}
			if (!customImages.ContainsKey(2))
			{
				customImages.Add(2, number3);
			}
			foreach (global::Sekai.UI.CustomImage value in customImages.Values)
			{
				value.gameObject.SetActive(value: false);
			}
		}

		private int Digit(int rank)
		{
			if (rank != 0)
			{
				float num = global::ReSekai.Decompiler.NativeImports.log10f(rank);
				int result;
				if (num == float.PositiveInfinity)
				{
					result = -2147483647;
				}
				else
				{
					float num2 = num;
					result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) + 1;
				}
				return result;
			}
			return 1;
		}

		private void GetNumber(int rank, int digit)
		{
			numbers = new int[digit];
			string text = ((int)rank).ToString();
			if (text.Length < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				numbers[(nint)num2] = int.Parse(text[num].ToString());
				if (num2 + 1L >= text.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void SetSprite(int digit, int size, RankUpColorType rankUpColorType, global::UnityEngine.Vector3 scale)
		{
			if (digit < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = size;
			int num3 = 0;
			while (true)
			{
				string[] array = new string[5] { "text_", null, null, null, null };
				int[] array2 = numbers;
				if ((uint)num >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[1] = array2[(nint)num].ToString();
				array[2] = "_";
				array[3] = num2.ToString();
				array[4] = "wh";
				string spriteName = string.Concat(array);
				customImages[num3].SpriteName = spriteName;
				customImages[num3].gameObject.SetActive(value: true);
				switch (rankUpColorType)
				{
				case RankUpColorType.PINK:
					customImages[num3].color = ColorUtility.COLOR_PINK;
					break;
				case RankUpColorType.NAVY:
					customImages[num3].color = ColorUtility.COLOR_NAVY;
					break;
				}
				customImages[num3].transform.localScale = scale;
				if ((uint)digit == num + 1L)
				{
					break;
				}
				num++;
				num3++;
			}
		}
	}
}
