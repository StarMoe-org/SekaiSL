using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScoreDraft
	{
		[global::MessagePack.KeyAttribute("userCustomMusicScoreInfo")]
		public UserCustomMusicScoreInfo userCustomMusicScoreInfo;

		[global::MessagePack.KeyAttribute("slotNo")]
		public int slotNo;

		[global::MessagePack.KeyAttribute("memo")]
		public string memo;

		[global::MessagePack.KeyAttribute("baseMusicDifficultyId")]
		public int baseMusicDifficultyId;

		[global::MessagePack.KeyAttribute("lastSavedAt")]
		public long lastSavedAt;
	}
}
