using System;
using System.Collections.Generic;
using System.Linq;
using EasingCore;
using UnityEngine;

namespace FancyScrollView
{
	public abstract class FancyGridView<TItemData, TContext> : FancyScrollRect<TItemData[], TContext> where TContext : class, IFancyGridViewContext, new()
	{
		protected abstract class DefaultCellGroup : FancyCellGroup<TItemData, TContext>
		{
		}

		[global::UnityEngine.SerializeField]
		protected float startAxisSpacing;

		[global::UnityEngine.SerializeField]
		protected int startAxisCellCount;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Vector2 cellSize;

		private global::UnityEngine.GameObject cellGroupTemplate;

		protected sealed override global::UnityEngine.GameObject CellPrefab => cellGroupTemplate;

		protected override float CellSize
		{
			get
			{
				ScrollDirection scrollDirection = Scroller.ScrollDirection;
				float x = cellSize.x;
				float y = cellSize.y;
				return (scrollDirection != ScrollDirection.Horizontal) ? y : x;
			}
		}

		public int DataCount { get; private set; }

		protected override void Initialize()
		{
			base.Initialize();
			TContext context = Context;
			ScrollDirection scrollDirection = Scroller.ScrollDirection;
			context.ScrollDirection = scrollDirection;
			TContext context2 = Context;
			global::System.Func<int> getGroupCount = () => startAxisCellCount;
			context2.GetGroupCount = getGroupCount;
			TContext context3 = Context;
			global::System.Func<float> getStartAxisSpacing = () => startAxisSpacing;
			context3.GetStartAxisSpacing = getStartAxisSpacing;
			TContext context4 = Context;
			global::System.Func<float> getCellSize = () =>
			{
				if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
				ScrollDirection scrollDirection2 = Scroller.ScrollDirection;
				float y = cellSize.y;
				float x = cellSize.x;
				return (scrollDirection2 != ScrollDirection.Horizontal) ? x : y;
			};
			context4.GetCellSize = getCellSize;
			SetupCellTemplate();
		}

		protected abstract void SetupCellTemplate();

		protected virtual void Setup<TGroup>(FancyCell<TItemData, TContext> cellTemplate) where TGroup : FancyCell<TItemData[], TContext>
		{
			TContext context = Context;
			global::UnityEngine.GameObject cellTemplate2 = cellTemplate.gameObject;
			context.CellTemplate = cellTemplate2;
			TGroup val = new global::UnityEngine.GameObject("Group").AddComponent<TGroup>();
			cellGroupTemplate = val.gameObject;
			cellGroupTemplate.transform.SetParent(cellContainer, worldPositionStays: false);
			cellGroupTemplate.SetActive(value: false);
		}

		public virtual void UpdateContents(global::System.Collections.Generic.IList<TItemData> items)
		{
			DataCount = items.Count;
			UpdateContents((from @group in items.Select((TItemData item, int index) =>
				{
					(TItemData, int) tuple = default;
					return (item: item, index: index);
				}).GroupBy(((TItemData item, int index) x) =>
				{
					(TItemData, int) tuple = x;
					int itemLocal2 = tuple.Item2;
					int num = startAxisCellCount;
					int num2 = itemLocal2;
					int num3 = num;
					int num4 = num2;
					return num3 switch
					{
						0 => 0, 
						-1 => -num4, 
						_ => num4 / num3, 
					};
				}, ((TItemData item, int index) x) =>
				{
					(TItemData, int) tuple = x;
					return tuple.Item1;
				})
				select @group.ToArray()).ToArray());
		}

		public override void JumpTo(int itemIndex, float alignment = 0.5f)
		{
			int num = startAxisCellCount;
			int num2 = itemIndex;
			int num3 = num;
			int num4 = num2;
			base.JumpTo(num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			}, alignment);
		}

		public override void ScrollTo(int itemIndex, float duration, float alignment = 0.5f, global::System.Action onComplete = null)
		{
			int num = startAxisCellCount;
			int num2 = itemIndex;
			int num3 = num;
			int num4 = num2;
			base.ScrollTo(num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			}, duration, alignment, onComplete);
		}

		public override void ScrollTo(int itemIndex, float duration, global::EasingCore.Ease easing, float alignment = 0.5f, global::System.Action onComplete = null)
		{
			int num = startAxisCellCount;
			int num2 = itemIndex;
			int num3 = num;
			int num4 = num2;
			base.ScrollTo(num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			}, duration, easing, alignment, onComplete);
		}

		protected FancyGridView()
		{
			cellSize.y = 100f;
			startAxisCellCount = 4;
			cellSize.x = 100f;
		}
	}
	public abstract class FancyGridView<TItemData> : FancyGridView<TItemData, FancyGridViewContext>
	{
	}
}
