using System;
using UnityEngine.Rendering;
using UnityEngine.XR;

namespace UnityEngine.Experimental.Rendering
{
	public struct XRPassCreateInfo
	{
		internal global::UnityEngine.Rendering.RenderTargetIdentifier renderTarget;

		internal global::UnityEngine.RenderTextureDescriptor renderTargetDesc;

		internal global::UnityEngine.Rendering.ScriptableCullingParameters cullingParameters;

		internal global::UnityEngine.Material occlusionMeshMaterial;

		internal float occlusionMeshScale;

		internal global::System.IntPtr foveatedRenderingInfo;

		internal int multipassId;

		internal int cullingPassId;

		internal bool copyDepth;

		internal global::UnityEngine.XR.XRDisplaySubsystem.XRRenderPass xrSdkRenderPass;
	}
}
