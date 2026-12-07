using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserConvertedVirtualLiveTotalCheerPointSurplusReward
	{
		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("surplusCheerPoint")]
		public int surplusCheerPoint;

		[global::MessagePack.KeyAttribute("convertCount")]
		public int convertCount;

		[global::MessagePack.KeyAttribute("convertedUserResources")]
		public UserResource[] convertedUserResources;
	}
}
