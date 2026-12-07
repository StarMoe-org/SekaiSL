using System;

namespace UnityEngine.Rendering.Universal
{
	internal class UniversalRenderPipelineGlobalSettings : global::UnityEngine.Rendering.RenderPipelineGlobalSettings, global::UnityEngine.ISerializationCallbackReceiver, global::UnityEngine.Rendering.IShaderVariantSettings
	{
		[global::UnityEngine.SerializeField]
		private int k_AssetVersion = 3;

		private static UniversalRenderPipelineGlobalSettings cachedInstance = null;

		public static readonly string defaultAssetName = "UniversalRenderPipelineGlobalSettings";

		[global::UnityEngine.SerializeField]
		private string[] m_RenderingLayerNames = new string[1] { "Default" };

		[global::System.NonSerializedAttribute]
		private string[] m_PrefixedRenderingLayerNames;

		[global::UnityEngine.SerializeField]
		private uint m_ValidRenderingLayers;

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName0;

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName1;

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName2;

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName3;

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName4;

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName5;

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string lightLayerName6;

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerNames instead.", false)]
		public string lightLayerName7;

		[global::UnityEngine.SerializeField]
		private bool m_StripDebugVariants = true;

		[global::UnityEngine.SerializeField]
		private bool m_StripUnusedPostProcessingVariants;

		[global::UnityEngine.SerializeField]
		private bool m_StripUnusedVariants = true;

		[global::UnityEngine.SerializeField]
		private bool m_StripUnusedLODCrossFadeVariants = true;

		[global::UnityEngine.SerializeField]
		private bool m_StripScreenCoordOverrideVariants = true;

		[global::System.ObsoleteAttribute("Please use stripRuntimeDebugShaders instead.", false)]
		public bool supportRuntimeDebugDisplay;

		[global::UnityEngine.SerializeField]
		internal UnityEngine.Rendering.ShaderVariantLogLevel m_ShaderVariantLogLevel;

		[global::UnityEngine.SerializeField]
		internal bool m_ExportShaderVariants = true;

		public static UniversalRenderPipelineGlobalSettings instance
		{
			get
			{
				if (cachedInstance == null)
				{
					global::UnityEngine.Rendering.RenderPipelineGlobalSettings settingsForRenderPipeline = global::UnityEngine.Rendering.GraphicsSettings.GetSettingsForRenderPipeline<UniversalRenderPipeline>();
					if (settingsForRenderPipeline is null)
					{
						cachedInstance = null;
					}
					else
					{
						cachedInstance = settingsForRenderPipeline as UniversalRenderPipelineGlobalSettings;
						if (settingsForRenderPipeline is UniversalRenderPipelineGlobalSettings)
						{
							UniversalRenderPipelineGlobalSettings universalRenderPipelineGlobalSettings = settingsForRenderPipeline as UniversalRenderPipelineGlobalSettings;
						}
					}
				}
				return cachedInstance;
			}
		}

		private string[] renderingLayerNames
		{
			get
			{
				string[] array = m_RenderingLayerNames;
				if (array == null)
				{
					UpdateRenderingLayerNames();
					array = m_RenderingLayerNames;
				}
				return array;
			}
		}

		private string[] prefixedRenderingLayerNames
		{
			get
			{
				string[] array = m_PrefixedRenderingLayerNames;
				if (array == null)
				{
					UpdateRenderingLayerNames();
					array = m_PrefixedRenderingLayerNames;
				}
				return array;
			}
		}

		public string[] renderingLayerMaskNames
		{
			get
			{
				string[] array = m_RenderingLayerNames;
				if (array == null)
				{
					UpdateRenderingLayerNames();
					array = m_RenderingLayerNames;
				}
				return array;
			}
		}

		public string[] prefixedRenderingLayerMaskNames
		{
			get
			{
				string[] array = m_PrefixedRenderingLayerNames;
				if (array == null)
				{
					UpdateRenderingLayerNames();
					array = m_PrefixedRenderingLayerNames;
				}
				return array;
			}
		}

		public uint validRenderingLayers
		{
			get
			{
				if (m_PrefixedRenderingLayerNames == null)
				{
					UpdateRenderingLayerNames();
				}
				return m_ValidRenderingLayers;
			}
		}

		[global::System.ObsoleteAttribute("This is obsolete, please use prefixedRenderingLayerMaskNames instead.", false)]
		public string[] prefixedLightLayerNames => new string[0];

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string[] lightLayerNames => new string[0];

		public bool stripDebugVariants
		{
			get
			{
				return m_StripDebugVariants;
			}
			set
			{
				m_StripDebugVariants = value;
			}
		}

		public bool stripUnusedPostProcessingVariants
		{
			get
			{
				return m_StripUnusedPostProcessingVariants;
			}
			set
			{
				m_StripUnusedPostProcessingVariants = value;
			}
		}

		public bool stripUnusedVariants
		{
			get
			{
				return m_StripUnusedVariants;
			}
			set
			{
				m_StripUnusedVariants = value;
			}
		}

		[global::System.ObsoleteAttribute("No longer used as Shader Prefiltering automatically strips out unused LOD Crossfade variants. Please use the LOD Crossfade setting in the URP Asset to disable the feature if not used.", false)]
		public bool stripUnusedLODCrossFadeVariants
		{
			get
			{
				return m_StripUnusedLODCrossFadeVariants;
			}
			set
			{
				m_StripUnusedLODCrossFadeVariants = value;
			}
		}

		public bool stripScreenCoordOverrideVariants
		{
			get
			{
				return m_StripScreenCoordOverrideVariants;
			}
			set
			{
				m_StripScreenCoordOverrideVariants = value;
			}
		}

		public UnityEngine.Rendering.ShaderVariantLogLevel shaderVariantLogLevel
		{
			get
			{
				return m_ShaderVariantLogLevel;
			}
			set
			{
				m_ShaderVariantLogLevel = value;
			}
		}

		public bool exportShaderVariants
		{
			get
			{
				return m_ExportShaderVariants;
			}
			set
			{
				m_ExportShaderVariants = true;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		internal static void UpdateGraphicsSettings(UniversalRenderPipelineGlobalSettings newSettings)
		{
			if (!(newSettings == cachedInstance))
			{
				if (newSettings != null)
				{
					global::UnityEngine.Rendering.GraphicsSettings.RegisterRenderPipelineSettings<UniversalRenderPipeline>(newSettings);
				}
				else
				{
					global::UnityEngine.Rendering.GraphicsSettings.UnregisterRenderPipelineSettings<UniversalRenderPipeline>();
				}
				cachedInstance = newSettings;
			}
		}

		private void Reset()
		{
			UpdateRenderingLayerNames();
		}

		internal void UpdateRenderingLayerNames()
		{
			string[] array = m_PrefixedRenderingLayerNames;
			if (array == null)
			{
				m_PrefixedRenderingLayerNames = new string[32];
				array = m_PrefixedRenderingLayerNames;
			}
			long num = 0L;
			int num2 = 0;
			while (num < array.Length)
			{
				string[] array2 = m_RenderingLayerNames;
				uint num3 = m_ValidRenderingLayers;
				int num4 = array2.Length;
				m_ValidRenderingLayers = ((num >= num4) ? (num3 & (uint)(~(1 << num2))) : (num3 | (uint)(1 << num2)));
				array[(nint)num] = ((num >= num4) ? $"Unused Layer {num2}" : array2[(nint)num]);
				array = m_PrefixedRenderingLayerNames;
				num++;
				num2++;
			}
			DecalProjector.UpdateAllDecalProperties();
		}

		internal void ResetRenderingLayerNames()
		{
			m_RenderingLayerNames = new string[1] { "Default" };
		}
	}
}
