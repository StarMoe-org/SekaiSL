using UnityEngine;

namespace Sekai.Core.Live
{
	public interface IPostEffect
	{
		void SetTransitionRange(float transitionRange);

		void SetFocalRegion(float focalRegion);

		void SetAperture(float aperture);

		void SetFocalLength(float focalLength);

		void SetDisableForeBokeh(bool disableForeBokeh);

		void SetBloomIntensity(float intensity);

		void SetBloomScatter(float scatter);

		void SetBloomUseBlend(bool useBlend);

		void SetLightOverlayBrightColor(global::UnityEngine.Color brightColor);

		void SetLightOverlayDarkColor(global::UnityEngine.Color darkColor);

		void SetLightOverlayBrightPosition(global::UnityEngine.Vector2 brightPosition);

		void SetLightOverlayDarkPosition(global::UnityEngine.Vector2 darkPosition);

		void SetIncidentLight(int order, int incidentLightType, global::UnityEngine.Color color, global::UnityEngine.Vector2 position, float length);

		void SetSat(float sat);

		void SetSatAlpha(float satAlpha);

		void SetSaturationModuleSaturation(float saturation);

		void SetDirectionalBlurParamType(int type);

		void SetDirectionalBlurStrength(float blurStrength);

		void SetDirectionalBlurDirection(float blurDirection);

		void SetRadialBlurStrength(float blurStrength);

		void SetRadialBlurCenterPosition(global::UnityEngine.Vector2 center);

		void SetSolarization(float solarization);

		void SetFadeOutBeforeProp(float fadeOutBeforeProp);

		void SetFadeOutBeforePropLerp(float fadeOutBeforePropLerp);

		void SetFadeOut(float fadeOut);

		void SetFadeOutLerp(float fadeOutLerp);

		void SetDistortionIntensity(float value);

		void SetDistortionScale(float value);

		void SetDistortionOffset(float value);

		void SetDistortionUseNoiseTexture(bool value);

		void SetDistortionTexture(global::UnityEngine.Texture value);

		void SetDistortionNoiseTextureScale(global::UnityEngine.Vector2 scale);

		void SetDistortionNoiseUVScrollSpeed(global::UnityEngine.Vector2 speed);

		void SetDistortionTime(float time);

		void SetChromaticAberrationParamType(int type);

		void SetChromaticAberrationOffsetR(global::UnityEngine.Vector2 value);

		void SetChromaticAberrationOffsetG(global::UnityEngine.Vector2 value);

		void SetChromaticAberrationOffsetB(global::UnityEngine.Vector2 value);

		void SetChromaticAberrationSceleRgb(global::UnityEngine.Vector3 scale);

		void SetMainCameraUvScrollOffset(global::UnityEngine.Vector2 offset);

		void SetMainCameraUvScrollWrapMode(MainCameraUvScrollWrapMode wrapMode);

		void SetMainCameraUvScrollApplyToScreenPos(bool enable);

		void SetVignetteColor(global::UnityEngine.Color value);

		void SetVignetteCenterX(float value);

		void SetVignetteCenterY(float value);

		void SetVignetteIntensity(float value);

		void SetVignetteSmoothness(float value);

		void SetVignetteRoundness(float value);
	}
}
