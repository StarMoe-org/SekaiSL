using CP;

namespace Sekai.UI
{
	public abstract class MusicShopCellDataBase : IMusicShopCellData
	{
		protected global::Sekai.MasterResourceBox resourceBox;

		public abstract long PublishedAt { get; }

		public global::Sekai.MasterMusicAllModel MusicAll { get; set; }

		public global::Sekai.UserShopItem UserData { get; set; }

		public bool IsNew { get; set; }

		public int ShopId { get; set; }

		public global::Sekai.MasterShopItem MasterShopItem { get; set; }

		public global::Sekai.MasterShopItemModel ShopItem { get; private set; }

		public global::Sekai.MusicDifficulty SelectedMusicDifficulty { get; set; }

		public global::Sekai.MasterMusicDifficultyModel MasterMusicDifficulty => MusicAll.GetMasterMusicDifficulty(SelectedMusicDifficulty);

		public virtual void Setup(int shopId, global::Sekai.UserShopItem userData)
		{
			UserData = userData;
			ShopId = shopId;
			MasterShopItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopItem(shopId, UserData.shopItemId);
			ShopItem = new global::Sekai.MasterShopItemModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopItem(userData.shopItemId));
			resourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("shop_item", MasterShopItem.resourceBoxId);
		}
	}
}
