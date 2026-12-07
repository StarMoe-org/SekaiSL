using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UnitLogoTabSubWindowDialog : SubWindowDialog
	{
		public class TabCellData
		{
			public UnitType UnitType { get; }

			public global::Sekai.UI.UIPartsLeftTabListUnitLogoCell.LogoViewData LogoViewData { get; }

			public TabCellData(UnitType unitType, string text)
			{
				UnitType = unitType;
				LogoViewData = new global::Sekai.UI.UIPartsLeftTabListUnitLogoCell.LogoViewData(unitType, text);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsLeftTabList tabList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton showingSwitchButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject showArrowObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject hideArrowObject;

		[global::UnityEngine.SerializeField]
		private UIPartsLogoThumbnail selectedLogoThumbnail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform storyListRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup unitTabCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _otherUnitText;

		private TabCellData[] tabCellDataList;

		private global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData[] logoViewData;

		private global::System.Action<global::Sekai.UnitLogoTabSubWindowDialog.TabCellData> onSelectTabAction;

		private global::UnityEngine.RectTransform storyList;

		private global::UnityEngine.Transform originalStoryListParent;

		public bool IsDisplayed => isDisplayed;

		public override void Open()
		{
			OpenPreprocess();
			currentState = DialogState.Show;
			HideImmediately();
		}

		public void Setup(global::System.Action<global::Sekai.UnitLogoTabSubWindowDialog.TabCellData> onSelectTab, TabCellData[] tabCellData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData[] logoData, TabCellData currentTabData, global::UnityEngine.RectTransform storyListRectTransform)
		{
			base.Initialize(string.Empty, null, allowCloseExternal: false);
			SetStoryList(storyListRectTransform);
			showingSwitchButton.RemoveAllAndAddListener(SwitchDisplayed);
			tabCellDataList = tabCellData;
			logoViewData = logoData;
			tabList.OnSelectCell = (global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data) =>
			{
				OnTabSelected(tabCellDataList.FirstOrDefault((TabCellData x) => x.LogoViewData == data));
			};
			tabList.Initialize(logoViewData, currentTabData.LogoViewData);
			onSelectTabAction = onSelectTab;
			OnTabSelected(currentTabData);
			SetArrowObject(!isDisplayed);
			SetUnitTabCanvasGroup(isDisplayed, 0f);
		}

		private void SwitchDisplayed()
		{
			if (isDisplayed)
			{
				Hide();
			}
			else
			{
				Show();
			}
		}

		public override void Show()
		{
			SetArrowObject(shows: false);
			SetUnitTabCanvasGroup(shows: true);
			base.Show();
		}

		public override void Hide()
		{
			SetArrowObject(shows: true);
			SetUnitTabCanvasGroup(shows: false);
			base.Hide();
		}

		private void SetArrowObject(bool shows)
		{
			showArrowObject.SetActive(shows);
			hideArrowObject.SetActive(!shows);
		}

		private void SetUnitTabCanvasGroup(bool shows, float duration = 0.2f)
		{
			unitTabCanvasGroup.interactable = shows;
			unitTabCanvasGroup.DOFade((!shows) ? 0f : 1f, duration);
		}

		protected override void SetCanvasGroup(bool isActive)
		{
		}

		private void SetStoryList(global::UnityEngine.RectTransform storyListRectTransform)
		{
			storyList = storyListRectTransform;
			originalStoryListParent = storyList.parent;
			storyList.SetParent(storyListRoot);
			storyList.anchoredPosition = global::UnityEngine.Vector2.zero;
		}

		private void ReleaseStoryList()
		{
			storyList.SetParent(originalStoryListParent);
			storyList.anchoredPosition = global::UnityEngine.Vector2.zero;
		}

		public void SetUnreadBadge(global::System.Collections.Generic.List<global::Sekai.MasterEvent> masterEvents)
		{
			TabCellData[] array = tabCellDataList;
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num3].LogoViewData.IsShowBadge = false;
					if (num == num2 + 1)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			if (masterEvents.IsNullOrEmpty())
			{
				return;
			}
			
			TabCellData[] array2 = tabCellDataList;
			bool flag3;
			if (array2.Length >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				bool flag = false;
				while (true)
				{
					TabCellData tabCellData = array2[(nint)num4];
					UnitType unitType = tabCellData.UnitType;
					global::System.Collections.Generic.List<int> list;
					if (unitType != UnitType.any)
					{
						if (unitType == UnitType.none)
						{
							list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryIdsByUnitRelation(tabCellData.UnitType, EventStoryUnitRelation.sub);
							goto IL_0241;
						}
					}
					else
					{
						unitType = UnitType.none;
					}
					list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryIdsByUnit(unitType);
					IL_0241:
					global::System.Collections.Generic.List<global::Sekai.MasterEvent>.Enumerator enumerator = masterEvents.GetEnumerator();
					bool flag2 = flag;
					try
					{
						while (true)
						{
							flag3 = flag2;
							if (!enumerator.MoveNext())
							{
								break;
							}
							MasterEvent current = enumerator.Current;
							flag3 = flag2;
							MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
							flag3 = flag2;
							flag3 = flag2;
							int id = current.id;
							flag3 = flag2;
							MasterEventStory masterEventStory = instance.GetMasterEventStory(id);
							flag3 = flag2;
							flag3 = flag;
							int id2 = masterEventStory.id;
							flag3 = flag2;
							if (!list.Contains(id2))
							{
								continue;
							}
							
							flag3 = flag2;
							
							long num6 = 0L;
							int num7 = 0;
							while (true)
							{
								flag3 = flag2;
								
								flag3 = flag2;
								flag3 = flag;
								
								flag3 = flag2;
								
								global::Sekai.UI.UIPartsLeftTabListUnitLogoCell.LogoViewData logoViewData = tabCellData.LogoViewData;
								flag3 = flag2;
								logoViewData.IsShowBadge = true;
								flag2 = true;
								break;
							}
						}
						flag3 = flag2;
					}
					finally
					{
						enumerator.Dispose();
					}
					if (num5 + 1 >= array2.Length)
					{
						break;
					}
					num4 = (uint)(num5 + 1);
					num5++;
					flag = flag3;
				}
			}
			else
			{
				flag3 = false;
			}
			tabCellDataList[0].LogoViewData.IsShowBadge = flag3;
			tabList.Refresh();
		}

		private void OnTabSelected(TabCellData viewData)
		{
			onSelectTabAction(viewData);
			global::Sekai.UI.CustomTextMesh otherUnitText = _otherUnitText;
			UnitType unitType = viewData.UnitType;
			global::UnityEngine.GameObject gameObject = otherUnitText.gameObject;
			if (unitType != UnitType.none)
			{
				gameObject.SetActive(value: false);
				selectedLogoThumbnail.gameObject.SetActive(value: true);
				UIPartsLogoThumbnail uIPartsLogoThumbnail = selectedLogoThumbnail;
				UnitType unitType2 = viewData.UnitType;
				uIPartsLogoThumbnail.Setup((unitType2 != UnitType.any) ? unitType2 : UnitType.none, LogoThumbnailSize.SmailOutline);
			}
			else
			{
				gameObject.SetActive(value: true);
				selectedLogoThumbnail.gameObject.SetActive(value: false);
			}
		}

		public int GetTabIdByUnitName(UnitType unitType)
		{
			return (int)(tabCellDataList.FirstOrDefault((TabCellData t) => t.UnitType == unitType)?.UnitType ?? ((UnitType)int.MaxValue));
		}

		public void ChangeControlEnable(bool isEnable)
		{
			TabCellData[] array = tabCellDataList;
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num3].LogoViewData.Interactive = isEnable;
					if (num == num2 + 1)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				tabList.Refresh();
			}
			else
			{
				tabList.Refresh();
			}
		}

		public override void Close()
		{
			ReleaseStoryList();
			HideImmediately();
			DestroyMyself();
		}
	}
}
