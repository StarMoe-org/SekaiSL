using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiCustomFixtureFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiCustomFixture>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiCustomFixtureFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiFixtureId", 1 },
				{ "mysekaiCustomFixtureType", 2 },
				{ "mysekaiCustomFixtureOrnamentType", 3 },
				{ "customProfileResourceCollectionType", 4 },
				{ "width", 5 },
				{ "height", 6 },
				{ "depth", 7 },
				{ "baseAssetBundleName", 8 },
				{ "ornamentAssetBundleName", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtureType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtureOrnamentType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileResourceCollectionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("width"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("height"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("depth"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("baseAssetBundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ornamentAssetBundleName")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiCustomFixture value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiCustomFixtureType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiCustomFixtureOrnamentType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.customProfileResourceCollectionType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.width);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.height);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.depth);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.baseAssetBundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.ornamentAssetBundleName, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiCustomFixture Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiCustomFixture = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiFixtureId;
				string mysekaiCustomFixtureType;
				string mysekaiCustomFixtureOrnamentType;
				string customProfileResourceCollectionType;
				int width;
				int height;
				int depth;
				string baseAssetBundleName;
				string ornamentAssetBundleName;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiFixtureId = 0;
					mysekaiCustomFixtureType = null;
					mysekaiCustomFixtureOrnamentType = null;
					customProfileResourceCollectionType = null;
					width = 0;
					height = 0;
					depth = 0;
					baseAssetBundleName = null;
					ornamentAssetBundleName = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								ornamentAssetBundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								baseAssetBundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								depth = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								height = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								width = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								customProfileResourceCollectionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								mysekaiCustomFixtureOrnamentType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiCustomFixtureType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiFixtureId = 0;
					mysekaiCustomFixtureType = null;
					mysekaiCustomFixtureOrnamentType = null;
					customProfileResourceCollectionType = null;
					width = 0;
					height = 0;
					depth = 0;
					baseAssetBundleName = null;
					ornamentAssetBundleName = null;
				}
				readSize = num7 - offset;
				masterMysekaiCustomFixture = new global::Sekai.ApiData.MasterMysekaiCustomFixture();
				masterMysekaiCustomFixture.id = id;
				masterMysekaiCustomFixture.mysekaiFixtureId = mysekaiFixtureId;
				masterMysekaiCustomFixture.mysekaiCustomFixtureType = mysekaiCustomFixtureType;
				masterMysekaiCustomFixture.mysekaiCustomFixtureOrnamentType = mysekaiCustomFixtureOrnamentType;
				masterMysekaiCustomFixture.customProfileResourceCollectionType = customProfileResourceCollectionType;
				masterMysekaiCustomFixture.width = width;
				masterMysekaiCustomFixture.height = height;
				masterMysekaiCustomFixture.depth = depth;
				masterMysekaiCustomFixture.baseAssetBundleName = baseAssetBundleName;
				masterMysekaiCustomFixture.ornamentAssetBundleName = ornamentAssetBundleName;
				masterMysekaiCustomFixture.OnAfterDeserialize();
			}
			return masterMysekaiCustomFixture;
		}
	}
}
