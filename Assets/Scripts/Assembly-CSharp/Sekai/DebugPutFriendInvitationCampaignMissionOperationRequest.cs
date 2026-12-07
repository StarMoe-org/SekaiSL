using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugPutFriendInvitationCampaignMissionOperationRequest
	{
		[global::MessagePack.KeyAttribute("missionId")]
		public int missionId;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;

		[global::MessagePack.KeyAttribute("operationType")]
		public string operationType;
	}
}
