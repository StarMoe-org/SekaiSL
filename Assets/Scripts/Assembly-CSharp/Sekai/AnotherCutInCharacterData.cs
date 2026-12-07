namespace Sekai
{
	public class AnotherCutInCharacterData
	{
		public readonly int MusicId;

		public readonly int CharacterId;

		public readonly int CardId;

		public readonly int CardMasterRank;

		public AnotherCutInCharacterData(int musicId, LiveDeckMember deckMember)
		{
			MusicId = musicId;
			CharacterId = deckMember.MasterCharacter.id;
			CardId = deckMember.CardId;
			CardMasterRank = deckMember.MasterLv;
		}

		
	}
}
