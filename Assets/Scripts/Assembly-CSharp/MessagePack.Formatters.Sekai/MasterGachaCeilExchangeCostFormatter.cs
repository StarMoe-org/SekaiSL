using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterGachaCeilExchangeCostFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterGachaCeilExchangeCost>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterGachaCeilExchangeCostFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "gachaCeilExchangeId", 0 },
				{ "gachaCeilItemId", 1 },
				{ "quantity", 2 },
				{ "resourceType", 3 },
				{ "resourceId", 4 },
				{ "substituteCostId", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilExchangeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilItemId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("quantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("substituteCostId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterGachaCeilExchangeCost value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaCeilExchangeId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaCeilItemId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.quantity);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.resourceType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.substituteCostId);
		}

		public global::Sekai.MasterGachaCeilExchangeCost Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterGachaCeilExchangeCost masterGachaCeilExchangeCost;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterGachaCeilExchangeCost = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int gachaCeilExchangeId;
				int gachaCeilItemId;
				int quantity;
				string resourceType;
				int resourceId;
				int substituteCostId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					gachaCeilExchangeId = 0;
					gachaCeilItemId = 0;
					quantity = 0;
					resourceType = null;
					resourceId = 0;
					substituteCostId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								substituteCostId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								resourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								resourceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								quantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								gachaCeilItemId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								gachaCeilExchangeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					gachaCeilExchangeId = 0;
					gachaCeilItemId = 0;
					quantity = 0;
					resourceType = null;
					resourceId = 0;
					substituteCostId = 0;
				}
				readSize = num7 - offset;
				masterGachaCeilExchangeCost = new global::Sekai.MasterGachaCeilExchangeCost();
				masterGachaCeilExchangeCost.gachaCeilExchangeId = gachaCeilExchangeId;
				masterGachaCeilExchangeCost.gachaCeilItemId = gachaCeilItemId;
				masterGachaCeilExchangeCost.quantity = quantity;
				masterGachaCeilExchangeCost.resourceType = resourceType;
				masterGachaCeilExchangeCost.resourceId = resourceId;
				masterGachaCeilExchangeCost.substituteCostId = substituteCostId;
			}
			return masterGachaCeilExchangeCost;
		}
	}
}
