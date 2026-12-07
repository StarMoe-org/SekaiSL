using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class AssetBundleElementFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.AssetBundleElement>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public AssetBundleElementFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "bundleName", 0 },
				{ "cacheFileName", 1 },
				{ "cacheDirectoryName", 2 },
				{ "hash", 3 },
				{ "category", 4 },
				{ "crc", 5 },
				{ "fileSize", 6 },
				{ "dependencies", 7 },
				{ "paths", 8 },
				{ "isBuiltin", 9 },
				{ "isRelocate", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cacheFileName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cacheDirectoryName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("hash"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("category"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("crc"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fileSize"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("dependencies"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paths"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isBuiltin"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isRelocate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.AssetBundleElement value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.bundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.cacheFileName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.cacheDirectoryName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.hash, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.category, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteUInt32(ref bytes, num, value.crc);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.fileSize);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.dependencies, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.paths, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isBuiltin);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isRelocate);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.AssetBundleElement Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.AssetBundleElement assetBundleElement;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				assetBundleElement = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string bundleName;
				string cacheFileName;
				string cacheDirectoryName;
				string hash;
				string category;
				uint crc;
				long fileSize;
				string[] dependencies;
				string[] paths;
				bool isBuiltin;
				bool isRelocate;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					bundleName = null;
					cacheFileName = null;
					cacheDirectoryName = null;
					hash = null;
					category = null;
					crc = 0u;
					fileSize = 0L;
					dependencies = null;
					paths = null;
					isBuiltin = false;
					isRelocate = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 10u)
						{
							switch (value)
							{
							case 10:
								isRelocate = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 9:
								isBuiltin = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 8:
								paths = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								dependencies = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								fileSize = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 5:
								crc = global::MessagePack.MessagePackBinary.ReadUInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								category = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								hash = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								cacheDirectoryName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								cacheFileName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								bundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					bundleName = null;
					cacheFileName = null;
					cacheDirectoryName = null;
					hash = null;
					category = null;
					crc = 0u;
					fileSize = 0L;
					dependencies = null;
					paths = null;
					isBuiltin = false;
					isRelocate = false;
				}
				readSize = num7 - offset;
				assetBundleElement = new global::Sekai.AssetBundleElement();
				assetBundleElement.bundleName = bundleName;
				assetBundleElement.cacheFileName = cacheFileName;
				assetBundleElement.cacheDirectoryName = cacheDirectoryName;
				assetBundleElement.hash = hash;
				assetBundleElement.category = category;
				assetBundleElement.crc = crc;
				assetBundleElement.fileSize = fileSize;
				assetBundleElement.dependencies = dependencies;
				assetBundleElement.paths = paths;
				assetBundleElement.isBuiltin = isBuiltin;
				assetBundleElement.isRelocate = isRelocate;
				assetBundleElement.OnAfterDeserialize();
			}
			return assetBundleElement;
		}
	}
}
