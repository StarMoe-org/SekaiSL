using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserBillingRefundReceiveResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserBillingRefundReceiveResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserBillingRefundReceiveResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "updatedResources", 0 },
				{ "userBillingRefundPenalty", 1 },
				{ "beforeRefundedRemaining", 2 },
				{ "afterRefundedRemaining", 3 },
				{ "refundPaidJewelResult", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBillingRefundPenalty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeRefundedRemaining"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterRefundedRemaining"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("refundPaidJewelResult")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserBillingRefundReceiveResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.SuiteUser>().Serialize(ref bytes, num, value.updatedResources, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeRefundedRemaining);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterRefundedRemaining);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.refundPaidJewelResult, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserBillingRefundReceiveResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserBillingRefundReceiveResponse userBillingRefundReceiveResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userBillingRefundReceiveResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.SuiteUser updatedResources;
				int beforeRefundedRemaining;
				int afterRefundedRemaining;
				string refundPaidJewelResult;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					updatedResources = null;
					beforeRefundedRemaining = 0;
					afterRefundedRemaining = 0;
					refundPaidJewelResult = null;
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
								refundPaidJewelResult = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								afterRefundedRemaining = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								beforeRefundedRemaining = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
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
					beforeRefundedRemaining = 0;
					afterRefundedRemaining = 0;
					refundPaidJewelResult = null;
				}
				readSize = num7 - offset;
				userBillingRefundReceiveResponse = new global::Sekai.UserBillingRefundReceiveResponse();
				userBillingRefundReceiveResponse.updatedResources = updatedResources;
				userBillingRefundReceiveResponse.beforeRefundedRemaining = beforeRefundedRemaining;
				userBillingRefundReceiveResponse.afterRefundedRemaining = afterRefundedRemaining;
				userBillingRefundReceiveResponse.refundPaidJewelResult = refundPaidJewelResult;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userBillingRefundReceiveResponse).OnAfterDeserialize();
			}
			return userBillingRefundReceiveResponse;
		}
	}
}
