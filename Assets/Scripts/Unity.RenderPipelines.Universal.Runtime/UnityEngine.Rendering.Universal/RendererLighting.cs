using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal static class RendererLighting
	{
		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Draw Normals");

		private static readonly global::UnityEngine.Rendering.ShaderTagId k_NormalsRenderingPassName;

		private static readonly global::UnityEngine.Color k_NormalClearColor;

		private static readonly string k_SpriteLightKeyword;

		private static readonly string k_UsePointLightCookiesKeyword;

		private static readonly string k_LightQualityFastKeyword;

		private static readonly string k_UseNormalMap;

		private static readonly string k_UseAdditiveBlendingKeyword;

		private static readonly string[] k_UseBlendStyleKeywords;

		private static readonly int[] k_BlendFactorsPropIDs;

		private static readonly int[] k_MaskFilterPropIDs;

		private static readonly int[] k_InvertedFilterPropIDs;

		private static global::UnityEngine.Experimental.Rendering.GraphicsFormat s_RenderTextureFormatToUse;

		private static bool s_HasSetupRenderTextureFormatToUse;

		private static readonly int k_SrcBlendID;

		private static readonly int k_DstBlendID;

		private static readonly int k_FalloffIntensityID;

		private static readonly int k_FalloffDistanceID;

		private static readonly int k_LightColorID;

		private static readonly int k_VolumeOpacityID;

		private static readonly int k_CookieTexID;

		private static readonly int k_FalloffLookupID;

		private static readonly int k_LightPositionID;

		private static readonly int k_LightInvMatrixID;

		private static readonly int k_InnerRadiusMultID;

		private static readonly int k_OuterAngleID;

		private static readonly int k_InnerAngleMultID;

		private static readonly int k_LightLookupID;

		private static readonly int k_IsFullSpotlightID;

		private static readonly int k_LightZDistanceID;

		private static readonly int k_PointLightCookieTexID;

		private static global::UnityEngine.Experimental.Rendering.GraphicsFormat GetRenderTextureFormat()
		{
			if (!s_HasSetupRenderTextureFormatToUse)
			{
				if (global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
				{
					s_RenderTextureFormatToUse = global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32;
				}
				else if (global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
				{
					s_RenderTextureFormatToUse = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat;
				}
				s_HasSetupRenderTextureFormatToUse = true;
			}
			return s_RenderTextureFormatToUse;
		}

		public static void CreateNormalMapRenderTexture(this IRenderPass2D pass, RenderingData renderingData, global::UnityEngine.Rendering.CommandBuffer cmd, float renderScale)
		{
			if (pass.rendererData.normalsRenderTargetScale != renderScale)
			{
				if (pass.rendererData.isNormalsRenderTargetValid)
				{
					cmd.ReleaseTemporaryRT(pass.rendererData.normalsRenderTargetId);
				}
				pass.rendererData.isNormalsRenderTargetValid = true;
				pass.rendererData.normalsRenderTargetScale = renderScale;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
				int width;
				if ((float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width * renderScale == float.PositiveInfinity)
				{
					width = int.MinValue;
				}
				else
				{
					float num = (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width * renderScale;
					width = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				int height;
				if ((float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height * renderScale == float.PositiveInfinity)
				{
					height = int.MinValue;
				}
				else
				{
					float num2 = (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height * renderScale;
					height = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor(width, height);
				renderTextureDescriptor.graphicsFormat = GetRenderTextureFormat();
				renderTextureDescriptor.useMipMap = false;
				renderTextureDescriptor.autoGenerateMips = false;
				renderTextureDescriptor.depthBufferBits = (int)((pass.rendererData.useDepthStencilBuffer ? 1u : 0u) << 5);
				int normalsRenderTargetId = pass.rendererData.normalsRenderTargetId;
				if (cmd == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor;
				desc.msaaSamples = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).msaaSamples;
				desc.dimension = global::UnityEngine.Rendering.TextureDimension.Tex2D;
				cmd.GetTemporaryRT(normalsRenderTargetId, desc, global::UnityEngine.FilterMode.Bilinear);
			}
		}

		public static global::UnityEngine.RenderTextureDescriptor GetBlendStyleRenderTextureDesc(this IRenderPass2D pass, RenderingData renderingData)
		{
			float lightRenderTextureScale = pass.rendererData.lightRenderTextureScale;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
			float num5;
			if (!(lightRenderTextureScale < 0.01f))
			{
				float num = 1f;
				float num2 = lightRenderTextureScale;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num5 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
			}
			else
			{
				num5 = 0.01f;
			}
			int width;
			if (num5 * (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width == float.PositiveInfinity)
			{
				width = int.MinValue;
			}
			else
			{
				float num10;
				if (!(lightRenderTextureScale < 0.01f))
				{
					float num6 = 1f;
					float num7 = lightRenderTextureScale;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
				}
				else
				{
					num10 = 0.01f;
				}
				float num11 = num10 * (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width;
				width = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
			}
			float num16;
			if (!(lightRenderTextureScale < 0.01f))
			{
				float num12 = 1f;
				float num13 = lightRenderTextureScale;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
			}
			else
			{
				num16 = 0.01f;
			}
			int height;
			if (num16 * (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height == float.PositiveInfinity)
			{
				height = int.MinValue;
			}
			else
			{
				float num21;
				if (!(lightRenderTextureScale < 0.01f))
				{
					float num17 = 1f;
					float num18 = lightRenderTextureScale;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
				}
				else
				{
					num21 = 0.01f;
				}
				float num22 = num21 * (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height;
				height = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
			}
			renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor(width, height);
			renderTextureDescriptor.graphicsFormat = GetRenderTextureFormat();
			renderTextureDescriptor.useMipMap = false;
			renderTextureDescriptor.autoGenerateMips = false;
			renderTextureDescriptor.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor;
			result.msaaSamples = 1;
			result.dimension = global::UnityEngine.Rendering.TextureDimension.Tex2D;
			return result;
		}

		public static void CreateCameraSortingLayerRenderTexture(this IRenderPass2D pass, RenderingData renderingData, global::UnityEngine.Rendering.CommandBuffer cmd, Downsampling downsamplingMethod)
		{
			int value = (((uint)(downsamplingMethod + -1) <= 2u) ? ((downsamplingMethod + -1 != Downsampling.None) ? 1048576000 : 1056964608) : 1065353216);
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
			int width;
			if (global::System.BitConverter.Int32BitsToSingle(value) * (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width == float.PositiveInfinity)
			{
				width = int.MinValue;
			}
			else
			{
				float num = global::System.BitConverter.Int32BitsToSingle(value) * (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width;
				width = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			int height;
			if (global::System.BitConverter.Int32BitsToSingle(value) * (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height == float.PositiveInfinity)
			{
				height = int.MinValue;
			}
			else
			{
				float num2 = global::System.BitConverter.Int32BitsToSingle(value) * (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height;
				height = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor(width, height);
			renderTextureDescriptor.graphicsFormat = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).graphicsFormat;
			renderTextureDescriptor.useMipMap = false;
			renderTextureDescriptor.autoGenerateMips = false;
			renderTextureDescriptor.depthBufferBits = 0;
			int cameraSortingLayerRenderTargetId = pass.rendererData.cameraSortingLayerRenderTargetId;
			if (cmd == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor;
			desc.msaaSamples = 1;
			desc.dimension = global::UnityEngine.Rendering.TextureDimension.Tex2D;
			cmd.GetTemporaryRT(cameraSortingLayerRenderTargetId, desc, global::UnityEngine.FilterMode.Bilinear);
		}

		public static void EnableBlendStyle(global::UnityEngine.Rendering.CommandBuffer cmd, int blendStyleIndex, bool enabled)
		{
			string[] array = k_UseBlendStyleKeywords;
			if ((uint)blendStyleIndex >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (cmd == null)
			{
				throw new global::System.NullReferenceException();
			}
			string keyword = array[blendStyleIndex];
			if (enabled)
			{
				cmd.EnableShaderKeyword(keyword);
			}
			else
			{
				cmd.DisableShaderKeyword(keyword);
			}
		}

		public static void DisableAllKeywords(this IRenderPass2D pass, global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			string[] array = k_UseBlendStyleKeywords;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (cmd == null)
				{
					throw new global::System.NullReferenceException();
				}
				cmd.DisableShaderKeyword(array[(nint)num2]);
				int num4 = array.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		public static void ReleaseRenderTextures(this IRenderPass2D pass, global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			pass.rendererData.isNormalsRenderTargetValid = false;
			pass.rendererData.normalsRenderTargetScale = 0f;
			cmd.ReleaseTemporaryRT(pass.rendererData.normalsRenderTargetId);
			cmd.ReleaseTemporaryRT(pass.rendererData.shadowsRenderTargetId);
			cmd.ReleaseTemporaryRT(pass.rendererData.cameraSortingLayerRenderTargetId);
		}

		public static void DrawPointLight(global::UnityEngine.Rendering.CommandBuffer cmd, Light2D light, global::UnityEngine.Mesh lightMesh, global::UnityEngine.Material material)
		{
			float pointLightOuterRadius = light.pointLightOuterRadius;
			cmd.DrawMesh(lightMesh, global::UnityEngine.Matrix4x4.TRS(light.transform.position, light.transform.rotation, new global::UnityEngine.Vector3
			{
				x = pointLightOuterRadius,
				y = pointLightOuterRadius,
				z = pointLightOuterRadius
			}), material);
		}

		private static bool CanCastShadows(Light2D light, int layerToRender)
		{
			if (light.shadowsEnabled)
			{
				if (!(light.shadowIntensity > 0f))
				{
					return false;
				}
				return light.IsLitLayer(layerToRender);
			}
			return false;
		}

		private static bool CanCastVolumetricShadows(Light2D light, int endLayerValue)
		{
			int topMostLitLayer = light.GetTopMostLitLayer();
			if (light.volumetricShadowsEnabled)
			{
				float shadowVolumeIntensity = light.shadowVolumeIntensity;
				return topMostLitLayer == endLayerValue && shadowVolumeIntensity > 0f;
			}
			return false;
		}

		private static bool ShouldRenderLight(Light2D light, int blendStyleIndex, int layerToRender)
		{
			if (light != null)
			{
				if (light.lightType == Light2D.LightType.Global)
				{
					return false;
				}
				if (light.blendStyleIndex != blendStyleIndex)
				{
					return false;
				}
				return light.IsLitLayer(layerToRender);
			}
			return false;
		}

		private unsafe static void RenderLightSet(IRenderPass2D pass, RenderingData renderingData, int blendStyleIndex, global::UnityEngine.Rendering.CommandBuffer cmd, int layerToRender, global::UnityEngine.Rendering.RenderTargetIdentifier renderTexture, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D> lights)
		{
			uint maxTextureCount = ShadowRendering.maxTextureCount;
			if ((maxTextureCount & 0x3FFFFFFF) << 2 != 0)
			{
				int count = lights.Count;
				global::Unity.Collections.NativeArray<bool> nativeArray = default;
				nativeArray = new global::Unity.Collections.NativeArray<bool>(count, global::Unity.Collections.Allocator.Temp);
				int count2 = lights.Count;
				if (count2 >= 1)
				{
					int num = 0;
					bool flag = true;
					while (true)
					{
						int num2;
						int num3;
						if ((uint)count2 - num >= 1L)
						{
							num2 = 0;
							num3 = 0;
							while ((long)num2 < (long)((ulong)(maxTextureCount & 0x3FFFFFFF) << 2))
							{
								Light2D light2D = lights[num + num3];
								if (ShouldRenderLight(light2D, blendStyleIndex, layerToRender) && CanCastShadows(light2D, layerToRender))
								{
									((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray))[(num + num3) * (uint)sizeof(bool)] = 0;
									if (ShadowRendering.PrerenderShadows(pass, renderingData, cmd, layerToRender, light2D, num2, light2D.shadowIntensity))
									{
										((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray))[(num + num3) * (uint)sizeof(bool)] = 1;
										num2++;
									}
								}
								if ((uint)count2 - num > num3 + 1)
								{
									num3++;
									continue;
								}
								num3++;
								break;
							}
						}
						else
						{
							num2 = 0;
							num3 = 0;
						}
						if (num2 >= 1 || flag)
						{
							cmd.SetRenderTarget(renderTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.Load, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.DontCare);
						}
						if (num3 >= 1)
						{
							int num4 = 0;
							int num5 = 0;
							long num6 = 0L;
							while (true)
							{
								Light2D light2D2 = lights[num + num4];
								global::UnityEngine.Material lightMaterial;
								global::UnityEngine.Mesh lightMesh;
								Light2D.LightType lightType3;
								if (ShouldRenderLight(light2D2, blendStyleIndex, layerToRender))
								{
									lightMaterial = pass.rendererData.GetLightMaterial(light2D2, isVolume: false);
									if (!(lightMaterial == null))
									{
										lightMesh = light2D2.lightMesh;
										if (!(lightMesh == null))
										{
											if (((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray))[(num + num4) * (uint)sizeof(bool)] != 0)
											{
												ShadowRendering.SetGlobalShadowTexture(cmd, light2D2, num5);
												num5++;
											}
											else
											{
												ShadowRendering.DisableGlobalShadowTexture(cmd);
											}
											if (light2D2.lightType == Light2D.LightType.Sprite && light2D2.m_LightCookieSprite != null)
											{
												Light2D.LightType lightType = light2D2.lightType;
												if (light2D2.lightCookieSprite.texture != null)
												{
													Light2D.LightType lightType2 = light2D2.lightType;
													cmd.SetGlobalTexture(k_CookieTexID, light2D2.lightCookieSprite.texture);
												}
											}
											SetGeneralLightShaderGlobals(null, cmd, light2D2);
											if (light2D2.normalMapQuality == Light2D.NormalMapQuality.Disabled)
											{
												lightType3 = light2D2.lightType;
												if (lightType3 != Light2D.LightType.Point)
												{
													goto IL_0642;
												}
											}
											SetPointLightShaderGlobals(pass, cmd, light2D2);
											lightType3 = light2D2.lightType;
											goto IL_0642;
										}
									}
								}
								IL_06d8:
								if (num6 + 1L == (uint)num3)
								{
									break;
								}
								num4++;
								num6++;
								continue;
								IL_0642:
								if ((uint)lightType3 < 3u)
								{
									cmd.DrawMesh(lightMesh, light2D2.transform.localToWorldMatrix, lightMaterial);
								}
								else if (lightType3 == Light2D.LightType.Point)
								{
									DrawPointLight(cmd, light2D2, lightMesh, lightMaterial);
								}
								goto IL_06d8;
							}
							if (num5 + -1 >= 0)
							{
								int num7 = num5 + -1;
								while (true)
								{
									ShadowRendering.ReleaseShadowRenderTexture(cmd, num7);
									if (num7 + -1 < 0)
									{
										break;
									}
									num7 += -1;
								}
							}
						}
						count2 = lights.Count;
						if (num3 + num >= count2)
						{
							break;
						}
						num = num3 + num;
						flag = false;
					}
					nativeArray.Dispose();
				}
				else
				{
					nativeArray.Dispose();
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("maxShadowTextureCount cannot be less than 1");
			}
		}

		public unsafe static void RenderLightVolumes(this IRenderPass2D pass, RenderingData renderingData, global::UnityEngine.Rendering.CommandBuffer cmd, int layerToRender, int endLayerValue, global::UnityEngine.Rendering.RenderTargetIdentifier renderTexture, global::UnityEngine.Rendering.RenderTargetIdentifier depthTexture, global::UnityEngine.Rendering.RenderBufferStoreAction intermediateStoreAction, global::UnityEngine.Rendering.RenderBufferStoreAction finalStoreAction, bool requiresRTInit, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D> lights)
		{
			int count = lights.Count;
			uint maxTextureCount = ShadowRendering.maxTextureCount;
			global::Unity.Collections.NativeArray<bool> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<bool>(count, global::Unity.Collections.Allocator.Temp);
			if ((maxTextureCount & 0x3FFFFFFF) << 2 != 0)
			{
				int count2 = lights.Count;
				int num;
				if (intermediateStoreAction == finalStoreAction)
				{
					num = count2;
				}
				else
				{
					if (count2 + -1 < 0)
					{
						nativeArray.Dispose();
						return;
					}
					num = count2 + -1;
					while (true)
					{
						Light2D light2D = lights[num];
						if (light2D.volumetricShadowsEnabled && light2D.shadowVolumeIntensity > 0f)
						{
							break;
						}
						if (num + -1 >= 0)
						{
							num += -1;
							continue;
						}
						num = count2;
						break;
					}
					count2 = lights.Count;
				}
				if (count2 < 1)
				{
					nativeArray.Dispose();
					return;
				}
				int num2 = 0;
				bool flag = requiresRTInit;
				while (true)
				{
					int num3;
					int num4;
					if ((uint)count2 - num2 >= 1L)
					{
						num3 = 0;
						num4 = 0;
						while ((long)num3 < (long)((ulong)(maxTextureCount & 0x3FFFFFFF) << 2))
						{
							Light2D light2D2 = lights[num2 + num4];
							if (CanCastVolumetricShadows(light2D2, endLayerValue))
							{
								((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray))[(num2 + num4) * (uint)sizeof(bool)] = 0;
								if (ShadowRendering.PrerenderShadows(pass, renderingData, cmd, layerToRender, light2D2, num3, light2D2.shadowVolumeIntensity))
								{
									((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray))[(num2 + num4) * (uint)sizeof(bool)] = 1;
									num3++;
								}
							}
							if ((uint)count2 - num2 > num4 + 1)
							{
								num4++;
								continue;
							}
							num4++;
							break;
						}
					}
					else
					{
						num3 = 0;
						num4 = 0;
					}
					if (num3 >= 1 || flag)
					{
						cmd.SetRenderTarget(renderTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.Load, (num4 + num2 >= num) ? finalStoreAction : intermediateStoreAction, depthTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.Load, (num4 + num2 >= num) ? finalStoreAction : intermediateStoreAction);
					}
					if (num4 >= 1)
					{
						int num5 = 0;
						int num6 = 0;
						long num7 = 0L;
						while (true)
						{
							Light2D light2D3 = lights[num2 + num5];
							if (!(light2D3.lightType == Light2D.LightType.Global || light2D3.volumeOpacity <= 0f || !light2D3.volumeIntensityEnabled || light2D3.GetTopMostLitLayer() != endLayerValue))
							{
								global::UnityEngine.Material lightMaterial = pass.rendererData.GetLightMaterial(light2D3, isVolume: true);
								global::UnityEngine.Mesh lightMesh = light2D3.lightMesh;
								if (((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray))[(num2 + num5) * (uint)sizeof(bool)] != 0)
								{
									ShadowRendering.SetGlobalShadowTexture(cmd, light2D3, num6);
									num6++;
								}
								else
								{
									ShadowRendering.DisableGlobalShadowTexture(cmd);
								}
								if (light2D3.lightType == Light2D.LightType.Sprite && light2D3.m_LightCookieSprite != null)
								{
									Light2D.LightType lightType = light2D3.lightType;
									if (light2D3.lightCookieSprite.texture != null)
									{
										Light2D.LightType lightType2 = light2D3.lightType;
										cmd.SetGlobalTexture(k_CookieTexID, light2D3.lightCookieSprite.texture);
									}
								}
								SetGeneralLightShaderGlobals(null, cmd, light2D3);
								Light2D.LightType lightType3;
								if (light2D3.normalMapQuality == Light2D.NormalMapQuality.Disabled)
								{
									lightType3 = light2D3.lightType;
									if (lightType3 != Light2D.LightType.Point)
									{
										goto IL_07c8;
									}
								}
								SetPointLightShaderGlobals(pass, cmd, light2D3);
								lightType3 = light2D3.lightType;
								IL_07c8:
								if ((uint)lightType3 < 3u)
								{
									cmd.DrawMesh(lightMesh, light2D3.transform.localToWorldMatrix, lightMaterial);
								}
								else if (lightType3 == Light2D.LightType.Point)
								{
									DrawPointLight(cmd, light2D3, lightMesh, lightMaterial);
								}
							}
							if (num7 + 1L == (uint)num4)
							{
								break;
							}
							num5++;
							num7++;
						}
						if (num6 + -1 >= 0)
						{
							int num8 = num6 + -1;
							while (true)
							{
								ShadowRendering.ReleaseShadowRenderTexture(cmd, num8);
								if (num8 + -1 < 0)
								{
									break;
								}
								num8 += -1;
							}
						}
					}
					count2 = lights.Count;
					if (num4 + num2 >= count2)
					{
						break;
					}
					num2 = num4 + num2;
					flag = false;
				}
				nativeArray.Dispose();
			}
			else
			{
				global::UnityEngine.Debug.LogError("maxShadowLightCount cannot be less than 1");
			}
		}

		public static void SetShapeLightShaderGlobals(this IRenderPass2D pass, global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			for (long num = 0L; num < pass.rendererData.lightBlendStyles.Length; num++)
			{
				Light2DBlendStyle[] lightBlendStyles = pass.rendererData.lightBlendStyles;
				if ((uint)num >= (uint)lightBlendStyles.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				string name = lightBlendStyles[(nint)num].name;
				Light2DBlendStyle.TextureChannel maskTextureChannel = lightBlendStyles[(nint)num].maskTextureChannel;
				Light2DBlendStyle.BlendMode blendMode = lightBlendStyles[(nint)num].blendMode;
				Light2DBlendStyle light2DBlendStyle = lightBlendStyles[(nint)num];
				if (num >= k_BlendFactorsPropIDs.Length)
				{
					break;
				}
				int[] array = k_BlendFactorsPropIDs;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int value;
				int value2;
				if ((uint)blendMode <= 2u)
				{
					int num2 = blendMode switch
					{
						Light2DBlendStyle.BlendMode.Additive => 0, 
						Light2DBlendStyle.BlendMode.Multiply => 1065353216, 
						_ => 0, 
					};
					value = blendMode switch
					{
						Light2DBlendStyle.BlendMode.Additive => 1065353216, 
						Light2DBlendStyle.BlendMode.Multiply => 0, 
						_ => -1082130432, 
					};
					value2 = num2;
				}
				else
				{
					value2 = 1065353216;
					value = 0;
				}
				if (cmd == null)
				{
					throw new global::System.NullReferenceException();
				}
				cmd.SetGlobalVector(array[(nint)num], new global::UnityEngine.Vector4
				{
					x = global::System.BitConverter.Int32BitsToSingle(value2),
					y = global::System.BitConverter.Int32BitsToSingle(value)
				});
				cmd.SetGlobalVector(k_MaskFilterPropIDs[(nint)num], light2DBlendStyle.maskTextureChannelFilter.mask);
				cmd.SetGlobalVector(k_InvertedFilterPropIDs[(nint)num], light2DBlendStyle.maskTextureChannelFilter.inverted);
			}
			cmd.SetGlobalTexture(k_FalloffLookupID, pass.rendererData.fallOffLookup);
		}

		private static float GetNormalizedInnerRadius(Light2D light)
		{
			return light.pointLightInnerRadius / light.pointLightOuterRadius;
		}

		private static float GetNormalizedAngle(float angle)
		{
			return angle / 360f;
		}

		private static void GetScaledLightInvMatrix(Light2D light, out global::UnityEngine.Matrix4x4 retMatrix)
		{
			float pointLightOuterRadius = light.pointLightOuterRadius;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			global::UnityEngine.Transform transform = light.transform;
			retMatrix = global::UnityEngine.Matrix4x4.Inverse(global::UnityEngine.Matrix4x4.TRS(transform.position, transform.rotation, new global::UnityEngine.Vector3
			{
				x = pointLightOuterRadius * x,
				y = pointLightOuterRadius * y,
				z = pointLightOuterRadius * z
			}));
		}

		private static void SetGeneralLightShaderGlobals(IRenderPass2D pass, global::UnityEngine.Rendering.CommandBuffer cmd, Light2D light)
		{
			float r = light.color.r;
			float g = light.color.g;
			float b = light.color.b;
			float a = light.color.a;
			float intensity = light.intensity;
			float volumeOpacity = light.volumeOpacity;
			cmd.SetGlobalFloat(value: light.falloffIntensity, nameID: k_FalloffIntensityID);
			cmd.SetGlobalFloat(value: light.shapeLightFalloffSize, nameID: k_FalloffDistanceID);
			cmd.SetGlobalColor(k_LightColorID, new global::UnityEngine.Color
			{
				r = r * (intensity * a),
				g = g * (intensity * a),
				b = b * (intensity * a),
				a = 1f
			});
			cmd.SetGlobalFloat(k_VolumeOpacityID, volumeOpacity);
		}

		private static void SetPointLightShaderGlobals(IRenderPass2D pass, global::UnityEngine.Rendering.CommandBuffer cmd, Light2D light)
		{
			GetScaledLightInvMatrix(light, out var retMatrix);
			float pointLightInnerRadius = light.pointLightInnerRadius;
			float pointLightOuterRadius = light.pointLightOuterRadius;
			float pointLightInnerAngle = light.pointLightInnerAngle;
			float pointLightOuterAngle = light.pointLightOuterAngle;
			int nameID = k_LightPositionID;
			global::UnityEngine.Vector3 position = light.transform.position;
			cmd.SetGlobalVector(nameID, new global::UnityEngine.Vector4
			{
				x = position.x,
				y = position.y,
				z = position.z
			});
			cmd.SetGlobalMatrix(k_LightInvMatrixID, retMatrix);
			cmd.SetGlobalFloat(k_InnerRadiusMultID, 1f / (1f - pointLightInnerRadius / pointLightOuterRadius));
			cmd.SetGlobalFloat(k_OuterAngleID, pointLightOuterAngle / 360f);
			cmd.SetGlobalFloat(k_InnerAngleMultID, 1f / (pointLightOuterAngle / 360f - pointLightInnerAngle / 360f));
			cmd.SetGlobalTexture(k_LightLookupID, Light2DLookupTexture.GetLightLookupTexture());
			cmd.SetGlobalTexture(k_FalloffLookupID, pass.rendererData.fallOffLookup);
			cmd.SetGlobalFloat(value: light.falloffIntensity, nameID: k_FalloffIntensityID);
			cmd.SetGlobalFloat(k_IsFullSpotlightID, (pointLightInnerAngle / 360f != 1f) ? 0f : 1f);
			cmd.SetGlobalFloat(value: light.normalMapDistance, nameID: k_LightZDistanceID);
			Light2D.LightType lightType = light.lightType;
			if (light.lightCookieSprite != null)
			{
				Light2D.LightType lightType2 = light.lightType;
				if (light.lightCookieSprite.texture != null)
				{
					Light2D.LightType lightType3 = light.lightType;
					cmd.SetGlobalTexture(k_PointLightCookieTexID, light.lightCookieSprite.texture);
				}
			}
		}

		public static void ClearDirtyLighting(this IRenderPass2D pass, global::UnityEngine.Rendering.CommandBuffer cmd, uint blendStylesUsed)
		{
			long num = 0L;
			int num2 = 0;
			while (num < pass.rendererData.lightBlendStyles.Length)
			{
				if (((blendStylesUsed >> num2) & 1) != 0 && ((Light2DBlendStyle)pass.rendererData.lightBlendStyles[(nint)num]).isDirty)
				{
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd, pass.rendererData.lightBlendStyles[(nint)num].renderTargetHandle, global::UnityEngine.Rendering.ClearFlag.Color, new global::UnityEngine.Color
					{
						a = 1f
					});
					pass.rendererData.lightBlendStyles[(nint)num].isDirty = false;
				}
				num++;
				num2++;
			}
		}

		public static void RenderNormals(this IRenderPass2D pass, global::UnityEngine.Rendering.ScriptableRenderContext context, RenderingData renderingData, global::UnityEngine.Rendering.DrawingSettings drawSettings, global::UnityEngine.Rendering.FilteringSettings filterSettings, global::UnityEngine.Rendering.RenderTargetIdentifier depthTarget, LightStats lightStats)
		{
			global::UnityEngine.Rendering.ProfilingSampler profilingSampler = m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(renderingData.commandBuffer, profilingSampler))
			{
				float renderScale;
				if (depthTarget != global::UnityEngine.Rendering.BuiltinRenderTextureType.None)
				{
					renderScale = 1f;
				}
				else
				{
					float lightRenderTextureScale = pass.rendererData.lightRenderTextureScale;
					if (lightRenderTextureScale < 0.01f)
					{
						renderScale = 0.01f;
					}
					else
					{
						float num = 1f;
						float num2 = lightRenderTextureScale;
						uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
						uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
						renderScale = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
					}
				}
				pass.CreateNormalMapRenderTexture(renderingData, renderingData.commandBuffer, renderScale);
				bool useDepthStencilBuffer = pass.rendererData.useDepthStencilBuffer;
				if (!(depthTarget != global::UnityEngine.Rendering.BuiltinRenderTextureType.None))
				{
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(buffer: pass.rendererData.normalsRenderTarget, clearColor: k_NormalClearColor, cmd: renderingData.commandBuffer, loadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, storeAction: (global::UnityEngine.Rendering.RenderBufferStoreAction)(((((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).msaaSamples > 1) ? 1 : 0) & 1), clearFlag: (!useDepthStencilBuffer) ? global::UnityEngine.Rendering.ClearFlag.Color : global::UnityEngine.Rendering.ClearFlag.All);
				}
				else
				{
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(colorBuffer: pass.rendererData.normalsRenderTarget, clearColor: k_NormalClearColor, cmd: renderingData.commandBuffer, colorLoadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, colorStoreAction: (global::UnityEngine.Rendering.RenderBufferStoreAction)(((((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).msaaSamples > 1) ? 1 : 0) & 1), depthBuffer: depthTarget, depthLoadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.Load, depthStoreAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, clearFlag: (!useDepthStencilBuffer) ? global::UnityEngine.Rendering.ClearFlag.Color : global::UnityEngine.Rendering.ClearFlag.All);
				}
				global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
				scriptableRenderContext.ExecuteCommandBuffer(renderingData.commandBuffer);
				renderingData.commandBuffer.Clear();
				global::UnityEngine.Rendering.ShaderTagId shaderPassName = k_NormalsRenderingPassName;
				global::UnityEngine.Rendering.DrawingSettings drawingSettings = drawSettings;
				drawingSettings.SetShaderPassName(0, shaderPassName);
				global::UnityEngine.Rendering.FilteringSettings filteringSettings = filterSettings;
				scriptableRenderContext.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
			}
		}

		public static void RenderLights(this IRenderPass2D pass, RenderingData renderingData, global::UnityEngine.Rendering.CommandBuffer cmd, int layerToRender, ref LayerBatch layerBatch, ref global::UnityEngine.RenderTextureDescriptor rtDesc)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D> visibleLights = pass.rendererData.lightCullResult.visibleLights;
			if (visibleLights.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					visibleLights[num].CacheValues();
					if (num + 1 >= visibleLights.Count)
					{
						break;
					}
					num++;
				}
			}
			ShadowCasterGroup2DManager.CacheValues();
			Light2DBlendStyle[] lightBlendStyles = pass.rendererData.lightBlendStyles;
			int num2 = lightBlendStyles.Length;
			if (num2 < 1)
			{
				return;
			}
			int num3 = 0;
			long num4 = 0L;
			uint num5 = (uint)num2;
			while (true)
			{
				if (((int)layerBatch.lightStats.blendStylesUsed & (1 << num3)) != 0)
				{
					if ((uint)num4 >= num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (cmd == null)
					{
						throw new global::System.NullReferenceException();
					}
					string name = lightBlendStyles[(nint)num4].name;
					cmd.BeginSample(name);
					float a;
					float b2;
					float g2;
					float r2;
					if (Light2DManager.GetGlobalColor(layerToRender, num3, out var color))
					{
						float r = color.r;
						float g = color.g;
						float b = color.b;
						a = color.a;
						b2 = b;
						g2 = g;
						r2 = r;
					}
					else
					{
						r2 = 0f;
						g2 = 0f;
						b2 = 0f;
						a = 1f;
					}
					uint blendStylesWithLights = layerBatch.lightStats.blendStylesWithLights;
					int width = rtDesc.width;
					int height = rtDesc.height;
					global::UnityEngine.RenderTextureDescriptor desc = rtDesc;
					desc.width = width ^ ((width ^ 4) & ((((((int)blendStylesWithLights & (1 << num3)) == 0) ? 1 : 0) & 1) << 31 >> 31));
					desc.height = height ^ ((height ^ 4) & ((((((int)blendStylesWithLights & (1 << num3)) == 0) ? 1 : 0) & 1) << 31 >> 31));
					global::UnityEngine.Rendering.RenderTargetIdentifier rTId = layerBatch.GetRTId(cmd, desc, num3);
					cmd.SetRenderTarget(rTId, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.DontCare);
					cmd.ClearRenderTarget(clearDepth: false, clearColor: true, new global::UnityEngine.Color
					{
						r = r2,
						g = g2,
						b = b2,
						a = a
					});
					if (((int)blendStylesWithLights & (1 << num3)) != 0)
					{
						RenderLightSet(pass, renderingData, num3, cmd, layerToRender, rTId, pass.rendererData.lightCullResult.visibleLights);
					}
					cmd.EndSample(name);
				}
				int num6 = lightBlendStyles.Length;
				if (num4 + 1L >= num6)
				{
					break;
				}
				num3++;
				num4++;
				num5 = (uint)num6;
			}
		}

		private static void SetBlendModes(global::UnityEngine.Material material, global::UnityEngine.Rendering.BlendMode src, global::UnityEngine.Rendering.BlendMode dst)
		{
			material.SetFloat(k_SrcBlendID, (float)src);
			material.SetFloat(k_DstBlendID, (float)dst);
		}

		private static uint GetLightMaterialIndex(Light2D light, bool isVolume)
		{
			Light2D.LightType lightType = light.lightType;
			Light2D.OverlapOperation overlapOperation = light.overlapOperation;
			bool flag;
			bool flag2;
			if (lightType == Light2D.LightType.Point)
			{
				if (light.m_DeprecatedPointLightCookieSprite != null)
				{
					Light2D.LightType lightType2 = light.lightType;
					flag = light.lightCookieSprite.texture != null;
					flag2 = false;
				}
				else
				{
					flag2 = false;
					flag = false;
				}
			}
			else
			{
				flag2 = true;
				flag = false;
			}
			Light2D.NormalMapQuality normalMapQuality = light.normalMapQuality;
			return (uint)((int)((byte)((isVolume ? 1 : 0) & 1) | ((flag2 ? 1u : 0u) << 1)) | ((((overlapOperation != Light2D.OverlapOperation.AlphaBlend) ? 1 : 0) & 1) << 2) | ((((lightType == Light2D.LightType.Sprite) ? 1 : 0) & 1) << 3) | (int)((flag ? 1u : 0u) << 4) | ((((normalMapQuality == Light2D.NormalMapQuality.Fast) ? 1 : 0) & 1) << 5) | ((((normalMapQuality != Light2D.NormalMapQuality.Disabled) ? 1 : 0) & 1) << 6));
		}

		private static global::UnityEngine.Material CreateLightMaterial(Renderer2DData rendererData, Light2D light, bool isVolume)
		{
			Light2D.LightType lightType = light.lightType;
			global::UnityEngine.Material material;
			if (isVolume)
			{
				material = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial((lightType != Light2D.LightType.Point) ? rendererData.shapeLightVolumeShader : rendererData.pointLightVolumeShader);
			}
			else
			{
				material = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial((lightType != Light2D.LightType.Point) ? rendererData.shapeLightShader : rendererData.pointLightShader);
				if (light.overlapOperation == Light2D.OverlapOperation.Additive)
				{
					SetBlendModes(material, global::UnityEngine.Rendering.BlendMode.One, global::UnityEngine.Rendering.BlendMode.One);
					material.EnableKeyword(k_UseAdditiveBlendingKeyword);
				}
				else
				{
					SetBlendModes(material, global::UnityEngine.Rendering.BlendMode.SrcAlpha, global::UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
				}
			}
			if (light.lightType == Light2D.LightType.Sprite)
			{
				material.EnableKeyword(k_SpriteLightKeyword);
			}
			if (lightType == Light2D.LightType.Point)
			{
				Light2D.LightType lightType2 = light.lightType;
				if (light.lightCookieSprite != null)
				{
					Light2D.LightType lightType3 = light.lightType;
					if (light.lightCookieSprite.texture != null)
					{
						material.EnableKeyword(k_UsePointLightCookiesKeyword);
					}
				}
			}
			Light2D.NormalMapQuality normalMapQuality = light.normalMapQuality;
			if (normalMapQuality == Light2D.NormalMapQuality.Fast)
			{
				material.EnableKeyword(k_LightQualityFastKeyword);
				normalMapQuality = light.normalMapQuality;
			}
			if (normalMapQuality != Light2D.NormalMapQuality.Disabled)
			{
				material.EnableKeyword(k_UseNormalMap);
			}
			return material;
		}

		private static global::UnityEngine.Material GetLightMaterial(this Renderer2DData rendererData, Light2D light, bool isVolume)
		{
			uint lightMaterialIndex = GetLightMaterialIndex(light, isVolume);
			global::UnityEngine.Material material;
			if (rendererData.lightMaterials.TryGetValue(lightMaterialIndex, out var value))
			{
				material = value;
			}
			else
			{
				material = CreateLightMaterial(rendererData, light, isVolume);
				rendererData.lightMaterials[lightMaterialIndex] = material;
			}
			return material;
		}

		static RendererLighting()
		{
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			k_NormalsRenderingPassName = new global::UnityEngine.Rendering.ShaderTagId("NormalsRendering");
			k_NormalClearColor = new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			};
			k_SpriteLightKeyword = "SPRITE_LIGHT";
			k_UsePointLightCookiesKeyword = "USE_POINT_LIGHT_COOKIES";
			k_LightQualityFastKeyword = "LIGHT_QUALITY_FAST";
			k_UseNormalMap = "USE_NORMAL_MAP";
			k_UseAdditiveBlendingKeyword = "USE_ADDITIVE_BLENDING";
			k_UseBlendStyleKeywords = new string[4] { "USE_SHAPE_LIGHT_TYPE_0", "USE_SHAPE_LIGHT_TYPE_1", "USE_SHAPE_LIGHT_TYPE_2", "USE_SHAPE_LIGHT_TYPE_3" };
			k_BlendFactorsPropIDs = new int[4]
			{
				global::UnityEngine.Shader.PropertyToID("_ShapeLightBlendFactors0"),
				global::UnityEngine.Shader.PropertyToID("_ShapeLightBlendFactors1"),
				global::UnityEngine.Shader.PropertyToID("_ShapeLightBlendFactors2"),
				global::UnityEngine.Shader.PropertyToID("_ShapeLightBlendFactors3")
			};
			k_MaskFilterPropIDs = new int[4]
			{
				global::UnityEngine.Shader.PropertyToID("_ShapeLightMaskFilter0"),
				global::UnityEngine.Shader.PropertyToID("_ShapeLightMaskFilter1"),
				global::UnityEngine.Shader.PropertyToID("_ShapeLightMaskFilter2"),
				global::UnityEngine.Shader.PropertyToID("_ShapeLightMaskFilter3")
			};
			k_InvertedFilterPropIDs = new int[4]
			{
				global::UnityEngine.Shader.PropertyToID("_ShapeLightInvertedFilter0"),
				global::UnityEngine.Shader.PropertyToID("_ShapeLightInvertedFilter1"),
				global::UnityEngine.Shader.PropertyToID("_ShapeLightInvertedFilter2"),
				global::UnityEngine.Shader.PropertyToID("_ShapeLightInvertedFilter3")
			};
			s_RenderTextureFormatToUse = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
			k_SrcBlendID = global::UnityEngine.Shader.PropertyToID("_SrcBlend");
			k_DstBlendID = global::UnityEngine.Shader.PropertyToID("_DstBlend");
			k_FalloffIntensityID = global::UnityEngine.Shader.PropertyToID("_FalloffIntensity");
			k_FalloffDistanceID = global::UnityEngine.Shader.PropertyToID("_FalloffDistance");
			k_LightColorID = global::UnityEngine.Shader.PropertyToID("_LightColor");
			k_VolumeOpacityID = global::UnityEngine.Shader.PropertyToID("_VolumeOpacity");
			k_CookieTexID = global::UnityEngine.Shader.PropertyToID("_CookieTex");
			k_FalloffLookupID = global::UnityEngine.Shader.PropertyToID("_FalloffLookup");
			k_LightPositionID = global::UnityEngine.Shader.PropertyToID("_LightPosition");
			k_LightInvMatrixID = global::UnityEngine.Shader.PropertyToID("_LightInvMatrix");
			k_InnerRadiusMultID = global::UnityEngine.Shader.PropertyToID("_InnerRadiusMult");
			k_OuterAngleID = global::UnityEngine.Shader.PropertyToID("_OuterAngle");
			k_InnerAngleMultID = global::UnityEngine.Shader.PropertyToID("_InnerAngleMult");
			k_LightLookupID = global::UnityEngine.Shader.PropertyToID("_LightLookup");
			k_IsFullSpotlightID = global::UnityEngine.Shader.PropertyToID("_IsFullSpotlight");
			k_LightZDistanceID = global::UnityEngine.Shader.PropertyToID("_LightZDistance");
			k_PointLightCookieTexID = global::UnityEngine.Shader.PropertyToID("_PointLightCookieTex");
		}
	}
}
