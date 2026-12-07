using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public sealed class MysekaiBuffer
	{
		public class RTHandleDefine
		{
			public global::UnityEngine.Rendering.RTHandle EffectSourceTex;
		}

		public static class RenderTextureNames
		{
			public const string EffectSourceTex = "_EffectSourceTex";

			public const string CameraColorTexture = "_CameraColorTexture";

			public const string CameraDepthTexture = "_CameraDepthTexture";

			public const string BlitTexture = "_BlitTexture";
		}

		public static readonly RTHandleDefine RTHandles = new RTHandleDefine();

		public static void ReAllocateTextureIfNeeded(in global::UnityEngine.RenderTextureDescriptor baseDescriptor)
		{
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = baseDescriptor;
			renderTextureDescriptor.colorFormat = global::UnityEngine.RenderTextureFormat.ARGB32;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.depthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			renderTextureDescriptor3.depthBufferBits = 0;
			RTHandleDefine rTHandles = RTHandles;
			if (rTHandles == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = renderTextureDescriptor3;
			renderTextureDescriptor4.msaaSamples = 1;
			bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref rTHandles.EffectSourceTex, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor4, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_EffectSourceTex");
		}

		public static void Cleanup()
		{
			RTHandles.EffectSourceTex?.Release();
		}
	}
}
