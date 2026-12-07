using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMultiLiveRequest
	{
		[global::MessagePack.KeyAttribute("photonRoomName")]
		public string photonRoomName;

		[global::MessagePack.KeyAttribute("privateFlg")]
		public bool privateFlg;

		[global::MessagePack.KeyAttribute("multiLiveLobbyId")]
		public int multiLiveLobbyId;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("deckId")]
		public int deckId;

		[global::MessagePack.KeyAttribute("musicDifficultyId")]
		public int musicDifficultyId;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int musicVocalId;

		[global::MessagePack.KeyAttribute("boostCount")]
		public int boostCount;

		[global::MessagePack.KeyAttribute("musicCategoryName")]
		public string musicCategoryName = string.Empty;

		[global::MessagePack.KeyAttribute("privateRoomSettings")]
		public UserPrivateRoomSettings privateRoomSettings;

		[global::MessagePack.KeyAttribute("customMusicScoreId")]
		public string customMusicScoreId;
	}
}
