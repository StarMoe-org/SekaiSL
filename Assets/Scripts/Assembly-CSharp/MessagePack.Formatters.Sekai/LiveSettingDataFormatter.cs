using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class LiveSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.LiveSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public LiveSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "NoteSpeed", 0 },
				{ "TimingAdjustData", 1 },
				{ "Brightness", 2 },
				{ "LaneTransparent", 3 },
				{ "UseCutIn", 4 },
				{ "HiddenSkillAndPraise", 5 },
				{ "UseSimultaneousPushingLine", 6 },
				{ "UseVibration", 7 },
				{ "UseAllPerfectEffect", 8 },
				{ "LiveMode", 9 },
				{ "NoteAlpha", 10 },
				{ "GuideAlpha", 11 },
				{ "NoteSkinIndex", 12 },
				{ "NoteSeIndex", 13 },
				{ "IsMirror", 14 },
				{ "QualityType", 15 },
				{ "IsFastLateFlick", 16 },
				{ "Use120FPS", 17 },
				{ "UsedVSync", 18 },
				{ "NoteEffect", 19 },
				{ "_noteShowRate", 20 },
				{ "FeverEffectTypeIndex", 21 },
				{ "TotalPowerUpperLimit", 22 },
				{ "TotalPowerLowerLimit", 23 },
				{ "CustomRoomTotalPowerUpperLimit", 24 },
				{ "CustomRoomTotalPowerLowerLimit", 25 },
				{ "ShowsRoomId", 26 },
				{ "CustomRoomScoreSettingIndex", 27 },
				{ "CustomRoomIsDisplayPlayerInfo", 28 },
				{ "CustomRoomSelectedDifficulties", 29 },
				{ "CustomRoomSelectedMusicType", 30 },
				{ "ScoreSelectType", 31 }
			};
			____stringByteKeys = new byte[32][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NoteSpeed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TimingAdjustData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Brightness"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LaneTransparent"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UseCutIn"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("HiddenSkillAndPraise"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UseSimultaneousPushingLine"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UseVibration"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UseAllPerfectEffect"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LiveMode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NoteAlpha"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("GuideAlpha"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NoteSkinIndex"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NoteSeIndex"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsMirror"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("QualityType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsFastLateFlick"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Use120FPS"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UsedVSync"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NoteEffect"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("_noteShowRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FeverEffectTypeIndex"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TotalPowerUpperLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TotalPowerLowerLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CustomRoomTotalPowerUpperLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CustomRoomTotalPowerLowerLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ShowsRoomId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CustomRoomScoreSettingIndex"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CustomRoomIsDisplayPlayerInfo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CustomRoomSelectedDifficulties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CustomRoomSelectedMusicType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ScoreSelectType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.LiveSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 32) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.NoteSpeed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.TimingAdjustData);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.Brightness);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.LaneTransparent);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.UseCutIn);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.HiddenSkillAndPraise);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.UseSimultaneousPushingLine);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.UseVibration);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.UseAllPerfectEffect);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.LiveSettingData.LiveModeType>().Serialize(ref bytes, num, value.LiveMode, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.NoteAlpha);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.GuideAlpha);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.NoteSkinIndex);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.NoteSeIndex);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsMirror);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MVQualityType>().Serialize(ref bytes, num, value.QualityType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsFastLateFlick);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.Use120FPS);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += formatterResolver.GetFormatterWithVerify<bool?>().Serialize(ref bytes, num, value.UseVSync, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.NoteEffect);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value._noteShowRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.FeverEffectTypeIndex);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.TotalPowerUpperLimit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.TotalPowerLowerLimit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.CustomRoomTotalPowerUpperLimit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.CustomRoomTotalPowerLowerLimit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.ShowsRoomId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.CustomRoomScoreSettingIndex);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.CustomRoomIsDisplayPlayerInfo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[29]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.CustomRoomSelectedDifficulties, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[30]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.CustomRoomSelectedMusicType);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[31]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.ScoreSelectType);
		}

		public global::Sekai.LiveSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.LiveSettingData liveSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				liveSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int scoreSelectType;
				int customRoomSelectedMusicType;
				int[] customRoomSelectedDifficulties;
				bool customRoomIsDisplayPlayerInfo;
				bool showsRoomId;
				bool use120FPS;
				bool isFastLateFlick;
				bool isMirror;
				bool useAllPerfectEffect;
				bool useVibration;
				bool useSimultaneousPushingLine;
				int customRoomScoreSettingIndex;
				bool hiddenSkillAndPraise;
				bool useCutIn;
				float noteShowRate;
				int? customRoomTotalPowerLowerLimit;
				global::Sekai.MVQualityType qualityType;
				float guideAlpha;
				float noteAlpha;
				global::Sekai.LiveSettingData.LiveModeType liveMode;
				int? customRoomTotalPowerUpperLimit;
				float laneTransparent;
				float brightness;
				float timingAdjustData;
				float noteSpeed;
				int? totalPowerLowerLimit;
				int? totalPowerUpperLimit;
				int feverEffectTypeIndex;
				int noteEffect;
				int noteSeIndex;
				int noteSkinIndex;
				bool? useVSync;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					scoreSelectType = 0;
					customRoomSelectedMusicType = 0;
					customRoomSelectedDifficulties = null;
					customRoomIsDisplayPlayerInfo = false;
					showsRoomId = false;
					use120FPS = false;
					isFastLateFlick = false;
					isMirror = false;
					useAllPerfectEffect = false;
					useVibration = false;
					useSimultaneousPushingLine = false;
					customRoomScoreSettingIndex = 0;
					hiddenSkillAndPraise = false;
					useCutIn = false;
					noteShowRate = 0f;
					customRoomTotalPowerLowerLimit = null;
					qualityType = global::Sekai.MVQualityType.Default;
					guideAlpha = 0f;
					noteAlpha = 0f;
					liveMode = global::Sekai.LiveSettingData.LiveModeType.High3D;
					customRoomTotalPowerUpperLimit = null;
					laneTransparent = 0f;
					brightness = 0f;
					timingAdjustData = 0f;
					noteSpeed = 0f;
					totalPowerLowerLimit = null;
					totalPowerUpperLimit = null;
					feverEffectTypeIndex = 0;
					noteEffect = 0;
					noteSeIndex = 0;
					noteSkinIndex = 0;
					useVSync = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 31u)
						{
							switch (value)
							{
							case 31:
								scoreSelectType = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 30:
								customRoomSelectedMusicType = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 29:
								customRoomSelectedDifficulties = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 28:
								customRoomIsDisplayPlayerInfo = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 27:
								customRoomScoreSettingIndex = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 26:
								showsRoomId = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 25:
								customRoomTotalPowerLowerLimit = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 24:
								customRoomTotalPowerUpperLimit = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 23:
								totalPowerLowerLimit = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 22:
								totalPowerUpperLimit = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 21:
								feverEffectTypeIndex = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 20:
								noteShowRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num6 + num5, out readSize);
								break;
							case 19:
								noteEffect = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 18:
								useVSync = formatterResolver.GetFormatterWithVerify<bool?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 17:
								use120FPS = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 16:
								isFastLateFlick = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 15:
								qualityType = formatterResolver.GetFormatterWithVerify<global::Sekai.MVQualityType>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 14:
								isMirror = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 13:
								noteSeIndex = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 12:
								noteSkinIndex = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 11:
								guideAlpha = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num6 + num5, out readSize);
								break;
							case 10:
								noteAlpha = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num6 + num5, out readSize);
								break;
							case 9:
								liveMode = formatterResolver.GetFormatterWithVerify<global::Sekai.LiveSettingData.LiveModeType>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								useAllPerfectEffect = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 7:
								useVibration = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 6:
								useSimultaneousPushingLine = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 5:
								hiddenSkillAndPraise = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 4:
								useCutIn = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 3:
								laneTransparent = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num6 + num5, out readSize);
								break;
							case 2:
								brightness = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num6 + num5, out readSize);
								break;
							case 1:
								timingAdjustData = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num6 + num5, out readSize);
								break;
							default:
								noteSpeed = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					scoreSelectType = 0;
					customRoomSelectedMusicType = 0;
					customRoomSelectedDifficulties = null;
					customRoomIsDisplayPlayerInfo = false;
					showsRoomId = false;
					use120FPS = false;
					isFastLateFlick = false;
					isMirror = false;
					useAllPerfectEffect = false;
					useVibration = false;
					useSimultaneousPushingLine = false;
					customRoomScoreSettingIndex = 0;
					hiddenSkillAndPraise = false;
					useCutIn = false;
					noteShowRate = 0f;
					customRoomTotalPowerLowerLimit = null;
					qualityType = global::Sekai.MVQualityType.Default;
					guideAlpha = 0f;
					noteAlpha = 0f;
					liveMode = global::Sekai.LiveSettingData.LiveModeType.High3D;
					customRoomTotalPowerUpperLimit = null;
					laneTransparent = 0f;
					brightness = 0f;
					timingAdjustData = 0f;
					noteSpeed = 0f;
					totalPowerLowerLimit = null;
					totalPowerUpperLimit = null;
					feverEffectTypeIndex = 0;
					noteEffect = 0;
					noteSeIndex = 0;
					noteSkinIndex = 0;
					useVSync = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				liveSettingData = new global::Sekai.LiveSettingData();
				liveSettingData.UseVSync = useVSync;
				liveSettingData.NoteSkinIndex = noteSkinIndex;
				liveSettingData.NoteSeIndex = noteSeIndex;
				liveSettingData.NoteEffect = noteEffect;
				liveSettingData.FeverEffectTypeIndex = feverEffectTypeIndex;
				liveSettingData.TotalPowerUpperLimit = totalPowerUpperLimit;
				liveSettingData.TotalPowerLowerLimit = totalPowerLowerLimit;
				liveSettingData.NoteSpeed = noteSpeed;
				liveSettingData.TimingAdjustData = timingAdjustData;
				liveSettingData.Brightness = brightness;
				liveSettingData.LaneTransparent = laneTransparent;
				liveSettingData.CustomRoomTotalPowerUpperLimit = customRoomTotalPowerUpperLimit;
				liveSettingData.LiveMode = liveMode;
				liveSettingData.NoteAlpha = noteAlpha;
				liveSettingData.GuideAlpha = guideAlpha;
				liveSettingData.QualityType = qualityType;
				liveSettingData.CustomRoomTotalPowerLowerLimit = customRoomTotalPowerLowerLimit;
				liveSettingData._noteShowRate = noteShowRate;
				liveSettingData.UseCutIn = useCutIn;
				liveSettingData.HiddenSkillAndPraise = hiddenSkillAndPraise;
				liveSettingData.CustomRoomScoreSettingIndex = customRoomScoreSettingIndex;
				liveSettingData.UseSimultaneousPushingLine = useSimultaneousPushingLine;
				liveSettingData.UseVibration = useVibration;
				liveSettingData.UseAllPerfectEffect = useAllPerfectEffect;
				liveSettingData.IsMirror = isMirror;
				liveSettingData.IsFastLateFlick = isFastLateFlick;
				liveSettingData.Use120FPS = use120FPS;
				liveSettingData.ShowsRoomId = showsRoomId;
				liveSettingData.CustomRoomIsDisplayPlayerInfo = customRoomIsDisplayPlayerInfo;
				liveSettingData.CustomRoomSelectedDifficulties = customRoomSelectedDifficulties;
				liveSettingData.CustomRoomSelectedMusicType = customRoomSelectedMusicType;
				liveSettingData.ScoreSelectType = scoreSelectType;
			}
			return liveSettingData;
		}
	}
}
