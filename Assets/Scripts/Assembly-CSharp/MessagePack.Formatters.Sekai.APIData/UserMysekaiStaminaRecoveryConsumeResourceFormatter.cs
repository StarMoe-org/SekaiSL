using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiStaminaRecoveryConsumeResourceFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiStaminaRecoveryConsumeResourceFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "resourceId", 0 },
				{ "quantity", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("quantity")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.resourceId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.quantity);
		}

		public global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource userMysekaiStaminaRecoveryConsumeResource;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiStaminaRecoveryConsumeResource = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int quantity;
				int? resourceId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					quantity = 0;
					resourceId = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						else
						{
							if (value != 0)
							{
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
								if (value != 1)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
									goto IL_01e5;
								}
								quantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
							}
							else
							{
								resourceId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							}
						}
						IL_01e5:
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
						continue;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					quantity = 0;
					resourceId = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userMysekaiStaminaRecoveryConsumeResource = new global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource();
				userMysekaiStaminaRecoveryConsumeResource.resourceId = resourceId;
				userMysekaiStaminaRecoveryConsumeResource.quantity = quantity;
			}
			return userMysekaiStaminaRecoveryConsumeResource;
		}
	}
}
