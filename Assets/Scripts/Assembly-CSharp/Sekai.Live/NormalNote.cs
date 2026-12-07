using System;
using UnityEngine.InputSystem;

namespace Sekai.Live
{
	public class NormalNote : NoteBase
	{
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

		public NormalNote()
		{
			Type = NoteType.Default;
			Category = NoteCategory.Normal;
		}

		public NormalNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, float speedRatio, NoteType type, float laneOffset)
			: base(info, id, laneStart, laneEnd, category, speedRatio, laneOffset, type)
		{
		}

		public override void SetParentNote(LongNote note)
		{
			base.SetParentNote(note);
			Type = ((parentNote.Type == NoteType.Critical || Type == NoteType.Critical) ? NoteType.Critical : NoteType.Default);
			Category = NoteCategory.Long;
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
				if (!global::Sekai.LiveUtility.IsJudgmentTiming(global::Sekai.LiveUtility.GetINoteToJudgeFrameType(this), MusicScoreInfo.time - touch.musicTime))
				{
					return false;
				}
				if (Category != NoteCategory.Normal || touch.phase != global::UnityEngine.InputSystem.TouchPhase.Began)
				{
					if (Category != NoteCategory.Long)
					{
						return false;
					}
					if (touch.phase.IsEndedOrCanceled())
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		public override bool Judgment(ref LiveTouch touch, float lane)
		{
			if (State != NoteState.Done)
			{
				if (Category != NoteCategory.Normal || touch.phase != global::UnityEngine.InputSystem.TouchPhase.Began)
				{
					if (Category != NoteCategory.Long)
					{
						return false;
					}
					if (!touch.phase.IsEndedOrCanceled())
					{
						return false;
					}
				}
				global::System.Func<(global::Sekai.Live.NoteResult, global::Sekai.Live.NoteResultDescription), (global::Sekai.Live.NoteResult, global::Sekai.Live.NoteResultDescription)> func = onUpdateResult;
				LongNote longNote = parentNote;
				float musicTime = touch.musicTime;
				JudgeInfo = func((longNote == null) ? LiveConfig.CalculateDefaultNoteResult(this, musicTime) : LiveConfig.CalculateLongEndNoteResult(this, musicTime));
				State = NoteState.Done;
				return true;
			}
			return false;
		}

		public override NoteResult CalcNoteResult(float musicTime)
		{
			return ((parentNote == null) ? LiveConfig.CalculateDefaultNoteResult(this, musicTime) : LiveConfig.CalculateLongEndNoteResult(this, musicTime)).result;
		}
	}
}
