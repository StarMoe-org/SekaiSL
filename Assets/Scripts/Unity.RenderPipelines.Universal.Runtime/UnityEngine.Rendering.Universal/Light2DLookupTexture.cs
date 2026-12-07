using System;
using ReSekai.Decompiler;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal static class Light2DLookupTexture
	{
		private static global::UnityEngine.Texture2D s_PointLightLookupTexture;

		public static global::UnityEngine.Texture GetLightLookupTexture()
		{
			if (s_PointLightLookupTexture == null)
			{
				s_PointLightLookupTexture = CreatePointLightLookupTexture();
			}
			return s_PointLightLookupTexture;
		}

		private static global::UnityEngine.Texture2D CreatePointLightLookupTexture()
		{
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(256, 256, (!RenderingUtils.SupportsGraphicsFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.SetPixels)) ? ((!RenderingUtils.SupportsGraphicsFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32G32B32A32_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.SetPixels)) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32G32B32A32_SFloat) : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
			texture2D.filterMode = global::UnityEngine.FilterMode.Bilinear;
			texture2D.wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
			int num = 0;
			while (true)
			{
				int num2 = 0;
				while (true)
				{
					float a;
					float b;
					if ((float)global::System.Math.Sqrt((128f - (float)num) * (128f - (float)num) + (128f - (float)num2) * (128f - (float)num2)) > 1E-05f)
					{
						float num3 = (128f - (float)num2) / (float)global::System.Math.Sqrt((128f - (float)num) * (128f - (float)num) + (128f - (float)num2) * (128f - (float)num2));
						a = (128f - (float)num) / (float)global::System.Math.Sqrt((128f - (float)num) * (128f - (float)num) + (128f - (float)num2) * (128f - (float)num2));
						b = num3;
					}
					else
					{
						b = global::UnityEngine.Vector2.zero.x;
						a = global::UnityEngine.Vector2.zero.y;
					}
					float r;
					if (num == 255)
					{
						r = 0f;
					}
					else if (num2 == 255)
					{
						r = 0f;
					}
					else if (((float)global::System.Math.Sqrt(((float)num + -128f) * ((float)num + -128f) + ((float)num2 + -128f) * ((float)num2 + -128f)) + (float)global::System.Math.Sqrt(((float)num + -128f) * ((float)num + -128f) + ((float)num2 + -128f) * ((float)num2 + -128f))) * (-1f / 256f) + 1f < 0f)
					{
						r = 0f;
					}
					else
					{
						float num4 = ((float)global::System.Math.Sqrt(((float)num + -128f) * ((float)num + -128f) + ((float)num2 + -128f) * ((float)num2 + -128f)) + (float)global::System.Math.Sqrt(((float)num + -128f) * ((float)num + -128f) + ((float)num2 + -128f) * ((float)num2 + -128f))) * (-1f / 256f) + 1f;
						float num5 = 1f;
						float num6 = num4;
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
						uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						r = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
					}
					float x = global::UnityEngine.Vector2.down.x;
					float y = global::UnityEngine.Vector2.down.y;
					float num10;
					float num11;
					if ((float)global::System.Math.Sqrt(((float)num + -128f) * ((float)num + -128f) + ((float)num2 + -128f) * ((float)num2 + -128f)) > 1E-05f)
					{
						float num9 = ((float)num2 + -128f) / (float)global::System.Math.Sqrt(((float)num + -128f) * ((float)num + -128f) + ((float)num2 + -128f) * ((float)num2 + -128f));
						num10 = ((float)num + -128f) / (float)global::System.Math.Sqrt(((float)num + -128f) * ((float)num + -128f) + ((float)num2 + -128f) * ((float)num2 + -128f));
						num11 = num9;
					}
					else
					{
						num11 = global::UnityEngine.Vector2.zero.x;
						num10 = global::UnityEngine.Vector2.zero.y;
					}
					float num12 = global::ReSekai.Decompiler.NativeImports.acosf(x * num11 + y * num10);
					int x2 = num2;
					int y2 = num;
					global::UnityEngine.Color color = new global::UnityEngine.Color
					{
						r = r
					};
					float g;
					if (!(num12 / -(float)3.141592653589793 + 1f < 0f))
					{
						float num13 = num12 / -(float)3.141592653589793 + 1f;
						float num14 = 1f;
						float num15 = num13;
						uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
						uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
						g = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
					}
					else
					{
						g = 0f;
					}
					color.g = g;
					color.b = b;
					color.a = a;
					texture2D.SetPixel(x2, y2, color);
					if (num2 + 1 == 256)
					{
						break;
					}
					num2++;
				}
				if (num + 1 == 256)
				{
					break;
				}
				num++;
			}
			texture2D.Apply();
			return texture2D;
		}
	}
}
