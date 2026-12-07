using System;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalScreenSpaceRenderPass : ScriptableRenderPass
	{
		private global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> m_ShaderTagIdList;

		private DecalDrawScreenSpaceSystem m_DrawSystem;

		private DecalScreenSpaceSettings m_Settings;

		private bool m_DecalLayers;

		public DecalScreenSpaceRenderPass(DecalScreenSpaceSettings settings, DecalDrawScreenSpaceSystem drawSystem, bool decalLayers)
		{
			renderPassEvent = RenderPassEvent.AfterRenderingSkybox;
			ConfigureInput(ScriptableRenderPassInput.Depth);
			m_DrawSystem = drawSystem;
			m_Settings = settings;
			m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Decal Screen Space Render");
			global::UnityEngine.Rendering.RenderQueueRange opaque = global::UnityEngine.Rendering.RenderQueueRange.opaque;
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange = null;
			renderQueueRange = opaque;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange);
			m_DecalLayers = decalLayers;
			m_FilteringSettings = filteringSettings;
			m_ShaderTagIdList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId>();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList = m_ShaderTagIdList;
			string name = ((m_DrawSystem == null) ? "DecalScreenSpaceProjector" : "DecalScreenSpaceMesh");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			shaderTagIdList.Add(new global::UnityEngine.Rendering.ShaderTagId(name));
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, global::UnityEngine.Rendering.SortingCriteria.None);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				RenderingUtils.SetScaleBiasRt(commandBuffer, in renderingData);
				global::UnityEngine.Rendering.Universal.Internal.NormalReconstruction.SetupProperties(commandBuffer, in renderingData.cameraData);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DECAL_NORMAL_BLEND_LOW", m_Settings.normalBlend == DecalNormalBlend.Low);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DECAL_NORMAL_BLEND_MEDIUM", m_Settings.normalBlend == DecalNormalBlend.Medium);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DECAL_NORMAL_BLEND_HIGH", m_Settings.normalBlend == DecalNormalBlend.High);
				if (!DecalRendererFeature.isGLDevice)
				{
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DECAL_LAYERS", m_DecalLayers);
				}
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				m_DrawSystem?.Execute(commandBuffer);
				scriptableRenderContext.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings);
			}
		}

		public override void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (cmd != null)
			{
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DECAL_NORMAL_BLEND_LOW", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DECAL_NORMAL_BLEND_MEDIUM", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DECAL_NORMAL_BLEND_HIGH", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DECAL_LAYERS", state: false);
				return;
			}
			throw new global::System.ArgumentNullException("cmd");
		}
	}
}
