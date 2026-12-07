using System;
using System.Globalization;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsNumericSelector : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _numText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton[] _decrementButtons;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh[] _decrementButtonTexts;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton[] _incrementButtons;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh[] _incrementButtonTexts;

		private decimal _value;

		private int _minValue;

		private int _maxValue;

		private string _format = string.Empty;

		private string _stringFormat = string.Empty;

		private global::System.Action _onUpdateAction;

		private static readonly decimal Threshold;

		public float Value => (float)_value;

		public void Setup(float value, int minValue, int maxValue, float[] variationValues, string format = "", string stringFormat = "", global::System.Action onUpdateAction = null)
		{
			SetupParams(value, minValue, maxValue, format, stringFormat, onUpdateAction);
			UpdateValue(_value);
			if (variationValues.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				SetupButton(num2, variationValues[(nint)num]);
				if (num + 1L >= variationValues.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void Setup(float value, int minValue, int maxValue, float variationValue, string format = "", string stringFormat = "", global::System.Action onUpdateAction = null)
		{
			SetupParams(value, minValue, maxValue, format, stringFormat, onUpdateAction);
			UpdateValue(_value);
			global::Sekai.UI.CustomButton[] decrementButtons = _decrementButtons;
			for (int num = 0; num < decrementButtons.Length; num++)
			{
				SetupButton(num, variationValue);
				decrementButtons = _decrementButtons;
			}
		}

		private void SetupParams(float value, int minValue, int maxValue, string format = "", string stringFormat = "", global::System.Action onUpdateAction = null)
		{
			_value = (decimal)value;
			_minValue = minValue;
			_maxValue = maxValue;
			_format = format;
			_stringFormat = stringFormat;
			_onUpdateAction = onUpdateAction;
		}

		private void SetupButton(int i, float variationValue)
		{
			_incrementButtons[i].RemoveAllAndAddListener(() =>
			{
				OnClickIncrement((decimal)variationValue);
			});
			_decrementButtons[i].RemoveAllAndAddListener(() =>
			{
				OnClickDecrement((decimal)variationValue);
			});
			if (_incrementButtonTexts.IsNullOrEmpty())
			{
				global::Sekai.UI.CustomTextMesh[] incrementButtonTexts = _incrementButtonTexts;
				if (incrementButtonTexts.Length > i)
				{
					global::Sekai.UI.CustomTextMesh customTextMesh = incrementButtonTexts[i];
					object[] array = new object[1];
					object obj = variationValue;
					if (obj != null)
					{
						array[0] = obj;
						customTextMesh.SetWordingText("WORD_ADD_FORMAT", array);
					}
					else
					{
						array[0] = obj;
						customTextMesh.SetWordingText("WORD_ADD_FORMAT", array);
					}
				}
			}
			if (!_decrementButtonTexts.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.UI.CustomTextMesh[] decrementButtonTexts = _decrementButtonTexts;
			if (decrementButtonTexts.Length > i)
			{
				global::Sekai.UI.CustomTextMesh customTextMesh2 = decrementButtonTexts[i];
				object[] array2 = new object[1];
				object obj2 = variationValue;
				if (obj2 != null)
				{
					array2[0] = obj2;
					customTextMesh2.SetWordingText("WORD_SUBTRACT_FORMAT", array2);
				}
				else
				{
					array2[0] = obj2;
					customTextMesh2.SetWordingText("WORD_SUBTRACT_FORMAT", array2);
				}
			}
		}

		public void UpdateValue(float value)
		{
			UpdateValue((decimal)value);
		}

		public void UpdateValue(decimal value)
		{
			decimal num = _minValue;
			decimal num2 = _maxValue;
			decimal d = value;
			decimal d2 = num2;
			decimal num3 = global::System.Math.Min(d, d2);
			decimal d3 = num;
			decimal d4 = num3;
			_value = global::System.Math.Max(d3, d4);
			global::Sekai.UI.CustomTextMesh numText = _numText;
			string stringFormat = _stringFormat;
			global::System.Globalization.CultureInfo invariantCulture = global::System.Globalization.CultureInfo.InvariantCulture;
			numText.SetText(_value.ToString(stringFormat, invariantCulture) + _format);
			UpdateButtonEnable();
			_onUpdateAction?.Invoke();
		}

		private void UpdateButtonEnable()
		{
			global::Sekai.UI.CustomButton[] incrementButtons = _incrementButtons;
			int num = 0;
			long num2 = 0L;
			while (num < incrementButtons.Length)
			{
				global::Sekai.UI.CustomButton customButton = incrementButtons[(nint)num2];
				decimal num3 = (decimal)_maxValue - _value;
				decimal num4 = 0m;
				customButton.enabled = num3 > 0.0001m;
				incrementButtons = _incrementButtons;
				num++;
				num2++;
			}
			global::Sekai.UI.CustomButton[] decrementButtons = _decrementButtons;
			int num5 = 0;
			long num6 = 0L;
			while (num5 < decrementButtons.Length)
			{
				global::Sekai.UI.CustomButton customButton2 = decrementButtons[(nint)num6];
				decimal num7 = _value - (decimal)_minValue;
				decimal num8 = 0m;
				customButton2.enabled = num7 > 0.0001m;
				decrementButtons = _decrementButtons;
				num5++;
				num6++;
			}
		}

		private void OnClickIncrement(decimal increaseValue)
		{
			UpdateValue(_value + increaseValue);
		}

		private void OnClickDecrement(decimal decreaseValue)
		{
			UpdateValue(_value - decreaseValue);
		}

		static UIPartsNumericSelector()
		{
			decimal num = 0m;
			Threshold = 0.0001m;
		}
	}
}
