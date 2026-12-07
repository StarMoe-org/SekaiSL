using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterBirthdayPartyFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterBirthdayParty>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterBirthdayPartyFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "gameCharacterUnitId", 1 },
				{ "startAt", 2 },
				{ "birthdayStartAt", 3 },
				{ "closedAt", 4 },
				{ "deliveryItemMaterialId", 5 },
				{ "deliveryRewardMysekaiMaterialId", 6 },
				{ "mysekaiSiteHarvestSpawnLimitedRelationGroupId", 7 },
				{ "assetbundleName", 8 },
				{ "mysekaiSiteHarvestFixtureId", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("closedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deliveryItemMaterialId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("deliveryRewardMysekaiMaterialId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestSpawnLimitedRelationGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestFixtureId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterBirthdayParty value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.birthdayStartAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.closedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.deliveryItemMaterialId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.deliveryRewardMysekaiMaterialId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteHarvestSpawnLimitedRelationGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteHarvestFixtureId);
		}

		public global::Sekai.ApiData.MasterBirthdayParty Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterBirthdayParty = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int gameCharacterUnitId;
				long startAt;
				long birthdayStartAt;
				long closedAt;
				int deliveryItemMaterialId;
				int deliveryRewardMysekaiMaterialId;
				int mysekaiSiteHarvestSpawnLimitedRelationGroupId;
				string assetbundleName;
				int mysekaiSiteHarvestFixtureId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					gameCharacterUnitId = 0;
					startAt = 0L;
					birthdayStartAt = 0L;
					closedAt = 0L;
					deliveryItemMaterialId = 0;
					deliveryRewardMysekaiMaterialId = 0;
					mysekaiSiteHarvestSpawnLimitedRelationGroupId = 0;
					assetbundleName = null;
					mysekaiSiteHarvestFixtureId = 0;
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
								mysekaiSiteHarvestFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								mysekaiSiteHarvestSpawnLimitedRelationGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								deliveryRewardMysekaiMaterialId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								deliveryItemMaterialId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								closedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								birthdayStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								gameCharacterUnitId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					gameCharacterUnitId = 0;
					startAt = 0L;
					birthdayStartAt = 0L;
					closedAt = 0L;
					deliveryItemMaterialId = 0;
					deliveryRewardMysekaiMaterialId = 0;
					mysekaiSiteHarvestSpawnLimitedRelationGroupId = 0;
					assetbundleName = null;
					mysekaiSiteHarvestFixtureId = 0;
				}
				readSize = num7 - offset;
				masterBirthdayParty = new global::Sekai.ApiData.MasterBirthdayParty();
				masterBirthdayParty.id = id;
				masterBirthdayParty.gameCharacterUnitId = gameCharacterUnitId;
				masterBirthdayParty.startAt = startAt;
				masterBirthdayParty.birthdayStartAt = birthdayStartAt;
				masterBirthdayParty.closedAt = closedAt;
				masterBirthdayParty.deliveryItemMaterialId = deliveryItemMaterialId;
				masterBirthdayParty.deliveryRewardMysekaiMaterialId = deliveryRewardMysekaiMaterialId;
				masterBirthdayParty.mysekaiSiteHarvestSpawnLimitedRelationGroupId = mysekaiSiteHarvestSpawnLimitedRelationGroupId;
				masterBirthdayParty.assetbundleName = assetbundleName;
				masterBirthdayParty.mysekaiSiteHarvestFixtureId = mysekaiSiteHarvestFixtureId;
			}
			return masterBirthdayParty;
		}
	}
}
