using UnityEngine;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.AddComponentMenu("SRF/UI/Scroll To Bottom Behaviour")]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.RectTransform))]
	public class ScrollToBottomBehaviour : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ScrollRect _scrollRect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private bool _scrollToTop;

		public void Start()
		{
			string message;
			if (_scrollRect == null)
			{
				message = "[ScrollToBottomBehaviour] ScrollRect not set";
			}
			else
			{
				if (!(_canvasGroup == null))
				{
					_scrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);
					Refresh();
					return;
				}
				message = "[ScrollToBottomBehaviour] CanvasGroup not set";
			}
			global::UnityEngine.Debug.LogError(message);
		}

		private void OnEnable()
		{
			Refresh();
		}

		public void Trigger()
		{
			bool scrollToTop = _scrollToTop;
			global::UnityEngine.UI.ScrollRect scrollRect = _scrollRect;
			float y = ((!scrollToTop) ? 0f : 1f);
			scrollRect.normalizedPosition = new global::UnityEngine.Vector2
			{
				y = y
			};
		}

		private void OnScrollRectValueChanged(global::UnityEngine.Vector2 position)
		{
			Refresh();
		}

		private void Refresh()
		{
			if (!(_scrollRect == null))
			{
				global::UnityEngine.Vector2 normalizedPosition = _scrollRect.normalizedPosition;
				sbyte visible;
				if (normalizedPosition.y < 0.001f)
				{
					visible = 0;
				}
				else
				{
					bool scrollToTop = _scrollToTop;
					visible = (sbyte)((byte)(((!(normalizedPosition.y >= 0.999f)) ? 1 : 0) & 1) | (byte)(((!scrollToTop) ? 1 : 0) & 1));
				}
				SetVisible((byte)visible != 0);
			}
		}

		private void SetVisible(bool truth)
		{
			global::UnityEngine.CanvasGroup canvasGroup = _canvasGroup;
			global::UnityEngine.CanvasGroup canvasGroup2;
			bool blocksRaycasts;
			if (truth)
			{
				canvasGroup.alpha = 1f;
				_canvasGroup.interactable = true;
				canvasGroup2 = _canvasGroup;
				blocksRaycasts = true;
			}
			else
			{
				canvasGroup.alpha = 0f;
				_canvasGroup.interactable = false;
				canvasGroup2 = _canvasGroup;
				blocksRaycasts = false;
			}
			canvasGroup2.blocksRaycasts = blocksRaycasts;
		}
	}
}
