using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class DepthNormalOnlyPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthTexture;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraNormalsTexture;

			internal global::UnityEngine.Rendering.Universal.RenderingData renderingData;

			internal global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIds;

			internal global::UnityEngine.Rendering.FilteringSettings filteringSettings;

			internal bool enableRenderingLayers;
		}

		private global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private PassData m_PassData;

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> k_DepthNormals;

		private static readonly global::UnityEngine.Rendering.RTHandle[] k_ColorAttachment1;

		private static readonly global::UnityEngine.Rendering.RTHandle[] k_ColorAttachment2;

		internal global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIds { get; set; }

		private global::UnityEngine.Rendering.RTHandle depthHandle { get; set; }

		private global::UnityEngine.Rendering.RTHandle normalHandle { get; set; }

		private global::UnityEngine.Rendering.RTHandle renderingLayersHandle { get; set; }

		internal bool enableRenderingLayers { get; set; }

		public DepthNormalOnlyPass(global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Rendering.RenderQueueRange renderQueueRange, global::UnityEngine.LayerMask layerMask)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("DepthNormalOnlyPass");
			m_PassData = new PassData();
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			int layerMask2 = layerMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, layerMask2);
			renderPassEvent = evt;
			useNativeRenderPass = false;
			m_FilteringSettings = filteringSettings;
			shaderTagIds = k_DepthNormals;
		}

		public static global::UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormat()
		{
			if (global::UnityEngine.Rendering.Universal.RenderingUtils.SupportsGraphicsFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SNorm, global::UnityEngine.Experimental.Rendering.FormatUsage.Render))
			{
				return global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SNorm;
			}
			return (!global::UnityEngine.Rendering.Universal.RenderingUtils.SupportsGraphicsFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.Render)) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32G32B32A32_SFloat : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat;
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle depthHandle, global::UnityEngine.Rendering.RTHandle normalHandle)
		{
			this.depthHandle = depthHandle;
			this.normalHandle = normalHandle;
			enableRenderingLayers = false;
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle depthHandle, global::UnityEngine.Rendering.RTHandle normalHandle, global::UnityEngine.Rendering.RTHandle decalLayerHandle)
		{
			this.depthHandle = depthHandle;
			this.normalHandle = normalHandle;
			renderingLayersHandle = decalLayerHandle;
			enableRenderingLayers = false;
			enableRenderingLayers = true;
		}

		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			bool flag;
			if (enableRenderingLayers)
			{
				global::UnityEngine.Rendering.RTHandle[] array = k_ColorAttachment2;
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Rendering.RTHandle rTHandle = normalHandle;
				if (rTHandle != null)
				{
					object obj = rTHandle;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[0] = rTHandle;
				global::UnityEngine.Rendering.RTHandle[] array2 = k_ColorAttachment2;
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Rendering.RTHandle rTHandle2 = renderingLayersHandle;
				if (rTHandle2 != null)
				{
					object obj2 = rTHandle2;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[1] = rTHandle2;
					flag = true;
				}
				else
				{
					array2[1] = rTHandle2;
					flag = true;
				}
			}
			else
			{
				global::UnityEngine.Rendering.RTHandle[] array3 = k_ColorAttachment1;
				if (array3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Rendering.RTHandle rTHandle3 = normalHandle;
				if (rTHandle3 != null)
				{
					object obj3 = rTHandle3;
					if (((!array3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array3[0] = rTHandle3;
					flag = false;
				}
				else
				{
					array3[0] = rTHandle3;
					flag = false;
				}
			}
			global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer = renderingData.cameraData.renderer;
			ConfigureTarget((!flag) ? k_ColorAttachment1 : k_ColorAttachment2, (!renderer.useDepthPriming) ? depthHandle : ((renderingData.cameraData.renderType == global::UnityEngine.Rendering.Universal.CameraRenderType.Base) ? renderer.cameraDepthTargetHandle : ((!renderingData.cameraData.clearDepth) ? depthHandle : renderer.cameraDepthTargetHandle)));
			ConfigureClear(global::UnityEngine.Rendering.ClearFlag.All, new global::UnityEngine.Color
			{
				a = 1f
			});
		}

		private static void ExecutePass(global::UnityEngine.Rendering.ScriptableRenderContext context, PassData passData, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = passData.filteringSettings;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList = passData.shaderTagIds;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(global::UnityEngine.Rendering.Universal.URPProfileId.DepthNormalPrepass);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				if (passData.enableRenderingLayers)
				{
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_WRITE_RENDERING_LAYERS", state: true);
					scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
				}
				global::UnityEngine.Rendering.DrawingSettings drawingSettings = global::UnityEngine.Rendering.Universal.RenderingUtils.CreateDrawingSettings(shaderTagIdList, ref renderingData, renderingData.cameraData.defaultOpaqueSortFlags);
				drawingSettings.perObjectData = global::UnityEngine.Rendering.PerObjectData.None;
				scriptableRenderContext.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
				if (passData.enableRenderingLayers)
				{
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_WRITE_RENDERING_LAYERS", state: false);
					scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
				}
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			m_PassData.shaderTagIds = shaderTagIds;
			m_PassData.filteringSettings = m_FilteringSettings;
			PassData passData = m_PassData;
			passData.enableRenderingLayers = enableRenderingLayers;
			ExecutePass(context, passData, ref renderingData);
		}

		public override void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (cmd != null)
			{
				normalHandle = null;
				depthHandle = null;
				renderingLayersHandle = null;
				shaderTagIds = k_DepthNormals;
				return;
			}
			throw new global::System.ArgumentNullException("cmd");
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, out global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraNormalsTexture, out global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthTexture, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			renderGraphBuilder = renderGraph.AddRenderPass<PassData>("DepthNormals Prepass", out var passData, profilingSampler);
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			try
			{
				cameraTargetDescriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
				renderTextureDescriptor.depthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.D32_SFloat_S8_UInt;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
				renderTextureDescriptor2.depthBufferBits = 32;
				global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor2;
				desc.msaaSamples = 1;
				cameraDepthTexture = global::UnityEngine.Rendering.Universal.UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc, "_CameraDepthTexture", clear: true);
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor2 = renderingData.cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor2.depthBufferBits = 0;
				global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = GetGraphicsFormat();
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = cameraTargetDescriptor2;
				renderTextureDescriptor3.msaaSamples = 1;
				global::UnityEngine.RenderTextureDescriptor desc2 = renderTextureDescriptor3;
				desc2.graphicsFormat = graphicsFormat;
				cameraNormalsTexture = global::UnityEngine.Rendering.Universal.UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc2, "_CameraNormalsTexture", clear: true);
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraNormalsTexture2 = renderGraphBuilder.UseColorBuffer(in cameraNormalsTexture, 0);
				passData.cameraNormalsTexture = cameraNormalsTexture2;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthTexture2 = renderGraphBuilder.UseDepthBuffer(in cameraDepthTexture, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Write);
				passData.cameraDepthTexture = cameraDepthTexture2;
				global::UnityEngine.Rendering.Universal.RenderingData renderingData2 = renderingData;
				passData.renderingData = renderingData2;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> list = shaderTagIds;
				passData.shaderTagIds = list;
				global::UnityEngine.Rendering.FilteringSettings filteringSettings = m_FilteringSettings;
				passData.filteringSettings = filteringSettings;
				bool flag = enableRenderingLayers;
				passData.enableRenderingLayers = flag;
				renderGraphBuilder.AllowPassCulling(value: false);
				renderGraphBuilder.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					if (data == null)
					{
						throw new global::System.NullReferenceException();
					}
					ExecutePass(context.renderContext, data, ref data.renderingData);
				});
			}
			finally
			{
				renderGraphBuilder.Dispose();
			}
		}

		static DepthNormalOnlyPass()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId>();
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			list.Add(new global::UnityEngine.Rendering.ShaderTagId("DepthNormals"));
			global::UnityEngine.Rendering.ShaderTagId shaderTagId2 = default;
			list.Add(new global::UnityEngine.Rendering.ShaderTagId("DepthNormalsOnly"));
			k_DepthNormals = list;
			k_ColorAttachment1 = new global::UnityEngine.Rendering.RTHandle[1];
			k_ColorAttachment2 = new global::UnityEngine.Rendering.RTHandle[2];
		}
	}
}
