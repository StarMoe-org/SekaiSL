using MessagePack;
using Sekai.CustomProfile;
using Sekai.StoryFavorite;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GetUserProfileResponse
	{
		[global::MessagePack.KeyAttribute("user")]
		public UserData user;

		[global::MessagePack.KeyAttribute("userProfile")]
		public UserProfile userProfile;

		[global::MessagePack.KeyAttribute("userDecks")]
		public UserDeck[] userDecks;

		[global::MessagePack.KeyAttribute("userCards")]
		public UserCard[] userCards;

		[global::MessagePack.KeyAttribute("userMusics")]
		public UserMusic[] userMusics;

		[global::MessagePack.KeyAttribute("userMusicResults")]
		public UserMusicResult[] userMusicResults;

		[global::MessagePack.KeyAttribute("userCharacters")]
		public UserCharacter[] userCharacters;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloResults")]
		public UserChallengeLiveSoloResult[] userChallengeLiveSoloResults;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloStages")]
		public UserChallengeLiveSoloStage[] userChallengeLiveSoloStages;

		[global::MessagePack.KeyAttribute("userAreaItems")]
		public UserAreaItem[] userAreaItems;

		[global::MessagePack.KeyAttribute("userHonors")]
		public UserHonor[] userHonors;

		[global::MessagePack.KeyAttribute("userStoryFavorites")]
		public global::Sekai.StoryFavorite.UserStoryFavorite[] userStoryFavorites;

		[global::MessagePack.KeyAttribute("userCustomProfileCards")]
		public global::Sekai.CustomProfile.UserCustomProfileCard[] userCustomProfileCards;

		[global::MessagePack.KeyAttribute("userProfileHonors")]
		public UserProfileHonor[] userProfileHonors;

		[global::MessagePack.KeyAttribute("userBondsHonors")]
		public UserBondsHonor[] userBondsHonors;

		[global::MessagePack.KeyAttribute("userConfig")]
		public UserConfig userConfig;
	}
}
