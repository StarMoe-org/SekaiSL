using CP;

namespace Sekai
{
	public class FreeLiveBootData : LiveBootDataBase
	{
		public int[] DeckFormationIndexes { get; set; }

		public string CustomMusicScoreId { get; set; }

		public string CustomMusicScorePath { get; set; }

		public bool IsOfficialMusicScore { get; set; }

		public string CustomMusicScoreTitle { get; set; }

		public string CustomMusicScoreAuthorName { get; set; }

		public MenuScreenType? ReturnScreenType { get; set; }

		public FreeLiveBootData(int musicId, string difficulty, int vocalId, int deckId, int[] formationIndexes, LiveMusicData.CollaborationModeState collaboModeState, bool isOriginalMember = false, LiveScoreMode liveScoreMode = LiveScoreMode.Normal, LiveTournamentMode liveTournamentMode = LiveTournamentMode.None)
			: base(musicId, difficulty, vocalId, deckId, LiveType.solo, collaboModeState)
		{
			DeckFormationIndexes = formationIndexes;
			LivePlayMode = LivePlayMode.Free;
			DeckData.AttachFormationInfo(formationIndexes);
			LiveModelData = ((!isOriginalMember) ? new LiveModelData(DeckData) : new LiveModelData(isOriginalMember: true));
			LiveScoreMode = liveScoreMode;
			LiveTournamentMode = liveTournamentMode;
			if (liveTournamentMode == LiveTournamentMode.PreliminaryTournament)
			{
				MasterPreliminaryTournament activePreliminaryTournament = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetActivePreliminaryTournament();
				if (activePreliminaryTournament != null)
				{
					playedPreliminaryTournamentId = activePreliminaryTournament.id;
					return;
				}
				LiveScoreMode = LiveScoreMode.Normal;
				LiveTournamentMode = LiveTournamentMode.None;
			}
		}

		public FreeLiveBootData(int musicId, string difficulty, int vocalId)
			: base(musicId, difficulty, vocalId, LiveType.solo, LiveMusicData.CollaborationModeState.Off)
		{
			LivePlayMode = LivePlayMode.Free;
			LiveScoreMode = LiveScoreMode.Normal;
			LiveTournamentMode = LiveTournamentMode.None;
		}

		public FreeLiveBootData(int musicId, string difficulty, int vocalId, int deckId, LivePlayMode playMode, LiveMusicData.CollaborationModeState collaboModeState, MusicCategory category = MusicCategory.original)
			: base(musicId, difficulty, vocalId, deckId, LiveType.solo, collaboModeState)
		{
			MVQualityType = MVQualityType.Default;
			LivePlayMode = playMode;
			MusicCategory = category;
			DeckFormationIndexes = new int[5] { 0, 1, 2, 3, 4 };
			DeckData.AttachFormationInfo(DeckFormationIndexes);
			LiveModelData = new LiveModelData(DeckData);
			LiveEventData = new LiveEventData();
		}
	}
}
