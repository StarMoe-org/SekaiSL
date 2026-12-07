using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAuthRequest
	{
		[global::MessagePack.KeyAttribute("credential")]
		public string credential;

		[global::MessagePack.KeyAttribute("deviceId")]
		public string deviceId;

		[global::MessagePack.KeyAttribute("authTriggerType")]
		public string authTriggerType;
	}
}
