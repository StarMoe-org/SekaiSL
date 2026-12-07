using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class CommunityReportDialog : Common2ButtonDialog
	{
		public enum DisplayCategory
		{
			Profile,
			UserName,
			Mysekai
		}

		private const float SHOW_TOGGLE_MESSAGE_POS_Y = 208f;

		private const float HIDE_TOGGLE_MESSAGE_POS_Y = 345f;

		private const float SHOW_TOGGLE_LIST_POS_Y = 0f;

		private const float HIDE_TOGGLE_LIST_POS_Y = 40f;

		private const int SHOW_TOGGLE_LIST_TOP = 31;

		private const int HIDE_TOGGLE_LIST_TOP = 68;

		private const int SHOW_TOGGLE_LIST_BOTTOM = 41;

		private const int HIDE_TOGGLE_LIST_BOTTOM = 68;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] checkBoxList;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform checkboxTextTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform checkboxListTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.VerticalLayoutGroup layoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggleGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject indexToggleGroupRoot;

		public global::System.Action<global::Sekai.CommunityReportUtility.CommunityReportCategory, global::System.Collections.Generic.List<global::Sekai.CommunityReportUtility.CommunityReportType>> OnClick;

		public void Setup([global::JetBrains.Annotations.NotNullAttribute] CommunityReportUtility.CommunityReportCategory[] categories)
		{
			global::UnityEngine.GameObject gameObject = indexToggleGroupRoot;
			int num = categories.Length;
			gameObject.SetActive(num > 1);
			SetupCategoryToggleGroup(categories);
			global::UnityEngine.RectTransform rectTransform = checkboxTextTransform;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = ((num <= 1) ? 345f : 208f)
			};
			global::UnityEngine.RectTransform rectTransform2 = checkboxListTransform;
			global::UnityEngine.Vector2 anchoredPosition2 = rectTransform2.anchoredPosition;
			rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition2.x,
				y = ((num <= 1) ? 40f : 0f)
			};
			layoutGroup.padding.top = ((num <= 1) ? 68 : 31);
			layoutGroup.padding.bottom = ((num <= 1) ? 68 : 41);
			positiveButton.enabled = false;
			global::System.Delegate obj = global::System.Delegate.Combine(onClickOK, (global::System.Action)(() =>
			{
				OnClick?.Invoke(GetSelectedCategory(), GetSelectCheckBoxIndexList());
			}));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				onClickOK = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onClickOK = null;
			}
			UIPartsCheckBox[] array = checkBoxList;
			if (array.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				UIPartsCheckBox uIPartsCheckBox = array[(nint)num2];
				global::System.Delegate obj2 = global::System.Delegate.Combine(uIPartsCheckBox.OnCheckValueChanged, (global::System.Action<bool>)((bool _) =>
				{
					positiveButton.enabled = checkBoxList.Any((UIPartsCheckBox c) => c.Check);
				}));
				global::System.Action<bool> action;
				if (obj2 is not null)
				{
					action = obj2 as global::System.Action<bool>;
					if (action == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					action = null;
				}
				uIPartsCheckBox.OnCheckValueChanged = action;
				if (num3 + 1 >= array.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		private void SetupCategoryToggleGroup([global::JetBrains.Annotations.NotNullAttribute] CommunityReportUtility.CommunityReportCategory[] categories)
		{
			toggleGroup.IndexToggles.ForEach((global::Sekai.UI.CustomToggle toggle, int index) =>
			{
				bool active;
				global::UnityEngine.GameObject gameObject;
				if (global::System.Enum.IsDefined(typeof(DisplayCategory), index))
				{
					if (this is null)
					{
						throw new global::System.NullReferenceException();
					}
					active = categories.Contains(((uint)index < 3u) ? ((CommunityReportUtility.CommunityReportCategory)(index + 1)) : CommunityReportUtility.CommunityReportCategory.None);
					gameObject = toggle.gameObject;
				}
				else
				{
					gameObject = toggle.gameObject;
					active = false;
				}
				gameObject.SetActive(active);
			});
		}

		private CommunityReportUtility.CommunityReportCategory ConvertToCommunityReportCategory(DisplayCategory displayCategory)
		{
			if ((uint)displayCategory <= 2u)
			{
				return (CommunityReportUtility.CommunityReportCategory)(displayCategory + 1);
			}
			return CommunityReportUtility.CommunityReportCategory.None;
		}

		private CommunityReportUtility.CommunityReportCategory GetSelectedCategory()
		{
			bool flag = global::System.Enum.IsDefined(typeof(DisplayCategory), toggleGroup.SelectedIndex);
			int selectedIndex = toggleGroup.SelectedIndex;
			if (flag)
			{
				if ((uint)selectedIndex > 2u)
				{
					return CommunityReportUtility.CommunityReportCategory.None;
				}
				return (CommunityReportUtility.CommunityReportCategory)(selectedIndex + 1);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"SelectedIndex {selectedIndex} is not defined in CategoryIndex enum.");
			return CommunityReportUtility.CommunityReportCategory.None;
		}

		private global::System.Collections.Generic.List<global::Sekai.CommunityReportUtility.CommunityReportType> GetSelectCheckBoxIndexList()
		{
			global::System.Collections.Generic.List<global::Sekai.CommunityReportUtility.CommunityReportType> list = new global::System.Collections.Generic.List<global::Sekai.CommunityReportUtility.CommunityReportType>();
			UIPartsCheckBox[] array = checkBoxList;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				if (array[(nint)num2].Check)
				{
					list.Add((CommunityReportUtility.CommunityReportType)num);
					array = checkBoxList;
				}
				num++;
				num2++;
			}
			return list;
		}
	}
}
