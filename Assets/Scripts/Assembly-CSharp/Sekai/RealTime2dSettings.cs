using UnityEngine;

namespace Sekai
{
	public class RealTime2dSettings : BackgroundPerformanceSettings
	{
		public RealTime2dSettings()
		{
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			RenderSize = new global::UnityEngine.Vector2
			{
				x = width,
				y = height
			};
		}
	}
}
