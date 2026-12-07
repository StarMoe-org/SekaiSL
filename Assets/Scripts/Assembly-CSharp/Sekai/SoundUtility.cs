using System;
using System.Collections.Generic;
using CP;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai
{
	public static class SoundUtility
	{
		private static readonly global::System.Collections.Generic.Dictionary<string, string> SeConvertTableNormal = new global::System.Collections.Generic.Dictionary<string, string>();

		private static readonly global::System.Collections.Generic.Dictionary<string, string> SeConvertTableMysekai = new global::System.Collections.Generic.Dictionary<string, string>
		{
			{ "SE_DECIDE1", "se_mysekai_ui_decision" },
			{ "SE_CANCEL", "se_mysekai_ui_cancel" },
			{ "SE_REWARD_DIALOG_OPEN", "se_get_blueprint" }
		};

		public static uint PlayRandomSe(string input)
		{
			string[] array = input.Split(',');
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2] = array[(nint)num2].Trim();
					num = array.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			string cueName = array[UnityEngine.Random.Range(0, num)];
			return global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE(cueName);
		}

		public static uint PlayRandomSe3d(string input, global::UnityEngine.Vector3 position)
		{
			string[] array = input.Split(',');
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2] = array[(nint)num2].Trim();
					num = array.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			string cueName = array[UnityEngine.Random.Range(0, num)];
			
		 return default; }

		public static void StopSe(uint seId)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(seId);
		}

		public static void FadePlaySe(string input)
		{
			string[] array = input.Split(',');
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2] = array[(nint)num2].Trim();
					num = array.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			string message;
			if (num == 3)
			{
				string cueName = array[0];
				if (float.TryParse(array[1], out var result))
				{
					if (float.TryParse(array[2], out var result2))
					{
						uint num4 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.FadePlaySE(cueName, result, result2);
						return;
					}
					message = "入力の第3部分はfloat型でなければなりません。";
				}
				else
				{
					message = "入力の第2部分はfloat型でなければなりません。";
				}
			}
			else
			{
				message = "入力は正確に3つの部分からなるカンマ区切りの文字列でなければなりません。";
			}
			throw new global::System.ArgumentException(message);
		}

		public static void FadeSeVolume(string input)
		{
			string[] array = input.Split(',');
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2] = array[(nint)num2].Trim();
					num = array.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			string message;
			if (num == 2)
			{
				if (float.TryParse(array[0], out var result))
				{
					if (float.TryParse(array[1], out var result2))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.FadeSEVolume(result2, result);
						return;
					}
					message = "入力の第2部分はfloat型でなければなりません。";
				}
				else
				{
					message = "入力の第1部分はfloat型でなければなりません。";
				}
			}
			else
			{
				message = "入力は正確に2つの部分からなるカンマ区切りの文字列でなければなりません。";
			}
			throw new global::System.ArgumentException(message);
		}

		public static void FadeStopSe(string input)
		{
			string[] array = input.Split(',');
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2] = array[(nint)num2].Trim();
					num = array.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			string message;
			if (num == 1)
			{
				if (float.TryParse(array[0], out var result))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.FadeStopSE(result);
					return;
				}
				message = "入力の第1部分はfloat型でなければなりません。";
			}
			else
			{
				message = "入力は正確に1つの部分からなるカンマ区切りの文字列でなければなりません。";
			}
			throw new global::System.ArgumentException(message);
		}

		public static void SetupGlobalSeSettings(GlobalSeSettings settings)
		{
			switch (settings)
			{
			case GlobalSeSettings.Normal:
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetSeConvertTable(SeConvertTableNormal);
				break;
			case GlobalSeSettings.Mysekai:
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetSeConvertTable(SeConvertTableMysekai);
				break;
			}
		}
	}
}
