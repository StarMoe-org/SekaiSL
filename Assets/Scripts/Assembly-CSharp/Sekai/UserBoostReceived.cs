using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBoostReceived
	{
		[global::MessagePack.KeyAttribute("receivedCount")]
		public int receivedCount;

		[global::MessagePack.KeyAttribute("resetAt")]
		public long resetAt;
	}
}
