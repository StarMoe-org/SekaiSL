using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPreliminaryTournamentLiveClearResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("scoreRank")]
		public string scoreRank;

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

		[global::MessagePack.KeyAttribute("preliminaryTournamentId")]
		public int preliminaryTournamentId;
	}
}
