using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserVirtualLiveWaitingRoomLogRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserVirtualLiveWaitingRoomLogRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveWaitingRoomLogRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "virtualLiveLobbyAccessType", 0 },
				{ "userVirtualLiveLobbyAction", 1 },
				{ "virtualLiveTransactionId", 2 },
				{ "virtualLiveRoomId", 3 },
				{ "virtualLivePlatformName", 4 },
				{ "isPrivate", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveLobbyAccessType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveLobbyAction"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTransactionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveRoomId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePlatformName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isPrivate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserVirtualLiveWaitingRoomLogRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveLobbyAccessType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveLobbyAction>().Serialize(ref bytes, num, value.userVirtualLiveLobbyAction, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveTransactionId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveRoomId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLivePlatformName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isPrivate);
		}

		public global::Sekai.UserVirtualLiveWaitingRoomLogRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserVirtualLiveWaitingRoomLogRequest userVirtualLiveWaitingRoomLogRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userVirtualLiveWaitingRoomLogRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string virtualLiveLobbyAccessType;
				global::Sekai.UserVirtualLiveLobbyAction userVirtualLiveLobbyAction;
				string virtualLiveTransactionId;
				string virtualLiveRoomId;
				string virtualLivePlatformName;
				bool isPrivate;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					virtualLiveLobbyAccessType = null;
					userVirtualLiveLobbyAction = null;
					virtualLiveTransactionId = null;
					virtualLiveRoomId = null;
					virtualLivePlatformName = null;
					isPrivate = false;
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
								isPrivate = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 4:
								virtualLivePlatformName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								virtualLiveRoomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								virtualLiveTransactionId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								userVirtualLiveLobbyAction = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveLobbyAction>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								virtualLiveLobbyAccessType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					virtualLiveLobbyAccessType = null;
					userVirtualLiveLobbyAction = null;
					virtualLiveTransactionId = null;
					virtualLiveRoomId = null;
					virtualLivePlatformName = null;
					isPrivate = false;
				}
				readSize = num7 - offset;
				userVirtualLiveWaitingRoomLogRequest = new global::Sekai.UserVirtualLiveWaitingRoomLogRequest();
				userVirtualLiveWaitingRoomLogRequest.virtualLiveLobbyAccessType = virtualLiveLobbyAccessType;
				userVirtualLiveWaitingRoomLogRequest.userVirtualLiveLobbyAction = userVirtualLiveLobbyAction;
				userVirtualLiveWaitingRoomLogRequest.virtualLiveTransactionId = virtualLiveTransactionId;
				userVirtualLiveWaitingRoomLogRequest.virtualLiveRoomId = virtualLiveRoomId;
				userVirtualLiveWaitingRoomLogRequest.virtualLivePlatformName = virtualLivePlatformName;
				userVirtualLiveWaitingRoomLogRequest.isPrivate = isPrivate;
			}
			return userVirtualLiveWaitingRoomLogRequest;
		}
	}
}
