using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class MusicScoreMakerSettingData
	{
		public const float DEFAULT_ZOOM_TIMELINE_STEP = 0.104f;

		public const float MIN_ZOOM_TIMELINE_STEP = 0.01f;

		public const float MAX_ZOOM_TIMELINE_STEP = 0.2f;

		public const float DEFAULT_ZOOM_TIMELINE_SCALE_MAX = 10f;

		public const float DEFAULT_ZOOM_TIMELINE_SCALE_MIN = 0.01f;

		public const float MIN_ZOOM_TIMELINE_SCALE = 0.001f;

		public const float MAX_ZOOM_TIMELINE_SCALE = 100f;

		public const int DEFAULT_UNDO_STACK_LIMIT = 100;

		public const int MIN_UNDO_STACK_LIMIT = 1;

		public const int MAX_UNDO_STACK_LIMIT = 1000;

		public const bool DEFAULT_AUTO_SAVE_ENABLED = true;

		public const int DEFAULT_AUTO_SAVE_INTERVAL = 600;

		public const int MIN_AUTO_SAVE_INTERVAL = 5;

		public const int MAX_AUTO_SAVE_INTERVAL = 3600;

		public const float DEFAULT_SHOW_FOCUS_TICKS_RATE = 0.2f;

		public const float MIN_SHOW_FOCUS_TICKS_RATE = 0f;

		public const float MAX_SHOW_FOCUS_TICKS_RATE = 1f;

		public const float DEFAULT_TICKS_PER_SCROLL_STEP = 0.025f;

		public const float MIN_TICKS_PER_SCROLL_STEP = 0.01f;

		public const float MAX_TICKS_PER_SCROLL_STEP = 1f;

		public const bool DEFAULT_ENABLE_SWIPE_SCROLL = true;

		public const bool DEFAULT_PLAY_MUSIC_SE_ENABLED = true;

		public const bool DEFAULT_SET_START_MUSIC_TIME_MS_ENABLED = true;

		public const bool DEFAULT_PLAY_START_EFFECT_ENABLED = true;

		public const int DEFAULT_TEST_PLAY_START_OFFSET_MS = -1000;

		public const bool DEFAULT_SHOW_BAR_LINES = true;

		public const bool DEFAULT_SHOW_BEAT_LINES = true;

		public const bool DEFAULT_SHOW_QUANTIZE_LINES = true;

		public const float DEFAULT_SCORE_DISPLAY_SCALE_HORIZONTAL = 1f;

		public const float DEFAULT_SCORE_DISPLAY_SCALE_VERTICAL = 1f;

		public const float MIN_SCORE_DISPLAY_SCALE = 0.1f;

		public const float MAX_SCORE_DISPLAY_SCALE = 2f;

		public const float DEFAULT_NOTE_EDGE_WIDTH = 32f;

		public const float MIN_NOTE_EDGE_WIDTH = 10f;

		public const float MAX_NOTE_EDGE_WIDTH = 128f;

		public const int DEFAULT_SELECTED_LAYOUT_PATTERN_INDEX_PORTRAIT = 0;

		public const int DEFAULT_SELECTED_LAYOUT_PATTERN_INDEX_LANDSCAPE = 0;

		public const int LAYOUT_PATTERN_COUNT = 3;

		public const float DEFAULT_TOOL_WINDOW_CHILD_SCALE = 1f;

		public const float DEFAULT_TOOL_WINDOW_CHILD_SCALE_MIN = 0.5f;

		public const float DEFAULT_TOOL_WINDOW_CHILD_SCALE_MAX = 2f;

		public const bool DEFAULT_ENABLE_INVALID_PLACEMENT_CHECK = true;

		public const bool DEFAULT_AREA_SELECT_PARTIAL_OVERLAP = true;

		public const float DEFAULT_NOTE_Y_SCALE_START_THRESHOLD = 2f;

		public const float MIN_NOTE_Y_SCALE_START_THRESHOLD = 0.1f;

		public const float MAX_NOTE_Y_SCALE_START_THRESHOLD = 10f;

		public const float DEFAULT_NOTE_Y_SCALE_END_THRESHOLD = 4f;

		public const float MIN_NOTE_Y_SCALE_END_THRESHOLD = 0.3f;

		public const float MAX_NOTE_Y_SCALE_END_THRESHOLD = 10f;

		public const float DEFAULT_NOTE_Y_SCALE_MIN = 0.3f;

		public const float MIN_NOTE_Y_SCALE_MIN = 0.1f;

		public const float MAX_NOTE_Y_SCALE_MIN = 1f;

		public const bool DEFAULT_DRAW_SMALLER_TICK_TO_BACK = true;

		public const int DEFAULT_MAX_CLIPBOARD_CACHE_COUNT = 6;

		public const int MIN_MAX_CLIPBOARD_CACHE_COUNT = 1;

		public const int MAX_MAX_CLIPBOARD_CACHE_COUNT = 100;

		public const bool DEFAULT_AUTO_PLAY_ENABLED = false;

		public const int DEFAULT_TEST_PLAY_LIVE_MODE_TYPE_RAW = -1;

		[global::MessagePack.KeyAttribute(0)]
		public float ZoomTimelineStep { get; set; } = 0.104f;

		[global::MessagePack.KeyAttribute(1)]
		public float ZoomTimelineScaleMax { get; set; } = 10f;

		[global::MessagePack.KeyAttribute(2)]
		public float ZoomTimelineScaleMin { get; set; } = 0.01f;

		[global::MessagePack.KeyAttribute(3)]
		public int UndoStackLimit { get; set; } = 100;

		[global::MessagePack.KeyAttribute(4)]
		public bool AutoSaveEnabled { get; set; } = true;

		[global::MessagePack.KeyAttribute(5)]
		public int AutoSaveInterval { get; set; } = 600;

		[global::MessagePack.KeyAttribute(6)]
		public float ShowFocusTicksRate { get; set; } = 0.2f;

		[global::MessagePack.KeyAttribute(7)]
		public float TicksPerScrollStep { get; set; } = 0.025f;

		[global::MessagePack.KeyAttribute(8)]
		public bool EnableSwipeScroll { get; set; } = true;

		[global::MessagePack.KeyAttribute(9)]
		public bool PlayMusicSEEnabled { get; set; } = true;

		[global::MessagePack.KeyAttribute(10)]
		public bool SetStartMusicTimeMsEnabled { get; set; } = true;

		[global::MessagePack.KeyAttribute(11)]
		public bool PlayStartEffectEnabled { get; set; } = true;

		[global::MessagePack.KeyAttribute(12)]
		public int TestPlayStartOffsetMs { get; set; } = -1000;

		[global::MessagePack.KeyAttribute(13)]
		public bool ShowBarLines { get; set; } = true;

		[global::MessagePack.KeyAttribute(14)]
		public bool ShowBeatLines { get; set; } = true;

		[global::MessagePack.KeyAttribute(15)]
		public bool ShowQuantizeLines { get; set; } = true;

		[global::MessagePack.KeyAttribute(16)]
		public int SelectedLayoutPatternIndex { get; set; }

		[global::MessagePack.KeyAttribute(26)]
		public int SelectedLayoutPatternIndexPortrait { get; set; }

		[global::MessagePack.KeyAttribute(27)]
		public int SelectedLayoutPatternIndexLandscape { get; set; }

		[global::MessagePack.KeyAttribute(17)]
		public float ScoreDisplayScaleHorizontal { get; set; } = 1f;

		[global::MessagePack.KeyAttribute(18)]
		public float ScoreDisplayScaleVertical { get; set; } = 1f;

		[global::MessagePack.KeyAttribute(19)]
		public float ToolWindowChildScale { get; set; } = 1f;

		[global::MessagePack.KeyAttribute(24)]
		public float NoteEdgeWidth { get; set; } = 32f;

		[global::MessagePack.KeyAttribute(25)]
		public bool EnableInvalidPlacementCheck { get; set; } = true;

		[global::MessagePack.KeyAttribute(28)]
		public bool AreaSelectPartialOverlap { get; set; } = true;

		[global::MessagePack.KeyAttribute(29)]
		public float NoteYScaleStartThreshold { get; set; } = 2f;

		[global::MessagePack.KeyAttribute(30)]
		public float NoteYScaleEndThreshold { get; set; } = 4f;

		[global::MessagePack.KeyAttribute(31)]
		public float NoteYScaleMin { get; set; } = 0.3f;

		[global::MessagePack.KeyAttribute(32)]
		public bool DrawSmallerTickToBack { get; set; } = true;

		[global::MessagePack.KeyAttribute(33)]
		public int MaxClipboardCacheCount { get; set; } = 6;

		[global::MessagePack.KeyAttribute(34)]
		public bool AutoPlayEnabled { get; set; }

		[global::MessagePack.KeyAttribute(35)]
		public int TestPlayLiveModeTypeRaw { get; set; } = -1;
	}
}
