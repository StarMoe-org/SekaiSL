using System;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	internal sealed class MotionVectorRenderPass : ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle motionVectorColor;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle motionVectorDepth;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepth;

			internal RenderingData renderingData;

			internal global::UnityEngine.Material cameraMaterial;

			internal global::UnityEngine.Material objectMaterial;
		}

		private const string kPreviousViewProjectionNoJitter = "_PrevViewProjMatrix";

		private const string kViewProjectionNoJitter = "_NonJitteredViewProjMatrix";

		private const string kPreviousViewProjectionNoJitterStereo = "_PrevViewProjMatrixStereo";

		private const string kViewProjectionNoJitterStereo = "_NonJitteredViewProjMatrixStereo";

		internal const global::UnityEngine.Experimental.Rendering.GraphicsFormat k_TargetFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16_SFloat;

		private static readonly string[] s_ShaderTags = new string[1] { "MotionVectors" };

		private global::UnityEngine.Rendering.RTHandle m_Color;

		private global::UnityEngine.Rendering.RTHandle m_Depth;

		private readonly global::UnityEngine.Material m_CameraMaterial;

		private readonly global::UnityEngine.Material m_ObjectMaterial;

		private PassData m_PassData;

		internal MotionVectorRenderPass(global::UnityEngine.Material cameraMaterial, global::UnityEngine.Material objectMaterial)
		{
			renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
			m_CameraMaterial = cameraMaterial;
			m_ObjectMaterial = objectMaterial;
			m_PassData = new PassData();
			profilingSampler = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.MotionVectors);
			ConfigureInput(ScriptableRenderPassInput.Depth);
		}

		internal void Setup(global::UnityEngine.Rendering.RTHandle color, global::UnityEngine.Rendering.RTHandle depth)
		{
			m_Color = color;
			m_Depth = depth;
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			global::UnityEngine.Rendering.RTHandle color = m_Color;
			cmd.SetGlobalTexture(value: color.nameID, name: color.name);
			global::UnityEngine.Rendering.RTHandle depth = m_Depth;
			cmd.SetGlobalTexture(value: depth.nameID, name: depth.name);
			ConfigureTarget(m_Color, m_Depth);
			ConfigureClear(global::UnityEngine.Rendering.ClearFlag.Color | global::UnityEngine.Rendering.ClearFlag.Depth, new global::UnityEngine.Color
			{
				a = 1f
			});
			ConfigureDepthStoreAction(global::UnityEngine.Rendering.RenderBufferStoreAction.DontCare);
		}

		private static void ExecutePass(global::UnityEngine.Rendering.ScriptableRenderContext context, PassData passData, ref RenderingData renderingData)
		{
			global::UnityEngine.Material cameraMaterial = passData.cameraMaterial;
			global::UnityEngine.Material objectMaterial = passData.objectMaterial;
			if (cameraMaterial == null || objectMaterial == null)
			{
				return;
			}
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			if (!camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				return;
			}
			MotionVectorsPersistentData motionVectorsPersistentData = component.motionVectorsPersistentData;
			if (motionVectorsPersistentData == null || camera.cameraType == global::UnityEngine.CameraType.Preview)
			{
				return;
			}
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.MotionVectors);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				int xRMultiPassId = motionVectorsPersistentData.GetXRMultiPassId(ref renderingData.cameraData);
				global::UnityEngine.Rendering.ScriptableRenderContext context2 = context;
				context2.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				if (((CameraData)renderingData.cameraData).xr.enabled && ((CameraData)renderingData.cameraData).xr.singlePassEnabled)
				{
					commandBuffer.SetGlobalMatrixArray("_PrevViewProjMatrixStereo", motionVectorsPersistentData.previousViewProjectionStereo);
					commandBuffer.SetGlobalMatrixArray("_NonJitteredViewProjMatrixStereo", motionVectorsPersistentData.viewProjectionStereo);
				}
				else
				{
					global::UnityEngine.Matrix4x4[] previousViewProjectionStereo = motionVectorsPersistentData.previousViewProjectionStereo;
					int num = previousViewProjectionStereo.Length;
					commandBuffer.SetGlobalMatrix("_PrevViewProjMatrix", previousViewProjectionStereo[xRMultiPassId]);
					global::UnityEngine.Matrix4x4[] viewProjectionStereo = motionVectorsPersistentData.viewProjectionStereo;
					int num2 = viewProjectionStereo.Length;
					commandBuffer.SetGlobalMatrix("_NonJitteredViewProjMatrix", viewProjectionStereo[xRMultiPassId]);
				}
				camera.depthTextureMode |= global::UnityEngine.DepthTextureMode.Depth | global::UnityEngine.DepthTextureMode.MotionVectors;
				DrawCameraMotionVectors(context2, commandBuffer, ref renderingData, null, cameraMaterial);
				DrawObjectMotionVectors(context2, ref renderingData, camera, objectMaterial, commandBuffer);
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			m_PassData.cameraMaterial = m_CameraMaterial;
			m_PassData.objectMaterial = m_ObjectMaterial;
			ExecutePass(context, m_PassData, ref renderingData);
		}

		private static global::UnityEngine.Rendering.DrawingSettings GetDrawingSettings(ref RenderingData renderingData, global::UnityEngine.Material objectMaterial)
		{
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			global::UnityEngine.Rendering.SortingSettings sortingSettings = default;
			sortingSettings = new global::UnityEngine.Rendering.SortingSettings(camera);
			sortingSettings.criteria = global::UnityEngine.Rendering.SortingCriteria.CommonOpaque;
			global::UnityEngine.Rendering.ShaderTagId none = global::UnityEngine.Rendering.ShaderTagId.none;
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = default;
			drawingSettings = new global::UnityEngine.Rendering.DrawingSettings(none, sortingSettings);
			drawingSettings.perObjectData = global::UnityEngine.Rendering.PerObjectData.MotionVectors;
			drawingSettings.enableDynamicBatching = renderingData.supportsDynamicBatching;
			drawingSettings.enableInstancing = true;
			long num = 0L;
			int num2 = 0;
			while (num < s_ShaderTags.Length)
			{
				string name = s_ShaderTags[(nint)num];
				global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
				drawingSettings.SetShaderPassName(num2, new global::UnityEngine.Rendering.ShaderTagId(name));
				num++;
				num2++;
			}
			drawingSettings.fallbackMaterial = objectMaterial;
			return drawingSettings;
		}

		private static void DrawCameraMotionVectors(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData, global::UnityEngine.Camera camera, global::UnityEngine.Material cameraMaterial)
		{
			bool supportsFoveatedRendering = ((CameraData)renderingData.cameraData).xr.supportsFoveatedRendering;
			int num;
			if (supportsFoveatedRendering)
			{
				global::UnityEngine.Rendering.FoveatedRenderingCaps foveatedRenderingCaps = global::UnityEngine.Experimental.Rendering.XRSystem.foveatedRenderingCaps;
				cmd.SetFoveatedRenderingMode((global::UnityEngine.Rendering.FoveatedRenderingMode)((((uint)foveatedRenderingCaps >> 1) & 1) ^ 1));
				num = (((((uint)foveatedRenderingCaps >> 1) & 1) << 1 == 0) ? 1 : 0) & 1;
			}
			else
			{
				num = 1;
			}
			cmd.DrawProcedural(global::UnityEngine.Matrix4x4.identity, cameraMaterial, 0, global::UnityEngine.MeshTopology.Triangles, 3, 1);
			if (((supportsFoveatedRendering ? 1 : 0) & num) == 1)
			{
				cmd.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Disabled);
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(cmd);
			cmd.Clear();
		}

		private static void DrawObjectMotionVectors(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData, global::UnityEngine.Camera camera, global::UnityEngine.Material objectMaterial, global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			bool supportsFoveatedRendering = ((CameraData)renderingData.cameraData).xr.supportsFoveatedRendering;
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext;
			if (!supportsFoveatedRendering)
			{
				scriptableRenderContext = context;
			}
			else
			{
				cmd.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Enabled);
				scriptableRenderContext = context;
				scriptableRenderContext.ExecuteCommandBuffer(cmd);
				cmd.Clear();
			}
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = GetDrawingSettings(ref renderingData, objectMaterial);
			global::UnityEngine.Rendering.RenderQueueRange opaque = global::UnityEngine.Rendering.RenderQueueRange.opaque;
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange = null;
			renderQueueRange = opaque;
			int cullingMask = camera.cullingMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange, cullingMask);
			global::UnityEngine.Rendering.RenderStateBlock renderStateBlock = default;
			renderStateBlock = new global::UnityEngine.Rendering.RenderStateBlock(global::UnityEngine.Rendering.RenderStateMask.Nothing);
			scriptableRenderContext.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings, ref renderStateBlock);
			if (supportsFoveatedRendering)
			{
				cmd.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Disabled);
				scriptableRenderContext.ExecuteCommandBuffer(cmd);
				cmd.Clear();
			}
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, ref global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthTexture, in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle motionVectorColor, in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle motionVectorDepth, ref RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			PassData passData;
			using global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = renderGraph.AddRenderPass<PassData>("Motion Vector Pass", out passData, profilingSampler);
			renderGraphBuilder2.AllowPassCulling(value: false);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle motionVectorColor2 = renderGraphBuilder2.UseColorBuffer(in motionVectorColor, 0);
			passData.motionVectorColor = motionVectorColor2;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle motionVectorDepth2 = renderGraphBuilder2.UseDepthBuffer(in motionVectorDepth, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Write);
			passData.motionVectorDepth = motionVectorDepth2;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepth = renderGraphBuilder2.ReadTexture(in cameraDepthTexture);
			passData.cameraDepth = cameraDepth;
			RenderingData renderingData2 = renderingData;
			passData.renderingData = renderingData2;
			global::UnityEngine.Material cameraMaterial = m_CameraMaterial;
			passData.cameraMaterial = cameraMaterial;
			global::UnityEngine.Material objectMaterial = m_ObjectMaterial;
			passData.objectMaterial = objectMaterial;
			renderGraphBuilder2.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
			{
				if (data == null)
				{
					throw new global::System.NullReferenceException();
				}
				ExecutePass(context.renderContext, data, ref data.renderingData);
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = data.renderingData.commandBuffer;
				global::UnityEngine.Rendering.RenderTargetIdentifier value = data.motionVectorColor;
				if (commandBuffer == null)
				{
					throw new global::System.NullReferenceException();
				}
				commandBuffer.SetGlobalTexture("_MotionVectorTexture", value);
			});
		}
	}
}
