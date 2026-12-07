using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugRaiseUserRankRequest
	{
		[global::MessagePack.KeyAttribute("rank")]
		public int rank;
	}
}
