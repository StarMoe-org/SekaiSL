using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserLiveRequest
	{
		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("musicDifficultyId")]
		public int musicDifficultyId;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int musicVocalId;

		[global::MessagePack.KeyAttribute("deckId")]
		public int deckId;

		[global::MessagePack.KeyAttribute("boostCount")]
		public int boostCount;

		[global::MessagePack.KeyAttribute("isAuto")]
		public bool isAuto;

		[global::MessagePack.KeyAttribute("musicCategoryName")]
		public string musicCategoryName;

		[global::MessagePack.KeyAttribute("customMusicScoreId")]
		public string customMusicScoreId;
	}
}
