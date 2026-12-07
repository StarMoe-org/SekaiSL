using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GetUserInvitationResponse
	{
		[global::MessagePack.KeyAttribute("updateResources")]
		public SuiteUser updateResources;

		[global::MessagePack.KeyAttribute("userInvitations")]
		public global::System.Collections.Generic.List<global::Sekai.UserInvitation> userInvitations;
	}
}
