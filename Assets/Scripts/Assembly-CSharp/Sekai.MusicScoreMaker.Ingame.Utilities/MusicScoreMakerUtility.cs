using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.Easing;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Views;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Utilities
{
	public static class MusicScoreMakerUtility
	{
		public enum ToolType
		{
			None = 0,
			Undo = 15,
			Redo = 16,
			Remove = 17,
			AreaRemove = 18,
			AreaSelect = 19,
			TestPlay = 20,
			MusicSelector = 21,
			EditRestrict = 22
		}

		private struct CompareByTicks : global::System.Collections.Generic.IComparer<(long ticks, float bpm)>
		{
			public int Compare((long ticks, float bpm) a, (long ticks, float bpm) b)
			{
				return ((long)a.ticks).CompareTo(b.ticks);
			}
		}

		public const float SELECTED_COLOR_BRIGHTNESS = 1.2f;

		public const long MinTickInterval = 1L;

		private const float DEFAULT_TIME_SIGNATURE = 4f;

		private const float DEFAULT_BPM = 120f;

		private const float DEFAULT_SPEED_RATIO = 1f;

		private const float DEFAULT_SE_VOLUME = 1f;

		private const float SECONDS_PER_MINUTES = 60f;

		private const float PREVIEW_EVENT_BPM_RATE = 0f;

		private const float PREVIEW_EVENT_HIGHSPEED_RATE = 0.25f;

		private const float PREVIEW_EVENT_TIMESIGNATURE_RATE = 0.5f;

		private const float PREVIEW_EVENT_SEVOLUME_RATE = 0.75f;

		private const float PREVIEW_EVENT_DEFAULT_RATE = 1f;

		public const long TICKS_PER_BAR = 1920L;

		internal const long TICKS_PER_BEAT = 480L;

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent _getCurrentMusicScoreScaleEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent();

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreTicksMaxEvent _getMusicScoreTicksMaxEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreTicksMaxEvent();

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent _getFocusTicksEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent();

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent _getCurrentMusicScoreStartTicksEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent();

		private static bool _floatTicksScopeActive;

		private static double _floatStartTicks;

		private static double _floatShowTicksRange;

		private static long _floatScopeStartTicksL;

		private static long _floatScopeEndTicksL;

		private static readonly global::System.Collections.Generic.HashSet<long> _recentlyEditedTicks = new global::System.Collections.Generic.HashSet<long>();

		public static string FormatTimeSignatureText(float timeSignature)
		{
			if (!(timeSignature <= 4f))
			{
				if (!(timeSignature <= 6f))
				{
					if (timeSignature == 7f)
					{
						return "7/4";
					}
					if (timeSignature == 8f)
					{
						return "8/4";
					}
				}
				else
				{
					if (timeSignature == 5f)
					{
						return "5/4";
					}
					if (timeSignature == 6f)
					{
						return "6/8";
					}
				}
			}
			else
			{
				if (timeSignature == 2f)
				{
					return "2/4";
				}
				if (timeSignature == 3f)
				{
					return "3/4";
				}
				if (timeSignature == 4f)
				{
					return "4/4";
				}
			}
			return ConvertFloatToTimeSignatureString(timeSignature);
		}

		private static string ConvertFloatToTimeSignatureString(float timeSignature)
		{
			if (!(timeSignature <= 0f))
			{
				int[] array = new int[6] { 2, 4, 8, 16, 32, 64 };
				if (array.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						int num2 = array[(nint)num];
						double num3;
						double num4;
						if (!((float)num2 * timeSignature * 0.25f >= 0f))
						{
							if ((((double)((float)num2 * timeSignature * 0.25f) != global::System.Math.Truncate((float)num2 * timeSignature * 0.25f)) ? ((double)((float)num2 * timeSignature * 0.25f) - global::System.Math.Truncate((float)num2 * timeSignature * 0.25f)) : (((double)((float)num2 * timeSignature * 0.25f) == 0.0) ? ((double)((float)num2 * timeSignature * 0.25f)) : ((!((double)((float)num2 * timeSignature * 0.25f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								num3 = global::System.Math.Truncate((float)num2 * timeSignature * 0.25f) + -1.0;
								goto IL_0348;
							}
							num4 = global::System.Math.Ceiling((double)((float)num2 * timeSignature * 0.25f) + -0.5);
						}
						else
						{
							if ((((double)((float)num2 * timeSignature * 0.25f) != global::System.Math.Truncate((float)num2 * timeSignature * 0.25f)) ? ((double)((float)num2 * timeSignature * 0.25f) - global::System.Math.Truncate((float)num2 * timeSignature * 0.25f)) : (((double)((float)num2 * timeSignature * 0.25f) == 0.0) ? ((double)((float)num2 * timeSignature * 0.25f)) : ((!((double)((float)num2 * timeSignature * 0.25f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								num3 = global::System.Math.Truncate((float)num2 * timeSignature * 0.25f) + 1.0;
								goto IL_0348;
							}
							num4 = global::System.Math.Floor((double)((float)num2 * timeSignature * 0.25f) + 0.5);
						}
						goto IL_0450;
						IL_0348:
						double num5 = global::System.Math.Truncate((float)num2 * timeSignature * 0.25f);
						num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? num3 : global::System.Math.Truncate((float)num2 * timeSignature * 0.25f));
						IL_0450:
						int num6;
						if (num4 == double.PositiveInfinity)
						{
							num6 = int.MinValue;
						}
						else
						{
							double num7 = num4;
							num6 = ((num7 == num7) ? ((!(num7 < 2147483648.0)) ? int.MaxValue : ((num7 > -2147483648.0) ? ((int)num7) : int.MinValue)) : 0);
						}
						if (num6 >= 1)
						{
							float num8 = (float)num2 * timeSignature * 0.25f;
							int num9;
							if (num4 == double.PositiveInfinity)
							{
								num9 = int.MinValue;
							}
							else
							{
								double num10 = num4;
								num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
							}
							if (global::System.Math.Abs(num8 - (float)num9) < 0.001f)
							{
								int num11;
								if (num4 == double.PositiveInfinity)
								{
									num11 = int.MinValue;
								}
								else
								{
									double num12 = num4;
									num11 = ((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
								}
								return $"{num11}/{num2}";
							}
						}
						if (num + 1L >= array.Length)
						{
							break;
						}
						num++;
					}
					global::CP.LogUtility.OnError($"不明な拍子値: {timeSignature}、4/4 にフォールバックします");
					return "4/4";
				}
				global::CP.LogUtility.OnError($"不明な拍子値: {timeSignature}、4/4 にフォールバックします");
				return "4/4";
			}
			global::CP.LogUtility.OnError($"不正な拍子値: {timeSignature}");
			return "4/4";
		}

		public static (float showCenterX, float showWidth) CalcPreviewCenterXAndWidth(int laneStart, int laneEnd, float parentWidth)
		{
			int num = ClampLaneStart(laneStart);
			int num2 = ClampLaneEnd(laneEnd);
			int laneCount = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCount;
			(float, float) tuple = default;
			return (showCenterX: ((float)num / (float)laneCount + (float)(num2 - num + 1) / (float)laneCount * 0.5f + -0.5f) * parentWidth, showWidth: (float)(num2 - num + 1) / (float)laneCount * parentWidth);
		}

		public static (float showCenterX, float showWidth) CalcPreviewCenterXAndWidth(float laneStart, float laneEnd, float parentWidth, global::UnityEngine.Vector2 parentPosition)
		{
			float num = ClampLaneStart(laneStart);
			float num2 = ClampLaneEnd(laneEnd);
			int laneCount = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCount;
			(float, float) tuple = default;
			return (showCenterX: parentPosition.x + (num / (float)laneCount + (num2 - num + 1f) / (float)laneCount * 0.5f + -0.5f) * parentWidth, showWidth: (num2 - num + 1f) / (float)laneCount * parentWidth);
		}

		public static float GetCurrentMusicScoreScale()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(_getCurrentMusicScoreScaleEvent);
		}

		public static long GetMusicScoreTicksMax()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreTicksMaxEvent, long>(_getMusicScoreTicksMaxEvent);
		}

		public static long ClampTicksToValidRange(long ticks)
		{
			long musicScoreTicksMax = GetMusicScoreTicksMax();
			if ((ulong)ticks >> 63 << 63 == 0L)
			{
				long num = musicScoreTicksMax & ~((long)((ulong)musicScoreTicksMax >> 63 << 63) >> 63);
				return (num >= ticks) ? ticks : num;
			}
			return 0L;
		}

		public static void SetFocusTicks(long value)
		{
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent setFocusTicksEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent();
			setFocusTicksEvent.Ticks = value;
			instance.Publish(setFocusTicksEvent);
		}

		public static long GetFocusTicks()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent, long>(_getFocusTicksEvent);
		}

		public static long GetCurrentMusicScoreStartTicks()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent, long>(_getCurrentMusicScoreStartTicksEvent);
		}

		public static long GetShowTicksRange()
		{
			float currentMusicScoreScale = GetCurrentMusicScoreScale();
			long result;
			if (currentMusicScoreScale * 1920f == float.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				float num = currentMusicScoreScale * 1920f;
				result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
			}
			return result;
		}

		public static void BeginFloatTicksScope(long startTicksL, long endTicksL, float scale, long focusTicks)
		{
			float showFocusTicksRate = MusicScoreMakerSettingsManager.ShowFocusTicksRate;
			_floatShowTicksRange = (double)scale * 1920.0;
			_floatStartTicks = ((!(global::System.Math.Abs((double)focusTicks - (double)scale * 1920.0 * (double)showFocusTicksRate - (double)startTicksL) <= 1.000001)) ? ((double)startTicksL) : ((double)focusTicks - (double)scale * 1920.0 * (double)showFocusTicksRate));
			_floatShowTicksRange = ((!(global::System.Math.Abs((double)focusTicks - (double)scale * 1920.0 * (double)showFocusTicksRate - (double)startTicksL) <= 1.000001)) ? ((double)(endTicksL - startTicksL)) : _floatShowTicksRange);
			_floatScopeStartTicksL = startTicksL;
			_floatScopeEndTicksL = endTicksL;
			_floatTicksScopeActive = true;
		}

		public static void EndFloatTicksScope()
		{
			_floatTicksScopeActive = false;
		}

		public static float CalcNormalizedPositionFromTicks(long startTicks, long endTicks, long ticks)
		{
			if (_floatTicksScopeActive && _floatScopeStartTicksL == startTicks && _floatScopeEndTicksL == endTicks && _floatShowTicksRange > 0.0)
			{
				double floatShowTicksRange = _floatShowTicksRange;
				return (float)(((double)ticks - _floatStartTicks) / floatShowTicksRange);
			}
			if (endTicks - startTicks >= 1L)
			{
				return (float)(ticks - startTicks) / (float)(endTicks - startTicks);
			}
			return 0f;
		}

		public static global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData GetMusicScoreMakerData()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent());
		}

		public static bool IsAreaSelectMode()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsAreaSelectModeEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsAreaSelectModeEvent());
		}

		public static bool IsRemoveMode()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsRemoveModeEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsRemoveModeEvent());
		}

		public static bool IsMusicPlaying()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent());
		}

		public static long CreateEventPreviewDragEvent(global::UnityEngine.Vector2 pressPosition, global::UnityEngine.Vector2 position, global::UnityEngine.RectTransform parentRectTransform)
		{
			long previewStartTicks = GetPreviewStartTicks();
			long previewEndTicks = GetPreviewEndTicks();
			global::UnityEngine.Rect rect = parentRectTransform.rect;
			return CalcMoveTicksByDeltaY(position.y - pressPosition.y, rect.height, previewStartTicks, previewEndTicks, quantize: false);
		}

		public static int CalcMoveLane(float deltaX, float rectWidth)
		{
			int laneCountMinus = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
			float num3;
			if (!(deltaX / rectWidth * (float)laneCountMinus >= 0f))
			{
				if ((((double)(deltaX / rectWidth * (float)laneCountMinus) != global::System.Math.Truncate(deltaX / rectWidth * (float)laneCountMinus)) ? ((double)(deltaX / rectWidth * (float)laneCountMinus) - global::System.Math.Truncate(deltaX / rectWidth * (float)laneCountMinus)) : (((double)(deltaX / rectWidth * (float)laneCountMinus) == 0.0) ? ((double)(deltaX / rectWidth * (float)laneCountMinus)) : ((!((double)(deltaX / rectWidth * (float)laneCountMinus) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					float num = -1f;
					double num2 = global::System.Math.Truncate(deltaX / rectWidth * (float)laneCountMinus);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(deltaX / rectWidth * (float)laneCountMinus) + num) : ((float)global::System.Math.Truncate(deltaX / rectWidth * (float)laneCountMinus)));
				}
				else
				{
					num3 = (float)global::System.Math.Ceiling(deltaX / rectWidth * (float)laneCountMinus + -0.5f);
				}
			}
			else if ((((double)(deltaX / rectWidth * (float)laneCountMinus) != global::System.Math.Truncate(deltaX / rectWidth * (float)laneCountMinus)) ? ((double)(deltaX / rectWidth * (float)laneCountMinus) - global::System.Math.Truncate(deltaX / rectWidth * (float)laneCountMinus)) : (((double)(deltaX / rectWidth * (float)laneCountMinus) == 0.0) ? ((double)(deltaX / rectWidth * (float)laneCountMinus)) : ((!((double)(deltaX / rectWidth * (float)laneCountMinus) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				float num = 1f;
				double num4 = global::System.Math.Truncate(deltaX / rectWidth * (float)laneCountMinus);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(deltaX / rectWidth * (float)laneCountMinus) + num) : ((float)global::System.Math.Truncate(deltaX / rectWidth * (float)laneCountMinus)));
			}
			else
			{
				num3 = (float)global::System.Math.Floor(deltaX / rectWidth * (float)laneCountMinus + 0.5f);
			}
			int result;
			if (num3 == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num5 = num3;
				result = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			return result;
		}

		public static global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation CreateSelectedOperation(global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition noteTapPosition = global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.none, int deltaLane = 0, long deltaTicks = 0L)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation selectedTargetOperation = new global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation();
			selectedTargetOperation.deltaTicks = deltaTicks;
			selectedTargetOperation.deltaLane = deltaLane;
			selectedTargetOperation.noteTapPosition = noteTapPosition;
			return selectedTargetOperation;
		}

		public static int ClampLaneStart(int laneStart)
		{
			int laneCountMinus = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
			if ((uint)laneCountMinus >> 31 << 31 != 0)
			{
				throw new global::System.ArgumentException();
				throw null;
			}
			return (laneStart >= 0) ? ((laneCountMinus >= laneStart) ? laneStart : laneCountMinus) : 0;
		}

		public static float ClampLaneStart(float laneStart)
		{
			int laneCountMinus = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
			return (laneStart < 0f) ? 0f : ((!((float)laneCountMinus < laneStart)) ? laneStart : ((float)laneCountMinus));
		}

		public static int ClampLaneStart(int laneStart, int laneEnd)
		{
			if ((uint)laneEnd >> 31 << 31 != 0)
			{
				throw new global::System.ArgumentException();
				throw null;
			}
			return (laneStart >= 0) ? ((laneStart <= laneEnd) ? laneStart : laneEnd) : 0;
		}

		public static int ClampLaneEnd(int laneEnd)
		{
			int laneCountMinus = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
			if ((uint)laneCountMinus >> 31 << 31 != 0)
			{
				throw new global::System.ArgumentException();
				throw null;
			}
			return (laneEnd >= 0) ? ((laneCountMinus >= laneEnd) ? laneEnd : laneCountMinus) : 0;
		}

		public static float ClampLaneEnd(float laneEnd)
		{
			int laneCountMinus = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
			return (laneEnd < 0f) ? 0f : ((!((float)laneCountMinus < laneEnd)) ? laneEnd : ((float)laneCountMinus));
		}

		public static int ClampLaneEnd(int laneEnd, int laneStart)
		{
			int laneCountMinus = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
			if (laneCountMinus < laneStart)
			{
				throw new global::System.ArgumentException();
				throw null;
			}
			return (laneEnd < laneStart) ? laneStart : ((laneCountMinus >= laneEnd) ? laneEnd : laneCountMinus);
		}

		public static long CalcEventOperation(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, long ticks, int id)
		{
			if (MusicScoreMakerData.SelectedEventIdList.Contains(id) || MusicScoreMakerData.SelectedTemporaryEventIdList.Contains(id))
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation selectedTargetOperation = MusicScoreMakerData.SelectedTargetOperation;
				if (selectedTargetOperation == null)
				{
					return ticks;
				}
				return ClampTicksToValidRange(CalculateSnapQuantizedTicks(selectedTargetOperation.deltaTicks, ticks));
			}
			return ticks;
		}

		public static (long ticks, float laneStart, float laneEnd) CalcSkipNoteLane(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase targetNote, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase prevNote, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase nextNote, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData)
		{
			long ticks = prevNote.ticks;
			int laneStart = prevNote.laneStart;
			int laneEnd = prevNote.laneEnd;
			CalcNoteOperation(MusicScoreMakerData, ref ticks, ref laneStart, ref laneEnd, prevNote);
			long ticks2 = nextNote.ticks;
			int laneStart2 = nextNote.laneStart;
			int laneEnd2 = nextNote.laneEnd;
			CalcNoteOperation(MusicScoreMakerData, ref ticks2, ref laneStart2, ref laneEnd2, nextNote);
			long ticks3 = targetNote.ticks;
			if (MusicScoreMakerData.SelectedNoteTargetIdSet.Contains(targetNote.id))
			{
				ApplyNoteTicksDeltaWithConnectionConstraint(MusicScoreMakerData, ref ticks3, targetNote, MusicScoreMakerData.SelectedTargetOperation);
			}
			float item;
			float item2;
			if (ticks2 == ticks)
			{
				int laneStart3 = prevNote.laneStart;
				int laneEnd3 = prevNote.laneEnd;
				item = laneStart3;
				item2 = laneEnd3;
			}
			else
			{
				float num = prevNote.noteLineType switch
				{
					global::Sekai.Live.NoteLineType.Linear => (float)(ticks3 - ticks) / (float)(ticks2 - ticks), 
					global::Sekai.Live.NoteLineType.EaseIn => global::CP.Easing.Quad.EaseIn((float)(ticks3 - ticks) / (float)(ticks2 - ticks)), 
					global::Sekai.Live.NoteLineType.EaseOut => global::CP.Easing.Quad.EaseOut((float)(ticks3 - ticks) / (float)(ticks2 - ticks)), 
					_ => throw new global::System.ArgumentOutOfRangeException(), 
				};
				item = num * (float)(laneStart2 - laneStart) + (float)laneStart;
				item2 = num * (float)(laneEnd2 - laneEnd) + (float)laneEnd;
			}
			(long, float, float) tuple = default;
			return (ticks: ticks3, laneStart: item, laneEnd: item2);
		}

		public static (float laneStart, float laneEnd) CalcSkipNoteLane(global::Sekai.Live.NoteBase noteBase)
		{
			global::Sekai.Live.NoteBase noteBase2 = (global::Sekai.Live.LongNote)noteBase.ParentNote;
			int num = noteBase2.NoteList.FindIndex((global::Sekai.Live.NoteBase note) => note == noteBase);
			global::Sekai.Live.NoteBase noteBase3;
			if (num + -1 >= 0)
			{
				int num2 = num + -1;
				while (true)
				{
					noteBase3 = noteBase2.NoteList[num2];
					if (!noteBase3.IsSkip && noteBase3.Category != global::Sekai.Live.NoteCategory.Combo)
					{
						break;
					}
					if (num2 + -1 >= 0)
					{
						num2 += -1;
						continue;
					}
					noteBase3 = null;
					break;
				}
			}
			else
			{
				noteBase3 = null;
			}
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = noteBase2.NoteList;
			int num3 = num + 1;
			global::Sekai.Live.NoteBase noteBase4;
			while (true)
			{
				if (num3 < noteList.Count)
				{
					noteBase4 = noteList[num3];
					if (!noteBase4.IsSkip && noteBase4.Category != global::Sekai.Live.NoteCategory.Combo)
					{
						break;
					}
					noteList = noteBase2.NoteList;
					num3++;
					continue;
				}
				noteBase4 = null;
				break;
			}
			global::Sekai.Live.NoteBase noteBase5 = noteBase;
			int bar = noteBase3.MusicScoreInfo.bar;
			float barProgress = noteBase3.MusicScoreInfo.barProgress;
			int bar2 = noteBase5.MusicScoreInfo.bar;
			float barProgress2 = noteBase5.MusicScoreInfo.barProgress;
			int defaultLeftLane = noteBase3.DefaultLeftLane;
			int defaultRightLane = noteBase3.DefaultRightLane;
			int bar3 = noteBase4.MusicScoreInfo.bar;
			float barProgress3 = noteBase4.MusicScoreInfo.barProgress;
			int defaultLeftLane2 = noteBase4.DefaultLeftLane;
			int defaultRightLane2 = noteBase4.DefaultRightLane;
			float num4 = noteBase3.LineType switch
			{
				global::Sekai.Live.NoteLineType.Linear => (barProgress2 + (float)bar2 - (barProgress + (float)bar)) / (barProgress3 + (float)bar3 - (barProgress + (float)bar)), 
				global::Sekai.Live.NoteLineType.EaseIn => global::CP.Easing.Quad.EaseIn((barProgress2 + (float)bar2 - (barProgress + (float)bar)) / (barProgress3 + (float)bar3 - (barProgress + (float)bar))), 
				global::Sekai.Live.NoteLineType.EaseOut => global::CP.Easing.Quad.EaseOut((barProgress2 + (float)bar2 - (barProgress + (float)bar)) / (barProgress3 + (float)bar3 - (barProgress + (float)bar))), 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			};
			(float, float) tuple = default;
			return (laneStart: num4 * (float)(defaultLeftLane2 - defaultLeftLane) + (float)defaultLeftLane, laneEnd: num4 * (float)(defaultRightLane2 - defaultRightLane) + (float)defaultRightLane);
		}

		public static (int laneStart, int laneEnd) CalcSkipNoteLaneForMusicScoreNoteBase(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesBuffer)
		{
			note.FindConnectedNotes(noteIdCache, connectedNotesBuffer);
			int item;
			int item2;
			if (connectedNotesBuffer.Count >= 1)
			{
				int num = 0;
				bool flag = false;
				while (true)
				{
					if (connectedNotesBuffer[num].id != note.id)
					{
						if (num + 1 < connectedNotesBuffer.Count)
						{
							int num2 = num + 1;
							flag = (uint)(num + 1) >> 31 != 0;
							num = num2;
							continue;
						}
						item = note.laneStart;
						item2 = note.laneEnd;
						break;
					}
					if (flag)
					{
						item = note.laneStart;
						item2 = note.laneEnd;
						break;
					}
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase;
					if (num != 0)
					{
						int num3 = num + 1;
						while (true)
						{
							musicScoreNoteBase = connectedNotesBuffer[num3 + -2];
							if (!musicScoreNoteBase.isSkip && musicScoreNoteBase.category != global::Sekai.Live.NoteCategory.Combo)
							{
								break;
							}
							if (num3 + -1 > 1)
							{
								num3 += -1;
								continue;
							}
							musicScoreNoteBase = null;
							break;
						}
					}
					else
					{
						musicScoreNoteBase = null;
					}
					int count = connectedNotesBuffer.Count;
					int num4 = num + 1;
					while (true)
					{
						if (num4 >= count)
						{
							item = note.laneStart;
							item2 = note.laneEnd;
							break;
						}
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = connectedNotesBuffer[num4];
						if (!musicScoreNoteBase2.isSkip && musicScoreNoteBase2.category != global::Sekai.Live.NoteCategory.Combo)
						{
							if (musicScoreNoteBase == null)
							{
								item = note.laneStart;
								item2 = note.laneEnd;
								break;
							}
							long ticks = musicScoreNoteBase.ticks;
							long ticks2 = musicScoreNoteBase2.ticks;
							if (ticks2 == ticks)
							{
								item = musicScoreNoteBase.laneStart;
								item2 = musicScoreNoteBase.laneEnd;
								break;
							}
							long ticks3 = note.ticks;
							float num5 = musicScoreNoteBase.noteLineType switch
							{
								global::Sekai.Live.NoteLineType.EaseIn => global::CP.Easing.Quad.EaseIn((float)(ticks3 - ticks) / (float)(ticks2 - ticks)), 
								global::Sekai.Live.NoteLineType.EaseOut => global::CP.Easing.Quad.EaseOut((float)(ticks3 - ticks) / (float)(ticks2 - ticks)), 
								_ => (float)(ticks3 - ticks) / (float)(ticks2 - ticks), 
							};
							int laneStart = musicScoreNoteBase.laneStart;
							int laneEnd = musicScoreNoteBase.laneEnd;
							int laneStart2 = musicScoreNoteBase2.laneStart;
							int laneEnd2 = musicScoreNoteBase2.laneEnd;
							double num8;
							if (!(num5 * (float)(laneStart2 - laneStart) + (float)laneStart >= 0f))
							{
								if ((((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) != global::System.Math.Truncate(num5 * (float)(laneStart2 - laneStart) + (float)laneStart)) ? ((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) - global::System.Math.Truncate(num5 * (float)(laneStart2 - laneStart) + (float)laneStart)) : (((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) == 0.0) ? ((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart)) : ((!((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) < 0.0)) ? 0.0 : -0.0))) == -0.5)
								{
									double num6 = -1.0;
									double num7 = global::System.Math.Truncate(num5 * (float)(laneStart2 - laneStart) + (float)laneStart);
									num8 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) + num6) : global::System.Math.Truncate(num5 * (float)(laneStart2 - laneStart) + (float)laneStart));
								}
								else
								{
									num8 = global::System.Math.Ceiling((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) + -0.5);
								}
							}
							else if ((((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) != global::System.Math.Truncate(num5 * (float)(laneStart2 - laneStart) + (float)laneStart)) ? ((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) - global::System.Math.Truncate(num5 * (float)(laneStart2 - laneStart) + (float)laneStart)) : (((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) == 0.0) ? ((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart)) : ((!((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								double num6 = 1.0;
								double num9 = global::System.Math.Truncate(num5 * (float)(laneStart2 - laneStart) + (float)laneStart);
								num8 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) + num6) : global::System.Math.Truncate(num5 * (float)(laneStart2 - laneStart) + (float)laneStart));
							}
							else
							{
								num8 = global::System.Math.Floor((double)(num5 * (float)(laneStart2 - laneStart) + (float)laneStart) + 0.5);
							}
							double num12;
							if (!(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd >= 0f))
							{
								if ((((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) != global::System.Math.Truncate(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd)) ? ((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) - global::System.Math.Truncate(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd)) : (((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) == 0.0) ? ((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd)) : ((!((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) < 0.0)) ? 0.0 : -0.0))) == -0.5)
								{
									double num10 = -1.0;
									double num11 = global::System.Math.Truncate(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd);
									num12 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) + num10) : global::System.Math.Truncate(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd));
								}
								else
								{
									num12 = global::System.Math.Ceiling((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) + -0.5);
								}
							}
							else if ((((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) != global::System.Math.Truncate(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd)) ? ((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) - global::System.Math.Truncate(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd)) : (((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) == 0.0) ? ((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd)) : ((!((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								double num10 = 1.0;
								double num13 = global::System.Math.Truncate(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd);
								num12 = (((((num13 != num13) ? 0L : ((!(num13 < 9.223372036854776E+18)) ? long.MaxValue : ((num13 > -9.223372036854776E+18) ? ((long)num13) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) + num10) : global::System.Math.Truncate(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd));
							}
							else
							{
								num12 = global::System.Math.Floor((double)(num5 * (float)(laneEnd2 - laneEnd) + (float)laneEnd) + 0.5);
							}
							int laneStart3;
							if (num8 == double.PositiveInfinity)
							{
								laneStart3 = int.MinValue;
							}
							else
							{
								double num14 = num8;
								laneStart3 = ((num14 == num14) ? ((!(num14 < 2147483648.0)) ? int.MaxValue : ((num14 > -2147483648.0) ? ((int)num14) : int.MinValue)) : 0);
							}
							item = ClampLaneStart(laneStart3);
							int laneEnd3;
							if (num12 == double.PositiveInfinity)
							{
								laneEnd3 = int.MinValue;
							}
							else
							{
								double num15 = num12;
								laneEnd3 = ((num15 == num15) ? ((!(num15 < 2147483648.0)) ? int.MaxValue : ((num15 > -2147483648.0) ? ((int)num15) : int.MinValue)) : 0);
							}
							item2 = ClampLaneEnd(laneEnd3);
							break;
						}
						count = connectedNotesBuffer.Count;
						num4++;
					}
					break;
				}
			}
			else
			{
				item = note.laneStart;
				item2 = note.laneEnd;
			}
			(int, int) tuple = default;
			return (laneStart: item, laneEnd: item2);
		}

		public static long CalculateTicksFromBarAndProgress(int bar, float barProgress, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData[] eventDatas)
		{
			return CalculateTicksFromBarAndProgressInternal(bar, barProgress, eventDatas);
		}

		public static long CalculateTicksFromBarAndProgress(int bar, float barProgress, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventDataList)
		{
			if (eventDataList != null && eventDataList.Count != 0)
			{
				return CalculateTicksFromBarAndProgressInternal(bar, barProgress, eventDataList.ToArray());
			}
			double num3;
			if (!(barProgress * 1920f >= 0f))
			{
				if ((((double)(barProgress * 1920f) != global::System.Math.Truncate(barProgress * 1920f)) ? ((double)(barProgress * 1920f) - global::System.Math.Truncate(barProgress * 1920f)) : (((double)(barProgress * 1920f) == 0.0) ? ((double)(barProgress * 1920f)) : ((!((double)(barProgress * 1920f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate(barProgress * 1920f);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(barProgress * 1920f) + num) : global::System.Math.Truncate(barProgress * 1920f));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)(barProgress * 1920f) + -0.5);
				}
			}
			else if ((((double)(barProgress * 1920f) != global::System.Math.Truncate(barProgress * 1920f)) ? ((double)(barProgress * 1920f) - global::System.Math.Truncate(barProgress * 1920f)) : (((double)(barProgress * 1920f) == 0.0) ? ((double)(barProgress * 1920f)) : ((!((double)(barProgress * 1920f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate(barProgress * 1920f);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(barProgress * 1920f) + num) : global::System.Math.Truncate(barProgress * 1920f));
			}
			else
			{
				num3 = global::System.Math.Floor((double)(barProgress * 1920f) + 0.5);
			}
			long result;
			if (num3 + (double)(bar * 1920L) == double.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				double num5 = num3 + (double)(bar * 1920L);
				result = ((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue)));
			}
			return result;
		}

		private static long CalculateTicksFromBarAndProgressInternal(int bar, float barProgress, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData[] eventDatas)
		{
			int num33 = default;
			if (eventDatas != null && eventDatas.Length != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
				if (eventDatas.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = eventDatas[(nint)num];
						if (musicScoreEventData.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
						{
							list.Add(musicScoreEventData);
						}
						if (num2 + 1 >= eventDatas.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
				if (list.Count != 0)
				{
					list.Sort((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData a, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData b) =>
					{
						if (a == null)
						{
							throw new global::System.NullReferenceException();
						}
						long ticks4 = b.ticks;
						return a.ticks.CompareTo(ticks4);
					});
					global::System.Collections.Generic.Dictionary<long, (int, int)> dictionary = new global::System.Collections.Generic.Dictionary<long, (int, int)>();
					foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData item in list)
					{
						if (TryParseTimeSignature(item.changeValue, out var numerator, out var denominator))
						{
							long ticks = item.ticks;
							(int, int) tuple = default;
							dictionary[ticks] = (numerator, denominator);
						}
					}
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>.Enumerator enumerator2 = list.GetEnumerator();
					int num3 = 4;
					int num4 = 4;
					int num5 = 0;
					long num6 = 0L;
					long num7 = 0L;
					int num8 = default;
					int num9 = default;
					while (true)
					{
						int num18;
						bool flag;
						(int, int) value;
						try
						{
							num8 = num3;
							num9 = num4;
							if (enumerator2.MoveNext())
							{
								long num10;
								if ((float)num3 / (float)num4 * 1920f == float.PositiveInfinity)
								{
									num10 = long.MinValue;
								}
								else
								{
									float num11 = (float)num3 / (float)num4 * 1920f;
									num10 = ((num11 != num11) ? 0L : ((!(num11 < 9.223372E+18f)) ? long.MaxValue : ((num11 > -9.223372E+18f) ? ((long)num11) : long.MinValue)));
								}
								if (num10 >= 1L)
								{
									num8 = num3;
									num9 = num4;
									long ticks2 = enumerator2.Current.ticks;
									num8 = num3;
									num9 = num4;
									int num12 = num5;
									long num13 = ticks2 - num6;
									long num14;
									if ((float)num3 / (float)num4 * 1920f == float.PositiveInfinity)
									{
										num14 = long.MinValue;
									}
									else
									{
										float num15 = (float)num3 / (float)num4 * 1920f;
										num14 = ((num15 != num15) ? 0L : ((!(num15 < 9.223372E+18f)) ? long.MaxValue : ((num15 > -9.223372E+18f) ? ((long)num15) : long.MinValue)));
									}
									long num16 = num14;
									long num17 = num13;
									num18 = global::System.Math.Min(bar, num12 + (int)((num16 switch
									{
										0L => 0L, 
										-1L => -num17, 
										_ => num17 / num16, 
									}) & 0xFFFFFFFFL));
									int num19 = num5;
									long num20 = ticks2 - num6;
									long num21;
									if ((float)num3 / (float)num4 * 1920f == float.PositiveInfinity)
									{
										num21 = long.MinValue;
									}
									else
									{
										float num22 = (float)num3 / (float)num4 * 1920f;
										num21 = ((num22 != num22) ? 0L : ((!(num22 < 9.223372E+18f)) ? long.MaxValue : ((num22 > -9.223372E+18f) ? ((long)num22) : long.MinValue)));
									}
									long num23 = num21;
									long num24 = num20;
									if (num19 + (int)((num23 switch
									{
										0L => 0L, 
										-1L => -num24, 
										_ => num24 / num23, 
									}) & 0xFFFFFFFFL) > bar)
									{
										goto IL_0856;
									}
									int num25 = ((num18 - num5 >= 1) ? num18 : num5);
									long num26;
									if (num18 - num5 < 1)
									{
										num26 = 0L;
									}
									else
									{
										long num27;
										if ((float)num3 / (float)num4 * 1920f == float.PositiveInfinity)
										{
											num27 = long.MinValue;
										}
										else
										{
											float num28 = (float)num3 / (float)num4 * 1920f;
											num27 = ((num28 != num28) ? 0L : ((!(num28 < 9.223372E+18f)) ? long.MaxValue : ((num28 > -9.223372E+18f) ? ((long)num28) : long.MinValue)));
										}
										num26 = num27 * (uint)(num18 - num5);
									}
									num7 = num26 + num7;
									num5 = num25;
								}
								else
								{
									num8 = num3;
									num9 = num4;
									if (enumerator2.Current == null)
									{
										throw new global::System.NullReferenceException();
									}
								}
								num8 = 4;
								num9 = 4;
								if (dictionary == null)
								{
									throw new global::System.NullReferenceException();
								}
								long ticks3 = enumerator2.Current.ticks;
								num8 = num3;
								num9 = num4;
								flag = dictionary.TryGetValue(ticks3, out value);
								goto IL_0979;
							}
						}
						catch (global::System.Exception ex)
						{
							enumerator2.Dispose();
							if (ex == null)
							{
								break;
							}
							throw;
						}
						goto IL_09d3;
						IL_0856:
						int num29 = ((num18 - num5 >= 1) ? num18 : num5);
						long num30;
						if (num18 - num5 < 1)
						{
							num30 = 0L;
						}
						else
						{
							long num31;
							if ((float)num3 / (float)num4 * 1920f == float.PositiveInfinity)
							{
								num31 = long.MinValue;
							}
							else
							{
								float num32 = (float)num3 / (float)num4 * 1920f;
								num31 = ((num32 != num32) ? 0L : ((!(num32 < 9.223372E+18f)) ? long.MaxValue : ((num32 > -9.223372E+18f) ? ((long)num32) : long.MinValue)));
							}
							num30 = num31 * (uint)(num18 - num5);
						}
						num7 = num30 + num7;
						num5 = num29;
						IL_09d3:
						enumerator2.Dispose();
						num8 = num3;
						num9 = num4;
						break;
						IL_0979:
						num6 = enumerator2.Current.ticks;
						if (flag)
						{
							(num33, _) = value;
						}
						else
						{
							num33 = num3;
						}
						num4 = ((!flag) ? num4 : value.Item2);
						num3 = num33;
					}
					if (bar - num5 >= 1)
					{
						long num34 = num7;
						long num35;
						if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
						{
							num35 = long.MinValue;
						}
						else
						{
							float num36 = (float)num8 / (float)num9 * 1920f;
							num35 = ((num36 != num36) ? 0L : ((!(num36 < 9.223372E+18f)) ? long.MaxValue : ((num36 > -9.223372E+18f) ? ((long)num36) : long.MinValue)));
						}
						num7 = num34 + num35 * (uint)(bar - num5);
					}
					float num37;
					if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
					{
						num37 = -9.223372E+18f;
					}
					else
					{
						float num38 = (float)num8 / (float)num9 * 1920f;
						num37 = ((num38 != num38) ? 0L : ((!(num38 < 9.223372E+18f)) ? long.MaxValue : ((num38 > -9.223372E+18f) ? ((long)num38) : long.MinValue)));
					}
					double num65;
					if (!(num37 * barProgress >= 0f))
					{
						float num39;
						if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
						{
							num39 = -9.223372E+18f;
						}
						else
						{
							float num40 = (float)num8 / (float)num9 * 1920f;
							num39 = ((num40 != num40) ? 0L : ((!(num40 < 9.223372E+18f)) ? long.MaxValue : ((num40 > -9.223372E+18f) ? ((long)num40) : long.MinValue)));
						}
						double num41 = num39 * barProgress;
						float num42;
						if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
						{
							num42 = -9.223372E+18f;
						}
						else
						{
							float num43 = (float)num8 / (float)num9 * 1920f;
							num42 = ((num43 != num43) ? 0L : ((!(num43 < 9.223372E+18f)) ? long.MaxValue : ((num43 > -9.223372E+18f) ? ((long)num43) : long.MinValue)));
						}
						double num48;
						if (num41 == global::System.Math.Truncate(num42 * barProgress))
						{
							float num44;
							if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
							{
								num44 = -9.223372E+18f;
							}
							else
							{
								float num45 = (float)num8 / (float)num9 * 1920f;
								num44 = ((num45 != num45) ? 0L : ((!(num45 < 9.223372E+18f)) ? long.MaxValue : ((num45 > -9.223372E+18f) ? ((long)num45) : long.MinValue)));
							}
							if ((double)(num44 * barProgress) == 0.0)
							{
								float num46;
								if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
								{
									num46 = -9.223372E+18f;
								}
								else
								{
									float num47 = (float)num8 / (float)num9 * 1920f;
									num46 = ((num47 != num47) ? 0L : ((!(num47 < 9.223372E+18f)) ? long.MaxValue : ((num47 > -9.223372E+18f) ? ((long)num47) : long.MinValue)));
								}
								num48 = num46 * barProgress;
							}
							else
							{
								float num49;
								if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
								{
									num49 = -9.223372E+18f;
								}
								else
								{
									float num50 = (float)num8 / (float)num9 * 1920f;
									num49 = ((num50 != num50) ? 0L : ((!(num50 < 9.223372E+18f)) ? long.MaxValue : ((num50 > -9.223372E+18f) ? ((long)num50) : long.MinValue)));
								}
								num48 = ((!((double)(num49 * barProgress) < 0.0)) ? 0.0 : -0.0);
							}
						}
						else
						{
							float num51;
							if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
							{
								num51 = -9.223372E+18f;
							}
							else
							{
								float num52 = (float)num8 / (float)num9 * 1920f;
								num51 = ((num52 != num52) ? 0L : ((!(num52 < 9.223372E+18f)) ? long.MaxValue : ((num52 > -9.223372E+18f) ? ((long)num52) : long.MinValue)));
							}
							double num53 = num51 * barProgress;
							float num54;
							if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
							{
								num54 = -9.223372E+18f;
							}
							else
							{
								float num55 = (float)num8 / (float)num9 * 1920f;
								num54 = ((num55 != num55) ? 0L : ((!(num55 < 9.223372E+18f)) ? long.MaxValue : ((num55 > -9.223372E+18f) ? ((long)num55) : long.MinValue)));
							}
							num48 = num53 - global::System.Math.Truncate(num54 * barProgress);
						}
						if (num48 == -0.5)
						{
							double num56 = -1.0;
							float num57;
							if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
							{
								num57 = -9.223372E+18f;
							}
							else
							{
								float num58 = (float)num8 / (float)num9 * 1920f;
								num57 = ((num58 != num58) ? 0L : ((!(num58 < 9.223372E+18f)) ? long.MaxValue : ((num58 > -9.223372E+18f) ? ((long)num58) : long.MinValue)));
							}
							double num59 = global::System.Math.Truncate(num57 * barProgress);
							double num62;
							if ((((num59 != num59) ? 0L : ((!(num59 < 9.223372036854776E+18)) ? long.MaxValue : ((num59 > -9.223372036854776E+18) ? ((long)num59) : long.MinValue))) & 1L) == 0L)
							{
								float num60;
								if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
								{
									num60 = -9.223372E+18f;
								}
								else
								{
									float num61 = (float)num8 / (float)num9 * 1920f;
									num60 = ((num61 != num61) ? 0L : ((!(num61 < 9.223372E+18f)) ? long.MaxValue : ((num61 > -9.223372E+18f) ? ((long)num61) : long.MinValue)));
								}
								num62 = global::System.Math.Truncate(num60 * barProgress);
							}
							else
							{
								float num63;
								if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
								{
									num63 = -9.223372E+18f;
								}
								else
								{
									float num64 = (float)num8 / (float)num9 * 1920f;
									num63 = ((num64 != num64) ? 0L : ((!(num64 < 9.223372E+18f)) ? long.MaxValue : ((num64 > -9.223372E+18f) ? ((long)num64) : long.MinValue)));
								}
								num62 = global::System.Math.Truncate(num63 * barProgress) + num56;
							}
							num65 = num62;
						}
						else
						{
							float num66;
							if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
							{
								num66 = -9.223372E+18f;
							}
							else
							{
								float num67 = (float)num8 / (float)num9 * 1920f;
								num66 = ((num67 != num67) ? 0L : ((!(num67 < 9.223372E+18f)) ? long.MaxValue : ((num67 > -9.223372E+18f) ? ((long)num67) : long.MinValue)));
							}
							num65 = global::System.Math.Ceiling((double)(num66 * barProgress) + -0.5);
						}
					}
					else
					{
						float num68;
						if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
						{
							num68 = -9.223372E+18f;
						}
						else
						{
							float num69 = (float)num8 / (float)num9 * 1920f;
							num68 = ((num69 != num69) ? 0L : ((!(num69 < 9.223372E+18f)) ? long.MaxValue : ((num69 > -9.223372E+18f) ? ((long)num69) : long.MinValue)));
						}
						double num70 = num68 * barProgress;
						float num71;
						if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
						{
							num71 = -9.223372E+18f;
						}
						else
						{
							float num72 = (float)num8 / (float)num9 * 1920f;
							num71 = ((num72 != num72) ? 0L : ((!(num72 < 9.223372E+18f)) ? long.MaxValue : ((num72 > -9.223372E+18f) ? ((long)num72) : long.MinValue)));
						}
						double num77;
						if (num70 == global::System.Math.Truncate(num71 * barProgress))
						{
							float num73;
							if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
							{
								num73 = -9.223372E+18f;
							}
							else
							{
								float num74 = (float)num8 / (float)num9 * 1920f;
								num73 = ((num74 != num74) ? 0L : ((!(num74 < 9.223372E+18f)) ? long.MaxValue : ((num74 > -9.223372E+18f) ? ((long)num74) : long.MinValue)));
							}
							if ((double)(num73 * barProgress) == 0.0)
							{
								float num75;
								if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
								{
									num75 = -9.223372E+18f;
								}
								else
								{
									float num76 = (float)num8 / (float)num9 * 1920f;
									num75 = ((num76 != num76) ? 0L : ((!(num76 < 9.223372E+18f)) ? long.MaxValue : ((num76 > -9.223372E+18f) ? ((long)num76) : long.MinValue)));
								}
								num77 = num75 * barProgress;
							}
							else
							{
								float num78;
								if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
								{
									num78 = -9.223372E+18f;
								}
								else
								{
									float num79 = (float)num8 / (float)num9 * 1920f;
									num78 = ((num79 != num79) ? 0L : ((!(num79 < 9.223372E+18f)) ? long.MaxValue : ((num79 > -9.223372E+18f) ? ((long)num79) : long.MinValue)));
								}
								num77 = ((!((double)(num78 * barProgress) < 0.0)) ? 0.0 : -0.0);
							}
						}
						else
						{
							float num80;
							if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
							{
								num80 = -9.223372E+18f;
							}
							else
							{
								float num81 = (float)num8 / (float)num9 * 1920f;
								num80 = ((num81 != num81) ? 0L : ((!(num81 < 9.223372E+18f)) ? long.MaxValue : ((num81 > -9.223372E+18f) ? ((long)num81) : long.MinValue)));
							}
							double num82 = num80 * barProgress;
							float num83;
							if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
							{
								num83 = -9.223372E+18f;
							}
							else
							{
								float num84 = (float)num8 / (float)num9 * 1920f;
								num83 = ((num84 != num84) ? 0L : ((!(num84 < 9.223372E+18f)) ? long.MaxValue : ((num84 > -9.223372E+18f) ? ((long)num84) : long.MinValue)));
							}
							num77 = num82 - global::System.Math.Truncate(num83 * barProgress);
						}
						if (num77 == 0.5)
						{
							double num56 = 1.0;
							float num85;
							if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
							{
								num85 = -9.223372E+18f;
							}
							else
							{
								float num86 = (float)num8 / (float)num9 * 1920f;
								num85 = ((num86 != num86) ? 0L : ((!(num86 < 9.223372E+18f)) ? long.MaxValue : ((num86 > -9.223372E+18f) ? ((long)num86) : long.MinValue)));
							}
							double num87 = global::System.Math.Truncate(num85 * barProgress);
							double num90;
							if ((((num87 != num87) ? 0L : ((!(num87 < 9.223372036854776E+18)) ? long.MaxValue : ((num87 > -9.223372036854776E+18) ? ((long)num87) : long.MinValue))) & 1L) == 0L)
							{
								float num88;
								if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
								{
									num88 = -9.223372E+18f;
								}
								else
								{
									float num89 = (float)num8 / (float)num9 * 1920f;
									num88 = ((num89 != num89) ? 0L : ((!(num89 < 9.223372E+18f)) ? long.MaxValue : ((num89 > -9.223372E+18f) ? ((long)num89) : long.MinValue)));
								}
								num90 = global::System.Math.Truncate(num88 * barProgress);
							}
							else
							{
								float num91;
								if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
								{
									num91 = -9.223372E+18f;
								}
								else
								{
									float num92 = (float)num8 / (float)num9 * 1920f;
									num91 = ((num92 != num92) ? 0L : ((!(num92 < 9.223372E+18f)) ? long.MaxValue : ((num92 > -9.223372E+18f) ? ((long)num92) : long.MinValue)));
								}
								num90 = global::System.Math.Truncate(num91 * barProgress) + num56;
							}
							num65 = num90;
						}
						else
						{
							float num93;
							if ((float)num8 / (float)num9 * 1920f == float.PositiveInfinity)
							{
								num93 = -9.223372E+18f;
							}
							else
							{
								float num94 = (float)num8 / (float)num9 * 1920f;
								num93 = ((num94 != num94) ? 0L : ((!(num94 < 9.223372E+18f)) ? long.MaxValue : ((num94 > -9.223372E+18f) ? ((long)num94) : long.MinValue)));
							}
							num65 = global::System.Math.Floor((double)(num93 * barProgress) + 0.5);
						}
					}
					long num95;
					if (num65 == double.PositiveInfinity)
					{
						num95 = long.MinValue;
					}
					else
					{
						double num96 = num65;
						num95 = ((num96 != num96) ? 0L : ((!(num96 < 9.223372036854776E+18)) ? long.MaxValue : ((num96 > -9.223372036854776E+18) ? ((long)num96) : long.MinValue)));
					}
					return num95 + num7;
				}
			}
			double num99;
			if (!(barProgress * 1920f >= 0f))
			{
				if ((((double)(barProgress * 1920f) != global::System.Math.Truncate(barProgress * 1920f)) ? ((double)(barProgress * 1920f) - global::System.Math.Truncate(barProgress * 1920f)) : (((double)(barProgress * 1920f) == 0.0) ? ((double)(barProgress * 1920f)) : ((!((double)(barProgress * 1920f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num97 = -1.0;
					double num98 = global::System.Math.Truncate(barProgress * 1920f);
					num99 = (((((num98 != num98) ? 0L : ((!(num98 < 9.223372036854776E+18)) ? long.MaxValue : ((num98 > -9.223372036854776E+18) ? ((long)num98) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(barProgress * 1920f) + num97) : global::System.Math.Truncate(barProgress * 1920f));
				}
				else
				{
					num99 = global::System.Math.Ceiling((double)(barProgress * 1920f) + -0.5);
				}
			}
			else if ((((double)(barProgress * 1920f) != global::System.Math.Truncate(barProgress * 1920f)) ? ((double)(barProgress * 1920f) - global::System.Math.Truncate(barProgress * 1920f)) : (((double)(barProgress * 1920f) == 0.0) ? ((double)(barProgress * 1920f)) : ((!((double)(barProgress * 1920f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num97 = 1.0;
				double num100 = global::System.Math.Truncate(barProgress * 1920f);
				num99 = (((((num100 != num100) ? 0L : ((!(num100 < 9.223372036854776E+18)) ? long.MaxValue : ((num100 > -9.223372036854776E+18) ? ((long)num100) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(barProgress * 1920f) + num97) : global::System.Math.Truncate(barProgress * 1920f));
			}
			else
			{
				num99 = global::System.Math.Floor((double)(barProgress * 1920f) + 0.5);
			}
			long result;
			if (num99 + (double)(bar * 1920L) == double.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				double num101 = num99 + (double)(bar * 1920L);
				result = ((num101 != num101) ? 0L : ((!(num101 < 9.223372036854776E+18)) ? long.MaxValue : ((num101 > -9.223372036854776E+18) ? ((long)num101) : long.MinValue)));
			}
			return result;
		}

		public static long CalculateTicksFromBarAndProgress(int bar, float barProgress, global::Sekai.Live.MusicScoreInfo[] infos)
		{
			if (infos != null && infos.Length != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> list = new global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo>(infos);
				list.Sort((global::Sekai.Live.MusicScoreInfo a, global::Sekai.Live.MusicScoreInfo b) => (a.barProgress + (float)a.bar).CompareTo(b.barProgress + (float)b.bar));
				return CalculateTicksFromBarAndProgressSorted(bar, barProgress, list);
			}
			double num3;
			if (!(barProgress * 1920f >= 0f))
			{
				if ((((double)(barProgress * 1920f) != global::System.Math.Truncate(barProgress * 1920f)) ? ((double)(barProgress * 1920f) - global::System.Math.Truncate(barProgress * 1920f)) : (((double)(barProgress * 1920f) == 0.0) ? ((double)(barProgress * 1920f)) : ((!((double)(barProgress * 1920f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate(barProgress * 1920f);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(barProgress * 1920f) + num) : global::System.Math.Truncate(barProgress * 1920f));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)(barProgress * 1920f) + -0.5);
				}
			}
			else if ((((double)(barProgress * 1920f) != global::System.Math.Truncate(barProgress * 1920f)) ? ((double)(barProgress * 1920f) - global::System.Math.Truncate(barProgress * 1920f)) : (((double)(barProgress * 1920f) == 0.0) ? ((double)(barProgress * 1920f)) : ((!((double)(barProgress * 1920f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate(barProgress * 1920f);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(barProgress * 1920f) + num) : global::System.Math.Truncate(barProgress * 1920f));
			}
			else
			{
				num3 = global::System.Math.Floor((double)(barProgress * 1920f) + 0.5);
			}
			long result;
			if (num3 + (double)(bar * 1920L) == double.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				double num5 = num3 + (double)(bar * 1920L);
				result = ((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue)));
			}
			return result;
		}

		public static long CalculateTicksFromBarAndProgressSorted(int bar, float barProgress, global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> sortedInfos)
		{
			if (sortedInfos != null)
			{
				int count = sortedInfos.Count;
				if (count != 0)
				{
					int num2;
					float num3;
					long num4;
					if (count >= 1)
					{
						int num = 0;
						num2 = 0;
						num3 = 1920f;
						num4 = 0L;
						while (true)
						{
							global::Sekai.Live.MusicScoreInfo musicScoreInfo = sortedInfos[num];
							int num5 = global::System.Math.Min(bar, musicScoreInfo.bar);
							if (num5 - num2 >= 1)
							{
								long num6;
								if (num3 * (float)(num5 - num2) == float.PositiveInfinity)
								{
									num6 = long.MinValue;
								}
								else
								{
									float num7 = num3 * (float)(num5 - num2);
									num6 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372E+18f)) ? long.MaxValue : ((num7 > -9.223372E+18f) ? ((long)num7) : long.MinValue)));
								}
								num4 = num6 + num4;
								num2 = num5;
							}
							if (musicScoreInfo.bar > bar || (musicScoreInfo.bar == bar && musicScoreInfo.barProgress > barProgress))
							{
								break;
							}
							if (num + 1 < sortedInfos.Count)
							{
								int num8 = num + 1;
								num3 = musicScoreInfo.timeSignature * 0.25f * 1920f;
								num = num8;
								continue;
							}
							num3 = musicScoreInfo.timeSignature * 0.25f * 1920f;
							break;
						}
					}
					else
					{
						num2 = 0;
						num3 = 1920f;
						num4 = 0L;
					}
					if (bar - num2 >= 1)
					{
						long num9;
						if (num3 * (float)(bar - num2) == float.PositiveInfinity)
						{
							num9 = long.MinValue;
						}
						else
						{
							float num10 = num3 * (float)(bar - num2);
							num9 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372E+18f)) ? long.MaxValue : ((num10 > -9.223372E+18f) ? ((long)num10) : long.MinValue)));
						}
						num4 = num9 + num4;
					}
					double num13;
					if (!(num3 * barProgress >= 0f))
					{
						if ((((double)(num3 * barProgress) != global::System.Math.Truncate(num3 * barProgress)) ? ((double)(num3 * barProgress) - global::System.Math.Truncate(num3 * barProgress)) : (((double)(num3 * barProgress) == 0.0) ? ((double)(num3 * barProgress)) : ((!((double)(num3 * barProgress) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num11 = -1.0;
							double num12 = global::System.Math.Truncate(num3 * barProgress);
							num13 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 * barProgress) + num11) : global::System.Math.Truncate(num3 * barProgress));
						}
						else
						{
							num13 = global::System.Math.Ceiling((double)(num3 * barProgress) + -0.5);
						}
					}
					else if ((((double)(num3 * barProgress) != global::System.Math.Truncate(num3 * barProgress)) ? ((double)(num3 * barProgress) - global::System.Math.Truncate(num3 * barProgress)) : (((double)(num3 * barProgress) == 0.0) ? ((double)(num3 * barProgress)) : ((!((double)(num3 * barProgress) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num11 = 1.0;
						double num14 = global::System.Math.Truncate(num3 * barProgress);
						num13 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 * barProgress) + num11) : global::System.Math.Truncate(num3 * barProgress));
					}
					else
					{
						num13 = global::System.Math.Floor((double)(num3 * barProgress) + 0.5);
					}
					long num15;
					if (num13 == double.PositiveInfinity)
					{
						num15 = long.MinValue;
					}
					else
					{
						double num16 = num13;
						num15 = ((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue)));
					}
					return num15 + num4;
				}
			}
			double num19;
			if (!(barProgress * 1920f >= 0f))
			{
				if ((((double)(barProgress * 1920f) != global::System.Math.Truncate(barProgress * 1920f)) ? ((double)(barProgress * 1920f) - global::System.Math.Truncate(barProgress * 1920f)) : (((double)(barProgress * 1920f) == 0.0) ? ((double)(barProgress * 1920f)) : ((!((double)(barProgress * 1920f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num17 = -1.0;
					double num18 = global::System.Math.Truncate(barProgress * 1920f);
					num19 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(barProgress * 1920f) + num17) : global::System.Math.Truncate(barProgress * 1920f));
				}
				else
				{
					num19 = global::System.Math.Ceiling((double)(barProgress * 1920f) + -0.5);
				}
			}
			else if ((((double)(barProgress * 1920f) != global::System.Math.Truncate(barProgress * 1920f)) ? ((double)(barProgress * 1920f) - global::System.Math.Truncate(barProgress * 1920f)) : (((double)(barProgress * 1920f) == 0.0) ? ((double)(barProgress * 1920f)) : ((!((double)(barProgress * 1920f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num17 = 1.0;
				double num20 = global::System.Math.Truncate(barProgress * 1920f);
				num19 = (((((num20 != num20) ? 0L : ((!(num20 < 9.223372036854776E+18)) ? long.MaxValue : ((num20 > -9.223372036854776E+18) ? ((long)num20) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(barProgress * 1920f) + num17) : global::System.Math.Truncate(barProgress * 1920f));
			}
			else
			{
				num19 = global::System.Math.Floor((double)(barProgress * 1920f) + 0.5);
			}
			long result;
			if (num19 + (double)(bar * 1920L) == double.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				double num21 = num19 + (double)(bar * 1920L);
				result = ((num21 != num21) ? 0L : ((!(num21 < 9.223372036854776E+18)) ? long.MaxValue : ((num21 > -9.223372036854776E+18) ? ((long)num21) : long.MinValue)));
			}
			return result;
		}

		public static global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> CreateSortedMusicScoreInfoList(global::Sekai.Live.MusicScoreInfo[] infos)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> list;
			if (infos != null)
			{
				if (infos.Length == 0)
				{
					list = new global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo>();
				}
				else
				{
					list = new global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo>(infos);
					list.Sort((global::Sekai.Live.MusicScoreInfo a, global::Sekai.Live.MusicScoreInfo b) => (a.barProgress + (float)a.bar).CompareTo(b.barProgress + (float)b.bar));
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo>();
			}
			return list;
		}

		public static long GetQuantizeTicks()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeTicksEvent, long>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeTicksEvent());
		}

		public static long CalculateQuantizeTicks(int division)
		{
			if (division < 1)
			{
				return 1920L;
			}
			uint num = 1920u;
			uint num2 = (uint)division;
			uint num3 = num;
			return (num2 != 0) ? (num3 / num2) : 0;
		}

		public static long GetPreviewStartTicks()
		{
			return GetCurrentMusicScoreStartTicks();
		}

		public static long GetPreviewEndTicks()
		{
			long currentMusicScoreStartTicks = GetCurrentMusicScoreStartTicks();
			return GetShowTicksRange() + currentMusicScoreStartTicks;
		}

		public static (int deltaLane, long deltaTicks) CreateNotePreviewDragEventWithTicks(global::UnityEngine.Vector2 pressPosition, global::UnityEngine.Vector2 position, global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition tapPosition, global::UnityEngine.RectTransform parentRectTransform, long startTicks, long endTicks, global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			int item;
			long item2;
			if (tapPosition == global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.center)
			{
				global::UnityEngine.Vector2 vector = CalcLocalPoint(pointerEventData, pressPosition, parentRectTransform);
				global::UnityEngine.Vector2 vector2 = CalcLocalPoint(pointerEventData, position, parentRectTransform);
				global::UnityEngine.Rect rect = parentRectTransform.rect;
				item = CalcMoveLane(vector2.x - vector.x, rect.width);
				global::UnityEngine.Rect rect2 = parentRectTransform.rect;
				item2 = CalcMoveTicksByDeltaY(vector2.y - vector.y, rect2.height, startTicks, endTicks, quantize: false);
			}
			else
			{
				if ((uint)tapPosition >> 1 << 1 == 2)
				{
					global::UnityEngine.Vector2 vector3 = CalcLocalPoint(pointerEventData, pressPosition, parentRectTransform);
					global::UnityEngine.Vector2 vector4 = CalcLocalPoint(pointerEventData, position, parentRectTransform);
					global::UnityEngine.Rect rect3 = parentRectTransform.rect;
					item = CalcMoveLane(vector4.x - vector3.x, rect3.width);
				}
				else
				{
					item = 0;
				}
				item2 = 0L;
			}
			(int, long) tuple = default;
			return (deltaLane: item, deltaTicks: item2);
		}

		public static void CalcNoteOperation(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, ref long ticks, ref int laneStart, ref int laneEnd, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase)
		{
			if (!MusicScoreMakerData.SelectedNoteTargetIdSet.Contains(musicScoreNoteBase.id))
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation leftExpandOperation = MusicScoreMakerData.LeftExpandOperation;
			if (leftExpandOperation != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation rightExpandOperation = MusicScoreMakerData.RightExpandOperation;
				if (rightExpandOperation != null)
				{
					int num = laneStart;
					int deltaLane = leftExpandOperation.deltaLane;
					laneStart = deltaLane + num;
					laneStart = ClampLaneStart(deltaLane + num, laneEnd);
					int num2 = laneEnd;
					int deltaLane2 = rightExpandOperation.deltaLane;
					laneEnd = deltaLane2 + num2;
					laneEnd = ClampLaneEnd(deltaLane2 + num2, laneStart);
					return;
				}
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation selectedTargetOperation = MusicScoreMakerData.SelectedTargetOperation;
			if (selectedTargetOperation == null)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition noteTapPosition = selectedTargetOperation.noteTapPosition;
			if ((uint)noteTapPosition >= 2u)
			{
				switch (noteTapPosition)
				{
				case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.right:
				{
					int num4 = laneEnd;
					int deltaLane4 = selectedTargetOperation.deltaLane;
					laneEnd = deltaLane4 + num4;
					laneEnd = ClampLaneEnd(deltaLane4 + num4, laneStart);
					break;
				}
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.left:
				{
					int num3 = laneStart;
					int deltaLane3 = selectedTargetOperation.deltaLane;
					laneStart = deltaLane3 + num3;
					laneStart = ClampLaneStart(deltaLane3 + num3, laneEnd);
					break;
				}
				}
			}
			else
			{
				int num5 = laneStart;
				int deltaLane5 = selectedTargetOperation.deltaLane;
				laneStart = deltaLane5 + num5;
				laneStart = ClampLaneStart(deltaLane5 + num5);
				int num6 = laneEnd;
				int deltaLane6 = selectedTargetOperation.deltaLane;
				laneEnd = deltaLane6 + num6;
				laneEnd = ClampLaneEnd(deltaLane6 + num6);
				ApplyNoteTicksDeltaWithConnectionConstraint(MusicScoreMakerData, ref ticks, musicScoreNoteBase, selectedTargetOperation);
			}
		}

		public static void ApplyNoteTicksDeltaWithConnectionConstraint(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, ref long ticks, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase, global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation operation)
		{
			if (operation == null)
			{
				return;
			}
			long num = operation.deltaTicks;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = MusicScoreMakerData.GetNoteIdCacheOrRebuild();
			global::System.Collections.Generic.HashSet<int> selectedNoteTargetIdSet = MusicScoreMakerData.SelectedNoteTargetIdSet;
			if (selectedNoteTargetIdSet.Count < 2)
			{
				num = CalculateSnapQuantizedTicks(num, ticks) - ticks;
			}
			else
			{
				global::System.Collections.Generic.List<int> selectedNoteIdList = MusicScoreMakerData.SelectedNoteIdList;
				int count = selectedNoteIdList.Count;
				global::System.Collections.Generic.List<int> selectedTemporaryNoteIdList = MusicScoreMakerData.SelectedTemporaryNoteIdList;
				long num3;
				if (count >= 1)
				{
					int num2 = 0;
					num3 = long.MaxValue;
					while (true)
					{
						if (noteIdCacheOrRebuild.TryGetValue(selectedNoteIdList[num2], out var value))
						{
							long ticks2 = value.ticks;
							num3 = ((ticks2 >= num3) ? num3 : ticks2);
						}
						if (num2 + 1 >= selectedNoteIdList.Count)
						{
							break;
						}
						num2++;
					}
				}
				else
				{
					num3 = long.MaxValue;
				}
				if (selectedTemporaryNoteIdList.Count >= 1)
				{
					int num4 = 0;
					while (true)
					{
						if (noteIdCacheOrRebuild.TryGetValue(selectedTemporaryNoteIdList[num4], out var value2))
						{
							long ticks3 = value2.ticks;
							num3 = ((ticks3 >= num3) ? num3 : ticks3);
						}
						if (num4 + 1 >= selectedTemporaryNoteIdList.Count)
						{
							break;
						}
						num4++;
					}
				}
				if (num3 != long.MaxValue)
				{
					num = CalculateSnapQuantizedTicks(num, num3) - num3;
				}
			}
			long num5 = ticks;
			if (musicScoreNoteBase.IsSingle)
			{
				ticks = num5 + num;
				return;
			}
			(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase, int) adjacentUnselectedNoteWithSkipCount = GetAdjacentUnselectedNoteWithSkipCount(num, musicScoreNoteBase, selectedNoteTargetIdSet, noteIdCacheOrRebuild);
			if (adjacentUnselectedNoteWithSkipCount.Item1 == null)
			{
				ticks = num5 + num;
				return;
			}
			if (selectedNoteTargetIdSet.Contains(adjacentUnselectedNoteWithSkipCount.Item1.id))
			{
				ticks = num5 + num;
				return;
			}
			if (num == 0L)
			{
				ticks = num5 + num;
				return;
			}
			long ticks4 = adjacentUnselectedNoteWithSkipCount.Item1.ticks;
			ticks = ((num < 1L) ? global::System.Math.Max(num5 + num, ticks4 + (adjacentUnselectedNoteWithSkipCount.Item2 + 1)) : global::System.Math.Min(num5 + num, ticks4 - (adjacentUnselectedNoteWithSkipCount.Item2 + 1)));
		}

		private static (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase checkNote, int skipCount) GetAdjacentUnselectedNoteWithSkipCount(long actualMoveDelta, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase, global::System.Collections.Generic.HashSet<int> selectedNoteIds, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			musicScoreNoteBase.FindConnectedNotes(noteIdCache, list);
			int num = list.FindIndex((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = musicScoreNoteBase;
				return note.id == musicScoreNoteBase3.id;
			});
			int num2;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2;
			if (actualMoveDelta >= 1L)
			{
				if (num + 1 >= list.Count)
				{
					goto IL_028a;
				}
				num2 = 0;
				while (true)
				{
					musicScoreNoteBase2 = list[num + 1 + num2];
					if (!selectedNoteIds.Contains(musicScoreNoteBase2.id))
					{
						break;
					}
					if (num + 1 + (num2 + 1) < list.Count)
					{
						num2++;
						continue;
					}
					num = num2 + 1;
					musicScoreNoteBase2 = null;
					num2 = num;
					break;
				}
			}
			else
			{
				if (num + -1 < 0)
				{
					goto IL_028a;
				}
				int num3 = 0;
				while (true)
				{
					musicScoreNoteBase2 = list[num + -1 + num3];
					if (selectedNoteIds.Contains(musicScoreNoteBase2.id))
					{
						if (num + (num3 + -1) != 0)
						{
							num3 += -1;
							continue;
						}
						musicScoreNoteBase2 = null;
						num2 = num;
						break;
					}
					num2 = 0 - num3;
					break;
				}
			}
			(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase, int) tuple = default;
			return (checkNote: musicScoreNoteBase2, skipCount: num2);
			IL_028a:
			num = 0;
			musicScoreNoteBase2 = null;
			num2 = num;
			tuple = default;
			return (checkNote: musicScoreNoteBase2, skipCount: num2);
		}

		public static int CalcTapPositionToLane(global::UnityEngine.Vector2 tapPosition, global::UnityEngine.Vector2 sizeDelta)
		{
			if (!(tapPosition.x / sizeDelta.x + 0.5f >= 1f) && !(tapPosition.x / sizeDelta.x + 0.5f < 0f))
			{
				int laneCount = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCount;
				int result;
				if ((tapPosition.x / sizeDelta.x + 0.5f) * (float)laneCount == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num = (tapPosition.x / sizeDelta.x + 0.5f) * (float)laneCount;
					result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
			if (tapPosition.x / sizeDelta.x + 0.5f < 0f)
			{
				return -1;
			}
			return global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCount;
		}

		public static long QuantizeTicks(long ticks, int quantizeTicks)
		{
			double num = global::System.Math.Round((double)ticks / (double)quantizeTicks, 0, global::System.MidpointRounding.AwayFromZero);
			long num2;
			if (num == double.PositiveInfinity)
			{
				num2 = long.MinValue;
			}
			else
			{
				double num3 = num;
				num2 = ((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue)));
			}
			return num2 * quantizeTicks;
		}

		public static long QuantizeTicksInBar(long ticks, int quantizeTicks)
		{
			if (quantizeTicks < 1)
			{
				return ticks;
			}
			long num = SnapToBarStartPhysical(ticks);
			return QuantizeTicks(ticks - num, quantizeTicks) + num;
		}

		public static long CalcMoveTicksByDeltaY(float deltaY, float height, long startTicks, long endTicks, bool quantize)
		{
			long quantizeTicks = GetQuantizeTicks();
			if (quantize)
			{
				long ticks;
				if (deltaY / height * (float)(endTicks - startTicks) == float.PositiveInfinity)
				{
					ticks = long.MinValue;
				}
				else
				{
					float num = deltaY / height * (float)(endTicks - startTicks);
					ticks = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
				}
				return QuantizeTicks(ticks, (int)(quantizeTicks & 0xFFFFFFFFL));
			}
			long result;
			if (deltaY / height * (float)(endTicks - startTicks) == float.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				float num2 = deltaY / height * (float)(endTicks - startTicks);
				result = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
			}
			return result;
		}

		public static void CalculateBarAndProgressFromTicks(long ticks, out int bar, out float barProgress, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData)
		{
			float num;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
				if (musicScoreEventDataList == null)
				{
					global::CP.LogUtility.LogError("MusicScoreEventDataListの取得に失敗しました。");
					bar = (int)((ticks / 1920L) & 0xFFFFFFFFL);
					num = (float)(ticks % 1920L) / 1920f;
				}
				else if (musicScoreEventDataList.Count <= 0)
				{
					global::CP.LogUtility.LogError("MusicScoreEventDataListの取得に失敗しました。");
					bar = (int)((ticks / 1920L) & 0xFFFFFFFFL);
					num = (float)(ticks % 1920L) / 1920f;
				}
				else
				{
					BuildTimeSignatureDictionary(musicScoreEventDataList, out global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> timeSignatureEvents, out global::System.Collections.Generic.Dictionary<long, (int, int)> timeSignatureByTicks);
					if (timeSignatureEvents.Count == 0)
					{
						bar = (int)((ticks / 1920L) & 0xFFFFFFFFL);
						num = (float)(ticks % 1920L) / 1920f;
					}
					else
					{
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>.Enumerator enumerator = timeSignatureEvents.GetEnumerator();
						int num2 = 4;
						int num3 = 4;
						long num4 = 0L;
						int num5 = 0;
						try
						{
							while (enumerator.MoveNext())
							{
								global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData current = enumerator.Current;
								if (current.ticks > ticks)
								{
									break;
								}
								long num6;
								if ((float)num2 / (float)num3 * 1920f == float.PositiveInfinity)
								{
									num6 = long.MinValue;
								}
								else
								{
									float num7 = (float)num2 / (float)num3 * 1920f;
									num6 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372E+18f)) ? long.MaxValue : ((num7 > -9.223372E+18f) ? ((long)num7) : long.MinValue)));
								}
								if (num6 >= 1L)
								{
									long ticks2 = current.ticks;
									int num8 = num5;
									long num9 = ticks2 - num4;
									long num10;
									if ((float)num2 / (float)num3 * 1920f == float.PositiveInfinity)
									{
										num10 = long.MinValue;
									}
									else
									{
										float num11 = (float)num2 / (float)num3 * 1920f;
										num10 = ((num11 != num11) ? 0L : ((!(num11 < 9.223372E+18f)) ? long.MaxValue : ((num11 > -9.223372E+18f) ? ((long)num11) : long.MinValue)));
									}
									long num12 = num10;
									long num13 = num9;
									num5 = num8 + (int)((num12 switch
									{
										0L => 0L, 
										-1L => -num13, 
										_ => num13 / num12, 
									}) & 0xFFFFFFFFL);
								}
								long ticks3 = current.ticks;
								bool flag = timeSignatureByTicks.TryGetValue(ticks3, out var value);
								num4 = current.ticks;
								int num14 = default;
								if (flag)
								{
									(num14, _) = value;
								}
								else
								{
									num14 = num2;
								}
								num3 = ((!flag) ? num3 : value.Item2);
								num2 = num14;
							}
						}
						finally
						{
							enumerator.Dispose();
						}
						long num15;
						if ((float)num2 / (float)num3 * 1920f == float.PositiveInfinity)
						{
							num15 = long.MinValue;
						}
						else
						{
							float num16 = (float)num2 / (float)num3 * 1920f;
							num15 = ((num16 != num16) ? 0L : ((!(num16 < 9.223372E+18f)) ? long.MaxValue : ((num16 > -9.223372E+18f) ? ((long)num16) : long.MinValue)));
						}
						if (num15 >= 1L)
						{
							int num17 = num5;
							long num18 = ticks - num4;
							long num19;
							if ((float)num2 / (float)num3 * 1920f == float.PositiveInfinity)
							{
								num19 = long.MinValue;
							}
							else
							{
								float num20 = (float)num2 / (float)num3 * 1920f;
								num19 = ((num20 != num20) ? 0L : ((!(num20 < 9.223372E+18f)) ? long.MaxValue : ((num20 > -9.223372E+18f) ? ((long)num20) : long.MinValue)));
							}
							long num21 = num19;
							long num22 = num18;
							bar = num17 + (int)((num21 switch
							{
								0L => 0L, 
								-1L => -num22, 
								_ => num22 / num21, 
							}) & 0xFFFFFFFFL);
							long num23 = ticks - num4;
							long num24 = ticks - num4;
							long num25;
							if ((float)num2 / (float)num3 * 1920f == float.PositiveInfinity)
							{
								num25 = long.MinValue;
							}
							else
							{
								float num26 = (float)num2 / (float)num3 * 1920f;
								num25 = ((num26 != num26) ? 0L : ((!(num26 < 9.223372E+18f)) ? long.MaxValue : ((num26 > -9.223372E+18f) ? ((long)num26) : long.MinValue)));
							}
							long num27 = num25;
							long num28 = num24;
							ulong num29 = (ulong)(int)((num27 switch
							{
								0L => 0L, 
								-1L => -num28, 
								_ => num28 / num27, 
							}) & 0xFFFFFFFFL);
							long num30;
							if ((float)num2 / (float)num3 * 1920f == float.PositiveInfinity)
							{
								num30 = long.MinValue;
							}
							else
							{
								float num31 = (float)num2 / (float)num3 * 1920f;
								num30 = ((num31 != num31) ? 0L : ((!(num31 < 9.223372E+18f)) ? long.MaxValue : ((num31 > -9.223372E+18f) ? ((long)num31) : long.MinValue)));
							}
							float num32 = num23 - (long)num29 * num30;
							long num33;
							if ((float)num2 / (float)num3 * 1920f == float.PositiveInfinity)
							{
								num33 = long.MinValue;
							}
							else
							{
								float num34 = (float)num2 / (float)num3 * 1920f;
								num33 = ((num34 != num34) ? 0L : ((!(num34 < 9.223372E+18f)) ? long.MaxValue : ((num34 > -9.223372E+18f) ? ((long)num34) : long.MinValue)));
							}
							num = num32 / (float)num33;
						}
						else
						{
							bar = num5;
							num = 0f;
						}
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError("MusicScoreEventDataListの取得に失敗しました。");
				bar = (int)((ticks / 1920L) & 0xFFFFFFFFL);
				num = (float)(ticks % 1920L) / 1920f;
			}
			barProgress = num;
		}

		public static long SnapToBarStart(long ticks)
		{
			CalculateBarAndProgressFromTicks(ticks, out var bar, out var _, GetMusicScoreMakerData());
			return CalculateTicksFromBarAndProgress(eventDataList: GetMusicScoreMakerData()?.MusicScoreEventDataList, bar: bar, barProgress: 0f);
		}

		public static long SnapToBarStartPhysical(long ticks, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventDataList = null)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list;
			if (eventDataList != null)
			{
				list = eventDataList;
			}
			else
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = GetMusicScoreMakerData();
				if (musicScoreMakerData == null)
				{
					return ticks / 1920L * 1920L;
				}
				list = musicScoreMakerData.MusicScoreEventDataList;
				if (list == null)
				{
					return ticks / 1920L * 1920L;
				}
			}
			if (list.Count == 0)
			{
				return ticks / 1920L * 1920L;
			}
			BuildTimeSignatureDictionary(list, out global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> timeSignatureEvents, out global::System.Collections.Generic.Dictionary<long, (int, int)> timeSignatureByTicks);
			if (timeSignatureEvents.Count == 0)
			{
				return ticks / 1920L * 1920L;
			}
			return CalculateBarStartTicksWithTimeSignature(ticks, timeSignatureEvents, timeSignatureByTicks);
		}

		public static long SnapToBarStartOrTimeSignature(long ticks, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventDataList = null)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list;
			if (eventDataList != null)
			{
				list = eventDataList;
			}
			else
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = GetMusicScoreMakerData();
				if (musicScoreMakerData == null)
				{
					return ticks / 1920L * 1920L;
				}
				list = musicScoreMakerData.MusicScoreEventDataList;
				if (list == null)
				{
					return ticks / 1920L * 1920L;
				}
			}
			if (list.Count == 0)
			{
				return ticks / 1920L * 1920L;
			}
			long num = SnapToBarStartPhysical(ticks, list);
			BuildTimeSignatureDictionary(list, out global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> timeSignatureEvents, out global::System.Collections.Generic.Dictionary<long, (int, int)> timeSignatureByTicks);
			long num5;
			if (timeSignatureEvents.Count != 0)
			{
				long num2 = CalculateBarStartTicksWithTimeSignature(num, timeSignatureEvents, timeSignatureByTicks, out var numerator, out var denominator, out var _);
				long num3;
				if ((float)numerator / (float)denominator * 1920f == float.PositiveInfinity)
				{
					num3 = long.MinValue;
				}
				else
				{
					float num4 = (float)numerator / (float)denominator * 1920f;
					num3 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372E+18f)) ? long.MaxValue : ((num4 > -9.223372E+18f) ? ((long)num4) : long.MinValue)));
				}
				num5 = num3;
			}
			else
			{
				num5 = 1920L;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>.Enumerator enumerator = list.GetEnumerator();
			long num6 = long.MaxValue;
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData current = enumerator.Current;
					if (current.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
					{
						long ticks2 = current.ticks;
						if ((ulong)((ticks2 - ticks < 0L) ? (-(ticks2 - ticks)) : (ticks2 - ticks)) < (ulong)num6)
						{
							long ticks3 = current.ticks;
							long? num7 = null;
							num7 = ticks3;
							num6 = ((ticks2 - ticks < 0L) ? (-(ticks2 - ticks)) : (ticks2 - ticks));
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			long num8 = global::System.Math.Min((num - ticks < 0L) ? (-(num - ticks)) : (num - ticks), (num5 + num - ticks < 0L) ? (-(num5 + num - ticks)) : (num5 + num - ticks));
			return ((ulong)((num - ticks < 0L) ? (-(num - ticks)) : (num - ticks)) <= (ulong)((num5 + num - ticks < 0L) ? (-(num5 + num - ticks)) : (num5 + num - ticks))) ? num : (num5 + num);
		}

		private static long GetBarLengthTicks(int numerator, int denominator)
		{
			long result;
			if ((float)numerator / (float)denominator * 1920f == float.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				float num = (float)numerator / (float)denominator * 1920f;
				result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
			}
			return result;
		}

		private static bool TryParseTimeSignature(object changeValue, out int numerator, out int denominator)
		{
			numerator = 4;
			denominator = 4;
			if (changeValue != null)
			{
				string text = changeValue.ToString();
				if (string.IsNullOrEmpty(text))
				{
					return false;
				}
				if (!text.Contains("/"))
				{
					return false;
				}
				string[] array = text.Split('/');
				if (array.Length != 2)
				{
					return false;
				}
				if (!int.TryParse(array[0], out var result))
				{
					return false;
				}
				if (!int.TryParse(array[1], out var result2))
				{
					return false;
				}
				numerator = result;
				denominator = result2;
				return true;
			}
			return false;
		}

		private static void BuildTimeSignatureDictionary(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventDataList, out global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> timeSignatureEvents, out global::System.Collections.Generic.Dictionary<long, (int numerator, int denominator)> timeSignatureByTicks)
		{
			int capacity;
			if (eventDataList.Count >= 1)
			{
				int num = 0;
				int num2 = 0;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType;
				while (true)
				{
					eventType = eventDataList[num].eventType;
					if (num + 1 >= eventDataList.Count)
					{
						break;
					}
					int num3 = num + 1;
					num2 = ((eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature) ? (num2 + 1) : num2);
					num = num3;
				}
				capacity = ((eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature) ? (num2 + 1) : num2);
			}
			else
			{
				capacity = 0;
			}
			timeSignatureEvents = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>(capacity);
			timeSignatureByTicks = new global::System.Collections.Generic.Dictionary<long, (int, int)>(capacity);
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData eventData in eventDataList)
			{
				if (eventData.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
				{
					timeSignatureEvents.Add(eventData);
					if (TryParseTimeSignature(eventData.changeValue, out var numerator, out var denominator))
					{
						global::System.Collections.Generic.Dictionary<long, (int, int)> dictionary = timeSignatureByTicks;
						long ticks = eventData.ticks;
						(int, int) tuple = default;
						dictionary[ticks] = (numerator, denominator);
					}
				}
			}
			timeSignatureEvents.Sort((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData a, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData b) =>
			{
				if (a == null)
				{
					throw new global::System.NullReferenceException();
				}
				long ticks2 = b.ticks;
				return a.ticks.CompareTo(ticks2);
			});
		}

		private static long CalculateBarStartTicksWithTimeSignature(long targetTicks, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> timeSignatureEvents, global::System.Collections.Generic.Dictionary<long, (int numerator, int denominator)> timeSignatureByTicks)
		{
			int numerator;
			int denominator;
			int barNumber;
			return CalculateBarStartTicksWithTimeSignature(targetTicks, timeSignatureEvents, timeSignatureByTicks, out numerator, out denominator, out barNumber);
		}

		private static long CalculateBarStartTicksWithTimeSignature(long targetTicks, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> timeSignatureEvents, global::System.Collections.Generic.Dictionary<long, (int numerator, int denominator)> timeSignatureByTicks, out int numerator, out int denominator, out int barNumber)
		{
			numerator = 4;
			denominator = 4;
			barNumber = 0;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>.Enumerator enumerator = timeSignatureEvents.GetEnumerator();
			long num = 0L;
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData current = enumerator.Current;
					if (current.ticks > targetTicks)
					{
						break;
					}
					int num2 = numerator;
					int num3 = denominator;
					long num4;
					if ((float)num2 / (float)num3 * 1920f == float.PositiveInfinity)
					{
						num4 = long.MinValue;
					}
					else
					{
						float num5 = (float)num2 / (float)num3 * 1920f;
						num4 = ((num5 != num5) ? 0L : ((!(num5 < 9.223372E+18f)) ? long.MaxValue : ((num5 > -9.223372E+18f) ? ((long)num5) : long.MinValue)));
					}
					if (num4 >= 1L)
					{
						long ticks = current.ticks;
						int num6 = barNumber;
						int num7 = num6;
						long num8 = ticks - num;
						long num9;
						if ((float)num2 / (float)num3 * 1920f == float.PositiveInfinity)
						{
							num9 = long.MinValue;
						}
						else
						{
							float num10 = (float)num2 / (float)num3 * 1920f;
							num9 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372E+18f)) ? long.MaxValue : ((num10 > -9.223372E+18f) ? ((long)num10) : long.MinValue)));
						}
						long num11 = num9;
						long num12 = num8;
						barNumber = num7 + (int)((num11 switch
						{
							0L => 0L, 
							-1L => -num12, 
							_ => num12 / num11, 
						}) & 0xFFFFFFFFL);
						num = ticks;
					}
					if (timeSignatureByTicks.TryGetValue(current.ticks, out (int, int) value))
					{
						(numerator, denominator) = value;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			int num13 = numerator;
			int num14 = denominator;
			long num15;
			if ((float)num13 / (float)num14 * 1920f == float.PositiveInfinity)
			{
				num15 = long.MinValue;
			}
			else
			{
				float num16 = (float)num13 / (float)num14 * 1920f;
				num15 = ((num16 != num16) ? 0L : ((!(num16 < 9.223372E+18f)) ? long.MaxValue : ((num16 > -9.223372E+18f) ? ((long)num16) : long.MinValue)));
			}
			if (num15 > 0L)
			{
				int num17 = barNumber;
				int num18 = num17;
				long num19 = targetTicks - num;
				long num20;
				if ((float)num13 / (float)num14 * 1920f == float.PositiveInfinity)
				{
					num20 = long.MinValue;
				}
				else
				{
					float num21 = (float)num13 / (float)num14 * 1920f;
					num20 = ((num21 != num21) ? 0L : ((!(num21 < 9.223372E+18f)) ? long.MaxValue : ((num21 > -9.223372E+18f) ? ((long)num21) : long.MinValue)));
				}
				long num22 = num20;
				long num23 = num19;
				barNumber = num18 + (int)((num22 switch
				{
					0L => 0L, 
					-1L => -num23, 
					_ => num23 / num22, 
				}) & 0xFFFFFFFFL);
				long num24 = num;
				long num25 = targetTicks - num;
				long num26;
				if ((float)num13 / (float)num14 * 1920f == float.PositiveInfinity)
				{
					num26 = long.MinValue;
				}
				else
				{
					float num27 = (float)num13 / (float)num14 * 1920f;
					num26 = ((num27 != num27) ? 0L : ((!(num27 < 9.223372E+18f)) ? long.MaxValue : ((num27 > -9.223372E+18f) ? ((long)num27) : long.MinValue)));
				}
				long num28 = num26;
				long num29 = num25;
				ulong num30 = (ulong)(int)((num28 switch
				{
					0L => 0L, 
					-1L => -num29, 
					_ => num29 / num28, 
				}) & 0xFFFFFFFFL);
				long num31;
				if ((float)num13 / (float)num14 * 1920f == float.PositiveInfinity)
				{
					num31 = long.MinValue;
				}
				else
				{
					float num32 = (float)num13 / (float)num14 * 1920f;
					num31 = ((num32 != num32) ? 0L : ((!(num32 < 9.223372E+18f)) ? long.MaxValue : ((num32 > -9.223372E+18f) ? ((long)num32) : long.MinValue)));
				}
				num = num24 + (long)num30 * num31;
			}
			return num;
		}

		public static long GetNextBarStartTicks(long ticks)
		{
			long num = SnapToBarStartPhysical(ticks);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = GetMusicScoreMakerData();
			long num2;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
				if (musicScoreEventDataList == null)
				{
					num2 = 1920L;
				}
				else if (musicScoreEventDataList.Count == 0)
				{
					num2 = 1920L;
				}
				else
				{
					BuildTimeSignatureDictionary(musicScoreEventDataList, out global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> timeSignatureEvents, out global::System.Collections.Generic.Dictionary<long, (int, int)> timeSignatureByTicks);
					if (timeSignatureEvents.Count == 0)
					{
						num2 = 1920L;
					}
					else
					{
						long num3 = CalculateBarStartTicksWithTimeSignature(num, timeSignatureEvents, timeSignatureByTicks, out var numerator, out var denominator, out var _);
						long num4;
						if ((float)numerator / (float)denominator * 1920f == float.PositiveInfinity)
						{
							num4 = long.MinValue;
						}
						else
						{
							float num5 = (float)numerator / (float)denominator * 1920f;
							num4 = ((num5 != num5) ? 0L : ((!(num5 < 9.223372E+18f)) ? long.MaxValue : ((num5 > -9.223372E+18f) ? ((long)num5) : long.MinValue)));
						}
						num2 = num4;
					}
				}
			}
			else
			{
				num2 = 1920L;
			}
			return num2 + num;
		}

		public static global::UnityEngine.Vector2 CalcLocalPoint(global::UnityEngine.EventSystems.PointerEventData eventData, global::UnityEngine.Vector2 position, global::UnityEngine.RectTransform rectTransform)
		{
			if (global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, position, eventData.pressEventCamera, out var localPoint))
			{
				return localPoint;
			}
			throw new global::System.Exception("ScreenPointToLocalPointInRectangle failed");
		}

		public static long GetTicksFromTime(float currentTimeSec, global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray)
		{
			if (musicScoreInfoArray != null)
			{
				int num = musicScoreInfoArray.Length;
				if (num == 0)
				{
					return 0L;
				}
				(long, float)[] array = new (long, float)[num + 1];
				int num4;
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						int bar = musicScoreInfoArray[(nint)num2].bar;
						float barProgress = musicScoreInfoArray[(nint)num2].barProgress;
						float bpm = musicScoreInfoArray[(nint)num2].bpm;
						(long, float) tuple = default;
						long item;
						if ((barProgress + (float)bar) * 1920f == float.PositiveInfinity)
						{
							item = long.MinValue;
						}
						else
						{
							float num3 = (barProgress + (float)bar) * 1920f;
							item = ((num3 != num3) ? 0L : ((!(num3 < 9.223372E+18f)) ? long.MaxValue : ((num3 > -9.223372E+18f) ? ((long)num3) : long.MinValue)));
						}
						tuple = (item, bpm);
						array[(nint)num2] = tuple;
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
					global::System.Array.Sort(array, 0, num, default(CompareByTicks));
					if (num < 1)
					{
						num4 = 0;
						(long, float) tuple2 = default;
						array[0] = (0L, 120f);
						num4++;
					}
					else
					{
						long num5 = 0L;
						num4 = 0;
						long num6 = 0L;
						while (true)
						{
							if (num5 != (uint)(num + -1))
							{
								if ((uint)(num5 + 1L) >= (uint)array.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (array[(nint)(((num5 & 0xFFFFFFFFFFFFFFFL) + 1L) & 0xFFFFFFFFFFFFFFFL)].Item1 == array[(nint)num5].Item1)
								{
									goto IL_03d7;
								}
							}
							int num7 = array.Length;
							if ((uint)num5 >= (uint)num7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)num4 >= (uint)num7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array[(nint)num6] = array[(nint)num5];
							num6 = (uint)(num4 + 1);
							num4++;
							IL_03d7:
							if (num5 + 1L == (uint)num)
							{
								break;
							}
							num5++;
						}
						if (num4 == 0)
						{
							(long, float) tuple2 = default;
							array[0] = (0L, 120f);
							num4++;
						}
						else if (array[0].Item1 >= 1L)
						{
							if (num4 + -1 < 0)
							{
								(long, float) tuple2 = default;
								array[0] = (0L, 120f);
								num4++;
							}
							else
							{
								int num8 = num4;
								long num9 = (uint)num4;
								while (true)
								{
									int num10 = array.Length;
									if ((uint)(num8 + -1) >= (uint)num10)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if ((uint)num8 >= (uint)num10)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									array[(nint)num9] = array[num8 + -1];
									if (num8 + -2 < 0)
									{
										break;
									}
									num9 = (uint)(num8 + -1);
									num8 += -1;
								}
								(long, float) tuple2 = default;
								array[0] = (0L, 120f);
								num4++;
							}
						}
					}
				}
				else
				{
					global::System.Array.Sort(array, 0, num, default(CompareByTicks));
					num4 = 0;
					(long, float) tuple2 = default;
					array[0] = (0L, 120f);
					num4++;
				}
				return GetTicksFromTimeBpmOnly(currentTimeSec, array, num4);
			}
			return 0L;
		}

		public static long GetTicksFromTime(float currentTimeSec, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList)
		{
			if (musicScoreEventDataList != null)
			{
				int count = musicScoreEventDataList.Count;
				if (count == 0)
				{
					return 0L;
				}
				(long, float)[] array = new (long, float)[count + 1];
				if (musicScoreEventDataList.Count >= 1)
				{
					int num = 0;
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = musicScoreEventDataList[num];
						float item;
						if (musicScoreEventData.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
						{
							object changeValue = musicScoreEventData.changeValue;
							if (changeValue == null)
							{
								item = 120f;
								goto IL_01b2;
							}
							if (!(changeValue is float))
							{
								if (!(changeValue is double))
								{
									item = 120f;
									goto IL_01b2;
								}
								item = (float)(double)changeValue;
							}
							else
							{
								item = (float)changeValue;
							}
							goto IL_01b2;
						}
						IL_021e:
						if (num + 1 >= musicScoreEventDataList.Count)
						{
							break;
						}
						num++;
						continue;
						IL_01b2:
						long ticks = musicScoreEventData.ticks;
						(long, float) tuple = default;
						array[(nint)num2] = (ticks, item);
						num2 = (uint)(num3 + 1);
						num3++;
						goto IL_021e;
					}
					if (num3 != 0)
					{
						global::System.Array.Sort(array, 0, num3, default(CompareByTicks));
						int num5;
						if (num3 >= 1)
						{
							long num4 = 0L;
							num5 = 0;
							long num6 = 0L;
							while (true)
							{
								if (num4 != (uint)(num3 + -1))
								{
									if ((uint)(num4 + 1L) >= (uint)array.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if (array[(nint)(((num4 & 0xFFFFFFFFFFFFFFFL) + 1L) & 0xFFFFFFFFFFFFFFFL)].Item1 == array[(nint)num4].Item1)
									{
										goto IL_0455;
									}
								}
								int num7 = array.Length;
								if ((uint)num4 >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num5 >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array[(nint)num6] = array[(nint)num4];
								num6 = (uint)(num5 + 1);
								num5++;
								IL_0455:
								if (num4 + 1L == (uint)num3)
								{
									break;
								}
								num4++;
							}
							if (num5 != 0)
							{
								if (array[0].Item1 >= 1L)
								{
									if (num5 + -1 < 0)
									{
										(long, float) tuple2 = default;
										array[0] = (0L, 120f);
										num5++;
									}
									else
									{
										int num8 = num5;
										long num9 = (uint)num5;
										while (true)
										{
											int num10 = array.Length;
											if ((uint)(num8 + -1) >= (uint)num10)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											if ((uint)num8 >= (uint)num10)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											array[(nint)num9] = array[num8 + -1];
											if (num8 + -2 < 0)
											{
												break;
											}
											num9 = (uint)(num8 + -1);
											num8 += -1;
										}
										(long, float) tuple2 = default;
										array[0] = (0L, 120f);
										num5++;
									}
								}
							}
							else
							{
								(long, float) tuple2 = default;
								array[0] = (0L, 120f);
								num5++;
							}
						}
						else
						{
							num5 = 0;
							(long, float) tuple2 = default;
							array[0] = (0L, 120f);
							num5++;
						}
						return GetTicksFromTimeBpmOnly(currentTimeSec, array, num5);
					}
				}
				(long, float) tuple3 = default;
				array[0] = (0L, 120f);
				float item2 = array[0].Item2;
				long item3 = array[0].Item1;
				long num11;
				if (item2 * 480f / 60f * currentTimeSec == float.PositiveInfinity)
				{
					num11 = long.MinValue;
				}
				else
				{
					float num12 = item2 * 480f / 60f * currentTimeSec;
					num11 = ((num12 != num12) ? 0L : ((!(num12 < 9.223372E+18f)) ? long.MaxValue : ((num12 > -9.223372E+18f) ? ((long)num12) : long.MinValue)));
				}
				return num11 + item3;
			}
			return 0L;
		}

		public static float GetBpmAtTicks(long ticks, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList)
		{
			float result;
			if (musicScoreEventDataList != null)
			{
				if (musicScoreEventDataList.Count < 1)
				{
					result = 120f;
				}
				else
				{
					int num = 0;
					long num2 = -1L;
					result = 120f;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = musicScoreEventDataList[num];
						long num3;
						if (musicScoreEventData.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
						{
							num3 = musicScoreEventData.ticks;
							if (num3 <= ticks && num3 > num2)
							{
								object changeValue = musicScoreEventData.changeValue;
								if (changeValue != null)
								{
									if (!(changeValue is float))
									{
										if (changeValue is double)
										{
											result = (float)(double)changeValue;
										}
									}
									else
									{
										result = (float)changeValue;
									}
								}
								goto IL_01b2;
							}
						}
						num3 = num2;
						IL_01b2:
						if (num + 1 >= musicScoreEventDataList.Count)
						{
							break;
						}
						num++;
						num2 = num3;
					}
				}
			}
			else
			{
				result = 120f;
			}
			return result;
		}

		public static (int numerator, int denominator) GetTimeSignatureAtTicks(long ticks, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList)
		{
			int item;
			int item2;
			if (musicScoreEventDataList != null)
			{
				int count = musicScoreEventDataList.Count;
				if (count == 0)
				{
					item = 4;
					item2 = 4;
				}
				else if (count >= 1)
				{
					int num = 0;
					long num2 = -1L;
					item = 4;
					item2 = 4;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = musicScoreEventDataList[num];
						long num3;
						if (musicScoreEventData.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
						{
							num3 = musicScoreEventData.ticks;
							if (num3 <= ticks && num3 > num2)
							{
								if (TryParseTimeSignature(musicScoreEventData.changeValue, out var numerator, out var denominator))
								{
									item = numerator;
									item2 = denominator;
								}
								goto IL_0188;
							}
						}
						num3 = num2;
						IL_0188:
						if (num + 1 >= musicScoreEventDataList.Count)
						{
							break;
						}
						num++;
						num2 = num3;
					}
				}
				else
				{
					item = 4;
					item2 = 4;
				}
			}
			else
			{
				item = 4;
				item2 = 4;
			}
			(int, int) tuple = default;
			return (numerator: item, denominator: item2);
		}

		public static (int numerator, int denominator) GetTimeSignatureFromChangeValue(object changeValue)
		{
			int item;
			int item2;
			if (TryParseTimeSignature(changeValue, out var numerator, out var denominator))
			{
				item = numerator;
				item2 = denominator;
			}
			else
			{
				item = 4;
				item2 = 4;
			}
			(int, int) tuple = default;
			return (numerator: item, denominator: item2);
		}

		public static float GetHighSpeedAtTicks(long ticks, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList)
		{
			float result;
			if (musicScoreEventDataList == null)
			{
				result = 1f;
			}
			else
			{
				if (musicScoreEventDataList.Count < 1)
				{
					return 1f;
				}
				int num = 0;
				long num2 = -1L;
				result = 1f;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = musicScoreEventDataList[num];
					long num3;
					if (musicScoreEventData.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed)
					{
						num3 = musicScoreEventData.ticks;
						if (num3 <= ticks && num3 > num2)
						{
							object changeValue = musicScoreEventData.changeValue;
							if (changeValue != null)
							{
								if (!(changeValue is float))
								{
									if (changeValue is double)
									{
										result = (float)(double)changeValue;
									}
								}
								else
								{
									result = (float)changeValue;
								}
							}
							goto IL_01be;
						}
					}
					num3 = num2;
					IL_01be:
					if (num + 1 >= musicScoreEventDataList.Count)
					{
						break;
					}
					num++;
					num2 = num3;
				}
			}
			return result;
		}

		private static long GetTicksFromTimeBpmOnly(float currentTimeSec, (long ticks, float bpm)[] bpmEvents, int count)
		{
			if (count >= 1)
			{
				int num = bpmEvents.Length;
				long num2 = bpmEvents[0].ticks;
				float num3 = bpmEvents[0].bpm;
				float num4;
				if (count < 2)
				{
					num4 = 0f;
					long num5;
					if ((currentTimeSec - num4) * (num3 * 480f / 60f) == float.PositiveInfinity)
					{
						num5 = long.MinValue;
					}
					else
					{
						float num6 = (currentTimeSec - num4) * (num3 * 480f / 60f);
						num5 = ((num6 != num6) ? 0L : ((!(num6 < 9.223372E+18f)) ? long.MaxValue : ((num6 > -9.223372E+18f) ? ((long)num6) : long.MinValue)));
					}
					return num5 + num2;
				}
				long num7 = (uint)num + -1L;
				long num8 = 0L;
				num4 = 0f;
				long num9 = (uint)count + -1L;
				long item;
				float item2;
				while (true)
				{
					if (num7 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					item = bpmEvents[(nint)(num8 + 1L)].ticks;
					if (num4 + (float)(item - num2) / (num3 * 480f / 60f) > currentTimeSec)
					{
						long num10;
						if ((currentTimeSec - num4) * (num3 * 480f / 60f) == float.PositiveInfinity)
						{
							num10 = long.MinValue;
						}
						else
						{
							float num11 = (currentTimeSec - num4) * (num3 * 480f / 60f);
							num10 = ((num11 != num11) ? 0L : ((!(num11 < 9.223372E+18f)) ? long.MaxValue : ((num11 > -9.223372E+18f) ? ((long)num11) : long.MinValue)));
						}
						return num10 + num2;
					}
					item2 = bpmEvents[(nint)(num8 + 1L)].bpm;
					if (num9 == 1L)
					{
						break;
					}
					num7 += -1L;
					num8++;
					num4 += (float)(item - num2) / (num3 * 480f / 60f);
					num2 = item;
					num3 = item2;
					num9 += -1L;
				}
				num4 += (float)(item - num2) / (num3 * 480f / 60f);
				num3 = item2;
				num2 = item;
				long num12;
				if ((currentTimeSec - num4) * (num3 * 480f / 60f) == float.PositiveInfinity)
				{
					num12 = long.MinValue;
				}
				else
				{
					float num13 = (currentTimeSec - num4) * (num3 * 480f / 60f);
					num12 = ((num13 != num13) ? 0L : ((!(num13 < 9.223372E+18f)) ? long.MaxValue : ((num13 > -9.223372E+18f) ? ((long)num13) : long.MinValue)));
				}
				return num12 + num2;
			}
			return 0L;
		}

		private static float GetTimeFromTicksBpmOnly(long ticks, (long ticks, float bpm)[] bpmEvents, int count)
		{
			if (count >= 1)
			{
				int num = bpmEvents.Length;
				long num2 = bpmEvents[0].ticks;
				float num3 = bpmEvents[0].bpm;
				float num4;
				long num5;
				float num6;
				if (count < 2)
				{
					num4 = 0f;
					num5 = num2;
					num6 = num3;
				}
				else
				{
					int num7 = 1;
					long num8 = 1L;
					num4 = 0f;
					while (true)
					{
						if (num == num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num5 = bpmEvents[(nint)num8].ticks;
						if (num5 > ticks)
						{
							num5 = num2;
							num6 = num3;
							break;
						}
						num6 = bpmEvents[(nint)num8].bpm;
						if (count != num7 + 1)
						{
							num8 = (uint)(num7 + 1);
							num7++;
							num4 += (float)(num5 - num2) / (num3 * 480f / 60f);
							num2 = num5;
							num3 = num6;
							continue;
						}
						num4 += (float)(num5 - num2) / (num3 * 480f / 60f);
						break;
					}
				}
				return num4 + (float)(ticks - num5) / (num6 * 480f / 60f);
			}
			return 0f;
		}

		public static global::Sekai.Live.MusicScoreInfo[] ConvertMusicScoreInfo(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventArray)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = eventArray.OrderBy((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData x) => x.ticks).ToList();
			global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> list2 = new global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo>(list.Count);
			global::System.Collections.Generic.List<global::System.Linq.IGrouping<long, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>>.Enumerator enumerator = (from x in list
				group x by x.ticks).ToList().GetEnumerator();
			float bpm = 120f;
			float timeSignature = 4f;
			float speedRatio = 1f;
			float seVolume = 1f;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Linq.IGrouping<long, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> current = enumerator.Current;
					long key = current.Key;
					foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData item in current)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType = item.eventType;
						if ((uint)eventType <= 3u)
						{
							switch (eventType)
							{
							case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature:
							{
								string text = item.changeValue.ToString();
								if (text.Contains("/"))
								{
									string[] array = text.Split('/');
									timeSignature = float.Parse(array[0]) / float.Parse(array[1]) * 4f;
									continue;
								}
								if (float.TryParse(text, out var result))
								{
									timeSignature = result;
									continue;
								}
								object changeValue = item.changeValue;
								if (changeValue != null && changeValue is double)
								{
									timeSignature = (float)(double)changeValue;
								}
								continue;
							}
							case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.SeVolume:
							{
								object changeValue3 = item.changeValue;
								if (changeValue3 == null)
								{
									continue;
								}
								if (!(changeValue3 is float))
								{
									if (changeValue3 is double)
									{
										seVolume = (float)(double)changeValue3;
									}
								}
								else
								{
									seVolume = (float)changeValue3;
								}
								continue;
							}
							case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed:
							{
								object changeValue2 = item.changeValue;
								if (changeValue2 == null)
								{
									continue;
								}
								if (!(changeValue2 is float))
								{
									if (changeValue2 is double)
									{
										speedRatio = (float)(double)changeValue2;
									}
								}
								else
								{
									speedRatio = (float)changeValue2;
								}
								continue;
							}
							}
							object changeValue4 = item.changeValue;
							if (changeValue4 == null)
							{
								continue;
							}
							if (!(changeValue4 is float))
							{
								if (changeValue4 is double)
								{
									bpm = (float)(double)changeValue4;
								}
							}
							else
							{
								bpm = (float)changeValue4;
							}
							continue;
						}
						throw new global::System.ArgumentOutOfRangeException();
					}
					list2.Add(new global::Sekai.Live.MusicScoreInfo
					{
						bar = (int)((key / 1920L) & 0xFFFFFFFFL),
						barProgress = (float)(key % 1920L) / 1920f,
						bpm = bpm,
						timeSignature = timeSignature,
						speedRatio = speedRatio,
						seVolume = seVolume
					});
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			CalcTime(list2);
			return list2.ToArray();
		}

		private static void CalcTime(global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> scoreInfoList)
		{
			if (scoreInfoList.Count < 1)
			{
				return;
			}
			int num = 0;
			float num2 = 0f;
			while (true)
			{
				global::Sekai.Live.MusicScoreInfo musicScoreInfo = scoreInfoList[num];
				float num4;
				float num5;
				if (num != 0)
				{
					global::Sekai.Live.MusicScoreInfo musicScoreInfo2 = scoreInfoList[num + -1];
					float num3 = musicScoreInfo.timeSignature * 60f / musicScoreInfo2.bpm * (float)(musicScoreInfo.bar - musicScoreInfo2.bar);
					num4 = (musicScoreInfo.barProgress - musicScoreInfo2.barProgress) * (musicScoreInfo.timeSignature * 60f / musicScoreInfo2.bpm);
					num5 = num3;
				}
				else
				{
					float num6 = musicScoreInfo.timeSignature * 60f / musicScoreInfo.bpm * (float)musicScoreInfo.bar;
					num4 = musicScoreInfo.barProgress * (musicScoreInfo.timeSignature * 60f / musicScoreInfo.bpm);
					num5 = num6;
				}
				scoreInfoList[num] = new global::Sekai.Live.MusicScoreInfo
				{
					bar = musicScoreInfo.bar,
					barProgress = musicScoreInfo.barProgress,
					time = num2 + (num5 + num4),
					bpm = musicScoreInfo.bpm,
					timeSignature = musicScoreInfo.timeSignature,
					speedRatio = musicScoreInfo.speedRatio,
					seVolume = musicScoreInfo.seVolume
				};
				if (num + 1 >= scoreInfoList.Count)
				{
					break;
				}
				num++;
				num2 += num5 + num4;
			}
		}

		public static float GetTimeFromTicks(long ticks, global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray)
		{
			if (musicScoreInfoArray == null)
			{
				return 0f;
			}
			int num = musicScoreInfoArray.Length;
			if (num == 0)
			{
				return 0f;
			}
			(long, float)[] array = new (long, float)[num + 1];
			int num5;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					int bar = musicScoreInfoArray[(nint)num2].bar;
					float barProgress = musicScoreInfoArray[(nint)num2].barProgress;
					float bpm = musicScoreInfoArray[(nint)num2].bpm;
					(long, float) tuple = default;
					long item;
					if ((barProgress + (float)bar) * 1920f == float.PositiveInfinity)
					{
						item = long.MinValue;
					}
					else
					{
						float num3 = (barProgress + (float)bar) * 1920f;
						item = ((num3 != num3) ? 0L : ((!(num3 < 9.223372E+18f)) ? long.MaxValue : ((num3 > -9.223372E+18f) ? ((long)num3) : long.MinValue)));
					}
					tuple = (item, bpm);
					array[(nint)num2] = tuple;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				global::System.Array.Sort(array, 0, num, default(CompareByTicks));
				if (num >= 1)
				{
					long num4 = 0L;
					num5 = 0;
					long num6 = 0L;
					while (true)
					{
						if (num4 != (uint)(num + -1))
						{
							if ((uint)(num4 + 1L) >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (array[(nint)(((num4 & 0xFFFFFFFFFFFFFFFL) + 1L) & 0xFFFFFFFFFFFFFFFL)].Item1 == array[(nint)num4].Item1)
							{
								goto IL_03cd;
							}
						}
						int num7 = array.Length;
						if ((uint)num4 >= (uint)num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num5 >= (uint)num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num6] = array[(nint)num4];
						num6 = (uint)(num5 + 1);
						num5++;
						IL_03cd:
						if (num4 + 1L == (uint)num)
						{
							break;
						}
						num4++;
					}
					if (num5 == 0)
					{
						(long, float) tuple2 = default;
						array[0] = (0L, 120f);
						num5++;
					}
					else if (array[0].Item1 >= 1L)
					{
						if (num5 + -1 < 0)
						{
							(long, float) tuple2 = default;
							array[0] = (0L, 120f);
							num5++;
						}
						else
						{
							int num8 = num5;
							long num9 = (uint)num5;
							while (true)
							{
								int num10 = array.Length;
								if ((uint)(num8 + -1) >= (uint)num10)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num8 >= (uint)num10)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array[(nint)num9] = array[num8 + -1];
								if (num8 + -2 < 0)
								{
									break;
								}
								num9 = (uint)(num8 + -1);
								num8 += -1;
							}
							(long, float) tuple2 = default;
							array[0] = (0L, 120f);
							num5++;
						}
					}
				}
				else
				{
					num5 = 0;
					(long, float) tuple2 = default;
					array[0] = (0L, 120f);
					num5++;
				}
			}
			else
			{
				global::System.Array.Sort(array, 0, num, default(CompareByTicks));
				num5 = 0;
				(long, float) tuple2 = default;
				array[0] = (0L, 120f);
				num5++;
			}
			return GetTimeFromTicksBpmOnly(ticks, array, num5);
		}

		public static float CalcPreviewPositionYFromTicks(long startTicks, long endTicks, global::UnityEngine.Vector2 parentSizeDelta, global::UnityEngine.Vector2 parentPosition, long ticks)
		{
			float num = CalcNormalizedPositionFromTicks(startTicks, endTicks, ticks);
			return parentPosition.y + (parentSizeDelta.y * num + parentSizeDelta.y * -0.5f);
		}

		public static long CalcTapPositionToTicks(global::UnityEngine.Vector2 tapPosition, long startTicks, long endTicks, global::UnityEngine.Vector2 sizeDelta, bool quantize = true)
		{
			if (endTicks > startTicks)
			{
				if (!quantize)
				{
					long num;
					if ((tapPosition.y / sizeDelta.y + 0.5f) * (float)(endTicks - startTicks) == float.PositiveInfinity)
					{
						num = long.MinValue;
					}
					else
					{
						float num2 = (tapPosition.y / sizeDelta.y + 0.5f) * (float)(endTicks - startTicks);
						num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
					}
					return num + startTicks;
				}
				long quantizeTicks = GetQuantizeTicks();
				long num3;
				if ((tapPosition.y / sizeDelta.y + 0.5f) * (float)(endTicks - startTicks) == float.PositiveInfinity)
				{
					num3 = long.MinValue;
				}
				else
				{
					float num4 = (tapPosition.y / sizeDelta.y + 0.5f) * (float)(endTicks - startTicks);
					num3 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372E+18f)) ? long.MaxValue : ((num4 > -9.223372E+18f) ? ((long)num4) : long.MinValue)));
				}
				return QuantizeTicksInBar(num3 + startTicks, (int)(quantizeTicks & 0xFFFFFFFFL));
			}
			return 0L;
		}

		public static global::Sekai.Live.MusicScoreInfo GenerateMusicScoreInfoFromTicks(long ticks, global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData)
		{
			if (musicScoreInfoArray != null)
			{
				if (musicScoreInfoArray.Length == 0)
				{
					global::CP.LogUtility.OnError("musicScoreInfoArrayがnullまたは空です");
					return default;
				}
				CalculateBarAndProgressFromTicks(ticks, out var bar, out var barProgress, musicScoreMakerData);
				return global::Sekai.Live.MusicScore.GenerateNoteMusicScoreInfo(bar, barProgress, musicScoreInfoArray);
			}
			global::CP.LogUtility.OnError("musicScoreInfoArrayがnullまたは空です");
			return default;
		}

		private static int GetMusicScoreInfoPropertiesAtBarPosition(global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, float targetBarPosition, out float currentBpm, out float currentTimeSignature, out float currentSpeedRatio, out float currentSeVolume)
		{
			currentBpm = 120f;
			currentTimeSignature = 4f;
			currentSpeedRatio = 1f;
			currentSeVolume = 1f;
			if (musicScoreInfoArray != null)
			{
				int num = musicScoreInfoArray.Length;
				if (num == 0)
				{
					return -1;
				}
				if (num >= 1)
				{
					int bar = musicScoreInfoArray[0].bar;
					if (!(musicScoreInfoArray[0].barProgress + (float)bar <= targetBarPosition))
					{
						return 0;
					}
					long num2 = 0L;
					long num3 = (uint)num + -1L;
					int num4 = -1;
					while (true)
					{
						float bpm = musicScoreInfoArray[(nint)num2].bpm;
						float timeSignature = musicScoreInfoArray[(nint)num2].timeSignature;
						float speedRatio = musicScoreInfoArray[(nint)num2].speedRatio;
						float seVolume = musicScoreInfoArray[(nint)num2].seVolume;
						currentBpm = bpm;
						currentTimeSignature = timeSignature;
						currentSpeedRatio = speedRatio;
						currentSeVolume = seVolume;
						if (num3 == 0L)
						{
							break;
						}
						int bar2 = musicScoreInfoArray[(nint)(num2 + 1L)].bar;
						if (musicScoreInfoArray[(nint)(num2 + 1L)].barProgress + (float)bar2 <= targetBarPosition)
						{
							num2++;
							num3 += -1L;
							num4++;
							continue;
						}
						return num4 + 1;
					}
					return num + -1;
				}
				return 0;
			}
			return -1;
		}

		public static (long startTicks, int startLane, long endTicks, int endLane) CalcAreaTicksLane(global::UnityEngine.RectTransform notesPreviewRect, global::UnityEngine.EventSystems.PointerEventData pointerEventData, bool quantize = true)
		{
			long timelineFocusDiff = GetTimelineFocusDiff();
			global::UnityEngine.Vector2 tapPosition = CalcLocalPoint(pointerEventData, pointerEventData.pressPosition, notesPreviewRect);
			global::UnityEngine.Vector2 tapPosition2 = CalcLocalPoint(pointerEventData, pointerEventData.position, notesPreviewRect);
			long previewStartTicks = GetPreviewStartTicks();
			long previewEndTicks = GetPreviewEndTicks();
			global::UnityEngine.Rect rect = notesPreviewRect.rect;
			long num = CalcTapPositionToTicks(tapPosition, previewStartTicks, previewEndTicks, new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			}, quantize);
			global::UnityEngine.Rect rect2 = notesPreviewRect.rect;
			int num2 = CalcTapPositionToLane(tapPosition, new global::UnityEngine.Vector2
			{
				x = rect2.width,
				y = rect2.height
			});
			global::UnityEngine.Rect rect3 = notesPreviewRect.rect;
			long num3 = CalcTapPositionToTicks(tapPosition2, previewStartTicks, previewEndTicks, new global::UnityEngine.Vector2
			{
				x = rect3.width,
				y = rect3.height
			}, quantize);
			global::UnityEngine.Rect rect4 = notesPreviewRect.rect;
			int num4 = CalcTapPositionToLane(tapPosition2, new global::UnityEngine.Vector2
			{
				x = rect4.width,
				y = rect4.height
			});
			int laneCountMinus = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
			(long, int, long, int) result = default;
			long num5 = (long)((ulong)timelineFocusDiff >> 63 << 63) >> 63;
			result = (((num <= num3) ? num : num3) - (timelineFocusDiff & ~num5), (((num2 >= 0) ? ((num2 <= laneCountMinus) ? num2 : laneCountMinus) : 0) > ((num4 >= 0) ? ((num4 <= laneCountMinus) ? num4 : laneCountMinus) : 0)) ? ((num4 >= 0) ? ((num4 <= laneCountMinus) ? num4 : laneCountMinus) : 0) : ((num2 >= 0) ? ((num2 <= laneCountMinus) ? num2 : laneCountMinus) : 0), ((num <= num3) ? num3 : num) - (timelineFocusDiff & num5), (((num2 >= 0) ? ((num2 <= laneCountMinus) ? num2 : laneCountMinus) : 0) > ((num4 >= 0) ? ((num4 <= laneCountMinus) ? num4 : laneCountMinus) : 0)) ? ((num2 >= 0) ? ((num2 <= laneCountMinus) ? num2 : laneCountMinus) : 0) : ((num4 >= 0) ? ((num4 <= laneCountMinus) ? num4 : laneCountMinus) : 0));
			return result;
		}

		public static long CalcPressTicks(global::UnityEngine.EventSystems.PointerEventData pointerEventData, global::UnityEngine.RectTransform notesViewRectTransform)
		{
			global::UnityEngine.Vector2 tapPosition = CalcLocalPoint(pointerEventData, pointerEventData.pressPosition, notesViewRectTransform);
			long previewStartTicks = GetPreviewStartTicks();
			long previewEndTicks = GetPreviewEndTicks();
			global::UnityEngine.Rect rect = notesViewRectTransform.rect;
			return CalcTapPositionToTicks(tapPosition, previewStartTicks, previewEndTicks, new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			});
		}

		public static long FindMinTick(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventDataList)
		{
			long num4;
			if (noteList.Count >= 1)
			{
				int num = 0;
				long num2 = long.MaxValue;
				long ticks;
				while (true)
				{
					ticks = noteList[num].ticks;
					if (num + 1 >= noteList.Count)
					{
						break;
					}
					int num3 = num + 1;
					num2 = ((ticks >= num2) ? num2 : ticks);
					num = num3;
				}
				num4 = ((ticks >= num2) ? num2 : ticks);
			}
			else
			{
				num4 = long.MaxValue;
			}
			if (eventDataList.Count >= 1)
			{
				int num5 = 0;
				long ticks2;
				while (true)
				{
					ticks2 = eventDataList[num5].ticks;
					if (num5 + 1 >= eventDataList.Count)
					{
						break;
					}
					int num6 = num5 + 1;
					num4 = ((ticks2 >= num4) ? num4 : ticks2);
					num5 = num6;
				}
				return (ticks2 >= num4) ? num4 : ticks2;
			}
			return num4;
		}

		public static long FindMaxTick(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventDataList)
		{
			long num4;
			if (noteList.Count >= 1)
			{
				int num = 0;
				long num2 = long.MinValue;
				long ticks;
				while (true)
				{
					ticks = noteList[num].ticks;
					if (num + 1 >= noteList.Count)
					{
						break;
					}
					int num3 = num + 1;
					num2 = ((ticks <= num2) ? num2 : ticks);
					num = num3;
				}
				num4 = ((ticks <= num2) ? num2 : ticks);
			}
			else
			{
				num4 = long.MinValue;
			}
			if (eventDataList.Count >= 1)
			{
				int num5 = 0;
				long ticks2;
				while (true)
				{
					ticks2 = eventDataList[num5].ticks;
					if (num5 + 1 >= eventDataList.Count)
					{
						break;
					}
					int num6 = num5 + 1;
					num4 = ((ticks2 <= num4) ? num4 : ticks2);
					num5 = num6;
				}
				return (ticks2 <= num4) ? num4 : ticks2;
			}
			return num4;
		}

		public static (long ticks, int lane) CalcPressTicksAndLane(global::UnityEngine.EventSystems.PointerEventData pointerEventData, global::UnityEngine.RectTransform notesPreviewRect)
		{
			global::UnityEngine.Vector2 tapPosition = CalcLocalPoint(pointerEventData, pointerEventData.pressPosition, notesPreviewRect);
			long previewStartTicks = GetPreviewStartTicks();
			long previewEndTicks = GetPreviewEndTicks();
			global::UnityEngine.Rect rect = notesPreviewRect.rect;
			long item = CalcTapPositionToTicks(tapPosition, previewStartTicks, previewEndTicks, new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			});
			global::UnityEngine.Rect rect2 = notesPreviewRect.rect;
			int item2 = CalcTapPositionToLane(tapPosition, new global::UnityEngine.Vector2
			{
				x = rect2.width,
				y = rect2.height
			});
			(long, int) tuple = default;
			return (ticks: item, lane: item2);
		}

		public static float CalcMusicScoreEventPreviewPositionX(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData data, global::UnityEngine.Vector2 parentSizeDelta)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType = data.eventType;
			return parentSizeDelta.x * global::System.BitConverter.Int32BitsToSingle(((uint)eventType <= 3u) ? (eventType switch
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM => -1090519040, 
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed => -1098907648, 
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.SeVolume => 1048576000, 
				_ => 0, 
			}) : 1056964608);
		}

		public static long CalculateSnapQuantizedTicks(long deltaTicks, long baseTicks)
		{
			return QuantizeTicksInBar(baseTicks + deltaTicks, (int)(GetQuantizeTicks() & 0xFFFFFFFFL));
		}

		private static long GetTimelineFocusDiff()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetTimelineFocusDiffEvent, long>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetTimelineFocusDiffEvent());
		}

		public static float CalcScrollDiffTicksToPreviewY(global::UnityEngine.RectTransform notesPreviewRect)
		{
			long timelineFocusDiff = GetTimelineFocusDiff();
			if (timelineFocusDiff != 0L)
			{
				long showTicksRange = GetShowTicksRange();
				global::UnityEngine.Rect rect = notesPreviewRect.rect;
				return (float)timelineFocusDiff / (float)showTicksRange * rect.height;
			}
			return 0f;
		}

		public static ToolType GetSelectedToolType()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedToolTypeEvent, ToolType>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedToolTypeEvent());
		}

		public static bool IsEditRestricted()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent());
		}

		public static void AddEditedTick(long ticks)
		{
			_recentlyEditedTicks.Add(ticks);
		}

		public static void AddEditedTicks(global::System.Collections.Generic.IEnumerable<long> ticks)
		{
			if (ticks == null)
			{
				return;
			}
			foreach (long tick in ticks)
			{
				bool flag = _recentlyEditedTicks.Add(tick);
			}
		}

		public static global::System.Collections.Generic.IEnumerable<long> GetRecentlyEditedTicks()
		{
			long[] result;
			if (_recentlyEditedTicks.Count != 0)
			{
				result = _recentlyEditedTicks.ToArray();
				_recentlyEditedTicks.Clear();
			}
			else
			{
				result = null;
			}
			return result;
		}

		public static global::System.Collections.Generic.IEnumerable<long> GetRecentlyEditedTicksSnapshot()
		{
			if (_recentlyEditedTicks.Count != 0)
			{
				return _recentlyEditedTicks.ToArray();
			}
			return global::System.Array.Empty<long>();
		}

		public static void SortAndUniqueInPlace(global::System.Collections.Generic.List<long> list)
		{
			if (list == null || list.Count == 0)
			{
				return;
			}
			list.Sort();
			if (list.Count < 1)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			int count;
			while (true)
			{
				if (num == 0 || list[num2] != list[num + -1])
				{
					list[num] = list[num2];
					num++;
				}
				count = list.Count;
				if (num2 + 1 >= count)
				{
					break;
				}
				num2++;
			}
			if (count > num)
			{
				list.RemoveRange(num, count - num);
			}
		}

		public static bool IsSameNoteGroup(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> notes, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, out NoteGroupType groupType)
		{
			return NoteGroupUtility.IsSameNoteGroup(notes, noteIdCache, out groupType);
		}

		public static bool IsSameNoteGroup(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] notes, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, out NoteGroupType groupType)
		{
			return NoteGroupUtility.IsSameNoteGroup(notes, noteIdCache, out groupType);
		}

		public static float CalculateNoteYScale(float currentMusicScoreScale)
		{
			float noteYScaleStartThreshold = MusicScoreMakerSettingsManager.NoteYScaleStartThreshold;
			float noteYScaleEndThreshold = MusicScoreMakerSettingsManager.NoteYScaleEndThreshold;
			float num = MusicScoreMakerSettingsManager.NoteYScaleMin;
			if (noteYScaleStartThreshold > currentMusicScoreScale)
			{
				num = 1f;
			}
			else if (!(noteYScaleEndThreshold <= currentMusicScoreScale))
			{
				float num2 = num + -1f;
				float num8;
				if (!((currentMusicScoreScale - noteYScaleStartThreshold) / (noteYScaleEndThreshold - noteYScaleStartThreshold) < 0f))
				{
					float num3 = (currentMusicScoreScale - noteYScaleStartThreshold) / (noteYScaleEndThreshold - noteYScaleStartThreshold);
					float num4 = 1f;
					float num5 = num3;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				num = num2 * num8 + 1f;
			}
			return num;
		}

		public static bool IsGuideCategory(global::Sekai.Live.NoteCategory category)
		{
			return (uint)(category + -9) < 3u;
		}

		public static bool IsExcludedFromChangeRateCheck(global::Sekai.Live.NoteCategory category)
		{
			if ((uint)(category + -9) >= 3u && (uint)(category + -2) <= 12u)
			{
				return ((7169u >> (int)(category + -2)) & 1) != 0;
			}
			return (uint)(category + -9) < 3u;
		}

		public static bool IsNoteCategoryWithoutSe(global::Sekai.Live.NoteCategory category)
		{
			return (category == global::Sekai.Live.NoteCategory.Hidden) | ((uint)(category + -9) < 3u);
		}

		public static bool ShouldFlipNoteIcon(global::Sekai.Live.NoteCategory noteCategory, global::Sekai.Live.NoteDirection noteDirection)
		{
			return noteCategory == global::Sekai.Live.NoteCategory.Flick && noteDirection == global::Sekai.Live.NoteDirection.Right;
		}

		public static string GetNoteTypeIconSpriteName(global::Sekai.Live.NoteCategory noteCategory, global::Sekai.Live.NoteDirection noteDirection, global::Sekai.Live.NoteType noteType, global::Sekai.Live.NoteLineType noteLineType, NoteGroupType groupType, global::Sekai.MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.ButtonType buttonType)
		{
			string text2;
			string text;
			switch (noteLineType)
			{
			case global::Sekai.Live.NoteLineType.EaseOut:
				text = "_line_easeout";
				text2 = "_easeout";
				break;
			default:
				text = "_line_linear";
				text2 = "_linear";
				break;
			case global::Sekai.Live.NoteLineType.EaseIn:
				text = "_line_easein";
				text2 = "_easein";
				break;
			}
			string text4;
			if ((uint)noteCategory > 14u)
			{
				text4 = "notes_icon_normal";
				return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
			}
			string text3;
			switch (noteCategory)
			{
			case global::Sekai.Live.NoteCategory.Hidden:
				return "notes_icon_clear_among" + text + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
			case global::Sekai.Live.NoteCategory.Combo:
			case global::Sekai.Live.NoteCategory.Skip:
				break;
			case global::Sekai.Live.NoteCategory.GuideHidden:
				text3 = "notes_icon_guide_among";
				text2 = text;
				goto IL_048e;
			case global::Sekai.Live.NoteCategory.GuideEnd:
				text4 = "notes_icon_guide";
				return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
			case global::Sekai.Live.NoteCategory.Guide:
				if (groupType == NoteGroupType.Unknown)
				{
					return "notes_icon_guide" + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
				}
				text3 = "notes_icon_guide";
				goto IL_048e;
			case global::Sekai.Live.NoteCategory.FrictionFlick:
				text = noteDirection switch
				{
					global::Sekai.Live.NoteDirection.Left => "_l", 
					global::Sekai.Live.NoteDirection.Right => "_r", 
					_ => "", 
				};
				text3 = "notes_icon_tracefrick";
				text2 = text;
				goto IL_048e;
			case global::Sekai.Live.NoteCategory.FrictionHideLong:
				if (groupType != NoteGroupType.Unknown)
				{
					return "notes_icon_clear" + text + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
				}
				return "notes_icon_clear" + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
			case global::Sekai.Live.NoteCategory.FrictionLong:
				if (groupType == NoteGroupType.Unknown)
				{
					text4 = "notes_icon_tracelong_line_linear";
					return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
				}
				text3 = "notes_icon_tracelong";
				text2 = text;
				goto IL_048e;
			case global::Sekai.Live.NoteCategory.FrictionHide:
				if ((uint)groupType >> 1 << 1 != 4)
				{
					text4 = "notes_icon_trace";
					return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
				}
				return "notes_icon_clear";
			case global::Sekai.Live.NoteCategory.Friction:
				text4 = "notes_icon_trace";
				return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
			case global::Sekai.Live.NoteCategory.Flick:
				text4 = (((uint)(noteDirection + -1) > 1u) ? "notes_icon_frick" : "notes_icon_frick_l");
				return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
			case global::Sekai.Live.NoteCategory.Connection:
				text3 = "notes_icon_long_among";
				text2 = text;
				goto IL_048e;
			case global::Sekai.Live.NoteCategory.Long:
				if (groupType == NoteGroupType.Unknown)
				{
					text4 = "notes_icon_long";
					return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
				}
				if (groupType == NoteGroupType.LongEnd)
				{
					if (buttonType != global::Sekai.MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.ButtonType.Change)
					{
						if (buttonType == global::Sekai.MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.ButtonType.SetSelected)
						{
							text4 = "notes_icon_long";
							return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
						}
						text4 = "notes_icon_normal";
						return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
					}
					if (noteType != global::Sekai.Live.NoteType.Default)
					{
						return "notes_icon_normal_crtc";
					}
					return "notes_icon_long2";
				}
				if (groupType != NoteGroupType.LongStart)
				{
					text4 = "notes_icon_normal";
					return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
				}
				text3 = "notes_icon_long";
				text2 = text;
				goto IL_048e;
			default:
				text4 = "notes_icon_normal";
				return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
				IL_048e:
				return text3 + text2 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
			}
			text4 = "notes_icon_long_among";
			return text4 + ((noteType != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
		}

		public static bool CanCopySelectedNotes(global::System.Collections.Generic.List<int> selectedNoteIdList, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache)
		{
			if (selectedNoteIdList != null)
			{
				if (selectedNoteIdList.Count == 0)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
				int count = selectedNoteIdList.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						if (noteIdCache.TryGetValue(selectedNoteIdList[num], out var value) && (value.previousConnectionId != -1 || value.nextConnectionId != -1))
						{
							value.FindConnectedNotes(noteIdCache, list);
							if (list.Count >= 1)
							{
								int num2 = 0;
								while (true)
								{
									if (!selectedNoteIdList.Contains(list[num2].id))
									{
										return false;
									}
									if (num2 + 1 >= list.Count)
									{
										break;
									}
									num2++;
								}
							}
						}
						count = selectedNoteIdList.Count;
						if (num + 1 >= count)
						{
							break;
						}
						num++;
					}
					return count > 0;
				}
				return count > 0;
			}
			return false;
		}

		public static bool HasPartiallySelectedConnectedNotes(global::System.Collections.Generic.List<int> selectedNoteIdList, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache)
		{
			if (selectedNoteIdList != null)
			{
				if (selectedNoteIdList.Count == 0)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
				if (selectedNoteIdList.Count < 1)
				{
					return false;
				}
				int num = 0;
				while (true)
				{
					if (noteIdCache.TryGetValue(selectedNoteIdList[num], out var value) && (value.previousConnectionId != -1 || value.nextConnectionId != -1))
					{
						value.FindConnectedNotes(noteIdCache, list);
						if (list.Count >= 1)
						{
							int num2 = 0;
							while (true)
							{
								if (selectedNoteIdList.Contains(list[num2].id))
								{
									if (num2 + 1 >= list.Count)
									{
										break;
									}
									num2++;
									continue;
								}
								return true;
							}
						}
					}
					if (num + 1 >= selectedNoteIdList.Count)
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}

		public static bool ValidateLongNoteTicks(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> notes)
		{
			if (notes != null)
			{
				if (notes.Count < 2)
				{
					return true;
				}
				global::System.Collections.Generic.HashSet<long> hashSet = new global::System.Collections.Generic.HashSet<long>();
				if (notes.Count < 1)
				{
					return true;
				}
				int num = 0;
				while (true)
				{
					if (notes[num] != null)
					{
						if (hashSet.Contains(notes[num].ticks))
						{
							return false;
						}
						bool flag = hashSet.Add(notes[num].ticks);
					}
					if (num + 1 >= notes.Count)
					{
						break;
					}
					num++;
				}
				return true;
			}
			return true;
		}

		private static global::System.Collections.Generic.HashSet<int> GetParentLongNoteChainIds(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, int parentNoteId)
		{
			global::System.Collections.Generic.HashSet<int> hashSet;
			if (parentNoteId != -1)
			{
				bool flag = noteIdCache.TryGetValue(parentNoteId, out var value);
				if (value == null)
				{
					hashSet = null;
				}
				else
				{
					if (!flag)
					{
						return null;
					}
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
					value.FindConnectedNotes(noteIdCache, list);
					hashSet = new global::System.Collections.Generic.HashSet<int>();
					if (list.Count < 1)
					{
						return hashSet;
					}
					int num = 0;
					while (true)
					{
						bool flag2 = hashSet.Add(list[num].id);
						if (num + 1 >= list.Count)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				hashSet = null;
			}
			return hashSet;
		}

		public static bool CanPlaceNoteAtTicks(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, long ticks, int excludeNoteId = -1, int parentNoteId = -1)
		{
			if (data != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = data.NoteList;
				if (noteList == null)
				{
					return true;
				}
				global::System.Collections.Generic.HashSet<int> hashSet;
				if (parentNoteId != -1)
				{
					hashSet = GetParentLongNoteChainIds(data.GetNoteIdCacheOrRebuild(), parentNoteId);
					noteList = data.NoteList;
				}
				else
				{
					hashSet = null;
				}
				int num = 0;
				while (true)
				{
					if (num >= noteList.Count)
					{
						return true;
					}
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = noteList[num];
					if (musicScoreNoteBase != null && musicScoreNoteBase.id != excludeNoteId && musicScoreNoteBase.ticks == ticks)
					{
						bool isConnectedFirst = musicScoreNoteBase.IsConnectedFirst;
						if ((((musicScoreNoteBase.previousConnectionId != -1) ? (((musicScoreNoteBase.nextConnectionId == -1) ? 1 : 0) & 1) : 0) | (isConnectedFirst ? 1 : 0)) != 0)
						{
							if (hashSet == null)
							{
								break;
							}
							if (hashSet.Contains(musicScoreNoteBase.id))
							{
								return false;
							}
						}
					}
					noteList = data.NoteList;
					num++;
				}
				return false;
			}
			return true;
		}

		public static bool CanPlaceConnectionNoteAtTicks(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, long ticks, float lane, int parentNoteId = -1)
		{
			if (data != null)
			{
				if (data.NoteList == null)
				{
					return true;
				}
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = data.GetNoteIdCacheOrRebuild();
				global::System.Collections.Generic.HashSet<int> parentLongNoteChainIds = GetParentLongNoteChainIds(noteIdCacheOrRebuild, parentNoteId);
				int laneCountMinus = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = data.NoteList;
				int num = 0;
				long num2 = long.MinValue;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = null;
				long num3 = long.MaxValue;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = null;
				while (true)
				{
					if (num < noteList.Count)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = noteList[num];
						if (musicScoreNoteBase3 != null)
						{
							if (musicScoreNoteBase3.ticks == ticks)
							{
								if (parentLongNoteChainIds == null)
								{
									break;
								}
								if (parentLongNoteChainIds.Contains(musicScoreNoteBase3.id))
								{
									return false;
								}
							}
							else
							{
								int laneStart = musicScoreNoteBase3.laneStart;
								int laneEnd = musicScoreNoteBase3.laneEnd;
								int laneCountMinus2 = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
								int num4 = ((((laneEnd >= 0) ? ((laneEnd <= laneCountMinus2) ? laneEnd : laneCountMinus2) : 0) < ((laneStart >= 0) ? ((laneStart <= laneCountMinus2) ? laneStart : laneCountMinus2) : 0)) ? ((laneEnd >= 0) ? ((laneEnd <= laneCountMinus2) ? laneEnd : laneCountMinus2) : 0) : ((laneStart >= 0) ? ((laneStart <= laneCountMinus2) ? laneStart : laneCountMinus2) : 0));
								int num5;
								if (lane == float.PositiveInfinity)
								{
									num5 = int.MinValue;
								}
								else
								{
									num5 = ((lane == lane) ? ((!(lane < 2.1474836E+09f)) ? int.MaxValue : ((lane > -2.1474836E+09f) ? ((int)lane) : int.MinValue)) : 0);
								}
								int num6;
								if (laneCountMinus < num5 + 1)
								{
									num6 = laneCountMinus;
								}
								else
								{
									int num7;
									if (lane == float.PositiveInfinity)
									{
										num7 = int.MinValue;
									}
									else
									{
										num7 = ((lane == lane) ? ((!(lane < 2.1474836E+09f)) ? int.MaxValue : ((lane > -2.1474836E+09f) ? ((int)lane) : int.MinValue)) : 0);
									}
									num6 = num7 + 1;
								}
								if (num4 <= num6)
								{
									int num8 = ((((laneEnd >= 0) ? ((laneEnd <= laneCountMinus2) ? laneEnd : laneCountMinus2) : 0) < ((laneStart >= 0) ? ((laneStart <= laneCountMinus2) ? laneStart : laneCountMinus2) : 0)) ? ((laneStart >= 0) ? ((laneStart <= laneCountMinus2) ? laneStart : laneCountMinus2) : 0) : ((laneEnd >= 0) ? ((laneEnd <= laneCountMinus2) ? laneEnd : laneCountMinus2) : 0));
									int num9;
									if (lane == float.PositiveInfinity)
									{
										num9 = int.MinValue;
									}
									else
									{
										num9 = ((lane == lane) ? ((!(lane < 2.1474836E+09f)) ? int.MaxValue : ((lane > -2.1474836E+09f) ? ((int)lane) : int.MinValue)) : 0);
									}
									int num10 = num9 + -1;
									int num11;
									if (lane == float.PositiveInfinity)
									{
										num11 = int.MinValue;
									}
									else
									{
										num11 = ((lane == lane) ? ((!(lane < 2.1474836E+09f)) ? int.MaxValue : ((lane > -2.1474836E+09f) ? ((int)lane) : int.MinValue)) : 0);
									}
									if (num8 >= (num10 & ~((int)((uint)(num11 + -1) >> 31 << 31) >> 31)) && (musicScoreNoteBase3.previousConnectionId != -1 || musicScoreNoteBase3.nextConnectionId != -1))
									{
										musicScoreNoteBase3.FindConnectedNotes(noteIdCacheOrRebuild, list);
										if (list.Count >= 1)
										{
											int num12 = 0;
											global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase4;
											long ticks2;
											while (true)
											{
												musicScoreNoteBase4 = list[num12];
												ticks2 = musicScoreNoteBase4.ticks;
												if (num12 + 1 >= list.Count)
												{
													break;
												}
												int num13 = num12 + 1;
												long num14 = ((ticks2 >= ticks || ticks2 <= num2) ? num2 : ticks2);
												global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase5 = ((ticks2 >= ticks || ticks2 <= num2) ? musicScoreNoteBase : musicScoreNoteBase4);
												long num15 = ((ticks2 <= ticks || ticks2 >= num3) ? num3 : ticks2);
												musicScoreNoteBase2 = ((ticks2 <= ticks || ticks2 >= num3) ? musicScoreNoteBase2 : musicScoreNoteBase4);
												num3 = num15;
												musicScoreNoteBase = musicScoreNoteBase5;
												num2 = num14;
												num12 = num13;
											}
											long num16 = ((ticks2 >= ticks || ticks2 <= num2) ? num2 : ticks2);
											global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase6 = ((ticks2 >= ticks || ticks2 <= num2) ? musicScoreNoteBase : musicScoreNoteBase4);
											long num17 = ((ticks2 <= ticks || ticks2 >= num3) ? num3 : ticks2);
											musicScoreNoteBase2 = ((ticks2 <= ticks || ticks2 >= num3) ? musicScoreNoteBase2 : musicScoreNoteBase4);
											num3 = num17;
											musicScoreNoteBase = musicScoreNoteBase6;
											num2 = num16;
										}
									}
								}
							}
						}
						noteList = data.NoteList;
						num++;
						continue;
					}
					if (ticks - num2 <= 0L && musicScoreNoteBase != null)
					{
						return false;
					}
					return (num3 - ticks > 0L) | (musicScoreNoteBase2 == null);
				}
				return false;
			}
			return true;
		}

		public static void RequestTransitionToOutGame(global::Sekai.MenuScreenType screenType = global::Sekai.MenuScreenType.MusicScoreMakerTop)
		{
			global::Sekai.ScreenManager.Instance.FadeOut(0f, 0.25f, () =>
			{
				global::Sekai.OutGameController.BootData = new global::Sekai.OutGameBootData
				{
					BootScreenType = screenType
				};
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.OutGame);
			});
		}

		public static float RoundToDisplayedPercent(float rate)
		{
			return (float)global::System.Math.Round((double)rate * 100.0, 1, global::System.MidpointRounding.AwayFromZero);
		}

		public static bool IsChangeRateBelowThresholdByDisplay(float changeRate, float threshold)
		{
			return RoundToDisplayedPercent(changeRate) < RoundToDisplayedPercent(threshold);
		}

		public static global::Sekai.MusicCategory ConvertLiveModeTypeToMusicCategory(global::Sekai.LiveSettingData.LiveModeType liveModeType)
		{
			if ((uint)liveModeType <= 4u)
			{
				return liveModeType switch
				{
					global::Sekai.LiveSettingData.LiveModeType.High3D => global::Sekai.MusicCategory.mv, 
					global::Sekai.LiveSettingData.LiveModeType.Default3D => global::Sekai.MusicCategory.mv, 
					global::Sekai.LiveSettingData.LiveModeType.Mode2D => global::Sekai.MusicCategory.mv_2d, 
					global::Sekai.LiveSettingData.LiveModeType.Low => global::Sekai.MusicCategory.none, 
					_ => global::Sekai.MusicCategory.original, 
				};
			}
			return global::Sekai.MusicCategory.none;
		}
	}
}
