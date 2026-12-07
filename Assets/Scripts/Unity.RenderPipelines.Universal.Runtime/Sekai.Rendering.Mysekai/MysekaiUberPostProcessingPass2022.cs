using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public sealed class MysekaiUberPostProcessingPass2022 : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class ShaderPropertyIDs
		{
			public static readonly int SourceTex = global::UnityEngine.Shader.PropertyToID("_SourceTex");

			public static readonly int FullscreenProjMat = global::UnityEngine.Shader.PropertyToID("_FullscreenProjMat");
		}

		private class RTHandles
		{
			public global::UnityEngine.Rendering.RTHandle SourceRTHandle;

			public global::UnityEngine.Rendering.RTHandle UberPostProcessing;
		}

		private const int MaxPyramidSize = 16;

		private readonly ParticleBloom _bloom = new ParticleBloom(16);

		private readonly global::UnityEngine.Experimental.Rendering.GraphicsFormat _defaultHDRFormat;

		private readonly RTHandles _rtHandles = new RTHandles();

		private readonly SkyDiffusion _skyDiffusion = new SkyDiffusion(16);

		private readonly global::UnityEngine.Rendering.ProfilingSampler _uberPostProcessingProfileSampler;

		private readonly bool _useRGBM;

		private global::UnityEngine.RenderTextureDescriptor _descriptor;

		private readonly UberMaterialLibrary _materialLibrary;

		private readonly MysekaiFlarePara _flarePara = new MysekaiFlarePara();

		private readonly Grayscale _grayscale;

		private readonly FastDof _fastDof;

		public MysekaiUberPostProcessingPass2022(UberMaterialLibrary materialLibrary)
		{
			_materialLibrary = materialLibrary;
			_uberPostProcessingProfileSampler = new global::UnityEngine.Rendering.ProfilingSampler("Mysekai.UberPostProcess");
			profilingSampler = _uberPostProcessingProfileSampler;
			int defaultHDRFormat;
			bool useRGBM;
			if (global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
			{
				defaultHDRFormat = 74;
				useRGBM = false;
			}
			else
			{
				int num = ((global::UnityEngine.QualitySettings.activeColorSpace != global::UnityEngine.ColorSpace.Linear) ? 8 : 4);
				useRGBM = true;
				defaultHDRFormat = num;
			}
			_defaultHDRFormat = (global::UnityEngine.Experimental.Rendering.GraphicsFormat)defaultHDRFormat;
			_useRGBM = useRGBM;
			_grayscale = new Grayscale(materialLibrary.uber);
			_fastDof = new FastDof();
		}

		public void Setup(in global::UnityEngine.RenderTextureDescriptor baseDescriptor)
		{
			_descriptor = baseDescriptor;
			_descriptor.useMipMap = false;
			_descriptor.autoGenerateMips = false;
		}

		public void Cleanup()
		{
			_bloom.Cleanup();
			_skyDiffusion.Cleanup();
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			global::UnityEngine.Rendering.ProfilingSampler uberPostProcessingProfileSampler = _uberPostProcessingProfileSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, uberPostProcessingProfileSampler))
			{
				Render(commandBuffer, default, ref renderingData);
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		private void Render(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Material uber = _materialLibrary.uber;
			uber.shaderKeywords = null;
			global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer = renderingData.cameraData.renderer;
			_rtHandles.SourceRTHandle = renderer.cameraColorTargetHandle;
			cmd.SetGlobalMatrix(ShaderPropertyIDs.FullscreenProjMat, global::UnityEngine.GL.GetGPUProjectionMatrix(global::UnityEngine.Matrix4x4.identity, renderIntoTexture: true));
			_grayscale.Render(cmd);
			if (global::UnityEngine.Rendering.VolumeManager.instance.stack.GetComponent<FastDofVolume>().intensity.value > 0f)
			{
				_fastDof.Execute(cmd, default, ref renderingData);
			}
			global::UnityEngine.Rendering.RTHandle effectSourceTex = MysekaiBuffer.RTHandles.EffectSourceTex;
			global::UnityEngine.RenderTextureDescriptor descriptor = _descriptor;
			_bloom.Render(cmd, effectSourceTex, descriptor, _defaultHDRFormat, _useRGBM, uber);
			RTHandles rtHandles = _rtHandles;
			_skyDiffusion.Render(cmd, rtHandles.SourceRTHandle, _descriptor, uber);
			if ((uint)(renderingData.cameraData.cameraType + -1) <= 1u)
			{
				_flarePara.Render(cmd, uber, ref renderingData);
			}
			cmd.SetGlobalTexture(ShaderPropertyIDs.SourceTex, GetSource());
			Blit(cmd, ref renderingData, uber);
			global::UnityEngine.Rendering.RenderTargetIdentifier GetSource()
			{
				return _rtHandles.SourceRTHandle.nameID;
			}
		}

		private global::UnityEngine.RenderTextureDescriptor GetCompatibleDescriptor()
		{
			int width = ((global::UnityEngine.RenderTextureDescriptor)_descriptor).width;
			int height = ((global::UnityEngine.RenderTextureDescriptor)_descriptor).height;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = _descriptor.graphicsFormat;
			int depthBufferBits = _descriptor.depthBufferBits;
			global::UnityEngine.RenderTextureDescriptor descriptor = _descriptor;
			descriptor.depthBufferBits = depthBufferBits;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			renderTextureDescriptor.width = width;
			renderTextureDescriptor.height = height;
			renderTextureDescriptor.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor;
			result.graphicsFormat = graphicsFormat;
			return result;
		}

		private global::UnityEngine.RenderTextureDescriptor GetCompatibleDescriptor(int width, int height, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, int depthBufferBits = 0)
		{
			global::UnityEngine.RenderTextureDescriptor descriptor = _descriptor;
			descriptor.depthBufferBits = depthBufferBits;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			renderTextureDescriptor.width = width;
			renderTextureDescriptor.height = height;
			renderTextureDescriptor.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor result = renderTextureDescriptor;
			result.graphicsFormat = format;
			return result;
		}

		private global::UnityEngine.Rendering.BuiltinRenderTextureType BlitDstDiscardContent(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RenderTargetIdentifier rt)
		{
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
			cmd.SetRenderTarget(new global::UnityEngine.Rendering.RenderTargetIdentifier(rt, 0, global::UnityEngine.CubemapFace.Unknown, -1), global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.DontCare);
			return global::UnityEngine.Rendering.BuiltinRenderTextureType.CurrentActive;
		}
	}
}
