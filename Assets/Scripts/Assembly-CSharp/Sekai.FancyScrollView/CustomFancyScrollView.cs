using System;
using System.Collections.Generic;
using EasingCore;
using FancyScrollView;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.FancyScrollView
{
	public abstract class CustomFancyScrollView<TItemData, TContext> : global::FancyScrollView.FancyScrollView<TItemData, TContext> where TContext : class, new()
	{
		[global::UnityEngine.SerializeField]
		protected global::FancyScrollView.Scroller scroller;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _rightArrowButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _leftArrowButton;

		protected global::System.Action<int> onUpdateSelection;

		protected global::System.Action<int> onSelectionChanged;

		public int CurrentIndex { get; protected set; }

		public void SetOnSelectionChanged(global::System.Action<int> onSelectionChanged)
		{
			this.onSelectionChanged = onSelectionChanged;
		}

		protected override void Initialize()
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.Initialize();
			if (_rightArrowButton != null)
			{
				_rightArrowButton.RemoveAllAndAddListener(() =>
				{
					OnClickRightArrowButton(CurrentIndex);
				});
			}
			if (_leftArrowButton != null)
			{
				_leftArrowButton.RemoveAllAndAddListener(() =>
				{
					OnClickLeftArrowButton(CurrentIndex);
				});
			}
			scroller.OnValueChanged(UpdatePosition);
			scroller.OnSelectionChanged(UpdateSelection);
		}

		public virtual void SelectCell(int index)
		{
			if ((uint)index >> 31 << 31 != 0 || ItemsSource.Count < index)
			{
				return;
			}
			int fixedIndex = GetFixedIndex(index);
			global::FancyScrollView.Scroller scroller = this.scroller;
			CurrentIndex = fixedIndex;
			scroller.ScrollTo(index, 0.35f, global::EasingCore.Ease.OutCubic);
			_leftArrowButton.SetActive((index | (loop ? 1 : 0)) != 0);
			bool flag = loop;
			global::Sekai.UI.CustomButton customButton = _rightArrowButton;
			bool active;
			if (flag)
			{
				active = true;
			}
			else
			{
				int count = ItemsSource.Count;
				if (customButton is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Sekai.UI.CustomButton obj = (flag ? null : customButton);
				active = count + -1 != index;
				customButton = obj;
			}
			customButton.SetActive(active);
			onSelectionChanged?.Invoke(CurrentIndex);
		}

		public virtual void SelectCellImmediate(int index)
		{
			if ((uint)index >> 31 << 31 != 0 || ItemsSource.Count < index)
			{
				return;
			}
			int fixedIndex = GetFixedIndex(index);
			global::FancyScrollView.Scroller scroller = this.scroller;
			CurrentIndex = fixedIndex;
			scroller.ScrollTo(index, 0f);
			_leftArrowButton.SetActive((index | (loop ? 1 : 0)) != 0);
			bool flag = loop;
			global::Sekai.UI.CustomButton customButton = _rightArrowButton;
			bool active;
			if (flag)
			{
				active = true;
			}
			else
			{
				int count = ItemsSource.Count;
				if (customButton is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Sekai.UI.CustomButton obj = (flag ? null : customButton);
				active = count + -1 != index;
				customButton = obj;
			}
			customButton.SetActive(active);
			onSelectionChanged?.Invoke(CurrentIndex);
		}

		public void SetActive(bool value)
		{
			gameObject.SetActive(value);
		}

		private void UpdateSelection(int index)
		{
			if (CurrentIndex != index)
			{
				onUpdateSelection?.Invoke(index);
				Refresh();
			}
		}

		public void UpdateData(global::System.Collections.Generic.IList<TItemData> items)
		{
			UpdateContents(items);
			scroller.SetTotalCount(items.Count);
		}

		public void SetDraggable(bool enable)
		{
			scroller.Draggable = enable;
		}

		private int GetFixedIndex(int index)
		{
			global::System.Collections.Generic.IList<TItemData> itemsSource = ItemsSource;
			bool flag = loop;
			int count = itemsSource.Count;
			if (flag)
			{
				if (count + -1 >= index)
				{
					if ((uint)index >> 31 << 31 == 0)
					{
						return index;
					}
					return ItemsSource.Count + -1;
				}
			}
			else if ((uint)index >> 31 << 31 == 0)
			{
				return (count + -1 >= index) ? index : (count + -1);
			}
			return 0;
		}

		private void OnClickRightArrowButton(int index)
		{
			int fixedIndex = GetFixedIndex(index + 1);
			if (fixedIndex != index)
			{
				SelectCell(fixedIndex);
			}
		}

		private void OnClickLeftArrowButton(int index)
		{
			int fixedIndex = GetFixedIndex(index + -1);
			if (fixedIndex != index)
			{
				SelectCell(fixedIndex);
			}
		}
	}
}
