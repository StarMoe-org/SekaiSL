using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHousingCompetitionMysekaiOwnerReviewApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest, global::Sekai.EmptyResponse>
	{
		private readonly long userId;

		private readonly int mysekaiHousingCompetitionId;

		private readonly long mysekaiOwnerUserId;

		private readonly global::Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest userMysekaiHousingCompetitionReviewRequest;

		public PostUserMysekaiHousingCompetitionMysekaiOwnerReviewApi(long userId, int mysekaiHousingCompetitionId, long mysekaiOwnerUserId, global::Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest userMysekaiHousingCompetitionReviewRequest)
		{
			this.userMysekaiHousingCompetitionReviewRequest = userMysekaiHousingCompetitionReviewRequest;
			this.userId = userId;
			this.mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
			this.mysekaiOwnerUserId = mysekaiOwnerUserId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing-competition/{mysekaiHousingCompetitionId}/mysekai-owner/{mysekaiOwnerUserId}/review", global::Sekai.APICoreParam.Method.POST, userMysekaiHousingCompetitionReviewRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest, global::Sekai.EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
