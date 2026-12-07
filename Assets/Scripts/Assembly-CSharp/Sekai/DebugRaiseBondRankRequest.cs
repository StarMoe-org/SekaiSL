using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugRaiseBondRankRequest
	{
		[global::MessagePack.KeyAttribute("bondsGroupId")]
		public int bondsGroupId;

		[global::MessagePack.KeyAttribute("rank")]
		public int rank;
	}
}
