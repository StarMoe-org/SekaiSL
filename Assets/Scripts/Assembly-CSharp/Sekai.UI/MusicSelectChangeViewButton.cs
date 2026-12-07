using System;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class MusicSelectChangeViewButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CustomButton _modeChangeButton;

		[global::UnityEngine.SerializeField]
		private CustomImage _listModeContents;

		[global::UnityEngine.SerializeField]
		private CustomImage _gridModeContents;

		private global::Sekai.MusicListViewMode _musicListViewMode = global::Sekai.MusicListViewMode.Grid;

		private global::System.Action<global::Sekai.MusicListViewMode> _onChangeMode;

		public void Setup(global::Sekai.MusicListViewMode viewMode, global::System.Action<global::Sekai.MusicListViewMode> onChangeMode)
		{
			_musicListViewMode = viewMode;
			_onChangeMode = onChangeMode;
			_modeChangeButton.RemoveAllAndAddListener(OnChangeMode);
			SetupContents();
		}

		private void SetupContents()
		{
			_gridModeContents.SetActive(_musicListViewMode == global::Sekai.MusicListViewMode.List);
			_listModeContents.SetActive(_musicListViewMode == global::Sekai.MusicListViewMode.Grid);
		}

		private void OnChangeMode()
		{
			_musicListViewMode = (global::Sekai.MusicListViewMode)(((_musicListViewMode != global::Sekai.MusicListViewMode.Grid) ? 1 : 0) & 1);
			SetupContents();
			_onChangeMode?.Invoke(_musicListViewMode);
		}
	}
}
