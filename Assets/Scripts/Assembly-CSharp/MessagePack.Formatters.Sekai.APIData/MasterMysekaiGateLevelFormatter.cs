using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiGateLevelFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiGateLevel>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiGateLevelFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiGateId", 1 },
				{ "level", 2 },
				{ "mysekaiGateMaterialGroupId", 3 },
				{ "mysekaiGateCharacterVisitCountRateId", 4 },
				{ "powerBonusRate", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("level"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateMaterialGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCharacterVisitCountRateId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("powerBonusRate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiGateLevel value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiGateId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.level);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiGateMaterialGroupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiGateCharacterVisitCountRateId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.powerBonusRate);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiGateLevel Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiGateLevel masterMysekaiGateLevel;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiGateLevel = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiGateId;
				float powerBonusRate;
				int level;
				int mysekaiGateMaterialGroupId;
				int mysekaiGateCharacterVisitCountRateId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					mysekaiGateId = 0;
					powerBonusRate = 0f;
					level = 0;
					mysekaiGateMaterialGroupId = 0;
					mysekaiGateCharacterVisitCountRateId = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								powerBonusRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							case 4:
								mysekaiGateCharacterVisitCountRateId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								mysekaiGateMaterialGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								level = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								mysekaiGateId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					mysekaiGateId = 0;
					powerBonusRate = 0f;
					level = 0;
					mysekaiGateMaterialGroupId = 0;
					mysekaiGateCharacterVisitCountRateId = 0;
				}
				readSize = num6 - offset;
				masterMysekaiGateLevel = new global::Sekai.ApiData.MasterMysekaiGateLevel();
				masterMysekaiGateLevel.id = id;
				masterMysekaiGateLevel.mysekaiGateId = mysekaiGateId;
				masterMysekaiGateLevel.powerBonusRate = powerBonusRate;
				masterMysekaiGateLevel.level = level;
				masterMysekaiGateLevel.mysekaiGateMaterialGroupId = mysekaiGateMaterialGroupId;
				masterMysekaiGateLevel.mysekaiGateCharacterVisitCountRateId = mysekaiGateCharacterVisitCountRateId;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterMysekaiGateLevel).OnAfterDeserialize();
			}
			return masterMysekaiGateLevel;
		}
	}
}
