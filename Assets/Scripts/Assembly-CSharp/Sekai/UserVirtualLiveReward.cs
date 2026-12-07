using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveReward
	{
		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("joinRewardReceivedFlg")]
		public bool joinRewardReceivedFlg;

		[global::MessagePack.KeyAttribute("cheerPointRewardReceivedFlg")]
		public bool cheerPointRewardReceivedFlg;

		[global::MessagePack.KeyAttribute("memberCountRewardReceivedFlg")]
		public bool memberCountRewardReceivedFlg;
	}
}
