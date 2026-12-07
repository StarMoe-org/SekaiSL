using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public class RenderGraphContext
	{
		public global::UnityEngine.Rendering.ScriptableRenderContext renderContext;

		public global::UnityEngine.Rendering.CommandBuffer cmd;

		public RenderGraphObjectPool renderGraphPool;

		public RenderGraphDefaultResources defaultResources;
	}
}
