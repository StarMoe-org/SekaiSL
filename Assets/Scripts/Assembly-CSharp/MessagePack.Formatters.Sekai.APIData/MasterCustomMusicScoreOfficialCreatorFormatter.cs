using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterCustomMusicScoreOfficialCreatorFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCustomMusicScoreOfficialCreatorFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "scoreId", 1 },
				{ "customMusicScoreOfficialCreatorProfileId", 2 },
				{ "musicId", 3 },
				{ "musicDifficultyType", 4 },
				{ "playLevel", 5 },
				{ "title", 6 },
				{ "description", 7 },
				{ "tagId1", 8 },
				{ "tagId2", 9 },
				{ "tagId3", 10 },
				{ "isDerivativeAllowed", 11 },
				{ "previewStartTimeSec", 12 },
				{ "publishedStartAt", 13 },
				{ "publishedEndAt", 14 }
			};
			____stringByteKeys = new byte[15][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scoreId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreOfficialCreatorProfileId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tagId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tagId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tagId3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isDerivativeAllowed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("previewStartTimeSec"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("publishedStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("publishedEndAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 15) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scoreId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.customMusicScoreOfficialCreatorProfileId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicDifficultyType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.playLevel);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.tagId1);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.tagId2);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.tagId3);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isDerivativeAllowed);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.previewStartTimeSec);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.publishedStartAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.publishedEndAt);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator masterCustomMusicScoreOfficialCreator;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCustomMusicScoreOfficialCreator = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string scoreId;
				int customMusicScoreOfficialCreatorProfileId;
				int musicId;
				string musicDifficultyType;
				int playLevel;
				string title;
				string description;
				float previewStartTimeSec;
				int tagId;
				int tagId2;
				int tagId3;
				bool isDerivativeAllowed;
				long publishedStartAt;
				long publishedEndAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					scoreId = null;
					customMusicScoreOfficialCreatorProfileId = 0;
					musicId = 0;
					musicDifficultyType = null;
					playLevel = 0;
					title = null;
					description = null;
					previewStartTimeSec = 0f;
					tagId = 0;
					tagId2 = 0;
					tagId3 = 0;
					isDerivativeAllowed = false;
					publishedStartAt = 0L;
					publishedEndAt = 0L;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 14u)
						{
							switch (value)
							{
							case 14:
								publishedEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 13:
								publishedStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 12:
								previewStartTimeSec = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 11:
								isDerivativeAllowed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 10:
								tagId3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								tagId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								tagId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								title = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								playLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								musicDifficultyType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								customMusicScoreOfficialCreatorProfileId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								scoreId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					scoreId = null;
					customMusicScoreOfficialCreatorProfileId = 0;
					musicId = 0;
					musicDifficultyType = null;
					playLevel = 0;
					title = null;
					description = null;
					previewStartTimeSec = 0f;
					tagId = 0;
					tagId2 = 0;
					tagId3 = 0;
					isDerivativeAllowed = false;
					publishedStartAt = 0L;
					publishedEndAt = 0L;
				}
				readSize = num7 - offset;
				masterCustomMusicScoreOfficialCreator = new global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator();
				masterCustomMusicScoreOfficialCreator.id = id;
				masterCustomMusicScoreOfficialCreator.scoreId = scoreId;
				masterCustomMusicScoreOfficialCreator.customMusicScoreOfficialCreatorProfileId = customMusicScoreOfficialCreatorProfileId;
				masterCustomMusicScoreOfficialCreator.musicId = musicId;
				masterCustomMusicScoreOfficialCreator.musicDifficultyType = musicDifficultyType;
				masterCustomMusicScoreOfficialCreator.playLevel = playLevel;
				masterCustomMusicScoreOfficialCreator.title = title;
				masterCustomMusicScoreOfficialCreator.description = description;
				masterCustomMusicScoreOfficialCreator.previewStartTimeSec = previewStartTimeSec;
				masterCustomMusicScoreOfficialCreator.tagId1 = tagId;
				masterCustomMusicScoreOfficialCreator.tagId2 = tagId2;
				masterCustomMusicScoreOfficialCreator.tagId3 = tagId3;
				masterCustomMusicScoreOfficialCreator.isDerivativeAllowed = isDerivativeAllowed;
				masterCustomMusicScoreOfficialCreator.publishedStartAt = publishedStartAt;
				masterCustomMusicScoreOfficialCreator.publishedEndAt = publishedEndAt;
				masterCustomMusicScoreOfficialCreator.OnAfterDeserialize();
			}
			return masterCustomMusicScoreOfficialCreator;
		}
	}
}
