using System.Collections.Generic;
using CP;
using MessagePack;
using Sekai.ApiData;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMultiLiveClearResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("scoreRank")]
		public string scoreRank;

		[global::MessagePack.KeyAttribute("multiScoreRank")]
		public string multiScoreRank;

		[global::MessagePack.KeyAttribute("totalScore")]
		public int totalScore;

		[global::MessagePack.KeyAttribute("user1")]
		public UserMultiLiveClearScoreResponse user1;

		[global::MessagePack.KeyAttribute("user2")]
		public UserMultiLiveClearScoreResponse user2;

		[global::MessagePack.KeyAttribute("user3")]
		public UserMultiLiveClearScoreResponse user3;

		[global::MessagePack.KeyAttribute("user4")]
		public UserMultiLiveClearScoreResponse user4;

		[global::MessagePack.KeyAttribute("user5")]
		public UserMultiLiveClearScoreResponse user5;

		[global::MessagePack.KeyAttribute("userExpResult")]
		public UpdateExpResult userExpResult;

		[global::MessagePack.KeyAttribute("deckCardExpResults")]
		public DeckCardUpdateExpResult[] deckCardExpResults;

		[global::MessagePack.KeyAttribute("unitExpResults")]
		public UnitUpdateExpResult[] unitExpResults;

		[global::MessagePack.KeyAttribute("userDeck")]
		public UserDeck userDeck;

		[global::MessagePack.KeyAttribute("userMusicAchievements")]
		public UserMusicAchievement[] userMusicAchievements;

		[global::MessagePack.KeyAttribute("scoreRankRewards")]
		public UserResource[] scoreRankRewards;

		[global::MessagePack.KeyAttribute("superFeverRewards")]
		public UserResource[] superFeverRewards;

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

		[global::MessagePack.KeyAttribute("isNuisance")]
		public bool isNuisance;

		[global::MessagePack.KeyAttribute("activeUserIds")]
		public global::System.Collections.Generic.List<long> activeUserIds;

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

		[global::MessagePack.IgnoreMemberAttribute]
		public ScoreRankType ScoreRank => global::CP.TextUtility.StringToEnum(scoreRank, ScoreRankType.rank_d);

		[global::MessagePack.IgnoreMemberAttribute]
		public ScoreRankType MultiScoreRank => global::CP.TextUtility.StringToEnum(multiScoreRank, ScoreRankType.rank_d);
	}
}
