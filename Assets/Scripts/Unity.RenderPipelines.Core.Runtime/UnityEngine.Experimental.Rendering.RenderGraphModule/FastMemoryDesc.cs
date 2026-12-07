using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public struct FastMemoryDesc
	{
		public bool inFastMemory;

		public global::UnityEngine.Rendering.FastMemoryFlags flags;

		public float residencyFraction;
	}
}
