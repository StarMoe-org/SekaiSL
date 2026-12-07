using CP;

namespace Sekai.UI
{
	public class MusicShopCellViewData : MusicShopCellDataBase
	{
		public override long PublishedAt => MusicAll.Music.PublishedAt;

		public global::Sekai.MasterMusicCollaboration MusicCollaboration { get; private set; }

		public override void Setup(int shopId, global::Sekai.UserShopItem userData)
		{
			base.Setup(shopId, userData);
			if (resourceBox.IsExistDetails())
			{
				global::Sekai.ResourceBoxDetail resourceBoxDetail = resourceBox.details[0];
				MusicAll = new global::Sekai.MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(resourceBoxDetail.resourceId));
				MusicCollaboration = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicCollaboration(MusicAll.Music.MusicCollaborationId);
			}
		}
	}
}
