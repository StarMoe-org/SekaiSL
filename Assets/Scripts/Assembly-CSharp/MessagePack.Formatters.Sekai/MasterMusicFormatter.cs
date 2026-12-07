using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterMusicFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterMusic>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMusicFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "seq", 1 },
				{ "releaseConditionId", 2 },
				{ "title", 3 },
				{ "pronunciation", 4 },
				{ "creatorArtistId", 5 },
				{ "lyricist", 6 },
				{ "composer", 7 },
				{ "arranger", 8 },
				{ "dancerCount", 9 },
				{ "selfDancerPosition", 10 },
				{ "assetbundleName", 11 },
				{ "liveTalkBackgroundAssetbundleName", 12 },
				{ "description", 13 },
				{ "publishedAt", 14 },
				{ "releasedAt", 15 },
				{ "liveStageId", 16 },
				{ "fillerSec", 17 },
				{ "musicCollaborationId", 18 },
				{ "isNewlyWrittenMusic", 19 },
				{ "isFullLength", 20 },
				{ "secForMusicScoreMaker", 21 },
				{ "isAvailableForMusicScoreMaker", 22 }
			};
			____stringByteKeys = new byte[23][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("pronunciation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("creatorArtistId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lyricist"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("composer"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("arranger"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("dancerCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("selfDancerPosition"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveTalkBackgroundAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("publishedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releasedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveStageId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fillerSec"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCollaborationId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isNewlyWrittenMusic"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isFullLength"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("secForMusicScoreMaker"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isAvailableForMusicScoreMaker")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterMusic value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 23) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.pronunciation, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.creatorArtistId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.lyricist, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.composer, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.arranger, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.dancerCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.selfDancerPosition);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.liveTalkBackgroundAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.publishedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.releasedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.liveStageId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.fillerSec);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicCollaborationId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isNewlyWrittenMusic);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isFullLength);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.secForMusicScoreMaker);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isAvailableForMusicScoreMaker);
		}

		public global::Sekai.MasterMusic Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterMusic masterMusic;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMusic = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int seq;
				int releaseConditionId;
				string title;
				string pronunciation;
				int creatorArtistId;
				string lyricist;
				string composer;
				string arranger;
				int dancerCount;
				int selfDancerPosition;
				string assetbundleName;
				string liveTalkBackgroundAssetbundleName;
				string description;
				float fillerSec;
				long publishedAt;
				long releasedAt;
				int secForMusicScoreMaker;
				int liveStageId;
				bool isAvailableForMusicScoreMaker;
				int musicCollaborationId;
				bool isNewlyWrittenMusic;
				bool isFullLength;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					seq = 0;
					releaseConditionId = 0;
					title = null;
					pronunciation = null;
					creatorArtistId = 0;
					lyricist = null;
					composer = null;
					arranger = null;
					dancerCount = 0;
					selfDancerPosition = 0;
					assetbundleName = null;
					liveTalkBackgroundAssetbundleName = null;
					description = null;
					fillerSec = 0f;
					publishedAt = 0L;
					releasedAt = 0L;
					secForMusicScoreMaker = 0;
					liveStageId = 0;
					isAvailableForMusicScoreMaker = false;
					musicCollaborationId = 0;
					isNewlyWrittenMusic = false;
					isFullLength = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 22u)
						{
							switch (value)
							{
							case 22:
								isAvailableForMusicScoreMaker = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 21:
								secForMusicScoreMaker = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 20:
								isFullLength = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 19:
								isNewlyWrittenMusic = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 18:
								musicCollaborationId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 17:
								fillerSec = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 16:
								liveStageId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 15:
								releasedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 14:
								publishedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 13:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								liveTalkBackgroundAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								selfDancerPosition = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								dancerCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								arranger = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								composer = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								lyricist = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								creatorArtistId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								pronunciation = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								title = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					id = 0;
					seq = 0;
					releaseConditionId = 0;
					title = null;
					pronunciation = null;
					creatorArtistId = 0;
					lyricist = null;
					composer = null;
					arranger = null;
					dancerCount = 0;
					selfDancerPosition = 0;
					assetbundleName = null;
					liveTalkBackgroundAssetbundleName = null;
					description = null;
					fillerSec = 0f;
					publishedAt = 0L;
					releasedAt = 0L;
					secForMusicScoreMaker = 0;
					liveStageId = 0;
					isAvailableForMusicScoreMaker = false;
					musicCollaborationId = 0;
					isNewlyWrittenMusic = false;
					isFullLength = false;
				}
				readSize = num7 - offset;
				masterMusic = new global::Sekai.MasterMusic();
				masterMusic.id = id;
				masterMusic.seq = seq;
				masterMusic.releaseConditionId = releaseConditionId;
				masterMusic.title = title;
				masterMusic.pronunciation = pronunciation;
				masterMusic.creatorArtistId = creatorArtistId;
				masterMusic.lyricist = lyricist;
				masterMusic.composer = composer;
				masterMusic.arranger = arranger;
				masterMusic.dancerCount = dancerCount;
				masterMusic.selfDancerPosition = selfDancerPosition;
				masterMusic.assetbundleName = assetbundleName;
				masterMusic.liveTalkBackgroundAssetbundleName = liveTalkBackgroundAssetbundleName;
				masterMusic.description = description;
				masterMusic.fillerSec = fillerSec;
				masterMusic.publishedAt = publishedAt;
				masterMusic.releasedAt = releasedAt;
				masterMusic.secForMusicScoreMaker = secForMusicScoreMaker;
				masterMusic.liveStageId = liveStageId;
				masterMusic.isAvailableForMusicScoreMaker = isAvailableForMusicScoreMaker;
				masterMusic.musicCollaborationId = musicCollaborationId;
				masterMusic.isNewlyWrittenMusic = isNewlyWrittenMusic;
				masterMusic.isFullLength = isFullLength;
			}
			return masterMusic;
		}
	}
}
