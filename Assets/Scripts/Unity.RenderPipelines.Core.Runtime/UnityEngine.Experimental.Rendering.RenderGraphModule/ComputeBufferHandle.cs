using System.Diagnostics;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[global::System.Diagnostics.DebuggerDisplayAttribute("ComputeBuffer ({handle.index})")]
	public struct ComputeBufferHandle
	{
		private static ComputeBufferHandle s_NullHandle;

		internal ResourceHandle handle;

		public static ComputeBufferHandle nullHandle => s_NullHandle;

		internal ComputeBufferHandle(int handle, bool shared = false)
		{
			ResourceHandle resourceHandle = default;
			this.handle = new ResourceHandle(handle, RenderGraphResourceType.ComputeBuffer, shared);
		}

		public static implicit operator global::UnityEngine.ComputeBuffer(ComputeBufferHandle buffer)
		{
			ComputeBufferHandle computeBufferHandle = buffer;
			if (computeBufferHandle.IsValid())
			{
				return RenderGraphResourceRegistry.current.GetComputeBuffer(in computeBufferHandle);
			}
			return null;
		}

		public bool IsValid()
		{
			return this.handle.IsValid();
		}
	}
}
