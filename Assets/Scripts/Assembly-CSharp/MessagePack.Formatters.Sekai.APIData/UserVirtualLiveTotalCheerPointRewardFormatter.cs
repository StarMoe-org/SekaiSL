using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserVirtualLiveTotalCheerPointRewardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveTotalCheerPointRewardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "virtualLiveId", 0 },
				{ "totalCheerPoint", 1 },
				{ "receivedRewardThreshold", 2 },
				{ "surplusReceived", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalCheerPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("receivedRewardThreshold"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("surplusReceived")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalCheerPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.receivedRewardThreshold);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.surplusReceived);
		}

		public global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward userVirtualLiveTotalCheerPointReward;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userVirtualLiveTotalCheerPointReward = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int virtualLiveId;
				int totalCheerPoint;
				int receivedRewardThreshold;
				bool surplusReceived;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					virtualLiveId = 0;
					totalCheerPoint = 0;
					receivedRewardThreshold = 0;
					surplusReceived = false;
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
								surplusReceived = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							case 2:
								receivedRewardThreshold = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								totalCheerPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					totalCheerPoint = 0;
					receivedRewardThreshold = 0;
					surplusReceived = false;
				}
				readSize = num6 - offset;
				userVirtualLiveTotalCheerPointReward = new global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward();
				userVirtualLiveTotalCheerPointReward.virtualLiveId = virtualLiveId;
				userVirtualLiveTotalCheerPointReward.totalCheerPoint = totalCheerPoint;
				userVirtualLiveTotalCheerPointReward.receivedRewardThreshold = receivedRewardThreshold;
				userVirtualLiveTotalCheerPointReward.surplusReceived = surplusReceived;
			}
			return userVirtualLiveTotalCheerPointReward;
		}
	}
}
