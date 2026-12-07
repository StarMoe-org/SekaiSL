using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiConvertItemFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiConvertItem>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiConvertItemFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiConvertItemTabId", 1 },
				{ "consumeResourceBoxId", 2 },
				{ "mysekaiConvertItemObtainType", 3 },
				{ "externalId", 4 },
				{ "requiredConvertFixtureLevel", 5 },
				{ "convertMinutes", 6 },
				{ "refreshCycle", 7 },
				{ "convertLimit", 8 },
				{ "startAt", 9 },
				{ "endAt", 10 },
				{ "onceConvertLimit", 11 }
			};
			____stringByteKeys = new byte[12][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemTabId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("consumeResourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("externalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requiredConvertFixtureLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("convertMinutes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("refreshCycle"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("convertLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("onceConvertLimit")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiConvertItem value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 12) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiConvertItemTabId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.consumeResourceBoxId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiConvertItemObtainType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.externalId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.requiredConvertFixtureLevel);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.convertMinutes);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.refreshCycle, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.convertLimit);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.onceConvertLimit);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiConvertItem Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiConvertItem masterMysekaiConvertItem;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiConvertItem = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiConvertItemTabId;
				int consumeResourceBoxId;
				string mysekaiConvertItemObtainType;
				int externalId;
				int requiredConvertFixtureLevel;
				int convertMinutes;
				string refreshCycle;
				int convertLimit;
				long startAt;
				long endAt;
				int onceConvertLimit;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiConvertItemTabId = 0;
					consumeResourceBoxId = 0;
					mysekaiConvertItemObtainType = null;
					externalId = 0;
					requiredConvertFixtureLevel = 0;
					convertMinutes = 0;
					refreshCycle = null;
					convertLimit = 0;
					startAt = 0L;
					endAt = 0L;
					onceConvertLimit = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 11u)
						{
							switch (value)
							{
							case 11:
								onceConvertLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 10:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 9:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 8:
								convertLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								refreshCycle = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								convertMinutes = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								requiredConvertFixtureLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								externalId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								mysekaiConvertItemObtainType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								consumeResourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								mysekaiConvertItemTabId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					mysekaiConvertItemTabId = 0;
					consumeResourceBoxId = 0;
					mysekaiConvertItemObtainType = null;
					externalId = 0;
					requiredConvertFixtureLevel = 0;
					convertMinutes = 0;
					refreshCycle = null;
					convertLimit = 0;
					startAt = 0L;
					endAt = 0L;
					onceConvertLimit = 0;
				}
				readSize = num7 - offset;
				masterMysekaiConvertItem = new global::Sekai.ApiData.MasterMysekaiConvertItem();
				masterMysekaiConvertItem.id = id;
				masterMysekaiConvertItem.mysekaiConvertItemTabId = mysekaiConvertItemTabId;
				masterMysekaiConvertItem.consumeResourceBoxId = consumeResourceBoxId;
				masterMysekaiConvertItem.mysekaiConvertItemObtainType = mysekaiConvertItemObtainType;
				masterMysekaiConvertItem.externalId = externalId;
				masterMysekaiConvertItem.requiredConvertFixtureLevel = requiredConvertFixtureLevel;
				masterMysekaiConvertItem.convertMinutes = convertMinutes;
				masterMysekaiConvertItem.refreshCycle = refreshCycle;
				masterMysekaiConvertItem.convertLimit = convertLimit;
				masterMysekaiConvertItem.startAt = startAt;
				masterMysekaiConvertItem.endAt = endAt;
				masterMysekaiConvertItem.onceConvertLimit = onceConvertLimit;
				masterMysekaiConvertItem.OnAfterDeserialize();
			}
			return masterMysekaiConvertItem;
		}
	}
}
