using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterVirtualLiveBeginnerScheduleFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterVirtualLiveBeginnerSchedule>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterVirtualLiveBeginnerScheduleFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "virtualLiveId", 1 },
				{ "dayOfWeek", 2 },
				{ "startTime", 3 },
				{ "endTime", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("dayOfWeek"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startTime"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endTime")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterVirtualLiveBeginnerSchedule value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.dayOfWeek, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.startTime, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.endTime, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterVirtualLiveBeginnerSchedule Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterVirtualLiveBeginnerSchedule masterVirtualLiveBeginnerSchedule;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterVirtualLiveBeginnerSchedule = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int virtualLiveId;
				string dayOfWeek;
				string startTime;
				string endTime;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					virtualLiveId = 0;
					dayOfWeek = null;
					startTime = null;
					endTime = null;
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
								endTime = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								startTime = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								dayOfWeek = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								virtualLiveId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					virtualLiveId = 0;
					dayOfWeek = null;
					startTime = null;
					endTime = null;
				}
				readSize = num7 - offset;
				masterVirtualLiveBeginnerSchedule = new global::Sekai.MasterVirtualLiveBeginnerSchedule();
				masterVirtualLiveBeginnerSchedule.id = id;
				masterVirtualLiveBeginnerSchedule.virtualLiveId = virtualLiveId;
				masterVirtualLiveBeginnerSchedule.dayOfWeek = dayOfWeek;
				masterVirtualLiveBeginnerSchedule.startTime = startTime;
				masterVirtualLiveBeginnerSchedule.endTime = endTime;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterVirtualLiveBeginnerSchedule).OnAfterDeserialize();
			}
			return masterVirtualLiveBeginnerSchedule;
		}
	}
}
