using UnityEngine.Rendering;
using UnityEngine.XR;

namespace UnityEngine.Experimental.Rendering
{
	internal static class XRMirrorView
	{
		private static readonly global::UnityEngine.MaterialPropertyBlock s_MirrorViewMaterialProperty = new global::UnityEngine.MaterialPropertyBlock();

		private static readonly global::UnityEngine.Rendering.ProfilingSampler k_MirrorViewProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("XR Mirror View");

		private static readonly int k_SourceTex = global::UnityEngine.Shader.PropertyToID("_SourceTex");

		private static readonly int k_SourceTexArraySlice = global::UnityEngine.Shader.PropertyToID("_SourceTexArraySlice");

		private static readonly int k_ScaleBias = global::UnityEngine.Shader.PropertyToID("_ScaleBias");

		private static readonly int k_ScaleBiasRt = global::UnityEngine.Shader.PropertyToID("_ScaleBiasRt");

		private static readonly int k_SRGBRead = global::UnityEngine.Shader.PropertyToID("_SRGBRead");

		private static readonly int k_SRGBWrite = global::UnityEngine.Shader.PropertyToID("_SRGBWrite");

		private static readonly int k_MaxNits = global::UnityEngine.Shader.PropertyToID("_MaxNits");

		private static readonly int k_SourceMaxNits = global::UnityEngine.Shader.PropertyToID("_SourceMaxNits");

		private static readonly int k_SourceHDREncoding = global::UnityEngine.Shader.PropertyToID("_SourceHDREncoding");

		private static readonly int k_ColorTransform = global::UnityEngine.Shader.PropertyToID("_ColorTransform");

		internal static void RenderMirrorView(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Camera camera, global::UnityEngine.Material mat, global::UnityEngine.XR.XRDisplaySubsystem display)
		{
			if (global::UnityEngine.Application.platform == global::UnityEngine.RuntimePlatform.Android)
			{
				if (display == null || !global::UnityEngine.Rendering.XRGraphicsAutomatedTests.running)
				{
					return;
				}
			}
			else if (display == null)
			{
				return;
			}
			if (!display.running || mat == null)
			{
				return;
			}
			int preferredMirrorBlitMode = display.GetPreferredMirrorBlitMode();
			if (display.GetMirrorViewBlitDesc(null, out var outDesc, preferredMirrorBlitMode))
			{
				global::UnityEngine.Rendering.ProfilingSampler sampler = k_MirrorViewProfilingSampler;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
				{
					global::UnityEngine.Rendering.RenderTargetIdentifier renderTarget;
					if (camera.targetTexture != null)
					{
						renderTarget = camera.targetTexture;
					}
					else
					{
						renderTarget = default;
						renderTarget = new global::UnityEngine.Rendering.RenderTargetIdentifier(global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget);
					}
					cmd.SetRenderTarget(renderTarget);
					if (!outDesc.nativeBlitAvailable)
					{
						if (outDesc.blitParamsCount >= 1)
						{
							global::UnityEngine.XR.XRDisplaySubsystem.XRMirrorViewBlitDesc xRMirrorViewBlitDesc = outDesc;
							int num = 0;
							while (true)
							{
								xRMirrorViewBlitDesc.GetBlitParameter(num, out var blitParameter);
								float w;
								float y;
								if (!(camera.targetTexture != null) && camera.cameraType != global::UnityEngine.CameraType.SceneView && camera.cameraType != global::UnityEngine.CameraType.Preview)
								{
									float height = ((global::UnityEngine.Rect)blitParameter.srcRect).height;
									w = ((global::UnityEngine.Rect)blitParameter.srcRect).y;
									y = height;
								}
								else
								{
									float num2 = -((global::UnityEngine.Rect)blitParameter.srcRect).height;
									w = ((global::UnityEngine.Rect)blitParameter.srcRect).y + ((global::UnityEngine.Rect)blitParameter.srcRect).height;
									y = num2;
								}
								global::UnityEngine.HDROutputSettings main = global::UnityEngine.HDROutputSettings.main;
								if (blitParameter.srcHdrEncoded || main.active)
								{
									global::UnityEngine.ColorGamut gamut = (main.active ? main.displayColorGamut : global::UnityEngine.ColorGamut.sRGB);
									global::UnityEngine.ColorPrimaries colorPrimaries = global::UnityEngine.ColorGamutUtility.GetColorPrimaries(gamut);
									global::UnityEngine.ColorPrimaries colorPrimaries2 = global::UnityEngine.ColorGamutUtility.GetColorPrimaries((global::UnityEngine.ColorGamut)(((byte)((blitParameter.srcHdrEncoded ? 1 : 0) & 1) << 31 >> 31) & (int)blitParameter.srcHdrColorGamut));
									global::UnityEngine.Rendering.HDROutputUtils.ConfigureHDROutput(s_MirrorViewMaterialProperty, gamut);
									global::UnityEngine.Rendering.HDROutputUtils.ConfigureHDROutput(mat, global::UnityEngine.Rendering.HDROutputUtils.Operation.ColorConversion | global::UnityEngine.Rendering.HDROutputUtils.Operation.ColorEncoding);
									bool colorEncodingForGamut = global::UnityEngine.Rendering.HDROutputUtils.GetColorEncodingForGamut((global::UnityEngine.ColorGamut)(((byte)((blitParameter.srcHdrEncoded ? 1 : 0) & 1) << 31 >> 31) & (int)blitParameter.srcHdrColorGamut), out var encoding);
									s_MirrorViewMaterialProperty.SetInteger(k_SourceHDREncoding, encoding);
									float m = global::UnityEngine.Matrix4x4.identity.m32;
									float m2 = global::UnityEngine.Matrix4x4.identity.m03;
									float m3 = global::UnityEngine.Matrix4x4.identity.m13;
									float m4 = global::UnityEngine.Matrix4x4.identity.m23;
									float m5 = global::UnityEngine.Matrix4x4.identity.m01;
									float m6 = global::UnityEngine.Matrix4x4.identity.m11;
									float m7 = global::UnityEngine.Matrix4x4.identity.m21;
									float m8 = global::UnityEngine.Matrix4x4.identity.m31;
									float m9 = global::UnityEngine.Matrix4x4.identity.m02;
									float m10 = global::UnityEngine.Matrix4x4.identity.m12;
									float m11 = global::UnityEngine.Matrix4x4.identity.m22;
									float m12 = global::UnityEngine.Matrix4x4.identity.m32;
									float m13 = global::UnityEngine.Matrix4x4.identity.m00;
									float m14 = global::UnityEngine.Matrix4x4.identity.m10;
									float m15 = global::UnityEngine.Matrix4x4.identity.m20;
									float m16 = global::UnityEngine.Matrix4x4.identity.m30;
									float m18;
									switch (colorPrimaries2)
									{
									default:
										m18 = 0f;
										break;
									case global::UnityEngine.ColorPrimaries.P3:
									{
										m13 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m00;
										m14 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m10;
										m15 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m20;
										m16 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m30;
										m5 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m01;
										m6 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m11;
										m7 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m21;
										m8 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m31;
										float m19 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m32;
										m2 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m03;
										m3 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m13;
										m4 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m23;
										m9 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m02;
										m10 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m12;
										m11 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m22;
										m12 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m32;
										m18 = global::UnityEngine.Rendering.ColorSpaceUtils.P3D65ToRec2020Mat.m33;
										break;
									}
									case global::UnityEngine.ColorPrimaries.Rec709:
									{
										float m17 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m32;
										m2 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m03;
										m3 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m13;
										m4 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m23;
										m5 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m01;
										m6 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m11;
										m7 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m21;
										m8 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m31;
										m9 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m02;
										m10 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m12;
										m11 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m22;
										m12 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m32;
										m13 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m00;
										m14 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m10;
										m15 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m20;
										m16 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m30;
										m18 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec709ToRec2020Mat.m33;
										break;
									}
									}
									float m20 = global::UnityEngine.Matrix4x4.identity.m32;
									float m21 = global::UnityEngine.Matrix4x4.identity.m03;
									float m22 = global::UnityEngine.Matrix4x4.identity.m13;
									float m23 = global::UnityEngine.Matrix4x4.identity.m23;
									float m24 = global::UnityEngine.Matrix4x4.identity.m01;
									float m25 = global::UnityEngine.Matrix4x4.identity.m11;
									float m26 = global::UnityEngine.Matrix4x4.identity.m21;
									float m27 = global::UnityEngine.Matrix4x4.identity.m31;
									float m28 = global::UnityEngine.Matrix4x4.identity.m02;
									float m29 = global::UnityEngine.Matrix4x4.identity.m12;
									float m30 = global::UnityEngine.Matrix4x4.identity.m22;
									float m31 = global::UnityEngine.Matrix4x4.identity.m32;
									float m32 = global::UnityEngine.Matrix4x4.identity.m00;
									float m33 = global::UnityEngine.Matrix4x4.identity.m10;
									float m34 = global::UnityEngine.Matrix4x4.identity.m20;
									float m35 = global::UnityEngine.Matrix4x4.identity.m30;
									float m37;
									switch (colorPrimaries)
									{
									default:
										m37 = 0f;
										break;
									case global::UnityEngine.ColorPrimaries.P3:
									{
										float m38 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m32;
										m21 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m03;
										m22 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m13;
										m23 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m23;
										m24 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m01;
										m25 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m11;
										m26 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m21;
										m27 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m31;
										m28 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m02;
										m29 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m12;
										m30 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m22;
										m31 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m32;
										m32 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m00;
										m33 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m10;
										m34 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m20;
										m35 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m30;
										m37 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToP3D65Mat.m33;
										break;
									}
									case global::UnityEngine.ColorPrimaries.Rec709:
									{
										float m36 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m32;
										m21 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m03;
										m22 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m13;
										m23 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m23;
										m24 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m01;
										m25 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m11;
										m26 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m21;
										m27 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m31;
										m28 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m02;
										m29 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m12;
										m30 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m22;
										m31 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m32;
										m32 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m00;
										m33 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m10;
										m34 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m20;
										m35 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m30;
										m37 = global::UnityEngine.Rendering.ColorSpaceUtils.Rec2020ToRec709Mat.m33;
										break;
									}
									}
									global::UnityEngine.Matrix4x4 value = new global::UnityEngine.Matrix4x4
									{
										m00 = m13,
										m10 = m14,
										m20 = m15,
										m30 = m16,
										m01 = m5,
										m11 = m6,
										m21 = m7,
										m31 = m8,
										m02 = m9,
										m12 = m10,
										m22 = m11,
										m32 = m12,
										m03 = m2,
										m13 = m3,
										m23 = m4,
										m33 = m18
									} * new global::UnityEngine.Matrix4x4
									{
										m00 = m32,
										m10 = m33,
										m20 = m34,
										m30 = m35,
										m01 = m24,
										m11 = m25,
										m21 = m26,
										m31 = m27,
										m02 = m28,
										m12 = m29,
										m22 = m30,
										m32 = m31,
										m03 = m21,
										m13 = m22,
										m23 = m23,
										m33 = m37
									};
									s_MirrorViewMaterialProperty.SetMatrix(k_ColorTransform, value);
									s_MirrorViewMaterialProperty.SetFloat(k_MaxNits, (!main.active) ? 160f : ((float)main.maxToneMapLuminance));
									s_MirrorViewMaterialProperty.SetFloat(k_SourceMaxNits, blitParameter.srcHdrEncoded ? ((float)blitParameter.srcHdrMaxLuminance) : 160f);
								}
								int num3 = ((!blitParameter.srcTex.sRGB) ? ((blitParameter.srcTex.graphicsFormat == GraphicsFormat.R8G8B8A8_UNorm) ? 1 : (((blitParameter.srcTex.graphicsFormat == GraphicsFormat.B8G8R8A8_UNorm) ? 1 : 0) & 1)) : 0);
								s_MirrorViewMaterialProperty.SetFloat(k_SRGBRead, (num3 != 0) ? 1f : 0f);
								s_MirrorViewMaterialProperty.SetFloat(k_SRGBWrite, (global::UnityEngine.QualitySettings.activeColorSpace != global::UnityEngine.ColorSpace.Linear) ? 1f : 0f);
								s_MirrorViewMaterialProperty.SetTexture(k_SourceTex, blitParameter.srcTex);
								s_MirrorViewMaterialProperty.SetVector(k_ScaleBias, new global::UnityEngine.Vector4
								{
									x = ((global::UnityEngine.Rect)blitParameter.srcRect).width,
									y = y,
									z = ((global::UnityEngine.Rect)blitParameter.srcRect).x,
									w = w
								});
								s_MirrorViewMaterialProperty.SetVector(k_ScaleBiasRt, new global::UnityEngine.Vector4
								{
									x = ((global::UnityEngine.Rect)blitParameter.destRect).width,
									y = ((global::UnityEngine.Rect)blitParameter.destRect).height,
									z = ((global::UnityEngine.Rect)blitParameter.destRect).x,
									w = ((global::UnityEngine.Rect)blitParameter.destRect).y
								});
								s_MirrorViewMaterialProperty.SetFloat(k_SourceTexArraySlice, blitParameter.srcTexArraySlice);
								if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)XRSystem.foveatedRenderingCaps >> (1 & 7)) & (byte)1) << 1 != 0 && blitParameter.foveatedRenderingInfo != (nint)0)
								{
									cmd.ConfigureFoveatedRendering(blitParameter.foveatedRenderingInfo);
									cmd.EnableShaderKeyword("_FOVEATED_RENDERING_NON_UNIFORM_RASTER");
								}
								cmd.DrawProcedural(matrix: global::UnityEngine.Matrix4x4.identity, properties: s_MirrorViewMaterialProperty, material: mat, shaderPass: ((blitParameter.srcTex.dimension == global::UnityEngine.Rendering.TextureDimension.Tex2DArray) ? 1 : 0) & 1, vertexCount: 4, instanceCount: 1, topology: global::UnityEngine.MeshTopology.Quads);
								if (num + 1 >= xRMirrorViewBlitDesc.blitParamsCount)
								{
									break;
								}
								num++;
							}
						}
					}
					else
					{
						bool flag = display.AddGraphicsThreadMirrorViewBlit(cmd, outDesc.nativeBlitInvalidStates, preferredMirrorBlitMode);
					}
				}
			}
			if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)XRSystem.foveatedRenderingCaps >> (1 & 7)) & (byte)1) << 1 != 0)
			{
				cmd.DisableShaderKeyword("_FOVEATED_RENDERING_NON_UNIFORM_RASTER");
				cmd.ConfigureFoveatedRendering((nint)0);
			}
		}
	}
}
