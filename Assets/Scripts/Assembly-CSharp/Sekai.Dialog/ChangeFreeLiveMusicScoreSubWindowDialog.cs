using System.Collections.Generic;
using System.Linq;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Dialog
{
	public class ChangeFreeLiveMusicScoreSubWindowDialog : global::Sekai.SubWindowDialog
	{
		private const int OFFICIAL_CELL_INDEX = -1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		[global::UnityEngine.SerializeField]
		private ChangeCustomMusicScoreCell _officialMusicScoreCell;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _emptyOfficialMusicScoreView;

		private global::System.Collections.Generic.List<global::Sekai.Dialog.ChangeCustomMusicScoreCell.ViewData> _viewDataList = new global::System.Collections.Generic.List<global::Sekai.Dialog.ChangeCustomMusicScoreCell.ViewData>();

		private int _selectIndex;

		private string _defaultScoreId = string.Empty;

		public string SelectMusicScoreId
		{
			get
			{
				int selectIndex = _selectIndex;
				if (selectIndex != -1)
				{
					return _viewDataList[selectIndex].MusicScoreId;
				}
				return string.Empty;
			}
		}

		public void Setup(string selectedScoreId, bool hasOfficialScore, global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> selectableMusicScoreList)
		{
			_defaultScoreId = selectedScoreId;
			_viewDataList = ((selectableMusicScoreList == null) ? new global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>() : selectableMusicScoreList).Select(ChangeCustomMusicScoreCell.ViewData.CreateData).ToList();
			_selectIndex = ((!string.IsNullOrEmpty(_defaultScoreId)) ? _viewDataList.FindIndex((ChangeCustomMusicScoreCell.ViewData x) => x.MusicScoreId == _defaultScoreId) : (-1));
			_listView.OnCreateCell = OnCreateCell;
			_listView.OnInstantiate = OnInstantiate;
			global::System.Collections.Generic.List<global::Sekai.Dialog.ChangeCustomMusicScoreCell.ViewData> viewDataList = _viewDataList;
			_listView.CreateViewItem(viewDataList.Count);
			_emptyOfficialMusicScoreView.SetActive(!hasOfficialScore);
			_officialMusicScoreCell.gameObject.SetActive(hasOfficialScore);
			if (hasOfficialScore)
			{
				_officialMusicScoreCell.OnClick = OnClickOfficialCell;
				_officialMusicScoreCell.Setup(ChangeCustomMusicScoreCell.ViewData.CreateOfficialData());
				_officialMusicScoreCell.SetSelected(_selectIndex == -1);
			}
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			ChangeCustomMusicScoreCell changeCustomMusicScoreCell = ((item is not null) ? (item as ChangeCustomMusicScoreCell) : null);
			if (!(changeCustomMusicScoreCell == null))
			{
				changeCustomMusicScoreCell.OnClick = OnClickCell;
			}
		}

		private void OnClickCell(ChangeCustomMusicScoreCell cell)
		{
			_selectIndex = cell.CurrentIndex;
			_listView.OnExcuteAllCell(OnCellSelectedOff);
			_officialMusicScoreCell.SetSelected(isSelected: false);
			cell.SetSelected(isSelected: true);
		}

		private void OnClickOfficialCell(ChangeCustomMusicScoreCell cell)
		{
			_selectIndex = -1;
			_listView.OnExcuteAllCell(OnCellSelectedOff);
			_officialMusicScoreCell.SetSelected(isSelected: true);
		}

		private void OnCellSelectedOff(global::Sekai.UI.ListViewItem item, int _)
		{
			(item as ChangeCustomMusicScoreCell).SetSelected(isSelected: false);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int index)
		{
			ChangeCustomMusicScoreCell changeCustomMusicScoreCell = ((item is not null) ? (item as ChangeCustomMusicScoreCell) : null);
			changeCustomMusicScoreCell.Setup(_viewDataList[index]);
			changeCustomMusicScoreCell.SetSelected(_selectIndex == index);
		}
	}
}
