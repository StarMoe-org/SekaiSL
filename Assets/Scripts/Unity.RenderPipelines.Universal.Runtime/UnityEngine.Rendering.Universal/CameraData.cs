using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	public struct CameraData
	{
		private global::UnityEngine.Matrix4x4 m_ViewMatrix;

		private global::UnityEngine.Matrix4x4 m_ProjectionMatrix;

		private global::UnityEngine.Matrix4x4 m_JitterMatrix;

		public global::UnityEngine.Camera camera;

		public CameraRenderType renderType;

		public global::UnityEngine.RenderTexture targetTexture;

		public global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor;

		internal global::UnityEngine.Rect pixelRect;

		internal bool useScreenCoordOverride;

		internal global::UnityEngine.Vector4 screenSizeOverride;

		internal global::UnityEngine.Vector4 screenCoordScaleBias;

		internal int pixelWidth;

		internal int pixelHeight;

		internal float aspectRatio;

		public float renderScale;

		internal ImageScalingMode imageScalingMode;

		internal ImageUpscalingFilter upscalingFilter;

		internal bool fsrOverrideSharpness;

		internal float fsrSharpness;

		internal HDRColorBufferPrecision hdrColorBufferPrecision;

		public bool clearDepth;

		public global::UnityEngine.CameraType cameraType;

		public bool isDefaultViewport;

		public bool isHdrEnabled;

		public bool allowHDROutput;

		public bool requiresDepthTexture;

		public bool requiresOpaqueTexture;

		public bool postProcessingRequiresDepthTexture;

		public bool xrRendering;

		internal bool stackLastCameraOutputToHDR;

		public global::UnityEngine.Rendering.SortingCriteria defaultOpaqueSortFlags;

		[global::System.ObsoleteAttribute("Please use xr.enabled instead.", true)]
		public bool isStereoEnabled;

		public float maxShadowDistance;

		public bool postProcessEnabled;

		internal bool stackAnyPostProcessingEnabled;

		public global::System.Collections.Generic.IEnumerator<global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer>> captureActions;

		public global::UnityEngine.LayerMask volumeLayerMask;

		public global::UnityEngine.Transform volumeTrigger;

		public bool isStopNaNEnabled;

		public bool isDitheringEnabled;

		public AntialiasingMode antialiasing;

		public AntialiasingQuality antialiasingQuality;

		public ScriptableRenderer renderer;

		public bool resolveFinalTarget;

		public global::UnityEngine.Vector3 worldSpaceCameraPos;

		public global::UnityEngine.Color backgroundColor;

		internal TaaPersistentData taaPersistentData;

		internal TemporalAA.Settings taaSettings;

		public global::UnityEngine.Camera baseCamera;

		internal bool requireSrgbConversion
		{
			get
			{
				if (xr.enabled)
				{
					if (!xr.renderTargetDesc.sRGB)
					{
						if (xr.renderTargetDesc.graphicsFormat != global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm)
						{
							if (xr.renderTargetDesc.graphicsFormat == global::UnityEngine.Experimental.Rendering.GraphicsFormat.B8G8R8A8_UNorm)
							{
								return global::UnityEngine.QualitySettings.activeColorSpace == global::UnityEngine.ColorSpace.Linear;
							}
							return false;
						}
						return global::UnityEngine.QualitySettings.activeColorSpace == global::UnityEngine.ColorSpace.Linear;
					}
					return false;
				}
				if (!(targetTexture == null))
				{
					return false;
				}
				return global::UnityEngine.Display.main.requiresSrgbBlitToBackbuffer;
			}
		}

		public bool isSceneViewCamera => cameraType == global::UnityEngine.CameraType.SceneView;

		public bool isPreviewCamera => cameraType == global::UnityEngine.CameraType.Preview;

		internal bool isRenderPassSupportedCamera
		{
			get
			{
				global::UnityEngine.CameraType cameraType = this.cameraType;
				return (cameraType == global::UnityEngine.CameraType.Game) | (cameraType == global::UnityEngine.CameraType.Reflection);
			}
		}

		internal bool resolveToScreen
		{
			get
			{
				if (targetTexture == null)
				{
					if (!resolveFinalTarget)
					{
						return false;
					}
					if (cameraType == global::UnityEngine.CameraType.Game)
					{
						return true;
					}
					return camera.cameraType == global::UnityEngine.CameraType.VR;
				}
				return false;
			}
		}

		public bool isHDROutputActive
		{
			get
			{
				bool flag = UniversalRenderPipeline.HDROutputForMainDisplayIsActive();
				if (xr.enabled)
				{
					if (!xr.isHDRDisplayOutputActive)
					{
						return false;
					}
				}
				else if (!flag)
				{
					return false;
				}
				if (!allowHDROutput)
				{
					return false;
				}
				return resolveToScreen;
			}
		}

		public global::UnityEngine.Rendering.HDROutputUtils.HDRDisplayInformation hdrDisplayInformation
		{
			get
			{
				global::UnityEngine.Rendering.HDROutputUtils.HDRDisplayInformation result;
				if (xr.enabled)
				{
					result = xr.hdrDisplayOutputInformation;
				}
				else
				{
					global::UnityEngine.HDROutputSettings main = global::UnityEngine.HDROutputSettings.main;
					int maxFullFrameToneMapLuminance = main.maxFullFrameToneMapLuminance;
					int maxToneMapLuminance = main.maxToneMapLuminance;
					int minToneMapLuminance = main.minToneMapLuminance;
					float paperWhiteNits = main.paperWhiteNits;
					result = default;
					result = new global::UnityEngine.Rendering.HDROutputUtils.HDRDisplayInformation(maxFullFrameToneMapLuminance, maxToneMapLuminance, minToneMapLuminance, paperWhiteNits);
				}
				return result;
			}
		}

		public global::UnityEngine.ColorGamut hdrDisplayColorGamut
		{
			get
			{
				if (xr.enabled)
				{
					return xr.hdrDisplayOutputColorGamut;
				}
				return global::UnityEngine.HDROutputSettings.main.displayColorGamut;
			}
		}

		public bool rendersOverlayUI
		{
			get
			{
				if (global::UnityEngine.Rendering.SupportedRenderingFeatures.active.rendersUIOverlay)
				{
					return resolveToScreen;
				}
				return false;
			}
		}

		public global::UnityEngine.Experimental.Rendering.XRPass xr { get; internal set; }

		internal XRPassUniversal xrUniversal
		{
			get
			{
				global::UnityEngine.Experimental.Rendering.XRPass xRPass = xr;
				if (xRPass != null)
				{
					if (!(xRPass is XRPassUniversal))
					{
						return null;
					}
					return xRPass as XRPassUniversal;
				}
				return null;
			}
		}

		internal bool resetHistory => taaSettings.resetHistoryFrames != 0;

		internal void SetViewAndProjectionMatrix(global::UnityEngine.Matrix4x4 viewMatrix, global::UnityEngine.Matrix4x4 projectionMatrix)
		{
			m_ViewMatrix = viewMatrix;
			m_ProjectionMatrix = projectionMatrix;
			m_JitterMatrix = global::UnityEngine.Matrix4x4.identity;
		}

		internal void SetViewProjectionAndJitterMatrix(global::UnityEngine.Matrix4x4 viewMatrix, global::UnityEngine.Matrix4x4 projectionMatrix, global::UnityEngine.Matrix4x4 jitterMatrix)
		{
			m_ViewMatrix = viewMatrix;
			m_ProjectionMatrix = projectionMatrix;
			m_JitterMatrix = jitterMatrix;
		}

		internal void PushBuiltinShaderConstantsXR(global::UnityEngine.Rendering.CommandBuffer cmd, bool renderIntoTexture)
		{
			if (!xr.enabled)
			{
				return;
			}
			cmd.SetViewProjectionMatrices(GetViewMatrix(), GetProjectionMatrix());
			if (xr.singlePassEnabled)
			{
				global::UnityEngine.Experimental.Rendering.XRPass xRPass = xr;
				for (int num = 0; num < xRPass.viewCount; num++)
				{
					global::UnityEngine.Experimental.Rendering.XRBuiltinShaderConstants.UpdateBuiltinShaderConstants(GetViewMatrix(num), GetProjectionMatrix(num), renderIntoTexture, num);
					xRPass = xr;
				}
				global::UnityEngine.Experimental.Rendering.XRBuiltinShaderConstants.SetBuiltinShaderConstants(cmd);
			}
			else
			{
				global::UnityEngine.Vector4 column = global::UnityEngine.Matrix4x4.Inverse(GetViewMatrix()).GetColumn(3);
				cmd.SetGlobalVector(ShaderPropertyId.worldSpaceCameraPos, new global::UnityEngine.Vector4
				{
					x = column.x,
					y = column.y,
					z = column.z
				});
			}
		}

		public global::UnityEngine.Matrix4x4 GetViewMatrix(int viewIndex = 0)
		{
			float m16;
			float m17;
			float m18;
			float m19;
			float m20;
			float m21;
			float m22;
			float m23;
			float m24;
			float m25;
			float m26;
			float m27;
			float m28;
			float m29;
			float m30;
			float m31;
			if (xr.enabled)
			{
				global::UnityEngine.Matrix4x4 viewMatrix = xr.GetViewMatrix(viewIndex);
				float m = viewMatrix.m00;
				float m2 = viewMatrix.m10;
				float m3 = viewMatrix.m20;
				float m4 = viewMatrix.m30;
				float m5 = viewMatrix.m01;
				float m6 = viewMatrix.m11;
				float m7 = viewMatrix.m21;
				float m8 = viewMatrix.m31;
				float m9 = viewMatrix.m02;
				float m10 = viewMatrix.m12;
				float m11 = viewMatrix.m22;
				float m12 = viewMatrix.m32;
				float m13 = viewMatrix.m03;
				float m14 = viewMatrix.m13;
				float m15 = viewMatrix.m23;
				m16 = viewMatrix.m33;
				m17 = m15;
				m18 = m14;
				m19 = m13;
				m20 = m12;
				m21 = m11;
				m22 = m10;
				m23 = m9;
				m24 = m8;
				m25 = m7;
				m26 = m6;
				m27 = m5;
				m28 = m4;
				m29 = m3;
				m30 = m2;
				m31 = m;
			}
			else
			{
				m23 = m_ViewMatrix.m02;
				m22 = m_ViewMatrix.m12;
				m21 = m_ViewMatrix.m22;
				m20 = m_ViewMatrix.m32;
				m19 = m_ViewMatrix.m03;
				m18 = m_ViewMatrix.m13;
				m17 = m_ViewMatrix.m23;
				m16 = m_ViewMatrix.m33;
				m31 = m_ViewMatrix.m00;
				m30 = m_ViewMatrix.m10;
				m29 = m_ViewMatrix.m20;
				m28 = m_ViewMatrix.m30;
				m27 = m_ViewMatrix.m01;
				m26 = m_ViewMatrix.m11;
				m25 = m_ViewMatrix.m21;
				m24 = m_ViewMatrix.m31;
			}
			return new global::UnityEngine.Matrix4x4
			{
				m00 = m31,
				m10 = m30,
				m20 = m29,
				m30 = m28,
				m01 = m27,
				m11 = m26,
				m21 = m25,
				m31 = m24,
				m02 = m23,
				m12 = m22,
				m22 = m21,
				m32 = m20,
				m03 = m19,
				m13 = m18,
				m23 = m17,
				m33 = m16
			};
		}

		public global::UnityEngine.Matrix4x4 GetProjectionMatrix(int viewIndex = 0)
		{
			if (xr.enabled)
			{
				return m_JitterMatrix * xr.GetProjMatrix(viewIndex);
			}
			return m_JitterMatrix * m_ProjectionMatrix;
		}

		internal global::UnityEngine.Matrix4x4 GetProjectionMatrixNoJitter(int viewIndex = 0)
		{
			float m16;
			float m17;
			float m18;
			float m19;
			float m20;
			float m21;
			float m22;
			float m23;
			float m24;
			float m25;
			float m26;
			float m27;
			float m28;
			float m29;
			float m30;
			float m31;
			if (xr.enabled)
			{
				global::UnityEngine.Matrix4x4 projMatrix = xr.GetProjMatrix(viewIndex);
				float m = projMatrix.m00;
				float m2 = projMatrix.m10;
				float m3 = projMatrix.m20;
				float m4 = projMatrix.m30;
				float m5 = projMatrix.m01;
				float m6 = projMatrix.m11;
				float m7 = projMatrix.m21;
				float m8 = projMatrix.m31;
				float m9 = projMatrix.m02;
				float m10 = projMatrix.m12;
				float m11 = projMatrix.m22;
				float m12 = projMatrix.m32;
				float m13 = projMatrix.m03;
				float m14 = projMatrix.m13;
				float m15 = projMatrix.m23;
				m16 = projMatrix.m33;
				m17 = m15;
				m18 = m14;
				m19 = m13;
				m20 = m12;
				m21 = m11;
				m22 = m10;
				m23 = m9;
				m24 = m8;
				m25 = m7;
				m26 = m6;
				m27 = m5;
				m28 = m4;
				m29 = m3;
				m30 = m2;
				m31 = m;
			}
			else
			{
				m23 = m_ProjectionMatrix.m02;
				m22 = m_ProjectionMatrix.m12;
				m21 = m_ProjectionMatrix.m22;
				m20 = m_ProjectionMatrix.m32;
				m19 = m_ProjectionMatrix.m03;
				m18 = m_ProjectionMatrix.m13;
				m17 = m_ProjectionMatrix.m23;
				m16 = m_ProjectionMatrix.m33;
				m31 = m_ProjectionMatrix.m00;
				m30 = m_ProjectionMatrix.m10;
				m29 = m_ProjectionMatrix.m20;
				m28 = m_ProjectionMatrix.m30;
				m27 = m_ProjectionMatrix.m01;
				m26 = m_ProjectionMatrix.m11;
				m25 = m_ProjectionMatrix.m21;
				m24 = m_ProjectionMatrix.m31;
			}
			return new global::UnityEngine.Matrix4x4
			{
				m00 = m31,
				m10 = m30,
				m20 = m29,
				m30 = m28,
				m01 = m27,
				m11 = m26,
				m21 = m25,
				m31 = m24,
				m02 = m23,
				m12 = m22,
				m22 = m21,
				m32 = m20,
				m03 = m19,
				m13 = m18,
				m23 = m17,
				m33 = m16
			};
		}

		public global::UnityEngine.Matrix4x4 GetGPUProjectionMatrix(int viewIndex = 0)
		{
			return m_JitterMatrix * global::UnityEngine.GL.GetGPUProjectionMatrix(GetProjectionMatrixNoJitter(viewIndex), IsCameraProjectionMatrixFlipped());
		}

		public global::UnityEngine.Matrix4x4 GetGPUProjectionMatrixNoJitter(int viewIndex = 0)
		{
			return global::UnityEngine.GL.GetGPUProjectionMatrix(GetProjectionMatrixNoJitter(viewIndex), IsCameraProjectionMatrixFlipped());
		}

		internal global::UnityEngine.Matrix4x4 GetGPUProjectionMatrix(bool renderIntoTexture, int viewIndex = 0)
		{
			return m_JitterMatrix * global::UnityEngine.GL.GetGPUProjectionMatrix(GetProjectionMatrix(viewIndex), renderIntoTexture);
		}

		public bool IsHandleYFlipped(global::UnityEngine.Rendering.RTHandle handle)
		{
			if (global::UnityEngine.SystemInfo.graphicsUVStartsAtTop)
			{
				switch (cameraType)
				{
				case global::UnityEngine.CameraType.SceneView:
					return true;
				case global::UnityEngine.CameraType.Preview:
					return true;
				default:
				{
					global::UnityEngine.Rendering.RenderTargetIdentifier nameID = handle.nameID;
					global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
					renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID, 0);
					bool flag = renderTargetIdentifier == global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget;
					if (xr.enabled)
					{
						global::UnityEngine.Rendering.RenderTargetIdentifier renderTarget = xr.renderTarget;
						global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier2 = default;
						bool flag2 = renderTargetIdentifier == new global::UnityEngine.Rendering.RenderTargetIdentifier(renderTarget, 0);
						flag = flag || flag2;
					}
					return !flag;
				}
				}
			}
			return false;
		}

		public bool IsCameraProjectionMatrixFlipped()
		{
			if (global::UnityEngine.SystemInfo.graphicsUVStartsAtTop)
			{
				ScriptableRenderer current = ScriptableRenderer.current;
				if (current != null)
				{
					global::UnityEngine.Rendering.RTHandle cameraColorTargetHandle = current.cameraColorTargetHandle;
					if (cameraColorTargetHandle != null)
					{
						if (IsHandleYFlipped(cameraColorTargetHandle))
						{
							return true;
						}
					}
					else
					{
						if (cameraType == global::UnityEngine.CameraType.SceneView)
						{
							return true;
						}
						global::UnityEngine.Rendering.RenderTargetIdentifier cameraColorTarget = current.cameraColorTarget;
						global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
						renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(cameraColorTarget, 0);
						bool flag = renderTargetIdentifier == global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget;
						if (xr.enabled)
						{
							global::UnityEngine.Rendering.RenderTargetIdentifier renderTarget = xr.renderTarget;
							global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier2 = default;
							bool flag2 = renderTargetIdentifier == new global::UnityEngine.Rendering.RenderTargetIdentifier(renderTarget, 0);
							if (!flag && !flag2)
							{
								return true;
							}
						}
						else if (!flag)
						{
							return true;
						}
					}
					return targetTexture != null;
				}
				return true;
			}
			return false;
		}

		public bool IsRenderTargetProjectionMatrixFlipped(global::UnityEngine.Rendering.RTHandle color, global::UnityEngine.Rendering.RTHandle depth = null)
		{
			if (global::UnityEngine.SystemInfo.graphicsUVStartsAtTop)
			{
				if (targetTexture != null)
				{
					return true;
				}
				return IsHandleYFlipped((color != null) ? color : depth);
			}
			return false;
		}

		internal bool IsTemporalAAEnabled()
		{
			bool flag = camera.TryGetComponent<UniversalAdditionalCameraData>(out var component);
			if (antialiasing == AntialiasingMode.TemporalAntiAliasing)
			{
				if (taaPersistentData == null)
				{
					return false;
				}
				if (((global::UnityEngine.RenderTextureDescriptor)cameraTargetDescriptor).msaaSamples != 1)
				{
					return false;
				}
				if (component is not null)
				{
					if (component.renderType == CameraRenderType.Overlay)
					{
						return false;
					}
					if (component.cameraStack.Count > 0)
					{
						return false;
					}
				}
				if (camera.allowDynamicResolution)
				{
					return false;
				}
				return postProcessEnabled;
			}
			return false;
		}
	}
}
