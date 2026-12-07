using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.ReloadGroupAttribute]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	public class UniversalRendererData : ScriptableRendererData, global::UnityEngine.ISerializationCallbackReceiver
	{
		[global::System.SerializableAttribute]
		[global::UnityEngine.Rendering.ReloadGroupAttribute]
		public sealed class ShaderResources
		{
			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/Blit.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader blitPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/CopyDepth.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader copyDepthPS;

			[global::System.ObsoleteAttribute("Obsolete, this feature will be supported by new 'ScreenSpaceShadows' renderer feature")]
			public global::UnityEngine.Shader screenSpaceShadowPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/Sampling.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader samplingPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/StencilDeferred.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader stencilDeferredPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/FallbackError.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader fallbackErrorPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/FallbackLoading.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader fallbackLoadingPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/MaterialError.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			[global::System.ObsoleteAttribute("Use fallbackErrorPS instead")]
			public global::UnityEngine.Shader materialErrorPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/CoreBlit.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			[global::UnityEngine.SerializeField]
			internal global::UnityEngine.Shader coreBlitPS;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/CoreBlitColorAndDepth.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			internal global::UnityEngine.Shader coreBlitColorAndDepthPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/BlitHDROverlay.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			[global::UnityEngine.SerializeField]
			internal global::UnityEngine.Shader blitHDROverlay;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/CameraMotionVectors.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader cameraMotionVector;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/ObjectMotionVectors.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader objectMotionVector;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/LensFlareDataDriven.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader dataDrivenLensFlare;
		}

		public PostProcessData postProcessData;

		[global::UnityEngine.Rendering.ReloadAttribute("Runtime/Data/XRSystemData.asset", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		public XRSystemData xrSystemData;

		public ShaderResources shaders;

		private const int k_LatestAssetVersion = 2;

		[global::UnityEngine.SerializeField]
		private int m_AssetVersion;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.LayerMask m_OpaqueLayerMask = -1;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.LayerMask m_TransparentLayerMask = -1;

		[global::UnityEngine.SerializeField]
		private StencilStateData m_DefaultStencilState = new StencilStateData
		{
			passOperation = global::UnityEngine.Rendering.StencilOp.Replace
		};

		[global::UnityEngine.SerializeField]
		private bool m_ShadowTransparentReceive = true;

		[global::UnityEngine.SerializeField]
		private RenderingMode m_RenderingMode;

		[global::UnityEngine.SerializeField]
		private DepthPrimingMode m_DepthPrimingMode;

		[global::UnityEngine.SerializeField]
		private CopyDepthMode m_CopyDepthMode = CopyDepthMode.AfterTransparents;

		[global::UnityEngine.SerializeField]
		private bool m_AccurateGbufferNormals;

		[global::UnityEngine.SerializeField]
		private IntermediateTextureMode m_IntermediateTextureMode = IntermediateTextureMode.Always;

		public global::UnityEngine.LayerMask opaqueLayerMask
		{
			get
			{
				return m_OpaqueLayerMask;
			}
			set
			{
				SetDirty();
				m_OpaqueLayerMask = value;
			}
		}

		public global::UnityEngine.LayerMask transparentLayerMask
		{
			get
			{
				return m_TransparentLayerMask;
			}
			set
			{
				SetDirty();
				m_TransparentLayerMask = value;
			}
		}

		public StencilStateData defaultStencilState
		{
			get
			{
				return m_DefaultStencilState;
			}
			set
			{
				SetDirty();
				m_DefaultStencilState = value;
			}
		}

		public bool shadowTransparentReceive
		{
			get
			{
				return m_ShadowTransparentReceive;
			}
			set
			{
				SetDirty();
				m_ShadowTransparentReceive = value;
			}
		}

		public RenderingMode renderingMode
		{
			get
			{
				return m_RenderingMode;
			}
			set
			{
				SetDirty();
				m_RenderingMode = value;
			}
		}

		public DepthPrimingMode depthPrimingMode
		{
			get
			{
				return m_DepthPrimingMode;
			}
			set
			{
				SetDirty();
				m_DepthPrimingMode = value;
			}
		}

		public CopyDepthMode copyDepthMode
		{
			get
			{
				return m_CopyDepthMode;
			}
			set
			{
				SetDirty();
				m_CopyDepthMode = value;
			}
		}

		public bool accurateGbufferNormals
		{
			get
			{
				return m_AccurateGbufferNormals;
			}
			set
			{
				SetDirty();
				m_AccurateGbufferNormals = value;
			}
		}

		public IntermediateTextureMode intermediateTextureMode
		{
			get
			{
				return m_IntermediateTextureMode;
			}
			set
			{
				SetDirty();
				m_IntermediateTextureMode = value;
			}
		}

		protected override ScriptableRenderer Create()
		{
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			return new UniversalRenderer(this);
		}

		protected override void OnEnable()
		{
			base.OnEnable();
		}

		private void ReloadAllNullProperties()
		{
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			m_AssetVersion = 2;
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			if (m_AssetVersion <= 1)
			{
				m_CopyDepthMode = CopyDepthMode.AfterOpaques;
			}
			m_AssetVersion = 2;
		}
	}
}
