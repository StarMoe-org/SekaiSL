using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	internal class FastDofPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private readonly FastDof _fastDof = new FastDof();

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			_fastDof.Execute(commandBuffer, default, ref renderingData);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		public void Cleanup()
		{
			_fastDof.Cleanup();
		}
	}
}
