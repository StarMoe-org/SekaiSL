using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBlockData
	{
		[global::MessagePack.KeyAttribute("opponentUserId")]
		public long opponentUserId;

		[global::MessagePack.KeyAttribute("blockStatus")]
		public string blockStatus;

		[global::MessagePack.KeyAttribute("opponentUserFriendProfile")]
		public UserFriendProfile opponentUserFriendProfile;

		[global::MessagePack.IgnoreMemberAttribute]
		public BlockStatus BlockStatus
		{
			get
			{
				BlockStatus result;
				return global::System.Enum.TryParse<BlockStatus>(blockStatus, out result) ? result : BlockStatus.none;
			}
		}
	}
}
