using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	public abstract class ScriptableRendererData : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		[global::UnityEngine.Rendering.ReloadGroupAttribute]
		public sealed class DebugShaderResources
		{
			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Debug/DebugReplacement.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader debugReplacementPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Debug/HDRDebugView.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader hdrDebugViewPS;
		}

		public DebugShaderResources debugShaders;

		[global::UnityEngine.SerializeField]
		internal global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRendererFeature> m_RendererFeatures = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRendererFeature>(10);

		[global::UnityEngine.SerializeField]
		internal global::System.Collections.Generic.List<long> m_RendererFeatureMap = new global::System.Collections.Generic.List<long>(10);

		[global::UnityEngine.SerializeField]
		private bool m_UseNativeRenderPass;

		internal bool isInvalidated { get; set; }

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRendererFeature> rendererFeatures => m_RendererFeatures;

		public bool useNativeRenderPass
		{
			get
			{
				return m_UseNativeRenderPass;
			}
			set
			{
				isInvalidated = true;
				m_UseNativeRenderPass = value;
			}
		}

		protected abstract ScriptableRenderer Create();

		public void SetDirty()
		{
			isInvalidated = true;
		}

		internal ScriptableRenderer InternalCreateRenderer()
		{
			isInvalidated = false;
			return Create();
		}

		protected virtual void OnValidate()
		{
			isInvalidated = true;
		}

		protected virtual void OnEnable()
		{
			isInvalidated = true;
		}

		internal bool TryGetRendererFeature<T>(out T rendererFeature) where T : ScriptableRendererFeature
		{
			foreach (ScriptableRendererFeature rendererFeature2 in m_RendererFeatures)
			{
				if (!(rendererFeature2.GetType() == typeof(T)))
				{
					continue;
				}
				T val = rendererFeature2 as T;
				if (val is not null)
				{
					if (val is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val = null;
				}
				rendererFeature = val;
				if (rendererFeature2 is T val2 && val2 is null)
				{
					throw new global::System.InvalidCastException();
				}
				return true;
			}
			rendererFeature = null;
			return false;
		}
	}
}
