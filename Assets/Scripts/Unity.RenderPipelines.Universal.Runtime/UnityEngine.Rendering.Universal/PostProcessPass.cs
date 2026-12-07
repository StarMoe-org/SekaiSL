using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ReSekai.Decompiler;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal class PostProcessPass : ScriptableRenderPass
	{
		private class MaterialLibrary
		{
			public readonly global::UnityEngine.Material stopNaN;

			public readonly global::UnityEngine.Material subpixelMorphologicalAntialiasing;

			public readonly global::UnityEngine.Material gaussianDepthOfField;

			public readonly global::UnityEngine.Material bokehDepthOfField;

			public readonly global::UnityEngine.Material cameraMotionBlur;

			public readonly global::UnityEngine.Material paniniProjection;

			public readonly global::UnityEngine.Material bloom;

			public readonly global::UnityEngine.Material temporalAntialiasing;

			public readonly global::UnityEngine.Material scalingSetup;

			public readonly global::UnityEngine.Material easu;

			public readonly global::UnityEngine.Material uber;

			public readonly global::UnityEngine.Material finalPass;

			public readonly global::UnityEngine.Material lensFlareDataDriven;

			public MaterialLibrary(PostProcessData data)
			{
				stopNaN = Load(data.shaders.stopNanPS);
				subpixelMorphologicalAntialiasing = Load(data.shaders.subpixelMorphologicalAntialiasingPS);
				gaussianDepthOfField = Load(data.shaders.gaussianDepthOfFieldPS);
				bokehDepthOfField = Load(data.shaders.bokehDepthOfFieldPS);
				cameraMotionBlur = Load(data.shaders.cameraMotionBlurPS);
				paniniProjection = Load(data.shaders.paniniProjectionPS);
				bloom = Load(data.shaders.bloomPS);
				temporalAntialiasing = Load(data.shaders.temporalAntialiasingPS);
				scalingSetup = Load(data.shaders.scalingSetupPS);
				easu = Load(data.shaders.easuPS);
				uber = Load(data.shaders.uberPostPS);
				finalPass = Load(data.shaders.finalPostPassPS);
				lensFlareDataDriven = Load(data.shaders.LensFlareDataDrivenPS);
			}

			private global::UnityEngine.Material Load(global::UnityEngine.Shader shader)
			{
				if (shader == null)
				{
					global::UnityEngine.Debug.LogErrorFormat("Missing shader. " + GetType().DeclaringType.Name + " render pass will not execute. Check for missing reference in the renderer resources.");
					return null;
				}
				if (!shader.isSupported)
				{
					return null;
				}
				return global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(shader);
			}

			internal void Cleanup()
			{
				global::UnityEngine.Rendering.CoreUtils.Destroy(stopNaN);
				global::UnityEngine.Rendering.CoreUtils.Destroy(subpixelMorphologicalAntialiasing);
				global::UnityEngine.Rendering.CoreUtils.Destroy(gaussianDepthOfField);
				global::UnityEngine.Rendering.CoreUtils.Destroy(bokehDepthOfField);
				global::UnityEngine.Rendering.CoreUtils.Destroy(cameraMotionBlur);
				global::UnityEngine.Rendering.CoreUtils.Destroy(paniniProjection);
				global::UnityEngine.Rendering.CoreUtils.Destroy(bloom);
				global::UnityEngine.Rendering.CoreUtils.Destroy(temporalAntialiasing);
				global::UnityEngine.Rendering.CoreUtils.Destroy(scalingSetup);
				global::UnityEngine.Rendering.CoreUtils.Destroy(easu);
				global::UnityEngine.Rendering.CoreUtils.Destroy(uber);
				global::UnityEngine.Rendering.CoreUtils.Destroy(finalPass);
				global::UnityEngine.Rendering.CoreUtils.Destroy(lensFlareDataDriven);
			}
		}

		private static class ShaderConstants
		{
			public static readonly int _TempTarget = global::UnityEngine.Shader.PropertyToID("_TempTarget");

			public static readonly int _TempTarget2 = global::UnityEngine.Shader.PropertyToID("_TempTarget2");

			public static readonly int _StencilRef = global::UnityEngine.Shader.PropertyToID("_StencilRef");

			public static readonly int _StencilMask = global::UnityEngine.Shader.PropertyToID("_StencilMask");

			public static readonly int _FullCoCTexture = global::UnityEngine.Shader.PropertyToID("_FullCoCTexture");

			public static readonly int _HalfCoCTexture = global::UnityEngine.Shader.PropertyToID("_HalfCoCTexture");

			public static readonly int _DofTexture = global::UnityEngine.Shader.PropertyToID("_DofTexture");

			public static readonly int _CoCParams = global::UnityEngine.Shader.PropertyToID("_CoCParams");

			public static readonly int _BokehKernel = global::UnityEngine.Shader.PropertyToID("_BokehKernel");

			public static readonly int _BokehConstants = global::UnityEngine.Shader.PropertyToID("_BokehConstants");

			public static readonly int _PongTexture = global::UnityEngine.Shader.PropertyToID("_PongTexture");

			public static readonly int _PingTexture = global::UnityEngine.Shader.PropertyToID("_PingTexture");

			public static readonly int _Metrics = global::UnityEngine.Shader.PropertyToID("_Metrics");

			public static readonly int _AreaTexture = global::UnityEngine.Shader.PropertyToID("_AreaTexture");

			public static readonly int _SearchTexture = global::UnityEngine.Shader.PropertyToID("_SearchTexture");

			public static readonly int _EdgeTexture = global::UnityEngine.Shader.PropertyToID("_EdgeTexture");

			public static readonly int _BlendTexture = global::UnityEngine.Shader.PropertyToID("_BlendTexture");

			public static readonly int _ColorTexture = global::UnityEngine.Shader.PropertyToID("_ColorTexture");

			public static readonly int _Params = global::UnityEngine.Shader.PropertyToID("_Params");

			public static readonly int _SourceTexLowMip = global::UnityEngine.Shader.PropertyToID("_SourceTexLowMip");

			public static readonly int _Bloom_Params = global::UnityEngine.Shader.PropertyToID("_Bloom_Params");

			public static readonly int _Bloom_RGBM = global::UnityEngine.Shader.PropertyToID("_Bloom_RGBM");

			public static readonly int _Bloom_Texture = global::UnityEngine.Shader.PropertyToID("_Bloom_Texture");

			public static readonly int _LensDirt_Texture = global::UnityEngine.Shader.PropertyToID("_LensDirt_Texture");

			public static readonly int _LensDirt_Params = global::UnityEngine.Shader.PropertyToID("_LensDirt_Params");

			public static readonly int _LensDirt_Intensity = global::UnityEngine.Shader.PropertyToID("_LensDirt_Intensity");

			public static readonly int _Distortion_Params1 = global::UnityEngine.Shader.PropertyToID("_Distortion_Params1");

			public static readonly int _Distortion_Params2 = global::UnityEngine.Shader.PropertyToID("_Distortion_Params2");

			public static readonly int _Chroma_Params = global::UnityEngine.Shader.PropertyToID("_Chroma_Params");

			public static readonly int _Vignette_Params1 = global::UnityEngine.Shader.PropertyToID("_Vignette_Params1");

			public static readonly int _Vignette_Params2 = global::UnityEngine.Shader.PropertyToID("_Vignette_Params2");

			public static readonly int _Vignette_ParamsXR = global::UnityEngine.Shader.PropertyToID("_Vignette_ParamsXR");

			public static readonly int _Lut_Params = global::UnityEngine.Shader.PropertyToID("_Lut_Params");

			public static readonly int _UserLut_Params = global::UnityEngine.Shader.PropertyToID("_UserLut_Params");

			public static readonly int _InternalLut = global::UnityEngine.Shader.PropertyToID("_InternalLut");

			public static readonly int _UserLut = global::UnityEngine.Shader.PropertyToID("_UserLut");

			public static readonly int _DownSampleScaleFactor = global::UnityEngine.Shader.PropertyToID("_DownSampleScaleFactor");

			public static readonly int _FlareOcclusionRemapTex = global::UnityEngine.Shader.PropertyToID("_FlareOcclusionRemapTex");

			public static readonly int _FlareOcclusionTex = global::UnityEngine.Shader.PropertyToID("_FlareOcclusionTex");

			public static readonly int _FlareOcclusionIndex = global::UnityEngine.Shader.PropertyToID("_FlareOcclusionIndex");

			public static readonly int _FlareTex = global::UnityEngine.Shader.PropertyToID("_FlareTex");

			public static readonly int _FlareColorValue = global::UnityEngine.Shader.PropertyToID("_FlareColorValue");

			public static readonly int _FlareData0 = global::UnityEngine.Shader.PropertyToID("_FlareData0");

			public static readonly int _FlareData1 = global::UnityEngine.Shader.PropertyToID("_FlareData1");

			public static readonly int _FlareData2 = global::UnityEngine.Shader.PropertyToID("_FlareData2");

			public static readonly int _FlareData3 = global::UnityEngine.Shader.PropertyToID("_FlareData3");

			public static readonly int _FlareData4 = global::UnityEngine.Shader.PropertyToID("_FlareData4");

			public static readonly int _FlareData5 = global::UnityEngine.Shader.PropertyToID("_FlareData5");

			public static readonly int _FullscreenProjMat = global::UnityEngine.Shader.PropertyToID("_FullscreenProjMat");

			public static int[] _BloomMipUp;

			public static int[] _BloomMipDown;
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass69_0
		{
			public global::UnityEngine.Rendering.RTHandle source;

			public global::UnityEngine.Rendering.RTHandle destination;

			public PostProcessPass _003C_003E4__this;

			public int amountOfPassesRemaining;

			public global::UnityEngine.Rendering.CommandBuffer cmd;
		}

		private global::UnityEngine.RenderTextureDescriptor m_Descriptor;

		private global::UnityEngine.Rendering.RTHandle m_Source;

		private global::UnityEngine.Rendering.RTHandle m_Destination;

		private global::UnityEngine.Rendering.RTHandle m_Depth;

		private global::UnityEngine.Rendering.RTHandle m_InternalLut;

		private global::UnityEngine.Rendering.RTHandle m_MotionVectors;

		private global::UnityEngine.Rendering.RTHandle m_FullCoCTexture;

		private global::UnityEngine.Rendering.RTHandle m_HalfCoCTexture;

		private global::UnityEngine.Rendering.RTHandle m_PingTexture;

		private global::UnityEngine.Rendering.RTHandle m_PongTexture;

		private global::UnityEngine.Rendering.RTHandle[] m_BloomMipDown;

		private global::UnityEngine.Rendering.RTHandle[] m_BloomMipUp;

		private global::UnityEngine.Rendering.RTHandle m_BlendTexture;

		private global::UnityEngine.Rendering.RTHandle m_EdgeColorTexture;

		private global::UnityEngine.Rendering.RTHandle m_EdgeStencilTexture;

		private global::UnityEngine.Rendering.RTHandle m_TempTarget;

		private global::UnityEngine.Rendering.RTHandle m_TempTarget2;

		private const string k_RenderPostProcessingTag = "Render PostProcessing Effects";

		private const string k_RenderFinalPostProcessingTag = "Render Final PostProcessing Pass";

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingRenderPostProcessing = new global::UnityEngine.Rendering.ProfilingSampler("Render PostProcessing Effects");

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingRenderFinalPostProcessing = new global::UnityEngine.Rendering.ProfilingSampler("Render Final PostProcessing Pass");

		private MaterialLibrary m_Materials;

		private PostProcessData m_Data;

		private DepthOfField m_DepthOfField;

		private MotionBlur m_MotionBlur;

		private PaniniProjection m_PaniniProjection;

		private Bloom m_Bloom;

		private LensDistortion m_LensDistortion;

		private ChromaticAberration m_ChromaticAberration;

		private Vignette m_Vignette;

		private ColorLookup m_ColorLookup;

		private ColorAdjustments m_ColorAdjustments;

		private Tonemapping m_Tonemapping;

		private FilmGrain m_FilmGrain;

		private const int k_MaxPyramidSize = 16;

		private readonly global::UnityEngine.Experimental.Rendering.GraphicsFormat m_DefaultHDRFormat;

		private bool m_UseRGBM;

		private readonly global::UnityEngine.Experimental.Rendering.GraphicsFormat m_SMAAEdgeFormat;

		private readonly global::UnityEngine.Experimental.Rendering.GraphicsFormat m_GaussianCoCFormat;

		private int m_DitheringTextureIndex;

		private global::UnityEngine.Rendering.RenderTargetIdentifier[] m_MRT2;

		private global::UnityEngine.Vector4[] m_BokehKernel;

		private int m_BokehHash;

		private float m_BokehMaxRadius;

		private float m_BokehRCPAspect;

		private bool m_IsFinalPass;

		private bool m_HasFinalPass;

		private bool m_EnableColorEncodingIfNeeded;

		private bool m_UseFastSRGBLinearConversion;

		private bool m_SupportDataDrivenLensFlare;

		private bool m_ResolveToScreen;

		private bool m_UseSwapBuffer;

		private global::UnityEngine.Rendering.RTHandle m_ScalingSetupTarget;

		private global::UnityEngine.Rendering.RTHandle m_UpscaledTarget;

		private global::UnityEngine.Material m_BlitMaterial;

		internal static readonly int k_ShaderPropertyId_ViewProjM = global::UnityEngine.Shader.PropertyToID("_ViewProjM");

		internal static readonly int k_ShaderPropertyId_PrevViewProjM = global::UnityEngine.Shader.PropertyToID("_PrevViewProjM");

		internal static readonly int k_ShaderPropertyId_ViewProjMStereo = global::UnityEngine.Shader.PropertyToID("_ViewProjMStereo");

		internal static readonly int k_ShaderPropertyId_PrevViewProjMStereo = global::UnityEngine.Shader.PropertyToID("_PrevViewProjMStereo");

		public PostProcessPass(RenderPassEvent evt, PostProcessData data, ref PostProcessParams postProcessParams)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("PostProcessPass");
			renderPassEvent = evt;
			m_Data = data;
			m_Materials = new MaterialLibrary(data);
			m_SMAAEdgeFormat = ((!global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8_UNorm, global::UnityEngine.Experimental.Rendering.FormatUsage.Render)) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : (global::UnityEngine.SystemInfo.graphicsDeviceVendor.ToLowerInvariant().Contains("arm") ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm));
			if (!global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_UNorm, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
			{
				if (global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
				{
					m_GaussianCoCFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_SFloat;
				}
				else
				{
					m_GaussianCoCFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm;
				}
			}
			else
			{
				m_GaussianCoCFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_UNorm;
			}
			ShaderConstants._BloomMipUp = new int[16];
			ShaderConstants._BloomMipDown = new int[16];
			m_BloomMipUp = new global::UnityEngine.Rendering.RTHandle[16];
			m_BloomMipDown = new global::UnityEngine.Rendering.RTHandle[16];
			int num = 0;
			while (true)
			{
				int[] bloomMipUp = ShaderConstants._BloomMipUp;
				int num2 = num;
				bloomMipUp[num] = global::UnityEngine.Shader.PropertyToID("_BloomMipUp" + num2);
				int[] bloomMipDown = ShaderConstants._BloomMipDown;
				int num3 = num2;
				int num4 = global::UnityEngine.Shader.PropertyToID("_BloomMipDown" + num3);
				bloomMipDown[num2] = num4;
				int num5 = ShaderConstants._BloomMipUp[num3];
				global::UnityEngine.Rendering.RTHandle[] bloomMipUp2 = m_BloomMipUp;
				global::UnityEngine.Rendering.RenderTargetIdentifier tex = num5;
				int num6 = num3;
				global::UnityEngine.Rendering.RTHandle rTHandle = global::UnityEngine.Rendering.RTHandles.Alloc(tex, "_BloomMipUp" + num6);
				if (bloomMipUp2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (rTHandle != null)
				{
					object obj = rTHandle;
					if (((!bloomMipUp2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				bloomMipUp2[num3] = rTHandle;
				int num7 = ShaderConstants._BloomMipDown[num6];
				global::UnityEngine.Rendering.RTHandle[] bloomMipDown2 = m_BloomMipDown;
				global::UnityEngine.Rendering.RenderTargetIdentifier tex2 = num7;
				int num8 = num6;
				global::UnityEngine.Rendering.RTHandle rTHandle2 = global::UnityEngine.Rendering.RTHandles.Alloc(tex2, "_BloomMipDown" + num8);
				if (bloomMipDown2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (rTHandle2 != null)
				{
					object obj2 = rTHandle2;
					if (((!bloomMipDown2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				bloomMipDown2[num6] = rTHandle2;
				if (num8 + 1 >= 16)
				{
					break;
				}
				num = num8 + 1;
			}
			m_MRT2 = new global::UnityEngine.Rendering.RenderTargetIdentifier[2];
			useNativeRenderPass = false;
			m_BlitMaterial = postProcessParams.blitMaterial;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat defaultHDRFormat;
			bool useRGBM;
			if (global::UnityEngine.SystemInfo.IsFormatSupported(postProcessParams.requestHDRFormat, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
			{
				defaultHDRFormat = postProcessParams.requestHDRFormat;
				useRGBM = false;
			}
			else if (global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
			{
				defaultHDRFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32;
				useRGBM = false;
			}
			else
			{
				int num9 = ((global::UnityEngine.QualitySettings.activeColorSpace != global::UnityEngine.ColorSpace.Linear) ? 8 : 4);
				useRGBM = true;
				defaultHDRFormat = (global::UnityEngine.Experimental.Rendering.GraphicsFormat)num9;
			}
			m_DefaultHDRFormat = defaultHDRFormat;
			m_UseRGBM = useRGBM;
		}

		public void Cleanup()
		{
			m_Materials.Cleanup();
		}

		public void Dispose()
		{
			global::UnityEngine.Rendering.RTHandle[] bloomMipDown = m_BloomMipDown;
			if (bloomMipDown.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					bloomMipDown[(nint)num]?.Release();
					if (num + 1L >= bloomMipDown.Length)
					{
						break;
					}
					num++;
				}
			}
			global::UnityEngine.Rendering.RTHandle[] bloomMipUp = m_BloomMipUp;
			if (bloomMipUp.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					bloomMipUp[(nint)num2]?.Release();
					if (num2 + 1L >= bloomMipUp.Length)
					{
						break;
					}
					num2++;
				}
			}
			m_ScalingSetupTarget?.Release();
			m_UpscaledTarget?.Release();
			m_FullCoCTexture?.Release();
			m_HalfCoCTexture?.Release();
			m_PingTexture?.Release();
			m_PongTexture?.Release();
			m_BlendTexture?.Release();
			m_EdgeColorTexture?.Release();
			m_EdgeStencilTexture?.Release();
			m_TempTarget?.Release();
			m_TempTarget2?.Release();
		}

		public void Setup(in global::UnityEngine.RenderTextureDescriptor baseDescriptor, in global::UnityEngine.Rendering.RTHandle source, bool resolveToScreen, in global::UnityEngine.Rendering.RTHandle depth, in global::UnityEngine.Rendering.RTHandle internalLut, in global::UnityEngine.Rendering.RTHandle motionVectors, bool hasFinalPass, bool enableColorEncoding)
		{
			m_Descriptor = baseDescriptor;
			m_Descriptor.useMipMap = false;
			m_Descriptor.autoGenerateMips = false;
			m_Source = source;
			m_Depth = depth;
			m_InternalLut = internalLut;
			m_MotionVectors = motionVectors;
			m_IsFinalPass = false;
			m_HasFinalPass = hasFinalPass;
			m_EnableColorEncodingIfNeeded = enableColorEncoding;
			m_ResolveToScreen = resolveToScreen;
			m_Destination = ScriptableRenderPass.k_CameraTarget;
			m_UseSwapBuffer = true;
		}

		public void Setup(in global::UnityEngine.RenderTextureDescriptor baseDescriptor, in global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, in global::UnityEngine.Rendering.RTHandle depth, in global::UnityEngine.Rendering.RTHandle internalLut, bool hasFinalPass, bool enableColorEncoding)
		{
			m_Descriptor = baseDescriptor;
			m_Descriptor.useMipMap = false;
			m_Descriptor.autoGenerateMips = false;
			m_Source = source;
			m_Destination = destination;
			m_Depth = depth;
			m_InternalLut = internalLut;
			m_IsFinalPass = false;
			m_HasFinalPass = hasFinalPass;
			m_EnableColorEncodingIfNeeded = enableColorEncoding;
			m_UseSwapBuffer = true;
		}

		public void SetupFinalPass(in global::UnityEngine.Rendering.RTHandle source, bool useSwapBuffer = false, bool enableColorEncoding = true)
		{
			m_Source = source;
			m_Destination = ScriptableRenderPass.k_CameraTarget;
			m_EnableColorEncodingIfNeeded = enableColorEncoding;
			m_IsFinalPass = true;
			m_HasFinalPass = false;
			m_UseSwapBuffer = useSwapBuffer;
		}

		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData)
		{
			overrideCameraTarget = true;
		}

		public bool CanRunOnTile()
		{
			return false;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Rendering.VolumeStack stack = global::UnityEngine.Rendering.VolumeManager.instance.stack;
			m_DepthOfField = stack.GetComponent<DepthOfField>();
			m_MotionBlur = stack.GetComponent<MotionBlur>();
			m_PaniniProjection = stack.GetComponent<PaniniProjection>();
			m_Bloom = stack.GetComponent<Bloom>();
			m_LensDistortion = stack.GetComponent<LensDistortion>();
			m_ChromaticAberration = stack.GetComponent<ChromaticAberration>();
			m_Vignette = stack.GetComponent<Vignette>();
			m_ColorLookup = stack.GetComponent<ColorLookup>();
			m_ColorAdjustments = stack.GetComponent<ColorAdjustments>();
			m_Tonemapping = stack.GetComponent<Tonemapping>();
			m_FilmGrain = stack.GetComponent<FilmGrain>();
			m_UseFastSRGBLinearConversion = renderingData.postProcessingData.useFastSRGBLinearConversion;
			m_SupportDataDrivenLensFlare = renderingData.postProcessingData.supportDataDrivenLensFlare;
			bool isFinalPass = m_IsFinalPass;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingScope profilingScope;
			if (!isFinalPass)
			{
				profilingScope = default;
				using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, m_ProfilingRenderPostProcessing))
				{
					Render(commandBuffer, ref renderingData);
					return;
				}
			}
			global::UnityEngine.Rendering.ProfilingSampler profilingRenderFinalPostProcessing = m_ProfilingRenderFinalPostProcessing;
			profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, profilingRenderFinalPostProcessing))
			{
				RenderFinalPass(commandBuffer, ref renderingData);
			}
		}

		private global::UnityEngine.RenderTextureDescriptor GetCompatibleDescriptor()
		{
			return GetCompatibleDescriptor(((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width, ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height, m_Descriptor.graphicsFormat);
		}

		private global::UnityEngine.RenderTextureDescriptor GetCompatibleDescriptor(int width, int height, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, global::UnityEngine.Rendering.DepthBits depthBufferBits = global::UnityEngine.Rendering.DepthBits.None)
		{
			global::UnityEngine.RenderTextureDescriptor descriptor = m_Descriptor;
			descriptor.depthBufferBits = (int)depthBufferBits;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			renderTextureDescriptor.width = width;
			renderTextureDescriptor.height = height;
			renderTextureDescriptor.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor;
			result.graphicsFormat = format;
			return result;
		}

		internal static global::UnityEngine.RenderTextureDescriptor GetCompatibleDescriptor(global::UnityEngine.RenderTextureDescriptor desc, int width, int height, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, global::UnityEngine.Rendering.DepthBits depthBufferBits = global::UnityEngine.Rendering.DepthBits.None)
		{
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = desc;
			renderTextureDescriptor.depthBufferBits = (int)depthBufferBits;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.width = width;
			renderTextureDescriptor2.height = height;
			renderTextureDescriptor2.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor2;
			result.graphicsFormat = format;
			return result;
		}

		private bool RequireSRGBConversionBlitToBackBuffer(ref CameraData cameraData)
		{
			if (cameraData.requireSrgbConversion)
			{
				return m_EnableColorEncodingIfNeeded;
			}
			return false;
		}

		private bool RequireHDROutput(ref CameraData cameraData)
		{
			if (cameraData.isHDROutputActive)
			{
				return cameraData.captureActions == null;
			}
			return false;
		}

		private void Render(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData)
		{
			_003C_003Ec__DisplayClass69_0 obj = new _003C_003Ec__DisplayClass69_0
			{
				_003C_003E4__this = this,
				cmd = cmd
			};
			bool isSceneViewCamera = renderingData.cameraData.isSceneViewCamera;
			int num = ((renderingData.cameraData.isStopNaNEnabled && m_Materials.stopNaN != null) ? 1 : 0);
			int num2 = ((renderingData.cameraData.antialiasing == AntialiasingMode.SubpixelMorphologicalAntiAliasing) ? (((global::UnityEngine.SystemInfo.graphicsDeviceType != global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2) ? 1 : 0) & 1) : 0);
			DepthOfFieldMode value = m_DepthOfField.mode.value;
			MaterialLibrary materials = m_Materials;
			DepthOfField depthOfField = m_DepthOfField;
			global::UnityEngine.Material material = ((value != DepthOfFieldMode.Gaussian) ? materials.bokehDepthOfField : materials.gaussianDepthOfField);
			bool flag = depthOfField.IsActive();
			int num3 = ((!isSceneViewCamera && flag && material != null) ? 1 : 0);
			int num4 = ((!global::UnityEngine.Rendering.LensFlareCommonSRP.Instance.IsEmpty() && m_SupportDataDrivenLensFlare) ? 1 : 0);
			bool flag2 = m_MotionBlur.IsActive();
			float value2 = m_PaniniProjection.distance.value;
			int num5 = ((!isSceneViewCamera && flag2 && global::UnityEngine.Application.isPlaying) ? 1 : 0);
			bool flag3 = renderingData.cameraData.IsTemporalAAEnabled();
			if (!flag3 && renderingData.cameraData.antialiasing == AntialiasingMode.TemporalAntiAliasing)
			{
				string text = TemporalAA.ValidateAndWarn(ref renderingData.cameraData);
			}
			int num6 = num2 + num + num3;
			int num7 = num6 + 1;
			obj.amountOfPassesRemaining = ((num4 != 0) ? num7 : num6) + (((!isSceneViewCamera && value2 > 0f) ? 1 : 0) & 1) + (flag3 ? 1 : 0) + num5;
			_003C_003Ec__DisplayClass69_0 referenceHolder = default;
			ref _003C_003Ec__DisplayClass69_0 reference = ref referenceHolder;
			global::UnityEngine.Rendering.RTHandle source;
			if (m_UseSwapBuffer)
			{
				if (((num4 != 0) ? num7 : num6) + (((!isSceneViewCamera && value2 > 0f) ? 1 : 0) & 1) + (flag3 ? 1 : 0) + num5 >= 1)
				{
					renderingData.cameraData.renderer.EnableSwapBufferMSAA(enable: false);
					if (!m_UseSwapBuffer)
					{
						reference = ref obj;
						source = m_Source;
					}
					else
					{
						source = renderingData.cameraData.renderer.cameraColorTargetHandle;
						reference = ref obj;
					}
				}
				else
				{
					source = renderingData.cameraData.renderer.cameraColorTargetHandle;
					reference = ref obj;
				}
			}
			else
			{
				reference = ref obj;
				source = m_Source;
			}
			reference.source = source;
			obj.destination = ((!m_UseSwapBuffer) ? null : renderingData.cameraData.renderer.GetCameraColorFrontBuffer(cmd));
			cmd.SetGlobalMatrix(ShaderConstants._FullscreenProjMat, global::UnityEngine.GL.GetGPUProjectionMatrix(global::UnityEngine.Matrix4x4.identity, renderIntoTexture: true));
			if (num == 0)
			{
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			}
			else
			{
				global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.StopNaNs);
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
				{
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, _003CRender_003Eg__GetDestination_007C69_1(ref obj), global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, m_Materials.stopNaN, 0);
					_003CRender_003Eg__Swap_007C69_2(ref renderingData.cameraData.renderer, ref obj);
				}
			}
			if (num2 != 0)
			{
				global::UnityEngine.Rendering.ProfilingScope profilingScope = new global::UnityEngine.Rendering.ProfilingScope(obj.cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.SMAA));
				global::UnityEngine.Rendering.CommandBuffer cmd2 = obj.cmd;
				global::UnityEngine.Rendering.RTHandle source2 = obj.source;
				try
				{
					DoSubpixelMorphologicalAntialiasing(destination: _003CRender_003Eg__GetDestination_007C69_1(ref obj), cameraData: ref renderingData.cameraData, cmd: cmd2, source: source2);
					_003CRender_003Eg__Swap_007C69_2(ref renderingData.cameraData.renderer, ref obj);
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
			if (num3 != 0)
			{
				global::UnityEngine.Rendering.ProfilingScope profilingScope = new global::UnityEngine.Rendering.ProfilingScope(sampler: global::UnityEngine.Rendering.ProfilingSampler.Get((m_DepthOfField.mode.value != DepthOfFieldMode.Gaussian) ? URPProfileId.BokehDepthOfField : URPProfileId.GaussianDepthOfField), cmd: obj.cmd);
				global::UnityEngine.Camera camera = renderingData.cameraData.camera;
				global::UnityEngine.Rendering.CommandBuffer cmd3 = obj.cmd;
				global::UnityEngine.Rendering.RTHandle source3 = obj.source;
				try
				{
					DoDepthOfField(camera, cmd3, source3, _003CRender_003Eg__GetDestination_007C69_1(ref obj), renderingData.cameraData.pixelRect);
					_003CRender_003Eg__Swap_007C69_2(ref renderingData.cameraData.renderer, ref obj);
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
			if (flag3)
			{
				using (new global::UnityEngine.Rendering.ProfilingScope(obj.cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.TemporalAA)))
				{
					MaterialLibrary materials2 = m_Materials;
					global::UnityEngine.Rendering.RTHandle motionVectors = m_MotionVectors;
					TemporalAA.ExecutePass(obj.cmd, materials2.temporalAntialiasing, source: obj.source, destination: obj.destination, motionVectors: motionVectors.rt, cameraData: ref renderingData.cameraData);
					_003CRender_003Eg__Swap_007C69_2(ref renderingData.cameraData.renderer, ref obj);
				}
			}
			if (num5 != 0)
			{
				global::UnityEngine.Rendering.ProfilingScope profilingScope = new global::UnityEngine.Rendering.ProfilingScope(obj.cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.MotionBlur));
				global::UnityEngine.Rendering.CommandBuffer cmd4 = obj.cmd;
				global::UnityEngine.Rendering.RTHandle source4 = obj.source;
				try
				{
					DoMotionBlur(cmd4, source4, _003CRender_003Eg__GetDestination_007C69_1(ref obj), ref renderingData.cameraData);
					_003CRender_003Eg__Swap_007C69_2(ref renderingData.cameraData.renderer, ref obj);
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
			if (!isSceneViewCamera && value2 > 0f)
			{
				global::UnityEngine.Rendering.ProfilingScope profilingScope = new global::UnityEngine.Rendering.ProfilingScope(obj.cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.PaniniProjection));
				global::UnityEngine.Camera camera2 = renderingData.cameraData.camera;
				global::UnityEngine.Rendering.CommandBuffer cmd5 = obj.cmd;
				global::UnityEngine.Rendering.RTHandle source5 = obj.source;
				try
				{
					DoPaniniProjection(camera2, cmd5, source5, _003CRender_003Eg__GetDestination_007C69_1(ref obj));
					_003CRender_003Eg__Swap_007C69_2(ref renderingData.cameraData.renderer, ref obj);
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
			using (new global::UnityEngine.Rendering.ProfilingScope(obj.cmd, global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.UberPostProcess)))
			{
				m_Materials.uber.shaderKeywords = null;
				if (m_Bloom.intensity.value > 0f)
				{
					global::UnityEngine.Rendering.CommandBuffer cmd6 = obj.cmd;
					global::UnityEngine.Rendering.ProfilingSampler sampler2 = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.Bloom);
					global::UnityEngine.Rendering.ProfilingScope profilingScope2 = default;
					using (new global::UnityEngine.Rendering.ProfilingScope(cmd6, sampler2))
					{
						SetupBloom(obj.cmd, obj.source, m_Materials.uber);
					}
				}
				if (num4 != 0)
				{
					float value3 = m_PaniniProjection.distance.value;
					float paniniDistance;
					float paniniCropToFit;
					if (!(value3 > 0f))
					{
						paniniDistance = 1f;
						paniniCropToFit = 1f;
					}
					else
					{
						paniniDistance = m_PaniniProjection.distance.value;
						paniniCropToFit = m_PaniniProjection.cropToFit.value;
					}
					global::UnityEngine.Rendering.CommandBuffer cmd7 = obj.cmd;
					global::UnityEngine.Rendering.ProfilingSampler sampler3 = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.LensFlareDataDrivenComputeOcclusion);
					global::UnityEngine.Rendering.ProfilingScope profilingScope3 = default;
					profilingScope3 = new global::UnityEngine.Rendering.ProfilingScope(cmd7, sampler3);
					global::UnityEngine.Rendering.CommandBuffer cmd8 = obj.cmd;
					global::UnityEngine.Rendering.RTHandle rTHandle = obj.source;
					global::UnityEngine.Camera camera3 = renderingData.cameraData.camera;
					try
					{
						global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = rTHandle;
						LensFlareDataDrivenComputeOcclusion(camera3, cmd8, default, value3 > 0f, paniniDistance, paniniCropToFit);
					}
					finally
					{
						profilingScope3.Dispose();
					}
					global::UnityEngine.Rendering.CommandBuffer cmd9 = obj.cmd;
					global::UnityEngine.Rendering.ProfilingSampler sampler4 = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.LensFlareDataDriven);
					global::UnityEngine.Rendering.ProfilingScope profilingScope4 = default;
					profilingScope4 = new global::UnityEngine.Rendering.ProfilingScope(cmd9, sampler4);
					global::UnityEngine.Rendering.CommandBuffer cmd10 = obj.cmd;
					global::UnityEngine.Rendering.RTHandle rTHandle2 = obj.source;
					global::UnityEngine.Camera camera4 = renderingData.cameraData.camera;
					try
					{
						LensFlareDataDriven(camera4, cmd10, rTHandle2, value3 > 0f, paniniDistance, paniniCropToFit);
					}
					finally
					{
						profilingScope4.Dispose();
					}
				}
				SetupLensDistortion(m_Materials.uber, isSceneViewCamera);
				SetupChromaticAberration(m_Materials.uber);
				SetupVignette(m_Materials.uber, ((CameraData)renderingData.cameraData).xr);
				SetupColorGrading(obj.cmd, ref renderingData, m_Materials.uber);
				SetupGrain(material: m_Materials.uber, cameraData: ref renderingData.cameraData);
				SetupDithering(material: m_Materials.uber, cameraData: ref renderingData.cameraData);
				if (renderingData.cameraData.requireSrgbConversion && m_EnableColorEncodingIfNeeded)
				{
					m_Materials.uber.EnableKeyword("_LINEAR_TO_SRGB_CONVERSION");
				}
				if (renderingData.cameraData.isHDROutputActive && renderingData.cameraData.captureActions == null)
				{
					SetupHDROutput(hdrOperations: (!m_HasFinalPass) ? ((global::UnityEngine.Rendering.HDROutputUtils.Operation)((m_EnableColorEncodingIfNeeded ? 1u : 0u) << 1)) : global::UnityEngine.Rendering.HDROutputUtils.Operation.None, hdrDisplayInformation: renderingData.cameraData.hdrDisplayInformation, hdrDisplayColorGamut: renderingData.cameraData.hdrDisplayColorGamut, material: m_Materials.uber);
				}
				if (m_UseFastSRGBLinearConversion)
				{
					m_Materials.uber.EnableKeyword("_USE_FAST_SRGB_LINEAR_CONVERSION");
				}
				DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
				int num8 = ((activeDebugHandler != null && activeDebugHandler.WriteToDebugScreenTexture(ref renderingData.cameraData)) ? 1 : 0);
				global::UnityEngine.Rendering.RenderBufferLoadAction loadAction = ((m_Destination == ScriptableRenderPass.k_CameraTarget) ? ((global::UnityEngine.Rendering.RenderBufferLoadAction)((renderingData.cameraData.isDefaultViewport ? 1u : 0u) << 1)) : global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare);
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier2 = global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget;
				if (((CameraData)renderingData.cameraData).xr.enabled)
				{
					renderTargetIdentifier2 = ((CameraData)renderingData.cameraData).xr.renderTarget;
				}
				if (!m_UseSwapBuffer)
				{
					bool resolveToScreen = renderingData.cameraData.resolveFinalTarget || m_Destination.nameID == renderTargetIdentifier2 || m_HasFinalPass;
					bool useSwapBuffer = m_UseSwapBuffer;
					m_ResolveToScreen = resolveToScreen;
					if (!useSwapBuffer)
					{
						global::UnityEngine.Rendering.Blitter.BlitCameraTexture(obj.cmd, obj.source, _003CRender_003Eg__GetDestination_007C69_1(ref obj), loadAction, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, m_Materials.uber, 0);
						global::UnityEngine.Rendering.CommandBuffer cmd11 = obj.cmd;
						global::UnityEngine.Rendering.RTHandle source6 = _003CRender_003Eg__GetDestination_007C69_1(ref obj);
						global::UnityEngine.Rendering.RTHandle destination = m_Destination;
						global::UnityEngine.RenderTexture rt = destination.rt;
						global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd11, source6, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, m_BlitMaterial, (rt is not null && rt.filterMode == global::UnityEngine.FilterMode.Bilinear) ? 1 : 0);
						return;
					}
				}
				if (m_ResolveToScreen)
				{
					if (num8 != 0)
					{
						global::UnityEngine.Rendering.CommandBuffer cmd12 = obj.cmd;
						global::UnityEngine.Rendering.RTHandle source7 = obj.source;
						ref global::UnityEngine.Rendering.RTHandle debugScreenColorHandle = ref activeDebugHandler.DebugScreenColorHandle;
						global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd12, source7, debugScreenColorHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.Load, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, m_Materials.uber, 0);
						renderingData.cameraData.renderer.ConfigureCameraTarget(activeDebugHandler.DebugScreenColorHandle, activeDebugHandler.DebugScreenDepthHandle);
						return;
					}
					if (renderingData.cameraData.targetTexture != null)
					{
						global::UnityEngine.RenderTexture targetTexture = renderingData.cameraData.targetTexture;
						renderTargetIdentifier2 = default;
						renderTargetIdentifier2 = new global::UnityEngine.Rendering.RenderTargetIdentifier(targetTexture);
					}
					global::UnityEngine.Rendering.RTHandleStaticHelpers.SetRTHandleStaticWrapper(renderTargetIdentifier2);
					MaterialLibrary materials3 = m_Materials;
					global::UnityEngine.Rendering.CommandBuffer cmd13 = obj.cmd;
					global::UnityEngine.Rendering.RTHandle source8 = obj.source;
					global::UnityEngine.Material uber = materials3.uber;
					global::UnityEngine.Rendering.RTHandle s_RTHandleWrapper = global::UnityEngine.Rendering.RTHandleStaticHelpers.s_RTHandleWrapper;
					RenderingUtils.FinalBlit(cmd13, ref renderingData.cameraData, source8, s_RTHandleWrapper, loadAction, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, uber, 0);
					renderingData.cameraData.renderer.ConfigureCameraColorTarget(s_RTHandleWrapper);
				}
				else
				{
					if (!m_HasFinalPass)
					{
						renderingData.cameraData.renderer.EnableSwapBufferMSAA(enable: true);
						obj.destination = renderingData.cameraData.renderer.GetCameraColorFrontBuffer(obj.cmd);
					}
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(obj.cmd, obj.source, obj.destination, loadAction, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, m_Materials.uber, 0);
					renderingData.cameraData.renderer.ConfigureCameraColorTarget(obj.destination);
					_003CRender_003Eg__Swap_007C69_2(ref renderingData.cameraData.renderer, ref obj);
				}
			}
		}

		private void DoSubpixelMorphologicalAntialiasing(ref CameraData cameraData, global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination)
		{
			MaterialLibrary materials = m_Materials;
			if (materials == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RenderTargetIdentifier nameID = m_Depth.nameID;
			int width = ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).height;
			global::UnityEngine.Material subpixelMorphologicalAntialiasing = materials.subpixelMorphologicalAntialiasing;
			float x = global::UnityEngine.Vector2.zero.x;
			float y = global::UnityEngine.Vector2.zero.y;
			global::UnityEngine.Rendering.RTHandle destinationDepthStencil;
			if (!(nameID == global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget) && ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).msaaSamples < 2)
			{
				destinationDepthStencil = m_Depth;
			}
			else
			{
				global::UnityEngine.RenderTextureDescriptor descriptor = GetCompatibleDescriptor(((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width, ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height, global::UnityEngine.Experimental.Rendering.GraphicsFormat.None, global::UnityEngine.Rendering.DepthBits.Depth24);
				bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_EdgeStencilTexture, in descriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_EdgeStencilTexture");
				destinationDepthStencil = m_EdgeStencilTexture;
			}
			global::UnityEngine.RenderTextureDescriptor descriptor2 = GetCompatibleDescriptor(((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width, ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height, m_SMAAEdgeFormat);
			bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_EdgeColorTexture, in descriptor2, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_EdgeColorTexture");
			global::UnityEngine.RenderTextureDescriptor descriptor3 = GetCompatibleDescriptor(((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width, ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm);
			bool flag3 = RenderingUtils.ReAllocateIfNeeded(ref m_BlendTexture, in descriptor3, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_BlendTexture");
			global::UnityEngine.Rendering.RTHandle edgeColorTexture = m_EdgeColorTexture;
			int num;
			int num2;
			if (edgeColorTexture.useScaling)
			{
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties = edgeColorTexture.rtHandleProperties;
				int x2 = ((global::UnityEngine.Vector2Int)rtHandleProperties.currentRenderTargetSize).x;
				num = ((global::UnityEngine.Vector2Int)rtHandleProperties.currentRenderTargetSize).y;
				num2 = x2;
			}
			else
			{
				num2 = edgeColorTexture.rt.width;
				num = m_EdgeColorTexture.rt.height;
			}
			subpixelMorphologicalAntialiasing.SetVector(ShaderConstants._Metrics, new global::UnityEngine.Vector4
			{
				x = 1f / (float)num2,
				y = 1f / (float)num,
				z = num2,
				w = num
			});
			subpixelMorphologicalAntialiasing.SetTexture(ShaderConstants._AreaTexture, m_Data.textures.smaaAreaTex);
			subpixelMorphologicalAntialiasing.SetTexture(ShaderConstants._SearchTexture, m_Data.textures.smaaSearchTex);
			subpixelMorphologicalAntialiasing.SetFloat(ShaderConstants._StencilRef, 64f);
			subpixelMorphologicalAntialiasing.SetFloat(ShaderConstants._StencilMask, 64f);
			subpixelMorphologicalAntialiasing.shaderKeywords = null;
			if ((uint)cameraData.antialiasingQuality <= 2u)
			{
				subpixelMorphologicalAntialiasing.EnableKeyword((cameraData.antialiasingQuality == AntialiasingQuality.Low) ? "_SMAA_PRESET_LOW" : ((cameraData.antialiasingQuality != AntialiasingQuality.Medium) ? "_SMAA_PRESET_HIGH" : "_SMAA_PRESET_MEDIUM"));
			}
			RenderingUtils.Blit(destinationColor: m_EdgeColorTexture, cmd: cmd, source: source, viewport: new global::UnityEngine.Rect(x, y, width, height), colorLoadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, colorStoreAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, destinationDepthStencil: destinationDepthStencil, depthStencilLoadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, depthStencilStoreAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, clearFlag: global::UnityEngine.Rendering.ClearFlag.ColorStencil, clearColor: default, material: subpixelMorphologicalAntialiasing);
			RenderingUtils.Blit(source: m_EdgeColorTexture, destination: m_BlendTexture, cmd: cmd, viewport: new global::UnityEngine.Rect(x, y, width, height), loadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, storeAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, clearFlag: global::UnityEngine.Rendering.ClearFlag.None, clearColor: default, material: subpixelMorphologicalAntialiasing, passIndex: 1);
			cmd.SetGlobalTexture(value: m_BlendTexture.nameID, nameID: ShaderConstants._BlendTexture);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, subpixelMorphologicalAntialiasing, 2);
		}

		private void DoDepthOfField(global::UnityEngine.Camera camera, global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Rect pixelRect)
		{
			if (m_DepthOfField.mode.value == DepthOfFieldMode.Gaussian)
			{
				DoGaussianDepthOfField(camera, cmd, source, destination, pixelRect);
			}
			else if (m_DepthOfField.mode.value == DepthOfFieldMode.Bokeh)
			{
				DoBokehDepthOfField(cmd, source, destination, pixelRect);
			}
		}

		private void DoGaussianDepthOfField(global::UnityEngine.Camera camera, global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Rect pixelRect)
		{
			global::UnityEngine.Material gaussianDepthOfField = m_Materials.gaussianDepthOfField;
			int width = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height;
			float value = m_DepthOfField.gaussianStart.value;
			float value2 = m_DepthOfField.gaussianEnd.value;
			float value3 = m_DepthOfField.gaussianMaxRadius.value;
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(gaussianDepthOfField, "_HIGH_QUALITY_SAMPLING", m_DepthOfField.highQualitySampling.value);
			int coCParams = ShaderConstants._CoCParams;
			global::UnityEngine.Vector4 value4 = new global::UnityEngine.Vector4
			{
				x = value,
				y = ((!(value > value2)) ? value2 : value)
			};
			float num = (float)((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1) / 1080f * value3;
			float num2 = 2f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			value4.z = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 < num2)) ? num2 : num3))))));
			gaussianDepthOfField.SetVector(coCParams, value4);
			global::UnityEngine.RenderTextureDescriptor descriptor = GetCompatibleDescriptor(((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width, ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height, m_GaussianCoCFormat);
			bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_FullCoCTexture, in descriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_FullCoCTexture");
			global::UnityEngine.RenderTextureDescriptor descriptor2 = GetCompatibleDescriptor((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1, (int)((uint)((height < 0) ? (height + 1) : height) >> 1 << 1) >> 1, m_GaussianCoCFormat);
			bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_HalfCoCTexture, in descriptor2, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_HalfCoCTexture");
			global::UnityEngine.RenderTextureDescriptor descriptor3 = GetCompatibleDescriptor((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1, (int)((uint)((height < 0) ? (height + 1) : height) >> 1 << 1) >> 1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat);
			bool flag3 = RenderingUtils.ReAllocateIfNeeded(ref m_PingTexture, in descriptor3, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PingTexture");
			global::UnityEngine.RenderTextureDescriptor descriptor4 = GetCompatibleDescriptor((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1, (int)((uint)((height < 0) ? (height + 1) : height) >> 1 << 1) >> 1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat);
			bool flag4 = RenderingUtils.ReAllocateIfNeeded(ref m_PongTexture, in descriptor4, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PongTexture");
			PostProcessUtils.SetSourceSize(cmd, m_Descriptor);
			cmd.SetGlobalVector(ShaderConstants._DownSampleScaleFactor, new global::UnityEngine.Vector4
			{
				x = 0.5f,
				y = 0.5f,
				z = 2f,
				w = 2f
			});
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, m_FullCoCTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, gaussianDepthOfField, 0);
			global::UnityEngine.Rendering.RTHandle halfCoCTexture = m_HalfCoCTexture;
			m_MRT2[0] = halfCoCTexture.nameID;
			global::UnityEngine.Rendering.RTHandle pingTexture = m_PingTexture;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] mRT = m_MRT2;
			global::UnityEngine.Rendering.RenderTargetIdentifier nameID = pingTexture.nameID;
			int num6 = mRT.Length;
			mRT[1] = nameID;
			cmd.SetGlobalTexture(value: m_FullCoCTexture.nameID, nameID: ShaderConstants._FullCoCTexture);
			global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd, m_MRT2, m_HalfCoCTexture);
			float y;
			float x2;
			if (source.useScaling)
			{
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties = source.rtHandleProperties;
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
				float x = rtHandleProperties.rtHandleScale.x;
				y = rtHandleProperties2.rtHandleScale.y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector2.one.x;
				y = global::UnityEngine.Vector2.one.y;
			}
			global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, source, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y
			}, gaussianDepthOfField, 1);
			cmd.SetGlobalTexture(value: m_HalfCoCTexture.nameID, nameID: ShaderConstants._HalfCoCTexture);
			cmd.SetGlobalTexture(ShaderConstants._ColorTexture, source);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, m_PingTexture, m_PongTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, gaussianDepthOfField, 2);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, m_PongTexture, m_PingTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, gaussianDepthOfField, 3);
			cmd.SetGlobalTexture(value: m_PingTexture.nameID, nameID: ShaderConstants._ColorTexture);
			cmd.SetGlobalTexture(value: m_FullCoCTexture.nameID, nameID: ShaderConstants._FullCoCTexture);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, gaussianDepthOfField, 4);
		}

		private void PrepareBokehKernel(float maxRadius, float rcpAspect)
		{
			if (m_BokehKernel == null)
			{
				m_BokehKernel = new global::UnityEngine.Vector4[42];
			}
			int value = m_DepthOfField.bladeCount.value;
			float value2 = m_DepthOfField.bladeCurvature.value;
			float value3 = m_DepthOfField.bladeRotation.value;
			float num = global::ReSekai.Decompiler.NativeImports.cosf((float)3.141592653589793 / (float)value);
			long num2 = 1L;
			int num3 = 1;
			int num4 = 0;
			int num5 = 7;
			float sine = default;
			float cosine = default;
			while (true)
			{
				int num6 = 0;
				while (true)
				{
					int num7 = ((int)(num2 & 0x1FFFFFFFL) << 3) - num3;
					float num8 = global::ReSekai.Decompiler.NativeImports.powf(num / global::ReSekai.Decompiler.NativeImports.cosf((float)num6 * ((float)3.141592653589793 * 2f) / (float)num7 - (float)3.141592653589793 * 2f / (float)value * (float)global::System.Math.Floor(((float)num6 * ((float)3.141592653589793 * 2f) / (float)num7 * (float)value + (float)3.141592653589793) / ((float)3.141592653589793 * 2f))), 1f - value2);
					global::ReSekai.Decompiler.NativeImports.sincosf((float)num6 * ((float)3.141592653589793 * 2f) / (float)num7 - value3 * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
					m_BokehKernel[num4 + num6] = new global::UnityEngine.Vector4
					{
						x = cosine * (((float)num3 + 1f / 7f) / 3.142857f * num8) * maxRadius,
						y = sine * (((float)num3 + 1f / 7f) / 3.142857f * num8) * maxRadius,
						z = (float)global::System.Math.Sqrt(cosine * (((float)num3 + 1f / 7f) / 3.142857f * num8) * maxRadius * (cosine * (((float)num3 + 1f / 7f) / 3.142857f * num8) * maxRadius) + sine * (((float)num3 + 1f / 7f) / 3.142857f * num8) * maxRadius * (sine * (((float)num3 + 1f / 7f) / 3.142857f * num8) * maxRadius)),
						w = cosine * (((float)num3 + 1f / 7f) / 3.142857f * num8) * maxRadius * rcpAspect
					};
					if (num5 == num6 + 1)
					{
						break;
					}
					num6++;
				}
				if (num3 + 1 == 4)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
				num4 += num6 + 1;
				num5 += 7;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private static float GetMaxBokehRadiusInPixels(float viewportHeight)
		{
			float num = 14f / viewportHeight;
			float num2 = 0.05f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))));
		}

		private void DoBokehDepthOfField(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Rect pixelRect)
		{
			global::UnityEngine.Material bokehDepthOfField = m_Materials.bokehDepthOfField;
			int width = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height;
			float value = m_DepthOfField.focalLength.value;
			float value2 = m_DepthOfField.focalLength.value;
			float value3 = m_DepthOfField.aperture.value;
			float value4 = m_DepthOfField.focusDistance.value;
			int height2 = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height;
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(bokehDepthOfField, "_USE_FAST_SRGB_LINEAR_CONVERSION", m_UseFastSRGBLinearConversion);
			int coCParams = ShaderConstants._CoCParams;
			global::UnityEngine.Vector4 value5 = new global::UnityEngine.Vector4
			{
				x = value4,
				y = value / 1000f * (value2 / value3) / (value4 - value / 1000f)
			};
			float num = 14f / (float)height2;
			float num2 = 0.05f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			value5.z = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			value5.w = 1f / ((float)((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1) / (float)((int)((uint)((height < 0) ? (height + 1) : height) >> 1 << 1) >> 1));
			cmd.SetGlobalVector(coCParams, value5);
			int hashCode = m_DepthOfField.GetHashCode();
			if (hashCode == m_BokehHash)
			{
				float bokehMaxRadius = m_BokehMaxRadius;
				float num6 = 14f / (float)height2;
				float num7 = 0.05f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				if (((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8)))))) == bokehMaxRadius)
				{
					float bokehRCPAspect = m_BokehRCPAspect;
					if (1f / ((float)((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1) / (float)((int)((uint)((height < 0) ? (height + 1) : height) >> 1 << 1) >> 1)) == bokehRCPAspect)
					{
						goto IL_0a3c;
					}
				}
			}
			m_BokehHash = hashCode;
			float num11 = 14f / (float)height2;
			float num12 = 0.05f;
			float num13 = num11;
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
			uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			m_BokehMaxRadius = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
			m_BokehRCPAspect = 1f / ((float)((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1) / (float)((int)((uint)((height < 0) ? (height + 1) : height) >> 1 << 1) >> 1));
			float num16 = 14f / (float)height2;
			float num17 = 0.05f;
			float num18 = num16;
			uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
			uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
			PrepareBokehKernel((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))), 1f / ((float)((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1) / (float)((int)((uint)((height < 0) ? (height + 1) : height) >> 1 << 1) >> 1)));
			IL_0a3c:
			cmd.SetGlobalVectorArray(ShaderConstants._BokehKernel, m_BokehKernel);
			global::UnityEngine.RenderTextureDescriptor descriptor = GetCompatibleDescriptor(((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width, ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm);
			bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_FullCoCTexture, in descriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_FullCoCTexture");
			global::UnityEngine.RenderTextureDescriptor descriptor2 = GetCompatibleDescriptor((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1, (int)((uint)((height < 0) ? (height + 1) : height) >> 1 << 1) >> 1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat);
			bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_PingTexture, in descriptor2, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PingTexture");
			global::UnityEngine.RenderTextureDescriptor descriptor3 = GetCompatibleDescriptor((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1, (int)((uint)((height < 0) ? (height + 1) : height) >> 1 << 1) >> 1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat);
			bool flag3 = RenderingUtils.ReAllocateIfNeeded(ref m_PongTexture, in descriptor3, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_PongTexture");
			PostProcessUtils.SetSourceSize(cmd, m_Descriptor);
			cmd.SetGlobalVector(ShaderConstants._DownSampleScaleFactor, new global::UnityEngine.Vector4
			{
				x = 0.5f,
				y = 0.5f,
				z = 2f,
				w = 2f
			});
			int height3 = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height;
			cmd.SetGlobalVector(ShaderConstants._BokehConstants, new global::UnityEngine.Vector4
			{
				x = 1f / (float)height3 + 1f / (float)height3,
				y = 1f / (float)height3 + 1f / (float)height3 + (1f / (float)height3 + 1f / (float)height3)
			});
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, m_FullCoCTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, bokehDepthOfField, 0);
			cmd.SetGlobalTexture(value: m_FullCoCTexture.nameID, nameID: ShaderConstants._FullCoCTexture);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, m_PingTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, bokehDepthOfField, 1);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, m_PingTexture, m_PongTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, bokehDepthOfField, 2);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, m_PongTexture, m_PingTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, bokehDepthOfField, 3);
			cmd.SetGlobalTexture(value: m_PingTexture.nameID, nameID: ShaderConstants._DofTexture);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, bokehDepthOfField, 4);
		}

		private static float GetLensFlareLightAttenuation(global::UnityEngine.Light light, global::UnityEngine.Camera cam, global::UnityEngine.Vector3 wo)
		{
			if (light != null)
			{
				return light.type switch
				{
					global::UnityEngine.LightType.Directional => global::UnityEngine.Rendering.LensFlareCommonSRP.ShapeAttenuationDirLight(light.transform.forward, wo), 
					global::UnityEngine.LightType.Point => global::UnityEngine.Rendering.LensFlareCommonSRP.ShapeAttenuationPointLight(), 
					global::UnityEngine.LightType.Spot => global::UnityEngine.Rendering.LensFlareCommonSRP.ShapeAttenuationSpotConeLight(light.transform.forward, wo, light.spotAngle, light.innerSpotAngle / 180f), 
					_ => 1f, 
				};
			}
			return 1f;
		}

		private void LensFlareDataDrivenComputeOcclusion(global::UnityEngine.Camera camera, global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RenderTargetIdentifier source, bool usePanini, float paniniDistance, float paniniCropToFit)
		{
			global::UnityEngine.Matrix4x4 viewProjMatrix = global::UnityEngine.GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: true) * camera.worldToCameraMatrix;
			global::UnityEngine.Rendering.RTHandle depth = m_Depth;
			cmd.SetGlobalTexture(value: depth.nameID, name: depth.name);
			global::UnityEngine.Rendering.LensFlareCommonSRP.ComputeOcclusion(m_Materials.lensFlareDataDriven, camera, ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width, ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height, usePanini, paniniDistance, paniniCropToFit, isCameraRelative: true, camera.transform.position, viewProjMatrix, cmd, taaEnabled: false, hasCloudLayer: false, null, null, ShaderConstants._FlareOcclusionTex, -1, ShaderConstants._FlareOcclusionIndex, ShaderConstants._FlareTex, ShaderConstants._FlareColorValue, -1, ShaderConstants._FlareData0, ShaderConstants._FlareData1, ShaderConstants._FlareData2, ShaderConstants._FlareData3, ShaderConstants._FlareData4);
		}

		private void LensFlareDataDriven(global::UnityEngine.Camera camera, global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RenderTargetIdentifier source, bool usePanini, float paniniDistance, float paniniCropToFit)
		{
			global::UnityEngine.Rendering.LensFlareCommonSRP.DoLensFlareDataDrivenCommon(viewProjMatrix: global::UnityEngine.GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: true) * camera.worldToCameraMatrix, lensFlareShader: m_Materials.lensFlareDataDriven, cam: camera, cameraPositionWS: camera.transform.position, GetLensFlareLightAttenuation: (global::UnityEngine.Light light, global::UnityEngine.Camera cam, global::UnityEngine.Vector3 wo) => GetLensFlareLightAttenuation(light, cam, wo), usePanini: usePanini, paniniDistance: paniniDistance, paniniCropToFit: paniniCropToFit, isCameraRelative: true, _FlareOcclusionRemapTex: ShaderConstants._FlareOcclusionRemapTex, cmd: cmd, taaEnabled: false, hasCloudLayer: false, cloudOpacityTexture: null, sunOcclusionTexture: null, colorBuffer: source, _FlareOcclusionTex: ShaderConstants._FlareOcclusionTex, _FlareOcclusionIndex: ShaderConstants._FlareOcclusionIndex, _FlareTex: ShaderConstants._FlareTex, _FlareColorValue: ShaderConstants._FlareColorValue, _FlareCloudOpacity: 0, _FlareSunOcclusionTex: 0, _FlareData0: ShaderConstants._FlareData0, _FlareData1: ShaderConstants._FlareData1, _FlareData2: ShaderConstants._FlareData2, _FlareData3: ShaderConstants._FlareData3, _FlareData4: ShaderConstants._FlareData4, actualWidth: ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width, actualHeight: ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height, debugView: false);
		}

		internal static void UpdateMotionBlurMatrices(ref global::UnityEngine.Material material, global::UnityEngine.Camera camera, global::UnityEngine.Experimental.Rendering.XRPass xr)
		{
			if (!camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				return;
			}
			MotionVectorsPersistentData motionVectorsPersistentData = component.motionVectorsPersistentData;
			if (motionVectorsPersistentData == null)
			{
				return;
			}
			if (xr.enabled && xr.singlePassEnabled)
			{
				material.SetMatrixArray(values: motionVectorsPersistentData.previousViewProjectionStereo, nameID: k_ShaderPropertyId_PrevViewProjMStereo);
				material.SetMatrixArray(values: motionVectorsPersistentData.viewProjectionStereo, nameID: k_ShaderPropertyId_ViewProjMStereo);
				return;
			}
			int num;
			long num2;
			if (!xr.enabled)
			{
				num = 0;
				num2 = 0L;
			}
			else
			{
				num = xr.multipassId;
				num2 = num;
			}
			global::UnityEngine.Material material2 = material;
			global::UnityEngine.Matrix4x4[] previousViewProjectionStereo = motionVectorsPersistentData.previousViewProjectionStereo;
			if ((uint)num >= (uint)previousViewProjectionStereo.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			material2.SetMatrix(value: previousViewProjectionStereo[(nint)num2], nameID: k_ShaderPropertyId_PrevViewProjM);
			global::UnityEngine.Matrix4x4[] viewProjectionStereo = motionVectorsPersistentData.viewProjectionStereo;
			if ((uint)num >= (uint)viewProjectionStereo.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			material.SetMatrix(value: viewProjectionStereo[(nint)num2], nameID: k_ShaderPropertyId_ViewProjM);
		}

		private void DoMotionBlur(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, ref CameraData cameraData)
		{
			global::UnityEngine.Material cameraMotionBlur = m_Materials.cameraMotionBlur;
			global::UnityEngine.Camera camera = cameraData.camera;
			global::UnityEngine.Experimental.Rendering.XRPass xr = cameraData.xr;
			global::UnityEngine.Material material = cameraMotionBlur;
			UpdateMotionBlurMatrices(ref material, camera, xr);
			cameraMotionBlur.SetFloat("_Intensity", m_MotionBlur.intensity.value);
			cameraMotionBlur.SetFloat("_Clamp", m_MotionBlur.clamp.value);
			PostProcessUtils.SetSourceSize(cmd, m_Descriptor);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, cameraMotionBlur, (int)m_MotionBlur.quality.value);
		}

		private void DoPaniniProjection(global::UnityEngine.Camera camera, global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination)
		{
			float value = m_PaniniProjection.distance.value;
			global::UnityEngine.Vector2 vector = CalcViewExtents(camera);
			global::UnityEngine.Vector2 vector2 = CalcViewExtents(camera);
			float value2 = m_PaniniProjection.cropToFit.value;
			global::UnityEngine.Material paniniProjection = m_Materials.paniniProjection;
			int nameID = ShaderConstants._Params;
			global::UnityEngine.Vector4 value3 = new global::UnityEngine.Vector4
			{
				x = vector.x,
				y = vector.y,
				z = value
			};
			float num6;
			if (!(((!(vector2.x * (1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f)) * ((value + 1f) / (value + 1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f))) / vector.x < vector2.y * (1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f)) * ((value + 1f) / (value + 1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f))) / vector.y)) ? (vector2.y * (1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f)) * ((value + 1f) / (value + 1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f))) / vector.y) : (vector2.x * (1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f)) * ((value + 1f) / (value + 1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f))) / vector.x)) < 0f))
			{
				float num = ((!(vector2.x * (1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f)) * ((value + 1f) / (value + 1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f))) / vector.x < vector2.y * (1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f)) * ((value + 1f) / (value + 1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f))) / vector.y)) ? (vector2.y * (1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f)) * ((value + 1f) / (value + 1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f))) / vector.y) : (vector2.x * (1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f)) * ((value + 1f) / (value + 1f / (float)global::System.Math.Sqrt(vector2.x * vector2.x + 1f))) / vector.x));
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))))) + -1f;
			}
			else
			{
				num6 = -1f;
			}
			float num11;
			if (!(value2 < 0f))
			{
				float num7 = 1f;
				float num8 = value2;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
			}
			else
			{
				num11 = 0f;
			}
			value3.w = num6 * num11 + 1f;
			paniniProjection.SetVector(nameID, value3);
			paniniProjection.EnableKeyword((!(1f - global::System.Math.Abs(value) > float.Epsilon)) ? "_UNIT_DISTANCE" : "_GENERIC");
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, paniniProjection, 0);
		}

		private global::UnityEngine.Vector2 CalcViewExtents(global::UnityEngine.Camera camera)
		{
			float fieldOfView = camera.fieldOfView;
			int width = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height;
			float num = global::ReSekai.Decompiler.NativeImports.tanf(fieldOfView * ((float)3.141592653589793 / 180f) * 0.5f);
			return new global::UnityEngine.Vector2
			{
				x = num * ((float)width / (float)height),
				y = num
			};
		}

		private global::UnityEngine.Vector2 CalcCropExtents(global::UnityEngine.Camera camera, float d)
		{
			global::UnityEngine.Vector2 vector = CalcViewExtents(camera);
			return new global::UnityEngine.Vector2
			{
				x = vector.x * (1f / (float)global::System.Math.Sqrt(vector.x * vector.x + 1f)) * ((d + 1f) / (1f / (float)global::System.Math.Sqrt(vector.x * vector.x + 1f) + d)),
				y = vector.y * (1f / (float)global::System.Math.Sqrt(vector.x * vector.x + 1f)) * ((d + 1f) / (1f / (float)global::System.Math.Sqrt(vector.x * vector.x + 1f) + d))
			};
		}

		private void SetupBloom(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Material uberMaterial)
		{
			int num = m_Bloom.downscale.value switch
			{
				BloomDownscaleMode.Quarter => 2, 
				BloomDownscaleMode.Half => 1, 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			};
			int width = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height;
			double num2 = global::System.Math.Log((float)((width >> num <= height >> num) ? (height >> num) : (width >> num)), 2.0);
			int value = m_Bloom.maxIterations.value;
			float value2 = m_Bloom.clamp.value;
			float num3 = global::UnityEngine.Mathf.GammaToLinearSpace(m_Bloom.threshold.value);
			float value3 = m_Bloom.scatter.value;
			global::UnityEngine.Material bloom = m_Materials.bloom;
			int nameID = ShaderConstants._Params;
			global::UnityEngine.Vector4 value4 = default;
			float x;
			if (!(value3 < 0f))
			{
				float num4 = 1f;
				float num5 = value3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				x = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5)))))) * 0.9f + 0.05f;
			}
			else
			{
				x = 0.05f;
			}
			value4.x = x;
			value4.y = value2;
			value4.z = num3;
			value4.w = num3 * 0.5f;
			bloom.SetVector(nameID, value4);
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(bloom, "_BLOOM_HQ", m_Bloom.highQualityFiltering.value);
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(bloom, "_USE_RGBM", m_UseRGBM);
			global::UnityEngine.RenderTextureDescriptor compatibleDescriptor = GetCompatibleDescriptor(width >> num, height >> num, m_DefaultHDRFormat);
			int num8;
			if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
			{
				num8 = int.MinValue;
			}
			else
			{
				float num9 = (float)global::System.Math.Floor((float)num2 + -1f);
				num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
			}
			int num12;
			if (num8 >= 1)
			{
				int num10;
				if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num10 = int.MinValue;
				}
				else
				{
					float num11 = (float)global::System.Math.Floor((float)num2 + -1f);
					num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
				}
				if (num10 > value)
				{
					num12 = value;
				}
				else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num12 = int.MinValue;
				}
				else
				{
					float num13 = (float)global::System.Math.Floor((float)num2 + -1f);
					num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
				}
			}
			else
			{
				num12 = 1;
			}
			if (num12 >= 1)
			{
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = compatibleDescriptor;
				int width2 = compatibleDescriptor.width;
				int num14 = compatibleDescriptor.height;
				int num15 = width2;
				global::UnityEngine.RenderTextureDescriptor descriptor = renderTextureDescriptor;
				int num16 = 0;
				long num17 = 0L;
				while (true)
				{
					int num18 = (int)((uint)num14 >> 1 << 1) >> 1;
					int num19 = (int)((uint)num15 >> 1 << 1) >> 1;
					global::UnityEngine.Rendering.RTHandle[] bloomMipUp = m_BloomMipUp;
					string name = bloomMipUp[(nint)num17].name;
					if ((uint)num16 >= (uint)bloomMipUp.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					bool flag = RenderingUtils.ReAllocateIfNeeded(ref bloomMipUp[(nint)num17], (global::UnityEngine.RenderTextureDescriptor)descriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name);
					global::UnityEngine.Rendering.RTHandle[] bloomMipDown = m_BloomMipDown;
					bool flag2 = RenderingUtils.ReAllocateIfNeeded(name: bloomMipDown[(nint)num17].name, handle: ref bloomMipDown[(nint)num17], descriptor: in descriptor, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = compatibleDescriptor;
					renderTextureDescriptor2.width = ((num19 <= 1) ? 1 : num19);
					renderTextureDescriptor2.height = ((num18 <= 1) ? 1 : num18);
					int num20;
					if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
					{
						num20 = int.MinValue;
					}
					else
					{
						float num21 = (float)global::System.Math.Floor((float)num2 + -1f);
						num20 = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
					}
					int num24;
					if (num20 >= 1)
					{
						int num22;
						if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num22 = int.MinValue;
						}
						else
						{
							float num23 = (float)global::System.Math.Floor((float)num2 + -1f);
							num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
						}
						if (num22 > value)
						{
							num24 = value;
						}
						else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num24 = int.MinValue;
						}
						else
						{
							float num25 = (float)global::System.Math.Floor((float)num2 + -1f);
							num24 = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
						}
					}
					else
					{
						num24 = 1;
					}
					if (num24 == num16 + 1)
					{
						break;
					}
					ulong num26 = (uint)(num16 + 1);
					int num27 = num16 + 1;
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
					int num28 = ((num19 <= 1) ? 1 : num19);
					num14 = ((num18 <= 1) ? 1 : num18);
					num15 = num28;
					descriptor = renderTextureDescriptor3;
					num16 = num27;
					num17 = (long)num26;
				}
			}
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, m_BloomMipDown[0], global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, bloom, 0);
			global::UnityEngine.Rendering.RTHandle[] bloomMipDown2 = m_BloomMipDown;
			if (bloomMipDown2.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num29;
			if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
			{
				num29 = int.MinValue;
			}
			else
			{
				float num30 = (float)global::System.Math.Floor((float)num2 + -1f);
				num29 = ((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0);
			}
			int num33;
			if (num29 >= 1)
			{
				int num31;
				if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num31 = int.MinValue;
				}
				else
				{
					float num32 = (float)global::System.Math.Floor((float)num2 + -1f);
					num31 = ((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0);
				}
				if (num31 > value)
				{
					num33 = value;
				}
				else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num33 = int.MinValue;
				}
				else
				{
					float num34 = (float)global::System.Math.Floor((float)num2 + -1f);
					num33 = ((num34 == num34) ? ((!(num34 < 2.1474836E+09f)) ? int.MaxValue : ((num34 > -2.1474836E+09f) ? ((int)num34) : int.MinValue)) : 0);
				}
			}
			else
			{
				num33 = 1;
			}
			if (num33 >= 2)
			{
				global::UnityEngine.Rendering.RTHandle[] bloomMipUp2 = m_BloomMipUp;
				if (1u >= (uint)bloomMipUp2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RTHandle source2 = bloomMipDown2[0];
				global::UnityEngine.Rendering.RTHandle destination = bloomMipUp2[1];
				long num35 = 1L;
				long num36 = 0L;
				while (true)
				{
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source2, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, bloom, 1);
					global::UnityEngine.Rendering.RTHandle[] bloomMipUp3 = m_BloomMipUp;
					if ((uint)num35 >= (uint)bloomMipUp3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Rendering.RTHandle[] bloomMipDown3 = m_BloomMipDown;
					if ((uint)num35 >= (uint)bloomMipDown3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, bloomMipUp3[(nint)(num36 + 1L)], bloomMipDown3[(nint)(num36 + 1L)], global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, bloom, 2);
					global::UnityEngine.Rendering.RTHandle[] bloomMipDown4 = m_BloomMipDown;
					if ((uint)num35 >= (uint)bloomMipDown4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num37;
					if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
					{
						num37 = int.MinValue;
					}
					else
					{
						float num38 = (float)global::System.Math.Floor((float)num2 + -1f);
						num37 = ((num38 == num38) ? ((!(num38 < 2.1474836E+09f)) ? int.MaxValue : ((num38 > -2.1474836E+09f) ? ((int)num38) : int.MinValue)) : 0);
					}
					long num41;
					if (num37 >= 1)
					{
						int num39;
						if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num39 = int.MinValue;
						}
						else
						{
							float num40 = (float)global::System.Math.Floor((float)num2 + -1f);
							num39 = ((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0);
						}
						if (num39 > value)
						{
							num41 = (uint)value;
						}
						else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num41 = 2147483648L;
						}
						else
						{
							float num42 = (float)global::System.Math.Floor((float)num2 + -1f);
							num41 = (uint)((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0);
						}
					}
					else
					{
						num41 = 1L;
					}
					if (num41 == num35 + 1L)
					{
						break;
					}
					global::UnityEngine.Rendering.RTHandle[] bloomMipUp4 = m_BloomMipUp;
					if ((uint)(num35 + 1L) >= (uint)bloomMipUp4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					source2 = bloomMipDown4[(nint)(num36 + 1L)];
					destination = bloomMipUp4[(nint)(num36 + 2L)];
					num35++;
					num36++;
				}
			}
			int num43;
			if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
			{
				num43 = int.MinValue;
			}
			else
			{
				float num44 = (float)global::System.Math.Floor((float)num2 + -1f);
				num43 = ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0);
			}
			int num47;
			if (num43 >= 1)
			{
				int num45;
				if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num45 = int.MinValue;
				}
				else
				{
					float num46 = (float)global::System.Math.Floor((float)num2 + -1f);
					num45 = ((num46 == num46) ? ((!(num46 < 2.1474836E+09f)) ? int.MaxValue : ((num46 > -2.1474836E+09f) ? ((int)num46) : int.MinValue)) : 0);
				}
				if (num45 > value)
				{
					num47 = value;
				}
				else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num47 = int.MinValue;
				}
				else
				{
					float num48 = (float)global::System.Math.Floor((float)num2 + -1f);
					num47 = ((num48 == num48) ? ((!(num48 < 2.1474836E+09f)) ? int.MaxValue : ((num48 > -2.1474836E+09f) ? ((int)num48) : int.MinValue)) : 0);
				}
			}
			else
			{
				num47 = 1;
			}
			if (num47 + -2 >= 0)
			{
				int num49;
				if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num49 = int.MinValue;
				}
				else
				{
					float num50 = (float)global::System.Math.Floor((float)num2 + -1f);
					num49 = ((num50 == num50) ? ((!(num50 < 2.1474836E+09f)) ? int.MaxValue : ((num50 > -2.1474836E+09f) ? ((int)num50) : int.MinValue)) : 0);
				}
				int num53;
				if (num49 >= 1)
				{
					int num51;
					if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
					{
						num51 = int.MinValue;
					}
					else
					{
						float num52 = (float)global::System.Math.Floor((float)num2 + -1f);
						num51 = ((num52 == num52) ? ((!(num52 < 2.1474836E+09f)) ? int.MaxValue : ((num52 > -2.1474836E+09f) ? ((int)num52) : int.MinValue)) : 0);
					}
					if (num51 > value)
					{
						num53 = value;
					}
					else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
					{
						num53 = int.MinValue;
					}
					else
					{
						float num54 = (float)global::System.Math.Floor((float)num2 + -1f);
						num53 = ((num54 == num54) ? ((!(num54 < 2.1474836E+09f)) ? int.MaxValue : ((num54 > -2.1474836E+09f) ? ((int)num54) : int.MinValue)) : 0);
					}
				}
				else
				{
					num53 = 1;
				}
				long num55 = (long)(uint)(num53 + -2) + 4L;
				int num56;
				if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num56 = int.MinValue;
				}
				else
				{
					float num57 = (float)global::System.Math.Floor((float)num2 + -1f);
					num56 = ((num57 == num57) ? ((!(num57 < 2.1474836E+09f)) ? int.MaxValue : ((num57 > -2.1474836E+09f) ? ((int)num57) : int.MinValue)) : 0);
				}
				int num60;
				if (num56 >= 1)
				{
					int num58;
					if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
					{
						num58 = int.MinValue;
					}
					else
					{
						float num59 = (float)global::System.Math.Floor((float)num2 + -1f);
						num58 = ((num59 == num59) ? ((!(num59 < 2.1474836E+09f)) ? int.MaxValue : ((num59 > -2.1474836E+09f) ? ((int)num59) : int.MinValue)) : 0);
					}
					if (num58 > value)
					{
						num60 = value;
					}
					else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
					{
						num60 = int.MinValue;
					}
					else
					{
						float num61 = (float)global::System.Math.Floor((float)num2 + -1f);
						num60 = ((num61 == num61) ? ((!(num61 < 2.1474836E+09f)) ? int.MaxValue : ((num61 > -2.1474836E+09f) ? ((int)num61) : int.MinValue)) : 0);
					}
				}
				else
				{
					num60 = 1;
				}
				int num62 = num60 + -1;
				long num63 = num55;
				long num64 = 0L;
				while (true)
				{
					global::UnityEngine.Rendering.RTHandle rTHandle;
					global::UnityEngine.Rendering.RTHandle source3;
					global::UnityEngine.Rendering.RTHandle destination2;
					if (num64 != 0L)
					{
						global::UnityEngine.Rendering.RTHandle[] bloomMipUp5 = m_BloomMipUp;
						if ((uint)(num63 + -3L) >= (uint)bloomMipUp5.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Rendering.RTHandle[] bloomMipDown5 = m_BloomMipDown;
						if ((uint)(num63 + -4L) >= (uint)bloomMipDown5.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Rendering.RTHandle[] bloomMipUp6 = m_BloomMipUp;
						if ((uint)(num63 + -4L) >= (uint)bloomMipUp6.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						rTHandle = bloomMipUp5[num62];
						source3 = bloomMipDown5[(nint)(num63 + -4L)];
						destination2 = bloomMipUp6[(nint)(num63 + -4L)];
					}
					else
					{
						global::UnityEngine.Rendering.RTHandle[] bloomMipDown6 = m_BloomMipDown;
						int num65 = bloomMipDown6.Length;
						int num66;
						if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num66 = int.MinValue;
						}
						else
						{
							float num67 = (float)global::System.Math.Floor((float)num2 + -1f);
							num66 = ((num67 == num67) ? ((!(num67 < 2.1474836E+09f)) ? int.MaxValue : ((num67 > -2.1474836E+09f) ? ((int)num67) : int.MinValue)) : 0);
						}
						int num70;
						if (num66 >= 1)
						{
							int num68;
							if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
							{
								num68 = int.MinValue;
							}
							else
							{
								float num69 = (float)global::System.Math.Floor((float)num2 + -1f);
								num68 = ((num69 == num69) ? ((!(num69 < 2.1474836E+09f)) ? int.MaxValue : ((num69 > -2.1474836E+09f) ? ((int)num69) : int.MinValue)) : 0);
							}
							if (num68 > value)
							{
								num70 = value;
							}
							else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
							{
								num70 = int.MinValue;
							}
							else
							{
								float num71 = (float)global::System.Math.Floor((float)num2 + -1f);
								num70 = ((num71 == num71) ? ((!(num71 < 2.1474836E+09f)) ? int.MaxValue : ((num71 > -2.1474836E+09f) ? ((int)num71) : int.MinValue)) : 0);
							}
						}
						else
						{
							num70 = 1;
						}
						if ((uint)((long)(uint)(num70 + -2) + 1L) >= (uint)num65)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num63 + -4L) >= (uint)bloomMipDown6.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Rendering.RTHandle[] bloomMipUp7 = m_BloomMipUp;
						if ((uint)(num63 + -4L) >= (uint)bloomMipUp7.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num72;
						if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num72 = int.MinValue;
						}
						else
						{
							float num73 = (float)global::System.Math.Floor((float)num2 + -1f);
							num72 = ((num73 == num73) ? ((!(num73 < 2.1474836E+09f)) ? int.MaxValue : ((num73 > -2.1474836E+09f) ? ((int)num73) : int.MinValue)) : 0);
						}
						int num76;
						if (num72 >= 1)
						{
							int num74;
							if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
							{
								num74 = int.MinValue;
							}
							else
							{
								float num75 = (float)global::System.Math.Floor((float)num2 + -1f);
								num74 = ((num75 == num75) ? ((!(num75 < 2.1474836E+09f)) ? int.MaxValue : ((num75 > -2.1474836E+09f) ? ((int)num75) : int.MinValue)) : 0);
							}
							if (num74 > value)
							{
								num76 = value;
							}
							else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
							{
								num76 = int.MinValue;
							}
							else
							{
								float num77 = (float)global::System.Math.Floor((float)num2 + -1f);
								num76 = ((num77 == num77) ? ((!(num77 < 2.1474836E+09f)) ? int.MaxValue : ((num77 > -2.1474836E+09f) ? ((int)num77) : int.MinValue)) : 0);
							}
						}
						else
						{
							num76 = 1;
						}
						rTHandle = bloomMipDown6[num76 + -1];
						source3 = bloomMipDown6[(nint)(num63 + -4L)];
						destination2 = bloomMipUp7[(nint)(num63 + -4L)];
					}
					cmd.SetGlobalTexture(ShaderConstants._SourceTexLowMip, rTHandle);
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source3, destination2, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, bloom, 3);
					if (num63 + -4L <= 0L)
					{
						break;
					}
					num64++;
					num63 += -1L;
					num62 += -1;
				}
			}
			global::UnityEngine.Color value5 = m_Bloom.tint.value;
			float num78 = global::UnityEngine.Mathf.GammaToLinearSpace(value5.r);
			float num79 = global::UnityEngine.Mathf.GammaToLinearSpace(value5.g);
			float num80 = global::UnityEngine.Mathf.GammaToLinearSpace(value5.b);
			float num81 = global::UnityEngine.Rendering.ColorUtils.Luminance(new global::UnityEngine.Color
			{
				r = num78,
				g = num79,
				b = num80,
				a = value5.a
			});
			float y;
			float z;
			float w;
			if (num81 > 0f)
			{
				y = 1f / num81 * num78;
				z = 1f / num81 * num79;
				w = 1f / num81 * num80;
			}
			else
			{
				y = 1f;
				z = 1f;
				w = 1f;
			}
			float value6 = m_Bloom.intensity.value;
			uberMaterial.SetVector(ShaderConstants._Bloom_Params, new global::UnityEngine.Vector4
			{
				x = value6,
				y = y,
				z = z,
				w = w
			});
			uberMaterial.SetFloat(ShaderConstants._Bloom_RGBM, m_UseRGBM ? 1f : 0f);
			cmd.SetGlobalTexture(ShaderConstants._Bloom_Texture, m_BloomMipUp[0]);
			int width3;
			int height2;
			Bloom bloom2;
			global::UnityEngine.Texture texture;
			if (m_Bloom.dirtTexture.value == null)
			{
				global::UnityEngine.Texture2D blackTexture = global::UnityEngine.Texture2D.blackTexture;
				width3 = blackTexture.width;
				height2 = blackTexture.height;
				bloom2 = m_Bloom;
				texture = blackTexture;
			}
			else
			{
				texture = m_Bloom.dirtTexture.value;
				width3 = texture.width;
				height2 = texture.height;
				bloom2 = m_Bloom;
			}
			global::UnityEngine.Rendering.MinFloatParameter dirtIntensity = bloom2.dirtIntensity;
			int width4 = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width;
			int height3 = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height;
			float value7 = dirtIntensity.value;
			float x2;
			float z2;
			float y2;
			float w2;
			if ((float)width3 / (float)height2 > (float)width4 / (float)height3)
			{
				x2 = (float)width4 / (float)height3 / ((float)width3 / (float)height2);
				z2 = (1f - (float)width4 / (float)height3 / ((float)width3 / (float)height2)) * 0.5f;
				y2 = 1f;
				w2 = 0f;
			}
			else if ((float)width4 / (float)height3 > (float)width3 / (float)height2)
			{
				x2 = 1f;
				y2 = (float)width3 / (float)height2 / ((float)width4 / (float)height3);
				z2 = 0f;
				w2 = (1f - (float)width3 / (float)height2 / ((float)width4 / (float)height3)) * 0.5f;
			}
			else
			{
				x2 = 1f;
				z2 = 0f;
				y2 = 1f;
				w2 = 0f;
			}
			uberMaterial.SetVector(ShaderConstants._LensDirt_Params, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y2,
				z = z2,
				w = w2
			});
			uberMaterial.SetFloat(ShaderConstants._LensDirt_Intensity, value7);
			uberMaterial.SetTexture(ShaderConstants._LensDirt_Texture, texture);
			bool value8 = m_Bloom.highQualityFiltering.value;
			uberMaterial.EnableKeyword((value7 > 0f) ? ((!value8) ? "_BLOOM_LQ_DIRT" : "_BLOOM_HQ_DIRT") : ((!value8) ? "_BLOOM_LQ" : "_BLOOM_HQ"));
		}

		private void SetupLensDistortion(global::UnityEngine.Material material, bool isSceneView)
		{
			float value = m_LensDistortion.intensity.value;
			float num = global::System.Math.Abs(value * 100f);
			float num2 = 1f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			float num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))))) * 1.6f;
			float num7 = 160f;
			float num8 = num6;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			float num11 = global::ReSekai.Decompiler.NativeImports.tanf(((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8)))))) * ((float)3.141592653589793 / 180f) * 0.5f);
			global::UnityEngine.Vector2 value2 = m_LensDistortion.center.value;
			global::UnityEngine.Rendering.ClampedFloatParameter xMultiplier = m_LensDistortion.xMultiplier;
			float x = global::UnityEngine.Vector2.one.x;
			float y = global::UnityEngine.Vector2.one.y;
			float value3 = xMultiplier.value;
			float value4 = m_LensDistortion.yMultiplier.value;
			float value5 = m_LensDistortion.intensity.value;
			float value6 = m_LensDistortion.scale.value;
			float value7 = m_LensDistortion.intensity.value;
			int distortion_Params = ShaderConstants._Distortion_Params1;
			global::UnityEngine.Vector4 value8 = new global::UnityEngine.Vector4
			{
				x = value2.x + value2.x - x,
				y = value2.y + value2.y - y
			};
			float num12 = 0.0001f;
			float num13 = value3;
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
			uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			value8.z = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : ((!(num13 > num12)) ? num12 : num13))))));
			float num16 = 0.0001f;
			float num17 = value4;
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
			uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			value8.w = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : ((!(num17 > num16)) ? num16 : num17))))));
			material.SetVector(distortion_Params, value8);
			int distortion_Params2 = ShaderConstants._Distortion_Params2;
			global::UnityEngine.Vector4 value9 = default;
			float x2;
			if (!(value5 >= 0f))
			{
				float num20 = global::System.Math.Abs(value * 100f);
				float num21 = 1f;
				float num22 = num20;
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				float num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 & num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num24)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : ((!(num22 > num21)) ? num21 : num22)))))) * 1.6f;
				float num26 = 160f;
				float num27 = num25;
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
				x2 = 1f / (((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27)))))) * ((float)3.141592653589793 / 180f));
			}
			else
			{
				float num30 = global::System.Math.Abs(value * 100f);
				float num31 = 1f;
				float num32 = num30;
				uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
				uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
				float num35 = ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 & num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num34)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num33)) : ((!(num32 > num31)) ? num31 : num32)))))) * 1.6f;
				float num36 = 160f;
				float num37 = num35;
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
				uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				x2 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 < num36)) ? num36 : num37)))))) * ((float)3.141592653589793 / 180f);
			}
			value9.x = x2;
			value9.y = num11 + num11;
			value9.z = 1f / value6;
			value9.w = value7 * 100f;
			material.SetVector(distortion_Params2, value9);
			if (m_LensDistortion.IsActive() && !isSceneView)
			{
				material.EnableKeyword("_DISTORTION");
			}
		}

		private void SetupChromaticAberration(global::UnityEngine.Material material)
		{
			material.SetFloat(ShaderConstants._Chroma_Params, m_ChromaticAberration.intensity.value * 0.05f);
			if (m_ChromaticAberration.intensity.value > 0f)
			{
				material.EnableKeyword("_CHROMATIC_ABERRATION");
			}
		}

		private void SetupVignette(global::UnityEngine.Material material, global::UnityEngine.Experimental.Rendering.XRPass xrPass)
		{
			global::UnityEngine.Color value = m_Vignette.color.value;
			global::UnityEngine.Vector2 value2 = m_Vignette.center.value;
			int width = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).height;
			float y;
			float x2;
			if (xrPass == null)
			{
				float x = value2.x;
				y = value2.y;
				x2 = x;
			}
			else if (!xrPass.enabled)
			{
				float x3 = value2.x;
				y = value2.y;
				x2 = x3;
			}
			else if (xrPass.singlePassEnabled)
			{
				material.SetVector(ShaderConstants._Vignette_ParamsXR, xrPass.ApplyXRViewCenterOffset(value2));
				float x4 = value2.x;
				y = value2.y;
				x2 = x4;
			}
			else
			{
				global::UnityEngine.Vector4 vector = xrPass.ApplyXRViewCenterOffset(value2);
				float x5 = vector.x;
				y = vector.y;
				x2 = x5;
			}
			bool value3 = m_Vignette.rounded.value;
			float value4 = m_Vignette.intensity.value;
			float value5 = m_Vignette.smoothness.value;
			material.SetVector(ShaderConstants._Vignette_Params1, new global::UnityEngine.Vector4
			{
				x = value.r,
				y = value.g,
				z = value.b,
				w = ((!value3) ? 1f : ((float)width / (float)height))
			});
			material.SetVector(ShaderConstants._Vignette_Params2, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y,
				z = value4 * 3f,
				w = value5 * 5f
			});
		}

		private void SetupColorGrading(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData, global::UnityEngine.Material material)
		{
			global::UnityEngine.Rendering.FloatParameter postExposure = m_ColorAdjustments.postExposure;
			ColorGradingMode gradingMode = renderingData.postProcessingData.gradingMode;
			int lutSize = renderingData.postProcessingData.lutSize;
			float w = global::ReSekai.Decompiler.NativeImports.exp2f(postExposure.value);
			cmd.SetGlobalTexture(value: m_InternalLut.nameID, nameID: ShaderConstants._InternalLut);
			material.SetVector(ShaderConstants._Lut_Params, new global::UnityEngine.Vector4
			{
				x = 1f / (float)(lutSize * lutSize),
				y = 1f / (float)lutSize,
				z = (float)lutSize + -1f,
				w = w
			});
			material.SetTexture(ShaderConstants._UserLut, m_ColorLookup.texture.value);
			ColorLookup colorLookup = m_ColorLookup;
			int userLut_Params = ShaderConstants._UserLut_Params;
			float w2;
			float x;
			float y;
			float z;
			if (colorLookup.IsActive())
			{
				int width = m_ColorLookup.texture.value.width;
				int height = m_ColorLookup.texture.value.height;
				int height2 = m_ColorLookup.texture.value.height;
				w2 = m_ColorLookup.contribution.value;
				x = 1f / (float)width;
				y = 1f / (float)height;
				z = (float)height2 + -1f;
			}
			else
			{
				x = global::UnityEngine.Vector4.zero.x;
				y = global::UnityEngine.Vector4.zero.y;
				z = global::UnityEngine.Vector4.zero.z;
				w2 = global::UnityEngine.Vector4.zero.w;
			}
			material.SetVector(userLut_Params, new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w2
			});
			if (gradingMode != ColorGradingMode.HighDynamicRange)
			{
				switch (m_Tonemapping.mode.value)
				{
				case TonemappingMode.ACES:
					material.EnableKeyword("_TONEMAP_ACES");
					break;
				case TonemappingMode.Neutral:
					material.EnableKeyword("_TONEMAP_NEUTRAL");
					break;
				}
			}
			else
			{
				material.EnableKeyword("_HDR_GRADING");
			}
		}

		private void SetupGrain(ref CameraData cameraData, global::UnityEngine.Material material)
		{
			if (!m_HasFinalPass && m_FilmGrain.IsActive())
			{
				material.EnableKeyword("_FILM_GRAIN");
				PostProcessUtils.ConfigureFilmGrain(m_Data, m_FilmGrain, cameraData.pixelWidth, cameraData.pixelHeight, material);
			}
		}

		private void SetupDithering(ref CameraData cameraData, global::UnityEngine.Material material)
		{
			if (!m_HasFinalPass && cameraData.isDitheringEnabled)
			{
				material.EnableKeyword("_DITHERING");
				m_DitheringTextureIndex = PostProcessUtils.ConfigureDithering(m_Data, m_DitheringTextureIndex, cameraData.pixelWidth, cameraData.pixelHeight, material);
			}
		}

		private void SetupHDROutput(global::UnityEngine.Rendering.HDROutputUtils.HDRDisplayInformation hdrDisplayInformation, global::UnityEngine.ColorGamut hdrDisplayColorGamut, global::UnityEngine.Material material, global::UnityEngine.Rendering.HDROutputUtils.Operation hdrOperations)
		{
			UniversalRenderPipeline.GetHDROutputLuminanceParameters(hdrDisplayInformation, hdrDisplayColorGamut, m_Tonemapping, out var hdrOutputParameters);
			material.SetVector(ShaderPropertyId.hdrOutputLuminanceParams, hdrOutputParameters);
			global::UnityEngine.Rendering.HDROutputUtils.ConfigureHDROutput(material, hdrDisplayColorGamut, hdrOperations);
		}

		private void RenderFinalPass(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData)
		{
			global::UnityEngine.Material finalPass = m_Materials.finalPass;
			finalPass.shaderKeywords = null;
			PostProcessUtils.SetSourceSize(cmd, renderingData.cameraData.cameraTargetDescriptor);
			SetupGrain(ref renderingData.cameraData, finalPass);
			SetupDithering(ref renderingData.cameraData, finalPass);
			if (renderingData.cameraData.requireSrgbConversion && m_EnableColorEncodingIfNeeded)
			{
				finalPass.EnableKeyword("_LINEAR_TO_SRGB_CONVERSION");
			}
			bool flag;
			int num;
			if (renderingData.cameraData.isHDROutputActive)
			{
				if (renderingData.cameraData.captureActions != null)
				{
					flag = false;
					num = 0;
				}
				else
				{
					SetupHDROutput(renderingData.cameraData.hdrDisplayInformation, renderingData.cameraData.hdrDisplayColorGamut, finalPass, (global::UnityEngine.Rendering.HDROutputUtils.Operation)(((renderingData.cameraData.postProcessEnabled ? 1 : 0) ^ 1) | (int)((m_EnableColorEncodingIfNeeded ? 1u : 0u) << 1)));
					flag = true;
					num = 1;
				}
			}
			else
			{
				flag = false;
				num = 0;
			}
			DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
			int num2 = ((activeDebugHandler != null && activeDebugHandler.WriteToDebugScreenTexture(ref renderingData.cameraData)) ? 1 : 0);
			if (m_UseSwapBuffer)
			{
				m_Source = renderingData.cameraData.renderer.GetCameraColorBackBuffer(cmd);
			}
			ImageScalingMode imageScalingMode = renderingData.cameraData.imageScalingMode;
			bool isDefaultViewport = renderingData.cameraData.isDefaultViewport;
			bool flag2;
			int num4;
			if (imageScalingMode == ImageScalingMode.Upscaling)
			{
				ImageUpscalingFilter upscalingFilter = renderingData.cameraData.upscalingFilter;
				uint num3 = ((upscalingFilter == ImageUpscalingFilter.FSR) ? 1u : 0u) & 1u;
				flag2 = upscalingFilter == ImageUpscalingFilter.FSR;
				num4 = (int)num3;
			}
			else
			{
				num4 = 0;
				flag2 = false;
			}
			global::UnityEngine.Rendering.RTHandle source = m_Source;
			AntialiasingMode antialiasing = renderingData.cameraData.antialiasing;
			int num5 = (renderingData.cameraData.IsTemporalAAEnabled() ? ((renderingData.cameraData.taaSettings.contrastAdaptiveSharpening > 0f) ? (num4 ^ 1) : 0) : 0);
			if (renderingData.cameraData.imageScalingMode != ImageScalingMode.None)
			{
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor.msaaSamples = 1;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
				renderTextureDescriptor.depthBufferBits = 0;
				if (!flag)
				{
					renderTextureDescriptor.graphicsFormat = UniversalRenderPipeline.MakeUnormRenderTextureGraphicsFormat();
				}
				m_Materials.scalingSetup.shaderKeywords = null;
				if ((num4 | (((antialiasing == AntialiasingMode.FastApproximateAntialiasing) ? 1 : 0) & 1)) != 0)
				{
					if (num != 0)
					{
						SetupHDROutput(renderingData.cameraData.hdrDisplayInformation, renderingData.cameraData.hdrDisplayColorGamut, m_Materials.scalingSetup, global::UnityEngine.Rendering.HDROutputUtils.Operation.None);
					}
					if (!flag2 || antialiasing != AntialiasingMode.FastApproximateAntialiasing)
					{
						if (antialiasing == AntialiasingMode.FastApproximateAntialiasing)
						{
							m_Materials.scalingSetup.EnableKeyword("_FXAA");
						}
						else if (num4 != 0)
						{
							m_Materials.scalingSetup.EnableKeyword("_GAMMA_20");
						}
					}
					else
					{
						m_Materials.scalingSetup.EnableKeyword("_FXAA_AND_GAMMA_20");
					}
					bool flag3 = RenderingUtils.ReAllocateIfNeeded(ref m_ScalingSetupTarget, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_ScalingSetupTexture");
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, m_Source, m_ScalingSetupTarget, (global::UnityEngine.Rendering.RenderBufferLoadAction)((isDefaultViewport ? 1u : 0u) << 1), global::UnityEngine.Rendering.RenderBufferStoreAction.Store, m_Materials.scalingSetup, 0);
					source = m_ScalingSetupTarget;
				}
				ImageScalingMode imageScalingMode2 = renderingData.cameraData.imageScalingMode;
				if (imageScalingMode2 == ImageScalingMode.Upscaling)
				{
					ImageUpscalingFilter upscalingFilter2 = renderingData.cameraData.upscalingFilter;
					if (upscalingFilter2 != ImageUpscalingFilter.Point)
					{
						if (upscalingFilter2 == ImageUpscalingFilter.FSR)
						{
							m_Materials.easu.shaderKeywords = null;
							int pixelWidth = renderingData.cameraData.pixelWidth;
							int pixelHeight = renderingData.cameraData.pixelHeight;
							global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
							renderTextureDescriptor2.width = pixelWidth;
							renderTextureDescriptor2.height = pixelHeight;
							bool flag4 = RenderingUtils.ReAllocateIfNeeded(ref m_UpscaledTarget, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor2, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_UpscaledTexture");
							int width = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width;
							int height = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height;
							int pixelWidth2 = renderingData.cameraData.pixelWidth;
							int pixelHeight2 = renderingData.cameraData.pixelHeight;
							global::UnityEngine.Rendering.FSRUtils.SetEasuConstants(cmd, new global::UnityEngine.Vector2
							{
								x = width,
								y = height
							}, new global::UnityEngine.Vector2
							{
								x = width,
								y = height
							}, new global::UnityEngine.Vector2
							{
								x = pixelWidth2,
								y = pixelHeight2
							});
							global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, m_UpscaledTarget, (global::UnityEngine.Rendering.RenderBufferLoadAction)((isDefaultViewport ? 1u : 0u) << 1), global::UnityEngine.Rendering.RenderBufferStoreAction.Store, m_Materials.easu, 0);
							float fsrSharpness = renderingData.cameraData.fsrSharpness;
							if (fsrSharpness > 0f)
							{
								bool fsrOverrideSharpness = renderingData.cameraData.fsrOverrideSharpness;
								finalPass.EnableKeyword((num == 0) ? "_RCAS" : "_EASU_RCAS_AND_HDR_INPUT");
								global::UnityEngine.Rendering.FSRUtils.SetRcasConstantsLinear(cmd, fsrOverrideSharpness ? fsrSharpness : 0.92f);
							}
							source = m_UpscaledTarget;
							global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor;
							desc.width = pixelWidth;
							desc.height = pixelHeight;
							PostProcessUtils.SetSourceSize(cmd, desc);
							goto IL_0b50;
						}
						if (num5 != 0)
						{
							goto IL_0b75;
						}
					}
					else
					{
						if (num5 != 0)
						{
							num5 = ((num5 != 0) ? 1 : 0) & 1;
							goto IL_0b50;
						}
						finalPass.EnableKeyword("_POINT_SAMPLING");
					}
				}
				else if (num5 != 0 && imageScalingMode2 != ImageScalingMode.Downscaling)
				{
					goto IL_0b75;
				}
			}
			else
			{
				if (antialiasing != AntialiasingMode.FastApproximateAntialiasing)
				{
					num5 = ((num5 != 0) ? 1 : 0) & 1;
					goto IL_0b50;
				}
				finalPass.EnableKeyword("_FXAA");
				if (num5 != 0)
				{
					goto IL_0b75;
				}
			}
			IL_0bad:
			global::UnityEngine.Rendering.RenderTargetIdentifier cameraTargetIdentifier = RenderingUtils.GetCameraTargetIdentifier(ref renderingData);
			if (num2 != 0)
			{
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, activeDebugHandler.DebugScreenColorHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.Load, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, finalPass, 0);
				renderingData.cameraData.renderer.ConfigureCameraTarget(activeDebugHandler.DebugScreenColorHandle, activeDebugHandler.DebugScreenDepthHandle);
			}
			else
			{
				global::UnityEngine.Rendering.RTHandleStaticHelpers.SetRTHandleStaticWrapper(cameraTargetIdentifier);
				RenderingUtils.FinalBlit(destination: global::UnityEngine.Rendering.RTHandleStaticHelpers.s_RTHandleWrapper, cmd: cmd, cameraData: ref renderingData.cameraData, source: source, loadAction: (global::UnityEngine.Rendering.RenderBufferLoadAction)((isDefaultViewport ? 1u : 0u) << 1), storeAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, material: finalPass, passIndex: 0);
			}
			return;
			IL_0b50:
			if (num5 == 0)
			{
				goto IL_0bad;
			}
			IL_0b75:
			finalPass.EnableKeyword("_RCAS");
			global::UnityEngine.Rendering.FSRUtils.SetRcasConstantsLinear(cmd, renderingData.cameraData.taaSettings.contrastAdaptiveSharpening);
			goto IL_0bad;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private global::UnityEngine.Rendering.RTHandle _003CRender_003Eg__GetDestination_007C69_1(ref _003C_003Ec__DisplayClass69_0 P_0)
		{
			global::UnityEngine.Rendering.RTHandle rTHandle = P_0.destination;
			if (rTHandle != null)
			{
				if (rTHandle == m_Source)
				{
					if (((global::UnityEngine.RenderTextureDescriptor)m_Descriptor).msaaSamples < 2)
					{
						return P_0.destination;
					}
					global::UnityEngine.RenderTextureDescriptor descriptor = GetCompatibleDescriptor();
					bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_TempTarget2, in descriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_TempTarget2");
					P_0.destination = m_TempTarget2;
				}
			}
			else
			{
				global::UnityEngine.RenderTextureDescriptor descriptor2 = GetCompatibleDescriptor();
				bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_TempTarget, in descriptor2, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_TempTarget");
				P_0.destination = m_TempTarget;
			}
			return P_0.destination;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CRender_003Eg__Swap_007C69_2(ref ScriptableRenderer r, ref _003C_003Ec__DisplayClass69_0 P_1)
		{
			P_1.amountOfPassesRemaining += -1;
			if (m_UseSwapBuffer)
			{
				r.SwapColorBuffer(P_1.cmd);
				P_1.source = r.cameraColorTargetHandle;
				if (P_1.amountOfPassesRemaining == 0 && !m_HasFinalPass)
				{
					r.EnableSwapBufferMSAA(enable: true);
				}
				P_1.destination = r.GetCameraColorFrontBuffer(P_1.cmd);
			}
			else
			{
				global::UnityEngine.Rendering.CoreUtils.Swap(ref P_1.source, ref P_1.destination);
			}
		}
	}
}
