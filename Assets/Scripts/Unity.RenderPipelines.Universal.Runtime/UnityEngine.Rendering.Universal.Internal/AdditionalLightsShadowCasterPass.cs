using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ReSekai.Decompiler;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class AdditionalLightsShadowCasterPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class AdditionalShadowsConstantBuffer
		{
			public static int _AdditionalLightsWorldToShadow;

			public static int _AdditionalShadowParams;

			public static int _AdditionalShadowOffset0;

			public static int _AdditionalShadowOffset1;

			public static int _AdditionalShadowFadeParams;

			public static int _AdditionalShadowmapSize;
		}

		internal struct ShadowResolutionRequest
		{
			public int visibleLightIndex;

			public int perLightShadowSliceIndex;

			public int requestedResolution;

			public bool softShadow;

			public bool pointLightShadow;

			public int offsetX;

			public int offsetY;

			public int allocatedResolution;

			public ShadowResolutionRequest(int _visibleLightIndex, int _perLightShadowSliceIndex, int _requestedResolution, bool _softShadow, bool _pointLightShadow)
			{
				visibleLightIndex = _visibleLightIndex;
				perLightShadowSliceIndex = _perLightShadowSliceIndex;
				requestedResolution = _requestedResolution;
				offsetX = 0;
				offsetY = 0;
				softShadow = _softShadow;
				pointLightShadow = _pointLightShadow;
				allocatedResolution = 0;
			}
		}

		internal class PassData
		{
			internal AdditionalLightsShadowCasterPass pass;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph graph;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle shadowmapTexture;

			internal global::UnityEngine.Rendering.Universal.RenderingData renderingData;

			internal int shadowmapID;

			internal bool emptyShadowmap;
		}

		[global::System.ObsoleteAttribute("AdditionalLightsShadowCasterPass.m_AdditionalShadowsBufferId was deprecated. Shadow slice matrix is now passed to the GPU using an entry in buffer m_AdditionalLightsWorldToShadow_SSBO", false)]
		public static int m_AdditionalShadowsBufferId;

		[global::System.ObsoleteAttribute("AdditionalLightsShadowCasterPass.m_AdditionalShadowsIndicesId was deprecated. Shadow slice index is now passed to the GPU using last member of an entry in buffer m_AdditionalShadowParams_SSBO", false)]
		public static int m_AdditionalShadowsIndicesId;

		private static readonly global::UnityEngine.Vector4 c_DefaultShadowParams = new global::UnityEngine.Vector4
		{
			w = -1f
		};

		private static int m_AdditionalLightsWorldToShadow_SSBO;

		private static int m_AdditionalShadowParams_SSBO;

		private bool m_UseStructuredBuffer;

		private const int k_ShadowmapBufferBits = 16;

		private int m_AdditionalLightsShadowmapID;

		internal global::UnityEngine.Rendering.RTHandle m_AdditionalLightsShadowmapHandle;

		private float m_MaxShadowDistanceSq;

		private float m_CascadeBorder;

		private global::UnityEngine.Rendering.Universal.ShadowSliceData[] m_AdditionalLightsShadowSlices;

		private int[] m_VisibleLightIndexToAdditionalLightIndex;

		private int[] m_AdditionalLightIndexToVisibleLightIndex;

		private global::System.Collections.Generic.List<int> m_ShadowSliceToAdditionalLightIndex = new global::System.Collections.Generic.List<int>();

		private global::System.Collections.Generic.List<int> m_GlobalShadowSliceIndexToPerLightShadowSliceIndex = new global::System.Collections.Generic.List<int>();

		private global::UnityEngine.Vector4[] m_AdditionalLightIndexToShadowParams;

		private global::UnityEngine.Matrix4x4[] m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Internal.AdditionalLightsShadowCasterPass.ShadowResolutionRequest> m_ShadowResolutionRequests = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Internal.AdditionalLightsShadowCasterPass.ShadowResolutionRequest>();

		private float[] m_VisibleLightIndexToCameraSquareDistance;

		private ShadowResolutionRequest[] m_SortedShadowResolutionRequests;

		private int[] m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex;

		private global::System.Collections.Generic.List<global::UnityEngine.RectInt> m_UnusedAtlasSquareAreas = new global::System.Collections.Generic.List<global::UnityEngine.RectInt>();

		private bool m_CreateEmptyShadowmap;

		private int renderTargetWidth;

		private int renderTargetHeight;

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSetupSampler = new global::UnityEngine.Rendering.ProfilingSampler("Setup Additional Shadows");

		private const float LightTypeIdentifierInShadowParams_Spot = 0f;

		private const float LightTypeIdentifierInShadowParams_Point = 1f;

		private const int kMinimumPunctualLightHardShadowResolution = 8;

		private const int kMinimumPunctualLightSoftShadowResolution = 16;

		private global::System.Collections.Generic.Dictionary<int, ulong> m_ShadowRequestsHashes = new global::System.Collections.Generic.Dictionary<int, ulong>();

		public AdditionalLightsShadowCasterPass(global::UnityEngine.Rendering.Universal.RenderPassEvent evt)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("AdditionalLightsShadowCasterPass");
			renderPassEvent = evt;
			AdditionalShadowsConstantBuffer._AdditionalLightsWorldToShadow = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsWorldToShadow");
			AdditionalShadowsConstantBuffer._AdditionalShadowParams = global::UnityEngine.Shader.PropertyToID("_AdditionalShadowParams");
			AdditionalShadowsConstantBuffer._AdditionalShadowOffset0 = global::UnityEngine.Shader.PropertyToID("_AdditionalShadowOffset0");
			AdditionalShadowsConstantBuffer._AdditionalShadowOffset1 = global::UnityEngine.Shader.PropertyToID("_AdditionalShadowOffset1");
			AdditionalShadowsConstantBuffer._AdditionalShadowFadeParams = global::UnityEngine.Shader.PropertyToID("_AdditionalShadowFadeParams");
			AdditionalShadowsConstantBuffer._AdditionalShadowmapSize = global::UnityEngine.Shader.PropertyToID("_AdditionalShadowmapSize");
			m_AdditionalLightsShadowmapID = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsShadowmapTexture");
			m_AdditionalLightsWorldToShadow_SSBO = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsWorldToShadow_SSBO");
			m_AdditionalShadowParams_SSBO = global::UnityEngine.Shader.PropertyToID("_AdditionalShadowParams_SSBO");
			m_UseStructuredBuffer = global::UnityEngine.Rendering.Universal.RenderingUtils.useStructuredBuffer;
			int maxVisibleAdditionalLights = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleAdditionalLights;
			int num = ((!m_UseStructuredBuffer) ? global::System.Math.Min(maxVisibleAdditionalLights + 1, maxVisibleAdditionalLights) : (maxVisibleAdditionalLights + 1));
			m_AdditionalLightIndexToVisibleLightIndex = new int[num];
			m_VisibleLightIndexToAdditionalLightIndex = new int[maxVisibleAdditionalLights + 1];
			m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex = new int[maxVisibleAdditionalLights + 1];
			m_AdditionalLightIndexToShadowParams = new global::UnityEngine.Vector4[num];
			m_VisibleLightIndexToCameraSquareDistance = new float[maxVisibleAdditionalLights + 1];
			if (!m_UseStructuredBuffer)
			{
				m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix = new global::UnityEngine.Matrix4x4[maxVisibleAdditionalLights];
				m_UnusedAtlasSquareAreas.Capacity = maxVisibleAdditionalLights;
				m_ShadowResolutionRequests.Capacity = maxVisibleAdditionalLights;
			}
		}

		public void Dispose()
		{
			m_AdditionalLightsShadowmapHandle?.Release();
		}

		private int GetPunctualLightShadowSlicesCount(in global::UnityEngine.LightType lightType)
		{
			global::UnityEngine.LightType lightType2 = lightType;
			if (lightType2 != global::UnityEngine.LightType.Spot)
			{
				return (lightType2 == global::UnityEngine.LightType.Point) ? 6 : 0;
			}
			return 1;
		}

		internal static float CalcGuardAngle(float frustumAngleInDegrees, float guardBandSizeInTexels, float sliceResolutionInTexels)
		{
			float num = global::ReSekai.Decompiler.NativeImports.tanf(frustumAngleInDegrees * ((float)3.141592653589793 / 180f) * 0.5f);
			float num2 = global::ReSekai.Decompiler.NativeImports.atanf((guardBandSizeInTexels * 0.5f / (sliceResolutionInTexels * 0.5f) + 1f) * num);
			return (num2 - frustumAngleInDegrees * ((float)3.141592653589793 / 180f) * 0.5f + (num2 - frustumAngleInDegrees * ((float)3.141592653589793 / 180f) * 0.5f)) * 57.29578f;
		}

		private int MinimalPunctualLightShadowResolution(bool softShadow)
		{
			return (!softShadow) ? 8 : 16;
		}

		internal static float GetPointLightShadowFrustumFovBiasInDegrees(int shadowSliceResolution, bool shadowFiltering)
		{
			int value;
			if (shadowSliceResolution < 9)
			{
				value = 1082130432;
				return global::System.BitConverter.Int32BitsToSingle(value);
			}
			if (shadowSliceResolution >= 17)
			{
				if (shadowSliceResolution >= 33)
				{
					if (shadowSliceResolution >= 65)
					{
						if (shadowSliceResolution < 129)
						{
							value = 1082403062;
							goto IL_017a;
						}
						if (shadowSliceResolution >= 257)
						{
							if (shadowSliceResolution < 513)
							{
								value = 1065353216;
								goto IL_017a;
							}
							if (!shadowFiltering)
							{
								value = ((shadowSliceResolution <= 1024) ? 1056964608 : 1082130432);
								return global::System.BitConverter.Int32BitsToSingle(value);
							}
							value = ((shadowSliceResolution <= 1024) ? 1056964608 : 1082130432);
						}
						else
						{
							if (!shadowFiltering)
							{
								value = 1073867653;
								return global::System.BitConverter.Int32BitsToSingle(value);
							}
							value = 1073867653;
						}
					}
					else
					{
						if (!shadowFiltering)
						{
							value = 1091179643;
							return global::System.BitConverter.Int32BitsToSingle(value);
						}
						value = 1091179643;
					}
				}
				else
				{
					if (!shadowFiltering)
					{
						value = 1100244582;
						return global::System.BitConverter.Int32BitsToSingle(value);
					}
					value = 1100244582;
				}
				goto IL_0202;
			}
			return 43f;
			IL_017a:
			if (!shadowFiltering)
			{
				return global::System.BitConverter.Int32BitsToSingle(value);
			}
			IL_0202:
			float num;
			if (shadowSliceResolution > 32)
			{
				if (shadowSliceResolution > 64)
				{
					if (shadowSliceResolution > 128)
					{
						if (shadowSliceResolution > 256)
						{
							if (shadowSliceResolution > 512)
							{
								return (shadowSliceResolution >= 1025) ? global::System.BitConverter.Int32BitsToSingle(value) : (global::System.BitConverter.Int32BitsToSingle(value) + 0.17f);
							}
							num = 0.39f;
						}
						else
						{
							num = 0.85f;
						}
					}
					else
					{
						num = 1.77f;
					}
				}
				else
				{
					num = 4.07f;
				}
			}
			else
			{
				num = 9.35f;
			}
			return global::System.BitConverter.Int32BitsToSingle(value) + num;
		}

		internal void InsertionSort(ShadowResolutionRequest[] array, int startIndex, int lastIndex)
		{
			if (startIndex + 1 >= lastIndex)
			{
				return;
			}
			int num = startIndex + 1;
			long num2 = startIndex + 1;
			bool flag = (uint)startIndex >> 31 != 0;
			int num3 = startIndex;
			bool flag2 = flag;
			long num4 = num2;
			int num5 = num;
			while (true)
			{
				int num6 = array.Length;
				if ((uint)num5 >= (uint)num6)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ShadowResolutionRequest shadowResolutionRequest = array[(nint)num4];
				int visibleLightIndex = array[(nint)num4].visibleLightIndex;
				int perLightShadowSliceIndex = array[(nint)num4].perLightShadowSliceIndex;
				int requestedResolution = array[(nint)num4].requestedResolution;
				bool softShadow = array[(nint)num4].softShadow;
				bool pointLightShadow = array[(nint)num4].pointLightShadow;
				int num7;
				if (flag2)
				{
					num7 = num3;
				}
				else
				{
					if ((uint)num3 >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num8 = num3;
					long num9 = (uint)num3;
					int num10 = num3 + 1;
					num7 = num3;
					while (true)
					{
						int requestedResolution2 = array[num8].requestedResolution;
						if (requestedResolution <= requestedResolution2 && (softShadow || requestedResolution != requestedResolution2 || !array[num8].softShadow))
						{
							if (requestedResolution != requestedResolution2)
							{
								break;
							}
							bool softShadow2 = array[num8].softShadow;
							if (pointLightShadow || softShadow != softShadow2 || !array[num8].pointLightShadow)
							{
								if (softShadow != softShadow2)
								{
									break;
								}
								if (pointLightShadow == array[num8].pointLightShadow)
								{
									float[] visibleLightIndexToCameraSquareDistance = m_VisibleLightIndexToCameraSquareDistance;
									int num11 = visibleLightIndexToCameraSquareDistance.Length;
									if ((uint)visibleLightIndex >= (uint)num11)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									int visibleLightIndex2 = array[num8].visibleLightIndex;
									if ((uint)visibleLightIndex2 >= (uint)num11)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if (visibleLightIndexToCameraSquareDistance[visibleLightIndex] < visibleLightIndexToCameraSquareDistance[visibleLightIndex2])
									{
										goto IL_05fb;
									}
								}
								if (pointLightShadow == array[num8].pointLightShadow)
								{
									float[] visibleLightIndexToCameraSquareDistance2 = m_VisibleLightIndexToCameraSquareDistance;
									int num12 = visibleLightIndexToCameraSquareDistance2.Length;
									if ((uint)visibleLightIndex >= (uint)num12)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									int visibleLightIndex3 = array[num8].visibleLightIndex;
									if ((uint)visibleLightIndex3 >= (uint)num12)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if (visibleLightIndex < visibleLightIndex3 && visibleLightIndexToCameraSquareDistance2[visibleLightIndex] == visibleLightIndexToCameraSquareDistance2[visibleLightIndex3])
									{
										goto IL_05fb;
									}
								}
								if (pointLightShadow != array[num8].pointLightShadow)
								{
									break;
								}
								float[] visibleLightIndexToCameraSquareDistance3 = m_VisibleLightIndexToCameraSquareDistance;
								int num13 = visibleLightIndexToCameraSquareDistance3.Length;
								if ((uint)visibleLightIndex >= (uint)num13)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								int visibleLightIndex4 = array[num8].visibleLightIndex;
								if ((uint)visibleLightIndex4 >= (uint)num13)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (visibleLightIndex != visibleLightIndex4 || visibleLightIndexToCameraSquareDistance3[visibleLightIndex] != visibleLightIndexToCameraSquareDistance3[visibleLightIndex4] || perLightShadowSliceIndex >= array[num8].perLightShadowSliceIndex)
								{
									break;
								}
							}
						}
						IL_05fb:
						ShadowResolutionRequest shadowResolutionRequest2 = array[num8];
						if ((uint)(num9 + 1L) >= (uint)num6)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[num10] = shadowResolutionRequest2;
						if (num7 > 0)
						{
							num6 = array.Length;
							if ((uint)(num9 + -1L) >= (uint)num6)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num8 += -1;
							num9 += -1L;
							num10 += -1;
							num7 += -1;
							continue;
						}
						num7 = -1;
						break;
					}
				}
				array[num7 + 1] = shadowResolutionRequest;
				if (num5 + 1 == lastIndex)
				{
					break;
				}
				int num14 = num5 + 1;
				long num15 = num4 + 1L;
				bool flag3 = (uint)(num3 + 1) >> 31 != 0;
				num3++;
				flag2 = flag3;
				num4 = num15;
				num5 = num14;
			}
		}

		private int EstimateScaleFactorNeededToFitAllShadowsInAtlas(in ShadowResolutionRequest[] shadowResolutionRequests, int endIndex, int atlasWidth)
		{
			long num5;
			if (endIndex >= 1)
			{
				ShadowResolutionRequest[] array = shadowResolutionRequests;
				int num = array.Length;
				long num2 = 0L;
				int num3 = 0;
				long num4 = 0L;
				int requestedResolution;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					requestedResolution = array[num3].requestedResolution;
					if ((uint)endIndex == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
					num4 += requestedResolution * requestedResolution;
				}
				num5 = num4 + requestedResolution * requestedResolution;
			}
			else
			{
				num5 = 0L;
			}
			int num6 = 1;
			long num7 = 1L;
			while (num5 > (long)num6 * (long)(atlasWidth * atlasWidth) * num6)
			{
				num6 = (int)(num7 & 0x7FFFFFFFL) << 1;
				num7 = (num7 & 0x7FFFFFFFL) << 1;
			}
			return num6;
		}

		private void AtlasLayout(int atlasSize, int totalShadowSlicesCount, int estimatedScaleFactor)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RectInt> unusedAtlasSquareAreas = m_UnusedAtlasSquareAreas;
			int num = estimatedScaleFactor;
			long num2 = (uint)estimatedScaleFactor;
			while (true)
			{
				global::UnityEngine.RectInt item = new global::UnityEngine.RectInt(0, 0, atlasSize, atlasSize);
				unusedAtlasSquareAreas.Clear();
				unusedAtlasSquareAreas.Add(item);
				if (totalShadowSlicesCount < 1)
				{
					break;
				}
				long num3 = 0L;
				int num4 = 0;
				int num5 = totalShadowSlicesCount;
				while (true)
				{
					ShadowResolutionRequest[] sortedShadowResolutionRequests = m_SortedShadowResolutionRequests;
					int requestedResolution = sortedShadowResolutionRequests[(nint)num3].requestedResolution;
					bool softShadow = sortedShadowResolutionRequests[(nint)num3].softShadow;
					int num6 = requestedResolution;
					int num7 = num;
					int num8 = num6;
					if (num7 switch
					{
						0 => 0, 
						-1 => -num8, 
						_ => num8 / num7, 
					} < (softShadow ? 16 : 8))
					{
						return;
					}
					global::System.Collections.Generic.List<global::UnityEngine.RectInt> unusedAtlasSquareAreas2 = m_UnusedAtlasSquareAreas;
					int num9;
					global::UnityEngine.RectInt rectInt;
					for (num9 = 0; num9 < unusedAtlasSquareAreas2.Count; num9++)
					{
						rectInt = unusedAtlasSquareAreas2[num9];
						int num10 = requestedResolution;
						int num11 = num;
						int num12 = num10;
						if (num11 switch
						{
							0 => 0, 
							-1 => -num12, 
							_ => num12 / num11, 
						} <= rectInt.width)
						{
							goto IL_0243;
						}
						unusedAtlasSquareAreas2 = m_UnusedAtlasSquareAreas;
					}
					break;
					IL_0243:
					ShadowResolutionRequest[] sortedShadowResolutionRequests2 = m_SortedShadowResolutionRequests;
					sortedShadowResolutionRequests2[(nint)num3].offsetX = rectInt.x;
					sortedShadowResolutionRequests2[(nint)num3].offsetY = rectInt.y;
					ref ShadowResolutionRequest reference = ref sortedShadowResolutionRequests2[(nint)num3];
					int num13 = requestedResolution;
					int num14 = num;
					int num15 = num13;
					reference.allocatedResolution = num14 switch
					{
						0 => 0, 
						-1 => -num15, 
						_ => num15 / num14, 
					};
					m_UnusedAtlasSquareAreas.RemoveAt(num9);
					if (~num4 + totalShadowSlicesCount >= 1)
					{
						int x = rectInt.x;
						int y = rectInt.y;
						int num16 = 1;
						int num17 = y;
						int num18 = x;
						while (true)
						{
							int num19 = num18;
							int num20 = requestedResolution;
							int num21 = num;
							int num22 = num20;
							int num23 = num19 + num21 switch
							{
								0 => 0, 
								-1 => -num22, 
								_ => num22 / num21, 
							};
							int num24 = requestedResolution;
							int num25 = num;
							int num26 = num24;
							if (num23 + num25 switch
							{
								0 => 0, 
								-1 => -num26, 
								_ => num26 / num25, 
							} <= rectInt.width + rectInt.x)
							{
								int num27 = num18;
								int num28 = requestedResolution;
								int num29 = num;
								int num30 = num28;
								num18 = num27 + num29 switch
								{
									0 => 0, 
									-1 => -num30, 
									_ => num30 / num29, 
								};
							}
							else
							{
								int num31 = num17;
								int num32 = requestedResolution;
								int num33 = num;
								int num34 = num32;
								int num35 = num31 + num33 switch
								{
									0 => 0, 
									-1 => -num34, 
									_ => num34 / num33, 
								};
								int num36 = requestedResolution;
								int num37 = num;
								int num38 = num36;
								if (num35 + num37 switch
								{
									0 => 0, 
									-1 => -num38, 
									_ => num38 / num37, 
								} > rectInt.height + rectInt.y)
								{
									break;
								}
								int x2 = rectInt.x;
								int num39 = num17;
								int num40 = requestedResolution;
								int num41 = num;
								int num42 = num40;
								num17 = num39 + num41 switch
								{
									0 => 0, 
									-1 => -num42, 
									_ => num42 / num41, 
								};
								num18 = x2;
							}
							global::System.Collections.Generic.List<global::UnityEngine.RectInt> unusedAtlasSquareAreas3 = m_UnusedAtlasSquareAreas;
							int index = num9 + num16 + -1;
							int xMin = num18;
							int yMin = num17;
							int num43 = requestedResolution;
							int num44 = num;
							int num45 = num43;
							int width = num44 switch
							{
								0 => 0, 
								-1 => -num45, 
								_ => num45 / num44, 
							};
							int num46 = requestedResolution;
							int num47 = num;
							int num48 = num46;
							unusedAtlasSquareAreas3.Insert(index, new global::UnityEngine.RectInt(xMin, yMin, width, num47 switch
							{
								0 => 0, 
								-1 => -num48, 
								_ => num48 / num47, 
							}));
							if (num5 == num16 + 1)
							{
								break;
							}
							num16++;
						}
					}
					if (num4 + 1 == totalShadowSlicesCount)
					{
						return;
					}
					num3 = (uint)(num4 + 1);
					num4++;
					num5 += -1;
				}
				unusedAtlasSquareAreas = m_UnusedAtlasSquareAreas;
				num = (int)(num2 & 0x7FFFFFFFL) << 1;
				num2 = (num2 & 0x7FFFFFFFL) << 1;
			}
		}

		private ulong ResolutionLog2ForHash(int resolution)
		{
			return (((resolution <= 1024) ? 512 : 2048) == resolution) ? ((resolution <= 1024) ? 9uL : 11uL) : ((((resolution <= 1024) ? 1024 : 4096) != resolution) ? 8uL : ((resolution <= 1024) ? 10uL : 12uL));
		}

		private ulong ComputeShadowRequestHash(ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)renderingData.lightData.visibleLights).Length;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights = renderingData.lightData.visibleLights;
			long num2;
			long num3;
			long num4;
			long num5;
			long num6;
			long num7;
			long num8;
			long num9;
			if (length >= 1)
			{
				global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights2 = renderingData.lightData.visibleLights;
				int num = 0;
				num2 = 0L;
				num3 = 0L;
				num4 = 0L;
				num5 = 0L;
				num6 = 0L;
				num7 = 0L;
				num8 = 0L;
				num9 = 0L;
				while (true)
				{
					if (IsValidShadowCastingLight(ref renderingData.lightData, num))
					{
						ref global::UnityEngine.Rendering.VisibleLight reference = ref visibleLights2.UnsafeElementAt(num);
						global::UnityEngine.LightType lightType = reference.lightType;
						global::UnityEngine.LightShadows shadows = reference.light.shadows;
						int num10 = renderingData.shadowData.resolution[num];
						int num11 = renderingData.shadowData.resolution[num];
						int num12 = renderingData.shadowData.resolution[num];
						int num13 = renderingData.shadowData.resolution[num];
						int num14 = renderingData.shadowData.resolution[num];
						int num15 = renderingData.shadowData.resolution[num];
						long num16 = ((num14 == 2048) ? (num2 + 1L) : num2);
						long num17 = ((num15 == 4096) ? (num3 + 1L) : num3);
						long num18 = ((num13 == 1024) ? (num4 + 1L) : num4);
						long num19 = ((num12 == 512) ? (num5 + 1L) : num5);
						long num20 = ((num11 == 256) ? (num6 + 1L) : num6);
						long num21 = ((num10 == 128) ? (num7 + 1L) : num7);
						long num22 = ((shadows == global::UnityEngine.LightShadows.Soft) ? (num8 + 1L) : num8);
						num9 = ((lightType == global::UnityEngine.LightType.Point) ? (num9 + 1L) : num9);
						num8 = num22;
						num7 = num21;
						num6 = num20;
						num5 = num19;
						num4 = num18;
						num3 = num17;
						num2 = num16;
					}
					if (length == num + 1)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0L;
				num3 = 0L;
				num4 = 0L;
				num5 = 0L;
				num6 = 0L;
				num7 = 0L;
				num8 = 0L;
				num9 = 0L;
			}
			int additionalLightsShadowmapWidth = renderingData.shadowData.additionalLightsShadowmapWidth;
			return (ulong)(((num2 & 0x3FFFL) << 50) | ((num3 & 0x7FL) << 57) | ((num4 & 0x1FFFFFL) << 43) | ((num5 & 0x1FFFFFFFL) << 35) | ((num6 & 0x1FFFFFFFFFL) << 27) | ((num7 & 0x1FFFFFFFFFFFL) << 19) | ((num8 & 0x1FFFFFFFFFFFFFL) << 11) | ((num9 & 0x1FFFFFFFFFFFFFFFL) << 3) | (((additionalLightsShadowmapWidth == ((additionalLightsShadowmapWidth <= 1024) ? 512 : 2048)) ? ((additionalLightsShadowmapWidth <= 1024) ? 9L : 11L) : ((additionalLightsShadowmapWidth != ((additionalLightsShadowmapWidth <= 1024) ? 1024 : 4096)) ? 8L : ((additionalLightsShadowmapWidth <= 1024) ? 10L : 12L))) + -8L));
		}

		public bool Setup(ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.ProfilingSampler profilingSetupSampler = m_ProfilingSetupSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(null, profilingSetupSampler);
			bool result;
			if (renderingData.shadowData.additionalLightShadowsEnabled)
			{
				try
				{
					if (renderingData.shadowData.supportsAdditionalLightShadows)
					{
						Clear();
						int additionalLightsShadowmapWidth = renderingData.shadowData.additionalLightsShadowmapWidth;
						int additionalLightsShadowmapHeight = renderingData.shadowData.additionalLightsShadowmapHeight;
						renderTargetWidth = additionalLightsShadowmapWidth;
						renderTargetHeight = additionalLightsShadowmapHeight;
						m_ShadowResolutionRequests.Clear();
						global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights = renderingData.lightData.visibleLights;
						int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)renderingData.lightData.visibleLights).Length;
						if (m_VisibleLightIndexToAdditionalLightIndex.Length < length)
						{
							m_VisibleLightIndexToAdditionalLightIndex = new int[length];
							m_VisibleLightIndexToCameraSquareDistance = new float[length];
							m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex = new int[length];
						}
						int num = ((!m_UseStructuredBuffer) ? global::System.Math.Min(length, global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleAdditionalLights) : length);
						if (num > m_AdditionalLightIndexToVisibleLightIndex.Length)
						{
							m_AdditionalLightIndexToVisibleLightIndex = new int[num];
							m_AdditionalLightIndexToShadowParams = new global::UnityEngine.Vector4[num];
						}
						float[] visibleLightIndexToCameraSquareDistance = m_VisibleLightIndexToCameraSquareDistance;
						int num2 = visibleLightIndexToCameraSquareDistance.Length;
						if ((long)((ulong)(uint)num2 << 32) >= 1L)
						{
							long num3 = 0L;
							while (true)
							{
								visibleLightIndexToCameraSquareDistance[(nint)num3] = float.MaxValue;
								if (num3 + 1L >= num2)
								{
									break;
								}
								num3++;
							}
						}
						int num6;
						if (length >= 1)
						{
							long num4 = 0L;
							int num5 = 0;
							num6 = 0;
							while (true)
							{
								if (num4 != (uint)renderingData.lightData.mainLightIndex && IsValidShadowCastingLight(ref renderingData.lightData, num5))
								{
									ref global::UnityEngine.Rendering.VisibleLight reference = ref visibleLights.UnsafeElementAt(num5);
									global::UnityEngine.LightType lightType = reference.lightType;
									if (lightType == global::UnityEngine.LightType.Spot || (lightType == global::UnityEngine.LightType.Point && 6 != 0))
									{
										int num7 = 0;
										while (true)
										{
											global::System.Collections.Generic.List<int> resolution = renderingData.shadowData.resolution;
											global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Internal.AdditionalLightsShadowCasterPass.ShadowResolutionRequest> shadowResolutionRequests = m_ShadowResolutionRequests;
											int requestedResolution = resolution[num5];
											global::UnityEngine.LightShadows shadows = reference.light.shadows;
											global::UnityEngine.LightType lightType2 = reference.lightType;
											shadowResolutionRequests.Add(new ShadowResolutionRequest
											{
												visibleLightIndex = num5,
												perLightShadowSliceIndex = num7,
												requestedResolution = requestedResolution,
												softShadow = (shadows == global::UnityEngine.LightShadows.Soft),
												pointLightShadow = (lightType2 == global::UnityEngine.LightType.Point)
											});
											if (lightType switch
											{
												global::UnityEngine.LightType.Point => 6, 
												global::UnityEngine.LightType.Spot => 1, 
												_ => 0, 
											} == num7 + 1)
											{
												break;
											}
											num7++;
										}
									}
									global::UnityEngine.Camera camera = renderingData.cameraData.camera;
									float[] visibleLightIndexToCameraSquareDistance2 = m_VisibleLightIndexToCameraSquareDistance;
									global::UnityEngine.Vector3 position = camera.transform.position;
									global::UnityEngine.Vector3 position2 = reference.light.transform.position;
									visibleLightIndexToCameraSquareDistance2[(nint)num4] = (position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
									num6 = lightType switch
									{
										global::UnityEngine.LightType.Point => 6, 
										global::UnityEngine.LightType.Spot => 1, 
										_ => 0, 
									} + num6;
								}
								if (num4 + 1L == (uint)length)
								{
									break;
								}
								num4++;
								num5++;
							}
						}
						else
						{
							num6 = 0;
						}
						ShadowResolutionRequest[] sortedShadowResolutionRequests = m_SortedShadowResolutionRequests;
						if (sortedShadowResolutionRequests != null)
						{
							if (num6 > sortedShadowResolutionRequests.Length)
							{
								m_SortedShadowResolutionRequests = new ShadowResolutionRequest[num6];
							}
						}
						else
						{
							m_SortedShadowResolutionRequests = new ShadowResolutionRequest[num6];
						}
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Internal.AdditionalLightsShadowCasterPass.ShadowResolutionRequest> shadowResolutionRequests2 = m_ShadowResolutionRequests;
						long num8 = 0L;
						int num9 = 0;
						ShadowResolutionRequest[] sortedShadowResolutionRequests2;
						while (true)
						{
							int count = shadowResolutionRequests2.Count;
							sortedShadowResolutionRequests2 = m_SortedShadowResolutionRequests;
							if (num8 >= count)
							{
								break;
							}
							ShadowResolutionRequest shadowResolutionRequest = shadowResolutionRequests2[num9];
							if ((uint)num8 >= (uint)sortedShadowResolutionRequests2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							sortedShadowResolutionRequests2[(nint)num8] = shadowResolutionRequest;
							shadowResolutionRequests2 = m_ShadowResolutionRequests;
							num8++;
							num9++;
						}
						int num10 = sortedShadowResolutionRequests2.Length;
						if ((long)num10 > (long)num6)
						{
							int num11 = num6;
							long num12 = 0L;
							long num13 = num6;
							while (true)
							{
								if ((uint)num11 >= (uint)num10)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								sortedShadowResolutionRequests2[(nint)(num6 + num12)].requestedResolution = 0;
								if (num13 + 1L >= num10)
								{
									break;
								}
								num11++;
								num12++;
								num13++;
							}
						}
						InsertionSort(sortedShadowResolutionRequests2, 0, num6);
						if (!m_UseStructuredBuffer)
						{
							num6 = global::System.Math.Min(num6, global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleAdditionalLights);
						}
						int num14;
						ShadowResolutionRequest[] sortedShadowResolutionRequests3;
						if (num6 >= 1)
						{
							while (true)
							{
								num14 = EstimateScaleFactorNeededToFitAllShadowsInAtlas(in m_SortedShadowResolutionRequests, num6, additionalLightsShadowmapWidth);
								sortedShadowResolutionRequests3 = m_SortedShadowResolutionRequests;
								if ((uint)(num6 + -1) >= (uint)sortedShadowResolutionRequests3.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								bool softShadow = sortedShadowResolutionRequests3[(nint)(num6 + -1L)].softShadow;
								if (sortedShadowResolutionRequests3[(nint)(num6 + -1L)].requestedResolution >= (softShadow ? 16 : 8) * num14)
								{
									break;
								}
								bool pointLightShadow = sortedShadowResolutionRequests3[(nint)(num6 + -1L)].pointLightShadow;
								if (((!pointLightShadow) ? (-1) : (-6)) + num6 >= 1)
								{
									num6 = ((!pointLightShadow) ? (-1) : (-6)) + num6;
									continue;
								}
								num6 = ((!pointLightShadow) ? (-1) : (-6)) + num6;
								break;
							}
						}
						else
						{
							sortedShadowResolutionRequests3 = m_SortedShadowResolutionRequests;
							num14 = 1;
						}
						int num15 = sortedShadowResolutionRequests3.Length;
						if ((long)num15 > (long)num6)
						{
							int num16 = num6;
							long num17 = 0L;
							long num18 = num6;
							while (true)
							{
								if ((uint)num16 >= (uint)num15)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								sortedShadowResolutionRequests3[(nint)(num6 + num17)].requestedResolution = 0;
								if (num18 + 1L >= num15)
								{
									break;
								}
								num16++;
								num17++;
								num18++;
							}
						}
						int[] visibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex = m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex;
						int num19 = visibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex.Length;
						if ((long)((ulong)(uint)num19 << 32) >= 1L)
						{
							long num20 = 0L;
							while (true)
							{
								visibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex[(nint)num20] = -1;
								if (num20 + 1L >= num19)
								{
									break;
								}
								num20++;
							}
						}
						if (num6 + -1 >= 0)
						{
							long num21 = (uint)(num6 + -1);
							int num22 = num6 + -1;
							while (true)
							{
								if ((uint)(num6 + -1) >= (uint)num15)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								visibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex[sortedShadowResolutionRequests3[(nint)num21].visibleLightIndex] = num22;
								if (num22 + -1 < 0)
								{
									break;
								}
								num21 = (uint)(num22 + -1);
								num22 += -1;
							}
						}
						AtlasLayout(additionalLightsShadowmapWidth, num6, num14);
						global::UnityEngine.Rendering.Universal.ShadowSliceData[] additionalLightsShadowSlices = m_AdditionalLightsShadowSlices;
						if (additionalLightsShadowSlices != null)
						{
							if (num6 > additionalLightsShadowSlices.Length)
							{
								m_AdditionalLightsShadowSlices = new global::UnityEngine.Rendering.Universal.ShadowSliceData[num6];
							}
						}
						else
						{
							m_AdditionalLightsShadowSlices = new global::UnityEngine.Rendering.Universal.ShadowSliceData[num6];
						}
						global::UnityEngine.Matrix4x4[] additionalLightShadowSliceIndexTo_WorldShadowMatrix = m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix;
						if (additionalLightShadowSliceIndexTo_WorldShadowMatrix != null)
						{
							if (m_UseStructuredBuffer && num6 > additionalLightShadowSliceIndexTo_WorldShadowMatrix.Length)
							{
								m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix = new global::UnityEngine.Matrix4x4[num6];
							}
						}
						else
						{
							m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix = new global::UnityEngine.Matrix4x4[num6];
						}
						if (num >= 1)
						{
							long num23 = 0L;
							while (true)
							{
								m_AdditionalLightIndexToShadowParams[(nint)num23] = c_DefaultShadowParams;
								if ((uint)num == num23 + 1L)
								{
									break;
								}
								num23++;
							}
						}
						if (length >= 1)
						{
							bool supportsSoftShadows = renderingData.shadowData.supportsSoftShadows;
							int num24 = 0;
							long num25 = 0L;
							int num26 = 0;
							long num27 = 0L;
							int num28 = 0;
							while (true)
							{
								ref global::UnityEngine.Rendering.VisibleLight reference2 = ref visibleLights.UnsafeElementAt(num24);
								if (num25 == (uint)renderingData.lightData.mainLightIndex)
								{
									m_VisibleLightIndexToAdditionalLightIndex[(nint)num25] = -1;
								}
								else
								{
									int[] additionalLightIndexToVisibleLightIndex = m_AdditionalLightIndexToVisibleLightIndex;
									if (num26 < additionalLightIndexToVisibleLightIndex.Length)
									{
										additionalLightIndexToVisibleLightIndex[(nint)num27] = num24;
										m_VisibleLightIndexToAdditionalLightIndex[(nint)num25] = num26;
										global::System.Collections.Generic.List<int> shadowSliceToAdditionalLightIndex = m_ShadowSliceToAdditionalLightIndex;
										if (shadowSliceToAdditionalLightIndex == null)
										{
											throw new global::System.NullReferenceException();
										}
										if (num26 < num && shadowSliceToAdditionalLightIndex.Count < num6)
										{
											global::UnityEngine.LightType lightType3 = reference2.lightType;
											global::System.Collections.Generic.List<int> shadowSliceToAdditionalLightIndex2 = m_ShadowSliceToAdditionalLightIndex;
											if (shadowSliceToAdditionalLightIndex2.Count + lightType3 switch
											{
												global::UnityEngine.LightType.Point => 6, 
												global::UnityEngine.LightType.Spot => 1, 
												_ => 0, 
											} > num6)
											{
												if (IsValidShadowCastingLight(ref renderingData.lightData, num24))
												{
													break;
												}
												shadowSliceToAdditionalLightIndex2 = m_ShadowSliceToAdditionalLightIndex;
												if (shadowSliceToAdditionalLightIndex2 == null)
												{
													throw new global::System.NullReferenceException();
												}
											}
											bool flag;
											if (lightType3 == global::UnityEngine.LightType.Spot || (lightType3 == global::UnityEngine.LightType.Point && 6 != 0))
											{
												int count2 = shadowSliceToAdditionalLightIndex2.Count;
												int num29 = 0;
												flag = false;
												while (true)
												{
													int count3 = shadowSliceToAdditionalLightIndex2.Count;
													if (renderingData.cullResults.GetShadowCasterBounds(num24, out var _) && renderingData.shadowData.supportsAdditionalLightShadows && IsValidShadowCastingLight(ref renderingData.lightData, num24))
													{
														int num30 = m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex[(nint)num25];
														if (num30 != -1)
														{
															switch (lightType3)
															{
															case global::UnityEngine.LightType.Point:
															{
																float pointLightShadowFrustumFovBiasInDegrees = GetPointLightShadowFrustumFovBiasInDegrees(m_SortedShadowResolutionRequests[num30].allocatedResolution, reference2.light.shadows == global::UnityEngine.LightShadows.Soft);
																global::UnityEngine.Rendering.Universal.ShadowSliceData[] additionalLightsShadowSlices3 = m_AdditionalLightsShadowSlices;
																if ((uint)count3 >= (uint)additionalLightsShadowSlices3.Length)
																{
																	throw new global::System.IndexOutOfRangeException();
																}
																global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
																if (global::UnityEngine.Rendering.Universal.ShadowUtils.ExtractPointLightMatrix(ref renderingData.cullResults, ref renderingData.shadowData, num24, (global::UnityEngine.CubemapFace)num29, pointLightShadowFrustumFovBiasInDegrees, out var shadowMatrix2, out additionalLightsShadowSlices3[count3].viewMatrix, out additionalLightsShadowSlices3[count3].projectionMatrix, out additionalLightsShadowSlices3[count3].splitData))
																{
																	m_ShadowSliceToAdditionalLightIndex.Add(num26);
																	m_GlobalShadowSliceIndexToPerLightShadowSliceIndex.Add(num29);
																	global::UnityEngine.Light light2 = reference2.light;
																	float shadowStrength2 = light2.shadowStrength;
																	bool softShadowsEnabled2 = supportsSoftShadows && light2.shadows == global::UnityEngine.LightShadows.Soft;
																	global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
																	float y2 = global::UnityEngine.Rendering.Universal.ShadowUtils.SoftShadowQualityToShaderProperty(light2, softShadowsEnabled2);
																	global::UnityEngine.Matrix4x4[] additionalLightShadowSliceIndexTo_WorldShadowMatrix3 = m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix;
																	int num32 = additionalLightShadowSliceIndexTo_WorldShadowMatrix3.Length;
																	additionalLightShadowSliceIndexTo_WorldShadowMatrix3[count3] = shadowMatrix2;
																	m_AdditionalLightIndexToShadowParams[(nint)num27] = new global::UnityEngine.Vector4
																	{
																		x = shadowStrength2,
																		y = y2,
																		z = 1f,
																		w = count2
																	};
																	flag = true;
																}
																break;
															}
															case global::UnityEngine.LightType.Spot:
															{
																global::UnityEngine.Rendering.Universal.ShadowSliceData[] additionalLightsShadowSlices2 = m_AdditionalLightsShadowSlices;
																if ((uint)count3 >= (uint)additionalLightsShadowSlices2.Length)
																{
																	throw new global::System.IndexOutOfRangeException();
																}
																global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
																if (global::UnityEngine.Rendering.Universal.ShadowUtils.ExtractSpotLightMatrix(ref renderingData.cullResults, ref renderingData.shadowData, num24, out var shadowMatrix, out additionalLightsShadowSlices2[count3].viewMatrix, out additionalLightsShadowSlices2[count3].projectionMatrix, out additionalLightsShadowSlices2[count3].splitData))
																{
																	m_ShadowSliceToAdditionalLightIndex.Add(num26);
																	m_GlobalShadowSliceIndexToPerLightShadowSliceIndex.Add(num29);
																	global::UnityEngine.Light light = reference2.light;
																	float shadowStrength = light.shadowStrength;
																	bool softShadowsEnabled = supportsSoftShadows && light.shadows == global::UnityEngine.LightShadows.Soft;
																	global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
																	float y = global::UnityEngine.Rendering.Universal.ShadowUtils.SoftShadowQualityToShaderProperty(light, softShadowsEnabled);
																	global::UnityEngine.Matrix4x4[] additionalLightShadowSliceIndexTo_WorldShadowMatrix2 = m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix;
																	int num31 = additionalLightShadowSliceIndexTo_WorldShadowMatrix2.Length;
																	additionalLightShadowSliceIndexTo_WorldShadowMatrix2[count3] = shadowMatrix;
																	m_AdditionalLightIndexToShadowParams[(nint)num27] = new global::UnityEngine.Vector4
																	{
																		x = shadowStrength,
																		y = y,
																		w = count2
																	};
																	flag = true;
																}
																break;
															}
															}
														}
													}
													if (lightType3 switch
													{
														global::UnityEngine.LightType.Point => 6, 
														global::UnityEngine.LightType.Spot => 1, 
														_ => 0, 
													} + -1 == num29)
													{
														break;
													}
													shadowSliceToAdditionalLightIndex2 = m_ShadowSliceToAdditionalLightIndex;
													num29++;
												}
											}
											else
											{
												flag = false;
											}
											num28 += (flag ? 1 : 0);
										}
									}
									num26++;
								}
								if (num25 + 1L == (uint)length)
								{
									break;
								}
								num24++;
								num25++;
								num27 = (uint)num26;
							}
							if (num28 == 0)
							{
								result = SetupForEmptyRendering(ref renderingData);
							}
							else
							{
								int count4 = m_ShadowSliceToAdditionalLightIndex.Count;
								int value;
								int value2;
								if (num6 >= 1)
								{
									ShadowResolutionRequest[] sortedShadowResolutionRequests4 = m_SortedShadowResolutionRequests;
									int num33 = sortedShadowResolutionRequests4.Length;
									long num34 = 0L;
									int num35 = 0;
									int num36 = 0;
									int offsetX;
									int offsetY;
									int allocatedResolution;
									while (true)
									{
										if ((uint)num34 >= (uint)num33)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										offsetX = sortedShadowResolutionRequests4[(nint)num34].offsetX;
										offsetY = sortedShadowResolutionRequests4[(nint)num34].offsetY;
										allocatedResolution = sortedShadowResolutionRequests4[(nint)num34].allocatedResolution;
										if ((uint)num6 == num34 + 1L)
										{
											break;
										}
										long num37 = num34 + 1L;
										int num38 = ((num35 <= allocatedResolution + offsetX) ? (allocatedResolution + offsetX) : num35);
										num36 = ((num36 <= allocatedResolution + offsetY) ? (allocatedResolution + offsetY) : num36);
										num35 = num38;
										num34 = num37;
									}
									int num39 = ((num35 <= allocatedResolution + offsetX) ? (allocatedResolution + offsetX) : num35);
									value = ((num36 <= allocatedResolution + offsetY) ? (allocatedResolution + offsetY) : num36);
									value2 = num39;
								}
								else
								{
									value2 = 0;
									value = 0;
								}
								renderTargetWidth = global::UnityEngine.Mathf.NextPowerOfTwo(value2);
								int num40 = global::UnityEngine.Mathf.NextPowerOfTwo(value);
								int num41 = renderTargetWidth;
								renderTargetHeight = num40;
								if (count4 >= 1)
								{
									int num42 = 0;
									long num43 = 0L;
									while (true)
									{
										int num44 = m_ShadowSliceToAdditionalLightIndex[num42];
										float x = m_AdditionalLightIndexToShadowParams[num44].x;
										float epsilon = global::UnityEngine.Mathf.Epsilon;
										float num45 = global::System.Math.Abs(0f - x);
										float num46 = global::System.Math.Abs(x);
										float num47 = 0f;
										float num48 = num46;
										uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
										uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
										float num56;
										if (((num48 == num47) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 & num50)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num50)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num49)) : ((!(num48 > num47)) ? num47 : num48)))))) * 1E-06f > epsilon * 8f)
										{
											float num51 = global::System.Math.Abs(x);
											float num52 = 0f;
											float num53 = num51;
											uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
											uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
											num56 = ((num53 == num52) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 & num55)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num55)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num54)) : ((!(num53 > num52)) ? num52 : num53)))))) * 1E-06f;
										}
										else
										{
											num56 = epsilon * 8f;
										}
										if (!(num45 < num56))
										{
											float w = m_AdditionalLightIndexToShadowParams[num44].w;
											float num57 = global::System.Math.Abs(-1f - w);
											float num58 = global::System.Math.Abs(w);
											float num59 = 1f;
											float num60 = num58;
											uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
											uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
											float num68;
											if (((num60 == num59) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 & num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num62)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num61)) : ((!(num60 > num59)) ? num59 : num60)))))) * 1E-06f > epsilon * 8f)
											{
												float num63 = global::System.Math.Abs(w);
												float num64 = 1f;
												float num65 = num63;
												uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
												uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
												num68 = ((num65 == num64) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 & num67)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num67)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num66)) : ((!(num65 > num64)) ? num64 : num65)))))) * 1E-06f;
											}
											else
											{
												num68 = epsilon * 8f;
											}
											if (!(num57 < num68))
											{
												int[] additionalLightIndexToVisibleLightIndex2 = m_AdditionalLightIndexToVisibleLightIndex;
												int num69 = additionalLightIndexToVisibleLightIndex2.Length;
												int[] visibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex2 = m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex;
												int num70 = additionalLightIndexToVisibleLightIndex2[num44];
												int num71 = visibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex2.Length;
												global::System.Collections.Generic.List<int> globalShadowSliceIndexToPerLightShadowSliceIndex = m_GlobalShadowSliceIndexToPerLightShadowSliceIndex;
												int num72 = visibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex2[num70];
												int num73 = globalShadowSliceIndexToPerLightShadowSliceIndex[num42];
												ShadowResolutionRequest[] sortedShadowResolutionRequests5 = m_SortedShadowResolutionRequests;
												int offsetX2 = sortedShadowResolutionRequests5[num73 + num72].offsetX;
												int offsetY2 = sortedShadowResolutionRequests5[num73 + num72].offsetY;
												int allocatedResolution2 = sortedShadowResolutionRequests5[num73 + num72].allocatedResolution;
												float m = global::UnityEngine.Matrix4x4.identity.m01;
												float m2 = global::UnityEngine.Matrix4x4.identity.m11;
												float m3 = global::UnityEngine.Matrix4x4.identity.m21;
												float m4 = global::UnityEngine.Matrix4x4.identity.m31;
												float m5 = global::UnityEngine.Matrix4x4.identity.m02;
												float m6 = global::UnityEngine.Matrix4x4.identity.m12;
												float m7 = global::UnityEngine.Matrix4x4.identity.m22;
												float m8 = global::UnityEngine.Matrix4x4.identity.m32;
												float m9 = global::UnityEngine.Matrix4x4.identity.m00;
												float m10 = global::UnityEngine.Matrix4x4.identity.m10;
												float m11 = global::UnityEngine.Matrix4x4.identity.m20;
												float m12 = global::UnityEngine.Matrix4x4.identity.m30;
												float m13 = global::UnityEngine.Matrix4x4.identity.m23;
												float m14 = global::UnityEngine.Matrix4x4.identity.m33;
												global::UnityEngine.Rendering.Universal.ShadowSliceData[] additionalLightsShadowSlices4 = m_AdditionalLightsShadowSlices;
												additionalLightsShadowSlices4[(nint)num43].resolution = allocatedResolution2;
												additionalLightsShadowSlices4[(nint)num43].offsetX = offsetX2;
												additionalLightsShadowSlices4[(nint)num43].offsetY = offsetY2;
												global::UnityEngine.Matrix4x4[] additionalLightShadowSliceIndexTo_WorldShadowMatrix4 = m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix;
												if ((uint)num43 >= (uint)additionalLightShadowSliceIndexTo_WorldShadowMatrix4.Length)
												{
													throw new global::System.IndexOutOfRangeException();
												}
												global::UnityEngine.Matrix4x4 matrix4x = additionalLightShadowSliceIndexTo_WorldShadowMatrix4[(nint)num43];
												global::UnityEngine.Matrix4x4 matrix4x2 = new global::UnityEngine.Matrix4x4
												{
													m00 = 1f / (float)num41 * (float)allocatedResolution2,
													m10 = m10,
													m20 = m11,
													m30 = m12,
													m01 = m,
													m11 = 1f / (float)num40 * (float)allocatedResolution2,
													m21 = m3,
													m31 = m4,
													m02 = m5,
													m12 = m6,
													m22 = m7,
													m32 = m8,
													m03 = 1f / (float)num41 * (float)offsetX2,
													m13 = 1f / (float)num40 * (float)offsetY2,
													m23 = m13,
													m33 = m14
												} * matrix4x;
												if ((uint)num43 >= (uint)additionalLightShadowSliceIndexTo_WorldShadowMatrix4.Length)
												{
													throw new global::System.IndexOutOfRangeException();
												}
												additionalLightShadowSliceIndexTo_WorldShadowMatrix4[(nint)num43] = matrix4x2;
											}
										}
										if ((uint)count4 == num43 + 1L)
										{
											break;
										}
										num42++;
										num43++;
									}
									num41 = renderTargetWidth;
									num40 = renderTargetHeight;
								}
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
								bool flag2 = global::UnityEngine.Rendering.Universal.ShadowUtils.ShadowRTReAllocateIfNeeded(ref m_AdditionalLightsShadowmapHandle, num41, num40, 16, 1, 0f, "_AdditionalLightsShadowmapTexture");
								float maxShadowDistance = renderingData.cameraData.maxShadowDistance;
								m_MaxShadowDistanceSq = maxShadowDistance * maxShadowDistance;
								float mainLightShadowCascadeBorder = renderingData.shadowData.mainLightShadowCascadeBorder;
								m_CreateEmptyShadowmap = false;
								useNativeRenderPass = true;
								m_CascadeBorder = mainLightShadowCascadeBorder;
								result = true;
							}
						}
						else
						{
							result = SetupForEmptyRendering(ref renderingData);
						}
					}
					else
					{
						result = SetupForEmptyRendering(ref renderingData);
					}
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
			else
			{
				result = false;
				profilingScope.Dispose();
			}
			return result;
		}

		private bool SetupForEmptyRendering(ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			bool stripShadowsOffVariants = renderingData.cameraData.renderer.stripShadowsOffVariants;
			if (stripShadowsOffVariants)
			{
				renderingData.shadowData.isKeywordAdditionalLightShadowsEnabled = true;
				bool flag = global::UnityEngine.Rendering.Universal.ShadowUtils.ShadowRTReAllocateIfNeeded(ref m_AdditionalLightsShadowmapHandle, 1, 1, 16, 1, 0f, "_AdditionalLightsShadowmapTexture");
				global::UnityEngine.Vector4[] additionalLightIndexToShadowParams = m_AdditionalLightIndexToShadowParams;
				m_CreateEmptyShadowmap = true;
				useNativeRenderPass = false;
				for (long num = 0L; num < additionalLightIndexToShadowParams.Length; num++)
				{
					additionalLightIndexToShadowParams[(nint)num] = c_DefaultShadowParams;
					additionalLightIndexToShadowParams = m_AdditionalLightIndexToShadowParams;
				}
				return stripShadowsOffVariants;
			}
			return stripShadowsOffVariants;
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			ConfigureTarget(m_AdditionalLightsShadowmapHandle);
			ConfigureClear(global::UnityEngine.Rendering.ClearFlag.All, new global::UnityEngine.Color
			{
				a = 1f
			});
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (m_CreateEmptyShadowmap)
			{
				global::UnityEngine.Rendering.ScriptableRenderContext context2 = context;
				SetEmptyAdditionalShadowmapAtlas(ref context2, ref renderingData);
				global::UnityEngine.Rendering.RTHandle additionalLightsShadowmapHandle = m_AdditionalLightsShadowmapHandle;
				renderingData.commandBuffer.SetGlobalTexture(value: additionalLightsShadowmapHandle.nameID, nameID: m_AdditionalLightsShadowmapID);
			}
			else if (renderingData.shadowData.supportsAdditionalLightShadows)
			{
				global::UnityEngine.Rendering.ScriptableRenderContext context3 = context;
				RenderAdditionalShadowmapAtlas(ref context3, ref renderingData);
				global::UnityEngine.Rendering.RTHandle additionalLightsShadowmapHandle2 = m_AdditionalLightsShadowmapHandle;
				renderingData.commandBuffer.SetGlobalTexture(value: additionalLightsShadowmapHandle2.nameID, nameID: m_AdditionalLightsShadowmapID);
			}
		}

		public int GetShadowLightIndexFromLightIndex(int visibleLightIndex)
		{
			if ((uint)visibleLightIndex >> 31 << 31 == 0)
			{
				int[] visibleLightIndexToAdditionalLightIndex = m_VisibleLightIndexToAdditionalLightIndex;
				if (visibleLightIndexToAdditionalLightIndex.Length <= visibleLightIndex)
				{
					return -1;
				}
				return visibleLightIndexToAdditionalLightIndex[visibleLightIndex];
			}
			return -1;
		}

		private void Clear()
		{
			m_ShadowSliceToAdditionalLightIndex.Clear();
			m_GlobalShadowSliceIndexToPerLightShadowSliceIndex.Clear();
		}

		private void SetEmptyAdditionalShadowmapAtlas(ref global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_ADDITIONAL_LIGHT_SHADOWS", state: true);
			if (!global::UnityEngine.Rendering.Universal.RenderingUtils.useStructuredBuffer)
			{
				commandBuffer.SetGlobalVectorArray(AdditionalShadowsConstantBuffer._AdditionalShadowParams, m_AdditionalLightIndexToShadowParams);
			}
			else
			{
				global::UnityEngine.ComputeBuffer additionalLightShadowParamsStructuredBuffer = global::UnityEngine.Rendering.Universal.ShaderData.instance.GetAdditionalLightShadowParamsStructuredBuffer(m_AdditionalLightIndexToShadowParams.Length);
				additionalLightShadowParamsStructuredBuffer.SetData(m_AdditionalLightIndexToShadowParams);
				commandBuffer.SetGlobalBuffer(m_AdditionalShadowParams_SSBO, additionalLightShadowParamsStructuredBuffer);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
		}

		private unsafe void RenderAdditionalShadowmapAtlas(ref global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderingData.lightData.visibleLights);
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights = renderingData.lightData.visibleLights;
			global::UnityEngine.Rendering.CullingResults cullResults = renderingData.cullResults;
			int mainLightIndex = renderingData.lightData.mainLightIndex;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(global::UnityEngine.Rendering.Universal.URPProfileId.AdditionalLightsShadow);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				global::System.Collections.Generic.List<int> shadowSliceToAdditionalLightIndex = m_ShadowSliceToAdditionalLightIndex;
				int count = shadowSliceToAdditionalLightIndex.Count;
				bool flag;
				bool flag2;
				if (count >= 1)
				{
					flag = false;
					flag2 = false;
					global::UnityEngine.Rendering.ShadowDrawingSettings shadowDrawingSettings = default;
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						int num3 = shadowSliceToAdditionalLightIndex[num2];
						float x = m_AdditionalLightIndexToShadowParams[num3].x;
						float epsilon = global::UnityEngine.Mathf.Epsilon;
						float num4 = global::System.Math.Abs(0f - x);
						float num5 = global::System.Math.Abs(x);
						float num6 = 0f;
						float num7 = num5;
						uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
						uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
						float num15;
						if (((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : ((!(num7 > num6)) ? num6 : num7)))))) * 1E-06f > epsilon * 8f)
						{
							float num10 = global::System.Math.Abs(x);
							float num11 = 0f;
							float num12 = num10;
							uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
							uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
							num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : ((!(num12 > num11)) ? num11 : num12)))))) * 1E-06f;
						}
						else
						{
							num15 = epsilon * 8f;
						}
						if (!(num4 < num15))
						{
							float w = m_AdditionalLightIndexToShadowParams[num3].w;
							float num16 = global::System.Math.Abs(-1f - w);
							float num17 = global::System.Math.Abs(w);
							float num18 = 1f;
							float num19 = num17;
							uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
							uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
							float num27;
							if (((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num21)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num20)) : ((!(num19 > num18)) ? num18 : num19)))))) * 1E-06f > epsilon * 8f)
							{
								float num22 = global::System.Math.Abs(w);
								float num23 = 1f;
								float num24 = num22;
								uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
								uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
								num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num26)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num25)) : ((!(num24 > num23)) ? num23 : num24)))))) * 1E-06f;
							}
							else
							{
								num27 = epsilon * 8f;
							}
							if (!(num16 < num27))
							{
								int num28 = m_AdditionalLightIndexToVisibleLightIndex[num3];
								ref global::UnityEngine.Rendering.VisibleLight reference = ref visibleLights.UnsafeElementAt(num28);
								global::UnityEngine.Rendering.Universal.ShadowSliceData[] additionalLightsShadowSlices = m_AdditionalLightsShadowSlices;
								if ((uint)num >= (uint)additionalLightsShadowSlices.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								global::UnityEngine.Rendering.Universal.ShadowSliceData shadowSliceData = additionalLightsShadowSlices[(nint)num];
								global::UnityEngine.Matrix4x4 projectionMatrix = additionalLightsShadowSlices[(nint)num].projectionMatrix;
								int resolution = additionalLightsShadowSlices[(nint)num].resolution;
								int cullingPlaneCount = ((global::UnityEngine.Rendering.ShadowSplitData)additionalLightsShadowSlices[(nint)num].splitData).cullingPlaneCount;
								global::UnityEngine.Rendering.ShadowSplitData splitData = additionalLightsShadowSlices[(nint)num].splitData;
								shadowDrawingSettings = new global::UnityEngine.Rendering.ShadowDrawingSettings(cullResults, num28, global::UnityEngine.Rendering.BatchCullingProjectionType.Perspective);
								shadowDrawingSettings.useRenderingLayerMaskTest = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset.supportsLightLayers;
								shadowDrawingSettings.splitData = splitData;
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
								global::UnityEngine.Rendering.Universal.ShadowUtils.SetupShadowCasterConstantBuffer(commandBuffer, ref reference, global::UnityEngine.Rendering.Universal.ShadowUtils.GetShadowBias(ref reference, num28, ref renderingData.shadowData, projectionMatrix, resolution));
								global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_CASTING_PUNCTUAL_LIGHT_SHADOW", state: true);
								global::UnityEngine.Rendering.Universal.ShadowUtils.RenderShadowSlice(commandBuffer, ref context, ref shadowSliceData, ref shadowDrawingSettings);
								global::UnityEngine.LightShadows shadows = reference.light.shadows;
								flag = flag || shadows == global::UnityEngine.LightShadows.Soft;
								flag2 = true;
							}
						}
						if ((uint)count + -1L == num)
						{
							break;
						}
						shadowSliceToAdditionalLightIndex = m_ShadowSliceToAdditionalLightIndex;
						num2++;
						num++;
					}
				}
				else
				{
					flag2 = false;
					flag = false;
				}
				int num29 = ((mainLightIndex != -1) ? (renderingData.shadowData.supportsMainLightShadows ? (((((global::UnityEngine.Rendering.VisibleLight)(*(global::UnityEngine.Rendering.VisibleLight*)((byte*)unsafeBufferPointerWithoutChecks + mainLightIndex * (uint)sizeof(global::UnityEngine.Rendering.VisibleLight)))).light.shadows == global::UnityEngine.LightShadows.Soft) ? 1 : 0) & 1) : 0) : 0);
				bool stripShadowsOffVariants = renderingData.cameraData.renderer.stripShadowsOffVariants;
				renderingData.shadowData.isKeywordAdditionalLightShadowsEnabled = flag2 || stripShadowsOffVariants;
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_ADDITIONAL_LIGHT_SHADOWS", flag2 || stripShadowsOffVariants);
				bool supportsSoftShadows = renderingData.shadowData.supportsSoftShadows;
				renderingData.shadowData.isKeywordSoftShadowsEnabled = (num29 | (flag ? 1 : 0)) != 0 && supportsSoftShadows;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
				global::UnityEngine.Rendering.Universal.ShadowUtils.SetSoftShadowQualityShaderKeywords(commandBuffer, ref renderingData.shadowData);
				if (flag2)
				{
					SetupAdditionalLightsShadowReceiverConstants(commandBuffer, (num29 | (flag ? 1 : 0)) != 0 && supportsSoftShadows);
				}
			}
		}

		private void SetupAdditionalLightsShadowReceiverConstants(global::UnityEngine.Rendering.CommandBuffer cmd, bool softShadows)
		{
			if (!m_UseStructuredBuffer)
			{
				cmd.SetGlobalVectorArray(AdditionalShadowsConstantBuffer._AdditionalShadowParams, m_AdditionalLightIndexToShadowParams);
				cmd.SetGlobalMatrixArray(AdditionalShadowsConstantBuffer._AdditionalLightsWorldToShadow, m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix);
			}
			else
			{
				global::UnityEngine.ComputeBuffer additionalLightShadowParamsStructuredBuffer = global::UnityEngine.Rendering.Universal.ShaderData.instance.GetAdditionalLightShadowParamsStructuredBuffer(m_AdditionalLightIndexToShadowParams.Length);
				additionalLightShadowParamsStructuredBuffer.SetData(m_AdditionalLightIndexToShadowParams);
				cmd.SetGlobalBuffer(m_AdditionalShadowParams_SSBO, additionalLightShadowParamsStructuredBuffer);
				global::UnityEngine.ComputeBuffer additionalLightShadowSliceMatricesStructuredBuffer = global::UnityEngine.Rendering.Universal.ShaderData.instance.GetAdditionalLightShadowSliceMatricesStructuredBuffer(m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix.Length);
				additionalLightShadowSliceMatricesStructuredBuffer.SetData(m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix);
				cmd.SetGlobalBuffer(m_AdditionalLightsWorldToShadow_SSBO, additionalLightShadowSliceMatricesStructuredBuffer);
			}
			global::UnityEngine.Rendering.Universal.ShadowUtils.GetScaleAndBiasForLinearDistanceFade(m_MaxShadowDistanceSq, m_CascadeBorder, out var scale, out var bias);
			cmd.SetGlobalVector(AdditionalShadowsConstantBuffer._AdditionalShadowFadeParams, new global::UnityEngine.Vector4
			{
				x = scale,
				y = bias
			});
			if (softShadows)
			{
				global::UnityEngine.Rendering.RTHandle additionalLightsShadowmapHandle = m_AdditionalLightsShadowmapHandle;
				int x = additionalLightsShadowmapHandle.referenceSize.x;
				int y = additionalLightsShadowmapHandle.referenceSize.y;
				int additionalShadowOffset = AdditionalShadowsConstantBuffer._AdditionalShadowOffset0;
				float x2 = global::UnityEngine.Vector2.one.x;
				float y2 = global::UnityEngine.Vector2.one.y;
				cmd.SetGlobalVector(additionalShadowOffset, new global::UnityEngine.Vector4
				{
					x = -(x2 / (float)x * 0.5f),
					y = -(y2 / (float)y * 0.5f),
					z = x2 / (float)x * 0.5f,
					w = -(y2 / (float)y * 0.5f)
				});
				cmd.SetGlobalVector(AdditionalShadowsConstantBuffer._AdditionalShadowOffset1, new global::UnityEngine.Vector4
				{
					x = -(x2 / (float)x * 0.5f),
					y = y2 / (float)y * 0.5f,
					z = x2 / (float)x * 0.5f,
					w = y2 / (float)y * 0.5f
				});
				cmd.SetGlobalVector(AdditionalShadowsConstantBuffer._AdditionalShadowmapSize, new global::UnityEngine.Vector4
				{
					x = x2 / (float)x,
					y = y2 / (float)y,
					z = x,
					w = y
				});
			}
		}

		private bool IsValidShadowCastingLight(ref global::UnityEngine.Rendering.Universal.LightData lightData, int i)
		{
			if (lightData.mainLightIndex != i)
			{
				ref global::UnityEngine.Rendering.VisibleLight reference = ref lightData.visibleLights.UnsafeElementAt(i);
				if (reference.lightType == global::UnityEngine.LightType.Directional)
				{
					return false;
				}
				global::UnityEngine.Light light = reference.light;
				if (!(light != null))
				{
					return false;
				}
				global::UnityEngine.LightShadows shadows = light.shadows;
				if (shadows == global::UnityEngine.LightShadows.None)
				{
					return (byte)(shadows & (global::UnityEngine.LightShadows)0xFF) != 0;
				}
				float shadowStrength = light.shadowStrength;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				float num = global::System.Math.Abs(0f - shadowStrength);
				float num2 = global::System.Math.Abs(shadowStrength);
				float num3 = 0f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				float num12;
				if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
				{
					float num7 = global::System.Math.Abs(shadowStrength);
					float num8 = 0f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
				}
				else
				{
					num12 = epsilon * 8f;
				}
				return !(num < num12);
			}
			return false;
		}

		internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph graph, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = default;
			renderGraphBuilder = graph.AddRenderPass<PassData>("Additional Lights Shadowmap", out var passData, profilingSampler);
			PassData passData2;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph graph2 = default;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle shadowmapTexture2;
			try
			{
				passData2 = passData;
				graph2 = graph;
				InitPassData(ref passData2, ref renderingData, ref graph2);
				if (!m_CreateEmptyShadowmap)
				{
					global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle shadowmapTexture = global::UnityEngine.Rendering.Universal.UniversalRenderer.CreateRenderGraphTexture(graph, m_AdditionalLightsShadowmapHandle.rt.descriptor, "Additional Shadowmap", clear: true, (!global::UnityEngine.Rendering.Universal.ShadowUtils.m_ForceShadowPointSampling) ? global::UnityEngine.FilterMode.Bilinear : global::UnityEngine.FilterMode.Point);
					passData2.shadowmapTexture = shadowmapTexture;
					global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle = renderGraphBuilder.UseDepthBuffer(in passData2.shadowmapTexture, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Write);
				}
				renderGraphBuilder.AllowPassCulling(value: false);
				renderGraphBuilder.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					if (!data.emptyShadowmap)
					{
						if (context == null)
						{
							throw new global::System.NullReferenceException();
						}
						data.pass.RenderAdditionalShadowmapAtlas(ref context.renderContext, ref data.renderingData);
					}
				});
			}
			catch (global::System.Exception ex)
			{
				renderGraphBuilder.Dispose();
				if (ex == null)
				{
					shadowmapTexture2 = default;
					goto IL_022f;
				}
				throw;
			}
			shadowmapTexture2 = passData2.shadowmapTexture;
			renderGraphBuilder.Dispose();
			IL_022f:
			renderGraphBuilder2 = graph.AddRenderPass<PassData>("Set Additional Shadow Globals", out var passData3, profilingSampler);
			PassData passData4;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle result;
			try
			{
				passData4 = passData3;
				InitPassData(ref passData4, ref renderingData, ref graph2);
				passData4.shadowmapTexture = shadowmapTexture2;
				if (shadowmapTexture2.IsValid())
				{
					global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle2 = renderGraphBuilder2.UseDepthBuffer(in shadowmapTexture2, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Read);
				}
				renderGraphBuilder2.AllowPassCulling(value: false);
				renderGraphBuilder2.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle3;
					if (data.emptyShadowmap)
					{
						if (context == null)
						{
							throw new global::System.NullReferenceException();
						}
						data.pass.SetEmptyAdditionalShadowmapAtlas(ref context.renderContext, ref data.renderingData);
						textureHandle3 = (data.shadowmapTexture = data.graph.defaultResources.defaultShadowTexture);
					}
					else
					{
						textureHandle3 = data.shadowmapTexture;
					}
					global::UnityEngine.Rendering.CommandBuffer commandBuffer = data.renderingData.commandBuffer;
					int shadowmapID = data.shadowmapID;
					global::UnityEngine.Rendering.RenderTargetIdentifier value = textureHandle3;
					if (commandBuffer == null)
					{
						throw new global::System.NullReferenceException();
					}
					commandBuffer.SetGlobalTexture(shadowmapID, value);
				});
			}
			catch (global::System.Exception ex2)
			{
				renderGraphBuilder2.Dispose();
				if (ex2 == null)
				{
					result = default;
					return result;
				}
				throw;
			}
			result = passData4.shadowmapTexture;
			renderGraphBuilder2.Dispose();
			return result;
		}

		private void InitPassData(ref PassData passData, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, ref global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph graph)
		{
			passData.pass = this;
			passData.graph = graph;
			PassData passData2 = passData;
			passData2.emptyShadowmap = m_CreateEmptyShadowmap;
			passData2.shadowmapID = m_AdditionalLightsShadowmapID;
			passData2.renderingData = renderingData;
		}
	}
}
