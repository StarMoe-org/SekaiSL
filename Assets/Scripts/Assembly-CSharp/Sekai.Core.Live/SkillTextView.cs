using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using Sekai.Live;
using TMPro;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class SkillTextView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private SkillTextViewThumbnail thumbnail;

		[global::UnityEngine.SerializeField]
		private SkillTextViewSkillTypeSprite sprite;

		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshPro skillEffectText;

		[global::UnityEngine.SerializeField]
		private SkillTextViewAnimation animation;

		[global::UnityEngine.SerializeField]
		private SkillSpriteReferences resource;

		[global::UnityEngine.SerializeField]
		private SkillTextViewThumbnail referenceTargetThumbnail;

		[global::UnityEngine.SerializeField]
		private SkillTextViewThumbnail referenceTargetThumbnailEncore;

		private global::Sekai.SkillData skillData;

		private global::Sekai.ApiData.MasterEventSkillScoreUpLimit _masterEventSkillScoreUpLimit;

		private readonly global::System.Collections.Generic.Dictionary<int, float> _scoreLimitGroupRaws = new global::System.Collections.Generic.Dictionary<int, float>();

		private readonly global::System.Collections.Generic.Dictionary<int, float> _scoreLimitGroupWeights = new global::System.Collections.Generic.Dictionary<int, float>();

		public int CardId { get; private set; }

		public int Index { get; private set; }

		public bool IsNormalIllust { get; private set; }

		public int ActorNum { get; private set; }

		public int? ReferenceSkillTargetCardId { get; private set; }

		public bool? IsReferenceSkillTargetIllustNormal { get; private set; }

		public int? ReferenceSkillTargetCardIdForEncore { get; private set; }

		public bool? IsReferenceSkillTargetIllustNormalForEncore { get; private set; }

		public string UserId { get; private set; }

		public void Setup(int cardId, int index, bool isNormalIllust, int actorNum, string userId, global::Sekai.SkillData skillData, int eventId)
		{
			CardId = cardId;
			Index = index;
			ActorNum = actorNum;
			IsNormalIllust = isNormalIllust;
			UserId = userId;
			this.skillData = skillData;
			if (eventId != 0)
			{
				_masterEventSkillScoreUpLimit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventSkillScoreUpLimit(eventId);
			}
			SkillSpriteReferences.SkillSprite skillSprite = resource.GetSkillSprite(skillData.Type);
			SkillSpriteReferences.LevelSprite levelSprite = resource.GetLevelSprite(skillData.Level);
			sprite.Initialize(skillSprite.BaseSprite, skillSprite.IconSprite, skillSprite.TextSprite, levelSprite.TextSprite, levelSprite.ShadowSprite);
			global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
			ReferenceSkillTargetCardId = skillData.ReferenceTargetCardId;
			bool isReferenceTargetIllustNormal = skillData.IsReferenceTargetIllustNormal;
			bool? flag = null;
			IsReferenceSkillTargetIllustNormal = isReferenceTargetIllustNormal;
			ReferenceSkillTargetCardIdForEncore = skillData.ReferenceTargetCardIdForEncore;
			bool isReferenceTargetIllustNormalForEncore = skillData.IsReferenceTargetIllustNormalForEncore;
			bool? flag2 = null;
			IsReferenceSkillTargetIllustNormalForEncore = isReferenceTargetIllustNormalForEncore;
			int id = ((!masterCard.HasSpecialTrainingSkill || isNormalIllust) ? masterCard.skillId : masterCard.specialTrainingSkillId.Value);
			bool isReferenceSkill = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(id).skillEffects.Any((global::Sekai.MasterSkillEffect x) => x.SkillEffectType == global::Sekai.SkillEffectType.other_member_score_up_reference_rate) && ((int?)ReferenceSkillTargetCardId).HasValue;
			animation.Initialize(isReferenceSkill);
			HideAvatars();
		}

		/// <summary>
		/// SekaiSL: the player only picks skills, the cards behind them are SL's own, so the notice shows no avatars: the
		/// card thumbnails stay hidden (their parents, as the animation switches the parts inside on and off) and the icon
		/// and text move left by the avatar's width, into the middle of the panel.
		/// </summary>
		private void HideAvatars()
		{
			if (avatarsHidden) return;
			avatarsHidden = true;
			thumbnail.gameObject.SetActive(false);
			referenceTargetThumbnail.gameObject.SetActive(false);
			referenceTargetThumbnailEncore.gameObject.SetActive(false);
			// Parents the animation does not move (iconRoot and refelenceRoot it sets itself, so their children move).
			foreach (string path in new[] { "root/text", "root/LevelAndDetail", "root/iconRoot/skillTypeIcon", "root/refelenceRoot/refelenceIcon" })
			{
				global::UnityEngine.Transform t = transform.Find(path);
				if (t != null) t.localPosition += new global::UnityEngine.Vector3(-0.53f, 0f, 0f);
			}
		}

		private bool avatarsHidden;

		public void SetThumbnail(global::UnityEngine.Sprite sprite, global::Sekai.CardRarityType rarityTpe, float sizeRatio)
		{
			thumbnail.Initialize(sprite, rarityTpe, sizeRatio);
		}

		public void SetReferenceThumbnail(global::UnityEngine.Sprite sprite, global::UnityEngine.Sprite encoreSprite, global::Sekai.CardRarityType rarityTpe, float sizeRatio)
		{
			referenceTargetThumbnail.Initialize(sprite, rarityTpe, sizeRatio);
			referenceTargetThumbnailEncore.Initialize(encoreSprite, rarityTpe, sizeRatio);
		}

		public void SetThumbnailFrameColor(global::UnityEngine.Color color)
		{
			thumbnail.SetFrameColor(color);
			referenceTargetThumbnail.SetFrameColor(color);
			referenceTargetThumbnailEncore.SetFrameColor(color);
		}

		public void SetSkillEffectText(global::Sekai.SkillSpriteType type, float value)
		{
			global::TMPro.TextMeshPro textMeshPro;
			float arg;
			string sourceText;
			switch (type)
			{
			case global::Sekai.SkillSpriteType.judgment_up:
			{
				textMeshPro = skillEffectText;
				double num7 = global::System.Math.Round(value, 1, global::System.MidpointRounding.ToEven);
				arg = (float)num7;
				sourceText = "{0}s";
				break;
			}
			default:
				skillEffectText.SetText("", syncTextInputBox: false);
				return;
			case global::Sekai.SkillSpriteType.score_up:
			{
				double num10;
				if (!(value >= 0f))
				{
					if ((((double)value != global::System.Math.Truncate(value)) ? ((double)value - global::System.Math.Truncate(value)) : (((double)value == 0.0) ? ((double)value) : ((!((double)value < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num8 = -1.0;
						double num9 = global::System.Math.Truncate(value);
						num10 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(value) + num8) : global::System.Math.Truncate(value));
					}
					else
					{
						num10 = global::System.Math.Ceiling((double)value + -0.5);
					}
				}
				else if ((((double)value != global::System.Math.Truncate(value)) ? ((double)value - global::System.Math.Truncate(value)) : (((double)value == 0.0) ? ((double)value) : ((!((double)value < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num8 = 1.0;
					double num11 = global::System.Math.Truncate(value);
					num10 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(value) + num8) : global::System.Math.Truncate(value));
				}
				else
				{
					num10 = global::System.Math.Floor((double)value + 0.5);
				}
				int num12;
				if (num10 == double.PositiveInfinity)
				{
					num12 = int.MinValue;
				}
				else
				{
					double num13 = num10;
					num12 = ((num13 == num13) ? ((!(num13 < 2147483648.0)) ? int.MaxValue : ((num13 > -2147483648.0) ? ((int)num13) : int.MinValue)) : 0);
				}
				int num16;
				if (global::System.Math.Abs((float)num12 - value) < 0.01f)
				{
					int num14;
					if (num10 == double.PositiveInfinity)
					{
						num14 = int.MinValue;
					}
					else
					{
						double num15 = num10;
						num14 = ((num15 == num15) ? ((!(num15 < 2147483648.0)) ? int.MaxValue : ((num15 > -2147483648.0) ? ((int)num15) : int.MinValue)) : 0);
					}
					num16 = num14;
				}
				else
				{
					int num17;
					if ((float)global::System.Math.Floor(value) == float.PositiveInfinity)
					{
						num17 = int.MinValue;
					}
					else
					{
						float num18 = (float)global::System.Math.Floor(value);
						num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
					}
					num16 = num17;
				}
				textMeshPro = skillEffectText;
				arg = num16;
				sourceText = "{0}%";
				break;
			}
			case global::Sekai.SkillSpriteType.life_recovery:
			{
				textMeshPro = skillEffectText;
				double num3;
				if (!(value >= 0f))
				{
					if ((((double)value != global::System.Math.Truncate(value)) ? ((double)value - global::System.Math.Truncate(value)) : (((double)value == 0.0) ? ((double)value) : ((!((double)value < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num = -1.0;
						double num2 = global::System.Math.Truncate(value);
						num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(value) + num) : global::System.Math.Truncate(value));
					}
					else
					{
						num3 = global::System.Math.Ceiling((double)value + -0.5);
					}
				}
				else if ((((double)value != global::System.Math.Truncate(value)) ? ((double)value - global::System.Math.Truncate(value)) : (((double)value == 0.0) ? ((double)value) : ((!((double)value < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num = 1.0;
					double num4 = global::System.Math.Truncate(value);
					num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(value) + num) : global::System.Math.Truncate(value));
				}
				else
				{
					num3 = global::System.Math.Floor((double)value + 0.5);
				}
				float num5;
				if (num3 == double.PositiveInfinity)
				{
					num5 = -2.1474836E+09f;
				}
				else
				{
					double num6 = num3;
					num5 = ((num6 == num6) ? ((!(num6 < 2147483648.0)) ? int.MaxValue : ((num6 > -2147483648.0) ? ((int)num6) : int.MinValue)) : 0);
				}
				arg = num5;
				sourceText = "{0}";
				break;
			}
			}
			textMeshPro.SetText(sourceText, arg);
		}

		// SekaiSL: restored from the RE source (cpp2il SkillTextView.Execute, 7.1.0); the decompiled body here had lost the
		// encore flags and both sums, so the notice always read 0 (スコアUP 0%).
		public void Execute(LiveScore score, bool isEncore = false)
		{
			global::Sekai.SkillData skillData = this.skillData;
			foreach (BaseSkillEffect effect in skillData.SkillEffects)
			{
				effect.IsEncore = isEncore;
			}
			float value;
			global::Sekai.ApiData.MasterEventSkillScoreUpLimit masterEventSkillScoreUpLimit = _masterEventSkillScoreUpLimit;
			if (masterEventSkillScoreUpLimit != null && skillData.Type == global::Sekai.SkillSpriteType.score_up)
			{
				// An event's score-up cap: the raw factors add up per score group, each group is clamped to the cap, then weighted.
				int scoreUpRateLimit = masterEventSkillScoreUpLimit.scoreUpRateLimit;
				_scoreLimitGroupRaws.Clear();
				_scoreLimitGroupWeights.Clear();
				foreach (BaseSkillEffect effect in this.skillData.SkillEffects)
				{
					int scoreGroupIndex = effect.ScoreGroupIndex;
					bool found = _scoreLimitGroupRaws.TryGetValue(scoreGroupIndex, out float raw);
					_scoreLimitGroupRaws[scoreGroupIndex] = (found ? raw : 0f) + effect.GetRawScoreFactor(score);
					_scoreLimitGroupWeights[scoreGroupIndex] = effect.ScoreFactorWeight;
				}
				value = 0f;
				foreach (global::System.Collections.Generic.KeyValuePair<int, float> group in _scoreLimitGroupRaws)
				{
					float limited = group.Value > (float)scoreUpRateLimit ? (float)scoreUpRateLimit : group.Value;
					value += (group.Value < 0f ? 0f : limited) * _scoreLimitGroupWeights[group.Key];
				}
			}
			else
			{
				value = 0f;
				foreach (BaseSkillEffect effect in skillData.SkillEffects)
				{
					value += GetValueFromEffect(effect, score);
				}
			}
			SetSkillEffectText(this.skillData.Type, value);
			animation.Execute(isEncore);
		}

		private float GetValueFromEffect(BaseSkillEffect effect, LiveScore score)
		{
			SkillType type = effect.Type;
			if ((uint)type <= 8u)
			{
				switch (type)
				{
				case SkillType.JudgmentEasy:
					if (skillData.Type != global::Sekai.SkillSpriteType.judgment_up)
					{
						return 0f;
					}
					return effect.LifeTime;
				case SkillType.ScoreUp:
				case SkillType.ScoreUpConditionLife:
				case SkillType.ScoreUpKeep:
				case SkillType.ScoreUpCharacterRank:
				case SkillType.ScoreUpMultiLiveOthers:
				case SkillType.ScoreUpAutoPlay:
				case SkillType.ScoreUpOtherMemberReferenceRate:
					if (skillData.Type != global::Sekai.SkillSpriteType.score_up)
					{
						return 0f;
					}
					return effect.GetScoreFactor(score);
				default:
					if (skillData.Type != global::Sekai.SkillSpriteType.life_recovery)
					{
						return 0f;
					}
					if (!(effect is global::Sekai.Live.LifeSkillEffect))
					{
						throw new global::System.InvalidCastException();
					}
					return (effect as global::Sekai.Live.LifeSkillEffect).LifeRecovery;
				}
			}
			global::CP.LogUtility.LogError($"SkillTypeが不正です > {effect.Type}");
			return 0f;
		}

		public void Clear()
		{
			animation.Clear();
		}
	}
}
