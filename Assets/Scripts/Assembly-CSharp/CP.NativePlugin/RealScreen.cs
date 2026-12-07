using UnityEngine;

namespace CP.NativePlugin
{
	public static class RealScreen
	{
		public static int Width { get; private set; }

		public static int Height { get; private set; }

		[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute]
		public static void RefreshSize()
		{
			Width = global::UnityEngine.Screen.width;
			Height = global::UnityEngine.Screen.height;
		}
	}
}
