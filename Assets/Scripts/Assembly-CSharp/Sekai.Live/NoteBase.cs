using System;
using System.Collections.Generic;
using CP;
using Newtonsoft.Json;

namespace Sekai.Live
{
	public class NoteBase : INote
	{
		protected global::System.Action<global::Sekai.Live.NoteBase> onUpdateScore;

		protected global::System.Action<global::Sekai.Live.NoteBase> onUpdateCombo;

		protected global::System.Action<global::Sekai.Live.NoteBase> onDamage;

		protected global::System.Action<global::Sekai.Live.NoteBase> onSpawn;

		protected global::System.Action<global::Sekai.Live.NoteBase> onJudgment;

		protected global::System.Action<global::Sekai.Live.NoteBase> onUnspawn;

		protected global::System.Func<(global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description), (global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description)> onUpdateResult;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Func<global::Sekai.Live.NoteBase, float> CalcTimeOffset;

		protected NoteState state;

		protected LongNote parentNote;

		protected NoteBase childNote;

		public virtual global::System.Action<global::Sekai.Live.NoteBase> OnUpdateScore
		{
			set
			{
				onUpdateScore = value;
			}
		}

		public virtual global::System.Action<global::Sekai.Live.NoteBase> OnUpdateCombo
		{
			set
			{
				onUpdateCombo = value;
			}
		}

		public virtual global::System.Action<global::Sekai.Live.NoteBase> OnDamage
		{
			set
			{
				onDamage = value;
			}
		}

		public virtual global::System.Action<global::Sekai.Live.NoteBase> OnJudgment
		{
			set
			{
				onJudgment = value;
			}
		}

		public virtual global::System.Func<(global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description), (global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description)> OnUpdateResult
		{
			set
			{
				onUpdateResult = value;
			}
		}

		public virtual global::System.Action<global::Sekai.Live.NoteBase> OnSpawn
		{
			set
			{
				onSpawn = value;
			}
		}

		public virtual global::System.Action<global::Sekai.Live.NoteBase> OnUnspawn
		{
			set
			{
				onUnspawn = value;
			}
		}

		public int DefaultLeftLane { get; set; }

		public int DefaultRightLane { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual int LaneStart { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual int LaneEnd { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual float LaneStartF { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual float LaneEndF { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual float JudgeLaneStart { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual float JudgeLaneEnd { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual bool FinishFirstAction => true;

		public MusicScoreInfo MusicScoreInfo { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public float OffsetJudgeTime { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public float Progress { get; protected set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual NoteState State
		{
			get
			{
				return state;
			}
			protected set
			{
				state = value;
				switch (value)
				{
				case NoteState.Playing:
					OnSpawnNote();
					break;
				case NoteState.Done:
					OnUnSpawnNote();
					break;
				}
			}
		}

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public (NoteResult result, NoteResultDescription description) JudgeInfo { get; protected set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public NoteResult Result => JudgeInfo.result;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public NoteResultDescription Description => JudgeInfo.description;

		public virtual NoteCategory Category { get; set; }

		public NoteType Type { get; set; }

		public NoteDirection Direction { get; set; }

		public NoteLineType LineType { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public INote ParentNote => parentNote;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public INote ChildNote => childNote;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public INote PairNote { get; private set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual bool HasJudgment => true;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual bool IsFever { get; set; }

		public virtual bool IsSkip { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public virtual int Id { get; set; }

		public float speedRatio { get; set; }

		public float offsetTime { get; set; }

		public global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> NoteList { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.List<global::Sekai.Live.INote> ViewNoteList { get; set; }

		public NoteBase()
		{
		}

		public NoteBase(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, float speedRatio, float laneOffset, NoteType type = NoteType.Default)
		{
			MusicScoreInfo = info;
			Id = id;
			DefaultLeftLane = laneStart;
			DefaultRightLane = laneEnd;
			LaneStart = laneStart;
			LaneEnd = laneEnd;
			LaneStartF = laneStart;
			LaneEndF = laneEnd;
			JudgeLaneStart = (float)laneStart - laneOffset;
			JudgeLaneEnd = (float)laneEnd + laneOffset;
			State = NoteState.Wait;
			Category = category;
			Type = type;
			this.speedRatio = speedRatio;
			NoteList = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> { this };
			ViewNoteList = new global::System.Collections.Generic.List<global::Sekai.Live.INote> { this };
		}

		public void SetStateUnnotice(NoteState state)
		{
			this.state = state;
		}

		public virtual void SetParentNote(LongNote note)
		{
			parentNote = note;
			NoteType noteType = parentNote.Type;
			if (noteType != NoteType.Critical)
			{
				noteType = Type;
			}
			Type = noteType;
		}

		public void SetChildNote(NoteBase note)
		{
			childNote = note;
		}

		public void SetPairNote(NoteBase note)
		{
			PairNote = note;
		}

		public virtual void SetFever(bool fever)
		{
			IsFever = fever;
		}

		public virtual void SetSkip(bool skip)
		{
			IsSkip = skip;
		}

		public virtual void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
		{
			this.offsetTime = offsetTime;
			if (State == NoteState.Done)
			{
				return;
			}
			if (State < NoteState.Last)
			{
				float time = MusicScoreInfo.time;
				OffsetJudgeTime = currentFrameInfo.time - time;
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
				if (OffsetJudgeTime > LiveConfig.noteTypeJudgeData.JudgeTimeAfter)
				{
					State = NoteState.Last;
				}
			}
			else
			{
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = (result: NoteResult.Miss, description: NoteResultDescription.None);
				State = NoteState.Done;
			}
		}

		/// <summary>
		/// SekaiSL: Excute, where an error stays with this note (SLFaults) and does not end the live's whole update. A note
		/// that still fails after its time has passed is taken off as a miss, or the live could never finish.
		/// </summary>
		public void ExcuteGuarded(MusicScoreInfo currentFrameInfo, float offsetTime)
		{
			try
			{
				Excute(currentFrameInfo, offsetTime);
			}
			catch (global::System.Exception ex)
			{
				global::Sekai.SLPlayer.SLFaults.Report("音符", ex, currentFrameInfo.time, this);
				if (State != NoteState.Done && currentFrameInfo.time > (childNote ?? this).MusicScoreInfo.time + 0.5f)
				{
					GiveUp(currentFrameInfo.time);
				}
			}
		}

		private void GiveUp(float time)
		{
			try
			{
				JudgeInfo = (result: HasJudgment ? NoteResult.Miss : NoteResult.Pass, description: NoteResultDescription.None);
				State = NoteState.Done;
			}
			catch (global::System.Exception ex)
			{
				state = NoteState.Done;
				global::Sekai.SLPlayer.SLFaults.Report("移除音符", ex, time, this);
			}
		}

		protected float CalcProgress(MusicScoreInfo currentFrameInfo, float offsetTime)
		{
			float num = offsetTime;
			if (num.Equals(0f))
			{
				return 1f;
			}
			float time = MusicScoreInfo.time;
			return (currentFrameInfo.time + num - time) / num;
		}

		public virtual void Terminate()
		{
		}

		public virtual bool Judgment(ref LiveTouch touch, float lane)
		{
			return true;
		}

		protected virtual void OnSpawnNote()
		{
			global::CP.SystemUtility.SafeCallback(onSpawn, this);
		}

		protected virtual void OnUnSpawnNote()
		{
			global::CP.SystemUtility.SafeCallback(onJudgment, this);
			global::CP.SystemUtility.SafeCallback(onUpdateCombo, this);
			global::CP.SystemUtility.SafeCallback(onUpdateScore, this);
			global::CP.SystemUtility.SafeCallback(onDamage, this);
			global::CP.SystemUtility.SafeCallback(onUnspawn, this);
		}

		public virtual float LaneDistance(ref MusicScoreInfo currentFrameInfo, float inputLane)
		{
			float laneStartF = LaneStartF;
			float laneEndF = LaneEndF;
			return ((laneStartF + laneEndF) * 0.5f - inputLane) * ((laneStartF + laneEndF) * 0.5f - inputLane);
		}

		public virtual NoteResult CalcNoteResult(float musicTime)
		{
			return NoteResult.None;
		}

		public virtual bool IsJudgment(ref LiveTouch touch, float lane)
		{
			return true;
		}

		public virtual bool IsJudgmentTime()
		{
			if (!(OffsetJudgeTime < -LiveConfig.noteTypeJudgeData.JudgeTimeBefore))
			{
				if (OffsetJudgeTime > LiveConfig.noteTypeJudgeData.JudgeTimeAfter)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public virtual bool AutoJudgment(MusicScoreInfo currentFrameInfo)
		{
			if (State != NoteState.Done)
			{
				if (MusicScoreInfo.time > currentFrameInfo.time)
				{
					return false;
				}
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = global::Sekai.SLPlayer.SLLaunch.Perfect ? (result: NoteResult.JustPerfect, description: NoteResultDescription.Just) : (result: NoteResult.Auto, description: NoteResultDescription.None); // SekaiSL: 完美演奏
				State = NoteState.Done;
				return true;
			}
			return false;
		}

		public virtual void ResetNote()
		{
			State = NoteState.Wait;
			OffsetJudgeTime = 0f;
			Progress = 0f;
			(NoteResult, NoteResultDescription) tuple = default;
			JudgeInfo = (result: NoteResult.None, description: NoteResultDescription.None);
		}
	}
}
