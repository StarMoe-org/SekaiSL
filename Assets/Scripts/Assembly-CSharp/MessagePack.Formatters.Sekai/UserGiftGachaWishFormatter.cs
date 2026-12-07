using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserGiftGachaWishFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserGiftGachaWish>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserGiftGachaWishFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "gachaId", 1 },
				{ "giftGachaExchangeId", 2 },
				{ "createdAt", 3 },
				{ "updatedAt", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("giftGachaExchangeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("createdAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("updatedAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserGiftGachaWish value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.giftGachaExchangeId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.createdAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.updatedAt);
		}

		public global::Sekai.UserGiftGachaWish Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserGiftGachaWish userGiftGachaWish;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userGiftGachaWish = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int userId;
				int gachaId;
				int giftGachaExchangeId;
				long createdAt;
				long updatedAt;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					userId = 0;
					gachaId = 0;
					giftGachaExchangeId = 0;
					createdAt = 0L;
					updatedAt = 0L;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								updatedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 3:
								createdAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 2:
								giftGachaExchangeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								gachaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					userId = 0;
					gachaId = 0;
					giftGachaExchangeId = 0;
					createdAt = 0L;
					updatedAt = 0L;
				}
				readSize = num6 - offset;
				userGiftGachaWish = new global::Sekai.UserGiftGachaWish();
				userGiftGachaWish.userId = userId;
				userGiftGachaWish.gachaId = gachaId;
				userGiftGachaWish.giftGachaExchangeId = giftGachaExchangeId;
				userGiftGachaWish.createdAt = createdAt;
				userGiftGachaWish.updatedAt = updatedAt;
			}
			return userGiftGachaWish;
		}
	}
}
