using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;
using Sekai.CustomProfile;
using Sekai.StoryFavorite;

namespace MessagePack.Formatters.Sekai
{
	public sealed class SuiteUserFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.SuiteUser>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SuiteUserFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userRegistration", 0 },
				{ "userGamedata", 1 },
				{ "userChargedCurrency", 2 },
				{ "userBoost", 3 },
				{ "refreshableTypes", 4 },
				{ "userTutorial", 5 },
				{ "userConfig", 6 },
				{ "userAreas", 7 },
				{ "userCards", 8 },
				{ "userBonds", 9 },
				{ "userDecks", 10 },
				{ "userMusics", 11 },
				{ "userMusicVocals", 12 },
				{ "userMusicResults", 13 },
				{ "userShops", 14 },
				{ "userPracticeTickets", 15 },
				{ "userSkillPracticeTickets", 16 },
				{ "userMaterials", 17 },
				{ "userVirtualItems", 18 },
				{ "userVirtualLiveTotalCheerPointRewards", 19 },
				{ "userGachas", 20 },
				{ "userGachaBonusPoints", 21 },
				{ "userUnitEpisodeStatuses", 22 },
				{ "userSpecialEpisodeStatuses", 23 },
				{ "userCharacterProfileEpisodeStatuses", 24 },
				{ "userUnits", 25 },
				{ "userPresents", 26 },
				{ "userCostume3dStatuses", 27 },
				{ "userCostume3dShopItems", 28 },
				{ "userCharacterCostume3ds", 29 },
				{ "unreadUserTopics", 30 },
				{ "userHomeBanners", 31 },
				{ "userMaterialExchanges", 32 },
				{ "userGachaCeilExchanges", 33 },
				{ "userGachaCeilItems", 34 },
				{ "userGachaCeilExchangeSubstituteCosts", 35 },
				{ "userBoostItems", 36 },
				{ "userStamps", 37 },
				{ "userStampFavoriteTabs", 38 },
				{ "userStampFavorites", 39 },
				{ "userCharacters", 40 },
				{ "userCharacterMissionV2s", 41 },
				{ "userCharacterMissionV2Statuses", 42 },
				{ "userMissionStatuses", 43 },
				{ "userNormalMissions", 44 },
				{ "userBeginnerMissions", 45 },
				{ "userBeginnerMissionV2s", 46 },
				{ "userLiveMissions", 47 },
				{ "userEventMissions", 48 },
				{ "userFixCostumes", 49 },
				{ "userHonors", 50 },
				{ "userHonorMissions", 51 },
				{ "userProfileHonors", 52 },
				{ "userProfile", 53 },
				{ "userChallengeLivePlayStatuses", 54 },
				{ "userChallengeLivePlayDay", 55 },
				{ "userChallengeLiveSoloDecks", 56 },
				{ "userChallengeLiveSoloResults", 57 },
				{ "userChallengeLiveSoloStages", 58 },
				{ "userChallengeLiveSoloHighScoreRewards", 59 },
				{ "userCharacterLiveUsageCounts", 60 },
				{ "userOneTimeBehaviors", 61 },
				{ "userInformations", 62 },
				{ "userVirtualShops", 63 },
				{ "userVirtualLiveScheduleStatuses", 64 },
				{ "userVirtualLiveBeginnerScheduleStatuses", 65 },
				{ "userArchiveVirtualLiveStatuses", 66 },
				{ "userVirtualLiveRewards", 67 },
				{ "userPanelMissionCampaigns", 68 },
				{ "userPanelMissions", 69 },
				{ "userPanelMissionSheets", 70 },
				{ "userPanelMissionAchievedElements", 71 },
				{ "userAvatar", 72 },
				{ "userAvatarAccessories", 73 },
				{ "userAvatarCostumes", 74 },
				{ "userAvatarSkinColors", 75 },
				{ "userAvatarCoordinates", 76 },
				{ "userAvatarMotions", 77 },
				{ "userAvatarMotionFavorites", 78 },
				{ "userPenlights", 79 },
				{ "userLoginBonuses", 80 },
				{ "userGachaTickets", 81 },
				{ "userReleaseConditions", 82 },
				{ "newReleaseConditions", 83 },
				{ "userPlatformInheritIos", 84 },
				{ "userPlatformInheritAndroid", 85 },
				{ "userInherit", 86 },
				{ "userEvents", 87 },
				{ "userEventItems", 88 },
				{ "userEventEpisodeStatuses", 89 },
				{ "userEventExchanges", 90 },
				{ "userEventBreakTime", 91 },
				{ "userMultiLivePenalty", 92 },
				{ "userBillingRefundPenalty", 93 },
				{ "userBillingRefunds", 94 },
				{ "userAutoLive", 95 },
				{ "now", 96 },
				{ "userArchiveEventEpisodeStatuses", 97 },
				{ "userFriends", 98 },
				{ "userCheerfulCarnivals", 99 },
				{ "userCheerfulCarnivalBehaviors", 100 },
				{ "userCheerfulCarnivalResultRewards", 101 },
				{ "userGachaWishes", 102 },
				{ "userBoostGranteds", 103 },
				{ "userBoostReceivables", 104 },
				{ "userBoostReceived", 105 },
				{ "userMusicAchievements", 106 },
				{ "userViewableAppeal", 107 },
				{ "userCustomProfiles", 108 },
				{ "userCustomProfileCards", 109 },
				{ "userCustomProfileResources", 110 },
				{ "userCustomProfileResourceUsages", 111 },
				{ "userVirtualLiveTickets", 112 },
				{ "userUsedVirtualLiveTickets", 113 },
				{ "userVirtualLivePamphlets", 114 },
				{ "userUnprocessedOrders", 115 },
				{ "userCustomProfileGachas", 116 },
				{ "userFriendInvitationCampaigns", 117 },
				{ "userFriendInvitationCampaignMissionRewardCounts", 118 },
				{ "userOmikujis", 119 },
				{ "userBondsHonors", 120 },
				{ "userBondsHonorWords", 121 },
				{ "userHonorBackgrounds", 122 },
				{ "userHonorWords", 123 },
				{ "userPreliminaryTournamentLiveResults", 124 },
				{ "userRankMatchSeasons", 125 },
				{ "userRankMatchResult", 126 },
				{ "userGiftGachaWishes", 127 },
				{ "userActionSets", 128 },
				{ "userCategorizedGachaWishes", 129 },
				{ "userGachaSelectCharacters", 130 },
				{ "userBlocks", 131 },
				{ "userAdRewards", 132 },
				{ "userMyLists", 133 },
				{ "userGachaFreeResources", 134 },
				{ "userOfflineEvents", 135 },
				{ "userColorfulPassV2", 136 },
				{ "userPaidVirtualLives", 137 },
				{ "userPaidVirtualLiveShopItems", 138 },
				{ "userPaidVirtualLiveStatuses", 139 },
				{ "userStoryFavorites", 140 },
				{ "userBookmarkedStories", 141 },
				{ "userEventArchiveCompleteReadRewards", 142 },
				{ "userSerialCodeItems", 143 },
				{ "userMysekaiTreasureBoxes", 144 },
				{ "userMysekaiMaterialPossession", 145 },
				{ "userMysekaiMaterials", 146 },
				{ "userMysekaiBlueprints", 147 },
				{ "userMysekaiItems", 148 },
				{ "userMysekaiTools", 149 },
				{ "userMysekaiFixtures", 150 },
				{ "userMysekaiColorfulPass", 151 },
				{ "userMysekaiCanvases", 152 },
				{ "userMysekaiHarvestMaps", 153 },
				{ "userMysekaiGamedata", 154 },
				{ "userMysekaiStamina", 155 },
				{ "userMysekaiSiteHousingLayouts", 156 },
				{ "userMysekaiGates", 157 },
				{ "userMysekaiGateSkin", 158 },
				{ "userMysekaiGateCharacters", 159 },
				{ "userMysekaiGateCommonInfo", 160 },
				{ "userMysekaiMusicRecords", 161 },
				{ "userMysekaiMusicPlayFixtureSettings", 162 },
				{ "userMysekaiConvertSlots", 163 },
				{ "userMysekaiConvertItemHistories", 164 },
				{ "userMysekaiPhenomenas", 165 },
				{ "userMysekaiPhotoDecorations", 166 },
				{ "userMysekaiPhotos", 167 },
				{ "userMysekaiSiteHousingPresetSlots", 168 },
				{ "userMysekaiNormalMissionSheet", 169 },
				{ "userMysekaiNormalMissions", 170 },
				{ "userMysekaiVisitSetting", 171 },
				{ "userMysekaiReleaseElements", 172 },
				{ "userMysekaiBlueprintShopItems", 173 },
				{ "userMysekaiShops", 174 },
				{ "userMysekaiBlueprintLendCraftCounts", 175 },
				{ "userBeginnerMissionBehavior", 176 },
				{ "userWorldBloomSupportDecks", 177 },
				{ "userWorldBlooms", 178 },
				{ "userLiveCharacterArchiveVoice", 179 },
				{ "userStoryMission", 180 },
				{ "userPlatforms", 181 },
				{ "userMysekaiFixtureGameCharacterPerformanceBonuses", 182 },
				{ "userMysekaiCharacterTalks", 183 },
				{ "userPlayerFrames", 184 },
				{ "userMysekaiHousingCompetitions", 185 },
				{ "userBirthdayParties", 186 },
				{ "userMysekaiSystemFixtureActions", 187 },
				{ "userVirtualLiveTransitionItems", 188 },
				{ "userCustomMusicScorePublisheds", 189 },
				{ "userCustomMusicScoreBookmarks", 190 },
				{ "userRateChoiceGachaWishes", 191 }
			};
			____stringByteKeys = new byte[192][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRegistration"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGamedata"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChargedCurrency"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBoost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("refreshableTypes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userTutorial"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAreas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBonds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userDecks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusicVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusicResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPracticeTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userSkillPracticeTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveTotalCheerPointRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaBonusPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userUnitEpisodeStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userSpecialEpisodeStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterProfileEpisodeStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPresents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCostume3dStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCostume3dShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterCostume3ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unreadUserTopics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHomeBanners"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMaterialExchanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaCeilExchanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaCeilItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaCeilExchangeSubstituteCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBoostItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStamps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStampFavoriteTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStampFavorites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterMissionV2Statuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMissionStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userNormalMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBeginnerMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBeginnerMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLiveMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userFixCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonorMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfileHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfile"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLivePlayStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLivePlayDay"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloDecks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloStages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloHighScoreRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterLiveUsageCounts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userOneTimeBehaviors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userInformations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveScheduleStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveBeginnerScheduleStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userArchiveVirtualLiveStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPanelMissionCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPanelMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPanelMissionSheets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPanelMissionAchievedElements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatar"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarAccessories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarSkinColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarCoordinates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarMotionFavorites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPenlights"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLoginBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userReleaseConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("newReleaseConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPlatformInheritIos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPlatformInheritAndroid"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userInherit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEvents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventEpisodeStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventExchanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventBreakTime"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMultiLivePenalty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBillingRefundPenalty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBillingRefunds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAutoLive"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("now"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userArchiveEventEpisodeStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userFriends"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCheerfulCarnivals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCheerfulCarnivalBehaviors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCheerfulCarnivalResultRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaWishes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBoostGranteds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBoostReceivables"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBoostReceived"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusicAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userViewableAppeal"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfiles"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfileCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfileResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfileResourceUsages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userUsedVirtualLiveTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLivePamphlets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userUnprocessedOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfileGachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userFriendInvitationCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userFriendInvitationCampaignMissionRewardCounts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userOmikujis"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBondsHonorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonorBackgrounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPreliminaryTournamentLiveResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRankMatchSeasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRankMatchResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGiftGachaWishes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userActionSets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCategorizedGachaWishes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaSelectCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBlocks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAdRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMyLists"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaFreeResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userOfflineEvents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userColorfulPassV2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPaidVirtualLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPaidVirtualLiveShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPaidVirtualLiveStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStoryFavorites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBookmarkedStories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventArchiveCompleteReadRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userSerialCodeItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiTreasureBoxes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMaterialPossession"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiBlueprints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiTools"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiColorfulPass"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiCanvases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHarvestMaps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGamedata"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiStamina"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGateSkin"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGateCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGateCommonInfo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMusicRecords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMusicPlayFixtureSettings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiConvertSlots"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiConvertItemHistories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiPhenomenas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiPhotoDecorations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiPhotos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHousingPresetSlots"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiNormalMissionSheet"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiNormalMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiVisitSetting"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiReleaseElements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiBlueprintShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiBlueprintLendCraftCounts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBeginnerMissionBehavior"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userWorldBloomSupportDecks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userWorldBlooms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLiveCharacterArchiveVoice"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStoryMission"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPlatforms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiFixtureGameCharacterPerformanceBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiCharacterTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPlayerFrames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHousingCompetitions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBirthdayParties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSystemFixtureActions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveTransitionItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScorePublisheds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScoreBookmarks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRateChoiceGachaWishes")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.SuiteUser value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 192) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRegistration>().Serialize(ref bytes, num, value.userRegistration, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGamedata>().Serialize(ref bytes, num, value.userGamedata, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ChargedCurrency>().Serialize(ref bytes, num, value.userChargedCurrency, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.refreshableTypes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserTutorial>().Serialize(ref bytes, num, value.userTutorial, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserConfig>().Serialize(ref bytes, num, value.userConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserArea[]>().Serialize(ref bytes, num, value.userAreas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard[]>().Serialize(ref bytes, num, value.userCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBonds[]>().Serialize(ref bytes, num, value.userBonds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck[]>().Serialize(ref bytes, num, value.userDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusic[]>().Serialize(ref bytes, num, value.userMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>>().Serialize(ref bytes, num, value.userMusicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicResult[]>().Serialize(ref bytes, num, value.userMusicResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserShop[]>().Serialize(ref bytes, num, value.userShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPracticeTicket[]>().Serialize(ref bytes, num, value.userPracticeTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserSkillPracticeTicket[]>().Serialize(ref bytes, num, value.userSkillPracticeTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMaterial[]>().Serialize(ref bytes, num, value.userMaterials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserVirtualItem[]>().Serialize(ref bytes, num, value.userVirtualItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[]>().Serialize(ref bytes, num, value.userVirtualLiveTotalCheerPointRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGacha[]>().Serialize(ref bytes, num, value.userGachas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaBonusPoint[]>().Serialize(ref bytes, num, value.userGachaBonusPoints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Serialize(ref bytes, num, value.userUnitEpisodeStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Serialize(ref bytes, num, value.userSpecialEpisodeStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Serialize(ref bytes, num, value.userCharacterProfileEpisodeStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserUnit[]>().Serialize(ref bytes, num, value.userUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserPresentData>>().Serialize(ref bytes, num, value.userPresents, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCostume3DStatus[]>().Serialize(ref bytes, num, value.userCostume3dStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCostume3DShopItem[]>().Serialize(ref bytes, num, value.userCostume3dShopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[29]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterCostume3D[]>().Serialize(ref bytes, num, value.userCharacterCostume3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[30]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserTopic[]>().Serialize(ref bytes, num, value.unreadUserTopics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[31]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserHomeBanner[]>().Serialize(ref bytes, num, value.userHomeBanners, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[32]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMaterialExchange[]>().Serialize(ref bytes, num, value.userMaterialExchanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[33]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaCeilExchange[]>().Serialize(ref bytes, num, value.userGachaCeilExchanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[34]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaCeilItem[]>().Serialize(ref bytes, num, value.userGachaCeilItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[35]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaCeilExchangeSubstituteCost[]>().Serialize(ref bytes, num, value.userGachaCeilExchangeSubstituteCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[36]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBoostItem[]>().Serialize(ref bytes, num, value.userBoostItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[37]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserStamp[]>().Serialize(ref bytes, num, value.userStamps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[38]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserStampFavoriteTabs[]>().Serialize(ref bytes, num, value.UserStampFavoriteTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[39]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserStampFavorite[]>().Serialize(ref bytes, num, value.userStampFavorites, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[40]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacter[]>().Serialize(ref bytes, num, value.userCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[41]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterMissionV2[]>().Serialize(ref bytes, num, value.userCharacterMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[42]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterMissionV2Status[]>().Serialize(ref bytes, num, value.userCharacterMissionStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[43]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMissionStatus[]>().Serialize(ref bytes, num, value.userMissionStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[44]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserNormalMission[]>().Serialize(ref bytes, num, value.userNormalMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[45]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBeginnerMission[]>().Serialize(ref bytes, num, value.userBeginnerMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[46]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBeginnerMissionV2[]>().Serialize(ref bytes, num, value.userBeginnerMissionV2s, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[47]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserLiveMission[]>().Serialize(ref bytes, num, value.userLiveMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[48]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventMission[]>().Serialize(ref bytes, num, value.userEventMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[49]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserFixCostume[]>().Serialize(ref bytes, num, value.userFixCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[50]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonor[]>().Serialize(ref bytes, num, value.userHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[51]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonorMission[]>().Serialize(ref bytes, num, value.userHonorMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[52]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Serialize(ref bytes, num, value.userProfileHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[53]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Serialize(ref bytes, num, value.userProfile, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[54]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLivePlayStatus[]>().Serialize(ref bytes, num, value.userChallengeLivePlayStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[55]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLivePlayDay>().Serialize(ref bytes, num, value.userChallengeLivePlayDay, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[56]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloDeck[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[57]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloResult[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[58]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloStage[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[59]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveHighScoreReward[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloHighScoreRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[60]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterLiveUsageCount[]>().Serialize(ref bytes, num, value.userCharacterLiveUsageCounts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[61]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserOneTimeBehavior[]>().Serialize(ref bytes, num, value.userOneTimeBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[62]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserNews[]>().Serialize(ref bytes, num, value.userNews, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[63]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualShop[]>().Serialize(ref bytes, num, value.userVirtualShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[64]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveScheduleStatus[]>().Serialize(ref bytes, num, value.userVirtualLiveScheduleStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[65]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveBeginnerScheduleStatus[]>().Serialize(ref bytes, num, value.userVirtualLiveBeginnerScheduleStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[66]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserArchiveVirtualLiveStatus[]>().Serialize(ref bytes, num, value.userArchiveVirtualLiveStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[67]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveReward[]>().Serialize(ref bytes, num, value.userVirtualLiveRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[68]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMissionCampaign[]>().Serialize(ref bytes, num, value.userPanelMissionCampaigns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[69]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMission[]>().Serialize(ref bytes, num, value.userPanelMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[70]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMissionSheet[]>().Serialize(ref bytes, num, value.userPanelMissionSheets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[71]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMissionAchievedElement[]>().Serialize(ref bytes, num, value.userPanelMissionAchievedElements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[72]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatar>().Serialize(ref bytes, num, value.userAvatar, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[73]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarAccessory[]>().Serialize(ref bytes, num, value.userAvatarAccessories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[74]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarCostume[]>().Serialize(ref bytes, num, value.userAvatarCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[75]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarSkinColor[]>().Serialize(ref bytes, num, value.userAvatarSkinColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[76]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarCoordinate[]>().Serialize(ref bytes, num, value.userAvatarCoordinates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[77]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarMotion[]>().Serialize(ref bytes, num, value.userAvatarMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[78]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarMotionFavorite[]>().Serialize(ref bytes, num, value.userAvatarMotionFavorites, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[79]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPenlight[]>().Serialize(ref bytes, num, value.userPenlights, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[80]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserLoginBonus[]>().Serialize(ref bytes, num, value.userLoginBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[81]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaTicket[]>().Serialize(ref bytes, num, value.userGachaTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[82]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserReleaseCondition[]>().Serialize(ref bytes, num, value.userReleaseConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[83]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserReleaseCondition[]>().Serialize(ref bytes, num, value.newReleaseConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[84]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPlatformInherit>().Serialize(ref bytes, num, value.userPlatformInheritIos, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[85]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPlatformInherit>().Serialize(ref bytes, num, value.userPlatformInheritAndroid, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[86]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserInherit>().Serialize(ref bytes, num, value.userInherit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[87]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEvent[]>().Serialize(ref bytes, num, value.userEvents, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[88]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventItem[]>().Serialize(ref bytes, num, value.userEventItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[89]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventEpisodeStatus[]>().Serialize(ref bytes, num, value.userEventEpisodeStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[90]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventExchange[]>().Serialize(ref bytes, num, value.userEventExchanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[91]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventBreakTime>().Serialize(ref bytes, num, value.userEventBreakTime, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[92]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLivePenalty>().Serialize(ref bytes, num, value.userMultiLivePenalty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[93]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[94]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserBillingRefund>>().Serialize(ref bytes, num, value.userBillingRefunds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[95]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAutoLive>().Serialize(ref bytes, num, value.userAutoLive, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[96]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.now);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[97]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserArchiveEventEpisodeStatus[]>().Serialize(ref bytes, num, value.userArchiveEventEpisodeStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[98]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriend[]>().Serialize(ref bytes, num, value.userFriends, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[99]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[100]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[101]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[102]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaWish[]>().Serialize(ref bytes, num, value.userGachaWishes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[103]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBoostGranted[]>().Serialize(ref bytes, num, value.userBoostGranteds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[104]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBoostReceivables[]>().Serialize(ref bytes, num, value.userBoostReceivables, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[105]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBoostReceived>().Serialize(ref bytes, num, value.userBoostReceived, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[106]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicAchievement[]>().Serialize(ref bytes, num, value.userMusicAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[107]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ViewableAppeal>().Serialize(ref bytes, num, value.viewableAppeal, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[108]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfile[]>().Serialize(ref bytes, num, value.userCustomProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[109]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfileCard[]>().Serialize(ref bytes, num, value.userCustomProfileCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[110]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfileResource[]>().Serialize(ref bytes, num, value.userCustomProfileResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[111]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfileResourceUsages[]>().Serialize(ref bytes, num, value.userCustomProfileResourceUsages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[112]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserStreamingLiveTicket[]>().Serialize(ref bytes, num, value.userStreamingLiveTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[113]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserUsedStreamingLiveTickets[]>().Serialize(ref bytes, num, value.userUsedStreamingLiveTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[114]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLivePamphlet[]>().Serialize(ref bytes, num, value.userVirtualLivePamphlets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[115]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserUnprocessedOrder[]>().Serialize(ref bytes, num, value.userUnprocessedOrders, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[116]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCustomProfileGacha[]>().Serialize(ref bytes, num, value.userCustomProfileGachas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[117]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendInvitationCampaign[]>().Serialize(ref bytes, num, value.userFriendInvitationCampaigns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[118]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendInvitationCampaignMissionRewardCounts[]>().Serialize(ref bytes, num, value.userFriendInvitationCampaignMissionRewardCounts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[119]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[120]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonor[]>().Serialize(ref bytes, num, value.userBondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[121]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonorWord[]>().Serialize(ref bytes, num, value.userBondsHonorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[122]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserHonorBackground[]>().Serialize(ref bytes, num, value.userHonorBackgrounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[123]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserHonorWord[]>().Serialize(ref bytes, num, value.userHonorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[124]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPreliminaryTournamentLiveResult[]>().Serialize(ref bytes, num, value.userPreliminaryTournamentLiveResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[125]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRankMatchSeason[]>().Serialize(ref bytes, num, value.userRankMatchSeasons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[126]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[127]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGiftGachaWish[]>().Serialize(ref bytes, num, value.userGiftGachaWishes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[128]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserActionSet[]>().Serialize(ref bytes, num, value.userActionSets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[129]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCategorizedGachaWish[]>().Serialize(ref bytes, num, value.userCategorizedGachaWishes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[130]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserGachaSelectCharacter[]>().Serialize(ref bytes, num, value.userGachaSelectCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[131]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBlockData[]>().Serialize(ref bytes, num, value.userBlocks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[132]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAdReward[]>().Serialize(ref bytes, num, value.userAdRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[133]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicMyList[]>().Serialize(ref bytes, num, value.userMusicMyList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[134]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaFreeResource[]>().Serialize(ref bytes, num, value.userGachaFreeResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[135]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserOfflineEvent[]>().Serialize(ref bytes, num, value.userOfflineEvents, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[136]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserColorfulPassV2>().Serialize(ref bytes, num, value.userColorfulPassV2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[137]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPaidVirtualLive>().Serialize(ref bytes, num, value.userPaidVirtualLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[138]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPaidVirtualLiveShopItem>().Serialize(ref bytes, num, value.userPaidVirtualLiveShopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[139]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPaidVirtualLiveStatus[]>().Serialize(ref bytes, num, value.userPaidVirtualLiveStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[140]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.StoryFavorite.UserStoryFavorite[]>().Serialize(ref bytes, num, value.userStoryFavorites, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[141]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBookmarkedStory[]>().Serialize(ref bytes, num, value.userBookmarkedStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[142]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventArchiveCompleteReadReward[]>().Serialize(ref bytes, num, value.userEventArchiveCompleteReadRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[143]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserSerialCodeItem[]>().Serialize(ref bytes, num, value.userSerialCodeItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[144]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiTreasureBox[]>().Serialize(ref bytes, num, value.userMysekaiTreasureBoxes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[145]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiMaterialPossession>().Serialize(ref bytes, num, value.userMysekaiMaterialPossession, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[146]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiMaterial[]>().Serialize(ref bytes, num, value.userMysekaiMaterials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[147]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiBlueprint[]>().Serialize(ref bytes, num, value.userMysekaiBlueprints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[148]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiItem[]>().Serialize(ref bytes, num, value.userMysekaiItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[149]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiTool[]>().Serialize(ref bytes, num, value.userMysekaiTools, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[150]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixture[]>().Serialize(ref bytes, num, value.userMysekaiFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[151]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiColorfulPass>().Serialize(ref bytes, num, value.userMysekaiColorfulPass, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[152]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiCanvas[]>().Serialize(ref bytes, num, value.userMysekaiCanvases, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[153]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiHarvestMap[]>().Serialize(ref bytes, num, value.userMysekaiHarvestMaps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[154]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGamedata>().Serialize(ref bytes, num, value.userMysekaiGamedata, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[155]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiStamina>().Serialize(ref bytes, num, value.userMysekaiStamina, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[156]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiSiteHousingLayout[]>().Serialize(ref bytes, num, value.userMysekaiSiteHousingLayouts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[157]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGate[]>().Serialize(ref bytes, num, value.userMysekaiGates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[158]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGateSkin>().Serialize(ref bytes, num, value.userMysekaiGateSkin, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[159]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGateCharacter[]>().Serialize(ref bytes, num, value.userMysekaiGateCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[160]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGateCommonInfo>().Serialize(ref bytes, num, value.userMysekaiGateCommonInfo, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[161]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiMusicRecord[]>().Serialize(ref bytes, num, value.userMysekaiMusicRecords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[162]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[]>().Serialize(ref bytes, num, value.userMysekaiMusicPlayFixtureSettings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[163]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiConvertSlot[]>().Serialize(ref bytes, num, value.userMysekaiConvertSlots, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[164]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiConvertItemHistory[]>().Serialize(ref bytes, num, value.userMysekaiConvertItemHistories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[165]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiPhenomena[]>().Serialize(ref bytes, num, value.userMysekaiPhenomenas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[166]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiPhotoDecoration[]>().Serialize(ref bytes, num, value.userMysekaiPhotoDecorations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[167]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiPhoto[]>().Serialize(ref bytes, num, value.userMysekaiPhotos, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[168]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot[]>().Serialize(ref bytes, num, value.userMysekaiSiteHousingPresetSlots, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[169]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiNormalMissionSheet>().Serialize(ref bytes, num, value.userMysekaiNormalMissionSheet, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[170]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiNormalMission[]>().Serialize(ref bytes, num, value.userMysekaiNormalMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[171]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiVisitSetting>().Serialize(ref bytes, num, value.userMysekaiVisitSetting, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[172]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiReleaseElement[]>().Serialize(ref bytes, num, value.userMysekaiReleaseElements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[173]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiBlueprintShopItem[]>().Serialize(ref bytes, num, value.userMysekaiBlueprintShopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[174]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiShop[]>().Serialize(ref bytes, num, value.userMysekaiShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[175]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount[]>().Serialize(ref bytes, num, value.userMysekaiBlueprintLendCraftCounts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[176]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBeginnerMissionBehavior>().Serialize(ref bytes, num, value.userBeginnerMissionBehavior, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[177]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserWorldBloomSupportDeck[]>().Serialize(ref bytes, num, value.userWorldBloomSupportDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[178]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserWorldBloom[]>().Serialize(ref bytes, num, value.userWorldBlooms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[179]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserLiveCharacterArchiveVoice>().Serialize(ref bytes, num, value.userLiveCharacterArchiveVoice, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[180]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserStoryMission>().Serialize(ref bytes, num, value.userStoryMission, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[181]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserPlatforms>>().Serialize(ref bytes, num, value.userPlatforms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[182]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus[]>().Serialize(ref bytes, num, value.userMysekaiFixtureGameCharacterPerformanceBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[183]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiCharacterTalk[]>().Serialize(ref bytes, num, value.userMysekaiCharacterTalks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[184]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserPlayerFrame[]>().Serialize(ref bytes, num, value.userPlayerFrames, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[185]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiHousingCompetition[]>().Serialize(ref bytes, num, value.userMysekaiHousingCompetitions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[186]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserBirthdayParty[]>().Serialize(ref bytes, num, value.userBirthdayParties, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[187]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiSystemFixtureAction[]>().Serialize(ref bytes, num, value.userMysekaiSystemFixtureActions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[188]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem>>().Serialize(ref bytes, num, value.userVirtualLiveTransitionItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[189]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>>().Serialize(ref bytes, num, value.userCustomMusicScorePublisheds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[190]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse>().Serialize(ref bytes, num, value.userCustomMusicScoreBookmarks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[191]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserRateChoiceGachaWish[]>().Serialize(ref bytes, num, value.userRateChoiceGachaWishes, formatterResolver);
		}

		public global::Sekai.SuiteUser Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.SuiteUser suiteUser;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				suiteUser = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserRegistration userRegistration;
				global::Sekai.UserGamedata userGamedata;
				global::Sekai.ChargedCurrency userChargedCurrency;
				string[] refreshableTypes;
				global::Sekai.UserTutorial userTutorial;
				global::Sekai.UserConfig userConfig;
				global::Sekai.UserArea[] userAreas;
				global::Sekai.UserCard[] userCards;
				global::Sekai.UserBonds[] userBonds;
				global::Sekai.UserDeck[] userDecks;
				global::Sekai.UserMusic[] userMusics;
				global::System.Collections.Generic.List<global::Sekai.UserMusicVocal> userMusicVocals;
				global::Sekai.UserMusicResult[] userMusicResults;
				global::Sekai.UserShop[] userShops;
				global::Sekai.UserPracticeTicket[] userPracticeTickets;
				global::Sekai.UserSkillPracticeTicket[] userSkillPracticeTickets;
				global::Sekai.UserMaterial[] userMaterials;
				global::Sekai.ApiData.UserVirtualItem[] userVirtualItems;
				global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[] userVirtualLiveTotalCheerPointRewards;
				global::Sekai.UserGacha[] userGachas;
				global::Sekai.UserGachaBonusPoint[] userGachaBonusPoints;
				global::Sekai.UserEpisodeStatus[] userUnitEpisodeStatuses;
				global::Sekai.UserEpisodeStatus[] userSpecialEpisodeStatuses;
				global::Sekai.UserEpisodeStatus[] userCharacterProfileEpisodeStatuses;
				global::Sekai.UserUnit[] userUnits;
				global::System.Collections.Generic.List<global::Sekai.UserPresentData> userPresents;
				global::Sekai.UserCostume3DStatus[] userCostume3dStatuses;
				global::Sekai.UserCostume3DShopItem[] userCostume3dShopItems;
				global::Sekai.UserCharacterCostume3D[] userCharacterCostume3ds;
				global::Sekai.UserTopic[] unreadUserTopics;
				global::Sekai.UserHomeBanner[] userHomeBanners;
				global::Sekai.UserMaterialExchange[] userMaterialExchanges;
				global::Sekai.UserGachaCeilExchange[] userGachaCeilExchanges;
				global::Sekai.UserGachaCeilItem[] userGachaCeilItems;
				global::Sekai.UserGachaCeilExchangeSubstituteCost[] userGachaCeilExchangeSubstituteCosts;
				global::Sekai.UserBoostItem[] userBoostItems;
				global::Sekai.UserStamp[] userStamps;
				global::Sekai.UserStampFavoriteTabs[] userStampFavoriteTabs;
				global::Sekai.UserStampFavorite[] userStampFavorites;
				global::Sekai.UserCharacter[] userCharacters;
				global::Sekai.UserCharacterMissionV2[] userCharacterMissions;
				global::Sekai.UserCharacterMissionV2Status[] userCharacterMissionStatuses;
				global::Sekai.UserMissionStatus[] userMissionStatuses;
				global::Sekai.UserNormalMission[] userNormalMissions;
				global::Sekai.UserBeginnerMission[] userBeginnerMissions;
				global::Sekai.UserBeginnerMissionV2[] userBeginnerMissionV2s;
				global::Sekai.UserLiveMission[] userLiveMissions;
				global::Sekai.UserEventMission[] userEventMissions;
				global::Sekai.UserFixCostume[] userFixCostumes;
				global::Sekai.UserHonor[] userHonors;
				global::Sekai.UserHonorMission[] userHonorMissions;
				global::Sekai.UserProfileHonor[] userProfileHonors;
				global::Sekai.UserProfile userProfile;
				global::Sekai.UserChallengeLivePlayStatus[] userChallengeLivePlayStatuses;
				global::Sekai.UserChallengeLivePlayDay userChallengeLivePlayDay;
				global::Sekai.UserChallengeLiveSoloDeck[] userChallengeLiveSoloDecks;
				global::Sekai.UserChallengeLiveSoloResult[] userChallengeLiveSoloResults;
				global::Sekai.UserChallengeLiveSoloStage[] userChallengeLiveSoloStages;
				global::Sekai.UserChallengeLiveHighScoreReward[] userChallengeLiveSoloHighScoreRewards;
				global::Sekai.UserCharacterLiveUsageCount[] userCharacterLiveUsageCounts;
				global::Sekai.UserOneTimeBehavior[] userOneTimeBehaviors;
				global::Sekai.UserNews[] userNews;
				global::Sekai.UserVirtualShop[] userVirtualShops;
				global::Sekai.UserVirtualLiveScheduleStatus[] userVirtualLiveScheduleStatuses;
				global::Sekai.UserVirtualLiveBeginnerScheduleStatus[] userVirtualLiveBeginnerScheduleStatuses;
				global::Sekai.UserArchiveVirtualLiveStatus[] userArchiveVirtualLiveStatuses;
				global::Sekai.UserVirtualLiveReward[] userVirtualLiveRewards;
				global::Sekai.UserPanelMissionCampaign[] userPanelMissionCampaigns;
				global::Sekai.UserPanelMission[] userPanelMissions;
				global::Sekai.UserPanelMissionSheet[] userPanelMissionSheets;
				global::Sekai.UserPanelMissionAchievedElement[] userPanelMissionAchievedElements;
				global::Sekai.UserAvatar userAvatar;
				global::Sekai.UserAvatarAccessory[] userAvatarAccessories;
				global::Sekai.UserAvatarCostume[] userAvatarCostumes;
				global::Sekai.UserAvatarSkinColor[] userAvatarSkinColors;
				global::Sekai.UserAvatarCoordinate[] userAvatarCoordinates;
				global::Sekai.UserAvatarMotion[] userAvatarMotions;
				global::Sekai.UserAvatarMotionFavorite[] userAvatarMotionFavorites;
				global::Sekai.UserPenlight[] userPenlights;
				global::Sekai.UserLoginBonus[] userLoginBonuses;
				global::Sekai.UserGachaTicket[] userGachaTickets;
				global::Sekai.UserReleaseCondition[] userReleaseConditions;
				global::Sekai.UserReleaseCondition[] newReleaseConditions;
				global::Sekai.UserPlatformInherit userPlatformInheritIos;
				global::Sekai.UserPlatformInherit userPlatformInheritAndroid;
				global::Sekai.UserInherit userInherit;
				global::Sekai.UserEvent[] userEvents;
				global::Sekai.UserEventItem[] userEventItems;
				global::Sekai.UserEventEpisodeStatus[] userEventEpisodeStatuses;
				global::Sekai.UserEventExchange[] userEventExchanges;
				global::Sekai.UserEventBreakTime userEventBreakTime;
				global::Sekai.UserMultiLivePenalty userMultiLivePenalty;
				global::System.Collections.Generic.List<global::Sekai.UserBillingRefund> userBillingRefunds;
				global::Sekai.UserAutoLive userAutoLive;
				long now;
				global::Sekai.UserArchiveEventEpisodeStatus[] userArchiveEventEpisodeStatuses;
				global::Sekai.UserFriend[] userFriends;
				global::Sekai.UserGachaWish[] userGachaWishes;
				global::Sekai.UserBoostGranted[] userBoostGranteds;
				global::Sekai.UserBoostReceivables[] userBoostReceivables;
				global::Sekai.UserBoostReceived userBoostReceived;
				global::Sekai.UserMusicAchievement[] userMusicAchievements;
				global::Sekai.ViewableAppeal viewableAppeal;
				global::Sekai.CustomProfile.UserCustomProfile[] userCustomProfiles;
				global::Sekai.CustomProfile.UserCustomProfileCard[] userCustomProfileCards;
				global::Sekai.CustomProfile.UserCustomProfileResource[] userCustomProfileResources;
				global::Sekai.CustomProfile.UserCustomProfileResourceUsages[] userCustomProfileResourceUsages;
				global::Sekai.UserStreamingLiveTicket[] userStreamingLiveTickets;
				global::Sekai.UserUsedStreamingLiveTickets[] userUsedStreamingLiveTickets;
				global::Sekai.UserVirtualLivePamphlet[] userVirtualLivePamphlets;
				global::Sekai.UserUnprocessedOrder[] userUnprocessedOrders;
				global::Sekai.UserCustomProfileGacha[] userCustomProfileGachas;
				global::Sekai.UserFriendInvitationCampaign[] userFriendInvitationCampaigns;
				global::Sekai.UserFriendInvitationCampaignMissionRewardCounts[] userFriendInvitationCampaignMissionRewardCounts;
				global::Sekai.UserBondsHonor[] userBondsHonors;
				global::Sekai.UserBondsHonorWord[] userBondsHonorWords;
				global::Sekai.ApiData.UserHonorBackground[] userHonorBackgrounds;
				global::Sekai.ApiData.UserHonorWord[] userHonorWords;
				global::Sekai.UserPreliminaryTournamentLiveResult[] userPreliminaryTournamentLiveResults;
				global::Sekai.UserRankMatchSeason[] userRankMatchSeasons;
				global::Sekai.UserGiftGachaWish[] userGiftGachaWishes;
				global::Sekai.UserActionSet[] userActionSets;
				global::Sekai.UserCategorizedGachaWish[] userCategorizedGachaWishes;
				global::Sekai.ApiData.UserGachaSelectCharacter[] userGachaSelectCharacters;
				global::Sekai.UserBlockData[] userBlocks;
				global::Sekai.UserAdReward[] userAdRewards;
				global::Sekai.UserMusicMyList[] userMusicMyList;
				global::Sekai.UserGachaFreeResource[] userGachaFreeResources;
				global::Sekai.UserOfflineEvent[] userOfflineEvents;
				global::Sekai.UserColorfulPassV2 userColorfulPassV;
				global::Sekai.UserPaidVirtualLive userPaidVirtualLives;
				global::Sekai.UserPaidVirtualLiveShopItem userPaidVirtualLiveShopItems;
				global::Sekai.UserPaidVirtualLiveStatus[] userPaidVirtualLiveStatuses;
				global::Sekai.StoryFavorite.UserStoryFavorite[] userStoryFavorites;
				global::Sekai.UserBookmarkedStory[] userBookmarkedStories;
				global::Sekai.UserEventArchiveCompleteReadReward[] userEventArchiveCompleteReadRewards;
				global::Sekai.ApiData.UserSerialCodeItem[] userSerialCodeItems;
				global::Sekai.ApiData.UserMysekaiTreasureBox[] userMysekaiTreasureBoxes;
				global::Sekai.ApiData.UserMysekaiMaterialPossession userMysekaiMaterialPossession;
				global::Sekai.ApiData.UserMysekaiMaterial[] userMysekaiMaterials;
				global::Sekai.ApiData.UserMysekaiBlueprint[] userMysekaiBlueprints;
				global::Sekai.ApiData.UserMysekaiItem[] userMysekaiItems;
				global::Sekai.ApiData.UserMysekaiTool[] userMysekaiTools;
				global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures;
				global::Sekai.ApiData.UserMysekaiColorfulPass userMysekaiColorfulPass;
				global::Sekai.ApiData.UserMysekaiCanvas[] userMysekaiCanvases;
				global::Sekai.ApiData.UserMysekaiHarvestMap[] userMysekaiHarvestMaps;
				global::Sekai.ApiData.UserMysekaiGamedata userMysekaiGamedata;
				global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina;
				global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] userMysekaiSiteHousingLayouts;
				global::Sekai.ApiData.UserMysekaiGate[] userMysekaiGates;
				global::Sekai.ApiData.UserMysekaiGateSkin userMysekaiGateSkin;
				global::Sekai.ApiData.UserMysekaiGateCharacter[] userMysekaiGateCharacters;
				global::Sekai.ApiData.UserMysekaiGateCommonInfo userMysekaiGateCommonInfo;
				global::Sekai.ApiData.UserMysekaiMusicRecord[] userMysekaiMusicRecords;
				global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[] userMysekaiMusicPlayFixtureSettings;
				global::Sekai.ApiData.UserMysekaiConvertSlot[] userMysekaiConvertSlots;
				global::Sekai.ApiData.UserMysekaiConvertItemHistory[] userMysekaiConvertItemHistories;
				global::Sekai.ApiData.UserMysekaiPhenomena[] userMysekaiPhenomenas;
				global::Sekai.ApiData.UserMysekaiPhotoDecoration[] userMysekaiPhotoDecorations;
				global::Sekai.ApiData.UserMysekaiPhoto[] userMysekaiPhotos;
				global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot[] userMysekaiSiteHousingPresetSlots;
				global::Sekai.ApiData.UserMysekaiNormalMissionSheet userMysekaiNormalMissionSheet;
				global::Sekai.ApiData.UserMysekaiNormalMission[] userMysekaiNormalMissions;
				global::Sekai.ApiData.UserMysekaiVisitSetting userMysekaiVisitSetting;
				global::Sekai.ApiData.UserMysekaiReleaseElement[] userMysekaiReleaseElements;
				global::Sekai.ApiData.UserMysekaiBlueprintShopItem[] userMysekaiBlueprintShopItems;
				global::Sekai.ApiData.UserMysekaiShop[] userMysekaiShops;
				global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount[] userMysekaiBlueprintLendCraftCounts;
				global::Sekai.UserBeginnerMissionBehavior userBeginnerMissionBehavior;
				global::Sekai.ApiData.UserWorldBloomSupportDeck[] userWorldBloomSupportDecks;
				global::Sekai.ApiData.UserWorldBloom[] userWorldBlooms;
				global::Sekai.ApiData.UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice;
				global::Sekai.UserStoryMission userStoryMission;
				global::System.Collections.Generic.List<global::Sekai.UserPlatforms> userPlatforms;
				global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus[] userMysekaiFixtureGameCharacterPerformanceBonuses;
				global::Sekai.ApiData.UserMysekaiCharacterTalk[] userMysekaiCharacterTalks;
				global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames;
				global::Sekai.ApiData.UserMysekaiHousingCompetition[] userMysekaiHousingCompetitions;
				global::Sekai.ApiData.UserBirthdayParty[] userBirthdayParties;
				global::Sekai.ApiData.UserMysekaiSystemFixtureAction[] userMysekaiSystemFixtureActions;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem> userVirtualLiveTransitionItems;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> userCustomMusicScorePublisheds;
				global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse userCustomMusicScoreBookmarks;
				global::Sekai.ApiData.UserRateChoiceGachaWish[] userRateChoiceGachaWishes;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userRegistration = null;
					userGamedata = null;
					userChargedCurrency = null;
					refreshableTypes = null;
					userTutorial = null;
					userConfig = null;
					userAreas = null;
					userCards = null;
					userBonds = null;
					userDecks = null;
					userMusics = null;
					userMusicVocals = null;
					userMusicResults = null;
					userShops = null;
					userPracticeTickets = null;
					userSkillPracticeTickets = null;
					userMaterials = null;
					userVirtualItems = null;
					userVirtualLiveTotalCheerPointRewards = null;
					userGachas = null;
					userGachaBonusPoints = null;
					userUnitEpisodeStatuses = null;
					userSpecialEpisodeStatuses = null;
					userCharacterProfileEpisodeStatuses = null;
					userUnits = null;
					userPresents = null;
					userCostume3dStatuses = null;
					userCostume3dShopItems = null;
					userCharacterCostume3ds = null;
					unreadUserTopics = null;
					userHomeBanners = null;
					userMaterialExchanges = null;
					userGachaCeilExchanges = null;
					userGachaCeilItems = null;
					userGachaCeilExchangeSubstituteCosts = null;
					userBoostItems = null;
					userStamps = null;
					userStampFavoriteTabs = null;
					userStampFavorites = null;
					userCharacters = null;
					userCharacterMissions = null;
					userCharacterMissionStatuses = null;
					userMissionStatuses = null;
					userNormalMissions = null;
					userBeginnerMissions = null;
					userBeginnerMissionV2s = null;
					userLiveMissions = null;
					userEventMissions = null;
					userFixCostumes = null;
					userHonors = null;
					userHonorMissions = null;
					userProfileHonors = null;
					userProfile = null;
					userChallengeLivePlayStatuses = null;
					userChallengeLivePlayDay = null;
					userChallengeLiveSoloDecks = null;
					userChallengeLiveSoloResults = null;
					userChallengeLiveSoloStages = null;
					userChallengeLiveSoloHighScoreRewards = null;
					userCharacterLiveUsageCounts = null;
					userOneTimeBehaviors = null;
					userNews = null;
					userVirtualShops = null;
					userVirtualLiveScheduleStatuses = null;
					userVirtualLiveBeginnerScheduleStatuses = null;
					userArchiveVirtualLiveStatuses = null;
					userVirtualLiveRewards = null;
					userPanelMissionCampaigns = null;
					userPanelMissions = null;
					userPanelMissionSheets = null;
					userPanelMissionAchievedElements = null;
					userAvatar = null;
					userAvatarAccessories = null;
					userAvatarCostumes = null;
					userAvatarSkinColors = null;
					userAvatarCoordinates = null;
					userAvatarMotions = null;
					userAvatarMotionFavorites = null;
					userPenlights = null;
					userLoginBonuses = null;
					userGachaTickets = null;
					userReleaseConditions = null;
					newReleaseConditions = null;
					userPlatformInheritIos = null;
					userPlatformInheritAndroid = null;
					userInherit = null;
					userEvents = null;
					userEventItems = null;
					userEventEpisodeStatuses = null;
					userEventExchanges = null;
					userEventBreakTime = null;
					userMultiLivePenalty = null;
					userBillingRefunds = null;
					userAutoLive = null;
					now = 0L;
					userArchiveEventEpisodeStatuses = null;
					userFriends = null;
					userGachaWishes = null;
					userBoostGranteds = null;
					userBoostReceivables = null;
					userBoostReceived = null;
					userMusicAchievements = null;
					viewableAppeal = null;
					userCustomProfiles = null;
					userCustomProfileCards = null;
					userCustomProfileResources = null;
					userCustomProfileResourceUsages = null;
					userStreamingLiveTickets = null;
					userUsedStreamingLiveTickets = null;
					userVirtualLivePamphlets = null;
					userUnprocessedOrders = null;
					userCustomProfileGachas = null;
					userFriendInvitationCampaigns = null;
					userFriendInvitationCampaignMissionRewardCounts = null;
					userBondsHonors = null;
					userBondsHonorWords = null;
					userHonorBackgrounds = null;
					userHonorWords = null;
					userPreliminaryTournamentLiveResults = null;
					userRankMatchSeasons = null;
					userGiftGachaWishes = null;
					userActionSets = null;
					userCategorizedGachaWishes = null;
					userGachaSelectCharacters = null;
					userBlocks = null;
					userAdRewards = null;
					userMusicMyList = null;
					userGachaFreeResources = null;
					userOfflineEvents = null;
					userColorfulPassV = null;
					userPaidVirtualLives = null;
					userPaidVirtualLiveShopItems = null;
					userPaidVirtualLiveStatuses = null;
					userStoryFavorites = null;
					userBookmarkedStories = null;
					userEventArchiveCompleteReadRewards = null;
					userSerialCodeItems = null;
					userMysekaiTreasureBoxes = null;
					userMysekaiMaterialPossession = null;
					userMysekaiMaterials = null;
					userMysekaiBlueprints = null;
					userMysekaiItems = null;
					userMysekaiTools = null;
					userMysekaiFixtures = null;
					userMysekaiColorfulPass = null;
					userMysekaiCanvases = null;
					userMysekaiHarvestMaps = null;
					userMysekaiGamedata = null;
					userMysekaiStamina = null;
					userMysekaiSiteHousingLayouts = null;
					userMysekaiGates = null;
					userMysekaiGateSkin = null;
					userMysekaiGateCharacters = null;
					userMysekaiGateCommonInfo = null;
					userMysekaiMusicRecords = null;
					userMysekaiMusicPlayFixtureSettings = null;
					userMysekaiConvertSlots = null;
					userMysekaiConvertItemHistories = null;
					userMysekaiPhenomenas = null;
					userMysekaiPhotoDecorations = null;
					userMysekaiPhotos = null;
					userMysekaiSiteHousingPresetSlots = null;
					userMysekaiNormalMissionSheet = null;
					userMysekaiNormalMissions = null;
					userMysekaiVisitSetting = null;
					userMysekaiReleaseElements = null;
					userMysekaiBlueprintShopItems = null;
					userMysekaiShops = null;
					userMysekaiBlueprintLendCraftCounts = null;
					userBeginnerMissionBehavior = null;
					userWorldBloomSupportDecks = null;
					userWorldBlooms = null;
					userLiveCharacterArchiveVoice = null;
					userStoryMission = null;
					userPlatforms = null;
					userMysekaiFixtureGameCharacterPerformanceBonuses = null;
					userMysekaiCharacterTalks = null;
					userPlayerFrames = null;
					userMysekaiHousingCompetitions = null;
					userBirthdayParties = null;
					userMysekaiSystemFixtureActions = null;
					userVirtualLiveTransitionItems = null;
					userCustomMusicScorePublisheds = null;
					userCustomMusicScoreBookmarks = null;
					userRateChoiceGachaWishes = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value))
						{
							if ((uint)value <= 191u)
							{
								switch (value)
								{
								case 191:
									userRateChoiceGachaWishes = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserRateChoiceGachaWish[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 190:
									userCustomMusicScoreBookmarks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 189:
									userCustomMusicScorePublisheds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 188:
									userVirtualLiveTransitionItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 187:
									userMysekaiSystemFixtureActions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiSystemFixtureAction[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 186:
									userBirthdayParties = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserBirthdayParty[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 185:
									userMysekaiHousingCompetitions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiHousingCompetition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 184:
									userPlayerFrames = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserPlayerFrame[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 183:
									userMysekaiCharacterTalks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiCharacterTalk[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 182:
									userMysekaiFixtureGameCharacterPerformanceBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 181:
									userPlatforms = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserPlatforms>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 180:
									userStoryMission = formatterResolver.GetFormatterWithVerify<global::Sekai.UserStoryMission>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 179:
									userLiveCharacterArchiveVoice = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserLiveCharacterArchiveVoice>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 178:
									userWorldBlooms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserWorldBloom[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 177:
									userWorldBloomSupportDecks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserWorldBloomSupportDeck[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 176:
									userBeginnerMissionBehavior = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBeginnerMissionBehavior>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 175:
									userMysekaiBlueprintLendCraftCounts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiBlueprintLendCraftCount[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 174:
									userMysekaiShops = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 173:
									userMysekaiBlueprintShopItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiBlueprintShopItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 172:
									userMysekaiReleaseElements = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiReleaseElement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 171:
									userMysekaiVisitSetting = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiVisitSetting>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 170:
									userMysekaiNormalMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiNormalMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 169:
									userMysekaiNormalMissionSheet = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiNormalMissionSheet>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 168:
									userMysekaiSiteHousingPresetSlots = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 167:
									userMysekaiPhotos = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiPhoto[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 166:
									userMysekaiPhotoDecorations = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiPhotoDecoration[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 165:
									userMysekaiPhenomenas = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiPhenomena[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 164:
									userMysekaiConvertItemHistories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiConvertItemHistory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 163:
									userMysekaiConvertSlots = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiConvertSlot[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 162:
									userMysekaiMusicPlayFixtureSettings = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 161:
									userMysekaiMusicRecords = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiMusicRecord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 160:
									userMysekaiGateCommonInfo = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGateCommonInfo>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 159:
									userMysekaiGateCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGateCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 158:
									userMysekaiGateSkin = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGateSkin>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 157:
									userMysekaiGates = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGate[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 156:
									userMysekaiSiteHousingLayouts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiSiteHousingLayout[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 155:
									userMysekaiStamina = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiStamina>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 154:
									userMysekaiGamedata = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiGamedata>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 153:
									userMysekaiHarvestMaps = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiHarvestMap[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 152:
									userMysekaiCanvases = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiCanvas[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 151:
									userMysekaiColorfulPass = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiColorfulPass>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 150:
									userMysekaiFixtures = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiFixture[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 149:
									userMysekaiTools = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiTool[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 148:
									userMysekaiItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 147:
									userMysekaiBlueprints = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiBlueprint[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 146:
									userMysekaiMaterials = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiMaterial[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 145:
									userMysekaiMaterialPossession = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiMaterialPossession>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 144:
									userMysekaiTreasureBoxes = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserMysekaiTreasureBox[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 143:
									userSerialCodeItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserSerialCodeItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 142:
									userEventArchiveCompleteReadRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventArchiveCompleteReadReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 141:
									userBookmarkedStories = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBookmarkedStory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 140:
									userStoryFavorites = formatterResolver.GetFormatterWithVerify<global::Sekai.StoryFavorite.UserStoryFavorite[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 139:
									userPaidVirtualLiveStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPaidVirtualLiveStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 138:
									userPaidVirtualLiveShopItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPaidVirtualLiveShopItem>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 137:
									userPaidVirtualLives = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPaidVirtualLive>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 136:
									userColorfulPassV = formatterResolver.GetFormatterWithVerify<global::Sekai.UserColorfulPassV2>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 135:
									userOfflineEvents = formatterResolver.GetFormatterWithVerify<global::Sekai.UserOfflineEvent[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 134:
									userGachaFreeResources = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaFreeResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 133:
									userMusicMyList = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicMyList[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 132:
									userAdRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAdReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 131:
									userBlocks = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBlockData[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 130:
									userGachaSelectCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserGachaSelectCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 129:
									userCategorizedGachaWishes = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCategorizedGachaWish[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 128:
									userActionSets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserActionSet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 127:
									userGiftGachaWishes = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGiftGachaWish[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 126:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 125:
									userRankMatchSeasons = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRankMatchSeason[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 124:
									userPreliminaryTournamentLiveResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPreliminaryTournamentLiveResult[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 123:
									userHonorWords = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserHonorWord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 122:
									userHonorBackgrounds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserHonorBackground[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 121:
									userBondsHonorWords = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonorWord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 120:
									userBondsHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 119:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 118:
									userFriendInvitationCampaignMissionRewardCounts = formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendInvitationCampaignMissionRewardCounts[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 117:
									userFriendInvitationCampaigns = formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendInvitationCampaign[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 116:
									userCustomProfileGachas = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCustomProfileGacha[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 115:
									userUnprocessedOrders = formatterResolver.GetFormatterWithVerify<global::Sekai.UserUnprocessedOrder[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 114:
									userVirtualLivePamphlets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLivePamphlet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 113:
									userUsedStreamingLiveTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserUsedStreamingLiveTickets[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 112:
									userStreamingLiveTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserStreamingLiveTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 111:
									userCustomProfileResourceUsages = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfileResourceUsages[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 110:
									userCustomProfileResources = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfileResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 109:
									userCustomProfileCards = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfileCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 108:
									userCustomProfiles = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.UserCustomProfile[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 107:
									viewableAppeal = formatterResolver.GetFormatterWithVerify<global::Sekai.ViewableAppeal>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 106:
									userMusicAchievements = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicAchievement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 105:
									userBoostReceived = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBoostReceived>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 104:
									userBoostReceivables = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBoostReceivables[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 103:
									userBoostGranteds = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBoostGranted[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 102:
									userGachaWishes = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaWish[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 101:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 100:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 99:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 98:
									userFriends = formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriend[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 97:
									userArchiveEventEpisodeStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserArchiveEventEpisodeStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 96:
									now = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
									break;
								case 95:
									userAutoLive = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAutoLive>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 94:
									userBillingRefunds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserBillingRefund>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 93:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 92:
									userMultiLivePenalty = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMultiLivePenalty>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 91:
									userEventBreakTime = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventBreakTime>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 90:
									userEventExchanges = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventExchange[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 89:
									userEventEpisodeStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventEpisodeStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 88:
									userEventItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 87:
									userEvents = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEvent[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 86:
									userInherit = formatterResolver.GetFormatterWithVerify<global::Sekai.UserInherit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 85:
									userPlatformInheritAndroid = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPlatformInherit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 84:
									userPlatformInheritIos = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPlatformInherit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 83:
									newReleaseConditions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserReleaseCondition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 82:
									userReleaseConditions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserReleaseCondition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 81:
									userGachaTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 80:
									userLoginBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserLoginBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 79:
									userPenlights = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPenlight[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 78:
									userAvatarMotionFavorites = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarMotionFavorite[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 77:
									userAvatarMotions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarMotion[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 76:
									userAvatarCoordinates = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarCoordinate[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 75:
									userAvatarSkinColors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarSkinColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 74:
									userAvatarCostumes = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarCostume[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 73:
									userAvatarAccessories = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarAccessory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 72:
									userAvatar = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatar>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 71:
									userPanelMissionAchievedElements = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMissionAchievedElement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 70:
									userPanelMissionSheets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMissionSheet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 69:
									userPanelMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 68:
									userPanelMissionCampaigns = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMissionCampaign[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 67:
									userVirtualLiveRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 66:
									userArchiveVirtualLiveStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserArchiveVirtualLiveStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 65:
									userVirtualLiveBeginnerScheduleStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveBeginnerScheduleStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 64:
									userVirtualLiveScheduleStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveScheduleStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 63:
									userVirtualShops = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 62:
									userNews = formatterResolver.GetFormatterWithVerify<global::Sekai.UserNews[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 61:
									userOneTimeBehaviors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserOneTimeBehavior[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 60:
									userCharacterLiveUsageCounts = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterLiveUsageCount[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 59:
									userChallengeLiveSoloHighScoreRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveHighScoreReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 58:
									userChallengeLiveSoloStages = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloStage[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 57:
									userChallengeLiveSoloResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloResult[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 56:
									userChallengeLiveSoloDecks = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloDeck[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 55:
									userChallengeLivePlayDay = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLivePlayDay>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 54:
									userChallengeLivePlayStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLivePlayStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 53:
									userProfile = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 52:
									userProfileHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 51:
									userHonorMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonorMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 50:
									userHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 49:
									userFixCostumes = formatterResolver.GetFormatterWithVerify<global::Sekai.UserFixCostume[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 48:
									userEventMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 47:
									userLiveMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserLiveMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 46:
									userBeginnerMissionV2s = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBeginnerMissionV2[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 45:
									userBeginnerMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBeginnerMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 44:
									userNormalMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserNormalMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 43:
									userMissionStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMissionStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 42:
									userCharacterMissionStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterMissionV2Status[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 41:
									userCharacterMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterMissionV2[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 40:
									userCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 39:
									userStampFavorites = formatterResolver.GetFormatterWithVerify<global::Sekai.UserStampFavorite[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 38:
									userStampFavoriteTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.UserStampFavoriteTabs[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 37:
									userStamps = formatterResolver.GetFormatterWithVerify<global::Sekai.UserStamp[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 36:
									userBoostItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBoostItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 35:
									userGachaCeilExchangeSubstituteCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaCeilExchangeSubstituteCost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 34:
									userGachaCeilItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaCeilItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 33:
									userGachaCeilExchanges = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaCeilExchange[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 32:
									userMaterialExchanges = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMaterialExchange[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 31:
									userHomeBanners = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHomeBanner[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 30:
									unreadUserTopics = formatterResolver.GetFormatterWithVerify<global::Sekai.UserTopic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 29:
									userCharacterCostume3ds = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterCostume3D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 28:
									userCostume3dShopItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCostume3DShopItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 27:
									userCostume3dStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCostume3DStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 26:
									userPresents = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserPresentData>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 25:
									userUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.UserUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 24:
									userCharacterProfileEpisodeStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 23:
									userSpecialEpisodeStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 22:
									userUnitEpisodeStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 21:
									userGachaBonusPoints = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGachaBonusPoint[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 20:
									userGachas = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGacha[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 19:
									userVirtualLiveTotalCheerPointRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 18:
									userVirtualItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserVirtualItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 17:
									userMaterials = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMaterial[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 16:
									userSkillPracticeTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserSkillPracticeTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 15:
									userPracticeTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPracticeTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 14:
									userShops = formatterResolver.GetFormatterWithVerify<global::Sekai.UserShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 13:
									userMusicResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicResult[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 12:
									userMusicVocals = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 11:
									userMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 10:
									userDecks = formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 9:
									userBonds = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBonds[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 8:
									userCards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 7:
									userAreas = formatterResolver.GetFormatterWithVerify<global::Sekai.UserArea[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 6:
									userConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.UserConfig>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 5:
									userTutorial = formatterResolver.GetFormatterWithVerify<global::Sekai.UserTutorial>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 4:
									refreshableTypes = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 3:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 2:
									userChargedCurrency = formatterResolver.GetFormatterWithVerify<global::Sekai.ChargedCurrency>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 1:
									userGamedata = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGamedata>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								default:
									userRegistration = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRegistration>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								}
							}
							else
							{
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					userRegistration = null;
					userGamedata = null;
					userChargedCurrency = null;
					refreshableTypes = null;
					userTutorial = null;
					userConfig = null;
					userAreas = null;
					userCards = null;
					userBonds = null;
					userDecks = null;
					userMusics = null;
					userMusicVocals = null;
					userMusicResults = null;
					userShops = null;
					userPracticeTickets = null;
					userSkillPracticeTickets = null;
					userMaterials = null;
					userVirtualItems = null;
					userVirtualLiveTotalCheerPointRewards = null;
					userGachas = null;
					userGachaBonusPoints = null;
					userUnitEpisodeStatuses = null;
					userSpecialEpisodeStatuses = null;
					userCharacterProfileEpisodeStatuses = null;
					userUnits = null;
					userPresents = null;
					userCostume3dStatuses = null;
					userCostume3dShopItems = null;
					userCharacterCostume3ds = null;
					unreadUserTopics = null;
					userHomeBanners = null;
					userMaterialExchanges = null;
					userGachaCeilExchanges = null;
					userGachaCeilItems = null;
					userGachaCeilExchangeSubstituteCosts = null;
					userBoostItems = null;
					userStamps = null;
					userStampFavoriteTabs = null;
					userStampFavorites = null;
					userCharacters = null;
					userCharacterMissions = null;
					userCharacterMissionStatuses = null;
					userMissionStatuses = null;
					userNormalMissions = null;
					userBeginnerMissions = null;
					userBeginnerMissionV2s = null;
					userLiveMissions = null;
					userEventMissions = null;
					userFixCostumes = null;
					userHonors = null;
					userHonorMissions = null;
					userProfileHonors = null;
					userProfile = null;
					userChallengeLivePlayStatuses = null;
					userChallengeLivePlayDay = null;
					userChallengeLiveSoloDecks = null;
					userChallengeLiveSoloResults = null;
					userChallengeLiveSoloStages = null;
					userChallengeLiveSoloHighScoreRewards = null;
					userCharacterLiveUsageCounts = null;
					userOneTimeBehaviors = null;
					userNews = null;
					userVirtualShops = null;
					userVirtualLiveScheduleStatuses = null;
					userVirtualLiveBeginnerScheduleStatuses = null;
					userArchiveVirtualLiveStatuses = null;
					userVirtualLiveRewards = null;
					userPanelMissionCampaigns = null;
					userPanelMissions = null;
					userPanelMissionSheets = null;
					userPanelMissionAchievedElements = null;
					userAvatar = null;
					userAvatarAccessories = null;
					userAvatarCostumes = null;
					userAvatarSkinColors = null;
					userAvatarCoordinates = null;
					userAvatarMotions = null;
					userAvatarMotionFavorites = null;
					userPenlights = null;
					userLoginBonuses = null;
					userGachaTickets = null;
					userReleaseConditions = null;
					newReleaseConditions = null;
					userPlatformInheritIos = null;
					userPlatformInheritAndroid = null;
					userInherit = null;
					userEvents = null;
					userEventItems = null;
					userEventEpisodeStatuses = null;
					userEventExchanges = null;
					userEventBreakTime = null;
					userMultiLivePenalty = null;
					userBillingRefunds = null;
					userAutoLive = null;
					now = 0L;
					userArchiveEventEpisodeStatuses = null;
					userFriends = null;
					userGachaWishes = null;
					userBoostGranteds = null;
					userBoostReceivables = null;
					userBoostReceived = null;
					userMusicAchievements = null;
					viewableAppeal = null;
					userCustomProfiles = null;
					userCustomProfileCards = null;
					userCustomProfileResources = null;
					userCustomProfileResourceUsages = null;
					userStreamingLiveTickets = null;
					userUsedStreamingLiveTickets = null;
					userVirtualLivePamphlets = null;
					userUnprocessedOrders = null;
					userCustomProfileGachas = null;
					userFriendInvitationCampaigns = null;
					userFriendInvitationCampaignMissionRewardCounts = null;
					userBondsHonors = null;
					userBondsHonorWords = null;
					userHonorBackgrounds = null;
					userHonorWords = null;
					userPreliminaryTournamentLiveResults = null;
					userRankMatchSeasons = null;
					userGiftGachaWishes = null;
					userActionSets = null;
					userCategorizedGachaWishes = null;
					userGachaSelectCharacters = null;
					userBlocks = null;
					userAdRewards = null;
					userMusicMyList = null;
					userGachaFreeResources = null;
					userOfflineEvents = null;
					userColorfulPassV = null;
					userPaidVirtualLives = null;
					userPaidVirtualLiveShopItems = null;
					userPaidVirtualLiveStatuses = null;
					userStoryFavorites = null;
					userBookmarkedStories = null;
					userEventArchiveCompleteReadRewards = null;
					userSerialCodeItems = null;
					userMysekaiTreasureBoxes = null;
					userMysekaiMaterialPossession = null;
					userMysekaiMaterials = null;
					userMysekaiBlueprints = null;
					userMysekaiItems = null;
					userMysekaiTools = null;
					userMysekaiFixtures = null;
					userMysekaiColorfulPass = null;
					userMysekaiCanvases = null;
					userMysekaiHarvestMaps = null;
					userMysekaiGamedata = null;
					userMysekaiStamina = null;
					userMysekaiSiteHousingLayouts = null;
					userMysekaiGates = null;
					userMysekaiGateSkin = null;
					userMysekaiGateCharacters = null;
					userMysekaiGateCommonInfo = null;
					userMysekaiMusicRecords = null;
					userMysekaiMusicPlayFixtureSettings = null;
					userMysekaiConvertSlots = null;
					userMysekaiConvertItemHistories = null;
					userMysekaiPhenomenas = null;
					userMysekaiPhotoDecorations = null;
					userMysekaiPhotos = null;
					userMysekaiSiteHousingPresetSlots = null;
					userMysekaiNormalMissionSheet = null;
					userMysekaiNormalMissions = null;
					userMysekaiVisitSetting = null;
					userMysekaiReleaseElements = null;
					userMysekaiBlueprintShopItems = null;
					userMysekaiShops = null;
					userMysekaiBlueprintLendCraftCounts = null;
					userBeginnerMissionBehavior = null;
					userWorldBloomSupportDecks = null;
					userWorldBlooms = null;
					userLiveCharacterArchiveVoice = null;
					userStoryMission = null;
					userPlatforms = null;
					userMysekaiFixtureGameCharacterPerformanceBonuses = null;
					userMysekaiCharacterTalks = null;
					userPlayerFrames = null;
					userMysekaiHousingCompetitions = null;
					userBirthdayParties = null;
					userMysekaiSystemFixtureActions = null;
					userVirtualLiveTransitionItems = null;
					userCustomMusicScorePublisheds = null;
					userCustomMusicScoreBookmarks = null;
					userRateChoiceGachaWishes = null;
				}
				readSize = num7 - offset;
				suiteUser = new global::Sekai.SuiteUser();
				suiteUser.userRegistration = userRegistration;
				suiteUser.userGamedata = userGamedata;
				suiteUser.userChargedCurrency = userChargedCurrency;
				suiteUser.refreshableTypes = refreshableTypes;
				suiteUser.userTutorial = userTutorial;
				suiteUser.userConfig = userConfig;
				suiteUser.userAreas = userAreas;
				suiteUser.userCards = userCards;
				suiteUser.userBonds = userBonds;
				suiteUser.userDecks = userDecks;
				suiteUser.userMusics = userMusics;
				suiteUser.userMusicVocals = userMusicVocals;
				suiteUser.userMusicResults = userMusicResults;
				suiteUser.userShops = userShops;
				suiteUser.userPracticeTickets = userPracticeTickets;
				suiteUser.userSkillPracticeTickets = userSkillPracticeTickets;
				suiteUser.userMaterials = userMaterials;
				suiteUser.userVirtualItems = userVirtualItems;
				suiteUser.userVirtualLiveTotalCheerPointRewards = userVirtualLiveTotalCheerPointRewards;
				suiteUser.userGachas = userGachas;
				suiteUser.userGachaBonusPoints = userGachaBonusPoints;
				suiteUser.userUnitEpisodeStatuses = userUnitEpisodeStatuses;
				suiteUser.userSpecialEpisodeStatuses = userSpecialEpisodeStatuses;
				suiteUser.userCharacterProfileEpisodeStatuses = userCharacterProfileEpisodeStatuses;
				suiteUser.userUnits = userUnits;
				suiteUser.userPresents = userPresents;
				suiteUser.userCostume3dStatuses = userCostume3dStatuses;
				suiteUser.userCostume3dShopItems = userCostume3dShopItems;
				suiteUser.userCharacterCostume3ds = userCharacterCostume3ds;
				suiteUser.unreadUserTopics = unreadUserTopics;
				suiteUser.userHomeBanners = userHomeBanners;
				suiteUser.userMaterialExchanges = userMaterialExchanges;
				suiteUser.userGachaCeilExchanges = userGachaCeilExchanges;
				suiteUser.userGachaCeilItems = userGachaCeilItems;
				suiteUser.userGachaCeilExchangeSubstituteCosts = userGachaCeilExchangeSubstituteCosts;
				suiteUser.userBoostItems = userBoostItems;
				suiteUser.userStamps = userStamps;
				suiteUser.UserStampFavoriteTabs = userStampFavoriteTabs;
				suiteUser.userStampFavorites = userStampFavorites;
				suiteUser.userCharacters = userCharacters;
				suiteUser.userCharacterMissions = userCharacterMissions;
				suiteUser.userCharacterMissionStatuses = userCharacterMissionStatuses;
				suiteUser.userMissionStatuses = userMissionStatuses;
				suiteUser.userNormalMissions = userNormalMissions;
				suiteUser.userBeginnerMissions = userBeginnerMissions;
				suiteUser.userBeginnerMissionV2s = userBeginnerMissionV2s;
				suiteUser.userLiveMissions = userLiveMissions;
				suiteUser.userEventMissions = userEventMissions;
				suiteUser.userFixCostumes = userFixCostumes;
				suiteUser.userHonors = userHonors;
				suiteUser.userHonorMissions = userHonorMissions;
				suiteUser.userProfileHonors = userProfileHonors;
				suiteUser.userProfile = userProfile;
				suiteUser.userChallengeLivePlayStatuses = userChallengeLivePlayStatuses;
				suiteUser.userChallengeLivePlayDay = userChallengeLivePlayDay;
				suiteUser.userChallengeLiveSoloDecks = userChallengeLiveSoloDecks;
				suiteUser.userChallengeLiveSoloResults = userChallengeLiveSoloResults;
				suiteUser.userChallengeLiveSoloStages = userChallengeLiveSoloStages;
				suiteUser.userChallengeLiveSoloHighScoreRewards = userChallengeLiveSoloHighScoreRewards;
				suiteUser.userCharacterLiveUsageCounts = userCharacterLiveUsageCounts;
				suiteUser.userOneTimeBehaviors = userOneTimeBehaviors;
				suiteUser.userNews = userNews;
				suiteUser.userVirtualShops = userVirtualShops;
				suiteUser.userVirtualLiveScheduleStatuses = userVirtualLiveScheduleStatuses;
				suiteUser.userVirtualLiveBeginnerScheduleStatuses = userVirtualLiveBeginnerScheduleStatuses;
				suiteUser.userArchiveVirtualLiveStatuses = userArchiveVirtualLiveStatuses;
				suiteUser.userVirtualLiveRewards = userVirtualLiveRewards;
				suiteUser.userPanelMissionCampaigns = userPanelMissionCampaigns;
				suiteUser.userPanelMissions = userPanelMissions;
				suiteUser.userPanelMissionSheets = userPanelMissionSheets;
				suiteUser.userPanelMissionAchievedElements = userPanelMissionAchievedElements;
				suiteUser.userAvatar = userAvatar;
				suiteUser.userAvatarAccessories = userAvatarAccessories;
				suiteUser.userAvatarCostumes = userAvatarCostumes;
				suiteUser.userAvatarSkinColors = userAvatarSkinColors;
				suiteUser.userAvatarCoordinates = userAvatarCoordinates;
				suiteUser.userAvatarMotions = userAvatarMotions;
				suiteUser.userAvatarMotionFavorites = userAvatarMotionFavorites;
				suiteUser.userPenlights = userPenlights;
				suiteUser.userLoginBonuses = userLoginBonuses;
				suiteUser.userGachaTickets = userGachaTickets;
				suiteUser.userReleaseConditions = userReleaseConditions;
				suiteUser.newReleaseConditions = newReleaseConditions;
				suiteUser.userPlatformInheritIos = userPlatformInheritIos;
				suiteUser.userPlatformInheritAndroid = userPlatformInheritAndroid;
				suiteUser.userInherit = userInherit;
				suiteUser.userEvents = userEvents;
				suiteUser.userEventItems = userEventItems;
				suiteUser.userEventEpisodeStatuses = userEventEpisodeStatuses;
				suiteUser.userEventExchanges = userEventExchanges;
				suiteUser.userEventBreakTime = userEventBreakTime;
				suiteUser.userMultiLivePenalty = userMultiLivePenalty;
				suiteUser.userBillingRefunds = userBillingRefunds;
				suiteUser.userAutoLive = userAutoLive;
				suiteUser.now = now;
				suiteUser.userArchiveEventEpisodeStatuses = userArchiveEventEpisodeStatuses;
				suiteUser.userFriends = userFriends;
				suiteUser.userGachaWishes = userGachaWishes;
				suiteUser.userBoostGranteds = userBoostGranteds;
				suiteUser.userBoostReceivables = userBoostReceivables;
				suiteUser.userBoostReceived = userBoostReceived;
				suiteUser.userMusicAchievements = userMusicAchievements;
				suiteUser.viewableAppeal = viewableAppeal;
				suiteUser.userCustomProfiles = userCustomProfiles;
				suiteUser.userCustomProfileCards = userCustomProfileCards;
				suiteUser.userCustomProfileResources = userCustomProfileResources;
				suiteUser.userCustomProfileResourceUsages = userCustomProfileResourceUsages;
				suiteUser.userStreamingLiveTickets = userStreamingLiveTickets;
				suiteUser.userUsedStreamingLiveTickets = userUsedStreamingLiveTickets;
				suiteUser.userVirtualLivePamphlets = userVirtualLivePamphlets;
				suiteUser.userUnprocessedOrders = userUnprocessedOrders;
				suiteUser.userCustomProfileGachas = userCustomProfileGachas;
				suiteUser.userFriendInvitationCampaigns = userFriendInvitationCampaigns;
				suiteUser.userFriendInvitationCampaignMissionRewardCounts = userFriendInvitationCampaignMissionRewardCounts;
				suiteUser.userBondsHonors = userBondsHonors;
				suiteUser.userBondsHonorWords = userBondsHonorWords;
				suiteUser.userHonorBackgrounds = userHonorBackgrounds;
				suiteUser.userHonorWords = userHonorWords;
				suiteUser.userPreliminaryTournamentLiveResults = userPreliminaryTournamentLiveResults;
				suiteUser.userRankMatchSeasons = userRankMatchSeasons;
				suiteUser.userGiftGachaWishes = userGiftGachaWishes;
				suiteUser.userActionSets = userActionSets;
				suiteUser.userCategorizedGachaWishes = userCategorizedGachaWishes;
				suiteUser.userGachaSelectCharacters = userGachaSelectCharacters;
				suiteUser.userBlocks = userBlocks;
				suiteUser.userAdRewards = userAdRewards;
				suiteUser.userMusicMyList = userMusicMyList;
				suiteUser.userGachaFreeResources = userGachaFreeResources;
				suiteUser.userOfflineEvents = userOfflineEvents;
				suiteUser.userColorfulPassV2 = userColorfulPassV;
				suiteUser.userPaidVirtualLives = userPaidVirtualLives;
				suiteUser.userPaidVirtualLiveShopItems = userPaidVirtualLiveShopItems;
				suiteUser.userPaidVirtualLiveStatuses = userPaidVirtualLiveStatuses;
				suiteUser.userStoryFavorites = userStoryFavorites;
				suiteUser.userBookmarkedStories = userBookmarkedStories;
				suiteUser.userEventArchiveCompleteReadRewards = userEventArchiveCompleteReadRewards;
				suiteUser.userSerialCodeItems = userSerialCodeItems;
				suiteUser.userMysekaiTreasureBoxes = userMysekaiTreasureBoxes;
				suiteUser.userMysekaiMaterialPossession = userMysekaiMaterialPossession;
				suiteUser.userMysekaiMaterials = userMysekaiMaterials;
				suiteUser.userMysekaiBlueprints = userMysekaiBlueprints;
				suiteUser.userMysekaiItems = userMysekaiItems;
				suiteUser.userMysekaiTools = userMysekaiTools;
				suiteUser.userMysekaiFixtures = userMysekaiFixtures;
				suiteUser.userMysekaiColorfulPass = userMysekaiColorfulPass;
				suiteUser.userMysekaiCanvases = userMysekaiCanvases;
				suiteUser.userMysekaiHarvestMaps = userMysekaiHarvestMaps;
				suiteUser.userMysekaiGamedata = userMysekaiGamedata;
				suiteUser.userMysekaiStamina = userMysekaiStamina;
				suiteUser.userMysekaiSiteHousingLayouts = userMysekaiSiteHousingLayouts;
				suiteUser.userMysekaiGates = userMysekaiGates;
				suiteUser.userMysekaiGateSkin = userMysekaiGateSkin;
				suiteUser.userMysekaiGateCharacters = userMysekaiGateCharacters;
				suiteUser.userMysekaiGateCommonInfo = userMysekaiGateCommonInfo;
				suiteUser.userMysekaiMusicRecords = userMysekaiMusicRecords;
				suiteUser.userMysekaiMusicPlayFixtureSettings = userMysekaiMusicPlayFixtureSettings;
				suiteUser.userMysekaiConvertSlots = userMysekaiConvertSlots;
				suiteUser.userMysekaiConvertItemHistories = userMysekaiConvertItemHistories;
				suiteUser.userMysekaiPhenomenas = userMysekaiPhenomenas;
				suiteUser.userMysekaiPhotoDecorations = userMysekaiPhotoDecorations;
				suiteUser.userMysekaiPhotos = userMysekaiPhotos;
				suiteUser.userMysekaiSiteHousingPresetSlots = userMysekaiSiteHousingPresetSlots;
				suiteUser.userMysekaiNormalMissionSheet = userMysekaiNormalMissionSheet;
				suiteUser.userMysekaiNormalMissions = userMysekaiNormalMissions;
				suiteUser.userMysekaiVisitSetting = userMysekaiVisitSetting;
				suiteUser.userMysekaiReleaseElements = userMysekaiReleaseElements;
				suiteUser.userMysekaiBlueprintShopItems = userMysekaiBlueprintShopItems;
				suiteUser.userMysekaiShops = userMysekaiShops;
				suiteUser.userMysekaiBlueprintLendCraftCounts = userMysekaiBlueprintLendCraftCounts;
				suiteUser.userBeginnerMissionBehavior = userBeginnerMissionBehavior;
				suiteUser.userWorldBloomSupportDecks = userWorldBloomSupportDecks;
				suiteUser.userWorldBlooms = userWorldBlooms;
				suiteUser.userLiveCharacterArchiveVoice = userLiveCharacterArchiveVoice;
				suiteUser.userStoryMission = userStoryMission;
				suiteUser.userPlatforms = userPlatforms;
				suiteUser.userMysekaiFixtureGameCharacterPerformanceBonuses = userMysekaiFixtureGameCharacterPerformanceBonuses;
				suiteUser.userMysekaiCharacterTalks = userMysekaiCharacterTalks;
				suiteUser.userPlayerFrames = userPlayerFrames;
				suiteUser.userMysekaiHousingCompetitions = userMysekaiHousingCompetitions;
				suiteUser.userBirthdayParties = userBirthdayParties;
				suiteUser.userMysekaiSystemFixtureActions = userMysekaiSystemFixtureActions;
				suiteUser.userVirtualLiveTransitionItems = userVirtualLiveTransitionItems;
				suiteUser.userCustomMusicScorePublisheds = userCustomMusicScorePublisheds;
				suiteUser.userCustomMusicScoreBookmarks = userCustomMusicScoreBookmarks;
				suiteUser.userRateChoiceGachaWishes = userRateChoiceGachaWishes;
			}
			return suiteUser;
		}
	}
}
