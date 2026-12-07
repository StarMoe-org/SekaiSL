using System;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserInvitation
	{
		[global::MessagePack.KeyAttribute("invitationId")]
		public string invitationId;

		[global::MessagePack.KeyAttribute("invitationType")]
		public string invitationType;

		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;

		[global::MessagePack.KeyAttribute("value")]
		public string value;

		[global::MessagePack.KeyAttribute("invitedAt")]
		public long invitedAt;

		[global::MessagePack.KeyAttribute("userFriendProfile")]
		public UserFriendProfile userFriendProfile;

		[global::MessagePack.KeyAttribute("userHonorMissions")]
		public UserHonorMission[] userHonorMissions;

		[global::MessagePack.IgnoreMemberAttribute]
		public InvitationType InvitationType
		{
			get
			{
				InvitationType result;
				return global::System.Enum.TryParse<InvitationType>(invitationType, out result) ? result : InvitationType.multi_live;
			}
		}
	}
}
