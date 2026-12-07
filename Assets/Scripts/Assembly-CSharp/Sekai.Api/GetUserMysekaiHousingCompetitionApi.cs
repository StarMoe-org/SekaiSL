using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetUserMysekaiHousingCompetitionApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse>
	{
		private readonly long userId;

		private readonly string mysekaiHousingCompetitionSearchId;

		private readonly bool isBackNumber;

		public GetUserMysekaiHousingCompetitionApi(long userId, string mysekaiHousingCompetitionSearchId, bool isBackNumber)
		{
			this.mysekaiHousingCompetitionSearchId = mysekaiHousingCompetitionSearchId;
			this.userId = userId;
			this.isBackNumber = isBackNumber;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call(string.Format("user/{0}/mysekai/housing-competition?mysekaiHousingCompetitionSearchId={1}&isBackNumber={2}", userId, mysekaiHousingCompetitionSearchId, isBackNumber), global::Sekai.APICoreParam.Method.GET, global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse>.RequestEmpty, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
