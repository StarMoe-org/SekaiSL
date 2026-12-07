using System;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	[DisallowMultipleRendererFeature("Screen Space Shadows")]
	[global::UnityEngine.TooltipAttribute("Screen Space Shadows")]
	internal class ScreenSpaceShadows : ScriptableRendererFeature
	{
		private class ScreenSpaceShadowsPass : ScriptableRenderPass
		{
			private static string m_ProfilerTag = "ScreenSpaceShadows";

			private static global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler(m_ProfilerTag);

			private global::UnityEngine.Material m_Material;

			private ScreenSpaceShadowsSettings m_CurrentSettings;

			private global::UnityEngine.Rendering.RTHandle m_RenderTarget;

			internal ScreenSpaceShadowsPass()
			{
				m_CurrentSettings = new ScreenSpaceShadowsSettings();
			}

			public void Dispose()
			{
				m_RenderTarget?.Release();
			}

			internal bool Setup(ScreenSpaceShadowsSettings featureSettings, global::UnityEngine.Material material)
			{
				m_CurrentSettings = featureSettings;
				m_Material = material;
				ConfigureInput(ScriptableRenderPassInput.Depth);
				return m_Material != null;
			}

			public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData)
			{
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor.depthBufferBits = 0;
				bool flag = RenderingUtils.SupportsGraphicsFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend);
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
				renderTextureDescriptor.msaaSamples = 1;
				global::UnityEngine.RenderTextureDescriptor descriptor = renderTextureDescriptor;
				descriptor.graphicsFormat = ((!flag) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.B8G8R8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm);
				bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_RenderTarget, in descriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_ScreenSpaceShadowmapTexture");
				global::UnityEngine.Rendering.RTHandle renderTarget = m_RenderTarget;
				cmd.SetGlobalTexture(value: renderTarget.nameID, name: renderTarget.name);
				ConfigureTarget(m_RenderTarget);
				ConfigureClear(global::UnityEngine.Rendering.ClearFlag.None, new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				});
			}

			public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (m_Material == null)
				{
					object[] array = new object[1];
					string name = GetType().Name;
					if (name != null)
					{
						array[0] = name;
						global::UnityEngine.Debug.LogErrorFormat("{0}.Execute(): Missing material. ScreenSpaceShadows pass will not execute. Check for missing reference in the renderer resources.", array);
					}
					else
					{
						array[0] = name;
						global::UnityEngine.Debug.LogErrorFormat("{0}.Execute(): Missing material. ScreenSpaceShadows pass will not execute. Check for missing reference in the renderer resources.", array);
					}
					return;
				}
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
				global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler);
				global::UnityEngine.Rendering.RTHandle renderTarget = m_RenderTarget;
				global::UnityEngine.Material material = m_Material;
				try
				{
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(commandBuffer, renderTarget, renderTarget, material, 0);
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS", state: false);
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS_CASCADE", state: false);
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS_SCREEN", state: true);
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
		}

		private class ScreenSpaceShadowsPostPass : ScriptableRenderPass
		{
			private static string m_ProfilerTag = "ScreenSpaceShadows Post";

			private static global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler(m_ProfilerTag);

			private static readonly global::UnityEngine.Rendering.RTHandle k_CurrentActive = global::UnityEngine.Rendering.RTHandles.Alloc(global::UnityEngine.Rendering.BuiltinRenderTextureType.CurrentActive);

			public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
			{
				ConfigureTarget(k_CurrentActive);
			}

			public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
			{
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
				global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler);
				bool supportsMainLightShadows = renderingData.shadowData.supportsMainLightShadows;
				int mainLightShadowCascadesCount = renderingData.shadowData.mainLightShadowCascadesCount;
				try
				{
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS_SCREEN", state: false);
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS", mainLightShadowCascadesCount == 1 && supportsMainLightShadows);
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_MAIN_LIGHT_SHADOWS_CASCADE", mainLightShadowCascadesCount > 1 && supportsMainLightShadows);
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
		}

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::UnityEngine.Shader m_Shader;

		[global::UnityEngine.SerializeField]
		private ScreenSpaceShadowsSettings m_Settings = new ScreenSpaceShadowsSettings();

		private global::UnityEngine.Material m_Material;

		private ScreenSpaceShadowsPass m_SSShadowsPass;

		private ScreenSpaceShadowsPostPass m_SSShadowsPostPass;

		private const string k_ShaderName = "Hidden/Universal Render Pipeline/ScreenSpaceShadows";

		public override void Create()
		{
			if (m_SSShadowsPass == null)
			{
				m_SSShadowsPass = new ScreenSpaceShadowsPass();
			}
			if (m_SSShadowsPostPass == null)
			{
				m_SSShadowsPostPass = new ScreenSpaceShadowsPostPass();
			}
			bool flag = LoadMaterial();
			m_SSShadowsPass.renderPassEvent = RenderPassEvent.AfterRenderingGbuffer;
			m_SSShadowsPostPass.renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (LoadMaterial())
			{
				if (renderingData.shadowData.supportsMainLightShadows && renderingData.lightData.mainLightIndex != -1 && m_SSShadowsPass.Setup(m_Settings, m_Material))
				{
					if (renderer == null)
					{
						m_SSShadowsPass.renderPassEvent = RenderPassEvent.AfterRenderingPrePasses;
						throw new global::System.NullReferenceException();
					}
					ScreenSpaceShadowsPass sSShadowsPass;
					if (!(renderer is UniversalRenderer))
					{
						sSShadowsPass = m_SSShadowsPass;
						sSShadowsPass.renderPassEvent = RenderPassEvent.AfterRenderingPrePasses;
					}
					else
					{
						RenderingMode renderingModeRequested = (renderer as UniversalRenderer).renderingModeRequested;
						sSShadowsPass = m_SSShadowsPass;
						sSShadowsPass.renderPassEvent = ((renderingModeRequested != RenderingMode.Deferred) ? RenderPassEvent.AfterRenderingPrePasses : RenderPassEvent.AfterRenderingGbuffer);
					}
					renderer.EnqueuePass(sSShadowsPass);
					renderer.EnqueuePass(m_SSShadowsPostPass);
				}
			}
			else
			{
				object[] array = new object[2]
				{
					GetType().Name,
					null
				};
				string text = name;
				if (text != null)
				{
					array[1] = text;
					global::UnityEngine.Debug.LogErrorFormat("{0}.AddRenderPasses(): Missing material. {1} render pass will not be added. Check for missing reference in the renderer resources.", array);
				}
				else
				{
					array[1] = text;
					global::UnityEngine.Debug.LogErrorFormat("{0}.AddRenderPasses(): Missing material. {1} render pass will not be added. Check for missing reference in the renderer resources.", array);
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			m_SSShadowsPass?.Dispose();
			m_SSShadowsPass = null;
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_Material);
		}

		private bool LoadMaterial()
		{
			if (m_Material != null)
			{
				return true;
			}
			if (m_Shader == null)
			{
				m_Shader = global::UnityEngine.Shader.Find("Hidden/Universal Render Pipeline/ScreenSpaceShadows");
				if (m_Shader == null)
				{
					return false;
				}
			}
			m_Material = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(m_Shader);
			return m_Material != null;
		}
	}
}
