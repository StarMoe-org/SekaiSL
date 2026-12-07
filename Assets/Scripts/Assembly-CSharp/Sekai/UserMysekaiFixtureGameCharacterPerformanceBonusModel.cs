using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class UserMysekaiFixtureGameCharacterPerformanceBonusModel
	{
		private readonly global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus _userData;

		private float bonusRatePercentage;

		private float bonusRateFraction;

		private float _BonusRateFractionIncludeLimit;

		public int GameCharacterId => _userData?.gameCharacterId ?? 0;

		public float BonusRateFractionIncludeLimit => _BonusRateFractionIncludeLimit;

		public bool Exist => _userData != null;

		public UserMysekaiFixtureGameCharacterPerformanceBonusModel(global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus userData)
			: this(userData, CardUtility.GetFixtureBonusLimitRate())
		{
		}

		public UserMysekaiFixtureGameCharacterPerformanceBonusModel(global::Sekai.ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus userData, float bonusRateLimit)
		{
			if (userData != null)
			{
				_userData = userData;
				float masterConfigToFloat = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("mysekai_fixture_game_character_bonus_rate_scale");
				if (masterConfigToFloat > 0f)
				{
					int totalBonusRate = userData.totalBonusRate;
					bonusRatePercentage = (float)totalBonusRate / masterConfigToFloat;
					bonusRateFraction = (float)totalBonusRate / masterConfigToFloat / 100f;
					_BonusRateFractionIncludeLimit = ((!((float)totalBonusRate / masterConfigToFloat / 100f < bonusRateLimit / 100f)) ? (bonusRateLimit / 100f) : ((float)totalBonusRate / masterConfigToFloat / 100f));
				}
				else
				{
					global::CP.LogUtility.LogError($"MasterConfig.MYSEKAI_FIXTURE_GAME_CHARACTER_BONUS_RATE_SCALEが不正な値です: {masterConfigToFloat}");
				}
			}
		}
	}
}
