using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHousingCompetitionBackNumberTopListApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopListResponse>
	{
		private readonly long userId;

		public PostUserMysekaiHousingCompetitionBackNumberTopListApi(long userId)
		{
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopListResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopListResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopListResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing-competition/back-number-top-list", global::Sekai.APICoreParam.Method.POST, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopListResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
