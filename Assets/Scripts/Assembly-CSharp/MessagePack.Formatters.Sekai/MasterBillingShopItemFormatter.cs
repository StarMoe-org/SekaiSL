using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterBillingShopItemFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterBillingShopItem>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterBillingShopItemFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "seq", 1 },
				{ "billingShopItemType", 2 },
				{ "billingProductGroupId", 3 },
				{ "name", 4 },
				{ "description", 5 },
				{ "assetbundleName", 6 },
				{ "resourceBoxId", 7 },
				{ "bonusResourceBoxId", 8 },
				{ "startAt", 9 },
				{ "endAt", 10 },
				{ "billableLimitType", 11 },
				{ "billableLimitValue", 12 },
				{ "billableLimitResetIntervalType", 13 },
				{ "billableLimitResetIntervalValue", 14 },
				{ "label", 15 },
				{ "livePoint", 16 },
				{ "purchaseOption", 17 },
				{ "saleType", 18 }
			};
			____stringByteKeys = new byte[19][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopItemType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingProductGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bonusResourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billableLimitType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billableLimitValue"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billableLimitResetIntervalType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billableLimitResetIntervalValue"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("label"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("livePoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("purchaseOption"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("saleType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterBillingShopItem value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 19) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.billingShopItemType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.billingProductGroupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.bonusResourceBoxId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.billableLimitType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.billableLimitValue);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.billableLimitResetIntervalType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.billableLimitResetIntervalValue);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.label, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.livePoint);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.purchaseOption, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.saleType, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterBillingShopItem Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterBillingShopItem masterBillingShopItem;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterBillingShopItem = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string saleType;
				string purchaseOption;
				int livePoint;
				string label;
				int billableLimitResetIntervalValue;
				string billableLimitResetIntervalType;
				int billableLimitValue;
				string billableLimitType;
				long endAt;
				long startAt;
				int? bonusResourceBoxId;
				int resourceBoxId;
				string assetbundleName;
				string description;
				string name;
				int billingProductGroupId;
				string billingShopItemType;
				int seq;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					saleType = null;
					purchaseOption = null;
					livePoint = 0;
					label = null;
					billableLimitResetIntervalValue = 0;
					billableLimitResetIntervalType = null;
					billableLimitValue = 0;
					billableLimitType = null;
					endAt = 0L;
					startAt = 0L;
					bonusResourceBoxId = null;
					resourceBoxId = 0;
					assetbundleName = null;
					description = null;
					name = null;
					billingProductGroupId = 0;
					billingShopItemType = null;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 18u)
						{
							switch (value)
							{
							case 18:
								saleType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 17:
								purchaseOption = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 16:
								livePoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 15:
								label = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 14:
								billableLimitResetIntervalValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 13:
								billableLimitResetIntervalType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 12:
								billableLimitValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 11:
								billableLimitType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 10:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 9:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 8:
								bonusResourceBoxId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 6:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								billingProductGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								billingShopItemType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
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
					saleType = null;
					purchaseOption = null;
					livePoint = 0;
					label = null;
					billableLimitResetIntervalValue = 0;
					billableLimitResetIntervalType = null;
					billableLimitValue = 0;
					billableLimitType = null;
					endAt = 0L;
					startAt = 0L;
					bonusResourceBoxId = null;
					resourceBoxId = 0;
					assetbundleName = null;
					description = null;
					name = null;
					billingProductGroupId = 0;
					billingShopItemType = null;
					seq = 0;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterBillingShopItem = new global::Sekai.MasterBillingShopItem();
				masterBillingShopItem.id = id;
				masterBillingShopItem.seq = seq;
				masterBillingShopItem.billingShopItemType = billingShopItemType;
				masterBillingShopItem.billingProductGroupId = billingProductGroupId;
				masterBillingShopItem.name = name;
				masterBillingShopItem.description = description;
				masterBillingShopItem.assetbundleName = assetbundleName;
				masterBillingShopItem.resourceBoxId = resourceBoxId;
				masterBillingShopItem.bonusResourceBoxId = bonusResourceBoxId;
				masterBillingShopItem.startAt = startAt;
				masterBillingShopItem.endAt = endAt;
				masterBillingShopItem.billableLimitType = billableLimitType;
				masterBillingShopItem.billableLimitValue = billableLimitValue;
				masterBillingShopItem.billableLimitResetIntervalType = billableLimitResetIntervalType;
				masterBillingShopItem.billableLimitResetIntervalValue = billableLimitResetIntervalValue;
				masterBillingShopItem.label = label;
				masterBillingShopItem.livePoint = livePoint;
				masterBillingShopItem.purchaseOption = purchaseOption;
				masterBillingShopItem.saleType = saleType;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterBillingShopItem).OnAfterDeserialize();
			}
			return masterBillingShopItem;
		}
	}
}
