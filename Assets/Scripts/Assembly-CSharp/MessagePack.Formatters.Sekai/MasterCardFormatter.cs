using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterCardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterCard>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "seq", 1 },
				{ "characterId", 2 },
				{ "cardRarityType", 3 },
				{ "maxPower", 4 },
				{ "specialTrainingPower1BonusFixed", 5 },
				{ "specialTrainingPower2BonusFixed", 6 },
				{ "specialTrainingPower3BonusFixed", 7 },
				{ "attr", 8 },
				{ "supportUnit", 9 },
				{ "skillId", 10 },
				{ "cardSkillName", 11 },
				{ "specialTrainingSkillId", 12 },
				{ "specialTrainingSkillName", 13 },
				{ "prefix", 14 },
				{ "assetbundleName", 15 },
				{ "gachaPhrase", 16 },
				{ "flavorText", 17 },
				{ "releaseAt", 18 },
				{ "cardParameters", 19 },
				{ "specialTrainingCosts", 20 },
				{ "masterLessonAchieveResources", 21 },
				{ "masterCardExchangeResources", 22 },
				{ "archivePublishedAt", 23 },
				{ "archiveDisplayType", 24 },
				{ "cardSupplyId", 25 },
				{ "specialTrainingRewardResourceBoxId", 26 },
				{ "initialSpecialTrainingStatus", 27 }
			};
			____stringByteKeys = new byte[28][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardRarityType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("maxPower"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialTrainingPower1BonusFixed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialTrainingPower2BonusFixed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialTrainingPower3BonusFixed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("attr"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("supportUnit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSkillName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialTrainingSkillId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialTrainingSkillName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("prefix"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaPhrase"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("flavorText"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardParameters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialTrainingCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessonAchieveResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterCardExchangeResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("archivePublishedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("archiveDisplayType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSupplyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialTrainingRewardResourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("initialSpecialTrainingStatus")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterCard value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 28) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.cardRarityType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.maxPower);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.specialTrainingPower1BonusFixed);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.specialTrainingPower2BonusFixed);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.specialTrainingPower3BonusFixed);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.attr, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.supportUnit, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.skillId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.cardSkillName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.specialTrainingSkillId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.specialTrainingSkillName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.prefix, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.gachaPhrase, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.flavorText, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.releaseAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardParameter[]>().Serialize(ref bytes, num, value.cardParameters, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialTrainingCost[]>().Serialize(ref bytes, num, value.specialTrainingCosts, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLessonAchieveResource[]>().Serialize(ref bytes, num, value.masterLessonAchieveResources, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExchangeResource[]>().Serialize(ref bytes, num, value.masterCardExchangeResources, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.archivePublishedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.archiveDisplayType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.cardSupplyId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.specialTrainingRewardResourceBoxId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.initialSpecialTrainingStatus, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterCard Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterCard masterCard;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCard = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string initialSpecialTrainingStatus;
				int specialTrainingRewardResourceBoxId;
				int cardSupplyId;
				string archiveDisplayType;
				long archivePublishedAt;
				global::Sekai.MasterCardExchangeResource[] masterCardExchangeResources;
				global::Sekai.MasterMasterLessonAchieveResource[] masterLessonAchieveResources;
				global::Sekai.MasterSpecialTrainingCost[] specialTrainingCosts;
				global::Sekai.MasterCardParameter[] cardParameters;
				long releaseAt;
				string flavorText;
				string gachaPhrase;
				string assetbundleName;
				string prefix;
				string specialTrainingSkillName;
				int? specialTrainingSkillId;
				string cardSkillName;
				int skillId;
				string supportUnit;
				string attr;
				int specialTrainingPower3BonusFixed;
				int specialTrainingPower2BonusFixed;
				int specialTrainingPower1BonusFixed;
				int maxPower;
				string cardRarityType;
				int characterId;
				int seq;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					initialSpecialTrainingStatus = null;
					specialTrainingRewardResourceBoxId = 0;
					cardSupplyId = 0;
					archiveDisplayType = null;
					archivePublishedAt = 0L;
					masterCardExchangeResources = null;
					masterLessonAchieveResources = null;
					specialTrainingCosts = null;
					cardParameters = null;
					releaseAt = 0L;
					flavorText = null;
					gachaPhrase = null;
					assetbundleName = null;
					prefix = null;
					specialTrainingSkillName = null;
					specialTrainingSkillId = null;
					cardSkillName = null;
					skillId = 0;
					supportUnit = null;
					attr = null;
					specialTrainingPower3BonusFixed = 0;
					specialTrainingPower2BonusFixed = 0;
					specialTrainingPower1BonusFixed = 0;
					maxPower = 0;
					cardRarityType = null;
					characterId = 0;
					seq = 0;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 27u)
						{
							switch (value)
							{
							case 27:
								initialSpecialTrainingStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 26:
								specialTrainingRewardResourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 25:
								cardSupplyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 24:
								archiveDisplayType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 23:
								archivePublishedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 22:
								masterCardExchangeResources = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExchangeResource[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 21:
								masterLessonAchieveResources = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLessonAchieveResource[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 20:
								specialTrainingCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialTrainingCost[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 19:
								cardParameters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardParameter[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 18:
								releaseAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 17:
								flavorText = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 16:
								gachaPhrase = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 15:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 14:
								prefix = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 13:
								specialTrainingSkillName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 12:
								specialTrainingSkillId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 11:
								cardSkillName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 10:
								skillId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 9:
								supportUnit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								attr = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								specialTrainingPower3BonusFixed = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 6:
								specialTrainingPower2BonusFixed = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 5:
								specialTrainingPower1BonusFixed = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 4:
								maxPower = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								cardRarityType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					initialSpecialTrainingStatus = null;
					specialTrainingRewardResourceBoxId = 0;
					cardSupplyId = 0;
					archiveDisplayType = null;
					archivePublishedAt = 0L;
					masterCardExchangeResources = null;
					masterLessonAchieveResources = null;
					specialTrainingCosts = null;
					cardParameters = null;
					releaseAt = 0L;
					flavorText = null;
					gachaPhrase = null;
					assetbundleName = null;
					prefix = null;
					specialTrainingSkillName = null;
					specialTrainingSkillId = null;
					cardSkillName = null;
					skillId = 0;
					supportUnit = null;
					attr = null;
					specialTrainingPower3BonusFixed = 0;
					specialTrainingPower2BonusFixed = 0;
					specialTrainingPower1BonusFixed = 0;
					maxPower = 0;
					cardRarityType = null;
					characterId = 0;
					seq = 0;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterCard = new global::Sekai.MasterCard();
				masterCard.id = id;
				masterCard.seq = seq;
				masterCard.characterId = characterId;
				masterCard.cardRarityType = cardRarityType;
				masterCard.maxPower = maxPower;
				masterCard.specialTrainingPower1BonusFixed = specialTrainingPower1BonusFixed;
				masterCard.specialTrainingPower2BonusFixed = specialTrainingPower2BonusFixed;
				masterCard.specialTrainingPower3BonusFixed = specialTrainingPower3BonusFixed;
				masterCard.attr = attr;
				masterCard.supportUnit = supportUnit;
				masterCard.skillId = skillId;
				masterCard.cardSkillName = cardSkillName;
				masterCard.specialTrainingSkillId = specialTrainingSkillId;
				masterCard.specialTrainingSkillName = specialTrainingSkillName;
				masterCard.prefix = prefix;
				masterCard.assetbundleName = assetbundleName;
				masterCard.gachaPhrase = gachaPhrase;
				masterCard.flavorText = flavorText;
				masterCard.releaseAt = releaseAt;
				masterCard.cardParameters = cardParameters;
				masterCard.specialTrainingCosts = specialTrainingCosts;
				masterCard.masterLessonAchieveResources = masterLessonAchieveResources;
				masterCard.masterCardExchangeResources = masterCardExchangeResources;
				masterCard.archivePublishedAt = archivePublishedAt;
				masterCard.archiveDisplayType = archiveDisplayType;
				masterCard.cardSupplyId = cardSupplyId;
				masterCard.specialTrainingRewardResourceBoxId = specialTrainingRewardResourceBoxId;
				masterCard.initialSpecialTrainingStatus = initialSpecialTrainingStatus;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterCard).OnAfterDeserialize();
			}
			return masterCard;
		}
	}
}
