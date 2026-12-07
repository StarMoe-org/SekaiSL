using System;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsSelectCost : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public int SelectedNum { get; private set; }

			public int MinNum { get; private set; }

			public int MaxNum { get; private set; }

			public bool IsPlaySliderSe { get; }

			private global::System.Action<int> onChangeSelectedItem { get; }

			public ViewData(int selectedNum, int minNum, int maxNum, global::System.Action<int> onChangeSelectedItem, bool isPlaySliderSe = true)
			{
				this.onChangeSelectedItem = onChangeSelectedItem;
				SelectedNum = selectedNum;
				MinNum = minNum;
				MaxNum = maxNum;
				IsPlaySliderSe = isPlaySliderSe;
			}

			public void SetSelectedNum(int num)
			{
				SelectedNum = num;
			}

			public void SetMinNum(int num)
			{
				MinNum = num;
			}

			public void SetMaxNum(int num)
			{
				MaxNum = num;
			}

			public void InvokeChangeSelectedItem(int num)
			{
				onChangeSelectedItem?.Invoke(num);
			}
		}

		[global::UnityEngine.SerializeField]
		private CustomSlider slider;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh numText;

		[global::UnityEngine.SerializeField]
		private CustomButton decrementButton;

		[global::UnityEngine.SerializeField]
		private CustomButton incrementButton;

		[global::UnityEngine.SerializeField]
		private UIPartsNumericInputField inputField;

		[global::UnityEngine.SerializeField]
		private bool useInputField;

		private ViewData viewData;

		private long _seInterval;

		private bool _playedSe;

		public int SliderMaxValue
		{
			get
			{
				float maxValue = slider.maxValue;
				int result;
				if (maxValue == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num = maxValue;
					result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public int SliderMinValue
		{
			get
			{
				float minValue = slider.minValue;
				int result;
				if (minValue == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num = minValue;
					result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public int SliderValue
		{
			get
			{
				float value = slider.value;
				int result;
				if (value == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num = value;
					result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		private bool isEnabledInputField
		{
			get
			{
				if (inputField != null)
				{
					return useInputField;
				}
				return false;
			}
		}

		public void Setup(ViewData data)
		{
			viewData = data;
			SetSlider();
			UpdateItemSelectNumDisplay();
			if (isEnabledInputField)
			{
				inputField.SetActive(isEnabledInputField);
			}
			numText.SetActive(!isEnabledInputField);
			if (isEnabledInputField)
			{
				inputField.Initialize(min: data.MinNum, max: data.MaxNum, onValueChanged: (int value) =>
				{
					UpdateSelectedNum(value);
				});
				inputField.SetNumber(data.SelectedNum);
			}
			decrementButton.RemoveAllAndAddListener(OnClickDecrement);
			incrementButton.RemoveAllAndAddListener(OnClickIncrement);
		}

		public void Refresh(int selectedNum)
		{
			UpdateItemSelectNum(selectedNum);
		}

		public void RefreshWithoutNotify(int value, int min, int max)
		{
			ViewData viewData = this.viewData;
			viewData.SetMinNum(min);
			viewData.SetMaxNum(max);
			slider.minValue = min;
			ViewData viewData2 = this.viewData;
			slider.maxValue = viewData2.MaxNum;
			ViewData viewData3 = this.viewData;
			int minNum = viewData3.MinNum;
			int maxNum = viewData3.MaxNum;
			viewData3.SetSelectedNum((minNum > value) ? minNum : ((maxNum >= value) ? value : maxNum));
			UpdateItemSelectNumDisplay();
		}

		public void UpdateSelectedNum(int value)
		{
			ViewData viewData = this.viewData;
			int minNum = viewData.MinNum;
			int maxNum = viewData.MaxNum;
			if (IsOverEightDigit((minNum > value) ? minNum : ((maxNum >= value) ? value : maxNum)))
			{
				int maxNum2 = this.viewData.MaxNum;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (global::System.Math.Abs((float)maxNum2 - (float)((minNum > value) ? minNum : ((maxNum >= value) ? value : maxNum))) < ((!(((!(global::System.Math.Abs((float)((minNum > value) ? minNum : ((maxNum >= value) ? value : maxNum))) > global::System.Math.Abs((float)maxNum2))) ? global::System.Math.Abs((float)maxNum2) : global::System.Math.Abs((float)((minNum > value) ? minNum : ((maxNum >= value) ? value : maxNum)))) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs((float)((minNum > value) ? minNum : ((maxNum >= value) ? value : maxNum))) > global::System.Math.Abs((float)maxNum2))) ? global::System.Math.Abs((float)maxNum2) : global::System.Math.Abs((float)((minNum > value) ? minNum : ((maxNum >= value) ? value : maxNum)))) * 1E-06f)))
				{
					goto IL_038d;
				}
			}
			if (enabled && slider.IsSEPlaying)
			{
				int selectedNum = this.viewData.SelectedNum;
				if (((minNum > value) ? minNum : ((maxNum >= value) ? value : maxNum)) != selectedNum && !_playedSe)
				{
					_playedSe = true;
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(global::Sekai.SoundDefine.SE_GAUGE_COUNT);
				}
			}
			IL_038d:
			if (isEnabledInputField)
			{
				inputField.SetNumber((minNum > value) ? minNum : ((maxNum >= value) ? value : maxNum));
			}
			UpdateItemSelectNum((minNum > value) ? minNum : ((maxNum >= value) ? value : maxNum));
		}

		public void ApplySliderSESetting()
		{
			ViewData viewData = this.viewData;
			slider.IsSEPlaying = viewData.IsPlaySliderSe;
		}

		public void DisableSliderSE()
		{
			slider.IsSEPlaying = false;
		}

		private void Update()
		{
			if (_playedSe)
			{
				long num = _seInterval;
				if (num == 0L)
				{
					num = (_seInterval = global::Sekai.TimeUtility.GetCurrentTimestamp());
				}
				if (num + 100L <= global::Sekai.TimeUtility.GetCurrentTimestamp())
				{
					_playedSe = false;
					_seInterval = 0L;
				}
			}
		}

		private void SetSlider()
		{
			slider.onValueChanged.RemoveAllListeners();
			ViewData viewData = this.viewData;
			CustomSlider customSlider = slider;
			customSlider.IsSEPlaying = viewData.IsPlaySliderSe;
			customSlider.minValue = viewData.MinNum;
			ViewData viewData2 = this.viewData;
			slider.maxValue = viewData2.MaxNum;
			ViewData viewData3 = this.viewData;
			slider.value = viewData3.SelectedNum;
			slider.onValueChanged.AddListener(OnValueChange);
			slider.SetOnValueChangeEvent();
			slider.SetOnDrag(OnDragSlider);
		}

		private void OnDragSlider(float num)
		{
			if (!IsOverEightDigit(num))
			{
				return;
			}
			int maxNum = viewData.MaxNum;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			int value;
			if (global::System.Math.Abs((float)maxNum - num) < ((!(((!(global::System.Math.Abs(num) > global::System.Math.Abs((float)maxNum))) ? global::System.Math.Abs((float)maxNum) : global::System.Math.Abs(num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num) > global::System.Math.Abs((float)maxNum))) ? global::System.Math.Abs((float)maxNum) : global::System.Math.Abs(num)) * 1E-06f)))
			{
				value = viewData.MaxNum;
			}
			else
			{
				int num2;
				if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float num3 = (float)global::System.Math.Floor(num);
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				value = num2;
			}
			UpdateSelectedNum(value);
		}

		private bool IsOverEightDigit(float num)
		{
			int num2;
			if ((float)global::System.Math.Floor(global::System.Math.Abs(num)) == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Floor(global::System.Math.Abs(num));
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			return ((int)num2).ToString().Length > 7;
		}

		private void OnValueChange(float num)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount() && !global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ControledSelectable)
			{
				int value;
				if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
				{
					value = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Floor(num);
					value = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				UpdateSelectedNum(value);
			}
		}

		private void OnClickIncrement()
		{
			ChangeItemSelectNum(viewData.SelectedNum + 1);
		}

		private void OnClickDecrement()
		{
			ChangeItemSelectNum(viewData.SelectedNum + -1);
		}

		private void ChangeItemSelectNum(int delta)
		{
			ViewData viewData = this.viewData;
			int minNum = viewData.MinNum;
			int maxNum = viewData.MaxNum;
			UpdateItemSelectNum((minNum > delta) ? minNum : ((maxNum >= delta) ? delta : maxNum));
		}

		private int GetSelectedNum(int num)
		{
			ViewData viewData = this.viewData;
			int minNum = viewData.MinNum;
			int maxNum = viewData.MaxNum;
			return (minNum > num) ? minNum : ((maxNum >= num) ? num : maxNum);
		}

		private void UpdateItemSelectNum(int num)
		{
			ViewData viewData = this.viewData;
			viewData.SetSelectedNum(num);
			viewData.InvokeChangeSelectedItem(num);
			UpdateItemSelectNumDisplay();
		}

		private void UpdateItemSelectNumDisplay()
		{
			int selectedNum = this.viewData.SelectedNum;
			float num = selectedNum;
			if (selectedNum == ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0))
			{
				slider.value = selectedNum;
			}
			if (isEnabledInputField)
			{
				ViewData viewData = this.viewData;
				inputField.SetNumber(viewData.SelectedNum);
			}
			int selectedNum2 = this.viewData.SelectedNum;
			numText.SetText(selectedNum2.ToString());
			UpdateButtonEnable();
		}

		private void UpdateButtonEnable()
		{
			ViewData viewData = this.viewData;
			CustomButton customButton = incrementButton;
			int maxNum = viewData.MaxNum;
			customButton.enabled = viewData.SelectedNum < maxNum;
			ViewData viewData2 = this.viewData;
			decrementButton.enabled = viewData2.SelectedNum > viewData2.MinNum;
		}

		public void SetSliderPositionOneValueMax()
		{
			slider.SetSliderPositionOneValueMax();
		}

		public void SetEnabledIncrementButton(bool isEnabled)
		{
			incrementButton.enabled = isEnabled;
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}
	}
}
