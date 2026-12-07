using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel
	{
		private readonly global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus _master;

		public int Id { get; }

		public float BonusRatePercentage { get; }

		public int MysekaiFixtureGameCharacterGroupId { get; }

		public int TargetGameCharacterId { get; private set; }

		public int TargetCharacter2dId { get; private set; }

		public bool Exist => _master != null;

		public MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel(global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus master)
		{
			if (master != null)
			{
				_master = master;
				global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus master2 = _master;
				Id = master2.id;
				int bonusRate = master2.bonusRate;
				float masterConfigToFloat = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("mysekai_fixture_game_character_bonus_rate_scale");
				if (masterConfigToFloat > 0f)
				{
					BonusRatePercentage = (float)bonusRate / masterConfigToFloat;
				}
				else
				{
					global::CP.LogUtility.LogError($"MasterConfig.MYSEKAI_FIXTURE_GAME_CHARACTER_BONUS_RATE_SCALEが不正な値です: {masterConfigToFloat}");
				}
				MysekaiFixtureGameCharacterGroupId = _master.mysekaiFixtureGameCharacterGroupId;
				SetFixtureBonusTargetCharacterId();
			}
		}

		public MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel()
		{
		}

		private void SetFixtureBonusTargetCharacterId()
		{
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[] mysekaiFixtureGameCharacterGroupsById = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupsById(_master.mysekaiFixtureGameCharacterGroupId);
			if (mysekaiFixtureGameCharacterGroupsById != null)
			{
				global::System.Collections.Generic.List<int> list = mysekaiFixtureGameCharacterGroupsById.Select((global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup x) => x.gameCharacterId).ToList();
				if (list.Count >= 2)
				{
					global::CP.LogUtility.LogError($"家具ボーナスが複数キャラ対象になっています mysekaiFixtureGameCharacterGroupId: {_master.mysekaiFixtureGameCharacterGroupId}");
				}
				MasterGameCharacter gameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(list.FirstOrDefault());
				MasterGameCharacter masterGameCharacter = gameCharacter;
				TargetGameCharacterId = masterGameCharacter.id;
				if (masterGameCharacter.UnitType == UnitType.piapro)
				{
					global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D> allMasterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterCharacter2D();
					if (allMasterCharacter2D != null)
					{
						MasterCharacter2D masterCharacter2D = allMasterCharacter2D.FirstOrDefault((MasterCharacter2D character2d) =>
						{
							UnitType unitType = character2d.UnitType;
							MasterGameCharacter masterGameCharacter2 = gameCharacter;
							return unitType == masterGameCharacter2.UnitType && character2d.characterId == masterGameCharacter2.id;
						});
						if (masterCharacter2D == null)
						{
							global::CP.LogUtility.LogError($"masterCharacter2Dが見つかりません id: {gameCharacter.id}");
						}
						else
						{
							TargetCharacter2dId = masterCharacter2D.id;
						}
					}
					else
					{
						global::CP.LogUtility.LogError($"masterCharacter2Dが見つかりません id: {gameCharacter.id}");
					}
				}
				else
				{
					TargetCharacter2dId = list.FirstOrDefault();
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"bonusCharacterGroupがnull id: {_master.mysekaiFixtureGameCharacterGroupId}");
			}
		}
	}
}
