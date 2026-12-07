using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering
{
	[global::UnityEngine.Scripting.APIUpdating.MovedFromAttribute("Utilities")]
	public static class MaterialQualityUtilities
	{
		public static string[] KeywordNames = new string[3] { "MATERIAL_QUALITY_LOW", "MATERIAL_QUALITY_MEDIUM", "MATERIAL_QUALITY_HIGH" };

		public static string[] EnumNames = global::System.Enum.GetNames(typeof(MaterialQuality));

		public static ShaderKeyword[] Keywords;

		public static MaterialQuality GetHighestQuality(this MaterialQuality levels)
		{
			int num = Keywords.Length;
			bool flag = (uint)(num + -1) >> 31 != 0;
			int num2 = num + -1;
			bool flag2 = flag;
			while (!flag2)
			{
				if (((1 << num2) & (int)levels) == 0)
				{
					bool flag3 = (uint)(num2 + -1) >> 31 != 0;
					num2 += -1;
					flag2 = flag3;
					continue;
				}
				return (MaterialQuality)(1 << num2);
			}
			return (MaterialQuality)0;
		}

		public static MaterialQuality GetClosestQuality(this MaterialQuality availableLevels, MaterialQuality requestedLevel)
		{
			if (availableLevels != 0)
			{
				int num = requestedLevel.ToFirstIndex();
				int num3;
				if ((uint)num >> 31 << 31 == 0)
				{
					int num2 = num;
					while (true)
					{
						if (((1 << num2) & (int)availableLevels) != 0)
						{
							return (MaterialQuality)(1 << num2);
						}
						if (num2 <= 0)
						{
							break;
						}
						num2 += -1;
					}
					num3 = num + 1;
				}
				else
				{
					num3 = num + 1;
				}
				while (num3 < Keywords.Length)
				{
					if (((1 << num3) & (int)availableLevels) == 0)
					{
						num3++;
						continue;
					}
					return (MaterialQuality)(1 << num3);
				}
				return (MaterialQuality)0;
			}
			return MaterialQuality.Low;
		}

		public static void SetGlobalShaderKeywords(this MaterialQuality level)
		{
			long num = 0L;
			int num2 = 0;
			while (num < KeywordNames.Length)
			{
				string keyword = KeywordNames[(nint)num];
				if (((1 << num2) & (int)level) != 0)
				{
					global::UnityEngine.Shader.EnableKeyword(keyword);
				}
				else
				{
					global::UnityEngine.Shader.DisableKeyword(keyword);
				}
				num++;
				num2++;
			}
		}

		public static void SetGlobalShaderKeywords(this MaterialQuality level, CommandBuffer cmd)
		{
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (num >= KeywordNames.Length)
				{
					return;
				}
				string[] keywordNames = KeywordNames;
				if ((uint)num >= (uint)keywordNames.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (cmd == null)
				{
					break;
				}
				string keyword = keywordNames[(nint)num];
				if (((1 << num2) & (int)level) != 0)
				{
					cmd.EnableShaderKeyword(keyword);
				}
				else
				{
					cmd.DisableShaderKeyword(keyword);
				}
				num++;
				num2++;
			}
			throw new global::System.NullReferenceException();
		}

		public static int ToFirstIndex(this MaterialQuality level)
		{
			int num = 0;
			while (true)
			{
				if (num < KeywordNames.Length)
				{
					if ((((uint)level >> num) & 1) != 0)
					{
						break;
					}
					num++;
					continue;
				}
				num = -1;
				break;
			}
			return num;
		}

		public static MaterialQuality FromIndex(int index)
		{
			return (MaterialQuality)(1 << index);
		}

		static MaterialQualityUtilities()
		{
			ShaderKeyword[] array = new ShaderKeyword[3];
			string keywordName = KeywordNames[0];
			ShaderKeyword shaderKeyword = default;
			array[0] = new ShaderKeyword(keywordName);
			string keywordName2 = KeywordNames[1];
			ShaderKeyword shaderKeyword2 = default;
			array[1] = new ShaderKeyword(keywordName2);
			string keywordName3 = KeywordNames[2];
			ShaderKeyword shaderKeyword3 = default;
			array[2] = new ShaderKeyword(keywordName3);
			Keywords = array;
		}
	}
}
