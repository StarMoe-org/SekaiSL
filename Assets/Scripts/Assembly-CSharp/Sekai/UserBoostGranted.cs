using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBoostGranted
	{
		[global::MessagePack.KeyAttribute("boostPresentId")]
		public int boostPresentId;

		[global::MessagePack.KeyAttribute("grantedCount")]
		public int grantedCount;

		[global::MessagePack.KeyAttribute("resetAt")]
		public long resetAt;
	}
}
