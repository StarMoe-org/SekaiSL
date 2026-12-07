using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAutoLive
	{
		[global::MessagePack.KeyAttribute("count")]
		public int count;
	}
}
