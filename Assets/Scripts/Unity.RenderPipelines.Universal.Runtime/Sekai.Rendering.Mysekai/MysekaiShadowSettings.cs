using System;

namespace Sekai.Rendering.Mysekai
{
	[global::System.SerializableAttribute]
	public class MysekaiShadowSettings
	{
		public int resolution = 512;

		public float near = 1f;

		public float far = 10f;

		public float viewSizeX = 5f;

		public float viewSizeY = 5f;

		public float shadowBias;
	}
}
