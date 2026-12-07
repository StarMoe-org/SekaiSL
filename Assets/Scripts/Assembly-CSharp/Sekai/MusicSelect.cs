using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicSelect : global::UnityEngine.MonoBehaviour
	{
		public enum CellViewMode
		{
			Live,
			MV,
			MyList,
			MyListEdit
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.MusicSelectGridView gridView;

		[global::UnityEngine.SerializeField]
		private MusicSelectListView listView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.MusicSelectChangeViewButton _changeViewButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject listViewBackGround;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject notFilterResultObject;

		private global::System.Collections.Generic.List<global::Sekai.MusicViewDataBase> musicDataList;

		private MusicPlayType playType;

		private LiveType liveType;

		private MusicDifficulty difficulty;

		private CellViewMode cellViewMode;

		private MusicListViewMode _musicSelectViewMode;

		public bool IsFilterCheckedCell;

		private bool isShuffle;

		private MusicViewDataBase selectedData;

		private bool isOpenTournament;

		private global::System.Collections.Generic.List<int> checkedMusicIds = new global::System.Collections.Generic.List<int>();

		public MusicListViewMode ListViewMode;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> _musicCustomScoreDataDic;

		public static string AnotherVocalShopTransitionDescription => WordingManager.Get("WARD_EXCHANGE_ANOTHER_VOCAL");

		public global::System.Collections.Generic.List<global::Sekai.MusicViewDataBase> MusicDataList => musicDataList;

		public MusicListViewMode MusicSelectViewMode => _musicSelectViewMode;

		private global::System.Action<global::Sekai.MusicViewDataBase> _onSelectMusic { get; set; }

		public global::System.Action<bool, global::Sekai.MusicViewDataBase> OnCheckMusic { get; set; }

		public global::System.Collections.Generic.List<int> CheckedMusicData => checkedMusicIds;

		public int SelectedMusicId => selectedData?.SelectedId ?? 0;

		public MusicViewDataBase SelectedMusicData => selectedData;

		public bool ExistsReleasedMusic => musicDataList.Any((MusicViewDataBase x) => x.IsReleased(difficulty));

		public void Initialize(MusicListViewMode musicListViewMode, global::System.Action<global::Sekai.MusicViewDataBase> onSelectMusic)
		{
			_onSelectMusic = onSelectMusic;
			_musicSelectViewMode = musicListViewMode;
		}

		public void SetMusicCustomScoreDataDic(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic)
		{
			_musicCustomScoreDataDic = musicCustomScoreDataDic;
			gridView.SetMusicCustomScoreDataDic(musicCustomScoreDataDic);
		}

		public void Setup(MusicViewDataBase[] musics, MusicDifficulty difficulty, MusicPlayType playType, LiveType liveType, MusicViewDataBase selectedMusic = null, CellViewMode cellViewMode = CellViewMode.Live, bool isOpenTournament = false)
		{
			this.liveType = liveType;
			this.difficulty = difficulty;
			this.playType = playType;
			selectedData = selectedMusic;
			this.cellViewMode = cellViewMode;
			this.isOpenTournament = isOpenTournament;
			CreateMusicList(musics);
			UpdateSelectedMusicData(selectedData);
			gridView.OnSelectCell = OnSelectCell;
			listView.OnInstantiate = ListViewOnInstantiate;
			listView.OnCreateCell = ListViewOnCreateCell;
			listView.OnChangeCenterCell = ListViewOnChangeCenterCell;
			listView.OnListMovedCenterUnchanged = ListMovedCenterUnchanged;
			listView.OnExecuteSnapEnd = ListViewOnExecuteSnapEnd;
			_changeViewButton.Setup(_musicSelectViewMode, OnClickChangeMusicList);
			SwitchListViewMode(_musicSelectViewMode);
			global::System.Collections.Generic.List<global::Sekai.MusicViewDataBase> list = musicDataList;
			notFilterResultObject.SetActive(list.Count == 0);
		}

		private void OnClickChangeMusicList(MusicListViewMode viewMode)
		{
			_musicSelectViewMode = viewMode;
			SwitchListViewMode(viewMode);
		}

		public void UpdateCellViewMode(CellViewMode cellViewMode)
		{
			this.cellViewMode = cellViewMode;
		}

		public void SwitchListViewMode(MusicListViewMode mode)
		{
			SetActiveListView(mode == MusicListViewMode.List);
			SetActiveGridView(mode == MusicListViewMode.Grid);
			switch (mode)
			{
			case MusicListViewMode.Grid:
				SetupGridView();
				break;
			case MusicListViewMode.List:
				SetupListView();
				break;
			}
			ListViewMode = mode;
		}

		public void SetActiveListView(bool active)
		{
			listView.gameObject.SetActive(active);
			listViewBackGround.SetActive(active);
		}

		public void SetActiveGridView(bool active)
		{
			gridView.gameObject.SetActive(active);
		}

		public void UpdateTournamentBadgeActive()
		{
			switch (_musicSelectViewMode)
			{
			case MusicListViewMode.List:
				listView.UpdateTournamentBadgeActive();
				break;
			case MusicListViewMode.Grid:
				gridView.UpdateTournamentBadgeActive();
				break;
			}
		}

		private void SetupGridView()
		{
			gridView.Setup(musicDataList, checkedMusicIds, difficulty, cellViewMode, OnCheckMusicCell, isOpenTournament, _musicCustomScoreDataDic);
		}

		public void UpdateCells()
		{
			listView.OnExcuteAllCell(UpdateCell);
		}

		private void UpdateCell(global::Sekai.UI.ListViewItem viewItem, int dataIndex)
		{
			MusicSelectListCell musicSelectListCell = (MusicSelectListCell)viewItem;
			musicSelectListCell.UpdateViewData(musicDataList[musicSelectListCell.CurrentIndex]);
		}

		private void SetupListView()
		{
			if (musicDataList.IsNullOrEmpty())
			{
				listView.gameObject.SetActive(value: false);
				selectedData = null;
				return;
			}
			listView.gameObject.SetActive(value: true);
			MusicViewDataBase musicViewDataBase = selectedData;
			
			if (musicViewDataBase != null)
			{
				
				
			}
			else
			{
				
			}
			
			global::System.Collections.Generic.List<global::Sekai.MusicViewDataBase> list = musicDataList;
			listView.CreateViewItem(list.Count, isSnap: false, isFastMode: true);
			
			listView.SkipHighlightTweenListViewItem();
		}

		protected virtual void ListViewOnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			((MusicSelectListCell)item).Initialize();
		}

		protected virtual void ListViewOnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			MusicSelectListCell musicSelectListCell = (MusicSelectListCell)item;
			MusicViewDataBase musicViewDataBase = musicDataList[musicSelectListCell.CurrentIndex];
			bool isCheck;
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> selectedCustomScores;
			if (musicViewDataBase != null)
			{
				isCheck = checkedMusicIds.Contains(musicViewDataBase.SelectedId);
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic = _musicCustomScoreDataDic;
				selectedCustomScores = ((musicCustomScoreDataDic == null) ? null : (musicCustomScoreDataDic.TryGetValue(musicViewDataBase.MusicId, out var value) ? value.SelectedCustomMusicScoreDic : null));
			}
			else
			{
				isCheck = false;
				selectedCustomScores = null;
			}
			musicSelectListCell.NeutralContents.ShowJacket = (byte)(sbyte)((isShuffle ? 1u : 0u) ^ 1u) != 0;
			musicSelectListCell.Setup(musicViewDataBase, difficulty, cellViewMode, isCheck, isOpenTournament, selectedCustomScores);
			musicSelectListCell.OnCheckCellEvent = OnCheckMusicCell;
		}

		protected void ListViewOnChangeCenterCell(global::Sekai.UI.ListViewItem item)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_MUSIC_SCROLL");
		}

		protected void ListMovedCenterUnchanged()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_MUSIC_SCROLL");
		}

		protected void ListViewOnExecuteSnapEnd()
		{
			int index = global::CP.MathUtility.Wrap(listView.GetHighlightDataIndex(), 0, musicDataList.Count);
			selectedData = musicDataList[index];
			OnSelectCell(selectedData);
		}

		public void UpdateMusicDataList()
		{
			switch (ListViewMode)
			{
			case MusicListViewMode.Grid:
				gridView.UpdateMusicDataList(musicDataList, checkedMusicIds, difficulty, cellViewMode, _musicCustomScoreDataDic);
				break;
			case MusicListViewMode.List:
				SetupListView();
				break;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicViewDataBase> list = musicDataList;
			notFilterResultObject.SetActive(list.Count == 0);
		}

		public void UpdateMusicDataList(MusicViewDataBase[] musicList, MusicDifficulty difficulty, MusicViewDataBase selectedMusic = null)
		{
			this.difficulty = difficulty;
			UpdateSelectedMusicData(selectedMusic);
			CreateMusicList(musicList);
			UpdateMusicDataList();
		}

		private void CreateMusicList(MusicViewDataBase[] musics)
		{
			musicDataList = musics.Where((MusicViewDataBase music) => !IsFilterCheckedCell || checkedMusicIds.Contains(music.SelectedId)).ToList();
		}

		public void UpdateDifficulty(MusicDifficulty difficulty)
		{
			MusicListViewMode listViewMode = ListViewMode;
			this.difficulty = difficulty;
			switch (listViewMode)
			{
			case MusicListViewMode.Grid:
				gridView.UpdateMusicDifficulty(difficulty);
				break;
			case MusicListViewMode.List:
				SetupListView();
				break;
			}
		}

		private void OnSelectCell(MusicViewDataBase data)
		{
			if (data != null)
			{
				_onSelectMusic?.Invoke(data);
				UpdateSelectedMusicData(data);
			}
		}

		private void OnCheckMusicCell(bool isCheck, int index)
		{
			MusicViewDataBase data = musicDataList[index];
			MusicViewDataBase musicViewDataBase = data;
			if (musicViewDataBase == null)
			{
				return;
			}
			global::System.Collections.Generic.List<int> list = checkedMusicIds;
			int selectedId = musicViewDataBase.SelectedId;
			bool flag = isCheck;
			bool flag2 = list.Contains(selectedId);
			if (flag)
			{
				if (!flag2)
				{
					MusicViewDataBase musicViewDataBase2 = data;
					checkedMusicIds.Add(musicViewDataBase2.SelectedId);
				}
			}
			else if (flag2)
			{
				MusicViewDataBase musicViewDataBase3 = data;
				bool flag3 = checkedMusicIds.Remove(musicViewDataBase3.SelectedId);
			}
			if (_musicSelectViewMode == MusicListViewMode.List)
			{
				listView.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int num) =>
				{
					if (item is not null && item is MusicSelectListCell && item is MusicSelectListCell { ViewData: var viewData } musicSelectListCell)
					{
						MusicViewDataBase musicViewDataBase4 = data;
						if (viewData.SelectedId == musicViewDataBase4.SelectedId)
						{
							musicSelectListCell.Check(isCheck);
						}
					}
				});
			}
			OnCheckMusic(arg1: isCheck, arg2: data);
		}

		private void UpdateSelectedMusicData(MusicViewDataBase data)
		{
			gridView.SelectedId = data?.SelectedId ?? 0;
			selectedData = data;
		}

		public void CreateCheckListFromCurrentList(int listIndex)
		{
			UserMusicMyList myList = MusicUtility.GetMyList(listIndex);
			if (myList != null)
			{
				checkedMusicIds = myList.musicIds.ToList();
			}
			else
			{
				checkedMusicIds = new global::System.Collections.Generic.List<int>();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask Shuffle<T>(T picked, float power, global::System.Threading.CancellationToken ct) where T : MusicViewDataBase
		{
			global::Sekai.UI.MusicSelectGridView musicSelectGridView = gridView;
			isShuffle = true;
			musicSelectGridView.ShowJacket = false;
			switch (ListViewMode)
			{
			case MusicListViewMode.Grid:
				await musicSelectGridView.ExecuteShuffleAsync(picked.SelectedId, power, ct).SuppressCancellationThrow();
				break;
			case MusicListViewMode.List:
				await listView.ExecuteShuffleAsync(picked, power, ct).SuppressCancellationThrow();
				break;
			}
			global::Sekai.UI.MusicSelectGridView musicSelectGridView2 = gridView;
			isShuffle = false;
			musicSelectGridView2.ShowJacket = true;
			switch (ListViewMode)
			{
			case MusicListViewMode.Grid:
				RefreshJackets();
				break;
			case MusicListViewMode.List:
				listView.OnExcuteAllCell(ListViewOnCreateCell);
				break;
			}
		}

		public void ResetScrollVelocity()
		{
			switch (ListViewMode)
			{
			case MusicListViewMode.Grid:
				gridView.ResetScrollVelocity();
				break;
			case MusicListViewMode.List:
				listView.ResetScrollVelocity();
				break;
			}
		}

		public void RefreshJackets()
		{
			gridView.RefreshJackets();
		}

		public void SetUserInteractable(bool isInteractable)
		{
			switch (ListViewMode)
			{
			case MusicListViewMode.List:
				listView.SetUserInteractable(isInteractable);
				break;
			case MusicListViewMode.Grid:
				gridView.SetUserInteractable(isInteractable);
				break;
			}
		}

		public void SetMysekaiSettingBGM()
		{
			switch (ListViewMode)
			{
			case MusicListViewMode.List:
				listView.SetMysekaiSettingBGM();
				break;
			case MusicListViewMode.Grid:
				gridView.SetMysekaiSettingBGM();
				break;
			}
		}
	}
}
