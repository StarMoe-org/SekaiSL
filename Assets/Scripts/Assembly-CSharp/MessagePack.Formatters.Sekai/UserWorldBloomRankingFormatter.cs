using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserWorldBloomRankingFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserWorldBloomRanking>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserWorldBloomRankingFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "eventId", 0 },
				{ "gameCharacterId", 1 },
				{ "userRankingStatus", 2 },
				{ "isWorldBloomChapterAggregate", 3 },
				{ "rankings", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRankingStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isWorldBloomChapterAggregate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankings")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserWorldBloomRanking value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userRankingStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isWorldBloomChapterAggregate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserRanking[]>().Serialize(ref bytes, num, value.rankings, formatterResolver);
		}

		public global::Sekai.UserWorldBloomRanking Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserWorldBloomRanking userWorldBloomRanking;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userWorldBloomRanking = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int eventId;
				int gameCharacterId;
				string userRankingStatus;
				bool isWorldBloomChapterAggregate;
				global::Sekai.UserRanking[] rankings;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					eventId = 0;
					gameCharacterId = 0;
					userRankingStatus = null;
					isWorldBloomChapterAggregate = false;
					rankings = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								rankings = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRanking[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								isWorldBloomChapterAggregate = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								userRankingStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userRankingStatus = null;
					isWorldBloomChapterAggregate = false;
					rankings = null;
				}
				readSize = num7 - offset;
				userWorldBloomRanking = new global::Sekai.UserWorldBloomRanking();
				userWorldBloomRanking.eventId = eventId;
				userWorldBloomRanking.gameCharacterId = gameCharacterId;
				userWorldBloomRanking.userRankingStatus = userRankingStatus;
				userWorldBloomRanking.isWorldBloomChapterAggregate = isWorldBloomChapterAggregate;
				userWorldBloomRanking.rankings = rankings;
			}
			return userWorldBloomRanking;
		}
	}
}
