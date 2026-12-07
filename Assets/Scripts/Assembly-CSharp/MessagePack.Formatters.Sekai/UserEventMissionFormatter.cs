using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserEventMissionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserEventMission>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserEventMissionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "eventId", 0 },
				{ "eventMissionId", 1 },
				{ "progress", 2 },
				{ "isNewAchieved", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("progress"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isNewAchieved")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserEventMission value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventMissionId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.progress);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isNewAchieved);
		}

		public global::Sekai.UserEventMission Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserEventMission userEventMission;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userEventMission = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int eventId;
				int eventMissionId;
				int progress;
				bool isNewAchieved;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					eventId = 0;
					eventMissionId = 0;
					progress = 0;
					isNewAchieved = false;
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
								isNewAchieved = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							case 2:
								progress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								eventMissionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					eventMissionId = 0;
					progress = 0;
					isNewAchieved = false;
				}
				readSize = num6 - offset;
				userEventMission = new global::Sekai.UserEventMission();
				userEventMission.eventId = eventId;
				userEventMission.eventMissionId = eventMissionId;
				userEventMission.progress = progress;
				userEventMission.isNewAchieved = isNewAchieved;
			}
			return userEventMission;
		}
	}
}
