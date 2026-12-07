using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserTopic
	{
		public const string TOPIC_STATUS_CAN_NOT_READ = "can_not_read";

		public const string TOPIC_STATUS_UNREAD = "unread";

		public const string TOPIC_STATUS_ALREADY_READY = "already_read";

		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("topicId")]
		public int topicId;

		[global::MessagePack.KeyAttribute("topicStatus")]
		public string topicStatus;
	}
}
