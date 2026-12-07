using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterWorldBloomSupportDeckBonusFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterWorldBloomSupportDeckBonusFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "cardRarityType", 0 },
				{ "worldBloomSupportDeckCharacterBonuses", 1 },
				{ "worldBloomSupportDeckMasterRankBonuses", 2 },
				{ "worldBloomSupportDeckSkillLevelBonuses", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardRarityType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomSupportDeckCharacterBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomSupportDeckMasterRankBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomSupportDeckSkillLevelBonuses")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.cardRarityType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckCharacterBonuses, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckMasterRankBonuses, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckSkillLevelBonuses, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus masterWorldBloomSupportDeckBonus;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterWorldBloomSupportDeckBonus = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string cardRarityType;
				global::Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonus[] worldBloomSupportDeckCharacterBonuses;
				global::Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonus[] worldBloomSupportDeckMasterRankBonuses;
				global::Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonus[] worldBloomSupportDeckSkillLevelBonuses;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					cardRarityType = null;
					worldBloomSupportDeckCharacterBonuses = null;
					worldBloomSupportDeckMasterRankBonuses = null;
					worldBloomSupportDeckSkillLevelBonuses = null;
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
								worldBloomSupportDeckSkillLevelBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								worldBloomSupportDeckMasterRankBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								worldBloomSupportDeckCharacterBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								cardRarityType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					cardRarityType = null;
					worldBloomSupportDeckCharacterBonuses = null;
					worldBloomSupportDeckMasterRankBonuses = null;
					worldBloomSupportDeckSkillLevelBonuses = null;
				}
				readSize = num7 - offset;
				masterWorldBloomSupportDeckBonus = new global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus();
				masterWorldBloomSupportDeckBonus.cardRarityType = cardRarityType;
				masterWorldBloomSupportDeckBonus.worldBloomSupportDeckCharacterBonuses = worldBloomSupportDeckCharacterBonuses;
				masterWorldBloomSupportDeckBonus.worldBloomSupportDeckMasterRankBonuses = worldBloomSupportDeckMasterRankBonuses;
				masterWorldBloomSupportDeckBonus.worldBloomSupportDeckSkillLevelBonuses = worldBloomSupportDeckSkillLevelBonuses;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterWorldBloomSupportDeckBonus).OnAfterDeserialize();
			}
			return masterWorldBloomSupportDeckBonus;
		}
	}
}
