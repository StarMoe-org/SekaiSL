using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::System.ObsoleteAttribute("ForwardRendererData has been deprecated (UnityUpgradable) -> UniversalRendererData", true)]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	[global::UnityEngine.Rendering.ReloadGroupAttribute]
	public class ForwardRendererData : ScriptableRendererData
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

			[global::System.ObsoleteAttribute("Use fallbackErrorPS instead")]
			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/MaterialError.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader materialErrorPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/CoreBlit.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			[global::UnityEngine.SerializeField]
			internal global::UnityEngine.Shader coreBlitPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/CoreBlitColorAndDepth.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			[global::UnityEngine.SerializeField]
			internal global::UnityEngine.Shader coreBlitColorAndDepthPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/CameraMotionVectors.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader cameraMotionVector;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/ObjectMotionVectors.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader objectMotionVector;
		}

		private const string k_ErrorMessage = "ForwardRendererData has been deprecated. Use UniversalRendererData instead";

		public ShaderResources shaders;

		public PostProcessData postProcessData;

		[global::UnityEngine.Rendering.ReloadAttribute("Runtime/Data/XRSystemData.asset", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		public XRSystemData xrSystemData;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.LayerMask m_OpaqueLayerMask;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.LayerMask m_TransparentLayerMask;

		[global::UnityEngine.SerializeField]
		private StencilStateData m_DefaultStencilState;

		[global::UnityEngine.SerializeField]
		private bool m_ShadowTransparentReceive;

		[global::UnityEngine.SerializeField]
		private RenderingMode m_RenderingMode;

		[global::UnityEngine.SerializeField]
		private DepthPrimingMode m_DepthPrimingMode;

		[global::UnityEngine.SerializeField]
		private bool m_AccurateGbufferNormals;

		[global::UnityEngine.SerializeField]
		private bool m_ClusteredRendering;

		[global::UnityEngine.SerializeField]
		private TileSize m_TileSize;

		public global::UnityEngine.LayerMask opaqueLayerMask
		{
			get
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		public global::UnityEngine.LayerMask transparentLayerMask
		{
			get
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		public StencilStateData defaultStencilState
		{
			get
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		public bool shadowTransparentReceive
		{
			get
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		public RenderingMode renderingMode
		{
			get
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		public bool accurateGbufferNormals
		{
			get
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
			set
			{
				throw new global::System.NotSupportedException("ForwardRendererData has been deprecated. Use UniversalRendererData instead");
			}
		}

		protected override ScriptableRenderer Create()
		{
			global::UnityEngine.Debug.LogWarning("Forward Renderer Data has been deprecated, " + name + " will be upgraded to a UniversalRendererData.");
			return null;
		}
	}
}
