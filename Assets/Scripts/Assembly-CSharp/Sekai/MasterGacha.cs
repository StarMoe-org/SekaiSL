using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using MessagePack;
using Sekai.Constants;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGacha
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gachaType")]
		public string gachaType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("movieAssetbundleName")]
		public string movieAssetbundleName;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("spinLimit")]
		public int spinLimit;

		[global::MessagePack.KeyAttribute("gachaCeilItemId")]
		public int gachaCeilItemId;

		[global::MessagePack.KeyAttribute("gachaBehaviors")]
		public MasterGachaBehavior[] gachaBehaviors;

		[global::MessagePack.KeyAttribute("gachaPickups")]
		public MasterGachaPickup[] gachaPickups;

		[global::MessagePack.KeyAttribute("gachaInformation")]
		public MasterGachaInformation gachaInformation;

		[global::MessagePack.KeyAttribute("gachaDetails")]
		public global::System.Collections.Generic.List<global::Sekai.MasterGachaDetail> gachaDetails;

		[global::MessagePack.KeyAttribute("gachaCardRarityRates")]
		public global::System.Collections.Generic.List<global::Sekai.MasterGachaCardRarityRate> gachaCardRarityRates;

		[global::MessagePack.KeyAttribute("wishSelectCount")]
		public int wishSelectCount;

		[global::MessagePack.KeyAttribute("wishFixedSelectCount")]
		public int wishFixedSelectCount;

		[global::MessagePack.KeyAttribute("wishLimitedSelectCount")]
		public int wishLimitedSelectCount;

		[global::MessagePack.KeyAttribute("gachaBonusId")]
		public int gachaBonusId;

		[global::MessagePack.KeyAttribute("gachaBonusItemReceivableRewardGroupId")]
		public int gachaBonusItemReceivableRewardGroupId;

		[global::MessagePack.KeyAttribute("gachaFreebieGroupId")]
		public int gachaFreebieGroupId;

		[global::MessagePack.KeyAttribute("drawableGachaHour")]
		public int drawableGachaHour;

		[global::MessagePack.KeyAttribute("isShowPeriod")]
		public bool isShowPeriod;

		[global::MessagePack.KeyAttribute("isSelectCharacter")]
		public bool isSelectCharacter;

		[global::MessagePack.KeyAttribute("gachaCharacterBonusGroupId")]
		public int? gachaCharacterBonusGroupId;

		[global::MessagePack.KeyAttribute("rateChoiceGachaWishGroupId")]
		public int rateChoiceGachaWishGroupId;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public bool ExistsGachaBonus => gachaBonusId > 0;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool ExistsItemReceivableGachaBonus => gachaBonusItemReceivableRewardGroupId > 0;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool ExistAnyGachaBonus
		{
			get
			{
				if (gachaBonusId > 0)
				{
					return true;
				}
				return gachaBonusItemReceivableRewardGroupId > 0;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsSelectCharacterGacha => isSelectCharacter;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool ExistsCharacterBonus
		{
			get
			{
				if (((int?)gachaCharacterBonusGroupId).HasValue)
				{
					return gachaCharacterBonusGroupId.Value > 0;
				}
				return false;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsTicketOnlyGacha => gachaBehaviors.All((MasterGachaBehavior x) => x.CostResourceType == global::Sekai.Constants.ResourceType.gacha_ticket);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsColorfulSelectGacha
		{
			get
			{
				if (wishSelectCount >= 1)
				{
					if (wishFixedSelectCount <= 0)
					{
						if (wishLimitedSelectCount >= 1)
						{
							return rateChoiceGachaWishGroupId == 0;
						}
						return false;
					}
					return rateChoiceGachaWishGroupId == 0;
				}
				return false;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsSelectGacha
		{
			get
			{
				if (wishSelectCount >= 1)
				{
					if (wishFixedSelectCount != 0)
					{
						return false;
					}
					if (wishLimitedSelectCount != 0)
					{
						return false;
					}
					return rateChoiceGachaWishGroupId == 0;
				}
				return false;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsRateSelectGacha
		{
			get
			{
				if (wishSelectCount >= 1)
				{
					if (wishFixedSelectCount != 0)
					{
						return false;
					}
					if (wishLimitedSelectCount != 0)
					{
						return false;
					}
					return rateChoiceGachaWishGroupId != 0;
				}
				return false;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public MasterGachaBehavior[] GachaBehaviorsByGroupFilters
		{
			get
			{
				global::System.Collections.Generic.IEnumerable<int> enumerable = gachaBehaviors.Select((MasterGachaBehavior x) => x.groupId).Distinct();
				global::System.Collections.Generic.List<global::Sekai.MasterGachaBehavior> list = new global::System.Collections.Generic.List<global::Sekai.MasterGachaBehavior>();
				foreach (int groupId in enumerable)
				{
					global::System.Collections.Generic.List<global::Sekai.MasterGachaBehavior> list2 = (from x in gachaBehaviors
						where x.groupId == groupId
						orderby x.priority
						select x).ToList();
					if (list2.Count > 1)
					{
						foreach (MasterGachaBehavior item in list2)
						{
							if (item != list2.Last())
							{
								
								
								
							}
							list.Add(item);
							break;
						}
					}
					else
					{
						list.AddRange(list2);
					}
				}
				return list.ToArray();
			}
		}

		
	}
}
