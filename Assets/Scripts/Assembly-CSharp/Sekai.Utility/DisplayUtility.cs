using UnityEngine;

namespace Sekai.Utility
{
	public static class DisplayUtility
	{
		public static void LoadScreenOrientation()
		{
			ActivateFixedScreenOrientation(global::Sekai.ApplicationLocalSettings.LoadFromStorage().ScreenFixed);
		}

		public static void ActivateFixedScreenOrientation(bool enable)
		{
			global::UnityEngine.Screen.autorotateToLandscapeLeft = !enable;
			global::UnityEngine.Screen.autorotateToLandscapeRight = !enable;
		}
	}
}
