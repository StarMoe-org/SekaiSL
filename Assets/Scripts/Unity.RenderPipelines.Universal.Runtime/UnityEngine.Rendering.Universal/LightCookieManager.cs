using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using ReSekai.Decompiler;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal class LightCookieManager : global::System.IDisposable
	{
		private static class ShaderProperty
		{
			public static readonly int mainLightTexture = global::UnityEngine.Shader.PropertyToID("_MainLightCookieTexture");

			public static readonly int mainLightWorldToLight = global::UnityEngine.Shader.PropertyToID("_MainLightWorldToLight");

			public static readonly int mainLightCookieTextureFormat = global::UnityEngine.Shader.PropertyToID("_MainLightCookieTextureFormat");

			public static readonly int additionalLightsCookieAtlasTexture = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsCookieAtlasTexture");

			public static readonly int additionalLightsCookieAtlasTextureFormat = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsCookieAtlasTextureFormat");

			public static readonly int additionalLightsCookieEnableBits = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsCookieEnableBits");

			public static readonly int additionalLightsCookieAtlasUVRectBuffer = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsCookieAtlasUVRectBuffer");

			public static readonly int additionalLightsCookieAtlasUVRects = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsCookieAtlasUVRects");

			public static readonly int additionalLightsWorldToLightBuffer = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsWorldToLightBuffer");

			public static readonly int additionalLightsLightTypeBuffer = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsLightTypeBuffer");

			public static readonly int additionalLightsWorldToLights = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsWorldToLights");

			public static readonly int additionalLightsLightTypes = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsLightTypes");
		}

		private enum LightCookieShaderFormat
		{
			None = -1,
			RGB,
			Alpha,
			Red
		}

		public struct Settings
		{
			public struct AtlasSettings
			{
				public global::UnityEngine.Vector2Int resolution;

				public global::UnityEngine.Experimental.Rendering.GraphicsFormat format;

				public bool useMips;

				public bool isPow2
				{
					get
					{
						if (global::UnityEngine.Mathf.IsPowerOfTwo(((global::UnityEngine.Vector2Int)resolution).x))
						{
							return global::UnityEngine.Mathf.IsPowerOfTwo(((global::UnityEngine.Vector2Int)resolution).y);
						}
						return false;
					}
				}

				public bool isSquare => ((global::UnityEngine.Vector2Int)resolution).x == ((global::UnityEngine.Vector2Int)resolution).y;
			}

			public AtlasSettings atlas;

			public int maxAdditionalLights;

			public float cubeOctahedralSizeScale;

			public bool useStructuredBuffer;

			public static Settings Create()
			{
				int maxVisibleAdditionalLights = UniversalRenderPipeline.maxVisibleAdditionalLights;
				bool flag = RenderingUtils.useStructuredBuffer;
				return new Settings
				{
					atlas = new AtlasSettings
					{
						resolution = new global::UnityEngine.Vector2Int(1024, 1024),
						format = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB
					},
					maxAdditionalLights = maxVisibleAdditionalLights,
					cubeOctahedralSizeScale = 2.5f,
					useStructuredBuffer = flag
				};
			}
		}

		internal struct Sorting
		{
			[StructLayout((LayoutKind)3)]
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			internal struct _003C_003Ec__DisplayClass2_0<T>
			{
				public T[] data;
			}

			public static void QuickSort<T>(T[] data, global::System.Func<T, T, int> compare)
			{
				QuickSort(data, 0, data.Length + -1, compare);
			}

			public static void QuickSort<T>(T[] data, int start, int end, global::System.Func<T, T, int> compare)
			{
				if (end - start < 1)
				{
					return;
				}
				if (end - start > 7)
				{
					if (end > start)
					{
						int num = Partition(data, start, end, compare);
						if (num >= 1)
						{
							QuickSort(data, start, num, compare);
						}
						if (num + 1 < end)
						{
							QuickSort(data, num + 1, end, compare);
						}
					}
				}
				else
				{
					InsertionSort(data, start, end, compare);
				}
			}

			private static T Median3Pivot<T>(T[] data, int start, int pivot, int end, global::System.Func<T, T, int> compare)
			{
				if ((uint)end >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				T arg = data[end];
				if ((uint)start >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				T arg2 = data[start];
				if (compare == null)
				{
					throw new global::System.NullReferenceException();
				}
				_003C_003Ec__DisplayClass2_0<T> obj;
				if ((uint)compare(arg, arg2) >> 31 << 31 == 0)
				{
					obj = new _003C_003Ec__DisplayClass2_0<T>
					{
						data = data
					};
				}
				else
				{
					obj = new _003C_003Ec__DisplayClass2_0<T>
					{
						data = data
					};
					_003CMedian3Pivot_003Eg__Swap_007C2_0(start, end, ref obj);
				}
				if ((uint)pivot >= (uint)obj.data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				arg = obj.data[pivot];
				if ((uint)start >= (uint)obj.data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)compare(arg, obj.data[start]) >> 31 << 31 != 0)
				{
					_003CMedian3Pivot_003Eg__Swap_007C2_0(start, pivot, ref obj);
				}
				if ((uint)end >= (uint)obj.data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				arg = obj.data[end];
				if ((uint)pivot >= (uint)obj.data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)compare(arg, obj.data[pivot]) >> 31 << 31 != 0)
				{
					_003CMedian3Pivot_003Eg__Swap_007C2_0(pivot, end, ref obj);
				}
				if ((uint)pivot >= (uint)obj.data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return obj.data[pivot];
			}

			private static int Partition<T>(T[] data, int start, int end, global::System.Func<T, T, int> compare)
			{
				T val = default;
				T val2 = default;
				val = Median3Pivot(data, start, start + ((int)((uint)((end - start < 0) ? (end - start + 1) : (end - start)) >> 1 << 1) >> 1), end, compare);
				if ((uint)start >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num = (uint)start;
				int num2 = start;
				int num3 = end;
				long num4 = (uint)end;
				while (true)
				{
					val2 = data[(nint)num];
					T arg = val;
					if (compare == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num5;
					if ((uint)compare(val2, arg) >> 31 << 31 != 0)
					{
						num5 = data.Length;
					}
					else
					{
						int num6 = data.Length;
						while (true)
						{
							if ((uint)num3 >= (uint)num6)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (compare(data[(nint)num4], val) <= 0)
							{
								break;
							}
							num6 = data.Length;
							num4 = (uint)(num3 + -1);
							num3 += -1;
						}
						if (num2 >= num3)
						{
							break;
						}
						int num7 = data.Length;
						if ((uint)num2 >= (uint)num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						val2 = data[(nint)num];
						if ((uint)num3 >= (uint)num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						data[(nint)num] = data[(nint)num4];
						if ((uint)num2 >= (uint)data.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num3 >= (uint)data.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						data[(nint)num4] = val2;
						if ((uint)num3 >= (uint)data.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num5 = data.Length;
						num4 = (uint)(num3 + -1);
						num3 += -1;
					}
					if ((uint)(num2 + 1) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return num3;
			}

			public static void InsertionSort<T>(T[] data, int start, int end, global::System.Func<T, T, int> compare)
			{
				T val = default;
				if (start + 1 >= end + 1)
				{
					return;
				}
				int num = start + 1;
				long num2 = start + 1;
				bool flag = (uint)start >> 31 != 0;
				bool flag2 = (uint)(start + 1) >> 31 != 0;
				long num3 = (uint)start;
				bool flag3 = flag2;
				int num4 = start;
				bool flag4 = flag;
				long num5 = num2;
				int num6 = num;
				while (true)
				{
					int num7 = data.Length;
					if ((uint)num6 >= (uint)num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					val = data[(nint)num5];
					uint num8;
					T arg;
					if (flag4)
					{
						num8 = (uint)num7;
					}
					else
					{
						arg = val;
						if ((uint)num4 >= (uint)num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						while (true)
						{
							T arg2 = data[(nint)num3];
							if (compare == null)
							{
								throw new global::System.NullReferenceException();
							}
							if ((uint)compare(arg, arg2) >> 31 << 31 == 0)
							{
								break;
							}
							int num9 = data.Length;
							if ((uint)num4 >= (uint)num9)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							arg = data[(nint)num3];
							if ((uint)(num4 + 1) >= (uint)num9)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							data[num4 + 1] = arg;
							if ((uint)(num4 + 1) >= (uint)data.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (num4 + -1 >= 0)
							{
								int num10 = data.Length;
								arg = val;
								if ((uint)(num4 + -1) >= (uint)num10)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								num3 = (uint)(num4 + -1);
								num4 += -1;
								continue;
							}
							num4 = -1;
							break;
						}
						num8 = (uint)data.Length;
					}
					arg = val;
					if ((uint)(num4 + 1) >= num8)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					data[num4 + 1] = arg;
					if ((uint)(num4 + 1) >= (uint)data.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (num6 == end)
					{
						break;
					}
					int num11 = num6 + 1;
					long num12 = num5 + 1L;
					bool flag5 = flag3;
					int num13 = num6;
					bool flag6 = (((ulong)(num5 + 1L) >> 31) & 1L) != 0L;
					num3 = (uint)num6;
					flag3 = flag6;
					num4 = num13;
					flag4 = flag5;
					num5 = num12;
					num6 = num11;
				}
			}

			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			private static void _003CMedian3Pivot_003Eg__Swap_007C2_0<T>(int a, int b, ref _003C_003Ec__DisplayClass2_0<T> P_2)
			{
				T val = default;
				T[] array = P_2.data;
				int num = array.Length;
				val = array[a];
				T val2 = array[b];
				int num2 = array.Length;
				array[a] = val2;
				if ((uint)a >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				T[] array2 = P_2.data;
				int num3 = array2.Length;
				array2[b] = val;
				if ((uint)b >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
			}
		}

		internal struct LightCookieMapping
		{
			public ushort visibleLightIndex;

			public ushort lightBufferIndex;

			public global::UnityEngine.Light light;

			public static global::System.Func<global::UnityEngine.Rendering.Universal.LightCookieManager.LightCookieMapping, global::UnityEngine.Rendering.Universal.LightCookieManager.LightCookieMapping, int> s_CompareByCookieSize = (LightCookieMapping a, LightCookieMapping b) =>
			{
				global::UnityEngine.Texture cookie = a.light.cookie;
				global::UnityEngine.Texture cookie2 = b.light.cookie;
				int width = cookie.width;
				int height = cookie.height;
				int width2 = cookie2.width;
				int num = 0 - height * width + cookie2.height * width2;
				return (num != 0) ? num : (cookie.GetInstanceID() - cookie2.GetInstanceID());
			};

			public static global::System.Func<global::UnityEngine.Rendering.Universal.LightCookieManager.LightCookieMapping, global::UnityEngine.Rendering.Universal.LightCookieManager.LightCookieMapping, int> s_CompareByBufferIndex = (LightCookieMapping a, LightCookieMapping b) => a.lightBufferIndex - b.lightBufferIndex;
		}

		private readonly struct WorkSlice<T>
		{
			private readonly T[] m_Data;

			private readonly int m_Start;

			private readonly int m_Length;

			public T this[int index]
			{
				get
				{
					T[] data = m_Data;
					int start = m_Start;
					if ((uint)(start + index) >= (uint)data.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					return data[start + index];
				}
				set
				{
					T[] data = m_Data;
					int start = m_Start;
					int num = data.Length;
					data[start + index] = value;
					if ((uint)(start + index) >= (uint)data.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
				}
			}

			public int length => m_Length;

			public int capacity => m_Data.Length;

			public WorkSlice(T[] src, int srcLen = -1)
				: this(src, 0, srcLen)
			{
			}

			public WorkSlice(T[] src, int srcStart, int srcLen = -1)
			{
				m_Data = src;
				m_Start = srcStart;
				m_Length = (((uint)srcLen >> 31 << 31 != 0) ? src.Length : global::System.Math.Min(srcLen, src.Length));
			}

			public void Sort(global::System.Func<T, T, int> compare)
			{
				int num = m_Length;
				if (num >= 2)
				{
					T[] data = m_Data;
					int start = m_Start;
					Sorting.QuickSort(data, start, num + start + -1, compare);
				}
			}
		}

		private class WorkMemory
		{
			public LightCookieMapping[] lightMappings;

			public global::UnityEngine.Vector4[] uvRects;

			public void Resize(int size)
			{
				LightCookieMapping[] array = lightMappings;
				if (array != null)
				{
					int value = array.Length;
					int? num = null;
					num = value;
					if (num.HasValue && num.GetValueOrDefault() >= size)
					{
						return;
					}
				}
				int num2 = global::System.Math.Max(size, (int)((uint)((size + 15 >= 0) ? (size + 15) : (size + 30)) >> 4 << 4));
				lightMappings = new LightCookieMapping[num2];
				uvRects = new global::UnityEngine.Vector4[num2];
			}
		}

		private struct ShaderBitArray
		{
			private const int k_BitsPerElement = 32;

			private const int k_ElementShift = 5;

			private const int k_ElementMask = 31;

			private float[] m_Data;

			public int elemLength => m_Data?.Length ?? 0;

			public int bitCapacity
			{
				get
				{
					float[] array = m_Data;
					if (array != null)
					{
						return (array.Length & 0x7FFFFFF) << 5;
					}
					return 0;
				}
			}

			public float[] data => m_Data;

			public unsafe bool this[int index]
			{
				get
				{
					float[] array = m_Data;
					if (array == null || array.Length != 0)
					{
					}
					bool result;
					fixed (float* ptr = array)
					{
						result = (((uint)(*(int*)((byte*)ptr + ((int)((uint)index >> 5 << 5) >> 5) * 4L)) >> index) & 1) != 0;
					}
					return result;
				}
				set
				{
					float[] array = m_Data;
					if (array == null || array.Length != 0)
					{
					}
					long num = ((int)((uint)index >> 5 << 5) >> 5) * 4L;
					uint num2;
					fixed (float* ptr = array)
					{
						num2 = *(uint*)((byte*)ptr + num);
					}
					fixed (float* ptr2 = array)
					{
						*(uint*)((byte*)ptr2 + num) = ((!value) ? (num2 & (uint)(~(1 << index))) : (num2 | (uint)(1 << index)));
					}
				}
			}

			public void Resize(int bitCount)
			{
				float[] array = m_Data;
				if (array != null)
				{
					if (bitCount < (array.Length & 0x7FFFFFF) << 5)
					{
						return;
					}
					int value = array.Length;
					int? num = null;
					num = value;
					if (num.HasValue && (int)((uint)((bitCount + 31 >= 0) ? (bitCount + 31) : (bitCount + 62)) >> 5 << 5) >> 5 == num.GetValueOrDefault())
					{
						return;
					}
				}
				else if ((uint)bitCount >> 31 << 31 != 0)
				{
					return;
				}
				float[] array2 = new float[(int)((uint)((bitCount + 31 >= 0) ? (bitCount + 31) : (bitCount + 62)) >> 5 << 5) >> 5];
				float[] array3 = m_Data;
				if (array3 != null)
				{
					int num2 = array3.Length;
					if (num2 < 1)
					{
						m_Data = array2;
						return;
					}
					long num3 = 0L;
					while (true)
					{
						if ((uint)num3 >= (uint)num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num3 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[(nint)num3] = array3[(nint)num3];
						if (num3 + 1L >= num2)
						{
							break;
						}
						num3++;
					}
					m_Data = array2;
				}
				else
				{
					m_Data = array2;
				}
			}

			public void Clear()
			{
				float[] array = m_Data;
				int num = array.Length;
				if ((long)((ulong)(uint)num << 32) < 1L)
				{
					return;
				}
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = 0f;
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
				}
			}

			private void GetElementIndexAndBitOffset(int index, out int elemIndex, out int bitOffset)
			{
				elemIndex = (int)((uint)index >> 5 << 5) >> 5;
				bitOffset = index & 0x1F;
			}

			public unsafe override string ToString()
			{
				//The blocks IL_00d3, IL_00f5, IL_0127, IL_024e are reachable both inside and outside the pinned region starting at IL_012d. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
				float[] array = m_Data;
				int num = global::System.Math.Min((array != null) ? ((array.Length & 0x7FFFFFF) << 5) : 0, 4096);
				byte* ptr;
				string result;
				if (num != 0)
				{
					byte* buffer = stackalloc byte[(int)(uint)num];
					ptr = buffer;
					if (num >= 1)
					{
						long num2 = 0L;
						int num3 = 0;
						float[] array2 = m_Data;
						if (array2 == null || array2.Length != 0)
						{
						}
						float[] array3 = array2;
						while (true)
						{
							fixed (float* ptr2 = array3)
							{
								ptr[num2] = (byte)(((((uint)(*(int*)((byte*)ptr2 + (((ulong)num2 >> 5) & 0x3FFFFFFL) * 4L)) >> num3) & 1) != 0) ? 49 : 48);
								if ((uint)num != num2 + 1L)
								{
									num2++;
									num3++;
									array2 = m_Data;
									if (array2 == null || array2.Length != 0)
									{
									}
									array3 = array2;
									continue;
								}
								result = new string((sbyte*)ptr, 0, num, global::System.Text.Encoding.UTF8);
								break;
							}
						}
						return result;
					}
				}
				else
				{
					ptr = null;
				}
				result = new string((sbyte*)ptr, 0, num, global::System.Text.Encoding.UTF8);
				return result;
			}
		}

		private class LightCookieShaderData : global::System.IDisposable
		{
			private int m_Size;

			private bool m_UseStructuredBuffer;

			private global::UnityEngine.Matrix4x4[] m_WorldToLightCpuData;

			private global::UnityEngine.Vector4[] m_AtlasUVRectCpuData;

			private float[] m_LightTypeCpuData;

			private ShaderBitArray m_CookieEnableBitsCpuData;

			private global::UnityEngine.ComputeBuffer m_WorldToLightBuffer;

			private global::UnityEngine.ComputeBuffer m_AtlasUVRectBuffer;

			private global::UnityEngine.ComputeBuffer m_LightTypeBuffer;

			public global::UnityEngine.Matrix4x4[] worldToLights => m_WorldToLightCpuData;

			public ShaderBitArray cookieEnableBits => m_CookieEnableBitsCpuData;

			public global::UnityEngine.Vector4[] atlasUVRects => m_AtlasUVRectCpuData;

			public float[] lightTypes => m_LightTypeCpuData;

			public bool isUploaded { get; set; }

			public LightCookieShaderData(int size, bool useStructuredBuffer)
			{
				m_UseStructuredBuffer = useStructuredBuffer;
				Resize(size);
			}

			public void Dispose()
			{
				if (m_UseStructuredBuffer)
				{
					m_WorldToLightBuffer?.Dispose();
					m_AtlasUVRectBuffer?.Dispose();
					m_LightTypeBuffer?.Dispose();
				}
			}

			public void Resize(int size)
			{
				int size2 = m_Size;
				if (size2 < size)
				{
					if (size2 >= 1)
					{
						Dispose();
					}
					m_WorldToLightCpuData = new global::UnityEngine.Matrix4x4[size];
					m_AtlasUVRectCpuData = new global::UnityEngine.Vector4[size];
					m_LightTypeCpuData = new float[size];
					m_CookieEnableBitsCpuData.Resize(size);
					if (m_UseStructuredBuffer)
					{
						m_WorldToLightBuffer = new global::UnityEngine.ComputeBuffer(size, global::System.Runtime.InteropServices.Marshal.SizeOf<global::UnityEngine.Matrix4x4>());
						m_AtlasUVRectBuffer = new global::UnityEngine.ComputeBuffer(size, global::System.Runtime.InteropServices.Marshal.SizeOf<global::UnityEngine.Vector4>());
						m_LightTypeBuffer = new global::UnityEngine.ComputeBuffer(size, global::System.Runtime.InteropServices.Marshal.SizeOf<float>());
					}
					m_Size = size;
				}
			}

			public void Upload(global::UnityEngine.Rendering.CommandBuffer cmd)
			{
				if (!m_UseStructuredBuffer)
				{
					cmd.SetGlobalMatrixArray(ShaderProperty.additionalLightsWorldToLights, m_WorldToLightCpuData);
					cmd.SetGlobalVectorArray(ShaderProperty.additionalLightsCookieAtlasUVRects, m_AtlasUVRectCpuData);
					cmd.SetGlobalFloatArray(ShaderProperty.additionalLightsLightTypes, m_LightTypeCpuData);
				}
				else
				{
					m_WorldToLightBuffer.SetData(m_WorldToLightCpuData);
					m_AtlasUVRectBuffer.SetData(m_AtlasUVRectCpuData);
					m_LightTypeBuffer.SetData(m_LightTypeCpuData);
					cmd.SetGlobalBuffer(ShaderProperty.additionalLightsWorldToLightBuffer, m_WorldToLightBuffer);
					cmd.SetGlobalBuffer(ShaderProperty.additionalLightsCookieAtlasUVRectBuffer, m_AtlasUVRectBuffer);
					cmd.SetGlobalBuffer(ShaderProperty.additionalLightsLightTypeBuffer, m_LightTypeBuffer);
				}
				ShaderBitArray cookieEnableBitsCpuData = m_CookieEnableBitsCpuData;
				cmd.SetGlobalFloatArray(ShaderProperty.additionalLightsCookieEnableBits, cookieEnableBitsCpuData.data);
				isUploaded = true;
			}

			public void Clear(global::UnityEngine.Rendering.CommandBuffer cmd)
			{
				if (isUploaded)
				{
					m_CookieEnableBitsCpuData.Clear();
					ShaderBitArray cookieEnableBitsCpuData = m_CookieEnableBitsCpuData;
					cmd.SetGlobalFloatArray(ShaderProperty.additionalLightsCookieEnableBits, cookieEnableBitsCpuData.data);
					isUploaded = false;
				}
			}
		}

		private static readonly global::UnityEngine.Matrix4x4 s_DirLightProj = global::UnityEngine.Matrix4x4.Ortho(-0.5f, 0.5f, -0.5f, 0.5f, -0.5f, 0.5f);

		private global::UnityEngine.Rendering.Texture2DAtlas m_AdditionalLightsCookieAtlas;

		private LightCookieShaderData m_AdditionalLightsCookieShaderData;

		private readonly Settings m_Settings;

		private WorkMemory m_WorkMem;

		private int[] m_VisibleLightIndexToShaderDataIndex;

		private const int k_MaxCookieSizeDivisor = 16;

		private int m_CookieSizeDivisor = 1;

		private uint m_PrevCookieRequestPixelCount = uint.MaxValue;

		private int m_PrevWarnFrame = -1;

		internal bool IsKeywordLightCookieEnabled { get; private set; }

		public LightCookieManager(ref Settings settings)
		{
			m_Settings = settings;
			m_WorkMem = new WorkMemory();
		}

		private void InitAdditionalLights(int size)
		{
			global::UnityEngine.Rendering.Texture2DAtlas additionalLightsCookieAtlas;
			if (m_Settings.atlas.useMips)
			{
				int x = m_Settings.atlas.resolution.x;
				int y = m_Settings.atlas.resolution.y;
				if (global::UnityEngine.Mathf.IsPowerOfTwo(x) && global::UnityEngine.Mathf.IsPowerOfTwo(y))
				{
					additionalLightsCookieAtlas = new global::UnityEngine.Rendering.PowerOfTwoTextureAtlas(m_Settings.atlas.resolution.x, 4, m_Settings.atlas.format, global::UnityEngine.FilterMode.Bilinear, "Universal Light Cookie Pow2 Atlas");
					goto IL_01ab;
				}
			}
			additionalLightsCookieAtlas = new global::UnityEngine.Rendering.Texture2DAtlas(m_Settings.atlas.resolution.x, m_Settings.atlas.resolution.y, m_Settings.atlas.format, global::UnityEngine.FilterMode.Bilinear, powerOfTwoPadding: false, "Universal Light Cookie Atlas", useMipMap: false);
			IL_01ab:
			m_AdditionalLightsCookieAtlas = additionalLightsCookieAtlas;
			m_AdditionalLightsCookieShaderData = new LightCookieShaderData(size, m_Settings.useStructuredBuffer);
			m_VisibleLightIndexToShaderDataIndex = new int[m_Settings.maxAdditionalLights + 1];
			m_CookieSizeDivisor = 1;
			m_PrevCookieRequestPixelCount = uint.MaxValue;
		}

		public bool isInitialized()
		{
			if (m_AdditionalLightsCookieAtlas != null)
			{
				return m_AdditionalLightsCookieShaderData != null;
			}
			return false;
		}

		public void Dispose()
		{
			m_AdditionalLightsCookieAtlas?.Release();
			m_AdditionalLightsCookieShaderData?.Dispose();
		}

		public int GetLightCookieShaderDataIndex(int visibleLightIndex)
		{
			if (m_AdditionalLightsCookieAtlas != null)
			{
				if (m_AdditionalLightsCookieShaderData == null)
				{
					return -1;
				}
				return m_VisibleLightIndexToShaderDataIndex[visibleLightIndex];
			}
			return -1;
		}

		public unsafe void Setup(global::UnityEngine.Rendering.ScriptableRenderContext ctx, global::UnityEngine.Rendering.CommandBuffer cmd, ref LightData lightData)
		{
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.LightCookies);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
			{
				int mainLightIndex = lightData.mainLightIndex;
				bool flag;
				if ((uint)mainLightIndex >> 31 << 31 == 0)
				{
					global::UnityEngine.Rendering.VisibleLight visibleMainLight = *(global::UnityEngine.Rendering.VisibleLight*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lightData.visibleLights) + (long)(uint)mainLightIndex * (long)(uint)sizeof(global::UnityEngine.Rendering.VisibleLight));
					flag = SetupMainLight(cmd, ref visibleMainLight);
				}
				else
				{
					flag = false;
				}
				bool flag2;
				LightCookieShaderData additionalLightsCookieShaderData;
				if (lightData.additionalLightsCount > 0 && SetupAdditionalLights(cmd, ref lightData))
				{
					flag2 = true;
				}
				else
				{
					int[] visibleLightIndexToShaderDataIndex = m_VisibleLightIndexToShaderDataIndex;
					additionalLightsCookieShaderData = m_AdditionalLightsCookieShaderData;
					if (visibleLightIndexToShaderDataIndex == null)
					{
						goto IL_0356;
					}
					if (additionalLightsCookieShaderData.isUploaded)
					{
						int num = visibleLightIndexToShaderDataIndex.Length;
						if (num >= 1)
						{
							long num2 = 0L;
							int num3 = 1;
							long num4 = 1L;
							long num5 = (long)((((ulong)((long)(uint)num + 1L) >> 1) & 0xFFFFFFFFL) << 1);
							while (true)
							{
								if ((ulong)((uint)num + -1L) >= (ulong)num2)
								{
									visibleLightIndexToShaderDataIndex[(nint)(num3 + -1L)] = -1;
								}
								if ((ulong)((uint)num + -1L) >= (ulong)num4)
								{
									visibleLightIndexToShaderDataIndex[num3] = -1;
								}
								if (num5 == 2L)
								{
									break;
								}
								num2 += 2L;
								num3 += 2;
								num4 += 2L;
								num5 += -2L;
							}
							goto IL_0356;
						}
						additionalLightsCookieShaderData.Clear(cmd);
						flag2 = false;
					}
					else
					{
						additionalLightsCookieShaderData.Clear(cmd);
						flag2 = false;
					}
				}
				IL_03af:
				IsKeywordLightCookieEnabled = flag || flag2;
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_LIGHT_COOKIES", flag || flag2);
				return;
				IL_0356:
				if (additionalLightsCookieShaderData == null)
				{
					flag2 = false;
				}
				else
				{
					additionalLightsCookieShaderData.Clear(cmd);
					flag2 = false;
				}
				goto IL_03af;
			}
		}

		private bool SetupMainLight(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.VisibleLight visibleMainLight)
		{
			global::UnityEngine.Light light = visibleMainLight.light;
			global::UnityEngine.Texture cookie = light.cookie;
			bool flag = cookie != null;
			float value2;
			if (flag)
			{
				global::UnityEngine.Matrix4x4 uvTransform = global::UnityEngine.Matrix4x4.identity;
				LightCookieShaderFormat lightCookieShaderFormat = GetLightCookieShaderFormat(cookie.graphicsFormat);
				if (light.TryGetComponent<UniversalAdditionalLightData>(out var component))
				{
					UniversalAdditionalLightData additionalLightData = component;
					GetLightUVScaleOffset(ref additionalLightData, ref uvTransform);
				}
				global::UnityEngine.Matrix4x4 value = s_DirLightProj * uvTransform * visibleMainLight.localToWorldMatrix.inverse;
				cmd.SetGlobalTexture(ShaderProperty.mainLightTexture, cookie);
				cmd.SetGlobalMatrix(ShaderProperty.mainLightWorldToLight, value);
				value2 = (float)lightCookieShaderFormat;
			}
			else
			{
				cmd.SetGlobalTexture(ShaderProperty.mainLightTexture, global::UnityEngine.Texture2D.whiteTexture);
				cmd.SetGlobalMatrix(ShaderProperty.mainLightWorldToLight, global::UnityEngine.Matrix4x4.identity);
				value2 = -1f;
			}
			cmd.SetGlobalFloat(ShaderProperty.mainLightCookieTextureFormat, value2);
			return flag;
		}

		private LightCookieShaderFormat GetLightCookieShaderFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat cookieFormat)
		{
			if (cookieFormat > global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_UInt)
			{
				if (cookieFormat > global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_SFloat)
				{
					if (cookieFormat > (global::UnityEngine.Experimental.Rendering.GraphicsFormat)55)
					{
						if ((uint)(cookieFormat + -102) > 24u)
						{
							return LightCookieShaderFormat.RGB;
						}
						if ((((1 << (int)(cookieFormat + -102)) & 3) | (int)((((uint)(1 << (int)(cookieFormat + -102)) >> 23) & 3) << 23)) == 0)
						{
							return LightCookieShaderFormat.RGB;
						}
					}
					else if (cookieFormat != global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat)
					{
						return (LightCookieShaderFormat)((((uint)cookieFormat >> 1 << 1 == 54) ? 1 : 0) & 1);
					}
				}
				else if (cookieFormat > global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_UInt)
				{
					if ((cookieFormat | global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB) != global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_SFloat)
					{
						return LightCookieShaderFormat.RGB;
					}
				}
				else if ((cookieFormat | global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB) != global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_UInt)
				{
					return LightCookieShaderFormat.RGB;
				}
			}
			else if (cookieFormat > global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UInt)
			{
				if (cookieFormat > global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_UNorm)
				{
					if ((cookieFormat | global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB) != global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_UInt)
					{
						return LightCookieShaderFormat.RGB;
					}
				}
				else if ((cookieFormat | global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB) != global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_UNorm)
				{
					return LightCookieShaderFormat.RGB;
				}
			}
			else if (cookieFormat > global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm)
			{
				if ((cookieFormat | global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB) != global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UInt)
				{
					return LightCookieShaderFormat.RGB;
				}
			}
			else if ((cookieFormat | global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB) != global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm)
			{
				return LightCookieShaderFormat.RGB;
			}
			return LightCookieShaderFormat.Red;
		}

		private void GetLightUVScaleOffset(ref UniversalAdditionalLightData additionalLightData, ref global::UnityEngine.Matrix4x4 uvTransform)
		{
			UniversalAdditionalLightData universalAdditionalLightData = additionalLightData;
			float x = universalAdditionalLightData.lightCookieSize.x;
			float y = universalAdditionalLightData.lightCookieSize.y;
			float x2 = universalAdditionalLightData.lightCookieOffset.x;
			float y2 = universalAdditionalLightData.lightCookieOffset.y;
			float x3 = global::UnityEngine.Vector2.one.x;
			float y3 = global::UnityEngine.Vector2.one.y;
			float minValue = global::Unity.Mathematics.half.MinValue;
			float num;
			if (!(global::System.Math.Abs(x3 / x) < minValue))
			{
				num = x3 / x;
			}
			else
			{
				float minValue2 = global::Unity.Mathematics.half.MinValue;
				num = ((!(x3 / x >= 0f)) ? (-minValue2) : minValue2);
			}
			float minValue3 = global::Unity.Mathematics.half.MinValue;
			float num2;
			if (!(global::System.Math.Abs(y3 / y) < minValue3))
			{
				num2 = y3 / y;
			}
			else
			{
				float minValue4 = global::Unity.Mathematics.half.MinValue;
				num2 = ((!(y3 / y >= 0f)) ? (-minValue4) : minValue4);
			}
			uvTransform = global::UnityEngine.Matrix4x4.Scale(new global::UnityEngine.Vector3
			{
				x = num,
				y = num2,
				z = 1f
			});
			uvTransform.SetColumn(3, new global::UnityEngine.Vector4
			{
				x = num * -x2,
				y = num2 * -y2,
				w = 1f
			});
		}

		private bool SetupAdditionalLights(global::UnityEngine.Rendering.CommandBuffer cmd, ref LightData lightData)
		{
			int size = global::System.Math.Min(m_Settings.maxAdditionalLights, ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)lightData.visibleLights).Length);
			m_WorkMem.Resize(size);
			int num = FilterAndValidateAdditionalLights(ref lightData, m_WorkMem.lightMappings);
			if (num >= 1)
			{
				if (m_AdditionalLightsCookieAtlas != null)
				{
					if (m_AdditionalLightsCookieShaderData == null)
					{
						InitAdditionalLights(num);
					}
				}
				else
				{
					InitAdditionalLights(num);
				}
				LightCookieMapping[] lightMappings = m_WorkMem.lightMappings;
				WorkSlice<LightCookieMapping> workSlice = default;
				workSlice = new WorkSlice<LightCookieMapping>(lightMappings, num);
				int srcLen = UpdateAdditionalLightsAtlas(cmd, ref workSlice, m_WorkMem.uvRects);
				global::UnityEngine.Vector4[] uvRects = m_WorkMem.uvRects;
				WorkSlice<global::UnityEngine.Vector4> workSlice2 = default;
				workSlice2 = new WorkSlice<global::UnityEngine.Vector4>(uvRects, srcLen);
				UploadAdditionalLights(cmd, ref lightData, ref workSlice, ref workSlice2);
				return workSlice2.length > 0;
			}
			return false;
		}

		private int FilterAndValidateAdditionalLights(ref LightData lightData, LightCookieMapping[] validLightMappings)
		{
			int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)lightData.visibleLights).Length;
			int num4;
			if (length >= 1)
			{
				int mainLightIndex = lightData.mainLightIndex;
				int num = 0;
				short num2 = 0;
				short num3 = 0;
				num4 = 0;
				long num5 = 0L;
				while (true)
				{
					if (mainLightIndex == num)
					{
						num2 = (short)((ushort)num2 + (ushort)ushort.MaxValue);
					}
					else
					{
						ref global::UnityEngine.Rendering.VisibleLight reference = ref lightData.visibleLights.UnsafeElementAtMutable(num);
						global::UnityEngine.Light light = reference.light;
						if (!(light.cookie == null))
						{
							global::UnityEngine.LightType lightType = reference.lightType;
							if ((lightType | global::UnityEngine.LightType.Point) == global::UnityEngine.LightType.Point)
							{
								int num6 = validLightMappings.Length;
								if ((ushort)(short)((ushort)num2 + (ushort)num3) >= num6 || num4 + 1 >= num6)
								{
									if (length <= m_Settings.maxAdditionalLights)
									{
										break;
									}
									if (global::UnityEngine.Time.frameCount - m_PrevWarnFrame < 108001)
									{
										return num4;
									}
									m_PrevWarnFrame = global::UnityEngine.Time.frameCount;
									global::UnityEngine.Debug.LogWarning("Max light cookies (" + validLightMappings.Length + ") reached. Some visible lights (" + (~num + length) + ") might skip light cookie rendering.");
									break;
								}
								validLightMappings[(nint)num5] = new LightCookieMapping
								{
									visibleLightIndex = (ushort)num3,
									lightBufferIndex = (ushort)((ushort)num2 + (ushort)num3),
									light = light
								};
								num5 = (uint)(num4 + 1);
								num4++;
							}
							else
							{
								global::UnityEngine.Debug.LogWarning("Additional " + lightType.ToString() + " light called '" + light.name + "' has a light cookie which will not be visible.", light);
							}
						}
					}
					if (length == num + 1)
					{
						break;
					}
					num++;
					num3 = (short)((ushort)num3 + (ushort)1);
				}
			}
			else
			{
				num4 = 0;
			}
			return num4;
		}

		private int UpdateAdditionalLightsAtlas(global::UnityEngine.Rendering.CommandBuffer cmd, ref WorkSlice<LightCookieMapping> validLightMappings, global::UnityEngine.Vector4[] textureAtlasUVRects)
		{
			validLightMappings.Sort(LightCookieMapping.s_CompareByCookieSize);
			uint num = ComputeCookieRequestPixelCount(ref validLightMappings);
			global::UnityEngine.Rendering.Texture2DAtlas additionalLightsCookieAtlas = m_AdditionalLightsCookieAtlas;
			global::UnityEngine.Rendering.RTHandle atlasTexture = additionalLightsCookieAtlas.AtlasTexture;
			int x = atlasTexture.referenceSize.x;
			int y = atlasTexture.referenceSize.y;
			int num2 = m_CookieSizeDivisor;
			float num3 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
			float num4 = 1f;
			float num5 = num3;
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			int num8;
			if (((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5)))))) == float.PositiveInfinity)
			{
				num8 = int.MinValue;
			}
			else
			{
				float num9 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
				float num10 = 1f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				float num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : ((!(num11 > num10)) ? num10 : num11))))));
				num8 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
			}
			if (num8 < num2 && num < m_PrevCookieRequestPixelCount)
			{
				additionalLightsCookieAtlas.ResetAllocator();
				float num15 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
				float num16 = 1f;
				float num17 = num15;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				int cookieSizeDivisor;
				if (((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : ((!(num17 > num16)) ? num16 : num17)))))) == float.PositiveInfinity)
				{
					cookieSizeDivisor = int.MinValue;
				}
				else
				{
					float num20 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
					float num21 = 1f;
					float num22 = num20;
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					float num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 & num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num24)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : ((!(num22 > num21)) ? num21 : num22))))));
					cookieSizeDivisor = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
				}
				m_CookieSizeDivisor = cookieSizeDivisor;
				float num26 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
				float num27 = 1f;
				float num28 = num26;
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				int num31;
				if (((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 & num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num30)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num29)) : ((!(num28 > num27)) ? num27 : num28)))))) == float.PositiveInfinity)
				{
					num31 = int.MinValue;
				}
				else
				{
					float num32 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
					float num33 = 1f;
					float num34 = num32;
					uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
					uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
					float num37 = ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 & num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num36)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num35)) : ((!(num34 > num33)) ? num33 : num34))))));
					num31 = ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0);
				}
				num2 = num31;
			}
			int num38 = FetchUVRects(cmd, ref validLightMappings, textureAtlasUVRects, num2);
			if (num38 <= 0)
			{
				do
				{
					m_AdditionalLightsCookieAtlas.ResetAllocator();
					int cookieSizeDivisor2 = m_CookieSizeDivisor;
					int num39 = cookieSizeDivisor2 + 1;
					float num40 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
					float num41 = 1f;
					float num42 = num40;
					uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
					int num45;
					if (((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 & num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num44)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num43)) : ((!(num42 > num41)) ? num41 : num42)))))) == float.PositiveInfinity)
					{
						num45 = int.MinValue;
					}
					else
					{
						float num46 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
						float num47 = 1f;
						float num48 = num46;
						uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
						uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
						float num51 = ((num48 == num47) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 & num50)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num50)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num49)) : ((!(num48 > num47)) ? num47 : num48))))));
						num45 = ((num51 == num51) ? ((!(num51 < 2.1474836E+09f)) ? int.MaxValue : ((num51 > -2.1474836E+09f) ? ((int)num51) : int.MinValue)) : 0);
					}
					int cookieSizeDivisor3;
					if (num39 <= num45)
					{
						float num52 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
						float num53 = 1f;
						float num54 = num52;
						uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
						uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
						if (((num54 == num53) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 & num56)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num56)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num55)) : ((!(num54 > num53)) ? num53 : num54)))))) == float.PositiveInfinity)
						{
							cookieSizeDivisor3 = int.MinValue;
						}
						else
						{
							float num57 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
							float num58 = 1f;
							float num59 = num57;
							uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
							uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
							float num62 = ((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 & num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num61)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num60)) : ((!(num59 > num58)) ? num58 : num59))))));
							cookieSizeDivisor3 = ((num62 == num62) ? ((!(num62 < 2.1474836E+09f)) ? int.MaxValue : ((num62 > -2.1474836E+09f) ? ((int)num62) : int.MinValue)) : 0);
						}
					}
					else
					{
						cookieSizeDivisor3 = cookieSizeDivisor2 + 1;
					}
					m_CookieSizeDivisor = cookieSizeDivisor3;
					m_PrevCookieRequestPixelCount = num;
					int num63 = cookieSizeDivisor2 + 1;
					float num64 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
					float num65 = 1f;
					float num66 = num64;
					uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
					uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
					int num69;
					if (((num66 == num65) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 & num68)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num68)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num67)) : ((!(num66 > num65)) ? num65 : num66)))))) == float.PositiveInfinity)
					{
						num69 = int.MinValue;
					}
					else
					{
						float num70 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
						float num71 = 1f;
						float num72 = num70;
						uint num73 = (uint)global::System.BitConverter.SingleToInt32Bits(num72);
						uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(num71);
						float num75 = ((num72 == num71) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 & num74)) : (((num73 & 0x7FFFFFFF) > 2139095040 && (num73 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040) ? (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num74)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? (((num73 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num73)) : ((!(num72 > num71)) ? num71 : num72))))));
						num69 = ((num75 == num75) ? ((!(num75 < 2.1474836E+09f)) ? int.MaxValue : ((num75 > -2.1474836E+09f) ? ((int)num75) : int.MinValue)) : 0);
					}
					int cookieSizeDivisor4;
					if (num63 <= num69)
					{
						float num76 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
						float num77 = 1f;
						float num78 = num76;
						uint num79 = (uint)global::System.BitConverter.SingleToInt32Bits(num78);
						uint num80 = (uint)global::System.BitConverter.SingleToInt32Bits(num77);
						if (((num78 == num77) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 & num80)) : (((num79 & 0x7FFFFFFF) > 2139095040 && (num79 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : (((num80 & 0x7FFFFFFF) > 2139095040 && (num80 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040) ? (((num80 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num80)) : (((num80 & 0x7FFFFFFF) > 2139095040) ? (((num79 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num79)) : ((!(num78 > num77)) ? num77 : num78)))))) == float.PositiveInfinity)
						{
							cookieSizeDivisor4 = int.MinValue;
						}
						else
						{
							float num81 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)num / (float)(y * x)));
							float num82 = 1f;
							float num83 = num81;
							uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num83);
							uint num85 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
							float num86 = ((num83 == num82) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 & num85)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040 && (num85 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? (((num85 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num85)) : (((num85 & 0x7FFFFFFF) > 2139095040) ? (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num84)) : ((!(num83 > num82)) ? num82 : num83))))));
							cookieSizeDivisor4 = ((num86 == num86) ? ((!(num86 < 2.1474836E+09f)) ? int.MaxValue : ((num86 > -2.1474836E+09f) ? ((int)num86) : int.MinValue)) : 0);
						}
					}
					else
					{
						cookieSizeDivisor4 = cookieSizeDivisor2 + 1;
					}
					num38 = FetchUVRects(cmd, ref validLightMappings, textureAtlasUVRects, cookieSizeDivisor4);
				}
				while (num38 < 1);
				return num38;
			}
			return num38;
		}

		private int FetchUVRects(global::UnityEngine.Rendering.CommandBuffer cmd, ref WorkSlice<LightCookieMapping> validLightMappings, global::UnityEngine.Vector4[] textureAtlasUVRects, int cookieSizeDivisor)
		{
			int num;
			if (validLightMappings.length >= 1)
			{
				num = 0;
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.Texture cookie = validLightMappings[num].light.cookie;
					float y;
					float num3;
					float num4;
					float num5;
					if (cookie.dimension == global::UnityEngine.Rendering.TextureDimension.Cube)
					{
						global::UnityEngine.Vector4 vector = FetchCube(cmd, cookie, cookieSizeDivisor);
						float w = vector.w;
						float z = vector.z;
						float x = vector.x;
						y = vector.y;
						num3 = x;
						num4 = z;
						num5 = w;
					}
					else
					{
						global::UnityEngine.Vector4 vector2 = Fetch2D(cmd, cookie, cookieSizeDivisor);
						float w2 = vector2.w;
						float z2 = vector2.z;
						float x2 = vector2.x;
						y = vector2.y;
						num3 = x2;
						num4 = z2;
						num5 = w2;
					}
					float x3 = global::UnityEngine.Vector4.zero.x;
					float y2 = global::UnityEngine.Vector4.zero.y;
					float z3 = global::UnityEngine.Vector4.zero.z;
					float w3 = global::UnityEngine.Vector4.zero.w;
					if (!((num5 - w3) * (num5 - w3) + ((num4 - z3) * (num4 - z3) + ((num3 - x3) * (num3 - x3) + (y - y2) * (y - y2))) < 9.9999994E-11f))
					{
						bool graphicsUVStartsAtTop = global::UnityEngine.SystemInfo.graphicsUVStartsAtTop;
						textureAtlasUVRects[(nint)num2] = new global::UnityEngine.Vector4
						{
							x = num3,
							y = y,
							z = num4,
							w = ((!graphicsUVStartsAtTop) ? (1f - num5 - y) : num5)
						};
						if (num + 1 < validLightMappings.length)
						{
							num++;
							num2++;
							continue;
						}
						num++;
						break;
					}
					if (cookieSizeDivisor < 17)
					{
						num = 0;
					}
					else
					{
						global::UnityEngine.Debug.LogWarning("Light cookies atlas is extremely full! Some of the light cookies were discarded. Increase light cookie atlas space or reduce the amount of unique light cookies.");
					}
					break;
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		private uint ComputeCookieRequestPixelCount(ref WorkSlice<LightCookieMapping> validLightMappings)
		{
			int num3;
			if (validLightMappings.length >= 1)
			{
				int num = 0;
				int num2 = 0;
				num3 = 0;
				while (true)
				{
					global::UnityEngine.Texture cookie = validLightMappings[num].light.cookie;
					int instanceID = cookie.GetInstanceID();
					if (instanceID != num2)
					{
						int width = cookie.width;
						int height = cookie.height;
						num2 = instanceID;
						num3 += height * width;
					}
					if (num + 1 >= validLightMappings.length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num3 = 0;
			}
			return (uint)num3;
		}

		private int ApproximateCookieSizeDivisor(float requestAtlasRatio)
		{
			float num = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt(requestAtlasRatio));
			float num2 = 1f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			int result;
			if (((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))))) == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num6 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt(requestAtlasRatio));
				float num7 = 1f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				float num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8))))));
				result = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
			}
			return result;
		}

		private global::UnityEngine.Vector4 Fetch2D(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Texture cookie, int cookieSizeDivisor = 1)
		{
			int width = cookie.width;
			int height = cookie.height;
			bool flag = m_AdditionalLightsCookieAtlas.IsCached(out var scaleOffset, cookie);
			global::UnityEngine.Rendering.Texture2DAtlas additionalLightsCookieAtlas = m_AdditionalLightsCookieAtlas;
			global::UnityEngine.Vector4 scaleOffset2;
			if (flag)
			{
				scaleOffset2 = scaleOffset;
				bool flag2 = additionalLightsCookieAtlas.UpdateTexture(cmd, cookie, ref scaleOffset2);
			}
			else
			{
				scaleOffset2 = scaleOffset;
				int num = width;
				int num2 = cookieSizeDivisor;
				int num3 = num;
				int width2;
				if (num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				} > 4)
				{
					int num4 = width;
					int num5 = cookieSizeDivisor;
					int num6 = num4;
					width2 = num5 switch
					{
						0 => 0, 
						-1 => -num6, 
						_ => num6 / num5, 
					};
				}
				else
				{
					width2 = 4;
				}
				int num7 = height;
				int num8 = cookieSizeDivisor;
				int num9 = num7;
				int height2;
				if (num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} > 4)
				{
					int num10 = height;
					int num11 = cookieSizeDivisor;
					int num12 = num10;
					height2 = num11 switch
					{
						0 => 0, 
						-1 => -num12, 
						_ => num12 / num11, 
					};
				}
				else
				{
					height2 = 4;
				}
				bool flag3 = additionalLightsCookieAtlas.AllocateTexture(cmd, ref scaleOffset2, cookie, width2, height2);
			}
			global::UnityEngine.Vector2 vector = default;
			int num13 = width;
			int num14 = cookieSizeDivisor;
			int num15 = num13;
			int num19;
			if (num14 switch
			{
				0 => 0, 
				-1 => -num15, 
				_ => num15 / num14, 
			} > 4)
			{
				int num16 = width;
				int num17 = cookieSizeDivisor;
				int num18 = num16;
				num19 = num17 switch
				{
					0 => 0, 
					-1 => -num18, 
					_ => num18 / num17, 
				};
			}
			else
			{
				num19 = 4;
			}
			vector.x = num19;
			int num20 = height;
			int num21 = cookieSizeDivisor;
			int num22 = num20;
			int num26;
			if (num21 switch
			{
				0 => 0, 
				-1 => -num22, 
				_ => num22 / num21, 
			} > 4)
			{
				int num23 = height;
				int num24 = cookieSizeDivisor;
				int num25 = num23;
				num26 = num24 switch
				{
					0 => 0, 
					-1 => -num25, 
					_ => num25 / num24, 
				};
			}
			else
			{
				num26 = 4;
			}
			vector.y = num26;
			global::UnityEngine.Vector2 cookieSize = vector;
			AdjustUVRect(ref scaleOffset2, null, ref cookieSize);
			return scaleOffset2;
		}

		private global::UnityEngine.Vector4 FetchCube(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Texture cookie, int cookieSizeDivisor = 1)
		{
			int num = ComputeOctahedralCookieSize(cookie);
			bool flag = m_AdditionalLightsCookieAtlas.IsCached(out var scaleOffset, cookie);
			global::UnityEngine.Rendering.Texture2DAtlas additionalLightsCookieAtlas = m_AdditionalLightsCookieAtlas;
			global::UnityEngine.Vector4 scaleOffset2;
			if (flag)
			{
				scaleOffset2 = scaleOffset;
				bool flag2 = additionalLightsCookieAtlas.UpdateTexture(cmd, cookie, ref scaleOffset2);
			}
			else
			{
				scaleOffset2 = scaleOffset;
				int num2 = num;
				int num3 = cookieSizeDivisor;
				int num4 = num2;
				int width;
				if (num3 switch
				{
					0 => 0, 
					-1 => -num4, 
					_ => num4 / num3, 
				} > 4)
				{
					int num5 = num;
					int num6 = cookieSizeDivisor;
					int num7 = num5;
					width = num6 switch
					{
						0 => 0, 
						-1 => -num7, 
						_ => num7 / num6, 
					};
				}
				else
				{
					width = 4;
				}
				int num8 = num;
				int num9 = cookieSizeDivisor;
				int num10 = num8;
				int height;
				if (num9 switch
				{
					0 => 0, 
					-1 => -num10, 
					_ => num10 / num9, 
				} > 4)
				{
					int num11 = num;
					int num12 = cookieSizeDivisor;
					int num13 = num11;
					height = num12 switch
					{
						0 => 0, 
						-1 => -num13, 
						_ => num13 / num12, 
					};
				}
				else
				{
					height = 4;
				}
				bool flag3 = additionalLightsCookieAtlas.AllocateTexture(cmd, ref scaleOffset2, cookie, width, height);
			}
			global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
			global::UnityEngine.Vector2 vector = default;
			float x = one.x;
			int num14 = num;
			int num15 = cookieSizeDivisor;
			int num16 = num14;
			int num20;
			if (num15 switch
			{
				0 => 0, 
				-1 => -num16, 
				_ => num16 / num15, 
			} > 4)
			{
				int num17 = num;
				int num18 = cookieSizeDivisor;
				int num19 = num17;
				num20 = num18 switch
				{
					0 => 0, 
					-1 => -num19, 
					_ => num19 / num18, 
				};
			}
			else
			{
				num20 = 4;
			}
			vector.x = x * (float)num20;
			float y = one.y;
			int num21 = num;
			int num22 = cookieSizeDivisor;
			int num23 = num21;
			int num27;
			if (num22 switch
			{
				0 => 0, 
				-1 => -num23, 
				_ => num23 / num22, 
			} > 4)
			{
				int num24 = num;
				int num25 = cookieSizeDivisor;
				int num26 = num24;
				num27 = num25 switch
				{
					0 => 0, 
					-1 => -num26, 
					_ => num26 / num25, 
				};
			}
			else
			{
				num27 = 4;
			}
			vector.y = y * (float)num27;
			global::UnityEngine.Vector2 cookieSize = vector;
			AdjustUVRect(ref scaleOffset2, null, ref cookieSize);
			return scaleOffset2;
		}

		private int ComputeOctahedralCookieSize(global::UnityEngine.Texture cookie)
		{
			int num = global::System.Math.Max(cookie.width, cookie.height);
			int x = m_Settings.atlas.resolution.x;
			int y = m_Settings.atlas.resolution.y;
			float cubeOctahedralSizeScale;
			if (global::UnityEngine.Mathf.IsPowerOfTwo(x))
			{
				bool flag = global::UnityEngine.Mathf.IsPowerOfTwo(y);
				cubeOctahedralSizeScale = m_Settings.cubeOctahedralSizeScale;
				if (!flag)
				{
					int result;
					if (cubeOctahedralSizeScale * (float)num + 0.5f == float.PositiveInfinity)
					{
						result = int.MinValue;
					}
					else
					{
						float num2 = cubeOctahedralSizeScale * (float)num + 0.5f;
						result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
					}
					return result;
				}
				int value;
				if (cubeOctahedralSizeScale == float.PositiveInfinity)
				{
					value = int.MinValue;
				}
				else
				{
					float num3 = cubeOctahedralSizeScale;
					value = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				return global::UnityEngine.Mathf.NextPowerOfTwo(value) * num;
			}
			cubeOctahedralSizeScale = m_Settings.cubeOctahedralSizeScale;
			int result2;
			if (cubeOctahedralSizeScale * (float)num + 0.5f == float.PositiveInfinity)
			{
				result2 = int.MinValue;
			}
			else
			{
				float num4 = cubeOctahedralSizeScale * (float)num + 0.5f;
				result2 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			return result2;
		}

		private void AdjustUVRect(ref global::UnityEngine.Vector4 uvScaleOffset, global::UnityEngine.Texture cookie, ref global::UnityEngine.Vector2 cookieSize)
		{
			float x = uvScaleOffset.x;
			float y = uvScaleOffset.y;
			float z = uvScaleOffset.z;
			float w = uvScaleOffset.w;
			float x2 = global::UnityEngine.Vector4.zero.x;
			float y2 = global::UnityEngine.Vector4.zero.y;
			float z2 = global::UnityEngine.Vector4.zero.z;
			float w2 = global::UnityEngine.Vector4.zero.w;
			if ((w - w2) * (w - w2) + ((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) < 9.9999994E-11f)
			{
				return;
			}
			if (m_Settings.atlas.useMips)
			{
				global::UnityEngine.Rendering.Texture2DAtlas additionalLightsCookieAtlas = m_AdditionalLightsCookieAtlas;
				float value = ((additionalLightsCookieAtlas != null) ? ((additionalLightsCookieAtlas is global::UnityEngine.Rendering.PowerOfTwoTextureAtlas) ? ((float)(additionalLightsCookieAtlas as global::UnityEngine.Rendering.PowerOfTwoTextureAtlas).mipPadding) : 1f) : 1f);
				global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
				float num = global::ReSekai.Decompiler.NativeImports.exp2f(value);
				global::UnityEngine.Vector2 vector = default;
				float x3 = one.x;
				float num2;
				if (num == float.PositiveInfinity)
				{
					num2 = -2.1474836E+09f;
				}
				else
				{
					float num3 = num;
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				float num4 = x3 * num2;
				float x4 = one.x;
				float num5;
				if (num == float.PositiveInfinity)
				{
					num5 = -2.1474836E+09f;
				}
				else
				{
					float num6 = num;
					num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				vector.x = num4 + x4 * num5;
				float y3 = one.y;
				float num7;
				if (num == float.PositiveInfinity)
				{
					num7 = -2.1474836E+09f;
				}
				else
				{
					float num8 = num;
					num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
				}
				float num9 = y3 * num7;
				float y4 = one.y;
				float num10;
				if (num == float.PositiveInfinity)
				{
					num10 = -2.1474836E+09f;
				}
				else
				{
					float num11 = num;
					num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
				}
				vector.y = num9 + y4 * num10;
				uvScaleOffset = global::UnityEngine.Rendering.PowerOfTwoTextureAtlas.GetPayloadScaleOffset(in cookieSize, (global::UnityEngine.Vector2)vector, in uvScaleOffset);
			}
			else
			{
				ShrinkUVRect(ref uvScaleOffset, 0.5f, ref cookieSize);
			}
		}

		private void ShrinkUVRect(ref global::UnityEngine.Vector4 uvScaleOffset, float amountPixels, ref global::UnityEngine.Vector2 cookieSize)
		{
			global::UnityEngine.Vector2 vector = cookieSize;
			global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
			float x = uvScaleOffset.x;
			float y = uvScaleOffset.y;
			float z = uvScaleOffset.z;
			float w = uvScaleOffset.w;
			uvScaleOffset = new global::UnityEngine.Vector4
			{
				x = (vector.x - one.x * (amountPixels + amountPixels)) / vector.x * x,
				y = (vector.y - one.y * (amountPixels + amountPixels)) / vector.y * y,
				z = z + one.x * amountPixels / vector.x * x,
				w = w + one.y * amountPixels / vector.y * y
			};
		}

		private unsafe void UploadAdditionalLights(global::UnityEngine.Rendering.CommandBuffer cmd, ref LightData lightData, ref WorkSlice<LightCookieMapping> validLightMappings, ref WorkSlice<global::UnityEngine.Vector4> validUvRects)
		{
			//The blocks IL_02ad, IL_02ff, IL_0305, IL_037d, IL_0383, IL_03de, IL_03e4, IL_0434, IL_043a, IL_047c, IL_0487 are reachable both inside and outside the pinned region starting at IL_04f8. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			cmd.SetGlobalTexture(ShaderProperty.additionalLightsCookieAtlasTexture, m_AdditionalLightsCookieAtlas.AtlasTexture);
			cmd.SetGlobalFloat(ShaderProperty.additionalLightsCookieAtlasTextureFormat, (float)GetLightCookieShaderFormat(m_AdditionalLightsCookieAtlas.AtlasTexture.rt.graphicsFormat));
			int[] visibleLightIndexToShaderDataIndex = m_VisibleLightIndexToShaderDataIndex;
			int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)lightData.visibleLights).Length;
			if (length > visibleLightIndexToShaderDataIndex.Length)
			{
				m_VisibleLightIndexToShaderDataIndex = new int[length];
				visibleLightIndexToShaderDataIndex = m_VisibleLightIndexToShaderDataIndex;
			}
			int num = global::System.Math.Min(visibleLightIndexToShaderDataIndex.Length, ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)lightData.visibleLights).Length);
			if (num >= 1)
			{
				int[] visibleLightIndexToShaderDataIndex2 = m_VisibleLightIndexToShaderDataIndex;
				long num2 = 0L;
				while (true)
				{
					visibleLightIndexToShaderDataIndex2[(nint)num2] = -1;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			m_AdditionalLightsCookieShaderData.Resize(m_Settings.maxAdditionalLights);
			LightCookieShaderData additionalLightsCookieShaderData = m_AdditionalLightsCookieShaderData;
			ShaderBitArray cookieEnableBits = additionalLightsCookieShaderData.cookieEnableBits;
			global::UnityEngine.Matrix4x4[] worldToLights = additionalLightsCookieShaderData.worldToLights;
			global::UnityEngine.Vector4[] atlasUVRects = additionalLightsCookieShaderData.atlasUVRects;
			int length2 = atlasUVRects.Length;
			float[] lightTypes = additionalLightsCookieShaderData.lightTypes;
			global::System.Array.Clear(atlasUVRects, 0, length2);
			((ShaderBitArray)cookieEnableBits).Clear();
			if (validUvRects.length >= 1)
			{
				int num3 = 0;
				LightCookieMapping lightCookieMapping = validLightMappings[num3];
				LightCookieMapping lightCookieMapping2 = validLightMappings[num3];
				int[] visibleLightIndexToShaderDataIndex3 = m_VisibleLightIndexToShaderDataIndex;
				int num4 = visibleLightIndexToShaderDataIndex3.Length;
				if ((uint)lightCookieMapping.visibleLightIndex >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				visibleLightIndexToShaderDataIndex3[lightCookieMapping.visibleLightIndex] = lightCookieMapping2.lightBufferIndex;
				ref global::UnityEngine.Rendering.VisibleLight reference = ref lightData.visibleLights.UnsafeElementAtMutable(lightCookieMapping.visibleLightIndex);
				global::UnityEngine.LightType lightType = reference.lightType;
				int num5 = lightTypes.Length;
				if ((uint)lightCookieMapping2.lightBufferIndex >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				lightTypes[lightCookieMapping2.lightBufferIndex] = (float)lightType;
				global::UnityEngine.Matrix4x4 inverse = reference.localToWorldMatrix.inverse;
				int num6 = worldToLights.Length;
				if ((uint)lightCookieMapping2.lightBufferIndex >= (uint)num6)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				worldToLights[lightCookieMapping2.lightBufferIndex] = inverse;
				global::UnityEngine.Vector4 vector = validUvRects[num3];
				int num7 = atlasUVRects.Length;
				if ((uint)lightCookieMapping2.lightBufferIndex >= (uint)num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				atlasUVRects[lightCookieMapping2.lightBufferIndex] = vector;
				if (cookieEnableBits.data != null)
				{
				}
				float[] data = cookieEnableBits.data;
				uint num8;
				float[] data2;
				fixed (float* ptr = data)
				{
					num8 = *(uint*)((byte*)ptr + (ushort)((uint)lightCookieMapping2.lightBufferIndex >> (5 & 0xF)) * 4L);
					data2 = cookieEnableBits.data;
				}
				while (true)
				{
					fixed (float* ptr2 = data2)
					{
						*(uint*)((byte*)ptr2 + (ushort)((uint)lightCookieMapping2.lightBufferIndex >> (5 & 0xF)) * 4L) = num8 | (uint)(1 << (int)lightCookieMapping2.lightBufferIndex);
						if (reference.lightType == global::UnityEngine.LightType.Spot)
						{
							global::UnityEngine.Matrix4x4 matrix4x = global::UnityEngine.Matrix4x4.Perspective(reference.spotAngle, 1f, 0.001f, reference.range);
							global::UnityEngine.Vector4 column = matrix4x.GetColumn(2);
							matrix4x.SetColumn(2, new global::UnityEngine.Vector4
							{
								x = -column.x,
								y = -column.y,
								z = -column.z,
								w = -column.w
							});
							int num9 = worldToLights.Length;
							if ((uint)lightCookieMapping2.lightBufferIndex >= (uint)num9)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Matrix4x4 matrix4x2 = worldToLights[lightCookieMapping2.lightBufferIndex];
							global::UnityEngine.Matrix4x4 matrix4x3 = matrix4x * matrix4x2;
							int num10 = worldToLights.Length;
							if ((uint)lightCookieMapping2.lightBufferIndex >= (uint)num10)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							worldToLights[lightCookieMapping2.lightBufferIndex] = matrix4x3;
						}
						if (num3 + 1 < validUvRects.length)
						{
							num3++;
							lightCookieMapping = validLightMappings[num3];
							lightCookieMapping2 = validLightMappings[num3];
							visibleLightIndexToShaderDataIndex3 = m_VisibleLightIndexToShaderDataIndex;
							num4 = visibleLightIndexToShaderDataIndex3.Length;
							if ((uint)lightCookieMapping.visibleLightIndex >= (uint)num4)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							visibleLightIndexToShaderDataIndex3[lightCookieMapping.visibleLightIndex] = lightCookieMapping2.lightBufferIndex;
							reference = ref lightData.visibleLights.UnsafeElementAtMutable(lightCookieMapping.visibleLightIndex);
							lightType = reference.lightType;
							num5 = lightTypes.Length;
							if ((uint)lightCookieMapping2.lightBufferIndex >= (uint)num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							lightTypes[lightCookieMapping2.lightBufferIndex] = (float)lightType;
							inverse = reference.localToWorldMatrix.inverse;
							num6 = worldToLights.Length;
							if ((uint)lightCookieMapping2.lightBufferIndex >= (uint)num6)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							worldToLights[lightCookieMapping2.lightBufferIndex] = inverse;
							vector = validUvRects[num3];
							num7 = atlasUVRects.Length;
							if ((uint)lightCookieMapping2.lightBufferIndex >= (uint)num7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							atlasUVRects[lightCookieMapping2.lightBufferIndex] = vector;
							if (cookieEnableBits.data != null)
							{
							}
							data = cookieEnableBits.data;
							fixed (float* ptr = data)
							{
								num8 = *(uint*)((byte*)ptr + (ushort)((uint)lightCookieMapping2.lightBufferIndex >> (5 & 0xF)) * 4L);
								data2 = cookieEnableBits.data;
							}
							continue;
						}
						m_AdditionalLightsCookieShaderData.Upload(cmd);
						break;
					}
				}
			}
			else
			{
				m_AdditionalLightsCookieShaderData.Upload(cmd);
			}
		}
	}
}
