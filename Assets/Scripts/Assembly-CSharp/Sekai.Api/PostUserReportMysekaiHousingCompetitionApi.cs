using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserReportMysekaiHousingCompetitionApi : global::Sekai.APICaller<global::Sekai.ApiData.UserReportMysekaiHousingCompetitionRequest, global::Sekai.EmptyResponse>
	{
		private readonly long userId;

		private readonly long reportedUserId;

		private readonly int mysekaiHousingCompetitionId;

		private readonly global::Sekai.ApiData.UserReportMysekaiHousingCompetitionRequest userReportMysekaiHousingCompetitionRequest;

		public PostUserReportMysekaiHousingCompetitionApi(long userId, long reportedUserId, int mysekaiHousingCompetitionId, global::Sekai.ApiData.UserReportMysekaiHousingCompetitionRequest userReportMysekaiHousingCompetitionRequest)
		{
			this.userReportMysekaiHousingCompetitionRequest = userReportMysekaiHousingCompetitionRequest;
			this.userId = userId;
			this.reportedUserId = reportedUserId;
			this.mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiHousingCompetitionRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiHousingCompetitionRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiHousingCompetitionRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/report/{reportedUserId}/mysekai/housing-competition/{mysekaiHousingCompetitionId}", global::Sekai.APICoreParam.Method.POST, userReportMysekaiHousingCompetitionRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiHousingCompetitionRequest, global::Sekai.EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
