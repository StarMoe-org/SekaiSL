using System;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalGBufferRenderPass : ScriptableRenderPass
	{
		private global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> m_ShaderTagIdList;

		private DecalDrawGBufferSystem m_DrawSystem;

		private DecalScreenSpaceSettings m_Settings;

		private global::UnityEngine.Rendering.Universal.Internal.DeferredLights m_DeferredLights;

		private global::UnityEngine.Rendering.RTHandle[] m_GbufferAttachments;

		private bool m_DecalLayers;

		public DecalGBufferRenderPass(DecalScreenSpaceSettings settings, DecalDrawGBufferSystem drawSystem, bool decalLayers)
		{
			renderPassEvent = RenderPassEvent.AfterRenderingGbuffer;
			m_DrawSystem = drawSystem;
			m_Settings = settings;
			m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Decal GBuffer Render");
			global::UnityEngine.Rendering.RenderQueueRange opaque = global::UnityEngine.Rendering.RenderQueueRange.opaque;
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange = null;
			renderQueueRange = opaque;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange);
			m_DecalLayers = decalLayers;
			m_FilteringSettings = filteringSettings;
			m_ShaderTagIdList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId>();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList = m_ShaderTagIdList;
			string name = ((drawSystem == null) ? "DecalGBufferProjector" : "DecalGBufferMesh");
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			shaderTagIdList.Add(new global::UnityEngine.Rendering.ShaderTagId(name));
			m_GbufferAttachments = new global::UnityEngine.Rendering.RTHandle[4];
		}

		internal void Setup(global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights)
		{
			m_DeferredLights = deferredLights;
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights = m_DeferredLights;
			global::UnityEngine.Rendering.RTHandle[] gbufferAttachments = deferredLights.GbufferAttachments;
			if (gbufferAttachments.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] gbufferAttachments2 = m_GbufferAttachments;
			if (gbufferAttachments2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle = gbufferAttachments[0];
			bool useRenderPass = deferredLights.UseRenderPass;
			if (rTHandle != null)
			{
				object obj = rTHandle;
				if (((!gbufferAttachments2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			gbufferAttachments2[0] = rTHandle;
			global::UnityEngine.Rendering.RTHandle[] gbufferAttachments3 = m_DeferredLights.GbufferAttachments;
			if (1u >= (uint)gbufferAttachments3.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] gbufferAttachments4 = m_GbufferAttachments;
			if (gbufferAttachments4 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle2 = gbufferAttachments3[1];
			if (rTHandle2 != null)
			{
				object obj2 = rTHandle2;
				if (((!gbufferAttachments4.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			gbufferAttachments4[1] = rTHandle2;
			global::UnityEngine.Rendering.RTHandle[] gbufferAttachments5 = m_DeferredLights.GbufferAttachments;
			if (2u >= (uint)gbufferAttachments5.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] gbufferAttachments6 = m_GbufferAttachments;
			if (gbufferAttachments6 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle3 = gbufferAttachments5[2];
			if (rTHandle3 != null)
			{
				object obj3 = rTHandle3;
				if (((!gbufferAttachments6.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			gbufferAttachments6[2] = rTHandle3;
			global::UnityEngine.Rendering.RTHandle[] gbufferAttachments7 = m_DeferredLights.GbufferAttachments;
			if (3u >= (uint)gbufferAttachments7.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.RTHandle[] gbufferAttachments8 = m_GbufferAttachments;
			if (gbufferAttachments8 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.RTHandle rTHandle4 = gbufferAttachments7[3];
			if (rTHandle4 != null)
			{
				object obj4 = rTHandle4;
				if (((!gbufferAttachments8.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			gbufferAttachments8[3] = rTHandle4;
			if (useRenderPass)
			{
				global::UnityEngine.Rendering.RTHandle[] array;
				int num2;
				if (m_DecalLayers)
				{
					array = new global::UnityEngine.Rendering.RTHandle[2];
					global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights2 = m_DeferredLights;
					global::UnityEngine.Rendering.RTHandle[] gbufferAttachments9 = deferredLights2.GbufferAttachments;
					int gbufferDepthIndex = deferredLights2.GbufferDepthIndex;
					int num = gbufferAttachments9.Length;
					global::UnityEngine.Rendering.RTHandle rTHandle5 = gbufferAttachments9[gbufferDepthIndex];
					if (rTHandle5 != null && !(rTHandle5 is global::UnityEngine.Rendering.RTHandle))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = rTHandle5;
					global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights3 = m_DeferredLights;
					global::UnityEngine.Rendering.RTHandle rTHandle6 = deferredLights3.GbufferAttachments[deferredLights3.GBufferRenderingLayers];
					if (rTHandle6 != null)
					{
						if (!(rTHandle6 is global::UnityEngine.Rendering.RTHandle))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[1] = rTHandle6;
						num2 = 2;
					}
					else
					{
						array[1] = rTHandle6;
						num2 = 2;
					}
				}
				else
				{
					array = new global::UnityEngine.Rendering.RTHandle[1];
					global::UnityEngine.Rendering.Universal.Internal.DeferredLights deferredLights4 = m_DeferredLights;
					global::UnityEngine.Rendering.RTHandle[] gbufferAttachments10 = deferredLights4.GbufferAttachments;
					int gbufferDepthIndex2 = deferredLights4.GbufferDepthIndex;
					int num3 = gbufferAttachments10.Length;
					global::UnityEngine.Rendering.RTHandle rTHandle8 = gbufferAttachments10[gbufferDepthIndex2];
					if (rTHandle8 != null)
					{
						if (!(rTHandle8 is global::UnityEngine.Rendering.RTHandle))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = rTHandle8;
						num2 = 1;
					}
					else
					{
						array[0] = rTHandle8;
						num2 = 1;
					}
				}
				bool[] array2 = new bool[num2];
				array2[0] = true;
				m_InputAttachments = array;
				m_InputAttachmentIsTransient = array2;
			}
			ConfigureTarget(m_GbufferAttachments, m_DeferredLights.DepthAttachmentHandle);
			return;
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
				global::UnityEngine.Rendering.Universal.Internal.NormalReconstruction.SetupProperties(commandBuffer, in renderingData.cameraData);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DECAL_NORMAL_BLEND_LOW", m_Settings.normalBlend == DecalNormalBlend.Low);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DECAL_NORMAL_BLEND_MEDIUM", m_Settings.normalBlend == DecalNormalBlend.Medium);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DECAL_NORMAL_BLEND_HIGH", m_Settings.normalBlend == DecalNormalBlend.High);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_DECAL_LAYERS", m_DecalLayers);
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				m_DrawSystem?.Execute(commandBuffer);
				scriptableRenderContext.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings);
			}
		}

		public override void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (cmd != null)
			{
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DECAL_NORMAL_BLEND_LOW", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DECAL_NORMAL_BLEND_MEDIUM", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DECAL_NORMAL_BLEND_HIGH", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_DECAL_LAYERS", state: false);
				return;
			}
			throw new global::System.ArgumentNullException("cmd");
		}
	}
}
