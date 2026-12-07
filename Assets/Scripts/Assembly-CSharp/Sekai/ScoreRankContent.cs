using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScoreRankContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage baseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage rankImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton rankButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh emptyText;

		[global::UnityEngine.SerializeField]
		private UIPartsHighScoreBadge _highScoreBadge;

		public global::System.Action OnClickRank;

		private LiveType currentLiveType;

		public void Initialize(LiveType liveType)
		{
			currentLiveType = liveType;
			rankButton.RemoveAllAndAddListener(() =>
			{
				OnClickRank?.Invoke();
			});
		}

		private void SetupRank(bool showsRank)
		{
			rankImage.enabled = showsRank;
			emptyText.enabled = !showsRank;
			baseImage.SetOpacity(1f);
			emptyText.color = ColorUtility.FONT_COLOR_WHITE;
		}

		public void SetupEmpty()
		{
			SetupRank(showsRank: false);
			rankButton.enabled = false;
			_highScoreBadge.Hide();
			baseImage.SetOpacity(0.5f);
			emptyText.color = ColorUtility.FONT_COLOR_DISABLE;
		}

		public void SetMusicData(MasterMusicAll all, MusicDifficulty difficulty, bool shouldShowHighScoreBadge)
		{
			SetScoreRank(all, difficulty, shouldShowHighScoreBadge);
		}

		private void SetScoreRank(MasterMusicAll all, MusicDifficulty difficulty, bool shouldShowHighScoreBadge)
		{
			MusicPlayType musicPlayType = (MusicPlayType)((((uint)(currentLiveType + -1) < 2u) ? 1 : 0) & 1);
			UserMusicResult userMusicResult = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusicResults.FirstOrDefault((UserMusicResult x) =>
			{
				MasterMusicAll masterMusicAll2 = all;
				return x.musicId == masterMusicAll2.id && x.MusicDifficulty == difficulty && x.MusicPlayType == musicPlayType;
			});
			if (userMusicResult != null)
			{
				SetupRank(showsRank: true);
				MasterMusicDifficulty masterMusicDifficulty = all.musicDifficulties.FirstOrDefault((MasterMusicDifficulty x) => x.MusicDifficulty == difficulty);
				ScoreRank scoreRank = MusicUtility.ScoreRankStrToEnum(MusicUtility.GetScoreRankStr(masterPlayLevelScore: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPlayLevelScore(masterMusicDifficulty.playLevel, currentLiveType.ToString()), score: userMusicResult.highScore));
				rankImage.SpriteName = "icon_scoreRank_s_" + scoreRank.ToString().ToLower();
			}
			else
			{
				SetupRank(showsRank: false);
			}
			MasterMusicAll masterMusicAll = all;
			rankButton.enabled = !masterMusicAll.isLimitedTimeMusic;
			if (shouldShowHighScoreBadge)
			{
				SetupHighScoreBadge(userMusicResult);
			}
			else
			{
				_highScoreBadge.Hide();
			}
		}

		private void SetupHighScoreBadge(UserMusicResult musicResult)
		{
			UIPartsHighScoreBadge highScoreBadge;
			if (musicResult != null)
			{
				int highScore = musicResult.highScore;
				highScoreBadge = _highScoreBadge;
				if (highScore >= 1)
				{
					highScoreBadge.Setup(highScore);
					_highScoreBadge.Show();
					return;
				}
			}
			else
			{
				highScoreBadge = _highScoreBadge;
			}
			highScoreBadge.Hide();
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
