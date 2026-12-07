using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace DG.Tweening.Core
{
	internal static class Utils
	{
		internal static global::UnityEngine.Vector3 Vector3FromAngle(float degrees, float magnitude)
		{
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(degrees * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
			return new global::UnityEngine.Vector3
			{
				x = cosine * magnitude,
				y = sine * magnitude
			};
		}

		internal static float Angle2D(global::UnityEngine.Vector3 from, global::UnityEngine.Vector3 to)
		{
			float x = global::UnityEngine.Vector2.right.x;
			float y = global::UnityEngine.Vector2.right.y;
			float num;
			if ((float)global::System.Math.Sqrt(((to.x - from.x) * (to.x - from.x) + (to.y - from.y) * (to.y - from.y)) * (x * x + y * y)) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!(((to.x - from.x) * x + (to.y - from.y) * y) / (float)global::System.Math.Sqrt(((to.x - from.x) * (to.x - from.x) + (to.y - from.y) * (to.y - from.y)) * (x * x + y * y)) < -1f))
				{
					float num2 = ((to.x - from.x) * x + (to.y - from.y) * y) / (float)global::System.Math.Sqrt(((to.x - from.x) * (to.x - from.x) + (to.y - from.y) * (to.y - from.y)) * (x * x + y * y));
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = -1f;
				}
				num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
			}
			return -((!((to.y - from.y) * x - (to.x - from.x) * y > 0f)) ? num : (360f - num));
		}
	}
}
