using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AnotherUserMultiLiveTopScoreCount
	{
		[global::MessagePack.KeyAttribute("mvp")]
		public int mvp;

		[global::MessagePack.KeyAttribute("superStar")]
		public int superStar;
	}
}
