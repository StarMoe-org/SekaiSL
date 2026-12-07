using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.AddComponentMenu("SRF/UI/SRNumberSpinner")]
	public class SRNumberSpinner : global::UnityEngine.UI.InputField
	{
		private double _currentValue;

		private double _dragStartAmount;

		private double _dragStep;

		public float DragSensitivity = 0.01f;

		public double MaxValue = double.MaxValue;

		public double MinValue = double.MinValue;

		protected override void Awake()
		{
			base.Awake();
			if ((uint)contentType >> 1 << 1 != 2)
			{
				global::UnityEngine.Debug.LogError("[SRNumberSpinner] contentType must be integer or decimal. Defaulting to integer");
				contentType = global::UnityEngine.UI.InputField.ContentType.DecimalNumber;
			}
		}

		public override void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!interactable || eventData.dragging)
			{
				return;
			}
			global::UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(gameObject, eventData);
			base.OnPointerClick(eventData);
			global::UnityEngine.TouchScreenKeyboard keyboard = m_Keyboard;
			if (keyboard != null)
			{
				if (!keyboard.active)
				{
					OnSelect(eventData);
					return;
				}
				UpdateLabel();
				eventData.Use();
			}
			else
			{
				OnSelect(eventData);
			}
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
		}

		public override void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!interactable)
			{
				return;
			}
			float y = eventData.delta.y;
			float x = eventData.delta.x;
			if (global::System.Math.Abs(y) > global::System.Math.Abs(x))
			{
				global::UnityEngine.Transform parent = transform.parent;
				if (parent != null)
				{
					eventData.pointerDrag = global::UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<global::UnityEngine.EventSystems.IBeginDragHandler>(parent.gameObject);
					if (eventData.pointerDrag != null)
					{
						global::UnityEngine.EventSystems.ExecuteEvents.Execute(eventData.pointerDrag, eventData, global::UnityEngine.EventSystems.ExecuteEvents.beginDragHandler);
					}
				}
			}
			else
			{
				eventData.Use();
				double dragStep = global::System.Math.Max((contentType != global::UnityEngine.UI.InputField.ContentType.IntegerNumber) ? 1.0 : 10.0, (_currentValue = (_dragStartAmount = double.Parse(m_Text))) * 0.05000000074505806);
				bool flag = isFocused;
				_dragStep = dragStep;
				if (flag)
				{
					DeactivateInputField();
				}
			}
		}

		public override void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!interactable)
			{
				return;
			}
			float x = eventData.delta.x;
			double currentValue = _currentValue;
			double dragStep = _dragStep;
			float dragSensitivity = DragSensitivity;
			_currentValue = currentValue + global::System.Math.Abs(dragStep) * (double)x * (double)dragSensitivity;
			double num = global::System.Math.Round(currentValue + global::System.Math.Abs(dragStep) * (double)x * (double)dragSensitivity, 2, global::System.MidpointRounding.ToEven);
			double maxValue = MaxValue;
			_currentValue = num;
			if (num > maxValue)
			{
				_currentValue = maxValue;
				num = maxValue;
			}
			double minValue = MinValue;
			if (num < minValue)
			{
				_currentValue = minValue;
				num = minValue;
			}
			string text;
			if (contentType == global::UnityEngine.UI.InputField.ContentType.IntegerNumber)
			{
				double num4;
				if (!(num >= 0.0))
				{
					if (((num != global::System.Math.Truncate(num)) ? (num - global::System.Math.Truncate(num)) : ((num == 0.0) ? num : ((!(num < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num2 = -1.0;
						double num3 = global::System.Math.Truncate(num);
						num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num) + num2) : global::System.Math.Truncate(num));
					}
					else
					{
						num4 = global::System.Math.Ceiling(num + -0.5);
					}
				}
				else if (((num != global::System.Math.Truncate(num)) ? (num - global::System.Math.Truncate(num)) : ((num == 0.0) ? num : ((!(num < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num5 = global::System.Math.Truncate(num);
					num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num) + num2) : global::System.Math.Truncate(num));
				}
				else
				{
					num4 = global::System.Math.Floor(num + 0.5);
				}
				int num6;
				if (num4 == double.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					double num7 = num4;
					num6 = ((num7 == num7) ? ((!(num7 < 2147483648.0)) ? int.MaxValue : ((num7 > -2147483648.0) ? ((int)num7) : int.MinValue)) : 0);
				}
				text = ((int)num6).ToString();
			}
			else
			{
				text = _currentValue.ToString();
			}
			base.text = text;
		}

		public override void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (interactable)
			{
				eventData.Use();
				if (_dragStartAmount != _currentValue)
				{
					DeactivateInputField();
					SendOnSubmit();
				}
			}
		}
	}
}
