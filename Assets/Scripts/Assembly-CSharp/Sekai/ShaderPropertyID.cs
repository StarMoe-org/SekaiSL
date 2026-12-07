using UnityEngine;

namespace Sekai
{
	public static class ShaderPropertyID
	{
		public static class CharacterDebug
		{
			public static readonly int EyelashPositionOffset = global::UnityEngine.Shader.PropertyToID("_EyelashPositionOffset");
		}

		internal static class CharacterModelShaderPropertyId
		{
			public static readonly int CharacterId = global::UnityEngine.Shader.PropertyToID("_CharacterId");

			public static readonly int FaceFront = global::UnityEngine.Shader.PropertyToID("_FaceFront");

			public static readonly int LocalFlipBookOpacity = global::UnityEngine.Shader.PropertyToID("_LocalFlipBookOpacity");

			public static readonly int DefaultSkinColor = global::UnityEngine.Shader.PropertyToID("_DefaultSkinColor");

			public static readonly int Shadow1SkinColor = global::UnityEngine.Shader.PropertyToID("_Shadow1SkinColor");

			public static readonly int Shadow2SkinColor = global::UnityEngine.Shader.PropertyToID("_Shadow2SkinColor");

			public static readonly int AdditionalAmbientColor = global::UnityEngine.Shader.PropertyToID("_PartsAmbientColor");

			public static readonly int Stencil = global::UnityEngine.Shader.PropertyToID("_Stencil");

			public static readonly int ReadMask = global::UnityEngine.Shader.PropertyToID("_ReadMask");

			public static readonly int WriteMask = global::UnityEngine.Shader.PropertyToID("_WriteMask");

			public static readonly int StencilComp = global::UnityEngine.Shader.PropertyToID("_StencilComp");

			public static readonly int StencilOp = global::UnityEngine.Shader.PropertyToID("_StencilOp");

			public static readonly int StencilFail = global::UnityEngine.Shader.PropertyToID("_StencilFail");

			public static readonly int StencilZFail = global::UnityEngine.Shader.PropertyToID("_StencilZFail");

			public static readonly int EyelashStencil = global::UnityEngine.Shader.PropertyToID("_EyelashStencil");

			public static readonly int EyelashReadMask = global::UnityEngine.Shader.PropertyToID("_EyelashReadMask");

			public static readonly int EyelashWriteMask = global::UnityEngine.Shader.PropertyToID("_EyelashWriteMask");

			public static readonly int EyelashStencilComp = global::UnityEngine.Shader.PropertyToID("_EyelashStencilComp");

			public static readonly int EyelashStencilOp = global::UnityEngine.Shader.PropertyToID("_EyelashStencilOp");

			public static readonly int EyelashStencilFail = global::UnityEngine.Shader.PropertyToID("_EyelashStencilFail");

			public static readonly int EyelashStencilZFail = global::UnityEngine.Shader.PropertyToID("_EyelashStencilZFail");

			public static readonly int SekaiCharacterHeadDotDirectionalLight = global::UnityEngine.Shader.PropertyToID("_HeadDotDirectionalLightValues");

			public static readonly int RangeLimit = global::UnityEngine.Shader.PropertyToID("_RangeLimit");

			public static readonly int ShadowTexWeight = global::UnityEngine.Shader.PropertyToID("_ShadowTexWeight");

			public static readonly int ShadowWidth = global::UnityEngine.Shader.PropertyToID("_ShadowWidth");

			public static readonly int FadeMode = global::UnityEngine.Shader.PropertyToID("_FadeMode");

			public static readonly int GlobalEyeTime = global::UnityEngine.Shader.PropertyToID("_SekaiGlobalEyeTime");

			public static readonly int HueSinAngle = global::UnityEngine.Shader.PropertyToID("_HueSinAngle");

			public static readonly int HueCosAngle = global::UnityEngine.Shader.PropertyToID("_HueCosAngle");

			public static readonly int Saturation = global::UnityEngine.Shader.PropertyToID("_Saturation");

			public static readonly int Value = global::UnityEngine.Shader.PropertyToID("_Value");

			public static readonly int Contrast = global::UnityEngine.Shader.PropertyToID("_Contrast");

			public static readonly int OutlineOffset = global::UnityEngine.Shader.PropertyToID("_OutlineOffset");

			public static readonly int UseOutlineSecondNormal = global::UnityEngine.Shader.PropertyToID("_UseOutlineSecondNormal");
		}

		internal static class CharacterWaterEye
		{
			public static readonly int DistortionTex = global::UnityEngine.Shader.PropertyToID("_DistortionTex");

			public static readonly int DistortionTexTilingX = global::UnityEngine.Shader.PropertyToID("_DistortionTexTilingX");

			public static readonly int DistortionTexTilingY = global::UnityEngine.Shader.PropertyToID("_DistortionTexTilingY");

			public static readonly int DistortionScrollSpeed = global::UnityEngine.Shader.PropertyToID("_DistortionScrollSpeed");

			public static readonly int DistortionScrollX = global::UnityEngine.Shader.PropertyToID("_DistortionScrollX");

			public static readonly int DistortionScrollY = global::UnityEngine.Shader.PropertyToID("_DistortionScrollY");

			public static readonly int DistortionFPS = global::UnityEngine.Shader.PropertyToID("_DistortionFPS");

			public static readonly int DistortionIntensity = global::UnityEngine.Shader.PropertyToID("_DistortionIntensity");

			public static readonly int DistortionIntensityX = global::UnityEngine.Shader.PropertyToID("_DistortionIntensityX");

			public static readonly int DistortionIntensityY = global::UnityEngine.Shader.PropertyToID("_DistortionIntensityY");

			public static readonly int DistortionOffsetX = global::UnityEngine.Shader.PropertyToID("_DistortionOffsetX");

			public static readonly int DistortionOffsetY = global::UnityEngine.Shader.PropertyToID("_DistortionOffsetY");
		}

		internal static class EyeFlipbook
		{
			public static readonly int EyeFlipbookEnabled = global::UnityEngine.Shader.PropertyToID("_EyeFlipbookEnabled");

			public static readonly int EyeFlipbookTex = global::UnityEngine.Shader.PropertyToID("_EyeFlipbookTex");

			public static readonly int SheetValue = global::UnityEngine.Shader.PropertyToID("_SheetValue");

			public static readonly int EyeFlipbookCurrentFrame = global::UnityEngine.Shader.PropertyToID("_EyeFlipbookCurrentFrame");

			public static readonly int EyeFlipbookOffsetX = global::UnityEngine.Shader.PropertyToID("_EyeFlipbookOffsetX");

			public static readonly int EyeFlipbookOffsetY = global::UnityEngine.Shader.PropertyToID("_EyeFlipbookOffsetY");
		}

		public static class MysekaiCharacter
		{
			public static readonly int DitherAlpha = global::UnityEngine.Shader.PropertyToID("_DitherAlpha");
		}

		public static readonly int ALPHA_ID = global::UnityEngine.Shader.PropertyToID("_Alpha");

		public static readonly int AMOUNT_ID = global::UnityEngine.Shader.PropertyToID("_Amount");

		public static readonly int ANIMATION_KEY_ID = global::UnityEngine.Shader.PropertyToID("_AnimationKey");

		public static readonly int ANIM_TEX_ID = global::UnityEngine.Shader.PropertyToID("_AnimTex");

		public static readonly int BLACK_ID = global::UnityEngine.Shader.PropertyToID("_Black");

		public static readonly int BLEND_ID = global::UnityEngine.Shader.PropertyToID("_Blend");

		public static readonly int BLOOM_SAT_ID = global::UnityEngine.Shader.PropertyToID("_BloomSat");

		public static readonly int BLUR_SIZE_ID = global::UnityEngine.Shader.PropertyToID("_BlurSize");

		public static readonly int BORDER_ID = global::UnityEngine.Shader.PropertyToID("_Border");

		public static readonly int BRIGHTNESS_ID = global::UnityEngine.Shader.PropertyToID("_Brightness");

		public static readonly int BRIGHTNESS_TEX_ID = global::UnityEngine.Shader.PropertyToID("_BrightnessTex");

		public static readonly int BLOOM_BLENDMODE_TEX_ID = global::UnityEngine.Shader.PropertyToID("_BloomBlendMode");

		public static readonly int PROP_TEX_ID = global::UnityEngine.Shader.PropertyToID("_PropTex");

		public static readonly int BASE_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_BaseColor");

		public static readonly int BRIGHT_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_BrightColor");

		public static readonly int CHARACTER_ID = global::UnityEngine.Shader.PropertyToID("_CharacterId");

		public static readonly int COLOR_ID = global::UnityEngine.Shader.PropertyToID("_Color");

		public static readonly int COLOR_ARRAY_ID = global::UnityEngine.Shader.PropertyToID("_ColorArray");

		public static readonly int CONTENT_SIZE_ID = global::UnityEngine.Shader.PropertyToID("_ContentSize");

		public static readonly int CULL_ID = global::UnityEngine.Shader.PropertyToID("_Cull");

		public static readonly int DARK_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_DarkColor");

		public static readonly int DARK_POSITION_ID = global::UnityEngine.Shader.PropertyToID("_DarkPosition");

		public static readonly int DEPTH_TEXTURE_ID = global::UnityEngine.Shader.PropertyToID("_DepthTexture");

		public static readonly int DIRECTIONAL_SHADOW_SRC_BLEND_ID = global::UnityEngine.Shader.PropertyToID("_DirectionalShadowSrcBlend");

		public static readonly int DISTANCE_ID = global::UnityEngine.Shader.PropertyToID("_Distance");

		public static readonly int DST_BLEND_ID = global::UnityEngine.Shader.PropertyToID("_DstBlend");

		public static readonly int ELAPSED_TIME_ID = global::UnityEngine.Shader.PropertyToID("_ElapsedTime");

		public static readonly int FADE_OUT_ID = global::UnityEngine.Shader.PropertyToID("_FadeOut");

		public static readonly int FOCAL_REGION_ID = global::UnityEngine.Shader.PropertyToID("_FocalRegion");

		public static readonly int FOG_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_FogColor");

		public static readonly int FOG_FACTOR_ID = global::UnityEngine.Shader.PropertyToID("_FogFactor");

		public static readonly int INCIDENT_LIGHT_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_IncidentLightColor");

		public static readonly int INCIDENT_LIGHT_VECTOR_ID = global::UnityEngine.Shader.PropertyToID("_IncidentLightVector");

		public static readonly int INFLUENCE_ID = global::UnityEngine.Shader.PropertyToID("_Influence");

		public static readonly int INTENSITY_ID = global::UnityEngine.Shader.PropertyToID("_Intensity");

		public static readonly int LIGHT_VECTOR_ID = global::UnityEngine.Shader.PropertyToID("_LightVector");

		public static readonly int LINE_ID = global::UnityEngine.Shader.PropertyToID("_Line");

		public static readonly int PERFORMANCE_ELAPSED_TIME_ID = global::UnityEngine.Shader.PropertyToID("_PerformanceElapsedTime");

		public static readonly int LOCAL_TIME_ID = global::UnityEngine.Shader.PropertyToID("_LocalTime");

		public static readonly int MAIN_TEX_ID = global::UnityEngine.Shader.PropertyToID("_MainTex");

		public static readonly int MAIN_TEX_ST_ID = global::UnityEngine.Shader.PropertyToID("_MainTex_ST");

		public static readonly int MASK_TEX_ID = global::UnityEngine.Shader.PropertyToID("_MaskTex");

		public static readonly int DITHER_TEX_ID = global::UnityEngine.Shader.PropertyToID("_DitherTex");

		public static readonly int DITHER_USE_ID = global::UnityEngine.Shader.PropertyToID("_UseDither");

		public static readonly int DITHER_ALPHA_ID = global::UnityEngine.Shader.PropertyToID("_DitherAlpha");

		public static readonly int MONOCHROME_ID = global::UnityEngine.Shader.PropertyToID("_Monochhrome");

		public static readonly int OFFSET_X_ID = global::UnityEngine.Shader.PropertyToID("_OffsetX");

		public static readonly int OFFSET_Y_ID = global::UnityEngine.Shader.PropertyToID("_OffsetY");

		public static readonly int PENLIGHT_BOUNDS_ID = global::UnityEngine.Shader.PropertyToID("_Bounds");

		public static readonly int PENLIGHT_PATTERN_THRESHOLD_ID = global::UnityEngine.Shader.PropertyToID("_PatternThreshold");

		public static readonly int PENLIGHT_PATTERN_FADE_ID = global::UnityEngine.Shader.PropertyToID("_PatternFade");

		public static readonly int PENLIGHT_PATTERN_FADE_PRESET_ID = global::UnityEngine.Shader.PropertyToID("_PatternFadePreset");

		public static readonly int PENLIGHT_PATTERN_ANIMATION_ID = global::UnityEngine.Shader.PropertyToID("_PatternAnimation");

		public static readonly int PENLIGHT_PATTERN_ANIMATION_OFFSET_ID = global::UnityEngine.Shader.PropertyToID("_PatternAnimationOffset");

		public static readonly int PENLIGHT_PATTERN_COLOR_OFFSET_ID = global::UnityEngine.Shader.PropertyToID("_PatternColorOffset");

		public static readonly int PENLIGHT_PATTERN_ANIMATION_UV_ROTATION_ID = global::UnityEngine.Shader.PropertyToID("_PatternAnimationUVRotation");

		public static readonly int PENLIGHT_PATTERN_COLOR_UV_ROTAION_ID = global::UnityEngine.Shader.PropertyToID("_PatternColorUVRotation");

		public static readonly int PENLIGHT_PATTERN_MASK_THRESHOLD_ID = global::UnityEngine.Shader.PropertyToID("_PatternMaskThreshold");

		public static readonly int SAMPLING_DISTANCE_ID = global::UnityEngine.Shader.PropertyToID("_SamplingDistance");

		public static readonly int SATURATION_ID = global::UnityEngine.Shader.PropertyToID("_Saturation");

		public static readonly int SOLARISATION_ID = global::UnityEngine.Shader.PropertyToID("_Solarisation");

		public static readonly int MAIN_CAMERA_UV_SCROLL_OFFSET_ID = global::UnityEngine.Shader.PropertyToID("_MainCameraUvScrollOffset");

		public static readonly int MAIN_CAMERA_UV_SCROLL_WRAP_MODE_ID = global::UnityEngine.Shader.PropertyToID("_MainCameraUvScrollWrapMode");

		public static readonly int MAIN_CAMERA_UV_SCROLL_APPLY_TO_SCREEN_POS_ID = global::UnityEngine.Shader.PropertyToID("_MainCameraUvScrollApplyToScreenPos");

		public static readonly int SAT_ALPHA_ID = global::UnityEngine.Shader.PropertyToID("_SatAlpha");

		public static readonly int SAT_ID = global::UnityEngine.Shader.PropertyToID("_Sat");

		public static readonly int SAT_TEX_ID = global::UnityEngine.Shader.PropertyToID("_SatTex");

		public static readonly int SCALE_ID = global::UnityEngine.Shader.PropertyToID("_Scale");

		public static readonly int SCATTER_ID = global::UnityEngine.Shader.PropertyToID("_Scatter");

		public static readonly int SCATTER_WEIGHT_ID = global::UnityEngine.Shader.PropertyToID("_ScatterWeight");

		public static readonly int SEKAI_ALL_LIGHT_INTENSITY_ID = global::UnityEngine.Shader.PropertyToID("_SekaiAllLightIntensity");

		public static readonly int SEKAI_AMBIENT_LIGHT_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_SekaiAmbientLightColor");

		public static readonly int SEKAI_CHARACTER_AMBIENT_LIGHT_COLOR_ARRAY_ID = global::UnityEngine.Shader.PropertyToID("_SekaiCharacterAmbientLightColorArray");

		public static readonly int SEKAI_CHARACTER_AMBIENT_LIGHT_INTENSITY_ARRAY_ID = global::UnityEngine.Shader.PropertyToID("_SekaiCharacterAmbientLightIntensityArray");

		public static readonly int SEKAI_DIRECTIONAL_LIGHT_ID = global::UnityEngine.Shader.PropertyToID("_SekaiDirectionalLight");

		public static readonly int SEKAI_FOG_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_SekaiFogColor");

		public static readonly int SEKAI_FOG_FACTOR_ID = global::UnityEngine.Shader.PropertyToID("_SekaiFogFactor");

		public static readonly int SEKAI_GLOW_LIGHT_INTENSITY_ID = global::UnityEngine.Shader.PropertyToID("_SekaiGlowLightIntensity");

		public static readonly int SEKAI_LIGHT_INTENSITY_ID = global::UnityEngine.Shader.PropertyToID("_SekaiLightIntensity");

		public static readonly int SEKAI_RIM_LIGHT_ARRAY_ID = global::UnityEngine.Shader.PropertyToID("_SekaiRimLightArray");

		public static readonly int SEKAI_RIM_LIGHT_COLOR_ARRAY_ID = global::UnityEngine.Shader.PropertyToID("_SekaiRimLightColorArray");

		public static readonly int SEKAI_GLOBAL_SPOT_LIGHT_POS_ID = global::UnityEngine.Shader.PropertyToID("_SekaiGlobalSpotLightPos");

		public static readonly int SEKAI_GLOBAL_SPOT_LIGHT_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_SekaiGlobalSpotLightColor");

		public static readonly int SEKAI_GLOBAL_SPOT_LIGHT_RADIUS_NEAR_ID = global::UnityEngine.Shader.PropertyToID("_SekaiGlobalSpotLightRadiusNear");

		public static readonly int SEKAI_GLOBAL_SPOT_LIGHT_RADIUS_FAR_ID = global::UnityEngine.Shader.PropertyToID("_SekaiGlobalSpotLightRadiusFar");

		public static readonly int SEKAI_MONITOR_OBJECT_POSITION_ARRAY_ID = global::UnityEngine.Shader.PropertyToID("_MonitorObjectPositionArray");

		public static readonly int SEKAI_MONITOR_ACCESSORY_POSITION_ARRAY_ID = global::UnityEngine.Shader.PropertyToID("_MonitorAccessoryPositionArray");

		public static readonly int IS_ACCESSORY_ID = global::UnityEngine.Shader.PropertyToID("_IsAccessory");

		public static readonly int SHADOW_TEX_ID = global::UnityEngine.Shader.PropertyToID("_ShadowTex");

		public static readonly int SHEET_VALUE_ID = global::UnityEngine.Shader.PropertyToID("_SheetValue");

		public static readonly int SHINE_ID = global::UnityEngine.Shader.PropertyToID("_Shine");

		public static readonly int SOFT_MASK_RECT_ID = global::UnityEngine.Shader.PropertyToID("_SoftMaskRect");

		public static readonly int SOFT_MASK_TEX_ID = global::UnityEngine.Shader.PropertyToID("_SoftMaskTex");

		public static readonly int SOFT_MASK_TRANS_ID = global::UnityEngine.Shader.PropertyToID("_SoftMaskTrans");

		public static readonly int SRC_BLEND_ID = global::UnityEngine.Shader.PropertyToID("_SrcBlend");

		public static readonly int SUB_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_SubColor");

		public static readonly int BLEND_MODE_ID = global::UnityEngine.Shader.PropertyToID("_BlendMode");

		public static readonly int SUB_TEX_ID = global::UnityEngine.Shader.PropertyToID("_SubTex");

		public static readonly int SCREEN_DISTORTION_NOISE_TEXTURE_ID = global::UnityEngine.Shader.PropertyToID("_ScreenDistortionNoiseTexture");

		public static readonly int SWING_OFFEST_ID = global::UnityEngine.Shader.PropertyToID("_SwingOffset");

		public static readonly int TAP_EFFECT_PROJECTION_MATRIX_ID = global::UnityEngine.Shader.PropertyToID("_TapEffectProjectionMatrix");

		public static readonly int TAP_EFFECT_VIEW_MATRIX_ID = global::UnityEngine.Shader.PropertyToID("_TapEffectViewMatrix");

		public static readonly int TONE_RATIO_ID = global::UnityEngine.Shader.PropertyToID("_ToneRatio");

		public static readonly int TRANSITION_RANGE_ID = global::UnityEngine.Shader.PropertyToID("_TransitionRange");

		public static readonly int USE_PENLIGHT_PATTERN_MASK_ID = global::UnityEngine.Shader.PropertyToID("_UsePatternMask");

		public static readonly int POLAR_PATTERN_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_PolarPatternColor");

		public static readonly int POLAR_PATTERN_ANIMATION_ID = global::UnityEngine.Shader.PropertyToID("_PolarPatternAnimation");

		public static readonly int CUTIN_TRANSITION_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_CutInTransitionColor");

		public static readonly int CUTIN_TRANSITION_ID = global::UnityEngine.Shader.PropertyToID("_CutInTransition");

		public static readonly int VALUE_ID = global::UnityEngine.Shader.PropertyToID("_Value");

		public static readonly int VALUE_TEX_ID = global::UnityEngine.Shader.PropertyToID("_ValueTex");

		public static readonly int VECTOR_ID = global::UnityEngine.Shader.PropertyToID("_Vector");

		public static readonly int VIEW_THRESHOLD_ID = global::UnityEngine.Shader.PropertyToID("_ViewThreshold");

		public static readonly int CONSOLIDATION_RATE_Y = global::UnityEngine.Shader.PropertyToID("_ConsolidationRateY");

		public static readonly int WEIGHT_ID = global::UnityEngine.Shader.PropertyToID("_Weight");

		public static readonly int WORLD_SPACE_LIGHT_POS_0_ID = global::UnityEngine.Shader.PropertyToID("_WorldSpaceLightPos0");

		public static readonly int Z_WRITE_ID = global::UnityEngine.Shader.PropertyToID("_ZWrite");

		public static readonly int Z_TEST_ID = global::UnityEngine.Shader.PropertyToID("_ZTest");

		public static readonly int SCROLL_SPEED_ID = global::UnityEngine.Shader.PropertyToID("_ScrollSpeed");

		public static readonly int LEFT_PENLIGHT_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_LeftPenlightColor");

		public static readonly int RIGHT_PENLIGHT_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_RightPenlightColor");

		public static readonly int LEFT_PENLIGHT_ACTIVE_ID = global::UnityEngine.Shader.PropertyToID("_LeftPenlightActive");

		public static readonly int RIGHT_PENLIGHT_ACTIVE_ID = global::UnityEngine.Shader.PropertyToID("_RightPenlightActive");

		public static readonly int LEFT_PENLIGHT_POS_ID = global::UnityEngine.Shader.PropertyToID("_LeftPenlightParam");

		public static readonly int RIGHT_PENLIGHT_POS_ID = global::UnityEngine.Shader.PropertyToID("_RightPenlightParam");

		public static readonly int ENABLE_PENLIGHT_LIGHTING_ID = global::UnityEngine.Shader.PropertyToID("_EnablePenlightLighting");

		public static readonly int SKIN_TEX_ID = global::UnityEngine.Shader.PropertyToID("_SkinTex");

		public static readonly int ACCESSORY_TEX_ID = global::UnityEngine.Shader.PropertyToID("_AccessoryTex");

		public static readonly int PENLIGHT_BODY_TEX_ID = global::UnityEngine.Shader.PropertyToID("_PenlightBodyTex");

		public static readonly int PENLIGHT_LIGHT_TEX_ID = global::UnityEngine.Shader.PropertyToID("_PenlightLightTex");

		public static readonly int SKIN_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_SkinColor");

		public static readonly int POWER_ID = global::UnityEngine.Shader.PropertyToID("_Power");

		public static readonly int RIM_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_RimColor");

		public static readonly int TEXTURE_ANIMATION_VALUE_ID = global::UnityEngine.Shader.PropertyToID("_Value");

		public static readonly int EMISSION_ID = global::UnityEngine.Shader.PropertyToID("_Emission");

		public static readonly int EMISSION_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_EmissionColor");

		public static readonly int CLIP_THRESHOLD_ID = global::UnityEngine.Shader.PropertyToID("_ClipThreshold");

		public static readonly int CURRENT_START_FRAME_ID = global::UnityEngine.Shader.PropertyToID("_CurrentStartFrame");

		public static readonly int CURRENT_FRAME_ID = global::UnityEngine.Shader.PropertyToID("_CurrentFrame");

		public static readonly int CURRENT_START_TIME_ID = global::UnityEngine.Shader.PropertyToID("_CurrentStartTime");

		public static readonly int PREV_START_FRAME_ID = global::UnityEngine.Shader.PropertyToID("_PrevStartFrame");

		public static readonly int PREV_FRAME_ID = global::UnityEngine.Shader.PropertyToID("_PrevFrame");

		public static readonly int PREV_START_TIME_ID = global::UnityEngine.Shader.PropertyToID("_PrevStartTime");

		public static readonly int FADE_TIME_ID = global::UnityEngine.Shader.PropertyToID("_FadeTime");

		public static readonly int SPEED_ID = global::UnityEngine.Shader.PropertyToID("_Speed");

		public static readonly int MOB_AVATAR_CURRENT_TIME_ID = global::UnityEngine.Shader.PropertyToID("_MobAvatarCurrentTime");

		public static readonly int Y_AXIS_ID = global::UnityEngine.Shader.PropertyToID("_YAxis");

		public static readonly int CoCParams = global::UnityEngine.Shader.PropertyToID("_CoCParams");

		public static readonly int VIRTUAL_BADGE_LIGHT_DIR0_ID = global::UnityEngine.Shader.PropertyToID("_VirtualBadgeLightDir0");

		public static readonly int VIRTUAL_BADGE_LIGHT_DIR1_ID = global::UnityEngine.Shader.PropertyToID("_VirtualBadgeLightDir1");

		public static readonly int VIRTUAL_BADGE_LIGHT_DIR2_ID = global::UnityEngine.Shader.PropertyToID("_VirtualBadgeLightDir2");

		public static readonly int FADE_ID = global::UnityEngine.Shader.PropertyToID("_Fade");

		public static readonly int FADE_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_FadeColor");

		public static readonly int FILTER_TEX_ID = global::UnityEngine.Shader.PropertyToID("_FilterTex");

		public static readonly int FRONT_TEX_ID = global::UnityEngine.Shader.PropertyToID("_FrontTex");

		public static readonly int BACK_TEX_ID = global::UnityEngine.Shader.PropertyToID("_BackTex");

		public static readonly int RAMP_TEXTURE_ID = global::UnityEngine.Shader.PropertyToID("_RampTexture");

		public static readonly int USE_RAMP_ID = global::UnityEngine.Shader.PropertyToID("_UseRamp");

		public static readonly int MESH_FLARE_PARA_TEX_ID = global::UnityEngine.Shader.PropertyToID("_MeshFlareParaMainTex");

		public static readonly int MESH_FLARE_PARA_BLEND_SRC_ID = global::UnityEngine.Shader.PropertyToID("_MeshFlareParaBlendSrc");

		public static readonly int MESH_FLARE_PARA_BLEND_DST_ID = global::UnityEngine.Shader.PropertyToID("_MeshFlareParaBlendDst");

		public static readonly int MESH_FLARE_PARA_COLOR_ID = global::UnityEngine.Shader.PropertyToID("_MeshFlareParaColor");

		public static readonly int MESH_FLARE_PARA_ZTEST_ID = global::UnityEngine.Shader.PropertyToID("_MeshFlareParaZTest");

		public static readonly int USE_SPECULAR = global::UnityEngine.Shader.PropertyToID("_USE_SPECULAR");
	}
}
