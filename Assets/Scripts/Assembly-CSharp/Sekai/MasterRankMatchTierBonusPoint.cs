using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRankMatchTierBonusPoint
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("rankMatchTierId")]
		public int rankMatchTierId;

		[global::MessagePack.KeyAttribute("maxBonusPoint")]
		public int maxBonusPoint;

		[global::MessagePack.KeyAttribute("rewardPoint")]
		public int rewardPoint;
	}
}
