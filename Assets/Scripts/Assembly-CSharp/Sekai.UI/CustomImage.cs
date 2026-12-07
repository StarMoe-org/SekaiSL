using UnityEngine;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Image")]
	public class CustomImage : global::Sekai.AtlasImage
	{
		public float Alpha
		{
			get
			{
				return color.a;
			}
			set
			{
				color = global::Sekai.ColorUtility.SetColor(color, global::Sekai.ColorUtility.RGBA.A, value);
			}
		}

		public void SnapSize()
		{
			global::UnityEngine.RectTransform component = GetComponent<global::UnityEngine.RectTransform>();
			if (sprite != null)
			{
				global::UnityEngine.Rect rect = sprite.rect;
				global::UnityEngine.Rect rect2 = sprite.rect;
				component.sizeDelta = new global::UnityEngine.Vector2
				{
					x = rect.width,
					y = rect2.height
				};
			}
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}

		public void Show()
		{
			SetActive(active: true);
		}

		public void Hide()
		{
			SetActive(active: false);
		}
	}
}
