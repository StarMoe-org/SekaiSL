namespace Sekai.UI
{
	public interface IMusicShopCellData
	{
		global::Sekai.MasterMusicAllModel MusicAll { get; set; }

		global::Sekai.UserShopItem UserData { get; set; }

		bool IsNew { get; set; }

		int ShopId { get; set; }

		global::Sekai.MasterShopItem MasterShopItem { get; set; }

		global::Sekai.MasterShopItemModel ShopItem { get; }

		global::Sekai.MusicDifficulty SelectedMusicDifficulty { get; set; }

		global::Sekai.MasterMusicDifficultyModel MasterMusicDifficulty { get; }

		long PublishedAt { get; }

		void Setup(int shopId, global::Sekai.UserShopItem userData);
	}
}
