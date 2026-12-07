using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public abstract class UIPartsLeftTabListBase : global::UnityEngine.MonoBehaviour, IUIPartsLeftTabList
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller scroller;

		[global::UnityEngine.SerializeField]
		private CustomImage topScrollableIcon;

		[global::UnityEngine.SerializeField]
		private CustomImage bottomScrollableIcon;

		protected UIPartsLeftTabListCellBase.ViewData[] cellDataList;

		private global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase, int> OnSetupCell;

		[global::UnityEngine.SerializeField]
		private CustomScrollRect scrollRect;

		private global::System.Threading.CancellationTokenSource _updateScrollIconCts;

		public global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> OnSelectCell { get; set; }

		public global::System.Action OnSelectedCell { get; set; }

		private void Awake()
		{
			if (scrollRect == null && scroller != null)
			{
				scrollRect = scroller.GetComponent<CustomScrollRect>();
			}
		}

		public virtual void Initialize(UIPartsLeftTabListCellBase.ViewData[] datas, UIPartsLeftTabListCellBase.ViewData selectedViewData)
		{
			SetCellData(datas, selectedViewData);
			SetScroller();
			SetScrollRect();
		}

		public virtual void Initialize(UIPartsLeftTabListCellBase.ViewData[] dataList, int selectedId)
		{
			Initialize(dataList, dataList.FirstOrDefault((UIPartsLeftTabListCellBase.ViewData x) => x.Id == selectedId));
		}

		public void SetSelected(UIPartsLeftTabListCellBase.ViewData viewData)
		{
			cellDataList.ForEach((UIPartsLeftTabListCellBase.ViewData x, int i) =>
			{
				x.IsSelected = false;
			});
			GetSelectTabViewData(viewData).IsSelected = true;
		}

		private void SetCellData(UIPartsLeftTabListCellBase.ViewData[] datas, UIPartsLeftTabListCellBase.ViewData selectedViewData)
		{
			cellDataList = datas;
			SetSelected(selectedViewData);
			if (cellDataList.Any())
			{
				cellDataList.Last().IsLast = true;
			}
		}

		private void SetScroller()
		{
			if (!(scroller == null))
			{
				scroller.onUpdateItem.RemoveAllListeners();
				scroller.onUpdateItem.AddListener(OnCreateCell);
				UIPartsLeftTabListCellBase.ViewData[] array = cellDataList;
				scroller.Refresh(array.Length);
			}
		}

		public void SetScrollRect()
		{
			scrollRect.OnDragEvent = SetScrollableIcon;
			scrollRect.onValueChanged.RemoveListener(OnScrollValueChanged);
			scrollRect.onValueChanged.AddListener(OnScrollValueChanged);
			global::System.Threading.CancellationTokenSource updateScrollIconCts = _updateScrollIconCts;
			if (updateScrollIconCts != null)
			{
				updateScrollIconCts.Cancel();
				_updateScrollIconCts?.Dispose();
			}
			_updateScrollIconCts = new global::System.Threading.CancellationTokenSource();
			UpdateScrollIconAfterLayout(_updateScrollIconCts.Token).Forget();
		}

		private void OnDestroy()
		{
			scrollRect?.onValueChanged.RemoveListener(OnScrollValueChanged);
			global::System.Threading.CancellationTokenSource updateScrollIconCts = _updateScrollIconCts;
			if (updateScrollIconCts != null)
			{
				updateScrollIconCts.Cancel();
				_updateScrollIconCts?.Dispose();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid UpdateScrollIconAfterLayout(global::System.Threading.CancellationToken cancellationToken)
		{
			if (!gameObject.activeInHierarchy)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => gameObject.activeInHierarchy, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			}
			UpdateScrollableState();
		}

		private void OnScrollValueChanged(global::UnityEngine.Vector2 _)
		{
			SetScrollableIcon();
		}

		private void UpdateScrollableState()
		{
			bool scrollable = scrollRect.Scrollable;
			topScrollableIcon.SetActive(scrollable);
			bottomScrollableIcon.SetActive(scrollable);
			if (scrollable)
			{
				SetScrollableIcon();
			}
		}

		private void SetScrollableIcon()
		{
			CustomScrollRect.ReachedEdgeData reachedEdge = scrollRect.GetReachedEdge();
			topScrollableIcon.Alpha = (reachedEdge.Top ? 0.2f : 1f);
			bottomScrollableIcon.Alpha = (reachedEdge.Bottom ? 0.2f : 1f);
		}

		private void OnCreateCell(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			UIPartsLeftTabListCellBase component = instance.GetComponent<UIPartsLeftTabListCellBase>();
			UIPartsLeftTabListCellBase.ViewData viewData = cellDataList[dataIndex];
			viewData.OnSelectEvent = OnSelect;
			UIPartsLeftTabListCellBase.ViewData[] array = cellDataList;
			int num = array.Length;
			UIPartsLeftTabListCellBase.ViewData viewData2 = array[dataIndex];
			component.Setup(viewData);
			global::CP.SystemUtility.SafeCallback(OnSetupCell, component, dataIndex);
		}

		private void OnSelect(UIPartsLeftTabListCellBase.ViewData viewData)
		{
			if (AllowsPublishSelectEvent(cellDataList?.FirstOrDefault((UIPartsLeftTabListCellBase.ViewData x) => x.IsSelected), viewData))
			{
				SetSelected(viewData);
				scroller.Refresh(resetContentPosition: false);
				global::CP.SystemUtility.SafeCallback(OnSelectCell, viewData);
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(OnSelectedCell);
			}
		}

		private UIPartsLeftTabListCellBase.ViewData GetSelectTabViewData(UIPartsLeftTabListCellBase.ViewData viewData)
		{
			if (viewData.IsSub)
			{
				UIPartsLeftTabListCellBase.ViewData[] array = cellDataList;
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					global::System.Func<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, bool> func2 = default;
					while (true)
					{
						UIPartsLeftTabListCellBase.ViewData viewData2 = array[(nint)num];
						if (viewData2.HasSubData)
						{
							global::System.Func<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, bool> func = func2;
							UIPartsLeftTabListCellBase.ViewData[] subTabListViewData = viewData2.SubTabListViewData;
							if (func == null)
							{
								func = (func2 = (UIPartsLeftTabListCellBase.ViewData x) => x == viewData);
							}
							UIPartsLeftTabListCellBase.ViewData viewData3 = subTabListViewData.FirstOrDefault(func);
							if (viewData3 != null)
							{
								return viewData3;
							}
						}
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
			}
			return cellDataList.FirstOrDefault((UIPartsLeftTabListCellBase.ViewData x) => x == viewData);
		}

		public void Refresh(bool resetContentPosition = false)
		{
			scroller.Refresh(resetContentPosition);
		}

		protected abstract bool AllowsPublishSelectEvent(UIPartsLeftTabListCellBase.ViewData beforeSelectedData, UIPartsLeftTabListCellBase.ViewData viewData);
	}
}
