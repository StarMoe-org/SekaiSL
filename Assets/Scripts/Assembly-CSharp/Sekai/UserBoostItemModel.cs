using CP;

namespace Sekai
{
	public class UserBoostItemModel
	{
		private readonly UserBoostItem _userBoostItem;

		public long UserId => _userBoostItem.userId;

		public int Id => _userBoostItem?.boostItemId ?? 0;

		public int Quantity => _userBoostItem?.quantity ?? 0;

		public bool IsExistData => _userBoostItem != null;

		public UserBoostItemModel(UserBoostItem userBoostItem)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBoostItem(userBoostItem.boostItemId) != null)
			{
				_userBoostItem = userBoostItem;
			}
			else
			{
				global::CP.LogUtility.LogError($"MasterBoostItem取得できません -> BoostItemID : {userBoostItem.boostItemId}");
			}
		}
	}
}
