using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using ReSekai.Decompiler;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public sealed class LensFlareCommonSRP
	{
		internal class LensFlareCompInfo
		{
			internal int index;

			internal LensFlareComponentSRP comp;

			internal LensFlareCompInfo(int idx, LensFlareComponentSRP cmp)
			{
				comp = cmp;
				index = idx;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass40_0
		{
			public global::UnityEngine.Vector2 screenPos;
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass40_1
		{
			public LensFlareDataElementSRP element;
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass40_2
		{
			public float position;

			public float globalCos0;

			public float globalSin0;

			public float combinedScale;

			public float usedAspectRatio;
		}

		private static LensFlareCommonSRP m_Instance = null;

		private static readonly object m_Padlock = new object();

		private static global::System.Collections.Generic.List<global::UnityEngine.Rendering.LensFlareCommonSRP.LensFlareCompInfo> m_Data = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.LensFlareCommonSRP.LensFlareCompInfo>();

		private static global::System.Collections.Generic.List<int> m_AvailableIndicies = new global::System.Collections.Generic.List<int>();

		public static int maxLensFlareWithOcclusion = 128;

		public static int maxLensFlareWithOcclusionTemporalSample = 8;

		public static int mergeNeeded = 1;

		public static RTHandle occlusionRT = null;

		private static int frameIdx = 0;

		private static readonly bool s_SupportsLensFlareTexFormat = global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.Render);

		public static LensFlareCommonSRP Instance
		{
			get
			{
				if (m_Instance == null)
				{
					object padlock = m_Padlock;
					bool lockTaken = default;
					try
					{
						lockTaken = false;
						global::System.Threading.Monitor.Enter(padlock, ref lockTaken);
						if (m_Instance == null)
						{
							m_Instance = new LensFlareCommonSRP();
						}
					}
					finally
					{
						if (lockTaken)
						{
							global::System.Threading.Monitor.Exit(padlock);
						}
					}
				}
				return m_Instance;
			}
		}

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.LensFlareCommonSRP.LensFlareCompInfo> Data => m_Data;

		private LensFlareCommonSRP()
		{
		}

		public static bool IsOcclusionRTCompatible()
		{
			if (global::UnityEngine.SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES3)
			{
				if (global::UnityEngine.SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLCore)
				{
					return false;
				}
				if (global::UnityEngine.SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
				{
					return false;
				}
				return s_SupportsLensFlareTexFormat;
			}
			return false;
		}

		public static void Initialize()
		{
			frameIdx = 0;
			if (IsOcclusionRTCompatible() && occlusionRT == null)
			{
				int num = maxLensFlareWithOcclusionTemporalSample;
				int num2 = mergeNeeded;
				occlusionRT = RTHandles.Alloc(maxLensFlareWithOcclusion, ((num + 1) * num2 <= 1) ? 1 : ((num + 1) * num2), TextureXR.slices, DepthBits.None, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, TextureDimension.Tex2DArray, true);
			}
		}

		public static void Dispose()
		{
			if (IsOcclusionRTCompatible() && occlusionRT != null)
			{
				RTHandles.Release(occlusionRT);
				occlusionRT = null;
			}
		}

		public bool IsEmpty()
		{
			return m_Data.Count == 0;
		}

		private int GetNextAvailableIndex()
		{
			int result;
			if (m_AvailableIndicies.Count == 0)
			{
				result = m_Data.Count;
			}
			else
			{
				global::System.Collections.Generic.List<int> availableIndicies = m_AvailableIndicies;
				result = availableIndicies[availableIndicies.Count + -1];
				global::System.Collections.Generic.List<int> availableIndicies2 = m_AvailableIndicies;
				availableIndicies2.RemoveAt(availableIndicies2.Count + -1);
			}
			return result;
		}

		public void AddData(LensFlareComponentSRP newData)
		{
			if (!m_Data.Exists((LensFlareCompInfo x) => x.comp == newData))
			{
				m_Data.Add(new LensFlareCompInfo(GetNextAvailableIndex(), newData));
			}
		}

		public void RemoveData(LensFlareComponentSRP data)
		{
			LensFlareCompInfo lensFlareCompInfo = m_Data.Find((LensFlareCompInfo x) => x.comp == data);
			if (lensFlareCompInfo != null)
			{
				int index = lensFlareCompInfo.index;
				bool flag = m_Data.Remove(lensFlareCompInfo);
				m_AvailableIndicies.Add(index);
				if (m_Data.Count == 0)
				{
					m_AvailableIndicies.Clear();
				}
			}
		}

		public static float ShapeAttenuationPointLight()
		{
			return 1f;
		}

		public static float ShapeAttenuationDirLight(global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 wo)
		{
			float num = forward.z * wo.z + (forward.x * wo.x + forward.y * wo.y);
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))));
		}

		public static float ShapeAttenuationSpotConeLight(global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 wo, float spotAngle, float innerSpotPercent01)
		{
			float num = global::ReSekai.Decompiler.NativeImports.cosf(spotAngle * 0.5f * ((float)3.141592653589793 / 180f));
			float num2 = global::ReSekai.Decompiler.NativeImports.cosf(spotAngle * 0.5f * ((float)3.141592653589793 / 180f) * innerSpotPercent01);
			float num3 = forward.z * wo.z + (forward.x * wo.x + forward.y * wo.y);
			float num4 = 0f;
			float num5 = num3;
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			float num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5))))));
			float num9 = 0f;
			float num10 = num;
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			float num13 = num8 - ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10))))));
			float num14 = 0f;
			float num15 = num2;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			float num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : ((!(num15 > num14)) ? num14 : num15))))));
			float num19 = 0f;
			float num20 = num;
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
			uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			float result;
			if (!(num13 / (num18 - ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 & num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num22)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num21)) : ((!(num20 > num19)) ? num19 : num20))))))) < 0f))
			{
				float num23 = forward.z * wo.z + (forward.x * wo.x + forward.y * wo.y);
				float num24 = 0f;
				float num25 = num23;
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				float num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 & num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num27)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num26)) : ((!(num25 > num24)) ? num24 : num25))))));
				float num29 = 0f;
				float num30 = num;
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
				uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				float num33 = num28 - ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 & num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num32)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num31)) : ((!(num30 > num29)) ? num29 : num30))))));
				float num34 = 0f;
				float num35 = num2;
				uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
				float num38 = ((num35 == num34) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 & num37)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num37)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num36)) : ((!(num35 > num34)) ? num34 : num35))))));
				float num39 = 0f;
				float num40 = num;
				uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
				float num43 = num33 / (num38 - ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 & num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num42)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num41)) : ((!(num40 > num39)) ? num39 : num40)))))));
				float num44 = 1f;
				float num45 = num43;
				uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
				uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
				result = ((num45 == num44) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | num47)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : ((!(num45 < num44)) ? num44 : num45))))));
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		public static float ShapeAttenuationSpotBoxLight(global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 wo)
		{
			return (!(forward.z * wo.z + (forward.x * wo.x + forward.y * wo.y) >= 0f)) ? 0f : 1f;
		}

		public static float ShapeAttenuationSpotPyramidLight(global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 wo)
		{
			return (!(forward.z * wo.z + (forward.x * wo.x + forward.y * wo.y) >= 0f)) ? 0f : 1f;
		}

		public static float ShapeAttenuationAreaTubeLight(global::UnityEngine.Vector3 lightPositionWS, global::UnityEngine.Vector3 lightSide, float lightWidth, global::UnityEngine.Camera cam)
		{
			global::UnityEngine.Vector3 right = cam.transform.right;
			global::UnityEngine.Vector3 right2 = cam.transform.right;
			global::UnityEngine.Vector3 p = cam.transform.InverseTransformPoint(new global::UnityEngine.Vector3
			{
				x = lightPositionWS.x + lightSide.x * lightWidth * 0.5f,
				y = lightPositionWS.y + lightSide.y * lightWidth * 0.5f,
				z = lightPositionWS.z + lightSide.z * lightWidth * 0.5f
			});
			global::UnityEngine.Vector3 p2 = cam.transform.InverseTransformPoint(new global::UnityEngine.Vector3
			{
				x = lightPositionWS.x - lightSide.x * lightWidth * 0.5f,
				y = lightPositionWS.y - lightSide.y * lightWidth * 0.5f,
				z = lightPositionWS.z - lightSide.z * lightWidth * 0.5f
			});
			float num = DiffLineIntegral(cam.transform.InverseTransformPoint(new global::UnityEngine.Vector3
			{
				x = lightPositionWS.x + right.x * lightWidth * 0.5f,
				y = lightPositionWS.y + right.y * lightWidth * 0.5f,
				z = lightPositionWS.z + right.z * lightWidth * 0.5f
			}), cam.transform.InverseTransformPoint(new global::UnityEngine.Vector3
			{
				x = lightPositionWS.x - right2.x * lightWidth * 0.5f,
				y = lightPositionWS.y - right2.y * lightWidth * 0.5f,
				z = lightPositionWS.z - right2.z * lightWidth * 0.5f
			}));
			float num2 = DiffLineIntegral(p, p2);
			return (!(num > 0f)) ? 1f : (num2 / num);
			static float DiffLineIntegral(global::UnityEngine.Vector3 vector2, global::UnityEngine.Vector3 vector)
			{
				float num5;
				float num6;
				float num7;
				if ((float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y))) > 1E-05f)
				{
					float num3 = (vector.z - vector2.z) / (float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y)));
					float num4 = (vector.x - vector2.x) / (float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y)));
					num5 = (vector.y - vector2.y) / (float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y)));
					num6 = num4;
					num7 = num3;
				}
				else
				{
					num6 = global::UnityEngine.Vector3.zero.x;
					num5 = global::UnityEngine.Vector3.zero.y;
					num7 = global::UnityEngine.Vector3.zero.z;
				}
				if (vector2.z <= 0f && vector.z <= 0f)
				{
					return 0f;
				}
				float num8;
				float num9;
				float num10;
				if (!(vector2.z < 0f))
				{
					float z = vector2.z;
					float x = vector2.x;
					num8 = vector2.y;
					num9 = x;
					num10 = z;
				}
				else
				{
					float num11 = (vector2.z * vector.z - vector2.z * vector.z) / (vector.z - vector2.z);
					float num12 = (vector2.x * vector.z - vector2.z * vector.x) / (vector.z - vector2.z);
					num8 = (vector2.y * vector.z - vector2.z * vector.y) / (vector.z - vector2.z);
					num9 = num12;
					num10 = num11;
				}
				float num15;
				float num16;
				float num17;
				if (vector.z < 0f)
				{
					float num13 = (vector.z * num10 - vector.z * num10) / (num10 - vector.z);
					float num14 = (vector.x * num10 - vector.z * num9) / (num10 - vector.z);
					num15 = (vector.y * num10 - vector.z * num8) / (num10 - vector.z);
					num16 = num14;
					num17 = num13;
				}
				else
				{
					float z2 = vector.z;
					float x2 = vector.x;
					num15 = vector.y;
					num16 = x2;
					num17 = z2;
				}
				float num18 = global::ReSekai.Decompiler.NativeImports.atanf((num7 * num17 + (num6 * num16 + num5 * num15)) / (float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))));
				float num19 = global::ReSekai.Decompiler.NativeImports.atanf((num7 * num10 + (num6 * num9 + num5 * num8)) / (float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))));
				return (num7 * ((num7 * num17 + (num6 * num16 + num5 * num15)) * (num7 * num17 + (num6 * num16 + num5 * num15)) / ((float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) * ((float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) * (float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) + (num7 * num17 + (num6 * num16 + num5 * num15)) * (num7 * num17 + (num6 * num16 + num5 * num15)))) - (num7 * num10 + (num6 * num9 + num5 * num8)) * (num7 * num10 + (num6 * num9 + num5 * num8)) / ((float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) * ((num7 * num10 + (num6 * num9 + num5 * num8)) * (num7 * num10 + (num6 * num9 + num5 * num8)) + (float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) * (float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8)))))))) + (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * ((num7 * num17 + (num6 * num16 + num5 * num15)) / ((float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) * ((float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) * (float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) + (num7 * num17 + (num6 * num16 + num5 * num15)) * (num7 * num17 + (num6 * num16 + num5 * num15)))) + num18 / ((float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) * (float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8)))))) - ((num7 * num10 + (num6 * num9 + num5 * num8)) / ((float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) * ((num7 * num10 + (num6 * num9 + num5 * num8)) * (num7 * num10 + (num6 * num9 + num5 * num8)) + (float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) * (float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))))) + num19 / ((float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))) * (float)global::System.Math.Sqrt((num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num10 - num7 * (num7 * num10 + (num6 * num9 + num5 * num8))) + ((num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num9 - num6 * (num7 * num10 + (num6 * num9 + num5 * num8))) + (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))) * (num8 - num5 * (num7 * num10 + (num6 * num9 + num5 * num8))))))))) / (float)3.141592653589793;
			}
		}

		public static float ShapeAttenuationAreaRectangleLight(global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 wo)
		{
			float num = forward.z * wo.z + (forward.x * wo.x + forward.y * wo.y);
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))));
		}

		public static float ShapeAttenuationAreaDiscLight(global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 wo)
		{
			float num = forward.z * wo.z + (forward.x * wo.x + forward.y * wo.y);
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))));
		}

		private static bool IsLensFlareSRPHidden(global::UnityEngine.Camera cam, LensFlareComponentSRP comp, LensFlareDataSRP data)
		{
			if (comp.enabled && comp.gameObject.activeSelf && comp.gameObject.activeInHierarchy && !(data == null))
			{
				LensFlareDataElementSRP[] elements = data.elements;
				if (elements != null && elements.Length != 0 && !(comp.intensity <= 0f))
				{
					return (((uint)cam.cullingMask >> comp.gameObject.layer) & 1) == 0;
				}
			}
			return true;
		}

		public static global::UnityEngine.Vector4 GetFlareData0(global::UnityEngine.Vector2 screenPos, global::UnityEngine.Vector2 translationScale, global::UnityEngine.Vector2 rayOff0, global::UnityEngine.Vector2 vLocalScreenRatio, float angleDeg, float position, float angularOffset, global::UnityEngine.Vector2 positionOffset, bool autoRotate)
		{
			bool graphicsUVStartsAtTop = global::UnityEngine.SystemInfo.graphicsUVStartsAtTop;
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(angularOffset * (-(float)3.141592653589793 / 180f), ref sine, ref cosine);
			float num5;
			if (autoRotate)
			{
				float num2;
				float num3;
				if ((float)global::System.Math.Sqrt((cosine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) - sine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) * (cosine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) - sine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) + (sine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) + cosine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) * (sine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) + cosine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y))) > 1E-05f)
				{
					float num = (sine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) + cosine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) / (float)global::System.Math.Sqrt((cosine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) - sine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) * (cosine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) - sine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) + (sine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) + cosine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) * (sine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) + cosine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)));
					num2 = (cosine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) - sine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) / (float)global::System.Math.Sqrt((cosine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) - sine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) * (cosine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) - sine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) + (sine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) + cosine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)) * (sine * ((screenPos.x + screenPos.x * (position + -1f)) * -translationScale.x) + cosine * ((screenPos.y + screenPos.y * (position + -1f)) * -translationScale.y)));
					num3 = num;
				}
				else
				{
					num2 = global::UnityEngine.Vector2.zero.x;
					num3 = global::UnityEngine.Vector2.zero.y;
				}
				float num4 = global::ReSekai.Decompiler.NativeImports.atan2f(translationScale.y * (vLocalScreenRatio.y * num3), translationScale.x * (vLocalScreenRatio.x * num2));
				num5 = ((!graphicsUVStartsAtTop) ? (-angleDeg) : angleDeg) + 180f + num4 * -57.29578f;
			}
			else
			{
				num5 = ((!graphicsUVStartsAtTop) ? (-angleDeg) : angleDeg) + 180f;
			}
			float sine2 = default;
			float cosine2 = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(num5 * ((float)3.141592653589793 / 180f), ref sine2, ref cosine2);
			return new global::UnityEngine.Vector4
			{
				x = cosine2,
				y = -sine2,
				z = translationScale.x * rayOff0.x + positionOffset.x,
				w = translationScale.y * rayOff0.y - ((!graphicsUVStartsAtTop) ? (-positionOffset.y) : positionOffset.y)
			};
		}

		private static global::UnityEngine.Vector2 GetLensFlareRayOffset(global::UnityEngine.Vector2 screenPos, float position, float globalCos0, float globalSin0)
		{
			return new global::UnityEngine.Vector2
			{
				x = (screenPos.y + screenPos.y * (position + -1f)) * globalSin0 - (screenPos.x + screenPos.x * (position + -1f)) * globalCos0,
				y = -(screenPos.y + screenPos.y * (position + -1f)) * globalCos0 - (screenPos.x + screenPos.x * (position + -1f)) * globalSin0
			};
		}

		private static global::UnityEngine.Vector3 WorldToViewport(global::UnityEngine.Camera camera, bool isLocalLight, bool isCameraRelative, global::UnityEngine.Matrix4x4 viewProjMatrix, global::UnityEngine.Vector3 positionWS)
		{
			if (isLocalLight)
			{
				return WorldToViewportLocal(isCameraRelative, viewProjMatrix, camera.transform.position, positionWS);
			}
			return WorldToViewportDistance(camera, positionWS);
		}

		private static global::UnityEngine.Vector3 WorldToViewportLocal(bool isCameraRelative, global::UnityEngine.Matrix4x4 viewProjMatrix, global::UnityEngine.Vector3 cameraPosWS, global::UnityEngine.Vector3 positionWS)
		{
			global::UnityEngine.Vector4 vector = viewProjMatrix * new global::UnityEngine.Vector4
			{
				x = ((!isCameraRelative) ? positionWS.x : (positionWS.x - cameraPosWS.x)),
				y = ((!isCameraRelative) ? positionWS.y : (positionWS.y - cameraPosWS.y)),
				z = ((!isCameraRelative) ? positionWS.z : (positionWS.z - cameraPosWS.z))
			};
			return new global::UnityEngine.Vector3
			{
				x = vector.x / vector.w * 0.5f + 0.5f,
				y = 1f - (vector.y / vector.w * 0.5f + 0.5f),
				z = vector.w
			};
		}

		private static global::UnityEngine.Vector3 WorldToViewportDistance(global::UnityEngine.Camera cam, global::UnityEngine.Vector3 positionWS)
		{
			global::UnityEngine.Vector4 vector = cam.worldToCameraMatrix * new global::UnityEngine.Vector4
			{
				x = positionWS.x,
				y = positionWS.y,
				z = positionWS.z
			};
			global::UnityEngine.Vector4 vector2 = cam.projectionMatrix * vector;
			return new global::UnityEngine.Vector3
			{
				x = vector2.x / vector2.w * 0.5f + 0.5f,
				y = vector2.y / vector2.w * 0.5f + 0.5f,
				z = vector2.w
			};
		}

		public static bool IsCloudLayerOpacityNeeded(global::UnityEngine.Camera cam)
		{
			if (Instance.IsEmpty())
			{
				return false;
			}
			if (Instance == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.LensFlareCommonSRP.LensFlareCompInfo>.Enumerator enumerator = m_Data.GetEnumerator();
			bool flag;
			int num;
			while (true)
			{
				LensFlareComponentSRP comp;
				bool flag2;
				try
				{
					flag = enumerator.MoveNext();
					if (flag)
					{
						if (enumerator.Current == null || enumerator.Current.comp == null)
						{
							continue;
						}
						comp = enumerator.Current.comp;
						flag2 = IsLensFlareSRPHidden(cam, comp, comp.lensFlareData);
						goto IL_016f;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						flag = false;
						num = 0;
						break;
					}
					throw;
				}
				num = 7;
				IL_0221:
				enumerator.Dispose();
				break;
				IL_016f:
				if (flag2 || !comp.useOcclusion || comp.sampleCount == 0 || !comp.useBackgroundCloudOcclusion)
				{
					continue;
				}
				num = 6;
				goto IL_0221;
			}
			return flag && num == 6;
		}

		private static void SetOcclusionPermutation(CommandBuffer cmd, bool useBackgroundCloudOcclusion, bool volumetricCloudOcclusion, bool hasCloudLayer, int _FlareCloudOpacity, int _FlareSunOcclusionTex, global::UnityEngine.Texture cloudOpacityTexture, global::UnityEngine.Texture sunOcclusionTexture)
		{
			if (useBackgroundCloudOcclusion && hasCloudLayer)
			{
				cmd.EnableShaderKeyword("FLARE_CLOUD_BACKGROUND_OCCLUSION");
				cmd.SetGlobalTexture(_FlareCloudOpacity, cloudOpacityTexture);
			}
			else
			{
				cmd.DisableShaderKeyword("FLARE_CLOUD_BACKGROUND_OCCLUSION");
			}
			if (sunOcclusionTexture != null && volumetricCloudOcclusion)
			{
				cmd.EnableShaderKeyword("FLARE_VOLUMETRIC_CLOUD_OCCLUSION");
				cmd.SetGlobalTexture(_FlareSunOcclusionTex, sunOcclusionTexture);
			}
			else
			{
				cmd.DisableShaderKeyword("FLARE_VOLUMETRIC_CLOUD_OCCLUSION");
			}
		}

		public static void ComputeOcclusion(global::UnityEngine.Material lensFlareShader, global::UnityEngine.Camera cam, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, global::UnityEngine.Vector3 cameraPositionWS, global::UnityEngine.Matrix4x4 viewProjMatrix, CommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, global::UnityEngine.Texture cloudOpacityTexture, global::UnityEngine.Texture sunOcclusionTexture, int _FlareOcclusionTex, int _FlareCloudOpacity, int _FlareOcclusionIndex, int _FlareTex, int _FlareColorValue, int _FlareSunOcclusionTex, int _FlareData0, int _FlareData1, int _FlareData2, int _FlareData3, int _FlareData4)
		{
			if (!IsOcclusionRTCompatible() || Instance.IsEmpty())
			{
				return;
			}
			CoreUtils.SetRenderTarget(cmd, occlusionRT);
			if (!taaEnabled)
			{
				cmd.ClearRenderTarget(clearDepth: false, clearColor: true, new global::UnityEngine.Color
				{
					a = 1f
				});
			}
			foreach (LensFlareCompInfo datum in m_Data)
			{
				if (datum == null || datum.comp == null)
				{
					continue;
				}
				LensFlareComponentSRP comp = datum.comp;
				if (IsLensFlareSRPHidden(cam, comp, comp.lensFlareData) || !comp.useOcclusion || comp.sampleCount == 0)
				{
					continue;
				}
				global::UnityEngine.Light component = comp.GetComponent<global::UnityEngine.Light>();
				bool flag;
				float num4;
				float num5;
				float num6;
				sbyte b;
				if (component != null && component.type == global::UnityEngine.LightType.Directional)
				{
					global::UnityEngine.Vector3 forward = component.transform.forward;
					float farClipPlane = cam.farClipPlane;
					float num = farClipPlane * -forward.x;
					float num2 = farClipPlane * -forward.y;
					float num3 = farClipPlane * -forward.z;
					flag = true;
					num4 = num3;
					num5 = num2;
					num6 = num;
					b = 1;
				}
				else
				{
					global::UnityEngine.Vector3 position = comp.transform.position;
					float x = position.x;
					float y = position.y;
					float z = position.z;
					flag = false;
					num4 = z;
					num5 = y;
					num6 = x;
					b = 0;
				}
				global::UnityEngine.Vector3 vector = WorldToViewport(cam, (byte)(sbyte)((byte)b ^ (byte)1) != 0, isCameraRelative, viewProjMatrix, new global::UnityEngine.Vector3
				{
					x = num6,
					y = num5,
					z = num4
				});
				float x2;
				float num7;
				if (usePanini && cam == global::UnityEngine.Camera.main)
				{
					global::UnityEngine.Vector2 vector2 = DoPaniniProjection(fieldOfView: cam.fieldOfView, screenPos: new global::UnityEngine.Vector2
					{
						x = vector.x,
						y = vector.y
					}, actualWidth: actualWidth, actualHeight: actualHeight, paniniProjectionCropToFit: paniniCropToFit, paniniProjectionDistance: paniniDistance);
					float y2 = vector2.y;
					x2 = vector2.x;
					num7 = y2;
				}
				else
				{
					if (vector.z < 0f)
					{
						continue;
					}
					float y3 = vector.y;
					x2 = vector.x;
					num7 = y3;
				}
				if (!comp.allowOffScreen && (num7 > 1f || x2 < 0f || x2 > 1f || num7 < 0f))
				{
					continue;
				}
				global::UnityEngine.Vector3 forward2 = cam.transform.forward;
				if ((num4 - cameraPositionWS.z) * forward2.z + ((num6 - cameraPositionWS.x) * forward2.x + (num5 - cameraPositionWS.y) * forward2.y) < 0f)
				{
					continue;
				}
				float num8;
				float num9;
				float num10;
				float num11;
				if (flag)
				{
					global::UnityEngine.Vector3 forward3 = comp.transform.forward;
					float x3 = forward3.x;
					float y4 = forward3.y;
					float z2 = forward3.z;
					num8 = 1f;
					num9 = z2;
					num10 = y4;
					num11 = x3;
				}
				else
				{
					global::UnityEngine.AnimationCurve distanceAttenuationCurve = comp.distanceAttenuationCurve;
					float maxAttenuationDistance = comp.maxAttenuationDistance;
					float maxAttenuationScale = comp.maxAttenuationScale;
					num8 = ((distanceAttenuationCurve.length <= 0) ? 1f : comp.distanceAttenuationCurve.Evaluate((float)global::System.Math.Sqrt((num4 - cameraPositionWS.z) * (num4 - cameraPositionWS.z) + ((num6 - cameraPositionWS.x) * (num6 - cameraPositionWS.x) + (num5 - cameraPositionWS.y) * (num5 - cameraPositionWS.y))) / maxAttenuationDistance));
					if (comp.scaleByDistanceCurve.length >= 1)
					{
						float num12 = comp.scaleByDistanceCurve.Evaluate((float)global::System.Math.Sqrt((num4 - cameraPositionWS.z) * (num4 - cameraPositionWS.z) + ((num6 - cameraPositionWS.x) * (num6 - cameraPositionWS.x) + (num5 - cameraPositionWS.y) * (num5 - cameraPositionWS.y))) / maxAttenuationScale);
					}
					global::UnityEngine.Vector3 position2 = cam.transform.position;
					global::UnityEngine.Vector3 position3 = comp.transform.position;
					if ((float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y))) > 1E-05f)
					{
						float num13 = (position2.x - position3.x) / (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)));
						float num14 = (position2.y - position3.y) / (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)));
						num9 = (position2.z - position3.z) / (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)));
						num10 = num14;
						num11 = num13;
					}
					else
					{
						num11 = global::UnityEngine.Vector3.zero.x;
						num10 = global::UnityEngine.Vector3.zero.y;
						num9 = global::UnityEngine.Vector3.zero.z;
					}
				}
				float occlusionOffset = comp.occlusionOffset;
				global::UnityEngine.Vector3 vector3 = WorldToViewport(cam, (byte)(sbyte)((byte)b ^ (byte)1) != 0, isCameraRelative, viewProjMatrix, new global::UnityEngine.Vector3
				{
					x = num6 + num11 * occlusionOffset,
					y = num5 + num10 * occlusionOffset,
					z = num4 + num9 * occlusionOffset
				});
				float num15 = ((!flag) ? comp.occlusionRadius : comp.celestialProjectedOcclusionRadius(cam));
				global::UnityEngine.Vector3 up = cam.transform.up;
				global::UnityEngine.Vector3 vector4 = WorldToViewport(cam, (byte)(sbyte)((byte)b ^ (byte)1) != 0, isCameraRelative, viewProjMatrix, new global::UnityEngine.Vector3
				{
					x = num6 + num15 * up.x,
					y = num5 + num15 * up.y,
					z = num4 + num15 * up.z
				});
				uint sampleCount = comp.sampleCount;
				cmd.SetGlobalVector(_FlareData1, new global::UnityEngine.Vector4
				{
					x = (float)global::System.Math.Sqrt((vector4.x - x2) * (vector4.x - x2) + (vector4.y - num7) * (vector4.y - num7)),
					y = sampleCount,
					z = vector3.z,
					w = actualHeight / actualWidth
				});
				SetOcclusionPermutation(cmd, comp.useBackgroundCloudOcclusion, comp.volumetricCloudOcclusion, hasCloudLayer, _FlareCloudOpacity, _FlareSunOcclusionTex, cloudOpacityTexture, sunOcclusionTexture);
				cmd.EnableShaderKeyword("FLARE_COMPUTE_OCCLUSION");
				bool graphicsUVStartsAtTop = global::UnityEngine.SystemInfo.graphicsUVStartsAtTop;
				if (!(num8 * (((comp.radialScreenAttenuationCurve.length <= 0) ? 1f : comp.radialScreenAttenuationCurve.Evaluate((!(global::System.Math.Abs(x2 + x2 + -1f) > global::System.Math.Abs(num7 + num7 + -1f))) ? global::System.Math.Abs(num7 + num7 + -1f) : global::System.Math.Abs(x2 + x2 + -1f))) * comp.intensity) <= 0f))
				{
					bool allowOffScreen = comp.allowOffScreen;
					cmd.SetGlobalVector(_FlareData3, new global::UnityEngine.Vector4
					{
						x = (allowOffScreen ? 1f : (-1f)),
						y = 0.999999f,
						z = 54.59815f,
						w = 1f / 3f
					});
					cmd.SetGlobalVector(_FlareData0, GetFlareData0(translationScale: global::UnityEngine.Vector2.one, positionOffset: global::UnityEngine.Vector2.zero, screenPos: new global::UnityEngine.Vector2
					{
						x = x2 + x2 + -1f,
						y = ((!graphicsUVStartsAtTop) ? (num7 + num7 + -1f) : (-(num7 + num7 + -1f)))
					}, rayOff0: new global::UnityEngine.Vector2
					{
						x = (((!graphicsUVStartsAtTop) ? (num7 + num7 + -1f) : (-(num7 + num7 + -1f))) - ((!graphicsUVStartsAtTop) ? (num7 + num7 + -1f) : (-(num7 + num7 + -1f)))) * 0f - (x2 + x2 + -1f - (x2 + x2 + -1f)),
						y = -(((!graphicsUVStartsAtTop) ? (num7 + num7 + -1f) : (-(num7 + num7 + -1f))) - ((!graphicsUVStartsAtTop) ? (num7 + num7 + -1f) : (-(num7 + num7 + -1f)))) - (x2 + x2 + -1f - (x2 + x2 + -1f)) * 0f
					}, vLocalScreenRatio: new global::UnityEngine.Vector2
					{
						x = actualWidth / actualHeight,
						y = 1f
					}, angleDeg: 0f, position: 0f, angularOffset: 0f, autoRotate: false));
					cmd.SetGlobalVector(_FlareData2, new global::UnityEngine.Vector4
					{
						x = x2 + x2 + -1f,
						y = ((!graphicsUVStartsAtTop) ? (num7 + num7 + -1f) : (-(num7 + num7 + -1f)))
					});
					int index = datum.index;
					int num16 = frameIdx;
					int num17 = mergeNeeded;
					cmd.SetViewport(new global::UnityEngine.Rect(index, (!taaEnabled) ? 0f : ((float)(num17 + num16)), 1f, 1f));
					Blitter.DrawQuad(cmd, lensFlareShader, 4);
				}
			}
			if (taaEnabled)
			{
				cmd.SetRenderTarget(occlusionRT?.m_NameID ?? default(RenderTargetIdentifier));
				int count = m_Data.Count;
				int num18 = maxLensFlareWithOcclusion;
				int num19 = maxLensFlareWithOcclusionTemporalSample;
				cmd.SetViewport(new global::UnityEngine.Rect(count, 0f, num18 - count, mergeNeeded + num19));
				cmd.ClearRenderTarget(clearDepth: false, clearColor: true, new global::UnityEngine.Color
				{
					a = 1f
				});
			}
			int num20 = frameIdx;
			int num21 = maxLensFlareWithOcclusionTemporalSample;
			int num22 = num20 + 1;
			int num23 = num20 + 1;
			int num24 = num21;
			int num25 = num23;
			frameIdx = num22 - num24 switch
			{
				0 => 0, 
				-1 => -num25, 
				_ => num25 / num24, 
			} * num21;
		}

		public static void DoLensFlareDataDrivenCommon(global::UnityEngine.Material lensFlareShader, global::UnityEngine.Camera cam, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, global::UnityEngine.Vector3 cameraPositionWS, global::UnityEngine.Matrix4x4 viewProjMatrix, CommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, global::UnityEngine.Texture cloudOpacityTexture, global::UnityEngine.Texture sunOcclusionTexture, RenderTargetIdentifier colorBuffer, global::System.Func<global::UnityEngine.Light, global::UnityEngine.Camera, global::UnityEngine.Vector3, float> GetLensFlareLightAttenuation, int _FlareOcclusionRemapTex, int _FlareOcclusionTex, int _FlareOcclusionIndex, int _FlareCloudOpacity, int _FlareSunOcclusionTex, int _FlareTex, int _FlareColorValue, int _FlareData0, int _FlareData1, int _FlareData2, int _FlareData3, int _FlareData4, bool debugView)
		{
			if (Instance.IsEmpty())
			{
				return;
			}
			CoreUtils.SetRenderTarget(cmd, colorBuffer);
			cmd.SetViewport(new global::UnityEngine.Rect(0f, 0f, actualWidth, actualHeight));
			if (debugView)
			{
				cmd.ClearRenderTarget(clearDepth: false, clearColor: true, new global::UnityEngine.Color
				{
					a = 1f
				});
			}
			float sine = default;
			float cosine = default;
			foreach (LensFlareCompInfo datum in m_Data)
			{
				if (datum == null || datum.comp == null)
				{
					continue;
				}
				LensFlareComponentSRP comp = datum.comp;
				LensFlareDataSRP lensFlareData = comp.lensFlareData;
				if (IsLensFlareSRPHidden(cam, comp, lensFlareData))
				{
					continue;
				}
				global::UnityEngine.Light component = comp.GetComponent<global::UnityEngine.Light>();
				bool flag;
				float num4;
				float num5;
				float num6;
				sbyte b;
				if (component != null && component.type == global::UnityEngine.LightType.Directional)
				{
					global::UnityEngine.Vector3 forward = component.transform.forward;
					float farClipPlane = cam.farClipPlane;
					float num = farClipPlane * -forward.x;
					float num2 = farClipPlane * -forward.y;
					float num3 = farClipPlane * -forward.z;
					flag = true;
					num4 = num3;
					num5 = num2;
					num6 = num;
					b = 1;
				}
				else
				{
					global::UnityEngine.Vector3 position = comp.transform.position;
					float x = position.x;
					float y = position.y;
					float z = position.z;
					flag = false;
					num4 = z;
					num5 = y;
					num6 = x;
					b = 0;
				}
				global::UnityEngine.Vector3 vector = WorldToViewport(cam, (byte)(sbyte)((byte)b ^ (byte)1) != 0, isCameraRelative, viewProjMatrix, new global::UnityEngine.Vector3
				{
					x = num6,
					y = num5,
					z = num4
				});
				float x2;
				float num7;
				if (usePanini && cam == global::UnityEngine.Camera.main)
				{
					global::UnityEngine.Vector2 vector2 = DoPaniniProjection(fieldOfView: cam.fieldOfView, screenPos: new global::UnityEngine.Vector2
					{
						x = vector.x,
						y = vector.y
					}, actualWidth: actualWidth, actualHeight: actualHeight, paniniProjectionCropToFit: paniniCropToFit, paniniProjectionDistance: paniniDistance);
					float y2 = vector2.y;
					x2 = vector2.x;
					num7 = y2;
				}
				else
				{
					if (vector.z < 0f)
					{
						continue;
					}
					float y3 = vector.y;
					x2 = vector.x;
					num7 = y3;
				}
				if (!comp.allowOffScreen && (num7 > 1f || x2 < 0f || x2 > 1f || num7 < 0f))
				{
					continue;
				}
				global::UnityEngine.Vector3 forward2 = cam.transform.forward;
				if ((num4 - cameraPositionWS.z) * forward2.z + ((num6 - cameraPositionWS.x) * forward2.x + (num5 - cameraPositionWS.y) * forward2.y) < 0f)
				{
					continue;
				}
				float num8;
				float num9;
				if (flag)
				{
					num8 = 1f;
					num9 = 1f;
				}
				else
				{
					global::UnityEngine.AnimationCurve distanceAttenuationCurve = comp.distanceAttenuationCurve;
					float maxAttenuationDistance = comp.maxAttenuationDistance;
					float maxAttenuationScale = comp.maxAttenuationScale;
					num8 = ((distanceAttenuationCurve.length <= 0) ? 1f : comp.distanceAttenuationCurve.Evaluate((float)global::System.Math.Sqrt((num4 - cameraPositionWS.z) * (num4 - cameraPositionWS.z) + ((num6 - cameraPositionWS.x) * (num6 - cameraPositionWS.x) + (num5 - cameraPositionWS.y) * (num5 - cameraPositionWS.y))) / maxAttenuationDistance));
					num9 = ((comp.scaleByDistanceCurve.length <= 0) ? 1f : comp.scaleByDistanceCurve.Evaluate((float)global::System.Math.Sqrt((num4 - cameraPositionWS.z) * (num4 - cameraPositionWS.z) + ((num6 - cameraPositionWS.x) * (num6 - cameraPositionWS.x) + (num5 - cameraPositionWS.y) * (num5 - cameraPositionWS.y))) / maxAttenuationScale));
				}
				float num10;
				if (!(component != null))
				{
					num10 = 1f;
				}
				else if (!comp.attenuationByLightShape)
				{
					num10 = 1f;
				}
				else
				{
					float num13;
					float num14;
					float num15;
					if ((float)global::System.Math.Sqrt((num4 - cameraPositionWS.z) * (num4 - cameraPositionWS.z) + ((num6 - cameraPositionWS.x) * (num6 - cameraPositionWS.x) + (num5 - cameraPositionWS.y) * (num5 - cameraPositionWS.y))) > 1E-05f)
					{
						float num11 = (num6 - cameraPositionWS.x) / (float)global::System.Math.Sqrt((num4 - cameraPositionWS.z) * (num4 - cameraPositionWS.z) + ((num6 - cameraPositionWS.x) * (num6 - cameraPositionWS.x) + (num5 - cameraPositionWS.y) * (num5 - cameraPositionWS.y)));
						float num12 = (num5 - cameraPositionWS.y) / (float)global::System.Math.Sqrt((num4 - cameraPositionWS.z) * (num4 - cameraPositionWS.z) + ((num6 - cameraPositionWS.x) * (num6 - cameraPositionWS.x) + (num5 - cameraPositionWS.y) * (num5 - cameraPositionWS.y)));
						num13 = (num4 - cameraPositionWS.z) / (float)global::System.Math.Sqrt((num4 - cameraPositionWS.z) * (num4 - cameraPositionWS.z) + ((num6 - cameraPositionWS.x) * (num6 - cameraPositionWS.x) + (num5 - cameraPositionWS.y) * (num5 - cameraPositionWS.y)));
						num14 = num12;
						num15 = num11;
					}
					else
					{
						num15 = global::UnityEngine.Vector3.zero.x;
						num14 = global::UnityEngine.Vector3.zero.y;
						num13 = global::UnityEngine.Vector3.zero.z;
					}
					num10 = GetLensFlareLightAttenuation(component, cam, new global::UnityEngine.Vector3
					{
						x = -num15,
						y = -num14,
						z = -num13
					});
				}
				bool graphicsUVStartsAtTop = global::UnityEngine.SystemInfo.graphicsUVStartsAtTop;
				_003C_003Ec__DisplayClass40_0 obj;
				float num17;
				if (!flag || graphicsUVStartsAtTop)
				{
					float num16 = -(num7 + num7 + -1f);
					obj = new _003C_003Ec__DisplayClass40_0
					{
						screenPos = 
						{
							x = x2 + x2 + -1f,
							y = -(num7 + num7 + -1f)
						}
					};
					num17 = num16;
				}
				else
				{
					float num18 = num7 + num7 + -1f;
					obj = new _003C_003Ec__DisplayClass40_0
					{
						screenPos = 
						{
							x = x2 + x2 + -1f,
							y = num7 + num7 + -1f
						}
					};
					num17 = num18;
				}
				float num19 = ((comp.radialScreenAttenuationCurve.length <= 0) ? 1f : comp.radialScreenAttenuationCurve.Evaluate((!(global::System.Math.Abs(x2 + x2 + -1f) > global::System.Math.Abs(num17))) ? global::System.Math.Abs(num17) : global::System.Math.Abs(x2 + x2 + -1f)));
				float intensity = comp.intensity;
				if (num8 * (num19 * intensity) <= 0f)
				{
					continue;
				}
				global::UnityEngine.Vector3 position2 = cam.transform.position;
				global::UnityEngine.Vector3 position3 = comp.transform.position;
				float num22;
				float num23;
				float num24;
				if ((float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y))) > 1E-05f)
				{
					float num20 = (position2.x - position3.x) / (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)));
					float num21 = (position2.y - position3.y) / (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)));
					num22 = (position2.z - position3.z) / (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)));
					num23 = num21;
					num24 = num20;
				}
				else
				{
					num24 = global::UnityEngine.Vector3.zero.x;
					num23 = global::UnityEngine.Vector3.zero.y;
					num22 = global::UnityEngine.Vector3.zero.z;
				}
				float occlusionOffset = comp.occlusionOffset;
				global::UnityEngine.Vector3 vector3 = WorldToViewport(cam, (byte)(sbyte)((byte)b ^ (byte)1) != 0, isCameraRelative, viewProjMatrix, new global::UnityEngine.Vector3
				{
					x = num6 + num24 * occlusionOffset,
					y = num5 + num23 * occlusionOffset,
					z = num4 + num22 * occlusionOffset
				});
				float num25 = ((!flag) ? comp.occlusionRadius : comp.celestialProjectedOcclusionRadius(cam));
				global::UnityEngine.Vector3 up = cam.transform.up;
				global::UnityEngine.Vector3 vector4 = WorldToViewport(cam, (byte)(sbyte)((byte)b ^ (byte)1) != 0, isCameraRelative, viewProjMatrix, new global::UnityEngine.Vector3
				{
					x = num6 + num25 * up.x,
					y = num5 + num25 * up.y,
					z = num4 + num25 * up.z
				});
				uint sampleCount = comp.sampleCount;
				cmd.SetGlobalVector(_FlareData1, new global::UnityEngine.Vector4
				{
					x = (float)global::System.Math.Sqrt((vector4.x - x2) * (vector4.x - x2) + (vector4.y - num7) * (vector4.y - num7)),
					y = sampleCount,
					z = vector3.z,
					w = actualHeight / actualWidth
				});
				if (comp.useOcclusion)
				{
					cmd.SetGlobalTexture(_FlareOcclusionTex, occlusionRT?.m_NameID ?? default(RenderTargetIdentifier));
					cmd.EnableShaderKeyword("FLARE_HAS_OCCLUSION");
				}
				else
				{
					cmd.DisableShaderKeyword("FLARE_HAS_OCCLUSION");
				}
				if (IsOcclusionRTCompatible())
				{
					cmd.DisableShaderKeyword("FLARE_OPENGL3_OR_OPENGLCORE");
				}
				else
				{
					cmd.EnableShaderKeyword("FLARE_OPENGL3_OR_OPENGLCORE");
				}
				int index = datum.index;
				cmd.SetGlobalVector(_FlareOcclusionIndex, new global::UnityEngine.Vector4
				{
					x = index
				});
				cmd.SetGlobalTexture(_FlareOcclusionRemapTex, comp.occlusionRemapCurve.GetTexture());
				LensFlareDataElementSRP[] elements = lensFlareData.elements;
				if (elements.Length < 1)
				{
					continue;
				}
				long num26 = 0L;
				while (true)
				{
					LensFlareDataElementSRP lensFlareDataElementSRP = elements[(nint)num26];
					if (lensFlareDataElementSRP != null && lensFlareDataElementSRP.visible && (!(lensFlareDataElementSRP.lensFlareTexture == null) || lensFlareDataElementSRP.flareType != SRPLensFlareType.Image) && !(lensFlareDataElementSRP.localIntensity <= 0f) && lensFlareDataElementSRP.count >= 1)
					{
						float num27;
						float num28;
						float num29;
						float num30;
						if (!(component != null))
						{
							num27 = num8 * num10;
							num28 = num8 * num10;
							num29 = num8 * num10;
							num30 = num8 * num10;
						}
						else if (!lensFlareDataElementSRP.modulateByLightColor)
						{
							num27 = num8 * num10;
							num28 = num8 * num10;
							num29 = num8 * num10;
							num30 = num8 * num10;
						}
						else
						{
							float num34;
							float num35;
							float num36;
							float num37;
							if (component.useColorTemperature)
							{
								global::UnityEngine.Color color = component.color;
								global::UnityEngine.Color color2 = global::UnityEngine.Mathf.CorrelatedColorTemperatureToRGB(component.colorTemperature);
								float num31 = color.r * color2.r;
								float num32 = color.g * color2.g;
								float num33 = color.b * color2.b;
								num34 = color.a * color2.a;
								num35 = num33;
								num36 = num32;
								num37 = num31;
							}
							else
							{
								global::UnityEngine.Color color3 = component.color;
								float r = color3.r;
								float g = color3.g;
								float b2 = color3.b;
								num34 = color3.a;
								num35 = b2;
								num36 = g;
								num37 = r;
							}
							num27 = num8 * num10 * num37;
							num28 = num8 * num10 * num36;
							num29 = num8 * num10 * num35;
							num30 = num8 * num10 * num34;
						}
						float localIntensity = lensFlareDataElementSRP.localIntensity;
						if (!(num8 * (num19 * intensity) * localIntensity <= 0f))
						{
							float num38;
							if (lensFlareDataElementSRP.flareType == SRPLensFlareType.Image && lensFlareDataElementSRP.preserveAspectRatio)
							{
								global::UnityEngine.Texture lensFlareTexture = lensFlareDataElementSRP.lensFlareTexture;
								num38 = (float)lensFlareTexture.height / (float)lensFlareTexture.width;
							}
							else
							{
								num38 = 1f;
							}
							float num39;
							float num40;
							if (lensFlareDataElementSRP.preserveAspectRatio)
							{
								num39 = lensFlareDataElementSRP.sizeXY.x;
								num40 = lensFlareDataElementSRP.sizeXY.y;
								if (!(num38 >= 1f))
								{
									num40 = num38 * num40;
								}
								else
								{
									num39 /= num38;
								}
							}
							else
							{
								num39 = lensFlareDataElementSRP.sizeXY.x;
								num40 = lensFlareDataElementSRP.sizeXY.y;
							}
							float rotation = lensFlareDataElementSRP.rotation;
							float uniformScale = lensFlareDataElementSRP.uniformScale;
							float scale = comp.scale;
							float r2 = lensFlareDataElementSRP.tint.r;
							float g2 = lensFlareDataElementSRP.tint.g;
							float b3 = lensFlareDataElementSRP.tint.b;
							float a = lensFlareDataElementSRP.tint.a;
							float num41 = ((!global::UnityEngine.SystemInfo.graphicsUVStartsAtTop) ? (-lensFlareDataElementSRP.angularOffset) : lensFlareDataElementSRP.angularOffset);
							global::ReSekai.Decompiler.NativeImports.sincosf(num41 * (-(float)3.141592653589793 / 180f), ref sine, ref cosine);
							float position4 = lensFlareDataElementSRP.position;
							SRPLensFlareBlendMode blendMode = lensFlareDataElementSRP.blendMode;
							switch (lensFlareDataElementSRP.flareType)
							{
							case SRPLensFlareType.Polygon:
								cmd.DisableShaderKeyword("FLARE_CIRCLE");
								cmd.EnableShaderKeyword("FLARE_POLYGON");
								break;
							case SRPLensFlareType.Circle:
								cmd.EnableShaderKeyword("FLARE_CIRCLE");
								cmd.DisableShaderKeyword("FLARE_POLYGON");
								break;
							case SRPLensFlareType.Image:
								cmd.DisableShaderKeyword("FLARE_CIRCLE");
								cmd.DisableShaderKeyword("FLARE_POLYGON");
								break;
							}
							if ((uint)(lensFlareDataElementSRP.flareType + -1) < 2u)
							{
								if (lensFlareDataElementSRP.inverseSDF)
								{
									cmd.EnableShaderKeyword("FLARE_INVERSE_SDF");
								}
								else
								{
									cmd.DisableShaderKeyword("FLARE_INVERSE_SDF");
								}
							}
							else
							{
								cmd.DisableShaderKeyword("FLARE_INVERSE_SDF");
							}
							if (lensFlareDataElementSRP.lensFlareTexture != null)
							{
								cmd.SetGlobalTexture(_FlareTex, lensFlareDataElementSRP.lensFlareTexture);
							}
							float edgeOffset = lensFlareDataElementSRP.edgeOffset;
							float y4;
							if (lensFlareDataElementSRP.flareType != SRPLensFlareType.Polygon)
							{
								float num47;
								if (!(1f - edgeOffset + -1E-06f < 0f))
								{
									float num42 = 1f - edgeOffset + -1E-06f;
									float num43 = 1f;
									float num44 = num42;
									uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
									uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
									num47 = ((num44 == num43) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | num46)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : ((!(num44 < num43)) ? num43 : num44))))));
								}
								else
								{
									num47 = 0f;
								}
								y4 = num47;
							}
							else
							{
								float num53;
								if (!(1f - edgeOffset + -1E-06f < 0f))
								{
									float num48 = 1f - edgeOffset + -1E-06f;
									float num49 = 1f;
									float num50 = num48;
									uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
									uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
									num53 = ((num50 == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(num50 < num49)) ? num49 : num50))))));
								}
								else
								{
									num53 = 0f;
								}
								y4 = global::ReSekai.Decompiler.NativeImports.powf(num53 + 1f, 5f);
							}
							bool allowOffScreen = comp.allowOffScreen;
							float fallOff = lensFlareDataElementSRP.fallOff;
							float sdfRoundness = lensFlareDataElementSRP.sdfRoundness;
							float num59;
							if (!(1f - fallOff < 0f))
							{
								float num54 = 1f - fallOff;
								float num55 = 1f;
								float num56 = num54;
								uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
								uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
								num59 = ((num56 == num55) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | num58)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : ((!(num56 < num55)) ? num55 : num56))))));
							}
							else
							{
								num59 = 0f;
							}
							float num60 = 0f;
							float num61 = num59;
							uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
							uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
							float z2 = global::ReSekai.Decompiler.NativeImports.expf(((num61 == num60) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 & num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : ((!(num61 > num60)) ? num60 : num61)))))) * 4f + 0f);
							int sideCount = lensFlareDataElementSRP.sideCount;
							cmd.SetGlobalVector(_FlareData3, new global::UnityEngine.Vector4
							{
								x = (allowOffScreen ? 1f : (-1f)),
								y = y4,
								z = z2,
								w = 1f / (float)sideCount
							});
							if (lensFlareDataElementSRP.flareType == SRPLensFlareType.Polygon)
							{
								int sideCount2 = lensFlareDataElementSRP.sideCount;
								float num64 = global::ReSekai.Decompiler.NativeImports.cosf(1f / (float)sideCount2 * (float)3.141592653589793);
								float num65 = global::ReSekai.Decompiler.NativeImports.tanf(1f / (float)sideCount2 * ((float)3.141592653589793 * 2f) * 0.5f);
								cmd.SetGlobalVector(_FlareData4, new global::UnityEngine.Vector4
								{
									x = sdfRoundness,
									y = num64 - sdfRoundness * num64,
									z = 1f / (float)sideCount2 * ((float)3.141592653589793 * 2f),
									w = num65 * (num64 - sdfRoundness * num64)
								});
							}
							else
							{
								cmd.SetGlobalVector(_FlareData4, new global::UnityEngine.Vector4
								{
									x = sdfRoundness
								});
							}
							if (lensFlareDataElementSRP.allowMultipleElement)
							{
								int count = lensFlareDataElementSRP.count;
								if (count != 1)
								{
									float lengthSpread = lensFlareDataElementSRP.lengthSpread;
									switch (lensFlareDataElementSRP.distribution)
									{
									case SRPLensFlareDistribution.Curve:
									{
										if (count < 1)
										{
											break;
										}
										_003C_003Ec__DisplayClass40_1 obj12 = new _003C_003Ec__DisplayClass40_1
										{
											element = lensFlareDataElementSRP
										};
										_003C_003Ec__DisplayClass40_1 obj13 = new _003C_003Ec__DisplayClass40_1
										{
											element = lensFlareDataElementSRP
										};
										_003C_003Ec__DisplayClass40_2 obj14 = new _003C_003Ec__DisplayClass40_2
										{
											position = position4 + position4,
											globalCos0 = cosine,
											globalSin0 = sine,
											combinedScale = num9 * 0.1f * uniformScale * scale,
											usedAspectRatio = num38
										};
										int num85 = 0;
										_003C_003Ec__DisplayClass40_2 obj15 = obj14;
										_003C_003Ec__DisplayClass40_1 obj16 = obj13;
										_003C_003Ec__DisplayClass40_1 obj17 = obj12;
										while (true)
										{
											float time2 = ((count >= 2) ? ((float)num85 / (float)(count + -1)) : 0.5f);
											global::UnityEngine.Color color6 = obj17.element.colorGradient.Evaluate(time2);
											float num86 = ((obj16.element.positionCurve.length <= 0) ? 1f : obj16.element.positionCurve.Evaluate(time2));
											float lengthSpread2 = obj16.element.lengthSpread;
											float num87;
											float num88;
											if (obj16.element.enableRadialDistortion)
											{
												global::UnityEngine.AnimationCurve distortionCurve3 = obj16.element.distortionCurve;
												global::UnityEngine.Vector2 vector7 = _003CDoLensFlareDataDrivenCommon_003Eg__ComputeLocalSize_007C40_0(new global::UnityEngine.Vector2
												{
													x = sine * (num17 + num17 * (position4 + position4 + num86 * (lengthSpread2 + lengthSpread2) + -1f)) - cosine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (position4 + position4 + num86 * (lengthSpread2 + lengthSpread2) + -1f)),
													y = cosine * -(num17 + num17 * (position4 + position4 + num86 * (lengthSpread2 + lengthSpread2) + -1f)) - sine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (position4 + position4 + num86 * (lengthSpread2 + lengthSpread2) + -1f))
												}, new global::UnityEngine.Vector2
												{
													x = sine * (num17 - num17) - cosine * (x2 + x2 + -1f - (x2 + x2 + -1f)),
													y = cosine * -(num17 - num17) - sine * (x2 + x2 + -1f - (x2 + x2 + -1f))
												}, new global::UnityEngine.Vector2
												{
													x = num39 * (num9 * 0.1f * uniformScale * scale),
													y = num40 * (num9 * 0.1f * uniformScale * scale)
												}, distortionCurve3, ref obj, ref obj16, ref obj15);
												if (obj16.element == null)
												{
													throw new global::System.NullReferenceException();
												}
												_003C_003Ec__DisplayClass40_1 obj18 = obj16;
												float x8 = vector7.x;
												num87 = vector7.y;
												num88 = x8;
												obj17 = obj18;
											}
											else
											{
												obj17 = obj16;
												num88 = num39 * (num9 * 0.1f * uniformScale * scale);
												num87 = num40 * (num9 * 0.1f * uniformScale * scale);
											}
											float num89 = ((obj16.element.scaleCurve.length <= 0) ? 1f : obj17.element.scaleCurve.Evaluate(time2));
											float num90 = obj17.element.uniformAngleCurve.Evaluate(time2);
											int count5 = obj17.element.count;
											cmd.SetGlobalVector(_FlareData0, GetFlareData0(translationScale: obj17.element.translationScale, positionOffset: obj17.element.positionOffset, screenPos: new global::UnityEngine.Vector2
											{
												x = x2 + x2 + -1f,
												y = num17
											}, rayOff0: new global::UnityEngine.Vector2
											{
												x = sine * (num17 + num17 * (position4 + position4 + num86 * (lengthSpread2 + lengthSpread2) + -1f)) - cosine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (position4 + position4 + num86 * (lengthSpread2 + lengthSpread2) + -1f)),
												y = cosine * -(num17 + num17 * (position4 + position4 + num86 * (lengthSpread2 + lengthSpread2) + -1f)) - sine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (position4 + position4 + num86 * (lengthSpread2 + lengthSpread2) + -1f))
											}, vLocalScreenRatio: new global::UnityEngine.Vector2
											{
												x = actualWidth / actualHeight,
												y = 1f
											}, autoRotate: obj17.element.autoRotate, angleDeg: rotation + num90 * (180f - 180f / (float)count5), position: position4 + position4 + num86 * (lengthSpread2 + lengthSpread2), angularOffset: num41));
											cmd.SetGlobalVector(_FlareData2, new global::UnityEngine.Vector4
											{
												x = x2 + x2 + -1f,
												y = num17,
												z = num88 * num89,
												w = num87 * num89
											});
											cmd.SetGlobalVector(_FlareColorValue, new global::UnityEngine.Vector4
											{
												x = num8 * (num19 * intensity) * localIntensity * (num27 * r2) * color6.r,
												y = num8 * (num19 * intensity) * localIntensity * (num28 * g2) * color6.g,
												z = num8 * (num19 * intensity) * localIntensity * (num29 * b3) * color6.b,
												w = num8 * (num19 * intensity) * localIntensity * (num30 * a) * color6.a
											});
											Blitter.DrawQuad(cmd, lensFlareShader, (int)(((uint)(blendMode + -1) < 3u) ? blendMode : SRPLensFlareBlendMode.Additive));
											count = obj17.element.count;
											if (num85 + 1 >= count)
											{
												break;
											}
											obj16 = obj17;
											num85++;
										}
										break;
									}
									case SRPLensFlareDistribution.Random:
									{
										global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
										global::UnityEngine.Random.InitState(lensFlareDataElementSRP.seed);
										if (lensFlareDataElementSRP.count >= 1)
										{
											float y5 = lensFlareDataElementSRP.positionVariation.y;
											_003C_003Ec__DisplayClass40_1 obj7 = new _003C_003Ec__DisplayClass40_1
											{
												element = lensFlareDataElementSRP
											};
											float num74 = position4 + position4;
											_003C_003Ec__DisplayClass40_2 obj8 = new _003C_003Ec__DisplayClass40_2
											{
												position = position4 + position4,
												globalCos0 = cosine,
												globalSin0 = sine,
												combinedScale = num9 * 0.1f * uniformScale * scale,
												usedAspectRatio = num38
											};
											int num75 = 0;
											_003C_003Ec__DisplayClass40_2 obj9 = obj8;
											float num76 = num74;
											_003C_003Ec__DisplayClass40_1 obj10 = obj7;
											while (true)
											{
												float num77 = global::UnityEngine.Random.Range(-1f, 1f);
												float intensityVariation = obj10.element.intensityVariation;
												float scaleVariation;
												float num78;
												float num79;
												if (obj10.element.enableRadialDistortion)
												{
													global::UnityEngine.AnimationCurve distortionCurve2 = obj10.element.distortionCurve;
													global::UnityEngine.Vector2 vector6 = _003CDoLensFlareDataDrivenCommon_003Eg__ComputeLocalSize_007C40_0(new global::UnityEngine.Vector2
													{
														x = sine * (num17 + num17 * (num76 + -1f)) - cosine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (num76 + -1f)),
														y = cosine * -(num17 + num17 * (num76 + -1f)) - sine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (num76 + -1f))
													}, new global::UnityEngine.Vector2
													{
														x = sine * (num17 - num17) - cosine * (x2 + x2 + -1f - (x2 + x2 + -1f)),
														y = cosine * -(num17 - num17) - sine * (x2 + x2 + -1f - (x2 + x2 + -1f))
													}, new global::UnityEngine.Vector2
													{
														x = num39 * (num9 * 0.1f * uniformScale * scale),
														y = num40 * (num9 * 0.1f * uniformScale * scale)
													}, distortionCurve2, ref obj, ref obj10, ref obj9);
													scaleVariation = obj10.element.scaleVariation;
													float x5 = vector6.x;
													num78 = vector6.y;
													num79 = x5;
												}
												else
												{
													scaleVariation = obj10.element.scaleVariation;
													num79 = num39 * (num9 * 0.1f * uniformScale * scale);
													num78 = num40 * (num9 * 0.1f * uniformScale * scale);
												}
												float num80 = global::UnityEngine.Random.Range(-1f, 1f);
												global::UnityEngine.Color color5 = obj10.element.colorGradient.Evaluate(global::UnityEngine.Random.Range(0f, 1f));
												float x6 = obj10.element.positionOffset.x;
												float y6 = obj10.element.positionOffset.y;
												float num81 = global::UnityEngine.Random.Range(-1f, 1f);
												float num82 = global::UnityEngine.Random.Range(-(float)3.141592653589793, (float)3.141592653589793);
												if (num77 * intensityVariation + 1f > 0f)
												{
													float rotationVariation = obj10.element.rotationVariation;
													cmd.SetGlobalVector(_FlareData0, GetFlareData0(translationScale: obj10.element.translationScale, screenPos: new global::UnityEngine.Vector2
													{
														x = x2 + x2 + -1f,
														y = num17
													}, rayOff0: new global::UnityEngine.Vector2
													{
														x = sine * (num17 + num17 * (num76 + -1f)) - cosine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (num76 + -1f)),
														y = cosine * -(num17 + num17 * (num76 + -1f)) - sine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (num76 + -1f))
													}, vLocalScreenRatio: new global::UnityEngine.Vector2
													{
														x = actualWidth / actualHeight,
														y = 1f
													}, positionOffset: new global::UnityEngine.Vector2
													{
														x = x6 + sine * y5 * num81,
														y = y6 + cosine * y5 * num81
													}, angleDeg: rotation + num82 * rotationVariation, position: num76, angularOffset: num41, autoRotate: obj10.element.autoRotate));
													cmd.SetGlobalVector(_FlareData2, new global::UnityEngine.Vector4
													{
														x = x2 + x2 + -1f,
														y = num17,
														z = num79 + num79 * (scaleVariation * num80),
														w = num78 + num78 * (scaleVariation * num80)
													});
													cmd.SetGlobalVector(_FlareColorValue, new global::UnityEngine.Vector4
													{
														x = (num77 * intensityVariation + 1f) * (num8 * (num19 * intensity) * localIntensity * (num27 * r2) * color5.r),
														y = (num77 * intensityVariation + 1f) * (num8 * (num19 * intensity) * localIntensity * (num28 * g2) * color5.g),
														z = (num77 * intensityVariation + 1f) * (num8 * (num19 * intensity) * localIntensity * (num29 * b3) * color5.b),
														w = (num77 * intensityVariation + 1f) * (num8 * (num19 * intensity) * localIntensity * (num30 * a) * color5.a)
													});
													Blitter.DrawQuad(cmd, lensFlareShader, (int)(((uint)(blendMode + -1) < 3u) ? blendMode : SRPLensFlareBlendMode.Additive));
												}
												float num83 = global::UnityEngine.Random.Range(-1f, 1f);
												float x7 = obj10.element.positionVariation.x;
												if (num75 + 1 >= obj10.element.count)
												{
													break;
												}
												float num84 = (lengthSpread + lengthSpread) / (float)(count + -1) + num76 + (lengthSpread + lengthSpread) / (float)(count + -1) * 0.5f * num83 * x7;
												_003C_003Ec__DisplayClass40_2 obj11 = new _003C_003Ec__DisplayClass40_2
												{
													position = (lengthSpread + lengthSpread) / (float)(count + -1) + num76 + (lengthSpread + lengthSpread) / (float)(count + -1) * 0.5f * num83 * x7,
													globalCos0 = obj9.globalCos0,
													globalSin0 = obj9.globalSin0,
													combinedScale = obj9.combinedScale,
													usedAspectRatio = obj9.usedAspectRatio
												};
												num75++;
												obj9 = obj11;
												num76 = num84;
											}
										}
										global::UnityEngine.Random.state = state;
										break;
									}
									case SRPLensFlareDistribution.Uniform:
									{
										if (count < 1)
										{
											break;
										}
										_003C_003Ec__DisplayClass40_1 obj2 = new _003C_003Ec__DisplayClass40_1
										{
											element = lensFlareDataElementSRP
										};
										float num66 = position4 + position4;
										_003C_003Ec__DisplayClass40_2 obj3 = new _003C_003Ec__DisplayClass40_2
										{
											position = position4 + position4,
											globalCos0 = cosine,
											globalSin0 = sine,
											combinedScale = num9 * 0.1f * uniformScale * scale,
											usedAspectRatio = num38
										};
										int num67 = 0;
										float num68 = 0f;
										_003C_003Ec__DisplayClass40_2 obj4 = obj3;
										float num69 = num66;
										_003C_003Ec__DisplayClass40_1 obj5 = obj2;
										while (true)
										{
											float w;
											float z3;
											int num71;
											float time;
											if (obj5.element.enableRadialDistortion)
											{
												global::UnityEngine.AnimationCurve distortionCurve = obj5.element.distortionCurve;
												global::UnityEngine.Vector2 vector5 = _003CDoLensFlareDataDrivenCommon_003Eg__ComputeLocalSize_007C40_0(new global::UnityEngine.Vector2
												{
													x = sine * (num17 + num17 * (num69 + -1f)) - cosine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (num69 + -1f)),
													y = cosine * -(num17 + num17 * (num69 + -1f)) - sine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (num69 + -1f))
												}, new global::UnityEngine.Vector2
												{
													x = sine * (num17 - num17) - (x2 + x2 + -1f - (x2 + x2 + -1f)) * cosine,
													y = cosine * -(num17 - num17) - sine * (x2 + x2 + -1f - (x2 + x2 + -1f))
												}, new global::UnityEngine.Vector2
												{
													x = num39 * (num9 * 0.1f * uniformScale * scale),
													y = num40 * (num9 * 0.1f * uniformScale * scale)
												}, distortionCurve, ref obj, ref obj5, ref obj4);
												int count2 = obj5.element.count;
												if (count2 > 1)
												{
													int num70 = count2 + -1;
													float x3 = vector5.x;
													w = vector5.y;
													z3 = x3;
													num71 = num70;
													time = (float)num67 / (float)num71;
													goto IL_3b09;
												}
												float x4 = vector5.x;
												w = vector5.y;
												z3 = x4;
												time = 0.5f;
											}
											else
											{
												int count3 = obj5.element.count;
												if (count3 > 1)
												{
													num71 = count3 + -1;
													z3 = num39 * (num9 * 0.1f * uniformScale * scale);
													w = num40 * (num9 * 0.1f * uniformScale * scale);
													time = (float)num67 / (float)num71;
													goto IL_3b09;
												}
												time = 0.5f;
												z3 = num39 * (num9 * 0.1f * uniformScale * scale);
												w = num40 * (num9 * 0.1f * uniformScale * scale);
											}
											IL_3b09:
											global::UnityEngine.Color color4 = obj5.element.colorGradient.Evaluate(time);
											cmd.SetGlobalVector(_FlareData0, GetFlareData0(translationScale: obj5.element.translationScale, positionOffset: obj5.element.positionOffset, screenPos: new global::UnityEngine.Vector2
											{
												x = x2 + x2 + -1f,
												y = num17
											}, rayOff0: new global::UnityEngine.Vector2
											{
												x = sine * (num17 + num17 * (num69 + -1f)) - cosine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (num69 + -1f)),
												y = cosine * -(num17 + num17 * (num69 + -1f)) - sine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (num69 + -1f))
											}, vLocalScreenRatio: new global::UnityEngine.Vector2
											{
												x = actualWidth / actualHeight,
												y = 1f
											}, autoRotate: obj5.element.autoRotate, angleDeg: rotation + num68, position: num69, angularOffset: num41));
											cmd.SetGlobalVector(_FlareData2, new global::UnityEngine.Vector4
											{
												x = x2 + x2 + -1f,
												y = num17,
												z = z3,
												w = w
											});
											cmd.SetGlobalVector(_FlareColorValue, new global::UnityEngine.Vector4
											{
												x = num8 * (num19 * intensity) * localIntensity * (num27 * r2) * color4.r,
												y = num8 * (num19 * intensity) * localIntensity * (num28 * g2) * color4.g,
												z = num8 * (num19 * intensity) * localIntensity * (num29 * b3) * color4.b,
												w = num8 * (num19 * intensity) * localIntensity * (num30 * a) * color4.a
											});
											Blitter.DrawQuad(cmd, lensFlareShader, (int)(((uint)(blendMode + -1) < 3u) ? blendMode : SRPLensFlareBlendMode.Additive));
											int count4 = obj5.element.count;
											float uniformAngle = obj5.element.uniformAngle;
											if (num67 + 1 >= count4)
											{
												break;
											}
											float num72 = (lengthSpread + lengthSpread) / (float)(count + -1) + num69;
											_003C_003Ec__DisplayClass40_2 obj6 = new _003C_003Ec__DisplayClass40_2
											{
												position = (lengthSpread + lengthSpread) / (float)(count + -1) + num69,
												globalCos0 = obj4.globalCos0,
												globalSin0 = obj4.globalSin0,
												combinedScale = obj4.combinedScale,
												usedAspectRatio = obj4.usedAspectRatio
											};
											float num73 = num68 + uniformAngle;
											num67++;
											num68 = num73;
											obj4 = obj6;
											num69 = num72;
										}
										break;
									}
									}
									goto IL_469f;
								}
							}
							float x9;
							float y7;
							float x10;
							float y8;
							float w2;
							float z4;
							int num92;
							if (lensFlareDataElementSRP.enableRadialDistortion)
							{
								global::UnityEngine.AnimationCurve distortionCurve4 = lensFlareDataElementSRP.distortionCurve;
								_003C_003Ec__DisplayClass40_1 obj19 = new _003C_003Ec__DisplayClass40_1
								{
									element = lensFlareDataElementSRP
								};
								_003C_003Ec__DisplayClass40_2 obj20 = new _003C_003Ec__DisplayClass40_2
								{
									position = position4 + position4,
									globalCos0 = cosine,
									globalSin0 = sine,
									combinedScale = num9 * 0.1f * uniformScale * scale,
									usedAspectRatio = num38
								};
								global::UnityEngine.Vector2 vector8 = _003CDoLensFlareDataDrivenCommon_003Eg__ComputeLocalSize_007C40_0(new global::UnityEngine.Vector2
								{
									x = sine * (num17 + num17 * (position4 + position4 + -1f)) - cosine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (position4 + position4 + -1f)),
									y = cosine * -(num17 + num17 * (position4 + position4 + -1f)) - sine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (position4 + position4 + -1f))
								}, new global::UnityEngine.Vector2
								{
									x = (num17 - num17) * sine - (x2 + x2 + -1f - (x2 + x2 + -1f)) * cosine,
									y = cosine * -(num17 - num17) - (x2 + x2 + -1f - (x2 + x2 + -1f)) * sine
								}, new global::UnityEngine.Vector2
								{
									x = num39 * (num9 * 0.1f * uniformScale * scale),
									y = num40 * (num9 * 0.1f * uniformScale * scale)
								}, distortionCurve4, ref obj, ref obj19, ref obj20);
								x9 = obj19.element.translationScale.x;
								y7 = obj19.element.translationScale.y;
								x10 = obj19.element.positionOffset.x;
								y8 = obj19.element.positionOffset.y;
								bool num91 = obj19.element.autoRotate;
								float x11 = vector8.x;
								w2 = vector8.y;
								z4 = x11;
								num92 = (num91 ? 1 : 0);
							}
							else
							{
								x9 = lensFlareDataElementSRP.translationScale.x;
								y7 = lensFlareDataElementSRP.translationScale.y;
								x10 = lensFlareDataElementSRP.positionOffset.x;
								y8 = lensFlareDataElementSRP.positionOffset.y;
								num92 = (lensFlareDataElementSRP.autoRotate ? 1 : 0);
								z4 = num39 * (num9 * 0.1f * uniformScale * scale);
								w2 = num40 * (num9 * 0.1f * uniformScale * scale);
							}
							cmd.SetGlobalVector(_FlareData0, GetFlareData0(new global::UnityEngine.Vector2
							{
								x = x2 + x2 + -1f,
								y = num17
							}, new global::UnityEngine.Vector2
							{
								x = x9,
								y = y7
							}, new global::UnityEngine.Vector2
							{
								x = sine * (num17 + num17 * (position4 + position4 + -1f)) - cosine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (position4 + position4 + -1f)),
								y = cosine * -(num17 + num17 * (position4 + position4 + -1f)) - sine * (x2 + x2 + -1f + (x2 + x2 + -1f) * (position4 + position4 + -1f))
							}, new global::UnityEngine.Vector2
							{
								x = actualWidth / actualHeight,
								y = 1f
							}, rotation, position4 + position4, num41, new global::UnityEngine.Vector2
							{
								x = x10,
								y = y8
							}, num92 != 0));
							cmd.SetGlobalVector(_FlareData2, new global::UnityEngine.Vector4
							{
								x = x2 + x2 + -1f,
								y = num17,
								z = z4,
								w = w2
							});
							cmd.SetGlobalVector(_FlareColorValue, new global::UnityEngine.Vector4
							{
								x = num8 * (num19 * intensity) * localIntensity * (num27 * r2),
								y = num8 * (num19 * intensity) * localIntensity * (num28 * g2),
								z = num8 * (num19 * intensity) * localIntensity * (num29 * b3),
								w = num8 * (num19 * intensity) * localIntensity * (num30 * a)
							});
							Blitter.DrawQuad(cmd, lensFlareShader, (int)(((uint)(blendMode + -1) < 3u) ? blendMode : SRPLensFlareBlendMode.Additive));
						}
					}
					IL_469f:
					if (num26 + 1L >= elements.Length)
					{
						break;
					}
					num26++;
				}
			}
		}

		private static global::UnityEngine.Vector2 DoPaniniProjection(global::UnityEngine.Vector2 screenPos, float actualWidth, float actualHeight, float fieldOfView, float paniniProjectionCropToFit, float paniniProjectionDistance)
		{
			float num = global::ReSekai.Decompiler.NativeImports.tanf(fieldOfView * ((float)3.141592653589793 / 180f) * 0.5f);
			global::UnityEngine.Vector2 vector = CalcCropExtents(actualWidth, actualHeight, fieldOfView, paniniProjectionDistance);
			global::UnityEngine.Vector2 result = default;
			float num2 = (screenPos.x + screenPos.x + -1f) * (actualWidth / actualHeight * num) * (1f / (float)global::System.Math.Sqrt((screenPos.x + screenPos.x + -1f) * (actualWidth / actualHeight * num) * ((screenPos.x + screenPos.x + -1f) * (actualWidth / actualHeight * num)) + 1f)) * ((paniniProjectionDistance + 1f) / (1f / (float)global::System.Math.Sqrt((screenPos.x + screenPos.x + -1f) * (actualWidth / actualHeight * num) * ((screenPos.x + screenPos.x + -1f) * (actualWidth / actualHeight * num)) + 1f) + paniniProjectionDistance));
			float num3 = actualWidth / actualHeight * num;
			float num7;
			if (!(paniniProjectionCropToFit < 0f))
			{
				float num4 = 1f;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(paniniProjectionCropToFit);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num7 = ((paniniProjectionCropToFit == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(paniniProjectionCropToFit < num4)) ? num4 : paniniProjectionCropToFit))))));
			}
			else
			{
				num7 = 0f;
			}
			float num13;
			if (!(((!(vector.x / (actualWidth / actualHeight * num) < vector.y / num)) ? (vector.y / num) : (vector.x / (actualWidth / actualHeight * num))) < 0f))
			{
				float num8 = ((!(vector.x / (actualWidth / actualHeight * num) < vector.y / num)) ? (vector.y / num) : (vector.x / (actualWidth / actualHeight * num)));
				float num9 = 1f;
				float num10 = num8;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10)))))) + -1f;
			}
			else
			{
				num13 = -1f;
			}
			result.x = num2 / (num3 * (num7 * num13 + 1f)) * 0.5f + 0.5f;
			float num14 = (screenPos.y + screenPos.y + -1f) * num * (1f / (float)global::System.Math.Sqrt((screenPos.x + screenPos.x + -1f) * (actualWidth / actualHeight * num) * ((screenPos.x + screenPos.x + -1f) * (actualWidth / actualHeight * num)) + 1f)) * ((paniniProjectionDistance + 1f) / (1f / (float)global::System.Math.Sqrt((screenPos.x + screenPos.x + -1f) * (actualWidth / actualHeight * num) * ((screenPos.x + screenPos.x + -1f) * (actualWidth / actualHeight * num)) + 1f) + paniniProjectionDistance));
			float num18;
			if (!(paniniProjectionCropToFit < 0f))
			{
				float num15 = 1f;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(paniniProjectionCropToFit);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num18 = ((paniniProjectionCropToFit == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(paniniProjectionCropToFit < num15)) ? num15 : paniniProjectionCropToFit))))));
			}
			else
			{
				num18 = 0f;
			}
			float num24;
			if (!(((!(vector.x / (actualWidth / actualHeight * num) < vector.y / num)) ? (vector.y / num) : (vector.x / (actualWidth / actualHeight * num))) < 0f))
			{
				float num19 = ((!(vector.x / (actualWidth / actualHeight * num) < vector.y / num)) ? (vector.y / num) : (vector.x / (actualWidth / actualHeight * num)));
				float num20 = 1f;
				float num21 = num19;
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 < num20)) ? num20 : num21)))))) + -1f;
			}
			else
			{
				num24 = -1f;
			}
			result.y = num14 / (num * (num18 * num24 + 1f)) * 0.5f + 0.5f;
			return result;
		}

		private static global::UnityEngine.Vector2 CalcViewExtents(float actualWidth, float actualHeight, float fieldOfView)
		{
			float num = global::ReSekai.Decompiler.NativeImports.tanf(fieldOfView * ((float)3.141592653589793 / 180f) * 0.5f);
			return new global::UnityEngine.Vector2
			{
				x = actualWidth / actualHeight * num,
				y = num
			};
		}

		private static global::UnityEngine.Vector2 CalcCropExtents(float actualWidth, float actualHeight, float fieldOfView, float d)
		{
			float num = global::ReSekai.Decompiler.NativeImports.tanf(fieldOfView * ((float)3.141592653589793 / 180f) * 0.5f);
			return new global::UnityEngine.Vector2
			{
				x = actualWidth / actualHeight * num * (1f / (float)global::System.Math.Sqrt(actualWidth / actualHeight * num * (actualWidth / actualHeight * num) + 1f)) * ((d + 1f) / (1f / (float)global::System.Math.Sqrt(actualWidth / actualHeight * num * (actualWidth / actualHeight * num) + 1f) + d)),
				y = num * (1f / (float)global::System.Math.Sqrt(actualWidth / actualHeight * num * (actualWidth / actualHeight * num) + 1f)) * ((d + 1f) / (1f / (float)global::System.Math.Sqrt(actualWidth / actualHeight * num * (actualWidth / actualHeight * num) + 1f) + d))
			};
		}

		private static global::UnityEngine.Vector2 Panini_Generic_Inv(global::UnityEngine.Vector2 projPos, float d)
		{
			return new global::UnityEngine.Vector2
			{
				x = projPos.x * (1f / (float)global::System.Math.Sqrt(projPos.x * projPos.x + 1f)) * ((d + 1f) / (1f / (float)global::System.Math.Sqrt(projPos.x * projPos.x + 1f) + d)),
				y = projPos.y * (1f / (float)global::System.Math.Sqrt(projPos.x * projPos.x + 1f)) * ((d + 1f) / (1f / (float)global::System.Math.Sqrt(projPos.x * projPos.x + 1f) + d))
			};
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static global::UnityEngine.Vector2 _003CDoLensFlareDataDrivenCommon_003Eg__ComputeLocalSize_007C40_0(global::UnityEngine.Vector2 rayOff, global::UnityEngine.Vector2 rayOff0, global::UnityEngine.Vector2 curSize, global::UnityEngine.AnimationCurve distortionCurve, ref _003C_003Ec__DisplayClass40_0 P_4, ref _003C_003Ec__DisplayClass40_1 P_5, ref _003C_003Ec__DisplayClass40_2 P_6)
		{
			LensFlareDataElementSRP lensFlareDataElementSRP = P_5.element;
			float num;
			if (lensFlareDataElementSRP.distortionRelativeToCenter)
			{
				global::UnityEngine.Vector2 positionOffset = lensFlareDataElementSRP.positionOffset;
				_003C_003Ec__DisplayClass40_0 obj = P_4;
				global::UnityEngine.Vector2 translationScale = lensFlareDataElementSRP.translationScale;
				num = (float)global::System.Math.Sqrt((obj.screenPos.x + (rayOff.x + positionOffset.x) * translationScale.x) * (obj.screenPos.x + (rayOff.x + positionOffset.x) * translationScale.x) + (obj.screenPos.y + (rayOff.y - positionOffset.y) * translationScale.y) * (obj.screenPos.y + (rayOff.y - positionOffset.y) * translationScale.y));
			}
			else
			{
				num = ((!(global::System.Math.Abs((rayOff.x - rayOff0.x) * 0.5f) > global::System.Math.Abs((rayOff.y - rayOff0.y) * 0.5f))) ? global::System.Math.Abs((rayOff.y - rayOff0.y) * 0.5f) : global::System.Math.Abs((rayOff.x - rayOff0.x) * 0.5f));
			}
			float num2 = num;
			float num3 = 1f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float num7 = distortionCurve.Evaluate((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			LensFlareDataElementSRP lensFlareDataElementSRP2 = P_5.element;
			float num8 = P_6.combinedScale;
			float num9 = P_6.usedAspectRatio;
			float x = lensFlareDataElementSRP2.targetSizeDistortion.x;
			float y = lensFlareDataElementSRP2.targetSizeDistortion.y;
			global::UnityEngine.Vector2 result = default;
			float x2 = curSize.x;
			float num14;
			if (!(num7 < 0f))
			{
				float num10 = 1f;
				float num11 = num7;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
			}
			else
			{
				num14 = 0f;
			}
			float num15 = 0f;
			float num16 = num14;
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			result.x = x2 + ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 > num15)) ? num15 : num16)))))) * (x * num8 / num9 - curSize.x);
			float y2 = curSize.y;
			float num23;
			if (!(num7 < 0f))
			{
				float num19 = 1f;
				float num20 = num7;
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				num23 = ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 < num19)) ? num19 : num20))))));
			}
			else
			{
				num23 = 0f;
			}
			float num24 = 0f;
			float num25 = num23;
			uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
			uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
			result.y = y2 + ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 & num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 > num24)) ? num24 : num25)))))) * (num8 * y - curSize.y);
			return result;
		}
	}
}
