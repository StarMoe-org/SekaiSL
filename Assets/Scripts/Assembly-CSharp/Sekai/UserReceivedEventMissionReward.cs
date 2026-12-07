using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserReceivedEventMissionReward
	{
		[global::MessagePack.KeyAttribute("eventMissionId")]
		public int eventMissionId;

		[global::MessagePack.KeyAttribute("userResources")]
		public UserResource[] userResources;
	}
}
