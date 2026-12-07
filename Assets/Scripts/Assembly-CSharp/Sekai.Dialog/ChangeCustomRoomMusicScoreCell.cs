using System;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Dialog
{
	public class ChangeCustomRoomMusicScoreCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public bool IsOfficialScore;

			public string MusicScoreId;

			public string MusicScoreName;

			public string AuthorName;

			public global::Sekai.MusicDifficulty MusicDifficulty;

			public global::Sekai.MusicClearStatus ClearStatus;

			public int PlayLevel;

			public int PlayerIndex;

			public bool IsMyScore;

			public bool ShowsClearStatus;

			private ViewData(bool isOfficialScore, string musicScoreId, string musicScoreName, string authorName, global::Sekai.MusicDifficulty musicDifficulty, global::Sekai.MusicClearStatus clearStatus, int playLevel, int playerIndex, bool isMyScore, bool showsClearStatus)
			{
				IsOfficialScore = isOfficialScore;
				MusicScoreId = musicScoreId;
				MusicScoreName = musicScoreName;
				AuthorName = authorName;
				MusicDifficulty = musicDifficulty;
				ClearStatus = clearStatus;
				PlayLevel = playLevel;
				PlayerIndex = playerIndex;
				IsMyScore = isMyScore;
				ShowsClearStatus = showsClearStatus;
			}

			public static ViewData CreateData(global::Sekai.ApiData.UserCustomMusicScorePublishedResponse data, long myUserId, int playerIndex, bool showsClearStatus)
			{
				return new ViewData(musicScoreName: data.userCustomMusicScoreInfoJson.title, isOfficialScore: false, musicScoreId: data.userCustomMusicScoreId, authorName: global::Sekai.Utility.UserDataUtility.GetDisplayUserName(data.userId, data.ResolvedUserName), musicDifficulty: global::CP.TextUtility.StringToEnum(data.musicDifficultyType, global::Sekai.MusicDifficulty.none), clearStatus: data.GetClearStatus(), playLevel: data.playLevel, playerIndex: playerIndex, isMyScore: data.userId == myUserId, showsClearStatus: showsClearStatus);
			}

			public static ViewData CreateOfficialData()
			{
				string empty = string.Empty;
				return new ViewData(isOfficialScore: true, empty, empty, empty, global::Sekai.MusicDifficulty.none, global::Sekai.MusicClearStatus.NotClear, 0, 0, isMyScore: false, showsClearStatus: false);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _labelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle _radioButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _officialRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _customRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _musicScoreNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _authorNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicDifficultyClearStatus _musicDifficultyClearStatus;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicDifficultyPlayLevel _musicDifficultyPlayLevel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _myScoreLabelObject;

		public global::System.Action<global::Sekai.Dialog.ChangeCustomRoomMusicScoreCell> OnClick { get; set; }

		public void Setup(ViewData viewData)
		{
			_officialRoot.SetActive(viewData.IsOfficialScore);
			_customRoot.SetActive(!viewData.IsOfficialScore);
			_labelText.color = global::Sekai.ColorUtility.GetMultiLivePlayerColor(viewData.PlayerIndex);
			if (!viewData.IsOfficialScore)
			{
				_musicScoreNameText.SetText(viewData.MusicScoreName);
				_authorNameText.SetText(viewData.AuthorName);
				_musicDifficultyClearStatus.Setup(viewData.MusicDifficulty, viewData.ClearStatus);
				_musicDifficultyClearStatus.gameObject.SetActive(viewData.ShowsClearStatus);
				_musicDifficultyPlayLevel.Setup(viewData.MusicDifficulty, viewData.PlayLevel);
			}
			_myScoreLabelObject.SetActive(viewData.IsMyScore);
			_button.RemoveAllAndAddListener(() =>
			{
				global::CP.SystemUtility.SafeCallback(OnClick, this);
			});
		}

		public void SetSelected(bool isSelected)
		{
			_radioButton.isOn = isSelected;
			_button.interactable = !isSelected;
		}
	}
}
