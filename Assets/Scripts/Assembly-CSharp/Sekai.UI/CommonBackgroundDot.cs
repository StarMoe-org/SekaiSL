using UnityEngine;

namespace Sekai.UI
{
	public sealed class CommonBackgroundDot : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CustomRawImage dotImage;

		[global::UnityEngine.SerializeField]
		private CustomRawImage bottomDotImage;

		private global::UnityEngine.RectTransform rt;

		private void Awake()
		{
			rt = GetComponent<global::UnityEngine.RectTransform>();
		}

		private void OnEnable()
		{
			SetDotImage();
		}

		private void SetDotImage()
		{
			global::UnityEngine.Rect rect = rt.rect;
			int width = dotImage.texture.width;
			global::UnityEngine.Rect rect2 = rt.rect;
			int height = dotImage.texture.height;
			dotImage.uvRect = new global::UnityEngine.Rect(global::UnityEngine.Vector2.zero.x, global::UnityEngine.Vector2.zero.y, rect.width / (float)width, rect2.height / (float)height);
			global::UnityEngine.Rect rect3 = rt.rect;
			int width2 = bottomDotImage.texture.width;
			bottomDotImage.uvRect = new global::UnityEngine.Rect(global::UnityEngine.Vector2.zero.x, global::UnityEngine.Vector2.zero.y, rect3.width / (float)width2, 1f);
		}
	}
}
