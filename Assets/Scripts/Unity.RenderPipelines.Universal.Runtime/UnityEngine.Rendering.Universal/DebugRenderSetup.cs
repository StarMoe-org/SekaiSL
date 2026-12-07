using System;

namespace UnityEngine.Rendering.Universal
{
	internal class DebugRenderSetup : global::System.IDisposable
	{
		private readonly DebugHandler m_DebugHandler;

		private readonly global::UnityEngine.Rendering.ScriptableRenderContext m_Context;

		private readonly global::UnityEngine.Rendering.CommandBuffer m_CommandBuffer;

		private readonly int m_Index;

		private readonly global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private DebugDisplaySettingsMaterial MaterialSettings => m_DebugHandler.DebugDisplaySettings.materialSettings;

		private DebugDisplaySettingsRendering RenderingSettings => m_DebugHandler.DebugDisplaySettings.renderingSettings;

		private DebugDisplaySettingsLighting LightingSettings => m_DebugHandler.DebugDisplaySettings.lightingSettings;

		private void Begin()
		{
			DebugSceneOverrideMode sceneOverrideMode = RenderingSettings.sceneOverrideMode;
			if (sceneOverrideMode != DebugSceneOverrideMode.Wireframe)
			{
				if ((uint)(sceneOverrideMode + -3) <= 1u && m_Index == 1)
				{
					m_Context.Submit();
					global::UnityEngine.GL.wireframe = true;
				}
			}
			else
			{
				m_Context.Submit();
				global::UnityEngine.GL.wireframe = true;
			}
			m_Context.ExecuteCommandBuffer(m_CommandBuffer);
			m_CommandBuffer.Clear();
		}

		internal void End()
		{
			DebugSceneOverrideMode sceneOverrideMode = RenderingSettings.sceneOverrideMode;
			if (sceneOverrideMode != DebugSceneOverrideMode.Wireframe)
			{
				if ((uint)(sceneOverrideMode + -3) < 2u && m_Index == 1)
				{
					m_Context.Submit();
					global::UnityEngine.GL.wireframe = false;
				}
			}
			else
			{
				m_Context.Submit();
				global::UnityEngine.GL.wireframe = false;
			}
		}

		internal DebugRenderSetup(DebugHandler debugHandler, global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer commandBuffer, int index, global::UnityEngine.Rendering.FilteringSettings filteringSettings)
		{
			m_DebugHandler = debugHandler;
			m_Context = context;
			m_CommandBuffer = commandBuffer;
			m_Index = index;
			m_FilteringSettings = filteringSettings;
			Begin();
		}

		internal global::UnityEngine.Rendering.DrawingSettings CreateDrawingSettings(global::UnityEngine.Rendering.DrawingSettings drawingSettings)
		{
			global::UnityEngine.Rendering.DrawingSettings result;
			if (MaterialSettings.vertexAttributeDebugMode != DebugVertexAttributeMode.None)
			{
				global::UnityEngine.Material replacementMaterial = m_DebugHandler.ReplacementMaterial;
				result = drawingSettings;
				result.overrideMaterial = replacementMaterial;
				result.overrideMaterialPassIndex = 0;
			}
			else
			{
				result = drawingSettings;
			}
			return result;
		}

		internal global::UnityEngine.Rendering.RenderStateBlock GetRenderStateBlock(global::UnityEngine.Rendering.RenderStateBlock renderStateBlock)
		{
			DebugSceneOverrideMode sceneOverrideMode = RenderingSettings.sceneOverrideMode;
			global::UnityEngine.Rendering.RenderStateBlock result;
			if (sceneOverrideMode == DebugSceneOverrideMode.Overdraw)
			{
				global::UnityEngine.Rendering.BlendMode blendMode = ((m_FilteringSettings.renderQueueRange == global::UnityEngine.Rendering.RenderQueueRange.opaque || m_FilteringSettings.renderQueueRange == global::UnityEngine.Rendering.RenderQueueRange.all) ? global::UnityEngine.Rendering.BlendMode.One : global::UnityEngine.Rendering.BlendMode.Zero);
				global::UnityEngine.Rendering.BlendMode blendMode2 = ((m_FilteringSettings.renderQueueRange == global::UnityEngine.Rendering.RenderQueueRange.transparent || m_FilteringSettings.renderQueueRange == global::UnityEngine.Rendering.RenderQueueRange.all) ? global::UnityEngine.Rendering.BlendMode.One : global::UnityEngine.Rendering.BlendMode.Zero);
				DebugOverdrawMode overdrawMode = m_DebugHandler.DebugDisplaySettings.renderingSettings.overdrawMode;
				global::UnityEngine.Rendering.BlendMode blendMode3;
				global::UnityEngine.Rendering.BlendMode blendMode4;
				switch (overdrawMode)
				{
				case DebugOverdrawMode.Opaque:
					blendMode3 = global::UnityEngine.Rendering.BlendMode.One;
					blendMode4 = (global::UnityEngine.Rendering.BlendMode)(((overdrawMode == DebugOverdrawMode.All) ? 1 : 0) & 1);
					break;
				default:
					blendMode3 = (global::UnityEngine.Rendering.BlendMode)(((overdrawMode == DebugOverdrawMode.All) ? 1 : 0) & 1);
					blendMode4 = (global::UnityEngine.Rendering.BlendMode)(((overdrawMode == DebugOverdrawMode.All) ? 1 : 0) & 1);
					break;
				case DebugOverdrawMode.Transparent:
					blendMode3 = (global::UnityEngine.Rendering.BlendMode)(((overdrawMode == DebugOverdrawMode.All) ? 1 : 0) & 1);
					blendMode4 = global::UnityEngine.Rendering.BlendMode.One;
					break;
				}
				global::UnityEngine.Rendering.RenderTargetBlendState renderTargetBlendState = default;
				renderTargetBlendState = new global::UnityEngine.Rendering.RenderTargetBlendState(global::UnityEngine.Rendering.ColorWriteMask.All, global::UnityEngine.Rendering.BlendMode.One, (blendMode4 & blendMode2) | (blendMode & blendMode3));
				global::UnityEngine.Rendering.BlendState blendState = new global::UnityEngine.Rendering.BlendState
				{
					blendState0 = renderTargetBlendState
				};
				result = renderStateBlock;
				result.blendState = blendState;
				result.mask = global::UnityEngine.Rendering.RenderStateMask.Blend;
			}
			else if ((uint)(sceneOverrideMode + -3) > 1u)
			{
				result = renderStateBlock;
			}
			else
			{
				if (m_Index != 1)
				{
					return renderStateBlock;
				}
				global::UnityEngine.Rendering.RasterState rasterState = default;
				rasterState = new global::UnityEngine.Rendering.RasterState(global::UnityEngine.Rendering.CullMode.Back, -1, -1f);
				result = renderStateBlock;
				result.rasterState = rasterState;
				result.mask = global::UnityEngine.Rendering.RenderStateMask.Raster;
			}
			return result;
		}

		public void Dispose()
		{
			End();
		}
	}
}
