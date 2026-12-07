using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai
{
	public sealed class CachedMaserDataAllFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CachedMaserDataAll>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public CachedMaserDataAllFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "gameCharacters", 0 },
				{ "outsideCharacters", 1 },
				{ "unitProfiles", 2 },
				{ "actionSets", 3 },
				{ "areas", 4 },
				{ "character2ds", 5 },
				{ "cards", 6 },
				{ "bonds", 7 },
				{ "bondRewards", 8 },
				{ "skills", 9 },
				{ "cardEpisodes", 10 },
				{ "cardRarities", 11 },
				{ "cardSupplies", 12 },
				{ "cardSupplyGroups", 13 },
				{ "musicAlls", 14 },
				{ "musicCollaborations", 15 },
				{ "musicDifficulties", 16 },
				{ "musicTags", 17 },
				{ "releaseConditions", 18 },
				{ "playLevelScores", 19 },
				{ "shops", 20 },
				{ "shopItems", 21 },
				{ "areaItems", 22 },
				{ "areaItemLevels", 23 },
				{ "materials", 24 },
				{ "ingamePlayLevels", 25 },
				{ "ingameNotes", 26 },
				{ "ingameNoteJudges", 27 },
				{ "ingameCombos", 28 },
				{ "ingameCutins", 29 },
				{ "ingameJudgeFrames", 30 },
				{ "customProfileGachaTabs", 31 },
				{ "practiceTickets", 32 },
				{ "skillPracticeTickets", 33 },
				{ "levels", 34 },
				{ "unitStoryEpisodeGroups", 35 },
				{ "unitStories", 36 },
				{ "specialStories", 37 },
				{ "configs", 38 },
				{ "costume3ds", 39 },
				{ "costume3dModels", 40 },
				{ "costume3dModelNotAvailablePatterns", 41 },
				{ "defaultAccessoryCostume3dModels", 42 },
				{ "defaultAccessoryCostume3dModelsByIdAndUnitType", 43 },
				{ "cardCostume3ds", 44 },
				{ "costume2ds", 45 },
				{ "customProfileCollectionResourceUnits", 46 },
				{ "topics", 47 },
				{ "ruleSlides", 48 },
				{ "liveStages", 49 },
				{ "multiLiveLobbies", 50 },
				{ "masterLessons", 51 },
				{ "masterLessonTableByRarity", 52 },
				{ "masterLessonRewards", 53 },
				{ "cardSkillCosts", 54 },
				{ "cardExchangeResources", 55 },
				{ "materialExchanges", 56 },
				{ "jewelBehavior", 57 },
				{ "boostItems", 58 },
				{ "googleAchievements", 59 },
				{ "stamps", 60 },
				{ "characterRanks", 61 },
				{ "characterRankTableByCharacterId", 62 },
				{ "characterMissionTypeOrders", 63 },
				{ "musicVocals", 64 },
				{ "musicAchievements", 65 },
				{ "musicDanceMembers", 66 },
				{ "systemLive2ds", 67 },
				{ "bondsLive2ds", 68 },
				{ "bondsRankUpLive2ds", 69 },
				{ "normalMissions", 70 },
				{ "beginnerMissions", 71 },
				{ "beginnerMissionV2s", 72 },
				{ "honorMissions", 73 },
				{ "honorMissionTypeOrders", 74 },
				{ "liveMissions", 75 },
				{ "eventMissions", 76 },
				{ "eventMissionSelectableRewards", 77 },
				{ "liveMissionPeriods", 78 },
				{ "penlights", 79 },
				{ "penlightColors", 80 },
				{ "areaPlaylists", 81 },
				{ "tip", 82 },
				{ "gachaCeilItems", 83 },
				{ "gachaCeilExchangeSummaries", 84 },
				{ "playerRankRewards", 85 },
				{ "characterProfiles", 86 },
				{ "honors", 87 },
				{ "honorGroups", 88 },
				{ "challengeLives", 89 },
				{ "challengeLiveDecks", 90 },
				{ "challengeLiveStages", 91 },
				{ "challengeLiveStageExs", 92 },
				{ "challengeLiveHighScoreRewards", 93 },
				{ "challengeLiveCharacters", 94 },
				{ "challengeLivePlayDayRewardPeriods", 95 },
				{ "virtualLiveCheerMessages", 96 },
				{ "virtualLiveCheerMessageDisplayLimits", 97 },
				{ "panelMissionCampaigns", 98 },
				{ "wordings", 99 },
				{ "avatarAccessories", 100 },
				{ "avatarCostumes", 101 },
				{ "avatarMotions", 102 },
				{ "avatarSkinColors", 103 },
				{ "avatarCoordinates", 104 },
				{ "virtualShops", 105 },
				{ "virtualShopItems", 106 },
				{ "virtualItems", 107 },
				{ "gameCharacterUnits", 108 },
				{ "ngWordsArray", 109 },
				{ "gameCharacterUnitById", 110 },
				{ "gameCharacterUnitsCorrespondenceTableForGameCharacterId", 111 },
				{ "gameCharacterUnitsCorrespondenceTableForUnitType", 112 },
				{ "character3ds", 113 },
				{ "billingShopItems", 114 },
				{ "billingShopItemGroups", 115 },
				{ "billingShopItemExchangeCosts", 116 },
				{ "billingProducts", 117 },
				{ "colorfulPasses", 118 },
				{ "colorfulPassV2s", 119 },
				{ "liveMissionPasses", 120 },
				{ "loginBonuses", 121 },
				{ "beginnerLoginBonuses", 122 },
				{ "beginnerLoginBonusSummaries", 123 },
				{ "limitedLoginBonuses", 124 },
				{ "loginBonusLive2ds", 125 },
				{ "gachaTickets", 126 },
				{ "facilities", 127 },
				{ "boosts", 128 },
				{ "episodeCharacters", 129 },
				{ "episodeBackgroundMusics", 130 },
				{ "episodeMusicVideoCostumes", 131 },
				{ "events", 132 },
				{ "eventMusics", 133 },
				{ "cheerfulCarnivalSummaries", 134 },
				{ "cheerfulCarnivalTeams", 135 },
				{ "cheerfulCarnivalPartyNames", 136 },
				{ "cheerfulCarnivalCharacterPartyNames", 137 },
				{ "cheerfulCarnivalLiveTeamPointBonuses", 138 },
				{ "cheerfulCarnivalResultRewards", 139 },
				{ "eventDeckBonuses", 140 },
				{ "eventCorrespondenceTableForEventDeckBonuses", 141 },
				{ "eventShuffleUnitBonuses", 142 },
				{ "eventCorrespondenceTableForEventShuffleUnitBonuses", 143 },
				{ "eventRarityBonusRates", 144 },
				{ "eventRarityBonusRateCorrespondenceTableForBonusRates", 145 },
				{ "eventItems", 146 },
				{ "eventStories", 147 },
				{ "eventStoryEpisodes", 148 },
				{ "eventExchangeSummaries", 149 },
				{ "preliminaryTournaments", 150 },
				{ "materialExchangeSummaries", 151 },
				{ "homeExchangeButtons", 152 },
				{ "eventStoryUnits", 153 },
				{ "eventCards", 154 },
				{ "eventBreakTimes", 155 },
				{ "eventBreakTimeMysekaiStaminas", 156 },
				{ "boostPresents", 157 },
				{ "boostPresentCosts", 158 },
				{ "appeals", 159 },
				{ "gameCharacterUnit3dMotions", 160 },
				{ "streamingLiveBgms", 161 },
				{ "customProfileTextColors", 162 },
				{ "customProfileResourcesTable", 163 },
				{ "customProfileCharacterIconResources", 164 },
				{ "customProfileMaterialResources", 165 },
				{ "customProfileUserInterfaceIconResources", 166 },
				{ "customProfileMemberResourceExcludeCards", 167 },
				{ "customProfileTextFonts", 168 },
				{ "customProfileGachas", 169 },
				{ "customProfileGachaShops", 170 },
				{ "collectionShopTabs", 171 },
				{ "streamingLiveTickets", 172 },
				{ "bondsHonorWords", 173 },
				{ "honorBackgrounds", 174 },
				{ "honorWords", 175 },
				{ "friendInvitationCampaigns", 176 },
				{ "omikujis", 177 },
				{ "omikujiGroups", 178 },
				{ "omikujiCosts", 179 },
				{ "omikujiRates", 180 },
				{ "omikujiRewards", 181 },
				{ "bondsHonors", 182 },
				{ "specialSeasons", 183 },
				{ "specialSeasonAreas", 184 },
				{ "virtualBoothShops", 185 },
				{ "ingameNoteJudgeTechnicalScores", 186 },
				{ "clientConfigs", 187 },
				{ "rankMatchPenalties", 188 },
				{ "rankMatchPlacements", 189 },
				{ "rankMatchBonusPointConditiones", 190 },
				{ "rankMatchTiers", 191 },
				{ "rankMatchGrades", 192 },
				{ "rankMatchClasses", 193 },
				{ "rankMatchSeasons", 194 },
				{ "rankMatchTierBonusPoints", 195 },
				{ "virtualLivePamphlets", 196 },
				{ "rankMatchSeasonTierMusicPlayLevels", 197 },
				{ "musicAssetVariants", 198 },
				{ "musicCategories", 199 },
				{ "musicOriginals", 200 },
				{ "limitedTitleScreens", 201 },
				{ "characterMissionV2s", 202 },
				{ "characterMissionV2ExJsons", 203 },
				{ "characterMissionV2ParameterGroup", 204 },
				{ "characterMissionV2AreaItem", 205 },
				{ "paidVirtualLives", 206 },
				{ "streamingLiveArchives", 207 },
				{ "paidVirtualLiveShopItems", 208 },
				{ "streamingLiveCategory", 209 },
				{ "paidVirtualLiveShopItemGroups", 210 },
				{ "limitedTimeMusics", 211 },
				{ "worldBloomChapterRankingRewardRanges", 212 },
				{ "virtualItemRelations", 213 },
				{ "virtualLiveCheerMessageRelations", 214 },
				{ "worldBlooms", 215 },
				{ "another3dmvCutIns", 216 },
				{ "worldBloomSupportDeckBonuses", 217 },
				{ "cardExtras", 218 },
				{ "subGameCharacters", 219 },
				{ "musicSoundTracks", 220 },
				{ "musicSoundTrackCategories", 221 },
				{ "adRewards", 222 },
				{ "characterArchiveVoices", 223 },
				{ "characterArchiveVoiceTags", 224 },
				{ "billingShopTabParents", 225 },
				{ "billingShopTabChildren", 226 },
				{ "liveClearVoices", 227 },
				{ "materialAutoExchangeVocals", 228 },
				{ "areaSpiritWorldTrees", 229 },
				{ "areaDecorations", 230 },
				{ "storyMissions", 231 },
				{ "serialCodeCampaigns", 232 },
				{ "serialCodeItems", 233 },
				{ "virtualShopItemFirstPurchaseBonuses", 234 },
				{ "subGameCharacterPenlightColors", 235 },
				{ "characterArchiveMysekaiCharacterTalkGroups", 236 },
				{ "worldBloomSupportDeckUnitEventLimitedBonuses", 237 },
				{ "characterArchiveMysekaiCharacterTalkGroupTags", 238 },
				{ "birthdayParties", 239 },
				{ "birthdayPartyDeliveryRewards", 240 },
				{ "birthdayPartyDeliveryTotalRewards", 241 },
				{ "birthdayPartyDeliveryPointBonuses", 242 },
				{ "birthdayPartyMysekaiFixtures", 243 },
				{ "birthdayPartyScenarios", 244 },
				{ "playerFrames", 245 },
				{ "playerFrameGroups", 246 },
				{ "playerFrameParts", 247 },
				{ "worldBloomCostume2ds", 248 },
				{ "oneTimeBehaviors", 249 },
				{ "eventHonorBonuses", 250 },
				{ "eventSkillScoreUpLimits", 251 },
				{ "eventCardBonusLimits", 252 },
				{ "eventMysekaiFixtureGameCharacterPerformanceBonusLimits", 253 },
				{ "eventTotalPowerLimits", 254 },
				{ "virtualLiveGroups", 255 },
				{ "virtualLiveTransitionItems", 256 },
				{ "collaborationModes", 257 },
				{ "customMusicScoreTags", 258 },
				{ "customMusicScoreDifficultyPlayLevels", 259 },
				{ "customMusicScoreOfficialCreatorProfiles", 260 },
				{ "customMusicScoreOfficialCreators", 261 },
				{ "mysekaiSystemFixtures", 262 },
				{ "mysekaiSystemFixtureTypeIcons", 263 },
				{ "mysekaiFixtures", 264 },
				{ "mysekaiCustomFixtures", 265 },
				{ "mysekaiFixturePlants", 266 },
				{ "mysekaiFixtureTags", 267 },
				{ "mysekaiFixtureTagGroups", 268 },
				{ "mysekaiFixtureTabViews", 269 },
				{ "mysekaiFixtureMainGenres", 270 },
				{ "mysekaiFixtureSubGenres", 271 },
				{ "mysekaiFixturePlayerTimelines", 272 },
				{ "mysekaiSiteMysekaiPhenomenaSounds", 273 },
				{ "mysekaiCharacterTalkTweetAfterEditHousingLayouts", 274 },
				{ "mysekaiItemTabs", 275 },
				{ "mysekaiMaterialTabs", 276 },
				{ "mysekaiToolTabs", 277 },
				{ "mysekaiMaterials", 278 },
				{ "mysekaiSites", 279 },
				{ "mysekaiSiteLevels", 280 },
				{ "mysekaiSiteGroups", 281 },
				{ "mysekaiSiteLayouts", 282 },
				{ "mysekaiSiteBgms", 283 },
				{ "mysekaiPhenomenas", 284 },
				{ "mysekaiPhenomenaBackgroundColors", 285 },
				{ "mysekaiPhenomenaGroups", 286 },
				{ "mysekaiPhenomenaBgms", 287 },
				{ "mysekaiFixturePutSounds", 288 },
				{ "mysekaiRefreshTimePeriods", 289 },
				{ "mysekaiReleaseConditionIcons", 290 },
				{ "mysekaiRankReleases", 291 },
				{ "mysekaiFixturePutLimitLevels", 292 },
				{ "mysekaiSiteHarvestFixtures", 293 },
				{ "mysekaiSiteBulkHarvests", 294 },
				{ "mysekaiSiteBulkHarvestTargets", 295 },
				{ "mysekaiSiteBulkHarvestTargetGroups", 296 },
				{ "mysekaiShops", 297 },
				{ "mysekaiShopCosts", 298 },
				{ "mysekaiStaminas", 299 },
				{ "mysekaiStaminaRecovery", 300 },
				{ "mysekaiCharacterTalks", 301 },
				{ "mysekaiTutorialTalks", 302 },
				{ "mysekaiTutorialCutScenes", 303 },
				{ "mysekaiTutorialMysekaiCharacterTalkFixtureUniques", 304 },
				{ "mysekaiCutScenes", 305 },
				{ "mysekaiCharacterTalkTogetherCommunications", 306 },
				{ "mysekaiCharacterTalkMotions", 307 },
				{ "mysekaiCharacterTalkNoTalkMysekaiFixtureActions", 308 },
				{ "mysekaiCharacterTalkActionPoints", 309 },
				{ "mysekaiCharacterTalkTweets", 310 },
				{ "mysekaiCharacterTalkTweetGreetings", 311 },
				{ "mysekaiPhenomenaTimePeriodTypeIntValues", 312 },
				{ "mysekaiCharacterTalkTweetGreetingConditions", 313 },
				{ "mysekaiCharacterTalkTweetWithoutRelatedTalks", 314 },
				{ "mysekaiCharacterTalkTweetHousingRoomSiteEntries", 315 },
				{ "mysekaiCharacterTalkConditions", 316 },
				{ "mysekaiCharacterTalkConditionGroups", 317 },
				{ "mysekaiCharacterTalkFixtureCommonTweetGroups", 318 },
				{ "mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups", 319 },
				{ "mysekaiCharacterTalkFixtureCommons", 320 },
				{ "mysekaiCharacterTalkFixtureTimelines", 321 },
				{ "mysekaiCharacterTalkSomeCharacterTalks", 322 },
				{ "mysekaiCharacterTalkPreActions", 323 },
				{ "mysekaiCharacterTalkTerms", 324 },
				{ "mysekaiCharacterTalkFixtureTogetherCommunications", 325 },
				{ "mysekaiPhotoGameCharacterUnitCalls", 326 },
				{ "mysekaiBlueprints", 327 },
				{ "mysekaiBlueprintTerms", 328 },
				{ "mysekaiBlueprintMysekaiMaterialCosts", 329 },
				{ "mysekaiBlueprintTermMysekaiMaterialCosts", 330 },
				{ "penlightUnits", 331 },
				{ "mysekaiGameCharacterUnitGroups", 332 },
				{ "mysekaiTools", 333 },
				{ "mysekaiItems", 334 },
				{ "mysekaiGates", 335 },
				{ "mysekaiGateLevels", 336 },
				{ "mysekaiGateMaterialGroups", 337 },
				{ "mysekaiGateCharacterVisitCountRates", 338 },
				{ "mysekaiGateCharacterLotteries", 339 },
				{ "mysekaiGateSkins", 340 },
				{ "mysekaiGateCommonSkins", 341 },
				{ "mysekaiGateUnitSkins", 342 },
				{ "mysekaiGateRefreshSchedules", 343 },
				{ "mysekaiRanks", 344 },
				{ "mysekaiMusicRecords", 345 },
				{ "mysekaiMaterialGameCharacterRelations", 346 },
				{ "mysekaiBlueprintMysekaiCanvasRelations", 347 },
				{ "cardMysekaiCanvasBonuses", 348 },
				{ "mysekaiFixtureOnlyDisassembleMaterials", 349 },
				{ "mysekaiRecycleResources", 350 },
				{ "mysekaiSiteHousingPresetGroups", 351 },
				{ "mysekaiSiteHousingPreset", 352 },
				{ "mysekaiSiteHousingLayoutUnavailableZones", 353 },
				{ "mysekaiConvertItems", 354 },
				{ "mysekaiConvertItemTabs", 355 },
				{ "mysekaiConvertItemObtainMysekaiBlueprints", 356 },
				{ "mysekaiConvertItemObtainMysekaiMusicRecords", 357 },
				{ "mysekaiConvertItemObtainMysekaiBlueprintChoices", 358 },
				{ "mysekaiConvertFixtureLevelReleases", 359 },
				{ "mysekaiConvertFixtureSlot", 360 },
				{ "mysekaiMusicRecordCategories", 361 },
				{ "mysekaiMaterialPossessions", 362 },
				{ "mysekaiFixturePossessions", 363 },
				{ "mysekaiPhotoDecorations", 364 },
				{ "mysekaiPhotoEffects", 365 },
				{ "mysekaiNormalMissionSheets", 366 },
				{ "mysekaiNormalMissions", 367 },
				{ "mysekaiNormalMissionRewards", 368 },
				{ "mysekaiNormalMissionRewardMysekaiRankObtainedExps", 369 },
				{ "mysekaiColorfulPass", 370 },
				{ "mysekaiMissionPasses", 371 },
				{ "mysekaiLiveMissionRewardGameCharacters", 372 },
				{ "mysekaiLiveMissionRewardMysekaiFixtures", 373 },
				{ "mysekaiFixtureMysekaiFixtureLabelRelations", 374 },
				{ "mysekaiFixtureLabels", 375 },
				{ "mysekaiBlueprintShops", 376 },
				{ "mysekaiSiteFootsteps", 377 },
				{ "mysekaiFixtureFootsteps", 378 },
				{ "mysekaiTutorialUseResources", 379 },
				{ "mysekaiMissionMysekaiFixtureGroups", 380 },
				{ "mysekaiReleaseElements", 381 },
				{ "mysekaiTutorialMysekaiStaminaLimits", 382 },
				{ "mysekaiTutorialMysekaiSiteHarvestFixtureGroups", 383 },
				{ "mysekaiRankObtainedExps", 384 },
				{ "mysekaiFixtureGameCharacterGroupPerformanceBonuses", 385 },
				{ "mysekaiFixtureGameCharacterPerformanceBonusLimit", 386 },
				{ "mysekaiFixtureGameCharacterGroups", 387 },
				{ "mysekaiHousingExhibitions", 388 },
				{ "mysekaiCharacterTalkSoloActions", 389 },
				{ "mysekaiFixtureIdleTimelines", 390 },
				{ "mysekaiFixtureCharacter2ds", 391 },
				{ "mysekaiHousingCompetitions", 392 },
				{ "mysekaiHousingCompetitionLotteryHours", 393 },
				{ "mysekaiHousingCompetitionReviewRanks", 394 },
				{ "mysekaiFixtureDisassembleResources", 395 }
			};
			____stringByteKeys = new byte[396][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("outsideCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitProfiles"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("actionSets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bonds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skills"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardEpisodes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardRarities"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSupplies"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSupplyGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAlls"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCollaborations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficulties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playLevelScores"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItemLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingamePlayLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNotes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNoteJudges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCombos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameJudgeFrames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("practiceTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillPracticeTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("levels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitStoryEpisodeGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitStories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialStories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("configs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dModels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dModelNotAvailablePatterns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("defaultAccessoryCostume3dModels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("defaultAccessoryCostume3dModelsByIdAndUnitType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardCostume3ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCollectionResourceUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("topics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ruleSlides"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveStages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("multiLiveLobbies"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessonTableByRarity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessonRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSkillCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardExchangeResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("jewelBehavior"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("googleAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("stamps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRanks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRankTableByCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionTypeOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDanceMembers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("systemLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsRankUpLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("normalMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorMissionTypeOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissionSelectableRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionPeriods"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlights"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaPlaylists"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tip"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilExchangeSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerRankRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterProfiles"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveDecks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveStages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveStageExs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveHighScoreRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLivePlayDayRewardPeriods"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessageDisplayLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("wordings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarAccessories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarSkinColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCoordinates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ngWordsArray"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitById"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitsCorrespondenceTableForGameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitsCorrespondenceTableForUnitType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopItemGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopItemExchangeCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingProducts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorfulPasses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorfulPassV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionPasses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("loginBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerLoginBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerLoginBonusSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedLoginBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("loginBonusLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("facilities"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeBackgroundMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeMusicVideoCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("events"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalTeams"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalPartyNames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalCharacterPartyNames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalLiveTeamPointBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalResultRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventDeckBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventCorrespondenceTableForEventDeckBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventShuffleUnitBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventCorrespondenceTableForEventShuffleUnitBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventRarityBonusRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventRarityBonusRateCorrespondenceTableForBonusRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStoryEpisodes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventExchangeSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("preliminaryTournaments"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("homeExchangeButtons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStoryUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimeMysekaiStaminas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostPresents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostPresentCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("appeals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnit3dMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileTextColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileResourcesTable"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCharacterIconResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileMaterialResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileUserInterfaceIconResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileMemberResourceExcludeCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileTextFonts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("collectionShopTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorBackgrounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendInvitationCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujis"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasonAreas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualBoothShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNoteJudgeTechnicalScores"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("clientConfigs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchPenalties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchPlacements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchBonusPointConditiones"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTiers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchGrades"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchClasses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTierBonusPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePamphlets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasonTierMusicPlayLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAssetVariants"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicOriginals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedTitleScreens"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2ExJsons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2ParameterGroup"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2AreaItem"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveArchives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopItemGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedTimeMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomChapterRankingRewardRanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItemRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessageRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBlooms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("another3dmvCutIns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomSupportDeckBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardExtras"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("subGameCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicSoundTracks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicSoundTrackCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("adRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveVoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveVoiceTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopTabParents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopTabChildren"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveClearVoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialAutoExchangeVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaSpiritWorldTrees"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaDecorations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("storyMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShopItemFirstPurchaseBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("subGameCharacterPenlightColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveMysekaiCharacterTalkGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomSupportDeckUnitEventLimitedBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveMysekaiCharacterTalkGroupTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayParties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyDeliveryRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyDeliveryTotalRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyDeliveryPointBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyMysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyScenarios"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerFrames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerFrameGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerFrameParts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomCostume2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("oneTimeBehaviors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventHonorBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventSkillScoreUpLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventCardBonusLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMysekaiFixtureGameCharacterPerformanceBonusLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventTotalPowerLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTransitionItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("collaborationModes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreDifficultyPlayLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreOfficialCreatorProfiles"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreOfficialCreators"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSystemFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSystemFixtureTypeIcons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePlants"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTagGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTabViews"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureMainGenres"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureSubGenres"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePlayerTimelines"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteMysekaiPhenomenaSounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetAfterEditHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiItemTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiToolTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaBackgroundColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePutSounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRefreshTimePeriods"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiReleaseConditionIcons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRankReleases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePutLimitLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvests"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvestTargets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvestTargetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiShopCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminaRecovery"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialCutScenes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiCharacterTalkFixtureUniques"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCutScenes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTogetherCommunications"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkNoTalkMysekaiFixtureActions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkActionPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaTimePeriodTypeIntValues"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetingConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetWithoutRelatedTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetHousingRoomSiteEntries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkConditionGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureCommonTweetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureCommons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureTimelines"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkSomeCharacterTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkPreActions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTerms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureTogetherCommunications"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhotoGameCharacterUnitCalls"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTerms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintMysekaiMaterialCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTermMysekaiMaterialCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGameCharacterUnitGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTools"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateMaterialGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCharacterVisitCountRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCharacterLotteries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCommonSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateUnitSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateRefreshSchedules"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRanks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMusicRecords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialGameCharacterRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintMysekaiCanvasRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardMysekaiCanvasBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureOnlyDisassembleMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRecycleResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingPresetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingPreset"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingLayoutUnavailableZones"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiBlueprints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiMusicRecords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiBlueprintChoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertFixtureLevelReleases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertFixtureSlot"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMusicRecordCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialPossessions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePossessions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhotoDecorations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhotoEffects"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissionSheets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissionRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissionRewardMysekaiRankObtainedExps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiColorfulPass"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMissionPasses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiLiveMissionRewardGameCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiLiveMissionRewardMysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureMysekaiFixtureLabelRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureLabels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteFootsteps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureFootsteps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialUseResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMissionMysekaiFixtureGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiReleaseElements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiStaminaLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiSiteHarvestFixtureGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRankObtainedExps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureGameCharacterGroupPerformanceBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureGameCharacterPerformanceBonusLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureGameCharacterGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingExhibitions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkSoloActions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureIdleTimelines"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureCharacter2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionLotteryHours"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionReviewRanks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureDisassembleResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CachedMaserDataAll value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 396) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter>>().Serialize(ref bytes, num, value.gameCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter>>().Serialize(ref bytes, num, value.outsideCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile>>().Serialize(ref bytes, num, value.unitProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet>>().Serialize(ref bytes, num, value.actionSets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea>>().Serialize(ref bytes, num, value.areas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D>>().Serialize(ref bytes, num, value.character2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard>>().Serialize(ref bytes, num, value.cards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>>>().Serialize(ref bytes, num, value.bonds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward>>().Serialize(ref bytes, num, value.bondRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill>>().Serialize(ref bytes, num, value.skills, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode>>().Serialize(ref bytes, num, value.cardEpisodes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity>>().Serialize(ref bytes, num, value.cardRarities, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply>>().Serialize(ref bytes, num, value.cardSupplies, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup>>().Serialize(ref bytes, num, value.cardSupplyGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>>().Serialize(ref bytes, num, value.musicAlls, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration>>().Serialize(ref bytes, num, value.musicCollaborations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty>>().Serialize(ref bytes, num, value.musicDifficulties, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]>>().Serialize(ref bytes, num, value.musicTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>>().Serialize(ref bytes, num, value.releaseConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>>>().Serialize(ref bytes, num, value.playLevelScores, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>>().Serialize(ref bytes, num, value.shops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShopItem[]>>().Serialize(ref bytes, num, value.shopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem>>().Serialize(ref bytes, num, value.areaItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]>>().Serialize(ref bytes, num, value.areaItemLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial>>().Serialize(ref bytes, num, value.materials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels>>().Serialize(ref bytes, num, value.ingamePlayLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNotes>>().Serialize(ref bytes, num, value.ingameNotes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNoteJudges>>().Serialize(ref bytes, num, value.ingameNoteJudges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>>().Serialize(ref bytes, num, value.ingameComboScoreFactors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[29]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins>>().Serialize(ref bytes, num, value.ingameCutins, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[30]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>>>().Serialize(ref bytes, num, value.ingameJudgeFrames, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[31]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCustomProfileGachaTabParent>>().Serialize(ref bytes, num, value.customProfileGachaTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[32]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket>>().Serialize(ref bytes, num, value.practiceTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[33]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket>>().Serialize(ref bytes, num, value.skillPracticeTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[34]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>>>().Serialize(ref bytes, num, value.levels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[35]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup>>().Serialize(ref bytes, num, value.unitStoryEpisodeGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[36]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>>().Serialize(ref bytes, num, value.unitStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[37]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory>>().Serialize(ref bytes, num, value.specialStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[38]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig>>().Serialize(ref bytes, num, value.configs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[39]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D>>().Serialize(ref bytes, num, value.costume3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[40]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]>>().Serialize(ref bytes, num, value.costume3dModels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[41]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[]>().Serialize(ref bytes, num, value.costume3dModelNotAvailablePatterns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[42]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel>>().Serialize(ref bytes, num, value.defaultAccessoryCostume3dModels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[43]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel>>().Serialize(ref bytes, num, value.defaultAccessoryCostume3dModelsByIdAndUnitType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[44]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardCostume3D[]>().Serialize(ref bytes, num, value.cardCostume3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[45]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]>>().Serialize(ref bytes, num, value.costume2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[46]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit>>().Serialize(ref bytes, num, value.customProfileCollectionResourceUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[47]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic>>().Serialize(ref bytes, num, value.topics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[48]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide>>().Serialize(ref bytes, num, value.ruleSlides, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[49]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage>>().Serialize(ref bytes, num, value.liveStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[50]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMultiLiveLobby>>().Serialize(ref bytes, num, value.multiLiveLobbies, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[51]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLesson[]>().Serialize(ref bytes, num, value.masterLessons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[52]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>>>().Serialize(ref bytes, num, value.masterLessonTableByRarity, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[53]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>>>().Serialize(ref bytes, num, value.masterLessonRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[54]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost>>().Serialize(ref bytes, num, value.cardSkillCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[55]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExchangeResource[]>().Serialize(ref bytes, num, value.cardExchangeResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[56]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange>>().Serialize(ref bytes, num, value.materialExchanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[57]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior>>().Serialize(ref bytes, num, value.jewelBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[58]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostItem>>().Serialize(ref bytes, num, value.boostItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[59]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGoogleAchievement[]>().Serialize(ref bytes, num, value.googleAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[60]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp>>().Serialize(ref bytes, num, value.stamps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[61]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank>>().Serialize(ref bytes, num, value.characterRanks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[62]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>>>().Serialize(ref bytes, num, value.characterRankTableByCharacterId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[63]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[64]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal>>().Serialize(ref bytes, num, value.musicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[65]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement>>().Serialize(ref bytes, num, value.musicAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[66]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers>>().Serialize(ref bytes, num, value.musicDanceMembers, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[67]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>>>().Serialize(ref bytes, num, value.systemLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[68]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>>>().Serialize(ref bytes, num, value.bondLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[69]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>>>().Serialize(ref bytes, num, value.bondRankUpLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[70]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterNormalMission>>().Serialize(ref bytes, num, value.normalMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[71]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission>>().Serialize(ref bytes, num, value.beginnerMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[72]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMissionV2>>().Serialize(ref bytes, num, value.beginnerMissionV2s, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[73]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorMission>>().Serialize(ref bytes, num, value.honorMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[74]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[75]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMission>>().Serialize(ref bytes, num, value.liveMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[76]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMission>>().Serialize(ref bytes, num, value.eventMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[77]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMissionSelectableReward>>().Serialize(ref bytes, num, value.EventMissionSelectableRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[78]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPeriod>>().Serialize(ref bytes, num, value.liveMissionPeriods, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[79]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight>>().Serialize(ref bytes, num, value.penlights, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[80]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor>>().Serialize(ref bytes, num, value.penlightColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[81]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist>>().Serialize(ref bytes, num, value.areaPlaylists, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[82]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTip[]>().Serialize(ref bytes, num, value.tips, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[83]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilItem>>().Serialize(ref bytes, num, value.gachaCeilItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[84]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilExchangeSummary>>().Serialize(ref bytes, num, value.gachaCeilExchangeSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[85]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward>>().Serialize(ref bytes, num, value.playerRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[86]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile>>().Serialize(ref bytes, num, value.characterProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[87]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor>>().Serialize(ref bytes, num, value.honors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[88]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup>>().Serialize(ref bytes, num, value.honorGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[89]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive>>().Serialize(ref bytes, num, value.challengeLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[90]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>>>().Serialize(ref bytes, num, value.challengeLiveDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[91]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>>>().Serialize(ref bytes, num, value.challengeLiveStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[92]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>>>().Serialize(ref bytes, num, value.challengeLiveStageExs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[93]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>>>().Serialize(ref bytes, num, value.challengeLiveHighScoreRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[94]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter>>().Serialize(ref bytes, num, value.challengeLiveCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[95]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod>>().Serialize(ref bytes, num, value.challengeLivePlayDayRewardPeriods, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[96]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage>>().Serialize(ref bytes, num, value.virtualLiveCheerMessages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[97]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>>().Serialize(ref bytes, num, value.virtualLiveCheerMessageDisplayLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[98]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPanelMissionCampaign>>().Serialize(ref bytes, num, value.panelMissionCampaigns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[99]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterWording>>().Serialize(ref bytes, num, value.wordings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[100]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory>>().Serialize(ref bytes, num, value.avatarAccessories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[101]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume>>().Serialize(ref bytes, num, value.avatarCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[102]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion>>().Serialize(ref bytes, num, value.avatarMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[103]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor>>().Serialize(ref bytes, num, value.avatarSkinColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[104]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate>>().Serialize(ref bytes, num, value.avatarCoordinates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[105]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop>>().Serialize(ref bytes, num, value.virtualShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[106]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShopItem>>().Serialize(ref bytes, num, value.virtualShopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[107]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem>>().Serialize(ref bytes, num, value.virtualItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[108]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>>>().Serialize(ref bytes, num, value.gameCharacterUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[109]);
			num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.ngWordsArray, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[110]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit>>().Serialize(ref bytes, num, value.gameCharacterUnitById, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[111]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, int>>().Serialize(ref bytes, num, value.gameCharacterUnitsCorrespondenceTableForGameCharacterId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[112]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, string>>().Serialize(ref bytes, num, value.gameCharacterUnitsCorrespondenceTableForUnitType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[113]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D>>().Serialize(ref bytes, num, value.character3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[114]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItem>>().Serialize(ref bytes, num, value.billingShopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[115]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemGroup>>().Serialize(ref bytes, num, value.billingShopItemGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[116]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemExchangeCost>>().Serialize(ref bytes, num, value.billingShopItemExchangeCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[117]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct>>().Serialize(ref bytes, num, value.billingProducts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[118]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPass>>().Serialize(ref bytes, num, value.colorfulPasses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[119]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPassV2>>().Serialize(ref bytes, num, value.colorfulPassV2s, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[120]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPath>>().Serialize(ref bytes, num, value.liveMissionPasses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[121]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonus>>().Serialize(ref bytes, num, value.loginBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[122]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonus>>().Serialize(ref bytes, num, value.beginnerLoginBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[123]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonusSummary>>().Serialize(ref bytes, num, value.beginnerLoginBonusSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[124]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLimitedLoginBonus>>().Serialize(ref bytes, num, value.limitedLoginBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[125]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonusLive2D>>().Serialize(ref bytes, num, value.loginBonusLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[126]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTicket>>().Serialize(ref bytes, num, value.gachaTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[127]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility>>().Serialize(ref bytes, num, value.facilities, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[128]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoost>>().Serialize(ref bytes, num, value.boosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[129]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>>>().Serialize(ref bytes, num, value.episodeCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[130]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic>>().Serialize(ref bytes, num, value.episodeBackgroundMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[131]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume>>().Serialize(ref bytes, num, value.episodeMusicVideoCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[132]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent>>().Serialize(ref bytes, num, value.events, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[133]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>>>().Serialize(ref bytes, num, value.eventMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[134]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[135]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[136]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[137]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[138]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[139]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[140]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus>>().Serialize(ref bytes, num, value.eventDeckBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[141]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>>>().Serialize(ref bytes, num, value.eventCorrespondenceTableForEventDeckBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[142]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus>>().Serialize(ref bytes, num, value.eventShuffleUnitBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[143]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>>>().Serialize(ref bytes, num, value.eventCorrespondenceTableForEventShuffleUnitBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[144]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate>>().Serialize(ref bytes, num, value.eventRarityBonusRates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[145]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>>>().Serialize(ref bytes, num, value.eventRarityBonusRateCorrespondenceTableForBonusRates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[146]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem>>().Serialize(ref bytes, num, value.eventItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[147]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory>>().Serialize(ref bytes, num, value.eventStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[148]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[149]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary>>().Serialize(ref bytes, num, value.eventExchangeSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[150]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPreliminaryTournament[]>().Serialize(ref bytes, num, value.preliminaryTournaments, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[151]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>>().Serialize(ref bytes, num, value.materialExchangeSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[152]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHomeExchangeButton[]>().Serialize(ref bytes, num, value.homeExchangeButtons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[153]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStoryUnit[]>().Serialize(ref bytes, num, value.eventStoryUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[154]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>>>().Serialize(ref bytes, num, value.eventCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[155]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime>>().Serialize(ref bytes, num, value.eventBreakTimes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[156]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>>>().Serialize(ref bytes, num, value.eventBreakTimeMysekaiStaminas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[157]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresent>>().Serialize(ref bytes, num, value.boostPresents, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[158]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresentCost>>().Serialize(ref bytes, num, value.boostPresentCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[159]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal>>().Serialize(ref bytes, num, value.appeals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[160]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion>>().Serialize(ref bytes, num, value.gameCharacterUnit3dMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[161]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>>>().Serialize(ref bytes, num, value.streamingLiveBGMs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[162]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterTextColor>>().Serialize(ref bytes, num, value.customProfileTextColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[163]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>>>().Serialize(ref bytes, num, value.customProfileResourcesTable, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[164]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource>>().Serialize(ref bytes, num, value.customProfileCharacterIconResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[165]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileMaterialResource>>().Serialize(ref bytes, num, value.customProfileMaterialResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[166]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource>>().Serialize(ref bytes, num, value.customProfileUserInterfaceIconResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[167]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard>>().Serialize(ref bytes, num, value.customProfileMemberResourceExcludeCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[168]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont>>().Serialize(ref bytes, num, value.customProfileTextFonts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[169]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha>>().Serialize(ref bytes, num, value.customProfileGachas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[170]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileGachaShop>>().Serialize(ref bytes, num, value.customProfileGachaShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[171]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCollectionShopTab[]>().Serialize(ref bytes, num, value.collectionShopTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[172]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>>().Serialize(ref bytes, num, value.streamingLiveTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[173]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord>>().Serialize(ref bytes, num, value.bondsHonorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[174]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground>>().Serialize(ref bytes, num, value.honorBackgrounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[175]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord>>().Serialize(ref bytes, num, value.honorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[176]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFriendInvitationCampaign>>().Serialize(ref bytes, num, value.friendInvitationCampaigns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[177]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[178]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[179]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[180]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[181]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[182]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor>>().Serialize(ref bytes, num, value.bondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[183]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeason[]>().Serialize(ref bytes, num, value.specialSeasons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[184]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>>>().Serialize(ref bytes, num, value.specialSeasonAreas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[185]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>>>().Serialize(ref bytes, num, value.virtualBoothShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[186]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameNoteJudgeTechnicalScore>>().Serialize(ref bytes, num, value.ingameNoteJudgeTechnicalScores, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[187]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterClientConfig[]>().Serialize(ref bytes, num, value.clientConfigs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[188]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty>>().Serialize(ref bytes, num, value.rankMatchPenalty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[189]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement>>().Serialize(ref bytes, num, value.rankMatchPlacement, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[190]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition>>().Serialize(ref bytes, num, value.rankMatchBonusPointCondition, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[191]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier>>().Serialize(ref bytes, num, value.rankMatchTier, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[192]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade>>().Serialize(ref bytes, num, value.rankMatchGrade, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[193]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass>>().Serialize(ref bytes, num, value.rankMatchClass, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[194]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>>().Serialize(ref bytes, num, value.rankMatchSeason, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[195]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint>>().Serialize(ref bytes, num, value.rankMatchTierBonusPoints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[196]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet>>().Serialize(ref bytes, num, value.virtualLivePamphlets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[197]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>>().Serialize(ref bytes, num, value.rankMatchSeasonTierMusicPlayLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[198]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAssetVariant[]>().Serialize(ref bytes, num, value.musicAssetVariants, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[199]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicCategory[]>().Serialize(ref bytes, num, value.musicCategories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[200]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicOriginal[]>().Serialize(ref bytes, num, value.musicOriginals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[201]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLimitedTitleScreen[]>().Serialize(ref bytes, num, value.limitedTitleScreens, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[202]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2>>().Serialize(ref bytes, num, value.characterMissionV2Map, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[203]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2Ex>>().Serialize(ref bytes, num, value.characterMissionV2ExMap, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[204]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup>>>().Serialize(ref bytes, num, value.characterMissionV2ParameterGroupMap, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[205]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2AreaItem>>().Serialize(ref bytes, num, value.characterMissionV2AreaItemMap, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[206]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive>>().Serialize(ref bytes, num, value.paidVirtualLiveMap, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[207]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveArchive[]>().Serialize(ref bytes, num, value.streamingLiveArchives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[208]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLiveShopItem[]>().Serialize(ref bytes, num, value.paidVirtualLiveShopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[209]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveCategory[]>().Serialize(ref bytes, num, value.streamingLiveCategory, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[210]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLiveShopItemGroup[]>().Serialize(ref bytes, num, value.paidVirtualLiveShopItemGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[211]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLimitedTimeMusic[]>().Serialize(ref bytes, num, value.limitedTimeMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[212]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[]>().Serialize(ref bytes, num, value.worldBloomChapterRankingRewardRanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[213]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItemRelation[]>().Serialize(ref bytes, num, value.virtualItemRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[214]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageRelation[]>().Serialize(ref bytes, num, value.virtualLiveCheerMessageRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[215]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloom[]>().Serialize(ref bytes, num, value.worldBlooms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[216]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAnother3dmvCutIn[]>().Serialize(ref bytes, num, value.another3dmvCutIns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[217]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[218]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExtra[]>().Serialize(ref bytes, num, value.cardExtras, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[219]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSubGameCharacter[]>().Serialize(ref bytes, num, value.subGameCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[220]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrack[]>().Serialize(ref bytes, num, value.musicSoundTracks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[221]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrackCategory[]>().Serialize(ref bytes, num, value.musicSoundTrackCategories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[222]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAdReward[]>().Serialize(ref bytes, num, value.adRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[223]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice>>().Serialize(ref bytes, num, value.characterArchiveVoices, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[224]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag>>().Serialize(ref bytes, num, value.characterArchiveVoiceTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[225]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopTabParents[]>().Serialize(ref bytes, num, value.billingShopTabParents, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[226]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopTabChildren[]>().Serialize(ref bytes, num, value.billingShopTabChildren, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[227]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice>>().Serialize(ref bytes, num, value.liveClearVoices, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[228]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterialAutoExchangeMusicVocals[]>().Serialize(ref bytes, num, value.materialAutoExchangeMusicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[229]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaSpiritWorldTree[]>().Serialize(ref bytes, num, value.areaSpiritWorldTrees, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[230]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterAreaDecoration[]>().Serialize(ref bytes, num, value.areaDecorations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[231]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStoryMission[]>().Serialize(ref bytes, num, value.storyMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[232]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeCampaign[]>().Serialize(ref bytes, num, value.serialCodeCampaigns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[233]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeItem[]>().Serialize(ref bytes, num, value.serialCodeItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[234]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualShopItemFirstPurchaseBonus[]>().Serialize(ref bytes, num, value.virtualShopItemFirstPurchaseBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[235]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[]>().Serialize(ref bytes, num, value.subGameCharacterPenlightColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[236]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[]>().Serialize(ref bytes, num, value.characterArchiveMysekaiCharacterTalkGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[237]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckUnitEventLimitedBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[238]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag[]>().Serialize(ref bytes, num, value.characterArchiveMysekaiCharacterTalkGroupTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[239]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayParty[]>().Serialize(ref bytes, num, value.birthdayParties, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[240]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[]>().Serialize(ref bytes, num, value.birthdayPartyDeliveryRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[241]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[]>().Serialize(ref bytes, num, value.birthdayPartyDeliveryTotalRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[242]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[]>().Serialize(ref bytes, num, value.birthdayPartyDeliveryPointBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[243]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[]>().Serialize(ref bytes, num, value.birthdayPartyMysekaiFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[244]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyScenario[]>().Serialize(ref bytes, num, value.birthdayPartyScenarios, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[245]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrame[]>().Serialize(ref bytes, num, value.playerFrames, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[246]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrameGroup[]>().Serialize(ref bytes, num, value.playerFrameGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[247]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFramePart[]>().Serialize(ref bytes, num, value.playerFrameParts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[248]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomCostume2d[]>().Serialize(ref bytes, num, value.worldBloomCostume2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[249]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOneTimeBehavior[]>().Serialize(ref bytes, num, value.oneTimeBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[250]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventHonorBonus[]>().Serialize(ref bytes, num, value.eventHonorBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[251]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventSkillScoreUpLimit[]>().Serialize(ref bytes, num, value.eventSkillScoreUpLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[252]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventCardBonusLimit[]>().Serialize(ref bytes, num, value.eventCardBonusLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[253]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit[]>().Serialize(ref bytes, num, value.eventMysekaiFixtureGameCharacterPerformanceBonusLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[254]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit>>().Serialize(ref bytes, num, value.eventTotalPowerLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[255]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup>>().Serialize(ref bytes, num, value.virtualLiveGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[256]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>>().Serialize(ref bytes, num, value.virtualLiveTransitionItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[257]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode>>().Serialize(ref bytes, num, value.collaborationModes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[258]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreTag>>().Serialize(ref bytes, num, value.customMusicScoreTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[259]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel>>().Serialize(ref bytes, num, value.customMusicScoreDifficultyPlayLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[260]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile>>().Serialize(ref bytes, num, value.customMusicScoreOfficialCreatorProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[261]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator>>().Serialize(ref bytes, num, value.customMusicScoreOfficialCreators, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[262]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixture>>().Serialize(ref bytes, num, value.mysekaiSystemFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[263]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon>>().Serialize(ref bytes, num, value.mysekaiSystemFixtureTypeIcons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[264]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixture>>().Serialize(ref bytes, num, value.mysekaiFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[265]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCustomFixture>>().Serialize(ref bytes, num, value.mysekaiCustomFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[266]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlant>>().Serialize(ref bytes, num, value.mysekaiFixturePlants, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[267]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTag>>().Serialize(ref bytes, num, value.mysekaiFixtureTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[268]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTagGroup>>().Serialize(ref bytes, num, value.mysekaiFixtureTagGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[269]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTabView>>().Serialize(ref bytes, num, value.mysekaiFixtureTabViews, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[270]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureMainGenre>>().Serialize(ref bytes, num, value.mysekaiFixtureMainGenres, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[271]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureSubGenre>>().Serialize(ref bytes, num, value.mysekaiFixtureSubGenres, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[272]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline>>().Serialize(ref bytes, num, value.mysekaiFixturePlayerTimelines, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[273]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound[]>().Serialize(ref bytes, num, value.mysekaiSiteMysekaiPhenomenaSounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[274]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetAfterEditHousingLayouts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[275]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItemTab>>().Serialize(ref bytes, num, value.mysekaiItemTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[276]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialTab>>().Serialize(ref bytes, num, value.mysekaiMaterialTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[277]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiToolTab>>().Serialize(ref bytes, num, value.mysekaiToolTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[278]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterial>>().Serialize(ref bytes, num, value.mysekaiMaterials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[279]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSite>>().Serialize(ref bytes, num, value.mysekaiSites, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[280]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteLevel[]>().Serialize(ref bytes, num, value.mysekaiSiteLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[281]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteGroup[]>().Serialize(ref bytes, num, value.mysekaiSiteGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[282]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteLayout[]>().Serialize(ref bytes, num, value.mysekaiSiteLayouts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[283]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBgm[]>().Serialize(ref bytes, num, value.mysekaiSiteBgms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[284]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomena>>().Serialize(ref bytes, num, value.mysekaiPhenomenas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[285]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor>>().Serialize(ref bytes, num, value.mysekaiPhenomenaBackgroundColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[286]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>>>().Serialize(ref bytes, num, value.mysekaiPhenomenaGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[287]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBgm>>().Serialize(ref bytes, num, value.mysekaiPhenomenaBgms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[288]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePutSound>>().Serialize(ref bytes, num, value.mysekaiFixturePutSounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[289]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[]>().Serialize(ref bytes, num, value.mysekaiRefreshTimePeriods, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[290]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon[]>().Serialize(ref bytes, num, value.mysekaiReleaseConditionIcons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[291]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRankRelease[]>().Serialize(ref bytes, num, value.mysekaiRankReleases, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[292]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[]>().Serialize(ref bytes, num, value.mysekaiFixturePutLimitLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[293]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[]>().Serialize(ref bytes, num, value.mysekaiSiteHarvestFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[294]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[]>().Serialize(ref bytes, num, value.mysekaiSiteBulkHarvests, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[295]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[]>().Serialize(ref bytes, num, value.mysekaiSiteBulkHarvestTargets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[296]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[]>().Serialize(ref bytes, num, value.mysekaiSiteBulkHarvestTargetGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[297]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiShop>>().Serialize(ref bytes, num, value.mysekaiShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[298]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>>>().Serialize(ref bytes, num, value.mysekaiShopCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[299]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiStamina[]>().Serialize(ref bytes, num, value.mysekaiStaminas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[300]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiStaminaRecovery>().Serialize(ref bytes, num, value.mysekaiStaminaRecovery, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[301]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk>>().Serialize(ref bytes, num, value.mysekaiCharacterTalks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[302]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialTalk>>().Serialize(ref bytes, num, value.mysekaiTutorialTalks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[303]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialCutScene>>().Serialize(ref bytes, num, value.mysekaiTutorialCutScenes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[304]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique>>().Serialize(ref bytes, num, value.mysekaiTutorialMysekaiCharacterTalkFixtureUniques, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[305]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCutScene>>().Serialize(ref bytes, num, value.mysekaiCutScenes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[306]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTogetherCommunications, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[307]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[308]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkNoTalkMysekaiFixtureActions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[309]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkActionPoints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[310]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[311]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetGreetings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[312]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue>>().Serialize(ref bytes, num, value.mysekaiPhenomenaTimePeriodTypeIntValues, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[313]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetGreetingConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[314]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetWithoutRelatedTalks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[315]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetHousingRoomSiteEntries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[316]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[317]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkConditionGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[318]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkFixtureCommonTweetGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[319]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[320]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkFixtureCommons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[321]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkFixtureTimeline, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[322]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkSomeCharacterTalks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[323]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkPreActions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[324]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm>>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTerms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[325]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication>>().Serialize(ref bytes, num, value.mysekaiFixtureTogetherCommunications, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[326]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall>>().Serialize(ref bytes, num, value.mysekaiPhotoGameCharacterUnitCalls, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[327]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprint>>().Serialize(ref bytes, num, value.mysekaiBlueprints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[328]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm>>().Serialize(ref bytes, num, value.mysekaiBlueprintTerms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[329]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>>>().Serialize(ref bytes, num, value.mysekaiBlueprintMysekaiMaterialCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[330]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>>>().Serialize(ref bytes, num, value.mysekaiBlueprintTermMysekaiMaterialCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[331]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit>>().Serialize(ref bytes, num, value.penlightUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[332]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup>>().Serialize(ref bytes, num, value.mysekaiGameCharacterUnitGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[333]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTool>>().Serialize(ref bytes, num, value.mysekaiTools, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[334]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItem>>().Serialize(ref bytes, num, value.mysekaiItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[335]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGate>>().Serialize(ref bytes, num, value.mysekaiGates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[336]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateLevel>>().Serialize(ref bytes, num, value.mysekaiGateLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[337]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateMaterialGroup>>().Serialize(ref bytes, num, value.mysekaiGateMaterialGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[338]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate>>().Serialize(ref bytes, num, value.mysekaiGateCharacterVisitCountRates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[339]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterLottery>>().Serialize(ref bytes, num, value.mysekaiGateCharacterLotteries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[340]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateSkin>>().Serialize(ref bytes, num, value.mysekaiGateSkins, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[341]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCommonSkin>>().Serialize(ref bytes, num, value.mysekaiGateCommonSkins, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[342]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateUnitSkin>>().Serialize(ref bytes, num, value.mysekaiGateUnitSkins, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[343]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[]>().Serialize(ref bytes, num, value.mysekaiGateRefreshSchedules, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[344]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRank>>().Serialize(ref bytes, num, value.mysekaiRanks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[345]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMusicRecord>>().Serialize(ref bytes, num, value.mysekaiMusicRecords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[346]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation>>().Serialize(ref bytes, num, value.mysekaiMaterialGameCharacterRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[347]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation>>().Serialize(ref bytes, num, value.mysekaiBlueprintMysekaiCanvasRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[348]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardMysekaiCanvasBonus>>().Serialize(ref bytes, num, value.cardMysekaiCanvasBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[349]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial>>().Serialize(ref bytes, num, value.mysekaiFixtureOnlyDisassembleMaterials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[350]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRecycleResource>>().Serialize(ref bytes, num, value.mysekaiRecycleResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[351]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup>>().Serialize(ref bytes, num, value.mysekaiSiteHousingPresetGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[352]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHousingPreset>().Serialize(ref bytes, num, value.mysekaiSiteHousingPreset, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[353]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[]>().Serialize(ref bytes, num, value.mysekaiSiteHousingLayoutUnavailableZones, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[354]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItem[]>().Serialize(ref bytes, num, value.mysekaiConvertItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[355]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemTab[]>().Serialize(ref bytes, num, value.mysekaiConvertItemTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[356]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[]>().Serialize(ref bytes, num, value.mysekaiConvertItemObtainMysekaiBlueprints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[357]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[]>().Serialize(ref bytes, num, value.mysekaiConvertItemObtainMysekaiMusicRecords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[358]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[]>().Serialize(ref bytes, num, value.mysekaiConvertItemObtainMysekaiBlueprintChoices, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[359]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[]>().Serialize(ref bytes, num, value.mysekaiConvertFixtureLevelReleases, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[360]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot>().Serialize(ref bytes, num, value.mysekaiConvertFixtureSlot, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[361]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[]>().Serialize(ref bytes, num, value.mysekaiMusicRecordCategories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[362]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMaterialPossession[]>().Serialize(ref bytes, num, value.mysekaiMaterialPossessions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[363]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePossession[]>().Serialize(ref bytes, num, value.mysekaiFixturePossessions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[364]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoDecoration>>().Serialize(ref bytes, num, value.mysekaiPhotoDecorations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[365]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoEffect>>().Serialize(ref bytes, num, value.mysekaiPhotoEffects, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[366]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionSheet>>().Serialize(ref bytes, num, value.mysekaiNormalMissionSheets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[367]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>>>().Serialize(ref bytes, num, value.mysekaiNormalMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[368]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>>>().Serialize(ref bytes, num, value.mysekaiNormalMissionRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[369]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp>>().Serialize(ref bytes, num, value.mysekaiNormalMissionRewardMysekaiRankObtainedExps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[370]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiColorfulPass>().Serialize(ref bytes, num, value.mysekaiColorfulpass, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[371]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMissionPass[]>().Serialize(ref bytes, num, value.mysekaiMissionPasses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[372]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[]>().Serialize(ref bytes, num, value.mysekaiLiveMissionRewardGameCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[373]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[]>().Serialize(ref bytes, num, value.mysekaiLiveMissionRewardMysekaiFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[374]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation[]>().Serialize(ref bytes, num, value.mysekaiFixtureMysekaiFixtureLabelRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[375]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureLabel[]>().Serialize(ref bytes, num, value.mysekaiFixtureLabels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[376]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintShop[]>().Serialize(ref bytes, num, value.mysekaiBlueprintShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[377]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteFootstep[]>().Serialize(ref bytes, num, value.mysekaiSiteFootsteps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[378]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureFootstep[]>().Serialize(ref bytes, num, value.mysekaiFixtureFootsteps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[379]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialUseResource[]>().Serialize(ref bytes, num, value.mysekaiTutorialUseResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[380]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>>>().Serialize(ref bytes, num, value.mysekaiMissionMysekaiFixtureGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[381]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiReleaseElement[]>().Serialize(ref bytes, num, value.mysekaiReleaseElements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[382]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit>>().Serialize(ref bytes, num, value.mysekaiTutorialMysekaiStaminaLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[383]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>>>().Serialize(ref bytes, num, value.mysekaiTutorialMysekaiSiteHarvestFixtureGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[384]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRankObtainedExp>>().Serialize(ref bytes, num, value.mysekaiRankObtainedExps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[385]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[]>().Serialize(ref bytes, num, value.mysekaiFixtureGameCharacterGroupPerformanceBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[386]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit>().Serialize(ref bytes, num, value.mysekaiFixtureGameCharacterPerformanceBonusLimit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[387]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[]>().Serialize(ref bytes, num, value.mysekaiFixtureGameCharacterGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[388]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingExhibition[]>().Serialize(ref bytes, num, value.mysekaiHousingExhibitions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[389]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkSoloActions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[390]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[]>().Serialize(ref bytes, num, value.mysekaiFixtureIdleTimelines, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[391]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d[]>().Serialize(ref bytes, num, value.mysekaiFixtureCharacter2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[392]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetition[]>().Serialize(ref bytes, num, value.mysekaiHousingCompetitions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[393]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour[]>().Serialize(ref bytes, num, value.mysekaiHousingCompetitionLotteryHours, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[394]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank[]>().Serialize(ref bytes, num, value.mysekaiHousingCompetitionReviewRanks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[395]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[]>().Serialize(ref bytes, num, value.mysekaiFixtureDisassembleResources, formatterResolver);
		}

		public global::Sekai.CachedMaserDataAll Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CachedMaserDataAll cachedMaserDataAll;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				cachedMaserDataAll = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> gameCharacters;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter> outsideCharacters;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile> unitProfiles;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet> actionSets;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea> areas;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D> character2ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard> cards;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>> bonds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward> bondRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill> skills;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode> cardEpisodes;
				global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity> cardRarities;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply> cardSupplies;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup> cardSupplyGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> musicAlls;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration> musicCollaborations;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty> musicDifficulties;
				global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]> musicTags;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition> releaseConditions;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>> playLevelScores;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> shops;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShopItem[]> shopItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem> areaItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]> areaItemLevels;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial> materials;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels> ingamePlayLevels;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNotes> ingameNotes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNoteJudges> ingameNoteJudges;
				global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> ingameComboScoreFactors;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins> ingameCutins;
				global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>> ingameJudgeFrames;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCustomProfileGachaTabParent> customProfileGachaTabs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket> practiceTickets;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket> skillPracticeTickets;
				global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>> levels;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup> unitStoryEpisodeGroups;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory> unitStories;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory> specialStories;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> costume3ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]> costume3dModels;
				global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] costume3dModelNotAvailablePatterns;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel> defaultAccessoryCostume3dModels;
				global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel> defaultAccessoryCostume3dModelsByIdAndUnitType;
				global::Sekai.MasterCardCostume3D[] cardCostume3ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]> costume2ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit> customProfileCollectionResourceUnits;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic> topics;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide> ruleSlides;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage> liveStages;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMultiLiveLobby> multiLiveLobbies;
				global::Sekai.MasterMasterLesson[] masterLessons;
				global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>> masterLessonTableByRarity;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>> masterLessonRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost> cardSkillCosts;
				global::Sekai.MasterCardExchangeResource[] cardExchangeResources;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange> materialExchanges;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior> jewelBehaviors;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostItem> boostItems;
				global::Sekai.ApiData.MasterGoogleAchievement[] googleAchievements;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp> stamps;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank> characterRanks;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>> characterRankTableByCharacterId;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal> musicVocals;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement> musicAchievements;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers> musicDanceMembers;
				global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>> systemLive2ds;
				global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>> bondLive2ds;
				global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>> bondRankUpLive2ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterNormalMission> normalMissions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission> beginnerMissions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMissionV2> beginnerMissionV2s;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorMission> honorMissions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMission> liveMissions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMission> eventMissions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMissionSelectableReward> eventMissionSelectableRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPeriod> liveMissionPeriods;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight> penlights;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor> penlightColors;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist> areaPlaylists;
				global::Sekai.MasterTip[] tips;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilItem> gachaCeilItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilExchangeSummary> gachaCeilExchangeSummaries;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward> playerRankRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile> characterProfiles;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> honors;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup> honorGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive> challengeLives;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>> challengeLiveDecks;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>> challengeLiveStages;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>> challengeLiveStageExs;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>> challengeLiveHighScoreRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter> challengeLiveCharacters;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod> challengeLivePlayDayRewardPeriods;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage> virtualLiveCheerMessages;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit> virtualLiveCheerMessageDisplayLimits;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPanelMissionCampaign> panelMissionCampaigns;
				global::System.Collections.Generic.List<global::Sekai.MasterWording> wordings;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory> avatarAccessories;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume> avatarCostumes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion> avatarMotions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor> avatarSkinColors;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate> avatarCoordinates;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop> virtualShops;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShopItem> virtualShopItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem> virtualItems;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>> gameCharacterUnits;
				string[] ngWordsArray;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit> gameCharacterUnitById;
				global::System.Collections.Generic.Dictionary<int, int> gameCharacterUnitsCorrespondenceTableForGameCharacterId;
				global::System.Collections.Generic.Dictionary<int, string> gameCharacterUnitsCorrespondenceTableForUnitType;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D> character3ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItem> billingShopItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemGroup> billingShopItemGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemExchangeCost> billingShopItemExchangeCosts;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct> billingProducts;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPass> colorfulPasses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPassV2> colorfulPassV2s;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPath> liveMissionPasses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonus> loginBonuses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonus> beginnerLoginBonuses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonusSummary> beginnerLoginBonusSummaries;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLimitedLoginBonus> limitedLoginBonuses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonusLive2D> loginBonusLive2ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTicket> gachaTickets;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility> facilities;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoost> boosts;
				global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>> episodeCharacters;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic> episodeBackgroundMusics;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume> episodeMusicVideoCostumes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent> events;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>> eventMusics;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus> eventDeckBonuses;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>> eventCorrespondenceTableForEventDeckBonuses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus> eventShuffleUnitBonuses;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>> eventCorrespondenceTableForEventShuffleUnitBonuses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate> eventRarityBonusRates;
				global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>> eventRarityBonusRateCorrespondenceTableForBonusRates;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem> eventItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory> eventStories;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> eventExchangeSummaries;
				global::Sekai.MasterPreliminaryTournament[] preliminaryTournaments;
				global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> materialExchangeSummaries;
				global::Sekai.ApiData.MasterHomeExchangeButton[] homeExchangeButtons;
				global::Sekai.MasterEventStoryUnit[] eventStoryUnits;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>> eventCards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime> eventBreakTimes;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>> eventBreakTimeMysekaiStaminas;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresent> boostPresents;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresentCost> boostPresentCosts;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal> appeals;
				global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion> gameCharacterUnit3dMotions;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>> streamingLiveBGMs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterTextColor> customProfileTextColors;
				global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>> customProfileResourcesTable;
				global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource> customProfileCharacterIconResources;
				global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileMaterialResource> customProfileMaterialResources;
				global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource> customProfileUserInterfaceIconResources;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard> customProfileMemberResourceExcludeCards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont> customProfileTextFonts;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha> customProfileGachas;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileGachaShop> customProfileGachaShops;
				global::Sekai.ApiData.MasterCollectionShopTab[] collectionShopTabs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket> streamingLiveTickets;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord> bondsHonorWords;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground> honorBackgrounds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord> honorWords;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFriendInvitationCampaign> friendInvitationCampaigns;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor> bondsHonors;
				global::Sekai.MasterSpecialSeason[] specialSeasons;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>> specialSeasonAreas;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>> virtualBoothShops;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameNoteJudgeTechnicalScore> ingameNoteJudgeTechnicalScores;
				global::Sekai.MasterClientConfig[] clientConfigs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty> rankMatchPenalty;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement> rankMatchPlacement;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition> rankMatchBonusPointCondition;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier> rankMatchTier;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade> rankMatchGrade;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass> rankMatchClass;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason> rankMatchSeason;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint> rankMatchTierBonusPoints;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet> virtualLivePamphlets;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels> rankMatchSeasonTierMusicPlayLevels;
				global::Sekai.MasterMusicAssetVariant[] musicAssetVariants;
				global::Sekai.ApiData.MasterMusicCategory[] musicCategories;
				global::Sekai.MasterMusicOriginal[] musicOriginals;
				global::Sekai.MasterLimitedTitleScreen[] limitedTitleScreens;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2> characterMissionV2Map;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2Ex> characterMissionV2ExMap;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup>> characterMissionV2ParameterGroupMap;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2AreaItem> characterMissionV2AreaItemMap;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive> paidVirtualLiveMap;
				global::Sekai.MasterStreamingLiveArchive[] streamingLiveArchives;
				global::Sekai.MasterPaidVirtualLiveShopItem[] paidVirtualLiveShopItems;
				global::Sekai.MasterStreamingLiveCategory[] streamingLiveCategory;
				global::Sekai.MasterPaidVirtualLiveShopItemGroup[] paidVirtualLiveShopItemGroups;
				global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics;
				global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[] worldBloomChapterRankingRewardRanges;
				global::Sekai.MasterVirtualItemRelation[] virtualItemRelations;
				global::Sekai.MasterVirtualLiveCheerMessageRelation[] virtualLiveCheerMessageRelations;
				global::Sekai.ApiData.MasterWorldBloom[] worldBlooms;
				global::Sekai.MasterAnother3dmvCutIn[] another3dmvCutIns;
				global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[] worldBloomSupportDeckBonuses;
				global::Sekai.MasterCardExtra[] cardExtras;
				global::Sekai.MasterSubGameCharacter[] subGameCharacters;
				global::Sekai.ApiData.MasterMusicSoundTrack[] musicSoundTracks;
				global::Sekai.ApiData.MasterMusicSoundTrackCategory[] musicSoundTrackCategories;
				global::Sekai.MasterAdReward[] adRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice> characterArchiveVoices;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag> characterArchiveVoiceTags;
				global::Sekai.MasterBillingShopTabParents[] billingShopTabParents;
				global::Sekai.MasterBillingShopTabChildren[] billingShopTabChildren;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice> liveClearVoices;
				global::Sekai.MasterMaterialAutoExchangeMusicVocals[] materialAutoExchangeMusicVocals;
				global::Sekai.MasterAreaSpiritWorldTree[] areaSpiritWorldTrees;
				global::Sekai.ApiData.MasterAreaDecoration[] areaDecorations;
				global::Sekai.MasterStoryMission[] storyMissions;
				global::Sekai.ApiData.MasterSerialCodeCampaign[] serialCodeCampaigns;
				global::Sekai.ApiData.MasterSerialCodeItem[] serialCodeItems;
				global::Sekai.MasterVirtualShopItemFirstPurchaseBonus[] virtualShopItemFirstPurchaseBonuses;
				global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] subGameCharacterPenlightColors;
				global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[] characterArchiveMysekaiCharacterTalkGroups;
				global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[] worldBloomSupportDeckUnitEventLimitedBonuses;
				global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag[] characterArchiveMysekaiCharacterTalkGroupTags;
				global::Sekai.ApiData.MasterBirthdayParty[] birthdayParties;
				global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] birthdayPartyDeliveryRewards;
				global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] birthdayPartyDeliveryTotalRewards;
				global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[] birthdayPartyDeliveryPointBonuses;
				global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] birthdayPartyMysekaiFixtures;
				global::Sekai.ApiData.MasterBirthdayPartyScenario[] birthdayPartyScenarios;
				global::Sekai.ApiData.MasterPlayerFrame[] playerFrames;
				global::Sekai.ApiData.MasterPlayerFrameGroup[] playerFrameGroups;
				global::Sekai.ApiData.MasterPlayerFramePart[] playerFrameParts;
				global::Sekai.ApiData.MasterWorldBloomCostume2d[] worldBloomCostume2ds;
				global::Sekai.MasterOneTimeBehavior[] oneTimeBehaviors;
				global::Sekai.ApiData.MasterEventHonorBonus[] eventHonorBonuses;
				global::Sekai.ApiData.MasterEventSkillScoreUpLimit[] eventSkillScoreUpLimits;
				global::Sekai.ApiData.MasterEventCardBonusLimit[] eventCardBonusLimits;
				global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit[] eventMysekaiFixtureGameCharacterPerformanceBonusLimits;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit> eventTotalPowerLimits;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup> virtualLiveGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem> virtualLiveTransitionItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode> collaborationModes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreTag> customMusicScoreTags;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel> customMusicScoreDifficultyPlayLevels;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile> customMusicScoreOfficialCreatorProfiles;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator> customMusicScoreOfficialCreators;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixture> mysekaiSystemFixtures;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon> mysekaiSystemFixtureTypeIcons;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixture> mysekaiFixtures;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCustomFixture> mysekaiCustomFixtures;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlant> mysekaiFixturePlants;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTag> mysekaiFixtureTags;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTagGroup> mysekaiFixtureTagGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTabView> mysekaiFixtureTabViews;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureMainGenre> mysekaiFixtureMainGenres;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureSubGenre> mysekaiFixtureSubGenres;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline> mysekaiFixturePlayerTimelines;
				global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound[] mysekaiSiteMysekaiPhenomenaSounds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout> mysekaiCharacterTalkTweetAfterEditHousingLayouts;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItemTab> mysekaiItemTabs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialTab> mysekaiMaterialTabs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiToolTab> mysekaiToolTabs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterial> mysekaiMaterials;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSite> mysekaiSites;
				global::Sekai.ApiData.MasterMysekaiSiteLevel[] mysekaiSiteLevels;
				global::Sekai.ApiData.MasterMysekaiSiteGroup[] mysekaiSiteGroups;
				global::Sekai.ApiData.MasterMysekaiSiteLayout[] mysekaiSiteLayouts;
				global::Sekai.ApiData.MasterMysekaiSiteBgm[] mysekaiSiteBgms;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomena> mysekaiPhenomenas;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor> mysekaiPhenomenaBackgroundColors;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>> mysekaiPhenomenaGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBgm> mysekaiPhenomenaBgms;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePutSound> mysekaiFixturePutSounds;
				global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[] mysekaiRefreshTimePeriods;
				global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon[] mysekaiReleaseConditionIcons;
				global::Sekai.ApiData.MasterMysekaiRankRelease[] mysekaiRankReleases;
				global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[] mysekaiFixturePutLimitLevels;
				global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[] mysekaiSiteHarvestFixtures;
				global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[] mysekaiSiteBulkHarvests;
				global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[] mysekaiSiteBulkHarvestTargets;
				global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[] mysekaiSiteBulkHarvestTargetGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiShop> mysekaiShops;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>> mysekaiShopCosts;
				global::Sekai.ApiData.MasterMysekaiStamina[] mysekaiStaminas;
				global::Sekai.ApiData.MasterMysekaiStaminaRecovery mysekaiStaminaRecovery;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk> mysekaiCharacterTalks;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialTalk> mysekaiTutorialTalks;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialCutScene> mysekaiTutorialCutScenes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique> mysekaiTutorialMysekaiCharacterTalkFixtureUniques;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCutScene> mysekaiCutScenes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication> mysekaiCharacterTalkTogetherCommunications;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion> mysekaiCharacterTalkMotions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction> mysekaiCharacterTalkNoTalkMysekaiFixtureActions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint> mysekaiCharacterTalkActionPoints;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet> mysekaiCharacterTalkTweets;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting> mysekaiCharacterTalkTweetGreetings;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue> mysekaiPhenomenaTimePeriodTypeIntValues;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition> mysekaiCharacterTalkTweetGreetingConditions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk> mysekaiCharacterTalkTweetWithoutRelatedTalks;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry> mysekaiCharacterTalkTweetHousingRoomSiteEntries;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup> mysekaiCharacterTalkConditionGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup> mysekaiCharacterTalkFixtureCommonTweetGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup> mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> mysekaiCharacterTalkFixtureCommons;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline> mysekaiCharacterTalkFixtureTimeline;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk> mysekaiCharacterTalkSomeCharacterTalks;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction> mysekaiCharacterTalkPreActions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm> mysekaiCharacterTalkTerms;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication> mysekaiFixtureTogetherCommunications;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall> mysekaiPhotoGameCharacterUnitCalls;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprint> mysekaiBlueprints;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm> mysekaiBlueprintTerms;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>> mysekaiBlueprintMysekaiMaterialCosts;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>> mysekaiBlueprintTermMysekaiMaterialCosts;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit> penlightUnits;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup> mysekaiGameCharacterUnitGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTool> mysekaiTools;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItem> mysekaiItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGate> mysekaiGates;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateLevel> mysekaiGateLevels;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateMaterialGroup> mysekaiGateMaterialGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate> mysekaiGateCharacterVisitCountRates;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterLottery> mysekaiGateCharacterLotteries;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateSkin> mysekaiGateSkins;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCommonSkin> mysekaiGateCommonSkins;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateUnitSkin> mysekaiGateUnitSkins;
				global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[] mysekaiGateRefreshSchedules;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRank> mysekaiRanks;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMusicRecord> mysekaiMusicRecords;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation> mysekaiMaterialGameCharacterRelations;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation> mysekaiBlueprintMysekaiCanvasRelations;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardMysekaiCanvasBonus> cardMysekaiCanvasBonuses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial> mysekaiFixtureOnlyDisassembleMaterials;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRecycleResource> mysekaiRecycleResources;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup> mysekaiSiteHousingPresetGroups;
				global::Sekai.ApiData.MasterMysekaiSiteHousingPreset mysekaiSiteHousingPreset;
				global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[] mysekaiSiteHousingLayoutUnavailableZones;
				global::Sekai.ApiData.MasterMysekaiConvertItem[] mysekaiConvertItems;
				global::Sekai.ApiData.MasterMysekaiConvertItemTab[] mysekaiConvertItemTabs;
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[] mysekaiConvertItemObtainMysekaiBlueprints;
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[] mysekaiConvertItemObtainMysekaiMusicRecords;
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[] mysekaiConvertItemObtainMysekaiBlueprintChoices;
				global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[] mysekaiConvertFixtureLevelReleases;
				global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot mysekaiConvertFixtureSlot;
				global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[] mysekaiMusicRecordCategories;
				global::Sekai.ApiData.MasterMysekaiMaterialPossession[] mysekaiMaterialPossessions;
				global::Sekai.ApiData.MasterMysekaiFixturePossession[] mysekaiFixturePossessions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoDecoration> mysekaiPhotoDecorations;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoEffect> mysekaiPhotoEffects;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionSheet> mysekaiNormalMissionSheets;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>> mysekaiNormalMissions;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>> mysekaiNormalMissionRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp> mysekaiNormalMissionRewardMysekaiRankObtainedExps;
				global::Sekai.ApiData.MasterMysekaiColorfulPass mysekaiColorfulpass;
				global::Sekai.ApiData.MasterMysekaiMissionPass[] mysekaiMissionPasses;
				global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[] mysekaiLiveMissionRewardGameCharacters;
				global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[] mysekaiLiveMissionRewardMysekaiFixtures;
				global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation[] mysekaiFixtureMysekaiFixtureLabelRelations;
				global::Sekai.ApiData.MasterMysekaiFixtureLabel[] mysekaiFixtureLabels;
				global::Sekai.ApiData.MasterMysekaiBlueprintShop[] mysekaiBlueprintShops;
				global::Sekai.ApiData.MasterMysekaiSiteFootstep[] mysekaiSiteFootsteps;
				global::Sekai.ApiData.MasterMysekaiFixtureFootstep[] mysekaiFixtureFootsteps;
				global::Sekai.ApiData.MasterMysekaiTutorialUseResource[] mysekaiTutorialUseResources;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>> mysekaiMissionMysekaiFixtureGroups;
				global::Sekai.ApiData.MasterMysekaiReleaseElement[] mysekaiReleaseElements;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit> mysekaiTutorialMysekaiStaminaLimits;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>> mysekaiTutorialMysekaiSiteHarvestFixtureGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRankObtainedExp> mysekaiRankObtainedExps;
				global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[] mysekaiFixtureGameCharacterGroupPerformanceBonuses;
				global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit mysekaiFixtureGameCharacterPerformanceBonusLimit;
				global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[] mysekaiFixtureGameCharacterGroups;
				global::Sekai.ApiData.MasterMysekaiHousingExhibition[] mysekaiHousingExhibitions;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction[] mysekaiCharacterTalkSoloActions;
				global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[] mysekaiFixtureIdleTimelines;
				global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d[] mysekaiFixtureCharacter2ds;
				global::Sekai.ApiData.MasterMysekaiHousingCompetition[] mysekaiHousingCompetitions;
				global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour[] mysekaiHousingCompetitionLotteryHours;
				global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank[] mysekaiHousingCompetitionReviewRanks;
				global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[] mysekaiFixtureDisassembleResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					gameCharacters = null;
					outsideCharacters = null;
					unitProfiles = null;
					actionSets = null;
					areas = null;
					character2ds = null;
					cards = null;
					bonds = null;
					bondRewards = null;
					skills = null;
					cardEpisodes = null;
					cardRarities = null;
					cardSupplies = null;
					cardSupplyGroups = null;
					musicAlls = null;
					musicCollaborations = null;
					musicDifficulties = null;
					musicTags = null;
					releaseConditions = null;
					playLevelScores = null;
					shops = null;
					shopItems = null;
					areaItems = null;
					areaItemLevels = null;
					materials = null;
					ingamePlayLevels = null;
					ingameNotes = null;
					ingameNoteJudges = null;
					ingameComboScoreFactors = null;
					ingameCutins = null;
					ingameJudgeFrames = null;
					customProfileGachaTabs = null;
					practiceTickets = null;
					skillPracticeTickets = null;
					levels = null;
					unitStoryEpisodeGroups = null;
					unitStories = null;
					specialStories = null;
					configs = null;
					costume3ds = null;
					costume3dModels = null;
					costume3dModelNotAvailablePatterns = null;
					defaultAccessoryCostume3dModels = null;
					defaultAccessoryCostume3dModelsByIdAndUnitType = null;
					cardCostume3ds = null;
					costume2ds = null;
					customProfileCollectionResourceUnits = null;
					topics = null;
					ruleSlides = null;
					liveStages = null;
					multiLiveLobbies = null;
					masterLessons = null;
					masterLessonTableByRarity = null;
					masterLessonRewards = null;
					cardSkillCosts = null;
					cardExchangeResources = null;
					materialExchanges = null;
					jewelBehaviors = null;
					boostItems = null;
					googleAchievements = null;
					stamps = null;
					characterRanks = null;
					characterRankTableByCharacterId = null;
					musicVocals = null;
					musicAchievements = null;
					musicDanceMembers = null;
					systemLive2ds = null;
					bondLive2ds = null;
					bondRankUpLive2ds = null;
					normalMissions = null;
					beginnerMissions = null;
					beginnerMissionV2s = null;
					honorMissions = null;
					liveMissions = null;
					eventMissions = null;
					eventMissionSelectableRewards = null;
					liveMissionPeriods = null;
					penlights = null;
					penlightColors = null;
					areaPlaylists = null;
					tips = null;
					gachaCeilItems = null;
					gachaCeilExchangeSummaries = null;
					playerRankRewards = null;
					characterProfiles = null;
					honors = null;
					honorGroups = null;
					challengeLives = null;
					challengeLiveDecks = null;
					challengeLiveStages = null;
					challengeLiveStageExs = null;
					challengeLiveHighScoreRewards = null;
					challengeLiveCharacters = null;
					challengeLivePlayDayRewardPeriods = null;
					virtualLiveCheerMessages = null;
					virtualLiveCheerMessageDisplayLimits = null;
					panelMissionCampaigns = null;
					wordings = null;
					avatarAccessories = null;
					avatarCostumes = null;
					avatarMotions = null;
					avatarSkinColors = null;
					avatarCoordinates = null;
					virtualShops = null;
					virtualShopItems = null;
					virtualItems = null;
					gameCharacterUnits = null;
					ngWordsArray = null;
					gameCharacterUnitById = null;
					gameCharacterUnitsCorrespondenceTableForGameCharacterId = null;
					gameCharacterUnitsCorrespondenceTableForUnitType = null;
					character3ds = null;
					billingShopItems = null;
					billingShopItemGroups = null;
					billingShopItemExchangeCosts = null;
					billingProducts = null;
					colorfulPasses = null;
					colorfulPassV2s = null;
					liveMissionPasses = null;
					loginBonuses = null;
					beginnerLoginBonuses = null;
					beginnerLoginBonusSummaries = null;
					limitedLoginBonuses = null;
					loginBonusLive2ds = null;
					gachaTickets = null;
					facilities = null;
					boosts = null;
					episodeCharacters = null;
					episodeBackgroundMusics = null;
					episodeMusicVideoCostumes = null;
					events = null;
					eventMusics = null;
					eventDeckBonuses = null;
					eventCorrespondenceTableForEventDeckBonuses = null;
					eventShuffleUnitBonuses = null;
					eventCorrespondenceTableForEventShuffleUnitBonuses = null;
					eventRarityBonusRates = null;
					eventRarityBonusRateCorrespondenceTableForBonusRates = null;
					eventItems = null;
					eventStories = null;
					eventExchangeSummaries = null;
					preliminaryTournaments = null;
					materialExchangeSummaries = null;
					homeExchangeButtons = null;
					eventStoryUnits = null;
					eventCards = null;
					eventBreakTimes = null;
					eventBreakTimeMysekaiStaminas = null;
					boostPresents = null;
					boostPresentCosts = null;
					appeals = null;
					gameCharacterUnit3dMotions = null;
					streamingLiveBGMs = null;
					customProfileTextColors = null;
					customProfileResourcesTable = null;
					customProfileCharacterIconResources = null;
					customProfileMaterialResources = null;
					customProfileUserInterfaceIconResources = null;
					customProfileMemberResourceExcludeCards = null;
					customProfileTextFonts = null;
					customProfileGachas = null;
					customProfileGachaShops = null;
					collectionShopTabs = null;
					streamingLiveTickets = null;
					bondsHonorWords = null;
					honorBackgrounds = null;
					honorWords = null;
					friendInvitationCampaigns = null;
					bondsHonors = null;
					specialSeasons = null;
					specialSeasonAreas = null;
					virtualBoothShops = null;
					ingameNoteJudgeTechnicalScores = null;
					clientConfigs = null;
					rankMatchPenalty = null;
					rankMatchPlacement = null;
					rankMatchBonusPointCondition = null;
					rankMatchTier = null;
					rankMatchGrade = null;
					rankMatchClass = null;
					rankMatchSeason = null;
					rankMatchTierBonusPoints = null;
					virtualLivePamphlets = null;
					rankMatchSeasonTierMusicPlayLevels = null;
					musicAssetVariants = null;
					musicCategories = null;
					musicOriginals = null;
					limitedTitleScreens = null;
					characterMissionV2Map = null;
					characterMissionV2ExMap = null;
					characterMissionV2ParameterGroupMap = null;
					characterMissionV2AreaItemMap = null;
					paidVirtualLiveMap = null;
					streamingLiveArchives = null;
					paidVirtualLiveShopItems = null;
					streamingLiveCategory = null;
					paidVirtualLiveShopItemGroups = null;
					limitedTimeMusics = null;
					worldBloomChapterRankingRewardRanges = null;
					virtualItemRelations = null;
					virtualLiveCheerMessageRelations = null;
					worldBlooms = null;
					another3dmvCutIns = null;
					worldBloomSupportDeckBonuses = null;
					cardExtras = null;
					subGameCharacters = null;
					musicSoundTracks = null;
					musicSoundTrackCategories = null;
					adRewards = null;
					characterArchiveVoices = null;
					characterArchiveVoiceTags = null;
					billingShopTabParents = null;
					billingShopTabChildren = null;
					liveClearVoices = null;
					materialAutoExchangeMusicVocals = null;
					areaSpiritWorldTrees = null;
					areaDecorations = null;
					storyMissions = null;
					serialCodeCampaigns = null;
					serialCodeItems = null;
					virtualShopItemFirstPurchaseBonuses = null;
					subGameCharacterPenlightColors = null;
					characterArchiveMysekaiCharacterTalkGroups = null;
					worldBloomSupportDeckUnitEventLimitedBonuses = null;
					characterArchiveMysekaiCharacterTalkGroupTags = null;
					birthdayParties = null;
					birthdayPartyDeliveryRewards = null;
					birthdayPartyDeliveryTotalRewards = null;
					birthdayPartyDeliveryPointBonuses = null;
					birthdayPartyMysekaiFixtures = null;
					birthdayPartyScenarios = null;
					playerFrames = null;
					playerFrameGroups = null;
					playerFrameParts = null;
					worldBloomCostume2ds = null;
					oneTimeBehaviors = null;
					eventHonorBonuses = null;
					eventSkillScoreUpLimits = null;
					eventCardBonusLimits = null;
					eventMysekaiFixtureGameCharacterPerformanceBonusLimits = null;
					eventTotalPowerLimits = null;
					virtualLiveGroups = null;
					virtualLiveTransitionItems = null;
					collaborationModes = null;
					customMusicScoreTags = null;
					customMusicScoreDifficultyPlayLevels = null;
					customMusicScoreOfficialCreatorProfiles = null;
					customMusicScoreOfficialCreators = null;
					mysekaiSystemFixtures = null;
					mysekaiSystemFixtureTypeIcons = null;
					mysekaiFixtures = null;
					mysekaiCustomFixtures = null;
					mysekaiFixturePlants = null;
					mysekaiFixtureTags = null;
					mysekaiFixtureTagGroups = null;
					mysekaiFixtureTabViews = null;
					mysekaiFixtureMainGenres = null;
					mysekaiFixtureSubGenres = null;
					mysekaiFixturePlayerTimelines = null;
					mysekaiSiteMysekaiPhenomenaSounds = null;
					mysekaiCharacterTalkTweetAfterEditHousingLayouts = null;
					mysekaiItemTabs = null;
					mysekaiMaterialTabs = null;
					mysekaiToolTabs = null;
					mysekaiMaterials = null;
					mysekaiSites = null;
					mysekaiSiteLevels = null;
					mysekaiSiteGroups = null;
					mysekaiSiteLayouts = null;
					mysekaiSiteBgms = null;
					mysekaiPhenomenas = null;
					mysekaiPhenomenaBackgroundColors = null;
					mysekaiPhenomenaGroups = null;
					mysekaiPhenomenaBgms = null;
					mysekaiFixturePutSounds = null;
					mysekaiRefreshTimePeriods = null;
					mysekaiReleaseConditionIcons = null;
					mysekaiRankReleases = null;
					mysekaiFixturePutLimitLevels = null;
					mysekaiSiteHarvestFixtures = null;
					mysekaiSiteBulkHarvests = null;
					mysekaiSiteBulkHarvestTargets = null;
					mysekaiSiteBulkHarvestTargetGroups = null;
					mysekaiShops = null;
					mysekaiShopCosts = null;
					mysekaiStaminas = null;
					mysekaiStaminaRecovery = null;
					mysekaiCharacterTalks = null;
					mysekaiTutorialTalks = null;
					mysekaiTutorialCutScenes = null;
					mysekaiTutorialMysekaiCharacterTalkFixtureUniques = null;
					mysekaiCutScenes = null;
					mysekaiCharacterTalkTogetherCommunications = null;
					mysekaiCharacterTalkMotions = null;
					mysekaiCharacterTalkNoTalkMysekaiFixtureActions = null;
					mysekaiCharacterTalkActionPoints = null;
					mysekaiCharacterTalkTweets = null;
					mysekaiCharacterTalkTweetGreetings = null;
					mysekaiPhenomenaTimePeriodTypeIntValues = null;
					mysekaiCharacterTalkTweetGreetingConditions = null;
					mysekaiCharacterTalkTweetWithoutRelatedTalks = null;
					mysekaiCharacterTalkTweetHousingRoomSiteEntries = null;
					mysekaiCharacterTalkConditions = null;
					mysekaiCharacterTalkConditionGroups = null;
					mysekaiCharacterTalkFixtureCommonTweetGroups = null;
					mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = null;
					mysekaiCharacterTalkFixtureCommons = null;
					mysekaiCharacterTalkFixtureTimeline = null;
					mysekaiCharacterTalkSomeCharacterTalks = null;
					mysekaiCharacterTalkPreActions = null;
					mysekaiCharacterTalkTerms = null;
					mysekaiFixtureTogetherCommunications = null;
					mysekaiPhotoGameCharacterUnitCalls = null;
					mysekaiBlueprints = null;
					mysekaiBlueprintTerms = null;
					mysekaiBlueprintMysekaiMaterialCosts = null;
					mysekaiBlueprintTermMysekaiMaterialCosts = null;
					penlightUnits = null;
					mysekaiGameCharacterUnitGroups = null;
					mysekaiTools = null;
					mysekaiItems = null;
					mysekaiGates = null;
					mysekaiGateLevels = null;
					mysekaiGateMaterialGroups = null;
					mysekaiGateCharacterVisitCountRates = null;
					mysekaiGateCharacterLotteries = null;
					mysekaiGateSkins = null;
					mysekaiGateCommonSkins = null;
					mysekaiGateUnitSkins = null;
					mysekaiGateRefreshSchedules = null;
					mysekaiRanks = null;
					mysekaiMusicRecords = null;
					mysekaiMaterialGameCharacterRelations = null;
					mysekaiBlueprintMysekaiCanvasRelations = null;
					cardMysekaiCanvasBonuses = null;
					mysekaiFixtureOnlyDisassembleMaterials = null;
					mysekaiRecycleResources = null;
					mysekaiSiteHousingPresetGroups = null;
					mysekaiSiteHousingPreset = null;
					mysekaiSiteHousingLayoutUnavailableZones = null;
					mysekaiConvertItems = null;
					mysekaiConvertItemTabs = null;
					mysekaiConvertItemObtainMysekaiBlueprints = null;
					mysekaiConvertItemObtainMysekaiMusicRecords = null;
					mysekaiConvertItemObtainMysekaiBlueprintChoices = null;
					mysekaiConvertFixtureLevelReleases = null;
					mysekaiConvertFixtureSlot = null;
					mysekaiMusicRecordCategories = null;
					mysekaiMaterialPossessions = null;
					mysekaiFixturePossessions = null;
					mysekaiPhotoDecorations = null;
					mysekaiPhotoEffects = null;
					mysekaiNormalMissionSheets = null;
					mysekaiNormalMissions = null;
					mysekaiNormalMissionRewards = null;
					mysekaiNormalMissionRewardMysekaiRankObtainedExps = null;
					mysekaiColorfulpass = null;
					mysekaiMissionPasses = null;
					mysekaiLiveMissionRewardGameCharacters = null;
					mysekaiLiveMissionRewardMysekaiFixtures = null;
					mysekaiFixtureMysekaiFixtureLabelRelations = null;
					mysekaiFixtureLabels = null;
					mysekaiBlueprintShops = null;
					mysekaiSiteFootsteps = null;
					mysekaiFixtureFootsteps = null;
					mysekaiTutorialUseResources = null;
					mysekaiMissionMysekaiFixtureGroups = null;
					mysekaiReleaseElements = null;
					mysekaiTutorialMysekaiStaminaLimits = null;
					mysekaiTutorialMysekaiSiteHarvestFixtureGroups = null;
					mysekaiRankObtainedExps = null;
					mysekaiFixtureGameCharacterGroupPerformanceBonuses = null;
					mysekaiFixtureGameCharacterPerformanceBonusLimit = null;
					mysekaiFixtureGameCharacterGroups = null;
					mysekaiHousingExhibitions = null;
					mysekaiCharacterTalkSoloActions = null;
					mysekaiFixtureIdleTimelines = null;
					mysekaiFixtureCharacter2ds = null;
					mysekaiHousingCompetitions = null;
					mysekaiHousingCompetitionLotteryHours = null;
					mysekaiHousingCompetitionReviewRanks = null;
					mysekaiFixtureDisassembleResources = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value))
						{
							if ((uint)value <= 395u)
							{
								switch (value)
								{
								case 395:
									mysekaiFixtureDisassembleResources = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 394:
									mysekaiHousingCompetitionReviewRanks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 393:
									mysekaiHousingCompetitionLotteryHours = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 392:
									mysekaiHousingCompetitions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 391:
									mysekaiFixtureCharacter2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 390:
									mysekaiFixtureIdleTimelines = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 389:
									mysekaiCharacterTalkSoloActions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 388:
									mysekaiHousingExhibitions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingExhibition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 387:
									mysekaiFixtureGameCharacterGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 386:
									mysekaiFixtureGameCharacterPerformanceBonusLimit = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 385:
									mysekaiFixtureGameCharacterGroupPerformanceBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 384:
									mysekaiRankObtainedExps = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRankObtainedExp>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 383:
									mysekaiTutorialMysekaiSiteHarvestFixtureGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 382:
									mysekaiTutorialMysekaiStaminaLimits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 381:
									mysekaiReleaseElements = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiReleaseElement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 380:
									mysekaiMissionMysekaiFixtureGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 379:
									mysekaiTutorialUseResources = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialUseResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 378:
									mysekaiFixtureFootsteps = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureFootstep[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 377:
									mysekaiSiteFootsteps = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteFootstep[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 376:
									mysekaiBlueprintShops = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 375:
									mysekaiFixtureLabels = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureLabel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 374:
									mysekaiFixtureMysekaiFixtureLabelRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 373:
									mysekaiLiveMissionRewardMysekaiFixtures = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 372:
									mysekaiLiveMissionRewardGameCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 371:
									mysekaiMissionPasses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMissionPass[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 370:
									mysekaiColorfulpass = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiColorfulPass>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 369:
									mysekaiNormalMissionRewardMysekaiRankObtainedExps = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 368:
									mysekaiNormalMissionRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 367:
									mysekaiNormalMissions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 366:
									mysekaiNormalMissionSheets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiNormalMissionSheet>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 365:
									mysekaiPhotoEffects = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoEffect>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 364:
									mysekaiPhotoDecorations = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoDecoration>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 363:
									mysekaiFixturePossessions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePossession[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 362:
									mysekaiMaterialPossessions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMaterialPossession[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 361:
									mysekaiMusicRecordCategories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 360:
									mysekaiConvertFixtureSlot = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 359:
									mysekaiConvertFixtureLevelReleases = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 358:
									mysekaiConvertItemObtainMysekaiBlueprintChoices = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 357:
									mysekaiConvertItemObtainMysekaiMusicRecords = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 356:
									mysekaiConvertItemObtainMysekaiBlueprints = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 355:
									mysekaiConvertItemTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemTab[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 354:
									mysekaiConvertItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 353:
									mysekaiSiteHousingLayoutUnavailableZones = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 352:
									mysekaiSiteHousingPreset = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHousingPreset>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 351:
									mysekaiSiteHousingPresetGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 350:
									mysekaiRecycleResources = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRecycleResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 349:
									mysekaiFixtureOnlyDisassembleMaterials = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 348:
									cardMysekaiCanvasBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardMysekaiCanvasBonus>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 347:
									mysekaiBlueprintMysekaiCanvasRelations = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 346:
									mysekaiMaterialGameCharacterRelations = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 345:
									mysekaiMusicRecords = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMusicRecord>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 344:
									mysekaiRanks = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiRank>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 343:
									mysekaiGateRefreshSchedules = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 342:
									mysekaiGateUnitSkins = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateUnitSkin>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 341:
									mysekaiGateCommonSkins = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCommonSkin>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 340:
									mysekaiGateSkins = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateSkin>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 339:
									mysekaiGateCharacterLotteries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterLottery>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 338:
									mysekaiGateCharacterVisitCountRates = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 337:
									mysekaiGateMaterialGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateMaterialGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 336:
									mysekaiGateLevels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGateLevel>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 335:
									mysekaiGates = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGate>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 334:
									mysekaiItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 333:
									mysekaiTools = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTool>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 332:
									mysekaiGameCharacterUnitGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 331:
									penlightUnits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 330:
									mysekaiBlueprintTermMysekaiMaterialCosts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 329:
									mysekaiBlueprintMysekaiMaterialCosts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 328:
									mysekaiBlueprintTerms = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprintTerm>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 327:
									mysekaiBlueprints = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiBlueprint>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 326:
									mysekaiPhotoGameCharacterUnitCalls = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 325:
									mysekaiFixtureTogetherCommunications = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 324:
									mysekaiCharacterTalkTerms = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 323:
									mysekaiCharacterTalkPreActions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 322:
									mysekaiCharacterTalkSomeCharacterTalks = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 321:
									mysekaiCharacterTalkFixtureTimeline = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 320:
									mysekaiCharacterTalkFixtureCommons = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 319:
									mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 318:
									mysekaiCharacterTalkFixtureCommonTweetGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 317:
									mysekaiCharacterTalkConditionGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 316:
									mysekaiCharacterTalkConditions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 315:
									mysekaiCharacterTalkTweetHousingRoomSiteEntries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 314:
									mysekaiCharacterTalkTweetWithoutRelatedTalks = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 313:
									mysekaiCharacterTalkTweetGreetingConditions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 312:
									mysekaiPhenomenaTimePeriodTypeIntValues = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 311:
									mysekaiCharacterTalkTweetGreetings = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 310:
									mysekaiCharacterTalkTweets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 309:
									mysekaiCharacterTalkActionPoints = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 308:
									mysekaiCharacterTalkNoTalkMysekaiFixtureActions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 307:
									mysekaiCharacterTalkMotions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 306:
									mysekaiCharacterTalkTogetherCommunications = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 305:
									mysekaiCutScenes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCutScene>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 304:
									mysekaiTutorialMysekaiCharacterTalkFixtureUniques = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 303:
									mysekaiTutorialCutScenes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialCutScene>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 302:
									mysekaiTutorialTalks = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiTutorialTalk>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 301:
									mysekaiCharacterTalks = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalk>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 300:
									mysekaiStaminaRecovery = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiStaminaRecovery>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 299:
									mysekaiStaminas = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiStamina[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 298:
									mysekaiShopCosts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 297:
									mysekaiShops = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiShop>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 296:
									mysekaiSiteBulkHarvestTargetGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 295:
									mysekaiSiteBulkHarvestTargets = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 294:
									mysekaiSiteBulkHarvests = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 293:
									mysekaiSiteHarvestFixtures = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 292:
									mysekaiFixturePutLimitLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 291:
									mysekaiRankReleases = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRankRelease[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 290:
									mysekaiReleaseConditionIcons = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 289:
									mysekaiRefreshTimePeriods = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 288:
									mysekaiFixturePutSounds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePutSound>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 287:
									mysekaiPhenomenaBgms = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBgm>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 286:
									mysekaiPhenomenaGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 285:
									mysekaiPhenomenaBackgroundColors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 284:
									mysekaiPhenomenas = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiPhenomena>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 283:
									mysekaiSiteBgms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBgm[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 282:
									mysekaiSiteLayouts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteLayout[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 281:
									mysekaiSiteGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 280:
									mysekaiSiteLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteLevel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 279:
									mysekaiSites = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSite>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 278:
									mysekaiMaterials = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterial>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 277:
									mysekaiToolTabs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiToolTab>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 276:
									mysekaiMaterialTabs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiMaterialTab>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 275:
									mysekaiItemTabs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiItemTab>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 274:
									mysekaiCharacterTalkTweetAfterEditHousingLayouts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 273:
									mysekaiSiteMysekaiPhenomenaSounds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 272:
									mysekaiFixturePlayerTimelines = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 271:
									mysekaiFixtureSubGenres = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureSubGenre>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 270:
									mysekaiFixtureMainGenres = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureMainGenre>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 269:
									mysekaiFixtureTabViews = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTabView>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 268:
									mysekaiFixtureTagGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTagGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 267:
									mysekaiFixtureTags = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixtureTag>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 266:
									mysekaiFixturePlants = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixturePlant>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 265:
									mysekaiCustomFixtures = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiCustomFixture>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 264:
									mysekaiFixtures = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiFixture>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 263:
									mysekaiSystemFixtureTypeIcons = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 262:
									mysekaiSystemFixtures = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMysekaiSystemFixture>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 261:
									customMusicScoreOfficialCreators = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 260:
									customMusicScoreOfficialCreatorProfiles = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 259:
									customMusicScoreDifficultyPlayLevels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 258:
									customMusicScoreTags = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomMusicScoreTag>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 257:
									collaborationModes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 256:
									virtualLiveTransitionItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 255:
									virtualLiveGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 254:
									eventTotalPowerLimits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 253:
									eventMysekaiFixtureGameCharacterPerformanceBonusLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 252:
									eventCardBonusLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventCardBonusLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 251:
									eventSkillScoreUpLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventSkillScoreUpLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 250:
									eventHonorBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventHonorBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 249:
									oneTimeBehaviors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOneTimeBehavior[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 248:
									worldBloomCostume2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomCostume2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 247:
									playerFrameParts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFramePart[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 246:
									playerFrameGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrameGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 245:
									playerFrames = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrame[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 244:
									birthdayPartyScenarios = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyScenario[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 243:
									birthdayPartyMysekaiFixtures = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 242:
									birthdayPartyDeliveryPointBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 241:
									birthdayPartyDeliveryTotalRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 240:
									birthdayPartyDeliveryRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 239:
									birthdayParties = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayParty[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 238:
									characterArchiveMysekaiCharacterTalkGroupTags = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 237:
									worldBloomSupportDeckUnitEventLimitedBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 236:
									characterArchiveMysekaiCharacterTalkGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 235:
									subGameCharacterPenlightColors = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 234:
									virtualShopItemFirstPurchaseBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualShopItemFirstPurchaseBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 233:
									serialCodeItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 232:
									serialCodeCampaigns = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeCampaign[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 231:
									storyMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStoryMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 230:
									areaDecorations = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterAreaDecoration[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 229:
									areaSpiritWorldTrees = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaSpiritWorldTree[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 228:
									materialAutoExchangeMusicVocals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterialAutoExchangeMusicVocals[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 227:
									liveClearVoices = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 226:
									billingShopTabChildren = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopTabChildren[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 225:
									billingShopTabParents = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopTabParents[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 224:
									characterArchiveVoiceTags = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 223:
									characterArchiveVoices = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 222:
									adRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAdReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 221:
									musicSoundTrackCategories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrackCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 220:
									musicSoundTracks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrack[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 219:
									subGameCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSubGameCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 218:
									cardExtras = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExtra[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 217:
									worldBloomSupportDeckBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 216:
									another3dmvCutIns = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAnother3dmvCutIn[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 215:
									worldBlooms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloom[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 214:
									virtualLiveCheerMessageRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 213:
									virtualItemRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItemRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 212:
									worldBloomChapterRankingRewardRanges = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 211:
									limitedTimeMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLimitedTimeMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 210:
									paidVirtualLiveShopItemGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLiveShopItemGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 209:
									streamingLiveCategory = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 208:
									paidVirtualLiveShopItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLiveShopItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 207:
									streamingLiveArchives = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveArchive[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 206:
									paidVirtualLiveMap = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 205:
									characterMissionV2AreaItemMap = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2AreaItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 204:
									characterMissionV2ParameterGroupMap = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterMissionV2ParameterGroup>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 203:
									characterMissionV2ExMap = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2Ex>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 202:
									characterMissionV2Map = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterMissionV2>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 201:
									limitedTitleScreens = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLimitedTitleScreen[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 200:
									musicOriginals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicOriginal[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 199:
									musicCategories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 198:
									musicAssetVariants = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAssetVariant[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 197:
									rankMatchSeasonTierMusicPlayLevels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 196:
									virtualLivePamphlets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 195:
									rankMatchTierBonusPoints = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 194:
									rankMatchSeason = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 193:
									rankMatchClass = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 192:
									rankMatchGrade = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 191:
									rankMatchTier = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 190:
									rankMatchBonusPointCondition = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 189:
									rankMatchPlacement = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 188:
									rankMatchPenalty = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 187:
									clientConfigs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterClientConfig[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 186:
									ingameNoteJudgeTechnicalScores = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameNoteJudgeTechnicalScore>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 185:
									virtualBoothShops = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 184:
									specialSeasonAreas = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 183:
									specialSeasons = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeason[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 182:
									bondsHonors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 181:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 180:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 179:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 178:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 177:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 176:
									friendInvitationCampaigns = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFriendInvitationCampaign>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 175:
									honorWords = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 174:
									honorBackgrounds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 173:
									bondsHonorWords = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 172:
									streamingLiveTickets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 171:
									collectionShopTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCollectionShopTab[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 170:
									customProfileGachaShops = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileGachaShop>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 169:
									customProfileGachas = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 168:
									customProfileTextFonts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 167:
									customProfileMemberResourceExcludeCards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 166:
									customProfileUserInterfaceIconResources = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 165:
									customProfileMaterialResources = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileMaterialResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 164:
									customProfileCharacterIconResources = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 163:
									customProfileResourcesTable = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 162:
									customProfileTextColors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterTextColor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 161:
									streamingLiveBGMs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 160:
									gameCharacterUnit3dMotions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 159:
									appeals = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 158:
									boostPresentCosts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresentCost>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 157:
									boostPresents = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostPresent>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 156:
									eventBreakTimeMysekaiStaminas = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 155:
									eventBreakTimes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 154:
									eventCards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 153:
									eventStoryUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStoryUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 152:
									homeExchangeButtons = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHomeExchangeButton[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 151:
									materialExchangeSummaries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 150:
									preliminaryTournaments = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPreliminaryTournament[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 149:
									eventExchangeSummaries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 148:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 147:
									eventStories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 146:
									eventItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 145:
									eventRarityBonusRateCorrespondenceTableForBonusRates = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 144:
									eventRarityBonusRates = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 143:
									eventCorrespondenceTableForEventShuffleUnitBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 142:
									eventShuffleUnitBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 141:
									eventCorrespondenceTableForEventDeckBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 140:
									eventDeckBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 139:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 138:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 137:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 136:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 135:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 134:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 133:
									eventMusics = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 132:
									events = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 131:
									episodeMusicVideoCostumes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 130:
									episodeBackgroundMusics = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 129:
									episodeCharacters = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 128:
									boosts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoost>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 127:
									facilities = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 126:
									gachaTickets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTicket>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 125:
									loginBonusLive2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonusLive2D>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 124:
									limitedLoginBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLimitedLoginBonus>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 123:
									beginnerLoginBonusSummaries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonusSummary>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 122:
									beginnerLoginBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerLoginBonus>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 121:
									loginBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLoginBonus>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 120:
									liveMissionPasses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPath>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 119:
									colorfulPassV2s = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPassV2>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 118:
									colorfulPasses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterColorfulPass>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 117:
									billingProducts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 116:
									billingShopItemExchangeCosts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemExchangeCost>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 115:
									billingShopItemGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItemGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 114:
									billingShopItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBillingShopItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 113:
									character3ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 112:
									gameCharacterUnitsCorrespondenceTableForUnitType = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, string>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 111:
									gameCharacterUnitsCorrespondenceTableForGameCharacterId = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 110:
									gameCharacterUnitById = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 109:
									ngWordsArray = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 108:
									gameCharacterUnits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 107:
									virtualItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 106:
									virtualShopItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShopItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 105:
									virtualShops = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 104:
									avatarCoordinates = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 103:
									avatarSkinColors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 102:
									avatarMotions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 101:
									avatarCostumes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 100:
									avatarAccessories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 99:
									wordings = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterWording>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 98:
									panelMissionCampaigns = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPanelMissionCampaign>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 97:
									virtualLiveCheerMessageDisplayLimits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 96:
									virtualLiveCheerMessages = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 95:
									challengeLivePlayDayRewardPeriods = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 94:
									challengeLiveCharacters = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 93:
									challengeLiveHighScoreRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 92:
									challengeLiveStageExs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 91:
									challengeLiveStages = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 90:
									challengeLiveDecks = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 89:
									challengeLives = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 88:
									honorGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 87:
									honors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 86:
									characterProfiles = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 85:
									playerRankRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 84:
									gachaCeilExchangeSummaries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilExchangeSummary>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 83:
									gachaCeilItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCeilItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 82:
									tips = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTip[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 81:
									areaPlaylists = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 80:
									penlightColors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 79:
									penlights = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 78:
									liveMissionPeriods = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMissionPeriod>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 77:
									eventMissionSelectableRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMissionSelectableReward>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 76:
									eventMissions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventMission>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 75:
									liveMissions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveMission>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 74:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 73:
									honorMissions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorMission>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 72:
									beginnerMissionV2s = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMissionV2>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 71:
									beginnerMissions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 70:
									normalMissions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterNormalMission>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 69:
									bondRankUpLive2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 68:
									bondLive2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 67:
									systemLive2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 66:
									musicDanceMembers = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 65:
									musicAchievements = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 64:
									musicVocals = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 63:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 62:
									characterRankTableByCharacterId = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 61:
									characterRanks = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 60:
									stamps = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 59:
									googleAchievements = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGoogleAchievement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 58:
									boostItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBoostItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 57:
									jewelBehaviors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 56:
									materialExchanges = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 55:
									cardExchangeResources = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExchangeResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 54:
									cardSkillCosts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 53:
									masterLessonRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 52:
									masterLessonTableByRarity = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 51:
									masterLessons = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLesson[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 50:
									multiLiveLobbies = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMultiLiveLobby>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 49:
									liveStages = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 48:
									ruleSlides = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 47:
									topics = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 46:
									customProfileCollectionResourceUnits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 45:
									costume2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 44:
									cardCostume3ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardCostume3D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 43:
									defaultAccessoryCostume3dModelsByIdAndUnitType = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 42:
									defaultAccessoryCostume3dModels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 41:
									costume3dModelNotAvailablePatterns = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 40:
									costume3dModels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 39:
									costume3ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 38:
									configs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 37:
									specialStories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 36:
									unitStories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 35:
									unitStoryEpisodeGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 34:
									levels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 33:
									skillPracticeTickets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 32:
									practiceTickets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 31:
									customProfileGachaTabs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCustomProfileGachaTabParent>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 30:
									ingameJudgeFrames = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameJudgeFrame>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 29:
									ingameCutins = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 28:
									ingameComboScoreFactors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 27:
									ingameNoteJudges = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNoteJudges>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 26:
									ingameNotes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameNotes>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 25:
									ingamePlayLevels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 24:
									materials = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 23:
									areaItemLevels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 22:
									areaItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 21:
									shopItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShopItem[]>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 20:
									shops = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 19:
									playLevelScores = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 18:
									releaseConditions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 17:
									musicTags = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 16:
									musicDifficulties = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 15:
									musicCollaborations = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 14:
									musicAlls = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 13:
									cardSupplyGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 12:
									cardSupplies = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 11:
									cardRarities = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 10:
									cardEpisodes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 9:
									skills = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 8:
									bondRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 7:
									bonds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 6:
									cards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 5:
									character2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 4:
									areas = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 3:
									actionSets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 2:
									unitProfiles = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 1:
									outsideCharacters = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								default:
									gameCharacters = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					gameCharacters = null;
					outsideCharacters = null;
					unitProfiles = null;
					actionSets = null;
					areas = null;
					character2ds = null;
					cards = null;
					bonds = null;
					bondRewards = null;
					skills = null;
					cardEpisodes = null;
					cardRarities = null;
					cardSupplies = null;
					cardSupplyGroups = null;
					musicAlls = null;
					musicCollaborations = null;
					musicDifficulties = null;
					musicTags = null;
					releaseConditions = null;
					playLevelScores = null;
					shops = null;
					shopItems = null;
					areaItems = null;
					areaItemLevels = null;
					materials = null;
					ingamePlayLevels = null;
					ingameNotes = null;
					ingameNoteJudges = null;
					ingameComboScoreFactors = null;
					ingameCutins = null;
					ingameJudgeFrames = null;
					customProfileGachaTabs = null;
					practiceTickets = null;
					skillPracticeTickets = null;
					levels = null;
					unitStoryEpisodeGroups = null;
					unitStories = null;
					specialStories = null;
					configs = null;
					costume3ds = null;
					costume3dModels = null;
					costume3dModelNotAvailablePatterns = null;
					defaultAccessoryCostume3dModels = null;
					defaultAccessoryCostume3dModelsByIdAndUnitType = null;
					cardCostume3ds = null;
					costume2ds = null;
					customProfileCollectionResourceUnits = null;
					topics = null;
					ruleSlides = null;
					liveStages = null;
					multiLiveLobbies = null;
					masterLessons = null;
					masterLessonTableByRarity = null;
					masterLessonRewards = null;
					cardSkillCosts = null;
					cardExchangeResources = null;
					materialExchanges = null;
					jewelBehaviors = null;
					boostItems = null;
					googleAchievements = null;
					stamps = null;
					characterRanks = null;
					characterRankTableByCharacterId = null;
					musicVocals = null;
					musicAchievements = null;
					musicDanceMembers = null;
					systemLive2ds = null;
					bondLive2ds = null;
					bondRankUpLive2ds = null;
					normalMissions = null;
					beginnerMissions = null;
					beginnerMissionV2s = null;
					honorMissions = null;
					liveMissions = null;
					eventMissions = null;
					eventMissionSelectableRewards = null;
					liveMissionPeriods = null;
					penlights = null;
					penlightColors = null;
					areaPlaylists = null;
					tips = null;
					gachaCeilItems = null;
					gachaCeilExchangeSummaries = null;
					playerRankRewards = null;
					characterProfiles = null;
					honors = null;
					honorGroups = null;
					challengeLives = null;
					challengeLiveDecks = null;
					challengeLiveStages = null;
					challengeLiveStageExs = null;
					challengeLiveHighScoreRewards = null;
					challengeLiveCharacters = null;
					challengeLivePlayDayRewardPeriods = null;
					virtualLiveCheerMessages = null;
					virtualLiveCheerMessageDisplayLimits = null;
					panelMissionCampaigns = null;
					wordings = null;
					avatarAccessories = null;
					avatarCostumes = null;
					avatarMotions = null;
					avatarSkinColors = null;
					avatarCoordinates = null;
					virtualShops = null;
					virtualShopItems = null;
					virtualItems = null;
					gameCharacterUnits = null;
					ngWordsArray = null;
					gameCharacterUnitById = null;
					gameCharacterUnitsCorrespondenceTableForGameCharacterId = null;
					gameCharacterUnitsCorrespondenceTableForUnitType = null;
					character3ds = null;
					billingShopItems = null;
					billingShopItemGroups = null;
					billingShopItemExchangeCosts = null;
					billingProducts = null;
					colorfulPasses = null;
					colorfulPassV2s = null;
					liveMissionPasses = null;
					loginBonuses = null;
					beginnerLoginBonuses = null;
					beginnerLoginBonusSummaries = null;
					limitedLoginBonuses = null;
					loginBonusLive2ds = null;
					gachaTickets = null;
					facilities = null;
					boosts = null;
					episodeCharacters = null;
					episodeBackgroundMusics = null;
					episodeMusicVideoCostumes = null;
					events = null;
					eventMusics = null;
					eventDeckBonuses = null;
					eventCorrespondenceTableForEventDeckBonuses = null;
					eventShuffleUnitBonuses = null;
					eventCorrespondenceTableForEventShuffleUnitBonuses = null;
					eventRarityBonusRates = null;
					eventRarityBonusRateCorrespondenceTableForBonusRates = null;
					eventItems = null;
					eventStories = null;
					eventExchangeSummaries = null;
					preliminaryTournaments = null;
					materialExchangeSummaries = null;
					homeExchangeButtons = null;
					eventStoryUnits = null;
					eventCards = null;
					eventBreakTimes = null;
					eventBreakTimeMysekaiStaminas = null;
					boostPresents = null;
					boostPresentCosts = null;
					appeals = null;
					gameCharacterUnit3dMotions = null;
					streamingLiveBGMs = null;
					customProfileTextColors = null;
					customProfileResourcesTable = null;
					customProfileCharacterIconResources = null;
					customProfileMaterialResources = null;
					customProfileUserInterfaceIconResources = null;
					customProfileMemberResourceExcludeCards = null;
					customProfileTextFonts = null;
					customProfileGachas = null;
					customProfileGachaShops = null;
					collectionShopTabs = null;
					streamingLiveTickets = null;
					bondsHonorWords = null;
					honorBackgrounds = null;
					honorWords = null;
					friendInvitationCampaigns = null;
					bondsHonors = null;
					specialSeasons = null;
					specialSeasonAreas = null;
					virtualBoothShops = null;
					ingameNoteJudgeTechnicalScores = null;
					clientConfigs = null;
					rankMatchPenalty = null;
					rankMatchPlacement = null;
					rankMatchBonusPointCondition = null;
					rankMatchTier = null;
					rankMatchGrade = null;
					rankMatchClass = null;
					rankMatchSeason = null;
					rankMatchTierBonusPoints = null;
					virtualLivePamphlets = null;
					rankMatchSeasonTierMusicPlayLevels = null;
					musicAssetVariants = null;
					musicCategories = null;
					musicOriginals = null;
					limitedTitleScreens = null;
					characterMissionV2Map = null;
					characterMissionV2ExMap = null;
					characterMissionV2ParameterGroupMap = null;
					characterMissionV2AreaItemMap = null;
					paidVirtualLiveMap = null;
					streamingLiveArchives = null;
					paidVirtualLiveShopItems = null;
					streamingLiveCategory = null;
					paidVirtualLiveShopItemGroups = null;
					limitedTimeMusics = null;
					worldBloomChapterRankingRewardRanges = null;
					virtualItemRelations = null;
					virtualLiveCheerMessageRelations = null;
					worldBlooms = null;
					another3dmvCutIns = null;
					worldBloomSupportDeckBonuses = null;
					cardExtras = null;
					subGameCharacters = null;
					musicSoundTracks = null;
					musicSoundTrackCategories = null;
					adRewards = null;
					characterArchiveVoices = null;
					characterArchiveVoiceTags = null;
					billingShopTabParents = null;
					billingShopTabChildren = null;
					liveClearVoices = null;
					materialAutoExchangeMusicVocals = null;
					areaSpiritWorldTrees = null;
					areaDecorations = null;
					storyMissions = null;
					serialCodeCampaigns = null;
					serialCodeItems = null;
					virtualShopItemFirstPurchaseBonuses = null;
					subGameCharacterPenlightColors = null;
					characterArchiveMysekaiCharacterTalkGroups = null;
					worldBloomSupportDeckUnitEventLimitedBonuses = null;
					characterArchiveMysekaiCharacterTalkGroupTags = null;
					birthdayParties = null;
					birthdayPartyDeliveryRewards = null;
					birthdayPartyDeliveryTotalRewards = null;
					birthdayPartyDeliveryPointBonuses = null;
					birthdayPartyMysekaiFixtures = null;
					birthdayPartyScenarios = null;
					playerFrames = null;
					playerFrameGroups = null;
					playerFrameParts = null;
					worldBloomCostume2ds = null;
					oneTimeBehaviors = null;
					eventHonorBonuses = null;
					eventSkillScoreUpLimits = null;
					eventCardBonusLimits = null;
					eventMysekaiFixtureGameCharacterPerformanceBonusLimits = null;
					eventTotalPowerLimits = null;
					virtualLiveGroups = null;
					virtualLiveTransitionItems = null;
					collaborationModes = null;
					customMusicScoreTags = null;
					customMusicScoreDifficultyPlayLevels = null;
					customMusicScoreOfficialCreatorProfiles = null;
					customMusicScoreOfficialCreators = null;
					mysekaiSystemFixtures = null;
					mysekaiSystemFixtureTypeIcons = null;
					mysekaiFixtures = null;
					mysekaiCustomFixtures = null;
					mysekaiFixturePlants = null;
					mysekaiFixtureTags = null;
					mysekaiFixtureTagGroups = null;
					mysekaiFixtureTabViews = null;
					mysekaiFixtureMainGenres = null;
					mysekaiFixtureSubGenres = null;
					mysekaiFixturePlayerTimelines = null;
					mysekaiSiteMysekaiPhenomenaSounds = null;
					mysekaiCharacterTalkTweetAfterEditHousingLayouts = null;
					mysekaiItemTabs = null;
					mysekaiMaterialTabs = null;
					mysekaiToolTabs = null;
					mysekaiMaterials = null;
					mysekaiSites = null;
					mysekaiSiteLevels = null;
					mysekaiSiteGroups = null;
					mysekaiSiteLayouts = null;
					mysekaiSiteBgms = null;
					mysekaiPhenomenas = null;
					mysekaiPhenomenaBackgroundColors = null;
					mysekaiPhenomenaGroups = null;
					mysekaiPhenomenaBgms = null;
					mysekaiFixturePutSounds = null;
					mysekaiRefreshTimePeriods = null;
					mysekaiReleaseConditionIcons = null;
					mysekaiRankReleases = null;
					mysekaiFixturePutLimitLevels = null;
					mysekaiSiteHarvestFixtures = null;
					mysekaiSiteBulkHarvests = null;
					mysekaiSiteBulkHarvestTargets = null;
					mysekaiSiteBulkHarvestTargetGroups = null;
					mysekaiShops = null;
					mysekaiShopCosts = null;
					mysekaiStaminas = null;
					mysekaiStaminaRecovery = null;
					mysekaiCharacterTalks = null;
					mysekaiTutorialTalks = null;
					mysekaiTutorialCutScenes = null;
					mysekaiTutorialMysekaiCharacterTalkFixtureUniques = null;
					mysekaiCutScenes = null;
					mysekaiCharacterTalkTogetherCommunications = null;
					mysekaiCharacterTalkMotions = null;
					mysekaiCharacterTalkNoTalkMysekaiFixtureActions = null;
					mysekaiCharacterTalkActionPoints = null;
					mysekaiCharacterTalkTweets = null;
					mysekaiCharacterTalkTweetGreetings = null;
					mysekaiPhenomenaTimePeriodTypeIntValues = null;
					mysekaiCharacterTalkTweetGreetingConditions = null;
					mysekaiCharacterTalkTweetWithoutRelatedTalks = null;
					mysekaiCharacterTalkTweetHousingRoomSiteEntries = null;
					mysekaiCharacterTalkConditions = null;
					mysekaiCharacterTalkConditionGroups = null;
					mysekaiCharacterTalkFixtureCommonTweetGroups = null;
					mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = null;
					mysekaiCharacterTalkFixtureCommons = null;
					mysekaiCharacterTalkFixtureTimeline = null;
					mysekaiCharacterTalkSomeCharacterTalks = null;
					mysekaiCharacterTalkPreActions = null;
					mysekaiCharacterTalkTerms = null;
					mysekaiFixtureTogetherCommunications = null;
					mysekaiPhotoGameCharacterUnitCalls = null;
					mysekaiBlueprints = null;
					mysekaiBlueprintTerms = null;
					mysekaiBlueprintMysekaiMaterialCosts = null;
					mysekaiBlueprintTermMysekaiMaterialCosts = null;
					penlightUnits = null;
					mysekaiGameCharacterUnitGroups = null;
					mysekaiTools = null;
					mysekaiItems = null;
					mysekaiGates = null;
					mysekaiGateLevels = null;
					mysekaiGateMaterialGroups = null;
					mysekaiGateCharacterVisitCountRates = null;
					mysekaiGateCharacterLotteries = null;
					mysekaiGateSkins = null;
					mysekaiGateCommonSkins = null;
					mysekaiGateUnitSkins = null;
					mysekaiGateRefreshSchedules = null;
					mysekaiRanks = null;
					mysekaiMusicRecords = null;
					mysekaiMaterialGameCharacterRelations = null;
					mysekaiBlueprintMysekaiCanvasRelations = null;
					cardMysekaiCanvasBonuses = null;
					mysekaiFixtureOnlyDisassembleMaterials = null;
					mysekaiRecycleResources = null;
					mysekaiSiteHousingPresetGroups = null;
					mysekaiSiteHousingPreset = null;
					mysekaiSiteHousingLayoutUnavailableZones = null;
					mysekaiConvertItems = null;
					mysekaiConvertItemTabs = null;
					mysekaiConvertItemObtainMysekaiBlueprints = null;
					mysekaiConvertItemObtainMysekaiMusicRecords = null;
					mysekaiConvertItemObtainMysekaiBlueprintChoices = null;
					mysekaiConvertFixtureLevelReleases = null;
					mysekaiConvertFixtureSlot = null;
					mysekaiMusicRecordCategories = null;
					mysekaiMaterialPossessions = null;
					mysekaiFixturePossessions = null;
					mysekaiPhotoDecorations = null;
					mysekaiPhotoEffects = null;
					mysekaiNormalMissionSheets = null;
					mysekaiNormalMissions = null;
					mysekaiNormalMissionRewards = null;
					mysekaiNormalMissionRewardMysekaiRankObtainedExps = null;
					mysekaiColorfulpass = null;
					mysekaiMissionPasses = null;
					mysekaiLiveMissionRewardGameCharacters = null;
					mysekaiLiveMissionRewardMysekaiFixtures = null;
					mysekaiFixtureMysekaiFixtureLabelRelations = null;
					mysekaiFixtureLabels = null;
					mysekaiBlueprintShops = null;
					mysekaiSiteFootsteps = null;
					mysekaiFixtureFootsteps = null;
					mysekaiTutorialUseResources = null;
					mysekaiMissionMysekaiFixtureGroups = null;
					mysekaiReleaseElements = null;
					mysekaiTutorialMysekaiStaminaLimits = null;
					mysekaiTutorialMysekaiSiteHarvestFixtureGroups = null;
					mysekaiRankObtainedExps = null;
					mysekaiFixtureGameCharacterGroupPerformanceBonuses = null;
					mysekaiFixtureGameCharacterPerformanceBonusLimit = null;
					mysekaiFixtureGameCharacterGroups = null;
					mysekaiHousingExhibitions = null;
					mysekaiCharacterTalkSoloActions = null;
					mysekaiFixtureIdleTimelines = null;
					mysekaiFixtureCharacter2ds = null;
					mysekaiHousingCompetitions = null;
					mysekaiHousingCompetitionLotteryHours = null;
					mysekaiHousingCompetitionReviewRanks = null;
					mysekaiFixtureDisassembleResources = null;
				}
				readSize = num7 - offset;
				cachedMaserDataAll = new global::Sekai.CachedMaserDataAll();
				cachedMaserDataAll.gameCharacters = gameCharacters;
				cachedMaserDataAll.outsideCharacters = outsideCharacters;
				cachedMaserDataAll.unitProfiles = unitProfiles;
				cachedMaserDataAll.actionSets = actionSets;
				cachedMaserDataAll.areas = areas;
				cachedMaserDataAll.character2ds = character2ds;
				cachedMaserDataAll.cards = cards;
				cachedMaserDataAll.bonds = bonds;
				cachedMaserDataAll.bondRewards = bondRewards;
				cachedMaserDataAll.skills = skills;
				cachedMaserDataAll.cardEpisodes = cardEpisodes;
				cachedMaserDataAll.cardRarities = cardRarities;
				cachedMaserDataAll.cardSupplies = cardSupplies;
				cachedMaserDataAll.cardSupplyGroups = cardSupplyGroups;
				cachedMaserDataAll.musicAlls = musicAlls;
				cachedMaserDataAll.musicCollaborations = musicCollaborations;
				cachedMaserDataAll.musicDifficulties = musicDifficulties;
				cachedMaserDataAll.musicTags = musicTags;
				cachedMaserDataAll.releaseConditions = releaseConditions;
				cachedMaserDataAll.playLevelScores = playLevelScores;
				cachedMaserDataAll.shops = shops;
				cachedMaserDataAll.shopItems = shopItems;
				cachedMaserDataAll.areaItems = areaItems;
				cachedMaserDataAll.areaItemLevels = areaItemLevels;
				cachedMaserDataAll.materials = materials;
				cachedMaserDataAll.ingamePlayLevels = ingamePlayLevels;
				cachedMaserDataAll.ingameNotes = ingameNotes;
				cachedMaserDataAll.ingameNoteJudges = ingameNoteJudges;
				cachedMaserDataAll.ingameComboScoreFactors = ingameComboScoreFactors;
				cachedMaserDataAll.ingameCutins = ingameCutins;
				cachedMaserDataAll.ingameJudgeFrames = ingameJudgeFrames;
				cachedMaserDataAll.customProfileGachaTabs = customProfileGachaTabs;
				cachedMaserDataAll.practiceTickets = practiceTickets;
				cachedMaserDataAll.skillPracticeTickets = skillPracticeTickets;
				cachedMaserDataAll.levels = levels;
				cachedMaserDataAll.unitStoryEpisodeGroups = unitStoryEpisodeGroups;
				cachedMaserDataAll.unitStories = unitStories;
				cachedMaserDataAll.specialStories = specialStories;
				cachedMaserDataAll.configs = configs;
				cachedMaserDataAll.costume3ds = costume3ds;
				cachedMaserDataAll.costume3dModels = costume3dModels;
				cachedMaserDataAll.costume3dModelNotAvailablePatterns = costume3dModelNotAvailablePatterns;
				cachedMaserDataAll.defaultAccessoryCostume3dModels = defaultAccessoryCostume3dModels;
				cachedMaserDataAll.defaultAccessoryCostume3dModelsByIdAndUnitType = defaultAccessoryCostume3dModelsByIdAndUnitType;
				cachedMaserDataAll.cardCostume3ds = cardCostume3ds;
				cachedMaserDataAll.costume2ds = costume2ds;
				cachedMaserDataAll.customProfileCollectionResourceUnits = customProfileCollectionResourceUnits;
				cachedMaserDataAll.topics = topics;
				cachedMaserDataAll.ruleSlides = ruleSlides;
				cachedMaserDataAll.liveStages = liveStages;
				cachedMaserDataAll.multiLiveLobbies = multiLiveLobbies;
				cachedMaserDataAll.masterLessons = masterLessons;
				cachedMaserDataAll.masterLessonTableByRarity = masterLessonTableByRarity;
				cachedMaserDataAll.masterLessonRewards = masterLessonRewards;
				cachedMaserDataAll.cardSkillCosts = cardSkillCosts;
				cachedMaserDataAll.cardExchangeResources = cardExchangeResources;
				cachedMaserDataAll.materialExchanges = materialExchanges;
				cachedMaserDataAll.jewelBehaviors = jewelBehaviors;
				cachedMaserDataAll.boostItems = boostItems;
				cachedMaserDataAll.googleAchievements = googleAchievements;
				cachedMaserDataAll.stamps = stamps;
				cachedMaserDataAll.characterRanks = characterRanks;
				cachedMaserDataAll.characterRankTableByCharacterId = characterRankTableByCharacterId;
				cachedMaserDataAll.musicVocals = musicVocals;
				cachedMaserDataAll.musicAchievements = musicAchievements;
				cachedMaserDataAll.musicDanceMembers = musicDanceMembers;
				cachedMaserDataAll.systemLive2ds = systemLive2ds;
				cachedMaserDataAll.bondLive2ds = bondLive2ds;
				cachedMaserDataAll.bondRankUpLive2ds = bondRankUpLive2ds;
				cachedMaserDataAll.normalMissions = normalMissions;
				cachedMaserDataAll.beginnerMissions = beginnerMissions;
				cachedMaserDataAll.beginnerMissionV2s = beginnerMissionV2s;
				cachedMaserDataAll.honorMissions = honorMissions;
				cachedMaserDataAll.liveMissions = liveMissions;
				cachedMaserDataAll.eventMissions = eventMissions;
				cachedMaserDataAll.EventMissionSelectableRewards = eventMissionSelectableRewards;
				cachedMaserDataAll.liveMissionPeriods = liveMissionPeriods;
				cachedMaserDataAll.penlights = penlights;
				cachedMaserDataAll.penlightColors = penlightColors;
				cachedMaserDataAll.areaPlaylists = areaPlaylists;
				cachedMaserDataAll.tips = tips;
				cachedMaserDataAll.gachaCeilItems = gachaCeilItems;
				cachedMaserDataAll.gachaCeilExchangeSummaries = gachaCeilExchangeSummaries;
				cachedMaserDataAll.playerRankRewards = playerRankRewards;
				cachedMaserDataAll.characterProfiles = characterProfiles;
				cachedMaserDataAll.honors = honors;
				cachedMaserDataAll.honorGroups = honorGroups;
				cachedMaserDataAll.challengeLives = challengeLives;
				cachedMaserDataAll.challengeLiveDecks = challengeLiveDecks;
				cachedMaserDataAll.challengeLiveStages = challengeLiveStages;
				cachedMaserDataAll.challengeLiveStageExs = challengeLiveStageExs;
				cachedMaserDataAll.challengeLiveHighScoreRewards = challengeLiveHighScoreRewards;
				cachedMaserDataAll.challengeLiveCharacters = challengeLiveCharacters;
				cachedMaserDataAll.challengeLivePlayDayRewardPeriods = challengeLivePlayDayRewardPeriods;
				cachedMaserDataAll.virtualLiveCheerMessages = virtualLiveCheerMessages;
				cachedMaserDataAll.virtualLiveCheerMessageDisplayLimits = virtualLiveCheerMessageDisplayLimits;
				cachedMaserDataAll.panelMissionCampaigns = panelMissionCampaigns;
				cachedMaserDataAll.wordings = wordings;
				cachedMaserDataAll.avatarAccessories = avatarAccessories;
				cachedMaserDataAll.avatarCostumes = avatarCostumes;
				cachedMaserDataAll.avatarMotions = avatarMotions;
				cachedMaserDataAll.avatarSkinColors = avatarSkinColors;
				cachedMaserDataAll.avatarCoordinates = avatarCoordinates;
				cachedMaserDataAll.virtualShops = virtualShops;
				cachedMaserDataAll.virtualShopItems = virtualShopItems;
				cachedMaserDataAll.virtualItems = virtualItems;
				cachedMaserDataAll.gameCharacterUnits = gameCharacterUnits;
				cachedMaserDataAll.ngWordsArray = ngWordsArray;
				cachedMaserDataAll.gameCharacterUnitById = gameCharacterUnitById;
				cachedMaserDataAll.gameCharacterUnitsCorrespondenceTableForGameCharacterId = gameCharacterUnitsCorrespondenceTableForGameCharacterId;
				cachedMaserDataAll.gameCharacterUnitsCorrespondenceTableForUnitType = gameCharacterUnitsCorrespondenceTableForUnitType;
				cachedMaserDataAll.character3ds = character3ds;
				cachedMaserDataAll.billingShopItems = billingShopItems;
				cachedMaserDataAll.billingShopItemGroups = billingShopItemGroups;
				cachedMaserDataAll.billingShopItemExchangeCosts = billingShopItemExchangeCosts;
				cachedMaserDataAll.billingProducts = billingProducts;
				cachedMaserDataAll.colorfulPasses = colorfulPasses;
				cachedMaserDataAll.colorfulPassV2s = colorfulPassV2s;
				cachedMaserDataAll.liveMissionPasses = liveMissionPasses;
				cachedMaserDataAll.loginBonuses = loginBonuses;
				cachedMaserDataAll.beginnerLoginBonuses = beginnerLoginBonuses;
				cachedMaserDataAll.beginnerLoginBonusSummaries = beginnerLoginBonusSummaries;
				cachedMaserDataAll.limitedLoginBonuses = limitedLoginBonuses;
				cachedMaserDataAll.loginBonusLive2ds = loginBonusLive2ds;
				cachedMaserDataAll.gachaTickets = gachaTickets;
				cachedMaserDataAll.facilities = facilities;
				cachedMaserDataAll.boosts = boosts;
				cachedMaserDataAll.episodeCharacters = episodeCharacters;
				cachedMaserDataAll.episodeBackgroundMusics = episodeBackgroundMusics;
				cachedMaserDataAll.episodeMusicVideoCostumes = episodeMusicVideoCostumes;
				cachedMaserDataAll.events = events;
				cachedMaserDataAll.eventMusics = eventMusics;
				cachedMaserDataAll.eventDeckBonuses = eventDeckBonuses;
				cachedMaserDataAll.eventCorrespondenceTableForEventDeckBonuses = eventCorrespondenceTableForEventDeckBonuses;
				cachedMaserDataAll.eventShuffleUnitBonuses = eventShuffleUnitBonuses;
				cachedMaserDataAll.eventCorrespondenceTableForEventShuffleUnitBonuses = eventCorrespondenceTableForEventShuffleUnitBonuses;
				cachedMaserDataAll.eventRarityBonusRates = eventRarityBonusRates;
				cachedMaserDataAll.eventRarityBonusRateCorrespondenceTableForBonusRates = eventRarityBonusRateCorrespondenceTableForBonusRates;
				cachedMaserDataAll.eventItems = eventItems;
				cachedMaserDataAll.eventStories = eventStories;
				cachedMaserDataAll.eventExchangeSummaries = eventExchangeSummaries;
				cachedMaserDataAll.preliminaryTournaments = preliminaryTournaments;
				cachedMaserDataAll.materialExchangeSummaries = materialExchangeSummaries;
				cachedMaserDataAll.homeExchangeButtons = homeExchangeButtons;
				cachedMaserDataAll.eventStoryUnits = eventStoryUnits;
				cachedMaserDataAll.eventCards = eventCards;
				cachedMaserDataAll.eventBreakTimes = eventBreakTimes;
				cachedMaserDataAll.eventBreakTimeMysekaiStaminas = eventBreakTimeMysekaiStaminas;
				cachedMaserDataAll.boostPresents = boostPresents;
				cachedMaserDataAll.boostPresentCosts = boostPresentCosts;
				cachedMaserDataAll.appeals = appeals;
				cachedMaserDataAll.gameCharacterUnit3dMotions = gameCharacterUnit3dMotions;
				cachedMaserDataAll.streamingLiveBGMs = streamingLiveBGMs;
				cachedMaserDataAll.customProfileTextColors = customProfileTextColors;
				cachedMaserDataAll.customProfileResourcesTable = customProfileResourcesTable;
				cachedMaserDataAll.customProfileCharacterIconResources = customProfileCharacterIconResources;
				cachedMaserDataAll.customProfileMaterialResources = customProfileMaterialResources;
				cachedMaserDataAll.customProfileUserInterfaceIconResources = customProfileUserInterfaceIconResources;
				cachedMaserDataAll.customProfileMemberResourceExcludeCards = customProfileMemberResourceExcludeCards;
				cachedMaserDataAll.customProfileTextFonts = customProfileTextFonts;
				cachedMaserDataAll.customProfileGachas = customProfileGachas;
				cachedMaserDataAll.customProfileGachaShops = customProfileGachaShops;
				cachedMaserDataAll.collectionShopTabs = collectionShopTabs;
				cachedMaserDataAll.streamingLiveTickets = streamingLiveTickets;
				cachedMaserDataAll.bondsHonorWords = bondsHonorWords;
				cachedMaserDataAll.honorBackgrounds = honorBackgrounds;
				cachedMaserDataAll.honorWords = honorWords;
				cachedMaserDataAll.friendInvitationCampaigns = friendInvitationCampaigns;
				cachedMaserDataAll.bondsHonors = bondsHonors;
				cachedMaserDataAll.specialSeasons = specialSeasons;
				cachedMaserDataAll.specialSeasonAreas = specialSeasonAreas;
				cachedMaserDataAll.virtualBoothShops = virtualBoothShops;
				cachedMaserDataAll.ingameNoteJudgeTechnicalScores = ingameNoteJudgeTechnicalScores;
				cachedMaserDataAll.clientConfigs = clientConfigs;
				cachedMaserDataAll.rankMatchPenalty = rankMatchPenalty;
				cachedMaserDataAll.rankMatchPlacement = rankMatchPlacement;
				cachedMaserDataAll.rankMatchBonusPointCondition = rankMatchBonusPointCondition;
				cachedMaserDataAll.rankMatchTier = rankMatchTier;
				cachedMaserDataAll.rankMatchGrade = rankMatchGrade;
				cachedMaserDataAll.rankMatchClass = rankMatchClass;
				cachedMaserDataAll.rankMatchSeason = rankMatchSeason;
				cachedMaserDataAll.rankMatchTierBonusPoints = rankMatchTierBonusPoints;
				cachedMaserDataAll.virtualLivePamphlets = virtualLivePamphlets;
				cachedMaserDataAll.rankMatchSeasonTierMusicPlayLevels = rankMatchSeasonTierMusicPlayLevels;
				cachedMaserDataAll.musicAssetVariants = musicAssetVariants;
				cachedMaserDataAll.musicCategories = musicCategories;
				cachedMaserDataAll.musicOriginals = musicOriginals;
				cachedMaserDataAll.limitedTitleScreens = limitedTitleScreens;
				cachedMaserDataAll.characterMissionV2Map = characterMissionV2Map;
				cachedMaserDataAll.characterMissionV2ExMap = characterMissionV2ExMap;
				cachedMaserDataAll.characterMissionV2ParameterGroupMap = characterMissionV2ParameterGroupMap;
				cachedMaserDataAll.characterMissionV2AreaItemMap = characterMissionV2AreaItemMap;
				cachedMaserDataAll.paidVirtualLiveMap = paidVirtualLiveMap;
				cachedMaserDataAll.streamingLiveArchives = streamingLiveArchives;
				cachedMaserDataAll.paidVirtualLiveShopItems = paidVirtualLiveShopItems;
				cachedMaserDataAll.streamingLiveCategory = streamingLiveCategory;
				cachedMaserDataAll.paidVirtualLiveShopItemGroups = paidVirtualLiveShopItemGroups;
				cachedMaserDataAll.limitedTimeMusics = limitedTimeMusics;
				cachedMaserDataAll.worldBloomChapterRankingRewardRanges = worldBloomChapterRankingRewardRanges;
				cachedMaserDataAll.virtualItemRelations = virtualItemRelations;
				cachedMaserDataAll.virtualLiveCheerMessageRelations = virtualLiveCheerMessageRelations;
				cachedMaserDataAll.worldBlooms = worldBlooms;
				cachedMaserDataAll.another3dmvCutIns = another3dmvCutIns;
				cachedMaserDataAll.worldBloomSupportDeckBonuses = worldBloomSupportDeckBonuses;
				cachedMaserDataAll.cardExtras = cardExtras;
				cachedMaserDataAll.subGameCharacters = subGameCharacters;
				cachedMaserDataAll.musicSoundTracks = musicSoundTracks;
				cachedMaserDataAll.musicSoundTrackCategories = musicSoundTrackCategories;
				cachedMaserDataAll.adRewards = adRewards;
				cachedMaserDataAll.characterArchiveVoices = characterArchiveVoices;
				cachedMaserDataAll.characterArchiveVoiceTags = characterArchiveVoiceTags;
				cachedMaserDataAll.billingShopTabParents = billingShopTabParents;
				cachedMaserDataAll.billingShopTabChildren = billingShopTabChildren;
				cachedMaserDataAll.liveClearVoices = liveClearVoices;
				cachedMaserDataAll.materialAutoExchangeMusicVocals = materialAutoExchangeMusicVocals;
				cachedMaserDataAll.areaSpiritWorldTrees = areaSpiritWorldTrees;
				cachedMaserDataAll.areaDecorations = areaDecorations;
				cachedMaserDataAll.storyMissions = storyMissions;
				cachedMaserDataAll.serialCodeCampaigns = serialCodeCampaigns;
				cachedMaserDataAll.serialCodeItems = serialCodeItems;
				cachedMaserDataAll.virtualShopItemFirstPurchaseBonuses = virtualShopItemFirstPurchaseBonuses;
				cachedMaserDataAll.subGameCharacterPenlightColors = subGameCharacterPenlightColors;
				cachedMaserDataAll.characterArchiveMysekaiCharacterTalkGroups = characterArchiveMysekaiCharacterTalkGroups;
				cachedMaserDataAll.worldBloomSupportDeckUnitEventLimitedBonuses = worldBloomSupportDeckUnitEventLimitedBonuses;
				cachedMaserDataAll.characterArchiveMysekaiCharacterTalkGroupTags = characterArchiveMysekaiCharacterTalkGroupTags;
				cachedMaserDataAll.birthdayParties = birthdayParties;
				cachedMaserDataAll.birthdayPartyDeliveryRewards = birthdayPartyDeliveryRewards;
				cachedMaserDataAll.birthdayPartyDeliveryTotalRewards = birthdayPartyDeliveryTotalRewards;
				cachedMaserDataAll.birthdayPartyDeliveryPointBonuses = birthdayPartyDeliveryPointBonuses;
				cachedMaserDataAll.birthdayPartyMysekaiFixtures = birthdayPartyMysekaiFixtures;
				cachedMaserDataAll.birthdayPartyScenarios = birthdayPartyScenarios;
				cachedMaserDataAll.playerFrames = playerFrames;
				cachedMaserDataAll.playerFrameGroups = playerFrameGroups;
				cachedMaserDataAll.playerFrameParts = playerFrameParts;
				cachedMaserDataAll.worldBloomCostume2ds = worldBloomCostume2ds;
				cachedMaserDataAll.oneTimeBehaviors = oneTimeBehaviors;
				cachedMaserDataAll.eventHonorBonuses = eventHonorBonuses;
				cachedMaserDataAll.eventSkillScoreUpLimits = eventSkillScoreUpLimits;
				cachedMaserDataAll.eventCardBonusLimits = eventCardBonusLimits;
				cachedMaserDataAll.eventMysekaiFixtureGameCharacterPerformanceBonusLimits = eventMysekaiFixtureGameCharacterPerformanceBonusLimits;
				cachedMaserDataAll.eventTotalPowerLimits = eventTotalPowerLimits;
				cachedMaserDataAll.virtualLiveGroups = virtualLiveGroups;
				cachedMaserDataAll.virtualLiveTransitionItems = virtualLiveTransitionItems;
				cachedMaserDataAll.collaborationModes = collaborationModes;
				cachedMaserDataAll.customMusicScoreTags = customMusicScoreTags;
				cachedMaserDataAll.customMusicScoreDifficultyPlayLevels = customMusicScoreDifficultyPlayLevels;
				cachedMaserDataAll.customMusicScoreOfficialCreatorProfiles = customMusicScoreOfficialCreatorProfiles;
				cachedMaserDataAll.customMusicScoreOfficialCreators = customMusicScoreOfficialCreators;
				cachedMaserDataAll.mysekaiSystemFixtures = mysekaiSystemFixtures;
				cachedMaserDataAll.mysekaiSystemFixtureTypeIcons = mysekaiSystemFixtureTypeIcons;
				cachedMaserDataAll.mysekaiFixtures = mysekaiFixtures;
				cachedMaserDataAll.mysekaiCustomFixtures = mysekaiCustomFixtures;
				cachedMaserDataAll.mysekaiFixturePlants = mysekaiFixturePlants;
				cachedMaserDataAll.mysekaiFixtureTags = mysekaiFixtureTags;
				cachedMaserDataAll.mysekaiFixtureTagGroups = mysekaiFixtureTagGroups;
				cachedMaserDataAll.mysekaiFixtureTabViews = mysekaiFixtureTabViews;
				cachedMaserDataAll.mysekaiFixtureMainGenres = mysekaiFixtureMainGenres;
				cachedMaserDataAll.mysekaiFixtureSubGenres = mysekaiFixtureSubGenres;
				cachedMaserDataAll.mysekaiFixturePlayerTimelines = mysekaiFixturePlayerTimelines;
				cachedMaserDataAll.mysekaiSiteMysekaiPhenomenaSounds = mysekaiSiteMysekaiPhenomenaSounds;
				cachedMaserDataAll.mysekaiCharacterTalkTweetAfterEditHousingLayouts = mysekaiCharacterTalkTweetAfterEditHousingLayouts;
				cachedMaserDataAll.mysekaiItemTabs = mysekaiItemTabs;
				cachedMaserDataAll.mysekaiMaterialTabs = mysekaiMaterialTabs;
				cachedMaserDataAll.mysekaiToolTabs = mysekaiToolTabs;
				cachedMaserDataAll.mysekaiMaterials = mysekaiMaterials;
				cachedMaserDataAll.mysekaiSites = mysekaiSites;
				cachedMaserDataAll.mysekaiSiteLevels = mysekaiSiteLevels;
				cachedMaserDataAll.mysekaiSiteGroups = mysekaiSiteGroups;
				cachedMaserDataAll.mysekaiSiteLayouts = mysekaiSiteLayouts;
				cachedMaserDataAll.mysekaiSiteBgms = mysekaiSiteBgms;
				cachedMaserDataAll.mysekaiPhenomenas = mysekaiPhenomenas;
				cachedMaserDataAll.mysekaiPhenomenaBackgroundColors = mysekaiPhenomenaBackgroundColors;
				cachedMaserDataAll.mysekaiPhenomenaGroups = mysekaiPhenomenaGroups;
				cachedMaserDataAll.mysekaiPhenomenaBgms = mysekaiPhenomenaBgms;
				cachedMaserDataAll.mysekaiFixturePutSounds = mysekaiFixturePutSounds;
				cachedMaserDataAll.mysekaiRefreshTimePeriods = mysekaiRefreshTimePeriods;
				cachedMaserDataAll.mysekaiReleaseConditionIcons = mysekaiReleaseConditionIcons;
				cachedMaserDataAll.mysekaiRankReleases = mysekaiRankReleases;
				cachedMaserDataAll.mysekaiFixturePutLimitLevels = mysekaiFixturePutLimitLevels;
				cachedMaserDataAll.mysekaiSiteHarvestFixtures = mysekaiSiteHarvestFixtures;
				cachedMaserDataAll.mysekaiSiteBulkHarvests = mysekaiSiteBulkHarvests;
				cachedMaserDataAll.mysekaiSiteBulkHarvestTargets = mysekaiSiteBulkHarvestTargets;
				cachedMaserDataAll.mysekaiSiteBulkHarvestTargetGroups = mysekaiSiteBulkHarvestTargetGroups;
				cachedMaserDataAll.mysekaiShops = mysekaiShops;
				cachedMaserDataAll.mysekaiShopCosts = mysekaiShopCosts;
				cachedMaserDataAll.mysekaiStaminas = mysekaiStaminas;
				cachedMaserDataAll.mysekaiStaminaRecovery = mysekaiStaminaRecovery;
				cachedMaserDataAll.mysekaiCharacterTalks = mysekaiCharacterTalks;
				cachedMaserDataAll.mysekaiTutorialTalks = mysekaiTutorialTalks;
				cachedMaserDataAll.mysekaiTutorialCutScenes = mysekaiTutorialCutScenes;
				cachedMaserDataAll.mysekaiTutorialMysekaiCharacterTalkFixtureUniques = mysekaiTutorialMysekaiCharacterTalkFixtureUniques;
				cachedMaserDataAll.mysekaiCutScenes = mysekaiCutScenes;
				cachedMaserDataAll.mysekaiCharacterTalkTogetherCommunications = mysekaiCharacterTalkTogetherCommunications;
				cachedMaserDataAll.mysekaiCharacterTalkMotions = mysekaiCharacterTalkMotions;
				cachedMaserDataAll.mysekaiCharacterTalkNoTalkMysekaiFixtureActions = mysekaiCharacterTalkNoTalkMysekaiFixtureActions;
				cachedMaserDataAll.mysekaiCharacterTalkActionPoints = mysekaiCharacterTalkActionPoints;
				cachedMaserDataAll.mysekaiCharacterTalkTweets = mysekaiCharacterTalkTweets;
				cachedMaserDataAll.mysekaiCharacterTalkTweetGreetings = mysekaiCharacterTalkTweetGreetings;
				cachedMaserDataAll.mysekaiPhenomenaTimePeriodTypeIntValues = mysekaiPhenomenaTimePeriodTypeIntValues;
				cachedMaserDataAll.mysekaiCharacterTalkTweetGreetingConditions = mysekaiCharacterTalkTweetGreetingConditions;
				cachedMaserDataAll.mysekaiCharacterTalkTweetWithoutRelatedTalks = mysekaiCharacterTalkTweetWithoutRelatedTalks;
				cachedMaserDataAll.mysekaiCharacterTalkTweetHousingRoomSiteEntries = mysekaiCharacterTalkTweetHousingRoomSiteEntries;
				cachedMaserDataAll.mysekaiCharacterTalkConditions = mysekaiCharacterTalkConditions;
				cachedMaserDataAll.mysekaiCharacterTalkConditionGroups = mysekaiCharacterTalkConditionGroups;
				cachedMaserDataAll.mysekaiCharacterTalkFixtureCommonTweetGroups = mysekaiCharacterTalkFixtureCommonTweetGroups;
				cachedMaserDataAll.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;
				cachedMaserDataAll.mysekaiCharacterTalkFixtureCommons = mysekaiCharacterTalkFixtureCommons;
				cachedMaserDataAll.mysekaiCharacterTalkFixtureTimeline = mysekaiCharacterTalkFixtureTimeline;
				cachedMaserDataAll.mysekaiCharacterTalkSomeCharacterTalks = mysekaiCharacterTalkSomeCharacterTalks;
				cachedMaserDataAll.mysekaiCharacterTalkPreActions = mysekaiCharacterTalkPreActions;
				cachedMaserDataAll.mysekaiCharacterTalkTerms = mysekaiCharacterTalkTerms;
				cachedMaserDataAll.mysekaiFixtureTogetherCommunications = mysekaiFixtureTogetherCommunications;
				cachedMaserDataAll.mysekaiPhotoGameCharacterUnitCalls = mysekaiPhotoGameCharacterUnitCalls;
				cachedMaserDataAll.mysekaiBlueprints = mysekaiBlueprints;
				cachedMaserDataAll.mysekaiBlueprintTerms = mysekaiBlueprintTerms;
				cachedMaserDataAll.mysekaiBlueprintMysekaiMaterialCosts = mysekaiBlueprintMysekaiMaterialCosts;
				cachedMaserDataAll.mysekaiBlueprintTermMysekaiMaterialCosts = mysekaiBlueprintTermMysekaiMaterialCosts;
				cachedMaserDataAll.penlightUnits = penlightUnits;
				cachedMaserDataAll.mysekaiGameCharacterUnitGroups = mysekaiGameCharacterUnitGroups;
				cachedMaserDataAll.mysekaiTools = mysekaiTools;
				cachedMaserDataAll.mysekaiItems = mysekaiItems;
				cachedMaserDataAll.mysekaiGates = mysekaiGates;
				cachedMaserDataAll.mysekaiGateLevels = mysekaiGateLevels;
				cachedMaserDataAll.mysekaiGateMaterialGroups = mysekaiGateMaterialGroups;
				cachedMaserDataAll.mysekaiGateCharacterVisitCountRates = mysekaiGateCharacterVisitCountRates;
				cachedMaserDataAll.mysekaiGateCharacterLotteries = mysekaiGateCharacterLotteries;
				cachedMaserDataAll.mysekaiGateSkins = mysekaiGateSkins;
				cachedMaserDataAll.mysekaiGateCommonSkins = mysekaiGateCommonSkins;
				cachedMaserDataAll.mysekaiGateUnitSkins = mysekaiGateUnitSkins;
				cachedMaserDataAll.mysekaiGateRefreshSchedules = mysekaiGateRefreshSchedules;
				cachedMaserDataAll.mysekaiRanks = mysekaiRanks;
				cachedMaserDataAll.mysekaiMusicRecords = mysekaiMusicRecords;
				cachedMaserDataAll.mysekaiMaterialGameCharacterRelations = mysekaiMaterialGameCharacterRelations;
				cachedMaserDataAll.mysekaiBlueprintMysekaiCanvasRelations = mysekaiBlueprintMysekaiCanvasRelations;
				cachedMaserDataAll.cardMysekaiCanvasBonuses = cardMysekaiCanvasBonuses;
				cachedMaserDataAll.mysekaiFixtureOnlyDisassembleMaterials = mysekaiFixtureOnlyDisassembleMaterials;
				cachedMaserDataAll.mysekaiRecycleResources = mysekaiRecycleResources;
				cachedMaserDataAll.mysekaiSiteHousingPresetGroups = mysekaiSiteHousingPresetGroups;
				cachedMaserDataAll.mysekaiSiteHousingPreset = mysekaiSiteHousingPreset;
				cachedMaserDataAll.mysekaiSiteHousingLayoutUnavailableZones = mysekaiSiteHousingLayoutUnavailableZones;
				cachedMaserDataAll.mysekaiConvertItems = mysekaiConvertItems;
				cachedMaserDataAll.mysekaiConvertItemTabs = mysekaiConvertItemTabs;
				cachedMaserDataAll.mysekaiConvertItemObtainMysekaiBlueprints = mysekaiConvertItemObtainMysekaiBlueprints;
				cachedMaserDataAll.mysekaiConvertItemObtainMysekaiMusicRecords = mysekaiConvertItemObtainMysekaiMusicRecords;
				cachedMaserDataAll.mysekaiConvertItemObtainMysekaiBlueprintChoices = mysekaiConvertItemObtainMysekaiBlueprintChoices;
				cachedMaserDataAll.mysekaiConvertFixtureLevelReleases = mysekaiConvertFixtureLevelReleases;
				cachedMaserDataAll.mysekaiConvertFixtureSlot = mysekaiConvertFixtureSlot;
				cachedMaserDataAll.mysekaiMusicRecordCategories = mysekaiMusicRecordCategories;
				cachedMaserDataAll.mysekaiMaterialPossessions = mysekaiMaterialPossessions;
				cachedMaserDataAll.mysekaiFixturePossessions = mysekaiFixturePossessions;
				cachedMaserDataAll.mysekaiPhotoDecorations = mysekaiPhotoDecorations;
				cachedMaserDataAll.mysekaiPhotoEffects = mysekaiPhotoEffects;
				cachedMaserDataAll.mysekaiNormalMissionSheets = mysekaiNormalMissionSheets;
				cachedMaserDataAll.mysekaiNormalMissions = mysekaiNormalMissions;
				cachedMaserDataAll.mysekaiNormalMissionRewards = mysekaiNormalMissionRewards;
				cachedMaserDataAll.mysekaiNormalMissionRewardMysekaiRankObtainedExps = mysekaiNormalMissionRewardMysekaiRankObtainedExps;
				cachedMaserDataAll.mysekaiColorfulpass = mysekaiColorfulpass;
				cachedMaserDataAll.mysekaiMissionPasses = mysekaiMissionPasses;
				cachedMaserDataAll.mysekaiLiveMissionRewardGameCharacters = mysekaiLiveMissionRewardGameCharacters;
				cachedMaserDataAll.mysekaiLiveMissionRewardMysekaiFixtures = mysekaiLiveMissionRewardMysekaiFixtures;
				cachedMaserDataAll.mysekaiFixtureMysekaiFixtureLabelRelations = mysekaiFixtureMysekaiFixtureLabelRelations;
				cachedMaserDataAll.mysekaiFixtureLabels = mysekaiFixtureLabels;
				cachedMaserDataAll.mysekaiBlueprintShops = mysekaiBlueprintShops;
				cachedMaserDataAll.mysekaiSiteFootsteps = mysekaiSiteFootsteps;
				cachedMaserDataAll.mysekaiFixtureFootsteps = mysekaiFixtureFootsteps;
				cachedMaserDataAll.mysekaiTutorialUseResources = mysekaiTutorialUseResources;
				cachedMaserDataAll.mysekaiMissionMysekaiFixtureGroups = mysekaiMissionMysekaiFixtureGroups;
				cachedMaserDataAll.mysekaiReleaseElements = mysekaiReleaseElements;
				cachedMaserDataAll.mysekaiTutorialMysekaiStaminaLimits = mysekaiTutorialMysekaiStaminaLimits;
				cachedMaserDataAll.mysekaiTutorialMysekaiSiteHarvestFixtureGroups = mysekaiTutorialMysekaiSiteHarvestFixtureGroups;
				cachedMaserDataAll.mysekaiRankObtainedExps = mysekaiRankObtainedExps;
				cachedMaserDataAll.mysekaiFixtureGameCharacterGroupPerformanceBonuses = mysekaiFixtureGameCharacterGroupPerformanceBonuses;
				cachedMaserDataAll.mysekaiFixtureGameCharacterPerformanceBonusLimit = mysekaiFixtureGameCharacterPerformanceBonusLimit;
				cachedMaserDataAll.mysekaiFixtureGameCharacterGroups = mysekaiFixtureGameCharacterGroups;
				cachedMaserDataAll.mysekaiHousingExhibitions = mysekaiHousingExhibitions;
				cachedMaserDataAll.mysekaiCharacterTalkSoloActions = mysekaiCharacterTalkSoloActions;
				cachedMaserDataAll.mysekaiFixtureIdleTimelines = mysekaiFixtureIdleTimelines;
				cachedMaserDataAll.mysekaiFixtureCharacter2ds = mysekaiFixtureCharacter2ds;
				cachedMaserDataAll.mysekaiHousingCompetitions = mysekaiHousingCompetitions;
				cachedMaserDataAll.mysekaiHousingCompetitionLotteryHours = mysekaiHousingCompetitionLotteryHours;
				cachedMaserDataAll.mysekaiHousingCompetitionReviewRanks = mysekaiHousingCompetitionReviewRanks;
				cachedMaserDataAll.mysekaiFixtureDisassembleResources = mysekaiFixtureDisassembleResources;
			}
			return cachedMaserDataAll;
		}
	}
}
