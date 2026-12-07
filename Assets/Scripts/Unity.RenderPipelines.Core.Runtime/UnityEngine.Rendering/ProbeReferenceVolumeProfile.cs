using System;
using ReSekai.Decompiler;

namespace UnityEngine.Rendering
{
	public sealed class ProbeReferenceVolumeProfile : global::UnityEngine.ScriptableObject
	{
		internal enum Version
		{
			Initial
		}

		[global::UnityEngine.SerializeField]
		private Version version = CoreUtils.GetLastEnumValue<Version>();

		[global::UnityEngine.SerializeField]
		internal bool freezePlacement;

		[global::UnityEngine.RangeAttribute(2f, 5f)]
		public int simplificationLevels = 3;

		[global::UnityEngine.MinAttribute(0.1f)]
		public float minDistanceBetweenProbes = 1f;

		public global::UnityEngine.LayerMask renderersLayerMask = -1;

		[global::UnityEngine.MinAttribute(0f)]
		public float minRendererVolumeSize = 0.1f;

		public int cellSizeInBricks
		{
			get
			{
				float num = global::ReSekai.Decompiler.NativeImports.powf(3f, simplificationLevels);
				int result;
				if (num == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num2 = num;
					result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public int maxSubdivision => simplificationLevels + 1;

		public float minBrickSize
		{
			get
			{
				float num = minDistanceBetweenProbes * 3f;
				float num2 = 0.01f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))));
			}
		}

		public float cellSizeInMeters
		{
			get
			{
				float num = global::ReSekai.Decompiler.NativeImports.powf(3f, simplificationLevels);
				float num2 = minDistanceBetweenProbes * 3f;
				float num3 = 0.01f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				float num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4))))));
				float num8;
				if (num == float.PositiveInfinity)
				{
					num8 = -2.1474836E+09f;
				}
				else
				{
					float num9 = num;
					num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
				}
				return num7 * num8;
			}
		}

		private void OnEnable()
		{
			CoreUtils.GetLastEnumValue<Version>();
		}

		public bool IsEquivalent(ProbeReferenceVolumeProfile otherProfile)
		{
			float num = minDistanceBetweenProbes;
			float num2 = otherProfile.minDistanceBetweenProbes;
			if (num == num2)
			{
				int num3 = simplificationLevels;
				float num4 = global::ReSekai.Decompiler.NativeImports.powf(3f, num3);
				int num5 = otherProfile.simplificationLevels;
				float num6 = global::ReSekai.Decompiler.NativeImports.powf(3f, num5);
				if (num3 != num5)
				{
					return false;
				}
				float num7 = num * 3f;
				float num8 = 0.01f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				float num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9))))));
				float num13;
				if (num4 == float.PositiveInfinity)
				{
					num13 = -2.1474836E+09f;
				}
				else
				{
					float num14 = num4;
					num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
				}
				float num15 = num12 * num13;
				float num16 = num2 * 3f;
				float num17 = 0.01f;
				float num18 = num16;
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				float num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 & num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 > num17)) ? num17 : num18))))));
				float num22;
				if (num6 == float.PositiveInfinity)
				{
					num22 = -2.1474836E+09f;
				}
				else
				{
					float num23 = num6;
					num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
				}
				if (num15 != num21 * num22)
				{
					return false;
				}
				return (int)renderersLayerMask == (int)otherProfile.renderersLayerMask;
			}
			return false;
		}
	}
}
