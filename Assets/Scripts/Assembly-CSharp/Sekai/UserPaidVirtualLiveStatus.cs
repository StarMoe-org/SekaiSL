using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPaidVirtualLiveStatus
	{
		[global::MessagePack.KeyAttribute("paidVirtualLiveId")]
		public int paidVirtualLiveId;

		[global::MessagePack.KeyAttribute("cheerPoint")]
		public int cheerPoint;

		[global::MessagePack.KeyAttribute("isFinished")]
		public bool isFinished;
	}
}
