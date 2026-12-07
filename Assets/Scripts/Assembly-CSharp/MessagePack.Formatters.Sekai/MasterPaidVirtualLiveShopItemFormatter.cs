using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterPaidVirtualLiveShopItemFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterPaidVirtualLiveShopItem>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterPaidVirtualLiveShopItemFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "seq", 1 },
				{ "name", 2 },
				{ "resourceBoxId", 3 },
				{ "paidVirtualLiveShopItemPurchaseType", 4 },
				{ "assetbundleName", 5 },
				{ "description", 6 },
				{ "paidVirtualLiveShopItemGroupId", 7 },
				{ "paidVirtualLiveShopCosts", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopItemPurchaseType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopItemGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopCosts")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterPaidVirtualLiveShopItem value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.paidVirtualLiveShopItemPurchaseType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.paidVirtualLiveShopItemGroupId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLiveShopCost[]>().Serialize(ref bytes, num, value.paidVirtualLiveShopCosts, formatterResolver);
		}

		public global::Sekai.MasterPaidVirtualLiveShopItem Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterPaidVirtualLiveShopItem masterPaidVirtualLiveShopItem;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterPaidVirtualLiveShopItem = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.MasterPaidVirtualLiveShopCost[] paidVirtualLiveShopCosts;
				int? paidVirtualLiveShopItemGroupId;
				string description;
				string assetbundleName;
				string paidVirtualLiveShopItemPurchaseType;
				int resourceBoxId;
				string name;
				int seq;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					paidVirtualLiveShopCosts = null;
					paidVirtualLiveShopItemGroupId = null;
					description = null;
					assetbundleName = null;
					paidVirtualLiveShopItemPurchaseType = null;
					resourceBoxId = 0;
					name = null;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								paidVirtualLiveShopCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLiveShopCost[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								paidVirtualLiveShopItemGroupId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								paidVirtualLiveShopItemPurchaseType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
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
					paidVirtualLiveShopCosts = null;
					paidVirtualLiveShopItemGroupId = null;
					description = null;
					assetbundleName = null;
					paidVirtualLiveShopItemPurchaseType = null;
					resourceBoxId = 0;
					name = null;
					seq = 0;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterPaidVirtualLiveShopItem = new global::Sekai.MasterPaidVirtualLiveShopItem();
				masterPaidVirtualLiveShopItem.id = id;
				masterPaidVirtualLiveShopItem.seq = seq;
				masterPaidVirtualLiveShopItem.name = name;
				masterPaidVirtualLiveShopItem.resourceBoxId = resourceBoxId;
				masterPaidVirtualLiveShopItem.paidVirtualLiveShopItemPurchaseType = paidVirtualLiveShopItemPurchaseType;
				masterPaidVirtualLiveShopItem.assetbundleName = assetbundleName;
				masterPaidVirtualLiveShopItem.description = description;
				masterPaidVirtualLiveShopItem.paidVirtualLiveShopItemGroupId = paidVirtualLiveShopItemGroupId;
				masterPaidVirtualLiveShopItem.paidVirtualLiveShopCosts = paidVirtualLiveShopCosts;
			}
			return masterPaidVirtualLiveShopItem;
		}
	}
}
