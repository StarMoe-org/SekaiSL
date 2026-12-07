using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterGachaCeilExchangeSummaryFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterGachaCeilExchangeSummary>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterGachaCeilExchangeSummaryFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "seq", 1 },
				{ "assetbundleName", 2 },
				{ "startAt", 3 },
				{ "endAt", 4 },
				{ "gachaCeilItemId", 5 },
				{ "gachaCeilExchanges", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilItemId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilExchanges")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterGachaCeilExchangeSummary value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaCeilItemId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCeilExchange[]>().Serialize(ref bytes, num, value.gachaCeilExchanges, formatterResolver);
		}

		public global::Sekai.MasterGachaCeilExchangeSummary Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterGachaCeilExchangeSummary masterGachaCeilExchangeSummary;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterGachaCeilExchangeSummary = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int seq;
				string assetbundleName;
				long startAt;
				long endAt;
				int gachaCeilItemId;
				global::Sekai.MasterGachaCeilExchange[] gachaCeilExchanges;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					seq = 0;
					assetbundleName = null;
					startAt = 0L;
					endAt = 0L;
					gachaCeilItemId = 0;
					gachaCeilExchanges = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								gachaCeilExchanges = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaCeilExchange[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								gachaCeilItemId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					seq = 0;
					assetbundleName = null;
					startAt = 0L;
					endAt = 0L;
					gachaCeilItemId = 0;
					gachaCeilExchanges = null;
				}
				readSize = num7 - offset;
				masterGachaCeilExchangeSummary = new global::Sekai.MasterGachaCeilExchangeSummary();
				masterGachaCeilExchangeSummary.id = id;
				masterGachaCeilExchangeSummary.seq = seq;
				masterGachaCeilExchangeSummary.assetbundleName = assetbundleName;
				masterGachaCeilExchangeSummary.startAt = startAt;
				masterGachaCeilExchangeSummary.endAt = endAt;
				masterGachaCeilExchangeSummary.gachaCeilItemId = gachaCeilItemId;
				masterGachaCeilExchangeSummary.gachaCeilExchanges = gachaCeilExchanges;
			}
			return masterGachaCeilExchangeSummary;
		}
	}
}
