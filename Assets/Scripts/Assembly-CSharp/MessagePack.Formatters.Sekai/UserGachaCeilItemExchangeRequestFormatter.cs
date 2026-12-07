using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserGachaCeilItemExchangeRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserGachaCeilItemExchangeRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserGachaCeilItemExchangeRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "gachaExchangeId", 0 },
				{ "exchangeCount", 1 },
				{ "gachaCeilExchangeSubstituteCostId", 2 },
				{ "substituteCostCount", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaExchangeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("exchangeCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilExchangeSubstituteCostId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("substituteCostCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserGachaCeilItemExchangeRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaExchangeId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.exchangeCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaCeilExchangeSubstituteCostId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.substituteCostCount);
		}

		public global::Sekai.UserGachaCeilItemExchangeRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserGachaCeilItemExchangeRequest userGachaCeilItemExchangeRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userGachaCeilItemExchangeRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int gachaExchangeId;
				int exchangeCount;
				int gachaCeilExchangeSubstituteCostId;
				int substituteCostCount;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					gachaExchangeId = 0;
					exchangeCount = 0;
					gachaCeilExchangeSubstituteCostId = 0;
					substituteCostCount = 0;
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
								substituteCostCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								gachaCeilExchangeSubstituteCostId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								exchangeCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								gachaExchangeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					gachaExchangeId = 0;
					exchangeCount = 0;
					gachaCeilExchangeSubstituteCostId = 0;
					substituteCostCount = 0;
				}
				readSize = num6 - offset;
				userGachaCeilItemExchangeRequest = new global::Sekai.UserGachaCeilItemExchangeRequest();
				userGachaCeilItemExchangeRequest.gachaExchangeId = gachaExchangeId;
				userGachaCeilItemExchangeRequest.exchangeCount = exchangeCount;
				userGachaCeilItemExchangeRequest.gachaCeilExchangeSubstituteCostId = gachaCeilExchangeSubstituteCostId;
				userGachaCeilItemExchangeRequest.substituteCostCount = substituteCostCount;
			}
			return userGachaCeilItemExchangeRequest;
		}
	}
}
