using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMultiLiveClearScoreResponse
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("musicDifficultyId")]
		public int musicDifficultyId;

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

		[global::MessagePack.KeyAttribute("highScoreFlg")]
		public bool highScoreFlg;

		[global::MessagePack.KeyAttribute("fullComboFlg")]
		public bool fullComboFlg;

		[global::MessagePack.KeyAttribute("fullPerfectFlg")]
		public bool fullPerfectFlg;

		[global::MessagePack.KeyAttribute("mvpFlg")]
		public bool mvpFlg;

		[global::MessagePack.KeyAttribute("superStarFlg")]
		public bool superStarFlg;

		[global::MessagePack.KeyAttribute("clearType")]
		public string clearType = string.Empty;

		[global::MessagePack.IgnoreMemberAttribute]
		public LiveClearType ClearType => clearType.TryGetEnum(LiveClearType.clear);
	}
}
