using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Live;

namespace Sekai.Core.Live
{
	public class SkillLogic
	{
		private global::System.Collections.Generic.Queue<global::Sekai.SkillData> skillQueue;

		protected global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> activeSkillArray;

		private LiveViewBase[] liveViews;

		public global::System.Action<int> LifeRecovery;

		protected global::Sekai.ApiData.MasterEventSkillScoreUpLimit _masterEventSkillScoreUpLimit;

		protected int skillGroupCounter;

		private readonly global::System.Collections.Generic.Dictionary<int, float> _scoreLimitGroupRaws = new global::System.Collections.Generic.Dictionary<int, float>();

		private readonly global::System.Collections.Generic.Dictionary<int, float> _scoreLimitGroupWeights = new global::System.Collections.Generic.Dictionary<int, float>();

		public virtual void Setup(global::Sekai.LiveBootDataBase bootData, LiveViewBase[] liveViews, global::Sekai.Live.EventBase[] eventArray)
		{
			skillGroupCounter = 0;
			_masterEventSkillScoreUpLimit = null;
			this.liveViews = liveViews;
			global::Sekai.LiveEventData liveEventData = bootData.LiveEventData;
			skillQueue = ((liveEventData == null) ? new global::System.Collections.Generic.Queue<global::Sekai.SkillData>() : new global::System.Collections.Generic.Queue<global::Sekai.SkillData>(liveEventData.Skills));
			int count = skillQueue.Count;
			if (count != 0 && count < global::Sekai.Live.LiveConfig.MaxSkillCount)
			{
				global::System.Collections.Generic.List<global::Sekai.SkillData> list = skillQueue.ToList();
				int count2 = skillQueue.Count;
				int count3 = skillQueue.Count;
				list.InsertRange(count2 + -1, new global::Sekai.SkillData[global::Sekai.Live.LiveConfig.MaxSkillCount - count3]);
				skillQueue = new global::System.Collections.Generic.Queue<global::Sekai.SkillData>(list);
			}
			activeSkillArray = new global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill>();
			SetupEventSkillScoreUpLimit(bootData.PlayEventId);
		}

		protected void SetupEventSkillScoreUpLimit(int playEventId)
		{
			if (playEventId != 0)
			{
				_masterEventSkillScoreUpLimit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventSkillScoreUpLimit(playEventId);
			}
		}

		public virtual void Update(global::Sekai.Live.MusicScoreInfo currentFrameInfo)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list = activeSkillArray;
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num].lifeTime <= currentFrameInfo.time)
				{
					activeSkillArray.RemoveAt(num);
					num += -1;
				}
				list = activeSkillArray;
			}
		}

		public virtual void ExcuteEvent(global::Sekai.Live.EventBase eventInfo, LiveScore score)
		{
			if (eventInfo != null && eventInfo is global::Sekai.Live.SkillEvent)
			{
				ActivateSkillData(eventInfo as global::Sekai.Live.SkillEvent, score);
			}
		}

		protected virtual void ActivateSkillData(global::Sekai.Live.EventBase eventInfo, LiveScore score)
		{
			global::System.Collections.Generic.Queue<global::Sekai.SkillData> queue = skillQueue;
			if (queue.Count == 0)
			{
				return;
			}
			global::Sekai.SkillData skillData = queue.Dequeue();
			if (skillData == null)
			{
				return;
			}
			bool isEncore;
			if (skillQueue.Count == 0)
			{
				if (!skillData.SkillEffects.Any((BaseSkillEffect x) => x.Type == SkillType.ScoreUpOtherMemberReferenceRate))
				{
					isEncore = false;
				}
				else
				{
					BaseSkillEffect[] skillEffects = skillData.SkillEffects;
					int num = skillEffects.Length;
					if (num < 1)
					{
						isEncore = num > 0;
					}
					else
					{
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							skillEffects[(nint)num2].IsEncore = true;
							if (num3 + 1 >= num)
							{
								break;
							}
							num2 = (uint)(num3 + 1);
							num3++;
						}
						isEncore = num > 0;
					}
				}
			}
			else
			{
				isEncore = false;
			}
			liveViews.UpdateSkill(skillData, eventInfo.MusicScoreInfo.time, score, isEncore);
			BaseSkillEffect[] skillEffects2 = skillData.SkillEffects;
			int num4 = skillGroupCounter;
			int num5 = 0;
			long num6 = 0L;
			int num7 = 0;
			while (num5 < skillEffects2.Length)
			{
				BaseSkillEffect baseSkillEffect = skillEffects2[(nint)num6];
				ActivateSkill(baseSkillEffect, eventInfo.MusicScoreInfo.time, baseSkillEffect.ScoreGroupIndex + num4);
				int scoreGroupIndex = baseSkillEffect.ScoreGroupIndex;
				skillEffects2 = skillData.SkillEffects;
				if (skillEffects2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num8 = num5 + 1;
				long num9 = num6 + 1L;
				num7 = ((num7 <= scoreGroupIndex + 1) ? (scoreGroupIndex + 1) : num7);
				num6 = num9;
				num5 = num8;
			}
			skillGroupCounter += num7;
		}

		protected virtual void ActivateSkill(BaseSkillEffect skillEffect, float time, int skillGroupId)
		{
			skillEffect.Activate();
			if (skillEffect.IsInstant && skillEffect.Type == SkillType.LifeRecovery)
			{
				global::CP.SystemUtility.SafeCallback(LifeRecovery, (skillEffect as global::Sekai.Live.LifeSkillEffect).LifeRecovery);
				return;
			}
			ActiveSkill activeSkill = default;
			activeSkill = new ActiveSkill(skillEffect, time, skillGroupId);
			activeSkillArray.Add(activeSkill);
		}

		public virtual (global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description) UpdateResult((global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description) result)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list = activeSkillArray;
			int num = 0;
			(global::Sekai.Live.NoteResult, global::Sekai.Live.NoteResultDescription) result2 = result;
			while (num < list.Count)
			{
				result2 = list[num].skillEffect.CalculateJudgementResult(result2);
				list = activeSkillArray;
				num++;
			}
			return result2;
		}

		public virtual float ScoreFactor(global::Sekai.Live.INote note, LiveScore score)
		{
			float num3;
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list2;
			int num5;
			if (ContainsScoreUpSkill())
			{
				global::Sekai.ApiData.MasterEventSkillScoreUpLimit masterEventSkillScoreUpLimit = _masterEventSkillScoreUpLimit;
				if (masterEventSkillScoreUpLimit != null)
				{
					global::System.Collections.Generic.Dictionary<int, float> scoreLimitGroupRaws = _scoreLimitGroupRaws;
					int scoreUpRateLimit = masterEventSkillScoreUpLimit.scoreUpRateLimit;
					scoreLimitGroupRaws.Clear();
					_scoreLimitGroupWeights.Clear();
					global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list = activeSkillArray;
					for (int num = 0; num < list.Count; num++)
					{
						ActiveSkill activeSkill = list[num];
						ActiveSkill activeSkill2 = activeSkillArray[num];
						bool flag = _scoreLimitGroupRaws.TryGetValue(activeSkill2.skillGroupId, out var value);
						global::System.Collections.Generic.Dictionary<int, float> scoreLimitGroupRaws2 = _scoreLimitGroupRaws;
						float num2 = activeSkill.skillEffect.CalculateRawScoreFactor(note, score);
						scoreLimitGroupRaws2[activeSkill2.skillGroupId] = ((!flag) ? 0f : value) + num2;
						global::System.Collections.Generic.Dictionary<int, float> scoreLimitGroupWeights = _scoreLimitGroupWeights;
						float scoreFactorWeight = activeSkill.skillEffect.ScoreFactorWeight;
						scoreLimitGroupWeights[activeSkill2.skillGroupId] = scoreFactorWeight;
						list = activeSkillArray;
					}
					global::System.Collections.Generic.Dictionary<int, float>.Enumerator enumerator = _scoreLimitGroupRaws.GetEnumerator();
					num3 = 1f;
					try
					{
						while (enumerator.MoveNext())
						{
							global::System.Collections.Generic.KeyValuePair<int, float> current = enumerator.Current;
							float num4 = _scoreLimitGroupWeights[current.Key];
							num3 += ((!(current.Value < (float)scoreUpRateLimit * 0.01f)) ? ((float)scoreUpRateLimit * 0.01f) : current.Value) * num4;
						}
					}
					finally
					{
						enumerator.Dispose();
					}
					return num3;
				}
				list2 = activeSkillArray;
				num5 = 0;
				num3 = 1f;
			}
			else
			{
				list2 = activeSkillArray;
				num5 = 0;
				num3 = 1f;
			}
			while (num5 < list2.Count)
			{
				float num6 = list2[num5].skillEffect.CalculateScoreFactor(note, score);
				list2 = activeSkillArray;
				num5++;
				num3 += num6;
			}
			return num3;
		}

		public virtual float AddScore(global::Sekai.Live.INote note, LiveScore score)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list = activeSkillArray;
			int num = 0;
			float num2 = 0f;
			while (num < list.Count)
			{
				float num3 = list[num].skillEffect.CalculateAdditiveScore(note, score);
				list = activeSkillArray;
				num++;
				num2 += num3;
			}
			return num2;
		}

		protected int ConvertUserLiveIdToSkillSeed(string liveId)
		{
			return global::CP.TextUtility.StringToByteArray(liveId).Sum((byte b) => b);
		}

		private bool ContainsScoreUpSkill()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list = activeSkillArray;
			for (int num = 0; num < list.Count; num++)
			{
				SkillType type = list[num].skillEffect.Type;
				if ((uint)(type + -1) < 8u && ((253u >> (int)(type + -1)) & 1) != 0)
				{
					return true;
				}
				list = activeSkillArray;
			}
			return false;
		}
	}
}
