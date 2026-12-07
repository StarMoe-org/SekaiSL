using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class EventRankingRewardRangeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.EventRankingRewardRange>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public EventRankingRewardRangeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "eventId", 1 },
				{ "fromRank", 2 },
				{ "toRank", 3 },
				{ "eventRankingRewards", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fromRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("toRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventRankingRewards")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.EventRankingRewardRange value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.fromRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.toRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.EventRankingReward[]>().Serialize(ref bytes, num, value.eventRankingRewards, formatterResolver);
		}

		public global::Sekai.EventRankingRewardRange Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.EventRankingRewardRange eventRankingRewardRange;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				eventRankingRewardRange = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int eventId;
				int fromRank;
				int toRank;
				global::Sekai.EventRankingReward[] eventRankingRewards;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					eventId = 0;
					fromRank = 0;
					toRank = 0;
					eventRankingRewards = null;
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
								eventRankingRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.EventRankingReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								toRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								fromRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					fromRank = 0;
					toRank = 0;
					eventRankingRewards = null;
				}
				readSize = num7 - offset;
				eventRankingRewardRange = new global::Sekai.EventRankingRewardRange();
				eventRankingRewardRange.id = id;
				eventRankingRewardRange.eventId = eventId;
				eventRankingRewardRange.fromRank = fromRank;
				eventRankingRewardRange.toRank = toRank;
				eventRankingRewardRange.eventRankingRewards = eventRankingRewards;
			}
			return eventRankingRewardRange;
		}
	}
}
