using Sekai.Rendering.Mysekai.Volumes;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public sealed class MysekaiFinalPostProcessingPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class ShaderPropertyIDs
		{
			public static readonly int SourceSize = global::UnityEngine.Shader.PropertyToID("_SourceSize");
		}

		private static class ShaderKeywords
		{
			public static readonly string[] FXAAPCQualites = new string[3] { "_FXAA3_11_PC_LOW", "_FXAA3_11_PC_MEDIUM", "_FXAA3_11_PC_HIGH" };
		}

		private readonly global::UnityEngine.Rendering.ProfilingSampler _profileSampler = new global::UnityEngine.Rendering.ProfilingSampler("Mysekai.FinalPostProcessing");

		private readonly UberMaterialLibrary _materialLibrary;

		private global::Sekai.Rendering.Mysekai.Volumes.FXAAVolume _fxaaVolume;

		public MysekaiFinalPostProcessingPass(UberMaterialLibrary materialLibrary)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("MysekaiFinalPostProcessingPass");
			_materialLibrary = materialLibrary;
			renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.AfterRenderingPostProcessing;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			_fxaaVolume = global::UnityEngine.Rendering.VolumeManager.instance.stack.GetComponent<global::Sekai.Rendering.Mysekai.Volumes.FXAAVolume>();
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			global::UnityEngine.Rendering.ProfilingSampler profileSampler = _profileSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, profileSampler))
			{
				Render(commandBuffer, ref renderingData);
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		private void SetSourceSize(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor desc)
		{
			float num2;
			float num3;
			if (!((global::UnityEngine.RenderTextureDescriptor)desc).useDynamicScale)
			{
				float num = desc.width;
				num2 = desc.height;
				num3 = num;
			}
			else
			{
				float widthScaleFactor = global::UnityEngine.ScalableBufferManager.widthScaleFactor;
				float heightScaleFactor = global::UnityEngine.ScalableBufferManager.heightScaleFactor;
				float num4 = widthScaleFactor * (float)desc.width;
				num2 = heightScaleFactor * (float)desc.height;
				num3 = num4;
			}
			cmd.SetGlobalVector(ShaderPropertyIDs.SourceSize, new global::UnityEngine.Vector4
			{
				x = num3,
				y = num2,
				z = 1f / num3,
				w = 1f / num2
			});
		}

		private void Render(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Material finalPost = _materialLibrary.finalPost;
			finalPost.shaderKeywords = null;
			SetSourceSize(cmd, renderingData.cameraData.cameraTargetDescriptor);
			if (global::UnityEngine.Rendering.VolumeManager.instance.stack.GetComponent<global::Sekai.Rendering.Mysekai.Volumes.FXAAVolume>().enable.value)
			{
				global::Sekai.Rendering.Mysekai.Volumes.FXAAVolume.QualityLevelParameter qualityLevel = _fxaaVolume.qualityLevel;
				finalPost.EnableKeyword(ShaderKeywords.FXAAPCQualites[(int)qualityLevel.value]);
			}
			BlitAction(cmd, ref renderingData, finalPost);
		}

		private void BlitAction(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData data, global::UnityEngine.Material finalPostMaterial, int passIndex = 0)
		{
			global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer = data.cameraData.renderer;
			Blit(cmd, renderer.cameraColorTargetHandle, renderer.GetCameraColorFrontBuffer(cmd), finalPostMaterial, passIndex);
			if (MysekaiCameraCaptureBridge.IsCameraActive(data.cameraData.camera))
			{
				if (MysekaiCameraCaptureBridge.ScreenshotTextureHandle == null)
				{
					renderer.SwapColorBuffer(cmd);
					return;
				}
				Blit(cmd, renderer.cameraColorTargetHandle, MysekaiCameraCaptureBridge.ScreenshotTextureHandle, finalPostMaterial, passIndex);
			}
			renderer.SwapColorBuffer(cmd);
		}
	}
}
