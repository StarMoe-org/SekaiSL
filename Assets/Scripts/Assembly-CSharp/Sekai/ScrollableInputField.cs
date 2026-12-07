using Sekai.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Sekai
{
	public class ScrollableInputField : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _targetInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _targetInputFieldText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Button _guardButton;

		public global::UnityEngine.Events.UnityEvent OnFocus = new global::UnityEngine.Events.UnityEvent();

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect _scrollRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _dummyText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _dummyTextRect;

		private void Awake()
		{
			_guardButton.onClick.AddListener(() =>
			{
				_targetInputField.ActivateInputField();
				OnFocus.Invoke();
			});
			_targetInputField.onEndEdit.AddListener((string text) =>
			{
				SwitchScrollType();
			});
			_targetInputField.SetOnSelect(() =>
			{
				if (_dummyText != null)
				{
					_dummyText.alpha = 0f;
				}
				if (_targetInputFieldText != null)
				{
					_targetInputFieldText.alpha = 1f;
				}
			});
		}

		private void OnEnable()
		{
			SwitchScrollType();
		}

		private void SwitchScrollType()
		{
			if (_dummyText != null)
			{
				_dummyText.alpha = 1f;
			}
			if (_targetInputFieldText != null)
			{
				_targetInputFieldText.alpha = 0f;
			}
			if (_scrollRect != null)
			{
				global::Sekai.UI.CustomInputFieldTextMesh targetInputField = _targetInputField;
				_dummyText.text = targetInputField.text;
				global::UnityEngine.Canvas.ForceUpdateCanvases();
				bool flag = IsScrollable();
				_scrollRect.enabled = flag;
				if (!flag)
				{
					global::UnityEngine.RectTransform dummyTextRect = _dummyTextRect;
					global::UnityEngine.Vector2 anchoredPosition = dummyTextRect.anchoredPosition;
					dummyTextRect.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x
					};
				}
			}
		}

		private bool IsScrollable()
		{
			global::UnityEngine.Rect rect = _scrollRect.viewport.rect;
			global::UnityEngine.Rect rect2 = _dummyTextRect.rect;
			return rect.height < rect2.height;
		}

		public string GetText()
		{
			return _targetInputField.text;
		}
	}
}
