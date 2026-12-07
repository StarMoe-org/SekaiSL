using System;
using System.Runtime.CompilerServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class MainLightShadowCasterPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class MainLightShadowConstantBuffer
		{
			public static int _WorldToShadow;

			public static int _ShadowParams;

			public static int _CascadeShadowSplitSpheres0;

			public static int _CascadeShadowSplitSpheres1;

			public static int _CascadeShadowSplitSpheres2;

			public static int _CascadeShadowSplitSpheres3;

			public static int _CascadeShadowSplitSphereRadii;

			public static int _ShadowOffset0;

			public static int _ShadowOffset1;

			public static int _ShadowmapSize;
		}

		internal class PassData
		{
			internal MainLightShadowCasterPass pass;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph graph;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle shadowmapTexture;

			internal global::UnityEngine.Rendering.Universal.RenderingData renderingData;

			internal int shadowmapID;

			internal bool emptyShadowmap;
		}

		private const int k_MaxCascades = 4;

		private const int k_ShadowmapBufferBits = 16;

		private float m_CascadeBorder;

		private float m_MaxShadowDistanceSq;

		private int m_ShadowCasterCascadesCount;

		private int m_MainLightShadowmapID;

		internal global::UnityEngine.Rendering.RTHandle m_MainLightShadowmapTexture;

		internal global::UnityEngine.Rendering.RTHandle m_EmptyLightShadowmapTexture;

		private global::UnityEngine.Matrix4x4[] m_MainLightShadowMatrices;

		private global::UnityEngine.Rendering.Universal.ShadowSliceData[] m_CascadeSlices;

		private global::UnityEngine.Vector4[] m_CascadeSplitDistances;

		private bool m_CreateEmptyShadowmap;

		private int renderTargetWidth;

		private int renderTargetHeight;

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSetupSampler = new global::UnityEngine.Rendering.ProfilingSampler("Setup Main Shadowmap");

		public MainLightShadowCasterPass(global::UnityEngine.Rendering.Universal.RenderPassEvent evt)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("MainLightShadowCasterPass");
			renderPassEvent = evt;
			m_MainLightShadowMatrices = new global::UnityEngine.Matrix4x4[5];
			m_CascadeSlices = new global::UnityEngine.Rendering.Universal.ShadowSliceData[4];
			m_CascadeSplitDistances = new global::UnityEngine.Vector4[4];
			MainLightShadowConstantBuffer._WorldToShadow = global::UnityEngine.Shader.PropertyToID("_MainLightWorldToShadow");
			MainLightShadowConstantBuffer._ShadowParams = global::UnityEngine.Shader.PropertyToID("_MainLightShadowParams");
			MainLightShadowConstantBuffer._CascadeShadowSplitSpheres0 = global::UnityEngine.Shader.PropertyToID("_CascadeShadowSplitSpheres0");
			MainLightShadowConstantBuffer._CascadeShadowSplitSpheres1 = global::UnityEngine.Shader.PropertyToID("_CascadeShadowSplitSpheres1");
			MainLightShadowConstantBuffer._CascadeShadowSplitSpheres2 = global::UnityEngine.Shader.PropertyToID("_CascadeShadowSplitSpheres2");
			MainLightShadowConstantBuffer._CascadeShadowSplitSpheres3 = global::UnityEngine.Shader.PropertyToID("_CascadeShadowSplitSpheres3");
			MainLightShadowConstantBuffer._CascadeShadowSplitSphereRadii = global::UnityEngine.Shader.PropertyToID("_CascadeShadowSplitSphereRadii");
			MainLightShadowConstantBuffer._ShadowOffset0 = global::UnityEngine.Shader.PropertyToID("_MainLightShadowOffset0");
			MainLightShadowConstantBuffer._ShadowOffset1 = global::UnityEngine.Shader.PropertyToID("_MainLightShadowOffset1");
			MainLightShadowConstantBuffer._ShadowmapSize = global::UnityEngine.Shader.PropertyToID("_MainLightShadowmapSize");
			m_MainLightShadowmapID = global::UnityEngine.Shader.PropertyToID("_MainLightShadowmapTexture");
			m_EmptyLightShadowmapTexture = global::UnityEngine.Rendering.Universal.ShadowUtils.AllocShadowRT(1, 1, 16, 0, 0f, "_EmptyLightShadowmapTexture");
		}

		public void Dispose()
		{
			m_MainLightShadowmapTexture?.Release();
			m_EmptyLightShadowmapTexture?.Release();
		}

		public unsafe bool Setup(ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (renderingData.shadowData.mainLightShadowsEnabled)
			{
				global::UnityEngine.Rendering.ProfilingSampler profilingSetupSampler = m_ProfilingSetupSampler;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				using (new global::UnityEngine.Rendering.ProfilingScope(null, profilingSetupSampler))
				{
					if (renderingData.shadowData.supportsMainLightShadows)
					{
						Clear();
						int mainLightIndex = renderingData.lightData.mainLightIndex;
						if (mainLightIndex != -1)
						{
							global::UnityEngine.Rendering.VisibleLight visibleLight = *(global::UnityEngine.Rendering.VisibleLight*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderingData.lightData.visibleLights) + mainLightIndex * (uint)sizeof(global::UnityEngine.Rendering.VisibleLight));
							global::UnityEngine.Light light = visibleLight.light;
							if (light.shadows != global::UnityEngine.LightShadows.None)
							{
								if (visibleLight.lightType != global::UnityEngine.LightType.Directional)
								{
									global::UnityEngine.Debug.LogWarning("Only directional lights are supported as main light.");
								}
								if (renderingData.cullResults.GetShadowCasterBounds(mainLightIndex, out var _))
								{
									int tileCount = (m_ShadowCasterCascadesCount = renderingData.shadowData.mainLightShadowCascadesCount);
									int mainLightShadowmapWidth = renderingData.shadowData.mainLightShadowmapWidth;
									int mainLightShadowmapHeight = renderingData.shadowData.mainLightShadowmapHeight;
									global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
									int maxTileResolutionInAtlas = global::UnityEngine.Rendering.Universal.ShadowUtils.GetMaxTileResolutionInAtlas(mainLightShadowmapWidth, mainLightShadowmapHeight, tileCount);
									int mainLightShadowmapWidth2 = renderingData.shadowData.mainLightShadowmapWidth;
									int shadowCasterCascadesCount = m_ShadowCasterCascadesCount;
									renderTargetWidth = mainLightShadowmapWidth2;
									int mainLightShadowmapHeight2 = renderingData.shadowData.mainLightShadowmapHeight;
									renderTargetHeight = mainLightShadowmapHeight2 >> (((shadowCasterCascadesCount == 2) ? 1 : 0) & 1);
									int num;
									if (shadowCasterCascadesCount < 1)
									{
										num = mainLightShadowmapHeight2 >> (((shadowCasterCascadesCount == 2) ? 1 : 0) & 1);
									}
									else
									{
										num = mainLightShadowmapHeight2 >> (((shadowCasterCascadesCount == 2) ? 1 : 0) & 1);
										int num2 = 0;
										long num3 = 0L;
										while (true)
										{
											float shadowNearPlane = light.shadowNearPlane;
											global::UnityEngine.Vector4[] cascadeSplitDistances = m_CascadeSplitDistances;
											if (cascadeSplitDistances == null)
											{
												throw new global::System.NullReferenceException();
											}
											global::UnityEngine.Rendering.Universal.ShadowSliceData[] cascadeSlices = m_CascadeSlices;
											if (cascadeSlices == null)
											{
												throw new global::System.NullReferenceException();
											}
											global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
											if ((uint)num3 >= (uint)cascadeSplitDistances.Length)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											if ((uint)num3 >= (uint)cascadeSlices.Length)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											if (global::UnityEngine.Rendering.Universal.ShadowUtils.ExtractDirectionalLightMatrix(ref renderingData.cullResults, ref renderingData.shadowData, mainLightIndex, num2, mainLightShadowmapWidth2, num, maxTileResolutionInAtlas, shadowNearPlane, out cascadeSplitDistances[(nint)num3], out cascadeSlices[(nint)num3]))
											{
												int shadowCasterCascadesCount2 = m_ShadowCasterCascadesCount;
												mainLightShadowmapWidth2 = renderTargetWidth;
												num = renderTargetHeight;
												if (num3 + 1L >= shadowCasterCascadesCount2)
												{
													break;
												}
												num3++;
												num2++;
												continue;
											}
											return SetupForEmptyRendering(ref renderingData);
										}
									}
									global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
									bool flag = global::UnityEngine.Rendering.Universal.ShadowUtils.ShadowRTReAllocateIfNeeded(ref m_MainLightShadowmapTexture, mainLightShadowmapWidth2, num, 16, 1, 0f, "_MainLightShadowmapTexture");
									float maxShadowDistance = renderingData.cameraData.maxShadowDistance;
									m_MaxShadowDistanceSq = maxShadowDistance * maxShadowDistance;
									float mainLightShadowCascadeBorder = renderingData.shadowData.mainLightShadowCascadeBorder;
									m_CreateEmptyShadowmap = false;
									useNativeRenderPass = true;
									m_CascadeBorder = mainLightShadowCascadeBorder;
									bool flag2 = global::UnityEngine.Rendering.Universal.ShadowUtils.ShadowRTReAllocateIfNeeded(ref m_EmptyLightShadowmapTexture, 1, 1, 16, 1, 0f, "_EmptyLightShadowmapTexture");
									return true;
								}
								return SetupForEmptyRendering(ref renderingData);
							}
							return SetupForEmptyRendering(ref renderingData);
						}
						return SetupForEmptyRendering(ref renderingData);
					}
					return SetupForEmptyRendering(ref renderingData);
				}
			}
			return false;
		}

		private bool SetupForEmptyRendering(ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			bool stripShadowsOffVariants = renderingData.cameraData.renderer.stripShadowsOffVariants;
			if (stripShadowsOffVariants)
			{
				m_CreateEmptyShadowmap = true;
				useNativeRenderPass = false;
				bool flag = global::UnityEngine.Rendering.Universal.ShadowUtils.ShadowRTReAllocateIfNeeded(ref m_EmptyLightShadowmapTexture, 1, 1, 16, 1, 0f, "_EmptyLightShadowmapTexture");
			}
			return stripShadowsOffVariants;
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			ConfigureTarget(m_CreateEmptyShadowmap ? m_EmptyLightShadowmapTexture : m_MainLightShadowmapTexture);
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
				SetEmptyMainLightCascadeShadowmap(ref context2, ref renderingData);
				global::UnityEngine.Rendering.RTHandle emptyLightShadowmapTexture = m_EmptyLightShadowmapTexture;
				renderingData.commandBuffer.SetGlobalTexture(value: emptyLightShadowmapTexture.nameID, nameID: m_MainLightShadowmapID);
			}
			else
			{
				global::UnityEngine.Rendering.ScriptableRenderContext context3 = context;
				RenderMainLightCascadeShadowmap(ref context3, ref renderingData);
				global::UnityEngine.Rendering.RTHandle mainLightShadowmapTexture = m_MainLightShadowmapTexture;
				renderingData.commandBuffer.SetGlobalTexture(value: mainLightShadowmapTexture.nameID, nameID: m_MainLightShadowmapID);
			}
		}

		private void Clear()
		{
			global::UnityEngine.Matrix4x4[] mainLightShadowMatrices = m_MainLightShadowMatrices;
			for (long num = 0L; num < mainLightShadowMatrices.Length; num++)
			{
				int num2 = mainLightShadowMatrices.Length;
				global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
				if ((uint)num >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				mainLightShadowMatrices[(nint)num] = identity;
				mainLightShadowMatrices = m_MainLightShadowMatrices;
			}
			global::UnityEngine.Vector4[] cascadeSplitDistances = m_CascadeSplitDistances;
			long num3 = 0L;
			while (true)
			{
				int num4 = cascadeSplitDistances.Length;
				if (num3 >= num4)
				{
					break;
				}
				if ((uint)num3 >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				cascadeSplitDistances[(nint)num3] = default;
				cascadeSplitDistances = m_CascadeSplitDistances;
				num3++;
			}
			global::UnityEngine.Rendering.Universal.ShadowSliceData[] cascadeSlices = m_CascadeSlices;
			long num5 = 0L;
			while (true)
			{
				int num6 = cascadeSlices.Length;
				if (num5 >= num6)
				{
					return;
				}
				if ((uint)num5 >= (uint)num6)
				{
					break;
				}
				cascadeSlices[(nint)num5].Clear();
				cascadeSlices = m_CascadeSlices;
				num5++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void SetEmptyMainLightCascadeShadowmap(ref global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS", state: true);
			commandBuffer.SetGlobalVector(MainLightShadowConstantBuffer._ShadowParams, new global::UnityEngine.Vector4
			{
				x = 1f,
				z = 1f
			});
			global::UnityEngine.RenderTexture rt = m_EmptyLightShadowmapTexture.rt;
			int shadowmapSize = MainLightShadowConstantBuffer._ShadowmapSize;
			int width = rt.width;
			int height = m_EmptyLightShadowmapTexture.rt.height;
			int width2 = m_EmptyLightShadowmapTexture.rt.width;
			int height2 = m_EmptyLightShadowmapTexture.rt.height;
			commandBuffer.SetGlobalVector(shadowmapSize, new global::UnityEngine.Vector4
			{
				x = 1f / (float)width,
				y = 1f / (float)height,
				z = width2,
				w = height2
			});
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
		}

		private unsafe void RenderMainLightCascadeShadowmap(ref global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			int mainLightIndex = renderingData.lightData.mainLightIndex;
			if (mainLightIndex == -1)
			{
				return;
			}
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderingData.lightData.visibleLights);
			global::UnityEngine.Rendering.CullingResults cullResults = renderingData.cullResults;
			global::UnityEngine.Rendering.VisibleLight shadowLight = *(global::UnityEngine.Rendering.VisibleLight*)((byte*)unsafeBufferPointerWithoutChecks + mainLightIndex * (uint)sizeof(global::UnityEngine.Rendering.VisibleLight));
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(global::UnityEngine.Rendering.Universal.URPProfileId.MainLightShadow);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				global::UnityEngine.Rendering.ShadowDrawingSettings shadowDrawingSettings = default;
				shadowDrawingSettings = new global::UnityEngine.Rendering.ShadowDrawingSettings(cullResults, mainLightIndex, global::UnityEngine.Rendering.BatchCullingProjectionType.Orthographic);
				shadowDrawingSettings.useRenderingLayerMaskTest = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset.supportsLightLayers;
				float z = renderingData.cameraData.worldSpaceCameraPos.z;
				float y = renderingData.cameraData.worldSpaceCameraPos.y;
				float x = renderingData.cameraData.worldSpaceCameraPos.x;
				commandBuffer.SetGlobalVector(global::UnityEngine.Rendering.Universal.ShaderPropertyId.worldSpaceCameraPos, new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z
				});
				if (m_ShadowCasterCascadesCount >= 1)
				{
					long num = 0L;
					while (true)
					{
						global::UnityEngine.Rendering.Universal.ShadowSliceData[] cascadeSlices = m_CascadeSlices;
						if ((uint)num >= (uint)cascadeSlices.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						shadowDrawingSettings.splitData = cascadeSlices[(nint)num].splitData;
						global::UnityEngine.Rendering.Universal.ShadowSliceData[] cascadeSlices2 = m_CascadeSlices;
						if ((uint)num >= (uint)cascadeSlices2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Matrix4x4 projectionMatrix = cascadeSlices2[(nint)num].projectionMatrix;
						int resolution = cascadeSlices2[(nint)num].resolution;
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
						global::UnityEngine.Rendering.Universal.ShadowUtils.SetupShadowCasterConstantBuffer(commandBuffer, ref shadowLight, global::UnityEngine.Rendering.Universal.ShadowUtils.GetShadowBias(ref shadowLight, mainLightIndex, ref renderingData.shadowData, projectionMatrix, resolution));
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_CASTING_PUNCTUAL_LIGHT_SHADOW", state: false);
						global::UnityEngine.Rendering.Universal.ShadowSliceData[] cascadeSlices3 = m_CascadeSlices;
						if ((uint)num >= (uint)cascadeSlices3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Rendering.Universal.ShadowUtils.RenderShadowSlice(view: cascadeSlices3[(nint)num].viewMatrix, proj: cascadeSlices3[(nint)num].projectionMatrix, cmd: commandBuffer, context: ref context, shadowSliceData: ref cascadeSlices3[(nint)num], settings: ref shadowDrawingSettings);
						if (num + 1L >= m_ShadowCasterCascadesCount)
						{
							break;
						}
						num++;
					}
				}
				bool isKeywordSoftShadowsEnabled = shadowLight.light.shadows == global::UnityEngine.LightShadows.Soft && renderingData.shadowData.supportsSoftShadows;
				renderingData.shadowData.isKeywordSoftShadowsEnabled = isKeywordSoftShadowsEnabled;
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS", renderingData.shadowData.mainLightShadowCascadesCount == 1);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS_CASCADE", renderingData.shadowData.mainLightShadowCascadesCount > 1);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.Rendering.Universal.ShadowUtils).TypeHandle);
				global::UnityEngine.Rendering.Universal.ShadowUtils.SetSoftShadowQualityShaderKeywords(commandBuffer, ref renderingData.shadowData);
				SetupMainLightShadowReceiverConstants(commandBuffer, ref shadowLight, ref renderingData.shadowData);
			}
		}

		private void SetupMainLightShadowReceiverConstants(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.VisibleLight shadowLight, ref global::UnityEngine.Rendering.Universal.ShadowData shadowData)
		{
			global::UnityEngine.Light light = shadowLight.light;
			bool softShadowsEnabled = shadowLight.light.shadows == global::UnityEngine.LightShadows.Soft && shadowData.supportsSoftShadows;
			int num = m_ShadowCasterCascadesCount;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.Rendering.Universal.ShadowSliceData[] cascadeSlices = m_CascadeSlices;
					if ((uint)num2 >= (uint)cascadeSlices.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Matrix4x4 shadowTransform = cascadeSlices[(nint)num2].shadowTransform;
					global::UnityEngine.Matrix4x4[] mainLightShadowMatrices = m_MainLightShadowMatrices;
					if ((uint)num2 >= (uint)mainLightShadowMatrices.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					mainLightShadowMatrices[(nint)num2] = shadowTransform;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			global::UnityEngine.Matrix4x4 zero = global::UnityEngine.Matrix4x4.zero;
			bool usesReversedZBuffer = global::UnityEngine.SystemInfo.usesReversedZBuffer;
			if (num <= 4)
			{
				int num3 = num + -1;
				long num4 = num + -5L;
				while (true)
				{
					global::UnityEngine.Matrix4x4[] mainLightShadowMatrices2 = m_MainLightShadowMatrices;
					if ((uint)num >= (uint)mainLightShadowMatrices2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					mainLightShadowMatrices2[(nint)(num3 + 1L)] = new global::UnityEngine.Matrix4x4
					{
						m00 = zero.m00,
						m10 = zero.m10,
						m20 = zero.m20,
						m30 = zero.m30,
						m01 = zero.m01,
						m11 = zero.m11,
						m21 = zero.m21,
						m31 = zero.m31,
						m02 = zero.m02,
						m12 = zero.m12,
						m22 = ((!usesReversedZBuffer) ? 0f : 1f),
						m32 = zero.m32,
						m03 = zero.m03,
						m13 = zero.m13,
						m23 = zero.m23,
						m33 = zero.m33
					};
					if ((ulong)num4 >= ulong.MaxValue)
					{
						break;
					}
					num++;
					num3++;
					num4++;
				}
			}
			int num5 = renderTargetWidth;
			int num6 = renderTargetHeight;
			float y = global::UnityEngine.Rendering.Universal.ShadowUtils.SoftShadowQualityToShaderProperty(light, softShadowsEnabled);
			global::UnityEngine.Rendering.Universal.ShadowUtils.GetScaleAndBiasForLinearDistanceFade(border: m_CascadeBorder, fadeDistance: m_MaxShadowDistanceSq, scale: out var scale, bias: out var bias);
			cmd.SetGlobalMatrixArray(MainLightShadowConstantBuffer._WorldToShadow, m_MainLightShadowMatrices);
			int shadowParams = MainLightShadowConstantBuffer._ShadowParams;
			float shadowStrength = light.shadowStrength;
			cmd.SetGlobalVector(shadowParams, new global::UnityEngine.Vector4
			{
				x = shadowStrength,
				y = y,
				z = scale,
				w = bias
			});
			if (m_ShadowCasterCascadesCount >= 2)
			{
				cmd.SetGlobalVector(value: m_CascadeSplitDistances[0], nameID: MainLightShadowConstantBuffer._CascadeShadowSplitSpheres0);
				cmd.SetGlobalVector(value: m_CascadeSplitDistances[1], nameID: MainLightShadowConstantBuffer._CascadeShadowSplitSpheres1);
				cmd.SetGlobalVector(value: m_CascadeSplitDistances[2], nameID: MainLightShadowConstantBuffer._CascadeShadowSplitSpheres2);
				cmd.SetGlobalVector(value: m_CascadeSplitDistances[3], nameID: MainLightShadowConstantBuffer._CascadeShadowSplitSpheres3);
				global::UnityEngine.Vector4[] cascadeSplitDistances = m_CascadeSplitDistances;
				int num7 = cascadeSplitDistances.Length;
				switch (num7)
				{
				case 0:
					throw new global::System.IndexOutOfRangeException();
				case 1:
					throw new global::System.IndexOutOfRangeException();
				}
				if (2u >= (uint)num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (num7 == 3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float w = cascadeSplitDistances[0].w;
				float w2 = cascadeSplitDistances[1].w;
				float w3 = cascadeSplitDistances[2].w;
				float w4 = cascadeSplitDistances[3].w;
				cmd.SetGlobalVector(MainLightShadowConstantBuffer._CascadeShadowSplitSphereRadii, new global::UnityEngine.Vector4
				{
					x = w * w,
					y = w2 * w2,
					z = w3 * w3,
					w = w4 * w4
				});
			}
			if (shadowData.supportsSoftShadows)
			{
				cmd.SetGlobalVector(MainLightShadowConstantBuffer._ShadowOffset0, new global::UnityEngine.Vector4
				{
					x = -(0.5f * (1f / (float)num5)),
					y = -(0.5f * (1f / (float)num6)),
					z = 0.5f * (1f / (float)num5),
					w = -(0.5f * (1f / (float)num6))
				});
				cmd.SetGlobalVector(MainLightShadowConstantBuffer._ShadowOffset1, new global::UnityEngine.Vector4
				{
					x = -(0.5f * (1f / (float)num5)),
					y = 0.5f * (1f / (float)num6),
					z = 0.5f * (1f / (float)num5),
					w = 0.5f * (1f / (float)num6)
				});
				int num8 = renderTargetWidth;
				int num9 = renderTargetHeight;
				cmd.SetGlobalVector(MainLightShadowConstantBuffer._ShadowmapSize, new global::UnityEngine.Vector4
				{
					x = 1f / (float)num5,
					y = 1f / (float)num6,
					z = num8,
					w = num9
				});
			}
		}

		internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph graph, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = default;
			renderGraphBuilder = graph.AddRenderPass<PassData>("Main Light Shadowmap", out var passData, profilingSampler);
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
					global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle shadowmapTexture = global::UnityEngine.Rendering.Universal.UniversalRenderer.CreateRenderGraphTexture(graph, m_MainLightShadowmapTexture.rt.descriptor, "Main Shadowmap", clear: true, (!global::UnityEngine.Rendering.Universal.ShadowUtils.m_ForceShadowPointSampling) ? global::UnityEngine.FilterMode.Bilinear : global::UnityEngine.FilterMode.Point);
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
						data.pass.RenderMainLightCascadeShadowmap(ref context.renderContext, ref data.renderingData);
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
			renderGraphBuilder2 = graph.AddRenderPass<PassData>("Set Main Shadow Globals", out var passData3, profilingSampler);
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
						data.pass.SetEmptyMainLightCascadeShadowmap(ref context.renderContext, ref data.renderingData);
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
			passData2.shadowmapID = m_MainLightShadowmapID;
			passData2.renderingData = renderingData;
		}
	}
}
