using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using CP.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Sekai.UI
{
	public class SnapScroll : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler
	{
		[global::System.SerializableAttribute]
		public class UpdateCellEvent : global::UnityEngine.Events.UnityEvent<global::UnityEngine.RectTransform, int>
		{
		}

		[global::System.FlagsAttribute]
		public enum ControlMode
		{
			None = 0,
			AutoInterval = 1,
			Tap = 2,
			Swipe = 4,
			Flick = 8
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform pageCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform content;

		[global::UnityEngine.SerializeField]
		[global::CP.Attribute.EnumFlagsAttribute]
		private ControlMode changeMode = ControlMode.AutoInterval | ControlMode.Swipe;

		[global::UnityEngine.SerializeField]
		private float scrollSec = 0.25f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 0.5f)]
		private float scrollableSwipeDistanceRate = 0.5f;

		[global::UnityEngine.SerializeField]
		private float scrollableFlickDistance = 2f;

		[global::UnityEngine.SerializeField]
		private float autoIntervalSec = 3f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 spaceSize = global::UnityEngine.Vector2.zero;

		[global::UnityEngine.SerializeField]
		private UpdateCellEvent onBeginDragCell;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Events.UnityEvent onEndDragCell;

		[global::UnityEngine.SerializeField]
		private UpdateCellEvent onUpdateCurrentCell;

		[global::UnityEngine.SerializeField]
		private UpdateCellEvent onUpdateNextCell;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Events.UnityEvent onStartScroll;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Events.UnityEvent onFinishScroll;

		private int currentPageIndex;

		private int maxPageCount;

		private global::UnityEngine.RectTransform currentPageCell;

		private global::UnityEngine.RectTransform onlyWhenScrollingPageCell;

		private global::UnityEngine.Coroutine scrollCoroutine;

		private int lastMoveDirection;

		private float autoIntervalCnt;

		private float currentDragPos;

		private float prevDragPos;

		private bool isMunalMode;

		private int pointerIdOnDown;

		private ControlMode lastControlMode;

		public UpdateCellEvent OnBeginDragCell => onBeginDragCell;

		public global::UnityEngine.Events.UnityEvent OnEndDragCell => onEndDragCell;

		public UpdateCellEvent OnUpdateCurrentCell => onUpdateCurrentCell;

		public UpdateCellEvent OnUpdateNextCell => onUpdateNextCell;

		public global::UnityEngine.Events.UnityEvent OnStartScroll => onStartScroll;

		public global::UnityEngine.Events.UnityEvent OnFinishScroll => onFinishScroll;

		public int CurrentPageIndex => currentPageIndex;

		public int MaxPageCount => maxPageCount;

		public global::UnityEngine.RectTransform CurrentPageCell => currentPageCell;

		public global::UnityEngine.RectTransform NextPageCell => onlyWhenScrollingPageCell;

		public global::UnityEngine.Vector2 SpaceSize
		{
			get
			{
				return spaceSize;
			}
			set
			{
				spaceSize = value;
			}
		}

		public ControlMode Mode
		{
			get
			{
				return changeMode;
			}
			set
			{
				changeMode = value;
			}
		}

		public void Setup(int pageNum)
		{
			maxPageCount = pageNum;
			StopScrolling();
			DestroyPage();
			CreatePage();
			gameObject.SetActive(pageNum != 0);
		}

		public void Setup(int pageNum, int startPageIndex, global::UnityEngine.Vector2 spaceSize)
		{
			this.spaceSize = spaceSize;
			maxPageCount = pageNum;
			StopScrolling();
			DestroyPage();
			CreatePage();
			gameObject.SetActive(pageNum != 0);
			SetPage(startPageIndex);
		}

		private void CreatePage()
		{
			if (pageCellPrefab == null)
			{
				object[] array = new object[1];
				string text = name;
				if (text != null)
				{
					array[0] = text;
					global::CP.LogUtility.LogError("pageCellPrefabが設定されていません. gameObject.name.{0}", array);
				}
				else
				{
					array[0] = text;
					global::CP.LogUtility.LogError("pageCellPrefabが設定されていません. gameObject.name.{0}", array);
				}
			}
			else
			{
				currentPageCell = UnityEngine.Object.Instantiate(pageCellPrefab, content);
				currentPageCell.name = "currentPageCell";
				if (!currentPageCell.gameObject.activeSelf)
				{
					currentPageCell.gameObject.SetActive(value: true);
				}
				onlyWhenScrollingPageCell = UnityEngine.Object.Instantiate(pageCellPrefab, content);
				onlyWhenScrollingPageCell.name = "onlyWhenScrollingPageCell";
			}
		}

		public void DestroyPage()
		{
			if (currentPageCell != null)
			{
				UnityEngine.Object.Destroy(currentPageCell.gameObject);
			}
			if (onlyWhenScrollingPageCell != null)
			{
				UnityEngine.Object.Destroy(onlyWhenScrollingPageCell.gameObject);
			}
		}

		public void SetPage(int pageIndex)
		{
			global::UnityEngine.RectTransform rectTransform = currentPageCell;
			currentPageIndex = pageIndex;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				y = anchoredPosition.y
			};
			onlyWhenScrollingPageCell.gameObject.SetActive(value: false);
			if ((byte)(sbyte)((byte)changeMode & (byte)1) != (byte)0)
			{
				autoIntervalCnt = 0f;
			}
			onUpdateCurrentCell.Invoke(currentPageCell, pageIndex);
		}

		private void InitByMode()
		{
			if ((byte)(sbyte)((byte)changeMode & (byte)1) != (byte)0)
			{
				autoIntervalCnt = 0f;
			}
		}

		public void ScrollToNextIndex()
		{
			ScrollTo(currentPageIndex + 1);
		}

		public void ScrollToPrevIndex()
		{
			ScrollTo(currentPageIndex + -1);
		}

		public void ScrollTo(int index)
		{
			if (scrollCoroutine == null)
			{
				scrollCoroutine = StartCoroutine(ScrollCore(index));
			}
		}

		private void StopScrolling()
		{
			global::UnityEngine.Coroutine coroutine = scrollCoroutine;
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
				scrollCoroutine = null;
			}
		}

		private bool IsScrolling()
		{
			return scrollCoroutine != null;
		}

		private global::System.Collections.IEnumerator ScrollCore(int index)
		{
			int num = maxPageCount;
			if (!(num <= 1))
			{
				int num2 = global::CP.MathUtility.Wrap(index, 0, num);
				int targetPageIndex = num2;
				if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)changeMode >> (2 & 7)) & (byte)1) << 2 != 0 && num2 == currentPageIndex)
				{
					global::UnityEngine.Vector2 anchoredPosition = currentPageCell.anchoredPosition;
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					if (anchoredPosition.x >= -epsilon && anchoredPosition.x <= epsilon)
					{
						goto IL_0583;
					}
				}
				onStartScroll.Invoke();
				int num3 = currentPageIndex;
				global::UnityEngine.Vector2 beforeMoveCurrentCellPosition = currentPageCell.anchoredPosition;
				global::UnityEngine.Rect rect = currentPageCell.rect;
				float x = spaceSize.x;
				float currectTargetPosX = (rect.width + x) * (float)((((num3 - index >= 1 || num3 - index != 0) ? 1 : 0) < (false ? 1 : 0)) ? (-1) : ((num3 - index >= 1) ? 1 : (num3 - index)));
				global::UnityEngine.Vector2 beforeMoveNextCellPosition = onlyWhenScrollingPageCell.anchoredPosition;
				float num4;
				if (((((num3 - index >= 1 || num3 - index != 0) ? 1 : 0) < (false ? 1 : 0)) ? (-1) : ((num3 - index >= 1 || num3 - index != 0) ? 1 : 0)) == 0 && (byte)(sbyte)((byte)(sbyte)((uint)(byte)changeMode >> (2 & 7)) & (byte)1) << 2 != 0)
				{
					global::UnityEngine.Vector2 anchoredPosition2 = onlyWhenScrollingPageCell.anchoredPosition;
					float x2 = beforeMoveCurrentCellPosition.x;
					beforeMoveNextCellPosition.x = anchoredPosition2.x;
					num4 = anchoredPosition2.x + (anchoredPosition2.x - x2);
				}
				else
				{
					beforeMoveNextCellPosition.x = beforeMoveCurrentCellPosition.x - currectTargetPosX;
					num4 = 0f;
				}
				float onlyWhenSrollingTargetPosX = num4;
				if ((uint)(lastControlMode + -1) <= 1u)
				{
					CheckUpdateNextCellEvent((((num3 - index >= 1 || num3 - index != 0) ? 1 : 0) < (false ? 1 : 0)) ? (-1) : ((num3 - index >= 1) ? 1 : (num3 - index)), targetPageIndex);
				}
				float scrollSecCnt = 0f;
				float num5 = 0f;
				while (true)
				{
					float num6 = scrollSec;
					if (!(num5 < num6))
					{
						break;
					}
					global::UnityEngine.RectTransform rectTransform = currentPageCell;
					float y = beforeMoveCurrentCellPosition.y;
					float num7 = currectTargetPosX;
					float x3 = beforeMoveCurrentCellPosition.x;
					global::UnityEngine.Vector2 anchoredPosition3 = default;
					float num13;
					if (!(num5 / num6 < 0f))
					{
						float num8 = num5 / num6;
						float num9 = 1f;
						float num10 = num8;
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
					}
					else
					{
						num13 = 0f;
					}
					anchoredPosition3.x = x3 + num13 * (num7 - x3);
					anchoredPosition3.y = y;
					rectTransform.anchoredPosition = anchoredPosition3;
					global::UnityEngine.RectTransform rectTransform2 = onlyWhenScrollingPageCell;
					float y2 = beforeMoveNextCellPosition.y;
					float num14 = onlyWhenSrollingTargetPosX;
					float x4 = beforeMoveNextCellPosition.x;
					global::UnityEngine.Vector2 anchoredPosition4 = default;
					float num20;
					if (!(num5 / num6 < 0f))
					{
						float num15 = num5 / num6;
						float num16 = 1f;
						float num17 = num15;
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
						uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
					}
					else
					{
						num20 = 0f;
					}
					anchoredPosition4.x = x4 + num20 * (num14 - x4);
					anchoredPosition4.y = y2;
					rectTransform2.anchoredPosition = anchoredPosition4;
					yield return null;
					float num21 = scrollSecCnt;
					float deltaTime = global::UnityEngine.Time.deltaTime;
					scrollSecCnt = num21 + deltaTime;
					num5 = num21 + deltaTime;
				}
				int num22 = targetPageIndex;
				if (num22 != currentPageIndex)
				{
					global::UnityEngine.RectTransform rectTransform3 = currentPageCell;
					currentPageCell = onlyWhenScrollingPageCell;
					onlyWhenScrollingPageCell = rectTransform3;
					num22 = targetPageIndex;
				}
				SetPage(num22);
				scrollCoroutine = null;
				onFinishScroll.Invoke();
				yield break;
			}
			IL_0583:
			scrollCoroutine = null;
		}

		private void Update()
		{
			if ((byte)(sbyte)((byte)changeMode & (byte)1) != (byte)0)
			{
				UpdateAutoInterval();
			}
		}

		private void InitAutoInterval()
		{
			autoIntervalCnt = 0f;
		}

		private void UpdateAutoInterval()
		{
			if (scrollCoroutine == null)
			{
				if (isMunalMode)
				{
					autoIntervalCnt = 0f;
					return;
				}
				float num = autoIntervalCnt;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num2 = autoIntervalSec;
				autoIntervalCnt = num + deltaTime;
				if (num + deltaTime >= num2)
				{
					int num3 = currentPageIndex;
					lastControlMode = ControlMode.AutoInterval;
					ScrollTo(num3 + 1);
				}
			}
			else
			{
				autoIntervalCnt = 0f;
			}
		}

		void global::UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			int pointerId = eventData.pointerId;
			if ((uint)(pointerId + 1) <= 1u)
			{
				pointerIdOnDown = pointerId;
			}
			isMunalMode = true;
		}

		void global::UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (pointerIdOnDown == eventData.pointerId)
			{
				isMunalMode = false;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (pointerIdOnDown == eventData.pointerId)
			{
				if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)changeMode >> (1 & 7)) & (byte)1) << 1 != 0)
				{
					ScrollTo(currentPageIndex + 1);
				}
				isMunalMode = false;
			}
		}

		public bool CanDragProcess()
		{
			if (maxPageCount < 2)
			{
				return false;
			}
			return scrollCoroutine == null;
		}

		private void CheckUpdateNextCellEvent(int direction, int targetPageIndex)
		{
			if (!onlyWhenScrollingPageCell.gameObject.activeSelf || lastMoveDirection != direction)
			{
				onUpdateNextCell.Invoke(onlyWhenScrollingPageCell, targetPageIndex);
				global::UnityEngine.RectTransform rectTransform = onlyWhenScrollingPageCell;
				lastMoveDirection = direction;
				rectTransform.gameObject.SetActive(value: true);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (maxPageCount < 2 || scrollCoroutine != null || pointerIdOnDown != eventData.pointerId)
			{
				return;
			}
			ControlMode controlMode = changeMode;
			if ((((uint)controlMode >> 2) & 3) << 2 != 0)
			{
				if ((controlMode & ControlMode.AutoInterval) != 0)
				{
					autoIntervalCnt = 0f;
				}
				global::UnityEngine.Vector2 anchoredPosition = currentPageCell.anchoredPosition;
				currentDragPos = anchoredPosition.x;
				prevDragPos = anchoredPosition.x;
			}
			onBeginDragCell.Invoke(arg0: currentPageCell, arg1: currentPageIndex);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (maxPageCount < 2 || scrollCoroutine != null || pointerIdOnDown != eventData.pointerId)
			{
				return;
			}
			ControlMode controlMode = changeMode;
			if ((((uint)controlMode >> 2) & 1) << 2 == 0)
			{
				if ((((uint)controlMode >> 3) & 1) << 3 != 0)
				{
					currentDragPos = (prevDragPos = currentDragPos) + eventData.delta.x;
				}
				return;
			}
			global::UnityEngine.RectTransform rectTransform = currentPageCell;
			currentDragPos = (prevDragPos = currentDragPos) + eventData.delta.x;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			global::UnityEngine.RectTransform rectTransform2 = currentPageCell;
			float x = eventData.delta.x;
			float y = eventData.delta.y;
			float x2 = global::UnityEngine.Vector2.right.x;
			float y2 = global::UnityEngine.Vector2.right.y;
			global::UnityEngine.Rect rect = rectTransform2.rect;
			float x3 = spaceSize.x;
			if (!(global::System.Math.Abs(anchoredPosition.x + x2 * x) >= rect.width + x3))
			{
				currentPageCell.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x + x2 * x,
					y = anchoredPosition.y + y2 * y
				};
			}
			else
			{
				global::UnityEngine.RectTransform rectTransform3 = onlyWhenScrollingPageCell;
				onlyWhenScrollingPageCell = currentPageCell;
				currentPageCell = rectTransform3;
				int num = currentPageIndex;
				int exclusiveMax = maxPageCount;
				currentPageIndex = num + ((anchoredPosition.x + x2 * x <= 0f) ? 1 : (-1));
				currentPageIndex = global::CP.MathUtility.Wrap(num + ((anchoredPosition.x + x2 * x <= 0f) ? 1 : (-1)), 0, exclusiveMax);
				float x4 = global::CP.MathUtility.Wrap(anchoredPosition.x + x2 * x, -(rect.width + x3), rect.width + x3);
				onlyWhenScrollingPageCell.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x4,
					y = anchoredPosition.y + y2 * y
				};
				SetPage(currentPageIndex);
			}
			int num2 = currentPageIndex;
			CheckUpdateNextCellEvent(targetPageIndex: global::CP.MathUtility.Wrap(num2 + ((anchoredPosition.x + x2 * x <= 0f) ? 1 : (-1)), 0, maxPageCount), direction: (anchoredPosition.x + x2 * x <= 0f) ? 1 : (-1));
			global::UnityEngine.Vector2 anchoredPosition2 = currentPageCell.anchoredPosition;
			global::UnityEngine.Rect rect2 = currentPageCell.rect;
			global::UnityEngine.RectTransform rectTransform4 = onlyWhenScrollingPageCell;
			float x5 = spaceSize.x;
			rectTransform4.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition2.x + (rect2.width + x5) * (float)((anchoredPosition.x + x2 * x <= 0f) ? 1 : (-1)),
				y = anchoredPosition2.y
			};
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (maxPageCount < 2 || scrollCoroutine != null || pointerIdOnDown != eventData.pointerId)
			{
				return;
			}
			ControlMode controlMode = changeMode;
			isMunalMode = false;
			int index;
			if ((((uint)controlMode >> 2) & 1) << 2 == 0)
			{
				if ((((uint)controlMode >> 3) & 1) << 3 != 0)
				{
					float num = currentDragPos;
					float num2 = prevDragPos;
					float num3 = scrollableFlickDistance;
					int num4 = currentPageIndex;
					lastControlMode = ControlMode.Flick;
					ScrollTo(num4 + ((global::System.Math.Abs(num2 - num) >= num3) ? ((num2 - num <= 0f) ? 1 : (-1)) : 0));
				}
			}
			else
			{
				global::UnityEngine.RectTransform rectTransform = currentPageCell;
				lastControlMode = ControlMode.Swipe;
				global::UnityEngine.Rect rect = rectTransform.rect;
				global::UnityEngine.Vector2 anchoredPosition = currentPageCell.anchoredPosition;
				float num5 = scrollableSwipeDistanceRate;
				float num6;
				int num10;
				if (global::System.Math.Abs(anchoredPosition.x) >= rect.width * num5)
				{
					num6 = anchoredPosition.x;
					num10 = currentPageIndex;
					index = ((num6 <= 0f) ? 1 : (-1)) + num10;
					goto IL_0372;
				}
				if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)changeMode >> (3 & 7)) & (byte)1) << 3 != 0)
				{
					float num7 = currentDragPos;
					float num8 = prevDragPos;
					float num9 = scrollableFlickDistance;
					if (global::System.Math.Abs(num8 - num7) >= num9)
					{
						num6 = num8 - num7;
						num10 = currentPageIndex;
						index = ((num6 <= 0f) ? 1 : (-1)) + num10;
						goto IL_0372;
					}
					index = currentPageIndex;
				}
				else
				{
					index = currentPageIndex;
				}
				goto IL_0372;
			}
			IL_0382:
			onEndDragCell.Invoke();
			return;
			IL_0372:
			ScrollTo(index);
			goto IL_0382;
		}
	}
}
