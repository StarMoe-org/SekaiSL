using System;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.DisallowMultipleComponent]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Light))]
	public class UniversalAdditionalLightData : global::UnityEngine.MonoBehaviour, global::UnityEngine.ISerializationCallbackReceiver, global::UnityEngine.Rendering.IAdditionalData
	{
		[global::UnityEngine.SerializeField]
		private int m_Version = 3;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("Controls if light Shadow Bias parameters use pipeline settings.")]
		private bool m_UsePipelineSettings = true;

		public static readonly int AdditionalLightsShadowResolutionTierCustom = -1;

		public static readonly int AdditionalLightsShadowResolutionTierLow = 0;

		public static readonly int AdditionalLightsShadowResolutionTierMedium = 1;

		public static readonly int AdditionalLightsShadowResolutionTierHigh = 2;

		public static readonly int AdditionalLightsShadowDefaultResolutionTier = 2;

		public static readonly int AdditionalLightsShadowDefaultCustomResolution = 128;

		public static readonly int AdditionalLightsShadowMinimumResolution = 128;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("Controls if light shadow resolution uses pipeline settings.")]
		private int m_AdditionalLightsShadowResolutionTier;

		[global::UnityEngine.SerializeField]
		[global::System.ObsoleteAttribute("This is obsolete, please use m_RenderingLayerMask instead.", false)]
		private LightLayerEnum m_LightLayerMask;

		[global::UnityEngine.SerializeField]
		private uint m_RenderingLayers;

		[global::UnityEngine.SerializeField]
		private bool m_CustomShadowLayers;

		[global::UnityEngine.SerializeField]
		private LightLayerEnum m_ShadowLayerMask;

		[global::UnityEngine.SerializeField]
		private uint m_ShadowRenderingLayers;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 m_LightCookieSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 m_LightCookieOffset;

		[global::UnityEngine.SerializeField]
		private SoftShadowQuality m_SoftShadowQuality;

		internal int version => m_Version;

		public bool usePipelineSettings
		{
			get
			{
				return m_UsePipelineSettings;
			}
			set
			{
				m_UsePipelineSettings = value;
			}
		}

		public int additionalLightsShadowResolutionTier => m_AdditionalLightsShadowResolutionTier;

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerMask instead.", false)]
		public LightLayerEnum lightLayerMask
		{
			get
			{
				return m_LightLayerMask;
			}
			set
			{
				m_LightLayerMask = value;
			}
		}

		public uint renderingLayers
		{
			get
			{
				return m_RenderingLayers;
			}
			set
			{
				m_RenderingLayers = value;
			}
		}

		public bool customShadowLayers
		{
			get
			{
				return m_CustomShadowLayers;
			}
			set
			{
				m_CustomShadowLayers = value;
			}
		}

		[global::System.ObsoleteAttribute("This is obsolete, please use shadowRenderingLayerMask instead.", false)]
		public LightLayerEnum shadowLayerMask
		{
			get
			{
				return m_ShadowLayerMask;
			}
			set
			{
				m_ShadowLayerMask = value;
			}
		}

		public uint shadowRenderingLayers
		{
			get
			{
				return m_ShadowRenderingLayers;
			}
			set
			{
				m_ShadowRenderingLayers = value;
			}
		}

		[global::UnityEngine.TooltipAttribute("Controls the size of the cookie mask currently assigned to the light.")]
		public global::UnityEngine.Vector2 lightCookieSize
		{
			get
			{
				return m_LightCookieSize;
			}
			set
			{
				m_LightCookieSize = value;
			}
		}

		[global::UnityEngine.TooltipAttribute("Controls the offset of the cookie mask currently assigned to the light.")]
		public global::UnityEngine.Vector2 lightCookieOffset
		{
			get
			{
				return m_LightCookieOffset;
			}
			set
			{
				m_LightCookieOffset = value;
			}
		}

		[global::UnityEngine.TooltipAttribute("Controls the filtering quality of soft shadows. Higher quality has lower performance.")]
		public SoftShadowQuality softShadowQuality
		{
			get
			{
				return m_SoftShadowQuality;
			}
			set
			{
				m_SoftShadowQuality = value;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			int num = m_Version;
			if (num > 1)
			{
				if (num == 2)
				{
					SoftShadowQuality softShadowQuality = m_SoftShadowQuality;
					m_SoftShadowQuality = (SoftShadowQuality)((int)((softShadowQuality + 1 >= SoftShadowQuality.High) ? SoftShadowQuality.High : (softShadowQuality + 1)) & ~((int)(((softShadowQuality + 1 < SoftShadowQuality.High && (uint)(softShadowQuality + 1) >> 31 != 0) ? 1u : 0u) << 31) >> 31));
					m_Version = 3;
				}
			}
			else
			{
				LightLayerEnum lightLayerEnum = m_LightLayerMask;
				LightLayerEnum lightLayerEnum2 = m_ShadowLayerMask;
				m_Version = 2;
				m_RenderingLayers = (uint)lightLayerEnum;
				m_ShadowRenderingLayers = (uint)lightLayerEnum2;
				SoftShadowQuality softShadowQuality = m_SoftShadowQuality;
				m_SoftShadowQuality = (SoftShadowQuality)((int)((softShadowQuality + 1 >= SoftShadowQuality.High) ? SoftShadowQuality.High : (softShadowQuality + 1)) & ~((int)(((softShadowQuality + 1 < SoftShadowQuality.High && (uint)(softShadowQuality + 1) >> 31 != 0) ? 1u : 0u) << 31) >> 31));
				m_Version = 3;
			}
		}

		public UniversalAdditionalLightData()
		{
			int additionalLightsShadowDefaultResolutionTier = AdditionalLightsShadowDefaultResolutionTier;
			m_LightLayerMask = LightLayerEnum.LightLayerDefault;
			m_RenderingLayers = 1u;
			m_ShadowLayerMask = LightLayerEnum.LightLayerDefault;
			m_ShadowRenderingLayers = 1u;
			m_AdditionalLightsShadowResolutionTier = additionalLightsShadowDefaultResolutionTier;
			m_LightCookieSize = global::UnityEngine.Vector2.one;
			m_LightCookieOffset = global::UnityEngine.Vector2.zero;
		}
	}
}
