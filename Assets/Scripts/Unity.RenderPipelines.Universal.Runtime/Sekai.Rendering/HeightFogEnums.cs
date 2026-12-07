using System;

namespace Sekai.Rendering
{
	[global::System.SerializableAttribute]
	public class HeightFogEnums
	{
		public enum FogMode
		{
			UseScriptSettings,
			UseTimeOfDay
		}

		[global::System.SerializableAttribute]
		public enum FogAxisMode
		{
			XAxis,
			YAxis,
			ZAxis
		}

		[global::System.SerializableAttribute]
		public enum FogLayersMode
		{
			MultiplyDistanceAndHeight,
			AdditiveDistanceAndHeight
		}
	}
}
