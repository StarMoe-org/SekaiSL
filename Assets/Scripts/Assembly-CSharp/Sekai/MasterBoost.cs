using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBoost
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("costBoost")]
		public int costBoost;

		[global::MessagePack.KeyAttribute("isEventOnly")]
		public bool isEventOnly;

		[global::MessagePack.KeyAttribute("expRate")]
		public int expRate;

		[global::MessagePack.KeyAttribute("rewardRate")]
		public int rewardRate;

		[global::MessagePack.KeyAttribute("livePointRate")]
		public int livePointRate;

		[global::MessagePack.KeyAttribute("eventPointRate")]
		public int eventPointRate;
	}
}
