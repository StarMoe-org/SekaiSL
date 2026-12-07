using MessagePack;
using Sekai.CustomProfile;
using Sekai.StoryFavorite;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GetAnotherProfileResponse
	{
		[global::MessagePack.KeyAttribute("user")]
		public AnotherUser user;

		[global::MessagePack.KeyAttribute("userProfile")]
		public UserProfile userProfile;

		[global::MessagePack.KeyAttribute("userDeck")]
		public UserDeck userDeck;

		[global::MessagePack.KeyAttribute("userCards")]
		public AnotherUserCard[] userCards;

		[global::MessagePack.KeyAttribute("userCharacters")]
		public AnotherUserCharacter[] userCharacters;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloResult")]
		public UserChallengeLiveSoloResult userChallengeLiveSoloResult;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloStages")]
		public AnotherUserChallengeLiveSoloStage[] userChallengeLiveSoloStages;

		[global::MessagePack.KeyAttribute("userMusicDifficultyClearCount")]
		public AnotherUserMusicDifficultyClearCount[] userMusicDifficultyClearCount;

		[global::MessagePack.KeyAttribute("userCustomProfileCards")]
		public global::Sekai.CustomProfile.UserCustomProfileCard[] userCustomProfileCards;

		[global::MessagePack.KeyAttribute("userProfileHonors")]
		public UserProfileHonor[] userProfileHonors;

		[global::MessagePack.KeyAttribute("userHonors")]
		public UserHonor[] userHonors;

		[global::MessagePack.KeyAttribute("userBondsHonors")]
		public UserBondsHonor[] userBondsHonors;

		[global::MessagePack.KeyAttribute("userStoryFavorites")]
		public global::Sekai.StoryFavorite.UserStoryFavorite[] userStoryFavorites;

		[global::MessagePack.KeyAttribute("userConfig")]
		public AnotherUserConfig userConfig;

		[global::MessagePack.KeyAttribute("userMultiLiveTopScoreCount")]
		public AnotherUserMultiLiveTopScoreCount userMultiLiveTopScoreCount;

		[global::MessagePack.KeyAttribute("totalPower")]
		public AnotherTotalPower totalPower;

		[global::MessagePack.KeyAttribute("userHonorMissions")]
		public UserHonorMission[] userHonorMissions;

		[global::MessagePack.KeyAttribute("isMysekaiOwnerAcceptVisit")]
		public bool isMysekaiOwnerAcceptVisit;
	}
}
