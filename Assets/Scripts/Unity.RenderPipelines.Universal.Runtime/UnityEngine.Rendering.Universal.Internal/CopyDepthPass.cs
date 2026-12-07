using System;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class CopyDepthPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle source;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle destination;

			internal global::UnityEngine.Rendering.CommandBuffer cmd;

			internal global::UnityEngine.Rendering.Universal.CameraData cameraData;

			internal global::UnityEngine.Material copyDepthMaterial;

			internal int msaaSamples;

			internal bool copyResolvedDepth;

			internal bool copyToDepth;
		}

		private global::UnityEngine.Material m_CopyDepthMaterial;

		internal bool m_CopyResolvedDepth;

		internal bool m_ShouldClear;

		private PassData m_PassData;

		private global::UnityEngine.Rendering.RTHandle source { get; set; }

		private global::UnityEngine.Rendering.RTHandle destination { get; set; }

		internal int MssaSamples { get; set; }

		internal bool CopyToDepth { get; set; }

		public CopyDepthPass(global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Material copyDepthMaterial, bool shouldClear = false, bool copyToDepth = false, bool copyResolvedDepth = false)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("CopyDepthPass");
			m_PassData = new PassData();
			m_CopyDepthMaterial = copyDepthMaterial;
			CopyToDepth = copyToDepth;
			renderPassEvent = evt;
			m_CopyResolvedDepth = copyResolvedDepth;
			m_ShouldClear = shouldClear;
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination)
		{
			this.source = source;
			this.destination = destination;
			MssaSamples = -1;
		}

		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.graphicsFormat = ((!destination.rt) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat : ((destination.rt.graphicsFormat == global::UnityEngine.Experimental.Rendering.GraphicsFormat.None) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.D32_SFloat_S8_UInt : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat));
			ConfigureTarget(destination);
			if (m_ShouldClear)
			{
				ConfigureClear(global::UnityEngine.Rendering.ClearFlag.All, new global::UnityEngine.Color
				{
					a = 1f
				});
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			m_PassData.copyDepthMaterial = m_CopyDepthMaterial;
			PassData passData = m_PassData;
			passData.msaaSamples = MssaSamples;
			passData.copyResolvedDepth = m_CopyResolvedDepth;
			passData.copyToDepth = CopyToDepth || !global::UnityEngine.Rendering.Universal.RenderingUtils.SupportsGraphicsFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.Render);
			global::UnityEngine.Rendering.RTHandle rTHandle = source;
			renderingData.commandBuffer.SetGlobalTexture("_CameraDepthAttachment", rTHandle.nameID);
			ExecutePass(passData: m_PassData, source: source, destination: destination, context: default, cmd: ref renderingData.commandBuffer, cameraData: ref renderingData.cameraData);
		}

		private static void ExecutePass(global::UnityEngine.Rendering.ScriptableRenderContext context, PassData passData, ref global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.CameraData cameraData, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination)
		{
			global::UnityEngine.Material copyDepthMaterial = passData.copyDepthMaterial;
			int msaaSamples = passData.msaaSamples;
			bool copyResolvedDepth = passData.copyResolvedDepth;
			bool copyToDepth = passData.copyToDepth;
			if (copyDepthMaterial == null)
			{
				object[] array = new object[1];
				if (copyDepthMaterial is not null)
				{
					array[0] = copyDepthMaterial;
					global::UnityEngine.Debug.LogErrorFormat("Missing {0}. Copy Depth render pass will not execute. Check for missing reference in the renderer resources.", array);
				}
				else
				{
					array[0] = copyDepthMaterial;
					global::UnityEngine.Debug.LogErrorFormat("Missing {0}. Copy Depth render pass will not execute. Check for missing reference in the renderer resources.", array);
				}
				return;
			}
			global::UnityEngine.Rendering.CommandBuffer cmd2 = cmd;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(global::UnityEngine.Rendering.Universal.URPProfileId.CopyDepth);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd2, sampler);
			if (msaaSamples == -1)
			{
				msaaSamples = ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).msaaSamples;
			}
			try
			{
				int supportsMultisampledTextures = global::UnityEngine.SystemInfo.supportsMultisampledTextures;
				if ((((supportsMultisampledTextures == 0) | copyResolvedDepth) ? 1 : msaaSamples) != 2)
				{
					if ((((supportsMultisampledTextures == 0) | copyResolvedDepth) ? 1 : msaaSamples) != 4)
					{
						if ((((supportsMultisampledTextures == 0) | copyResolvedDepth) ? 1 : msaaSamples) == 8)
						{
							cmd.DisableShaderKeyword("_DEPTH_MSAA_2");
							cmd.DisableShaderKeyword("_DEPTH_MSAA_4");
							cmd.EnableShaderKeyword("_DEPTH_MSAA_8");
						}
						else
						{
							cmd.DisableShaderKeyword("_DEPTH_MSAA_2");
							cmd.DisableShaderKeyword("_DEPTH_MSAA_4");
							cmd.DisableShaderKeyword("_DEPTH_MSAA_8");
						}
					}
					else
					{
						cmd.DisableShaderKeyword("_DEPTH_MSAA_2");
						cmd.EnableShaderKeyword("_DEPTH_MSAA_4");
						cmd.DisableShaderKeyword("_DEPTH_MSAA_8");
					}
				}
				else
				{
					cmd.EnableShaderKeyword("_DEPTH_MSAA_2");
					cmd.DisableShaderKeyword("_DEPTH_MSAA_4");
					cmd.DisableShaderKeyword("_DEPTH_MSAA_8");
				}
				if (!copyToDepth)
				{
					if (destination.rt.graphicsFormat == global::UnityEngine.Experimental.Rendering.GraphicsFormat.None)
					{
						cmd.EnableShaderKeyword("_OUTPUT_DEPTH");
					}
					else
					{
						cmd.DisableShaderKeyword("_OUTPUT_DEPTH");
					}
				}
				else
				{
					cmd.EnableShaderKeyword("_OUTPUT_DEPTH");
				}
				float y;
				float x2;
				if (source.useScaling)
				{
					global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties = source.rtHandleProperties;
					global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
					float x = rtHandleProperties.rtHandleScale.x;
					y = rtHandleProperties2.rtHandleScale.y;
					x2 = x;
				}
				else
				{
					x2 = global::UnityEngine.Vector2.one.x;
					y = global::UnityEngine.Vector2.one.y;
				}
				int num = ((cameraData.cameraType == global::UnityEngine.CameraType.Game && destination.nameID == global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget) ? 1 : 0);
				if (cameraData.xr.enabled)
				{
					if (cameraData.xr.supportsFoveatedRendering)
					{
						cmd.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Disabled);
					}
					global::UnityEngine.Rendering.RenderTargetIdentifier nameID = destination.nameID;
					global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
					renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID, 0);
					global::UnityEngine.Rendering.RenderTargetIdentifier renderTarget = cameraData.xr.renderTarget;
					global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier2 = default;
					num |= ((renderTargetIdentifier == new global::UnityEngine.Rendering.RenderTargetIdentifier(renderTarget, 0)) ? 1 : 0);
				}
				bool flag = cameraData.IsHandleYFlipped(source);
				bool flag2 = cameraData.IsHandleYFlipped(destination);
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = cmd;
				if (num != 0)
				{
					commandBuffer.SetViewport(cameraData.pixelRect);
				}
				else
				{
					commandBuffer.SetViewport(new global::UnityEngine.Rect(0f, 0f, ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).width, ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).height));
				}
				global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, source, new global::UnityEngine.Vector4
				{
					x = x2,
					y = ((flag == flag2) ? y : (-y)),
					w = ((flag == flag2) ? 0f : y)
				}, copyDepthMaterial, 0);
			}
			finally
			{
				profilingScope.Dispose();
			}
		}

		public override void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (cmd != null)
			{
				destination = global::UnityEngine.Rendering.Universal.ScriptableRenderPass.k_CameraTarget;
				return;
			}
			throw new global::System.ArgumentNullException("cmd");
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, out global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle destination, in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle source, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = default;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder3 = default;
			MssaSamples = -1;
			PassData passData;
			using (global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder4 = renderGraph.AddRenderPass<PassData>("Setup Global Depth", out passData, profilingSampler))
			{
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle = renderGraphBuilder4.ReadTexture(in source);
				passData.source = textureHandle;
				renderGraphBuilder4.AllowPassCulling(value: false);
				renderGraphBuilder4.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					global::UnityEngine.Rendering.CommandBuffer cmd = context.cmd;
					global::UnityEngine.Rendering.RenderTargetIdentifier value = data.source;
					if (cmd == null)
					{
						throw new global::System.NullReferenceException();
					}
					cmd.SetGlobalTexture("_CameraDepthAttachment", value);
				});
			}
			renderGraphBuilder2 = renderGraph.AddRenderPass<PassData>("Copy Depth", out var passData2, profilingSampler);
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			try
			{
				cameraTargetDescriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
				renderTextureDescriptor.depthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
				renderTextureDescriptor2.depthBufferBits = 0;
				global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor2;
				desc.msaaSamples = 1;
				destination = global::UnityEngine.Rendering.Universal.UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc, "_CameraDepthTexture", clear: true);
				global::UnityEngine.Material copyDepthMaterial = m_CopyDepthMaterial;
				passData2.copyDepthMaterial = copyDepthMaterial;
				int msaaSamples = MssaSamples;
				passData2.msaaSamples = msaaSamples;
				global::UnityEngine.Rendering.Universal.CameraData cameraData = renderingData.cameraData;
				passData2.cameraData = cameraData;
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
				passData2.cmd = commandBuffer;
				bool copyResolvedDepth = m_CopyResolvedDepth;
				passData2.copyResolvedDepth = copyResolvedDepth;
				bool copyToDepth = CopyToDepth;
				passData2.copyToDepth = copyToDepth;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle2 = renderGraphBuilder2.ReadTexture(in source);
				passData2.source = textureHandle2;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle3 = renderGraphBuilder2.UseColorBuffer(in destination, 0);
				passData2.destination = textureHandle3;
				renderGraphBuilder2.AllowPassCulling(value: false);
				renderGraphBuilder2.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					if (context == null)
					{
						throw new global::System.NullReferenceException();
					}
					ExecutePass(source: data.source, destination: data.destination, context: default, passData: data, cmd: ref data.cmd, cameraData: ref data.cameraData);
				});
			}
			finally
			{
				renderGraphBuilder2.Dispose();
			}
			PassData passData3;
			using global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder5 = renderGraph.AddRenderPass<PassData>("Setup Global Copy Depth", out passData3, profilingSampler);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = renderingData.commandBuffer;
			passData3.cmd = commandBuffer2;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle4 = renderGraphBuilder5.UseColorBuffer(in destination, 0);
			passData3.destination = textureHandle4;
			renderGraphBuilder5.AllowPassCulling(value: false);
			renderGraphBuilder5.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
			{
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle5 = data.destination;
				global::UnityEngine.Rendering.CommandBuffer cmd = data.cmd;
				global::UnityEngine.Rendering.RenderTargetIdentifier value = textureHandle5;
				if (cmd == null)
				{
					throw new global::System.NullReferenceException();
				}
				cmd.SetGlobalTexture("_CameraDepthTexture", value);
			});
		}
	}
}
