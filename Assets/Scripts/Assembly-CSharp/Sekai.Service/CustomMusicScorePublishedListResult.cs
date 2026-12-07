using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class CustomMusicScorePublishedListResult
	{
		[global::JetBrains.Annotations.NotNullAttribute]
		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> MergedList { get; }

		public CustomMusicScorePublishedListResult([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse response)
		{
			MergedList = BuildMergedList(response);
		}

		private static global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> BuildMergedList(global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse response)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>();
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> userCustomMusicScorePublishedList = response.userCustomMusicScorePublishedList;
			if (userCustomMusicScorePublishedList != null)
			{
				list.AddRange(userCustomMusicScorePublishedList);
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse> customMusicScoreOfficialCreatorPublishedList = response.customMusicScoreOfficialCreatorPublishedList;
			if (customMusicScoreOfficialCreatorPublishedList != null)
			{
				foreach (global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse item in customMusicScoreOfficialCreatorPublishedList)
				{
					global::Sekai.ApiData.UserCustomMusicScorePublishedResponse userCustomMusicScorePublishedResponse = ConvertOfficialToUserResponse(item);
					if (userCustomMusicScorePublishedResponse != null)
					{
						list.Add(userCustomMusicScorePublishedResponse);
					}
				}
			}
			if (list.Any((global::Sekai.ApiData.UserCustomMusicScorePublishedResponse x) => x.customMusicScoreSearchSortValue != 0f))
			{
				list = list.OrderBy((global::Sekai.ApiData.UserCustomMusicScorePublishedResponse x) => x.customMusicScoreSearchSortValue).ToList();
			}
			return list;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public static global::Sekai.ApiData.UserCustomMusicScorePublishedResponse ConvertOfficialToUserResponse(global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse official)
		{
			global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreator masterCustomMusicScoreOfficialCreatorByScoreId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomMusicScoreOfficialCreatorByScoreId(official.customMusicScoreId);
			global::Sekai.ApiData.UserCustomMusicScorePublishedResponse userCustomMusicScorePublishedResponse;
			if (masterCustomMusicScoreOfficialCreatorByScoreId != null)
			{
				global::Sekai.ApiData.MasterCustomMusicScoreOfficialCreatorProfile masterCustomMusicScoreOfficialCreatorProfile = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomMusicScoreOfficialCreatorProfile(masterCustomMusicScoreOfficialCreatorByScoreId.customMusicScoreOfficialCreatorProfileId);
				userCustomMusicScorePublishedResponse = new global::Sekai.ApiData.UserCustomMusicScorePublishedResponse();
				userCustomMusicScorePublishedResponse.userCustomMusicScoreId = official.customMusicScoreId;
				userCustomMusicScorePublishedResponse.userId = 0L;
				string text = masterCustomMusicScoreOfficialCreatorProfile?.name;
				if (text == null)
				{
					text = string.Empty;
				}
				userCustomMusicScorePublishedResponse.userName = text;
				userCustomMusicScorePublishedResponse.musicId = masterCustomMusicScoreOfficialCreatorByScoreId.musicId;
				userCustomMusicScorePublishedResponse.customMusicScoreTags = masterCustomMusicScoreOfficialCreatorByScoreId.TagIds.ToList();
				userCustomMusicScorePublishedResponse.musicDifficultyType = masterCustomMusicScoreOfficialCreatorByScoreId.musicDifficultyType;
				userCustomMusicScorePublishedResponse.playLevel = masterCustomMusicScoreOfficialCreatorByScoreId.playLevel;
				userCustomMusicScorePublishedResponse.description = masterCustomMusicScoreOfficialCreatorByScoreId.description;
				userCustomMusicScorePublishedResponse.isDerivativeAllowed = masterCustomMusicScoreOfficialCreatorByScoreId.isDerivativeAllowed;
				userCustomMusicScorePublishedResponse.previewStartTimeSec = masterCustomMusicScoreOfficialCreatorByScoreId.previewStartTimeSec;
				userCustomMusicScorePublishedResponse.publishedAt = masterCustomMusicScoreOfficialCreatorByScoreId.publishedStartAt;
				int reviewCount = official.reviewCount;
				int playCount = official.playCount;
				userCustomMusicScorePublishedResponse.reviewCount = reviewCount;
				userCustomMusicScorePublishedResponse.playCount = playCount;
				float fullComboRate = official.fullComboRate;
				float customMusicScoreSearchSortValue = official.customMusicScoreSearchSortValue;
				userCustomMusicScorePublishedResponse.isOfficialScore = true;
				userCustomMusicScorePublishedResponse.fullComboRate = fullComboRate;
				userCustomMusicScorePublishedResponse.customMusicScoreSearchSortValue = customMusicScoreSearchSortValue;
				userCustomMusicScorePublishedResponse.playResult = official.playResult;
				userCustomMusicScorePublishedResponse.isReviewed = official.isReviewed;
				userCustomMusicScorePublishedResponse.isReviewAllowed = official.isReviewAllowed;
				global::Sekai.ApiData.UserCustomMusicScoreInfo userCustomMusicScoreInfo = new global::Sekai.ApiData.UserCustomMusicScoreInfo();
				userCustomMusicScoreInfo.title = masterCustomMusicScoreOfficialCreatorByScoreId.title;
				userCustomMusicScoreInfo.musicId = masterCustomMusicScoreOfficialCreatorByScoreId.musicId;
				userCustomMusicScoreInfo.baseMusicScoreId = string.Empty;
				userCustomMusicScoreInfo.userCustomMusicScorePath = masterCustomMusicScoreOfficialCreatorByScoreId.scoreId;
				userCustomMusicScorePublishedResponse.userCustomMusicScoreInfoJson = userCustomMusicScoreInfo;
			}
			else
			{
				global::CP.LogUtility.LogError("公式譜面のマスターデータが見つかりません。ID: " + official.customMusicScoreId);
				userCustomMusicScorePublishedResponse = null;
			}
			return userCustomMusicScorePublishedResponse;
		}
	}
}
