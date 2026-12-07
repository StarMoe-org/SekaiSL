using System;
using ReSekai.Decompiler;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	internal class DeferredLights
	{
		internal static class ShaderConstants
		{
			public static readonly int _LitStencilRef = global::UnityEngine.Shader.PropertyToID("_LitStencilRef");

			public static readonly int _LitStencilReadMask = global::UnityEngine.Shader.PropertyToID("_LitStencilReadMask");

			public static readonly int _LitStencilWriteMask = global::UnityEngine.Shader.PropertyToID("_LitStencilWriteMask");

			public static readonly int _SimpleLitStencilRef = global::UnityEngine.Shader.PropertyToID("_SimpleLitStencilRef");

			public static readonly int _SimpleLitStencilReadMask = global::UnityEngine.Shader.PropertyToID("_SimpleLitStencilReadMask");

			public static readonly int _SimpleLitStencilWriteMask = global::UnityEngine.Shader.PropertyToID("_SimpleLitStencilWriteMask");

			public static readonly int _StencilRef = global::UnityEngine.Shader.PropertyToID("_StencilRef");

			public static readonly int _StencilReadMask = global::UnityEngine.Shader.PropertyToID("_StencilReadMask");

			public static readonly int _StencilWriteMask = global::UnityEngine.Shader.PropertyToID("_StencilWriteMask");

			public static readonly int _LitPunctualStencilRef = global::UnityEngine.Shader.PropertyToID("_LitPunctualStencilRef");

			public static readonly int _LitPunctualStencilReadMask = global::UnityEngine.Shader.PropertyToID("_LitPunctualStencilReadMask");

			public static readonly int _LitPunctualStencilWriteMask = global::UnityEngine.Shader.PropertyToID("_LitPunctualStencilWriteMask");

			public static readonly int _SimpleLitPunctualStencilRef = global::UnityEngine.Shader.PropertyToID("_SimpleLitPunctualStencilRef");

			public static readonly int _SimpleLitPunctualStencilReadMask = global::UnityEngine.Shader.PropertyToID("_SimpleLitPunctualStencilReadMask");

			public static readonly int _SimpleLitPunctualStencilWriteMask = global::UnityEngine.Shader.PropertyToID("_SimpleLitPunctualStencilWriteMask");

			public static readonly int _LitDirStencilRef = global::UnityEngine.Shader.PropertyToID("_LitDirStencilRef");

			public static readonly int _LitDirStencilReadMask = global::UnityEngine.Shader.PropertyToID("_LitDirStencilReadMask");

			public static readonly int _LitDirStencilWriteMask = global::UnityEngine.Shader.PropertyToID("_LitDirStencilWriteMask");

			public static readonly int _SimpleLitDirStencilRef = global::UnityEngine.Shader.PropertyToID("_SimpleLitDirStencilRef");

			public static readonly int _SimpleLitDirStencilReadMask = global::UnityEngine.Shader.PropertyToID("_SimpleLitDirStencilReadMask");

			public static readonly int _SimpleLitDirStencilWriteMask = global::UnityEngine.Shader.PropertyToID("_SimpleLitDirStencilWriteMask");

			public static readonly int _ClearStencilRef = global::UnityEngine.Shader.PropertyToID("_ClearStencilRef");

			public static readonly int _ClearStencilReadMask = global::UnityEngine.Shader.PropertyToID("_ClearStencilReadMask");

			public static readonly int _ClearStencilWriteMask = global::UnityEngine.Shader.PropertyToID("_ClearStencilWriteMask");

			public static readonly int _ScreenToWorld = global::UnityEngine.Shader.PropertyToID("_ScreenToWorld");

			public static int _MainLightPosition = global::UnityEngine.Shader.PropertyToID("_MainLightPosition");

			public static int _MainLightColor = global::UnityEngine.Shader.PropertyToID("_MainLightColor");

			public static int _MainLightLayerMask = global::UnityEngine.Shader.PropertyToID("_MainLightLayerMask");

			public static int _SpotLightScale = global::UnityEngine.Shader.PropertyToID("_SpotLightScale");

			public static int _SpotLightBias = global::UnityEngine.Shader.PropertyToID("_SpotLightBias");

			public static int _SpotLightGuard = global::UnityEngine.Shader.PropertyToID("_SpotLightGuard");

			public static int _LightPosWS = global::UnityEngine.Shader.PropertyToID("_LightPosWS");

			public static int _LightColor = global::UnityEngine.Shader.PropertyToID("_LightColor");

			public static int _LightAttenuation = global::UnityEngine.Shader.PropertyToID("_LightAttenuation");

			public static int _LightOcclusionProbInfo = global::UnityEngine.Shader.PropertyToID("_LightOcclusionProbInfo");

			public static int _LightDirection = global::UnityEngine.Shader.PropertyToID("_LightDirection");

			public static int _LightFlags = global::UnityEngine.Shader.PropertyToID("_LightFlags");

			public static int _ShadowLightIndex = global::UnityEngine.Shader.PropertyToID("_ShadowLightIndex");

			public static int _LightLayerMask = global::UnityEngine.Shader.PropertyToID("_LightLayerMask");

			public static int _CookieLightIndex = global::UnityEngine.Shader.PropertyToID("_CookieLightIndex");
		}

		internal enum StencilDeferredPasses
		{
			StencilVolume,
			PunctualLit,
			PunctualSimpleLit,
			DirectionalLit,
			DirectionalSimpleLit,
			ClearStencilPartial,
			Fog,
			SSAOOnly
		}

		internal struct InitParams
		{
			public global::UnityEngine.Material stencilDeferredMaterial;

			public global::UnityEngine.Rendering.Universal.LightCookieManager lightCookieManager;
		}

		internal static readonly string[] k_GBufferNames = new string[7] { "_GBuffer0", "_GBuffer1", "_GBuffer2", "_GBuffer3", "_GBuffer4", "_GBuffer5", "_GBuffer6" };

		private static readonly string[] k_StencilDeferredPassNames = new string[8] { "Stencil Volume", "Deferred Punctual Light (Lit)", "Deferred Punctual Light (SimpleLit)", "Deferred Directional Light (Lit)", "Deferred Directional Light (SimpleLit)", "ClearStencilPartial", "Fog", "SSAOOnly" };

		private static readonly ushort k_InvalidLightOffset = ushort.MaxValue;

		private static readonly string k_SetupLights = "SetupLights";

		private static readonly string k_DeferredPass = "Deferred Pass";

		private static readonly string k_DeferredStencilPass = "Deferred Shading (Stencil)";

		private static readonly string k_DeferredFogPass = "Deferred Fog";

		private static readonly string k_ClearStencilPartial = "Clear Stencil Partial";

		private static readonly string k_SetupLightConstants = "Setup Light Constants";

		private static readonly float kStencilShapeGuard = 1.06067f;

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSetupLights = new global::UnityEngine.Rendering.ProfilingSampler(k_SetupLights);

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingDeferredPass = new global::UnityEngine.Rendering.ProfilingSampler(k_DeferredPass);

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSetupLightConstants = new global::UnityEngine.Rendering.ProfilingSampler(k_SetupLightConstants);

		private global::UnityEngine.Rendering.RTHandle[] GbufferRTHandles;

		private global::Unity.Collections.NativeArray<ushort> m_stencilVisLights;

		private global::Unity.Collections.NativeArray<ushort> m_stencilVisLightOffsets;

		private AdditionalLightsShadowCasterPass m_AdditionalLightsShadowCasterPass;

		private global::UnityEngine.Mesh m_SphereMesh;

		private global::UnityEngine.Mesh m_HemisphereMesh;

		private global::UnityEngine.Mesh m_FullscreenMesh;

		private global::UnityEngine.Material m_StencilDeferredMaterial;

		private int[] m_StencilDeferredPasses;

		private global::UnityEngine.Matrix4x4[] m_ScreenToWorld = new global::UnityEngine.Matrix4x4[2];

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerDeferredStencilPass = new global::UnityEngine.Rendering.ProfilingSampler(k_DeferredStencilPass);

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerDeferredFogPass = new global::UnityEngine.Rendering.ProfilingSampler(k_DeferredFogPass);

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerClearStencilPartialPass = new global::UnityEngine.Rendering.ProfilingSampler(k_ClearStencilPartial);

		private global::UnityEngine.Rendering.Universal.LightCookieManager m_LightCookieManager;

		internal int GBufferAlbedoIndex => 0;

		internal int GBufferSpecularMetallicIndex => 1;

		internal int GBufferNormalSmoothnessIndex => 2;

		internal int GBufferLightingIndex => 3;

		internal int GbufferDepthIndex => (!UseRenderPass) ? (-1) : 4;

		internal int GBufferRenderingLayers
		{
			get
			{
				if (!UseLightLayers)
				{
					if (UseDecalLayers)
					{
						return UseRenderPass ? 5 : 4;
					}
					return -1;
				}
				return UseRenderPass ? 5 : 4;
			}
		}

		internal int GBufferShadowMask
		{
			get
			{
				if (MixedLightingSetup != global::UnityEngine.Rendering.Universal.MixedLightingSetup.None)
				{
					bool flag = UseRenderPass;
					return (UseLightLayers ? 2 : ((!UseDecalLayers) ? 1 : 2)) + ((flag ? 1 : 0) + 3);
				}
				return -1;
			}
		}

		internal int GBufferSliceCount
		{
			get
			{
				bool flag = UseRenderPass;
				global::UnityEngine.Rendering.Universal.MixedLightingSetup mixedLightingSetup = MixedLightingSetup;
				int num = ((UseLightLayers || UseDecalLayers) ? 1 : 0);
				return ((mixedLightingSetup != global::UnityEngine.Rendering.Universal.MixedLightingSetup.None) ? ((flag ? 5 : 4) + 1) : (flag ? 5 : 4)) + num;
			}
		}

		internal bool UseShadowMask => MixedLightingSetup != global::UnityEngine.Rendering.Universal.MixedLightingSetup.None;

		internal bool UseRenderingLayers
		{
			get
			{
				if (UseLightLayers)
				{
					return true;
				}
				return UseDecalLayers;
			}
		}

		internal global::UnityEngine.Rendering.Universal.RenderingLayerUtils.MaskSize RenderingLayerMaskSize { get; set; }

		internal bool UseDecalLayers { get; set; }

		internal bool UseLightLayers => global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset.supportsLightLayers;

		internal bool UseRenderPass { get; set; }

		internal bool HasDepthPrepass { get; set; }

		internal bool HasNormalPrepass { get; set; }

		internal bool HasRenderingLayerPrepass { get; set; }

		internal bool IsOverlay { get; set; }

		internal bool AccurateGbufferNormals { get; set; }

		internal global::UnityEngine.Rendering.Universal.MixedLightingSetup MixedLightingSetup { get; set; }

		internal bool UseJobSystem { get; set; }

		internal int RenderWidth { get; set; }

		internal int RenderHeight { get; set; }

		internal global::UnityEngine.Rendering.RTHandle[] GbufferAttachments { get; set; }

		internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] GbufferTextureHandles { get; set; }

		internal global::UnityEngine.Rendering.RTHandle[] DeferredInputAttachments { get; set; }

		internal bool[] DeferredInputIsTransient { get; set; }

		internal global::UnityEngine.Rendering.RTHandle DepthAttachment { get; set; }

		internal global::UnityEngine.Rendering.RTHandle DepthCopyTexture { get; set; }

		internal global::UnityEngine.Experimental.Rendering.GraphicsFormat[] GbufferFormats { get; set; }

		internal global::UnityEngine.Rendering.RTHandle DepthAttachmentHandle { get; set; }

		internal global::UnityEngine.Experimental.Rendering.GraphicsFormat GetGBufferFormat(int index)
		{
			if ((uint)index <= 3u)
			{
				switch (index)
				{
				case 1:
					return global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
				case 2:
					if (AccurateGbufferNormals)
					{
						return global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
					}
					return DepthNormalOnlyPass.GetGraphicsFormat();
				default:
					return (global::UnityEngine.QualitySettings.activeColorSpace != global::UnityEngine.ColorSpace.Linear) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB;
				case 3:
					break;
				}
			}
			else
			{
				if (((!UseRenderPass) ? (-1) : 4) == index)
				{
					return global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat;
				}
				if (GBufferShadowMask == index)
				{
					return global::UnityEngine.Experimental.Rendering.GraphicsFormat.B8G8R8A8_UNorm;
				}
				if ((UseLightLayers ? (UseRenderPass ? 5 : 4) : ((!UseDecalLayers) ? (-1) : (UseRenderPass ? 5 : 4))) == index)
				{
					return global::UnityEngine.Rendering.Universal.RenderingLayerUtils.GetFormat(RenderingLayerMaskSize);
				}
			}
			return global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
		}

		internal DeferredLights(InitParams initParams, bool useNativeRenderPass = false)
		{
			DeferredConfig.IsOpenGL = global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLCore || global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2 || global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3;
			DeferredConfig.IsDX10 = global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.Direct3D11 && global::UnityEngine.SystemInfo.graphicsShaderLevel < 41;
			m_StencilDeferredMaterial = initParams.stencilDeferredMaterial;
			m_StencilDeferredPasses = new int[k_StencilDeferredPassNames.Length];
			InitStencilDeferredMaterial();
			m_LightCookieManager = initParams.lightCookieManager;
			AccurateGbufferNormals = true;
			UseJobSystem = true;
			UseRenderPass = useNativeRenderPass;
		}

		internal void SetupLights(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			int num3;
			if (camera.allowDynamicResolution)
			{
				float widthScaleFactor = global::UnityEngine.ScalableBufferManager.widthScaleFactor;
				int width = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width;
				int num;
				if ((float)global::System.Math.Ceiling(widthScaleFactor * (float)width) == float.PositiveInfinity)
				{
					num = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Ceiling(widthScaleFactor * (float)width);
					num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				num3 = num;
			}
			else
			{
				num3 = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width;
			}
			RenderWidth = num3;
			int num6;
			if (camera.allowDynamicResolution)
			{
				float heightScaleFactor = global::UnityEngine.ScalableBufferManager.heightScaleFactor;
				int height = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height;
				int num4;
				if ((float)global::System.Math.Ceiling(heightScaleFactor * (float)height) == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = (float)global::System.Math.Ceiling(heightScaleFactor * (float)height);
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				num6 = num4;
			}
			else
			{
				num6 = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height;
			}
			RenderHeight = num6;
			bool hasAdditionalLights = renderingData.lightData.additionalLightsCount != 0 || (uint)renderingData.lightData.mainLightIndex >> 31 == 0;
			global::UnityEngine.Matrix4x4 worldToCameraMatrix = renderingData.cameraData.camera.worldToCameraMatrix;
			bool orthographic = renderingData.cameraData.camera.orthographic;
			PrecomputeLights(zNear: renderingData.cameraData.camera.nearClipPlane, stencilVisLights: out m_stencilVisLights, stencilVisLightOffsets: out m_stencilVisLightOffsets, visibleLights: ref renderingData.lightData.visibleLights, hasAdditionalLights: hasAdditionalLights, view: default, isOrthographic: false);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler profilingSetupLightConstants = m_ProfilingSetupLightConstants;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, profilingSetupLightConstants))
			{
				SetupMainLightConstants(commandBuffer, ref renderingData.lightData);
				bool flag = renderingData.lightData.supportsMixedLighting;
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_GBUFFER_NORMALS_OCT", AccurateGbufferNormals);
				sbyte b;
				bool flag3;
				if (flag)
				{
					global::UnityEngine.Rendering.Universal.MixedLightingSetup mixedLightingSetup = MixedLightingSetup;
					global::UnityEngine.Rendering.Universal.MixedLightingSetup mixedLightingSetup2;
					if (mixedLightingSetup == global::UnityEngine.Rendering.Universal.MixedLightingSetup.ShadowMask)
					{
						global::UnityEngine.ShadowmaskMode shadowmaskMode = global::UnityEngine.QualitySettings.shadowmaskMode;
						mixedLightingSetup2 = MixedLightingSetup;
						b = (sbyte)(byte)(((shadowmaskMode == global::UnityEngine.ShadowmaskMode.Shadowmask) ? 1 : 0) & 1);
					}
					else
					{
						mixedLightingSetup2 = mixedLightingSetup;
						b = 0;
					}
					bool flag2 = mixedLightingSetup2 == global::UnityEngine.Rendering.Universal.MixedLightingSetup.Subtractive;
					flag = mixedLightingSetup == global::UnityEngine.Rendering.Universal.MixedLightingSetup.ShadowMask;
					flag3 = flag2;
				}
				else
				{
					flag3 = false;
					b = 0;
				}
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "LIGHTMAP_SHADOW_MIXING", (byte)(sbyte)((flag3 ? 1u : 0u) | (uint)(byte)b) != 0);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "SHADOWS_SHADOWMASK", flag);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MIXED_LIGHTING_SUBTRACTIVE", flag3);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_RENDER_PASS_ENABLED", UseRenderPass && renderingData.cameraData.cameraType == global::UnityEngine.CameraType.Game);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_LIGHT_LAYERS", UseLightLayers && !global::UnityEngine.Rendering.CoreUtils.IsSceneLightingDisabled(camera));
				global::UnityEngine.Rendering.Universal.RenderingLayerUtils.SetupProperties(commandBuffer, RenderingLayerMaskSize);
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
		}

		internal void ResolveMixedLightingMode(ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			MixedLightingSetup = global::UnityEngine.Rendering.Universal.MixedLightingSetup.None;
			if (renderingData.lightData.supportsMixedLighting)
			{
				if (((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)renderingData.lightData.visibleLights).Length < 1)
				{
					CreateGbufferResources();
					return;
				}
				global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights = renderingData.lightData.visibleLights;
				int num = 0;
				while (true)
				{
					global::UnityEngine.Light light = visibleLights.UnsafeElementAtMutable(num).light;
					if (light != null && light.bakingOutput.lightmapBakeType == global::UnityEngine.LightmapBakeType.Mixed && light.shadows != global::UnityEngine.LightShadows.None)
					{
						global::UnityEngine.LightBakingOutput bakingOutput = light.bakingOutput;
						if (bakingOutput.mixedLightingMode != global::UnityEngine.MixedLightingMode.Shadowmask)
						{
							if (bakingOutput.mixedLightingMode == global::UnityEngine.MixedLightingMode.Subtractive)
							{
								MixedLightingSetup = global::UnityEngine.Rendering.Universal.MixedLightingSetup.Subtractive;
							}
						}
						else
						{
							MixedLightingSetup = global::UnityEngine.Rendering.Universal.MixedLightingSetup.ShadowMask;
						}
					}
					if (num + 1 >= ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)renderingData.lightData.visibleLights).Length)
					{
						CreateGbufferResources();
						return;
					}
					if (MixedLightingSetup != global::UnityEngine.Rendering.Universal.MixedLightingSetup.None)
					{
						break;
					}
					num++;
				}
				CreateGbufferResources();
			}
			else
			{
				CreateGbufferResources();
			}
		}

		internal void DisableFramebufferFetchInput()
		{
			UseRenderPass = false;
			CreateGbufferResources();
		}

		internal void ReleaseGbufferResources()
		{
			global::UnityEngine.Rendering.RTHandle[] gbufferRTHandles = GbufferRTHandles;
			if (gbufferRTHandles != null)
			{
				for (long num = 0L; num < gbufferRTHandles.Length; num++)
				{
					global::UnityEngine.Rendering.RTHandles.Release(gbufferRTHandles[(nint)num]);
					gbufferRTHandles = GbufferRTHandles;
				}
			}
		}

		internal void ReAllocateGBufferIfNeeded(global::UnityEngine.RenderTextureDescriptor gbufferSlice, int gbufferIndex)
		{
			global::UnityEngine.Rendering.RTHandle[] gbufferRTHandles = GbufferRTHandles;
			if (gbufferRTHandles == null || gbufferRTHandles[gbufferIndex].GetInstanceID() != GbufferAttachments[gbufferIndex].GetInstanceID())
			{
				return;
			}
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = gbufferSlice;
			renderTextureDescriptor.depthBufferBits = 0;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat gBufferFormat = GetGBufferFormat(gbufferIndex);
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.stencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
			global::UnityEngine.RenderTextureDescriptor descriptor = renderTextureDescriptor2;
			descriptor.graphicsFormat = gBufferFormat;
			global::UnityEngine.Rendering.RTHandle[] gbufferRTHandles2 = GbufferRTHandles;
			if (gbufferRTHandles2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			string name = k_GBufferNames[gbufferIndex];
			int num = gbufferRTHandles2.Length;
			bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref gbufferRTHandles2[gbufferIndex], in descriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name);
			global::UnityEngine.Rendering.RTHandle[] gbufferRTHandles3 = GbufferRTHandles;
			if ((uint)gbufferIndex >= (uint)gbufferRTHandles3.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] array = GbufferAttachments;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle = gbufferRTHandles3[gbufferIndex];
			if (rTHandle != null)
			{
				object obj = rTHandle;
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[gbufferIndex] = rTHandle;
			}
			else
			{
				array[gbufferIndex] = rTHandle;
			}
		}

		internal void CreateGbufferResources()
		{
			int gBufferSliceCount = GBufferSliceCount;
			global::UnityEngine.Rendering.RTHandle[] gbufferRTHandles = GbufferRTHandles;
			if (gbufferRTHandles != null && gBufferSliceCount == gbufferRTHandles.Length)
			{
				return;
			}
			ReleaseGbufferResources();
			GbufferAttachments = new global::UnityEngine.Rendering.RTHandle[gBufferSliceCount];
			GbufferRTHandles = new global::UnityEngine.Rendering.RTHandle[gBufferSliceCount];
			GbufferFormats = new global::UnityEngine.Experimental.Rendering.GraphicsFormat[gBufferSliceCount];
			GbufferTextureHandles = new global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[gBufferSliceCount];
			if (gBufferSliceCount < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Rendering.RTHandle[] gbufferRTHandles2 = GbufferRTHandles;
				global::UnityEngine.Rendering.RTHandle rTHandle = global::UnityEngine.Rendering.RTHandles.Alloc(k_GBufferNames[(nint)num], k_GBufferNames[(nint)num]);
				if (gbufferRTHandles2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (rTHandle != null)
				{
					object obj = rTHandle;
					if (((!gbufferRTHandles2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				gbufferRTHandles2[(nint)num] = rTHandle;
				global::UnityEngine.Rendering.RTHandle[] gbufferRTHandles3 = GbufferRTHandles;
				if ((uint)num >= (uint)gbufferRTHandles3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RTHandle[] array = GbufferAttachments;
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Rendering.RTHandle rTHandle2 = gbufferRTHandles3[(nint)num];
				if (rTHandle2 != null)
				{
					object obj2 = rTHandle2;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num] = rTHandle2;
				GbufferFormats[(nint)num] = GetGBufferFormat(num2);
				if ((uint)gBufferSliceCount == num + 1L)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		internal void UpdateDeferredInputAttachments()
		{
			global::UnityEngine.Rendering.RTHandle[] array = GbufferAttachments;
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] array2 = DeferredInputAttachments;
			if (array2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle = array[0];
			if (rTHandle != null)
			{
				object obj = rTHandle;
				if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array2[0] = rTHandle;
			global::UnityEngine.Rendering.RTHandle[] array3 = GbufferAttachments;
			if (1u >= (uint)array3.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] array4 = DeferredInputAttachments;
			if (array4 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle2 = array3[1];
			if (rTHandle2 != null)
			{
				object obj2 = rTHandle2;
				if (((!array4.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array4[1] = rTHandle2;
			global::UnityEngine.Rendering.RTHandle[] array5 = GbufferAttachments;
			if (2u >= (uint)array5.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] array6 = DeferredInputAttachments;
			if (array6 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle3 = array5[2];
			if (rTHandle3 != null)
			{
				object obj3 = rTHandle3;
				if (((!array6.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array6[2] = rTHandle3;
			global::UnityEngine.Rendering.RTHandle[] array7 = GbufferAttachments;
			if (4u >= (uint)array7.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] array8 = DeferredInputAttachments;
			if (array8 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle4 = array7[4];
			if (rTHandle4 != null)
			{
				object obj4 = rTHandle4;
				if (((!array8.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array8[3] = rTHandle4;
			if (MixedLightingSetup == global::UnityEngine.Rendering.Universal.MixedLightingSetup.None)
			{
				return;
			}
			global::UnityEngine.Rendering.RTHandle[] array9 = DeferredInputAttachments;
			global::UnityEngine.Rendering.RTHandle[] array10 = GbufferAttachments;
			int gBufferShadowMask = GBufferShadowMask;
			if ((uint)gBufferShadowMask >= (uint)array10.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (array9 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle5 = array10[gBufferShadowMask];
			if (rTHandle5 != null)
			{
				object obj5 = rTHandle5;
				if (((!array9.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array9[4] = rTHandle5;
			}
			else
			{
				array9[4] = rTHandle5;
			}
		}

		internal bool IsRuntimeSupportedThisFrame()
		{
			if (GBufferSliceCount <= global::UnityEngine.SystemInfo.supportedRenderTargetCount)
			{
				if (DeferredConfig.IsOpenGL)
				{
					return false;
				}
				return !DeferredConfig.IsDX10;
			}
			return false;
		}

		public void Setup(ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, AdditionalLightsShadowCasterPass additionalLightsShadowCasterPass, bool hasDepthPrepass, bool hasNormalPrepass, bool hasRenderingLayerPrepass, global::UnityEngine.Rendering.RTHandle depthCopyTexture, global::UnityEngine.Rendering.RTHandle depthAttachment, global::UnityEngine.Rendering.RTHandle colorAttachment)
		{
			m_AdditionalLightsShadowCasterPass = additionalLightsShadowCasterPass;
			DepthCopyTexture = depthCopyTexture;
			HasDepthPrepass = hasDepthPrepass;
			HasNormalPrepass = hasNormalPrepass;
			HasRenderingLayerPrepass = hasRenderingLayerPrepass;
			global::UnityEngine.Rendering.RTHandle[] array = GbufferAttachments;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (colorAttachment != null)
			{
				if (((!array.GetType().GetElementType().IsInstanceOfType(colorAttachment)) ? null : colorAttachment) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array[3] = colorAttachment;
			DepthAttachment = depthAttachment;
			global::UnityEngine.Rendering.RTHandle[] array2 = DeferredInputAttachments;
			global::UnityEngine.Rendering.Universal.MixedLightingSetup mixedLightingSetup = MixedLightingSetup;
			if (array2 != null)
			{
				int num = array2.Length;
				if (((mixedLightingSetup != global::UnityEngine.Rendering.Universal.MixedLightingSetup.None) ? 5 : 4) == num)
				{
					DepthAttachmentHandle = DepthAttachment;
					return;
				}
			}
			else
			{
				if (!UseRenderPass)
				{
					DepthAttachmentHandle = DepthAttachment;
					return;
				}
				if (GbufferAttachments.Length <= 2)
				{
					DepthAttachmentHandle = DepthAttachment;
					return;
				}
			}
			DeferredInputAttachments = new global::UnityEngine.Rendering.RTHandle[(mixedLightingSetup != global::UnityEngine.Rendering.Universal.MixedLightingSetup.None) ? 5 : 4];
			DeferredInputIsTransient = new bool[(mixedLightingSetup != global::UnityEngine.Rendering.Universal.MixedLightingSetup.None) ? 5 : 4];
			int num2 = 0;
			long num3 = 0L;
			int num4 = -32;
			while (true)
			{
				global::UnityEngine.Rendering.RTHandle[] array3 = GbufferAttachments;
				int num5 = array3.Length;
				if ((uint)((num2 != 3) ? num2 : 4) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RTHandle[] array4 = DeferredInputAttachments;
				if (array4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Rendering.RTHandle rTHandle = array3[(num2 != 3) ? num2 : 4];
				if (rTHandle != null)
				{
					object obj = rTHandle;
					if (((!array4.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array4[(nint)num3] = rTHandle;
				bool[] array5 = DeferredInputIsTransient;
				if ((uint)num3 >= (uint)array5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				bool flag = UseRenderPass;
				array5[(nint)(num4 + 32L)] = ((num2 != 3) ? num2 : 4) != ((!flag) ? (-1) : 4);
				if (((mixedLightingSetup != global::UnityEngine.Rendering.Universal.MixedLightingSetup.None) ? 5L : 4L) == num3 + 1L)
				{
					break;
				}
				int num6 = ((num2 != 3) ? num2 : 4) + 1;
				long num7 = num3 + 1L;
				num4++;
				num3 = num7;
				num2 = num6;
			}
			DepthAttachmentHandle = DepthAttachment;
		}

		internal void Setup(AdditionalLightsShadowCasterPass additionalLightsShadowCasterPass)
		{
			m_AdditionalLightsShadowCasterPass = additionalLightsShadowCasterPass;
		}

		public unsafe void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_GBUFFER_NORMALS_OCT", state: false);
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_stencilVisLights) != null)
			{
				m_stencilVisLights.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_stencilVisLightOffsets) != null)
			{
				m_stencilVisLightOffsets.Dispose();
			}
		}

		internal static global::UnityEngine.Rendering.StencilState OverwriteStencil(global::UnityEngine.Rendering.StencilState s, int stencilWriteMask)
		{
			global::UnityEngine.Rendering.StencilState stencilState = s;
			global::UnityEngine.Rendering.CompareFunction compareFunctionFront;
			global::UnityEngine.Rendering.CompareFunction compareFunctionBack;
			global::UnityEngine.Rendering.StencilOp passOperationFront;
			global::UnityEngine.Rendering.StencilOp failOperationFront;
			global::UnityEngine.Rendering.StencilOp zFailOperationFront;
			global::UnityEngine.Rendering.StencilOp passOperationBack;
			global::UnityEngine.Rendering.StencilOp failOperationBack;
			global::UnityEngine.Rendering.StencilOp zFailOperationBack;
			byte readMask2;
			byte writeMask2;
			if (stencilState.enabled)
			{
				compareFunctionFront = ((stencilState.compareFunctionFront == global::UnityEngine.Rendering.CompareFunction.Disabled) ? global::UnityEngine.Rendering.CompareFunction.Always : stencilState.compareFunctionFront);
				compareFunctionBack = ((stencilState.compareFunctionBack == global::UnityEngine.Rendering.CompareFunction.Disabled) ? global::UnityEngine.Rendering.CompareFunction.Always : stencilState.compareFunctionBack);
				passOperationFront = stencilState.passOperationFront;
				failOperationFront = stencilState.failOperationFront;
				zFailOperationFront = stencilState.zFailOperationFront;
				passOperationBack = stencilState.passOperationBack;
				failOperationBack = stencilState.failOperationBack;
				zFailOperationBack = stencilState.zFailOperationBack;
				byte readMask = stencilState.readMask;
				byte writeMask = stencilState.writeMask;
				readMask2 = (byte)(readMask & (byte)0xF);
				writeMask2 = (byte)(writeMask | (byte)(stencilWriteMask & 0xFF));
			}
			else
			{
				readMask2 = 0;
				writeMask2 = (byte)(stencilWriteMask & 0xFF);
				compareFunctionFront = global::UnityEngine.Rendering.CompareFunction.Always;
				passOperationFront = global::UnityEngine.Rendering.StencilOp.Replace;
				failOperationFront = global::UnityEngine.Rendering.StencilOp.Keep;
				zFailOperationFront = global::UnityEngine.Rendering.StencilOp.Keep;
				compareFunctionBack = global::UnityEngine.Rendering.CompareFunction.Always;
				passOperationBack = global::UnityEngine.Rendering.StencilOp.Replace;
				failOperationBack = global::UnityEngine.Rendering.StencilOp.Keep;
				zFailOperationBack = global::UnityEngine.Rendering.StencilOp.Keep;
			}
			global::UnityEngine.Rendering.StencilState stencilState2 = default;
			return new global::UnityEngine.Rendering.StencilState(enabled: true, readMask2, writeMask2, compareFunctionFront, passOperationFront, failOperationFront, zFailOperationFront, compareFunctionBack, passOperationBack, failOperationBack, zFailOperationBack);
		}

		internal static global::UnityEngine.Rendering.RenderStateBlock OverwriteStencil(global::UnityEngine.Rendering.RenderStateBlock block, int stencilWriteMask, int stencilRef)
		{
			global::UnityEngine.Rendering.RenderStateBlock result = block;
			if (result.stencilState.enabled)
			{
				global::UnityEngine.Rendering.StencilState stencilState = result.stencilState;
				global::UnityEngine.Rendering.CompareFunction compareFunctionFront = ((stencilState.compareFunctionFront == global::UnityEngine.Rendering.CompareFunction.Disabled) ? global::UnityEngine.Rendering.CompareFunction.Always : stencilState.compareFunctionFront);
				global::UnityEngine.Rendering.CompareFunction compareFunctionBack = ((stencilState.compareFunctionBack == global::UnityEngine.Rendering.CompareFunction.Disabled) ? global::UnityEngine.Rendering.CompareFunction.Always : stencilState.compareFunctionBack);
				global::UnityEngine.Rendering.StencilOp passOperationFront = stencilState.passOperationFront;
				global::UnityEngine.Rendering.StencilOp failOperationFront = stencilState.failOperationFront;
				global::UnityEngine.Rendering.StencilOp zFailOperationFront = stencilState.zFailOperationFront;
				global::UnityEngine.Rendering.StencilOp passOperationBack = stencilState.passOperationBack;
				global::UnityEngine.Rendering.StencilOp failOperationBack = stencilState.failOperationBack;
				global::UnityEngine.Rendering.StencilOp zFailOperationBack = stencilState.zFailOperationBack;
				byte readMask = stencilState.readMask;
				byte writeMask = stencilState.writeMask;
				global::UnityEngine.Rendering.StencilState stencilState2 = default;
				result.stencilState = new global::UnityEngine.Rendering.StencilState(enabled: true, (byte)(readMask & (byte)0xF), (byte)(writeMask | (byte)(stencilWriteMask & 0xFF)), compareFunctionFront, passOperationFront, failOperationFront, zFailOperationFront, compareFunctionBack, passOperationBack, failOperationBack, zFailOperationBack);
			}
			else
			{
				global::UnityEngine.Rendering.StencilState stencilState3 = default;
				result.stencilState = new global::UnityEngine.Rendering.StencilState(enabled: true, 0, (byte)(stencilWriteMask & 0xFF), global::UnityEngine.Rendering.CompareFunction.Always, global::UnityEngine.Rendering.StencilOp.Replace, global::UnityEngine.Rendering.StencilOp.Keep, global::UnityEngine.Rendering.StencilOp.Keep, global::UnityEngine.Rendering.CompareFunction.Always, global::UnityEngine.Rendering.StencilOp.Replace, global::UnityEngine.Rendering.StencilOp.Keep, global::UnityEngine.Rendering.StencilOp.Keep);
			}
			result.mask |= global::UnityEngine.Rendering.RenderStateMask.Stencil;
			result.stencilReference = (result.stencilReference & 0xF) | stencilRef;
			return result;
		}

		internal void ClearStencilPartial(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (m_FullscreenMesh == null)
			{
				m_FullscreenMesh = CreateFullscreenMesh();
			}
			global::UnityEngine.Rendering.ProfilingSampler profilingSamplerClearStencilPartialPass = m_ProfilingSamplerClearStencilPartialPass;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd, profilingSamplerClearStencilPartialPass);
			global::UnityEngine.Mesh fullscreenMesh = m_FullscreenMesh;
			try
			{
				global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
				int[] stencilDeferredPasses = m_StencilDeferredPasses;
				int num = stencilDeferredPasses.Length;
				cmd.DrawMesh(fullscreenMesh, identity, m_StencilDeferredMaterial, 0, stencilDeferredPasses[5]);
			}
			finally
			{
				profilingScope.Dispose();
			}
		}

		internal void ExecuteDeferredPass(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if ((uint)m_StencilDeferredPasses[0] >> 31 << 31 != 0)
			{
				InitStencilDeferredMaterial();
			}
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler profilingDeferredPass = m_ProfilingDeferredPass;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, profilingDeferredPass);
			global::UnityEngine.Rendering.Universal.MixedLightingSetup mixedLightingSetup = MixedLightingSetup;
			try
			{
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DEFERRED_MIXED_LIGHTING", mixedLightingSetup != global::UnityEngine.Rendering.Universal.MixedLightingSetup.None);
				SetupMatrixConstants(commandBuffer, ref renderingData);
				if (!HasStencilLightsOfType(global::UnityEngine.LightType.Directional))
				{
					RenderSSAOBeforeShading(commandBuffer, ref renderingData);
				}
				RenderStencilLights(default, commandBuffer, ref renderingData);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DEFERRED_MIXED_LIGHTING", state: false);
				RenderFog(default, commandBuffer, ref renderingData);
			}
			finally
			{
				profilingScope.Dispose();
			}
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_ADDITIONAL_LIGHT_SHADOWS", renderingData.shadowData.isKeywordAdditionalLightShadowsEnabled);
			global::UnityEngine.Rendering.Universal.ShadowUtils.SetSoftShadowQualityShaderKeywords(commandBuffer, ref renderingData.shadowData);
			global::UnityEngine.Rendering.Universal.LightCookieManager lightCookieManager = m_LightCookieManager;
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_LIGHT_COOKIES", lightCookieManager != null && lightCookieManager.IsKeywordLightCookieEnabled);
		}

		private void SetupShaderLightConstants(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			SetupMainLightConstants(cmd, ref renderingData.lightData);
		}

		private unsafe void SetupMainLightConstants(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.LightData lightData)
		{
			int mainLightIndex = lightData.mainLightIndex;
			if ((uint)mainLightIndex >> 31 << 31 == 0)
			{
				global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.InitializeLightConstants_Common(lightData.visibleLights, mainLightIndex, out var lightPos, out var lightColor, out var _, out var _, out var _);
				int mainLightIndex2 = lightData.mainLightIndex;
				uint value = global::UnityEngine.Rendering.Universal.RenderingLayerUtils.ToValidRenderingLayers(((global::UnityEngine.Rendering.VisibleLight)(*(global::UnityEngine.Rendering.VisibleLight*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lightData.visibleLights) + mainLightIndex2 * (uint)sizeof(global::UnityEngine.Rendering.VisibleLight)))).light.GetUniversalAdditionalLightData().renderingLayers);
				cmd.SetGlobalVector(ShaderConstants._MainLightPosition, lightPos);
				cmd.SetGlobalVector(ShaderConstants._MainLightColor, lightColor);
				cmd.SetGlobalInt(ShaderConstants._MainLightLayerMask, (int)value);
			}
		}

		private void SetupMatrixConstants(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			long num = ((!((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.enabled) ? 1L : (((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.singlePassEnabled ? 2L : 1L));
			global::UnityEngine.Matrix4x4[] screenToWorld = m_ScreenToWorld;
			long num2 = 0L;
			global::UnityEngine.Matrix4x4 matrix4x = default;
			int num3 = 0;
			while (true)
			{
				global::UnityEngine.Matrix4x4 projectionMatrix = renderingData.cameraData.GetProjectionMatrix(num3);
				global::UnityEngine.Matrix4x4 viewMatrix = renderingData.cameraData.GetViewMatrix(num3);
				global::UnityEngine.Matrix4x4 gPUProjectionMatrix = global::UnityEngine.GL.GetGPUProjectionMatrix(projectionMatrix, renderIntoTexture: false);
				int num4 = RenderWidth;
				int num5 = RenderHeight;
				matrix4x = new global::UnityEngine.Matrix4x4(new global::UnityEngine.Vector4
				{
					x = (float)num4 * 0.5f
				}, new global::UnityEngine.Vector4
				{
					y = (float)num5 * 0.5f
				}, new global::UnityEngine.Vector4
				{
					z = 1f
				}, new global::UnityEngine.Vector4
				{
					x = (float)num4 * 0.5f,
					y = (float)num5 * 0.5f,
					w = 1f
				});
				global::UnityEngine.Matrix4x4 matrix4x2 = global::UnityEngine.Matrix4x4.identity;
				if (DeferredConfig.IsOpenGL)
				{
					matrix4x2 = new global::UnityEngine.Matrix4x4(new global::UnityEngine.Vector4
					{
						x = 1f
					}, new global::UnityEngine.Vector4
					{
						y = 1f
					}, new global::UnityEngine.Vector4
					{
						z = 0.5f
					}, new global::UnityEngine.Vector4
					{
						z = 0.5f,
						w = 1f
					});
				}
				global::UnityEngine.Matrix4x4 matrix4x3 = global::UnityEngine.Matrix4x4.Inverse(matrix4x * matrix4x2 * gPUProjectionMatrix * viewMatrix);
				if ((uint)num2 >= (uint)screenToWorld.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				screenToWorld[(nint)num2] = matrix4x3;
				if (num == num2 + 1L)
				{
					break;
				}
				num3++;
				num2++;
			}
			cmd.SetGlobalMatrixArray(ShaderConstants._ScreenToWorld, screenToWorld);
		}

		private unsafe void PrecomputeLights(out global::Unity.Collections.NativeArray<ushort> stencilVisLights, out global::Unity.Collections.NativeArray<ushort> stencilVisLightOffsets, ref global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights, bool hasAdditionalLights, global::UnityEngine.Matrix4x4 view, bool isOrthographic, float zNear)
		{
			if (hasAdditionalLights)
			{
				global::Unity.Collections.NativeArray<int> nativeArray = default;
				nativeArray = new global::Unity.Collections.NativeArray<int>(5, global::Unity.Collections.Allocator.Temp);
				global::Unity.Collections.NativeArray<ushort> nativeArray2 = default;
				stencilVisLightOffsets = new global::Unity.Collections.NativeArray<ushort>(5, global::Unity.Collections.Allocator.Temp);
				int length = visibleLights.Length;
				void* unsafeBufferPointerWithoutChecks;
				int num2;
				if (length > 0)
				{
					int index = 0;
					short num = 0;
					while (true)
					{
						global::UnityEngine.LightType lightType = visibleLights.UnsafeElementAtMutable(index).lightType;
						unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(stencilVisLightOffsets);
						*(ushort*)((byte*)unsafeBufferPointerWithoutChecks + ((long)lightType & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = (ushort)(*(ushort*)((byte*)unsafeBufferPointerWithoutChecks + ((long)lightType & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) + (ushort)1);
						if ((ushort)(short)((ushort)num + (ushort)1) >= length)
						{
							break;
						}
						index = (ushort)(short)((ushort)num + (ushort)1);
						num = (short)((ushort)num + (ushort)1);
					}
					num2 = *(ushort*)((byte*)unsafeBufferPointerWithoutChecks + 0L * (long)(uint)sizeof(ushort));
				}
				else
				{
					unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(stencilVisLightOffsets);
					num2 = *(ushort*)((byte*)unsafeBufferPointerWithoutChecks + 0L * (long)(uint)sizeof(ushort));
				}
				ushort num3 = *(ushort*)((byte*)unsafeBufferPointerWithoutChecks + 1L * (long)(uint)sizeof(ushort));
				ushort num4 = *(ushort*)((byte*)unsafeBufferPointerWithoutChecks + 2L * (long)(uint)sizeof(ushort));
				global::Unity.Collections.NativeArray<ushort> nativeArray3 = default;
				stencilVisLights = new global::Unity.Collections.NativeArray<ushort>(num3 + num2 + num4, global::Unity.Collections.Allocator.Temp, global::Unity.Collections.NativeArrayOptions.UninitializedMemory);
				int length2 = stencilVisLightOffsets.Length;
				if (length2 >= 1)
				{
					void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(stencilVisLightOffsets);
					long num5 = 0L;
					short num6 = 0;
					while (true)
					{
						ushort num7 = *(ushort*)((byte*)unsafeBufferPointerWithoutChecks2 + (num5 & 0x7FFFFFFFFFFFFFFFL) * 2L);
						if (num7 != 0)
						{
							*(short*)((byte*)unsafeBufferPointerWithoutChecks2 + (num5 & 0x7FFFFFFFFFFFFFFFL) * 2L) = num6;
							num6 = (short)((ushort)num6 + num7);
						}
						else
						{
							unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(stencilVisLightOffsets);
							length2 = stencilVisLightOffsets.Length;
							*(ushort*)((byte*)unsafeBufferPointerWithoutChecks2 + (num5 & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = k_InvalidLightOffset;
						}
						if (num5 + 1L >= length2)
						{
							break;
						}
						num5++;
					}
				}
				if (length >= 1)
				{
					int index2 = 0;
					short num8 = 0;
					while (true)
					{
						ref global::UnityEngine.Rendering.VisibleLight reference = ref visibleLights.UnsafeElementAtMutable(index2);
						global::UnityEngine.LightType lightType2 = reference.lightType;
						int num9 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((long)lightType2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((long)lightType2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num9 + 1;
						global::UnityEngine.LightType lightType3 = reference.lightType;
						void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(stencilVisLightOffsets);
						*(short*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(stencilVisLights) + ((num9 + *(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + ((long)lightType3 & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort))) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num8;
						if (length <= (ushort)(short)((ushort)num8 + (ushort)1))
						{
							break;
						}
						index2 = (ushort)(short)((ushort)num8 + (ushort)1);
						num8 = (short)((ushort)num8 + (ushort)1);
					}
					nativeArray.Dispose();
				}
				else
				{
					nativeArray.Dispose();
				}
				return;
			}
			global::Unity.Collections.NativeArray<ushort> nativeArray4 = default;
			stencilVisLights = new global::Unity.Collections.NativeArray<ushort>(0, global::Unity.Collections.Allocator.Temp, global::Unity.Collections.NativeArrayOptions.UninitializedMemory);
			global::Unity.Collections.NativeArray<ushort> nativeArray5 = default;
			stencilVisLightOffsets = new global::Unity.Collections.NativeArray<ushort>(5, global::Unity.Collections.Allocator.Temp, global::Unity.Collections.NativeArrayOptions.UninitializedMemory);
			int num10 = 0;
			long num11 = 0L;
			while (true)
			{
				*(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(stencilVisLightOffsets) + num10 * (uint)sizeof(ushort)) = k_InvalidLightOffset;
				if (num11 + 2L == 10L)
				{
					break;
				}
				num10++;
				num11 += 2L;
			}
		}

		private unsafe bool HasStencilLightsOfType(global::UnityEngine.LightType type)
		{
			return *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_stencilVisLightOffsets) + ((long)type & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) != k_InvalidLightOffset;
		}

		private void RenderStencilLights(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (((global::Unity.Collections.NativeArray<ushort>)m_stencilVisLights).Length == 0)
			{
				return;
			}
			if (!(m_StencilDeferredMaterial == null))
			{
				global::UnityEngine.Rendering.ProfilingSampler profilingSamplerDeferredStencilPass = m_ProfilingSamplerDeferredStencilPass;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd, profilingSamplerDeferredStencilPass);
				global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights = renderingData.lightData.visibleLights;
				try
				{
					if (HasStencilLightsOfType(global::UnityEngine.LightType.Directional))
					{
						RenderStencilDirectionalLights(cmd, ref renderingData, visibleLights, renderingData.lightData.mainLightIndex);
					}
					if (HasStencilLightsOfType(global::UnityEngine.LightType.Point))
					{
						RenderStencilPointLights(cmd, ref renderingData, visibleLights);
					}
					if (HasStencilLightsOfType(global::UnityEngine.LightType.Spot))
					{
						RenderStencilSpotLights(cmd, ref renderingData, visibleLights);
					}
					return;
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
			object[] array = new object[2] { m_StencilDeferredMaterial, null };
			string name = GetType().Name;
			if (name != null)
			{
				array[1] = name;
				global::UnityEngine.Debug.LogErrorFormat("Missing {0}. {1} render pass will not execute. Check for missing reference in the renderer resources.", array);
			}
			else
			{
				array[1] = name;
				global::UnityEngine.Debug.LogErrorFormat("Missing {0}. {1} render pass will not execute. Check for missing reference in the renderer resources.", array);
			}
		}

		private void SetAdditionalLightsShadowsKeyword(ref global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, bool hasDeferredShadows)
		{
			global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer = renderingData.cameraData.renderer;
			bool additionalLightShadowsEnabled = renderingData.shadowData.additionalLightShadowsEnabled;
			global::UnityEngine.Rendering.CommandBuffer cmd2 = cmd;
			bool stripShadowsOffVariants = renderer.stripShadowsOffVariants;
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd2, "_ADDITIONAL_LIGHT_SHADOWS", additionalLightShadowsEnabled && (stripShadowsOffVariants || hasDeferredShadows));
		}

		private unsafe void RenderStencilDirectionalLights(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights, int mainLightIndex)
		{
			if (m_FullscreenMesh == null)
			{
				m_FullscreenMesh = CreateFullscreenMesh();
			}
			cmd.EnableShaderKeyword("_DIRECTIONAL");
			ushort num = *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_stencilVisLightOffsets) + 1L * (long)(uint)sizeof(ushort));
			if (((global::Unity.Collections.NativeArray<ushort>)m_stencilVisLights).Length > num)
			{
				long num2 = num;
				global::UnityEngine.Rendering.CommandBuffer cmd2 = cmd;
				bool state = true;
				while (true)
				{
					ushort num3 = *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_stencilVisLights) + (num2 & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort));
					ref global::UnityEngine.Rendering.VisibleLight reference = ref visibleLights.UnsafeElementAtMutable(num3);
					if (reference.lightType != global::UnityEngine.LightType.Directional)
					{
						cmd.DisableShaderKeyword("_DIRECTIONAL");
						return;
					}
					global::UnityEngine.Light light = reference.light;
					global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.InitializeLightConstants_Common(visibleLights, num3, out var lightPos, out var lightColor, out var _, out var _, out var _);
					global::UnityEngine.LightBakingOutput bakingOutput = light.bakingOutput;
					uint value = global::UnityEngine.Rendering.Universal.RenderingLayerUtils.ToValidRenderingLayers(light.GetUniversalAdditionalLightData().renderingLayers);
					byte hasSoftShadows;
					if (num3 == mainLightIndex)
					{
						if ((bool)light)
						{
							global::UnityEngine.LightShadows shadows = light.shadows;
							SetAdditionalLightsShadowsKeyword(ref cmd2, ref renderingData, shadows != global::UnityEngine.LightShadows.None);
							if (shadows != global::UnityEngine.LightShadows.None)
							{
								goto IL_03da;
							}
							hasSoftShadows = (byte)(shadows & (global::UnityEngine.LightShadows)0xFF);
						}
						else
						{
							SetAdditionalLightsShadowsKeyword(ref cmd2, ref renderingData, hasDeferredShadows: false);
							hasSoftShadows = 0;
						}
					}
					else
					{
						int num4 = m_AdditionalLightsShadowCasterPass?.GetShadowLightIndexFromLightIndex(num3) ?? (-1);
						bool flag;
						bool hasDeferredShadows;
						if ((bool)light)
						{
							global::UnityEngine.LightShadows shadows2 = light.shadows;
							bool num5 = num4 >= 0 && shadows2 != global::UnityEngine.LightShadows.None;
							flag = num4 >= 0 && shadows2 != global::UnityEngine.LightShadows.None;
							hasDeferredShadows = num5;
						}
						else
						{
							hasDeferredShadows = false;
							flag = false;
						}
						cmd.SetGlobalInt(ShaderConstants._ShadowLightIndex, num4);
						SetAdditionalLightsShadowsKeyword(ref cmd2, ref renderingData, hasDeferredShadows);
						if (flag)
						{
							goto IL_03da;
						}
						hasSoftShadows = 0;
					}
					IL_0445:
					global::UnityEngine.Rendering.Universal.ShadowUtils.SetPerLightSoftShadowKeyword(cmd, hasSoftShadows != 0);
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DEFERRED_FIRST_LIGHT", state);
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DEFERRED_MAIN_LIGHT", num3 == mainLightIndex);
					cmd.SetGlobalVector(ShaderConstants._LightColor, lightColor);
					cmd.SetGlobalVector(ShaderConstants._LightDirection, lightPos);
					cmd.SetGlobalInt(ShaderConstants._LightFlags, (((bakingOutput.lightmapBakeType == global::UnityEngine.LightmapBakeType.Mixed) ? 1 : 0) & 1) << 2);
					cmd.SetGlobalInt(ShaderConstants._LightLayerMask, (int)value);
					cmd.DrawMesh(m_FullscreenMesh, global::UnityEngine.Matrix4x4.identity, m_StencilDeferredMaterial, 0, m_StencilDeferredPasses[3]);
					cmd.DrawMesh(m_FullscreenMesh, global::UnityEngine.Matrix4x4.identity, m_StencilDeferredMaterial, 0, m_StencilDeferredPasses[4]);
					if (num2 + 1L >= ((global::Unity.Collections.NativeArray<ushort>)m_stencilVisLights).Length)
					{
						break;
					}
					num2++;
					state = false;
					continue;
					IL_03da:
					if (!renderingData.shadowData.supportsSoftShadows)
					{
						hasSoftShadows = 0;
						goto IL_0445;
					}
					hasSoftShadows = (byte)(((light.shadows == global::UnityEngine.LightShadows.Soft) ? 1u : 0u) & 1u);
					goto IL_0445;
				}
				cmd.DisableShaderKeyword("_DIRECTIONAL");
			}
			else
			{
				cmd.DisableShaderKeyword("_DIRECTIONAL");
			}
		}

		private unsafe void RenderStencilPointLights(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights)
		{
			if (m_SphereMesh == null)
			{
				m_SphereMesh = CreateSphereMesh();
			}
			cmd.EnableShaderKeyword("_POINT");
			ushort num = *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_stencilVisLightOffsets) + 2L * (long)(uint)sizeof(ushort));
			if (((global::Unity.Collections.NativeArray<ushort>)m_stencilVisLights).Length > num)
			{
				ulong num2 = num;
				global::UnityEngine.Rendering.CommandBuffer cmd2 = cmd;
				global::UnityEngine.Matrix4x4 matrix = default;
				long num3 = (long)num2;
				while (true)
				{
					ushort num4 = *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_stencilVisLights) + (num3 & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort));
					ref global::UnityEngine.Rendering.VisibleLight reference = ref visibleLights.UnsafeElementAtMutable(num4);
					if (reference.lightType != global::UnityEngine.LightType.Point)
					{
						cmd.DisableShaderKeyword("_POINT");
						return;
					}
					global::UnityEngine.Light light = reference.light;
					global::UnityEngine.Vector4 column = reference.localToWorldMatrix.GetColumn(3);
					float range = reference.range;
					float range2 = reference.range;
					float range3 = reference.range;
					matrix = new global::UnityEngine.Matrix4x4(new global::UnityEngine.Vector4
					{
						x = range
					}, new global::UnityEngine.Vector4
					{
						y = range2
					}, new global::UnityEngine.Vector4
					{
						z = range3
					}, new global::UnityEngine.Vector4
					{
						x = column.x,
						y = column.y,
						z = column.z,
						w = 1f
					});
					global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.InitializeLightConstants_Common(visibleLights, num4, out var lightPos, out var lightColor, out var lightAttenuation, out var _, out var lightOcclusionProbeChannel);
					uint value = global::UnityEngine.Rendering.Universal.RenderingLayerUtils.ToValidRenderingLayers(light.GetUniversalAdditionalLightData().renderingLayers);
					global::UnityEngine.LightBakingOutput bakingOutput = light.bakingOutput;
					AdditionalLightsShadowCasterPass additionalLightsShadowCasterPass = m_AdditionalLightsShadowCasterPass;
					int num5;
					bool flag;
					if (additionalLightsShadowCasterPass != null)
					{
						num5 = additionalLightsShadowCasterPass.GetShadowLightIndexFromLightIndex(num4);
						flag = (uint)num5 >> 31 != 0;
					}
					else
					{
						flag = true;
						num5 = -1;
					}
					bool hasSoftShadows;
					if ((bool)light && light.shadows != global::UnityEngine.LightShadows.None)
					{
						SetAdditionalLightsShadowsKeyword(ref cmd2, ref renderingData, !flag);
						hasSoftShadows = !flag && renderingData.shadowData.supportsSoftShadows && light.shadows == global::UnityEngine.LightShadows.Soft;
					}
					else
					{
						SetAdditionalLightsShadowsKeyword(ref cmd2, ref renderingData, hasDeferredShadows: false);
						hasSoftShadows = false;
					}
					global::UnityEngine.Rendering.Universal.ShadowUtils.SetPerLightSoftShadowKeyword(cmd, hasSoftShadows);
					global::UnityEngine.Rendering.Universal.LightCookieManager lightCookieManager = m_LightCookieManager;
					if (lightCookieManager != null)
					{
						int lightCookieShaderDataIndex = lightCookieManager.GetLightCookieShaderDataIndex(num4);
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_LIGHT_COOKIES", (uint)lightCookieShaderDataIndex >> 31 == 0);
						cmd.SetGlobalInt(ShaderConstants._CookieLightIndex, lightCookieShaderDataIndex);
					}
					cmd.SetGlobalVector(ShaderConstants._LightPosWS, lightPos);
					cmd.SetGlobalVector(ShaderConstants._LightColor, lightColor);
					cmd.SetGlobalVector(ShaderConstants._LightAttenuation, lightAttenuation);
					cmd.SetGlobalVector(ShaderConstants._LightOcclusionProbInfo, lightOcclusionProbeChannel);
					cmd.SetGlobalInt(ShaderConstants._LightFlags, (((bakingOutput.lightmapBakeType == global::UnityEngine.LightmapBakeType.Mixed) ? 1 : 0) & 1) << 2);
					cmd.SetGlobalInt(ShaderConstants._ShadowLightIndex, num5);
					cmd.SetGlobalInt(ShaderConstants._LightLayerMask, (int)value);
					global::UnityEngine.Mesh sphereMesh = m_SphereMesh;
					int[] stencilDeferredPasses = m_StencilDeferredPasses;
					cmd.DrawMesh(sphereMesh, matrix, m_StencilDeferredMaterial, 0, stencilDeferredPasses[0]);
					global::UnityEngine.Mesh sphereMesh2 = m_SphereMesh;
					int[] stencilDeferredPasses2 = m_StencilDeferredPasses;
					cmd.DrawMesh(sphereMesh2, matrix, m_StencilDeferredMaterial, 0, stencilDeferredPasses2[1]);
					global::UnityEngine.Mesh sphereMesh3 = m_SphereMesh;
					int[] stencilDeferredPasses3 = m_StencilDeferredPasses;
					cmd.DrawMesh(sphereMesh3, matrix, m_StencilDeferredMaterial, 0, stencilDeferredPasses3[2]);
					if (num3 + 1L >= ((global::Unity.Collections.NativeArray<ushort>)m_stencilVisLights).Length)
					{
						break;
					}
					num3++;
				}
				cmd.DisableShaderKeyword("_POINT");
			}
			else
			{
				cmd.DisableShaderKeyword("_POINT");
			}
		}

		private unsafe void RenderStencilSpotLights(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights)
		{
			if (m_HemisphereMesh == null)
			{
				m_HemisphereMesh = CreateHemisphereMesh();
			}
			cmd.EnableShaderKeyword("_SPOT");
			ushort num = *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_stencilVisLightOffsets) + 0L * (long)(uint)sizeof(ushort));
			global::UnityEngine.Rendering.CommandBuffer cmd2;
			if (((global::Unity.Collections.NativeArray<ushort>)m_stencilVisLights).Length <= num)
			{
				cmd2 = cmd;
			}
			else
			{
				long num2 = num;
				cmd2 = cmd;
				float sine = default;
				float cosine = default;
				while (true)
				{
					ushort num3 = *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_stencilVisLights) + (num2 & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort));
					ref global::UnityEngine.Rendering.VisibleLight reference = ref visibleLights.UnsafeElementAtMutable(num3);
					if (reference.lightType != global::UnityEngine.LightType.Spot)
					{
						break;
					}
					global::UnityEngine.Light light = reference.light;
					global::ReSekai.Decompiler.NativeImports.sincosf(reference.spotAngle * ((float)3.141592653589793 / 180f) * 0.5f, ref sine, ref cosine);
					float num4 = kStencilShapeGuard;
					global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.InitializeLightConstants_Common(visibleLights, num3, out var lightPos, out var lightColor, out var lightAttenuation, out var lightSpotDir, out var lightOcclusionProbeChannel);
					uint value = global::UnityEngine.Rendering.Universal.RenderingLayerUtils.ToValidRenderingLayers(light.GetUniversalAdditionalLightData().renderingLayers);
					global::UnityEngine.LightBakingOutput bakingOutput = light.bakingOutput;
					AdditionalLightsShadowCasterPass additionalLightsShadowCasterPass = m_AdditionalLightsShadowCasterPass;
					int num5;
					bool flag;
					if (additionalLightsShadowCasterPass != null)
					{
						num5 = additionalLightsShadowCasterPass.GetShadowLightIndexFromLightIndex(num3);
						flag = (uint)num5 >> 31 != 0;
					}
					else
					{
						flag = true;
						num5 = -1;
					}
					bool hasSoftShadows;
					if ((bool)light && light.shadows != global::UnityEngine.LightShadows.None)
					{
						SetAdditionalLightsShadowsKeyword(ref cmd2, ref renderingData, !flag);
						if (!flag && renderingData.shadowData.supportsSoftShadows)
						{
							hasSoftShadows = light.shadows == global::UnityEngine.LightShadows.Soft;
							goto IL_0379;
						}
					}
					else
					{
						SetAdditionalLightsShadowsKeyword(ref cmd2, ref renderingData, hasDeferredShadows: false);
					}
					hasSoftShadows = false;
					IL_0379:
					global::UnityEngine.Rendering.Universal.ShadowUtils.SetPerLightSoftShadowKeyword(cmd2, hasSoftShadows);
					global::UnityEngine.Rendering.Universal.LightCookieManager lightCookieManager = m_LightCookieManager;
					if (lightCookieManager != null)
					{
						int lightCookieShaderDataIndex = lightCookieManager.GetLightCookieShaderDataIndex(num3);
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd2, "_LIGHT_COOKIES", (uint)lightCookieShaderDataIndex >> 31 == 0);
						int cookieLightIndex = ShaderConstants._CookieLightIndex;
						cmd2.SetGlobalInt(cookieLightIndex, lightCookieShaderDataIndex);
					}
					int spotLightScale = ShaderConstants._SpotLightScale;
					float range = reference.range;
					cmd2.SetGlobalVector(spotLightScale, new global::UnityEngine.Vector4
					{
						x = sine,
						y = sine,
						z = 1f - cosine,
						w = range
					});
					int spotLightBias = ShaderConstants._SpotLightBias;
					cmd2.SetGlobalVector(spotLightBias, new global::UnityEngine.Vector4
					{
						z = cosine
					});
					int spotLightGuard = ShaderConstants._SpotLightGuard;
					float range2 = reference.range;
					global::UnityEngine.Rendering.CommandBuffer commandBuffer = cmd2;
					global::UnityEngine.Vector4 value2 = default;
					float num11;
					if (!(sine < global::System.BitConverter.Int32BitsToSingle(0)))
					{
						float num6 = sine;
						float num7 = 1f;
						float num8 = num6;
						uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
						uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
						num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
					}
					else
					{
						num11 = 0f;
					}
					value2.x = num11 * (num4 + -1f) + 1f;
					float num17;
					if (!(sine < global::System.BitConverter.Int32BitsToSingle(0)))
					{
						float num12 = sine;
						float num13 = 1f;
						float num14 = num12;
						uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
						uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
						num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
					}
					else
					{
						num17 = 0f;
					}
					value2.y = num17 * (num4 + -1f) + 1f;
					float num23;
					if (!(sine < global::System.BitConverter.Int32BitsToSingle(0)))
					{
						float num18 = sine;
						float num19 = 1f;
						float num20 = num18;
						uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
						uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
						num23 = ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 < num19)) ? num19 : num20))))));
					}
					else
					{
						num23 = 0f;
					}
					value2.z = num23 * (num4 + -1f) + 1f;
					value2.w = cosine * range2;
					commandBuffer.SetGlobalVector(spotLightGuard, value2);
					int lightPosWS = ShaderConstants._LightPosWS;
					cmd2.SetGlobalVector(lightPosWS, lightPos);
					int lightColor2 = ShaderConstants._LightColor;
					cmd2.SetGlobalVector(lightColor2, lightColor);
					int lightAttenuation2 = ShaderConstants._LightAttenuation;
					cmd2.SetGlobalVector(lightAttenuation2, lightAttenuation);
					int lightDirection = ShaderConstants._LightDirection;
					cmd2.SetGlobalVector(lightDirection, new global::UnityEngine.Vector4
					{
						x = lightSpotDir.x,
						y = lightSpotDir.y,
						z = lightSpotDir.z
					});
					int lightOcclusionProbInfo = ShaderConstants._LightOcclusionProbInfo;
					cmd2.SetGlobalVector(lightOcclusionProbInfo, lightOcclusionProbeChannel);
					int lightFlags = ShaderConstants._LightFlags;
					cmd2.SetGlobalInt(lightFlags, (((bakingOutput.lightmapBakeType == global::UnityEngine.LightmapBakeType.Mixed) ? 1 : 0) & 1) << 2);
					int shadowLightIndex = ShaderConstants._ShadowLightIndex;
					cmd2.SetGlobalInt(shadowLightIndex, num5);
					int lightLayerMask = ShaderConstants._LightLayerMask;
					cmd2.SetGlobalInt(lightLayerMask, (int)value);
					global::UnityEngine.Mesh hemisphereMesh = m_HemisphereMesh;
					global::UnityEngine.Matrix4x4 localToWorldMatrix = reference.localToWorldMatrix;
					int[] stencilDeferredPasses = m_StencilDeferredPasses;
					global::UnityEngine.Material stencilDeferredMaterial = m_StencilDeferredMaterial;
					int shaderPass = stencilDeferredPasses[0];
					cmd2.DrawMesh(hemisphereMesh, localToWorldMatrix, stencilDeferredMaterial, 0, shaderPass);
					global::UnityEngine.Mesh hemisphereMesh2 = m_HemisphereMesh;
					global::UnityEngine.Matrix4x4 localToWorldMatrix2 = reference.localToWorldMatrix;
					int[] stencilDeferredPasses2 = m_StencilDeferredPasses;
					int num24 = stencilDeferredPasses2.Length;
					global::UnityEngine.Material stencilDeferredMaterial2 = m_StencilDeferredMaterial;
					int shaderPass2 = stencilDeferredPasses2[1];
					cmd2.DrawMesh(hemisphereMesh2, localToWorldMatrix2, stencilDeferredMaterial2, 0, shaderPass2);
					global::UnityEngine.Mesh hemisphereMesh3 = m_HemisphereMesh;
					global::UnityEngine.Matrix4x4 localToWorldMatrix3 = reference.localToWorldMatrix;
					int[] stencilDeferredPasses3 = m_StencilDeferredPasses;
					int num25 = stencilDeferredPasses3.Length;
					global::UnityEngine.Material stencilDeferredMaterial3 = m_StencilDeferredMaterial;
					int shaderPass3 = stencilDeferredPasses3[2];
					cmd2.DrawMesh(hemisphereMesh3, localToWorldMatrix3, stencilDeferredMaterial3, 0, shaderPass3);
					if (num2 + 1L >= ((global::Unity.Collections.NativeArray<ushort>)m_stencilVisLights).Length)
					{
						break;
					}
					num2++;
				}
			}
			cmd2.DisableShaderKeyword("_SPOT");
		}

		private void RenderSSAOBeforeShading(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (m_FullscreenMesh == null)
			{
				m_FullscreenMesh = CreateFullscreenMesh();
			}
			global::UnityEngine.Mesh fullscreenMesh = m_FullscreenMesh;
			global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
			int[] stencilDeferredPasses = m_StencilDeferredPasses;
			int num = stencilDeferredPasses.Length;
			cmd.DrawMesh(fullscreenMesh, identity, m_StencilDeferredMaterial, 0, stencilDeferredPasses[7]);
		}

		private void RenderFog(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (!global::UnityEngine.RenderSettings.fog || renderingData.cameraData.camera.orthographic)
			{
				return;
			}
			if (m_FullscreenMesh == null)
			{
				m_FullscreenMesh = CreateFullscreenMesh();
			}
			global::UnityEngine.Rendering.ProfilingSampler profilingSamplerDeferredFogPass = m_ProfilingSamplerDeferredFogPass;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd, profilingSamplerDeferredFogPass);
			global::UnityEngine.Mesh fullscreenMesh = m_FullscreenMesh;
			try
			{
				global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
				int[] stencilDeferredPasses = m_StencilDeferredPasses;
				int num = stencilDeferredPasses.Length;
				cmd.DrawMesh(fullscreenMesh, identity, m_StencilDeferredMaterial, 0, stencilDeferredPasses[6]);
			}
			finally
			{
				profilingScope.Dispose();
			}
		}

		private void InitStencilDeferredMaterial()
		{
			if (m_StencilDeferredMaterial == null)
			{
				return;
			}
			for (long num = 0L; num < k_StencilDeferredPassNames.Length; num++)
			{
				global::UnityEngine.Material stencilDeferredMaterial = m_StencilDeferredMaterial;
				int[] stencilDeferredPasses = m_StencilDeferredPasses;
				string[] array = k_StencilDeferredPassNames;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (stencilDeferredMaterial is null)
				{
					throw new global::System.NullReferenceException();
				}
				stencilDeferredPasses[(nint)num] = stencilDeferredMaterial.FindPass(array[(nint)num]);
			}
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._StencilRef, 0f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._StencilReadMask, 96f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._StencilWriteMask, 16f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._LitPunctualStencilRef, 48f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._LitPunctualStencilReadMask, 112f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._LitPunctualStencilWriteMask, 16f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._SimpleLitPunctualStencilRef, 80f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._SimpleLitPunctualStencilReadMask, 112f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._SimpleLitPunctualStencilWriteMask, 16f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._LitDirStencilRef, 32f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._LitDirStencilReadMask, 96f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._LitDirStencilWriteMask, 0f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._SimpleLitDirStencilRef, 64f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._SimpleLitDirStencilReadMask, 96f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._SimpleLitDirStencilWriteMask, 0f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._ClearStencilRef, 0f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._ClearStencilReadMask, 96f);
			m_StencilDeferredMaterial.SetFloat(ShaderConstants._ClearStencilWriteMask, 96f);
		}

		private static global::UnityEngine.Mesh CreateSphereMesh()
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[42];
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = new global::UnityEngine.Vector3
			{
				z = -1.07f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				x = 0.174f,
				y = -0.535f,
				z = -0.91f
			};
			array[2] = new global::UnityEngine.Vector3
			{
				x = -0.455f,
				y = -0.331f,
				z = -0.91f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Vector3
			{
				x = 0.562f,
				z = -0.91f
			};
			array[4] = new global::UnityEngine.Vector3
			{
				x = -0.455f,
				y = 0.331f,
				z = -0.91f
			};
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new global::UnityEngine.Vector3
			{
				x = 0.174f,
				y = 0.535f,
				z = -0.91f
			};
			if (6u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[6] = new global::UnityEngine.Vector3
			{
				x = -0.281f,
				y = -0.865f,
				z = -0.562f
			};
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = new global::UnityEngine.Vector3
			{
				x = 0.736f,
				y = -0.535f,
				z = -0.562f
			};
			if (8u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[8] = new global::UnityEngine.Vector3
			{
				x = 0.296f,
				y = -0.91f,
				z = -0.468f
			};
			if (num == 9)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[9] = new global::UnityEngine.Vector3
			{
				x = -0.91f,
				z = -0.562f
			};
			if (10u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[10] = new global::UnityEngine.Vector3
			{
				x = -0.774f,
				y = -0.562f,
				z = -0.478f
			};
			if (num == 11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[11] = new global::UnityEngine.Vector3
			{
				y = -1.07f
			};
			array[12] = new global::UnityEngine.Vector3
			{
				x = -0.629f,
				y = -0.865f
			};
			if (num == 13)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[13] = new global::UnityEngine.Vector3
			{
				x = 0.629f,
				y = -0.865f
			};
			array[14] = new global::UnityEngine.Vector3
			{
				x = -1.017f,
				y = -0.331f
			};
			if (num == 15)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[15] = new global::UnityEngine.Vector3
			{
				x = 0.957f,
				z = -0.478f
			};
			if (16u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[16] = new global::UnityEngine.Vector3
			{
				x = 0.736f,
				y = 0.535f,
				z = -0.562f
			};
			if (num == 17)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[17] = new global::UnityEngine.Vector3
			{
				x = 1.017f,
				y = -0.331f
			};
			array[18] = new global::UnityEngine.Vector3
			{
				x = 1.017f,
				y = 0.331f
			};
			if (num == 19)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[19] = new global::UnityEngine.Vector3
			{
				x = -0.296f,
				y = -0.91f,
				z = 0.478f
			};
			if (20u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[20] = new global::UnityEngine.Vector3
			{
				x = 0.281f,
				y = -0.865f,
				z = 0.562f
			};
			if (num == 21)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[21] = new global::UnityEngine.Vector3
			{
				x = 0.774f,
				y = -0.562f,
				z = 0.478f
			};
			if (22u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[22] = new global::UnityEngine.Vector3
			{
				x = -0.736f,
				y = -0.535f,
				z = 0.562f
			};
			if (num == 23)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[23] = new global::UnityEngine.Vector3
			{
				x = 0.91f,
				z = 0.562f
			};
			if (24u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[24] = new global::UnityEngine.Vector3
			{
				x = 0.455f,
				y = -0.331f,
				z = 0.91f
			};
			if (num == 25)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[25] = new global::UnityEngine.Vector3
			{
				x = -0.174f,
				y = -0.535f,
				z = 0.91f
			};
			array[26] = new global::UnityEngine.Vector3
			{
				x = 0.629f,
				y = 0.865f
			};
			if (num == 27)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[27] = new global::UnityEngine.Vector3
			{
				x = 0.774f,
				y = 0.562f,
				z = 0.478f
			};
			if (28u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[28] = new global::UnityEngine.Vector3
			{
				x = 0.455f,
				y = 0.331f,
				z = 0.91f
			};
			if (num == 29)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[29] = new global::UnityEngine.Vector3
			{
				z = 1.07f
			};
			if (30u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[30] = new global::UnityEngine.Vector3
			{
				x = -0.562f,
				z = 0.91f
			};
			if (num == 31)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[31] = new global::UnityEngine.Vector3
			{
				x = -0.957f,
				z = 0.478f
			};
			if (32u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[32] = new global::UnityEngine.Vector3
			{
				x = 0.281f,
				y = 0.865f,
				z = 0.562f
			};
			if (num == 33)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[33] = new global::UnityEngine.Vector3
			{
				x = -0.174f,
				y = 0.535f,
				z = 0.91f
			};
			if (34u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[34] = new global::UnityEngine.Vector3
			{
				x = 0.296f,
				y = 0.91f,
				z = -0.478f
			};
			if (num == 35)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[35] = new global::UnityEngine.Vector3
			{
				x = -1.017f,
				y = 0.331f
			};
			if (36u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[36] = new global::UnityEngine.Vector3
			{
				x = -0.736f,
				y = 0.535f,
				z = 0.562f
			};
			if (num == 37)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[37] = new global::UnityEngine.Vector3
			{
				x = -0.296f,
				y = 0.91f,
				z = 0.478f
			};
			array[38] = new global::UnityEngine.Vector3
			{
				y = 1.07f
			};
			if (num == 39)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[39] = new global::UnityEngine.Vector3
			{
				x = -0.281f,
				y = 0.865f,
				z = -0.562f
			};
			if (40u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[40] = new global::UnityEngine.Vector3
			{
				x = -0.774f,
				y = 0.562f,
				z = -0.478f
			};
			if (num == 41)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[41] = new global::UnityEngine.Vector3
			{
				x = -0.629f,
				y = 0.865f
			};
			int[] triangles = new int[240]
			{
				0, 1, 2, 0, 3, 1, 2, 4, 0, 0,
				5, 3, 0, 4, 5, 1, 6, 2, 3, 7,
				1, 1, 8, 6, 1, 7, 8, 9, 4, 2,
				2, 6, 10, 10, 9, 2, 8, 11, 6, 6,
				12, 10, 11, 12, 6, 7, 13, 8, 8, 13,
				11, 10, 14, 9, 10, 12, 14, 3, 15, 7,
				5, 16, 3, 3, 16, 15, 15, 17, 7, 17,
				13, 7, 16, 18, 15, 15, 18, 17, 11, 19,
				12, 13, 20, 11, 11, 20, 19, 17, 21, 13,
				13, 21, 20, 12, 19, 22, 12, 22, 14, 17,
				23, 21, 18, 23, 17, 21, 24, 20, 23, 24,
				21, 20, 25, 19, 19, 25, 22, 24, 25, 20,
				26, 18, 16, 18, 27, 23, 26, 27, 18, 28,
				24, 23, 27, 28, 23, 24, 29, 25, 28, 29,
				24, 25, 30, 22, 25, 29, 30, 14, 22, 31,
				22, 30, 31, 32, 28, 27, 26, 32, 27, 33,
				29, 28, 30, 29, 33, 33, 28, 32, 34, 26,
				16, 5, 34, 16, 14, 31, 35, 14, 35, 9,
				31, 30, 36, 30, 33, 36, 35, 31, 36, 37,
				33, 32, 36, 33, 37, 38, 32, 26, 34, 38,
				26, 38, 37, 32, 5, 39, 34, 39, 38, 34,
				4, 39, 5, 9, 40, 4, 9, 35, 40, 4,
				40, 39, 35, 36, 41, 41, 36, 37, 41, 37,
				38, 40, 35, 41, 40, 41, 39, 41, 38, 39
			};
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			mesh.indexFormat = global::UnityEngine.Rendering.IndexFormat.UInt16;
			mesh.vertices = array;
			mesh.triangles = triangles;
			return mesh;
		}

		private static global::UnityEngine.Mesh CreateHemisphereMesh()
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[42];
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = default;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				x = 1f
			};
			array[2] = new global::UnityEngine.Vector3
			{
				x = 0.92388f,
				y = 0.382683f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Vector3
			{
				x = 0.707107f,
				y = 0.707107f
			};
			array[4] = new global::UnityEngine.Vector3
			{
				x = 0.382683f,
				y = 0.92388f
			};
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new global::UnityEngine.Vector3
			{
				x = -0f,
				y = 1f
			};
			array[6] = new global::UnityEngine.Vector3
			{
				x = -0.382684f,
				y = 0.92388f
			};
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = new global::UnityEngine.Vector3
			{
				x = -0.707107f,
				y = 0.707107f
			};
			array[8] = new global::UnityEngine.Vector3
			{
				x = -0.92388f,
				y = 0.382683f
			};
			if (num == 9)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[9] = new global::UnityEngine.Vector3
			{
				x = -1f,
				y = -0f
			};
			array[10] = new global::UnityEngine.Vector3
			{
				x = -0.92388f,
				y = -0.382683f
			};
			if (num == 11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[11] = new global::UnityEngine.Vector3
			{
				x = -0.707107f,
				y = -0.707107f
			};
			array[12] = new global::UnityEngine.Vector3
			{
				x = -0.382683f,
				y = -0.92388f
			};
			if (num == 13)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[13] = new global::UnityEngine.Vector3
			{
				y = -1f
			};
			array[14] = new global::UnityEngine.Vector3
			{
				x = 0.382684f,
				y = -0.923879f
			};
			if (num == 15)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[15] = new global::UnityEngine.Vector3
			{
				x = 0.707107f,
				y = -0.707107f
			};
			array[16] = new global::UnityEngine.Vector3
			{
				x = 0.92388f,
				y = -0.382683f
			};
			if (num == 17)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[17] = new global::UnityEngine.Vector3
			{
				z = 1f
			};
			if (18u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[18] = new global::UnityEngine.Vector3
			{
				x = 0.707107f,
				z = 0.707107f
			};
			if (num == 19)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[19] = new global::UnityEngine.Vector3
			{
				y = -0.707107f,
				z = 0.707107f
			};
			if (20u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[20] = new global::UnityEngine.Vector3
			{
				y = 0.707107f,
				z = 0.707107f
			};
			if (num == 21)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[21] = new global::UnityEngine.Vector3
			{
				x = -0.707107f,
				z = 0.707107f
			};
			if (22u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[22] = new global::UnityEngine.Vector3
			{
				x = 0.816497f,
				y = -0.408248f,
				z = 0.408248f
			};
			if (num == 23)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[23] = new global::UnityEngine.Vector3
			{
				x = 0.408248f,
				y = -0.408248f,
				z = 0.816497f
			};
			if (24u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[24] = new global::UnityEngine.Vector3
			{
				x = 0.408248f,
				y = -0.816497f,
				z = 0.408248f
			};
			if (num == 25)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[25] = new global::UnityEngine.Vector3
			{
				x = 0.408248f,
				y = 0.816497f,
				z = 0.408248f
			};
			if (26u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[26] = new global::UnityEngine.Vector3
			{
				x = 0.408248f,
				y = 0.408248f,
				z = 0.816497f
			};
			if (num == 27)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[27] = new global::UnityEngine.Vector3
			{
				x = 0.816497f,
				y = 0.408248f,
				z = 0.408248f
			};
			if (28u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[28] = new global::UnityEngine.Vector3
			{
				x = -0.816497f,
				y = 0.408248f,
				z = 0.408248f
			};
			if (num == 29)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[29] = new global::UnityEngine.Vector3
			{
				x = -0.408248f,
				y = 0.408248f,
				z = 0.816497f
			};
			if (30u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[30] = new global::UnityEngine.Vector3
			{
				x = -0.408248f,
				y = 0.816497f,
				z = 0.408248f
			};
			if (num == 31)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[31] = new global::UnityEngine.Vector3
			{
				x = -0.408248f,
				y = -0.816497f,
				z = 0.408248f
			};
			if (32u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[32] = new global::UnityEngine.Vector3
			{
				x = -0.408248f,
				y = -0.408248f,
				z = 0.816497f
			};
			if (num == 33)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[33] = new global::UnityEngine.Vector3
			{
				x = -0.816497f,
				y = -0.408248f,
				z = 0.408248f
			};
			if (34u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[34] = new global::UnityEngine.Vector3
			{
				y = -0.92388f,
				z = 0.382683f
			};
			if (num == 35)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[35] = new global::UnityEngine.Vector3
			{
				x = 0.92388f,
				z = 0.382683f
			};
			if (36u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[36] = new global::UnityEngine.Vector3
			{
				y = -0.382683f,
				z = 0.92388f
			};
			if (num == 37)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[37] = new global::UnityEngine.Vector3
			{
				x = 0.382683f,
				z = 0.92388f
			};
			if (38u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[38] = new global::UnityEngine.Vector3
			{
				y = 0.92388f,
				z = 0.382683f
			};
			if (num == 39)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[39] = new global::UnityEngine.Vector3
			{
				y = 0.382683f,
				z = 0.92388f
			};
			if (40u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[40] = new global::UnityEngine.Vector3
			{
				x = -0.92388f,
				z = 0.382683f
			};
			if (num == 41)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[41] = new global::UnityEngine.Vector3
			{
				x = -0.382683f,
				z = 0.92388f
			};
			int[] triangles = new int[240]
			{
				0, 2, 1, 0, 3, 2, 0, 4, 3, 0,
				5, 4, 0, 6, 5, 0, 7, 6, 0, 8,
				7, 0, 9, 8, 0, 10, 9, 0, 11, 10,
				0, 12, 11, 0, 13, 12, 0, 14, 13, 0,
				15, 14, 0, 16, 15, 0, 1, 16, 22, 23,
				24, 25, 26, 27, 28, 29, 30, 31, 32, 33,
				14, 24, 34, 35, 22, 16, 36, 23, 37, 2,
				27, 35, 38, 25, 4, 37, 26, 39, 6, 30,
				38, 40, 28, 8, 39, 29, 41, 10, 33, 40,
				34, 31, 12, 41, 32, 36, 15, 22, 24, 18,
				23, 22, 19, 24, 23, 3, 25, 27, 20, 26,
				25, 18, 27, 26, 7, 28, 30, 21, 29, 28,
				20, 30, 29, 11, 31, 33, 19, 32, 31, 21,
				33, 32, 13, 14, 34, 15, 24, 14, 19, 34,
				24, 1, 35, 16, 18, 22, 35, 15, 16, 22,
				17, 36, 37, 19, 23, 36, 18, 37, 23, 1,
				2, 35, 3, 27, 2, 18, 35, 27, 5, 38,
				4, 20, 25, 38, 3, 4, 25, 17, 37, 39,
				18, 26, 37, 20, 39, 26, 5, 6, 38, 7,
				30, 6, 20, 38, 30, 9, 40, 8, 21, 28,
				40, 7, 8, 28, 17, 39, 41, 20, 29, 39,
				21, 41, 29, 9, 10, 40, 11, 33, 10, 21,
				40, 33, 13, 34, 12, 19, 31, 34, 11, 12,
				31, 17, 41, 36, 21, 32, 41, 19, 36, 32
			};
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			mesh.indexFormat = global::UnityEngine.Rendering.IndexFormat.UInt16;
			mesh.vertices = array;
			mesh.triangles = triangles;
			return mesh;
		}

		private static global::UnityEngine.Mesh CreateFullscreenMesh()
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[3];
			int num = array.Length;
			array[0] = new global::UnityEngine.Vector3
			{
				x = -1f,
				y = 1f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				x = -1f,
				y = -3f
			};
			array[2] = new global::UnityEngine.Vector3
			{
				x = 3f,
				y = 1f
			};
			int[] array2 = new int[3];
			int num2 = array2.Length;
			array2[1] = 1;
			array2[2] = 2;
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			mesh.indexFormat = global::UnityEngine.Rendering.IndexFormat.UInt16;
			mesh.vertices = array;
			mesh.triangles = array2;
			return mesh;
		}
	}
}
