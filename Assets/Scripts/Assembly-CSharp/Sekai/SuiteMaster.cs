using System.Collections.Generic;
using MessagePack;
using Sekai.ApiData;

using Sekai.CustomProfile;


namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class SuiteMaster
	{
		[global::MessagePack.KeyAttribute("gameCharacters")]
		public MasterGameCharacter[] gameCharacters;

		[global::MessagePack.KeyAttribute("outsideCharacters")]
		public MasterOutsideCharacter[] outsideCharacters;

		[global::MessagePack.KeyAttribute("unitProfiles")]
		public MasterUnitProfile[] unitProfiles;

		[global::MessagePack.KeyAttribute("actionSets")]
		public MasterActionSet[] actionSets;

		[global::MessagePack.KeyAttribute("areas")]
		public MasterArea[] areas;

		[global::MessagePack.KeyAttribute("character2ds")]
		public MasterCharacter2D[] character2ds;

		[global::MessagePack.KeyAttribute("cards")]
		public MasterCard[] cards;

		[global::MessagePack.KeyAttribute("skills")]
		public MasterSkill[] skills;

		[global::MessagePack.KeyAttribute("cardEpisodes")]
		public MasterCardEpisode[] cardEpisodes;

		[global::MessagePack.KeyAttribute("cardRarities")]
		public MasterCardRarity[] cardRarities;

		[global::MessagePack.KeyAttribute("cardSupplies")]
		public global::Sekai.ApiData.MasterCardSupply[] cardSupplies;

		[global::MessagePack.KeyAttribute("cardSupplyGroups")]
		public global::Sekai.ApiData.MasterCardSupplyGroup[] cardSupplyGroups;

		[global::MessagePack.KeyAttribute("musics")]
		public MasterMusic[] musics;

		[global::MessagePack.KeyAttribute("musicArtists")]
		public MasterMusicArtist[] musicArtists;

		[global::MessagePack.KeyAttribute("musicTags")]
		public MasterMusicTag[] musicTags;

		[global::MessagePack.KeyAttribute("musicCollaborations")]
		public MasterMusicCollaboration[] musicCollaborations;

		[global::MessagePack.KeyAttribute("musicDifficulties")]
		public MasterMusicDifficulty[] musicDifficulties;

		[global::MessagePack.KeyAttribute("musicVocals")]
		public MasterMusicVocal[] musicVocals;

		[global::MessagePack.KeyAttribute("musicAchievements")]
		public MasterMusicAchievement[] musicAchievements;

		[global::MessagePack.KeyAttribute("musicDanceMembers")]
		public MasterMusicDanceMembers[] musicDanceMembers;

		[global::MessagePack.KeyAttribute("musicVideoCharacters")]
		public MasterMusicVideoCharacter[] musicVideoCharacters;

		[global::MessagePack.KeyAttribute("releaseConditions")]
		public MasterReleaseCondition[] releaseConditions;

		[global::MessagePack.KeyAttribute("playLevelScores")]
		public MasterPlayLevelScore[] playLevelScores;

		[global::MessagePack.KeyAttribute("shops")]
		public MasterShop[] shops;

		[global::MessagePack.KeyAttribute("shopItems")]
		public MasterShopItem[] shopItems;

		[global::MessagePack.KeyAttribute("costume3dShopItems")]
		public MasterCostume3DShopItem[] costume3dShopItems;

		[global::MessagePack.KeyAttribute("areaItems")]
		public MasterAreaItem[] areaItems;

		[global::MessagePack.KeyAttribute("areaItemLevels")]
		public MasterAreaItemLevel[] areaItemLevels;

		[global::MessagePack.KeyAttribute("materials")]
		public MasterMaterial[] materials;

		[global::MessagePack.KeyAttribute("ingamePlayLevels")]
		public MasterIngamePlayLevels[] ingamePlayLevels;

		[global::MessagePack.KeyAttribute("ingameNotes")]
		public MasterIngameNotes[] ingameNotes;

		[global::MessagePack.KeyAttribute("ingameNoteJudges")]
		public MasterIngameNoteJudges[] ingameNoteJudges;

		[global::MessagePack.KeyAttribute("ingameCombos")]
		public MasterIngameCombos[] ingameCombos;

		[global::MessagePack.KeyAttribute("ingameCutins")]
		public MasterIngameCutins[] ingameCutins;

		[global::MessagePack.KeyAttribute("ingameCutinCharacters")]
		public MasterIngameCutinCharacters[] ingameCutinCharacters;

		[global::MessagePack.KeyAttribute("ingameJudgeFrames")]
		public MasterIngameJudgeFrame[] ingameJudgeFrames;

		[global::MessagePack.KeyAttribute("gachas")]
		public MasterGacha[] gachas;

		[global::MessagePack.KeyAttribute("gachaBonuses")]
		public MasterGachaBonus[] gachaBonuses;

		[global::MessagePack.KeyAttribute("gachaBonusPoints")]
		public MasterGachaBonusPoint[] gachaBonusPoints;

		[global::MessagePack.KeyAttribute("gachaExtras")]
		public MasterGachaExtra[] gachaExtras;

		[global::MessagePack.KeyAttribute("gachaTabs")]
		public MasterGachaTabParent[] gachaTabs;

		[global::MessagePack.KeyAttribute("gachaBonusItemReceivableRewards")]
		public global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup[] gachaBonusItemReceivableRewards;

		[global::MessagePack.KeyAttribute("gachaBonusRewardItemGroups")]
		public global::Sekai.ApiData.MasterGachaBonusRewardItemGroup[] gachaBonusRewardItemGroups;

		[global::MessagePack.KeyAttribute("gachaFreebieGroups")]
		public MasterGachaFreebieGroup[] gachaFreebieGroups;

		[global::MessagePack.KeyAttribute("gachaCharacterBonuses")]
		public MasterGachaCharacterBonus[] gachaCharacterBonuses;

		[global::MessagePack.KeyAttribute("rateChoiceGachaWishes")]
		public global::Sekai.ApiData.MasterRateChoiceGachaWish[] rateChoiceGachaWishes;

		[global::MessagePack.KeyAttribute("customProfileGachaTabs")]
		public MasterCustomProfileGachaTabParent[] customProfileGachaTabs;

		[global::MessagePack.KeyAttribute("giftGachaExchanges")]
		public MasterGiftGachaExchange[] giftGachaExchanges;

		[global::MessagePack.KeyAttribute("practiceTickets")]
		public MasterPracticeTicket[] practiceTickets;

		[global::MessagePack.KeyAttribute("skillPracticeTickets")]
		public MasterSkillPracticeTicket[] skillPracticeTickets;

		[global::MessagePack.KeyAttribute("levels")]
		public MasterLevel[] levels;

		[global::MessagePack.KeyAttribute("unitStoryEpisodeGroups")]
		public MasterUnitStoryEpisodeGroup[] unitStoryEpisodeGroups;

		[global::MessagePack.KeyAttribute("unitStories")]
		public MasterUnitStory[] unitStories;

		[global::MessagePack.KeyAttribute("specialStories")]
		public MasterSpecialStory[] specialStories;

		[global::MessagePack.KeyAttribute("configs")]
		public MasterConfig[] configs;

		[global::MessagePack.KeyAttribute("costume3ds")]
		public MasterCostume3D[] costume3ds;

		[global::MessagePack.KeyAttribute("costume3dModels")]
		public MasterCostume3DModel[] costume3dModels;

		[global::MessagePack.KeyAttribute("costume3dModelNotAvailablePatterns")]
		public global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] costume3dModelNotAvailablePatterns;

		[global::MessagePack.KeyAttribute("costume3dModelDefaultHairs")]
		public global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] costume3dModelDefaultHairs;

		[global::MessagePack.KeyAttribute("cardCostume3ds")]
		public MasterCardCostume3D[] cardCostume3ds;

		[global::MessagePack.KeyAttribute("costume2ds")]
		public global::Sekai.ApiData.MasterCostume2d[] costume2ds;

		[global::MessagePack.KeyAttribute("customProfileCollectionResourceUnits")]
		public global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit[] customProfileCollectionResourceUnits;

		[global::MessagePack.KeyAttribute("topics")]
		public MasterTopic[] topics;

		[global::MessagePack.KeyAttribute("ruleSlides")]
		public MasterRuleSlide[] ruleSlides;

		[global::MessagePack.KeyAttribute("liveStages")]
		public MasterLiveStage[] liveStages;

		[global::MessagePack.KeyAttribute("multiLiveLobbies")]
		public MasterMultiLiveLobby[] multiLiveLobbies;

		[global::MessagePack.KeyAttribute("masterLessons")]
		public MasterMasterLesson[] masterLessons;

		[global::MessagePack.KeyAttribute("masterLessonRewards")]
		public MasterMasterLessonReward[] masterLessonRewards;

		[global::MessagePack.KeyAttribute("cardSkillCosts")]
		public MasterCardSkillCost[] cardSkillCosts;

		[global::MessagePack.KeyAttribute("cardExchangeResources")]
		public MasterCardExchangeResource[] cardExchangeResources;

		[global::MessagePack.KeyAttribute("materialExchangeSummaries")]
		public global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> materialExchangeSummaries;

		[global::MessagePack.KeyAttribute("homeExchangeButtons")]
		public global::Sekai.ApiData.MasterHomeExchangeButton[] homeExchangeButtons;

		[global::MessagePack.KeyAttribute("jewelBehaviors")]
		public MasterJewelBehavior[] jewelBehaviors;

		[global::MessagePack.KeyAttribute("boostItems")]
		public MasterBoostItem[] boostItems;

		[global::MessagePack.KeyAttribute("googleAchievements")]
		public global::Sekai.ApiData.MasterGoogleAchievement[] googleAchievements;

		[global::MessagePack.KeyAttribute("stamps")]
		public MasterStamp[] stamps;

		[global::MessagePack.KeyAttribute("characterRanks")]
		public MasterCharacterRank[] characterRanks;

		

		[global::MessagePack.KeyAttribute("systemLive2ds")]
		public MasterSystemLive2D[] systemLive2ds;

		[global::MessagePack.KeyAttribute("normalMissions")]
		public MasterNormalMission[] normalMissions;

		[global::MessagePack.KeyAttribute("beginnerMissions")]
		public MasterBeginnerMission[] beginnerMissions;

		[global::MessagePack.KeyAttribute("beginnerMissionV2s")]
		public MasterBeginnerMissionV2[] beginnerMissionV2s;

		[global::MessagePack.KeyAttribute("honorMissions")]
		public MasterHonorMission[] honorMissions;

		[global::MessagePack.KeyAttribute("honorMissionTypeOrders")]
		public MasterHonorMissionTypeOrder[] honorMissionTypeOrders;

		[global::MessagePack.KeyAttribute("eventMissions")]
		public MasterEventMission[] eventMissions;

		[global::MessagePack.KeyAttribute("eventMissionSelectableRewards")]
		public MasterEventMissionSelectableReward[] EventMissionSelectableRewards;

		[global::MessagePack.KeyAttribute("liveMissions")]
		public MasterLiveMission[] liveMissions;

		[global::MessagePack.KeyAttribute("liveMissionPeriods")]
		public MasterLiveMissionPeriod[] liveMissionPeriods;

		[global::MessagePack.KeyAttribute("penlights")]
		public MasterPenlight[] penlights;

		[global::MessagePack.KeyAttribute("penlightColors")]
		public MasterPenlightColor[] penlightColors;

		[global::MessagePack.KeyAttribute("resourceBoxes")]
		public MasterResourceBox[] resourceBoxes;

		[global::MessagePack.KeyAttribute("areaPlaylists")]
		public MasterAreaPlaylist[] areaPlaylists;

		[global::MessagePack.KeyAttribute("tips")]
		public MasterTip[] tips;

		[global::MessagePack.KeyAttribute("gachaCeilItems")]
		public MasterGachaCeilItem[] gachaCeilItems;

		[global::MessagePack.KeyAttribute("gachaCeilExchangeSummaries")]
		public MasterGachaCeilExchangeSummary[] gachaCeilExchangeSummaries;

		[global::MessagePack.KeyAttribute("playerRankRewards")]
		public MasterPlayerRankReward[] playerRankRewards;

		[global::MessagePack.KeyAttribute("characterProfiles")]
		public MasterCharacterProfile[] characterProfiles;

		[global::MessagePack.KeyAttribute("honors")]
		public MasterHonor[] honors;

		[global::MessagePack.KeyAttribute("honorGroups")]
		public MasterHonorGroup[] honorGroups;

		[global::MessagePack.KeyAttribute("challengeLives")]
		public MasterChallengeLive[] challengeLives;

		[global::MessagePack.KeyAttribute("challengeLiveDecks")]
		public MasterChallengeLiveDeck[] challengeLiveDecks;

		[global::MessagePack.KeyAttribute("challengeLiveStages")]
		public MasterChallengeLiveStage[] challengeLiveStages;

		[global::MessagePack.KeyAttribute("challengeLiveStageExs")]
		public MasterChallengeLiveStageEx[] challengeLiveStageExs;

		[global::MessagePack.KeyAttribute("challengeLiveHighScoreRewards")]
		public MasterChallengeLiveHighScoreReward[] challengeLiveHighScoreRewards;

		[global::MessagePack.KeyAttribute("challengeLiveCharacters")]
		public MasterChallengeLiveCharacter[] challengeLiveCharacters;

		[global::MessagePack.KeyAttribute("challengeLivePlayDayRewardPeriods")]
		public MasterChallengeLivePlayDayRewardPeriod[] challengeLivePlayDayRewardPeriods;

		[global::MessagePack.KeyAttribute("virtualLives")]
		public MasterVirtualLive[] virtualLives;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessages")]
		public MasterVirtualLiveCheerMessage[] virtualLiveCheerMessages;

		[global::MessagePack.KeyAttribute("panelMissionCampaigns")]
		public MasterPanelMissionCampaign[] panelMissionCampaigns;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessageDisplayLimits")]
		public MasterVirtualLiveCheerMessageDisplayLimit[] virtualLiveCheerMessageDisplayLimits;

		[global::MessagePack.KeyAttribute("gameCharacterUnits")]
		public MasterGameCharacterUnit[] gameCharacterUnits;

		[global::MessagePack.KeyAttribute("wordings")]
		public MasterWording[] wordings;

		[global::MessagePack.KeyAttribute("avatarAccessories")]
		public MasterAvatarAccessory[] avatarAccessories;

		[global::MessagePack.KeyAttribute("avatarCostumes")]
		public MasterAvatarCostume[] avatarCostumes;

		[global::MessagePack.KeyAttribute("avatarMotions")]
		public MasterAvatarMotion[] avatarMotions;

		[global::MessagePack.KeyAttribute("avatarSkinColors")]
		public MasterAvatarSkinColor[] avatarSkinColors;

		[global::MessagePack.KeyAttribute("avatarCoordinates")]
		public MasterAvatarCoordinate[] avatarCoordinates;

		[global::MessagePack.KeyAttribute("virtualShops")]
		public MasterVirtualShop[] virtualShops;

		[global::MessagePack.KeyAttribute("virtualItems")]
		public MasterVirtualItem[] virtualItems;

		[global::MessagePack.KeyAttribute("ngWords")]
		public MasterNGWord[] ngWords;

		[global::MessagePack.KeyAttribute("character3ds")]
		public MasterCharacter3D[] character3ds;

		[global::MessagePack.KeyAttribute("billingShopItems")]
		public MasterBillingShopItem[] billingShopItems;

		[global::MessagePack.KeyAttribute("billingShopItemGroups")]
		public MasterBillingShopItemGroup[] billingShopItemGroups;

		[global::MessagePack.KeyAttribute("billingShopItemExchangeCosts")]
		public MasterBillingShopItemExchangeCost[] billingShopItemExchangeCosts;

		[global::MessagePack.KeyAttribute("billingProducts")]
		public MasterBiilingProduct[] billingProducts;

		[global::MessagePack.KeyAttribute("colorfulPasses")]
		public MasterColorfulPass[] colorfulPasses;

		[global::MessagePack.KeyAttribute("colorfulPassV2s")]
		public MasterColorfulPassV2[] colorfulPassV2s;

		[global::MessagePack.KeyAttribute("liveMissionPasses")]
		public MasterLiveMissionPath[] liveMissionPasses;

		[global::MessagePack.KeyAttribute("loginBonuses")]
		public MasterLoginBonus[] loginBonuses;

		[global::MessagePack.KeyAttribute("beginnerLoginBonuses")]
		public MasterBeginnerLoginBonus[] beginnerLoginBonuses;

		[global::MessagePack.KeyAttribute("beginnerLoginBonusSummaries")]
		public MasterBeginnerLoginBonusSummary[] beginnerLoginBonusSummaries;

		[global::MessagePack.KeyAttribute("limitedLoginBonuses")]
		public MasterLimitedLoginBonus[] limitedLoginBonuses;

		[global::MessagePack.KeyAttribute("loginBonusLive2ds")]
		public MasterLoginBonusLive2D[] loginBonusLive2ds;

		[global::MessagePack.KeyAttribute("gachaTickets")]
		public MasterGachaTicket[] gachaTickets;

		[global::MessagePack.KeyAttribute("facilities")]
		public MasterFacility[] facilities;

		[global::MessagePack.KeyAttribute("boosts")]
		public MasterBoost[] boosts;

		[global::MessagePack.KeyAttribute("episodeCharacters")]
		public MasterEpisodeCharacter[] episodeCharacters;

		[global::MessagePack.KeyAttribute("episodeBackgroundMusics")]
		public MasterEpisodeBackgroundMusic[] episodeBackgroundMusics;

		[global::MessagePack.KeyAttribute("episodeMusicVideoCostumes")]
		public MasterEpisodeMusicVideoCostume[] episodeMusicVideoCostumes;

		[global::MessagePack.KeyAttribute("events")]
		public MasterEvent[] events;

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("eventDeckBonuses")]
		public MasterEventDeckBonus[] eventDeckBonuses;

		[global::MessagePack.KeyAttribute("eventShuffleUnitBonuses")]
		public global::Sekai.ApiData.MasterEventShuffleUnitBonus[] eventShuffleUnitBonuses;

		[global::MessagePack.KeyAttribute("eventRarityBonusRates")]
		public MasterEventRarityBonusRate[] eventRarityBonusRates;

		[global::MessagePack.KeyAttribute("eventItems")]
		public MasterEventItem[] eventItems;

		[global::MessagePack.KeyAttribute("eventStories")]
		public MasterEventStory[] eventStories;

		[global::MessagePack.KeyAttribute("eventExchangeSummaries")]
		public MasterEventExchangeSummary[] eventExchangeSummaries;

		[global::MessagePack.KeyAttribute("preliminaryTournaments")]
		public MasterPreliminaryTournament[] preliminaryTournaments;

		[global::MessagePack.KeyAttribute("eventStoryUnits")]
		public MasterEventStoryUnit[] eventStoryUnits;

		[global::MessagePack.KeyAttribute("eventCards")]
		public MasterEventCard[] eventCards;

		[global::MessagePack.KeyAttribute("eventMusics")]
		public MasterEventMusic[] eventMusics;

		[global::MessagePack.KeyAttribute("eventBreakTimes")]
		public global::Sekai.ApiData.MasterEventBreakTime[] eventBreakTimes;

		[global::MessagePack.KeyAttribute("eventBreakTimeMysekaiStaminas")]
		public global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina[] eventBreakTimeMysekaiStaminas;

		[global::MessagePack.KeyAttribute("boostPresents")]
		public MasterBoostPresent[] boostPresents;

		[global::MessagePack.KeyAttribute("boostPresentCosts")]
		public MasterBoostPresentCost[] boostPresentCosts;

		[global::MessagePack.KeyAttribute("appeals")]
		public MasterAppeal[] appeals;

		[global::MessagePack.KeyAttribute("gameCharacterUnit3dMotions")]
		public MasterGameCharacterUnit3DMotion[] gameCharacterUnit3dMotions;

		[global::MessagePack.KeyAttribute("streamingLiveBgms")]
		public MasterStreamingLiveBGM[] streamingLiveBgms;

		[global::MessagePack.KeyAttribute("customProfileTextColors")]
		public global::Sekai.CustomProfile.MasterTextColor[] customProfileTextColors;

		[global::MessagePack.KeyAttribute("customProfilePlayerInfoResources")]
		public global::Sekai.CustomProfile.MasterResource[] customProfilePlayerInfoResources;

		[global::MessagePack.KeyAttribute("customProfileGeneralBackgroundResources")]
		public global::Sekai.CustomProfile.MasterResource[] customProfileGeneralBackgroundResources;

		[global::MessagePack.KeyAttribute("customProfileStoryBackgroundResources")]
		public global::Sekai.CustomProfile.MasterResource[] customProfileStoryBackgroundResources;

		[global::MessagePack.KeyAttribute("customProfileCollectionResources")]
		public global::Sekai.CustomProfile.MasterResource[] customProfileCollectionResources;

		[global::MessagePack.KeyAttribute("customProfileMemberStandingPictureResources")]
		public global::Sekai.CustomProfile.MasterResource[] customProfileMemberStandingPictureResources;

		[global::MessagePack.KeyAttribute("customProfileShapeResources")]
		public global::Sekai.CustomProfile.MasterResource[] customProfileShapeResources;

		[global::MessagePack.KeyAttribute("customProfileTextFonts")]
		public global::Sekai.CustomProfile.MasterFont[] customProfileTextFonts;

		[global::MessagePack.KeyAttribute("customProfileMemberResourceExcludeCards")]
		public global::Sekai.CustomProfile.MasterResourceExcludeCard[] customProfileMemberResourceExcludeCards;

		[global::MessagePack.KeyAttribute("customProfileEtcResources")]
		public global::Sekai.CustomProfile.MasterResource[] customProfileEtcResources;

		[global::MessagePack.KeyAttribute("customProfileCharacterIconResources")]
		public MasterCustomProfileCharacterIconResource[] customProfileCharacterIconResources;

		[global::MessagePack.KeyAttribute("customProfileMaterialResources")]
		public MasterCustomProfileMaterialResource[] customProfileMaterialResources;

		[global::MessagePack.KeyAttribute("customProfileUserInterfaceIconResources")]
		public MasterCustomProfileUserInterfaceIconResource[] customProfileUserInterfaceIconResources;

		[global::MessagePack.KeyAttribute("customProfileGachas")]
		public global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha[] customProfileGachas;

		[global::MessagePack.KeyAttribute("customProfileGachaShops")]
		public global::Sekai.ApiData.MasterCustomProfileGachaShop[] customProfileGachaShops;

		[global::MessagePack.KeyAttribute("collectionShopTabs")]
		public global::Sekai.ApiData.MasterCollectionShopTab[] collectionShopTabs;

		[global::MessagePack.KeyAttribute("virtualLiveTickets")]
		public MasterStreamingLiveTicket[] streamingLiveTickets;

		[global::MessagePack.KeyAttribute("bondsHonorWords")]
		public MasterBondsHonorWord[] bondsHonorWords;

		[global::MessagePack.KeyAttribute("honorBackgrounds")]
		public global::Sekai.ApiData.MasterHonorBackground[] honorBackgrounds;

		[global::MessagePack.KeyAttribute("honorWords")]
		public global::Sekai.ApiData.MasterHonorWord[] honorWords;

		[global::MessagePack.KeyAttribute("friendInvitationCampaigns")]
		public MasterFriendInvitationCampaign[] friendInvitationCampaigns;

		

		

		

		

		

		[global::MessagePack.KeyAttribute("bondsHonors")]
		public MasterBondsHonor[] bondsHonors;

		[global::MessagePack.KeyAttribute("specialSeasons")]
		public MasterSpecialSeason[] specialSeasons;

		[global::MessagePack.KeyAttribute("specialSeasonAreas")]
		public MasterSpecialSeasonArea[] specialSeasonAreas;

		[global::MessagePack.KeyAttribute("bonds")]
		public MasterBond[] bonds;

		[global::MessagePack.KeyAttribute("bondsRewards")]
		public MasterBondsReward[] bondsRewards;

		[global::MessagePack.KeyAttribute("bondsLive2ds")]
		public MasterBondLive2d[] bondLive2ds;

		[global::MessagePack.KeyAttribute("bondsRankUpLive2ds")]
		public MasterBondRankUpLive2d[] bondRankUpLive2ds;

		[global::MessagePack.KeyAttribute("virtualBoothShops")]
		public MasterVirtualBoothShop[] virtualBoothShops;

		[global::MessagePack.KeyAttribute("clientConfigs")]
		public MasterClientConfig[] clientConfigs;

		[global::MessagePack.KeyAttribute("ingameNoteJudgeTechnicalScores")]
		public MasterIngameNoteJudgeTechnicalScore[] ingameNoteJudgeTechnicalScores;

		[global::MessagePack.KeyAttribute("rankMatchPenalties")]
		public MasterRankMatchPenalty[] rankMatchPenalty;

		[global::MessagePack.KeyAttribute("rankMatchPlacements")]
		public MasterRankMatchPlacement[] rankMatchPlacement;

		[global::MessagePack.KeyAttribute("rankMatchBonusPointConditions")]
		public MasterRankMatchBonusPointCondition[] rankMatchBonusPointCondition;

		[global::MessagePack.KeyAttribute("rankMatchTiers")]
		public MasterRankMatchTier[] rankMatchTier;

		[global::MessagePack.KeyAttribute("rankMatchGrades")]
		public MasterRankMatchGrade[] rankMatchGrade;

		[global::MessagePack.KeyAttribute("rankMatchClasses")]
		public MasterRankMatchClass[] rankMatchClass;

		[global::MessagePack.KeyAttribute("rankMatchSeasons")]
		public MasterRankMatchSeason[] rankMatchSeason;

		[global::MessagePack.KeyAttribute("rankMatchTierBonusPoints")]
		public MasterRankMatchTierBonusPoint[] rankMatchTierBonusPoints;

		[global::MessagePack.KeyAttribute("virtualLivePamphlets")]
		public MasterVirtualLivePamphlet[] virtualLivePamphlets;

		[global::MessagePack.KeyAttribute("musicAssetVariants")]
		public MasterMusicAssetVariant[] musicAssetVariants;

		[global::MessagePack.KeyAttribute("musicCategories")]
		public global::Sekai.ApiData.MasterMusicCategory[] musicCategories;

		[global::MessagePack.KeyAttribute("musicOriginals")]
		public MasterMusicOriginal[] musicOriginals;

		[global::MessagePack.KeyAttribute("limitedTitleScreens")]
		public MasterLimitedTitleScreen[] limitedTitleScreens;

		[global::MessagePack.KeyAttribute("characterMissionV2s")]
		public MasterCharacterMissionV2[] characterMissionV2s;

		[global::MessagePack.KeyAttribute("characterMissionV2ExJsons")]
		public MasterCharacterMissionV2Ex[] characterMissionV2Exs;

		[global::MessagePack.KeyAttribute("characterMissionV2ParameterGroups")]
		public MasterCharacterMissionV2ParameterGroup[] characterMissionV2ParameterGroups;

		[global::MessagePack.KeyAttribute("characterMissionV2AreaItems")]
		public MasterCharacterMissionV2AreaItem[] characterMissionV2AreaItems;

		[global::MessagePack.KeyAttribute("paidVirtualLives")]
		public MasterPaidVirtualLive[] paidVirtualLives;

		[global::MessagePack.KeyAttribute("streamingLiveArchives")]
		public MasterStreamingLiveArchive[] streamingLiveArchives;

		[global::MessagePack.KeyAttribute("paidVirtualLiveShopItems")]
		public MasterPaidVirtualLiveShopItem[] paidVirtualLiveShopItems;

		[global::MessagePack.KeyAttribute("streamingLiveCategory")]
		public MasterStreamingLiveCategory[] streamingLiveCategory;

		[global::MessagePack.KeyAttribute("paidVirtualLiveShopItemGroups")]
		public MasterPaidVirtualLiveShopItemGroup[] paidVirtualLiveShopItemGroups;

		[global::MessagePack.KeyAttribute("limitedTimeMusics")]
		public global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics;

		[global::MessagePack.KeyAttribute("worldBlooms")]
		public global::Sekai.ApiData.MasterWorldBloom[] worldBlooms;

		[global::MessagePack.KeyAttribute("virtualItemRelations")]
		public MasterVirtualItemRelation[] virtualItemRelations;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessageRelations")]
		public MasterVirtualLiveCheerMessageRelation[] virtualLiveCheerMessageRelations;

		[global::MessagePack.KeyAttribute("another3dmvCutIns")]
		public MasterAnother3dmvCutIn[] another3dmvCutIns;

		[global::MessagePack.KeyAttribute("worldBloomSupportDeckBonuses")]
		public global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[] worldBloomSupportDeckBonuses;

		[global::MessagePack.KeyAttribute("worldBloomChapterRankingRewardRanges")]
		public global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[] worldBloomChapterRankingRewardRanges;

		[global::MessagePack.KeyAttribute("cardExtras")]
		public MasterCardExtra[] cardExtras;

		[global::MessagePack.KeyAttribute("subGameCharacters")]
		public MasterSubGameCharacter[] subGameCharacters;

		[global::MessagePack.KeyAttribute("musicSoundTracks")]
		public global::Sekai.ApiData.MasterMusicSoundTrack[] musicSoundTracks;

		[global::MessagePack.KeyAttribute("musicSoundTrackCategories")]
		public global::Sekai.ApiData.MasterMusicSoundTrackCategory[] musicSoundTrackCategories;

		[global::MessagePack.KeyAttribute("characterArchiveVoices")]
		public global::Sekai.ApiData.MasterCharacterArchiveVoice[] characterArchiveVoices;

		[global::MessagePack.KeyAttribute("characterArchiveVoiceTags")]
		public global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[] characterArchiveVoiceTags;

		[global::MessagePack.KeyAttribute("liveClearVoices")]
		public global::Sekai.ApiData.MasterLiveClearVoice[] liveClearVoices;

		[global::MessagePack.KeyAttribute("adRewards")]
		public MasterAdReward[] adRewards;

		[global::MessagePack.KeyAttribute("materialAutoExchangeMusicVocals")]
		public MasterMaterialAutoExchangeMusicVocals[] materialAutoExchangeMusicVocals;

		[global::MessagePack.KeyAttribute("areaSpiritWorldTrees")]
		public MasterAreaSpiritWorldTree[] areaSpiritWorldTrees;

		[global::MessagePack.KeyAttribute("areaDecorations")]
		public global::Sekai.ApiData.MasterAreaDecoration[] areaDecorations;

		[global::MessagePack.KeyAttribute("storyMissions")]
		public MasterStoryMission[] storyMissions;

		[global::MessagePack.KeyAttribute("serialCodeCampaigns")]
		public global::Sekai.ApiData.MasterSerialCodeCampaign[] serialCodeCampaigns;

		[global::MessagePack.KeyAttribute("serialCodeItems")]
		public global::Sekai.ApiData.MasterSerialCodeItem[] serialCodeItems;

		[global::MessagePack.KeyAttribute("billingShopTabParents")]
		public MasterBillingShopTabParents[] billingShopTabParents;

		[global::MessagePack.KeyAttribute("billingShopTabChildren")]
		public MasterBillingShopTabChildren[] billingShopTabChildren;

		[global::MessagePack.KeyAttribute("virtualShopItemFirstPurchaseBonuses")]
		public MasterVirtualShopItemFirstPurchaseBonus[] virtualShopItemFirstPurchaseBonuses;

		[global::MessagePack.KeyAttribute("subGameCharacterPenlightColors")]
		public global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] subGameCharacterPenlightColors;

		[global::MessagePack.KeyAttribute("characterArchiveMysekaiCharacterTalkGroups")]
		public global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[] characterArchiveMysekaiCharacterTalkGroups;

		[global::MessagePack.KeyAttribute("worldBloomSupportDeckUnitEventLimitedBonuses")]
		public global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[] worldBloomSupportDeckUnitEventLimitedBonuses;

		[global::MessagePack.KeyAttribute("characterArchiveMysekaiCharacterTalkGroupTags")]
		public global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag[] characterArchiveMysekaiCharacterTalkGroupTags;

		[global::MessagePack.KeyAttribute("birthdayParties")]
		public global::Sekai.ApiData.MasterBirthdayParty[] birthdayParties;

		[global::MessagePack.KeyAttribute("birthdayPartyDeliveryRewards")]
		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] birthdayPartyDeliveryRewards;

		[global::MessagePack.KeyAttribute("birthdayPartyDeliveryTotalRewards")]
		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] birthdayPartyDeliveryTotalRewards;

		[global::MessagePack.KeyAttribute("birthdayPartyDeliveryPointBonuses")]
		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[] birthdayPartyDeliveryPointBonuses;

		[global::MessagePack.KeyAttribute("birthdayPartyMysekaiFixtures")]
		public global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] birthdayPartyMysekaiFixtures;

		[global::MessagePack.KeyAttribute("birthdayPartyScenarios")]
		public global::Sekai.ApiData.MasterBirthdayPartyScenario[] birthdayPartyScenarios;

		[global::MessagePack.KeyAttribute("playerFrames")]
		public global::Sekai.ApiData.MasterPlayerFrame[] playerFrames;

		[global::MessagePack.KeyAttribute("playerFrameGroups")]
		public global::Sekai.ApiData.MasterPlayerFrameGroup[] playerFrameGroups;

		[global::MessagePack.KeyAttribute("playerFrameParts")]
		public global::Sekai.ApiData.MasterPlayerFramePart[] playerFrameParts;

		[global::MessagePack.KeyAttribute("worldBloomCostume2ds")]
		public global::Sekai.ApiData.MasterWorldBloomCostume2d[] worldBloomCostume2ds;

		[global::MessagePack.KeyAttribute("oneTimeBehaviors")]
		public MasterOneTimeBehavior[] oneTimeBehaviors;

		[global::MessagePack.KeyAttribute("eventHonorBonuses")]
		public global::Sekai.ApiData.MasterEventHonorBonus[] eventHonorBonuses;

		[global::MessagePack.KeyAttribute("eventSkillScoreUpLimits")]
		public global::Sekai.ApiData.MasterEventSkillScoreUpLimit[] eventSkillScoreUpLimits;

		[global::MessagePack.KeyAttribute("eventCardBonusLimits")]
		public global::Sekai.ApiData.MasterEventCardBonusLimit[] eventCardBonusLimits;

		[global::MessagePack.KeyAttribute("eventMysekaiFixtureGameCharacterPerformanceBonusLimits")]
		public global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit[] eventMysekaiFixtureGameCharacterPerformanceBonusLimits;

		[global::MessagePack.KeyAttribute("eventTotalPowerLimits")]
		public global::Sekai.ApiData.MasterEventTotalPowerLimit[] eventTotalPowerLimits;

		[global::MessagePack.KeyAttribute("virtualLiveGroups")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup> virtualLiveGroups;

		[global::MessagePack.KeyAttribute("virtualLiveTransitionItems")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem> virtualLiveTransitionItems;

		[global::MessagePack.KeyAttribute("collaborationModes")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode> collaborationModes;

		[global::MessagePack.KeyAttribute("customMusicScoreTags")]
		public global::Sekai.ApiData.MasterCustomMusicScoreTag[] customMusicScoreTags;

		[global::MessagePack.KeyAttribute("customMusicScoreDifficultyPlayLevels")]
		public global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel[] customMusicScoreDifficultyPlayLevels;

		[global::MessagePack.KeyAttribute("customMusicScoreOfficialCreatorProfiles")]
		public global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile[] customMusicScoreOfficialCreatorProfiles;

		[global::MessagePack.KeyAttribute("customMusicScoreOfficialCreators")]
		public global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator[] customMusicScoreOfficialCreators;

		[global::MessagePack.KeyAttribute("mysekaiSites")]
		public global::Sekai.ApiData.MasterMysekaiSite[] mysekaiSites;

		[global::MessagePack.KeyAttribute("mysekaiSiteLevels")]
		public global::Sekai.ApiData.MasterMysekaiSiteLevel[] mysekaiSiteLevels;

		[global::MessagePack.KeyAttribute("mysekaiSiteGroups")]
		public global::Sekai.ApiData.MasterMysekaiSiteGroup[] mysekaiSiteGroups;

		[global::MessagePack.KeyAttribute("mysekaiSiteLayouts")]
		public global::Sekai.ApiData.MasterMysekaiSiteLayout[] mysekaiSiteLayouts;

		[global::MessagePack.KeyAttribute("mysekaiMaterials")]
		public global::Sekai.ApiData.MasterMysekaiMaterial[] mysekaiMaterials;

		[global::MessagePack.KeyAttribute("mysekaiItems")]
		public global::Sekai.ApiData.MasterMysekaiItem[] mysekaiItems;

		[global::MessagePack.KeyAttribute("mysekaiTools")]
		public global::Sekai.ApiData.MasterMysekaiTool[] mysekaiTools;

		[global::MessagePack.KeyAttribute("mysekaiBlueprints")]
		public global::Sekai.ApiData.MasterMysekaiBlueprint[] mysekaiBlueprints;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintTerms")]
		public global::Sekai.ApiData.MasterMysekaiBlueprintTerm[] mysekaiBlueprintTerms;

		[global::MessagePack.KeyAttribute("mysekaiGameCharacterUnitGroups")]
		public global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup[] mysekaiGameCharacterUnitGroups;

		[global::MessagePack.KeyAttribute("mysekaiReleaseConditionIcons")]
		public global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon[] mysekaiReleaseConditionIcons;

		[global::MessagePack.KeyAttribute("mysekaiRankReleases")]
		public global::Sekai.ApiData.MasterMysekaiRankRelease[] mysekaiRankReleases;

		[global::MessagePack.KeyAttribute("mysekaiFixturePutLimitLevels")]
		public global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[] mysekaiFixturePutLimitLevels;

		[global::MessagePack.KeyAttribute("mysekaiStaminas")]
		public global::Sekai.ApiData.MasterMysekaiStamina[] mysekaiStaminas;

		[global::MessagePack.KeyAttribute("mysekaiStaminaRecovery")]
		public global::Sekai.ApiData.MasterMysekaiStaminaRecovery mysekaiStaminaRecovery;

		[global::MessagePack.KeyAttribute("mysekaiSiteBgms")]
		public global::Sekai.ApiData.MasterMysekaiSiteBgm[] mysekaiSiteBgms;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenas")]
		public global::Sekai.ApiData.MasterMysekaiPhenomena[] mysekaiPhenomenas;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaBackgroundColors")]
		public global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor[] mysekaiPhenomenaBackgroundColors;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaGroups")]
		public global::Sekai.ApiData.MasterMysekaiPhenomenaGroup[] mysekaiPhenomenaGroups;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaBgms")]
		public global::Sekai.ApiData.MasterMysekaiPhenomenaBgm[] mysekaiPhenomenaBgms;

		[global::MessagePack.KeyAttribute("mysekaiFixtures")]
		public global::Sekai.ApiData.MasterMysekaiFixture[] mysekaiFixtures;

		[global::MessagePack.KeyAttribute("mysekaiFixturePlayerTimelines")]
		public global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline[] mysekaiFixturePlayerTimelines;

		[global::MessagePack.KeyAttribute("mysekaiSiteMysekaiPhenomenaSounds")]
		public global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound[] mysekaiSiteMysekaiPhenomenaSounds;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetAfterEditHousingLayouts")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout[] mysekaiCharacterTalkTweetAfterEditHousingLayouts;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTags")]
		public global::Sekai.ApiData.MasterMysekaiFixtureTag[] mysekaiFixtureTags;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTagGroups")]
		public global::Sekai.ApiData.MasterMysekaiFixtureTagGroup[] mysekaiFixtureTagGroups;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTabViews")]
		public global::Sekai.ApiData.MasterMysekaiFixtureTabView[] mysekaiFixtureTabViews;

		[global::MessagePack.KeyAttribute("mysekaiFixtureMainGenres")]
		public global::Sekai.ApiData.MasterMysekaiFixtureMainGenre[] mysekaiFixtureMainGenres;

		[global::MessagePack.KeyAttribute("mysekaiFixtureSubGenres")]
		public global::Sekai.ApiData.MasterMysekaiFixtureSubGenre[] mysekaiFixtureSubGenres;

		[global::MessagePack.KeyAttribute("mysekaiItemTabs")]
		public global::Sekai.ApiData.MasterMysekaiItemTab[] mysekaiItemTabs;

		[global::MessagePack.KeyAttribute("mysekaiMaterialTabs")]
		public global::Sekai.ApiData.MasterMysekaiMaterialTab[] mysekaiMaterialTabs;

		[global::MessagePack.KeyAttribute("mysekaiToolTabs")]
		public global::Sekai.ApiData.MasterMysekaiToolTab[] mysekaiToolTabs;

		[global::MessagePack.KeyAttribute("mysekaiSystemFixtures")]
		public global::Sekai.ApiData.MasterMysekaiSystemFixture[] mysekaiSystemFixtures;

		[global::MessagePack.KeyAttribute("mysekaiSystemFixtureTypeIcons")]
		public global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon[] mysekaiSystemFixtureTypeIcons;

		[global::MessagePack.KeyAttribute("penlightUnits")]
		public global::Sekai.ApiData.MasterPenlightUnit[] penlightUnits;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintMysekaiMaterialCosts")]
		public global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost[] mysekaiBlueprintMysekaiMaterialCosts;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintTermMysekaiMaterialCosts")]
		public global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost[] mysekaiBlueprintTermMysekaiMaterialCosts;

		[global::MessagePack.KeyAttribute("mysekaiFixturePutSounds")]
		public global::Sekai.ApiData.MasterMysekaiFixturePutSound[] mysekaiFixturePutSounds;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestFixtures")]
		public global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[] mysekaiSiteHarvestFixtures;

		[global::MessagePack.KeyAttribute("mysekaiSiteBulkHarvests")]
		public global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[] mysekaiSiteBulkHarvests;

		[global::MessagePack.KeyAttribute("mysekaiSiteBulkHarvestTargets")]
		public global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[] mysekaiSiteBulkHarvestTargets;

		[global::MessagePack.KeyAttribute("mysekaiSiteBulkHarvestTargetGroups")]
		public global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[] mysekaiSiteBulkHarvestTargetGroups;

		[global::MessagePack.KeyAttribute("mysekaiShops")]
		public global::Sekai.ApiData.MasterMysekaiShop[] mysekaiShops;

		[global::MessagePack.KeyAttribute("mysekaiShopCosts")]
		public global::Sekai.ApiData.MasterMysekaiShopCost[] mysekaiShopCosts;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalks")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalk[] mysekaiCharacterTalks;

		[global::MessagePack.KeyAttribute("mysekaiRefreshTimePeriods")]
		public global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[] mysekaiRefreshTimePeriods;

		[global::MessagePack.KeyAttribute("mysekaiTutorialTalks")]
		public global::Sekai.ApiData.MasterMysekaiTutorialTalk[] mysekaiTutorialTalks;

		[global::MessagePack.KeyAttribute("mysekaiTutorialCutScenes")]
		public global::Sekai.ApiData.MasterMysekaiTutorialCutScene[] mysekaiTutorialCutScenes;

		[global::MessagePack.KeyAttribute("mysekaiTutorialMysekaiCharacterTalkFixtureUniques")]
		public global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique[] mysekaiTutorialMysekaiCharacterTalkFixtureUniques;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkMotions")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion[] mysekaiCharacterTalkMotions;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkNoTalkMysekaiFixtureActions")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction[] mysekaiCharacterTalkNoTalkMysekaiFixtureActions;

		[global::MessagePack.KeyAttribute("mysekaiCutScenes")]
		public global::Sekai.ApiData.MasterMysekaiCutScene[] mysekaiCutScenes;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTogetherCommunications")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication[] mysekaiCharacterTalkTogetherCommunications;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweets")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet[] mysekaiCharacterTalkTweets;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetGreetings")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting[] mysekaiCharacterTalkTweetGreetings;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetGreetingConditions")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition[] mysekaiCharacterTalkTweetGreetingConditions;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaTimePeriodTypeIntValues")]
		public global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue[] mysekaiPhenomenaTimePeriodTypeIntValues;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetWithoutRelatedTalks")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk[] mysekaiCharacterTalkTweetWithoutRelatedTalks;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetHousingRoomSiteEntries")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry[] mysekaiCharacterTalkTweetHousingRoomSiteEntries;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkConditions")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] mysekaiCharacterTalkConditions;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkConditionGroups")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup[] mysekaiCharacterTalkConditionGroups;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureCommonTweetGroups")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup[] mysekaiCharacterTalkFixtureCommonTweetGroups;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup[] mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureCommons")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon[] mysekaiCharacterTalkFixtureCommons;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureTimelines")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[] mysekaiCharacterTalkFixtureTimelines;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkSomeCharacterTalks")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk[] mysekaiCharacterTalkSomeCharacterTalks;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkPreActions")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction[] mysekaiCharacterTalkPreActions;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTerms")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm[] mysekaiCharacterTalkTerms;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureTogetherCommunications")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication[] mysekaiFixtureTogetherCommunications;

		[global::MessagePack.KeyAttribute("mysekaiPhotoGameCharacterUnitCalls")]
		public global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall[] mysekaiPhotoGameCharacterUnitCalls;

		[global::MessagePack.KeyAttribute("mysekaiGates")]
		public global::Sekai.ApiData.MasterMysekaiGate[] mysekaiGates;

		[global::MessagePack.KeyAttribute("mysekaiGateLevels")]
		public global::Sekai.ApiData.MasterMysekaiGateLevel[] mysekaiGateLevels;

		[global::MessagePack.KeyAttribute("mysekaiGateMaterialGroups")]
		public global::Sekai.ApiData.MasterMysekaiGateMaterialGroup[] mysekaiGateMaterialGroups;

		[global::MessagePack.KeyAttribute("mysekaiGateCharacterVisitCountRates")]
		public global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate[] mysekaiGateCharacterVisitCountRates;

		[global::MessagePack.KeyAttribute("mysekaiGateCharacterLotteries")]
		public global::Sekai.ApiData.MasterMysekaiGateCharacterLottery[] mysekaiGateCharacterLotteries;

		[global::MessagePack.KeyAttribute("mysekaiGateSkins")]
		public global::Sekai.ApiData.MasterMysekaiGateSkin[] mysekaiGateSkins;

		[global::MessagePack.KeyAttribute("mysekaiGateCommonSkins")]
		public global::Sekai.ApiData.MasterMysekaiGateCommonSkin[] mysekaiGateCommonSkins;

		[global::MessagePack.KeyAttribute("mysekaiGateUnitSkins")]
		public global::Sekai.ApiData.MasterMysekaiGateUnitSkin[] mysekaiGateUnitSkins;

		[global::MessagePack.KeyAttribute("mysekaiGateRefreshSchedules")]
		public global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[] mysekaiGateRefreshSchedules;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtures")]
		public global::Sekai.ApiData.MasterMysekaiCustomFixture[] mysekaiCustomFixtures;

		[global::MessagePack.KeyAttribute("mysekaiFixturePlants")]
		public global::Sekai.ApiData.MasterMysekaiFixturePlant[] mysekaiFixturePlants;

		[global::MessagePack.KeyAttribute("mysekaiRanks")]
		public global::Sekai.ApiData.MasterMysekaiRank[] mysekaiRanks;

		[global::MessagePack.KeyAttribute("mysekaiMusicRecords")]
		public global::Sekai.ApiData.MasterMysekaiMusicRecord[] mysekaiMusicRecords;

		[global::MessagePack.KeyAttribute("mysekaiMaterialGameCharacterRelations")]
		public global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation[] mysekaiMaterialGameCharacterRelations;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintMysekaiCanvasRelations")]
		public global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation[] mysekaiBlueprintMysekaiCanvasRelations;

		[global::MessagePack.KeyAttribute("cardMysekaiCanvasBonuses")]
		public global::Sekai.ApiData.MasterCardMysekaiCanvasBonus[] cardMysekaiCanvasBonuses;

		[global::MessagePack.KeyAttribute("mysekaiFixtureOnlyDisassembleMaterials")]
		public global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial[] mysekaiFixtureOnlyDisassembleMaterials;

		[global::MessagePack.KeyAttribute("mysekaiRecycleResources")]
		public global::Sekai.ApiData.MasterMysekaiRecycleResource[] mysekaiRecycleResources;

		[global::MessagePack.KeyAttribute("mysekaiSiteHousingPreset")]
		public global::Sekai.ApiData.MasterMysekaiSiteHousingPreset mysekaiSiteHousingPreset;

		[global::MessagePack.KeyAttribute("mysekaiSiteHousingLayoutUnavailableZones")]
		public global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[] mysekaiSiteHousingLayoutUnavailableZones;

		[global::MessagePack.KeyAttribute("mysekaiSiteHousingPresetGroups")]
		public global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup[] mysekaiSiteHousingPresetGroups;

		[global::MessagePack.KeyAttribute("mysekaiConvertItems")]
		public global::Sekai.ApiData.MasterMysekaiConvertItem[] mysekaiConvertItems;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemTabs")]
		public global::Sekai.ApiData.MasterMysekaiConvertItemTab[] mysekaiConvertItemTabs;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemObtainMysekaiBlueprints")]
		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[] mysekaiConvertItemObtainMysekaiBlueprints;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemObtainMysekaiMusicRecords")]
		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[] mysekaiConvertItemObtainMysekaiMusicRecords;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemObtainMysekaiBlueprintChoices")]
		public global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[] mysekaiConvertItemObtainMysekaiBlueprintChoices;

		[global::MessagePack.KeyAttribute("mysekaiConvertFixtureLevelReleases")]
		public global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[] mysekaiConvertFixtureLevelReleases;

		[global::MessagePack.KeyAttribute("mysekaiConvertFixtureSlot")]
		public global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot mysekaiConvertFixtureSlot;

		[global::MessagePack.KeyAttribute("mysekaiMusicRecordCategories")]
		public global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[] mysekaiMusicRecordCategories;

		[global::MessagePack.KeyAttribute("mysekaiFixturePossessions")]
		public global::Sekai.ApiData.MasterMysekaiFixturePossession[] mysekaiFixturePossessions;

		[global::MessagePack.KeyAttribute("mysekaiMaterialPossessions")]
		public global::Sekai.ApiData.MasterMysekaiMaterialPossession[] mysekaiMaterialPossessions;

		[global::MessagePack.KeyAttribute("mysekaiPhotoDecorations")]
		public global::Sekai.ApiData.MasterMysekaiPhotoDecoration[] mysekaiPhotoDecorations;

		[global::MessagePack.KeyAttribute("mysekaiPhotoEffects")]
		public global::Sekai.ApiData.MasterMysekaiPhotoEffect[] mysekaiPhotoEffects;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissionSheets")]
		public global::Sekai.ApiData.MasterMysekaiNormalMissionSheet[] mysekaiNormalMissionSheets;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissions")]
		public global::Sekai.ApiData.MasterMysekaiNormalMission[] mysekaiNormalMissions;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissionRewards")]
		public global::Sekai.ApiData.MasterMysekaiNormalMissionReward[] mysekaiNormalMissionRewards;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissionRewardMysekaiRankObtainedExps")]
		public global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp[] mysekaiNormalMissionRewardMysekaiRankObtainedExps;

		[global::MessagePack.KeyAttribute("mysekaiColorfulPass")]
		public global::Sekai.ApiData.MasterMysekaiColorfulPass mysekaiColorfulpass;

		[global::MessagePack.KeyAttribute("mysekaiMissionPasses")]
		public global::Sekai.ApiData.MasterMysekaiMissionPass[] mysekaiMissionPasses;

		[global::MessagePack.KeyAttribute("mysekaiLiveMissionRewardGameCharacters")]
		public global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[] mysekaiLiveMissionRewardGameCharacters;

		[global::MessagePack.KeyAttribute("mysekaiLiveMissionRewardMysekaiFixtures")]
		public global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[] mysekaiLiveMissionRewardMysekaiFixtures;

		[global::MessagePack.KeyAttribute("mysekaiFixtureMysekaiFixtureLabelRelations")]
		public global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation[] mysekaiFixtureMysekaiFixtureLabelRelations;

		[global::MessagePack.KeyAttribute("mysekaiFixtureLabels")]
		public global::Sekai.ApiData.MasterMysekaiFixtureLabel[] mysekaiFixtureLabels;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintShops")]
		public global::Sekai.ApiData.MasterMysekaiBlueprintShop[] mysekaiBlueprintShops;

		[global::MessagePack.KeyAttribute("mysekaiSiteFootsteps")]
		public global::Sekai.ApiData.MasterMysekaiSiteFootstep[] mysekaiSiteFootsteps;

		[global::MessagePack.KeyAttribute("mysekaiFixtureFootsteps")]
		public global::Sekai.ApiData.MasterMysekaiFixtureFootstep[] mysekaiFixtureFootsteps;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkActionPoints")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint[] mysekaiCharacterTalkActionPoints;

		[global::MessagePack.KeyAttribute("mysekaiTutorialUseResources")]
		public global::Sekai.ApiData.MasterMysekaiTutorialUseResource[] mysekaiTutorialUseResources;

		[global::MessagePack.KeyAttribute("mysekaiTutorialMysekaiStaminaLimits")]
		public global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit[] mysekaiTutorialMysekaiStaminaLimits;

		[global::MessagePack.KeyAttribute("mysekaiTutorialMysekaiSiteHarvestFixtureGroups")]
		public global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup[] mysekaiTutorialMysekaiSiteHarvestFixtureGroups;

		[global::MessagePack.KeyAttribute("mysekaiMissionMysekaiFixtureGroups")]
		public global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup[] mysekaiMissionMysekaiFixtureGroups;

		[global::MessagePack.KeyAttribute("mysekaiReleaseElements")]
		public global::Sekai.ApiData.MasterMysekaiReleaseElement[] mysekaiReleaseElements;

		[global::MessagePack.KeyAttribute("mysekaiFixtureGameCharacterGroupPerformanceBonuses")]
		public global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[] mysekaiFixtureGameCharacterGroupPerformanceBonuses;

		[global::MessagePack.KeyAttribute("mysekaiFixtureGameCharacterPerformanceBonusLimit")]
		public global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit mysekaiFixtureGameCharacterPerformanceBonusLimit;

		[global::MessagePack.KeyAttribute("mysekaiFixtureGameCharacterGroups")]
		public global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[] mysekaiFixtureGameCharacterGroups;

		[global::MessagePack.KeyAttribute("mysekaiHousingExhibitions")]
		public global::Sekai.ApiData.MasterMysekaiHousingExhibition[] mysekaiHousingExhibitions;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkSoloActions")]
		public global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction[] mysekaiCharacterTalkSoloActions;

		[global::MessagePack.KeyAttribute("mysekaiFixtureIdleTimelines")]
		public global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[] mysekaiFixtureIdleTimelines;

		[global::MessagePack.KeyAttribute("mysekaiFixtureCharacter2ds")]
		public global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d[] mysekaiFixtureCharacter2ds;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitions")]
		public global::Sekai.ApiData.MasterMysekaiHousingCompetition[] mysekaiHousingCompetitions;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionLotteryHours")]
		public global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour[] mysekaiHousingCompetitionLotteryHours;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionReviewRanks")]
		public global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank[] mysekaiHousingCompetitionReviewRanks;

		[global::MessagePack.KeyAttribute("mysekaiFixtureDisassembleResources")]
		public global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[] mysekaiFixtureDisassembleResources;

		[global::MessagePack.KeyAttribute("mysekaiRankObtainedExps")]
		public global::Sekai.ApiData.MasterMysekaiRankObtainedExp[] mysekaiRankObtainedExps { get; set; }

		public void SetMasterDataResponseIfNeeded(SuiteMaster cacheMaster)
		{
			if (gameCharacters == null)
			{
				gameCharacters = cacheMaster.gameCharacters;
			}
			if (outsideCharacters == null)
			{
				outsideCharacters = cacheMaster.outsideCharacters;
			}
			if (unitProfiles == null)
			{
				unitProfiles = cacheMaster.unitProfiles;
			}
			if (actionSets == null)
			{
				actionSets = cacheMaster.actionSets;
			}
			if (areas == null)
			{
				areas = cacheMaster.areas;
			}
			if (character2ds == null)
			{
				character2ds = cacheMaster.character2ds;
			}
			if (cards == null)
			{
				cards = cacheMaster.cards;
			}
			if (skills == null)
			{
				skills = cacheMaster.skills;
			}
			if (cardEpisodes == null)
			{
				cardEpisodes = cacheMaster.cardEpisodes;
			}
			if (cardRarities == null)
			{
				cardRarities = cacheMaster.cardRarities;
			}
			if (cardSupplies == null)
			{
				cardSupplies = cacheMaster.cardSupplies;
			}
			if (cardSupplyGroups == null)
			{
				cardSupplyGroups = cacheMaster.cardSupplyGroups;
			}
			if (musics == null)
			{
				musics = cacheMaster.musics;
			}
			if (musicTags == null)
			{
				musicTags = cacheMaster.musicTags;
			}
			if (musicCollaborations == null)
			{
				musicCollaborations = cacheMaster.musicCollaborations;
			}
			if (musicDifficulties == null)
			{
				musicDifficulties = cacheMaster.musicDifficulties;
			}
			if (musicVocals == null)
			{
				musicVocals = cacheMaster.musicVocals;
			}
			if (musicAchievements == null)
			{
				musicAchievements = cacheMaster.musicAchievements;
			}
			if (musicArtists == null)
			{
				musicArtists = cacheMaster.musicArtists;
			}
			if (limitedTimeMusics == null)
			{
				limitedTimeMusics = cacheMaster.limitedTimeMusics;
			}
			if (musicDanceMembers == null)
			{
				musicDanceMembers = cacheMaster.musicDanceMembers;
			}
			if (musicVideoCharacters == null)
			{
				musicVideoCharacters = cacheMaster.musicVideoCharacters;
			}
			if (releaseConditions == null)
			{
				releaseConditions = cacheMaster.releaseConditions;
			}
			if (playLevelScores == null)
			{
				playLevelScores = cacheMaster.playLevelScores;
			}
			if (shops == null)
			{
				shops = cacheMaster.shops;
			}
			if (shopItems == null)
			{
				shopItems = cacheMaster.shopItems;
			}
			if (costume3dShopItems == null)
			{
				costume3dShopItems = cacheMaster.costume3dShopItems;
			}
			if (areaItems == null)
			{
				areaItems = cacheMaster.areaItems;
			}
			if (areaItemLevels == null)
			{
				areaItemLevels = cacheMaster.areaItemLevels;
			}
			if (materials == null)
			{
				materials = cacheMaster.materials;
			}
			if (ingamePlayLevels == null)
			{
				ingamePlayLevels = cacheMaster.ingamePlayLevels;
			}
			if (ingameNotes == null)
			{
				ingameNotes = cacheMaster.ingameNotes;
			}
			if (ingameNoteJudges == null)
			{
				ingameNoteJudges = cacheMaster.ingameNoteJudges;
			}
			if (ingameCombos == null)
			{
				ingameCombos = cacheMaster.ingameCombos;
			}
			if (ingameCutins == null)
			{
				ingameCutins = cacheMaster.ingameCutins;
			}
			if (ingameCutinCharacters == null)
			{
				ingameCutinCharacters = cacheMaster.ingameCutinCharacters;
			}
			if (ingameJudgeFrames == null)
			{
				ingameJudgeFrames = cacheMaster.ingameJudgeFrames;
			}
			if (gachas == null)
			{
				gachas = cacheMaster.gachas;
			}
			if (gachaBonuses == null)
			{
				gachaBonuses = cacheMaster.gachaBonuses;
			}
			if (gachaBonusPoints == null)
			{
				gachaBonusPoints = cacheMaster.gachaBonusPoints;
			}
			if (gachaExtras == null)
			{
				gachaExtras = cacheMaster.gachaExtras;
			}
			if (gachaTabs == null)
			{
				gachaTabs = cacheMaster.gachaTabs;
			}
			if (gachaBonusItemReceivableRewards == null)
			{
				gachaBonusItemReceivableRewards = cacheMaster.gachaBonusItemReceivableRewards;
			}
			if (gachaFreebieGroups == null)
			{
				gachaFreebieGroups = cacheMaster.gachaFreebieGroups;
			}
			if (gachaBonusRewardItemGroups == null)
			{
				gachaBonusRewardItemGroups = cacheMaster.gachaBonusRewardItemGroups;
			}
			if (rateChoiceGachaWishes == null)
			{
				rateChoiceGachaWishes = cacheMaster.rateChoiceGachaWishes;
			}
			if (customProfileGachaTabs == null)
			{
				customProfileGachaTabs = cacheMaster.customProfileGachaTabs;
			}
			if (giftGachaExchanges == null)
			{
				giftGachaExchanges = cacheMaster.giftGachaExchanges;
			}
			if (practiceTickets == null)
			{
				practiceTickets = cacheMaster.practiceTickets;
			}
			if (skillPracticeTickets == null)
			{
				skillPracticeTickets = cacheMaster.skillPracticeTickets;
			}
			if (levels == null)
			{
				levels = cacheMaster.levels;
			}
			if (unitStoryEpisodeGroups == null)
			{
				unitStoryEpisodeGroups = cacheMaster.unitStoryEpisodeGroups;
			}
			if (unitStories == null)
			{
				unitStories = cacheMaster.unitStories;
			}
			if (specialStories == null)
			{
				specialStories = cacheMaster.specialStories;
			}
			if (configs == null)
			{
				configs = cacheMaster.configs;
			}
			if (costume3ds == null)
			{
				costume3ds = cacheMaster.costume3ds;
			}
			if (costume3dModels == null)
			{
				costume3dModels = cacheMaster.costume3dModels;
			}
			if (costume3dModelNotAvailablePatterns == null)
			{
				costume3dModelNotAvailablePatterns = cacheMaster.costume3dModelNotAvailablePatterns;
			}
			if (costume3dModelDefaultHairs == null)
			{
				costume3dModelDefaultHairs = cacheMaster.costume3dModelDefaultHairs;
			}
			if (cardCostume3ds == null)
			{
				cardCostume3ds = cacheMaster.cardCostume3ds;
			}
			if (costume2ds == null)
			{
				costume2ds = cacheMaster.costume2ds;
			}
			if (customProfileCollectionResourceUnits == null)
			{
				customProfileCollectionResourceUnits = cacheMaster.customProfileCollectionResourceUnits;
			}
			if (topics == null)
			{
				topics = cacheMaster.topics;
			}
			if (ruleSlides == null)
			{
				ruleSlides = cacheMaster.ruleSlides;
			}
			if (liveStages == null)
			{
				liveStages = cacheMaster.liveStages;
			}
			if (multiLiveLobbies == null)
			{
				multiLiveLobbies = cacheMaster.multiLiveLobbies;
			}
			if (masterLessons == null)
			{
				masterLessons = cacheMaster.masterLessons;
			}
			if (masterLessonRewards == null)
			{
				masterLessonRewards = cacheMaster.masterLessonRewards;
			}
			if (cardSkillCosts == null)
			{
				cardSkillCosts = cacheMaster.cardSkillCosts;
			}
			if (cardExchangeResources == null)
			{
				cardExchangeResources = cacheMaster.cardExchangeResources;
			}
			if (materialExchangeSummaries == null)
			{
				materialExchangeSummaries = cacheMaster.materialExchangeSummaries;
			}
			if (homeExchangeButtons == null)
			{
				homeExchangeButtons = cacheMaster.homeExchangeButtons;
			}
			if (jewelBehaviors == null)
			{
				jewelBehaviors = cacheMaster.jewelBehaviors;
			}
			if (boostItems == null)
			{
				boostItems = cacheMaster.boostItems;
			}
			if (googleAchievements == null)
			{
				googleAchievements = cacheMaster.googleAchievements;
			}
			if (stamps == null)
			{
				stamps = cacheMaster.stamps;
			}
			if (characterRanks == null)
			{
				characterRanks = cacheMaster.characterRanks;
			}
			
			if (systemLive2ds == null)
			{
				systemLive2ds = cacheMaster.systemLive2ds;
			}
			if (normalMissions == null)
			{
				normalMissions = cacheMaster.normalMissions;
			}
			if (beginnerMissions == null)
			{
				beginnerMissions = cacheMaster.beginnerMissions;
			}
			if (beginnerMissionV2s == null)
			{
				beginnerMissionV2s = cacheMaster.beginnerMissionV2s;
			}
			if (honorMissions == null)
			{
				honorMissions = cacheMaster.honorMissions;
			}
			if (honorMissionTypeOrders == null)
			{
				honorMissionTypeOrders = cacheMaster.honorMissionTypeOrders;
			}
			if (eventMissions == null)
			{
				eventMissions = cacheMaster.eventMissions;
			}
			if (EventMissionSelectableRewards == null)
			{
				EventMissionSelectableRewards = cacheMaster.EventMissionSelectableRewards;
			}
			if (liveMissions == null)
			{
				liveMissions = cacheMaster.liveMissions;
			}
			if (liveMissionPeriods == null)
			{
				liveMissionPeriods = cacheMaster.liveMissionPeriods;
			}
			if (penlights == null)
			{
				penlights = cacheMaster.penlights;
			}
			if (penlightColors == null)
			{
				penlightColors = cacheMaster.penlightColors;
			}
			if (resourceBoxes == null)
			{
				resourceBoxes = cacheMaster.resourceBoxes;
			}
			if (areaPlaylists == null)
			{
				areaPlaylists = cacheMaster.areaPlaylists;
			}
			if (tips == null)
			{
				tips = cacheMaster.tips;
			}
			if (gachaCeilItems == null)
			{
				gachaCeilItems = cacheMaster.gachaCeilItems;
			}
			if (gachaCeilExchangeSummaries == null)
			{
				gachaCeilExchangeSummaries = cacheMaster.gachaCeilExchangeSummaries;
			}
			if (playerRankRewards == null)
			{
				playerRankRewards = cacheMaster.playerRankRewards;
			}
			if (characterProfiles == null)
			{
				characterProfiles = cacheMaster.characterProfiles;
			}
			if (honors == null)
			{
				honors = cacheMaster.honors;
			}
			if (honorGroups == null)
			{
				honorGroups = cacheMaster.honorGroups;
			}
			if (challengeLives == null)
			{
				challengeLives = cacheMaster.challengeLives;
			}
			if (challengeLiveDecks == null)
			{
				challengeLiveDecks = cacheMaster.challengeLiveDecks;
			}
			if (challengeLiveStages == null)
			{
				challengeLiveStages = cacheMaster.challengeLiveStages;
			}
			if (challengeLiveStageExs == null)
			{
				challengeLiveStageExs = cacheMaster.challengeLiveStageExs;
			}
			if (challengeLiveHighScoreRewards == null)
			{
				challengeLiveHighScoreRewards = cacheMaster.challengeLiveHighScoreRewards;
			}
			if (challengeLiveCharacters == null)
			{
				challengeLiveCharacters = cacheMaster.challengeLiveCharacters;
			}
			if (challengeLivePlayDayRewardPeriods == null)
			{
				challengeLivePlayDayRewardPeriods = cacheMaster.challengeLivePlayDayRewardPeriods;
			}
			if (virtualLives == null)
			{
				virtualLives = cacheMaster.virtualLives;
			}
			if (virtualLiveGroups == null)
			{
				virtualLiveGroups = cacheMaster.virtualLiveGroups;
			}
			if (virtualLiveCheerMessages == null)
			{
				virtualLiveCheerMessages = cacheMaster.virtualLiveCheerMessages;
			}
			if (virtualLiveTransitionItems == null)
			{
				virtualLiveTransitionItems = cacheMaster.virtualLiveTransitionItems;
			}
			if (panelMissionCampaigns == null)
			{
				panelMissionCampaigns = cacheMaster.panelMissionCampaigns;
			}
			if (virtualLiveCheerMessageDisplayLimits == null)
			{
				virtualLiveCheerMessageDisplayLimits = cacheMaster.virtualLiveCheerMessageDisplayLimits;
			}
			if (gameCharacterUnits == null)
			{
				gameCharacterUnits = cacheMaster.gameCharacterUnits;
			}
			if (wordings == null)
			{
				wordings = cacheMaster.wordings;
			}
			if (avatarAccessories == null)
			{
				avatarAccessories = cacheMaster.avatarAccessories;
			}
			if (avatarCostumes == null)
			{
				avatarCostumes = cacheMaster.avatarCostumes;
			}
			if (avatarMotions == null)
			{
				avatarMotions = cacheMaster.avatarMotions;
			}
			if (avatarSkinColors == null)
			{
				avatarSkinColors = cacheMaster.avatarSkinColors;
			}
			if (avatarCoordinates == null)
			{
				avatarCoordinates = cacheMaster.avatarCoordinates;
			}
			if (virtualShops == null)
			{
				virtualShops = cacheMaster.virtualShops;
			}
			if (virtualItems == null)
			{
				virtualItems = cacheMaster.virtualItems;
			}
			if (ngWords == null)
			{
				ngWords = cacheMaster.ngWords;
			}
			if (character3ds == null)
			{
				character3ds = cacheMaster.character3ds;
			}
			if (billingShopItems == null)
			{
				billingShopItems = cacheMaster.billingShopItems;
			}
			if (billingShopItemGroups == null)
			{
				billingShopItemGroups = cacheMaster.billingShopItemGroups;
			}
			if (billingShopItemExchangeCosts == null)
			{
				billingShopItemExchangeCosts = cacheMaster.billingShopItemExchangeCosts;
			}
			if (billingProducts == null)
			{
				billingProducts = cacheMaster.billingProducts;
			}
			if (colorfulPasses == null)
			{
				colorfulPasses = cacheMaster.colorfulPasses;
			}
			if (colorfulPassV2s == null)
			{
				colorfulPassV2s = cacheMaster.colorfulPassV2s;
			}
			if (liveMissionPasses == null)
			{
				liveMissionPasses = cacheMaster.liveMissionPasses;
			}
			if (loginBonuses == null)
			{
				loginBonuses = cacheMaster.loginBonuses;
			}
			if (beginnerLoginBonuses == null)
			{
				beginnerLoginBonuses = cacheMaster.beginnerLoginBonuses;
			}
			if (beginnerLoginBonusSummaries == null)
			{
				beginnerLoginBonusSummaries = cacheMaster.beginnerLoginBonusSummaries;
			}
			if (limitedLoginBonuses == null)
			{
				limitedLoginBonuses = cacheMaster.limitedLoginBonuses;
			}
			if (loginBonusLive2ds == null)
			{
				loginBonusLive2ds = cacheMaster.loginBonusLive2ds;
			}
			if (gachaTickets == null)
			{
				gachaTickets = cacheMaster.gachaTickets;
			}
			if (facilities == null)
			{
				facilities = cacheMaster.facilities;
			}
			if (boosts == null)
			{
				boosts = cacheMaster.boosts;
			}
			if (episodeCharacters == null)
			{
				episodeCharacters = cacheMaster.episodeCharacters;
			}
			if (episodeBackgroundMusics == null)
			{
				episodeBackgroundMusics = cacheMaster.episodeBackgroundMusics;
			}
			if (episodeMusicVideoCostumes == null)
			{
				episodeMusicVideoCostumes = cacheMaster.episodeMusicVideoCostumes;
			}
			if (events == null)
			{
				events = cacheMaster.events;
			}
			
			
			
			
			
			
			if (eventDeckBonuses == null)
			{
				eventDeckBonuses = cacheMaster.eventDeckBonuses;
			}
			if (eventShuffleUnitBonuses == null)
			{
				eventShuffleUnitBonuses = cacheMaster.eventShuffleUnitBonuses;
			}
			if (eventRarityBonusRates == null)
			{
				eventRarityBonusRates = cacheMaster.eventRarityBonusRates;
			}
			if (eventItems == null)
			{
				eventItems = cacheMaster.eventItems;
			}
			if (eventStories == null)
			{
				eventStories = cacheMaster.eventStories;
			}
			if (eventExchangeSummaries == null)
			{
				eventExchangeSummaries = cacheMaster.eventExchangeSummaries;
			}
			if (preliminaryTournaments == null)
			{
				preliminaryTournaments = cacheMaster.preliminaryTournaments;
			}
			if (eventStoryUnits == null)
			{
				eventStoryUnits = cacheMaster.eventStoryUnits;
			}
			if (eventCards == null)
			{
				eventCards = cacheMaster.eventCards;
			}
			if (eventMusics == null)
			{
				eventMusics = cacheMaster.eventMusics;
			}
			if (eventBreakTimes == null)
			{
				eventBreakTimes = cacheMaster.eventBreakTimes;
			}
			if (eventBreakTimeMysekaiStaminas == null)
			{
				eventBreakTimeMysekaiStaminas = cacheMaster.eventBreakTimeMysekaiStaminas;
			}
			if (boostPresents == null)
			{
				boostPresents = cacheMaster.boostPresents;
			}
			if (boostPresentCosts == null)
			{
				boostPresentCosts = cacheMaster.boostPresentCosts;
			}
			if (appeals == null)
			{
				appeals = cacheMaster.appeals;
			}
			if (gameCharacterUnit3dMotions == null)
			{
				gameCharacterUnit3dMotions = cacheMaster.gameCharacterUnit3dMotions;
			}
			if (streamingLiveBgms == null)
			{
				streamingLiveBgms = cacheMaster.streamingLiveBgms;
			}
			if (customProfileTextColors == null)
			{
				customProfileTextColors = cacheMaster.customProfileTextColors;
			}
			if (customProfilePlayerInfoResources == null)
			{
				customProfilePlayerInfoResources = cacheMaster.customProfilePlayerInfoResources;
			}
			if (customProfileGeneralBackgroundResources == null)
			{
				customProfileGeneralBackgroundResources = cacheMaster.customProfileGeneralBackgroundResources;
			}
			if (customProfileStoryBackgroundResources == null)
			{
				customProfileStoryBackgroundResources = cacheMaster.customProfileStoryBackgroundResources;
			}
			if (customProfileCollectionResources == null)
			{
				customProfileCollectionResources = cacheMaster.customProfileCollectionResources;
			}
			if (customProfileMemberStandingPictureResources == null)
			{
				customProfileMemberStandingPictureResources = cacheMaster.customProfileMemberStandingPictureResources;
			}
			if (customProfileShapeResources == null)
			{
				customProfileShapeResources = cacheMaster.customProfileShapeResources;
			}
			if (customProfileTextFonts == null)
			{
				customProfileTextFonts = cacheMaster.customProfileTextFonts;
			}
			if (customProfileMemberResourceExcludeCards == null)
			{
				customProfileMemberResourceExcludeCards = cacheMaster.customProfileMemberResourceExcludeCards;
			}
			if (customProfileEtcResources == null)
			{
				customProfileEtcResources = cacheMaster.customProfileEtcResources;
			}
			if (customProfileCharacterIconResources == null)
			{
				customProfileCharacterIconResources = cacheMaster.customProfileCharacterIconResources;
			}
			if (customProfileMaterialResources == null)
			{
				customProfileMaterialResources = cacheMaster.customProfileMaterialResources;
			}
			if (customProfileUserInterfaceIconResources == null)
			{
				customProfileUserInterfaceIconResources = cacheMaster.customProfileUserInterfaceIconResources;
			}
			if (customProfileGachas == null)
			{
				customProfileGachas = cacheMaster.customProfileGachas;
			}
			if (customProfileGachaShops == null)
			{
				customProfileGachaShops = cacheMaster.customProfileGachaShops;
			}
			if (collectionShopTabs == null)
			{
				collectionShopTabs = cacheMaster.collectionShopTabs;
			}
			if (streamingLiveTickets == null)
			{
				streamingLiveTickets = cacheMaster.streamingLiveTickets;
			}
			if (bondsHonorWords == null)
			{
				bondsHonorWords = cacheMaster.bondsHonorWords;
			}
			if (honorBackgrounds == null)
			{
				honorBackgrounds = cacheMaster.honorBackgrounds;
			}
			if (honorWords == null)
			{
				honorWords = cacheMaster.honorWords;
			}
			if (friendInvitationCampaigns == null)
			{
				friendInvitationCampaigns = cacheMaster.friendInvitationCampaigns;
			}
			
			
			
			
			
			if (bondsHonors == null)
			{
				bondsHonors = cacheMaster.bondsHonors;
			}
			if (specialSeasons == null)
			{
				specialSeasons = cacheMaster.specialSeasons;
			}
			if (specialSeasonAreas == null)
			{
				specialSeasonAreas = cacheMaster.specialSeasonAreas;
			}
			if (bonds == null)
			{
				bonds = cacheMaster.bonds;
			}
			if (bondsRewards == null)
			{
				bondsRewards = cacheMaster.bondsRewards;
			}
			if (bondLive2ds == null)
			{
				bondLive2ds = cacheMaster.bondLive2ds;
			}
			if (bondRankUpLive2ds == null)
			{
				bondRankUpLive2ds = cacheMaster.bondRankUpLive2ds;
			}
			if (virtualBoothShops == null)
			{
				virtualBoothShops = cacheMaster.virtualBoothShops;
			}
			if (clientConfigs == null)
			{
				clientConfigs = cacheMaster.clientConfigs;
			}
			if (ingameNoteJudgeTechnicalScores == null)
			{
				ingameNoteJudgeTechnicalScores = cacheMaster.ingameNoteJudgeTechnicalScores;
			}
			if (rankMatchPenalty == null)
			{
				rankMatchPenalty = cacheMaster.rankMatchPenalty;
			}
			if (rankMatchPlacement == null)
			{
				rankMatchPlacement = cacheMaster.rankMatchPlacement;
			}
			if (rankMatchBonusPointCondition == null)
			{
				rankMatchBonusPointCondition = cacheMaster.rankMatchBonusPointCondition;
			}
			if (rankMatchTier == null)
			{
				rankMatchTier = cacheMaster.rankMatchTier;
			}
			if (rankMatchGrade == null)
			{
				rankMatchGrade = cacheMaster.rankMatchGrade;
			}
			if (rankMatchClass == null)
			{
				rankMatchClass = cacheMaster.rankMatchClass;
			}
			if (rankMatchSeason == null)
			{
				rankMatchSeason = cacheMaster.rankMatchSeason;
			}
			if (rankMatchTierBonusPoints == null)
			{
				rankMatchTierBonusPoints = cacheMaster.rankMatchTierBonusPoints;
			}
			if (virtualLivePamphlets == null)
			{
				virtualLivePamphlets = cacheMaster.virtualLivePamphlets;
			}
			if (musicAssetVariants == null)
			{
				musicAssetVariants = cacheMaster.musicAssetVariants;
			}
			if (musicCategories == null)
			{
				musicCategories = cacheMaster.musicCategories;
			}
			if (musicOriginals == null)
			{
				musicOriginals = cacheMaster.musicOriginals;
			}
			if (limitedTitleScreens == null)
			{
				limitedTitleScreens = cacheMaster.limitedTitleScreens;
			}
			if (characterMissionV2s == null)
			{
				characterMissionV2s = cacheMaster.characterMissionV2s;
			}
			if (characterMissionV2ParameterGroups == null)
			{
				characterMissionV2ParameterGroups = cacheMaster.characterMissionV2ParameterGroups;
			}
			if (characterMissionV2AreaItems == null)
			{
				characterMissionV2AreaItems = cacheMaster.characterMissionV2AreaItems;
			}
			if (characterMissionV2Exs == null)
			{
				characterMissionV2Exs = cacheMaster.characterMissionV2Exs;
			}
			if (paidVirtualLives == null)
			{
				paidVirtualLives = cacheMaster.paidVirtualLives;
			}
			if (streamingLiveArchives == null)
			{
				streamingLiveArchives = cacheMaster.streamingLiveArchives;
			}
			if (paidVirtualLiveShopItems == null)
			{
				paidVirtualLiveShopItems = cacheMaster.paidVirtualLiveShopItems;
			}
			if (streamingLiveCategory == null)
			{
				streamingLiveCategory = cacheMaster.streamingLiveCategory;
			}
			if (paidVirtualLiveShopItemGroups == null)
			{
				paidVirtualLiveShopItemGroups = cacheMaster.paidVirtualLiveShopItemGroups;
			}
			if (mysekaiSystemFixtures == null)
			{
				mysekaiSystemFixtures = cacheMaster.mysekaiSystemFixtures;
			}
			if (mysekaiFixtures == null)
			{
				mysekaiFixtures = cacheMaster.mysekaiFixtures;
			}
			if (mysekaiFixtureTags == null)
			{
				mysekaiFixtureTags = cacheMaster.mysekaiFixtureTags;
			}
			if (mysekaiFixtureTagGroups == null)
			{
				mysekaiFixtureTagGroups = cacheMaster.mysekaiFixtureTagGroups;
			}
			if (mysekaiFixtureTabViews == null)
			{
				mysekaiFixtureTabViews = cacheMaster.mysekaiFixtureTabViews;
			}
			if (mysekaiFixtureMainGenres == null)
			{
				mysekaiFixtureMainGenres = cacheMaster.mysekaiFixtureMainGenres;
			}
			if (mysekaiFixtureSubGenres == null)
			{
				mysekaiFixtureSubGenres = cacheMaster.mysekaiFixtureSubGenres;
			}
			if (mysekaiFixturePlayerTimelines == null)
			{
				mysekaiFixturePlayerTimelines = cacheMaster.mysekaiFixturePlayerTimelines;
			}
			if (mysekaiSiteMysekaiPhenomenaSounds == null)
			{
				mysekaiSiteMysekaiPhenomenaSounds = cacheMaster.mysekaiSiteMysekaiPhenomenaSounds;
			}
			if (mysekaiCharacterTalkTweetAfterEditHousingLayouts == null)
			{
				mysekaiCharacterTalkTweetAfterEditHousingLayouts = cacheMaster.mysekaiCharacterTalkTweetAfterEditHousingLayouts;
			}
			if (mysekaiItemTabs == null)
			{
				mysekaiItemTabs = cacheMaster.mysekaiItemTabs;
			}
			if (mysekaiMaterialTabs == null)
			{
				mysekaiMaterialTabs = cacheMaster.mysekaiMaterialTabs;
			}
			if (mysekaiToolTabs == null)
			{
				mysekaiToolTabs = cacheMaster.mysekaiToolTabs;
			}
			if (mysekaiSites == null)
			{
				mysekaiSites = cacheMaster.mysekaiSites;
			}
			if (mysekaiSiteLevels == null)
			{
				mysekaiSiteLevels = cacheMaster.mysekaiSiteLevels;
			}
			if (mysekaiSiteGroups == null)
			{
				mysekaiSiteGroups = cacheMaster.mysekaiSiteGroups;
			}
			if (mysekaiSiteLayouts == null)
			{
				mysekaiSiteLayouts = cacheMaster.mysekaiSiteLayouts;
			}
			if (mysekaiSiteHarvestFixtures == null)
			{
				mysekaiSiteHarvestFixtures = cacheMaster.mysekaiSiteHarvestFixtures;
			}
			if (mysekaiSiteBulkHarvests == null)
			{
				mysekaiSiteBulkHarvests = cacheMaster.mysekaiSiteBulkHarvests;
			}
			if (mysekaiSiteBulkHarvestTargets == null)
			{
				mysekaiSiteBulkHarvestTargets = cacheMaster.mysekaiSiteBulkHarvestTargets;
			}
			if (mysekaiSiteBulkHarvestTargetGroups == null)
			{
				mysekaiSiteBulkHarvestTargetGroups = cacheMaster.mysekaiSiteBulkHarvestTargetGroups;
			}
			if (mysekaiShops == null)
			{
				mysekaiShops = cacheMaster.mysekaiShops;
			}
			if (mysekaiShopCosts == null)
			{
				mysekaiShopCosts = cacheMaster.mysekaiShopCosts;
			}
			if (mysekaiStaminas == null)
			{
				mysekaiStaminas = cacheMaster.mysekaiStaminas;
			}
			if (mysekaiStaminaRecovery == null)
			{
				mysekaiStaminaRecovery = cacheMaster.mysekaiStaminaRecovery;
			}
			if (mysekaiTutorialUseResources == null)
			{
				mysekaiTutorialUseResources = cacheMaster.mysekaiTutorialUseResources;
			}
			if (mysekaiSiteBgms == null)
			{
				mysekaiSiteBgms = cacheMaster.mysekaiSiteBgms;
			}
			if (mysekaiPhenomenas == null)
			{
				mysekaiPhenomenas = cacheMaster.mysekaiPhenomenas;
			}
			if (mysekaiPhenomenaGroups == null)
			{
				mysekaiPhenomenaGroups = cacheMaster.mysekaiPhenomenaGroups;
			}
			if (mysekaiPhenomenaBgms == null)
			{
				mysekaiPhenomenaBgms = cacheMaster.mysekaiPhenomenaBgms;
			}
			if (mysekaiFixturePutSounds == null)
			{
				mysekaiFixturePutSounds = cacheMaster.mysekaiFixturePutSounds;
			}
			if (mysekaiPhenomenaBackgroundColors == null)
			{
				mysekaiPhenomenaBackgroundColors = cacheMaster.mysekaiPhenomenaBackgroundColors;
			}
			if (mysekaiRefreshTimePeriods == null)
			{
				mysekaiRefreshTimePeriods = cacheMaster.mysekaiRefreshTimePeriods;
			}
			if (mysekaiReleaseConditionIcons == null)
			{
				mysekaiReleaseConditionIcons = cacheMaster.mysekaiReleaseConditionIcons;
			}
			if (mysekaiRankReleases == null)
			{
				mysekaiRankReleases = cacheMaster.mysekaiRankReleases;
			}
			if (mysekaiFixturePutLimitLevels == null)
			{
				mysekaiFixturePutLimitLevels = cacheMaster.mysekaiFixturePutLimitLevels;
			}
			if (mysekaiCharacterTalks == null)
			{
				mysekaiCharacterTalks = cacheMaster.mysekaiCharacterTalks;
			}
			if (mysekaiTutorialMysekaiCharacterTalkFixtureUniques == null)
			{
				mysekaiTutorialMysekaiCharacterTalkFixtureUniques = cacheMaster.mysekaiTutorialMysekaiCharacterTalkFixtureUniques;
			}
			if (mysekaiTutorialTalks == null)
			{
				mysekaiTutorialTalks = cacheMaster.mysekaiTutorialTalks;
			}
			if (mysekaiTutorialCutScenes == null)
			{
				mysekaiTutorialCutScenes = cacheMaster.mysekaiTutorialCutScenes;
			}
			if (mysekaiCharacterTalkMotions == null)
			{
				mysekaiCharacterTalkMotions = cacheMaster.mysekaiCharacterTalkMotions;
			}
			if (mysekaiCharacterTalkTogetherCommunications == null)
			{
				mysekaiCharacterTalkTogetherCommunications = cacheMaster.mysekaiCharacterTalkTogetherCommunications;
			}
			if (mysekaiCharacterTalkTweets == null)
			{
				mysekaiCharacterTalkTweets = cacheMaster.mysekaiCharacterTalkTweets;
			}
			if (mysekaiCharacterTalkNoTalkMysekaiFixtureActions == null)
			{
				mysekaiCharacterTalkNoTalkMysekaiFixtureActions = cacheMaster.mysekaiCharacterTalkNoTalkMysekaiFixtureActions;
			}
			if (mysekaiCharacterTalkActionPoints == null)
			{
				mysekaiCharacterTalkActionPoints = cacheMaster.mysekaiCharacterTalkActionPoints;
			}
			if (mysekaiCharacterTalkTweetGreetings == null)
			{
				mysekaiCharacterTalkTweetGreetings = cacheMaster.mysekaiCharacterTalkTweetGreetings;
			}
			if (mysekaiPhenomenaTimePeriodTypeIntValues == null)
			{
				mysekaiPhenomenaTimePeriodTypeIntValues = cacheMaster.mysekaiPhenomenaTimePeriodTypeIntValues;
			}
			if (mysekaiCharacterTalkTweetGreetingConditions == null)
			{
				mysekaiCharacterTalkTweetGreetingConditions = cacheMaster.mysekaiCharacterTalkTweetGreetingConditions;
			}
			if (mysekaiCharacterTalkTweetWithoutRelatedTalks == null)
			{
				mysekaiCharacterTalkTweetWithoutRelatedTalks = cacheMaster.mysekaiCharacterTalkTweetWithoutRelatedTalks;
			}
			if (mysekaiCharacterTalkTweetHousingRoomSiteEntries == null)
			{
				mysekaiCharacterTalkTweetHousingRoomSiteEntries = cacheMaster.mysekaiCharacterTalkTweetHousingRoomSiteEntries;
			}
			if (mysekaiCharacterTalkConditions == null)
			{
				mysekaiCharacterTalkConditions = cacheMaster.mysekaiCharacterTalkConditions;
			}
			if (mysekaiCharacterTalkConditionGroups == null)
			{
				mysekaiCharacterTalkConditionGroups = cacheMaster.mysekaiCharacterTalkConditionGroups;
			}
			if (mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups == null)
			{
				mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = cacheMaster.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;
			}
			if (mysekaiCharacterTalkFixtureCommonTweetGroups == null)
			{
				mysekaiCharacterTalkFixtureCommonTweetGroups = cacheMaster.mysekaiCharacterTalkFixtureCommonTweetGroups;
			}
			if (mysekaiCharacterTalkFixtureCommons == null)
			{
				mysekaiCharacterTalkFixtureCommons = cacheMaster.mysekaiCharacterTalkFixtureCommons;
			}
			if (mysekaiCharacterTalkFixtureTimelines == null)
			{
				mysekaiCharacterTalkFixtureTimelines = cacheMaster.mysekaiCharacterTalkFixtureTimelines;
			}
			if (mysekaiCharacterTalkSomeCharacterTalks == null)
			{
				mysekaiCharacterTalkSomeCharacterTalks = cacheMaster.mysekaiCharacterTalkSomeCharacterTalks;
			}
			if (mysekaiCharacterTalkPreActions == null)
			{
				mysekaiCharacterTalkPreActions = cacheMaster.mysekaiCharacterTalkPreActions;
			}
			if (mysekaiCharacterTalkTerms == null)
			{
				mysekaiCharacterTalkTerms = cacheMaster.mysekaiCharacterTalkTerms;
			}
			if (mysekaiPhotoGameCharacterUnitCalls == null)
			{
				mysekaiPhotoGameCharacterUnitCalls = cacheMaster.mysekaiPhotoGameCharacterUnitCalls;
			}
			if (mysekaiFixtureTogetherCommunications == null)
			{
				mysekaiFixtureTogetherCommunications = cacheMaster.mysekaiFixtureTogetherCommunications;
			}
			if (mysekaiCutScenes == null)
			{
				mysekaiCutScenes = cacheMaster.mysekaiCutScenes;
			}
			if (mysekaiBlueprints == null)
			{
				mysekaiBlueprints = cacheMaster.mysekaiBlueprints;
			}
			if (mysekaiBlueprintTerms == null)
			{
				mysekaiBlueprintTerms = cacheMaster.mysekaiBlueprintTerms;
			}
			if (mysekaiBlueprintMysekaiMaterialCosts == null)
			{
				mysekaiBlueprintMysekaiMaterialCosts = cacheMaster.mysekaiBlueprintMysekaiMaterialCosts;
			}
			if (mysekaiBlueprintTermMysekaiMaterialCosts == null)
			{
				mysekaiBlueprintTermMysekaiMaterialCosts = cacheMaster.mysekaiBlueprintTermMysekaiMaterialCosts;
			}
			if (penlightUnits == null)
			{
				penlightUnits = cacheMaster.penlightUnits;
			}
			if (mysekaiGameCharacterUnitGroups == null)
			{
				mysekaiGameCharacterUnitGroups = cacheMaster.mysekaiGameCharacterUnitGroups;
			}
			if (mysekaiTools == null)
			{
				mysekaiTools = cacheMaster.mysekaiTools;
			}
			if (mysekaiItems == null)
			{
				mysekaiItems = cacheMaster.mysekaiItems;
			}
			if (mysekaiMaterials == null)
			{
				mysekaiMaterials = cacheMaster.mysekaiMaterials;
			}
			if (mysekaiGates == null)
			{
				mysekaiGates = cacheMaster.mysekaiGates;
			}
			if (mysekaiGateLevels == null)
			{
				mysekaiGateLevels = cacheMaster.mysekaiGateLevels;
			}
			if (mysekaiGateMaterialGroups == null)
			{
				mysekaiGateMaterialGroups = cacheMaster.mysekaiGateMaterialGroups;
			}
			if (mysekaiGateCharacterVisitCountRates == null)
			{
				mysekaiGateCharacterVisitCountRates = cacheMaster.mysekaiGateCharacterVisitCountRates;
			}
			if (mysekaiGateCharacterLotteries == null)
			{
				mysekaiGateCharacterLotteries = cacheMaster.mysekaiGateCharacterLotteries;
			}
			if (mysekaiGateSkins == null)
			{
				mysekaiGateSkins = cacheMaster.mysekaiGateSkins;
			}
			if (mysekaiGateCommonSkins == null)
			{
				mysekaiGateCommonSkins = cacheMaster.mysekaiGateCommonSkins;
			}
			if (mysekaiGateUnitSkins == null)
			{
				mysekaiGateUnitSkins = cacheMaster.mysekaiGateUnitSkins;
			}
			if (mysekaiGateRefreshSchedules == null)
			{
				mysekaiGateRefreshSchedules = cacheMaster.mysekaiGateRefreshSchedules;
			}
			if (mysekaiRanks == null)
			{
				mysekaiRanks = cacheMaster.mysekaiRanks;
			}
			if (mysekaiCustomFixtures == null)
			{
				mysekaiCustomFixtures = cacheMaster.mysekaiCustomFixtures;
			}
			if (mysekaiFixturePlants == null)
			{
				mysekaiFixturePlants = cacheMaster.mysekaiFixturePlants;
			}
			if (mysekaiFixturePossessions == null)
			{
				mysekaiFixturePossessions = cacheMaster.mysekaiFixturePossessions;
			}
			if (mysekaiMaterialPossessions == null)
			{
				mysekaiMaterialPossessions = cacheMaster.mysekaiMaterialPossessions;
			}
			if (mysekaiMusicRecords == null)
			{
				mysekaiMusicRecords = cacheMaster.mysekaiMusicRecords;
			}
			if (mysekaiMaterialGameCharacterRelations == null)
			{
				mysekaiMaterialGameCharacterRelations = cacheMaster.mysekaiMaterialGameCharacterRelations;
			}
			if (mysekaiBlueprintMysekaiCanvasRelations == null)
			{
				mysekaiBlueprintMysekaiCanvasRelations = cacheMaster.mysekaiBlueprintMysekaiCanvasRelations;
			}
			if (cardMysekaiCanvasBonuses == null)
			{
				cardMysekaiCanvasBonuses = cacheMaster.cardMysekaiCanvasBonuses;
			}
			if (mysekaiFixtureOnlyDisassembleMaterials == null)
			{
				mysekaiFixtureOnlyDisassembleMaterials = cacheMaster.mysekaiFixtureOnlyDisassembleMaterials;
			}
			if (mysekaiRecycleResources == null)
			{
				mysekaiRecycleResources = cacheMaster.mysekaiRecycleResources;
			}
			if (mysekaiSiteHousingPreset == null)
			{
				mysekaiSiteHousingPreset = cacheMaster.mysekaiSiteHousingPreset;
			}
			if (mysekaiSiteHousingPresetGroups == null)
			{
				mysekaiSiteHousingPresetGroups = cacheMaster.mysekaiSiteHousingPresetGroups;
			}
			if (mysekaiSiteHousingLayoutUnavailableZones == null)
			{
				mysekaiSiteHousingLayoutUnavailableZones = cacheMaster.mysekaiSiteHousingLayoutUnavailableZones;
			}
			if (mysekaiConvertItems == null)
			{
				mysekaiConvertItems = cacheMaster.mysekaiConvertItems;
			}
			if (mysekaiConvertItemTabs == null)
			{
				mysekaiConvertItemTabs = cacheMaster.mysekaiConvertItemTabs;
			}
			if (mysekaiConvertItemObtainMysekaiBlueprints == null)
			{
				mysekaiConvertItemObtainMysekaiBlueprints = cacheMaster.mysekaiConvertItemObtainMysekaiBlueprints;
			}
			if (mysekaiConvertItemObtainMysekaiMusicRecords == null)
			{
				mysekaiConvertItemObtainMysekaiMusicRecords = cacheMaster.mysekaiConvertItemObtainMysekaiMusicRecords;
			}
			if (mysekaiConvertItemObtainMysekaiBlueprintChoices == null)
			{
				mysekaiConvertItemObtainMysekaiBlueprintChoices = cacheMaster.mysekaiConvertItemObtainMysekaiBlueprintChoices;
			}
			if (mysekaiConvertFixtureLevelReleases == null)
			{
				mysekaiConvertFixtureLevelReleases = cacheMaster.mysekaiConvertFixtureLevelReleases;
			}
			if (mysekaiConvertFixtureSlot == null)
			{
				mysekaiConvertFixtureSlot = cacheMaster.mysekaiConvertFixtureSlot;
			}
			if (mysekaiMusicRecordCategories == null)
			{
				mysekaiMusicRecordCategories = cacheMaster.mysekaiMusicRecordCategories;
			}
			if (mysekaiPhotoDecorations == null)
			{
				mysekaiPhotoDecorations = cacheMaster.mysekaiPhotoDecorations;
			}
			if (mysekaiPhotoEffects == null)
			{
				mysekaiPhotoEffects = cacheMaster.mysekaiPhotoEffects;
			}
			if (mysekaiSystemFixtureTypeIcons == null)
			{
				mysekaiSystemFixtureTypeIcons = cacheMaster.mysekaiSystemFixtureTypeIcons;
			}
			if (mysekaiNormalMissionSheets == null)
			{
				mysekaiNormalMissionSheets = cacheMaster.mysekaiNormalMissionSheets;
			}
			if (mysekaiNormalMissions == null)
			{
				mysekaiNormalMissions = cacheMaster.mysekaiNormalMissions;
			}
			if (mysekaiNormalMissionRewards == null)
			{
				mysekaiNormalMissionRewards = cacheMaster.mysekaiNormalMissionRewards;
			}
			if (mysekaiNormalMissionRewardMysekaiRankObtainedExps == null)
			{
				mysekaiNormalMissionRewardMysekaiRankObtainedExps = cacheMaster.mysekaiNormalMissionRewardMysekaiRankObtainedExps;
			}
			if (mysekaiColorfulpass == null)
			{
				mysekaiColorfulpass = cacheMaster.mysekaiColorfulpass;
			}
			if (mysekaiMissionPasses == null)
			{
				mysekaiMissionPasses = cacheMaster.mysekaiMissionPasses;
			}
			if (mysekaiLiveMissionRewardGameCharacters == null)
			{
				mysekaiLiveMissionRewardGameCharacters = cacheMaster.mysekaiLiveMissionRewardGameCharacters;
			}
			if (mysekaiLiveMissionRewardMysekaiFixtures == null)
			{
				mysekaiLiveMissionRewardMysekaiFixtures = cacheMaster.mysekaiLiveMissionRewardMysekaiFixtures;
			}
			if (mysekaiFixtureMysekaiFixtureLabelRelations == null)
			{
				mysekaiFixtureMysekaiFixtureLabelRelations = cacheMaster.mysekaiFixtureMysekaiFixtureLabelRelations;
			}
			if (mysekaiFixtureLabels == null)
			{
				mysekaiFixtureLabels = cacheMaster.mysekaiFixtureLabels;
			}
			if (mysekaiFixtureFootsteps == null)
			{
				mysekaiFixtureFootsteps = cacheMaster.mysekaiFixtureFootsteps;
			}
			if (mysekaiSiteFootsteps == null)
			{
				mysekaiSiteFootsteps = cacheMaster.mysekaiSiteFootsteps;
				if (mysekaiSiteFootsteps == null)
				{
					mysekaiSiteFootsteps = cacheMaster.mysekaiSiteFootsteps;
				}
			}
			if (mysekaiBlueprintShops == null)
			{
				mysekaiBlueprintShops = cacheMaster.mysekaiBlueprintShops;
			}
			if (mysekaiMissionMysekaiFixtureGroups == null)
			{
				mysekaiMissionMysekaiFixtureGroups = cacheMaster.mysekaiMissionMysekaiFixtureGroups;
			}
			if (mysekaiReleaseElements == null)
			{
				mysekaiReleaseElements = cacheMaster.mysekaiReleaseElements;
			}
			if (mysekaiTutorialMysekaiStaminaLimits == null)
			{
				mysekaiTutorialMysekaiStaminaLimits = cacheMaster.mysekaiTutorialMysekaiStaminaLimits;
			}
			if (mysekaiTutorialMysekaiSiteHarvestFixtureGroups == null)
			{
				mysekaiTutorialMysekaiSiteHarvestFixtureGroups = cacheMaster.mysekaiTutorialMysekaiSiteHarvestFixtureGroups;
			}
			if (mysekaiRankObtainedExps == null)
			{
				mysekaiRankObtainedExps = cacheMaster.mysekaiRankObtainedExps;
			}
			if (virtualItemRelations == null)
			{
				virtualItemRelations = cacheMaster.virtualItemRelations;
			}
			if (virtualLiveCheerMessageRelations == null)
			{
				virtualLiveCheerMessageRelations = cacheMaster.virtualLiveCheerMessageRelations;
			}
			if (worldBlooms == null)
			{
				worldBlooms = cacheMaster.worldBlooms;
			}
			if (another3dmvCutIns == null)
			{
				another3dmvCutIns = cacheMaster.another3dmvCutIns;
			}
			if (worldBloomSupportDeckBonuses == null)
			{
				worldBloomSupportDeckBonuses = cacheMaster.worldBloomSupportDeckBonuses;
			}
			if (worldBloomChapterRankingRewardRanges == null)
			{
				worldBloomChapterRankingRewardRanges = cacheMaster.worldBloomChapterRankingRewardRanges;
			}
			if (subGameCharacters == null)
			{
				subGameCharacters = cacheMaster.subGameCharacters;
			}
			if (cardExtras == null)
			{
				cardExtras = cacheMaster.cardExtras;
			}
			if (musicSoundTracks == null)
			{
				musicSoundTracks = cacheMaster.musicSoundTracks;
			}
			if (musicSoundTrackCategories == null)
			{
				musicSoundTrackCategories = cacheMaster.musicSoundTrackCategories;
			}
			if (adRewards == null)
			{
				adRewards = cacheMaster.adRewards;
			}
			if (characterArchiveVoices == null)
			{
				characterArchiveVoices = cacheMaster.characterArchiveVoices;
			}
			if (characterArchiveVoiceTags == null)
			{
				characterArchiveVoiceTags = cacheMaster.characterArchiveVoiceTags;
			}
			if (liveClearVoices == null)
			{
				liveClearVoices = cacheMaster.liveClearVoices;
			}
			if (billingShopTabParents == null)
			{
				billingShopTabParents = cacheMaster.billingShopTabParents;
			}
			if (billingShopTabChildren == null)
			{
				billingShopTabChildren = cacheMaster.billingShopTabChildren;
			}
			if (materialAutoExchangeMusicVocals == null)
			{
				materialAutoExchangeMusicVocals = cacheMaster.materialAutoExchangeMusicVocals;
			}
			if (areaSpiritWorldTrees == null)
			{
				areaSpiritWorldTrees = cacheMaster.areaSpiritWorldTrees;
			}
			if (areaDecorations == null)
			{
				areaDecorations = cacheMaster.areaDecorations;
			}
			if (storyMissions == null)
			{
				storyMissions = cacheMaster.storyMissions;
			}
			if (mysekaiFixtureGameCharacterGroupPerformanceBonuses == null)
			{
				mysekaiFixtureGameCharacterGroupPerformanceBonuses = cacheMaster.mysekaiFixtureGameCharacterGroupPerformanceBonuses;
			}
			if (mysekaiFixtureGameCharacterPerformanceBonusLimit == null)
			{
				mysekaiFixtureGameCharacterPerformanceBonusLimit = cacheMaster.mysekaiFixtureGameCharacterPerformanceBonusLimit;
			}
			if (mysekaiFixtureGameCharacterGroups == null)
			{
				mysekaiFixtureGameCharacterGroups = cacheMaster.mysekaiFixtureGameCharacterGroups;
			}
			if (serialCodeCampaigns == null)
			{
				serialCodeCampaigns = cacheMaster.serialCodeCampaigns;
			}
			if (serialCodeItems == null)
			{
				serialCodeItems = cacheMaster.serialCodeItems;
			}
			if (mysekaiHousingExhibitions == null)
			{
				mysekaiHousingExhibitions = cacheMaster.mysekaiHousingExhibitions;
			}
			if (mysekaiCharacterTalkSoloActions == null)
			{
				mysekaiCharacterTalkSoloActions = cacheMaster.mysekaiCharacterTalkSoloActions;
			}
			if (virtualShopItemFirstPurchaseBonuses == null)
			{
				virtualShopItemFirstPurchaseBonuses = cacheMaster.virtualShopItemFirstPurchaseBonuses;
			}
			if (subGameCharacterPenlightColors == null)
			{
				subGameCharacterPenlightColors = cacheMaster.subGameCharacterPenlightColors;
			}
			if (characterArchiveMysekaiCharacterTalkGroups == null)
			{
				characterArchiveMysekaiCharacterTalkGroups = cacheMaster.characterArchiveMysekaiCharacterTalkGroups;
			}
			if (worldBloomSupportDeckUnitEventLimitedBonuses == null)
			{
				worldBloomSupportDeckUnitEventLimitedBonuses = cacheMaster.worldBloomSupportDeckUnitEventLimitedBonuses;
			}
			if (playerFrames == null)
			{
				playerFrames = cacheMaster.playerFrames;
			}
			if (playerFrameGroups == null)
			{
				playerFrameGroups = cacheMaster.playerFrameGroups;
			}
			if (playerFrameParts == null)
			{
				playerFrameParts = cacheMaster.playerFrameParts;
			}
			if (mysekaiFixtureIdleTimelines == null)
			{
				mysekaiFixtureIdleTimelines = cacheMaster.mysekaiFixtureIdleTimelines;
			}
			if (mysekaiFixtureCharacter2ds == null)
			{
				mysekaiFixtureCharacter2ds = cacheMaster.mysekaiFixtureCharacter2ds;
			}
			if (worldBloomCostume2ds == null)
			{
				worldBloomCostume2ds = cacheMaster.worldBloomCostume2ds;
			}
			if (oneTimeBehaviors == null)
			{
				oneTimeBehaviors = cacheMaster.oneTimeBehaviors;
			}
			if (eventHonorBonuses == null)
			{
				eventHonorBonuses = cacheMaster.eventHonorBonuses;
			}
			if (eventSkillScoreUpLimits == null)
			{
				eventSkillScoreUpLimits = cacheMaster.eventSkillScoreUpLimits;
			}
			if (eventCardBonusLimits == null)
			{
				eventCardBonusLimits = cacheMaster.eventCardBonusLimits;
			}
			if (eventMysekaiFixtureGameCharacterPerformanceBonusLimits == null)
			{
				eventMysekaiFixtureGameCharacterPerformanceBonusLimits = cacheMaster.eventMysekaiFixtureGameCharacterPerformanceBonusLimits;
			}
			if (eventTotalPowerLimits == null)
			{
				eventTotalPowerLimits = cacheMaster.eventTotalPowerLimits;
			}
			if (mysekaiHousingCompetitions == null)
			{
				mysekaiHousingCompetitions = cacheMaster.mysekaiHousingCompetitions;
			}
			if (mysekaiHousingCompetitionLotteryHours == null)
			{
				mysekaiHousingCompetitionLotteryHours = cacheMaster.mysekaiHousingCompetitionLotteryHours;
			}
			if (mysekaiHousingCompetitionReviewRanks == null)
			{
				mysekaiHousingCompetitionReviewRanks = cacheMaster.mysekaiHousingCompetitionReviewRanks;
			}
			if (mysekaiFixtureDisassembleResources == null)
			{
				mysekaiFixtureDisassembleResources = cacheMaster.mysekaiFixtureDisassembleResources;
			}
			if (birthdayParties == null)
			{
				birthdayParties = cacheMaster.birthdayParties;
			}
			if (birthdayPartyDeliveryRewards == null)
			{
				birthdayPartyDeliveryRewards = cacheMaster.birthdayPartyDeliveryRewards;
			}
			if (birthdayPartyDeliveryTotalRewards == null)
			{
				birthdayPartyDeliveryTotalRewards = cacheMaster.birthdayPartyDeliveryTotalRewards;
			}
			if (birthdayPartyDeliveryPointBonuses == null)
			{
				birthdayPartyDeliveryPointBonuses = cacheMaster.birthdayPartyDeliveryPointBonuses;
			}
			if (birthdayPartyMysekaiFixtures == null)
			{
				birthdayPartyMysekaiFixtures = cacheMaster.birthdayPartyMysekaiFixtures;
			}
			if (birthdayPartyScenarios == null)
			{
				birthdayPartyScenarios = cacheMaster.birthdayPartyScenarios;
			}
			if (collaborationModes == null)
			{
				collaborationModes = cacheMaster.collaborationModes;
			}
			if (customMusicScoreTags == null)
			{
				customMusicScoreTags = cacheMaster.customMusicScoreTags;
			}
			if (customMusicScoreDifficultyPlayLevels == null)
			{
				customMusicScoreDifficultyPlayLevels = cacheMaster.customMusicScoreDifficultyPlayLevels;
			}
			if (customMusicScoreOfficialCreatorProfiles == null)
			{
				customMusicScoreOfficialCreatorProfiles = cacheMaster.customMusicScoreOfficialCreatorProfiles;
			}
			if (customMusicScoreOfficialCreators == null)
			{
				customMusicScoreOfficialCreators = cacheMaster.customMusicScoreOfficialCreators;
			}
		}
	}
}
