using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterVirtualShopItemFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterVirtualShopItem>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterVirtualShopItemFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "virtualShopId", 1 },
				{ "virtualShopItemType", 2 },
				{ "seq", 3 },
				{ "resourceBoxId", 4 },
				{ "costVirtualCoin", 5 },
				{ "costPaidJewel", 6 },
				{ "costJewel", 7 },
				{ "startAt", 8 },
				{ "endAt", 9 },
				{ "limitValue", 10 },
				{ "virtualShopItemFirstPurchaseBonusId", 11 },
				{ "bonusResourceBoxId", 12 }
			};
			____stringByteKeys = new byte[13][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShopId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShopItemType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costVirtualCoin"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costPaidJewel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costJewel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitValue"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShopItemFirstPurchaseBonusId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bonusResourceBoxId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterVirtualShopItem value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 13) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualShopId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualShopItemType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.costVirtualCoin, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.costPaidJewel, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.costJewel, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += formatterResolver.GetFormatterWithVerify<long?>().Serialize(ref bytes, num, value.endAt, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.limitValue, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualShopItemFirstPurchaseBonusId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bonusResourceBoxId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterVirtualShopItem Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterVirtualShopItem masterVirtualShopItem;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterVirtualShopItem = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long? endAt;
				int bonusResourceBoxId;
				int virtualShopItemFirstPurchaseBonusId;
				int? limitValue;
				long startAt;
				int? costJewel;
				int resourceBoxId;
				int seq;
				int? costPaidJewel;
				int? costVirtualCoin;
				string virtualShopItemType;
				int virtualShopId;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					endAt = null;
					bonusResourceBoxId = 0;
					virtualShopItemFirstPurchaseBonusId = 0;
					limitValue = null;
					startAt = 0L;
					costJewel = null;
					resourceBoxId = 0;
					seq = 0;
					costPaidJewel = null;
					costVirtualCoin = null;
					virtualShopItemType = null;
					virtualShopId = 0;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 12u)
						{
							switch (value)
							{
							case 12:
								bonusResourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 11:
								virtualShopItemFirstPurchaseBonusId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 10:
								limitValue = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 9:
								endAt = formatterResolver.GetFormatterWithVerify<long?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 7:
								costJewel = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								costPaidJewel = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								costVirtualCoin = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								virtualShopItemType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								virtualShopId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					bonusResourceBoxId = 0;
					virtualShopItemFirstPurchaseBonusId = 0;
					limitValue = null;
					startAt = 0L;
					costJewel = null;
					resourceBoxId = 0;
					seq = 0;
					costPaidJewel = null;
					costVirtualCoin = null;
					virtualShopItemType = null;
					virtualShopId = 0;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterVirtualShopItem = new global::Sekai.MasterVirtualShopItem();
				masterVirtualShopItem.id = id;
				masterVirtualShopItem.virtualShopId = virtualShopId;
				masterVirtualShopItem.virtualShopItemType = virtualShopItemType;
				masterVirtualShopItem.costVirtualCoin = costVirtualCoin;
				masterVirtualShopItem.costPaidJewel = costPaidJewel;
				masterVirtualShopItem.seq = seq;
				masterVirtualShopItem.resourceBoxId = resourceBoxId;
				masterVirtualShopItem.costJewel = costJewel;
				masterVirtualShopItem.startAt = startAt;
				masterVirtualShopItem.endAt = endAt;
				masterVirtualShopItem.limitValue = limitValue;
				masterVirtualShopItem.virtualShopItemFirstPurchaseBonusId = virtualShopItemFirstPurchaseBonusId;
				masterVirtualShopItem.bonusResourceBoxId = bonusResourceBoxId;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterVirtualShopItem).OnAfterDeserialize();
			}
			return masterVirtualShopItem;
		}
	}
}
