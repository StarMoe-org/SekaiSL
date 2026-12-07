using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalForwardEmissivePass : ScriptableRenderPass
	{
		private global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> m_ShaderTagIdList;

		private DecalDrawFowardEmissiveSystem m_DrawSystem;

		public DecalForwardEmissivePass(DecalDrawFowardEmissiveSystem drawSystem)
		{
			renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
			ConfigureInput(ScriptableRenderPassInput.Depth);
			m_DrawSystem = drawSystem;
			m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Decal Forward Emissive Render");
			global::UnityEngine.Rendering.RenderQueueRange opaque = global::UnityEngine.Rendering.RenderQueueRange.opaque;
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange = null;
			renderQueueRange = opaque;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			m_FilteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange);
			m_ShaderTagIdList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId>();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList = m_ShaderTagIdList;
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			shaderTagIdList.Add(new global::UnityEngine.Rendering.ShaderTagId("DecalMeshForwardEmissive"));
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, renderingData.cameraData.defaultOpaqueSortFlags);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				m_DrawSystem.Execute(commandBuffer);
				scriptableRenderContext.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings);
			}
		}
	}
}
