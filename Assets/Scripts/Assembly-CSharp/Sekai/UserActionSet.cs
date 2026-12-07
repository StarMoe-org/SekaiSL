using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserActionSet
	{
		public const string ACTION_SET_STATUS_UNREAD = "unread";

		public const string ACTION_SET_STATUS_ALREADY_READ = "already_read";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("status")]
		public string status;

		public UserActionSet(int id, string status)
		{
			this.status = status;
			this.id = id;
		}

		public UserActionSet()
		{
		}
	}
}
