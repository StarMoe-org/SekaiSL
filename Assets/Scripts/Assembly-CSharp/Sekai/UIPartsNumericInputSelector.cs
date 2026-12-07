using System;
using System.Text;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsNumericInputSelector : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _numText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton[] _decrementButtons;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh[] _decrementButtonTexts;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton[] _incrementButtons;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh[] _incrementButtonTexts;

		private int _value;

		private int _minValue;

		private int _maxValue;

		private string _format = string.Empty;

		private string _stringFormat = string.Empty;

		private global::System.Action<int> _onUpdateAction;

		public float Value => _value;

		public void Setup(int value, int minValue, int maxValue, int[] variationValues, string suffix = "", string stringFormat = "", global::System.Action<int> onUpdateAction = null)
		{
			SetupParams(value, minValue, maxValue, suffix, stringFormat, onUpdateAction);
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

		public void Setup(int value, int minValue, int maxValue, int variationValue, string format = "", string stringFormat = "", global::System.Action<int> onUpdateAction = null)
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

		private void SetupParams(int value, int minValue, int maxValue, string format = "", string stringFormat = "", global::System.Action<int> onUpdateAction = null)
		{
			_value = value;
			_minValue = minValue;
			_maxValue = maxValue;
			_format = format;
			_stringFormat = stringFormat;
			_onUpdateAction = onUpdateAction;
			_numText.onValueChanged.RemoveAllListeners();
			_numText.onValueChanged.AddListener((string text) =>
			{
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				if (text.Length >= 1)
				{
					int num = 0;
					while (true)
					{
						char c = text[num];
						if (char.IsDigit(c))
						{
							global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(c);
						}
						if (num + 1 >= text.Length)
						{
							break;
						}
						num++;
					}
				}
				string text2 = stringBuilder.ToString();
				if (text2 != text)
				{
					_numText.SetTextWithoutNotify(text2);
				}
				if (int.TryParse(text2, out var result))
				{
					UpdateValue(result);
				}
			});
		}

		private void SetupButton(int i, int variationValue)
		{
			_incrementButtons[i].RemoveAllAndAddListener(() =>
			{
				UIPartsNumericInputSelector uIPartsNumericInputSelector = this;
				int num = variationValue;
				uIPartsNumericInputSelector.UpdateValue(uIPartsNumericInputSelector._value + num);
			});
			_decrementButtons[i].RemoveAllAndAddListener(() =>
			{
				UIPartsNumericInputSelector uIPartsNumericInputSelector = this;
				int num = variationValue;
				uIPartsNumericInputSelector.UpdateValue(uIPartsNumericInputSelector._value - num);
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

		public void UpdateValue(int value)
		{
			int minValue = _minValue;
			int maxValue = _maxValue;
			_value = ((minValue > value) ? minValue : ((maxValue >= value) ? value : maxValue));
			string stringFormat = _stringFormat;
			string textWithoutNotify = _value.ToString(stringFormat) + _format;
			_numText.SetTextWithoutNotify(textWithoutNotify);
			UpdateButtonEnable();
			_onUpdateAction?.Invoke(_value);
		}

		private void UpdateButtonEnable()
		{
			global::Sekai.UI.CustomButton[] incrementButtons = _incrementButtons;
			int num = 0;
			long num2 = 0L;
			while (num < incrementButtons.Length)
			{
				global::Sekai.UI.CustomButton customButton = incrementButtons[(nint)num2];
				int maxValue = _maxValue;
				customButton.enabled = _value < maxValue;
				incrementButtons = _incrementButtons;
				num++;
				num2++;
			}
			global::Sekai.UI.CustomButton[] decrementButtons = _decrementButtons;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < decrementButtons.Length)
			{
				decrementButtons[(nint)num4].enabled = _value > _minValue;
				decrementButtons = _decrementButtons;
				num3++;
				num4++;
			}
		}

		private void OnClickIncrement(int increaseValue)
		{
			UpdateValue(_value + increaseValue);
		}

		private void OnClickDecrement(int decreaseValue)
		{
			UpdateValue(_value - decreaseValue);
		}
	}
}
