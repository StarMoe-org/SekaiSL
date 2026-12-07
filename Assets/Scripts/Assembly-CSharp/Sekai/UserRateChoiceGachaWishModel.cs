using Sekai.ApiData;

namespace Sekai
{
	public class UserRateChoiceGachaWishModel
	{
		private readonly global::Sekai.ApiData.UserRateChoiceGachaWish _userData;

		public int GachaId => _userData?.gachaId ?? 0;

		public int GachaDetailId => _userData?.gachaDetailId ?? 0;

		public int RateChoiceGachaWishId => _userData?.rateChoiceGachaWishId ?? 0;

		public bool Exists => _userData != null;

		public UserRateChoiceGachaWishModel(global::Sekai.ApiData.UserRateChoiceGachaWish userData)
		{
			_userData = userData;
		}
	}
}
