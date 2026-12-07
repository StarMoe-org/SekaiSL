using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	public class BlurBlendPass : PostEffectPass
	{
		private const int BOX_BLUR_COUNT = 2;

		private static readonly int[] BlurShaderIds = new int[2]
		{
			global::UnityEngine.Shader.PropertyToID("_BoxBlur0"),
			global::UnityEngine.Shader.PropertyToID("_BoxBlur1")
		};

		private static readonly global::UnityEngine.Rendering.RenderTargetIdentifier[] BlurIdentifiers;

		private global::UnityEngine.Material boxBlurMaterial;

		private global::UnityEngine.Material blurBlendMaterial;

		public override void Setup()
		{
			boxBlurMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/CP/PostEffect/BoxBlur"));
			blurBlendMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/SekaiRP/PostEffect/BlurBlend"));
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, RenderPassData renderPassData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get("BlurBlendPass");
			CreateBuffer(context, commandBuffer, renderPassData);
			BoxBlur(context, commandBuffer, renderPassData);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		private void CreateBuffer(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer commandBuffer, RenderPassData renderPassData)
		{
			commandBuffer.Clear();
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			int num = identifiers.Length;
			commandBuffer.SetRenderTarget(identifiers[8]);
			commandBuffer.SetGlobalFloat(RenderProperty.ContrastProperty, renderPassData.CameraData.BlurBlendContrast);
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers2 = RenderProperty.Identifiers;
			int num2 = identifiers2.Length;
			commandBuffer.Blit(identifiers2[0], identifiers2[8], blurBlendMaterial);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
		}

		private void BoxBlur(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Rendering.CommandBuffer commandBuffer, RenderPassData renderPassData)
		{
			commandBuffer.Clear();
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			int num = identifiers.Length;
			global::UnityEngine.Rendering.RenderTargetIdentifier dest = identifiers[8];
			global::UnityEngine.Rendering.RenderTargetIdentifier source = identifiers[8];
			int postEffectWidth = renderPassData.PostEffectWidth;
			int num2 = renderPassData.PostEffectHeight;
			int num3 = postEffectWidth;
			long num4 = 0L;
			while (true)
			{
				global::UnityEngine.Rendering.RenderTargetIdentifier[] blurIdentifiers = BlurIdentifiers;
				if ((uint)num4 >= (uint)blurIdentifiers.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = blurIdentifiers[(nint)num4];
				commandBuffer.GetTemporaryRT(BlurShaderIds[(nint)num4], (int)((uint)((num3 < 0) ? (num3 + 1) : num3) >> 1 << 1) >> 1, (int)((uint)((num2 < 0) ? (num2 + 1) : num2) >> 1 << 1) >> 1, 0, global::UnityEngine.FilterMode.Bilinear);
				commandBuffer.Blit(source, renderTargetIdentifier, boxBlurMaterial, 0);
				if (num4 + 1L == 2L)
				{
					break;
				}
				long num5 = num4 + 1L;
				int num6 = (int)((uint)((num3 < 0) ? (num3 + 1) : num3) >> 1 << 1) >> 1;
				int num7 = (int)((uint)((num2 < 0) ? (num2 + 1) : num2) >> 1 << 1) >> 1;
				source = renderTargetIdentifier;
				num2 = num7;
				num3 = num6;
				num4 = num5;
			}
			long num8 = 36L;
			long num9 = 1L;
			int num10 = -1;
			int num11 = 1;
			int num12 = 1;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] blurIdentifiers2;
			while (true)
			{
				blurIdentifiers2 = BlurIdentifiers;
				if (num8 == 32L)
				{
					break;
				}
				int num13 = blurIdentifiers2.Length;
				if ((uint)num9 >= (uint)num13)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RenderTargetIdentifier source2 = blurIdentifiers2[(nint)(num10 + 2L)];
				if ((uint)(num11 + -1) >= (uint)num13)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				commandBuffer.Blit(source2, blurIdentifiers2[(nint)(num10 + 1L)], boxBlurMaterial, 1);
				int[] blurShaderIds = BlurShaderIds;
				if ((uint)num9 >= (uint)blurShaderIds.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				commandBuffer.ReleaseTemporaryRT(blurShaderIds[num12]);
				num8 += -4L;
				num9 += -1L;
				num10 += -1;
				num11 += -1;
				num12 += -1;
			}
			commandBuffer.Blit(blurIdentifiers2[0], dest, boxBlurMaterial, 1);
			commandBuffer.ReleaseTemporaryRT(BlurShaderIds[0]);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
		}

		public override void Dispose()
		{
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			global::UnityEngine.Material obj = boxBlurMaterial;
			if (isPlaying)
			{
				UnityEngine.Object.Destroy(obj);
				UnityEngine.Object.Destroy(blurBlendMaterial);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(obj);
				UnityEngine.Object.DestroyImmediate(blurBlendMaterial);
			}
		}

		static BlurBlendPass()
		{
			global::UnityEngine.Rendering.RenderTargetIdentifier[] array = new global::UnityEngine.Rendering.RenderTargetIdentifier[2];
			int nameID = BlurShaderIds[0];
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
			array[0] = new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID);
			int nameID2 = BlurShaderIds[1];
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier2 = default;
			renderTargetIdentifier2 = new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID2);
			int num = array.Length;
			array[1] = renderTargetIdentifier2;
			BlurIdentifiers = array;
		}
	}
}
