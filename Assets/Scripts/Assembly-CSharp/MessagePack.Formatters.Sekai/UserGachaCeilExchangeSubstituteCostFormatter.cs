using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserGachaCeilExchangeSubstituteCostFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserGachaCeilExchangeSubstituteCost>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserGachaCeilExchangeSubstituteCostFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "gachaCeilExchangeId", 0 },
				{ "substituteCostUsedCount", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilExchangeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("substituteCostUsedCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserGachaCeilExchangeSubstituteCost value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaCeilExchangeId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.substituteCostUsedCount);
		}

		public global::Sekai.UserGachaCeilExchangeSubstituteCost Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserGachaCeilExchangeSubstituteCost userGachaCeilExchangeSubstituteCost;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userGachaCeilExchangeSubstituteCost = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int gachaCeilExchangeId;
				int substituteCostUsedCount;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					gachaCeilExchangeId = 0;
					substituteCostUsedCount = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						else
						{
							if (value != 0)
							{
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
								if (value != 1)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
									goto IL_01be;
								}
								substituteCostUsedCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
							else
							{
								gachaCeilExchangeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
						}
						IL_01be:
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
						continue;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					gachaCeilExchangeId = 0;
					substituteCostUsedCount = 0;
				}
				readSize = num6 - offset;
				userGachaCeilExchangeSubstituteCost = new global::Sekai.UserGachaCeilExchangeSubstituteCost();
				userGachaCeilExchangeSubstituteCost.gachaCeilExchangeId = gachaCeilExchangeId;
				userGachaCeilExchangeSubstituteCost.substituteCostUsedCount = substituteCostUsedCount;
			}
			return userGachaCeilExchangeSubstituteCost;
		}
	}
}
