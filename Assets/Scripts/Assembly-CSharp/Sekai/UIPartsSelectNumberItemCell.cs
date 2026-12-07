using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsSelectNumberItemCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public int ItemId { get; set; }

			public int ItemNum { get; set; }

			public string ItemName { get; set; }

			public int ItemValue { get; set; }

			public int ItemSelectNum { get; set; }

			public int SliderMaxValue { get; set; }

			public bool ShowUnderLine { get; set; }

			public UserResource UserResource { get; set; }

			protected ViewData()
			{
			}

			public ViewData(int itemId, int itemNum, string itemName, int itemValue, int itemSelectNum, bool showUnderLine = true)
			{
				ItemName = itemName;
				ItemId = itemId;
				ItemNum = itemNum;
				ItemValue = itemValue;
				ItemSelectNum = itemSelectNum;
				ShowUnderLine = showUnderLine;
			}

			protected void SetData(int itemId, int itemNum, string itemName, int itemValue, int itemSelectNum, bool showUnderLine = true)
			{
				ItemName = itemName;
				ItemId = itemId;
				ItemNum = itemNum;
				ItemValue = itemValue;
				ItemSelectNum = itemSelectNum;
				ShowUnderLine = showUnderLine;
			}

			public virtual void SetSliderMaxValueByMaxExp(int maxExp)
			{
				int num = ItemValue;
				int num2 = ItemNum;
				int num3;
				if ((float)global::System.Math.Ceiling((float)maxExp / (float)num) == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = (float)global::System.Math.Ceiling((float)maxExp / (float)num);
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				int num5;
				if (num3 < 0)
				{
					num5 = 0;
				}
				else
				{
					int num6;
					if ((float)global::System.Math.Ceiling((float)maxExp / (float)num) == float.PositiveInfinity)
					{
						num6 = int.MinValue;
					}
					else
					{
						float num7 = (float)global::System.Math.Ceiling((float)maxExp / (float)num);
						num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
					}
					if (num6 > num2)
					{
						num5 = num2;
					}
					else if ((float)global::System.Math.Ceiling((float)maxExp / (float)num) == float.PositiveInfinity)
					{
						num5 = int.MinValue;
					}
					else
					{
						float num8 = (float)global::System.Math.Ceiling((float)maxExp / (float)num);
						num5 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
					}
				}
				SliderMaxValue = num5;
			}

			public void ResetSelectNum()
			{
				ItemSelectNum = 0;
			}
		}

		[global::UnityEngine.SerializeField]
		private UIPartsItemThumbnail item;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider slider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh numText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsNumericInputField inputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh inputText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton incrementButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton decrementButton;

		protected ViewData viewData;

		public global::System.Action OnChangeSelectedItem;

		public global::System.Func<global::Sekai.UIPartsSelectNumberItemCell.ViewData, int> OnGetItemSelectNumMax;

		private long _seInterval;

		private bool _playedSe;

		private void Update()
		{
			if (_playedSe)
			{
				long num = _seInterval;
				if (num == 0L)
				{
					num = (_seInterval = TimeUtility.GetCurrentTimestamp());
				}
				if (num + 100L <= TimeUtility.GetCurrentTimestamp())
				{
					_playedSe = false;
					_seInterval = 0L;
				}
			}
		}

		public void Setup(ViewData data)
		{
			this.viewData = data;
			ViewData viewData = this.viewData;
			item.Setup(viewData.UserResource);
			item.SetupCountText(data.ItemNum);
			itemNameText.text = data.ItemName;
			SetSlider();
			incrementButton.RemoveAllAndAddListener(OnClickIncrement);
			decrementButton.RemoveAllAndAddListener(OnClickDecrement);
			ViewData viewData2 = this.viewData;
			inputField.Initialize(viewData2.SliderMaxValue, 0, UpdateSelectedNum);
			UpdateItemSelectNumDisplay();
		}

		private void SetSlider()
		{
			slider.onValueChanged.RemoveAllListeners();
			global::Sekai.UI.CustomSlider customSlider = slider;
			customSlider.IsSEPlaying = true;
			customSlider.minValue = 0f;
			ViewData viewData = this.viewData;
			slider.maxValue = viewData.SliderMaxValue;
			ViewData viewData2 = this.viewData;
			slider.value = viewData2.ItemSelectNum;
			slider.onValueChanged.AddListener(OnValueChange);
		}

		private void OnValueChange(float num)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount() && !global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ControledSelectable)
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
				UpdateSelectedNum(num2);
			}
		}

		private void UpdateSelectedNum(int num)
		{
			float num2 = num;
			int valueChangeNum = GetValueChangeNum((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			if (enabled)
			{
				if (!slider.IsSEPlaying)
				{
					UpdateItemSelectNum(valueChangeNum);
					return;
				}
				if (valueChangeNum == viewData.ItemSelectNum)
				{
					UpdateItemSelectNum(valueChangeNum);
					return;
				}
				if (_playedSe)
				{
					UpdateItemSelectNum(valueChangeNum);
					return;
				}
				_playedSe = true;
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(SoundDefine.SE_GAUGE_COUNT);
			}
			UpdateItemSelectNum(valueChangeNum);
		}

		public virtual int GetValueChangeNum(float num)
		{
			int itemSelectNumMax = GetItemSelectNumMax();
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
			int result;
			if (num2 < 0)
			{
				result = 0;
			}
			else
			{
				int num4;
				if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = (float)global::System.Math.Floor(num);
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				if (num4 > itemSelectNumMax)
				{
					result = itemSelectNumMax;
				}
				else if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num6 = (float)global::System.Math.Floor(num);
					result = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
			}
			return result;
		}

		private void OnClickIncrement()
		{
			IncrementSelectNum();
		}

		protected virtual void IncrementSelectNum()
		{
			ChangeItemSelectNum(1);
		}

		private void OnClickDecrement()
		{
			DecrementSelectNum();
		}

		protected virtual void DecrementSelectNum()
		{
			ChangeItemSelectNum(-1);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickMax()
		{
			UpdateItemSelectNum(GetItemSelectNumMax());
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickMin()
		{
			UpdateItemSelectNum(0);
		}

		private void ChangeItemSelectNum(int delta)
		{
			int itemSelectNum = viewData.ItemSelectNum;
			int itemSelectNumMax = GetItemSelectNumMax();
			UpdateItemSelectNum((itemSelectNum + delta >= 0) ? ((itemSelectNum + delta <= itemSelectNumMax) ? (itemSelectNum + delta) : itemSelectNumMax) : 0);
		}

		protected virtual int GetItemSelectNumMax()
		{
			return OnGetItemSelectNumMax(viewData);
		}

		protected internal void UpdateItemSelectNum(int num)
		{
			viewData.ItemSelectNum = num;
			global::CP.SystemUtility.SafeCallback(OnChangeSelectedItem);
			UpdateItemSelectNumDisplay();
		}

		public void UpdateItemSelectNumDisplay()
		{
			ViewData viewData = this.viewData;
			slider.value = viewData.ItemSelectNum;
			ViewData viewData2 = this.viewData;
			inputField.SetNumber(viewData2.ItemSelectNum);
			int itemSelectNum = this.viewData.ItemSelectNum;
			numText.SetText(itemSelectNum.ToString());
		}
	}
}
