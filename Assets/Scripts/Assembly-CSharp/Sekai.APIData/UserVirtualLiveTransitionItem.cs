using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveTransitionItem
	{
		[global::MessagePack.KeyAttribute("virtualLiveTransitionItemId")]
		public int virtualLiveTransitionItemId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
