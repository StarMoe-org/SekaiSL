using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai
{
	public class MasterGachaModel
	{
		public enum MemberSelectGachaType
		{
			None,
			ColorfulSelectGacha,
			SelectGacha,
			RateChoiceGacha,
			CharacterSelectGacha
		}

		public MasterGacha MasterGacha { get; private set; }

		public int Id => MasterGacha.id;

		public string GachaType => MasterGacha.gachaType;

		public string Name => MasterGacha.name;

		public int Seq => MasterGacha.seq;

		public string AssetbundleName => MasterGacha.assetbundleName;

		public string MovieAssetbundleName => MasterGacha.movieAssetbundleName;

		public long StartAt => MasterGacha.startAt;

		public long EndAt => MasterGacha.endAt;

		public int SpinLimit => MasterGacha.spinLimit;

		public int GachaCeilItemId => MasterGacha.gachaCeilItemId;

		public MasterGachaBehavior[] GachaBehaviors => MasterGacha.gachaBehaviors;

		public MasterGachaPickup[] GachaPickups => MasterGacha.gachaPickups;

		public MasterGachaInformation GachaInformation => MasterGacha.gachaInformation;

		public global::System.Collections.Generic.List<global::Sekai.MasterGachaDetail> GachaDetails => MasterGacha.gachaDetails;

		public global::System.Collections.Generic.List<global::Sekai.MasterGachaCardRarityRate> GachaCardRarityRates => MasterGacha.gachaCardRarityRates;

		public int WishSelectCount => MasterGacha.wishSelectCount;

		public int WishFixedSelectCount => MasterGacha.wishFixedSelectCount;

		public int WishLimitedSelectCount => MasterGacha.wishLimitedSelectCount;

		public int GachaBonusId => MasterGacha.gachaBonusId;

		public int GachaBonusItemReceivableRewardGroupId => MasterGacha.gachaBonusItemReceivableRewardGroupId;

		public int GachaFreebieGroupId => MasterGacha.gachaFreebieGroupId;

		public int DrawableGachaHour => MasterGacha.drawableGachaHour;

		public bool IsShowPeriod => MasterGacha.isShowPeriod;

		public MasterRateChoiceGachaWishModel[] MasterRateChoiceGachaWishesModels { get; }

		

		public bool ExistsGachaBonus { get; }

		public bool ExistsItemReceivableGachaBonus { get; }

		public bool ExistAnyGachaBonus { get; }

		public bool ExistPrizeRewards => MasterGacha.gachaFreebieGroupId > 0;

		public bool IsTicketOnlyGacha { get; }

		public MasterGachaBehavior[] GachaBehaviorsByGroupFilters { get; }

		public global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup[] GachaBonusItemReceivableRewardGroups { get; }

		public global::System.DateTime GetEndAt { get; }

		public MemberSelectGachaType SelectGachaType { get; }

		public MasterGachaModel(MasterGacha masterGacha)
		{
			if (masterGacha != null)
			{
				MasterGacha = masterGacha;
				
				int gachaBonusId = masterGacha.gachaBonusId;
				ExistsGachaBonus = gachaBonusId > 0;
				int gachaBonusItemReceivableRewardGroupId = masterGacha.gachaBonusItemReceivableRewardGroupId;
				ExistsItemReceivableGachaBonus = gachaBonusItemReceivableRewardGroupId > 0;
				ExistAnyGachaBonus = (gachaBonusId > 0) | (gachaBonusItemReceivableRewardGroupId > 0);
				IsTicketOnlyGacha = masterGacha.IsTicketOnlyGacha;
				SelectGachaType = GetMemberSelectGachaType(masterGacha);
				GachaBehaviorsByGroupFilters = masterGacha.GachaBehaviorsByGroupFilters;
				GetEndAt = TimeUtility.TimestampToDateTime(MasterGacha.endAt);
				GachaBonusItemReceivableRewardGroups = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGachaBonusItemReceivableRewardGroupsByGroupId(MasterGacha.gachaBonusItemReceivableRewardGroupId).ToArray();
				if (masterGacha.rateChoiceGachaWishGroupId != 0)
				{
					global::Sekai.ApiData.MasterRateChoiceGachaWish[] array = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRateChoiceGachaWishesByGroupId(masterGacha.rateChoiceGachaWishGroupId);
					if (array == null)
					{
						array = new global::Sekai.ApiData.MasterRateChoiceGachaWish[0];
					}
					MasterRateChoiceGachaWishesModels = array.Select((global::Sekai.ApiData.MasterRateChoiceGachaWish wish) => new MasterRateChoiceGachaWishModel(wish)).ToArray();
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("MasterGacha is null");
			}
		}

		public float GetGachaBonusLastPoint()
		{
			if (ExistsGachaBonus)
			{
				return 100f;
			}
			if (ExistsItemReceivableGachaBonus)
			{
				return GachaBonusItemReceivableRewardGroups.Max((global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup x) => x.gachaBonusBorderPoint);
			}
			return 0f;
		}

		public bool HasSelectedCardBonus()
		{
			
		 return default; }

		public bool HasRandomItemBonus()
		{
			
		 return default; }

		public bool SelectedCharacter()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userGachaSelectCharacters?.Any((global::Sekai.ApiData.UserGachaSelectCharacter x) =>
			{
				MasterGacha masterGacha = MasterGacha;
				return x.gachaId == masterGacha.id && x.gameCharacterId != 0;
			}) ?? false;
		}

		

		private MemberSelectGachaType GetMemberSelectGachaType(MasterGacha gacha)
		{
			if (gacha.wishSelectCount >= 1)
			{
				int wishFixedSelectCount = gacha.wishFixedSelectCount;
				if ((wishFixedSelectCount <= 0 && gacha.wishLimitedSelectCount < 1) || gacha.rateChoiceGachaWishGroupId != 0)
				{
					if (wishFixedSelectCount != 0)
					{
						return (MemberSelectGachaType)((gacha.isSelectCharacter ? 1u : 0u) << 2);
					}
					if (gacha.wishLimitedSelectCount == 0 && gacha.rateChoiceGachaWishGroupId == 0)
					{
						return MemberSelectGachaType.SelectGacha;
					}
					if (gacha.wishLimitedSelectCount != 0)
					{
						return (MemberSelectGachaType)((gacha.isSelectCharacter ? 1u : 0u) << 2);
					}
					if (gacha.rateChoiceGachaWishGroupId == 0)
					{
						return (MemberSelectGachaType)((gacha.isSelectCharacter ? 1u : 0u) << 2);
					}
					return MemberSelectGachaType.RateChoiceGacha;
				}
				return MemberSelectGachaType.ColorfulSelectGacha;
			}
			return (MemberSelectGachaType)((gacha.isSelectCharacter ? 1u : 0u) << 2);
		}

		private MasterGachaModel()
		{
		}

		public static MasterGachaModel Dummy(MasterGacha masterGacha)
		{
			MasterGachaModel masterGachaModel = new MasterGachaModel();
			masterGachaModel.MasterGacha = masterGacha;
			return masterGachaModel;
		}
	}
}
