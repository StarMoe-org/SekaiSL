using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MultiLiveRequest
	{
		[global::MessagePack.KeyAttribute("multiLiveLobbyId")]
		public int multiLiveLobbyId;

		[global::MessagePack.KeyAttribute("photonRoomName")]
		public string photonRoomName;

		[global::MessagePack.KeyAttribute("privateFlg")]
		public bool privateFlg;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("musicDifficultyId")]
		public int musicDifficultyId;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int musicVocalId;

		[global::MessagePack.KeyAttribute("boostCount")]
		public int boostCount;

		[global::MessagePack.KeyAttribute("deckId")]
		public int deckId;

		[global::MessagePack.KeyAttribute("userId1")]
		public long userId1;

		[global::MessagePack.KeyAttribute("userId2")]
		public long userId2;

		[global::MessagePack.KeyAttribute("userId3")]
		public long userId3;

		[global::MessagePack.KeyAttribute("userId4")]
		public long userId4;

		[global::MessagePack.KeyAttribute("userId5")]
		public long userId5;

		[global::MessagePack.KeyAttribute("selectedMusicId1")]
		public int selectedMusicId1;

		[global::MessagePack.KeyAttribute("selectedMusicId2")]
		public int selectedMusicId2;

		[global::MessagePack.KeyAttribute("selectedMusicId3")]
		public int selectedMusicId3;

		[global::MessagePack.KeyAttribute("selectedMusicId4")]
		public int selectedMusicId4;

		[global::MessagePack.KeyAttribute("selectedMusicId5")]
		public int selectedMusicId5;

		[global::MessagePack.KeyAttribute("privateRoomSettings")]
		public UserPrivateRoomSettings privateRoomSettings;

		[global::MessagePack.KeyAttribute("customMusicScoreId")]
		public string customMusicScoreId;
	}
}
