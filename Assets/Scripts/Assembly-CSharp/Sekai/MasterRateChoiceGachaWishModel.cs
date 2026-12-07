using CP;
using Sekai.ApiData;

namespace Sekai
{
	public sealed class MasterRateChoiceGachaWishModel
	{
		private readonly global::Sekai.ApiData.MasterRateChoiceGachaWish _master;

		public int Id => _master.id;

		public int GroupId => _master.groupId;

		public int Seq => _master.seq;

		

		public int SelectCount => _master.selectCount;

		public MasterRateChoiceGachaWishModel(global::Sekai.ApiData.MasterRateChoiceGachaWish master)
		{
			_master = master;
			global::Sekai.ApiData.MasterRateChoiceGachaWish master2 = _master;
			if (master2 != null)
			{
				
			}
			else
			{
				global::CP.LogUtility.LogError("MasterRateChoiceGachaWishがnullです");
			}
		}
	}
}
