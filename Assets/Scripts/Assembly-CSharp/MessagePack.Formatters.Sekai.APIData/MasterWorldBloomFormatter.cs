using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterWorldBloomFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterWorldBloom>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterWorldBloomFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "eventId", 1 },
				{ "gameCharacterId", 2 },
				{ "chapterNo", 3 },
				{ "chapterStartAt", 4 },
				{ "aggregateAt", 5 },
				{ "chapterEndAt", 6 },
				{ "costume2dId", 7 },
				{ "isSupplemental", 8 },
				{ "worldBloomChapterType", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("chapterNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("chapterStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("aggregateAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("chapterEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume2dId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isSupplemental"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomChapterType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterWorldBloom value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.chapterNo);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.chapterStartAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.aggregateAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.chapterEndAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.costume2dId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isSupplemental);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.worldBloomChapterType, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterWorldBloom Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterWorldBloom masterWorldBloom;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterWorldBloom = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int eventId;
				int gameCharacterId;
				int chapterNo;
				long chapterStartAt;
				long aggregateAt;
				long chapterEndAt;
				int costume2dId;
				bool isSupplemental;
				string worldBloomChapterType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					eventId = 0;
					gameCharacterId = 0;
					chapterNo = 0;
					chapterStartAt = 0L;
					aggregateAt = 0L;
					chapterEndAt = 0L;
					costume2dId = 0;
					isSupplemental = false;
					worldBloomChapterType = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								worldBloomChapterType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								isSupplemental = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 7:
								costume2dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								chapterEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 5:
								aggregateAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								chapterStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								chapterNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								gameCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								eventId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					eventId = 0;
					gameCharacterId = 0;
					chapterNo = 0;
					chapterStartAt = 0L;
					aggregateAt = 0L;
					chapterEndAt = 0L;
					costume2dId = 0;
					isSupplemental = false;
					worldBloomChapterType = null;
				}
				readSize = num7 - offset;
				masterWorldBloom = new global::Sekai.ApiData.MasterWorldBloom();
				masterWorldBloom.id = id;
				masterWorldBloom.eventId = eventId;
				masterWorldBloom.gameCharacterId = gameCharacterId;
				masterWorldBloom.chapterNo = chapterNo;
				masterWorldBloom.chapterStartAt = chapterStartAt;
				masterWorldBloom.aggregateAt = aggregateAt;
				masterWorldBloom.chapterEndAt = chapterEndAt;
				masterWorldBloom.costume2dId = costume2dId;
				masterWorldBloom.isSupplemental = isSupplemental;
				masterWorldBloom.worldBloomChapterType = worldBloomChapterType;
				masterWorldBloom.OnAfterDeserialize();
			}
			return masterWorldBloom;
		}
	}
}
