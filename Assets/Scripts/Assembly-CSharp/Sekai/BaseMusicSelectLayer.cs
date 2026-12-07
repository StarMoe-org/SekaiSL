using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public abstract class BaseMusicSelectLayer : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected UIPartsTabList tabList;

		protected CategoryTabType categoryTabType;

		

		protected UIPartsTabListUnitLogoCell.LogoViewData[] tabCellDataList;

		protected UIPartsTabListCellBase.ViewData selectTabCellData;

		protected OutGameBGMController bgmController;

		protected DefaultMusicType defaultMusicType;

		public virtual void Initialize()
		{
			OutGameController instance = OutGameController.Instance;
			global::System.Delegate obj = global::System.Delegate.Combine(instance.OnApplyOption, new global::System.Action(OnApplyOption));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnApplyOption = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnApplyOption = null;
			}
			bgmController = OutGameController.Instance.BGMController;
			ShowBackgroundJacket();
			InitializeTab();
			Setup();
		}

		private void ShowBackgroundJacket()
		{
			ScreenManager.Instance.AddScreen(MenuScreenType.MusicSelectBackground);
			
		}

		public void ExitStart()
		{
			OutGameController instance = OutGameController.Instance;
			global::System.Delegate obj = global::System.Delegate.Remove(instance.OnApplyOption, new global::System.Action(OnApplyOption));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnApplyOption = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnApplyOption = null;
			}
		}

		protected virtual void InitializeTab()
		{
			UIPartsTabListUnitLogoCell.LogoViewData[] array = tabCellDataList;
			if (array != null)
			{
				global::System.Array.Clear(array, 0, array.Length);
			}
			CreateTabDataList();
			InitializeLastSelectConfig();
			if (tabCellDataList.All((UIPartsTabListUnitLogoCell.LogoViewData tabData) => tabData.Id != (int)categoryTabType))
			{
				categoryTabType = CategoryTabType.ALL;
			}
			global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsTabListUnitLogoCell.LogoViewData> source = tabCellDataList.Where((UIPartsTabListUnitLogoCell.LogoViewData x) => x.Id == (int)categoryTabType);
			if (source.Any())
			{
				selectTabCellData = source.FirstOrDefault();
			}
			else
			{
				selectTabCellData = tabCellDataList[0];
				categoryTabType = CategoryTabType.ALL;
			}
			tabList.OnSelectCell = (UIPartsTabListCellBase.ViewData data) =>
			{
				OnSelectCellTabList(data);
			};
			tabList.Initialize(tabCellDataList, selectTabCellData);
			int firstIndex = global::System.Array.FindIndex(tabCellDataList, (UIPartsTabListUnitLogoCell.LogoViewData t) =>
			{
				UIPartsTabListCellBase.ViewData viewData = selectTabCellData;
				return t.Id == viewData.Id;
			});
			global::Sekai.UI.ListView listView = tabList.ListView;
			listView.SnapTargetPosOffset = 0 - listView.Padding.top;
			global::Sekai.UI.ListView listView2 = tabList.ListView;
			global::UnityEngine.Vector2 contentPosition = listView2.GetContentPosition(firstIndex, listView2.SnapTargetPosOffset);
			tabList.ListView.SetContentPosition(contentPosition, snapSkip: true);
		}

		protected abstract void CreateTabDataList();

		protected virtual void InitializeLastSelectConfig()
		{
			categoryTabType = new LastSelectedMusicConfig().SettingDataConfig.CategoryTabType;
		}

		protected virtual void Setup()
		{
			defaultMusicType = ApplicationLocalSettings.LoadFromStorage().DefaultMusicType;
		}

		private bool CheckChangedDefaultMusic()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			return defaultMusicType != applicationLocalSettings.DefaultMusicType;
		}

		protected virtual void OnSelectCellTabList(UIPartsTabListCellBase.ViewData data)
		{
			if (data != null)
			{
				if (!(data is UIPartsTabListUnitLogoCell.LogoViewData))
				{
					throw new global::System.InvalidCastException();
				}
				CategoryTabType categoryTabType = (selectTabCellData = data as UIPartsTabListUnitLogoCell.LogoViewData).Id.TryGetEnum<CategoryTabType>();
				if (categoryTabType != this.categoryTabType)
				{
					this.categoryTabType = categoryTabType;
					LastSelectedMusicConfig lastSelectedMusicConfig = new LastSelectedMusicConfig();
					lastSelectedMusicConfig.SettingDataConfig.CategoryTabType = this.categoryTabType;
					lastSelectedMusicConfig.Save();
				}
				return;
			}
			selectTabCellData = null;
			throw new global::System.NullReferenceException();
		}

		protected void OnJacketCallback(MusicItemData data)
		{
		}

		protected void OnBGMCallBack(MusicItemData data)
		{
			if (data != null)
			{
				string assetBundleName = data.VocalData.AssetBundleName;
				bgmController.LoadAndPlayAsync(AssetBundleNames.GetMusicShortName(assetBundleName), AssetBundleNames.GetMusicShortFileName(assetBundleName));
			}
		}

		private void OnApplyOption()
		{
			if (CheckChangedDefaultMusic())
			{
				Setup();
			}
		}
	}
}
