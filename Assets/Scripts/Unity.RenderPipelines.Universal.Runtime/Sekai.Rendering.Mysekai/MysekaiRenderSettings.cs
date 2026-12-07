using System;
using Sekai.Rendering.Mysekai.Volumes;
using UnityEngine;

namespace Sekai.Rendering.Mysekai
{
	public static class MysekaiRenderSettings
	{
		public static class PostProcess
		{
			public static bool IsDisable { get; set; }

			public static bool IsDisableFog { get; set; }

			public static bool IsDisableFlarePare { get; set; }

			public static bool IsDisableGodRay { get; set; }

			public static void Reset()
			{
				IsDisable = false;
				IsDisableFog = false;
				IsDisableFlarePare = false;
				IsDisableGodRay = false;
			}
		}

		public static bool IsDisableCastShadow { get; set; } = false;

		public static bool IsDisableCloudShadow { get; set; } = false;

		public static bool IsDisableWind { get; set; } = false;

		public static bool IsFXAAEnable { get; set; } = false;

		public static global::Sekai.Rendering.Mysekai.Volumes.FXAAVolume.QualityLevel FXAAQualityLevel { get; set; } = global::Sekai.Rendering.Mysekai.Volumes.FXAAVolume.QualityLevel.Low;

		public static bool IsRenderCharacterEyebrow { get; set; } = true;

		public static float RenderScale { get; set; } = 1f;

		public static float TargetScreenDPI { get; set; } = 300f;

		public static bool IsChangeScreenDPI { get; set; } = true;

		public static float ScreenRenderScale
		{
			get
			{
				if (IsChangeScreenDPI)
				{
					if (global::UnityEngine.Screen.dpi > 0f)
					{
						float num = TargetScreenDPI;
						float dpi = global::UnityEngine.Screen.dpi;
						if (num / dpi < 0f)
						{
							return 0f;
						}
						float num2 = num / dpi;
						float num3 = 1f;
						float num4 = num2;
						uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
						return (num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))));
					}
					float num7 = 1f;
					float num8 = 1f;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					return (num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8)))));
				}
				return 1f;
			}
		}
	}
}
