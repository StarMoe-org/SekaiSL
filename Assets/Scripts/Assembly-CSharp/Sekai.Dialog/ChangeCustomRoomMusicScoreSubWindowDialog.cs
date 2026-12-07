using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Dialog
{
	public class ChangeCustomRoomMusicScoreSubWindowDialog : global::Sekai.SubWindowDialog
	{
		private const int OFFICIAL_CELL_INDEX = -1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		[global::UnityEngine.SerializeField]
		private ChangeCustomRoomMusicScoreCell _officialMusicScoreCell;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCustomScorePlayerTabGroup _playerTabGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _noneCustomScoreTextObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _emptyOfficialMusicScoreView;

		private global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.Dialog.ChangeCustomRoomMusicScoreCell.ViewData>> _viewDataListDictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.Dialog.ChangeCustomRoomMusicScoreCell.ViewData>>();

		private int _selectIndex = -1;

		private int _selectPlayerTabIndex = -1;

		private string _defaultScoreId = string.Empty;

		private bool _hasOfficialScore;

		private int _myPlayerIndex;

		public string SelectMusicScoreId
		{
			get
			{
				if (_selectIndex != -1)
				{
					if (!_viewDataListDictionary.TryGetValue(_selectPlayerTabIndex, out var value))
					{
						return string.Empty;
					}
					int selectIndex = _selectIndex;
					if (selectIndex >= value.Count)
					{
						return string.Empty;
					}
					return value[selectIndex].MusicScoreId;
				}
				return string.Empty;
			}
		}

		public int SelectPlayerTabIndex => _selectPlayerTabIndex;

		public void Setup(string scoreId, int defaultTabIndex, bool hasOfficialScore, int myPlayerIndex, global::Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData[] selectorViewData, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>> selectableMusicScoreList)
		{
			_defaultScoreId = scoreId;
			_selectPlayerTabIndex = defaultTabIndex;
			_hasOfficialScore = hasOfficialScore;
			_myPlayerIndex = myPlayerIndex;
			CreateViewDataDictionary(selectableMusicScoreList);
			_listView.OnCreateCell = OnCreateCell;
			_listView.OnInstantiate = OnInstantiate;
			_playerTabGroup.OnSelectCell = RefreshList;
			_playerTabGroup.SetupReuseOrCreate(defaultTabIndex, selectorViewData);
			RefreshList(defaultTabIndex);
			_emptyOfficialMusicScoreView.SetActive(!_hasOfficialScore);
			_officialMusicScoreCell.gameObject.SetActive(_hasOfficialScore);
			if (_hasOfficialScore)
			{
				_officialMusicScoreCell.OnClick = OnClickOfficialCell;
				_officialMusicScoreCell.Setup(ChangeCustomRoomMusicScoreCell.ViewData.CreateOfficialData());
				_officialMusicScoreCell.SetSelected(_selectIndex == -1);
			}
		}

		private void CreateViewDataDictionary(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>> selectableMusicScoreList)
		{
			_viewDataListDictionary = selectableMusicScoreList.ToDictionary((global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>> kvp) => kvp.Key, (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>> kvp) => ((global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>>)kvp).Value.Select((global::Sekai.ApiData.UserCustomMusicScorePublishedResponse x) =>
			{
				long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId;
				int myPlayerIndex = _myPlayerIndex;
				return ChangeCustomRoomMusicScoreCell.ViewData.CreateData(x, userId, myPlayerIndex, ((global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>>)kvp).Key == myPlayerIndex);
			}).ToList());
		}

		private void RefreshList(int playerIndex)
		{
			global::System.Collections.Generic.List<global::Sekai.Dialog.ChangeCustomRoomMusicScoreCell.ViewData> currentTabViewDataList = GetCurrentTabViewDataList();
			if (currentTabViewDataList.Any())
			{
				_selectIndex = -1;
				_selectPlayerTabIndex = playerIndex;
				if (currentTabViewDataList.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						if (!(currentTabViewDataList[num].MusicScoreId == _defaultScoreId))
						{
							if (num + 1 >= currentTabViewDataList.Count)
							{
								break;
							}
							num++;
							continue;
						}
						_selectIndex = num;
						break;
					}
				}
				if (!_hasOfficialScore && _selectIndex == -1)
				{
					_selectIndex = 0;
				}
			}
			_listView.CreateViewItem(currentTabViewDataList.Count);
			_noneCustomScoreTextObject.SetActive(currentTabViewDataList.Count == 0);
			_officialMusicScoreCell.SetSelected(_selectIndex == -1);
		}

		private global::System.Collections.Generic.List<global::Sekai.Dialog.ChangeCustomRoomMusicScoreCell.ViewData> GetCurrentTabViewDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.Dialog.ChangeCustomRoomMusicScoreCell.ViewData> list = global::System.Collections.Generic.CollectionExtensions.GetValueOrDefault(dictionary: _viewDataListDictionary, key: _playerTabGroup.CurrentSelectedIndex);
			if (list == null)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.Dialog.ChangeCustomRoomMusicScoreCell.ViewData>();
			}
			return list;
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			ChangeCustomRoomMusicScoreCell changeCustomRoomMusicScoreCell = ((item is not null) ? (item as ChangeCustomRoomMusicScoreCell) : null);
			if (!(changeCustomRoomMusicScoreCell == null))
			{
				changeCustomRoomMusicScoreCell.OnClick = OnClickCell;
			}
		}

		private void OnClickCell(ChangeCustomRoomMusicScoreCell cell)
		{
			_selectIndex = cell.CurrentIndex;
			_listView.OnExcuteAllCell(OnCellSelectedOff);
			_officialMusicScoreCell.SetSelected(isSelected: false);
			cell.SetSelected(isSelected: true);
		}

		private void OnClickOfficialCell(ChangeCustomRoomMusicScoreCell cell)
		{
			_selectIndex = -1;
			_listView.OnExcuteAllCell(OnCellSelectedOff);
			_officialMusicScoreCell.SetSelected(isSelected: true);
		}

		private void OnCellSelectedOff(global::Sekai.UI.ListViewItem item, int _)
		{
			(item as ChangeCustomRoomMusicScoreCell).SetSelected(isSelected: false);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int index)
		{
			global::System.Collections.Generic.List<global::Sekai.Dialog.ChangeCustomRoomMusicScoreCell.ViewData> currentTabViewDataList = GetCurrentTabViewDataList();
			ChangeCustomRoomMusicScoreCell changeCustomRoomMusicScoreCell = ((item is not null) ? (item as ChangeCustomRoomMusicScoreCell) : null);
			changeCustomRoomMusicScoreCell.Setup(currentTabViewDataList[index]);
			bool selected;
			if (_selectIndex == index)
			{
				global::Sekai.UI.UIPartsCustomScorePlayerTabGroup playerTabGroup = _playerTabGroup;
				selected = _selectPlayerTabIndex == playerTabGroup.CurrentSelectedIndex;
			}
			else
			{
				selected = false;
			}
			changeCustomRoomMusicScoreCell.SetSelected(selected);
		}
	}
}
