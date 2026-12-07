using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class Render2DLightingPass : ScriptableRenderPass, IRenderPass2D
	{
		private static readonly int k_HDREmulationScaleID = global::UnityEngine.Shader.PropertyToID("_HDREmulationScale");

		private static readonly int k_InverseHDREmulationScaleID = global::UnityEngine.Shader.PropertyToID("_InverseHDREmulationScale");

		private static readonly int k_UseSceneLightingID = global::UnityEngine.Shader.PropertyToID("_UseSceneLighting");

		private static readonly int k_RendererColorID = global::UnityEngine.Shader.PropertyToID("_RendererColor");

		private static readonly int[] k_ShapeLightTextureIDs = new int[4]
		{
			global::UnityEngine.Shader.PropertyToID("_ShapeLightTexture0"),
			global::UnityEngine.Shader.PropertyToID("_ShapeLightTexture1"),
			global::UnityEngine.Shader.PropertyToID("_ShapeLightTexture2"),
			global::UnityEngine.Shader.PropertyToID("_ShapeLightTexture3")
		};

		private static readonly global::UnityEngine.Rendering.ShaderTagId k_CombinedRenderingPassName;

		private static readonly global::UnityEngine.Rendering.ShaderTagId k_NormalsRenderingPassName;

		private static readonly global::UnityEngine.Rendering.ShaderTagId k_LegacyPassName;

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> k_ShaderTags;

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingDrawLights;

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingDrawLightTextures;

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingDrawRenderers;

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingDrawLayerBatch;

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSamplerUnlit;

		private global::UnityEngine.Material m_BlitMaterial;

		private global::UnityEngine.Material m_SamplingMaterial;

		private readonly Renderer2DData m_Renderer2DData;

		private bool m_NeedsDepth;

		private short m_CameraSortingLayerBoundsIndex;

		Renderer2DData IRenderPass2D.rendererData => m_Renderer2DData;

		public Render2DLightingPass(Renderer2DData rendererData, global::UnityEngine.Material blitMaterial, global::UnityEngine.Material samplingMaterial)
		{
			m_Renderer2DData = rendererData;
			m_BlitMaterial = blitMaterial;
			m_SamplingMaterial = samplingMaterial;
			m_CameraSortingLayerBoundsIndex = GetCameraSortingLayerBoundsIndex();
		}

		internal void Setup(bool useDepth)
		{
			m_NeedsDepth = useDepth;
		}

		private void GetTransparencySortingMode(global::UnityEngine.Camera camera, ref global::UnityEngine.Rendering.SortingSettings sortingSettings)
		{
			global::UnityEngine.Rendering.DistanceMetric distanceMetric;
			switch (m_Renderer2DData.transparencySortMode)
			{
			case global::UnityEngine.TransparencySortMode.Default:
				distanceMetric = (camera.orthographic ? global::UnityEngine.Rendering.DistanceMetric.Orthographic : global::UnityEngine.Rendering.DistanceMetric.Perspective);
				break;
			default:
				sortingSettings.distanceMetric = global::UnityEngine.Rendering.DistanceMetric.CustomAxis;
				sortingSettings.customAxis = m_Renderer2DData.transparencySortAxis;
				return;
			case global::UnityEngine.TransparencySortMode.Perspective:
				distanceMetric = global::UnityEngine.Rendering.DistanceMetric.Perspective;
				break;
			case global::UnityEngine.TransparencySortMode.Orthographic:
				distanceMetric = global::UnityEngine.Rendering.DistanceMetric.Orthographic;
				break;
			}
			sortingSettings.distanceMetric = distanceMetric;
		}

		private void CopyCameraSortingLayerRenderTexture(global::UnityEngine.Rendering.ScriptableRenderContext context, RenderingData renderingData, global::UnityEngine.Rendering.RenderBufferStoreAction mainTargetStoreAction)
		{
			RendererLighting.CreateCameraSortingLayerRenderTexture(downsamplingMethod: m_Renderer2DData.cameraSortingLayerDownsamplingMethod, pass: this, renderingData: renderingData, cmd: renderingData.commandBuffer);
			global::UnityEngine.Material material;
			int pass;
			if (m_Renderer2DData.cameraSortingLayerDownsamplingMethod == Downsampling._4xBox)
			{
				material = m_SamplingMaterial;
				pass = 0;
			}
			else
			{
				material = m_BlitMaterial;
				pass = ((colorAttachmentHandle.rt.filterMode == global::UnityEngine.FilterMode.Bilinear) ? 1 : 0) & 1;
			}
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(source: colorAttachmentHandle, destination: m_Renderer2DData.cameraSortingLayerRenderTarget, cmd: renderingData.commandBuffer, loadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, storeAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, material: material, pass: pass);
			global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(colorBuffer: colorAttachmentHandle, depthBuffer: depthAttachmentHandle, cmd: renderingData.commandBuffer, colorLoadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.Load, colorStoreAction: mainTargetStoreAction, depthLoadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.Load, depthStoreAction: mainTargetStoreAction, clearFlag: global::UnityEngine.Rendering.ClearFlag.None, clearColor: default);
			Renderer2DData renderer2DData = m_Renderer2DData;
			global::UnityEngine.Rendering.RenderTargetIdentifier nameID = renderer2DData.cameraSortingLayerRenderTarget.nameID;
			int cameraSortingLayerRenderTargetId = renderer2DData.cameraSortingLayerRenderTargetId;
			if (renderingData.commandBuffer == null)
			{
				throw new global::System.NullReferenceException();
			}
			renderingData.commandBuffer.SetGlobalTexture(cameraSortingLayerRenderTargetId, nameID);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(renderingData.commandBuffer);
			renderingData.commandBuffer.Clear();
		}

		private short GetCameraSortingLayerBoundsIndex()
		{
			global::UnityEngine.SortingLayer[] cachedSortingLayer = Light2DManager.GetCachedSortingLayer();
			int num = cachedSortingLayer.Length;
			if (num >= 1)
			{
				int num2 = 0;
				short num3 = 0;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (cachedSortingLayer[num3].id == m_Renderer2DData.cameraSortingLayerTextureBound)
					{
						break;
					}
					num = cachedSortingLayer.Length;
					if ((short)((ushort)num3 + (ushort)1) < num)
					{
						num2 = (short)((ushort)num3 + (ushort)1);
						num3 = (short)((ushort)num3 + (ushort)1);
						continue;
					}
					return short.MinValue;
				}
				if ((uint)num2 >= (uint)cachedSortingLayer.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return (short)(ushort)(cachedSortingLayer[num3].value & 0xFFFF);
			}
			return short.MinValue;
		}

		private void DetermineWhenToResolve(int startIndex, int batchesDrawn, int batchCount, LayerBatch[] layerBatches, out int resolveDuringBatch, out bool resolveIsAfterCopy)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D> visibleLights = m_Renderer2DData.lightCullResult.visibleLights;
			int num3;
			if (visibleLights.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					Light2D light2D = visibleLights[num];
					if (light2D.volumetricShadowsEnabled && light2D.shadowVolumeIntensity > 0f)
					{
						int num2 = batchesDrawn + startIndex;
						while (true)
						{
							if (num2 + -1 < startIndex)
							{
								num3 = -1;
								break;
							}
							if (layerBatches[num2 + -1].lightStats.totalVolumetricUsage <= 0)
							{
								num2 += -1;
								continue;
							}
							num3 = num2 + -1;
							break;
						}
						break;
					}
					if (num + 1 < visibleLights.Count)
					{
						num++;
						continue;
					}
					num3 = -1;
					break;
				}
			}
			else
			{
				num3 = -1;
			}
			if (m_Renderer2DData.useCameraSortingLayerTexture)
			{
				short cameraSortingLayerBoundsIndex = GetCameraSortingLayerBoundsIndex();
				int num4;
				if (batchesDrawn + startIndex > startIndex)
				{
					num4 = startIndex;
					long num5 = 0L;
					long num6 = (long)(batchesDrawn + startIndex) - (long)startIndex;
					while (true)
					{
						if ((uint)num4 >= (uint)layerBatches.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int startLayerID = layerBatches[(nint)(startIndex + num5)].startLayerID;
						int endLayerValue = layerBatches[(nint)(startIndex + num5)].endLayerValue;
						global::UnityEngine.Rendering.SortingLayerRange layerRange = layerBatches[(nint)(startIndex + num5)].layerRange;
						int totalLights = layerBatches[(nint)(startIndex + num5)].lightStats.totalLights;
						if (cameraSortingLayerBoundsIndex >= layerRange.lowerBound && cameraSortingLayerBoundsIndex <= layerRange.upperBound)
						{
							break;
						}
						if (num6 != 1L)
						{
							num4++;
							num5++;
							num6 += -1L;
							continue;
						}
						num4 = -1;
						break;
					}
				}
				else
				{
					num4 = -1;
				}
				resolveIsAfterCopy = num4 > num3;
				resolveDuringBatch = ((num4 <= num3) ? num3 : num4);
			}
			else
			{
				resolveDuringBatch = num3;
				resolveIsAfterCopy = false;
			}
		}

		private void Render(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData, ref global::UnityEngine.Rendering.FilteringSettings filterSettings, global::UnityEngine.Rendering.DrawingSettings drawSettings)
		{
			DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
			if (activeDebugHandler != null)
			{
				DebugHandler.DrawFunction func = delegate(global::UnityEngine.Rendering.ScriptableRenderContext ctx, ref RenderingData data, ref global::UnityEngine.Rendering.DrawingSettings ds, ref global::UnityEngine.Rendering.FilteringSettings fs, ref global::UnityEngine.Rendering.RenderStateBlock rsb)
				{
					((global::UnityEngine.Rendering.ScriptableRenderContext)ctx).DrawRenderers(data.cullResults, ref ds, ref fs, ref rsb);
				};
				global::UnityEngine.Rendering.DrawingSettings drawingSettings = drawSettings;
				global::UnityEngine.Rendering.RenderStateBlock renderStateBlock = default;
				activeDebugHandler.DrawWithDebugRenderState(context, cmd, ref renderingData, ref drawingSettings, ref filterSettings, ref renderStateBlock, func);
			}
			else
			{
				global::UnityEngine.Rendering.CullingResults cullResults = renderingData.cullResults;
				global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
				global::UnityEngine.Rendering.DrawingSettings drawingSettings2 = drawSettings;
				scriptableRenderContext.DrawRenderers(cullResults, ref drawingSettings2, ref filterSettings);
			}
		}

		private int DrawLayerBatches(LayerBatch[] layerBatches, int batchCount, int startIndex, global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData, ref global::UnityEngine.Rendering.FilteringSettings filterSettings, ref global::UnityEngine.Rendering.DrawingSettings normalsDrawSettings, ref global::UnityEngine.Rendering.DrawingSettings drawSettings, ref global::UnityEngine.RenderTextureDescriptor desc)
		{
			global::UnityEngine.Rendering.ScriptableRenderContext context2 = context;
			DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
			int num = ((activeDebugHandler == null || activeDebugHandler.IsLightingActive) ? 1 : 0);
			global::UnityEngine.Rendering.ProfilingSampler profilingDrawLights = m_ProfilingDrawLights;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd, profilingDrawLights);
			int num5;
			if (batchCount > startIndex)
			{
				long num2 = startIndex;
				int num3 = 0;
				int num4 = 0;
				try
				{
					while (true)
					{
						int num9;
						global::UnityEngine.Rendering.ProfilingScope profilingScope2;
						global::System.Exception ex2;
						if (layerBatches != null)
						{
							num5 = num4;
							uint blendStylesUsed = layerBatches[(nint)num2].lightStats.blendStylesUsed;
							if (blendStylesUsed != 0)
							{
								ulong num6 = blendStylesUsed;
								bool flag = (blendStylesUsed & 1) != 0;
								bool flag2 = ((blendStylesUsed >> 1) & 1) != 0;
								bool flag3 = ((blendStylesUsed >> 2) & 1) != 0;
								bool flag4 = ((blendStylesUsed >> 3) & 1) != 0;
								bool flag5 = ((blendStylesUsed >> 4) & 1) != 0;
								bool flag6 = ((blendStylesUsed >> 5) & 1) != 0;
								bool flag7 = ((blendStylesUsed >> 6) & 1) != 0;
								bool flag8 = ((blendStylesUsed >> 7) & 1) != 0;
								bool flag9 = ((blendStylesUsed >> 8) & 1) != 0;
								bool flag10 = ((blendStylesUsed >> 9) & 1) != 0;
								bool flag11 = ((blendStylesUsed >> 10) & 1) != 0;
								bool flag12 = ((blendStylesUsed >> 11) & 1) != 0;
								bool flag13 = ((blendStylesUsed >> 12) & 1) != 0;
								bool flag14 = ((blendStylesUsed >> 13) & 1) != 0;
								bool flag15 = ((blendStylesUsed >> 14) & 1) != 0;
								bool flag16 = ((blendStylesUsed >> 15) & 1) != 0;
								bool flag17 = ((blendStylesUsed >> 16) & 1) != 0;
								bool flag18 = ((blendStylesUsed >> 17) & 1) != 0;
								bool flag19 = ((blendStylesUsed >> 18) & 1) != 0;
								bool flag20 = ((blendStylesUsed >> 19) & 1) != 0;
								bool flag21 = ((blendStylesUsed >> 20) & 1) != 0;
								bool flag22 = ((blendStylesUsed >> 21) & 1) != 0;
								bool flag23 = ((blendStylesUsed >> 22) & 1) != 0;
								bool flag24 = ((blendStylesUsed >> 23) & 1) != 0;
								bool flag25 = ((blendStylesUsed >> 24) & 1) != 0;
								bool flag26 = ((blendStylesUsed >> 25) & 1) != 0;
								bool flag27 = ((blendStylesUsed >> 26) & 1) != 0;
								bool flag28 = ((blendStylesUsed >> 27) & 1) != 0;
								bool flag29 = ((blendStylesUsed >> 28) & 1) != 0;
								bool flag30 = ((blendStylesUsed >> 29) & 1) != 0;
								bool flag31 = ((blendStylesUsed >> 30) & 1) != 0;
								bool flag32 = blendStylesUsed >> 31 != 0;
								bool flag33 = flag31;
								bool flag34 = flag30;
								bool flag35 = flag29;
								bool flag36 = flag28;
								bool flag37 = flag27;
								bool flag38 = flag26;
								bool flag39 = flag25;
								bool flag40 = flag24;
								bool flag41 = flag23;
								bool flag42 = flag22;
								bool flag43 = flag21;
								bool flag44 = flag20;
								bool flag45 = flag19;
								bool flag46 = flag18;
								bool flag47 = flag17;
								bool flag48 = flag16;
								bool flag49 = flag15;
								bool flag50 = flag14;
								bool flag51 = flag13;
								bool flag52 = flag12;
								bool flag53 = flag11;
								bool flag54 = flag10;
								bool flag55 = flag9;
								bool flag56 = flag8;
								bool flag57 = flag7;
								bool flag58 = flag6;
								bool flag59 = flag5;
								bool flag60 = flag4;
								bool flag61 = flag3;
								bool flag62 = flag2;
								int num7 = 0;
								bool flag63 = flag;
								long num8 = (long)num6;
								while ((int)(((ulong)num8 >> 1) & 0x7FFFFFFFL) != 0)
								{
									num8 = (long)(((ulong)num8 >> 1) & 0x7FFFFFFFL);
									num7 = (flag63 ? 1 : 0) + num7;
									flag63 = flag62;
									flag62 = flag61;
									flag61 = flag60;
									flag60 = flag59;
									flag59 = flag58;
									flag58 = flag57;
									flag57 = flag56;
									flag56 = flag55;
									flag55 = flag54;
									flag54 = flag53;
									flag53 = flag52;
									flag52 = flag51;
									flag51 = flag50;
									flag50 = flag49;
									flag49 = flag48;
									flag48 = flag47;
									flag47 = flag46;
									flag46 = flag45;
									flag45 = flag44;
									flag44 = flag43;
									flag43 = flag42;
									flag42 = flag41;
									flag41 = flag40;
									flag40 = flag39;
									flag39 = flag38;
									flag38 = flag37;
									flag37 = flag36;
									flag36 = flag35;
									flag35 = flag34;
									flag34 = flag33;
									flag33 = flag32;
									flag32 = false;
								}
								num9 = (flag63 ? 1 : 0) + num7;
							}
							else
							{
								num9 = 0;
							}
							if ((uint)(num9 + num3) > LayerUtility.maxTextureCount)
							{
								break;
							}
							if (layerBatches[(nint)num2].lightStats.totalNormalMapUsage >= 1)
							{
								global::UnityEngine.Rendering.SortingLayerRange layerRange = layerBatches[(nint)num2].layerRange;
								num5 = num4 + 1;
								filterSettings.sortingLayerRange = layerRange;
								global::UnityEngine.Rendering.RenderTargetIdentifier depthTarget;
								if (m_NeedsDepth)
								{
									global::UnityEngine.Rendering.RTHandle rTHandle = depthAttachmentHandle;
									num5 = num4 + 1;
									depthTarget = rTHandle.nameID;
								}
								else
								{
									num5 = num4 + 1;
									depthTarget = global::UnityEngine.Rendering.BuiltinRenderTextureType.None;
								}
								RenderingData renderingData2 = renderingData;
								global::UnityEngine.Rendering.DrawingSettings drawSettings2 = normalsDrawSettings;
								global::UnityEngine.Rendering.FilteringSettings filterSettings2 = filterSettings;
								num5 = num4 + 1;
								this.RenderNormals(context, renderingData2, drawSettings2, filterSettings2, depthTarget, default);
							}
							global::UnityEngine.Rendering.ProfilingSampler profilingDrawLightTextures = m_ProfilingDrawLightTextures;
							profilingScope2 = default;
							num5 = num4 + 1;
							profilingScope2 = new global::UnityEngine.Rendering.ProfilingScope(cmd, profilingDrawLightTextures);
							RenderingData renderingData3 = renderingData;
							int startLayerID = layerBatches[(nint)num2].startLayerID;
							try
							{
								this.RenderLights(renderingData3, cmd, startLayerID, ref layerBatches[(nint)num2], ref desc);
							}
							catch (global::System.Exception ex)
							{
								ex2 = ex;
								goto IL_0a3c;
							}
							ex2 = null;
						}
						else
						{
							num5 = 0;
							throw new global::System.NullReferenceException();
						}
						IL_0a3c:
						num5 = num4 + 1;
						profilingScope2.Dispose();
						if (ex2 != null)
						{
							num5 = num4 + 1;
							throw ex2;
						}
						if (num4 + 1 != batchCount - startIndex)
						{
							num2++;
							num3 = num9 + num3;
							num4++;
							continue;
						}
						num4 = batchCount - startIndex;
						break;
					}
					num5 = num4;
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
			else
			{
				int num4 = 0;
				profilingScope.Dispose();
				num5 = num4;
			}
			int msaaSamples = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).msaaSamples;
			int num10;
			bool flag64;
			bool flag65;
			if (msaaSamples < 2)
			{
				num10 = -1;
				flag64 = false;
				flag65 = false;
			}
			else if (num5 + startIndex < batchCount)
			{
				num10 = -1;
				flag64 = false;
				flag65 = false;
			}
			else
			{
				DetermineWhenToResolve(startIndex, num5, batchCount, layerBatches, out var resolveDuringBatch, out var resolveIsAfterCopy);
				num10 = resolveDuringBatch;
				flag64 = resolveIsAfterCopy;
				flag65 = resolveIsAfterCopy;
			}
			int num11 = m_Renderer2DData.lightBlendStyles.Length;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, m_ProfilingDrawRenderers))
			{
				global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(colorBuffer: colorAttachmentHandle, depthBuffer: depthAttachmentHandle, cmd: cmd, colorLoadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.Load, colorStoreAction: (msaaSamples > 1) ? ((num10 < startIndex) ? global::UnityEngine.Rendering.RenderBufferStoreAction.Resolve : global::UnityEngine.Rendering.RenderBufferStoreAction.StoreAndResolve) : global::UnityEngine.Rendering.RenderBufferStoreAction.Store, depthLoadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.Load, depthStoreAction: (msaaSamples > 1) ? ((num10 < startIndex) ? global::UnityEngine.Rendering.RenderBufferStoreAction.Resolve : global::UnityEngine.Rendering.RenderBufferStoreAction.StoreAndResolve) : global::UnityEngine.Rendering.RenderBufferStoreAction.Store, clearFlag: global::UnityEngine.Rendering.ClearFlag.None, clearColor: default);
				if (num5 + startIndex > startIndex)
				{
					int num12 = startIndex;
					long num13 = startIndex;
					while (true)
					{
						global::UnityEngine.Rendering.ProfilingSampler profilingDrawLayerBatch = m_ProfilingDrawLayerBatch;
						global::UnityEngine.Rendering.ProfilingScope profilingScope3 = default;
						using (new global::UnityEngine.Rendering.ProfilingScope(cmd, profilingDrawLayerBatch))
						{
							if ((uint)num12 >= (uint)layerBatches.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int startLayerID2 = layerBatches[(nint)num13].startLayerID;
							int endLayerValue = layerBatches[(nint)num13].endLayerValue;
							global::UnityEngine.Rendering.SortingLayerRange layerRange2 = layerBatches[(nint)num13].layerRange;
							int totalLights = layerBatches[(nint)num13].lightStats.totalLights;
							LayerBatch layerBatch = layerBatches[(nint)num13];
							if (totalLights > 0)
							{
								if (num11 >= 1)
								{
									int num14 = 0;
									long num15 = 0L;
									LayerBatch layerBatch2;
									while (true)
									{
										if (((int)layerBatch.lightStats.blendStylesUsed & (1 << num14)) == 0)
										{
											layerBatch2 = layerBatch;
										}
										else
										{
											global::UnityEngine.RenderTextureDescriptor desc2 = desc;
											layerBatch2 = layerBatch;
											cmd.SetGlobalTexture(value: layerBatch2.GetRTId(cmd, desc2, num14), nameID: k_ShapeLightTextureIDs[(nint)num15]);
										}
										RendererLighting.EnableBlendStyle(cmd, num14, ((int)layerBatch.lightStats.blendStylesUsed & (1 << num14)) != 0);
										if ((uint)num11 == num15 + 1L)
										{
											break;
										}
										layerBatch = layerBatch2;
										num14++;
										num15++;
									}
									layerBatch = layerBatch2;
								}
							}
							else
							{
								long num16 = 0L;
								int num17 = 0;
								while (num16 < k_ShapeLightTextureIDs.Length)
								{
									cmd.SetGlobalTexture(k_ShapeLightTextureIDs[(nint)num16], global::UnityEngine.Texture2D.blackTexture);
									RendererLighting.EnableBlendStyle(cmd, num17, num16 == 0L);
									num16++;
									num17++;
								}
							}
							context2.ExecuteCommandBuffer(cmd);
							cmd.Clear();
							short cameraSortingLayerBoundsIndex = GetCameraSortingLayerBoundsIndex();
							int mainTargetStoreAction = ((msaaSamples > 1) ? ((num10 == num12 && flag64) ? 1 : 2) : 0);
							global::UnityEngine.Rendering.SortingLayerRange layerRange3 = layerBatch.layerRange;
							if (cameraSortingLayerBoundsIndex >= layerRange3.lowerBound && cameraSortingLayerBoundsIndex < layerRange3.upperBound && m_Renderer2DData.useCameraSortingLayerTexture)
							{
								short lowerBound = layerRange3.lowerBound;
								global::UnityEngine.Rendering.SortingLayerRange sortingLayerRange = default;
								filterSettings.sortingLayerRange = new global::UnityEngine.Rendering.SortingLayerRange(lowerBound, cameraSortingLayerBoundsIndex);
								Render(context2, cmd, ref renderingData, ref filterSettings, drawSettings);
								CopyCameraSortingLayerRenderTexture(context2, renderingData, (global::UnityEngine.Rendering.RenderBufferStoreAction)mainTargetStoreAction);
								short upperBound = layerRange3.upperBound;
								global::UnityEngine.Rendering.SortingLayerRange sortingLayerRange2 = default;
								filterSettings.sortingLayerRange = new global::UnityEngine.Rendering.SortingLayerRange((short)((ushort)cameraSortingLayerBoundsIndex + (ushort)1), upperBound);
								Render(context2, cmd, ref renderingData, ref filterSettings, drawSettings);
							}
							else
							{
								short lowerBound2 = layerRange3.lowerBound;
								short upperBound2 = layerRange3.upperBound;
								global::UnityEngine.Rendering.SortingLayerRange sortingLayerRange3 = default;
								filterSettings.sortingLayerRange = new global::UnityEngine.Rendering.SortingLayerRange(lowerBound2, upperBound2);
								Render(context2, cmd, ref renderingData, ref filterSettings, drawSettings);
								if ((ushort)cameraSortingLayerBoundsIndex == (ushort)layerRange3.upperBound && m_Renderer2DData.useCameraSortingLayerTexture)
								{
									CopyCameraSortingLayerRenderTexture(context2, renderingData, (global::UnityEngine.Rendering.RenderBufferStoreAction)mainTargetStoreAction);
								}
							}
							if (num != 0 && layerBatch.lightStats.totalVolumetricUsage >= 1)
							{
								cmd.BeginSample("Render 2D Light Volumes");
								RendererLighting.RenderLightVolumes(finalStoreAction: (msaaSamples > 1) ? ((!flag65 && num10 == num12) ? global::UnityEngine.Rendering.RenderBufferStoreAction.Resolve : global::UnityEngine.Rendering.RenderBufferStoreAction.StoreAndResolve) : global::UnityEngine.Rendering.RenderBufferStoreAction.Store, renderingData: renderingData, renderTexture: colorAttachmentHandle.nameID, depthTexture: depthAttachmentHandle.nameID, lights: m_Renderer2DData.lightCullResult.visibleLights, pass: this, cmd: cmd, layerToRender: layerBatch.startLayerID, endLayerValue: layerBatch.endLayerValue, intermediateStoreAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, requiresRTInit: false);
								cmd.EndSample("Render 2D Light Volumes");
							}
						}
						if (num13 + 1L == num5 + startIndex)
						{
							break;
						}
						num12++;
						num13++;
					}
				}
			}
			if (num5 + startIndex > startIndex)
			{
				int num18 = startIndex;
				long num19 = 0L;
				long num20 = (long)(num5 + startIndex) - (long)startIndex;
				while (true)
				{
					if ((uint)num18 >= (uint)layerBatches.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					layerBatches[(nint)(startIndex + num19)].ReleaseRT(cmd);
					if (num20 == 1L)
					{
						break;
					}
					num18++;
					num19++;
					num20 += -1L;
				}
			}
			return num5;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			global::UnityEngine.Rendering.RenderQueueRange all = global::UnityEngine.Rendering.RenderQueueRange.all;
			global::UnityEngine.Rendering.FilteringSettings filterSettings = new global::UnityEngine.Rendering.FilteringSettings
			{
				renderQueueRange = all,
				layerMask = -1,
				renderingLayerMask = uint.MaxValue,
				sortingLayerRange = global::UnityEngine.Rendering.SortingLayerRange.all
			};
			uint lightRenderTextureMemoryBudget = m_Renderer2DData.lightRenderTextureMemoryBudget;
			Renderer2DData renderer2DData = m_Renderer2DData;
			LayerUtility.InitializeBudget(lightRenderTextureMemoryBudget);
			ShadowRendering.InitializeBudget(renderer2DData.shadowRenderTextureMemoryBudget);
			bool flag = m_Renderer2DData.lightCullResult.IsSceneLit();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList = k_ShaderTags;
			if (flag)
			{
				global::UnityEngine.Rendering.DrawingSettings drawSettings = CreateDrawingSettings(shaderTagIdList, ref renderingData, global::UnityEngine.Rendering.SortingCriteria.CommonTransparent);
				global::UnityEngine.Rendering.DrawingSettings normalsDrawSettings = CreateDrawingSettings(k_NormalsRenderingPassName, ref renderingData, global::UnityEngine.Rendering.SortingCriteria.CommonTransparent);
				global::UnityEngine.Rendering.SortingSettings sortingSettings = drawSettings.sortingSettings;
				GetTransparencySortingMode(camera, ref sortingSettings);
				drawSettings.sortingSettings = sortingSettings;
				normalsDrawSettings.sortingSettings = sortingSettings;
				Renderer2DData renderer2DData2 = m_Renderer2DData;
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
				commandBuffer.SetGlobalFloat(value: renderer2DData2.hdrEmulationScale, nameID: k_HDREmulationScaleID);
				commandBuffer.SetGlobalFloat(k_InverseHDREmulationScaleID, 1f / m_Renderer2DData.hdrEmulationScale);
				commandBuffer.SetGlobalFloat(k_UseSceneLightingID, 1f);
				commandBuffer.SetGlobalColor(k_RendererColorID, new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				});
				this.SetShapeLightShaderGlobals(commandBuffer);
				global::UnityEngine.RenderTextureDescriptor desc = this.GetBlendStyleRenderTextureDesc(renderingData);
				LayerBatch[] layerBatches = LayerUtility.CalculateBatches(m_Renderer2DData.lightCullResult, out var batchCount);
				if (batchCount >= 1)
				{
					int num = 0;
					while (true)
					{
						int num2 = DrawLayerBatches(layerBatches, batchCount, num, commandBuffer, context, ref renderingData, ref filterSettings, ref normalsDrawSettings, ref drawSettings, ref desc);
						if (num2 + num >= batchCount)
						{
							break;
						}
						num = num2 + num;
					}
				}
				this.DisableAllKeywords(commandBuffer);
				this.ReleaseRenderTextures(commandBuffer);
				((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
			}
			else
			{
				global::UnityEngine.Rendering.DrawingSettings drawSettings2 = CreateDrawingSettings(shaderTagIdList, ref renderingData, global::UnityEngine.Rendering.SortingCriteria.CommonTransparent);
				int msaaSamples = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).msaaSamples;
				global::UnityEngine.Rendering.SortingSettings sortingSettings2 = drawSettings2.sortingSettings;
				GetTransparencySortingMode(camera, ref sortingSettings2);
				drawSettings2.sortingSettings = sortingSettings2;
				global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = renderingData.commandBuffer;
				global::UnityEngine.Rendering.ProfilingSampler profilingSamplerUnlit = m_ProfilingSamplerUnlit;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer2, profilingSamplerUnlit))
				{
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(commandBuffer2, colorAttachmentHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.Load, (global::UnityEngine.Rendering.RenderBufferStoreAction)(((msaaSamples > 1) ? 1 : 0) & 1), depthAttachmentHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.Load, (global::UnityEngine.Rendering.RenderBufferStoreAction)(((msaaSamples > 1) ? 1 : 0) & 1), global::UnityEngine.Rendering.ClearFlag.None, default);
					commandBuffer2.SetGlobalFloat(k_UseSceneLightingID, 1f);
					commandBuffer2.SetGlobalColor(k_RendererColorID, new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					});
					long num3 = 0L;
					int num4 = 0;
					while (num3 < k_ShapeLightTextureIDs.Length)
					{
						if (num3 == 0L)
						{
							commandBuffer2.SetGlobalTexture(k_ShapeLightTextureIDs[0], global::UnityEngine.Texture2D.blackTexture);
						}
						RendererLighting.EnableBlendStyle(commandBuffer2, num4, num3 == 0L);
						num3++;
						num4++;
					}
				}
				this.DisableAllKeywords(commandBuffer2);
				global::UnityEngine.Rendering.ScriptableRenderContext context2 = context;
				context2.ExecuteCommandBuffer(commandBuffer2);
				commandBuffer2.Clear();
				if (m_Renderer2DData.useCameraSortingLayerTexture)
				{
					short cameraSortingLayerBoundsIndex = m_CameraSortingLayerBoundsIndex;
					global::UnityEngine.Rendering.SortingLayerRange sortingLayerRange = default;
					filterSettings.sortingLayerRange = new global::UnityEngine.Rendering.SortingLayerRange(short.MinValue, cameraSortingLayerBoundsIndex);
					Render(context2, commandBuffer2, ref renderingData, ref filterSettings, drawSettings2);
					CopyCameraSortingLayerRenderTexture(context2, renderingData, (global::UnityEngine.Rendering.RenderBufferStoreAction)(((msaaSamples > 1) ? 1 : 0) & 1));
					short cameraSortingLayerBoundsIndex2 = m_CameraSortingLayerBoundsIndex;
					global::UnityEngine.Rendering.SortingLayerRange sortingLayerRange2 = default;
					filterSettings.sortingLayerRange = new global::UnityEngine.Rendering.SortingLayerRange((short)((ushort)cameraSortingLayerBoundsIndex2 + (ushort)1), short.MaxValue);
					Render(context2, commandBuffer2, ref renderingData, ref filterSettings, drawSettings2);
				}
				else
				{
					Render(context2, commandBuffer2, ref renderingData, ref filterSettings, drawSettings2);
				}
			}
			filterSettings.sortingLayerRange = global::UnityEngine.Rendering.SortingLayerRange.all;
		}

		static Render2DLightingPass()
		{
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			k_CombinedRenderingPassName = new global::UnityEngine.Rendering.ShaderTagId("Universal2D");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId2 = default;
			k_NormalsRenderingPassName = new global::UnityEngine.Rendering.ShaderTagId("NormalsRendering");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId3 = default;
			k_LegacyPassName = new global::UnityEngine.Rendering.ShaderTagId("SRPDefaultUnlit");
			k_ShaderTags = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> { k_LegacyPassName, k_CombinedRenderingPassName };
			m_ProfilingDrawLights = new global::UnityEngine.Rendering.ProfilingSampler("Draw 2D Lights");
			m_ProfilingDrawLightTextures = new global::UnityEngine.Rendering.ProfilingSampler("Draw 2D Lights Textures");
			m_ProfilingDrawRenderers = new global::UnityEngine.Rendering.ProfilingSampler("Draw All Renderers");
			m_ProfilingDrawLayerBatch = new global::UnityEngine.Rendering.ProfilingSampler("Draw Layer Batch");
			m_ProfilingSamplerUnlit = new global::UnityEngine.Rendering.ProfilingSampler("Render Unlit");
		}
	}
}
