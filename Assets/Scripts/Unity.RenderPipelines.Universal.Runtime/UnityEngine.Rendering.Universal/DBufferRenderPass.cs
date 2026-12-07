using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal class DBufferRenderPass : ScriptableRenderPass
	{
		private static string[] s_DBufferNames = new string[4] { "_DBufferTexture0", "_DBufferTexture1", "_DBufferTexture2", "_DBufferTexture3" };

		private static string s_DBufferDepthName = "DBufferDepth";

		private DecalDrawDBufferSystem m_DrawSystem;

		private DBufferSettings m_Settings;

		private global::UnityEngine.Material m_DBufferClear;

		private global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> m_ShaderTagIdList;

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler;

		private global::UnityEngine.Rendering.ProfilingSampler m_DBufferClearSampler;

		private bool m_DecalLayers;

		private global::UnityEngine.Rendering.RTHandle m_DBufferDepth;

		internal global::UnityEngine.Rendering.RTHandle[] dBufferColorHandles { get; private set; }

		internal global::UnityEngine.Rendering.RTHandle depthHandle { get; private set; }

		internal global::UnityEngine.Rendering.RTHandle dBufferDepth => m_DBufferDepth;

		public DBufferRenderPass(global::UnityEngine.Material dBufferClear, DBufferSettings settings, DecalDrawDBufferSystem drawSystem, bool decalLayers)
		{
			renderPassEvent = (RenderPassEvent)201;
			ConfigureInput(ScriptableRenderPassInput.Normal);
			m_DrawSystem = drawSystem;
			m_Settings = settings;
			m_DBufferClear = dBufferClear;
			m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("DBuffer Render");
			m_DBufferClearSampler = new global::UnityEngine.Rendering.ProfilingSampler("Clear");
			global::UnityEngine.Rendering.RenderQueueRange opaque = global::UnityEngine.Rendering.RenderQueueRange.opaque;
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange = null;
			renderQueueRange = opaque;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			m_FilteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange);
			m_DecalLayers = decalLayers;
			m_ShaderTagIdList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId>();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList = m_ShaderTagIdList;
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			shaderTagIdList.Add(new global::UnityEngine.Rendering.ShaderTagId("DBufferMesh"));
			dBufferColorHandles = new global::UnityEngine.Rendering.RTHandle[(int)(settings.surfaceData + 1)];
		}

		public void Dispose()
		{
			m_DBufferDepth?.Release();
			global::UnityEngine.Rendering.RTHandle[] array = dBufferColorHandles;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				array[(nint)num]?.Release();
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		public void Setup(in CameraData cameraData)
		{
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat = cameraData.cameraTargetDescriptor.depthStencilFormat;
			string name = s_DBufferDepthName;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
			renderTextureDescriptor.msaaSamples = 1;
			renderTextureDescriptor.depthStencilFormat = depthStencilFormat;
			bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_DBufferDepth, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, name);
			Setup(in cameraData, m_DBufferDepth);
		}

		public void Setup(in CameraData cameraData, global::UnityEngine.Rendering.RTHandle depthTextureHandle)
		{
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.graphicsFormat = ((global::UnityEngine.QualitySettings.activeColorSpace != global::UnityEngine.ColorSpace.Linear) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB);
			cameraTargetDescriptor.depthBufferBits = 0;
			global::UnityEngine.Rendering.RTHandle[] array = dBufferColorHandles;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			string name = s_DBufferNames[0];
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
			renderTextureDescriptor.msaaSamples = 1;
			bool flag = RenderingUtils.ReAllocateIfNeeded(ref array[0], (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, name);
			DBufferSettings settings = m_Settings;
			if ((uint)(settings.surfaceData + -1) <= 1u)
			{
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor2 = cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor2.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
				cameraTargetDescriptor2.depthBufferBits = 0;
				global::UnityEngine.Rendering.RTHandle[] array2 = dBufferColorHandles;
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				string name2 = s_DBufferNames[1];
				if (1u >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = cameraTargetDescriptor2;
				renderTextureDescriptor2.msaaSamples = 1;
				bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref array2[1], (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor2, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, name2);
				settings = m_Settings;
			}
			if (settings.surfaceData == DecalSurfaceData.AlbedoNormalMAOS)
			{
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor3 = cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor3.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
				cameraTargetDescriptor3.depthBufferBits = 0;
				global::UnityEngine.Rendering.RTHandle[] array3 = dBufferColorHandles;
				if (array3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				string name3 = s_DBufferNames[2];
				if (2u >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = cameraTargetDescriptor3;
				renderTextureDescriptor3.msaaSamples = 1;
				bool flag3 = RenderingUtils.ReAllocateIfNeeded(ref array3[2], (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor3, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, name3);
			}
			depthHandle = depthTextureHandle;
		}

		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData)
		{
			ConfigureTarget(dBufferColorHandles, depthHandle);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, renderingData.cameraData.defaultOpaqueSortFlags);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				global::UnityEngine.Rendering.RTHandle rTHandle = dBufferColorHandles[0];
				commandBuffer.SetGlobalTexture(value: rTHandle.nameID, name: rTHandle.name);
				DBufferSettings settings = m_Settings;
				if ((uint)(settings.surfaceData + -1) < 2u)
				{
					global::UnityEngine.Rendering.RTHandle rTHandle2 = dBufferColorHandles[1];
					commandBuffer.SetGlobalTexture(value: rTHandle2.nameID, name: rTHandle2.name);
					settings = m_Settings;
				}
				if (settings.surfaceData == DecalSurfaceData.AlbedoNormalMAOS)
				{
					global::UnityEngine.Rendering.RTHandle rTHandle3 = dBufferColorHandles[2];
					commandBuffer.SetGlobalTexture(value: rTHandle3.nameID, name: rTHandle3.name);
					settings = m_Settings;
				}
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DBUFFER_MRT1", settings.surfaceData == DecalSurfaceData.Albedo);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DBUFFER_MRT2", m_Settings.surfaceData == DecalSurfaceData.AlbedoNormal);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DBUFFER_MRT3", m_Settings.surfaceData == DecalSurfaceData.AlbedoNormalMAOS);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DECAL_LAYERS", m_DecalLayers);
				global::UnityEngine.Rendering.ProfilingSampler dBufferClearSampler = m_DBufferClearSampler;
				global::UnityEngine.Rendering.ProfilingScope profilingScope2 = default;
				using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, dBufferClearSampler))
				{
					global::UnityEngine.Rendering.Blitter.BlitTexture(commandBuffer, dBufferColorHandles[0], new global::UnityEngine.Vector4
					{
						x = 1f,
						y = 1f
					}, m_DBufferClear, 0);
				}
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				m_DrawSystem.Execute(commandBuffer);
				scriptableRenderContext.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings);
			}
		}

		public override void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (cmd != null)
			{
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DBUFFER_MRT1", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DBUFFER_MRT2", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DBUFFER_MRT3", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DECAL_LAYERS", state: false);
				return;
			}
			throw new global::System.ArgumentNullException("cmd");
		}
	}
}
