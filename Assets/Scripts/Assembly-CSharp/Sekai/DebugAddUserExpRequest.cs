using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugAddUserExpRequest
	{
		[global::MessagePack.KeyAttribute("exp")]
		public int exp;
	}
}
