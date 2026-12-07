using System;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.XR;

namespace UnityEngine.Experimental.Rendering
{
	public static class XRSystem
	{
		private static XRLayout s_Layout = new XRLayout();

		private static global::System.Func<global::UnityEngine.Experimental.Rendering.XRPassCreateInfo, global::UnityEngine.Experimental.Rendering.XRPass> s_PassAllocator = null;

		private static global::System.Collections.Generic.List<global::UnityEngine.XR.XRDisplaySubsystem> s_DisplayList = new global::System.Collections.Generic.List<global::UnityEngine.XR.XRDisplaySubsystem>();

		private static global::UnityEngine.XR.XRDisplaySubsystem s_Display;

		private static global::UnityEngine.Rendering.MSAASamples s_MSAASamples = global::UnityEngine.Rendering.MSAASamples.None;

		private static global::UnityEngine.Material s_OcclusionMeshMaterial;

		private static global::UnityEngine.Material s_MirrorViewMaterial;

		private static global::System.Action<global::UnityEngine.Experimental.Rendering.XRLayout, global::UnityEngine.Camera> s_LayoutOverride = null;

		public static readonly XRPass emptyPass = new XRPass();

		public static bool displayActive
		{
			get
			{
				if (s_Display != null)
				{
					return s_Display.running;
				}
				return false;
			}
		}

		public static bool isHDRDisplayOutputActive
		{
			get
			{
				global::UnityEngine.XR.XRDisplaySubsystem xRDisplaySubsystem = s_Display;
				if (xRDisplaySubsystem == null)
				{
					return false;
				}
				global::UnityEngine.HDROutputSettings hdrOutputSettings = xRDisplaySubsystem.hdrOutputSettings;
				if (hdrOutputSettings == null)
				{
					return false;
				}
				bool active = hdrOutputSettings.active;
				bool? flag = null;
				flag = active;
				return (uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u;
			}
		}

		public static bool singlePassAllowed { get; set; } = true;

		public static global::UnityEngine.Rendering.FoveatedRenderingCaps foveatedRenderingCaps { get; set; }

		public static bool dumpDebugInfo { get; set; } = false;

		public static global::UnityEngine.XR.XRDisplaySubsystem GetActiveDisplay()
		{
			return s_Display;
		}

		public static void Initialize(global::System.Func<global::UnityEngine.Experimental.Rendering.XRPassCreateInfo, global::UnityEngine.Experimental.Rendering.XRPass> passAllocator, global::UnityEngine.Shader occlusionMeshPS, global::UnityEngine.Shader mirrorViewPS)
		{
			if (passAllocator != null)
			{
				s_PassAllocator = passAllocator;
				RefreshDeviceInfo();
				foveatedRenderingCaps = global::UnityEngine.SystemInfo.foveatedRenderingCaps;
				if (occlusionMeshPS != null && s_OcclusionMeshMaterial == null)
				{
					s_OcclusionMeshMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(occlusionMeshPS);
				}
				if (mirrorViewPS != null && s_MirrorViewMaterial == null)
				{
					s_MirrorViewMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(mirrorViewPS);
				}
				if (global::UnityEngine.Rendering.XRGraphicsAutomatedTests.enabled)
				{
					s_LayoutOverride = global::UnityEngine.Rendering.XRGraphicsAutomatedTests.OverrideLayout;
				}
				return;
			}
			throw new global::System.ArgumentNullException("passCreator");
		}

		public static void SetDisplayMSAASamples(global::UnityEngine.Rendering.MSAASamples msaaSamples)
		{
			if (s_MSAASamples == msaaSamples)
			{
				return;
			}
			s_MSAASamples = msaaSamples;
			global::UnityEngine.SubsystemManager.GetInstances(s_DisplayList);
			foreach (global::UnityEngine.XR.XRDisplaySubsystem s_Display in s_DisplayList)
			{
				s_Display.SetMSAALevel((int)s_MSAASamples);
			}
		}

		public static global::UnityEngine.Rendering.MSAASamples GetDisplayMSAASamples()
		{
			return s_MSAASamples;
		}

		public static void SetRenderScale(float renderScale)
		{
			global::UnityEngine.SubsystemManager.GetInstances(s_DisplayList);
			foreach (global::UnityEngine.XR.XRDisplaySubsystem s_Display in s_DisplayList)
			{
				s_Display.scaleOfAllRenderTargets = renderScale;
			}
		}

		public static XRLayout NewLayout()
		{
			RefreshDeviceInfo();
			if (s_Layout.GetActivePasses().Count >= 1)
			{
				global::UnityEngine.Debug.LogWarning("Render Pipeline error : the XR layout still contains active passes. Executing XRSystem.EndLayout() right now.");
				EndLayout();
			}
			return s_Layout;
		}

		public static void EndLayout()
		{
			if (dumpDebugInfo)
			{
				s_Layout.LogDebugInfo();
			}
			s_Layout.Clear();
		}

		public static void RenderMirrorView(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Camera camera)
		{
			XRMirrorView.RenderMirrorView(cmd, camera, s_MirrorViewMaterial, s_Display);
		}

		public static void Dispose()
		{
			if (s_OcclusionMeshMaterial != null)
			{
				global::UnityEngine.Rendering.CoreUtils.Destroy(s_OcclusionMeshMaterial);
				s_OcclusionMeshMaterial = null;
			}
			if (s_MirrorViewMaterial != null)
			{
				global::UnityEngine.Rendering.CoreUtils.Destroy(s_MirrorViewMaterial);
				s_MirrorViewMaterial = null;
			}
		}

		internal static void SetDisplayZRange(float zNear, float zFar)
		{
			if (s_Display != null)
			{
				s_Display.zNear = zNear;
				s_Display.zFar = zFar;
			}
		}

		private static void SetLayoutOverride(global::System.Action<global::UnityEngine.Experimental.Rendering.XRLayout, global::UnityEngine.Camera> action)
		{
			s_LayoutOverride = action;
		}

		[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.BeforeSplashScreen)]
		private static void XRSystemInit()
		{
			if (global::UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null)
			{
				RefreshDeviceInfo();
			}
		}

		private static void RefreshDeviceInfo()
		{
			global::UnityEngine.SubsystemManager.GetInstances(s_DisplayList);
			if (s_DisplayList.Count >= 1)
			{
				if (s_DisplayList.Count >= 2)
				{
					throw new global::System.NotImplementedException("Only one XR display is supported!");
				}
				s_Display = s_DisplayList[0];
				s_Display.disableLegacyRenderer = true;
				s_Display.sRGB = global::UnityEngine.QualitySettings.activeColorSpace == global::UnityEngine.ColorSpace.Linear;
				s_Display.textureLayout = global::UnityEngine.XR.XRDisplaySubsystem.TextureLayout.Texture2DArray;
				global::UnityEngine.Rendering.TextureXR.maxViews = global::System.Math.Max(global::UnityEngine.Rendering.TextureXR.slices, 2);
			}
			else
			{
				s_Display = null;
			}
		}

		internal static void CreateDefaultLayout(global::UnityEngine.Camera camera)
		{
			if (s_Display != null)
			{
				for (int num = 0; num < s_Display.GetRenderPassCount(); num++)
				{
					s_Display.GetRenderPass(num, out var renderPass);
					s_Display.GetCullingParameters(camera, renderPass.cullingPassIndex, out var scriptableCullingParameters);
					if (CanUseSinglePass(camera, renderPass))
					{
						XRPass xRPass = s_PassAllocator(BuildPass(renderPass, scriptableCullingParameters));
						global::UnityEngine.XR.XRDisplaySubsystem.XRRenderPass renderPass2 = renderPass;
						if (renderPass2.GetRenderParameterCount() >= 1)
						{
							int num2 = 0;
							while (true)
							{
								renderPass2.GetRenderParameter(camera, num2, out var renderParameter);
								xRPass.AddView(BuildView(renderPass2, renderParameter));
								if (num2 + 1 >= renderPass2.GetRenderParameterCount())
								{
									break;
								}
								num2++;
							}
						}
						s_Layout.AddPass(camera, xRPass);
					}
					else
					{
						global::UnityEngine.XR.XRDisplaySubsystem.XRRenderPass xRRenderPass = renderPass;
						if (xRRenderPass.GetRenderParameterCount() >= 1)
						{
							int num3 = 0;
							while (true)
							{
								xRRenderPass.GetRenderParameter(camera, num3, out var renderParameter2);
								XRPass xRPass2 = s_PassAllocator(BuildPass(xRRenderPass, scriptableCullingParameters));
								xRPass2.AddView(BuildView(xRRenderPass, renderParameter2));
								s_Layout.AddPass(camera, xRPass2);
								if (num3 + 1 >= xRRenderPass.GetRenderParameterCount())
								{
									break;
								}
								num3++;
							}
						}
					}
				}
				if (s_LayoutOverride != null)
				{
					s_LayoutOverride(s_Layout, camera);
				}
				return;
			}
			throw new global::System.NullReferenceException("s_Display");
		}

		internal static void ReconfigurePass(XRPass xrPass, global::UnityEngine.Camera camera)
		{
			if (xrPass.viewCount < 1 || s_Display == null)
			{
				return;
			}
			s_Display.GetRenderPass(xrPass.multipassId, out var renderPass);
			s_Display.GetCullingParameters(camera, renderPass.cullingPassIndex, out var scriptableCullingParameters);
			xrPass.AssignCullingParams(renderPass.cullingPassIndex, scriptableCullingParameters);
			global::UnityEngine.XR.XRDisplaySubsystem.XRRenderPass renderPass2 = renderPass;
			if (renderPass2.GetRenderParameterCount() >= 1)
			{
				int num = 0;
				while (true)
				{
					renderPass2.GetRenderParameter(camera, num, out var renderParameter);
					xrPass.AssignView(num, BuildView(renderPass2, renderParameter));
					if (num + 1 >= renderPass2.GetRenderParameterCount())
					{
						break;
					}
					num++;
				}
			}
			if (s_LayoutOverride != null)
			{
				s_LayoutOverride(s_Layout, camera);
			}
		}

		private static bool CanUseSinglePass(global::UnityEngine.Camera camera, global::UnityEngine.XR.XRDisplaySubsystem.XRRenderPass renderPass)
		{
			if (singlePassAllowed && ((global::UnityEngine.RenderTextureDescriptor)renderPass.renderTargetDesc).dimension == global::UnityEngine.Rendering.TextureDimension.Tex2DArray)
			{
				global::UnityEngine.XR.XRDisplaySubsystem.XRRenderPass xRRenderPass = renderPass;
				if (xRRenderPass.GetRenderParameterCount() == 2 && ((global::UnityEngine.RenderTextureDescriptor)xRRenderPass.renderTargetDesc).volumeDepth == 2)
				{
					xRRenderPass.GetRenderParameter(camera, 0, out var renderParameter);
					xRRenderPass.GetRenderParameter(camera, 1, out var renderParameter2);
					if (renderParameter.textureArraySlice != 0)
					{
						return false;
					}
					if (renderParameter2.textureArraySlice == 1 && ((global::UnityEngine.Rect)renderParameter.viewport).x == ((global::UnityEngine.Rect)renderParameter2.viewport).x && ((global::UnityEngine.Rect)renderParameter.viewport).height == ((global::UnityEngine.Rect)renderParameter2.viewport).height && ((global::UnityEngine.Rect)renderParameter.viewport).width == ((global::UnityEngine.Rect)renderParameter2.viewport).width && ((global::UnityEngine.Rect)renderParameter.viewport).y == ((global::UnityEngine.Rect)renderParameter2.viewport).y)
					{
						return true;
					}
				}
			}
			return false;
		}

		private static XRView BuildView(global::UnityEngine.XR.XRDisplaySubsystem.XRRenderPass renderPass, global::UnityEngine.XR.XRDisplaySubsystem.XRRenderParameter renderParameter)
		{
			global::UnityEngine.Mesh occlusionMesh = ((!global::UnityEngine.Rendering.XRGraphicsAutomatedTests.running) ? renderParameter.occlusionMesh : null);
			XRView result = default;
			result = new XRView(renderParameter.projection, renderParameter.view, new global::UnityEngine.Rect(((global::UnityEngine.Rect)renderParameter.viewport).x * (float)((global::UnityEngine.RenderTextureDescriptor)renderPass.renderTargetDesc).width, ((global::UnityEngine.Rect)renderParameter.viewport).y * (float)((global::UnityEngine.RenderTextureDescriptor)renderPass.renderTargetDesc).height, ((global::UnityEngine.Rect)renderParameter.viewport).width * (float)((global::UnityEngine.RenderTextureDescriptor)renderPass.renderTargetDesc).width, ((global::UnityEngine.Rect)renderParameter.viewport).height * (float)((global::UnityEngine.RenderTextureDescriptor)renderPass.renderTargetDesc).height), occlusionMesh, renderParameter.textureArraySlice);
			return result;
		}

		private static XRPassCreateInfo BuildPass(global::UnityEngine.XR.XRDisplaySubsystem.XRRenderPass xrRenderPass, global::UnityEngine.Rendering.ScriptableCullingParameters cullingParameters)
		{
			global::UnityEngine.RenderTextureDescriptor renderTargetDesc = xrRenderPass.renderTargetDesc;
			global::UnityEngine.RenderTextureFormat colorFormat = renderTargetDesc.colorFormat;
			int depthBufferBits = renderTargetDesc.depthBufferBits;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
			renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor(((global::UnityEngine.RenderTextureDescriptor)xrRenderPass.renderTargetDesc).width, ((global::UnityEngine.RenderTextureDescriptor)xrRenderPass.renderTargetDesc).height, colorFormat, depthBufferBits, renderTargetDesc.mipCount);
			global::UnityEngine.RenderTextureDescriptor renderTargetDesc2 = xrRenderPass.renderTargetDesc;
			bool sRGB = renderTargetDesc2.sRGB;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.volumeDepth = ((global::UnityEngine.RenderTextureDescriptor)xrRenderPass.renderTargetDesc).volumeDepth;
			renderTextureDescriptor2.dimension = ((global::UnityEngine.RenderTextureDescriptor)xrRenderPass.renderTargetDesc).dimension;
			renderTextureDescriptor2.vrUsage = ((global::UnityEngine.RenderTextureDescriptor)xrRenderPass.renderTargetDesc).vrUsage;
			global::UnityEngine.RenderTextureDescriptor renderTargetDesc3 = renderTextureDescriptor2;
			renderTargetDesc3.sRGB = sRGB;
			global::UnityEngine.Material occlusionMeshMaterial = s_OcclusionMeshMaterial;
			int count = s_Layout.GetActivePasses().Count;
			return new XRPassCreateInfo
			{
				renderTarget = xrRenderPass.renderTarget,
				renderTargetDesc = renderTargetDesc3,
				cullingParameters = cullingParameters,
				occlusionMeshMaterial = occlusionMeshMaterial,
				foveatedRenderingInfo = xrRenderPass.foveatedRenderingInfo,
				multipassId = count,
				cullingPassId = xrRenderPass.cullingPassIndex,
				copyDepth = xrRenderPass.shouldFillOutDepth,
				xrSdkRenderPass = 
				{
					renderTargetDesc = renderTargetDesc2
				}
			};
		}
	}
}
