using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterBillingShopItemGroupFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterBillingShopItemGroup>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterBillingShopItemGroupFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "name", 1 },
				{ "assetbundleName", 2 },
				{ "seq", 3 },
				{ "billingShopItemIds", 4 },
				{ "billingShopItemType", 5 },
				{ "mysekaiLiveMissionRewardGameCharacterGroupId", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopItemIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopItemType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiLiveMissionRewardGameCharacterGroupId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterBillingShopItemGroup value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.billingShopItemIds, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.billingShopItemType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiLiveMissionRewardGameCharacterGroupId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterBillingShopItemGroup Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterBillingShopItemGroup masterBillingShopItemGroup;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterBillingShopItemGroup = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string name;
				string assetbundleName;
				int seq;
				int[] billingShopItemIds;
				string billingShopItemType;
				int mysekaiLiveMissionRewardGameCharacterGroupId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					name = null;
					assetbundleName = null;
					seq = 0;
					billingShopItemIds = null;
					billingShopItemType = null;
					mysekaiLiveMissionRewardGameCharacterGroupId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								mysekaiLiveMissionRewardGameCharacterGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								billingShopItemType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								billingShopItemIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					name = null;
					assetbundleName = null;
					seq = 0;
					billingShopItemIds = null;
					billingShopItemType = null;
					mysekaiLiveMissionRewardGameCharacterGroupId = 0;
				}
				readSize = num7 - offset;
				masterBillingShopItemGroup = new global::Sekai.MasterBillingShopItemGroup();
				masterBillingShopItemGroup.id = id;
				masterBillingShopItemGroup.name = name;
				masterBillingShopItemGroup.assetbundleName = assetbundleName;
				masterBillingShopItemGroup.seq = seq;
				masterBillingShopItemGroup.billingShopItemIds = billingShopItemIds;
				masterBillingShopItemGroup.billingShopItemType = billingShopItemType;
				masterBillingShopItemGroup.mysekaiLiveMissionRewardGameCharacterGroupId = mysekaiLiveMissionRewardGameCharacterGroupId;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterBillingShopItemGroup).OnAfterDeserialize();
			}
			return masterBillingShopItemGroup;
		}
	}
}
