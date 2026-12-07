using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	public static class RenderProperty
	{
		public enum BufferType
		{
			_BaseColor,
			_BaseBrightness,
			_BaseDepth,
			_LowColor,
			_LowBrightness,
			_LowDepth,
			_BloomBuffer,
			_FlareLightBuffer,
			_BlurBlendBuffer,
			_BlendColor,
			_BlendDepth,
			_CompositeColor,
			Count
		}

		public static readonly int[] BufferTypeIds;

		public static readonly global::UnityEngine.Rendering.RenderTargetIdentifier[] Identifiers;

		public static readonly global::UnityEngine.Rendering.RenderTargetIdentifier[] LowColorRenderTargets;

		public static readonly global::UnityEngine.Rendering.RenderTargetIdentifier[] ColorRenderTargets;

		public const string KEYWORD_USE_DEPTHFADE = "USE_DEPTHFADE";

		public static readonly int GlobalScreenFadeProperty;

		public static readonly int GlobalScreenFadeColorProperty;

		public static readonly int GlobalIntensityProperty;

		public static readonly int FogColorProperty;

		public static readonly int FogFactorProperty;

		public static readonly int HeightFogColorProperty;

		public static readonly int HeightFogFactorProperty;

		public static readonly int DirectionalLightVectorProperty;

		public static readonly int AmbientLightColorProperty;

		public static readonly int AmbientLightIntensityProperty;

		public static readonly int StagePointLightColorArrayProperty;

		public static readonly int StagePointLightPositionArrayProperty;

		public static readonly int StagePointLightNearFarArrayProperty;

		public static readonly int CharacterAmbientLightColorArrayProperty;

		public static readonly int CharacterAmbientLightIntensityArrayProperty;

		public static readonly int CharacterAmbientLightBrightnessArrayProperty;

		public static readonly int CharacterRimColorProperty;

		public static readonly int CharacterRimVectorProperty;

		public static readonly int CharacterRimIntensity;

		public static readonly int CharacterRimBrightness;

		public static readonly int FlareLightFactorProperty;

		public static readonly int FlareLightColorProperty;

		public static readonly int LowResolutionRenderingBias;

		public static readonly int LowResolutionRenderingViewDirBias;

		public static readonly int DepthTexProperty;

		public static readonly int BloomTexProperty;

		public static readonly int BlurBlendTexProperty;

		public static readonly int FlareLightTexProperty;

		public static readonly int BloomIntensityProperty;

		public static readonly int BloomScatterProperty;

		public static readonly int BloomScatterWeightProperty;

		public static readonly int ContrastProperty;

		public static readonly int BlurBlendAlphaProperty;

		public const string ENABLE_BLUR_BLEND_KEYWORD = "ENABLE_BLUR_BLEND";

		public static readonly global::UnityEngine.Rendering.ShaderTagId BaseTagId;

		public static readonly global::UnityEngine.Rendering.ShaderTagId LowBaseTagId;

		public static readonly global::UnityEngine.Rendering.ShaderTagId BaseOverTagId;

		public static readonly global::UnityEngine.Rendering.ShaderTagId LowBaseOverTagId;

		public static readonly global::UnityEngine.Rendering.ShaderTagId Add1TagId;

		public static readonly global::UnityEngine.Rendering.ShaderTagId Add2TagId;

		public static readonly global::UnityEngine.Rendering.ShaderTagId BlendTagId;

		public static readonly global::UnityEngine.Rendering.ShaderTagId BlendOverTagId;

		public static readonly global::UnityEngine.Rendering.ShaderTagId UITagId;

		public static readonly int BloomBufferId1;

		public static readonly int BloomBufferId2;

		public static readonly int AvatarVisibilityStageProperty;

		public static readonly int AvatarVisibilityPlayerProperty;

		public static readonly int UseCharacterHsvcProperty;

		public static readonly int CharacterHueSinAngleProperty;

		public static readonly int CharacterHueCosAngleProperty;

		public static readonly int CharacterSaturationProperty;

		public static readonly int CharacterValueProperty;

		public static readonly int CharacterContrastProperty;

		public static readonly int UseStageHsvcProperty;

		public static readonly int StageHueSinAngleProperty;

		public static readonly int StageHueCosAngleProperty;

		public static readonly int StageSaturationProperty;

		public static readonly int StageValueProperty;

		public static readonly int StageContrastProperty;

		public static readonly global::UnityEngine.Rendering.RenderTargetIdentifier BloomIdentifier1;

		public static readonly global::UnityEngine.Rendering.RenderTargetIdentifier BloomIdentifier2;

		public static readonly int ScreenShotBufferId;

		public static readonly int ChromaticAberrationParamType;

		public static readonly int ChromaticAberrationOffsetR;

		public static readonly int ChromaticAberrationOffsetG;

		public static readonly int ChromaticAberrationOffsetB;

		public static readonly int ChromaticAberrationScale;

		public static readonly int ChromaticAberrationTempBufferId;

		public static readonly global::UnityEngine.Rendering.RenderTargetIdentifier ChromaticAberrationTempIdentifier;

		public const string KEYWORD_USE_COLOR_LUT = "USE_COLOR_LUT";

		public static readonly int Lut3DTex;

		public static readonly int NonLutPosition;

		public static readonly int LutVector;

		public static readonly int LutBlend;

		public static readonly int LutHalfCol;

		public static readonly int LutThreshold;

		static RenderProperty()
		{
			BufferTypeIds = new int[12];
			Identifiers = new global::UnityEngine.Rendering.RenderTargetIdentifier[12];
			GlobalScreenFadeProperty = global::UnityEngine.Shader.PropertyToID("rp_GlobalScreenFade");
			GlobalScreenFadeColorProperty = global::UnityEngine.Shader.PropertyToID("rp_GlobalScreenFadeColor");
			GlobalIntensityProperty = global::UnityEngine.Shader.PropertyToID("rp_GlobalIntensity");
			FogColorProperty = global::UnityEngine.Shader.PropertyToID("rp_FogColor");
			FogFactorProperty = global::UnityEngine.Shader.PropertyToID("rp_FogFactor");
			HeightFogColorProperty = global::UnityEngine.Shader.PropertyToID("rp_HeightFogColor");
			HeightFogFactorProperty = global::UnityEngine.Shader.PropertyToID("rp_HeightFogFactor");
			DirectionalLightVectorProperty = global::UnityEngine.Shader.PropertyToID("rp_DirectionalLightVector");
			AmbientLightColorProperty = global::UnityEngine.Shader.PropertyToID("rp_AmbientLightColor");
			AmbientLightIntensityProperty = global::UnityEngine.Shader.PropertyToID("rp_AmbientLightIntensity");
			StagePointLightColorArrayProperty = global::UnityEngine.Shader.PropertyToID("rp_StagePointLightColorArray");
			StagePointLightPositionArrayProperty = global::UnityEngine.Shader.PropertyToID("rp_StagePointLightPositionArray");
			StagePointLightNearFarArrayProperty = global::UnityEngine.Shader.PropertyToID("rp_StagePointLightNearFarArray");
			CharacterAmbientLightColorArrayProperty = global::UnityEngine.Shader.PropertyToID("rp_CharacterAmbientLightColorArray");
			CharacterAmbientLightIntensityArrayProperty = global::UnityEngine.Shader.PropertyToID("rp_CharacterAmbientLightIntensityArray");
			CharacterAmbientLightBrightnessArrayProperty = global::UnityEngine.Shader.PropertyToID("rp_CharacterAmbientLightBrightnessArray");
			CharacterRimColorProperty = global::UnityEngine.Shader.PropertyToID("rp_CharacterRimColor");
			CharacterRimVectorProperty = global::UnityEngine.Shader.PropertyToID("rp_CharacterRimVector");
			CharacterRimIntensity = global::UnityEngine.Shader.PropertyToID("rp_CharacterRimIntensity");
			CharacterRimBrightness = global::UnityEngine.Shader.PropertyToID("rp_CharacterRimBrightness");
			FlareLightFactorProperty = global::UnityEngine.Shader.PropertyToID("rp_FlareLightFactor");
			FlareLightColorProperty = global::UnityEngine.Shader.PropertyToID("rp_FlareLightColor");
			LowResolutionRenderingBias = global::UnityEngine.Shader.PropertyToID("rp_LowResolutionRenderingBias");
			LowResolutionRenderingViewDirBias = global::UnityEngine.Shader.PropertyToID("rp_LowResolutionRenderingViewDirBias");
			DepthTexProperty = global::UnityEngine.Shader.PropertyToID("_DepthTex");
			BloomTexProperty = global::UnityEngine.Shader.PropertyToID("_BloomTex");
			BlurBlendTexProperty = global::UnityEngine.Shader.PropertyToID("_BlurBlendTex");
			FlareLightTexProperty = global::UnityEngine.Shader.PropertyToID("_FlareLightTex");
			BloomIntensityProperty = global::UnityEngine.Shader.PropertyToID("_BloomIntensity");
			BloomScatterProperty = global::UnityEngine.Shader.PropertyToID("_BloomScatter");
			BloomScatterWeightProperty = global::UnityEngine.Shader.PropertyToID("_BloomScatterWeight");
			ContrastProperty = global::UnityEngine.Shader.PropertyToID("_Contrast");
			BlurBlendAlphaProperty = global::UnityEngine.Shader.PropertyToID("_BlurBlendAlpha");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			BaseTagId = new global::UnityEngine.Rendering.ShaderTagId("SekaiBase");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId2 = default;
			LowBaseTagId = new global::UnityEngine.Rendering.ShaderTagId("SekaiLowBase");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId3 = default;
			BaseOverTagId = new global::UnityEngine.Rendering.ShaderTagId("SekaiBaseOver");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId4 = default;
			LowBaseOverTagId = new global::UnityEngine.Rendering.ShaderTagId("SekaiLowBaseOver");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId5 = default;
			Add1TagId = new global::UnityEngine.Rendering.ShaderTagId("SekaiAdd1");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId6 = default;
			Add2TagId = new global::UnityEngine.Rendering.ShaderTagId("SekaiAdd2");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId7 = default;
			BlendTagId = new global::UnityEngine.Rendering.ShaderTagId("SekaiBlend");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId8 = default;
			BlendOverTagId = new global::UnityEngine.Rendering.ShaderTagId("SekaiBlendOver");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId9 = default;
			UITagId = new global::UnityEngine.Rendering.ShaderTagId("SekaiUI");
			BloomBufferId1 = global::UnityEngine.Shader.PropertyToID("_BloomBuffer1");
			BloomBufferId2 = global::UnityEngine.Shader.PropertyToID("_BloomBuffer2");
			AvatarVisibilityStageProperty = global::UnityEngine.Shader.PropertyToID("rp_AvatarVisibilityStagePosition");
			AvatarVisibilityPlayerProperty = global::UnityEngine.Shader.PropertyToID("rp_AvatarVisibilityPlayerPosition");
			UseCharacterHsvcProperty = global::UnityEngine.Shader.PropertyToID("rp_UseCharacterHsvc");
			CharacterHueSinAngleProperty = global::UnityEngine.Shader.PropertyToID("rp_CharacterHueSinAngle");
			CharacterHueCosAngleProperty = global::UnityEngine.Shader.PropertyToID("rp_CharacterHueCosAngle");
			CharacterSaturationProperty = global::UnityEngine.Shader.PropertyToID("rp_CharacterSaturation");
			CharacterValueProperty = global::UnityEngine.Shader.PropertyToID("rp_CharacterValue");
			CharacterContrastProperty = global::UnityEngine.Shader.PropertyToID("rp_CharacterContrast");
			UseStageHsvcProperty = global::UnityEngine.Shader.PropertyToID("rp_UseStageHsvc");
			StageHueSinAngleProperty = global::UnityEngine.Shader.PropertyToID("rp_StageHueSinAngle");
			StageHueCosAngleProperty = global::UnityEngine.Shader.PropertyToID("rp_StageHueCosAngle");
			StageSaturationProperty = global::UnityEngine.Shader.PropertyToID("rp_StageSaturation");
			StageValueProperty = global::UnityEngine.Shader.PropertyToID("rp_StageValue");
			int stageContrastProperty = global::UnityEngine.Shader.PropertyToID("rp_StageContrast");
			int bloomBufferId = BloomBufferId1;
			StageContrastProperty = stageContrastProperty;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
			BloomIdentifier1 = new global::UnityEngine.Rendering.RenderTargetIdentifier(bloomBufferId);
			int bloomBufferId2 = BloomBufferId2;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier2 = default;
			BloomIdentifier2 = new global::UnityEngine.Rendering.RenderTargetIdentifier(bloomBufferId2);
			ScreenShotBufferId = global::UnityEngine.Shader.PropertyToID("_ScreenShotBuffer");
			ChromaticAberrationParamType = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationParamType");
			ChromaticAberrationOffsetR = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationOffsetR");
			ChromaticAberrationOffsetG = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationOffsetG");
			ChromaticAberrationOffsetB = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationOffsetB");
			ChromaticAberrationScale = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationScale");
			int nameID = (ChromaticAberrationTempBufferId = global::UnityEngine.Shader.PropertyToID("_ChromaticAberrationTemp"));
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier3 = default;
			ChromaticAberrationTempIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID);
			Lut3DTex = global::UnityEngine.Shader.PropertyToID("_Lut3DTex");
			NonLutPosition = global::UnityEngine.Shader.PropertyToID("_NonLutPosition");
			LutVector = global::UnityEngine.Shader.PropertyToID("_LutVector");
			LutBlend = global::UnityEngine.Shader.PropertyToID("_LutBlend");
			LutHalfCol = global::UnityEngine.Shader.PropertyToID("_LutHalfCol");
			LutThreshold = global::UnityEngine.Shader.PropertyToID("_LutThreshold");
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				BufferTypeIds[(nint)num2] = global::UnityEngine.Shader.PropertyToID($"{(BufferType)num}");
				int nameID2 = BufferTypeIds[(nint)num2];
				global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = Identifiers;
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier4 = default;
				renderTargetIdentifier4 = new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID2);
				if ((uint)num2 >= (uint)identifiers.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				identifiers[(nint)num2] = renderTargetIdentifier4;
				if (num2 == 11L)
				{
					break;
				}
				num++;
				num2++;
			}
			global::UnityEngine.Rendering.RenderTargetIdentifier[] array = new global::UnityEngine.Rendering.RenderTargetIdentifier[2];
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers2 = Identifiers;
			int num3 = identifiers2.Length;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier5 = identifiers2[3];
			int num4 = array.Length;
			array[0] = renderTargetIdentifier5;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers3 = Identifiers;
			int num5 = identifiers3.Length;
			array[1] = identifiers3[4];
			LowColorRenderTargets = array;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] array2 = new global::UnityEngine.Rendering.RenderTargetIdentifier[2];
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier6 = Identifiers[0];
			int num6 = array2.Length;
			array2[0] = renderTargetIdentifier6;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers4 = Identifiers;
			int num7 = identifiers4.Length;
			array2[1] = identifiers4[1];
			ColorRenderTargets = array2;
		}
	}
}
