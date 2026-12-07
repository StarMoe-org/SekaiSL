using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai
{
	public sealed class SuiteMasterFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.SuiteMaster>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SuiteMasterFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiRankObtainedExps", 0 },
				{ "gameCharacters", 1 },
				{ "outsideCharacters", 2 },
				{ "unitProfiles", 3 },
				{ "actionSets", 4 },
				{ "areas", 5 },
				{ "character2ds", 6 },
				{ "cards", 7 },
				{ "skills", 8 },
				{ "cardEpisodes", 9 },
				{ "cardRarities", 10 },
				{ "cardSupplies", 11 },
				{ "cardSupplyGroups", 12 },
				{ "musics", 13 },
				{ "musicArtists", 14 },
				{ "musicTags", 15 },
				{ "musicCollaborations", 16 },
				{ "musicDifficulties", 17 },
				{ "musicVocals", 18 },
				{ "musicAchievements", 19 },
				{ "musicDanceMembers", 20 },
				{ "musicVideoCharacters", 21 },
				{ "releaseConditions", 22 },
				{ "playLevelScores", 23 },
				{ "shops", 24 },
				{ "shopItems", 25 },
				{ "costume3dShopItems", 26 },
				{ "areaItems", 27 },
				{ "areaItemLevels", 28 },
				{ "materials", 29 },
				{ "ingamePlayLevels", 30 },
				{ "ingameNotes", 31 },
				{ "ingameNoteJudges", 32 },
				{ "ingameCombos", 33 },
				{ "ingameCutins", 34 },
				{ "ingameCutinCharacters", 35 },
				{ "ingameJudgeFrames", 36 },
				{ "gachas", 37 },
				{ "gachaBonuses", 38 },
				{ "gachaBonusPoints", 39 },
				{ "gachaExtras", 40 },
				{ "gachaTabs", 41 },
				{ "gachaBonusItemReceivableRewards", 42 },
				{ "gachaBonusRewardItemGroups", 43 },
				{ "gachaFreebieGroups", 44 },
				{ "gachaCharacterBonuses", 45 },
				{ "rateChoiceGachaWishes", 46 },
				{ "customProfileGachaTabs", 47 },
				{ "giftGachaExchanges", 48 },
				{ "practiceTickets", 49 },
				{ "skillPracticeTickets", 50 },
				{ "levels", 51 },
				{ "unitStoryEpisodeGroups", 52 },
				{ "unitStories", 53 },
				{ "specialStories", 54 },
				{ "configs", 55 },
				{ "costume3ds", 56 },
				{ "costume3dModels", 57 },
				{ "costume3dModelNotAvailablePatterns", 58 },
				{ "costume3dModelDefaultHairs", 59 },
				{ "cardCostume3ds", 60 },
				{ "costume2ds", 61 },
				{ "customProfileCollectionResourceUnits", 62 },
				{ "topics", 63 },
				{ "ruleSlides", 64 },
				{ "liveStages", 65 },
				{ "multiLiveLobbies", 66 },
				{ "masterLessons", 67 },
				{ "masterLessonRewards", 68 },
				{ "cardSkillCosts", 69 },
				{ "cardExchangeResources", 70 },
				{ "materialExchangeSummaries", 71 },
				{ "homeExchangeButtons", 72 },
				{ "jewelBehaviors", 73 },
				{ "boostItems", 74 },
				{ "googleAchievements", 75 },
				{ "stamps", 76 },
				{ "characterRanks", 77 },
				{ "characterMissionTypeOrders", 78 },
				{ "systemLive2ds", 79 },
				{ "normalMissions", 80 },
				{ "beginnerMissions", 81 },
				{ "beginnerMissionV2s", 82 },
				{ "honorMissions", 83 },
				{ "honorMissionTypeOrders", 84 },
				{ "eventMissions", 85 },
				{ "eventMissionSelectableRewards", 86 },
				{ "liveMissions", 87 },
				{ "liveMissionPeriods", 88 },
				{ "penlights", 89 },
				{ "penlightColors", 90 },
				{ "resourceBoxes", 91 },
				{ "areaPlaylists", 92 },
				{ "tips", 93 },
				{ "gachaCeilItems", 94 },
				{ "gachaCeilExchangeSummaries", 95 },
				{ "playerRankRewards", 96 },
				{ "characterProfiles", 97 },
				{ "honors", 98 },
				{ "honorGroups", 99 },
				{ "challengeLives", 100 },
				{ "challengeLiveDecks", 101 },
				{ "challengeLiveStages", 102 },
				{ "challengeLiveStageExs", 103 },
				{ "challengeLiveHighScoreRewards", 104 },
				{ "challengeLiveCharacters", 105 },
				{ "challengeLivePlayDayRewardPeriods", 106 },
				{ "virtualLives", 107 },
				{ "virtualLiveCheerMessages", 108 },
				{ "panelMissionCampaigns", 109 },
				{ "virtualLiveCheerMessageDisplayLimits", 110 },
				{ "gameCharacterUnits", 111 },
				{ "wordings", 112 },
				{ "avatarAccessories", 113 },
				{ "avatarCostumes", 114 },
				{ "avatarMotions", 115 },
				{ "avatarSkinColors", 116 },
				{ "avatarCoordinates", 117 },
				{ "virtualShops", 118 },
				{ "virtualItems", 119 },
				{ "ngWords", 120 },
				{ "character3ds", 121 },
				{ "billingShopItems", 122 },
				{ "billingShopItemGroups", 123 },
				{ "billingShopItemExchangeCosts", 124 },
				{ "billingProducts", 125 },
				{ "colorfulPasses", 126 },
				{ "colorfulPassV2s", 127 },
				{ "liveMissionPasses", 128 },
				{ "loginBonuses", 129 },
				{ "beginnerLoginBonuses", 130 },
				{ "beginnerLoginBonusSummaries", 131 },
				{ "limitedLoginBonuses", 132 },
				{ "loginBonusLive2ds", 133 },
				{ "gachaTickets", 134 },
				{ "facilities", 135 },
				{ "boosts", 136 },
				{ "episodeCharacters", 137 },
				{ "episodeBackgroundMusics", 138 },
				{ "episodeMusicVideoCostumes", 139 },
				{ "events", 140 },
				{ "cheerfulCarnivalSummaries", 141 },
				{ "cheerfulCarnivalTeams", 142 },
				{ "cheerfulCarnivalPartyNames", 143 },
				{ "cheerfulCarnivalCharacterPartyNames", 144 },
				{ "cheerfulCarnivalLiveTeamPointBonuses", 145 },
				{ "cheerfulCarnivalResultRewards", 146 },
				{ "eventDeckBonuses", 147 },
				{ "eventShuffleUnitBonuses", 148 },
				{ "eventRarityBonusRates", 149 },
				{ "eventItems", 150 },
				{ "eventStories", 151 },
				{ "eventExchangeSummaries", 152 },
				{ "preliminaryTournaments", 153 },
				{ "eventStoryUnits", 154 },
				{ "eventCards", 155 },
				{ "eventMusics", 156 },
				{ "eventBreakTimes", 157 },
				{ "eventBreakTimeMysekaiStaminas", 158 },
				{ "boostPresents", 159 },
				{ "boostPresentCosts", 160 },
				{ "appeals", 161 },
				{ "gameCharacterUnit3dMotions", 162 },
				{ "streamingLiveBgms", 163 },
				{ "customProfileTextColors", 164 },
				{ "customProfilePlayerInfoResources", 165 },
				{ "customProfileGeneralBackgroundResources", 166 },
				{ "customProfileStoryBackgroundResources", 167 },
				{ "customProfileCollectionResources", 168 },
				{ "customProfileMemberStandingPictureResources", 169 },
				{ "customProfileShapeResources", 170 },
				{ "customProfileTextFonts", 171 },
				{ "customProfileMemberResourceExcludeCards", 172 },
				{ "customProfileEtcResources", 173 },
				{ "customProfileCharacterIconResources", 174 },
				{ "customProfileMaterialResources", 175 },
				{ "customProfileUserInterfaceIconResources", 176 },
				{ "customProfileGachas", 177 },
				{ "customProfileGachaShops", 178 },
				{ "collectionShopTabs", 179 },
				{ "virtualLiveTickets", 180 },
				{ "bondsHonorWords", 181 },
				{ "honorBackgrounds", 182 },
				{ "honorWords", 183 },
				{ "friendInvitationCampaigns", 184 },
				{ "omikujis", 185 },
				{ "omikujiGroups", 186 },
				{ "omikujiCosts", 187 },
				{ "omikujiRewards", 188 },
				{ "omikujiRates", 189 },
				{ "bondsHonors", 190 },
				{ "specialSeasons", 191 },
				{ "specialSeasonAreas", 192 },
				{ "bonds", 193 },
				{ "bondsRewards", 194 },
				{ "bondsLive2ds", 195 },
				{ "bondsRankUpLive2ds", 196 },
				{ "virtualBoothShops", 197 },
				{ "clientConfigs", 198 },
				{ "ingameNoteJudgeTechnicalScores", 199 },
				{ "rankMatchPenalties", 200 },
				{ "rankMatchPlacements", 201 },
				{ "rankMatchBonusPointConditions", 202 },
				{ "rankMatchTiers", 203 },
				{ "rankMatchGrades", 204 },
				{ "rankMatchClasses", 205 },
				{ "rankMatchSeasons", 206 },
				{ "rankMatchTierBonusPoints", 207 },
				{ "virtualLivePamphlets", 208 },
				{ "musicAssetVariants", 209 },
				{ "musicCategories", 210 },
				{ "musicOriginals", 211 },
				{ "limitedTitleScreens", 212 },
				{ "characterMissionV2s", 213 },
				{ "characterMissionV2ExJsons", 214 },
				{ "characterMissionV2ParameterGroups", 215 },
				{ "characterMissionV2AreaItems", 216 },
				{ "paidVirtualLives", 217 },
				{ "streamingLiveArchives", 218 },
				{ "paidVirtualLiveShopItems", 219 },
				{ "streamingLiveCategory", 220 },
				{ "paidVirtualLiveShopItemGroups", 221 },
				{ "limitedTimeMusics", 222 },
				{ "worldBlooms", 223 },
				{ "virtualItemRelations", 224 },
				{ "virtualLiveCheerMessageRelations", 225 },
				{ "another3dmvCutIns", 226 },
				{ "worldBloomSupportDeckBonuses", 227 },
				{ "worldBloomChapterRankingRewardRanges", 228 },
				{ "cardExtras", 229 },
				{ "subGameCharacters", 230 },
				{ "musicSoundTracks", 231 },
				{ "musicSoundTrackCategories", 232 },
				{ "characterArchiveVoices", 233 },
				{ "characterArchiveVoiceTags", 234 },
				{ "liveClearVoices", 235 },
				{ "adRewards", 236 },
				{ "materialAutoExchangeMusicVocals", 237 },
				{ "areaSpiritWorldTrees", 238 },
				{ "areaDecorations", 239 },
				{ "storyMissions", 240 },
				{ "serialCodeCampaigns", 241 },
				{ "serialCodeItems", 242 },
				{ "billingShopTabParents", 243 },
				{ "billingShopTabChildren", 244 },
				{ "virtualShopItemFirstPurchaseBonuses", 245 },
				{ "subGameCharacterPenlightColors", 246 },
				{ "characterArchiveMysekaiCharacterTalkGroups", 247 },
				{ "worldBloomSupportDeckUnitEventLimitedBonuses", 248 },
				{ "characterArchiveMysekaiCharacterTalkGroupTags", 249 },
				{ "birthdayParties", 250 },
				{ "birthdayPartyDeliveryRewards", 251 },
				{ "birthdayPartyDeliveryTotalRewards", 252 },
				{ "birthdayPartyDeliveryPointBonuses", 253 },
				{ "birthdayPartyMysekaiFixtures", 254 },
				{ "birthdayPartyScenarios", 255 },
				{ "playerFrames", 256 },
				{ "playerFrameGroups", 257 },
				{ "playerFrameParts", 258 },
				{ "worldBloomCostume2ds", 259 },
				{ "oneTimeBehaviors", 260 },
				{ "eventHonorBonuses", 261 },
				{ "eventSkillScoreUpLimits", 262 },
				{ "eventCardBonusLimits", 263 },
				{ "eventMysekaiFixtureGameCharacterPerformanceBonusLimits", 264 },
				{ "eventTotalPowerLimits", 265 },
				{ "virtualLiveGroups", 266 },
				{ "virtualLiveTransitionItems", 267 },
				{ "collaborationModes", 268 },
				{ "customMusicScoreTags", 269 },
				{ "customMusicScoreDifficultyPlayLevels", 270 },
				{ "customMusicScoreOfficialCreatorProfiles", 271 },
				{ "customMusicScoreOfficialCreators", 272 },
				{ "mysekaiSites", 273 },
				{ "mysekaiSiteLevels", 274 },
				{ "mysekaiSiteGroups", 275 },
				{ "mysekaiSiteLayouts", 276 },
				{ "mysekaiMaterials", 277 },
				{ "mysekaiItems", 278 },
				{ "mysekaiTools", 279 },
				{ "mysekaiBlueprints", 280 },
				{ "mysekaiBlueprintTerms", 281 },
				{ "mysekaiGameCharacterUnitGroups", 282 },
				{ "mysekaiReleaseConditionIcons", 283 },
				{ "mysekaiRankReleases", 284 },
				{ "mysekaiFixturePutLimitLevels", 285 },
				{ "mysekaiStaminas", 286 },
				{ "mysekaiStaminaRecovery", 287 },
				{ "mysekaiSiteBgms", 288 },
				{ "mysekaiPhenomenas", 289 },
				{ "mysekaiPhenomenaBackgroundColors", 290 },
				{ "mysekaiPhenomenaGroups", 291 },
				{ "mysekaiPhenomenaBgms", 292 },
				{ "mysekaiFixtures", 293 },
				{ "mysekaiFixturePlayerTimelines", 294 },
				{ "mysekaiSiteMysekaiPhenomenaSounds", 295 },
				{ "mysekaiCharacterTalkTweetAfterEditHousingLayouts", 296 },
				{ "mysekaiFixtureTags", 297 },
				{ "mysekaiFixtureTagGroups", 298 },
				{ "mysekaiFixtureTabViews", 299 },
				{ "mysekaiFixtureMainGenres", 300 },
				{ "mysekaiFixtureSubGenres", 301 },
				{ "mysekaiItemTabs", 302 },
				{ "mysekaiMaterialTabs", 303 },
				{ "mysekaiToolTabs", 304 },
				{ "mysekaiSystemFixtures", 305 },
				{ "mysekaiSystemFixtureTypeIcons", 306 },
				{ "penlightUnits", 307 },
				{ "mysekaiBlueprintMysekaiMaterialCosts", 308 },
				{ "mysekaiBlueprintTermMysekaiMaterialCosts", 309 },
				{ "mysekaiFixturePutSounds", 310 },
				{ "mysekaiSiteHarvestFixtures", 311 },
				{ "mysekaiSiteBulkHarvests", 312 },
				{ "mysekaiSiteBulkHarvestTargets", 313 },
				{ "mysekaiSiteBulkHarvestTargetGroups", 314 },
				{ "mysekaiShops", 315 },
				{ "mysekaiShopCosts", 316 },
				{ "mysekaiCharacterTalks", 317 },
				{ "mysekaiRefreshTimePeriods", 318 },
				{ "mysekaiTutorialTalks", 319 },
				{ "mysekaiTutorialCutScenes", 320 },
				{ "mysekaiTutorialMysekaiCharacterTalkFixtureUniques", 321 },
				{ "mysekaiCharacterTalkMotions", 322 },
				{ "mysekaiCharacterTalkNoTalkMysekaiFixtureActions", 323 },
				{ "mysekaiCutScenes", 324 },
				{ "mysekaiCharacterTalkTogetherCommunications", 325 },
				{ "mysekaiCharacterTalkTweets", 326 },
				{ "mysekaiCharacterTalkTweetGreetings", 327 },
				{ "mysekaiCharacterTalkTweetGreetingConditions", 328 },
				{ "mysekaiPhenomenaTimePeriodTypeIntValues", 329 },
				{ "mysekaiCharacterTalkTweetWithoutRelatedTalks", 330 },
				{ "mysekaiCharacterTalkTweetHousingRoomSiteEntries", 331 },
				{ "mysekaiCharacterTalkConditions", 332 },
				{ "mysekaiCharacterTalkConditionGroups", 333 },
				{ "mysekaiCharacterTalkFixtureCommonTweetGroups", 334 },
				{ "mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups", 335 },
				{ "mysekaiCharacterTalkFixtureCommons", 336 },
				{ "mysekaiCharacterTalkFixtureTimelines", 337 },
				{ "mysekaiCharacterTalkSomeCharacterTalks", 338 },
				{ "mysekaiCharacterTalkPreActions", 339 },
				{ "mysekaiCharacterTalkTerms", 340 },
				{ "mysekaiCharacterTalkFixtureTogetherCommunications", 341 },
				{ "mysekaiPhotoGameCharacterUnitCalls", 342 },
				{ "mysekaiGates", 343 },
				{ "mysekaiGateLevels", 344 },
				{ "mysekaiGateMaterialGroups", 345 },
				{ "mysekaiGateCharacterVisitCountRates", 346 },
				{ "mysekaiGateCharacterLotteries", 347 },
				{ "mysekaiGateSkins", 348 },
				{ "mysekaiGateCommonSkins", 349 },
				{ "mysekaiGateUnitSkins", 350 },
				{ "mysekaiGateRefreshSchedules", 351 },
				{ "mysekaiCustomFixtures", 352 },
				{ "mysekaiFixturePlants", 353 },
				{ "mysekaiRanks", 354 },
				{ "mysekaiMusicRecords", 355 },
				{ "mysekaiMaterialGameCharacterRelations", 356 },
				{ "mysekaiBlueprintMysekaiCanvasRelations", 357 },
				{ "cardMysekaiCanvasBonuses", 358 },
				{ "mysekaiFixtureOnlyDisassembleMaterials", 359 },
				{ "mysekaiRecycleResources", 360 },
				{ "mysekaiSiteHousingPreset", 361 },
				{ "mysekaiSiteHousingLayoutUnavailableZones", 362 },
				{ "mysekaiSiteHousingPresetGroups", 363 },
				{ "mysekaiConvertItems", 364 },
				{ "mysekaiConvertItemTabs", 365 },
				{ "mysekaiConvertItemObtainMysekaiBlueprints", 366 },
				{ "mysekaiConvertItemObtainMysekaiMusicRecords", 367 },
				{ "mysekaiConvertItemObtainMysekaiBlueprintChoices", 368 },
				{ "mysekaiConvertFixtureLevelReleases", 369 },
				{ "mysekaiConvertFixtureSlot", 370 },
				{ "mysekaiMusicRecordCategories", 371 },
				{ "mysekaiFixturePossessions", 372 },
				{ "mysekaiMaterialPossessions", 373 },
				{ "mysekaiPhotoDecorations", 374 },
				{ "mysekaiPhotoEffects", 375 },
				{ "mysekaiNormalMissionSheets", 376 },
				{ "mysekaiNormalMissions", 377 },
				{ "mysekaiNormalMissionRewards", 378 },
				{ "mysekaiNormalMissionRewardMysekaiRankObtainedExps", 379 },
				{ "mysekaiColorfulPass", 380 },
				{ "mysekaiMissionPasses", 381 },
				{ "mysekaiLiveMissionRewardGameCharacters", 382 },
				{ "mysekaiLiveMissionRewardMysekaiFixtures", 383 },
				{ "mysekaiFixtureMysekaiFixtureLabelRelations", 384 },
				{ "mysekaiFixtureLabels", 385 },
				{ "mysekaiBlueprintShops", 386 },
				{ "mysekaiSiteFootsteps", 387 },
				{ "mysekaiFixtureFootsteps", 388 },
				{ "mysekaiCharacterTalkActionPoints", 389 },
				{ "mysekaiTutorialUseResources", 390 },
				{ "mysekaiTutorialMysekaiStaminaLimits", 391 },
				{ "mysekaiTutorialMysekaiSiteHarvestFixtureGroups", 392 },
				{ "mysekaiMissionMysekaiFixtureGroups", 393 },
				{ "mysekaiReleaseElements", 394 },
				{ "mysekaiFixtureGameCharacterGroupPerformanceBonuses", 395 },
				{ "mysekaiFixtureGameCharacterPerformanceBonusLimit", 396 },
				{ "mysekaiFixtureGameCharacterGroups", 397 },
				{ "mysekaiHousingExhibitions", 398 },
				{ "mysekaiCharacterTalkSoloActions", 399 },
				{ "mysekaiFixtureIdleTimelines", 400 },
				{ "mysekaiFixtureCharacter2ds", 401 },
				{ "mysekaiHousingCompetitions", 402 },
				{ "mysekaiHousingCompetitionLotteryHours", 403 },
				{ "mysekaiHousingCompetitionReviewRanks", 404 },
				{ "mysekaiFixtureDisassembleResources", 405 }
			};
			____stringByteKeys = new byte[406][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRankObtainedExps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("outsideCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitProfiles"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("actionSets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skills"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardEpisodes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardRarities"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSupplies"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSupplyGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicArtists"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCollaborations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficulties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDanceMembers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVideoCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playLevelScores"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItemLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingamePlayLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNotes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNoteJudges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCombos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutinCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameJudgeFrames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaExtras"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusItemReceivableRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusRewardItemGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaFreebieGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCharacterBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rateChoiceGachaWishes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("giftGachaExchanges"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dModelDefaultHairs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardCostume3ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCollectionResourceUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("topics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ruleSlides"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveStages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("multiLiveLobbies"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessonRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSkillCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardExchangeResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("homeExchangeButtons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("jewelBehaviors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("googleAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("stamps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRanks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionTypeOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("systemLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("normalMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorMissionTypeOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissionSelectableRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionPeriods"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlights"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaPlaylists"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tips"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessageDisplayLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("wordings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarAccessories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarSkinColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCoordinates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ngWords"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalTeams"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalPartyNames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalCharacterPartyNames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalLiveTeamPointBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalResultRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventDeckBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventShuffleUnitBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventRarityBonusRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventExchangeSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("preliminaryTournaments"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStoryUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimeMysekaiStaminas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostPresents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostPresentCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("appeals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnit3dMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileTextColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfilePlayerInfoResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGeneralBackgroundResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileStoryBackgroundResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCollectionResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileMemberStandingPictureResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileShapeResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileTextFonts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileMemberResourceExcludeCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileEtcResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCharacterIconResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileMaterialResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileUserInterfaceIconResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("collectionShopTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorBackgrounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendInvitationCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujis"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasonAreas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bonds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsRankUpLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualBoothShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("clientConfigs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNoteJudgeTechnicalScores"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchPenalties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchPlacements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchBonusPointConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTiers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchGrades"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchClasses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTierBonusPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePamphlets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAssetVariants"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicOriginals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedTitleScreens"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2ExJsons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2ParameterGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2AreaItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveArchives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopItemGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedTimeMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBlooms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItemRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessageRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("another3dmvCutIns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomSupportDeckBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomChapterRankingRewardRanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardExtras"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("subGameCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicSoundTracks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicSoundTrackCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveVoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveVoiceTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveClearVoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("adRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialAutoExchangeMusicVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaSpiritWorldTrees"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaDecorations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("storyMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopTabParents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopTabChildren"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTools"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTerms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGameCharacterUnitGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiReleaseConditionIcons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRankReleases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePutLimitLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminaRecovery"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaBackgroundColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePlayerTimelines"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteMysekaiPhenomenaSounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetAfterEditHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTagGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTabViews"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureMainGenres"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureSubGenres"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiItemTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiToolTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSystemFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSystemFixtureTypeIcons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintMysekaiMaterialCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTermMysekaiMaterialCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePutSounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvests"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvestTargets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvestTargetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiShopCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRefreshTimePeriods"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialCutScenes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiCharacterTalkFixtureUniques"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkNoTalkMysekaiFixtureActions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCutScenes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTogetherCommunications"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetingConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaTimePeriodTypeIntValues"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateMaterialGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCharacterVisitCountRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCharacterLotteries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCommonSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateUnitSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateRefreshSchedules"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePlants"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRanks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMusicRecords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialGameCharacterRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintMysekaiCanvasRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardMysekaiCanvasBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureOnlyDisassembleMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRecycleResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingPreset"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingLayoutUnavailableZones"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingPresetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiBlueprints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiMusicRecords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiBlueprintChoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertFixtureLevelReleases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertFixtureSlot"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMusicRecordCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePossessions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialPossessions"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkActionPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialUseResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiStaminaLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiSiteHarvestFixtureGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMissionMysekaiFixtureGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiReleaseElements"),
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

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.SuiteMaster value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 406) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRankObtainedExp[]>().Serialize(ref bytes, num, value.mysekaiRankObtainedExps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacter[]>().Serialize(ref bytes, num, value.gameCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOutsideCharacter[]>().Serialize(ref bytes, num, value.outsideCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitProfile[]>().Serialize(ref bytes, num, value.unitProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterActionSet[]>().Serialize(ref bytes, num, value.actionSets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterArea[]>().Serialize(ref bytes, num, value.areas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacter2D[]>().Serialize(ref bytes, num, value.character2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCard[]>().Serialize(ref bytes, num, value.cards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkill[]>().Serialize(ref bytes, num, value.skills, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardEpisode[]>().Serialize(ref bytes, num, value.cardEpisodes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardRarity[]>().Serialize(ref bytes, num, value.cardRarities, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCardSupply[]>().Serialize(ref bytes, num, value.cardSupplies, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCardSupplyGroup[]>().Serialize(ref bytes, num, value.cardSupplyGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusic[]>().Serialize(ref bytes, num, value.musics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicArtist[]>().Serialize(ref bytes, num, value.musicArtists, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicTag[]>().Serialize(ref bytes, num, value.musicTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicCollaboration[]>().Serialize(ref bytes, num, value.musicCollaborations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicDifficulty[]>().Serialize(ref bytes, num, value.musicDifficulties, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVocal[]>().Serialize(ref bytes, num, value.musicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAchievement[]>().Serialize(ref bytes, num, value.musicAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicDanceMembers[]>().Serialize(ref bytes, num, value.musicDanceMembers, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVideoCharacter[]>().Serialize(ref bytes, num, value.musicVideoCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterReleaseCondition[]>().Serialize(ref bytes, num, value.releaseConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPlayLevelScore[]>().Serialize(ref bytes, num, value.playLevelScores, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterShop[]>().Serialize(ref bytes, num, value.shops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterShopItem[]>().Serialize(ref bytes, num, value.shopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3DShopItem[]>().Serialize(ref bytes, num, value.costume3dShopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaItem[]>().Serialize(ref bytes, num, value.areaItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaItemLevel[]>().Serialize(ref bytes, num, value.areaItemLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[29]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterial[]>().Serialize(ref bytes, num, value.materials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[30]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngamePlayLevels[]>().Serialize(ref bytes, num, value.ingamePlayLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[31]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameNotes[]>().Serialize(ref bytes, num, value.ingameNotes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[32]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameNoteJudges[]>().Serialize(ref bytes, num, value.ingameNoteJudges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[33]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameCombos[]>().Serialize(ref bytes, num, value.ingameCombos, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[34]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameCutins[]>().Serialize(ref bytes, num, value.ingameCutins, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[35]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameCutinCharacters[]>().Serialize(ref bytes, num, value.ingameCutinCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[36]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameJudgeFrame[]>().Serialize(ref bytes, num, value.ingameJudgeFrames, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[37]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGacha[]>().Serialize(ref bytes, num, value.gachas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[38]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaBonus[]>().Serialize(ref bytes, num, value.gachaBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[39]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaBonusPoint[]>().Serialize(ref bytes, num, value.gachaBonusPoints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[40]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaExtra[]>().Serialize(ref bytes, num, value.gachaExtras, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[41]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaTabParent[]>().Serialize(ref bytes, num, value.gachaTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[42]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup[]>().Serialize(ref bytes, num, value.gachaBonusItemReceivableRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[43]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGachaBonusRewardItemGroup[]>().Serialize(ref bytes, num, value.gachaBonusRewardItemGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[44]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaFreebieGroup[]>().Serialize(ref bytes, num, value.gachaFreebieGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[45]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCharacterBonus[]>().Serialize(ref bytes, num, value.gachaCharacterBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[46]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterRateChoiceGachaWish[]>().Serialize(ref bytes, num, value.rateChoiceGachaWishes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[47]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCustomProfileGachaTabParent[]>().Serialize(ref bytes, num, value.customProfileGachaTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[48]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGiftGachaExchange[]>().Serialize(ref bytes, num, value.giftGachaExchanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[49]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPracticeTicket[]>().Serialize(ref bytes, num, value.practiceTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[50]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkillPracticeTicket[]>().Serialize(ref bytes, num, value.skillPracticeTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[51]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLevel[]>().Serialize(ref bytes, num, value.levels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[52]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitStoryEpisodeGroup[]>().Serialize(ref bytes, num, value.unitStoryEpisodeGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[53]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitStory[]>().Serialize(ref bytes, num, value.unitStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[54]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialStory[]>().Serialize(ref bytes, num, value.specialStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[55]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterConfig[]>().Serialize(ref bytes, num, value.configs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[56]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3D[]>().Serialize(ref bytes, num, value.costume3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[57]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3DModel[]>().Serialize(ref bytes, num, value.costume3dModels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[58]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[]>().Serialize(ref bytes, num, value.costume3dModelNotAvailablePatterns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[59]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelDefaultHair[]>().Serialize(ref bytes, num, value.costume3dModelDefaultHairs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[60]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardCostume3D[]>().Serialize(ref bytes, num, value.cardCostume3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[61]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume2d[]>().Serialize(ref bytes, num, value.costume2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[62]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit[]>().Serialize(ref bytes, num, value.customProfileCollectionResourceUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[63]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTopic[]>().Serialize(ref bytes, num, value.topics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[64]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRuleSlide[]>().Serialize(ref bytes, num, value.ruleSlides, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[65]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLiveStage[]>().Serialize(ref bytes, num, value.liveStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[66]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMultiLiveLobby[]>().Serialize(ref bytes, num, value.multiLiveLobbies, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[67]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLesson[]>().Serialize(ref bytes, num, value.masterLessons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[68]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLessonReward[]>().Serialize(ref bytes, num, value.masterLessonRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[69]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardSkillCost[]>().Serialize(ref bytes, num, value.cardSkillCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[70]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExchangeResource[]>().Serialize(ref bytes, num, value.cardExchangeResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[71]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>>().Serialize(ref bytes, num, value.materialExchangeSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[72]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHomeExchangeButton[]>().Serialize(ref bytes, num, value.homeExchangeButtons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[73]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterJewelBehavior[]>().Serialize(ref bytes, num, value.jewelBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[74]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBoostItem[]>().Serialize(ref bytes, num, value.boostItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[75]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGoogleAchievement[]>().Serialize(ref bytes, num, value.googleAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[76]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStamp[]>().Serialize(ref bytes, num, value.stamps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[77]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterRank[]>().Serialize(ref bytes, num, value.characterRanks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[78]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[79]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSystemLive2D[]>().Serialize(ref bytes, num, value.systemLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[80]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterNormalMission[]>().Serialize(ref bytes, num, value.normalMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[81]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBeginnerMission[]>().Serialize(ref bytes, num, value.beginnerMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[82]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBeginnerMissionV2[]>().Serialize(ref bytes, num, value.beginnerMissionV2s, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[83]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonorMission[]>().Serialize(ref bytes, num, value.honorMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[84]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonorMissionTypeOrder[]>().Serialize(ref bytes, num, value.honorMissionTypeOrders, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[85]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventMission[]>().Serialize(ref bytes, num, value.eventMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[86]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventMissionSelectableReward[]>().Serialize(ref bytes, num, value.EventMissionSelectableRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[87]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLiveMission[]>().Serialize(ref bytes, num, value.liveMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[88]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLiveMissionPeriod[]>().Serialize(ref bytes, num, value.liveMissionPeriods, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[89]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPenlight[]>().Serialize(ref bytes, num, value.penlights, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[90]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPenlightColor[]>().Serialize(ref bytes, num, value.penlightColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[91]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterResourceBox[]>().Serialize(ref bytes, num, value.resourceBoxes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[92]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaPlaylist[]>().Serialize(ref bytes, num, value.areaPlaylists, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[93]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTip[]>().Serialize(ref bytes, num, value.tips, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[94]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCeilItem[]>().Serialize(ref bytes, num, value.gachaCeilItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[95]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCeilExchangeSummary[]>().Serialize(ref bytes, num, value.gachaCeilExchangeSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[96]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPlayerRankReward[]>().Serialize(ref bytes, num, value.playerRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[97]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterProfile[]>().Serialize(ref bytes, num, value.characterProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[98]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonor[]>().Serialize(ref bytes, num, value.honors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[99]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonorGroup[]>().Serialize(ref bytes, num, value.honorGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[100]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLive[]>().Serialize(ref bytes, num, value.challengeLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[101]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveDeck[]>().Serialize(ref bytes, num, value.challengeLiveDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[102]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveStage[]>().Serialize(ref bytes, num, value.challengeLiveStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[103]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveStageEx[]>().Serialize(ref bytes, num, value.challengeLiveStageExs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[104]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveHighScoreReward[]>().Serialize(ref bytes, num, value.challengeLiveHighScoreRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[105]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveCharacter[]>().Serialize(ref bytes, num, value.challengeLiveCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[106]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLivePlayDayRewardPeriod[]>().Serialize(ref bytes, num, value.challengeLivePlayDayRewardPeriods, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[107]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLive[]>().Serialize(ref bytes, num, value.virtualLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[108]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessage[]>().Serialize(ref bytes, num, value.virtualLiveCheerMessages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[109]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPanelMissionCampaign[]>().Serialize(ref bytes, num, value.panelMissionCampaigns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[110]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit[]>().Serialize(ref bytes, num, value.virtualLiveCheerMessageDisplayLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[111]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacterUnit[]>().Serialize(ref bytes, num, value.gameCharacterUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[112]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterWording[]>().Serialize(ref bytes, num, value.wordings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[113]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarAccessory[]>().Serialize(ref bytes, num, value.avatarAccessories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[114]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarCostume[]>().Serialize(ref bytes, num, value.avatarCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[115]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarMotion[]>().Serialize(ref bytes, num, value.avatarMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[116]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarSkinColor[]>().Serialize(ref bytes, num, value.avatarSkinColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[117]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarCoordinate[]>().Serialize(ref bytes, num, value.avatarCoordinates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[118]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualShop[]>().Serialize(ref bytes, num, value.virtualShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[119]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItem[]>().Serialize(ref bytes, num, value.virtualItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[120]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterNGWord[]>().Serialize(ref bytes, num, value.ngWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[121]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacter3D[]>().Serialize(ref bytes, num, value.character3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[122]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopItem[]>().Serialize(ref bytes, num, value.billingShopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[123]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopItemGroup[]>().Serialize(ref bytes, num, value.billingShopItemGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[124]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopItemExchangeCost[]>().Serialize(ref bytes, num, value.billingShopItemExchangeCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[125]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBiilingProduct[]>().Serialize(ref bytes, num, value.billingProducts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[126]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterColorfulPass[]>().Serialize(ref bytes, num, value.colorfulPasses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[127]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterColorfulPassV2[]>().Serialize(ref bytes, num, value.colorfulPassV2s, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[128]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLiveMissionPath[]>().Serialize(ref bytes, num, value.liveMissionPasses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[129]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLoginBonus[]>().Serialize(ref bytes, num, value.loginBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[130]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBeginnerLoginBonus[]>().Serialize(ref bytes, num, value.beginnerLoginBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[131]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBeginnerLoginBonusSummary[]>().Serialize(ref bytes, num, value.beginnerLoginBonusSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[132]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLimitedLoginBonus[]>().Serialize(ref bytes, num, value.limitedLoginBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[133]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLoginBonusLive2D[]>().Serialize(ref bytes, num, value.loginBonusLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[134]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaTicket[]>().Serialize(ref bytes, num, value.gachaTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[135]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterFacility[]>().Serialize(ref bytes, num, value.facilities, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[136]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBoost[]>().Serialize(ref bytes, num, value.boosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[137]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeCharacter[]>().Serialize(ref bytes, num, value.episodeCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[138]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeBackgroundMusic[]>().Serialize(ref bytes, num, value.episodeBackgroundMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[139]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeMusicVideoCostume[]>().Serialize(ref bytes, num, value.episodeMusicVideoCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[140]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEvent[]>().Serialize(ref bytes, num, value.events, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[141]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[142]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[143]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[144]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[145]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[146]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[147]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventDeckBonus[]>().Serialize(ref bytes, num, value.eventDeckBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[148]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventShuffleUnitBonus[]>().Serialize(ref bytes, num, value.eventShuffleUnitBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[149]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventRarityBonusRate[]>().Serialize(ref bytes, num, value.eventRarityBonusRates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[150]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventItem[]>().Serialize(ref bytes, num, value.eventItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[151]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStory[]>().Serialize(ref bytes, num, value.eventStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[152]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventExchangeSummary[]>().Serialize(ref bytes, num, value.eventExchangeSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[153]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPreliminaryTournament[]>().Serialize(ref bytes, num, value.preliminaryTournaments, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[154]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStoryUnit[]>().Serialize(ref bytes, num, value.eventStoryUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[155]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventCard[]>().Serialize(ref bytes, num, value.eventCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[156]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventMusic[]>().Serialize(ref bytes, num, value.eventMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[157]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventBreakTime[]>().Serialize(ref bytes, num, value.eventBreakTimes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[158]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina[]>().Serialize(ref bytes, num, value.eventBreakTimeMysekaiStaminas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[159]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBoostPresent[]>().Serialize(ref bytes, num, value.boostPresents, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[160]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBoostPresentCost[]>().Serialize(ref bytes, num, value.boostPresentCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[161]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAppeal[]>().Serialize(ref bytes, num, value.appeals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[162]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacterUnit3DMotion[]>().Serialize(ref bytes, num, value.gameCharacterUnit3dMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[163]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveBGM[]>().Serialize(ref bytes, num, value.streamingLiveBgms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[164]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterTextColor[]>().Serialize(ref bytes, num, value.customProfileTextColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[165]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Serialize(ref bytes, num, value.customProfilePlayerInfoResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[166]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Serialize(ref bytes, num, value.customProfileGeneralBackgroundResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[167]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Serialize(ref bytes, num, value.customProfileStoryBackgroundResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[168]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Serialize(ref bytes, num, value.customProfileCollectionResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[169]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Serialize(ref bytes, num, value.customProfileMemberStandingPictureResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[170]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Serialize(ref bytes, num, value.customProfileShapeResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[171]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterFont[]>().Serialize(ref bytes, num, value.customProfileTextFonts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[172]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResourceExcludeCard[]>().Serialize(ref bytes, num, value.customProfileMemberResourceExcludeCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[173]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Serialize(ref bytes, num, value.customProfileEtcResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[174]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCustomProfileCharacterIconResource[]>().Serialize(ref bytes, num, value.customProfileCharacterIconResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[175]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCustomProfileMaterialResource[]>().Serialize(ref bytes, num, value.customProfileMaterialResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[176]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCustomProfileUserInterfaceIconResource[]>().Serialize(ref bytes, num, value.customProfileUserInterfaceIconResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[177]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha[]>().Serialize(ref bytes, num, value.customProfileGachas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[178]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomProfileGachaShop[]>().Serialize(ref bytes, num, value.customProfileGachaShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[179]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCollectionShopTab[]>().Serialize(ref bytes, num, value.collectionShopTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[180]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveTicket[]>().Serialize(ref bytes, num, value.streamingLiveTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[181]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsHonorWord[]>().Serialize(ref bytes, num, value.bondsHonorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[182]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHonorBackground[]>().Serialize(ref bytes, num, value.honorBackgrounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[183]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHonorWord[]>().Serialize(ref bytes, num, value.honorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[184]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterFriendInvitationCampaign[]>().Serialize(ref bytes, num, value.friendInvitationCampaigns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[185]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[186]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[187]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[188]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[189]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[190]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsHonor[]>().Serialize(ref bytes, num, value.bondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[191]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeason[]>().Serialize(ref bytes, num, value.specialSeasons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[192]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeasonArea[]>().Serialize(ref bytes, num, value.specialSeasonAreas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[193]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBond[]>().Serialize(ref bytes, num, value.bonds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[194]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsReward[]>().Serialize(ref bytes, num, value.bondsRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[195]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondLive2d[]>().Serialize(ref bytes, num, value.bondLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[196]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondRankUpLive2d[]>().Serialize(ref bytes, num, value.bondRankUpLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[197]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualBoothShop[]>().Serialize(ref bytes, num, value.virtualBoothShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[198]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterClientConfig[]>().Serialize(ref bytes, num, value.clientConfigs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[199]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameNoteJudgeTechnicalScore[]>().Serialize(ref bytes, num, value.ingameNoteJudgeTechnicalScores, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[200]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchPenalty[]>().Serialize(ref bytes, num, value.rankMatchPenalty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[201]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchPlacement[]>().Serialize(ref bytes, num, value.rankMatchPlacement, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[202]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchBonusPointCondition[]>().Serialize(ref bytes, num, value.rankMatchBonusPointCondition, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[203]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchTier[]>().Serialize(ref bytes, num, value.rankMatchTier, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[204]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchGrade[]>().Serialize(ref bytes, num, value.rankMatchGrade, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[205]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchClass[]>().Serialize(ref bytes, num, value.rankMatchClass, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[206]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeason[]>().Serialize(ref bytes, num, value.rankMatchSeason, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[207]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchTierBonusPoint[]>().Serialize(ref bytes, num, value.rankMatchTierBonusPoints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[208]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLivePamphlet[]>().Serialize(ref bytes, num, value.virtualLivePamphlets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[209]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAssetVariant[]>().Serialize(ref bytes, num, value.musicAssetVariants, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[210]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicCategory[]>().Serialize(ref bytes, num, value.musicCategories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[211]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicOriginal[]>().Serialize(ref bytes, num, value.musicOriginals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[212]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLimitedTitleScreen[]>().Serialize(ref bytes, num, value.limitedTitleScreens, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[213]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterMissionV2[]>().Serialize(ref bytes, num, value.characterMissionV2s, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[214]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterMissionV2Ex[]>().Serialize(ref bytes, num, value.characterMissionV2Exs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[215]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterMissionV2ParameterGroup[]>().Serialize(ref bytes, num, value.characterMissionV2ParameterGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[216]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterMissionV2AreaItem[]>().Serialize(ref bytes, num, value.characterMissionV2AreaItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[217]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLive[]>().Serialize(ref bytes, num, value.paidVirtualLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[218]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveArchive[]>().Serialize(ref bytes, num, value.streamingLiveArchives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[219]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLiveShopItem[]>().Serialize(ref bytes, num, value.paidVirtualLiveShopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[220]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveCategory[]>().Serialize(ref bytes, num, value.streamingLiveCategory, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[221]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLiveShopItemGroup[]>().Serialize(ref bytes, num, value.paidVirtualLiveShopItemGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[222]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLimitedTimeMusic[]>().Serialize(ref bytes, num, value.limitedTimeMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[223]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloom[]>().Serialize(ref bytes, num, value.worldBlooms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[224]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItemRelation[]>().Serialize(ref bytes, num, value.virtualItemRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[225]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageRelation[]>().Serialize(ref bytes, num, value.virtualLiveCheerMessageRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[226]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAnother3dmvCutIn[]>().Serialize(ref bytes, num, value.another3dmvCutIns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[227]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[228]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[]>().Serialize(ref bytes, num, value.worldBloomChapterRankingRewardRanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[229]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExtra[]>().Serialize(ref bytes, num, value.cardExtras, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[230]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSubGameCharacter[]>().Serialize(ref bytes, num, value.subGameCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[231]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrack[]>().Serialize(ref bytes, num, value.musicSoundTracks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[232]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrackCategory[]>().Serialize(ref bytes, num, value.musicSoundTrackCategories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[233]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveVoice[]>().Serialize(ref bytes, num, value.characterArchiveVoices, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[234]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[]>().Serialize(ref bytes, num, value.characterArchiveVoiceTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[235]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLiveClearVoice[]>().Serialize(ref bytes, num, value.liveClearVoices, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[236]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAdReward[]>().Serialize(ref bytes, num, value.adRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[237]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterialAutoExchangeMusicVocals[]>().Serialize(ref bytes, num, value.materialAutoExchangeMusicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[238]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaSpiritWorldTree[]>().Serialize(ref bytes, num, value.areaSpiritWorldTrees, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[239]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterAreaDecoration[]>().Serialize(ref bytes, num, value.areaDecorations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[240]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStoryMission[]>().Serialize(ref bytes, num, value.storyMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[241]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeCampaign[]>().Serialize(ref bytes, num, value.serialCodeCampaigns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[242]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeItem[]>().Serialize(ref bytes, num, value.serialCodeItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[243]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopTabParents[]>().Serialize(ref bytes, num, value.billingShopTabParents, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[244]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopTabChildren[]>().Serialize(ref bytes, num, value.billingShopTabChildren, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[245]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualShopItemFirstPurchaseBonus[]>().Serialize(ref bytes, num, value.virtualShopItemFirstPurchaseBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[246]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[]>().Serialize(ref bytes, num, value.subGameCharacterPenlightColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[247]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[]>().Serialize(ref bytes, num, value.characterArchiveMysekaiCharacterTalkGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[248]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckUnitEventLimitedBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[249]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag[]>().Serialize(ref bytes, num, value.characterArchiveMysekaiCharacterTalkGroupTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[250]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayParty[]>().Serialize(ref bytes, num, value.birthdayParties, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[251]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[]>().Serialize(ref bytes, num, value.birthdayPartyDeliveryRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[252]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[]>().Serialize(ref bytes, num, value.birthdayPartyDeliveryTotalRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[253]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[]>().Serialize(ref bytes, num, value.birthdayPartyDeliveryPointBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[254]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[]>().Serialize(ref bytes, num, value.birthdayPartyMysekaiFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[255]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyScenario[]>().Serialize(ref bytes, num, value.birthdayPartyScenarios, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[256]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrame[]>().Serialize(ref bytes, num, value.playerFrames, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[257]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrameGroup[]>().Serialize(ref bytes, num, value.playerFrameGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[258]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFramePart[]>().Serialize(ref bytes, num, value.playerFrameParts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[259]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomCostume2d[]>().Serialize(ref bytes, num, value.worldBloomCostume2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[260]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOneTimeBehavior[]>().Serialize(ref bytes, num, value.oneTimeBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[261]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventHonorBonus[]>().Serialize(ref bytes, num, value.eventHonorBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[262]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventSkillScoreUpLimit[]>().Serialize(ref bytes, num, value.eventSkillScoreUpLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[263]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventCardBonusLimit[]>().Serialize(ref bytes, num, value.eventCardBonusLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[264]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit[]>().Serialize(ref bytes, num, value.eventMysekaiFixtureGameCharacterPerformanceBonusLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[265]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventTotalPowerLimit[]>().Serialize(ref bytes, num, value.eventTotalPowerLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[266]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup>>().Serialize(ref bytes, num, value.virtualLiveGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[267]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem>>().Serialize(ref bytes, num, value.virtualLiveTransitionItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[268]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode>>().Serialize(ref bytes, num, value.collaborationModes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[269]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomMusicScoreTag[]>().Serialize(ref bytes, num, value.customMusicScoreTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[270]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel[]>().Serialize(ref bytes, num, value.customMusicScoreDifficultyPlayLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[271]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile[]>().Serialize(ref bytes, num, value.customMusicScoreOfficialCreatorProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[272]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator[]>().Serialize(ref bytes, num, value.customMusicScoreOfficialCreators, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[273]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSite[]>().Serialize(ref bytes, num, value.mysekaiSites, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[274]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteLevel[]>().Serialize(ref bytes, num, value.mysekaiSiteLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[275]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteGroup[]>().Serialize(ref bytes, num, value.mysekaiSiteGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[276]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteLayout[]>().Serialize(ref bytes, num, value.mysekaiSiteLayouts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[277]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMaterial[]>().Serialize(ref bytes, num, value.mysekaiMaterials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[278]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiItem[]>().Serialize(ref bytes, num, value.mysekaiItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[279]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTool[]>().Serialize(ref bytes, num, value.mysekaiTools, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[280]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprint[]>().Serialize(ref bytes, num, value.mysekaiBlueprints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[281]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintTerm[]>().Serialize(ref bytes, num, value.mysekaiBlueprintTerms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[282]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup[]>().Serialize(ref bytes, num, value.mysekaiGameCharacterUnitGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[283]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon[]>().Serialize(ref bytes, num, value.mysekaiReleaseConditionIcons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[284]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRankRelease[]>().Serialize(ref bytes, num, value.mysekaiRankReleases, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[285]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[]>().Serialize(ref bytes, num, value.mysekaiFixturePutLimitLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[286]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiStamina[]>().Serialize(ref bytes, num, value.mysekaiStaminas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[287]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiStaminaRecovery>().Serialize(ref bytes, num, value.mysekaiStaminaRecovery, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[288]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBgm[]>().Serialize(ref bytes, num, value.mysekaiSiteBgms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[289]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhenomena[]>().Serialize(ref bytes, num, value.mysekaiPhenomenas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[290]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor[]>().Serialize(ref bytes, num, value.mysekaiPhenomenaBackgroundColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[291]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup[]>().Serialize(ref bytes, num, value.mysekaiPhenomenaGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[292]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhenomenaBgm[]>().Serialize(ref bytes, num, value.mysekaiPhenomenaBgms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[293]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixture[]>().Serialize(ref bytes, num, value.mysekaiFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[294]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline[]>().Serialize(ref bytes, num, value.mysekaiFixturePlayerTimelines, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[295]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound[]>().Serialize(ref bytes, num, value.mysekaiSiteMysekaiPhenomenaSounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[296]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetAfterEditHousingLayouts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[297]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureTag[]>().Serialize(ref bytes, num, value.mysekaiFixtureTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[298]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureTagGroup[]>().Serialize(ref bytes, num, value.mysekaiFixtureTagGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[299]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureTabView[]>().Serialize(ref bytes, num, value.mysekaiFixtureTabViews, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[300]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureMainGenre[]>().Serialize(ref bytes, num, value.mysekaiFixtureMainGenres, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[301]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureSubGenre[]>().Serialize(ref bytes, num, value.mysekaiFixtureSubGenres, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[302]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiItemTab[]>().Serialize(ref bytes, num, value.mysekaiItemTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[303]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMaterialTab[]>().Serialize(ref bytes, num, value.mysekaiMaterialTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[304]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiToolTab[]>().Serialize(ref bytes, num, value.mysekaiToolTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[305]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSystemFixture[]>().Serialize(ref bytes, num, value.mysekaiSystemFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[306]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon[]>().Serialize(ref bytes, num, value.mysekaiSystemFixtureTypeIcons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[307]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPenlightUnit[]>().Serialize(ref bytes, num, value.penlightUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[308]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost[]>().Serialize(ref bytes, num, value.mysekaiBlueprintMysekaiMaterialCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[309]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost[]>().Serialize(ref bytes, num, value.mysekaiBlueprintTermMysekaiMaterialCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[310]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePutSound[]>().Serialize(ref bytes, num, value.mysekaiFixturePutSounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[311]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[]>().Serialize(ref bytes, num, value.mysekaiSiteHarvestFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[312]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[]>().Serialize(ref bytes, num, value.mysekaiSiteBulkHarvests, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[313]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[]>().Serialize(ref bytes, num, value.mysekaiSiteBulkHarvestTargets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[314]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[]>().Serialize(ref bytes, num, value.mysekaiSiteBulkHarvestTargetGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[315]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiShop[]>().Serialize(ref bytes, num, value.mysekaiShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[316]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiShopCost[]>().Serialize(ref bytes, num, value.mysekaiShopCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[317]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalk[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[318]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[]>().Serialize(ref bytes, num, value.mysekaiRefreshTimePeriods, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[319]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialTalk[]>().Serialize(ref bytes, num, value.mysekaiTutorialTalks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[320]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialCutScene[]>().Serialize(ref bytes, num, value.mysekaiTutorialCutScenes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[321]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique[]>().Serialize(ref bytes, num, value.mysekaiTutorialMysekaiCharacterTalkFixtureUniques, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[322]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[323]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkNoTalkMysekaiFixtureActions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[324]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCutScene[]>().Serialize(ref bytes, num, value.mysekaiCutScenes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[325]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTogetherCommunications, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[326]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[327]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetGreetings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[328]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetGreetingConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[329]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue[]>().Serialize(ref bytes, num, value.mysekaiPhenomenaTimePeriodTypeIntValues, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[330]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetWithoutRelatedTalks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[331]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetHousingRoomSiteEntries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[332]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[333]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkConditionGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[334]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkFixtureCommonTweetGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[335]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[336]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkFixtureCommons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[337]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkFixtureTimelines, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[338]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkSomeCharacterTalks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[339]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkPreActions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[340]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTerms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[341]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication[]>().Serialize(ref bytes, num, value.mysekaiFixtureTogetherCommunications, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[342]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall[]>().Serialize(ref bytes, num, value.mysekaiPhotoGameCharacterUnitCalls, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[343]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGate[]>().Serialize(ref bytes, num, value.mysekaiGates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[344]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateLevel[]>().Serialize(ref bytes, num, value.mysekaiGateLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[345]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateMaterialGroup[]>().Serialize(ref bytes, num, value.mysekaiGateMaterialGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[346]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate[]>().Serialize(ref bytes, num, value.mysekaiGateCharacterVisitCountRates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[347]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateCharacterLottery[]>().Serialize(ref bytes, num, value.mysekaiGateCharacterLotteries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[348]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateSkin[]>().Serialize(ref bytes, num, value.mysekaiGateSkins, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[349]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateCommonSkin[]>().Serialize(ref bytes, num, value.mysekaiGateCommonSkins, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[350]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateUnitSkin[]>().Serialize(ref bytes, num, value.mysekaiGateUnitSkins, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[351]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[]>().Serialize(ref bytes, num, value.mysekaiGateRefreshSchedules, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[352]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCustomFixture[]>().Serialize(ref bytes, num, value.mysekaiCustomFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[353]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePlant[]>().Serialize(ref bytes, num, value.mysekaiFixturePlants, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[354]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRank[]>().Serialize(ref bytes, num, value.mysekaiRanks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[355]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMusicRecord[]>().Serialize(ref bytes, num, value.mysekaiMusicRecords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[356]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation[]>().Serialize(ref bytes, num, value.mysekaiMaterialGameCharacterRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[357]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation[]>().Serialize(ref bytes, num, value.mysekaiBlueprintMysekaiCanvasRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[358]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCardMysekaiCanvasBonus[]>().Serialize(ref bytes, num, value.cardMysekaiCanvasBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[359]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial[]>().Serialize(ref bytes, num, value.mysekaiFixtureOnlyDisassembleMaterials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[360]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRecycleResource[]>().Serialize(ref bytes, num, value.mysekaiRecycleResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[361]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHousingPreset>().Serialize(ref bytes, num, value.mysekaiSiteHousingPreset, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[362]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[]>().Serialize(ref bytes, num, value.mysekaiSiteHousingLayoutUnavailableZones, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[363]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup[]>().Serialize(ref bytes, num, value.mysekaiSiteHousingPresetGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[364]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItem[]>().Serialize(ref bytes, num, value.mysekaiConvertItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[365]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemTab[]>().Serialize(ref bytes, num, value.mysekaiConvertItemTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[366]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[]>().Serialize(ref bytes, num, value.mysekaiConvertItemObtainMysekaiBlueprints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[367]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[]>().Serialize(ref bytes, num, value.mysekaiConvertItemObtainMysekaiMusicRecords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[368]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[]>().Serialize(ref bytes, num, value.mysekaiConvertItemObtainMysekaiBlueprintChoices, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[369]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[]>().Serialize(ref bytes, num, value.mysekaiConvertFixtureLevelReleases, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[370]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot>().Serialize(ref bytes, num, value.mysekaiConvertFixtureSlot, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[371]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[]>().Serialize(ref bytes, num, value.mysekaiMusicRecordCategories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[372]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePossession[]>().Serialize(ref bytes, num, value.mysekaiFixturePossessions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[373]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMaterialPossession[]>().Serialize(ref bytes, num, value.mysekaiMaterialPossessions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[374]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhotoDecoration[]>().Serialize(ref bytes, num, value.mysekaiPhotoDecorations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[375]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhotoEffect[]>().Serialize(ref bytes, num, value.mysekaiPhotoEffects, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[376]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiNormalMissionSheet[]>().Serialize(ref bytes, num, value.mysekaiNormalMissionSheets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[377]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiNormalMission[]>().Serialize(ref bytes, num, value.mysekaiNormalMissions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[378]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiNormalMissionReward[]>().Serialize(ref bytes, num, value.mysekaiNormalMissionRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[379]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp[]>().Serialize(ref bytes, num, value.mysekaiNormalMissionRewardMysekaiRankObtainedExps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[380]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiColorfulPass>().Serialize(ref bytes, num, value.mysekaiColorfulpass, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[381]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMissionPass[]>().Serialize(ref bytes, num, value.mysekaiMissionPasses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[382]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[]>().Serialize(ref bytes, num, value.mysekaiLiveMissionRewardGameCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[383]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[]>().Serialize(ref bytes, num, value.mysekaiLiveMissionRewardMysekaiFixtures, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[384]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation[]>().Serialize(ref bytes, num, value.mysekaiFixtureMysekaiFixtureLabelRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[385]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureLabel[]>().Serialize(ref bytes, num, value.mysekaiFixtureLabels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[386]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintShop[]>().Serialize(ref bytes, num, value.mysekaiBlueprintShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[387]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteFootstep[]>().Serialize(ref bytes, num, value.mysekaiSiteFootsteps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[388]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureFootstep[]>().Serialize(ref bytes, num, value.mysekaiFixtureFootsteps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[389]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkActionPoints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[390]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialUseResource[]>().Serialize(ref bytes, num, value.mysekaiTutorialUseResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[391]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit[]>().Serialize(ref bytes, num, value.mysekaiTutorialMysekaiStaminaLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[392]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup[]>().Serialize(ref bytes, num, value.mysekaiTutorialMysekaiSiteHarvestFixtureGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[393]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup[]>().Serialize(ref bytes, num, value.mysekaiMissionMysekaiFixtureGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[394]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiReleaseElement[]>().Serialize(ref bytes, num, value.mysekaiReleaseElements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[395]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[]>().Serialize(ref bytes, num, value.mysekaiFixtureGameCharacterGroupPerformanceBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[396]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit>().Serialize(ref bytes, num, value.mysekaiFixtureGameCharacterPerformanceBonusLimit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[397]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[]>().Serialize(ref bytes, num, value.mysekaiFixtureGameCharacterGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[398]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingExhibition[]>().Serialize(ref bytes, num, value.mysekaiHousingExhibitions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[399]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction[]>().Serialize(ref bytes, num, value.mysekaiCharacterTalkSoloActions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[400]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[]>().Serialize(ref bytes, num, value.mysekaiFixtureIdleTimelines, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[401]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d[]>().Serialize(ref bytes, num, value.mysekaiFixtureCharacter2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[402]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetition[]>().Serialize(ref bytes, num, value.mysekaiHousingCompetitions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[403]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour[]>().Serialize(ref bytes, num, value.mysekaiHousingCompetitionLotteryHours, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[404]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank[]>().Serialize(ref bytes, num, value.mysekaiHousingCompetitionReviewRanks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[405]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[]>().Serialize(ref bytes, num, value.mysekaiFixtureDisassembleResources, formatterResolver);
		}

		public global::Sekai.SuiteMaster Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.SuiteMaster suiteMaster;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				suiteMaster = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.ApiData.MasterMysekaiRankObtainedExp[] mysekaiRankObtainedExps;
				global::Sekai.MasterGameCharacter[] gameCharacters;
				global::Sekai.MasterOutsideCharacter[] outsideCharacters;
				global::Sekai.MasterUnitProfile[] unitProfiles;
				global::Sekai.MasterActionSet[] actionSets;
				global::Sekai.MasterArea[] areas;
				global::Sekai.MasterCharacter2D[] character2ds;
				global::Sekai.MasterCard[] cards;
				global::Sekai.MasterSkill[] skills;
				global::Sekai.MasterCardEpisode[] cardEpisodes;
				global::Sekai.MasterCardRarity[] cardRarities;
				global::Sekai.ApiData.MasterCardSupply[] cardSupplies;
				global::Sekai.ApiData.MasterCardSupplyGroup[] cardSupplyGroups;
				global::Sekai.MasterMusic[] musics;
				global::Sekai.MasterMusicArtist[] musicArtists;
				global::Sekai.MasterMusicTag[] musicTags;
				global::Sekai.MasterMusicCollaboration[] musicCollaborations;
				global::Sekai.MasterMusicDifficulty[] musicDifficulties;
				global::Sekai.MasterMusicVocal[] musicVocals;
				global::Sekai.MasterMusicAchievement[] musicAchievements;
				global::Sekai.MasterMusicDanceMembers[] musicDanceMembers;
				global::Sekai.MasterMusicVideoCharacter[] musicVideoCharacters;
				global::Sekai.MasterReleaseCondition[] releaseConditions;
				global::Sekai.MasterPlayLevelScore[] playLevelScores;
				global::Sekai.MasterShop[] shops;
				global::Sekai.MasterShopItem[] shopItems;
				global::Sekai.MasterCostume3DShopItem[] costume3dShopItems;
				global::Sekai.MasterAreaItem[] areaItems;
				global::Sekai.MasterAreaItemLevel[] areaItemLevels;
				global::Sekai.MasterMaterial[] materials;
				global::Sekai.MasterIngamePlayLevels[] ingamePlayLevels;
				global::Sekai.MasterIngameNotes[] ingameNotes;
				global::Sekai.MasterIngameNoteJudges[] ingameNoteJudges;
				global::Sekai.MasterIngameCombos[] ingameCombos;
				global::Sekai.MasterIngameCutins[] ingameCutins;
				global::Sekai.MasterIngameCutinCharacters[] ingameCutinCharacters;
				global::Sekai.MasterIngameJudgeFrame[] ingameJudgeFrames;
				global::Sekai.MasterGacha[] gachas;
				global::Sekai.MasterGachaBonus[] gachaBonuses;
				global::Sekai.MasterGachaBonusPoint[] gachaBonusPoints;
				global::Sekai.MasterGachaExtra[] gachaExtras;
				global::Sekai.MasterGachaTabParent[] gachaTabs;
				global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup[] gachaBonusItemReceivableRewards;
				global::Sekai.ApiData.MasterGachaBonusRewardItemGroup[] gachaBonusRewardItemGroups;
				global::Sekai.MasterGachaFreebieGroup[] gachaFreebieGroups;
				global::Sekai.MasterGachaCharacterBonus[] gachaCharacterBonuses;
				global::Sekai.ApiData.MasterRateChoiceGachaWish[] rateChoiceGachaWishes;
				global::Sekai.MasterCustomProfileGachaTabParent[] customProfileGachaTabs;
				global::Sekai.MasterGiftGachaExchange[] giftGachaExchanges;
				global::Sekai.MasterPracticeTicket[] practiceTickets;
				global::Sekai.MasterSkillPracticeTicket[] skillPracticeTickets;
				global::Sekai.MasterLevel[] levels;
				global::Sekai.MasterUnitStoryEpisodeGroup[] unitStoryEpisodeGroups;
				global::Sekai.MasterUnitStory[] unitStories;
				global::Sekai.MasterSpecialStory[] specialStories;
				global::Sekai.MasterConfig[] configs;
				global::Sekai.MasterCostume3D[] costume3ds;
				global::Sekai.MasterCostume3DModel[] costume3dModels;
				global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] costume3dModelNotAvailablePatterns;
				global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] costume3dModelDefaultHairs;
				global::Sekai.MasterCardCostume3D[] cardCostume3ds;
				global::Sekai.ApiData.MasterCostume2d[] costume2ds;
				global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit[] customProfileCollectionResourceUnits;
				global::Sekai.MasterTopic[] topics;
				global::Sekai.MasterRuleSlide[] ruleSlides;
				global::Sekai.MasterLiveStage[] liveStages;
				global::Sekai.MasterMultiLiveLobby[] multiLiveLobbies;
				global::Sekai.MasterMasterLesson[] masterLessons;
				global::Sekai.MasterMasterLessonReward[] masterLessonRewards;
				global::Sekai.MasterCardSkillCost[] cardSkillCosts;
				global::Sekai.MasterCardExchangeResource[] cardExchangeResources;
				global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> materialExchangeSummaries;
				global::Sekai.ApiData.MasterHomeExchangeButton[] homeExchangeButtons;
				global::Sekai.MasterJewelBehavior[] jewelBehaviors;
				global::Sekai.MasterBoostItem[] boostItems;
				global::Sekai.ApiData.MasterGoogleAchievement[] googleAchievements;
				global::Sekai.MasterStamp[] stamps;
				global::Sekai.MasterCharacterRank[] characterRanks;
				global::Sekai.MasterSystemLive2D[] systemLive2ds;
				global::Sekai.MasterNormalMission[] normalMissions;
				global::Sekai.MasterBeginnerMission[] beginnerMissions;
				global::Sekai.MasterBeginnerMissionV2[] beginnerMissionV2s;
				global::Sekai.MasterHonorMission[] honorMissions;
				global::Sekai.MasterHonorMissionTypeOrder[] honorMissionTypeOrders;
				global::Sekai.MasterEventMission[] eventMissions;
				global::Sekai.MasterEventMissionSelectableReward[] eventMissionSelectableRewards;
				global::Sekai.MasterLiveMission[] liveMissions;
				global::Sekai.MasterLiveMissionPeriod[] liveMissionPeriods;
				global::Sekai.MasterPenlight[] penlights;
				global::Sekai.MasterPenlightColor[] penlightColors;
				global::Sekai.MasterResourceBox[] resourceBoxes;
				global::Sekai.MasterAreaPlaylist[] areaPlaylists;
				global::Sekai.MasterTip[] tips;
				global::Sekai.MasterGachaCeilItem[] gachaCeilItems;
				global::Sekai.MasterGachaCeilExchangeSummary[] gachaCeilExchangeSummaries;
				global::Sekai.MasterPlayerRankReward[] playerRankRewards;
				global::Sekai.MasterCharacterProfile[] characterProfiles;
				global::Sekai.MasterHonor[] honors;
				global::Sekai.MasterHonorGroup[] honorGroups;
				global::Sekai.MasterChallengeLive[] challengeLives;
				global::Sekai.MasterChallengeLiveDeck[] challengeLiveDecks;
				global::Sekai.MasterChallengeLiveStage[] challengeLiveStages;
				global::Sekai.MasterChallengeLiveStageEx[] challengeLiveStageExs;
				global::Sekai.MasterChallengeLiveHighScoreReward[] challengeLiveHighScoreRewards;
				global::Sekai.MasterChallengeLiveCharacter[] challengeLiveCharacters;
				global::Sekai.MasterChallengeLivePlayDayRewardPeriod[] challengeLivePlayDayRewardPeriods;
				global::Sekai.MasterVirtualLive[] virtualLives;
				global::Sekai.MasterVirtualLiveCheerMessage[] virtualLiveCheerMessages;
				global::Sekai.MasterPanelMissionCampaign[] panelMissionCampaigns;
				global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit[] virtualLiveCheerMessageDisplayLimits;
				global::Sekai.MasterGameCharacterUnit[] gameCharacterUnits;
				global::Sekai.MasterWording[] wordings;
				global::Sekai.MasterAvatarAccessory[] avatarAccessories;
				global::Sekai.MasterAvatarCostume[] avatarCostumes;
				global::Sekai.MasterAvatarMotion[] avatarMotions;
				global::Sekai.MasterAvatarSkinColor[] avatarSkinColors;
				global::Sekai.MasterAvatarCoordinate[] avatarCoordinates;
				global::Sekai.MasterVirtualShop[] virtualShops;
				global::Sekai.MasterVirtualItem[] virtualItems;
				global::Sekai.MasterNGWord[] ngWords;
				global::Sekai.MasterCharacter3D[] character3ds;
				global::Sekai.MasterBillingShopItem[] billingShopItems;
				global::Sekai.MasterBillingShopItemGroup[] billingShopItemGroups;
				global::Sekai.MasterBillingShopItemExchangeCost[] billingShopItemExchangeCosts;
				global::Sekai.MasterBiilingProduct[] billingProducts;
				global::Sekai.MasterColorfulPass[] colorfulPasses;
				global::Sekai.MasterColorfulPassV2[] colorfulPassV2s;
				global::Sekai.MasterLiveMissionPath[] liveMissionPasses;
				global::Sekai.MasterLoginBonus[] loginBonuses;
				global::Sekai.MasterBeginnerLoginBonus[] beginnerLoginBonuses;
				global::Sekai.MasterBeginnerLoginBonusSummary[] beginnerLoginBonusSummaries;
				global::Sekai.MasterLimitedLoginBonus[] limitedLoginBonuses;
				global::Sekai.MasterLoginBonusLive2D[] loginBonusLive2ds;
				global::Sekai.MasterGachaTicket[] gachaTickets;
				global::Sekai.MasterFacility[] facilities;
				global::Sekai.MasterBoost[] boosts;
				global::Sekai.MasterEpisodeCharacter[] episodeCharacters;
				global::Sekai.MasterEpisodeBackgroundMusic[] episodeBackgroundMusics;
				global::Sekai.MasterEpisodeMusicVideoCostume[] episodeMusicVideoCostumes;
				global::Sekai.MasterEvent[] events;
				global::Sekai.MasterEventDeckBonus[] eventDeckBonuses;
				global::Sekai.ApiData.MasterEventShuffleUnitBonus[] eventShuffleUnitBonuses;
				global::Sekai.MasterEventRarityBonusRate[] eventRarityBonusRates;
				global::Sekai.MasterEventItem[] eventItems;
				global::Sekai.MasterEventStory[] eventStories;
				global::Sekai.MasterEventExchangeSummary[] eventExchangeSummaries;
				global::Sekai.MasterPreliminaryTournament[] preliminaryTournaments;
				global::Sekai.MasterEventStoryUnit[] eventStoryUnits;
				global::Sekai.MasterEventCard[] eventCards;
				global::Sekai.MasterEventMusic[] eventMusics;
				global::Sekai.ApiData.MasterEventBreakTime[] eventBreakTimes;
				global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina[] eventBreakTimeMysekaiStaminas;
				global::Sekai.MasterBoostPresent[] boostPresents;
				global::Sekai.MasterBoostPresentCost[] boostPresentCosts;
				global::Sekai.MasterAppeal[] appeals;
				global::Sekai.MasterGameCharacterUnit3DMotion[] gameCharacterUnit3dMotions;
				global::Sekai.MasterStreamingLiveBGM[] streamingLiveBgms;
				global::Sekai.CustomProfile.MasterTextColor[] customProfileTextColors;
				global::Sekai.CustomProfile.MasterResource[] customProfilePlayerInfoResources;
				global::Sekai.CustomProfile.MasterResource[] customProfileGeneralBackgroundResources;
				global::Sekai.CustomProfile.MasterResource[] customProfileStoryBackgroundResources;
				global::Sekai.CustomProfile.MasterResource[] customProfileCollectionResources;
				global::Sekai.CustomProfile.MasterResource[] customProfileMemberStandingPictureResources;
				global::Sekai.CustomProfile.MasterResource[] customProfileShapeResources;
				global::Sekai.CustomProfile.MasterFont[] customProfileTextFonts;
				global::Sekai.CustomProfile.MasterResourceExcludeCard[] customProfileMemberResourceExcludeCards;
				global::Sekai.CustomProfile.MasterResource[] customProfileEtcResources;
				global::Sekai.MasterCustomProfileCharacterIconResource[] customProfileCharacterIconResources;
				global::Sekai.MasterCustomProfileMaterialResource[] customProfileMaterialResources;
				global::Sekai.MasterCustomProfileUserInterfaceIconResource[] customProfileUserInterfaceIconResources;
				global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha[] customProfileGachas;
				global::Sekai.ApiData.MasterCustomProfileGachaShop[] customProfileGachaShops;
				global::Sekai.ApiData.MasterCollectionShopTab[] collectionShopTabs;
				global::Sekai.MasterStreamingLiveTicket[] streamingLiveTickets;
				global::Sekai.MasterBondsHonorWord[] bondsHonorWords;
				global::Sekai.ApiData.MasterHonorBackground[] honorBackgrounds;
				global::Sekai.ApiData.MasterHonorWord[] honorWords;
				global::Sekai.MasterFriendInvitationCampaign[] friendInvitationCampaigns;
				global::Sekai.MasterBondsHonor[] bondsHonors;
				global::Sekai.MasterSpecialSeason[] specialSeasons;
				global::Sekai.MasterSpecialSeasonArea[] specialSeasonAreas;
				global::Sekai.MasterBond[] bonds;
				global::Sekai.MasterBondsReward[] bondsRewards;
				global::Sekai.MasterBondLive2d[] bondLive2ds;
				global::Sekai.MasterBondRankUpLive2d[] bondRankUpLive2ds;
				global::Sekai.MasterVirtualBoothShop[] virtualBoothShops;
				global::Sekai.MasterClientConfig[] clientConfigs;
				global::Sekai.MasterIngameNoteJudgeTechnicalScore[] ingameNoteJudgeTechnicalScores;
				global::Sekai.MasterRankMatchPenalty[] rankMatchPenalty;
				global::Sekai.MasterRankMatchPlacement[] rankMatchPlacement;
				global::Sekai.MasterRankMatchBonusPointCondition[] rankMatchBonusPointCondition;
				global::Sekai.MasterRankMatchTier[] rankMatchTier;
				global::Sekai.MasterRankMatchGrade[] rankMatchGrade;
				global::Sekai.MasterRankMatchClass[] rankMatchClass;
				global::Sekai.MasterRankMatchSeason[] rankMatchSeason;
				global::Sekai.MasterRankMatchTierBonusPoint[] rankMatchTierBonusPoints;
				global::Sekai.MasterVirtualLivePamphlet[] virtualLivePamphlets;
				global::Sekai.MasterMusicAssetVariant[] musicAssetVariants;
				global::Sekai.ApiData.MasterMusicCategory[] musicCategories;
				global::Sekai.MasterMusicOriginal[] musicOriginals;
				global::Sekai.MasterLimitedTitleScreen[] limitedTitleScreens;
				global::Sekai.MasterCharacterMissionV2[] characterMissionV2s;
				global::Sekai.MasterCharacterMissionV2Ex[] characterMissionV2Exs;
				global::Sekai.MasterCharacterMissionV2ParameterGroup[] characterMissionV2ParameterGroups;
				global::Sekai.MasterCharacterMissionV2AreaItem[] characterMissionV2AreaItems;
				global::Sekai.MasterPaidVirtualLive[] paidVirtualLives;
				global::Sekai.MasterStreamingLiveArchive[] streamingLiveArchives;
				global::Sekai.MasterPaidVirtualLiveShopItem[] paidVirtualLiveShopItems;
				global::Sekai.MasterStreamingLiveCategory[] streamingLiveCategory;
				global::Sekai.MasterPaidVirtualLiveShopItemGroup[] paidVirtualLiveShopItemGroups;
				global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics;
				global::Sekai.ApiData.MasterWorldBloom[] worldBlooms;
				global::Sekai.MasterVirtualItemRelation[] virtualItemRelations;
				global::Sekai.MasterVirtualLiveCheerMessageRelation[] virtualLiveCheerMessageRelations;
				global::Sekai.MasterAnother3dmvCutIn[] another3dmvCutIns;
				global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[] worldBloomSupportDeckBonuses;
				global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[] worldBloomChapterRankingRewardRanges;
				global::Sekai.MasterCardExtra[] cardExtras;
				global::Sekai.MasterSubGameCharacter[] subGameCharacters;
				global::Sekai.ApiData.MasterMusicSoundTrack[] musicSoundTracks;
				global::Sekai.ApiData.MasterMusicSoundTrackCategory[] musicSoundTrackCategories;
				global::Sekai.ApiData.MasterCharacterArchiveVoice[] characterArchiveVoices;
				global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[] characterArchiveVoiceTags;
				global::Sekai.ApiData.MasterLiveClearVoice[] liveClearVoices;
				global::Sekai.MasterAdReward[] adRewards;
				global::Sekai.MasterMaterialAutoExchangeMusicVocals[] materialAutoExchangeMusicVocals;
				global::Sekai.MasterAreaSpiritWorldTree[] areaSpiritWorldTrees;
				global::Sekai.ApiData.MasterAreaDecoration[] areaDecorations;
				global::Sekai.MasterStoryMission[] storyMissions;
				global::Sekai.ApiData.MasterSerialCodeCampaign[] serialCodeCampaigns;
				global::Sekai.ApiData.MasterSerialCodeItem[] serialCodeItems;
				global::Sekai.MasterBillingShopTabParents[] billingShopTabParents;
				global::Sekai.MasterBillingShopTabChildren[] billingShopTabChildren;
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
				global::Sekai.ApiData.MasterEventTotalPowerLimit[] eventTotalPowerLimits;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup> virtualLiveGroups;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem> virtualLiveTransitionItems;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode> collaborationModes;
				global::Sekai.ApiData.MasterCustomMusicScoreTag[] customMusicScoreTags;
				global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel[] customMusicScoreDifficultyPlayLevels;
				global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile[] customMusicScoreOfficialCreatorProfiles;
				global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator[] customMusicScoreOfficialCreators;
				global::Sekai.ApiData.MasterMysekaiSite[] mysekaiSites;
				global::Sekai.ApiData.MasterMysekaiSiteLevel[] mysekaiSiteLevels;
				global::Sekai.ApiData.MasterMysekaiSiteGroup[] mysekaiSiteGroups;
				global::Sekai.ApiData.MasterMysekaiSiteLayout[] mysekaiSiteLayouts;
				global::Sekai.ApiData.MasterMysekaiMaterial[] mysekaiMaterials;
				global::Sekai.ApiData.MasterMysekaiItem[] mysekaiItems;
				global::Sekai.ApiData.MasterMysekaiTool[] mysekaiTools;
				global::Sekai.ApiData.MasterMysekaiBlueprint[] mysekaiBlueprints;
				global::Sekai.ApiData.MasterMysekaiBlueprintTerm[] mysekaiBlueprintTerms;
				global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup[] mysekaiGameCharacterUnitGroups;
				global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon[] mysekaiReleaseConditionIcons;
				global::Sekai.ApiData.MasterMysekaiRankRelease[] mysekaiRankReleases;
				global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[] mysekaiFixturePutLimitLevels;
				global::Sekai.ApiData.MasterMysekaiStamina[] mysekaiStaminas;
				global::Sekai.ApiData.MasterMysekaiStaminaRecovery mysekaiStaminaRecovery;
				global::Sekai.ApiData.MasterMysekaiSiteBgm[] mysekaiSiteBgms;
				global::Sekai.ApiData.MasterMysekaiPhenomena[] mysekaiPhenomenas;
				global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor[] mysekaiPhenomenaBackgroundColors;
				global::Sekai.ApiData.MasterMysekaiPhenomenaGroup[] mysekaiPhenomenaGroups;
				global::Sekai.ApiData.MasterMysekaiPhenomenaBgm[] mysekaiPhenomenaBgms;
				global::Sekai.ApiData.MasterMysekaiFixture[] mysekaiFixtures;
				global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline[] mysekaiFixturePlayerTimelines;
				global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound[] mysekaiSiteMysekaiPhenomenaSounds;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout[] mysekaiCharacterTalkTweetAfterEditHousingLayouts;
				global::Sekai.ApiData.MasterMysekaiFixtureTag[] mysekaiFixtureTags;
				global::Sekai.ApiData.MasterMysekaiFixtureTagGroup[] mysekaiFixtureTagGroups;
				global::Sekai.ApiData.MasterMysekaiFixtureTabView[] mysekaiFixtureTabViews;
				global::Sekai.ApiData.MasterMysekaiFixtureMainGenre[] mysekaiFixtureMainGenres;
				global::Sekai.ApiData.MasterMysekaiFixtureSubGenre[] mysekaiFixtureSubGenres;
				global::Sekai.ApiData.MasterMysekaiItemTab[] mysekaiItemTabs;
				global::Sekai.ApiData.MasterMysekaiMaterialTab[] mysekaiMaterialTabs;
				global::Sekai.ApiData.MasterMysekaiToolTab[] mysekaiToolTabs;
				global::Sekai.ApiData.MasterMysekaiSystemFixture[] mysekaiSystemFixtures;
				global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon[] mysekaiSystemFixtureTypeIcons;
				global::Sekai.ApiData.MasterPenlightUnit[] penlightUnits;
				global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost[] mysekaiBlueprintMysekaiMaterialCosts;
				global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost[] mysekaiBlueprintTermMysekaiMaterialCosts;
				global::Sekai.ApiData.MasterMysekaiFixturePutSound[] mysekaiFixturePutSounds;
				global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[] mysekaiSiteHarvestFixtures;
				global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[] mysekaiSiteBulkHarvests;
				global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[] mysekaiSiteBulkHarvestTargets;
				global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[] mysekaiSiteBulkHarvestTargetGroups;
				global::Sekai.ApiData.MasterMysekaiShop[] mysekaiShops;
				global::Sekai.ApiData.MasterMysekaiShopCost[] mysekaiShopCosts;
				global::Sekai.ApiData.MasterMysekaiCharacterTalk[] mysekaiCharacterTalks;
				global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[] mysekaiRefreshTimePeriods;
				global::Sekai.ApiData.MasterMysekaiTutorialTalk[] mysekaiTutorialTalks;
				global::Sekai.ApiData.MasterMysekaiTutorialCutScene[] mysekaiTutorialCutScenes;
				global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique[] mysekaiTutorialMysekaiCharacterTalkFixtureUniques;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion[] mysekaiCharacterTalkMotions;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction[] mysekaiCharacterTalkNoTalkMysekaiFixtureActions;
				global::Sekai.ApiData.MasterMysekaiCutScene[] mysekaiCutScenes;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication[] mysekaiCharacterTalkTogetherCommunications;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet[] mysekaiCharacterTalkTweets;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting[] mysekaiCharacterTalkTweetGreetings;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition[] mysekaiCharacterTalkTweetGreetingConditions;
				global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue[] mysekaiPhenomenaTimePeriodTypeIntValues;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk[] mysekaiCharacterTalkTweetWithoutRelatedTalks;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry[] mysekaiCharacterTalkTweetHousingRoomSiteEntries;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] mysekaiCharacterTalkConditions;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup[] mysekaiCharacterTalkConditionGroups;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup[] mysekaiCharacterTalkFixtureCommonTweetGroups;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup[] mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon[] mysekaiCharacterTalkFixtureCommons;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[] mysekaiCharacterTalkFixtureTimelines;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk[] mysekaiCharacterTalkSomeCharacterTalks;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction[] mysekaiCharacterTalkPreActions;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm[] mysekaiCharacterTalkTerms;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication[] mysekaiFixtureTogetherCommunications;
				global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall[] mysekaiPhotoGameCharacterUnitCalls;
				global::Sekai.ApiData.MasterMysekaiGate[] mysekaiGates;
				global::Sekai.ApiData.MasterMysekaiGateLevel[] mysekaiGateLevels;
				global::Sekai.ApiData.MasterMysekaiGateMaterialGroup[] mysekaiGateMaterialGroups;
				global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate[] mysekaiGateCharacterVisitCountRates;
				global::Sekai.ApiData.MasterMysekaiGateCharacterLottery[] mysekaiGateCharacterLotteries;
				global::Sekai.ApiData.MasterMysekaiGateSkin[] mysekaiGateSkins;
				global::Sekai.ApiData.MasterMysekaiGateCommonSkin[] mysekaiGateCommonSkins;
				global::Sekai.ApiData.MasterMysekaiGateUnitSkin[] mysekaiGateUnitSkins;
				global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[] mysekaiGateRefreshSchedules;
				global::Sekai.ApiData.MasterMysekaiCustomFixture[] mysekaiCustomFixtures;
				global::Sekai.ApiData.MasterMysekaiFixturePlant[] mysekaiFixturePlants;
				global::Sekai.ApiData.MasterMysekaiRank[] mysekaiRanks;
				global::Sekai.ApiData.MasterMysekaiMusicRecord[] mysekaiMusicRecords;
				global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation[] mysekaiMaterialGameCharacterRelations;
				global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation[] mysekaiBlueprintMysekaiCanvasRelations;
				global::Sekai.ApiData.MasterCardMysekaiCanvasBonus[] cardMysekaiCanvasBonuses;
				global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial[] mysekaiFixtureOnlyDisassembleMaterials;
				global::Sekai.ApiData.MasterMysekaiRecycleResource[] mysekaiRecycleResources;
				global::Sekai.ApiData.MasterMysekaiSiteHousingPreset mysekaiSiteHousingPreset;
				global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[] mysekaiSiteHousingLayoutUnavailableZones;
				global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup[] mysekaiSiteHousingPresetGroups;
				global::Sekai.ApiData.MasterMysekaiConvertItem[] mysekaiConvertItems;
				global::Sekai.ApiData.MasterMysekaiConvertItemTab[] mysekaiConvertItemTabs;
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[] mysekaiConvertItemObtainMysekaiBlueprints;
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[] mysekaiConvertItemObtainMysekaiMusicRecords;
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[] mysekaiConvertItemObtainMysekaiBlueprintChoices;
				global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[] mysekaiConvertFixtureLevelReleases;
				global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot mysekaiConvertFixtureSlot;
				global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[] mysekaiMusicRecordCategories;
				global::Sekai.ApiData.MasterMysekaiFixturePossession[] mysekaiFixturePossessions;
				global::Sekai.ApiData.MasterMysekaiMaterialPossession[] mysekaiMaterialPossessions;
				global::Sekai.ApiData.MasterMysekaiPhotoDecoration[] mysekaiPhotoDecorations;
				global::Sekai.ApiData.MasterMysekaiPhotoEffect[] mysekaiPhotoEffects;
				global::Sekai.ApiData.MasterMysekaiNormalMissionSheet[] mysekaiNormalMissionSheets;
				global::Sekai.ApiData.MasterMysekaiNormalMission[] mysekaiNormalMissions;
				global::Sekai.ApiData.MasterMysekaiNormalMissionReward[] mysekaiNormalMissionRewards;
				global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp[] mysekaiNormalMissionRewardMysekaiRankObtainedExps;
				global::Sekai.ApiData.MasterMysekaiColorfulPass mysekaiColorfulpass;
				global::Sekai.ApiData.MasterMysekaiMissionPass[] mysekaiMissionPasses;
				global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[] mysekaiLiveMissionRewardGameCharacters;
				global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[] mysekaiLiveMissionRewardMysekaiFixtures;
				global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation[] mysekaiFixtureMysekaiFixtureLabelRelations;
				global::Sekai.ApiData.MasterMysekaiFixtureLabel[] mysekaiFixtureLabels;
				global::Sekai.ApiData.MasterMysekaiBlueprintShop[] mysekaiBlueprintShops;
				global::Sekai.ApiData.MasterMysekaiSiteFootstep[] mysekaiSiteFootsteps;
				global::Sekai.ApiData.MasterMysekaiFixtureFootstep[] mysekaiFixtureFootsteps;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint[] mysekaiCharacterTalkActionPoints;
				global::Sekai.ApiData.MasterMysekaiTutorialUseResource[] mysekaiTutorialUseResources;
				global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit[] mysekaiTutorialMysekaiStaminaLimits;
				global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup[] mysekaiTutorialMysekaiSiteHarvestFixtureGroups;
				global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup[] mysekaiMissionMysekaiFixtureGroups;
				global::Sekai.ApiData.MasterMysekaiReleaseElement[] mysekaiReleaseElements;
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
					mysekaiRankObtainedExps = null;
					gameCharacters = null;
					outsideCharacters = null;
					unitProfiles = null;
					actionSets = null;
					areas = null;
					character2ds = null;
					cards = null;
					skills = null;
					cardEpisodes = null;
					cardRarities = null;
					cardSupplies = null;
					cardSupplyGroups = null;
					musics = null;
					musicArtists = null;
					musicTags = null;
					musicCollaborations = null;
					musicDifficulties = null;
					musicVocals = null;
					musicAchievements = null;
					musicDanceMembers = null;
					musicVideoCharacters = null;
					releaseConditions = null;
					playLevelScores = null;
					shops = null;
					shopItems = null;
					costume3dShopItems = null;
					areaItems = null;
					areaItemLevels = null;
					materials = null;
					ingamePlayLevels = null;
					ingameNotes = null;
					ingameNoteJudges = null;
					ingameCombos = null;
					ingameCutins = null;
					ingameCutinCharacters = null;
					ingameJudgeFrames = null;
					gachas = null;
					gachaBonuses = null;
					gachaBonusPoints = null;
					gachaExtras = null;
					gachaTabs = null;
					gachaBonusItemReceivableRewards = null;
					gachaBonusRewardItemGroups = null;
					gachaFreebieGroups = null;
					gachaCharacterBonuses = null;
					rateChoiceGachaWishes = null;
					customProfileGachaTabs = null;
					giftGachaExchanges = null;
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
					costume3dModelDefaultHairs = null;
					cardCostume3ds = null;
					costume2ds = null;
					customProfileCollectionResourceUnits = null;
					topics = null;
					ruleSlides = null;
					liveStages = null;
					multiLiveLobbies = null;
					masterLessons = null;
					masterLessonRewards = null;
					cardSkillCosts = null;
					cardExchangeResources = null;
					materialExchangeSummaries = null;
					homeExchangeButtons = null;
					jewelBehaviors = null;
					boostItems = null;
					googleAchievements = null;
					stamps = null;
					characterRanks = null;
					systemLive2ds = null;
					normalMissions = null;
					beginnerMissions = null;
					beginnerMissionV2s = null;
					honorMissions = null;
					honorMissionTypeOrders = null;
					eventMissions = null;
					eventMissionSelectableRewards = null;
					liveMissions = null;
					liveMissionPeriods = null;
					penlights = null;
					penlightColors = null;
					resourceBoxes = null;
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
					virtualLives = null;
					virtualLiveCheerMessages = null;
					panelMissionCampaigns = null;
					virtualLiveCheerMessageDisplayLimits = null;
					gameCharacterUnits = null;
					wordings = null;
					avatarAccessories = null;
					avatarCostumes = null;
					avatarMotions = null;
					avatarSkinColors = null;
					avatarCoordinates = null;
					virtualShops = null;
					virtualItems = null;
					ngWords = null;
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
					eventDeckBonuses = null;
					eventShuffleUnitBonuses = null;
					eventRarityBonusRates = null;
					eventItems = null;
					eventStories = null;
					eventExchangeSummaries = null;
					preliminaryTournaments = null;
					eventStoryUnits = null;
					eventCards = null;
					eventMusics = null;
					eventBreakTimes = null;
					eventBreakTimeMysekaiStaminas = null;
					boostPresents = null;
					boostPresentCosts = null;
					appeals = null;
					gameCharacterUnit3dMotions = null;
					streamingLiveBgms = null;
					customProfileTextColors = null;
					customProfilePlayerInfoResources = null;
					customProfileGeneralBackgroundResources = null;
					customProfileStoryBackgroundResources = null;
					customProfileCollectionResources = null;
					customProfileMemberStandingPictureResources = null;
					customProfileShapeResources = null;
					customProfileTextFonts = null;
					customProfileMemberResourceExcludeCards = null;
					customProfileEtcResources = null;
					customProfileCharacterIconResources = null;
					customProfileMaterialResources = null;
					customProfileUserInterfaceIconResources = null;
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
					bonds = null;
					bondsRewards = null;
					bondLive2ds = null;
					bondRankUpLive2ds = null;
					virtualBoothShops = null;
					clientConfigs = null;
					ingameNoteJudgeTechnicalScores = null;
					rankMatchPenalty = null;
					rankMatchPlacement = null;
					rankMatchBonusPointCondition = null;
					rankMatchTier = null;
					rankMatchGrade = null;
					rankMatchClass = null;
					rankMatchSeason = null;
					rankMatchTierBonusPoints = null;
					virtualLivePamphlets = null;
					musicAssetVariants = null;
					musicCategories = null;
					musicOriginals = null;
					limitedTitleScreens = null;
					characterMissionV2s = null;
					characterMissionV2Exs = null;
					characterMissionV2ParameterGroups = null;
					characterMissionV2AreaItems = null;
					paidVirtualLives = null;
					streamingLiveArchives = null;
					paidVirtualLiveShopItems = null;
					streamingLiveCategory = null;
					paidVirtualLiveShopItemGroups = null;
					limitedTimeMusics = null;
					worldBlooms = null;
					virtualItemRelations = null;
					virtualLiveCheerMessageRelations = null;
					another3dmvCutIns = null;
					worldBloomSupportDeckBonuses = null;
					worldBloomChapterRankingRewardRanges = null;
					cardExtras = null;
					subGameCharacters = null;
					musicSoundTracks = null;
					musicSoundTrackCategories = null;
					characterArchiveVoices = null;
					characterArchiveVoiceTags = null;
					liveClearVoices = null;
					adRewards = null;
					materialAutoExchangeMusicVocals = null;
					areaSpiritWorldTrees = null;
					areaDecorations = null;
					storyMissions = null;
					serialCodeCampaigns = null;
					serialCodeItems = null;
					billingShopTabParents = null;
					billingShopTabChildren = null;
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
					mysekaiSites = null;
					mysekaiSiteLevels = null;
					mysekaiSiteGroups = null;
					mysekaiSiteLayouts = null;
					mysekaiMaterials = null;
					mysekaiItems = null;
					mysekaiTools = null;
					mysekaiBlueprints = null;
					mysekaiBlueprintTerms = null;
					mysekaiGameCharacterUnitGroups = null;
					mysekaiReleaseConditionIcons = null;
					mysekaiRankReleases = null;
					mysekaiFixturePutLimitLevels = null;
					mysekaiStaminas = null;
					mysekaiStaminaRecovery = null;
					mysekaiSiteBgms = null;
					mysekaiPhenomenas = null;
					mysekaiPhenomenaBackgroundColors = null;
					mysekaiPhenomenaGroups = null;
					mysekaiPhenomenaBgms = null;
					mysekaiFixtures = null;
					mysekaiFixturePlayerTimelines = null;
					mysekaiSiteMysekaiPhenomenaSounds = null;
					mysekaiCharacterTalkTweetAfterEditHousingLayouts = null;
					mysekaiFixtureTags = null;
					mysekaiFixtureTagGroups = null;
					mysekaiFixtureTabViews = null;
					mysekaiFixtureMainGenres = null;
					mysekaiFixtureSubGenres = null;
					mysekaiItemTabs = null;
					mysekaiMaterialTabs = null;
					mysekaiToolTabs = null;
					mysekaiSystemFixtures = null;
					mysekaiSystemFixtureTypeIcons = null;
					penlightUnits = null;
					mysekaiBlueprintMysekaiMaterialCosts = null;
					mysekaiBlueprintTermMysekaiMaterialCosts = null;
					mysekaiFixturePutSounds = null;
					mysekaiSiteHarvestFixtures = null;
					mysekaiSiteBulkHarvests = null;
					mysekaiSiteBulkHarvestTargets = null;
					mysekaiSiteBulkHarvestTargetGroups = null;
					mysekaiShops = null;
					mysekaiShopCosts = null;
					mysekaiCharacterTalks = null;
					mysekaiRefreshTimePeriods = null;
					mysekaiTutorialTalks = null;
					mysekaiTutorialCutScenes = null;
					mysekaiTutorialMysekaiCharacterTalkFixtureUniques = null;
					mysekaiCharacterTalkMotions = null;
					mysekaiCharacterTalkNoTalkMysekaiFixtureActions = null;
					mysekaiCutScenes = null;
					mysekaiCharacterTalkTogetherCommunications = null;
					mysekaiCharacterTalkTweets = null;
					mysekaiCharacterTalkTweetGreetings = null;
					mysekaiCharacterTalkTweetGreetingConditions = null;
					mysekaiPhenomenaTimePeriodTypeIntValues = null;
					mysekaiCharacterTalkTweetWithoutRelatedTalks = null;
					mysekaiCharacterTalkTweetHousingRoomSiteEntries = null;
					mysekaiCharacterTalkConditions = null;
					mysekaiCharacterTalkConditionGroups = null;
					mysekaiCharacterTalkFixtureCommonTweetGroups = null;
					mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = null;
					mysekaiCharacterTalkFixtureCommons = null;
					mysekaiCharacterTalkFixtureTimelines = null;
					mysekaiCharacterTalkSomeCharacterTalks = null;
					mysekaiCharacterTalkPreActions = null;
					mysekaiCharacterTalkTerms = null;
					mysekaiFixtureTogetherCommunications = null;
					mysekaiPhotoGameCharacterUnitCalls = null;
					mysekaiGates = null;
					mysekaiGateLevels = null;
					mysekaiGateMaterialGroups = null;
					mysekaiGateCharacterVisitCountRates = null;
					mysekaiGateCharacterLotteries = null;
					mysekaiGateSkins = null;
					mysekaiGateCommonSkins = null;
					mysekaiGateUnitSkins = null;
					mysekaiGateRefreshSchedules = null;
					mysekaiCustomFixtures = null;
					mysekaiFixturePlants = null;
					mysekaiRanks = null;
					mysekaiMusicRecords = null;
					mysekaiMaterialGameCharacterRelations = null;
					mysekaiBlueprintMysekaiCanvasRelations = null;
					cardMysekaiCanvasBonuses = null;
					mysekaiFixtureOnlyDisassembleMaterials = null;
					mysekaiRecycleResources = null;
					mysekaiSiteHousingPreset = null;
					mysekaiSiteHousingLayoutUnavailableZones = null;
					mysekaiSiteHousingPresetGroups = null;
					mysekaiConvertItems = null;
					mysekaiConvertItemTabs = null;
					mysekaiConvertItemObtainMysekaiBlueprints = null;
					mysekaiConvertItemObtainMysekaiMusicRecords = null;
					mysekaiConvertItemObtainMysekaiBlueprintChoices = null;
					mysekaiConvertFixtureLevelReleases = null;
					mysekaiConvertFixtureSlot = null;
					mysekaiMusicRecordCategories = null;
					mysekaiFixturePossessions = null;
					mysekaiMaterialPossessions = null;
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
					mysekaiCharacterTalkActionPoints = null;
					mysekaiTutorialUseResources = null;
					mysekaiTutorialMysekaiStaminaLimits = null;
					mysekaiTutorialMysekaiSiteHarvestFixtureGroups = null;
					mysekaiMissionMysekaiFixtureGroups = null;
					mysekaiReleaseElements = null;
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
							if ((uint)value <= 405u)
							{
								switch (value)
								{
								case 405:
									mysekaiFixtureDisassembleResources = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 404:
									mysekaiHousingCompetitionReviewRanks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 403:
									mysekaiHousingCompetitionLotteryHours = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetitionLotteryHour[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 402:
									mysekaiHousingCompetitions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingCompetition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 401:
									mysekaiFixtureCharacter2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureCharacter2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 400:
									mysekaiFixtureIdleTimelines = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 399:
									mysekaiCharacterTalkSoloActions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkSoloAction[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 398:
									mysekaiHousingExhibitions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiHousingExhibition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 397:
									mysekaiFixtureGameCharacterGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 396:
									mysekaiFixtureGameCharacterPerformanceBonusLimit = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 395:
									mysekaiFixtureGameCharacterGroupPerformanceBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 394:
									mysekaiReleaseElements = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiReleaseElement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 393:
									mysekaiMissionMysekaiFixtureGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMissionMysekaiFixtureGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 392:
									mysekaiTutorialMysekaiSiteHarvestFixtureGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiSiteHarvestFixtureGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 391:
									mysekaiTutorialMysekaiStaminaLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiStaminaLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 390:
									mysekaiTutorialUseResources = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialUseResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 389:
									mysekaiCharacterTalkActionPoints = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 388:
									mysekaiFixtureFootsteps = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureFootstep[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 387:
									mysekaiSiteFootsteps = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteFootstep[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 386:
									mysekaiBlueprintShops = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 385:
									mysekaiFixtureLabels = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureLabel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 384:
									mysekaiFixtureMysekaiFixtureLabelRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureMysekaiFixtureLabelRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 383:
									mysekaiLiveMissionRewardMysekaiFixtures = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardMysekaiFixture[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 382:
									mysekaiLiveMissionRewardGameCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiLiveMissionRewardGameCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 381:
									mysekaiMissionPasses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMissionPass[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 380:
									mysekaiColorfulpass = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiColorfulPass>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 379:
									mysekaiNormalMissionRewardMysekaiRankObtainedExps = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 378:
									mysekaiNormalMissionRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiNormalMissionReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 377:
									mysekaiNormalMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiNormalMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 376:
									mysekaiNormalMissionSheets = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiNormalMissionSheet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 375:
									mysekaiPhotoEffects = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhotoEffect[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 374:
									mysekaiPhotoDecorations = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhotoDecoration[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 373:
									mysekaiMaterialPossessions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMaterialPossession[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 372:
									mysekaiFixturePossessions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePossession[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 371:
									mysekaiMusicRecordCategories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 370:
									mysekaiConvertFixtureSlot = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 369:
									mysekaiConvertFixtureLevelReleases = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 368:
									mysekaiConvertItemObtainMysekaiBlueprintChoices = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 367:
									mysekaiConvertItemObtainMysekaiMusicRecords = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 366:
									mysekaiConvertItemObtainMysekaiBlueprints = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 365:
									mysekaiConvertItemTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItemTab[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 364:
									mysekaiConvertItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiConvertItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 363:
									mysekaiSiteHousingPresetGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHousingPresetGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 362:
									mysekaiSiteHousingLayoutUnavailableZones = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHousingLayoutUnavailableZone[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 361:
									mysekaiSiteHousingPreset = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHousingPreset>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 360:
									mysekaiRecycleResources = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRecycleResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 359:
									mysekaiFixtureOnlyDisassembleMaterials = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 358:
									cardMysekaiCanvasBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCardMysekaiCanvasBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 357:
									mysekaiBlueprintMysekaiCanvasRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 356:
									mysekaiMaterialGameCharacterRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 355:
									mysekaiMusicRecords = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMusicRecord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 354:
									mysekaiRanks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRank[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 353:
									mysekaiFixturePlants = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePlant[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 352:
									mysekaiCustomFixtures = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCustomFixture[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 351:
									mysekaiGateRefreshSchedules = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateRefreshSchedule[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 350:
									mysekaiGateUnitSkins = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateUnitSkin[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 349:
									mysekaiGateCommonSkins = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateCommonSkin[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 348:
									mysekaiGateSkins = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateSkin[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 347:
									mysekaiGateCharacterLotteries = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateCharacterLottery[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 346:
									mysekaiGateCharacterVisitCountRates = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 345:
									mysekaiGateMaterialGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateMaterialGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 344:
									mysekaiGateLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGateLevel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 343:
									mysekaiGates = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGate[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 342:
									mysekaiPhotoGameCharacterUnitCalls = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 341:
									mysekaiFixtureTogetherCommunications = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 340:
									mysekaiCharacterTalkTerms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTerm[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 339:
									mysekaiCharacterTalkPreActions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 338:
									mysekaiCharacterTalkSomeCharacterTalks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 337:
									mysekaiCharacterTalkFixtureTimelines = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 336:
									mysekaiCharacterTalkFixtureCommons = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 335:
									mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 334:
									mysekaiCharacterTalkFixtureCommonTweetGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonTweetGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 333:
									mysekaiCharacterTalkConditionGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkConditionGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 332:
									mysekaiCharacterTalkConditions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 331:
									mysekaiCharacterTalkTweetHousingRoomSiteEntries = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetHousingRoomSiteEntry[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 330:
									mysekaiCharacterTalkTweetWithoutRelatedTalks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 329:
									mysekaiPhenomenaTimePeriodTypeIntValues = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 328:
									mysekaiCharacterTalkTweetGreetingConditions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 327:
									mysekaiCharacterTalkTweetGreetings = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 326:
									mysekaiCharacterTalkTweets = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 325:
									mysekaiCharacterTalkTogetherCommunications = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTogetherCommunication[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 324:
									mysekaiCutScenes = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCutScene[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 323:
									mysekaiCharacterTalkNoTalkMysekaiFixtureActions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 322:
									mysekaiCharacterTalkMotions = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 321:
									mysekaiTutorialMysekaiCharacterTalkFixtureUniques = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialMysekaiCharacterTalkFixtureUnique[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 320:
									mysekaiTutorialCutScenes = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialCutScene[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 319:
									mysekaiTutorialTalks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTutorialTalk[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 318:
									mysekaiRefreshTimePeriods = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 317:
									mysekaiCharacterTalks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalk[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 316:
									mysekaiShopCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiShopCost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 315:
									mysekaiShops = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 314:
									mysekaiSiteBulkHarvestTargetGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 313:
									mysekaiSiteBulkHarvestTargets = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 312:
									mysekaiSiteBulkHarvests = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 311:
									mysekaiSiteHarvestFixtures = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 310:
									mysekaiFixturePutSounds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePutSound[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 309:
									mysekaiBlueprintTermMysekaiMaterialCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 308:
									mysekaiBlueprintMysekaiMaterialCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 307:
									penlightUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPenlightUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 306:
									mysekaiSystemFixtureTypeIcons = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 305:
									mysekaiSystemFixtures = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSystemFixture[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 304:
									mysekaiToolTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiToolTab[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 303:
									mysekaiMaterialTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMaterialTab[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 302:
									mysekaiItemTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiItemTab[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 301:
									mysekaiFixtureSubGenres = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureSubGenre[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 300:
									mysekaiFixtureMainGenres = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureMainGenre[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 299:
									mysekaiFixtureTabViews = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureTabView[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 298:
									mysekaiFixtureTagGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureTagGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 297:
									mysekaiFixtureTags = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixtureTag[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 296:
									mysekaiCharacterTalkTweetAfterEditHousingLayouts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetAfterEditHousingLayout[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 295:
									mysekaiSiteMysekaiPhenomenaSounds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 294:
									mysekaiFixturePlayerTimelines = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 293:
									mysekaiFixtures = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixture[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 292:
									mysekaiPhenomenaBgms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhenomenaBgm[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 291:
									mysekaiPhenomenaGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhenomenaGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 290:
									mysekaiPhenomenaBackgroundColors = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 289:
									mysekaiPhenomenas = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiPhenomena[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 288:
									mysekaiSiteBgms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteBgm[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 287:
									mysekaiStaminaRecovery = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiStaminaRecovery>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 286:
									mysekaiStaminas = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiStamina[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 285:
									mysekaiFixturePutLimitLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 284:
									mysekaiRankReleases = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRankRelease[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 283:
									mysekaiReleaseConditionIcons = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 282:
									mysekaiGameCharacterUnitGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 281:
									mysekaiBlueprintTerms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprintTerm[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 280:
									mysekaiBlueprints = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiBlueprint[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 279:
									mysekaiTools = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiTool[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 278:
									mysekaiItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 277:
									mysekaiMaterials = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiMaterial[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 276:
									mysekaiSiteLayouts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteLayout[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 275:
									mysekaiSiteGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 274:
									mysekaiSiteLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSiteLevel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 273:
									mysekaiSites = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiSite[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 272:
									customMusicScoreOfficialCreators = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 271:
									customMusicScoreOfficialCreatorProfiles = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 270:
									customMusicScoreDifficultyPlayLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomMusicScoreDifficultyPlayLevel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 269:
									customMusicScoreTags = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomMusicScoreTag[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 268:
									collaborationModes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 267:
									virtualLiveTransitionItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 266:
									virtualLiveGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 265:
									eventTotalPowerLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventTotalPowerLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 264:
									eventMysekaiFixtureGameCharacterPerformanceBonusLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 263:
									eventCardBonusLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventCardBonusLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 262:
									eventSkillScoreUpLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventSkillScoreUpLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 261:
									eventHonorBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventHonorBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 260:
									oneTimeBehaviors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOneTimeBehavior[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 259:
									worldBloomCostume2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomCostume2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 258:
									playerFrameParts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFramePart[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 257:
									playerFrameGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrameGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 256:
									playerFrames = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrame[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 255:
									birthdayPartyScenarios = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyScenario[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 254:
									birthdayPartyMysekaiFixtures = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 253:
									birthdayPartyDeliveryPointBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 252:
									birthdayPartyDeliveryTotalRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 251:
									birthdayPartyDeliveryRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 250:
									birthdayParties = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterBirthdayParty[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 249:
									characterArchiveMysekaiCharacterTalkGroupTags = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroupTag[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 248:
									worldBloomSupportDeckUnitEventLimitedBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 247:
									characterArchiveMysekaiCharacterTalkGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveMysekaiCharacterTalkGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 246:
									subGameCharacterPenlightColors = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 245:
									virtualShopItemFirstPurchaseBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualShopItemFirstPurchaseBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 244:
									billingShopTabChildren = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopTabChildren[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 243:
									billingShopTabParents = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopTabParents[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 242:
									serialCodeItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 241:
									serialCodeCampaigns = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeCampaign[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 240:
									storyMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStoryMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 239:
									areaDecorations = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterAreaDecoration[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 238:
									areaSpiritWorldTrees = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaSpiritWorldTree[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 237:
									materialAutoExchangeMusicVocals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterialAutoExchangeMusicVocals[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 236:
									adRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAdReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 235:
									liveClearVoices = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLiveClearVoice[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 234:
									characterArchiveVoiceTags = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 233:
									characterArchiveVoices = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveVoice[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 232:
									musicSoundTrackCategories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrackCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 231:
									musicSoundTracks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrack[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 230:
									subGameCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSubGameCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 229:
									cardExtras = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExtra[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 228:
									worldBloomChapterRankingRewardRanges = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomRankingRewardRange[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 227:
									worldBloomSupportDeckBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 226:
									another3dmvCutIns = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAnother3dmvCutIn[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 225:
									virtualLiveCheerMessageRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 224:
									virtualItemRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItemRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 223:
									worldBlooms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloom[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 222:
									limitedTimeMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLimitedTimeMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 221:
									paidVirtualLiveShopItemGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLiveShopItemGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 220:
									streamingLiveCategory = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 219:
									paidVirtualLiveShopItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLiveShopItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 218:
									streamingLiveArchives = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveArchive[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 217:
									paidVirtualLives = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLive[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 216:
									characterMissionV2AreaItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterMissionV2AreaItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 215:
									characterMissionV2ParameterGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterMissionV2ParameterGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 214:
									characterMissionV2Exs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterMissionV2Ex[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 213:
									characterMissionV2s = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterMissionV2[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 212:
									limitedTitleScreens = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLimitedTitleScreen[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 211:
									musicOriginals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicOriginal[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 210:
									musicCategories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 209:
									musicAssetVariants = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAssetVariant[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 208:
									virtualLivePamphlets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLivePamphlet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 207:
									rankMatchTierBonusPoints = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchTierBonusPoint[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 206:
									rankMatchSeason = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeason[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 205:
									rankMatchClass = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchClass[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 204:
									rankMatchGrade = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchGrade[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 203:
									rankMatchTier = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchTier[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 202:
									rankMatchBonusPointCondition = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchBonusPointCondition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 201:
									rankMatchPlacement = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchPlacement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 200:
									rankMatchPenalty = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchPenalty[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 199:
									ingameNoteJudgeTechnicalScores = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameNoteJudgeTechnicalScore[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 198:
									clientConfigs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterClientConfig[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 197:
									virtualBoothShops = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualBoothShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 196:
									bondRankUpLive2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondRankUpLive2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 195:
									bondLive2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondLive2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 194:
									bondsRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 193:
									bonds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBond[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 192:
									specialSeasonAreas = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeasonArea[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 191:
									specialSeasons = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeason[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 190:
									bondsHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 189:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 188:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 187:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 186:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 185:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 184:
									friendInvitationCampaigns = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterFriendInvitationCampaign[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 183:
									honorWords = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHonorWord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 182:
									honorBackgrounds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHonorBackground[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 181:
									bondsHonorWords = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsHonorWord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 180:
									streamingLiveTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 179:
									collectionShopTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCollectionShopTab[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 178:
									customProfileGachaShops = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomProfileGachaShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 177:
									customProfileGachas = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 176:
									customProfileUserInterfaceIconResources = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCustomProfileUserInterfaceIconResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 175:
									customProfileMaterialResources = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCustomProfileMaterialResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 174:
									customProfileCharacterIconResources = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCustomProfileCharacterIconResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 173:
									customProfileEtcResources = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 172:
									customProfileMemberResourceExcludeCards = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResourceExcludeCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 171:
									customProfileTextFonts = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterFont[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 170:
									customProfileShapeResources = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 169:
									customProfileMemberStandingPictureResources = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 168:
									customProfileCollectionResources = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 167:
									customProfileStoryBackgroundResources = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 166:
									customProfileGeneralBackgroundResources = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 165:
									customProfilePlayerInfoResources = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 164:
									customProfileTextColors = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.MasterTextColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 163:
									streamingLiveBgms = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveBGM[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 162:
									gameCharacterUnit3dMotions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacterUnit3DMotion[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 161:
									appeals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAppeal[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 160:
									boostPresentCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBoostPresentCost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 159:
									boostPresents = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBoostPresent[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 158:
									eventBreakTimeMysekaiStaminas = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventBreakTimeMysekaiStamina[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 157:
									eventBreakTimes = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventBreakTime[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 156:
									eventMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 155:
									eventCards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 154:
									eventStoryUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStoryUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 153:
									preliminaryTournaments = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPreliminaryTournament[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 152:
									eventExchangeSummaries = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventExchangeSummary[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 151:
									eventStories = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 150:
									eventItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 149:
									eventRarityBonusRates = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventRarityBonusRate[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 148:
									eventShuffleUnitBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventShuffleUnitBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 147:
									eventDeckBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventDeckBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 146:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 145:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 144:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 143:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 142:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 141:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 140:
									events = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEvent[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 139:
									episodeMusicVideoCostumes = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeMusicVideoCostume[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 138:
									episodeBackgroundMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeBackgroundMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 137:
									episodeCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 136:
									boosts = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBoost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 135:
									facilities = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterFacility[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 134:
									gachaTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 133:
									loginBonusLive2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLoginBonusLive2D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 132:
									limitedLoginBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLimitedLoginBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 131:
									beginnerLoginBonusSummaries = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBeginnerLoginBonusSummary[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 130:
									beginnerLoginBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBeginnerLoginBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 129:
									loginBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLoginBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 128:
									liveMissionPasses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLiveMissionPath[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 127:
									colorfulPassV2s = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterColorfulPassV2[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 126:
									colorfulPasses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterColorfulPass[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 125:
									billingProducts = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBiilingProduct[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 124:
									billingShopItemExchangeCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopItemExchangeCost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 123:
									billingShopItemGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopItemGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 122:
									billingShopItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBillingShopItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 121:
									character3ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacter3D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 120:
									ngWords = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterNGWord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 119:
									virtualItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 118:
									virtualShops = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 117:
									avatarCoordinates = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarCoordinate[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 116:
									avatarSkinColors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarSkinColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 115:
									avatarMotions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarMotion[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 114:
									avatarCostumes = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarCostume[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 113:
									avatarAccessories = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarAccessory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 112:
									wordings = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterWording[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 111:
									gameCharacterUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacterUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 110:
									virtualLiveCheerMessageDisplayLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 109:
									panelMissionCampaigns = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPanelMissionCampaign[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 108:
									virtualLiveCheerMessages = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessage[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 107:
									virtualLives = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLive[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 106:
									challengeLivePlayDayRewardPeriods = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLivePlayDayRewardPeriod[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 105:
									challengeLiveCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 104:
									challengeLiveHighScoreRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveHighScoreReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 103:
									challengeLiveStageExs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveStageEx[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 102:
									challengeLiveStages = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveStage[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 101:
									challengeLiveDecks = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveDeck[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 100:
									challengeLives = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLive[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 99:
									honorGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonorGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 98:
									honors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 97:
									characterProfiles = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterProfile[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 96:
									playerRankRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPlayerRankReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 95:
									gachaCeilExchangeSummaries = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCeilExchangeSummary[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 94:
									gachaCeilItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCeilItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 93:
									tips = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTip[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 92:
									areaPlaylists = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaPlaylist[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 91:
									resourceBoxes = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterResourceBox[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 90:
									penlightColors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPenlightColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 89:
									penlights = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPenlight[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 88:
									liveMissionPeriods = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLiveMissionPeriod[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 87:
									liveMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLiveMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 86:
									eventMissionSelectableRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventMissionSelectableReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 85:
									eventMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 84:
									honorMissionTypeOrders = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonorMissionTypeOrder[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 83:
									honorMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonorMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 82:
									beginnerMissionV2s = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBeginnerMissionV2[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 81:
									beginnerMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBeginnerMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 80:
									normalMissions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterNormalMission[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 79:
									systemLive2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSystemLive2D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 78:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 77:
									characterRanks = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterRank[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 76:
									stamps = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStamp[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 75:
									googleAchievements = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGoogleAchievement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 74:
									boostItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBoostItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 73:
									jewelBehaviors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterJewelBehavior[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 72:
									homeExchangeButtons = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHomeExchangeButton[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 71:
									materialExchangeSummaries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 70:
									cardExchangeResources = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExchangeResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 69:
									cardSkillCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardSkillCost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 68:
									masterLessonRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLessonReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 67:
									masterLessons = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLesson[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 66:
									multiLiveLobbies = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMultiLiveLobby[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 65:
									liveStages = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLiveStage[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 64:
									ruleSlides = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRuleSlide[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 63:
									topics = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTopic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 62:
									customProfileCollectionResourceUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 61:
									costume2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 60:
									cardCostume3ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardCostume3D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 59:
									costume3dModelDefaultHairs = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelDefaultHair[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 58:
									costume3dModelNotAvailablePatterns = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 57:
									costume3dModels = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3DModel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 56:
									costume3ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 55:
									configs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterConfig[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 54:
									specialStories = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialStory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 53:
									unitStories = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitStory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 52:
									unitStoryEpisodeGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitStoryEpisodeGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 51:
									levels = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLevel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 50:
									skillPracticeTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkillPracticeTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 49:
									practiceTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPracticeTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 48:
									giftGachaExchanges = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGiftGachaExchange[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 47:
									customProfileGachaTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCustomProfileGachaTabParent[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 46:
									rateChoiceGachaWishes = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterRateChoiceGachaWish[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 45:
									gachaCharacterBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCharacterBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 44:
									gachaFreebieGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaFreebieGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 43:
									gachaBonusRewardItemGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGachaBonusRewardItemGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 42:
									gachaBonusItemReceivableRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 41:
									gachaTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaTabParent[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 40:
									gachaExtras = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaExtra[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 39:
									gachaBonusPoints = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaBonusPoint[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 38:
									gachaBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 37:
									gachas = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGacha[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 36:
									ingameJudgeFrames = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameJudgeFrame[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 35:
									ingameCutinCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameCutinCharacters[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 34:
									ingameCutins = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameCutins[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 33:
									ingameCombos = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameCombos[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 32:
									ingameNoteJudges = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameNoteJudges[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 31:
									ingameNotes = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameNotes[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 30:
									ingamePlayLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngamePlayLevels[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 29:
									materials = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterial[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 28:
									areaItemLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaItemLevel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 27:
									areaItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 26:
									costume3dShopItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3DShopItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 25:
									shopItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterShopItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 24:
									shops = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 23:
									playLevelScores = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPlayLevelScore[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 22:
									releaseConditions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterReleaseCondition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 21:
									musicVideoCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVideoCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 20:
									musicDanceMembers = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicDanceMembers[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 19:
									musicAchievements = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAchievement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 18:
									musicVocals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVocal[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 17:
									musicDifficulties = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicDifficulty[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 16:
									musicCollaborations = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicCollaboration[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 15:
									musicTags = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicTag[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 14:
									musicArtists = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicArtist[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 13:
									musics = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 12:
									cardSupplyGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCardSupplyGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 11:
									cardSupplies = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCardSupply[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 10:
									cardRarities = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardRarity[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 9:
									cardEpisodes = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardEpisode[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 8:
									skills = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkill[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 7:
									cards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 6:
									character2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacter2D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 5:
									areas = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterArea[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 4:
									actionSets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterActionSet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 3:
									unitProfiles = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitProfile[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 2:
									outsideCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOutsideCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 1:
									gameCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								default:
									mysekaiRankObtainedExps = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMysekaiRankObtainedExp[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiRankObtainedExps = null;
					gameCharacters = null;
					outsideCharacters = null;
					unitProfiles = null;
					actionSets = null;
					areas = null;
					character2ds = null;
					cards = null;
					skills = null;
					cardEpisodes = null;
					cardRarities = null;
					cardSupplies = null;
					cardSupplyGroups = null;
					musics = null;
					musicArtists = null;
					musicTags = null;
					musicCollaborations = null;
					musicDifficulties = null;
					musicVocals = null;
					musicAchievements = null;
					musicDanceMembers = null;
					musicVideoCharacters = null;
					releaseConditions = null;
					playLevelScores = null;
					shops = null;
					shopItems = null;
					costume3dShopItems = null;
					areaItems = null;
					areaItemLevels = null;
					materials = null;
					ingamePlayLevels = null;
					ingameNotes = null;
					ingameNoteJudges = null;
					ingameCombos = null;
					ingameCutins = null;
					ingameCutinCharacters = null;
					ingameJudgeFrames = null;
					gachas = null;
					gachaBonuses = null;
					gachaBonusPoints = null;
					gachaExtras = null;
					gachaTabs = null;
					gachaBonusItemReceivableRewards = null;
					gachaBonusRewardItemGroups = null;
					gachaFreebieGroups = null;
					gachaCharacterBonuses = null;
					rateChoiceGachaWishes = null;
					customProfileGachaTabs = null;
					giftGachaExchanges = null;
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
					costume3dModelDefaultHairs = null;
					cardCostume3ds = null;
					costume2ds = null;
					customProfileCollectionResourceUnits = null;
					topics = null;
					ruleSlides = null;
					liveStages = null;
					multiLiveLobbies = null;
					masterLessons = null;
					masterLessonRewards = null;
					cardSkillCosts = null;
					cardExchangeResources = null;
					materialExchangeSummaries = null;
					homeExchangeButtons = null;
					jewelBehaviors = null;
					boostItems = null;
					googleAchievements = null;
					stamps = null;
					characterRanks = null;
					systemLive2ds = null;
					normalMissions = null;
					beginnerMissions = null;
					beginnerMissionV2s = null;
					honorMissions = null;
					honorMissionTypeOrders = null;
					eventMissions = null;
					eventMissionSelectableRewards = null;
					liveMissions = null;
					liveMissionPeriods = null;
					penlights = null;
					penlightColors = null;
					resourceBoxes = null;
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
					virtualLives = null;
					virtualLiveCheerMessages = null;
					panelMissionCampaigns = null;
					virtualLiveCheerMessageDisplayLimits = null;
					gameCharacterUnits = null;
					wordings = null;
					avatarAccessories = null;
					avatarCostumes = null;
					avatarMotions = null;
					avatarSkinColors = null;
					avatarCoordinates = null;
					virtualShops = null;
					virtualItems = null;
					ngWords = null;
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
					eventDeckBonuses = null;
					eventShuffleUnitBonuses = null;
					eventRarityBonusRates = null;
					eventItems = null;
					eventStories = null;
					eventExchangeSummaries = null;
					preliminaryTournaments = null;
					eventStoryUnits = null;
					eventCards = null;
					eventMusics = null;
					eventBreakTimes = null;
					eventBreakTimeMysekaiStaminas = null;
					boostPresents = null;
					boostPresentCosts = null;
					appeals = null;
					gameCharacterUnit3dMotions = null;
					streamingLiveBgms = null;
					customProfileTextColors = null;
					customProfilePlayerInfoResources = null;
					customProfileGeneralBackgroundResources = null;
					customProfileStoryBackgroundResources = null;
					customProfileCollectionResources = null;
					customProfileMemberStandingPictureResources = null;
					customProfileShapeResources = null;
					customProfileTextFonts = null;
					customProfileMemberResourceExcludeCards = null;
					customProfileEtcResources = null;
					customProfileCharacterIconResources = null;
					customProfileMaterialResources = null;
					customProfileUserInterfaceIconResources = null;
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
					bonds = null;
					bondsRewards = null;
					bondLive2ds = null;
					bondRankUpLive2ds = null;
					virtualBoothShops = null;
					clientConfigs = null;
					ingameNoteJudgeTechnicalScores = null;
					rankMatchPenalty = null;
					rankMatchPlacement = null;
					rankMatchBonusPointCondition = null;
					rankMatchTier = null;
					rankMatchGrade = null;
					rankMatchClass = null;
					rankMatchSeason = null;
					rankMatchTierBonusPoints = null;
					virtualLivePamphlets = null;
					musicAssetVariants = null;
					musicCategories = null;
					musicOriginals = null;
					limitedTitleScreens = null;
					characterMissionV2s = null;
					characterMissionV2Exs = null;
					characterMissionV2ParameterGroups = null;
					characterMissionV2AreaItems = null;
					paidVirtualLives = null;
					streamingLiveArchives = null;
					paidVirtualLiveShopItems = null;
					streamingLiveCategory = null;
					paidVirtualLiveShopItemGroups = null;
					limitedTimeMusics = null;
					worldBlooms = null;
					virtualItemRelations = null;
					virtualLiveCheerMessageRelations = null;
					another3dmvCutIns = null;
					worldBloomSupportDeckBonuses = null;
					worldBloomChapterRankingRewardRanges = null;
					cardExtras = null;
					subGameCharacters = null;
					musicSoundTracks = null;
					musicSoundTrackCategories = null;
					characterArchiveVoices = null;
					characterArchiveVoiceTags = null;
					liveClearVoices = null;
					adRewards = null;
					materialAutoExchangeMusicVocals = null;
					areaSpiritWorldTrees = null;
					areaDecorations = null;
					storyMissions = null;
					serialCodeCampaigns = null;
					serialCodeItems = null;
					billingShopTabParents = null;
					billingShopTabChildren = null;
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
					mysekaiSites = null;
					mysekaiSiteLevels = null;
					mysekaiSiteGroups = null;
					mysekaiSiteLayouts = null;
					mysekaiMaterials = null;
					mysekaiItems = null;
					mysekaiTools = null;
					mysekaiBlueprints = null;
					mysekaiBlueprintTerms = null;
					mysekaiGameCharacterUnitGroups = null;
					mysekaiReleaseConditionIcons = null;
					mysekaiRankReleases = null;
					mysekaiFixturePutLimitLevels = null;
					mysekaiStaminas = null;
					mysekaiStaminaRecovery = null;
					mysekaiSiteBgms = null;
					mysekaiPhenomenas = null;
					mysekaiPhenomenaBackgroundColors = null;
					mysekaiPhenomenaGroups = null;
					mysekaiPhenomenaBgms = null;
					mysekaiFixtures = null;
					mysekaiFixturePlayerTimelines = null;
					mysekaiSiteMysekaiPhenomenaSounds = null;
					mysekaiCharacterTalkTweetAfterEditHousingLayouts = null;
					mysekaiFixtureTags = null;
					mysekaiFixtureTagGroups = null;
					mysekaiFixtureTabViews = null;
					mysekaiFixtureMainGenres = null;
					mysekaiFixtureSubGenres = null;
					mysekaiItemTabs = null;
					mysekaiMaterialTabs = null;
					mysekaiToolTabs = null;
					mysekaiSystemFixtures = null;
					mysekaiSystemFixtureTypeIcons = null;
					penlightUnits = null;
					mysekaiBlueprintMysekaiMaterialCosts = null;
					mysekaiBlueprintTermMysekaiMaterialCosts = null;
					mysekaiFixturePutSounds = null;
					mysekaiSiteHarvestFixtures = null;
					mysekaiSiteBulkHarvests = null;
					mysekaiSiteBulkHarvestTargets = null;
					mysekaiSiteBulkHarvestTargetGroups = null;
					mysekaiShops = null;
					mysekaiShopCosts = null;
					mysekaiCharacterTalks = null;
					mysekaiRefreshTimePeriods = null;
					mysekaiTutorialTalks = null;
					mysekaiTutorialCutScenes = null;
					mysekaiTutorialMysekaiCharacterTalkFixtureUniques = null;
					mysekaiCharacterTalkMotions = null;
					mysekaiCharacterTalkNoTalkMysekaiFixtureActions = null;
					mysekaiCutScenes = null;
					mysekaiCharacterTalkTogetherCommunications = null;
					mysekaiCharacterTalkTweets = null;
					mysekaiCharacterTalkTweetGreetings = null;
					mysekaiCharacterTalkTweetGreetingConditions = null;
					mysekaiPhenomenaTimePeriodTypeIntValues = null;
					mysekaiCharacterTalkTweetWithoutRelatedTalks = null;
					mysekaiCharacterTalkTweetHousingRoomSiteEntries = null;
					mysekaiCharacterTalkConditions = null;
					mysekaiCharacterTalkConditionGroups = null;
					mysekaiCharacterTalkFixtureCommonTweetGroups = null;
					mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = null;
					mysekaiCharacterTalkFixtureCommons = null;
					mysekaiCharacterTalkFixtureTimelines = null;
					mysekaiCharacterTalkSomeCharacterTalks = null;
					mysekaiCharacterTalkPreActions = null;
					mysekaiCharacterTalkTerms = null;
					mysekaiFixtureTogetherCommunications = null;
					mysekaiPhotoGameCharacterUnitCalls = null;
					mysekaiGates = null;
					mysekaiGateLevels = null;
					mysekaiGateMaterialGroups = null;
					mysekaiGateCharacterVisitCountRates = null;
					mysekaiGateCharacterLotteries = null;
					mysekaiGateSkins = null;
					mysekaiGateCommonSkins = null;
					mysekaiGateUnitSkins = null;
					mysekaiGateRefreshSchedules = null;
					mysekaiCustomFixtures = null;
					mysekaiFixturePlants = null;
					mysekaiRanks = null;
					mysekaiMusicRecords = null;
					mysekaiMaterialGameCharacterRelations = null;
					mysekaiBlueprintMysekaiCanvasRelations = null;
					cardMysekaiCanvasBonuses = null;
					mysekaiFixtureOnlyDisassembleMaterials = null;
					mysekaiRecycleResources = null;
					mysekaiSiteHousingPreset = null;
					mysekaiSiteHousingLayoutUnavailableZones = null;
					mysekaiSiteHousingPresetGroups = null;
					mysekaiConvertItems = null;
					mysekaiConvertItemTabs = null;
					mysekaiConvertItemObtainMysekaiBlueprints = null;
					mysekaiConvertItemObtainMysekaiMusicRecords = null;
					mysekaiConvertItemObtainMysekaiBlueprintChoices = null;
					mysekaiConvertFixtureLevelReleases = null;
					mysekaiConvertFixtureSlot = null;
					mysekaiMusicRecordCategories = null;
					mysekaiFixturePossessions = null;
					mysekaiMaterialPossessions = null;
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
					mysekaiCharacterTalkActionPoints = null;
					mysekaiTutorialUseResources = null;
					mysekaiTutorialMysekaiStaminaLimits = null;
					mysekaiTutorialMysekaiSiteHarvestFixtureGroups = null;
					mysekaiMissionMysekaiFixtureGroups = null;
					mysekaiReleaseElements = null;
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
				suiteMaster = new global::Sekai.SuiteMaster();
				suiteMaster.mysekaiRankObtainedExps = mysekaiRankObtainedExps;
				suiteMaster.gameCharacters = gameCharacters;
				suiteMaster.outsideCharacters = outsideCharacters;
				suiteMaster.unitProfiles = unitProfiles;
				suiteMaster.actionSets = actionSets;
				suiteMaster.areas = areas;
				suiteMaster.character2ds = character2ds;
				suiteMaster.cards = cards;
				suiteMaster.skills = skills;
				suiteMaster.cardEpisodes = cardEpisodes;
				suiteMaster.cardRarities = cardRarities;
				suiteMaster.cardSupplies = cardSupplies;
				suiteMaster.cardSupplyGroups = cardSupplyGroups;
				suiteMaster.musics = musics;
				suiteMaster.musicArtists = musicArtists;
				suiteMaster.musicTags = musicTags;
				suiteMaster.musicCollaborations = musicCollaborations;
				suiteMaster.musicDifficulties = musicDifficulties;
				suiteMaster.musicVocals = musicVocals;
				suiteMaster.musicAchievements = musicAchievements;
				suiteMaster.musicDanceMembers = musicDanceMembers;
				suiteMaster.musicVideoCharacters = musicVideoCharacters;
				suiteMaster.releaseConditions = releaseConditions;
				suiteMaster.playLevelScores = playLevelScores;
				suiteMaster.shops = shops;
				suiteMaster.shopItems = shopItems;
				suiteMaster.costume3dShopItems = costume3dShopItems;
				suiteMaster.areaItems = areaItems;
				suiteMaster.areaItemLevels = areaItemLevels;
				suiteMaster.materials = materials;
				suiteMaster.ingamePlayLevels = ingamePlayLevels;
				suiteMaster.ingameNotes = ingameNotes;
				suiteMaster.ingameNoteJudges = ingameNoteJudges;
				suiteMaster.ingameCombos = ingameCombos;
				suiteMaster.ingameCutins = ingameCutins;
				suiteMaster.ingameCutinCharacters = ingameCutinCharacters;
				suiteMaster.ingameJudgeFrames = ingameJudgeFrames;
				suiteMaster.gachas = gachas;
				suiteMaster.gachaBonuses = gachaBonuses;
				suiteMaster.gachaBonusPoints = gachaBonusPoints;
				suiteMaster.gachaExtras = gachaExtras;
				suiteMaster.gachaTabs = gachaTabs;
				suiteMaster.gachaBonusItemReceivableRewards = gachaBonusItemReceivableRewards;
				suiteMaster.gachaBonusRewardItemGroups = gachaBonusRewardItemGroups;
				suiteMaster.gachaFreebieGroups = gachaFreebieGroups;
				suiteMaster.gachaCharacterBonuses = gachaCharacterBonuses;
				suiteMaster.rateChoiceGachaWishes = rateChoiceGachaWishes;
				suiteMaster.customProfileGachaTabs = customProfileGachaTabs;
				suiteMaster.giftGachaExchanges = giftGachaExchanges;
				suiteMaster.practiceTickets = practiceTickets;
				suiteMaster.skillPracticeTickets = skillPracticeTickets;
				suiteMaster.levels = levels;
				suiteMaster.unitStoryEpisodeGroups = unitStoryEpisodeGroups;
				suiteMaster.unitStories = unitStories;
				suiteMaster.specialStories = specialStories;
				suiteMaster.configs = configs;
				suiteMaster.costume3ds = costume3ds;
				suiteMaster.costume3dModels = costume3dModels;
				suiteMaster.costume3dModelNotAvailablePatterns = costume3dModelNotAvailablePatterns;
				suiteMaster.costume3dModelDefaultHairs = costume3dModelDefaultHairs;
				suiteMaster.cardCostume3ds = cardCostume3ds;
				suiteMaster.costume2ds = costume2ds;
				suiteMaster.customProfileCollectionResourceUnits = customProfileCollectionResourceUnits;
				suiteMaster.topics = topics;
				suiteMaster.ruleSlides = ruleSlides;
				suiteMaster.liveStages = liveStages;
				suiteMaster.multiLiveLobbies = multiLiveLobbies;
				suiteMaster.masterLessons = masterLessons;
				suiteMaster.masterLessonRewards = masterLessonRewards;
				suiteMaster.cardSkillCosts = cardSkillCosts;
				suiteMaster.cardExchangeResources = cardExchangeResources;
				suiteMaster.materialExchangeSummaries = materialExchangeSummaries;
				suiteMaster.homeExchangeButtons = homeExchangeButtons;
				suiteMaster.jewelBehaviors = jewelBehaviors;
				suiteMaster.boostItems = boostItems;
				suiteMaster.googleAchievements = googleAchievements;
				suiteMaster.stamps = stamps;
				suiteMaster.characterRanks = characterRanks;
				suiteMaster.systemLive2ds = systemLive2ds;
				suiteMaster.normalMissions = normalMissions;
				suiteMaster.beginnerMissions = beginnerMissions;
				suiteMaster.beginnerMissionV2s = beginnerMissionV2s;
				suiteMaster.honorMissions = honorMissions;
				suiteMaster.honorMissionTypeOrders = honorMissionTypeOrders;
				suiteMaster.eventMissions = eventMissions;
				suiteMaster.EventMissionSelectableRewards = eventMissionSelectableRewards;
				suiteMaster.liveMissions = liveMissions;
				suiteMaster.liveMissionPeriods = liveMissionPeriods;
				suiteMaster.penlights = penlights;
				suiteMaster.penlightColors = penlightColors;
				suiteMaster.resourceBoxes = resourceBoxes;
				suiteMaster.areaPlaylists = areaPlaylists;
				suiteMaster.tips = tips;
				suiteMaster.gachaCeilItems = gachaCeilItems;
				suiteMaster.gachaCeilExchangeSummaries = gachaCeilExchangeSummaries;
				suiteMaster.playerRankRewards = playerRankRewards;
				suiteMaster.characterProfiles = characterProfiles;
				suiteMaster.honors = honors;
				suiteMaster.honorGroups = honorGroups;
				suiteMaster.challengeLives = challengeLives;
				suiteMaster.challengeLiveDecks = challengeLiveDecks;
				suiteMaster.challengeLiveStages = challengeLiveStages;
				suiteMaster.challengeLiveStageExs = challengeLiveStageExs;
				suiteMaster.challengeLiveHighScoreRewards = challengeLiveHighScoreRewards;
				suiteMaster.challengeLiveCharacters = challengeLiveCharacters;
				suiteMaster.challengeLivePlayDayRewardPeriods = challengeLivePlayDayRewardPeriods;
				suiteMaster.virtualLives = virtualLives;
				suiteMaster.virtualLiveCheerMessages = virtualLiveCheerMessages;
				suiteMaster.panelMissionCampaigns = panelMissionCampaigns;
				suiteMaster.virtualLiveCheerMessageDisplayLimits = virtualLiveCheerMessageDisplayLimits;
				suiteMaster.gameCharacterUnits = gameCharacterUnits;
				suiteMaster.wordings = wordings;
				suiteMaster.avatarAccessories = avatarAccessories;
				suiteMaster.avatarCostumes = avatarCostumes;
				suiteMaster.avatarMotions = avatarMotions;
				suiteMaster.avatarSkinColors = avatarSkinColors;
				suiteMaster.avatarCoordinates = avatarCoordinates;
				suiteMaster.virtualShops = virtualShops;
				suiteMaster.virtualItems = virtualItems;
				suiteMaster.ngWords = ngWords;
				suiteMaster.character3ds = character3ds;
				suiteMaster.billingShopItems = billingShopItems;
				suiteMaster.billingShopItemGroups = billingShopItemGroups;
				suiteMaster.billingShopItemExchangeCosts = billingShopItemExchangeCosts;
				suiteMaster.billingProducts = billingProducts;
				suiteMaster.colorfulPasses = colorfulPasses;
				suiteMaster.colorfulPassV2s = colorfulPassV2s;
				suiteMaster.liveMissionPasses = liveMissionPasses;
				suiteMaster.loginBonuses = loginBonuses;
				suiteMaster.beginnerLoginBonuses = beginnerLoginBonuses;
				suiteMaster.beginnerLoginBonusSummaries = beginnerLoginBonusSummaries;
				suiteMaster.limitedLoginBonuses = limitedLoginBonuses;
				suiteMaster.loginBonusLive2ds = loginBonusLive2ds;
				suiteMaster.gachaTickets = gachaTickets;
				suiteMaster.facilities = facilities;
				suiteMaster.boosts = boosts;
				suiteMaster.episodeCharacters = episodeCharacters;
				suiteMaster.episodeBackgroundMusics = episodeBackgroundMusics;
				suiteMaster.episodeMusicVideoCostumes = episodeMusicVideoCostumes;
				suiteMaster.events = events;
				suiteMaster.eventDeckBonuses = eventDeckBonuses;
				suiteMaster.eventShuffleUnitBonuses = eventShuffleUnitBonuses;
				suiteMaster.eventRarityBonusRates = eventRarityBonusRates;
				suiteMaster.eventItems = eventItems;
				suiteMaster.eventStories = eventStories;
				suiteMaster.eventExchangeSummaries = eventExchangeSummaries;
				suiteMaster.preliminaryTournaments = preliminaryTournaments;
				suiteMaster.eventStoryUnits = eventStoryUnits;
				suiteMaster.eventCards = eventCards;
				suiteMaster.eventMusics = eventMusics;
				suiteMaster.eventBreakTimes = eventBreakTimes;
				suiteMaster.eventBreakTimeMysekaiStaminas = eventBreakTimeMysekaiStaminas;
				suiteMaster.boostPresents = boostPresents;
				suiteMaster.boostPresentCosts = boostPresentCosts;
				suiteMaster.appeals = appeals;
				suiteMaster.gameCharacterUnit3dMotions = gameCharacterUnit3dMotions;
				suiteMaster.streamingLiveBgms = streamingLiveBgms;
				suiteMaster.customProfileTextColors = customProfileTextColors;
				suiteMaster.customProfilePlayerInfoResources = customProfilePlayerInfoResources;
				suiteMaster.customProfileGeneralBackgroundResources = customProfileGeneralBackgroundResources;
				suiteMaster.customProfileStoryBackgroundResources = customProfileStoryBackgroundResources;
				suiteMaster.customProfileCollectionResources = customProfileCollectionResources;
				suiteMaster.customProfileMemberStandingPictureResources = customProfileMemberStandingPictureResources;
				suiteMaster.customProfileShapeResources = customProfileShapeResources;
				suiteMaster.customProfileTextFonts = customProfileTextFonts;
				suiteMaster.customProfileMemberResourceExcludeCards = customProfileMemberResourceExcludeCards;
				suiteMaster.customProfileEtcResources = customProfileEtcResources;
				suiteMaster.customProfileCharacterIconResources = customProfileCharacterIconResources;
				suiteMaster.customProfileMaterialResources = customProfileMaterialResources;
				suiteMaster.customProfileUserInterfaceIconResources = customProfileUserInterfaceIconResources;
				suiteMaster.customProfileGachas = customProfileGachas;
				suiteMaster.customProfileGachaShops = customProfileGachaShops;
				suiteMaster.collectionShopTabs = collectionShopTabs;
				suiteMaster.streamingLiveTickets = streamingLiveTickets;
				suiteMaster.bondsHonorWords = bondsHonorWords;
				suiteMaster.honorBackgrounds = honorBackgrounds;
				suiteMaster.honorWords = honorWords;
				suiteMaster.friendInvitationCampaigns = friendInvitationCampaigns;
				suiteMaster.bondsHonors = bondsHonors;
				suiteMaster.specialSeasons = specialSeasons;
				suiteMaster.specialSeasonAreas = specialSeasonAreas;
				suiteMaster.bonds = bonds;
				suiteMaster.bondsRewards = bondsRewards;
				suiteMaster.bondLive2ds = bondLive2ds;
				suiteMaster.bondRankUpLive2ds = bondRankUpLive2ds;
				suiteMaster.virtualBoothShops = virtualBoothShops;
				suiteMaster.clientConfigs = clientConfigs;
				suiteMaster.ingameNoteJudgeTechnicalScores = ingameNoteJudgeTechnicalScores;
				suiteMaster.rankMatchPenalty = rankMatchPenalty;
				suiteMaster.rankMatchPlacement = rankMatchPlacement;
				suiteMaster.rankMatchBonusPointCondition = rankMatchBonusPointCondition;
				suiteMaster.rankMatchTier = rankMatchTier;
				suiteMaster.rankMatchGrade = rankMatchGrade;
				suiteMaster.rankMatchClass = rankMatchClass;
				suiteMaster.rankMatchSeason = rankMatchSeason;
				suiteMaster.rankMatchTierBonusPoints = rankMatchTierBonusPoints;
				suiteMaster.virtualLivePamphlets = virtualLivePamphlets;
				suiteMaster.musicAssetVariants = musicAssetVariants;
				suiteMaster.musicCategories = musicCategories;
				suiteMaster.musicOriginals = musicOriginals;
				suiteMaster.limitedTitleScreens = limitedTitleScreens;
				suiteMaster.characterMissionV2s = characterMissionV2s;
				suiteMaster.characterMissionV2Exs = characterMissionV2Exs;
				suiteMaster.characterMissionV2ParameterGroups = characterMissionV2ParameterGroups;
				suiteMaster.characterMissionV2AreaItems = characterMissionV2AreaItems;
				suiteMaster.paidVirtualLives = paidVirtualLives;
				suiteMaster.streamingLiveArchives = streamingLiveArchives;
				suiteMaster.paidVirtualLiveShopItems = paidVirtualLiveShopItems;
				suiteMaster.streamingLiveCategory = streamingLiveCategory;
				suiteMaster.paidVirtualLiveShopItemGroups = paidVirtualLiveShopItemGroups;
				suiteMaster.limitedTimeMusics = limitedTimeMusics;
				suiteMaster.worldBlooms = worldBlooms;
				suiteMaster.virtualItemRelations = virtualItemRelations;
				suiteMaster.virtualLiveCheerMessageRelations = virtualLiveCheerMessageRelations;
				suiteMaster.another3dmvCutIns = another3dmvCutIns;
				suiteMaster.worldBloomSupportDeckBonuses = worldBloomSupportDeckBonuses;
				suiteMaster.worldBloomChapterRankingRewardRanges = worldBloomChapterRankingRewardRanges;
				suiteMaster.cardExtras = cardExtras;
				suiteMaster.subGameCharacters = subGameCharacters;
				suiteMaster.musicSoundTracks = musicSoundTracks;
				suiteMaster.musicSoundTrackCategories = musicSoundTrackCategories;
				suiteMaster.characterArchiveVoices = characterArchiveVoices;
				suiteMaster.characterArchiveVoiceTags = characterArchiveVoiceTags;
				suiteMaster.liveClearVoices = liveClearVoices;
				suiteMaster.adRewards = adRewards;
				suiteMaster.materialAutoExchangeMusicVocals = materialAutoExchangeMusicVocals;
				suiteMaster.areaSpiritWorldTrees = areaSpiritWorldTrees;
				suiteMaster.areaDecorations = areaDecorations;
				suiteMaster.storyMissions = storyMissions;
				suiteMaster.serialCodeCampaigns = serialCodeCampaigns;
				suiteMaster.serialCodeItems = serialCodeItems;
				suiteMaster.billingShopTabParents = billingShopTabParents;
				suiteMaster.billingShopTabChildren = billingShopTabChildren;
				suiteMaster.virtualShopItemFirstPurchaseBonuses = virtualShopItemFirstPurchaseBonuses;
				suiteMaster.subGameCharacterPenlightColors = subGameCharacterPenlightColors;
				suiteMaster.characterArchiveMysekaiCharacterTalkGroups = characterArchiveMysekaiCharacterTalkGroups;
				suiteMaster.worldBloomSupportDeckUnitEventLimitedBonuses = worldBloomSupportDeckUnitEventLimitedBonuses;
				suiteMaster.characterArchiveMysekaiCharacterTalkGroupTags = characterArchiveMysekaiCharacterTalkGroupTags;
				suiteMaster.birthdayParties = birthdayParties;
				suiteMaster.birthdayPartyDeliveryRewards = birthdayPartyDeliveryRewards;
				suiteMaster.birthdayPartyDeliveryTotalRewards = birthdayPartyDeliveryTotalRewards;
				suiteMaster.birthdayPartyDeliveryPointBonuses = birthdayPartyDeliveryPointBonuses;
				suiteMaster.birthdayPartyMysekaiFixtures = birthdayPartyMysekaiFixtures;
				suiteMaster.birthdayPartyScenarios = birthdayPartyScenarios;
				suiteMaster.playerFrames = playerFrames;
				suiteMaster.playerFrameGroups = playerFrameGroups;
				suiteMaster.playerFrameParts = playerFrameParts;
				suiteMaster.worldBloomCostume2ds = worldBloomCostume2ds;
				suiteMaster.oneTimeBehaviors = oneTimeBehaviors;
				suiteMaster.eventHonorBonuses = eventHonorBonuses;
				suiteMaster.eventSkillScoreUpLimits = eventSkillScoreUpLimits;
				suiteMaster.eventCardBonusLimits = eventCardBonusLimits;
				suiteMaster.eventMysekaiFixtureGameCharacterPerformanceBonusLimits = eventMysekaiFixtureGameCharacterPerformanceBonusLimits;
				suiteMaster.eventTotalPowerLimits = eventTotalPowerLimits;
				suiteMaster.virtualLiveGroups = virtualLiveGroups;
				suiteMaster.virtualLiveTransitionItems = virtualLiveTransitionItems;
				suiteMaster.collaborationModes = collaborationModes;
				suiteMaster.customMusicScoreTags = customMusicScoreTags;
				suiteMaster.customMusicScoreDifficultyPlayLevels = customMusicScoreDifficultyPlayLevels;
				suiteMaster.customMusicScoreOfficialCreatorProfiles = customMusicScoreOfficialCreatorProfiles;
				suiteMaster.customMusicScoreOfficialCreators = customMusicScoreOfficialCreators;
				suiteMaster.mysekaiSites = mysekaiSites;
				suiteMaster.mysekaiSiteLevels = mysekaiSiteLevels;
				suiteMaster.mysekaiSiteGroups = mysekaiSiteGroups;
				suiteMaster.mysekaiSiteLayouts = mysekaiSiteLayouts;
				suiteMaster.mysekaiMaterials = mysekaiMaterials;
				suiteMaster.mysekaiItems = mysekaiItems;
				suiteMaster.mysekaiTools = mysekaiTools;
				suiteMaster.mysekaiBlueprints = mysekaiBlueprints;
				suiteMaster.mysekaiBlueprintTerms = mysekaiBlueprintTerms;
				suiteMaster.mysekaiGameCharacterUnitGroups = mysekaiGameCharacterUnitGroups;
				suiteMaster.mysekaiReleaseConditionIcons = mysekaiReleaseConditionIcons;
				suiteMaster.mysekaiRankReleases = mysekaiRankReleases;
				suiteMaster.mysekaiFixturePutLimitLevels = mysekaiFixturePutLimitLevels;
				suiteMaster.mysekaiStaminas = mysekaiStaminas;
				suiteMaster.mysekaiStaminaRecovery = mysekaiStaminaRecovery;
				suiteMaster.mysekaiSiteBgms = mysekaiSiteBgms;
				suiteMaster.mysekaiPhenomenas = mysekaiPhenomenas;
				suiteMaster.mysekaiPhenomenaBackgroundColors = mysekaiPhenomenaBackgroundColors;
				suiteMaster.mysekaiPhenomenaGroups = mysekaiPhenomenaGroups;
				suiteMaster.mysekaiPhenomenaBgms = mysekaiPhenomenaBgms;
				suiteMaster.mysekaiFixtures = mysekaiFixtures;
				suiteMaster.mysekaiFixturePlayerTimelines = mysekaiFixturePlayerTimelines;
				suiteMaster.mysekaiSiteMysekaiPhenomenaSounds = mysekaiSiteMysekaiPhenomenaSounds;
				suiteMaster.mysekaiCharacterTalkTweetAfterEditHousingLayouts = mysekaiCharacterTalkTweetAfterEditHousingLayouts;
				suiteMaster.mysekaiFixtureTags = mysekaiFixtureTags;
				suiteMaster.mysekaiFixtureTagGroups = mysekaiFixtureTagGroups;
				suiteMaster.mysekaiFixtureTabViews = mysekaiFixtureTabViews;
				suiteMaster.mysekaiFixtureMainGenres = mysekaiFixtureMainGenres;
				suiteMaster.mysekaiFixtureSubGenres = mysekaiFixtureSubGenres;
				suiteMaster.mysekaiItemTabs = mysekaiItemTabs;
				suiteMaster.mysekaiMaterialTabs = mysekaiMaterialTabs;
				suiteMaster.mysekaiToolTabs = mysekaiToolTabs;
				suiteMaster.mysekaiSystemFixtures = mysekaiSystemFixtures;
				suiteMaster.mysekaiSystemFixtureTypeIcons = mysekaiSystemFixtureTypeIcons;
				suiteMaster.penlightUnits = penlightUnits;
				suiteMaster.mysekaiBlueprintMysekaiMaterialCosts = mysekaiBlueprintMysekaiMaterialCosts;
				suiteMaster.mysekaiBlueprintTermMysekaiMaterialCosts = mysekaiBlueprintTermMysekaiMaterialCosts;
				suiteMaster.mysekaiFixturePutSounds = mysekaiFixturePutSounds;
				suiteMaster.mysekaiSiteHarvestFixtures = mysekaiSiteHarvestFixtures;
				suiteMaster.mysekaiSiteBulkHarvests = mysekaiSiteBulkHarvests;
				suiteMaster.mysekaiSiteBulkHarvestTargets = mysekaiSiteBulkHarvestTargets;
				suiteMaster.mysekaiSiteBulkHarvestTargetGroups = mysekaiSiteBulkHarvestTargetGroups;
				suiteMaster.mysekaiShops = mysekaiShops;
				suiteMaster.mysekaiShopCosts = mysekaiShopCosts;
				suiteMaster.mysekaiCharacterTalks = mysekaiCharacterTalks;
				suiteMaster.mysekaiRefreshTimePeriods = mysekaiRefreshTimePeriods;
				suiteMaster.mysekaiTutorialTalks = mysekaiTutorialTalks;
				suiteMaster.mysekaiTutorialCutScenes = mysekaiTutorialCutScenes;
				suiteMaster.mysekaiTutorialMysekaiCharacterTalkFixtureUniques = mysekaiTutorialMysekaiCharacterTalkFixtureUniques;
				suiteMaster.mysekaiCharacterTalkMotions = mysekaiCharacterTalkMotions;
				suiteMaster.mysekaiCharacterTalkNoTalkMysekaiFixtureActions = mysekaiCharacterTalkNoTalkMysekaiFixtureActions;
				suiteMaster.mysekaiCutScenes = mysekaiCutScenes;
				suiteMaster.mysekaiCharacterTalkTogetherCommunications = mysekaiCharacterTalkTogetherCommunications;
				suiteMaster.mysekaiCharacterTalkTweets = mysekaiCharacterTalkTweets;
				suiteMaster.mysekaiCharacterTalkTweetGreetings = mysekaiCharacterTalkTweetGreetings;
				suiteMaster.mysekaiCharacterTalkTweetGreetingConditions = mysekaiCharacterTalkTweetGreetingConditions;
				suiteMaster.mysekaiPhenomenaTimePeriodTypeIntValues = mysekaiPhenomenaTimePeriodTypeIntValues;
				suiteMaster.mysekaiCharacterTalkTweetWithoutRelatedTalks = mysekaiCharacterTalkTweetWithoutRelatedTalks;
				suiteMaster.mysekaiCharacterTalkTweetHousingRoomSiteEntries = mysekaiCharacterTalkTweetHousingRoomSiteEntries;
				suiteMaster.mysekaiCharacterTalkConditions = mysekaiCharacterTalkConditions;
				suiteMaster.mysekaiCharacterTalkConditionGroups = mysekaiCharacterTalkConditionGroups;
				suiteMaster.mysekaiCharacterTalkFixtureCommonTweetGroups = mysekaiCharacterTalkFixtureCommonTweetGroups;
				suiteMaster.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups = mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups;
				suiteMaster.mysekaiCharacterTalkFixtureCommons = mysekaiCharacterTalkFixtureCommons;
				suiteMaster.mysekaiCharacterTalkFixtureTimelines = mysekaiCharacterTalkFixtureTimelines;
				suiteMaster.mysekaiCharacterTalkSomeCharacterTalks = mysekaiCharacterTalkSomeCharacterTalks;
				suiteMaster.mysekaiCharacterTalkPreActions = mysekaiCharacterTalkPreActions;
				suiteMaster.mysekaiCharacterTalkTerms = mysekaiCharacterTalkTerms;
				suiteMaster.mysekaiFixtureTogetherCommunications = mysekaiFixtureTogetherCommunications;
				suiteMaster.mysekaiPhotoGameCharacterUnitCalls = mysekaiPhotoGameCharacterUnitCalls;
				suiteMaster.mysekaiGates = mysekaiGates;
				suiteMaster.mysekaiGateLevels = mysekaiGateLevels;
				suiteMaster.mysekaiGateMaterialGroups = mysekaiGateMaterialGroups;
				suiteMaster.mysekaiGateCharacterVisitCountRates = mysekaiGateCharacterVisitCountRates;
				suiteMaster.mysekaiGateCharacterLotteries = mysekaiGateCharacterLotteries;
				suiteMaster.mysekaiGateSkins = mysekaiGateSkins;
				suiteMaster.mysekaiGateCommonSkins = mysekaiGateCommonSkins;
				suiteMaster.mysekaiGateUnitSkins = mysekaiGateUnitSkins;
				suiteMaster.mysekaiGateRefreshSchedules = mysekaiGateRefreshSchedules;
				suiteMaster.mysekaiCustomFixtures = mysekaiCustomFixtures;
				suiteMaster.mysekaiFixturePlants = mysekaiFixturePlants;
				suiteMaster.mysekaiRanks = mysekaiRanks;
				suiteMaster.mysekaiMusicRecords = mysekaiMusicRecords;
				suiteMaster.mysekaiMaterialGameCharacterRelations = mysekaiMaterialGameCharacterRelations;
				suiteMaster.mysekaiBlueprintMysekaiCanvasRelations = mysekaiBlueprintMysekaiCanvasRelations;
				suiteMaster.cardMysekaiCanvasBonuses = cardMysekaiCanvasBonuses;
				suiteMaster.mysekaiFixtureOnlyDisassembleMaterials = mysekaiFixtureOnlyDisassembleMaterials;
				suiteMaster.mysekaiRecycleResources = mysekaiRecycleResources;
				suiteMaster.mysekaiSiteHousingPreset = mysekaiSiteHousingPreset;
				suiteMaster.mysekaiSiteHousingLayoutUnavailableZones = mysekaiSiteHousingLayoutUnavailableZones;
				suiteMaster.mysekaiSiteHousingPresetGroups = mysekaiSiteHousingPresetGroups;
				suiteMaster.mysekaiConvertItems = mysekaiConvertItems;
				suiteMaster.mysekaiConvertItemTabs = mysekaiConvertItemTabs;
				suiteMaster.mysekaiConvertItemObtainMysekaiBlueprints = mysekaiConvertItemObtainMysekaiBlueprints;
				suiteMaster.mysekaiConvertItemObtainMysekaiMusicRecords = mysekaiConvertItemObtainMysekaiMusicRecords;
				suiteMaster.mysekaiConvertItemObtainMysekaiBlueprintChoices = mysekaiConvertItemObtainMysekaiBlueprintChoices;
				suiteMaster.mysekaiConvertFixtureLevelReleases = mysekaiConvertFixtureLevelReleases;
				suiteMaster.mysekaiConvertFixtureSlot = mysekaiConvertFixtureSlot;
				suiteMaster.mysekaiMusicRecordCategories = mysekaiMusicRecordCategories;
				suiteMaster.mysekaiFixturePossessions = mysekaiFixturePossessions;
				suiteMaster.mysekaiMaterialPossessions = mysekaiMaterialPossessions;
				suiteMaster.mysekaiPhotoDecorations = mysekaiPhotoDecorations;
				suiteMaster.mysekaiPhotoEffects = mysekaiPhotoEffects;
				suiteMaster.mysekaiNormalMissionSheets = mysekaiNormalMissionSheets;
				suiteMaster.mysekaiNormalMissions = mysekaiNormalMissions;
				suiteMaster.mysekaiNormalMissionRewards = mysekaiNormalMissionRewards;
				suiteMaster.mysekaiNormalMissionRewardMysekaiRankObtainedExps = mysekaiNormalMissionRewardMysekaiRankObtainedExps;
				suiteMaster.mysekaiColorfulpass = mysekaiColorfulpass;
				suiteMaster.mysekaiMissionPasses = mysekaiMissionPasses;
				suiteMaster.mysekaiLiveMissionRewardGameCharacters = mysekaiLiveMissionRewardGameCharacters;
				suiteMaster.mysekaiLiveMissionRewardMysekaiFixtures = mysekaiLiveMissionRewardMysekaiFixtures;
				suiteMaster.mysekaiFixtureMysekaiFixtureLabelRelations = mysekaiFixtureMysekaiFixtureLabelRelations;
				suiteMaster.mysekaiFixtureLabels = mysekaiFixtureLabels;
				suiteMaster.mysekaiBlueprintShops = mysekaiBlueprintShops;
				suiteMaster.mysekaiSiteFootsteps = mysekaiSiteFootsteps;
				suiteMaster.mysekaiFixtureFootsteps = mysekaiFixtureFootsteps;
				suiteMaster.mysekaiCharacterTalkActionPoints = mysekaiCharacterTalkActionPoints;
				suiteMaster.mysekaiTutorialUseResources = mysekaiTutorialUseResources;
				suiteMaster.mysekaiTutorialMysekaiStaminaLimits = mysekaiTutorialMysekaiStaminaLimits;
				suiteMaster.mysekaiTutorialMysekaiSiteHarvestFixtureGroups = mysekaiTutorialMysekaiSiteHarvestFixtureGroups;
				suiteMaster.mysekaiMissionMysekaiFixtureGroups = mysekaiMissionMysekaiFixtureGroups;
				suiteMaster.mysekaiReleaseElements = mysekaiReleaseElements;
				suiteMaster.mysekaiFixtureGameCharacterGroupPerformanceBonuses = mysekaiFixtureGameCharacterGroupPerformanceBonuses;
				suiteMaster.mysekaiFixtureGameCharacterPerformanceBonusLimit = mysekaiFixtureGameCharacterPerformanceBonusLimit;
				suiteMaster.mysekaiFixtureGameCharacterGroups = mysekaiFixtureGameCharacterGroups;
				suiteMaster.mysekaiHousingExhibitions = mysekaiHousingExhibitions;
				suiteMaster.mysekaiCharacterTalkSoloActions = mysekaiCharacterTalkSoloActions;
				suiteMaster.mysekaiFixtureIdleTimelines = mysekaiFixtureIdleTimelines;
				suiteMaster.mysekaiFixtureCharacter2ds = mysekaiFixtureCharacter2ds;
				suiteMaster.mysekaiHousingCompetitions = mysekaiHousingCompetitions;
				suiteMaster.mysekaiHousingCompetitionLotteryHours = mysekaiHousingCompetitionLotteryHours;
				suiteMaster.mysekaiHousingCompetitionReviewRanks = mysekaiHousingCompetitionReviewRanks;
				suiteMaster.mysekaiFixtureDisassembleResources = mysekaiFixtureDisassembleResources;
			}
			return suiteMaster;
		}
	}
}
