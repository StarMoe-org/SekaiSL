using System;

namespace UnityEngine.Rendering.Universal.Internal
{
	internal class DrawObjectsWithRenderingLayersPass : DrawObjectsPass
	{
		private global::UnityEngine.Rendering.RTHandle[] m_ColorTargetIndentifiers;

		private global::UnityEngine.Rendering.RTHandle m_DepthTargetIndentifiers;

		public DrawObjectsWithRenderingLayersPass(global::UnityEngine.Rendering.Universal.URPProfileId profilerTag, bool opaque, global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Rendering.RenderQueueRange renderQueueRange, global::UnityEngine.LayerMask layerMask, global::UnityEngine.Rendering.StencilState stencilState, int stencilReference)
			: base(profilerTag, opaque, evt, renderQueueRange, layerMask, stencilState, stencilReference)
		{
			m_ColorTargetIndentifiers = new global::UnityEngine.Rendering.RTHandle[2];
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle colorAttachment, global::UnityEngine.Rendering.RTHandle renderingLayersTexture, global::UnityEngine.Rendering.RTHandle depthAttachment)
		{
			string paramName;
			string message;
			if (colorAttachment != null)
			{
				if (renderingLayersTexture != null)
				{
					if (depthAttachment != null)
					{
						global::UnityEngine.Rendering.RTHandle[] colorTargetIndentifiers = m_ColorTargetIndentifiers;
						if (((!colorTargetIndentifiers.GetType().GetElementType().IsInstanceOfType(colorAttachment)) ? null : colorAttachment) != null)
						{
							colorTargetIndentifiers[0] = colorAttachment;
							global::UnityEngine.Rendering.RTHandle[] colorTargetIndentifiers2 = m_ColorTargetIndentifiers;
							if (((!colorTargetIndentifiers2.GetType().GetElementType().IsInstanceOfType(renderingLayersTexture)) ? null : renderingLayersTexture) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							colorTargetIndentifiers2[1] = renderingLayersTexture;
							m_DepthTargetIndentifiers = depthAttachment;
							return;
						}
						throw new global::System.ArrayTypeMismatchException();
					}
					paramName = "depthAttachment";
					message = "Depth attachment can not be null";
				}
				else
				{
					paramName = "renderingLayersTexture";
					message = "Rendering layers attachment can not be null";
				}
			}
			else
			{
				paramName = "colorAttachment";
				message = "Color attachment can not be null";
			}
			throw new global::System.ArgumentException(message, paramName);
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			ConfigureTarget(m_ColorTargetIndentifiers, m_DepthTargetIndentifiers);
		}

		protected override void OnExecute(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_WRITE_RENDERING_LAYERS", state: true);
		}
	}
}
