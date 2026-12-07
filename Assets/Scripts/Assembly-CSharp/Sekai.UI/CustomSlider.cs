using System;
using CP;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Slider")]
	public class CustomSlider : global::UnityEngine.UI.Slider
	{
		[global::UnityEngine.SerializeField]
		private bool m_isUseExtension;

		[global::UnityEngine.SerializeField]
		private bool m_isUseSliderSE;

		[global::UnityEngine.SerializeField]
		private bool m_isUsePositionOneValueMax;

		private float currentValue;

		private global::System.Action<float> _onDragCallback;

		public bool IsSEPlaying { get; set; }

		protected override void Awake()
		{
			IsSEPlaying = true;
			base.Awake();
			CustomSelectableDefine.SetDefalutValue(this);
			if (m_isUseExtension)
			{
				currentValue = base.value;
				SetOnValueChangeEvent();
			}
		}

		public void SetOnDrag(global::System.Action<float> onDrag)
		{
			_onDragCallback = onDrag;
		}

		public void SetSliderPositionOneValueMax()
		{
			float num = minValue;
			float num2 = maxValue;
			global::UnityEngine.RectTransform rectTransform = fillRect;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			global::UnityEngine.RectTransform rectTransform2;
			float x;
			if (global::System.Math.Abs(num2 - num) < ((!(((!(global::System.Math.Abs(num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(num)) * 1E-06f)))
			{
				rectTransform.anchorMax = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				handleRect.anchorMin = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				rectTransform2 = handleRect;
				x = 1f;
			}
			else
			{
				rectTransform.anchorMax = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				handleRect.anchorMin = default;
				rectTransform2 = handleRect;
				x = 0f;
			}
			rectTransform2.anchorMax = new global::UnityEngine.Vector2
			{
				x = x,
				y = 1f
			};
		}

		public void SetOnValueChangeEvent()
		{
			onValueChanged.RemoveListener(OnValueChange);
			onValueChanged.AddListener(OnValueChange);
		}

		public void RemoveAllAndAddListener(global::System.Action<float> action)
		{
			onValueChanged.RemoveAllListeners();
			if (action != null)
			{
				onValueChanged.AddListener((float f) =>
				{
					action(f);
				});
			}
		}

		public void RemoveAllListeners()
		{
			onValueChanged.RemoveAllListeners();
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount() && !global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ControledSelectable)
			{
				base.OnPointerDown(eventData);
			}
		}

		public override void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount() && !global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ControledSelectable)
			{
				base.OnDrag(eventData);
				_onDragCallback?.Invoke(currentValue);
			}
		}

		private void OnValueChange(float value)
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount() || global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ControledSelectable || !global::UnityEngine.Application.isPlaying || !enabled)
			{
				return;
			}
			if (m_isUseSliderSE)
			{
				float num = currentValue;
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.ExistsInstance)
				{
					currentValue = value;
					return;
				}
				if (!IsSEPlaying)
				{
					currentValue = value;
					return;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot((num <= value) ? "SE_UI_GAUGE_SLIDER_UP" : "SE_UI_GAUGE_SLIDER_DOWN");
				currentValue = value;
			}
			else
			{
				currentValue = value;
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			if (m_isUseExtension)
			{
				SetOnValueChangeEvent();
			}
			if (m_isUsePositionOneValueMax)
			{
				float num = minValue;
				float num2 = maxValue;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (global::System.Math.Abs(num2 - num) < ((!(((!(global::System.Math.Abs(num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(num)) * 1E-06f)))
				{
					fillRect.anchorMax = new global::UnityEngine.Vector2
					{
						x = 1f,
						y = 1f
					};
					handleRect.anchorMin = new global::UnityEngine.Vector2
					{
						x = 1f
					};
					handleRect.anchorMax = new global::UnityEngine.Vector2
					{
						x = 1f,
						y = 1f
					};
				}
			}
		}
	}
}
