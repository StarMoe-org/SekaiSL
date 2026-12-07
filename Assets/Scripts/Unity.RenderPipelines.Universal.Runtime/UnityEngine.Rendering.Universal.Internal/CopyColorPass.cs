using System;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class CopyColorPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle source;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle destination;

			internal bool useProceduralBlit;

			internal bool disableFoveatedRenderingForPass;

			internal global::UnityEngine.Rendering.CommandBuffer cmd;

			internal global::UnityEngine.Material samplingMaterial;

			internal global::UnityEngine.Material copyColorMaterial;

			internal global::UnityEngine.Rendering.Universal.Downsampling downsamplingMethod;

			internal global::UnityEngine.Rendering.ClearFlag clearFlag;

			internal global::UnityEngine.Color clearColor;

			internal int sampleOffsetShaderHandle;
		}

		private int m_SampleOffsetShaderHandle;

		private global::UnityEngine.Material m_SamplingMaterial;

		private global::UnityEngine.Rendering.Universal.Downsampling m_DownsamplingMethod;

		private global::UnityEngine.Material m_CopyColorMaterial;

		private PassData m_PassData;

		private global::UnityEngine.Rendering.RTHandle source { get; set; }

		private global::UnityEngine.Rendering.RTHandle destination { get; set; }

		private int destinationID { get; set; }

		public CopyColorPass(global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Material samplingMaterial, global::UnityEngine.Material copyColorMaterial = null)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("CopyColorPass");
			m_PassData = new PassData();
			m_SamplingMaterial = samplingMaterial;
			m_CopyColorMaterial = copyColorMaterial;
			m_SampleOffsetShaderHandle = global::UnityEngine.Shader.PropertyToID("_SampleOffset");
			renderPassEvent = evt;
			m_DownsamplingMethod = global::UnityEngine.Rendering.Universal.Downsampling.None;
			useNativeRenderPass = false;
		}

		public static void ConfigureDescriptor(global::UnityEngine.Rendering.Universal.Downsampling downsamplingMethod, ref global::UnityEngine.RenderTextureDescriptor descriptor, out global::UnityEngine.FilterMode filterMode)
		{
			descriptor.msaaSamples = 1;
			descriptor.depthBufferBits = 0;
			if ((uint)(downsamplingMethod + -1) <= 2u)
			{
				int width = descriptor.width;
				int height = descriptor.height;
				int num = width;
				int num2 = ((downsamplingMethod + -1 != global::UnityEngine.Rendering.Universal.Downsampling.None) ? 4 : 2);
				int num3 = num;
				descriptor.width = num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				};
				int num4 = height;
				int num5 = ((downsamplingMethod + -1 != global::UnityEngine.Rendering.Universal.Downsampling.None) ? 4 : 2);
				int num6 = num4;
				descriptor.height = num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				};
			}
			filterMode = (global::UnityEngine.FilterMode)(((downsamplingMethod != global::UnityEngine.Rendering.Universal.Downsampling.None) ? 1 : 0) & 1);
		}

		[global::System.ObsoleteAttribute("Use RTHandles for source and destination.")]
		public void Setup(global::UnityEngine.Rendering.RenderTargetIdentifier source, global::UnityEngine.Rendering.Universal.RenderTargetHandle destination, global::UnityEngine.Rendering.Universal.Downsampling downsampling)
		{
			this.source = global::UnityEngine.Rendering.RTHandles.Alloc(source);
			global::UnityEngine.Rendering.Universal.RenderTargetHandle renderTargetHandle = destination;
			this.destination = global::UnityEngine.Rendering.RTHandles.Alloc(renderTargetHandle.Identifier());
			m_DownsamplingMethod = downsampling;
			destinationID = renderTargetHandle.id;
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Rendering.Universal.Downsampling downsampling)
		{
			this.source = source;
			this.destination = destination;
			m_DownsamplingMethod = downsampling;
		}

		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (destination.rt == null)
			{
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor.msaaSamples = 1;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
				renderTextureDescriptor.depthBufferBits = 0;
				global::UnityEngine.Rendering.Universal.Downsampling downsamplingMethod = m_DownsamplingMethod;
				int width;
				int volumeDepth;
				int msaaSamples2;
				int height;
				if ((uint)(downsamplingMethod + -2) < 2u)
				{
					int num = (int)((uint)((renderTextureDescriptor.width >= 0) ? renderTextureDescriptor.width : (renderTextureDescriptor.width + 3)) >> 2 << 2) >> 2;
					int num2 = 4;
					width = num;
					int num3 = renderTextureDescriptor.height;
					int num4 = num2;
					int num5 = num3;
					int num6 = num4 switch
					{
						0 => 0, 
						-1 => -num5, 
						_ => num5 / num4, 
					};
					int msaaSamples = renderTextureDescriptor.msaaSamples;
					volumeDepth = renderTextureDescriptor.volumeDepth;
					msaaSamples2 = msaaSamples;
					height = num6;
				}
				else if (downsamplingMethod != global::UnityEngine.Rendering.Universal.Downsampling._2xBilinear)
				{
					int width2 = renderTextureDescriptor.width;
					int height2 = renderTextureDescriptor.height;
					int msaaSamples3 = renderTextureDescriptor.msaaSamples;
					volumeDepth = renderTextureDescriptor.volumeDepth;
					msaaSamples2 = msaaSamples3;
					height = height2;
					width = width2;
				}
				else
				{
					int num7 = (int)((uint)((renderTextureDescriptor.width < 0) ? (renderTextureDescriptor.width + 1) : renderTextureDescriptor.width) >> 1 << 1) >> 1;
					int num2 = 2;
					width = num7;
					int num8 = renderTextureDescriptor.height;
					int num9 = num2;
					int num10 = num8;
					int num11 = num9 switch
					{
						0 => 0, 
						-1 => -num10, 
						_ => num10 / num9, 
					};
					int msaaSamples4 = renderTextureDescriptor.msaaSamples;
					volumeDepth = renderTextureDescriptor.volumeDepth;
					msaaSamples2 = msaaSamples4;
					height = num11;
				}
				int nameID = destinationID;
				global::UnityEngine.FilterMode filter = ((downsamplingMethod != global::UnityEngine.Rendering.Universal.Downsampling.None) ? global::UnityEngine.FilterMode.Bilinear : global::UnityEngine.FilterMode.Point);
				if (cmd == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor;
				desc.width = width;
				desc.height = height;
				desc.msaaSamples = msaaSamples2;
				desc.volumeDepth = volumeDepth;
				cmd.GetTemporaryRT(nameID, desc, filter);
			}
			else
			{
				global::UnityEngine.Rendering.RTHandle rTHandle = destination;
				cmd.SetGlobalTexture(value: rTHandle.nameID, name: rTHandle.name);
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			m_PassData.samplingMaterial = m_SamplingMaterial;
			m_PassData.copyColorMaterial = m_CopyColorMaterial;
			PassData passData = m_PassData;
			passData.downsamplingMethod = m_DownsamplingMethod;
			passData.clearFlag = clearFlag;
			passData.clearColor = clearColor;
			m_PassData.sampleOffsetShaderHandle = m_SampleOffsetShaderHandle;
			global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer = renderingData.cameraData.renderer;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			if (source == renderer.GetCameraColorFrontBuffer(commandBuffer))
			{
				source = renderingData.cameraData.renderer.cameraColorTargetHandle;
			}
			bool disableFoveatedRenderingForPass = ((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.enabled && ((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.supportsFoveatedRendering;
			global::UnityEngine.Rendering.Universal.ScriptableRenderer.SetRenderTarget(commandBuffer, destination, global::UnityEngine.Rendering.Universal.ScriptableRenderPass.k_CameraTarget, clearFlag, clearColor);
			ExecutePass(m_PassData, source, destination, ref renderingData.commandBuffer, useDrawProceduralBlit: false, disableFoveatedRenderingForPass);
		}

		private static void ExecutePass(PassData passData, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, ref global::UnityEngine.Rendering.CommandBuffer cmd, bool useDrawProceduralBlit, bool disableFoveatedRenderingForPass)
		{
			global::UnityEngine.Material samplingMaterial = passData.samplingMaterial;
			global::UnityEngine.Material copyColorMaterial = passData.copyColorMaterial;
			global::UnityEngine.Rendering.Universal.Downsampling downsamplingMethod = passData.downsamplingMethod;
			global::UnityEngine.Rendering.ClearFlag clearFlag = passData.clearFlag;
			global::UnityEngine.Color color = passData.clearColor;
			int sampleOffsetShaderHandle = passData.sampleOffsetShaderHandle;
			if (disableFoveatedRenderingForPass)
			{
				cmd.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Disabled);
			}
			if (samplingMaterial == null)
			{
				object[] array = new object[1];
				if (samplingMaterial is not null)
				{
					array[0] = samplingMaterial;
					global::UnityEngine.Debug.LogErrorFormat("Missing {0}. Copy Color render pass will not execute. Check for missing reference in the renderer resources.", array);
				}
				else
				{
					array[0] = samplingMaterial;
					global::UnityEngine.Debug.LogErrorFormat("Missing {0}. Copy Color render pass will not execute. Check for missing reference in the renderer resources.", array);
				}
				return;
			}
			global::UnityEngine.Rendering.CommandBuffer cmd2 = cmd;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(global::UnityEngine.Rendering.Universal.URPProfileId.CopyColor);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd2, sampler);
			global::UnityEngine.Rendering.CommandBuffer cmd3 = cmd;
			global::UnityEngine.Rendering.RTHandle rTHandle = global::UnityEngine.Rendering.Universal.ScriptableRenderPass.k_CameraTarget;
			try
			{
				global::UnityEngine.Rendering.Universal.ScriptableRenderer.SetRenderTarget(cmd3, destination, rTHandle, clearFlag, color);
				if ((uint)downsamplingMethod <= 3u)
				{
					switch (downsamplingMethod)
					{
					case global::UnityEngine.Rendering.Universal.Downsampling._4xBilinear:
						global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, copyColorMaterial, 1);
						break;
					case global::UnityEngine.Rendering.Universal.Downsampling._4xBox:
						samplingMaterial.SetFloat(sampleOffsetShaderHandle, 2f);
						global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, samplingMaterial, 0);
						break;
					case global::UnityEngine.Rendering.Universal.Downsampling._2xBilinear:
						global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, copyColorMaterial, 1);
						break;
					default:
						global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, copyColorMaterial, 0);
						break;
					}
				}
			}
			finally
			{
				profilingScope.Dispose();
			}
		}

		internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, out global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle destination, in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle source, global::UnityEngine.Rendering.Universal.Downsampling downsampling, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = default;
			m_DownsamplingMethod = downsampling;
			renderGraphBuilder = renderGraph.AddRenderPass<PassData>("Copy Color", out var passData, profilingSampler);
			global::UnityEngine.RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
			try
			{
				ConfigureDescriptor(downsampling, ref descriptor, out var filterMode);
				destination = global::UnityEngine.Rendering.Universal.UniversalRenderer.CreateRenderGraphTexture(renderGraph, descriptor, "_CameraOpaqueTexture", clear: true, filterMode);
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle = renderGraphBuilder.UseColorBuffer(in destination, 0);
				passData.destination = textureHandle;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle2 = renderGraphBuilder.ReadTexture(in source);
				passData.source = textureHandle2;
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
				passData.cmd = commandBuffer;
				bool enabled = ((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.enabled;
				passData.useProceduralBlit = enabled;
				bool disableFoveatedRenderingForPass = ((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.enabled && ((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.supportsFoveatedRendering;
				passData.disableFoveatedRenderingForPass = disableFoveatedRenderingForPass;
				global::UnityEngine.Material samplingMaterial = m_SamplingMaterial;
				passData.samplingMaterial = samplingMaterial;
				global::UnityEngine.Material copyColorMaterial = m_CopyColorMaterial;
				passData.copyColorMaterial = copyColorMaterial;
				global::UnityEngine.Rendering.Universal.Downsampling downsamplingMethod = m_DownsamplingMethod;
				passData.downsamplingMethod = downsamplingMethod;
				global::UnityEngine.Rendering.ClearFlag clearFlag = base.clearFlag;
				passData.clearFlag = clearFlag;
				global::UnityEngine.Color color = clearColor;
				passData.clearColor = color;
				int sampleOffsetShaderHandle = m_SampleOffsetShaderHandle;
				passData.sampleOffsetShaderHandle = sampleOffsetShaderHandle;
				renderGraphBuilder.AllowPassCulling(value: false);
				renderGraphBuilder.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					ExecutePass(source: data.source, destination: data.destination, disableFoveatedRenderingForPass: data.disableFoveatedRenderingForPass, passData: data, cmd: ref data.cmd, useDrawProceduralBlit: false);
				});
			}
			finally
			{
				renderGraphBuilder.Dispose();
			}
			renderGraphBuilder2 = renderGraph.AddRenderPass<PassData>("Set Global Copy Color", out var passData2, profilingSampler);
			global::UnityEngine.RenderTextureDescriptor descriptor2 = renderingData.cameraData.cameraTargetDescriptor;
			try
			{
				ConfigureDescriptor(downsampling, ref descriptor2, out var _);
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle3 = renderGraphBuilder2.UseColorBuffer(in destination, 0);
				passData2.destination = textureHandle3;
				global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = renderingData.commandBuffer;
				passData2.cmd = commandBuffer2;
				renderGraphBuilder2.AllowPassCulling(value: false);
				renderGraphBuilder2.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					global::UnityEngine.Rendering.CommandBuffer cmd = data.cmd;
					global::UnityEngine.Rendering.RenderTargetIdentifier value = data.destination;
					if (cmd == null)
					{
						throw new global::System.NullReferenceException();
					}
					cmd.SetGlobalTexture("_CameraOpaqueTexture", value);
				});
			}
			finally
			{
				renderGraphBuilder2.Dispose();
			}
			return destination;
		}

		public override void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (cmd != null)
			{
				if (destination.rt == null)
				{
					int num = destinationID;
					if (num != -1)
					{
						cmd.ReleaseTemporaryRT(num);
						destination.Release();
						destination = null;
					}
				}
				return;
			}
			throw new global::System.ArgumentNullException("cmd");
		}
	}
}
