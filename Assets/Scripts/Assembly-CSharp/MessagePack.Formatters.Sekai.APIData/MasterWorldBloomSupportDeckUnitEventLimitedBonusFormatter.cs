using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterWorldBloomSupportDeckUnitEventLimitedBonusFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterWorldBloomSupportDeckUnitEventLimitedBonusFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "eventId", 1 },
				{ "gameCharacterId", 2 },
				{ "cardId", 3 },
				{ "bonusRate", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bonusRate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.cardId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.bonusRate);
		}

		public global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus masterWorldBloomSupportDeckUnitEventLimitedBonus;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterWorldBloomSupportDeckUnitEventLimitedBonus = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int eventId;
				float bonusRate;
				int gameCharacterId;
				int cardId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					eventId = 0;
					bonusRate = 0f;
					gameCharacterId = 0;
					cardId = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								bonusRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							case 3:
								cardId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								gameCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								eventId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					id = 0;
					eventId = 0;
					bonusRate = 0f;
					gameCharacterId = 0;
					cardId = 0;
				}
				readSize = num6 - offset;
				masterWorldBloomSupportDeckUnitEventLimitedBonus = new global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus();
				masterWorldBloomSupportDeckUnitEventLimitedBonus.id = id;
				masterWorldBloomSupportDeckUnitEventLimitedBonus.eventId = eventId;
				masterWorldBloomSupportDeckUnitEventLimitedBonus.bonusRate = bonusRate;
				masterWorldBloomSupportDeckUnitEventLimitedBonus.gameCharacterId = gameCharacterId;
				masterWorldBloomSupportDeckUnitEventLimitedBonus.cardId = cardId;
			}
			return masterWorldBloomSupportDeckUnitEventLimitedBonus;
		}
	}
}
