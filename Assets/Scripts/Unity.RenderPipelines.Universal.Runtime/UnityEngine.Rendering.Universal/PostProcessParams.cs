using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal struct PostProcessParams
	{
		public global::UnityEngine.Material blitMaterial;

		public global::UnityEngine.Experimental.Rendering.GraphicsFormat requestHDRFormat;

		public static PostProcessParams Create()
		{
			return default;
		}
	}
}
