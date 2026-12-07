using MessagePack;
using Sekai.Utility;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBillingShopItemGroup : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("billingShopItemIds")]
		public int[] billingShopItemIds;

		[global::MessagePack.KeyAttribute("billingShopItemType")]
		public string billingShopItemType;

		[global::MessagePack.KeyAttribute("mysekaiLiveMissionRewardGameCharacterGroupId")]
		public int mysekaiLiveMissionRewardGameCharacterGroupId;

		[global::MessagePack.IgnoreMemberAttribute]
		private MasterBillingShopItem[] masterBillingShopItems;

		[global::MessagePack.IgnoreMemberAttribute]
		public MasterBillingShopItem[] GetMasterBillingShopItems
		{
			get
			{
				MasterBillingShopItem[] array = masterBillingShopItems;
				if (array == null)
				{
					masterBillingShopItems = global::Sekai.Utility.CrystalShopUtility.GetMasterBillingShopItems(this);
					array = masterBillingShopItems;
				}
				return array;
			}
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
