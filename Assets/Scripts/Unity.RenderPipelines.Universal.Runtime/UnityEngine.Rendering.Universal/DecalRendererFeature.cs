using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	[DisallowMultipleRendererFeature("Decal")]
	[global::UnityEngine.TooltipAttribute("With this Renderer Feature, Unity can project specific Materials (decals) onto other objects in the Scene.")]
	internal class DecalRendererFeature : ScriptableRendererFeature
	{
		[global::UnityEngine.SerializeField]
		private DecalSettings m_Settings = new DecalSettings();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/CopyDepth.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		private global::UnityEngine.Shader m_CopyDepthPS;

		[global::UnityEngine.Rendering.ReloadAttribute("Runtime/Decal/DBuffer/DBufferClear.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader m_DBufferClear;

		private DecalTechnique m_Technique;

		private DBufferSettings m_DBufferSettings;

		private DecalScreenSpaceSettings m_ScreenSpaceSettings;

		private bool m_RecreateSystems;

		private global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass m_CopyDepthPass;

		private DecalPreviewPass m_DecalPreviewPass;

		private global::UnityEngine.Material m_CopyDepthMaterial;

		private DecalEntityManager m_DecalEntityManager;

		private DecalUpdateCachedSystem m_DecalUpdateCachedSystem;

		private DecalUpdateCullingGroupSystem m_DecalUpdateCullingGroupSystem;

		private DecalUpdateCulledSystem m_DecalUpdateCulledSystem;

		private DecalCreateDrawCallSystem m_DecalCreateDrawCallSystem;

		private DecalDrawErrorSystem m_DrawErrorSystem;

		private DBufferRenderPass m_DBufferRenderPass;

		private DecalForwardEmissivePass m_ForwardEmissivePass;

		private DecalDrawDBufferSystem m_DecalDrawDBufferSystem;

		private DecalDrawFowardEmissiveSystem m_DecalDrawForwardEmissiveSystem;

		private global::UnityEngine.Material m_DBufferClearMaterial;

		private DecalScreenSpaceRenderPass m_ScreenSpaceDecalRenderPass;

		private DecalDrawScreenSpaceSystem m_DecalDrawScreenSpaceSystem;

		private DecalSkipCulledSystem m_DecalSkipCulledSystem;

		private DecalGBufferRenderPass m_GBufferRenderPass;

		private DecalDrawGBufferSystem m_DrawGBufferSystem;

		private global::UnityEngine.Rendering.Universal.Internal.DeferredLights m_DeferredLights;

		private static SharedDecalEntityManager sharedDecalEntityManager { get; } = new SharedDecalEntityManager();

		internal ref DecalSettings settings => ref m_Settings;

		internal bool intermediateRendering => m_Technique == DecalTechnique.DBuffer;

		internal bool requiresDecalLayers => m_Settings.decalLayers;

		internal static bool isGLDevice
		{
			get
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
		}

		public override void Create()
		{
			m_DecalPreviewPass = new DecalPreviewPass();
			m_RecreateSystems = true;
		}

		internal override bool RequireRenderingLayers(bool isDeferred, bool needsGBufferAccurateNormals, out RenderingLayerUtils.Event atEvent, out RenderingLayerUtils.MaskSize maskSize)
		{
			atEvent = (RenderingLayerUtils.Event)(((GetTechnique(isDeferred, needsGBufferAccurateNormals, global::UnityEngine.Application.isPlaying) != DecalTechnique.DBuffer) ? 1 : 0) & 1);
			maskSize = RenderingLayerUtils.MaskSize.Bits8;
			return m_Settings.decalLayers;
		}

		internal DBufferSettings GetDBufferSettings()
		{
			DecalSettings decalSettings = m_Settings;
			DBufferSettings dBufferSettings;
			if (decalSettings.technique != DecalTechniqueOption.Automatic)
			{
				dBufferSettings = decalSettings.dBufferSettings;
			}
			else
			{
				dBufferSettings = new DBufferSettings();
				dBufferSettings.surfaceData = DecalSurfaceData.AlbedoNormalMAOS;
			}
			return dBufferSettings;
		}

		internal DecalScreenSpaceSettings GetScreenSpaceSettings()
		{
			DecalSettings decalSettings = m_Settings;
			DecalScreenSpaceSettings decalScreenSpaceSettings;
			if (decalSettings.technique != DecalTechniqueOption.Automatic)
			{
				decalScreenSpaceSettings = decalSettings.screenSpaceSettings;
			}
			else
			{
				decalScreenSpaceSettings = new DecalScreenSpaceSettings();
				decalScreenSpaceSettings.normalBlend = DecalNormalBlend.Low;
			}
			return decalScreenSpaceSettings;
		}

		internal DecalTechnique GetTechnique(ScriptableRendererData renderer)
		{
			UniversalRendererData universalRendererData = ((renderer is not null) ? (renderer as UniversalRendererData) : null);
			if (universalRendererData == null)
			{
				global::UnityEngine.Debug.LogError("Only universal renderer supports Decal renderer feature.");
				return DecalTechnique.Invalid;
			}
			return GetTechnique(universalRendererData.renderingMode == RenderingMode.Deferred, universalRendererData.accurateGbufferNormals);
		}

		internal DecalTechnique GetTechnique(ScriptableRenderer renderer)
		{
			if (renderer != null && renderer is UniversalRenderer)
			{
				UniversalRenderer universalRenderer = renderer as UniversalRenderer;
				return GetTechnique(universalRenderer.renderingModeActual == RenderingMode.Deferred, universalRenderer.accurateGbufferNormals);
			}
			global::UnityEngine.Debug.LogError("Only universal renderer supports Decal renderer feature.");
			return DecalTechnique.Invalid;
		}

		internal DecalTechnique GetTechnique(bool isDeferred, bool needsGBufferAccurateNormals, bool checkForInvalidTechniques = true)
		{
			DecalTechniqueOption decalTechniqueOption = m_Settings.technique;
			int num;
			bool flag;
			bool flag2;
			if (decalTechniqueOption != DecalTechniqueOption.Automatic)
			{
				if (decalTechniqueOption != DecalTechniqueOption.DBuffer)
				{
					if (decalTechniqueOption == DecalTechniqueOption.ScreenSpace)
					{
						goto IL_0147;
					}
					num = 0;
					flag = false;
					flag2 = false;
					decalTechniqueOption = DecalTechniqueOption.Automatic;
				}
				else
				{
					num = 1;
					flag = true;
					flag2 = false;
				}
			}
			else
			{
				bool flag3 = IsAutomaticDBuffer();
				if (isDeferred && needsGBufferAccurateNormals)
				{
					num = 1;
					flag = true;
					flag2 = false;
					decalTechniqueOption = DecalTechniqueOption.DBuffer;
				}
				else
				{
					if (!flag3)
					{
						goto IL_0147;
					}
					num = 1;
					flag = true;
					flag2 = false;
					decalTechniqueOption = DecalTechniqueOption.DBuffer;
				}
			}
			IL_0188:
			if (checkForInvalidTechniques)
			{
				if (global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2)
				{
					global::UnityEngine.Debug.LogError("Decals are not supported with OpenGLES2.");
					decalTechniqueOption = DecalTechniqueOption.Automatic;
				}
				else if (num != 0 && isGLDevice)
				{
					global::UnityEngine.Debug.LogError("Decal DBuffer technique is not supported with OpenGL.");
					decalTechniqueOption = DecalTechniqueOption.Automatic;
				}
				else
				{
					int supportedRenderTargetCount = global::UnityEngine.SystemInfo.supportedRenderTargetCount;
					if (supportedRenderTargetCount <= 3 && flag)
					{
						global::UnityEngine.Debug.LogError("Decal DBuffer technique requires MRT4 support.");
						decalTechniqueOption = DecalTechniqueOption.Automatic;
					}
					else
					{
						if (!flag2 || supportedRenderTargetCount >= 4)
						{
							return (DecalTechnique)decalTechniqueOption;
						}
						global::UnityEngine.Debug.LogError("Decal useGBuffer option requires MRT4 support.");
						decalTechniqueOption = DecalTechniqueOption.Automatic;
					}
				}
			}
			return (DecalTechnique)decalTechniqueOption;
			IL_0147:
			bool flag4 = isDeferred;
			decalTechniqueOption = (isDeferred ? ((DecalTechniqueOption)3) : DecalTechniqueOption.ScreenSpace);
			flag2 = flag4;
			flag = false;
			num = 0;
			goto IL_0188;
		}

		private bool IsAutomaticDBuffer()
		{
			if (global::UnityEngine.Application.platform == global::UnityEngine.RuntimePlatform.WebGLPlayer)
			{
				return false;
			}
			return !global::UnityEngine.Rendering.GraphicsSettings.HasShaderDefine(global::UnityEngine.Rendering.BuiltinShaderDefine.SHADER_API_MOBILE);
		}

		private bool RecreateSystemsIfNeeded(ScriptableRenderer renderer, in CameraData cameraData)
		{
			if (m_RecreateSystems)
			{
				DecalTechnique decalTechnique = (m_Technique = GetTechnique(renderer));
				if (decalTechnique == DecalTechnique.Invalid)
				{
					return (byte)(decalTechnique & (DecalTechnique)0xFF) != 0;
				}
				m_DBufferSettings = GetDBufferSettings();
				m_ScreenSpaceSettings = GetScreenSpaceSettings();
				m_CopyDepthMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(m_CopyDepthPS);
				m_DBufferClearMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(m_DBufferClear);
				DecalEntityManager decalEntityManager = m_DecalEntityManager;
				if (decalEntityManager == null)
				{
					m_DecalEntityManager = sharedDecalEntityManager.Get();
					decalEntityManager = m_DecalEntityManager;
				}
				m_DecalUpdateCachedSystem = new DecalUpdateCachedSystem(decalEntityManager);
				m_DecalUpdateCulledSystem = new DecalUpdateCulledSystem(m_DecalEntityManager);
				m_DecalCreateDrawCallSystem = new DecalCreateDrawCallSystem(maxDrawDistance: m_Settings.maxDrawDistance, entityManager: m_DecalEntityManager);
				DecalTechnique technique = m_Technique;
				DecalEntityManager decalEntityManager2 = m_DecalEntityManager;
				if (technique == DecalTechnique.DBuffer)
				{
					m_DecalUpdateCullingGroupSystem = new DecalUpdateCullingGroupSystem(decalEntityManager2, m_Settings.maxDrawDistance);
				}
				else
				{
					m_DecalSkipCulledSystem = new DecalSkipCulledSystem(decalEntityManager2);
				}
				m_DrawErrorSystem = new DecalDrawErrorSystem(m_DecalEntityManager, m_Technique);
				UniversalRenderer universalRenderer = ((renderer == null) ? null : (renderer as UniversalRenderer));
				switch (m_Technique)
				{
				case DecalTechnique.ScreenSpace:
					m_DecalDrawScreenSpaceSystem = new DecalDrawScreenSpaceSystem(m_DecalEntityManager);
					m_ScreenSpaceDecalRenderPass = new DecalScreenSpaceRenderPass(drawSystem: (m_Technique == DecalTechnique.DBuffer) ? m_DecalDrawScreenSpaceSystem : null, decalLayers: m_Settings.decalLayers, settings: m_ScreenSpaceSettings);
					break;
				case DecalTechnique.GBuffer:
					m_DeferredLights = universalRenderer.deferredLights;
					m_DrawGBufferSystem = new DecalDrawGBufferSystem(m_DecalEntityManager);
					m_GBufferRenderPass = new DecalGBufferRenderPass(drawSystem: (m_Technique == DecalTechnique.DBuffer) ? m_DrawGBufferSystem : null, decalLayers: m_Settings.decalLayers, settings: m_ScreenSpaceSettings);
					break;
				case DecalTechnique.DBuffer:
					m_CopyDepthPass = new global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass((RenderPassEvent)201, m_CopyDepthMaterial);
					m_DecalDrawDBufferSystem = new DecalDrawDBufferSystem(m_DecalEntityManager);
					m_DBufferRenderPass = new DBufferRenderPass(decalLayers: m_Settings.decalLayers, drawSystem: m_DecalDrawDBufferSystem, settings: m_DBufferSettings, dBufferClear: m_DBufferClearMaterial);
					m_DecalDrawForwardEmissiveSystem = new DecalDrawFowardEmissiveSystem(m_DecalEntityManager);
					m_ForwardEmissivePass = new DecalForwardEmissivePass(m_DecalDrawForwardEmissiveSystem);
					break;
				}
				m_RecreateSystems = false;
				return true;
			}
			return true;
		}

		public override void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData)
		{
			if (cameraData.cameraType == global::UnityEngine.CameraType.Preview || !RecreateSystemsIfNeeded(renderer, in cameraData))
			{
				return;
			}
			m_DecalEntityManager.Update();
			m_DecalUpdateCachedSystem.Execute();
			if (m_Technique == DecalTechnique.DBuffer)
			{
				m_DecalUpdateCullingGroupSystem.Execute(cameraData.camera);
			}
			else
			{
				m_DecalSkipCulledSystem.Execute(cameraData.camera);
				m_DecalCreateDrawCallSystem.Execute();
				switch (m_Technique)
				{
				case DecalTechnique.ScreenSpace:
					m_DecalDrawScreenSpaceSystem.Execute(in cameraData);
					break;
				case DecalTechnique.GBuffer:
					m_DrawGBufferSystem.Execute(in cameraData);
					break;
				}
			}
			m_DrawErrorSystem.Execute(in cameraData);
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			ScriptableRenderPass pass;
			if (renderingData.cameraData.cameraType == global::UnityEngine.CameraType.Preview)
			{
				pass = m_DecalPreviewPass;
			}
			else
			{
				if (!RecreateSystemsIfNeeded(renderer, in System.Runtime.CompilerServices.Unsafe.As<RenderingData, CameraData>(ref renderingData)))
				{
					return;
				}
				DecalTechnique technique = m_Technique;
				if (technique == DecalTechnique.DBuffer)
				{
					m_DecalUpdateCulledSystem.Execute();
					m_DecalCreateDrawCallSystem.Execute();
					technique = m_Technique;
				}
				switch (technique)
				{
				default:
					return;
				case DecalTechnique.ScreenSpace:
					pass = m_ScreenSpaceDecalRenderPass;
					break;
				case DecalTechnique.GBuffer:
					m_GBufferRenderPass.Setup(m_DeferredLights);
					pass = m_GBufferRenderPass;
					break;
				case DecalTechnique.DBuffer:
					renderer.EnqueuePass(m_CopyDepthPass);
					renderer.EnqueuePass(m_DBufferRenderPass);
					pass = m_ForwardEmissivePass;
					break;
				}
			}
			renderer.EnqueuePass(pass);
		}

		internal override bool SupportsNativeRenderPass()
		{
			return (uint)m_Technique >> 1 << 1 == 2;
		}

		public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
		{
			switch (m_Technique)
			{
			case DecalTechnique.DBuffer:
			{
				m_DBufferRenderPass.Setup(in renderingData.cameraData);
				RenderingMode renderingModeActual = (renderer as UniversalRenderer).renderingModeActual;
				DBufferRenderPass dBufferRenderPass = m_DBufferRenderPass;
				if (renderingModeActual == RenderingMode.Deferred)
				{
					dBufferRenderPass.Setup(depthTextureHandle: renderer.cameraDepthTargetHandle, cameraData: in renderingData.cameraData);
					global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass copyDepthPass = m_CopyDepthPass;
					global::UnityEngine.Rendering.RTHandle cameraDepthTargetHandle = renderer.cameraDepthTargetHandle;
					if (copyDepthPass == null)
					{
						throw new global::System.NullReferenceException();
					}
					copyDepthPass.Setup(cameraDepthTargetHandle, ((UniversalRenderer)renderer).m_DepthTexture);
					break;
				}
				dBufferRenderPass.Setup(in renderingData.cameraData);
				DBufferRenderPass dBufferRenderPass2 = m_DBufferRenderPass;
				if (dBufferRenderPass2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass copyDepthPass2 = m_CopyDepthPass;
				if (copyDepthPass2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				copyDepthPass2.Setup(((UniversalRenderer)renderer).m_DepthTexture, dBufferRenderPass2.dBufferDepth);
				global::UnityEngine.Rendering.Universal.Internal.CopyDepthPass copyDepthPass3 = m_CopyDepthPass;
				copyDepthPass3.CopyToDepth = true;
				copyDepthPass3.MssaSamples = 1;
				break;
			}
			case DecalTechnique.GBuffer:
				if (m_DeferredLights.UseRenderPass)
				{
					global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
					m_GBufferRenderPass.Configure(null, cameraTargetDescriptor);
				}
				break;
			}
		}

		protected override void Dispose(bool disposing)
		{
			m_DBufferRenderPass?.Dispose();
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_CopyDepthMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_DBufferClearMaterial);
			if (m_DecalEntityManager != null)
			{
				m_DecalEntityManager = null;
				sharedDecalEntityManager.Release(null);
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("ADAPTIVE_PERFORMANCE_4_0_0_OR_NEWER")]
		private void ChangeAdaptivePerformanceDrawDistances()
		{
		}
	}
}
