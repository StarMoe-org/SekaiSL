using CP;

namespace Sekai.Live
{
	public class FrictionNote : ConnectionNote
	{
		protected bool isTouched;

		public override NoteState State
		{
			get
			{
				return state;
			}
			protected set
			{
				NoteState noteState = State;
				if (value == NoteState.Done && noteState != NoteState.Done)
				{
					parentNote?.ForceTerminate();
					state = NoteState.Done;
					OnUnSpawnNote();
					return;
				}
				state = value;
				switch (value)
				{
				case NoteState.Done:
					OnUnSpawnNote();
					break;
				case NoteState.Playing:
					OnSpawnNote();
					break;
				}
			}
		}

		protected override void OnUnSpawnNote()
		{
			global::CP.SystemUtility.SafeCallback(onJudgment, this);
			global::CP.SystemUtility.SafeCallback(onUpdateCombo, this);
			global::CP.SystemUtility.SafeCallback(onUpdateScore, this);
			global::CP.SystemUtility.SafeCallback(onDamage, this);
			global::CP.SystemUtility.SafeCallback(onUnspawn, this);
		}

		public FrictionNote()
		{
		}

		public FrictionNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = NoteLineType.Linear)
			: base(info, id, laneStart, laneEnd, category, type, speedRatio, global::Sekai.LiveUtility.GetLaneOffset(category, bundleBuildData), lineType)
		{
			isTouched = false;
		}

		public override void SetParentNote(LongNote note)
		{
			parentNote = note;
			Type = ((parentNote.Type == NoteType.Critical || Type == NoteType.Critical) ? NoteType.Critical : NoteType.Default);
			Category = NoteCategory.FrictionLong;
		}

		public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
		{
			base.offsetTime = offsetTime;
			if (State == NoteState.Done)
			{
				return;
			}
			if (State == NoteState.Last)
			{
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = (result: NoteResult.Miss, description: NoteResultDescription.None);
				State = NoteState.Done;
				return;
			}
			float time = MusicScoreInfo.time;
			OffsetJudgeTime = currentFrameInfo.time - time;
			if (State == NoteState.Wait)
			{
				State = NoteState.Playing;
			}
			float num = offsetTime;
			float num2;
			if (num.Equals(0f))
			{
				num2 = 1f;
			}
			else
			{
				float time2 = MusicScoreInfo.time;
				if (!((currentFrameInfo.time + num - time2) / num < 0f))
				{
					num2 = (currentFrameInfo.time + num - time2) / num;
				}
				else
				{
					if (state != NoteState.Playing)
					{
						return;
					}
					num2 = (currentFrameInfo.time + num - time2) / num;
				}
			}
			if (State == NoteState.Wait)
			{
				State = NoteState.Playing;
			}
			Progress = num2;
			if (State == NoteState.Input || isTouched)
			{
				if (num2 < 1f)
				{
					return;
				}
				OffsetJudgeTime = 0f;
				Progress = 1f;
				(NoteResult, NoteResultDescription) tuple2 = default;
				JudgeInfo = (result: NoteResult.JustPerfect, description: NoteResultDescription.None);
				State = NoteState.Done;
			}
			if (OffsetJudgeTime > LiveConfig.noteTypeJudgeData.JudgeTimeAfter)
			{
				State = NoteState.Last;
			}
		}

		public override bool IsJudgment(ref LiveTouch touch, float lane)
		{
			if (State != NoteState.Done)
			{
				if (JudgeLaneStart > lane)
				{
					return false;
				}
				if (JudgeLaneEnd < lane)
				{
					return false;
				}
				return global::Sekai.LiveUtility.IsJudgmentTiming(global::Sekai.LiveUtility.GetINoteToJudgeFrameType(this), OffsetJudgeTime);
			}
			return false;
		}

		public override bool Judgment(ref LiveTouch touch, float lane)
		{
			if (State == NoteState.Last)
			{
				OffsetJudgeTime = 0f;
				Progress = 1f;
			}
			else if (Progress < 1f)
			{
				isTouched = true;
				return false;
			}
			(NoteResult, NoteResultDescription) tuple = default;
			JudgeInfo = (result: NoteResult.JustPerfect, description: NoteResultDescription.None);
			State = NoteState.Done;
			return true;
		}

		public override void ResetNote()
		{
			base.ResetNote();
			isTouched = false;
		}
	}
}
