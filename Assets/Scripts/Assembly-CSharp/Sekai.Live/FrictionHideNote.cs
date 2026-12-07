namespace Sekai.Live
{
	public class FrictionHideNote : FrictionNote
	{
		public override bool HasJudgment => false;

		public FrictionHideNote()
		{
		}

		public FrictionHideNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = NoteLineType.Linear)
			: base(info, id, laneStart, laneEnd, category, bundleBuildData, type, speedRatio, lineType)
		{
		}

		public override void SetParentNote(LongNote note)
		{
			parentNote = note;
			Type = ((parentNote.Type == NoteType.Critical || Type == NoteType.Critical) ? NoteType.Critical : NoteType.Default);
			Category = NoteCategory.FrictionHideLong;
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
				JudgeInfo = (result: NoteResult.Pass, description: NoteResultDescription.None);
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
				JudgeInfo = (result: NoteResult.Pass, description: NoteResultDescription.None);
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
				return global::Sekai.LiveUtility.IsJudgmentTiming(global::Sekai.LiveUtility.GetINoteToJudgeFrameType(this), MusicScoreInfo.time - touch.musicTime);
			}
			return false;
		}

		public override bool Judgment(ref LiveTouch touch, float lane)
		{
			NoteState noteState = State;
			if (noteState == NoteState.Last)
			{
				OffsetJudgeTime = 0f;
				Progress = 1f;
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = (result: NoteResult.Pass, description: NoteResultDescription.None);
				State = NoteState.Done;
			}
			else
			{
				isTouched = true;
			}
			return noteState == NoteState.Last;
		}

		protected override void OnSpawnNote()
		{
		}

		protected override void OnUnSpawnNote()
		{
		}
	}
}
