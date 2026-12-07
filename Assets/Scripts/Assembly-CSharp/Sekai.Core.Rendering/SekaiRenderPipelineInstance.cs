using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	public class SekaiRenderPipelineInstance : global::UnityEngine.Rendering.RenderPipeline
	{
		private readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.Camera, global::Sekai.Core.Rendering.SekaiRenderLoop> renderLoopMap;

		private global::UnityEngine.RenderTexture screenShotRenderTexture;

		public SekaiRenderPipelineAsset Asset { get; }

		public RenderLightingParameter LightingParameter { get; }

		public SekaiRenderPipelineInstance(SekaiRenderPipelineAsset asset)
		{
			Asset = asset;
			renderLoopMap = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Camera, global::Sekai.Core.Rendering.SekaiRenderLoop>();
			LightingParameter = new RenderLightingParameter();
		}

		protected override void Render(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera[] cameras)
		{
			global::UnityEngine.Rendering.RenderPipeline.BeginFrameRendering(context, cameras);
			global::UnityEngine.Rendering.GraphicsSettings.useScriptableRenderPipelineBatching = Asset.UseSRPBatcher;
			UpdateLightingParameter();
			int num = cameras.Length;
			global::UnityEngine.Rendering.ScriptableRenderContext context2;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				bool flag = false;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.Dictionary<global::UnityEngine.Camera, global::Sekai.Core.Rendering.SekaiRenderLoop> dictionary = renderLoopMap;
					if (dictionary == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Camera camera = cameras[(nint)num2];
					SekaiRenderLoop sekaiRenderLoop;
					if (dictionary.TryGetValue(camera, out var value))
					{
						sekaiRenderLoop = value;
					}
					else
					{
						sekaiRenderLoop = new SekaiRenderLoop(this);
						renderLoopMap[camera] = sekaiRenderLoop;
					}
					RenderCameraSettings.Data cameraData = sekaiRenderLoop.CurrentPassData.CameraData;
					global::UnityEngine.RenderTexture renderTexture;
					if (cameraData != null && cameraData.CameraType == RenderCameraSettings.CameraType.Main)
					{
						if (!(screenShotRenderTexture != null))
						{
							renderTexture = null;
						}
						else
						{
							renderTexture = screenShotRenderTexture;
							flag = true;
						}
					}
					else
					{
						renderTexture = null;
					}
					global::UnityEngine.Rendering.RenderPipeline.BeginCameraRendering(context, camera);
					UpdateCameraShaderProperty(camera, cameraData);
					sekaiRenderLoop.Render(context, camera, renderTexture);
					global::UnityEngine.Rendering.RenderPipeline.EndCameraRendering(context, camera);
					int num4 = cameras.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				if (!flag)
				{
					context2 = context;
					context2.Submit();
					global::UnityEngine.Rendering.RenderPipeline.EndFrameRendering(context2, cameras);
					return;
				}
				screenShotRenderTexture.Release();
				screenShotRenderTexture = null;
			}
			context2 = context;
			context2.Submit();
			global::UnityEngine.Rendering.RenderPipeline.EndFrameRendering(context2, cameras);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposed || !disposing)
			{
				return;
			}
			foreach (SekaiRenderLoop value in renderLoopMap.Values)
			{
				value.Dispose();
			}
		}

		private void UpdateLightingParameter()
		{
			global::UnityEngine.Shader.globalMaximumLOD = (int)Asset.Quality;
			if (Asset.UseDepthFade)
			{
				global::UnityEngine.Shader.EnableKeyword("USE_DEPTHFADE");
			}
			else
			{
				global::UnityEngine.Shader.DisableKeyword("USE_DEPTHFADE");
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderProperty).TypeHandle);
			global::UnityEngine.Shader.SetGlobalFloat(value: LightingParameter.GlobalScreenFade, nameID: RenderProperty.GlobalScreenFadeProperty);
			global::UnityEngine.Shader.SetGlobalColor(value: LightingParameter.GlobalScreenFadeColor, nameID: RenderProperty.GlobalScreenFadeColorProperty);
			global::UnityEngine.Shader.SetGlobalFloat(value: LightingParameter.GlobalIntensity, nameID: RenderProperty.GlobalIntensityProperty);
			RenderLightingParameter renderLightingParameter = LightingParameter;
			float x = renderLightingParameter.DirectionalLightVector.x;
			float y = renderLightingParameter.DirectionalLightVector.y;
			float z = renderLightingParameter.DirectionalLightVector.z;
			global::UnityEngine.Shader.SetGlobalVector(RenderProperty.DirectionalLightVectorProperty, new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z
			});
			RenderLightingParameter renderLightingParameter2 = LightingParameter;
			float x2 = renderLightingParameter2.FogFactor.x;
			float y2 = renderLightingParameter2.FogFactor.y;
			global::UnityEngine.Shader.SetGlobalVector(RenderProperty.FogFactorProperty, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y2
			});
			RenderLightingParameter renderLightingParameter3 = LightingParameter;
			float r = renderLightingParameter3.FogColor.r;
			float g = renderLightingParameter3.FogColor.g;
			float globalIntensity = renderLightingParameter3.GlobalIntensity;
			float b = renderLightingParameter3.FogColor.b;
			float a = renderLightingParameter3.FogColor.a;
			global::UnityEngine.Shader.SetGlobalColor(RenderProperty.FogColorProperty, new global::UnityEngine.Color
			{
				r = r * globalIntensity,
				g = g * globalIntensity,
				b = b * globalIntensity,
				a = a * globalIntensity
			});
			RenderLightingParameter renderLightingParameter4 = LightingParameter;
			float x3 = renderLightingParameter4.HeightFogFactor.x;
			float y3 = renderLightingParameter4.HeightFogFactor.y;
			global::UnityEngine.Shader.SetGlobalVector(RenderProperty.HeightFogFactorProperty, new global::UnityEngine.Vector4
			{
				x = x3,
				y = y3
			});
			RenderLightingParameter renderLightingParameter5 = LightingParameter;
			float r2 = renderLightingParameter5.HeightFogColor.r;
			float g2 = renderLightingParameter5.HeightFogColor.g;
			float globalIntensity2 = renderLightingParameter5.GlobalIntensity;
			float b2 = renderLightingParameter5.HeightFogColor.b;
			float a2 = renderLightingParameter5.HeightFogColor.a;
			global::UnityEngine.Shader.SetGlobalColor(RenderProperty.HeightFogColorProperty, new global::UnityEngine.Color
			{
				r = r2 * globalIntensity2,
				g = g2 * globalIntensity2,
				b = b2 * globalIntensity2,
				a = a2 * globalIntensity2
			});
			global::UnityEngine.Shader.SetGlobalColor(value: LightingParameter.AmbientLightColor, nameID: RenderProperty.AmbientLightColorProperty);
			global::UnityEngine.Shader.SetGlobalFloat(value: LightingParameter.AmbientLightIntensity, nameID: RenderProperty.AmbientLightIntensityProperty);
			global::UnityEngine.Shader.SetGlobalVectorArray(values: LightingParameter.StagePointLightColorArray, nameID: RenderProperty.StagePointLightColorArrayProperty);
			global::UnityEngine.Shader.SetGlobalVectorArray(values: LightingParameter.StagePointLightPositionArray, nameID: RenderProperty.StagePointLightPositionArrayProperty);
			global::UnityEngine.Shader.SetGlobalVectorArray(values: LightingParameter.StagePointLightNearFarArray, nameID: RenderProperty.StagePointLightNearFarArrayProperty);
			global::UnityEngine.Shader.SetGlobalVectorArray(values: LightingParameter.CharacterAmbientLightColorArray, nameID: RenderProperty.CharacterAmbientLightColorArrayProperty);
			global::UnityEngine.Shader.SetGlobalFloatArray(values: LightingParameter.CharacterAmbientLightIntensityArray, nameID: RenderProperty.CharacterAmbientLightIntensityArrayProperty);
			global::UnityEngine.Shader.SetGlobalFloatArray(values: LightingParameter.CharacterAmbientLightBrightnessArray, nameID: RenderProperty.CharacterAmbientLightBrightnessArrayProperty);
			global::UnityEngine.Shader.SetGlobalColor(value: LightingParameter.CharacterRimColor, nameID: RenderProperty.CharacterRimColorProperty);
			RenderLightingParameter renderLightingParameter6 = LightingParameter;
			float x4 = renderLightingParameter6.CharacterRimVector.x;
			float y4 = renderLightingParameter6.CharacterRimVector.y;
			float z2 = renderLightingParameter6.CharacterRimVector.z;
			global::UnityEngine.Shader.SetGlobalVector(RenderProperty.CharacterRimVectorProperty, new global::UnityEngine.Vector4
			{
				x = x4,
				y = y4,
				z = z2
			});
			global::UnityEngine.Shader.SetGlobalFloat(RenderProperty.CharacterRimIntensity, LightingParameter.CharacterRimIntensity * 10f);
			global::UnityEngine.Shader.SetGlobalFloat(value: LightingParameter.CharacterRimBrightness, nameID: RenderProperty.CharacterRimBrightness);
			global::UnityEngine.Shader.SetGlobalFloat(RenderProperty.UseCharacterHsvcProperty, LightingParameter.UseCharacterHsvc ? 1f : 0f);
			float characterHue = LightingParameter.CharacterHue;
			int characterHueSinAngleProperty = RenderProperty.CharacterHueSinAngleProperty;
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(characterHue * (float)3.141592653589793 + characterHue * (float)3.141592653589793, ref sine, ref cosine);
			global::UnityEngine.Shader.SetGlobalFloat(characterHueSinAngleProperty, sine);
			global::UnityEngine.Shader.SetGlobalFloat(RenderProperty.CharacterHueCosAngleProperty, cosine);
			global::UnityEngine.Shader.SetGlobalFloat(value: LightingParameter.CharacterSaturation, nameID: RenderProperty.CharacterSaturationProperty);
			global::UnityEngine.Shader.SetGlobalFloat(value: LightingParameter.CharacterValue, nameID: RenderProperty.CharacterValueProperty);
			global::UnityEngine.Shader.SetGlobalFloat(value: LightingParameter.CharacterContrast, nameID: RenderProperty.CharacterContrastProperty);
			global::UnityEngine.Shader.SetGlobalFloat(RenderProperty.UseStageHsvcProperty, LightingParameter.UseStageHsvc ? 1f : 0f);
			float stageHue = LightingParameter.StageHue;
			int stageHueSinAngleProperty = RenderProperty.StageHueSinAngleProperty;
			float sine2 = default;
			float cosine2 = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(stageHue * (float)3.141592653589793 + stageHue * (float)3.141592653589793, ref sine2, ref cosine2);
			global::UnityEngine.Shader.SetGlobalFloat(stageHueSinAngleProperty, sine2);
			global::UnityEngine.Shader.SetGlobalFloat(RenderProperty.StageHueCosAngleProperty, cosine2);
			global::UnityEngine.Shader.SetGlobalFloat(value: LightingParameter.StageSaturation, nameID: RenderProperty.StageSaturationProperty);
			global::UnityEngine.Shader.SetGlobalFloat(value: LightingParameter.StageValue, nameID: RenderProperty.StageValueProperty);
			global::UnityEngine.Shader.SetGlobalFloat(value: LightingParameter.StageContrast, nameID: RenderProperty.StageContrastProperty);
			RenderLightingParameter renderLightingParameter7 = LightingParameter;
			global::UnityEngine.Texture3D lut3DTexture = renderLightingParameter7.Lut3DTexture;
			float num = renderLightingParameter7.LutBlend;
			float x5 = renderLightingParameter7.LutPoint.x;
			float y5 = renderLightingParameter7.LutPoint.y;
			float x6 = renderLightingParameter7.NonLutPoint.x;
			float y6 = renderLightingParameter7.NonLutPoint.y;
			if (!lut3DTexture)
			{
				num = 0f;
			}
			else
			{
				global::UnityEngine.Shader.SetGlobalTexture(RenderProperty.Lut3DTex, lut3DTexture);
				global::UnityEngine.Shader.SetGlobalFloat(RenderProperty.LutHalfCol, 0.5f / (float)lut3DTexture.width);
				global::UnityEngine.Shader.SetGlobalFloat(RenderProperty.LutThreshold, (float)(lut3DTexture.width + -1) / (float)lut3DTexture.width);
				global::UnityEngine.Shader.SetGlobalVector(RenderProperty.NonLutPosition, new global::UnityEngine.Vector4
				{
					x = x6,
					y = y6
				});
				float w = (((float)global::System.Math.Sqrt((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6)) != 0f) ? (1f / (float)global::System.Math.Sqrt((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6)) / (float)global::System.Math.Sqrt((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6))) : 0f);
				global::UnityEngine.Shader.SetGlobalVector(RenderProperty.LutVector, new global::UnityEngine.Vector4
				{
					x = x5 - x6,
					y = y5 - y6,
					z = (float)global::System.Math.Sqrt((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6)),
					w = w
				});
			}
			global::UnityEngine.Shader.SetGlobalFloat(RenderProperty.LutBlend, num);
			if (num > 0f)
			{
				if (!lut3DTexture)
				{
					global::UnityEngine.Shader.DisableKeyword("USE_COLOR_LUT");
				}
				else
				{
					global::UnityEngine.Shader.EnableKeyword("USE_COLOR_LUT");
				}
			}
			else
			{
				global::UnityEngine.Shader.DisableKeyword("USE_COLOR_LUT");
			}
		}

		private void UpdateCameraShaderProperty(global::UnityEngine.Camera camera, RenderCameraSettings.Data cameraData)
		{
			(global::UnityEngine.Color, global::UnityEngine.Vector4) flareLightFactor = RenderUtility.GetFlareLightFactor(LightingParameter, camera);
			global::UnityEngine.Shader.SetGlobalVector(RenderProperty.FlareLightFactorProperty, flareLightFactor.Item2);
			float globalIntensity = LightingParameter.GlobalIntensity;
			global::UnityEngine.Shader.SetGlobalColor(RenderProperty.FlareLightColorProperty, new global::UnityEngine.Color
			{
				r = flareLightFactor.Item1.r * globalIntensity,
				g = flareLightFactor.Item1.g * globalIntensity,
				b = flareLightFactor.Item1.b * globalIntensity,
				a = flareLightFactor.Item1.a * globalIntensity
			});
			int num = ((cameraData == null) ? 1 : (((!cameraData.EnableMultiResolutionRendering) ? 1 : 0) & 1));
			global::UnityEngine.Shader.SetGlobalFloat(RenderProperty.LowResolutionRenderingBias, (num == 0) ? 0.01f : 0f);
			global::UnityEngine.Shader.SetGlobalFloat(RenderProperty.LowResolutionRenderingViewDirBias, (num == 0) ? 0.15f : 0f);
		}

		public void TakeScreenShot(global::UnityEngine.RenderTexture screenShotRenderTexture)
		{
			this.screenShotRenderTexture = screenShotRenderTexture;
		}
	}
}
