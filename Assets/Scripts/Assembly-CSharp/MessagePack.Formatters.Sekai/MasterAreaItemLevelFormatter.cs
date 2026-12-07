using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterAreaItemLevelFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterAreaItemLevel>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterAreaItemLevelFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "areaItemId", 0 },
				{ "level", 1 },
				{ "targetUnit", 2 },
				{ "targetCardAttr", 3 },
				{ "targetGameCharacterId", 4 },
				{ "power1BonusRate", 5 },
				{ "power2BonusRate", 6 },
				{ "power3BonusRate", 7 },
				{ "power1AllMatchBonusRate", 8 },
				{ "power2AllMatchBonusRate", 9 },
				{ "power3AllMatchBonusRate", 10 },
				{ "sentence", 11 }
			};
			____stringByteKeys = new byte[12][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItemId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("level"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("targetUnit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("targetCardAttr"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("targetGameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power1BonusRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power2BonusRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power3BonusRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power1AllMatchBonusRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power2AllMatchBonusRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power3AllMatchBonusRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("sentence")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterAreaItemLevel value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 12) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.areaItemId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.level);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.targetUnit, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.targetCardAttr, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.targetGameCharacterId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.power1BonusRate);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.power2BonusRate);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.power3BonusRate);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<float?>().Serialize(ref bytes, num, value.power1AllMatchBonusRate, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += formatterResolver.GetFormatterWithVerify<float?>().Serialize(ref bytes, num, value.power2AllMatchBonusRate, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += formatterResolver.GetFormatterWithVerify<float?>().Serialize(ref bytes, num, value.power3AllMatchBonusRate, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.sentence, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterAreaItemLevel Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterAreaItemLevel masterAreaItemLevel;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterAreaItemLevel = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string sentence;
				float? power3AllMatchBonusRate;
				float? power2AllMatchBonusRate;
				float? power1AllMatchBonusRate;
				float power3BonusRate;
				int targetGameCharacterId;
				float power2BonusRate;
				float power1BonusRate;
				string targetCardAttr;
				string targetUnit;
				int level;
				int areaItemId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					sentence = null;
					power3AllMatchBonusRate = null;
					power2AllMatchBonusRate = null;
					power1AllMatchBonusRate = null;
					power3BonusRate = 0f;
					targetGameCharacterId = 0;
					power2BonusRate = 0f;
					power1BonusRate = 0f;
					targetCardAttr = null;
					targetUnit = null;
					level = 0;
					areaItemId = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 11u)
						{
							switch (value)
							{
							case 11:
								sentence = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 10:
								power3AllMatchBonusRate = formatterResolver.GetFormatterWithVerify<float?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 9:
								power2AllMatchBonusRate = formatterResolver.GetFormatterWithVerify<float?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								power1AllMatchBonusRate = formatterResolver.GetFormatterWithVerify<float?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								power3BonusRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num6 + num5, out readSize);
								break;
							case 6:
								power2BonusRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num6 + num5, out readSize);
								break;
							case 5:
								power1BonusRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num6 + num5, out readSize);
								break;
							case 4:
								targetGameCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								targetCardAttr = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								targetUnit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								level = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							default:
								areaItemId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					sentence = null;
					power3AllMatchBonusRate = null;
					power2AllMatchBonusRate = null;
					power1AllMatchBonusRate = null;
					power3BonusRate = 0f;
					targetGameCharacterId = 0;
					power2BonusRate = 0f;
					power1BonusRate = 0f;
					targetCardAttr = null;
					targetUnit = null;
					level = 0;
					areaItemId = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterAreaItemLevel = new global::Sekai.MasterAreaItemLevel();
				masterAreaItemLevel.areaItemId = areaItemId;
				masterAreaItemLevel.level = level;
				masterAreaItemLevel.targetUnit = targetUnit;
				masterAreaItemLevel.targetCardAttr = targetCardAttr;
				masterAreaItemLevel.power1BonusRate = power1BonusRate;
				masterAreaItemLevel.power2BonusRate = power2BonusRate;
				masterAreaItemLevel.targetGameCharacterId = targetGameCharacterId;
				masterAreaItemLevel.power3BonusRate = power3BonusRate;
				masterAreaItemLevel.power1AllMatchBonusRate = power1AllMatchBonusRate;
				masterAreaItemLevel.power2AllMatchBonusRate = power2AllMatchBonusRate;
				masterAreaItemLevel.power3AllMatchBonusRate = power3AllMatchBonusRate;
				masterAreaItemLevel.sentence = sentence;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterAreaItemLevel).OnAfterDeserialize();
			}
			return masterAreaItemLevel;
		}
	}
}
