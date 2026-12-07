using System;
using System.Collections.Generic;
using UnityEngine;

namespace FancyScrollView
{
	public abstract class FancyScrollView<TItemData, TContext> : global::UnityEngine.MonoBehaviour where TContext : class, new()
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0.01f, 1f)]
		protected float cellInterval = 0.2f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		protected float scrollOffset = 0.5f;

		[global::UnityEngine.SerializeField]
		protected bool loop;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform cellContainer;

		private readonly global::System.Collections.Generic.IList<global::FancyScrollView.FancyCell<TItemData, TContext>> pool = new global::System.Collections.Generic.List<global::FancyScrollView.FancyCell<TItemData, TContext>>();

		protected bool initialized;

		protected float currentPosition;

		protected abstract global::UnityEngine.GameObject CellPrefab { get; }

		protected global::System.Collections.Generic.IList<TItemData> ItemsSource { get; set; } = new global::System.Collections.Generic.List<TItemData>();

		protected TContext Context { get; } = new TContext();

		protected virtual void Initialize()
		{
		}

		protected virtual void UpdateContents(global::System.Collections.Generic.IList<TItemData> itemsSource)
		{
			ItemsSource = itemsSource;
			Refresh();
		}

		protected virtual void Relayout()
		{
			UpdatePosition(currentPosition, forceRefresh: false);
		}

		protected virtual void Refresh()
		{
			UpdatePosition(currentPosition, forceRefresh: true);
		}

		protected virtual void UpdatePosition(float position)
		{
			UpdatePosition(position, forceRefresh: false);
		}

		private void UpdatePosition(float position, bool forceRefresh)
		{
			if (!initialized)
			{
				Initialize();
				initialized = true;
			}
			currentPosition = position;
			float num = cellInterval;
			float num2 = scrollOffset;
			global::System.Collections.Generic.IList<global::FancyScrollView.FancyCell<TItemData, TContext>> list = pool;
			float num3 = cellInterval;
			int count = list.Count;
			float num4 = cellInterval;
			if (((float)global::System.Math.Ceiling(position - num2 / num) - (position - num2 / num)) * num3 + num4 * (float)count < 1f)
			{
				ResizePool(((float)global::System.Math.Ceiling(position - num2 / num) - (position - num2 / num)) * num3);
			}
			float firstPosition = ((float)global::System.Math.Ceiling(position - num2 / num) - (position - num2 / num)) * num3;
			int firstIndex;
			if ((float)global::System.Math.Ceiling(position - num2 / num) == float.PositiveInfinity)
			{
				firstIndex = int.MinValue;
			}
			else
			{
				float num5 = (float)global::System.Math.Ceiling(position - num2 / num);
				firstIndex = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			UpdateCells(firstPosition, firstIndex, forceRefresh);
		}

		private void ResizePool(float firstPosition)
		{
			float num = cellInterval;
			int count = pool.Count;
			int num2;
			if ((float)global::System.Math.Ceiling((1f - firstPosition) / num) == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Ceiling((1f - firstPosition) / num);
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			if (num2 - count < 1)
			{
				return;
			}
			int num4 = 0;
			while (true)
			{
				FancyCell<TItemData, TContext> component = UnityEngine.Object.Instantiate(CellPrefab, cellContainer).GetComponent<FancyCell<TItemData, TContext>>();
				if (component == null)
				{
					break;
				}
				component.SetContext(Context);
				component.Initialize();
				component.SetVisible(visible: false);
				pool.Add(component);
				int num5 = num4 + 1;
				int num6;
				if ((float)global::System.Math.Ceiling((1f - firstPosition) / num) == float.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					float num7 = (float)global::System.Math.Ceiling((1f - firstPosition) / num);
					num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				if (num5 == num6 - count)
				{
					return;
				}
				num4++;
			}
			throw new global::UnityEngine.MissingComponentException($"FancyCell<{typeof(TItemData).FullName}, {typeof(TContext).FullName}> component not found in {CellPrefab.name}.");
		}

		private void UpdateCells(float firstPosition, int firstIndex, bool forceRefresh)
		{
			global::System.Collections.Generic.IList<global::FancyScrollView.FancyCell<TItemData, TContext>> list = pool;
			for (int num = 0; num < list.Count; list = pool, num++)
			{
				global::System.Collections.Generic.IList<global::FancyScrollView.FancyCell<TItemData, TContext>> list2 = pool;
				float num2 = cellInterval;
				int count = list2.Count;
				int index;
				if (count >= 1)
				{
					if ((uint)(num + firstIndex) >> 31 << 31 == 0)
					{
						int num3 = num + firstIndex;
						int num4 = num3;
						int num5 = num3;
						uint num6 = (uint)count;
						uint num7 = (uint)num5;
						index = num4 - (int)((num6 != 0) ? (num7 / num6) : 0) * count;
					}
					else
					{
						int num8 = num + firstIndex;
						int num9 = count;
						int num10 = num8 + 1;
						int num11 = num8 + 1;
						int num12 = count;
						int num13 = num11;
						index = num9 + (num10 - num12 switch
						{
							0 => 0, 
							-1 => -num13, 
							_ => num13 / num12, 
						} * count) + -1;
					}
				}
				else
				{
					index = 0;
				}
				int num14 = num + firstIndex;
				int num15 = (int)((uint)num14 >> 31);
				FancyCell<TItemData, TContext> fancyCell = list2[index];
				int num16;
				bool flag2;
				if (!loop)
				{
					bool flag = num15 != 0;
					num16 = num14;
					flag2 = flag;
					goto IL_0448;
				}
				int count2 = ItemsSource.Count;
				if (count2 >= 1)
				{
					if (num15 << 31 != 0)
					{
						int num17 = count2;
						int num18 = num14 + 1;
						int num19 = num14 + 1;
						int num20 = count2;
						int num21 = num19;
						bool flag3 = (uint)(num17 + (num18 - num20 switch
						{
							0 => 0, 
							-1 => -num21, 
							_ => num21 / num20, 
						} * count2) + -1) >> 31 != 0;
						int num22 = count2;
						int num23 = num14 + 1;
						int num24 = num14 + 1;
						int num25 = count2;
						int num26 = num24;
						num16 = num22 + (num23 - num25 switch
						{
							0 => 0, 
							-1 => -num26, 
							_ => num26 / num25, 
						} * count2) + -1;
						flag2 = flag3;
						goto IL_0448;
					}
					int num27 = num14;
					int num28 = num14;
					uint num29 = (uint)count2;
					uint num30 = (uint)num28;
					num16 = num27 - (int)((num29 != 0) ? (num30 / num29) : 0) * count2;
				}
				else
				{
					num16 = 0;
				}
				IL_0479:
				int count3 = ItemsSource.Count;
				if (num2 * (float)num + firstPosition > 1f || num16 >= count3)
				{
					goto IL_05ad;
				}
				if (forceRefresh || fancyCell.Index != num16 || !fancyCell.IsVisible)
				{
					fancyCell.Index = num16;
					fancyCell.SetVisible(visible: true);
					fancyCell.UpdateContent(ItemsSource[num16]);
				}
				fancyCell.UpdatePosition(num2 * (float)num + firstPosition);
				continue;
				IL_0448:
				if (!flag2)
				{
					goto IL_0479;
				}
				IL_05ad:
				fancyCell.SetVisible(visible: false);
			}
		}

		private int CircularIndex(int i, int size)
		{
			if (size >= 1)
			{
				if ((uint)i >> 31 << 31 == 0)
				{
					int num = i;
					int num2 = i;
					uint num3 = (uint)size;
					uint num4 = (uint)num2;
					return num - (int)((num3 != 0) ? (num4 / num3) : 0) * size;
				}
				int num5 = size;
				int num6 = i + 1;
				int num7 = i + 1;
				int num8 = size;
				int num9 = num7;
				return num5 + (num6 - num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} * size) + -1;
			}
			return 0;
		}
	}
	public abstract class FancyScrollView<TItemData> : FancyScrollView<TItemData, NullContext>
	{
	}
}
