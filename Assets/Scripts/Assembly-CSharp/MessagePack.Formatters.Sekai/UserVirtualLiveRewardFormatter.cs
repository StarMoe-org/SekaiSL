using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserVirtualLiveRewardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserVirtualLiveReward>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserVirtualLiveRewardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "virtualLiveId", 0 },
				{ "joinRewardReceivedFlg", 1 },
				{ "cheerPointRewardReceivedFlg", 2 },
				{ "memberCountRewardReceivedFlg", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("joinRewardReceivedFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerPointRewardReceivedFlg"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("memberCountRewardReceivedFlg")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserVirtualLiveReward value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.joinRewardReceivedFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.cheerPointRewardReceivedFlg);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.memberCountRewardReceivedFlg);
		}

		public global::Sekai.UserVirtualLiveReward Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserVirtualLiveReward userVirtualLiveReward;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userVirtualLiveReward = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int virtualLiveId;
				bool joinRewardReceivedFlg;
				bool cheerPointRewardReceivedFlg;
				bool memberCountRewardReceivedFlg;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					virtualLiveId = 0;
					joinRewardReceivedFlg = false;
					cheerPointRewardReceivedFlg = false;
					memberCountRewardReceivedFlg = false;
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
								memberCountRewardReceivedFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							case 2:
								cheerPointRewardReceivedFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							case 1:
								joinRewardReceivedFlg = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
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
					joinRewardReceivedFlg = false;
					cheerPointRewardReceivedFlg = false;
					memberCountRewardReceivedFlg = false;
				}
				readSize = num6 - offset;
				userVirtualLiveReward = new global::Sekai.UserVirtualLiveReward();
				userVirtualLiveReward.virtualLiveId = virtualLiveId;
				userVirtualLiveReward.joinRewardReceivedFlg = joinRewardReceivedFlg;
				userVirtualLiveReward.cheerPointRewardReceivedFlg = cheerPointRewardReceivedFlg;
				userVirtualLiveReward.memberCountRewardReceivedFlg = memberCountRewardReceivedFlg;
			}
			return userVirtualLiveReward;
		}
	}
}
