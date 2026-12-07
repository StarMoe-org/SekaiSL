using System.Runtime.CompilerServices;
using Sekai.MusicScoreMaker.Ingame.Models;

namespace MessagePack.Formatters.Sekai.MusicScoreMaker.Ingame.Models
{
	public sealed class MusicScoreMakerSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, 36) + offset;
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.ZoomTimelineStep);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.ZoomTimelineScaleMax);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.ZoomTimelineScaleMin);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.UndoStackLimit);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.AutoSaveEnabled);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.AutoSaveInterval);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.ShowFocusTicksRate);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.TicksPerScrollStep);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.EnableSwipeScroll);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.PlayMusicSEEnabled);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.SetStartMusicTimeMsEnabled);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.PlayStartEffectEnabled);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.TestPlayStartOffsetMs);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.ShowBarLines);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.ShowBeatLines);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.ShowQuantizeLines);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.SelectedLayoutPatternIndex);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.ScoreDisplayScaleHorizontal);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.ScoreDisplayScaleVertical);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.ToolWindowChildScale);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.NoteEdgeWidth);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.EnableInvalidPlacementCheck);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.SelectedLayoutPatternIndexPortrait);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.SelectedLayoutPatternIndexLandscape);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.AreaSelectPartialOverlap);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.NoteYScaleStartThreshold);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.NoteYScaleEndThreshold);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.NoteYScaleMin);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.DrawSmallerTickToBack);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MaxClipboardCacheCount);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.AutoPlayEnabled);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.TestPlayLiveModeTypeRaw);
		}

		public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData musicScoreMakerSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				musicScoreMakerSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int selectedLayoutPatternIndex;
				int selectedLayoutPatternIndexPortrait;
				float toolWindowChildScale;
				float noteEdgeWidth;
				int testPlayStartOffsetMs;
				int selectedLayoutPatternIndexLandscape;
				int maxClipboardCacheCount;
				float noteYScaleStartThreshold;
				float noteYScaleEndThreshold;
				bool autoSaveEnabled;
				float zoomTimelineStep;
				float zoomTimelineScaleMax;
				float zoomTimelineScaleMin;
				int undoStackLimit;
				int autoSaveInterval;
				float showFocusTicksRate;
				float ticksPerScrollStep;
				float scoreDisplayScaleHorizontal;
				float scoreDisplayScaleVertical;
				float noteYScaleMin;
				bool enableSwipeScroll;
				bool playMusicSEEnabled;
				bool setStartMusicTimeMsEnabled;
				bool playStartEffectEnabled;
				bool showBarLines;
				bool showBeatLines;
				bool showQuantizeLines;
				bool enableInvalidPlacementCheck;
				bool areaSelectPartialOverlap;
				bool drawSmallerTickToBack;
				bool autoPlayEnabled;
				int testPlayLiveModeTypeRaw;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					selectedLayoutPatternIndex = 0;
					selectedLayoutPatternIndexPortrait = 0;
					toolWindowChildScale = 0f;
					noteEdgeWidth = 0f;
					testPlayStartOffsetMs = 0;
					selectedLayoutPatternIndexLandscape = 0;
					maxClipboardCacheCount = 0;
					noteYScaleStartThreshold = 0f;
					noteYScaleEndThreshold = 0f;
					autoSaveEnabled = false;
					zoomTimelineStep = 0f;
					zoomTimelineScaleMax = 0f;
					zoomTimelineScaleMin = 0f;
					undoStackLimit = 0;
					autoSaveInterval = 0;
					showFocusTicksRate = 0f;
					ticksPerScrollStep = 0f;
					scoreDisplayScaleHorizontal = 0f;
					scoreDisplayScaleVertical = 0f;
					noteYScaleMin = 0f;
					enableSwipeScroll = false;
					playMusicSEEnabled = false;
					setStartMusicTimeMsEnabled = false;
					playStartEffectEnabled = false;
					showBarLines = false;
					showBeatLines = false;
					showQuantizeLines = false;
					enableInvalidPlacementCheck = false;
					areaSelectPartialOverlap = false;
					drawSmallerTickToBack = false;
					autoPlayEnabled = false;
					testPlayLiveModeTypeRaw = 0;
					int num5;
					while (true)
					{
						if ((uint)num3 > 35u)
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						else
						{
							switch (num3)
							{
							case 35:
								break;
							case 34:
								autoPlayEnabled = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 33:
								maxClipboardCacheCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								goto IL_06d8;
							case 32:
								drawSmallerTickToBack = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 31:
								noteYScaleMin = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 30:
								noteYScaleEndThreshold = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 29:
								noteYScaleStartThreshold = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 28:
								areaSelectPartialOverlap = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 27:
								selectedLayoutPatternIndexLandscape = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								goto IL_06d8;
							case 26:
								selectedLayoutPatternIndexPortrait = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								goto IL_06d8;
							case 25:
								enableInvalidPlacementCheck = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 24:
								noteEdgeWidth = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 19:
								toolWindowChildScale = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 18:
								scoreDisplayScaleVertical = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 17:
								scoreDisplayScaleHorizontal = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 16:
								selectedLayoutPatternIndex = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								goto IL_06d8;
							case 15:
								showQuantizeLines = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 14:
								showBeatLines = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 13:
								showBarLines = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 12:
								testPlayStartOffsetMs = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								goto IL_06d8;
							case 11:
								playStartEffectEnabled = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 10:
								setStartMusicTimeMsEnabled = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 9:
								playMusicSEEnabled = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 8:
								enableSwipeScroll = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 7:
								ticksPerScrollStep = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 6:
								showFocusTicksRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 5:
								autoSaveInterval = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								goto IL_06d8;
							case 4:
								autoSaveEnabled = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								goto IL_06d8;
							case 3:
								undoStackLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								goto IL_06d8;
							case 2:
								zoomTimelineScaleMin = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 1:
								zoomTimelineScaleMax = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							default:
								zoomTimelineStep = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								goto IL_06d8;
							case 20:
							case 21:
							case 22:
							case 23:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
								goto IL_06d8;
							}
							testPlayLiveModeTypeRaw = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
						}
						IL_06d8:
						num5 = readSize;
						if (num == num3 + 1)
						{
							break;
						}
						num3++;
						num4 = num5 + num4;
					}
					num6 = num5 + num4;
				}
				else
				{
					num6 = num2 + offset;
					selectedLayoutPatternIndex = 0;
					selectedLayoutPatternIndexPortrait = 0;
					toolWindowChildScale = 0f;
					noteEdgeWidth = 0f;
					testPlayStartOffsetMs = 0;
					selectedLayoutPatternIndexLandscape = 0;
					maxClipboardCacheCount = 0;
					noteYScaleStartThreshold = 0f;
					noteYScaleEndThreshold = 0f;
					autoSaveEnabled = false;
					zoomTimelineStep = 0f;
					zoomTimelineScaleMax = 0f;
					zoomTimelineScaleMin = 0f;
					undoStackLimit = 0;
					autoSaveInterval = 0;
					showFocusTicksRate = 0f;
					ticksPerScrollStep = 0f;
					scoreDisplayScaleHorizontal = 0f;
					scoreDisplayScaleVertical = 0f;
					noteYScaleMin = 0f;
					enableSwipeScroll = false;
					playMusicSEEnabled = false;
					setStartMusicTimeMsEnabled = false;
					playStartEffectEnabled = false;
					showBarLines = false;
					showBeatLines = false;
					showQuantizeLines = false;
					enableInvalidPlacementCheck = false;
					areaSelectPartialOverlap = false;
					drawSmallerTickToBack = false;
					autoPlayEnabled = false;
					testPlayLiveModeTypeRaw = 0;
				}
				readSize = num6 - offset;
				musicScoreMakerSettingData = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData();
				musicScoreMakerSettingData.SelectedLayoutPatternIndex = selectedLayoutPatternIndex;
				musicScoreMakerSettingData.SelectedLayoutPatternIndexPortrait = selectedLayoutPatternIndexPortrait;
				musicScoreMakerSettingData.ToolWindowChildScale = toolWindowChildScale;
				musicScoreMakerSettingData.NoteEdgeWidth = noteEdgeWidth;
				musicScoreMakerSettingData.TestPlayStartOffsetMs = testPlayStartOffsetMs;
				musicScoreMakerSettingData.SelectedLayoutPatternIndexLandscape = selectedLayoutPatternIndexLandscape;
				musicScoreMakerSettingData.MaxClipboardCacheCount = maxClipboardCacheCount;
				musicScoreMakerSettingData.NoteYScaleStartThreshold = noteYScaleStartThreshold;
				musicScoreMakerSettingData.NoteYScaleEndThreshold = noteYScaleEndThreshold;
				musicScoreMakerSettingData.AutoSaveEnabled = autoSaveEnabled;
				musicScoreMakerSettingData.ZoomTimelineStep = zoomTimelineStep;
				musicScoreMakerSettingData.ZoomTimelineScaleMax = zoomTimelineScaleMax;
				musicScoreMakerSettingData.ZoomTimelineScaleMin = zoomTimelineScaleMin;
				musicScoreMakerSettingData.UndoStackLimit = undoStackLimit;
				musicScoreMakerSettingData.AutoSaveInterval = autoSaveInterval;
				musicScoreMakerSettingData.ShowFocusTicksRate = showFocusTicksRate;
				musicScoreMakerSettingData.TicksPerScrollStep = ticksPerScrollStep;
				musicScoreMakerSettingData.ScoreDisplayScaleHorizontal = scoreDisplayScaleHorizontal;
				musicScoreMakerSettingData.ScoreDisplayScaleVertical = scoreDisplayScaleVertical;
				musicScoreMakerSettingData.NoteYScaleMin = noteYScaleMin;
				musicScoreMakerSettingData.EnableSwipeScroll = enableSwipeScroll;
				musicScoreMakerSettingData.PlayMusicSEEnabled = playMusicSEEnabled;
				musicScoreMakerSettingData.SetStartMusicTimeMsEnabled = setStartMusicTimeMsEnabled;
				musicScoreMakerSettingData.PlayStartEffectEnabled = playStartEffectEnabled;
				musicScoreMakerSettingData.ShowBarLines = showBarLines;
				musicScoreMakerSettingData.ShowBeatLines = showBeatLines;
				musicScoreMakerSettingData.ShowQuantizeLines = showQuantizeLines;
				musicScoreMakerSettingData.EnableInvalidPlacementCheck = enableInvalidPlacementCheck;
				musicScoreMakerSettingData.AreaSelectPartialOverlap = areaSelectPartialOverlap;
				musicScoreMakerSettingData.DrawSmallerTickToBack = drawSmallerTickToBack;
				musicScoreMakerSettingData.AutoPlayEnabled = autoPlayEnabled;
				musicScoreMakerSettingData.TestPlayLiveModeTypeRaw = testPlayLiveModeTypeRaw;
			}
			return musicScoreMakerSettingData;
		}
	}
}
