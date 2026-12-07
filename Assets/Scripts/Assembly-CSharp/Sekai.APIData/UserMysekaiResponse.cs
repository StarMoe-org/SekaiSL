using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using MessagePack;
using Sekai.Extensions;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiResponse
	{
		[global::MessagePack.KeyAttribute("mysekaiPhenomenaSchedules")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> mysekaiPhenomenaSchedules;

		[global::MessagePack.KeyAttribute("isRefreshed")]
		public bool isRefreshed;

		[global::MessagePack.KeyAttribute("isMysekaiGateRefreshed")]
		public bool isMysekaiGateRefreshed;

		[global::MessagePack.KeyAttribute("isExpireMysekaiSiteHousingPresetExtendSlot")]
		public bool isExpireMysekaiSiteHousingPresetExtendSlot;

		[global::MessagePack.KeyAttribute("userMysekaiGateCharacterVisit")]
		public UserMysekaiGateCharacterVisitResponse userMysekaiGateCharacterVisit;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionPendingNotifyReviewCount")]
		public int mysekaiHousingCompetitionPendingNotifyReviewCount;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionUnreadBanInfoList")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingCompetitionBanInfo> mysekaiHousingCompetitionUnreadBanInfoList;

		[global::MessagePack.KeyAttribute("newArrivalMysekaiHousingCompetitionBackNumberList")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiHousingCompetitionBackNumber> newArrivalMysekaiHousingCompetitionBackNumberList;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("isEnabled")]
		public bool isEnabled;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool HasUnreadBanInfo => !mysekaiHousingCompetitionUnreadBanInfoList.IsNullOrEmpty();

		[global::MessagePack.IgnoreMemberAttribute]
		public bool HasMysekaiHousingCompetitionReviewed => mysekaiHousingCompetitionPendingNotifyReviewCount > 0;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool HasMysekaiHousingCompetitionBackNumberNewArrival => !newArrivalMysekaiHousingCompetitionBackNumberList.IsNullOrEmpty();

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MysekaiHousingCompetitionBackNumber GetLatestMysekaiHousingCompetitionBackNumber()
		{
			if (HasMysekaiHousingCompetitionBackNumberNewArrival)
			{
				return newArrivalMysekaiHousingCompetitionBackNumberList.OrderByDescending((MysekaiHousingCompetitionBackNumber x) => x.resultAnnouncedAt).First();
			}
			return null;
		}
	}
}
