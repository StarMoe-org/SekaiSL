using System;
using Unity.Collections;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	internal class GBufferPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] gbuffer;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth;

			internal global::UnityEngine.Rendering.Universal.RenderingData renderingData;

			internal DeferredLights deferredLights;

			internal global::UnityEngine.Rendering.FilteringSettings filteringSettings;

			internal global::UnityEngine.Rendering.DrawingSettings drawingSettings;
		}

		private static readonly int s_CameraNormalsTextureID = global::UnityEngine.Shader.PropertyToID("_CameraNormalsTexture");

		private static global::UnityEngine.Rendering.ShaderTagId s_ShaderTagLit;

		private static global::UnityEngine.Rendering.ShaderTagId s_ShaderTagSimpleLit;

		private static global::UnityEngine.Rendering.ShaderTagId s_ShaderTagUnlit;

		private static global::UnityEngine.Rendering.ShaderTagId s_ShaderTagComplexLit;

		private static global::UnityEngine.Rendering.ShaderTagId s_ShaderTagUniversalGBuffer;

		private static global::UnityEngine.Rendering.ShaderTagId s_ShaderTagUniversalMaterialType;

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Render GBuffer");

		private DeferredLights m_DeferredLights;

		private static global::UnityEngine.Rendering.ShaderTagId[] s_ShaderTagValues;

		private static global::UnityEngine.Rendering.RenderStateBlock[] s_RenderStateBlocks;

		private global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private global::UnityEngine.Rendering.RenderStateBlock m_RenderStateBlock;

		private PassData m_PassData;

		public GBufferPass(global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Rendering.RenderQueueRange renderQueueRange, global::UnityEngine.LayerMask layerMask, global::UnityEngine.Rendering.StencilState stencilState, int stencilReference, DeferredLights deferredLights)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("GBufferPass");
			renderPassEvent = evt;
			m_PassData = new PassData();
			m_DeferredLights = deferredLights;
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			int layerMask2 = layerMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			m_FilteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, layerMask2);
			global::UnityEngine.Rendering.RenderStateBlock renderStateBlock = default;
			m_RenderStateBlock = new global::UnityEngine.Rendering.RenderStateBlock(global::UnityEngine.Rendering.RenderStateMask.Nothing);
			m_RenderStateBlock.stencilState = stencilState;
			m_RenderStateBlock.stencilReference = stencilReference;
			m_RenderStateBlock.mask = global::UnityEngine.Rendering.RenderStateMask.Stencil;
			if (s_ShaderTagValues == null)
			{
				s_ShaderTagValues = new global::UnityEngine.Rendering.ShaderTagId[5];
				s_ShaderTagValues[0] = s_ShaderTagLit;
				s_ShaderTagValues[1] = s_ShaderTagSimpleLit;
				s_ShaderTagValues[2] = s_ShaderTagUnlit;
				s_ShaderTagValues[3] = s_ShaderTagComplexLit;
				s_ShaderTagValues[4] = default;
			}
			if (s_RenderStateBlocks == null)
			{
				s_RenderStateBlocks = new global::UnityEngine.Rendering.RenderStateBlock[5];
				s_RenderStateBlocks[0] = DeferredLights.OverwriteStencil(m_RenderStateBlock, 96, 32);
				s_RenderStateBlocks[1] = DeferredLights.OverwriteStencil(m_RenderStateBlock, 96, 64);
				s_RenderStateBlocks[2] = DeferredLights.OverwriteStencil(m_RenderStateBlock, 96, 0);
				s_RenderStateBlocks[3] = DeferredLights.OverwriteStencil(m_RenderStateBlock, 96, 0);
				global::UnityEngine.Rendering.RenderStateBlock[] array = s_RenderStateBlocks;
				array[4] = array[0];
			}
		}

		public void Dispose()
		{
			m_DeferredLights.ReleaseGbufferResources();
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			DeferredLights deferredLights = m_DeferredLights;
			if (cmd != null)
			{
				bool useRenderPass = deferredLights.UseRenderPass;
				global::UnityEngine.Rendering.RTHandle[] gbufferAttachments = deferredLights.GbufferAttachments;
				bool flag;
				if (useRenderPass)
				{
					global::UnityEngine.Rendering.RTHandle depthCopyTexture = deferredLights.DepthCopyTexture;
					if (depthCopyTexture == null)
					{
						flag = true;
					}
					else if (!(depthCopyTexture.rt != null))
					{
						flag = true;
					}
					else
					{
						DeferredLights deferredLights2 = m_DeferredLights;
						global::UnityEngine.Rendering.RTHandle[] gbufferAttachments2 = deferredLights2.GbufferAttachments;
						int gbufferDepthIndex = deferredLights2.GbufferDepthIndex;
						DeferredLights deferredLights3 = m_DeferredLights;
						if (gbufferAttachments2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::UnityEngine.Rendering.RTHandle depthCopyTexture2 = deferredLights3.DepthCopyTexture;
						if (depthCopyTexture2 != null)
						{
							object obj = depthCopyTexture2;
							if (((!gbufferAttachments2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							gbufferAttachments2[gbufferDepthIndex] = depthCopyTexture2;
							flag = false;
						}
						else
						{
							gbufferAttachments2[gbufferDepthIndex] = depthCopyTexture2;
							flag = false;
						}
					}
				}
				else
				{
					flag = true;
				}
				deferredLights = m_DeferredLights;
				if (gbufferAttachments.Length >= 1)
				{
					bool flag2 = deferredLights == null;
					int num = 0;
					long num2 = 0L;
					bool flag3 = flag2;
					while (true)
					{
						if (flag3)
						{
							throw new global::System.NullReferenceException();
						}
						if (num2 != (uint)deferredLights.GBufferLightingIndex)
						{
							int gBufferNormalSmoothnessIndex = m_DeferredLights.GBufferNormalSmoothnessIndex;
							DeferredLights deferredLights4 = m_DeferredLights;
							if ((num2 != (uint)gBufferNormalSmoothnessIndex || !deferredLights4.HasNormalPrepass) && (num2 != (uint)deferredLights4.GbufferDepthIndex || flag))
							{
								DeferredLights deferredLights5 = m_DeferredLights;
								if (!deferredLights5.UseRenderPass || num2 == (uint)deferredLights5.GBufferRenderingLayers || num2 == (uint)m_DeferredLights.GbufferDepthIndex || m_DeferredLights.HasDepthPrepass)
								{
									m_DeferredLights.ReAllocateGBufferIfNeeded(cameraTextureDescriptor, num);
									global::UnityEngine.Rendering.RTHandle rTHandle = m_DeferredLights.GbufferAttachments[(nint)num2];
									cmd.SetGlobalTexture(value: rTHandle.nameID, name: rTHandle.name);
								}
							}
						}
						deferredLights = m_DeferredLights;
						if (num2 + 1L >= gbufferAttachments.Length)
						{
							break;
						}
						bool flag4 = deferredLights == null;
						long num3 = num2 + 1L;
						num++;
						num2 = num3;
						flag3 = flag4;
					}
					if (deferredLights == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				else if (deferredLights == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			if (deferredLights.UseRenderPass)
			{
				deferredLights.UpdateDeferredInputAttachments();
				deferredLights = m_DeferredLights;
			}
			ConfigureTarget(deferredLights.GbufferAttachments, deferredLights.DepthAttachment, deferredLights.GbufferFormats);
			ConfigureClear(global::UnityEngine.Rendering.ClearFlag.None, new global::UnityEngine.Color
			{
				a = 1f
			});
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			PassData passData = m_PassData;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = m_FilteringSettings;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			passData.filteringSettings = filteringSettings;
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				m_PassData.deferredLights = m_DeferredLights;
				m_PassData.drawingSettings = CreateDrawingSettings(s_ShaderTagUniversalGBuffer, ref renderingData, renderingData.cameraData.defaultOpaqueSortFlags);
				ExecutePass(context, m_PassData, ref renderingData);
				if (!m_DeferredLights.UseRenderPass)
				{
					global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = renderingData.commandBuffer;
					DeferredLights deferredLights = m_DeferredLights;
					commandBuffer2.SetGlobalTexture(s_CameraNormalsTextureID, deferredLights.GbufferAttachments[deferredLights.GBufferNormalSmoothnessIndex]);
				}
			}
		}

		private static void ExecutePass(global::UnityEngine.Rendering.ScriptableRenderContext context, PassData data, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, bool useRenderGraph = false)
		{
			bool flag;
			if (data.deferredLights.UseRenderingLayers)
			{
				if (data.deferredLights.HasRenderingLayerPrepass)
				{
					flag = true;
				}
				else
				{
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(renderingData.commandBuffer, "_WRITE_RENDERING_LAYERS", state: true);
					flag = false;
				}
			}
			else
			{
				flag = true;
			}
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
			renderingData.commandBuffer.Clear();
			DeferredLights deferredLights = data.deferredLights;
			if (deferredLights.IsOverlay)
			{
				deferredLights.ClearStencilPartial(renderingData.commandBuffer);
				scriptableRenderContext.ExecuteCommandBuffer(renderingData.commandBuffer);
				renderingData.commandBuffer.Clear();
			}
			global::UnityEngine.Rendering.ShaderTagId[] array = s_ShaderTagValues;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.ShaderTagId> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.ShaderTagId>(array, global::Unity.Collections.Allocator.Temp);
			global::UnityEngine.Rendering.RenderStateBlock[] array2 = s_RenderStateBlocks;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.RenderStateBlock> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.RenderStateBlock>(array2, global::Unity.Collections.Allocator.Temp);
			scriptableRenderContext.DrawRenderers(renderingData.cullResults, tagName: s_ShaderTagUniversalMaterialType, drawingSettings: ref data.drawingSettings, filteringSettings: ref data.filteringSettings, isPassTagName: false, tagValues: nativeArray, stateBlocks: nativeArray2);
			nativeArray.Dispose();
			nativeArray2.Dispose();
			if (data.deferredLights.UseRenderPass)
			{
				if (flag)
				{
					return;
				}
			}
			else
			{
				global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = renderingData.commandBuffer;
				DeferredLights deferredLights2 = data.deferredLights;
				commandBuffer2.SetGlobalTexture(s_CameraNormalsTextureID, deferredLights2.GbufferAttachments[deferredLights2.GBufferNormalSmoothnessIndex]);
				if (flag)
				{
					return;
				}
			}
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(renderingData.commandBuffer, "_WRITE_RENDERING_LAYERS", state: false);
			scriptableRenderContext.ExecuteCommandBuffer(renderingData.commandBuffer);
			renderingData.commandBuffer.Clear();
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraColor, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepth, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, ref global::UnityEngine.Rendering.Universal.UniversalRenderer.RenderGraphFrameResources frameResources)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = default;
			PassData passData;
			using (global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder3 = renderGraph.AddRenderPass<PassData>("GBuffer Pass", out passData, m_ProfilingSampler))
			{
				DeferredLights deferredLights = m_DeferredLights;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] gbuffer = (frameResources.gbuffer = deferredLights.GbufferTextureHandles);
				passData.gbuffer = gbuffer;
				DeferredLights deferredLights2 = m_DeferredLights;
				long num = 0L;
				int num2 = 0;
				while (num < deferredLights2.GBufferSliceCount)
				{
					global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
					cameraTargetDescriptor.depthBufferBits = 0;
					if (num == (uint)m_DeferredLights.GBufferLightingIndex)
					{
						frameResources.gbuffer[(nint)num] = cameraColor;
					}
					else
					{
						global::UnityEngine.Experimental.Rendering.GraphicsFormat gBufferFormat = m_DeferredLights.GetGBufferFormat(num2);
						global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
						renderTextureDescriptor.stencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
						global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor;
						desc.graphicsFormat = gBufferFormat;
						frameResources.gbuffer[(nint)num] = global::UnityEngine.Rendering.Universal.UniversalRenderer.CreateRenderGraphTexture(name: DeferredLights.k_GBufferNames[(nint)num], renderGraph: renderGraph, desc: desc, clear: true);
					}
					if (passData == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] gbuffer2 = frameResources.gbuffer;
					if ((uint)num >= (uint)gbuffer2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					passData.gbuffer[(nint)num] = renderGraphBuilder3.UseColorBuffer(in gbuffer2[(nint)num], num2);
					deferredLights2 = m_DeferredLights;
					num++;
					num2++;
				}
				DeferredLights deferredLights3 = m_DeferredLights;
				passData.deferredLights = deferredLights3;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth = renderGraphBuilder3.UseDepthBuffer((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)cameraDepth, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Write);
				passData.depth = depth;
				global::UnityEngine.Rendering.Universal.RenderingData renderingData2 = renderingData;
				passData.renderingData = renderingData2;
				renderGraphBuilder3.AllowPassCulling(value: false);
				global::UnityEngine.Rendering.FilteringSettings filteringSettings = m_FilteringSettings;
				passData.filteringSettings = filteringSettings;
				global::UnityEngine.Rendering.DrawingSettings drawingSettings = CreateDrawingSettings(sortingCriteria: renderingData.cameraData.defaultOpaqueSortFlags, shaderTagId: s_ShaderTagUniversalGBuffer, renderingData: ref passData.renderingData);
				passData.drawingSettings = drawingSettings;
				renderGraphBuilder3.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					if (data == null)
					{
						throw new global::System.NullReferenceException();
					}
					ExecutePass(context.renderContext, data, ref data.renderingData);
				});
			}
			PassData passData2;
			using global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder4 = renderGraph.AddRenderPass<PassData>("Set GBuffer Globals", out passData2, m_ProfilingSampler);
			DeferredLights deferredLights4 = m_DeferredLights;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] gbuffer3 = (frameResources.gbuffer = deferredLights4.GbufferTextureHandles);
			passData2.gbuffer = gbuffer3;
			DeferredLights deferredLights5 = m_DeferredLights;
			long num3 = 0L;
			int num4 = 0;
			while (num3 < deferredLights5.GBufferSliceCount)
			{
				if (passData2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] gbuffer4 = frameResources.gbuffer;
				if ((uint)num3 >= (uint)gbuffer4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				passData2.gbuffer[(nint)num3] = renderGraphBuilder4.UseColorBuffer(in gbuffer4[(nint)num3], num4);
				deferredLights5 = m_DeferredLights;
				num3++;
				num4++;
			}
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth2 = renderGraphBuilder4.UseDepthBuffer((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)cameraDepth, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Read);
			passData2.depth = depth2;
			global::UnityEngine.Rendering.Universal.RenderingData renderingData3 = renderingData;
			passData2.renderingData = renderingData3;
			DeferredLights deferredLights6 = m_DeferredLights;
			passData2.deferredLights = deferredLights6;
			renderGraphBuilder4.AllowPassCulling(value: false);
			renderGraphBuilder4.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
			{
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] gbuffer5 = data.gbuffer;
				long num5 = 4L;
				while (true)
				{
					if (num5 + -4L >= gbuffer5.Length)
					{
						return;
					}
					if (num5 + -4L != (uint)data.deferredLights.GBufferLightingIndex)
					{
						global::UnityEngine.Rendering.CommandBuffer commandBuffer = data.renderingData.commandBuffer;
						string[] k_GBufferNames = DeferredLights.k_GBufferNames;
						if ((uint)(num5 + -4L) >= (uint)k_GBufferNames.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] gbuffer6 = data.gbuffer;
						if ((uint)(num5 + -4L) >= (uint)gbuffer6.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						commandBuffer.SetGlobalTexture(k_GBufferNames[(nint)(num5 + -4L)], gbuffer6[(nint)(num5 + -4L)]);
					}
					gbuffer5 = data.gbuffer;
					if (gbuffer5 == null)
					{
						break;
					}
					num5++;
				}
				throw new global::System.NullReferenceException();
			});
		}

		static GBufferPass()
		{
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			s_ShaderTagLit = new global::UnityEngine.Rendering.ShaderTagId("Lit");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId2 = default;
			s_ShaderTagSimpleLit = new global::UnityEngine.Rendering.ShaderTagId("SimpleLit");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId3 = default;
			s_ShaderTagUnlit = new global::UnityEngine.Rendering.ShaderTagId("Unlit");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId4 = default;
			s_ShaderTagComplexLit = new global::UnityEngine.Rendering.ShaderTagId("ComplexLit");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId5 = default;
			s_ShaderTagUniversalGBuffer = new global::UnityEngine.Rendering.ShaderTagId("UniversalGBuffer");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId6 = default;
			s_ShaderTagUniversalMaterialType = new global::UnityEngine.Rendering.ShaderTagId("UniversalMaterialType");
		}
	}
}
