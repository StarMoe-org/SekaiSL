using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public class RenderGraphDefaultResources
	{
		private bool m_IsValid;

		private global::UnityEngine.Rendering.RTHandle m_BlackTexture2D;

		private global::UnityEngine.Rendering.RTHandle m_WhiteTexture2D;

		private global::UnityEngine.Rendering.RTHandle m_ShadowTexture2D;

		public TextureHandle blackTexture { get; private set; }

		public TextureHandle whiteTexture { get; private set; }

		public TextureHandle clearTextureXR { get; private set; }

		public TextureHandle magentaTextureXR { get; private set; }

		public TextureHandle blackTextureXR { get; private set; }

		public TextureHandle blackTextureArrayXR { get; private set; }

		public TextureHandle blackUIntTextureXR { get; private set; }

		public TextureHandle blackTexture3DXR { get; private set; }

		public TextureHandle whiteTextureXR { get; private set; }

		public TextureHandle defaultShadowTexture { get; private set; }

		internal RenderGraphDefaultResources()
		{
			m_BlackTexture2D = global::UnityEngine.Rendering.RTHandles.Alloc(global::UnityEngine.Texture2D.blackTexture);
			m_WhiteTexture2D = global::UnityEngine.Rendering.RTHandles.Alloc(global::UnityEngine.Texture2D.whiteTexture);
			m_ShadowTexture2D = global::UnityEngine.Rendering.RTHandles.Alloc(1, 1, 1, global::UnityEngine.Rendering.DepthBits.Depth32, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, global::UnityEngine.Rendering.TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, isShadowMap: true);
		}

		internal void Cleanup()
		{
			m_BlackTexture2D.Release();
			m_WhiteTexture2D.Release();
			m_ShadowTexture2D.Release();
		}

		internal void InitializeForRendering(RenderGraph renderGraph)
		{
			blackTexture = renderGraph.ImportTexture(m_BlackTexture2D);
			whiteTexture = renderGraph.ImportTexture(m_WhiteTexture2D);
			defaultShadowTexture = renderGraph.ImportTexture(m_ShadowTexture2D);
			clearTextureXR = renderGraph.ImportTexture(global::UnityEngine.Rendering.TextureXR.GetClearTexture());
			magentaTextureXR = renderGraph.ImportTexture(global::UnityEngine.Rendering.TextureXR.GetMagentaTexture());
			blackTextureXR = renderGraph.ImportTexture(global::UnityEngine.Rendering.TextureXR.GetBlackTexture());
			blackTextureArrayXR = renderGraph.ImportTexture(global::UnityEngine.Rendering.TextureXR.GetBlackTextureArray());
			blackUIntTextureXR = renderGraph.ImportTexture(global::UnityEngine.Rendering.TextureXR.GetBlackUIntTexture());
			blackTexture3DXR = renderGraph.ImportTexture(global::UnityEngine.Rendering.TextureXR.GetBlackTexture3D());
			whiteTextureXR = renderGraph.ImportTexture(global::UnityEngine.Rendering.TextureXR.GetWhiteTexture());
		}
	}
}
