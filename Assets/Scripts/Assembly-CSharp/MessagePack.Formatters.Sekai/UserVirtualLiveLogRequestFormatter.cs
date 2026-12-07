using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserVirtualLiveLogRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserVirtualLiveLogRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveLogRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "virtualLiveStageAccessType", 0 },
				{ "virtualLiveTransactionId", 1 },
				{ "virtualLiveRoomId", 2 },
				{ "virtualLivePlatformName", 3 },
				{ "virtualLiveTicketId", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveStageAccessType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTransactionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveRoomId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePlatformName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTicketId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserVirtualLiveLogRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveStageAccessType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveTransactionId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveRoomId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLivePlatformName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveTicketId);
		}

		public global::Sekai.UserVirtualLiveLogRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserVirtualLiveLogRequest userVirtualLiveLogRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userVirtualLiveLogRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string virtualLiveStageAccessType;
				string virtualLiveTransactionId;
				string virtualLiveRoomId;
				string virtualLivePlatformName;
				int virtualLiveTicketId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					virtualLiveStageAccessType = null;
					virtualLiveTransactionId = null;
					virtualLiveRoomId = null;
					virtualLivePlatformName = null;
					virtualLiveTicketId = 0;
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
								virtualLiveTicketId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								virtualLivePlatformName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								virtualLiveRoomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								virtualLiveTransactionId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								virtualLiveStageAccessType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					virtualLiveStageAccessType = null;
					virtualLiveTransactionId = null;
					virtualLiveRoomId = null;
					virtualLivePlatformName = null;
					virtualLiveTicketId = 0;
				}
				readSize = num7 - offset;
				userVirtualLiveLogRequest = new global::Sekai.UserVirtualLiveLogRequest();
				userVirtualLiveLogRequest.virtualLiveStageAccessType = virtualLiveStageAccessType;
				userVirtualLiveLogRequest.virtualLiveTransactionId = virtualLiveTransactionId;
				userVirtualLiveLogRequest.virtualLiveRoomId = virtualLiveRoomId;
				userVirtualLiveLogRequest.virtualLivePlatformName = virtualLivePlatformName;
				userVirtualLiveLogRequest.virtualLiveTicketId = virtualLiveTicketId;
			}
			return userVirtualLiveLogRequest;
		}
	}
}
