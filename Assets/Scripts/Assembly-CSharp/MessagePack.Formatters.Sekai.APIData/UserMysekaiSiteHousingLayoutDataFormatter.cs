using System;
using System.Collections.Generic;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiSiteHousingLayoutDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiSiteHousingLayoutDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiLayoutType", 0 },
				{ "mysekaiFixtures", 1 },
				{ "mysekaiCustomFixturePhotos", 2 },
				{ "mysekaiCanvases", 3 },
				{ "mysekaiCustomFixtureCollections", 4 },
				{ "mysekaiCustomFixturePenlights", 5 },
				{ "mysekaiCustomFixtureHonors", 6 },
				{ "mysekaiCustomFixtureBondsHonors", 7 },
				{ "mysekaiCustomFixtureRecordJackets", 8 },
				{ "mysekaiGrowingPlants", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiLayoutType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixturePhotos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCanvases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtureCollections"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixturePenlights"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtureHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtureBondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtureRecordJackets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGrowingPlants")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiLayoutType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>>().Serialize(ref bytes, num, value.mysekaiFixtures, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout>>().Serialize(ref bytes, num, value.mysekaiCustomFixturePhotos, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout>>().Serialize(ref bytes, num, value.mysekaiCanvases, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>>().Serialize(ref bytes, num, value.mysekaiCustomFixtureCollections, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout>>().Serialize(ref bytes, num, value.mysekaiCustomFixturePenlights, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout>>().Serialize(ref bytes, num, value.mysekaiCustomFixtureHonors, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout>>().Serialize(ref bytes, num, value.mysekaiCustomFixtureBondsHonors, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout>>().Serialize(ref bytes, num, value.mysekaiCustomFixtureRecordJackets, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout>>().Serialize(ref bytes, num, value.mysekaiGrowingPlants, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData userMysekaiSiteHousingLayoutData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiSiteHousingLayoutData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string mysekaiLayoutType;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout> mysekaiFixtures;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout> mysekaiCustomFixturePhotos;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout> mysekaiCanvases;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> mysekaiCustomFixtureCollections;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout> mysekaiCustomFixturePenlights;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout> mysekaiCustomFixtureHonors;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout> mysekaiCustomFixtureBondsHonors;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout> mysekaiCustomFixtureRecordJackets;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout> mysekaiGrowingPlants;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiLayoutType = null;
					mysekaiFixtures = null;
					mysekaiCustomFixturePhotos = null;
					mysekaiCanvases = null;
					mysekaiCustomFixtureCollections = null;
					mysekaiCustomFixturePenlights = null;
					mysekaiCustomFixtureHonors = null;
					mysekaiCustomFixtureBondsHonors = null;
					mysekaiCustomFixtureRecordJackets = null;
					mysekaiGrowingPlants = null;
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
								mysekaiGrowingPlants = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								mysekaiCustomFixtureRecordJackets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								mysekaiCustomFixtureBondsHonors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								mysekaiCustomFixtureHonors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								mysekaiCustomFixturePenlights = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								mysekaiCustomFixtureCollections = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								mysekaiCanvases = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiCustomFixturePhotos = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiFixtures = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								mysekaiLayoutType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiLayoutType = null;
					mysekaiFixtures = null;
					mysekaiCustomFixturePhotos = null;
					mysekaiCanvases = null;
					mysekaiCustomFixtureCollections = null;
					mysekaiCustomFixturePenlights = null;
					mysekaiCustomFixtureHonors = null;
					mysekaiCustomFixtureBondsHonors = null;
					mysekaiCustomFixtureRecordJackets = null;
					mysekaiGrowingPlants = null;
				}
				readSize = num7 - offset;
				userMysekaiSiteHousingLayoutData = new global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData();
				userMysekaiSiteHousingLayoutData.mysekaiLayoutType = mysekaiLayoutType;
				userMysekaiSiteHousingLayoutData.mysekaiFixtures = mysekaiFixtures;
				userMysekaiSiteHousingLayoutData.mysekaiCustomFixturePhotos = mysekaiCustomFixturePhotos;
				userMysekaiSiteHousingLayoutData.mysekaiCanvases = mysekaiCanvases;
				userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureCollections = mysekaiCustomFixtureCollections;
				userMysekaiSiteHousingLayoutData.mysekaiCustomFixturePenlights = mysekaiCustomFixturePenlights;
				userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureHonors = mysekaiCustomFixtureHonors;
				userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureBondsHonors = mysekaiCustomFixtureBondsHonors;
				userMysekaiSiteHousingLayoutData.mysekaiCustomFixtureRecordJackets = mysekaiCustomFixtureRecordJackets;
				userMysekaiSiteHousingLayoutData.mysekaiGrowingPlants = mysekaiGrowingPlants;
				userMysekaiSiteHousingLayoutData.OnAfterDeserialize();
			}
			return userMysekaiSiteHousingLayoutData;
		}
	}
}
