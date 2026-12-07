using CP;

namespace Sekai
{
	public class MasterShopItemModel
	{
		private readonly MasterShopItem _master;

		public int Id => _master.id;

		public int ShopId => _master.shopId;

		public int Seq => _master.seq;

		public int ReleaseConditionId => _master.releaseConditionId;

		public int ResourceBoxId => _master.resourceBoxId;

		public long StartAt => _master.startAt;

		public long EndAt => ((long?)_master.endAt).GetValueOrDefault();

		public bool ExistsEndAt => ((long?)_master.endAt).HasValue;

		public MasterShopItemModel(MasterShopItem master)
		{
			if (master != null)
			{
				_master = master;
			}
			else
			{
				global::CP.LogUtility.LogError("MasterShopItemがnullです");
			}
		}
	}
}
