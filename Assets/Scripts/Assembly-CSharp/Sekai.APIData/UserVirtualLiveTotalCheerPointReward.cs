using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveTotalCheerPointReward
	{
		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("totalCheerPoint")]
		public int totalCheerPoint;

		[global::MessagePack.KeyAttribute("receivedRewardThreshold")]
		public int receivedRewardThreshold;

		[global::MessagePack.KeyAttribute("surplusReceived")]
		public bool surplusReceived;
	}
}
