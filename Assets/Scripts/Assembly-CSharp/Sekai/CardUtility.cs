using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CP;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Core.Live;
using Sekai.Extensions;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class CardUtility
	{
		public enum MultiUnitBonusEvaluation
		{
			ByDeck,
			ForceOn,
			ForceOff
		}

		private enum SortSkillEffect
		{
			ScoreUp,
			ScoreUpSpecial,
			LifeRecovery,
			JudgmentUp
		}

		public const string CARD_CUTOUT_SPRITE_NAME_MATCHING = "player_cell_matching";

		public const string CARD_CUTOUT_SPRITE_NAME_FINAL_CONFIRM = "player_cell_final_confirm";

		public const string CARD_CUTOUT_SPRITE_NAME_RESULT = "player_cell_result";

		public const string CARD_CUTOUT_SPRITE_NAME = "full";

		private const string EffectDuration = "d";

		private const string EffectValue = "v";

		private const string EnhanceEffectValue = "e";

		private const string MaxEnhanceEffectValue = "m";

		private const string CharacterRankEffectValue = "r";

		private const string CharacterName = "c";

		private const string ScoreUpEffectValue = "s";

		private const string MaxOtherMemberReferenceRate = "o";

		private const string MaxScoreUpUnitCount = "u";

		private static readonly string[] SkillDescriptionFormats = new string[9] { "d", "v", "e", "m", "c", "r", "s", "o", "u" };

		public static byte ConvertAttributeByte(string attribute)
		{
			int result;
			switch (attribute)
			{
			case "cute":
				return 1;
			case "cool":
				return 2;
			case "pure":
				return 3;
			case "happy":
				return 4;
			case "mysterious":
				result = 5;
				break;
			default:
				result = 0;
				break;
			}
			return (byte)result;
		}

		public static byte ConvertUnitByte(string unit)
		{
			int result;
			switch (unit)
			{
			case "theme_park":
				return 1;
			case "idol":
				return 2;
			case "street":
				return 3;
			case "light_sound":
				return 4;
			case "school_refusal":
				return 5;
			case "piapro":
				result = 6;
				break;
			default:
				result = 0;
				break;
			}
			return (byte)result;
		}

		public static bool IsCardLvMax(UserCard userCard, MasterCard masterCard, bool isTrainig)
		{
			return IsCardLvMax(userCard.level, masterCard.RarityType, isTrainig);
		}

		public static bool IsCardLvMax(int cardLv, CardRarityType rarity, bool isTrainig)
		{
			return GetCardLvMax(rarity, isTrainig) == cardLv;
		}

		public static int GetCardLvMax(CardRarityType rarity, bool isTraining)
		{
			MasterCardRarity masterCardRarity = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardRarity(rarity);
			if (masterCardRarity != null)
			{
				if (isTraining)
				{
					int maxLevel = masterCardRarity.maxLevel;
					int trainingMaxLevel = masterCardRarity.trainingMaxLevel;
					return (trainingMaxLevel <= maxLevel) ? maxLevel : trainingMaxLevel;
				}
				return masterCardRarity.maxLevel;
			}
			global::CP.LogUtility.LogError($"MasterCardRarityがない. {rarity}");
			return 0;
		}

		public static int GetCardLvMax(MasterCard masterCard, bool isTraining)
		{
			return GetCardLvMax(masterCard.RarityType, isTraining);
		}

		public static MasterCard GetMasterCard(int id)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(id);
		}

		public static MasterCard GetMasterCard(UserCard card)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(card.cardId);
		}

		public static UserCard GetUserCard(MasterCard masterCard)
		{
			UserCard[] userCards = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards;
			int num = userCards.Length;
			UserCard userCard;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					userCard = userCards[(nint)num3];
					if (userCard.cardId == masterCard.id)
					{
						break;
					}
					if (num != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					userCard = null;
					break;
				}
			}
			else
			{
				userCard = null;
			}
			return userCard;
		}

		public static MasterCardRarity GetRarityInfo(UserCard card)
		{
			MasterCard masterCard = GetMasterCard(card);
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardRarity(masterCard.RarityType);
		}

		public static MasterCardRarity GetRarityInfo(MasterCard card)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardRarity(card.RarityType);
		}

		public static int GetCardLvFromExp(int cardLvMax, int exp)
		{
			int num = 0;
			while (true)
			{
				if ((cardLvMax & ~((int)((uint)cardLvMax >> 31 << 31) >> 31)) == num)
				{
					num = cardLvMax;
					break;
				}
				if (GetNeedsCardLvUpExp(num + 1) > exp)
				{
					break;
				}
				num++;
			}
			return num;
		}

		public static int GetNeedsCardLvUpExp(int cardLv)
		{
			MasterLevel masterLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel("card", cardLv);
			if (masterLevel != null)
			{
				return masterLevel.totalExp;
			}
			object[] array = new object[2];
			string text;
			if ("card" != null)
			{
				if (!("card" is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text = "card";
			}
			else
			{
				text = null;
			}
			array[0] = text;
			object obj2 = cardLv;
			if (obj2 != null)
			{
				array[1] = obj2;
				global::CP.LogUtility.LogError("MasterLevelがない. type.{0} lv.{1}", array);
				return 0;
			}
			array[1] = obj2;
			global::CP.LogUtility.LogError("MasterLevelがない. type.{0} lv.{1}", array);
			return 0;
		}

		public static int GetCurrentSkillLevel(MasterCard card)
		{
			return GetUserCard(card).skillLevel;
		}

		public static bool IsSkillLvMax(UserCard userCard, MasterCard masterCard)
		{
			return IsSkillLvMax(masterCard.RarityType, userCard.skillLevel);
		}

		public static bool IsSkillLvMax(CardRarityType rarity, UserCard userCard)
		{
			return IsSkillLvMax(rarity, userCard.skillLevel);
		}

		public static bool IsSkillLvMax(CardRarityType rarity, int skillLv)
		{
			return GetSkillLvMax(rarity) == skillLv;
		}

		public static bool IsMasterLvMax(UserCard userCard, MasterCard masterCard)
		{
			MasterMasterLesson[] masterMasterLesson = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMasterLesson();
			int num3;
			if (masterMasterLesson.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				num3 = 0;
				while (true)
				{
					MasterMasterLesson masterMasterLesson2 = masterMasterLesson[(nint)num];
					if (masterMasterLesson2.CardRarityType == masterCard.RarityType)
					{
						int masterRank = masterMasterLesson2.masterRank;
						num3 = ((num3 <= masterRank) ? masterRank : num3);
					}
					if (num2 + 1 >= masterMasterLesson.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				num3 = 0;
			}
			return userCard.masterRank == num3;
		}

		public static int GetMasterRankLvMax(CardRarityType rarity)
		{
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMasterLesson()
				where x.CardRarityType == rarity
				select x).Max((MasterMasterLesson x) => x.masterRank);
		}

		public static int GetSkillLvMax(CardRarityType rarity)
		{
			MasterCardRarity masterCardRarity = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardRarity(rarity);
			if (masterCardRarity != null)
			{
				return masterCardRarity.maxSkillLevel;
			}
			object[] array = new object[1];
			object obj = rarity;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("MasterCardRarityがない. rarity.{0}", array);
				return 0;
			}
			array[0] = obj;
			global::CP.LogUtility.LogError("MasterCardRarityがない. rarity.{0}", array);
			return 0;
		}

		public static int GetSkillLvMax(MasterCard masterCard)
		{
			return GetSkillLvMax(masterCard.RarityType);
		}

		public static bool CanDoSpecialTraining(MasterCard card)
		{
			if (card.specialTrainingPower1BonusFixed == 0)
			{
				if (card.specialTrainingPower2BonusFixed != 0)
				{
					return true;
				}
				return card.specialTrainingPower3BonusFixed != 0;
			}
			return true;
		}

		public static global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel> GetSkillMasterLevelMap(CardRarityType rarity)
		{
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>> masterLevelMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevelMap();
			if (masterLevelMap != null)
			{
				if (masterLevelMap.TryGetValue(ConvertRarityTypeToSkillLevelType(rarity), out var value))
				{
					return value;
				}
				global::CP.LogUtility.LogError($"スキルのMasterLevelMapがない. rarity.{rarity}");
				return new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>();
			}
			global::CP.LogUtility.LogError("MasterLevelMapがない.");
			return new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>();
		}

		public static int GetSkillLvFromExp(CardRarityType rarity, int exp)
		{
			int num = GetSkillLvMax(rarity);
			int num2 = 0;
			while ((num & ~((int)((uint)num >> 31 << 31) >> 31)) != num2)
			{
				if (GetNeedsSkillLvUpExp(rarity, num2 + 1) <= exp)
				{
					num2++;
					continue;
				}
				num = num2;
				break;
			}
			return num;
		}

		public static int GetSkillLvFromExp(MasterCard card, int exp)
		{
			return GetSkillLvFromExp(card.RarityType, exp);
		}

		public static int GetNeedsSkillLvUpExp(CardRarityType rarity, int skillLv)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel> skillMasterLevelMap = GetSkillMasterLevelMap(rarity);
			if (skillMasterLevelMap == null)
			{
				return 0;
			}
			if (skillMasterLevelMap.ContainsKey(skillLv))
			{
				MasterLevel masterLevel = skillMasterLevelMap[skillLv];
				if (masterLevel != null)
				{
					return masterLevel.totalExp;
				}
			}
			object[] array = new object[2] { rarity, null };
			object obj = skillLv;
			if (obj != null)
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("MasterLevelがない. rarity.{0} lv.{1}", array);
				return 0;
			}
			array[1] = obj;
			global::CP.LogUtility.LogError("MasterLevelがない. rarity.{0} lv.{1}", array);
			return 0;
		}

		public static int GetNeedsSkillLvUpExp(MasterCard masterCard, int skillLv)
		{
			return GetNeedsSkillLvUpExp(masterCard.RarityType, skillLv);
		}

		public static int GetTotalPower(MasterCard masterCard, UserCard userCard)
		{
			return GetTotalPower(masterCard, userCard, userCard.level);
		}

		public static int GetTotalPowerIncludeBuff(MasterCard masterCard, UserCard userCard, MasterCard[] masterCards, MultiUnitBonusEvaluation multiUnitEval = MultiUnitBonusEvaluation.ByDeck)
		{
			int totalPower = GetTotalPower(masterCard, userCard);
			return GetAreaItemPower(masterCard, userCard, masterCards, multiUnitEval) + totalPower + GetCharacterRankBonusPower(masterCard, userCard) + GetFixtureBonus(masterCard, userCard) + GetGateBonus(masterCard, userCard);
		}

		public static int GetTotalPower(MasterCard masterCard, UserCard userCard, int cardLv)
		{
			if (masterCard != null)
			{
				int defaultParameterBy = GetDefaultParameterBy(masterCard, cardLv, CardParameterType.param1);
				int num = GetDefaultParameterBy(masterCard, cardLv, CardParameterType.param2) + defaultParameterBy + GetDefaultParameterBy(masterCard, cardLv, CardParameterType.param3) + GetCanvasBonus(masterCard.id, masterCard.RarityType);
				int num2 = ((userCard.specialTrainingStatus == "done") ? (masterCard.specialTrainingPower1BonusFixed + num + masterCard.specialTrainingPower2BonusFixed + masterCard.specialTrainingPower3BonusFixed) : num);
				return GetMasterRankBonus(masterCard.RarityType, userCard.masterRank) + num2 + GetEpisodesReadBonus(userCard);
			}
			global::CP.LogUtility.LogError("Not found Master Card.");
			return 0;
		}

		public static int GetTotalPowerWithoutCanvasBonus(MasterCard masterCard, int cardLv)
		{
			int defaultParameter = GetDefaultParameter(masterCard, cardLv);
			return masterCard.specialTrainingPower1BonusFixed + defaultParameter + masterCard.specialTrainingPower2BonusFixed + masterCard.specialTrainingPower3BonusFixed;
		}

		private static int GetCanvasBonus(int cardId, CardRarityType rarityType)
		{
			global::Sekai.ApiData.UserMysekaiCanvas[] userMysekaiCanvases = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases;
			if (userMysekaiCanvases != null)
			{
				if (!userMysekaiCanvases.Any((global::Sekai.ApiData.UserMysekaiCanvas x) => x.cardId == cardId))
				{
					return 0;
				}
				global::Sekai.ApiData.MasterCardMysekaiCanvasBonus[] masterCardMysekaiCanvasBonus = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardMysekaiCanvasBonus();
				if (masterCardMysekaiCanvasBonus == null)
				{
					return 0;
				}
				global::Sekai.ApiData.MasterCardMysekaiCanvasBonus masterCardMysekaiCanvasBonus2 = masterCardMysekaiCanvasBonus.FirstOrDefault((global::Sekai.ApiData.MasterCardMysekaiCanvasBonus bonus) => bonus.cardRarityType == rarityType.ToString());
				if (masterCardMysekaiCanvasBonus2 == null)
				{
					return 0;
				}
				MasterCardMysekaiCanvasBonusModel masterCardMysekaiCanvasBonusModel = new MasterCardMysekaiCanvasBonusModel(masterCardMysekaiCanvasBonus2);
				if (!masterCardMysekaiCanvasBonusModel.Exist)
				{
					return 0;
				}
				return masterCardMysekaiCanvasBonusModel.TotalPowerBonusFixed;
			}
			return 0;
		}

		private static int GetCanvasBonusPowerBy(int cardId, CardRarityType rarityType, CardParameterType cardParameterType)
		{
			global::Sekai.ApiData.UserMysekaiCanvas[] userMysekaiCanvases = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases;
			if (userMysekaiCanvases != null && userMysekaiCanvases.Any((global::Sekai.ApiData.UserMysekaiCanvas x) => x.cardId == cardId))
			{
				global::Sekai.ApiData.MasterCardMysekaiCanvasBonus[] masterCardMysekaiCanvasBonus = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardMysekaiCanvasBonus();
				if (masterCardMysekaiCanvasBonus != null)
				{
					global::Sekai.ApiData.MasterCardMysekaiCanvasBonus masterCardMysekaiCanvasBonus2 = masterCardMysekaiCanvasBonus.FirstOrDefault((global::Sekai.ApiData.MasterCardMysekaiCanvasBonus bonus) => bonus.cardRarityType == rarityType.ToString());
					if (masterCardMysekaiCanvasBonus2 != null)
					{
						MasterCardMysekaiCanvasBonusModel masterCardMysekaiCanvasBonusModel = new MasterCardMysekaiCanvasBonusModel(masterCardMysekaiCanvasBonus2);
						switch (cardParameterType)
						{
						case CardParameterType.param1:
							if (!masterCardMysekaiCanvasBonusModel.Exist)
							{
								break;
							}
							return masterCardMysekaiCanvasBonusModel.Power1BonusFixed;
						default:
							global::CP.LogUtility.LogError($"想定外のCardParameterType: {cardParameterType}");
							break;
						case CardParameterType.param2:
							if (!masterCardMysekaiCanvasBonusModel.Exist)
							{
								break;
							}
							return masterCardMysekaiCanvasBonusModel.Power2BonusFixed;
						case CardParameterType.param3:
							if (!masterCardMysekaiCanvasBonusModel.Exist)
							{
								break;
							}
							return masterCardMysekaiCanvasBonusModel.Power3BonusFixed;
						}
					}
				}
			}
			return 0;
		}

		public static int GetGateBonus(MasterCard masterCard, UserCard userCard)
		{
			UnitType unitType = masterCard.SupportUnitType;
			if (unitType == UnitType.none)
			{
				unitType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId).UnitType;
			}
			global::Sekai.ApiData.UserMysekaiGate userGate = null;
			UnitType unitType2 = unitType;
			if (unitType2 == UnitType.piapro)
			{
				global::Sekai.ApiData.UserMysekaiGate[] userMysekaiGates = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGates;
				global::Sekai.ApiData.UserMysekaiGate userMysekaiGate;
				if (userMysekaiGates != null)
				{
					userMysekaiGate = userMysekaiGates.OrderByDescending((global::Sekai.ApiData.UserMysekaiGate gate) => gate.mysekaiGateLevel).FirstOrDefault();
					if (userMysekaiGates == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				else
				{
					userMysekaiGate = null;
				}
				userGate = userMysekaiGate;
			}
			else
			{
				global::Sekai.ApiData.MasterMysekaiGate unitGate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGates()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGate gate) => gate.UnitType == unitType2);
				if (unitGate == null)
				{
					return 0;
				}
				userGate = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGates?.FirstOrDefault((global::Sekai.ApiData.UserMysekaiGate gate) =>
				{
					global::Sekai.ApiData.MasterMysekaiGate masterMysekaiGate = unitGate;
					return gate.mysekaiGateId == masterMysekaiGate.id;
				});
			}
			if (userGate == null)
			{
				return 0;
			}
			global::Sekai.ApiData.MasterMysekaiGateLevel[] mysekaiGateLevels = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateLevels();
			if (mysekaiGateLevels == null)
			{
				return 0;
			}
			global::Sekai.ApiData.MasterMysekaiGateLevel masterMysekaiGateLevel = mysekaiGateLevels.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiGateLevel gateLevel) =>
			{
				global::Sekai.ApiData.UserMysekaiGate userMysekaiGate2 = userGate;
				return gateLevel.mysekaiGateId == userMysekaiGate2.mysekaiGateId && gateLevel.level == userMysekaiGate2.mysekaiGateLevel;
			});
			if (masterMysekaiGateLevel == null)
			{
				return 0;
			}
			if (masterMysekaiGateLevel.powerBonusRate == 0f)
			{
				return 0;
			}
			float num = (masterMysekaiGateLevel.PowerBonusRate * (float)GetTotalPower(masterCard, userCard)).TruncatedToDecimalPlaces(2);
			int result;
			if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Floor(num);
				result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			return result;
		}

		public static int GetFixtureBonus(MasterCard masterCard, UserCard userCard)
		{
			return GetFixtureBonus(masterCard, userCard, GetFixtureBonusLimitRate());
		}

		private static int GetFixtureBonus(MasterCard masterCard, UserCard userCard, float fixtureBonusLimitRate)
		{
			if (userCard == null)
			{
				return 0;
			}
			if (masterCard == null)
			{
				return 0;
			}
			UserMysekaiFixtureGameCharacterPerformanceBonusModel userMysekaiFixtureGameCharacterPerformanceBonusModel = new UserMysekaiFixtureGameCharacterPerformanceBonusModel(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userMysekaiFixtureGameCharacterPerformanceBonuses?.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus bonus) =>
			{
				MasterCard masterCard2 = masterCard;
				return bonus.gameCharacterId == masterCard2.characterId;
			}), fixtureBonusLimitRate);
			float num = (userMysekaiFixtureGameCharacterPerformanceBonusModel.Exist ? userMysekaiFixtureGameCharacterPerformanceBonusModel.BonusRateFractionIncludeLimit : 0f);
			int totalPower = GetTotalPower(masterCard, userCard);
			int result;
			if ((float)global::System.Math.Floor(num * (float)totalPower) == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Floor(num * (float)totalPower);
				result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			return result;
		}

		public static float GetFixtureBonusRateSum(int characterId)
		{
			global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures;
			if (userMysekaiFixtures == null)
			{
				return 0f;
			}
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus> enumerable = userMysekaiFixtures.Select((global::Sekai.ApiData.UserMysekaiFixture fixture) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(fixture.mysekaiFixtureId));
			if (enumerable == null)
			{
				return 0f;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus> list = enumerable.Where((global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus bonusFixture) => bonusFixture != null).ToList();
			if (list == null)
			{
				return 0f;
			}
			if (list.Count == 0)
			{
				return 0f;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus> list2 = list.Where((global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus bonus) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupsById(bonus.mysekaiFixtureGameCharacterGroupId)?.Any((global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup bonusCharacterGroup) => (bonusCharacterGroup?.gameCharacterId ?? 0) == characterId) ?? false).ToList();
			if (list2 == null)
			{
				list2 = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus>();
			}
			float num = list2.Sum((global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus rate) => new MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel(rate).BonusRatePercentage);
			float fixtureBonusLimitRate = GetFixtureBonusLimitRate(includeEventLimit: false);
			return (!(num < fixtureBonusLimitRate)) ? fixtureBonusLimitRate : num;
		}

		public static float GetFixtureBonusLimitRate(bool includeEventLimit = true)
		{
			MasterEvent displayableMasterEvent = EventUtility.GetDisplayableMasterEvent();
			global::Sekai.ApiData.MasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit masterEventMysekaiFixtureGameCharacterPerformanceBonusLimit = ((displayableMasterEvent != null) ? (includeEventLimit ? global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventMysekaiFixtureGameCharacterPerformanceBonusLimit(displayableMasterEvent.id) : null) : null);
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterPerformanceBonusLimit mysekaiFixtureGameCharacterPerformanceBonusLimit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterPerformanceBonusLimit();
			if (masterEventMysekaiFixtureGameCharacterPerformanceBonusLimit == null && mysekaiFixtureGameCharacterPerformanceBonusLimit == null)
			{
				return 0f;
			}
			float masterConfigToFloat = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("mysekai_fixture_game_character_bonus_rate_scale");
			float num2;
			if (masterConfigToFloat > 0f)
			{
				if (mysekaiFixtureGameCharacterPerformanceBonusLimit != null)
				{
					int bonusRateLimit = mysekaiFixtureGameCharacterPerformanceBonusLimit.bonusRateLimit;
					int? num = null;
					num = bonusRateLimit;
					if (num.HasValue)
					{
						if (masterEventMysekaiFixtureGameCharacterPerformanceBonusLimit == null)
						{
							num2 = num.GetValueOrDefault();
							goto IL_0212;
						}
						num2 = num.GetValueOrDefault();
						goto IL_01c6;
					}
				}
				if (masterEventMysekaiFixtureGameCharacterPerformanceBonusLimit != null)
				{
					num2 = float.MaxValue;
					goto IL_01c6;
				}
				num2 = float.MaxValue;
			}
			else
			{
				global::CP.LogUtility.LogError($"MasterConfig.MYSEKAI_FIXTURE_GAME_CHARACTER_BONUS_RATE_SCALEが不正な値です: {masterConfigToFloat}");
				return 0f;
			}
			IL_0212:
			bool flag = false;
			int num3 = 0;
			goto IL_022a;
			IL_01c6:
			int bonusRateLimit2 = masterEventMysekaiFixtureGameCharacterPerformanceBonusLimit.bonusRateLimit;
			int? num4 = null;
			num4 = bonusRateLimit2;
			bool hasValue = num4.HasValue;
			num3 = num4.GetValueOrDefault();
			flag = hasValue;
			IL_022a:
			return (((num2 < (flag ? ((float)num3) : float.MaxValue)) ? num2 : (flag ? ((float)num3) : float.MaxValue)) / masterConfigToFloat).RoundedToDecimalPlaces(3).TruncatedToDecimalPlaces(2);
		}

		public static int GetSpecialTrainingAllBonus(MasterCard masterCard)
		{
			int specialTrainingPower1BonusFixed = masterCard.specialTrainingPower1BonusFixed;
			return masterCard.specialTrainingPower2BonusFixed + specialTrainingPower1BonusFixed + masterCard.specialTrainingPower3BonusFixed;
		}

		public static int GetSpecialTrainingBonusBy(MasterCard masterCard, CardParameterType paramType)
		{
			return paramType switch
			{
				CardParameterType.param1 => masterCard.specialTrainingPower1BonusFixed, 
				CardParameterType.param2 => masterCard.specialTrainingPower2BonusFixed, 
				CardParameterType.param3 => masterCard.specialTrainingPower3BonusFixed, 
				_ => 0, 
			};
		}

		public static int GetTotalPower(MasterCard masterCard, UserCard userCard, bool includedBuff)
		{
			return GetTotalPower(masterCard, userCard, includedBuff, MultiUnitBonusEvaluation.ByDeck);
		}

		public static int GetTotalPower(MasterCard masterCard, UserCard userCard, bool includedBuff, MultiUnitBonusEvaluation multiUnitEval)
		{
			int num = GetTotalPower(masterCard, userCard);
			if (includedBuff)
			{
				num = GetBuffPower(masterCard, userCard, multiUnitEval) + num;
			}
			return num;
		}

		public static int GetTotalPower(MasterCard masterCard, UserCard userCard, bool includedBuff, MultiUnitBonusEvaluation multiUnitEval, float fixtureBonusLimitRate)
		{
			int num = GetTotalPower(masterCard, userCard);
			if (includedBuff)
			{
				num = GetBuffPower(masterCard, userCard, multiUnitEval, fixtureBonusLimitRate) + num;
			}
			return num;
		}

		public static int GetTotalPowerBy(MasterCard masterCard, UserCard userCard, CardParameterType cardParameterType, bool isIncludeCanvasBonus)
		{
			if (masterCard != null)
			{
				int num = ((userCard.specialTrainingStatus == "done") ? GetSpecialTrainingBonusBy(masterCard, cardParameterType) : 0);
				int masterRankBonusBy = GetMasterRankBonusBy(masterCard.RarityType, userCard.masterRank, cardParameterType);
				int episodesReadBonusBy = GetEpisodesReadBonusBy(userCard, cardParameterType);
				int num2 = (isIncludeCanvasBonus ? (GetCanvasBonusPowerBy(masterCard.id, masterCard.RarityType, cardParameterType) + (masterRankBonusBy + num + episodesReadBonusBy)) : (masterRankBonusBy + num + episodesReadBonusBy));
				return GetDefaultParameterBy(masterCard, userCard.level, cardParameterType) + num2;
			}
			global::CP.LogUtility.LogError("Not found Master Card.");
			return 0;
		}

		public static int GetDefaultParameter(MasterCard masterCard, int cardLv)
		{
			MasterCardParameter[] array = global::System.Array.FindAll(masterCard.cardParameters, (MasterCardParameter t) => t.cardLevel == cardLv);
			if (array != null)
			{
				return array.Sum((MasterCardParameter t) => t.power);
			}
			object[] array2 = new object[2] { masterCard.id, null };
			object obj = cardLv;
			if (obj != null)
			{
				array2[1] = obj;
				global::CP.LogUtility.LogError("Not found Master Card parameter. cardId.{0} cardLv.{1}", array2);
				return 0;
			}
			array2[1] = obj;
			global::CP.LogUtility.LogError("Not found Master Card parameter. cardId.{0} cardLv.{1}", array2);
			return 0;
		}

		public static int GetDefaultParameterBy(MasterCard masterCard, UserCard userCard, CardParameterType cardParameterType)
		{
			return GetDefaultParameterBy(masterCard, userCard.level, cardParameterType);
		}

		public static int GetDefaultParameterBy(MasterCard masterCard, int cardLv, CardParameterType cardParameterType)
		{
			MasterCardParameter[] array = ((global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.CardParameterType, global::Sekai.MasterCardParameter[]>)(global::System.Collections.Generic.Dictionary<global::Sekai.CardParameterType, global::Sekai.MasterCardParameter[]>)masterCard.MasterCardParametersMap)[cardParameterType];
			if (cardLv + -1 < array.Length)
			{
				return array[cardLv + -1].power;
			}
			object[] array2 = new object[3] { masterCard.id, cardLv, null };
			object obj = cardParameterType;
			if (obj != null)
			{
				array2[2] = obj;
				global::CP.LogUtility.LogError("Not found Master Card parameter. cardId.{0} cardLv.{1} cardParameterType.{2}", array2);
				return 0;
			}
			array2[2] = obj;
			global::CP.LogUtility.LogError("Not found Master Card parameter. cardId.{0} cardLv.{1} cardParameterType.{2}", array2);
			return 0;
		}

		private static int GetMasterRankBonusBy(CardRarityType rarity, int masterRank, CardParameterType paramType)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson> masterMasterLessonsOf = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMasterLessonsOf(rarity);
			int num2;
			if (masterRank >= 1)
			{
				int num = 0;
				num2 = 0;
				while (true)
				{
					int num3;
					if (paramType != CardParameterType.param3)
					{
						if (paramType != CardParameterType.param2)
						{
							if (paramType != CardParameterType.param1)
							{
								goto IL_0127;
							}
							num3 = masterMasterLessonsOf[num].power1BonusFixed;
						}
						else
						{
							num3 = masterMasterLessonsOf[num].power2BonusFixed;
						}
					}
					else
					{
						num3 = masterMasterLessonsOf[num].power3BonusFixed;
					}
					num2 = num3 + num2;
					IL_0127:
					if (masterRank == num + 1)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2;
		}

		private static int GetMasterRankBonus(CardRarityType rarity, int masterRank)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson> masterMasterLessonsOf = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMasterLessonsOf(rarity);
			if (masterRank >= 1)
			{
				int num = 0;
				int num2 = 0;
				int num3;
				while (true)
				{
					num3 = masterMasterLessonsOf[num].power1BonusFixed + num2 + masterMasterLessonsOf[num].power2BonusFixed + masterMasterLessonsOf[num].power3BonusFixed;
					if (masterRank == num + 1)
					{
						break;
					}
					num++;
					num2 = num3;
				}
				return num3;
			}
			return 0;
		}

		public static int GetMasterRankBonusOneRankOnly(CardRarityType rarity, int masterRank)
		{
			if (masterRank != 0)
			{
				int masterRankBonusOneRankOnlyBy = GetMasterRankBonusOneRankOnlyBy(rarity, masterRank, CardParameterType.param1);
				return GetMasterRankBonusOneRankOnlyBy(rarity, masterRank, CardParameterType.param2) + masterRankBonusOneRankOnlyBy + GetMasterRankBonusOneRankOnlyBy(rarity, masterRank, CardParameterType.param3);
			}
			return 0;
		}

		public static int GetMasterRankBonusOneRankOnly(MasterCard card, int masterRank)
		{
			return GetMasterRankBonusOneRankOnly(card.RarityType, masterRank);
		}

		public static int GetMasterRankBonus(MasterCard card, int currentMasterRank, int nextMasterRank)
		{
			if (currentMasterRank > nextMasterRank)
			{
				return 0;
			}
			int num = currentMasterRank;
			int num2 = 0;
			int masterRankBonusOneRankOnly;
			while (true)
			{
				masterRankBonusOneRankOnly = GetMasterRankBonusOneRankOnly(card.RarityType, num);
				if (num + 1 > nextMasterRank)
				{
					break;
				}
				num++;
				num2 = masterRankBonusOneRankOnly + num2;
			}
			return masterRankBonusOneRankOnly + num2;
		}

		public static int GetMasterRankBonusOneRankOnlyBy(CardRarityType rarity, int masterRank, CardParameterType paramType)
		{
			if (masterRank != 0)
			{
				MasterMasterLesson[] array = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMasterLesson()
					where x.CardRarityType == rarity
					orderby x.masterRank
					select x).ToArray();
				return paramType switch
				{
					CardParameterType.param1 => array[masterRank + -1].power1BonusFixed, 
					CardParameterType.param2 => array[masterRank + -1].power2BonusFixed, 
					CardParameterType.param3 => array[masterRank + -1].power3BonusFixed, 
					_ => 0, 
				};
			}
			return 0;
		}

		public static int GetMasterRankBonusOneRankOnlyBy(MasterCard card, int masterRank, CardParameterType paramType)
		{
			return GetMasterRankBonusOneRankOnlyBy(card.RarityType, masterRank, paramType);
		}

		public static int GetEpisodesReadBonus(UserCard userCard)
		{
			UserCardEpisode[] episodes = userCard.episodes;
			int num2;
			if (episodes != null)
			{
				long num = 0L;
				num2 = 0;
				while (num < episodes.Length)
				{
					int episodeReadBonusAll = GetEpisodeReadBonusAll(episodes[(nint)num]);
					episodes = userCard.episodes;
					num++;
					num2 = episodeReadBonusAll + num2;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2;
		}

		private static int GetEpisodesReadBonusBy(UserCard userCard, CardParameterType paramType)
		{
			UserCardEpisode[] episodes = userCard.episodes;
			int num;
			if (episodes != null)
			{
				if (episodes.Length < 1)
				{
					num = 0;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					num = 0;
					while (true)
					{
						UserCardEpisode userCardEpisode = episodes[(nint)num2];
						
						IL_018b:
						if (num3 + 1 >= episodes.Length)
						{
							break;
						}
						num2++;
						num3++;
					}
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		public static int GetEpisodeReadBonus(UserCardEpisode userCardEpisode)
		{
			int episodeReadBonusBy = GetEpisodeReadBonusBy(userCardEpisode, CardParameterType.param1);
			return GetEpisodeReadBonusBy(userCardEpisode, CardParameterType.param2) + episodeReadBonusBy + GetEpisodeReadBonusBy(userCardEpisode, CardParameterType.param3);
		}

		public static int GetEpisodeReadBonus(MasterCardEpisode userCardEpisode)
		{
			int power1BonusFixed = userCardEpisode.power1BonusFixed;
			return userCardEpisode.power2BonusFixed + power1BonusFixed + userCardEpisode.power3BonusFixed;
		}

		public static int GetEpisodeReadBonus(MasterCardEpisodeModel userCardEpisode)
		{
			int power1BonusFixed = userCardEpisode.Power1BonusFixed;
			return userCardEpisode.Power2BonusFixed + power1BonusFixed + userCardEpisode.Power3BonusFixed;
		}

		private static int GetEpisodeReadBonusBy(UserCardEpisode userCardEpisode, CardParameterType paramType)
		{
			if (userCardEpisode != null)
			{
				
				MasterCardEpisode masterCardEpisode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardEpisode(userCardEpisode.cardEpisodeId);
				if (masterCardEpisode != null)
				{
					return paramType switch
					{
						CardParameterType.param1 => masterCardEpisode.power1BonusFixed, 
						CardParameterType.param2 => masterCardEpisode.power2BonusFixed, 
						CardParameterType.param3 => masterCardEpisode.power3BonusFixed, 
						_ => 0, 
					};
				}
				object[] array = new object[1];
				object obj = userCardEpisode.cardEpisodeId;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("MasterCardEpisodeが見つからない. cardEpisodeId.{0}", array);
					return 0;
				}
				array[0] = obj;
				global::CP.LogUtility.LogError("MasterCardEpisodeが見つからない. cardEpisodeId.{0}", array);
				return 0;
			}
			return 0;
		}

		private static int GetEpisodeReadBonusAll(UserCardEpisode userCardEpisode)
		{
			if (userCardEpisode != null)
			{
				
				MasterCardEpisode masterCardEpisode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardEpisode(userCardEpisode.cardEpisodeId);
				if (masterCardEpisode != null)
				{
					int power1BonusFixed = masterCardEpisode.power1BonusFixed;
					return masterCardEpisode.power2BonusFixed + power1BonusFixed + masterCardEpisode.power3BonusFixed;
				}
				object[] array = new object[1];
				object obj = userCardEpisode.cardEpisodeId;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("MasterCardEpisodeが見つからない. cardEpisodeId.{0}", array);
					return 0;
				}
				array[0] = obj;
				global::CP.LogUtility.LogError("MasterCardEpisodeが見つからない. cardEpisodeId.{0}", array);
				return 0;
			}
			return 0;
		}

		public static global::System.Collections.Generic.List<global::Sekai.LiveDeckMemberBuff> GetAreaItemBuffList(MasterCard card, MasterGameCharacter character, global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> effectList, MasterCard[] deckMembers, MultiUnitBonusEvaluation multiUnitEval = MultiUnitBonusEvaluation.ByDeck)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff> buffDict = new global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff>();
			global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff> dictionary = new global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff>();
			global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff>.ValueCollection values;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AreaItemEffectList != null)
			{
				bool flag = multiUnitEval switch
				{
					MultiUnitBonusEvaluation.ForceOn => (multiUnitEval & MultiUnitBonusEvaluation.ForceOn) != 0, 
					MultiUnitBonusEvaluation.ForceOff => false, 
					_ => DeckUtility.IsMultiUnitDeck(deckMembers), 
				};
				global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>.Enumerator enumerator = effectList.GetEnumerator();
				global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff> baseDict = dictionary;
				try
				{
					while (enumerator.MoveNext())
					{
						MasterAreaItemLevel current = enumerator.Current;
						int targetGameCharacterId = current.targetGameCharacterId;
						LiveDeckMemberBuff liveDeckMemberBuff3;
						float effectValueParam;
						if (targetGameCharacterId != 0)
						{
							if (card.characterId != targetGameCharacterId)
							{
								continue;
							}
							if (!buffDict.ContainsKey("character"))
							{
								LiveDeckMemberBuff value = new LiveDeckMemberBuff(current.power1BonusRate, current.power2BonusRate, current.power3BonusRate);
								buffDict.Add("character", value);
								continue;
							}
							LiveDeckMemberBuff liveDeckMemberBuff = buffDict["character"];
							liveDeckMemberBuff.EffectValueParam1 += current.power1BonusRate;
							LiveDeckMemberBuff liveDeckMemberBuff2 = buffDict["character"];
							liveDeckMemberBuff2.EffectValueParam2 += current.power2BonusRate;
							liveDeckMemberBuff3 = buffDict["character"];
							effectValueParam = liveDeckMemberBuff3.EffectValueParam3;
						}
						else if (current.targetUnit == "multi_unit")
						{
							if (!flag)
							{
								continue;
							}
							if (!buffDict.ContainsKey("multi"))
							{
								LiveDeckMemberBuff value2 = new LiveDeckMemberBuff(current.power1BonusRate, current.power2BonusRate, current.power3BonusRate);
								buffDict.Add("multi", value2);
								continue;
							}
							LiveDeckMemberBuff liveDeckMemberBuff4 = buffDict["multi"];
							liveDeckMemberBuff4.EffectValueParam1 += current.power1BonusRate;
							LiveDeckMemberBuff liveDeckMemberBuff5 = buffDict["multi"];
							liveDeckMemberBuff5.EffectValueParam2 += current.power2BonusRate;
							liveDeckMemberBuff3 = buffDict["multi"];
							effectValueParam = liveDeckMemberBuff3.EffectValueParam3;
						}
						else
						{
							if (current.targetUnit != "any")
							{
								bool isMatchUnit = DeckUtility.CheckAllMemberUnitMatch(current.targetUnit, deckMembers);
								if (current.targetUnit == character.unit)
								{
									AddUnitBonus(current, character.unit, ref buffDict, ref baseDict, "unit", isMatchUnit);
								}
								else if (card.supportUnit != "none")
								{
									AddUnitBonus(current, card.supportUnit, ref buffDict, ref baseDict, "support", isMatchUnit);
								}
								continue;
							}
							if (current.targetCardAttr != "any")
							{
								AddAttributeBonus(isMatchAttr: DeckUtility.CheckAllMemberAttributeMatch(current.targetCardAttr, deckMembers), effect: current, cardAttr: card.attr, buffDict: ref buffDict, key: "attr");
								continue;
							}
							if (!buffDict.ContainsKey("any"))
							{
								LiveDeckMemberBuff value3 = new LiveDeckMemberBuff(current.power1BonusRate, current.power2BonusRate, current.power3BonusRate);
								buffDict.Add("any", value3);
								continue;
							}
							LiveDeckMemberBuff liveDeckMemberBuff6 = buffDict["any"];
							liveDeckMemberBuff6.EffectValueParam1 += current.power1BonusRate;
							LiveDeckMemberBuff liveDeckMemberBuff7 = buffDict["any"];
							liveDeckMemberBuff7.EffectValueParam2 += current.power2BonusRate;
							liveDeckMemberBuff3 = buffDict["any"];
							effectValueParam = liveDeckMemberBuff3.EffectValueParam3;
						}
						liveDeckMemberBuff3.EffectValueParam3 = effectValueParam + current.power3BonusRate;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				if (buffDict.ContainsKey("unit") && buffDict.ContainsKey("support"))
				{
					string key;
					if (!(buffDict["unit"].EffectValueParam1 + buffDict["unit"].EffectValueParam2 + buffDict["unit"].EffectValueParam3 >= buffDict["support"].EffectValueParam1 + buffDict["support"].EffectValueParam2 + buffDict["support"].EffectValueParam3))
					{
						bool flag2 = buffDict.Remove("unit");
						key = "unit";
					}
					else
					{
						bool flag3 = buffDict.Remove("support");
						key = "support";
					}
					bool flag4 = dictionary.Remove(key);
				}
				if (buffDict.ContainsKey("multi"))
				{
					string text;
					if (buffDict.ContainsKey("unit"))
					{
						text = "unit";
					}
					else
					{
						if (!buffDict.ContainsKey("support"))
						{
							values = buffDict.Values;
							return values.ToList();
						}
						text = "support";
					}
					if (text == null)
					{
						values = buffDict.Values;
					}
					else
					{
						LiveDeckMemberBuff liveDeckMemberBuff8 = buffDict[text];
						LiveDeckMemberBuff liveDeckMemberBuff9 = ((!dictionary.ContainsKey(text)) ? new LiveDeckMemberBuff(0f, 0f, 0f) : dictionary[text]);
						float effectValueParam2 = liveDeckMemberBuff8.EffectValueParam1;
						float effectValueParam3 = liveDeckMemberBuff8.EffectValueParam2;
						float effectValueParam4 = liveDeckMemberBuff9.EffectValueParam1;
						float effectValueParam5 = liveDeckMemberBuff9.EffectValueParam2;
						float effectValueParam6 = liveDeckMemberBuff8.EffectValueParam3;
						float effectValueParam7 = liveDeckMemberBuff9.EffectValueParam3;
						LiveDeckMemberBuff liveDeckMemberBuff10 = buffDict["multi"];
						if (!(effectValueParam2 - effectValueParam4 + (effectValueParam3 - effectValueParam5) + (effectValueParam6 - effectValueParam7) >= liveDeckMemberBuff10.EffectValueParam1 + liveDeckMemberBuff10.EffectValueParam2 + liveDeckMemberBuff10.EffectValueParam3))
						{
							LiveDeckMemberBuff value4 = new LiveDeckMemberBuff(liveDeckMemberBuff9.EffectValueParam1, liveDeckMemberBuff9.EffectValueParam2, liveDeckMemberBuff9.EffectValueParam3);
							buffDict[text] = value4;
							values = buffDict.Values;
						}
						else
						{
							bool flag5 = buffDict.Remove("multi");
							values = buffDict.Values;
						}
					}
				}
				else
				{
					values = buffDict.Values;
				}
			}
			else
			{
				values = buffDict.Values;
			}
			return values.ToList();
		}

		private static void AddUnitBonus(MasterAreaItemLevel effect, string cardUnit, ref global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff> buffDict, ref global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff> baseDict, string key, bool isMatchUnit)
		{
			if (!(cardUnit == effect.targetUnit))
			{
				return;
			}
			float num;
			float num2;
			float num3;
			if (isMatchUnit)
			{
				if (!((float?)effect.power1AllMatchBonusRate).HasValue)
				{
					num = effect.power1BonusRate;
					num2 = effect.power2BonusRate;
					num3 = effect.power3BonusRate;
				}
				else if (!((float?)effect.power2AllMatchBonusRate).HasValue)
				{
					num = effect.power1BonusRate;
					num2 = effect.power2BonusRate;
					num3 = effect.power3BonusRate;
				}
				else if (!((float?)effect.power3AllMatchBonusRate).HasValue)
				{
					num = effect.power1BonusRate;
					num2 = effect.power2BonusRate;
					num3 = effect.power3BonusRate;
				}
				else
				{
					num = effect.power1AllMatchBonusRate.Value;
					num2 = effect.power2AllMatchBonusRate.Value;
					num3 = effect.power3AllMatchBonusRate.Value;
				}
			}
			else
			{
				num = effect.power1BonusRate;
				num2 = effect.power2BonusRate;
				num3 = effect.power3BonusRate;
			}
			bool flag = buffDict.ContainsKey(key);
			global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff> dictionary = buffDict;
			if (flag)
			{
				LiveDeckMemberBuff liveDeckMemberBuff = dictionary[key];
				liveDeckMemberBuff.EffectValueParam1 = num + liveDeckMemberBuff.EffectValueParam1;
				LiveDeckMemberBuff liveDeckMemberBuff2 = buffDict[key];
				liveDeckMemberBuff2.EffectValueParam2 = num2 + liveDeckMemberBuff2.EffectValueParam2;
				LiveDeckMemberBuff liveDeckMemberBuff3 = buffDict[key];
				liveDeckMemberBuff3.EffectValueParam3 = num3 + liveDeckMemberBuff3.EffectValueParam3;
			}
			else
			{
				dictionary.Add(key, new LiveDeckMemberBuff(num, num2, num3));
			}
			bool flag2 = baseDict.ContainsKey(key);
			global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff> dictionary2 = baseDict;
			if (flag2)
			{
				LiveDeckMemberBuff liveDeckMemberBuff4 = dictionary2[key];
				liveDeckMemberBuff4.EffectValueParam1 += effect.power1BonusRate;
				LiveDeckMemberBuff liveDeckMemberBuff5 = baseDict[key];
				liveDeckMemberBuff5.EffectValueParam2 += effect.power2BonusRate;
				LiveDeckMemberBuff liveDeckMemberBuff6 = baseDict[key];
				liveDeckMemberBuff6.EffectValueParam3 += effect.power3BonusRate;
			}
			else
			{
				dictionary2.Add(key, new LiveDeckMemberBuff(effect.power1BonusRate, effect.power2BonusRate, effect.power3BonusRate));
			}
		}

		private static void AddAttributeBonus(MasterAreaItemLevel effect, string cardAttr, ref global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff> buffDict, string key, bool isMatchAttr)
		{
			if (!(cardAttr == effect.targetCardAttr))
			{
				return;
			}
			float num;
			float num2;
			float num3;
			if (isMatchAttr)
			{
				if (!((float?)effect.power1AllMatchBonusRate).HasValue)
				{
					num = effect.power1BonusRate;
					num2 = effect.power2BonusRate;
					num3 = effect.power3BonusRate;
				}
				else if (!((float?)effect.power2AllMatchBonusRate).HasValue)
				{
					num = effect.power1BonusRate;
					num2 = effect.power2BonusRate;
					num3 = effect.power3BonusRate;
				}
				else if (!((float?)effect.power3AllMatchBonusRate).HasValue)
				{
					num = effect.power1BonusRate;
					num2 = effect.power2BonusRate;
					num3 = effect.power3BonusRate;
				}
				else
				{
					float value = effect.power1AllMatchBonusRate.Value;
					float value2 = effect.power2AllMatchBonusRate.Value;
					float value3 = effect.power3AllMatchBonusRate.Value;
					float num4;
					if (value == float.PositiveInfinity)
					{
						num4 = -2.1474836E+09f;
					}
					else
					{
						float num5 = value;
						num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
					}
					float num6;
					if (value2 == float.PositiveInfinity)
					{
						num6 = -2.1474836E+09f;
					}
					else
					{
						float num7 = value2;
						num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
					}
					float num8;
					if (value3 == float.PositiveInfinity)
					{
						num8 = -2.1474836E+09f;
					}
					else
					{
						float num9 = value3;
						num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
					}
					num3 = num8;
					num2 = num6;
					num = num4;
				}
			}
			else
			{
				num = effect.power1BonusRate;
				num2 = effect.power2BonusRate;
				num3 = effect.power3BonusRate;
			}
			bool flag = buffDict.ContainsKey(key);
			global::System.Collections.Generic.Dictionary<string, global::Sekai.LiveDeckMemberBuff> dictionary = buffDict;
			if (flag)
			{
				LiveDeckMemberBuff liveDeckMemberBuff = dictionary[key];
				liveDeckMemberBuff.EffectValueParam1 = num + liveDeckMemberBuff.EffectValueParam1;
				LiveDeckMemberBuff liveDeckMemberBuff2 = buffDict[key];
				liveDeckMemberBuff2.EffectValueParam2 = num2 + liveDeckMemberBuff2.EffectValueParam2;
				LiveDeckMemberBuff liveDeckMemberBuff3 = buffDict[key];
				liveDeckMemberBuff3.EffectValueParam3 = num3 + liveDeckMemberBuff3.EffectValueParam3;
			}
			else
			{
				dictionary.Add(key, new LiveDeckMemberBuff(num, num2, num3));
			}
		}

		public static int GetAreaItemPower(MasterCard masterCard, UserCard userCard, MasterCard[] deckInfo = null, MultiUnitBonusEvaluation multiUnitEval = MultiUnitBonusEvaluation.ByDeck)
		{
			return GetAreaItemPower(masterCard, userCard, GetAreaItemBuffList(character: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId), deckMembers: (deckInfo == null) ? DeckUtility.GetMainDeckCards().ToArray() : deckInfo, card: masterCard, effectList: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AreaItemEffectList, multiUnitEval: multiUnitEval));
		}

		public static int GetAreaItemPower(MasterCard masterCard, UserCard userCard, global::System.Collections.Generic.List<global::Sekai.LiveDeckMemberBuff> memberAreaItemBuffList)
		{
			int totalPowerBy = GetTotalPowerBy(masterCard, userCard, CardParameterType.param1, isIncludeCanvasBonus: true);
			int totalPowerBy2 = GetTotalPowerBy(masterCard, userCard, CardParameterType.param2, isIncludeCanvasBonus: true);
			int totalPowerBy3 = GetTotalPowerBy(masterCard, userCard, CardParameterType.param3, isIncludeCanvasBonus: true);
			int areaItemPowerBy = GetAreaItemPowerBy(totalPowerBy, memberAreaItemBuffList, CardParameterType.param1);
			return GetAreaItemPowerBy(totalPowerBy2, memberAreaItemBuffList, CardParameterType.param2) + areaItemPowerBy + GetAreaItemPowerBy(totalPowerBy3, memberAreaItemBuffList, CardParameterType.param3);
		}

		private static int GetAreaItemPowerBy(int param, global::System.Collections.Generic.List<global::Sekai.LiveDeckMemberBuff> memberAreaItemBuffList, CardParameterType paramType)
		{
			global::System.Collections.Generic.List<global::Sekai.LiveDeckMemberBuff>.Enumerator enumerator = memberAreaItemBuffList.GetEnumerator();
			float num = 0f;
			try
			{
				while (enumerator.MoveNext())
				{
					LiveDeckMemberBuff current = enumerator.Current;
					float num2;
					switch (paramType)
					{
					default:
						continue;
					case CardParameterType.param1:
						num2 = current.EffectValueParam1;
						break;
					case CardParameterType.param2:
						num2 = current.EffectValueParam2;
						break;
					case CardParameterType.param3:
						num2 = current.EffectValueParam3;
						break;
					}
					num += num2 * 0.01f * (float)param;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			int result;
			if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Floor(num);
				result = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			return result;
		}

		public static int GetCharacterRankBonusPower(MasterCard masterCard, UserCard userCard, UserCharacter userCharacter)
		{
			int rank = userCharacter?.characterRank ?? 1;
			int totalPowerBy = GetTotalPowerBy(masterCard, userCard, CardParameterType.param1, isIncludeCanvasBonus: true);
			int totalPowerBy2 = GetTotalPowerBy(masterCard, userCard, CardParameterType.param2, isIncludeCanvasBonus: true);
			int totalPowerBy3 = GetTotalPowerBy(masterCard, userCard, CardParameterType.param3, isIncludeCanvasBonus: true);
			int characterRankBonusPowerBy = GetCharacterRankBonusPowerBy(masterCard.characterId, rank, totalPowerBy, CardParameterType.param1);
			return GetCharacterRankBonusPowerBy(masterCard.characterId, rank, totalPowerBy2, CardParameterType.param2) + characterRankBonusPowerBy + GetCharacterRankBonusPowerBy(masterCard.characterId, rank, totalPowerBy3, CardParameterType.param3);
		}

		public static int GetCharacterRankBonusPower(MasterCard masterCard, UserCard userCard)
		{
			return GetCharacterRankBonusPower(masterCard, userCard, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(masterCard.characterId));
		}

		private static int GetCharacterRankBonusPowerBy(int charaId, int rank, int param, CardParameterType paramType)
		{
			switch (paramType)
			{
			case CardParameterType.param1:
			{
				float power3BonusRate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterRank(charaId, rank).power1BonusRate;
				int result2;
				if ((float)global::System.Math.Floor(power3BonusRate * 0.01f * (float)param) == float.PositiveInfinity)
				{
					result2 = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Floor(power3BonusRate * 0.01f * (float)param);
					result2 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				return result2;
			}
			default:
				return 0;
			case CardParameterType.param2:
			{
				float power3BonusRate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterRank(charaId, rank).power2BonusRate;
				int result3;
				if ((float)global::System.Math.Floor(power3BonusRate * 0.01f * (float)param) == float.PositiveInfinity)
				{
					result3 = int.MinValue;
				}
				else
				{
					float num3 = (float)global::System.Math.Floor(power3BonusRate * 0.01f * (float)param);
					result3 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				return result3;
			}
			case CardParameterType.param3:
			{
				float power3BonusRate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterRank(charaId, rank).power3BonusRate;
				int result;
				if ((float)global::System.Math.Floor(power3BonusRate * 0.01f * (float)param) == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num = (float)global::System.Math.Floor(power3BonusRate * 0.01f * (float)param);
					result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
			}
		}

		public static global::System.Linq.IOrderedEnumerable<global::Sekai.CardList.CellData> SortSkillEffectOrderBy(global::System.Collections.Generic.List<global::Sekai.CardList.CellData> cellDatas, SkillFilterType[] unCheckedFilterSkillTypes)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.CardList.CellData, int[]> skillSortData = GenerateSkillSortData(cellDatas);
			int[] sortSkillEffectPriority = SortSkillEffectPriority(unCheckedFilterSkillTypes);
			return cellDatas.OrderByDescending((CardList.CellData d) => global::System.Array.IndexOf(sortSkillEffectPriority, (int)(d.SkillFilterTypes.First() + -1))).ThenBy((CardList.CellData d) =>
			{
				int[] array = skillSortData[d];
				int[] array2 = sortSkillEffectPriority;
				if (array2.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				return array.GetValue(array2[0]);
			}).ThenBy((CardList.CellData d) =>
			{
				int[] array = skillSortData[d];
				int[] array2 = sortSkillEffectPriority;
				if (1u >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				return array.GetValue(array2[1]);
			})
				.ThenBy((CardList.CellData d) =>
				{
					int[] array = skillSortData[d];
					int[] array2 = sortSkillEffectPriority;
					if (2u >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					return array.GetValue(array2[2]);
				})
				.ThenBy((CardList.CellData d) =>
				{
					int[] array = skillSortData[d];
					int[] array2 = sortSkillEffectPriority;
					if (3u >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					return array.GetValue(array2[3]);
				});
		}

		public static global::System.Linq.IOrderedEnumerable<global::Sekai.CardList.CellData> SortSkillEffectOrderByDescending(global::System.Collections.Generic.List<global::Sekai.CardList.CellData> cellDatas, SkillFilterType[] unCheckedFilterSkillTypes)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.CardList.CellData, int[]> skillSortData = GenerateSkillSortData(cellDatas);
			int[] sortSkillEffectPriority = SortSkillEffectPriority(unCheckedFilterSkillTypes);
			return cellDatas.OrderBy((CardList.CellData d) => global::System.Array.IndexOf(sortSkillEffectPriority, (int)(d.SkillFilterTypes.First() + -1))).ThenByDescending((CardList.CellData d) =>
			{
				int[] array = skillSortData[d];
				int[] array2 = sortSkillEffectPriority;
				if (array2.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				return array.GetValue(array2[0]);
			}).ThenByDescending((CardList.CellData d) =>
			{
				int[] array = skillSortData[d];
				int[] array2 = sortSkillEffectPriority;
				if (1u >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				return array.GetValue(array2[1]);
			})
				.ThenByDescending((CardList.CellData d) =>
				{
					int[] array = skillSortData[d];
					int[] array2 = sortSkillEffectPriority;
					if (2u >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					return array.GetValue(array2[2]);
				})
				.ThenByDescending((CardList.CellData d) =>
				{
					int[] array = skillSortData[d];
					int[] array2 = sortSkillEffectPriority;
					if (3u >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					return array.GetValue(array2[3]);
				});
		}

		private static global::System.Collections.Generic.Dictionary<global::Sekai.CardList.CellData, int[]> GenerateSkillSortData(global::System.Collections.Generic.List<global::Sekai.CardList.CellData> cellDatas)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.CardList.CellData, int[]> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.CardList.CellData, int[]>(cellDatas.Count);
			if (cellDatas.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					CardList.CellData cellData = cellDatas[num];
					bool flag = UseDoubleSkill(cellData.ViewData.CardId);
					CardThumbnailViewDataBase viewData = cellData.ViewData;
					MasterSkill masterSkill = ((!flag) ? viewData.MasterSkill : viewData.SpecialTrainingMasterSkill);
					if (masterSkill != null)
					{
						MasterSkillEffect[] skillEffects = masterSkill.skillEffects;
						if (skillEffects == null || skillEffects.Length == 0)
						{
							object[] array = new object[1];
							object obj = masterSkill.id;
							string formatMessage;
							if (obj != null)
							{
								array[0] = obj;
								formatMessage = "MasterSkillEffectが見つからない. skillId.{0}";
							}
							else
							{
								array[0] = obj;
								formatMessage = "MasterSkillEffectが見つからない. skillId.{0}";
							}
							global::CP.LogUtility.LogError(formatMessage, array);
							dictionary = null;
							break;
						}
						dictionary.Add(key: cellData, value: CreateSkillValues(masterSkill, viewData.SkillLv, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.characters.FirstOrDefault((UserCharacter chara) =>
						{
							CardList.CellData cellData2 = cellData;
							return chara.characterId == cellData2.MasterCharacter.id;
						}).characterRank));
						if (num + 1 >= cellDatas.Count)
						{
							break;
						}
						num++;
						continue;
					}
					global::CP.LogUtility.LogError("MasterSkillが見つからない.");
					dictionary = null;
					break;
				}
			}
			return dictionary;
		}

		private static int[] CreateSkillValues(MasterSkill skill, int skillLv, int characterRank)
		{
			int[] array = new int[4];
			MasterSkillEffect[] array2 = skill.skillEffects.OrderBy((MasterSkillEffect s) => (int)s.SkillEffectType).ToArray();
			if (array2.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				int num3 = 0;
				global::System.Predicate<global::Sekai.MasterSkillEffectDetail> predicate2 = default;
				while (true)
				{
					MasterSkillEffect masterSkillEffect = array2[(nint)num];
					global::System.Predicate<global::Sekai.MasterSkillEffectDetail> predicate = predicate2;
					MasterSkillEffectDetail[] skillEffectDetails = masterSkillEffect.skillEffectDetails;
					if (predicate == null)
					{
						predicate = (predicate2 = (MasterSkillEffectDetail sef) => sef.level == skillLv);
					}
					MasterSkillEffectDetail masterSkillEffectDetail = global::System.Array.Find(skillEffectDetails, predicate);
					SkillEffectType skillEffectType = masterSkillEffect.SkillEffectType;
					if ((uint)skillEffectType <= 9u)
					{
						int num5;
						int num7;
						int num4;
						int id;
						switch (skillEffectType)
						{
						case SkillEffectType.other_member_score_up_reference_rate:
						{
							int num6 = array.Length;
							num5 = array[1];
							num7 = masterSkillEffectDetail.activateEffectValue2;
							goto IL_02ed;
						}
						case SkillEffectType.score_up_character_rank:
							if (!CheckSkillCharacterRankCondition(masterSkillEffect, characterRank))
							{
								break;
							}
							goto case SkillEffectType.score_up_multi_live_others;
						case SkillEffectType.score_up_multi_live_others:
						case SkillEffectType.score_up_auto_play:
						case SkillEffectType.score_up_unit_count:
						{
							int num9 = array.Length;
							num5 = array[1];
							num7 = masterSkillEffectDetail.activateEffectValue;
							goto IL_02ed;
						}
						case SkillEffectType.score_up_keep:
						case SkillEffectType.score_up_condition_life:
						{
							int num10 = array.Length;
							num5 = array[1];
							int activateEffectValue2 = masterSkillEffectDetail.activateEffectValue;
							num4 = skill.id + activateEffectValue2 * 100;
							goto IL_03f0;
						}
						case SkillEffectType.life_recovery:
						{
							int num11 = array.Length;
							int num12 = array[2];
							int activateEffectValue3 = masterSkillEffectDetail.activateEffectValue;
							array[2] = ((num12 >= activateEffectValue3) ? num12 : activateEffectValue3);
							break;
						}
						case SkillEffectType.judgment_up:
						{
							int num8 = array[3];
							ActivateNotesJudgmentType activateNotesJudgmentType = masterSkillEffect.ActivateNotesJudgmentType;
							array[3] = (int)(((int)activateNotesJudgmentType <= num8) ? ((ActivateNotesJudgmentType)(-1)) : activateNotesJudgmentType);
							break;
						}
						default:
							{
								int activateEffectValue = masterSkillEffectDetail.activateEffectValue;
								int[] array3 = CalculateScoreUpSkillValue(array, activateEffectValue, skill, masterSkillEffect);
								if (num2 < activateEffectValue && skill.skillFilterId == 2)
								{
									num2 = masterSkillEffectDetail.activateEffectValue;
								}
								break;
							}
							IL_03f0:
							array[1] = ((num4 <= num5) ? num5 : num4);
							break;
							IL_02ed:
							if (1u >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							id = skill.id;
							num4 = ((num2 > 0) ? (num2 * 100) : 0) + num7 * 100 + id;
							goto IL_03f0;
						}
					}
					if (num3 + 1 >= array2.Length)
					{
						break;
					}
					num = (uint)(num3 + 1);
					num3++;
				}
				return array;
			}
			return array;
		}

		private static int[] CalculateScoreUpSkillValue(int[] skillValues, int activateEffectValue, MasterSkill skill, MasterSkillEffect skillEffect)
		{
			if (skill.skillFilterId == 2)
			{
				MasterSkillEnhance skillEnhance = skillEffect.skillEnhance;
				
				if (1u >= (uint)skillValues.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int id = skill.id;
				
			}
			else if (skillValues[0] < activateEffectValue)
			{
				skillValues[0] = activateEffectValue;
			}
			return skillValues;
		}

		private static int CalculateSpecialScoreUpSkillValue(int currentValue, int activateEffectValue, MasterSkill skill, int baseScoreEffectValue = 0)
		{
			int id = skill.id;
			return (((baseScoreEffectValue > 0) ? (baseScoreEffectValue * 100) : 0) + activateEffectValue * 100 + id <= currentValue) ? currentValue : (((baseScoreEffectValue > 0) ? (baseScoreEffectValue * 100) : 0) + activateEffectValue * 100 + id);
		}

		private static int CalculateJudgmentUpSkillValue(int currentValue, MasterSkillEffect skillEffect)
		{
			ActivateNotesJudgmentType activateNotesJudgmentType = skillEffect.ActivateNotesJudgmentType;
			return (int)(((int)activateNotesJudgmentType <= currentValue) ? ((ActivateNotesJudgmentType)(-1)) : activateNotesJudgmentType);
		}

		private static int CalculateLifeRecoverySkillValue(int currentValue, int activateEffectValue)
		{
			return (currentValue >= activateEffectValue) ? currentValue : activateEffectValue;
		}

		private static bool CheckSkillCharacterRankCondition(MasterSkillEffect skillEffect, int characterRank)
		{
			ConditionType conditionType = skillEffect.ConditionType;
			if ((uint)conditionType <= 4u)
			{
				return conditionType switch
				{
					ConditionType.equals => skillEffect.activateCharacterRank == characterRank, 
					ConditionType.under => skillEffect.activateCharacterRank > characterRank, 
					ConditionType.equals_or_under => skillEffect.activateCharacterRank >= characterRank, 
					ConditionType.over => skillEffect.activateCharacterRank < characterRank, 
					_ => skillEffect.activateCharacterRank <= characterRank, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException($"【ConditionType】{skillEffect.ConditionType} is not supported.");
		}

		private static int[] SortSkillEffectPriority(SkillFilterType[] unCheckedFilterSkillTypes)
		{
			bool[] array = new bool[4];
			if (unCheckedFilterSkillTypes.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					SkillFilterType skillFilterType = unCheckedFilterSkillTypes[(nint)num];
					array[(nint)(((uint)(skillFilterType + -2) > 2u) ? 0L : ((skillFilterType + -2 == 0) ? 1L : ((skillFilterType + -2 != SkillFilterType.Score) ? 2L : 3L)))] = true;
					if (num + 1L >= unCheckedFilterSkillTypes.Length)
					{
						break;
					}
					num++;
				}
			}
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(4);
			int num2 = array.Length;
			uint num3;
			if (num2 < 1)
			{
				num3 = (uint)num2;
			}
			else
			{
				long num4 = 0L;
				uint num5 = (uint)num2;
				int num6 = -32;
				int num7 = 0;
				int num8;
				while (true)
				{
					if ((uint)num4 >= num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!array[(nint)(num6 + 32L)])
					{
						list.Add(num7);
					}
					num8 = array.Length;
					if (num4 + 1L >= num8)
					{
						break;
					}
					num4++;
					num5 = (uint)num8;
					num6++;
					num7++;
				}
				num3 = (uint)num8;
			}
			if ((int)num3 >= 1)
			{
				long num9 = 0L;
				uint num10 = num3;
				int num11 = -32;
				int num12 = 0;
				while (true)
				{
					if ((uint)num9 >= num10)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array[(nint)(num11 + 32L)])
					{
						list.Add(num12);
						num10 = num3;
					}
					if (num9 + 1L >= (int)num10)
					{
						break;
					}
					num9++;
					num11++;
					num12++;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		private static int SkillFilterTypeToSortSkillEffect(SkillFilterType type)
		{
			if ((uint)(type + -2) <= 2u)
			{
				return (type + -2 == 0) ? 1 : ((type + -2 != SkillFilterType.Score) ? 2 : 3);
			}
			return 0;
		}

		public static bool UseDoubleSkill(int cardId)
		{
			MasterCard masterCard = GetMasterCard(cardId);
			UserCard userCard = GetUserCard(masterCard);
			if (masterCard.HasSpecialTrainingSkill)
			{
				if (!(userCard.defaultImage == "special_training"))
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public static MasterSkill GetCurrentSkill(int cardId)
		{
			MasterCard masterCard = GetMasterCard(cardId);
			MasterDataManager instance;
			int id;
			if (masterCard.HasSpecialTrainingSkill)
			{
				if (!UseDoubleSkill(cardId))
				{
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					id = masterCard.skillId;
				}
				else
				{
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					id = masterCard.specialTrainingSkillId.Value;
				}
			}
			else
			{
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
				id = masterCard.skillId;
			}
			return instance.GetMasterSkill(id);
		}

		public static string GetDisplaySkillDescription(MasterSkill skill, string description, int skillLv, int characterId, bool isCharacterRankMax = false, string valueFormat = "")
		{
			string result;
			if (skill != null)
			{
				MasterSkillEffect[] skillEffects = skill.skillEffects;
				object[] array3;
				string formatMessage;
				if (skillEffects != null && skillEffects.Length != 0)
				{
					if (!string.IsNullOrEmpty(description))
					{
						global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(description);
						result = string.Empty;
						global::System.Text.RegularExpressions.MatchCollection matchCollection = global::System.Text.RegularExpressions.Regex.Matches(description, "\\{{([0-9,]+);([" + string.Join("|", SkillDescriptionFormats) + "])\\}}");
						if (matchCollection.Count >= 1)
						{
							int num = 0;
							while (true)
							{
								string value = matchCollection[num].Value;
								string text = value.Replace("{", string.Empty).Replace("}", string.Empty);
								int num2 = text.IndexOf(';');
								string text2 = text.Substring(0, num2);
								string[] array = text2.Split(',');
								int[] skillEffectIds = global::System.Array.ConvertAll(array, int.Parse);
								string text3 = text.Substring(num2 + 1);
								MasterSkillEffect[] array2 = global::System.Array.FindAll(skill.skillEffects, (MasterSkillEffect se) => skillEffectIds.Contains(se.id));
								global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>>();
								if (text3 != "c")
								{
									if (array2 != null)
									{
										int num3 = array2.Length;
										if (num3 != 0)
										{
											if (num3 >= 1)
											{
												long num4 = 0L;
												int num5 = 0;
												while (true)
												{
													MasterSkillEffect masterSkillEffect = array2[(nint)num4];
													MasterSkillEffectDetail[] skillEffectDetails = masterSkillEffect.skillEffectDetails;
													if (skillEffectDetails != null)
													{
														int num6 = skillEffectDetails.Length;
														if (num6 != 0 && num6 >= 1)
														{
															long num7 = 0L;
															int num8 = 0;
															while (true)
															{
																MasterSkillEffectDetail masterSkillEffectDetail = skillEffectDetails[(nint)num7];
																if (masterSkillEffectDetail.level == skillLv)
																{
																	int id = masterSkillEffect.id;
																	global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> keyValuePair = default;
																	list.Add(new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>(id, masterSkillEffectDetail));
																	num6 = skillEffectDetails.Length;
																}
																if (num8 + 1 >= num6)
																{
																	break;
																}
																num7++;
																num8++;
															}
															num3 = array2.Length;
														}
													}
													if (num5 + 1 >= num3)
													{
														break;
													}
													num4 = (uint)(num5 + 1);
													num5++;
												}
											}
											using (global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>>.Enumerator enumerator = list.GetEnumerator())
											{
												while (enumerator.MoveNext())
												{
												}
											}
											goto IL_06dd;
										}
									}
									global::CP.LogUtility.LogError("MasterSkillEffectが見つからない. matchStr.{0} skillId.{1} skillEffectIdStr.{2}", value, skill.id, array);
									goto IL_0736;
								}
								IL_06dd:
								global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Replace(value, GetValueByDataType(text3, valueFormat, skill, list, array2, skillLv, isCharacterRankMax, characterId, value, text2));
								result = stringBuilder.ToString();
								IL_0736:
								if (num + 1 >= matchCollection.Count)
								{
									break;
								}
								num++;
							}
						}
						return result;
					}
					array3 = new object[1];
					object obj = skill.id;
					if (obj != null)
					{
						if (!(obj is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array3[0] = obj;
						formatMessage = "nullかemptyの説明文. skillId.{0}";
					}
					else
					{
						array3[0] = obj;
						formatMessage = "nullかemptyの説明文. skillId.{0}";
					}
				}
				else
				{
					array3 = new object[1];
					object obj3 = skill.id;
					if (obj3 != null)
					{
						if (!(obj3 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array3[0] = obj3;
						formatMessage = "MasterSkillEffectが見つからない. skillId.{0}";
					}
					else
					{
						array3[0] = obj3;
						formatMessage = "MasterSkillEffectが見つからない. skillId.{0}";
					}
				}
				global::CP.LogUtility.LogError(formatMessage, array3);
				result = description;
			}
			else
			{
				global::CP.LogUtility.LogError("MasterSkillが見つからない.");
				result = description;
			}
			return result;
		}

		public static string GetDisplaySkillDescriptionFromTo(MasterSkill skill, string description, int fromSkillLv, int toSkillLv, int characterId)
		{
			if (skill != null)
			{
				MasterSkillEffect[] skillEffects = skill.skillEffects;
				object[] array;
				if (skillEffects != null && skillEffects.Length != 0)
				{
					if (string.IsNullOrEmpty(description))
					{
						array = new object[1];
						object obj = skill.id;
						string formatMessage;
						if (obj != null)
						{
							array[0] = obj;
							formatMessage = "nullかemptyの説明文. skillId.{0}";
						}
						else
						{
							array[0] = obj;
							formatMessage = "nullかemptyの説明文. skillId.{0}";
						}
						global::CP.LogUtility.LogError(formatMessage, array);
						return description;
					}
					string format = "<color=" + PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_pk) + ">{0}</color>";
					global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(description);
					global::System.Text.RegularExpressions.MatchCollection matchCollection = global::System.Text.RegularExpressions.Regex.Matches(description, "\\{{([0-9,]+);([" + string.Join("|", SkillDescriptionFormats) + "])\\}}");
					if (matchCollection.Count >= 1)
					{
						int num = 0;
						while (true)
						{
							string value = matchCollection[num].Value;
							string text = value.Replace("{", string.Empty).Replace("}", string.Empty);
							int num2 = text.IndexOf(';');
							string text2 = text.Substring(0, num2);
							string[] array2 = text2.Split(',');
							int[] skillEffectIds = global::System.Array.ConvertAll(array2, int.Parse);
							string text3 = text.Substring(num2 + 1);
							MasterSkillEffect[] array3 = global::System.Array.FindAll(skill.skillEffects, (MasterSkillEffect se) => skillEffectIds.Contains(se.id));
							global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>>();
							global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>> list2 = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>>();
							if (!(text3 != "c"))
							{
								goto IL_089c;
							}
							if (array3 != null)
							{
								int num3 = array3.Length;
								if (num3 != 0)
								{
									if (num3 >= 1)
									{
										long num4 = 0L;
										int num5 = 0;
										while (true)
										{
											MasterSkillEffect masterSkillEffect = array3[(nint)num4];
											MasterSkillEffectDetail[] skillEffectDetails = masterSkillEffect.skillEffectDetails;
											if (skillEffectDetails != null)
											{
												int num6 = skillEffectDetails.Length;
												if (num6 != 0)
												{
													if (num6 >= 1)
													{
														long num7 = 0L;
														int num8 = 0;
														while (true)
														{
															MasterSkillEffectDetail masterSkillEffectDetail = skillEffectDetails[(nint)num7];
															if (masterSkillEffectDetail.level == fromSkillLv)
															{
																int id = masterSkillEffect.id;
																global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> keyValuePair = default;
																list.Add(new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>(id, masterSkillEffectDetail));
																num6 = skillEffectDetails.Length;
															}
															if (num8 + 1 >= num6)
															{
																break;
															}
															num7++;
															num8++;
														}
														skillEffectDetails = masterSkillEffect.skillEffectDetails;
													}
													if (skillEffectDetails.Length >= 1)
													{
														long num9 = 0L;
														int num10 = 0;
														while (true)
														{
															MasterSkillEffectDetail masterSkillEffectDetail2 = skillEffectDetails[(nint)num9];
															if (masterSkillEffectDetail2.level == toSkillLv)
															{
																int id2 = masterSkillEffect.id;
																global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> keyValuePair2 = default;
																list2.Add(new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>(id2, masterSkillEffectDetail2));
															}
															if (num10 + 1 >= skillEffectDetails.Length)
															{
																break;
															}
															num9 = (uint)(num10 + 1);
															num10++;
														}
													}
													num3 = array3.Length;
												}
											}
											if (num5 + 1 >= num3)
											{
												break;
											}
											num4 = (uint)(num5 + 1);
											num5++;
										}
									}
									using (global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>>.Enumerator enumerator = list.GetEnumerator())
									{
										while (enumerator.MoveNext())
										{
										}
									}
									using (global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>>.Enumerator enumerator2 = list2.GetEnumerator())
									{
										while (enumerator2.MoveNext())
										{
										}
									}
									goto IL_089c;
								}
							}
							global::CP.LogUtility.LogError("MasterSkillEffectが見つからない. matchStr.{0} skillId.{1} skillEffectIdStr.{2}", value, skill.id, array2);
							IL_095d:
							if (num + 1 >= matchCollection.Count)
							{
								break;
							}
							num++;
							continue;
							IL_089c:
							string valueByDataType = GetValueByDataType(text3, "", skill, list, array3, fromSkillLv, isCharacterRankMax: false, characterId, value, text2);
							string text4 = GetValueByDataType(text3, "", skill, list2, array3, toSkillLv, isCharacterRankMax: false, characterId, value, text2);
							if (valueByDataType != text4)
							{
								text4 = string.Format(format, text4);
							}
							global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Replace(value, text4);
							goto IL_095d;
						}
					}
					return stringBuilder.ToString();
				}
				array = new object[1];
				object obj2 = skill.id;
				if (obj2 != null)
				{
					array[0] = obj2;
					global::CP.LogUtility.LogError("MasterSkillEffectが見つからない. skillId.{0}", array);
					return description;
				}
				array[0] = obj2;
				global::CP.LogUtility.LogError("MasterSkillEffectが見つからない. skillId.{0}", array);
				return description;
			}
			global::CP.LogUtility.LogError("MasterSkillが見つからない.");
			return description;
		}

		private static string GetValueByDataType(string dataType, string valueFormat, MasterSkill skill, global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>> skillEffectDetails, MasterSkillEffect[] skillEffects, int skillLv, bool isCharacterRankMax, int characterId, string matchStr, string skillEffectIdStr)
		{
			string text = string.Empty;
			uint num = _003CPrivateImplementationDetails_003E.ComputeStringHash(dataType);
			if (num <= 3893112696u)
			{
				if (num <= 3775669363u)
				{
					if (num != 3758891744u)
					{
						if (num != 3775669363u || !(dataType == "d"))
						{
							goto IL_07c2;
						}
						text = skillEffectDetails.Sum((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> x) => x.Value.activateEffectDuration).ToString();
					}
					else
					{
						if (!(dataType == "e"))
						{
							goto IL_07c2;
						}
						int num2 = skillEffects.Length;
						if (num2 >= 1)
						{
							int num3 = 0;
							long num4 = 0L;
							int num5 = 0;
							int num6 = 0;
							while (true)
							{
								if (num2 == num3)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								MasterSkillEnhance skillEnhance = skillEffects[(nint)num4].skillEnhance;
								if (skillEnhance != null)
								{
									int activateEffectValue = skillEnhance.activateEffectValue;
									num5 = activateEffectValue + num6;
									num6 = activateEffectValue + num6;
								}
								if (num2 == num3 + 1)
								{
									break;
								}
								num4 = (uint)(num3 + 1);
								num3++;
							}
							text = num5.ToString();
						}
						else
						{
							text = 0.ToString();
						}
					}
				}
				else if (num != 3859557458u)
				{
					if (num != 3893112696u || !(dataType == "m"))
					{
						goto IL_07c2;
					}
					if (skillEffects.Length >= 1)
					{
						int num7 = 0;
						long num8 = 0L;
						int num9 = 0;
						int num10 = 0;
						while (true)
						{
							if ((uint)num7 >= (uint)skillEffects.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							MasterSkillEffect effect = skillEffects[(nint)num8];
							if (effect.skillEnhance != null)
							{
								global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> keyValuePair = skillEffectDetails.First((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> x) => effect.id == x.Key);
								int num11 = GetEffectValueWithMaxEnhance(keyValuePair.Value, effect);
								num9 = num11 + num10;
								num10 = num11 + num10;
							}
							if (num7 + 1 >= skillEffects.Length)
							{
								break;
							}
							num7++;
							num8++;
						}
						text = num9.ToString();
					}
					else
					{
						text = 0.ToString();
					}
				}
				else
				{
					if (!(dataType == "c"))
					{
						goto IL_07c2;
					}
					text = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(characterId).FullName;
				}
				goto IL_09fc;
			}
			int num12;
			if (num <= 4027333648u)
			{
				if (num != 3926667934u)
				{
					if (num == 4027333648u && dataType == "u")
					{
						num12 = GetCurrentSumByUnitCountSkill(skillEffectDetails, skillEffects, skillLv);
						text = num12.ToString();
						goto IL_09fc;
					}
				}
				else if (dataType == "o")
				{
					num12 = GetCurrentSumByMaxOtherMemberReferenceRateSkill(skillEffectDetails, skillEffects, skillLv);
					text = num12.ToString();
					goto IL_09fc;
				}
			}
			else if (num != 4077666505u)
			{
				if (num != 4127999362u)
				{
					if (num == 4144776981u && dataType == "r")
					{
						num12 = GetScoreUpCharacterRankEffectValue(skill, characterId, skillLv, isCharacterRankMax);
						text = num12.ToString();
						goto IL_09fc;
					}
				}
				else if (dataType == "s")
				{
					num12 = GetCurrentSumByCharacterRankSkill(skill, skillEffectDetails, skillEffects, skillLv, isCharacterRankMax, characterId);
					text = num12.ToString();
					goto IL_09fc;
				}
			}
			else if (dataType == "v")
			{
				num12 = skillEffectDetails.Sum((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> x) => x.Value.activateEffectValue);
				text = num12.ToString();
				goto IL_09fc;
			}
			IL_07c2:
			object[] array = new object[4]
			{
				matchStr,
				skill.id,
				skillEffects.Select((MasterSkillEffect x) => x.id),
				null
			};
			if (skillEffectIdStr != null)
			{
				array[3] = skillEffectIdStr;
				global::CP.LogUtility.LogError("この種別のスキル説明文フォーマットには対応していません.  matchStr.{0} フォーマット種別.{1} skillId.{2} skillEffectId.{3}", array);
			}
			else
			{
				array[3] = skillEffectIdStr;
				global::CP.LogUtility.LogError("この種別のスキル説明文フォーマットには対応していません.  matchStr.{0} フォーマット種別.{1} skillId.{2} skillEffectId.{3}", array);
			}
			IL_09fc:
			if (!string.IsNullOrEmpty(valueFormat))
			{
				text = string.Format(valueFormat, text);
			}
			return text;
		}

		private static int GetCurrentSumByCharacterRankSkill(MasterSkill skill, global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>> skillEffectDetails, MasterSkillEffect[] skillEffects, int skillLv, bool isCharacterRankMax, int characterId)
		{
			int num2;
			int num3;
			if (skillEffects.Length >= 1)
			{
				long num = 0L;
				num2 = 0;
				num3 = 0;
				while (true)
				{
					if ((uint)num >= (uint)skillEffects.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterSkillEffect effect = skillEffects[(nint)num];
					switch (effect.SkillEffectType)
					{
					case SkillEffectType.score_up:
						num2 = skillEffectDetails.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> x) => effect.id == x.Key).Sum((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> x) => x.Value.activateEffectValue);
						break;
					default:
						global::CP.LogUtility.LogError("想定外のSkillEffectType: " + effect.skillEffectType);
						break;
					case SkillEffectType.score_up_character_rank:
						num3 = GetScoreUpCharacterRankEffectValue(skill, characterId, skillLv, isCharacterRankMax);
						break;
					}
					if (num + 1L >= skillEffects.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0;
				num3 = 0;
			}
			return num2 + num3;
		}

		private static int GetScoreUpCharacterRankEffectValue(MasterSkill skill, int characterId, int skillLv, bool isCharacterRankMax)
		{
			int characterRank = ((!isCharacterRankMax) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.characters.FirstOrDefault((UserCharacter x) => x.characterId == characterId).characterRank : (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel("character")
				select x.level).Max());
			MasterSkillEffect masterSkillEffect = skill.skillEffects.LastOrDefault((MasterSkillEffect x) => x.SkillEffectType == SkillEffectType.score_up_character_rank && x.activateCharacterRank <= characterRank);
			if (masterSkillEffect == null)
			{
				return 0;
			}
			return masterSkillEffect.skillEffectDetails.FirstOrDefault((MasterSkillEffectDetail x) => x.level == skillLv)?.activateEffectValue ?? 0;
		}

		private static int GetCurrentSumByMaxOtherMemberReferenceRateSkill(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>> skillEffectDetails, MasterSkillEffect[] skillEffects, int skillLv)
		{
			int num2;
			int num3;
			if (skillEffects.Length >= 1)
			{
				long num = 0L;
				num2 = 0;
				num3 = 0;
				while (true)
				{
					MasterSkillEffect effect = skillEffects[(nint)num];
					global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> keyValuePair = skillEffectDetails.First((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> x) =>
					{
						if (effect.id == x.Key)
						{
							return x.Value.level == skillLv;
						}
						return false;
					});
					switch (effect.SkillEffectType)
					{
					case SkillEffectType.score_up:
						num2 = keyValuePair.Value.activateEffectValue;
						break;
					default:
						global::CP.LogUtility.LogError("想定外のSkillEffectType: " + effect.skillEffectType);
						break;
					case SkillEffectType.other_member_score_up_reference_rate:
						num3 = keyValuePair.Value.activateEffectValue2;
						break;
					}
					if (num + 1L >= skillEffects.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0;
				num3 = 0;
			}
			return num2 + num3;
		}

		private static int GetCurrentSumByUnitCountSkill(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>> skillEffectDetails, MasterSkillEffect[] skillEffects, int skillLv)
		{
			int num2;
			int num3;
			if (skillEffects.Length >= 1)
			{
				long num = 0L;
				num2 = 0;
				num3 = 0;
				while (true)
				{
					MasterSkillEffect effect = skillEffects[(nint)num];
					global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> keyValuePair = skillEffectDetails.First((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> x) =>
					{
						if (effect.id == x.Key)
						{
							return x.Value.level == skillLv;
						}
						return false;
					});
					switch (effect.SkillEffectType)
					{
					case SkillEffectType.score_up:
						num2 = keyValuePair.Value.activateEffectValue;
						break;
					default:
						global::CP.LogUtility.LogError("想定外のSkillEffectType: " + effect.skillEffectType);
						break;
					case SkillEffectType.score_up_unit_count:
					{
						int activateEffectValue = keyValuePair.Value.activateEffectValue;
						num3 = ((num3 >= activateEffectValue) ? num3 : activateEffectValue);
						break;
					}
					}
					if (num + 1L >= skillEffects.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0;
				num3 = 0;
			}
			return num2 + num3;
		}

		public static int GetScoreUpEffectValue(MasterSkill skill, int skillLv, int characterId)
		{
			if (skill != null)
			{
				MasterSkillEffect[] skillEffects = skill.skillEffects;
				if (skillEffects == null)
				{
					return 0;
				}
				if (skillEffects.Length == 0)
				{
					return 0;
				}
				global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>>();
				MasterSkillEffect[] skillEffects2 = skill.skillEffects;
				if (skillEffects2.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						MasterSkillEffect masterSkillEffect = skillEffects2[(nint)num];
						MasterSkillEffectDetail[] skillEffectDetails = masterSkillEffect.skillEffectDetails;
						if (skillEffectDetails != null)
						{
							MasterSkillEffectDetail masterSkillEffectDetail = global::System.Array.Find(skillEffectDetails, (MasterSkillEffectDetail x) => x.level == skillLv);
							if (masterSkillEffectDetail != null)
							{
								int id = masterSkillEffect.id;
								global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> keyValuePair = default;
								list.Add(new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>(id, masterSkillEffectDetail));
							}
						}
						if (num2 + 1 >= skillEffects2.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				if (list.Count == 0)
				{
					return 0;
				}
				bool flag = skill.skillEffects.Any((MasterSkillEffect e) => e.SkillEffectType == SkillEffectType.other_member_score_up_reference_rate);
				MasterSkillEffect[] skillEffects3 = skill.skillEffects;
				if (flag)
				{
					return GetCurrentSumByMaxOtherMemberReferenceRateSkill(list, skillEffects3, skillLv);
				}
				bool flag2 = skillEffects3.Any((MasterSkillEffect e) => e.SkillEffectType == SkillEffectType.score_up_unit_count);
				MasterSkillEffect[] skillEffects4 = skill.skillEffects;
				if (flag2)
				{
					return GetCurrentSumByUnitCountSkill(list, skillEffects4, skillLv);
				}
				if (skillEffects4.Any((MasterSkillEffect e) => e.SkillEffectType == SkillEffectType.score_up_character_rank))
				{
					return GetCurrentSumByCharacterRankSkill(skill, list, skill.skillEffects, skillLv, isCharacterRankMax: false, characterId);
				}
				global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>>.Enumerator enumerator = list.GetEnumerator();
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				while (true)
				{
					MasterSkillEffectDetail value3;
					MasterSkillEffectDetail value2;
					MasterSkillEffectDetail value;
					int num6;
					try
					{
						if (enumerator.MoveNext())
						{
							global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail> pair = enumerator.Current;
							MasterSkillEffect masterSkillEffect2 = global::System.Array.Find(skill.skillEffects, (MasterSkillEffect e) => e.id == ((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>)pair).Key);
							if (masterSkillEffect2 == null)
							{
								continue;
							}
							switch (masterSkillEffect2.SkillEffectType)
							{
							default:
							{
								SkillEffectType skillEffectType = masterSkillEffect2.SkillEffectType;
								if ((uint)skillEffectType > 9u || (((1 << (int)skillEffectType) & 1) | (int)((((uint)(1 << (int)skillEffectType) >> 3) & 0x7F) << 3)) == 0)
								{
									continue;
								}
								value3 = ((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>)pair).Value;
								goto IL_073c;
							}
							case SkillEffectType.score_up_condition_life:
								value2 = ((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>)pair).Value;
								goto IL_074f;
							case SkillEffectType.score_up_keep:
								value = ((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>)pair).Value;
								goto IL_0784;
							case SkillEffectType.score_up:
								num6 = GetEffectValueWithMaxEnhance(((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterSkillEffectDetail>)pair).Value, masterSkillEffect2);
								break;
							}
							goto IL_07bf;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_07bf:
					num5 = num6 + num5;
					continue;
					IL_073c:
					num6 = value3.activateEffectValue;
					goto IL_07bf;
					IL_074f:
					int activateEffectValue = value2.activateEffectValue;
					num4 = ((num4 <= activateEffectValue) ? activateEffectValue : num4);
					continue;
					IL_0784:
					int activateEffectValue2 = value.activateEffectValue;
					num3 = ((num3 <= activateEffectValue2) ? activateEffectValue2 : num3);
				}
				return num3 + num4 + num5;
			}
			return 0;
		}

		private static int GetEffectValueWithMaxEnhance(MasterSkillEffectDetail detail, MasterSkillEffect effect)
		{
			MasterSkillEnhance skillEnhance = effect.skillEnhance;
			int num = detail.activateEffectValue;
			if (skillEnhance != null)
			{
				
			}
			return num;
		}

		private static bool IsScoreUpEffectType(SkillEffectType type)
		{
			if (type != SkillEffectType.score_up)
			{
				return (uint)(type + -3) < 7u;
			}
			return true;
		}

		private static int GetBuffPower(MasterCard masterCard, UserCard userCard, MultiUnitBonusEvaluation multiUnitEval = MultiUnitBonusEvaluation.ByDeck)
		{
			return GetBuffPower(masterCard, userCard, multiUnitEval, GetFixtureBonusLimitRate());
		}

		private static int GetBuffPower(MasterCard masterCard, UserCard userCard, MultiUnitBonusEvaluation multiUnitEval, float fixtureBonusLimitRate)
		{
			int num = global::System.Convert.ToInt32(GetAreaItemPower(masterCard, userCard, null, multiUnitEval));
			return GetCharacterRankBonusPower(masterCard, userCard) + num + GetGateBonus(masterCard, userCard) + GetFixtureBonus(masterCard, userCard, fixtureBonusLimitRate);
		}

		public static double GetAreaItemRate(MasterAreaItemLevel item)
		{
			return global::System.Math.Round((item.power1BonusRate + item.power2BonusRate + item.power3BonusRate) / 3f, 1, global::System.MidpointRounding.AwayFromZero);
		}

		public static double GetCharacterRankRate(int characterId, int rank)
		{
			return GetCharacterRankRate(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterRank(characterId, rank));
		}

		public static double GetCharacterRankRate(MasterCharacterRank rank)
		{
			return global::System.Math.Round((rank.power1BonusRate + rank.power2BonusRate + rank.power3BonusRate) / 3f, 1, global::System.MidpointRounding.AwayFromZero);
		}

		public static UnitType GetUnitTypeOf(MasterCard card)
		{
			UnitType unitType = card.SupportUnitType;
			if (unitType == UnitType.none)
			{
				unitType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(card.characterId).UnitType;
			}
			return unitType;
		}

		public static int GetSortRarityValue(MasterCard a, MasterCard b)
		{
			MasterCardRarity rarityInfo = GetRarityInfo(a);
			if (rarityInfo == null)
			{
				throw new global::System.NullReferenceException();
			}
			int seq = GetRarityInfo(b).seq;
			return rarityInfo.seq.CompareTo(seq);
		}

		public static int GetSortRarityValue(UserCard a, UserCard b)
		{
			MasterCardRarity rarityInfo = GetRarityInfo(a);
			if (rarityInfo == null)
			{
				throw new global::System.NullReferenceException();
			}
			int seq = GetRarityInfo(b).seq;
			return rarityInfo.seq.CompareTo(seq);
		}

		public static int GetActiveRarityIconCount(CardRarityType rarity)
		{
			return (int)((rarity == CardRarityType.rarity_birthday) ? CardRarityType.rarity_1 : rarity);
		}

		private static string ConvertRarityTypeToSkillLevelType(CardRarityType rarity)
		{
			return ((uint)(rarity + -1) >= 5u) ? string.Empty : (rarity switch
			{
				CardRarityType.rarity_1 => "card_skill_1", 
				CardRarityType.rarity_2 => "card_skill_2", 
				CardRarityType.rarity_3 => "card_skill_3", 
				CardRarityType.rarity_4 => "card_skill_4", 
				_ => "card_skill_birthday", 
			});
		}

		public static bool IsFilteringTarget(int cardId, CharaTicketItemFilterDialog.SettingData settingData)
		{
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
			if (masterCard != null)
			{
				CardList.FilterUnit filterUnit = settingData.FilterUnit;
				byte b = ConvertUnitByte(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId).unit);
				byte b2 = ConvertUnitByte(masterCard.supportUnit);
				if (filterUnit != CardList.FilterUnit.All && filterUnit != (CardList.FilterUnit)b && filterUnit != (CardList.FilterUnit)b2)
				{
					return false;
				}
				CardList.FilterAttribute filterAttribute = settingData.FilterAttribute;
				byte b3 = ConvertAttributeByte(masterCard.attr);
				if (filterAttribute != CardList.FilterAttribute.All && filterAttribute != (CardList.FilterAttribute)b3)
				{
					return false;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(masterCard.id) != null)
				{
					if (settingData.FilterAlreadyHaveChara != CharaTicketItemFilterDialog.FilterAlreadyHave.OnlyNotHave)
					{
						return IsCostumeFilteringTarget(masterCard.id, settingData.FilterCostumes);
					}
					return false;
				}
				return IsCostumeFilteringTarget(masterCard.id, settingData.FilterCostumes);
			}
			return false;
		}

		public static bool IsUnitFilteringTarget(MasterCard masterCard, CardList.FilterUnit filterUnit)
		{
			if (filterUnit != CardList.FilterUnit.All)
			{
				UnitType unitType = CharacterUtility.FilterTypeToUnitType(filterUnit);
				if (unitType == CharacterUtility.GetCharacterUnitType(masterCard.characterId))
				{
					return true;
				}
				return unitType == masterCard.SupportUnitType;
			}
			return true;
		}

		public static bool IsAttributeFilteringTarget(MasterCard masterCard, CardList.FilterAttribute filterAttribute)
		{
			return (filterAttribute == CardList.FilterAttribute.All) | (filterAttribute == (CardList.FilterAttribute)ConvertAttributeByte(masterCard.attr));
		}

		public static bool IsAlreadyHaveFilteringTarget(MasterCard masterCard, CharaTicketItemFilterDialog.FilterAlreadyHave filterAlreadyHave)
		{
			UserCard card = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(masterCard.id);
			if (filterAlreadyHave != CharaTicketItemFilterDialog.FilterAlreadyHave.All)
			{
				return filterAlreadyHave == CharaTicketItemFilterDialog.FilterAlreadyHave.OnlyNotHave && card == null;
			}
			return true;
		}

		public static bool IsCostumeFilteringTarget(int cardId, CardList.FilterCostumeType[] targetCostumeTypes)
		{
			MasterCostume3D[] source = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardCostume3DList(cardId)
				select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(x.costume3dId)).ToArray();
			bool flag = source.Any((MasterCostume3D x) => (uint)(x.CostumePartType + -1) < 2u);
			bool flag2 = targetCostumeTypes.Contains(CardList.FilterCostumeType.CostumeAndAccessory);
			bool flag3 = source.Any((MasterCostume3D x) => x.CostumePartType == CostumePartType.hair);
			bool flag4 = targetCostumeTypes.Contains(CardList.FilterCostumeType.HairStyle);
			if (flag2 || !flag || (flag3 && flag4))
			{
				if (flag3 && !flag4 && (!flag || !flag2))
				{
					return false;
				}
				if (!targetCostumeTypes.Contains(CardList.FilterCostumeType.WithoutCostume))
				{
					if (!source.Any())
					{
						return false;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		public static bool IsCharacterFilteringTarget(MasterCard masterCard, int[] unCheckedCharacterIds)
		{
			if (unCheckedCharacterIds != null)
			{
				return !unCheckedCharacterIds.Contains(masterCard.characterId);
			}
			return true;
		}

		public static bool IsFilteringTarget(MasterGachaDetail cardDetail, CharaTicketItemFilterDialog.SettingData settingData)
		{
			if (IsFilteringTarget(cardDetail.cardId, settingData))
			{
				CardList.FilterType filterType = settingData.FilterType;
				bool flag;
				if ((uint)(filterType + -1) <= 3u)
				{
					switch (filterType + -1)
					{
					case CardList.FilterType.Normal:
						
						break; break;
					case CardList.FilterType.BloomLimited:
						
						break; break;
					case CardList.FilterType.ColorfulLimited:
						return IsBloomLimited(cardDetail);
					default:
						{
							return IsColorfulLimited(cardDetail);
						}
						
					}
				}
				return true;
			}
			return false;
		}

		private static bool IsColorfulLimited(MasterGachaDetail cardDetail)
		{
			
			return false;
		}

		private static bool IsBloomLimited(MasterGachaDetail cardDetail)
		{
			
			return false;
		}

		public static bool IsDefaultImage(string defaultImage)
		{
			return defaultImage != "special_training";
		}

		public static UserResource CreateCardThumbnailUserResource(int cardId)
		{
			UserResource userResource = new UserResource();
			userResource.resourceId = cardId;
			userResource.resourceType = global::Sekai.Constants.ResourceType.card.ToString();
			userResource.resourceLevel = 1;
			userResource.quantity = 1;
			return userResource;
		}

		public static global::UnityEngine.Texture2D GetOrDefaultCardSupplyLabelResource(global::Sekai.ApiData.MasterCardSupply cardSupply)
		{
			if (cardSupply != null)
			{
				if (cardSupply.CardSupplyType == CardSupplyType.normal)
				{
					return null;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture2D>("gacha/supply_label", cardSupply.assetbundleName);
			}
			global::CP.LogUtility.LogError("MasterCardSupplyが見つかりません.");
			return null;
		}
	}
}
