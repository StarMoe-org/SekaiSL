using CP;

namespace Sekai
{
	public class MasterBillingShopTabChildrenModel
	{
		private readonly MasterBillingShopTabChildren _master;

		private MasterBillingShopItem[] shopItems;

		public int Id => _master.id;

		public int Seq => _master.seq;

		public int BillingShopTabParentId => _master.billingShopTabParentId;

		private string BillingShopItemType => _master.billingShopItemType;

		public string Name => _master.name;

		

		public MasterBillingShopTabChildrenModel(MasterBillingShopTabChildren master)
		{
			if (master != null)
			{
				_master = master;
				
				
			}
		}

		public bool IsPublished(long currentTime, bool isLiveMissionInSession)
		{
			
			
			bool flag = shopItems?.Any((MasterBillingShopItem item) => item.IsWithinTime(currentTime)) ?? false;
			
		 return default; }
	}
}
