using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PrivateRoomNumberRequest
	{
		[global::MessagePack.KeyAttribute("privateRoomType")]
		public string privateRoomType;

		[global::MessagePack.KeyAttribute("liveRuleType")]
		public string liveRuleType;
	}
}
