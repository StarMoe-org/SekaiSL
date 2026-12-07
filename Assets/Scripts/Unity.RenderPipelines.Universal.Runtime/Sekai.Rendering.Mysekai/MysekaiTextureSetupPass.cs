using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiTextureSetupPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			base.OnCameraSetup(cmd, ref renderingData);
			MysekaiBuffer.ReAllocateTextureIfNeeded(in renderingData.cameraData.cameraTargetDescriptor);
			cmd.SetRenderTarget(MysekaiBuffer.RTHandles.EffectSourceTex);
			cmd.ClearRenderTarget(clearDepth: true, clearColor: true, default);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
		}
	}
}
