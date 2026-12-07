using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveChannelRequest
	{
		[global::MessagePack.KeyAttribute("memberCount")]
		public int memberCount;
	}
}
