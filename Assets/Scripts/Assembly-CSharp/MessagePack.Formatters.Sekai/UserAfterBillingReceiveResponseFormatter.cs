using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserAfterBillingReceiveResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserAfterBillingReceiveResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserAfterBillingReceiveResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "billingShopItemId", 1 },
				{ "billingStatus", 2 },
				{ "userBillingHistory", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopItemId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBillingHistory")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserAfterBillingReceiveResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.billingShopItemId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.billingStatus, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserBillingHistory>().Serialize(ref bytes, num, value.userBillingHistory, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserAfterBillingReceiveResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserAfterBillingReceiveResponse userAfterBillingReceiveResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userAfterBillingReceiveResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.SuiteUser updatedResources;
				int billingShopItemId;
				string billingStatus;
				global::Sekai.UserBillingHistory userBillingHistory;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					updatedResources = null;
					billingShopItemId = 0;
					billingStatus = null;
					userBillingHistory = null;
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
								userBillingHistory = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBillingHistory>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								billingStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								billingShopItemId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					billingShopItemId = 0;
					billingStatus = null;
					userBillingHistory = null;
				}
				readSize = num7 - offset;
				userAfterBillingReceiveResponse = new global::Sekai.UserAfterBillingReceiveResponse();
				userAfterBillingReceiveResponse.updatedResources = updatedResources;
				userAfterBillingReceiveResponse.billingShopItemId = billingShopItemId;
				userAfterBillingReceiveResponse.billingStatus = billingStatus;
				userAfterBillingReceiveResponse.userBillingHistory = userBillingHistory;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userAfterBillingReceiveResponse).OnAfterDeserialize();
			}
			return userAfterBillingReceiveResponse;
		}
	}
}
