using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class PostVirtualLiveCheerMessageCommunityReportRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.PostVirtualLiveCheerMessageCommunityReportRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public PostVirtualLiveCheerMessageCommunityReportRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "virtualLiveScheduleId", 0 },
				{ "roomId", 1 },
				{ "virtualLiveType", 2 },
				{ "userReportVirtualLiveChat", 3 },
				{ "userReportReason", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveScheduleId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("roomId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userReportVirtualLiveChat"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userReportReason")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.PostVirtualLiveCheerMessageCommunityReportRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveScheduleId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.roomId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserReportVirtualLiveChat>().Serialize(ref bytes, num, value.userReportVirtualLiveChat, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserReportReason>().Serialize(ref bytes, num, value.userReportReason, formatterResolver);
		}

		public global::Sekai.PostVirtualLiveCheerMessageCommunityReportRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.PostVirtualLiveCheerMessageCommunityReportRequest postVirtualLiveCheerMessageCommunityReportRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				postVirtualLiveCheerMessageCommunityReportRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int virtualLiveScheduleId;
				string roomId;
				string virtualLiveType;
				global::Sekai.UserReportVirtualLiveChat userReportVirtualLiveChat;
				global::Sekai.UserReportReason userReportReason;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					virtualLiveScheduleId = 0;
					roomId = null;
					virtualLiveType = null;
					userReportVirtualLiveChat = null;
					userReportReason = null;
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
								userReportReason = formatterResolver.GetFormatterWithVerify<global::Sekai.UserReportReason>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								userReportVirtualLiveChat = formatterResolver.GetFormatterWithVerify<global::Sekai.UserReportVirtualLiveChat>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								virtualLiveType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								roomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								virtualLiveScheduleId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					virtualLiveScheduleId = 0;
					roomId = null;
					virtualLiveType = null;
					userReportVirtualLiveChat = null;
					userReportReason = null;
				}
				readSize = num7 - offset;
				postVirtualLiveCheerMessageCommunityReportRequest = new global::Sekai.PostVirtualLiveCheerMessageCommunityReportRequest();
				postVirtualLiveCheerMessageCommunityReportRequest.virtualLiveScheduleId = virtualLiveScheduleId;
				postVirtualLiveCheerMessageCommunityReportRequest.roomId = roomId;
				postVirtualLiveCheerMessageCommunityReportRequest.virtualLiveType = virtualLiveType;
				postVirtualLiveCheerMessageCommunityReportRequest.userReportVirtualLiveChat = userReportVirtualLiveChat;
				postVirtualLiveCheerMessageCommunityReportRequest.userReportReason = userReportReason;
			}
			return postVirtualLiveCheerMessageCommunityReportRequest;
		}
	}
}
