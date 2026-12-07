using UnityEngine;
using UnityEngine.Device;

public static class SafeAreaUtility
{
	public static global::UnityEngine.Rect GetSafeAreaRect(global::UnityEngine.Vector2Int screenSize)
	{
		global::UnityEngine.Rect safeArea = UnityEngine.Device.Screen.safeArea;
		global::UnityEngine.Rect result = safeArea;
		result.x = ((!(safeArea.x > (float)screenSize.x - (safeArea.x + safeArea.width))) ? ((float)screenSize.x - (safeArea.x + safeArea.width)) : safeArea.x);
		result.width = (float)screenSize.x - (((!(safeArea.x > (float)screenSize.x - (safeArea.x + safeArea.width))) ? ((float)screenSize.x - (safeArea.x + safeArea.width)) : safeArea.x) + ((!(safeArea.x > (float)screenSize.x - (safeArea.x + safeArea.width))) ? ((float)screenSize.x - (safeArea.x + safeArea.width)) : safeArea.x));
		return result;
	}

	public static global::UnityEngine.Vector2Int GetScreenSize()
	{
		return new global::UnityEngine.Vector2Int(UnityEngine.Device.Screen.width, UnityEngine.Device.Screen.height);
	}
}
