using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiPhenomenaBackgroundColorFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiPhenomenaBackgroundColorFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "baseColor", 1 },
				{ "groundColor", 2 },
				{ "gradationColor", 3 },
				{ "cornerColor", 4 },
				{ "groundHighlightColor", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("baseColor"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("groundColor"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gradationColor"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cornerColor"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("groundHighlightColor")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.baseColor, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.groundColor, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.gradationColor, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.cornerColor, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.groundHighlightColor, formatterResolver);
		}

		public global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor masterMysekaiPhenomenaBackgroundColor;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiPhenomenaBackgroundColor = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string baseColor;
				string groundColor;
				string gradationColor;
				string cornerColor;
				string groundHighlightColor;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					baseColor = null;
					groundColor = null;
					gradationColor = null;
					cornerColor = null;
					groundHighlightColor = null;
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
								groundHighlightColor = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								cornerColor = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								gradationColor = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								groundColor = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								baseColor = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					baseColor = null;
					groundColor = null;
					gradationColor = null;
					cornerColor = null;
					groundHighlightColor = null;
				}
				readSize = num7 - offset;
				masterMysekaiPhenomenaBackgroundColor = new global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor();
				masterMysekaiPhenomenaBackgroundColor.id = id;
				masterMysekaiPhenomenaBackgroundColor.baseColor = baseColor;
				masterMysekaiPhenomenaBackgroundColor.groundColor = groundColor;
				masterMysekaiPhenomenaBackgroundColor.gradationColor = gradationColor;
				masterMysekaiPhenomenaBackgroundColor.cornerColor = cornerColor;
				masterMysekaiPhenomenaBackgroundColor.groundHighlightColor = groundHighlightColor;
			}
			return masterMysekaiPhenomenaBackgroundColor;
		}
	}
}
