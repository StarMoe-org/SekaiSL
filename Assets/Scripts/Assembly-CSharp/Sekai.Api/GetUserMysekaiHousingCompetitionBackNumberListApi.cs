using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetUserMysekaiHousingCompetitionBackNumberListApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetBackNumberListResponse>
	{
		private readonly long userId;

		private readonly int mysekaiHousingCompetitionId;

		public GetUserMysekaiHousingCompetitionBackNumberListApi(long userId, int mysekaiHousingCompetitionId)
		{
			this.userId = userId;
			this.mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetBackNumberListResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetBackNumberListResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetBackNumberListResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing-competition/{mysekaiHousingCompetitionId}/back-number-list", global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetBackNumberListResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
