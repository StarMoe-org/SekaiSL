using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	public sealed class UniversalRenderer : ScriptableRenderer
	{
		private static class Profiling
		{
			private const string k_Name = "UniversalRenderer";

			public static readonly global::UnityEngine.Rendering.ProfilingSampler createCameraRenderTarget = new global::UnityEngine.Rendering.ProfilingSampler("UniversalRenderer.CreateCameraRenderTarget");
		}

		private struct RenderPassInputSummary
		{
			internal bool requiresDepthTexture;

			internal bool requiresDepthPrepass;

			internal bool requiresNormalsTexture;

			internal bool requiresColorTexture;

			internal bool requiresColorTextureCreated;

			internal bool requiresMotionVectors;

			internal RenderPassEvent requiresDepthNormalAtEvent;

			internal RenderPassEvent requiresDepthTextureEarliestEvent;
		}

		internal class RenderGraphFrameResources
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle backBufferColor;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraColor;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepth;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle mainShadowsTexture;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle additionalShadowsTexture;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] gbuffer;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraOpaqueTexture;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthTexture;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraNormalsTexture;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle motionVectorColor;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle motionVectorDepth;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle internalColorLut;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle overlayUITexture;
		}

		private const global::UnityEngine.Experimental.Rendering.GraphicsFormat k_DepthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.D24_UNorm_S8_UInt;

		private const int k_DepthBufferBits = 24;

		private const int k_FinalBlitPassQueueOffset = 1;

		private const int k_AfterFinalBlitPassQueueOffset = 2;

		private const string FinalBlitDynamicResolutionImageCamera = "FinalBlitDynamicResolutionImageCamera";

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> k_DepthNormalsOnly;

		private bool m_Clustering;

		private global::UnityEngine.Rendering.Universal.Internal.DepthOnlyPass m_DepthPrepass;

		private global::UnityEngine.Rendering.Universal.Internal.DepthNormalOnlyPass m_DepthNormalPrepass;

		private global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass m_PrimedDepthCopyPass;

		private MotionVectorRenderPass m_MotionVectorPass;

		private global::UnityEngine.Rendering.Universal.Internal.MainLightShadowCasterPass m_MainLightShadowCasterPass;

		private global::UnityEngine.Rendering.Universal.Internal.AdditionalLightsShadowCasterPass m_AdditionalLightsShadowCasterPass;

		private global::UnityEngine.Rendering.Universal.Internal.GBufferPass m_GBufferPass;

		private global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass m_GBufferCopyDepthPass;

		private global::UnityEngine.Rendering.Universal.Internal.DeferredPass m_DeferredPass;

		private global::UnityEngine.Rendering.Universal.Internal.DrawObjectsPass m_RenderOpaqueForwardOnlyPass;

		private global::UnityEngine.Rendering.Universal.Internal.DrawObjectsPass m_RenderOpaqueForwardPass;

		private global::UnityEngine.Rendering.Universal.Internal.DrawObjectsWithRenderingLayersPass m_RenderOpaqueForwardWithRenderingLayersPass;

		private DrawSkyboxPass m_DrawSkyboxPass;

		private global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass m_CopyDepthPass;

		private global::UnityEngine.Rendering.Universal.Internal.CopyColorPass m_CopyColorPass;

		private TransparentSettingsPass m_TransparentSettingsPass;

		private global::UnityEngine.Rendering.Universal.Internal.DrawObjectsPass m_RenderTransparentForwardPass;

		private InvokeOnRenderObjectCallbackPass m_OnRenderObjectCallbackPass;

		private global::UnityEngine.Rendering.Universal.Internal.FinalBlitPass m_FinalBlitPass;

		private CapturePass m_CapturePass;

		private XROcclusionMeshPass m_XROcclusionMeshPass;

		private global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass m_XRCopyDepthPass;

		private DrawScreenSpaceUIPass m_DrawOffscreenUIPass;

		private DrawScreenSpaceUIPass m_DrawOverlayUIPass;

		internal global::UnityEngine.Rendering.Universal.Internal.RenderTargetBufferSystem m_ColorBufferSystem;

		internal global::UnityEngine.Rendering.RTHandle m_ActiveCameraColorAttachment;

		private global::UnityEngine.Rendering.RTHandle m_ColorFrontBuffer;

		internal global::UnityEngine.Rendering.RTHandle m_ActiveCameraDepthAttachment;

		internal global::UnityEngine.Rendering.RTHandle m_CameraDepthAttachment;

		private global::UnityEngine.Rendering.RTHandle m_XRTargetHandleAlias;

		internal global::UnityEngine.Rendering.RTHandle m_DepthTexture;

		private global::UnityEngine.Rendering.RTHandle m_NormalsTexture;

		private global::UnityEngine.Rendering.RTHandle m_DecalLayersTexture;

		private global::UnityEngine.Rendering.RTHandle m_OpaqueColor;

		private global::UnityEngine.Rendering.RTHandle m_MotionVectorColor;

		private global::UnityEngine.Rendering.RTHandle m_MotionVectorDepth;

		private global::UnityEngine.Rendering.Universal.Internal.ForwardLights m_ForwardLights;

		private global::UnityEngine.Rendering.Universal.Internal.DeferredLights m_DeferredLights;

		private RenderingMode m_RenderingMode;

		private DepthPrimingMode m_DepthPrimingMode;

		private CopyDepthMode m_CopyDepthMode;

		private bool m_DepthPrimingRecommended;

		private global::UnityEngine.Rendering.StencilState m_DefaultStencilState;

		private LightCookieManager m_LightCookieManager;

		private IntermediateTextureMode m_IntermediateTextureMode;

		private bool m_VulkanEnablePreTransform;

		private global::UnityEngine.Material m_BlitMaterial;

		private global::UnityEngine.Material m_BlitHDRMaterial;

		private global::UnityEngine.Material m_CopyDepthMaterial;

		private global::UnityEngine.Material m_SamplingMaterial;

		private global::UnityEngine.Material m_StencilDeferredMaterial;

		private global::UnityEngine.Material m_CameraMotionVecMaterial;

		private global::UnityEngine.Material m_ObjectMotionVecMaterial;

		private PostProcessPasses m_PostProcessPasses;

		private static global::UnityEngine.Rendering.RTHandle m_RenderGraphCameraColorHandle;

		private static global::UnityEngine.Rendering.RTHandle m_RenderGraphCameraDepthHandle;

		internal static global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle m_ActiveRenderGraphColor;

		internal static global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle m_ActiveRenderGraphDepth;

		internal bool m_TargetIsBackbuffer;

		internal RenderGraphFrameResources frameResources = new RenderGraphFrameResources();

		private static bool m_UseIntermediateTexture;

		internal RenderingMode renderingModeRequested => m_RenderingMode;

		internal RenderingMode renderingModeActual
		{
			get
			{
				RenderingMode renderingMode = m_RenderingMode;
				if (renderingMode == RenderingMode.Deferred)
				{
					if (!global::UnityEngine.GL.wireframe)
					{
						DebugHandler debugHandler = DebugHandler;
						if (debugHandler != null && debugHandler.IsActiveModeUnsupportedForDeferred)
						{
							renderingMode = RenderingMode.Forward;
						}
						else
						{
							global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights = m_DeferredLights;
							if (deferredLights == null)
							{
								return RenderingMode.Forward;
							}
							renderingMode = (deferredLights.IsRuntimeSupportedThisFrame() ? ((!m_DeferredLights.IsOverlay) ? m_RenderingMode : RenderingMode.Forward) : RenderingMode.Forward);
						}
					}
					else
					{
						renderingMode = RenderingMode.Forward;
					}
				}
				return renderingMode;
			}
		}

		internal bool accurateGbufferNormals
		{
			get
			{
				global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights = m_DeferredLights;
				if (deferredLights != null)
				{
					return deferredLights.AccurateGbufferNormals;
				}
				return false;
			}
		}

		public DepthPrimingMode depthPrimingMode
		{
			get
			{
				return m_DepthPrimingMode;
			}
			set
			{
				m_DepthPrimingMode = value;
			}
		}

		internal global::UnityEngine.Rendering.Universal.Internal.ColorGradingLutPass colorGradingLutPass => ((PostProcessPasses)m_PostProcessPasses).colorGradingLutPass;

		internal PostProcessPass postProcessPass => ((PostProcessPasses)m_PostProcessPasses).postProcessPass;

		internal PostProcessPass finalPostProcessPass => ((PostProcessPasses)m_PostProcessPasses).finalPostProcessPass;

		internal global::UnityEngine.Rendering.RTHandle colorGradingLut => m_PostProcessPasses.m_ColorGradingLut;

		internal global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights => m_DeferredLights;

		public override int SupportedCameraStackingTypes()
		{
			RenderingMode renderingMode = m_RenderingMode;
			if ((uint)renderingMode <= 2u)
			{
				return renderingMode switch
				{
					RenderingMode.Forward => 3, 
					RenderingMode.Deferred => 1, 
					_ => 3, 
				};
			}
			return 0;
		}

		public UniversalRenderer(UniversalRendererData data)
			: base(data)
		{
			PlatformAutoDetect.Initialize();
			global::System.Func<global::UnityEngine.Experimental.Rendering.XRPassCreateInfo, global::UnityEngine.Experimental.Rendering.XRPass> passAllocator = XRPassUniversal.Create;
			XRSystemData.ShaderResources shaders = data.xrSystemData.shaders;
			global::UnityEngine.Experimental.Rendering.XRSystem.Initialize(passAllocator, shaders.xrOcclusionMeshPS, shaders.xrMirrorViewPS);
			m_BlitMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(data.shaders.coreBlitPS);
			m_BlitHDRMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(data.shaders.blitHDROverlay);
			m_CopyDepthMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(data.shaders.copyDepthPS);
			m_SamplingMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(data.shaders.samplingPS);
			m_StencilDeferredMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(data.shaders.stencilDeferredPS);
			m_CameraMotionVecMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(data.shaders.cameraMotionVector);
			m_ObjectMotionVecMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(data.shaders.objectMotionVector);
			StencilStateData defaultStencilState = data.defaultStencilState;
			m_DefaultStencilState = global::UnityEngine.Rendering.StencilState.defaultValue;
			bool overrideStencilState = defaultStencilState.overrideStencilState;
			m_DefaultStencilState.enabled = overrideStencilState;
			global::UnityEngine.Rendering.CompareFunction stencilCompareFunction = defaultStencilState.stencilCompareFunction;
			m_DefaultStencilState.SetCompareFunction(stencilCompareFunction);
			global::UnityEngine.Rendering.StencilOp passOperation = defaultStencilState.passOperation;
			m_DefaultStencilState.SetPassOperation(passOperation);
			global::UnityEngine.Rendering.StencilOp failOperation = defaultStencilState.failOperation;
			m_DefaultStencilState.SetFailOperation(failOperation);
			global::UnityEngine.Rendering.StencilOp zFailOperation = defaultStencilState.zFailOperation;
			m_DefaultStencilState.SetZFailOperation(zFailOperation);
			m_IntermediateTextureMode = data.intermediateTextureMode;
			UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
			if (asset is not null && asset.supportsLightCookies)
			{
				LightCookieManager.Settings settings = LightCookieManager.Settings.Create();
				UniversalRenderPipelineAsset asset2 = UniversalRenderPipeline.asset;
				if ((bool)asset2)
				{
					global::UnityEngine.Experimental.Rendering.GraphicsFormat additionalLightsCookieFormat = asset2.additionalLightsCookieFormat;
					global::UnityEngine.Vector2Int additionalLightsCookieResolution = asset2.additionalLightsCookieResolution;
					settings = new LightCookieManager.Settings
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
				LightCookieManager.Settings settings2 = settings;
				m_LightCookieManager = new LightCookieManager(ref settings2);
			}
			stripShadowsOffVariants = true;
			stripAdditionalLightOffVariants = true;
			bool isXRMobile = PlatformAutoDetect.isXRMobile;
			LightCookieManager lightCookieManager = m_LightCookieManager;
			stripAdditionalLightOffVariants = (byte)(sbyte)((isXRMobile ? 1u : 0u) ^ 1u) != 0;
			RenderingMode renderingMode = data.renderingMode;
			m_Clustering = renderingMode == RenderingMode.ForwardPlus;
			m_ForwardLights = new global::UnityEngine.Rendering.Universal.Internal.ForwardLights(new global::UnityEngine.Rendering.Universal.Internal.ForwardLights.InitParams
			{
				lightCookieManager = lightCookieManager,
				forwardPlus = (renderingMode == RenderingMode.ForwardPlus)
			});
			RenderingMode renderingMode2 = data.renderingMode;
			DepthPrimingMode depthPrimingMode = data.depthPrimingMode;
			m_RenderingMode = renderingMode2;
			m_DepthPrimingMode = depthPrimingMode;
			m_CopyDepthMode = data.copyDepthMode;
			bool flag = data.useNativeRenderPass;
			if (flag)
			{
				flag = global::UnityEngine.SystemInfo.graphicsDeviceType != global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2;
			}
			useRenderPassEnabled = flag;
			m_DepthPrimingRecommended = false;
			m_MainLightShadowCasterPass = new global::UnityEngine.Rendering.Universal.Internal.MainLightShadowCasterPass(RenderPassEvent.BeforeRenderingShadows);
			m_AdditionalLightsShadowCasterPass = new global::UnityEngine.Rendering.Universal.Internal.AdditionalLightsShadowCasterPass(RenderPassEvent.BeforeRenderingShadows);
			m_XROcclusionMeshPass = new XROcclusionMeshPass(RenderPassEvent.BeforeRenderingOpaques);
			m_XRCopyDepthPass = new global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass((RenderPassEvent)1002, m_CopyDepthMaterial);
			m_DepthPrepass = new global::UnityEngine.Rendering.Universal.Internal.DepthOnlyPass(RenderPassEvent.BeforeRenderingPrePasses, global::UnityEngine.Rendering.RenderQueueRange.opaque, data.opaqueLayerMask);
			m_DepthNormalPrepass = new global::UnityEngine.Rendering.Universal.Internal.DepthNormalOnlyPass(RenderPassEvent.BeforeRenderingPrePasses, global::UnityEngine.Rendering.RenderQueueRange.opaque, data.opaqueLayerMask);
			m_MotionVectorPass = new MotionVectorRenderPass(m_CameraMotionVecMaterial, m_ObjectMotionVecMaterial);
			RenderingMode renderingMode3 = m_RenderingMode;
			if ((renderingMode3 | RenderingMode.ForwardPlus) == RenderingMode.ForwardPlus)
			{
				m_PrimedDepthCopyPass = new global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass(RenderPassEvent.AfterRenderingPrePasses, m_CopyDepthMaterial, shouldClear: true);
				renderingMode3 = m_RenderingMode;
			}
			if (renderingMode3 == RenderingMode.Deferred)
			{
				global::UnityEngine.Material stencilDeferredMaterial = m_StencilDeferredMaterial;
				LightCookieManager lightCookieManager2 = m_LightCookieManager;
				m_DeferredLights = new global::UnityEngine.Rendering.Universal.Internal.DeferredLights(useNativeRenderPass: useRenderPassEnabled, initParams: new global::UnityEngine.Rendering.Universal.Internal.DeferredLights.InitParams
				{
					stencilDeferredMaterial = stencilDeferredMaterial,
					lightCookieManager = lightCookieManager2
				});
				m_DeferredLights.AccurateGbufferNormals = data.accurateGbufferNormals;
				m_GBufferPass = new global::UnityEngine.Rendering.Universal.Internal.GBufferPass(RenderPassEvent.BeforeRenderingGbuffer, global::UnityEngine.Rendering.RenderQueueRange.opaque, data.opaqueLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference, m_DeferredLights);
				global::UnityEngine.Rendering.StencilState stencilState = global::UnityEngine.Rendering.Universal.Internal.DeferredLights.OverwriteStencil(m_DefaultStencilState, 96);
				global::UnityEngine.Rendering.ShaderTagId[] array = new global::UnityEngine.Rendering.ShaderTagId[3];
				global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
				array[0] = new global::UnityEngine.Rendering.ShaderTagId("UniversalForwardOnly");
				global::UnityEngine.Rendering.ShaderTagId shaderTagId2 = default;
				array[1] = new global::UnityEngine.Rendering.ShaderTagId("SRPDefaultUnlit");
				global::UnityEngine.Rendering.ShaderTagId shaderTagId3 = default;
				array[2] = new global::UnityEngine.Rendering.ShaderTagId("LightweightForward");
				int stencilReference = defaultStencilState.stencilReference;
				m_GBufferCopyDepthPass = new global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass((RenderPassEvent)211, m_CopyDepthMaterial, shouldClear: true);
				m_DeferredPass = new global::UnityEngine.Rendering.Universal.Internal.DeferredPass(RenderPassEvent.BeforeRenderingDeferredLights, m_DeferredLights);
				m_RenderOpaqueForwardOnlyPass = new global::UnityEngine.Rendering.Universal.Internal.DrawObjectsPass("Render Opaques Forward Only", array, opaque: true, RenderPassEvent.BeforeRenderingOpaques, global::UnityEngine.Rendering.RenderQueueRange.opaque, data.opaqueLayerMask, stencilState, stencilReference);
			}
			m_RenderOpaqueForwardPass = new global::UnityEngine.Rendering.Universal.Internal.DrawObjectsPass(URPProfileId.DrawOpaqueObjects, opaque: true, RenderPassEvent.BeforeRenderingOpaques, global::UnityEngine.Rendering.RenderQueueRange.opaque, data.opaqueLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
			m_RenderOpaqueForwardWithRenderingLayersPass = new global::UnityEngine.Rendering.Universal.Internal.DrawObjectsWithRenderingLayersPass(URPProfileId.DrawOpaqueObjects, opaque: true, RenderPassEvent.BeforeRenderingOpaques, global::UnityEngine.Rendering.RenderQueueRange.opaque, data.opaqueLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
			CopyDepthMode copyDepthMode = m_CopyDepthMode;
			global::UnityEngine.Material copyDepthMaterial = m_CopyDepthMaterial;
			bool flag2 = RenderingUtils.MultisampleDepthResolveSupported();
			m_CopyDepthPass = new global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass((copyDepthMode != CopyDepthMode.AfterTransparents) ? RenderPassEvent.AfterRenderingSkybox : RenderPassEvent.AfterRenderingTransparents, copyDepthMaterial, shouldClear: true, copyToDepth: false, copyDepthMode == CopyDepthMode.AfterTransparents && flag2);
			m_DrawSkyboxPass = new DrawSkyboxPass(RenderPassEvent.BeforeRenderingSkybox);
			m_CopyColorPass = new global::UnityEngine.Rendering.Universal.Internal.CopyColorPass(RenderPassEvent.AfterRenderingSkybox, m_SamplingMaterial, m_BlitMaterial);
			m_TransparentSettingsPass = new TransparentSettingsPass(RenderPassEvent.BeforeRenderingTransparents, data.shadowTransparentReceive);
			m_RenderTransparentForwardPass = new global::UnityEngine.Rendering.Universal.Internal.DrawObjectsPass(URPProfileId.DrawTransparentObjects, opaque: false, RenderPassEvent.BeforeRenderingTransparents, global::UnityEngine.Rendering.RenderQueueRange.transparent, data.transparentLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
			m_OnRenderObjectCallbackPass = new InvokeOnRenderObjectCallbackPass(RenderPassEvent.BeforeRenderingPostProcessing);
			m_DrawOffscreenUIPass = new DrawScreenSpaceUIPass(RenderPassEvent.BeforeRenderingPostProcessing, renderOffscreen: true);
			m_DrawOverlayUIPass = new DrawScreenSpaceUIPass((RenderPassEvent)1002, renderOffscreen: false);
			PostProcessParams postProcessParams = PostProcessParams.Create();
			global::UnityEngine.Material blitMaterial = m_BlitMaterial;
			UniversalRenderPipelineAsset asset3 = UniversalRenderPipeline.asset;
			PostProcessParams postProcessParams2;
			if (!asset3)
			{
				postProcessParams2 = new PostProcessParams
				{
					blitMaterial = blitMaterial,
					requestHDRFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32
				};
			}
			else
			{
				global::UnityEngine.Experimental.Rendering.GraphicsFormat requestHDRFormat = UniversalRenderPipeline.MakeRenderTextureGraphicsFormat(asset3.supportsHDR, asset3.hdrColorBufferPrecision, needsAlpha: false);
				postProcessParams2 = new PostProcessParams
				{
					blitMaterial = blitMaterial,
					requestHDRFormat = requestHDRFormat
				};
			}
			PostProcessData postProcessData = data.postProcessData;
			PostProcessPasses postProcessPasses = default;
			m_PostProcessPasses = new PostProcessPasses(postProcessData, ref postProcessParams2);
			m_CapturePass = new CapturePass(RenderPassEvent.AfterRendering);
			m_FinalBlitPass = new global::UnityEngine.Rendering.Universal.Internal.FinalBlitPass((RenderPassEvent)1001, m_BlitMaterial, m_BlitHDRMaterial);
			m_ColorBufferSystem = new global::UnityEngine.Rendering.Universal.Internal.RenderTargetBufferSystem("_CameraColorAttachment");
			supportedRenderingFeatures = new RenderingFeatures();
			if (m_RenderingMode == RenderingMode.Deferred)
			{
				supportedRenderingFeatures.msaa = false;
				unsupportedGraphicsDeviceTypes = new global::UnityEngine.Rendering.GraphicsDeviceType[3]
				{
					global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLCore,
					global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2,
					global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3
				};
			}
			global::UnityEngine.Rendering.LensFlareCommonSRP.maxLensFlareWithOcclusionTemporalSample = 1;
			global::UnityEngine.Rendering.LensFlareCommonSRP.mergeNeeded = 0;
			global::UnityEngine.Rendering.LensFlareCommonSRP.Initialize();
			m_VulkanEnablePreTransform = global::UnityEngine.Rendering.GraphicsSettings.HasShaderDefine(global::UnityEngine.Rendering.BuiltinShaderDefine.UNITY_PRETRANSFORM_TO_DISPLAY_ORIENTATION);
		}

		protected override void Dispose(bool disposing)
		{
			m_ForwardLights.Cleanup();
			m_GBufferPass?.Dispose();
			m_PostProcessPasses.Dispose();
			m_FinalBlitPass?.Dispose();
			m_DrawOffscreenUIPass?.Dispose();
			m_DrawOverlayUIPass?.Dispose();
			m_XRTargetHandleAlias?.Release();
			ReleaseRenderTargets();
			base.Dispose(disposing: false);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_BlitMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_BlitHDRMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_CopyDepthMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_SamplingMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_StencilDeferredMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_CameraMotionVecMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_ObjectMotionVecMaterial);
			CleanupRenderGraphResources();
			global::UnityEngine.Rendering.LensFlareCommonSRP.Dispose();
		}

		internal override void ReleaseRenderTargets()
		{
			m_ColorBufferSystem.Dispose();
			global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights = m_DeferredLights;
			if (deferredLights != null && !deferredLights.UseRenderPass)
			{
				m_GBufferPass?.Dispose();
			}
			m_PostProcessPasses.ReleaseRenderTargets();
			m_MainLightShadowCasterPass?.Dispose();
			m_AdditionalLightsShadowCasterPass?.Dispose();
			m_CameraDepthAttachment?.Release();
			m_DepthTexture?.Release();
			m_NormalsTexture?.Release();
			m_DecalLayersTexture?.Release();
			m_OpaqueColor?.Release();
			m_MotionVectorColor?.Release();
			m_MotionVectorDepth?.Release();
			hasReleasedRTs = true;
		}

		private void SetupFinalPassDebug(ref CameraData cameraData)
		{
			DebugHandler debugHandler = DebugHandler;
			if (debugHandler == null || !debugHandler.IsActiveForCamera(ref cameraData))
			{
				return;
			}
			if (DebugHandler.TryGetFullscreenDebugMode(out var debugFullScreenMode, out var textureHeightPercent))
			{
				if (debugFullScreenMode == DebugFullScreenMode.ReflectionProbeAtlas && !m_Clustering)
				{
					DebugHandler.ResetDebugRenderTarget();
					return;
				}
				global::UnityEngine.Camera camera = cameraData.camera;
				int pixelWidth = camera.pixelWidth;
				int pixelHeight = camera.pixelHeight;
				float num14;
				float num15;
				if (debugFullScreenMode != DebugFullScreenMode.ReflectionProbeAtlas)
				{
					float num6;
					if (!((float)textureHeightPercent / 100f < 0f))
					{
						float num = (float)textureHeightPercent / 100f;
						float num2 = 1f;
						float num3 = num;
						uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
						uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
						num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
					}
					else
					{
						num6 = 0f;
					}
					float num7 = num6 * (float)pixelWidth;
					float num13;
					if (!((float)textureHeightPercent / 100f < 0f))
					{
						float num8 = (float)textureHeightPercent / 100f;
						float num9 = 1f;
						float num10 = num8;
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
					}
					else
					{
						num13 = 0f;
					}
					num14 = num13 * (float)pixelHeight;
					num15 = num7;
				}
				else
				{
					global::UnityEngine.RenderTexture atlasRT = m_ForwardLights.reflectionProbeManager.atlasRT;
					int width = atlasRT.width;
					int height = atlasRT.height;
					float num21;
					if (!((float)textureHeightPercent / 100f < 0f))
					{
						float num16 = (float)textureHeightPercent / 100f;
						float num17 = 1f;
						float num18 = num16;
						uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
						uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
						num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
					}
					else
					{
						num21 = 0f;
					}
					float num22 = num21 * (float)pixelHeight * (float)width / (float)height;
					float num28;
					if (!((float)textureHeightPercent / 100f < 0f))
					{
						float num23 = (float)textureHeightPercent / 100f;
						float num24 = 1f;
						float num25 = num23;
						uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
						uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
						num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25))))));
					}
					else
					{
						num28 = 0f;
					}
					if (!(num22 > num28 * (float)pixelWidth))
					{
						float num34;
						if (!((float)textureHeightPercent / 100f < 0f))
						{
							float num29 = (float)textureHeightPercent / 100f;
							float num30 = 1f;
							float num31 = num29;
							uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
							uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
							num34 = ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
						}
						else
						{
							num34 = 0f;
						}
						float num35 = num34 * (float)pixelHeight * (float)width / (float)height;
						float num41;
						if (!((float)textureHeightPercent / 100f < 0f))
						{
							float num36 = (float)textureHeightPercent / 100f;
							float num37 = 1f;
							float num38 = num36;
							uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
							uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
							num41 = ((num38 == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : ((!(num38 < num37)) ? num37 : num38))))));
						}
						else
						{
							num41 = 0f;
						}
						num14 = num41 * (float)pixelHeight;
						num15 = num35;
					}
					else
					{
						int height2 = atlasRT.height;
						int width2 = atlasRT.width;
						float num47;
						if (!((float)textureHeightPercent / 100f < 0f))
						{
							float num42 = (float)textureHeightPercent / 100f;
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
						float num48 = num47 * (float)pixelWidth;
						float num54;
						if (!((float)textureHeightPercent / 100f < 0f))
						{
							float num49 = (float)textureHeightPercent / 100f;
							float num50 = 1f;
							float num51 = num49;
							uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
							uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
							num54 = ((num51 == num50) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | num53)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : ((!(num51 < num50)) ? num50 : num51))))));
						}
						else
						{
							num54 = 0f;
						}
						num14 = num54 * (float)pixelWidth * (float)height2 / (float)width2;
						num15 = num48;
					}
				}
				if ((uint)(debugFullScreenMode + -1) > 3u)
				{
					return;
				}
				switch (debugFullScreenMode + -1)
				{
				case DebugFullScreenMode.MainLightShadowMap:
				{
					global::UnityEngine.RenderTexture atlasRT2 = m_ForwardLights.reflectionProbeManager.atlasRT;
					DebugHandler debugHandler4 = DebugHandler;
					global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier2 = atlasRT2;
					if (debugHandler4 == null)
					{
						throw new global::System.NullReferenceException();
					}
					debugHandler4.SetDebugRenderTarget(renderTargetIdentifier2, new global::UnityEngine.Rect(1f - num15 / (float)pixelWidth, 1f - num14 / (float)pixelHeight, num15 / (float)pixelWidth, num14 / (float)pixelHeight), supportsStereo: false);
					break;
				}
				case DebugFullScreenMode.AdditionalLightsShadowMap:
				{
					global::UnityEngine.Rendering.RTHandle mainLightShadowmapTexture = m_MainLightShadowCasterPass.m_MainLightShadowmapTexture;
					DebugHandler debugHandler3 = DebugHandler;
					global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = mainLightShadowmapTexture;
					if (debugHandler3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					debugHandler3.SetDebugRenderTarget(renderTargetIdentifier, new global::UnityEngine.Rect(1f - num15 / (float)pixelWidth, 1f - num14 / (float)pixelHeight, num15 / (float)pixelWidth, num14 / (float)pixelHeight), supportsStereo: false);
					break;
				}
				case DebugFullScreenMode.Depth:
				{
					global::UnityEngine.Rendering.RTHandle additionalLightsShadowmapHandle = m_AdditionalLightsShadowCasterPass.m_AdditionalLightsShadowmapHandle;
					DebugHandler debugHandler5 = DebugHandler;
					global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier3 = additionalLightsShadowmapHandle;
					if (debugHandler5 == null)
					{
						throw new global::System.NullReferenceException();
					}
					debugHandler5.SetDebugRenderTarget(renderTargetIdentifier3, new global::UnityEngine.Rect(1f - num15 / (float)pixelWidth, 1f - num14 / (float)pixelHeight, num15 / (float)pixelWidth, num14 / (float)pixelHeight), supportsStereo: false);
					break;
				}
				default:
				{
					global::UnityEngine.Rendering.RTHandle depthTexture = m_DepthTexture;
					DebugHandler debugHandler2 = DebugHandler;
					global::UnityEngine.Rendering.RenderTargetIdentifier nameID = depthTexture.nameID;
					if (debugHandler2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					debugHandler2.SetDebugRenderTarget(nameID, new global::UnityEngine.Rect(1f - num15 / (float)pixelWidth, 1f - num14 / (float)pixelHeight, num15 / (float)pixelWidth, num14 / (float)pixelHeight), supportsStereo: true);
					break;
				}
				}
			}
			else
			{
				DebugHandler.ResetDebugRenderTarget();
			}
		}

		private bool IsDepthPrimingEnabled(ref CameraData cameraData)
		{
			if (CanCopyDepth(ref cameraData))
			{
				bool depthPrimingRecommended = m_DepthPrimingRecommended;
				DepthPrimingMode depthPrimingMode = m_DepthPrimingMode;
				RenderingMode renderingMode = m_RenderingMode;
				bool flag = cameraData.renderType == CameraRenderType.Base || cameraData.clearDepth;
				global::UnityEngine.CameraType cameraType = cameraData.cameraType;
				return flag && ((depthPrimingRecommended && depthPrimingMode == DepthPrimingMode.Auto) || depthPrimingMode == DepthPrimingMode.Forced) && ((int)(renderingMode & RenderingMode.Deferred) | (int)((uint)renderingMode >> 2 << 2)) == 0 && cameraType != global::UnityEngine.CameraType.Reflection;
			}
			return false;
		}

		private bool IsWebGL()
		{
			return false;
		}

		private bool IsGLESDevice()
		{
			if (global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2)
			{
				return true;
			}
			return global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3;
		}

		private bool IsGLDevice()
		{
			if (global::UnityEngine.SystemInfo.graphicsDeviceType != global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2)
			{
				if (global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3)
				{
					return true;
				}
				return global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLCore;
			}
			return true;
		}

		public override void Setup(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			bool flag32 = default;
			int num35 = default;
			int num32 = default;
			bool flag29 = default;
			bool flag16 = default;
			int num26 = default;
			sbyte b4 = default;
			int num11 = default;
			int num9 = default;
			int num7 = default;
			bool flag12 = default;
			bool flag11 = default;
			bool flag10 = default;
			bool flag9 = default;
			m_ForwardLights.PreSetup(ref renderingData);
			global::UnityEngine.RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
			int width = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height;
			int msaaSamples = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).msaaSamples;
			int volumeDepth = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).volumeDepth;
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			DebugHandler debugHandler = DebugHandler;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			if (debugHandler != null && debugHandler.IsActiveForCamera(ref renderingData.cameraData))
			{
				if (DebugHandler.WriteToDebugScreenTexture(ref renderingData.cameraData))
				{
					global::UnityEngine.RenderTextureDescriptor descriptor2 = renderingData.cameraData.cameraTargetDescriptor;
					DebugHandler.ConfigureColorDescriptorForDebugScreen(ref descriptor2, renderingData.cameraData.pixelWidth, renderingData.cameraData.pixelHeight);
					bool flag = RenderingUtils.ReAllocateIfNeeded(ref DebugHandler.DebugScreenColorHandle, in descriptor2, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_DebugScreenColor");
					global::UnityEngine.RenderTextureDescriptor descriptor3 = renderingData.cameraData.cameraTargetDescriptor;
					DebugHandler.ConfigureDepthDescriptorForDebugScreen(ref descriptor3, 24, renderingData.cameraData.pixelWidth, renderingData.cameraData.pixelHeight);
					bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref DebugHandler.DebugScreenDepthHandle, in descriptor3, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_DebugScreenDepth");
				}
				if (DebugHandler.HDRDebugViewIsActive(ref renderingData.cameraData))
				{
					DebugHandler debugHandler2 = DebugHandler;
					DebugDisplaySettingsLighting lightingSettings = debugHandler2.DebugDisplaySettings.lightingSettings;
					debugHandler2.hdrDebugViewPass.Setup(hdrdebugMode: lightingSettings.hdrDebugMode, cameraData: ref renderingData.cameraData);
					EnqueuePass(DebugHandler.hdrDebugViewPass);
				}
			}
			if (renderingData.cameraData.cameraType != global::UnityEngine.CameraType.Game)
			{
				useRenderPassEnabled = false;
			}
			ScriptableRenderPass pass;
			bool isPreviewCamera;
			bool flag3;
			RenderPassInputSummary renderPassInputs;
			bool flag4;
			RenderingLayerUtils.MaskSize combinedMaskSize;
			bool flag5;
			int num2;
			bool flag7;
			bool flag8;
			bool hasRenderingLayerPrepass;
			int num3;
			int num;
			bool flag6;
			if (renderingData.cameraData.targetTexture != null && renderingData.cameraData.targetTexture.format == global::UnityEngine.RenderTextureFormat.Depth)
			{
				global::UnityEngine.Rendering.RTHandle rTHandle = ScriptableRenderer.k_CameraTarget;
				ConfigureCameraTarget(rTHandle, rTHandle);
				SetupRenderPasses(in renderingData);
				EnqueuePass(m_RenderOpaqueForwardPass);
				EnqueuePass(m_DrawSkyboxPass);
				pass = m_RenderTransparentForwardPass;
			}
			else
			{
				isPreviewCamera = renderingData.cameraData.isPreviewCamera;
				flag3 = (rendererFeatures.Count != 0 && m_IntermediateTextureMode == IntermediateTextureMode.Always && !isPreviewCamera) || (global::UnityEngine.Application.isEditor && m_Clustering);
				renderPassInputs = GetRenderPassInputs(ref renderingData);
				flag4 = RenderingLayerUtils.RequireRenderingLayers(this, rendererFeatures, msaaSamples, out var combinedEvent, out combinedMaskSize);
				flag5 = IsGLDevice();
				if (flag4 && !flag5)
				{
					if (renderingModeActual != RenderingMode.Deferred)
					{
						switch (combinedEvent)
						{
						case RenderingLayerUtils.Event.Opaque:
						{
							num2 = 1;
							flag7 = true;
							byte b = (byte)((renderPassInputs.requiresNormalsTexture ? 1u : 0u) & 1u);
							byte num4 = (byte)((renderPassInputs.requiresNormalsTexture ? 1u : 0u) & 1u);
							flag8 = renderPassInputs.requiresNormalsTexture;
							hasRenderingLayerPrepass = false;
							num3 = 0;
							num = num4;
							flag6 = b != 0;
							break;
						}
						default:
							throw new global::System.ArgumentOutOfRangeException();
						case RenderingLayerUtils.Event.DepthNormalPrePass:
							flag6 = true;
							num = 1;
							num2 = 0;
							flag7 = false;
							num3 = 1;
							hasRenderingLayerPrepass = true;
							flag8 = true;
							break;
						}
						goto IL_0736;
					}
					num2 = 0;
					flag7 = false;
				}
				else
				{
					num2 = 0;
					flag7 = false;
				}
				byte b2 = (byte)((renderPassInputs.requiresNormalsTexture ? 1u : 0u) & 1u);
				byte num5 = (byte)((renderPassInputs.requiresNormalsTexture ? 1u : 0u) & 1u);
				flag8 = renderPassInputs.requiresNormalsTexture;
				hasRenderingLayerPrepass = false;
				num3 = 0;
				num = num5;
				flag6 = b2 != 0;
				goto IL_0736;
			}
			IL_5567:
			EnqueuePass(pass);
			return;
			IL_2949:
			int count = rendererFeatures.Count;
			if (!isPreviewCamera && count != 0)
			{
				ConfigureCameraColorTarget(m_ColorBufferSystem.PeekBackBuffer());
			}
			bool requiresOpaqueTexture = renderingData.cameraData.requiresOpaqueTexture;
			ConfigureCameraTarget(m_ActiveCameraColorAttachment, m_ActiveCameraDepthAttachment);
			ScriptableRenderPass scriptableRenderPass = activeRenderPassQueue.Find((ScriptableRenderPass x) => x.renderPassEvent == RenderPassEvent.AfterRenderingPostProcessing);
			if (flag9)
			{
				EnqueuePass(m_MainLightShadowCasterPass);
			}
			if (flag10)
			{
				EnqueuePass(m_AdditionalLightsShadowCasterPass);
			}
			int num6 = ((!flag11 && !flag12) ? (((num7 | (renderingData.cameraData.requiresDepthTexture ? 1 : 0)) != 0) ? 1 : ((byte)((renderPassInputs.requiresDepthTexture ? 1 : 0) & 1))) : 0);
			DebugHandler debugHandler3 = DebugHandler;
			bool flag13;
			int num14;
			bool flag14;
			sbyte hasDepthPrepass;
			int num15;
			int num16;
			if (debugHandler3 == null)
			{
				int num8 = num9 | ((flag12 ? 1 : 0) & 1);
				int num10 = num6 & num11;
				sbyte b3 = (sbyte)((byte)b4 | (byte)((flag12 ? 1 : 0) & 1));
				bool num12 = (requiresOpaqueTexture || renderPassInputs.requiresColorTexture) && !isPreviewCamera;
				uint num13 = (((requiresOpaqueTexture || renderPassInputs.requiresColorTexture) && !isPreviewCamera) ? 1u : 0u) & 1u;
				flag13 = flag11 || flag12;
				num14 = (int)num13;
				flag14 = num12;
				hasDepthPrepass = b3;
				num15 = num10;
				num16 = num8;
			}
			else if (!debugHandler3.IsActiveForCamera(ref renderingData.cameraData))
			{
				int num17 = num9 | ((flag12 ? 1 : 0) & 1);
				int num18 = num6 & num11;
				sbyte b5 = (sbyte)((byte)b4 | (byte)((flag12 ? 1 : 0) & 1));
				bool num19 = (requiresOpaqueTexture || renderPassInputs.requiresColorTexture) && !isPreviewCamera;
				uint num20 = (((requiresOpaqueTexture || renderPassInputs.requiresColorTexture) && !isPreviewCamera) ? 1u : 0u) & 1u;
				flag13 = flag11 || flag12;
				num14 = (int)num20;
				flag14 = num19;
				hasDepthPrepass = b5;
				num15 = num18;
				num16 = num17;
			}
			else
			{
				bool flag15 = DebugHandler.TryGetFullscreenDebugMode(out var debugFullScreenMode);
				int num25;
				if (DebugHandler.IsLightingActive)
				{
					int num21 = num9 | ((flag12 ? 1 : 0) & 1) | (((debugFullScreenMode == DebugFullScreenMode.Depth) ? 1 : 0) & 1);
					int num22 = num6 & num11;
					sbyte b6 = (sbyte)((byte)(sbyte)((byte)b4 | (byte)((flag12 ? 1 : 0) & 1)) | (byte)(((debugFullScreenMode == DebugFullScreenMode.Depth) ? 1 : 0) & 1));
					bool num23 = flag10;
					uint num24 = (((requiresOpaqueTexture || renderPassInputs.requiresColorTexture) && !isPreviewCamera) ? 1u : 0u) & 1u;
					flag13 = flag11 || flag12 || debugFullScreenMode == DebugFullScreenMode.Depth;
					num25 = (int)num24;
					num26 = (num23 ? 1 : 0);
					hasDepthPrepass = b6;
					num15 = num22;
					num16 = num21;
				}
				else if (num26 != 0)
				{
					int num27 = num9 | ((flag12 ? 1 : 0) & 1) | (((debugFullScreenMode == DebugFullScreenMode.Depth) ? 1 : 0) & 1);
					int num28 = num6 & num11;
					sbyte b7 = (sbyte)((byte)(sbyte)((byte)b4 | (byte)((flag12 ? 1 : 0) & 1)) | (byte)(((debugFullScreenMode == DebugFullScreenMode.Depth) ? 1 : 0) & 1));
					uint num29 = (((requiresOpaqueTexture || renderPassInputs.requiresColorTexture) && !isPreviewCamera) ? 1u : 0u) & 1u;
					flag13 = flag11 || flag12 || debugFullScreenMode == DebugFullScreenMode.Depth;
					num25 = (int)num29;
					num26 = 0;
					hasDepthPrepass = b7;
					num15 = num28;
					num16 = num27;
				}
				else
				{
					useDepthPriming = false;
					num16 = 0;
					num15 = 0;
					flag16 = false;
					hasDepthPrepass = 0;
					num25 = 0;
					flag13 = false;
				}
				if (!useRenderPassEnabled)
				{
					bool flag17 = num26 != 0;
					bool flag18 = num25 != 0;
					num14 = ((num25 != 0) ? 1 : 0) & 1;
					flag14 = flag18;
					flag10 = flag17;
				}
				else
				{
					useRenderPassEnabled = DebugHandler.IsRenderPassSupported;
					bool flag19 = num26 != 0;
					bool flag20 = num25 != 0;
					num14 = ((num25 != 0) ? 1 : 0) & 1;
					flag14 = flag20;
					flag10 = flag19;
				}
			}
			renderingData.cameraData.renderer.useDepthPriming = useDepthPriming;
			if (renderingModeActual == RenderingMode.Deferred)
			{
				global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights = m_DeferredLights;
				if (deferredLights.UseRenderPass)
				{
					if (renderPassInputs.requiresDepthNormalAtEvent != RenderPassEvent.AfterRenderingGbuffer)
					{
						if (!useRenderPassEnabled)
						{
							deferredLights.DisableFramebufferFetchInput();
						}
					}
					else
					{
						deferredLights.DisableFramebufferFetchInput();
					}
				}
			}
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext;
			if ((((renderingModeActual == RenderingMode.Deferred) ? ((useRenderPassEnabled ? 1 : 0) ^ 1) : 0) | (num16 | (((num15 != 0) ? 1 : 0) & 1))) == 0)
			{
				scriptableRenderContext = context;
			}
			else
			{
				global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat;
				global::UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat;
				int depthBufferBits;
				if (num16 == 0 || renderingModeActual == RenderingMode.Deferred)
				{
					if (!RenderingUtils.SupportsGraphicsFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.Render))
					{
						graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
						depthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.D24_UNorm_S8_UInt;
						depthBufferBits = 24;
					}
					else
					{
						graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat;
						depthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
						depthBufferBits = 0;
					}
				}
				else
				{
					graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
					depthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.D24_UNorm_S8_UInt;
					depthBufferBits = 24;
				}
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
				renderTextureDescriptor.graphicsFormat = graphicsFormat;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
				renderTextureDescriptor2.depthStencilFormat = depthStencilFormat;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
				renderTextureDescriptor3.depthBufferBits = depthBufferBits;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = renderTextureDescriptor3;
				renderTextureDescriptor4.msaaSamples = 1;
				bool flag21 = RenderingUtils.ReAllocateIfNeeded(ref m_DepthTexture, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor4, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraDepthTexture");
				global::UnityEngine.Rendering.RTHandle depthTexture = m_DepthTexture;
				commandBuffer.SetGlobalTexture(value: depthTexture.nameID, name: depthTexture.name);
				scriptableRenderContext = context;
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
			}
			if ((flag4 && !flag5) || (renderingModeActual == RenderingMode.Deferred && m_DeferredLights.UseRenderingLayers))
			{
				string name;
				global::UnityEngine.Rendering.RTHandle decalLayersTextureHolder = default;
				ref global::UnityEngine.Rendering.RTHandle decalLayersTexture = ref decalLayersTextureHolder;
				global::UnityEngine.Rendering.RTHandle decalLayersTexture2Holder = default;
				ref global::UnityEngine.Rendering.RTHandle decalLayersTexture2 = ref decalLayersTexture2Holder;
				global::UnityEngine.Rendering.RTHandle referenceHolder = default;
				ref global::UnityEngine.Rendering.RTHandle reference = ref referenceHolder;
				if (renderingModeActual != RenderingMode.Deferred)
				{
					decalLayersTexture = ref m_DecalLayersTexture;
					name = "_CameraRenderingLayersTexture";
					reference = ref decalLayersTexture;
				}
				else if (!m_DeferredLights.UseRenderingLayers)
				{
					decalLayersTexture2 = ref m_DecalLayersTexture;
					name = "_CameraRenderingLayersTexture";
					reference = ref decalLayersTexture2;
				}
				else
				{
					global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights2 = m_DeferredLights;
					global::UnityEngine.Rendering.RTHandle[] gbufferAttachments = deferredLights2.GbufferAttachments;
					int gBufferRenderingLayers = deferredLights2.GBufferRenderingLayers;
					name = gbufferAttachments[gBufferRenderingLayers].name;
					reference = ref gbufferAttachments[gBufferRenderingLayers];
				}
				global::UnityEngine.RenderTextureDescriptor descriptor4 = descriptor;
				descriptor4.depthBufferBits = 0;
				if (!flag7)
				{
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor5 = descriptor4;
					renderTextureDescriptor5.msaaSamples = 1;
					descriptor4 = renderTextureDescriptor5;
				}
				global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat2;
				if (renderingModeActual == RenderingMode.Deferred)
				{
					if (!m_DeferredLights.UseRenderingLayers)
					{
						graphicsFormat2 = RenderingLayerUtils.GetFormat(combinedMaskSize);
					}
					else
					{
						global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights3 = m_DeferredLights;
						graphicsFormat2 = deferredLights3.GetGBufferFormat(deferredLights3.GBufferRenderingLayers);
					}
				}
				else
				{
					graphicsFormat2 = RenderingLayerUtils.GetFormat(combinedMaskSize);
				}
				descriptor4.graphicsFormat = graphicsFormat2;
				if (renderingModeActual == RenderingMode.Deferred)
				{
					if (!m_DeferredLights.UseRenderingLayers)
					{
						bool flag22 = RenderingUtils.ReAllocateIfNeeded(ref reference, in descriptor4, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name);
					}
					else
					{
						global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights4 = m_DeferredLights;
						deferredLights4.ReAllocateGBufferIfNeeded(gbufferIndex: deferredLights4.GBufferRenderingLayers, gbufferSlice: descriptor4);
					}
				}
				else
				{
					bool flag22 = RenderingUtils.ReAllocateIfNeeded(ref reference, in descriptor4, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name);
				}
				global::UnityEngine.Rendering.RTHandle rTHandle2 = reference;
				commandBuffer.SetGlobalTexture(value: rTHandle2.nameID, name: rTHandle2.name);
				RenderingLayerUtils.SetupProperties(commandBuffer, combinedMaskSize);
				if (renderingModeActual == RenderingMode.Deferred)
				{
					commandBuffer.SetGlobalTexture("_CameraRenderingLayersTexture", reference.nameID);
				}
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
			}
			if ((num & num16) == 1)
			{
				string name2;
				global::UnityEngine.Rendering.RTHandle normalsTextureHolder = default;
				ref global::UnityEngine.Rendering.RTHandle normalsTexture = ref normalsTextureHolder;
				global::UnityEngine.Rendering.RTHandle reference2Holder = default;
				ref global::UnityEngine.Rendering.RTHandle reference2 = ref reference2Holder;
				if (renderingModeActual == RenderingMode.Deferred)
				{
					global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights5 = m_DeferredLights;
					global::UnityEngine.Rendering.RTHandle[] gbufferAttachments2 = deferredLights5.GbufferAttachments;
					int gBufferNormalSmoothnessIndex = deferredLights5.GBufferNormalSmoothnessIndex;
					name2 = gbufferAttachments2[gBufferNormalSmoothnessIndex].name;
					reference2 = ref gbufferAttachments2[gBufferNormalSmoothnessIndex];
				}
				else
				{
					normalsTexture = ref m_NormalsTexture;
					name2 = "_CameraNormalsTexture";
					reference2 = ref normalsTexture;
				}
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor6 = descriptor;
				renderTextureDescriptor6.depthBufferBits = 0;
				bool flag23 = useDepthPriming;
				global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat3;
				if (renderingModeActual == RenderingMode.Deferred)
				{
					global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights6 = m_DeferredLights;
					graphicsFormat3 = deferredLights6.GetGBufferFormat(deferredLights6.GBufferNormalSmoothnessIndex);
				}
				else
				{
					graphicsFormat3 = global::UnityEngine.Rendering.Universal.Internal.DepthNormalOnlyPass.GetGraphicsFormat();
				}
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor7 = renderTextureDescriptor6;
				renderTextureDescriptor7.msaaSamples = ((!flag23) ? 1 : descriptor.msaaSamples);
				global::UnityEngine.RenderTextureDescriptor descriptor5 = renderTextureDescriptor7;
				descriptor5.graphicsFormat = graphicsFormat3;
				if (renderingModeActual == RenderingMode.Deferred)
				{
					global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights7 = m_DeferredLights;
					deferredLights7.ReAllocateGBufferIfNeeded(gbufferIndex: deferredLights7.GBufferNormalSmoothnessIndex, gbufferSlice: descriptor5);
				}
				else
				{
					bool flag24 = RenderingUtils.ReAllocateIfNeeded(ref reference2, in descriptor5, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name2);
				}
				global::UnityEngine.Rendering.RTHandle rTHandle3 = reference2;
				commandBuffer.SetGlobalTexture(value: rTHandle3.nameID, name: rTHandle3.name);
				if (renderingModeActual == RenderingMode.Deferred)
				{
					commandBuffer.SetGlobalTexture("_CameraNormalsTexture", reference2.nameID);
				}
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
			}
			if (num16 != 0)
			{
				RenderingMode renderingMode = renderingModeActual;
				if (num != 0)
				{
					if (renderingMode == RenderingMode.Deferred)
					{
						int gBufferNormalSmoothnessIndex2 = m_DeferredLights.GBufferNormalSmoothnessIndex;
						bool useRenderingLayers = m_DeferredLights.UseRenderingLayers;
						global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights8 = m_DeferredLights;
						global::UnityEngine.Rendering.RTHandle[] gbufferAttachments3 = deferredLights8.GbufferAttachments;
						global::UnityEngine.Rendering.Universal.Internal.DepthNormalOnlyPass depthNormalPrepass = m_DepthNormalPrepass;
						global::UnityEngine.Rendering.RTHandle activeCameraDepthAttachment = m_ActiveCameraDepthAttachment;
						global::UnityEngine.Rendering.RTHandle normalHandle = gbufferAttachments3[gBufferNormalSmoothnessIndex2];
						if (useRenderingLayers)
						{
							int gBufferRenderingLayers2 = deferredLights8.GBufferRenderingLayers;
							int num30 = gbufferAttachments3.Length;
							depthNormalPrepass.Setup(activeCameraDepthAttachment, normalHandle, gbufferAttachments3[gBufferRenderingLayers2]);
						}
						else if (num3 != 0)
						{
							depthNormalPrepass.Setup(activeCameraDepthAttachment, normalHandle, m_DecalLayersTexture);
						}
						else
						{
							depthNormalPrepass.Setup(activeCameraDepthAttachment, normalHandle);
						}
						if ((uint)(renderPassInputs.requiresDepthNormalAtEvent + -220) <= 30u)
						{
							m_DepthNormalPrepass.shaderTagIds = k_DepthNormalsOnly;
						}
					}
					else
					{
						global::UnityEngine.Rendering.Universal.Internal.DepthNormalOnlyPass depthNormalPrepass2 = m_DepthNormalPrepass;
						global::UnityEngine.Rendering.RTHandle depthTexture2 = m_DepthTexture;
						global::UnityEngine.Rendering.RTHandle normalsTexture2 = m_NormalsTexture;
						if (num3 != 0)
						{
							depthNormalPrepass2.Setup(depthTexture2, normalsTexture2, m_DecalLayersTexture);
						}
						else
						{
							depthNormalPrepass2.Setup(depthTexture2, normalsTexture2);
						}
					}
					EnqueuePass(m_DepthNormalPrepass);
				}
				else if (renderingMode != RenderingMode.Deferred)
				{
					m_DepthPrepass.Setup(descriptor, m_DepthTexture);
					EnqueuePass(m_DepthPrepass);
				}
			}
			if (useDepthPriming)
			{
				m_PrimedDepthCopyPass.Setup(m_ActiveCameraDepthAttachment, m_DepthTexture);
				EnqueuePass(m_PrimedDepthCopyPass);
			}
			if (flag16)
			{
				((PostProcessPasses)m_PostProcessPasses).colorGradingLutPass.ConfigureDescriptor(in renderingData.postProcessingData, out var descriptor6, out var filterMode);
				bool flag25 = RenderingUtils.ReAllocateIfNeeded(ref m_PostProcessPasses.m_ColorGradingLut, (global::UnityEngine.RenderTextureDescriptor)descriptor6, filterMode, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 0, 0f, "_InternalGradingLut");
				((PostProcessPasses)m_PostProcessPasses).colorGradingLutPass.Setup((global::UnityEngine.Rendering.RTHandle)m_PostProcessPasses.m_ColorGradingLut);
				EnqueuePass(((PostProcessPasses)m_PostProcessPasses).colorGradingLutPass);
			}
			if (((CameraData)renderingData.cameraData).xr.hasValidOcclusionMesh)
			{
				EnqueuePass(m_XROcclusionMeshPass);
			}
			bool resolveFinalTarget = renderingData.cameraData.resolveFinalTarget;
			if (renderingModeActual == RenderingMode.Deferred)
			{
				global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights9 = m_DeferredLights;
				if (deferredLights9.UseRenderPass)
				{
					if (renderPassInputs.requiresDepthNormalAtEvent != RenderPassEvent.AfterRenderingGbuffer)
					{
						if (!useRenderPassEnabled)
						{
							deferredLights9.DisableFramebufferFetchInput();
							EnqueueDeferred(ref renderingData, (byte)hasDepthPrepass != 0, flag6, hasRenderingLayerPrepass, applyMainShadow: false, flag10);
						}
						else
						{
							EnqueueDeferred(ref renderingData, (byte)hasDepthPrepass != 0, flag6, hasRenderingLayerPrepass, applyMainShadow: false, flag10);
						}
					}
					else
					{
						deferredLights9.DisableFramebufferFetchInput();
						EnqueueDeferred(ref renderingData, (byte)hasDepthPrepass != 0, flag6, hasRenderingLayerPrepass, applyMainShadow: false, flag10);
					}
				}
				else
				{
					EnqueueDeferred(ref renderingData, (byte)hasDepthPrepass != 0, flag6, hasRenderingLayerPrepass, applyMainShadow: false, flag10);
				}
			}
			else
			{
				int num31 = (((CameraData)renderingData.cameraData).xr.enabled ? ((!((CameraData)renderingData.cameraData).xr.copyDepth) ? (((num14 | (((num15 != 0) ? 1 : 0) & 1) | (((!resolveFinalTarget) ? 1 : 0) & 1)) == 0) ? 3 : 0) : 0) : (((num14 | (((num15 != 0) ? 1 : 0) & 1) | (((!resolveFinalTarget) ? 1 : 0) & 1)) == 0) ? 3 : 0));
				if (descriptor.msaaSamples >= 2 && num15 != 0 && RenderingUtils.MultisampleDepthResolveSupported())
				{
					RenderPassEvent renderPassEvent = m_CopyDepthPass.renderPassEvent;
					if (!flag14 && renderPassEvent == RenderPassEvent.AfterRenderingTransparents)
					{
						switch (num31)
						{
						case 3:
							num31 = 1;
							break;
						case 0:
							num31 = 2;
							break;
						}
					}
				}
				global::UnityEngine.Rendering.Universal.Internal.DrawObjectsPass drawObjectsPass;
				if (num2 != 0)
				{
					global::UnityEngine.Rendering.Universal.Internal.DrawObjectsWithRenderingLayersPass renderOpaqueForwardWithRenderingLayersPass = m_RenderOpaqueForwardWithRenderingLayersPass;
					renderOpaqueForwardWithRenderingLayersPass.Setup(m_ActiveCameraColorAttachment, m_DecalLayersTexture, m_ActiveCameraDepthAttachment);
					drawObjectsPass = renderOpaqueForwardWithRenderingLayersPass;
				}
				else
				{
					drawObjectsPass = m_RenderOpaqueForwardPass;
				}
				drawObjectsPass.ConfigureColorStoreAction((descriptor.msaaSamples >= 2) ? ((num14 != 0) ? global::UnityEngine.Rendering.RenderBufferStoreAction.StoreAndResolve : global::UnityEngine.Rendering.RenderBufferStoreAction.Store) : global::UnityEngine.Rendering.RenderBufferStoreAction.Store);
				drawObjectsPass.ConfigureDepthStoreAction((global::UnityEngine.Rendering.RenderBufferStoreAction)num31);
				global::UnityEngine.Rendering.ClearFlag clearFlag = ((activeRenderPassQueue.Find((ScriptableRenderPass x) => x.renderPassEvent <= RenderPassEvent.BeforeRenderingOpaques && !x.overrideCameraTarget) == null && renderingData.cameraData.renderType == CameraRenderType.Base) ? global::UnityEngine.Rendering.ClearFlag.Color : global::UnityEngine.Rendering.ClearFlag.None);
				if (global::UnityEngine.SystemInfo.usesLoadStoreActions)
				{
					drawObjectsPass.ConfigureClear(clearFlag, new global::UnityEngine.Color
					{
						a = 1f
					});
				}
				EnqueuePass(drawObjectsPass);
			}
			if (camera.clearFlags == global::UnityEngine.CameraClearFlags.Skybox && renderingData.cameraData.renderType != CameraRenderType.Overlay)
			{
				if (!(global::UnityEngine.RenderSettings.skybox != null))
				{
					if (camera.TryGetComponent<global::UnityEngine.Skybox>(out var component) && component.material != null)
					{
						EnqueuePass(m_DrawSkyboxPass);
					}
				}
				else
				{
					EnqueuePass(m_DrawSkyboxPass);
				}
			}
			if (num15 != 0)
			{
				if (renderingModeActual != RenderingMode.Deferred || renderPassInputs.requiresDepthTexture || !useRenderPassEnabled)
				{
					m_CopyDepthPass.Setup(m_ActiveCameraDepthAttachment, m_DepthTexture);
					EnqueuePass(m_CopyDepthPass);
				}
			}
			else
			{
				CameraRenderType renderType = renderingData.cameraData.renderType;
				if (!flag13 && renderType == CameraRenderType.Base)
				{
					global::UnityEngine.Shader.SetGlobalTexture("_CameraDepthTexture", (!global::UnityEngine.SystemInfo.usesReversedZBuffer) ? global::UnityEngine.Texture2D.whiteTexture : global::UnityEngine.Texture2D.blackTexture);
				}
			}
			if (num14 != 0)
			{
				Downsampling opaqueDownsampling = UniversalRenderPipeline.asset.opaqueDownsampling;
				global::UnityEngine.RenderTextureDescriptor descriptor7 = descriptor;
				global::UnityEngine.Rendering.Universal.Internal.CopyColorPass.ConfigureDescriptor(opaqueDownsampling, ref descriptor7, out var filterMode2);
				bool flag26 = RenderingUtils.ReAllocateIfNeeded(ref m_OpaqueColor, in descriptor7, filterMode2, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraOpaqueTexture");
				m_CopyColorPass.Setup(m_ActiveCameraColorAttachment, m_OpaqueColor, opaqueDownsampling);
				EnqueuePass(m_CopyColorPass);
			}
			if ((ulong)(byte)((renderPassInputs.requiresMotionVectors ? 1 : 0) & 1) << 40 != 0L)
			{
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor8 = descriptor;
				renderTextureDescriptor8.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16_SFloat;
				renderTextureDescriptor8.depthBufferBits = 0;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor9 = renderTextureDescriptor8;
				renderTextureDescriptor9.msaaSamples = 1;
				bool flag27 = RenderingUtils.ReAllocateIfNeeded(ref m_MotionVectorColor, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor9, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_MotionVectorTexture");
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor10 = descriptor;
				renderTextureDescriptor10.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor11 = renderTextureDescriptor10;
				renderTextureDescriptor11.msaaSamples = 1;
				bool flag28 = RenderingUtils.ReAllocateIfNeeded(ref m_MotionVectorDepth, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor11, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_MotionVectorDepthTexture");
				m_MotionVectorPass.Setup(m_MotionVectorColor, m_MotionVectorDepth);
				EnqueuePass(m_MotionVectorPass);
			}
			if (flag29)
			{
				EnqueuePass(m_TransparentSettingsPass);
			}
			int storeAction = ((num15 != 0) ? ((m_CopyDepthPass.renderPassEvent >= RenderPassEvent.AfterRenderingTransparents) ? ((descriptor.msaaSamples >= 2 && RenderingUtils.MultisampleDepthResolveSupported()) ? 1 : 0) : (resolveFinalTarget ? 3 : 0)) : (resolveFinalTarget ? 3 : 0));
			m_RenderTransparentForwardPass.ConfigureColorStoreAction((global::UnityEngine.Rendering.RenderBufferStoreAction)(((descriptor.msaaSamples > 1 && resolveFinalTarget) ? 1 : 0) & 1));
			m_RenderTransparentForwardPass.ConfigureDepthStoreAction((global::UnityEngine.Rendering.RenderBufferStoreAction)storeAction);
			EnqueuePass(m_RenderTransparentForwardPass);
			EnqueuePass(m_OnRenderObjectCallbackPass);
			bool rendersOverlayUI = renderingData.cameraData.rendersOverlayUI;
			bool isHDROutputActive = renderingData.cameraData.isHDROutputActive;
			if (rendersOverlayUI && isHDROutputActive)
			{
				m_DrawOffscreenUIPass.Setup(ref renderingData.cameraData, 24);
				EnqueuePass(m_DrawOffscreenUIPass);
			}
			global::System.Collections.Generic.IEnumerator<global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer>> captureActions = renderingData.cameraData.captureActions;
			int num33;
			bool hasFinalPass;
			if ((num32 & (resolveFinalTarget ? 1 : 0)) != 0)
			{
				if (renderingData.cameraData.antialiasing != AntialiasingMode.FastApproximateAntialiasing)
				{
					if (renderingData.cameraData.imageScalingMode == ImageScalingMode.Upscaling && renderingData.cameraData.upscalingFilter != ImageUpscalingFilter.Linear)
					{
						num33 = 1;
						hasFinalPass = true;
					}
					else if (!renderingData.cameraData.IsTemporalAAEnabled())
					{
						num33 = 0;
						hasFinalPass = false;
					}
					else
					{
						float contrastAdaptiveSharpening = renderingData.cameraData.taaSettings.contrastAdaptiveSharpening;
						uint num34 = ((contrastAdaptiveSharpening > 0f) ? 1u : 0u) & 1u;
						hasFinalPass = contrastAdaptiveSharpening > 0f;
						num33 = (int)num34;
					}
				}
				else
				{
					num33 = 1;
					hasFinalPass = true;
				}
			}
			else
			{
				num33 = 0;
				hasFinalPass = false;
			}
			DebugHandler debugHandler4 = DebugHandler;
			bool flag30 = debugHandler4 == null || !debugHandler4.HDRDebugViewIsActive(ref renderingData.cameraData);
			global::UnityEngine.RenderTextureDescriptor baseDescriptor;
			if (num35 != 0)
			{
				baseDescriptor = descriptor;
				global::UnityEngine.RenderTextureDescriptor descriptor8 = PostProcessPass.GetCompatibleDescriptor(format: baseDescriptor.graphicsFormat, desc: descriptor, width: descriptor.width, height: descriptor.height);
				bool flag31 = RenderingUtils.ReAllocateIfNeeded(ref m_PostProcessPasses.m_AfterPostProcessColor, in descriptor8, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_AfterPostProcessTexture");
				if (!resolveFinalTarget)
				{
					PostProcessPass postProcessPass = ((PostProcessPasses)m_PostProcessPasses).postProcessPass;
					global::UnityEngine.Rendering.RTHandle internalLut = m_PostProcessPasses.m_ColorGradingLut;
					postProcessPass.Setup(in baseDescriptor, in m_ActiveCameraColorAttachment, resolveToScreen: false, in m_ActiveCameraDepthAttachment, in internalLut, in m_MotionVectorColor, hasFinalPass: false, enableColorEncoding: false);
					pass = ((PostProcessPasses)m_PostProcessPasses).postProcessPass;
					goto IL_5567;
				}
				SetupFinalPassDebug(ref renderingData.cameraData);
				PostProcessPass postProcessPass2 = ((PostProcessPasses)m_PostProcessPasses).postProcessPass;
				global::UnityEngine.Rendering.RTHandle internalLut2 = m_PostProcessPasses.m_ColorGradingLut;
				postProcessPass2.Setup((global::UnityEngine.RenderTextureDescriptor)baseDescriptor, in m_ActiveCameraColorAttachment, ((((captureActions == null || !resolveFinalTarget) && scriptableRenderPass == null) ? (num33 ^ 1) : 0) & 0xFF) != 0, in m_ActiveCameraDepthAttachment, in internalLut2, in m_MotionVectorColor, hasFinalPass, (byte)(sbyte)((flag30 ? 1u : 0u) & (uint)(byte)((((captureActions == null || !resolveFinalTarget) && scriptableRenderPass == null) ? (num33 ^ 1) : 0) & 0xFF)) != 0);
				EnqueuePass(((PostProcessPasses)m_PostProcessPasses).postProcessPass);
			}
			else
			{
				if (!resolveFinalTarget)
				{
					return;
				}
				SetupFinalPassDebug(ref renderingData.cameraData);
				baseDescriptor = descriptor;
			}
			global::UnityEngine.Rendering.RTHandle activeCameraColorAttachment = m_ActiveCameraColorAttachment;
			if (num33 != 0)
			{
				((PostProcessPasses)m_PostProcessPasses).finalPostProcessPass.SetupFinalPass((global::UnityEngine.Rendering.RTHandle)activeCameraColorAttachment, useSwapBuffer: true, flag30);
				EnqueuePass(((PostProcessPasses)m_PostProcessPasses).finalPostProcessPass);
			}
			if (renderingData.cameraData.captureActions != null)
			{
				EnqueuePass(m_CapturePass);
			}
			if (num33 == 0 && (num35 == 0 || scriptableRenderPass != null || (captureActions != null && resolveFinalTarget)) && !(m_ActiveCameraColorAttachment.nameID == m_XRTargetHandleAlias.nameID))
			{
				m_FinalBlitPass.Setup(baseDescriptor, activeCameraColorAttachment);
				EnqueuePass(m_FinalBlitPass);
			}
			if (!isHDROutputActive && rendersOverlayUI)
			{
				EnqueuePass(m_DrawOverlayUIPass);
			}
			if (!((CameraData)renderingData.cameraData).xr.enabled || m_ActiveCameraDepthAttachment.nameID == ((CameraData)renderingData.cameraData).xr.renderTarget || !((CameraData)renderingData.cameraData).xr.copyDepth)
			{
				return;
			}
			m_XRCopyDepthPass.Setup(m_ActiveCameraDepthAttachment, m_XRTargetHandleAlias);
			global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass xRCopyDepthPass = m_XRCopyDepthPass;
			xRCopyDepthPass.CopyToDepth = true;
			pass = xRCopyDepthPass;
			goto IL_5567;
			IL_2757:
			CreateCameraRenderTarget(context, ref descriptor, primedDepth: false, commandBuffer, ref renderingData.cameraData);
			global::UnityEngine.Rendering.RTHandle activeCameraColorAttachment2;
			if (!flag32)
			{
				activeCameraColorAttachment2 = m_XRTargetHandleAlias;
				goto IL_27d1;
			}
			activeCameraColorAttachment2 = m_ColorBufferSystem.PeekBackBuffer();
			goto IL_27d1;
			IL_0736:
			global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights10 = m_DeferredLights;
			if (deferredLights10 != null)
			{
				deferredLights10.UseDecalLayers = flag4 && !flag5;
				deferredLights10.RenderingLayerMaskSize = combinedMaskSize;
				deferredLights10.HasNormalPrepass = flag6;
				deferredLights10.ResolveMixedLightingMode(ref renderingData);
				global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights11 = m_DeferredLights;
				CameraRenderType renderType2 = renderingData.cameraData.renderType;
				bool useRenderPass = deferredLights11.UseRenderPass;
				deferredLights11.IsOverlay = renderType2 == CameraRenderType.Overlay;
				if (useRenderPass)
				{
					foreach (ScriptableRenderPass item in activeRenderPassQueue)
					{
						if ((uint)(item.renderPassEvent + -220) > 10u)
						{
							continue;
						}
						m_DeferredLights.DisableFramebufferFetchInput();
						break;
					}
				}
			}
			num35 = ((renderingData.cameraData.postProcessEnabled && m_PostProcessPasses.isCreated) ? 1 : 0);
			if (renderingData.postProcessingEnabled)
			{
				bool isCreated = m_PostProcessPasses.isCreated;
				if (num35 == 0)
				{
					num32 = (isCreated ? 1 : 0);
					num7 = 0;
					goto IL_09eb;
				}
				num32 = (isCreated ? 1 : 0);
			}
			else
			{
				if (num35 == 0)
				{
					num32 = 0;
					num7 = 0;
					goto IL_09eb;
				}
				num32 = 0;
			}
			num7 = (renderingData.cameraData.postProcessingRequiresDepthTexture ? 1 : 0);
			IL_09eb:
			flag16 = renderingData.cameraData.postProcessEnabled && m_PostProcessPasses.isCreated;
			num26 = ((renderingData.cameraData.isSceneViewCamera || renderingData.cameraData.isPreviewCamera) ? 1 : 0);
			useDepthPriming = IsDepthPrimingEnabled(ref renderingData.cameraData);
			int num36 = (renderPassInputs.requiresDepthTexture ? 1 : (renderingData.cameraData.requiresDepthTexture ? 1 : (((m_DepthPrimingMode == DepthPrimingMode.Forced) ? 1 : 0) & 1)));
			flag9 = m_MainLightShadowCasterPass.Setup(ref renderingData);
			flag10 = m_AdditionalLightsShadowCasterPass.Setup(ref renderingData);
			flag29 = m_TransparentSettingsPass.Setup(ref renderingData);
			int num37;
			if ((num36 | num7) == 0)
			{
				num37 = num36 | num7;
			}
			else
			{
				CopyDepthMode copyDepthMode = m_CopyDepthMode;
				bool flag33 = CanCopyDepth(ref renderingData.cameraData);
				num37 = ((copyDepthMode == CopyDepthMode.ForcePrepass || !flag33) ? 1 : 0) & 1;
			}
			if ((((isPreviewCamera ? 1 : ((byte)((renderPassInputs.requiresDepthPrepass ? 1 : 0) & 1))) & 1) | num | num26 | num37) != 0)
			{
				RenderingMode renderingMode2 = renderingModeActual;
				bool num38 = renderingMode2 != RenderingMode.Deferred || flag8;
				int num39 = (((renderingMode2 != RenderingMode.Deferred) ? 1 : 0) & 1) | num;
				b4 = (sbyte)((int)(byte)(((renderingMode2 != RenderingMode.Deferred) ? 1 : 0) & 1) | (flag6 ? 1 : 0));
				num9 = num39;
				flag11 = num38;
			}
			else
			{
				flag11 = false;
				num9 = 0;
				b4 = 0;
			}
			flag12 = useDepthPriming;
			if (num36 != 0)
			{
				global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass copyDepthPass = m_CopyDepthPass;
				CopyDepthMode copyDepthMode2 = m_CopyDepthMode;
				copyDepthPass.renderPassEvent = ((!renderPassInputs.requiresDepthTexture) ? ((copyDepthMode2 != CopyDepthMode.AfterTransparents) ? RenderPassEvent.AfterRenderingOpaques : RenderPassEvent.AfterRenderingTransparents) : ((renderPassInputs.requiresDepthTextureEarliestEvent + -1 >= RenderPassEvent.AfterRenderingTransparents) ? RenderPassEvent.AfterRenderingTransparents : (renderPassInputs.requiresDepthTextureEarliestEvent + -1)));
			}
			else if ((num26 | num7) != 0)
			{
				global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass copyDepthPass = m_CopyDepthPass;
				RenderPassEvent renderPassEvent2 = RenderPassEvent.AfterRenderingTransparents;
				num36 = 0;
				copyDepthPass.renderPassEvent = renderPassEvent2;
			}
			else
			{
				num36 = 0;
			}
			bool flag34 = RequiresIntermediateColorTexture(ref renderingData.cameraData);
			bool resolveFinalTarget2 = renderingData.cameraData.resolveFinalTarget;
			int num40 = ((renderingModeActual == RenderingMode.Deferred) ? ((useRenderPassEnabled ? 1 : 0) ^ 1) : 0);
			global::UnityEngine.Experimental.Rendering.XRPass xr = ((CameraData)renderingData.cameraData).xr;
			if (xr == null)
			{
				throw new global::System.NullReferenceException();
			}
			bool flag35 = useDepthPriming;
			bool enabled = xr.enabled;
			int num42;
			if (global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.Vulkan)
			{
				if (!m_VulkanEnablePreTransform)
				{
					uint num41 = ((((enabled ? (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0)) : 0) | ((((flag3 || renderPassInputs.requiresColorTexture || renderPassInputs.requiresColorTextureCreated || flag34) && !isPreviewCamera) ? 1 : 0) & 1)) != 0) ? 1u : 0u) & 1u;
					flag32 = ((enabled ? (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0)) : 0) | ((((flag3 || renderPassInputs.requiresColorTexture || renderPassInputs.requiresColorTextureCreated || flag34) && !isPreviewCamera) ? 1 : 0) & 1)) != 0;
					num42 = (int)num41;
				}
				else
				{
					uint num43 = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | (((((enabled ? (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0)) : 0) | ((((flag3 || renderPassInputs.requiresColorTexture || renderPassInputs.requiresColorTextureCreated || flag34) && !isPreviewCamera) ? 1 : 0) & 1)) != 0) ? 1 : 0) & 1)) != 0) ? 1u : 0u) & 1u;
					flag32 = (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | (((((enabled ? (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0)) : 0) | ((((flag3 || renderPassInputs.requiresColorTexture || renderPassInputs.requiresColorTextureCreated || flag34) && !isPreviewCamera) ? 1 : 0) & 1)) != 0) ? 1 : 0) & 1)) != 0;
					num42 = (int)num43;
				}
			}
			else
			{
				uint num44 = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | (((((enabled ? (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0)) : 0) | ((((flag3 || renderPassInputs.requiresColorTexture || renderPassInputs.requiresColorTextureCreated || flag34) && !isPreviewCamera) ? 1 : 0) & 1)) != 0) ? 1 : 0) & 1)) != 0) ? 1u : 0u) & 1u;
				flag32 = (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | (((((enabled ? (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0)) : 0) | ((((flag3 || renderPassInputs.requiresColorTexture || renderPassInputs.requiresColorTextureCreated || flag34) && !isPreviewCamera) ? 1 : 0) & 1)) != 0) ? 1 : 0) & 1)) != 0;
				num42 = (int)num44;
			}
			if (global::UnityEngine.Rendering.RTHandles.rtHandleProperties.rtHandleScale.x == 1f)
			{
				if (global::UnityEngine.Rendering.RTHandles.rtHandleProperties.rtHandleScale.y != 1f)
				{
					uint num45 = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0) ? 1u : 0u) & 1u;
					flag32 = (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0;
					num42 = (int)num45;
				}
			}
			else
			{
				uint num46 = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0) ? 1u : 0u) & 1u;
				flag32 = (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0;
				num42 = (int)num46;
			}
			if (global::UnityEngine.Rendering.RTHandles.rtHandleProperties.rtHandleScale.x == 1f)
			{
				if (global::UnityEngine.Rendering.RTHandles.rtHandleProperties.rtHandleScale.y != 1f)
				{
					uint num47 = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0) ? 1u : 0u) & 1u;
					flag32 = (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0;
					num42 = (int)num47;
				}
			}
			else
			{
				uint num48 = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0) ? 1u : 0u) & 1u;
				flag32 = (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0;
				num42 = (int)num48;
			}
			if (!useRenderPassEnabled)
			{
				if (useDepthPriming)
				{
					uint num49 = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0) ? 1u : 0u) & 1u;
					flag32 = (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0;
					num42 = (int)num49;
				}
			}
			else
			{
				uint num50 = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0) ? 1u : 0u) & 1u;
				flag32 = (((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0;
				num42 = (int)num50;
			}
			global::UnityEngine.RenderTextureDescriptor desc = descriptor;
			desc.useMipMap = false;
			desc.autoGenerateMips = false;
			desc.depthBufferBits = 0;
			m_ColorBufferSystem.SetCameraSettings(desc, global::UnityEngine.FilterMode.Bilinear);
			if (renderingData.cameraData.renderType != CameraRenderType.Base)
			{
				bool flag36 = renderingData.cameraData.baseCamera.TryGetComponent<UniversalAdditionalCameraData>(out var component2);
				UniversalRenderer universalRenderer = (UniversalRenderer)component2.scriptableRenderer;
				global::UnityEngine.Rendering.Universal.Internal.RenderTargetBufferSystem colorBufferSystem = m_ColorBufferSystem;
				if (colorBufferSystem != universalRenderer.m_ColorBufferSystem)
				{
					colorBufferSystem.Dispose();
					m_ColorBufferSystem = universalRenderer.m_ColorBufferSystem;
					colorBufferSystem = m_ColorBufferSystem;
				}
				m_ActiveCameraColorAttachment = colorBufferSystem.PeekBackBuffer();
				m_ActiveCameraDepthAttachment = universalRenderer.m_ActiveCameraDepthAttachment;
				m_XRTargetHandleAlias = universalRenderer.m_XRTargetHandleAlias;
				num11 = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0)) != 0) ? 1 : 0) & 1;
				goto IL_2949;
			}
			global::UnityEngine.Camera.SceneViewFilterMode sceneViewFilterMode = camera.sceneViewFilterMode;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget;
			if (((CameraData)renderingData.cameraData).xr.enabled)
			{
				renderTargetIdentifier = ((CameraData)renderingData.cameraData).xr.renderTarget;
			}
			global::UnityEngine.Rendering.RTHandle xRTargetHandleAlias = m_XRTargetHandleAlias;
			if (xRTargetHandleAlias != null)
			{
				if (!(xRTargetHandleAlias.nameID != renderTargetIdentifier))
				{
					if ((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0 && sceneViewFilterMode != global::UnityEngine.Camera.SceneViewFilterMode.ShowFiltered)
					{
						goto IL_2757;
					}
				}
				else
				{
					global::UnityEngine.Rendering.RTHandleStaticHelpers.SetRTHandleUserManagedWrapper(ref m_XRTargetHandleAlias, renderTargetIdentifier);
					if ((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0 && sceneViewFilterMode != global::UnityEngine.Camera.SceneViewFilterMode.ShowFiltered)
					{
						goto IL_2757;
					}
				}
			}
			else
			{
				m_XRTargetHandleAlias = global::UnityEngine.Rendering.RTHandles.Alloc(renderTargetIdentifier);
				if ((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0 && sceneViewFilterMode != global::UnityEngine.Camera.SceneViewFilterMode.ShowFiltered)
				{
					goto IL_2757;
				}
			}
			if (flag32)
			{
				activeCameraColorAttachment2 = m_ColorBufferSystem.PeekBackBuffer();
			}
			else
			{
				activeCameraColorAttachment2 = m_XRTargetHandleAlias;
			}
			IL_27d1:
			m_ActiveCameraColorAttachment = activeCameraColorAttachment2;
			m_ActiveCameraDepthAttachment = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) == 0) ? m_XRTargetHandleAlias : m_CameraDepthAttachment);
			num11 = (((((resolveFinalTarget2 ? 1 : 0) ^ 1) | ((((num36 | num7) != 0 && !(flag11 || flag12)) ? 1 : 0) & 1) | num2 | num40 | (flag35 ? 1 : 0) | num42) != 0) ? 1 : 0) & 1;
			goto IL_2949;
		}

		public override void SetupLights(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			m_ForwardLights.Setup(context, ref renderingData);
			if (renderingModeActual == RenderingMode.Deferred)
			{
				m_DeferredLights.SetupLights(context, ref renderingData);
			}
		}

		public override void SetupCullingParameters(ref global::UnityEngine.Rendering.ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
		{
			if (renderingModeActual == RenderingMode.ForwardPlus)
			{
				cullingParameters.cullingOptions |= global::UnityEngine.Rendering.CullingOptions.DisablePerObjectCulling;
			}
			int num = ((!UniversalRenderPipeline.asset.supportsMainLightShadows) ? ((UniversalRenderPipeline.asset.supportsAdditionalLightShadows ? 1 : 0) ^ 1) : 0);
			float maxShadowDistance = cameraData.maxShadowDistance;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			int num2 = num;
			float num3 = global::System.Math.Abs(0f - maxShadowDistance);
			float num4 = global::System.Math.Abs(maxShadowDistance);
			float num5 = 0f;
			float num6 = num4;
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			float num14;
			if (((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : ((!(num6 > num5)) ? num5 : num6)))))) * 1E-06f > epsilon * 8f)
			{
				float num9 = global::System.Math.Abs(maxShadowDistance);
				float num10 = 0f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : ((!(num11 > num10)) ? num10 : num11)))))) * 1E-06f;
			}
			else
			{
				num14 = epsilon * 8f;
			}
			if ((num2 | (((num3 < num14) ? 1 : 0) & 1)) != 0)
			{
				global::UnityEngine.Rendering.CullingOptions cullingOptions = cullingParameters.cullingOptions;
				cullingParameters.cullingOptions = (global::UnityEngine.Rendering.CullingOptions)((int)(cullingOptions & (global::UnityEngine.Rendering.CullingOptions.ForceEvenIfCameraIsNotActive | global::UnityEngine.Rendering.CullingOptions.OcclusionCull | global::UnityEngine.Rendering.CullingOptions.NeedsLighting | global::UnityEngine.Rendering.CullingOptions.NeedsReflectionProbes | global::UnityEngine.Rendering.CullingOptions.Stereo | global::UnityEngine.Rendering.CullingOptions.DisablePerObjectCulling)) | (int)((uint)cullingOptions >> 7 << 7));
			}
			if (renderingModeActual == RenderingMode.Deferred)
			{
				cullingParameters.maximumVisibleLights = 65535;
			}
			else
			{
				RenderingMode renderingMode = renderingModeActual;
				int maxVisibleAdditionalLights = UniversalRenderPipeline.maxVisibleAdditionalLights;
				if (renderingMode == RenderingMode.ForwardPlus)
				{
					cullingParameters.maximumVisibleLights = maxVisibleAdditionalLights;
					cullingParameters.reflectionProbeSortingCriteria = global::UnityEngine.Rendering.ReflectionProbeSortingCriteria.ImportanceThenSize;
				}
				else
				{
					cullingParameters.maximumVisibleLights = maxVisibleAdditionalLights + 1;
				}
			}
			cullingParameters.shadowDistance = cameraData.maxShadowDistance;
			cullingParameters.conservativeEnclosingSphere = UniversalRenderPipeline.asset.conservativeEnclosingSphere;
			cullingParameters.numIterationsEnclosingSphere = UniversalRenderPipeline.asset.numIterationsEnclosingSphere;
		}

		public override void FinishRendering(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			m_ColorBufferSystem.Clear();
			m_ActiveCameraColorAttachment = null;
			m_ActiveCameraDepthAttachment = null;
		}

		private void EnqueueDeferred(ref RenderingData renderingData, bool hasDepthPrepass, bool hasNormalPrepass, bool hasRenderingLayerPrepass, bool applyMainShadow, bool applyAdditionalShadow)
		{
			m_DeferredLights.Setup(ref renderingData, (!applyAdditionalShadow) ? null : m_AdditionalLightsShadowCasterPass, hasDepthPrepass, hasNormalPrepass, hasRenderingLayerPrepass, m_DepthTexture, m_ActiveCameraDepthAttachment, m_ActiveCameraColorAttachment);
			if (useRenderPassEnabled && m_DeferredLights.UseRenderPass)
			{
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
				m_GBufferPass.Configure(null, cameraTargetDescriptor);
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor2 = renderingData.cameraData.cameraTargetDescriptor;
				m_DeferredPass.Configure(null, cameraTargetDescriptor2);
			}
			EnqueuePass(m_GBufferPass);
			if (!useRenderPassEnabled || !m_DeferredLights.UseRenderPass)
			{
				m_GBufferCopyDepthPass.Setup(m_CameraDepthAttachment, m_DepthTexture);
				EnqueuePass(m_GBufferCopyDepthPass);
			}
			EnqueuePass(m_DeferredPass);
			EnqueuePass(m_RenderOpaqueForwardOnlyPass);
		}

		private RenderPassInputSummary GetRenderPassInputs(ref RenderingData renderingData)
		{
			RenderingMode renderingMode = m_RenderingMode;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRenderPass> list = activeRenderPassQueue;
			int num = 0;
			bool flag = false;
			sbyte b = 0;
			sbyte b2 = 0;
			sbyte b3 = 0;
			bool requiresColorTextureCreated = false;
			uint num2 = 250u;
			uint num3 = 550u;
			sbyte b4 = 0;
			sbyte b5 = 0;
			long num4 = 2362232013050L;
			while (num < list.Count)
			{
				ScriptableRenderPass scriptableRenderPass = list[num];
				if (scriptableRenderPass is DBufferRenderPass)
				{
					DBufferRenderPass dBufferRenderPass = scriptableRenderPass as DBufferRenderPass;
					requiresColorTextureCreated = true;
				}
				RenderPassEvent renderPassEvent = scriptableRenderPass.renderPassEvent;
				ScriptableRenderPassInput input = scriptableRenderPass.input;
				if ((input & ScriptableRenderPassInput.Depth) != 0)
				{
					ulong num5 = num2 | ((ulong)(((int)renderPassEvent >= (int)num3) ? num3 : ((uint)renderPassEvent)) << 32);
					num3 = (((int)renderPassEvent >= (int)num3) ? num3 : ((uint)renderPassEvent));
					num4 = (long)num5;
				}
				ScriptableRenderPassInput scriptableRenderPassInput = input & ScriptableRenderPassInput.Depth;
				ScriptableRenderPassInput scriptableRenderPassInput2 = (ScriptableRenderPassInput)(((uint)input >> 1) & 1);
				int num6 = (int)(scriptableRenderPassInput2 | scriptableRenderPassInput);
				list = activeRenderPassQueue;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num7 = num + 1;
				bool num8 = (((uint)input >> 3) & 1) != 0 || flag;
				sbyte b6 = (sbyte)((byte)b | (byte)((((int)scriptableRenderPassInput2 << 1 != 0) ? 1 : (((scriptableRenderPassInput != ScriptableRenderPassInput.None && (int)renderPassEvent <= ((renderingMode != RenderingMode.Deferred) ? 250 : 210)) ? 1 : 0) & 1)) & 0xFF));
				sbyte b7 = (sbyte)((byte)b2 | (byte)scriptableRenderPassInput2);
				sbyte b8 = (sbyte)((byte)(((uint)input >> 2) & 1) | (byte)b3);
				uint num9 = (uint)(((num6 != 0) ? ((long)((((int)renderPassEvent >= (int)num2) ? num2 : ((uint)renderPassEvent)) | ((ulong)num3 << 32))) : num4) & 0xFFFFFFFFL);
				uint num10 = (uint)((ulong)((num6 != 0) ? ((long)((((int)renderPassEvent >= (int)num2) ? num2 : ((uint)renderPassEvent)) | ((ulong)num3 << 32))) : num4) >> 32);
				sbyte b9 = (sbyte)((byte)b4 | (byte)scriptableRenderPassInput);
				sbyte b10 = (sbyte)((byte)(((uint)input >> 3) & 1) | (byte)b5);
				num4 = ((num6 != 0) ? ((long)((((int)renderPassEvent >= (int)num2) ? num2 : ((uint)renderPassEvent)) | ((ulong)num3 << 32))) : num4);
				b5 = b10;
				b4 = b9;
				num3 = num10;
				num2 = num9;
				b3 = b8;
				b2 = b7;
				b = b6;
				flag = num8;
				num = num7;
			}
			if (renderingData.cameraData.IsTemporalAAEnabled())
			{
				b5 = 1;
				b4 = 1;
			}
			else if (flag)
			{
				b4 = 1;
			}
			return new RenderPassInputSummary
			{
				requiresDepthTexture = ((byte)b4 != 0),
				requiresDepthPrepass = ((byte)b != 0),
				requiresNormalsTexture = ((byte)b2 != 0),
				requiresColorTexture = ((byte)b3 != 0),
				requiresColorTextureCreated = requiresColorTextureCreated,
				requiresMotionVectors = ((byte)b5 != 0),
				requiresDepthNormalAtEvent = (RenderPassEvent)num2,
				requiresDepthTextureEarliestEvent = (RenderPassEvent)num3
			};
		}

		private void CreateCameraRenderTarget(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.RenderTextureDescriptor descriptor, bool primedDepth, global::UnityEngine.Rendering.CommandBuffer cmd, ref CameraData cameraData)
		{
			global::UnityEngine.Rendering.ProfilingSampler createCameraRenderTarget = Profiling.createCameraRenderTarget;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(null, createCameraRenderTarget))
			{
				if (m_ColorBufferSystem.PeekBackBuffer() == null || m_ColorBufferSystem.PeekBackBuffer().nameID != global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget)
				{
					m_ActiveCameraColorAttachment = m_ColorBufferSystem.GetBackBuffer(cmd);
					ConfigureCameraColorTarget(m_ActiveCameraColorAttachment);
					cmd.SetGlobalTexture("_CameraColorTexture", m_ActiveCameraColorAttachment.nameID);
					cmd.SetGlobalTexture("_AfterPostProcessTexture", m_ActiveCameraColorAttachment.nameID);
				}
				global::UnityEngine.Rendering.RTHandle cameraDepthAttachment = m_CameraDepthAttachment;
				if (cameraDepthAttachment == null || cameraDepthAttachment.nameID != global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget)
				{
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
					renderTextureDescriptor.useMipMap = false;
					renderTextureDescriptor.autoGenerateMips = false;
					renderTextureDescriptor.bindMS = false;
					if (renderTextureDescriptor.msaaSamples >= 2 && global::UnityEngine.SystemInfo.supportsMultisampledTextures != 0)
					{
						if (IsDepthPrimingEnabled(ref cameraData))
						{
							renderTextureDescriptor.bindMS = true;
						}
						else
						{
							renderTextureDescriptor.bindMS = !RenderingUtils.MultisampleDepthResolveSupported() || m_CopyDepthMode != CopyDepthMode.AfterTransparents;
						}
					}
					if (global::UnityEngine.SystemInfo.graphicsDeviceType != global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2)
					{
						if (global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3)
						{
							renderTextureDescriptor.bindMS = false;
						}
					}
					else
					{
						renderTextureDescriptor.bindMS = false;
					}
					renderTextureDescriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
					if (cameraData.camera.name != "FinalBlitDynamicResolutionImageCamera")
					{
						global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
						renderTextureDescriptor2.depthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.D24_UNorm_S8_UInt;
						bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_CameraDepthAttachment, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor2, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraDepthAttachment");
						global::UnityEngine.Rendering.RTHandle cameraDepthAttachment2 = m_CameraDepthAttachment;
						cmd.SetGlobalTexture(value: cameraDepthAttachment2.nameID, name: cameraDepthAttachment2.name);
					}
				}
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(cmd);
			cmd.Clear();
		}

		private bool PlatformRequiresExplicitMsaaResolve()
		{
			if (global::UnityEngine.SystemInfo.supportsMultisampleAutoResolve)
			{
				if (!global::UnityEngine.Application.isMobilePlatform)
				{
					return global::UnityEngine.SystemInfo.graphicsDeviceType != global::UnityEngine.Rendering.GraphicsDeviceType.Metal;
				}
				return false;
			}
			return global::UnityEngine.SystemInfo.graphicsDeviceType != global::UnityEngine.Rendering.GraphicsDeviceType.Metal;
		}

		private bool RequiresIntermediateColorTexture(ref CameraData cameraData)
		{
			if (cameraData.renderType != CameraRenderType.Base || cameraData.resolveFinalTarget)
			{
				RenderingMode renderingMode = renderingModeActual;
				if (renderingMode == RenderingMode.Deferred)
				{
					return (byte)(renderingMode & (RenderingMode)0xFF) != 0;
				}
				bool isSceneViewCamera = cameraData.isSceneViewCamera;
				ImageScalingMode imageScalingMode = cameraData.imageScalingMode;
				global::UnityEngine.Rendering.TextureDimension dimension = ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).dimension;
				int num = ((((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).msaaSamples >= 2 && PlatformRequiresExplicitMsaaResolve()) ? 1 : 0);
				bool flag = cameraData.targetTexture != null;
				global::UnityEngine.Experimental.Rendering.XRPass xr = cameraData.xr;
				global::System.Collections.Generic.IEnumerator<global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer>> captureActions = cameraData.captureActions;
				int num2;
				bool flag3;
				if (!xr.enabled)
				{
					bool flag2 = imageScalingMode != ImageScalingMode.None;
					num2 = ((dimension == global::UnityEngine.Rendering.TextureDimension.Tex2D) ? 1 : 0) & 1;
					flag3 = flag2;
				}
				else
				{
					global::UnityEngine.Rendering.TextureDimension dimension2 = cameraData.xr.renderTargetDesc.dimension;
					num2 = ((dimension2 == dimension) ? 1 : 0) & 1;
					flag3 = false;
				}
				bool flag4;
				byte result;
				if (((((!cameraData.postProcessEnabled) ? cameraData.requiresOpaqueTexture : (m_PostProcessPasses.isCreated || cameraData.requiresOpaqueTexture)) ? 1 : 0) | num) != 0)
				{
					flag4 = true;
					result = 1;
				}
				else
				{
					bool isDefaultViewport = cameraData.isDefaultViewport;
					bool flag5 = !isDefaultViewport;
					result = (byte)(((!isDefaultViewport) ? 1u : 0u) & 1u);
					flag4 = flag5;
				}
				if (!isSceneViewCamera && flag)
				{
					return result != 0;
				}
				if ((((flag3 || isSceneViewCamera || flag4) ? 1 : (cameraData.isHdrEnabled ? 1 : (num2 ^ 1))) | (((captureActions != null) ? 1 : 0) & 1)) != 0)
				{
					return true;
				}
				return cameraData.requireSrgbConversion;
			}
			return true;
		}

		private bool CanCopyDepth(ref CameraData cameraData)
		{
			int msaaSamples = ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).msaaSamples;
			global::UnityEngine.Rendering.CopyTextureSupport copyTextureSupport = global::UnityEngine.SystemInfo.copyTextureSupport;
			bool flag = RenderingUtils.SupportsRenderTextureFormat(global::UnityEngine.RenderTextureFormat.Depth);
			int num = ((msaaSamples >= 2) ? (((global::UnityEngine.SystemInfo.supportsMultisampledTextures != 0) ? 1 : 0) & 1) : 0);
			int num2 = ((global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2) ? 1 : (((global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3) ? 1 : 0) & 1));
			return (num | ((((copyTextureSupport != global::UnityEngine.Rendering.CopyTextureSupport.None || flag) && msaaSamples < 2) ? 1 : 0) & 1)) != 0 && (num2 & num) == 0;
		}

		internal override void SwapColorBuffer(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			m_ColorBufferSystem.Swap();
			bool flag = m_ActiveCameraDepthAttachment.nameID != global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget;
			global::UnityEngine.Rendering.RTHandle backBuffer = m_ColorBufferSystem.GetBackBuffer(cmd);
			if (flag)
			{
				ConfigureCameraTarget(backBuffer, m_ColorBufferSystem.GetBufferA());
			}
			else
			{
				ConfigureCameraColorTarget(backBuffer);
			}
			m_ActiveCameraColorAttachment = m_ColorBufferSystem.GetBackBuffer(cmd);
			cmd.SetGlobalTexture("_CameraColorTexture", m_ActiveCameraColorAttachment.nameID);
			cmd.SetGlobalTexture("_AfterPostProcessTexture", m_ActiveCameraColorAttachment.nameID);
		}

		internal override global::UnityEngine.Rendering.RTHandle GetCameraColorFrontBuffer(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			return m_ColorBufferSystem.GetFrontBuffer(cmd);
		}

		internal override global::UnityEngine.Rendering.RTHandle GetCameraColorBackBuffer(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			return m_ColorBufferSystem.GetBackBuffer(cmd);
		}

		internal override void EnableSwapBufferMSAA(bool enable)
		{
			m_ColorBufferSystem.EnableMSAA(enable);
		}

		private void CleanupRenderGraphResources()
		{
			m_RenderGraphCameraColorHandle?.Release();
			m_RenderGraphCameraDepthHandle?.Release();
		}

		internal static global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle CreateRenderGraphTexture(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.RenderTextureDescriptor desc, string name, bool clear, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Clamp)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc textureDesc = default;
			textureDesc = new global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc(desc.width, desc.height);
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = desc;
			bool bindMS = renderTextureDescriptor.bindMS;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = renderTextureDescriptor.graphicsFormat;
			int depthBufferBits = renderTextureDescriptor.depthBufferBits;
			return renderGraph.CreateTexture(new global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc
			{
				sizeMode = textureDesc.sizeMode,
				width = textureDesc.width,
				height = textureDesc.height,
				slices = renderTextureDescriptor.volumeDepth,
				scale = textureDesc.scale,
				func = textureDesc.func,
				depthBufferBits = (global::UnityEngine.Rendering.DepthBits)depthBufferBits,
				colorFormat = graphicsFormat,
				filterMode = filterMode,
				wrapMode = wrapMode,
				dimension = desc.dimension,
				useMipMap = textureDesc.useMipMap,
				autoGenerateMips = textureDesc.autoGenerateMips,
				isShadowMap = textureDesc.isShadowMap,
				anisoLevel = textureDesc.anisoLevel,
				mipMapBias = textureDesc.mipMapBias,
				msaaSamples = (global::UnityEngine.Rendering.MSAASamples)renderTextureDescriptor.msaaSamples,
				bindTextureMS = bindMS,
				useDynamicScale = textureDesc.useDynamicScale,
				memoryless = textureDesc.memoryless,
				vrUsage = textureDesc.vrUsage,
				name = name,
				fastMemoryDesc = textureDesc.fastMemoryDesc,
				fallBackToBlackTexture = textureDesc.fallBackToBlackTexture,
				disableFallBackToImportedTexture = textureDesc.disableFallBackToImportedTexture,
				clearBuffer = clear,
				clearColor = textureDesc.clearColor
			});
		}

		private bool RequiresColorAndDepthTextures(out bool createColorTexture, out bool createDepthTexture, ref RenderingData renderingData, RenderPassInputSummary renderPassInputs)
		{
			bool isPreviewCamera = renderingData.cameraData.isPreviewCamera;
			int num;
			int num2;
			if (!renderPassInputs.requiresDepthTexture)
			{
				if (renderingData.cameraData.requiresDepthTexture)
				{
					bool flag = CanCopyDepth(ref renderingData.cameraData);
					num = ((!flag) ? 1 : 0) & 1;
					num2 = 0;
				}
				else if (m_DepthPrimingMode == DepthPrimingMode.Forced)
				{
					bool flag = CanCopyDepth(ref renderingData.cameraData);
					num = ((!flag) ? 1 : 0) & 1;
					num2 = 0;
				}
				else
				{
					num2 = 1;
					num = 0;
				}
			}
			else
			{
				bool flag = CanCopyDepth(ref renderingData.cameraData);
				num = ((!flag) ? 1 : 0) & 1;
				num2 = 0;
			}
			bool isSceneViewCamera = renderingData.cameraData.isSceneViewCamera;
			bool flag2;
			bool flag3;
			if (rendererFeatures.Count != 0)
			{
				if (m_IntermediateTextureMode != IntermediateTextureMode.Always)
				{
					flag2 = false;
					flag3 = false;
				}
				else
				{
					bool flag4 = !isPreviewCamera;
					flag3 = !isPreviewCamera;
					flag2 = flag4;
				}
			}
			else
			{
				flag2 = false;
				flag3 = false;
			}
			createColorTexture = flag2;
			bool flag5 = RequiresIntermediateColorTexture(ref renderingData.cameraData);
			createColorTexture = (flag3 || flag5) && !isPreviewCamera;
			createDepthTexture = (((num2 == 0) ? (((((renderPassInputs.requiresNormalsTexture || renderPassInputs.requiresDepthPrepass || isPreviewCamera) ? 1 : 0) & 1) | num | (isSceneViewCamera ? 1 : 0)) ^ 1) : 0) & 0xFF) != 0;
			bool resolveFinalTarget = renderingData.cameraData.resolveFinalTarget;
			createDepthTexture = (byte)(sbyte)((byte)(sbyte)((resolveFinalTarget ? 1 : 0) ^ 1) | (byte)(((num2 == 0) ? (((((renderPassInputs.requiresNormalsTexture || renderPassInputs.requiresDepthPrepass || isPreviewCamera) ? 1 : 0) & 1) | num | (isSceneViewCamera ? 1 : 0)) ^ 1) : 0) & 0xFF)) != 0;
			sbyte b = (sbyte)((renderingModeActual == RenderingMode.Deferred) ? ((sbyte)((useRenderPassEnabled ? 1 : 0) ^ 1)) : 0);
			createDepthTexture = (byte)(sbyte)((byte)b | (byte)(sbyte)((byte)(sbyte)((resolveFinalTarget ? 1 : 0) ^ 1) | (byte)(((num2 == 0) ? (((((renderPassInputs.requiresNormalsTexture || renderPassInputs.requiresDepthPrepass || isPreviewCamera) ? 1 : 0) & 1) | num | (isSceneViewCamera ? 1 : 0)) ^ 1) : 0) & 0xFF))) != 0;
			DepthPrimingMode depthPrimingMode = m_DepthPrimingMode;
			createDepthTexture = (byte)(sbyte)((byte)(sbyte)((byte)b | (byte)(sbyte)((byte)(sbyte)((resolveFinalTarget ? 1 : 0) ^ 1) | (byte)(((num2 == 0) ? (((((renderPassInputs.requiresNormalsTexture || renderPassInputs.requiresDepthPrepass || isPreviewCamera) ? 1 : 0) & 1) | num | (isSceneViewCamera ? 1 : 0)) ^ 1) : 0) & 0xFF))) | (byte)(((depthPrimingMode == DepthPrimingMode.Forced) ? 1 : 0) & 1)) != 0;
			if (((CameraData)renderingData.cameraData).xr.enabled)
			{
				bool flag6 = createColorTexture;
				createColorTexture = createDepthTexture | flag6;
			}
			if (global::UnityEngine.SystemInfo.graphicsDeviceType != global::UnityEngine.Rendering.GraphicsDeviceType.Vulkan)
			{
				bool flag7 = createColorTexture;
				createColorTexture = createDepthTexture | flag7;
			}
			bool flag8 = IsDepthPrimingEnabled(ref renderingData.cameraData);
			bool flag11;
			if (((((renderPassInputs.requiresNormalsTexture || renderPassInputs.requiresDepthPrepass || isPreviewCamera) ? 1 : 0) & 1) | num | (isSceneViewCamera ? 1 : 0)) != 0)
			{
				bool flag9 = createDepthTexture;
				bool flag10 = createColorTexture;
				if (!(flag10 | flag9))
				{
					flag8 = flag8 && ((((renderPassInputs.requiresNormalsTexture || renderPassInputs.requiresDepthPrepass || isPreviewCamera) ? 1 : 0) & 1) | num | (isSceneViewCamera ? 1 : 0)) != 0;
					flag11 = false;
				}
				else
				{
					RenderingMode renderingMode = m_RenderingMode;
					if (renderingMode != RenderingMode.Forward)
					{
						flag8 = flag8 && ((((renderPassInputs.requiresNormalsTexture || renderPassInputs.requiresDepthPrepass || isPreviewCamera) ? 1 : 0) & 1) | num | (isSceneViewCamera ? 1 : 0)) != 0 && (flag10 | flag9);
						flag11 = false;
					}
					else if (renderingData.cameraData.renderType != CameraRenderType.Base)
					{
						flag11 = renderingData.cameraData.clearDepth;
						flag8 = flag8 && ((((renderPassInputs.requiresNormalsTexture || renderPassInputs.requiresDepthPrepass || isPreviewCamera) ? 1 : 0) & 1) | num | (isSceneViewCamera ? 1 : 0)) != 0 && (flag10 | flag9) && renderingMode == RenderingMode.Forward;
					}
					else
					{
						bool num3 = flag8 && ((((renderPassInputs.requiresNormalsTexture || renderPassInputs.requiresDepthPrepass || isPreviewCamera) ? 1 : 0) & 1) | num | (isSceneViewCamera ? 1 : 0)) != 0 && (flag10 | flag9) && renderingMode == RenderingMode.Forward;
						flag11 = true;
						flag8 = num3;
					}
				}
			}
			else
			{
				flag11 = false;
			}
			bool flag12 = useRenderPassEnabled;
			if ((flag8 && flag11) | flag12)
			{
				bool flag13 = createColorTexture;
				createColorTexture = createDepthTexture | flag13;
			}
			int num4;
			if (renderingData.cameraData.renderType != CameraRenderType.Base)
			{
				num4 = (createDepthTexture ? 1 : 0);
			}
			else
			{
				global::UnityEngine.Camera.SceneViewFilterMode sceneViewFilterMode = renderingData.cameraData.camera.sceneViewFilterMode;
				bool flag14 = createColorTexture;
				bool flag15 = createDepthTexture;
				createDepthTexture = sceneViewFilterMode != global::UnityEngine.Camera.SceneViewFilterMode.ShowFiltered && (flag15 | flag14);
				num4 = ((sceneViewFilterMode != global::UnityEngine.Camera.SceneViewFilterMode.ShowFiltered && (flag15 | flag14)) ? 1 : 0) & 1;
			}
			return (num4 | (createColorTexture ? 1 : 0)) != 0;
		}

		private void CreateRenderGraphCameraRenderTargets(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier;
			if (renderingData.cameraData.targetTexture != null)
			{
				global::UnityEngine.RenderTexture targetTexture = renderingData.cameraData.targetTexture;
				renderTargetIdentifier = default;
				renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(targetTexture);
			}
			else
			{
				renderTargetIdentifier = global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget;
			}
			if (((CameraData)renderingData.cameraData).xr.enabled)
			{
				renderTargetIdentifier = ((CameraData)renderingData.cameraData).xr.renderTarget;
			}
			frameResources.backBufferColor = renderGraph.ImportBackbuffer(renderTargetIdentifier);
			RenderPassInputSummary renderPassInputs = GetRenderPassInputs(ref renderingData);
			if (renderingData.cameraData.renderType == CameraRenderType.Base)
			{
				m_UseIntermediateTexture = RequiresColorAndDepthTextures(out var _, out var _, ref renderingData, renderPassInputs);
			}
			if (m_UseIntermediateTexture)
			{
				global::UnityEngine.RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
				descriptor.useMipMap = false;
				descriptor.autoGenerateMips = false;
				descriptor.depthBufferBits = 0;
				bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_RenderGraphCameraColorHandle, in descriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraTargetAttachment");
			}
			if (m_UseIntermediateTexture)
			{
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor.useMipMap = false;
				cameraTargetDescriptor.autoGenerateMips = false;
				cameraTargetDescriptor.bindMS = false;
				if (cameraTargetDescriptor.msaaSamples >= 2 && global::UnityEngine.SystemInfo.supportsMultisampledTextures != 0)
				{
					cameraTargetDescriptor.bindMS = true;
				}
				if (global::UnityEngine.SystemInfo.graphicsDeviceType != global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2)
				{
					if (global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3)
					{
						cameraTargetDescriptor.bindMS = false;
					}
				}
				else
				{
					cameraTargetDescriptor.bindMS = false;
				}
				cameraTargetDescriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
				renderTextureDescriptor.depthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.D24_UNorm_S8_UInt;
				bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_RenderGraphCameraDepthHandle, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraDepthAttachment");
			}
			RenderGraphFrameResources renderGraphFrameResources = frameResources;
			if (m_UseIntermediateTexture)
			{
				renderGraphFrameResources.cameraDepth = renderGraph.ImportTexture(m_RenderGraphCameraDepthHandle);
				frameResources.cameraColor = renderGraph.ImportTexture(m_RenderGraphCameraColorHandle);
				if (frameResources.cameraColor.IsValid())
				{
					m_ActiveRenderGraphColor = frameResources.cameraColor;
					m_TargetIsBackbuffer = false;
				}
				if (frameResources.cameraDepth.IsValid())
				{
					m_ActiveRenderGraphDepth = frameResources.cameraDepth;
				}
			}
			else
			{
				m_ActiveRenderGraphColor = renderGraphFrameResources.backBufferColor;
				m_ActiveRenderGraphDepth = frameResources.backBufferColor;
				m_TargetIsBackbuffer = true;
			}
			global::UnityEngine.Rendering.SupportedRenderingFeatures.active.motionVectors = true;
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor2 = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor2.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16_SFloat;
			cameraTargetDescriptor2.depthBufferBits = 0;
			RenderGraphFrameResources renderGraphFrameResources2 = frameResources;
			global::UnityEngine.RenderTextureDescriptor desc = cameraTargetDescriptor2;
			desc.msaaSamples = 1;
			renderGraphFrameResources2.motionVectorColor = CreateRenderGraphTexture(renderGraph, desc, "_MotionVectorTexture", clear: true);
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor3 = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor3.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
			cameraTargetDescriptor3.depthBufferBits = ((cameraTargetDescriptor3.depthBufferBits == 0) ? 32 : cameraTargetDescriptor3.depthBufferBits);
			RenderGraphFrameResources renderGraphFrameResources3 = frameResources;
			global::UnityEngine.RenderTextureDescriptor desc2 = cameraTargetDescriptor3;
			desc2.msaaSamples = 1;
			renderGraphFrameResources3.motionVectorDepth = CreateRenderGraphTexture(renderGraph, desc2, "_MotionVectorDepthTexture", clear: true);
		}

		internal override void OnRecordRenderGraph(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			useRenderPassEnabled = false;
			CreateRenderGraphCameraRenderTargets(renderGraph, context, ref renderingData);
			SetupRenderGraphCameraProperties(renderGraph, ref renderingData, m_TargetIsBackbuffer);
			OnBeforeRendering(renderGraph, default, ref renderingData);
			OnMainRendering(renderGraph, context, ref renderingData);
			OnAfterRendering(renderGraph, context, ref renderingData);
		}

		internal override void OnFinishRenderGraphRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (renderingModeActual == RenderingMode.Deferred)
			{
				m_DeferredPass.OnCameraCleanup(renderingData.commandBuffer);
			}
			m_CopyDepthPass.OnCameraCleanup(renderingData.commandBuffer);
			m_DepthNormalPrepass.OnCameraCleanup(renderingData.commandBuffer);
		}

		private void OnBeforeRendering(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			bool flag = m_MainLightShadowCasterPass.Setup(ref renderingData);
			if (flag)
			{
				global::UnityEngine.Rendering.Universal.Internal.MainLightShadowCasterPass mainLightShadowCasterPass = m_MainLightShadowCasterPass;
				frameResources.mainShadowsTexture = mainLightShadowCasterPass.Render(renderGraph, ref renderingData);
			}
			if (m_AdditionalLightsShadowCasterPass.Setup(ref renderingData))
			{
				global::UnityEngine.Rendering.Universal.Internal.AdditionalLightsShadowCasterPass additionalLightsShadowCasterPass = m_AdditionalLightsShadowCasterPass;
				frameResources.additionalShadowsTexture = additionalLightsShadowCasterPass.Render(renderGraph, ref renderingData);
				SetupRenderGraphCameraProperties(renderGraph, ref renderingData, m_TargetIsBackbuffer);
			}
			else if (flag)
			{
				SetupRenderGraphCameraProperties(renderGraph, ref renderingData, m_TargetIsBackbuffer);
			}
		}

		private void OnMainRendering(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (renderingData.cameraData.renderType != CameraRenderType.Base)
			{
				if (renderingData.cameraData.clearDepth)
				{
					ClearTargetsPass.Render(renderGraph, null, global::UnityEngine.Rendering.RTClearFlags.Depth, renderingData.cameraData.backgroundColor);
				}
			}
			else
			{
				ClearTargetsPass.Render(renderGraph, null, global::UnityEngine.Rendering.RTClearFlags.All, renderingData.cameraData.backgroundColor);
			}
			RecordCustomRenderGraphPasses(renderGraph, context, ref renderingData, RenderPassEvent.BeforeRenderingPrePasses);
			RenderGraphFrameResources renderGraphFrameResources = frameResources;
			m_DepthNormalPrepass.Render(renderGraph, out renderGraphFrameResources.cameraDepthTexture, out renderGraphFrameResources.cameraNormalsTexture, ref renderingData);
			RenderGraphFrameResources renderGraphFrameResources2 = frameResources;
			m_DepthPrepass.Render(renderGraph, out renderGraphFrameResources2.cameraDepthTexture, ref renderingData);
			if (m_PostProcessPasses.isCreated)
			{
				RenderGraphFrameResources renderGraphFrameResources3 = frameResources;
				if (renderGraphFrameResources3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				((PostProcessPasses)m_PostProcessPasses).colorGradingLutPass.Render(renderGraph, out renderGraphFrameResources3.internalColorLut, ref renderingData);
			}
			if (((CameraData)renderingData.cameraData).xr.hasValidOcclusionMesh)
			{
				RenderGraphFrameResources renderGraphFrameResources4 = frameResources;
				m_XROcclusionMeshPass.Render(renderGraph, in renderGraphFrameResources4.cameraDepth, ref renderingData);
			}
			global::UnityEngine.Rendering.Universal.Internal.DrawObjectsPass drawObjectsPass;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle mainShadowsTexture;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle additionalShadowsTexture;
			if (renderingModeActual == RenderingMode.Deferred)
			{
				m_DeferredLights.Setup(m_AdditionalLightsShadowCasterPass);
				global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights = m_DeferredLights;
				if (deferredLights != null)
				{
					deferredLights.UseRenderPass = false;
					deferredLights.ResolveMixedLightingMode(ref renderingData);
					m_DeferredLights.IsOverlay = renderingData.cameraData.renderType == CameraRenderType.Overlay;
				}
				m_GBufferPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, ref renderingData, ref frameResources);
				RenderGraphFrameResources renderGraphFrameResources5 = frameResources;
				m_GBufferCopyDepthPass.Render(renderGraph, out renderGraphFrameResources5.cameraDepthTexture, in renderGraphFrameResources5.cameraDepth, ref renderingData);
				RenderGraphFrameResources renderGraphFrameResources6 = frameResources;
				m_DeferredPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, renderGraphFrameResources6.gbuffer, ref renderingData);
				RenderGraphFrameResources renderGraphFrameResources7 = frameResources;
				drawObjectsPass = m_RenderOpaqueForwardOnlyPass;
				mainShadowsTexture = renderGraphFrameResources7.mainShadowsTexture;
				additionalShadowsTexture = renderGraphFrameResources7.additionalShadowsTexture;
			}
			else
			{
				drawObjectsPass = m_RenderOpaqueForwardPass;
				RenderGraphFrameResources renderGraphFrameResources8 = frameResources;
				mainShadowsTexture = renderGraphFrameResources8.mainShadowsTexture;
				additionalShadowsTexture = renderGraphFrameResources8.additionalShadowsTexture;
			}
			drawObjectsPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, mainShadowsTexture, additionalShadowsTexture, ref renderingData);
			if (renderingData.cameraData.renderType == CameraRenderType.Base)
			{
				m_DrawSkyboxPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, ref renderingData);
			}
			RenderGraphFrameResources renderGraphFrameResources9 = frameResources;
			m_CopyDepthPass.Render(renderGraph, out renderGraphFrameResources9.cameraDepthTexture, in m_ActiveRenderGraphDepth, ref renderingData);
			UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
			RenderGraphFrameResources renderGraphFrameResources10 = frameResources;
			if (renderGraphFrameResources10 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle = m_CopyColorPass.Render(downsampling: asset.opaqueDownsampling, renderGraph: renderGraph, destination: out renderGraphFrameResources10.cameraOpaqueTexture, source: in m_ActiveRenderGraphColor, renderingData: ref renderingData);
			RenderGraphFrameResources renderGraphFrameResources11 = frameResources;
			m_MotionVectorPass.Render(renderGraph, ref renderGraphFrameResources11.cameraDepth, in renderGraphFrameResources11.motionVectorColor, in renderGraphFrameResources11.motionVectorDepth, ref renderingData);
			TransparentSettingsPass transparentSettingsPass = m_TransparentSettingsPass;
			m_RenderTransparentForwardPass.m_ShouldTransparentsReceiveShadows = !transparentSettingsPass.Setup(ref renderingData);
			RenderGraphFrameResources renderGraphFrameResources12 = frameResources;
			m_RenderTransparentForwardPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, renderGraphFrameResources12.mainShadowsTexture, renderGraphFrameResources12.additionalShadowsTexture, ref renderingData);
			m_OnRenderObjectCallbackPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, ref renderingData);
		}

		private void OnAfterRendering(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (global::UnityEngine.Rendering.DebugDisplaySettings<global::UnityEngine.Rendering.Universal.UniversalRenderPipelineDebugDisplaySettings>.Instance.renderingSettings.sceneOverrideMode == DebugSceneOverrideMode.None)
			{
				DrawRenderGraphGizmos(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, global::UnityEngine.Rendering.GizmoSubset.PreImageEffects, ref renderingData);
				DrawRenderGraphGizmos(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, global::UnityEngine.Rendering.GizmoSubset.PostImageEffects, ref renderingData);
			}
			if (!m_TargetIsBackbuffer && renderingData.cameraData.resolveFinalTarget)
			{
				RenderGraphFrameResources renderGraphFrameResources = frameResources;
				m_FinalBlitPass.Render(renderGraph, ref renderingData, renderGraphFrameResources.cameraColor, renderGraphFrameResources.backBufferColor, renderGraphFrameResources.overlayUITexture);
			}
		}

		static UniversalRenderer()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId>();
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			list.Add(new global::UnityEngine.Rendering.ShaderTagId("DepthNormalsOnly"));
			k_DepthNormalsOnly = list;
			m_UseIntermediateTexture = false;
		}
	}
}
