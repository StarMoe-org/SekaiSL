using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveLobbyAction
	{
		[global::MessagePack.KeyAttribute("stampUsages")]
		public global::System.Collections.Generic.List<global::Sekai.UserStampUsage> stampUsages;

		[global::MessagePack.KeyAttribute("avatarMotionUsages")]
		public global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionUsage> avatarMotionUsages;

		[global::MessagePack.KeyAttribute("commentCount")]
		public int commentCount;
	}
}
