using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI.Interface;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.UI
{
	public class RepeatListVew : ListView, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::Sekai.UI.Interface.IShuffleList
	{
		public enum CreateViewItemFirstPositionType
		{
			LeftTop,
			Center
		}

		[global::UnityEngine.SerializeField]
		private CreateViewItemFirstPositionType createViewItemFirstPositionType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject dragCellGuideLine;

		protected global::UnityEngine.Vector2 offsetPosition = global::UnityEngine.Vector2.zero;

		protected bool isResetedPositionCurrent;

		protected override void Initialize()
		{
			int left = padding.left;
			int top = padding.top;
			CustomScrollRect customScrollRect = scrollRect;
			offsetPosition = new global::UnityEngine.Vector2
			{
				x = left,
				y = top
			};
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			object[] array;
			object obj;
			if (horizontal)
			{
				if (vertical)
				{
					return;
				}
				switch (createViewItemFirstPositionType)
				{
				case CreateViewItemFirstPositionType.LeftTop:
					return;
				case CreateViewItemFirstPositionType.Center:
				{
					global::UnityEngine.Rect rect = (customScrollRect.transform as global::UnityEngine.RectTransform).rect;
					float num = oneViewItemSizeX;
					offsetPosition.x = (rect.width - num) * 0.5f + (float)left;
					return;
				}
				}
				array = new object[1];
				obj = createViewItemFirstPositionType;
			}
			else
			{
				if (!vertical)
				{
					return;
				}
				switch (createViewItemFirstPositionType)
				{
				case CreateViewItemFirstPositionType.LeftTop:
					return;
				case CreateViewItemFirstPositionType.Center:
				{
					global::UnityEngine.Rect rect2 = (customScrollRect.transform as global::UnityEngine.RectTransform).rect;
					float num2 = oneViewItemSizeY;
					offsetPosition.y = (rect2.height - num2) * 0.5f + (float)top;
					return;
				}
				}
				array = new object[1];
				obj = createViewItemFirstPositionType;
			}
			if (obj != null)
			{
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = obj;
				global::CP.LogUtility.LogError("不明な1つ目のリストビューアイテムの生成位置種別. createViewItemFirstPositionType{0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("不明な1つ目のリストビューアイテムの生成位置種別. createViewItemFirstPositionType{0}", array);
			}
		}

		protected override void CheckData()
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			if (horizontal)
			{
				if (vertical)
				{
					return;
				}
				int num = dataNum;
				int num2 = RowCount;
				int num3 = num;
				int num4 = num;
				int num5 = num2;
				int num6 = num4;
				if (num3 - num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				} * num2 != 0)
				{
					object[] array = new object[2] { dataNum, null };
					object obj = RowCount;
					string formatMessage;
					if (obj != null)
					{
						array[1] = obj;
						formatMessage = "データ数({0})はRowCount({1})で割り切れません.割り切れるデータ数にしてください.";
					}
					else
					{
						array[1] = obj;
						formatMessage = "データ数({0})はRowCount({1})で割り切れません.割り切れるデータ数にしてください.";
					}
					global::CP.LogUtility.LogError(formatMessage, array);
				}
			}
			else
			{
				if (!vertical)
				{
					return;
				}
				int num7 = dataNum;
				int num8 = columnCount;
				int num9 = num7;
				int num10 = num7;
				int num11 = num8;
				int num12 = num10;
				if (num9 - num11 switch
				{
					0 => 0, 
					-1 => -num12, 
					_ => num12 / num11, 
				} * num8 != 0)
				{
					object[] array = new object[2] { dataNum, null };
					object obj2 = columnCount;
					if (obj2 != null)
					{
						array[1] = obj2;
						global::CP.LogUtility.LogError("データ数({0})はColumnCount({1})で割り切れません.割り切れるデータ数にしてください.", array);
					}
					else
					{
						array[1] = obj2;
						global::CP.LogUtility.LogError("データ数({0})はColumnCount({1})で割り切れません.割り切れるデータ数にしてください.", array);
					}
				}
			}
		}

		protected override void SetListViewItemHorizontal(ListViewItem listViewItem, int dataIndex)
		{
			global::UnityEngine.Transform transform = listViewItem.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			int num = RowCount;
			float num2 = oneViewItemSizeX;
			float x = offsetPosition.x;
			int num3 = global::CP.MathUtility.Wrap(dataIndex, 0, num);
			float num4 = oneViewItemSizeY;
			float y = offsetPosition.y;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x + num2 * (float)global::System.Math.Floor((float)dataIndex / (float)num),
				y = (float)num3 * -num4 - y
			};
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			listViewItem.SettingAnchoredPosition = new global::UnityEngine.Vector3
			{
				x = anchoredPosition.x,
				y = anchoredPosition.y
			};
			int num5 = global::CP.MathUtility.Wrap(dataIndex, 0, dataNum);
			listViewItem.SetData(num5);
			global::CP.SystemUtility.SafeCallback(OnCreateCell, listViewItem, num5);
		}

		protected override void SetListViewItemVertical(ListViewItem listViewItem, int dataIndex)
		{
			global::UnityEngine.Transform transform = listViewItem.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			int num = global::CP.MathUtility.Wrap(dataIndex, 0, columnCount);
			int num2 = columnCount;
			float num3 = oneViewItemSizeX;
			float num4 = oneViewItemSizeY;
			float x = offsetPosition.x;
			float y = offsetPosition.y;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = num3 * (float)num + x,
				y = num4 * -(float)global::System.Math.Floor((float)dataIndex / (float)num2) - y
			};
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			listViewItem.SettingAnchoredPosition = new global::UnityEngine.Vector3
			{
				x = anchoredPosition.x,
				y = anchoredPosition.y
			};
			int num5 = global::CP.MathUtility.Wrap(dataIndex, 0, dataNum);
			listViewItem.SetData(num5);
			global::CP.SystemUtility.SafeCallback(OnCreateCell, listViewItem, num5);
		}

		public void SetActiveDragCellGuideLine(bool isActive)
		{
			dragCellGuideLine.gameObject.SetActive(isActive);
		}

		public override global::UnityEngine.Vector2 GetContentPosition(int firstIndex, float offsetPos = 0f)
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			float x;
			float y;
			if (horizontal)
			{
				if (vertical)
				{
					x = global::UnityEngine.Vector2.zero.x;
					y = global::UnityEngine.Vector2.zero.y;
					return new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					};
				}
				global::UnityEngine.RectOffset rectOffset = padding;
				int num = RowCount;
				float num2 = oneViewItemSizeX;
				int left = rectOffset.left;
				global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
				float num3 = -num2;
				int num4 = firstIndex;
				int num5 = num;
				int num6 = num4;
				float num7 = num3 * (float)(num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				}) - (float)left + offsetPos;
				y = anchoredPosition.y;
				x = num7;
			}
			else
			{
				if (!vertical)
				{
					x = global::UnityEngine.Vector2.zero.x;
					y = global::UnityEngine.Vector2.zero.y;
					return new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					};
				}
				global::UnityEngine.Vector2 anchoredPosition2 = customScrollRect.content.anchoredPosition;
				global::UnityEngine.RectOffset rectOffset2 = padding;
				int num8 = columnCount;
				float num9 = oneViewItemSizeY;
				int top = rectOffset2.top;
				float x2 = anchoredPosition2.x;
				y = num9 * (float)global::System.Math.Floor((float)firstIndex / (float)num8) + (float)top + offsetPos;
				x = x2;
			}
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		public override int GetContentFirstIndex()
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			float num;
			int num2;
			int exclusiveMax;
			float num3;
			if (horizontal)
			{
				if (!vertical)
				{
					global::UnityEngine.Vector2 anchoredPosition = customScrollRect.content.anchoredPosition;
					int left = padding.left;
					num = oneViewItemSizeX;
					num2 = RowCount;
					exclusiveMax = dataNum;
					num3 = -anchoredPosition.x - (float)left;
					goto IL_0157;
				}
			}
			else if (vertical)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = customScrollRect.content.anchoredPosition;
				int top = padding.top;
				num = oneViewItemSizeY;
				num2 = columnCount;
				exclusiveMax = dataNum;
				num3 = anchoredPosition2.y - (float)top;
				goto IL_0157;
			}
			return 0;
			IL_0157:
			int num4;
			if ((float)global::System.Math.Floor(num3 / num) == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = (float)global::System.Math.Floor(num3 / num);
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			return global::CP.MathUtility.Wrap(num4 * num2, 0, exclusiveMax);
		}

		public override int GetListViewIndex(int dataIndex)
		{
			return global::CP.MathUtility.Wrap(dataIndex, 0, needViewItemNum);
		}

		protected override int GetFirstIndex()
		{
			CustomScrollRect customScrollRect = scrollRect;
			int result = firstIndexNow;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			if (horizontal)
			{
				if (!vertical)
				{
					global::UnityEngine.Vector2 anchoredPosition = customScrollRect.content.anchoredPosition;
					float x = offsetPosition.x;
					float num = oneViewItemSizeX;
					int num2 = RowCount;
					float num3 = -anchoredPosition.x - x;
					int num4;
					if ((float)global::System.Math.Floor(num3 / num) == float.PositiveInfinity)
					{
						num4 = int.MinValue;
					}
					else
					{
						float num5 = (float)global::System.Math.Floor(num3 / num);
						num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
					}
					result = num4 * num2;
				}
			}
			else if (vertical)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = customScrollRect.content.anchoredPosition;
				float y = offsetPosition.y;
				float num = oneViewItemSizeY;
				int num2 = columnCount;
				float num3 = anchoredPosition2.y - y;
				int num6;
				if ((float)global::System.Math.Floor(num3 / num) == float.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					float num7 = (float)global::System.Math.Floor(num3 / num);
					num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				result = num6 * num2;
			}
			return result;
		}

		public override int GetContentCenterIndex(float offsetPos = 0f)
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			if (horizontal)
			{
				if (!vertical)
				{
					global::UnityEngine.Vector2 anchoredPosition = customScrollRect.content.anchoredPosition;
					CustomScrollRect customScrollRect2 = scrollRect;
					float x = offsetPosition.x;
					global::UnityEngine.Rect rect = (customScrollRect2.transform as global::UnityEngine.RectTransform).rect;
					float num = oneViewItemSizeX;
					int num2 = RowCount;
					float num3 = -anchoredPosition.x - x + offsetPos;
					float num4 = rect.width * 0.5f;
					float num5 = num3;
					int num6;
					if ((float)global::System.Math.Floor((num5 + num4) / num) == float.PositiveInfinity)
					{
						num6 = int.MinValue;
					}
					else
					{
						float num7 = (float)global::System.Math.Floor((num5 + num4) / num);
						num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
					}
					return num6 * num2;
				}
			}
			else if (vertical)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = customScrollRect.content.anchoredPosition;
				CustomScrollRect customScrollRect3 = scrollRect;
				float y = offsetPosition.y;
				global::UnityEngine.Rect rect2 = (customScrollRect3.transform as global::UnityEngine.RectTransform).rect;
				float num = oneViewItemSizeY;
				int num2 = columnCount;
				float num8 = anchoredPosition2.y - y + offsetPos;
				float num4 = rect2.height * 0.5f;
				float num5 = num8;
				int num9;
				if ((float)global::System.Math.Floor((num5 + num4) / num) == float.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					float num10 = (float)global::System.Math.Floor((num5 + num4) / num);
					num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
				}
				return num9 * num2;
			}
			return 0;
		}

		protected override int GetNeedViewItemNumHorizontal()
		{
			return GetMaxViewItemNumHorizontal();
		}

		protected override int GetNeedViewItemNumVertical()
		{
			return GetMaxViewItemNumVertical();
		}

		public override float GetSnapTargetPosX(float checkPosX)
		{
			return checkPosX;
		}

		public override float GetSnapTargetPosY(float checkPosY)
		{
			return checkPosY;
		}

		public virtual void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			RepeatPosition();
		}

		protected override void ExecuteSnapStartAction()
		{
			RepeatPosition();
		}

		protected void RepeatPosition()
		{
			CustomScrollRect customScrollRect = scrollRect;
			isResetedPositionCurrent = false;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			if (horizontal)
			{
				if (vertical)
				{
					return;
				}
				if (!(customScrollRect.content.anchoredPosition.x < 0f))
				{
					global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
					global::UnityEngine.Vector2 sizeDelta = scrollRect.content.sizeDelta;
					if (!(anchoredPosition.x > sizeDelta.x))
					{
						return;
					}
				}
				global::UnityEngine.Vector2 anchoredPosition2 = scrollRect.content.anchoredPosition;
				int num = dataNum;
				int num2 = RowCount;
				float num3 = oneViewItemSizeX;
				float x = anchoredPosition2.x;
				int num4 = num;
				int num5 = num2;
				int num6 = num4;
				float x2 = global::CP.MathUtility.Wrap(x, 0f, num3 * (float)(num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				}));
				global::UnityEngine.RectTransform content = scrollRect.content;
				float y = anchoredPosition2.y;
				content.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x2,
					y = y
				};
				RefreshListViewItemAll();
				isResetedPositionCurrent = true;
			}
			else
			{
				if (!vertical)
				{
					return;
				}
				if (!(customScrollRect.content.anchoredPosition.y < 0f))
				{
					global::UnityEngine.Vector2 anchoredPosition3 = scrollRect.content.anchoredPosition;
					global::UnityEngine.Vector2 sizeDelta2 = scrollRect.content.sizeDelta;
					if (!(anchoredPosition3.y > sizeDelta2.y))
					{
						return;
					}
				}
				global::UnityEngine.Vector2 anchoredPosition4 = scrollRect.content.anchoredPosition;
				int num7 = dataNum;
				int num8 = columnCount;
				float num9 = oneViewItemSizeY;
				float y2 = anchoredPosition4.y;
				int num10 = num7;
				int num11 = num8;
				int num12 = num10;
				float y = global::CP.MathUtility.Wrap(y2, 0f, num9 * (float)(num11 switch
				{
					0 => 0, 
					-1 => -num12, 
					_ => num12 / num11, 
				}));
				global::UnityEngine.RectTransform content = scrollRect.content;
				float x2 = anchoredPosition4.x;
				content.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x2,
					y = y
				};
				RefreshListViewItemAll();
				isResetedPositionCurrent = true;
			}
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask ExecuteShuffleAsync(float power = 100000f, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			if (horizontal)
			{
				if (!vertical)
				{
					customScrollRect.velocity = new global::UnityEngine.Vector2
					{
						x = power
					};
					while (global::System.Math.Abs(scrollRect.velocity.x) >= 1000f)
					{
						await global::Cysharp.Threading.Tasks.UniTask.Yield();
					}
					StartSnap();
					while (global::System.Math.Abs(scrollRect.velocity.x) >= 5f)
					{
						await global::Cysharp.Threading.Tasks.UniTask.Yield();
					}
				}
			}
			else if (vertical)
			{
				customScrollRect.velocity = new global::UnityEngine.Vector2
				{
					y = power
				};
				while (global::System.Math.Abs(scrollRect.velocity.y) >= 1000f)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
				}
				StartSnap();
				while (global::System.Math.Abs(scrollRect.velocity.y) >= 5f)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
				}
			}
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask ExecuteShuffleAsync<T>(T listViewItem, float power = 100000f, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (IsVertical())
			{
				CustomScrollRect customScrollRect = scrollRect;
				customScrollRect.velocity = new global::UnityEngine.Vector2
				{
					y = power
				};
				while (global::System.Math.Abs(scrollRect.velocity.y) >= 1000f)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
				}
				int centerIndex = GetContentCenterIndex();
				listViewItems.FirstOrDefault((ListViewItem item) => item.CurrentIndex == centerIndex);
				throw new global::System.NotImplementedException();
			}
			throw new global::System.InvalidOperationException("対応していないスクロール方向です。");
		}
	}
}
