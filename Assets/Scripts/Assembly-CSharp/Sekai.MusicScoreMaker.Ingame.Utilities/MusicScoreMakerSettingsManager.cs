using System;
using CP;
using Sekai.Live;

using Sekai.MusicScoreMaker.Ingame.Models;

namespace Sekai.MusicScoreMaker.Ingame.Utilities
{
	public static class MusicScoreMakerSettingsManager
	{
		private static bool _lastSavedEnableInvalidPlacementCheck;

		private static global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData _settingData;

		public static float ZoomTimelineStep
		{
			get
			{
				return _settingData.ZoomTimelineStep;
			}
			set
			{
				_settingData.ZoomTimelineStep = value;
			}
		}

		public static float ZoomTimelineScaleMax
		{
			get
			{
				return _settingData.ZoomTimelineScaleMax;
			}
			set
			{
				_settingData.ZoomTimelineScaleMax = value;
			}
		}

		public static float ZoomTimelineScaleMin
		{
			get
			{
				return _settingData.ZoomTimelineScaleMin;
			}
			set
			{
				_settingData.ZoomTimelineScaleMin = value;
			}
		}

		public static int UndoStackLimit
		{
			get
			{
				return _settingData.UndoStackLimit;
			}
			set
			{
				_settingData.UndoStackLimit = value;
			}
		}

		public static bool AutoSaveEnabled
		{
			get
			{
				return _settingData.AutoSaveEnabled;
			}
			set
			{
				_settingData.AutoSaveEnabled = value;
			}
		}

		public static int AutoSaveInterval
		{
			get
			{
				return _settingData.AutoSaveInterval;
			}
			set
			{
				_settingData.AutoSaveInterval = value;
			}
		}

		public static bool PlayMusicSEEnabled
		{
			get
			{
				return _settingData.PlayMusicSEEnabled;
			}
			set
			{
				_settingData.PlayMusicSEEnabled = value;
			}
		}

		public static bool SetStartMusicTimeMsEnabled
		{
			get
			{
				return _settingData.SetStartMusicTimeMsEnabled;
			}
			set
			{
				_settingData.SetStartMusicTimeMsEnabled = value;
			}
		}

		public static int TestPlayStartOffsetMs
		{
			get
			{
				return _settingData.TestPlayStartOffsetMs;
			}
			set
			{
				_settingData.TestPlayStartOffsetMs = value;
			}
		}

		public static bool EnableInvalidPlacementCheck
		{
			get
			{
				return _settingData.EnableInvalidPlacementCheck;
			}
			set
			{
				_settingData.EnableInvalidPlacementCheck = value;
			}
		}

		public static float ShowFocusTicksRate
		{
			get
			{
				return _settingData.ShowFocusTicksRate;
			}
			set
			{
				_settingData.ShowFocusTicksRate = value;
			}
		}

		public static float TicksPerScrollStep
		{
			get
			{
				return _settingData.TicksPerScrollStep;
			}
			set
			{
				_settingData.TicksPerScrollStep = value;
			}
		}

		public static bool EnableSwipeScroll
		{
			get
			{
				return _settingData.EnableSwipeScroll;
			}
			set
			{
				_settingData.EnableSwipeScroll = value;
			}
		}

		public static bool ShowBarLines
		{
			get
			{
				return _settingData.ShowBarLines;
			}
			set
			{
				_settingData.ShowBarLines = value;
			}
		}

		public static bool ShowBeatLines
		{
			get
			{
				return _settingData.ShowBeatLines;
			}
			set
			{
				_settingData.ShowBeatLines = value;
			}
		}

		public static bool ShowQuantizeLines
		{
			get
			{
				return _settingData.ShowQuantizeLines;
			}
			set
			{
				_settingData.ShowQuantizeLines = value;
			}
		}

		public static float ScoreDisplayScaleHorizontal
		{
			get
			{
				return _settingData.ScoreDisplayScaleHorizontal;
			}
			set
			{
				if (_settingData.ScoreDisplayScaleHorizontal != value)
				{
					_settingData.ScoreDisplayScaleHorizontal = value;
					
					
				}
			}
		}

		public static float ScoreDisplayScaleVertical
		{
			get
			{
				return _settingData.ScoreDisplayScaleVertical;
			}
			set
			{
				if (_settingData.ScoreDisplayScaleVertical != value)
				{
					_settingData.ScoreDisplayScaleVertical = value;
					
					
				}
			}
		}

		public static float ToolWindowChildScale
		{
			get
			{
				return _settingData.ToolWindowChildScale;
			}
			set
			{
				if (_settingData.ToolWindowChildScale != value)
				{
					_settingData.ToolWindowChildScale = value;
					
				}
			}
		}

		public static float NoteEdgeWidth
		{
			get
			{
				return _settingData.NoteEdgeWidth;
			}
			set
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData settingData = _settingData;
				float noteEdgeWidth;
				if (!(value < 10f))
				{
					float num = 128f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					noteEdgeWidth = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					noteEdgeWidth = 10f;
				}
				settingData.NoteEdgeWidth = noteEdgeWidth;
			}
		}

		public static int LayoutPatternCount { get; set; }

		public static int SelectedLayoutPatternIndexPortrait
		{
			get
			{
				return _settingData.SelectedLayoutPatternIndexPortrait;
			}
			set
			{
				_settingData.SelectedLayoutPatternIndexPortrait = value;
			}
		}

		public static int SelectedLayoutPatternIndexLandscape
		{
			get
			{
				return _settingData.SelectedLayoutPatternIndexLandscape;
			}
			set
			{
				_settingData.SelectedLayoutPatternIndexLandscape = value;
			}
		}

		public static bool AreaSelectPartialOverlap
		{
			get
			{
				return _settingData.AreaSelectPartialOverlap;
			}
			set
			{
				_settingData.AreaSelectPartialOverlap = value;
			}
		}

		public static float NoteYScaleStartThreshold
		{
			get
			{
				return _settingData.NoteYScaleStartThreshold;
			}
			set
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData settingData = _settingData;
				float noteYScaleStartThreshold;
				if (!(value < 0.1f))
				{
					float num = 10f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					noteYScaleStartThreshold = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					noteYScaleStartThreshold = 0.1f;
				}
				settingData.NoteYScaleStartThreshold = noteYScaleStartThreshold;
			}
		}

		public static float NoteYScaleEndThreshold
		{
			get
			{
				return _settingData.NoteYScaleEndThreshold;
			}
			set
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData settingData = _settingData;
				float noteYScaleEndThreshold;
				if (!(value < 0.3f))
				{
					float num = 10f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					noteYScaleEndThreshold = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					noteYScaleEndThreshold = 0.3f;
				}
				settingData.NoteYScaleEndThreshold = noteYScaleEndThreshold;
			}
		}

		public static float NoteYScaleMin
		{
			get
			{
				return _settingData.NoteYScaleMin;
			}
			set
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData settingData = _settingData;
				float noteYScaleMin;
				if (!(value < 0.1f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					noteYScaleMin = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					noteYScaleMin = 0.1f;
				}
				settingData.NoteYScaleMin = noteYScaleMin;
			}
		}

		public static bool DrawSmallerTickToBack
		{
			get
			{
				return _settingData.DrawSmallerTickToBack;
			}
			set
			{
				_settingData.DrawSmallerTickToBack = value;
			}
		}

		public static int MaxClipboardCacheCount
		{
			get
			{
				return _settingData.MaxClipboardCacheCount;
			}
			set
			{
				_settingData.MaxClipboardCacheCount = value;
			}
		}

		public static bool AutoPlayEnabled
		{
			get
			{
				return _settingData.AutoPlayEnabled;
			}
			set
			{
				_settingData.AutoPlayEnabled = value;
			}
		}

		static MusicScoreMakerSettingsManager()
		{
			LayoutPatternCount = 3;
			LoadSettingData();
		}

		private static void LoadSettingData()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData musicScoreMakerSettingData = global::Sekai.PersistentDataUtility.Load<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData>();
			if (musicScoreMakerSettingData == null)
			{
				musicScoreMakerSettingData = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData();
			}
			_settingData = musicScoreMakerSettingData;
			_lastSavedEnableInvalidPlacementCheck = _settingData.EnableInvalidPlacementCheck;
		}

		public static void SaveSettingData()
		{
			bool flag = global::Sekai.PersistentDataUtility.Save(_settingData);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData settingData = _settingData;
			if (settingData == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (_lastSavedEnableInvalidPlacementCheck != settingData.EnableInvalidPlacementCheck)
			{
				_lastSavedEnableInvalidPlacementCheck = _settingData.EnableInvalidPlacementCheck;
				
				
				
				
			}
		}

		public static void DeleteCache()
		{
			LoadSettingData();
		}

		public static void ResetSettingData()
		{
			global::Sekai.PersistentDataUtility.Delete<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData>();
			LoadSettingData();
			
			
			
		}

		public static long GetFocusTicksMs(global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray)
		{
			long focusTicks = MusicScoreMakerUtility.GetFocusTicks();
			if (focusTicks >= 1L)
			{
				float timeFromTicks = MusicScoreMakerUtility.GetTimeFromTicks(focusTicks, musicScoreInfoArray);
				long result;
				if (timeFromTicks * 1000f == float.PositiveInfinity)
				{
					result = long.MinValue;
				}
				else
				{
					float num = timeFromTicks * 1000f;
					result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
				}
				return result;
			}
			return 0L;
		}

		public static long CalcStartMusicTimeMs(global::Sekai.FreeLiveBootData data, long fillerSec)
		{
			int testPlayStartOffsetMs;
			long num;
			if (SetStartMusicTimeMsEnabled)
			{
				long focusTicksMs = GetFocusTicksMs(data.MusicData.MusicScore.musicScoreInfoArray);
				testPlayStartOffsetMs = TestPlayStartOffsetMs;
				num = focusTicksMs + fillerSec * 1000L;
			}
			else
			{
				testPlayStartOffsetMs = TestPlayStartOffsetMs;
				num = fillerSec * 1000L;
			}
			return num + testPlayStartOffsetMs;
		}

		public static bool TryGetTestPlayLiveModeType(out global::Sekai.LiveSettingData.LiveModeType liveModeType)
		{
			int testPlayLiveModeTypeRaw = _settingData.TestPlayLiveModeTypeRaw;
			liveModeType = (global::Sekai.LiveSettingData.LiveModeType)(testPlayLiveModeTypeRaw & ~((int)((uint)testPlayLiveModeTypeRaw >> 31 << 31) >> 31));
			return (uint)testPlayLiveModeTypeRaw >> 31 == 0;
		}

		public static void SetTestPlayLiveModeType(global::Sekai.LiveSettingData.LiveModeType liveModeType)
		{
			_settingData.TestPlayLiveModeTypeRaw = (int)liveModeType;
		}
	}
}
