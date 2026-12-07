using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAPIRequest
	{
		[global::MessagePack.KeyAttribute("platform")]
		public string platform;

		[global::MessagePack.KeyAttribute("deviceModel")]
		public string deviceModel;

		[global::MessagePack.KeyAttribute("operatingSystem")]
		public string operatingSystem;
	}
}
