using CP;

namespace Sekai.Live
{
	public class LongHoldCombo : NoteBase
	{
		private readonly float laneOffset;

		public LongHoldCombo()
		{
		}

		public LongHoldCombo(MusicScoreInfo info, NoteType type, float speedRatio, float laneOffset)
			: base(info, 0, 0, 0, NoteCategory.Combo, speedRatio, laneOffset, type)
		{
			this.laneOffset = laneOffset;
		}

		public LongHoldCombo(MusicScoreInfo info, NoteType type, int id, float speedRatio, float laneOffset)
			: base(info, id, 0, 0, NoteCategory.Combo, speedRatio, laneOffset, type)
		{
			this.laneOffset = laneOffset;
		}

		public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
		{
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
				if (!(MusicScoreInfo.time <= currentFrameInfo.time))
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
				if (parentNote.LaneStartF - laneOffset > lane)
				{
					return false;
				}
				if (parentNote.LaneEndF + laneOffset < lane)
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
				NoteResult item = ((((INote)(NoteBase)parentNote.ChildNote).Result > NoteResult.Pass) ? NoteResult.JustPerfect : ((((INote)(NoteBase)parentNote.ChildNote).State != NoteState.Input) ? ((!parentNote.WasHoldingWhenTerminated) ? NoteResult.Miss : NoteResult.JustPerfect) : NoteResult.JustPerfect));
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = (result: item, description: NoteResultDescription.None);
				State = NoteState.Done;
			}
		}

		protected override void OnSpawnNote()
		{
		}

		protected override void OnUnSpawnNote()
		{
			global::CP.SystemUtility.SafeCallback(onUpdateScore, this);
			global::CP.SystemUtility.SafeCallback(onUpdateCombo, this);
			global::CP.SystemUtility.SafeCallback(onDamage, this);
			global::CP.SystemUtility.SafeCallback(onJudgment, this);
		}

		public override bool AutoJudgment(MusicScoreInfo currentFrameInfo)
		{
			if (State != NoteState.Done)
			{
				if (MusicScoreInfo.time > currentFrameInfo.time)
				{
					return false;
				}
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = global::Sekai.SLPlayer.SLLaunch.Perfect ? (result: NoteResult.JustPerfect, description: NoteResultDescription.None) : (result: NoteResult.Auto, description: NoteResultDescription.None); // SekaiSL: 完美演奏, as its input path
				State = NoteState.Done;
				return true;
			}
			return false;
		}
	}
}
