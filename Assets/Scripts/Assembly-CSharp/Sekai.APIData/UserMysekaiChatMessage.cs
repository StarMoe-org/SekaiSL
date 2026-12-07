using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiChatMessage
	{
		[global::MessagePack.KeyAttribute("postedUserId")]
		public long postedUserId;

		[global::MessagePack.KeyAttribute("postedUserName")]
		public string postedUserName;

		[global::MessagePack.KeyAttribute("postedMessage")]
		public string postedMessage;

		[global::MessagePack.KeyAttribute("postedAt")]
		public long postedAt;
	}
}
