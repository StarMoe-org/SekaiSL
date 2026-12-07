using System;
using UnityEngine;

namespace Sekai.Mysekai.Rendering
{
	public static class MysekaiShaderUtility
	{
		public const float ZERO_VALUE_THRESHOLD = 0.001f;

		public static void SetGlobalFloatSafe(int nameId, float value, float zeroValueThreshold = 0.001f)
		{
			global::UnityEngine.Shader.SetGlobalFloat(nameId, (!(global::System.Math.Abs(value) < zeroValueThreshold)) ? value : 0f);
		}

		public static void SetGlobalColorSafe(int nameId, global::UnityEngine.Color value, float zeroValueThreshold = 0.001f)
		{
			global::UnityEngine.Shader.SetGlobalColor(nameId, new global::UnityEngine.Color
			{
				r = ((!(global::System.Math.Abs(value.r) < zeroValueThreshold)) ? value.r : 0f),
				g = ((!(global::System.Math.Abs(value.g) < zeroValueThreshold)) ? value.g : 0f),
				b = ((!(global::System.Math.Abs(value.b) < zeroValueThreshold)) ? value.b : 0f),
				a = ((!(global::System.Math.Abs(value.a) < zeroValueThreshold)) ? value.a : 0f)
			});
		}

		public static void SetGlobalVectorSafe(int nameId, global::UnityEngine.Vector4 value, float zeroValueThreshold = 0.001f)
		{
			global::UnityEngine.Shader.SetGlobalVector(nameId, new global::UnityEngine.Vector4
			{
				x = ((!(global::System.Math.Abs(value.x) < zeroValueThreshold)) ? value.x : 0f),
				y = ((!(global::System.Math.Abs(value.y) < zeroValueThreshold)) ? value.y : 0f),
				z = ((!(global::System.Math.Abs(value.z) < zeroValueThreshold)) ? value.z : 0f),
				w = ((!(global::System.Math.Abs(value.w) < zeroValueThreshold)) ? value.w : 0f)
			});
		}

		public static void SetGlobalFloatArraySafe(int nameId, float[] values, float zeroValueThreshold = 0.001f)
		{
			int num = values.Length;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = (uint)num;
				long num3 = 0L;
				long num4 = num;
				while (true)
				{
					if (num2 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float num5 = values[(nint)num3];
					values[(nint)num3] = ((!(global::System.Math.Abs(num5) < 0.001f)) ? num5 : 0f);
					if (num4 + -1L == 0L)
					{
						break;
					}
					num2 += -1L;
					num3++;
					num4 += -1L;
				}
				global::UnityEngine.Shader.SetGlobalFloatArray(nameId, values);
			}
			else
			{
				global::UnityEngine.Shader.SetGlobalFloatArray(nameId, values);
			}
		}

		public static void SetGlobalVectorArraySafe(int nameId, global::UnityEngine.Vector4[] values, float zeroValueThreshold = 0.001f)
		{
			int num = values.Length;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = (uint)num;
				long num3 = 0L;
				long num4 = num;
				while (true)
				{
					if (num2 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x = values[(nint)num3].x;
					float y = values[(nint)num3].y;
					float z = values[(nint)num3].z;
					float w = values[(nint)num3].w;
					values[(nint)num3] = new global::UnityEngine.Vector4
					{
						x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x) & ~((0.001f > global::System.Math.Abs(x)) ? (-1) : 0)),
						y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y) & ~((0.001f > global::System.Math.Abs(y)) ? (-1) : 0)),
						z = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(z) & ~((0.001f > global::System.Math.Abs(z)) ? (-1) : 0)),
						w = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(w) & ~((0.001f > global::System.Math.Abs(w)) ? (-1) : 0))
					};
					if (num4 + -1L == 0L)
					{
						break;
					}
					num2 += -1L;
					num3++;
					num4 += -1L;
				}
				global::UnityEngine.Shader.SetGlobalVectorArray(nameId, values);
			}
			else
			{
				global::UnityEngine.Shader.SetGlobalVectorArray(nameId, values);
			}
		}

		public static float CorrectFloatSafe(float value, float zeroValueThreshold = 0.001f)
		{
			return (!(global::System.Math.Abs(value) < zeroValueThreshold)) ? value : 0f;
		}

		public static void SetGlobalBool(int nameId, bool value)
		{
			global::UnityEngine.Shader.SetGlobalInt(nameId, value ? 1 : 0);
		}
	}
}
