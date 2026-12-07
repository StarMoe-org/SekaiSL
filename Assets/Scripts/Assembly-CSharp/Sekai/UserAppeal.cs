using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAppeal
	{
		[global::MessagePack.KeyAttribute("appealId")]
		public int appealId;

		[global::MessagePack.KeyAttribute("lastReadAt")]
		public ulong lastReadAt;
	}
}
