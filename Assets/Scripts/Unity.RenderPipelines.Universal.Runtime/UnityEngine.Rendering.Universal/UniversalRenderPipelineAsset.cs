using System;
using System.ComponentModel;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.ExcludeFromPresetAttribute]
	public class UniversalRenderPipelineAsset : global::UnityEngine.Rendering.RenderPipelineAsset, global::UnityEngine.ISerializationCallbackReceiver
	{
		[global::System.SerializableAttribute]
		[global::UnityEngine.Rendering.ReloadGroupAttribute]
		public sealed class TextureResources
		{
			[global::UnityEngine.Rendering.ReloadAttribute("Textures/BlueNoise64/L/LDR_LLL1_0.png", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Texture2D blueNoise64LTex;

			[global::UnityEngine.Rendering.ReloadAttribute("Textures/BayerMatrix.png", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Texture2D bayerMatrixTex;

			public bool NeedsReload()
			{
				if (blueNoise64LTex == null)
				{
					return true;
				}
				return bayerMatrixTex == null;
			}
		}

		private global::UnityEngine.Shader m_DefaultShader;

		private ScriptableRenderer[] m_Renderers = new ScriptableRenderer[1];

		[global::UnityEngine.SerializeField]
		private int k_AssetVersion = 11;

		[global::UnityEngine.SerializeField]
		private int k_AssetPreviousVersion = 11;

		[global::UnityEngine.SerializeField]
		private RendererType m_RendererType = RendererType.UniversalRenderer;

		[global::UnityEngine.SerializeField]
		[global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Never)]
		[global::System.ObsoleteAttribute("Use m_RendererDataList instead.")]
		internal ScriptableRendererData m_RendererData;

		[global::UnityEngine.SerializeField]
		internal ScriptableRendererData[] m_RendererDataList = new ScriptableRendererData[1];

		[global::UnityEngine.SerializeField]
		internal int m_DefaultRendererIndex;

		[global::UnityEngine.SerializeField]
		private bool m_RequireDepthTexture;

		[global::UnityEngine.SerializeField]
		private bool m_RequireOpaqueTexture;

		[global::UnityEngine.SerializeField]
		private Downsampling m_OpaqueDownsampling = Downsampling._2xBilinear;

		[global::UnityEngine.SerializeField]
		private bool m_SupportsTerrainHoles = true;

		[global::UnityEngine.SerializeField]
		private bool m_SupportsHDR = true;

		[global::UnityEngine.SerializeField]
		private HDRColorBufferPrecision m_HDRColorBufferPrecision;

		[global::UnityEngine.SerializeField]
		private MsaaQuality m_MSAA = MsaaQuality.Disabled;

		[global::UnityEngine.SerializeField]
		private float m_RenderScale = 1f;

		[global::UnityEngine.SerializeField]
		private UpscalingFilterSelection m_UpscalingFilter;

		[global::UnityEngine.SerializeField]
		private bool m_FsrOverrideSharpness;

		[global::UnityEngine.SerializeField]
		private float m_FsrSharpness = 0.92f;

		[global::UnityEngine.SerializeField]
		private bool m_EnableLODCrossFade = true;

		[global::UnityEngine.SerializeField]
		private LODCrossFadeDitheringType m_LODCrossFadeDitheringType = LODCrossFadeDitheringType.BlueNoise;

		[global::UnityEngine.SerializeField]
		private ShEvalMode m_ShEvalMode;

		[global::UnityEngine.SerializeField]
		private LightRenderingMode m_MainLightRenderingMode = LightRenderingMode.PerPixel;

		[global::UnityEngine.SerializeField]
		private bool m_MainLightShadowsSupported = true;

		[global::UnityEngine.SerializeField]
		private ShadowResolution m_MainLightShadowmapResolution = ShadowResolution._2048;

		[global::UnityEngine.SerializeField]
		private LightRenderingMode m_AdditionalLightsRenderingMode = LightRenderingMode.PerPixel;

		[global::UnityEngine.SerializeField]
		private int m_AdditionalLightsPerObjectLimit = 4;

		[global::UnityEngine.SerializeField]
		private bool m_AdditionalLightShadowsSupported;

		[global::UnityEngine.SerializeField]
		private ShadowResolution m_AdditionalLightsShadowmapResolution = ShadowResolution._2048;

		[global::UnityEngine.SerializeField]
		private int m_AdditionalLightsShadowResolutionTierLow;

		[global::UnityEngine.SerializeField]
		private int m_AdditionalLightsShadowResolutionTierMedium;

		[global::UnityEngine.SerializeField]
		private int m_AdditionalLightsShadowResolutionTierHigh;

		[global::UnityEngine.SerializeField]
		private bool m_ReflectionProbeBlending;

		[global::UnityEngine.SerializeField]
		private bool m_ReflectionProbeBoxProjection;

		[global::UnityEngine.SerializeField]
		private float m_ShadowDistance;

		[global::UnityEngine.SerializeField]
		private int m_ShadowCascadeCount;

		[global::UnityEngine.SerializeField]
		private float m_Cascade2Split;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 m_Cascade3Split;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_Cascade4Split;

		[global::UnityEngine.SerializeField]
		private float m_CascadeBorder;

		[global::UnityEngine.SerializeField]
		private float m_ShadowDepthBias;

		[global::UnityEngine.SerializeField]
		private float m_ShadowNormalBias;

		[global::UnityEngine.SerializeField]
		private bool m_SoftShadowsSupported;

		[global::UnityEngine.SerializeField]
		private bool m_ConservativeEnclosingSphere;

		[global::UnityEngine.SerializeField]
		private int m_NumIterationsEnclosingSphere;

		[global::UnityEngine.SerializeField]
		private SoftShadowQuality m_SoftShadowQuality;

		[global::UnityEngine.SerializeField]
		private LightCookieResolution m_AdditionalLightsCookieResolution;

		[global::UnityEngine.SerializeField]
		private LightCookieFormat m_AdditionalLightsCookieFormat;

		[global::UnityEngine.SerializeField]
		private bool m_UseSRPBatcher;

		[global::UnityEngine.SerializeField]
		private bool m_SupportsDynamicBatching;

		[global::UnityEngine.SerializeField]
		private bool m_MixedLightingSupported;

		[global::UnityEngine.SerializeField]
		private bool m_SupportsLightCookies;

		[global::UnityEngine.SerializeField]
		private bool m_SupportsLightLayers;

		[global::System.ObsoleteAttribute]
		[global::UnityEngine.SerializeField]
		private PipelineDebugLevel m_DebugLevel;

		[global::UnityEngine.SerializeField]
		private StoreActionsOptimization m_StoreActionsOptimization;

		[global::UnityEngine.SerializeField]
		private bool m_EnableRenderGraph;

		[global::UnityEngine.SerializeField]
		private bool m_UseAdaptivePerformance;

		[global::UnityEngine.SerializeField]
		private ColorGradingMode m_ColorGradingMode;

		[global::UnityEngine.SerializeField]
		private int m_ColorGradingLutSize;

		[global::UnityEngine.SerializeField]
		private bool m_UseFastSRGBLinearConversion;

		[global::UnityEngine.SerializeField]
		private bool m_SupportDataDrivenLensFlare;

		[global::UnityEngine.SerializeField]
		private ShadowQuality m_ShadowType;

		[global::UnityEngine.SerializeField]
		private bool m_LocalShadowsSupported;

		[global::UnityEngine.SerializeField]
		private ShadowResolution m_LocalShadowsAtlasResolution;

		[global::UnityEngine.SerializeField]
		private int m_MaxPixelLights;

		[global::UnityEngine.SerializeField]
		private ShadowResolution m_ShadowAtlasResolution;

		[global::UnityEngine.SerializeField]
		private VolumeFrameworkUpdateMode m_VolumeFrameworkUpdateMode;

		[global::UnityEngine.SerializeField]
		private TextureResources m_Textures;

		public const int k_MinLutSize = 16;

		public const int k_MaxLutSize = 65;

		internal const int k_ShadowCascadeMinCount = 1;

		internal const int k_ShadowCascadeMaxCount = 4;

		public static readonly int AdditionalLightsDefaultShadowResolutionTierLow = 256;

		public static readonly int AdditionalLightsDefaultShadowResolutionTierMedium = 512;

		public static readonly int AdditionalLightsDefaultShadowResolutionTierHigh = 1024;

		private static global::UnityEngine.Experimental.Rendering.GraphicsFormat[][] s_LightCookieFormatList = new global::UnityEngine.Experimental.Rendering.GraphicsFormat[5][]
		{
			new global::UnityEngine.Experimental.Rendering.GraphicsFormat[1] { global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm },
			new global::UnityEngine.Experimental.Rendering.GraphicsFormat[1] { global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_UNorm },
			new global::UnityEngine.Experimental.Rendering.GraphicsFormat[4]
			{
				global::UnityEngine.Experimental.Rendering.GraphicsFormat.R5G6B5_UNormPack16,
				global::UnityEngine.Experimental.Rendering.GraphicsFormat.B5G6R5_UNormPack16,
				global::UnityEngine.Experimental.Rendering.GraphicsFormat.R5G5B5A1_UNormPack16,
				global::UnityEngine.Experimental.Rendering.GraphicsFormat.B5G5R5A1_UNormPack16
			},
			new global::UnityEngine.Experimental.Rendering.GraphicsFormat[3]
			{
				global::UnityEngine.Experimental.Rendering.GraphicsFormat.A2B10G10R10_UNormPack32,
				global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB,
				global::UnityEngine.Experimental.Rendering.GraphicsFormat.B8G8R8A8_SRGB
			},
			new global::UnityEngine.Experimental.Rendering.GraphicsFormat[1] { global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32 }
		};

		[global::UnityEngine.SerializeField]
		private int m_ShaderVariantLogLevel;

		[global::UnityEngine.SerializeField]
		[global::System.ObsoleteAttribute("This is obsolete, please use shadowCascadeCount instead.", false)]
		private ShadowCascadesOption m_ShadowCascades;

		public ShadowResolution MainLightShadowmapResolution
		{
			get
			{
				return m_MainLightShadowmapResolution;
			}
			set
			{
				m_MainLightShadowmapResolution = value;
			}
		}

		public ScriptableRenderer scriptableRenderer
		{
			get
			{
				ScriptableRendererData[] rendererDataList = m_RendererDataList;
				bool flag;
				int num;
				if (rendererDataList == null)
				{
					flag = false;
					num = 0;
				}
				else
				{
					int value = rendererDataList.Length;
					int? num2 = null;
					num2 = value;
					bool hasValue = num2.HasValue;
					num = num2.GetValueOrDefault();
					flag = hasValue;
				}
				if (flag)
				{
					int defaultRendererIndex = m_DefaultRendererIndex;
					if (defaultRendererIndex < num && m_RendererDataList[defaultRendererIndex] == null)
					{
						global::UnityEngine.Debug.LogError("Default renderer is missing from the current Pipeline Asset.", this);
						return null;
					}
				}
				ScriptableRendererData scriptableRendererData = this.scriptableRendererData;
				int defaultRendererIndex2 = m_DefaultRendererIndex;
				bool isInvalidated = scriptableRendererData.isInvalidated;
				ScriptableRenderer[] renderers = m_Renderers;
				long num3;
				if (!isInvalidated && renderers[defaultRendererIndex2] != null)
				{
					num3 = (uint)defaultRendererIndex2;
				}
				else
				{
					if ((uint)defaultRendererIndex2 >= (uint)renderers.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					DestroyRenderer(ref renderers[defaultRendererIndex2]);
					ScriptableRenderer[] renderers2 = m_Renderers;
					int defaultRendererIndex3 = m_DefaultRendererIndex;
					ScriptableRenderer scriptableRenderer = this.scriptableRendererData.InternalCreateRenderer();
					if (renderers2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (scriptableRenderer != null)
					{
						object obj = scriptableRenderer;
						if (((!renderers2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						renderers2[defaultRendererIndex3] = scriptableRenderer;
						renderers = m_Renderers;
						num3 = (uint)m_DefaultRendererIndex;
					}
					else
					{
						renderers2[defaultRendererIndex3] = scriptableRenderer;
						renderers = m_Renderers;
						num3 = (uint)m_DefaultRendererIndex;
					}
				}
				return renderers[(nint)num3];
			}
		}

		internal ScriptableRendererData scriptableRendererData
		{
			get
			{
				if (m_RendererDataList[m_DefaultRendererIndex] == null)
				{
					global::UnityEngine.Rendering.RenderPipeline renderPipeline = CreatePipeline();
				}
				return m_RendererDataList[m_DefaultRendererIndex];
			}
		}

		internal global::UnityEngine.Experimental.Rendering.GraphicsFormat additionalLightsCookieFormat
		{
			get
			{
				global::UnityEngine.Experimental.Rendering.GraphicsFormat[] array = s_LightCookieFormatList[(int)m_AdditionalLightsCookieFormat];
				global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat;
				if (array.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						graphicsFormat = array[(nint)num];
						if (global::UnityEngine.SystemInfo.IsFormatSupported(graphicsFormat, global::UnityEngine.Experimental.Rendering.FormatUsage.Render))
						{
							break;
						}
						if (num + 1L < array.Length)
						{
							num++;
							continue;
						}
						graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
						break;
					}
				}
				else
				{
					graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
				}
				if (global::UnityEngine.QualitySettings.activeColorSpace != global::UnityEngine.ColorSpace.Gamma)
				{
					if (graphicsFormat == global::UnityEngine.Experimental.Rendering.GraphicsFormat.None)
					{
						goto IL_0175;
					}
				}
				else
				{
					graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetLinearFormat(graphicsFormat);
					if (graphicsFormat == global::UnityEngine.Experimental.Rendering.GraphicsFormat.None)
					{
						goto IL_0175;
					}
				}
				return graphicsFormat;
				IL_0175:
				global::UnityEngine.Debug.LogWarning($"Additional Lights Cookie Format ({m_AdditionalLightsCookieFormat.ToString()}) is not supported by the platform. Falling back to {(global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetBlockSize(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm) & 0x1FFFFFFF) << 3}-bit format ({(global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetFormatString(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm))})");
				graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
				return graphicsFormat;
			}
		}

		internal global::UnityEngine.Vector2Int additionalLightsCookieResolution
		{
			get
			{
				LightCookieResolution lightCookieResolution = m_AdditionalLightsCookieResolution;
				return new global::UnityEngine.Vector2Int((int)lightCookieResolution, (int)lightCookieResolution);
			}
		}

		internal int[] rendererIndexList
		{
			get
			{
				int[] array = new int[m_RendererDataList.Length + 1];
				int num = array.Length;
				if ((long)((ulong)(uint)num << 32) >= 1L)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						array[(nint)num2] = num3 + -1;
						if (num == num2 + 1L)
						{
							break;
						}
						num2++;
						num3++;
					}
					return array;
				}
				return array;
			}
		}

		public bool supportsCameraDepthTexture
		{
			get
			{
				return m_RequireDepthTexture;
			}
			set
			{
				m_RequireDepthTexture = value;
			}
		}

		public bool supportsCameraOpaqueTexture
		{
			get
			{
				return m_RequireOpaqueTexture;
			}
			set
			{
				m_RequireOpaqueTexture = value;
			}
		}

		public Downsampling opaqueDownsampling => m_OpaqueDownsampling;

		public bool supportsTerrainHoles => m_SupportsTerrainHoles;

		public StoreActionsOptimization storeActionsOptimization
		{
			get
			{
				return m_StoreActionsOptimization;
			}
			set
			{
				m_StoreActionsOptimization = value;
			}
		}

		public bool supportsHDR
		{
			get
			{
				return m_SupportsHDR;
			}
			set
			{
				m_SupportsHDR = value;
			}
		}

		public HDRColorBufferPrecision hdrColorBufferPrecision
		{
			get
			{
				return m_HDRColorBufferPrecision;
			}
			set
			{
				m_HDRColorBufferPrecision = value;
			}
		}

		public int msaaSampleCount
		{
			get
			{
				return (int)m_MSAA;
			}
			set
			{
				m_MSAA = (MsaaQuality)value;
			}
		}

		public float renderScale
		{
			get
			{
				return m_RenderScale;
			}
			set
			{
				m_RenderScale = ValidateRenderScale(value);
			}
		}

		public bool enableLODCrossFade => m_EnableLODCrossFade;

		public LODCrossFadeDitheringType lodCrossFadeDitheringType => m_LODCrossFadeDitheringType;

		public UpscalingFilterSelection upscalingFilter
		{
			get
			{
				return m_UpscalingFilter;
			}
			set
			{
				m_UpscalingFilter = value;
			}
		}

		public bool fsrOverrideSharpness
		{
			get
			{
				return m_FsrOverrideSharpness;
			}
			set
			{
				m_FsrOverrideSharpness = value;
			}
		}

		public float fsrSharpness
		{
			get
			{
				return m_FsrSharpness;
			}
			set
			{
				m_FsrSharpness = value;
			}
		}

		public ShEvalMode shEvalMode
		{
			get
			{
				return m_ShEvalMode;
			}
			internal set
			{
				m_ShEvalMode = value;
			}
		}

		public LightRenderingMode mainLightRenderingMode
		{
			get
			{
				return m_MainLightRenderingMode;
			}
			internal set
			{
				m_MainLightRenderingMode = value;
			}
		}

		public bool supportsMainLightShadows
		{
			get
			{
				return m_MainLightShadowsSupported;
			}
			internal set
			{
				m_MainLightShadowsSupported = value;
			}
		}

		public int mainLightShadowmapResolution
		{
			get
			{
				return (int)m_MainLightShadowmapResolution;
			}
			internal set
			{
				m_MainLightShadowmapResolution = (ShadowResolution)value;
			}
		}

		public LightRenderingMode additionalLightsRenderingMode
		{
			get
			{
				return m_AdditionalLightsRenderingMode;
			}
			internal set
			{
				m_AdditionalLightsRenderingMode = value;
			}
		}

		public int maxAdditionalLightsCount
		{
			get
			{
				return m_AdditionalLightsPerObjectLimit;
			}
			set
			{
				m_AdditionalLightsPerObjectLimit = ValidatePerObjectLights(value);
			}
		}

		public bool supportsAdditionalLightShadows
		{
			get
			{
				return m_AdditionalLightShadowsSupported;
			}
			internal set
			{
				m_AdditionalLightShadowsSupported = value;
			}
		}

		public int additionalLightsShadowmapResolution
		{
			get
			{
				return (int)m_AdditionalLightsShadowmapResolution;
			}
			internal set
			{
				m_AdditionalLightsShadowmapResolution = (ShadowResolution)value;
			}
		}

		public int additionalLightsShadowResolutionTierLow
		{
			get
			{
				return m_AdditionalLightsShadowResolutionTierLow;
			}
			internal set
			{
				m_AdditionalLightsShadowResolutionTierLow = value;
			}
		}

		public int additionalLightsShadowResolutionTierMedium
		{
			get
			{
				return m_AdditionalLightsShadowResolutionTierMedium;
			}
			internal set
			{
				m_AdditionalLightsShadowResolutionTierMedium = value;
			}
		}

		public int additionalLightsShadowResolutionTierHigh
		{
			get
			{
				return m_AdditionalLightsShadowResolutionTierHigh;
			}
			internal set
			{
				m_AdditionalLightsShadowResolutionTierHigh = value;
			}
		}

		public bool reflectionProbeBlending
		{
			get
			{
				return m_ReflectionProbeBlending;
			}
			internal set
			{
				m_ReflectionProbeBlending = value;
			}
		}

		public bool reflectionProbeBoxProjection
		{
			get
			{
				return m_ReflectionProbeBoxProjection;
			}
			internal set
			{
				m_ReflectionProbeBoxProjection = value;
			}
		}

		public float shadowDistance
		{
			get
			{
				return m_ShadowDistance;
			}
			set
			{
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				m_ShadowDistance = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value > num)) ? num : value))))));
			}
		}

		public int shadowCascadeCount
		{
			get
			{
				return m_ShadowCascadeCount;
			}
			set
			{
				if ((uint)(value + -1) < 4u)
				{
					m_ShadowCascadeCount = value;
					return;
				}
				throw new global::System.ArgumentException($"Value ({value}) needs to be between {1} and {4}.");
			}
		}

		public float cascade2Split
		{
			get
			{
				return m_Cascade2Split;
			}
			internal set
			{
				m_Cascade2Split = value;
			}
		}

		public global::UnityEngine.Vector2 cascade3Split
		{
			get
			{
				return m_Cascade3Split;
			}
			internal set
			{
				m_Cascade3Split = value;
			}
		}

		public global::UnityEngine.Vector3 cascade4Split
		{
			get
			{
				return m_Cascade4Split;
			}
			internal set
			{
				m_Cascade4Split = value;
			}
		}

		public float cascadeBorder
		{
			get
			{
				return m_CascadeBorder;
			}
			set
			{
				m_CascadeBorder = value;
			}
		}

		public float shadowDepthBias
		{
			get
			{
				return m_ShadowDepthBias;
			}
			set
			{
				m_ShadowDepthBias = ValidateShadowBias(value);
			}
		}

		public float shadowNormalBias
		{
			get
			{
				return m_ShadowNormalBias;
			}
			set
			{
				m_ShadowNormalBias = ValidateShadowBias(value);
			}
		}

		public bool supportsSoftShadows
		{
			get
			{
				return m_SoftShadowsSupported;
			}
			internal set
			{
				m_SoftShadowsSupported = value;
			}
		}

		internal SoftShadowQuality softShadowQuality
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

		public bool supportsDynamicBatching
		{
			get
			{
				return m_SupportsDynamicBatching;
			}
			set
			{
				m_SupportsDynamicBatching = value;
			}
		}

		public bool supportsMixedLighting => m_MixedLightingSupported;

		public bool supportsLightCookies => m_SupportsLightCookies;

		[global::System.ObsoleteAttribute("This is obsolete, UnityEngine.Rendering.ShaderVariantLogLevel instead.", false)]
		public bool supportsLightLayers => m_SupportsLightLayers;

		public bool useRenderingLayers => m_SupportsLightLayers;

		public VolumeFrameworkUpdateMode volumeFrameworkUpdateMode => m_VolumeFrameworkUpdateMode;

		[global::System.ObsoleteAttribute("PipelineDebugLevel is deprecated and replaced to use the profiler. Calling debugLevel is not necessary.", false)]
		public PipelineDebugLevel debugLevel => PipelineDebugLevel.Disabled;

		public bool useSRPBatcher
		{
			get
			{
				return m_UseSRPBatcher;
			}
			set
			{
				m_UseSRPBatcher = value;
			}
		}

		internal bool enableRenderGraph
		{
			get
			{
				return m_EnableRenderGraph;
			}
			set
			{
				m_EnableRenderGraph = value;
			}
		}

		public ColorGradingMode colorGradingMode
		{
			get
			{
				return m_ColorGradingMode;
			}
			set
			{
				m_ColorGradingMode = value;
			}
		}

		public int colorGradingLutSize
		{
			get
			{
				return m_ColorGradingLutSize;
			}
			set
			{
				m_ColorGradingLutSize = ((((value >= 65) ? 65 : value) <= 16) ? 16 : ((value >= 65) ? 65 : value));
			}
		}

		public bool useFastSRGBLinearConversion => m_UseFastSRGBLinearConversion;

		public bool supportDataDrivenLensFlare => m_SupportDataDrivenLensFlare;

		public bool useAdaptivePerformance
		{
			get
			{
				return m_UseAdaptivePerformance;
			}
			set
			{
				m_UseAdaptivePerformance = value;
			}
		}

		public bool conservativeEnclosingSphere
		{
			get
			{
				return m_ConservativeEnclosingSphere;
			}
			set
			{
				m_ConservativeEnclosingSphere = value;
			}
		}

		public int numIterationsEnclosingSphere
		{
			get
			{
				return m_NumIterationsEnclosingSphere;
			}
			set
			{
				m_NumIterationsEnclosingSphere = value;
			}
		}

		public override global::UnityEngine.Material defaultMaterial => null;

		public override global::UnityEngine.Material defaultParticleMaterial => null;

		public override global::UnityEngine.Material defaultLineMaterial => null;

		public override global::UnityEngine.Material defaultTerrainMaterial => null;

		public override global::UnityEngine.Material defaultUIMaterial => null;

		public override global::UnityEngine.Material defaultUIOverdrawMaterial => null;

		public override global::UnityEngine.Material defaultUIETC1SupportedMaterial => null;

		public override global::UnityEngine.Material default2DMaterial => null;

		public override global::UnityEngine.Material default2DMaskMaterial => null;

		public global::UnityEngine.Material decalMaterial => null;

		public override global::UnityEngine.Shader defaultShader
		{
			get
			{
				if (m_DefaultShader == null)
				{
					m_DefaultShader = global::UnityEngine.Shader.Find(ShaderUtils.GetShaderPath(ShaderPathID.Lit));
				}
				return m_DefaultShader;
			}
		}

		public override string[] renderingLayerMaskNames => UniversalRenderPipelineGlobalSettings.instance.renderingLayerMaskNames;

		public override string[] prefixedRenderingLayerMaskNames => UniversalRenderPipelineGlobalSettings.instance.prefixedRenderingLayerMaskNames;

		[global::System.ObsoleteAttribute("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string[] lightLayerMaskNames => new string[0];

		public TextureResources textures
		{
			get
			{
				TextureResources textureResources = m_Textures;
				if (textureResources == null)
				{
					m_Textures = new TextureResources();
					textureResources = m_Textures;
				}
				return textureResources;
			}
		}

		[global::System.ObsoleteAttribute("Use UniversalRenderPipelineGlobalSettings.instance.shaderVariantLogLevel", false)]
		public ShaderVariantLogLevel shaderVariantLogLevel
		{
			get
			{
				return (ShaderVariantLogLevel)UniversalRenderPipelineGlobalSettings.instance.m_ShaderVariantLogLevel;
			}
			set
			{
				UniversalRenderPipelineGlobalSettings.instance.m_ShaderVariantLogLevel = (UnityEngine.Rendering.ShaderVariantLogLevel)value;
			}
		}

		[global::System.ObsoleteAttribute("This is obsolete, please use shadowCascadeCount instead.", false)]
		public ShadowCascadesOption shadowCascadeOption
		{
			get
			{
				return m_ShadowCascadeCount switch
				{
					1 => ShadowCascadesOption.NoCascades, 
					2 => ShadowCascadesOption.TwoCascades, 
					4 => ShadowCascadesOption.FourCascades, 
					_ => throw new global::System.InvalidOperationException("Cascade count is not compatible with obsolete API, please use shadowCascadeCount instead."), 
				};
			}
			set
			{
				if ((uint)value < 3u)
				{
					m_ShadowCascadeCount = value switch
					{
						ShadowCascadesOption.NoCascades => 1, 
						ShadowCascadesOption.TwoCascades => 2, 
						_ => 4, 
					};
					return;
				}
				throw new global::System.InvalidOperationException("Cascade count is not compatible with obsolete API, please use shadowCascadeCount instead.");
			}
		}

		public void DestroySekaiRenderers()
		{
			DestroyRenderers();
		}

		public ScriptableRendererData LoadBuiltinRendererData(RendererType type = RendererType.UniversalRenderer)
		{
			m_RendererDataList[0] = null;
			return m_RendererDataList[0];
		}

		protected override global::UnityEngine.Rendering.RenderPipeline CreatePipeline()
		{
			ScriptableRendererData[] rendererDataList = m_RendererDataList;
			if (rendererDataList == null)
			{
				m_RendererDataList = new ScriptableRendererData[1];
				rendererDataList = m_RendererDataList;
			}
			UniversalRenderPipeline result;
			if (rendererDataList[m_DefaultRendererIndex] == null)
			{
				int num = k_AssetVersion;
				if (k_AssetPreviousVersion == num)
				{
					if (m_RendererDataList[m_DefaultRendererIndex].GetType().ToString().Contains("Universal.ForwardRendererData"))
					{
						result = null;
					}
					else
					{
						global::UnityEngine.Debug.LogError("Default Renderer is missing, make sure there is a Renderer assigned as the default on the current Universal RP asset:" + UniversalRenderPipeline.asset.name, this);
						result = null;
					}
				}
				else
				{
					result = null;
				}
			}
			else
			{
				DestroyRenderers();
				result = new UniversalRenderPipeline(this);
				CreateRenderers();
				ScriptableRendererData[] rendererDataList2 = m_RendererDataList;
				int num2 = rendererDataList2.Length;
				if (num2 >= 1 && (long)(uint)num2 != 0L)
				{
					long num3 = (uint)num2;
					long num4 = 0L;
					while (true)
					{
						if (num3 == 0L)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						ScriptableRendererData scriptableRendererData = rendererDataList2[(nint)num4];
						if (scriptableRendererData is not null && scriptableRendererData is UniversalRendererData)
						{
							UniversalRendererData.ShaderResources shaders = (scriptableRendererData as UniversalRendererData).shaders;
							global::UnityEngine.Rendering.Blitter.Initialize(shaders.coreBlitPS, shaders.coreBlitColorAndDepthPS);
							break;
						}
						if (num3 == 1L)
						{
							break;
						}
						num3 += -1L;
						num4++;
					}
				}
			}
			return result;
		}

		internal void DestroyRenderers()
		{
			ScriptableRenderer[] renderers = m_Renderers;
			if (renderers == null)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int num2 = renderers.Length;
				if (num >= num2)
				{
					return;
				}
				if ((uint)num >= (uint)num2)
				{
					break;
				}
				DestroyRenderer(ref renderers[(nint)num]);
				renderers = m_Renderers;
				num++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void DestroyRenderer(ref ScriptableRenderer renderer)
		{
			ScriptableRenderer scriptableRenderer = renderer;
			if (scriptableRenderer != null)
			{
				scriptableRenderer.Dispose();
				renderer = null;
			}
		}

		protected override void OnValidate()
		{
			DestroyRenderers();
			base.OnValidate();
		}

		protected override void OnDisable()
		{
			DestroyRenderers();
			base.OnDisable();
		}

		private void CreateRenderers()
		{
			ScriptableRenderer[] renderers = m_Renderers;
			ScriptableRendererData[] rendererDataList;
			if (renderers != null)
			{
				long num = 0L;
				int num2 = 0;
				int num3;
				while (true)
				{
					num3 = renderers.Length;
					if (num >= num3)
					{
						break;
					}
					if (renderers[(nint)num] != null)
					{
						global::UnityEngine.Debug.LogError($"Creating renderers but previous instance wasn't properly destroyed: m_Renderers[{num2}]");
						renderers = m_Renderers;
					}
					num++;
					num2++;
				}
				rendererDataList = m_RendererDataList;
				if (num3 == rendererDataList.Length)
				{
					goto IL_0175;
				}
			}
			m_Renderers = new ScriptableRenderer[m_RendererDataList.Length];
			rendererDataList = m_RendererDataList;
			IL_0175:
			long num4 = 4L;
			long num5 = 0L;
			while (true)
			{
				if (num4 + -4L >= rendererDataList.Length)
				{
					return;
				}
				if (rendererDataList[(nint)(num4 + -4L)] != null)
				{
					ScriptableRendererData scriptableRendererData = m_RendererDataList[(nint)(num4 + -4L)];
					ScriptableRenderer[] renderers2 = m_Renderers;
					ScriptableRenderer scriptableRenderer = scriptableRendererData.InternalCreateRenderer();
					if (renderers2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (scriptableRenderer != null)
					{
						object obj = scriptableRenderer;
						if (((!renderers2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					if ((uint)(num4 + -4L) >= (uint)renderers2.Length)
					{
						break;
					}
					renderers2[(nint)num5] = scriptableRenderer;
				}
				rendererDataList = m_RendererDataList;
				num4++;
				num5++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private global::UnityEngine.Material GetMaterial(DefaultMaterialType materialType)
		{
			return null;
		}

		public ScriptableRenderer GetRenderer(int index)
		{
			int num2;
			long num3;
			int num4;
			bool flag2;
			if (index != -1)
			{
				bool flag = (uint)index >> 31 != 0;
				ulong num = (uint)index;
				num2 = index;
				num3 = (long)num;
				num4 = index;
				flag2 = flag;
			}
			else
			{
				num4 = m_DefaultRendererIndex;
				bool flag3 = (uint)num4 >> 31 != 0;
				ulong num5 = (uint)num4;
				num2 = num4;
				num3 = (long)num5;
				flag2 = flag3;
			}
			ScriptableRendererData[] rendererDataList = m_RendererDataList;
			if (rendererDataList == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (flag2 || num4 >= rendererDataList.Length || rendererDataList[(nint)num3] == null)
			{
				global::UnityEngine.Debug.LogWarning("Renderer at index " + num2 + " is missing, falling back to Default Renderer " + m_RendererDataList[m_DefaultRendererIndex].name, this);
				num2 = m_DefaultRendererIndex;
				num3 = (uint)num2;
				num4 = num2;
			}
			ScriptableRenderer[] renderers = m_Renderers;
			ScriptableRendererData[] rendererDataList2;
			if (renderers != null)
			{
				rendererDataList2 = m_RendererDataList;
				if (renderers.Length < rendererDataList2.Length)
				{
					DestroyRenderers();
					CreateRenderers();
					rendererDataList2 = m_RendererDataList;
					num3 = (uint)num2;
					num4 = num2;
				}
			}
			else
			{
				DestroyRenderers();
				CreateRenderers();
				rendererDataList2 = m_RendererDataList;
				num3 = (uint)num2;
				num4 = num2;
			}
			bool isInvalidated = rendererDataList2[(nint)num3].isInvalidated;
			ScriptableRenderer[] renderers2 = m_Renderers;
			if (isInvalidated || renderers2[(nint)num3] == null)
			{
				if ((uint)num4 >= (uint)renderers2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				DestroyRenderer(ref renderers2[(nint)num3]);
				ScriptableRendererData scriptableRendererData = m_RendererDataList[num2];
				ScriptableRenderer[] renderers3 = m_Renderers;
				ScriptableRenderer scriptableRenderer = scriptableRendererData.InternalCreateRenderer();
				if (renderers3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (scriptableRenderer != null)
				{
					object obj = scriptableRenderer;
					if (((!renderers3.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					renderers3[num2] = scriptableRenderer;
					renderers2 = m_Renderers;
					num3 = (uint)num2;
				}
				else
				{
					renderers3[num2] = scriptableRenderer;
					renderers2 = m_Renderers;
					num3 = (uint)num2;
				}
			}
			return renderers2[(nint)num3];
		}

		internal int GetAdditionalLightsShadowResolution(int additionalLightsShadowResolutionTier)
		{
			if (UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierLow < additionalLightsShadowResolutionTier)
			{
				if (UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierMedium != additionalLightsShadowResolutionTier)
				{
					if (UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierHigh > additionalLightsShadowResolutionTier)
					{
						return m_AdditionalLightsShadowResolutionTierMedium;
					}
					return m_AdditionalLightsShadowResolutionTierHigh;
				}
				return m_AdditionalLightsShadowResolutionTierMedium;
			}
			return m_AdditionalLightsShadowResolutionTierLow;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			int num = k_AssetVersion;
			if (num > 2)
			{
				if (num != 3)
				{
					if (num <= 4)
					{
						goto IL_020f;
					}
					if (num == 6)
					{
						m_CascadeBorder = 0.1f;
						k_AssetVersion = 8;
						k_AssetPreviousVersion = 7;
					}
					else
					{
						if (num == 5)
						{
							goto IL_03e6;
						}
						if (num <= 7)
						{
							m_CascadeBorder = 0.1f;
							k_AssetVersion = 8;
							k_AssetPreviousVersion = 7;
						}
						else
						{
							if (num == 9)
							{
								k_AssetVersion = 11;
								k_AssetPreviousVersion = 10;
								return;
							}
							if (num != 8)
							{
								if (num <= 10)
								{
									k_AssetVersion = 11;
									k_AssetPreviousVersion = 10;
								}
								return;
							}
						}
					}
					goto IL_0473;
				}
			}
			else
			{
				m_SoftShadowsSupported = m_ShadowType == ShadowQuality.SoftShadows;
			}
			bool localShadowsSupported = m_LocalShadowsSupported;
			ShadowResolution localShadowsAtlasResolution = m_LocalShadowsAtlasResolution;
			int maxPixelLights = m_MaxPixelLights;
			ShadowResolution shadowAtlasResolution = m_ShadowAtlasResolution;
			m_AdditionalLightShadowsSupported = localShadowsSupported;
			m_AdditionalLightsShadowmapResolution = localShadowsAtlasResolution;
			m_AdditionalLightsPerObjectLimit = maxPixelLights;
			m_MainLightShadowmapResolution = shadowAtlasResolution;
			k_AssetVersion = 4;
			k_AssetPreviousVersion = 3;
			goto IL_020f;
			IL_0473:
			if (m_AdditionalLightsShadowResolutionTierHigh != AdditionalLightsDefaultShadowResolutionTierHigh)
			{
				k_AssetVersion = 11;
				k_AssetPreviousVersion = 10;
				return;
			}
			if (m_AdditionalLightsShadowResolutionTierMedium != AdditionalLightsDefaultShadowResolutionTierMedium)
			{
				k_AssetVersion = 11;
				k_AssetPreviousVersion = 10;
				return;
			}
			if (m_AdditionalLightsShadowResolutionTierLow != AdditionalLightsDefaultShadowResolutionTierLow)
			{
				k_AssetVersion = 11;
				k_AssetPreviousVersion = 10;
				return;
			}
			ShadowResolution shadowResolution = (ShadowResolution)(m_AdditionalLightsShadowResolutionTierHigh = (int)m_AdditionalLightsShadowmapResolution);
			int additionalLightsShadowMinimumResolution = UniversalAdditionalLightData.AdditionalLightsShadowMinimumResolution;
			m_AdditionalLightsShadowResolutionTierLow = (((int)((uint)(((((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1 <= additionalLightsShadowMinimumResolution) ? additionalLightsShadowMinimumResolution : ((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1)) < 0) ? ((((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1 <= additionalLightsShadowMinimumResolution) ? additionalLightsShadowMinimumResolution : ((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1)) + 1) : (((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1 <= additionalLightsShadowMinimumResolution) ? additionalLightsShadowMinimumResolution : ((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1))) >> 1 << 1) >> 1 <= additionalLightsShadowMinimumResolution) ? additionalLightsShadowMinimumResolution : ((int)((uint)(((((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1 <= additionalLightsShadowMinimumResolution) ? additionalLightsShadowMinimumResolution : ((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1)) < 0) ? ((((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1 <= additionalLightsShadowMinimumResolution) ? additionalLightsShadowMinimumResolution : ((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1)) + 1) : (((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1 <= additionalLightsShadowMinimumResolution) ? additionalLightsShadowMinimumResolution : ((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1))) >> 1 << 1) >> 1));
			m_AdditionalLightsShadowResolutionTierMedium = (((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1 <= additionalLightsShadowMinimumResolution) ? additionalLightsShadowMinimumResolution : ((int)((uint)((shadowResolution < (ShadowResolution)0) ? (shadowResolution + 1) : shadowResolution) >> 1 << 1) >> 1));
			k_AssetVersion = 11;
			k_AssetPreviousVersion = 10;
			return;
			IL_020f:
			ShadowCascadesOption shadowCascades;
			if (m_RendererType != RendererType.Custom)
			{
				shadowCascades = m_ShadowCascades;
				m_ShadowCascadeCount = (int)((shadowCascades != ShadowCascadesOption.FourCascades) ? (shadowCascades + 1) : ((ShadowCascadesOption)4));
				m_CascadeBorder = 0.1f;
				k_AssetVersion = 8;
				k_AssetPreviousVersion = 7;
			}
			else
			{
				ScriptableRendererData[] rendererDataList = m_RendererDataList;
				if (rendererDataList == null)
				{
					throw new global::System.NullReferenceException();
				}
				ScriptableRendererData rendererData = m_RendererData;
				if (rendererData is not null)
				{
					object obj = rendererData;
					if (((!rendererDataList.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
					{
						rendererDataList[0] = rendererData;
						goto IL_03e6;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				rendererDataList[0] = rendererData;
				shadowCascades = m_ShadowCascades;
				m_ShadowCascadeCount = (int)((shadowCascades != ShadowCascadesOption.FourCascades) ? (shadowCascades + 1) : ((ShadowCascadesOption)4));
				m_CascadeBorder = 0.1f;
				k_AssetVersion = 8;
				k_AssetPreviousVersion = 7;
			}
			goto IL_0473;
			IL_03e6:
			shadowCascades = m_ShadowCascades;
			m_ShadowCascadeCount = (int)((shadowCascades != ShadowCascadesOption.FourCascades) ? (shadowCascades + 1) : ((ShadowCascadesOption)4));
			m_CascadeBorder = 0.1f;
			k_AssetVersion = 8;
			k_AssetPreviousVersion = 7;
			goto IL_0473;
		}

		private float ValidateShadowBias(float value)
		{
			float maxShadowBias = UniversalRenderPipeline.maxShadowBias;
			float num = ((!(maxShadowBias > value)) ? maxShadowBias : value);
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))));
		}

		private int ValidatePerObjectLights(int value)
		{
			return global::System.Math.Max(0, global::System.Math.Min(value, UniversalRenderPipeline.maxPerObjectLights));
		}

		private float ValidateRenderScale(float value)
		{
			float minRenderScale = UniversalRenderPipeline.minRenderScale;
			float maxRenderScale = UniversalRenderPipeline.maxRenderScale;
			return (minRenderScale > ((!(maxRenderScale > value)) ? maxRenderScale : value)) ? minRenderScale : ((!(maxRenderScale > value)) ? maxRenderScale : value);
		}

		internal bool ValidateRendererDataList(bool partial = false)
		{
			ScriptableRendererData[] rendererDataList = m_RendererDataList;
			int num = 0;
			int num2 = 0;
			int num3;
			while (true)
			{
				num3 = rendererDataList.Length;
				if (num >= num3)
				{
					break;
				}
				bool flag = ValidateRendererData(num);
				rendererDataList = m_RendererDataList;
				int num4 = num + 1;
				num2 += ((!flag) ? 1 : 0) & 1;
				num = num4;
			}
			return (((!partial) ? (((num2 != num3) ? 1 : 0) & 1) : (((num2 == 0) ? 1 : 0) & 1)) & 0xFF) != 0;
		}

		internal bool ValidateRendererData(int index)
		{
			int num;
			long num2;
			if (index != -1)
			{
				num = index;
				num2 = (uint)index;
			}
			else
			{
				num = m_DefaultRendererIndex;
				num2 = (uint)num;
			}
			ScriptableRendererData[] rendererDataList = m_RendererDataList;
			if (num < rendererDataList.Length)
			{
				return rendererDataList[(nint)num2] != null;
			}
			return false;
		}

		public UniversalRenderPipelineAsset()
		{
			int additionalLightsDefaultShadowResolutionTierLow = AdditionalLightsDefaultShadowResolutionTierLow;
			int additionalLightsDefaultShadowResolutionTierMedium = AdditionalLightsDefaultShadowResolutionTierMedium;
			m_AdditionalLightsShadowResolutionTierLow = additionalLightsDefaultShadowResolutionTierLow;
			m_AdditionalLightsShadowResolutionTierMedium = additionalLightsDefaultShadowResolutionTierMedium;
			int additionalLightsDefaultShadowResolutionTierHigh = AdditionalLightsDefaultShadowResolutionTierHigh;
			m_ShadowDepthBias = 1f;
			m_ShadowNormalBias = 1f;
			m_ShadowDistance = 50f;
			m_ShadowCascadeCount = 1;
			m_Cascade2Split = 0.25f;
			m_ColorGradingLutSize = 32;
			m_Cascade3Split = new global::UnityEngine.Vector2
			{
				x = 0.1f,
				y = 0.3f
			};
			m_Cascade4Split.x = 0.067f;
			m_Cascade4Split.y = 0.2f;
			m_Cascade4Split.z = 0.467f;
			m_CascadeBorder = 0.2f;
			m_MixedLightingSupported = true;
			m_SupportsLightCookies = true;
			m_NumIterationsEnclosingSphere = 64;
			m_SoftShadowQuality = SoftShadowQuality.Medium;
			m_AdditionalLightsCookieResolution = LightCookieResolution._2048;
			m_AdditionalLightsCookieFormat = LightCookieFormat.ColorHigh;
			m_UseSRPBatcher = true;
			m_UseAdaptivePerformance = true;
			m_SupportDataDrivenLensFlare = true;
			m_ShadowType = ShadowQuality.HardShadows;
			m_LocalShadowsAtlasResolution = ShadowResolution._256;
			m_AdditionalLightsShadowResolutionTierHigh = additionalLightsDefaultShadowResolutionTierHigh;
			m_ShadowAtlasResolution = ShadowResolution._256;
		}
	}
}
