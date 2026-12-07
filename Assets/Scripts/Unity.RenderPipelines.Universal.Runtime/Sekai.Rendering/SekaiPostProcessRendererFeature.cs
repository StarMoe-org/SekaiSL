using Sekai.Rendering.PostPrcessV2;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class SekaiPostProcessRendererFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		private global::Sekai.Rendering.PostPrcessV2.SekaiPostProcessPass m_Pass;

		public override void Create()
		{
			if (m_Pass == null)
			{
				m_Pass = new global::Sekai.Rendering.PostPrcessV2.SekaiPostProcessPass();
			}
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			string text;
			if (renderer != null)
			{
				if (renderer is SekaiRenderer)
				{
					SekaiRenderer sekaiRenderer = renderer as SekaiRenderer;
					if (sekaiRenderer.ApplySekaiPostProcess)
					{
						global::Sekai.Rendering.PostPrcessV2.SekaiPostProcessPass pass = m_Pass;
						if (pass != null)
						{
							sekaiRenderer.EnqueuePass(pass);
						}
					}
					return;
				}
				text = renderer.GetType().Name;
			}
			else
			{
				text = null;
			}
			global::UnityEngine.Debug.LogWarning("[SekaiPostProcessV2RendererFeature] SekaiPostProcessV2Pass is not support current renderer " + text);
		}

		public override void SetupRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, in global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (renderer == null || !(renderer is SekaiRenderer))
			{
				return;
			}
			SekaiRenderer sekaiRenderer = renderer as SekaiRenderer;
			if (sekaiRenderer.ApplySekaiPostProcess)
			{
				global::Sekai.Rendering.PostPrcessV2.SekaiPostProcessPass pass = m_Pass;
				if (pass != null)
				{
					global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
					SekaiBuffer sekaiBuffer = sekaiRenderer.SekaiBuffer;
					global::UnityEngine.Rendering.RTHandle source = sekaiRenderer.m_ActiveCameraColorAttachment;
					pass.Setup(global::UnityEngine.Rendering.Universal.RenderPassEvent.BeforeRenderingPostProcessing, sekaiBuffer, cameraTargetDescriptor, in source, in source);
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			m_Pass?.Dispose();
			m_Pass = null;
		}
	}
}
