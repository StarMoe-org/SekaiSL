using System;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class ColorGradingLutPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Rendering.Universal.RenderingData renderingData;

			internal global::UnityEngine.Material lutBuilderLdr;

			internal global::UnityEngine.Material lutBuilderHdr;

			internal bool allowColorGradingACESHDR;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle internalLut;
		}

		private static class ShaderConstants
		{
			public static readonly int _Lut_Params = global::UnityEngine.Shader.PropertyToID("_Lut_Params");

			public static readonly int _ColorBalance = global::UnityEngine.Shader.PropertyToID("_ColorBalance");

			public static readonly int _ColorFilter = global::UnityEngine.Shader.PropertyToID("_ColorFilter");

			public static readonly int _ChannelMixerRed = global::UnityEngine.Shader.PropertyToID("_ChannelMixerRed");

			public static readonly int _ChannelMixerGreen = global::UnityEngine.Shader.PropertyToID("_ChannelMixerGreen");

			public static readonly int _ChannelMixerBlue = global::UnityEngine.Shader.PropertyToID("_ChannelMixerBlue");

			public static readonly int _HueSatCon = global::UnityEngine.Shader.PropertyToID("_HueSatCon");

			public static readonly int _Lift = global::UnityEngine.Shader.PropertyToID("_Lift");

			public static readonly int _Gamma = global::UnityEngine.Shader.PropertyToID("_Gamma");

			public static readonly int _Gain = global::UnityEngine.Shader.PropertyToID("_Gain");

			public static readonly int _Shadows = global::UnityEngine.Shader.PropertyToID("_Shadows");

			public static readonly int _Midtones = global::UnityEngine.Shader.PropertyToID("_Midtones");

			public static readonly int _Highlights = global::UnityEngine.Shader.PropertyToID("_Highlights");

			public static readonly int _ShaHiLimits = global::UnityEngine.Shader.PropertyToID("_ShaHiLimits");

			public static readonly int _SplitShadows = global::UnityEngine.Shader.PropertyToID("_SplitShadows");

			public static readonly int _SplitHighlights = global::UnityEngine.Shader.PropertyToID("_SplitHighlights");

			public static readonly int _CurveMaster = global::UnityEngine.Shader.PropertyToID("_CurveMaster");

			public static readonly int _CurveRed = global::UnityEngine.Shader.PropertyToID("_CurveRed");

			public static readonly int _CurveGreen = global::UnityEngine.Shader.PropertyToID("_CurveGreen");

			public static readonly int _CurveBlue = global::UnityEngine.Shader.PropertyToID("_CurveBlue");

			public static readonly int _CurveHueVsHue = global::UnityEngine.Shader.PropertyToID("_CurveHueVsHue");

			public static readonly int _CurveHueVsSat = global::UnityEngine.Shader.PropertyToID("_CurveHueVsSat");

			public static readonly int _CurveLumVsSat = global::UnityEngine.Shader.PropertyToID("_CurveLumVsSat");

			public static readonly int _CurveSatVsSat = global::UnityEngine.Shader.PropertyToID("_CurveSatVsSat");
		}

		private readonly global::UnityEngine.Material m_LutBuilderLdr;

		private readonly global::UnityEngine.Material m_LutBuilderHdr;

		internal readonly global::UnityEngine.Experimental.Rendering.GraphicsFormat m_HdrLutFormat;

		internal readonly global::UnityEngine.Experimental.Rendering.GraphicsFormat m_LdrLutFormat;

		private PassData m_PassData;

		private global::UnityEngine.Rendering.RTHandle m_InternalLut;

		private bool m_AllowColorGradingACESHDR = true;

		public ColorGradingLutPass(global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Rendering.Universal.PostProcessData data)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("ColorGradingLutPass");
			renderPassEvent = evt;
			overrideCameraTarget = true;
			m_LutBuilderLdr = Load(data.shaders.lutBuilderLdrPS);
			m_LutBuilderHdr = Load(data.shaders.lutBuilderHdrPS);
			if (!global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
			{
				if (global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
				{
					m_HdrLutFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32;
				}
				else
				{
					m_HdrLutFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
				}
			}
			else
			{
				m_HdrLutFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat;
			}
			m_LdrLutFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
			useNativeRenderPass = false;
			if (global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3)
			{
				if (global::UnityEngine.Graphics.minOpenGLESVersion > global::UnityEngine.Rendering.OpenGLESVersion.OpenGLES30)
				{
					m_PassData = new PassData();
					return;
				}
				if (!global::UnityEngine.SystemInfo.graphicsDeviceName.StartsWith("Adreno (TM) 3"))
				{
					m_PassData = new PassData();
					return;
				}
				m_AllowColorGradingACESHDR = false;
			}
			m_PassData = new PassData();
			global::UnityEngine.Material Load(global::UnityEngine.Shader shader)
			{
				if (shader == null)
				{
					global::UnityEngine.Debug.LogError("Missing shader. " + GetType().DeclaringType.Name + " render pass will not execute. Check for missing reference in the renderer resources.");
					return null;
				}
				return global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(shader);
			}
		}

		public void Setup(in global::UnityEngine.Rendering.RTHandle internalLut)
		{
			m_InternalLut = internalLut;
		}

		public void ConfigureDescriptor(in global::UnityEngine.Rendering.Universal.PostProcessingData postProcessingData, out global::UnityEngine.RenderTextureDescriptor descriptor, out global::UnityEngine.FilterMode filterMode)
		{
			global::UnityEngine.Rendering.Universal.ColorGradingMode gradingMode = postProcessingData.gradingMode;
			int lutSize = postProcessingData.lutSize;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat = ((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? m_LdrLutFormat : m_HdrLutFormat);
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
			descriptor = new global::UnityEngine.RenderTextureDescriptor(lutSize * lutSize, lutSize, colorFormat, 0);
			descriptor.vrUsage = global::UnityEngine.VRTextureUsage.None;
			filterMode = global::UnityEngine.FilterMode.Bilinear;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			m_PassData.lutBuilderLdr = m_LutBuilderLdr;
			m_PassData.lutBuilderHdr = m_LutBuilderHdr;
			m_PassData.allowColorGradingACESHDR = m_AllowColorGradingACESHDR;
			if (((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.supportsFoveatedRendering)
			{
				renderingData.commandBuffer.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Disabled);
			}
			global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(renderingData.commandBuffer, m_InternalLut, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, global::UnityEngine.Rendering.ClearFlag.None, default);
			ExecutePass(context, m_PassData, ref renderingData, m_InternalLut);
		}

		private static void ExecutePass(global::UnityEngine.Rendering.ScriptableRenderContext context, PassData passData, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, global::UnityEngine.Rendering.RTHandle internalLutTarget)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Material lutBuilderLdr = passData.lutBuilderLdr;
			global::UnityEngine.Material lutBuilderHdr = passData.lutBuilderHdr;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(global::UnityEngine.Rendering.Universal.URPProfileId.ColorGradingLUT);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				global::UnityEngine.Rendering.VolumeStack stack = global::UnityEngine.Rendering.VolumeManager.instance.stack;
				global::UnityEngine.Rendering.Universal.ChannelMixer component = stack.GetComponent<global::UnityEngine.Rendering.Universal.ChannelMixer>();
				global::UnityEngine.Rendering.Universal.ColorAdjustments component2 = stack.GetComponent<global::UnityEngine.Rendering.Universal.ColorAdjustments>();
				global::UnityEngine.Rendering.Universal.ColorCurves component3 = stack.GetComponent<global::UnityEngine.Rendering.Universal.ColorCurves>();
				global::UnityEngine.Rendering.Universal.LiftGammaGain component4 = stack.GetComponent<global::UnityEngine.Rendering.Universal.LiftGammaGain>();
				global::UnityEngine.Rendering.Universal.ShadowsMidtonesHighlights component5 = stack.GetComponent<global::UnityEngine.Rendering.Universal.ShadowsMidtonesHighlights>();
				global::UnityEngine.Rendering.Universal.SplitToning component6 = stack.GetComponent<global::UnityEngine.Rendering.Universal.SplitToning>();
				global::UnityEngine.Rendering.Universal.Tonemapping component7 = stack.GetComponent<global::UnityEngine.Rendering.Universal.Tonemapping>();
				global::UnityEngine.Rendering.Universal.WhiteBalance component8 = stack.GetComponent<global::UnityEngine.Rendering.Universal.WhiteBalance>();
				global::UnityEngine.Rendering.Universal.ColorGradingMode gradingMode = renderingData.postProcessingData.gradingMode;
				global::UnityEngine.Vector3 vector = global::UnityEngine.Rendering.ColorUtils.ColorBalanceToLMSCoeffs(component8.temperature.value, component8.tint.value);
				float value = component2.hueShift.value;
				float value2 = component2.saturation.value;
				float value3 = component2.contrast.value;
				float value4 = component.redOutRedIn.value;
				float value5 = component.redOutGreenIn.value;
				float value6 = component.redOutBlueIn.value;
				float value7 = component.greenOutRedIn.value;
				float value8 = component.greenOutGreenIn.value;
				float value9 = component.greenOutBlueIn.value;
				float value10 = component.blueOutRedIn.value;
				float value11 = component.blueOutGreenIn.value;
				float value12 = component.blueOutBlueIn.value;
				float value13 = component5.shadowsStart.value;
				float value14 = component5.shadowsEnd.value;
				float value15 = component5.highlightsStart.value;
				float value16 = component5.highlightsEnd.value;
				(global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::UnityEngine.Vector4) tuple = global::UnityEngine.Rendering.ColorUtils.PrepareShadowsMidtonesHighlights(component5.shadows.value, component5.midtones.value, component5.highlights.value);
				(global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::UnityEngine.Vector4) tuple2 = global::UnityEngine.Rendering.ColorUtils.PrepareLiftGammaGain(component4.lift.value, component4.gamma.value, component4.gain.value);
				global::UnityEngine.Color value17 = component6.shadows.value;
				global::UnityEngine.Color value18 = component6.highlights.value;
				(global::UnityEngine.Vector4, global::UnityEngine.Vector4) tuple3 = global::UnityEngine.Rendering.ColorUtils.PrepareSplitToning(balance: component6.balance.value, inShadows: new global::UnityEngine.Vector4
				{
					x = value17.r,
					y = value17.g,
					z = value17.b,
					w = value17.a
				}, inHighlights: new global::UnityEngine.Vector4
				{
					x = value18.r,
					y = value18.g,
					z = value18.b,
					w = value18.a
				});
				int lutSize = renderingData.postProcessingData.lutSize;
				int lut_Params = ShaderConstants._Lut_Params;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(lut_Params, new global::UnityEngine.Vector4
				{
					x = lutSize,
					y = 0.5f / (float)(lutSize * lutSize),
					z = 0.5f / (float)lutSize,
					w = (float)lutSize / ((float)lutSize + -1f)
				});
				int colorBalance = ShaderConstants._ColorBalance;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(colorBalance, new global::UnityEngine.Vector4
				{
					x = vector.x,
					y = vector.y,
					z = vector.z
				});
				global::UnityEngine.Rendering.ColorParameter colorFilter = component2.colorFilter;
				int colorFilter2 = ShaderConstants._ColorFilter;
				global::UnityEngine.Color value19 = colorFilter.value;
				float x = global::UnityEngine.Mathf.GammaToLinearSpace(value19.r);
				float y = global::UnityEngine.Mathf.GammaToLinearSpace(value19.g);
				float z = global::UnityEngine.Mathf.GammaToLinearSpace(value19.b);
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(colorFilter2, new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z,
					w = value19.a
				});
				int channelMixerRed = ShaderConstants._ChannelMixerRed;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(channelMixerRed, new global::UnityEngine.Vector4
				{
					x = value4 / 100f,
					y = value5 / 100f,
					z = value6 / 100f
				});
				int channelMixerGreen = ShaderConstants._ChannelMixerGreen;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(channelMixerGreen, new global::UnityEngine.Vector4
				{
					x = value7 / 100f,
					y = value8 / 100f,
					z = value9 / 100f
				});
				int channelMixerBlue = ShaderConstants._ChannelMixerBlue;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(channelMixerBlue, new global::UnityEngine.Vector4
				{
					x = value10 / 100f,
					y = value11 / 100f,
					z = value12 / 100f
				});
				int hueSatCon = ShaderConstants._HueSatCon;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(hueSatCon, new global::UnityEngine.Vector4
				{
					x = value / 360f,
					y = value2 / 100f + 1f,
					z = value3 / 100f + 1f
				});
				int lift = ShaderConstants._Lift;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(lift, tuple2.Item1);
				int gamma = ShaderConstants._Gamma;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(gamma, tuple2.Item2);
				int gain = ShaderConstants._Gain;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(gain, tuple2.Item3);
				int shadows = ShaderConstants._Shadows;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(shadows, tuple.Item1);
				int midtones = ShaderConstants._Midtones;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(midtones, tuple.Item2);
				int highlights = ShaderConstants._Highlights;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(highlights, tuple.Item3);
				int shaHiLimits = ShaderConstants._ShaHiLimits;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(shaHiLimits, new global::UnityEngine.Vector4
				{
					x = value13,
					y = value14,
					z = value15,
					w = value16
				});
				int splitShadows = ShaderConstants._SplitShadows;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(splitShadows, tuple3.Item1);
				int splitHighlights = ShaderConstants._SplitHighlights;
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(splitHighlights, tuple3.Item2);
				global::UnityEngine.Rendering.TextureCurveParameter master = component3.master;
				int curveMaster = ShaderConstants._CurveMaster;
				global::UnityEngine.Texture2D texture = master.value.GetTexture();
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetTexture(curveMaster, texture);
				global::UnityEngine.Rendering.TextureCurveParameter red = component3.red;
				int curveRed = ShaderConstants._CurveRed;
				global::UnityEngine.Texture2D texture2 = red.value.GetTexture();
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetTexture(curveRed, texture2);
				global::UnityEngine.Rendering.TextureCurveParameter green = component3.green;
				int curveGreen = ShaderConstants._CurveGreen;
				global::UnityEngine.Texture2D texture3 = green.value.GetTexture();
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetTexture(curveGreen, texture3);
				global::UnityEngine.Rendering.TextureCurveParameter blue = component3.blue;
				int curveBlue = ShaderConstants._CurveBlue;
				global::UnityEngine.Texture2D texture4 = blue.value.GetTexture();
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetTexture(curveBlue, texture4);
				global::UnityEngine.Rendering.TextureCurveParameter hueVsHue = component3.hueVsHue;
				int curveHueVsHue = ShaderConstants._CurveHueVsHue;
				global::UnityEngine.Texture2D texture5 = hueVsHue.value.GetTexture();
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetTexture(curveHueVsHue, texture5);
				global::UnityEngine.Rendering.TextureCurveParameter hueVsSat = component3.hueVsSat;
				int curveHueVsSat = ShaderConstants._CurveHueVsSat;
				global::UnityEngine.Texture2D texture6 = hueVsSat.value.GetTexture();
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetTexture(curveHueVsSat, texture6);
				global::UnityEngine.Rendering.TextureCurveParameter lumVsSat = component3.lumVsSat;
				int curveLumVsSat = ShaderConstants._CurveLumVsSat;
				global::UnityEngine.Texture2D texture7 = lumVsSat.value.GetTexture();
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetTexture(curveLumVsSat, texture7);
				global::UnityEngine.Rendering.TextureCurveParameter satVsSat = component3.satVsSat;
				int curveSatVsSat = ShaderConstants._CurveSatVsSat;
				global::UnityEngine.Texture2D texture8 = satVsSat.value.GetTexture();
				((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetTexture(curveSatVsSat, texture8);
				if (gradingMode == global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange)
				{
					lutBuilderHdr.shaderKeywords = null;
					switch (component7.mode.value)
					{
					case global::UnityEngine.Rendering.Universal.TonemappingMode.ACES:
						lutBuilderHdr.EnableKeyword(passData.allowColorGradingACESHDR ? "_TONEMAP_ACES" : "_TONEMAP_NEUTRAL");
						break;
					case global::UnityEngine.Rendering.Universal.TonemappingMode.Neutral:
						lutBuilderHdr.EnableKeyword("_TONEMAP_NEUTRAL");
						break;
					}
					if (renderingData.cameraData.isHDROutputActive)
					{
						global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.GetHDROutputLuminanceParameters(renderingData.cameraData.hdrDisplayInformation, renderingData.cameraData.hdrDisplayColorGamut, component7, out var hdrOutputParameters);
						global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.GetHDROutputGradingParameters(component7, out var hdrOutputParameters2);
						int hdrOutputLuminanceParams = global::UnityEngine.Rendering.Universal.ShaderPropertyId.hdrOutputLuminanceParams;
						((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(hdrOutputLuminanceParams, hdrOutputParameters);
						int hdrOutputGradingParams = global::UnityEngine.Rendering.Universal.ShaderPropertyId.hdrOutputGradingParams;
						((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr).SetVector(hdrOutputGradingParams, hdrOutputParameters2);
						global::UnityEngine.Rendering.HDROutputUtils.ConfigureHDROutput(gamut: renderingData.cameraData.hdrDisplayColorGamut, material: (gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr, operations: global::UnityEngine.Rendering.HDROutputUtils.Operation.ColorConversion);
					}
				}
				((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.StopSinglePass(commandBuffer);
				if (((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.supportsFoveatedRendering)
				{
					commandBuffer.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Disabled);
				}
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(commandBuffer, internalLutTarget, internalLutTarget, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, (gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? lutBuilderLdr : lutBuilderHdr, 0);
				((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.StartSinglePass(commandBuffer);
			}
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, out global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle internalColorLut, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			renderGraphBuilder = renderGraph.AddRenderPass<PassData>("Color Lut Pass", out var passData, profilingSampler);
			global::UnityEngine.Rendering.Universal.ColorGradingMode gradingMode = renderingData.postProcessingData.gradingMode;
			int lutSize = renderingData.postProcessingData.lutSize;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat = ((gradingMode != global::UnityEngine.Rendering.Universal.ColorGradingMode.HighDynamicRange) ? m_LdrLutFormat : m_HdrLutFormat);
			try
			{
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
				global::UnityEngine.RenderTextureDescriptor desc = new global::UnityEngine.RenderTextureDescriptor(lutSize * lutSize, lutSize, colorFormat, 0);
				desc.vrUsage = global::UnityEngine.VRTextureUsage.None;
				internalColorLut = global::UnityEngine.Rendering.Universal.UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc, "_InternalGradingLut", clear: true);
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle internalLut = renderGraphBuilder.UseColorBuffer(in internalColorLut, 0);
				passData.internalLut = internalLut;
				global::UnityEngine.Material lutBuilderLdr = m_LutBuilderLdr;
				passData.lutBuilderLdr = lutBuilderLdr;
				global::UnityEngine.Material lutBuilderHdr = m_LutBuilderHdr;
				passData.lutBuilderHdr = lutBuilderHdr;
				global::UnityEngine.Rendering.Universal.RenderingData renderingData2 = renderingData;
				passData.renderingData = renderingData2;
				bool allowColorGradingACESHDR = m_AllowColorGradingACESHDR;
				passData.allowColorGradingACESHDR = allowColorGradingACESHDR;
				renderGraphBuilder.AllowPassCulling(value: false);
				renderGraphBuilder.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					if (context == null)
					{
						throw new global::System.NullReferenceException();
					}
					ExecutePass(internalLutTarget: data.internalLut, context: default, passData: data, renderingData: ref data.renderingData);
				});
			}
			finally
			{
				renderGraphBuilder.Dispose();
			}
		}

		public void Cleanup()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_LutBuilderLdr);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_LutBuilderHdr);
		}
	}
}
