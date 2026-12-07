using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFriendInvitationCampaignRequest
	{
		[global::MessagePack.KeyAttribute("invitationCode")]
		public string invitationCode;
	}
}
