using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.AddComponentMenu("SRF/UI/SRNumberButton")]
	public class SRNumberButton : global::UnityEngine.UI.Button, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IPointerUpHandler
	{
		private const float ExtraThreshold = 3f;

		public const float Delay = 0.4f;

		private float _delayTime;

		private float _downTime;

		private bool _isDown;

		public double Amount = 1.0;

		public SRNumberSpinner TargetField;

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerDown(eventData);
			if (interactable)
			{
				Apply();
				_isDown = true;
				_delayTime = (_downTime = global::UnityEngine.Time.realtimeSinceStartup) + 0.4f;
			}
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerUp(eventData);
			_isDown = false;
		}

		protected virtual void Update()
		{
			if (!_isDown || !(_delayTime <= global::UnityEngine.Time.realtimeSinceStartup))
			{
				return;
			}
			Apply();
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float downTime = _downTime;
			double num3;
			if (!((realtimeSinceStartup - downTime) / 3f >= 0f))
			{
				if ((((double)((realtimeSinceStartup - downTime) / 3f) != global::System.Math.Truncate((realtimeSinceStartup - downTime) / 3f)) ? ((double)((realtimeSinceStartup - downTime) / 3f) - global::System.Math.Truncate((realtimeSinceStartup - downTime) / 3f)) : (((double)((realtimeSinceStartup - downTime) / 3f) == 0.0) ? ((double)((realtimeSinceStartup - downTime) / 3f)) : ((!((double)((realtimeSinceStartup - downTime) / 3f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate((realtimeSinceStartup - downTime) / 3f);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((realtimeSinceStartup - downTime) / 3f) + num) : global::System.Math.Truncate((realtimeSinceStartup - downTime) / 3f));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)((realtimeSinceStartup - downTime) / 3f) + -0.5);
				}
			}
			else if ((((double)((realtimeSinceStartup - downTime) / 3f) != global::System.Math.Truncate((realtimeSinceStartup - downTime) / 3f)) ? ((double)((realtimeSinceStartup - downTime) / 3f) - global::System.Math.Truncate((realtimeSinceStartup - downTime) / 3f)) : (((double)((realtimeSinceStartup - downTime) / 3f) == 0.0) ? ((double)((realtimeSinceStartup - downTime) / 3f)) : ((!((double)((realtimeSinceStartup - downTime) / 3f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate((realtimeSinceStartup - downTime) / 3f);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((realtimeSinceStartup - downTime) / 3f) + num) : global::System.Math.Truncate((realtimeSinceStartup - downTime) / 3f));
			}
			else
			{
				num3 = global::System.Math.Floor((double)((realtimeSinceStartup - downTime) / 3f) + 0.5);
			}
			int num5;
			if (num3 == double.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				double num6 = num3;
				num5 = ((num6 == num6) ? ((!(num6 < 2147483648.0)) ? int.MaxValue : ((num6 > -2147483648.0) ? ((int)num6) : int.MinValue)) : 0);
			}
			if (num5 < 1)
			{
				_delayTime = 0.2f + global::UnityEngine.Time.realtimeSinceStartup;
				return;
			}
			int num7;
			if (num3 == double.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				double num8 = num3;
				num7 = ((num8 == num8) ? ((!(num8 < 2147483648.0)) ? int.MaxValue : ((num8 > -2147483648.0) ? ((int)num8) : int.MinValue)) : 0);
			}
			float num9 = 0.2f;
			int num10 = num7;
			while (num10 != 1)
			{
				num10 += -1;
				num9 *= 0.5f;
			}
			_delayTime = num9 * 0.5f + global::UnityEngine.Time.realtimeSinceStartup;
		}

		private void Apply()
		{
			double num = double.Parse(TargetField.text);
			double amount = Amount;
			SRNumberSpinner targetField = TargetField;
			double num2 = targetField.MaxValue;
			double num3;
			if (!(num + amount > num2))
			{
				num2 = num + amount;
				num3 = num + amount;
			}
			else
			{
				num3 = num2;
			}
			double minValue = targetField.MinValue;
			if (num2 < minValue)
			{
				num3 = minValue;
			}
			targetField.text = num3.ToString();
			SRNumberSpinner targetField2 = TargetField;
			targetField2.onEndEdit.Invoke(targetField2.text);
		}
	}
}
