using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterCostume3DShopItemFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterCostume3DShopItem>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCostume3DShopItemFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "name", 1 },
				{ "groupId", 2 },
				{ "seq", 3 },
				{ "headCostume3dId", 4 },
				{ "bodyCostume3dId", 5 },
				{ "releaseConditionId", 6 },
				{ "startAt", 7 },
				{ "endAt", 8 },
				{ "costs", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("groupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("headCostume3dId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bodyCostume3dId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costs")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterCostume3DShopItem value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.groupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.headCostume3dId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bodyCostume3dId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<long?>().Serialize(ref bytes, num, value.endAt, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3dShopItemCost[]>().Serialize(ref bytes, num, value.costs, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterCostume3DShopItem Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterCostume3DShopItem masterCostume3DShopItem;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCostume3DShopItem = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long? endAt;
				global::Sekai.MasterCostume3dShopItemCost[] costs;
				long startAt;
				int releaseConditionId;
				int bodyCostume3dId;
				int headCostume3dId;
				int seq;
				int groupId;
				string name;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					endAt = null;
					costs = null;
					startAt = 0L;
					releaseConditionId = 0;
					bodyCostume3dId = 0;
					headCostume3dId = 0;
					seq = 0;
					groupId = 0;
					name = null;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								costs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3dShopItemCost[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								endAt = formatterResolver.GetFormatterWithVerify<long?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 6:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 5:
								bodyCostume3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 4:
								headCostume3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								groupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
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
					costs = null;
					startAt = 0L;
					releaseConditionId = 0;
					bodyCostume3dId = 0;
					headCostume3dId = 0;
					seq = 0;
					groupId = 0;
					name = null;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterCostume3DShopItem = new global::Sekai.MasterCostume3DShopItem();
				masterCostume3DShopItem.id = id;
				masterCostume3DShopItem.name = name;
				masterCostume3DShopItem.endAt = endAt;
				masterCostume3DShopItem.groupId = groupId;
				masterCostume3DShopItem.seq = seq;
				masterCostume3DShopItem.headCostume3dId = headCostume3dId;
				masterCostume3DShopItem.bodyCostume3dId = bodyCostume3dId;
				masterCostume3DShopItem.releaseConditionId = releaseConditionId;
				masterCostume3DShopItem.startAt = startAt;
				masterCostume3DShopItem.costs = costs;
				masterCostume3DShopItem.OnAfterDeserialize();
			}
			return masterCostume3DShopItem;
		}
	}
}
