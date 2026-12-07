using System;
using System.Collections.Generic;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.Serialization;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	[global::UnityEngine.Scripting.APIUpdating.MovedFromAttribute("UnityEngine.Experimental.Rendering.Universal")]
	[global::UnityEngine.Rendering.ReloadGroupAttribute]
	public class Renderer2DData : ScriptableRendererData
	{
		internal enum Renderer2DDefaultMaterialType
		{
			Lit,
			Unlit,
			Custom
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.TransparencySortMode m_TransparencySortMode;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_TransparencySortAxis;

		[global::UnityEngine.SerializeField]
		private float m_HDREmulationScale;

		[global::UnityEngine.RangeAttribute(0.01f, 1f)]
		[global::UnityEngine.SerializeField]
		private float m_LightRenderTextureScale;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_LightOperations")]
		[global::UnityEngine.SerializeField]
		private Light2DBlendStyle[] m_LightBlendStyles;

		[global::UnityEngine.SerializeField]
		private bool m_UseDepthStencilBuffer;

		[global::UnityEngine.SerializeField]
		private bool m_UseCameraSortingLayersTexture;

		[global::UnityEngine.SerializeField]
		private int m_CameraSortingLayersTextureBound;

		[global::UnityEngine.SerializeField]
		private Downsampling m_CameraSortingLayerDownsamplingMethod;

		[global::UnityEngine.SerializeField]
		private uint m_MaxLightRenderTextureCount;

		[global::UnityEngine.SerializeField]
		private uint m_MaxShadowRenderTextureCount;

		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/2D/Light2D-Shape.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader m_ShapeLightShader;

		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/2D/Light2D-Shape-Volumetric.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader m_ShapeLightVolumeShader;

		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/2D/Light2D-Point.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader m_PointLightShader;

		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/2D/Light2D-Point-Volumetric.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader m_PointLightVolumeShader;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/CoreBlit.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		private global::UnityEngine.Shader m_CoreBlitShader;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/BlitHDROverlay.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		private global::UnityEngine.Shader m_BlitHDROverlay;

		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/CoreBlitColorAndDepth.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader m_CoreBlitColorAndDepthPS;

		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/Sampling.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader m_SamplingShader;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/2D/Shadow2D-Projected.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		private global::UnityEngine.Shader m_ProjectedShadowShader;

		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/2D/Shadow2D-Shadow-Sprite.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader m_SpriteShadowShader;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/2D/Shadow2D-Unshadow-Sprite.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		private global::UnityEngine.Shader m_SpriteUnshadowShader;

		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/2D/Shadow2D-Unshadow-Geometry.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader m_GeometryUnshadowShader;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/FallbackError.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		private global::UnityEngine.Shader m_FallbackErrorShader;

		[global::UnityEngine.SerializeField]
		private PostProcessData m_PostProcessData;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Rendering.ReloadAttribute("Runtime/2D/Data/Textures/FalloffLookupTexture.png", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		private global::UnityEngine.Texture2D m_FallOffLookup;

		internal global::UnityEngine.Rendering.RTHandle normalsRenderTarget;

		internal int normalsRenderTargetId;

		internal global::UnityEngine.Rendering.RTHandle shadowsRenderTarget;

		internal int shadowsRenderTargetId;

		internal global::UnityEngine.Rendering.RTHandle cameraSortingLayerRenderTarget;

		internal int cameraSortingLayerRenderTargetId;

		public float hdrEmulationScale => m_HDREmulationScale;

		internal float lightRenderTextureScale => m_LightRenderTextureScale;

		public Light2DBlendStyle[] lightBlendStyles => m_LightBlendStyles;

		internal bool useDepthStencilBuffer => m_UseDepthStencilBuffer;

		internal global::UnityEngine.Texture2D fallOffLookup => m_FallOffLookup;

		internal global::UnityEngine.Shader shapeLightShader => m_ShapeLightShader;

		internal global::UnityEngine.Shader shapeLightVolumeShader => m_ShapeLightVolumeShader;

		internal global::UnityEngine.Shader pointLightShader => m_PointLightShader;

		internal global::UnityEngine.Shader pointLightVolumeShader => m_PointLightVolumeShader;

		internal global::UnityEngine.Shader blitShader => m_CoreBlitShader;

		internal global::UnityEngine.Shader blitHDROverlay => m_BlitHDROverlay;

		internal global::UnityEngine.Shader coreBlitPS => m_CoreBlitShader;

		internal global::UnityEngine.Shader coreBlitColorAndDepthPS => m_CoreBlitColorAndDepthPS;

		internal global::UnityEngine.Shader samplingShader => m_SamplingShader;

		internal PostProcessData postProcessData
		{
			get
			{
				return m_PostProcessData;
			}
			set
			{
				m_PostProcessData = value;
			}
		}

		internal global::UnityEngine.Shader spriteShadowShader => m_SpriteShadowShader;

		internal global::UnityEngine.Shader spriteUnshadowShader => m_SpriteUnshadowShader;

		internal global::UnityEngine.Shader geometryUnshadowShader => m_GeometryUnshadowShader;

		internal global::UnityEngine.Shader projectedShadowShader => m_ProjectedShadowShader;

		internal global::UnityEngine.TransparencySortMode transparencySortMode => m_TransparencySortMode;

		internal global::UnityEngine.Vector3 transparencySortAxis => m_TransparencySortAxis;

		internal uint lightRenderTextureMemoryBudget => m_MaxLightRenderTextureCount;

		internal uint shadowRenderTextureMemoryBudget => m_MaxShadowRenderTextureCount;

		internal bool useCameraSortingLayerTexture => m_UseCameraSortingLayersTexture;

		internal int cameraSortingLayerTextureBound => m_CameraSortingLayersTextureBound;

		internal Downsampling cameraSortingLayerDownsamplingMethod => m_CameraSortingLayerDownsamplingMethod;

		internal global::System.Collections.Generic.Dictionary<uint, global::UnityEngine.Material> lightMaterials { get; }

		internal global::UnityEngine.Material[] spriteSelfShadowMaterial { get; set; }

		internal global::UnityEngine.Material[] spriteUnshadowMaterial { get; set; }

		internal global::UnityEngine.Material[] geometryUnshadowMaterial { get; set; }

		internal global::UnityEngine.Material[] projectedShadowMaterial { get; set; }

		internal global::UnityEngine.Material[] stencilOnlyShadowMaterial { get; set; }

		internal bool isNormalsRenderTargetValid { get; set; }

		internal float normalsRenderTargetScale { get; set; }

		internal ILight2DCullResult lightCullResult { get; set; }

		protected override ScriptableRenderer Create()
		{
			return new Renderer2D(this);
		}

		internal void Dispose()
		{
			Light2DBlendStyle[] array = m_LightBlendStyles;
			for (long num = 0L; num < array.Length; num++)
			{
				global::UnityEngine.Rendering.RTHandle renderTargetHandle = array[(nint)num].renderTargetHandle;
				if (renderTargetHandle != null)
				{
					renderTargetHandle.Release();
					array = m_LightBlendStyles;
				}
			}
			foreach (global::System.Collections.Generic.KeyValuePair<uint, global::UnityEngine.Material> item in lightMaterials)
			{
				global::UnityEngine.Rendering.CoreUtils.Destroy(item.Value);
			}
			lightMaterials.Clear();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			Light2DBlendStyle[] array = m_LightBlendStyles;
			long num = 0L;
			int num2 = 0;
			while (num < array.Length)
			{
				int renderTargetHandleId = global::UnityEngine.Shader.PropertyToID($"_ShapeLightTexture{num2}");
				array[(nint)num].renderTargetHandleId = renderTargetHandleId;
				Light2DBlendStyle[] array2 = m_LightBlendStyles;
				global::UnityEngine.Rendering.RTHandle renderTargetHandle = global::UnityEngine.Rendering.RTHandles.Alloc(array2[(nint)num].renderTargetHandleId, $"_ShapeLightTexture{num2}");
				array2[(nint)num].renderTargetHandle = renderTargetHandle;
				array = m_LightBlendStyles;
				num++;
				num2++;
			}
			normalsRenderTarget = global::UnityEngine.Rendering.RTHandles.Alloc(normalsRenderTargetId = global::UnityEngine.Shader.PropertyToID("_NormalMap"), "_NormalMap");
			shadowsRenderTarget = global::UnityEngine.Rendering.RTHandles.Alloc(shadowsRenderTargetId = global::UnityEngine.Shader.PropertyToID("_ShadowTex"), "_ShadowTex");
			cameraSortingLayerRenderTarget = global::UnityEngine.Rendering.RTHandles.Alloc(cameraSortingLayerRenderTargetId = global::UnityEngine.Shader.PropertyToID("_CameraSortingLayerTexture"), "_CameraSortingLayerTexture");
			spriteSelfShadowMaterial = null;
			spriteUnshadowMaterial = null;
			projectedShadowMaterial = null;
			stencilOnlyShadowMaterial = null;
		}

		public Renderer2DData()
		{
			float x = global::UnityEngine.Vector3.up.x;
			float y = global::UnityEngine.Vector3.up.y;
			float z = global::UnityEngine.Vector3.up.z;
			m_HDREmulationScale = 1f;
			m_LightRenderTextureScale = 0.5f;
			m_TransparencySortAxis.x = x;
			m_TransparencySortAxis.y = y;
			m_UseDepthStencilBuffer = true;
			m_TransparencySortAxis.z = z;
			m_MaxLightRenderTextureCount = 16u;
			m_MaxShadowRenderTextureCount = 1u;
			lightMaterials = new global::System.Collections.Generic.Dictionary<uint, global::UnityEngine.Material>();
		}
	}
}
