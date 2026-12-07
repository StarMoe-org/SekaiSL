using System;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering
{
	public class XRPass
	{
		private readonly global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.XRView> m_Views;

		private readonly XROcclusionMesh m_OcclusionMesh;

		public bool enabled => viewCount > 0;

		public bool supportsFoveatedRendering
		{
			get
			{
				if (viewCount >= 1)
				{
					if (!(foveatedRenderingInfo != (nint)0))
					{
						return false;
					}
					return XRSystem.foveatedRenderingCaps != global::UnityEngine.Rendering.FoveatedRenderingCaps.None;
				}
				return false;
			}
		}

		public bool copyDepth { get; private set; }

		public int multipassId { get; private set; }

		public int cullingPassId { get; private set; }

		public global::UnityEngine.Rendering.RenderTargetIdentifier renderTarget { get; private set; }

		public global::UnityEngine.RenderTextureDescriptor renderTargetDesc { get; private set; }

		public global::UnityEngine.Rendering.ScriptableCullingParameters cullingParams { get; private set; }

		public int viewCount => m_Views.Count;

		public bool singlePassEnabled => viewCount > 1;

		public global::System.IntPtr foveatedRenderingInfo { get; private set; }

		public bool isHDRDisplayOutputActive => XRSystem.GetActiveDisplay().hdrOutputSettings?.active ?? false;

		public global::UnityEngine.ColorGamut hdrDisplayOutputColorGamut => XRSystem.GetActiveDisplay().hdrOutputSettings?.displayColorGamut ?? global::UnityEngine.ColorGamut.sRGB;

		public global::UnityEngine.Rendering.HDROutputUtils.HDRDisplayInformation hdrDisplayOutputInformation
		{
			get
			{
				int maxFullFrameToneMapLuminance = XRSystem.GetActiveDisplay().hdrOutputSettings?.maxFullFrameToneMapLuminance ?? (-1);
				int maxToneMapLuminance = XRSystem.GetActiveDisplay().hdrOutputSettings?.maxToneMapLuminance ?? (-1);
				int minToneMapLuminance = XRSystem.GetActiveDisplay().hdrOutputSettings?.minToneMapLuminance ?? (-1);
				float hdrPaperWhiteNits = XRSystem.GetActiveDisplay().hdrOutputSettings?.paperWhiteNits ?? 160f;
				global::UnityEngine.Rendering.HDROutputUtils.HDRDisplayInformation hDRDisplayInformation = default;
				return new global::UnityEngine.Rendering.HDROutputUtils.HDRDisplayInformation(maxFullFrameToneMapLuminance, maxToneMapLuminance, minToneMapLuminance, hdrPaperWhiteNits);
			}
		}

		public float occlusionMeshScale { get; private set; }

		public bool hasValidOcclusionMesh => m_OcclusionMesh.hasValidOcclusionMesh;

		public XRPass()
		{
			m_Views = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.XRView>(2);
			m_OcclusionMesh = new XROcclusionMesh(this);
		}

		public static XRPass CreateDefault(XRPassCreateInfo createInfo)
		{
			XRPass xRPass = global::UnityEngine.Rendering.GenericPool<global::UnityEngine.Experimental.Rendering.XRPass>.Get();
			xRPass.InitBase(createInfo);
			return xRPass;
		}

		public virtual void Release()
		{
			global::UnityEngine.Rendering.GenericPool<global::UnityEngine.Experimental.Rendering.XRPass>.Release(this);
		}

		public global::UnityEngine.Matrix4x4 GetProjMatrix(int viewIndex = 0)
		{
			return m_Views[viewIndex].projMatrix;
		}

		public global::UnityEngine.Matrix4x4 GetViewMatrix(int viewIndex = 0)
		{
			return m_Views[viewIndex].viewMatrix;
		}

		public global::UnityEngine.Rect GetViewport(int viewIndex = 0)
		{
			return m_Views[viewIndex].viewport;
		}

		public global::UnityEngine.Mesh GetOcclusionMesh(int viewIndex = 0)
		{
			return m_Views[viewIndex].occlusionMesh;
		}

		public int GetTextureArraySlice(int viewIndex = 0)
		{
			return m_Views[viewIndex].textureArraySlice;
		}

		public void StartSinglePass(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (viewCount >= 1 && viewCount >= 2)
			{
				if (viewCount > global::UnityEngine.Rendering.TextureXR.slices)
				{
					throw new global::System.NotImplementedException($"Invalid XR setup for single-pass, trying to render too many views! Max supported: {(global::UnityEngine.Rendering.TextureXR.slices)}");
				}
				if (global::UnityEngine.SystemInfo.supportsMultiview)
				{
					cmd.EnableShaderKeyword("STEREO_MULTIVIEW_ON");
					return;
				}
				cmd.EnableShaderKeyword("STEREO_INSTANCING_ON");
				cmd.SetInstanceMultiplier((uint)viewCount);
			}
		}

		public void StopSinglePass(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (viewCount >= 1 && viewCount >= 2)
			{
				if (global::UnityEngine.SystemInfo.supportsMultiview)
				{
					cmd.DisableShaderKeyword("STEREO_MULTIVIEW_ON");
					return;
				}
				cmd.DisableShaderKeyword("STEREO_INSTANCING_ON");
				cmd.SetInstanceMultiplier(1u);
			}
		}

		public void RenderOcclusionMesh(global::UnityEngine.Rendering.CommandBuffer cmd, bool renderIntoTexture = false)
		{
			float num = occlusionMeshScale;
			if (num > 0f)
			{
				m_OcclusionMesh.RenderOcclusionMesh(cmd, num, renderIntoTexture);
			}
		}

		public global::UnityEngine.Vector4 ApplyXRViewCenterOffset(global::UnityEngine.Vector2 center)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.XRView> views = m_Views;
			float z = global::UnityEngine.Vector4.zero.z;
			float w = global::UnityEngine.Vector4.zero.w;
			XRView xRView = views[0];
			XRView xRView2 = m_Views[0];
			if (viewCount >= 2)
			{
				XRView xRView3 = m_Views[1];
				XRView xRView4 = m_Views[1];
				float num = xRView3.eyeCenterUV.x - (0.5f - center.x);
				w = xRView4.eyeCenterUV.y - (0.5f - center.y);
				z = num;
			}
			return new global::UnityEngine.Vector4
			{
				x = xRView.eyeCenterUV.x - (0.5f - center.x),
				y = xRView2.eyeCenterUV.y - (0.5f - center.y),
				z = z,
				w = w
			};
		}

		internal void AssignView(int viewId, XRView xrView)
		{
			if ((uint)viewId >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.XRView> views = m_Views;
				if (views.Count <= viewId)
				{
					throw new global::System.ArgumentOutOfRangeException("viewId");
				}
				views[viewId] = xrView;
				return;
			}
			throw new global::System.ArgumentOutOfRangeException("viewId");
		}

		internal void AssignCullingParams(int cullingPassId, global::UnityEngine.Rendering.ScriptableCullingParameters cullingParams)
		{
			global::UnityEngine.Rendering.ScriptableCullingParameters scriptableCullingParameters = cullingParams;
			global::UnityEngine.Rendering.CullingOptions cullingOptions = scriptableCullingParameters.cullingOptions;
			scriptableCullingParameters.cullingOptions = (global::UnityEngine.Rendering.CullingOptions)((int)(cullingOptions & (global::UnityEngine.Rendering.CullingOptions.ForceEvenIfCameraIsNotActive | global::UnityEngine.Rendering.CullingOptions.OcclusionCull | global::UnityEngine.Rendering.CullingOptions.NeedsLighting | global::UnityEngine.Rendering.CullingOptions.NeedsReflectionProbes)) | (int)((uint)cullingOptions >> 5 << 5));
			this.cullingPassId = cullingPassId;
			this.cullingParams = scriptableCullingParameters;
		}

		internal void UpdateCombinedOcclusionMesh()
		{
			m_OcclusionMesh.UpdateCombinedMesh();
		}

		public void InitBase(XRPassCreateInfo createInfo)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.XRView> views = m_Views;
			int count = views.Count;
			views.Clear();
			copyDepth = createInfo.copyDepth;
			multipassId = createInfo.multipassId;
			AssignCullingParams(createInfo.cullingPassId, createInfo.cullingParameters);
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
			renderTarget = new global::UnityEngine.Rendering.RenderTargetIdentifier(createInfo.renderTarget, 0, global::UnityEngine.CubemapFace.Unknown, -1);
			XROcclusionMesh occlusionMesh = m_OcclusionMesh;
			renderTargetDesc = createInfo.renderTargetDesc;
			occlusionMesh.SetMaterial(createInfo.occlusionMeshMaterial);
			occlusionMeshScale = createInfo.occlusionMeshScale;
			foveatedRenderingInfo = createInfo.foveatedRenderingInfo;
		}

		internal void AddView(XRView xrView)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.XRView> views = m_Views;
			if (views.Count < global::UnityEngine.Rendering.TextureXR.slices)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.XRView> views2 = m_Views;
				views.Add(xrView);
				return;
			}
			throw new global::System.NotImplementedException($"Invalid XR setup for single-pass, trying to add too many views! Max supported: {(global::UnityEngine.Rendering.TextureXR.slices)}");
		}
	}
}
