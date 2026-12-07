using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class DistortedUvBufferPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private const string ProfilerTag = "DistortedUvBufferPass";

		private readonly global::UnityEngine.Rendering.ProfilingSampler _profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("DistortedUvBufferPass");

		private readonly global::UnityEngine.Rendering.RenderQueueRange _renderQueueRange = global::UnityEngine.Rendering.RenderQueueRange.all;

		private readonly global::UnityEngine.Rendering.ShaderTagId _shaderTagId;

		private global::UnityEngine.Rendering.FilteringSettings _filteringSettings;

		private global::UnityEngine.Rendering.RTHandle _renderTargetRTHandle;

		public DistortedUvBufferPass(string lightMode)
		{
			global::UnityEngine.Rendering.RenderQueueRange renderQueueRange = _renderQueueRange;
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			_filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2);
			renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.AfterRenderingTransparents;
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			_shaderTagId = new global::UnityEngine.Rendering.ShaderTagId(lightMode);
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle renderTargetRTHandle)
		{
			_renderTargetRTHandle = renderTargetRTHandle;
		}

		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			ConfigureTarget(_renderTargetRTHandle, renderingData.cameraData.renderer.cameraDepthTargetHandle);
			ConfigureClear(global::UnityEngine.Rendering.ClearFlag.Color, default);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			commandBuffer.Clear();
			global::UnityEngine.Rendering.ProfilingSampler sampler = _profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				global::UnityEngine.Rendering.DrawingSettings drawSettings = CreateDrawingSettings(_shaderTagId, ref renderingData, global::UnityEngine.Rendering.SortingCriteria.CommonTransparent);
				global::UnityEngine.Rendering.CullingResults cullResults = renderingData.cullResults;
				global::UnityEngine.Rendering.FilteringSettings filteringSettings = _filteringSettings;
				global::UnityEngine.Rendering.RendererListParams rendererListParams = default;
				rendererListParams = new global::UnityEngine.Rendering.RendererListParams(cullResults, drawSettings, filteringSettings);
				commandBuffer.DrawRendererList(scriptableRenderContext.CreateRendererList(ref rendererListParams));
			}
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}
	}
}
