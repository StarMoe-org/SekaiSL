using UnityEngine.Rendering;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal struct RendererListResource
	{
		public global::UnityEngine.Rendering.RendererUtils.RendererListDesc desc;

		public global::UnityEngine.Rendering.RendererList rendererList;

		internal RendererListResource(in global::UnityEngine.Rendering.RendererUtils.RendererListDesc desc)
		{
			this.desc = desc;
			rendererList = default;
		}
	}
}
