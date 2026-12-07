using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRankMatchSeasonTierMusicPlayLevels
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("rankMatchSeasonId")]
		public int rankMatchSeasonId;

		[global::MessagePack.KeyAttribute("rankMatchTierId")]
		public int rankMatchTierId;

		[global::MessagePack.KeyAttribute("fromPlayLevel")]
		public int fromPlayLevel;

		[global::MessagePack.KeyAttribute("toPlayLevel")]
		public int toPlayLevel;

		[global::MessagePack.KeyAttribute("fromPlayLevelForAppend")]
		public int fromPlayLevelForAppend;

		[global::MessagePack.KeyAttribute("toPlayLevelForAppend")]
		public int toPlayLevelForAppend;
	}
}
