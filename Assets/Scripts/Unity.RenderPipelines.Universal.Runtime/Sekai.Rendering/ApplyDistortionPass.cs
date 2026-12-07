using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class ApplyDistortionPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private const string RenderPassName = "ApplyDistortionPass";

		private readonly int _distortionBufferPropertyId = global::UnityEngine.Shader.PropertyToID("_ScreenSpaceUvTexture");

		private readonly int _applyDistortionTexPropertyId = global::UnityEngine.Shader.PropertyToID("_ApplyDistortionTex");

		private readonly global::UnityEngine.Material _material;

		private readonly global::UnityEngine.Rendering.ProfilingSampler _renderPassProfilingSampler;

		private global::UnityEngine.Rendering.RTHandle _distortedUvBufferRTHandle;

		private global::UnityEngine.Rendering.RTHandle _dest;

		public ApplyDistortionPass(global::UnityEngine.Shader shader)
		{
			_renderPassProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("ApplyDistortionPass");
			_material = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(shader);
			renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.BeforeRenderingPostProcessing;
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle distortedUvBufferRTHandle, global::UnityEngine.Rendering.RTHandle dest)
		{
			_distortedUvBufferRTHandle = distortedUvBufferRTHandle;
			_dest = dest;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (!(_material == null) && renderingData.cameraData.cameraType != global::UnityEngine.CameraType.SceneView)
			{
				global::UnityEngine.Rendering.RenderTargetIdentifier nameID = renderingData.cameraData.renderer.cameraColorTargetHandle.nameID;
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
				commandBuffer.Clear();
				global::UnityEngine.Rendering.ProfilingSampler renderPassProfilingSampler = _renderPassProfilingSampler;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, renderPassProfilingSampler);
				int applyDistortionTexPropertyId = _applyDistortionTexPropertyId;
				try
				{
					commandBuffer.SetGlobalTexture(applyDistortionTexPropertyId, nameID);
					commandBuffer.SetGlobalTexture(value: _distortedUvBufferRTHandle.nameID, nameID: _distortionBufferPropertyId);
					Blit(commandBuffer, _distortedUvBufferRTHandle, _dest, _material);
					Blit(commandBuffer, _dest, nameID);
				}
				finally
				{
					profilingScope.Dispose();
				}
				((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
				global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
			}
		}

		public void Dispose()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(_material);
		}
	}
}
