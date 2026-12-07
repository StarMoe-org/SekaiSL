using System;
using CP;
using UnityEngine;

namespace Sekai.UI
{
	public class LiveBoostRecoverListCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public int ItemId { get; private set; }

			public int ItemNum { get; private set; }

			public string ItemName { get; private set; }

			public int ItemValue { get; private set; }

			public int ItemSelectNum { get; set; }

			public int ItemSeq { get; private set; }

			public global::Sekai.UserResource UserResource { get; set; }

			protected ViewData()
			{
			}

			public ViewData(int itemId, int itemNum, string itemName, int itemValue, int itemSelectNum, int itemSeq)
			{
				ItemName = itemName;
				ItemId = itemId;
				ItemNum = itemNum;
				ItemValue = itemValue;
				ItemSelectNum = itemSelectNum;
				ItemSeq = itemSeq;
			}

			protected void SetData(int itemId, int itemNum, string itemName, int itemValue, int itemSelectNum, int itemSeq)
			{
				ItemName = itemName;
				ItemId = itemId;
				ItemNum = itemNum;
				ItemValue = itemValue;
				ItemSelectNum = itemSelectNum;
				ItemSeq = itemSeq;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail item;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh itemNameText;

		[global::UnityEngine.SerializeField]
		private UIPartsSelectCost uiPartsSelectCost;

		protected ViewData viewData;

		public global::System.Action OnChangeSelectedItem;

		public global::System.Func<global::Sekai.UI.LiveBoostRecoverListCell.ViewData, int> OnGetItemSelectNumMax;

		public void Setup(ViewData data, bool couldUseItem)
		{
			this.viewData = data;
			ViewData viewData = this.viewData;
			item.Setup(viewData.UserResource);
			item.SetupCountText(data.ItemNum);
			itemNameText.text = data.ItemName;
			SetSlider(couldUseItem);
		}

		public void SetSlider(bool couldUseItem)
		{
			ViewData viewData = this.viewData;
			if (viewData != null)
			{
				UIPartsSelectCost.ViewData data = new UIPartsSelectCost.ViewData(viewData.ItemSelectNum, 0, GetItemSelectNumMax(), (int num) =>
				{
					UpdateItemSelectNum(GetValueChangeNum(num));
				});
				uiPartsSelectCost.Setup(data);
				uiPartsSelectCost.SetEnabledIncrementButton(couldUseItem);
			}
		}

		private void OnValueChange(float num)
		{
			UpdateItemSelectNum(GetValueChangeNum(num));
		}

		private void OnEndEditField(string text)
		{
			int num;
			if (int.TryParse(text, out var result))
			{
				int sliderMaxValue = uiPartsSelectCost.SliderMaxValue;
				num = ((result >= 0) ? ((result <= sliderMaxValue) ? result : sliderMaxValue) : 0);
			}
			else
			{
				num = viewData.ItemSelectNum;
			}
			UpdateItemSelectNum(num);
		}

		protected virtual int GetValueChangeNum(float num)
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

		protected virtual int GetItemSelectNumMax()
		{
			return OnGetItemSelectNumMax(viewData);
		}

		protected void UpdateItemSelectNum(int num)
		{
			viewData.ItemSelectNum = num;
			global::CP.SystemUtility.SafeCallback(OnChangeSelectedItem);
		}
	}
}
