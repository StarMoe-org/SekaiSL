namespace Sekai
{
	public class MasterBillingShopTabParentsModel
	{
		private readonly MasterBillingShopTabParents _master;

		public int Id => _master.id;

		public int Seq => _master.seq;

		public string Name => _master.name;

		public MasterBillingShopTabParentsModel(MasterBillingShopTabParents master)
		{
			if (master != null)
			{
				_master = master;
			}
		}
	}
}
