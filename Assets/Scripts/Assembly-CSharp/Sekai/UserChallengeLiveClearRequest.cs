using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveClearRequest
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

		[global::MessagePack.IgnoreMemberAttribute]
		public int fastCount;

		[global::MessagePack.IgnoreMemberAttribute]
		public int lateCount;

		[global::MessagePack.IgnoreMemberAttribute]
		public int flickCount;

		[global::MessagePack.KeyAttribute("life")]
		public int life;

		[global::MessagePack.KeyAttribute("tapCount")]
		public int tapCount;

		[global::MessagePack.KeyAttribute("continueCount")]
		public int continueCount;

		[global::MessagePack.KeyAttribute("musicCategoryName")]
		public string musicCategoryName = string.Empty;

		[global::MessagePack.KeyAttribute("isMirrored")]
		public bool isMirrored;
	}
}
