using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPreliminaryTournamentLiveResult
	{
		[global::MessagePack.KeyAttribute("preliminaryTournamentMusicId")]
		public int preliminaryTournamentMusicId;

		[global::MessagePack.KeyAttribute("preliminaryTournamentId")]
		public int preliminaryTournamentId;

		[global::MessagePack.KeyAttribute("score")]
		public int score;

		[global::MessagePack.KeyAttribute("scoreRank")]
		public string scoreRank;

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

		[global::MessagePack.KeyAttribute("comboCount")]
		public int comboCount;

		[global::MessagePack.KeyAttribute("scoreUpdatedAt")]
		public long scoreUpdatedAt;
	}
}
