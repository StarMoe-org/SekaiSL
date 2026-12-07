using System;
using System.Runtime.CompilerServices;
using CP;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP
{
	public sealed class StorageLogSettingsFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.StorageLogSettings>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public StorageLogSettingsFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "FilterRule", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterRule") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.StorageLogSettings value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + global::MessagePack.MessagePackBinary.WriteUInt32(ref bytes, num2 + (num + offset), value.FilterRule);
		}

		public global::CP.StorageLogSettings Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::CP.StorageLogSettings storageLogSettings;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				storageLogSettings = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				uint filterRule;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					filterRule = 0u;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value))
						{
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
							if (value == 0)
							{
								filterRule = global::MessagePack.MessagePackBinary.ReadUInt32(bytes, num4 + num3, out readSize);
								num5 = readSize;
								goto IL_0180;
							}
						}
						num5 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3));
						IL_0180:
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
					filterRule = 0u;
				}
				readSize = num6 - offset;
				storageLogSettings = new global::CP.StorageLogSettings();
				storageLogSettings.FilterRule = filterRule;
			}
			return storageLogSettings;
		}
	}
}
