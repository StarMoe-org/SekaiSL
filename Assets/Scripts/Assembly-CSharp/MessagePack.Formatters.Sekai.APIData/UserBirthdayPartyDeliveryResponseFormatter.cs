using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserBirthdayPartyDeliveryResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserBirthdayPartyDeliveryResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "droppedRewardCount", 1 },
				{ "obtainedDeliveryTotalRewards", 2 },
				{ "isRefreshed", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("droppedRewardCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("obtainedDeliveryTotalRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isRefreshed")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.droppedRewardCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Serialize(ref bytes, num, value.obtainedDeliveryTotalRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isRefreshed);
		}

		public global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse userBirthdayPartyDeliveryResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userBirthdayPartyDeliveryResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.SuiteUser updatedResources;
				int droppedRewardCount;
				global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedDeliveryTotalRewards;
				bool isRefreshed;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					updatedResources = null;
					droppedRewardCount = 0;
					obtainedDeliveryTotalRewards = null;
					isRefreshed = false;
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
								isRefreshed = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								obtainedDeliveryTotalRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserResource>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								droppedRewardCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								updatedResources = formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					updatedResources = null;
					droppedRewardCount = 0;
					obtainedDeliveryTotalRewards = null;
					isRefreshed = false;
				}
				readSize = num7 - offset;
				userBirthdayPartyDeliveryResponse = new global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse();
				userBirthdayPartyDeliveryResponse.updatedResources = updatedResources;
				userBirthdayPartyDeliveryResponse.droppedRewardCount = droppedRewardCount;
				userBirthdayPartyDeliveryResponse.obtainedDeliveryTotalRewards = obtainedDeliveryTotalRewards;
				userBirthdayPartyDeliveryResponse.isRefreshed = isRefreshed;
			}
			return userBirthdayPartyDeliveryResponse;
		}
	}
}
