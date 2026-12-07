using MessagePack;

namespace Sekai.APIData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserRetrySoloLiveRequest
	{
		[global::MessagePack.KeyAttribute("score")]
		public int score;

		[global::MessagePack.KeyAttribute("perfectCount")]
		public int perfectCount;

		[global::MessagePack.KeyAttribute("greatCount")]
		public int greatCount;

		[global::MessagePack.KeyAttribute("goodCount")]
		public int goodCount;

		[global::MessagePack.KeyAttribute("badCount")]
		public int badCount;

		[global::MessagePack.KeyAttribute("missCount")]
		public int missCount;

		[global::MessagePack.KeyAttribute("maxCombo")]
		public int maxCombo;

		[global::MessagePack.KeyAttribute("life")]
		public int life;

		[global::MessagePack.KeyAttribute("tapCount")]
		public int tapCount;
	}
}
