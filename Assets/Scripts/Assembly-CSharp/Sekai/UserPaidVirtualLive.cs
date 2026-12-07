using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPaidVirtualLive
	{
		[global::MessagePack.KeyAttribute("paidVirtualLiveIds")]
		public int[] paidVirtualLiveIds;
	}
}
