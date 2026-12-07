using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class FastDof
	{
		private static class ShaderPropertyIDs
		{
			public static readonly int Intensity = global::UnityEngine.Shader.PropertyToID("_Intensity");

			public static readonly int DofRange = global::UnityEngine.Shader.PropertyToID("_DofRange");

			public static readonly int SourceTex = global::UnityEngine.Shader.PropertyToID("_SourceTex");

			public static readonly int FrameCount = global::UnityEngine.Shader.PropertyToID("_FrameCount");

			public static readonly int LowSourceTex = global::UnityEngine.Shader.PropertyToID("_LowSourceTex");

			public static readonly int CocTexture = global::UnityEngine.Shader.PropertyToID("_CocTexture");

			public static readonly int BlurRadius = global::UnityEngine.Shader.PropertyToID("_BlurRadius");

			public static readonly int VerticalBlurTex = global::UnityEngine.Shader.PropertyToID("_VerticalBlurTex");

			public static readonly int DiagonalBlurTex = global::UnityEngine.Shader.PropertyToID("_DiagonalBlurTex");

			public static readonly int BokehLuminance = global::UnityEngine.Shader.PropertyToID("_BokehLuminance");

			public static readonly int HexaBlurTex = global::UnityEngine.Shader.PropertyToID("_HexaBlurTex");
		}

		private enum Pass
		{
			CreateCocTexture,
			DownSample4X4,
			DownSample2,
			VerticalAndDiagonalBlur,
			HexaBlur,
			Composite
		}

		private readonly global::UnityEngine.Material _material = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial("Hidden/Sirius/FastDof");

		private readonly global::UnityEngine.Rendering.ProfilingSampler _profileSampler = new global::UnityEngine.Rendering.ProfilingSampler("Mysekai.FastDof");

		private readonly int _scaleDown = 4;

		private global::UnityEngine.Rendering.RTHandle _cocRTHandle;

		private global::UnityEngine.Rendering.RTHandle _diagonalBlurRTHandle;

		private global::UnityEngine.Rendering.RTHandle _downSample16X16RTHandle;

		private global::UnityEngine.Rendering.RTHandle _downSample4X4RTHandle;

		private global::UnityEngine.Rendering.RTHandle _downSample64X64RTHandle;

		private global::UnityEngine.Rendering.RTHandle _hexaBlurRTHandle;

		private global::UnityEngine.Rendering.RTHandle _sourceRTHandle;

		private global::UnityEngine.Rendering.RTHandle _verticalBlurRTHandle;

		private void ConfigureRTHandles(global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTextureDescriptor;
			renderTextureDescriptor.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor descriptor = renderTextureDescriptor;
			descriptor.depthBufferBits = 0;
			descriptor.colorFormat = global::UnityEngine.RenderTextureFormat.RHalf;
			bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref _cocRTHandle, in descriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CocTexture");
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = cameraTextureDescriptor;
			renderTextureDescriptor2.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			renderTextureDescriptor3.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = renderTextureDescriptor3;
			renderTextureDescriptor4.width = (int)((uint)((renderTextureDescriptor3.width >= 0) ? renderTextureDescriptor3.width : (renderTextureDescriptor3.width + 3)) >> 2 << 2) >> 2;
			renderTextureDescriptor4.height = (int)((uint)((renderTextureDescriptor3.height >= 0) ? renderTextureDescriptor3.height : (renderTextureDescriptor3.height + 3)) >> 2 << 2) >> 2;
			global::UnityEngine.RenderTextureDescriptor descriptor2 = renderTextureDescriptor4;
			descriptor2.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat;
			bool flag2 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref _downSample4X4RTHandle, (global::UnityEngine.RenderTextureDescriptor)descriptor2, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_SceneTextureDownSample4x4");
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor5 = descriptor2;
			renderTextureDescriptor5.width = (int)((uint)((descriptor2.width >= 0) ? descriptor2.width : (descriptor2.width + 15)) >> 4 << 4) >> 4;
			renderTextureDescriptor5.height = (int)((uint)((descriptor2.height >= 0) ? descriptor2.height : (descriptor2.height + 15)) >> 4 << 4) >> 4;
			bool flag3 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref _downSample16X16RTHandle, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor5, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_SceneTextureDownSample16x16");
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor6 = descriptor2;
			renderTextureDescriptor6.width = (int)((uint)((descriptor2.width >= 0) ? descriptor2.width : (descriptor2.width + 31)) >> 5 << 5) >> 5;
			renderTextureDescriptor6.height = (int)((uint)((descriptor2.height >= 0) ? descriptor2.height : (descriptor2.height + 31)) >> 5 << 5) >> 5;
			bool flag4 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref _downSample64X64RTHandle, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor6, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_SceneTextureDownSample64x64");
			bool flag5 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref _verticalBlurRTHandle, (global::UnityEngine.RenderTextureDescriptor)descriptor2, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_VerticalBlurTex");
			bool flag6 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref _diagonalBlurRTHandle, (global::UnityEngine.RenderTextureDescriptor)descriptor2, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_DiagonalBlurTex");
			bool flag7 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref _hexaBlurRTHandle, in descriptor2, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_HexaBlurTex");
		}

		public void Execute(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			_sourceRTHandle = renderingData.cameraData.renderer.cameraColorTargetHandle;
			FastDofVolume component = global::UnityEngine.Rendering.VolumeManager.instance.stack.GetComponent<FastDofVolume>();
			global::UnityEngine.Rendering.ProfilingSampler profileSampler = _profileSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd, profileSampler);
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			try
			{
				ConfigureRTHandles(cameraTargetDescriptor);
				cmd.SetGlobalInt(ShaderPropertyIDs.FrameCount, global::UnityEngine.Time.frameCount);
				CreateCoCTexture(cmd, component);
				CreateBokehTexture(cmd, ref renderingData, component);
				Composite(cmd, component);
			}
			finally
			{
				profilingScope.Dispose();
			}
		}

		public void Cleanup()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(_material);
			_cocRTHandle?.Release();
			_diagonalBlurRTHandle?.Release();
			_downSample16X16RTHandle?.Release();
			_downSample4X4RTHandle?.Release();
			_downSample64X64RTHandle?.Release();
			_hexaBlurRTHandle?.Release();
			_sourceRTHandle?.Release();
			_verticalBlurRTHandle?.Release();
		}

		private void CreateCoCTexture(global::UnityEngine.Rendering.CommandBuffer cmd, FastDofVolume fastDofVolume)
		{
			float nearBokehStatDistance = fastDofVolume.NearBokehStatDistance;
			float nearBokehEndDistance = fastDofVolume.NearBokehEndDistance;
			float farBokehStartDistance = fastDofVolume.FarBokehStartDistance;
			float farBokehEndDistance = fastDofVolume.FarBokehEndDistance;
			cmd.SetGlobalVector(ShaderPropertyIDs.DofRange, new global::UnityEngine.Vector4
			{
				x = nearBokehStatDistance,
				y = nearBokehEndDistance,
				z = farBokehStartDistance,
				w = farBokehEndDistance
			});
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, _sourceRTHandle, _cocRTHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, _material, 0);
			cmd.SetGlobalTexture(ShaderPropertyIDs.CocTexture, _cocRTHandle);
		}

		private void CreateBokehTexture(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, FastDofVolume fastDofVolume)
		{
			cmd.SetGlobalTexture(ShaderPropertyIDs.SourceTex, _sourceRTHandle);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, _sourceRTHandle, _downSample4X4RTHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, _material, 1);
			cmd.SetGlobalTexture(ShaderPropertyIDs.SourceTex, _downSample4X4RTHandle);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, _downSample4X4RTHandle, _downSample16X16RTHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, _material, 2);
			cmd.SetGlobalTexture(ShaderPropertyIDs.SourceTex, _downSample16X16RTHandle);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, _downSample16X16RTHandle, _downSample64X64RTHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, _material, 2);
			global::UnityEngine.Rendering.RenderTargetIdentifier[] array = new global::UnityEngine.Rendering.RenderTargetIdentifier[2]
			{
				_verticalBlurRTHandle,
				default
			};
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = _diagonalBlurRTHandle;
			int num = array.Length;
			array[1] = renderTargetIdentifier;
			global::UnityEngine.Rendering.RenderBufferLoadAction[] array2 = new global::UnityEngine.Rendering.RenderBufferLoadAction[2];
			int num2 = array2.Length;
			array2[0] = global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare;
			array2[1] = global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare;
			global::UnityEngine.Rendering.RenderBufferStoreAction[] colorStoreActions = new global::UnityEngine.Rendering.RenderBufferStoreAction[2];
			global::UnityEngine.Rendering.RenderTargetIdentifier depthRenderTarget = _verticalBlurRTHandle;
			global::UnityEngine.Rendering.RenderTargetBinding renderTargetBinding = default;
			cmd.SetRenderTarget(new global::UnityEngine.Rendering.RenderTargetBinding(array, array2, colorStoreActions, depthRenderTarget, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.DontCare));
			cmd.SetGlobalTexture(ShaderPropertyIDs.SourceTex, _downSample4X4RTHandle);
			cmd.SetGlobalTexture(ShaderPropertyIDs.LowSourceTex, _downSample64X64RTHandle);
			cmd.SetGlobalFloat(ShaderPropertyIDs.BlurRadius, fastDofVolume.bokehRadius.value);
			cmd.DrawProcedural(global::UnityEngine.Matrix4x4.identity, _material, 3, global::UnityEngine.MeshTopology.Quads, 4, 1, null);
			cmd.SetGlobalTexture(ShaderPropertyIDs.VerticalBlurTex, _verticalBlurRTHandle);
			cmd.SetGlobalTexture(ShaderPropertyIDs.DiagonalBlurTex, _diagonalBlurRTHandle);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, _sourceRTHandle, _hexaBlurRTHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, _material, 4);
		}

		private void Composite(global::UnityEngine.Rendering.CommandBuffer cmd, FastDofVolume fastDofVolume)
		{
			cmd.SetGlobalFloat(ShaderPropertyIDs.BokehLuminance, fastDofVolume.bokehLuminance.value);
			cmd.SetGlobalFloat(ShaderPropertyIDs.Intensity, fastDofVolume.intensity.value);
			cmd.SetGlobalTexture(ShaderPropertyIDs.HexaBlurTex, _hexaBlurRTHandle);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, _hexaBlurRTHandle, _sourceRTHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.Load, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, _material, 5);
		}
	}
}
