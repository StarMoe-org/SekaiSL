using Sekai;
using UnityEngine;
using UnityEngine.Device;

namespace SafeArea
{
	public class SafeAreaBottomEdgeUIStretcher : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform targetRectTransform;

		private global::UnityEngine.Vector2 defaultSize;

		private void Awake()
		{
			defaultSize = targetRectTransform.sizeDelta;
			Apply();
		}

		private void Apply()
		{
			int width = UnityEngine.Device.Screen.width;
			int height = UnityEngine.Device.Screen.height;
			global::UnityEngine.Rect safeArea = UnityEngine.Device.Screen.safeArea;
			global::UnityEngine.Rect safeArea2 = safeArea;
			safeArea2.x = ((!(safeArea.x > (float)width - (safeArea.x + safeArea.width))) ? ((float)width - (safeArea.x + safeArea.width)) : safeArea.x);
			safeArea2.width = (float)width - (((!(safeArea.x > (float)width - (safeArea.x + safeArea.width))) ? ((float)width - (safeArea.x + safeArea.width)) : safeArea.x) + ((!(safeArea.x > (float)width - (safeArea.x + safeArea.width))) ? ((float)width - (safeArea.x + safeArea.width)) : safeArea.x));
			Apply(safeArea2, new global::UnityEngine.Vector2Int(width, height));
		}

		private void Apply(global::UnityEngine.Rect safeArea, global::UnityEngine.Vector2Int screenSize)
		{
			global::UnityEngine.RectTransform rectTransform = targetRectTransform;
			float x = defaultSize.x;
			float y = defaultSize.y;
			float y2 = global::Sekai.ScreenManagerConstants.BASE_SCREEN_SIZE.y;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x,
				y = y + safeArea.y * y2 / (float)screenSize.y
			};
		}
	}
}
