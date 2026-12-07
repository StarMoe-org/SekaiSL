using System;
using Sekai.Mysekai.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiCommonSetupPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class PropertyId
		{
			public static readonly int MysekaiScreenAspectRatio = global::UnityEngine.Shader.PropertyToID("_MysekaiScreenAspectRatio");

			public static readonly int MysekaiScreenParams = global::UnityEngine.Shader.PropertyToID("_MysekaiScreenParams");
		}

		private readonly global::UnityEngine.Rendering.ProfilingSampler _profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Set Mysekai Common Parameters");

		public void Setup(global::UnityEngine.Rendering.Universal.RenderPassEvent passEvent)
		{
			renderPassEvent = passEvent;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			commandBuffer.Clear();
			global::UnityEngine.Rendering.ProfilingSampler sampler = _profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler);
			int mysekaiScreenAspectRatio = PropertyId.MysekaiScreenAspectRatio;
			try
			{
				commandBuffer.SetGlobalFloatSafe(mysekaiScreenAspectRatio, (float)global::UnityEngine.Screen.width / (float)global::UnityEngine.Screen.height);
				int width = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width;
				int height = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height;
				global::UnityEngine.Shader.SetGlobalVector(PropertyId.MysekaiScreenParams, new global::UnityEngine.Vector4
				{
					x = width,
					y = height,
					z = 1f / (float)width + 1f,
					w = 1f / (float)height + 1f
				});
			}
			finally
			{
				profilingScope.Dispose();
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}
	}
}
