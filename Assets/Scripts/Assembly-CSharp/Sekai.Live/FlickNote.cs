using System;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sekai.Live
{
	public class FlickNote : NoteBase
	{
		private int lastInputFrame;

		private readonly (int id, bool distance, bool trueDirection)[] inputResults = new (int, bool, bool)[8];

		private float flickDistance;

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

		public FlickNote()
		{
		}

		public FlickNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, float speedRatio, NoteType type, NoteDirection direction, float laneOffset, float screenDpiToInch)
			: base(info, id, laneStart, laneEnd, category, speedRatio, laneOffset, type)
		{
			flickDistance = screenDpiToInch;
			Direction = direction;
		}

		public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
		{
			base.Excute(currentFrameInfo, offsetTime);
			if (State != NoteState.Input || lastInputFrame + 1 >= global::UnityEngine.Time.frameCount)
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
			bool isDirection2;
			if (!inputResults.IsNullOrEmpty())
			{
				array = inputResults;
				num = array.Length;
				if ((long)((ulong)(uint)num << 32) < 1L)
				{
					goto IL_0201;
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
						goto IL_0201;
					}
					num2++;
				}
				func = onUpdateResult;
				if (parentNote == null)
				{
					isDirection = true;
					goto IL_038f;
				}
				isDirection2 = true;
				goto IL_0377;
			}
			return false;
			IL_0201:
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
			LongNote longNote = parentNote;
			bool item = array[(nint)num3].Item3;
			if (longNote != null)
			{
				isDirection2 = item;
			}
			else
			{
				isDirection = item;
				goto IL_038f;
			}
			IL_0377:
			JudgeInfo = func(LiveConfig.CalculateLongEndFlickNoteResult(this, musicTime, isDirection2));
			State = NoteState.Done;
			return true;
			IL_038f:
			JudgeInfo = func(LiveConfig.CalculateFlickNoteResult(this, musicTime, isDirection));
			State = NoteState.Done;
			return true;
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
				}
				if (parentNote == null)
				{
					if (State != NoteState.Playing)
					{
						return true;
					}
					if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began)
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
				if (parentNote != null)
				{
					global::UnityEngine.Vector2 delta = touch.delta;
					bool isUpdatedDelta = false;
					bool isTrueDirection = false;
					UpdateDelta(delta, ref isUpdatedDelta, ref isTrueDirection);
					if (isUpdatedDelta)
					{
						bool isUpdatedDelta2 = isUpdatedDelta;
						AddInputResult(ref touch, ref isUpdatedDelta2, ref isTrueDirection);
					}
					lastInputFrame = global::UnityEngine.Time.frameCount;
					if (MusicScoreInfo.time - touch.musicTime > -1f / 120f)
					{
						return false;
					}
					if (!isTrueDirection)
					{
						return false;
					}
					if (!isUpdatedDelta)
					{
						return false;
					}
					return JudgmentFlick(touch.musicTime);
				}
				if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
				{
					bool isUpdatedDelta3 = false;
					bool isTrueDirection2 = false;
					AddInputResult(ref touch, ref isUpdatedDelta3, ref isTrueDirection2);
					return false;
				}
				(int, bool, bool)[] array = inputResults;
				int num = array.Length;
				if ((long)((ulong)(uint)num << 32) < 1L)
				{
					return false;
				}
				long num2 = 0L;
				while (true)
				{
					(int, bool, bool) tuple = array[(nint)num2];
					if (((uint)tuple.Item1 | ((ulong)(byte)((tuple.Item2 ? 1 : 0) & 1) << 32) | ((ulong)(byte)((tuple.Item3 ? 1 : 0) & 1) << 40)) != 0L && touch.touchId == tuple.Item1)
					{
						global::UnityEngine.Vector2 delta2 = touch.delta;
						bool isUpdatedDelta4 = false;
						bool isTrueDirection3 = false;
						UpdateDelta(delta2, ref isUpdatedDelta4, ref isTrueDirection3);
						if (!isUpdatedDelta4)
						{
							return false;
						}
						AddInputResult(ref touch, ref isUpdatedDelta4, ref isTrueDirection3);
						return JudgmentFlick(touch.musicTime);
					}
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
				}
				return false;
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
			bool flag;
			if (((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) + ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) > num * num)
			{
				isUpdatedDelta = true;
				float x;
				float y;
				switch (Direction)
				{
				case NoteDirection.Right:
					x = global::Sekai.LiveUtility.Vector2Right.x;
					y = global::Sekai.LiveUtility.Vector2Right.y;
					break;
				default:
					x = global::UnityEngine.Vector2.zero.x;
					y = global::UnityEngine.Vector2.zero.y;
					break;
				case NoteDirection.Left:
					x = global::Sekai.LiveUtility.Vector2Left.x;
					y = global::Sekai.LiveUtility.Vector2Left.y;
					break;
				case NoteDirection.Default:
					x = global::UnityEngine.Vector2.up.x;
					y = global::UnityEngine.Vector2.up.y;
					break;
				}
				float num3;
				float num4;
				if ((float)global::System.Math.Sqrt(num * num + (((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) + ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))))) > 1E-05f)
				{
					float num2 = ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) / (float)global::System.Math.Sqrt(num * num + (((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) + ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f))))));
					num3 = ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) / (float)global::System.Math.Sqrt(num * num + (((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.x : (touchDelta.x / (deltaTime / (1f / 60f)))) + ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f)))) * ((!(deltaTime / (1f / 60f) > 0f)) ? touchDelta.y : (touchDelta.y / (deltaTime / (1f / 60f))))));
					num4 = num2;
				}
				else
				{
					num4 = global::UnityEngine.Vector3.zero.x;
					num3 = global::UnityEngine.Vector3.zero.y;
				}
				float num6;
				float num7;
				if ((float)global::System.Math.Sqrt(y * y + x * x) > 1E-05f)
				{
					float num5 = x / (float)global::System.Math.Sqrt(y * y + x * x);
					num6 = y / (float)global::System.Math.Sqrt(y * y + x * x);
					num7 = num5;
				}
				else
				{
					num7 = global::UnityEngine.Vector2.zero.x;
					num6 = global::UnityEngine.Vector2.zero.y;
				}
				flag = num4 * num7 + num3 * num6 >= 0f || Direction == NoteDirection.Default;
			}
			else
			{
				isUpdatedDelta = false;
				flag = false;
			}
			isTrueDirection = flag;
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
		}
	}
}
