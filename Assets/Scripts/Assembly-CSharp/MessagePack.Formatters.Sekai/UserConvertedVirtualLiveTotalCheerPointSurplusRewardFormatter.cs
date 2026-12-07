using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserConvertedVirtualLiveTotalCheerPointSurplusRewardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserConvertedVirtualLiveTotalCheerPointSurplusRewardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "virtualLiveId", 0 },
				{ "surplusCheerPoint", 1 },
				{ "convertCount", 2 },
				{ "convertedUserResources", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("surplusCheerPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("convertCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("convertedUserResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.surplusCheerPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.convertCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.convertedUserResources, formatterResolver);
		}

		public global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward userConvertedVirtualLiveTotalCheerPointSurplusReward;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userConvertedVirtualLiveTotalCheerPointSurplusReward = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int virtualLiveId;
				int surplusCheerPoint;
				int convertCount;
				global::Sekai.UserResource[] convertedUserResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					virtualLiveId = 0;
					surplusCheerPoint = 0;
					convertCount = 0;
					convertedUserResources = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								convertedUserResources = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								convertCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								surplusCheerPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					surplusCheerPoint = 0;
					convertCount = 0;
					convertedUserResources = null;
				}
				readSize = num7 - offset;
				userConvertedVirtualLiveTotalCheerPointSurplusReward = new global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward();
				userConvertedVirtualLiveTotalCheerPointSurplusReward.virtualLiveId = virtualLiveId;
				userConvertedVirtualLiveTotalCheerPointSurplusReward.surplusCheerPoint = surplusCheerPoint;
				userConvertedVirtualLiveTotalCheerPointSurplusReward.convertCount = convertCount;
				userConvertedVirtualLiveTotalCheerPointSurplusReward.convertedUserResources = convertedUserResources;
			}
			return userConvertedVirtualLiveTotalCheerPointSurplusReward;
		}
	}
}
