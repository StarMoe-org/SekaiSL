using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserVirtualLiveUpdateRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserVirtualLiveUpdateRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveUpdateRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "requestId", 0 },
				{ "usedVirtualItemOrCheerMessages", 1 },
				{ "privateRoomMemberCount", 2 },
				{ "userVirtualLiveAction", 3 },
				{ "virtualLiveTransactionId", 4 },
				{ "virtualLiveRoomId", 5 },
				{ "virtualLivePlatformName", 6 },
				{ "musicPlays", 7 },
				{ "loadingTimes", 8 },
				{ "streamingLiveChapterId", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requestId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("usedVirtualItemOrCheerMessages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("privateRoomMemberCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveAction"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTransactionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveRoomId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePlatformName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicPlays"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("loadingTimes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveChapterId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserVirtualLiveUpdateRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.requestId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.privateRoomMemberCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveAction>().Serialize(ref bytes, num, value.userVirtualLiveAction, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveTransactionId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveRoomId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLivePlatformName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MusicPlay[]>().Serialize(ref bytes, num, value.musicPlays, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.LoadingTime[]>().Serialize(ref bytes, num, value.loadingTimes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.streamingLiveChapterId, formatterResolver);
		}

		public global::Sekai.UserVirtualLiveUpdateRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserVirtualLiveUpdateRequest userVirtualLiveUpdateRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userVirtualLiveUpdateRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? streamingLiveChapterId;
				global::Sekai.LoadingTime[] loadingTimes;
				global::Sekai.MusicPlay[] musicPlays;
				string virtualLivePlatformName;
				string virtualLiveRoomId;
				string virtualLiveTransactionId;
				global::Sekai.UserVirtualLiveAction userVirtualLiveAction;
				int privateRoomMemberCount;
				string requestId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					streamingLiveChapterId = null;
					loadingTimes = null;
					musicPlays = null;
					virtualLivePlatformName = null;
					virtualLiveRoomId = null;
					virtualLiveTransactionId = null;
					userVirtualLiveAction = null;
					privateRoomMemberCount = 0;
					requestId = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								streamingLiveChapterId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								loadingTimes = formatterResolver.GetFormatterWithVerify<global::Sekai.LoadingTime[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								musicPlays = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicPlay[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								virtualLivePlatformName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								virtualLiveRoomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								virtualLiveTransactionId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								userVirtualLiveAction = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveAction>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								privateRoomMemberCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
								break;
							default:
								requestId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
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
					streamingLiveChapterId = null;
					loadingTimes = null;
					musicPlays = null;
					virtualLivePlatformName = null;
					virtualLiveRoomId = null;
					virtualLiveTransactionId = null;
					userVirtualLiveAction = null;
					privateRoomMemberCount = 0;
					requestId = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userVirtualLiveUpdateRequest = new global::Sekai.UserVirtualLiveUpdateRequest();
				userVirtualLiveUpdateRequest.requestId = requestId;
				userVirtualLiveUpdateRequest.privateRoomMemberCount = privateRoomMemberCount;
				userVirtualLiveUpdateRequest.userVirtualLiveAction = userVirtualLiveAction;
				userVirtualLiveUpdateRequest.virtualLiveTransactionId = virtualLiveTransactionId;
				userVirtualLiveUpdateRequest.virtualLiveRoomId = virtualLiveRoomId;
				userVirtualLiveUpdateRequest.virtualLivePlatformName = virtualLivePlatformName;
				userVirtualLiveUpdateRequest.musicPlays = musicPlays;
				userVirtualLiveUpdateRequest.loadingTimes = loadingTimes;
				userVirtualLiveUpdateRequest.streamingLiveChapterId = streamingLiveChapterId;
			}
			return userVirtualLiveUpdateRequest;
		}
	}
}
