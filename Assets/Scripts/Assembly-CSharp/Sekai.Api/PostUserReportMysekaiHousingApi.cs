using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserReportMysekaiHousingApi : global::Sekai.APICaller<global::Sekai.ApiData.UserReportMysekaiHousingRequest, global::Sekai.EmptyResponse>
	{
		private readonly long userId;

		private readonly long reportedUserId;

		private readonly global::Sekai.ApiData.UserReportMysekaiHousingRequest userReportMysekaiHousingRequest;

		public PostUserReportMysekaiHousingApi(long userId, long reportedUserId, global::Sekai.ApiData.UserReportMysekaiHousingRequest userReportMysekaiHousingRequest)
		{
			this.userReportMysekaiHousingRequest = userReportMysekaiHousingRequest;
			this.userId = userId;
			this.reportedUserId = reportedUserId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiHousingRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiHousingRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiHousingRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/report/{reportedUserId}/mysekai/housing", global::Sekai.APICoreParam.Method.POST, userReportMysekaiHousingRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiHousingRequest, global::Sekai.EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
