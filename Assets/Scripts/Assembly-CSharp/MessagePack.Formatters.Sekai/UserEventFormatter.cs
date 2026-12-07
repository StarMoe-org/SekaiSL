using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserEventFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserEvent>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserEventFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "eventId", 0 },
				{ "eventPoint", 1 },
				{ "rank", 2 },
				{ "rankingRewardReceivedAt", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankingRewardReceivedAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserEvent value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.rank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.rankingRewardReceivedAt);
		}

		public global::Sekai.UserEvent Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserEvent userEvent;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userEvent = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int eventId;
				int eventPoint;
				long rank;
				long rankingRewardReceivedAt;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					eventId = 0;
					eventPoint = 0;
					rank = 0L;
					rankingRewardReceivedAt = 0L;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								rankingRewardReceivedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 2:
								rank = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 1:
								eventPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					eventPoint = 0;
					rank = 0L;
					rankingRewardReceivedAt = 0L;
				}
				readSize = num6 - offset;
				userEvent = new global::Sekai.UserEvent();
				userEvent.eventId = eventId;
				userEvent.eventPoint = eventPoint;
				userEvent.rank = rank;
				userEvent.rankingRewardReceivedAt = rankingRewardReceivedAt;
			}
			return userEvent;
		}
	}
}
