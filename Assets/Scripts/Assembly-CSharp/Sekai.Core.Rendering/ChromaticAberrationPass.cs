using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	public class ChromaticAberrationPass : PostEffectPass
	{
		private global::UnityEngine.Material chromaticAberrationMaterial;

		private const int PassDefault = 0;

		public override void Setup()
		{
			global::UnityEngine.Shader shader = global::UnityEngine.Shader.Find("Hidden/SekaiRP/PostEffect/ChromaticAberration");
			if (shader == null)
			{
				global::UnityEngine.Debug.LogError("ChromaticAberrationPass: Shader 'Hidden/SekaiRP/PostEffect/ChromaticAberration' not found!");
			}
			else
			{
				chromaticAberrationMaterial = new global::UnityEngine.Material(shader);
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, RenderPassData renderPassData)
		{
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = RenderProperty.Identifiers[0];
			ExecuteCore(context, renderPassData, renderTargetIdentifier, renderTargetIdentifier);
		}

		internal void ExecuteOnComposite(global::UnityEngine.Rendering.ScriptableRenderContext context, RenderPassData renderPassData)
		{
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			int num = identifiers.Length;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = identifiers[11];
			ExecuteCore(context, renderPassData, renderTargetIdentifier, renderTargetIdentifier);
		}

		private void ExecuteCore(global::UnityEngine.Rendering.ScriptableRenderContext context, RenderPassData renderPassData, global::UnityEngine.Rendering.RenderTargetIdentifier source, global::UnityEngine.Rendering.RenderTargetIdentifier destination, int pass = 0)
		{
			global::UnityEngine.Rendering.RenderPipeline currentPipeline = global::UnityEngine.Rendering.RenderPipelineManager.currentPipeline;
			if (currentPipeline == null || !(currentPipeline is SekaiRenderPipelineInstance))
			{
				return;
			}
			SekaiRenderPipelineInstance sekaiRenderPipelineInstance = currentPipeline as SekaiRenderPipelineInstance;
			if (sekaiRenderPipelineInstance.disposed)
			{
				return;
			}
			RenderLightingParameter lightingParameter = sekaiRenderPipelineInstance.LightingParameter;
			if (!lightingParameter.EnableChromaticAberration)
			{
				return;
			}
			if (chromaticAberrationMaterial == null)
			{
				global::UnityEngine.Debug.LogError("[ChromaticAberrationPass] Material is null. Shader may not be found.");
				return;
			}
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get("ChromaticAberrationPass");
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderProperty).TypeHandle);
			if (commandBuffer == null)
			{
				throw new global::System.NullReferenceException();
			}
			commandBuffer.SetGlobalInt(value: lightingParameter.ChromaticAberrationMode, nameID: RenderProperty.ChromaticAberrationParamType);
			float x = lightingParameter.ChromaticAberrationOffsetR.x;
			float y = lightingParameter.ChromaticAberrationOffsetR.y;
			commandBuffer.SetGlobalVector(RenderProperty.ChromaticAberrationOffsetR, new global::UnityEngine.Vector4
			{
				x = x,
				y = y
			});
			float x2 = lightingParameter.ChromaticAberrationOffsetG.x;
			float y2 = lightingParameter.ChromaticAberrationOffsetG.y;
			commandBuffer.SetGlobalVector(RenderProperty.ChromaticAberrationOffsetG, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y2
			});
			float x3 = lightingParameter.ChromaticAberrationOffsetB.x;
			float y3 = lightingParameter.ChromaticAberrationOffsetB.y;
			commandBuffer.SetGlobalVector(RenderProperty.ChromaticAberrationOffsetB, new global::UnityEngine.Vector4
			{
				x = x3,
				y = y3
			});
			float chromaticAberrationScaleR = lightingParameter.ChromaticAberrationScaleR;
			float chromaticAberrationScaleG = lightingParameter.ChromaticAberrationScaleG;
			float chromaticAberrationScaleB = lightingParameter.ChromaticAberrationScaleB;
			commandBuffer.SetGlobalVector(RenderProperty.ChromaticAberrationScale, new global::UnityEngine.Vector4
			{
				x = chromaticAberrationScaleR,
				y = chromaticAberrationScaleG,
				z = chromaticAberrationScaleB
			});
			commandBuffer.GetTemporaryRT(RenderProperty.ChromaticAberrationTempBufferId, renderPassData.RenderWidth, renderPassData.RenderHeight, 0, global::UnityEngine.FilterMode.Bilinear);
			commandBuffer.Blit(source, RenderProperty.ChromaticAberrationTempIdentifier, chromaticAberrationMaterial, pass);
			commandBuffer.Blit(RenderProperty.ChromaticAberrationTempIdentifier, destination);
			commandBuffer.ReleaseTemporaryRT(RenderProperty.ChromaticAberrationTempBufferId);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		public override void Dispose()
		{
			if (chromaticAberrationMaterial != null)
			{
				bool isPlaying = global::UnityEngine.Application.isPlaying;
				global::UnityEngine.Material obj = chromaticAberrationMaterial;
				if (isPlaying)
				{
					UnityEngine.Object.Destroy(obj);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(obj);
				}
			}
		}
	}
}
