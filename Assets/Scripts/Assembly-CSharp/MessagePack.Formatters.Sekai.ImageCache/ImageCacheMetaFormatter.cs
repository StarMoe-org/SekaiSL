using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ImageCache;

namespace MessagePack.Formatters.Sekai.ImageCache
{
	public sealed class ImageCacheMetaFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ImageCache.ImageCacheMeta>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public ImageCacheMetaFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "AssetName", 0 },
				{ "ExpiredDate", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AssetName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ExpiredDate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ImageCache.ImageCacheMeta value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.AssetName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.DateTime>().Serialize(ref bytes, num, value.ExpiredDate, formatterResolver);
		}

		public global::Sekai.ImageCache.ImageCacheMeta Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ImageCache.ImageCacheMeta imageCacheMeta;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				imageCacheMeta = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.DateTime expiredDate;
				string assetName;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					expiredDate = default;
					assetName = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						else
						{
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
									goto IL_01e6;
								}
								assetName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							}
							else
							{
								expiredDate = formatterResolver.GetFormatterWithVerify<global::System.DateTime>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							}
						}
						IL_01e6:
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
						continue;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					expiredDate = default;
					assetName = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				imageCacheMeta = new global::Sekai.ImageCache.ImageCacheMeta();
				imageCacheMeta.AssetName = assetName;
				imageCacheMeta.ExpiredDate = expiredDate;
			}
			return imageCacheMeta;
		}
	}
}
