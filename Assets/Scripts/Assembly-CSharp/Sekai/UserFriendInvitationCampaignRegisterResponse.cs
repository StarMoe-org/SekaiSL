using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFriendInvitationCampaignRegisterResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("userObtainResourceResults")]
		public UserObtainResourceResult[] userObtainResourceResults;
	}
}
