using System;
using System.Collections.Generic;
using CP;

namespace Sekai
{
	public class MusicPlayRecordData
	{
		private string PlayType { get; set; }

		private int MusicId { get; set; }

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicClearStatus> ClearDataList { get; set; } = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicClearStatus>();

		private global::System.Collections.Generic.Dictionary<int, bool> PlayTypeClearDataList { get; set; } = new global::System.Collections.Generic.Dictionary<int, bool>();

		private global::System.Collections.Generic.Dictionary<int, int> ScoreDataList { get; set; } = new global::System.Collections.Generic.Dictionary<int, int>();

		public bool AchievedScoreS { get; private set; }

		public void Setup(string playType, int musicId)
		{
			PlayType = playType;
			MusicId = musicId;
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(MusicId);
			SetupAchievement(masterMusicAll);
			SetupClearStatus(masterMusicAll);
		}

		private void SetupAchievement(MasterMusicAll musicAll)
		{
			UserMusicAchievement[] musicAchievementsOf = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMusicAchievementsOf(musicAll.id);
			AchievedScoreS = false;
			MasterMusicAchievement[] musicAchievements = musicAll.musicAchievements;
			if (musicAchievements.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MasterMusicAchievement masterMusicAchievement = musicAchievements[(nint)num];
				if (!(masterMusicAchievement.musicAchievementType != "score_rank") && !(masterMusicAchievement.musicAchievementTypeValue != "RANK_S"))
				{
					int num3 = musicAchievementsOf.Length;
					if (num3 >= 1)
					{
						int num4 = 0;
						long num5 = 0L;
						while (true)
						{
							if (num3 == num4)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							UserMusicAchievement userMusicAchievement = musicAchievementsOf[(nint)num5];
							if (userMusicAchievement.musicId == musicAll.id && masterMusicAchievement.id == userMusicAchievement.musicAchievementId)
							{
								AchievedScoreS = true;
								break;
							}
							if (num3 == num4 + 1)
							{
								break;
							}
							num5 = (uint)(num4 + 1);
							num4++;
						}
					}
				}
				if (num2 + 1 >= musicAchievements.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetupClearStatus(MasterMusicAll musicAll)
		{
			if (global::System.Array.Find(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics, (UserMusic t) =>
			{
				MasterMusicAll masterMusicAll = musicAll;
				return t.musicId == masterMusicAll.id;
			}) == null)
			{
				return;
			}
			global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> userMusicResults = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicResults(musicAll.id);
			if (userMusicResults == null)
			{
				return;
			}
			foreach (MusicDifficulty key in userMusicResults.Keys)
			{
				global::System.Collections.Generic.List<global::Sekai.UserMusicResult>.Enumerator enumerator2 = userMusicResults[key].GetEnumerator();
				MusicClearStatus musicClearStatus = MusicClearStatus.Undefined;
				try
				{
					while (enumerator2.MoveNext())
					{
						UserMusicResult current = enumerator2.Current;
						MusicClearStatus musicClearStatus2 = ConvertClearStatus(current);
						UpdateClearStatus(current, (musicClearStatus <= musicClearStatus2) ? musicClearStatus2 : musicClearStatus);
						UpdateHighScore(current);
						musicClearStatus = ((musicClearStatus <= musicClearStatus2) ? musicClearStatus2 : musicClearStatus);
					}
				}
				finally
				{
					enumerator2.Dispose();
				}
			}
		}

		private void UpdateClearStatus(UserMusicResult result, MusicClearStatus clearStatus)
		{
			MusicDifficulty musicDifficulty = result.MusicDifficulty;
			bool flag = ClearDataList.ContainsKey((int)musicDifficulty);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicClearStatus> dictionary = ClearDataList;
			if (flag)
			{
				MusicClearStatus musicClearStatus = dictionary[(int)musicDifficulty];
				dictionary[(int)musicDifficulty] = ((musicClearStatus <= clearStatus) ? clearStatus : musicClearStatus);
				if (result.playType != PlayType)
				{
					return;
				}
				bool flag2 = PlayTypeClearDataList.ContainsKey((int)musicDifficulty);
				global::System.Collections.Generic.Dictionary<int, bool> dictionary2 = PlayTypeClearDataList;
				if (flag2)
				{
					if (!dictionary2[(int)musicDifficulty])
					{
						PlayTypeClearDataList[(int)musicDifficulty] = clearStatus > MusicClearStatus.NotClear;
					}
				}
				else
				{
					dictionary2.Add((int)musicDifficulty, clearStatus > MusicClearStatus.NotClear);
				}
			}
			else
			{
				dictionary.Add((int)musicDifficulty, clearStatus);
			}
		}

		private void UpdateHighScore(UserMusicResult result)
		{
			if (!(result.playType != PlayType))
			{
				MusicDifficulty musicDifficulty = result.MusicDifficulty;
				bool flag = ScoreDataList.ContainsKey((int)musicDifficulty);
				global::System.Collections.Generic.Dictionary<int, int> dictionary = ScoreDataList;
				if (flag)
				{
					int num = dictionary[(int)musicDifficulty];
					int highScore = result.highScore;
					dictionary[(int)musicDifficulty] = ((num <= highScore) ? highScore : num);
				}
				else
				{
					dictionary.Add((int)musicDifficulty, result.highScore);
				}
			}
		}

		private MusicClearStatus ConvertClearStatus(UserMusicResult userMusicResult)
		{
			if (userMusicResult.fullPerfectFlg)
			{
				return MusicClearStatus.AllPerfect;
			}
			if (userMusicResult.fullComboFlg)
			{
				return MusicClearStatus.FullCombo;
			}
			if (userMusicResult.playResult == "not_clear")
			{
				return MusicClearStatus.NotClear;
			}
			return (userMusicResult.playResult == "clear") ? MusicClearStatus.Clear : MusicClearStatus.Undefined;
		}

		public int GetHighScore(MusicDifficulty difficulty)
		{
			if (ScoreDataList.ContainsKey((int)difficulty))
			{
				return ScoreDataList[(int)difficulty];
			}
			return 0;
		}

		public MusicClearStatus GetClearStatus(MusicDifficulty difficulty)
		{
			if (ClearDataList.ContainsKey((int)difficulty))
			{
				return ClearDataList[(int)difficulty];
			}
			return MusicClearStatus.NotClear;
		}

		public bool IsClear(string playType, MusicDifficulty difficulty)
		{
			if (!(PlayType != playType))
			{
				if (!PlayTypeClearDataList.ContainsKey((int)difficulty))
				{
					return false;
				}
				return PlayTypeClearDataList[(int)difficulty];
			}
			return false;
		}
	}
}
