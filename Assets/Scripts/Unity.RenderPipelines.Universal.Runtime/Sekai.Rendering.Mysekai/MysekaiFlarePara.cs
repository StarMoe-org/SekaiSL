using System;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiFlarePara
	{
		private static class ShaderPropertyId
		{
			public static readonly int ScreenFlareColor = global::UnityEngine.Shader.PropertyToID("_MysekaiScreenFlareColor");

			public static readonly int ScreenFlareColor2 = global::UnityEngine.Shader.PropertyToID("_MysekaiScreenFlareColor2");

			public static readonly int ScreenFlareParam1 = global::UnityEngine.Shader.PropertyToID("_MysekaiScreenFlareParam1");

			public static readonly int ScreenFlareParam2 = global::UnityEngine.Shader.PropertyToID("_MysekaiScreenFlareParam2");

			public static readonly int SunFlareColor = global::UnityEngine.Shader.PropertyToID("_MysekaiSunFlareColor");

			public static readonly int SunFlareColor2 = global::UnityEngine.Shader.PropertyToID("_MysekaiSunFlareColor2");

			public static readonly int SunFlareParam1 = global::UnityEngine.Shader.PropertyToID("_MysekaiSunFlareParam1");

			public static readonly int SunFlareParam2 = global::UnityEngine.Shader.PropertyToID("_MysekaiSunFlareParam2");
		}

		private static class ShaderKeywordStrings
		{
			public const string ScreenFlarePara = "_SCREEN_FLAREPARA";

			public const string SunFlarePara = "_SUN_FLAREPARA";
		}

		private readonly global::UnityEngine.Rendering.ProfilingSampler _screenFlareProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Mysekai.ScreenFlarePara");

		private readonly global::UnityEngine.Rendering.ProfilingSampler _sunFlareProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Mysekai.SunFlarePara");

		private MysekaiFlareParaVolume _flareParaVolume;

		private bool IsScreenFlareActive
		{
			get
			{
				if (_flareParaVolume != null)
				{
					return _flareParaVolume.IsScreenFlareActive();
				}
				return false;
			}
		}

		private bool IsSunFlareActive
		{
			get
			{
				if (_flareParaVolume != null)
				{
					return _flareParaVolume.IsSunFlareActive();
				}
				return false;
			}
		}

		public void Render(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material uberMaterial, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			_flareParaVolume = global::UnityEngine.Rendering.VolumeManager.instance.stack.GetComponent<MysekaiFlareParaVolume>();
			RenderScreenFlare(cmd, uberMaterial, ref renderingData);
			RenderSunFlare(cmd, uberMaterial, ref renderingData);
		}

		private void RenderScreenFlare(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material uberMaterial, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (IsScreenFlareActive)
			{
				uberMaterial.EnableKeyword("_SCREEN_FLAREPARA");
				global::UnityEngine.Rendering.ProfilingSampler screenFlareProfilingSampler = _screenFlareProfilingSampler;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				using (new global::UnityEngine.Rendering.ProfilingScope(cmd, screenFlareProfilingSampler))
				{
					MysekaiFlareParaVolume flareParaVolume = _flareParaVolume;
					global::UnityEngine.Rendering.ClampedFloatParameter screenFlareDirection = flareParaVolume.screenFlareDirection;
					global::UnityEngine.Rendering.ColorParameter screenFlareColor = flareParaVolume.screenFlareColor1;
					global::UnityEngine.Rendering.ColorParameter screenFlareColor2 = flareParaVolume.screenFlareColor2;
					global::UnityEngine.Rendering.ClampedFloatParameter screenFlareOffset = flareParaVolume.screenFlareOffset1;
					global::UnityEngine.Rendering.ClampedFloatParameter screenFlareOffset2 = flareParaVolume.screenFlareOffset2;
					global::UnityEngine.Rendering.ClampedFloatParameter screenFlareExponent = flareParaVolume.screenFlareExponent;
					global::UnityEngine.Rendering.ClampedFloatParameter screenFlareIntensity = flareParaVolume.screenFlareIntensity;
					float sine = default;
					float cosine = default;
					global::ReSekai.Decompiler.NativeImports.sincosf(screenFlareDirection.value * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
					float value = screenFlareOffset.value;
					float value2 = screenFlareOffset2.value;
					float value3 = screenFlareIntensity.value;
					float value4 = screenFlareExponent.value;
					cmd.SetGlobalColor(ShaderPropertyId.ScreenFlareColor, screenFlareColor.value);
					cmd.SetGlobalColor(ShaderPropertyId.ScreenFlareColor2, screenFlareColor2.value);
					cmd.SetGlobalVector(ShaderPropertyId.ScreenFlareParam1, new global::UnityEngine.Vector4
					{
						x = cosine,
						y = sine,
						z = value,
						w = value2
					});
					cmd.SetGlobalVector(ShaderPropertyId.ScreenFlareParam2, new global::UnityEngine.Vector4
					{
						x = value3,
						y = value4
					});
					return;
				}
			}
			uberMaterial.DisableKeyword("_SCREEN_FLAREPARA");
		}

		private void RenderSunFlare(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material uberMaterial, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (IsSunFlareActive)
			{
				uberMaterial.EnableKeyword("_SUN_FLAREPARA");
				global::UnityEngine.Rendering.ProfilingSampler sunFlareProfilingSampler = _sunFlareProfilingSampler;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sunFlareProfilingSampler))
				{
					MysekaiFlareParaVolume flareParaVolume = _flareParaVolume;
					global::UnityEngine.Rendering.ColorParameter sunFlareColor = flareParaVolume.sunFlareColor1;
					global::UnityEngine.Rendering.ColorParameter sunFlareColor2 = flareParaVolume.sunFlareColor2;
					global::UnityEngine.Rendering.ClampedFloatParameter sunFlareOffset = flareParaVolume.sunFlareOffset1;
					global::UnityEngine.Rendering.ClampedFloatParameter sunFlareOffset2 = flareParaVolume.sunFlareOffset2;
					global::UnityEngine.Rendering.ClampedFloatParameter sunFlareExponent = flareParaVolume.sunFlareExponent;
					(global::UnityEngine.Vector2, float) sunFlareParameter = GetSunFlareParameter(ref renderingData, flareParaVolume);
					float value = sunFlareOffset.value;
					float value2 = sunFlareOffset2.value;
					float value3 = sunFlareExponent.value;
					cmd.SetGlobalColor(ShaderPropertyId.SunFlareColor, sunFlareColor.value);
					cmd.SetGlobalColor(ShaderPropertyId.SunFlareColor2, sunFlareColor2.value);
					cmd.SetGlobalVector(ShaderPropertyId.SunFlareParam1, new global::UnityEngine.Vector4
					{
						x = sunFlareParameter.Item1.x,
						y = sunFlareParameter.Item1.y,
						z = value,
						w = value2
					});
					cmd.SetGlobalVector(ShaderPropertyId.SunFlareParam2, new global::UnityEngine.Vector4
					{
						x = sunFlareParameter.Item2,
						y = value3
					});
					return;
				}
			}
			uberMaterial.DisableKeyword("_SUN_FLAREPARA");
		}

		private static (global::UnityEngine.Vector2 screenDirection, float intensity) GetSunFlareParameter(ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, MysekaiFlareParaVolume flareParaVolume)
		{
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			float x = MysekaiLightSettings.DirectionalLightVector.x;
			float y = MysekaiLightSettings.DirectionalLightVector.y;
			float z = MysekaiLightSettings.DirectionalLightVector.z;
			global::UnityEngine.Vector4 vector = camera.transform.localToWorldMatrix.inverse * new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z
			};
			float value = flareParaVolume.sunFlareIntensity.value;
			(global::UnityEngine.Vector2, float) result = default;
			global::UnityEngine.Vector2 item = new global::UnityEngine.Vector2
			{
				x = vector.x,
				y = vector.y
			};
			float num5;
			if (!(vector.z < 0f))
			{
				float z2 = vector.z;
				float num = 1f;
				float num2 = z2;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num5 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
			}
			else
			{
				num5 = 0f;
			}
			result = (item, num5 * value);
			return result;
		}
	}
}
