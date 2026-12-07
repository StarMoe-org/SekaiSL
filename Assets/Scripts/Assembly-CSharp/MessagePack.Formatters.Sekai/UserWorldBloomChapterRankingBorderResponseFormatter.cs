using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserWorldBloomChapterRankingBorderResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserWorldBloomChapterRankingBorderResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserWorldBloomChapterRankingBorderResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "eventId", 0 },
				{ "gameCharacterId", 1 },
				{ "borderRankings", 2 },
				{ "isWorldBloomChapterAggregate", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("borderRankings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isWorldBloomChapterAggregate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserWorldBloomChapterRankingBorderResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRanking[]>().Serialize(ref bytes, num, value.borderRankings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isWorldBloomChapterAggregate);
		}

		public global::Sekai.UserWorldBloomChapterRankingBorderResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserWorldBloomChapterRankingBorderResponse userWorldBloomChapterRankingBorderResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userWorldBloomChapterRankingBorderResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int eventId;
				int gameCharacterId;
				global::Sekai.UserRanking[] borderRankings;
				bool isWorldBloomChapterAggregate;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					eventId = 0;
					gameCharacterId = 0;
					borderRankings = null;
					isWorldBloomChapterAggregate = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								isWorldBloomChapterAggregate = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								borderRankings = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRanking[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								gameCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								eventId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					eventId = 0;
					gameCharacterId = 0;
					borderRankings = null;
					isWorldBloomChapterAggregate = false;
				}
				readSize = num7 - offset;
				userWorldBloomChapterRankingBorderResponse = new global::Sekai.UserWorldBloomChapterRankingBorderResponse();
				userWorldBloomChapterRankingBorderResponse.eventId = eventId;
				userWorldBloomChapterRankingBorderResponse.gameCharacterId = gameCharacterId;
				userWorldBloomChapterRankingBorderResponse.borderRankings = borderRankings;
				userWorldBloomChapterRankingBorderResponse.isWorldBloomChapterAggregate = isWorldBloomChapterAggregate;
			}
			return userWorldBloomChapterRankingBorderResponse;
		}
	}
}
