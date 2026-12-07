using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class CapturePass : ScriptableRenderPass
	{
		private global::UnityEngine.Rendering.RTHandle m_CameraColorHandle;

		private const string m_ProfilerTag = "Capture Pass";

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Capture Pass");

		public CapturePass(RenderPassEvent evt)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("CapturePass");
			renderPassEvent = evt;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			ScriptableRenderer renderer = renderingData.cameraData.renderer;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			m_CameraColorHandle = renderer.GetCameraColorBackBuffer(commandBuffer);
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				global::UnityEngine.Rendering.RenderTargetIdentifier nameID = m_CameraColorHandle.nameID;
				global::System.Collections.Generic.IEnumerator<global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer>> captureActions = renderingData.cameraData.captureActions;
				captureActions.Reset();
				while (captureActions.MoveNext())
				{
					captureActions.Current(nameID, renderingData.commandBuffer);
				}
			}
		}
	}
}
