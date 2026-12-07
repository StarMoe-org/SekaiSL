using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiPhenomenaFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiPhenomena>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiPhenomenaFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiPhenomenaBrightnessType", 1 },
				{ "name", 2 },
				{ "englishName", 3 },
				{ "description", 4 },
				{ "mysekaiPhenomenaTimePeriodType", 5 },
				{ "mysekaiPhenomenaBackgroundColorId", 6 },
				{ "assetbundleName", 7 },
				{ "rampTextureAssetbundleName", 8 },
				{ "iconAssetbundleName", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaBrightnessType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("englishName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaTimePeriodType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaBackgroundColorId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rampTextureAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("iconAssetbundleName")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiPhenomena value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiPhenomenaBrightnessType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.englishName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiPhenomenaTimePeriodType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiPhenomenaBackgroundColorId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.rampTextureAssetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.iconAssetbundleName, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiPhenomena Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiPhenomena masterMysekaiPhenomena;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiPhenomena = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string mysekaiPhenomenaBrightnessType;
				string name;
				string englishName;
				string description;
				string mysekaiPhenomenaTimePeriodType;
				int mysekaiPhenomenaBackgroundColorId;
				string assetbundleName;
				string rampTextureAssetbundleName;
				string iconAssetbundleName;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiPhenomenaBrightnessType = null;
					name = null;
					englishName = null;
					description = null;
					mysekaiPhenomenaTimePeriodType = null;
					mysekaiPhenomenaBackgroundColorId = 0;
					assetbundleName = null;
					rampTextureAssetbundleName = null;
					iconAssetbundleName = null;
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
								iconAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								rampTextureAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								mysekaiPhenomenaBackgroundColorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								mysekaiPhenomenaTimePeriodType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								englishName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiPhenomenaBrightnessType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiPhenomenaBrightnessType = null;
					name = null;
					englishName = null;
					description = null;
					mysekaiPhenomenaTimePeriodType = null;
					mysekaiPhenomenaBackgroundColorId = 0;
					assetbundleName = null;
					rampTextureAssetbundleName = null;
					iconAssetbundleName = null;
				}
				readSize = num7 - offset;
				masterMysekaiPhenomena = new global::Sekai.ApiData.MasterMysekaiPhenomena();
				masterMysekaiPhenomena.id = id;
				masterMysekaiPhenomena.mysekaiPhenomenaBrightnessType = mysekaiPhenomenaBrightnessType;
				masterMysekaiPhenomena.name = name;
				masterMysekaiPhenomena.englishName = englishName;
				masterMysekaiPhenomena.description = description;
				masterMysekaiPhenomena.mysekaiPhenomenaTimePeriodType = mysekaiPhenomenaTimePeriodType;
				masterMysekaiPhenomena.mysekaiPhenomenaBackgroundColorId = mysekaiPhenomenaBackgroundColorId;
				masterMysekaiPhenomena.assetbundleName = assetbundleName;
				masterMysekaiPhenomena.rampTextureAssetbundleName = rampTextureAssetbundleName;
				masterMysekaiPhenomena.iconAssetbundleName = iconAssetbundleName;
				masterMysekaiPhenomena.OnAfterDeserialize();
			}
			return masterMysekaiPhenomena;
		}
	}
}
