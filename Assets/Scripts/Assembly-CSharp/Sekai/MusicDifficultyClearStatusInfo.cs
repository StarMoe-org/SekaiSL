using System.Collections.Generic;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicDifficultyClearStatusInfo : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private MusicDifficulty _musicDifficulty;

		[global::UnityEngine.SerializeField]
		private UIPartsMusicDifficultyClearStatus _uiPartsMusicDifficultyClearStatus;

		public MusicDifficulty MusicDifficulty => _musicDifficulty;

		public void Setup(MusicViewDataBase viewData)
		{
			Setup(viewData.MasterMusicAll, viewData.GetClearStatus(_musicDifficulty));
		}

		public void Setup(global::Sekai.UI.MusicSelectCellBase.ViewData viewData)
		{
			Setup(viewData.musicData.MasterMusicAll, viewData.GetClearStatus(_musicDifficulty));
		}

		public void Setup(MasterMusicAllModel musicAll, UserMusicResult musicResult)
		{
			Setup(musicAll, (MusicClearStatus)musicResult.ClearStatus);
		}

		public void Setup(MasterMusicAllModel musicAll, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> selectedCustomMusicScoreDic, global::System.Collections.Generic.Dictionary<string, global::Sekai.MusicClearStatus> customScoreClearStatusDic)
		{
			MusicClearStatus clearStatus;
			bool hasCustomScore;
			if (selectedCustomMusicScoreDic != null)
			{
				bool flag = selectedCustomMusicScoreDic.TryGetValue(_musicDifficulty, out var value);
				if (value == null)
				{
					clearStatus = MusicUtility.GetClearStatus(musicAll, _musicDifficulty);
					hasCustomScore = false;
				}
				else if (!flag)
				{
					clearStatus = MusicUtility.GetClearStatus(musicAll, _musicDifficulty);
					hasCustomScore = false;
				}
				else
				{
					MusicClearStatus num = (customScoreClearStatusDic.TryGetValue(value.userCustomMusicScoreId, out var value2) ? value2 : MusicClearStatus.Undefined);
					hasCustomScore = true;
					clearStatus = num;
				}
			}
			else
			{
				clearStatus = MusicUtility.GetClearStatus(musicAll, _musicDifficulty);
				hasCustomScore = false;
			}
			Setup(musicAll, clearStatus, hasCustomScore);
		}

		public void Setup(MasterMusicAllModel musicAll, MusicClearStatus clearStatus, bool hasCustomScore = false)
		{
			if (hasCustomScore)
			{
				_uiPartsMusicDifficultyClearStatus.SetClearStatusImage(_musicDifficulty, existsDifficulty: true, clearStatus);
			}
			else
			{
				bool flag = musicAll.MasterMusicAll.ExistDifficulty(_musicDifficulty);
				MusicDifficulty musicDifficulty = _musicDifficulty;
				UIPartsMusicDifficultyClearStatus uiPartsMusicDifficultyClearStatus = _uiPartsMusicDifficultyClearStatus;
				if (!flag && musicDifficulty == MusicDifficulty.append)
				{
					uiPartsMusicDifficultyClearStatus.Hide();
					return;
				}
				if (flag)
				{
					uiPartsMusicDifficultyClearStatus.SetClearStatusImage(musicDifficulty, existsDifficulty: true, clearStatus);
				}
				else
				{
					uiPartsMusicDifficultyClearStatus.Setup(musicAll.MasterMusicAll, musicDifficulty, clearStatus);
				}
			}
			_uiPartsMusicDifficultyClearStatus.Show();
		}
	}
}
