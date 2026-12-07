using System.Diagnostics;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[global::System.Diagnostics.DebuggerDisplayAttribute("RendererList ({handle})")]
	public struct RendererListHandle
	{
		private bool m_IsValid;

		internal int handle { get; private set; }

		internal RendererListHandle(int handle)
		{
			this.handle = handle;
			m_IsValid = true;
		}

		public static implicit operator int(RendererListHandle handle)
		{
			return handle.handle;
		}

		public static implicit operator global::UnityEngine.Rendering.RendererList(RendererListHandle rendererList)
		{
			if (rendererList.m_IsValid)
			{
				return RenderGraphResourceRegistry.current.GetRendererList((RendererListHandle)rendererList);
			}
			return global::UnityEngine.Rendering.RendererList.nullRendererList;
		}

		public bool IsValid()
		{
			return m_IsValid;
		}
	}
}
