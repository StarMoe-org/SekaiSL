namespace Sekai
{
	public class ChallengeLiveBootData : LiveBootDataBase
	{
		public int CharacterId { get; private set; }

		public int[] DeckFormationIndexes { get; set; }

		public ChallengeLiveBootData(int musicId, string difficulty, int vocalId, int characterId, int[] deckCardIds, LiveMusicData.CollaborationModeState collaboModeState)
			: base(musicId, difficulty, vocalId, LiveType.challenge_live, collaboModeState)
		{
			LivePlayMode = LivePlayMode.Challenge;
			CharacterId = characterId;
			DeckData = new LiveDeckData(deckCardIds, CardUtility.MultiUnitBonusEvaluation.ForceOff);
			DeckFormationIndexes = new int[5] { 0, 1, 2, 3, 4 };
			DeckData.AttachFormationInfo(DeckFormationIndexes);
			LiveModelData = new LiveModelData(isOriginalMember: true);
			PlayEventId = ((IsEventPlayed = EventUtility.CheckPlayableInSession) ? (EventUtility.GetMasterEventInSession()?.id ?? 0) : 0);
		}
	}
}
