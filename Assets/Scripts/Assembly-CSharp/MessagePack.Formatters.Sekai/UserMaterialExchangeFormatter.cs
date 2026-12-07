using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserMaterialExchangeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserMaterialExchange>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMaterialExchangeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "materialExchangeId", 1 },
				{ "exchangeCount", 2 },
				{ "totalExchangeCount", 3 },
				{ "lastExchangedAt", 4 },
				{ "exchangeStatus", 5 },
				{ "exchangeRemaining", 6 },
				{ "refreshedAt", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("exchangeCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalExchangeCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastExchangedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("exchangeStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("exchangeRemaining"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("refreshedAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserMaterialExchange value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.materialExchangeId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.exchangeCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalExchangeCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.lastExchangedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.exchangeStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.exchangeRemaining);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.refreshedAt);
		}

		public global::Sekai.UserMaterialExchange Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserMaterialExchange userMaterialExchange;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMaterialExchange = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long userId;
				int materialExchangeId;
				int exchangeCount;
				int totalExchangeCount;
				long lastExchangedAt;
				string exchangeStatus;
				int exchangeRemaining;
				long refreshedAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userId = 0L;
					materialExchangeId = 0;
					exchangeCount = 0;
					totalExchangeCount = 0;
					lastExchangedAt = 0L;
					exchangeStatus = null;
					exchangeRemaining = 0;
					refreshedAt = 0L;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								refreshedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 6:
								exchangeRemaining = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								exchangeStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								lastExchangedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								totalExchangeCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								exchangeCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								materialExchangeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					userId = 0L;
					materialExchangeId = 0;
					exchangeCount = 0;
					totalExchangeCount = 0;
					lastExchangedAt = 0L;
					exchangeStatus = null;
					exchangeRemaining = 0;
					refreshedAt = 0L;
				}
				readSize = num7 - offset;
				userMaterialExchange = new global::Sekai.UserMaterialExchange();
				userMaterialExchange.userId = userId;
				userMaterialExchange.materialExchangeId = materialExchangeId;
				userMaterialExchange.exchangeCount = exchangeCount;
				userMaterialExchange.totalExchangeCount = totalExchangeCount;
				userMaterialExchange.lastExchangedAt = lastExchangedAt;
				userMaterialExchange.exchangeStatus = exchangeStatus;
				userMaterialExchange.exchangeRemaining = exchangeRemaining;
				userMaterialExchange.refreshedAt = refreshedAt;
			}
			return userMaterialExchange;
		}
	}
}
