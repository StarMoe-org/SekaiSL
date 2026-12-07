using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserEventBreakTimeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserEventBreakTime>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserEventBreakTimeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "eventId", 0 },
				{ "worldBloomId", 1 },
				{ "currentPoint", 2 },
				{ "lastDecreaseAt", 3 },
				{ "lastIncreaseAt", 4 },
				{ "playTimeUsedMillis", 5 },
				{ "playTimeUsedUpdatedAt", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("currentPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastDecreaseAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastIncreaseAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playTimeUsedMillis"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playTimeUsedUpdatedAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserEventBreakTime value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.worldBloomId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.currentPoint);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.lastDecreaseAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<long?>().Serialize(ref bytes, num, value.lastIncreaseAt, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.playTimeUsedMillis);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				return num - offset + formatterResolver.GetFormatterWithVerify<long?>().Serialize(ref bytes, num, value.playTimeUsedUpdatedAt, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserEventBreakTime Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserEventBreakTime userEventBreakTime;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userEventBreakTime = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long? lastIncreaseAt;
				long? playTimeUsedUpdatedAt;
				long playTimeUsedMillis;
				long lastDecreaseAt;
				int currentPoint;
				int eventId;
				int? worldBloomId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					lastIncreaseAt = null;
					playTimeUsedUpdatedAt = null;
					playTimeUsedMillis = 0L;
					lastDecreaseAt = 0L;
					currentPoint = 0;
					eventId = 0;
					worldBloomId = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								playTimeUsedUpdatedAt = formatterResolver.GetFormatterWithVerify<long?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								playTimeUsedMillis = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 4:
								lastIncreaseAt = formatterResolver.GetFormatterWithVerify<long?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								lastDecreaseAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 2:
								currentPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								worldBloomId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								eventId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					lastIncreaseAt = null;
					playTimeUsedUpdatedAt = null;
					playTimeUsedMillis = 0L;
					lastDecreaseAt = 0L;
					currentPoint = 0;
					eventId = 0;
					worldBloomId = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userEventBreakTime = new global::Sekai.UserEventBreakTime();
				userEventBreakTime.worldBloomId = worldBloomId;
				userEventBreakTime.eventId = eventId;
				userEventBreakTime.playTimeUsedUpdatedAt = playTimeUsedUpdatedAt;
				userEventBreakTime.currentPoint = currentPoint;
				userEventBreakTime.lastDecreaseAt = lastDecreaseAt;
				userEventBreakTime.lastIncreaseAt = lastIncreaseAt;
				userEventBreakTime.playTimeUsedMillis = playTimeUsedMillis;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userEventBreakTime).OnAfterDeserialize();
			}
			return userEventBreakTime;
		}
	}
}
