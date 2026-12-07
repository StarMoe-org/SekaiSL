using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class SekaiUIBuffer
	{
		private static class ShaderPropertyId
		{
			public static readonly string CaptureTexName = "_CaptureTex";

			public static readonly string CaptureDepthTexName = "_CaptureDepthTex";

			public static readonly string UIBlurTexName = "_UIBlurTex";

			public static readonly int UIBlurTexId = global::UnityEngine.Shader.PropertyToID(UIBlurTexName);

			public static readonly string BlurTempName = "_BlurTemp";
		}

		public static global::UnityEngine.Rendering.RTHandle CaptureColorTexHandle;

		public static global::UnityEngine.Rendering.RTHandle CaptureDepthTexHandle;

		public static global::UnityEngine.Rendering.RTHandle BlurTempHandle;

		public static global::UnityEngine.Rendering.RTHandle UIBlurTexHandle;

		public static bool RequireDisposeUIBlurTexHandle;

		private static global::UnityEngine.RenderTextureDescriptor GetCaptureTexDescriptor(global::UnityEngine.RenderTextureDescriptor cameraColorDesc)
		{
			float captureResolutionScale = SekaiUIEffectSettings.Blur.CaptureResolutionScale;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraColorDesc;
			float num = (float)cameraColorDesc.width * captureResolutionScale;
			uint num2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? 2147483647u : ((num > -2.1474836E+09f) ? ((uint)(int)num) : 2147483648u)) : 0u);
			float num3 = (float)cameraColorDesc.width * captureResolutionScale;
			renderTextureDescriptor.width = (int)num2 ^ ((((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) ^ int.MinValue) & (((float)cameraColorDesc.width * captureResolutionScale == float.PositiveInfinity) ? (-1) : 0));
			float num4 = (float)cameraColorDesc.height * captureResolutionScale;
			uint num5 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? 2147483647u : ((num4 > -2.1474836E+09f) ? ((uint)(int)num4) : 2147483648u)) : 0u);
			float num6 = (float)cameraColorDesc.height * captureResolutionScale;
			renderTextureDescriptor.height = (int)num5 ^ ((((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) ^ int.MinValue) & (((float)cameraColorDesc.height * captureResolutionScale == float.PositiveInfinity) ? (-1) : 0));
			renderTextureDescriptor.mipCount = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.autoGenerateMips = false;
			renderTextureDescriptor2.useMipMap = false;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			renderTextureDescriptor3.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor3;
			result.depthBufferBits = 0;
			return result;
		}

		private static global::UnityEngine.RenderTextureDescriptor GetCaptureDepthTexDescriptor(global::UnityEngine.RenderTextureDescriptor cameraDepthDesc)
		{
			float captureResolutionScale = SekaiUIEffectSettings.Blur.CaptureResolutionScale;
			global::UnityEngine.RenderTextureDescriptor result = cameraDepthDesc;
			float num = (float)cameraDepthDesc.width * captureResolutionScale;
			uint num2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? 2147483647u : ((num > -2.1474836E+09f) ? ((uint)(int)num) : 2147483648u)) : 0u);
			float num3 = (float)cameraDepthDesc.width * captureResolutionScale;
			result.width = (int)num2 ^ ((((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) ^ int.MinValue) & (((float)cameraDepthDesc.width * captureResolutionScale == float.PositiveInfinity) ? (-1) : 0));
			float num4 = (float)cameraDepthDesc.height * captureResolutionScale;
			uint num5 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? 2147483647u : ((num4 > -2.1474836E+09f) ? ((uint)(int)num4) : 2147483648u)) : 0u);
			float num6 = (float)cameraDepthDesc.height * captureResolutionScale;
			result.height = (int)num5 ^ ((((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) ^ int.MinValue) & (((float)cameraDepthDesc.height * captureResolutionScale == float.PositiveInfinity) ? (-1) : 0));
			return result;
		}

		private static global::UnityEngine.RenderTextureDescriptor GetUIBlurTexDescriptor(global::UnityEngine.RenderTextureDescriptor cameraColorDesc)
		{
			float captureResolutionScale = SekaiUIEffectSettings.Blur.CaptureResolutionScale;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraColorDesc;
			float num = (float)cameraColorDesc.width * captureResolutionScale;
			uint num2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? 2147483647u : ((num > -2.1474836E+09f) ? ((uint)(int)num) : 2147483648u)) : 0u);
			float num3 = (float)cameraColorDesc.width * captureResolutionScale;
			renderTextureDescriptor.width = (int)num2 ^ ((((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) ^ int.MinValue) & (((float)cameraColorDesc.width * captureResolutionScale == float.PositiveInfinity) ? (-1) : 0));
			float num4 = (float)cameraColorDesc.height * captureResolutionScale;
			uint num5 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? 2147483647u : ((num4 > -2.1474836E+09f) ? ((uint)(int)num4) : 2147483648u)) : 0u);
			float num6 = (float)cameraColorDesc.height * captureResolutionScale;
			renderTextureDescriptor.height = (int)num5 ^ ((((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) ^ int.MinValue) & (((float)cameraColorDesc.height * captureResolutionScale == float.PositiveInfinity) ? (-1) : 0));
			renderTextureDescriptor.mipCount = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.autoGenerateMips = false;
			renderTextureDescriptor2.useMipMap = false;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			renderTextureDescriptor3.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = renderTextureDescriptor3;
			renderTextureDescriptor4.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor4;
			result.stencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
			return result;
		}

		private static global::UnityEngine.RenderTextureDescriptor GetBlurTempTexDescriptor(global::UnityEngine.RenderTextureDescriptor cameraColorDesc)
		{
			float captureResolutionScale = SekaiUIEffectSettings.Blur.CaptureResolutionScale;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraColorDesc;
			float num = (float)cameraColorDesc.width * captureResolutionScale;
			uint num2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? 2147483647u : ((num > -2.1474836E+09f) ? ((uint)(int)num) : 2147483648u)) : 0u);
			float num3 = (float)cameraColorDesc.width * captureResolutionScale;
			renderTextureDescriptor.width = (int)num2 ^ ((((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) ^ int.MinValue) & (((float)cameraColorDesc.width * captureResolutionScale == float.PositiveInfinity) ? (-1) : 0));
			float num4 = (float)cameraColorDesc.height * captureResolutionScale;
			uint num5 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? 2147483647u : ((num4 > -2.1474836E+09f) ? ((uint)(int)num4) : 2147483648u)) : 0u);
			float num6 = (float)cameraColorDesc.height * captureResolutionScale;
			renderTextureDescriptor.height = (int)num5 ^ ((((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) ^ int.MinValue) & (((float)cameraColorDesc.height * captureResolutionScale == float.PositiveInfinity) ? (-1) : 0));
			renderTextureDescriptor.mipCount = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.autoGenerateMips = false;
			renderTextureDescriptor2.useMipMap = false;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			renderTextureDescriptor3.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = renderTextureDescriptor3;
			renderTextureDescriptor4.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor4;
			result.stencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
			return result;
		}

		public void TryGetRTHandle(global::UnityEngine.RenderTextureDescriptor cameraColorDesc, global::UnityEngine.RenderTextureDescriptor cameraDepthDesc)
		{
			AllocRTHandle(ref UIBlurTexHandle, GetUIBlurTexDescriptor(cameraColorDesc), ShaderPropertyId.UIBlurTexName);
			AllocRTHandle(ref CaptureColorTexHandle, GetCaptureTexDescriptor(cameraColorDesc), ShaderPropertyId.CaptureTexName);
			AllocRTHandle(ref BlurTempHandle, GetBlurTempTexDescriptor(cameraColorDesc), ShaderPropertyId.BlurTempName);
			AllocRTHandle(ref CaptureDepthTexHandle, GetCaptureDepthTexDescriptor(cameraDepthDesc), ShaderPropertyId.CaptureDepthTexName);
			global::UnityEngine.Shader.SetGlobalTexture(ShaderPropertyId.UIBlurTexId, UIBlurTexHandle);
		}

		private void AllocRTHandle(ref global::UnityEngine.Rendering.RTHandle handle, global::UnityEngine.RenderTextureDescriptor desc, string idName)
		{
			global::UnityEngine.Rendering.RTHandle rTHandle = handle;
			if (rTHandle != null)
			{
				global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref handle, (global::UnityEngine.RenderTextureDescriptor)desc, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, rTHandle.name);
			}
			else
			{
				handle = global::UnityEngine.Rendering.RTHandles.Alloc((global::UnityEngine.RenderTextureDescriptor)desc, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, idName);
			}
		}

		public void Dispose()
		{
			if (RequireDisposeUIBlurTexHandle)
			{
				CaptureColorTexHandle?.Release();
				CaptureColorTexHandle = null;
				CaptureDepthTexHandle?.Release();
				CaptureDepthTexHandle = null;
				BlurTempHandle?.Release();
				BlurTempHandle = null;
				UIBlurTexHandle?.Release();
				UIBlurTexHandle = null;
				global::UnityEngine.Shader.SetGlobalTexture(ShaderPropertyId.UIBlurTexId, global::UnityEngine.Texture2D.blackTexture);
			}
		}
	}
}
