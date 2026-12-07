using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAuth
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("credential")]
		public string credential;

		[global::MessagePack.KeyAttribute("deviceId")]
		public string deviceId;
	}
}
