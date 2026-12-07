using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterVirtualItemFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterVirtualItem>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterVirtualItemFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "virtualItemCategory", 1 },
				{ "seq", 2 },
				{ "priority", 3 },
				{ "name", 4 },
				{ "assetbundleName", 5 },
				{ "costVirtualCoin", 6 },
				{ "costJewel", 7 },
				{ "effectAssetbundleName", 8 },
				{ "effectExpressionType", 9 },
				{ "virtualItemLabelType", 10 },
				{ "startAt", 11 },
				{ "endAt", 12 },
				{ "gameCharacterUnitId", 13 },
				{ "unit", 14 },
				{ "subGameCharacterId", 15 },
				{ "virtualItemType", 16 }
			};
			____stringByteKeys = new byte[17][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItemCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("priority"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costVirtualCoin"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costJewel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("effectAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("effectExpressionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItemLabelType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("subGameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItemType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterVirtualItem value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 17) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualItemCategory, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.priority);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.costVirtualCoin);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.costJewel);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.effectAssetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.effectExpressionType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualItemLabelType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += formatterResolver.GetFormatterWithVerify<long?>().Serialize(ref bytes, num, value.endAt, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.subGameCharacterId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualItemType, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterVirtualItem Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterVirtualItem masterVirtualItem;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterVirtualItem = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long? endAt;
				string virtualItemType;
				int subGameCharacterId;
				string unit;
				int gameCharacterUnitId;
				long startAt;
				string virtualItemLabelType;
				string effectExpressionType;
				string effectAssetbundleName;
				int costJewel;
				int costVirtualCoin;
				string assetbundleName;
				string name;
				int priority;
				int seq;
				string virtualItemCategory;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					endAt = null;
					virtualItemType = null;
					subGameCharacterId = 0;
					unit = null;
					gameCharacterUnitId = 0;
					startAt = 0L;
					virtualItemLabelType = null;
					effectExpressionType = null;
					effectAssetbundleName = null;
					costJewel = 0;
					costVirtualCoin = 0;
					assetbundleName = null;
					name = null;
					priority = 0;
					seq = 0;
					virtualItemCategory = null;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 16u)
						{
							switch (value)
							{
							case 16:
								virtualItemType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 15:
								subGameCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 14:
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 13:
								gameCharacterUnitId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 12:
								endAt = formatterResolver.GetFormatterWithVerify<long?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 11:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 10:
								virtualItemLabelType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 9:
								effectExpressionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								effectAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								costJewel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 6:
								costVirtualCoin = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 5:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								priority = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								virtualItemCategory = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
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
					endAt = null;
					virtualItemType = null;
					subGameCharacterId = 0;
					unit = null;
					gameCharacterUnitId = 0;
					startAt = 0L;
					virtualItemLabelType = null;
					effectExpressionType = null;
					effectAssetbundleName = null;
					costJewel = 0;
					costVirtualCoin = 0;
					assetbundleName = null;
					name = null;
					priority = 0;
					seq = 0;
					virtualItemCategory = null;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterVirtualItem = new global::Sekai.MasterVirtualItem();
				masterVirtualItem.id = id;
				masterVirtualItem.virtualItemCategory = virtualItemCategory;
				masterVirtualItem.seq = seq;
				masterVirtualItem.priority = priority;
				masterVirtualItem.name = name;
				masterVirtualItem.assetbundleName = assetbundleName;
				masterVirtualItem.costVirtualCoin = costVirtualCoin;
				masterVirtualItem.costJewel = costJewel;
				masterVirtualItem.effectAssetbundleName = effectAssetbundleName;
				masterVirtualItem.effectExpressionType = effectExpressionType;
				masterVirtualItem.virtualItemLabelType = virtualItemLabelType;
				masterVirtualItem.startAt = startAt;
				masterVirtualItem.endAt = endAt;
				masterVirtualItem.gameCharacterUnitId = gameCharacterUnitId;
				masterVirtualItem.unit = unit;
				masterVirtualItem.subGameCharacterId = subGameCharacterId;
				masterVirtualItem.virtualItemType = virtualItemType;
				masterVirtualItem.OnAfterDeserialize();
			}
			return masterVirtualItem;
		}
	}
}
