using System;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Dialog
{
	public class ChangeCustomMusicScoreCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public readonly bool IsOfficialScore;

			public readonly string MusicScoreId;

			public readonly string MusicScoreName;

			public readonly long AuthorId;

			public readonly string AuthorName;

			public readonly global::Sekai.MusicDifficulty MusicDifficulty;

			public readonly global::Sekai.MusicClearStatus ClearStatus;

			public readonly int PlayLevel;

			private ViewData(bool isOfficialScore, string musicScoreId, string musicScoreName, long authorId, string authorName, global::Sekai.MusicDifficulty musicDifficulty, global::Sekai.MusicClearStatus clearStatus, int playLevel)
			{
				IsOfficialScore = isOfficialScore;
				MusicScoreId = musicScoreId;
				MusicScoreName = musicScoreName;
				AuthorName = authorName;
				AuthorId = authorId;
				MusicDifficulty = musicDifficulty;
				ClearStatus = clearStatus;
				PlayLevel = playLevel;
			}

			public static ViewData CreateData(global::Sekai.ApiData.UserCustomMusicScorePublishedResponse data)
			{
				string title = data.userCustomMusicScoreInfoJson.title;
				string userCustomMusicScoreId = data.userCustomMusicScoreId;
				long userId = data.userId;
				return new ViewData(isOfficialScore: false, userCustomMusicScoreId, title, userId, global::Sekai.Utility.UserDataUtility.GetDisplayUserName(userId, data.ResolvedUserName), global::CP.TextUtility.StringToEnum(data.musicDifficultyType, global::Sekai.MusicDifficulty.none), data.GetClearStatus(), data.playLevel);
			}

			public static ViewData CreateOfficialData()
			{
				string empty = string.Empty;
				return new ViewData(isOfficialScore: true, empty, empty, 0L, empty, global::Sekai.MusicDifficulty.none, global::Sekai.MusicClearStatus.NotClear, 0);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle _radioButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _officialRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _customRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _myMusicScoreLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _musicScoreNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _authorNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicDifficultyClearStatus _musicDifficultyClearStatus;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicDifficultyPlayLevel _musicDifficultyPlayLevel;

		public global::System.Action<global::Sekai.Dialog.ChangeCustomMusicScoreCell> OnClick { get; set; }

		public void Setup(ViewData viewData)
		{
			_officialRoot.SetActive(viewData.IsOfficialScore);
			_customRoot.SetActive(!viewData.IsOfficialScore);
			if (!viewData.IsOfficialScore)
			{
				_myMusicScoreLabel.SetActive(viewData.AuthorId == global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId);
				_musicScoreNameText.SetText(viewData.MusicScoreName);
				_authorNameText.SetText(viewData.AuthorName);
				_musicDifficultyClearStatus.Setup(viewData.MusicDifficulty, viewData.ClearStatus);
				_musicDifficultyPlayLevel.Setup(viewData.MusicDifficulty, viewData.PlayLevel);
			}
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
