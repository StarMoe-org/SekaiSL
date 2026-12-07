using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRankMatchSeasonTierReward
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("rankMatchSeasonId")]
		public int rankMatchSeasonId;

		[global::MessagePack.KeyAttribute("rankMatchTierId")]
		public int rankMatchTierId;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;
	}
}
