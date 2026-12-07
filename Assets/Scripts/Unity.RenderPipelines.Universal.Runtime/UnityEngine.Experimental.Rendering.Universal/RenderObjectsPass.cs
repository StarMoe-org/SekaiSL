using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering.RenderGraphModule;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnityEngine.Experimental.Rendering.Universal
{
	public class RenderObjectsPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		internal class PassData
		{
			internal RenderObjectsPass pass;

			internal global::UnityEngine.Rendering.Universal.RenderingData renderingData;
		}

		private RenderQueueType renderQueueType;

		private global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private RenderObjects.CustomCameraSettings m_CameraSettings;

		private string m_ProfilerTag;

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> m_ShaderTagIdList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId>();

		private global::UnityEngine.Rendering.RenderStateBlock m_RenderStateBlock;

		public global::UnityEngine.Material overrideMaterial { get; set; }

		public int overrideMaterialPassIndex { get; set; }

		public global::UnityEngine.Shader overrideShader { get; set; }

		public int overrideShaderPassIndex { get; set; }

		public void SetDetphState(bool writeEnabled, global::UnityEngine.Rendering.CompareFunction function = global::UnityEngine.Rendering.CompareFunction.Less)
		{
			global::UnityEngine.Rendering.RenderStateMask mask = m_RenderStateBlock.mask;
			m_RenderStateBlock.mask = mask | global::UnityEngine.Rendering.RenderStateMask.Depth;
			global::UnityEngine.Rendering.DepthState depthState = default;
			depthState = new global::UnityEngine.Rendering.DepthState(writeEnabled, function);
			m_RenderStateBlock.depthState = depthState;
		}

		public void SetStencilState(int reference, global::UnityEngine.Rendering.CompareFunction compareFunction, global::UnityEngine.Rendering.StencilOp passOp, global::UnityEngine.Rendering.StencilOp failOp, global::UnityEngine.Rendering.StencilOp zFailOp)
		{
			global::UnityEngine.Rendering.StencilState defaultValue = global::UnityEngine.Rendering.StencilState.defaultValue;
			defaultValue.enabled = true;
			defaultValue.SetCompareFunction(compareFunction);
			defaultValue.SetPassOperation(passOp);
			defaultValue.SetFailOperation(failOp);
			defaultValue.SetZFailOperation(zFailOp);
			global::UnityEngine.Rendering.RenderStateMask mask = m_RenderStateBlock.mask;
			m_RenderStateBlock.mask = mask | global::UnityEngine.Rendering.RenderStateMask.Stencil;
			m_RenderStateBlock.stencilReference = reference;
			m_RenderStateBlock.stencilState = defaultValue;
		}

		public RenderObjectsPass(string profilerTag, global::UnityEngine.Rendering.Universal.RenderPassEvent renderPassEvent, string[] shaderTags, RenderQueueType renderQueueType, int layerMask, RenderObjects.CustomCameraSettings cameraSettings)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("RenderObjectsPass");
			m_ProfilerTag = profilerTag;
			m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler(profilerTag);
			base.renderPassEvent = renderPassEvent;
			this.renderQueueType = renderQueueType;
			overrideMaterial = null;
			overrideMaterialPassIndex = 0;
			overrideShader = null;
			overrideShaderPassIndex = 0;
			global::UnityEngine.Rendering.RenderQueueRange value = ((renderQueueType != RenderQueueType.Transparent) ? global::UnityEngine.Rendering.RenderQueueRange.opaque : global::UnityEngine.Rendering.RenderQueueRange.transparent);
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange = null;
			renderQueueRange = value;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			m_FilteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange, layerMask);
			if (shaderTags != null)
			{
				int num = shaderTags.Length;
				if (num != 0)
				{
					if (num >= 1)
					{
						long num2 = 0L;
						while (true)
						{
							string name = shaderTags[(nint)num2];
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList = m_ShaderTagIdList;
							global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
							shaderTagIdList.Add(new global::UnityEngine.Rendering.ShaderTagId(name));
							if (num2 + 1L >= shaderTags.Length)
							{
								break;
							}
							num2++;
						}
					}
					goto IL_02ce;
				}
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList2 = m_ShaderTagIdList;
			global::UnityEngine.Rendering.ShaderTagId shaderTagId2 = default;
			shaderTagIdList2.Add(new global::UnityEngine.Rendering.ShaderTagId("SRPDefaultUnlit"));
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList3 = m_ShaderTagIdList;
			global::UnityEngine.Rendering.ShaderTagId shaderTagId3 = default;
			shaderTagIdList3.Add(new global::UnityEngine.Rendering.ShaderTagId("UniversalForward"));
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList4 = m_ShaderTagIdList;
			global::UnityEngine.Rendering.ShaderTagId shaderTagId4 = default;
			shaderTagIdList4.Add(new global::UnityEngine.Rendering.ShaderTagId("UniversalForwardOnly"));
			IL_02ce:
			global::UnityEngine.Rendering.RenderStateBlock renderStateBlock = default;
			m_RenderStateBlock = new global::UnityEngine.Rendering.RenderStateBlock(global::UnityEngine.Rendering.RenderStateMask.Nothing);
			m_CameraSettings = cameraSettings;
		}

		internal RenderObjectsPass(global::UnityEngine.Rendering.Universal.URPProfileId profileId, global::UnityEngine.Rendering.Universal.RenderPassEvent renderPassEvent, string[] shaderTags, RenderQueueType renderQueueType, int layerMask, RenderObjects.CustomCameraSettings cameraSettings)
			: this(profileId.GetType().Name, renderPassEvent, shaderTags, renderQueueType, layerMask, cameraSettings)
		{
			m_ProfilingSampler = global::UnityEngine.Rendering.ProfilingSampler.Get(profileId);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, (renderQueueType != RenderQueueType.Transparent) ? renderingData.cameraData.defaultOpaqueSortFlags : global::UnityEngine.Rendering.SortingCriteria.CommonTransparent);
			drawingSettings.overrideMaterial = overrideMaterial;
			drawingSettings.overrideMaterialPassIndex = overrideMaterialPassIndex;
			drawingSettings.overrideShader = overrideShader;
			drawingSettings.overrideShaderPassIndex = overrideShaderPassIndex;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			float width = ((global::UnityEngine.Rect)renderingData.cameraData.pixelRect).width;
			float height = ((global::UnityEngine.Rect)renderingData.cameraData.pixelRect).height;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				if (m_CameraSettings.overrideCamera)
				{
					if (((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.enabled)
					{
						global::UnityEngine.Debug.LogWarning("RenderObjects pass is configured to override camera matrices. While rendering in stereo camera matrices cannot be overridden.");
					}
					else
					{
						global::UnityEngine.Matrix4x4 gPUProjectionMatrix = global::UnityEngine.GL.GetGPUProjectionMatrix(global::UnityEngine.Matrix4x4.Perspective(m_CameraSettings.cameraFieldOfView, width / height, camera.nearClipPlane, camera.farClipPlane), renderingData.cameraData.IsCameraProjectionMatrixFlipped());
						global::UnityEngine.Matrix4x4 viewMatrix = renderingData.cameraData.GetViewMatrix();
						global::UnityEngine.Vector4 column = viewMatrix.GetColumn(3);
						RenderObjects.CustomCameraSettings cameraSettings = m_CameraSettings;
						float x = cameraSettings.offset.x;
						float y = cameraSettings.offset.y;
						float z = cameraSettings.offset.z;
						float w = cameraSettings.offset.w;
						viewMatrix.SetColumn(3, new global::UnityEngine.Vector4
						{
							x = column.x + x,
							y = column.y + y,
							z = column.z + z,
							w = column.w + w
						});
						global::UnityEngine.Rendering.Universal.RenderingUtils.SetViewAndProjectionMatrices(commandBuffer, viewMatrix, gPUProjectionMatrix, setInverseMatrices: false);
					}
				}
				global::UnityEngine.Rendering.Universal.DebugHandler activeDebugHandler = global::UnityEngine.Rendering.Universal.ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
				if (activeDebugHandler != null)
				{
					activeDebugHandler.DrawWithDebugRenderState(func: delegate(global::UnityEngine.Rendering.ScriptableRenderContext ctx, ref global::UnityEngine.Rendering.Universal.RenderingData data, ref global::UnityEngine.Rendering.DrawingSettings ds, ref global::UnityEngine.Rendering.FilteringSettings fs, ref global::UnityEngine.Rendering.RenderStateBlock rsb)
					{
						((global::UnityEngine.Rendering.ScriptableRenderContext)ctx).DrawRenderers(data.cullResults, ref ds, ref fs, ref rsb);
					}, context: context, cmd: commandBuffer, renderingData: ref renderingData, drawingSettings: ref drawingSettings, filteringSettings: ref m_FilteringSettings, renderStateBlock: ref m_RenderStateBlock);
				}
				else
				{
					global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
					scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
					scriptableRenderContext.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings, ref m_RenderStateBlock);
				}
				RenderObjects.CustomCameraSettings cameraSettings2 = m_CameraSettings;
				if (cameraSettings2.overrideCamera && cameraSettings2.restoreCamera && !((global::UnityEngine.Rendering.Universal.CameraData)renderingData.cameraData).xr.enabled)
				{
					global::UnityEngine.Rendering.Universal.RenderingUtils.SetViewAndProjectionMatrices(commandBuffer, renderingData.cameraData.GetViewMatrix(), renderingData.cameraData.GetGPUProjectionMatrix(), setInverseMatrices: false);
				}
			}
		}

		internal override void RecordRenderGraph(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer = renderingData.cameraData.renderer;
			if (renderer != null && !(renderer is global::UnityEngine.Rendering.Universal.UniversalRenderer))
			{
				throw new global::System.InvalidCastException();
			}
			global::UnityEngine.Rendering.Universal.UniversalRenderer universalRenderer = renderer as global::UnityEngine.Rendering.Universal.UniversalRenderer;
			renderGraphBuilder = renderGraph.AddRenderPass<PassData>("Render Objects Pass", out var passData, m_ProfilingSampler);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle activeRenderGraphColor = global::UnityEngine.Rendering.Universal.UniversalRenderer.m_ActiveRenderGraphColor;
			try
			{
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle = renderGraphBuilder.UseColorBuffer(in activeRenderGraphColor, 0);
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle2 = renderGraphBuilder.UseDepthBuffer(in global::UnityEngine.Rendering.Universal.UniversalRenderer.m_ActiveRenderGraphDepth, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Write);
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle3 = renderGraphBuilder.ReadTexture(in universalRenderer.frameResources.mainShadowsTexture);
				renderGraphBuilder.AllowPassCulling(value: false);
				passData.pass = this;
				global::UnityEngine.Rendering.Universal.RenderingData renderingData2 = renderingData;
				passData.renderingData = renderingData2;
				renderGraphBuilder.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext rgContext) =>
				{
					data.pass.Execute(rgContext.renderContext, ref data.renderingData);
				});
			}
			finally
			{
				renderGraphBuilder.Dispose();
			}
		}
	}
}
