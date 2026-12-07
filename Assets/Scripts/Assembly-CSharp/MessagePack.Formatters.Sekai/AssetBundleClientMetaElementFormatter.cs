using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class AssetBundleClientMetaElementFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.AssetBundleClientMetaElement>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public AssetBundleClientMetaElementFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "lastAccess", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastAccess") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.AssetBundleClientMetaElement value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num2 + (num + offset), value.lastAccess);
		}

		public global::Sekai.AssetBundleClientMetaElement Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.AssetBundleClientMetaElement assetBundleClientMetaElement;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				assetBundleClientMetaElement = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long lastAccess;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					lastAccess = 0L;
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
								lastAccess = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								num5 = readSize;
								goto IL_0184;
							}
						}
						num5 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3));
						IL_0184:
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
					lastAccess = 0L;
				}
				readSize = num6 - offset;
				assetBundleClientMetaElement = new global::Sekai.AssetBundleClientMetaElement();
				assetBundleClientMetaElement.lastAccess = lastAccess;
			}
			return assetBundleClientMetaElement;
		}
	}
}
