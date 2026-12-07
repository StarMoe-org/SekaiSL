using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class ForwardLights
	{
		private static class LightConstantBuffer
		{
			public static int _MainLightPosition;

			public static int _MainLightColor;

			public static int _MainLightOcclusionProbesChannel;

			public static int _MainLightLayerMask;

			public static int _AdditionalLightsCount;

			public static int _AdditionalLightsPosition;

			public static int _AdditionalLightsColor;

			public static int _AdditionalLightsAttenuation;

			public static int _AdditionalLightsSpotDir;

			public static int _AdditionalLightOcclusionProbeChannel;

			public static int _AdditionalLightsLayerMasks;
		}

		internal struct InitParams
		{
			public global::UnityEngine.Rendering.Universal.LightCookieManager lightCookieManager;

			public bool forwardPlus;

			internal static InitParams Create()
			{
				global::UnityEngine.Rendering.Universal.LightCookieManager.Settings settings = global::UnityEngine.Rendering.Universal.LightCookieManager.Settings.Create();
				global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset asset = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
				if ((bool)asset)
				{
					global::UnityEngine.Experimental.Rendering.GraphicsFormat additionalLightsCookieFormat = asset.additionalLightsCookieFormat;
					global::UnityEngine.Vector2Int additionalLightsCookieResolution = asset.additionalLightsCookieResolution;
					settings = new global::UnityEngine.Rendering.Universal.LightCookieManager.Settings
					{
						atlas = 
						{
							resolution = additionalLightsCookieResolution,
							format = additionalLightsCookieFormat,
							useMips = settings.atlas.useMips
						},
						maxAdditionalLights = settings.maxAdditionalLights,
						cubeOctahedralSizeScale = settings.cubeOctahedralSizeScale,
						useStructuredBuffer = settings.useStructuredBuffer
					};
				}
				global::UnityEngine.Rendering.Universal.LightCookieManager.Settings settings2 = settings;
				global::UnityEngine.Rendering.Universal.LightCookieManager lightCookieManager = new global::UnityEngine.Rendering.Universal.LightCookieManager(ref settings2);
				return new InitParams
				{
					lightCookieManager = lightCookieManager
				};
			}
		}

		private int m_AdditionalLightsBufferId;

		private int m_AdditionalLightsIndicesId;

		private const string k_SetupLightConstants = "Setup Light Constants";

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Setup Light Constants");

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerFPSetup = new global::UnityEngine.Rendering.ProfilingSampler("Forward+ Setup");

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerFPComplete = new global::UnityEngine.Rendering.ProfilingSampler("Forward+ Complete");

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerFPUpload = new global::UnityEngine.Rendering.ProfilingSampler("Forward+ Upload");

		private global::UnityEngine.Rendering.Universal.MixedLightingSetup m_MixedLightingSetup;

		private global::UnityEngine.Vector4[] m_AdditionalLightPositions;

		private global::UnityEngine.Vector4[] m_AdditionalLightColors;

		private global::UnityEngine.Vector4[] m_AdditionalLightAttenuations;

		private global::UnityEngine.Vector4[] m_AdditionalLightSpotDirections;

		private global::UnityEngine.Vector4[] m_AdditionalLightOcclusionProbeChannels;

		private float[] m_AdditionalLightsLayerMasks;

		private bool m_UseStructuredBuffer;

		private bool m_UseForwardPlus;

		private int m_DirectionalLightCount;

		private int m_ActualTileWidth;

		private global::Unity.Mathematics.int2 m_TileResolution;

		private global::Unity.Jobs.JobHandle m_CullingHandle;

		private global::Unity.Collections.NativeArray<uint> m_ZBins;

		private global::UnityEngine.GraphicsBuffer m_ZBinsBuffer;

		private global::Unity.Collections.NativeArray<uint> m_TileMasks;

		private global::UnityEngine.GraphicsBuffer m_TileMasksBuffer;

		private global::UnityEngine.Rendering.Universal.LightCookieManager m_LightCookieManager;

		private global::UnityEngine.Rendering.Universal.ReflectionProbeManager m_ReflectionProbeManager;

		private int m_WordsPerTile;

		private float m_ZBinScale;

		private float m_ZBinOffset;

		private int m_LightCount;

		private int m_BinCount;

		internal global::UnityEngine.Rendering.Universal.ReflectionProbeManager reflectionProbeManager => m_ReflectionProbeManager;

		public ForwardLights()
			: this(InitParams.Create())
		{
		}

		internal ForwardLights(InitParams initParams)
		{
			m_UseStructuredBuffer = global::UnityEngine.Rendering.Universal.RenderingUtils.useStructuredBuffer;
			m_UseForwardPlus = initParams.forwardPlus;
			LightConstantBuffer._MainLightPosition = global::UnityEngine.Shader.PropertyToID("_MainLightPosition");
			LightConstantBuffer._MainLightColor = global::UnityEngine.Shader.PropertyToID("_MainLightColor");
			LightConstantBuffer._MainLightOcclusionProbesChannel = global::UnityEngine.Shader.PropertyToID("_MainLightOcclusionProbes");
			LightConstantBuffer._MainLightLayerMask = global::UnityEngine.Shader.PropertyToID("_MainLightLayerMask");
			LightConstantBuffer._AdditionalLightsCount = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsCount");
			if (m_UseStructuredBuffer)
			{
				m_AdditionalLightsBufferId = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsBuffer");
				m_AdditionalLightsIndicesId = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsIndices");
			}
			else
			{
				LightConstantBuffer._AdditionalLightsPosition = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsPosition");
				LightConstantBuffer._AdditionalLightsColor = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsColor");
				LightConstantBuffer._AdditionalLightsAttenuation = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsAttenuation");
				LightConstantBuffer._AdditionalLightsSpotDir = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsSpotDir");
				LightConstantBuffer._AdditionalLightOcclusionProbeChannel = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsOcclusionProbes");
				LightConstantBuffer._AdditionalLightsLayerMasks = global::UnityEngine.Shader.PropertyToID("_AdditionalLightsLayerMasks");
				int maxVisibleAdditionalLights = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleAdditionalLights;
				m_AdditionalLightPositions = new global::UnityEngine.Vector4[maxVisibleAdditionalLights];
				m_AdditionalLightColors = new global::UnityEngine.Vector4[maxVisibleAdditionalLights];
				m_AdditionalLightAttenuations = new global::UnityEngine.Vector4[maxVisibleAdditionalLights];
				m_AdditionalLightSpotDirections = new global::UnityEngine.Vector4[maxVisibleAdditionalLights];
				m_AdditionalLightOcclusionProbeChannels = new global::UnityEngine.Vector4[maxVisibleAdditionalLights];
				m_AdditionalLightsLayerMasks = new float[maxVisibleAdditionalLights];
			}
			if (m_UseForwardPlus)
			{
				CreateForwardPlusBuffers();
				m_ReflectionProbeManager = global::UnityEngine.Rendering.Universal.ReflectionProbeManager.Create();
			}
			m_LightCookieManager = initParams.lightCookieManager;
		}

		private void CreateForwardPlusBuffers()
		{
			int maxZBinWords = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxZBinWords;
			global::Unity.Collections.NativeArray<uint> nativeArray = default;
			m_ZBins = new global::Unity.Collections.NativeArray<uint>(maxZBinWords, global::Unity.Collections.Allocator.Persistent);
			int maxZBinWords2 = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxZBinWords;
			m_ZBinsBuffer = new global::UnityEngine.GraphicsBuffer(global::UnityEngine.GraphicsBuffer.Target.Constant, (int)((uint)((maxZBinWords2 >= 0) ? maxZBinWords2 : (maxZBinWords2 + 3)) >> 2 << 2) >> 2, 16);
			m_ZBinsBuffer.name = "URP Z-Bin Buffer";
			int maxTileWords = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxTileWords;
			global::Unity.Collections.NativeArray<uint> nativeArray2 = default;
			m_TileMasks = new global::Unity.Collections.NativeArray<uint>(maxTileWords, global::Unity.Collections.Allocator.Persistent);
			int maxTileWords2 = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxTileWords;
			m_TileMasksBuffer = new global::UnityEngine.GraphicsBuffer(global::UnityEngine.GraphicsBuffer.Target.Constant, (int)((uint)((maxTileWords2 >= 0) ? maxTileWords2 : (maxTileWords2 + 3)) >> 2 << 2) >> 2, 16);
			m_TileMasksBuffer.name = "URP Tile Buffer";
		}

		private static int AlignByteCount(int count, int align)
		{
			int num = count + align + -1;
			int num2 = align;
			int num3 = num;
			return num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			} * align;
		}

		internal unsafe void PreSetup(ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (!m_UseForwardPlus)
			{
				return;
			}
			global::UnityEngine.Rendering.ProfilingSampler profilingSamplerFPSetup = m_ProfilingSamplerFPSetup;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(null, profilingSamplerFPSetup))
			{
				if (m_CullingHandle.IsCompleted)
				{
					if (((global::Unity.Collections.NativeArray<uint>)m_TileMasks).Length == global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxTileWords)
					{
						global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.MemClear(m_ZBins.GetUnsafePtr(), (((long)((ulong)(uint)(((global::Unity.Collections.NativeArray<uint>)m_ZBins).Length & 0x3FFFFFFF) << 34) >> 34) & 0x3FFFFFFFFFFFFFFFL) << 2);
						global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.MemClear(m_TileMasks.GetUnsafePtr(), (((long)((ulong)(uint)(((global::Unity.Collections.NativeArray<uint>)m_TileMasks).Length & 0x3FFFFFFF) << 34) >> 34) & 0x3FFFFFFFFFFFFFFFL) << 2);
					}
					else
					{
						m_ZBins.Dispose();
						m_ZBinsBuffer.Dispose();
						m_TileMasks.Dispose();
						m_TileMasksBuffer.Dispose();
						CreateForwardPlusBuffers();
					}
					global::UnityEngine.Experimental.Rendering.XRPass xr = ((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr;
					global::UnityEngine.Camera camera = renderingData.cameraData.camera;
					int pixelWidth = renderingData.cameraData.pixelWidth;
					int pixelHeight = renderingData.cameraData.pixelHeight;
					int num = ((!xr.enabled) ? 1 : ((!((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.singlePassEnabled) ? 1 : 2));
					int num2 = (m_LightCount = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)renderingData.lightData.visibleLights).Length);
					int num4;
					if (num2 >= 1)
					{
						long num3 = 0L;
						num4 = 0;
						while (true)
						{
							if (((global::UnityEngine.Rendering.VisibleLight)(*(global::UnityEngine.Rendering.VisibleLight*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderingData.lightData.visibleLights) + num3 * (uint)sizeof(global::UnityEngine.Rendering.VisibleLight)))).lightType == global::UnityEngine.LightType.Directional)
							{
								num2 = m_LightCount;
								if (num3 + 1L < num2)
								{
									num3++;
									num4++;
									continue;
								}
								num4++;
								break;
							}
							num2 = m_LightCount;
							break;
						}
					}
					else
					{
						num4 = 0;
					}
					m_LightCount = num2 - num4;
					m_DirectionalLightCount = num4;
					if (num4 != 0 && renderingData.lightData.mainLightIndex != -1)
					{
						m_DirectionalLightCount = num4 + -1;
					}
					global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> subArray = renderingData.lightData.visibleLights.GetSubArray(num4, num2 - num4);
					global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleReflectionProbe> visibleReflectionProbes = renderingData.cullResults.visibleReflectionProbes;
					int maxVisibleReflectionProbes = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleReflectionProbes;
					m_WordsPerTile = (int)((uint)((((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length + 31 >= 0) ? (((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length + 31) : (((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length + 62)) >> 5 << 5) >> 5;
					m_ActualTileWidth = 4;
					int num5 = (int)((uint)((((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length + 31 >= 0) ? (((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length + 31) : (((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length + 62)) >> 5 << 5) >> 5;
					long num6 = 4L;
					while (true)
					{
						int num7 = (int)(num6 & 0x7FFFFFFFL) << 1;
						int num8 = num7 + -1;
						int num9 = num8 + pixelWidth;
						num8 += pixelHeight;
						m_ActualTileWidth = num7;
						global::Unity.Mathematics.int2 tileResolution = default;
						int num10 = num9;
						int num11 = num7;
						int num12 = num10;
						tileResolution.x = num11 switch
						{
							0 => 0, 
							-1 => -num12, 
							_ => num12 / num11, 
						};
						int num13 = num8;
						int num14 = num7;
						int num15 = num13;
						tileResolution.y = num14 switch
						{
							0 => 0, 
							-1 => -num15, 
							_ => num15 / num14, 
						};
						m_TileResolution = tileResolution;
						int maxTileWords = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxTileWords;
						int num16 = num9;
						int num17 = num7;
						int num18 = num16;
						int num19 = num17 switch
						{
							0 => 0, 
							-1 => -num18, 
							_ => num18 / num17, 
						} * num;
						int num20 = num8;
						int num21 = num7;
						int num22 = num20;
						if (num19 * num21 switch
						{
							0 => 0, 
							-1 => -num22, 
							_ => num22 / num21, 
						} * num5 <= maxTileWords)
						{
							break;
						}
						int actualTileWidth = m_ActualTileWidth;
						num5 = m_WordsPerTile;
						num6 = (uint)actualTileWidth;
					}
					float num26;
					float num27;
					if (camera.orthographic)
					{
						int maxZBinWords = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxZBinWords;
						float farClipPlane = camera.farClipPlane;
						float nearClipPlane = camera.nearClipPlane;
						int wordsPerTile = m_WordsPerTile;
						int num23 = maxZBinWords;
						int num24 = num;
						int num25 = num23;
						m_ZBinScale = (float)(num24 switch
						{
							0 => 0, 
							-1 => -num25, 
							_ => num25 / num24, 
						}) / ((farClipPlane - nearClipPlane) * (float)(wordsPerTile + 2));
						float nearClipPlane2 = camera.nearClipPlane;
						m_ZBinOffset = m_ZBinScale * -nearClipPlane2;
						num26 = camera.farClipPlane;
						num27 = m_ZBinScale;
					}
					else
					{
						int maxZBinWords2 = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxZBinWords;
						double num28 = global::System.Math.Log(camera.farClipPlane, 2.0);
						double num29 = global::System.Math.Log(camera.nearClipPlane, 2.0);
						int wordsPerTile2 = m_WordsPerTile;
						int num30 = maxZBinWords2;
						int num31 = num;
						int num32 = num30;
						m_ZBinScale = (float)(num31 switch
						{
							0 => 0, 
							-1 => -num32, 
							_ => num32 / num31, 
						}) / (((float)num28 - (float)num29) * (float)(wordsPerTile2 + 2));
						double num33 = global::System.Math.Log(camera.nearClipPlane, 2.0);
						m_ZBinOffset = m_ZBinScale * -(float)num33;
						double num34 = global::System.Math.Log(camera.farClipPlane, 2.0);
						num26 = m_ZBinScale;
						num27 = (float)num34;
					}
					float zBinOffset = m_ZBinOffset;
					int binCount;
					if (num26 * num27 + zBinOffset == float.PositiveInfinity)
					{
						binCount = int.MinValue;
					}
					else
					{
						float num35 = num26 * num27 + zBinOffset;
						binCount = ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0);
					}
					m_BinCount = binCount;
					global::Unity.Mathematics.float4x4 item = renderingData.cameraData.GetViewMatrix();
					global::Unity.Mathematics.float4x4 item2 = renderingData.cameraData.GetViewMatrix(((uint)num > 1u) ? 1 : (num + -1));
					global::UnityEngine.Rendering.Universal.Fixed2<global::Unity.Mathematics.float4x4> @fixed = default;
					@fixed = new global::UnityEngine.Rendering.Universal.Fixed2<global::Unity.Mathematics.float4x4>(item, item2);
					global::Unity.Mathematics.float4x4 item3 = renderingData.cameraData.GetProjectionMatrix();
					global::Unity.Mathematics.float4x4 item4 = renderingData.cameraData.GetProjectionMatrix(((uint)num > 1u) ? 1 : (num + -1));
					global::UnityEngine.Rendering.Universal.Fixed2<global::Unity.Mathematics.float4x4> fixed2 = default;
					fixed2 = new global::UnityEngine.Rendering.Universal.Fixed2<global::Unity.Mathematics.float4x4>(item3, item4);
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> minMaxZs = default;
					minMaxZs = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>((((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length) * num, global::Unity.Collections.Allocator.TempJob);
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> subArray2 = minMaxZs.GetSubArray(0, m_LightCount * num);
					global::Unity.Jobs.JobHandle dependency = global::Unity.Jobs.IJobForExtensions.ScheduleParallel(jobData: new global::UnityEngine.Rendering.Universal.LightMinMaxZJob
					{
						worldToViews = @fixed,
						lights = subArray,
						minMaxZs = subArray2
					}, arrayLength: m_LightCount * num, innerloopBatchCount: 32, dependency: default);
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> subArray3 = minMaxZs.GetSubArray(m_LightCount * num, ((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) * num);
					global::Unity.Jobs.JobHandle dependency2 = new global::UnityEngine.Rendering.Universal.ReflectionProbeMinMaxZJob
					{
						worldToViews = @fixed,
						reflectionProbes = visibleReflectionProbes,
						minMaxZs = subArray3
					}.ScheduleParallel(((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) * num, 32, dependency);
					int binCount2 = m_BinCount;
					global::Unity.Collections.NativeArray<uint> zBins = m_ZBins;
					float zBinScale = m_ZBinScale;
					float zBinOffset2 = m_ZBinOffset;
					int wordsPerTile3 = m_WordsPerTile;
					int lightCount = m_LightCount;
					bool orthographic = camera.orthographic;
					global::Unity.Jobs.JobHandle inputDeps = new global::UnityEngine.Rendering.Universal.ZBinningJob
					{
						bins = zBins,
						minMaxZs = minMaxZs,
						zBinScale = zBinScale,
						zBinOffset = zBinOffset2,
						binCount = binCount2,
						wordsPerTile = wordsPerTile3,
						lightCount = lightCount,
						reflectionProbeCount = ((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length),
						batchCount = (int)((uint)((binCount2 + 127 >= 0) ? (binCount2 + 127) : (binCount2 + 254)) >> 7 << 7) >> 7,
						viewCount = num,
						isOrthographic = orthographic
					}.ScheduleParallel(((int)((uint)((binCount2 + 127 >= 0) ? (binCount2 + 127) : (binCount2 + 254)) >> 7 << 7) >> 7) * num, 1, dependency2);
					dependency2.Complete();
					float num36 = fixed2[0][1][1];
					float num37 = fixed2[1][1][1];
					global::UnityEngine.Rendering.Universal.Fixed2<float> fixed3 = default;
					fixed3 = new global::UnityEngine.Rendering.Universal.Fixed2<float>(1f / num36, 1f / num37);
					int y = m_TileResolution.y;
					int num38 = ((y & 0x3FFFFFFF) << 2) + 258;
					int num39 = ((y & 0x3FFFFFFF) << 2) + 131;
					global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.InclusiveRange> tileRanges = default;
					tileRanges = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.InclusiveRange>((((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length) * num * ((int)((((int)((uint)((num39 >= 0) ? num39 : num38) >> 7 << 7) >= 0) ? ((uint)((num39 >= 0) ? num39 : num38) >> 7 << 7) : (3 | ((uint)((num39 >= 0) ? num39 : num38) >> 7 << 7))) >> 2 << 2) >> 2), global::Unity.Collections.Allocator.TempJob);
					float w;
					float z2;
					float y3;
					float x2;
					if (renderingData.cameraData.xrRendering && ((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.viewCount > 0)
					{
						global::UnityEngine.Vector4 vector = ((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.ApplyXRViewCenterOffset(default(global::Unity.Mathematics.float2));
						global::Unity.Mathematics.float4 float5 = new global::UnityEngine.Vector4
						{
							x = vector.x + vector.x,
							y = vector.y + vector.y,
							z = vector.z + vector.z,
							w = vector.w + vector.w
						};
						float x = float5.x;
						float y2 = float5.y;
						float z = float5.z;
						w = float5.w;
						z2 = z;
						y3 = y2;
						x2 = x;
					}
					else
					{
						x2 = global::Unity.Mathematics.float4.zero.x;
						y3 = global::Unity.Mathematics.float4.zero.y;
						z2 = global::Unity.Mathematics.float4.zero.z;
						w = global::Unity.Mathematics.float4.zero.w;
					}
					int num40 = (y & 0x3FFFFFFF) << 2;
					int actualTileWidth2 = m_ActualTileWidth;
					float num41 = fixed3[0];
					float aspectRatio = renderingData.cameraData.aspectRatio;
					float num42 = fixed3[1];
					float aspectRatio2 = renderingData.cameraData.aspectRatio;
					global::UnityEngine.Rendering.Universal.Fixed2<global::Unity.Mathematics.float2> viewPlaneHalfSizes = default;
					viewPlaneHalfSizes = new global::UnityEngine.Rendering.Universal.Fixed2<global::Unity.Mathematics.float2>(new global::Unity.Mathematics.float2
					{
						x = num41 * aspectRatio,
						y = num41
					}, new global::Unity.Mathematics.float2
					{
						x = num42 * aspectRatio2,
						y = num42
					});
					float num43 = fixed3[0];
					float aspectRatio3 = renderingData.cameraData.aspectRatio;
					float num44 = fixed3[1];
					float aspectRatio4 = renderingData.cameraData.aspectRatio;
					global::UnityEngine.Rendering.Universal.Fixed2<global::Unity.Mathematics.float2> viewPlaneHalfSizeInvs = default;
					viewPlaneHalfSizeInvs = new global::UnityEngine.Rendering.Universal.Fixed2<global::Unity.Mathematics.float2>(new global::Unity.Mathematics.float2
					{
						x = 1f / (num43 * aspectRatio3),
						y = 1f / num43
					}, new global::Unity.Mathematics.float2
					{
						x = 1f / (num44 * aspectRatio4),
						y = 1f / num44
					});
					global::Unity.Mathematics.int2 tileResolution2 = m_TileResolution;
					float nearClipPlane3 = camera.nearClipPlane;
					bool orthographic2 = camera.orthographic;
					int num45 = num40 + 131;
					num40 += 258;
					global::Unity.Jobs.JobHandle dependency3 = new global::UnityEngine.Rendering.Universal.TilingJob
					{
						lights = subArray,
						reflectionProbes = visibleReflectionProbes,
						tileRanges = tileRanges,
						itemsPerTile = ((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length,
						rangesPerItem = (int)((((int)((uint)((num45 >= 0) ? num45 : num40) >> 7 << 7) >= 0) ? ((uint)((num45 >= 0) ? num45 : num40) >> 7 << 7) : (3 | ((uint)((num45 >= 0) ? num45 : num40) >> 7 << 7))) >> 2 << 2) >> 2,
						worldToViews = @fixed,
						centerOffset = 
						{
							x = x2,
							y = y3,
							z = z2,
							w = w
						},
						tileScale = 
						{
							x = (float)pixelWidth / (float)actualTileWidth2,
							y = (float)pixelHeight / (float)actualTileWidth2
						},
						tileScaleInv = 
						{
							x = (float)actualTileWidth2 / (float)pixelWidth,
							y = (float)actualTileWidth2 / (float)pixelHeight
						},
						viewPlaneHalfSizes = viewPlaneHalfSizes,
						viewPlaneHalfSizeInvs = viewPlaneHalfSizeInvs,
						tileCount = tileResolution2,
						near = nearClipPlane3,
						isOrthographic = orthographic2
					}.ScheduleParallel((((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length) * num, 1, dependency2);
					global::Unity.Collections.NativeArray<uint> tileMasks = m_TileMasks;
					int y4 = m_TileResolution.y;
					int wordsPerTile4 = m_WordsPerTile;
					global::Unity.Mathematics.int2 tileResolution3 = m_TileResolution;
					m_CullingHandle = global::Unity.Jobs.JobHandle.CombineDependencies(minMaxZs.Dispose(inputDeps), tileRanges.Dispose(new global::UnityEngine.Rendering.Universal.TileRangeExpansionJob
					{
						tileRanges = tileRanges,
						tileMasks = tileMasks,
						rangesPerItem = (int)((((int)((uint)((num45 >= 0) ? num45 : num40) >> 7 << 7) >= 0) ? ((uint)((num45 >= 0) ? num45 : num40) >> 7 << 7) : (3 | ((uint)((num45 >= 0) ? num45 : num40) >> 7 << 7))) >> 2 << 2) >> 2,
						itemsPerTile = ((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) + subArray.Length,
						wordsPerTile = wordsPerTile4,
						tileResolution = tileResolution3
					}.ScheduleParallel(y4 * num, 1, dependency3)));
					global::Unity.Jobs.JobHandle.ScheduleBatchedJobs();
					return;
				}
				throw new global::System.InvalidOperationException("Forward+ jobs have not completed yet.");
			}
		}

		public void Setup(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			int additionalLightsCount = renderingData.lightData.additionalLightsCount;
			bool shadeAdditionalLightsPerVertex = renderingData.lightData.shadeAdditionalLightsPerVertex;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler profilingSampler = m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(null, profilingSampler))
			{
				if (m_UseForwardPlus)
				{
					m_ReflectionProbeManager.UpdateGpuData(commandBuffer, ref renderingData);
					global::UnityEngine.Rendering.ProfilingSampler profilingSamplerFPComplete = m_ProfilingSamplerFPComplete;
					global::UnityEngine.Rendering.ProfilingScope profilingScope2 = default;
					using (new global::UnityEngine.Rendering.ProfilingScope(null, profilingSamplerFPComplete))
					{
						m_CullingHandle.Complete();
					}
					global::UnityEngine.Rendering.ProfilingSampler profilingSamplerFPUpload = m_ProfilingSamplerFPUpload;
					global::UnityEngine.Rendering.ProfilingScope profilingScope3 = default;
					profilingScope3 = new global::UnityEngine.Rendering.ProfilingScope(null, profilingSamplerFPUpload);
					global::UnityEngine.GraphicsBuffer zBinsBuffer = m_ZBinsBuffer;
					try
					{
						zBinsBuffer.SetData(m_ZBins.Reinterpret<global::Unity.Mathematics.float4>(0));
						m_TileMasksBuffer.SetData(m_TileMasks.Reinterpret<global::Unity.Mathematics.float4>(0));
						commandBuffer.SetGlobalConstantBuffer(m_ZBinsBuffer, "URP_ZBinBuffer", 0, (global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxZBinWords & 0x3FFFFFFF) << 2);
						commandBuffer.SetGlobalConstantBuffer(m_TileMasksBuffer, "urp_TileBuffer", 0, (global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxTileWords & 0x3FFFFFFF) << 2);
					}
					finally
					{
						profilingScope3.Dispose();
					}
					int lightCount = m_LightCount;
					int directionalLightCount = m_DirectionalLightCount;
					float zBinScale = m_ZBinScale;
					float zBinOffset = m_ZBinOffset;
					commandBuffer.SetGlobalVector("_FPParams0", new global::Unity.Mathematics.float4
					{
						x = zBinScale,
						y = zBinOffset,
						z = lightCount,
						w = directionalLightCount
					});
					int actualTileWidth = m_ActualTileWidth;
					float width = ((global::UnityEngine.Rect)renderingData.cameraData.pixelRect).width;
					float height = ((global::UnityEngine.Rect)renderingData.cameraData.pixelRect).height;
					global::Unity.Mathematics.float2 float5 = new global::UnityEngine.Vector2
					{
						x = width / (float)actualTileWidth,
						y = height / (float)actualTileWidth
					};
					int x = m_TileResolution.x;
					int wordsPerTile = m_WordsPerTile;
					commandBuffer.SetGlobalVector("_FPParams1", new global::Unity.Mathematics.float4
					{
						x = float5.x,
						y = float5.y,
						z = x,
						w = wordsPerTile
					});
					int x2 = m_TileResolution.x;
					int y = m_TileResolution.y;
					int binCount = m_BinCount;
					commandBuffer.SetGlobalVector("_FPParams2", new global::Unity.Mathematics.float4
					{
						x = binCount,
						y = y * x2
					});
				}
				m_MixedLightingSetup = global::UnityEngine.Rendering.Universal.MixedLightingSetup.None;
				SetupMainLightConstants(commandBuffer, ref renderingData.lightData);
				SetupAdditionalLightConstants(commandBuffer, ref renderingData);
				int num = ((!renderingData.cameraData.renderer.stripAdditionalLightOffVariants) ? (((additionalLightsCount > 0) ? 1 : 0) & 1) : (renderingData.lightData.supportsAdditionalLights ? 1 : (((additionalLightsCount > 0) ? 1 : 0) & 1)));
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_ADDITIONAL_LIGHTS_VERTEX", (num & (shadeAdditionalLightsPerVertex ? 1 : 0)) != 0 && ((m_UseForwardPlus ? 1 : 0) ^ 1) != 0);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_ADDITIONAL_LIGHTS", !shadeAdditionalLightsPerVertex && num != 0 && ((m_UseForwardPlus ? 1 : 0) ^ 1) != 0);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_FORWARD_PLUS", m_UseForwardPlus);
				sbyte b;
				bool state;
				bool flag2;
				if (renderingData.lightData.supportsMixedLighting)
				{
					global::UnityEngine.Rendering.Universal.MixedLightingSetup mixedLightingSetup = m_MixedLightingSetup;
					if (mixedLightingSetup == global::UnityEngine.Rendering.Universal.MixedLightingSetup.ShadowMask)
					{
						global::UnityEngine.ShadowmaskMode shadowmaskMode = global::UnityEngine.QualitySettings.shadowmaskMode;
						if (renderingData.lightData.supportsMixedLighting)
						{
							b = (sbyte)(byte)(((shadowmaskMode == global::UnityEngine.ShadowmaskMode.Shadowmask) ? 1 : 0) & 1);
							bool flag = m_MixedLightingSetup == global::UnityEngine.Rendering.Universal.MixedLightingSetup.Subtractive;
							state = mixedLightingSetup == global::UnityEngine.Rendering.Universal.MixedLightingSetup.ShadowMask;
							flag2 = flag;
						}
						else
						{
							byte b2 = (byte)(((shadowmaskMode == global::UnityEngine.ShadowmaskMode.Shadowmask) ? 1u : 0u) & 1u);
							state = true;
							b = (sbyte)b2;
							flag2 = false;
						}
					}
					else
					{
						b = 0;
						bool flag3 = m_MixedLightingSetup == global::UnityEngine.Rendering.Universal.MixedLightingSetup.Subtractive;
						state = mixedLightingSetup == global::UnityEngine.Rendering.Universal.MixedLightingSetup.ShadowMask;
						flag2 = flag3;
					}
				}
				else
				{
					flag2 = false;
					b = 0;
					state = false;
				}
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "LIGHTMAP_SHADOW_MIXING", (byte)(sbyte)((flag2 ? 1u : 0u) | (uint)(byte)b) != 0);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "SHADOWS_SHADOWMASK", state);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MIXED_LIGHTING_SUBTRACTIVE", flag2);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_REFLECTION_PROBE_BLENDING", renderingData.lightData.reflectionProbeBlending);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_REFLECTION_PROBE_BOX_PROJECTION", renderingData.lightData.reflectionProbeBoxProjection);
				global::UnityEngine.Rendering.Universal.ShEvalMode shEvalMode = ShAutoDetect(global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset.shEvalMode);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "EVALUATE_SH_MIXED", shEvalMode == global::UnityEngine.Rendering.Universal.ShEvalMode.Mixed);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "EVALUATE_SH_VERTEX", shEvalMode == global::UnityEngine.Rendering.Universal.ShEvalMode.PerVertex);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_LIGHT_LAYERS", renderingData.lightData.supportsLightLayers && !global::UnityEngine.Rendering.CoreUtils.IsSceneLightingDisabled(renderingData.cameraData.camera));
				global::UnityEngine.Rendering.Universal.LightCookieManager lightCookieManager = m_LightCookieManager;
				if (lightCookieManager != null)
				{
					lightCookieManager.Setup(context, commandBuffer, ref renderingData.lightData);
				}
				else
				{
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_LIGHT_COOKIES", state: false);
				}
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			static global::UnityEngine.Rendering.Universal.ShEvalMode ShAutoDetect(global::UnityEngine.Rendering.Universal.ShEvalMode mode)
			{
				if (mode != global::UnityEngine.Rendering.Universal.ShEvalMode.Auto)
				{
					return mode;
				}
				return global::UnityEngine.Rendering.Universal.PlatformAutoDetect.isXRMobile ? global::UnityEngine.Rendering.Universal.ShEvalMode.PerVertex : global::UnityEngine.Rendering.Universal.ShEvalMode.PerPixel;
			}
		}

		internal void Cleanup()
		{
			if (m_UseForwardPlus)
			{
				m_CullingHandle.Complete();
				m_ZBins.Dispose();
				m_TileMasks.Dispose();
				m_ZBinsBuffer.Dispose();
				m_ZBinsBuffer = null;
				m_TileMasksBuffer.Dispose();
				m_TileMasksBuffer = null;
				m_ReflectionProbeManager.Dispose();
			}
		}

		private void InitializeLightConstants(global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> lights, int lightIndex, out global::UnityEngine.Vector4 lightPos, out global::UnityEngine.Vector4 lightColor, out global::UnityEngine.Vector4 lightAttenuation, out global::UnityEngine.Vector4 lightSpotDir, out global::UnityEngine.Vector4 lightOcclusionProbeChannel, out uint lightLayerMask, out bool isSubtractive)
		{
			global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.InitializeLightConstants_Common(lights, lightIndex, out lightPos, out lightColor, out lightAttenuation, out lightSpotDir, out lightOcclusionProbeChannel);
			lightLayerMask = 0u;
			isSubtractive = false;
			if ((uint)lightIndex >> 31 << 31 != 0)
			{
				return;
			}
			ref global::UnityEngine.Rendering.VisibleLight reference = ref lights.UnsafeElementAtMutable(lightIndex);
			global::UnityEngine.Light light = reference.light;
			global::UnityEngine.LightBakingOutput bakingOutput = light.bakingOutput;
			isSubtractive = bakingOutput.isBaked && bakingOutput.lightmapBakeType == global::UnityEngine.LightmapBakeType.Mixed && bakingOutput.mixedLightingMode == global::UnityEngine.MixedLightingMode.Subtractive;
			if (light == null)
			{
				return;
			}
			if (bakingOutput.lightmapBakeType == global::UnityEngine.LightmapBakeType.Mixed && reference.light.shadows != global::UnityEngine.LightShadows.None && m_MixedLightingSetup == global::UnityEngine.Rendering.Universal.MixedLightingSetup.None)
			{
				if (bakingOutput.mixedLightingMode != global::UnityEngine.MixedLightingMode.Shadowmask)
				{
					if (bakingOutput.mixedLightingMode == global::UnityEngine.MixedLightingMode.Subtractive)
					{
						m_MixedLightingSetup = global::UnityEngine.Rendering.Universal.MixedLightingSetup.Subtractive;
					}
				}
				else
				{
					m_MixedLightingSetup = global::UnityEngine.Rendering.Universal.MixedLightingSetup.ShadowMask;
				}
			}
			lightLayerMask = global::UnityEngine.Rendering.Universal.RenderingLayerUtils.ToValidRenderingLayers(light.GetUniversalAdditionalLightData().renderingLayers);
		}

		private void SetupShaderLightConstants(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			m_MixedLightingSetup = global::UnityEngine.Rendering.Universal.MixedLightingSetup.None;
			SetupMainLightConstants(cmd, ref renderingData.lightData);
			SetupAdditionalLightConstants(cmd, ref renderingData);
		}

		private void SetupMainLightConstants(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.LightData lightData)
		{
			InitializeLightConstants(lightData.visibleLights, lightData.mainLightIndex, out var lightPos, out var lightColor, out var _, out var _, out var lightOcclusionProbeChannel, out var lightLayerMask, out var isSubtractive);
			cmd.SetGlobalVector(LightConstantBuffer._MainLightPosition, lightPos);
			cmd.SetGlobalVector(LightConstantBuffer._MainLightColor, new global::UnityEngine.Vector4
			{
				x = lightColor.x,
				y = lightColor.y,
				z = lightColor.z,
				w = (isSubtractive ? 0f : 1f)
			});
			cmd.SetGlobalVector(LightConstantBuffer._MainLightOcclusionProbesChannel, lightOcclusionProbeChannel);
			cmd.SetGlobalInt(LightConstantBuffer._MainLightLayerMask, (int)lightLayerMask);
		}

		private unsafe void SetupAdditionalLightConstants(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CullingResults cullResults = renderingData.cullResults;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights = renderingData.lightData.visibleLights;
			int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)renderingData.lightData.visibleLights).Length;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights2 = renderingData.lightData.visibleLights;
			int maxVisibleAdditionalLights = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleAdditionalLights;
			int num = SetupPerObjectLightIndices(cullResults, ref renderingData.lightData);
			int additionalLightsCount;
			float x;
			float y;
			float z;
			float w;
			if (num >= 1)
			{
				if (m_UseStructuredBuffer)
				{
					global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.ShaderInput.LightData> nativeArray = default;
					nativeArray = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.ShaderInput.LightData>(num, global::Unity.Collections.Allocator.Temp);
					if (maxVisibleAdditionalLights >= 1 && length >= 1)
					{
						int num2 = 0;
						int num3 = 0;
						while (true)
						{
							if (num2 != renderingData.lightData.mainLightIndex)
							{
								InitializeLightConstants(visibleLights, num2, out var lightPos, out var lightColor, out var lightAttenuation, out var lightSpotDir, out var lightOcclusionProbeChannel, out var lightLayerMask, out var _);
								*(global::UnityEngine.Rendering.Universal.ShaderInput.LightData*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num3 * (uint)sizeof(global::UnityEngine.Rendering.Universal.ShaderInput.LightData)) = new global::UnityEngine.Rendering.Universal.ShaderInput.LightData
								{
									position = lightPos,
									color = lightColor,
									attenuation = lightAttenuation,
									spotDirection = lightSpotDir,
									occlusionProbeChannels = lightOcclusionProbeChannel,
									layerMask = lightLayerMask
								};
								num3++;
							}
							if (num3 >= maxVisibleAdditionalLights || num2 + 1 >= length)
							{
								break;
							}
							num2++;
						}
					}
					global::UnityEngine.ComputeBuffer lightDataBuffer = global::UnityEngine.Rendering.Universal.ShaderData.instance.GetLightDataBuffer(num);
					lightDataBuffer.SetData(nativeArray);
					int lightAndReflectionProbeIndexCount = cullResults.lightAndReflectionProbeIndexCount;
					global::UnityEngine.ComputeBuffer lightIndicesBuffer = global::UnityEngine.Rendering.Universal.ShaderData.instance.GetLightIndicesBuffer(lightAndReflectionProbeIndexCount);
					cmd.SetGlobalBuffer(m_AdditionalLightsBufferId, lightDataBuffer);
					cmd.SetGlobalBuffer(m_AdditionalLightsIndicesId, lightIndicesBuffer);
					nativeArray.Dispose();
				}
				else
				{
					if (maxVisibleAdditionalLights >= 1 && length >= 1)
					{
						int num4 = 0;
						int num5 = 0;
						long num6 = 0L;
						while (true)
						{
							if (num4 != renderingData.lightData.mainLightIndex)
							{
								global::UnityEngine.Vector4[] additionalLightPositions = m_AdditionalLightPositions;
								global::UnityEngine.Vector4[] additionalLightColors = m_AdditionalLightColors;
								if (additionalLightColors == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::UnityEngine.Vector4[] additionalLightAttenuations = m_AdditionalLightAttenuations;
								if (additionalLightAttenuations == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::UnityEngine.Vector4[] additionalLightSpotDirections = m_AdditionalLightSpotDirections;
								if (additionalLightSpotDirections == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::UnityEngine.Vector4[] additionalLightOcclusionProbeChannels = m_AdditionalLightOcclusionProbeChannels;
								if (additionalLightOcclusionProbeChannels == null)
								{
									throw new global::System.NullReferenceException();
								}
								if ((uint)num5 >= (uint)additionalLightPositions.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num5 >= (uint)additionalLightColors.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num5 >= (uint)additionalLightAttenuations.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num5 >= (uint)additionalLightSpotDirections.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num5 >= (uint)additionalLightOcclusionProbeChannels.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								InitializeLightConstants(visibleLights, num4, out additionalLightPositions[(nint)num6], out additionalLightColors[(nint)num6], out additionalLightAttenuations[(nint)num6], out additionalLightSpotDirections[(nint)num6], out additionalLightOcclusionProbeChannels[(nint)num6], out var lightLayerMask2, out var isSubtractive2);
								m_AdditionalLightsLayerMasks[(nint)num6] = global::System.BitConverter.Int32BitsToSingle((int)lightLayerMask2);
								m_AdditionalLightColors[(nint)num6].w = (isSubtractive2 ? 1f : 0f);
								num6 = (uint)(num5 + 1);
								num5++;
							}
							if (num5 >= maxVisibleAdditionalLights || num4 + 1 >= length)
							{
								break;
							}
							num4++;
						}
					}
					cmd.SetGlobalVectorArray(LightConstantBuffer._AdditionalLightsPosition, m_AdditionalLightPositions);
					cmd.SetGlobalVectorArray(LightConstantBuffer._AdditionalLightsColor, m_AdditionalLightColors);
					cmd.SetGlobalVectorArray(LightConstantBuffer._AdditionalLightsAttenuation, m_AdditionalLightAttenuations);
					cmd.SetGlobalVectorArray(LightConstantBuffer._AdditionalLightsSpotDir, m_AdditionalLightSpotDirections);
					cmd.SetGlobalVectorArray(LightConstantBuffer._AdditionalLightOcclusionProbeChannel, m_AdditionalLightOcclusionProbeChannels);
					cmd.SetGlobalFloatArray(LightConstantBuffer._AdditionalLightsLayerMasks, m_AdditionalLightsLayerMasks);
				}
				int maxPerObjectAdditionalLightsCount = renderingData.lightData.maxPerObjectAdditionalLightsCount;
				additionalLightsCount = LightConstantBuffer._AdditionalLightsCount;
				x = maxPerObjectAdditionalLightsCount;
				y = 0f;
				z = 0f;
				w = 0f;
			}
			else
			{
				additionalLightsCount = LightConstantBuffer._AdditionalLightsCount;
				z = global::UnityEngine.Vector4.zero.z;
				w = global::UnityEngine.Vector4.zero.w;
				x = global::UnityEngine.Vector4.zero.x;
				y = global::UnityEngine.Vector4.zero.y;
			}
			cmd.SetGlobalVector(additionalLightsCount, new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w
			});
		}

		private unsafe int SetupPerObjectLightIndices(global::UnityEngine.Rendering.CullingResults cullResults, ref global::UnityEngine.Rendering.Universal.LightData lightData)
		{
			int num = lightData.additionalLightsCount;
			if (num != 0)
			{
				if (m_UseForwardPlus)
				{
					return num;
				}
				global::UnityEngine.Rendering.CullingResults cullingResults = cullResults;
				global::Unity.Collections.NativeArray<int> lightIndexMap = cullingResults.GetLightIndexMap(global::Unity.Collections.Allocator.Temp);
				int maxVisibleAdditionalLights = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleAdditionalLights;
				int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)lightData.visibleLights).Length;
				int num2;
				if (length >= 1)
				{
					if (maxVisibleAdditionalLights < 1)
					{
						num2 = 0;
						num = 0;
					}
					else
					{
						long num3 = 0L;
						num2 = 0;
						num = 0;
						while (true)
						{
							if (num3 == (uint)lightData.mainLightIndex)
							{
								*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lightIndexMap) + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = -1;
								num2++;
							}
							else
							{
								int num4 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lightIndexMap) + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
								*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lightIndexMap) + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num4 - num2;
								num++;
							}
							if ((ulong)(num3 + 1L) >= (ulong)(uint)length || num >= maxVisibleAdditionalLights)
							{
								break;
							}
							num3++;
						}
					}
				}
				else
				{
					num2 = 0;
					num = 0;
				}
				if (num2 + num < lightIndexMap.Length)
				{
					long num5 = num2 + num;
					while (true)
					{
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lightIndexMap) + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = -1;
						if (num5 + 1L >= lightIndexMap.Length)
						{
							break;
						}
						num5++;
					}
				}
				cullingResults.SetLightIndexMap(lightIndexMap);
				if (num >= 1)
				{
					if (!m_UseStructuredBuffer)
					{
						lightIndexMap.Dispose();
					}
					else
					{
						int lightAndReflectionProbeIndexCount = cullingResults.lightAndReflectionProbeIndexCount;
						cullingResults.FillLightAndReflectionProbeIndices(global::UnityEngine.Rendering.Universal.ShaderData.instance.GetLightIndicesBuffer(lightAndReflectionProbeIndexCount));
						lightIndexMap.Dispose();
					}
				}
				else
				{
					lightIndexMap.Dispose();
				}
			}
			return num;
		}
	}
}
