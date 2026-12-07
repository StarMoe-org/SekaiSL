using System;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsBalloon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private bool enableHideOnAwake = true;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh message;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 minSize = global::UnityEngine.Vector2.zero;

		public bool Enable
		{
			set
			{
				canvasGroup.alpha = ((!value) ? 0f : 1f);
			}
		}

		public string Message
		{
			get
			{
				return message.text;
			}
			set
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = message;
				object[] array = new object[1];
				if (value != null)
				{
					array[0] = value;
					customTextMesh.SetWordingText("MSG_SPECIAL_TRAINING_CONFIRM", array);
				}
				else
				{
					array[0] = value;
					customTextMesh.SetWordingText("MSG_SPECIAL_TRAINING_CONFIRM", array);
				}
			}
		}

		public string MessageText
		{
			get
			{
				return message.text;
			}
			set
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = message;
				customTextMesh.UseWordingKey = false;
				customTextMesh.text = value;
				FitText();
			}
		}

		private void Awake()
		{
			if (enableHideOnAwake)
			{
				canvasGroup.alpha = 0f;
			}
		}

		public void Fade(float endValue, float duration)
		{
			canvasGroup.DOFade(endValue, duration);
		}

		public void SetTextPosition(global::UnityEngine.Vector2 pos)
		{
			global::UnityEngine.Transform transform = message.transform;
			if (!(transform is global::UnityEngine.RectTransform))
			{
				throw new global::System.NullReferenceException();
			}
			((global::UnityEngine.RectTransform)transform).anchoredPosition = global::UnityEngine.Vector2.zero;
		}

		private void FitText()
		{
			global::UnityEngine.UI.ContentSizeFitter component = GetComponent<global::UnityEngine.UI.ContentSizeFitter>();
			if (component == null)
			{
				return;
			}
			if (!(minSize.x > 0f) && !(minSize.y > 0f))
			{
				component.enabled = true;
				return;
			}
			component.enabled = false;
			global::UnityEngine.RectOffset rectOffset = new global::UnityEngine.RectOffset();
			global::UnityEngine.UI.VerticalLayoutGroup component2 = GetComponent<global::UnityEngine.UI.VerticalLayoutGroup>();
			if (component2 != null)
			{
				component2.enabled = false;
				rectOffset = component2.padding;
			}
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			float preferredWidth = message.preferredWidth;
			int left = rectOffset.left;
			int right = rectOffset.right;
			float x = minSize.x;
			float fontSize = message.fontSize;
			int top = rectOffset.top;
			int bottom = rectOffset.bottom;
			float y = minSize.y;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = ((!(preferredWidth + (float)(right + left) > x)) ? x : (preferredWidth + (float)(right + left))),
				y = ((!(fontSize + (float)(bottom + top) > y)) ? y : (fontSize + (float)(bottom + top)))
			};
			global::UnityEngine.Transform transform2 = message.transform;
			(transform2 as global::UnityEngine.RectTransform).anchorMin = new global::UnityEngine.Vector2
			{
				x = 0.5f,
				y = 0.5f
			};
			((global::UnityEngine.RectTransform)transform2).anchorMax = new global::UnityEngine.Vector2
			{
				x = 0.5f,
				y = 0.5f
			};
			((global::UnityEngine.RectTransform)transform2).sizeDelta = rectTransform.sizeDelta;
		}
	}
}
