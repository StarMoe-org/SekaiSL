using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterJewelBehavior
	{
		public const string BOOST_RECOVERY = "boost_recovery";

		public const string OBTAIN_VIRTUAL_COIN = "obtain_virtual_coin";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("jewelBehaviorType")]
		public string jewelBehaviorType;

		[global::MessagePack.KeyAttribute("jewelBehaviorTypeQuantity")]
		public int jewelBehaviorTypeQuantity;

		[global::MessagePack.KeyAttribute("amount")]
		public int amount;
	}
}
