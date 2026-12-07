using System;
using System.Diagnostics;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[global::System.Diagnostics.DebuggerDisplayAttribute("Resource ({GetType().Name}:{GetName()})")]
	internal abstract class RenderGraphResource<DescType, ResType> : IRenderGraphResource where DescType : struct where ResType : class
	{
		public DescType desc;

		public ResType graphicsResource;

		public override void Reset(IRenderGraphResourcePool pool)
		{
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			base.Reset(pool);
			graphicsResource = null;
		}

		public override bool IsCreated()
		{
			return graphicsResource != null;
		}

		public override void ReleaseGraphicsResource()
		{
			graphicsResource = null;
		}
	}
}
