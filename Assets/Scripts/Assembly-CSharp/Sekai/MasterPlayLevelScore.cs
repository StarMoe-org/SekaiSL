using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPlayLevelScore
	{
		[global::MessagePack.KeyAttribute("liveType")]
		public string liveType;

		[global::MessagePack.KeyAttribute("playLevel")]
		public int playLevel;

		[global::MessagePack.KeyAttribute("s")]
		public int s;

		[global::MessagePack.KeyAttribute("a")]
		public int a;

		[global::MessagePack.KeyAttribute("b")]
		public int b;

		[global::MessagePack.KeyAttribute("c")]
		public int c;
	}
}
