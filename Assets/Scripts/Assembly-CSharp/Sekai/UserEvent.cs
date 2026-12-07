using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserEvent
	{
		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("eventPoint")]
		public int eventPoint;

		[global::MessagePack.KeyAttribute("rank")]
		public long rank;

		[global::MessagePack.KeyAttribute("rankingRewardReceivedAt")]
		public long rankingRewardReceivedAt;
	}
}
