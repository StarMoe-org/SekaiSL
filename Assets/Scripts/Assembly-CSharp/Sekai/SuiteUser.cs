using System;
using System.Collections.Generic;
using MessagePack;
using Sekai.ApiData;

using Sekai.CustomProfile;


using Sekai.StoryFavorite;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class SuiteUser
	{
		[global::MessagePack.KeyAttribute("userRegistration")]
		public UserRegistration userRegistration;

		[global::MessagePack.KeyAttribute("userGamedata")]
		public UserGamedata userGamedata;

		[global::MessagePack.KeyAttribute("userChargedCurrency")]
		public ChargedCurrency userChargedCurrency;

		

		[global::MessagePack.KeyAttribute("refreshableTypes")]
		public string[] refreshableTypes;

		[global::MessagePack.KeyAttribute("userTutorial")]
		public UserTutorial userTutorial;

		[global::MessagePack.KeyAttribute("userConfig")]
		public UserConfig userConfig;

		[global::MessagePack.KeyAttribute("userAreas")]
		public UserArea[] userAreas;

		[global::MessagePack.KeyAttribute("userCards")]
		public UserCard[] userCards;

		[global::MessagePack.KeyAttribute("userBonds")]
		public UserBonds[] userBonds;

		[global::MessagePack.KeyAttribute("userDecks")]
		public UserDeck[] userDecks;

		[global::MessagePack.KeyAttribute("userMusics")]
		public UserMusic[] userMusics;

		[global::MessagePack.KeyAttribute("userMusicVocals")]
		public global::System.Collections.Generic.List<global::Sekai.UserMusicVocal> userMusicVocals;

		[global::MessagePack.KeyAttribute("userMusicResults")]
		public UserMusicResult[] userMusicResults;

		[global::MessagePack.KeyAttribute("userShops")]
		public UserShop[] userShops;

		[global::MessagePack.KeyAttribute("userPracticeTickets")]
		public UserPracticeTicket[] userPracticeTickets;

		[global::MessagePack.KeyAttribute("userSkillPracticeTickets")]
		public UserSkillPracticeTicket[] userSkillPracticeTickets;

		[global::MessagePack.KeyAttribute("userMaterials")]
		public UserMaterial[] userMaterials;

		[global::MessagePack.KeyAttribute("userVirtualItems")]
		public global::Sekai.ApiData.UserVirtualItem[] userVirtualItems;

		[global::MessagePack.KeyAttribute("userVirtualLiveTotalCheerPointRewards")]
		public global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[] userVirtualLiveTotalCheerPointRewards;

		[global::MessagePack.KeyAttribute("userGachas")]
		public UserGacha[] userGachas;

		[global::MessagePack.KeyAttribute("userGachaBonusPoints")]
		public UserGachaBonusPoint[] userGachaBonusPoints;

		[global::MessagePack.KeyAttribute("userUnitEpisodeStatuses")]
		public UserEpisodeStatus[] userUnitEpisodeStatuses;

		[global::MessagePack.KeyAttribute("userSpecialEpisodeStatuses")]
		public UserEpisodeStatus[] userSpecialEpisodeStatuses;

		[global::MessagePack.KeyAttribute("userCharacterProfileEpisodeStatuses")]
		public UserEpisodeStatus[] userCharacterProfileEpisodeStatuses;

		[global::MessagePack.KeyAttribute("userUnits")]
		public UserUnit[] userUnits;

		[global::MessagePack.KeyAttribute("userPresents")]
		public global::System.Collections.Generic.List<global::Sekai.UserPresentData> userPresents;

		[global::MessagePack.KeyAttribute("userCostume3dStatuses")]
		public UserCostume3DStatus[] userCostume3dStatuses;

		[global::MessagePack.KeyAttribute("userCostume3dShopItems")]
		public UserCostume3DShopItem[] userCostume3dShopItems;

		[global::MessagePack.KeyAttribute("userCharacterCostume3ds")]
		public UserCharacterCostume3D[] userCharacterCostume3ds;

		[global::MessagePack.KeyAttribute("unreadUserTopics")]
		public UserTopic[] unreadUserTopics;

		[global::MessagePack.KeyAttribute("userHomeBanners")]
		public UserHomeBanner[] userHomeBanners;

		[global::MessagePack.KeyAttribute("userMaterialExchanges")]
		public UserMaterialExchange[] userMaterialExchanges;

		[global::MessagePack.KeyAttribute("userGachaCeilExchanges")]
		public UserGachaCeilExchange[] userGachaCeilExchanges;

		[global::MessagePack.KeyAttribute("userGachaCeilItems")]
		public UserGachaCeilItem[] userGachaCeilItems;

		[global::MessagePack.KeyAttribute("userGachaCeilExchangeSubstituteCosts")]
		public UserGachaCeilExchangeSubstituteCost[] userGachaCeilExchangeSubstituteCosts;

		[global::MessagePack.KeyAttribute("userBoostItems")]
		public UserBoostItem[] userBoostItems;

		[global::MessagePack.KeyAttribute("userStamps")]
		public UserStamp[] userStamps;

		[global::MessagePack.KeyAttribute("userStampFavoriteTabs")]
		public UserStampFavoriteTabs[] UserStampFavoriteTabs;

		[global::MessagePack.KeyAttribute("userStampFavorites")]
		public UserStampFavorite[] userStampFavorites;

		[global::MessagePack.KeyAttribute("userCharacters")]
		public UserCharacter[] userCharacters;

		[global::MessagePack.KeyAttribute("userCharacterMissionV2s")]
		public UserCharacterMissionV2[] userCharacterMissions;

		[global::MessagePack.KeyAttribute("userCharacterMissionV2Statuses")]
		public UserCharacterMissionV2Status[] userCharacterMissionStatuses;

		[global::MessagePack.KeyAttribute("userMissionStatuses")]
		public UserMissionStatus[] userMissionStatuses;

		[global::MessagePack.KeyAttribute("userNormalMissions")]
		public UserNormalMission[] userNormalMissions;

		[global::MessagePack.KeyAttribute("userBeginnerMissions")]
		public UserBeginnerMission[] userBeginnerMissions;

		[global::MessagePack.KeyAttribute("userBeginnerMissionV2s")]
		public UserBeginnerMissionV2[] userBeginnerMissionV2s;

		[global::MessagePack.KeyAttribute("userLiveMissions")]
		public UserLiveMission[] userLiveMissions;

		[global::MessagePack.KeyAttribute("userEventMissions")]
		public UserEventMission[] userEventMissions;

		[global::MessagePack.KeyAttribute("userFixCostumes")]
		public UserFixCostume[] userFixCostumes;

		[global::MessagePack.KeyAttribute("userHonors")]
		public UserHonor[] userHonors;

		[global::MessagePack.KeyAttribute("userHonorMissions")]
		public UserHonorMission[] userHonorMissions;

		[global::MessagePack.KeyAttribute("userProfileHonors")]
		public UserProfileHonor[] userProfileHonors;

		[global::MessagePack.KeyAttribute("userProfile")]
		public UserProfile userProfile;

		[global::MessagePack.KeyAttribute("userChallengeLivePlayStatuses")]
		public UserChallengeLivePlayStatus[] userChallengeLivePlayStatuses;

		[global::MessagePack.KeyAttribute("userChallengeLivePlayDay")]
		public UserChallengeLivePlayDay userChallengeLivePlayDay;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloDecks")]
		public UserChallengeLiveSoloDeck[] userChallengeLiveSoloDecks;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloResults")]
		public UserChallengeLiveSoloResult[] userChallengeLiveSoloResults;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloStages")]
		public UserChallengeLiveSoloStage[] userChallengeLiveSoloStages;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloHighScoreRewards")]
		public UserChallengeLiveHighScoreReward[] userChallengeLiveSoloHighScoreRewards;

		[global::MessagePack.KeyAttribute("userCharacterLiveUsageCounts")]
		public UserCharacterLiveUsageCount[] userCharacterLiveUsageCounts;

		[global::MessagePack.KeyAttribute("userOneTimeBehaviors")]
		public UserOneTimeBehavior[] userOneTimeBehaviors;

		[global::MessagePack.KeyAttribute("userInformations")]
		[global::System.ObsoleteAttribute("GetUserInformationAPIのレスポンスかNewsUtility.ValidateDataを使用してください。")]
		public UserNews[] userNews;

		[global::MessagePack.KeyAttribute("userVirtualShops")]
		public UserVirtualShop[] userVirtualShops;

		[global::MessagePack.KeyAttribute("userVirtualLiveScheduleStatuses")]
		public UserVirtualLiveScheduleStatus[] userVirtualLiveScheduleStatuses;

		[global::MessagePack.KeyAttribute("userVirtualLiveBeginnerScheduleStatuses")]
		public UserVirtualLiveBeginnerScheduleStatus[] userVirtualLiveBeginnerScheduleStatuses;

		[global::MessagePack.KeyAttribute("userArchiveVirtualLiveStatuses")]
		public UserArchiveVirtualLiveStatus[] userArchiveVirtualLiveStatuses;

		[global::MessagePack.KeyAttribute("userVirtualLiveRewards")]
		public UserVirtualLiveReward[] userVirtualLiveRewards;

		[global::MessagePack.KeyAttribute("userPanelMissionCampaigns")]
		public UserPanelMissionCampaign[] userPanelMissionCampaigns;

		[global::MessagePack.KeyAttribute("userPanelMissions")]
		public UserPanelMission[] userPanelMissions;

		[global::MessagePack.KeyAttribute("userPanelMissionSheets")]
		public UserPanelMissionSheet[] userPanelMissionSheets;

		[global::MessagePack.KeyAttribute("userPanelMissionAchievedElements")]
		public UserPanelMissionAchievedElement[] userPanelMissionAchievedElements;

		[global::MessagePack.KeyAttribute("userAvatar")]
		public UserAvatar userAvatar;

		[global::MessagePack.KeyAttribute("userAvatarAccessories")]
		public UserAvatarAccessory[] userAvatarAccessories;

		[global::MessagePack.KeyAttribute("userAvatarCostumes")]
		public UserAvatarCostume[] userAvatarCostumes;

		[global::MessagePack.KeyAttribute("userAvatarSkinColors")]
		public UserAvatarSkinColor[] userAvatarSkinColors;

		[global::MessagePack.KeyAttribute("userAvatarCoordinates")]
		public UserAvatarCoordinate[] userAvatarCoordinates;

		[global::MessagePack.KeyAttribute("userAvatarMotions")]
		public UserAvatarMotion[] userAvatarMotions;

		[global::MessagePack.KeyAttribute("userAvatarMotionFavorites")]
		public UserAvatarMotionFavorite[] userAvatarMotionFavorites;

		[global::MessagePack.KeyAttribute("userPenlights")]
		public UserPenlight[] userPenlights;

		[global::MessagePack.KeyAttribute("userLoginBonuses")]
		public UserLoginBonus[] userLoginBonuses;

		[global::MessagePack.KeyAttribute("userGachaTickets")]
		public UserGachaTicket[] userGachaTickets;

		[global::MessagePack.KeyAttribute("userReleaseConditions")]
		public UserReleaseCondition[] userReleaseConditions;

		[global::MessagePack.KeyAttribute("newReleaseConditions")]
		public UserReleaseCondition[] newReleaseConditions;

		[global::MessagePack.KeyAttribute("userPlatformInheritIos")]
		public UserPlatformInherit userPlatformInheritIos;

		[global::MessagePack.KeyAttribute("userPlatformInheritAndroid")]
		public UserPlatformInherit userPlatformInheritAndroid;

		[global::MessagePack.KeyAttribute("userInherit")]
		public UserInherit userInherit;

		[global::MessagePack.KeyAttribute("userEvents")]
		public UserEvent[] userEvents;

		[global::MessagePack.KeyAttribute("userEventItems")]
		public UserEventItem[] userEventItems;

		[global::MessagePack.KeyAttribute("userEventEpisodeStatuses")]
		public UserEventEpisodeStatus[] userEventEpisodeStatuses;

		[global::MessagePack.KeyAttribute("userEventExchanges")]
		public UserEventExchange[] userEventExchanges;

		[global::MessagePack.KeyAttribute("userEventBreakTime")]
		public UserEventBreakTime userEventBreakTime;

		[global::MessagePack.KeyAttribute("userMultiLivePenalty")]
		public UserMultiLivePenalty userMultiLivePenalty;

		

		[global::MessagePack.KeyAttribute("userBillingRefunds")]
		public global::System.Collections.Generic.List<global::Sekai.UserBillingRefund> userBillingRefunds;

		[global::MessagePack.KeyAttribute("userAutoLive")]
		public UserAutoLive userAutoLive;

		[global::MessagePack.KeyAttribute("now")]
		public long now;

		[global::MessagePack.KeyAttribute("userArchiveEventEpisodeStatuses")]
		public UserArchiveEventEpisodeStatus[] userArchiveEventEpisodeStatuses;

		[global::MessagePack.KeyAttribute("userFriends")]
		public UserFriend[] userFriends;

		

		

		

		[global::MessagePack.KeyAttribute("userGachaWishes")]
		public UserGachaWish[] userGachaWishes;

		[global::MessagePack.KeyAttribute("userBoostGranteds")]
		public UserBoostGranted[] userBoostGranteds;

		[global::MessagePack.KeyAttribute("userBoostReceivables")]
		public UserBoostReceivables[] userBoostReceivables;

		[global::MessagePack.KeyAttribute("userBoostReceived")]
		public UserBoostReceived userBoostReceived;

		[global::MessagePack.KeyAttribute("userMusicAchievements")]
		public UserMusicAchievement[] userMusicAchievements;

		[global::MessagePack.KeyAttribute("userViewableAppeal")]
		public ViewableAppeal viewableAppeal;

		[global::MessagePack.KeyAttribute("userCustomProfiles")]
		public global::Sekai.CustomProfile.UserCustomProfile[] userCustomProfiles;

		[global::MessagePack.KeyAttribute("userCustomProfileCards")]
		public global::Sekai.CustomProfile.UserCustomProfileCard[] userCustomProfileCards;

		[global::MessagePack.KeyAttribute("userCustomProfileResources")]
		public global::Sekai.CustomProfile.UserCustomProfileResource[] userCustomProfileResources;

		[global::MessagePack.KeyAttribute("userCustomProfileResourceUsages")]
		public global::Sekai.CustomProfile.UserCustomProfileResourceUsages[] userCustomProfileResourceUsages;

		[global::MessagePack.KeyAttribute("userVirtualLiveTickets")]
		public UserStreamingLiveTicket[] userStreamingLiveTickets;

		[global::MessagePack.KeyAttribute("userUsedVirtualLiveTickets")]
		public UserUsedStreamingLiveTickets[] userUsedStreamingLiveTickets;

		[global::MessagePack.KeyAttribute("userVirtualLivePamphlets")]
		public UserVirtualLivePamphlet[] userVirtualLivePamphlets;

		[global::MessagePack.KeyAttribute("userUnprocessedOrders")]
		public UserUnprocessedOrder[] userUnprocessedOrders;

		[global::MessagePack.KeyAttribute("userCustomProfileGachas")]
		public UserCustomProfileGacha[] userCustomProfileGachas;

		[global::MessagePack.KeyAttribute("userFriendInvitationCampaigns")]
		public UserFriendInvitationCampaign[] userFriendInvitationCampaigns;

		[global::MessagePack.KeyAttribute("userFriendInvitationCampaignMissionRewardCounts")]
		public UserFriendInvitationCampaignMissionRewardCounts[] userFriendInvitationCampaignMissionRewardCounts;

		

		[global::MessagePack.KeyAttribute("userBondsHonors")]
		public UserBondsHonor[] userBondsHonors;

		[global::MessagePack.KeyAttribute("userBondsHonorWords")]
		public UserBondsHonorWord[] userBondsHonorWords;

		[global::MessagePack.KeyAttribute("userHonorBackgrounds")]
		public global::Sekai.ApiData.UserHonorBackground[] userHonorBackgrounds;

		[global::MessagePack.KeyAttribute("userHonorWords")]
		public global::Sekai.ApiData.UserHonorWord[] userHonorWords;

		[global::MessagePack.KeyAttribute("userPreliminaryTournamentLiveResults")]
		public UserPreliminaryTournamentLiveResult[] userPreliminaryTournamentLiveResults;

		[global::MessagePack.KeyAttribute("userRankMatchSeasons")]
		public UserRankMatchSeason[] userRankMatchSeasons;

		

		[global::MessagePack.KeyAttribute("userGiftGachaWishes")]
		public UserGiftGachaWish[] userGiftGachaWishes;

		[global::MessagePack.KeyAttribute("userActionSets")]
		public UserActionSet[] userActionSets;

		[global::MessagePack.KeyAttribute("userCategorizedGachaWishes")]
		public UserCategorizedGachaWish[] userCategorizedGachaWishes;

		[global::MessagePack.KeyAttribute("userGachaSelectCharacters")]
		public global::Sekai.ApiData.UserGachaSelectCharacter[] userGachaSelectCharacters;

		[global::MessagePack.KeyAttribute("userBlocks")]
		public UserBlockData[] userBlocks;

		[global::MessagePack.KeyAttribute("userAdRewards")]
		public UserAdReward[] userAdRewards;

		[global::MessagePack.KeyAttribute("userMyLists")]
		public UserMusicMyList[] userMusicMyList;

		[global::MessagePack.KeyAttribute("userGachaFreeResources")]
		public UserGachaFreeResource[] userGachaFreeResources;

		[global::MessagePack.KeyAttribute("userOfflineEvents")]
		public UserOfflineEvent[] userOfflineEvents;

		[global::MessagePack.KeyAttribute("userColorfulPassV2")]
		public UserColorfulPassV2 userColorfulPassV2;

		[global::MessagePack.KeyAttribute("userPaidVirtualLives")]
		public UserPaidVirtualLive userPaidVirtualLives;

		[global::MessagePack.KeyAttribute("userPaidVirtualLiveShopItems")]
		public UserPaidVirtualLiveShopItem userPaidVirtualLiveShopItems;

		[global::MessagePack.KeyAttribute("userPaidVirtualLiveStatuses")]
		public UserPaidVirtualLiveStatus[] userPaidVirtualLiveStatuses;

		[global::MessagePack.KeyAttribute("userStoryFavorites")]
		public global::Sekai.StoryFavorite.UserStoryFavorite[] userStoryFavorites;

		[global::MessagePack.KeyAttribute("userBookmarkedStories")]
		public UserBookmarkedStory[] userBookmarkedStories;

		[global::MessagePack.KeyAttribute("userEventArchiveCompleteReadRewards")]
		public UserEventArchiveCompleteReadReward[] userEventArchiveCompleteReadRewards;

		[global::MessagePack.KeyAttribute("userSerialCodeItems")]
		public global::Sekai.ApiData.UserSerialCodeItem[] userSerialCodeItems;

		[global::MessagePack.KeyAttribute("userMysekaiTreasureBoxes")]
		public global::Sekai.ApiData.UserMysekaiTreasureBox[] userMysekaiTreasureBoxes;

		[global::MessagePack.KeyAttribute("userMysekaiMaterialPossession")]
		public global::Sekai.ApiData.UserMysekaiMaterialPossession userMysekaiMaterialPossession;

		[global::MessagePack.KeyAttribute("userMysekaiMaterials")]
		public global::Sekai.ApiData.UserMysekaiMaterial[] userMysekaiMaterials;

		[global::MessagePack.KeyAttribute("userMysekaiBlueprints")]
		public global::Sekai.ApiData.UserMysekaiBlueprint[] userMysekaiBlueprints;

		[global::MessagePack.KeyAttribute("userMysekaiItems")]
		public global::Sekai.ApiData.UserMysekaiItem[] userMysekaiItems;

		[global::MessagePack.KeyAttribute("userMysekaiTools")]
		public global::Sekai.ApiData.UserMysekaiTool[] userMysekaiTools;

		[global::MessagePack.KeyAttribute("userMysekaiFixtures")]
		public global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures;

		[global::MessagePack.KeyAttribute("userMysekaiColorfulPass")]
		public global::Sekai.ApiData.UserMysekaiColorfulPass userMysekaiColorfulPass;

		[global::MessagePack.KeyAttribute("userMysekaiCanvases")]
		public global::Sekai.ApiData.UserMysekaiCanvas[] userMysekaiCanvases;

		[global::MessagePack.KeyAttribute("userMysekaiHarvestMaps")]
		public global::Sekai.ApiData.UserMysekaiHarvestMap[] userMysekaiHarvestMaps;

		[global::MessagePack.KeyAttribute("userMysekaiGamedata")]
		public global::Sekai.ApiData.UserMysekaiGamedata userMysekaiGamedata;

		[global::MessagePack.KeyAttribute("userMysekaiStamina")]
		public global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina;

		[global::MessagePack.KeyAttribute("userMysekaiSiteHousingLayouts")]
		public global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] userMysekaiSiteHousingLayouts;

		[global::MessagePack.KeyAttribute("userMysekaiGates")]
		public global::Sekai.ApiData.UserMysekaiGate[] userMysekaiGates;

		[global::MessagePack.KeyAttribute("userMysekaiGateSkin")]
		public global::Sekai.ApiData.UserMysekaiGateSkin userMysekaiGateSkin;

		[global::MessagePack.KeyAttribute("userMysekaiGateCharacters")]
		public global::Sekai.ApiData.UserMysekaiGateCharacter[] userMysekaiGateCharacters;

		[global::MessagePack.KeyAttribute("userMysekaiGateCommonInfo")]
		public global::Sekai.ApiData.UserMysekaiGateCommonInfo userMysekaiGateCommonInfo;

		[global::MessagePack.KeyAttribute("userMysekaiMusicRecords")]
		public global::Sekai.ApiData.UserMysekaiMusicRecord[] userMysekaiMusicRecords;

		[global::MessagePack.KeyAttribute("userMysekaiMusicPlayFixtureSettings")]
		public global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[] userMysekaiMusicPlayFixtureSettings;

		[global::MessagePack.KeyAttribute("userMysekaiConvertSlots")]
		public global::Sekai.ApiData.UserMysekaiConvertSlot[] userMysekaiConvertSlots;

		[global::MessagePack.KeyAttribute("userMysekaiConvertItemHistories")]
		public global::Sekai.ApiData.UserMysekaiConvertItemHistory[] userMysekaiConvertItemHistories;

		[global::MessagePack.KeyAttribute("userMysekaiPhenomenas")]
		public global::Sekai.ApiData.UserMysekaiPhenomena[] userMysekaiPhenomenas;

		[global::MessagePack.KeyAttribute("userMysekaiPhotoDecorations")]
		public global::Sekai.ApiData.UserMysekaiPhotoDecoration[] userMysekaiPhotoDecorations;

		[global::MessagePack.KeyAttribute("userMysekaiPhotos")]
		public global::Sekai.ApiData.UserMysekaiPhoto[] userMysekaiPhotos;

		[global::MessagePack.KeyAttribute("userMysekaiSiteHousingPresetSlots")]
		public global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot[] userMysekaiSiteHousingPresetSlots;

		[global::MessagePack.KeyAttribute("userMysekaiNormalMissionSheet")]
		public global::Sekai.ApiData.UserMysekaiNormalMissionSheet userMysekaiNormalMissionSheet;

		[global::MessagePack.KeyAttribute("userMysekaiNormalMissions")]
		public global::Sekai.ApiData.UserMysekaiNormalMission[] userMysekaiNormalMissions;

		[global::MessagePack.KeyAttribute("userMysekaiVisitSetting")]
		public global::Sekai.ApiData.UserMysekaiVisitSetting userMysekaiVisitSetting;

		[global::MessagePack.KeyAttribute("userMysekaiReleaseElements")]
		public global::Sekai.ApiData.UserMysekaiReleaseElement[] userMysekaiReleaseElements;

		[global::MessagePack.KeyAttribute("userMysekaiBlueprintShopItems")]
		public global::Sekai.ApiData.UserMysekaiBlueprintShopItem[] userMysekaiBlueprintShopItems;

		[global::MessagePack.KeyAttribute("userMysekaiShops")]
		public global::Sekai.ApiData.UserMysekaiShop[] userMysekaiShops;

		[global::MessagePack.KeyAttribute("userMysekaiBlueprintLendCraftCounts")]
		public global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount[] userMysekaiBlueprintLendCraftCounts;

		[global::MessagePack.KeyAttribute("userBeginnerMissionBehavior")]
		public UserBeginnerMissionBehavior userBeginnerMissionBehavior;

		[global::MessagePack.KeyAttribute("userWorldBloomSupportDecks")]
		public global::Sekai.ApiData.UserWorldBloomSupportDeck[] userWorldBloomSupportDecks;

		[global::MessagePack.KeyAttribute("userWorldBlooms")]
		public global::Sekai.ApiData.UserWorldBloom[] userWorldBlooms;

		[global::MessagePack.KeyAttribute("userLiveCharacterArchiveVoice")]
		public global::Sekai.ApiData.UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice;

		[global::MessagePack.KeyAttribute("userStoryMission")]
		public UserStoryMission userStoryMission;

		[global::MessagePack.KeyAttribute("userPlatforms")]
		public global::System.Collections.Generic.List<global::Sekai.UserPlatforms> userPlatforms;

		[global::MessagePack.KeyAttribute("userMysekaiFixtureGameCharacterPerformanceBonuses")]
		public global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus[] userMysekaiFixtureGameCharacterPerformanceBonuses;

		[global::MessagePack.KeyAttribute("userMysekaiCharacterTalks")]
		public global::Sekai.ApiData.UserMysekaiCharacterTalk[] userMysekaiCharacterTalks;

		[global::MessagePack.KeyAttribute("userPlayerFrames")]
		public global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames;

		[global::MessagePack.KeyAttribute("userMysekaiHousingCompetitions")]
		public global::Sekai.ApiData.UserMysekaiHousingCompetition[] userMysekaiHousingCompetitions;

		[global::MessagePack.KeyAttribute("userBirthdayParties")]
		public global::Sekai.ApiData.UserBirthdayParty[] userBirthdayParties;

		[global::MessagePack.KeyAttribute("userMysekaiSystemFixtureActions")]
		public global::Sekai.ApiData.UserMysekaiSystemFixtureAction[] userMysekaiSystemFixtureActions;

		[global::MessagePack.KeyAttribute("userVirtualLiveTransitionItems")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem> userVirtualLiveTransitionItems;

		[global::MessagePack.KeyAttribute("userCustomMusicScorePublisheds")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> userCustomMusicScorePublisheds;

		[global::MessagePack.KeyAttribute("userCustomMusicScoreBookmarks")]
		public global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse userCustomMusicScoreBookmarks;

		[global::MessagePack.KeyAttribute("userRateChoiceGachaWishes")]
		public global::Sekai.ApiData.UserRateChoiceGachaWish[] userRateChoiceGachaWishes;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ServerDateTime => TimeUtility.TimestampToDateTime(now);
	}
}
