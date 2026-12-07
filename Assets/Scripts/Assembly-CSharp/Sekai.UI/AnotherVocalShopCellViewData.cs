using CP;

namespace Sekai.UI
{
	public class AnotherVocalShopCellViewData : MusicShopCellDataBase
	{
		public override long PublishedAt => ShopItem.StartAt;

		public global::Sekai.MasterMusicVocalModel MusicVocal { get; private set; }

		public bool IsLock { get; private set; }

		public override void Setup(int shopId, global::Sekai.UserShopItem userData)
		{
			base.Setup(shopId, userData);
			global::Sekai.ResourceBoxDetail resourceBoxDetail = resourceBox.details[0];
			MusicVocal = new global::Sekai.MasterMusicVocalModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(resourceBoxDetail.resourceId));
			MusicAll = new global::Sekai.MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(MusicVocal.MusicId));
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics.All((global::Sekai.UserMusic x) =>
			{
				global::Sekai.MasterMusicVocalModel masterMusicVocalModel = MusicVocal;
				return x.musicId != masterMusicVocalModel.MusicId;
			}))
			{
				IsLock = true;
			}
		}

		public bool ExistsCharacterByUnitType(global::Sekai.UnitType unitType)
		{
			return MusicVocal.ExistsCharacterByUnitType(unitType);
		}
	}
}
