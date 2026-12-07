using System.Runtime.CompilerServices;
using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Core.Live;
using Sekai.Live;


using UnityEngine;

namespace Sekai
{
	public class SkillData
	{
		public int CardId { get; protected set; }

		public int Index { get; protected set; }

		public string UserId { get; }

		public string RandomSeedStr { get; protected set; }

		public SkillSpriteType Type { get; protected set; }

		public int Level { get; protected set; }

		public int? ReferenceTargetCardId { get; protected set; }

		public bool IsReferenceTargetIllustNormal { get; protected set; }

		public int? ReferenceTargetCardIdForEncore { get; protected set; }

		public bool IsReferenceTargetIllustNormalForEncore { get; protected set; }

		public global::Sekai.Core.Live.BaseSkillEffect[] SkillEffects { get; protected set; }

		public SkillData(IngameLotterySkill skill, LiveDeckData deck, bool isAuto)
		{
			CardId = skill.cardId;
			UserId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId.ToString();
			RandomSeedStr = global::UnityEngine.Time.time.ToString();
			UserCard userCard = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards.FirstOrDefault((UserCard x) =>
			{
				IngameLotterySkill ingameLotterySkill = skill;
				return x.cardId == ingameLotterySkill.cardId;
			});
			LiveDeckMember[] members = deck.Members;
			if (members.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					LiveDeckMember liveDeckMember = members[(nint)num];
					if (liveDeckMember.UseDoubleSkill)
					{
						liveDeckMember.MasterSkill = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(liveDeckMember.MasterCard.specialTrainingSkillId.Value);
					}
					if (num2 + 1 >= members.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			LiveDeckMember liveDeckMember2 = deck.Members.FirstOrDefault((LiveDeckMember member) =>
			{
				IngameLotterySkill ingameLotterySkill = skill;
				return member.CardId == ingameLotterySkill.cardId;
			});
			int characterId = liveDeckMember2.MasterCharacter.id;
			int characterRank = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.characters.FirstOrDefault((UserCharacter chara) => chara.characterId == characterId).characterRank;
			MasterSkill masterSkill = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(liveDeckMember2.MasterSkill.id);
			Type = masterSkill.SkillSpriteType;
			SkillEffects = Create(level: Level = userCard.skillLevel, skill: masterSkill, cardId: userCard.cardId, deck: deck, characterRank: characterRank, isOthers: false, isAuto: isAuto).ToArray();
		}
		

		

		private global::System.Collections.Generic.List<global::Sekai.Core.Live.BaseSkillEffect> Create(MasterSkill skill, int cardId, int level, LiveDeckData deck, int characterRank, bool isOthers, bool isAuto, bool isSubCard = false, int scoreGroupIndex = 0)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.Live.BaseSkillEffect> list = new global::System.Collections.Generic.List<global::Sekai.Core.Live.BaseSkillEffect>();
			int excludeSpecifiedTypeUnitCount = GetExcludeSpecifiedTypeUnitCount(cardId, deck.Members);
			global::System.Collections.Generic.List<global::Sekai.Live.ScoreSkillEffect> list2 = new global::System.Collections.Generic.List<global::Sekai.Live.ScoreSkillEffect>();
			MasterSkillEffect[] skillEffects = skill.skillEffects;
			global::Sekai.Live.CharacterRankScoreUpSkillEffect characterRankScoreUpSkillEffect;
			global::Sekai.Live.LifeConditionScoreSkillEffect lifeConditionScoreSkillEffect;
			global::Sekai.Live.KeepScoreSkillEffect keepScoreSkillEffect;
			if (skillEffects.Length >= 1)
			{
				long num = 0L;
				characterRankScoreUpSkillEffect = null;
				lifeConditionScoreSkillEffect = null;
				keepScoreSkillEffect = null;
				int num2 = 0;
				while (true)
				{
					MasterSkillEffect masterSkillEffect = skillEffects[(nint)num];
					global::Sekai.Core.Live.SkillEnhance enhance = new global::Sekai.Core.Live.SkillEnhance(masterSkillEffect.skillEnhance, cardId, deck);
					SkillEffectType skillEffectType = masterSkillEffect.SkillEffectType;
					if ((uint)skillEffectType <= 9u)
					{
						global::Sekai.Core.Live.BaseSkillEffect item;
						switch (skillEffectType)
						{
						case SkillEffectType.score_up_unit_count:
							if (IsMatchUnitCountSkillCondition(masterSkillEffect, excludeSpecifiedTypeUnitCount))
							{
								list2.Add(new global::Sekai.Live.ScoreSkillEffect(masterSkillEffect, level, enhance, (!isSubCard) ? 1f : 0.2f));
							}
							break;
						case SkillEffectType.other_member_score_up_reference_rate:
						{
							global::System.Collections.Generic.List<global::Sekai.LiveDeckMember> list3 = deck.Members.Where((LiveDeckMember x) => x.CardId != cardId).ToList();
							if (deck.Members.Length >= 2)
							{
								System.Random random = new System.Random(string.Format(arg1: UserId, format: "{0}{1}{2}", arg0: RandomSeedStr, arg2: cardId).GetHashCode());
								int index = random.Next(0, list3.Count);
								int index2 = random.Next(0, list3.Count);
								LiveDeckMember liveDeckMember = list3[index];
								LiveDeckMember liveDeckMember2 = list3[index2];
								list.Add(new global::Sekai.Live.OtherMemberScoreUpReferenceRateSkillEffect(masterSkillEffect, liveDeckMember, liveDeckMember2, deck, level, isAuto, (!isSubCard) ? 1f : 0.2f));
								if (!isSubCard)
								{
									int cardId2 = liveDeckMember.CardId;
									int? num3 = null;
									ReferenceTargetCardId = cardId2;
									IsReferenceTargetIllustNormal = liveDeckMember.IsIllustNormal;
									int cardId3 = liveDeckMember2.CardId;
									int? num4 = null;
									ReferenceTargetCardIdForEncore = cardId3;
									IsReferenceTargetIllustNormalForEncore = liveDeckMember2.IsIllustNormal;
								}
							}
							break;
						}
						case SkillEffectType.score_up_auto_play:
							if (!isAuto)
							{
								break;
							}
							goto default;
						case SkillEffectType.score_up_multi_live_others:
							if (isOthers)
							{
								goto default;
							}
							break;
						case SkillEffectType.score_up_character_rank:
							if (characterRankScoreUpSkillEffect == null)
							{
								characterRankScoreUpSkillEffect = new global::Sekai.Live.CharacterRankScoreUpSkillEffect(characterRank, (!isSubCard) ? 1f : 0.2f);
							}
							characterRankScoreUpSkillEffect.AddCondition(masterSkillEffect, level);
							break;
						case SkillEffectType.score_up_condition_life:
							if (lifeConditionScoreSkillEffect == null)
							{
								lifeConditionScoreSkillEffect = new global::Sekai.Live.LifeConditionScoreSkillEffect((!isSubCard) ? 1f : 0.2f);
							}
							lifeConditionScoreSkillEffect.AddCondition(masterSkillEffect, level);
							break;
						case SkillEffectType.score_up_keep:
							if (keepScoreSkillEffect == null)
							{
								keepScoreSkillEffect = new global::Sekai.Live.KeepScoreSkillEffect((!isSubCard) ? 1f : 0.2f);
							}
							keepScoreSkillEffect.AddCondition(masterSkillEffect, level);
							break;
						case SkillEffectType.life_recovery:
							if (isSubCard)
							{
								break;
							}
							item = new global::Sekai.Live.LifeSkillEffect(masterSkillEffect, level);
							goto IL_0620;
						case SkillEffectType.judgment_up:
							if (isSubCard)
							{
								break;
							}
							item = new global::Sekai.Live.JudgmentSkillEffect(masterSkillEffect, level);
							goto IL_0620;
						default:
							{
								list.Add(new global::Sekai.Live.ScoreSkillEffect(masterSkillEffect, level, enhance, (!isSubCard) ? 1f : 0.2f));
								break;
							}
							IL_0620:
							list.Add(item);
							break;
						}
					}
					if (num2 + 1 >= skillEffects.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				lifeConditionScoreSkillEffect = null;
				characterRankScoreUpSkillEffect = null;
				keepScoreSkillEffect = null;
			}
			if (lifeConditionScoreSkillEffect != null)
			{
				list.Add(lifeConditionScoreSkillEffect);
			}
			if (characterRankScoreUpSkillEffect != null)
			{
				list.Add(characterRankScoreUpSkillEffect);
			}
			if (keepScoreSkillEffect != null)
			{
				list.Add(keepScoreSkillEffect);
			}
			if (list2.Any())
			{
				list.Add(list2.OrderByDescending((global::Sekai.Live.ScoreSkillEffect effect) => effect.scoreFactor).FirstOrDefault());
			}
			foreach (global::Sekai.Core.Live.BaseSkillEffect item2 in list)
			{
				item2.ScoreGroupIndex = scoreGroupIndex;
			}
			return list;
		}

		private bool IsMatchUnitCountSkillCondition(MasterSkillEffect skillEffect, int unitCount)
		{
			ConditionType conditionType = skillEffect.ConditionType;
			if ((uint)conditionType <= 4u)
			{
				return conditionType switch
				{
					ConditionType.equals => skillEffect.activateUnitCount == unitCount, 
					ConditionType.under => skillEffect.activateUnitCount > unitCount, 
					ConditionType.equals_or_under => skillEffect.activateUnitCount >= unitCount, 
					ConditionType.over => skillEffect.activateUnitCount < unitCount, 
					_ => skillEffect.activateUnitCount <= unitCount, 
				};
			}
			global::CP.LogUtility.LogError($"想定外の条件タイプです > IsMatchUnitCountSkillCondition : {skillEffect.ConditionType}");
			return false;
		}

		private int GetExcludeSpecifiedTypeUnitCount(int cardId, LiveDeckMember[] members)
		{
			if (members != null)
			{
				global::System.Collections.Generic.IEnumerable<int> enumerable = members.Select((LiveDeckMember member) => member.CardId);
				if (enumerable != null)
				{
					bool flag = enumerable.Any((int id) => cardId == id);
					bool? flag2 = null;
					flag2 = !flag;
					if ((uint)((flag2.HasValue ? 1 : 0) | (int)(((flag2 == true) ? 1u : 0u) << 8)) <= 255u && flag2.HasValue)
					{
						LiveDeckMember liveDeckMember = members.FirstOrDefault((LiveDeckMember member) => member.CardId == cardId);
						UnitType unitType2;
						if (liveDeckMember != null)
						{
							UnitType unit = liveDeckMember.GetUnit();
							UnitType? unitType = null;
							unitType2 = new UnitType?(unit).GetValueOrDefault();
						}
						else
						{
							unitType2 = UnitType.none;
						}
						UnitType ownUnitType = unitType2;
						return (from member in members
							where member.CardId != cardId && member.GetUnit() != ownUnitType
							select member.GetUnit()).Distinct().Count();
					}
				}
			}
			global::CP.LogUtility.LogError($"指定のcardIdがデッキに存在しません。cardId:{cardId}");
			return 0;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass1_0
		{
			

			public MasterCard leaderCard;

			
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass1_1
		{
			public int i;

			public _003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals1;

			internal bool _003C_002Ector_003Eb__2(LiveDeckMember x)
			{
				
				int num = i;
				
			 return default; }
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass1_2
		{
			public MasterCard subCard;

			
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			internal bool _003C_002Ector_003Eb__1_0(LiveDeckMember x)
			{
				return x.IsLeader;
			}
		}
	}
}
