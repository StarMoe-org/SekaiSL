using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserWorldBloomFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserWorldBloom>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserWorldBloomFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "eventId", 0 },
				{ "gameCharacterId", 1 },
				{ "worldBloomChapterPoint", 2 },
				{ "worldBloomChapterPointUpdateAt", 3 },
				{ "rank", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomChapterPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomChapterPointUpdateAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rank")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserWorldBloom value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.worldBloomChapterPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.worldBloomChapterPointUpdateAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rank);
		}

		public global::Sekai.ApiData.UserWorldBloom Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserWorldBloom userWorldBloom;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userWorldBloom = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int eventId;
				int gameCharacterId;
				int worldBloomChapterPoint;
				long worldBloomChapterPointUpdateAt;
				int rank;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					eventId = 0;
					gameCharacterId = 0;
					worldBloomChapterPoint = 0;
					worldBloomChapterPointUpdateAt = 0L;
					rank = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								rank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								worldBloomChapterPointUpdateAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 2:
								worldBloomChapterPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								gameCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								eventId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					eventId = 0;
					gameCharacterId = 0;
					worldBloomChapterPoint = 0;
					worldBloomChapterPointUpdateAt = 0L;
					rank = 0;
				}
				readSize = num6 - offset;
				userWorldBloom = new global::Sekai.ApiData.UserWorldBloom();
				userWorldBloom.eventId = eventId;
				userWorldBloom.gameCharacterId = gameCharacterId;
				userWorldBloom.worldBloomChapterPoint = worldBloomChapterPoint;
				userWorldBloom.worldBloomChapterPointUpdateAt = worldBloomChapterPointUpdateAt;
				userWorldBloom.rank = rank;
			}
			return userWorldBloom;
		}
	}
}
