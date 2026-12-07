using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserEventRankingResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserEventRankingResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserEventRankingResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "rankings", 0 },
				{ "userRankingStatus", 1 },
				{ "isEventAggregate", 2 },
				{ "userWorldBloomChapterRankings", 3 },
				{ "userEventBreakTime", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRankingStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isEventAggregate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userWorldBloomChapterRankings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventBreakTime")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserEventRankingResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRanking[]>().Serialize(ref bytes, num, value.rankings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userRankingStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isEventAggregate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserWorldBloomRanking[]>().Serialize(ref bytes, num, value.userWorldBloomChapterRankings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventBreakTime>().Serialize(ref bytes, num, value.userEventBreakTime, formatterResolver);
		}

		public global::Sekai.UserEventRankingResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserEventRankingResponse userEventRankingResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userEventRankingResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserRanking[] rankings;
				string userRankingStatus;
				bool isEventAggregate;
				global::Sekai.UserWorldBloomRanking[] userWorldBloomChapterRankings;
				global::Sekai.UserEventBreakTime userEventBreakTime;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					rankings = null;
					userRankingStatus = null;
					isEventAggregate = false;
					userWorldBloomChapterRankings = null;
					userEventBreakTime = null;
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
								userEventBreakTime = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventBreakTime>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								userWorldBloomChapterRankings = formatterResolver.GetFormatterWithVerify<global::Sekai.UserWorldBloomRanking[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								isEventAggregate = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 1:
								userRankingStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								rankings = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRanking[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					rankings = null;
					userRankingStatus = null;
					isEventAggregate = false;
					userWorldBloomChapterRankings = null;
					userEventBreakTime = null;
				}
				readSize = num7 - offset;
				userEventRankingResponse = new global::Sekai.UserEventRankingResponse();
				userEventRankingResponse.rankings = rankings;
				userEventRankingResponse.userRankingStatus = userRankingStatus;
				userEventRankingResponse.isEventAggregate = isEventAggregate;
				userEventRankingResponse.userWorldBloomChapterRankings = userWorldBloomChapterRankings;
				userEventRankingResponse.userEventBreakTime = userEventBreakTime;
			}
			return userEventRankingResponse;
		}
	}
}
