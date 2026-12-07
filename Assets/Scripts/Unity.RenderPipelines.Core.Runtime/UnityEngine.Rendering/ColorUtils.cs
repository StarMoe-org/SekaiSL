using System;
using ReSekai.Decompiler;

namespace UnityEngine.Rendering
{
	public static class ColorUtils
	{
		public static float s_LightMeterCalibrationConstant = 12.5f;

		public static float s_LensAttenuation = 0.65f;

		public static float lensImperfectionExposureScale => 78f / (s_LensAttenuation * 100f);

		public static float StandardIlluminantY(float x)
		{
			return x * 2.87f + x * -3f * x + -0.27509508f;
		}

		public static global::UnityEngine.Vector3 CIExyToLMS(float x, float y)
		{
			return new global::UnityEngine.Vector3
			{
				x = x / y * 0.7328f + 0.4296f + (1f - x - y) / y * -0.1624f,
				y = x / y * -0.7036f + 1.6975f + (1f - x - y) / y * 0.0061f,
				z = x / y * 0.003f + 0.0136f + (1f - x - y) / y * 0.9834f
			};
		}

		public static global::UnityEngine.Vector3 ColorBalanceToLMSCoeffs(float temperature, float tint)
		{
			return new global::UnityEngine.Vector3
			{
				x = 0.949237f / ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) / (tint / 65f * 0.05f + ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * 2.87f + (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * -3f) + -0.27509508f)) * 0.7328f + 0.4296f + (1f - (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) - (tint / 65f * 0.05f + ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * 2.87f + (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * -3f) + -0.27509508f))) / (tint / 65f * 0.05f + ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * 2.87f + (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * -3f) + -0.27509508f)) * -0.1624f),
				y = 1.03542f / (1.6975f - 0.7036f * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) / (tint / 65f * 0.05f + ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * 2.87f + (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * -3f) + -0.27509508f))) + 0.0061f * ((1f - (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) - (tint / 65f * 0.05f + ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * 2.87f + (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * -3f) + -0.27509508f))) / (tint / 65f * 0.05f + ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * 2.87f + (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * -3f) + -0.27509508f)))),
				z = 1.08728f / (0.003f * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) / (tint / 65f * 0.05f + ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * 2.87f + (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * -3f) + -0.27509508f))) + 0.0136f + 0.9834f * ((1f - (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) - (tint / 65f * 0.05f + ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * 2.87f + (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * -3f) + -0.27509508f))) / (tint / 65f * 0.05f + ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * 2.87f + (0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * ((0.31271f - temperature / 65f * ((temperature / 65f < 0f) ? 0.1f : 0.05f)) * -3f) + -0.27509508f))))
			};
		}

		public static (global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::UnityEngine.Vector4) PrepareShadowsMidtonesHighlights(in global::UnityEngine.Vector4 inShadows, in global::UnityEngine.Vector4 inMidtones, in global::UnityEngine.Vector4 inHighlights)
		{
			float x = inShadows.x;
			float y = inShadows.y;
			float z = inShadows.z;
			float w = inShadows.w;
			float num = global::UnityEngine.Mathf.GammaToLinearSpace(x);
			float num2 = global::UnityEngine.Mathf.GammaToLinearSpace(y);
			float num3 = global::UnityEngine.Mathf.GammaToLinearSpace(z);
			float x2 = inMidtones.x;
			float y2 = inMidtones.y;
			float z2 = inMidtones.z;
			float w2 = inMidtones.w;
			float num4 = global::UnityEngine.Mathf.GammaToLinearSpace(x2);
			float num5 = global::UnityEngine.Mathf.GammaToLinearSpace(y2);
			float num6 = global::UnityEngine.Mathf.GammaToLinearSpace(z2);
			float x3 = inHighlights.x;
			float y3 = inHighlights.y;
			float z3 = inHighlights.z;
			float w3 = inHighlights.w;
			float num7 = global::UnityEngine.Mathf.GammaToLinearSpace(x3);
			float num8 = global::UnityEngine.Mathf.GammaToLinearSpace(y3);
			float num9 = global::UnityEngine.Mathf.GammaToLinearSpace(z3);
			(global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::UnityEngine.Vector4) result = default;
			global::UnityEngine.Vector4 vector = default;
			float num10 = num + w * ((!(global::System.BitConverter.Int32BitsToSingle((!(w >= 0f)) ? (-1082130432) : 1065353216) < global::System.BitConverter.Int32BitsToSingle(0))) ? 4f : 1f);
			float num11 = 0f;
			float num12 = num10;
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			vector.x = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : ((!(num12 > num11)) ? num11 : num12))))));
			float num15 = num2 + w * ((!(global::System.BitConverter.Int32BitsToSingle((!(w >= 0f)) ? (-1082130432) : 1065353216) < global::System.BitConverter.Int32BitsToSingle(0))) ? 4f : 1f);
			float num16 = 0f;
			float num17 = num15;
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
			uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			vector.y = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : ((!(num17 > num16)) ? num16 : num17))))));
			float num20 = num3 + w * ((!(global::System.BitConverter.Int32BitsToSingle((!(w >= 0f)) ? (-1082130432) : 1065353216) < global::System.BitConverter.Int32BitsToSingle(0))) ? 4f : 1f);
			float num21 = 0f;
			float num22 = num20;
			uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
			uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
			vector.z = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 & num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num24)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : ((!(num22 > num21)) ? num21 : num22))))));
			global::UnityEngine.Vector4 item = vector;
			global::UnityEngine.Vector4 vector2 = default;
			float num25 = num4 + w2 * ((!(global::System.BitConverter.Int32BitsToSingle((!(w2 >= 0f)) ? (-1082130432) : 1065353216) < global::System.BitConverter.Int32BitsToSingle(0))) ? 4f : 1f);
			float num26 = 0f;
			float num27 = num25;
			uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
			uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
			vector2.x = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 & num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num29)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num28)) : ((!(num27 > num26)) ? num26 : num27))))));
			float num30 = num5 + w2 * ((!(global::System.BitConverter.Int32BitsToSingle((!(w2 >= 0f)) ? (-1082130432) : 1065353216) < global::System.BitConverter.Int32BitsToSingle(0))) ? 4f : 1f);
			float num31 = 0f;
			float num32 = num30;
			uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
			uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
			vector2.y = ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 & num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num34)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num33)) : ((!(num32 > num31)) ? num31 : num32))))));
			float num35 = num6 + w2 * ((!(global::System.BitConverter.Int32BitsToSingle((!(w2 >= 0f)) ? (-1082130432) : 1065353216) < global::System.BitConverter.Int32BitsToSingle(0))) ? 4f : 1f);
			float num36 = 0f;
			float num37 = num35;
			uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
			uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
			vector2.z = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 & num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num39)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num38)) : ((!(num37 > num36)) ? num36 : num37))))));
			global::UnityEngine.Vector4 item2 = vector2;
			global::UnityEngine.Vector4 item3 = default;
			float num40 = num7 + w3 * ((!(global::System.BitConverter.Int32BitsToSingle((!(w3 >= 0f)) ? (-1082130432) : 1065353216) < global::System.BitConverter.Int32BitsToSingle(0))) ? 4f : 1f);
			float num41 = 0f;
			float num42 = num40;
			uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
			uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
			item3.x = ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 & num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num44)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num43)) : ((!(num42 > num41)) ? num41 : num42))))));
			float num45 = num8 + w3 * ((!(global::System.BitConverter.Int32BitsToSingle((!(w3 >= 0f)) ? (-1082130432) : 1065353216) < global::System.BitConverter.Int32BitsToSingle(0))) ? 4f : 1f);
			float num46 = 0f;
			float num47 = num45;
			uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
			uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
			item3.y = ((num47 == num46) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 & num49)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num49)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num48)) : ((!(num47 > num46)) ? num46 : num47))))));
			float num50 = num9 + w3 * ((!(global::System.BitConverter.Int32BitsToSingle((!(w3 >= 0f)) ? (-1082130432) : 1065353216) < global::System.BitConverter.Int32BitsToSingle(0))) ? 4f : 1f);
			float num51 = 0f;
			float num52 = num50;
			uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
			uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
			item3.z = ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 & num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num54)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num53)) : ((!(num52 > num51)) ? num51 : num52))))));
			result = (item, item2, item3);
			return result;
		}

		public static (global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::UnityEngine.Vector4) PrepareLiftGammaGain(in global::UnityEngine.Vector4 inLift, in global::UnityEngine.Vector4 inGamma, in global::UnityEngine.Vector4 inGain)
		{
			float x = inLift.x;
			float y = inLift.y;
			float z = inLift.z;
			float w = inLift.w;
			float num = global::UnityEngine.Mathf.GammaToLinearSpace(x);
			float num2 = global::UnityEngine.Mathf.GammaToLinearSpace(y);
			float num3 = global::UnityEngine.Mathf.GammaToLinearSpace(z);
			float x2 = inGamma.x;
			float y2 = inGamma.y;
			float z2 = inGamma.z;
			float w2 = inGamma.w;
			float num4 = global::UnityEngine.Mathf.GammaToLinearSpace(x2);
			float num5 = global::UnityEngine.Mathf.GammaToLinearSpace(y2);
			float num6 = global::UnityEngine.Mathf.GammaToLinearSpace(z2);
			float x3 = inGain.x;
			float y3 = inGain.y;
			float z3 = inGain.z;
			float w3 = inGain.w;
			float num7 = global::UnityEngine.Mathf.GammaToLinearSpace(x3);
			float num8 = global::UnityEngine.Mathf.GammaToLinearSpace(y3);
			float num9 = global::UnityEngine.Mathf.GammaToLinearSpace(z3);
			(global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::UnityEngine.Vector4) result = default;
			global::UnityEngine.Vector4 item = new global::UnityEngine.Vector4
			{
				x = w + (num * 0.15f - (num * 0.15f * 0.2126729f + num2 * 0.15f * 0.7151522f + num3 * 0.15f * 0.072175f)),
				y = w + (num2 * 0.15f - (num * 0.15f * 0.2126729f + num2 * 0.15f * 0.7151522f + num3 * 0.15f * 0.072175f)),
				z = w + (num3 * 0.15f - (num * 0.15f * 0.2126729f + num2 * 0.15f * 0.7151522f + num3 * 0.15f * 0.072175f))
			};
			global::UnityEngine.Vector4 item2 = default;
			float num10 = w2 + 1f + (num4 * 0.8f - (num4 * 0.8f * 0.2126729f + num5 * 0.8f * 0.7151522f + num6 * 0.8f * 0.072175f));
			float num11 = 0.001f;
			float num12 = num10;
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			item2.x = 1f / ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : ((!(num12 > num11)) ? num11 : num12))))));
			float num15 = w2 + 1f + (num5 * 0.8f - (num4 * 0.8f * 0.2126729f + num5 * 0.8f * 0.7151522f + num6 * 0.8f * 0.072175f));
			float num16 = 0.001f;
			float num17 = num15;
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
			uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			item2.y = 1f / ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : ((!(num17 > num16)) ? num16 : num17))))));
			float num20 = w2 + 1f + (num6 * 0.8f - (num4 * 0.8f * 0.2126729f + num5 * 0.8f * 0.7151522f + num6 * 0.8f * 0.072175f));
			float num21 = 0.001f;
			float num22 = num20;
			uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
			uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
			item2.z = 1f / ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 & num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num24)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : ((!(num22 > num21)) ? num21 : num22))))));
			result = (item, item2, new global::UnityEngine.Vector4
			{
				x = w3 + 1f + (num7 * 0.8f - (num7 * 0.8f * 0.2126729f + num8 * 0.8f * 0.7151522f + num9 * 0.8f * 0.072175f)),
				y = w3 + 1f + (num8 * 0.8f - (num7 * 0.8f * 0.2126729f + num8 * 0.8f * 0.7151522f + num9 * 0.8f * 0.072175f)),
				z = w3 + 1f + (num9 * 0.8f - (num7 * 0.8f * 0.2126729f + num8 * 0.8f * 0.7151522f + num9 * 0.8f * 0.072175f))
			});
			return result;
		}

		public static (global::UnityEngine.Vector4, global::UnityEngine.Vector4) PrepareSplitToning(in global::UnityEngine.Vector4 inShadows, in global::UnityEngine.Vector4 inHighlights, float balance)
		{
			float x = inShadows.x;
			float y = inShadows.y;
			float z = inShadows.z;
			float x2 = inHighlights.x;
			float y2 = inHighlights.y;
			float z2 = inHighlights.z;
			(global::UnityEngine.Vector4, global::UnityEngine.Vector4) result = default;
			result = (new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = balance / 100f
			}, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y2,
				z = z2
			});
			return result;
		}

		public static float Luminance(in global::UnityEngine.Color color)
		{
			return color.r * 0.2126729f + color.g * 0.7151522f + color.b * 0.072175f;
		}

		public static float ComputeEV100(float aperture, float shutterSpeed, float ISO)
		{
			return (float)global::System.Math.Log(aperture * aperture / shutterSpeed * 100f / ISO, 2.0);
		}

		public static float ConvertEV100ToExposure(float EV100)
		{
			float num = lensImperfectionExposureScale;
			return 1f / (global::ReSekai.Decompiler.NativeImports.exp2f(EV100) * num);
		}

		public static float ConvertExposureToEV100(float exposure)
		{
			return (float)global::System.Math.Log(1f / (lensImperfectionExposureScale * exposure), 2.0);
		}

		public static float ComputeEV100FromAvgLuminance(float avgLuminance)
		{
			return (float)global::System.Math.Log(avgLuminance * 100f / s_LightMeterCalibrationConstant, 2.0);
		}

		public static float ComputeISO(float aperture, float shutterSpeed, float targetEV100)
		{
			return aperture * aperture * 100f / (global::ReSekai.Decompiler.NativeImports.exp2f(targetEV100) * shutterSpeed);
		}

		public static uint ToHex(global::UnityEngine.Color c)
		{
			int num2;
			if (c.b * 255f < 0f)
			{
				float num = c.b * 255f;
				num2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			else
			{
				float num3 = c.b * 255f;
				num2 = ((num3 == num3) ? ((!(num3 < 4.2949673E+09f)) ? (-1) : ((int)((num3 > 0f) ? ((uint)num3) : 0))) : 0);
			}
			int num4 = num2;
			int num6;
			if (c.r * 255f < 0f)
			{
				float num5 = c.r * 255f;
				num6 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			else
			{
				float num7 = c.r * 255f;
				num6 = ((num7 == num7) ? ((!(num7 < 4.2949673E+09f)) ? (-1) : ((int)((num7 > 0f) ? ((uint)num7) : 0))) : 0);
			}
			int num8 = num4 | ((num6 & 0xFFFF) << 16);
			int num10;
			if (c.a * 255f < 0f)
			{
				float num9 = c.a * 255f;
				num10 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
			}
			else
			{
				float num11 = c.a * 255f;
				num10 = ((num11 == num11) ? ((!(num11 < 4.2949673E+09f)) ? (-1) : ((int)((num11 > 0f) ? ((uint)num11) : 0))) : 0);
			}
			int num12 = num8 | ((num10 & 0xFF) << 24);
			int num14;
			if (c.g * 255f < 0f)
			{
				float num13 = c.g * 255f;
				num14 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
			}
			else
			{
				float num15 = c.g * 255f;
				num14 = ((num15 == num15) ? ((!(num15 < 4.2949673E+09f)) ? (-1) : ((int)((num15 > 0f) ? ((uint)num15) : 0))) : 0);
			}
			return (uint)(num12 | ((num14 & 0xFFFFFF) << 8));
		}

		public static global::UnityEngine.Color ToRGBA(uint hex)
		{
			return new global::UnityEngine.Color
			{
				r = (float)((hex >> 16) & 0xFF) / 255f,
				g = (float)((hex >> 8) & 0xFF) / 255f,
				b = (float)(hex & 0xFF) / 255f,
				a = (float)(hex >> 24) / 255f
			};
		}
	}
}
