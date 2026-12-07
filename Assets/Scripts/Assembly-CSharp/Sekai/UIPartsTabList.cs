using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsTabList : global::UnityEngine.MonoBehaviour
	{
		public const float BASIC_TAB_CELL_HEIGHT = 112f;

		private const string BACKGROUND_COVER_PREFAB_PATH = "UI/UIParts/UIPartsFillCover";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView listView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject backPanel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject subTabListRootObject;

		[global::UnityEngine.SerializeField]
		private UIPartsSubTabList subTabList;

		private UIPartsFillCover subTabListBackFilter;

		private global::Sekai.UI.CustomButton subTabListBackFilterButton;

		private global::System.Collections.Generic.Dictionary<int, int> selectedSubTabListIdDictionary = new global::System.Collections.Generic.Dictionary<int, int>();

		private int prevTabId;

		private bool hasUseSubTabList;

		private UIPartsTabListCellBase.ViewData[] cellDataList;

		private UIPartsTabListCellBase.ViewData selectCellData;

		private UIPartsTabListCellBase selectCell;

		private global::UnityEngine.RectOffset defaultPadding;

		public global::System.Action<global::Sekai.UIPartsTabListCellBase.ViewData> OnSelectCell;

		public global::System.Action<global::Sekai.UIPartsTabListCellBase, int> OnSetupCell;

		public global::Sekai.UI.ListView ListView
		{
			get
			{
				return listView;
			}
			set
			{
				listView = value;
			}
		}

		public bool VisibleBackPanel
		{
			get
			{
				if (backPanel == null)
				{
					return false;
				}
				return backPanel.gameObject.activeSelf;
			}
			set
			{
				if (!(backPanel == null))
				{
					backPanel.gameObject.SetActive(value);
				}
			}
		}

		private void Awake()
		{
			defaultPadding = new global::UnityEngine.RectOffset();
			global::UnityEngine.RectOffset padding = listView.Padding;
			defaultPadding.top = padding.top;
			global::UnityEngine.RectOffset padding2 = listView.Padding;
			defaultPadding.left = padding2.left;
			global::UnityEngine.RectOffset padding3 = listView.Padding;
			defaultPadding.right = padding3.right;
			global::UnityEngine.RectOffset padding4 = listView.Padding;
			defaultPadding.bottom = padding4.bottom;
		}

		public void DefaultPadding()
		{
			global::Sekai.UI.ListView listView = this.listView;
			global::UnityEngine.RectOffset rectOffset = defaultPadding;
			listView.Padding.top = rectOffset.top;
			global::Sekai.UI.ListView listView2 = this.listView;
			global::UnityEngine.RectOffset rectOffset2 = defaultPadding;
			listView2.Padding.left = rectOffset2.left;
			global::Sekai.UI.ListView listView3 = this.listView;
			global::UnityEngine.RectOffset rectOffset3 = defaultPadding;
			listView3.Padding.right = rectOffset3.right;
			global::Sekai.UI.ListView listView4 = this.listView;
			global::UnityEngine.RectOffset rectOffset4 = defaultPadding;
			listView4.Padding.bottom = rectOffset4.bottom;
		}

		public void SetupMiddleAlign(int cellCount)
		{
			global::UnityEngine.RectOffset padding = listView.Padding;
			float y = ScreenManager.Instance.ContentSize.y;
			int top;
			if ((y + (float)cellCount * -112f) * 0.5f == float.PositiveInfinity)
			{
				top = int.MinValue;
			}
			else
			{
				float num = (y + (float)cellCount * -112f) * 0.5f;
				top = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			padding.top = top;
		}

		public void Initialize(UIPartsTabListCellBase.ViewData[] datas, UIPartsTabListCellBase.ViewData selectData)
		{
			selectCell = null;
			selectedSubTabListIdDictionary.Clear();
			prevTabId = selectData?.Id ?? 0;
			cellDataList = datas;
			selectCellData = GetSelectTabViewData(selectData);
			listView.OnInstantiate = null;
			listView.OnCreateCell = OnCreateCell;
			bool flag = datas.Any((UIPartsTabListCellBase.ViewData data) => !data.SubTabListViewData.IsNullOrEmpty());
			UIPartsTabListCellBase.ViewData[] array = cellDataList;
			hasUseSubTabList = flag;
			listView.CreateViewItem(array.Length);
			InitSubTab();
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			UIPartsTabListCellBase uIPartsTabListCellBase = (UIPartsTabListCellBase)item;
			uIPartsTabListCellBase.Setup(cellDataList[uIPartsTabListCellBase.CurrentIndex], OnSelect);
			OnUpdateSelectedDisplay(uIPartsTabListCellBase, listIndex);
			global::CP.SystemUtility.SafeCallback(OnSetupCell, uIPartsTabListCellBase, listIndex);
		}

		public void OnExcuteAllCell(global::System.Action<global::Sekai.UI.ListViewItem, int> onExcuteAllCell)
		{
			listView.OnExcuteAllCell(onExcuteAllCell);
		}

		public void OnSelect(UIPartsTabListCellBase.ViewData data)
		{
			if (selectCellData == data)
			{
				return;
			}
			selectCellData = GetSelectTabViewData(data);
			listView.OnExcuteAllCell(OnUpdateSelectedDisplay);
			bool flag = hasUseSubTabList;
			UIPartsTabListCellBase.ViewData viewData = selectCellData;
			if (flag)
			{
				if (prevTabId != viewData.Id)
				{
					global::CP.SystemUtility.SafeCallback(OnSelectCell, viewData);
				}
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(OnSelectCell, viewData);
			}
			OnTapSubTabList(data);
			prevTabId = selectCellData.Id;
		}

		private void OnTapSubTabList(UIPartsTabListCellBase.ViewData data)
		{
			if (!hasUseSubTabList || subTabListRootObject == null)
			{
				return;
			}
			if (subTabListRootObject.activeSelf)
			{
				UIPartsTabListCellBase.ViewData viewData = selectCellData;
				if (prevTabId == viewData.Id)
				{
					HideSubTabList();
					SetSubTabListArrowRotationAll();
					return;
				}
			}
			if (data.SubTabListViewData.IsNullOrEmpty())
			{
				HideSubTabList();
				SetSubTabListArrowRotationAll();
				return;
			}
			subTabList.OnSelectCell = (UIPartsTabListCellBase.ViewData subTabListData) =>
			{
				UIPartsTabList uIPartsTabList = this;
				UIPartsTabListCellBase.ViewData viewData3 = data;
				bool flag2 = uIPartsTabList.selectedSubTabListIdDictionary.ContainsKey(viewData3.Id);
				UIPartsTabList uIPartsTabList2 = this;
				UIPartsTabListCellBase.ViewData viewData4 = data;
				global::System.Collections.Generic.Dictionary<int, int> dictionary = uIPartsTabList2.selectedSubTabListIdDictionary;
				int id = viewData4.Id;
				if (flag2)
				{
					dictionary[id] = subTabListData.Id;
				}
				else
				{
					dictionary.Add(id, viewData4.SubTabListViewData[0].Id);
				}
				selectCellData = subTabListData;
				subTabList.UpdateAllTabCell();
				OnSelectCell(subTabListData);
				HideSubTabList();
				SetSubTabListArrowRotationAll();
			};
			subTabList.OnSetupCell = OnSetupCell;
			UIPartsTabListCellBase.ViewData viewData2 = data;
			subTabList.Initialize(viewData2.SubTabListViewData.ToArray(), selectCellData);
			bool flag = subTabList.ListView.EnableScroll();
			UIPartsSubTabList uIPartsSubTabList = subTabList;
			UIPartsSubTabList uIPartsSubTabList2;
			if (flag)
			{
				uIPartsSubTabList.DefaultPadding();
				int firstIndex = data.SubTabListViewData.ToList().FindIndex((UIPartsTabListCellBase.ViewData t) =>
				{
					if (t.SubTabListViewData.IsNullOrEmpty())
					{
						UIPartsTabListCellBase.ViewData viewData3 = selectCellData;
						return t.Id == viewData3.Id;
					}
					return t.SubTabListViewData.Any((UIPartsTabListCellBase.ViewData ct) =>
					{
						UIPartsTabListCellBase.ViewData viewData4 = selectCellData;
						return ct.Id == viewData4.Id;
					});
				});
				global::Sekai.UI.ListView listView = subTabList.ListView;
				listView.SnapTargetPosOffset = 0 - listView.Padding.top;
				global::Sekai.UI.ListView listView2 = subTabList.ListView;
				global::UnityEngine.Vector2 contentPosition = listView2.GetContentPosition(firstIndex, listView2.SnapTargetPosOffset);
				subTabList.ListView.SetContentPosition(contentPosition, snapSkip: true);
				uIPartsSubTabList2 = subTabList;
				uIPartsSubTabList2.ListView.ScrollRect.movementType = global::UnityEngine.UI.ScrollRect.MovementType.Elastic;
			}
			else
			{
				uIPartsSubTabList.SetupMiddleAlign(data.SubTabListViewData.Length);
				uIPartsSubTabList2 = subTabList;
				uIPartsSubTabList2.ListView.ScrollRect.movementType = global::UnityEngine.UI.ScrollRect.MovementType.Clamped;
			}
			uIPartsSubTabList2.Initialize(data.SubTabListViewData.ToArray(), selectCellData);
			subTabList.ListView.ScrollRect.enabled = true;
			this.listView.OnExcuteAllCell(OnUpdateSelectedDisplay);
			ShowSubTabList();
		}

		private void OnUpdateSelectedDisplay(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			UIPartsTabListCellBase uIPartsTabListCellBase = (UIPartsTabListCellBase)item;
			if (GetSelectTabViewData(cellDataList[uIPartsTabListCellBase.CurrentIndex]) != selectCellData)
			{
				uIPartsTabListCellBase.ChangeNotSelectedDisplay();
				return;
			}
			selectCell = uIPartsTabListCellBase;
			uIPartsTabListCellBase.ChangeSelectDisplay();
		}

		private void HideSubTabList()
		{
			if (subTabListRootObject == null)
			{
				return;
			}
			global::UnityEngine.Transform transform = subTabListRootObject.transform;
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
			global::UnityEngine.RectTransform rectTransform3 = rectTransform;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform3.anchoredPosition;
			rectTransform3.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = 266f,
				y = anchoredPosition.y
			};
			global::UnityEngine.Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
			global::DG.Tweening.DOTween.To(() => rectTransform.anchoredPosition, (global::UnityEngine.Vector2 pos) =>
			{
				rectTransform.anchoredPosition = pos;
			}, new global::UnityEngine.Vector2
			{
				y = anchoredPosition2.y
			}, 0.1f).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(() =>
			{
				subTabListRootObject.SetActive(value: false);
				if (subTabListBackFilter != null)
				{
					subTabListBackFilter.gameObject.SetActive(value: false);
				}
			});
		}

		private void ShowSubTabList()
		{
			if (!(subTabListRootObject == null))
			{
				global::UnityEngine.Transform transform = subTabListRootObject.transform;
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
				SetSubTabListArrowRotationAll();
				subTabListRootObject.SetActive(value: true);
				if (subTabListBackFilter != null)
				{
					subTabListBackFilter.gameObject.SetActive(value: true);
				}
				global::UnityEngine.RectTransform rectTransform3 = rectTransform;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform3.anchoredPosition;
				rectTransform3.anchoredPosition = new global::UnityEngine.Vector2
				{
					y = anchoredPosition.y
				};
				global::UnityEngine.Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
				global::DG.Tweening.DOTween.To(() => rectTransform.anchoredPosition, (global::UnityEngine.Vector2 pos) =>
				{
					rectTransform.anchoredPosition = pos;
				}, new global::UnityEngine.Vector2
				{
					x = 266f,
					y = anchoredPosition2.y
				}, 0.1f).SetEase(global::DG.Tweening.Ease.Linear);
			}
		}

		private UIPartsTabListCellBase.ViewData GetSelectTabViewData(UIPartsTabListCellBase.ViewData data)
		{
			UIPartsTabListCellBase.ViewData viewData = data;
			if (viewData == null)
			{
				viewData = null;
			}
			else
			{
				if (!hasUseSubTabList)
				{
					return viewData;
				}
				if (viewData.SubTabListViewData.IsNullOrEmpty())
				{
					cellDataList.ForEach((UIPartsTabListCellBase.ViewData cellData, int i) =>
					{
						if (!cellData.SubTabListViewData.IsNullOrEmpty())
						{
							cellData.SubTabListViewData.ForEach((UIPartsTabListCellBase.ViewData subData, int num) =>
							{
								UIPartsTabListCellBase.ViewData viewData5 = data;
								if (subData.Id == viewData5.Id)
								{
									UIPartsTabList uIPartsTabList = this;
									UIPartsTabListCellBase.ViewData viewData6 = cellData;
									bool flag = uIPartsTabList.selectedSubTabListIdDictionary.ContainsKey(viewData6.Id);
									UIPartsTabList uIPartsTabList2 = this;
									UIPartsTabListCellBase.ViewData viewData7 = cellData;
									UIPartsTabListCellBase.ViewData viewData8 = data;
									global::System.Collections.Generic.Dictionary<int, int> dictionary = uIPartsTabList2.selectedSubTabListIdDictionary;
									int id = viewData7.Id;
									int id2 = viewData8.Id;
									if (flag)
									{
										dictionary[id] = id2;
									}
									else
									{
										dictionary.Add(id, id2);
									}
								}
							});
						}
					});
				}
				else
				{
					UIPartsTabListCellBase.ViewData viewData2 = data;
					if (selectedSubTabListIdDictionary.ContainsKey(viewData2.Id))
					{
						return data.SubTabListViewData.FirstOrDefault((UIPartsTabListCellBase.ViewData subData) =>
						{
							UIPartsTabList uIPartsTabList = this;
							UIPartsTabListCellBase.ViewData viewData5 = data;
							global::System.Collections.Generic.Dictionary<int, int> dictionary = uIPartsTabList.selectedSubTabListIdDictionary;
							int id = viewData5.Id;
							return subData.Id == dictionary[id];
						});
					}
					UIPartsTabListCellBase.ViewData viewData3 = data;
					UIPartsTabListCellBase.ViewData viewData4 = viewData3.SubTabListViewData[0];
					selectedSubTabListIdDictionary.Add(viewData3.Id, viewData4.Id);
					viewData = data.SubTabListViewData[0];
				}
			}
			return viewData;
		}

		public void CreateBackFilter(global::UnityEngine.Transform targetTransform)
		{
			if (subTabListBackFilter == null)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsFillCover");
				if (!(gameObject != null))
				{
					subTabListBackFilter.gameObject.SetActive(value: false);
					return;
				}
				subTabListBackFilter = global::CP.GameObjectUtility.Instantiate<UIPartsFillCover>(gameObject, targetTransform);
				global::Sekai.UI.CustomButton customButton = subTabListBackFilter.gameObject.AddComponent<global::Sekai.UI.CustomButton>();
				customButton.SE = global::Sekai.UI.SeType.Decide;
				subTabListBackFilterButton = customButton;
				if (!(subTabListBackFilterButton != null))
				{
					subTabListBackFilter.gameObject.SetActive(value: false);
					return;
				}
				subTabListBackFilterButton.onClick.RemoveAllListeners();
				subTabListBackFilterButton.onClick.AddListener(() =>
				{
					HideSubTabList();
					SetSubTabListArrowRotationAll();
				});
			}
			subTabListBackFilter.gameObject.SetActive(value: false);
		}

		private void SetSubTabListArrowRotation(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			if (item is not null)
			{
				bool flag = item is UIPartsTabListCellBase;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				UIPartsTabListCellBase uIPartsTabListCellBase = item as UIPartsTabListCellBase;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			UIPartsTabListCellBase uIPartsTabListCellBase2 = item as UIPartsTabListCellBase;
			if (selectCell != uIPartsTabListCellBase2)
			{
				uIPartsTabListCellBase2.SetSubTabListArrowRotation(reverse: false);
			}
		}

		private void SetSubTabListArrowRotationAll()
		{
			listView.OnExcuteAllCell(SetSubTabListArrowRotation);
			if (selectCell != null)
			{
				selectCell.ReverseSubTabListArrowRotation();
			}
		}

		private void InitSubTab()
		{
			if (subTabListRootObject != null)
			{
				global::UnityEngine.Transform transform = subTabListRootObject.transform;
				global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
				((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
				{
					y = anchoredPosition.y
				};
				subTabListRootObject.SetActive(value: false);
				if (subTabListBackFilter != null)
				{
					subTabListBackFilter.gameObject.SetActive(value: false);
				}
			}
			listView.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int listIndex) =>
			{
				((UIPartsTabListCellBase)item).SetSubTabListArrowRotation(reverse: false);
			});
		}
	}
}
