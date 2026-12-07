using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserVirtualLiveBeginnerScheduleStatusFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserVirtualLiveBeginnerScheduleStatus>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveBeginnerScheduleStatusFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "photonRoomName", 0 },
				{ "virtualLiveBeginnerScheduleId", 1 },
				{ "virtualLiveScheduleStatus", 2 },
				{ "cheerPoint", 3 },
				{ "startAt", 4 },
				{ "endAt", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("photonRoomName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveBeginnerScheduleId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveScheduleStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserVirtualLiveBeginnerScheduleStatus value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.photonRoomName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveBeginnerScheduleId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveScheduleStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.cheerPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
		}

		public global::Sekai.UserVirtualLiveBeginnerScheduleStatus Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserVirtualLiveBeginnerScheduleStatus userVirtualLiveBeginnerScheduleStatus;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userVirtualLiveBeginnerScheduleStatus = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string photonRoomName;
				int virtualLiveBeginnerScheduleId;
				string virtualLiveScheduleStatus;
				long cheerPoint;
				long startAt;
				long endAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					photonRoomName = null;
					virtualLiveBeginnerScheduleId = 0;
					virtualLiveScheduleStatus = null;
					cheerPoint = 0L;
					startAt = 0L;
					endAt = 0L;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								cheerPoint = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								virtualLiveScheduleStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								virtualLiveBeginnerScheduleId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								photonRoomName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					photonRoomName = null;
					virtualLiveBeginnerScheduleId = 0;
					virtualLiveScheduleStatus = null;
					cheerPoint = 0L;
					startAt = 0L;
					endAt = 0L;
				}
				readSize = num7 - offset;
				userVirtualLiveBeginnerScheduleStatus = new global::Sekai.UserVirtualLiveBeginnerScheduleStatus();
				userVirtualLiveBeginnerScheduleStatus.photonRoomName = photonRoomName;
				userVirtualLiveBeginnerScheduleStatus.virtualLiveBeginnerScheduleId = virtualLiveBeginnerScheduleId;
				userVirtualLiveBeginnerScheduleStatus.virtualLiveScheduleStatus = virtualLiveScheduleStatus;
				userVirtualLiveBeginnerScheduleStatus.cheerPoint = cheerPoint;
				userVirtualLiveBeginnerScheduleStatus.startAt = startAt;
				userVirtualLiveBeginnerScheduleStatus.endAt = endAt;
			}
			return userVirtualLiveBeginnerScheduleStatus;
		}
	}
}
