using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class DiarkisDynamicPropertyFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.DiarkisDynamicProperty>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DiarkisDynamicPropertyFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "isRSend", 0 },
				{ "values", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isRSend"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("values")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.DiarkisDynamicProperty value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteByte(ref bytes, num, value.isRSend);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, byte[]>>().Serialize(ref bytes, num, value.values, formatterResolver);
		}

		public global::Sekai.ApiData.DiarkisDynamicProperty Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.DiarkisDynamicProperty diarkisDynamicProperty;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				diarkisDynamicProperty = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				byte isRSend;
				global::System.Collections.Generic.Dictionary<int, byte[]> values;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					isRSend = 0;
					values = null;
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
									goto IL_01c8;
								}
								isRSend = global::MessagePack.MessagePackBinary.ReadByte(bytes, num5 + num3, out readSize);
							}
							else
							{
								values = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, byte[]>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01c8:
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
					isRSend = 0;
					values = null;
				}
				readSize = num7 - offset;
				diarkisDynamicProperty = new global::Sekai.ApiData.DiarkisDynamicProperty();
				diarkisDynamicProperty.isRSend = isRSend;
				diarkisDynamicProperty.values = values;
			}
			return diarkisDynamicProperty;
		}
	}
}
