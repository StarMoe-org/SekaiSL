using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	internal class Renderer2D : ScriptableRenderer
	{
		private struct RenderPassInputSummary
		{
			internal bool requiresDepthTexture;

			internal bool requiresColorTexture;
		}

		internal const int k_DepthBufferBits = 32;

		private const int k_FinalBlitPassQueueOffset = 1;

		private const int k_AfterFinalBlitPassQueueOffset = 2;

		private Render2DLightingPass m_Render2DLightingPass;

		private PixelPerfectBackgroundPass m_PixelPerfectBackgroundPass;

		private UpscalePass m_UpscalePass;

		private global::UnityEngine.Rendering.Universal.Internal.FinalBlitPass m_FinalBlitPass;

		private DrawScreenSpaceUIPass m_DrawOffscreenUIPass;

		private DrawScreenSpaceUIPass m_DrawOverlayUIPass;

		private Light2DCullResult m_LightCullResult;

		internal global::UnityEngine.Rendering.Universal.Internal.RenderTargetBufferSystem m_ColorBufferSystem;

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Create Camera Textures");

		private bool m_UseDepthStencilBuffer = true;

		private bool m_CreateColorTexture;

		private bool m_CreateDepthTexture;

		private global::UnityEngine.Rendering.RTHandle m_ColorTextureHandle;

		private global::UnityEngine.Rendering.RTHandle m_DepthTextureHandle;

		private global::UnityEngine.Material m_BlitMaterial;

		private global::UnityEngine.Material m_BlitHDRMaterial;

		private global::UnityEngine.Material m_SamplingMaterial;

		private Renderer2DData m_Renderer2DData;

		private PostProcessPasses m_PostProcessPasses;

		internal bool createColorTexture => m_CreateColorTexture;

		internal bool createDepthTexture => m_CreateDepthTexture;

		internal global::UnityEngine.Rendering.Universal.Internal.ColorGradingLutPass colorGradingLutPass => ((PostProcessPasses)m_PostProcessPasses).colorGradingLutPass;

		internal PostProcessPass postProcessPass => ((PostProcessPasses)m_PostProcessPasses).postProcessPass;

		internal PostProcessPass finalPostProcessPass => ((PostProcessPasses)m_PostProcessPasses).finalPostProcessPass;

		internal global::UnityEngine.Rendering.RTHandle afterPostProcessColorHandle => m_PostProcessPasses.m_AfterPostProcessColor;

		internal global::UnityEngine.Rendering.RTHandle colorGradingLutHandle => m_PostProcessPasses.m_ColorGradingLut;

		public override int SupportedCameraStackingTypes()
		{
			return 3;
		}

		public Renderer2D(Renderer2DData data)
			: base(data)
		{
			m_BlitMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(data.blitShader);
			m_BlitHDRMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(data.blitHDROverlay);
			m_SamplingMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(data.samplingShader);
			m_Render2DLightingPass = new Render2DLightingPass(data, m_BlitMaterial, m_SamplingMaterial);
			m_PixelPerfectBackgroundPass = new PixelPerfectBackgroundPass(RenderPassEvent.AfterRenderingTransparents);
			m_UpscalePass = new UpscalePass(RenderPassEvent.AfterRenderingPostProcessing, m_BlitMaterial);
			m_FinalBlitPass = new global::UnityEngine.Rendering.Universal.Internal.FinalBlitPass((RenderPassEvent)1001, m_BlitMaterial, m_BlitHDRMaterial);
			m_DrawOffscreenUIPass = new DrawScreenSpaceUIPass(RenderPassEvent.BeforeRenderingPostProcessing, renderOffscreen: true);
			m_DrawOverlayUIPass = new DrawScreenSpaceUIPass((RenderPassEvent)1002, renderOffscreen: false);
			m_ColorBufferSystem = new global::UnityEngine.Rendering.Universal.Internal.RenderTargetBufferSystem("_CameraColorAttachment");
			PostProcessParams postProcessParams = PostProcessParams.Create();
			global::UnityEngine.Material blitMaterial = m_BlitMaterial;
			PostProcessData postProcessData = data.postProcessData;
			PostProcessPasses postProcessPasses = default;
			PostProcessParams postProcessParams2 = new PostProcessParams
			{
				blitMaterial = blitMaterial,
				requestHDRFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32
			};
			m_PostProcessPasses = new PostProcessPasses(postProcessData, ref postProcessParams2);
			bool useDepthStencilBuffer = data.useDepthStencilBuffer;
			m_Renderer2DData = data;
			m_UseDepthStencilBuffer = useDepthStencilBuffer;
			supportedRenderingFeatures = new RenderingFeatures();
			m_LightCullResult = new Light2DCullResult();
			m_Renderer2DData.lightCullResult = m_LightCullResult;
			bool flag = global::UnityEngine.Rendering.Blitter.GetBlitMaterial(global::UnityEngine.Rendering.TextureDimension.Tex2D) == null;
			UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
			if (asset != null)
			{
				ScriptableRendererData[] rendererDataList = asset.m_RendererDataList;
				int num = rendererDataList.Length;
				if (num >= 1 && (long)(uint)num != 0L)
				{
					long num2 = (uint)num;
					long num3 = 0L;
					while (true)
					{
						if (num2 == 0L)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						ScriptableRendererData scriptableRendererData = rendererDataList[(nint)num3];
						if (scriptableRendererData is not null)
						{
							bool flag2 = scriptableRendererData is UniversalRendererData;
							if (flag2 && flag2)
							{
								break;
							}
						}
						if (num2 == 1L)
						{
							goto IL_0406;
						}
						num2 += -1L;
						num3++;
					}
					goto IL_0466;
				}
			}
			goto IL_0406;
			IL_0466:
			global::UnityEngine.Rendering.LensFlareCommonSRP.maxLensFlareWithOcclusionTemporalSample = 1;
			global::UnityEngine.Rendering.LensFlareCommonSRP.mergeNeeded = 0;
			global::UnityEngine.Rendering.LensFlareCommonSRP.Initialize();
			return;
			IL_0406:
			if (!flag)
			{
				global::UnityEngine.Rendering.LensFlareCommonSRP.maxLensFlareWithOcclusionTemporalSample = 1;
				global::UnityEngine.Rendering.LensFlareCommonSRP.mergeNeeded = 0;
				global::UnityEngine.Rendering.LensFlareCommonSRP.Initialize();
				return;
			}
			global::UnityEngine.Rendering.Blitter.Initialize(data.blitShader, data.coreBlitColorAndDepthPS);
			goto IL_0466;
		}

		protected override void Dispose(bool disposing)
		{
			m_Renderer2DData.Dispose();
			m_PostProcessPasses.Dispose();
			m_ColorTextureHandle?.Release();
			m_DepthTextureHandle?.Release();
			ReleaseRenderTargets();
			m_UpscalePass.Dispose();
			m_FinalBlitPass?.Dispose();
			m_DrawOffscreenUIPass?.Dispose();
			m_DrawOverlayUIPass?.Dispose();
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_BlitMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_BlitHDRMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_SamplingMaterial);
			global::UnityEngine.Rendering.Blitter.Cleanup();
			base.Dispose(disposing: false);
		}

		internal override void ReleaseRenderTargets()
		{
			m_ColorBufferSystem.Dispose();
			m_PostProcessPasses.ReleaseRenderTargets();
		}

		public Renderer2DData GetRenderer2DData()
		{
			return m_Renderer2DData;
		}

		private RenderPassInputSummary GetRenderPassInputs(ref RenderingData renderingData, ref CameraData cameraData)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRenderPass> list = activeRenderPassQueue;
			int num = 0;
			sbyte b = 0;
			sbyte b2 = 0;
			int num2 = 0;
			while (num < list.Count)
			{
				sbyte b3 = (sbyte)(byte)list[num].input;
				list = activeRenderPassQueue;
				num++;
				b = (sbyte)((byte)(sbyte)((byte)b3 & (byte)1) | (byte)b);
				b2 = (sbyte)((byte)(sbyte)((byte)(sbyte)((uint)(byte)b3 >> (2 & 7)) & (byte)1) | (byte)b2);
				num2 = (byte)(sbyte)((byte)(sbyte)((uint)(byte)b3 >> (2 & 7)) & (byte)1) | num2;
			}
			bool postProcessEnabled = cameraData.postProcessEnabled;
			sbyte b4;
			if (postProcessEnabled)
			{
				b4 = 1;
			}
			else
			{
				bool isHdrEnabled = cameraData.isHdrEnabled;
				if (isHdrEnabled)
				{
					b4 = 1;
				}
				else
				{
					bool isSceneViewCamera = cameraData.isSceneViewCamera;
					if (isSceneViewCamera)
					{
						b2 = (sbyte)(byte)(((!postProcessEnabled) ? (num2 & 0xFF) : 0) & 0xFF);
						b4 = 1;
					}
					else
					{
						bool isDefaultViewport = cameraData.isDefaultViewport;
						if (isDefaultViewport)
						{
							bool requireSrgbConversion = cameraData.requireSrgbConversion;
							if (requireSrgbConversion)
							{
								b2 = (sbyte)(byte)(((!isSceneViewCamera) ? ((!isHdrEnabled) ? ((!postProcessEnabled) ? (num2 & 0xFF) : 0) : 0) : 0) & 0xFF);
								b4 = 1;
							}
							else
							{
								bool resolveFinalTarget = cameraData.resolveFinalTarget;
								if (resolveFinalTarget)
								{
									bool useCameraSortingLayerTexture = m_Renderer2DData.useCameraSortingLayerTexture;
									if (useCameraSortingLayerTexture)
									{
										b2 = (sbyte)(byte)(((!requireSrgbConversion) ? (isDefaultViewport ? ((!isSceneViewCamera) ? ((!isHdrEnabled) ? ((!postProcessEnabled) ? (num2 & 0xFF) : 0) : 0) : 0) : 0) : 0) & 0xFF);
										b4 = 1;
									}
									else
									{
										float renderScale = cameraData.renderScale;
										float epsilon = global::UnityEngine.Mathf.Epsilon;
										float num3 = global::System.Math.Abs(1f - renderScale);
										float num4 = global::System.Math.Abs(renderScale);
										float num5 = 1f;
										float num6 = num4;
										uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
										uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
										float num14;
										if (((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : ((!(num6 > num5)) ? num5 : num6)))))) * 1E-06f > epsilon * 8f)
										{
											float num9 = global::System.Math.Abs(renderScale);
											float num10 = 1f;
											float num11 = num9;
											uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
											uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
											num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : ((!(num11 > num10)) ? num10 : num11)))))) * 1E-06f;
										}
										else
										{
											num14 = epsilon * 8f;
										}
										if (num3 < num14)
										{
											DebugHandler debugHandler = DebugHandler;
											if (debugHandler != null)
											{
												bool flag = debugHandler.WriteToDebugScreenTexture(ref cameraData);
												b2 = (sbyte)(byte)(((!useCameraSortingLayerTexture) ? (resolveFinalTarget ? ((!requireSrgbConversion) ? (isDefaultViewport ? ((!isSceneViewCamera) ? ((!isHdrEnabled) ? ((!postProcessEnabled) ? (num2 & 0xFF) : 0) : 0) : 0) : 0) : 0) : 0) : 0) & 0xFF);
												b4 = (flag ? ((sbyte)1) : ((sbyte)0));
											}
											else
											{
												b2 = (sbyte)(byte)(((!useCameraSortingLayerTexture) ? (resolveFinalTarget ? ((!requireSrgbConversion) ? (isDefaultViewport ? ((!isSceneViewCamera) ? ((!isHdrEnabled) ? ((!postProcessEnabled) ? (num2 & 0xFF) : 0) : 0) : 0) : 0) : 0) : 0) : 0) & 0xFF);
												b4 = 0;
											}
										}
										else
										{
											b2 = (sbyte)(byte)((resolveFinalTarget ? ((!requireSrgbConversion) ? (isDefaultViewport ? ((!isSceneViewCamera) ? ((!isHdrEnabled) ? ((!postProcessEnabled) ? (num2 & 0xFF) : 0) : 0) : 0) : 0) : 0) : 0) & 0xFF);
											b4 = 1;
										}
									}
								}
								else
								{
									b2 = (sbyte)(byte)((isDefaultViewport ? ((!isSceneViewCamera) ? ((!isHdrEnabled) ? ((!postProcessEnabled) ? (num2 & 0xFF) : 0) : 0) : 0) : 0) & 0xFF);
									b4 = 1;
								}
							}
						}
						else
						{
							b2 = (sbyte)(byte)(((!isHdrEnabled) ? ((!postProcessEnabled) ? (num2 & 0xFF) : 0) : 0) & 0xFF);
							b4 = 1;
						}
					}
				}
			}
			bool flag2 = !cameraData.resolveFinalTarget && m_UseDepthStencilBuffer;
			return new RenderPassInputSummary
			{
				requiresDepthTexture = ((byte)(sbyte)((flag2 ? 1u : 0u) | (uint)(byte)b) != 0),
				requiresColorTexture = ((byte)(sbyte)((byte)b4 | (byte)b2) != 0)
			};
		}

		private void CreateRenderTextures(ref RenderPassInputSummary renderPassInputs, global::UnityEngine.Rendering.CommandBuffer cmd, ref CameraData cameraData, bool forceCreateColorTexture, global::UnityEngine.FilterMode colorTextureFilterMode, out global::UnityEngine.Rendering.RTHandle colorTargetHandle, out global::UnityEngine.Rendering.RTHandle depthTargetHandle)
		{
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.depthBufferBits = 0;
			m_ColorBufferSystem.SetCameraSettings(cameraTargetDescriptor, colorTextureFilterMode);
			global::UnityEngine.Rendering.RTHandle rTHandle;
			if (cameraData.renderType != CameraRenderType.Base)
			{
				bool flag = cameraData.baseCamera.TryGetComponent<UniversalAdditionalCameraData>(out var component);
				Renderer2D renderer2D = (Renderer2D)component.scriptableRenderer;
				global::UnityEngine.Rendering.Universal.Internal.RenderTargetBufferSystem colorBufferSystem = m_ColorBufferSystem;
				if (colorBufferSystem != renderer2D.m_ColorBufferSystem)
				{
					colorBufferSystem.Dispose();
					m_ColorBufferSystem = renderer2D.m_ColorBufferSystem;
				}
				m_CreateColorTexture = true;
				m_CreateDepthTexture = true;
				m_ColorTextureHandle = renderer2D.m_ColorTextureHandle;
				m_DepthTextureHandle = renderer2D.m_DepthTextureHandle;
				colorTargetHandle = m_ColorTextureHandle;
				rTHandle = m_DepthTextureHandle;
			}
			else
			{
				bool requiresColorTexture = renderPassInputs.requiresColorTexture;
				bool requiresDepthTexture = renderPassInputs.requiresDepthTexture;
				m_CreateColorTexture = requiresColorTexture | forceCreateColorTexture;
				m_CreateDepthTexture = requiresDepthTexture | (requiresColorTexture | forceCreateColorTexture);
				int num;
				if (!(requiresColorTexture | forceCreateColorTexture))
				{
					num = ((requiresDepthTexture | (requiresColorTexture | forceCreateColorTexture)) ? 1 : 0);
				}
				else
				{
					if (m_ColorBufferSystem.PeekBackBuffer() == null || m_ColorBufferSystem.PeekBackBuffer().nameID != global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget)
					{
						m_ColorTextureHandle = m_ColorBufferSystem.GetBackBuffer(cmd);
						cmd.SetGlobalTexture("_CameraColorTexture", m_ColorTextureHandle.nameID);
						cmd.SetGlobalTexture("_AfterPostProcessTexture", m_ColorTextureHandle.nameID);
					}
					m_ColorTextureHandle = m_ColorBufferSystem.PeekBackBuffer();
					num = (m_CreateDepthTexture ? 1 : 0);
				}
				if ((num & 0xFF) != 0)
				{
					global::UnityEngine.RenderTextureDescriptor descriptor = cameraData.cameraTargetDescriptor;
					descriptor.colorFormat = global::UnityEngine.RenderTextureFormat.Depth;
					descriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
					descriptor.depthBufferBits = 32;
					if (!cameraData.resolveFinalTarget)
					{
						if (!m_UseDepthStencilBuffer)
						{
							bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_DepthTextureHandle, in descriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraDepthAttachment");
						}
						else
						{
							descriptor.bindMS = descriptor.msaaSamples >= 2 && !global::UnityEngine.SystemInfo.supportsMultisampleAutoResolve && global::UnityEngine.SystemInfo.supportsMultisampledTextures != 0;
							bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_DepthTextureHandle, in descriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraDepthAttachment");
						}
					}
					else
					{
						bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_DepthTextureHandle, in descriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraDepthAttachment");
					}
				}
				colorTargetHandle = ((!m_CreateColorTexture) ? ScriptableRenderer.k_CameraTarget : m_ColorTextureHandle);
				rTHandle = ((!m_CreateDepthTexture) ? ScriptableRenderer.k_CameraTarget : m_DepthTextureHandle);
			}
			depthTargetHandle = rTHandle;
		}

		public override void Setup(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			int num = ((renderingData.postProcessingEnabled && m_PostProcessPasses.isCreated) ? 1 : 0);
			int num2 = ((renderingData.cameraData.postProcessEnabled && m_PostProcessPasses.isCreated) ? 1 : 0);
			bool resolveFinalTarget = renderingData.cameraData.resolveFinalTarget;
			DebugHandler debugHandler = DebugHandler;
			bool flag2;
			int num4;
			bool flag3;
			if (debugHandler != null)
			{
				if (debugHandler.AreAnySettingsActive)
				{
					if (num != 0)
					{
						num = (DebugHandler.IsPostProcessingAllowed ? 1 : 0);
					}
					if (num2 != 0)
					{
						num2 = (DebugHandler.IsPostProcessingAllowed ? 1 : 0);
					}
				}
				if (!DebugHandler.IsActiveForCamera(ref renderingData.cameraData))
				{
					bool flag = num2 != 0;
					uint num3 = ((num2 != 0) ? 1u : 0u) & 1u;
					flag2 = num != 0;
					num4 = (int)num3;
					flag3 = flag;
				}
				else
				{
					if (DebugHandler.WriteToDebugScreenTexture(ref renderingData.cameraData))
					{
						global::UnityEngine.RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
						DebugHandler.ConfigureColorDescriptorForDebugScreen(ref descriptor, renderingData.cameraData.pixelWidth, renderingData.cameraData.pixelHeight);
						bool flag4 = RenderingUtils.ReAllocateIfNeeded(ref DebugHandler.DebugScreenColorHandle, in descriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_DebugScreenColor");
						global::UnityEngine.RenderTextureDescriptor descriptor2 = renderingData.cameraData.cameraTargetDescriptor;
						DebugHandler.ConfigureDepthDescriptorForDebugScreen(ref descriptor2, 32, renderingData.cameraData.pixelWidth, renderingData.cameraData.pixelHeight);
						bool flag5 = RenderingUtils.ReAllocateIfNeeded(ref DebugHandler.DebugScreenDepthHandle, in descriptor2, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_DebugScreenDepth");
					}
					if (!DebugHandler.HDRDebugViewIsActive(ref renderingData.cameraData))
					{
						bool flag6 = num2 != 0;
						uint num5 = ((num2 != 0) ? 1u : 0u) & 1u;
						flag2 = num != 0;
						num4 = (int)num5;
						flag3 = flag6;
					}
					else
					{
						DebugHandler debugHandler2 = DebugHandler;
						DebugDisplaySettingsLighting lightingSettings = debugHandler2.DebugDisplaySettings.lightingSettings;
						debugHandler2.hdrDebugViewPass.Setup(hdrdebugMode: lightingSettings.hdrDebugMode, cameraData: ref renderingData.cameraData);
						EnqueuePass(DebugHandler.hdrDebugViewPass);
						bool flag7 = num2 != 0;
						uint num6 = ((num2 != 0) ? 1u : 0u) & 1u;
						flag2 = num != 0;
						num4 = (int)num6;
						flag3 = flag7;
					}
				}
			}
			else
			{
				bool flag8 = num2 != 0;
				uint num7 = ((num2 != 0) ? 1u : 0u) & 1u;
				flag2 = num != 0;
				num4 = (int)num7;
				flag3 = flag8;
			}
			global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera pixelPerfectCamera;
			bool forceCreateColorTexture;
			global::UnityEngine.FilterMode colorTextureFilterMode;
			bool flag9;
			global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera component;
			if (renderingData.cameraData.renderType != CameraRenderType.Base || !resolveFinalTarget)
			{
				pixelPerfectCamera = null;
				forceCreateColorTexture = false;
				colorTextureFilterMode = global::UnityEngine.FilterMode.Bilinear;
				flag9 = false;
			}
			else
			{
				bool flag10 = renderingData.cameraData.camera.TryGetComponent<global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera>(out component);
				if (!(component != null))
				{
					pixelPerfectCamera = component;
					forceCreateColorTexture = false;
					colorTextureFilterMode = global::UnityEngine.FilterMode.Bilinear;
					flag9 = false;
				}
				else
				{
					if (component.enabled)
					{
						global::UnityEngine.Vector2Int offscreenRTSize = component.offscreenRTSize;
						int x = global::UnityEngine.Vector2Int.zero.x;
						if (offscreenRTSize.x == x)
						{
							int y = global::UnityEngine.Vector2Int.zero.y;
							if (offscreenRTSize.y == y)
							{
								forceCreateColorTexture = false;
								goto IL_07c9;
							}
						}
						global::UnityEngine.Vector2Int offscreenRTSize2 = component.offscreenRTSize;
						renderingData.cameraData.cameraTargetDescriptor.width = offscreenRTSize2.x;
						global::UnityEngine.Vector2Int offscreenRTSize3 = component.offscreenRTSize;
						renderingData.cameraData.cameraTargetDescriptor.height = offscreenRTSize3.y;
						ScriptableRenderPass scriptableRenderPass = activeRenderPassQueue.Find((ScriptableRenderPass scriptableRenderPass3) =>
						{
							if (scriptableRenderPass3 != null)
							{
								bool flag18 = scriptableRenderPass3 is FullScreenPassRendererFeature.FullScreenRenderPass;
								if (!flag18)
								{
									return false;
								}
								FullScreenPassRendererFeature.FullScreenRenderPass fullScreenRenderPass = scriptableRenderPass3 as FullScreenPassRendererFeature.FullScreenRenderPass;
								return flag18;
							}
							return false;
						});
						if (scriptableRenderPass != null)
						{
							if (!(scriptableRenderPass is FullScreenPassRendererFeature.FullScreenRenderPass))
							{
								forceCreateColorTexture = true;
							}
							else
							{
								(scriptableRenderPass as FullScreenPassRendererFeature.FullScreenRenderPass).ReAllocate(renderingData.cameraData.cameraTargetDescriptor);
								forceCreateColorTexture = true;
							}
						}
						else
						{
							forceCreateColorTexture = true;
						}
						goto IL_07c9;
					}
					pixelPerfectCamera = component;
					forceCreateColorTexture = false;
					colorTextureFilterMode = global::UnityEngine.FilterMode.Bilinear;
					flag9 = false;
				}
			}
			IL_086b:
			RenderPassInputSummary renderPassInputs = GetRenderPassInputs(ref renderingData, ref renderingData.cameraData);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler profilingSampler = m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			global::UnityEngine.Rendering.RTHandle colorTargetHandle;
			global::UnityEngine.Rendering.RTHandle depthTargetHandle;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, profilingSampler))
			{
				RenderPassInputSummary renderPassInputs2 = renderPassInputs;
				CreateRenderTextures(ref renderPassInputs2, commandBuffer, ref renderingData.cameraData, forceCreateColorTexture, colorTextureFilterMode, out colorTargetHandle, out depthTargetHandle);
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			ConfigureCameraTarget(colorTargetHandle, depthTargetHandle);
			if (flag3)
			{
				((PostProcessPasses)m_PostProcessPasses).colorGradingLutPass.ConfigureDescriptor(in renderingData.postProcessingData, out var descriptor3, out var filterMode);
				bool flag11 = RenderingUtils.ReAllocateIfNeeded(ref m_PostProcessPasses.m_ColorGradingLut, (global::UnityEngine.RenderTextureDescriptor)descriptor3, filterMode, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_InternalGradingLut");
				((PostProcessPasses)m_PostProcessPasses).colorGradingLutPass.Setup((global::UnityEngine.Rendering.RTHandle)m_PostProcessPasses.m_ColorGradingLut);
				EnqueuePass(((PostProcessPasses)m_PostProcessPasses).colorGradingLutPass);
			}
			Render2DLightingPass render2DLightingPass = m_Render2DLightingPass;
			render2DLightingPass.Setup(renderPassInputs.requiresDepthTexture || m_UseDepthStencilBuffer);
			render2DLightingPass.ConfigureTarget(colorTargetHandle, depthTargetHandle);
			EnqueuePass(m_Render2DLightingPass);
			bool flag12 = renderingData.cameraData.rendersOverlayUI;
			bool isHDROutputActive = renderingData.cameraData.isHDROutputActive;
			if (flag12 && isHDROutputActive)
			{
				m_DrawOffscreenUIPass.Setup(ref renderingData.cameraData, 32);
				EnqueuePass(m_DrawOffscreenUIPass);
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRenderPass> list = activeRenderPassQueue;
			AntialiasingMode antialiasing = renderingData.cameraData.antialiasing;
			ScriptableRenderPass scriptableRenderPass2 = list.Find((ScriptableRenderPass scriptableRenderPass3) => scriptableRenderPass3.renderPassEvent == RenderPassEvent.AfterRenderingPostProcessing);
			DebugHandler debugHandler3 = DebugHandler;
			bool flag13 = debugHandler3 == null || !debugHandler3.HDRDebugViewIsActive(ref renderingData.cameraData);
			if (num4 != 0)
			{
				global::UnityEngine.RenderTextureDescriptor descriptor4 = PostProcessPass.GetCompatibleDescriptor(renderingData.cameraData.cameraTargetDescriptor, ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width, ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height, renderingData.cameraData.cameraTargetDescriptor.graphicsFormat);
				bool flag14 = RenderingUtils.ReAllocateIfNeeded(ref m_PostProcessPasses.m_AfterPostProcessColor, in descriptor4, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_AfterPostProcessTexture");
				global::UnityEngine.Rendering.RTHandle afterPostProcessColor = m_PostProcessPasses.m_AfterPostProcessColor;
				global::UnityEngine.Rendering.RTHandle internalLut = m_PostProcessPasses.m_ColorGradingLut;
				PostProcessPass postProcessPass = ((PostProcessPasses)m_PostProcessPasses).postProcessPass;
				bool flag15 = afterPostProcessColor.nameID == ScriptableRenderer.k_CameraTarget.nameID;
				if (postProcessPass == null)
				{
					throw new global::System.NullReferenceException();
				}
				postProcessPass.Setup(in renderingData.cameraData.cameraTargetDescriptor, (global::UnityEngine.Rendering.RTHandle)colorTargetHandle, afterPostProcessColor, (global::UnityEngine.Rendering.RTHandle)depthTargetHandle, in internalLut, flag2 && resolveFinalTarget && !flag9 && antialiasing == AntialiasingMode.FastApproximateAntialiasing && !isHDROutputActive, flag15 & flag13);
				EnqueuePass(((PostProcessPasses)m_PostProcessPasses).postProcessPass);
			}
			bool flag16 = pixelPerfectCamera != null;
			global::UnityEngine.Rendering.RTHandle source;
			if (!flag16)
			{
				source = colorTargetHandle;
			}
			else
			{
				bool enabled = pixelPerfectCamera.enabled;
				if (!enabled)
				{
					global::UnityEngine.Rendering.RTHandle rTHandle = colorTargetHandle;
					flag12 = flag12 && flag16;
					source = rTHandle;
				}
				else
				{
					global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera.CropFrame cropFrame = pixelPerfectCamera.cropFrame;
					if (cropFrame == global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera.CropFrame.None)
					{
						global::UnityEngine.Rendering.RTHandle rTHandle2 = colorTargetHandle;
						flag12 = flag12 && flag16 && enabled;
						source = rTHandle2;
					}
					else
					{
						EnqueuePass(m_PixelPerfectBackgroundPass);
						if (!pixelPerfectCamera.requiresUpscalePass)
						{
							global::UnityEngine.Rendering.RTHandle rTHandle3 = colorTargetHandle;
							flag12 = flag12 && flag16 && enabled && cropFrame != global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera.CropFrame.None;
							source = rTHandle3;
						}
						else
						{
							int refResolutionX = pixelPerfectCamera.refResolutionX;
							int pixelRatio = pixelPerfectCamera.pixelRatio;
							int refResolutionY = pixelPerfectCamera.refResolutionY;
							int pixelRatio2 = pixelPerfectCamera.pixelRatio;
							m_UpscalePass.Setup(mode: pixelPerfectCamera.finalBlitFilterMode, colorTargetHandle: colorTargetHandle, width: pixelRatio * refResolutionX, height: pixelRatio2 * refResolutionY, renderingData: ref renderingData, upscaleHandle: out var upscaleHandle);
							EnqueuePass(m_UpscalePass);
							global::UnityEngine.Rendering.RTHandle rTHandle4 = upscaleHandle;
							flag12 = flag12 && flag16 && enabled && cropFrame != global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera.CropFrame.None;
							source = rTHandle4;
						}
					}
				}
			}
			if (flag2 && resolveFinalTarget && !flag9 && antialiasing == AntialiasingMode.FastApproximateAntialiasing && !isHDROutputActive)
			{
				((PostProcessPasses)m_PostProcessPasses).finalPostProcessPass.SetupFinalPass(in source, scriptableRenderPass2 != null, flag13);
				EnqueuePass(((PostProcessPasses)m_PostProcessPasses).finalPostProcessPass);
			}
			else if (!resolveFinalTarget)
			{
				flag12 = flag12 && !(flag2 && resolveFinalTarget && !flag9 && antialiasing == AntialiasingMode.FastApproximateAntialiasing && !isHDROutputActive);
			}
			else
			{
				global::UnityEngine.Rendering.RTHandle rTHandle5 = ScriptableRenderer.k_CameraTarget;
				if (source == rTHandle5)
				{
					flag12 = flag12 && !(flag2 && resolveFinalTarget && !flag9 && antialiasing == AntialiasingMode.FastApproximateAntialiasing && !isHDROutputActive) && resolveFinalTarget;
				}
				else
				{
					m_FinalBlitPass.Setup(renderingData.cameraData.cameraTargetDescriptor, source);
					global::UnityEngine.Rendering.Universal.Internal.FinalBlitPass finalBlitPass = m_FinalBlitPass;
					flag12 = flag12 && !(flag2 && resolveFinalTarget && !flag9 && antialiasing == AntialiasingMode.FastApproximateAntialiasing && !isHDROutputActive) && resolveFinalTarget;
					EnqueuePass(finalBlitPass);
				}
			}
			if (flag12 && !isHDROutputActive)
			{
				EnqueuePass(m_DrawOverlayUIPass);
			}
			return;
			IL_07c9:
			int num8 = ((component.gridSnapping == global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera.GridSnapping.UpscaleRenderTexture || component.requiresUpscalePass) ? 1 : 0);
			bool flag17 = num8 != 0;
			pixelPerfectCamera = component;
			flag9 = flag17;
			colorTextureFilterMode = global::UnityEngine.FilterMode.Point;
			goto IL_086b;
		}

		public override void SetupCullingParameters(ref global::UnityEngine.Rendering.ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
		{
			cullingParameters.cullingOptions = global::UnityEngine.Rendering.CullingOptions.None;
			cullingParameters.isOrthographic = cameraData.camera.orthographic;
			cullingParameters.shadowDistance = 0f;
			m_LightCullResult.SetupCulling(ref cullingParameters, cameraData.camera);
		}

		internal override void SwapColorBuffer(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			m_ColorBufferSystem.Swap();
			bool flag = m_DepthTextureHandle.nameID != global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget;
			global::UnityEngine.Rendering.RTHandle backBuffer = m_ColorBufferSystem.GetBackBuffer(cmd);
			if (flag)
			{
				ConfigureCameraTarget(backBuffer, m_DepthTextureHandle);
			}
			else
			{
				ConfigureCameraColorTarget(backBuffer);
			}
			m_ColorTextureHandle = m_ColorBufferSystem.GetBackBuffer(cmd);
			cmd.SetGlobalTexture("_CameraColorTexture", m_ColorTextureHandle.nameID);
			cmd.SetGlobalTexture("_AfterPostProcessTexture", m_ColorTextureHandle.nameID);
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
	}
}
