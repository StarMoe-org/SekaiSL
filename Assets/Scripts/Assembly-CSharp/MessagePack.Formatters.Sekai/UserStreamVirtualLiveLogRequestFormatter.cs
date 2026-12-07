using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserStreamVirtualLiveLogRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserStreamVirtualLiveLogRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserStreamVirtualLiveLogRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "virtualLiveId", 0 },
				{ "scheduleId", 1 },
				{ "virtualLiveStageAccessType", 2 },
				{ "virtualLiveTransactionId", 3 },
				{ "virtualLiveRoomId", 4 },
				{ "virtualLiveTicketId", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scheduleId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveStageAccessType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTransactionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveRoomId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTicketId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserStreamVirtualLiveLogRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.scheduleId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveStageAccessType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveTransactionId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveRoomId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveTicketId);
		}

		public global::Sekai.UserStreamVirtualLiveLogRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserStreamVirtualLiveLogRequest userStreamVirtualLiveLogRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userStreamVirtualLiveLogRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int virtualLiveId;
				int scheduleId;
				string virtualLiveStageAccessType;
				string virtualLiveTransactionId;
				string virtualLiveRoomId;
				int virtualLiveTicketId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					virtualLiveId = 0;
					scheduleId = 0;
					virtualLiveStageAccessType = null;
					virtualLiveTransactionId = null;
					virtualLiveRoomId = null;
					virtualLiveTicketId = 0;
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
								virtualLiveTicketId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								virtualLiveRoomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								virtualLiveTransactionId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								virtualLiveStageAccessType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								scheduleId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								virtualLiveId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					virtualLiveId = 0;
					scheduleId = 0;
					virtualLiveStageAccessType = null;
					virtualLiveTransactionId = null;
					virtualLiveRoomId = null;
					virtualLiveTicketId = 0;
				}
				readSize = num7 - offset;
				userStreamVirtualLiveLogRequest = new global::Sekai.UserStreamVirtualLiveLogRequest();
				userStreamVirtualLiveLogRequest.virtualLiveId = virtualLiveId;
				userStreamVirtualLiveLogRequest.scheduleId = scheduleId;
				userStreamVirtualLiveLogRequest.virtualLiveStageAccessType = virtualLiveStageAccessType;
				userStreamVirtualLiveLogRequest.virtualLiveTransactionId = virtualLiveTransactionId;
				userStreamVirtualLiveLogRequest.virtualLiveRoomId = virtualLiveRoomId;
				userStreamVirtualLiveLogRequest.virtualLiveTicketId = virtualLiveTicketId;
			}
			return userStreamVirtualLiveLogRequest;
		}
	}
}
