using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public abstract class BaseMusicSelectContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected MusicSelectListView listView;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomText nothing;

		protected global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> allMusicViewDataBases;

		protected global::System.Collections.Generic.List<global::Sekai.MusicItemData> settings;

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		public global::System.Action<global::Sekai.MusicItemData> OnJacket;

		public global::System.Action<global::Sekai.MusicItemData> OnBGM;

		public global::System.Action<global::Sekai.MusicItemData> OnChangeSelectCell;

		protected int initMusicId;

		protected global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> _allMusicViewDataBases
		{
			get
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> dictionary = allMusicViewDataBases;
				if (dictionary == null)
				{
					dictionary = (allMusicViewDataBases = CreateAllMusicViewDataBases());
				}
				return dictionary;
			}
		}

		public MusicItemData SelectItem { get; set; }

		public virtual void Setup(CategoryTabType tabType)
		{
			allMusicViewDataBases = CreateAllMusicViewDataBases();
			CreateItemDataList(tabType);
			SortMusicItemList();
			bool flag = settings.IsNullOrEmpty();
			listView.OnInstantiate = OnInstantiate;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			MusicSelectListView musicSelectListView = listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			musicSelectListView.OnCreateCell = action;
			listView.OnChangeCenterCell = OnChangeCenterCell;
			listView.OnListMovedCenterUnchanged = OnListMovedCenterUnchanged;
			listView.OnExecuteSnapEnd = OnExecuteSnapEnd;
			listView.gameObject.SetActive(!flag);
			listView.SetActiveDragCellGuideLine(!flag);
			nothing.gameObject.SetActive(flag);
			if (!flag)
			{
				SetCellData();
			}
		}

		public void ExitStart()
		{
			listView.StopSnap();
		}

		protected virtual void SortMusicItemList()
		{
		}

		protected virtual void CreateItemDataList(CategoryTabType tabType)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap();
		}

		public void UpdateView(CategoryTabType tabType)
		{
			CreateItemDataList(tabType);
			SortMusicItemList();
			UpdateHighlightedCellData(tabType);
			bool flag = settings.IsNullOrEmpty();
			listView.gameObject.SetActive(!flag);
			nothing.gameObject.SetActive(flag);
			if (settings.IsNullOrEmpty())
			{
				ClearContentView();
				return;
			}
			int firstIndex = ((SelectItem != null) ? settings.FindIndex((MusicItemData t) =>
			{
				MusicItemData musicItemData = SelectItem;
				return t.MusicId == musicItemData.MusicId;
			}) : 0);
			global::System.Collections.Generic.List<global::Sekai.MusicItemData> list = settings;
			listView.CreateViewItem(list.Count, isSnap: false, isFastMode: true);
			listView.SetContentFirstIndex(firstIndex);
			listView.SkipHighlightTweenListViewItem();
		}

		protected abstract void UpdateHighlightedCellData(CategoryTabType tabType);

		public virtual void ClearContentView()
		{
			listView.Clear();
			SelectItem = null;
			OnJacket?.Invoke(SelectItem);
		}

		protected void SetCellData()
		{
			InitializeSelectMusicId();
			int firstIndex = global::System.Math.Max(0, settings.FindIndex((MusicItemData t) => t.MusicId == initMusicId));
			global::System.Collections.Generic.List<global::Sekai.MusicItemData> list = settings;
			listView.CreateViewItem(list.Count, isSnap: false, isFastMode: true);
			listView.OnExcuteAllCell(OnLoadJacketAllCell);
			listView.SetContentFirstIndex(firstIndex);
			listView.SkipHighlightTweenListViewItem();
		}

		protected virtual void InitializeSelectMusicId()
		{
			initMusicId = new LastSelectedMusicConfig().SettingDataConfig.MusicId;
		}

		protected void UpdateBackgroundJacket(MusicItemData data)
		{
			OnJacket?.Invoke(data);
		}

		protected virtual void UpdateSelectedDataDisplay(MusicItemData data)
		{
			OnBGM?.Invoke(data);
		}

		protected void PlayBgm(MusicItemData data)
		{
			OnBGM?.Invoke(data);
		}

		protected virtual void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			((MusicSelectListCell)item).Initialize();
		}

		protected virtual void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
		}

		protected void OnChangeCenterCell(global::Sekai.UI.ListViewItem item)
		{
			MusicItemData musicItemData = settings[item.CurrentIndex];
			LastSelectedMusicConfig lastSelectedMusicConfig = new LastSelectedMusicConfig();
			MasterMusic musicData = musicItemData.MusicData;
			lastSelectedMusicConfig.SettingDataConfig.MusicId = musicData.id;
			lastSelectedMusicConfig.Save();
			OnJacket?.Invoke(musicItemData);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_MUSIC_SCROLL");
		}

		protected void OnListMovedCenterUnchanged()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_MUSIC_SCROLL");
		}

		protected void OnExecuteSnapEnd()
		{
			int index = global::CP.MathUtility.Wrap(listView.GetHighlightDataIndex(), 0, settings.Count);
			SelectItem = settings[index];
			OnJacket?.Invoke(SelectItem);
			UpdateSelectedDataDisplay(SelectItem);
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(SelectItem.MusicId);
			OnChangeSelectCell?.Invoke(SelectItem);
		}

		protected void OnLoadJacketAllCell(global::Sekai.UI.ListViewItem listViewItem, int listViewIndex)
		{
			if (listViewItem is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!(listViewItem is MusicSelectListCell))
			{
				throw new global::System.InvalidCastException();
			}
			MusicSelectListCell musicSelectListCell = listViewItem as MusicSelectListCell;
		}

		protected abstract global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> CreateAllMusicViewDataBases();
	}
}
