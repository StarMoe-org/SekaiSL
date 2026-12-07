using System.Collections.Generic;
using MessagePack;
using Sekai.ApiData;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHomeRefreshResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("userConvertedGachaCeilItems")]
		public UserConvertedGachaCeilItem[] userConvertedGachaCeilItems;

		[global::MessagePack.KeyAttribute("userReceivedEventMissionRewards")]
		public UserReceivedEventMissionReward[] userReceivedEventMissionRewards;

		[global::MessagePack.KeyAttribute("userReceivedFriendInvitationCampaignMissionRewards")]
		public UserReceivedFriendInvitationCampaignMissionReward[] userReceivedFriendInvitationCampaignMissionRewards;

		[global::MessagePack.KeyAttribute("userLoginBonuses")]
		public UserLoginBonus[] userLoginBonuses;

		[global::MessagePack.KeyAttribute("newPendingUserFriends")]
		public UserFriend[] newPendingUserFriends;

		[global::MessagePack.KeyAttribute("receivableRewardStreamingVirtualLiveSchedules")]
		public UserVirtualLiveScheduleStatus[] receivableRewardStreamingVirtualLiveSchedules;

		[global::MessagePack.KeyAttribute("userReportThanksMessage")]
		public string userReportThanksMessage;

		[global::MessagePack.KeyAttribute("userObtainedMaterialAutoExchangeMusicVocals")]
		public UserObtainedMaterialAutoExchangeMusicVocal[] userObtainedMaterialAutoExchangeMusicVocals;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.Collections.Generic.HashSet<int> alreadyOwnedAutoExchangeMusicVocalIds;

		[global::MessagePack.IgnoreMemberAttribute]
		public long autoExchangeVocalReceivedAt;

		[global::MessagePack.KeyAttribute("shouldReflectWebPayment")]
		public bool shouldReflectWebPayment;

		[global::MessagePack.KeyAttribute("receivableUnprocessedSerialCodeCampaignIds")]
		public int[] receivableUnprocessedSerialCodeCampaignIds;

		[global::MessagePack.KeyAttribute("displayableOfflineEventIds")]
		public int[] displayableOfflineEventIds;

		[global::MessagePack.KeyAttribute("userCustomMusicScorePublishedBanInfos")]
		public global::Sekai.ApiData.UserCustomMusicScorePublishedBanInfo[] userCustomMusicScorePublishedBanInfos;

		[global::MessagePack.KeyAttribute("userConvertedVirtualLiveTotalCheerPointSurplusRewards")]
		public UserConvertedVirtualLiveTotalCheerPointSurplusReward[] userConvertedVirtualLiveTotalCheerPointSurplusRewards;
	}
}
