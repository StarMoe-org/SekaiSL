using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class PostUserInvitationRequest
	{
		[global::MessagePack.KeyAttribute("opponentUserId")]
		public long opponentUserId;

		[global::MessagePack.KeyAttribute("invitationType")]
		public string invitationType;

		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;

		[global::MessagePack.KeyAttribute("value")]
		public string value;
	}
}
