using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class ScenarioPostProcessRenderPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class PropertyId
		{
			public static readonly int MonochromeId = global::UnityEngine.Shader.PropertyToID("_Monochrome");

			public static readonly int ToneRatioId = global::UnityEngine.Shader.PropertyToID("_ToneRatio");

			public static readonly int InfluenceId = global::UnityEngine.Shader.PropertyToID("_Influence");

			public static readonly int BlurSizeId = global::UnityEngine.Shader.PropertyToID("_BlurSize");
		}

		public static class Parameter
		{
			public enum EffectType
			{
				None,
				Color,
				Blur
			}

			public static EffectType PostEffectType;

			public static global::UnityEngine.Vector4 Monochrome;

			public static global::UnityEngine.Vector4 ToneRatio;

			public static float Influence;

			public static int Iterations;

			public static float Spread;

			public static int DownSample;
		}

		private const int PASS_COLOR = 0;

		private const int PASS_BLUR_V = 1;

		private const int PASS_BLUR_U = 2;

		private const string ProfilerTag = "ScenarioPostProcessRenderPass";

		private global::UnityEngine.Material material;

		private global::UnityEngine.Rendering.RTHandle cameraColorRTHandle;

		private global::UnityEngine.Rendering.RTHandle tempRTHandle;

		private global::UnityEngine.Rendering.RTHandle blurRTHandle1;

		private global::UnityEngine.Rendering.RTHandle blurRTHandle2;

		private const string ScenarioPostProcessTempName = "_ScenarioPostProcessTemp";

		private const string ScenarioBlurTemp1Name = "_ScenarioBlurTemp1";

		private const string ScenarioBlurTemp2Name = "_ScenarioBlurTemp2";

		public ScenarioPostProcessRenderPass(global::UnityEngine.Shader shader)
		{
			renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.AfterRenderingTransparents;
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("ProfilerTag");
			if (shader != null)
			{
				material = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(shader);
			}
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle cameraColorRTHandle)
		{
			this.cameraColorRTHandle = cameraColorRTHandle;
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (Parameter.PostEffectType == Parameter.EffectType.None || material == null)
			{
				return;
			}
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get("ScenarioPostProcessRenderPass");
			commandBuffer.Clear();
			global::UnityEngine.Rendering.ProfilingSampler sampler = profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				switch (Parameter.PostEffectType)
				{
				case Parameter.EffectType.Color:
					RenderColor(commandBuffer, renderingData.cameraData.cameraTargetDescriptor);
					break;
				case Parameter.EffectType.Blur:
					RenderBlur(commandBuffer, renderingData.cameraData.cameraTargetDescriptor);
					break;
				}
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		private void AllocTempHandleIfNeeded(ref global::UnityEngine.Rendering.RTHandle handle, global::UnityEngine.RenderTextureDescriptor desc, string handleName)
		{
			global::UnityEngine.Rendering.RTHandle rTHandle = handle;
			if (rTHandle != null)
			{
				global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref handle, (global::UnityEngine.RenderTextureDescriptor)desc, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, rTHandle.name);
			}
			else
			{
				handle = global::UnityEngine.Rendering.RTHandles.Alloc((global::UnityEngine.RenderTextureDescriptor)desc, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, handleName);
			}
		}

		private void RenderColor(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor desc)
		{
			material.SetVector(PropertyId.MonochromeId, Parameter.Monochrome);
			material.SetVector(PropertyId.ToneRatioId, Parameter.ToneRatio);
			material.SetFloat(PropertyId.InfluenceId, Parameter.Influence);
			global::UnityEngine.RenderTextureDescriptor desc2 = desc;
			desc2.depthBufferBits = 0;
			AllocTempHandleIfNeeded(ref tempRTHandle, desc2, "_ScenarioPostProcessTemp");
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, cameraColorRTHandle, tempRTHandle, material, 0);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd: cmd, source: tempRTHandle, destination: cameraColorRTHandle);
		}

		private void RenderBlur(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor desc)
		{
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = desc;
			renderTextureDescriptor.depthBufferBits = 0;
			int downSample = Parameter.DownSample;
			global::UnityEngine.RenderTextureDescriptor desc2 = renderTextureDescriptor;
			int num = renderTextureDescriptor.width;
			int num2 = downSample;
			int num3 = num;
			desc2.width = num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			};
			int num4 = renderTextureDescriptor.height;
			int num5 = downSample;
			int num6 = num4;
			desc2.height = num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			};
			AllocTempHandleIfNeeded(ref blurRTHandle1, desc2, "_ScenarioBlurTemp1");
			global::UnityEngine.RenderTextureDescriptor desc3 = renderTextureDescriptor;
			int num7 = renderTextureDescriptor.width;
			int num8 = downSample;
			int num9 = num7;
			desc3.width = num8 switch
			{
				0 => 0, 
				-1 => -num9, 
				_ => num9 / num8, 
			};
			int num10 = renderTextureDescriptor.height;
			int num11 = downSample;
			int num12 = num10;
			desc3.height = num11 switch
			{
				0 => 0, 
				-1 => -num12, 
				_ => num12 / num11, 
			};
			AllocTempHandleIfNeeded(ref blurRTHandle2, desc3, "_ScenarioBlurTemp2");
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, cameraColorRTHandle, blurRTHandle1);
			if (Parameter.Iterations >= 1)
			{
				int num13 = 0;
				while (true)
				{
					cmd.SetGlobalFloat(PropertyId.BlurSizeId, Parameter.Spread * (float)num13 + 1f);
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, blurRTHandle1, blurRTHandle2, material, 1);
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, blurRTHandle2, blurRTHandle1, material, 2);
					if (num13 + 1 >= Parameter.Iterations)
					{
						break;
					}
					num13++;
				}
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, blurRTHandle1, cameraColorRTHandle);
			}
			else
			{
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, blurRTHandle1, cameraColorRTHandle);
			}
		}

		public void Dispose()
		{
			tempRTHandle?.Release();
			blurRTHandle1?.Release();
			blurRTHandle2?.Release();
		}
	}
}
