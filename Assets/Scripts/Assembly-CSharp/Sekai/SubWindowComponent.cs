using System;
using Sekai.Extensions;
using Sekai.SubWindow;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SubWindowComponent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.SubWindow.WindowType windowType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform backPanelTransform;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton[] closeButtons;

		public global::Sekai.SubWindow.WindowType GetWindowType => windowType;

		public global::UnityEngine.Vector2 WindowSize => backPanelTransform.sizeDelta;

		public global::UnityEngine.Vector2 ContentSize => contentTransform.sizeDelta;

		public void Setup(global::System.Action onClose)
		{
			SetCallback(onClose);
			SetBackPanel();
		}

		internal void SetBackPanel()
		{
			if (ScreenManager.Instance.GetUICamera() == null)
			{
				return;
			}
			global::UnityEngine.Vector2 vector = ScreenManager.Instance.WorldToScreenPoint(contentTransform.position);
			global::UnityEngine.Vector2 vector2 = ScreenManager.Instance.WorldToScreenPoint(backPanelTransform.position);
			global::UnityEngine.Rect rect = backPanelTransform.rect;
			global::UnityEngine.Rect rect2 = backPanelTransform.rect;
			global::Sekai.SubWindow.WindowType windowType = this.windowType;
			float y;
			float x2;
			if (windowType != global::Sekai.SubWindow.WindowType.Bottom)
			{
				float x;
				float num2;
				switch (windowType)
				{
				default:
					return;
				case global::Sekai.SubWindow.WindowType.Left:
				{
					global::UnityEngine.Vector2 sizeDelta2 = contentTransform.sizeDelta;
					float num3 = vector.x - vector2.x;
					x = sizeDelta2.x;
					num2 = num3;
					break;
				}
				case global::Sekai.SubWindow.WindowType.Right:
				{
					global::UnityEngine.Vector2 sizeDelta = contentTransform.sizeDelta;
					float num = vector2.x - vector.x;
					x = sizeDelta.x;
					num2 = num;
					break;
				}
				}
				float num4 = num2 + x;
				y = rect2.height;
				x2 = num4;
			}
			else
			{
				global::UnityEngine.Vector2 sizeDelta3 = contentTransform.sizeDelta;
				float width = rect.width;
				y = vector.y - vector2.y + sizeDelta3.y;
				x2 = width;
			}
			backPanelTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x2,
				y = y
			};
		}

		internal void SetCallback(global::System.Action onClose)
		{
			global::Sekai.UI.CustomButton[] array = closeButtons;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			global::System.Action action2 = default;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Action action = action2;
				global::Sekai.UI.CustomButton self = array[(nint)num2];
				if (action == null)
				{
					action = (action2 = () =>
					{
						onClose?.Invoke();
					});
				}
				self.RemoveAllAndAddListener(action);
				int num4 = array.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}
	}
}
