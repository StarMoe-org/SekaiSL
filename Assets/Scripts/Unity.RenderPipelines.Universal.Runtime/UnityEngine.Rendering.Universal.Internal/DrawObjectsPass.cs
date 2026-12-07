using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class DrawObjectsPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle m_Albedo;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle m_Depth;

			internal global::UnityEngine.Rendering.Universal.RenderingData m_RenderingData;

			internal bool m_IsOpaque;

			internal global::UnityEngine.Rendering.RenderStateBlock m_RenderStateBlock;

			internal global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

			internal global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> m_ShaderTagIdList;

			internal global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler;

			internal bool m_ShouldTransparentsReceiveShadows;

			internal DrawObjectsPass pass;
		}

		private global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private global::UnityEngine.Rendering.RenderStateBlock m_RenderStateBlock;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> m_ShaderTagIdList;

		private string m_ProfilerTag;

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler;

		private bool m_IsOpaque;

		public bool m_ShouldTransparentsReceiveShadows;

		private PassData m_PassData;

		private bool m_UseDepthPriming;

		private static readonly int s_DrawObjectPassDataPropID = global::UnityEngine.Shader.PropertyToID("_DrawObjectPassData");

		public DrawObjectsPass(string profilerTag, global::UnityEngine.Rendering.ShaderTagId[] shaderTagIds, bool opaque, global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Rendering.RenderQueueRange renderQueueRange, global::UnityEngine.LayerMask layerMask, global::UnityEngine.Rendering.StencilState stencilState, int stencilReference)
		{
			m_ShaderTagIdList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId>();
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("DrawObjectsPass");
			m_PassData = new PassData();
			m_ProfilerTag = profilerTag;
			m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler(profilerTag);
			int num = shaderTagIds.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList = m_ShaderTagIdList;
					if (shaderTagIdList == null)
					{
						throw new global::System.NullReferenceException();
					}
					shaderTagIdList.Add(shaderTagIds[(nint)num2]);
					int num4 = shaderTagIds.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			renderPassEvent = evt;
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			int layerMask2 = layerMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			m_FilteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, layerMask2);
			global::UnityEngine.Rendering.RenderStateBlock renderStateBlock = default;
			m_RenderStateBlock = new global::UnityEngine.Rendering.RenderStateBlock(global::UnityEngine.Rendering.RenderStateMask.Nothing);
			m_IsOpaque = opaque;
			m_ShouldTransparentsReceiveShadows = false;
			global::UnityEngine.Rendering.StencilState stencilState2 = stencilState;
			if (stencilState2.enabled)
			{
				m_RenderStateBlock.stencilReference = stencilReference;
				m_RenderStateBlock.mask = global::UnityEngine.Rendering.RenderStateMask.Stencil;
				m_RenderStateBlock.stencilState = stencilState2;
			}
		}

		public DrawObjectsPass(string profilerTag, bool opaque, global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Rendering.RenderQueueRange renderQueueRange, global::UnityEngine.LayerMask layerMask, global::UnityEngine.Rendering.StencilState stencilState, int stencilReference)
			: this(profilerTag, new global::UnityEngine.Rendering.ShaderTagId[3]
			{
				new global::UnityEngine.Rendering.ShaderTagId("SRPDefaultUnlit"),
				new global::UnityEngine.Rendering.ShaderTagId("UniversalForward"),
				new global::UnityEngine.Rendering.ShaderTagId("UniversalForwardOnly")
			}, opaque, evt, renderQueueRange, layerMask, stencilState, stencilReference)
		{
		}

		internal DrawObjectsPass(global::UnityEngine.Rendering.Universal.URPProfileId profileId, bool opaque, global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Rendering.RenderQueueRange renderQueueRange, global::UnityEngine.LayerMask layerMask, global::UnityEngine.Rendering.StencilState stencilState, int stencilReference)
			: this(profileId.GetType().Name, opaque, evt, renderQueueRange, layerMask, stencilState, stencilReference)
		{
			m_ProfilingSampler = global::UnityEngine.Rendering.ProfilingSampler.Get(profileId);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			PassData passData = m_PassData;
			passData.m_IsOpaque = m_IsOpaque;
			passData.m_RenderStateBlock = m_RenderStateBlock;
			m_PassData.m_FilteringSettings = m_FilteringSettings;
			m_PassData.m_ShaderTagIdList = m_ShaderTagIdList;
			m_PassData.m_ProfilingSampler = m_ProfilingSampler;
			m_PassData.pass = this;
			CameraSetup(null, m_PassData, ref renderingData);
			ExecutePass(context, m_PassData, ref renderingData, renderingData.cameraData.IsCameraProjectionMatrixFlipped());
		}

		private static void CameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, PassData data, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (renderingData.cameraData.renderer.useDepthPriming && data.m_IsOpaque)
			{
				if (renderingData.cameraData.renderType == global::UnityEngine.Rendering.Universal.CameraRenderType.Base)
				{
					global::UnityEngine.Rendering.DepthState depthState = default;
					depthState = new global::UnityEngine.Rendering.DepthState(writeEnabled: false, global::UnityEngine.Rendering.CompareFunction.Equal);
					data.m_RenderStateBlock.depthState = depthState;
					global::UnityEngine.Rendering.RenderStateMask mask = data.m_RenderStateBlock.mask;
					data.m_RenderStateBlock.mask = mask | global::UnityEngine.Rendering.RenderStateMask.Depth;
					return;
				}
				if (renderingData.cameraData.clearDepth)
				{
					global::UnityEngine.Rendering.DepthState depthState = default;
					depthState = new global::UnityEngine.Rendering.DepthState(writeEnabled: false, global::UnityEngine.Rendering.CompareFunction.Equal);
					data.m_RenderStateBlock.depthState = depthState;
					global::UnityEngine.Rendering.RenderStateMask mask = data.m_RenderStateBlock.mask;
					data.m_RenderStateBlock.mask = mask | global::UnityEngine.Rendering.RenderStateMask.Depth;
					return;
				}
			}
			if (data.m_RenderStateBlock.depthState.compareFunction == global::UnityEngine.Rendering.CompareFunction.Equal)
			{
				global::UnityEngine.Rendering.DepthState depthState = default;
				depthState = new global::UnityEngine.Rendering.DepthState(writeEnabled: true, global::UnityEngine.Rendering.CompareFunction.LessEqual);
				data.m_RenderStateBlock.depthState = depthState;
				global::UnityEngine.Rendering.RenderStateMask mask = data.m_RenderStateBlock.mask;
				data.m_RenderStateBlock.mask = mask | global::UnityEngine.Rendering.RenderStateMask.Depth;
			}
		}

		private static void ExecutePass(global::UnityEngine.Rendering.ScriptableRenderContext context, PassData data, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, bool yFlip)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = data.m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler);
			bool isOpaque = data.m_IsOpaque;
			try
			{
				commandBuffer.SetGlobalVector(s_DrawObjectPassDataPropID, new global::UnityEngine.Vector4
				{
					w = (isOpaque ? 1f : 0f)
				});
				commandBuffer.SetGlobalVector(global::UnityEngine.Rendering.Universal.ShaderPropertyId.scaleBiasRt, new global::UnityEngine.Vector4
				{
					x = ((!yFlip) ? 1f : (-1f)),
					y = ((!yFlip) ? 0f : 1f),
					z = ((!yFlip) ? 1f : (-1f)),
					w = 1f
				});
				commandBuffer.SetGlobalFloat(global::UnityEngine.Rendering.Universal.ShaderPropertyId.alphaToMaskAvailable, global::System.BitConverter.Int32BitsToSingle((((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).msaaSamples >= 2) ? (data.m_IsOpaque ? 1065353216 : 0) : 0));
				data.pass.OnExecute(commandBuffer);
				global::UnityEngine.Rendering.ScriptableRenderContext context2 = context;
				context2.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				bool isOpaque2 = data.m_IsOpaque;
				global::UnityEngine.Rendering.SortingCriteria sortingCriteria = ((!isOpaque2) ? global::UnityEngine.Rendering.SortingCriteria.CommonTransparent : renderingData.cameraData.defaultOpaqueSortFlags);
				global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer = renderingData.cameraData.renderer;
				if (renderer == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (isOpaque2 && renderer.useDepthPriming)
				{
					if (renderingData.cameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Base)
					{
						if (renderingData.cameraData.clearDepth)
						{
							sortingCriteria = global::UnityEngine.Rendering.SortingCriteria.SortingLayer | global::UnityEngine.Rendering.SortingCriteria.RenderQueue | global::UnityEngine.Rendering.SortingCriteria.OptimizeStateChanges | global::UnityEngine.Rendering.SortingCriteria.CanvasOrder;
						}
					}
					else
					{
						sortingCriteria = global::UnityEngine.Rendering.SortingCriteria.SortingLayer | global::UnityEngine.Rendering.SortingCriteria.RenderQueue | global::UnityEngine.Rendering.SortingCriteria.OptimizeStateChanges | global::UnityEngine.Rendering.SortingCriteria.CanvasOrder;
					}
				}
				global::UnityEngine.Rendering.FilteringSettings filteringSettings = data.m_FilteringSettings;
				global::UnityEngine.Rendering.DrawingSettings drawingSettings = global::UnityEngine.Rendering.Universal.RenderingUtils.CreateDrawingSettings(data.m_ShaderTagIdList, ref renderingData, sortingCriteria);
				global::UnityEngine.Rendering.Universal.DebugHandler activeDebugHandler = global::UnityEngine.Rendering.Universal.ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
				if (activeDebugHandler != null)
				{
					activeDebugHandler.DrawWithDebugRenderState(func: delegate(global::UnityEngine.Rendering.ScriptableRenderContext ctx, ref global::UnityEngine.Rendering.Universal.RenderingData reference, ref global::UnityEngine.Rendering.DrawingSettings ds, ref global::UnityEngine.Rendering.FilteringSettings fs, ref global::UnityEngine.Rendering.RenderStateBlock rsb)
					{
						((global::UnityEngine.Rendering.ScriptableRenderContext)ctx).DrawRenderers(reference.cullResults, ref ds, ref fs, ref rsb);
					}, context: context2, cmd: commandBuffer, renderingData: ref renderingData, drawingSettings: ref drawingSettings, filteringSettings: ref filteringSettings, renderStateBlock: ref data.m_RenderStateBlock);
				}
				else
				{
					context2.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings, ref data.m_RenderStateBlock);
				}
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_WRITE_RENDERING_LAYERS", state: false);
				context2.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
			}
			finally
			{
				profilingScope.Dispose();
			}
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle colorTarget, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depthTarget, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle mainShadowsTexture, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle additionalShadowsTexture, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			PassData passData;
			using global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = renderGraph.AddRenderPass<PassData>("Draw Objects Pass", out passData, m_ProfilingSampler);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle albedo = renderGraphBuilder2.UseColorBuffer((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)colorTarget, 0);
			passData.m_Albedo = albedo;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth = renderGraphBuilder2.UseDepthBuffer((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)depthTarget, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Write);
			passData.m_Depth = depth;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle = mainShadowsTexture;
			if (textureHandle.IsValid())
			{
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle2 = renderGraphBuilder2.ReadTexture(in textureHandle);
			}
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle3 = additionalShadowsTexture;
			if (textureHandle3.IsValid())
			{
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle4 = renderGraphBuilder2.ReadTexture(in textureHandle3);
			}
			global::UnityEngine.Rendering.Universal.RenderingData renderingData2 = renderingData;
			passData.m_RenderingData = renderingData2;
			renderGraphBuilder2.AllowPassCulling(value: false);
			bool isOpaque = m_IsOpaque;
			passData.m_IsOpaque = isOpaque;
			global::UnityEngine.Rendering.RenderStateBlock renderStateBlock = m_RenderStateBlock;
			passData.m_RenderStateBlock = renderStateBlock;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = m_FilteringSettings;
			passData.m_FilteringSettings = filteringSettings;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList = m_ShaderTagIdList;
			passData.m_ShaderTagIdList = shaderTagIdList;
			global::UnityEngine.Rendering.ProfilingSampler profilingSampler = m_ProfilingSampler;
			passData.m_ProfilingSampler = profilingSampler;
			bool shouldTransparentsReceiveShadows = m_ShouldTransparentsReceiveShadows;
			passData.pass = this;
			passData.m_ShouldTransparentsReceiveShadows = shouldTransparentsReceiveShadows;
			renderGraphBuilder2.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
			{
				if (((global::UnityEngine.Rendering.Universal.CameraData)data.m_RenderingData.cameraData).xr.enabled)
				{
					bool renderIntoTexture = data.m_Albedo != ((global::UnityEngine.Rendering.Universal.CameraData)data.m_RenderingData.cameraData).xr.renderTarget;
					global::UnityEngine.Rendering.CommandBuffer commandBuffer = data.m_RenderingData.commandBuffer;
					data.m_RenderingData.cameraData.PushBuiltinShaderConstantsXR(commandBuffer, renderIntoTexture);
					global::UnityEngine.Rendering.Universal.XRSystemUniversal.MarkShaderProperties(data.m_RenderingData.commandBuffer, data.m_RenderingData.cameraData.xrUniversal, renderIntoTexture);
				}
				if (!data.m_IsOpaque && !data.m_ShouldTransparentsReceiveShadows)
				{
					global::UnityEngine.Rendering.Universal.TransparentSettingsPass.ExecutePass(context.cmd, shouldReceiveShadows: false);
				}
				global::UnityEngine.Rendering.RTHandle color = data.m_Albedo;
				global::UnityEngine.Rendering.RTHandle depth2 = data.m_Depth;
				bool yFlip = data.m_RenderingData.cameraData.IsRenderTargetProjectionMatrixFlipped(color, depth2);
				if (context == null)
				{
					throw new global::System.NullReferenceException();
				}
				CameraSetup(null, data, ref data.m_RenderingData);
				ExecutePass(context.renderContext, data, ref data.m_RenderingData, yFlip);
			});
		}

		protected virtual void OnExecute(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
		}
	}
}
