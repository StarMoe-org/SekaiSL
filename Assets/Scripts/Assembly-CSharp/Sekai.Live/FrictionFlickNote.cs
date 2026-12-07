using System;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Live
{
	public class FrictionFlickNote : NoteBase
	{
		private int lastInputFrame;

		private readonly (int id, bool distance, bool trueDirection)[] inputResults = new (int, bool, bool)[8];

		private readonly float flickDistance;

		private bool isTrueDirection;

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

		public FrictionFlickNote()
		{
		}

		public FrictionFlickNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, float speedRatio, NoteType type, NoteDirection direction, float screenDpiToInch, float laneOffset)
			: base(info, id, laneStart, laneEnd, category, speedRatio, laneOffset, type)
		{
			flickDistance = screenDpiToInch;
			Direction = direction;
		}

		public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
		{
			base.Excute(currentFrameInfo, offsetTime);
			if (!isTrueDirection && (State != NoteState.Input || lastInputFrame + 1 >= global::UnityEngine.Time.frameCount))
			{
				return;
			}
			float num = offsetTime;
			if (!num.Equals(0f))
			{
				float time = MusicScoreInfo.time;
				if (!((currentFrameInfo.time + num - time) / num < 1f))
				{
					bool flag = JudgmentFlick(currentFrameInfo.time);
				}
			}
			else
			{
				bool flag = JudgmentFlick(currentFrameInfo.time);
			}
		}

		private bool JudgmentFlick(float musicTime)
		{
			(int, bool, bool)[] array;
			int num;
			global::System.Func<(global::Sekai.Live.NoteResult, global::Sekai.Live.NoteResultDescription), (global::Sekai.Live.NoteResult, global::Sekai.Live.NoteResultDescription)> func;
			bool isDirection;
			if (!inputResults.IsNullOrEmpty())
			{
				array = inputResults;
				num = array.Length;
				if ((long)((ulong)(uint)num << 32) < 1L)
				{
					goto IL_01d9;
				}
				long num2 = 0L;
				while (true)
				{
					(int, bool, bool) tuple = array[(nint)num2];
					if (((uint)tuple.Item1 | ((ulong)(byte)((tuple.Item2 ? 1 : 0) & 1) << 32) | ((ulong)(byte)((tuple.Item3 ? 1 : 0) & 1) << 40)) != 0L && array[(nint)num2].Item2 && array[(nint)num2].Item3)
					{
						break;
					}
					if (num2 + 1L >= num)
					{
						goto IL_01d9;
					}
					num2++;
				}
				func = onUpdateResult;
				isDirection = true;
			}
			else
			{
				return false;
			}
			IL_031f:
			JudgeInfo = func(LiveConfig.CalculateFrictionFlickNoteResult(this, musicTime, isDirection));
			State = NoteState.Done;
			return true;
			IL_01d9:
			if (num < 1)
			{
				return false;
			}
			long num3 = 0L;
			long num4 = (uint)num;
			while (true)
			{
				(int, bool, bool) tuple2 = array[(nint)num3];
				if (((uint)tuple2.Item1 | ((ulong)(byte)((tuple2.Item2 ? 1 : 0) & 1) << 32) | ((ulong)(byte)((tuple2.Item3 ? 1 : 0) & 1) << 40)) != 0L && array[(nint)num3].Item2)
				{
					break;
				}
				if (num4 != 1L)
				{
					num3++;
					num4 += -1L;
					continue;
				}
				return false;
			}
			func = onUpdateResult;
			isDirection = array[(nint)num3].Item3;
			goto IL_031f;
		}

		public override bool IsJudgment(ref LiveTouch touch, float lane)
		{
			if (State != NoteState.Done)
			{
				if (IsLaneCheck(touch))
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
					return true;
				}
				return true;
			}
			return false;
		}

		private bool IsLaneCheck(LiveTouch touch)
		{
			if (State == NoteState.Input)
			{
				(int, bool, bool)[] array = inputResults;
				int num = array.Length;
				if ((long)((ulong)(uint)num << 32) >= 1L)
				{
					bool flag = (long)((ulong)(uint)num << 32) > 0L;
					long num2 = 0L;
					while (true)
					{
						(int, bool, bool) tuple = array[(nint)num2];
						if (((uint)tuple.Item1 | ((ulong)(byte)((tuple.Item2 ? 1 : 0) & 1) << 32) | ((ulong)(byte)((tuple.Item3 ? 1 : 0) & 1) << 40)) != 0L && touch.touchId == tuple.Item1)
						{
							return !flag;
						}
						if (num2 + 1L >= num)
						{
							break;
						}
						long num3 = num2 + 1L;
						flag = num2 + 1L < num;
						num2 = num3;
					}
					return !(num2 + 1L < num);
				}
				return !((long)((ulong)(uint)num << 32) > 0L);
			}
			return true;
		}

		public override bool Judgment(ref LiveTouch touch, float lane)
		{
			if (State != NoteState.Done)
			{
				if (State == NoteState.Playing)
				{
					State = NoteState.Input;
				}
				if (State != NoteState.Input)
				{
					return false;
				}
				global::UnityEngine.Vector2 delta = touch.delta;
				bool isUpdatedDelta = false;
				bool flag = false;
				UpdateDelta(delta, ref isUpdatedDelta, ref flag);
				if (isUpdatedDelta)
				{
					bool isUpdatedDelta2 = isUpdatedDelta;
					AddInputResult(ref touch, ref isUpdatedDelta2, ref flag);
				}
				lastInputFrame = global::UnityEngine.Time.frameCount;
				if (!flag)
				{
					return false;
				}
				if (!isUpdatedDelta)
				{
					return false;
				}
				float time = MusicScoreInfo.time;
				float musicTime = touch.musicTime;
				if (time - musicTime > -1f / 120f)
				{
					return false;
				}
				return JudgmentFlick(musicTime);
			}
			return false;
		}

		private void AddInputResult(ref LiveTouch touch, ref bool isUpdatedDelta, ref bool isTrueDirection)
		{
			(int, bool, bool)[] array = inputResults;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			int item4;
			bool item2;
			bool item3;
			(int, bool, bool) tuple2;
			while (true)
			{
				(int, bool, bool) tuple = array[(nint)num2];
				if (((uint)tuple.Item1 | ((ulong)(byte)((tuple.Item2 ? 1 : 0) & 1) << 32) | ((ulong)(byte)((tuple.Item3 ? 1 : 0) & 1) << 40)) == 0L)
				{
					break;
				}
				if (touch.touchId != tuple.Item1)
				{
					if (num3 + 1 >= num)
					{
						return;
					}
					num2 = (uint)(num3 + 1);
					num3++;
					continue;
				}
				bool flag = isUpdatedDelta;
				bool flag2 = isTrueDirection;
				int item = tuple.Item1;
				bool flag3 = flag;
				item2 = flag2;
				item3 = flag3;
				item4 = item;
				tuple2 = default;
				array[(nint)num2] = (item4, item3, item2);
				return;
			}
			item4 = touch.touchId;
			bool flag4 = isUpdatedDelta;
			bool flag5 = isTrueDirection;
			bool flag6 = flag4;
			item2 = flag5;
			item3 = flag6;
			tuple2 = default;
			array[(nint)num2] = (item4, item3, item2);
		}

		private void UpdateDelta(global::UnityEngine.Vector2 touchDelta, ref bool isUpdatedDelta, ref bool isTrueDirection)
		{
			if (global::Sekai.LiveUtility.Vector2Zero.x == touchDelta.x && global::Sekai.LiveUtility.Vector2Zero.y == touchDelta.y)
			{
				return;
			}
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num = flickDistance;
			if (((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) + ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) > num * num)
			{
				isUpdatedDelta = true;
				float num3;
				float num2;
				switch (Direction)
				{
				case NoteDirection.Right:
					num3 = 1f;
					num2 = 1f;
					break;
				default:
					num2 = global::UnityEngine.Vector2.zero.x;
					num3 = global::UnityEngine.Vector2.zero.y;
					break;
				case NoteDirection.Left:
					num3 = 1f;
					num2 = -1f;
					break;
				case NoteDirection.Default:
					num2 = global::UnityEngine.Vector2.up.x;
					num3 = global::UnityEngine.Vector2.up.y;
					break;
				}
				float num5;
				float num6;
				if ((float)global::System.Math.Sqrt(num * num + (((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) + ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))))) > 1E-05f)
				{
					float num4 = ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) / (float)global::System.Math.Sqrt(num * num + (((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) + ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f))))));
					num5 = ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) / (float)global::System.Math.Sqrt(num * num + (((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) + ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f))))));
					num6 = num4;
				}
				else
				{
					num6 = global::UnityEngine.Vector3.zero.x;
					num5 = global::UnityEngine.Vector3.zero.y;
				}
				float num8;
				float num9;
				if ((float)global::System.Math.Sqrt(num3 * num3 + num2 * num2) > 1E-05f)
				{
					float num7 = num2 / (float)global::System.Math.Sqrt(num3 * num3 + num2 * num2);
					num8 = num3 / (float)global::System.Math.Sqrt(num3 * num3 + num2 * num2);
					num9 = num7;
				}
				else
				{
					num9 = global::UnityEngine.Vector2.zero.x;
					num8 = global::UnityEngine.Vector2.zero.y;
				}
				if (!(num6 * num9 + num5 * num8 >= 0f))
				{
					NoteDirection direction = Direction;
					isTrueDirection = direction == NoteDirection.Default;
					if (direction == NoteDirection.Default)
					{
						this.isTrueDirection = true;
					}
				}
				else
				{
					isTrueDirection = true;
					this.isTrueDirection = true;
				}
			}
			else
			{
				isUpdatedDelta = false;
				isTrueDirection = false;
			}
		}

		public override NoteResult CalcNoteResult(float musicTime)
		{
			return LiveConfig.CalculateLongStartNoteResult(this, musicTime).result;
		}

		public override void ResetNote()
		{
			base.ResetNote();
			(int, bool, bool)[] array = inputResults;
			for (long num = 0L; num < array.Length; num++)
			{
				array[(nint)num] = default;
				array = inputResults;
			}
			lastInputFrame = 0;
			isTrueDirection = false;
		}
	}
}
