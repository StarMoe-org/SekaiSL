using System;

namespace Sekai.Rendering
{
	[global::System.SerializableAttribute]
	public class FlareOcclusion
	{
		public enum CullingState
		{
			Visible,
			CullCountDown,
			CanCull,
			Culled,
			NeverCull
		}

		public bool occluded;

		public float occlusionScale = 1f;

		public float occlusionBrigtness = 1f;

		public float occlusionTarget = 1f;

		public CullingState _CullingState;

		public float CullTimer;

		public float cullFader = 1f;

		public FlarePixelOcclusion flarePixelOcclusion;
	}
}
