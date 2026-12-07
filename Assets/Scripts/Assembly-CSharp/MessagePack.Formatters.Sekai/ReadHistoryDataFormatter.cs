using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class ReadHistoryDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ReadHistoryData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public ReadHistoryDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "NewsIds", 0 },
				{ "ShopItemIds", 1 },
				{ "Costume3dShopItemGroupIds", 2 },
				{ "BillingShopItemIds", 3 },
				{ "LiveMissionPeriodId", 4 },
				{ "VirtualShopItemIds", 5 },
				{ "AvatarCostumeIds", 6 },
				{ "AvatarAccessoryIds", 7 },
				{ "AvatarCoordinateIds", 8 },
				{ "PenlightIds", 9 },
				{ "AvatarMotionIds", 10 },
				{ "TicketExchangeItemCount", 11 },
				{ "MemberExchangeItemCount", 12 },
				{ "CharacterRankBadge", 13 },
				{ "PaidVirtualLiveShopItemIds", 14 }
			};
			____stringByteKeys = new byte[15][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NewsIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ShopItemIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Costume3dShopItemGroupIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("BillingShopItemIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LiveMissionPeriodId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("VirtualShopItemIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AvatarCostumeIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AvatarAccessoryIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AvatarCoordinateIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PenlightIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AvatarMotionIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TicketExchangeItemCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MemberExchangeItemCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CharacterRankBadge"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PaidVirtualLiveShopItemIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ReadHistoryData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 15) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.NewsIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.ShopItemIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.Costume3dShopItemGroupIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.BillingShopItemIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.LiveMissionPeriodId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.VirtualShopItemIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.AvatarCostumeIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.AvatarAccessoryIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.AvatarCoordinateIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.PenlightIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.AvatarMotionIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.TicketExchangeItemCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MemberExchangeItemCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CharacterRankBadgeSetting>().Serialize(ref bytes, num, value.CharacterRankBadge, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Serialize(ref bytes, num, value.PaidVirtualLiveShopItemIds, formatterResolver);
		}

		public global::Sekai.ReadHistoryData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ReadHistoryData readHistoryData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				readHistoryData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.HashSet<int> newsIds;
				global::System.Collections.Generic.HashSet<int> shopItemIds;
				global::System.Collections.Generic.HashSet<int> costume3dShopItemGroupIds;
				global::System.Collections.Generic.HashSet<int> billingShopItemIds;
				global::System.Collections.Generic.HashSet<int> liveMissionPeriodId;
				global::System.Collections.Generic.HashSet<int> virtualShopItemIds;
				global::System.Collections.Generic.HashSet<int> avatarCostumeIds;
				global::System.Collections.Generic.HashSet<int> avatarAccessoryIds;
				global::System.Collections.Generic.HashSet<int> avatarCoordinateIds;
				global::System.Collections.Generic.HashSet<int> penlightIds;
				global::System.Collections.Generic.HashSet<int> avatarMotionIds;
				int ticketExchangeItemCount;
				int memberExchangeItemCount;
				global::Sekai.CharacterRankBadgeSetting characterRankBadge;
				global::System.Collections.Generic.HashSet<int> paidVirtualLiveShopItemIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					newsIds = null;
					shopItemIds = null;
					costume3dShopItemGroupIds = null;
					billingShopItemIds = null;
					liveMissionPeriodId = null;
					virtualShopItemIds = null;
					avatarCostumeIds = null;
					avatarAccessoryIds = null;
					avatarCoordinateIds = null;
					penlightIds = null;
					avatarMotionIds = null;
					ticketExchangeItemCount = 0;
					memberExchangeItemCount = 0;
					characterRankBadge = null;
					paidVirtualLiveShopItemIds = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 14u)
						{
							switch (value)
							{
							case 14:
								paidVirtualLiveShopItemIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 13:
								characterRankBadge = formatterResolver.GetFormatterWithVerify<global::Sekai.CharacterRankBadgeSetting>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								memberExchangeItemCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 11:
								ticketExchangeItemCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 10:
								avatarMotionIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								penlightIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								avatarCoordinateIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								avatarAccessoryIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								avatarCostumeIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								virtualShopItemIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								liveMissionPeriodId = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								billingShopItemIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								costume3dShopItemGroupIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								shopItemIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								newsIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.HashSet<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					newsIds = null;
					shopItemIds = null;
					costume3dShopItemGroupIds = null;
					billingShopItemIds = null;
					liveMissionPeriodId = null;
					virtualShopItemIds = null;
					avatarCostumeIds = null;
					avatarAccessoryIds = null;
					avatarCoordinateIds = null;
					penlightIds = null;
					avatarMotionIds = null;
					ticketExchangeItemCount = 0;
					memberExchangeItemCount = 0;
					characterRankBadge = null;
					paidVirtualLiveShopItemIds = null;
				}
				readSize = num7 - offset;
				readHistoryData = new global::Sekai.ReadHistoryData();
				readHistoryData.NewsIds = newsIds;
				readHistoryData.ShopItemIds = shopItemIds;
				readHistoryData.Costume3dShopItemGroupIds = costume3dShopItemGroupIds;
				readHistoryData.BillingShopItemIds = billingShopItemIds;
				readHistoryData.LiveMissionPeriodId = liveMissionPeriodId;
				readHistoryData.VirtualShopItemIds = virtualShopItemIds;
				readHistoryData.AvatarCostumeIds = avatarCostumeIds;
				readHistoryData.AvatarAccessoryIds = avatarAccessoryIds;
				readHistoryData.AvatarCoordinateIds = avatarCoordinateIds;
				readHistoryData.PenlightIds = penlightIds;
				readHistoryData.AvatarMotionIds = avatarMotionIds;
				readHistoryData.TicketExchangeItemCount = ticketExchangeItemCount;
				readHistoryData.MemberExchangeItemCount = memberExchangeItemCount;
				readHistoryData.CharacterRankBadge = characterRankBadge;
				readHistoryData.PaidVirtualLiveShopItemIds = paidVirtualLiveShopItemIds;
			}
			return readHistoryData;
		}
	}
}
