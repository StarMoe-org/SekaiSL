using UnityEngine;

namespace Sekai.Rendering.PostPrcessV2
{
	internal static class Property
	{
		public static class Vignette
		{
			public static readonly int Vignette_Params1 = global::UnityEngine.Shader.PropertyToID("_Vignette_Params1");

			public static readonly int Vignette_Params2 = global::UnityEngine.Shader.PropertyToID("_Vignette_Params2");
		}

		public static readonly int DarkColor = global::UnityEngine.Shader.PropertyToID("_DarkColor");

		public static readonly int BrightColor = global::UnityEngine.Shader.PropertyToID("_BrightColor");

		public static readonly int DarkPosition = global::UnityEngine.Shader.PropertyToID("_DarkPosition");

		public static readonly int LightVector = global::UnityEngine.Shader.PropertyToID("_LightVector");

		public static readonly int IncidentLightColor = global::UnityEngine.Shader.PropertyToID("_IncidentLightColor");

		public static readonly int IncidentLightVector = global::UnityEngine.Shader.PropertyToID("_IncidentLightVector");

		public static readonly int Saturation = global::UnityEngine.Shader.PropertyToID("_Saturation");

		public static readonly int Solarisation = global::UnityEngine.Shader.PropertyToID("_Solarisation");

		public static readonly int ChromaticAberrationParamType = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationParamType");

		public static readonly int ChromaticAberrationOffsetR = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationOffsetR");

		public static readonly int ChromaticAberrationOffsetG = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationOffsetG");

		public static readonly int ChromaticAberrationOffsetB = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationOffsetB");

		public static readonly int ChromaticAberrationScale = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationScale");

		public static readonly int FadeOutBeforeProp = global::UnityEngine.Shader.PropertyToID("_FadeOutBeforeProp");

		public static readonly int FadeOutBeforePropLerp = global::UnityEngine.Shader.PropertyToID("_FadeOutBeforePropLerp");

		public static readonly int FadeOutParams = global::UnityEngine.Shader.PropertyToID("_FadeOutParams");

		public static readonly int FadeOutSourceTex = global::UnityEngine.Shader.PropertyToID("_FadeOutSourceTex");

		public static readonly int FadeOutFullscreenProjMat = global::UnityEngine.Shader.PropertyToID("_FadeOutFullscreenProjMat");

		public static readonly string BlurTexName = "_BlurTex";

		public static readonly int Sat = global::UnityEngine.Shader.PropertyToID("_Sat");

		public static readonly int SatAlpha = global::UnityEngine.Shader.PropertyToID("_SatAlpha");

		public static readonly string SatTexName = "_SatTex";

		public static readonly int SatTex = global::UnityEngine.Shader.PropertyToID(SatTexName);

		public static readonly string DofTexName = "_DepthTexture";

		public static readonly string ColorCoCTexName = "_ColorCoCTex";

		public static readonly string[] BlurTmpName = new string[2] { "_BlurTmpMidTex", "_BlurTmpLowTex" };

		public static readonly int Offsets = global::UnityEngine.Shader.PropertyToID("_Offsets");

		public static readonly int InvRenderTargetSize = global::UnityEngine.Shader.PropertyToID("_InvRenderTargetSize");

		public static readonly string[] BlurMidNames = new string[2] { "_BlurBgMidTex", "_BlurFgMidTex" };

		public static readonly string[] BlurLowNames = new string[2] { "_BlurBgLowTex", "_BlurFgLowTex" };

		public static readonly int FrontLut = global::UnityEngine.Shader.PropertyToID("_FrontLut");

		public static readonly int FrontNonLutPosition = global::UnityEngine.Shader.PropertyToID("_FrontNonLutPosition");

		public static readonly int FrontLutVector = global::UnityEngine.Shader.PropertyToID("_FrontLutVector");

		public static readonly int BackLut = global::UnityEngine.Shader.PropertyToID("_BackLut");

		public static readonly int BackNonLutPosition = global::UnityEngine.Shader.PropertyToID("_BackNonLutPosition");

		public static readonly int BackLutVector = global::UnityEngine.Shader.PropertyToID("_BackLutVector");

		public static readonly int FrontLutBlend = global::UnityEngine.Shader.PropertyToID("_FrontLutBlend");

		public static readonly int BackLutBlend = global::UnityEngine.Shader.PropertyToID("_BackLutBlend");

		public static readonly int HalfCol = global::UnityEngine.Shader.PropertyToID("_HalfCol");

		public static readonly int Threshold = global::UnityEngine.Shader.PropertyToID("_Threshold");

		public static readonly string BloomTexName = "_BloomTex";

		public static readonly int BloomTex = global::UnityEngine.Shader.PropertyToID(BloomTexName);

		public static readonly int BloomBlendMode = global::UnityEngine.Shader.PropertyToID("_BloomBlendMode");

		public static readonly int DirBlurStrength = global::UnityEngine.Shader.PropertyToID("_DirBlurStrength");

		public static readonly int DirBlurDirection = global::UnityEngine.Shader.PropertyToID("_DirBlurDirection");

		public static readonly int DirBlurCenterPosition = global::UnityEngine.Shader.PropertyToID("_DirBlurCenterPosition");

		public static readonly string DirBlurName = "_DirBlurTex";

		public static readonly int Metrics = global::UnityEngine.Shader.PropertyToID("_Metrics");

		public static readonly int AreaTexture = global::UnityEngine.Shader.PropertyToID("_AreaTexture");

		public static readonly int SearchTexture = global::UnityEngine.Shader.PropertyToID("_SearchTexture");

		public static readonly string EdgeStencilTexture = "_EdgeStencilTexture";

		public static readonly string EdgeColorTexture = "_EdgeColorTexture";

		public static readonly string BlendTexture = "_BlendTexture";

		public static readonly int StencilRef = global::UnityEngine.Shader.PropertyToID("_StencilRef");

		public static readonly int StencilMask = global::UnityEngine.Shader.PropertyToID("_StencilMask");

		public static readonly string SmaaTemp = "_SmaaTempBuffer";

		public static readonly int ScreenDistortionParam = global::UnityEngine.Shader.PropertyToID("_SekaiScreenDistortionParam");

		public static readonly int ScreenDistortionNoiseTextureParam = global::UnityEngine.Shader.PropertyToID("_SekaiScreenDistortionNoiseTextureParam");

		public static readonly string[] BoxBlurTexNames = new string[2] { "_BoxBlur0", "_BoxBlur1" };
	}
}
