using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SliderWithInterlockingGauge : global::UnityEngine.MonoBehaviour
	{
		private const int SLIDER_MAX_VALUE = 999999;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider _slider;

		[global::UnityEngine.SerializeField]
		private UIPartsGauge _gauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _inputField;

		private int _sliderMaxValue;

		private int _gaugeValue;

		private global::System.Collections.Generic.List<int> _gaugeValues;

		private int _totalGaugeValue;

		private int _currentGaugeIndex;

		private global::System.Action<int, int, int> _onChangeSliderValue;

		private int _currentGaugeValue;

		private int _currentSliderValue;

		public int CurrentSliderValue => _currentSliderValue;

		public void Initialize(int sliderMaxValue, int gaugeValue, global::System.Collections.Generic.List<int> gaugeValues, global::System.Action<int, int, int> onChangeSliderValue)
		{
			_sliderMaxValue = global::System.Math.Min(sliderMaxValue, 999999);
			_gaugeValue = gaugeValue;
			_gaugeValues = gaugeValues;
			_onChangeSliderValue = onChangeSliderValue;
			int totalGaugeValue = _gaugeValues.Sum();
			global::Sekai.UI.CustomSlider slider = _slider;
			_totalGaugeValue = totalGaugeValue;
			slider.maxValue = _sliderMaxValue;
			_slider.value = 0f;
			_slider.onValueChanged.RemoveAllListeners();
			_slider.onValueChanged.AddListener(OnSliderValueChanged);
			_gauge.Setup(gaugeValue, gaugeValues[0]);
			_inputField.onEndEdit.AddListener(OnEndEditField);
			_inputField.text = 0.ToString();
		}

		public void Increment(int value)
		{
			int currentSliderValue = _currentSliderValue;
			_currentSliderValue = currentSliderValue + value;
			int num = global::System.Math.Min(currentSliderValue + value, _sliderMaxValue);
			float num2 = num;
			_currentSliderValue = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			float num3 = num;
			OnSliderValueChanged((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			SetSliderValue(_currentSliderValue);
		}

		public void Decrement(int value)
		{
			int currentSliderValue = _currentSliderValue;
			_currentSliderValue = currentSliderValue - value;
			SetSliderValue(_currentSliderValue = global::System.Math.Max(currentSliderValue - value, 0));
		}

		private void OnEndEditField(string text)
		{
			int sliderValue;
			if (int.TryParse(text, out var result))
			{
				int sliderMaxValue = _sliderMaxValue;
				_slider.value = ((result >= 0) ? ((result <= sliderMaxValue) ? result : sliderMaxValue) : 0);
				sliderValue = ((result >= 0) ? ((result <= sliderMaxValue) ? result : sliderMaxValue) : 0);
			}
			else
			{
				sliderValue = _currentSliderValue;
			}
			SetSliderValue(sliderValue);
		}

		public void SetSliderValue(int value)
		{
			_slider.value = global::System.Math.Min(value, _sliderMaxValue);
			_inputField.text = ((int)value).ToString();
		}

		public void SetGaugeColor(global::UnityEngine.Color color)
		{
			_gauge.ChangeGaugeColor(color);
		}

		private void OnSliderValueChanged(float value)
		{
			int currentSliderValue;
			if (value == float.PositiveInfinity)
			{
				currentSliderValue = int.MinValue;
			}
			else
			{
				currentSliderValue = ((value == value) ? ((!(value < 2.1474836E+09f)) ? int.MaxValue : ((value > -2.1474836E+09f) ? ((int)value) : int.MinValue)) : 0);
			}
			_currentSliderValue = currentSliderValue;
			int sliderValue;
			if (value == float.PositiveInfinity)
			{
				sliderValue = int.MinValue;
			}
			else
			{
				sliderValue = ((value == value) ? ((!(value < 2.1474836E+09f)) ? int.MaxValue : ((value > -2.1474836E+09f) ? ((int)value) : int.MinValue)) : 0);
			}
			OnSliderValueChanged(sliderValue);
		}

		private void OnSliderValueChanged(int sliderValue)
		{
			int gaugeValue = _gaugeValue;
			int totalGaugeValue = _totalGaugeValue;
			if (gaugeValue + sliderValue < totalGaugeValue)
			{
				int num = CalcGaugeTotalCount(gaugeValue + sliderValue, out var totalValue);
				int num2;
				if (num < 1)
				{
					num2 = gaugeValue + sliderValue;
				}
				else
				{
					int num3 = _gaugeValues[num];
					num2 = gaugeValue + sliderValue - totalValue + num3;
				}
				global::System.Collections.Generic.List<int> gaugeValues = _gaugeValues;
				_currentGaugeValue = num2;
				_gauge.Setup((float)num2 / (float)gaugeValues[num]);
				global::Sekai.UI.CustomInputFieldTextMesh inputField = _inputField;
				_currentGaugeIndex = num;
				inputField.text = _currentSliderValue.ToString();
				global::System.Action<int, int, int> onChangeSliderValue = _onChangeSliderValue;
				if (onChangeSliderValue != null)
				{
					onChangeSliderValue(arg1: _currentSliderValue, arg2: _currentGaugeIndex, arg3: _currentGaugeValue);
				}
			}
			else
			{
				SetSliderValue(totalGaugeValue);
				_gauge.Setup(1f);
				int totalGaugeValue2 = _totalGaugeValue;
				global::System.Action<int, int, int> onChangeSliderValue2 = _onChangeSliderValue;
				_currentSliderValue = totalGaugeValue2;
				if (onChangeSliderValue2 != null)
				{
					global::System.Collections.Generic.List<int> gaugeValues2 = _gaugeValues;
					onChangeSliderValue2(totalGaugeValue2, gaugeValues2.Count + -1, gaugeValues2.Last());
				}
			}
		}

		private int CalcGaugeTotalCount(int sliderValue, out int totalValue)
		{
			global::System.Collections.Generic.List<int> gaugeValues = _gaugeValues;
			int num = 0;
			int num2 = 0;
			while (true)
			{
				if (num < gaugeValues.Count)
				{
					int num3 = gaugeValues[num];
					if (num3 + num2 <= sliderValue)
					{
						gaugeValues = _gaugeValues;
						num++;
						num2 = num3 + num2;
						continue;
					}
					gaugeValues = _gaugeValues;
					totalValue = num3 + num2;
					break;
				}
				totalValue = num2;
				break;
			}
			return global::System.Math.Min(num, gaugeValues.Count + -1);
		}
	}
}
