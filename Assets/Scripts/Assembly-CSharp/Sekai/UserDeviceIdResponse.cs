using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserDeviceIdResponse
	{
		[global::MessagePack.KeyAttribute("deviceId")]
		public string deviceId;
	}
}
