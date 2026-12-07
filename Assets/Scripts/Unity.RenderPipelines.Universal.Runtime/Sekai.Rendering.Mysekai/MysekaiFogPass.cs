using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiFogPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class ShaderPropertyId
		{
			public static readonly int FogParams = global::UnityEngine.Shader.PropertyToID("_MysekaiFogParams");

			public static readonly int NearFogColor = global::UnityEngine.Shader.PropertyToID("_MysekaiFogNearColor");

			public static readonly int FarFogColor = global::UnityEngine.Shader.PropertyToID("_MysekaiFogFarColor");
		}

		private static class ShaderKeyword
		{
			public const string USE_MYSEKAI_FOG = "_USE_MYSEKAI_FOG";
		}

		private MysekaiFogVolume _fogVolume;

		public void Setup(global::UnityEngine.Rendering.Universal.RenderPassEvent passEvent, MysekaiFogVolume fogVolume)
		{
			_fogVolume = fogVolume;
			renderPassEvent = passEvent;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			ExecuteFog(commandBuffer);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		private void ExecuteFog(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			int num = ((_fogVolume == null || !_fogVolume.enabled.value || MysekaiRenderSettings.PostProcess.IsDisable || MysekaiRenderSettings.PostProcess.IsDisableFog) ? 1 : 0);
			if (num != 0)
			{
				cmd.DisableShaderKeyword("_USE_MYSEKAI_FOG");
			}
			else
			{
				cmd.EnableShaderKeyword("_USE_MYSEKAI_FOG");
			}
			global::UnityEngine.Color value = _fogVolume.nearColor.value;
			float value2 = _fogVolume.nearDensity.value;
			float value3 = _fogVolume.density.value;
			global::UnityEngine.Color value4 = _fogVolume.farColor.value;
			float value5 = _fogVolume.farDensity.value;
			float value6 = _fogVolume.density.value;
			cmd.SetGlobalColor(ShaderPropertyId.NearFogColor, new global::UnityEngine.Color
			{
				r = value.r,
				g = value.g,
				b = value.b,
				a = ((num != 0) ? 0f : (value2 * value3))
			});
			cmd.SetGlobalColor(ShaderPropertyId.FarFogColor, new global::UnityEngine.Color
			{
				r = value4.r,
				g = value4.g,
				b = value4.b,
				a = ((num != 0) ? 0f : (value5 * value6))
			});
			float value7 = _fogVolume.fogEndDistance.value;
			float value8 = _fogVolume.fogStartDistance.value;
			float value9 = _fogVolume.fogEndDistance.value;
			float value10 = _fogVolume.fogEndDistance.value;
			float value11 = _fogVolume.fogStartDistance.value;
			float value12 = _fogVolume.fogHeight.value;
			cmd.SetGlobalColor(ShaderPropertyId.FogParams, new global::UnityEngine.Color
			{
				r = -1f / (value7 - value8),
				g = value9 / (value10 - value11),
				b = 1f / value12
			});
		}
	}
}
