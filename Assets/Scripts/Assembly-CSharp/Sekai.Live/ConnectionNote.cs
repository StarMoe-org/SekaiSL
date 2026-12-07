namespace Sekai.Live
{
	public class ConnectionNote : NoteBase
	{
		public ConnectionNote()
		{
		}

		public ConnectionNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, float speedRatio, float laneOffset, NoteLineType lineType = NoteLineType.Linear)
			: base(info, id, laneStart, laneEnd, category, speedRatio, laneOffset, type)
		{
			LineType = lineType;
		}

		public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
		{
			base.offsetTime = offsetTime;
			if (State == NoteState.Done)
			{
				return;
			}
			NoteResult item;
			if (State == NoteState.Last)
			{
				item = NoteResult.Miss;
			}
			else
			{
				if (State == NoteState.Wait)
				{
					State = NoteState.Playing;
				}
				float num = offsetTime;
				float time;
				float progress;
				if (num.Equals(0f))
				{
					time = MusicScoreInfo.time;
					progress = 1f;
				}
				else
				{
					time = MusicScoreInfo.time;
					progress = (currentFrameInfo.time + num - time) / num;
				}
				Progress = progress;
				if (!(time <= currentFrameInfo.time))
				{
					return;
				}
				if (((INote)(NoteBase)parentNote.ChildNote).Result <= NoteResult.Pass)
				{
					if (((INote)(NoteBase)parentNote.ChildNote).State != NoteState.Input)
					{
						State = NoteState.Last;
						return;
					}
					item = NoteResult.JustPerfect;
				}
				else
				{
					item = NoteResult.JustPerfect;
				}
			}
			(NoteResult, NoteResultDescription) tuple = default;
			JudgeInfo = (result: item, description: NoteResultDescription.None);
			State = NoteState.Done;
		}

		public override bool IsJudgment(ref LiveTouch touch, float lane)
		{
			if (State == NoteState.Last)
			{
				if (JudgeLaneStart > lane)
				{
					return false;
				}
				if (JudgeLaneEnd < lane)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public override bool Judgment(ref LiveTouch touch, float lane)
		{
			if (State == NoteState.Last)
			{
				OffsetJudgeTime = 0f;
				Progress = 1f;
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = (result: NoteResult.JustPerfect, description: NoteResultDescription.None);
				State = NoteState.Done;
			}
			return true;
		}

		public override void Terminate()
		{
			if (State != NoteState.Done)
			{
				if (((INote)(NoteBase)parentNote.ChildNote).Result <= NoteResult.Pass)
				{
					NoteState noteState = ((INote)(NoteBase)parentNote.ChildNote).State;
				}
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = (result: NoteResult.JustPerfect, description: NoteResultDescription.None);
				State = NoteState.Done;
			}
		}

		public override bool AutoJudgment(MusicScoreInfo currentFrameInfo)
		{
			if (State != NoteState.Done)
			{
				if (MusicScoreInfo.time > currentFrameInfo.time)
				{
					return false;
				}
				OffsetJudgeTime = 0f;
				Progress = 1f;
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = global::Sekai.SLPlayer.SLLaunch.Perfect ? (result: NoteResult.JustPerfect, description: NoteResultDescription.None) : (result: NoteResult.Auto, description: NoteResultDescription.None); // SekaiSL: 完美演奏, as its input path
				State = NoteState.Done;
				return true;
			}
			return false;
		}
	}
}
