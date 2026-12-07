using System;
using System.Runtime.CompilerServices;
using ReSekai.Decompiler;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	public static class ShadowUtils
	{
		internal static readonly bool m_ForceShadowPointSampling;

		internal const int kMinimumPunctualLightHardShadowResolution = 8;

		internal const int kMinimumPunctualLightSoftShadowResolution = 16;

		static ShadowUtils()
		{
			m_ForceShadowPointSampling = global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.Metal && global::UnityEngine.Rendering.GraphicsSettings.HasShaderDefine(global::UnityEngine.Graphics.activeTier, global::UnityEngine.Rendering.BuiltinShaderDefine.UNITY_METAL_SHADOWS_USE_POINT_FILTERING);
		}

		public static bool ExtractDirectionalLightMatrix(ref global::UnityEngine.Rendering.CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, int cascadeIndex, int shadowmapWidth, int shadowmapHeight, int shadowResolution, float shadowNearPlane, out global::UnityEngine.Vector4 cascadeSplitDistance, out ShadowSliceData shadowSliceData, out global::UnityEngine.Matrix4x4 viewMatrix, out global::UnityEngine.Matrix4x4 projMatrix)
		{
			bool result = ExtractDirectionalLightMatrix(ref cullResults, ref shadowData, shadowLightIndex, cascadeIndex, shadowmapWidth, shadowmapHeight, shadowResolution, shadowNearPlane, out cascadeSplitDistance, out shadowSliceData);
			viewMatrix = shadowSliceData.viewMatrix;
			projMatrix = shadowSliceData.projectionMatrix;
			return result;
		}

		public static bool ExtractDirectionalLightMatrix(ref global::UnityEngine.Rendering.CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, int cascadeIndex, int shadowmapWidth, int shadowmapHeight, int shadowResolution, float shadowNearPlane, out global::UnityEngine.Vector4 cascadeSplitDistance, out ShadowSliceData shadowSliceData)
		{
			shadowSliceData = default;
			bool result = cullResults.ComputeDirectionalShadowMatricesAndCullingPrimitives(shadowLightIndex, cascadeIndex, shadowData.mainLightShadowCascadesCount, shadowData.mainLightShadowCascadesSplit, shadowResolution, shadowNearPlane, out shadowSliceData.viewMatrix, out shadowSliceData.projectionMatrix, out shadowSliceData.splitData);
			cascadeSplitDistance = shadowSliceData.splitData.cullingSphere;
			shadowSliceData.offsetX = (cascadeIndex - (int)((uint)((cascadeIndex < 0) ? (cascadeIndex + 1) : cascadeIndex) >> 1 << 1)) * shadowResolution;
			shadowSliceData.offsetY = ((int)((uint)((cascadeIndex < 0) ? (cascadeIndex + 1) : cascadeIndex) >> 1 << 1) >> 1) * shadowResolution;
			shadowSliceData.resolution = shadowResolution;
			global::UnityEngine.Matrix4x4 projectionMatrix = shadowSliceData.projectionMatrix;
			global::UnityEngine.Matrix4x4 viewMatrix = shadowSliceData.viewMatrix;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ShadowUtils).TypeHandle);
			shadowSliceData.shadowTransform = GetShadowTransform(projectionMatrix, viewMatrix);
			shadowSliceData.splitData.shadowCascadeBlendCullingFactor = 1f;
			if (shadowData.mainLightShadowCascadesCount >= 2)
			{
				ApplySliceTransform(ref shadowSliceData, shadowmapWidth, shadowmapHeight);
			}
			return result;
		}

		public static bool ExtractSpotLightMatrix(ref global::UnityEngine.Rendering.CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, out global::UnityEngine.Matrix4x4 shadowMatrix, out global::UnityEngine.Matrix4x4 viewMatrix, out global::UnityEngine.Matrix4x4 projMatrix, out global::UnityEngine.Rendering.ShadowSplitData splitData)
		{
			bool result = cullResults.ComputeSpotShadowMatricesAndCullingPrimitives(shadowLightIndex, out viewMatrix, out projMatrix, out splitData);
			global::UnityEngine.Matrix4x4 proj = projMatrix;
			global::UnityEngine.Matrix4x4 view = viewMatrix;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ShadowUtils).TypeHandle);
			shadowMatrix = GetShadowTransform(proj, view);
			return result;
		}

		public static bool ExtractPointLightMatrix(ref global::UnityEngine.Rendering.CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, global::UnityEngine.CubemapFace cubemapFace, float fovBias, out global::UnityEngine.Matrix4x4 shadowMatrix, out global::UnityEngine.Matrix4x4 viewMatrix, out global::UnityEngine.Matrix4x4 projMatrix, out global::UnityEngine.Rendering.ShadowSplitData splitData)
		{
			bool result = cullResults.ComputePointShadowMatricesAndCullingPrimitives(shadowLightIndex, cubemapFace, fovBias, out viewMatrix, out projMatrix, out splitData);
			float m = viewMatrix.m10;
			float m2 = viewMatrix.m11;
			float m3 = viewMatrix.m12;
			float m4 = viewMatrix.m13;
			viewMatrix.m10 = -m;
			viewMatrix.m11 = -m2;
			viewMatrix.m12 = -m3;
			viewMatrix.m13 = -m4;
			global::UnityEngine.Matrix4x4 proj = projMatrix;
			global::UnityEngine.Matrix4x4 view = viewMatrix;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ShadowUtils).TypeHandle);
			shadowMatrix = GetShadowTransform(proj, view);
			return result;
		}

		public static void RenderShadowSlice(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.ScriptableRenderContext context, ref ShadowSliceData shadowSliceData, ref global::UnityEngine.Rendering.ShadowDrawingSettings settings, global::UnityEngine.Matrix4x4 proj, global::UnityEngine.Matrix4x4 view)
		{
			cmd.SetGlobalDepthBias(1f, 2.5f);
			int resolution = shadowSliceData.resolution;
			cmd.SetViewport(new global::UnityEngine.Rect(shadowSliceData.offsetX, shadowSliceData.offsetY, resolution, resolution));
			cmd.SetViewProjectionMatrices(view, proj);
			context.ExecuteCommandBuffer(cmd);
			cmd.Clear();
			context.DrawShadows(ref settings);
			cmd.DisableScissorRect();
			context.ExecuteCommandBuffer(cmd);
			cmd.Clear();
			cmd.SetGlobalDepthBias(0f, 0f);
		}

		public static void RenderShadowSlice(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.ScriptableRenderContext context, ref ShadowSliceData shadowSliceData, ref global::UnityEngine.Rendering.ShadowDrawingSettings settings)
		{
			global::UnityEngine.Matrix4x4 projectionMatrix = shadowSliceData.projectionMatrix;
			global::UnityEngine.Matrix4x4 viewMatrix = shadowSliceData.viewMatrix;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ShadowUtils).TypeHandle);
			RenderShadowSlice(cmd, ref context, ref shadowSliceData, ref settings, projectionMatrix, viewMatrix);
		}

		public static int GetMaxTileResolutionInAtlas(int atlasWidth, int atlasHeight, int tileCount)
		{
			int num = ((atlasWidth >= atlasHeight) ? atlasHeight : atlasWidth);
			long num2 = ((atlasWidth >= atlasHeight) ? ((uint)atlasHeight) : ((uint)atlasWidth));
			int num3 = num;
			while (true)
			{
				int num4 = atlasWidth;
				int num5 = num3;
				int num6 = num4;
				int num7 = num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				} * atlasHeight;
				int num8 = num3;
				int num9 = num7;
				if (num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} >= tileCount)
				{
					break;
				}
				int num10 = (int)(((ulong)num2 >> 1) & 0x7FFFFFFFL) << 1 >> 1;
				num3 = num10;
				num2 = (uint)num10;
			}
			return num3;
		}

		public static void ApplySliceTransform(ref ShadowSliceData shadowSliceData, int atlasWidth, int atlasHeight)
		{
			float m = global::UnityEngine.Matrix4x4.identity.m01;
			float m2 = global::UnityEngine.Matrix4x4.identity.m11;
			float m3 = global::UnityEngine.Matrix4x4.identity.m21;
			float m4 = global::UnityEngine.Matrix4x4.identity.m31;
			float m5 = global::UnityEngine.Matrix4x4.identity.m02;
			float m6 = global::UnityEngine.Matrix4x4.identity.m12;
			float m7 = global::UnityEngine.Matrix4x4.identity.m22;
			float m8 = global::UnityEngine.Matrix4x4.identity.m32;
			float m9 = global::UnityEngine.Matrix4x4.identity.m00;
			float m10 = global::UnityEngine.Matrix4x4.identity.m10;
			float m11 = global::UnityEngine.Matrix4x4.identity.m20;
			float m12 = global::UnityEngine.Matrix4x4.identity.m30;
			float m13 = global::UnityEngine.Matrix4x4.identity.m23;
			float m14 = global::UnityEngine.Matrix4x4.identity.m33;
			global::UnityEngine.Matrix4x4 shadowTransform = shadowSliceData.shadowTransform;
			int resolution = shadowSliceData.resolution;
			int offsetX = shadowSliceData.offsetX;
			int offsetY = shadowSliceData.offsetY;
			shadowSliceData.shadowTransform = new global::UnityEngine.Matrix4x4
			{
				m00 = (float)resolution * (1f / (float)atlasWidth),
				m10 = m10,
				m20 = m11,
				m30 = m12,
				m01 = m,
				m11 = (float)resolution * (1f / (float)atlasHeight),
				m21 = m3,
				m31 = m4,
				m02 = m5,
				m12 = m6,
				m22 = m7,
				m32 = m8,
				m03 = 1f / (float)atlasWidth * (float)offsetX,
				m13 = 1f / (float)atlasHeight * (float)offsetY,
				m23 = m13,
				m33 = m14
			} * shadowTransform;
		}

		public static global::UnityEngine.Vector4 GetShadowBias(ref global::UnityEngine.Rendering.VisibleLight shadowLight, int shadowLightIndex, ref ShadowData shadowData, global::UnityEngine.Matrix4x4 lightProjectionMatrix, float shadowResolution)
		{
			float y;
			float x;
			float z;
			float w;
			if ((uint)shadowLightIndex >> 31 << 31 == 0 && shadowData.bias.Count > shadowLightIndex)
			{
				float num;
				if (shadowLight.lightType == global::UnityEngine.LightType.Directional)
				{
					num = 2f / lightProjectionMatrix.m00;
				}
				else if (shadowLight.lightType != global::UnityEngine.LightType.Spot)
				{
					if (shadowLight.lightType == global::UnityEngine.LightType.Point)
					{
						global::UnityEngine.LightShadows shadows = shadowLight.light.shadows;
						int shadowSliceResolution;
						if (shadowResolution == float.PositiveInfinity)
						{
							shadowSliceResolution = int.MinValue;
						}
						else
						{
							shadowSliceResolution = ((shadowResolution == shadowResolution) ? ((!(shadowResolution < 2.1474836E+09f)) ? int.MaxValue : ((shadowResolution > -2.1474836E+09f) ? ((int)shadowResolution) : int.MinValue)) : 0);
						}
						num = global::ReSekai.Decompiler.NativeImports.tanf((global::UnityEngine.Rendering.Universal.Internal.AdditionalLightsShadowCasterPass.GetPointLightShadowFrustumFovBiasInDegrees(shadowSliceResolution, shadows == global::UnityEngine.LightShadows.Soft) + 90f) * 0.5f * ((float)3.141592653589793 / 180f)) * shadowLight.range;
					}
					else
					{
						global::UnityEngine.Debug.LogWarning("Only point, spot and directional shadow casters are supported in universal pipeline");
						num = 0f;
					}
				}
				else
				{
					num = global::ReSekai.Decompiler.NativeImports.tanf(shadowLight.spotAngle * 0.5f * ((float)3.141592653589793 / 180f)) * shadowLight.range;
				}
				global::UnityEngine.Vector4 vector = shadowData.bias[shadowLightIndex];
				global::UnityEngine.Vector4 vector2 = shadowData.bias[shadowLightIndex];
				global::UnityEngine.LightType lightType = shadowLight.lightType;
				if (!shadowData.supportsSoftShadows)
				{
					float num2 = num / shadowResolution * -vector.x;
					y = ((lightType != global::UnityEngine.LightType.Point) ? (num / shadowResolution * -vector2.y) : 0f);
					x = num2;
					z = 0f;
					w = 0f;
				}
				else if (shadowLight.light.shadows != global::UnityEngine.LightShadows.Soft)
				{
					float num3 = num / shadowResolution * -vector.x;
					y = ((lightType != global::UnityEngine.LightType.Point) ? (num / shadowResolution * -vector2.y) : 0f);
					x = num3;
					z = 0f;
					w = 0f;
				}
				else
				{
					int value;
					if (!shadowLight.light.TryGetComponent<UniversalAdditionalLightData>(out var component))
					{
						value = 1075838976;
					}
					else
					{
						SoftShadowQuality softShadowQuality = component.softShadowQuality;
						value = ((softShadowQuality + -1 == SoftShadowQuality.UsePipelineSettings) ? 1069547520 : ((softShadowQuality + -1 != SoftShadowQuality.Medium) ? 1075838976 : 1080033280));
					}
					float num4 = num / shadowResolution * -vector.x * global::System.BitConverter.Int32BitsToSingle(value);
					y = ((lightType != global::UnityEngine.LightType.Point) ? (num / shadowResolution * -vector2.y) : 0f) * global::System.BitConverter.Int32BitsToSingle(value);
					x = num4;
					z = 0f;
					w = 0f;
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning($"{shadowLightIndex} is not a valid light index.");
				x = global::UnityEngine.Vector4.zero.x;
				y = global::UnityEngine.Vector4.zero.y;
				z = global::UnityEngine.Vector4.zero.z;
				w = global::UnityEngine.Vector4.zero.w;
			}
			return new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}

		internal static void GetScaleAndBiasForLinearDistanceFade(float fadeDistance, float border, out float scale, out float bias)
		{
			float num;
			if (border < 0.0001f)
			{
				scale = 1000f;
				num = fadeDistance * -1000f;
			}
			else
			{
				scale = 1f / (fadeDistance - (1f - border) * (1f - border) * fadeDistance);
				num = -((1f - border) * (1f - border) * fadeDistance) / (fadeDistance - (1f - border) * (1f - border) * fadeDistance);
			}
			bias = num;
		}

		public static void SetupShadowCasterConstantBuffer(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.VisibleLight shadowLight, global::UnityEngine.Vector4 shadowBias)
		{
			cmd.SetGlobalVector("_ShadowBias", shadowBias);
			global::UnityEngine.Vector4 column = shadowLight.localToWorldMatrix.GetColumn(2);
			cmd.SetGlobalVector("_LightDirection", new global::UnityEngine.Vector4
			{
				x = -column.x,
				y = -column.y,
				z = -column.z
			});
			global::UnityEngine.Vector4 column2 = shadowLight.localToWorldMatrix.GetColumn(3);
			cmd.SetGlobalVector("_LightPosition", new global::UnityEngine.Vector4
			{
				x = column2.x,
				y = column2.y,
				z = column2.z,
				w = 1f
			});
		}

		private static global::UnityEngine.RenderTextureDescriptor GetTemporaryShadowTextureDescriptor(int width, int height, int bits)
		{
			global::UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetDepthStencilFormat(bits, 0);
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
			renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor(width, height, global::UnityEngine.Experimental.Rendering.GraphicsFormat.None, depthStencilFormat);
			global::UnityEngine.Rendering.ShadowSamplingMode shadowSamplingMode = ((!RenderingUtils.SupportsRenderTextureFormat(global::UnityEngine.RenderTextureFormat.Shadowmap)) ? global::UnityEngine.Rendering.ShadowSamplingMode.None : ((global::UnityEngine.Rendering.ShadowSamplingMode)((((global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2) ? 1 : 0) & 1) << 1)));
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor;
			result.shadowSamplingMode = shadowSamplingMode;
			return result;
		}

		[global::System.ObsoleteAttribute("Use AllocShadowRT or ShadowRTReAllocateIfNeeded")]
		public static global::UnityEngine.RenderTexture GetTemporaryShadowTexture(int width, int height, int bits)
		{
			global::UnityEngine.RenderTexture temporary = global::UnityEngine.RenderTexture.GetTemporary(GetTemporaryShadowTextureDescriptor(width, height, bits));
			if (temporary is null)
			{
				throw new global::System.NullReferenceException();
			}
			temporary.filterMode = (global::UnityEngine.FilterMode)((m_ForceShadowPointSampling ? 1 : 0) ^ 1);
			temporary.wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
			return temporary;
		}

		public static bool ShadowRTNeedsReAlloc(global::UnityEngine.Rendering.RTHandle handle, int width, int height, int bits, int anisoLevel, float mipMapBias, string name)
		{
			if (handle != null)
			{
				if (handle.rt == null)
				{
					return true;
				}
				global::UnityEngine.RenderTextureDescriptor temporaryShadowTextureDescriptor = GetTemporaryShadowTextureDescriptor(width, height, bits);
				global::UnityEngine.RenderTexture rt = handle.rt;
				if (rt is null)
				{
					throw new global::System.NullReferenceException();
				}
				bool forceShadowPointSampling = m_ForceShadowPointSampling;
				global::UnityEngine.FilterMode filterMode = rt.filterMode;
				if (forceShadowPointSampling)
				{
					if (filterMode != global::UnityEngine.FilterMode.Point)
					{
						return true;
					}
				}
				else if (filterMode != global::UnityEngine.FilterMode.Bilinear)
				{
					return true;
				}
				return RenderingUtils.RTHandleNeedsReAlloc(handle, RTHandleResourcePool.CreateTextureDesc(temporaryShadowTextureDescriptor, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode.Explicit, anisoLevel, mipMapBias, (!m_ForceShadowPointSampling) ? global::UnityEngine.FilterMode.Bilinear : global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, name), scaled: false);
			}
			return true;
		}

		public static global::UnityEngine.Rendering.RTHandle AllocShadowRT(int width, int height, int bits, int anisoLevel, float mipMapBias, string name)
		{
			return global::UnityEngine.Rendering.RTHandles.Alloc(GetTemporaryShadowTextureDescriptor(width, height, bits), (global::UnityEngine.FilterMode)((m_ForceShadowPointSampling ? 1 : 0) ^ 1), global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: true, 1, 0f, name);
		}

		public static bool ShadowRTReAllocateIfNeeded(ref global::UnityEngine.Rendering.RTHandle handle, int width, int height, int bits, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			bool flag = ShadowRTNeedsReAlloc(handle, width, height, bits, anisoLevel, mipMapBias, name);
			if (flag)
			{
				handle?.Release();
				handle = AllocShadowRT(width, height, bits, anisoLevel, mipMapBias, name);
			}
			return flag;
		}

		private static global::UnityEngine.Matrix4x4 GetShadowTransform(global::UnityEngine.Matrix4x4 proj, global::UnityEngine.Matrix4x4 view)
		{
			float m16;
			float m17;
			float m18;
			float m19;
			float m20;
			float m21;
			float m22;
			float m23;
			float m24;
			float m25;
			float m26;
			float m27;
			float m28;
			float m29;
			float m30;
			float m31;
			if (!global::UnityEngine.SystemInfo.usesReversedZBuffer)
			{
				float m = proj.m00;
				float m2 = proj.m10;
				float m3 = proj.m20;
				float m4 = proj.m30;
				float m5 = proj.m01;
				float m6 = proj.m11;
				float m7 = proj.m21;
				float m8 = proj.m31;
				float m9 = proj.m02;
				float m10 = proj.m12;
				float m11 = proj.m22;
				float m12 = proj.m32;
				float m13 = proj.m03;
				float m14 = proj.m13;
				float m15 = proj.m23;
				m16 = proj.m33;
				m17 = m15;
				m18 = m14;
				m19 = m13;
				m20 = m12;
				m21 = m11;
				m22 = m10;
				m23 = m9;
				m24 = m8;
				m25 = m7;
				m26 = m6;
				m27 = m5;
				m28 = m4;
				m29 = m3;
				m30 = m2;
				m31 = m;
			}
			else
			{
				float m32 = proj.m00;
				float m33 = proj.m10;
				float num = -proj.m20;
				float m34 = proj.m30;
				float m35 = proj.m01;
				float m36 = proj.m11;
				float num2 = -proj.m21;
				float m37 = proj.m31;
				float m38 = proj.m02;
				float m39 = proj.m12;
				float num3 = -proj.m22;
				float m40 = proj.m32;
				float m41 = proj.m03;
				float m42 = proj.m13;
				float num4 = -proj.m23;
				m16 = proj.m33;
				m17 = num4;
				m18 = m42;
				m19 = m41;
				m20 = m40;
				m21 = num3;
				m22 = m39;
				m23 = m38;
				m24 = m37;
				m25 = num2;
				m26 = m36;
				m27 = m35;
				m28 = m34;
				m29 = num;
				m30 = m33;
				m31 = m32;
			}
			global::UnityEngine.Matrix4x4 matrix4x = new global::UnityEngine.Matrix4x4
			{
				m00 = m31,
				m10 = m30,
				m20 = m29,
				m30 = m28,
				m01 = m27,
				m11 = m26,
				m21 = m25,
				m31 = m24,
				m02 = m23,
				m12 = m22,
				m22 = m21,
				m32 = m20,
				m03 = m19,
				m13 = m18,
				m23 = m17,
				m33 = m16
			} * view;
			float m43 = global::UnityEngine.Matrix4x4.identity.m31;
			float m44 = global::UnityEngine.Matrix4x4.identity.m02;
			float m45 = global::UnityEngine.Matrix4x4.identity.m12;
			float m46 = global::UnityEngine.Matrix4x4.identity.m22;
			float m47 = global::UnityEngine.Matrix4x4.identity.m00;
			float m48 = global::UnityEngine.Matrix4x4.identity.m10;
			float m49 = global::UnityEngine.Matrix4x4.identity.m20;
			float m50 = global::UnityEngine.Matrix4x4.identity.m30;
			float m51 = global::UnityEngine.Matrix4x4.identity.m01;
			float m52 = global::UnityEngine.Matrix4x4.identity.m11;
			float m53 = global::UnityEngine.Matrix4x4.identity.m21;
			float m54 = global::UnityEngine.Matrix4x4.identity.m31;
			float m55 = global::UnityEngine.Matrix4x4.identity.m32;
			float m56 = global::UnityEngine.Matrix4x4.identity.m33;
			return new global::UnityEngine.Matrix4x4
			{
				m00 = 0.5f,
				m10 = m48,
				m20 = m49,
				m30 = m50,
				m01 = m51,
				m11 = 0.5f,
				m21 = m53,
				m31 = m54,
				m02 = m44,
				m12 = m45,
				m22 = 0.5f,
				m32 = m55,
				m03 = 0.5f,
				m13 = 0.5f,
				m23 = 0.5f,
				m33 = m56
			} * matrix4x;
		}

		internal static float SoftShadowQualityToShaderProperty(global::UnityEngine.Light light, bool softShadowsEnabled)
		{
			if (!light.TryGetComponent<UniversalAdditionalLightData>(out var component))
			{
				return (!softShadowsEnabled) ? 0f : 1f;
			}
			SoftShadowQuality softShadowQuality = component.softShadowQuality;
			SoftShadowQuality? softShadowQuality2;
			if (softShadowQuality == SoftShadowQuality.UsePipelineSettings)
			{
				UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
				if (asset is not null)
				{
					softShadowQuality = asset.softShadowQuality;
					softShadowQuality2 = null;
					softShadowQuality2 = softShadowQuality;
				}
				else
				{
					softShadowQuality2 = null;
				}
			}
			else
			{
				softShadowQuality2 = null;
				softShadowQuality2 = softShadowQuality;
			}
			int num = global::System.Math.Max((int)softShadowQuality2.Value, 1);
			return ((!softShadowsEnabled) ? 0f : 1f) * (float)num;
		}

		internal static bool SupportsPerLightSoftShadowQuality()
		{
			return !PlatformAutoDetect.isXRMobile;
		}

		internal static void SetPerLightSoftShadowKeyword(global::UnityEngine.Rendering.CommandBuffer cmd, bool hasSoftShadows)
		{
			if (SupportsPerLightSoftShadowQuality())
			{
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT", hasSoftShadows);
			}
		}

		internal static void SetSoftShadowQualityShaderKeywords(global::UnityEngine.Rendering.CommandBuffer cmd, ref ShadowData shadowData)
		{
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT", shadowData.isKeywordSoftShadowsEnabled);
			string keyword;
			if (SupportsPerLightSoftShadowQuality())
			{
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_LOW", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_MEDIUM", state: false);
				keyword = "_SHADOWS_SOFT_HIGH";
			}
			else
			{
				if (!shadowData.isKeywordSoftShadowsEnabled)
				{
					return;
				}
				UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
				bool state;
				if (asset is not null && asset.softShadowQuality == SoftShadowQuality.Low)
				{
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_LOW", state: true);
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_MEDIUM", state: false);
					state = false;
				}
				else
				{
					if (!shadowData.isKeywordSoftShadowsEnabled)
					{
						return;
					}
					UniversalRenderPipelineAsset asset2 = UniversalRenderPipeline.asset;
					if (asset2 is not null && asset2.softShadowQuality == SoftShadowQuality.Medium)
					{
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_LOW", state: false);
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_MEDIUM", state: true);
						state = false;
					}
					else
					{
						if (!shadowData.isKeywordSoftShadowsEnabled)
						{
							return;
						}
						UniversalRenderPipelineAsset asset3 = UniversalRenderPipeline.asset;
						if (asset3 is null || asset3.softShadowQuality != SoftShadowQuality.High)
						{
							return;
						}
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_LOW", state: false);
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_MEDIUM", state: false);
						state = true;
					}
				}
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_HIGH", state);
				keyword = "_SHADOWS_SOFT";
			}
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, keyword, state: false);
		}

		internal static bool IsValidShadowCastingLight(ref LightData lightData, int i)
		{
			if (lightData.mainLightIndex != i)
			{
				ref global::UnityEngine.Rendering.VisibleLight reference = ref lightData.visibleLights.UnsafeElementAt(i);
				if (reference.lightType == global::UnityEngine.LightType.Directional)
				{
					return false;
				}
				global::UnityEngine.Light light = reference.light;
				if (!(light != null))
				{
					return false;
				}
				global::UnityEngine.LightShadows shadows = light.shadows;
				if (shadows == global::UnityEngine.LightShadows.None)
				{
					return (byte)(shadows & (global::UnityEngine.LightShadows)0xFF) != 0;
				}
				float shadowStrength = light.shadowStrength;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				float num = global::System.Math.Abs(0f - shadowStrength);
				float num2 = global::System.Math.Abs(shadowStrength);
				float num3 = 0f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				float num12;
				if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
				{
					float num7 = global::System.Math.Abs(shadowStrength);
					float num8 = 0f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
				}
				else
				{
					num12 = epsilon * 8f;
				}
				return !(num < num12);
			}
			return false;
		}

		internal static int GetPunctualLightShadowSlicesCount(in global::UnityEngine.LightType lightType)
		{
			global::UnityEngine.LightType lightType2 = lightType;
			if (lightType2 != global::UnityEngine.LightType.Spot)
			{
				return (lightType2 == global::UnityEngine.LightType.Point) ? 6 : 0;
			}
			return 1;
		}

		internal static int MinimalPunctualLightShadowResolution(bool softShadow)
		{
			return (!softShadow) ? 8 : 16;
		}
	}
}
