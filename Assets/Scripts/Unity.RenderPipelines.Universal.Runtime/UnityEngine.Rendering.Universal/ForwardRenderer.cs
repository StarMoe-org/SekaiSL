using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.ObsoleteAttribute("ForwardRenderer has been deprecated (UnityUpgradable) -> UniversalRenderer", true)]
	public sealed class ForwardRenderer : ScriptableRenderer
	{
		private static readonly string k_ErrorMessage = "ForwardRenderer has been deprecated. Use UniversalRenderer instead";

		public ForwardRenderer(ForwardRendererData data)
			: base(data)
		{
			throw new global::System.NotSupportedException(k_ErrorMessage);
		}

		public override void Setup(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			throw new global::System.NotSupportedException(k_ErrorMessage);
		}

		public override void SetupLights(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			throw new global::System.NotSupportedException(k_ErrorMessage);
		}

		public override void SetupCullingParameters(ref global::UnityEngine.Rendering.ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
		{
			throw new global::System.NotSupportedException(k_ErrorMessage);
		}

		public override void FinishRendering(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			throw new global::System.NotSupportedException(k_ErrorMessage);
		}

		internal override void SwapColorBuffer(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			throw new global::System.NotSupportedException(k_ErrorMessage);
		}

		internal override global::UnityEngine.Rendering.RTHandle GetCameraColorFrontBuffer(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			throw new global::System.NotImplementedException();
		}
	}
}
