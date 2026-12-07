using MessagePack;
using Sekai.ApiData;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserLiveClearResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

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

		[global::MessagePack.KeyAttribute("userExpResult")]
		public UpdateExpResult userExpResult;

		[global::MessagePack.KeyAttribute("deckCardExpResults")]
		public DeckCardUpdateExpResult[] deckCardExpResults;

		[global::MessagePack.KeyAttribute("unitExpResults")]
		public UnitUpdateExpResult[] unitExpResults;

		[global::MessagePack.KeyAttribute("userDeck")]
		public UserDeck userDeck;

		[global::MessagePack.KeyAttribute("scoreRankRewards")]
		public UserResource[] scoreRankRewards;

		[global::MessagePack.KeyAttribute("playerRankRewards")]
		public UserResource[] playerRankRewards;

		[global::MessagePack.KeyAttribute("limitedTermScoreRankRewards")]
		public LimitedTermScoreRankRewardResult[] limitedTermScoreRankRewards;

		[global::MessagePack.KeyAttribute("boost")]
		public MasterBoost boost;

		[global::MessagePack.KeyAttribute("beforeEventPoint")]
		public int beforeEventPoint;

		[global::MessagePack.KeyAttribute("afterEventPoint")]
		public int afterEventPoint;

		[global::MessagePack.KeyAttribute("beforeEventItemQuantity")]
		public int beforeEventItemQuantity;

		[global::MessagePack.KeyAttribute("afterEventItemQuantity")]
		public int afterEventItemQuantity;

		[global::MessagePack.KeyAttribute("beforeWorldBloomChapterPoint")]
		public int beforeWorldBloomChapterPoint;

		[global::MessagePack.KeyAttribute("afterWorldBloomChapterPoint")]
		public int afterWorldBloomChapterPoint;

		[global::MessagePack.KeyAttribute("worldBloomChapterNo")]
		public int? worldBloomChapterNo;

		[global::MessagePack.KeyAttribute("bondsUpdateExpResults")]
		public UserBondsUpdateExpResult[] bondsUpdateExpResults;

		[global::MessagePack.KeyAttribute("userEventDeviceTransferRestrict")]
		public UserRestrictInfo userEventDeviceTransferRestrict;

		[global::MessagePack.KeyAttribute("userLivePoint")]
		public UserLivePoint userLivePoint;

		[global::MessagePack.KeyAttribute("isEventMaintenance")]
		public bool isEventMaintenance;

		[global::MessagePack.KeyAttribute("isInBreakTime")]
		public bool isInBreakTime;

		[global::MessagePack.KeyAttribute("customMusicScoreLiveResult")]
		public global::Sekai.ApiData.CustomMusicScoreLiveResultResponse customMusicScoreLiveResult;
	}
}
