using System;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.ExcludeFromPresetAttribute]
	public abstract class ScriptableRendererFeature : global::UnityEngine.ScriptableObject, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private bool m_Active = true;

		public bool isActive => m_Active;

		public abstract void Create();

		public virtual void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData)
		{
		}

		public abstract void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData);

		public virtual void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
		{
		}

		private void OnEnable()
		{
			Create();
		}

		private void OnValidate()
		{
			Create();
		}

		internal virtual bool SupportsNativeRenderPass()
		{
			return false;
		}

		internal virtual bool RequireRenderingLayers(bool isDeferred, bool needsGBufferAccurateNormals, out RenderingLayerUtils.Event atEvent, out RenderingLayerUtils.MaskSize maskSize)
		{
			atEvent = RenderingLayerUtils.Event.DepthNormalPrePass;
			maskSize = RenderingLayerUtils.MaskSize.Bits8;
			return false;
		}

		public void SetActive(bool active)
		{
			m_Active = active;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			global::System.GC.SuppressFinalize(this);
		}

		protected virtual void Dispose(bool disposing)
		{
		}
	}
}
