using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMultiLivePenalty
	{
		[global::MessagePack.KeyAttribute("penaltyEndAt")]
		public long penaltyEndAt;
	}
}
