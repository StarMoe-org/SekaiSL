using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.ScrollRect))]
	public class FixedSizeReuseScroller : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class UpdateItemEvent : global::UnityEngine.Events.UnityEvent<int, int, global::UnityEngine.GameObject>
		{
		}

		[global::System.SerializableAttribute]
		public class DisableItemEvent : global::UnityEngine.Events.UnityEvent<int, global::UnityEngine.GameObject>
		{
		}

		public enum DirectionType
		{
			Vertical,
			Horizontal
		}

		[global::System.SerializableAttribute]
		public class LayoutInfo
		{
			[global::UnityEngine.MinAttribute(1f)]
			public int splitCount = 1;

			public global::UnityEngine.Vector2 itemSpacing = global::UnityEngine.Vector2.zero;
		}

		[global::System.SerializableAttribute]
		public struct UpdateItemInfo
		{
			public int dataIndex;

			public int itemIndex;

			public global::UnityEngine.GameObject instance;
		}

		[global::System.SerializableAttribute]
		public struct DisableItemInfo
		{
			public int itemIndex;

			public global::UnityEngine.GameObject instance;
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ScrollRect scrollRect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform prefab;

		[global::UnityEngine.SerializeField]
		private DirectionType baseDirectionType;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("updateItemTimingRowCount")]
		[global::UnityEngine.SerializeField]
		private int updateItemTimingOffsetCount = 1;

		[global::UnityEngine.SerializeField]
		private LayoutInfo layoutInfo;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectOffset padding;

		private int poolCount = 7;

		private int allDataCount;

		private global::UnityEngine.RectTransform[] poolItems;

		private int currentDataIndex;

		private float decrementPerFrame;

		public global::UnityEngine.Events.UnityEvent onScrollItem;

		public UpdateItemEvent onUpdateItem;

		public DisableItemEvent onDisableItem;

		private float prevNormalizedContentPosition;

		public int PoolCount => poolCount;

		public global::UnityEngine.Vector2 NormalzeScrollPosition
		{
			get
			{
				return scrollRect.normalizedPosition;
			}
			set
			{
				scrollRect.normalizedPosition = value;
			}
		}

		public global::UnityEngine.Vector2 Velocity
		{
			get
			{
				return scrollRect.velocity;
			}
			set
			{
				scrollRect.velocity = value;
			}
		}

		public bool Vertical
		{
			get
			{
				return scrollRect.vertical;
			}
			set
			{
				scrollRect.vertical = value;
			}
		}

		public bool Horizontal
		{
			get
			{
				return scrollRect.horizontal;
			}
			set
			{
				scrollRect.horizontal = value;
			}
		}

		public bool TryGetPoolItemAt(int index, out global::UnityEngine.GameObject obj)
		{
			global::UnityEngine.RectTransform[] array = poolItems;
			if (array != null)
			{
				if (array.Length <= index)
				{
					obj = null;
				}
				else
				{
					obj = array[index].gameObject;
				}
			}
			else
			{
				obj = null;
			}
			return obj != null;
		}

		public void Refresh(bool resetContentPosition = true)
		{
			Refresh(allDataCount, resetContentPosition);
		}

		public global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.RectTransform> GetPoolItemAll()
		{
			return poolItems;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(int allDataCount, bool resetContentPosition = true)
		{
			LayoutInfo layoutInfo = this.layoutInfo;
			if (layoutInfo.splitCount <= 0)
			{
				layoutInfo.splitCount = 1;
			}
			if (resetContentPosition)
			{
				this.scrollRect.content.anchoredPosition = global::UnityEngine.Vector2.zero;
				currentDataIndex = 0;
				decrementPerFrame = 0f;
			}
			this.scrollRect.velocity = global::UnityEngine.Vector2.zero;
			global::UnityEngine.UI.ScrollRect scrollRect = this.scrollRect;
			this.allDataCount = allDataCount;
			DirectionType directionType = baseDirectionType;
			global::UnityEngine.Vector2 normalizedPosition = scrollRect.normalizedPosition;
			int allItemCount = this.allDataCount;
			prevNormalizedContentPosition = ((directionType != DirectionType.Vertical) ? normalizedPosition.x : normalizedPosition.y);
			SetupScrollRange(allItemCount);
			if (poolCount >= 1)
			{
				int num = 0;
				while (true)
				{
					SetupItemIndexOf(num);
					if (num + 1 >= poolCount)
					{
						break;
					}
					num++;
				}
				LateUpdate();
			}
			else
			{
				LateUpdate();
			}
		}

		public void UpdateAllItem()
		{
			int num = currentDataIndex;
			global::UnityEngine.RectTransform[] array = poolItems;
			int num2 = 0;
			long num3 = 0L;
			while (num2 < array.Length && num + num2 < allDataCount)
			{
				global::UnityEngine.GameObject instance = array[(nint)num3].gameObject;
				UpdateItemInfo info = new UpdateItemInfo
				{
					dataIndex = num + num2,
					itemIndex = num2,
					instance = instance
				};
				UpdateItemObserver(ref info);
				array = poolItems;
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		public void UpdateItemOf(int dataIndex)
		{
			if (allDataCount > dataIndex)
			{
				global::UnityEngine.RectTransform[] array = poolItems;
				int num = poolCount;
				int num2 = array.Length;
				int num3 = dataIndex;
				int num4 = dataIndex;
				int num5 = num;
				int num6 = num4;
				if ((uint)(num3 - num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				} * num) >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num7 = dataIndex;
				int num8 = dataIndex;
				int num9 = num;
				int num10 = num8;
				global::UnityEngine.GameObject instance = array[num7 - num9 switch
				{
					0 => 0, 
					-1 => -num10, 
					_ => num10 / num9, 
				} * num].gameObject;
				UpdateItemInfo updateItemInfo = new UpdateItemInfo
				{
					dataIndex = dataIndex
				};
				int num11 = dataIndex;
				int num12 = dataIndex;
				int num13 = num;
				int num14 = num12;
				updateItemInfo.itemIndex = num11 - num13 switch
				{
					0 => 0, 
					-1 => -num14, 
					_ => num14 / num13, 
				} * num;
				updateItemInfo.instance = instance;
				UpdateItemInfo info = updateItemInfo;
				UpdateItemObserver(ref info);
			}
		}

		public global::UnityEngine.Vector2 GetScrollPosition()
		{
			global::UnityEngine.Vector3 localPosition = scrollRect.content.transform.localPosition;
			return new global::UnityEngine.Vector2
			{
				x = localPosition.x,
				y = localPosition.y
			};
		}

		public void SetScrollPosition(global::UnityEngine.Vector2 position)
		{
			scrollRect.content.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = position.x,
				y = position.y
			};
		}

		public void SetScrollRectMovementType(global::UnityEngine.UI.ScrollRect.MovementType movementType)
		{
			scrollRect.movementType = movementType;
		}

		public void SetupPoolItems()
		{
			poolItems = new global::UnityEngine.RectTransform[poolCount = CalcShouldCreatePoolObjectCount()];
			global::UnityEngine.RectTransform[] array = poolItems;
			int num = 0;
			int num2 = 0;
			while (num < array.Length)
			{
				global::UnityEngine.RectTransform rectTransform = UnityEngine.Object.Instantiate(original: prefab, parent: scrollRect.content, worldPositionStays: false);
				rectTransform.name = num2.ToString();
				poolItems[num2] = rectTransform;
				UpdateItemPositionOf(num2, num2);
				SetupItemIndexOf(num2);
				array = poolItems;
				num = num2 + 1;
				num2++;
			}
		}

		private void SetupScrollRange(int allItemCount)
		{
			float x = global::UnityEngine.Vector2.zero.x;
			float y = global::UnityEngine.Vector2.zero.y;
			(int, int) tuple = CalcRowAndColumn(allItemCount);
			global::UnityEngine.UI.ScrollRect scrollRect = this.scrollRect;
			bool horizontal = scrollRect.horizontal;
			bool vertical = scrollRect.vertical;
			if (vertical)
			{
				global::UnityEngine.Rect rect = prefab.rect;
				LayoutInfo layoutInfo = this.layoutInfo;
				global::UnityEngine.RectTransform rectTransform = prefab;
				float y2 = layoutInfo.itemSpacing.y;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				int top = padding.top;
				int bottom = padding.bottom;
				scrollRect = this.scrollRect;
				y = rect.height * (float)(((((vertical && (((tuple.Item2 > 0 && horizontal) ? 1 : 0) & 1) + tuple.Item1 > 0) ? 1 : 0) & 1) + tuple.Item2 <= 1) ? 1 : ((((vertical && (((tuple.Item2 > 0 && horizontal) ? 1 : 0) & 1) + tuple.Item1 > 0) ? 1 : 0) & 1) + tuple.Item2)) + y2 * (float)((((vertical && (((tuple.Item2 > 0 && horizontal) ? 1 : 0) & 1) + tuple.Item1 > 0) ? 1 : 0) & 1) + tuple.Item2) - anchoredPosition.y + (float)top + (float)bottom;
			}
			if (scrollRect.horizontal)
			{
				global::UnityEngine.Rect rect2 = prefab.rect;
				LayoutInfo layoutInfo2 = this.layoutInfo;
				global::UnityEngine.RectTransform rectTransform2 = prefab;
				float x2 = layoutInfo2.itemSpacing.x;
				global::UnityEngine.Vector2 anchoredPosition2 = rectTransform2.anchoredPosition;
				int left = padding.left;
				int right = padding.right;
				scrollRect = this.scrollRect;
				x = rect2.width * (float)(((((tuple.Item2 > 0 && horizontal) ? 1 : 0) & 1) + tuple.Item1 < 1) ? 1 : ((((tuple.Item2 > 0 && horizontal) ? 1 : 0) & 1) + tuple.Item1)) + x2 * (float)((((tuple.Item2 > 0 && horizontal) ? 1 : 0) & 1) + tuple.Item1) + anchoredPosition2.x + (float)left + (float)right;
			}
			scrollRect.content.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		private void ResetupAllItem()
		{
			if (poolCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				SetupItemIndexOf(num);
				if (num + 1 >= poolCount)
				{
					break;
				}
				num++;
			}
		}

		private void SetupItemIndexOf(int itemIndex)
		{
			int num = currentDataIndex;
			int num2 = poolCount;
			int num3 = allDataCount;
			global::UnityEngine.RectTransform[] array = poolItems;
			if (num3 > num + itemIndex)
			{
				int num4 = array.Length;
				int num5 = num + itemIndex;
				int num6 = num + itemIndex;
				int num7 = num2;
				int num8 = num6;
				if ((uint)(num5 - num7 switch
				{
					0 => 0, 
					-1 => -num8, 
					_ => num8 / num7, 
				} * num2) >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num9 = num + itemIndex;
				int num10 = num + itemIndex;
				int num11 = num2;
				int num12 = num10;
				if (!array[num9 - num11 switch
				{
					0 => 0, 
					-1 => -num12, 
					_ => num12 / num11, 
				} * num2].gameObject.activeSelf)
				{
					global::UnityEngine.RectTransform[] array2 = poolItems;
					int num13 = array2.Length;
					int num14 = num + itemIndex;
					int num15 = num + itemIndex;
					int num16 = num2;
					int num17 = num15;
					if ((uint)(num14 - num16 switch
					{
						0 => 0, 
						-1 => -num17, 
						_ => num17 / num16, 
					} * num2) >= (uint)num13)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num18 = num + itemIndex;
					int num19 = num + itemIndex;
					int num20 = num2;
					int num21 = num19;
					array2[num18 - num20 switch
					{
						0 => 0, 
						-1 => -num21, 
						_ => num21 / num20, 
					} * num2].gameObject.SetActive(value: true);
				}
				int num22 = num + itemIndex;
				int num23 = num + itemIndex;
				int num24 = num2;
				int num25 = num23;
				UpdateItemPositionOf(num22 - num24 switch
				{
					0 => 0, 
					-1 => -num25, 
					_ => num25 / num24, 
				} * num2, num + itemIndex);
				global::UnityEngine.RectTransform[] array3 = poolItems;
				int num26 = array3.Length;
				int num27 = num + itemIndex;
				int num28 = num + itemIndex;
				int num29 = num2;
				int num30 = num28;
				if ((uint)(num27 - num29 switch
				{
					0 => 0, 
					-1 => -num30, 
					_ => num30 / num29, 
				} * num2) >= (uint)num26)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num31 = num + itemIndex;
				int num32 = num + itemIndex;
				int num33 = num2;
				int num34 = num32;
				global::UnityEngine.GameObject instance = array3[num31 - num33 switch
				{
					0 => 0, 
					-1 => -num34, 
					_ => num34 / num33, 
				} * num2].gameObject;
				UpdateItemInfo updateItemInfo = new UpdateItemInfo
				{
					dataIndex = num + itemIndex
				};
				int num35 = num + itemIndex;
				int num36 = num + itemIndex;
				int num37 = num2;
				int num38 = num36;
				updateItemInfo.itemIndex = num35 - num37 switch
				{
					0 => 0, 
					-1 => -num38, 
					_ => num38 / num37, 
				} * num2;
				updateItemInfo.instance = instance;
				UpdateItemInfo info = updateItemInfo;
				UpdateItemObserver(ref info);
			}
			else
			{
				if (array == null)
				{
					return;
				}
				int num39 = array.Length;
				int num40 = num + itemIndex;
				int num41 = num + itemIndex;
				int num42 = num2;
				int num43 = num41;
				if ((uint)(num40 - num42 switch
				{
					0 => 0, 
					-1 => -num43, 
					_ => num43 / num42, 
				} * num2) >= (uint)num39)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num44 = num + itemIndex;
				int num45 = num + itemIndex;
				int num46 = num2;
				int num47 = num45;
				global::UnityEngine.GameObject instance2 = array[num44 - num46 switch
				{
					0 => 0, 
					-1 => -num47, 
					_ => num47 / num46, 
				} * num2].gameObject;
				global::UnityEngine.RectTransform[] array4 = poolItems;
				int num48 = array4.Length;
				int num49 = num + itemIndex;
				int num50 = num + itemIndex;
				int num51 = num2;
				int num52 = num50;
				if ((uint)(num49 - num51 switch
				{
					0 => 0, 
					-1 => -num52, 
					_ => num52 / num51, 
				} * num2) >= (uint)num48)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num53 = num + itemIndex;
				int num54 = num + itemIndex;
				int num55 = num2;
				int num56 = num54;
				if (array4[num53 - num55 switch
				{
					0 => 0, 
					-1 => -num56, 
					_ => num56 / num55, 
				} * num2].gameObject.activeSelf)
				{
					global::UnityEngine.RectTransform[] array5 = poolItems;
					int num57 = array5.Length;
					int num58 = num + itemIndex;
					int num59 = num + itemIndex;
					int num60 = num2;
					int num61 = num59;
					if ((uint)(num58 - num60 switch
					{
						0 => 0, 
						-1 => -num61, 
						_ => num61 / num60, 
					} * num2) >= (uint)num57)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num62 = num + itemIndex;
					int num63 = num + itemIndex;
					int num64 = num2;
					int num65 = num63;
					array5[num62 - num64 switch
					{
						0 => 0, 
						-1 => -num65, 
						_ => num65 / num64, 
					} * num2].gameObject.SetActive(value: false);
				}
				DisableItemInfo disableItemInfo = default;
				int num66 = num + itemIndex;
				int num67 = num + itemIndex;
				int num68 = num2;
				int num69 = num67;
				disableItemInfo.itemIndex = num66 - num68 switch
				{
					0 => 0, 
					-1 => -num69, 
					_ => num69 / num68, 
				} * num2;
				disableItemInfo.instance = instance2;
				DisableItemInfo info2 = disableItemInfo;
				DisableItemObserver(ref info2);
			}
		}

		private void OnUpdatePoolItemImpl(int nextIndexinAllItems)
		{
			LayoutInfo layoutInfo = this.layoutInfo;
			int num = 0;
			while (true)
			{
				if (num >= layoutInfo.splitCount)
				{
					return;
				}
				global::UnityEngine.RectTransform[] array = poolItems;
				int num2 = currentDataIndex;
				int num3 = poolCount;
				int num4 = array.Length;
				int num5 = num + num2;
				int num6 = num + num2;
				int num7 = num3;
				int num8 = num6;
				if ((uint)(num5 - num7 switch
				{
					0 => 0, 
					-1 => -num8, 
					_ => num8 / num7, 
				} * num3) >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num9 = num + num2;
				int num10 = num + num2;
				int num11 = num3;
				int num12 = num10;
				global::UnityEngine.RectTransform rectTransform = array[num9 - num11 switch
				{
					0 => 0, 
					-1 => -num12, 
					_ => num12 / num11, 
				} * num3];
				int num13 = allDataCount;
				global::UnityEngine.GameObject gameObject = rectTransform.gameObject;
				if (num13 > nextIndexinAllItems + num)
				{
					if (!gameObject.activeSelf)
					{
						global::UnityEngine.RectTransform[] array2 = poolItems;
						int num14 = array2.Length;
						int num15 = num + num2;
						int num16 = num + num2;
						int num17 = num3;
						int num18 = num16;
						if ((uint)(num15 - num17 switch
						{
							0 => 0, 
							-1 => -num18, 
							_ => num18 / num17, 
						} * num3) >= (uint)num14)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num19 = num + num2;
						int num20 = num + num2;
						int num21 = num3;
						int num22 = num20;
						array2[num19 - num21 switch
						{
							0 => 0, 
							-1 => -num22, 
							_ => num22 / num21, 
						} * num3].gameObject.SetActive(value: true);
					}
					int num23 = num + num2;
					int num24 = num + num2;
					int num25 = num3;
					int num26 = num24;
					UpdateItemPositionOf(num23 - num25 switch
					{
						0 => 0, 
						-1 => -num26, 
						_ => num26 / num25, 
					} * num3, nextIndexinAllItems + num);
					global::UnityEngine.RectTransform[] array3 = poolItems;
					int num27 = array3.Length;
					int num28 = num + num2;
					int num29 = num + num2;
					int num30 = num3;
					int num31 = num29;
					if ((uint)(num28 - num30 switch
					{
						0 => 0, 
						-1 => -num31, 
						_ => num31 / num30, 
					} * num3) >= (uint)num27)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num32 = num + num2;
					int num33 = num + num2;
					int num34 = num3;
					int num35 = num33;
					global::UnityEngine.GameObject instance = array3[num32 - num34 switch
					{
						0 => 0, 
						-1 => -num35, 
						_ => num35 / num34, 
					} * num3].gameObject;
					UpdateItemInfo updateItemInfo = new UpdateItemInfo
					{
						dataIndex = nextIndexinAllItems + num
					};
					int num36 = num + num2;
					int num37 = num + num2;
					int num38 = num3;
					int num39 = num37;
					updateItemInfo.itemIndex = num36 - num38 switch
					{
						0 => 0, 
						-1 => -num39, 
						_ => num39 / num38, 
					} * num3;
					updateItemInfo.instance = instance;
					UpdateItemInfo info = updateItemInfo;
					UpdateItemObserver(ref info);
				}
				else
				{
					DisableItemInfo disableItemInfo = default;
					int num40 = num + num2;
					int num41 = num + num2;
					int num42 = num3;
					int num43 = num41;
					disableItemInfo.itemIndex = num40 - num42 switch
					{
						0 => 0, 
						-1 => -num43, 
						_ => num43 / num42, 
					} * num3;
					disableItemInfo.instance = gameObject;
					DisableItemInfo info2 = disableItemInfo;
					DisableItemObserver(ref info2);
					global::UnityEngine.RectTransform[] array4 = poolItems;
					int num44 = array4.Length;
					int num45 = num + num2;
					int num46 = num + num2;
					int num47 = num3;
					int num48 = num46;
					if ((uint)(num45 - num47 switch
					{
						0 => 0, 
						-1 => -num48, 
						_ => num48 / num47, 
					} * num3) >= (uint)num44)
					{
						break;
					}
					int num49 = num + num2;
					int num50 = num + num2;
					int num51 = num3;
					int num52 = num50;
					array4[num49 - num51 switch
					{
						0 => 0, 
						-1 => -num52, 
						_ => num52 / num51, 
					} * num3].gameObject.SetActive(value: false);
				}
				layoutInfo = this.layoutInfo;
				num++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private global::UnityEngine.Vector2 CalcItemPosition(int row, int column)
		{
			global::UnityEngine.Vector2 anchoredPosition = prefab.anchoredPosition;
			global::UnityEngine.Rect rect = prefab.rect;
			LayoutInfo layoutInfo = this.layoutInfo;
			global::UnityEngine.RectOffset rectOffset = padding;
			float x = layoutInfo.itemSpacing.x;
			int left = rectOffset.left;
			global::UnityEngine.Rect rect2 = prefab.rect;
			LayoutInfo layoutInfo2 = this.layoutInfo;
			global::UnityEngine.RectOffset rectOffset2 = padding;
			float y = layoutInfo2.itemSpacing.y;
			int top = rectOffset2.top;
			return new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x + (rect.width * (float)row + x * (float)row) + (float)left,
				y = anchoredPosition.y - (rect2.height * (float)column + y * (float)column) - (float)top
			};
		}

		private void UpdateItemPositionOf(int itemIndex, int dataIndex)
		{
			(int, int) tuple = CalcRowAndColumn(dataIndex);
			global::UnityEngine.Vector2 anchoredPosition = CalcItemPosition(tuple.Item1, tuple.Item2);
			poolItems[itemIndex].anchoredPosition = anchoredPosition;
		}

		private (int row, int column) CalcRowAndColumn(int dataIndex)
		{
			int splitCount = layoutInfo.splitCount;
			int item;
			int item2;
			if (baseDirectionType != DirectionType.Vertical)
			{
				int num = dataIndex;
				int num2 = splitCount;
				int num3 = num;
				int num4 = num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				};
				int num5 = dataIndex;
				int num6 = dataIndex;
				int num7 = splitCount;
				int num8 = num6;
				item = num5 - num7 switch
				{
					0 => 0, 
					-1 => -num8, 
					_ => num8 / num7, 
				} * splitCount;
				item2 = num4;
			}
			else
			{
				int num9 = dataIndex;
				int num10 = dataIndex;
				int num11 = splitCount;
				int num12 = num10;
				int num13 = num9 - num11 switch
				{
					0 => 0, 
					-1 => -num12, 
					_ => num12 / num11, 
				} * splitCount;
				int num14 = dataIndex;
				int num15 = splitCount;
				int num16 = num14;
				item = num15 switch
				{
					0 => 0, 
					-1 => -num16, 
					_ => num16 / num15, 
				};
				item2 = num13;
			}
			(int, int) tuple = default;
			return (row: item2, column: item);
		}

		private void UpdateInternal(float directionStartPosition, float directionItemSize, float directionSpacing, float scrollContentPosition)
		{
			global::UnityEngine.UI.ScrollRect scrollRect = this.scrollRect;
			int num = updateItemTimingOffsetCount;
			DirectionType directionType = baseDirectionType;
			global::UnityEngine.Vector2 normalizedPosition = scrollRect.normalizedPosition;
			float num2 = prevNormalizedContentPosition;
			if (((directionType != DirectionType.Vertical) ? normalizedPosition.x : (1f - normalizedPosition.y)) - num2 > 0f)
			{
				int num3 = allDataCount;
				if (num3 >= 1)
				{
					int num4 = 0;
					while (decrementPerFrame + scrollContentPosition < (-directionItemSize - directionStartPosition) * (float)num)
					{
						int num5 = poolCount;
						int num6 = currentDataIndex;
						if (num6 + num5 > num3)
						{
							break;
						}
						OnUpdatePoolItemImpl(num6 + num5);
						LayoutInfo layoutInfo = this.layoutInfo;
						int num7 = currentDataIndex;
						int splitCount = layoutInfo.splitCount;
						float num8 = decrementPerFrame;
						global::UnityEngine.Events.UnityEvent unityEvent = onScrollItem;
						currentDataIndex = splitCount + num7;
						decrementPerFrame = directionItemSize + directionSpacing + num8;
						unityEvent?.Invoke();
						num3 = allDataCount;
						if (num4 + 1 >= num3)
						{
							break;
						}
						num4++;
					}
				}
			}
			global::UnityEngine.RectTransform viewport = this.scrollRect.viewport;
			int num9 = updateItemTimingOffsetCount;
			DirectionType directionType2 = baseDirectionType;
			global::UnityEngine.Vector2 sizeDelta = viewport.sizeDelta;
			if (((directionType != DirectionType.Vertical) ? normalizedPosition.x : (1f - normalizedPosition.y)) - num2 < 0f)
			{
				if (allDataCount < 1)
				{
					prevNormalizedContentPosition = ((directionType != DirectionType.Vertical) ? normalizedPosition.x : (1f - normalizedPosition.y));
					return;
				}
				int num10 = 0;
				while (true)
				{
					if (!(decrementPerFrame + scrollContentPosition - ((directionType2 != DirectionType.Vertical) ? sizeDelta.x : sizeDelta.y) > (directionStartPosition - directionItemSize) * (float)num9))
					{
						prevNormalizedContentPosition = ((directionType != DirectionType.Vertical) ? normalizedPosition.x : (1f - normalizedPosition.y));
						return;
					}
					int num11 = currentDataIndex;
					if (num11 == 0)
					{
						prevNormalizedContentPosition = ((directionType != DirectionType.Vertical) ? normalizedPosition.x : (1f - normalizedPosition.y));
						return;
					}
					int splitCount2 = this.layoutInfo.splitCount;
					currentDataIndex = num11 - splitCount2;
					OnUpdatePoolItemImpl(num11 - splitCount2);
					float num12 = decrementPerFrame;
					global::UnityEngine.Events.UnityEvent unityEvent2 = onScrollItem;
					decrementPerFrame = num12 - (directionItemSize + directionSpacing);
					unityEvent2?.Invoke();
					if (num10 + 1 >= allDataCount)
					{
						break;
					}
					num10++;
				}
				prevNormalizedContentPosition = ((directionType != DirectionType.Vertical) ? normalizedPosition.x : (1f - normalizedPosition.y));
			}
			else
			{
				prevNormalizedContentPosition = ((directionType != DirectionType.Vertical) ? normalizedPosition.x : (1f - normalizedPosition.y));
			}
		}

		private void BuildUpdateItemData(int itemIndex, int dataIndex, global::UnityEngine.GameObject obj, out UpdateItemInfo data)
		{
			data = new UpdateItemInfo
			{
				dataIndex = dataIndex,
				itemIndex = itemIndex,
				instance = obj
			};
		}

		private void BuildDisableItemData(int itemIndex, global::UnityEngine.GameObject obj, out DisableItemInfo data)
		{
			data = default;
			data.itemIndex = itemIndex;
			data.instance = obj;
		}

		private void UpdateItemObserver(ref UpdateItemInfo info)
		{
			UpdateItemEvent updateItemEvent = onUpdateItem;
			if (updateItemEvent != null)
			{
				updateItemEvent.Invoke(arg0: info.dataIndex, arg1: info.itemIndex, arg2: info.instance);
			}
		}

		private void DisableItemObserver(ref DisableItemInfo info)
		{
			DisableItemEvent disableItemEvent = onDisableItem;
			if (disableItemEvent != null)
			{
				disableItemEvent.Invoke(arg0: info.itemIndex, arg1: info.instance);
			}
		}

		private void ScrollItemObserver()
		{
			onScrollItem?.Invoke();
		}

		private int CalcShouldCreatePoolObjectCount()
		{
			global::UnityEngine.UI.ScrollRect scrollRect = this.scrollRect;
			DirectionType directionType = baseDirectionType;
			global::UnityEngine.RectTransform viewport = scrollRect.viewport;
			scrollRect.horizontal = directionType == DirectionType.Horizontal;
			scrollRect.vertical = directionType == DirectionType.Vertical;
			global::UnityEngine.Rect rect = viewport.rect;
			global::UnityEngine.RectTransform rectTransform = prefab;
			DirectionType directionType2 = baseDirectionType;
			global::UnityEngine.Rect rect2 = rectTransform.rect;
			DirectionType directionType3 = baseDirectionType;
			LayoutInfo layoutInfo = this.layoutInfo;
			int num = updateItemTimingOffsetCount;
			int splitCount = layoutInfo.splitCount;
			int num2 = num;
			int num3;
			if ((float)global::System.Math.Ceiling(((directionType2 != DirectionType.Horizontal) ? rect.height : rect.width) / ((directionType3 != DirectionType.Horizontal) ? rect2.height : rect2.width)) == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Ceiling(((directionType2 != DirectionType.Horizontal) ? rect.height : rect.width) / ((directionType3 != DirectionType.Horizontal) ? rect2.height : rect2.width));
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			int num5 = num2 + num3;
			int num6 = num;
			int num7;
			if ((float)global::System.Math.Ceiling(((directionType2 != DirectionType.Horizontal) ? rect.height : rect.width) / ((directionType3 != DirectionType.Horizontal) ? rect2.height : rect2.width)) == float.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				float num8 = (float)global::System.Math.Ceiling(((directionType2 != DirectionType.Horizontal) ? rect.height : rect.width) / ((directionType3 != DirectionType.Horizontal) ? rect2.height : rect2.width));
				num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
			}
			int num9 = num6 + num7;
			int num10 = splitCount;
			int num11 = num9;
			int num23;
			if (num5 - num10 switch
			{
				0 => 0, 
				-1 => -num11, 
				_ => num11 / num10, 
			} * splitCount > 0)
			{
				int num12 = splitCount;
				int num13 = num;
				int num14;
				if ((float)global::System.Math.Ceiling(((directionType2 != DirectionType.Horizontal) ? rect.height : rect.width) / ((directionType3 != DirectionType.Horizontal) ? rect2.height : rect2.width)) == float.PositiveInfinity)
				{
					num14 = int.MinValue;
				}
				else
				{
					float num15 = (float)global::System.Math.Ceiling(((directionType2 != DirectionType.Horizontal) ? rect.height : rect.width) / ((directionType3 != DirectionType.Horizontal) ? rect2.height : rect2.width));
					num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
				}
				int num16 = num13 + num14;
				int num17 = num;
				int num18;
				if ((float)global::System.Math.Ceiling(((directionType2 != DirectionType.Horizontal) ? rect.height : rect.width) / ((directionType3 != DirectionType.Horizontal) ? rect2.height : rect2.width)) == float.PositiveInfinity)
				{
					num18 = int.MinValue;
				}
				else
				{
					float num19 = (float)global::System.Math.Ceiling(((directionType2 != DirectionType.Horizontal) ? rect.height : rect.width) / ((directionType3 != DirectionType.Horizontal) ? rect2.height : rect2.width));
					num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
				}
				int num20 = num17 + num18;
				int num21 = splitCount;
				int num22 = num20;
				num23 = num12 - (num16 - num21 switch
				{
					0 => 0, 
					-1 => -num22, 
					_ => num22 / num21, 
				} * splitCount);
			}
			else
			{
				num23 = 0;
			}
			int num24 = num23;
			int num25 = num;
			int num26;
			if ((float)global::System.Math.Ceiling(((directionType2 != DirectionType.Horizontal) ? rect.height : rect.width) / ((directionType3 != DirectionType.Horizontal) ? rect2.height : rect2.width)) == float.PositiveInfinity)
			{
				num26 = int.MinValue;
			}
			else
			{
				float num27 = (float)global::System.Math.Ceiling(((directionType2 != DirectionType.Horizontal) ? rect.height : rect.width) / ((directionType3 != DirectionType.Horizontal) ? rect2.height : rect2.width));
				num26 = ((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0);
			}
			return (num24 + (num25 + num26)) * splitCount;
		}

		private void Awake()
		{
			int num = CalcShouldCreatePoolObjectCount();
			global::UnityEngine.RectTransform rectTransform = prefab;
			poolCount = num;
			if (!rectTransform.gameObject.activeSelf)
			{
				prefab.gameObject.SetActive(value: true);
			}
			poolItems = new global::UnityEngine.RectTransform[poolCount];
			global::UnityEngine.RectTransform[] array = poolItems;
			int num2 = 0;
			int num3 = 0;
			global::UnityEngine.RectTransform rectTransform2;
			while (true)
			{
				int num4 = array.Length;
				rectTransform2 = prefab;
				if (num2 >= num4)
				{
					break;
				}
				global::UnityEngine.RectTransform rectTransform3 = UnityEngine.Object.Instantiate(rectTransform2, scrollRect.content, worldPositionStays: false);
				rectTransform3.name = num3.ToString();
				poolItems[num3] = rectTransform3;
				UpdateItemPositionOf(num3, num3);
				SetupItemIndexOf(num3);
				array = poolItems;
				num2 = num3 + 1;
				num3++;
			}
			rectTransform2.gameObject.SetActive(value: false);
		}

		private void OnDestroy()
		{
			onUpdateItem?.RemoveAllListeners();
			onScrollItem?.RemoveAllListeners();
			onDisableItem?.RemoveAllListeners();
		}

		private void LateUpdate()
		{
			global::UnityEngine.UI.ScrollRect scrollRect = this.scrollRect;
			if (scrollRect.vertical)
			{
				global::UnityEngine.Vector2 anchoredPosition = prefab.anchoredPosition;
				global::UnityEngine.Rect rect = prefab.rect;
				LayoutInfo layoutInfo = this.layoutInfo;
				global::UnityEngine.RectTransform content = this.scrollRect.content;
				float y = layoutInfo.itemSpacing.y;
				global::UnityEngine.Vector2 anchoredPosition2 = content.anchoredPosition;
				UpdateInternal(anchoredPosition.y, rect.height, y, -anchoredPosition2.y);
				scrollRect = this.scrollRect;
			}
			if (scrollRect.horizontal)
			{
				global::UnityEngine.Vector2 anchoredPosition3 = prefab.anchoredPosition;
				global::UnityEngine.Rect rect2 = prefab.rect;
				LayoutInfo layoutInfo2 = this.layoutInfo;
				global::UnityEngine.RectTransform content2 = this.scrollRect.content;
				float x = layoutInfo2.itemSpacing.x;
				global::UnityEngine.Vector2 anchoredPosition4 = content2.anchoredPosition;
				UpdateInternal(anchoredPosition3.x, rect2.width, x, anchoredPosition4.x);
			}
		}

		private void OnEnable()
		{
			global::UnityEngine.UI.ScrollRect scrollRect = this.scrollRect;
			DirectionType directionType = baseDirectionType;
			scrollRect.horizontal = directionType == DirectionType.Horizontal;
			scrollRect.vertical = directionType == DirectionType.Vertical;
		}
	}
}
