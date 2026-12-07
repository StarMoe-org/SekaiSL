using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsLeftTabListController : global::UnityEngine.MonoBehaviour
	{
		private enum SubTabStatus
		{
			Close,
			Closing,
			Opening,
			Open
		}

		private const float DELAY_TIME = 0.15f;

		[global::UnityEngine.SerializeField]
		private UIPartsLeftTabList tabList;

		[global::UnityEngine.SerializeField]
		private UIPartsLeftTabSubList subTabList;

		[global::UnityEngine.SerializeField]
		private float subTabListOffset;

		[global::UnityEngine.SerializeField]
		private CustomButton subTabListCloseArea;

		[global::UnityEngine.SerializeField]
		private bool enableTapWhenCloseSubTab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TouchController _touchController;

		public global::System.Action OnSelectedCell;

		private UIPartsLeftTabListCellBase.ViewData[] cellDataList;

		private UIPartsLeftTabListCellBase.ViewData selectCellData;

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> selectedSubTabDataDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData>();

		private global::DG.Tweening.Tweener subTabTweener;

		private SubTabStatus subTabStatus;

		private global::System.Threading.CancellationTokenSource cts;

		public global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> OnSelectCell { get; set; }

		public float OpenDelay { get; set; }

		public void Initialize(UIPartsLeftTabListCellBase.ViewData[] datas, UIPartsLeftTabListCellBase.ViewData selectData, bool showSubTabList = true)
		{
			cellDataList = datas;
			selectCellData = selectData;
			subTabStatus = SubTabStatus.Close;
			InitSubTab();
			tabList.OnSelectCell = (UIPartsLeftTabListCellBase.ViewData data) =>
			{
				OnSelect(data);
			};
			tabList.OnSelectedCell = OnSelectedCell;
			UIPartsLeftTabListCellBase.ViewData viewData = selectCellData;
			tabList.Initialize(datas, GetMainCellViewData(viewData));
			OnSelect(selectCellData, showSubTabList);
			if (_touchController != null)
			{
				_touchController.SetHitTarget(gameObject, isCheckChild: true);
				_touchController.OnHit = OnTap;
			}
		}

		public void RefreshAllItem()
		{
			tabList.Refresh();
			subTabList.Refresh();
		}

		public void RefreshViewDataList()
		{
			InitSubTab();
		}

		private UIPartsLeftTabListCellBase.ViewData GetMainCellViewData(UIPartsLeftTabListCellBase.ViewData viewData)
		{
			UIPartsLeftTabListCellBase.ViewData viewData2 = viewData;
			if (viewData2.IsSub)
			{
				return cellDataList.FirstOrDefault((UIPartsLeftTabListCellBase.ViewData x) => x.ContainsSubData(viewData));
			}
			return viewData2;
		}

		private void InitSubTab()
		{
			selectedSubTabDataDictionary.Clear();
			if (!(subTabList == null))
			{
				global::UnityEngine.Transform transform = subTabList.transform;
				global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
				((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
				{
					y = anchoredPosition.y
				};
				CustomButton customButton = subTabListCloseArea;
				bool flag = enableTapWhenCloseSubTab;
				global::UnityEngine.GameObject gameObject = customButton.gameObject;
				if (flag)
				{
					gameObject.SetActive(value: false);
				}
				else
				{
					gameObject.SetActive(value: true);
					subTabListCloseArea.RemoveAllAndAddListener(HideSubTabList);
				}
				SetActiveSubTabList(isActive: false);
			}
		}

		private void OnSelect(UIPartsLeftTabListCellBase.ViewData data, bool showSubTabList = true)
		{
			if (subTabStatus != SubTabStatus.Close)
			{
				HideSubTabList();
				if (data.ContainsSubData(selectCellData))
				{
					selectCellData = GetSelectedTabViewData(data);
					OnSelectCell?.Invoke(selectCellData);
					return;
				}
			}
			selectCellData = GetSelectedTabViewData(data);
			OnSelectCell?.Invoke(selectCellData);
			if (!data.IsSub)
			{
				if (data.HasSubData)
				{
					SetupSubTabList(data, showSubTabList);
				}
			}
			else
			{
				SetupSubTabList(data, showSubTabList);
			}
		}

		private UIPartsLeftTabListCellBase.ViewData GetSelectedTabViewData(UIPartsLeftTabListCellBase.ViewData data)
		{
			if (data != null)
			{
				if (data.IsSub)
				{
					return data;
				}
				if (!data.HasSubData)
				{
					return data;
				}
				if (data.IsSub)
				{
					return data;
				}
				if (!selectedSubTabDataDictionary.ContainsKey(data))
				{
					selectedSubTabDataDictionary.Add(data, data.SubTabListViewData.First());
				}
				return selectedSubTabDataDictionary[data];
			}
			return data;
		}

		private void SetupSubTabList(UIPartsLeftTabListCellBase.ViewData data, bool showSubTabList = true)
		{
			UIPartsLeftTabListCellBase.ViewData viewData = data;
			if (!viewData.IsSub)
			{
				if (!viewData.HasSubData)
				{
					return;
				}
				viewData = data;
			}
			UIPartsLeftTabListCellBase.ViewData parentData = viewData;
			if (data.IsSub)
			{
				parentData = cellDataList.Where((UIPartsLeftTabListCellBase.ViewData x) => x.HasSubData).FirstOrDefault((UIPartsLeftTabListCellBase.ViewData x) => x.SubTabListViewData.Any((UIPartsLeftTabListCellBase.ViewData y) => y == data));
			}
			SetActiveSubTabList(isActive: true);
			subTabList.OnSelectCell = (UIPartsLeftTabListCellBase.ViewData subData) =>
			{
				OnSelectSub(parentData, subData);
			};
			UIPartsLeftTabListCellBase.ViewData[] subTabListViewData = parentData.SubTabListViewData;
			subTabList.Initialize(subTabListViewData.ToArray(), selectCellData);
			tabList.Refresh();
			if (showSubTabList)
			{
				ShowSubTabList();
				return;
			}
			OnSelectSub(parentData, selectCellData);
			SetActiveSubTabList(isActive: false);
		}

		private void OnSelectSub(UIPartsLeftTabListCellBase.ViewData data, UIPartsLeftTabListCellBase.ViewData subData)
		{
			bool flag = selectedSubTabDataDictionary.ContainsKey(data);
			global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> dictionary = selectedSubTabDataDictionary;
			if (flag)
			{
				dictionary[data] = subData;
			}
			else
			{
				dictionary.Add(data, subData);
			}
			selectCellData = subData;
			subTabList.Refresh();
			OnSelectCell?.Invoke(subData);
			HideSubTabList();
		}

		public void SelectSub(UIPartsLeftTabListCellBase.ViewData data, UIPartsLeftTabListCellBase.ViewData subData)
		{
			OnSelectSub(data, subData);
		}

		public void HideSubTabList()
		{
			if (!(subTabList == null) && (uint)subTabStatus >= 2u)
			{
				cts?.Cancel();
				UIPartsLeftTabList uIPartsLeftTabList = tabList;
				subTabStatus = SubTabStatus.Closing;
				uIPartsLeftTabList.SetDisplayingSubTab(isDisplaying: false);
				tabList.Refresh();
				global::UnityEngine.Transform transform = subTabList.transform;
				global::UnityEngine.RectTransform rectTransform;
				if (transform is not null)
				{
					rectTransform = transform as global::UnityEngine.RectTransform;
					global::UnityEngine.RectTransform rectTransform2 = transform as global::UnityEngine.RectTransform;
				}
				else
				{
					rectTransform = null;
				}
				UIPartsLeftTabList uIPartsLeftTabList2 = tabList;
				global::UnityEngine.RectTransform rectTransform3 = rectTransform;
				float backPanelSize = uIPartsLeftTabList2.BackPanelSize;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				rectTransform3.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = backPanelSize,
					y = anchoredPosition.y
				};
				float backPanelSize2 = tabList.BackPanelSize;
				global::UnityEngine.Rect rect = rectTransform.rect;
				global::UnityEngine.Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
				subTabTweener?.Kill();
				subTabTweener = global::DG.Tweening.DOTween.To(() => rectTransform.anchoredPosition, (global::UnityEngine.Vector2 pos) =>
				{
					rectTransform.anchoredPosition = pos;
				}, new global::UnityEngine.Vector2
				{
					x = backPanelSize2 - rect.width,
					y = anchoredPosition2.y
				}, 0.1f).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(() =>
				{
					SetActiveSubTabList(isActive: false);
					subTabStatus = SubTabStatus.Close;
				});
			}
		}

		private void ShowSubTabList()
		{
			if (!(subTabList == null))
			{
				bool flag = enableTapWhenCloseSubTab;
				subTabStatus = SubTabStatus.Opening;
				if (flag)
				{
					cts = new global::System.Threading.CancellationTokenSource();
					CheckTapAsync(cts.Token).Forget();
				}
				global::UnityEngine.Transform transform = subTabList.transform;
				global::UnityEngine.RectTransform rectTransform;
				if (transform is not null)
				{
					rectTransform = transform as global::UnityEngine.RectTransform;
					global::UnityEngine.RectTransform rectTransform2 = transform as global::UnityEngine.RectTransform;
				}
				else
				{
					rectTransform = null;
				}
				UIPartsLeftTabList uIPartsLeftTabList = tabList;
				global::UnityEngine.RectTransform rectTransform3 = rectTransform;
				float backPanelSize = uIPartsLeftTabList.BackPanelSize;
				global::UnityEngine.Rect rect = rectTransform.rect;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				rectTransform3.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = backPanelSize - rect.width,
					y = anchoredPosition.y
				};
				float backPanelSize2 = tabList.BackPanelSize;
				global::UnityEngine.RectTransform rectTransform4 = rectTransform;
				float num = subTabListOffset;
				global::UnityEngine.Vector2 anchoredPosition2 = rectTransform4.anchoredPosition;
				subTabTweener?.Kill();
				subTabTweener = global::DG.Tweening.DOTween.To(() => rectTransform.anchoredPosition, (global::UnityEngine.Vector2 pos) =>
				{
					rectTransform.anchoredPosition = pos;
				}, new global::UnityEngine.Vector2
				{
					x = backPanelSize2 + num,
					y = anchoredPosition2.y
				}, 0.1f).SetEase(global::DG.Tweening.Ease.Linear).SetDelay(OpenDelay)
					.OnStart(() =>
					{
						SetActiveSubTabList(isActive: true);
						tabList.SetDisplayingSubTab(isDisplaying: true);
						tabList.Refresh();
					})
					.OnComplete(() =>
					{
						subTabStatus = SubTabStatus.Open;
					});
				OpenDelay = 0f;
			}
		}

		public void SetDisplayingSubTab(bool isActive)
		{
			SetActiveSubTabList(isActive);
		}

		private void SetActiveSubTabList(bool isActive)
		{
			subTabListCloseArea.SetActive(isActive && !enableTapWhenCloseSubTab);
			subTabList.gameObject.SetActive(isActive);
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid CheckTapAsync(global::System.Threading.CancellationToken token)
		{
			while (!token.IsCancellationRequested)
			{
				if (enableTapWhenCloseSubTab && (uint)subTabStatus >> 1 << 1 == 2 && global::UnityEngine.Input.GetMouseButtonDown(0))
				{
					global::UnityEngine.Vector2 pos = global::UnityEngine.Input.GetTouch(0).position;
					while (!global::UnityEngine.Input.GetMouseButtonUp(0))
					{
						await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
						if (token.IsCancellationRequested)
						{
							return;
						}
					}
					global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
					float x = pos.x;
					float y = pos.y;
					global::UnityEngine.Ray ray = main.ScreenPointToRay(new global::UnityEngine.Vector3
					{
						x = x,
						y = y
					});
					global::UnityEngine.RaycastHit2D raycastHit2D = global::UnityEngine.Physics2D.Raycast(new global::UnityEngine.Vector2
					{
						x = ray.origin.x,
						y = ray.origin.y
					}, new global::UnityEngine.Vector2
					{
						x = ray.direction.x,
						y = ray.direction.y
					});
					if (raycastHit2D.collider != null)
					{
						if (raycastHit2D.collider.gameObject.GetInstanceID() != subTabList.gameObject.GetInstanceID())
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CANCEL");
							HideSubTabList();
						}
					}
					else
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CANCEL");
						HideSubTabList();
					}
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			}
		}

		private void OnDisable()
		{
			cts?.Cancel();
		}

		public void SetExpansionOpenDelay()
		{
			OpenDelay = 0.15f;
		}

		private void OnTap(bool isHit)
		{
			if (!isHit)
			{
				HideSubTabList();
			}
		}
	}
}
