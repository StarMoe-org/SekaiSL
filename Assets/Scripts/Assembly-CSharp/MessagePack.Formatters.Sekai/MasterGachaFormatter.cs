using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterGachaFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterGacha>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterGachaFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "gachaType", 1 },
				{ "name", 2 },
				{ "seq", 3 },
				{ "assetbundleName", 4 },
				{ "movieAssetbundleName", 5 },
				{ "startAt", 6 },
				{ "endAt", 7 },
				{ "spinLimit", 8 },
				{ "gachaCeilItemId", 9 },
				{ "gachaBehaviors", 10 },
				{ "gachaPickups", 11 },
				{ "gachaInformation", 12 },
				{ "gachaDetails", 13 },
				{ "gachaCardRarityRates", 14 },
				{ "wishSelectCount", 15 },
				{ "wishFixedSelectCount", 16 },
				{ "wishLimitedSelectCount", 17 },
				{ "gachaBonusId", 18 },
				{ "gachaBonusItemReceivableRewardGroupId", 19 },
				{ "gachaFreebieGroupId", 20 },
				{ "drawableGachaHour", 21 },
				{ "isShowPeriod", 22 },
				{ "isSelectCharacter", 23 },
				{ "gachaCharacterBonusGroupId", 24 },
				{ "rateChoiceGachaWishGroupId", 25 }
			};
			____stringByteKeys = new byte[26][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("movieAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("spinLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilItemId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBehaviors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaPickups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaInformation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaDetails"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCardRarityRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("wishSelectCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("wishFixedSelectCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("wishLimitedSelectCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusItemReceivableRewardGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaFreebieGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("drawableGachaHour"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isShowPeriod"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isSelectCharacter"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCharacterBonusGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rateChoiceGachaWishGroupId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterGacha value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 26) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.gachaType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.movieAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.spinLimit);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaCeilItemId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaBehavior[]>().Serialize(ref bytes, num, value.gachaBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaPickup[]>().Serialize(ref bytes, num, value.gachaPickups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaInformation>().Serialize(ref bytes, num, value.gachaInformation, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterGachaDetail>>().Serialize(ref bytes, num, value.gachaDetails, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterGachaCardRarityRate>>().Serialize(ref bytes, num, value.gachaCardRarityRates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.wishSelectCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.wishFixedSelectCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.wishLimitedSelectCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaBonusId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaBonusItemReceivableRewardGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaFreebieGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.drawableGachaHour);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isShowPeriod);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isSelectCharacter);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.gachaCharacterBonusGroupId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rateChoiceGachaWishGroupId);
		}

		public global::Sekai.MasterGacha Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterGacha masterGacha;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterGacha = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int rateChoiceGachaWishGroupId;
				bool isSelectCharacter;
				bool isShowPeriod;
				int drawableGachaHour;
				int gachaFreebieGroupId;
				int gachaBonusItemReceivableRewardGroupId;
				int gachaBonusId;
				int wishLimitedSelectCount;
				int? gachaCharacterBonusGroupId;
				int wishFixedSelectCount;
				int wishSelectCount;
				global::System.Collections.Generic.List<global::Sekai.MasterGachaCardRarityRate> gachaCardRarityRates;
				global::System.Collections.Generic.List<global::Sekai.MasterGachaDetail> gachaDetails;
				global::Sekai.MasterGachaInformation gachaInformation;
				global::Sekai.MasterGachaPickup[] gachaPickups;
				global::Sekai.MasterGachaBehavior[] gachaBehaviors;
				int gachaCeilItemId;
				int spinLimit;
				long endAt;
				long startAt;
				string movieAssetbundleName;
				string assetbundleName;
				int seq;
				string name;
				string gachaType;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					rateChoiceGachaWishGroupId = 0;
					isSelectCharacter = false;
					isShowPeriod = false;
					drawableGachaHour = 0;
					gachaFreebieGroupId = 0;
					gachaBonusItemReceivableRewardGroupId = 0;
					gachaBonusId = 0;
					wishLimitedSelectCount = 0;
					gachaCharacterBonusGroupId = null;
					wishFixedSelectCount = 0;
					wishSelectCount = 0;
					gachaCardRarityRates = null;
					gachaDetails = null;
					gachaInformation = null;
					gachaPickups = null;
					gachaBehaviors = null;
					gachaCeilItemId = 0;
					spinLimit = 0;
					endAt = 0L;
					startAt = 0L;
					movieAssetbundleName = null;
					assetbundleName = null;
					seq = 0;
					name = null;
					gachaType = null;
					id = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 25u)
						{
							switch (value)
							{
							case 25:
								rateChoiceGachaWishGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 24:
								gachaCharacterBonusGroupId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 23:
								isSelectCharacter = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 22:
								isShowPeriod = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 21:
								drawableGachaHour = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 20:
								gachaFreebieGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 19:
								gachaBonusItemReceivableRewardGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 18:
								gachaBonusId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 17:
								wishLimitedSelectCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 16:
								wishFixedSelectCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 15:
								wishSelectCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 14:
								gachaCardRarityRates = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterGachaCardRarityRate>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 13:
								gachaDetails = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterGachaDetail>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 12:
								gachaInformation = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaInformation>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 11:
								gachaPickups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaPickup[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 10:
								gachaBehaviors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGachaBehavior[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 9:
								gachaCeilItemId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 8:
								spinLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 7:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 6:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 5:
								movieAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								gachaType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					rateChoiceGachaWishGroupId = 0;
					isSelectCharacter = false;
					isShowPeriod = false;
					drawableGachaHour = 0;
					gachaFreebieGroupId = 0;
					gachaBonusItemReceivableRewardGroupId = 0;
					gachaBonusId = 0;
					wishLimitedSelectCount = 0;
					gachaCharacterBonusGroupId = null;
					wishFixedSelectCount = 0;
					wishSelectCount = 0;
					gachaCardRarityRates = null;
					gachaDetails = null;
					gachaInformation = null;
					gachaPickups = null;
					gachaBehaviors = null;
					gachaCeilItemId = 0;
					spinLimit = 0;
					endAt = 0L;
					startAt = 0L;
					movieAssetbundleName = null;
					assetbundleName = null;
					seq = 0;
					name = null;
					gachaType = null;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterGacha = new global::Sekai.MasterGacha();
				masterGacha.id = id;
				masterGacha.gachaType = gachaType;
				masterGacha.name = name;
				masterGacha.seq = seq;
				masterGacha.assetbundleName = assetbundleName;
				masterGacha.movieAssetbundleName = movieAssetbundleName;
				masterGacha.startAt = startAt;
				masterGacha.endAt = endAt;
				masterGacha.spinLimit = spinLimit;
				masterGacha.gachaCeilItemId = gachaCeilItemId;
				masterGacha.gachaBehaviors = gachaBehaviors;
				masterGacha.gachaPickups = gachaPickups;
				masterGacha.gachaInformation = gachaInformation;
				masterGacha.gachaDetails = gachaDetails;
				masterGacha.gachaCardRarityRates = gachaCardRarityRates;
				masterGacha.wishSelectCount = wishSelectCount;
				masterGacha.wishFixedSelectCount = wishFixedSelectCount;
				masterGacha.gachaCharacterBonusGroupId = gachaCharacterBonusGroupId;
				masterGacha.wishLimitedSelectCount = wishLimitedSelectCount;
				masterGacha.gachaBonusId = gachaBonusId;
				masterGacha.gachaBonusItemReceivableRewardGroupId = gachaBonusItemReceivableRewardGroupId;
				masterGacha.gachaFreebieGroupId = gachaFreebieGroupId;
				masterGacha.drawableGachaHour = drawableGachaHour;
				masterGacha.isShowPeriod = isShowPeriod;
				masterGacha.isSelectCharacter = isSelectCharacter;
				masterGacha.rateChoiceGachaWishGroupId = rateChoiceGachaWishGroupId;
			}
			return masterGacha;
		}
	}
}
