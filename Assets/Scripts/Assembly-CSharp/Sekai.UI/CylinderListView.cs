using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class CylinderListView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CustomScrollRect scrollRect;

		[global::UnityEngine.SerializeField]
		private float spacing;

		[global::UnityEngine.SerializeField]
		private ListViewItem listViewItemPrefab;

		[global::UnityEngine.SerializeField]
		private bool isReverse;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform maskRect;

		[global::UnityEngine.SerializeField]
		private CustomButton rightArrowButton;

		[global::UnityEngine.SerializeField]
		private CustomButton leftArrowButton;

		private int dataNum;

		private global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> listViewItems = new global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem>();

		public global::System.Action<global::Sekai.UI.ListViewItem> OnInstantiate;

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCell;

		public global::System.Action OnScroll;

		private float diffPreFramePosition;

		private int leadItemDataIndex;

		private global::DG.Tweening.Sequence seqMove;

		public global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> Items => listViewItems;

		public CustomScrollRect ScrollRect => scrollRect;

		private float ItemSize => listViewItemPrefab.SizeX + spacing;

		public void CreateViewItem(int dataNum, int defaultIndex = 0)
		{
			global::UnityEngine.RectTransform rectTransform = maskRect;
			this.dataNum = dataNum;
			global::UnityEngine.Rect rect = rectTransform.rect;
			float sizeX = listViewItemPrefab.SizeX;
			float num = spacing;
			int num2;
			if ((float)global::System.Math.Ceiling(rect.width / (sizeX + num)) == float.PositiveInfinity)
			{
				num2 = -2147483647;
			}
			else
			{
				float num3 = (float)global::System.Math.Ceiling(rect.width / (sizeX + num));
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) + 1;
			}
			if (num2 >= 1)
			{
				int num4 = 0;
				while (true)
				{
					ListViewItem component = global::CP.GameObjectUtility.Instantiate(listViewItemPrefab.gameObject, scrollRect.content).GetComponent<ListViewItem>();
					listViewItems.Add(component);
					global::CP.SystemUtility.SafeCallback(OnInstantiate, component);
					global::UnityEngine.Transform transform = component.transform;
					global::UnityEngine.RectTransform rectTransform2 = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
					bool flag = isReverse;
					rectTransform2.pivot = new global::UnityEngine.Vector2
					{
						x = (flag ? 1f : 0f),
						y = 0.5f
					};
					rectTransform2.anchorMax = new global::UnityEngine.Vector2
					{
						x = (flag ? 1f : 0f),
						y = 0.5f
					};
					rectTransform2.anchorMin = new global::UnityEngine.Vector2
					{
						x = (flag ? 1f : 0f),
						y = 0.5f
					};
					SetListViewItem(component, num4);
					int num5;
					if ((float)global::System.Math.Ceiling(rect.width / (sizeX + num)) == float.PositiveInfinity)
					{
						num5 = -2147483647;
					}
					else
					{
						float num6 = (float)global::System.Math.Ceiling(rect.width / (sizeX + num));
						num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) + 1;
					}
					if (num5 == num4 + 1)
					{
						break;
					}
					num4++;
				}
			}
			scrollRect.onValueChanged.AddListener((global::UnityEngine.Vector2 normalizedPos) =>
			{
				OnValueChangedScroll(withOnScroll: true);
			});
			scrollRect.OnBeginDragEvent = () =>
			{
				seqMove?.Kill();
			};
			scrollRect.OnEndDragEvent = () =>
			{
				MoveGridPosition(0.15f, GetCenterIndex());
			};
			MoveGridPosition(0f, defaultIndex);
			if (rightArrowButton != null)
			{
				rightArrowButton.RemoveAllAndAddListener(() =>
				{
					MoveGridPosition(0.15f, GetCenterIndex() + -1);
				});
			}
			if (leftArrowButton != null)
			{
				leftArrowButton.RemoveAllAndAddListener(() =>
				{
					MoveGridPosition(0.15f, GetCenterIndex() + 1);
				});
			}
		}

		private void SetListViewItem(ListViewItem listViewItem, int index)
		{
			global::UnityEngine.Transform transform = listViewItem.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			ListViewItem listViewItem2 = listViewItemPrefab;
			bool flag = isReverse;
			float sizeX = listViewItem2.SizeX;
			float num = spacing;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = (flag ? (-1f) : 1f) * ((sizeX + num) * (float)index),
				y = (flag ? (-1f) : 1f) * 0f
			};
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			listViewItem.SettingAnchoredPosition = new global::UnityEngine.Vector3
			{
				x = anchoredPosition.x,
				y = anchoredPosition.y
			};
			int num2 = dataNum;
			int num3;
			for (num3 = index; num3 >= num2; num3 -= num2)
			{
			}
			int num4 = num3 - num2;
			while (num4 + num2 < 0)
			{
				num4 += num2;
			}
			listViewItem.SetData(num4 + num2);
			global::CP.SystemUtility.SafeCallback(OnCreateCell, listViewItem, num4 + num2);
		}

		private void OnValueChangedScroll(bool withOnScroll)
		{
			global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
			bool flag = isReverse;
			ListViewItem listViewItem = listViewItemPrefab;
			float num2;
			while (true)
			{
				float sizeX = listViewItem.SizeX;
				float num = spacing;
				num2 = diffPreFramePosition;
				if (!((flag ? (-anchoredPosition.x) : anchoredPosition.x) - num2 < -(sizeX + num)))
				{
					break;
				}
				global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
				diffPreFramePosition = num2 - (sizeX + num);
				ListViewItem listViewItem2 = list[0];
				listViewItems.RemoveAt(0);
				listViewItems.Add(listViewItem2);
				int num3 = leadItemDataIndex;
				global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list2 = listViewItems;
				leadItemDataIndex = num3 + 1;
				SetListViewItem(listViewItem2, list2.Count + num3);
				listViewItem = listViewItemPrefab;
			}
			if ((flag ? (-anchoredPosition.x) : anchoredPosition.x) - num2 > 0f)
			{
				while (true)
				{
					float sizeX2 = listViewItem.SizeX;
					float num4 = spacing;
					global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list3 = listViewItems;
					diffPreFramePosition = num2 + (sizeX2 + num4);
					int count = list3.Count;
					ListViewItem listViewItem3 = list3[count + -1];
					listViewItems.RemoveAt(count + -1);
					listViewItems.Insert(0, listViewItem3);
					int num5 = leadItemDataIndex;
					leadItemDataIndex = num5 + -1;
					SetListViewItem(listViewItem3, num5 + -1);
					num2 = diffPreFramePosition;
					if (!((flag ? (-anchoredPosition.x) : anchoredPosition.x) - num2 > 0f))
					{
						break;
					}
					listViewItem = listViewItemPrefab;
				}
			}
			if (withOnScroll)
			{
				global::CP.SystemUtility.SafeCallback(OnScroll);
			}
		}

		public int GetCenterIndex()
		{
			global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
			global::UnityEngine.RectTransform rectTransform = maskRect;
			bool flag = isReverse;
			global::UnityEngine.Rect rect = rectTransform.rect;
			float sizeX = listViewItemPrefab.SizeX;
			float num = spacing;
			int num2 = dataNum;
			int num3 = num2;
			bool flag2;
			if ((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f >= 0f)
			{
				int num4 = num2;
				int num5;
				if (global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num) == float.PositiveInfinity)
				{
					num5 = int.MinValue;
				}
				else
				{
					float num6 = global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num);
					num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				int num7 = num5;
				int num8;
				if (global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num) == float.PositiveInfinity)
				{
					num8 = int.MinValue;
				}
				else
				{
					float num9 = global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num);
					num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
				}
				int num10 = num8;
				int num11 = num2;
				int num12 = num10;
				flag2 = (uint)(num4 + ~(num7 - num11 switch
				{
					0 => 0, 
					-1 => -num12, 
					_ => num12 / num11, 
				} * num2)) >> 31 != 0;
			}
			else
			{
				int num13;
				if (global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num) == float.PositiveInfinity)
				{
					num13 = int.MinValue;
				}
				else
				{
					float num14 = global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num);
					num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
				}
				int num15 = num13;
				int num16;
				if (global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num) == float.PositiveInfinity)
				{
					num16 = int.MinValue;
				}
				else
				{
					float num17 = global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num);
					num16 = ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
				}
				int num18 = num16;
				int num19 = num2;
				int num20 = num18;
				flag2 = (uint)(num15 - num19 switch
				{
					0 => 0, 
					-1 => -num20, 
					_ => num20 / num19, 
				} * num2) >> 31 != 0;
			}
			int num21 = num3 & ((int)((flag2 ? 1u : 0u) << 31) >> 31);
			int num31;
			if ((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f >= 0f)
			{
				int num22 = num2;
				int num23;
				if (global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num) == float.PositiveInfinity)
				{
					num23 = int.MinValue;
				}
				else
				{
					float num24 = global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num);
					num23 = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
				}
				int num25 = num23;
				int num26;
				if (global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num) == float.PositiveInfinity)
				{
					num26 = int.MinValue;
				}
				else
				{
					float num27 = global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num);
					num26 = ((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0);
				}
				int num28 = num26;
				int num29 = num2;
				int num30 = num28;
				num31 = num22 + ~(num25 - num29 switch
				{
					0 => 0, 
					-1 => -num30, 
					_ => num30 / num29, 
				} * num2);
			}
			else
			{
				int num32;
				if (global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num) == float.PositiveInfinity)
				{
					num32 = int.MinValue;
				}
				else
				{
					float num33 = global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num);
					num32 = ((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0);
				}
				int num34 = num32;
				int num35;
				if (global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num) == float.PositiveInfinity)
				{
					num35 = int.MinValue;
				}
				else
				{
					float num36 = global::System.Math.Abs((flag ? (-anchoredPosition.x) : anchoredPosition.x) + rect.width * 0.5f + (sizeX + num) * 0.5f) / (sizeX + num);
					num35 = ((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0);
				}
				int num37 = num35;
				int num38 = num2;
				int num39 = num37;
				num31 = num34 - num38 switch
				{
					0 => 0, 
					-1 => -num39, 
					_ => num39 / num38, 
				} * num2;
			}
			return num21 + num31;
		}

		private float GetGridPosition(int index)
		{
			global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
			global::UnityEngine.Rect rect = maskRect.rect;
			bool flag = isReverse;
			float sizeX = listViewItemPrefab.SizeX;
			float num = spacing;
			int num2 = dataNum;
			float sizeX2 = listViewItemPrefab.SizeX;
			float num3 = spacing;
			bool flag2 = isReverse;
			float num4 = (sizeX + num) * (float)num2;
			int num5;
			if ((float)global::System.Math.Ceiling(((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x) / ((sizeX + num) * (float)num2)) == float.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				float num6 = (float)global::System.Math.Ceiling(((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x) / ((sizeX + num) * (float)num2));
				num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			float num7 = global::System.Math.Abs(num4 * (float)num5 + (flag2 ? (-(sizeX2 * 0.5f + (sizeX2 + num3) * (float)index)) : (sizeX2 * 0.5f + (sizeX2 + num3) * (float)index)) - ((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x));
			float num8 = (sizeX + num) * (float)num2;
			int num9;
			if ((float)global::System.Math.Ceiling(((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x) / ((sizeX + num) * (float)num2)) == float.PositiveInfinity)
			{
				num9 = int.MinValue;
			}
			else
			{
				float num10 = (float)global::System.Math.Ceiling(((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x) / ((sizeX + num) * (float)num2));
				num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
			}
			float num14;
			if (num7 < global::System.Math.Abs(num8 * (float)(num9 + -1) + (flag2 ? (-(sizeX2 * 0.5f + (sizeX2 + num3) * (float)index)) : (sizeX2 * 0.5f + (sizeX2 + num3) * (float)index)) - ((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x)))
			{
				float num11 = (sizeX + num) * (float)num2;
				int num12;
				if ((float)global::System.Math.Ceiling(((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x) / ((sizeX + num) * (float)num2)) == float.PositiveInfinity)
				{
					num12 = int.MinValue;
				}
				else
				{
					float num13 = (float)global::System.Math.Ceiling(((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x) / ((sizeX + num) * (float)num2));
					num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
				}
				num14 = num11 * (float)num12 + (flag2 ? (-(sizeX2 * 0.5f + (sizeX2 + num3) * (float)index)) : (sizeX2 * 0.5f + (sizeX2 + num3) * (float)index)) - ((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x);
			}
			else
			{
				float num15 = (sizeX + num) * (float)num2;
				int num16;
				if ((float)global::System.Math.Ceiling(((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x) / ((sizeX + num) * (float)num2)) == float.PositiveInfinity)
				{
					num16 = int.MinValue;
				}
				else
				{
					float num17 = (float)global::System.Math.Ceiling(((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x) / ((sizeX + num) * (float)num2));
					num16 = ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
				}
				num14 = num15 * (float)(num16 + -1) + (flag2 ? (-(sizeX2 * 0.5f + (sizeX2 + num3) * (float)index)) : (sizeX2 * 0.5f + (sizeX2 + num3) * (float)index)) - ((flag ? (-(rect.width * 0.5f)) : (rect.width * 0.5f)) - anchoredPosition.x);
			}
			return -(num14 - anchoredPosition.x);
		}

		public void MoveGridPosition(float duration, int index)
		{
			global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
			MoveScrollPosition(duration, GetGridPosition(index));
		}

		public void MoveCenterPosition(float duration, float targetPos)
		{
			global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
			global::UnityEngine.Rect rect = maskRect.rect;
			bool flag = isReverse;
			float sizeX = listViewItemPrefab.SizeX;
			MoveScrollPosition(duration, -((flag ? (-1f) : 1f) * (sizeX * 0.5f) + targetPos - (rect.width * 0.5f * (flag ? (-1f) : 1f) - anchoredPosition.x) - anchoredPosition.x));
		}

		private void MoveScrollPosition(float duration, float targetPos)
		{
			seqMove?.Kill();
			seqMove = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = seqMove.Append(global::DG.Tweening.DOTween.To(() => scrollRect.content.anchoredPosition.x, (float pos) =>
			{
				global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
				scrollRect.content.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = pos,
					y = anchoredPosition.y
				};
				OnValueChangedScroll(withOnScroll: false);
			}, targetPos, duration).SetEase(global::DG.Tweening.Ease.OutCubic));
			seqMove.Play();
		}

		private void OnClickRightArrowButton()
		{
			MoveGridPosition(0.15f, GetCenterIndex() + -1);
		}

		private void OnClickLeftArrowButton()
		{
			MoveGridPosition(0.15f, GetCenterIndex() + 1);
		}
	}
}
