using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using CP.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.UI
{
	public class PageChanger : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler
	{
		[global::System.FlagsAttribute]
		public enum ChangeMode
		{
			AutoInterval = 1,
			Tap = 2,
			Swipe = 4,
			Flick = 8
		}

		[global::UnityEngine.SerializeField]
		protected PageChangerCell pageCellPrefab;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform pageRoot;

		[global::UnityEngine.SerializeField]
		protected float scrollSec = 0.25f;

		[global::UnityEngine.SerializeField]
		private PageCarousel pageCarousel;

		protected internal int pageIndex;

		protected int pageNum;

		protected PageChangerCell currectPageCell;

		protected PageChangerCell onlyWhenScrollingPageCell;

		protected global::UnityEngine.Coroutine scrollCoroutine;

		[global::UnityEngine.SerializeField]
		[global::CP.Attribute.EnumFlagsAttribute]
		protected ChangeMode changeMode = ChangeMode.AutoInterval | ChangeMode.Swipe;

		[global::UnityEngine.SerializeField]
		protected float autoIntervalSec = 3f;

		protected float autoIntervalCnt;

		protected bool isPause;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 0.5f)]
		protected float scrollableSwipeDistanceRate = 0.5f;

		[global::UnityEngine.SerializeField]
		protected float scrollableFlickDistance = 2f;

		protected float currentDragPos;

		protected float prevDragPos;

		protected int prevDragPageIndex;

		protected bool enableDrag;

		public global::System.Action<global::Sekai.UI.PageChangerCell> OnInstantiateCell { get; set; }

		public global::System.Action<global::Sekai.UI.PageChangerCell, int> OnCreateCell { get; set; }

		public global::System.Action<global::Sekai.UI.PageChangerCell, int> OnChangPageCell { get; set; }

		public int PageIndex => pageIndex;

		public int PageNum => pageNum;

		public void Setup(int pageNum, int initPageIndex = 0)
		{
			this.pageNum = pageNum;
			StopScrolling();
			DestroyPage();
			CreatePage();
			gameObject.SetActive(pageNum != 0);
			pageCarousel?.gameObject.SetActive(pageNum != 0);
			if (pageNum != 0)
			{
				if (pageCarousel != null)
				{
					pageCarousel.Setup(this);
				}
				SetPage(initPageIndex);
			}
		}

		public void Setup(global::System.Action<global::Sekai.UI.PageChangerCell> onInstantiateCell, global::System.Action<global::Sekai.UI.PageChangerCell, int> onCreateCell, int pageNum, int initPageIndex = 0)
		{
			OnInstantiateCell = onInstantiateCell;
			OnCreateCell = onCreateCell;
			Setup(pageNum, initPageIndex);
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
				currectPageCell = global::CP.GameObjectUtility.Instantiate<PageChangerCell>(pageCellPrefab.gameObject, pageRoot);
				global::CP.SystemUtility.SafeCallback(OnInstantiateCell, currectPageCell);
				onlyWhenScrollingPageCell = global::CP.GameObjectUtility.Instantiate<PageChangerCell>(pageCellPrefab.gameObject, pageRoot);
				global::CP.SystemUtility.SafeCallback(OnInstantiateCell, onlyWhenScrollingPageCell);
			}
		}

		public void DestroyPage()
		{
			if (currectPageCell != null)
			{
				UnityEngine.Object.Destroy(currectPageCell.gameObject);
			}
			if (onlyWhenScrollingPageCell != null)
			{
				UnityEngine.Object.Destroy(onlyWhenScrollingPageCell.gameObject);
			}
		}

		public void SetPage(int pageIndex)
		{
			PageChangerCell pageChangerCell = currectPageCell;
			this.pageIndex = pageIndex;
			global::UnityEngine.Transform transform = pageChangerCell.transform;
			float posY = currectPageCell.PosY;
			(transform as global::UnityEngine.RectTransform).anchoredPosition = new global::UnityEngine.Vector2
			{
				y = posY
			};
			onlyWhenScrollingPageCell.gameObject.SetActive(value: false);
			if ((byte)(sbyte)((byte)changeMode & (byte)1) != (byte)0)
			{
				autoIntervalCnt = 0f;
				isPause = false;
			}
			global::CP.SystemUtility.SafeCallback(OnCreateCell, currectPageCell, pageIndex);
			global::CP.SystemUtility.SafeCallback(OnChangPageCell, currectPageCell, pageIndex);
			if (pageCarousel != null)
			{
				pageCarousel.ChangeCell(pageIndex);
			}
		}

		public void Refresh()
		{
			SetPage(pageIndex);
		}

		public void PageCarouselSetActive(bool isActive)
		{
			pageCarousel.gameObject.SetActive(isActive);
		}

		protected void InitByMode()
		{
			if ((byte)(sbyte)((byte)changeMode & (byte)1) != (byte)0)
			{
				autoIntervalCnt = 0f;
				isPause = false;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Next()
		{
			Scroll(pageIndex + 1);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Prev()
		{
			Scroll(pageIndex + -1);
		}

		public virtual void Scroll(int index)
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

		protected bool IsScrolling()
		{
			return scrollCoroutine != null;
		}

		protected global::System.Collections.IEnumerator ScrollCore(int index)
		{
			int num = pageNum;
			int num2;
			int targetPageIndex;
			if (num > 1)
			{
				num2 = global::CP.MathUtility.Wrap(index, 0, num);
				targetPageIndex = num2;
				if (num2 != pageIndex)
				{
					goto IL_01d6;
				}
				if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)changeMode >> (2 & 7)) & (byte)1) << 2 != 0)
				{
					global::UnityEngine.Vector2 anchoredPosition = (currectPageCell.transform as global::UnityEngine.RectTransform).anchoredPosition;
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					if (!(anchoredPosition.x >= -epsilon) || !(anchoredPosition.x <= epsilon))
					{
						num2 = targetPageIndex;
						goto IL_01d6;
					}
				}
			}
			CancelScroll();
			yield break;
			IL_01d6:
			ShowPageScrollCell(num2);
			yield return StartCoroutine(UpdateCellPosition(index));
			FinishedCellPositionUpdate(targetPageIndex);
		}

		protected virtual void CancelScroll()
		{
			scrollCoroutine = null;
		}

		protected virtual void ShowPageScrollCell(int targetPageIndex)
		{
			onlyWhenScrollingPageCell.gameObject.SetActive(value: true);
			global::CP.SystemUtility.SafeCallback(OnCreateCell, onlyWhenScrollingPageCell, targetPageIndex);
		}

		protected virtual global::System.Collections.IEnumerator UpdateCellPosition(int index)
		{
			int num = pageIndex;
			global::UnityEngine.Vector2 anchoredPosition = (currectPageCell.transform as global::UnityEngine.RectTransform).anchoredPosition;
			float currectInitPosX = anchoredPosition.x;
			float width = currectPageCell.Width;
			float currectTargetPosX = width * -(float)((((index - num >= 1 || index - num != 0) ? 1 : 0) < (false ? 1 : 0)) ? (-1) : ((index - num >= 1) ? 1 : (index - num)));
			float onlyWhenSrollingInitPosX;
			float num3;
			if (((((index - num >= 1 || index - num != 0) ? 1 : 0) < (false ? 1 : 0)) ? (-1) : ((index - num >= 1 || index - num != 0) ? 1 : 0)) == 0 && (byte)(sbyte)((byte)(sbyte)((uint)(byte)changeMode >> (2 & 7)) & (byte)1) << 2 != 0)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = (onlyWhenScrollingPageCell.transform as global::UnityEngine.RectTransform).anchoredPosition;
				float num2 = currectInitPosX;
				onlyWhenSrollingInitPosX = anchoredPosition2.x;
				num3 = anchoredPosition2.x - num2;
			}
			else
			{
				onlyWhenSrollingInitPosX = anchoredPosition.x - width * -(float)((((index - num >= 1 || index - num != 0) ? 1 : 0) < (false ? 1 : 0)) ? (-1) : ((index - num >= 1) ? 1 : (index - num)));
				num3 = 0f;
			}
			float onlyWhenSrollingTargetPosX = num3;
			float scrollSecCnt = 0f;
			float num4 = 0f;
			while (true)
			{
				float num5 = scrollSec;
				if (!(num4 < num5))
				{
					break;
				}
				global::UnityEngine.Transform transform = currectPageCell.transform;
				PageChangerCell pageChangerCell = currectPageCell;
				float num6 = currectInitPosX;
				float num7 = currectTargetPosX;
				float posY = pageChangerCell.PosY;
				global::UnityEngine.RectTransform obj = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.Vector2 anchoredPosition3 = default;
				float num13;
				if (!(num4 / num5 < 0f))
				{
					float num8 = num4 / num5;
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
				anchoredPosition3.x = num6 + num13 * (num7 - num6);
				anchoredPosition3.y = posY;
				obj.anchoredPosition = anchoredPosition3;
				global::UnityEngine.Transform transform2 = onlyWhenScrollingPageCell.transform;
				PageChangerCell pageChangerCell2 = currectPageCell;
				float num14 = onlyWhenSrollingInitPosX;
				float num15 = onlyWhenSrollingTargetPosX;
				float posY2 = pageChangerCell2.PosY;
				global::UnityEngine.RectTransform obj2 = transform2 as global::UnityEngine.RectTransform;
				global::UnityEngine.Vector2 anchoredPosition4 = default;
				float num21;
				if (!(num4 / num5 < 0f))
				{
					float num16 = num4 / num5;
					float num17 = 1f;
					float num18 = num16;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
				}
				else
				{
					num21 = 0f;
				}
				anchoredPosition4.x = num14 + num21 * (num15 - num14);
				anchoredPosition4.y = posY2;
				obj2.anchoredPosition = anchoredPosition4;
				yield return null;
				float num22 = scrollSecCnt;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				scrollSecCnt = num22 + deltaTime;
				num4 = num22 + deltaTime;
			}
		}

		protected virtual void FinishedCellPositionUpdate(int targetPageIndex)
		{
			PageChangerCell pageChangerCell = currectPageCell;
			currectPageCell = onlyWhenScrollingPageCell;
			onlyWhenScrollingPageCell = pageChangerCell;
			SetPage(targetPageIndex);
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
			isPause = false;
		}

		private void UpdateAutoInterval()
		{
			if (scrollCoroutine == null && !isPause)
			{
				float num = autoIntervalCnt;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num2 = autoIntervalSec;
				autoIntervalCnt = num + deltaTime;
				if (num + deltaTime >= num2)
				{
					Scroll(pageIndex + 1);
				}
			}
		}

		public void Pause()
		{
			isPause = true;
		}

		public void Resume()
		{
			isPause = false;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)changeMode >> (1 & 7)) & (byte)1) << 1 != 0)
			{
				Scroll(pageIndex + 1);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (pageNum <= 1)
			{
				enableDrag = false;
				return;
			}
			global::UnityEngine.Coroutine coroutine = scrollCoroutine;
			enableDrag = coroutine == null;
			if (coroutine != null)
			{
				return;
			}
			ChangeMode changeMode = this.changeMode;
			if ((((uint)changeMode >> 2) & 1) << 2 == 0)
			{
				if ((((uint)changeMode >> 3) & 1) << 3 != 0)
				{
					if ((changeMode & ChangeMode.AutoInterval) != 0)
					{
						autoIntervalCnt = 0f;
					}
					PageChangerCell pageChangerCell = currectPageCell;
					isPause = true;
					global::UnityEngine.Vector2 anchoredPosition = (pageChangerCell.transform as global::UnityEngine.RectTransform).anchoredPosition;
					currentDragPos = anchoredPosition.x;
					prevDragPos = anchoredPosition.x;
				}
				return;
			}
			if ((changeMode & ChangeMode.AutoInterval) != 0)
			{
				autoIntervalCnt = 0f;
			}
			PageChangerCell pageChangerCell2 = currectPageCell;
			isPause = true;
			global::UnityEngine.Vector2 anchoredPosition2 = (pageChangerCell2.transform as global::UnityEngine.RectTransform).anchoredPosition;
			PageChangerCell pageChangerCell3 = onlyWhenScrollingPageCell;
			currentDragPos = anchoredPosition2.x;
			prevDragPos = anchoredPosition2.x;
			pageChangerCell3.gameObject.SetActive(value: true);
			int param = pageIndex;
			global::System.Action<global::Sekai.UI.PageChangerCell, int> action = OnCreateCell;
			PageChangerCell param2 = onlyWhenScrollingPageCell;
			prevDragPageIndex = param;
			global::CP.SystemUtility.SafeCallback(action, param2, param);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!enableDrag)
			{
				return;
			}
			ChangeMode changeMode = this.changeMode;
			if ((((uint)changeMode >> 2) & 1) << 2 == 0)
			{
				if ((((uint)changeMode >> 3) & 1) << 3 != 0)
				{
					currentDragPos = (prevDragPos = currentDragPos) + eventData.delta.x;
				}
				return;
			}
			float num = (prevDragPos = currentDragPos);
			float x = eventData.delta.x;
			PageChangerCell pageChangerCell = currectPageCell;
			currentDragPos = num + x;
			global::UnityEngine.Vector2 anchoredPosition = (pageChangerCell.transform as global::UnityEngine.RectTransform).anchoredPosition;
			PageChangerCell pageChangerCell2 = currectPageCell;
			float x2 = eventData.delta.x;
			float width = pageChangerCell2.Width;
			float num2;
			if (!(global::System.Math.Abs(anchoredPosition.x + x2) >= width))
			{
				num2 = anchoredPosition.x + x2;
			}
			else
			{
				int num3 = pageIndex;
				int exclusiveMax = pageNum;
				int num4 = num3;
				int num5;
				if (!(anchoredPosition.x + x2 >= 0f))
				{
					if ((float)global::System.Math.Ceiling(global::System.Math.Abs(anchoredPosition.x + x2) / width) == float.PositiveInfinity)
					{
						num5 = int.MinValue;
					}
					else
					{
						float num6 = (float)global::System.Math.Ceiling(global::System.Math.Abs(anchoredPosition.x + x2) / width);
						num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
					}
				}
				else
				{
					int num7;
					if ((float)global::System.Math.Ceiling(global::System.Math.Abs(anchoredPosition.x + x2) / width) == float.PositiveInfinity)
					{
						num7 = int.MinValue;
					}
					else
					{
						float num8 = (float)global::System.Math.Ceiling(global::System.Math.Abs(anchoredPosition.x + x2) / width);
						num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
					}
					num5 = -num7;
				}
				pageIndex = num4 + num5;
				int num9 = num3;
				int num10;
				if (!(anchoredPosition.x + x2 >= 0f))
				{
					if ((float)global::System.Math.Ceiling(global::System.Math.Abs(anchoredPosition.x + x2) / width) == float.PositiveInfinity)
					{
						num10 = int.MinValue;
					}
					else
					{
						float num11 = (float)global::System.Math.Ceiling(global::System.Math.Abs(anchoredPosition.x + x2) / width);
						num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
					}
				}
				else
				{
					int num12;
					if ((float)global::System.Math.Ceiling(global::System.Math.Abs(anchoredPosition.x + x2) / width) == float.PositiveInfinity)
					{
						num12 = int.MinValue;
					}
					else
					{
						float num13 = (float)global::System.Math.Ceiling(global::System.Math.Abs(anchoredPosition.x + x2) / width);
						num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
					}
					num10 = -num12;
				}
				global::CP.SystemUtility.SafeCallback(param2: pageIndex = global::CP.MathUtility.Wrap(num9 + num10, 0, exclusiveMax), action: OnCreateCell, param1: currectPageCell);
				float width2 = currectPageCell.Width;
				num2 = global::CP.MathUtility.Wrap(anchoredPosition.x + x2, -width2, width2);
				pageChangerCell2 = currectPageCell;
			}
			(pageChangerCell2.transform as global::UnityEngine.RectTransform).anchoredPosition = new global::UnityEngine.Vector2
			{
				x = num2,
				y = anchoredPosition.y + 0f
			};
			global::UnityEngine.Vector2 anchoredPosition2 = (currectPageCell.transform as global::UnityEngine.RectTransform).anchoredPosition;
			int num14 = pageIndex;
			int num15 = prevDragPageIndex;
			if (((anchoredPosition2.x <= 0f) ? 1 : (-1)) + num14 != num15)
			{
				global::CP.SystemUtility.SafeCallback(param2: prevDragPageIndex = global::CP.MathUtility.Wrap(((anchoredPosition2.x <= 0f) ? 1 : (-1)) + num14, 0, pageNum), action: OnCreateCell, param1: onlyWhenScrollingPageCell);
			}
			PageChangerCell pageChangerCell3 = currectPageCell;
			PageChangerCell pageChangerCell4 = onlyWhenScrollingPageCell;
			int num16 = pageIndex;
			float width3 = pageChangerCell3.Width;
			(pageChangerCell4.transform as global::UnityEngine.RectTransform).anchoredPosition = new global::UnityEngine.Vector2
			{
				x = num2 + width3 * (float)(((anchoredPosition2.x <= 0f) ? 1 : (-1)) + num14 - num16),
				y = anchoredPosition.y + 0f
			};
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!enableDrag)
			{
				return;
			}
			ChangeMode changeMode = this.changeMode;
			if ((((uint)changeMode >> 2) & 1) << 2 == 0)
			{
				if ((((uint)changeMode >> 3) & 1) << 3 != 0)
				{
					float num = currentDragPos;
					float num2 = prevDragPos;
					float num3 = scrollableFlickDistance;
					Scroll(pageIndex + ((global::System.Math.Abs(num2 - num) >= num3) ? ((num2 - num <= 0f) ? 1 : (-1)) : 0));
					isPause = false;
				}
				return;
			}
			PageChangerCell pageChangerCell = currectPageCell;
			float width = pageChangerCell.Width;
			global::UnityEngine.Vector2 anchoredPosition = (pageChangerCell.transform as global::UnityEngine.RectTransform).anchoredPosition;
			float num4 = currentDragPos;
			float num5 = prevDragPos;
			float num6 = scrollableSwipeDistanceRate;
			int index;
			if (global::System.Math.Abs(anchoredPosition.x) >= width * num6)
			{
				float x = anchoredPosition.x;
				int num7 = pageIndex;
				index = ((x <= 0f) ? 1 : (-1)) + num7;
			}
			else if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)this.changeMode >> (3 & 7)) & (byte)1) << 3 != 0)
			{
				float num8 = scrollableFlickDistance;
				if (global::System.Math.Abs(num5 - num4) >= num8)
				{
					float x = num5 - num4;
					int num7 = pageIndex;
					index = ((x <= 0f) ? 1 : (-1)) + num7;
				}
				else
				{
					index = pageIndex;
				}
			}
			else
			{
				index = pageIndex;
			}
			Scroll(index);
			isPause = false;
		}
	}
}
