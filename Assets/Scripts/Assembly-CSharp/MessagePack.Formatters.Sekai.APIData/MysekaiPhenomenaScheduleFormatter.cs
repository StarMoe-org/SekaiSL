using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MysekaiPhenomenaScheduleFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MysekaiPhenomenaSchedule>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiPhenomenaScheduleFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiRefreshTimePeriodId", 0 },
				{ "scheduleDate", 1 },
				{ "mysekaiPhenomenaId", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRefreshTimePeriodId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scheduleDate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MysekaiPhenomenaSchedule value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiRefreshTimePeriodId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.scheduleDate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiPhenomenaId);
		}

		public global::Sekai.ApiData.MysekaiPhenomenaSchedule Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MysekaiPhenomenaSchedule mysekaiPhenomenaSchedule;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mysekaiPhenomenaSchedule = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiRefreshTimePeriodId;
				long scheduleDate;
				int mysekaiPhenomenaId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mysekaiRefreshTimePeriodId = 0;
					scheduleDate = 0L;
					mysekaiPhenomenaId = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
										goto IL_01fa;
									}
									mysekaiRefreshTimePeriodId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								}
								else
								{
									scheduleDate = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								}
							}
							else
							{
								mysekaiPhenomenaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
						}
						IL_01fa:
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
					mysekaiRefreshTimePeriodId = 0;
					scheduleDate = 0L;
					mysekaiPhenomenaId = 0;
				}
				readSize = num6 - offset;
				mysekaiPhenomenaSchedule = new global::Sekai.ApiData.MysekaiPhenomenaSchedule();
				mysekaiPhenomenaSchedule.mysekaiRefreshTimePeriodId = mysekaiRefreshTimePeriodId;
				mysekaiPhenomenaSchedule.scheduleDate = scheduleDate;
				mysekaiPhenomenaSchedule.mysekaiPhenomenaId = mysekaiPhenomenaId;
			}
			return mysekaiPhenomenaSchedule;
		}
	}
}
