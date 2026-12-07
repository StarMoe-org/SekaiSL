using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterGachaCeilExchangeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterGachaCeilExchange>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterGachaCeilExchangeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "gachaCeilExchangeSummaryId", 1 },
				{ "seq", 2 },
				{ "resourceBoxId", 3 },
				{ "exchangeLimit", 4 },
				{ "gachaCeilExchangeLabelType", 5 },
				{ "gachaCeilExchangeCost", 6 },
				{ "substituteLimit", 7 },
				{ "gachaCeilExchangeSubstituteCosts", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilExchangeSummaryId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("exchangeLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilExchangeLabelType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilExchangeCost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("substituteLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilExchangeSubstituteCosts")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterGachaCeilExchange value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaCeilExchangeSummaryId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.exchangeLimit);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.gachaCeilExchangeLabelType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCeilExchangeCost>().Serialize(ref bytes, num, value.gachaCeilExchangeCost, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.substituteLimit);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCeilExchangeSubstituteCost[]>().Serialize(ref bytes, num, value.substituteCosts, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterGachaCeilExchange Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterGachaCeilExchange masterGachaCeilExchange;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterGachaCeilExchange = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int gachaCeilExchangeSummaryId;
				int seq;
				int resourceBoxId;
				int exchangeLimit;
				string gachaCeilExchangeLabelType;
				global::Sekai.MasterGachaCeilExchangeCost gachaCeilExchangeCost;
				int substituteLimit;
				global::Sekai.MasterGachaCeilExchangeSubstituteCost[] substituteCosts;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					gachaCeilExchangeSummaryId = 0;
					seq = 0;
					resourceBoxId = 0;
					exchangeLimit = 0;
					gachaCeilExchangeLabelType = null;
					gachaCeilExchangeCost = null;
					substituteLimit = 0;
					substituteCosts = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								substituteCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCeilExchangeSubstituteCost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								substituteLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								gachaCeilExchangeCost = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCeilExchangeCost>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								gachaCeilExchangeLabelType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								exchangeLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								gachaCeilExchangeSummaryId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					gachaCeilExchangeSummaryId = 0;
					seq = 0;
					resourceBoxId = 0;
					exchangeLimit = 0;
					gachaCeilExchangeLabelType = null;
					gachaCeilExchangeCost = null;
					substituteLimit = 0;
					substituteCosts = null;
				}
				readSize = num7 - offset;
				masterGachaCeilExchange = new global::Sekai.MasterGachaCeilExchange();
				masterGachaCeilExchange.id = id;
				masterGachaCeilExchange.gachaCeilExchangeSummaryId = gachaCeilExchangeSummaryId;
				masterGachaCeilExchange.seq = seq;
				masterGachaCeilExchange.resourceBoxId = resourceBoxId;
				masterGachaCeilExchange.exchangeLimit = exchangeLimit;
				masterGachaCeilExchange.gachaCeilExchangeLabelType = gachaCeilExchangeLabelType;
				masterGachaCeilExchange.gachaCeilExchangeCost = gachaCeilExchangeCost;
				masterGachaCeilExchange.substituteLimit = substituteLimit;
				masterGachaCeilExchange.substituteCosts = substituteCosts;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterGachaCeilExchange).OnAfterDeserialize();
			}
			return masterGachaCeilExchange;
		}
	}
}
