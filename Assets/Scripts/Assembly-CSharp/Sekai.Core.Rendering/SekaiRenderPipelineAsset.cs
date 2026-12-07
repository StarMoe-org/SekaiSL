using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "NewSekaiRenderPipelineAsset", menuName = "Sekai/Rendering/SekaiRenderPipelineAsset")]
	[global::UnityEngine.ExecuteInEditMode]
	public class SekaiRenderPipelineAsset : global::UnityEngine.Rendering.RenderPipelineAsset
	{
		public enum GraphicsQuality
		{
			High = 500,
			Middle = 300,
			Low = 100
		}

		[global::UnityEngine.SerializeField]
		private GraphicsQuality graphicsQuality = GraphicsQuality.Low;

		[global::UnityEngine.SerializeField]
		private bool useBlendBuffer = true;

		[global::UnityEngine.RangeAttribute(0.1f, 1f)]
		[global::UnityEngine.SerializeField]
		private float blendBufferSize = 0.5f;

		[global::UnityEngine.SerializeField]
		private bool useSRPBatcher = true;

		[global::UnityEngine.SerializeField]
		private bool useDepthFade = true;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Mesh flareLightMesh;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture flareLightTexture;

		public GraphicsQuality Quality => graphicsQuality;

		public bool UseBlendBuffer => useBlendBuffer;

		public float BlendBufferSize => blendBufferSize;

		public bool UseSRPBatcher => useSRPBatcher;

		public bool UseDepthFade => useDepthFade;

		public global::UnityEngine.Mesh FlareLightMesh => flareLightMesh;

		public global::UnityEngine.Texture FlareLightTexture => flareLightTexture;

		protected override global::UnityEngine.Rendering.RenderPipeline CreatePipeline()
		{
			return new SekaiRenderPipelineInstance(this);
		}
	}
}
