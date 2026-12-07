using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class EventRankingRewardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.EventRankingReward>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public EventRankingRewardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "eventRankingRewardRangeId", 1 },
				{ "resourceBoxId", 2 },
				{ "rewardConditionType", 3 },
				{ "conditionValue", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventRankingRewardRangeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rewardConditionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("conditionValue")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.EventRankingReward value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventRankingRewardRangeId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.rewardConditionType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.conditionValue);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.EventRankingReward Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.EventRankingReward eventRankingReward;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				eventRankingReward = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int eventRankingRewardRangeId;
				int resourceBoxId;
				string rewardConditionType;
				int conditionValue;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					eventRankingRewardRangeId = 0;
					resourceBoxId = 0;
					rewardConditionType = null;
					conditionValue = 0;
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
								conditionValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								rewardConditionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								eventRankingRewardRangeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					eventRankingRewardRangeId = 0;
					resourceBoxId = 0;
					rewardConditionType = null;
					conditionValue = 0;
				}
				readSize = num7 - offset;
				eventRankingReward = new global::Sekai.EventRankingReward();
				eventRankingReward.id = id;
				eventRankingReward.eventRankingRewardRangeId = eventRankingRewardRangeId;
				eventRankingReward.resourceBoxId = resourceBoxId;
				eventRankingReward.rewardConditionType = rewardConditionType;
				eventRankingReward.conditionValue = conditionValue;
				eventRankingReward.OnAfterDeserialize();
			}
			return eventRankingReward;
		}
	}
}
