using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserConvertedGachaCeilItemFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserConvertedGachaCeilItem>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserConvertedGachaCeilItemFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "gachaCeilItemId", 0 },
				{ "beforeQuantity", 1 },
				{ "afterQuantity", 2 },
				{ "convertedUserResources", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilItemId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beforeQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("afterQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("convertedUserResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserConvertedGachaCeilItem value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaCeilItemId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.beforeQuantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.afterQuantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.convertedUserResources, formatterResolver);
		}

		public global::Sekai.UserConvertedGachaCeilItem Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserConvertedGachaCeilItem userConvertedGachaCeilItem;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userConvertedGachaCeilItem = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int gachaCeilItemId;
				int beforeQuantity;
				int afterQuantity;
				global::Sekai.UserResource[] convertedUserResources;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					gachaCeilItemId = 0;
					beforeQuantity = 0;
					afterQuantity = 0;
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
								afterQuantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								beforeQuantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								gachaCeilItemId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					gachaCeilItemId = 0;
					beforeQuantity = 0;
					afterQuantity = 0;
					convertedUserResources = null;
				}
				readSize = num7 - offset;
				userConvertedGachaCeilItem = new global::Sekai.UserConvertedGachaCeilItem();
				userConvertedGachaCeilItem.gachaCeilItemId = gachaCeilItemId;
				userConvertedGachaCeilItem.beforeQuantity = beforeQuantity;
				userConvertedGachaCeilItem.afterQuantity = afterQuantity;
				userConvertedGachaCeilItem.convertedUserResources = convertedUserResources;
			}
			return userConvertedGachaCeilItem;
		}
	}
}
