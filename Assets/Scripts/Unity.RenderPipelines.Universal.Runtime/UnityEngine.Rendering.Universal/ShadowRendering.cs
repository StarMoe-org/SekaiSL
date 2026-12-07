using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal static class ShadowRendering
	{
		private static readonly int k_LightPosID = global::UnityEngine.Shader.PropertyToID("_LightPos");

		private static readonly int k_SelfShadowingID = global::UnityEngine.Shader.PropertyToID("_SelfShadowing");

		private static readonly int k_ShadowStencilGroupID = global::UnityEngine.Shader.PropertyToID("_ShadowStencilGroup");

		private static readonly int k_ShadowIntensityID = global::UnityEngine.Shader.PropertyToID("_ShadowIntensity");

		private static readonly int k_ShadowVolumeIntensityID = global::UnityEngine.Shader.PropertyToID("_ShadowVolumeIntensity");

		private static readonly int k_ShadowRadiusID = global::UnityEngine.Shader.PropertyToID("_ShadowRadius");

		private static readonly int k_ShadowColorMaskID = global::UnityEngine.Shader.PropertyToID("_ShadowColorMask");

		private static readonly int k_ShadowModelMatrixID = global::UnityEngine.Shader.PropertyToID("_ShadowModelMatrix");

		private static readonly int k_ShadowModelInvMatrixID = global::UnityEngine.Shader.PropertyToID("_ShadowModelInvMatrix");

		private static readonly int k_ShadowModelScaleID = global::UnityEngine.Shader.PropertyToID("_ShadowModelScale");

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerShadows = new global::UnityEngine.Rendering.ProfilingSampler("Draw 2D Shadow Texture");

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerShadowsA = new global::UnityEngine.Rendering.ProfilingSampler("Draw 2D Shadows (A)");

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerShadowsR = new global::UnityEngine.Rendering.ProfilingSampler("Draw 2D Shadows (R)");

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerShadowsG = new global::UnityEngine.Rendering.ProfilingSampler("Draw 2D Shadows (G)");

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerShadowsB = new global::UnityEngine.Rendering.ProfilingSampler("Draw 2D Shadows (B)");

		private static global::UnityEngine.Rendering.RTHandle[] m_RenderTargets = null;

		private static int[] m_RenderTargetIds = null;

		private static global::UnityEngine.Rendering.RenderTargetIdentifier[] m_LightInputTextures = null;

		private static readonly global::UnityEngine.Color[] k_ColorLookup;

		private static readonly global::UnityEngine.Rendering.ProfilingSampler[] m_ProfilingSamplerShadowColorsLookup;

		public static uint maxTextureCount { get; private set; }

		public static void InitializeBudget(uint maxTextureCount)
		{
			if (m_RenderTargets == null || m_RenderTargets.Length != maxTextureCount)
			{
				m_RenderTargets = new global::UnityEngine.Rendering.RTHandle[maxTextureCount];
				m_RenderTargetIds = new int[maxTextureCount];
				ShadowRendering.maxTextureCount = maxTextureCount;
				if (maxTextureCount != 0)
				{
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						m_RenderTargetIds[(nint)num2] = global::UnityEngine.Shader.PropertyToID($"ShadowTex_{num}");
						int[] renderTargetIds = m_RenderTargetIds;
						global::UnityEngine.Rendering.RTHandle[] renderTargets = m_RenderTargets;
						global::UnityEngine.Rendering.RTHandle rTHandle = global::UnityEngine.Rendering.RTHandles.Alloc(renderTargetIds[(nint)num2], $"ShadowTex_{num}");
						if (renderTargets == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (rTHandle != null)
						{
							object obj = rTHandle;
							if (((!renderTargets.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						renderTargets[(nint)num2] = rTHandle;
						if (num + 1 >= maxTextureCount)
						{
							break;
						}
						num2 = num + 1;
						num++;
					}
				}
			}
			if (m_LightInputTextures != null)
			{
				if (m_LightInputTextures.Length != maxTextureCount)
				{
					m_LightInputTextures = new global::UnityEngine.Rendering.RenderTargetIdentifier[maxTextureCount];
				}
			}
			else
			{
				m_LightInputTextures = new global::UnityEngine.Rendering.RenderTargetIdentifier[maxTextureCount];
			}
		}

		private static global::UnityEngine.Material[] CreateMaterials(global::UnityEngine.Shader shader, int pass = 0)
		{
			global::UnityEngine.Material[] array = new global::UnityEngine.Material[4];
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				global::UnityEngine.Material material = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(shader);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (material is not null && !(material is global::UnityEngine.Material))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = material;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2].SetInt(k_ShadowColorMaskID, 1 << num);
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				bool flag = array[(nint)num2].SetPass(pass);
				if (num + 1 == 4)
				{
					break;
				}
				num++;
				num2++;
			}
			return array;
		}

		private static global::UnityEngine.Material GetProjectedShadowMaterial(this Renderer2DData rendererData, int colorIndex)
		{
			global::UnityEngine.Material[] projectedShadowMaterial = rendererData.projectedShadowMaterial;
			if (projectedShadowMaterial != null)
			{
				if (projectedShadowMaterial.Length == 0)
				{
					rendererData.projectedShadowMaterial = CreateMaterials(rendererData.projectedShadowShader);
				}
				else
				{
					global::UnityEngine.Material material = projectedShadowMaterial[0];
					if (rendererData.projectedShadowShader != material.shader)
					{
						rendererData.projectedShadowMaterial = CreateMaterials(rendererData.projectedShadowShader);
					}
				}
			}
			else
			{
				rendererData.projectedShadowMaterial = CreateMaterials(rendererData.projectedShadowShader);
			}
			return rendererData.projectedShadowMaterial[colorIndex];
		}

		private static global::UnityEngine.Material GetStencilOnlyShadowMaterial(this Renderer2DData rendererData, int colorIndex)
		{
			global::UnityEngine.Material[] stencilOnlyShadowMaterial = rendererData.stencilOnlyShadowMaterial;
			if (stencilOnlyShadowMaterial != null)
			{
				if (stencilOnlyShadowMaterial.Length == 0)
				{
					rendererData.stencilOnlyShadowMaterial = CreateMaterials(rendererData.projectedShadowShader, 1);
				}
				else
				{
					global::UnityEngine.Material material = stencilOnlyShadowMaterial[0];
					if (rendererData.projectedShadowShader != material.shader)
					{
						rendererData.stencilOnlyShadowMaterial = CreateMaterials(rendererData.projectedShadowShader, 1);
					}
				}
			}
			else
			{
				rendererData.stencilOnlyShadowMaterial = CreateMaterials(rendererData.projectedShadowShader, 1);
			}
			return rendererData.stencilOnlyShadowMaterial[colorIndex];
		}

		private static global::UnityEngine.Material GetSpriteSelfShadowMaterial(this Renderer2DData rendererData, int colorIndex)
		{
			global::UnityEngine.Material[] spriteSelfShadowMaterial = rendererData.spriteSelfShadowMaterial;
			if (spriteSelfShadowMaterial != null)
			{
				if (spriteSelfShadowMaterial.Length == 0)
				{
					rendererData.spriteSelfShadowMaterial = CreateMaterials(rendererData.spriteShadowShader);
				}
				else
				{
					global::UnityEngine.Material material = spriteSelfShadowMaterial[0];
					if (rendererData.spriteShadowShader != material.shader)
					{
						rendererData.spriteSelfShadowMaterial = CreateMaterials(rendererData.spriteShadowShader);
					}
				}
			}
			else
			{
				rendererData.spriteSelfShadowMaterial = CreateMaterials(rendererData.spriteShadowShader);
			}
			return rendererData.spriteSelfShadowMaterial[colorIndex];
		}

		private static global::UnityEngine.Material GetSpriteUnshadowMaterial(this Renderer2DData rendererData, int colorIndex)
		{
			global::UnityEngine.Material[] spriteUnshadowMaterial = rendererData.spriteUnshadowMaterial;
			if (spriteUnshadowMaterial != null)
			{
				if (spriteUnshadowMaterial.Length == 0)
				{
					rendererData.spriteUnshadowMaterial = CreateMaterials(rendererData.spriteUnshadowShader);
				}
				else
				{
					global::UnityEngine.Material material = spriteUnshadowMaterial[0];
					if (rendererData.spriteUnshadowShader != material.shader)
					{
						rendererData.spriteUnshadowMaterial = CreateMaterials(rendererData.spriteUnshadowShader);
					}
				}
			}
			else
			{
				rendererData.spriteUnshadowMaterial = CreateMaterials(rendererData.spriteUnshadowShader);
			}
			return rendererData.spriteUnshadowMaterial[colorIndex];
		}

		private static global::UnityEngine.Material GetGeometryUnshadowMaterial(this Renderer2DData rendererData, int colorIndex)
		{
			global::UnityEngine.Material[] geometryUnshadowMaterial = rendererData.geometryUnshadowMaterial;
			if (geometryUnshadowMaterial != null)
			{
				if (geometryUnshadowMaterial.Length == 0)
				{
					rendererData.geometryUnshadowMaterial = CreateMaterials(rendererData.geometryUnshadowShader);
				}
				else
				{
					global::UnityEngine.Material material = geometryUnshadowMaterial[0];
					if (rendererData.geometryUnshadowShader != material.shader)
					{
						rendererData.geometryUnshadowMaterial = CreateMaterials(rendererData.geometryUnshadowShader);
					}
				}
			}
			else
			{
				rendererData.geometryUnshadowMaterial = CreateMaterials(rendererData.geometryUnshadowShader);
			}
			return rendererData.geometryUnshadowMaterial[colorIndex];
		}

		public static void CreateShadowRenderTexture(IRenderPass2D pass, RenderingData renderingData, global::UnityEngine.Rendering.CommandBuffer cmdBuffer, int shadowIndex)
		{
			CreateShadowRenderTexture(pass, m_RenderTargetIds[shadowIndex], renderingData, cmdBuffer);
		}

		public static bool PrerenderShadows(IRenderPass2D pass, RenderingData renderingData, global::UnityEngine.Rendering.CommandBuffer cmdBuffer, int layerToRender, Light2D light, int shadowIndex, float shadowIntensity)
		{
			if (shadowIndex == (int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2))
			{
				CreateShadowRenderTexture(pass, renderingData, cmdBuffer, (int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2) >> 2);
			}
			bool result = RenderShadows(pass, renderingData, cmdBuffer, layerToRender, light, 0f, m_RenderTargets[(int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2) >> 2].nameID, shadowIndex - (int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2));
			global::UnityEngine.Rendering.RTHandle rTHandle = m_RenderTargets[(int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2) >> 2];
			global::UnityEngine.Rendering.RenderTargetIdentifier[] lightInputTextures = m_LightInputTextures;
			global::UnityEngine.Rendering.RenderTargetIdentifier nameID = rTHandle.nameID;
			int num = lightInputTextures.Length;
			if ((uint)((int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2) >> 2) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			lightInputTextures[(int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2) >> 2] = nameID;
			return result;
		}

		public static void SetGlobalShadowTexture(global::UnityEngine.Rendering.CommandBuffer cmdBuffer, Light2D light, int shadowIndex)
		{
			global::UnityEngine.Rendering.RenderTargetIdentifier[] lightInputTextures = m_LightInputTextures;
			int num = lightInputTextures.Length;
			if ((uint)((int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2) >> 2) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			cmdBuffer.SetGlobalTexture("_ShadowTex", lightInputTextures[(int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2) >> 2]);
			cmdBuffer.SetGlobalColor(k_ShadowColorMaskID, k_ColorLookup[shadowIndex - (int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2)]);
			cmdBuffer.SetGlobalFloat(k_ShadowIntensityID, 1f - light.shadowIntensity);
			cmdBuffer.SetGlobalFloat(k_ShadowVolumeIntensityID, 1f - light.shadowVolumeIntensity);
		}

		public static void DisableGlobalShadowTexture(global::UnityEngine.Rendering.CommandBuffer cmdBuffer)
		{
			cmdBuffer.SetGlobalFloat(k_ShadowIntensityID, 1f);
			cmdBuffer.SetGlobalFloat(k_ShadowVolumeIntensityID, 1f);
		}

		private static void CreateShadowRenderTexture(IRenderPass2D pass, int handleId, RenderingData renderingData, global::UnityEngine.Rendering.CommandBuffer cmdBuffer)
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
			renderTextureDescriptor.useMipMap = false;
			renderTextureDescriptor.autoGenerateMips = false;
			renderTextureDescriptor.depthBufferBits = 24;
			renderTextureDescriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
			if (cmdBuffer == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor;
			desc.msaaSamples = 1;
			desc.dimension = global::UnityEngine.Rendering.TextureDimension.Tex2D;
			cmdBuffer.GetTemporaryRT(handleId, desc, global::UnityEngine.FilterMode.Bilinear);
		}

		public static void ReleaseShadowRenderTexture(global::UnityEngine.Rendering.CommandBuffer cmdBuffer, int shadowIndex)
		{
			if ((shadowIndex & 3) == 0)
			{
				int[] renderTargetIds = m_RenderTargetIds;
				int num = renderTargetIds.Length;
				if ((uint)((int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2) >> 2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (cmdBuffer == null)
				{
					throw new global::System.NullReferenceException();
				}
				cmdBuffer.ReleaseTemporaryRT(renderTargetIds[(int)((uint)((shadowIndex >= 0) ? shadowIndex : (shadowIndex + 3)) >> 2 << 2) >> 2]);
			}
		}

		public static void SetShadowProjectionGlobals(global::UnityEngine.Rendering.CommandBuffer cmdBuffer, ShadowCaster2D shadowCaster)
		{
			float y = shadowCaster.m_CachedLossyScale.y;
			float z = shadowCaster.m_CachedLossyScale.z;
			float x = shadowCaster.m_CachedLossyScale.x;
			cmdBuffer.SetGlobalVector(k_ShadowModelScaleID, new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z
			});
			cmdBuffer.SetGlobalMatrix(k_ShadowModelMatrixID, shadowCaster.m_CachedShadowMatrix);
			cmdBuffer.SetGlobalMatrix(k_ShadowModelInvMatrixID, shadowCaster.m_CachedInverseShadowMatrix);
		}

		public static bool RenderShadows(IRenderPass2D pass, RenderingData renderingData, global::UnityEngine.Rendering.CommandBuffer cmdBuffer, int layerToRender, Light2D light, float shadowIntensity, global::UnityEngine.Rendering.RenderTargetIdentifier renderTexture, int colorBit)
		{
			global::UnityEngine.Rendering.ProfilingSampler profilingSamplerShadows = m_ProfilingSamplerShadows;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmdBuffer, profilingSamplerShadows);
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> shadowCasterGroups = ShadowCasterGroup2DManager.shadowCasterGroups;
			bool flag;
			if (shadowCasterGroups != null)
			{
				if (shadowCasterGroups.Count >= 1)
				{
					int num = 0;
					flag = false;
					try
					{
						while (true)
						{
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCaster2D> shadowCasters = shadowCasterGroups[num].GetShadowCasters();
							if (shadowCasters != null && shadowCasters.Count >= 1)
							{
								int num2 = 0;
								while (true)
								{
									ShadowCaster2D shadowCaster2D = shadowCasters[num2];
									if (shadowCaster2D != null && shadowCaster2D.IsLit(light) && shadowCaster2D.IsShadowedLayer(layerToRender))
									{
										flag = true;
										break;
									}
									if (num2 + 1 >= shadowCasters.Count)
									{
										break;
									}
									num2++;
								}
							}
							if (num + 1 >= shadowCasterGroups.Count)
							{
								break;
							}
							num++;
						}
						if (flag)
						{
							cmdBuffer.SetRenderTarget(renderTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.DontCare);
							global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSamplerShadowColorsLookup[colorBit];
							global::UnityEngine.Rendering.ProfilingScope profilingScope2 = default;
							using (new global::UnityEngine.Rendering.ProfilingScope(cmdBuffer, sampler))
							{
								if (colorBit != 0)
								{
									cmdBuffer.ClearRenderTarget(clearDepth: true, clearColor: false, default);
								}
								else
								{
									cmdBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, default);
								}
								float radius = light.boundingSphere.radius;
								int nameID = k_LightPosID;
								global::UnityEngine.Vector3 position = light.transform.position;
								cmdBuffer.SetGlobalVector(nameID, new global::UnityEngine.Vector4
								{
									x = position.x,
									y = position.y,
									z = position.z
								});
								cmdBuffer.SetGlobalFloat(k_ShadowRadiusID, radius);
								cmdBuffer.SetGlobalColor(k_ShadowColorMaskID, k_ColorLookup[colorBit]);
								global::UnityEngine.Material geometryUnshadowMaterial = pass.rendererData.GetGeometryUnshadowMaterial(colorBit);
								global::UnityEngine.Material projectedShadowMaterial = pass.rendererData.GetProjectedShadowMaterial(colorBit);
								global::UnityEngine.Material spriteSelfShadowMaterial = pass.rendererData.GetSpriteSelfShadowMaterial(colorBit);
								global::UnityEngine.Material spriteUnshadowMaterial = pass.rendererData.GetSpriteUnshadowMaterial(colorBit);
								global::UnityEngine.Material stencilOnlyShadowMaterial = pass.rendererData.GetStencilOnlyShadowMaterial(colorBit);
								if (shadowCasterGroups.Count < 1)
								{
									flag = true;
								}
								else
								{
									int num3 = 0;
									while (true)
									{
										global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCaster2D> shadowCasters2 = shadowCasterGroups[num3].GetShadowCasters();
										if (shadowCasters2 != null && shadowCasters2.Count >= 1)
										{
											int num4 = 0;
											int count;
											while (true)
											{
												ShadowCaster2D shadowCaster2D2 = shadowCasters2[num4];
												if (shadowCaster2D2.IsLit(light) && shadowCaster2D2 != null && projectedShadowMaterial != null && shadowCaster2D2.IsShadowedLayer(layerToRender) && shadowCaster2D2.castsShadows)
												{
													SetShadowProjectionGlobals(cmdBuffer, shadowCaster2D2);
													cmdBuffer.DrawMesh(matrix: shadowCaster2D2.m_CachedLocalToWorldMatrix, mesh: shadowCaster2D2.mesh, material: geometryUnshadowMaterial, submeshIndex: 0, shaderPass: 0);
													cmdBuffer.DrawMesh(matrix: shadowCaster2D2.m_CachedLocalToWorldMatrix, mesh: shadowCaster2D2.mesh, material: projectedShadowMaterial, submeshIndex: 0, shaderPass: 0);
													cmdBuffer.DrawMesh(matrix: shadowCaster2D2.m_CachedLocalToWorldMatrix, mesh: shadowCaster2D2.mesh, material: geometryUnshadowMaterial, submeshIndex: 0, shaderPass: 1);
												}
												count = shadowCasters2.Count;
												if (num4 + 1 >= count)
												{
													break;
												}
												num4++;
											}
											if (count >= 1)
											{
												int num5 = 0;
												int count2;
												while (true)
												{
													ShadowCaster2D shadowCaster2D3 = shadowCasters2[num5];
													if (shadowCaster2D3.IsLit(light) && shadowCaster2D3 != null && shadowCaster2D3.IsShadowedLayer(layerToRender))
													{
														if (shadowCaster2D3.useRendererSilhouette)
														{
															bool flag2 = shadowCaster2D3.TryGetComponent<global::UnityEngine.Renderer>(out var component);
															if (component != null)
															{
																bool selfShadows = shadowCaster2D3.selfShadows;
																if ((selfShadows ? spriteSelfShadowMaterial : spriteUnshadowMaterial) != null)
																{
																	cmdBuffer.DrawRenderer(component, selfShadows ? spriteSelfShadowMaterial : spriteUnshadowMaterial);
																}
															}
														}
														else
														{
															global::UnityEngine.Matrix4x4 cachedLocalToWorldMatrix = shadowCaster2D3.m_CachedLocalToWorldMatrix;
															bool selfShadows2 = shadowCaster2D3.selfShadows;
															if ((selfShadows2 ? spriteSelfShadowMaterial : spriteUnshadowMaterial) != null)
															{
																cmdBuffer.DrawMesh(shadowCaster2D3.mesh, cachedLocalToWorldMatrix, selfShadows2 ? spriteSelfShadowMaterial : spriteUnshadowMaterial);
															}
														}
													}
													count2 = shadowCasters2.Count;
													if (num5 + 1 >= count2)
													{
														break;
													}
													num5++;
												}
												if (count2 >= 1)
												{
													int num6 = 0;
													while (true)
													{
														ShadowCaster2D shadowCaster2D4 = shadowCasters2[num6];
														if (shadowCaster2D4.IsLit(light) && shadowCaster2D4 != null && projectedShadowMaterial != null && shadowCaster2D4.IsShadowedLayer(layerToRender) && shadowCaster2D4.castsShadows)
														{
															SetShadowProjectionGlobals(cmdBuffer, shadowCaster2D4);
															cmdBuffer.DrawMesh(matrix: shadowCaster2D4.m_CachedLocalToWorldMatrix, mesh: shadowCaster2D4.mesh, material: projectedShadowMaterial, submeshIndex: 0, shaderPass: 1);
														}
														if (num6 + 1 >= shadowCasters2.Count)
														{
															break;
														}
														num6++;
													}
												}
											}
										}
										if (num3 + 1 >= shadowCasterGroups.Count)
										{
											break;
										}
										num3++;
									}
									flag = true;
								}
							}
						}
					}
					finally
					{
						profilingScope.Dispose();
					}
					return flag;
				}
				flag = false;
			}
			else
			{
				flag = false;
			}
			profilingScope.Dispose();
			return flag;
		}

		static ShadowRendering()
		{
			global::UnityEngine.Color[] array = new global::UnityEngine.Color[4];
			int num = array.Length;
			array[0] = new global::UnityEngine.Color
			{
				a = 1f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Color
			{
				b = 1f
			};
			array[2] = new global::UnityEngine.Color
			{
				g = 1f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Color
			{
				r = 1f
			};
			k_ColorLookup = array;
			global::UnityEngine.Rendering.ProfilingSampler[] array2 = new global::UnityEngine.Rendering.ProfilingSampler[4] { m_ProfilingSamplerShadowsA, m_ProfilingSamplerShadowsB, m_ProfilingSamplerShadowsG, null };
			global::UnityEngine.Rendering.ProfilingSampler profilingSamplerShadowsR = m_ProfilingSamplerShadowsR;
			if (profilingSamplerShadowsR != null)
			{
				array2[3] = profilingSamplerShadowsR;
				m_ProfilingSamplerShadowColorsLookup = array2;
			}
			else
			{
				array2[3] = profilingSamplerShadowsR;
				m_ProfilingSamplerShadowColorsLookup = array2;
			}
		}
	}
}
