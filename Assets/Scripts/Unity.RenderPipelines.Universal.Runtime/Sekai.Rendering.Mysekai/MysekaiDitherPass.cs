using System;
using Sekai.Mysekai.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiDitherPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class PropertyId
		{
			public static readonly int DitherStartDistance = global::UnityEngine.Shader.PropertyToID("_DitherStartDistance");

			public static readonly int DitherLengthRcp = global::UnityEngine.Shader.PropertyToID("_DitherLengthRcp");

			public static readonly int DitherAvatarViewPosition = global::UnityEngine.Shader.PropertyToID("_DitherAvatarViewPosition");

			public static readonly int CircleDitherSizeRcp = global::UnityEngine.Shader.PropertyToID("_CircleDitherSizeRcp");
		}

		private readonly global::UnityEngine.Rendering.ProfilingSampler _profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Set Dither");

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
			int ditherStartDistance = PropertyId.DitherStartDistance;
			try
			{
				commandBuffer.SetGlobalFloatSafe(ditherStartDistance, MysekaiDitherSettings.DitherStartDistance);
				commandBuffer.SetGlobalFloatSafe(PropertyId.DitherLengthRcp, 1f / MysekaiDitherSettings.DitherLength);
				int ditherAvatarViewPosition = PropertyId.DitherAvatarViewPosition;
				float x = MysekaiDitherSettings.DitherAvatarViewPosition.x;
				float y = MysekaiDitherSettings.DitherAvatarViewPosition.y;
				float z = MysekaiDitherSettings.DitherAvatarViewPosition.z;
				commandBuffer.SetGlobalVectorSafe(ditherAvatarViewPosition, new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z
				});
				commandBuffer.SetGlobalFloat(PropertyId.CircleDitherSizeRcp, 1f / MysekaiDitherSettings.CircleDitherSize);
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
