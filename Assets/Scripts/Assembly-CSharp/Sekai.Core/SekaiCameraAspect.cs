using CP;
using UnityEngine;

namespace Sekai.Core
{
	public static class SekaiCameraAspect
	{
		private static int screenHeight;

		private static int screenWidth;

		private static float currentAspect;

		public static readonly float TargetAspect = 1.7777778f;

		public static float CurrentAspect
		{
			get
			{
				if (screenHeight != global::UnityEngine.Screen.height || screenWidth != global::UnityEngine.Screen.width)
				{
					screenHeight = global::UnityEngine.Screen.height;
					screenWidth = global::UnityEngine.Screen.width;
					currentAspect = (float)global::UnityEngine.Screen.width / (float)global::UnityEngine.Screen.height;
				}
				return currentAspect;
			}
		}

		public static bool IsVertical => CurrentAspect < TargetAspect;

		public static bool IsHorizontal => TargetAspect < CurrentAspect;

		public static float CalculateVerticalFov(float currentFov)
		{
			if (IsVertical)
			{
				return global::CP.CameraAspectUtility.CalculateFOV(currentFov, TargetAspect, CurrentAspect);
			}
			return currentFov;
		}

		public static float CalculateInvertVerticalFov(float currentFov)
		{
			if (IsVertical)
			{
				return global::CP.CameraAspectUtility.CalculateFOV(currentFov, CurrentAspect, TargetAspect);
			}
			return currentFov;
		}
	}
}
