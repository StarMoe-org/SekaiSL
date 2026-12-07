using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using CP.Easing;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai.Live
{
	public static class LiveConfig
	{
		public struct NoteTypeJudgeData
		{
			public int MissMesh;

			public global::System.Collections.Generic.Dictionary<global::Sekai.JudgeFrameType, global::Sekai.Live.JudgeTimeData> JudgeTimes;

			public float JudgeTimeBefore;

			public float JudgeTimeAfter;
		}

		public const float DefaultNoteSpeed = 6f;

		public const int MinNoteSpeed = 1;

		public const int MaxNoteSpeed = 12;

		public const float DefaultNoteTiming = 0f;

		public const int MinNoteTiming = -20;

		public const int MaxNoteTiming = 20;

		public const int MaxNoteShowRate = 100;

		public const int MinNoteShowRate = 0;

		public static readonly float[][] VariationValues;

		public const int MinBrightness = 50;

		public const int MaxBrightness = 100;

		public const float VariationBrightness = 10f;

		public const int MinLaneAlpha = 0;

		public const int MaxLaneAlpha = 100;

		public const float VariationLaneAlpha = 10f;

		public const string PercentageFormat = "%";

		public static readonly float ContinueNoDamageTime;

		public static readonly int MaxSkillCount;

		public static readonly int Life;

		public static readonly float JustPerfectJudgeTime;

		public static readonly float JustPerfectJudgeTimeHalf;

		public static readonly float JudgeTime;

		public static readonly int LotteryPraiseCount;

		public static readonly float PraiseComboRate;

		public static readonly float PraiseScoreFactor;

		public static readonly float LotteryIntervalFactor;

		public static readonly global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResult, int> Damages;

		public static readonly string ConfigBundleNamePath;

		public static string NoteBundleName;

		public static string NoteSeName;

		public static string EffectBundleName;

		public static string NotePreviewBundleName;

		public static readonly string NotePreviewDialogBundleName;

		public static string NoteSeViewName;

		public static readonly string ResultBundleName;

		public static readonly string CutinBundleName;

		public static string FeverBundleName;

		public static readonly string SkillBundleName;

		public static float LongNoteAlpha;

		public static float GuideAlpha;

		public static readonly string[] TimelineBundleNames;

		public static readonly global::UnityEngine.Vector2 SpawnPosition;

		public static readonly global::UnityEngine.Vector2[] JudgmentPositions;

		public static readonly float widthX;

		public static NoteTypeJudgeData noteTypeJudgeData;

		public static float MinNoteSpeedTime { get; set; }

		public static float MaxNoteSpeedTime { get; set; }

		public static float CacheSpeedTime { get; set; }

		public static float CacheTimingTime { get; set; }

		public static float NoteSpeedOffset { get; set; }

		public static float NoteSpeedCoefficient { get; set; }

		public static string GetNoteBundleName(int index)
		{
			return $"live/note/custom{index + 1:00}";
		}

		public static string GetNotePreviewBundleName(int index)
		{
			return $"live/note_preview/custom{index + 1:00}";
		}

		public static string GetNoteSeName(int index)
		{
			return $"custom{index + 1:00}";
		}

		public static string GetNoteSeViewName(int index)
		{
			return string.Format("{0}{1:00}", global::Sekai.WordingManager.Get("WORD_SOUND"), index + 1);
		}

		public static string GetEffectBundleName(int index)
		{
			return $"effect_asset/live/tap_effect/{index}";
		}

		public static string GetFeverBundleName(int index)
		{
			return $"effect_asset/live/fever/{index}";
		}

		public static void SetNoteSkinAssetBundleName(int index)
		{
			NoteBundleName = GetNoteBundleName(index);
			NotePreviewBundleName = GetNotePreviewBundleName(index);
		}

		public static void SetNoteSeName(int index)
		{
			NoteSeViewName = GetNoteSeViewName(index);
			NoteSeName = GetNoteSeName(index);
		}

		public static void SetNoteEffectName(int index)
		{
			EffectBundleName = GetEffectBundleName(index);
		}

		public static void SetFeverEffectName(int index)
		{
			FeverBundleName = GetFeverBundleName(index);
		}

		public static void LoadMasterConfig()
		{
			noteTypeJudgeData = default;
			if ((noteTypeJudgeData.MissMesh = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("notes_slide_miss_mesh")) <= 0)
			{
				noteTypeJudgeData.MissMesh = 2;
			}
			global::Sekai.JudgeFrameType[] array = global::System.Enum.GetValues(typeof(global::Sekai.JudgeFrameType)) as global::Sekai.JudgeFrameType[];
			if (array.Length < 1)
			{
				return;
			}
			JudgeTimeData judgeTimeData = default;
			long num = 0L;
			while (true)
			{
				global::Sekai.JudgeFrameType judgeFrameType = array[(nint)num];
				global::Sekai.MasterIngameJudgeFrame masterIngameJudgeFrame = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterIngameJudgeFrame(judgeFrameType);
				if (masterIngameJudgeFrame != null)
				{
					if (noteTypeJudgeData.JudgeTimes == null)
					{
						noteTypeJudgeData.JudgeTimes = new global::System.Collections.Generic.Dictionary<global::Sekai.JudgeFrameType, global::Sekai.Live.JudgeTimeData>();
						noteTypeJudgeData.JudgeTimeBefore = masterIngameJudgeFrame.BadBeforeJudgeTime;
						noteTypeJudgeData.JudgeTimeAfter = -masterIngameJudgeFrame.BadAfterJudgeTime;
					}
					judgeTimeData = new JudgeTimeData(masterIngameJudgeFrame);
					noteTypeJudgeData.JudgeTimes.Add(judgeFrameType, judgeTimeData);
					UpdateJudgeTimeBeforeAndAfter(judgeTimeData);
				}
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		private static void UpdateJudgeTimeBeforeAndAfter(JudgeTimeData judgeTimeData)
		{
			float judgeTimeBefore = noteTypeJudgeData.JudgeTimeBefore;
			if (judgeTimeData.BadBeforeJudgeTime > judgeTimeBefore)
			{
				noteTypeJudgeData.JudgeTimeBefore = judgeTimeData.BadBeforeJudgeTime;
			}
			float judgeTimeAfter = noteTypeJudgeData.JudgeTimeAfter;
			if (judgeTimeData.BadAfterJudgeTime > judgeTimeAfter)
			{
				noteTypeJudgeData.JudgeTimeAfter = judgeTimeData.BadAfterJudgeTime;
			}
		}

		public static void LoadOptionData()
		{
			global::Sekai.LiveSettingData liveSettingData = global::Sekai.LiveSettingData.LoadFromStorage();
			LongNoteAlpha = liveSettingData.GetNoteAlpha();
			GuideAlpha = liveSettingData.GetGuideAlpha();
			SetNoteSkinAssetBundleName(liveSettingData.NoteSkinIndex);
			SetNoteSeName(liveSettingData.NoteSeIndex);
			SetNoteEffectName(liveSettingData.NoteEffect);
			SetFeverEffectName(liveSettingData.FeverEffectTypeIndex);
		}

		public static float GetNoteDisplayOffsetTime(float noteSpeed)
		{
			if (CacheSpeedTime <= 0f)
			{
				float num = noteSpeed + -1f;
				float num2 = 0f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				float value;
				if (!(((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))))) / 11f < 0f))
				{
					float num6 = noteSpeed + -1f;
					float num7 = 0f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					float num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8)))))) / 11f;
					float num12 = 1f;
					float num13 = num11;
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					value = 1f - ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
				}
				else
				{
					value = 1f;
				}
				float num16 = global::ReSekai.Decompiler.NativeImports.powf(value, 1.31f);
				float num22;
				if (!(1f - num16 < 0f))
				{
					float num17 = 1f - num16;
					float num18 = 1f;
					float num19 = num17;
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
					uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19)))))) * -3.65f + 4f;
				}
				else
				{
					num22 = 4f;
				}
				CacheSpeedTime = num22;
			}
			return CacheSpeedTime;
		}

		public static float CalcFrameToTime(float frame)
		{
			return frame * (1f / 60f);
		}

		public static ScreenConfig.ScreenSize GetRenderTextureSize(global::Sekai.MVQualityType qualityType, global::Sekai.LivePlayMode playMode = global::Sekai.LivePlayMode.MusicVideo)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ScreenConfig).TypeHandle);
			ScreenConfig.ScreenSize screenSize;
			ScreenConfig.ScreenSize screenSize2;
			if (playMode == global::Sekai.LivePlayMode.MusicVideo)
			{
				screenSize = ScreenConfig.LowDPISize;
				screenSize2 = ScreenConfig.HighDPISize;
			}
			else
			{
				screenSize = ScreenConfig.LowDPISizeForIngame3DMV;
				screenSize2 = ScreenConfig.HighDPISizeForIngame3DMV;
			}
			return (qualityType != global::Sekai.MVQualityType.High) ? screenSize : screenSize2;
		}

		public static bool IsLongEndJudgeTime(float offsetTime)
		{
			if (!(-noteTypeJudgeData.JudgeTimeAfter > offsetTime))
			{
				if (noteTypeJudgeData.JudgeTimeBefore < offsetTime)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public static float GetNoteViewProgress(float progress)
		{
			float num = 2f;
			uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(progress);
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			float num4 = global::ReSekai.Decompiler.NativeImports.powf(1.06f, (((progress == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(progress < num)) ? num : progress)))))) + -1f) * 45f);
			if ((uint)(global::System.BitConverter.SingleToInt32Bits((!(num4 > 0.04f)) ? 0f : num4) & 0x7FFFFFFF) <= 2139095040u)
			{
				return ((global::System.BitConverter.SingleToInt32Bits((!(num4 > 0.04f)) ? 0f : num4) & 0x7FFFFFFF) == 2139095040) ? 2f : ((!(num4 > 0.04f)) ? 0f : num4);
			}
			return 0f;
		}

		public static float GetNoteLineParentProgress(float time, INote startNote, INote endNote)
		{
			MusicScoreInfo musicScoreInfo = endNote.MusicScoreInfo;
			MusicScoreInfo musicScoreInfo2 = endNote.MusicScoreInfo;
			MusicScoreInfo musicScoreInfo3 = startNote.MusicScoreInfo;
			if (startNote.LineType == NoteLineType.EaseIn)
			{
				float t;
				if (!((musicScoreInfo.time - time) / (musicScoreInfo2.time - musicScoreInfo3.time) < 0f))
				{
					float num = (musicScoreInfo.time - time) / (musicScoreInfo2.time - musicScoreInfo3.time);
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					t = 1f - ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					t = 1f;
				}
				return global::CP.Easing.Quad.EaseIn(t);
			}
			if (startNote.LineType != NoteLineType.EaseOut)
			{
				float result;
				if (!((musicScoreInfo.time - time) / (musicScoreInfo2.time - musicScoreInfo3.time) < 0f))
				{
					float num6 = (musicScoreInfo.time - time) / (musicScoreInfo2.time - musicScoreInfo3.time);
					float num7 = 1f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					result = 1f - ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
				}
				else
				{
					result = 1f;
				}
				return result;
			}
			float t2;
			if (!((musicScoreInfo.time - time) / (musicScoreInfo2.time - musicScoreInfo3.time) < 0f))
			{
				float num11 = (musicScoreInfo.time - time) / (musicScoreInfo2.time - musicScoreInfo3.time);
				float num12 = 1f;
				float num13 = num11;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				t2 = 1f - ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
			}
			else
			{
				t2 = 1f;
			}
			return global::CP.Easing.Quad.EaseOut(t2);
		}

		public static float GetNoteLineCenterProgress(float t, INote startNote)
		{
			return startNote.LineType switch
			{
				NoteLineType.EaseIn => global::CP.Easing.Quad.EaseIn(t), 
				NoteLineType.EaseOut => global::CP.Easing.Quad.EaseOut(t), 
				_ => t, 
			};
		}

		public static (NoteResult result, NoteResultDescription description) CalculateDefaultNoteResult(INote note, float time)
		{
			MusicScoreInfo musicScoreInfo = note.MusicScoreInfo;
			global::Sekai.SLPlayer.SLTiming.Offer(note, musicScoreInfo.time - time, global::Sekai.SLPlayer.SLTiming.Tap); // SekaiSL: for the 统计 tab
			return GetJudgeResultInternal(musicScoreInfo.time - time, (note.Type == NoteType.Default) ? global::Sekai.JudgeFrameType.Normal : global::Sekai.JudgeFrameType.Normal_Critical, true);
		}

		public static (NoteResult result, NoteResultDescription description) CalculateLongStartNoteResult(INote note, float time)
		{
			MusicScoreInfo musicScoreInfo = note.MusicScoreInfo;
			global::Sekai.SLPlayer.SLTiming.Offer(note, musicScoreInfo.time - time, global::Sekai.SLPlayer.SLTiming.HoldStart); // SekaiSL: for the 统计 tab
			return GetJudgeResultInternal(musicScoreInfo.time - time, (note.Type != NoteType.Default) ? global::Sekai.JudgeFrameType.Long_Critical : global::Sekai.JudgeFrameType.Long, true);
		}

		public static (NoteResult result, NoteResultDescription description) CalculateLongEndNoteResult(INote note, float time)
		{
			MusicScoreInfo musicScoreInfo = note.MusicScoreInfo;
			global::Sekai.SLPlayer.SLTiming.Offer(note, musicScoreInfo.time - time, global::Sekai.SLPlayer.SLTiming.HoldEnd); // SekaiSL: for the 统计 tab
			return GetJudgeResultInternal(musicScoreInfo.time - time, (note.Type != NoteType.Default) ? global::Sekai.JudgeFrameType.Long_End_Critical : global::Sekai.JudgeFrameType.Long_End, true);
		}

		public static (NoteResult result, NoteResultDescription description) CalculateFlickNoteResult(INote note, float time, bool isDirection)
		{
			MusicScoreInfo musicScoreInfo = note.MusicScoreInfo;
			global::Sekai.SLPlayer.SLTiming.Offer(note, musicScoreInfo.time - time, global::Sekai.SLPlayer.SLTiming.Flick); // SekaiSL: for the 统计 tab
			return GetJudgeResultInternal(musicScoreInfo.time - time, (note.Type != NoteType.Default) ? global::Sekai.JudgeFrameType.Flick_Critical : global::Sekai.JudgeFrameType.Flick, isDirection);
		}

		public static (NoteResult result, NoteResultDescription description) CalculateLongEndFlickNoteResult(INote note, float time, bool isDirection)
		{
			MusicScoreInfo musicScoreInfo = note.MusicScoreInfo;
			global::Sekai.SLPlayer.SLTiming.Offer(note, musicScoreInfo.time - time, global::Sekai.SLPlayer.SLTiming.HoldEnd); // SekaiSL: for the 统计 tab
			return GetJudgeResultInternal(musicScoreInfo.time - time, (note.Type != NoteType.Default) ? global::Sekai.JudgeFrameType.Long_End_Flick_Critical : global::Sekai.JudgeFrameType.Long_End_Flick, isDirection);
		}

		public static (NoteResult result, NoteResultDescription description) CalculateFrictionFlickNoteResult(INote note, float time, bool isDirection)
		{
			MusicScoreInfo musicScoreInfo = note.MusicScoreInfo;
			global::Sekai.SLPlayer.SLTiming.Offer(note, musicScoreInfo.time - time, global::Sekai.SLPlayer.SLTiming.Flick); // SekaiSL: for the 统计 tab
			return GetJudgeResultInternal(musicScoreInfo.time - time, (note.Type != NoteType.Default) ? global::Sekai.JudgeFrameType.Friction_Flick_Critical : global::Sekai.JudgeFrameType.Friction_Flick, isDirection);
		}

		private static (NoteResult result, NoteResultDescription description) GetJudgeResultInternal(float offset, global::Sekai.JudgeFrameType judgeFrameType, bool isDirection)
		{
			JudgeTimeData judgeTimeData = noteTypeJudgeData.JudgeTimes[judgeFrameType];
			int item;
			NoteResultDescription item2;
			(NoteResult, NoteResultDescription) tuple;
			if (isDirection)
			{
				if (-JustPerfectJudgeTimeHalf <= offset && JustPerfectJudgeTimeHalf >= offset)
				{
					item = 8;
					item2 = GetNoteResultDescription(offset);
				}
				else
				{
					if (!(judgeTimeData.PerfectBeforeJudgeTime >= offset) || !(-judgeTimeData.PerfectAfterJudgeTime <= offset))
					{
						goto IL_00fd;
					}
					item = 7;
					item2 = GetNoteResultDescription(offset);
				}
				tuple = default;
				return (result: (NoteResult)item, description: item2);
			}
			IL_00fd:
			if (judgeTimeData.PerfectBeforeJudgeTime >= offset && -judgeTimeData.PerfectAfterJudgeTime <= offset)
			{
				item = 6;
				item2 = NoteResultDescription.FlickMiss;
			}
			else if (judgeTimeData.GreatBeforeJudgeTime >= offset && -judgeTimeData.GreatAfterJudgeTime <= offset)
			{
				item = 6;
				item2 = GetNoteResultDescription(offset);
			}
			else if (judgeTimeData.GoodBeforeJudgeTime >= offset && -judgeTimeData.GoodAfterJudgeTime <= offset)
			{
				item = 5;
				item2 = GetNoteResultDescription(offset);
			}
			else
			{
				item = ((!(-judgeTimeData.BadAfterJudgeTime <= offset) || !(judgeTimeData.BadBeforeJudgeTime >= offset)) ? 1 : 3);
				item2 = GetNoteResultDescription(offset);
			}
			tuple = default;
			return (result: (NoteResult)item, description: item2);
		}

		public static (NoteResult result, NoteResultDescription description) GetPreviewJudgeResult(float viewTime)
		{
			return GetJudgeResultInternal(viewTime, global::Sekai.JudgeFrameType.Normal, isDirection: true);
		}

		private static NoteResultDescription GetNoteResultDescription(float judgeOffsetTime)
		{
			if (-JustPerfectJudgeTimeHalf <= judgeOffsetTime && JustPerfectJudgeTimeHalf >= judgeOffsetTime)
			{
				return NoteResultDescription.Just;
			}
			if (JustPerfectJudgeTimeHalf < judgeOffsetTime)
			{
				return NoteResultDescription.Fast;
			}
			if (-JustPerfectJudgeTimeHalf > judgeOffsetTime)
			{
				return NoteResultDescription.Late;
			}
			return NoteResultDescription.None;
		}

		static LiveConfig()
		{
			float[][] array = new float[4][]
			{
				new float[3] { 1f, 0.1f, 0.01f },
				null,
				null,
				null
			};
			float[] array2 = new float[2];
			int num = array2.Length;
			array2[0] = 1f;
			array2[1] = 0.1f;
			array[1] = array2;
			float[] array3 = new float[2];
			int num2 = array3.Length;
			array3[0] = 10f;
			array3[1] = 1f;
			array[2] = array3;
			float[] array4 = new float[2];
			int num3 = array4.Length;
			array4[0] = 0.1f;
			array4[1] = 0.01f;
			array[3] = array4;
			VariationValues = array;
			MaxSkillCount = 6;
			Life = 1000;
			ContinueNoDamageTime = 1f;
			JudgeTime = 0.125f;
			LotteryPraiseCount = 5;
			JustPerfectJudgeTime = 1f / 60f;
			JustPerfectJudgeTimeHalf = 1f / 120f;
			PraiseComboRate = 0.1f;
			PraiseScoreFactor = 0.015f;
			LotteryIntervalFactor = 1f / 7f;
			MinNoteSpeedTime = 4f;
			MaxNoteSpeedTime = 0.3f;
			CacheSpeedTime = 0f;
			CacheTimingTime = 0f;
			NoteSpeedOffset = 0.04f;
			NoteSpeedCoefficient = 0.22f;
			Damages = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteResult, int>
			{
				{
					NoteResult.Bad,
					60
				},
				{
					NoteResult.Miss,
					100
				}
			};
			ConfigBundleNamePath = "Live/Config/LiveBundleBuildData";
			NoteBundleName = string.Format("live/note/{0}", "custom01");
			NoteSeName = "custom01";
			EffectBundleName = "effect_asset/live/tap_effect/0";
			NotePreviewBundleName = string.Format("live/note_preview/{0}", "custom01");
			NotePreviewDialogBundleName = "live/note_preview/dialog";
			NoteSeViewName = "custom01";
			ResultBundleName = string.Format("effect_asset/live/result/{0}", "default");
			CutinBundleName = string.Format("effect_asset/live/cutin/{0}", "default");
			FeverBundleName = "effect_asset/live/fever/0";
			SkillBundleName = string.Format("effect_asset/live/skill/{0}", "default");
			LongNoteAlpha = 1f;
			GuideAlpha = 0.6f;
			TimelineBundleNames = new string[6] { "camera", "character", "effect", "light", "stage", "penlight" };
			SpawnPosition = new global::UnityEngine.Vector2
			{
				y = 5.46f
			};
			global::UnityEngine.Vector2[] array5 = new global::UnityEngine.Vector2[12];
			int num4 = array5.Length;
			array5[0] = new global::UnityEngine.Vector2
			{
				x = -6.545f,
				y = -2.96f
			};
			if (num4 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array5[1] = new global::UnityEngine.Vector2
			{
				x = -5.3550005f,
				y = -2.96f
			};
			array5[2] = new global::UnityEngine.Vector2
			{
				x = -4.165f,
				y = -2.96f
			};
			if (num4 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array5[3] = new global::UnityEngine.Vector2
			{
				x = -2.9750001f,
				y = -2.96f
			};
			array5[4] = new global::UnityEngine.Vector2
			{
				x = -1.7850001f,
				y = -2.96f
			};
			if (num4 == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array5[5] = new global::UnityEngine.Vector2
			{
				x = -0.595f,
				y = -2.96f
			};
			array5[6] = new global::UnityEngine.Vector2
			{
				x = 0.595f,
				y = -2.96f
			};
			if (num4 == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array5[7] = new global::UnityEngine.Vector2
			{
				x = 1.7850001f,
				y = -2.96f
			};
			array5[8] = new global::UnityEngine.Vector2
			{
				x = 2.9750001f,
				y = -2.96f
			};
			if (num4 == 9)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array5[9] = new global::UnityEngine.Vector2
			{
				x = 4.165f,
				y = -2.96f
			};
			array5[10] = new global::UnityEngine.Vector2
			{
				x = 5.3550005f,
				y = -2.96f
			};
			if (num4 == 11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array5[11] = new global::UnityEngine.Vector2
			{
				x = 6.545f,
				y = -2.96f
			};
			JudgmentPositions = array5;
			widthX = 1.19f;
		}
	}
}
