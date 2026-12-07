using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Live;

namespace Sekai.Core.Live
{
	public class ScoreLogic
	{
		private global::Sekai.LiveBootDataBase bootData;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteCategory, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, float>> noteScoreFactor;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResult, float> resultScoreFactor;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteCategory, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResult, int>>> resultDamage;

		private global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> comboScoreFactor;

		private float dropOutFactor;

		private float customMusicScoreFactor;

		private SkillLogic skillLogic;

		protected LiveViewBase[] liveViews;

		private global::Sekai.MasterPlayLevelScore scoreInfo;

		public float totalScoreF;

		protected LiveScore score;

		protected global::Sekai.Live.LiveBundleBuildData liveBundleBuildData;

		private float? continueTime;

		public LiveScore Score => score;

		public float BaseNoteScore { get; private set; }

		public bool IsAllPerfectCombo => score.totalComboCount == score.perfectCount;

		public bool IsPerfectCombo => score.totalComboCount == score.maxCombo;

		public ScoreLogic(global::Sekai.Live.LiveBundleBuildData data)
		{
			liveBundleBuildData = data;
		}

		public virtual void Setup(global::Sekai.LiveBootDataBase bootData, global::Sekai.Live.NoteBase[] noteBases, global::Sekai.Live.EventBase[] eventBases, SkillLogic skillLogic, LiveViewBase[] liveViews)
		{
			this.bootData = bootData;
			this.skillLogic = skillLogic;
			this.liveViews = liveViews;
			scoreInfo = bootData.MusicData.Score;
			SetupNoteScoreFactor();
			SetupResultScoreFactor();
			comboScoreFactor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterIngameComboScoreFactors();
			customMusicScoreFactor = ((!bootData.IsCustomMusicScore) ? 1f : global::Sekai.ClientConfig.MusicScoreMaker.ScoreCalculateFactor);
			global::Sekai.LiveDeckData deckData = bootData.DeckData;
			global::Sekai.LiveMusicData musicData = bootData.MusicData;
			int totalPowerIncludeBuff = deckData.TotalPowerIncludeBuff;
			int playLevel = musicData.PlayLevel;
			ref LiveScore reference = ref score;
			float baseTotalScore;
			if ((float)global::System.Math.Floor(((float)(playLevel + -5) * 0.005f + 1f) * (float)((totalPowerIncludeBuff & 0x3FFFFFFF) << 2)) == float.PositiveInfinity)
			{
				baseTotalScore = -2.1474836E+09f;
			}
			else
			{
				float num = (float)global::System.Math.Floor(((float)(playLevel + -5) * 0.005f + 1f) * (float)((totalPowerIncludeBuff & 0x3FFFFFFF) << 2));
				baseTotalScore = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			reference.baseTotalScore = baseTotalScore;
			float num2 = noteBases.SelectMany((global::Sekai.Live.NoteBase x) => x.NoteList.Where((global::Sekai.Live.NoteBase y) => y.HasJudgment)).Sum((global::Sekai.Live.NoteBase x) => GetNoteScoreFactor(x));
			BaseNoteScore = score.baseTotalScore / num2;
			int totalComboCount = noteBases.SelectMany((global::Sekai.Live.NoteBase x) => x.NoteList.Where((global::Sekai.Live.NoteBase y) => y.HasJudgment)).Count();
			global::Sekai.Live.LiveBundleBuildData liveBundleBuildData = this.liveBundleBuildData;
			score.totalComboCount = totalComboCount;
			continueTime = null;
			totalScoreF = 0f;
			int life = liveBundleBuildData.Life;
			score.life = life;
			score.rank = global::Sekai.ScoreRank.D;
			liveViews.SetupScore(score);
		}

		public virtual void ExcuteEvent(global::Sekai.Live.EventBase eventInfo)
		{
		}

		private void SetupNoteScoreFactor()
		{
			noteScoreFactor = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteCategory, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, float>>();
			resultDamage = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteCategory, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResult, int>>>();
			foreach (global::Sekai.MasterIngameNotes value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterIngameNoteMap().Values)
			{
				string ingameNoteType = value.ingameNoteType;
				uint num = _003CPrivateImplementationDetails_003E.ComputeStringHash(ingameNoteType);
				if (num < 2770068156u)
				{
					if (num <= 1968655464)
					{
						switch (num)
						{
						case 1968655464u:
							if (ingameNoteType == "flick_critical")
							{
								AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical);
								AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical);
								continue;
							}
							break;
						case 1016916917u:
							if (ingameNoteType == "friction_flick_critical")
							{
								AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical);
								AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical);
								continue;
							}
							break;
						case 633831352u:
							if (ingameNoteType == "flick")
							{
								AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Default);
								AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Default);
								continue;
							}
							break;
						}
					}
					else if (num <= 2508301774u)
					{
						switch (num)
						{
						case 2508301774u:
							if (ingameNoteType == "friction_long_critical")
							{
								AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Critical);
								AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Critical);
								continue;
							}
							break;
						case 2245903923u:
							if (ingameNoteType == "friction_flick")
							{
								AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Default);
								AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Default);
								continue;
							}
							break;
						}
					}
					else
					{
						switch (num)
						{
						case 2770068155u:
							if (ingameNoteType == "friction")
							{
								AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Default);
								AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Default);
								continue;
							}
							break;
						case 2555385754u:
							if (ingameNoteType == "long_mid_critical")
							{
								AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Critical);
								AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Critical);
								continue;
							}
							break;
						}
					}
				}
				else if (num <= 3097660053u)
				{
					switch (num)
					{
					case 3097660053u:
						if (ingameNoteType == "long_critical")
						{
							AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Critical);
							AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Critical);
							continue;
						}
						break;
					case 3078287690u:
						if (ingameNoteType == "friction_long")
						{
							AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Default);
							AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Default);
							continue;
						}
						break;
					case 2774767949u:
						if (ingameNoteType == "friction_critical")
						{
							AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Critical);
							AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Critical);
							continue;
						}
						break;
					}
				}
				else if (num <= 3361560358u)
				{
					switch (num)
					{
					case 3361560358u:
						if (ingameNoteType == "normal_critical")
						{
							AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Critical);
							AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Critical);
							continue;
						}
						break;
					case 3270303571u:
						if (ingameNoteType == "long")
						{
							AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Default);
							AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Default);
							continue;
						}
						break;
					}
				}
				else
				{
					switch (num)
					{
					case 4242893350u:
						if (ingameNoteType == "long_mid")
						{
							AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Default);
							AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Default);
							continue;
						}
						break;
					case 3954696364u:
						if (ingameNoteType == "long_combo_auto")
						{
							AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Combo, global::Sekai.Live.NoteType.Default);
							AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Combo, global::Sekai.Live.NoteType.Critical);
							AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Combo, global::Sekai.Live.NoteType.Default);
							AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Combo, global::Sekai.Live.NoteType.Critical);
							continue;
						}
						break;
					}
				}
				AddNoteScoreFactor(value, global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Default);
				AddNoteDamageFactor(value, global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Default);
			}
		}

		private void AddNoteScoreFactor(global::Sekai.MasterIngameNotes note, global::Sekai.Live.NoteCategory noteCategory, global::Sekai.Live.NoteType noteType)
		{
			if (!noteScoreFactor.ContainsKey(noteCategory))
			{
				noteScoreFactor.Add(noteCategory, new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, float>());
			}
			noteScoreFactor[noteCategory][noteType] = note.scoreCoefficient;
		}

		private void AddNoteDamageFactor(global::Sekai.MasterIngameNotes note, global::Sekai.Live.NoteCategory noteCategory, global::Sekai.Live.NoteType noteType)
		{
			if (!resultDamage.ContainsKey(noteCategory))
			{
				resultDamage.Add(noteCategory, new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResult, int>>());
			}
			if (!resultDamage[noteCategory].ContainsKey(noteType))
			{
				resultDamage[noteCategory].Add(noteType, new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResult, int>());
			}
			resultDamage[noteCategory][noteType][global::Sekai.Live.NoteResult.None] = 0;
			resultDamage[noteCategory][noteType][global::Sekai.Live.NoteResult.JustPerfect] = 0;
			resultDamage[noteCategory][noteType][global::Sekai.Live.NoteResult.Perfect] = 0;
			resultDamage[noteCategory][noteType][global::Sekai.Live.NoteResult.Great] = 0;
			resultDamage[noteCategory][noteType][global::Sekai.Live.NoteResult.Good] = 0;
			resultDamage[noteCategory][noteType][global::Sekai.Live.NoteResult.Pass] = 0;
			resultDamage[noteCategory][noteType][global::Sekai.Live.NoteResult.Bad] = note.damageBad;
			resultDamage[noteCategory][noteType][global::Sekai.Live.NoteResult.Miss] = note.damageMiss;
		}

		private float GetNoteScoreFactor(global::Sekai.Live.INote note)
		{
			if (noteScoreFactor.ContainsKey(note.Category))
			{
				if (!noteScoreFactor[note.Category].ContainsKey(note.Type))
				{
					return 1f;
				}
				return noteScoreFactor[note.Category][note.Type];
			}
			return 1f;
		}

		private void SetupResultScoreFactor()
		{
			resultScoreFactor = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResult, float>();
			foreach (global::Sekai.MasterIngameNoteJudges value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterIngameNoteJudgeMap().Values)
			{
				string ingameNoteJadgeType = value.ingameNoteJadgeType;
				uint num = _003CPrivateImplementationDetails_003E.ComputeStringHash(ingameNoteJadgeType);
				if (num < 1952046767)
				{
					switch (num)
					{
					case 1952046766u:
						if (ingameNoteJadgeType == "perfect")
						{
							resultScoreFactor.Add(global::Sekai.Live.NoteResult.JustPerfect, value.scoreCoefficient);
							resultScoreFactor.Add(global::Sekai.Live.NoteResult.Perfect, value.scoreCoefficient);
						}
						break;
					case 1754405337u:
						if (ingameNoteJadgeType == "miss")
						{
							resultScoreFactor.Add(global::Sekai.Live.NoteResult.Miss, value.scoreCoefficient);
						}
						break;
					case 1622628984u:
						if (ingameNoteJadgeType == "bad")
						{
							resultScoreFactor.Add(global::Sekai.Live.NoteResult.Bad, value.scoreCoefficient);
						}
						break;
					}
					continue;
				}
				if (num <= 3051301671u)
				{
					switch (num)
					{
					case 3051301671u:
						if (ingameNoteJadgeType == "dead")
						{
							dropOutFactor = value.scoreCoefficient;
						}
						break;
					case 2453644182u:
						if (ingameNoteJadgeType == "auto")
						{
							resultScoreFactor.Add(global::Sekai.Live.NoteResult.Auto, value.scoreCoefficient);
						}
						break;
					}
					continue;
				}
				switch (num)
				{
				case 4212348398u:
					if (ingameNoteJadgeType == "great")
					{
						resultScoreFactor.Add(global::Sekai.Live.NoteResult.Great, value.scoreCoefficient);
					}
					break;
				case 4200608216u:
					if (ingameNoteJadgeType == "good")
					{
						resultScoreFactor.Add(global::Sekai.Live.NoteResult.Good, value.scoreCoefficient);
					}
					break;
				}
			}
		}

		public virtual void CalculateScore(global::Sekai.Live.INote note, bool dropOut = false)
		{
			float num = CalculateAddScore(note, dropOut);
			float num2 = totalScoreF;
			totalScoreF = num + num2;
			ref LiveScore reference = ref score;
			int totalScore;
			if ((float)global::System.Math.Floor(num + num2) == float.PositiveInfinity)
			{
				totalScore = int.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Floor(num + num2);
				totalScore = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			reference.totalScore = totalScore;
			UpdateScoreRank();
			LiveViewBase[] array = liveViews;
			ref LiveScore reference2 = ref score;
			int addScore;
			if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
			{
				addScore = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Floor(num);
				addScore = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			array.UpdateScore(ref reference2, addScore);
		}

		protected virtual float CalculateAddScore(global::Sekai.Live.INote note, bool dropOut = false)
		{
			global::Sekai.Live.NoteResult result = note.Result;
			global::Sekai.Live.NoteCategory category = note.Category;
			global::Sekai.Live.NoteType type = note.Type;
			float num = skillLogic.ScoreFactor(note, score);
			float num2 = skillLogic.AddScore(note, score);
			if (!resultScoreFactor.ContainsKey(result))
			{
				return 0f;
			}
			float num3 = resultScoreFactor[result];
			if (num3 <= 0f)
			{
				return 0f;
			}
			float num4;
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> list;
			int num5;
			if (!noteScoreFactor.ContainsKey(category))
			{
				num4 = 1f;
				list = comboScoreFactor;
				num5 = 0;
			}
			else if (!noteScoreFactor[category].ContainsKey(type))
			{
				num4 = 1f;
				list = comboScoreFactor;
				num5 = 0;
			}
			else
			{
				num4 = noteScoreFactor[category][type];
				list = comboScoreFactor;
				num5 = 0;
			}
			float num6;
			while (true)
			{
				if (num5 < list.Count)
				{
					if (score.combo > list[num5].Key)
					{
						list = comboScoreFactor;
						num5++;
						continue;
					}
					num6 = comboScoreFactor[num5].Value;
					break;
				}
				num6 = 1f;
				break;
			}
			float num7 = (dropOut ? (num * (num3 * num4) * num6 * dropOutFactor) : (num * (num3 * num4) * num6));
			if (bootData.IsCustomMusicScore)
			{
				num7 *= customMusicScoreFactor;
			}
			float num8 = num2 + num7 * BaseNoteScore;
			float num9 = 1f;
			float num10 = num8;
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			return (num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10)))));
		}

		protected virtual void UpdateScoreRank()
		{
			global::Sekai.MasterPlayLevelScore masterPlayLevelScore = scoreInfo;
			int totalScore = score.totalScore;
			if (totalScore < masterPlayLevelScore.s)
			{
				global::Sekai.ScoreRank rank = ((totalScore >= masterPlayLevelScore.a) ? global::Sekai.ScoreRank.A : ((totalScore >= masterPlayLevelScore.b) ? global::Sekai.ScoreRank.B : ((totalScore >= masterPlayLevelScore.c) ? global::Sekai.ScoreRank.C : global::Sekai.ScoreRank.D)));
				score.rank = rank;
			}
			else
			{
				score.rank = global::Sekai.ScoreRank.S;
			}
		}

		public virtual void UpdateNoteResult(global::Sekai.Live.NoteBase note)
		{
			global::Sekai.Live.NoteResult result = note.Result;
			if ((uint)(result + -1) <= 7u)
			{
				switch (result + -1)
				{
				case global::Sekai.Live.NoteResult.Perfect:
				{
					int justPerfectCount = score.justPerfectCount;
					score.justPerfectCount = justPerfectCount + 1;
					goto case global::Sekai.Live.NoteResult.Great;
				}
				case global::Sekai.Live.NoteResult.Great:
				{
					int perfectCount = score.perfectCount;
					score.perfectCount = perfectCount + 1;
					break;
				}
				case global::Sekai.Live.NoteResult.Good:
				{
					int greatCount = score.greatCount;
					score.greatCount = greatCount + 1;
					break;
				}
				case global::Sekai.Live.NoteResult.Auto:
				{
					int goodCount = score.goodCount;
					score.goodCount = goodCount + 1;
					break;
				}
				case global::Sekai.Live.NoteResult.Bad:
				{
					int autoCount = score.autoCount;
					score.autoCount = autoCount + 1;
					break;
				}
				case global::Sekai.Live.NoteResult.Pass:
				{
					int badCount = score.badCount;
					score.badCount = badCount + 1;
					break;
				}
				default:
				{
					int missCount = score.missCount;
					score.missCount = missCount + 1;
					break;
				}
				case global::Sekai.Live.NoteResult.Miss:
					break;
				}
			}
			if (note.Result >= global::Sekai.Live.NoteResult.Bad)
			{
				if (note.Result > global::Sekai.Live.NoteResult.Great)
				{
					liveViews.JudgmentNote(note);
					return;
				}
				switch (note.Description)
				{
				default:
					liveViews.JudgmentNote(note);
					return;
				case global::Sekai.Live.NoteResultDescription.Fast:
				{
					int fastCount = score.fastCount;
					score.fastCount = fastCount + 1;
					break;
				}
				case global::Sekai.Live.NoteResultDescription.Late:
				{
					int lateCount = score.lateCount;
					score.lateCount = lateCount + 1;
					break;
				}
				case global::Sekai.Live.NoteResultDescription.FlickMiss:
				{
					int flickCount = score.flickCount;
					score.flickCount = flickCount + 1;
					break;
				}
				}
			}
			liveViews.JudgmentNote(note);
		}

		public virtual void UpdateCombo(global::Sekai.Live.NoteBase note)
		{
			if (note.Result != global::Sekai.Live.NoteResult.None)
			{
				int num = ((note.Result >= global::Sekai.Live.NoteResult.Great) ? (score.combo + 1) : 0);
				score.combo = num;
				int maxCombo = global::System.Math.Max(score.maxCombo, num);
				LiveViewBase[] array = liveViews;
				score.maxCombo = maxCombo;
				array.UpdateCombo(score);
			}
		}

		public virtual void Continue(float time)
		{
			float? num = null;
			num = time;
			global::Sekai.Live.LiveBundleBuildData liveBundleBuildData = this.liveBundleBuildData;
			continueTime = num;
			int life = liveBundleBuildData.Life;
			LiveViewBase[] array = liveViews;
			score.life = life;
			array.UpdateLife(life);
		}

		public virtual void LifeRecovery(int recoveryValue)
		{
			if (!bootData.IsAuto)
			{
				int num = score.life;
				if (num >= 1)
				{
					int maxLife = liveBundleBuildData.MaxLife;
					score.life = ((num + recoveryValue >= maxLife) ? maxLife : (num + recoveryValue));
					num = ((num + recoveryValue >= maxLife) ? maxLife : (num + recoveryValue));
				}
				liveViews.UpdateLife(num);
			}
		}

		public virtual void Damage(global::Sekai.Live.INote noteInfo)
		{
			int num = (resultDamage.ContainsKey(noteInfo.Category) ? (resultDamage[noteInfo.Category].ContainsKey(noteInfo.Type) ? (resultDamage[noteInfo.Category][noteInfo.Type].ContainsKey(noteInfo.Result) ? resultDamage[noteInfo.Category][noteInfo.Type][noteInfo.Result] : 0) : 0) : 0);
			if (((float?)continueTime).HasValue)
			{
				global::Sekai.Live.MusicScoreInfo musicScoreInfo = noteInfo.MusicScoreInfo;
				float offsetJudgeTime = noteInfo.OffsetJudgeTime;
				float value = continueTime.Value;
				float continueNoDamageTime = global::Sekai.Live.LiveConfig.ContinueNoDamageTime;
				if (musicScoreInfo.time + offsetJudgeTime < value + continueNoDamageTime)
				{
					num = 0;
				}
			}
			global::Sekai.LiveBootDataBase liveBootDataBase = bootData;
			if (liveBootDataBase != null)
			{
				global::Sekai.LiveMusicData musicData = liveBootDataBase.MusicData;
				if (musicData != null)
				{
					global::Sekai.Live.MusicScore musicScore = musicData.MusicScore;
					if (musicScore != null)
					{
						float? filterBeforeTimeSec = musicScore.FilterBeforeTimeSec;
						if (filterBeforeTimeSec.HasValue)
						{
							global::Sekai.Live.MusicScoreInfo musicScoreInfo2 = noteInfo.MusicScoreInfo;
							float offsetJudgeTime2 = noteInfo.OffsetJudgeTime;
							float value2 = filterBeforeTimeSec.Value;
							if (num < 1 || musicScoreInfo2.time + offsetJudgeTime2 < value2)
							{
								return;
							}
							goto IL_0392;
						}
					}
				}
			}
			if (!(num >= 1))
			{
				return;
			}
			IL_0392:
			int num2 = score.life - num;
			num2 &= ~((int)((uint)num2 >> 31 << 31) >> 31);
			LiveViewBase[] array = liveViews;
			score.life = num2;
			array.UpdateLife(num2);
		}
	}
}
