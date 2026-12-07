using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class LiveBootDataBase : BootDataBase
	{
		public int playedPreliminaryTournamentId;

		public int StageId;

		public LiveMusicData MusicData { get; set; }

		public LiveScoreMode LiveScoreMode { get; set; }

		public LiveTournamentMode LiveTournamentMode { get; set; }

		public LiveDeckData DeckData { get; set; }

		public LiveSettingData LiveSettingData { get; set; }

		public LiveModelData LiveModelData { get; set; }

		public LiveEventData LiveEventData { get; set; }

		public string UserLiveId { get; set; }

		public MusicCategory MusicCategory { get; set; }

		public MVQualityType MVQualityType { get; set; }

		public LivePlayMode LivePlayMode { get; set; }

		public global::Sekai.Live.LiveBundleBuildData BundleBuildData { get; private set; }

		public bool IsEventPlayed { get; protected set; }

		public int PlayEventId { get; protected set; }

		public bool IsAuto { get; set; }

		public bool IsCustomMusicScore { get; set; }

		public LiveType LiveType { get; }

		public bool canSkipDisplayMusicInfo { get; set; }

		public LiveBootDataBase(int musicId, string difficulty, int vocalId, int deckId, LiveType liveType, LiveMusicData.CollaborationModeState collaboModeState, bool is6MemberMv = false)
		{
			DeckData = new LiveDeckData(deckId, is6MemberMv);
			MusicData = new LiveMusicData(musicId, difficulty, vocalId, liveType.ToString(), collaboModeState);
			LiveSettingData = LiveSettingData.LoadFromStorage();
			BundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.Live.LiveBundleBuildData>(global::Sekai.Live.LiveConfig.ConfigBundleNamePath);
			PlayEventId = ((IsEventPlayed = EventUtility.CheckPlayableInSession) ? (EventUtility.GetMasterEventInSession()?.id ?? 0) : 0);
			LiveType = liveType;
			canSkipDisplayMusicInfo = false;
		}

		public LiveBootDataBase(int musicId, string difficulty, int vocalId, LiveType liveType, LiveMusicData.CollaborationModeState collaboModeState)
		{
			MusicData = new LiveMusicData(musicId, difficulty, vocalId, liveType.ToString(), collaboModeState);
			LiveSettingData = LiveSettingData.LoadFromStorage();
			BundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.Live.LiveBundleBuildData>(global::Sekai.Live.LiveConfig.ConfigBundleNamePath);
			LiveType = liveType;
			canSkipDisplayMusicInfo = false;
		}

		public void SetLiveMode(LiveSettingData.LiveModeType liveMode)
		{
			if ((uint)liveMode > 4u)
			{
				return;
			}
			int num;
			switch (liveMode)
			{
			case LiveSettingData.LiveModeType.OriginalMV:
				MVQualityType = MVQualityType.Default;
				num = 4;
				break;
			case LiveSettingData.LiveModeType.Low:
				num = 3;
				MVQualityType = MVQualityType.Default;
				break;
			case LiveSettingData.LiveModeType.Mode2D:
			{
				bool flag = MusicData.Music.Categories.Any((MusicCategory x) => x == MusicCategory.mv_2d);
				MVQualityType = MVQualityType.Default;
				num = (flag ? 1 : 2);
				break;
			}
			case LiveSettingData.LiveModeType.Default3D:
				num = 0;
				MVQualityType = MVQualityType.Default;
				break;
			default:
				MVQualityType = MVQualityType.High;
				num = 0;
				break;
			}
			MusicCategory = (MusicCategory)num;
		}
	}
}
