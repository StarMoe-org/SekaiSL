using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class ReadHistoryData
	{
		private static ReadHistoryData cache;

		[global::MessagePack.KeyAttribute("NewsIds")]
		public global::System.Collections.Generic.HashSet<int> NewsIds { get; set; }

		[global::MessagePack.KeyAttribute("ShopItemIds")]
		public global::System.Collections.Generic.HashSet<int> ShopItemIds { get; set; }

		[global::MessagePack.KeyAttribute("Costume3dShopItemGroupIds")]
		public global::System.Collections.Generic.HashSet<int> Costume3dShopItemGroupIds { get; set; }

		[global::MessagePack.KeyAttribute("BillingShopItemIds")]
		public global::System.Collections.Generic.HashSet<int> BillingShopItemIds { get; set; }

		[global::MessagePack.KeyAttribute("LiveMissionPeriodId")]
		public global::System.Collections.Generic.HashSet<int> LiveMissionPeriodId { get; set; }

		[global::MessagePack.KeyAttribute("VirtualShopItemIds")]
		public global::System.Collections.Generic.HashSet<int> VirtualShopItemIds { get; set; }

		[global::MessagePack.KeyAttribute("AvatarCostumeIds")]
		public global::System.Collections.Generic.HashSet<int> AvatarCostumeIds { get; set; }

		[global::MessagePack.KeyAttribute("AvatarAccessoryIds")]
		public global::System.Collections.Generic.HashSet<int> AvatarAccessoryIds { get; set; }

		[global::MessagePack.KeyAttribute("AvatarCoordinateIds")]
		public global::System.Collections.Generic.HashSet<int> AvatarCoordinateIds { get; set; }

		[global::MessagePack.KeyAttribute("PenlightIds")]
		public global::System.Collections.Generic.HashSet<int> PenlightIds { get; set; }

		[global::MessagePack.KeyAttribute("AvatarMotionIds")]
		public global::System.Collections.Generic.HashSet<int> AvatarMotionIds { get; set; }

		[global::MessagePack.KeyAttribute("TicketExchangeItemCount")]
		public int TicketExchangeItemCount { get; set; }

		[global::MessagePack.KeyAttribute("MemberExchangeItemCount")]
		public int MemberExchangeItemCount { get; set; }

		[global::MessagePack.KeyAttribute("CharacterRankBadge")]
		public CharacterRankBadgeSetting CharacterRankBadge { get; set; }

		[global::MessagePack.KeyAttribute("PaidVirtualLiveShopItemIds")]
		public global::System.Collections.Generic.HashSet<int> PaidVirtualLiveShopItemIds { get; set; }

		private void Initialize()
		{
			if (NewsIds == null)
			{
				NewsIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (ShopItemIds == null)
			{
				ShopItemIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (Costume3dShopItemGroupIds == null)
			{
				Costume3dShopItemGroupIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (BillingShopItemIds == null)
			{
				BillingShopItemIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (LiveMissionPeriodId == null)
			{
				LiveMissionPeriodId = new global::System.Collections.Generic.HashSet<int>();
			}
			if (VirtualShopItemIds == null)
			{
				VirtualShopItemIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (AvatarCostumeIds == null)
			{
				AvatarCostumeIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (AvatarAccessoryIds == null)
			{
				AvatarAccessoryIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (AvatarCoordinateIds == null)
			{
				AvatarCoordinateIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (PenlightIds == null)
			{
				PenlightIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (AvatarMotionIds == null)
			{
				AvatarMotionIds = new global::System.Collections.Generic.HashSet<int>();
			}
			if (CharacterRankBadge == null)
			{
				CharacterRankBadgeSetting characterRankBadgeSetting = new CharacterRankBadgeSetting();
				characterRankBadgeSetting.BadgeSum = 0;
				characterRankBadgeSetting.IsDisplay = false;
				CharacterRankBadge = characterRankBadgeSetting;
			}
			if (PaidVirtualLiveShopItemIds == null)
			{
				PaidVirtualLiveShopItemIds = new global::System.Collections.Generic.HashSet<int>();
			}
		}

		public static ReadHistoryData LoadFromStorage()
		{
			ReadHistoryData readHistoryData = cache;
			if (readHistoryData == null)
			{
				ReadHistoryData readHistoryData2 = PersistentDataUtility.Load<ReadHistoryData>();
				if (readHistoryData2 == null)
				{
					readHistoryData2 = new ReadHistoryData();
				}
				cache = readHistoryData2;
				readHistoryData = cache;
			}
			readHistoryData.Initialize();
			return cache;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(ReadHistoryData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}
	}
}
