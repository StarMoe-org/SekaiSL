using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class SekaiMeshFlareParaPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private global::UnityEngine.Rendering.RenderStateBlock m_RenderStateBlock;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> m_ShaderTagIdList;

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler;

		private bool m_IsOpaque;

		private SekaiBuffer m_Buffer;

		internal void Setup(string profilerTag, global::UnityEngine.Rendering.ShaderTagId[] shaderTagIds, bool opaque, global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Rendering.RenderQueueRange renderQueueRange, global::UnityEngine.LayerMask layerMask, global::UnityEngine.Rendering.StencilState stencilState, int stencilReference, SekaiBuffer buffer)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("SekaiMeshFlareParaPass");
			renderPassEvent = evt;
			m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler(profilerTag);
			m_ShaderTagIdList = shaderTagIds?.ToList();
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			int layerMask2 = layerMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			m_FilteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, layerMask2);
			global::UnityEngine.Rendering.RenderStateBlock renderStateBlock = default;
			m_RenderStateBlock = new global::UnityEngine.Rendering.RenderStateBlock(global::UnityEngine.Rendering.RenderStateMask.Nothing);
			m_Buffer = buffer;
			m_IsOpaque = opaque;
			global::UnityEngine.Rendering.StencilState stencilState2 = stencilState;
			if (stencilState2.enabled)
			{
				m_RenderStateBlock.stencilReference = stencilReference;
				m_RenderStateBlock.mask = global::UnityEngine.Rendering.RenderStateMask.Stencil;
				m_RenderStateBlock.stencilState = stencilState2;
			}
		}

		internal void Setup(string profilerId, SekaiShaderTagType shaderTagType, bool opaque, global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Rendering.RenderQueueRange renderQueueRange, global::UnityEngine.LayerMask layerMask, global::UnityEngine.Rendering.StencilState stencilState, int stencilReference, SekaiBuffer buffer)
		{
			global::UnityEngine.Rendering.ShaderTagId[] array = new global::UnityEngine.Rendering.ShaderTagId[1];
			string beforePostProcessTag = SekaiShaderTag.GetBeforePostProcessTag(shaderTagType);
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			array[0] = new global::UnityEngine.Rendering.ShaderTagId(beforePostProcessTag);
			Setup(profilerId, array, opaque, evt, renderQueueRange, layerMask, stencilState, stencilReference, buffer);
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			SekaiBuffer buffer = m_Buffer;
			if (buffer != null)
			{
				ConfigureTarget(buffer.SekaiBufferColorHandle, m_Buffer.DepthAttachment);
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				bool flag = renderingData.cameraData.IsCameraProjectionMatrixFlipped();
				commandBuffer.SetGlobalVector(global::UnityEngine.Rendering.Universal.ShaderPropertyId.scaleBiasRt, new global::UnityEngine.Vector4
				{
					x = ((!flag) ? 1f : (-1f)),
					y = ((!flag) ? 0f : 1f),
					z = ((!flag) ? 1f : (-1f)),
					w = 1f
				});
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				global::UnityEngine.Rendering.DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, (!m_IsOpaque) ? global::UnityEngine.Rendering.SortingCriteria.CommonTransparent : renderingData.cameraData.defaultOpaqueSortFlags);
				global::UnityEngine.Rendering.FilteringSettings filteringSettings = m_FilteringSettings;
				scriptableRenderContext.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings, ref m_RenderStateBlock);
			}
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}
	}
}
