using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserVirtualLiveChannelResponse_ChannelResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserVirtualLiveChannelResponse.ChannelResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveChannelResponse_ChannelResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "virtualLiveId", 0 },
				{ "virtualLiveScheduleId", 1 },
				{ "channelNo", 2 },
				{ "roomCount", 3 },
				{ "memberCount", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveScheduleId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("channelNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("roomCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("memberCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserVirtualLiveChannelResponse.ChannelResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveScheduleId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.channelNo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.roomCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.memberCount);
		}

		public global::Sekai.UserVirtualLiveChannelResponse.ChannelResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserVirtualLiveChannelResponse.ChannelResponse channelResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				channelResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int virtualLiveId;
				int virtualLiveScheduleId;
				int channelNo;
				int roomCount;
				int memberCount;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					virtualLiveId = 0;
					virtualLiveScheduleId = 0;
					channelNo = 0;
					roomCount = 0;
					memberCount = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								memberCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								roomCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								channelNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								virtualLiveScheduleId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								virtualLiveId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					virtualLiveId = 0;
					virtualLiveScheduleId = 0;
					channelNo = 0;
					roomCount = 0;
					memberCount = 0;
				}
				readSize = num6 - offset;
				channelResponse = new global::Sekai.UserVirtualLiveChannelResponse.ChannelResponse();
				channelResponse.virtualLiveId = virtualLiveId;
				channelResponse.virtualLiveScheduleId = virtualLiveScheduleId;
				channelResponse.channelNo = channelNo;
				channelResponse.roomCount = roomCount;
				channelResponse.memberCount = memberCount;
			}
			return channelResponse;
		}
	}
}
