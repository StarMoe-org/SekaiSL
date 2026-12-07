using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterGachaCeilItemFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterGachaCeilItem>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterGachaCeilItemFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "name", 1 },
				{ "assetbundleName", 2 },
				{ "convertStartAt", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("convertStartAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterGachaCeilItem value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.convertStartAt);
		}

		public global::Sekai.MasterGachaCeilItem Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterGachaCeilItem masterGachaCeilItem;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterGachaCeilItem = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string name;
				string assetbundleName;
				long convertStartAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					name = null;
					assetbundleName = null;
					convertStartAt = 0L;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								convertStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					name = null;
					assetbundleName = null;
					convertStartAt = 0L;
				}
				readSize = num7 - offset;
				masterGachaCeilItem = new global::Sekai.MasterGachaCeilItem();
				masterGachaCeilItem.id = id;
				masterGachaCeilItem.name = name;
				masterGachaCeilItem.assetbundleName = assetbundleName;
				masterGachaCeilItem.convertStartAt = convertStartAt;
			}
			return masterGachaCeilItem;
		}
	}
}
