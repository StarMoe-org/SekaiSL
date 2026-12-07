using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class SystemResponse
	{
		[global::MessagePack.KeyAttribute("serverDate")]
		public long serverDate;

		[global::MessagePack.KeyAttribute("profile")]
		public string profile;

		[global::MessagePack.KeyAttribute("fixedFlg")]
		public bool fixedFlg;

		[global::MessagePack.KeyAttribute("timezone")]
		public string timezone;
	}
}
