using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai.Core.Rendering
{
	public static class RenderUtility
	{
		private static readonly int GlobalSpotLightEnabledId = global::UnityEngine.Shader.PropertyToID("_SekaiGlobalSpotLightEnabled");

		public static (global::UnityEngine.Color, global::UnityEngine.Vector4) GetFlareLightFactor(RenderLightingParameter parameter, global::UnityEngine.Camera camera)
		{
			global::UnityEngine.Vector3 position = camera.transform.position;
			float x = parameter.FlareLightPosition.x;
			float y = parameter.FlareLightPosition.y;
			float z = parameter.FlareLightPosition.z;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) > 1E-05f)
			{
				float num = (position.y - y) / (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)));
				float num2 = (position.x - x) / (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)));
				num3 = (position.z - z) / (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num4 = global::UnityEngine.Vector3.zero.x;
				num5 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Vector3 forward = camera.transform.forward;
			float value;
			if (!(num5 * -forward.y - num4 * forward.x - num3 * forward.z < 0f))
			{
				float num6 = num5 * -forward.y - num4 * forward.x - num3 * forward.z;
				float num7 = 1f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				value = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
			}
			else
			{
				value = 0f;
			}
			float num11 = global::ReSekai.Decompiler.NativeImports.powf(value, 10f);
			global::UnityEngine.Vector3 vector = camera.transform.InverseTransformPoint(parameter.FlareLightPosition);
			float num13;
			float num14;
			if ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > 1E-05f)
			{
				float num12 = vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
				num13 = vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
				num14 = num12;
			}
			else
			{
				num14 = global::UnityEngine.Vector3.zero.x;
				num13 = global::UnityEngine.Vector3.zero.y;
			}
			float b = parameter.FlareLightColor.b;
			float a = parameter.FlareLightColor.a;
			float flareLightSize = parameter.FlareLightSize;
			float r = parameter.FlareLightColor.r;
			float g = parameter.FlareLightColor.g;
			(global::UnityEngine.Color, global::UnityEngine.Vector4) result = default;
			global::UnityEngine.Color item = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b
			};
			float num20;
			if (!(num5 * -forward.y - num4 * forward.x - num3 * forward.z < 0f))
			{
				float num15 = num5 * -forward.y - num4 * forward.x - num3 * forward.z;
				float num16 = 1f;
				float num17 = num15;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
			}
			else
			{
				num20 = 0f;
			}
			item.a = (num20 * 0.7f + 0.3f) * ((1f - num11) * 0.5f + a * 0.5f);
			result = (item, new global::UnityEngine.Vector4
			{
				x = (1f - num11) * num14 + (1f - num11) * num14,
				y = (1f - num11) * num13 + (1f - num11) * num13,
				z = 1f - num11,
				w = (1f - num11) * (1f / flareLightSize)
			});
			return result;
		}

		public static void SetGlobalSpotLightEnabled(bool enabled)
		{
			global::UnityEngine.Shader.SetGlobalInt(GlobalSpotLightEnabledId, enabled ? 1 : 0);
		}
	}
}
