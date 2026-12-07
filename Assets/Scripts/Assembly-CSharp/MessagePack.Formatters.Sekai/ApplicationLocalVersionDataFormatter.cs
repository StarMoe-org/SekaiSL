using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class ApplicationLocalVersionDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApplicationLocalVersionData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public ApplicationLocalVersionDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "DataVersion", 0 },
				{ "AssetVersion", 1 },
				{ "MultiPlayVersion", 2 },
				{ "AssetHash", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("DataVersion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AssetVersion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MultiPlayVersion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AssetHash")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApplicationLocalVersionData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.DataVersion, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.AssetVersion, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.MultiPlayVersion, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.AssetHash, formatterResolver);
		}

		public global::Sekai.ApplicationLocalVersionData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApplicationLocalVersionData applicationLocalVersionData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				applicationLocalVersionData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string dataVersion;
				string assetVersion;
				string multiPlayVersion;
				string assetHash;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					dataVersion = null;
					assetVersion = null;
					multiPlayVersion = null;
					assetHash = null;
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
								assetHash = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								multiPlayVersion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								assetVersion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								dataVersion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					dataVersion = null;
					assetVersion = null;
					multiPlayVersion = null;
					assetHash = null;
				}
				readSize = num7 - offset;
				applicationLocalVersionData = new global::Sekai.ApplicationLocalVersionData();
				applicationLocalVersionData.DataVersion = dataVersion;
				applicationLocalVersionData.AssetVersion = assetVersion;
				applicationLocalVersionData.MultiPlayVersion = multiPlayVersion;
				applicationLocalVersionData.AssetHash = assetHash;
			}
			return applicationLocalVersionData;
		}
	}
}
