using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace UnityEngine.Rendering.Universal
{
	internal class DebugHandler : global::UnityEngine.Rendering.IDebugDisplaySettingsQuery
	{
		private class DebugRenderPassEnumerable : global::System.Collections.Generic.IEnumerable<global::UnityEngine.Rendering.Universal.DebugRenderSetup>, global::System.Collections.IEnumerable
		{
			private class Enumerator : global::System.Collections.Generic.IEnumerator<global::UnityEngine.Rendering.Universal.DebugRenderSetup>, global::System.Collections.IEnumerator, global::System.IDisposable
			{
				private readonly DebugHandler m_DebugHandler;

				private readonly global::UnityEngine.Rendering.ScriptableRenderContext m_Context;

				private readonly global::UnityEngine.Rendering.CommandBuffer m_CommandBuffer;

				private readonly global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

				private int m_NumIterations;

				private int m_Index;

				public DebugRenderSetup Current { get; private set; }

				object global::System.Collections.IEnumerator.Current => Current;

				public Enumerator(DebugHandler debugHandler, global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer commandBuffer, global::UnityEngine.Rendering.FilteringSettings filteringSettings)
				{
					DebugSceneOverrideMode sceneOverrideMode = debugHandler.m_DebugDisplaySettings.renderingSettings.sceneOverrideMode;
					m_DebugHandler = debugHandler;
					m_CommandBuffer = commandBuffer;
					m_Context = context;
					m_FilteringSettings = filteringSettings;
					m_NumIterations = (((uint)(sceneOverrideMode + -3) >= 2u) ? 1 : 2);
					m_Index = -1;
				}

				public bool MoveNext()
				{
					Current?.End();
					int numIterations = m_NumIterations;
					int index = m_Index;
					m_Index = index + 1;
					if (index + 1 < numIterations)
					{
						Current = new DebugRenderSetup(filteringSettings: m_FilteringSettings, debugHandler: m_DebugHandler, context: m_Context, commandBuffer: m_CommandBuffer, index: index + 1);
					}
					return index + 1 < numIterations;
				}

				public void Reset()
				{
					DebugRenderSetup debugRenderSetup = Current;
					if (debugRenderSetup != null)
					{
						debugRenderSetup.End();
						Current = null;
					}
					m_Index = -1;
				}

				public void Dispose()
				{
					Current?.End();
				}
			}

			private readonly DebugHandler m_DebugHandler;

			private readonly global::UnityEngine.Rendering.ScriptableRenderContext m_Context;

			private readonly global::UnityEngine.Rendering.CommandBuffer m_CommandBuffer;

			private readonly global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

			public DebugRenderPassEnumerable(DebugHandler debugHandler, global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer commandBuffer, global::UnityEngine.Rendering.FilteringSettings filteringSettings)
			{
				m_DebugHandler = debugHandler;
				m_CommandBuffer = commandBuffer;
				m_Context = context;
				m_FilteringSettings = filteringSettings;
			}

			public global::System.Collections.Generic.IEnumerator<global::UnityEngine.Rendering.Universal.DebugRenderSetup> GetEnumerator()
			{
				return new Enumerator(filteringSettings: m_FilteringSettings, debugHandler: m_DebugHandler, context: m_Context, commandBuffer: m_CommandBuffer);
			}

			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}
		}

		internal delegate void DrawFunction(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData, ref global::UnityEngine.Rendering.DrawingSettings drawingSettings, ref global::UnityEngine.Rendering.FilteringSettings filteringSettings, ref global::UnityEngine.Rendering.RenderStateBlock renderStateBlock);

		private static readonly int k_DebugColorInvalidModePropertyId = global::UnityEngine.Shader.PropertyToID("_DebugColorInvalidMode");

		private static readonly int k_DebugColorPropertyId = global::UnityEngine.Shader.PropertyToID("_DebugColor");

		private static readonly int k_DebugTexturePropertyId = global::UnityEngine.Shader.PropertyToID("_DebugTexture");

		private static readonly int k_DebugTextureNoStereoPropertyId = global::UnityEngine.Shader.PropertyToID("_DebugTextureNoStereo");

		private static readonly int k_DebugTextureDisplayRect = global::UnityEngine.Shader.PropertyToID("_DebugTextureDisplayRect");

		private static readonly int k_DebugRenderTargetSupportsStereo = global::UnityEngine.Shader.PropertyToID("_DebugRenderTargetSupportsStereo");

		private static readonly int k_DebugMaterialModeId = global::UnityEngine.Shader.PropertyToID("_DebugMaterialMode");

		private static readonly int k_DebugVertexAttributeModeId = global::UnityEngine.Shader.PropertyToID("_DebugVertexAttributeMode");

		private static readonly int k_DebugMaterialValidationModeId = global::UnityEngine.Shader.PropertyToID("_DebugMaterialValidationMode");

		private static readonly int k_DebugMipInfoModeId = global::UnityEngine.Shader.PropertyToID("_DebugMipInfoMode");

		private static readonly int k_DebugSceneOverrideModeId = global::UnityEngine.Shader.PropertyToID("_DebugSceneOverrideMode");

		private static readonly int k_DebugFullScreenModeId = global::UnityEngine.Shader.PropertyToID("_DebugFullScreenMode");

		private static readonly int k_DebugValidationModeId = global::UnityEngine.Shader.PropertyToID("_DebugValidationMode");

		private static readonly int k_DebugValidateBelowMinThresholdColorPropertyId = global::UnityEngine.Shader.PropertyToID("_DebugValidateBelowMinThresholdColor");

		private static readonly int k_DebugValidateAboveMaxThresholdColorPropertyId = global::UnityEngine.Shader.PropertyToID("_DebugValidateAboveMaxThresholdColor");

		private static readonly int k_DebugMaxPixelCost = global::UnityEngine.Shader.PropertyToID("_DebugMaxPixelCost");

		private static readonly int k_DebugLightingModeId = global::UnityEngine.Shader.PropertyToID("_DebugLightingMode");

		private static readonly int k_DebugLightingFeatureFlagsId = global::UnityEngine.Shader.PropertyToID("_DebugLightingFeatureFlags");

		private static readonly int k_DebugValidateAlbedoMinLuminanceId = global::UnityEngine.Shader.PropertyToID("_DebugValidateAlbedoMinLuminance");

		private static readonly int k_DebugValidateAlbedoMaxLuminanceId = global::UnityEngine.Shader.PropertyToID("_DebugValidateAlbedoMaxLuminance");

		private static readonly int k_DebugValidateAlbedoSaturationToleranceId = global::UnityEngine.Shader.PropertyToID("_DebugValidateAlbedoSaturationTolerance");

		private static readonly int k_DebugValidateAlbedoHueToleranceId = global::UnityEngine.Shader.PropertyToID("_DebugValidateAlbedoHueTolerance");

		private static readonly int k_DebugValidateAlbedoCompareColorId = global::UnityEngine.Shader.PropertyToID("_DebugValidateAlbedoCompareColor");

		private static readonly int k_DebugValidateMetallicMinValueId = global::UnityEngine.Shader.PropertyToID("_DebugValidateMetallicMinValue");

		private static readonly int k_DebugValidateMetallicMaxValueId = global::UnityEngine.Shader.PropertyToID("_DebugValidateMetallicMaxValue");

		private static readonly int k_ValidationChannelsId = global::UnityEngine.Shader.PropertyToID("_ValidationChannels");

		private static readonly int k_RangeMinimumId = global::UnityEngine.Shader.PropertyToID("_RangeMinimum");

		private static readonly int k_RangeMaximumId = global::UnityEngine.Shader.PropertyToID("_RangeMaximum");

		private readonly global::UnityEngine.Material m_ReplacementMaterial;

		private readonly global::UnityEngine.Material m_HDRDebugViewMaterial;

		private HDRDebugViewPass m_HDRDebugViewPass;

		private global::UnityEngine.Rendering.RTHandle m_DebugScreenColorHandle;

		private global::UnityEngine.Rendering.RTHandle m_DebugScreenDepthHandle;

		private bool m_HasDebugRenderTarget;

		private bool m_DebugRenderTargetSupportsStereo;

		private global::UnityEngine.Vector4 m_DebugRenderTargetPixelRect;

		private global::UnityEngine.Rendering.RenderTargetIdentifier m_DebugRenderTargetIdentifier;

		private readonly UniversalRenderPipelineDebugDisplaySettings m_DebugDisplaySettings;

		private DebugDisplaySettingsLighting LightingSettings => m_DebugDisplaySettings.lightingSettings;

		private DebugDisplaySettingsMaterial MaterialSettings => m_DebugDisplaySettings.materialSettings;

		private DebugDisplaySettingsRendering RenderingSettings => m_DebugDisplaySettings.renderingSettings;

		public bool AreAnySettingsActive => m_DebugDisplaySettings.AreAnySettingsActive;

		public bool IsPostProcessingAllowed => m_DebugDisplaySettings.IsPostProcessingAllowed;

		public bool IsLightingActive => m_DebugDisplaySettings.IsLightingActive;

		internal bool IsActiveModeUnsupportedForDeferred
		{
			get
			{
				UniversalRenderPipelineDebugDisplaySettings debugDisplaySettings = m_DebugDisplaySettings;
				DebugDisplaySettingsLighting lightingSettings = debugDisplaySettings.lightingSettings;
				if (lightingSettings.lightingDebugMode == DebugLightingMode.None)
				{
					if (lightingSettings.lightingFeatureFlags != DebugLightingFeatureFlags.None)
					{
						return true;
					}
					if (debugDisplaySettings.renderingSettings.sceneOverrideMode != DebugSceneOverrideMode.None)
					{
						return true;
					}
					DebugDisplaySettingsMaterial materialSettings = debugDisplaySettings.materialSettings;
					if (materialSettings.materialDebugMode != DebugMaterialMode.None)
					{
						return true;
					}
					if (materialSettings.vertexAttributeDebugMode != DebugVertexAttributeMode.None)
					{
						return true;
					}
					return materialSettings.materialValidationMode != DebugMaterialValidationMode.None;
				}
				return true;
			}
		}

		internal global::UnityEngine.Material ReplacementMaterial => m_ReplacementMaterial;

		internal UniversalRenderPipelineDebugDisplaySettings DebugDisplaySettings => m_DebugDisplaySettings;

		internal ref global::UnityEngine.Rendering.RTHandle DebugScreenColorHandle => ref m_DebugScreenColorHandle;

		internal ref global::UnityEngine.Rendering.RTHandle DebugScreenDepthHandle => ref m_DebugScreenDepthHandle;

		internal HDRDebugViewPass hdrDebugViewPass => m_HDRDebugViewPass;

		internal bool IsScreenClearNeeded
		{
			get
			{
				UniversalRenderPipelineDebugDisplaySettings debugDisplaySettings = m_DebugDisplaySettings;
				global::UnityEngine.Color color = new global::UnityEngine.Color
				{
					a = 1f
				};
				return debugDisplaySettings.TryGetScreenClearColor(ref color);
			}
		}

		internal bool IsRenderPassSupported => (uint)m_DebugDisplaySettings.renderingSettings.sceneOverrideMode < 2u;

		public bool TryGetScreenClearColor(ref global::UnityEngine.Color color)
		{
			return m_DebugDisplaySettings.TryGetScreenClearColor(ref color);
		}

		internal bool HDRDebugViewIsActive(ref CameraData cameraData)
		{
			if (m_DebugDisplaySettings.lightingSettings.hdrDebugMode != HDRDebugMode.None)
			{
				return cameraData.resolveFinalTarget;
			}
			return false;
		}

		internal bool WriteToDebugScreenTexture(ref CameraData cameraData)
		{
			return HDRDebugViewIsActive(ref cameraData);
		}

		internal DebugHandler(ScriptableRendererData scriptableRendererData)
		{
			ScriptableRendererData.DebugShaderResources debugShaders = scriptableRendererData.debugShaders;
			global::UnityEngine.Shader debugReplacementPS = debugShaders.debugReplacementPS;
			global::UnityEngine.Shader hdrDebugViewPS = debugShaders.hdrDebugViewPS;
			m_DebugDisplaySettings = global::UnityEngine.Rendering.DebugDisplaySettings<global::UnityEngine.Rendering.Universal.UniversalRenderPipelineDebugDisplaySettings>.Instance;
			m_ReplacementMaterial = ((!(debugReplacementPS == null)) ? global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(debugReplacementPS) : null);
			m_HDRDebugViewMaterial = ((!(hdrDebugViewPS == null)) ? global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(hdrDebugViewPS) : null);
			m_HDRDebugViewPass = new HDRDebugViewPass(m_HDRDebugViewMaterial);
		}

		public void Dispose()
		{
			m_HDRDebugViewPass.Dispose();
			m_DebugScreenColorHandle?.Release();
			m_DebugScreenDepthHandle?.Release();
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_HDRDebugViewMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_ReplacementMaterial);
		}

		internal bool IsActiveForCamera(ref CameraData cameraData)
		{
			if (cameraData.isPreviewCamera)
			{
				return false;
			}
			return m_DebugDisplaySettings.AreAnySettingsActive;
		}

		internal bool TryGetFullscreenDebugMode(out DebugFullScreenMode debugFullScreenMode)
		{
			int textureHeightPercent;
			return TryGetFullscreenDebugMode(out debugFullScreenMode, out textureHeightPercent);
		}

		internal bool TryGetFullscreenDebugMode(out DebugFullScreenMode debugFullScreenMode, out int textureHeightPercent)
		{
			DebugDisplaySettingsRendering renderingSettings = m_DebugDisplaySettings.renderingSettings;
			debugFullScreenMode = renderingSettings.fullScreenDebugMode;
			textureHeightPercent = renderingSettings.fullScreenDebugModeOutputSizeScreenPercent;
			return debugFullScreenMode != DebugFullScreenMode.None;
		}

		internal static void ConfigureColorDescriptorForDebugScreen(ref global::UnityEngine.RenderTextureDescriptor descriptor, int cameraWidth, int cameraHeight)
		{
			descriptor.width = cameraWidth;
			descriptor.height = cameraHeight;
			descriptor.useMipMap = false;
			descriptor.autoGenerateMips = false;
			descriptor.useDynamicScale = true;
			descriptor.depthBufferBits = 0;
		}

		internal static void ConfigureDepthDescriptorForDebugScreen(ref global::UnityEngine.RenderTextureDescriptor descriptor, int depthBufferBits, int cameraWidth, int cameraHeight)
		{
			descriptor.width = cameraWidth;
			descriptor.height = cameraHeight;
			descriptor.useMipMap = false;
			descriptor.autoGenerateMips = false;
			descriptor.useDynamicScale = true;
			descriptor.depthBufferBits = depthBufferBits;
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		[global::System.Diagnostics.ConditionalAttribute("DEVELOPMENT_BUILD")]
		internal void SetupShaderProperties(global::UnityEngine.Rendering.CommandBuffer cmd, int passIndex = 0)
		{
			if (m_DebugDisplaySettings.lightingSettings.lightingDebugMode == DebugLightingMode.ShadowCascades)
			{
				cmd.EnableShaderKeyword("_DEBUG_ENVIRONMENTREFLECTIONS_OFF");
			}
			else
			{
				cmd.DisableShaderKeyword("_DEBUG_ENVIRONMENTREFLECTIONS_OFF");
			}
			DebugDisplaySettingsRendering renderingSettings = m_DebugDisplaySettings.renderingSettings;
			DebugSceneOverrideMode sceneOverrideMode = renderingSettings.sceneOverrideMode;
			if ((uint)(sceneOverrideMode + -1) <= 3u)
			{
				switch (sceneOverrideMode + -1)
				{
				case DebugSceneOverrideMode.SolidWireframe:
					switch (passIndex)
					{
					case 0:
						cmd.DisableShaderKeyword("DEBUG_DISPLAY");
						break;
					case 1:
						cmd.SetGlobalColor(k_DebugColorPropertyId, new global::UnityEngine.Color
						{
							a = 1f
						});
						cmd.EnableShaderKeyword("DEBUG_DISPLAY");
						break;
					}
					break;
				case DebugSceneOverrideMode.Wireframe:
				{
					int nameID = k_DebugColorPropertyId;
					float num = ((passIndex != 0) ? 0f : 1f);
					float num2 = ((passIndex != 0) ? 0f : 1f);
					float b = ((passIndex != 0) ? 0f : 1f);
					float g = num2;
					float r = num;
					cmd.SetGlobalColor(nameID, new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = 1f
					});
					break;
				}
				case DebugSceneOverrideMode.Overdraw:
				{
					int nameID = k_DebugColorPropertyId;
					float r = 0f;
					float g = 0f;
					float b = 0f;
					cmd.SetGlobalColor(nameID, new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = 1f
					});
					break;
				}
				default:
				{
					int maxOverdrawCount = renderingSettings.maxOverdrawCount;
					int nameID = k_DebugColorPropertyId;
					float r = 1f / (float)maxOverdrawCount;
					float g = 1f / (float)maxOverdrawCount;
					float b = 1f / (float)maxOverdrawCount;
					cmd.SetGlobalColor(nameID, new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = 1f
					});
					break;
				}
				}
			}
			switch (m_DebugDisplaySettings.materialSettings.materialValidationMode)
			{
			case DebugMaterialValidationMode.Albedo:
			{
				cmd.SetGlobalFloat(value: m_DebugDisplaySettings.materialSettings.albedoMinLuminance, nameID: k_DebugValidateAlbedoMinLuminanceId);
				cmd.SetGlobalFloat(value: m_DebugDisplaySettings.materialSettings.albedoMaxLuminance, nameID: k_DebugValidateAlbedoMaxLuminanceId);
				DebugDisplaySettingsMaterial materialSettings = m_DebugDisplaySettings.materialSettings;
				cmd.SetGlobalFloat(k_DebugValidateAlbedoSaturationToleranceId, (materialSettings.albedoValidationPreset == DebugDisplaySettingsMaterial.AlbedoDebugValidationPreset.DefaultLuminance) ? 1f : materialSettings.albedoSaturationTolerance);
				DebugDisplaySettingsMaterial materialSettings2 = m_DebugDisplaySettings.materialSettings;
				cmd.SetGlobalFloat(k_DebugValidateAlbedoHueToleranceId, (materialSettings2.albedoValidationPreset == DebugDisplaySettingsMaterial.AlbedoDebugValidationPreset.DefaultLuminance) ? 1f : materialSettings2.albedoHueTolerance);
				DebugDisplaySettingsMaterial materialSettings3 = m_DebugDisplaySettings.materialSettings;
				float r2 = materialSettings3.albedoCompareColor.r;
				float g2 = materialSettings3.albedoCompareColor.g;
				float b2 = materialSettings3.albedoCompareColor.b;
				float a = materialSettings3.albedoCompareColor.a;
				int nameID2 = k_DebugValidateAlbedoCompareColorId;
				float r3 = global::UnityEngine.Mathf.GammaToLinearSpace(r2);
				float g3 = global::UnityEngine.Mathf.GammaToLinearSpace(g2);
				float b3 = global::UnityEngine.Mathf.GammaToLinearSpace(b2);
				cmd.SetGlobalColor(nameID2, new global::UnityEngine.Color
				{
					r = r3,
					g = g3,
					b = b3,
					a = a
				});
				break;
			}
			case DebugMaterialValidationMode.Metallic:
				cmd.SetGlobalFloat(value: m_DebugDisplaySettings.materialSettings.metallicMinValue, nameID: k_DebugValidateMetallicMinValueId);
				cmd.SetGlobalFloat(value: m_DebugDisplaySettings.materialSettings.metallicMaxValue, nameID: k_DebugValidateMetallicMaxValueId);
				break;
			}
		}

		internal void SetDebugRenderTarget(global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier, global::UnityEngine.Rect displayRect, bool supportsStereo)
		{
			m_HasDebugRenderTarget = true;
			m_DebugRenderTargetSupportsStereo = supportsStereo;
			m_DebugRenderTargetPixelRect = new global::UnityEngine.Vector4
			{
				x = displayRect.x,
				y = displayRect.y,
				z = displayRect.width,
				w = displayRect.height
			};
			m_DebugRenderTargetIdentifier = renderTargetIdentifier;
		}

		internal void ResetDebugRenderTarget()
		{
			m_HasDebugRenderTarget = false;
		}

		[global::System.Diagnostics.ConditionalAttribute("DEVELOPMENT_BUILD")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		internal void UpdateShaderGlobalPropertiesForFinalValidationPass(global::UnityEngine.Rendering.CommandBuffer cmd, ref CameraData cameraData, bool isFinalPass)
		{
			if (isFinalPass)
			{
				if (!cameraData.resolveFinalTarget)
				{
					cmd.DisableShaderKeyword("DEBUG_DISPLAY");
					return;
				}
				if (IsActiveForCamera(ref cameraData))
				{
					cmd.EnableShaderKeyword("DEBUG_DISPLAY");
				}
				else
				{
					cmd.DisableShaderKeyword("DEBUG_DISPLAY");
				}
				if (m_HasDebugRenderTarget)
				{
					bool debugRenderTargetSupportsStereo = m_DebugRenderTargetSupportsStereo;
					cmd.SetGlobalTexture(debugRenderTargetSupportsStereo ? k_DebugTexturePropertyId : k_DebugTextureNoStereoPropertyId, m_DebugRenderTargetIdentifier);
					cmd.SetGlobalVector(k_DebugTextureDisplayRect, m_DebugRenderTargetPixelRect);
					cmd.SetGlobalInteger(k_DebugRenderTargetSupportsStereo, m_DebugRenderTargetSupportsStereo ? 1 : 0);
				}
				DebugDisplaySettingsRendering renderingSettings = m_DebugDisplaySettings.renderingSettings;
				if (renderingSettings.validationMode == DebugValidationMode.HighlightOutsideOfRange)
				{
					cmd.SetGlobalInteger(value: (int)renderingSettings.validationChannels, nameID: k_ValidationChannelsId);
					cmd.SetGlobalFloat(value: renderingSettings.validationRangeMin, nameID: k_RangeMinimumId);
					cmd.SetGlobalFloat(value: renderingSettings.validationRangeMax, nameID: k_RangeMaximumId);
				}
			}
			else
			{
				cmd.DisableShaderKeyword("DEBUG_DISPLAY");
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		[global::System.Diagnostics.ConditionalAttribute("DEVELOPMENT_BUILD")]
		internal void Setup(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			CameraData cameraData = renderingData.cameraData;
			if (IsActiveForCamera(ref cameraData))
			{
				commandBuffer.EnableShaderKeyword("DEBUG_DISPLAY");
				commandBuffer.SetGlobalFloat(k_DebugMaterialModeId, (float)m_DebugDisplaySettings.materialSettings.materialDebugMode);
				commandBuffer.SetGlobalFloat(k_DebugVertexAttributeModeId, (float)m_DebugDisplaySettings.materialSettings.vertexAttributeDebugMode);
				commandBuffer.SetGlobalInteger(value: (int)m_DebugDisplaySettings.materialSettings.materialValidationMode, nameID: k_DebugMaterialValidationModeId);
				commandBuffer.SetGlobalInteger(value: (int)m_DebugDisplaySettings.renderingSettings.mipInfoMode, nameID: k_DebugMipInfoModeId);
				commandBuffer.SetGlobalInteger(value: (int)m_DebugDisplaySettings.renderingSettings.sceneOverrideMode, nameID: k_DebugSceneOverrideModeId);
				commandBuffer.SetGlobalInteger(value: (int)m_DebugDisplaySettings.renderingSettings.fullScreenDebugMode, nameID: k_DebugFullScreenModeId);
				commandBuffer.SetGlobalInteger(value: m_DebugDisplaySettings.renderingSettings.maxOverdrawCount, nameID: k_DebugMaxPixelCost);
				commandBuffer.SetGlobalInteger(value: (int)m_DebugDisplaySettings.renderingSettings.validationMode, nameID: k_DebugValidationModeId);
				commandBuffer.SetGlobalColor(k_DebugValidateBelowMinThresholdColorPropertyId, new global::UnityEngine.Color
				{
					r = 1f,
					a = 1f
				});
				commandBuffer.SetGlobalColor(k_DebugValidateAboveMaxThresholdColorPropertyId, new global::UnityEngine.Color
				{
					b = 1f,
					a = 1f
				});
				commandBuffer.SetGlobalFloat(k_DebugLightingModeId, (float)m_DebugDisplaySettings.lightingSettings.lightingDebugMode);
				commandBuffer.SetGlobalInteger(value: (int)m_DebugDisplaySettings.lightingSettings.lightingFeatureFlags, nameID: k_DebugLightingFeatureFlagsId);
				commandBuffer.SetGlobalColor(k_DebugColorInvalidModePropertyId, new global::UnityEngine.Color
				{
					r = 1f,
					a = 1f
				});
			}
			else
			{
				commandBuffer.DisableShaderKeyword("DEBUG_DISPLAY");
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
		}

		internal global::System.Collections.Generic.IEnumerable<global::UnityEngine.Rendering.Universal.DebugRenderSetup> CreateDebugRenderSetupEnumerable(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer commandBuffer, global::UnityEngine.Rendering.FilteringSettings filteringSettings)
		{
			return new DebugRenderPassEnumerable(this, context, commandBuffer, filteringSettings);
		}

		internal void DrawWithDebugRenderState(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData, ref global::UnityEngine.Rendering.DrawingSettings drawingSettings, ref global::UnityEngine.Rendering.FilteringSettings filteringSettings, ref global::UnityEngine.Rendering.RenderStateBlock renderStateBlock, DrawFunction func)
		{
			foreach (DebugRenderSetup item in CreateDebugRenderSetupEnumerable(context, cmd, filteringSettings))
			{
				global::UnityEngine.Rendering.DrawingSettings drawingSettings2 = item.CreateDrawingSettings(drawingSettings);
				global::UnityEngine.Rendering.RenderStateBlock renderStateBlock2 = item.GetRenderStateBlock(renderStateBlock);
				func(context, ref renderingData, ref drawingSettings2, ref filteringSettings, ref renderStateBlock2);
			}
		}
	}
}
