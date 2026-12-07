using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveClearResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("scoreRank")]
		public string scoreRank;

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

		[global::MessagePack.KeyAttribute("bondsUpdateExpResults")]
		public UserBondsUpdateExpResult[] bondsExpResults;

		[global::MessagePack.KeyAttribute("scoreRankRewards")]
		public UserResource[] scoreRankRewards;

		[global::MessagePack.KeyAttribute("limitedTermScoreRankRewards")]
		public LimitedTermScoreRankRewardResult[] limitedTermScoreRankRewards;

		[global::MessagePack.KeyAttribute("playerRankRewards")]
		public UserResource[] playerRankRewards;

		[global::MessagePack.KeyAttribute("userChallengeLiveStageResult")]
		public UserChallengeLiveStageResult userChallengeLiveStageResult;

		[global::MessagePack.KeyAttribute("userChallengeLiveHighScoreResult")]
		public UserChallengeLiveHighScoreResult userChallengeLiveHighScoreResult;

		[global::MessagePack.KeyAttribute("musicAchievementRewards")]
		public UserResource[] musicAchievementRewards;

		[global::MessagePack.KeyAttribute("isActiveColorfulPass")]
		public bool isActiveColorfulPass;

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

		[global::MessagePack.KeyAttribute("challengeLivePlayDayRewardStatus")]
		public string challengeLivePlayDayRewardStatus;

		[global::MessagePack.KeyAttribute("challengeLivePlayDays")]
		public int challengeLivePlayDays;

		[global::MessagePack.KeyAttribute("challengeLivePlayDayRewards")]
		public UserResource[] challengeLivePlayDayRewards;

		[global::MessagePack.KeyAttribute("userEventDeviceTransferRestrict")]
		public UserRestrictInfo userEventDeviceTransferRestrict;

		[global::MessagePack.KeyAttribute("userLivePoint")]
		public UserLivePoint userLivePoint;

		[global::MessagePack.KeyAttribute("isEventMaintenance")]
		public bool isEventMaintenance;

		[global::MessagePack.IgnoreMemberAttribute]
		public ScoreRankType ScoreRank => global::CP.TextUtility.StringToEnum(scoreRank, ScoreRankType.rank_d);

		
	}
}
