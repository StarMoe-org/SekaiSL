using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public class StampCardPageChanger : global::Sekai.UI.PageChanger
	{
		public void OverridePageCellPrefab(global::Sekai.UI.PageChangerCell prefab)
		{
			pageCellPrefab = prefab;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (enableDrag = CanEnableDrag())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.RegisterTouchControl(this, eventData);
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.FinishControlSelectable();
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CancelLongPressCheck();
				InitByMode();
				Pause();
				global::UnityEngine.Vector2 anchoredPosition = (currectPageCell.transform as global::UnityEngine.RectTransform).anchoredPosition;
				global::Sekai.UI.PageChangerCell pageChangerCell = onlyWhenScrollingPageCell;
				currentDragPos = anchoredPosition.x;
				prevDragPos = anchoredPosition.x;
				pageChangerCell.gameObject.SetActive(value: true);
				int param = pageIndex;
				global::System.Action<global::Sekai.UI.PageChangerCell, int> onCreateCell = OnCreateCell;
				global::Sekai.UI.PageChangerCell param2 = onlyWhenScrollingPageCell;
				prevDragPageIndex = param;
				global::CP.SystemUtility.SafeCallback(onCreateCell, param2, param);
			}
		}

		private bool CanEnableDrag()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount())
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CheckAndResetIntervalTime(InputManager.IntervalUseType.Use))
				{
					return false;
				}
				if (!ScreenManager.Instance.CanTapByRootCanvas())
				{
					return false;
				}
				if (pageNum < 2)
				{
					return false;
				}
				return !IsScrolling();
			}
			return false;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!IsScrolling() && global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData))
			{
				base.OnDrag(eventData);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ReleaseTouchControl(this);
				base.OnEndDrag(eventData);
			}
		}

		public override void Scroll(int index)
		{
			if (!IsScrolling())
			{
				ScreenManager.Instance.DisableTapScreen(this);
				scrollCoroutine = StartCoroutine(ScrollCore(index));
			}
		}

		protected override void CancelScroll()
		{
			scrollCoroutine = null;
			onlyWhenScrollingPageCell.gameObject.SetActive(value: false);
			ScreenManager.Instance.EnableTapScreen(this);
		}

		protected override void ShowPageScrollCell(int targetPageIndex)
		{
			if (pageIndex != targetPageIndex || !onlyWhenScrollingPageCell.gameObject.activeSelf)
			{
				onlyWhenScrollingPageCell.gameObject.SetActive(value: true);
				global::CP.SystemUtility.SafeCallback(OnCreateCell, onlyWhenScrollingPageCell, targetPageIndex);
			}
		}

		protected override void FinishedCellPositionUpdate(int targetPageIndex)
		{
			global::Sekai.UI.PageChangerCell pageChangerCell = currectPageCell;
			currectPageCell = onlyWhenScrollingPageCell;
			onlyWhenScrollingPageCell = pageChangerCell;
			SetPage(targetPageIndex);
			ScreenManager.Instance.EnableTapScreen(this);
			scrollCoroutine = null;
		}
	}
}
