using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class RenderColorLUT : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Texture3D Lut3DTexture;

		public global::UnityEngine.Vector2 LutPoint = default;

		public global::UnityEngine.Vector2 NonLutPoint = default;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float LutBlend = 1f;

		private void Update()
		{
			global::UnityEngine.Rendering.RenderPipeline currentPipeline = global::UnityEngine.Rendering.RenderPipelineManager.currentPipeline;
			if (currentPipeline != null && currentPipeline is SekaiRenderPipelineInstance)
			{
				SekaiRenderPipelineInstance sekaiRenderPipelineInstance = currentPipeline as SekaiRenderPipelineInstance;
				if (!sekaiRenderPipelineInstance.disposed)
				{
					sekaiRenderPipelineInstance.LightingParameter.Lut3DTexture = Lut3DTexture;
					sekaiRenderPipelineInstance.LightingParameter.LutPoint = LutPoint;
					sekaiRenderPipelineInstance.LightingParameter.NonLutPoint = NonLutPoint;
					sekaiRenderPipelineInstance.LightingParameter.LutBlend = LutBlend;
				}
			}
		}

		public void Reset()
		{
			Lut3DTexture = null;
			LutPoint = default;
			NonLutPoint = default;
			LutBlend = 0f;
		}
	}
}
