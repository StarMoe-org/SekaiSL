using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMissionReceiveRequest
	{
		[global::MessagePack.KeyAttribute("missionIds")]
		public int[] missionIds;

		[global::MessagePack.KeyAttribute("eventMissionSelectableRewardId")]
		public int EventMissionSelectableRewardId;

		[global::MessagePack.KeyAttribute("isClosedEventMissionSelectableReward")]
		public bool IsClosedEventMissionSelectableReward;
	}
}
