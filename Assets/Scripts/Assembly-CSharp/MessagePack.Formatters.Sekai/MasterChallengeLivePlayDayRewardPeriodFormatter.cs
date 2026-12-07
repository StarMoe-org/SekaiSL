using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterChallengeLivePlayDayRewardPeriodFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterChallengeLivePlayDayRewardPeriod>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterChallengeLivePlayDayRewardPeriodFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "startAt", 1 },
				{ "endAt", 2 },
				{ "priority", 3 },
				{ "challengeLivePlayDayRewards", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("priority"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLivePlayDayRewards")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterChallengeLivePlayDayRewardPeriod value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.priority);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLivePlayDayReward[]>().Serialize(ref bytes, num, value.challengeLivePlayDayRewards, formatterResolver);
		}

		public global::Sekai.MasterChallengeLivePlayDayRewardPeriod Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterChallengeLivePlayDayRewardPeriod masterChallengeLivePlayDayRewardPeriod;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterChallengeLivePlayDayRewardPeriod = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				long startAt;
				long endAt;
				int priority;
				global::Sekai.MasterChallengeLivePlayDayReward[] challengeLivePlayDayRewards;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					startAt = 0L;
					endAt = 0L;
					priority = 0;
					challengeLivePlayDayRewards = null;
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
								challengeLivePlayDayRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLivePlayDayReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								priority = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					startAt = 0L;
					endAt = 0L;
					priority = 0;
					challengeLivePlayDayRewards = null;
				}
				readSize = num7 - offset;
				masterChallengeLivePlayDayRewardPeriod = new global::Sekai.MasterChallengeLivePlayDayRewardPeriod();
				masterChallengeLivePlayDayRewardPeriod.id = id;
				masterChallengeLivePlayDayRewardPeriod.startAt = startAt;
				masterChallengeLivePlayDayRewardPeriod.endAt = endAt;
				masterChallengeLivePlayDayRewardPeriod.priority = priority;
				masterChallengeLivePlayDayRewardPeriod.challengeLivePlayDayRewards = challengeLivePlayDayRewards;
			}
			return masterChallengeLivePlayDayRewardPeriod;
		}
	}
}
