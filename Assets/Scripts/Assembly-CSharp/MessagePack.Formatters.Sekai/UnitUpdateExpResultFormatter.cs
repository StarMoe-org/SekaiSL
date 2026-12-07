using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UnitUpdateExpResultFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UnitUpdateExpResult>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UnitUpdateExpResultFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "unit", 0 },
				{ "expResult", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("expResult")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UnitUpdateExpResult value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Serialize(ref bytes, num, value.expResult, formatterResolver);
		}

		public global::Sekai.UnitUpdateExpResult Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UnitUpdateExpResult unitUpdateExpResult;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				unitUpdateExpResult = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string unit;
				global::Sekai.UpdateExpResult expResult;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					unit = null;
					expResult = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01d9;
								}
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
							else
							{
								expResult = formatterResolver.GetFormatterWithVerify<global::Sekai.UpdateExpResult>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01d9:
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
						continue;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					unit = null;
					expResult = null;
				}
				readSize = num7 - offset;
				unitUpdateExpResult = new global::Sekai.UnitUpdateExpResult();
				unitUpdateExpResult.unit = unit;
				unitUpdateExpResult.expResult = expResult;
			}
			return unitUpdateExpResult;
		}
	}
}
